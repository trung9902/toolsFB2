using System;
using System.IO;
using System.Linq;
using System.Net;
using Leaf.xNet;

public class RequestXNet
{
	internal Leaf.xNet.HttpRequest F089DBB3;

	public RequestXNet(string string_0 = "", string D5BC762E = "", string string_1 = "", int CE34D893 = 0)
	{
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
		if (D5BC762E == "")
		{
			D5BC762E = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/74.0.3729.131 Safari/537.36";
		}
		F089DBB3 = new Leaf.xNet.HttpRequest
		{
			KeepAlive = true,
			AllowAutoRedirect = true,
			Cookies = new CookieStorage(),
			UserAgent = D5BC762E
		};
		F089DBB3.AddHeader("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8");
		F089DBB3.AddHeader("Accept-Language", "en-US,en;q=0.9");
		F089DBB3.AddHeader("sec-fetch-site", "same-origin");
		if (string_0 != "")
		{
			method_3(string_0);
		}
		if (!(string_1 != ""))
		{
			return;
		}
		switch (string_1.Split(':').Count())
		{
		case 1:
			if (CE34D893 == 0)
			{
				F089DBB3.Proxy = HttpProxyClient.Parse("127.0.0.1:" + string_1);
			}
			else
			{
				F089DBB3.Proxy = Socks5ProxyClient.Parse("127.0.0.1:" + string_1);
			}
			break;
		case 2:
			if (CE34D893 == 0)
			{
				F089DBB3.Proxy = HttpProxyClient.Parse(string_1);
			}
			else
			{
				F089DBB3.Proxy = Socks5ProxyClient.Parse(string_1);
			}
			break;
		case 4:
			if (CE34D893 == 0)
			{
				F089DBB3.Proxy = new HttpProxyClient(string_1.Split(':')[0], Convert.ToInt32(string_1.Split(':')[1]), string_1.Split(':')[2], string_1.Split(':')[3]);
			}
			else
			{
				F089DBB3.Proxy = new Socks5ProxyClient(string_1.Split(':')[0], Convert.ToInt32(string_1.Split(':')[1]), string_1.Split(':')[2], string_1.Split(':')[3]);
			}
			break;
		case 3:
			break;
		}
	}

	public string E58EB99F(string string_0)
	{
		for (int i = 0; i < 5 && !Base.smethod_5(); i++)
		{
			try
			{
				F089DBB3.AddHeader("sec-fetch-site", "same-origin");
				return F089DBB3.Get(string_0).ToString();
			}
			catch (Exception ex)
			{
				string text = ex.ToString();
				try
				{
					if (!string.IsNullOrEmpty(F089DBB3.Response.ToString()))
					{
						text = F089DBB3.Response.ToString();
					}
				}
				catch
				{
				}
				if (text.Contains("A connection attempt failed because the connected party did not properly respond after a period of time"))
				{
					continue;
				}
			}
			break;
		}
		return "";
	}

	public byte[] method_0(string string_0)
	{
		try
		{
			return F089DBB3.Get(string_0).ToBytes();
		}
		catch (Exception)
		{
			return F089DBB3.Response.ToBytes();
		}
	}

	public string method_1(string string_0, string D9933526 = "", string CF01DE82 = "application/x-www-form-urlencoded")
	{
		for (int i = 0; i < 5 && !Base.smethod_5(); i++)
		{
			try
			{
				F089DBB3.AddHeader("sec-fetch-site", "same-origin");
				if (D9933526 == "" || CF01DE82 == "")
				{
					return F089DBB3.Post(string_0).ToString();
				}
				return F089DBB3.Post(string_0, D9933526, CF01DE82).ToString();
			}
			catch (Exception ex)
			{
				string text = ex.ToString();
				try
				{
					if (!string.IsNullOrEmpty(F089DBB3.Response.ToString()))
					{
						text = F089DBB3.Response.ToString();
					}
				}
				catch
				{
				}
				if (text.Contains("A connection attempt failed because the connected party did not properly respond after a period of time"))
				{
					continue;
				}
			}
			break;
		}
		return "";
	}

	public string E2028331(string string_0, string E4B8F894, string string_1, string[] string_2)
	{
		foreach (string text in string_2)
		{
			string[] array = text.Split(':');
			if (array.Count() > 1)
			{
				F089DBB3.AddHeader(array[0], array[1].Trim());
			}
		}
		return method_1(string_0, E4B8F894, string_1);
	}

	public string method_2(string string_0, string string_1)
	{
		for (int i = 0; i < 5 && !Base.smethod_5(); i++)
		{
			try
			{
				F089DBB3.AddHeader("offset", "0");
				F089DBB3.AddHeader("x-entity-length", new FileInfo(string_1).Length.ToString());
				F089DBB3.AddHeader("x-entity-name", Path.GetFileName(string_1));
				F089DBB3.AddHeader("x-entity-type", "image/jpeg");
				return F089DBB3.Post(string_0, new FileContent(string_1)).ToString();
			}
			catch (Exception ex)
			{
				string text = ex.ToString();
				try
				{
					if (!string.IsNullOrEmpty(F089DBB3.Response.ToString()))
					{
						text = F089DBB3.Response.ToString();
					}
				}
				catch
				{
				}
				if (text.Contains("A connection attempt failed because the connected party did not properly respond after a period of time"))
				{
					continue;
				}
			}
			break;
		}
		return "";
	}

	public void method_3(string string_0)
	{
		string[] array = string_0.Split(';');
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split('=');
			if (array3.Count() > 1)
			{
				try
				{
					F089DBB3.Cookies.Set(array3[0], array3[1]);
				}
				catch
				{
				}
			}
		}
	}

	public string method_4()
	{
		return F089DBB3.Cookies.ToString();
	}

	public string method_5()
	{
		return F089DBB3.Address.AbsoluteUri;
	}

	internal void D49E58B4(string string_0, string string_1)
	{
		F089DBB3.AddHeader(string_0, string_1);
	}
}
