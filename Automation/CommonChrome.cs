using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

public class CommonChrome
{
	public static void smethod_0(Chrome chrome_0, List<string> list_0)
	{
		List<string> list = new List<string>();
		int num = chrome_0.method_30("textarea");
		string text = "";
		for (int i = 0; i < num; i++)
		{
			if (list.Count == 0)
			{
				list = Commom.smethod_30(list_0);
			}
			text = list[Base.rd.Next(0, list.Count)];
			text = Commom.smethod_31(text);
			list.Remove(text);
			chrome_0.method_34("textarea|" + i);
			chrome_0.method_45(1, 2);
			chrome_0.method_22("textarea|" + i, text);
			chrome_0.method_45(1, 2);
		}
	}

	public static string smethod_1(Chrome FC175A00)
	{
		string text = FC175A00.method_14("var x='';document.querySelectorAll('[property=\"og:title\"]').length>0&&(x=document.querySelector('[property=\"og:title\"]').getAttribute('content')),''==x&&document.querySelectorAll('[data-gt] a').length>0&&(x=document.querySelector('[data-gt] a').innerText),''==x&&document.querySelectorAll('.actor').length>0&&(x=document.querySelector('.actor').innerText), x+''; return x;").ToString();
		if (text == "")
		{
			text = FC175A00.method_14("return document.title").ToString().Split('-', '|')[0].Trim();
		}
		return text;
	}

	public static string smethod_2(Chrome chrome_0)
	{
		return chrome_0.method_14("var x='';document.querySelectorAll('.overflowText').length>0&&(x=document.querySelector('.overflowText').innerText), x+''; return x;").ToString();
	}

	public static int smethod_3(Chrome chrome_0)
	{
		try
		{
			if (chrome_0 == null)
			{
				return -1;
			}
			int tickCount = Environment.TickCount;
			int num = 30;
			do
			{
				if (!chrome_0.CD930D04())
				{
					string text = chrome_0.GetURL();
					if (!text.StartsWith(chrome_0.method_25("https://mobile.facebook.com/home.php", text)) && !(text == chrome_0.method_25("https://mobile.facebook.com", text)))
					{
						if (!chrome_0.method_18("#feed_jewel a"))
						{
							chrome_0.method_12("https://mobile.facebook.com/home.php");
						}
						if (chrome_0.D7A424AE("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]"))
						{
							chrome_0.E11EB838("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]");
							if (chrome_0.D7A424AE("#qf_skip_dialog_skip_link", 5.0))
							{
								chrome_0.E11EB838("#qf_skip_dialog_skip_link");
							}
						}
						chrome_0.F8091028(1.0);
						continue;
					}
					return 1;
				}
				return -2;
			}
			while (Environment.TickCount - tickCount < num * 1000);
		}
		catch
		{
		}
		return 0;
	}

	public static int A7AED931(Chrome chrome_0)
	{
		try
		{
			if (chrome_0 != null)
			{
				if (chrome_0.CD930D04())
				{
					return -2;
				}
				chrome_0.method_12("https://mobile.facebook.com/watch/?ref=bookmarks");
				chrome_0.method_69();
			}
		}
		catch
		{
		}
		return 0;
	}

	public static int smethod_4(Chrome chrome_0)
	{
		chrome_0.method_12("https://mobile.facebook.com/messages/?folder=unread&ref=bookmarks");
		return 1;
	}

	public static int smethod_5(Chrome chrome_0)
	{
		try
		{
			if (chrome_0 != null)
			{
				chrome_0.method_12("https://mobile.facebook.com/browse/birthdays/");
				chrome_0.method_45(2, 5);
				return 1;
			}
		}
		catch
		{
		}
		return 0;
	}

	public static string C01C5FA0(Chrome AD8FFFBC, string string_0, string string_1 = "https://www.facebook.com")
	{
		try
		{
			AD8FFFBC.method_12(string_1);
			AD8FFFBC.method_39(string_0);
			AD8FFFBC.method_13();
			return AD8FFFBC.FE31BD92().ToString() ?? "";
		}
		catch
		{
		}
		return "0";
	}

