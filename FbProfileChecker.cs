using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;

public class FbProfileChecker
{
    private static readonly ConcurrentDictionary<string, Image> _avatarCache = new ConcurrentDictionary<string, Image>();

    public class ProfileResult
    {
        public bool Success { get; set; }
        public bool IsLive { get; set; }
        public string Uid { get; set; }
        public string Name { get; set; }
        public string AvatarUrl { get; set; }
        public bool HasAvatar { get; set; }
        public string ErrorMessage { get; set; }
    }

    public static string GetAvatarFolderPath()
    {
        string path = Path.Combine(Commom.smethod_95(), "avatar");
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }
        return path;
    }

    public static string GetAvatarFilePath(string uid)
    {
        return Path.Combine(GetAvatarFolderPath(), uid + ".png");
    }

    public static Image GetAvatarImage(string uid)
    {
        if (string.IsNullOrEmpty(uid)) return null;

        if (_avatarCache.TryGetValue(uid, out Image cached) && cached != null)
        {
            return cached;
        }

        string filePath = GetAvatarFilePath(uid);
        if (!File.Exists(filePath))
        {
            string jpgPath = Path.Combine(GetAvatarFolderPath(), uid + ".jpg");
            if (File.Exists(jpgPath)) filePath = jpgPath;
        }

        if (File.Exists(filePath))
        {
            try
            {
                byte[] bytes = File.ReadAllBytes(filePath);
                using (MemoryStream ms = new MemoryStream(bytes))
                {
                    using (Image temp = Image.FromStream(ms))
                    {
                        Image cloned = new Bitmap(temp);
                        _avatarCache[uid] = cloned;
                        return cloned;
                    }
                }
            }
            catch
            {
            }
        }

        return null;
    }

    public static void SetAvatarImage(string uid, Image img)
    {
        if (!string.IsNullOrEmpty(uid) && img != null)
        {
            _avatarCache[uid] = img;
        }
    }

    public static ProfileResult CheckProfile(string uid, string proxy = "", int proxyType = 0)
    {
        ProfileResult result = new ProfileResult
        {
            Uid = uid,
            Success = false,
            IsLive = false,
            Name = "",
            AvatarUrl = "",
            HasAvatar = false
        };

        if (string.IsNullOrWhiteSpace(uid))
        {
            result.ErrorMessage = "UID rỗng!";
            return result;
        }

        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            string urlMobile = "https://m.facebook.com/profile.php?id=" + uid.Trim();
            string html = RequestGet(urlMobile, proxy, proxyType, isMobile: true);

            string name = ExtractName(html);
            string avatarUrl = ExtractAvatarUrl(html);

            if (string.IsNullOrEmpty(name))
            {
                string urlWeb = "https://www.facebook.com/profile.php?id=" + uid.Trim();
                string htmlWeb = RequestGet(urlWeb, proxy, proxyType, isMobile: false);
                name = ExtractName(htmlWeb);
                if (string.IsNullOrEmpty(avatarUrl))
                {
                    avatarUrl = ExtractAvatarUrl(htmlWeb);
                }
            }

            bool isDie = string.IsNullOrEmpty(name)
                         || name.Equals("Facebook", StringComparison.OrdinalIgnoreCase)
                         || name.Contains("Đăng nhập")
                         || name.Contains("Log in")
                         || name.Contains("Page Not Found")
                         || name.Contains("Trang không tìm thấy")
                         || name.Contains("Lỗi")
                         || name.Contains("Error");

            if (isDie)
            {
                result.Success = true;
                result.IsLive = false;
                result.ErrorMessage = "Tài khoản Die hoặc không tìm thấy trang cá nhân!";
                return result;
            }

            result.Success = true;
            result.IsLive = true;
            result.Name = name;
            result.AvatarUrl = avatarUrl;

            // Tải và lưu avatar nếu có
            if (string.IsNullOrEmpty(avatarUrl) || avatarUrl.Contains("static.xx.fbcdn.net"))
            {
                avatarUrl = "https://graph.facebook.com/" + uid.Trim() + "/picture?type=large";
            }

            try
            {
                byte[] imgBytes = DownloadBytes(avatarUrl, proxy, proxyType);
                if (imgBytes != null && imgBytes.Length > 0)
                {
                    string savePath = GetAvatarFilePath(uid.Trim());
                    File.WriteAllBytes(savePath, imgBytes);
                    using (MemoryStream ms = new MemoryStream(imgBytes))
                    {
                        using (Image temp = Image.FromStream(ms))
                        {
                            Image cloned = new Bitmap(temp);
                            _avatarCache[uid.Trim()] = cloned;
                        }
                    }
                    result.HasAvatar = true;
                }
            }
            catch
            {
            }

            return result;
        }
        catch (Exception ex)
        {
            result.ErrorMessage = ex.Message;
            return result;
        }
    }

    private static string ExtractName(string html)
    {
        if (string.IsNullOrEmpty(html)) return "";

        string name = "";
        Match mOgTitle = Regex.Match(html, "property=\"og:title\"\\s+content=\"(.*?)\"", RegexOptions.IgnoreCase);
        if (mOgTitle.Success)
        {
            name = WebUtility.HtmlDecode(mOgTitle.Groups[1].Value).Trim();
        }

        if (string.IsNullOrEmpty(name))
        {
            Match mTitle = Regex.Match(html, "<title>(.*?)</title>", RegexOptions.IgnoreCase);
            if (mTitle.Success)
            {
                name = WebUtility.HtmlDecode(mTitle.Groups[1].Value).Trim();
            }
        }

        if (name.EndsWith(" | Facebook", StringComparison.OrdinalIgnoreCase))
        {
            name = name.Substring(0, name.Length - " | Facebook".Length).Trim();
        }

        return name;
    }

    private static string ExtractAvatarUrl(string html)
    {
        if (string.IsNullOrEmpty(html)) return "";

        Match mOgImg = Regex.Match(html, "property=\"og:image\"\\s+content=\"(.*?)\"", RegexOptions.IgnoreCase);
        if (mOgImg.Success)
        {
            return WebUtility.HtmlDecode(mOgImg.Groups[1].Value).Trim();
        }

        return "";
    }

    private static string RequestGet(string url, string proxy, int proxyType, bool isMobile)
    {
        try
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Timeout = 10000;
            request.ReadWriteTimeout = 10000;
            request.AllowAutoRedirect = true;

            if (isMobile)
            {
                request.UserAgent = "Mozilla/5.0 (iPhone; CPU iPhone OS 16_5 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/16.5 Mobile/15E148 Safari/604.1";
            }
            else
            {
                request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";
            }

            request.Headers["Accept-Language"] = "vi-VN,vi;q=0.9,en-US;q=0.8,en;q=0.7";
            request.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8";

            ApplyProxy(request, proxy, proxyType);

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                return reader.ReadToEnd();
            }
        }
        catch (WebException wex)
        {
            if (wex.Response != null)
            {
                try
                {
                    using (StreamReader reader = new StreamReader(wex.Response.GetResponseStream()))
                    {
                        return reader.ReadToEnd();
                    }
                }
                catch { }
            }
        }
        catch { }

        return "";
    }

    private static byte[] DownloadBytes(string url, string proxy, int proxyType)
    {
        try
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Timeout = 12000;
            request.ReadWriteTimeout = 12000;
            request.AllowAutoRedirect = true;
            request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36";

            ApplyProxy(request, proxy, proxyType);

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream stream = response.GetResponseStream())
            using (MemoryStream ms = new MemoryStream())
            {
                stream.CopyTo(ms);
                return ms.ToArray();
            }
        }
        catch
        {
            return null;
        }
    }

    private static void ApplyProxy(HttpWebRequest request, string proxy, int proxyType)
    {
        if (string.IsNullOrEmpty(proxy)) return;

        try
        {
            string[] parts = proxy.Trim().Split(':');
            if (parts.Length == 2)
            {
                request.Proxy = new WebProxy(parts[0], int.Parse(parts[1]));
            }
            else if (parts.Length == 4)
            {
                request.Proxy = new WebProxy(parts[0], int.Parse(parts[1]))
                {
                    Credentials = new NetworkCredential(parts[2], parts[3])
                };
            }
        }
        catch
        {
        }
    }
}
