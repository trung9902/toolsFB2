using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using Newtonsoft.Json.Linq;
using OpenQA.Selenium;

/// <summary>
/// Pancake-style unified inbox backend: one logged-in Chrome per account (kept in the background, never resized),
/// read conversation list / thread and send replies through the Messenger web UI (www.facebook.com/messages/t).
/// Every public call is serialised per account and verifies its effect before reporting success.
/// </summary>
public class InboxConversation
{
    public string AccountUid;
    public string ConvId;
    public string Name;
    public string Snippet;
    public bool Unread;
}

public class InboxMessage
{
    public string Sender;
    public string Time;
    public string Text;
    public bool Mine;
}

public class InboxSession
{
    public string AccountUid;
    public Chrome Chrome;
    public readonly object Lock = new object();
}

public static class InboxService
{
    private static readonly Dictionary<string, InboxSession> sessions = new Dictionary<string, InboxSession>();

    private const string ListJs = @"
        var out = [];
        var seen = {};
        var links = document.querySelectorAll('a[href*=""/messages/t/""], a[href*=""/messages/e2ee/t/""]');
        for (var i = 0; i < links.length; i++) {
            var a = links[i];
            var m = (a.getAttribute('href') || '').match(/\/messages\/(?:e2ee\/)?t\/(\d+)/);
            if (!m || seen[m[1]]) continue;
            var r = a.getBoundingClientRect(); if (r.width <= 0 || r.height <= 0) continue;
            seen[m[1]] = 1;
            var lines = (a.innerText || '').split('\n').map(function(s){ return s.trim(); }).filter(function(s){ return s.length > 0; });
            var unread = false;
            if (lines.length && /^(tin nhắn chưa đọc|unread message)/i.test(lines[1] || '')) { unread = true; lines.splice(1, 1); }
            var name = lines[0] || '';
            var snippet = lines.slice(1).filter(function(s){ return !/^(·|\d+\s*(phút|giờ|ngày|tuần|giây|m|h|d|w))/i.test(s); }).join(' ');
            out.push({ id: m[1], name: name, snippet: snippet.slice(0, 160), unread: unread });
        }
        return JSON.stringify(out);";

    private const string ThreadJs = @"
        var main = document.querySelector('[role=""main""]') || document;
        var out = [];
        var seen = {};
        main.querySelectorAll('[aria-label^=""Nhập, Tin nhắn""], [aria-label^=""Enter, Message""]').forEach(function(b){
            var l = b.getAttribute('aria-label') || '';
            if (seen[l]) return; seen[l] = 1;
            out.push(l);
        });
        return JSON.stringify(out);";

    public static InboxSession Open(string uid, string pass, string fa2, string cookie, string proxy, out string error)
    {
        error = "";
        lock (sessions)
        {
            InboxSession existing;
            if (sessions.TryGetValue(uid, out existing) && existing.Chrome != null && !existing.Chrome.CD930D04())
            {
                return existing;
            }
        }
        string profile = "";
        if (uid != "")
        {
            profile = C5034B95.smethod_2() + "\\" + uid;
            if (!System.IO.Directory.Exists(profile)) profile = "";
        }
        var chrome = new Chrome
        {
            Boolean_2 = false,
            F5BA98AC = new Point(300, 500),
            Point_0 = new Point(0, -1000),
            String_1 = profile
        };
        chrome.B4208531 = uid;
        chrome.C234EEAA = pass;
        chrome.A1BF36A2 = fa2;
        chrome.String_2 = cookie;
        if (!string.IsNullOrEmpty(proxy))
        {
            int mode = 0;
            if (proxy.EndsWith("*1")) mode = 1;
            if (proxy.EndsWith("*0") || proxy.EndsWith("*1")) proxy = proxy.Substring(0, proxy.Length - 2);
            chrome.A3A32284 = proxy;
            chrome.Int32_1 = mode;
        }
        (bool success, string err) = chrome.method_0();
        if (!success)
        {
            error = "Không mở được Chrome: " + err;
            Commom.Log("InboxService.Open " + uid + ": " + error);
            return null;
        }
        bool loggedIn = chrome.FE31BD92("https://www.facebook.com/") == 1;
        if (!loggedIn && uid != "" && pass != "") loggedIn = chrome.method_127(-1, "https://www.facebook.com/") == "1";
        if (!loggedIn && !string.IsNullOrEmpty(cookie)) loggedIn = CommonChrome.C01C5FA0(chrome, cookie, "https://www.facebook.com/") == "1";
        if (!loggedIn)
        {
            error = "Đăng nhập thất bại (cần đăng nhập/2FA/checkpoint thủ công)";
            Commom.Log("InboxService.Open " + uid + ": " + error);
            try { chrome.A4B307B3(10); } catch { }
            return null;
        }
        var s = new InboxSession { AccountUid = uid, Chrome = chrome };
        lock (sessions) { sessions[uid] = s; }
        return s;
    }