	public static string smethod_6(Chrome chrome_0, string string_0)
	{
		string result = "";
		try
		{
			if (!chrome_0.GetURL().Contains("https://graph.facebook.com/"))
			{
				chrome_0.method_12("https://graph.facebook.com/");
			}
			string json = chrome_0.method_14("async function RequestGet() { var output = ''; try { var response = await fetch('https://graph.facebook.com/me?fields=id,birthday,name&access_token=" + string_0 + "'); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await RequestGet(); return c;");
			JObject jObject = JObject.Parse(json);
			return jObject["id"]!.ToString() + "|" + jObject["birthday"]!.ToString() + "|" + jObject["name"]!.ToString();
		}
		catch
		{
		}
		return result;
	}

	public static List<string> smethod_7(Chrome chrome_0)
	{
		List<string> list = new List<string>();
		try
		{
			if (!chrome_0.GetURL().Contains("https://mbasic.facebook.com/"))
			{
				chrome_0.method_12("https://mbasic.facebook.com/");
			}
			string input = chrome_0.method_14("async function GetListUidNameFriend() { var output = ''; try { var response = await fetch('https://mbasic.facebook.com/messages/'); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await GetListUidNameFriend(); return c;");
			int num = 1;
			string text = "";
			string text2 = "";
			do
			{
				MatchCollection matchCollection = Regex.Matches(input, "#fua\">(.*?)<");
				for (int i = 0; i < matchCollection.Count; i++)
				{
					try
					{
						text2 = matchCollection[i].Groups[1].Value.Replace("\"", "");
						text2 = WebUtility.HtmlDecode(text2);
						if (!list.Contains(text2))
						{
							list.Add(text2);
						}
					}
					catch
					{
					}
				}
				text = Regex.Match(input, "/messages/.pageNum=(.*?)\"").Value.Replace("amp;", "");
				input = chrome_0.method_14("async function GetListUidNameFriend() { var output = ''; try { var response = await fetch('https://mbasic.facebook.com" + text + "'); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await GetListUidNameFriend(); return c;");
				num++;
			}
			while (num < 5 && text != "");
		}
		catch
		{
		}
		return list;
	}

	public static List<string> smethod_8(Chrome chrome_0, int B7B1AEA6)
	{
		List<string> list = new List<string>();
		try
		{
			if (!chrome_0.GetURL().Contains("https://mbasic.facebook.com/"))
			{
				chrome_0.method_12("https://mbasic.facebook.com/");
			}
			string format = "https://mbasic.facebook.com/{0}/allactivity/?category_key=commentscluster&timestart={1}&timeend={2}";
			string text = chrome_0.method_14("return (document.cookie + ';').match(new RegExp('c_user=(.*?);'))[1]").ToString();
			string text2 = "";
			string text3 = "";
			string text4 = "";
			string text5 = "";
			MatchCollection matchCollection = null;
			List<string> list2 = new List<string>();
			for (int i = 0; i < B7B1AEA6; i++)
			{
				DateTime dateTime = DateTime.Now.AddMonths(2 - i);
				DateTime dateTime2 = DateTime.Now.AddMonths(1 - i);
				text2 = Commom.smethod_15(new DateTime(dateTime.Year, dateTime.Month, 1)).ToString();
				text3 = Commom.smethod_15(new DateTime(dateTime2.Year, dateTime2.Month, 1)).ToString();
				text4 = string.Format(format, text, text2, text3);
				list2.Add(text4);
			}
			for (int j = 0; j < list2.Count; j++)
			{
				text4 = list2[j];
				bool flag = false;
				do
				{
					flag = false;
					text5 = chrome_0.C604C58C(text4);
					text5 = WebUtility.HtmlDecode(text5);
					matchCollection = Regex.Matches(text5, "<span>(.*?)</h4>");
					for (int k = 0; k < matchCollection.Count; k++)
					{
						string value = matchCollection[k].Groups[1].Value;
						value = value.Substring(0, value.LastIndexOf('<'));
						MatchCollection matchCollection2 = Regex.Matches(value, "<(.*?)>");
						for (int l = 0; l < matchCollection2.Count; l++)
						{
							value = value.Replace(matchCollection2[l].Value, "");
						}
						if (value != "" && !list.Contains(value))
						{
							list.Add(value);
						}
					}
					if (Regex.IsMatch(text5, "/" + text + "/allactivity/\\?category_key=commentscluster&timeend(.*?)\""))
					{
						text4 = "https://mbasic.facebook.com" + Regex.Match(text5, "/" + text + "/allactivity/\\?category_key=commentscluster&timeend(.*?)\"").Value.Replace("\"", "");
						flag = true;
					}
				}
				while (flag);
			}
		}
		catch
		{
		}
		return list;
	}