    public static void Close(string uid)
    {
        InboxSession s;
        lock (sessions)
        {
            if (!sessions.TryGetValue(uid, out s)) return;
            sessions.Remove(uid);
        }
        try { s.Chrome.A4B307B3(10); } catch (Exception ex) { Commom.Log("InboxService.Close " + uid + ": " + ex.Message); }
    }

    public static void CloseAll()
    {
        List<string> ids;
        lock (sessions) { ids = sessions.Keys.ToList(); }
        foreach (string id in ids) Close(id);
    }

    private static string RunJs(InboxSession s, string js)
    {
        try
        {
            object o = ((IJavaScriptExecutor)s.Chrome.ChromeDriver_0).ExecuteScript(js);
            return o == null ? "" : o.ToString();
        }
        catch (Exception ex)
        {
            Commom.Log("InboxService.RunJs: " + ex.Message);
            return "";
        }
    }

    private static string Url(InboxSession s)
    {
        try { return s.Chrome.ChromeDriver_0.Url ?? ""; } catch { return ""; }
    }

    public static List<InboxConversation> ListConversations(InboxSession s)
    {
        var result = new List<InboxConversation>();
        lock (s.Lock)
        {
            if (Url(s).IndexOf("/messages/", StringComparison.OrdinalIgnoreCase) < 0)
            {
                s.Chrome.method_12("https://www.facebook.com/messages/t");
            }
            string json = "";
            for (int i = 0; i < 12; i++)
            {
                json = RunJs(s, ListJs);
                if (json != "" && json != "[]") break;
                Thread.Sleep(1000);
            }
            if (json == "")
            {
                Commom.Log("InboxService.ListConversations " + s.AccountUid + ": empty result (url=" + Url(s) + ")");
                return result;
            }
            foreach (JToken t in JArray.Parse(json))
            {
                result.Add(new InboxConversation
                {
                    AccountUid = s.AccountUid,
                    ConvId = (string)t["id"],
                    Name = (string)t["name"],
                    Snippet = (string)t["snippet"],
                    Unread = (bool)t["unread"]
                });
            }
        }
        return result;
    }

    private static void OpenThread(InboxSession s, string convId)
    {
        if (Url(s).IndexOf("/messages/t/" + convId, StringComparison.OrdinalIgnoreCase) < 0 &&
            Url(s).IndexOf("/messages/e2ee/t/" + convId, StringComparison.OrdinalIgnoreCase) < 0)
        {
            s.Chrome.method_12("https://www.facebook.com/messages/t/" + convId + "/");
        }
        for (int i = 0; i < 15; i++)
        {
            string has = RunJs(s, "return document.querySelector('[role=\"main\"] [role=\"textbox\"][contenteditable=\"true\"]') ? '1' : '0';");
            if (has == "1") return;
            Thread.Sleep(1000);
        }
    }

    private static readonly Regex MsgRegex = new Regex(@"^(?:Nhập|Enter),\s*Tin nhắn(?: do (?<who>.+?))? gửi lúc (?<time>.+?\d{1,2}:\d{2}\s?[A-Za-z]*):\s*(?<text>.*)$", RegexOptions.Singleline | RegexOptions.Compiled);

    public static List<InboxMessage> ReadThread(InboxSession s, string convId)
    {
        var result = new List<InboxMessage>();
        lock (s.Lock)
        {
            OpenThread(s, convId);
            Thread.Sleep(800);
            string json = RunJs(s, ThreadJs);
            if (json == "") return result;
            foreach (JToken t in JArray.Parse(json))
            {
                string label = (string)t;
                Match m = MsgRegex.Match(label);
                if (!m.Success)
                {
                    Commom.Log("InboxService.ReadThread: unparsed label: " + (label.Length > 120 ? label.Substring(0, 120) : label));
                    continue;
                }
                string who = m.Groups["who"].Value.Trim();
                result.Add(new InboxMessage
                {
                    Sender = who == "" ? "Bạn" : who,
                    Time = m.Groups["time"].Value.Trim(),
                    Text = m.Groups["text"].Value.Trim(),
                    Mine = who == ""
                });
            }
        }
        return result;
    }

    private static int CountText(InboxSession s, string snippet)
    {
        string js = "var t=arguments[0];var c=0;document.querySelectorAll('[role=\"main\"] [aria-label^=\"Nhập, Tin nhắn\"],[role=\"main\"] [aria-label^=\"Enter, Message\"]').forEach(function(b){if((b.getAttribute('aria-label')||'').indexOf(t)>-1)c++;});return ''+c;";
        try
        {
            object o = ((IJavaScriptExecutor)s.Chrome.ChromeDriver_0).ExecuteScript(js, snippet);
            int n; int.TryParse(o == null ? "0" : o.ToString(), out n); return n;
        }
        catch { return 0; }
    }

    /// <summary>Sends text to a conversation. Returns "" on verified success, otherwise the failure reason.</summary>
    public static string Send(InboxSession s, string convId, string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "Nội dung trống";
        lock (s.Lock)
        {
            try
            {
                OpenThread(s, convId);
                IWebDriver drv = s.Chrome.ChromeDriver_0;
                IWebElement box = null;
                try { box = drv.FindElement(By.CssSelector("[role='main'] [role='textbox'][contenteditable='true']")); } catch { }
                if (box == null) return "Không thấy ô soạn tin nhắn";
                string snippet = text.Replace("\r", "").Split('\n')[0].Trim();
                if (snippet.Length > 40) snippet = snippet.Substring(0, 40);
                int before = CountText(s, snippet);
                ((IJavaScriptExecutor)drv).ExecuteScript("arguments[0].focus();", box);
                Thread.Sleep(300);
                bool first = true;
                foreach (string line in text.Replace("\r", "").Split('\n'))
                {
                    if (!first) new OpenQA.Selenium.Interactions.Actions(drv).KeyDown(Keys.Shift).SendKeys(Keys.Enter).KeyUp(Keys.Shift).Perform();
                    first = false;
                    if (line.Length > 0)
                    {
                        ((IJavaScriptExecutor)drv).ExecuteScript("arguments[0].focus();document.execCommand('insertText', false, arguments[1]);", box, line);
                    }
                }
                Thread.Sleep(500);
                string typed = (box.Text ?? "").Trim();
                if (typed == "") return "Không nhập được nội dung vào ô soạn tin";
                box.SendKeys(Keys.Enter);
                for (int i = 0; i < 12; i++)
                {
                    Thread.Sleep(1000);
                    string now = "";
                    try { now = (box.Text ?? "").Trim(); } catch (StaleElementReferenceException) { now = ""; }
                    if (now == "" && CountText(s, snippet) > before) return "";
                }
                return "Đã bấm gửi nhưng không thấy tin nhắn xuất hiện trong cuộc trò chuyện";
            }
            catch (Exception ex)
            {
                Commom.Log("InboxService.Send: " + ex.Message);
                return "Lỗi: " + ex.Message;
            }
        }
    }
}