	public static List<string> A0229E93(Chrome chrome_0, string string_0, string string_1, string string_2, int B7BAB2B9 = 20)
	{
		List<string> list = new List<string>();
		try
		{
			if (!chrome_0.GetURL().Contains("https://graph.facebook.com/"))
			{
				chrome_0.method_12("https://graph.facebook.com/");
			}
			string text = chrome_0.method_14("async function GetListUidNameFriend() { var output = ''; try { var response = await fetch('https://graph.facebook.com/" + string_0 + "/photos?fields=images&limit=" + B7BAB2B9 + "&access_token=" + string_2 + "'); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await GetListUidNameFriend(); return c;");
			JObject jObject = JObject.Parse(text);
			int num = 0;
			if (jObject != null && text.Contains("images"))
			{
				for (int i = 0; i < jObject["data"].Count(); i++)
				{
					num = jObject["data"]![i]!["images"].ToList().Count - 1;
					list.Add(string_0 + "*" + string_1 + "*" + jObject["data"]![i]!["images"]![num]!["source"]?.ToString() + "|" + jObject["data"]![i]!["images"]![num]!["width"]?.ToString() + "|" + jObject["data"]![i]!["images"]![num]!["height"]);
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public static List<string> BE13500C(Chrome chrome_0)
	{
		_ = chrome_0.A1BF36A2;
		List<string> result = new List<string>();
		try
		{
			string input = chrome_0.C604C58C("https://mbasic.facebook.com/pages/?viewallpywo=1");
			List<string> list = new List<string>();
			MatchCollection matchCollection = Regex.Matches(input, "page_suggestion_(\\d+)\"");
			foreach (Match item in matchCollection)
			{
				list.Add(item.Groups[1].Value);
			}
			List<string> list2 = new List<string>();
			matchCollection = Regex.Matches(input, "id=(\\d+)&");
			foreach (Match item2 in matchCollection)
			{
				list2.Add(item2.Groups[1].Value);
			}
			result = list.Except(list2).ToList();
		}
		catch (Exception)
		{
		}
		return result;
	}

	public static List<string> F8053122(Chrome chrome_0, bool FB9C1537 = false)
	{
		List<string> list = new List<string>();
		try
		{
			string propertyName = chrome_0.FB94939A();
			string text = chrome_0.method_41();
			if (!chrome_0.GetURL().Contains("https://www.facebook.com/api/graphql"))
			{
				chrome_0.method_12("https://www.facebook.com/api/graphql");
			}
			string json = chrome_0.method_14("async function RequestPost() { var output = ''; try { var response = await fetch('https://www.facebook.com/api/graphql', { method: 'POST', body: 'q=me(){friends}&fb_dtsg=" + text + "', headers: { 'Content-Type': 'application/x-www-form-urlencoded' } }); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await RequestPost(); return c;");
			JObject jObject = JObject.Parse(json);
			int num = jObject[propertyName]!["friends"]!["nodes"].Count();
			for (int i = 0; i < num; i++)
			{
				try
				{
					string text2 = jObject[propertyName]!["friends"]!["nodes"]![i]!["name"]!.ToString();
					if (FB9C1537)
					{
						if (Commom.D9AB3B82(text2))
						{
							list.Add(text2);
						}
					}
					else
					{
						list.Add(text2);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		if (list.Count == 0)
		{
			try
			{
				string text3 = chrome_0.FB001323();
				if (!chrome_0.GetURL().Contains("https://graph.facebook.com/"))
				{
					chrome_0.method_12("https://graph.facebook.com/");
				}
				string json2 = chrome_0.method_14("async function GetListUidNameFriend() { var output = ''; try { var response = await fetch('https://graph.facebook.com/me/friends?limit=5000&fields=name&access_token=" + text3 + "'); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await GetListUidNameFriend(); return c;");
				JObject jObject2 = JObject.Parse(json2);
				for (int j = 0; j < jObject2["data"].Count(); j++)
				{
					try
					{
						string text4 = jObject2["data"]![j]!["name"]!.ToString();
						if (FB9C1537)
						{
							if (Commom.D9AB3B82(text4))
							{
								list.Add(text4);
							}
						}
						else
						{
							list.Add(text4);
						}
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
		}
		return list;
	}

	public static string BD343C20(Chrome chrome_0)
	{
		return "";
	}
}
