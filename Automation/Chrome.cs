using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

public class Chrome
{
    public bool PreserveSession { get; set; }
    public bool ManualSessionLogin { get; set; }
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct B63F06A4
	{
		internal bool bool_0;

		internal Chrome A61E8287;

		internal bool bool_1;

		internal int int_0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Struct1
	{
		internal string string_0;
	}

	internal int D1154987;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal Process process_0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal Process process_1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal ChromeDriver D40B6F94;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool FA2F8F9F;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool D7BCDFAB;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool C7BDADBC;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal bool D68F1B00;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal bool bool_0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal string string_0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal int int_0;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal string B53A3008;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal Point C9040600;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal Point point_0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal bool FE0CAAB7;

	internal bool bool_1 = false;

	internal string string_1;

	internal int int_1;

	internal string string_2 = "";

	internal string D8B3A7B5 = "";

	internal string string_3 = "";

	internal string string_4 = "";

	internal string string_5 = "";

	internal string F9B9EB1F = "";

	internal string BFAF968B = "";

	internal string EB853E81 = "";

	internal string B6B71C81 = "";

	internal string string_6 = "";

	internal string DC011F35 = "";

	internal string string_7 = "";

	internal bool bool_2 = false;

	public Action<string> OnStatusUpdate = null;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal bool bool_3 = false;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool bool_4 = false;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal bool bool_5 = false;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal string DF115529;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal int D00F6EA9;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal string string_8;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal string string_9;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal string C0953CB5;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal bool bool_6;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal bool F3B1773A;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal string D0021FB0;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal double double_0;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	internal Point E983A69E;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal int int_2;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal string B586998D;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	internal FE33ED1C FB956D0D;

	internal Class59 class59_0;

	internal bool bool_7 = false;

	internal int int_3 = -1;

	internal bool bool_8 = false;

	internal int CF366839 = 0;

	internal int DF91F13B = 0;

	internal int AA3B0EAA = 0;

	internal int FC8813AF = 0;

	internal string ED0947B5 = "";

	public Process Process_0
	{
		[CompilerGenerated]
		get
		{
			return process_0;
		}
		[CompilerGenerated]
		set
		{
			process_0 = value;
		}
	}

	public Process Process_1
	{
		[CompilerGenerated]
		get
		{
			return process_1;
		}
		[CompilerGenerated]
		set
		{
			process_1 = value;
		}
	}

	public ChromeDriver ChromeDriver_0
	{
		[CompilerGenerated]
		get
		{
			return D40B6F94;
		}
		[CompilerGenerated]
		set
		{
			D40B6F94 = value;
		}
	}

	public bool Boolean_0
	{
		[CompilerGenerated]
		get
		{
			return FA2F8F9F;
		}
		[CompilerGenerated]
		set
		{
			FA2F8F9F = value;
		}
	}

	public bool Boolean_1
	{
		[CompilerGenerated]
		get
		{
			return D7BCDFAB;
		}
		[CompilerGenerated]
		set
		{
			D7BCDFAB = value;
		}
	}

	public bool Boolean_2
	{
		[CompilerGenerated]
		get
		{
			return C7BDADBC;
		}
		[CompilerGenerated]
		set
		{
			C7BDADBC = value;
		}
	}

	public bool Boolean_3
	{
		[CompilerGenerated]
		get
		{
			return D68F1B00;
		}
		[CompilerGenerated]
		set
		{
			D68F1B00 = value;
		}
	}

	public bool Boolean_4
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}

	public string String_0
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public int Int32_0
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	public string String_1
	{
		[CompilerGenerated]
		get
		{
			return B53A3008;
		}
		[CompilerGenerated]
		set
		{
			B53A3008 = value;
		}
	}

	public Point F5BA98AC
	{
		[CompilerGenerated]
		get
		{
			return C9040600;
		}
		[CompilerGenerated]
		set
		{
			C9040600 = value;
		}
	}

	public Point Point_0
	{
		[CompilerGenerated]
		get
		{
			return point_0;
		}
		[CompilerGenerated]
		set
		{
			point_0 = value;
		}
	}

	public bool Boolean_5
	{
		[CompilerGenerated]
		get
		{
			return FE0CAAB7;
		}
		[CompilerGenerated]
		set
		{
			FE0CAAB7 = value;
		}
	}

	public string AF336B2C
	{
		get
		{
			return string_1;
		}
		set
		{
			string_1 = value;
		}
	}

	public int CF8FD901
	{
		get
		{
			return int_1;
		}
		set
		{
			int_1 = value;
		}
	}

	public string B4208531
	{
		get
		{
			return string_2;
		}
		set
		{
			string_2 = value;
		}
	}

	public string C234EEAA
	{
		get
		{
			return D8B3A7B5;
		}
		set
		{
			D8B3A7B5 = value;
		}
	}

	public string A1BF36A2
	{
		get
		{
			return string_3;
		}
		set
		{
			string_3 = value;
		}
	}

	public string String_2
	{
		get
		{
			return string_4;
		}
		set
		{
			string_4 = value;
		}
	}

	public string F5812DA8
	{
		get
		{
			return string_5;
		}
		set
		{
			string_5 = value;
		}
	}

	public string F8A3B83F
	{
		get
		{
			return F9B9EB1F;
		}
		set
		{
			F9B9EB1F = value;
		}
	}

	public string ACBD1889
	{
		get
		{
			return BFAF968B;
		}
		set
		{
			BFAF968B = value;
		}
	}

	public string A70B4E96
	{
		get
		{
			return EB853E81;
		}
		set
		{
			EB853E81 = value;
		}
	}

	public string A990D886
	{
		get
		{
			return B6B71C81;
		}
		set
		{
			B6B71C81 = value;
		}
	}

	public string C72CBD25
	{
		get
		{
			return string_6;
		}
		set
		{
			string_6 = value;
		}
	}

	public string String_3
	{
		get
		{
			return DC011F35;
		}
		set
		{
			DC011F35 = value;
		}
	}

	public string F2B1E915
	{
		get
		{
			return string_7;
		}
		set
		{
			string_7 = value;
		}
	}

	public bool EE37E6A7
	{
		get
		{
			return bool_2;
		}
		set
		{
			bool_2 = value;
		}
	}

	public bool BF35E2B2
	{
		[CompilerGenerated]
		get
		{
			return bool_3;
		}
		[CompilerGenerated]
		set
		{
			bool_3 = value;
		}
	}

	public bool Boolean_6
	{
		[CompilerGenerated]
		get
		{
			return bool_4;
		}
		[CompilerGenerated]
		set
		{
			bool_4 = value;
		}
	}

	public bool DA248813
	{
		[CompilerGenerated]
		get
		{
			return bool_5;
		}
		[CompilerGenerated]
		set
		{
			bool_5 = value;
		}
	}

	public string A3A32284
	{
		[CompilerGenerated]
		get
		{
			return DF115529;
		}
		[CompilerGenerated]
		set
		{
			DF115529 = value;
		}
	}

	public int Int32_1
	{
		[CompilerGenerated]
		get
		{
			return D00F6EA9;
		}
		[CompilerGenerated]
		set
		{
			D00F6EA9 = value;
		}
	}

	public string DA9C9817
	{
		[CompilerGenerated]
		get
		{
			return string_8;
		}
		[CompilerGenerated]
		set
		{
			string_8 = value;
		}
	}

	public string A1277F87
	{
		[CompilerGenerated]
		get
		{
			return string_9;
		}
		[CompilerGenerated]
		set
		{
			string_9 = value;
		}
	}

	public string AC20011A
	{
		[CompilerGenerated]
		get
		{
			return C0953CB5;
		}
		[CompilerGenerated]
		set
		{
			C0953CB5 = value;
		}
	}

	public bool C63504A5
	{
		[CompilerGenerated]
		get
		{
			return bool_6;
		}
		[CompilerGenerated]
		set
		{
			bool_6 = value;
		}
	}

	public bool Boolean_7
	{
		[CompilerGenerated]
		get
		{
			return F3B1773A;
		}
		[CompilerGenerated]
		set
		{
			F3B1773A = value;
		}
	}

	public string String_4
	{
		[CompilerGenerated]
		get
		{
			return D0021FB0;
		}
		[CompilerGenerated]
		set
		{
			D0021FB0 = value;
		}
	}

	public double Double_0
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	public Point Point_1
	{
		[CompilerGenerated]
		get
		{
			return E983A69E;
		}
		[CompilerGenerated]
		set
		{
			E983A69E = value;
		}
	}

	public int Int32_2
	{
		[CompilerGenerated]
		get
		{
			return int_2;
		}
		[CompilerGenerated]
		set
		{
			int_2 = value;
		}
	}

	public string String_5
	{
		[CompilerGenerated]
		get
		{
			return B586998D;
		}
		[CompilerGenerated]
		set
		{
			B586998D = value;
		}
	}

	public FE33ED1C CA294803
	{
		[CompilerGenerated]
		get
		{
			return FB956D0D;
		}
		[CompilerGenerated]
		set
		{
			FB956D0D = value;
		}
	}

	public Chrome()
	{
		D1154987 = 0;
		Boolean_0 = false;
		Boolean_2 = false;
		Boolean_3 = true;
		Boolean_1 = false;
		String_0 = "";
		String_1 = "";
		F5BA98AC = new Point(300, 300);
		F5BA98AC = new Point(F5BA98AC.X, F5BA98AC.Y);
		A3A32284 = "";
		Int32_1 = 0;
		Point_0 = new Point(Point_0.X, Point_0.Y);
		DA9C9817 = "";
		Boolean_4 = false;
		A1277F87 = "";
		AC20011A = "data\\extension";
		C63504A5 = false;
		Point_1 = new Point(300, 300);
		CA294803 = FE33ED1C.AC3A1601;
		Boolean_7 = false;
		String_4 = "";
		Double_0 = 1.0;
		Boolean_5 = true;
	}

	public (bool success, string error) method_0()
	{
		int num = 3;
		bool item;
		while (true)
		{
			if (C5034B95.smethod_0("configGeneral").BDB80B23("sizeChrome").Contains("x"))
			{
				C63504A5 = true;
				string text = C5034B95.smethod_0("configGeneral").BDB80B23("sizeChrome").Substring(0, C5034B95.smethod_0("configGeneral").BDB80B23("sizeChrome").LastIndexOf('x'));
				int int32_ = Convert.ToInt32(C5034B95.smethod_0("configGeneral").BDB80B23("sizeChrome").Split('x')[2]);
				Point_1 = new Point(Convert.ToInt32(text.Split('x')[0]), Convert.ToInt32(text.Split('x')[1]));
				Int32_0 = int32_;
				String_0 = String_0;
			}
			A1277F87 = C5034B95.smethod_0("configGeneral").BDB80B23("txtLinkToOtherBrowser").Trim();
			Boolean_7 = C5034B95.smethod_0("configGeneral").method_3("ckbUsePortable");
			String_4 = C5034B95.smethod_0("configGeneral").BDB80B23("txtPathToPortableZip");
			if (!Boolean_0)
			{
				Boolean_0 = C5034B95.smethod_0("configGeneral").method_3("ckbHideBrowser");
			}
			if (BF35E2B2 || Boolean_6 || DA248813)
			{
				Boolean_2 = false;
				if (!BF35E2B2)
				{
					Boolean_0 = false;
				}
			}
			if (Boolean_0 && !ManualSessionLogin)
			{
				Boolean_2 = true;
			}
			item = false;
			try
			{
				ChromeOptions chromeOptions = new ChromeOptions();
				AA3B0EAA = F5BA98AC.X;
				FC8813AF = F5BA98AC.Y;
				CF366839 = Point_0.X;
				DF91F13B = Point_0.Y;
				chromeOptions.AddArguments("--window-size=" + F5BA98AC.X + "," + F5BA98AC.Y, "--window-position=" + Point_0.X + "," + Point_0.Y);
				chromeOptions.AddUserProfilePreference("profile.default_content_setting_values.geolocation", 0);
				if (Boolean_3)
				{
					chromeOptions.AddArgument("--mute-audio");
				}
				chromeOptions.AddArgument("--disable-blink-features=AutomationControlled");
				chromeOptions.AddAdditionalCapability("useAutomationExtension", false);
				chromeOptions.AddExcludedArgument("enable-automation");
				chromeOptions.AddUserProfilePreference("credentials_enable_service", false);
				chromeOptions.AddUserProfilePreference("profile.password_manager_enabled", false);
				if (Double_0 == 1.0)
				{
					Double_0 = (double)C5034B95.smethod_0("configGeneral").method_2("nudChromeScale", 100) * 1.0 / 100.0;
				}
				if (Double_0 != 1.0)
				{
					chromeOptions.AddArgument("--force-device-scale-factor=" + Double_0);
				}
				if (A1277F87 != "")
				{
					string text2 = A1277F87;
					if (!text2.EndsWith(".exe"))
					{
						text2 = (File.Exists(text2 + ".exe") ? (text2 + ".exe") : ((!File.Exists(text2 + "\\chrome.exe")) ? "" : (text2 + "\\chrome.exe")));
					}
					if (text2 != "" && File.Exists(text2))
					{
						chromeOptions.BinaryLocation = text2;
					}
				}
				if (Boolean_0 && !ManualSessionLogin)
				{
					chromeOptions.AddArgument("--headless=new");
				}
				if (Boolean_2)
				{
					chromeOptions.AddArgument("--blink-settings=imagesEnabled=false");
					chromeOptions.AddUserProfilePreference("profile.default_content_setting_values.images", 2);
				}
				else
				{
					chromeOptions.AddUserProfilePreference("profile.default_content_setting_values.images", 1);
				}
				if (!string.IsNullOrEmpty(String_1.Trim()))
				{
					if (!PreserveSession && !ProfileSession.Enabled && C5034B95.smethod_0("configInteractGeneral").method_3("ckbXoaProfile"))
					{
						Commom.DeleteFolder(String_1);
					}
					if (Boolean_7)
					{
						if (!Directory.Exists(String_1))
						{
							ZipFile.ExtractToDirectory(String_4, String_1);
						}
						chromeOptions.BinaryLocation = String_1 + "\\App\\Chrome-bin\\chrome.exe";
						ProfileCachePruner.SafePruneProfile(String_1 + "\\Data\\profile");
						chromeOptions.AddArgument("--user-data-dir=" + String_1 + "\\Data\\profile");
					}
					else
					{
						try
						{
							Directory.CreateDirectory(String_1);
							ProfileCachePruner.SafePruneProfile(String_1);
                            chromeOptions.AddArgument("--user-data-dir=" + Path.GetFullPath(String_1));
						}
						catch (Exception)
						{
						}
					}
				}
				if (Boolean_1 && !PreserveSession)
				{
					chromeOptions.AddArguments("--incognito");
				}
				if (AC20011A.Trim() != "")
				{
					if (!Directory.Exists(AC20011A))
					{
						Directory.CreateDirectory(AC20011A);
					}
					List<string> list = Commom.smethod_76(AC20011A);
					for (int i = 0; i < list.Count; i++)
					{
						chromeOptions.AddExtension(list[i]);
					}
				}
				if (!string.IsNullOrEmpty(DA9C9817.Trim()))
				{
					chromeOptions.AddArgument("--app=" + DA9C9817);
				}
				if (Boolean_4)
				{
					chromeOptions.AddArgument("--autoplay-policy=no-user-gesture-required");
				}
				chromeOptions.AddArguments(
					"--disable-background-networking",
					"--disable-bundled-ppapi-flash",
					"--disable-client-side-phishing-detection",
					"--disable-default-apps",
					"--disable-hang-monitor",
					"--disable-prompt-on-repost",
					"--disable-sync",
					"--disable-notifications",
					"--disable-dev-shm-usage",
					"--disable-rtc-smoothness-algorithm",
					"--disable-webrtc-hw-decoding",
					"--disable-webrtc-hw-encoding",
					"--disable-webrtc-multiple-routes",
					"--disable-webrtc-hw-vp8-encoding",
					"--enforce-webrtc-ip-permission-check",
					"--force-webrtc-ip-handling-policy=disable_non_proxied_udp",
					"--disable-infobars",
					"--disable-popup-blocking",
					"--no-default-browser-check",
					"--no-first-run",
					"--lang=en_US",
					"--hide-crash-restore-bubble",
					"--disable-gpu",
					"--disable-software-rasterizer",
					"--disable-accelerated-2d-canvas",
					"--disable-gpu-compositing",
					"--enable-low-end-device-mode",
					"--process-per-site",
					"--disable-blink-features=BlockCredentialedSubresources",
					"--js-flags=--max-old-space-size=256",
					"--renderer-process-limit=2",
					"--disable-features=CalculateNativeWinOcclusion,Translate,OptimizationHints,MediaRouter",
					"--disable-component-update",
					"--disable-breakpad",
					"--disable-domain-reliability",
					"--disk-cache-size=33554432",
					"--media-cache-size=16777216");
				if (!string.IsNullOrEmpty(String_0) && !BF35E2B2 && !Boolean_6)
				{
					chromeOptions.AddArgument("--user-agent=" + String_0);
				}
				string text3 = "";
				string proxyAuthExtensionDir = "";
				A3A32284 = A3A32284.Trim().TrimEnd(':');
				if (!string.IsNullOrEmpty(A3A32284))
				{
					if (A3A32284.Split(':').Length == 1)
					{
						A3A32284 = "127.0.0.1:" + A3A32284;
					}
					if (A3A32284.Split(':').Length == 4)
					{
						string[] arrayProxy = A3A32284.Split(':');
						proxyAuthExtensionDir = CreateProxyAuthExtension(arrayProxy[0], Convert.ToInt32(arrayProxy[1]), arrayProxy[2], arrayProxy[3], Int32_1);
					}
					else if (C5034B95.smethod_0("configGeneral").method_3("ckbUseExtensionProxy") && Directory.Exists(Commom.smethod_95() + "\\extension\\Proxy"))
					{
						chromeOptions.AddArgument("--load-extension=" + Commom.smethod_95() + "\\extension\\Proxy");
						text3 = method_1(Int32_1, A3A32284.Split(':')[0], Convert.ToInt32(A3A32284.Split(':')[1]));
					}
					else
					{
						chromeOptions.AddArgument("--proxy-server=" + ((Int32_1 == 0) ? "" : "socks5://") + A3A32284.Split(':')[0] + ":" + A3A32284.Split(':')[1]);
					}
				}
				if (C5034B95.smethod_0("configCheckpoint").method_3("ckbImage") && C5034B95.smethod_0("configCheckpoint").method_3("ckbQuayVideo"))
				{
					chromeOptions.AddArgument("--use-fake-ui-for-media-stream");
				}
				try
				{
					Commom.PatchChromeDriverCdc(Commom.smethod_95() + "\\chromedriver.exe");
				}
				catch {}
				ChromeDriverService chromeDriverService = ChromeDriverService.CreateDefaultService(Commom.smethod_95());
				if (!string.IsNullOrEmpty(chromeOptions.BinaryLocation))
				{
					string directoryName = Path.GetDirectoryName(chromeOptions.BinaryLocation);
					chromeDriverService = ((!File.Exists(directoryName + "\\chromedriver.exe")) ? ChromeDriverService.CreateDefaultService(Commom.smethod_95()) : ChromeDriverService.CreateDefaultService(directoryName));
				}
				bool flag = C5034B95.smethod_0("configGeneral").method_3("ckbGologin") && String_1 != "";
				bool flag2 = Class59.ED081E86();
				if (flag || flag2)
				{
					if (flag)
					{
						string path = (chromeOptions.BinaryLocation = C5034B95.smethod_0("configGeneral").BDB80B23("txtOrbitaPath"));
						chromeDriverService = ChromeDriverService.CreateDefaultService(Path.GetDirectoryName(path));
						string text5 = String_1 + "\\Default\\Preferences";
						if (!File.Exists(text5) || !File.ReadAllText(text5).Contains("gologin"))
						{
							Commom.smethod_79(String_1);
						}
						try
						{
							string text6 = "gologin\\" + string_2 + ".config";
							string text7 = File.ReadAllText(File.Exists(text6) ? text6 : text5);
							if (String_0 == "")
							{
								String_0 = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/113.0.0.0 Safari/537.36";
							}
							string value = Regex.Match(text7, "\"userAgent\":.*?\"(.*?)\"").Groups[1].Value;
							if (value != String_0)
							{
								text7 = text7.Replace(value, String_0);
							}
							string value2 = Regex.Match(text7, "\"proxy\":.*?\\{.*?\\},", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.CultureInvariant).Value;
							text7 = ((A3A32284.Split(':').Length != 4) ? text7.Replace(value2, "\"proxy\": { \"password\": \"\", \"username\": \"\" },") : text7.Replace(value2, "\"proxy\": { \"password\": \"" + A3A32284.Split(':')[3] + "\", \"username\": \"" + A3A32284.Split(':')[2] + "\" },"));
							File.WriteAllText(text5, text7);
							File.WriteAllText(text6, text7);
						}
						catch (Exception)
						{
						}
					}
					else if (flag2)
					{
						if (String_1 == "")
						{
							class59_0 = new Class59("temp_" + Commom.smethod_90());
						}
						else
						{
							class59_0 = new Class59(string_2);
						}
						class59_0.method_1(A3A32284, String_0);
					}
				}
				else
				{
					// chromeOptions.AddArgument("--disable-webrtc"); // Deprecated, triggers bot detection
					chromeOptions.AddUserProfilePreference("webrtc.ip_handling_policy", "disable_non_proxied_udp");
					chromeOptions.AddUserProfilePreference("webrtc.multiple_routes_enabled", false);
					chromeOptions.AddUserProfilePreference("webrtc.nonproxied_udp_enabled", false);
					if (String_1 != "")
					{
						Commom.E10A40B6(String_1 + "\\Default\\Preferences");
					}
					if (!C5034B95.smethod_0("configGeneral").method_3("ckbUseExtensionProxy") && A3A32284.Split(':').Length == 4)
					{
						if (File.Exists("extension\\proxy2.crx"))
						{
							try { chromeOptions.AddExtension("extension\\proxy2.crx"); } catch {}
						}
					}
				}
				List<string> list2 = new List<string>();
				if (!string.IsNullOrEmpty(proxyAuthExtensionDir) && Directory.Exists(proxyAuthExtensionDir))
				{
					list2.Add(proxyAuthExtensionDir);
				}
				if (C5034B95.smethod_0("configGeneral").method_3("ckbExtensionOmoCaptcha") && Directory.Exists("extension\\omocaptcha"))
				{
					list2.Add(Commom.smethod_95() + "\\extension\\omocaptcha");
				}
				if (AC20011A.Trim() != "")
				{
					List<string> list3 = Directory.GetDirectories(AC20011A).ToList();
					for (int j = 0; j < list3.Count; j++)
					{
						list2.Add(Commom.smethod_95() + "\\" + list3[j]);
					}
				}
				if (list2.Count > 0)
				{
					chromeOptions.AddArgument("--load-extension=" + string.Join(",", list2));
				}
				if (flag2)
				{
					string text8 = chromeOptions.Arguments.Select((string A22C9DBE) => A22C9DBE.Trim()).Aggregate("", (string string_0, string string_1) => string_0 + " " + (string_1.Contains(" ") ? ("\"" + string_1 + "\"") : string_1));
					text8 = text8.Replace("--no-sandbox", "");
					text8 = text8.Replace("--disable-web-security", "");
					text8 = text8.Replace("--ignore-certificate-errors", "");
					text8 = text8.Replace("--disable-blink-features=BlockCredentialedSubresources", "");
					text8 = text8.Replace("--disable-blink-features=AutomationControlled", "");
					text8 = text8.Replace("--enable-blink-features=ShadowDOMV0", "");
					text8 = text8.Trim() + " ";
					if (text8.Contains("--proxy-server="))
					{
						text8 = text8.Replace(Regex.Match(text8, "--proxy-server=(.*?) ").Value, "");
					}
					if (text8.Contains("--user-data-dir="))
					{
						text8 = text8.Replace(Regex.Match(text8, "--user-data-dir=(.*?) ").Value, "");
					}
					text8 = Regex.Replace(text8, "\\s+", " ").Trim();
					class59_0.method_2(text8);
					if (string.IsNullOrEmpty(class59_0.string_1))
					{
						return (item, class59_0.A99A612B());
					}
					chromeDriverService = ChromeDriverService.CreateDefaultService(Path.GetDirectoryName(class59_0.string_1), Path.GetFileName(class59_0.string_1));
					chromeOptions = new ChromeOptions();
					chromeOptions.DebuggerAddress = class59_0.string_0;
				}
				chromeDriverService.HideCommandPromptWindow = true;
				ChromeDriver_0 = new ChromeDriver(chromeDriverService, chromeOptions, TimeSpan.FromMinutes(3.0));
				Process_1 = Process.GetProcessById(chromeDriverService.ProcessId);
				ChromeDriver_0.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(3.0);
				ChromeDriver_0.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60.0);
				ChromeDriver_0.Manage().Timeouts().AsynchronousJavaScript = TimeSpan.FromSeconds(60.0);
				String_5 = ChromeDriver_0.SessionId.ToString();
				Int32_2 = chromeDriverService.Port;
				Boolean_5 = false;
				ApplyStealthCDP();
				if (!Boolean_0)
				{
					A3A60133();
				}
				if (flag || flag2)
				{
					method_53(F5BA98AC.X, F5BA98AC.Y);
					method_51(Point_0.X, Point_0.Y);
				}
				else if (C5034B95.smethod_0("configGeneral").method_3("ckbUseExtensionProxy"))
				{
					for (int k = 0; k < 4; k++)
					{
						if (!D7A424AE("textarea[id=\"proxyConfig\"]", 5.0))
						{
							method_13();
							item = false;
							continue;
						}
						if (text3 != "")
						{
							method_14("document.querySelector(\"#proxyConfig\").value = `" + text3 + "`;\r\ndocument.querySelector(\"#import\").click();");
						}
						break;
					}
				}
				else if (A3A32284.Split(':').Length == 4)
				{
					if (string.IsNullOrEmpty(proxyAuthExtensionDir))
					{
						while (true)
						{
							method_14("document.title=\"proxyauth=" + A3A32284 + "\"");
							int num2 = C5034B95.smethod_0("configGeneral").method_2("nudDelayCheckIP");
							F8091028((num2 >= 3) ? num2 : 3);
							method_12("https://ifconfig.co/ip");
							if (!(AFACE5B4() == "<html><head></head><body></body></html>"))
							{
								break;
							}
							method_12("chrome://extensions/");
							string text9 = "document.querySelector('extensions-manager').shadowRoot.querySelector('#toolbar').shadowRoot.querySelector('#devMode')";
							if (method_14("return " + text9 + ".checked").ToLower() == "false")
							{
								method_14(text9 + ".click()");
							}
							string text10 = "document.querySelector('extensions-manager').shadowRoot.querySelector('#items-list').shadowRoot.querySelector('extensions-item').shadowRoot.querySelector('#enableToggle')";
							if (method_14("return " + text10 + ".checked").ToLower() == "false")
							{
								method_14(text10 + ".click()");
								continue;
							}
							A4B307B3(60);
							num--;
							if (num <= 0)
							{
								return (item, "Proxy yêu cầu User/Pass!");
							}
							goto end_IL_00d4;
						}
					}
					item = true;
				}
				if (C5034B95.smethod_0("configGeneral").method_3("ckbExtensionOmoCaptcha"))
				{
					method_12("https://omocaptcha.com/?api_key=" + C5034B95.smethod_0("configCheckpoint").BDB80B23("txtCaptcha_4"));
					F8091028(3.0);
				}
				item = true;
				break;
				end_IL_00d4:;
			}
			catch (Exception ex3)
			{
				if (PreserveSession && (ex3.Message.IndexOf("user data directory is already in use", StringComparison.OrdinalIgnoreCase) >= 0
                    || ex3.Message.IndexOf("Chrome has crashed", StringComparison.OrdinalIgnoreCase) >= 0))
                    return (false, "Profile đang mở hoặc Chrome chưa đóng hoàn toàn. Đóng cửa sổ của profile rồi thử lại.");
				if (ex3.ToString().Contains("This version of ChromeDriver only supports Chrome version") ||
					(ex3.ToString().Contains("session not created") && ex3.ToString().Contains("Chrome version")))
				{
					try
					{
						var updateRes = ChromeDriverUpdater.UpdateChromeDriver(Commom.smethod_95());
						if (updateRes.success)
						{
							num--;
							if (num > 0)
							{
								A4B307B3(10);
								Thread.Sleep(1500);
								continue;
							}
						}
					}
					catch { }
					return (item, "Update chromedriver");
				}
				if (!ex3.ToString().Contains("ChromeDriver is assuming that Chrome has crashed") && !ex3.ToString().Contains("user data directory is already in use"))
				{
					goto IL_125e;
				}
				num--;
				if (num <= 0)
				{
					goto IL_125e;
				}
				Commom.B2B23807(B4208531);
				goto end_IL_11f4;
				IL_125e:
				if (ex3 is ThreadAbortException || (!PreserveSession && ex3.ToString().Contains("session timed out after")))
				{
					// user pressed Stop (or the session never came up): do not leave a blank 'data:,' Chrome / chromedriver behind
					try { if (class59_0 != null) class59_0.method_3(); } catch {}
					try { if (Process_0 != null && !Process_0.HasExited) Process_0.Kill(); } catch {}
					try { if (Process_1 != null && !Process_1.HasExited) Process_1.Kill(); } catch {}
				}
				method_46(ex3, "chrome.Open()");
				break;
				end_IL_11f4:;
			}
		}
		return (item, "");
	}

	private string method_1(int int_4, string string_10, int F71A5A9D, string string_11 = "", string string_12 = "")
	{
		string text = (int_4 == 1) ? "socks5" : "http";
		return $"{{\"scheme\": \"{text}\", \"host\": \"{string_10}\", \"port\": \"{F71A5A9D}\", \"username\": \"{string_11}\", \"password\": \"{string_12}\"}}";
	}

	private string CreateProxyAuthExtension(string host, int port, string user, string pass, int proxyType = 0)
	{
		try
		{
			string scheme = (proxyType == 1) ? "socks5" : "http";
			string safeHost = host.Replace(".", "_").Replace(":", "_");
			string extDir = Path.Combine(Commom.smethod_95(), "extension", "auth_" + safeHost + "_" + port);
			if (!Directory.Exists(extDir))
			{
				Directory.CreateDirectory(extDir);
			}
			string manifest = "{\n  \"version\": \"1.0.0\",\n  \"manifest_version\": 2,\n  \"name\": \"LushCare Proxy Auth\",\n  \"permissions\": [\"proxy\", \"tabs\", \"unlimitedStorage\", \"storage\", \"<all_urls>\", \"webRequest\", \"webRequestBlocking\"],\n  \"background\": { \"scripts\": [\"background.js\"] },\n  \"minimum_chrome_version\": \"22.0.0\"\n}";
			string bg = "var config = {\n  mode: 'fixed_servers',\n  rules: {\n    singleProxy: {\n      scheme: '" + scheme + "',\n      host: '" + host + "',\n      port: parseInt(" + port + ")\n    },\n    bypassList: ['localhost', '127.0.0.1']\n  }\n};\nchrome.proxy.settings.set({value: config, scope: 'regular'}, function() {});\nchrome.webRequest.onAuthRequired.addListener(\n  function(details) {\n    return {\n      authCredentials: {\n        username: '" + user + "',\n        password: '" + pass + "'\n      }\n    };\n  },\n  {urls: ['<all_urls>']},\n  ['blocking']\n);\n";
			File.WriteAllText(Path.Combine(extDir, "manifest.json"), manifest);
			File.WriteAllText(Path.Combine(extDir, "background.js"), bg);
			return extDir;
		}
		catch
		{
			return "";
		}
	}

	private void ApplyStealthCDP()
	{
		try
		{
			if (string.IsNullOrEmpty(String_5) || Int32_2 <= 0)
			{
				return;
			}

			string script = "(function() { " +
				"const makeNative = (fn, name) => { try { Object.defineProperty(fn, 'name', { value: name, configurable: true }); const fnToString = () => 'function ' + name + '() { [native code] }'; Object.defineProperty(fn, 'toString', { value: fnToString, configurable: true, writable: true }); } catch(e){} return fn; }; " +
				"try { const proto = Object.getPrototypeOf(navigator); delete proto.webdriver; delete navigator.webdriver; Object.defineProperty(proto, 'webdriver', { get: () => undefined, configurable: true, enumerable: false }); } catch(e){} " +
				"try { if (!window.chrome) { window.chrome = {}; } window.chrome.app = { isInstalled: false, InstallState: { DISABLED: 'disabled', INSTALLED: 'installed', NOT_INSTALLED: 'not_installed' }, RunningState: { CANNOT_RUN: 'cannot_run', READY_TO_RUN: 'ready_to_run', RUNNING: 'running' } }; window.chrome.runtime = window.chrome.runtime || { OnInstalledReason: { CHROME_UPDATE: 'chrome_update', INSTALL: 'install', SHARED_MODULE_UPDATE: 'shared_module_update', UPDATE: 'update' } }; window.chrome.csi = makeNative(function() { return { startE: Date.now(), onloadT: Date.now() + 50, pageT: 50.5, tran: 15 }; }, 'csi'); window.chrome.loadTimes = makeNative(function() { const now = Date.now() / 1000; return { commitLoadTime: now, connectionInfo: 'http/1.1', finishDocumentLoadTime: now + 0.1, finishLoadTime: now + 0.2, firstPaintAfterLoadTime: 0, firstPaintTime: now + 0.05, navigationType: 'Other', npnNegotiatedProtocol: 'unknown', requestTime: now - 0.1, startLoadTime: now - 0.1, wasAlternateProtocolAvailable: false, wasFetchedViaSpdy: false, wasNpnNegotiated: false }; }, 'loadTimes'); } catch(e){} " +
				"try { const fakePlugins = [{ name: 'PDF Viewer', filename: 'internal-pdf-viewer', description: 'Portable Document Format' }, { name: 'Chrome PDF Viewer', filename: 'internal-pdf-viewer', description: 'Portable Document Format' }, { name: 'Chromium PDF Viewer', filename: 'internal-pdf-viewer', description: 'Portable Document Format' }]; Object.defineProperty(navigator, 'plugins', { get: () => { const arr = [...fakePlugins]; arr.item = (i) => fakePlugins[i] || null; arr.namedItem = (name) => fakePlugins.find(p => p.name === name) || null; arr.refresh = () => {}; return arr; }, configurable: true }); } catch(e){} " +
				"try { Object.defineProperty(navigator, 'languages', { get: () => ['en-US', 'en', 'vi-VN', 'vi'], configurable: true }); } catch(e){} " +
				"try { const origQuery = window.navigator.permissions.query; if (origQuery) { const fakeQuery = function(parameters) { return (parameters && parameters.name === 'notifications') ? Promise.resolve({ state: Notification.permission, onchange: null }) : origQuery.apply(this, arguments); }; window.navigator.permissions.query = makeNative(fakeQuery, 'query'); } } catch(e){} " +
				"try { if (window.RTCPeerConnection) { const OrigRTC = window.RTCPeerConnection; const PatchedRTC = function(config, constraints) { if (config && config.iceServers) { config.iceTransportPolicy = 'relay'; } const pc = new OrigRTC(config, constraints); const origAddIceCandidate = pc.addIceCandidate; pc.addIceCandidate = function(candidate) { if (!candidate || !candidate.candidate) return Promise.resolve(); if (candidate.candidate.includes('typ host') || candidate.candidate.includes('typ srflx')) { return Promise.resolve(); } return origAddIceCandidate.apply(this, arguments); }; return pc; }; PatchedRTC.prototype = OrigRTC.prototype; window.RTCPeerConnection = makeNative(PatchedRTC, 'RTCPeerConnection'); } } catch(e){} " +
				"try { if (window.CanvasRenderingContext2D) { const origGetImageData = CanvasRenderingContext2D.prototype.getImageData; CanvasRenderingContext2D.prototype.getImageData = function(x, y, w, h) { const res = origGetImageData.apply(this, arguments); if (res && res.data && res.data.length > 3) { res.data[0] = (res.data[0] ^ 1); } return res; }; } } catch(e){} " +
				"try { if (navigator.userAgentData) { Object.defineProperty(navigator, 'userAgentData', { get: () => ({ brands: [{ brand: 'Not(A:Brand', version: '24' }, { brand: 'Chromium', version: '131' }, { brand: 'Google Chrome', version: '131' }], mobile: false, platform: 'Windows', getHighEntropyValues: (hints) => Promise.resolve({ brands: [{ brand: 'Not(A:Brand', version: '24' }, { brand: 'Chromium', version: '131' }, { brand: 'Google Chrome', version: '131' }], mobile: false, platform: 'Windows', platformVersion: '15.0.0', architecture: 'x86', bitness: '64', model: '' }) }), configurable: true }); } } catch(e){} " +
				"})();";

			JObject payload = new JObject
			{
				["cmd"] = "Page.addScriptToEvaluateOnNewDocument",
				["params"] = new JObject
				{
					["source"] = script
				}
			};

			string url = $"http://127.0.0.1:{Int32_2}/session/{String_5}/chromium/send_command_and_get_result";
			HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
			request.Method = "POST";
			request.ContentType = "application/json;charset=utf-8";
			request.Timeout = 5000;
			byte[] bytes = System.Text.Encoding.UTF8.GetBytes(payload.ToString());
			request.ContentLength = bytes.Length;
			using (Stream stream = request.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
			}
			using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
			{
			}
		}
		catch
		{
		}
	}

	public void method_2()
	{
		if (!CD930D04() && !E184CD03())
		{
			User32Helper.ShowWindow(Process_0.MainWindowHandle, 6);
		}
	}

	public bool CD930D04()
	{
		if (Boolean_5)
		{
			return true;
		}
		if (Process_0 != null && Process_0.HasExited)
		{
			Boolean_5 = true;
		}
		return Boolean_5;
	}

	public bool E184CD03()
	{
		return Base.smethod_5();
	}

	public string AFACE5B4()
	{
		if (CD930D04() || E184CD03())
		{
			return "";
		}
		try
		{
			return ChromeDriver_0.PageSource;
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return "";
	}

	private string method_3(string string_10)
	{
		string_10 = string_10.Replace("\\", "\\\\\\\\");
		string_10 = string_10.Replace("'", "\\'");
		string_10 = string_10.Replace("\n", "\\\\n");
		return string_10;
	}

	private string method_4(bool C7157C07)
	{
		return C7157C07.ToString().ToLower();
	}

	private bool B1A19F3D(string string_10)
	{
		if (string.IsNullOrEmpty(string_10)) return false;
		string trimmed = string_10.Trim();
		return trimmed.StartsWith("/") || trimmed.StartsWith("//") || trimmed.StartsWith("(/") || (trimmed.StartsWith("(") && trimmed.Contains("//"));
	}

	public string A7B8E3A5(string string_10)
	{
		if (string.IsNullOrEmpty(string_10)) return "null";
		if (B1A19F3D(string_10))
		{
			string escapedXpath = string_10.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "");
			return $"(document.evaluate(\"{escapedXpath}\", document, null, XPathResult.FIRST_ORDERED_NODE_TYPE, null).singleNodeValue)";
		}

		string[] array = string_10.Split('|');
		string parentSel = array[0].Trim().Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "");
		int parentIdx = 0;
		string childSel = "";
		int childIdx = 0;

		if (array.Length >= 2)
		{
			int.TryParse(array[1].Trim(), out parentIdx);
		}
		if (array.Length >= 3)
		{
			childSel = array[2].Trim().Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "");
		}
		if (array.Length >= 4)
		{
			int.TryParse(array[3].Trim(), out childIdx);
		}

		if (string.IsNullOrEmpty(childSel))
		{
			if (array.Length == 1)
			{
				return $"(document.querySelector(\"{parentSel}\"))";
			}
			return $"(document.querySelectorAll(\"{parentSel}\")[{parentIdx}])";
		}
		else
		{
			return $"(document.querySelectorAll(\"{parentSel}\")[{parentIdx}] ? document.querySelectorAll(\"{parentSel}\")[{parentIdx}].querySelectorAll(\"{childSel}\")[{childIdx}] : null)";
		}
	}

	public string B9BE8807(string C6163892, string string_10)
	{
		return method_14("return " + A7B8E3A5(C6163892) + ".getAttribute('" + string_10 + "')");
	}

	public string method_5(string string_10)
	{
		return method_14("return " + A7B8E3A5(string_10) + ".value");
	}

	public string method_6(string string_10)
	{
		return method_14("return " + A7B8E3A5(string_10) + ".innerText");
	}

	public string D3901939(string string_10)
	{
		return method_14("return " + A7B8E3A5(string_10) + ".innerHTML");
	}

	public string method_7(string E21E4006)
	{
		return method_14("return " + A7B8E3A5(E21E4006) + ".outerHTML");
	}

	public void method_8(int DAB3F7B4)
	{
		try
		{
			if (ChromeDriver_0 != null && !CD930D04() && !E184CD03())
			{
				HumanScroll.ScrollNewsfeed(ChromeDriver_0, DAB3F7B4, null);
			}
			else
			{
				method_14("window.scrollBy({ top: " + DAB3F7B4 + ",behavior: 'smooth'});");
			}
		}
		catch
		{
			method_14("window.scrollBy({ top: " + DAB3F7B4 + ",behavior: 'smooth'});");
		}
	}

	public string method_9()
	{
		return method_14("return navigator.userAgent");
	}

	public bool F4AC0516(string string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			IWebElement webElement = A022661F(string_10);
			webElement.SendKeys(OpenQA.Selenium.Keys.ArrowDown);
			return true;
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return false;
	}

	public string GetURL()
	{
		if (CD930D04() || E184CD03())
		{
			return "";
		}
		try
		{
			return ChromeDriver_0.Url;
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return "";
	}

	private string method_11(string string_10)
	{
		if (string_10.Contains("locale=en_US"))
		{
			return string_10;
		}
		if (string_10.Contains("locale="))
		{
			return Regex.Replace(string_10, "locale=[^&]*", "locale=en_US");
		}
		if (string_10.EndsWith("#"))
		{
			string_10 = string_10.TrimEnd('#');
		}
		if (string_10.Contains("?"))
		{
			return string_10 + "&locale=en_US";
		}
		return string_10 + "?locale=en_US";
	}

	public void method_12(string string_10, bool FC3A841F = false)
	{
		bool flag = false;
		if (FC3A841F)
		{
			string_10 = method_11(string_10);
		}
		for (int i = 0; i < 2 && !CD930D04() && !E184CD03(); i++)
		{
			try
			{
				if (i == 0)
				{
					ChromeDriver_0.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(5.0);
				}
				else
				{
					ChromeDriver_0.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60.0);
				}
				ChromeDriver_0.Navigate().GoToUrl(string_10);
				flag = true;
			}
			catch (Exception exception_)
			{
				method_46(exception_);
				continue;
			}
			break;
		}
		ChromeDriver_0.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60.0);
		if (flag && !CD930D04())
		{
			method_82();
			method_59();
			DismissFacebookPopups();
		}
	}

	public void method_13()
	{
		try
		{
			ChromeDriver_0.Navigate().Refresh();
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
	}

	public void F7221F34(int int_4 = 1)
	{
		try
		{
			for (int i = 0; i < int_4; i++)
			{
				if (CD930D04())
				{
					break;
				}
				if (E184CD03())
				{
					break;
				}
				ChromeDriver_0.Navigate().Back();
				F8091028(1.0);
			}
		}
		catch (Exception exception_)
		{
			method_46(exception_, "chrome.GotoBackPage()");
		}
	}

	public string method_14(string string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return "";
		}
		try
		{
			string text = ChromeDriver_0.ExecuteScript(string_10)?.ToString();
			return text ?? "";
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return "";
	}

	public string method_15(double double_1, List<string> D7892609)
	{
		if (CD930D04() || E184CD03() || D7892609 == null || D7892609.Count == 0)
		{
			return "";
		}
		try
		{
			int tickCount = Environment.TickCount;
			while (true)
			{
				for (int i = 0; i < D7892609.Count; i++)
				{
					string sel = D7892609[i];
					if (string.IsNullOrEmpty(sel)) continue;
					try
					{
						string dom = A7B8E3A5(sel);
						string res = method_14("return " + dom + "!=null;");
						if (res.ToLower() == "true")
						{
							return sel;
						}
					}
					catch { }
				}

				if (!((double)(Environment.TickCount - tickCount) >= double_1 * 1000.0))
				{
					Thread.Sleep(500);
					continue;
				}
				break;
			}
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return "";
	}

	public bool method_16(int int_4, string[] string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		string text = method_15(int_4, string_10.ToList());
		if (text == "")
		{
			return false;
		}
		bool result;
		if (!(result = method_18(text)))
		{
			result = method_21(text);
		}
		return result;
	}

	public bool DA2A8C96(int int_4 = 0, params string[] string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		string text = method_15(int_4, string_10.ToList());
		if (text == "")
		{
			return false;
		}
		return method_21(text);
	}

	public bool E11EB838(string string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			IWebElement onElement = ChromeDriver_0.FindElement(By.CssSelector(string_10));
			new Actions(ChromeDriver_0).Click(onElement).Perform();
			return true;
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return false;
	}

	public bool method_17(string string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		if (!method_18(string_10))
		{
			return method_21(string_10);
		}
		return true;
	}

	public IWebElement A022661F(string string_10)
	{
		if (B1A19F3D(string_10))
		{
			return ChromeDriver_0.FindElement(By.XPath(string_10));
		}
		string cssSelectorToFind = "";
		string text = "";
		int index = 0;
		int index2 = 0;
		string[] array = string_10.Split('|');
		switch (array.Length)
		{
		case 1:
			cssSelectorToFind = array[0].Trim();
			break;
		case 2:
			cssSelectorToFind = array[0].Trim();
			index = Convert.ToInt32(array[1].Trim());
			break;
		case 3:
			cssSelectorToFind = array[0].Trim();
			index = Convert.ToInt32(array[1].Trim());
			text = array[2].Trim();
			break;
		case 4:
			cssSelectorToFind = array[0].Trim();
			index = Convert.ToInt32(array[1].Trim());
			text = array[2].Trim();
			index2 = Convert.ToInt32(array[3].Trim());
			break;
		}
		if (text == "")
		{
			return ChromeDriver_0.FindElements(By.CssSelector(cssSelectorToFind))[index];
		}
		return ChromeDriver_0.FindElements(By.CssSelector(cssSelectorToFind))[index].FindElements(By.CssSelector(text))[index2];
	}

	public bool method_18(string string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			IWebElement webElement = A022661F(string_10);
			try
			{
				webElement.Click();
			}
			catch (Exception clickEx)
			{
				Commom.Log("method_18 Click lỗi (" + clickEx.GetType().Name + "): " + (clickEx.Message.Length > 220 ? clickEx.Message.Substring(0, 220) : clickEx.Message) + " -> thử bấm bằng JS");
				ChromeDriver_0.ExecuteScript("arguments[0].scrollIntoView({block:'center'});arguments[0].click();", webElement);
			}
			return true;
		}
		catch (Exception exception_)
		{
			Commom.Log("method_18 lỗi: " + exception_.Message);
			method_46(exception_);
		}
		return false;
	}

	public bool method_19(string D88CF43E)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			method_20(D88CF43E);
			return method_18(D88CF43E);
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return false;
	}

	public bool method_20(string AA32FEA9, int B59A84BE = 1)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			if (!method_34(AA32FEA9))
			{
				return false;
			}
			F8091028(B59A84BE);
			return true;
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return false;
	}

	public bool method_21(string string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			ChromeDriver_0.ExecuteScript(A7B8E3A5(string_10) + ".click()");
			return true;
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return false;
	}

	public bool B623741C(string string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		method_14(A7B8E3A5(string_10) + ".play()");
		return true;
	}

	public bool method_22(string string_10, string string_11)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			string_11 = Commom.smethod_31(string_11);
			IWebElement webElement = A022661F(string_10);
			if (webElement == null)
			{
				return false;
			}

			string tagName = "";
			string isCe = "";
			try
			{
				tagName = (webElement.TagName ?? "").ToLower();
				isCe = (webElement.GetAttribute("contenteditable") ?? "").ToLower();
			}
			catch { }

			if (isCe == "true" || tagName == "div")
			{
				bool pasted = false;
				try
				{
					webElement.Click();
					F8091028(0.2);
					webElement.SendKeys(OpenQA.Selenium.Keys.Control + "a");
					F8091028(0.1);

					Thread staThread = new Thread(() =>
					{
						try
						{
							Clipboard.Clear();
							Clipboard.SetDataObject(string_11, true, 5, 100);
						}
						catch { }
					});
					staThread.SetApartmentState(ApartmentState.STA);
					staThread.IsBackground = true;
					staThread.Start();
					staThread.Join(1000);

					webElement.SendKeys(OpenQA.Selenium.Keys.Control + "v");
					F8091028(0.3);
					pasted = true;
				}
				catch (Exception pasteEx) { Commom.Log("method_22 paste lỗi: " + pasteEx.Message); }

				if (pasted)
				{
					try
					{
						string typedNow = (Convert.ToString(ChromeDriver_0.ExecuteScript("return (arguments[0].innerText||arguments[0].value||'').trim();", webElement)) ?? "");
						if (typedNow == "")
						{
							Commom.Log("method_22: dán không có chữ -> nhập bằng JS");
							pasted = false;
						}
					}
					catch { }
				}
				if (!pasted && ChromeDriver_0 != null)
				{
					ChromeDriver_0.ExecuteScript(@"
						var el = arguments[0];
						var val = arguments[1];
						el.focus();
						if (document.queryCommandSupported && document.queryCommandSupported('insertText')) {
							document.execCommand('insertText', false, val);
						} else {
							el.innerText = val;
							el.dispatchEvent(new Event('input', { bubbles: true }));
							el.dispatchEvent(new Event('change', { bubbles: true }));
						}
					", webElement, string_11);
				}
				return true;
			}

			if (Commom.A01DE9AB(string_11))
			{
				method_18(string_10);
				if (ChromeDriver_0 != null)
				{
					ChromeDriver_0.ExecuteScript(@"
						var el = arguments[0];
						var val = arguments[1];
						var proto = (el.tagName === 'TEXTAREA') ? window.HTMLTextAreaElement.prototype : window.HTMLInputElement.prototype;
						var desc = Object.getOwnPropertyDescriptor(proto, 'value');
						if (desc && desc.set) {
							desc.set.call(el, val);
						} else {
							el.value = val;
						}
						el.dispatchEvent(new Event('input', { bubbles: true }));
						el.dispatchEvent(new Event('change', { bubbles: true }));
					", webElement, string_11);
				}
				else
				{
					string_11 = string_11.Replace("\r\n", "*rr*nn").Replace("\n", "*rr*nn");
					string_11 = string_11.Replace("*rr*nn", "\\r\\n").Replace("\"", "\\\"");
					method_14(A7B8E3A5(string_10) + ".value=\"" + string_11 + "\"");
				}
				webElement.SendKeys(" ");
			}
			else
			{
				try
				{
					if (ChromeDriver_0 != null && !CD930D04() && !E184CD03())
					{
						HumanTyping.TypeLikeHuman(ChromeDriver_0, webElement, string_11, 15, 45);
					}
					else
					{
						webElement.SendKeys(string_11);
					}
				}
				catch
				{
					webElement.SendKeys(string_11);
				}
				if (string_11.Contains(" "))
				{
					webElement.SendKeys(" ");
				}
			}
			return true;
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return false;
	}

	public bool method_23(string F209B519, string string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		method_14(A7B8E3A5(F209B519) + ".value = '" + string_10.Replace("'", "\\'") + "'");
		return true;
	}

	public bool AE3408BC(string string_10, string string_11, bool E01F871E = false)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		string_10 = method_3(string_10);
		string_11 = method_3(string_11);
		string text = RunCodeChrome("SendKeys2('" + string_10 + "','" + string_11 + "', " + method_4(E01F871E) + ")");
		return text.ToLower() == "true";
	}

	public bool method_24(string string_10, string string_11)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			IWebElement webElement = A022661F(string_10);
			webElement.SendKeys(string_11);
			return true;
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return false;
	}

	public bool F217FA96(string string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			IWebElement webElement = A022661F(string_10);
			webElement.SendKeys(OpenQA.Selenium.Keys.Enter);
			return true;
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return false;
	}

	public string method_25(string url, string currentUrl = "")
	{
		if (CD930D04() || E184CD03())
		{
			return "";
		}
		if (currentUrl == "")
		{
			currentUrl = GetURL();
		}
		string newValue = GetDomainFb(currentUrl);
		string oldValue = GetDomainFb(url);
		return url.Replace(oldValue, newValue);
	}

	public string GetDomainFb(string string_10 = "")
	{
		if (CD930D04() || E184CD03())
		{
			return "";
		}
		if (string_10 == "")
		{
			string_10 = GetURL();
		}
		return Regex.Match(string_10, "https://(.*?)facebook.com").Value;
	}

	public string GetLinkFromId(string IdOrLink, string domainFb = "https://mobile.facebook.com")
	{
		return RunCodeChrome("GetLinkFromId('" + IdOrLink + "','" + domainFb + "')");
	}

	public bool method_27(string string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		string_10 = method_3(string_10);
		string text = RunCodeChrome("IsElementVisible('" + string_10 + "')");
		return text == "true";
	}

	public bool method_28(string string_10, string string_11, double double_1, bool C1BF9231 = true, double double_2 = 0.1)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			if (C1BF9231)
			{
				method_18(string_10);
				F8091028(double_2);
				EB2B3FB0(string_10);
			}
			switch (C5034B95.smethod_0("configGeneral").method_2("tocDoGoVanBan"))
			{
			case 2:
				ChromeDriver_0.FindElement(By.CssSelector(string_10)).SendKeys(string_11);
				break;
			case 0:
			case 1:
			{
				IWebElement webElement = A022661F(string_10);
				for (int i = 0; i < string_11.Length; i++)
				{
					webElement.SendKeys(string_11[i].ToString());
					if (double_1 > 0.0)
					{
						int num = Convert.ToInt32(double_1 * 1000.0);
						if (num < 100)
						{
							num = 100;
						}
						Thread.Sleep(Base.rd.Next(num, num + 50));
					}
				}
				break;
			}
			}
		}
		catch (Exception exception_)
		{
			method_46(exception_);
			return false;
		}
		return true;
	}

	public bool F9820F3E(string BA3D1E2C)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			IWebElement webElement = A022661F(BA3D1E2C);
			webElement.SendKeys(OpenQA.Selenium.Keys.Backspace);
			return true;
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return false;
	}

	public bool method_29(string B91FD9AA)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			IWebElement webElement = A022661F(B91FD9AA);
			webElement.SendKeys(OpenQA.Selenium.Keys.Control + "a");
			return true;
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return false;
	}

	public bool EB2B3FB0(string CB3F1A9D)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			IWebElement webElement = A022661F(CB3F1A9D);
			webElement.Clear();
			return true;
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return false;
	}

	public bool EEB5149C(string AE1DB21B)
	{
		if (CD930D04())
		{
			return false;
		}
		method_29(AE1DB21B);
		F9820F3E(AE1DB21B);
		return true;
	}

	public int method_30(string string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return 0;
		}
		int result = 0;
		try
		{
			object scriptRes = ((!B1A19F3D(string_10)) ? ChromeDriver_0.ExecuteScript("return document.querySelectorAll('" + string_10.Replace("'", "\\'") + "').length+''") : ChromeDriver_0.ExecuteScript("return document.evaluate('count(" + string_10.Replace("'", "\\'") + ")', document, null, XPathResult.NUMBER_TYPE, null).numberValue"));
			if (scriptRes != null)
			{
				int.TryParse(scriptRes.ToString(), out result);
			}
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return result;
	}

	public bool method_31(string string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		method_14(A7B8E3A5(string_10) + ".remove();");
		return true;
	}

	public bool D7A424AE(string string_10, double double_1 = 0.0)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			string text = A7B8E3A5(string_10);
			int tickCount = Environment.TickCount;
			while (true)
			{
				if (!(method_14("return " + text + "!=null").ToLower() == "true"))
				{
					if (!CD930D04() && !E184CD03())
					{
						if (!((double)(Environment.TickCount - tickCount) >= double_1 * 1000.0))
						{
							F8091028(1.0);
							continue;
						}
						break;
					}
					return false;
				}
				return true;
			}
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return false;
	}

	public bool E821BD02(string string_10, double double_1 = 0.0)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		string_10 = string_10.ToLower();
		return D7A424AE("//*[translate(text(), 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz')=\"" + string_10 + "\"]", double_1);
	}

	public bool method_32(int int_4, int int_5)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		method_14($"window.scrollTo({{ left: {int_4}, top: {int_5}, behavior: 'smooth' }});");
		return true;
	}

	public bool method_33(string F939F393, int AA8B9D12)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			string text = A7B8E3A5(F939F393);
			int tickCount = Environment.TickCount;
			while (true)
			{
				if (!(method_14("return " + text + "!=null").ToLower() == "false"))
				{
					if (!CD930D04() && !E184CD03())
					{
						if (Environment.TickCount - tickCount < AA8B9D12 * 1000)
						{
							F8091028(1.0);
							continue;
						}
						break;
					}
					return false;
				}
				return true;
			}
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return false;
	}

	public bool method_34(string D8164E38)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		method_14(A7B8E3A5(D8164E38) + ".scrollIntoView({ behavior: 'smooth', block: 'center'});");
		return true;
	}

	public bool method_35(string string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		if (!method_36(string_10))
		{
			return method_34(string_10);
		}
		return true;
	}

	public bool method_36(string EDB13716, int int_4 = 0)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		EDB13716 = method_3(EDB13716);
		string text = RunCodeChrome($"IsElementOnScreen('{EDB13716}',{int_4})");
		return text.ToLower() == "true";
	}

	public bool A4B307B3(int C123C431 = 10)
	{
		try
		{
			Thread thread = new Thread((ThreadStart)delegate
			{
				try
				{
					if (class59_0 != null)
					{
						class59_0.method_3();
					}
					ChromeDriver_0.Quit();
					if (class59_0 != null && class59_0.C1B1B61F.StartsWith("temp_"))
					{
						Class59.smethod_3(class59_0.C61C311D);
					}
				}
				catch (Exception)
				{
				}
			});
			thread.IsBackground = true;
			thread.Start();
			if (!thread.Join(C123C431 * 1000))
			{
				thread.Abort();
			}
		}
		catch
		{
		}
		try
		{
			if (Process_1 != null && !Process_1.HasExited)
			{
				List<int> childPids = Commom.GetChildProcessIds(Process_1.Id);
				foreach (int pid in childPids)
				{
					try
					{
						Process child = Process.GetProcessById(pid);
						if (!child.HasExited) child.Kill();
					}
					catch {}
				}
			}
			if (Process_0 != null && !Process_0.HasExited)
			{
				Process_0.Kill();
			}
			if (Process_1 != null && !Process_1.HasExited)
			{
				Process_1.Kill();
			}
		}
		catch
		{
		}
		Process_0 = null;
		Process_1 = null;
		Boolean_5 = true;
		if (!PreserveSession && !string.IsNullOrEmpty(String_1.Trim()) && C5034B95.smethod_0("configInteractGeneral").method_3("ckbXoaProfile"))
		{
			for (int i = 0; i < 10; i++)
			{
				if (Commom.DeleteFolder(String_1))
				{
					break;
				}
				Commom.smethod_52(1.0);
			}
		}
		return true;
	}

	public bool method_37()
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			new Actions(ChromeDriver_0).KeyDown(OpenQA.Selenium.Keys.Shift).SendKeys(OpenQA.Selenium.Keys.ArrowUp).SendKeys(OpenQA.Selenium.Keys.ArrowUp)
				.SendKeys(OpenQA.Selenium.Keys.ArrowUp)
				.SendKeys(OpenQA.Selenium.Keys.Delete)
				.KeyUp(OpenQA.Selenium.Keys.Shift)
				.Build()
				.Perform();
		}
		catch (Exception exception_)
		{
			method_46(exception_);
			return false;
		}
		return true;
	}

	public int method_38(string string_10, string BBA1401C)
	{
		bool flag = false;
		if (CD930D04() || E184CD03())
		{
			return -2;
		}
		try
		{
			Screenshot screenshot = ((ITakesScreenshot)ChromeDriver_0).GetScreenshot();
			screenshot.SaveAsFile(string_10 + (string_10.EndsWith("\\") ? "" : "\\") + BBA1401C + ".png");
			flag = true;
		}
		catch (Exception exception_)
		{
			method_46(exception_, "chrome.ScreenCapture(" + string_10 + "," + BBA1401C + ")");
		}
		return flag ? 1 : 0;
	}

	public bool method_39(string C0B9E0A0, string DE09EC8A = ".facebook.com")
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			string[] array = C0B9E0A0.Split(';');
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.Trim() != "")
				{
					string[] array3 = text.Split('=');
					if (array3.Count() > 1 && array3[0].Trim() != "")
					{
						OpenQA.Selenium.Cookie cookie = null;
						cookie = new OpenQA.Selenium.Cookie(array3[0].Trim(), text.Substring(text.IndexOf('=') + 1).Trim(), DE09EC8A, "/", DateTime.Now.AddDays(10.0));
						ChromeDriver_0.Manage().Cookies.AddCookie(cookie);
					}
				}
			}
			BE160BA0("i_user");
			return true;
		}
		catch (Exception exception_)
		{
			method_46(exception_, "chrome.AddCookieIntoChrome(" + C0B9E0A0 + "," + DE09EC8A + ")");
		}
		return false;
	}

	public bool BE160BA0(string A5312207)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			ChromeDriver_0.Manage().Cookies.DeleteCookieNamed(A5312207);
			return true;
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
		return false;
	}

	public string method_40(string string_10 = "facebook")
	{
		string text = "";
		try
		{
			OpenQA.Selenium.Cookie[] array = ChromeDriver_0.Manage().Cookies.AllCookies.ToArray();
			OpenQA.Selenium.Cookie[] array2 = array;
			foreach (OpenQA.Selenium.Cookie cookie in array2)
			{
				if (cookie.Domain.Contains(string_10))
				{
					text = text + cookie.Name + "=" + cookie.Value + ";";
				}
			}
		}
		catch (Exception exception_)
		{
			method_46(exception_, "chrome.GetCookieFromChrome(" + string_10 + ")");
		}
		return text;
	}

	public string FB94939A()
	{
		return Regex.Match(method_40(), "c_user=(\\d+)").Groups[1].Value;
	}

	public string method_41()
	{
		return method_66("Getfb_dtsg");
	}

	public bool method_42(string string_10 = "", bool D709A3A9 = true)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			method_14("window.open('" + string_10 + "', '_blank').focus();");
			if (D709A3A9)
			{
				ChromeDriver_0.SwitchTo().Window(ChromeDriver_0.WindowHandles.Last());
			}
		}
		catch (Exception exception_)
		{
			method_46(exception_, $"chrome.OpenNewTab({string_10},{D709A3A9})");
			return false;
		}
		return true;
	}

	public bool B810BF0C()
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			ChromeDriver_0.Close();
		}
		catch (Exception exception_)
		{
			method_46(exception_, "chrome.CloseCurrentTab()");
			return false;
		}
		return true;
	}

	public bool method_43()
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			ChromeDriver_0.SwitchTo().Window(ChromeDriver_0.WindowHandles.First());
		}
		catch (Exception exception_)
		{
			method_46(exception_, "chrome.SwitchToFirstTab()");
			return false;
		}
		return true;
	}

	public bool method_44()
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			ChromeDriver_0.SwitchTo().Window(ChromeDriver_0.WindowHandles.Last());
		}
		catch (Exception exception_)
		{
			method_46(exception_, "chrome.SwitchToLastTab()");
			return false;
		}
		return true;
	}

	public void F8091028(double double_1)
	{
		double_1 = Math.Floor(double_1);
		for (int i = 0; (double)i < double_1; i++)
		{
			if (CD930D04())
			{
				break;
			}
			if (E184CD03())
			{
				break;
			}
			Commom.smethod_52(1.0);
		}
	}

	public void method_45(int F8079B95, int F1ADBDB8)
	{
		int num = method_50(F8079B95, F1ADBDB8);
		F8091028(num);
	}

	public void method_46(Exception exception_0, string string_10 = "")
	{
		try
		{
			if (exception_0 != null && (exception_0.ToString().Contains("timed out") || exception_0.ToString().Contains("disconnected") || exception_0.ToString().Contains("Unable to connect to the remote server") || exception_0.ToString().Contains("target window already closed")))
			{
				Boolean_5 = true;
			}
			if (!(string_10 == "chrome.Open()"))
			{
				return;
			}
			if (!Directory.Exists("log"))
			{
				Directory.CreateDirectory("log");
			}
			if (!Directory.Exists("log\\html"))
			{
				Directory.CreateDirectory("log\\html");
			}
			if (!Directory.Exists("log\\images"))
			{
				Directory.CreateDirectory("log\\images");
			}
			Random random = new Random();
			string text = DateTime.Now.Day + "_" + DateTime.Now.Month + "_" + DateTime.Now.Year + "_" + DateTime.Now.Hour + "_" + DateTime.Now.Minute + "_" + DateTime.Now.Second + "_" + random.Next(1000, 9999);
			if (ChromeDriver_0 != null)
			{
				string contents = method_14("var markup = document.documentElement.innerHTML;return markup;").ToString();
				method_38("log\\images\\", text);
				File.WriteAllText("log\\html\\" + text + ".html", contents);
			}
			using StreamWriter streamWriter = new StreamWriter("log\\log.txt", append: true);
			streamWriter.WriteLine("-----------------------------------------------------------------------------");
			streamWriter.WriteLine("Date: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
			streamWriter.WriteLine("File: " + text);
			if (string_10 != "")
			{
				streamWriter.WriteLine("Error: " + string_10);
			}
			streamWriter.WriteLine();
			if (exception_0 != null)
			{
				streamWriter.WriteLine("Type: " + exception_0.GetType().FullName);
				streamWriter.WriteLine("Message: " + exception_0.Message);
				streamWriter.WriteLine("StackTrace: " + exception_0.StackTrace);
				exception_0 = exception_0.InnerException;
			}
		}
		catch
		{
		}
	}

	public bool method_47(string AC18AC19, string string_10)
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			new SelectElement(ChromeDriver_0.FindElement(By.CssSelector(AC18AC19))).SelectByValue(string_10);
		}
		catch (Exception exception_)
		{
			method_46(exception_);
			return false;
		}
		return true;
	}

	public void B63706AA()
	{
		int num = ChromeDriver_0.WindowHandles.Count();
		if (num > 1)
		{
			for (int i = 0; i < num - 1; i++)
			{
				method_43();
				B810BF0C();
			}
			method_43();
		}
	}

	public void DC9244BF()
	{
		int num = ChromeDriver_0.WindowHandles.Count();
		if (num > 1)
		{
			for (int i = 0; i < num - 1; i++)
			{
				method_44();
				B810BF0C();
			}
			method_43();
		}
	}

	private bool A3A60133()
	{
		try
		{
			if (Process_0 != null && !Process_0.HasExited)
			{
				return true;
			}
			if (Process_1 != null && !Process_1.HasExited)
			{
				List<int> childPids = Commom.GetChildProcessIds(Process_1.Id);
				foreach (int pid in childPids)
				{
					try
					{
						Process child = Process.GetProcessById(pid);
						if (!child.HasExited && child.ProcessName.ToLower().Contains("chrome"))
						{
							Process_0 = child;
							return true;
						}
					}
					catch {}
				}
			}
			B63706AA();
			string string_0 = "";
			for (int i = 0; i < 10; i++)
			{
				if (E184CD03())
				{
					break;
				}
				try
				{
					try
					{
						string_0 = ChromeDriver_0.CurrentWindowHandle;
					}
					catch
					{
						string_0 = Commom.B820DC86(15, "a_A_0");
					}
					if (string_0 != "")
					{
						for (int j = 0; j < 3; j++)
						{
							method_14("document.title='" + string_0 + "'");
							F8091028(1.0);
							Process_0 = (from A21A0E2E in Process.GetProcessesByName("chrome")
								where A21A0E2E.MainWindowTitle.Contains(string_0)
								select A21A0E2E).FirstOrDefault();
							if (Process_0 != null)
							{
								return true;
							}
						}
						DC9244BF();
					}
				}
				catch (Exception exception_)
				{
					method_46(exception_);
				}
				F8091028(1.0);
			}
		}
		catch (Exception exception_2)
		{
			method_46(exception_2);
		}
		return false;
	}

	public bool A084051A()
	{
		string text = GetURL();
		if (text.Contains("checkpoint/disabled"))
		{
			return false;
		}
		string text2 = GetDomainFb(text);
		text = method_14("async function Request(){try{let a=await fetch(\"" + text2 + "/me\"),b=\"\";return a.ok&&(b=a.url),b}catch{}}var c=await Request();return c").ToString();
		if (text.Contains("checkpoint/disabled") || text.Contains("828281030927956") || text.Contains("1501092823525282"))
		{
			return false;
		}
		bool flag = false;
		List<string> list = method_14("arrAction = []; document.querySelectorAll('form[method]').forEach(e => arrAction.push(e.getAttribute('action'))); return arrAction.join('|');").ToString().Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (!list[i].StartsWith("/a/home.php?") && !list[i].StartsWith("/search/?") && !list[i].StartsWith("/composer/mbasic/?"))
			{
				if (list[i].Equals("/logout.php?button_location=settings&button_name=logout") && CommonRequest.BC9215A7(B4208531).StartsWith("1"))
				{
					flag = true;
					break;
				}
				continue;
			}
			flag = true;
			break;
		}
		if (!flag)
		{
			text2 = GetDomainFb();
			string text3 = C604C58C(text2 + "/home.php").ToString();
			flag = text3.Contains("href=\"/menu/bookmarks/") && text3.Contains("id=\"mbasic_logout_button\"");
		}
		return flag;
	}

	public string C604C58C(string string_10)
	{
		return RunCodeChrome("RequestGet('" + string_10 + "')");
	}

	public string method_48(string string_10, string string_11)
	{
		return RunCodeChrome("RequestPost('" + string_10 + "','" + string_11 + "')");
	}

	internal int method_49(string string_10 = "en_US")
	{
		string text = "";
		for (int i = 0; i < 3; i++)
		{
			text = RunCodeChrome("SetFbLanguage('" + string_10 + "')");
			if (!(text == "0"))
			{
				break;
			}
		}
		int result = 0;
		int.TryParse(text, out result);
		return result;
	}

	public int method_50(int int_4, int F4960BA6)
	{
		return Base.rd.Next(int_4, F4960BA6 + 1);
	}

	public void method_51(int int_4 = 0, int D9A54580 = 0)
	{
		if (!CD930D04() && !E184CD03())
		{
			try
			{
				CF366839 = ChromeDriver_0.Manage().Window.Position.X;
				DF91F13B = ChromeDriver_0.Manage().Window.Position.Y;
				ChromeDriver_0.Manage().Window.Position = new Point(int_4, D9A54580);
			}
			catch (Exception exception_)
			{
				method_46(exception_);
			}
		}
	}

	public void method_52()
	{
		if (!CD930D04() && !E184CD03())
		{
			try
			{
				ChromeDriver_0.Manage().Window.Position = new Point(CF366839, DF91F13B);
			}
			catch (Exception exception_)
			{
				method_46(exception_);
			}
		}
	}

	public void method_53(int int_4 = 500, int int_5 = 700)
	{
		// Never resize the user's split-screen Chrome window.
		return;
		if (int_4 < F5BA98AC.X || int_5 < F5BA98AC.Y)
		{
			return;
		}
		if (int_4 >= 500 && int_5 >= 700)
		{
			bool_7 = true;
		}
		if (CD930D04() || E184CD03())
		{
			return;
		}
		try
		{
			Size currentSize = ChromeDriver_0.Manage().Window.Size;
			if (currentSize.Width >= int_4 && currentSize.Height >= int_5)
			{
				AA3B0EAA = 0;
				FC8813AF = 0;
				return;
			}
			AA3B0EAA = currentSize.Width;
			FC8813AF = currentSize.Height;
			ChromeDriver_0.Manage().Window.Size = new Size(int_4, int_5);
			if (bool_1)
			{
				method_51(-10, -30);
			}
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
	}

	public void method_54()
	{
		return;
		if (AA3B0EAA < F5BA98AC.X || FC8813AF < F5BA98AC.Y || CD930D04() || E184CD03())
		{
			return;
		}
		try
		{
			ChromeDriver_0.Manage().Window.Size = new Size(AA3B0EAA, FC8813AF);
			if (bool_1)
			{
				method_51(-10, -30);
			}
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
	}

	internal string method_55(string string_10)
	{
		string text = "";
		List<string> list = new List<string> { "Like", "Love", "Care", "Haha", "Wow", "Sad", "Angry" };
		if (int.TryParse(string_10.Split('|').ToList().smethod_8(), out int index) && index >= 0 && index < list.Count)
		{
			text = list[index];
		}
		else
		{
			text = list.First();
		}
		return ReactionTrayXPath(text);
	}

	internal static string ReactionTrayXPath(string reactionEn)
	{
		string vn;
		switch (reactionEn)
		{
		case "Like":
			vn = "Thích";
			break;
		case "Love":
			vn = "Yêu thích";
			break;
		case "Care":
			vn = "Thương thương";
			break;
		case "Sad":
			vn = "Buồn";
			break;
		case "Angry":
			vn = "Phẫn nộ";
			break;
		default:
			vn = reactionEn;
			break;
		}
		return "//*[(@aria-label=\"Reactions\" or @aria-label=\"Cảm xúc\") and not(ancestor::*/@hidden)]//*[contains(@aria-label,\"" + reactionEn + "\") or contains(@aria-label,\"" + vn + "\")]";
	}

	private List<string> EF32BE86(List<string> EE81D6BC)
	{
		List<string> list_1 = new List<string>();
		try
		{
			int F1385F89 = 0;
			int num = ((EE81D6BC.Count < 100) ? EE81D6BC.Count : 100);
			string B3ACAC34 = method_40();
			string CF01B21E = method_9();
			string string_0 = A3A32284;
			int DE1F8939 = Int32_1;
			int num2 = 0;
			while (num2 < EE81D6BC.Count)
			{
				if (F1385F89 < num)
				{
					Interlocked.Increment(ref F1385F89);
					int int_0 = num2++;
					Thread thread = new Thread((ThreadStart)delegate
					{
						try
						{
							bool flag = false;
							string text = EE81D6BC[int_0].Split('|')[0];
							RequestXNet requestXNet = new RequestXNet(B3ACAC34, CF01B21E, string_0, DE1F8939);
							string text2 = requestXNet.E58EB99F("https://mbasic.facebook.com/groups/" + text + "/madminpanel");
							if (text2.Contains("/help/contact/571927962827151") || text2.Contains("madminpanel/pending/"))
							{
								flag = true;
							}
							lock (list_1)
							{
								list_1.Add(EE81D6BC[int_0] + "|" + flag);
							}
						}
						catch
						{
						}
						Interlocked.Decrement(ref F1385F89);
					});
					thread.IsBackground = true;
					thread.Start();
				}
				else
				{
					Application.DoEvents();
					Thread.Sleep(200);
				}
			}
			while (F1385F89 > 0)
			{
				Application.DoEvents();
				Thread.Sleep(1000);
			}
		}
		catch
		{
		}
		return list_1;
	}

	public List<string> method_56(bool bool_9)
	{
		List<string> list = new List<string>();
		try
		{
			method_40();
			string text = FB94939A();
			if (!bool_9)
			{
				string input = C604C58C(GetDomainFb() + "/help/");
				string value = Regex.Match(input, Commom.smethod_50("ImR0c2dfYWciOnsidG9rZW4iOiIoLio/KSI=")).Groups[1].Value;
				if (value == "")
				{
					value = Regex.Match(input, "\"async_get_token\":\"(.*?)\"").Groups[1].Value;
				}
				if (value == "")
				{
					input = C604C58C("https://www.facebook.com/help");
					value = Regex.Match(input, Commom.smethod_50("ImR0c2dfYWciOnsidG9rZW4iOiIoLio/KSI=")).Groups[1].Value;
					if (value == "")
					{
						value = Regex.Match(input, "\"async_get_token\":\"(.*?)\"").Groups[1].Value;
					}
				}
				string string_ = "https://www.facebook.com/ajax/typeahead/first_degree.php?fb_dtsg_ag=" + value + "&filter%5B0%5D=group&viewer=" + text + "&__user=" + text + "&__a=1&__dyn=&__comet_req=0&jazoest=26581";
				input = C604C58C(string_).Replace("for (;;);", "");
				JObject jObject = JObject.Parse(input);
				if (jObject["redirect"] != null)
				{
					string_ = jObject["redirect"]!.ToString();
					input = C604C58C(string_).Replace("for (;;);", "");
					jObject = JObject.Parse(input);
				}
				foreach (JToken item in (IEnumerable<JToken>)(jObject["payload"]!["entries"]!))
				{
					try
					{
						list.Add(string.Format("{0}|{1}|{2}", item["uid"], item["text"], item["size"]));
					}
					catch
					{
					}
				}
				if (bool_9)
				{
					list = EF32BE86(list);
				}
			}
			else
			{
				string text2 = FB001323();
				string json = C604C58C("https://graph.facebook.com/graphql?q=nodes(" + text + "){groups{nodes{id,name,viewer_post_status,visibility,group_member_profiles{count}}}}&method=post&access_token=" + text2);
				JObject jObject2 = JObject.Parse(json);
				foreach (JToken item2 in (IEnumerable<JToken>)(jObject2[text]!["groups"]!["nodes"]!))
				{
					try
					{
						list.Add(string.Format("{0}|{1}|{2}|{3}", item2["id"], item2["name"], item2["group_member_profiles"]!["count"], (item2["viewer_post_status"]!.ToString() == "CAN_POST_WITHOUT_APPROVAL") ? "False" : "True"));
					}
					catch (Exception)
					{
					}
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
				method_12("https://www.facebook.com/groups/joins/");
				F8091028(2.5);
				string jsonGroups = method_14("try { var links = Array.from(document.querySelectorAll('a[href*=\"/groups/\"]')); var gids = []; var seen = new Set(); for (var a of links) { var href = a.getAttribute('href') || ''; var m = href.match(/\\/groups\\/([0-9]{8,}|[a-zA-Z0-9.\\-_]+)/); if (m && m[1] && !seen.has(m[1])) { var slug = m[1].toLowerCase(); if (!['feed', 'discover', 'joins', 'create', 'categories', 'notifications'].includes(slug)) { seen.add(m[1]); gids.push(m[1]); } } } return JSON.stringify(gids); } catch(e) { return '[]'; }");
				if (!string.IsNullOrEmpty(jsonGroups) && jsonGroups.StartsWith("["))
				{
					JArray jArr = JArray.Parse(jsonGroups);
					foreach (var item in jArr)
					{
						string gid = item?.ToString();
						if (!string.IsNullOrEmpty(gid))
						{
							list.Add(gid + "|Group|" + gid);
						}
					}
				}
			}
			catch { }
		}
		return list;
	}

	public List<string> method_57(int int_4 = 0)
	{
		List<string> list = new List<string>();
		try
		{
			string propertyName = FB94939A();
			string text = method_41();
			if (!GetURL().Contains("https://www.facebook.com/api/graphql"))
			{
				method_12("https://www.facebook.com/api/graphql");
			}
			string json = method_14("async function RequestPost() { var output = ''; try { var response = await fetch('https://www.facebook.com/api/graphql', { method: 'POST', body: 'q=me(){friends}&fb_dtsg=" + text + "', headers: { 'Content-Type': 'application/x-www-form-urlencoded' } }); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await RequestPost(); return c;");
			JObject jObject = JObject.Parse(json);
			int num = jObject[propertyName]!["friends"]!["nodes"].Count();
			for (int i = 0; i < num; i++)
			{
				if (int_4 != 0)
				{
					try
					{
						string text2 = jObject[propertyName]!["friends"]!["nodes"]![i]!["name"]!.ToString();
						if ((int_4 == 1 && Commom.D9AB3B82(text2)) || (int_4 == 2 && !Commom.D9AB3B82(text2)))
						{
							list.Add(jObject[propertyName]!["friends"]!["nodes"]![i]!["id"]!.ToString());
						}
					}
					catch
					{
					}
				}
				else
				{
					list.Add(jObject[propertyName]!["friends"]!["nodes"]![i]!["id"]!.ToString());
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
				method_12("https://www.facebook.com/me/friends");
				F8091028(2.5);
				string jsonFriends = method_14("try { var links = Array.from(document.querySelectorAll('a[href*=\"/user/\"], a[href*=\"profile.php?id=\"], a[role=\"link\"][href*=\"facebook.com/\"]')); var uids = []; var seen = new Set(); for (var a of links) { var href = a.getAttribute('href') || ''; var m = href.match(/(?:profile\\.php\\?id=)([0-9]{8,})/); if (m && m[1] && !seen.has(m[1])) { seen.add(m[1]); uids.push(m[1]); } else { var m2 = href.match(/facebook\\.com\\/([a-zA-Z0-9.\\-_]+)/); if (m2 && m2[1] && !seen.has(m2[1])) { var slug = m2[1].toLowerCase(); if (!['friends', 'messages', 'notifications', 'groups', 'watch', 'marketplace', 'gaming', 'pages', 'bookmarks', 'reel', 'stories'].includes(slug)) { seen.add(m2[1]); uids.push(m2[1]); } } } } return JSON.stringify(uids); } catch(e) { return '[]'; }");
				if (!string.IsNullOrEmpty(jsonFriends) && jsonFriends.StartsWith("["))
				{
					JArray jArr = JArray.Parse(jsonFriends);
					foreach (var item in jArr)
					{
						string uid = item?.ToString();
						if (!string.IsNullOrEmpty(uid) && !list.Contains(uid))
						{
							list.Add(uid);
						}
					}
				}
			}
			catch { }
		}
		return list;
	}

	public List<string> D5008BAB()
	{
		List<string> list = new List<string>();
		try
		{
			string text = method_41();
			string json = method_48("https://mobile.facebook.com/buddylist.php", "data_fetch=true&send_full_data=true&fb_dtsg=" + text + "&jazoest=&lsd=r&__dyn=&__csr=&__req=a&__a=&__user=" + string_2).Replace("for (;;);", "");
			JObject jObject = JObject.Parse(json);
			foreach (JToken item in (IEnumerable<JToken>)(jObject["payload"]!["buddylist"]!))
			{
				list.Add(item["id"]!.ToString());
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	public List<string> method_58()
	{
		List<string> list = new List<string>();
		try
		{
			string text = "/messages/?folder=other";
			do
			{
				string input = C604C58C("https://mobile.facebook.com" + text).Replace("&amp;", "&");
				text = Regex.Match(input, "href=\"(/messages/\\?pageNum=.*?)\"").Groups[1].Value;
				MatchCollection matchCollection = Regex.Matches(input, "/messages/read/\\?tid=cid\\.c\\.(.*?)%");
				foreach (Match item in matchCollection)
				{
					list.Add(item.Groups[1].Value);
				}
			}
			while (text != "");
		}
		catch (Exception)
		{
		}
		list.Remove(string_2);
		return list;
	}

	public List<string> FA099AA0()
	{
		List<string> list = new List<string>();
		try
		{
			string text = "/messages/?folder=pending";
			do
			{
				string input = C604C58C("https://mobile.facebook.com" + text).Replace("&amp;", "&");
				text = Regex.Match(input, "href=\"(/messages/\\?pageNum=.*?)\"").Groups[1].Value;
				MatchCollection matchCollection = Regex.Matches(input, "/messages/read/\\?tid=cid\\.c\\.(.*?)%");
				foreach (Match item in matchCollection)
				{
					list.Add(item.Groups[1].Value);
				}
			}
			while (text != "");
		}
		catch (Exception)
		{
		}
		list.Remove(string_2);
		return list;
	}

	public bool method_59()
	{
		string text = GetURL();
		if (!text.Contains("601051028565049"))
		{
			return false;
		}
		string text2 = method_15(0.0, new List<string> { "//div[@role=\"button\"][.//div/div and not(ancestor::*[@role=\"dialog\"])]", "//*[@action=\"/checkpoint/601051028565049/submit/\"]//*[@type=\"submit\"]" });
		if (text2 == "")
		{
			return false;
		}
		method_19(text2);
		F8091028(2.0);
		return true;
	}

	public void method_60()
	{
		try
		{
			if (method_59() || method_82())
			{
				return;
			}
			DismissFacebookPopups();
			for (int i = 0; i < 3; i++)
			{
				string text = method_15(0.0, new List<string>
				{
					"[role=\"dialog\"] [aria-label=\"[object Object]\"]", "[role=\"dialog\"] [aria-label=\"Not Now\"]", "[role=\"dialog\"] [aria-label=\"Use Page\"]", "[role=\"dialog\"] [aria-label=\"Close\"],[role=\"dialog\"] [aria-label=\"Đóng\"]", "[aria-label=\"Done\"]", "[aria-label=\"Xong\"]", "[data-visualcompletion=\"ignore\"] [role=\"dialog\"] [role=\"button\"]", "[style=\"transform: translateX(0%) translateZ(1px);\"]>div>div:nth-child(2)>div:nth-child(3)>div", "[style=\"transform: translate(16px, 0px);\"] [role=\"button\"]", "[style=\"padding-top: 40px;\"]>div>div>[role=\"button\"]",
					"[style=\"transform: translateX(0%) translateZ(1px);\"] [role=\"button\"]", "[role=\"dialog\"]>div>div>div:nth-child(3)>div", "[role=\"dialog\"] [style*=\"transform: translate\"]>div>div>div [role=\"button\"]", "[data-testid=\"cookie-policy-manage-dialog\"] > [role=\"dialog\"] [aria-label]:not([aria-disabled=\"true\"])"
				});
				string text2 = text;
				string text3 = text2;
				switch (AFAE75A0.smethod_0(text3))
				{
				default:
					return;
				case 716036627u:
					if (!(text3 == "[style=\"transform: translateX(0%) translateZ(1px);\"] [role=\"button\"]"))
					{
						return;
					}
					goto IL_0350;
				case 615184787u:
					if (!(text3 == "[role=\"dialog\"]>div>div>div:nth-child(3)>div"))
					{
						return;
					}
					goto IL_0350;
				case 458653063u:
					if (!(text3 == "[style=\"transform: translateX(0%) translateZ(1px);\"]>div>div:nth-child(2)>div:nth-child(3)>div"))
					{
						return;
					}
					goto IL_0350;
				case 1692541720u:
					if (!(text3 == "[aria-label=\"Xong\"]"))
					{
						return;
					}
					goto IL_0350;
				case 737127231u:
					if (!(text3 == "[style=\"transform: translate(16px, 0px);\"] [role=\"button\"]"))
					{
						return;
					}
					goto IL_0350;
				case 2528427641u:
					if (!(text3 == "[role=\"dialog\"] [aria-label=\"Close\"],[role=\"dialog\"] [aria-label=\"Đóng\"]"))
					{
						return;
					}
					goto IL_0350;
				case 1817943238u:
					if (text3 == "[data-testid=\"cookie-policy-manage-dialog\"] > [role=\"dialog\"] [aria-label]:not([aria-disabled=\"true\"])")
					{
						method_19(text + "|" + (method_30(text) - 1));
						break;
					}
					return;
				case 2721477684u:
					if (!(text3 == "[role=\"dialog\"] [style*=\"transform: translate\"]>div>div>div [role=\"button\"]"))
					{
						return;
					}
					goto IL_0350;
				case 2690410623u:
					if (!(text3 == "[data-visualcompletion=\"ignore\"] [role=\"dialog\"] [role=\"button\"]"))
					{
						return;
					}
					goto IL_0350;
				case 2615523657u:
					if (!(text3 == "[role=\"dialog\"] [aria-label=\"[object Object]\"]"))
					{
						return;
					}
					if (D7A424AE("[role=\"dialog\"] [aria-label=\"Close\"],[role=\"dialog\"] [aria-label=\"Đóng\"]"))
					{
						method_21("[role=\"dialog\"] [aria-label=\"Close\"],[role=\"dialog\"] [aria-label=\"Đóng\"]");
						break;
					}
					if (D7A424AE("(//*[@role=\"dialog\"]//*[@role=\"radio\"])[last()]"))
					{
						method_21("(//*[@role=\"dialog\"]//*[@role=\"radio\"])[last()]");
					}
					if (D7A424AE("(//*[@role=\"dialog\"]//*[@aria-label=\"[object Object]\"])[last()]"))
					{
						method_21("(//*[@role=\"dialog\"]//*[@aria-label=\"[object Object]\"])[last()]");
					}
					break;
				case 3408643542u:
					if (!(text3 == "[style=\"padding-top: 40px;\"]>div>div>[role=\"button\"]"))
					{
						return;
					}
					goto IL_0350;
				case 3199891620u:
					if (!(text3 == "[role=\"dialog\"] [aria-label=\"Not Now\"]"))
					{
						return;
					}
					goto IL_0350;
				case 4207376459u:
					if (!(text3 == "[role=\"dialog\"] [aria-label=\"Use Page\"]"))
					{
						return;
					}
					goto IL_0350;
				case 3896031394u:
					{
						if (!(text3 == "[aria-label=\"Done\"]"))
						{
							return;
						}
						goto IL_0350;
					}
					IL_0350:
					if (method_27(text))
					{
						string text4 = GetURL();
						if (!text4.Contains("facebook.com/messages/") && !text4.Contains("&rdid=") && !text4.Contains("/posts/") && !text4.Contains("?story_fbid=") && !text4.Contains("/permalink/") && !text4.Contains("multi_permalinks"))
						{
							method_34(text);
							F8091028(1.0);
							method_21(text);
							break;
						}
						return;
					}
					return;
				}
				F8091028(1.0);
			}
		}
		catch
		{
		}
	}

	public bool DismissFacebookPopups()
	{
		if (CD930D04() || E184CD03())
		{
			return false;
		}
		try
		{
			string script = @"
(function() {
    var handled = [];
    try {
        var alertBtns = document.querySelectorAll('button[name*=""This was me""], button[name*=""submit[This was me]""], button[name*=""submit[Continue]""], [role=""button""], button');
        for (var i = 0; i < alertBtns.length; i++) {
            var b = alertBtns[i];
            var name = (b.getAttribute('name') || '').toLowerCase();
            var aria = (b.getAttribute('aria-label') || '').toLowerCase();
            var txt = (b.innerText || '').trim().toLowerCase();
            if (name.indexOf('this was me') !== -1 || aria.indexOf('this was me') !== -1 || txt === 'this was me'
                || aria.indexOf('đúng là tôi') !== -1 || txt === 'đúng là tôi'
                || aria.indexOf('đây là tôi') !== -1 || txt === 'đây là tôi') {
                b.click();
                handled.push('confirmed_this_was_me');
                break;
            }
        }
        var dialogs = document.querySelectorAll('[role=""dialog""], [data-dialog=""1""]');
        for (var j = 0; j < dialogs.length; j++) {
            var d = dialogs[j];
            var dText = (d.innerText || '').toLowerCase();
            if (dText.indexOf('remember password') !== -1 || dText.indexOf('lưu mật khẩu') !== -1 
                || dText.indexOf('click your picture') !== -1 || dText.indexOf('nhấp vào ảnh') !== -1) {
                var dBtns = d.querySelectorAll('[role=""button""], button');
                for (var k = 0; k < dBtns.length; k++) {
                    var btn = dBtns[k];
                    var btnAria = (btn.getAttribute('aria-label') || '').toLowerCase().trim();
                    var btnTxt = (btn.innerText || '').toLowerCase().trim();
                    if (btnAria === 'ok' || btnTxt === 'ok' 
                        || btnAria === 'lưu mật khẩu' || btnTxt === 'lưu mật khẩu'
                        || btnAria === 'not now' || btnTxt === 'not now'
                        || btnAria === 'lúc khác' || btnTxt === 'lúc khác'
                        || btnAria === 'để sau' || btnTxt === 'để sau') {
                        btn.click();
                        handled.push('dismissed_remember_password');
                        break;
                    }
                }
            }
        }
        for (var m = 0; m < dialogs.length; m++) {
            var dlg = dialogs[m];
            var closeBtn = dlg.querySelector('[aria-label=""Close""], [aria-label=""Đóng""], [aria-label=""Not Now""], [aria-label=""Not now""], [aria-label=""Lúc khác""]');
            if (closeBtn) {
                closeBtn.click();
                handled.push('closed_dialog');
            }
        }
        var cookieBtn = document.querySelector('[data-cookiebanner=""accept_button""], [data-testid=""cookie-policy-manage-dialog""] [aria-label]:not([aria-disabled=""true""])');
        if (cookieBtn) {
            cookieBtn.click();
            handled.push('accepted_cookies');
        }
    } catch (e) {
        return 'error';
    }
    return handled.join(';') || '';
})();";
			string text = method_14(script);
			return !string.IsNullOrEmpty(text) && text != "error";
		}
		catch
		{
			return false;
		}
	}

	public int method_61(string AA074189 = "")
	{
		if (AA074189 == "")
		{
			AA074189 = GetURL();
		}
		return CommonRequest.smethod_16(AA074189);
	}

	internal void EC9B94B0()
	{
		DismissFacebookPopups();
		if (method_59() || (D7A424AE("[href=\"/\"]") && !GetURL().Contains("facebook.com/privacy/consent_framework/prompt/")))
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			if (method_61() == 1)
			{
				for (int j = 0; j < 10; j++)
				{
					if (!GetURL().Contains(".facebook.com/privacy/consent/"))
					{
						break;
					}
					method_120();
					F8091028(2.0);
				}
				if (D7A424AE("[role=\"dialog\"] [aria-label=\"Close\"],[role=\"dialog\"] [aria-label][role=\"button\"]:has(svg)") && method_21("[role=\"dialog\"] [aria-label=\"Close\"],[role=\"dialog\"] [aria-label][role=\"button\"]:has(svg)"))
				{
					F8091028(2.0);
				}
				if (GetURL().Contains("facebook.com/checkpoint/block") && D7A424AE("[href*=\"facebook.com/communitystandards\"]") && method_18("#checkpointBottomBar button, #checkpointSubmitButton button"))
				{
					continue;
				}
				break;
			}
			if (D7A424AE("[data-cookiebanner=\"accept_button\"]"))
			{
				method_14("document.querySelector('[data-cookiebanner=\"accept_button\"]').click()");
				continue;
			}
			if (D7A424AE("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]"))
			{
				method_18("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]");
				continue;
			}
			string text = GetURL();
			if (text.Contains("facebook.com/si/actor_experience/actor_gateway"))
			{
				string text2 = method_15(10.0, new List<string> { "[data-nt=\"NT:IMAGE\"]", "button[data-sigil=\"touchable\"]" });
				if (text2 == "[data-nt=\"NT:IMAGE\"]")
				{
					num++;
					if (num <= 1)
					{
						method_21(text2);
						F8091028(2.0);
						continue;
					}
					break;
				}
				if (text2 == "button[data-sigil=\"touchable\"]")
				{
					method_18(text2);
					F8091028(2.0);
					break;
				}
			}
			if (text.Contains("facebook.com/legal_consent"))
			{
				method_21("button[type=\"submit\"]");
				F8091028(1.0);
				method_21("button[type=\"submit\"]:last-child");
				F8091028(1.0);
				method_21("button[type=\"submit\"]");
				F8091028(1.0);
				method_21("#consent-page-container button[type=\"submit\"]:last-child");
				F8091028(1.0);
				continue;
			}
			if (!text.Contains("facebook.com/privacy/consent_framework/prompt/"))
			{
				break;
			}
			if (D7A424AE("[href=\"/\"]"))
			{
				method_12("https://www.facebook.com/");
				continue;
			}
			if (D7A424AE("[type=\"checkbox\"][name=\"personal_data_toggle\"]"))
			{
				method_14("document.querySelector('[type=\"checkbox\"][name=\"personal_data_toggle\"]').checked=true;");
			}
			if (D7A424AE("[type=\"checkbox\"][name=\"data_shared_3pd_toggle\"]"))
			{
				method_14("document.querySelector('[type=\"checkbox\"][name=\"data_shared_3pd_toggle\"]').checked=true;");
			}
			if (D7A424AE("[type=\"checkbox\"][name=\"cross_border_data_transfer_toggle\"]"))
			{
				method_14("document.querySelector('[type=\"checkbox\"][name=\"cross_border_data_transfer_toggle\"]').checked=true;");
			}
			if (D7A424AE("[type=\"checkbox\"][name=\"location_info_toggle\"]"))
			{
				method_14("document.querySelector('[type=\"checkbox\"][name=\"location_info_toggle\"]').checked=true;");
			}
			method_21("button[name=\"primary_consent_button\"]");
			F8091028(2.0);
		}
	}

	public void method_62(string string_10 = "")
	{
		if (string_10 == "")
		{
			string_10 = GetURL();
		}
		ED0947B5 = string_10;
	}

	public bool method_63(int int_4, string string_10 = "")
	{
		int tickCount = Environment.TickCount;
		while (!CD930D04() && !E184CD03())
		{
			if (string_10 == "")
			{
				string_10 = GetURL();
			}
			if (!(ED0947B5 != string_10))
			{
				if (int_4 == 0)
				{
					break;
				}
				F8091028(1.0);
				string_10 = "";
				if (Environment.TickCount - tickCount >= int_4 * 1000)
				{
					break;
				}
				continue;
			}
			return true;
		}
		return false;
	}

	public bool method_64(Func<bool> func_0, int B0146BB5)
	{
		int tickCount = Environment.TickCount;
		while (!CD930D04() && !E184CD03())
		{
			if (!func_0())
			{
				if (B0146BB5 == 0)
				{
					break;
				}
				F8091028(1.0);
				if (Environment.TickCount - tickCount >= B0146BB5 * 1000)
				{
					break;
				}
				continue;
			}
			return true;
		}
		return false;
	}

	internal void method_65()
	{
		string text = "300645083384735";
		method_12("https://mobile.facebook.com/privacy/touch/composer/selector/?logging_source=composer_options&paipv=0");
		if (method_14("return document.querySelector('[href^=\"/privacy/save/\"] [name=\"privacyx\"][value=\"" + text + "\"]').checked").ToString().ToLower() != "true")
		{
			string text2 = method_14("return document.querySelector('[href^=\"/privacy/save/?privacy_x=" + text + "\"]').getAttribute('href')").ToString();
			if (text2 != "")
			{
				string text3 = GetDomainFb(GetURL());
				text2 = text3 + text2;
				method_12(text2);
			}
			else if (D7A424AE("#modalDialogView [type=\"submit\"]", 5.0))
			{
				method_21("#modalDialog [data-sigil=\"audience-options-list\"] input[type=\"radio\"]");
				F8091028(2.0);
				method_21("#modalDialogView [type=\"submit\"]");
				F8091028(2.0);
			}
		}
	}

	public string method_66(string E93E6CA2, string string_10 = "")
	{
		if (CD930D04() || E184CD03())
		{
			return "";
		}
		try
		{
			if (C5034B95.smethod_0("configDebug").method_3("ckbUseScriptFile"))
			{
				string text = C5034B95.smethod_0("configDebug").BDB80B23("txtFilePath");
				if (!string.IsNullOrEmpty(text) && File.Exists(text))
				{
					string script = File.ReadAllText(text);
					object res = ChromeDriver_0.ExecuteScript(script, E93E6CA2, string_10);
					return res?.ToString() ?? "";
				}
			}

			// Hub dispatchers are handled below with JSON wrapping (lines 3693+)

			if (E93E6CA2 == "CheckFbBlock")
			{
				try
				{
					string url = GetURL();
					if (url.Contains("/checkpoint/") || url.Contains("1501092823525282") || url.Contains("828281030927956"))
					{
						return "true";
					}
					object res = ChromeDriver_0.ExecuteScript("return (document.body && (document.body.innerText.includes('tạm thời bị chặn') || document.body.innerText.includes('bị khóa') || document.body.innerText.includes('Temporarily Blocked') || document.body.innerText.includes('account has been locked'))) ? 'true' : 'false';");
					return res?.ToString() ?? "false";
				}
				catch
				{
					return "false";
				}
			}

			if (E93E6CA2 == "Getfb_dtsg")
			{
				try
				{
					object res = ChromeDriver_0.ExecuteScript("try { return (require('DTSGInitialData')?.token) || (document.querySelector('[name=\"fb_dtsg\"]')?.value) || (document.documentElement.innerHTML.match(/[\"']DTSGInitialData[\"'],\\[\\],\\{\"token\":\"([^\"]+)\"/)?.[1]) || (document.documentElement.innerHTML.match(/\"token\":\"([^\"]+)\"/)?.[1]) || ''; } catch(e) { return ''; }");
					return res?.ToString() ?? "";
				}
				catch
				{
					return "";
				}
			}

			if (E93E6CA2.StartsWith("GetToken"))
			{
				try
				{
					object res = ChromeDriver_0.ExecuteScript("try { var m = document.documentElement.innerHTML.match(/(EAA[a-zA-Z0-9]+)/); return m ? m[1] : ''; } catch(e) { return ''; }");
					return res?.ToString() ?? "";
				}
				catch
				{
					return "";
				}
			}

			if (E93E6CA2 == "Logout")
			{
				try
				{
					ChromeDriver_0.Navigate().GoToUrl("https://www.facebook.com/logout.php");
					return "true";
				}
				catch
				{
					return "";
				}
			}

			if (E93E6CA2 == "DangBaiWWW")
			{
				try
				{
					int typeObject = 0;
					string link = "";
					string content = "";
					bool isUseBg = false;
					List<string> images = new List<string>();
					if (!string.IsNullOrEmpty(string_10))
					{
						JArray arr = JArray.Parse(string_10);
						foreach (var item in arr)
						{
							string name = item["name"]?.ToString();
							string val = item["value"]?.ToString();
							if (name == "content") content = val ?? "";
							else if (name == "link") link = val ?? "";
							else if (name == "typeObject") int.TryParse(val, out typeObject);
							else if (name == "isUseBackground") bool.TryParse(val, out isUseBg);
							else if (name == "image" && !string.IsNullOrEmpty(val))
							{
								images = val.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList();
							}
						}
					}
					string postUrl = ExecuteDangBaiWWW(typeObject, link, content, isUseBg, images);
					if (!string.IsNullOrEmpty(postUrl))
					{
						return "{\"success\": true, \"postUrl\": \"" + postUrl.Replace("\"", "\\\"") + "\"}";
					}
					return "{\"success\": false, \"postUrl\": \"\", \"error\": \"failed\"}";
				}
				catch (Exception ex)
				{
					return "{\"success\": false, \"postUrl\": \"\", \"error\": \"" + ex.Message.Replace("\"", "\\\"") + "\"}";
				}
			}

			if (E93E6CA2 == "DangBaiMbasic")
			{
				try
				{
					string content = "";
					List<string> images = new List<string>();
					if (!string.IsNullOrEmpty(string_10))
					{
						JArray arr = JArray.Parse(string_10);
						foreach (var item in arr)
						{
							string name = item["name"]?.ToString();
							string val = item["value"]?.ToString();
							if (name == "content") content = val ?? "";
							else if (name == "image" && !string.IsNullOrEmpty(val))
							{
								images = val.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList();
							}
						}
					}
					string postUrl = ExecuteDangBaiWWW(0, "", content, false, images);
					bool ok = !string.IsNullOrEmpty(postUrl);
					return "{\"success\": " + (ok ? "true" : "false") + ", \"postUrl\": \"" + (postUrl ?? "").Replace("\"", "\\\"") + "\", \"error\": \"\"}";
				}
				catch (Exception ex)
				{
					return "{\"success\": false, \"error\": \"" + ex.Message.Replace("\"", "\\\"") + "\"}";
				}
			}

			string acResult = AccountsCenterHub.Execute(this, E93E6CA2, string_10);
			if (!string.IsNullOrEmpty(acResult))
			{
				if (acResult.TrimStart().StartsWith("{"))
				{
					return acResult;
				}
				if (acResult.Equals("success", StringComparison.OrdinalIgnoreCase))
				{
					return "{\"success\": true, \"error\": \"\"}";
				}
				if (E93E6CA2 == "TurnOn2FA" && !acResult.StartsWith("fail", StringComparison.OrdinalIgnoreCase) && !acResult.StartsWith("wrong", StringComparison.OrdinalIgnoreCase))
				{
					return "{\"success\": true, \"fa2\": \"" + acResult.Replace("\"", "\\\"") + "\", \"error\": \"\"}";
				}
				return "{\"success\": false, \"error\": \"" + acResult.Replace("\"", "\\\"") + "\"}";
			}

			string hubResult = FacebookGroupFriendHub.Execute(this, E93E6CA2, string_10);
			if (!string.IsNullOrEmpty(hubResult))
			{
				return hubResult;
			}

			string actionResult = FacebookActionsHub.Execute(this, E93E6CA2, string_10);
			if (!string.IsNullOrEmpty(actionResult) && !actionResult.Contains("Unknown action name"))
			{
				return actionResult;
			}

			// Kept as "" (not JSON) so callers that compare the raw reply with "" keep working; just make it visible in the log.
			Commom.Log("method_66: unhandled/unknown action: " + E93E6CA2);
			return "";
		}
		catch (Exception ex66)
		{
			Commom.Log("method_66 exception in action '" + E93E6CA2 + "': " + ex66.Message);
			return "";
		}
	}

	private static List<string> SplitRunCodeArgs(string inside)
	{
		List<string> args = new List<string>();
		if (string.IsNullOrEmpty(inside))
		{
			return args;
		}
		System.Text.StringBuilder current = new System.Text.StringBuilder();
		char quote = '\0';
		bool escaped = false;
		for (int i = 0; i < inside.Length; i++)
		{
			char c = inside[i];
			if (escaped)
			{
				current.Append(c);
				escaped = false;
				continue;
			}
			if (c == '\\')
			{
				if (quote != '\0')
				{
					escaped = true;
				}
				current.Append(c);
				continue;
			}
			if (quote != '\0')
			{
				if (c == quote)
				{
					quote = '\0';
				}
				current.Append(c);
			}
			else if (c == '\'' || c == '"')
			{
				quote = c;
				current.Append(c);
			}
			else if (c == ',')
			{
				args.Add(UnquoteRunCodeArg(current.ToString()));
				current.Clear();
			}
			else
			{
				current.Append(c);
			}
		}
		args.Add(UnquoteRunCodeArg(current.ToString()));
		return args;
	}

	private static string UnquoteRunCodeArg(string raw)
	{
		string s = raw.Trim();
		if (s.Length >= 2 && ((s[0] == '\'' && s[s.Length - 1] == '\'') || (s[0] == '"' && s[s.Length - 1] == '"')))
		{
			char q = s[0];
			s = s.Substring(1, s.Length - 2);
			s = s.Replace("\\" + q, q.ToString()).Replace("\\\\", "\\");
		}
		return s;
	}

	public string RunCodeChrome(string string_10)
	{
		if (CD930D04() || E184CD03() || string.IsNullOrEmpty(string_10))
		{
			return "";
		}
		try
		{
			string trimmed = string_10.Trim();
			if (trimmed.StartsWith("ToJSDom(") && trimmed.EndsWith(")"))
			{
				string arg = UnquoteRunCodeArg(trimmed.Substring(8, trimmed.Length - 9));
				return A7B8E3A5(arg);
			}
			if (trimmed.StartsWith("IsXpath(") && trimmed.EndsWith(")"))
			{
				string arg = UnquoteRunCodeArg(trimmed.Substring(8, trimmed.Length - 9));
				return B1A19F3D(arg) ? "true" : "false";
			}
			if (trimmed.StartsWith("IsElementVisible(") && trimmed.EndsWith(")"))
			{
				string arg = UnquoteRunCodeArg(trimmed.Substring(17, trimmed.Length - 18));
				string dom = A7B8E3A5(arg);
				string chkRes = method_14($"var el={dom}; if(!el) return 'false'; var r=el.getBoundingClientRect(); return (r.width>0 && r.height>0 && window.getComputedStyle(el).display!=='none') ? 'true' : 'false';");
				return chkRes.ToLower() == "true" ? "true" : "false";
			}
			if (trimmed.StartsWith("IsElementOnScreen(") && trimmed.EndsWith(")"))
			{
				string inside = trimmed.Substring(18, trimmed.Length - 19);
				List<string> parts = SplitRunCodeArgs(inside);
				string arg = parts.Count > 0 ? parts[0] : "";
				if (string.IsNullOrEmpty(arg)) return "false";
				string dom = A7B8E3A5(arg);
				string chkRes = method_14($"var el={dom}; if(!el) return 'false'; var r=el.getBoundingClientRect(); return (r.top>=0 && r.left>=0 && r.bottom<=(window.innerHeight||document.documentElement.clientHeight)) ? 'true' : 'false';");
				return chkRes.ToLower() == "true" ? "true" : "false";
			}
			if (trimmed.StartsWith("SendKeys2(") && trimmed.EndsWith(")"))
			{
				string inside = trimmed.Substring(10, trimmed.Length - 11);
				List<string> parts = SplitRunCodeArgs(inside);
				string sel = parts.Count > 0 ? parts[0] : "";
				string val = parts.Count > 1 ? parts[1] : "";
				return method_22(sel, val) ? "true" : "false";
			}
			if (trimmed.StartsWith("RequestGet(") && trimmed.EndsWith(")"))
			{
				string inside = trimmed.Substring(11, trimmed.Length - 12);
				List<string> parts = SplitRunCodeArgs(inside);
				string url = parts.Count > 0 ? parts[0] : "";
				if (string.IsNullOrEmpty(url)) return "";
				object resGet = ChromeDriver_0.ExecuteAsyncScript("var cb = arguments[arguments.length - 1]; fetch(arguments[0], { method: 'GET', credentials: 'include' }).then(function(r){ return r.ok ? r.text() : ''; }).then(function(t){ cb(t); }).catch(function(){ cb(''); });", url);
				return resGet?.ToString() ?? "";
			}
			if (trimmed.StartsWith("RequestPost(") && trimmed.EndsWith(")"))
			{
				string inside = trimmed.Substring(12, trimmed.Length - 13);
				List<string> parts = SplitRunCodeArgs(inside);
				string url = parts.Count > 0 ? parts[0] : "";
				string data = parts.Count > 1 ? parts[1] : "";
				if (string.IsNullOrEmpty(url)) return "";
				object resPost = ChromeDriver_0.ExecuteAsyncScript("var cb = arguments[arguments.length - 1]; fetch(arguments[0], { method: 'POST', credentials: 'include', headers: { 'Content-Type': 'application/x-www-form-urlencoded' }, body: arguments[1] }).then(function(r){ return r.ok ? r.text() : ''; }).then(function(t){ cb(t); }).catch(function(){ cb(''); });", url, data);
				return resPost?.ToString() ?? "";
			}
			if (trimmed.StartsWith("SwitchToFrame(") && trimmed.EndsWith(")"))
			{
				string arg = trimmed.Substring(14, trimmed.Length - 15).Trim();
				if (int.TryParse(arg, out int fIdx))
				{
					ChromeDriver_0.SwitchTo().Frame(fIdx);
					return "true";
				}
				return "false";
			}
			if (trimmed == "SwitchToParentFrame()")
			{
				ChromeDriver_0.SwitchTo().ParentFrame();
				return "true";
			}
			if (trimmed == "CheckFbLogout()")
			{
				string url = GetURL();
				if (url.Contains("/login") || url.Contains("login.php")) return "true";
				return D7A424AE("[name='login'],#loginbutton,input[name='email']") ? "true" : "false";
			}
			if (trimmed.StartsWith("SetFbLanguage(") && trimmed.EndsWith(")"))
			{
				string locale = trimmed.Substring(14, trimmed.Length - 15).Trim().Trim('\'', '"');
				if (string.IsNullOrEmpty(locale)) locale = "en_US";
				string langPrefix = locale.Split('_')[0].ToLower();
				try
				{
					string curLang = Convert.ToString(ChromeDriver_0.ExecuteScript("return (document.documentElement.lang || '').toLowerCase();")) ?? "";
					if (curLang.StartsWith(langPrefix)) return "1";
					ChromeDriver_0.ExecuteScript("document.cookie = 'locale=' + arguments[0] + '; domain=.facebook.com; path=/';", locale);
					ChromeDriver_0.Navigate().Refresh();
					F8091028(2.0);
					curLang = Convert.ToString(ChromeDriver_0.ExecuteScript("return (document.documentElement.lang || '').toLowerCase();")) ?? "";
					return curLang.StartsWith(langPrefix) ? "1" : "0";
				}
				catch (Exception)
				{
					return "0";
				}
			}
			if (trimmed.StartsWith("GetLinkFromId(") && trimmed.EndsWith(")"))
			{
				string inside = trimmed.Substring(14, trimmed.Length - 15);
				List<string> parts = SplitRunCodeArgs(inside);
				string idOrLink = parts.Count > 0 ? parts[0] : "";
				string domainFb = (parts.Count > 1 && !string.IsNullOrEmpty(parts[1])) ? parts[1].TrimEnd('/') : "https://www.facebook.com";
				if (string.IsNullOrEmpty(idOrLink)) return "";
				if (idOrLink.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || idOrLink.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
				{
					return idOrLink;
				}
				return domainFb + "/" + idOrLink.TrimStart('/');
			}
			if (trimmed.StartsWith("CheckGroupKiemDuyet(") && trimmed.EndsWith(")"))
			{
				return "false";
			}
			if (trimmed.StartsWith("GetContact(") && trimmed.EndsWith(")"))
			{
				return "[]";
			}
			if (trimmed.StartsWith("GetMailKhoiPhuc(") && trimmed.EndsWith(")"))
			{
				return "[]";
			}
			if ((trimmed.StartsWith("ReauthPassword(") || trimmed.StartsWith("DeleteEmail2(") || trimmed.StartsWith("XoaMailKhoiPhuc(")) && trimmed.EndsWith(")"))
			{
				return "false";
			}
			if ((trimmed.StartsWith("GetOtpMailKhoiPhuc(") || trimmed.StartsWith("ResolveImageMicrosoft(") || trimmed.StartsWith("ResolveFunCaptcha(") || trimmed.StartsWith("GetDomainMailTula(")) && trimmed.EndsWith(")"))
			{
				return "";
			}

			object res = ChromeDriver_0.ExecuteScript(string_10);
			return res?.ToString() ?? "";
		}
		catch (Exception)
		{
			return "";
		}
	}

	public string B5A45B08()
	{
		return "";
	}

	public void method_68(string string_10)
	{
		string text = GetURL();
		string value = Regex.Match(text, "https://(.*?)facebook.com").Value;
		text = ((value == "") ? string_10 : text.Replace(value, string_10));
		method_12(text);
	}

	public void method_69(int int_4 = 2)
	{
		List<string> list = new List<string>();
		switch (int_4)
		{
		case 1:
			list = new List<string> { "https://facebook.com", "https://www.facebook.com", "https://web.facebook.com" };
			break;
		case 2:
			list = new List<string> { "https://mobile.facebook.com", "https://m.facebook.com" };
			break;
		case 3:
			list = new List<string> { "https://mbasic.facebook.com", "https://d.facebook.com" };
			break;
		}
		foreach (string item in list)
		{
			string text = GetURL();
			if (method_61(text) != int_4)
			{
				string value = Regex.Match(text, "https://(.*?)facebook.com").Value;
				text = ((value == "") ? item : text.Replace(value, item));
				if (text.Contains("?") && !text.Contains("?id=") && !text.Contains("?story_fbid") && !text.Contains("recover/password") && !text.Contains("?fbid=") && !text.Contains("?v=") && !text.Contains("/si/actor_experience/actor_gateway/nt/?flow_id=") && !text.Contains("1501092823525282"))
				{
					text = text.Split('?')[0].TrimEnd('/');
				}
				method_12(text);
				F8091028(2.0);
				continue;
			}
			break;
		}
	}

	internal List<string> method_70(bool bool_9 = false)
	{
		List<string> list = new List<string>();
		string json = RunCodeChrome("GetContact()");
		try
		{
			JArray jArray = JArray.Parse(json);
			foreach (JToken item in jArray)
			{
				if (!(item["type"]!.ToString() != "phone") && (!bool_9 || !Convert.ToBoolean(item["pending"])))
				{
					list.Add(item["contact"]!.ToString());
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	internal List<string> method_71()
	{
		if (!GetURL().StartsWith("https://www.facebook.com"))
		{
			method_12("https://www.facebook.com/api/graphql/");
		}
		string string_ = Commom.FD9AD412("GetEmail");
		string text = method_14(string_).ToString();
		return text.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList();
	}

	internal List<string> B13A9E19(bool AE8E2B8E = false)
	{
		List<string> list = new List<string>();
		string json = RunCodeChrome("GetContact()");
		try
		{
			JArray jArray = JArray.Parse(json);
			foreach (JToken item in jArray)
			{
				if (!(item["type"]!.ToString() != "email") && (!AE8E2B8E || !Convert.ToBoolean(item["pending"])))
				{
					list.Add(item["contact"]!.ToString());
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	internal string B8BA1F03(string string_10)
	{
		if (!GetURL().StartsWith("https://www.facebook.com"))
		{
			method_12("https://www.facebook.com/api/graphql/");
		}
		string string_11 = Commom.FD9AD412("CheckGroup").Replace("{fb_dtsg}", string_10);
		return method_14(string_11).ToString();
	}

	internal string DC1ABB3C(string string_10)
	{
		if (!GetURL().StartsWith("https://graph.facebook.com/"))
		{
			method_12("https://graph.facebook.com/");
		}
		string string_11 = Commom.FD9AD412("CheckGroup2").Replace("{token}", string_10);
		return method_14(string_11).ToString();
	}

	internal string method_72(string AE8EDEBE)
	{
		if (!GetURL().StartsWith("https://graph.facebook.com/"))
		{
			method_12("https://graph.facebook.com/");
		}
		string string_ = Commom.FD9AD412("CheckBM").Replace("{token}", AE8EDEBE);
		return method_14(string_).ToString();
	}

	internal string method_73(string string_10)
	{
		if (!GetURL().StartsWith("https://graph.facebook.com/"))
		{
			method_12("https://graph.facebook.com/");
		}
		string string_11 = Commom.FD9AD412("CheckNgayTao_Friend").Replace("{token}", string_10);
		return method_14(string_11).ToString();
	}

	internal string method_74(string CF1331A7, string string_10, string string_11, string F60B11AD)
	{
		if (!GetURL().StartsWith("https://graph.facebook.com/"))
		{
			method_12("https://graph.facebook.com/");
		}
		string string_12 = Commom.FD9AD412("Check_friend_page_ads").Replace("{token}", CF1331A7).Replace("{friend}", string_10)
			.Replace("{page}", string_11)
			.Replace("{ads}", F60B11AD);
		return method_14(string_12).ToString();
	}

	internal string CF38FA07()
	{
		if (!GetURL().StartsWith("https://www.facebook.com"))
		{
			method_12("https://www.facebook.com/api/graphql/");
		}
		string string_ = Commom.FD9AD412("CheckDating");
		return method_14(string_).ToString();
	}

	internal void EE1B8EA5(List<string> list_0)
	{
		if (!GetURL().StartsWith("https://www.facebook.com") || GetURL().Contains("https://www.facebook.com/api/graphql"))
		{
			method_12("https://www.facebook.com/");
		}
		string text = Commom.FD9AD412("DeletePhone");
		foreach (string item in list_0)
		{
			if (method_14(text.Replace("{phone}", item)).ToString().Contains("Confirmation Required"))
			{
				break;
			}
		}
	}

	public string B782EC30()
	{
		string result = "";
		try
		{
			if (!GetURL().StartsWith("https://www.facebook.com") || GetURL().Contains("https://www.facebook.com/api/graphql"))
			{
				method_12("https://www.facebook.com/");
			}
			string string_ = Commom.FD9AD412("CheckLocation");
			result = method_14(string_).ToString();
		}
		catch
		{
		}
		return result;
	}

	public string method_75()
	{
		string result = "";
		try
		{
			if (!GetURL().StartsWith("https://www.facebook.com"))
			{
				method_12("https://www.facebook.com/api/graphql");
			}
			string string_ = Commom.FD9AD412("CheckPrimaryLocation");
			result = method_14(string_).ToString();
		}
		catch
		{
		}
		return result;
	}

	internal void B70D1B3A(List<string> list_0)
	{
		if (!GetURL().StartsWith("https://accountscenter.facebook.com/"))
		{
			method_12("https://accountscenter.facebook.com/");
		}
		string text = Commom.FD9AD412("DeletePhone2");
		foreach (string item in list_0)
		{
			method_14(text.Replace("{phone}", item)).ToString();
		}
	}

	internal bool method_76(string EE284293)
	{
		EE284293 = EE284293.ToLower();
		string string_ = "[{\"name\":\"email\", \"value\":\"" + EE284293 + "\", \"type\":\"text\"}]";
		string json = method_66("AddEmail", string_);
		try
		{
			JObject jObject = JObject.Parse(json);
			return Convert.ToBoolean(jObject["success"]);
		}
		catch
		{
		}
		return false;
	}

	internal bool method_77(string string_10)
	{
		string_10 = string_10.ToLower();
		string string_11 = "[{\"name\":\"email\", \"value\":\"" + string_10 + "\", \"type\":\"text\"}]";
		string json = method_66("AddEmail2", string_11);
		try
		{
			JObject jObject = JObject.Parse(json);
			return Convert.ToBoolean(jObject["success"]);
		}
		catch
		{
		}
		return false;
	}

	internal bool D01EB497(string C7AD4616)
	{
		C7AD4616 = C7AD4616.ToLower();
		List<string> list = B13A9E19();
		list.Remove(C7AD4616);
		if (list.Count == 0)
		{
			return true;
		}
		string text = RunCodeChrome("ReauthPassword('" + C234EEAA + "')");
		if (text != "true")
		{
			return false;
		}
		foreach (string item in list)
		{
			RunCodeChrome("DeleteEmail2('" + C234EEAA + "','" + item + "')");
		}
		list = B13A9E19();
		list.Remove(C7AD4616);
		return list.Count == 0;
	}

	internal void method_78(List<string> list_0)
	{
		string text = Commom.FD9AD412("DeleteMail2");
		if (!GetURL().StartsWith("https://accountscenter.facebook.com/"))
		{
			method_12("https://accountscenter.facebook.com/");
		}
		foreach (string item in list_0)
		{
			method_14(text.Replace("{email}", item)).ToString();
		}
	}

	internal void method_79(bool bool_9, bool bool_10)
	{
		string text = "";
		string string_ = Commom.FD9AD412("CheckSessionFb");
		if (!GetURL().StartsWith("https://www.facebook.com") || GetURL().Contains("https://www.facebook.com/api/graphql"))
		{
			method_12("https://www.facebook.com/");
		}
		text = method_14(string_).ToString();
		string_ = Commom.FD9AD412("LogoutOldDevice");
		try
		{
			string text2 = "";
			JObject jObject = JObject.Parse(text);
			JToken jToken = jObject["data"]!["security_settings"]!["sessions"]!["edges"];
			foreach (JToken item in (IEnumerable<JToken>)jToken)
			{
				try
				{
					bool flag = Convert.ToBoolean(item["node"]!["is_active"]!.ToString());
					string text3 = item["node"]!["sid"]!.ToString();
					if (text3 != "")
					{
						if (flag && bool_10)
						{
							text2 = text3;
						}
						if (!flag && bool_9)
						{
							text = method_14(string_.Replace("{sid}", text3)).ToString();
						}
					}
				}
				catch
				{
				}
			}
			if (text2 != "")
			{
				text = method_14(string_.Replace("{sid}", text2)).ToString();
			}
		}
		catch
		{
		}
	}

	public bool method_80(string EEA8598B, string string_10)
	{
		bool result = false;
		try
		{
			RequestXNet requestXNet = new RequestXNet(EEA8598B);
			string input = requestXNet.E58EB99F("https://www.facebook.com/profile.php?id=" + string_10);
			string value = Regex.Match(input, "\"profile_admin_invite_id\":\"(\\d+)").Groups[1].Value;
			string value2 = Regex.Match(input, "DTSGInitData\",\\[\\],{\"token\":\"(.*?)\"").Groups[1].Value;
			string value3 = Regex.Match(input, "LSD\",\\[\\],{\"token\":\"(.*?)\"").Groups[1].Value;
			if (value != "")
			{
				string value4 = Regex.Match(EEA8598B, "c_user=(\\d+)").Groups[1].Value;
				string text = "https://www.facebook.com/api/graphql/";
				string d = "av=" + value4 + "&__user=" + value4 + "&__a=1&__dyn=&__csr=&__req=&__hs=&dpr=&__ccg=&__rev=&__s=&__hsi=&__comet_req=15&fb_dtsg=" + value2 + "&jazoest=22037&lsd=" + value3 + "&__spin_r=&__spin_b=&__spin_t=&fb_api_caller_class=RelayModern&fb_api_req_friendly_name=ProfilePlusCometAcceptOrDeclineAdminInviteMutation&variables=%7B%22input%22%3A%7B%22client_mutation_id%22%3A%222%22%2C%22actor_id%22%3A%22" + value4 + "%22%2C%22is_accept%22%3Atrue%2C%22profile_admin_invite_id%22%3A%22" + value + "%22%2C%22user_id%22%3A%22" + string_10 + "%22%7D%2C%22scale%22%3A1%7D&server_timestamps=true&doc_id=6438160746194698";
				input = requestXNet.method_1(text, d);
				result = input.Contains("accept_or_decline_profile_plus_admin_invite") && !input.Contains("\"errors\"");
				return result;
			}
			return result;
		}
		catch (Exception)
		{
			return result;
		}
	}

	internal string method_81(string string_10, string string_11)
	{
		string text = "";
		string_10 = string_10.smethod_1();
		if (string_10 == "")
		{
			string text2 = (from string_0 in SetupFolder.smethod_4()
				orderby Guid.NewGuid()
				select string_0).First();
			string text3 = (from string_0 in SetupFolder.B92F5E26()
				orderby Guid.NewGuid()
				select string_0).First().Trim();
			string text4 = (from string_0 in SetupFolder.smethod_5()
				orderby Guid.NewGuid()
				select string_0).First();
			string_10 = text2 + ((text3 == "") ? " " : (" " + text3 + " ")) + text4;
		}
		if (string_11 == "")
		{
			string_11 = Commom.B820DC86(1, "a_A");
		}
		if (Commom.smethod_45(string_11))
		{
			if (!GetURL().StartsWith("https://www.facebook.com") || GetURL().Contains("https://www.facebook.com/api/graphql"))
			{
				method_12("https://www.facebook.com/");
			}
			string string_12 = Commom.FD9AD412("CreatePagePro5").Replace("{pageName}", string_10).Replace("{catagoryId}", string_11);
			text = method_14(string_12).ToString();
		}
		else
		{
			string string_13 = "input[aria-label^=\"Category\"], input[aria-label*=\"Hạng mục\"]";
			string string_14 = "[role=\"listbox\"] [role=\"option\"]";
			string string_15 = "[aria-label=\"Create Page\"], [aria-label=\"Tạo Trang\"], [aria-label*=\"Create\"], [aria-label*=\"Tạo\"]";
			string f939F = "[aria-label=\"Create Page\"] [role=\"progressbar\"], [aria-label=\"Tạo Trang\"] [role=\"progressbar\"], [role=\"progressbar\"]";
			method_49();
			method_53();
			while (true)
			{
				IL_0434:
				method_12("https://www.facebook.com/pages/creation/");
				F8091028(2.0);
				int num = method_125();
				if (num == 1)
				{
					continue;
				}
				if (new List<int> { -3, -2, -1, 2 }.Contains(num))
				{
					break;
				}
				List<string> second = BE0C6B9C();
				int tickCount = Environment.TickCount;
				int num2 = 60;
				while (true)
				{
					string text5 = method_15(0.0, new List<string> { "input[aria-label^=\"Page name\"]", "input[aria-label*=\"Tên Trang\"]", "span + [type=\"text\"]", "[href^=\"/pages/creation/\"],[aria-label^=\"Create new \" i]" });
					switch (text5)
					{
					case "[href^=\"/pages/creation/\"],[aria-label^=\"Create new \" i]":
						if (D7A424AE("[href^=\"/pages/creation/?profile_switcher_unified_creation\"]"))
						{
							method_18("[href^=\"/pages/creation/?profile_switcher_unified_creation\"]");
						}
						else if (D7A424AE("//*[text()=\"Public Page\"]"))
						{
							method_18("//*[text()=\"Public Page\"]");
							F8091028(1.0);
							method_19("[aria-label=\"Next\"], [aria-label=\"Tiếp\"]");
						}
						else
						{
							method_18(text5);
						}
						goto IL_0294;
					default:
						method_60();
						num = method_125();
						if (num == 1)
						{
							goto IL_0434;
						}
						if (new List<int> { -3, -2, -1, 2 }.Contains(num))
						{
							break;
						}
						goto IL_0294;
					case "input[aria-label^=\"Page name\"]":
					case "input[aria-label*=\"Tên Trang\"]":
					case "[aria-label^=\"Page name\"] input":
					case "span + [type=\"text\"]":
						{
							method_18(text5);
							method_29(text5);
							method_22(text5, string_10);
							F8091028(2.0);
							method_18(string_13);
							method_22(string_13, string_11);
							F8091028(2.0);
							if (!D7A424AE(string_14, 10.0))
							{
								method_37();
							}
							else
							{
								method_18(string_14);
								F8091028(2.0);
								method_18(string_15);
								F8091028(2.0);
								if (method_33(f939F, 60))
								{
									text = BE0C6B9C().Except(second).FirstOrDefault();
									if (!string.IsNullOrEmpty(text))
									{
										method_13();
										method_82(10);
									}
									break;
								}
							}
							goto IL_0294;
						}
						IL_0294:
						if (Environment.TickCount - tickCount <= num2 * 1000)
						{
							goto IL_02ab;
						}
						break;
					}
					break;
					IL_02ab:
					F8091028(2.0);
				}
				break;
			}
			method_54();
		}
		return text;
	}

	public bool method_82(int int_4 = 0)
	{
		try
		{
			if (int_4 > 0)
			{
				WebDriverWait webDriverWait = new WebDriverWait(ChromeDriver_0, TimeSpan.FromSeconds(int_4));
				webDriverWait.Until(ExpectedConditions.AlertIsPresent());
			}
			ChromeDriver_0.SwitchTo().Alert().Accept();
			return true;
		}
		catch
		{
		}
		return false;
	}

	internal bool method_83(string D52E5A1F, string string_10)
	{
		if (!GetURL().StartsWith("https://www.facebook.com") || GetURL().Contains("https://www.facebook.com/api/graphql"))
		{
			method_12("https://www.facebook.com/");
		}
		method_87(D52E5A1F);
		method_12("https://www.facebook.com/settings/?tab=profile_access");
		string string_11 = "[{\"name\":\"pageId\", \"value\":\"" + D52E5A1F + "\", \"type\":\"text\"},{\"name\":\"toUid\", \"value\":\"" + string_10 + "\", \"type\":\"text\"},{\"name\":\"pass\", \"value\":\"" + C234EEAA + "\", \"type\":\"text\"}]";
		string json = method_66("ShareAdminPagePro5", string_11);
		JObject jObject = JObject.Parse(json);
		bool result = Convert.ToBoolean(jObject["success"]);
		method_87("");
		return result;
	}

	public string method_84()
	{
		return Regex.Match(method_40(), "i_user=(\\d+)").Groups[1].Value;
	}

	internal bool method_85(string B2164BBA, string A0934F3A)
	{
		if (!GetURL().StartsWith("https://www.facebook.com") || GetURL().Contains("https://www.facebook.com/api/graphql"))
		{
			method_12("https://www.facebook.com/");
		}
		if (method_84() != B2164BBA)
		{
			method_87(B2164BBA);
			method_12("https://www.facebook.com/settings/?tab=profile_access");
		}
		string string_ = "[{\"name\":\"pageId\", \"value\":\"" + B2164BBA + "\", \"type\":\"text\"},{\"name\":\"toUid\", \"value\":\"" + A0934F3A + "\", \"type\":\"text\"},{\"name\":\"pass\", \"value\":\"" + C234EEAA + "\", \"type\":\"text\"}]";
		string json = method_66("RemoveAdminPagePro5", string_);
		JObject jObject = JObject.Parse(json);
		bool result = Convert.ToBoolean(jObject["success"]);
		method_87("");
		return result;
	}

	public string method_86(List<string> list_0)
	{
		int count = method_30("[aria-labelledby=\"dialog_title\"][role=\"dialog\"] [role=\"listitem\"]");
		List<string> list = (from int_0 in Enumerable.Range(0, count)
			select int_0.ToString()).ToList();
		string text;
		string item;
		do
		{
			if (list.Count() != 0)
			{
				text = list.smethod_8();
				list.Remove(text);
				item = method_6("[aria-labelledby=\"dialog_title\"][role=\"dialog\"] [role=\"listitem\"]|" + text);
				continue;
			}
			return "";
		}
		while (list_0.Contains(item));
		return text;
	}

	public List<string> BE0C6B9C()
	{
		List<string> list = new List<string>();
		if (!GetURL().StartsWith("https://www.facebook.com"))
		{
			method_12("https://www.facebook.com/api/graphql");
		}
		string string_ = Commom.FD9AD412("GetPagePro5");
		string text = method_14(string_).ToString();
		return text.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList();
	}

	public void method_87(string A98E89AB)
	{
		try
		{
			OpenQA.Selenium.Cookie cookie = new OpenQA.Selenium.Cookie("i_user", A98E89AB, ".facebook.com", "/", DateTime.Now.AddDays(10.0));
			ChromeDriver_0.Manage().Cookies.AddCookie(cookie);
			method_13();
		}
		catch (Exception exception_)
		{
			method_46(exception_);
		}
	}

	public void A5326904()
	{
		if (method_61() != 1)
		{
			method_12("https://www.facebook.com/");
		}
		try
		{
			string string_ = Commom.FD9AD412("IncomingCallSounds");
			method_14(string_).ToString();
			string_ = Commom.FD9AD412("MessageSounds");
			method_14(string_).ToString();
			string_ = Commom.FD9AD412("PopupNewMessages");
			method_14(string_).ToString();
			string_ = Commom.FD9AD412("ShowContacts");
			method_14(string_).ToString();
		}
		catch (Exception)
		{
		}
	}

	public string FB001323()
	{
		string text = method_66("GetTokenEAABs");
		if (!text.StartsWith("EAA"))
		{
			text = "";
		}
		return text;
	}

	public string method_88()
	{
		string text = method_66("GetTokenEAAAAU");
		if (text.StartsWith("EAA"))
		{
			return text;
		}
		int num = 0;
		while (true)
		{
			if (num < 3)
			{
				text = Commom.smethod_6(B4208531, C234EEAA, A1BF36A2, A3A32284, Int32_1).Split('|')[0];
				if (text.StartsWith("EAA"))
				{
					break;
				}
				num++;
				continue;
			}
			return "";
		}
		return text;
	}

	public string DC8F5A1A()
	{
		string text = "";
		if (!text.StartsWith("EAA"))
		{
			for (int i = 0; i < 3; i++)
			{
				string a1BF36A = A1BF36A2;
				string string_ = "[{\"name\":\"fa2\", \"value\":\"" + a1BF36A + "\", \"type\":\"text\"}]";
				text = method_66("GetTokenEAAG", string_);
				if (text.StartsWith("EAA"))
				{
					break;
				}
				method_59();
				F8091028(3.0);
			}
		}
		return text;
	}

	public string method_89()
	{
		string text = method_66("GetTokenEAAAAY");
		if (text.StartsWith("EAA"))
		{
			return text;
		}
		text = Commom.B0B017A1(B4208531, C234EEAA, A1BF36A2, A3A32284, Int32_1).Split('|')[0];
		if (text.StartsWith("EAA"))
		{
			return text;
		}
		return "";
	}

	public string F23C6F07()
	{
		string text = method_66("GetTokenEAABw");
		if (!text.StartsWith("EAA"))
		{
			text = "";
		}
		return text;
	}

	public string D7BD1D96(string string_10, int AF2ADA09)
	{
		try
		{
			string string_11 = $"[{{\"name\":\"tuKhoa\", \"value\":\"{string_10}\", \"type\":\"text\"}}, {{\"name\":\"limit\", \"value\":\"{AF2ADA09}\", \"type\":\"number\"}}]";
			return method_66("SearchGroup", string_11);
		}
		catch (Exception)
		{
		}
		return "";
	}

	public bool ED3CEFB3()
	{
		try
		{
			string json = method_66("Logout");
			JObject jObject = JObject.Parse(json);
			return Convert.ToBoolean(jObject["success"]);
		}
		catch (Exception)
		{
		}
		return false;
	}

	public string method_90()
	{
		return method_66("UnlinkInstagram");
	}

	public string method_91(string D10F6D9D)
	{
		string string_ = "[{\"name\":\"password\", \"value\":\"" + D10F6D9D + "\", \"type\":\"text\"}]";
		string json = method_66("LinkInstagram", string_);
		JObject jObject = JObject.Parse(json);
		return string.Format("{0}|{1}|{2}|{3}", jObject["success"], jObject["username"], jObject["password"], jObject["email"]);
	}

	private string method_92(int B5A0C206, string string_10)
	{
		return Commom.B820DC86(B5A0C206, string_10);
	}

	private string D5ABA580(string string_10, string string_11, int BAB5E582, string FD8725B9, string C43EA2A0)
	{
		if (CD930D04())
		{
			return "";
		}
		int tickCount = Environment.TickCount;
		while (true)
		{
			string text = RunCodeChrome($"GetOtpMailKhoiPhuc('{string_10}', {BAB5E582}, '{string_11}')");
			if (!(text != C43EA2A0))
			{
				if (Environment.TickCount - tickCount > BAB5E582 * 1000 || CD930D04())
				{
					break;
				}
				F8091028(3.0);
				continue;
			}
			return text;
		}
		return "";
	}

	private string F0183F27(int C8B36594, string string_10, string EB1B91A9, int int_4)
	{
		if (CD930D04() || E184CD03())
		{
			return "";
		}
		return RunCodeChrome($"ResolveImageMicrosoft({C8B36594}, '{string_10}', '{EB1B91A9}', {int_4})");
	}

	private string method_93()
	{
		int num = C5034B95.smethod_0("configHotmail").method_2("typePassword");
		string text = C5034B95.smethod_0("configHotmail").BDB80B23("txtPassChiDinh");
		if (num == 0)
		{
			return method_92(3, "A") + method_92(3, "a") + method_92(3, "0") + "@";
		}
		return text.smethod_1(2);
	}

	private (string mailKp, string passMailKp) CF1EBD05(string mail)
	{
		bool ckbThemKyTuGetnada = C5034B95.smethod_0("configHotmail").method_3("ckbThemKyTuGetnada");
		int typeKyTu = C5034B95.smethod_0("configHotmail").method_2("typeKyTu");
		string txtKyTuChiDinh = C5034B95.smethod_0("configHotmail").BDB80B23("txtKyTuChiDinh");
		string duoiMail = "";
		string item = "";
		switch (C5034B95.smethod_0("configHotmail").method_2("cbbTypeEmail"))
		{
		case 0:
			duoiMail = C5034B95.smethod_0("configHotmail").BDB80B23("cbbDomainGetnada", "getnada.com");
			break;
		case 1:
			duoiMail = C5034B95.smethod_0("configHotmail").BDB80B23("cbbDomainMoakt", "teml.net");
			break;
		case 2:
			duoiMail = C5034B95.smethod_0("configHotmail").BDB80B23("txtDomainGenerator");
			break;
		case 3:
			duoiMail = "otpgmail.com";
			break;
		case 4:
			duoiMail = "mailnesia.com";
			break;
		case 5:
			duoiMail = "smvmail.com";
			break;
		case 8:
			duoiMail = C5034B95.smethod_0("configHotmail").BDB80B23("cbbDomainMailtula", "mailtula.com");
			break;
		case 9:
			duoiMail = C5034B95.smethod_0("configHotmail").BDB80B23("txtDomainMailtm");
			item = Commom.B820DC86(10, "a_A_0");
			break;
		}
        //string item2 = RunCodeChrome($"GenerateRecoveryMail('{mail}', {method_4(ckbThemKyTuGetnada)}, {typeKyTu}, '{txtKyTuChiDinh}', '{duoiMail}')");
        string item2 = MaxCareLibPro.Common.GenerateRecoverybyhongbeoiii(mail, ckbThemKyTuGetnada, typeKyTu, txtKyTuChiDinh, duoiMail);
        return (item2, item);
	}

	public string method_94(string string_10, string string_11, string string_12, string A9304E36, GClass4 gclass4_0 = null)
	{
		string_10 = string_10.Trim();
		string_11 = string_11.Trim();
		string_12 = string_12.Trim();
		A9304E36 = A9304E36.Trim();
		if (gclass4_0 == null)
		{
			gclass4_0 = new GClass4();
		}
		bool flag = gclass4_0.method_3("UnlockHotmail");
		bool flag2 = gclass4_0.method_3("ThemMailKhoiPhuc2");
		int c8B = C5034B95.smethod_0("configRegHotmail").method_2("typeCaptcha");
		string string_13 = C5034B95.smethod_0("configRegHotmail").BDB80B23("txtCaptcha_" + c8B);
		int num = C5034B95.smethod_0("configHotmail").method_2("nudTimeoutGetOtpGetnada", 60);
		string text = C5034B95.smethod_0("configHotmail").method_1("lstProxyGetnada").smethod_8();
		if (string.IsNullOrEmpty(text))
		{
			text = DF115529;
		}
		int num2 = num + 60;
		int num3 = num;
		int int_ = 60;
		GClass4 gClass = new GClass4();
		gClass.method_4("success", false);
		gClass.method_4("error", "");
		gClass.method_4("mailRecover", string_12);
		gClass.method_4("passMailRecover", A9304E36);
		gClass.method_4("passmail", string_11);
		if (flag2)
		{
			method_12("https://login.live.com/login.srf?wa=wsignin1.0&rpsnv=159&ct=1725608543&rver=7.5.2156.0&wp=SA_20MIN&wreply=https%3A%2F%2Faccount.live.com%2Fpassword%2Fchange%3Frefd%3Daccount.microsoft.com%26fref%3Dhome.banner.changepwd%26uaid%3D0a801d2df34b466a81ca4fd348ad36c5&lc=1033&id=38936&mkt=en-US&uaid=0a801d2df34b466a81ca4fd348ad36c5");
		}
		else if (flag)
		{
			method_12(C5034B95.smethod_0("configHotmail").BDB80B23("cbbWebLogin", "https://www.microsoft.com/vi-vn/microsoft-365/"));
		}
		else
		{
			method_12("https://login.live.com/login.srf?wa=wsignin1.0&rpsnv=15&ct=1691141884&rver=7.0.6737.0&wp=MBI_SSL&wreply=https%3a%2f%2foutlook.live.com%2fowa%2f%3fnlp%3d1%26RpsCsrfState%3dd7a5dc50-1baa-7441-e411-465bdcd16528&id=292841&aadredir=1&CBCXT=out&lw=1&fl=dob%2cflname%2cwld&cobrandid=90015");
		}
		F8091028(1.0);
		int num4 = 0;
		int num5 = 10;
		int num6 = 0;
		int num7 = num3 / 10;
		string text2 = "";
		int num8 = 0;
		int num9 = 2;
		int num10 = 0;
		int num11 = 3;
		int num12 = 3;
		string text3 = "";
		string text4 = "";
		string text5 = "";
		string text6 = "";
		bool flag3 = false;
		string string_14 = "https://outlook.live.com/mail/0/";
		int tickCount = Environment.TickCount;
		while (true)
		{
			string text7;
			if (!CD930D04() && !E184CD03())
			{
				if (Environment.TickCount - tickCount < num2 * 1000)
				{
					text7 = method_15(0.0, new List<string>
					{
						"[name=\"loginfmt\"][aria-required=\"true\"]", "#usernameEntry", "[name=\"passwd\"][aria-required=\"true\"]", "#iLandingViewAction", "#btnAskLater", "[name=\"iProofEmail\"]", "#idDiv_SAOTCS_Proofs,[aria-labelledby^=\"errorText \"][data-testid=\"tileList\"]", "#idTxtBx_SAOTCS_ProofConfirmation,#proof-confirmation", "[name=\"EmailAddress\"]", "[name=\"DontShowAgain\"]",
						"#O365_MainLink_Me,#mectrl_viewAccount", "#StartAction", "#iOttText,#otc-confirmation-input,[name=\"otc\"]", "#iCancel", "#iLooksGood", "[data-task=\"signin\"],#mectrl_main_trigger", "#idA_PWD_SwitchToPassword", "#loadingScreen", "#iSelectProofAction", "#iVerifyText",
						"#iResetPasswordAction", "#iResetSuccessAction", "[name=\"passwd\"]", "[name=\"loginfmt\"]", "#idDiv_SAOTCS_Proofs", "[id^=\"c-shellmenu_custom_outline_newtab_signin_\"]", "[data-testid=\"routeAnimationFluent\"] [data-testid=\"primaryButton\"]", "#i1011[href^=\"https://account.live.com/ResetPassword.aspx\"]", "[role=\"dialog\"] [data-bi-id=\"choice-i-am-a-parent\"]", "#iSigninName",
						"[data-testid=\"tileList\"] [role=\"listitem\"]", "[data-testid=\"proof-confirmation-email-input\"] input"
					});
					if (text7 != "")
					{
						num4 = 0;
					}
					string text8 = text7;
					string text9 = text8;
					uint num13 = AFAE75A0.smethod_0(text9);
					if (num13 <= 2170474919u)
					{
						if (num13 <= 1144402631)
						{
							if (num13 <= 654325030)
							{
								if (num13 <= 160560651)
								{
									if (num13 != 61418301)
									{
										if (num13 == 160560651 && text9 == "#iLandingViewAction")
										{
											goto IL_06bf;
										}
									}
									else if (text9 == "#iResetSuccessAction")
									{
										method_18(text7);
										goto IL_17ef;
									}
								}
								else if (num13 != 261348265)
								{
									if (num13 == 654325030 && text9 == "[data-testid=\"tileList\"] [role=\"listitem\"]")
									{
										goto IL_1067;
									}
								}
								else if (text9 == "[name=\"DontShowAgain\"]")
								{
									method_18(text7);
									F8091028(1.0);
									method_18("#idSIButton9, #acceptButton");
									goto IL_17ef;
								}
							}
							else if (num13 <= 926608917)
							{
								if (num13 != 853575775)
								{
									if (num13 == 926608917 && text9 == "[name=\"passwd\"][aria-required=\"true\"]")
									{
										goto IL_0e20;
									}
								}
								else if (text9 == "[name=\"loginfmt\"]")
								{
									goto IL_04e8;
								}
							}
							else if (num13 != 1020151071)
							{
								if (num13 == 1144402631 && text9 == "[name=\"loginfmt\"][aria-required=\"true\"]")
								{
									goto IL_04e8;
								}
							}
							else if (text9 == "#iCancel")
							{
								method_18(text7);
								goto IL_17ef;
							}
						}
						else if (num13 <= 1311303583)
						{
							if (num13 <= 1249266990)
							{
								if (num13 != 1208005370)
								{
									if (num13 == 1249266990 && text9 == "#usernameEntry")
									{
										if (method_5(text7) != "")
										{
											text6 = method_15(0.0, new List<string> { "[data-testid=\"usernameEntry\"] [role=\"alert\"]" });
											text3 = method_6(text6);
											if (text3 != "")
											{
												gClass.method_4("error", "Sai email");
												break;
											}
										}
										else
										{
											EB2B3FB0(text7);
											method_22(text7, string_10);
											F8091028(1.0);
											method_18("[data-testid=\"primaryButton\"]");
										}
										goto IL_17ef;
									}
								}
								else if (text9 == "#loadingScreen")
								{
									num4++;
									if (num4 >= 5)
									{
										num4 = 0;
										method_13();
									}
									goto IL_17ef;
								}
							}
							else if (num13 != 1301603804)
							{
								if (num13 == 1311303583 && text9 == "#btnAskLater")
								{
									goto IL_06bf;
								}
							}
							else if (text9 == "[role=\"dialog\"] [data-bi-id=\"choice-i-am-a-parent\"]")
							{
								break;
							}
						}
						else if (num13 <= 1599624365)
						{
							if (num13 != 1317621506)
							{
								if (num13 == 1599624365 && text9 == "[data-task=\"signin\"],#mectrl_main_trigger")
								{
									if (D7A424AE("a[id*=\"_rememberedAccount_\"]") && method_27("a[id*=\"_rememberedAccount_\"]"))
									{
										method_12(string_14);
									}
									else
									{
										method_18(text7);
									}
									goto IL_17ef;
								}
							}
							else if (text9 == "[data-testid=\"proof-confirmation-email-input\"] input")
							{
								goto IL_0ac0;
							}
						}
						else if (num13 != 2053805095)
						{
							if (num13 == 2170474919u && text9 == "#iResetPasswordAction")
							{
								text3 = method_14("return document.querySelector('#pNewPwdErrorArea').innerText");
								if (!(text3 != "") || !method_27("#pNewPwdErrorArea"))
								{
									if (method_5("#iPassword") == "")
									{
										string_11 = method_93();
										gClass.method_4("passmail", string_11);
										method_22("#iPassword", string_11);
										F8091028(1.0);
										method_22("#iRetypePassword", string_11);
										F8091028(1.0);
									}
									method_18(text7);
									goto IL_17ef;
								}
								gClass.method_4("error", "Lỗi khi nhập pass mới");
								break;
							}
						}
						else if (text9 == "#O365_MainLink_Me,#mectrl_viewAccount")
						{
							if (!GetURL().Contains("https://outlook.live.com/"))
							{
								method_12(string_14);
							}
							gClass.method_4("success", true);
							break;
						}
					}
					else if (num13 <= 3576173000u)
					{
						if (num13 <= 2620677736u)
						{
							if (num13 <= 2440571791u)
							{
								if (num13 != 2221530851u)
								{
									if (num13 == 2440571791u && text9 == "#iVerifyText")
									{
										num6++;
										text5 = D5ABA580(string_12, A9304E36, 10, text, text2);
										switch (text5)
										{
										case "":
											if (num6 < num7)
											{
												goto IL_17ef;
											}
											gClass.method_4("error", "Không lấy được otp");
											break;
										default:
											text2 = text5;
											EB2B3FB0(text7);
											method_22(text7, text5);
											F8091028(1.0);
											method_18("#iVerifyIdentityAction");
											goto IL_17ef;
										case "too_many_requests":
											gClass.method_4("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
											break;
										case "fail":
											gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
											break;
										}
										break;
									}
								}
								else if (text9 == "#idA_PWD_SwitchToPassword")
								{
									method_18(text7);
									goto IL_17ef;
								}
							}
							else if (num13 != 2548005543u)
							{
								if (num13 == 2620677736u && text9 == "#StartAction")
								{
									gClass.method_4("error", "Hotmail bị khóa (1)");
									break;
								}
							}
							else if (text9 == "#iSelectProofAction")
							{
								text3 = method_6("#proofInput0Error");
								if (!(text3 != ""))
								{
									if (D7A424AE("//input[contains(@name,\"ProofOption\")][./following-sibling::span[contains(text(),'" + string_12.Split('@')[1] + "')]]"))
									{
										method_18("//input[contains(@name,\"ProofOption\")][./following-sibling::span[contains(text(),'" + string_12.Split('@')[1] + "')]]");
										F8091028(2.0);
										text2 = D5ABA580(string_12, A9304E36, 0, text, "");
										if (!(text2 == "fail"))
										{
											EB2B3FB0("input[name*=\"Email\"], input[type=\"email\"]");
											method_22("input[name*=\"Email\"], input[type=\"email\"]", string_12.Split('@')[0]);
											F8091028(2.0);
											method_18(text7);
											goto IL_17ef;
										}
										gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
										break;
									}
									gClass.method_4("error", "Mail khôi phục không đu\u0301ng");
									break;
								}
								gClass.method_4("error", "Lô\u0303i reset pass");
								break;
							}
						}
						else if (num13 <= 3188555620u)
						{
							if (num13 != 3002727654u)
							{
								if (num13 == 3188555620u && text9 == "#idTxtBx_SAOTCS_ProofConfirmation,#proof-confirmation")
								{
									goto IL_0ac0;
								}
							}
							else if (text9 == "[name=\"iProofEmail\"]")
							{
								F8091028(3.0);
								text3 = method_6("#iProofInputError");
								if (!(text3 != ""))
								{
									if (!D7A424AE("#iCollectPhoneViewSkip") || !method_27("#iCollectPhoneViewSkip"))
									{
										if (D7A424AE("[name=\"proof\"]"))
										{
											string text10 = method_14("var x=[]; document.querySelectorAll('[name=\"proof\"]').forEach(e => {x.push(e.value)}); return x.join('|');");
											if (!text10.Contains("@"))
											{
												gClass.method_4("error", "Xác minh phone");
												break;
											}
											if (string_12 == "" && string_12 == "")
											{
												gClass.method_4("error", "Xác minh mail khôi phục");
												break;
											}
											string text11 = "";
											MatchCollection matchCollection = Regex.Matches(text10, "\\@(.*?)\\|");
											foreach (Match item in matchCollection)
											{
												if (string_12.Split('@')[1] == item.Groups[1].Value)
												{
													text11 = item.Groups[1].Value;
													break;
												}
											}
											if (text11 == "")
											{
												gClass.method_4("error", "Mail khôi phục không khớp");
												break;
											}
											method_14("document.querySelectorAll('[name=\"proof\"]').forEach(e=>{if(e.getAttribute('value').includes('" + text11 + "')) e.click()})");
											F8091028(1.0);
										}
										if (!(string_12 == ""))
										{
											text2 = D5ABA580(string_12, A9304E36, 0, text, "");
											if (!(text2 == "fail"))
											{
												method_22(text7, string_12.Split('@')[0]);
												F8091028(1.0);
												method_18("#iSelectProofAction");
												goto IL_17ef;
											}
											gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
											break;
										}
										gClass.method_4("error", "Xác minh mail khôi phục");
										break;
									}
									gClass.method_4("error", "Hotmail bị khóa (2)");
									break;
								}
								gClass.method_4("error", "Sai mail khôi phục");
								break;
							}
						}
						else
						{
							switch (num13)
							{
							case 3576173000u:
								if (text9 == "[data-testid=\"routeAnimationFluent\"] [data-testid=\"primaryButton\"]")
								{
									method_18(text7);
									goto IL_17ef;
								}
								break;
							case 3283083884u:
								if (text9 == "#iSigninName")
								{
									EB2B3FB0(text7);
									method_22(text7, string_10);
									F8091028(1.0);
									method_18("#resetPwdHipAction");
									goto IL_17ef;
								}
								break;
							}
						}
					}
					else if (num13 <= 3904434194u)
					{
						if (num13 <= 3815666825u)
						{
							if (num13 != 3751185834u)
							{
								if (num13 == 3815666825u && text9 == "[name=\"passwd\"]")
								{
									goto IL_0e20;
								}
							}
							else if (text9 == "#iLooksGood")
							{
								method_18(text7);
								goto IL_17ef;
							}
						}
						else if (num13 != 3858357123u)
						{
							if (num13 == 3904434194u && text9 == "#i1011[href^=\"https://account.live.com/ResetPassword.aspx\"]")
							{
								gClass.method_4("error", "Sign-in is blocked");
								break;
							}
						}
						else if (text9 == "#idDiv_SAOTCS_Proofs,[aria-labelledby^=\"errorText \"][data-testid=\"tileList\"]")
						{
							goto IL_1067;
						}
					}
					else if (num13 <= 3966638439u)
					{
						if (num13 != 3911541265u)
						{
							if (num13 == 3966638439u && text9 == "#iOttText,#otc-confirmation-input,[name=\"otc\"]")
							{
								if (D7A424AE("#idA_PWD_SwitchToPassword") && method_27("#idA_PWD_SwitchToPassword"))
								{
									method_18("#idA_PWD_SwitchToPassword");
								}
								else if (D7A424AE("#iFinishViewAction") && method_27("#iFinishViewAction"))
								{
									method_18("#iFinishViewAction");
								}
								else if (D7A424AE("#iCollectProofsViewAlternate") && method_27("#iCollectProofsViewAlternate"))
								{
									method_18("#iCollectProofsViewAlternate");
								}
								else if (D7A424AE("#iReviewProofsViewAction") && method_27("#iReviewProofsViewAction"))
								{
									method_18("#iReviewProofsViewAction");
								}
								else if (D7A424AE("#iRepeatCompromisedViewAction") && method_27("#iRepeatCompromisedViewAction"))
								{
									method_18("#iRepeatCompromisedViewAction");
								}
								else if (D7A424AE("#iShowSkip") && method_27("#iShowSkip"))
								{
									method_18("#iShowSkip");
								}
								else if (D7A424AE("[name=\"proof\"]") && method_27("[name=\"proof\"]"))
								{
									string text12 = method_14("var x=[]; document.querySelectorAll('[name=\"proof\"]').forEach(e => {x.push(e.value)}); return x.join('|');");
									if (!text12.Contains("@"))
									{
										gClass.method_4("error", "Xác minh phone");
										break;
									}
									if (string_12 == "")
									{
										gClass.method_4("error", "Xác minh mail khôi phục");
										break;
									}
									string text13 = "";
									MatchCollection matchCollection2 = Regex.Matches(text12, "\\@(.*?)\\|");
									foreach (Match item2 in matchCollection2)
									{
										if (string_12.Split('@')[1] == item2.Groups[1].Value)
										{
											text13 = item2.Groups[1].Value;
											break;
										}
									}
									if (text13 == "")
									{
										gClass.method_4("error", "Mail khôi phục không khớp");
										break;
									}
									method_14("document.querySelectorAll('[name=\"proof\"]').forEach(e=>{if(e.getAttribute('value').includes('" + text13 + "')) e.click()})");
									F8091028(1.0);
									method_18("#iNext,[name=\"otc-confirmation\"] button[type=\"submit\"],[name=\"OneTimeCodeViewForm\"] button[type=\"submit\"],#idSubmit_SAOTCC_Continue");
								}
								else if (D7A424AE("#maincontent #iPassword") && method_27("#maincontent #iPassword"))
								{
									if (method_5("#maincontent #iPassword") == "")
									{
										string_11 = method_93();
										gClass.method_4("passmail", string_11);
										method_22("#maincontent #iPassword", string_11);
										F8091028(1.0);
									}
									method_18("#iPasswordViewAction");
								}
								else if (!(string_12 == ""))
								{
									num6++;
									text5 = D5ABA580(string_12, A9304E36, 10, text, text2);
									switch (text5)
									{
									case "":
										if (num6 < num7)
										{
											goto IL_17ef;
										}
										gClass.method_4("error", "Không lấy được otp");
										break;
									default:
										text2 = text5;
										if (method_27(text7))
										{
											EB2B3FB0(text7);
											method_22(text7, text5);
											F8091028(1.0);
											method_18("#iVerifyCodeAction,#iNext,[name=\"otc-confirmation\"] button[type=\"submit\"],[name=\"OneTimeCodeViewForm\"] button[type=\"submit\"],#idSubmit_SAOTCC_Continue");
										}
										else
										{
											text7 = method_15(0.0, new List<string> { "[data-testid=\"codeEntryField\"] input" });
											EB2B3FB0(text7);
											method_22(text7, text5);
										}
										goto IL_17ef;
									case "too_many_requests":
										gClass.method_4("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
										break;
									case "fail":
										gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
										break;
									}
									break;
								}
								goto IL_17ef;
							}
						}
						else if (text9 == "[id^=\"c-shellmenu_custom_outline_newtab_signin_\"]")
						{
							string text14 = B9BE8807(text7, "href");
							if (text14 != "")
							{
								num12--;
								if (num12 < 0)
								{
									break;
								}
								method_12(text14);
							}
							else
							{
								method_12(string_14);
							}
							goto IL_17ef;
						}
					}
					else if (num13 != 4022600828u)
					{
						if (num13 == 4109521859u && text9 == "[name=\"EmailAddress\"]")
						{
							if (D7A424AE("#iEmailSection") && !method_27("#iEmailSection"))
							{
								method_31("#iEmailSection");
							}
							else if (D7A424AE("#iShowSkip") && method_27("#iShowSkip"))
							{
								method_18("#iShowSkip");
							}
							else
							{
								string text15 = E3A1A80C(string_10, string_11, string_12, A9304E36);
								GClass4 gClass2 = new GClass4(text15, F79F9AB5: true);
								if (!gClass2.method_3("success"))
								{
									gClass.method_4("error", "Yêu cầu add mail khôi phục");
									break;
								}
								string_12 = gClass2.BDB80B23("mailRecover");
								A9304E36 = gClass2.BDB80B23("passMailRecover");
								gClass.method_4("mailRecover", string_12);
								gClass.method_4("passMailRecover", A9304E36);
								method_12(string_14);
							}
							goto IL_17ef;
						}
					}
					else if (text9 == "#idDiv_SAOTCS_Proofs")
					{
						goto IL_17ef;
					}
					if (D7A424AE("#iNext") && method_27("#iNext"))
					{
						method_17("#iNext");
					}
					else
					{
						string text16 = GetURL();
						if (text16.StartsWith("https://privacynotice.account.microsoft.com/notice"))
						{
							method_18("button");
						}
						else
						{
							string text17 = AFACE5B4();
							if (text16.StartsWith("https://account.microsoft.com/auth/complete-client-signin-oauth-silent?state=") || text16.StartsWith("https://account.live.com/error.aspx?errcode=") || text16.Contains("chrome-error://chromewebdata/") || text17.Contains("Ref A:") || text17.Contains("Service Unavailable") || text17.Contains("ERR_HTTP2_PROTOCOL_ERROR") || text17.Contains("HTTP ERROR 503") || text17.Contains("ERR_TOO_MANY_RETRIES"))
							{
								num4++;
								if (num4 >= 5)
								{
									num4 = 0;
									method_12(string_14);
								}
							}
							else if (text16.StartsWith("https://www.office.com/?auth="))
							{
								method_12(string_14);
							}
							else if (D7A424AE("#app button"))
							{
								method_18("#app button");
							}
							else if (D7A424AE(".refreshPageButton"))
							{
								method_14("refreshPage();");
							}
							else
							{
								if (num4 >= num5)
								{
									break;
								}
								num4++;
							}
						}
					}
					goto IL_17ef;
				}
				gClass.method_4("error", "timeout");
				break;
			}
			gClass.method_4("error", "chrome_closed");
			break;
			IL_04e8:
			if (method_5(text7) != "")
			{
				text6 = method_15(0.0, new List<string> { "#usernameError", "[data-testid=\"inputComponentWrapper\"] [role=\"alert\"]" });
				text3 = method_6(text6);
				if (text3 != "")
				{
					gClass.method_4("error", "Sai email");
					break;
				}
			}
			else
			{
				EEB5149C(text7);
				method_22(text7, string_10);
				F8091028(1.0);
				method_18("#idSIButton9");
			}
			goto IL_17ef;
			IL_1067:
			if (flag3)
			{
				break;
			}
			if (!(string_12 == ""))
			{
				if (method_30("[role=\"listitem\"]") > 1)
				{
					text7 = "//*[@role='listitem'][.//*[contains(text(),'" + string_12.Split('@')[1] + "')]]";
					if (!D7A424AE(text7))
					{
						gClass.method_4("error", "Xác minh mail khôi phục cũ");
						break;
					}
					method_18(text7);
				}
				else
				{
					method_18(text7);
				}
				goto IL_17ef;
			}
			gClass.method_4("error", "Xác minh mail khôi phục cũ");
			if (method_6(text7).Contains("+"))
			{
				gClass.method_4("error", "Xác minh phone cũ");
			}
			break;
			IL_0ac0:
			text3 = method_14("return document.querySelector('#id_SAOTCS_Error_ProofConfirmation,#proof-confirmationError').innerText");
			if (!(text3 != ""))
			{
				text2 = D5ABA580(string_12, A9304E36, 0, text, "");
				if (!(text2 == "fail"))
				{
					EB2B3FB0(text7);
					method_22(text7, string_12.Split('*')[0]);
					F8091028(1.0);
					method_18(method_15(0.0, new List<string> { "#idSubmit_SAOTCS_SendCode,[name=\"proof-confirmation\"] button[type=\"submit\"]", "button[type=\"submit\"]" }));
					goto IL_17ef;
				}
				gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
				break;
			}
			gClass.method_4("error", "Xác minh mail khôi phục cũ");
			break;
			IL_0e20:
			if (D7A424AE("[id^=\"wlspispHIPBimg\"]"))
			{
				string text18 = method_14("var img=document.querySelector('[id^=\"wlspispHIPBimg\"]');var d=document.createElement('canvas');d.height=96;d.width=216;var ctx=d.getContext('2d');ctx.drawImage(img,0,0);var x=d.toDataURL(); return x").Replace("data:image/png;base64,", "");
				if (!(text18 == "") && !(text18 == "iVBORw0KGgoAAAANSUhEUgAAANgAAABgCAYAAAB/ubz1AAAAAXNSR0IArs4c6QAAAjZJREFUeF7t0zERAAAIAzHq3zQqfgsCOuT4nSNAIBNYtmyYAIETmCcgEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEBOYHCIQCAgtxTRMQmB8gEAoILMQ1TUBgfoBAKCCwENc0AYH5AQKhgMBCXNMEHrwyAGGfbFR9AAAAAElFTkSuQmCC"))
				{
					num10++;
					if (num10 > num11)
					{
						gClass.method_4("error", "Captcha");
						break;
					}
					text4 = F0183F27(c8B, string_13, text18, int_);
					if (text4 == "")
					{
						method_18("[id^=\"wlspispHIPNew\"]");
					}
					else
					{
						method_22("[id^=\"wlspispSolutionElement\"]", text4);
						F8091028(1.0);
						method_22(text7, string_11);
						F8091028(1.0);
						method_18("#idSIButton9");
					}
				}
			}
			else
			{
				text6 = method_15(0.0, new List<string> { "#passwordError", "[data-testid=\"inputComponentWrapper\"] [role=\"alert\"]", "[data-testid=\"passwordEntry\"] [role=\"alert\"]" });
				text3 = method_6(text6);
				if (text3 != "")
				{
					string text19 = method_15(0.0, new List<string>
					{
						"#idA_IL_ForgotPassword0",
						"[data-testid=\"passwordEntry\"]+div>button.fui-Link",
						text6 + " span"
					});
					if (text19 != "" && string_12 != "")
					{
						method_18(text19);
						goto IL_17ef;
					}
					num8++;
					if (num8 >= num9)
					{
						gClass.method_4("error", "Sai passmail");
						break;
					}
				}
				if (!(method_5(text7) != ""))
				{
					method_22(text7, string_11);
					F8091028(1.0);
					method_18("#idSIButton9,[data-testid=\"primaryButton\"]");
				}
			}
			goto IL_17ef;
			IL_17ef:
			F8091028(1.0);
			continue;
			IL_06bf:
			method_18(text7);
			goto IL_17ef;
		}
		if (!gClass.method_3("success") && gClass.BDB80B23("error") == "")
		{
			gClass.method_4("error", "fail");
		}
		return gClass.ED11179C();
	}

	public string E3A1A80C(string E70CEF04, string DA96A305, string A736EC03, string string_10)
	{
		int num = C5034B95.smethod_0("configHotmail").method_2("nudTimeoutGetOtpGetnada", 60);
		string text = C5034B95.smethod_0("configHotmail").method_1("lstProxyGetnada").smethod_8();
		if (string.IsNullOrEmpty(text))
		{
			text = DF115529;
		}
		int num2 = num + 60;
		int num3 = num;
		GClass4 gClass = new GClass4();
		gClass.method_4("success", false);
		gClass.method_4("error", "");
		gClass.method_4("mailRecover", A736EC03);
		gClass.method_4("passMailRecover", string_10);
		gClass.method_4("passmail", DA96A305);
		string string_11 = "https://account.live.com/proofs/Add?uaid=50148bd952d946c6bfd5a8e09f28f510&mpSplit=2&apt=2";
		method_12(string_11);
		F8091028(1.0);
		int tickCount = Environment.TickCount;
		int num4 = 0;
		int num5 = 10;
		int num6 = 0;
		int num7 = num3 / 10;
		string text2 = "";
		bool flag = false;
		string text3 = "";
		string text4 = "";
		while (true)
		{
			string text5 = method_15(0.0, new List<string> { "[name=\"EmailAddress\"]", "#iOttText,#otc-confirmation-input,[name=\"otc\"]", "#idDiv_SAOTCS_Proofs,[aria-labelledby^=\"errorText \"][data-testid=\"tileList\"]", "#idTxtBx_SAOTCS_ProofConfirmation,#proof-confirmation", "#idTxtBx_SAOTCC_OTC", "#O365_MainLink_Me", "#iCancel", "[name=\"passwd\"][aria-required=\"true\"]", "[data-testid=\"tileList\"] [role=\"listitem\"]", "[data-testid=\"proof-confirmation-email-input\"] input" });
			if (text5 != "")
			{
				num4 = 0;
			}
			string text6 = text5;
			string text7 = text6;
			uint num8 = AFAE75A0.smethod_0(text7);
			if (num8 <= 3188555620u)
			{
				if (num8 <= 926608917)
				{
					if (num8 != 654325030)
					{
						if (num8 == 926608917 && text7 == "[name=\"passwd\"][aria-required=\"true\"]")
						{
							text3 = method_14("return document.querySelector('#passwordError').innerText");
							if (!(text3 != ""))
							{
								if (!(method_5(text5) != ""))
								{
									method_22(text5, DA96A305);
									F8091028(1.0);
									method_18("#idSIButton9");
								}
								goto IL_0753;
							}
							gClass.method_4("error", "Sai passmail");
							break;
						}
					}
					else if (text7 == "[data-testid=\"tileList\"] [role=\"listitem\"]")
					{
						goto IL_02fd;
					}
				}
				else if (num8 != 1020151071)
				{
					if (num8 != 1317621506)
					{
						if (num8 == 3188555620u && text7 == "#idTxtBx_SAOTCS_ProofConfirmation,#proof-confirmation")
						{
							goto IL_01fc;
						}
					}
					else if (text7 == "[data-testid=\"proof-confirmation-email-input\"] input")
					{
						goto IL_01fc;
					}
				}
				else if (text7 == "#iCancel")
				{
					method_18(text5);
					goto IL_0753;
				}
			}
			else
			{
				if (num8 > 3858357123u)
				{
					if (num8 != 3966638439u)
					{
						if (num8 != 4109521859u)
						{
							if (num8 != 4138054670u || !(text7 == "#idTxtBx_SAOTCC_OTC"))
							{
								goto IL_0546;
							}
							if (!(A736EC03 == ""))
							{
								num6++;
								text4 = D5ABA580(A736EC03, string_10, 10, text, text2);
								switch (text4)
								{
								case "":
									break;
								default:
									goto IL_044e;
								case "too_many_requests":
									goto IL_08ff;
								case "fail":
									goto IL_0915;
								}
								if (num6 >= num7)
								{
									gClass.method_4("error", "Không lấy được otp");
									break;
								}
							}
						}
						else
						{
							if (!(text7 == "[name=\"EmailAddress\"]"))
							{
								goto IL_0546;
							}
							text3 = method_14("return document.querySelector('#EmailError').innerText");
							if (text3 != "")
							{
								if (!(text3.Contains("This is already part of your security info") && flag))
								{
									flag = false;
									gClass.method_4("error", "Lỗi khi nhập mail khôi phục");
								}
								break;
							}
							if (method_5(text5) == "")
							{
								(string mailKp, string passMailKp) tuple = CF1EBD05(E70CEF04);
								A736EC03 = tuple.mailKp;
								string_10 = tuple.passMailKp;
								text2 = D5ABA580(A736EC03, string_10, 0, text, "");
								if (text2 == "fail")
								{
									gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
									break;
								}
								EB2B3FB0(text5);
								method_22(text5, A736EC03);
								F8091028(1.0);
							}
							method_18("#iNext");
						}
					}
					else
					{
						if (!(text7 == "#iOttText,#otc-confirmation-input,[name=\"otc\"]"))
						{
							goto IL_0546;
						}
						flag = false;
						num6++;
						text4 = D5ABA580(A736EC03, string_10, 10, text, text2);
						switch (text4)
						{
						case "":
							break;
						default:
							goto IL_06dc;
						case "too_many_requests":
							goto IL_09a1;
						case "fail":
							goto IL_09b4;
						}
						if (num6 >= num7)
						{
							gClass.method_4("error", "Không lấy được otp");
							break;
						}
					}
					goto IL_0753;
				}
				if (num8 != 3797872910u)
				{
					if (num8 == 3858357123u && text7 == "#idDiv_SAOTCS_Proofs,[aria-labelledby^=\"errorText \"][data-testid=\"tileList\"]")
					{
						goto IL_02fd;
					}
				}
				else if (text7 == "#O365_MainLink_Me")
				{
					break;
				}
			}
			goto IL_0546;
			IL_044e:
			text2 = text4;
			EB2B3FB0(text5);
			method_22(text5, text4);
			F8091028(1.0);
			method_18("#idSubmit_SAOTCC_Continue");
			goto IL_0753;
			IL_09b4:
			gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
			break;
			IL_0546:
			if (D7A424AE("#iNext") && method_27("#iNext"))
			{
				method_17("#iNext");
			}
			else
			{
				string text8 = GetURL();
				if (text8.StartsWith("https://privacynotice.account.microsoft.com/notice"))
				{
					method_18("button");
				}
				else
				{
					string text9 = AFACE5B4();
					if (text8.StartsWith("https://account.microsoft.com/auth/complete-client-signin-oauth-silent?state=") || text8.StartsWith("https://account.live.com/error.aspx?errcode=") || text8.Contains("chrome-error://chromewebdata/") || text9.Contains("Ref A:") || text9.Contains("Service Unavailable") || text9.Contains("ERR_HTTP2_PROTOCOL_ERROR") || text9.Contains("HTTP ERROR 503") || text9.Contains("ERR_TOO_MANY_RETRIES"))
					{
						num4++;
						if (num4 >= 5)
						{
							num4 = 0;
							method_12(string_11);
						}
					}
					else if (D7A424AE(".refreshPageButton"))
					{
						method_14("refreshPage();");
					}
					else
					{
						if (num4 >= num5)
						{
							break;
						}
						num4++;
					}
				}
			}
			goto IL_0753;
			IL_02fd:
			if (flag)
			{
				break;
			}
			if (!C5034B95.smethod_0("configHotmail").method_3("ckbBoQuaNeuDaCoMailKP"))
			{
				if (!(A736EC03 == ""))
				{
					if (method_30("[role=\"listitem\"]") > 1)
					{
						text5 = "//*[@role='listitem'][.//*[contains(text(),'" + A736EC03.Split('@')[1] + "')]]";
						if (!D7A424AE(text5))
						{
							gClass.method_4("error", "Xác minh mail khôi phục cũ");
							break;
						}
						method_18(text5);
					}
					else
					{
						method_18(text5);
					}
					goto IL_0753;
				}
				gClass.method_4("error", "Xác minh mail khôi phục cũ");
				if (!method_6(text5).Contains("@"))
				{
					gClass.method_4("error", "Xác minh phone cũ");
				}
				break;
			}
			gClass.method_4("error", Language.GetValue("Bo\u0309 qua"));
			break;
			IL_01fc:
			text3 = method_14("return document.querySelector('#id_SAOTCS_Error_ProofConfirmation,#proof-confirmationError').innerText");
			if (!(text3 != ""))
			{
				text2 = D5ABA580(A736EC03, string_10, 0, text, "");
				if (!(text2 == "fail"))
				{
					EB2B3FB0(text5);
					method_22(text5, A736EC03.Split('*')[0]);
					F8091028(1.0);
					method_18(method_15(0.0, new List<string> { "#idSubmit_SAOTCS_SendCode,[name=\"proof-confirmation\"] button[type=\"submit\"]", "button[type=\"submit\"]" }));
					goto IL_0753;
				}
				gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
				break;
			}
			gClass.method_4("error", "Xác minh mail khôi phục cũ");
			break;
			IL_06dc:
			text2 = text4;
			if (method_27(text5))
			{
				EB2B3FB0(text5);
				method_22(text5, text4);
				F8091028(1.0);
				method_18("#iNext,[name=\"otc-confirmation\"] button[type=\"submit\"],[name=\"OneTimeCodeViewForm\"] button[type=\"submit\"],#idSubmit_SAOTCC_Continue");
			}
			else
			{
				text5 = method_15(0.0, new List<string> { "[data-testid=\"codeEntryField\"] input" });
				EB2B3FB0(text5);
				method_22(text5, text4);
			}
			flag = true;
			goto IL_0753;
			IL_0915:
			gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
			break;
			IL_09a1:
			gClass.method_4("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
			break;
			IL_0753:
			if (!CD930D04() && !E184CD03())
			{
				if (Environment.TickCount - tickCount < num2 * 1000)
				{
					F8091028(1.0);
					continue;
				}
				gClass.method_4("error", "timeout");
				break;
			}
			gClass.method_4("error", "chrome_closed");
			break;
			IL_08ff:
			gClass.method_4("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
			break;
		}
		if (!gClass.method_3("success") && gClass.BDB80B23("error") == "")
		{
			if (flag)
			{
				gClass.method_4("success", true);
				gClass.method_4("mailRecover", A736EC03);
				gClass.method_4("passMailRecover", string_10);
			}
			else
			{
				gClass.method_4("error", "Add mail khôi phục thất bại");
			}
		}
		return gClass.ED11179C();
	}

	public string C21E6A38(string FAB7970D, string string_10, string string_11, string string_12)
	{
		string text = C5034B95.smethod_0("configHotmail").method_1("lstProxyGetnada").smethod_8();
		if (string.IsNullOrEmpty(text))
		{
			text = DF115529;
		}
		int num = 120;
		GClass4 gClass = new GClass4();
		gClass.method_4("success", false);
		gClass.method_4("error", "");
		gClass.method_4("passmail", string_10);
		gClass.method_4("mailRecover", string_11);
		gClass.method_4("passMailRecover", string_12);
		string string_13 = "https://account.live.com/proofs/manage/additional?mkt=en-US&refd=account.microsoft.com&refp=security";
		method_12(string_13);
		F8091028(1.0);
		int tickCount = Environment.TickCount;
		int num2 = 0;
		int num3 = 10;
		int num4 = 0;
		int num5 = 6;
		string text2 = "";
		string text3 = "";
		string text4 = "";
		while (true)
		{
			string text5 = method_15(0.0, new List<string> { "[id*=\"Email\"]", "#iOttText,#otc-confirmation-input,[name=\"otc\"]", "#idDiv_SAOTCS_Proofs,[aria-labelledby^=\"errorText \"][data-testid=\"tileList\"]", "#idTxtBx_SAOTCS_ProofConfirmation,#proof-confirmation", "#idTxtBx_SAOTCC_OTC", "#iCancel", "[name=\"passwd\"][aria-required=\"true\"]", "[data-testid=\"tileList\"] [role=\"listitem\"]", "[data-testid=\"proof-confirmation-email-input\"] input" });
			if (text5 != "")
			{
				num2 = 0;
			}
			string text6 = text5;
			string text7 = text6;
			uint num6 = AFAE75A0.smethod_0(text7);
			if (num6 <= 1317621506)
			{
				if (num6 <= 926608917)
				{
					if (num6 != 654325030)
					{
						if (num6 == 926608917 && text7 == "[name=\"passwd\"][aria-required=\"true\"]")
						{
							text3 = method_14("return document.querySelector('#passwordError').innerText");
							if (!(text3 != ""))
							{
								if (!(method_5(text5) != ""))
								{
									EB2B3FB0(text5);
									method_22(text5, string_10);
									F8091028(1.0);
									method_18("#idSIButton9");
								}
								goto IL_074a;
							}
							gClass.method_4("error", "Sai passmail");
							break;
						}
					}
					else if (text7 == "[data-testid=\"tileList\"] [role=\"listitem\"]")
					{
						goto IL_021c;
					}
				}
				else if (num6 != 1020151071)
				{
					if (num6 == 1317621506 && text7 == "[data-testid=\"proof-confirmation-email-input\"] input")
					{
						goto IL_02a6;
					}
				}
				else if (text7 == "#iCancel")
				{
					method_18(text5);
					goto IL_074a;
				}
			}
			else
			{
				if (num6 > 3858357123u)
				{
					if (num6 != 3966638439u)
					{
						if (num6 != 4138054670u)
						{
							if (num6 != 4170035877u || !(text7 == "[id*=\"Email\"]"))
							{
								goto IL_0543;
							}
							if (D7A424AE("[name=\"EmailAddress\"]") && method_27("[name='EmailAddress']"))
							{
								text5 = "[name='EmailAddress']";
								text3 = method_14("return document.querySelector('#EmailError').innerText");
								if (text3 != "")
								{
									string_11 = "";
									gClass.method_4("error", "Lỗi khi nhập mail khôi phục");
									break;
								}
								if (method_5(text5) == "")
								{
									(string mailKp, string passMailKp) tuple = CF1EBD05(FAB7970D);
									string_11 = tuple.mailKp;
									string_12 = tuple.passMailKp;
									text2 = D5ABA580(string_11, string_12, 0, text, "");
									if (text2 == "fail")
									{
										gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
										break;
									}
									EB2B3FB0(text5);
									method_22(text5, string_11);
									F8091028(1.0);
								}
								method_18("#iNext");
							}
							else
							{
								if (!D7A424AE("#iBtn_action"))
								{
									for (int i = 0; i < 2; i++)
									{
										List<string> list = JArray.Parse(RunCodeChrome("GetMailKhoiPhuc()")).Values<string>().ToList();
										if (list.Count != 0)
										{
											if (list.Count != 1)
											{
												RunCodeChrome("XoaMailKhoiPhuc('" + string_11 + "')");
												method_13();
												continue;
											}
											gClass.method_4("success", true);
											break;
										}
										gClass.method_4("error", "Không ti\u0300m thâ\u0301y mail kp");
										break;
									}
									break;
								}
								method_18("#iBtn_action");
							}
						}
						else
						{
							if (!(text7 == "#idTxtBx_SAOTCC_OTC"))
							{
								goto IL_0543;
							}
							if (!(string_11 == ""))
							{
								num4++;
								text4 = D5ABA580(string_11, string_12, 10, text, text2);
								switch (text4)
								{
								case "":
									break;
								default:
									goto IL_04fa;
								case "too_many_requests":
									goto IL_0987;
								case "fail":
									goto IL_0999;
								}
								if (num4 >= num5)
								{
									gClass.method_4("error", "Không lấy được otp");
									break;
								}
							}
						}
					}
					else
					{
						if (!(text7 == "#iOttText,#otc-confirmation-input,[name=\"otc\"]"))
						{
							goto IL_0543;
						}
						num4++;
						text4 = D5ABA580(string_11, string_12, 10, text, text2);
						switch (text4)
						{
						case "":
							break;
						default:
							goto IL_06d6;
						case "too_many_requests":
							goto IL_09e1;
						case "fail":
							goto IL_09f3;
						}
						if (num4 >= num5)
						{
							gClass.method_4("error", "Không lấy được otp");
							break;
						}
					}
					goto IL_074a;
				}
				if (num6 != 3188555620u)
				{
					if (num6 == 3858357123u && text7 == "#idDiv_SAOTCS_Proofs,[aria-labelledby^=\"errorText \"][data-testid=\"tileList\"]")
					{
						goto IL_021c;
					}
				}
				else if (text7 == "#idTxtBx_SAOTCS_ProofConfirmation,#proof-confirmation")
				{
					goto IL_02a6;
				}
			}
			goto IL_0543;
			IL_0543:
			if (D7A424AE("#iNext") && method_27("#iNext"))
			{
				method_17("#iNext");
			}
			else
			{
				string text8 = GetURL();
				if (text8.StartsWith("https://privacynotice.account.microsoft.com/notice"))
				{
					method_18("button");
				}
				else
				{
					string text9 = AFACE5B4();
					if (text8.StartsWith("https://account.microsoft.com/auth/complete-client-signin-oauth-silent?state=") || text8.StartsWith("https://account.live.com/error.aspx?errcode=") || text8.Contains("chrome-error://chromewebdata/") || text9.Contains("Ref A:") || text9.Contains("Service Unavailable") || text9.Contains("ERR_HTTP2_PROTOCOL_ERROR") || text9.Contains("HTTP ERROR 503") || text9.Contains("ERR_TOO_MANY_RETRIES"))
					{
						num2++;
						if (num2 >= 5)
						{
							num2 = 0;
							method_12(string_13);
						}
					}
					else if (D7A424AE(".refreshPageButton"))
					{
						method_14("refreshPage();");
					}
					else
					{
						if (num2 >= num3)
						{
							break;
						}
						num2++;
					}
				}
			}
			goto IL_074a;
			IL_09e1:
			gClass.method_4("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
			break;
			IL_04fa:
			text2 = text4;
			EB2B3FB0(text5);
			method_22(text5, text4);
			F8091028(1.0);
			method_18("#idSubmit_SAOTCC_Continue");
			goto IL_074a;
			IL_09f3:
			gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
			break;
			IL_0999:
			gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
			break;
			IL_02a6:
			text3 = method_14("return document.querySelector('#id_SAOTCS_Error_ProofConfirmation,#proof-confirmationError').innerText");
			if (!(text3 != ""))
			{
				text2 = D5ABA580(string_11, string_12, 0, text, "");
				if (!(text2 == "fail"))
				{
					EB2B3FB0(text5);
					method_22(text5, string_11.Split('*')[0]);
					F8091028(1.0);
					method_18(method_15(0.0, new List<string> { "#idSubmit_SAOTCS_SendCode,[name=\"proof-confirmation\"] button[type=\"submit\"]", "button[type=\"submit\"]" }));
					goto IL_074a;
				}
				gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
				break;
			}
			gClass.method_4("error", "Xác minh mail khôi phục cũ");
			break;
			IL_0987:
			gClass.method_4("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
			break;
			IL_021c:
			if (!(string_11 == ""))
			{
				if (method_30("[role=\"listitem\"]") > 1)
				{
					text5 = "//*[@role='listitem'][.//*[contains(text(),'" + string_11.Split('@')[1] + "')]]";
					if (!D7A424AE(text5))
					{
						gClass.method_4("error", "Xác minh mail khôi phục cũ");
						break;
					}
					method_18(text5);
				}
				else
				{
					method_18(text5);
				}
				goto IL_074a;
			}
			gClass.method_4("error", "Xác minh mail khôi phục cũ");
			if (method_6(text5).Contains("+"))
			{
				gClass.method_4("error", "Xác minh phone cũ");
			}
			break;
			IL_074a:
			if (!CD930D04() && !E184CD03())
			{
				if (Environment.TickCount - tickCount < num * 1000)
				{
					F8091028(1.0);
					continue;
				}
				gClass.method_4("error", "timeout");
				break;
			}
			gClass.method_4("error", "chrome_closed");
			break;
			IL_06d6:
			text2 = text4;
			if (method_27(text5))
			{
				EB2B3FB0(text5);
				method_22(text5, text4);
				F8091028(1.0);
				method_18("#iNext,[name=\"otc-confirmation\"] button[type=\"submit\"],[name=\"OneTimeCodeViewForm\"] button[type=\"submit\"],#idSubmit_SAOTCC_Continue");
			}
			else
			{
				text5 = method_15(0.0, new List<string> { "[data-testid=\"codeEntryField\"] input" });
				EB2B3FB0(text5);
				method_22(text5, text4);
			}
			goto IL_074a;
		}
		if (!gClass.method_3("success") && gClass.BDB80B23("error") == "")
		{
			gClass.method_4("error", "Xóa mail khôi phục thất bại");
		}
		gClass.method_4("mailRecover", string_11);
		gClass.method_4("passMailRecover", string_12);
		return gClass.ED11179C();
	}

	public string E8032DA4(string CD070887, string F62ADAA0, string D812CF8A, string string_10)
	{
		int num = C5034B95.smethod_0("configHotmail").method_2("nudTimeoutGetOtpGetnada", 60);
		string text = C5034B95.smethod_0("configHotmail").method_1("lstProxyGetnada").smethod_8();
		if (string.IsNullOrEmpty(text))
		{
			text = DF115529;
		}
		int num2 = num + 60;
		int num3 = num;
		GClass4 gClass = new GClass4();
		gClass.method_4("success", false);
		gClass.method_4("error", "");
		gClass.method_4("passmail", F62ADAA0);
		gClass.method_4("mailRecover", D812CF8A);
		gClass.method_4("passMailRecover", string_10);
		string string_11 = "https://account.live.com/password/change?refd=account.microsoft.com&fref=home.banner.changepwd";
		method_12(string_11);
		F8091028(1.0);
		int tickCount = Environment.TickCount;
		int num4 = 0;
		int num5 = 10;
		int num6 = 0;
		int num7 = num3 / 10;
		bool flag = false;
		string text2 = "";
		string text3 = "";
		while (true)
		{
			string text4 = method_15(0.0, new List<string>
			{
				"[name=\"EmailAddress\"]", "#iOttText,#otc-confirmation-input,[name=\"otc\"]", "#idDiv_SAOTCS_Proofs,[aria-labelledby^=\"errorText \"][data-testid=\"tileList\"]", "#idTxtBx_SAOTCS_ProofConfirmation,#proof-confirmation", "#idTxtBx_SAOTCC_OTC", "#iCancel", "#iCurPassword", "#O365_MainLink_Me", "[name=\"passwd\"]", "[data-testid=\"tileList\"] [role=\"listitem\"]",
				"[data-testid=\"proof-confirmation-email-input\"] input"
			});
			if (text4 != "")
			{
				num4 = 0;
			}
			string text5 = text4;
			string text6 = text5;
			uint num8 = AFAE75A0.smethod_0(text6);
			string text7;
			if (num8 <= 3508380156u)
			{
				if (num8 <= 1020151071)
				{
					if (num8 != 654325030)
					{
						if (num8 == 1020151071 && text6 == "#iCancel")
						{
							method_18(text4);
							goto IL_086e;
						}
					}
					else if (text6 == "[data-testid=\"tileList\"] [role=\"listitem\"]")
					{
						goto IL_0394;
					}
				}
				else if (num8 != 1317621506)
				{
					if (num8 != 3188555620u)
					{
						if (num8 == 3508380156u && text6 == "#iCurPassword")
						{
							text7 = method_14("return document.querySelector('#pPwdErrorArea').innerText");
							if (!(text7 != "") || !method_27("#pPwdErrorArea"))
							{
								text7 = method_14("return document.querySelector('#pNewPwdErrorArea').innerText");
								if (!(text7 != "") || !method_27("#pNewPwdErrorArea"))
								{
									if (method_5(text4) == "")
									{
										method_22(text4, F62ADAA0);
										F8091028(1.0);
										string text8 = method_93();
										method_22("#iPassword", text8);
										F8091028(1.0);
										method_22("#iRetypePassword", text8);
										F8091028(1.0);
										gClass.method_4("passmail", text8);
									}
									if (method_18("#UpdatePasswordAction"))
									{
										flag = true;
									}
									goto IL_086e;
								}
								flag = false;
								gClass.method_4("error", "Lỗi khi nhập pass mới");
								break;
							}
							flag = false;
							gClass.method_4("error", "Lỗi khi nhập pass mới");
							break;
						}
					}
					else if (text6 == "#idTxtBx_SAOTCS_ProofConfirmation,#proof-confirmation")
					{
						goto IL_02a6;
					}
				}
				else if (text6 == "[data-testid=\"proof-confirmation-email-input\"] input")
				{
					goto IL_02a6;
				}
			}
			else
			{
				if (num8 > 3858357123u)
				{
					if (num8 != 3966638439u)
					{
						if (num8 != 4109521859u)
						{
							if (num8 != 4138054670u || !(text6 == "#idTxtBx_SAOTCC_OTC"))
							{
								goto IL_0667;
							}
							if (!(D812CF8A == ""))
							{
								num6++;
								text3 = D5ABA580(D812CF8A, string_10, 10, text, text2);
								switch (text3)
								{
								case "":
									break;
								default:
									goto IL_056f;
								case "too_many_requests":
									goto IL_0a39;
								case "fail":
									goto IL_0a4f;
								}
								if (num6 >= num7)
								{
									gClass.method_4("error", "Không lấy được otp");
									break;
								}
							}
						}
						else
						{
							if (!(text6 == "[name=\"EmailAddress\"]"))
							{
								goto IL_0667;
							}
							text7 = method_14("return document.querySelector('#EmailError').innerText");
							if (text7 != "")
							{
								D812CF8A = "";
								gClass.method_4("error", "Lỗi khi nhập mail khôi phục");
								break;
							}
							if (method_5(text4) == "")
							{
								(string mailKp, string passMailKp) tuple = CF1EBD05(CD070887);
								D812CF8A = tuple.mailKp;
								string_10 = tuple.passMailKp;
								text2 = D5ABA580(D812CF8A, string_10, 0, text, "");
								if (text2 == "fail")
								{
									gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
									break;
								}
								EB2B3FB0(text4);
								method_22(text4, D812CF8A);
								F8091028(1.0);
							}
							method_18("#iNext");
						}
					}
					else
					{
						if (!(text6 == "#iOttText,#otc-confirmation-input,[name=\"otc\"]"))
						{
							goto IL_0667;
						}
						num6++;
						text3 = D5ABA580(D812CF8A, string_10, 10, text, text2);
						switch (text3)
						{
						case "":
							break;
						default:
							goto IL_07fa;
						case "too_many_requests":
							goto IL_0acb;
						case "fail":
							goto IL_0ade;
						}
						if (num6 >= num7)
						{
							gClass.method_4("error", "Không lấy được otp");
							break;
						}
					}
					goto IL_086e;
				}
				if (num8 != 3797872910u)
				{
					if (num8 != 3815666825u)
					{
						if (num8 == 3858357123u && text6 == "#idDiv_SAOTCS_Proofs,[aria-labelledby^=\"errorText \"][data-testid=\"tileList\"]")
						{
							goto IL_0394;
						}
					}
					else if (text6 == "[name=\"passwd\"]")
					{
						if (flag)
						{
							break;
						}
						text7 = method_14("return document.querySelector('#passwordError').innerText");
						if (!(text7 != ""))
						{
							if (!(method_5(text4) != ""))
							{
								method_22(text4, F62ADAA0);
								F8091028(1.0);
								method_18(method_15(0.0, new List<string> { "#idSIButton9", "[data-testid=\"passwordEntryForm\"] button[type=\"submit\"]" }));
							}
							goto IL_086e;
						}
						gClass.method_4("error", "Sai passmail");
						break;
					}
				}
				else if (text6 == "#O365_MainLink_Me")
				{
					if (flag)
					{
						break;
					}
					method_12(string_11);
					goto IL_086e;
				}
			}
			goto IL_0667;
			IL_0a4f:
			gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
			break;
			IL_0a39:
			gClass.method_4("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
			break;
			IL_07fa:
			text2 = text3;
			if (method_27(text4))
			{
				EB2B3FB0(text4);
				method_22(text4, text3);
				F8091028(1.0);
				method_18("#iNext,[name=\"otc-confirmation\"] button[type=\"submit\"],[name=\"OneTimeCodeViewForm\"] button[type=\"submit\"],#idSubmit_SAOTCC_Continue");
			}
			else
			{
				text4 = method_15(0.0, new List<string> { "[data-testid=\"codeEntryField\"] input" });
				EB2B3FB0(text4);
				method_22(text4, text3);
			}
			goto IL_086e;
			IL_02a6:
			text7 = method_14("return document.querySelector('#id_SAOTCS_Error_ProofConfirmation,#proof-confirmationError').innerText");
			if (!(text7 != ""))
			{
				text2 = D5ABA580(D812CF8A, string_10, 0, text, "");
				if (!(text2 == "fail"))
				{
					EB2B3FB0(text4);
					method_22(text4, D812CF8A.Split('*')[0]);
					F8091028(1.0);
					method_18(method_15(0.0, new List<string> { "#idSubmit_SAOTCS_SendCode,[name=\"proof-confirmation\"] button[type=\"submit\"]", "button[type=\"submit\"]" }));
					goto IL_086e;
				}
				gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
				break;
			}
			gClass.method_4("error", "Xác minh mail khôi phục cũ");
			break;
			IL_0667:
			if (D7A424AE("#iNext") && method_27("#iNext"))
			{
				method_17("#iNext");
			}
			else
			{
				string text9 = GetURL();
				if (text9.StartsWith("https://privacynotice.account.microsoft.com/notice"))
				{
					method_18("button");
				}
				else
				{
					string text10 = AFACE5B4();
					if (text9.StartsWith("https://account.microsoft.com/auth/complete-client-signin-oauth-silent?state=") || text9.StartsWith("https://account.live.com/error.aspx?errcode=") || text9.Contains("chrome-error://chromewebdata/") || text10.Contains("Ref A:") || text10.Contains("Service Unavailable") || text10.Contains("ERR_HTTP2_PROTOCOL_ERROR") || text10.Contains("HTTP ERROR 503") || text10.Contains("ERR_TOO_MANY_RETRIES"))
					{
						num4++;
						if (num4 >= 5)
						{
							num4 = 0;
							method_12(string_11);
						}
					}
					else if (D7A424AE(".refreshPageButton"))
					{
						method_14("refreshPage();");
					}
					else
					{
						if (num4 >= num5)
						{
							break;
						}
						num4++;
					}
				}
			}
			goto IL_086e;
			IL_0ade:
			gClass.method_4("error", "Không kê\u0301t nô\u0301i đươ\u0323c mail kp");
			break;
			IL_086e:
			if (!CD930D04() && !E184CD03())
			{
				if (Environment.TickCount - tickCount < num2 * 1000)
				{
					F8091028(1.0);
					continue;
				}
				gClass.method_4("error", "timeout");
				break;
			}
			gClass.method_4("error", "chrome_closed");
			break;
			IL_0acb:
			gClass.method_4("error", "Getnada block ip, vui lo\u0300ng đô\u0309i ip kha\u0301c");
			break;
			IL_0394:
			if (!(D812CF8A == ""))
			{
				if (method_30("[role=\"listitem\"]") > 1)
				{
					text4 = "//*[@role='listitem'][.//*[contains(text(),'" + D812CF8A.Split('@')[1] + "')]]";
					if (!D7A424AE(text4))
					{
						gClass.method_4("error", "Xác minh mail khôi phục cũ");
						break;
					}
					method_18(text4);
				}
				else
				{
					method_18(text4);
				}
				goto IL_086e;
			}
			gClass.method_4("error", "Xác minh mail khôi phục cũ");
			if (method_6(text4).Contains("+"))
			{
				gClass.method_4("error", "Xác minh phone cũ");
			}
			break;
			IL_056f:
			text2 = text3;
			EB2B3FB0(text4);
			method_22(text4, text3);
			F8091028(1.0);
			method_18("#idSubmit_SAOTCC_Continue");
			goto IL_086e;
		}
		if (flag)
		{
			gClass.method_4("success", true);
		}
		if (!gClass.method_3("success") && gClass.BDB80B23("error") == "")
		{
			gClass.method_4("error", "Đổi pass thất bại");
		}
		gClass.method_4("mailRecover", D812CF8A);
		gClass.method_4("passMailRecover", string_10);
		return gClass.ED11179C();
	}

	public string method_95()
	{
		return method_66("UnlockProfile");
	}

	public string method_96()
	{
		return method_66("LockProfile");
	}

	public bool method_97(bool bool_9)
	{
		string string_ = $"[{{\"name\":\"isEnable\", \"value\":\"{bool_9}\", \"type\":\"bool\"}}]";
		string json = method_66("ProfessionalMode", string_);
		JObject jObject = JObject.Parse(json);
		return Convert.ToBoolean(jObject["success"]);
	}

	public void DC0DE395(string string_10, string string_11, string B48A8CBD)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "1", "January" },
			{ "2", "February" },
			{ "3", "March" },
			{ "4", "April" },
			{ "5", "May" },
			{ "6", "June" },
			{ "7", "July" },
			{ "8", "August" },
			{ "9", "September" },
			{ "10", "October" },
			{ "11", "November" },
			{ "12", "December" }
		};
		string_10 = string_10.Trim();
		string_11 = dictionary[string_11.Trim()];
		B48A8CBD = B48A8CBD.Trim();
		method_12("https://accountscenter.facebook.com/personal_info/birthday/?entrypoint=edit_basic_info&locale=en_US");
		F8091028(2.0);
		int tickCount = Environment.TickCount;
		int num = 60;
		while (!CD930D04() && !E184CD03() && Environment.TickCount - tickCount < num * 1000)
		{
			string text = method_15(0.0, new List<string> { "//*[@role=\"dialog\"]//*[text()=\"Your birthday was updated\"]", "//*[@role=\"dialog\"][.//*[text()=\"Birthday\"]]//*[@role=\"button\"][.//*[text()=\"Edit\"]]" });
			string text2 = text;
			string text3 = text2;
			if (!(text3 == "//*[@role=\"dialog\"]//*[text()=\"Your birthday was updated\"]"))
			{
				if (text3 == "//*[@role=\"dialog\"][.//*[text()=\"Birthday\"]]//*[@role=\"button\"][.//*[text()=\"Edit\"]]")
				{
					if (D7A424AE("//*[@role=\"combobox\"][.//*[text()=\"Month\"]]"))
					{
						if (D7A424AE("//*[@role=\"dialog\"]//*[@role=\"button\"][.//*[text()=\"Confirm\"]]"))
						{
							method_18("//*[@role=\"dialog\"]//*[@role=\"button\"][.//*[text()=\"Confirm\"]]");
							F8091028(2.0);
							method_33("//*[@role=\"dialog\"]//*[@role=\"button\"][.//*[text()=\"Confirm\"]]", 60);
							break;
						}
						method_18("//*[@role=\"combobox\"][.//*[text()=\"Month\"]]");
						F8091028(2.0);
						method_19("//*[@aria-label=\"Select Month\" and @role=\"listbox\"]//*[@role=\"option\"][.//*[text()=\"" + string_11 + "\"]]");
						F8091028(1.0);
						method_18("//*[@role=\"combobox\"][.//*[text()=\"Day\"]]");
						F8091028(2.0);
						method_19("//*[@aria-label=\"Select Day\" and @role=\"listbox\"]//*[@role=\"option\"][.//*[text()=\"" + string_10 + "\"]]");
						F8091028(1.0);
						method_18("//*[@role=\"combobox\"][.//*[text()=\"Year\"]]");
						F8091028(2.0);
						method_19("//*[@aria-label=\"Select Year\" and @role=\"listbox\"]//*[@role=\"option\"][.//*[text()=\"" + B48A8CBD + "\"]]");
						F8091028(1.0);
						method_19("//*[@role=\"button\"][.//*[text()=\"Save\"]]");
						F8091028(2.0);
					}
					else
					{
						if (D7A424AE("//*[@role=\"dialog\"]//*[contains(text(),\"limit to how many times you can change your birthday\")]"))
						{
							break;
						}
						method_18(text);
					}
				}
			}
			else
			{
				method_18("//*[@role=\"dialog\"][.//*[text()=\"Your birthday was updated\"]]//*[@aria-label=\"Close\"]");
			}
			F8091028(2.0);
		}
	}

	public GClass4 method_98(string string_10)
	{
		GClass4 gClass = new GClass4();
		gClass.method_4("success", false);
		gClass.method_4("error", "");
		method_12("https://accountscenter.facebook.com/profiles/" + FB94939A() + "/username/?entrypoint=fb_account_center&locale=en_US");
		F8091028(2.0);
		int tickCount = Environment.TickCount;
		int num = 60;
		while (true)
		{
			if (!CD930D04() && !E184CD03())
			{
				if (Environment.TickCount - tickCount < num * 1000)
				{
					string text = method_15(0.0, new List<string> { "//input[./following-sibling::*[text()=\"Username\"]]" });
					string text2 = text;
					string text3 = text2;
					if (text3 == "//input[./following-sibling::*[text()=\"Username\"]]")
					{
						if (D7A424AE("//*[contains(text(),\"currently unable to choose a username\")]"))
						{
							gClass.method_4("error", "Không thể đổi nickname");
							return gClass;
						}
						if (method_5(text) == string_10)
						{
							if (D7A424AE("//*[contains(text(),\"is not available\") or contains(text(),\"be at least 5 characters\")]"))
							{
								gClass.method_4("error", "Nickname không hợp lệ");
								return gClass;
							}
							if (D7A424AE("//*[@role=\"button\" and @aria-disabled=\"true\"]//*[text()=\"Done\"]"))
							{
								goto IL_015d;
							}
							method_62();
							method_19("//*[@role=\"button\"]//*[text()=\"Done\"]");
							F8091028(2.0);
							if (method_64(() => method_63(0) || D7A424AE("//*[text()=\"Leave page?\"]"), 60))
							{
								break;
							}
						}
						EEB5149C(text);
						method_22(text, string_10);
					}
					goto IL_015d;
				}
				gClass.method_4("error", "timeout");
			}
			else
			{
				gClass.method_4("error", "chrome_closed");
			}
			return gClass;
			IL_015d:
			F8091028(2.0);
		}
		gClass.method_4("success", true);
		return gClass;
	}

	public string DA8E1336()
	{
		return method_66("XoaThietBiTinCay");
	}

	public string F91F5893()
	{
		try
		{
			string text = method_41();
			string text2 = "";
			string text3 = FB94939A();
			string string_ = "https://www.facebook.com/api/graphql/";
			string string_2 = "av=" + text3 + "&__user=" + text3 + "&__a=1&__dyn=&__csr=&__req=&__hs=&dpr=&__ccg=&__rev=&__s=&__hsi=&__comet_req=15&fb_dtsg=" + text + "&jazoest=22037&lsd=" + text2 + "&__spin_r=&__spin_b=&__spin_t=&fb_api_caller_class=RelayModern&variables=%7B%22input%22%3A%7B%22client_mutation_id%22%3A%222%22%2C%22actor_id%22%3A%22" + text3 + "%22%2C%22entry_point%22%3A%22SETTINGS%22%2C%22node_id%22%3A%22PUBLIC_POSTS_FOLLOWERS%22%2C%22update_value%22%3A0%2C%22update_value_string%22%3A%220%22%7D%7D&server_timestamps=true&doc_id=9096161553759589";
			string json = method_48(string_, string_2);
			return JObject.Parse(json)["data"]!["xfb_update_usf_general_selector"]!["setting_value_text"]!.ToString();
		}
		catch (Exception)
		{
		}
		return "";
	}

	public string method_99(string string_10, string string_11)
	{
		string string_12 = "[{\"name\":\"password\", \"value\":\"" + string_10 + "\", \"type\":\"text\"},{\"name\":\"email\", \"value\":\"" + string_11 + "\", \"type\":\"text\"}]";
		return method_66("RemoveEmailMfb", string_12);
	}

	public string method_100(string string_10, int C984E38F)
	{
		string string_11 = $"[{{\"name\":\"password\", \"value\":\"{string_10}\", \"type\":\"text\"}},{{\"name\":\"typeWeb\", \"value\":\"{C984E38F}\", \"type\":\"number\"}}]";
		return method_66("RemovePhone", string_11);
	}

	public bool D6BBEDA3()
	{
		if (EE37E6A7)
		{
			return true;
		}
		if (GetURL().Contains("1501092823525282"))
		{
			return false;
		}
		bool result;
		if (result = method_66("CheckFbBlock") == "true")
		{
			EE37E6A7 = true;
		}
		return result;
	}

	internal string method_101(string string_10)
	{
		if (!Commom.smethod_45(string_10))
		{
			string_10 = Commom.smethod_87(string_10);
		}
		if (Commom.smethod_45(string_10))
		{
			string string_11 = "[{\"name\":\"id\", \"value\":\"" + string_10 + "\", \"type\":\"text\"}]";
			return method_66("CrawlPostWWW", string_11);
		}
		string string_12 = "[{\"name\":\"id\", \"value\":\"" + string_10 + "\", \"type\":\"text\"},{\"name\":\"fa2\", \"value\":\"" + A1BF36A2 + "\", \"type\":\"text\"}]";
		return method_66("CrawlPost", string_12);
	}

	internal bool method_102(int int_4, GClass4 A400502B, int int_5 = -1)
	{
		string text = A400502B.BDB80B23("reaction");
		bool flag = A400502B.method_3("postAds");
		string string_ = "[{\"name\":\"reaction\", \"value\":\"" + text + "\", \"type\":\"text\"}" + $",{{\"name\":\"indexPost\", \"value\":\"{int_5}\", \"type\":\"number\"}}" + $",{{\"name\":\"postAds\", \"value\":\"{flag}\", \"type\":\"bool\"}}]";
		string e93E6CA = "";
		switch (int_4)
		{
		case 1:
			e93E6CA = "ReactionWWW";
			break;
		case 2:
			e93E6CA = "ReactionMfb";
			break;
		case 3:
			e93E6CA = "ReactionMbasic";
			break;
		}
		string json = method_66(e93E6CA, string_);
		JObject jObject = ParseHubReply(e93E6CA, json);
		if (jObject == null)
		{
			return false;
		}
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			EE37E6A7 = jObject["error"]?.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool A42C8002(string string_10)
	{
		string selNoPage = "[aria-label=\"Go to News Feed\" i], [aria-label=\"Đi tới Bảng feed\" i], [aria-label=\"Đi đến Bảng feed\" i]";
		string selYes = "[aria-label=\"Yes\" i], [aria-label=\"Có\" i]";
		string xAudience = "//*[@role=\"dialog\" and (@aria-label=\"Select audience\" or @aria-label=\"Chọn đối tượng\")]";
		string xAudiencePublic = "(" + xAudience + "//*[@role=\"radio\" and .//*[normalize-space(text())=\"Public\" or normalize-space(text())=\"Công khai\"]])[1]";
		string xAudienceDone = "(" + xAudience + "//*[@aria-label=\"Done\" or @aria-label=\"Xong\"])[1]";
		string xPrivacy = "(//*[@role=\"dialog\" and (contains(@aria-label,\"Recommend\") or contains(@aria-label,\"recommend\") or contains(@aria-label,\"Đề xuất\") or contains(@aria-label,\"đề xuất\"))]//*[contains(@aria-label,\"Edit privacy\") or contains(@aria-label,\"Chỉnh sửa quyền riêng tư\")])[1]";
		string xTextbox = "(//*[@role=\"dialog\"]//*[@role=\"textbox\"])[1]";
		string xPost = "(//*[@role=\"dialog\"]//*[@role=\"button\" and (@aria-label=\"Post\" or @aria-label=\"Đăng\")])[1]";
		if (D7A424AE(selNoPage))
		{
			Commom.Log("[DanhGiaPage] Trang không có mục Đánh giá/Đề xuất (Go to News Feed): " + GetURL());
			return false;
		}
		if (method_15(15.0, new List<string> { selYes, xTextbox, xAudience }) == "")
		{
			Commom.Log("[DanhGiaPage] Không thấy nút Có/Yes (Đề xuất) hay hộp viết đánh giá trên " + GetURL());
			return false;
		}
		int privacyTries = 0;
		int tickCount = Environment.TickCount;
		while (!E184CD03() && !CD930D04() && Environment.TickCount - tickCount <= 60000)
		{
			if (D7A424AE(xAudience))
			{
				if (!method_19(xAudiencePublic))
				{
					Commom.Log("[DanhGiaPage] Không chọn được Công khai/Public trong hộp Chọn đối tượng");
				}
				F8091028(2.0);
				method_19(xAudienceDone);
				F8091028(2.0);
				continue;
			}
			if (D7A424AE(xTextbox))
			{
				string privacy = D7A424AE(xPrivacy) ? method_6(xPrivacy) : "";
				if (privacy != "" && !privacy.Contains("Public") && !privacy.Contains("Công khai") && privacyTries < 2)
				{
					privacyTries++;
					method_19(xPrivacy);
					F8091028(2.0);
					continue;
				}
				if (!method_22(xTextbox, string_10) || method_6(xTextbox).Trim() == "")
				{
					Commom.Log("[DanhGiaPage] Không nhập được nội dung đánh giá vào hộp văn bản");
					return false;
				}
				F8091028(1.0);
				if (!D7A424AE(xPost) || !method_19(xPost))
				{
					Commom.Log("[DanhGiaPage] Không tìm thấy/không bấm được nút Đăng/Post");
					return false;
				}
				if (method_33(xPost, 30) && !D7A424AE(xTextbox))
				{
					Commom.Log("[DanhGiaPage] Đã đăng đánh giá (hộp thoại đã đóng sau khi bấm Đăng)");
					return true;
				}
				Commom.Log("[DanhGiaPage] Đã bấm Đăng nhưng hộp thoại không đóng sau 30s");
				return false;
			}
			if (D7A424AE(selYes))
			{
				method_19(selYes);
			}
			F8091028(2.0);
		}
		Commom.Log("[DanhGiaPage] Hết thời gian 60s mà chưa hoàn tất luồng đánh giá");
		return false;
	}

	internal string method_103(bool F322969C, List<string> DC12169C)
	{
		string string_ = $"[{{\"name\":\"isAnswer\", \"value\":\"{F322969C}\", \"type\":\"bool\"}}" + ",{\"name\":\"answer\", \"value\":\"" + string.Join("\\\\n", DC12169C).Replace("\"", "\\\"") + "\", \"type\":\"text\"}]";
		int num = method_61();
		string json = "";
		switch (num)
		{
		case 1:
			json = method_66("JoinGroupWWW", string_);
			break;
		case 3:
			json = method_66("JoinGroupMbasic", string_);
			break;
		}
		JObject jObject = JObject.Parse(json);
		if (!Convert.ToBoolean(jObject["success"]))
		{
			EE37E6A7 = jObject["error"]!.ToString() == "fb_blocked";
			return jObject["error"]!.ToString();
		}
		return "success";
	}

	internal string method_104(int int_4, int int_5, int F227E63F, int int_6, bool ED09002D, List<string> list_0)
	{
		string string_ = $"[{{\"name\":\"nudSoLuongFrom\", \"value\":\"{int_4}\", \"type\":\"number\"}}" + $",{{\"name\":\"nudSoLuongTo\", \"value\":\"{int_5}\", \"type\":\"number\"}}" + $",{{\"name\":\"nudDelayFrom\", \"value\":\"{F227E63F}\", \"type\":\"number\"}}" + $",{{\"name\":\"nudDelayTo\", \"value\":\"{int_6}\", \"type\":\"number\"}}" + $",{{\"name\":\"ckbTuDongTraLoiCauHoi\", \"value\":\"{ED09002D}\", \"type\":\"bool\"}}" + ",{\"name\":\"lstCauTraLoi\", \"value\":\"" + string.Join("\\\\n", list_0).Replace("\"", "\\\"") + "\", \"type\":\"text\"}]";
		string json = method_66("JoinGroupDeXuatWWW", string_);
		JObject jObject = JObject.Parse(json);
		if (!Convert.ToBoolean(jObject["success"]))
		{
			EE37E6A7 = jObject["error"]!.ToString() == "fb_blocked";
			return jObject["error"]!.ToString();
		}
		return "success";
	}

	internal bool D727CD89(string F210731D)
	{
		string string_ = "[{\"name\":\"name\", \"value\":\"" + F210731D + "\", \"type\":\"text\"}]";
		string json = method_66("Rename", string_);
		JObject jObject = JObject.Parse(json);
		return Convert.ToBoolean(jObject["success"]);
	}

	internal bool method_105(string BE27DCA7, string C510ABB7)
	{
		bool result = false;
		C510ABB7 = Commom.smethod_31(C510ABB7);
		while (true)
		{
			if (F5812DA8 == "")
			{
				F5812DA8 = DC8F5A1A();
				if (F5812DA8 == "")
				{
					break;
				}
			}
			string string_ = "https://graph.beta.facebook.com/" + BE27DCA7 + "/comments?access_token=" + F5812DA8 + "&method=post&message=" + Commom.smethod_54(C510ABB7);
			method_12(string_);
			string text = AFACE5B4();
			if (!text.Contains("\"id\""))
			{
				if (new Class61("", "", "", "", 0, "").method_5(text))
				{
					F5812DA8 = "";
					continue;
				}
				if (new Class61("", "", "", "", 0, "").method_7(text))
				{
					EE37E6A7 = true;
				}
				break;
			}
			result = true;
			break;
		}
		return result;
	}

	internal bool C11B5C31(string DAAA0B14, string string_10)
	{
		bool result = false;
		string_10 = Commom.smethod_31(string_10);
		while (true)
		{
			if (F5812DA8 == "")
			{
				F5812DA8 = DC8F5A1A();
				if (F5812DA8 == "")
				{
					break;
				}
			}
			string string_11 = "https://graph.facebook.com/me/feed?link=" + Commom.smethod_54(DAAA0B14.StartsWith("https:") ? DAAA0B14 : ("https://facebook.com/" + DAAA0B14)) + "&access_token=" + F5812DA8 + "&method=post&privacy={'value':'EVERYONE'}&message=" + Commom.smethod_54(string_10);
			method_12(string_11);
			string text = AFACE5B4();
			if (!text.Contains("\"id\""))
			{
				if (new Class61("", "", "", "", 0, "").method_5(text))
				{
					F5812DA8 = "";
					continue;
				}
				if (new Class61("", "", "", "", 0, "").method_7(text))
				{
					EE37E6A7 = true;
				}
				break;
			}
			result = true;
			break;
		}
		return result;
	}

	internal bool DD052422(int int_4, GClass4 gclass4_0, int A0A52B9B = -1)
	{
		string text = gclass4_0.BDB80B23("content");
		string text2 = gclass4_0.BDB80B23("image");
		bool flag = gclass4_0.method_3("ckbDeleteComment");
		int num = gclass4_0.method_2("nudDelayDeleteFrom");
		int num2 = gclass4_0.method_2("nudDelayDeleteTo");
		bool flag2 = gclass4_0.method_3("ckbEditComment");
		int num3 = gclass4_0.method_2("nudDelayEditFrom");
		int num4 = gclass4_0.method_2("nudDelayEditTo");
		string text3 = gclass4_0.BDB80B23("contentEdit");
		bool flag3 = gclass4_0.method_3("postAds");
		if (text == "" && text2 == "")
		{
			return false;
		}
		string string_ = new JObject
		{
			["content"] = text,
			["image"] = text2,
			["ckbDeleteComment"] = flag.ToString(),
			["nudDelayDeleteFrom"] = num.ToString(),
			["nudDelayDeleteTo"] = num2.ToString(),
			["ckbEditComment"] = flag2.ToString(),
			["nudDelayEditFrom"] = num3.ToString(),
			["nudDelayEditTo"] = num4.ToString(),
			["contentEdit"] = text3,
			["indexPost"] = A0A52B9B.ToString(),
			["postAds"] = flag3.ToString()
		}.ToString(Newtonsoft.Json.Formatting.None);
		string e93E6CA = "";
		switch (int_4)
		{
		case 1:
			e93E6CA = "CommentWWW";
			break;
		case 2:
			e93E6CA = "CommentMfb";
			break;
		case 3:
			e93E6CA = "CommentMbasic";
			break;
		}
		string json = method_66(e93E6CA, string_);
		JObject jobject_0 = ParseHubReply(e93E6CA, json);
		if (jobject_0 == null)
		{
			return false;
		}
		bool result = Convert.ToBoolean(jobject_0["success"]);
		string commentId = jobject_0["commentId"]?.ToString();
		if (result)
		{
			if (!string.IsNullOrEmpty(commentId))
			{
				Commom.Log(e93E6CA + " succeeded, commentId=" + commentId + (flag ? " (comment will be deleted)" : ""));
				if (!flag)
				{
					string string_0 = Commom.smethod_95() + "\\output\\comment_" + DateTime.Now.ToString("dd_MM_yyyy") + ".txt";
					Commom.smethod_98(string_0, delegate
					{
						File.AppendAllText(string_0, B4208531 + "|https://fb.com/" + commentId + Environment.NewLine);
					});
				}
			}
			else
			{
				Commom.Log(e93E6CA + " succeeded but no commentId was returned");
			}
		}
		else
		{
			string err = jobject_0["error"]?.ToString();
			Commom.Log(e93E6CA + " failed: " + err);
			EE37E6A7 = err == "fb_blocked";
		}
		return result;
	}

	private static JObject ParseHubReply(string actionName, string json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			Commom.Log(actionName + ": empty reply from method_66");
			return null;
		}
		try
		{
			if (JToken.Parse(json) is JObject reply)
			{
				return reply;
			}
			Commom.Log(actionName + ": reply is not a JSON object: " + json);
		}
		catch (Exception ex)
		{
			Commom.Log(actionName + ": non-JSON reply (" + ex.Message + "): " + json);
		}
		return null;
	}

	internal bool AF0F44B1(int D5B7FB25, GClass4 F8AD3DB6, int DDA165B4 = -1)
	{
		bool flag = F8AD3DB6.method_3("postAds");
		string text = F8AD3DB6.BDB80B23("content");
		string string_ = new JObject
		{
			["content"] = text,
			["indexPost"] = DDA165B4.ToString(),
			["postAds"] = flag.ToString()
		}.ToString(Newtonsoft.Json.Formatting.None);
		string e93E6CA = "";
		switch (D5B7FB25)
		{
		case 1:
			e93E6CA = "ShareWallWWW";
			break;
		case 2:
			e93E6CA = "ShareWallMfb";
			break;
		case 3:
			e93E6CA = "ShareWallMbasic";
			break;
		}
		string json = method_66(e93E6CA, string_);
		JObject jObject = ParseHubReply(e93E6CA, json);
		if (jObject == null)
		{
			return false;
		}
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			EE37E6A7 = jObject["error"]?.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool E40A833A(int int_4, GClass4 F03AB9B8, int A22A2F04 = -1)
	{
		int num = F03AB9B8.method_2("soLuongFrom");
		int num2 = F03AB9B8.method_2("soLuongTo");
		int num3 = F03AB9B8.method_2("delayFrom");
		int num4 = F03AB9B8.method_2("delayTo");
		string text = F03AB9B8.BDB80B23("content");
		string string_ = new JObject
		{
			["content"] = text,
			["soLuongFrom"] = num.ToString(),
			["soLuongTo"] = num2.ToString(),
			["delayFrom"] = num3.ToString(),
			["delayTo"] = num4.ToString(),
			["indexPost"] = A22A2F04.ToString()
		}.ToString(Newtonsoft.Json.Formatting.None);
		string e93E6CA = "";
		switch (int_4)
		{
		case 1:
			e93E6CA = "ShareMessWWW";
			break;
		case 2:
			e93E6CA = "ShareMessMfb";
			break;
		case 3:
			e93E6CA = "ShareMessMbasic";
			break;
		}
		string json = method_66(e93E6CA, string_);
		JObject jObject = ParseHubReply(e93E6CA, json);
		if (jObject == null)
		{
			return false;
		}
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			EE37E6A7 = jObject["error"]?.ToString() == "fb_blocked";
		}
		return result;
	}

	private static readonly object _clipboardLock = new object();

	public bool EnterPostContentWWW(string content)
	{
		if (string.IsNullOrEmpty(content))
		{
			return true;
		}

		// Normalize line endings
		string normalized = content.Replace("\u000d", "").Trim();
		bool filledSuccessfully = false;

		// Method 1: Clipboard STA Paste with Native Ctrl+V
		// Facebook Lexical has a native paste handler that interprets clipboard text,
		// automatically splits on \n, generates separate <p> paragraph blocks,
		// and preserves all 4-byte Unicode emojis, symbols, and formatting!
		try
		{
			var textBoxes = ChromeDriver_0.FindElements(By.CssSelector(@"div[role=""dialog""] [role=""textbox""], div[role=""dialog""] div[contenteditable=""true""]"));
			if (textBoxes.Count > 0)
			{
				IWebElement box = textBoxes[0];
				try
				{
					box.Click();
				}
				catch
				{
					ChromeDriver_0.ExecuteScript("arguments[0].focus();", box);
				}
				F8091028(0.2);

				// Clear any existing text
				try
				{
					box.SendKeys(OpenQA.Selenium.Keys.Control + "a");
					F8091028(0.1);
				}
				catch { }

				bool setClipOk = false;
				lock (_clipboardLock)
				{
					for (int r = 0; r < 5; r++)
					{
						try
						{
							if (Thread.CurrentThread.GetApartmentState() == ApartmentState.STA)
							{
								Clipboard.Clear();
								Clipboard.SetDataObject(normalized, true, 5, 100);
								setClipOk = true;
								break;
							}
							else
							{
								Thread staThread = new Thread(() =>
								{
									try
									{
										Clipboard.Clear();
										Clipboard.SetDataObject(normalized, true, 5, 100);
										setClipOk = true;
									}
									catch { }
								});
								staThread.SetApartmentState(ApartmentState.STA);
								staThread.IsBackground = true;
								staThread.Start();
								staThread.Join(1500);
								if (setClipOk) break;
							}
						}
						catch
						{
							Thread.Sleep(100);
						}
					}

					if (setClipOk)
					{
						box.SendKeys(OpenQA.Selenium.Keys.Control + "v");
						F8091028(0.6);
					}
				}

				// Verify whether the text was pasted and whether linebreaks/paragraphs exist
				object checkResult = ChromeDriver_0.ExecuteScript(@"
					var box = document.querySelector('div[role=""dialog""] [role=""textbox""]') ||
							  document.querySelector('div[role=""dialog""] div[contenteditable=""true""]');
					if (!box) return null;
					var t = (box.innerText || box.textContent || '').trim();
					var pCount = box.querySelectorAll('p').length;
					return (t.length > 0) && (pCount > 1 || t.indexOf('\n') !== -1 || !arguments[0].includes('\n'));
				", normalized);

				if (checkResult != null && checkResult is bool b && b)
				{
					filledSuccessfully = true;
				}
			}
		}
		catch (Exception ex)
		{
			Commom.Log("EnterPostContentWWW Method 1 Clipboard exception: " + ex.Message);
		}

		// Method 2: If Method 1 was skipped or didn't produce multiline paragraphs,
		// use line-by-line DOM insertion with insertParagraph
		if (!filledSuccessfully)
		{
			try
			{
				ChromeDriver_0.ExecuteScript(@"
					var text = arguments[0];
					var box = document.querySelector('div[role=""dialog""] [role=""textbox""]') ||
							  document.querySelector('div[role=""dialog""] div[contenteditable=""true""]');
					if (!box) return;
					box.focus();

					// Select all and clear
					try {
						document.execCommand('selectAll', false, null);
						document.execCommand('delete', false, null);
					} catch(e) {}

					// Try synthetic paste event first with DataTransfer
					try {
						var dt = new DataTransfer();
						dt.setData('text/plain', text);
						var pasteEvt = new ClipboardEvent('paste', { clipboardData: dt, bubbles: true, cancelable: true });
						box.dispatchEvent(pasteEvt);
					} catch(e) {}

					var currentText = (box.innerText || box.textContent || '').trim();
					if (currentText.indexOf('\n') === -1 && text.indexOf('\n') !== -1) {
						// Synthetic paste did not produce newlines, perform line-by-line paragraph insertion
						try {
							document.execCommand('selectAll', false, null);
							document.execCommand('delete', false, null);
						} catch(e) {}

						var lines = text.split('\n');
						for (var i = 0; i < lines.length; i++) {
							if (i > 0) {
								var paraOk = false;
								try {
									paraOk = document.execCommand('insertParagraph', false, null);
								} catch(e) {}
								if (!paraOk) {
									try {
										box.dispatchEvent(new InputEvent('beforeinput', {
											inputType: 'insertParagraph',
											bubbles: true,
											cancelable: true
										}));
									} catch(e) {}
								}
							}
							var line = lines[i];
							if (line && line.length > 0) {
								try {
									document.execCommand('insertText', false, line);
								} catch(e) {}
							}
						}
					}
					box.dispatchEvent(new Event('input', { bubbles: true }));
					box.dispatchEvent(new Event('change', { bubbles: true }));
				", normalized);
				F8091028(0.8);
			}
			catch (Exception ex)
			{
				Commom.Log("EnterPostContentWWW Method 2 DOM line-by-line exception: " + ex.Message);
			}
		}

		// Final sanity check & dispatch change events
		try
		{
			ChromeDriver_0.ExecuteScript(@"
				var box = document.querySelector('div[role=""dialog""] [role=""textbox""]') ||
						  document.querySelector('div[role=""dialog""] div[contenteditable=""true""]');
				if (box) {
					box.dispatchEvent(new Event('input', { bubbles: true }));
					box.dispatchEvent(new Event('change', { bubbles: true }));
				}
			");
		}
		catch { }

		return true;
	}

	public string ExecuteDangBaiWWW(int typeObject, string link, string content, bool isUseBackground = false, List<string> images = null)
	{
		LastDangBaiClickedPost = false;
		if (ChromeDriver_0 == null || CD930D04() || E184CD03())
		{
			return "";
		}

		try
		{
			DismissFacebookPopups();

			// 1. Navigate to target
			if (typeObject == 1 && !string.IsNullOrEmpty(link)) // Group post
			{
				string groupUrl = link.Trim();
				if (!groupUrl.StartsWith("http://") && !groupUrl.StartsWith("https://"))
				{
					groupUrl = "https://www.facebook.com/groups/" + groupUrl.Trim('/');
				}
				string cleanGroupId = Regex.Match(groupUrl, @"groups/([^/?#]+)").Groups[1].Value;
				if (string.IsNullOrEmpty(cleanGroupId))
				{
					cleanGroupId = groupUrl.Trim('/').Split('/').Last();
				}
				if (!GetURL().Contains(cleanGroupId))
				{
					method_12(groupUrl, FC3A841F: true);
					F8091028(3.0);
				}
			}
			else // Wall post
			{
				string currentUrl = GetURL();
				if (!currentUrl.Contains("facebook.com"))
				{
					method_12("https://www.facebook.com/", FC3A841F: true);
					F8091028(3.0);
				}
			}

			DismissFacebookPopups();

			// 2. Open Composer Dialog
			bool composerOpened = false;

			// Quick check if already open
			object initialDialogCheck = ChromeDriver_0.ExecuteScript(@"
				return !!(document.querySelector('div[role=""dialog""] [role=""textbox""], div[role=""dialog""] div[contenteditable=""true""]'));
			");
			if (initialDialogCheck != null && Convert.ToBoolean(initialDialogCheck))
			{
				composerOpened = true;
			}

			for (int loop = 0; loop < 4 && !composerOpened; loop++)
			{
				DismissFacebookPopups();

				// Try Selenium native click on composer prompts
				try
				{
					var buttons = ChromeDriver_0.FindElements(By.XPath("//div[@role='button']//span[contains(text(), 'Bạn đang nghĩ gì') or contains(text(), 'Viết gì') or contains(text(), 'Tạo bài viết') or contains(text(), 'Write something') or contains(text(), 'Create a post') or contains(text(), 'Create a public post')]/ancestor::div[@role='button']"));
					if (buttons.Count > 0)
					{
						OpenQA.Selenium.Interactions.Actions act = new OpenQA.Selenium.Interactions.Actions(ChromeDriver_0);
						act.MoveToElement(buttons[0]).Click().Perform();
					}
				}
				catch { }

				// Also dispatch full event sequence in JavaScript
				ChromeDriver_0.ExecuteScript(@"
					function triggerClick(el) {
						if (!el) return;
						el.scrollIntoView({ behavior: 'auto', block: 'center' });
						['mouseover', 'mouseenter', 'pointerdown', 'mousedown', 'pointerup', 'mouseup', 'click'].forEach(function(evt) {
							try {
								var e = new MouseEvent(evt, { bubbles: true, cancelable: true, view: window, buttons: 1 });
								el.dispatchEvent(e);
							} catch(err) {}
						});
					}

					if (document.querySelector('div[role=""dialog""] [role=""textbox""], div[role=""dialog""] div[contenteditable=""true""]')) {
						return 'already_open';
					}

					var allElements = Array.from(document.querySelectorAll('span, div[role=""button""], div[tabindex=""0""]'));
					for (var el of allElements) {
						var t = (el.innerText || el.textContent || '').trim().toLowerCase();
						if (t.includes('bạn đang nghĩ gì') ||
							t.includes(""what's on your mind"") ||
							t.includes('tạo bài viết') ||
							t.includes('viết gì đó') ||
							t.includes('write something') ||
							t.includes('tạo bài viết công khai') ||
							t.includes('create a public post') ||
							t.includes('bạn viết gì đi')) {
							var btn = el.closest('div[role=""button""]') || el;
							triggerClick(btn);
							return 'clicked_text';
						}
					}
					var selectors = [
						'div[data-pagelet*=""Composer""] div[role=""button""]',
						'div[data-pagelet*=""FeedUnit""] div[role=""button""]',
						'div[role=""main""] div[role=""button""][tabindex=""0""]',
						'div[aria-label*=""Tạo bài viết"" i]',
						'div[aria-label*=""Create a post"" i]'
					];
					for (var s of selectors) {
						var elem = document.querySelector(s);
						if (elem) {
							triggerClick(elem);
							return 'clicked_selector';
						}
					}
					return 'not_found';
				");

				F8091028(2.0);
				object hasDialog = ChromeDriver_0.ExecuteScript(@"return !!(document.querySelector('div[role=""dialog""] [role=""textbox""], div[role=""dialog""] div[contenteditable=""true""]'));");
				if (hasDialog != null && Convert.ToBoolean(hasDialog))
				{
					composerOpened = true;
					break;
				}
			}

			if (!composerOpened)
			{
				Commom.Log("ExecuteDangBaiWWW: khong mo duoc o soan bai -> dung (khong bam bua nut khac)");
				return "";
			}

			// 3. Upload Images if any
			if (images != null && images.Count > 0)
			{
				// Ensure photo button inside dialog is triggered if input[type='file'] not rendered yet
				ChromeDriver_0.ExecuteScript(@"
					function triggerClick(el) {
						if (!el) return;
						el.scrollIntoView({ behavior: 'auto', block: 'center' });
						['mouseover', 'mouseenter', 'pointerdown', 'mousedown', 'pointerup', 'mouseup', 'click'].forEach(function(evt) {
							try {
								var e = new MouseEvent(evt, { bubbles: true, cancelable: true, view: window, buttons: 1 });
								el.dispatchEvent(e);
							} catch(err) {}
						});
					}

					var dialog = document.querySelector('div[role=""dialog""]');
					if (dialog && !dialog.querySelector('input[type=""file""]')) {
						var btns = Array.from(dialog.querySelectorAll('div[role=""button""], [aria-label]'));
						for (var b of btns) {
							var aria = (b.getAttribute('aria-label') || '').toLowerCase();
							var text = (b.innerText || b.textContent || '').toLowerCase();
							if (aria.includes('ảnh/video') || aria.includes('photo/video') ||
								aria.includes('ảnh') || aria.includes('photo') ||
								text.includes('ảnh/video') || text.includes('photo/video')) {
								triggerClick(b);
								break;
							}
						}
					}

					// Make all file inputs interactable for Selenium
					document.querySelectorAll('input[type=""file""]').forEach(function(inp) {
						inp.style.display = 'block';
						inp.style.visibility = 'visible';
						inp.style.opacity = '1';
						inp.style.width = '120px';
						inp.style.height = '40px';
						inp.style.position = 'fixed';
						inp.style.top = '10px';
						inp.style.left = '10px';
						inp.style.zIndex = '999999';
						inp.removeAttribute('hidden');
					});
				");
				F8091028(1.5);

				try
				{
					var fileInputs = ChromeDriver_0.FindElements(By.CssSelector(@"input[type=""file""]"));
					if (fileInputs.Count > 0)
					{
						var fileInput = fileInputs[fileInputs.Count - 1];
						var validImages = images.Where(File.Exists).ToList();
						if (validImages.Count > 0)
						{
							try
							{
								fileInput.SendKeys(string.Join("\n", validImages));
							}
							catch
							{
								foreach (var imgPath in validImages)
								{
									try
									{
										fileInput.SendKeys(imgPath);
										F8091028(1.0);
									}
									catch { }
								}
							}
							F8091028(3.0);
						}
					}
				}
				catch (Exception ex)
				{
					Commom.Log("ExecuteDangBaiWWW upload image error: " + ex.Message);
				}
			}

			// 4. Input Post Text
			if (!string.IsNullOrEmpty(content))
			{
				EnterPostContentWWW(content);
			}

			F8091028(1.5);

			// 5. Handling any intermediate modal or 'Tiếp' / 'Next' / Group Rules
			for (int nextAttempt = 0; nextAttempt < 3; nextAttempt++)
			{
				object intermediateResult = ChromeDriver_0.ExecuteScript(@"
					function triggerClick(el) {
						if (!el) return;
						el.scrollIntoView({ behavior: 'auto', block: 'center' });
						['mouseover', 'mouseenter', 'pointerdown', 'mousedown', 'pointerup', 'mouseup', 'click'].forEach(function(evt) {
							try {
								var e = new MouseEvent(evt, { bubbles: true, cancelable: true, view: window, buttons: 1 });
								el.dispatchEvent(e);
							} catch(err) {}
						});
					}
					var dialog = document.querySelector('div[role=""dialog""]');
					if (!dialog) return 'none';
					var buttons = Array.from(dialog.querySelectorAll('div[role=""button""], button'));
					for (var b of buttons) {
						var aria = (b.getAttribute('aria-label') || '').trim().toLowerCase();
						var text = (b.innerText || b.textContent || '').trim().toLowerCase();
						if (aria === 'tiếp' || aria === 'next' || text === 'tiếp' || text === 'next' ||
							text.includes('tôi đồng ý') || text.includes('i agree') || text.includes('đồng ý quy tắc')) {
							triggerClick(b);
							return 'clicked_intermediate';
						}
					}
					return 'none';
				");
				if (intermediateResult != null && intermediateResult.ToString() == "clicked_intermediate")
				{
					F8091028(2.0);
				}
				else
				{
					break;
				}
			}

			// 6. Click Post Button (waiting for images to finish uploading if needed)
			bool clickedPost = false;
			for (int attempt = 0; attempt < 15; attempt++)
			{
				object clickResult = ChromeDriver_0.ExecuteScript(@"
					function triggerClick(el) {
						if (!el) return;
						el.scrollIntoView({ behavior: 'auto', block: 'center' });
						['mouseover', 'mouseenter', 'pointerdown', 'mousedown', 'pointerup', 'mouseup', 'click'].forEach(function(evt) {
							try {
								var e = new MouseEvent(evt, { bubbles: true, cancelable: true, view: window, buttons: 1 });
								el.dispatchEvent(e);
							} catch(err) {}
						});
					}
					var dialog = document.querySelector('div[role=""dialog""]');
					if (!dialog) return 'no_dialog';
					var buttons = Array.from(dialog.querySelectorAll('div[role=""button""], button'));
					for (var b of buttons) {
						var aria = (b.getAttribute('aria-label') || '').trim().toLowerCase();
						var text = (b.innerText || b.textContent || '').trim().toLowerCase();
						if (aria === 'đăng' || aria === 'post' || text === 'đăng' || text === 'post') {
							var disabled = b.getAttribute('aria-disabled') === 'true' || b.disabled || b.hasAttribute('disabled');
							if (!disabled) {
								triggerClick(b);
								return 'clicked_post';
							} else {
								return 'disabled_uploading';
							}
						}
					}
					return 'not_found';
				");

				if (clickResult != null && clickResult.ToString() == "disabled_uploading")
				{
					F8091028(1.5);
					continue;
				}
				if (clickResult != null && clickResult.ToString() == "clicked_post")
				{
					clickedPost = true;
					LastDangBaiClickedPost = true;
					break;
				}

				try
				{
					var postBtns = ChromeDriver_0.FindElements(By.XPath("//div[@role='dialog']//div[@aria-label='Đăng' or @aria-label='Post' or (descendant::span and (text()='Đăng' or text()='Post'))]"));
					foreach (var btn in postBtns)
					{
						if (btn.GetAttribute("aria-disabled") != "true")
						{
							OpenQA.Selenium.Interactions.Actions actions = new OpenQA.Selenium.Interactions.Actions(ChromeDriver_0);
							actions.MoveToElement(btn).Click().Perform();
							clickedPost = true;
							LastDangBaiClickedPost = true;
							break;
						}
					}
					if (clickedPost) break;
				}
				catch { }

				F8091028(1.0);
			}

			// 7. Wait for Dialog to Close
			string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
			string cleanGroupIdTarget = string.IsNullOrEmpty(link) ? "" : Regex.Match(link, @"groups/([^/?#]+)").Groups[1].Value;
			if (string.IsNullOrEmpty(cleanGroupIdTarget))
			{
				cleanGroupIdTarget = string.IsNullOrEmpty(link) ? "" : link.Trim('/').Split('/').Last();
			}
			string postUrl = (typeObject == 0)
				? "https://www.facebook.com/wall_post_" + timestamp
				: "https://www.facebook.com/groups/" + cleanGroupIdTarget + "/posts/" + timestamp;

			if (clickedPost)
			{
				for (int sec = 0; sec < 30; sec++)
				{
					F8091028(1.0);
					object dialogStillOpen = ChromeDriver_0.ExecuteScript(@"
						var dialog = document.querySelector('div[role=""dialog""] [role=""textbox""]');
						return dialog !== null;
					");
					if (dialogStillOpen != null && !Convert.ToBoolean(dialogStillOpen))
					{
						LastDangBaiClickedPost = false;
						return postUrl;
					}
				}
				Commom.Log("ExecuteDangBaiWWW: post dialog still open after 30s -> not reporting success");
				LastDangBaiClickedPost = true;
				return "";
			}
			return "";
		}
		catch (Exception ex)
		{
			Commom.Log("ExecuteDangBaiWWW exception: " + ex.ToString());
			return "";
		}
	}

	internal bool LastDangBaiClickedPost;

	internal string method_106(int int_4, string string_10, string F818BC07, bool B9322A3C = false, List<string> list_0 = null)
	{
		try
		{
			string textDirect = ExecuteDangBaiWWW(int_4, string_10, F818BC07, B9322A3C, list_0);
			if (!string.IsNullOrEmpty(textDirect))
			{
				return textDirect;
			}
			if (LastDangBaiClickedPost)
			{
				Commom.Log("method_106: da bam Dang nhung khong xac nhan duoc -> khong dang lai de tranh bai trung");
				return "";
			}
		}
		catch (Exception ex)
		{
			Commom.Log("method_106 ExecuteDangBaiWWW error: " + ex.Message);
		}

		try
		{
			F818BC07 = F818BC07.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
			string text = "";
			if (list_0 != null)
			{
				text = string.Join("|", list_0);
				text = text.Replace("\\", "\\\\\\\\");
			}
			string string_11 = "[{\"name\":\"content\", \"value\":\"" + F818BC07 + " \", \"type\":\"text\"},{\"name\":\"image\", \"value\":\"" + text + "\", \"type\":\"text\"}" + $",{{\"name\":\"isUseBackground\", \"value\":\"{B9322A3C}\", \"type\":\"bool\"}}" + ",{\"name\":\"link\", \"value\":\"" + string_10 + "\", \"type\":\"text\"}" + $",{{\"name\":\"typeObject\", \"value\":\"{int_4}\", \"type\":\"number\"}}]";
			string json = method_66("DangBaiWWW", string_11);
			if (!string.IsNullOrEmpty(json))
			{
				JObject jObject = JObject.Parse(json);
				string text2 = jObject["postUrl"]?.ToString();
				if (!string.IsNullOrEmpty(text2))
				{
					return text2;
				}
				EE37E6A7 = jObject["error"]?.ToString() == "fb_blocked";
			}
		}
		catch
		{
		}
		return "";
	}

	internal bool AA9B31A2(string A00EFB84, List<string> EE046D39 = null)
	{
		A00EFB84 = A00EFB84.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
		string text = "";
		if (EE046D39 != null)
		{
			text = string.Join("|", EE046D39);
			text = text.Replace("\\", "\\\\\\\\");
		}
		string string_ = "[{\"name\":\"content\", \"value\":\"" + A00EFB84 + "\", \"type\":\"text\"},{\"name\":\"image\", \"value\":\"" + text + "\", \"type\":\"text\"}]";
		string json = method_66("DangBaiMbasic", string_);
		JObject jObject = ParseHubReply("DangBaiMbasic", json);
		if (jObject == null)
		{
			return false;
		}
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			EE37E6A7 = jObject["error"]?.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool F91638A4(string C1956D1E, string string_10)
	{
		C1956D1E = C1956D1E.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
		string_10 = string_10.Replace("\\", "\\\\\\\\");
		string string_11 = "[{\"name\":\"content\", \"value\":\"" + C1956D1E + "\", \"type\":\"text\"},{\"name\":\"image\", \"value\":\"" + string_10 + "\", \"type\":\"text\"}" + $",{{\"name\":\"timeout\", \"value\":\"{60}\", \"type\":\"bool\"}}]";
		int num = method_61();
		string json = "";
		switch (num)
		{
		case 1:
			json = method_66("UpAvatarWWW", string_11);
			break;
		case 3:
			json = method_66("UpAvatarMbasic", string_11);
			break;
		}
		JObject jObject = ParseHubReply("UpAvatar", json);
		if (jObject == null)
		{
			return false;
		}
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			EE37E6A7 = jObject["error"]?.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool F30671BA(string EA84520E, string D434E10F)
	{
		EA84520E = EA84520E.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
		D434E10F = D434E10F.Replace("\\", "\\\\\\\\");
		string string_ = "[{\"name\":\"image\", \"value\":\"" + D434E10F + "\", \"type\":\"text\"}]";
		int num = method_61();
		string json = "";
		switch (num)
		{
		case 1:
			json = method_66("UpCoverWWW", string_);
			break;
		case 3:
			json = method_66("UpCoverMbasic", string_);
			break;
		}
		JObject jObject = ParseHubReply("UpCover", json);
		if (jObject == null)
		{
			return false;
		}
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			EE37E6A7 = jObject["error"]?.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool method_107()
	{
		string json = method_66("RoiNhomWWW");
		JObject jObject = ParseHubReply("RoiNhomWWW", json);
		if (jObject == null)
		{
			return false;
		}
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			EE37E6A7 = jObject["error"]?.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool method_108()
	{
		string json = method_66("HuyKetBanWWW");
		JObject jObject = ParseHubReply("HuyKetBanWWW", json);
		if (jObject == null)
		{
			return false;
		}
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			EE37E6A7 = jObject["error"]?.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool method_109(string string_10)
	{
		string_10 = string_10.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
		string string_11 = "[{\"name\":\"content\", \"value\":\"" + string_10 + "\", \"type\":\"text\"}" + $",{{\"name\":\"timeout\", \"value\":\"{60}\", \"type\":\"bool\"}}]";
		string json = method_66("AddFrameAvatarWWW", string_11);
		JObject jObject = ParseHubReply("AddFrameAvatarWWW", json);
		if (jObject == null)
		{
			return false;
		}
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			EE37E6A7 = jObject["error"]?.ToString() == "fb_blocked";
		}
		return result;
	}

	internal bool method_110(GClass4 gclass4_0)
	{
		int num = gclass4_0.method_2("nudSoLuongBaiFrom");
		int num2 = gclass4_0.method_2("nudSoLuongBaiTo");
		int num3 = gclass4_0.method_2("nudDelayFrom");
		int num4 = gclass4_0.method_2("nudDelayTo");
		bool flag = gclass4_0.method_3("ckbOnlyDeleteTagPost");
		string string_ = $"[{{\"name\":\"nudSoLuongFrom\", \"value\":\"{num}\", \"type\":\"number\"}}" + $",{{\"name\":\"nudSoLuongTo\", \"value\":\"{num2}\", \"type\":\"number\"}}" + $",{{\"name\":\"nudDelayFrom\", \"value\":\"{num3}\", \"type\":\"number\"}}" + $",{{\"name\":\"nudDelayTo\", \"value\":\"{num4}\", \"type\":\"number\"}}" + $",{{\"name\":\"ckbOnlyDeleteTagPost\", \"value\":\"{flag}\", \"type\":\"bool\"}}]";
		string json = method_66("DeletePost", string_);
		JObject jObject = JObject.Parse(json);
		return Convert.ToBoolean(jObject["success"]);
	}

	internal List<string> method_111(string string_10, int EEAA1797)
	{
		List<string> list = new List<string>();
		if (!GetURL().StartsWith("https://mbasic.facebook.com/"))
		{
			method_12("https://mbasic.facebook.com/");
		}
		string text = "https://mbasic.facebook.com/" + string_10;
		if (string_10.Contains("https://"))
		{
			text = string_10.Replace(Regex.Match(string_10, "https://.*?facebook").Value, "https://mbasic.facebook");
			string_10 = "";
		}
		do
		{
			string input = C604C58C(text);
			MatchCollection matchCollection = Regex.Matches(input, "top_level_post_id&quot;:&quot;(.*?)&quot;");
			if (matchCollection.Count == 0)
			{
				matchCollection = Regex.Matches(input, "/story\\.php\\?story_fbid=(.*?)&");
			}
			foreach (Match item2 in matchCollection)
			{
				string item = string_10 + "_" + item2.Groups[1].Value;
				if (!list.Contains(item))
				{
					list.Add(item);
					if (EEAA1797 <= list.Count)
					{
						return list;
					}
				}
			}
			if (list.Count == 0 && !text.Contains("timeline"))
			{
				text = "https://mbasic.facebook.com/" + string_10 + "?v=timeline";
				continue;
			}
			text = Regex.Match(input, "href=\"(/groups/\\d+\\?bacr.*?)\"").Groups[1].Value;
			if (text == "")
			{
				text = Regex.Match(input, "href=\"(/profile/timeline/stream/\\?cursor=.*?)\"").Groups[1].Value;
			}
			if (text == "" && string_10 == "")
			{
				text = Regex.Match(input, "href=\"(/watch/\\?cursor=.*?)\"").Groups[1].Value;
			}
			if (text != "")
			{
				text = "https://mbasic.facebook.com" + text.Replace("&amp;", "&");
			}
		}
		while (text != "" && EEAA1797 > list.Count);
		return list;
	}

	public string DDA19A0D(string string_10, ref string string_11, ref string string_12, ref string string_13)
	{
		if (B6B71C81 != "")
		{
			return B6B71C81;
		}
		B6B71C81 = D831098B.smethod_0(string_10, string_11);
		if (B6B71C81 != "")
		{
			return B6B71C81;
		}
		if (CD930D04() || E184CD03())
		{
			(bool success, string error) tuple = method_0();
			var (flag, _) = tuple;
			_ = tuple.error;
			if (!flag)
			{
				return "fail";
			}
		}
		string json = method_94(string_10, string_11, string_12, string_13);
		JObject jObject = JObject.Parse(json);
		if (!Convert.ToBoolean(jObject["success"]))
		{
			return "fail";
		}
		if (jObject["mailRecover"]!.ToString() != "" && jObject["mailRecover"]!.ToString() != string_12)
		{
			string_12 = jObject["mailRecover"]!.ToString();
			string_13 = jObject["passMailRecover"]!.ToString();
		}
		if (string_11 != jObject["passmail"]!.ToString())
		{
			string_11 = jObject["passmail"]!.ToString();
		}
		B6B71C81 = method_40("live.com");
		return B6B71C81;
	}

	internal void CC3EF93A(string string_10, string string_11 = "")
	{
		string_11 = string_11.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
		string_10 = string_10.Replace("\\", "\\\\\\\\");
		string string_12 = "[{\"name\":\"image\", \"value\":\"" + string_10 + "\", \"type\":\"text\"},{\"name\":\"content\", \"value\":\"" + string_11 + "\", \"type\":\"text\"}]";
		method_66("DangStoryWWW", string_12);
	}

	internal bool method_113(string string_10, string string_11, string string_12, string C8AE7D33)
	{
		GClass4 gClass = new GClass4();
		gClass.method_4("success", false);
		gClass.method_4("error", "");
		gClass.method_4("commentId", "");
		string text = "[href^=\"/reactions/picker/?ft_id=" + string_10 + "\"]";
		string text2 = "[href^=\"/comment/replies/?ctoken=\"][href*=\"" + string_10 + "\"]";
		string text3 = "[href^=\"/mbasic/comment/advanced/\"][href*=\"at=edit\"]";
		string string_13 = "[name=\"comment_text\"]";
		string d88CF43E = "input[name=\"view_photo\"]";
		string string_14 = "[data-sigil=\"m-raw-file-input\"],[type=\"file\"]";
		if (string_11 != "" && D7A424AE(text))
		{
			method_19(text);
			F8091028(2.0);
			if (Commom.smethod_45(string_11))
			{
				string[] reactions = "Like|Love|Care|Haha|Wow|Sad|Angry".Split('|');
				if (int.TryParse(string_11, out int reactionIdx) && reactionIdx >= 0 && reactionIdx < reactions.Length)
				{
					string_11 = reactions[reactionIdx];
				}
			}
			else if (string_11.Contains("|"))
			{
				string_11 = string_11.Split('|').ToList().smethod_8();
			}
			string text4 = string_11.ToLower();
			string text5 = text4;
			switch (AFAE75A0.smethod_0(text5))
			{
			case 2267502540u:
				if (text5 == "care")
				{
					string_11 = "16";
				}
				break;
			case 585688324u:
				if (text5 == "wow")
				{
					string_11 = "3";
				}
				break;
			case 199741238u:
				if (text5 == "like")
				{
					string_11 = "1";
				}
				break;
			case 3576140497u:
				if (text5 == "love")
				{
					string_11 = "2";
				}
				break;
			case 3037376254u:
				if (text5 == "angry")
				{
					string_11 = "8";
				}
				break;
			case 4256463021u:
				if (text5 == "haha")
				{
					string_11 = "4";
				}
				break;
			case 3860638727u:
				if (text5 == "sad")
				{
					string_11 = "7";
				}
				break;
			}
			string string_15 = "[href^=\"/ufi/reaction/?ft_ent_identifier=" + string_10 + "&reaction_type=" + string_11 + "&\"]";
			if (D7A424AE(string_15) && method_18(string_15))
			{
				gClass.method_4("success", true);
				F8091028(2.0);
			}
			else
			{
				F7221F34();
			}
		}
		if ((string_12 != "" || C8AE7D33 != "") && D7A424AE(text2))
		{
			method_19(text2);
			F8091028(2.0);
			int num = method_30(text3);
			List<string> list = new List<string>();
			for (int i = 0; i < num; i++)
			{
				string item = F79D3F1F(B9BE8807(text3 + "|" + i, "href"), "ctoken=(.*?)&");
				list.Add(item);
			}
			if (C8AE7D33 != "")
			{
				method_19(d88CF43E);
				F8091028(1.0);
				method_24(string_14, C8AE7D33);
				F8091028(2.0);
			}
			if (string_12 != "")
			{
				method_22(string_13, string_12 + " ");
				F8091028(2.0);
			}
			string d88CF43E2 = method_15(0.0, new List<string> { "form [name=\"post\"]", "form [type=\"submit\"]" });
			method_19(d88CF43E2);
			int num2 = 60;
			int tickCount = Environment.TickCount;
			while (true)
			{
				if (!CD930D04() && !E184CD03())
				{
					if (method_30(text3) > 0)
					{
						num = method_30(text3);
						for (int j = 0; j < num; j++)
						{
							string text6 = F79D3F1F(B9BE8807(text3 + "|" + j, "href"), "ctoken=(.*?)&");
							if (!list.Contains(text6))
							{
								gClass.method_4("commentId", text6);
								gClass.method_4("success", true);
								break;
							}
						}
						if (gClass.method_3("success"))
						{
							break;
						}
					}
					if (!D6BBEDA3())
					{
						if (Environment.TickCount - tickCount >= num2 * 1000)
						{
							break;
						}
						F8091028(1.0);
						continue;
					}
					gClass.method_4("error", "fb_blocked");
					break;
				}
				gClass.method_4("error", "chrome_closed");
				break;
			}
		}
		bool result;
		if (!(result = Convert.ToBoolean(gClass.method_3("success"))))
		{
			EE37E6A7 = gClass.BDB80B23("error") == "fb_blocked";
		}
		return result;
	}

	internal bool method_114(string string_10, string D3AFF613, string E28DC710, string string_11)
	{
		if (string_10.StartsWith("https://"))
		{
			string_10 = Regex.Match(string_10, "comment_id=(\\d+)").Groups[1].Value;
		}
		if (!Regex.IsMatch(string_10 ?? "", "^\\d+$"))
		{
			Commom.Log("[PhanHoiBinhLuan] Không có comment_id hợp lệ ('" + string_10 + "') -> không phản hồi bình luận ngẫu nhiên");
			return false;
		}
		bool flag = E28DC710 != "";
		bool flag2 = string_11 != "";
		bool wantReact = D3AFF613 != "";
		bool wantReply = flag || flag2;
		bool reactOk = false;
		bool replyOk = false;
		string error = "";
		string linkCond = ".//a[contains(@href,\"comment_id=" + string_10 + "\") and not(contains(@href,\"reply_comment_id=\"))]";
		string text = "(//*[@role=\"article\"][" + linkCond + "][not(.//*[@role=\"article\"][" + linkCond + "])])[1]";
		if (!D7A424AE(text, 10.0))
		{
			string seeAll = "[aria-label=\"See all\"], [aria-label=\"Xem tất cả\"]";
			if (D7A424AE(seeAll))
			{
				method_19(seeAll);
				F8091028(2.0);
			}
			if (!D7A424AE(text, 5.0))
			{
				Commom.Log("[PhanHoiBinhLuan] Không tìm thấy bình luận comment_id=" + string_10 + " trên " + GetURL());
				return false;
			}
		}
		string text2 = "(" + text + "//*[@role=\"button\" and (@aria-label=\"React\" or @aria-label=\"Like\" or @aria-label=\"Thích\" or @aria-label=\"Bày tỏ cảm xúc\" or (contains(@aria-label,\"Change \") and contains(@aria-label,\" reaction\")) or contains(@aria-label,\"Thay đổi cảm xúc\") or starts-with(@aria-label,\"Remove \") or starts-with(@aria-label,\"Gỡ \"))])[1]";
		string text3 = "(" + text + "//*[(@role=\"button\" and (normalize-space(.)=\"Reply\" or normalize-space(.)=\"Phản hồi\" or normalize-space(.)=\"Trả lời\")) or text()=\"Reply\" or text()=\"Phản hồi\" or text()=\"Trả lời\"])[1]";
		string text4 = text + "/parent::*/parent::*";
		string xBoxReply = "(" + text4 + "//*[(@role=\"textbox\" or @contenteditable=\"true\") and (contains(@aria-label,\"Reply\") or contains(@aria-label,\"Phản hồi\") or contains(@aria-label,\"phản hồi\") or contains(@aria-label,\"Trả lời\") or contains(@aria-label,\"trả lời\"))])[1]";
		string xBoxWrite = "(" + text4 + "//*[(@role=\"textbox\" or @contenteditable=\"true\") and (contains(@aria-label,\"Write a\") or contains(@aria-label,\"Comment as\") or contains(@aria-label,\"Viết\") or contains(@aria-label,\"Bình luận dưới tên\"))])[1]";
		string string_12 = "(" + text4 + "//input[@type=\"file\"])[last()]";
		string text6 = text4 + "//*[contains(@aria-label,\"Edit or delete\") or contains(@aria-label,\"Chỉnh sửa hoặc xóa\")]";
		if (wantReact)
		{
			string reactName = D3AFF613;
			if (reactName.Contains("|"))
			{
				reactName = reactName.Split('|').ToList().smethod_8();
			}
			string[] reactions = "Like|Love|Care|Haha|Wow|Sad|Angry".Split('|');
			int reactionIdx;
			if (int.TryParse(reactName, out reactionIdx))
			{
				reactName = (reactionIdx >= 0 && reactionIdx < reactions.Length) ? reactions[reactionIdx] : "Like";
			}
			if (!D7A424AE(text2))
			{
				Commom.Log("[PhanHoiBinhLuan] Không thấy nút Thích/Bày tỏ cảm xúc của bình luận " + string_10);
			}
			else
			{
				string beforeLabel = B9BE8807(text2, "aria-label");
				string before = beforeLabel + "|" + method_6(text2);
				if (Regex.IsMatch(beforeLabel, "^(Remove |Gỡ |Change |Thay đổi)"))
				{
					reactOk = true;
					Commom.Log("[PhanHoiBinhLuan] Bình luận " + string_10 + " đã có cảm xúc từ trước (" + beforeLabel + "), không bấm lại");
				}
				else
				{
					method_20(text2, 2);
					string xTray = "(" + ReactionTrayXPath(reactName) + ")[last()]";
					if (reactName == "Like")
					{
						// live probe: a plain click on the comment's 'Thích' button toggles to 'Gỡ Thích'; hovering first only gets in the way
						bool likeClicked = method_18(text2);
						Commom.Log("[PhanHoiBinhLuan] bấm nút Thích của bình luận: " + likeClicked);
					}
					else if (method_148(text2) == 0 && D7A424AE(xTray, 4.0))
					{
						method_19(xTray);
					}
					else
					{
						Commom.Log("[PhanHoiBinhLuan] Không mở được bảng cảm xúc (Reactions/Cảm xúc) cho bình luận " + string_10);
					}
					F8091028(2.0);
					string after = D7A424AE(text2) ? (B9BE8807(text2, "aria-label") + "|" + method_6(text2)) : "";
					if (after != "" && after != before)
					{
						reactOk = true;
					}
					else
					{
						Commom.Log("[PhanHoiBinhLuan] Không xác minh được cảm xúc '" + reactName + "' cho bình luận " + string_10 + " (trạng thái nút không đổi)");
					}
				}
			}
		}
		if (wantReply)
		{
			if (!D7A424AE(text3))
			{
				Commom.Log("[PhanHoiBinhLuan] Không thấy nút Phản hồi/Reply của bình luận " + string_10);
			}
			else
			{
				int num = method_30(text6);
				bool replyClicked = method_19(text3);
				F8091028(2.0);
				string xBox = method_15(5.0, new List<string> { xBoxReply, xBoxWrite });
				if (xBox == "")
				{
					string boxes = "";
					try { boxes = Convert.ToString(ChromeDriver_0.ExecuteScript("var o=[];document.querySelectorAll('[role=textbox],[contenteditable=true]').forEach(function(t){var r=t.getBoundingClientRect();o.push((t.getAttribute('aria-label')||'')+'@'+Math.round(r.width)+'x'+Math.round(r.height))});return o.join(' ; ')")); } catch { }
					try
					{
						string shotDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log", "comment");
						System.IO.Directory.CreateDirectory(shotDir);
						string shot = System.IO.Path.Combine(shotDir, DateTime.Now.ToString("HHmmss") + "_phanhoi_fail.png");
						((OpenQA.Selenium.ITakesScreenshot)ChromeDriver_0).GetScreenshot().SaveAsFile(shot, OpenQA.Selenium.ScreenshotImageFormat.Png);
						Commom.Log("[PhanHoiBinhLuan] ảnh trang lúc lỗi: " + shot + " | url=" + ChromeDriver_0.Url + " | title=" + ChromeDriver_0.Title);
					}
					catch (Exception exShot) { Commom.Log("[PhanHoiBinhLuan] không chụp được ảnh: " + exShot.Message); }
					Commom.Log("[PhanHoiBinhLuan] bấm Phản hồi=" + replyClicked + ", chưa thấy ô nhập; các ô nhập trên trang: [" + boxes + "] -> thử bấm lại bằng JS");
					method_21(text3);
					F8091028(2.0);
					xBox = method_15(5.0, new List<string> { xBoxReply, xBoxWrite });
				}
				bool ready = xBox != "";
				if (!ready)
				{
					Commom.Log("[PhanHoiBinhLuan] Không thấy ô nhập phản hồi sau khi bấm Phản hồi (comment_id=" + string_10 + ")");
				}
				if (ready && flag)
				{
					method_20(xBox);
					ready = method_22(xBox, E28DC710) && method_6(xBox).Trim() != "";
					F8091028(2.0);
					if (!ready)
					{
						Commom.Log("[PhanHoiBinhLuan] Không nhập được nội dung phản hồi");
					}
				}
				if (ready && flag2)
				{
					if (D7A424AE(string_12))
					{
						method_24(string_12, string_11);
						method_15(60.0, new List<string>
						{
							text4 + "//img[contains(@class,\"scaledImageFit\")]",
							text4 + "//*[@aria-live=\"polite\"]"
						});
						F8091028(2.0);
					}
					else
					{
						ready = false;
						Commom.Log("[PhanHoiBinhLuan] Không thấy input ảnh trong ô phản hồi");
					}
				}
				if (ready)
				{
					F217FA96(xBox);
					int tickCount = Environment.TickCount;
					while (!CD930D04() && !E184CD03() && Environment.TickCount - tickCount < 60000)
					{
						if (method_30(text6) > num)
						{
							replyOk = true;
							break;
						}
						if (D6BBEDA3())
						{
							error = "fb_blocked";
							break;
						}
						F8091028(1.0);
					}
					if (!replyOk)
					{
						Commom.Log("[PhanHoiBinhLuan] Không xác minh được phản hồi mới dưới bình luận " + string_10 + (error != "" ? " (" + error + ")" : ""));
					}
				}
			}
		}
		bool result = (wantReact || wantReply) && (!wantReact || reactOk) && (!wantReply || replyOk);
		if (!result)
		{
			EE37E6A7 = error == "fb_blocked";
		}
		return result;
	}

	private string F79D3F1F(string C1B463B1, string ABB0483A)
	{
		return Regex.Match(C1B463B1, ABB0483A).Groups[1].Value;
	}

	internal int method_115(int AC2C171E, int int_4, List<string> list_0)
	{
		string string_ = "[{\"name\":\"id\", \"value\":\"\", \"type\":\"text\"}" + $",{{\"name\":\"count\", \"value\":\"{AC2C171E}\", \"type\":\"number\"}}" + $",{{\"name\":\"typeInvite\", \"value\":\"{int_4}\", \"type\":\"number\"}}" + ",{\"name\":\"arrNames\", \"value\":\"" + string.Join("|", list_0) + "\", \"type\":\"text\"}]";
		string json = method_66("MoiBanBeVaoNhomWWW", string_);
		JObject jObject = ParseHubReply("MoiBanBeVaoNhomWWW", json);
		if (jObject == null)
		{
			return 0;
		}
		if (!Convert.ToBoolean(jObject["success"]))
		{
			EE37E6A7 = jObject["error"]?.ToString() == "fb_blocked";
			return 0;
		}
		int invited = 0;
		int.TryParse(jObject["invited"]?.ToString() ?? "0", out invited);
		return invited;
	}

	internal bool method_116(string FFA2F437, string string_10)
	{
		if (FFA2F437 == "" && string_10 == "")
		{
			return false;
		}
		FFA2F437 = FFA2F437.Replace("\r\n", "\n").Replace("\n", "\\\\n").Replace("\"", "\\\"");
		string_10 = string_10.Replace("\\", "\\\\\\\\");
		string string_11 = "[{\"name\":\"image\", \"value\":\"" + string_10 + "\", \"type\":\"text\"},{\"name\":\"content\", \"value\":\"" + FFA2F437 + "\", \"type\":\"text\"}]";
		string json = method_66("NhanTinUidWWW", string_11);
		JObject jObject = ParseHubReply("NhanTinUidWWW", json);
		if (jObject == null)
		{
			return false;
		}
		bool result;
		if (!(result = Convert.ToBoolean(jObject["success"])))
		{
			EE37E6A7 = jObject["error"]?.ToString() == "fb_blocked";
		}
		return result;
	}

	public bool method_118()
	{
		if (D7A424AE("[data-sigil$=\"m-overlay-layer\"] form button") && D7A424AE("[style=\"display: none;\"]>[data-sigil$=\"m-overlay-layer\"] form button"))
		{
			return false;
		}
		string limitDialogOk = "//*[@role=\"dialog\"][.//*[contains(text(),\"You can't use this feature\") or contains(text(),\"You can\u2019t use this feature\") or contains(text(),\"We limit how often\") or contains(text(),\"không thể sử dụng tính năng\") or contains(text(),\"giới hạn tần suất\")]]//*[@role=\"button\"][.//*[text()=\"OK\" or text()=\"Ok\" or text()=\"Đóng\"]]";
		return DA2A8C96(0, limitDialogOk, "[action*=\"facebook.com/a/friends/profile/add\"] [type=\"submit\"]", "[data-sigil$=\"m-overlay-layer\"] [value=\"OK\"]", "[data-sigil$=\"m-overlay-layer\"] form button", "[data-sigil$=\"m-error-overlay-done\"]", "[data-sigil$=\"m-overlay-layer\"]", "[data-sigil$=\"m-error-overlay-cancel\"]", "[role=\"dialog\"] [aria-label^=\"Add \"]", "div[aria-label=\"OK\" i][role=\"button\"]");
	}

	public List<string> method_119(bool E317088E = false)
	{
		string propertyName = FB94939A();
		List<string> list = new List<string>();
		try
		{
			string text = method_41();
			if (!GetURL().Contains("https://www.facebook.com/api/graphql"))
			{
				method_12("https://www.facebook.com/api/graphql");
			}
			string json = method_14("async function RequestPost() { var output = ''; try { var response = await fetch('https://www.facebook.com/api/graphql', { method: 'POST', body: 'q=me(){friends}&fb_dtsg=" + text + "', headers: { 'Content-Type': 'application/x-www-form-urlencoded' } }); if (response.ok) { var body = await response.text(); return body; } } catch {} return output; }; var c = await RequestPost(); return c;");
			JObject jObject = JObject.Parse(json);
			int num = jObject[propertyName]!["friends"]!["nodes"].Count();
			for (int i = 0; i < num; i++)
			{
				if (E317088E)
				{
					try
					{
						string text2 = jObject[propertyName]!["friends"]!["nodes"]![i]!["name"]!.ToString();
						if (Commom.D9AB3B82(text2))
						{
							list.Add(jObject[propertyName]!["friends"]!["nodes"]![i]!["name"]!.ToString());
						}
					}
					catch
					{
					}
				}
				else
				{
					list.Add(jObject[propertyName]!["friends"]!["nodes"]![i]!["name"]!.ToString());
				}
			}
		}
		catch
		{
		}
		return list;
	}

	internal void method_120()
	{
		if (D7A424AE("input[role=\"switch\"]"))
		{
			method_14("document.querySelectorAll('input[role=\"switch\"]').forEach(elm => {if (elm.checked!==true) {elm.click();}})");
		}
		method_19("(//div[@role=\"button\"])[last()]");
	}

	internal void method_121(string A3A2853C)
	{
		ProfileInfoHub.UpdateBio(this, A3A2853C);
	}

	internal bool C018519D()
	{
		if (A3A32284.Split(':').Length > 1)
		{
			string[] checkUrls = new string[]
			{
				"https://api.ipify.org",
				"https://icanhazip.com",
				"https://ifconfig.me/ip",
				"https://ifconfig.co/ip"
			};
			foreach (string url in checkUrls)
			{
				try
				{
					method_12(url);
					F8091028(1.0);
					string text = method_6("body").Trim();
					if (System.Net.IPAddress.TryParse(text, out _))
					{
						return true;
					}
					if (text.Split('.').Length == 4 || text.Split(':').Length >= 3)
					{
						return true;
					}
				}
				catch
				{
				}
			}
			return false;
		}
		return true;
	}

	internal void A7B3F62B(bool EE3B6F92)
	{
		int int_ = 0;
		F32C1090(EE3B6F92, ref int_);
	}

	internal void F32C1090(bool bool_9, ref int int_4)
	{
		try
		{
			if (CD930D04() || E184CD03())
			{
				CA294803 = FE33ED1C.const_1;
				return;
			}
			method_60();
			method_59();
			if (method_122())
			{
				CA294803 = FE33ED1C.DDA575B2;
			}
			else if (method_124())
			{
				CA294803 = FE33ED1C.C2301331;
			}
			else
			{
				if ((method_61() != 1 && D7A424AE("[href=\"/\"]")) || D6BBEDA3())
				{
					return;
				}
				if (method_61() == 2 && D7A424AE("[href^=\"/a/preferences.php?fast_switch_site\"]"))
				{
					DA2A8C96(0, "[href^=\"/a/preferences.php?fast_switch_site\"]");
				}
				if (GetURL().StartsWith("https://free.facebook.com/") || D7A424AE("[href^=\"/upsell/advanced_upsell/in_line\"]"))
				{
					DA2A8C96(0, "[href^=\"/upsell/advanced_upsell/in_line\"]");
					DA2A8C96(5, "#upsell_upgrade_confirm_button");
					int_4 = 1;
				}
				string text = GetURL();
				if (text.Contains("facebook.com/error/index.php"))
				{
					method_12("https://www.facebook.com/notifications");
					F8091028(2.0);
					if (method_18("[role=\"complementary\"] [role=\"toolbar\"] [aria-pressed]|1"))
					{
						F8091028(2.0);
					}
					if (method_18("[role=\"complementary\"] [role=\"grid\"] [role=\"row\"] a|0"))
					{
						F8091028(2.0);
					}
					method_12(text);
					F8091028(2.0);
				}
				if (D7A424AE("[href^=\"/zero/optin/write/?action=cancel&page=dialtone_optin_page\"]"))
				{
					method_21("[href^=\"/zero/optin/write/?action=cancel&page=dialtone_optin_page\"]");
					DA2A8C96(5, "[action^=\"/zero/optin/write/?action=confirm&page=reconsider_optin_dialog\"] button");
					int_4 = 1;
				}
				if (D7A424AE("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]"))
				{
					E11EB838("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]");
					if (D7A424AE("#qf_skip_dialog_skip_link", 5.0))
					{
						E11EB838("#qf_skip_dialog_skip_link");
					}
					int_4 = 1;
				}
				if (D7A424AE("[href^=\"/a/nux/wizard/nav.php?step=search&skip\"]"))
				{
					E11EB838("[href^=\"/a/nux/wizard/nav.php?step=search&skip\"]");
					int_4 = 1;
				}
				if (method_122())
				{
					CA294803 = FE33ED1C.DDA575B2;
					return;
				}
				if (C8825826())
				{
					CA294803 = FE33ED1C.C323FF1D;
					return;
				}
				string text2 = "";
				if (bool_9)
				{
					text = GetDomainFb() + "/login";
					text2 = C604C58C(text);
				}
				if (text2 == "")
				{
					text2 = AFACE5B4();
				}
				if (text2 == "-2")
				{
					CA294803 = FE33ED1C.const_1;
				}
				else if (Regex.IsMatch(text2, "login_form") || text2.Contains("/login/?next"))
				{
					if (D7A424AE("[href*=\"/login/?next\"]"))
					{
						method_18("[href*=\"/login/?next\"]");
					}
					CA294803 = FE33ED1C.DDA575B2;
				}
				else if (Regex.IsMatch(text2, "login_profile_form") || Regex.IsMatch(text2, "/login/device-based/validate-p") || Regex.IsMatch(text2, "aria-label=\"Log in\"") || (bool.TryParse(method_14("var kq=false;var el=document.querySelector('#mErrorView');var st=(el&&el.getAttribute('style'))||'';if(el!=null && !st.includes('display:none')) kq=true;return kq+''"), out bool hasErrorView) && hasErrorView) || Regex.IsMatch(text2, "href=\"https://m.facebook.com/login.php") || Regex.IsMatch(text2, "href=\"https://mobile.facebook.com/login.php"))
				{
					CA294803 = FE33ED1C.DDA575B2;
				}
				else if (method_123())
				{
					CA294803 = FE33ED1C.const_7;
				}
				else if (method_124())
				{
					CA294803 = FE33ED1C.C2301331;
				}
				else if (text2.Contains("error-information-popup-content") || text2.Contains("suggestionsSummaryList"))
				{
					CA294803 = FE33ED1C.CDBBFE27;
				}
				return;
			}
		}
		catch
		{
		}
	}

	private bool method_122()
	{
		return RunCodeChrome("CheckFbLogout()").ToLower() == "true";
	}

	public bool method_123(string C6827C01 = "")
	{
		if (C6827C01 == "")
		{
			C6827C01 = GetURL();
		}
		List<string> f3259A2A = new List<string> { "facebook.com/confirmemail", "facebook.com/confirmation", "facebook.com/conf/strongrec/?contact=" };
		if (Commom.smethod_89(C6827C01, f3259A2A))
		{
			return true;
		}
		List<string> d = new List<string> { "[name=\"c\"]" };
		if (method_15(0.0, d) != "")
		{
			return true;
		}
		return false;
	}

	public bool method_124()
	{
		string text = GetURL();
		List<string> f3259A2A = new List<string> { 
			"facebook.com/checkpoint/828281030927956", 
			"facebook.com/checkpoint/1501092823525282", 
			"facebook.com/checkpoint/465803052217681", 
			"facebook.com/checkpoint/588324129567771", 
			"facebook.com/x/checkpoint/", 
			"facebook.com/checkpoint/block",
			"facebook.com/checkpoint/disabled",
			"/accounts/suspended"
		};
		if (Commom.smethod_89(text, f3259A2A))
		{
			return true;
		}
		if (text.Contains("/checkpoint/") && !text.Contains("/login/checkpoint") && !D7A424AE("input[name='approvals_code']") && !D7A424AE("input[autocomplete='one-time-code']"))
		{
			return true;
		}
		if (text.Contains("facebook.com/nt/screen/?params=") && text.Contains("checkpoint"))
		{
			return true;
		}
		string text2 = AFACE5B4();
		List<string> f3259A2A2 = new List<string> { 
			"verification_method", 
			"send_code", 
			"/checkpoint/dyi", 
			"facebook.com/communitystandards/", 
			"help/121104481304395", 
			"help/166863010078512", 
			"help/117450615006715", 
			"checkpoint/1501092823525282", 
			"checkpoint/828281030927956", 
			"name=\"code_1\"",
			"We suspended your account",
			"Chúng tôi đã đình chỉ tài khoản của bạn",
			"180 days left to disagree",
			"180 ngày để phản đối",
			"disagree with decision",
			"phản đối quyết định",
			"Tài khoản của bạn đã bị vô hiệu hóa",
			"Your account has been disabled"
		};
		if (Commom.smethod_89(text2, f3259A2A2))
		{
			return true;
		}
		List<string> d = new List<string> { "[name=\"verification_method\"]", "[name=\"submit[Yes]\"]", "[name=\"send_code\"]", "[href*=\"facebook.com/communitystandards/\"]", "[name=\"code_1\"]", "[action=\"/login/checkpoint/\"] [name=\"contact_index\"]" };
		if (method_15(0.0, d) != "")
		{
			return true;
		}
		return false;
	}

	public bool C8825826()
	{
		try
		{
			if (method_61() == 2 && D7A424AE("[href^=\"/a/preferences.php?fast_switch_site\"]"))
			{
				DA2A8C96(0, "[href^=\"/a/preferences.php?fast_switch_site\"]");
			}
			if (method_124())
			{
				return false;
			}
			if (method_15(0.0, new List<string> { "[action^=\"/login/\"]", "[name=\"email\"]", "[name=\"pass\"]" }) != "")
			{
				return false;
			}
			string text = GetURL();
			List<string> f3259A2A = new List<string> { "facebook.com/home.php" };
			if (Commom.smethod_89(text, f3259A2A))
			{
				return true;
			}
			string text2 = AFACE5B4();
			List<string> f3259A2A2 = new List<string> { "/friends/", "/logout.php?button_location=settings&amp;button_name=logout", "\"is_checkpointed\":false" };
			if (Commom.smethod_89(text2, f3259A2A2))
			{
				return true;
			}
			List<string> d = new List<string> { "a[href*=\"/friends/\"]", "[action=\"/logout.php?button_location=settings&button_name=logout\"]" };
			if (method_15(0.0, d) != "")
			{
				return true;
			}
			if (D7A424AE("[name=\"email\"]") && D7A424AE("[name=\"pass\"]"))
			{
				return false;
			}
			return A084051A();
		}
		catch (Exception)
		{
		}
		return false;
	}

	private int _lastCrashCheckTick;
	private string _lastGoodUrl = "";

	/// <summary>
	/// Every ~15s: remembers the last normal Facebook page, and reloads the tab when it crashed ("Aw, Snap!/Out of Memory",
	/// renderer timeout) or when the JS heap is getting large (Facebook feeds leak memory), going back to the last normal page.
	/// </summary>
	private void RecoverCrashedTab()
	{
		try
		{
			if (ChromeDriver_0 == null || Environment.TickCount - _lastCrashCheckTick < 15000)
			{
				return;
			}
			_lastCrashCheckTick = Environment.TickCount;
			string problem = null;
			string cur = "";
			try
			{
				cur = ChromeDriver_0.Url ?? "";
			}
			catch (Exception exUrl)
			{
				problem = "url: " + exUrl.Message;
			}
			bool heavyPage = cur.Contains("/photo") || cur.Contains("/reel/") || cur.Contains("/videos/") || cur.Contains("/watch/?v=") || cur.Contains("/stories/");
			if (cur.StartsWith("https://www.facebook.com", StringComparison.OrdinalIgnoreCase) && !heavyPage)
			{
				_lastGoodUrl = cur;
			}
			if (problem == null)
			{
				try
				{
					object heap = ((IJavaScriptExecutor)ChromeDriver_0).ExecuteScript("return (performance && performance.memory) ? performance.memory.usedJSHeapSize : 0;");
					long used = Convert.ToInt64(heap ?? 0);
					if (used > 1500000000L)
					{
						problem = "JS heap high: " + (used / 1048576) + " MB";
					}
				}
				catch (Exception ex)
				{
					string m = ex.Message ?? "";
					if (m.IndexOf("crash", StringComparison.OrdinalIgnoreCase) >= 0 || m.IndexOf("out of memory", StringComparison.OrdinalIgnoreCase) >= 0 || m.IndexOf("timed out receiving message from renderer", StringComparison.OrdinalIgnoreCase) >= 0 || m.IndexOf("frame detached", StringComparison.OrdinalIgnoreCase) >= 0 || m.IndexOf("disconnected", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						problem = m.Split((char)10)[0];
					}
				}
			}
			if (problem == null)
			{
				return;
			}
			string target = !string.IsNullOrEmpty(_lastGoodUrl) ? _lastGoodUrl : "https://www.facebook.com/";
			Commom.Log("Chrome tab problem (" + problem + ") -> reloading " + target);
			ChromeDriver_0.Navigate().GoToUrl(target);
			Thread.Sleep(3000);
		}
		catch (Exception ex2)
		{
			Commom.Log("RecoverCrashedTab failed: " + ex2.Message);
		}
	}

	public int method_125(bool bool_9 = false)
	{
		int int_ = 0;
		RecoverCrashedTab();
		F32C1090(bool_9, ref int_);
		if (int_ == 0)
		{
			switch (CA294803)
			{
			case FE33ED1C.const_1:
				int_ = -2;
				break;
			case FE33ED1C.DDA575B2:
			{
				string string_ = "https://www.facebook.com/";
				if (C5034B95.smethod_0("configInteractGeneral").method_2("typeBrowserLogin") == 0)
				{
					string_ = "https://m.facebook.com/";
				}
				else if (C5034B95.smethod_0("configInteractGeneral").method_2("typeBrowserLogin") == 2)
				{
					string_ = "https://mbasic.facebook.com";
				}
				string text = method_127(-1, string_);
				if (text == "1")
				{
					CA294803 = FE33ED1C.AC3A1601;
					int_ = 1;
				}
				else
				{
					int_ = 2;
				}
				break;
			}
			case FE33ED1C.C2301331:
				int_ = -1;
				break;
			case FE33ED1C.CDBBFE27:
				int_ = -3;
				break;
			}
		}
		return int_;
	}

	public string method_126()
	{
		string text = method_15(0.0, new List<string> { "[role=\"dialog\"] [data-ad-rendering-role=\"story_message\"]", "[role=\"dialog\"] [data-ad-preview=\"message\"]", "[style*=\"max-width:\"] [dir=\"auto\"] [style*=\"-webkit-box-orient\"]" });
		if (text == "")
		{
			text = "//*[@aria-label=\"See Owner Profile\"]/ancestor::div[3]/following-sibling::div[1]//*[@dir=\"auto\"]";
		}
		switch (text)
		{
		default:
			return "";
		case "[role=\"dialog\"] [data-ad-rendering-role=\"story_message\"]":
		case "[role=\"dialog\"] [data-ad-preview=\"message\"]":
		case "[style*=\"max-width:\"] [dir=\"auto\"] [style*=\"-webkit-box-orient\"]":
		case "//*[@aria-label=\"See Owner Profile\"]/ancestor::div[3]/following-sibling::div[1]//*[@dir=\"auto\"]":
			if (D7A424AE("//*[@aria-label=\"See Owner Profile\"]/ancestor::div[3]/following-sibling::div[1]//*[@dir=\"auto\"]//*[text()=\"See more\"]"))
			{
				method_18("//*[@aria-label=\"See Owner Profile\"]/ancestor::div[3]/following-sibling::div[1]//*[@dir=\"auto\"]//*[text()=\"See more\"]");
				F8091028(2.0);
				string text2 = method_6(text);
				if (text2.EndsWith("See less", StringComparison.OrdinalIgnoreCase))
				{
					text2 = Regex.Replace(text2, "See less", "", RegexOptions.IgnoreCase);
				}
				return text2;
			}
			return method_6(text);
		}
	}

	public bool SubmitFacebookLoginForm()
	{
		try
		{
			try
			{
				string[] passSelectors = new string[] { "[name='pass']", "#pass", "input[type='password']", "#m_login_password" };
				foreach (var sel in passSelectors)
				{
					if (D7A424AE(sel))
					{
						F217FA96(sel);
						break;
					}
				}
			}
			catch { }

			F8091028(0.3);

			string script = @"
				try {
					function triggerEvents(el) {
						if (!el) return false;
						el.focus();
						['mouseover', 'mouseenter', 'mousedown', 'mouseup', 'click'].forEach(function(evtName) {
							var evt = new MouseEvent(evtName, { bubbles: true, cancelable: true, view: window });
							el.dispatchEvent(evt);
						});
						if (typeof el.click === 'function') {
							el.click();
						}
						return true;
					}

					var sels = [
						'button[name=\'login\']',
						'#loginbutton',
						'[name=\'login\']',
						'button[type=\'submit\']',
						'[data-testid=\'royal_login_button\']',
						'#m_login_button',
						'input[type=\'submit\']',
						'[aria-label=\'Đăng nhập\']',
						'[aria-label=\'Log In\']',
						'[aria-label=\'Log in\']'
					];
					for (var i = 0; i < sels.length; i++) {
						var btn = document.querySelector(sels[i]);
						if (btn && (btn.offsetWidth > 0 || btn.offsetHeight > 0 || btn.getClientRects().length > 0)) {
							triggerEvents(btn);
							return 'clicked_selector';
						}
					}

					var allBtns = document.querySelectorAll('button, div[role=\'button\'], input[type=\'submit\'], a[role=\'button\']');
					for (var j = 0; j < allBtns.length; j++) {
						var b = allBtns[j];
						var t = (b.innerText || b.value || b.getAttribute('aria-label') || '').trim().toLowerCase();
						if (t === 'đăng nhập' || t === 'log in' || t === 'login') {
							triggerEvents(b);
							return 'clicked_text';
						}
					}

					var p = document.querySelector('input[type=\'password\'], [name=\'pass\']');
					if (p && p.form) {
						p.form.submit();
						return 'submitted_form';
					}
					return 'none';
				} catch(e) {
					return 'error: ' + e.message;
				}
			";
			string res = method_14(script);
			return res != "none" && !res.StartsWith("error");
		}
		catch
		{
			return false;
		}
	}

	public bool WaitForCaptchaAndContinue(string captchaType = "FunCaptcha", int timeoutSeconds = 90)
	{
		try
		{
			OnStatusUpdate?.Invoke("Phát hiện " + captchaType + ", đang chờ giải...");
			int startWait = Environment.TickCount;
			while (!CD930D04() && !E184CD03() && (Environment.TickCount - startWait < timeoutSeconds * 1000))
			{
				if (!string.IsNullOrEmpty(FB94939A()) || (method_40().Contains("c_user=") && method_40().Contains("xs=")))
				{
					return true;
				}

				if (D7A424AE("input[name='approvals_code']") || 
					D7A424AE("input[autocomplete='one-time-code']") || 
					D7A424AE("input[data-bloks-name=\"bk.components.TextInput\"]"))
				{
					return true;
				}

				bool stillHasCaptcha = D7A424AE("#arkose-captcha") || 
									   D7A424AE("iframe[src*='arkoselabs']") || 
									   D7A424AE("iframe[src*='funcaptcha']") || 
									   D7A424AE("#captcha-recaptcha") || 
									   D7A424AE("iframe[src*='recaptcha']") ||
									   D7A424AE("#captcha_response") ||
									   D7A424AE("[src*=\"facebook.com/captcha/tfbimage\"]");

				if (!stillHasCaptcha)
				{
					F8091028(2.0);
					return true;
				}

				method_14("try { var btn = document.querySelector('button[type=\"submit\"], button[id=\"checkpointSubmitButton\"], [role=\"button\"][tabindex=\"0\"]'); if(btn && !btn.disabled && (btn.innerText.indexOf('Tiếp tục') >= 0 || btn.innerText.indexOf('Continue') >= 0 || btn.innerText.indexOf('Xác nhận') >= 0)) btn.click(); } catch(e){}");

				int elapsed = (Environment.TickCount - startWait) / 1000;
				int rem = timeoutSeconds - elapsed;
				if (rem >= 0 && (rem % 5 == 0 || rem == timeoutSeconds - 1))
				{
					OnStatusUpdate?.Invoke("Chờ giải " + captchaType + " (" + rem + "s)...");
				}

				F8091028(2.0);
			}
		}
		catch { }
		return false;
	}

	public bool TryLoginFacebook(string username, string password)
	{
		try
		{
			method_14("try { document.querySelectorAll('[data-cookiebanner=\"accept_button\"], [data-testid=\"cookie-policy-manage-dialog-accept-button\"], [name=\"primary_consent_button\"]').forEach(e => e.click()); } catch(e){}");

			string[] emailSelectors = new string[] { "[name='email']", "#email", "#m_login_email", "input[type='email']", "input[autocomplete='username']", "input[name='email']" };
			string[] passSelectors = new string[] { "[name='pass']", "#pass", "#m_login_password", "input[type='password']", "input[name='pass']" };

			string foundEmail = "";
			foreach (var s in emailSelectors)
			{
				if (D7A424AE(s)) { foundEmail = s; break; }
			}

			string foundPass = "";
			foreach (var s in passSelectors)
			{
				if (D7A424AE(s)) { foundPass = s; break; }
			}

			if (foundEmail != "" && foundPass != "")
			{
				string initialUrl = GetURL();

				EB2B3FB0(foundEmail);
				method_28(foundEmail, username, 0.05);
				F8091028(0.3);

				EB2B3FB0(foundPass);
				method_28(foundPass, password, 0.05);
				F8091028(0.5);

				method_14($"try {{ var e = {A7B8E3A5(foundEmail)}; if (e && (!e.value || e.value.length === 0)) {{ e.value = '{username}'; e.dispatchEvent(new Event('input', {{bubbles:true}})); e.dispatchEvent(new Event('change', {{bubbles:true}})); }} var p = {A7B8E3A5(foundPass)}; if (p && (!p.value || p.value.length === 0)) {{ p.value = '{password}'; p.dispatchEvent(new Event('input', {{bubbles:true}})); p.dispatchEvent(new Event('change', {{bubbles:true}})); }} }} catch(ex){{}}");
				F8091028(0.5);

				SubmitFacebookLoginForm();
				F8091028(1.5);

				if (GetURL() == initialUrl && method_5(foundPass) != "")
				{
					SubmitFacebookLoginForm();
					F8091028(1.5);
				}

				return true;
			}
		}
		catch { }
		return false;
	}

	public string method_127(int int_4 = -1, string string_10 = "https://mobile.facebook.com")
	{
		bool flag = C5034B95.smethod_0("configInteractGeneral").method_2("typeBrowserLogin") == 3;
		string f9B9EB1F = string_2;
		if (int_4 == -1)
		{
			int_4 = C5034B95.smethod_0("configInteractGeneral").method_2("typeLogin");
		}
		if (!bool_8)
		{
			string result = "";
			switch (int_4)
			{
			case 0:
				if (string_2.Trim() == "" || D8B3A7B5.Trim() == "")
				{
					if (string_2.Trim() == "")
					{
						result = Language.GetValue("Không ti\u0300m thâ\u0301y UID!");
					}
					else if (D8B3A7B5.Trim() == "")
					{
						result = Language.GetValue("Không ti\u0300m thâ\u0301y Pass!");
					}
					return result;
				}
				f9B9EB1F = string_2;
				break;
			case 1:
				if (F9B9EB1F.Trim() == "" || D8B3A7B5.Trim() == "")
				{
					if (F9B9EB1F.Trim() == "")
					{
						result = Language.GetValue("Không ti\u0300m thâ\u0301y Email!");
					}
					else if (D8B3A7B5.Trim() == "")
					{
						result = Language.GetValue("Không ti\u0300m thâ\u0301y Pass!");
					}
					return result;
				}
				f9B9EB1F = F9B9EB1F;
				break;
			case 2:
			case 3:
				if (string_4.Trim() == "")
				{
					return Language.GetValue("Không ti\u0300m thâ\u0301y Cookie!");
				}
				method_12(string_10);
				method_39(string_4);
				method_13();
				return FE31BD92().ToString();
			}
		}
		bool flag2 = C5034B95.smethod_0("configInteractGeneral").method_3("ckbDontSaveBrowser");
		string text = GetURL();
		if (text.Contains("1501092823525282") || text.Contains("828281030927956") || (text.Contains("facebook.com/nt/screen/?params=") && text.Contains("checkpoint")))
		{
			return "2";
		}
		bool flag3 = false;
		int tickCount = Environment.TickCount;
		int num = 120;
		try
		{
			if (method_61() != method_61(string_10))
			{
				method_12(string_10);
			}
			while (true)
			{
				IL_2143:
				if (!D7A424AE("[name='email']") || !D7A424AE("[name='pass']") || !D7A424AE("[name='login'],#loginbutton,div[role=\"button\"]:not([aria-label])") || D7A424AE("[data-cookiebanner=\"accept_button\"]"))
				{
					if (GetURL().Contains("facebook.com/user_cookie_prompt"))
					{
						method_12("https://mobile.facebook.com/");
					}
					if (D7A424AE("[name=\"accept_only_essential\"][value=\"0\"]"))
					{
						method_18("[name=\"accept_only_essential\"][value=\"0\"]");
					}
					method_14("document.querySelector('[name=\"primary_consent_button\"]').click()");
					method_14("document.querySelector('[data-cookiebanner=\"accept_button\"]').click()");
					method_14("document.querySelectorAll('[data-testid=\"cookie-policy-manage-dialog-accept-button\"]')[1].click()");
					if (!D7A424AE("[name=\"pass\"]"))
					{
						method_12(string_10.TrimEnd('/') + "/login", FC3A841F: true);
						method_14("document.querySelector('[data-cookiebanner=\"accept_button\"]').click()");
						method_14("document.querySelectorAll('[data-testid=\"cookie-policy-manage-dialog-accept-button\"]')[1].click()");
					}
				}
				if (method_61() == 1)
				{
					if (method_16(0, new string[2] { "[data-userid] [name=\"login\"]", "[data-userid]" }) && D7A424AE("[role=\"dialog\"] [name=\"pass\"]", 5.0))
					{
						F8091028(1.0);
						method_28("[role=\"dialog\"] [name=\"pass\"]", D8B3A7B5, 0.1);
						F8091028(1.0);
						method_21("[role=\"dialog\"] [name=\"login\"]");
					}
				}
				else if (!D7A424AE("[name='email']") || !D7A424AE("[name='pass']") || !D7A424AE("[name='login']"))
				{
					if (method_16(0, new string[2] { "[data-sigil=\"login_profile_form\"] div[role=\"button\"]", "[action*=\"/login/device-based/\"] [type=\"submit\"]" }))
					{
						if (method_15(5.0, new List<string> { "[name=\"pass\"]", "#approvals_code" }) == "[name=\"pass\"]")
						{
							F8091028(1.0);
							method_28("[name=\"pass\"]", D8B3A7B5, 0.1);
							F8091028(1.0);
							F217FA96("[name=\"pass\"]");
						}
					}
					else if (method_61() > 1 && D7A424AE("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]", 4.0))
					{
						method_18("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]");
					}
				}
				if (!flag3)
				{
					flag3 = TryLoginFacebook(f9B9EB1F, D8B3A7B5);
				}
				if (!flag3 && D7A424AE("[name='email']") && D7A424AE("[name='pass']") && D7A424AE("[name='login'],#loginbutton,div[role=\"button\"]:not([aria-label])"))
				{
					flag3 = true;
					string text2 = GetURL();
					EB2B3FB0("[name='email']");
					method_28("[name='email']", f9B9EB1F, 0.1);
					F8091028(1.0);
					EB2B3FB0("[name='pass']");
					method_28("[name='pass']", D8B3A7B5, 0.1);
					F8091028(1.0);
					SubmitFacebookLoginForm();
					F8091028(2.0);
					for (int i = 0; i < 10; i++)
					{
						if (GetURL() != text2)
						{
							break;
						}
						if (method_5("[name=\"pass\"]") == "")
						{
							break;
						}
						F8091028(2.0);
					}
				}
				int num2 = 0;
				int num3 = 5;
				int num4 = 0;
				int num5 = 2;
				int num6 = 0;
				int num7 = 2;
				int num8 = 0;
				for (; !CD930D04() && !E184CD03() && Environment.TickCount - tickCount < num * 1000; F8091028(2.0))
				{
					if (!string.IsNullOrEmpty(FB94939A()) || (method_40().Contains("c_user=") && method_40().Contains("xs=")))
					{
						return "1";
					}
					string text3 = method_15(0.0, new List<string>
					{
						"[name=\"login\"],[name=\"email\"],[name=\"pass\"]", "#loginbutton", "[name=\"approvals_code\"]", "[name=\"verification_method\"]", "#checkpointSubmitButton", "#qf_skip_dialog_skip_link", "#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]", "[name=\"n\"]", "[name=\"reset_action\"]", "#checkpointBottomBar",
						"[name=\"primary_consent_button\"]", "#identify_search_text_input", "[action*=\"/login/device-based/update-nonce/\"]", "[href^=\"/a/nux/wizard/nav.php\"]", "[data-testid=\"yes_continue_button\"]", "[action^=\"/login/account_recovery/name_search/\"]", "[action^=\"/ajax/recover/initiate/?recover_method=send_email&selected_cuid\"]", "[src*=\"facebook.com/captcha/tfbimage\"]", "[data-utime] .timestampContent", "[aria-label=\"Use another profile\"]"
					});
					string text4 = text3;
					string text5 = text4;
					uint num9 = AFAE75A0.smethod_0(text5);
					if (num9 <= 2023020616)
					{
						switch (num9)
						{
						case 274197922u:
							if (text5 == "[action*=\"/login/device-based/update-nonce/\"]")
							{
								method_18("[action*=\"/login/device-based/update-nonce/\"] [type=\"submit\"]");
								continue;
							}
							break;
						case 14632705u:
							if (!(text5 == "[action^=\"/ajax/recover/initiate/?recover_method=send_email&selected_cuid\"]"))
							{
								break;
							}
							return "5";
						case 1047558992u:
							if (!(text5 == "#checkpointBottomBar"))
							{
								break;
							}
							if (num6 <= 1)
							{
								if (!(method_15(0.0, new List<string> { "[name=\"verification_method\"]", "[name=\"submit[Yes]\"]", "[name=\"send_code\"]", "#captcha_response", "[href=\"https://www.facebook.com/communitystandards/\"]" }) != "") && !Commom.smethod_89(AFACE5B4(), new List<string> { "/checkpoint/dyi", "https://www.facebook.com/communitystandards/", "help/121104481304395", "checkpoint/828281030927956" }))
								{
									text3 = method_15(0.0, new List<string> { "button#checkpointSubmitButton", "#checkpointSubmitButton [type=\"submit\"]" });
									if (num8 < 10)
									{
										if (D7A424AE("[value=\"dont_save\"]") && flag2)
										{
											method_18("[value=\"dont_save\"]");
										}
										num8++;
										if (text3 == "button#checkpointSubmitButton")
										{
											method_18(text3);
										}
										else
										{
											method_16(0, new string[3] { "#checkpointSubmitButton [type=\"submit\"]", "[name=\"submit[Get Started]\"]", "#checkpointBottomBar [name=\"submit[Continue]\"]" });
											F8091028(2.0);
											method_33("#hcs_prog_o>#hcs_prog_i[style]", 60);
										}
										F8091028(1.0);
										continue;
									}
									return "2";
								}
								return "2";
							}
							return "6";
						case 657175336u:
							if (!(text5 == "[src*=\"facebook.com/captcha/tfbimage\"]"))
							{
								break;
							}
							if (!GetURL().Contains("facebook.com/checkpoint/1501092823525282/") && !GetURL().Contains("checkpoint/828281030927956"))
							{
								string string_11 = "input[type^=\"text\"]";
								if (method_5(string_11) != "")
								{
									method_13();
									continue;
								}
								int num11 = C5034B95.smethod_0("configCheckpoint").method_2("typeCaptcha");
								string text8 = C5034B95.smethod_0("configCheckpoint").BDB80B23("txtCaptcha_" + num11);
								if (!(text8 == "") || DB81C53D.smethod_2(C5034B95.smethod_0("configCheckpoint").BDB80B23("txtCaptcha_4")))
								{
									string value = Regex.Match(AFACE5B4(), "src=\"(https://(?:[a-z]+)\\.facebook\\.com/captcha/tfbimage.*?)\"").Groups[1].Value;
									if (!(value == ""))
									{
										string text9 = Commom.A794F28D(method_40(), value);
										if (text9 == "")
										{
											method_13();
											continue;
										}
										string text10 = GClass2.smethod_1(num11, text8, text9);
										if (text10 == "")
										{
											method_13();
											continue;
										}
										method_22(string_11, text10);
										F8091028(1.0);
										method_62();
										method_16(0, new string[2] { "[role=\"button\"]>[role=\"none\"]", "[role=\"button\"]>[style*=\"justify-content\"]" });
										F8091028(3.0);
										method_64(() => !D7A424AE("[aria-label$=\"...\"]") || method_63(0), 30);
										continue;
									}
									return "captcha";
								}
								bool resolvedImg = WaitForCaptchaAndContinue("Captcha hình ảnh", 60);
								if (resolvedImg)
								{
									continue;
								}
								return "captcha";
							}
							return "2";
						case 426848336u:
							if (!(text5 == "#checkpointSubmitButton"))
							{
								break;
							}
							if (D7A424AE("[name=\"checkpointU2Fauth\"]"))
							{
								method_12("https://www.facebook.com/checkpoint/?next&no_fido=true");
								continue;
							}
							if (!(method_15(0.0, new List<string> { "#SupportFormRow\\\\.382907505152522", "[href=\"/help/117450615006715\"]" }) != ""))
							{
								num2++;
								if (num2 < num3)
								{
									if (D7A424AE("[value=\"dont_save\"]") && flag2)
									{
										method_18("[value=\"dont_save\"]");
									}
									string text7 = "";
									if (D7A424AE("[name=\"password_new\"]"))
									{
										text7 = Commom.smethod_77();
										method_22("[name=\"password_new\"]", text7);
										F8091028(1.0);
										method_22("[name=\"password_confirm\"]", text7);
										F8091028(1.0);
									}
									if (D7A424AE("[name=\"submit[Confirm identity another way]\"]"))
									{
										method_18("[name=\"submit[Confirm identity another way]\"]");
									}
									else if (D7A424AE("#checkpointSubmitButton>input"))
									{
										method_21("#checkpointSubmitButton>input");
									}
									else if (D7A424AE("button[name=\"submit[Done]\"]"))
									{
										method_21("button[name=\"submit[Done]\"]");
									}
									else if (D7A424AE("button[name=\"submit[Delete]\"]"))
									{
										method_21("button[name=\"submit[Delete]\"]");
									}
									else if (D7A424AE("#checkpointSubmitButton>button"))
									{
										if (!D7A424AE("[action=\"/login/checkpoint/\"]") || !D7A424AE("[name=\"send_code\"]"))
										{
										}
										method_21("#checkpointSubmitButton>button");
										F8091028(2.0);
										method_33("#checkpointSubmitButton>button [role=\"progressbar\"]", 30);
									}
									else
									{
										if (D7A424AE("button[name=\"submit[This was me]\"]"))
										{
											num2--;
											num4++;
											if (num4 <= num5)
											{
												method_18("button[name=\"submit[This was me]\"]");
											}
											else
											{
												method_18("button[name=\"submit[This wasn't me]\"]");
											}
										}
										else
										{
											method_21("#checkpointSubmitButton");
										}
										F8091028(2.0);
										method_33("#checkpointSubmitButton[disabled]", 30);
									}
									F8091028(1.0);
									if (!GetURL().Contains("facebook.com/secured_action/block/") && text7 != "")
									{
										fMain.fMain_0.F0A81525(string_1, "pass", int_1, "cPassword", text7);
										C234EEAA = text7;
									}
									continue;
								}
								return "2";
							}
							return "2";
						case 1563265681u:
							if (text5 == "#qf_skip_dialog_skip_link")
							{
								if (!E11EB838("#qf_skip_dialog_skip_link"))
								{
									method_14("document.getElementById('qf_skip_dialog_skip_link').click()");
								}
								F8091028(2.0);
								continue;
							}
							break;
						case 1060476925u:
							if (!(text5 == "[name=\"n\"]"))
							{
								break;
							}
							return "5";
						case 2023020616u:
							if (!(text5 == "#identify_search_text_input"))
							{
								break;
							}
							goto IL_20d1;
						case 1971552943u:
							if (text5 == "[name=\"primary_consent_button\"]")
							{
								int num10 = method_30("[name=\"primary_consent_button\"]");
								method_18("[name=\"primary_consent_button\"]|" + (num10 - 1));
								continue;
							}
							break;
						case 1679731735u:
							if (text5 == "[data-utime] .timestampContent")
							{
								string text6 = method_6(".uiInterstitialContent>p:has([data-utime] .timestampContent)");
								if (!(text6 != ""))
								{
									continue;
								}
								return text6;
							}
							break;
						}
					}
					else if (num9 <= 2739289613u)
					{
						if (num9 <= 2427656247u)
						{
							switch (num9)
							{
							case 2427656247u:
								if (!(text5 == "[name=\"approvals_code\"]"))
								{
									break;
								}
								if (!(string_3 == ""))
								{
									if (num6 < num7)
									{
										if (flag)
										{
											method_12(GetURL().Replace("www.face", "m.face"));
											for (int j = 0; j < 10; j++)
											{
												if (D7A424AE("[name=\"approvals_code\"]"))
												{
													break;
												}
												if (CD930D04())
												{
													break;
												}
												if (E184CD03())
												{
													break;
												}
												F8091028(1.0);
											}
										}
										string text11 = Commom.smethod_62(string_3.Replace(" ", "").Replace("\n", "").Trim());
										if (!(text11 == ""))
										{
											num6++;
											EB2B3FB0("[name='approvals_code']");
											method_22("[name='approvals_code']", text11);
											F8091028(1.0);
											F217FA96("[name='approvals_code']");
											F8091028(1.0);
											continue;
										}
										return "6";
									}
									return "6";
								}
								return "3";
							case 2077551060u:
								if (text5 == "[action^=\"/login/account_recovery/name_search/\"]")
								{
									method_22(text3 + " [name=\"pass\"]", D8B3A7B5);
									F8091028(1.0);
									method_18("[data-testid=\"conf_login_button\"]");
									continue;
								}
								break;
							}
						}
						else if (num9 != 2433247304u)
						{
							if (num9 != 2617566843u)
							{
								if (num9 == 2739289613u && text5 == "[name=\"reset_action\"]")
								{
									goto IL_120a;
								}
							}
							else if (text5 == "[href^=\"/a/nux/wizard/nav.php\"]")
							{
								method_18(text3);
								F8091028(2.0);
								continue;
							}
						}
						else if (text5 == "#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]")
						{
							method_18("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]");
							F8091028(2.0);
							continue;
						}
					}
					else if (num9 <= 3098163882u)
					{
						if (num9 != 2833087881u)
						{
							if (num9 == 3098163882u && text5 == "[name=\"verification_method\"]")
							{
								return "2";
							}
						}
						else if (text5 == "[name=\"login\"],[name=\"email\"],[name=\"pass\"]")
						{
							goto IL_120a;
						}
					}
					else
					{
						switch (num9)
						{
						case 4094933479u:
						{
							if (!(text5 == "#loginbutton"))
							{
								break;
							}
							string text12 = GetURL();
							if (D7A424AE("[name='email']"))
							{
								EB2B3FB0("[name='email']");
								method_28("[name='email']", f9B9EB1F, 0.1);
								F8091028(1.0);
							}
							if (D7A424AE("[name='pass']"))
							{
								EB2B3FB0("[name='pass']");
								method_28("[name='pass']", D8B3A7B5, 0.1);
								F8091028(1.0);
							}
							SubmitFacebookLoginForm();
							F8091028(2.0);
							for (int k = 0; k < 10; k++)
							{
								if (GetURL() != text12)
								{
									break;
								}
								if (method_5("[name=\"pass\"]") == "")
								{
									break;
								}
								if (CD930D04())
								{
									break;
								}
								if (E184CD03())
								{
									break;
								}
								F8091028(2.0);
							}
							continue;
						}
						case 4081019825u:
							if (text5 == "[aria-label=\"Use another profile\"]")
							{
								method_18(text3);
								continue;
							}
							break;
						case 3529631106u:
							if (text5 == "[data-testid=\"yes_continue_button\"]")
							{
								method_18(text3);
								continue;
							}
							break;
						}
					}
					goto IL_1710;
					IL_20d1:
					method_12("https://www.facebook.com/login");
					F8091028(1.0);
					string_10 = "https://www.facebook.com";
					goto IL_2143;
					IL_120a:
					if (!GetURL().Contains("facebook.com/auth_platform/"))
					{
						if (num6 == 0 && num8 == 0)
						{
							if (!flag3 || GetURL().Contains("facebook.com/login/web/?email="))
							{
								flag3 = true;
								method_62();
								if (D7A424AE("[name='email']"))
								{
									EB2B3FB0("[name='email']");
									method_28("[name='email']", f9B9EB1F, 0.1);
									F8091028(1.0);
								}
								if (D7A424AE("[name='pass']"))
								{
									EB2B3FB0("[name='pass']");
									method_28("[name='pass']", D8B3A7B5, 0.1);
									F8091028(1.0);
								}
								SubmitFacebookLoginForm();
								F8091028(2.0);
								for (int l = 0; l < 10; l++)
								{
									if (method_63(0))
									{
										break;
									}
									if (method_5("[name=\"pass\"]") == "")
									{
										break;
									}
									if (D7A424AE("[href*=\"/login/identify/\"]"))
									{
										break;
									}
									F8091028(2.0);
								}
								continue;
							}
							string text13 = "";
							switch (method_61())
							{
							case 2:
							case 3:
								text13 = method_14("var out='';var x=document.querySelector('#login_error');if(x!=null) out=x.innerText;return out;").ToString();
								break;
							case 1:
								text13 = method_6("#error_box").Replace("\r\n", "\n");
								text13 = ((text13.Split(new string[1] { "\n" }, StringSplitOptions.RemoveEmptyEntries).Count() > 1) ? text13.Split(new string[1] { "\n" }, StringSplitOptions.RemoveEmptyEntries)[1].Trim() : text13);
								break;
							}
							if (text13 != "")
							{
								return text13;
							}
							if (D7A424AE("[href*=\"/login/identify/\"]"))
							{
								return "4";
							}
							if (D7A424AE("#account_recovery_initiate_view_label"))
							{
								return "5";
							}
							if (method_61() == 1 || method_61() == 3)
							{
								if (D7A424AE("[name=\"email\"]") && method_5("[name=\"email\"]") == "")
								{
									return "4";
								}
								if (D7A424AE("[name=\"pass\"]") && method_5("[name=\"pass\"]") == "")
								{
									return "5";
								}
							}
						}
						else
						{
							if (!string.IsNullOrEmpty(FB94939A()) || method_40().Contains("c_user="))
							{
								return "1";
							}
							if (method_5("[name=\"email\"]") == "")
							{
								if (C8825826())
								{
									return "1";
								}
								return "0";
							}
							if (D7A424AE("#checkpointButtonGotoNewsFeed"))
							{
								method_18("#checkpointButtonGotoNewsFeed");
							}
						}
						continue;
					}
					goto IL_1710;
					IL_1710:
					text = GetURL();
					if (text.Contains("?rcs="))
					{
						if (D7A424AE("[aria-label=\"Remove profiles from this browser\"]") && D7A424AE("[aria-label=\"Continue\"]") && D7A424AE("[aria-label=\"Use another profile\"]"))
						{
							method_18("[aria-label=\"Continue\"]");
							continue;
						}
						text += "&locale=en_US";
						method_12(text);
						continue;
					}
					if (!text.Contains("facebook.com/secured_action/block/"))
					{
						if (!text.Contains("checkpoint/disabled"))
						{
							if (text.Contains("facebook.com/checkpoint/465803052217681"))
							{
								if (method_61() == 1)
								{
									method_53();
									bool flag4 = method_128();
									method_54();
									if (flag4)
									{
										continue;
									}
									return "2";
								}
								return "2";
							}
							if (text.Contains("facebook.com/checkpoint/588324129567771"))
							{
								if (method_61() == 1)
								{
									method_53();
									bool flag5 = method_130();
									method_54();
									if (flag5)
									{
										continue;
									}
									return "2";
								}
								return "2";
							}
							if (text.Contains("facebook.com/two_step_verification/two_factor/"))
							{
								string text14 = "input[type=\"text\"]";
								if (D7A424AE(text14))
								{
									if (string_3 == "")
									{
										return "3";
									}
									if (num6 >= num7)
									{
										return "6";
									}
									string text15 = Commom.smethod_62(string_3.Replace(" ", "").Replace("\n", "").Trim());
									if (text15 == "")
									{
										return "6";
									}
									num6++;
									method_29(text14);
									method_22(text14, text15);
									F8091028(1.0);
									F217FA96(text14);
									F8091028(3.0);
									method_33("svg[aria-label$=\"...\"]", 30);
								}
								else if (D7A424AE("[role=\"dialog\"]"))
								{
									method_19("//label[not(.//*[contains(text(),\"*\")])]//input[@type=\"radio\"][@aria-checked=\"false\"]");
									F8091028(1.0);
									method_19("[role=\"dialog\"] [role=\"button\"]|" + (method_30("[role=\"dialog\"] [role=\"button\"]") - 1));
								}
								else
								{
									method_19("[role=\"button\"]");
								}
								continue;
							}
							if (text.Contains("facebook.com/auth_platform/"))
							{
								if (text.Contains("login_with_third_party"))
								{
									try
									{
										method_12("https://mbasic.facebook.com/login/checkpoint/");
										F8091028(2.0);
										text = GetURL();
										if (!text.Contains("login_with_third_party"))
										{
											continue;
										}
									}
									catch { }
								}
								if (method_61() == 1)
								{
									method_53();
									bool flag6 = method_129();
									method_54();
									if (flag6)
									{
										tickCount = Environment.TickCount;
										continue;
									}
									return "2";
								}
								return "2";
							}
							if (text.Contains("facebook.com/two_factor/remember_browser/"))
							{
								if (D7A424AE("[role=\"dialog\"] [role=\"button\"][aria-label=\"[object Object]\"]"))
								{
									method_19("[role=\"dialog\"] [role=\"button\"][aria-label=\"[object Object]\"]");
									F8091028(2.0);
								}
								else if (D7A424AE("[role=\"dialog\"] [aria-label]"))
								{
									method_18("[role=\"dialog\"] [role=\"button\"]");
									F8091028(2.0);
								}
								else
								{
									method_14("HTMLInputElement.prototype.click = function() { if(this.type != 'file') HTMLElement.prototype.click.call(this); };");
									method_19("div[role=\"button\"]|" + (method_30("div[role=\"button\"]") - 2));
								}
								continue;
							}
							if (!text.Contains("facebook.com/checkpoint/1501092823525282/") && !text.Contains("checkpoint/828281030927956"))
							{
								if (text.Contains("facebook.com/user_cookie_prompt"))
								{
									method_12("https://mobile.facebook.com/");
									continue;
								}
								if (text.Contains("facebook.com/two_step_verification/authentication/"))
								{
									if (method_61(text) == 2)
									{
										string text16 = "input[data-bloks-name=\"bk.components.TextInput\"]";
										if (D7A424AE(text16))
										{
											if (string_3 == "")
											{
												return "3";
											}
											if (num6 >= num7)
											{
												return "6";
											}
											string text17 = Commom.smethod_62(string_3.Replace(" ", "").Replace("\n", "").Trim());
											if (text17 == "")
											{
												return "6";
											}
											num6++;
											method_29(text16);
											method_22(text16, text17);
											F8091028(1.0);
											method_18("[role=\"button\"]>[style*=\"justify-content\"]");
											F8091028(3.0);
											method_33("[aria-label$=\"...\"]", 30);
										}
										else
										{
											method_12("https://m.facebook.com/");
											flag3 = false;
										}
									}
									else
									{
										string text18 = method_15(0.0, new List<string> { "#arkose-captcha", "#captcha-recaptcha" });
										bool isArkose = (text18 == "#arkose-captcha" || D7A424AE("iframe[src*='arkoselabs']") || D7A424AE("iframe[src*='funcaptcha']"));
										bool isRecaptcha = (text18 == "#captcha-recaptcha" || D7A424AE("iframe[src*='recaptcha']"));

										if (isArkose || isRecaptcha)
										{
											string capName = isArkose ? "FunCaptcha" : "ReCaptcha";
											bool resolved = WaitForCaptchaAndContinue(capName, 120);
											if (!resolved)
											{
												if (isArkose)
												{
													return "funcaptcha";
												}
												return "recaptcha";
											}
										}
										string otpSelector = "";
										if (D7A424AE("input[name='approvals_code']")) otpSelector = "input[name='approvals_code']";
										else if (D7A424AE("input[autocomplete='one-time-code']")) otpSelector = "input[autocomplete='one-time-code']";
										else if (D7A424AE("input[type='text']") && !D7A424AE("#arkose-captcha")) otpSelector = "input[type='text']";

										if (string.IsNullOrEmpty(otpSelector) && !string.IsNullOrEmpty(string_3))
										{
											try
											{
												bool clickedTryAnother = Convert.ToBoolean(method_14(@"
													(() => {
														var els = Array.from(document.querySelectorAll('a, button, div[role=""button""], span'));
														for (var el of els) {
															var t = (el.innerText || el.getAttribute('aria-label') || '').toLowerCase().trim();
															if (t === 'thử cách khác' || t === 'try another way' || t === 'need another way to authenticate?' || t.includes('cách khác') || t.includes('another way')) {
																el.click();
																return true;
															}
														}
														return false;
													})()
												"));
												if (clickedTryAnother)
												{
													F8091028(2.0);
													method_14(@"
														(() => {
															var items = Array.from(document.querySelectorAll('label, div[role=""radio""], div[role=""button""], span'));
															for (var it of items) {
																var t = (it.innerText || '').toLowerCase();
																if (t.includes('ứng dụng xác thực') || t.includes('authentication app') || t.includes('authenticator app')) {
																	it.click();
																	break;
																}
															}
															setTimeout(() => {
																var btns = Array.from(document.querySelectorAll('button, div[role=""button""]'));
																for (var b of btns) {
																	var bt = (b.innerText || b.getAttribute('aria-label') || '').toLowerCase().trim();
																	if (bt === 'tiếp tục' || bt === 'continue') {
																		b.click();
																		break;
																	}
																}
															}, 500);
														})()
													");
													F8091028(2.5);
													if (D7A424AE("input[name='approvals_code']")) otpSelector = "input[name='approvals_code']";
													else if (D7A424AE("input[autocomplete='one-time-code']")) otpSelector = "input[autocomplete='one-time-code']";
												}
											}
											catch { }
										}

										if (otpSelector != "" && !string.IsNullOrEmpty(string_3))
										{
											OnStatusUpdate?.Invoke("Đang tự động nhập mã 2FA...");
											string otpCode = Commom.smethod_62(string_3.Replace(" ", "").Replace("\n", "").Trim());
											if (otpCode != "")
											{
												num6++;
												method_14(@"
													((code) => {
														try {
															var selectors = ['input[name=""approvals_code""]', 'input[id=""approvals_code""]', 'input[autocomplete=""one-time-code""]', 'input[data-bloks-name=""bk.components.TextInput""]', 'input[type=""text""][maxlength=""6""]', 'input[type=""number""][maxlength=""6""]', 'input[maxlength=""6""]', 'input[inputmode=""numeric""]', 'input[name=""code""]', 'input[placeholder*=""code"" i]', 'input[placeholder*=""mã"" i]'];
														for (var s of selectors) {
															var el = document.querySelector(s);
															if (el && el.offsetParent !== null) {
																el.focus();
																var nativeSetter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
																nativeSetter.call(el, code);
																el.dispatchEvent(new Event('input', { bubbles: true }));
																el.dispatchEvent(new Event('change', { bubbles: true }));
																return true;
															}
														}
														var splits = document.querySelectorAll('input[maxlength=""1""], input[data-index]');
														if (splits.length >= 6 && code.length === 6) {
															for (var k = 0; k < 6; k++) {
																splits[k].focus();
																var nativeSetter = Object.getOwnPropertyDescriptor(window.HTMLInputElement.prototype, 'value').set;
																nativeSetter.call(splits[k], code[k]);
																splits[k].dispatchEvent(new Event('input', { bubbles: true }));
																splits[k].dispatchEvent(new Event('change', { bubbles: true }));
															}
															return true;
														}
													} catch(e) {}
													return false;
												})('" + otpCode + @"')
										");
												method_29(otpSelector);
												method_22(otpSelector, otpCode);
												F8091028(1.0);
												if (D7A424AE("button[id='checkpointSubmitButton']")) method_19("button[id='checkpointSubmitButton']");
												else if (D7A424AE("button[name='submit[Continue]']")) method_19("button[name='submit[Continue]']");
												else if (D7A424AE("button[type='submit']")) method_19("button[type='submit']");
												else F217FA96(otpSelector);
												SubmitFacebookLoginForm();
												F8091028(3.0);
											}
										}
									}
									continue;
								}
								if (!method_123(text))
								{
									if (!text.Contains("facebook.com/nt/screen/?params=%7B%22token") && !(method_15(0.0, new List<string> { "[name=\"verification_method\"]", "[name=\"submit[Yes]\"]", "[name=\"send_code\"]", "#captcha_response", "[href=\"https://www.facebook.com/communitystandards/\"]" }) != "") && !Commom.smethod_89(AFACE5B4(), new List<string> { "/checkpoint/dyi", "https://www.facebook.com/communitystandards/", "help/121104481304395" }))
									{
										if (!(method_15(0.0, new List<string> { "[href=\"/help/103873106370583\"]", "[href=\"/help/121104481304395\"]" }) != ""))
										{
											if (!D6BBEDA3())
											{
												if (method_61(text) == 1 && text.Contains(".facebook.com/privacy/consent/"))
												{
													method_120();
												}
												else
												{
													if (method_59())
													{
														continue;
													}
													string text19 = method_14("async function checkCookie(){try{let a=await fetch(\"https://www.facebook.com/me\"),b=\"0|0\";if(a.ok){if(a.url.includes(\"checkpoint\"))b=\"0|1\";else if(a.url.includes(\"com/?refsrc\")||\"https://www.facebook.com/\"==a.url)b=\"0|2\";else{let d=await a.text();if(d.includes(\"/photos/change/profile_picture\"))b=\"1|1\";else{let e=d.match(/\"USER_ID\"\\:\"([0-9]{0,})\"/)[1],f=document.cookie.match(/c_user\\=([0-9]{0,})/)[1];e==f&&(b=\"1|1\")}}}return b}catch{}}var c=await checkCookie(); return c") ?? "";
													if (text19.ToString().StartsWith("0|"))
													{
														return "2";
													}
													if (D7A424AE("[href=\"/\"]") && text.Contains("facebook.com/privacy/consent_framework/prompt/"))
													{
														method_12("https://www.facebook.com/");
														continue;
													}
													if (C8825826())
													{
														return "1";
													}
													if (method_61(text) == 2)
													{
														if (text.StartsWith("https://mobile.facebook.com/zero/policy/optin"))
														{
															F8091028(1.0);
															method_14("document.querySelector('a[data-sigil=\"touchable\"]').click()");
															F8091028(3.0);
															if (D7A424AE("button[data-sigil=\"touchable\"]", 10.0))
															{
																F8091028(1.0);
																method_14("document.querySelector('button[data-sigil=\"touchable\"]').click()");
																F8091028(3.0);
															}
														}
														if (Convert.ToBoolean(method_14("var check='false';var x=document.querySelectorAll('a');for(i=0;i<x.length;i++){if(x[i].href.includes('legal_consent/basic/?consent_step=1')){x[i].click();break;check='true'}} return check")))
														{
															for (int m = 0; m < 5; m++)
															{
																Commom.smethod_52(2.0);
																if (!Convert.ToBoolean(method_14("var check='false';var x=document.querySelectorAll('a');for(i=0;i<x.length;i++){if(x[i].href.includes('legal_consent/basic/?consent_step=1')){x[i].click();break;check='true'}} return check")))
																{
																	break;
																}
															}
															for (int n = 0; n < 5; n++)
															{
																Commom.smethod_52(2.0);
																if (!Convert.ToBoolean(method_14("var check='false';var x=document.querySelectorAll('a');for(i=0;i<x.length;i++){if(x[i].href.includes('consent/basic/log')){x[i].click();break;check='true'}} return check")))
																{
																	break;
																}
															}
															if (D7A424AE("[href=\"/home.php\"]"))
															{
																method_18("[href=\"/home.php\"]");
															}
														}
														if (text.Contains("facebook.com/legal_consent"))
														{
															method_14("document.querySelector('button').click()");
															F8091028(1.0);
															method_14("document.querySelectorAll('button')[1].click()");
															F8091028(1.0);
															method_14("document.querySelector('button').click()");
															F8091028(1.0);
															method_14("document.querySelectorAll('button')[1].click()");
															F8091028(1.0);
														}
														if (text.Contains("facebook.com/si/actor_experience/actor_gateway"))
														{
															method_18("[data-sigil=\"touchable\"]");
															F8091028(1.0);
														}
														if (D7A424AE("button[value=\"OK\"]"))
														{
															method_18("button[value=\"OK\"]");
															F8091028(1.0);
														}
														if (D7A424AE("[data-store-id=\"2\"]>span"))
														{
															method_18("[data-store-id=\"2\"]>span");
															F8091028(1.0);
														}
														if (D7A424AE("[data-nt=\"FB:HEADER_FOOTER_VIEW\"]>div>div>div>span>span"))
														{
															method_18("[data-nt=\"FB:HEADER_FOOTER_VIEW\"]>div>div>div>span>span");
															F8091028(3.0);
														}
													}
													else
													{
														if (!text.StartsWith("https://www.facebook.com/legal_consent"))
														{
															continue;
														}
														for (int num12 = 0; num12 < 5; num12++)
														{
															if (!D7A424AE("button"))
															{
																break;
															}
															method_21("button");
															F8091028(1.0);
														}
													}
												}
												continue;
											}
											return "9";
										}
										return "vhh";
									}
									return "2";
								}
								return "8";
							}
							return "2";
						}
						return "vhh";
					}
					return "21";
				}
				if (!string.IsNullOrEmpty(FB94939A()) || method_40().Contains("c_user=") || C8825826())
				{
					return "1";
				}
				break;
			}
		}
		catch (Exception exception_)
		{
			Commom.smethod_57(this, exception_, "Error Login Uid Pass");
		}
		if (!string.IsNullOrEmpty(FB94939A()) || method_40().Contains("c_user=") || C8825826())
		{
			return "1";
		}
		return "0";
	}

	public bool method_128()
	{
		int num = 0;
		int num2 = 3;
		string text = "";
		bool result = false;
		int tickCount = Environment.TickCount;
		int num3 = 120;
		string text2 = Commom.smethod_50("CmZ1bmN0aW9uIGdldEVtYWlscyh0ZXh0KSB7CiAgICB2YXIgYXJyRW1haWxzID0gdGV4dC5tYXRjaCgvXGJbYS16QS1aMC05Kl0rQFthLXpBLVowLTkqLi1dK1wuW2EtekEtWl17Mix9XGIvZykgfHwgW107CiAgICBpZiAoYXJyRW1haWxzLmxlbmd0aCA9PT0gMCkKICAgICAgICBhcnJFbWFpbHMgPSB0ZXh0Lm1hdGNoKC9cYlthLXpBLVpdXCorKFthLXpBLVowLTkuXyUrLV0rKT9AW0EtWmEtejAtOS4tXStcLltBLVp8YS16XXsyLH1cYi9nKSB8fCBbXTsKICAgIGFyckVtYWlscyA9IGFyckVtYWlscy5maWx0ZXIoKGl0ZW0sIGluZGV4KSA9PiBhcnJFbWFpbHMuaW5kZXhPZihpdGVtKSA9PT0gaW5kZXgpOwogICAgcmV0dXJuIGFyckVtYWlsczsKfQoKCmZ1bmN0aW9uIGNvbXBhcmVFbWFpbHMoZW1haWwsIGFyckVtYWlscykgewogICAgZm9yICh2YXIgaiA9IDA7IGogPCBhcnJFbWFpbHMubGVuZ3RoOyBqKyspIHsKICAgICAgICB2YXIgdGVtcCA9IGFyckVtYWlsc1tqXTsKICAgICAgICBpZiAoZW1haWwuc3Vic3RyaW5nKGVtYWlsLmluZGV4T2YoJ0AnKSAtIDEsIGVtYWlsLmluZGV4T2YoJ0AnKSArIDEpID09PSB0ZW1wLnN1YnN0cmluZyh0ZW1wLmluZGV4T2YoJ0AnKSAtIDEsIHRlbXAuaW5kZXhPZignQCcpICsgMSkpIHsKICAgICAgICAgICAgcmV0dXJuIHRydWU7CiAgICAgICAgfQogICAgfQogICAgcmV0dXJuIGZhbHNlOwp9Ow==");
		while (GetURL().Contains("facebook.com/checkpoint/465803052217681"))
		{
			string text3 = method_15(0.0, new List<string> { "form input[type=\"text\"]", "[role=\"dialog\"] div>label", "[role=\"button\"]>[role=\"none\"]" });
			switch (text3)
			{
			case "form input[type=\"text\"]":
				if (method_5(text3) != "" && !D7A424AE("form div span"))
				{
					break;
				}
				if (!("false" == method_14(text2 + ";var email = \"" + F9B9EB1F.ToLower() + "\"; var isSuccess = false; var arrEmails = getEmails(document.documentElement.innerText); for (var j = 0; j < arrEmails.length; j++) { var temp = arrEmails[j]; if (compareEmails(email, arrEmails)) { isSuccess = true; break; }}; return isSuccess;").ToString().ToLower()))
				{
					F8091028(3.0);
					num++;
					if (num < num2)
					{
						string text4 = FB93BDA4.GetOtpFromMail(1, F9B9EB1F, BFAF968B, EB853E81, B6B71C81, 60, "", text);
						if (!(text4 == "fail"))
						{
							if (text4 == "")
							{
								method_17("span div[role=\"button\"]");
							}
							else if (Commom.smethod_45(text4))
							{
								text = text4;
								if (method_5(text3) != "")
								{
									method_18(text3);
									method_18("//form//input[@type=\"text\"]/parent::*//*[@role=\"button\"]");
								}
								method_22(text3, text4);
								F217FA96(text3);
								result = true;
							}
							break;
						}
						return false;
					}
					return false;
				}
				return false;
			case "[role=\"dialog\"] div>label":
				if (!(F9B9EB1F == ""))
				{
					if (!("false" == method_14(text2 + "; var isSuccess = false; var email = \"" + F9B9EB1F + "\"; var labels = document.querySelectorAll('[role=\"dialog\"] div>label'); for (let i = 0; i < labels.length; i++) { var e = labels[i]; var text = e.innerText; if (!text.includes('@')) continue; var arrEmails = getEmails(text); if (arrEmails.length == 0) continue; for (var j = 0; j < arrEmails.length; j++) { var temp = arrEmails[j]; if (compareEmails(email, arrEmails)) { e.click(); isSuccess = true; break; } } if (isSuccess) break; } return isSuccess;").ToString().ToLower()))
					{
						text = FB93BDA4.GetOtpFromMail(1, F9B9EB1F, BFAF968B, EB853E81, B6B71C81, 0, "", "");
						if (!(text == "fail"))
						{
							method_21("[role=\"dialog\"] [role=\"none\"]>[role=\"none\"]");
							break;
						}
						return false;
					}
					return false;
				}
				return false;
			case "[role=\"button\"]>[role=\"none\"]":
				method_18(text3);
				break;
			}
			if (Environment.TickCount - tickCount > num3 * 1000)
			{
				break;
			}
			F8091028(1.0);
		}
		return result;
	}

	public bool method_129()
	{
		int num = 0;
		int num2 = 3;
		string text = "";
		bool result = false;
		string text2 = Commom.smethod_50("CmZ1bmN0aW9uIGdldEVtYWlscyh0ZXh0KSB7CiAgICB2YXIgYXJyRW1haWxzID0gdGV4dC5tYXRjaCgvXGJbYS16QS1aMC05Kl0rQFthLXpBLVowLTkqLi1dK1wuW2EtekEtWl17Mix9XGIvZykgfHwgW107CiAgICBpZiAoYXJyRW1haWxzLmxlbmd0aCA9PT0gMCkKICAgICAgICBhcnJFbWFpbHMgPSB0ZXh0Lm1hdGNoKC9cYlthLXpBLVpdXCorKFthLXpBLVowLTkuXyUrLV0rKT9AW0EtWmEtejAtOS4tXStcLltBLVp8YS16XXsyLH1cYi9nKSB8fCBbXTsKICAgIGFyckVtYWlscyA9IGFyckVtYWlscy5maWx0ZXIoKGl0ZW0sIGluZGV4KSA9PiBhcnJFbWFpbHMuaW5kZXhPZihpdGVtKSA9PT0gaW5kZXgpOwogICAgcmV0dXJuIGFyckVtYWlsczsKfQoKCmZ1bmN0aW9uIGNvbXBhcmVFbWFpbHMoZW1haWwsIGFyckVtYWlscykgewogICAgZm9yICh2YXIgaiA9IDA7IGogPCBhcnJFbWFpbHMubGVuZ3RoOyBqKyspIHsKICAgICAgICB2YXIgdGVtcCA9IGFyckVtYWlsc1tqXTsKICAgICAgICBpZiAoZW1haWwuc3Vic3RyaW5nKGVtYWlsLmluZGV4T2YoJ0AnKSAtIDEsIGVtYWlsLmluZGV4T2YoJ0AnKSArIDEpID09PSB0ZW1wLnN1YnN0cmluZyh0ZW1wLmluZGV4T2YoJ0AnKSAtIDEsIHRlbXAuaW5kZXhPZignQCcpICsgMSkpIHsKICAgICAgICAgICAgcmV0dXJuIHRydWU7CiAgICAgICAgfQogICAgfQogICAgcmV0dXJuIGZhbHNlOwp9Ow==");
		List<string> list = new List<string>();
		int tickCount = Environment.TickCount;
		int num3 = 300;
		while (GetURL().Contains("facebook.com/auth_platform/") && !CD930D04() && !E184CD03() && Environment.TickCount - tickCount <= num3 * 1000)
		{
			string text3 = method_15(0.0, new List<string> { "//form//input[@type=\"text\"]", "//div/label", "//*[@role=\"button\"]/*[@role=\"none\"]" });
			list.Add(text3);
			if (list.Distinct().Count() == 1 && list.Count >= 4)
			{
				break;
			}
			switch (text3)
			{
			case "//*[@role=\"button\"]/*[@role=\"none\"]":
				method_17("(" + text3 + ")[last()]");
				break;
			case "//div/label":
				if (!(F9B9EB1F == ""))
				{
					if (!("false" == method_14(text2 + "; var isSuccess = false; var email = \"" + F9B9EB1F + "\"; var labels = document.querySelectorAll('div>label'); for (let i = 0; i < labels.length; i++) { var e = labels[i]; var text = e.innerText; if (!text.includes('@')) continue; var arrEmails = getEmails(text); if (arrEmails.length == 0) continue; for (var j = 0; j < arrEmails.length; j++) { var temp = arrEmails[j]; if (compareEmails(email, arrEmails)) { e.click(); isSuccess = true; break; } } if (isSuccess) break; } return isSuccess;").ToString().ToLower()))
					{
						text = FB93BDA4.GetOtpFromMail(1, F9B9EB1F, BFAF968B, EB853E81, B6B71C81, 0, "", "");
						if (!(text == "fail"))
						{
							method_17("(//*[@role=\"button\"]/*[@role=\"none\"])[last()]");
							F8091028(2.0);
							D7A424AE("//form//input[@type=\"text\"]", 10.0);
							break;
						}
						return false;
					}
					return false;
				}
				return false;
			case "//form//input[@type=\"text\"]":
				if ((method_5(text3) != "" && !D7A424AE("form div span")) || method_14(text2 + ";return getEmails(document.documentElement.innerText);").ToString() == "")
				{
					break;
				}
				if (!("false" == method_14(text2 + ";var email = \"" + F9B9EB1F.ToLower() + "\"; var isSuccess = false; var arrEmails = getEmails(document.documentElement.innerText); for (var j = 0; j < arrEmails.length; j++) { var temp = arrEmails[j]; if (compareEmails(email, arrEmails)) { isSuccess = true; break; }}; return isSuccess;").ToString().ToLower()))
				{
					F8091028(3.0);
					num++;
					if (num < num2)
					{
						string text4 = FB93BDA4.GetOtpFromMail(1, F9B9EB1F, BFAF968B, EB853E81, B6B71C81, 60, "", text);
						if (!(text4 == "fail"))
						{
							if (text4 == "")
							{
								method_17("span div[role=\"button\"]");
							}
							else if (Commom.smethod_45(text4))
							{
								text = text4;
								if (method_5(text3) != "")
								{
									method_18(text3);
									method_18("//form//input[@type=\"text\"]/parent::*//*[@role=\"button\"]");
								}
								method_22(text3, text4);
								F217FA96(text3);
								result = true;
							}
							break;
						}
						return false;
					}
					return false;
				}
				return false;
			}
			F8091028(2.0);
		}
		return result;
	}

	public bool method_130()
	{
		try
		{
			if (string.IsNullOrWhiteSpace(A1BF36A2))
			{
				return false;
			}
			string otp = Commom.smethod_62(A1BF36A2.Replace(" ", "").Replace("\n", "").Trim());
			if (string.IsNullOrEmpty(otp))
			{
				return false;
			}
			string selector = "";
			if (D7A424AE("input[name='approvals_code']"))
			{
				selector = "input[name='approvals_code']";
			}
			else if (D7A424AE("input[autocomplete='one-time-code']"))
			{
				selector = "input[autocomplete='one-time-code']";
			}
			else if (D7A424AE("input[type='text']"))
			{
				selector = "input[type='text']";
			}

			if (selector != "")
			{
				EB2B3FB0(selector);
				method_22(selector, otp);
				F8091028(1.0);
				if (D7A424AE("button[id='checkpointSubmitButton']"))
				{
					method_19("button[id='checkpointSubmitButton']");
				}
				else if (D7A424AE("#checkpointSubmitButton button"))
				{
					method_19("#checkpointSubmitButton button");
				}
				else if (D7A424AE("button[name='submit[Continue]']"))
				{
					method_19("button[name='submit[Continue]']");
				}
				else if (D7A424AE("button[type='submit']"))
				{
					method_19("button[type='submit']");
				}
				else
				{
					F217FA96(selector);
				}
				F8091028(3.0);

				if (D7A424AE("button[id='checkpointSubmitButton']"))
				{
					method_19("button[id='checkpointSubmitButton']");
					F8091028(2.0);
				}
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public int FE31BD92(string string_10 = "https://mobile.facebook.com")
	{
		try
		{
			if (CD930D04() || E184CD03())
			{
				return -2;
			}
			if (D7A424AE("#m_login_email,#m_login_password,[name=\"login\"]"))
			{
				return 0;
			}
			if (method_124())
			{
				return 2;
			}
			if (D6BBEDA3())
			{
				return 9;
			}
			method_59();
			if (method_61() != method_61(string_10))
			{
				method_12(string_10);
			}
			if (method_61() == 2 && D7A424AE("[href^=\"/a/preferences.php?fast_switch_site\"]"))
			{
				DA2A8C96(0, "[href^=\"/a/preferences.php?fast_switch_site\"]");
			}
			if (method_123())
			{
				return 8;
			}
			if (C8825826())
			{
				return 1;
			}
			string text = GetURL();
			if (text.Contains("facebook.com/checkpoint/") || text.Contains("facebook.com/nt/screen/?params=%7B%22token") || text.Contains("facebook.com/x/checkpoint/"))
			{
				return 2;
			}
			if (GetURL().Contains("facebook.com/user_cookie_prompt"))
			{
				method_12("https://mobile.facebook.com/");
			}
			switch (method_61(string_10))
			{
			case 2:
			{
				for (int i = 0; i < 30; i++)
				{
					if (GetURL().Contains("facebook.com/si/actor_experience/actor_gateway/nt/?flow_id="))
					{
						break;
					}
					A7B3F62B(EE3B6F92: true);
					switch (CA294803)
					{
					case FE33ED1C.const_1:
						return -2;
					case FE33ED1C.DDA575B2:
						return 0;
					case FE33ED1C.C2301331:
						return 2;
					case FE33ED1C.C323FF1D:
						return 1;
					case FE33ED1C.CDBBFE27:
						return -3;
					case FE33ED1C.const_7:
						return 3;
					}
					EC9B94B0();
					if (D7A424AE("a[href*=\"/zero/optin/write/?action=cancel&page=dialtone_optin_page\"]", 5.0))
					{
						method_14("document.querySelector('a[href*=\"/zero/optin/write/?action=cancel&page=dialtone_optin_page\"]').click()");
						F8091028(3.0);
						if (D7A424AE("[action=\"/zero/optin/write/?action=confirm&page=reconsider_optin_dialog\"] button", 10.0))
						{
							method_14("document.querySelector('[action=\"/zero/optin/write/?action=confirm&page=reconsider_optin_dialog\"] button').click()");
							F8091028(3.0);
						}
					}
					if (GetURL().Contains("facebook.com/zero/optin/write/"))
					{
						F8091028(1.0);
						method_14("document.querySelector('[action=\"/zero/optin/write/?action=confirm&page=reconsider_optin_dialog\"] button').click()");
						F8091028(3.0);
					}
					if (GetURL().Contains("facebook.com/zero/policy/optin"))
					{
						F8091028(1.0);
						method_14("document.querySelector('a[data-sigil=\"touchable\"]').click()");
						F8091028(3.0);
						if (D7A424AE("button[data-sigil=\"touchable\"]", 10.0))
						{
							F8091028(1.0);
							method_14("document.querySelector('button[data-sigil=\"touchable\"]').click()");
							F8091028(3.0);
						}
					}
					if (Convert.ToBoolean(method_14("var check='false';var x=document.querySelectorAll('a');for(i=0;i<x.length;i++){if(x[i].href.includes('legal_consent/basic/?consent_step=1')){x[i].click();break;check='true'}} return check")))
					{
						for (int j = 0; j < 5; j++)
						{
							Commom.smethod_52(2.0);
							if (!Convert.ToBoolean(method_14("var check='false';var x=document.querySelectorAll('a');for(i=0;i<x.length;i++){if(x[i].href.includes('legal_consent/basic/?consent_step=1')){x[i].click();break;check='true'}} return check")))
							{
								break;
							}
						}
						for (int k = 0; k < 5; k++)
						{
							Commom.smethod_52(2.0);
							if (!Convert.ToBoolean(method_14("var check='false';var x=document.querySelectorAll('a');for(i=0;i<x.length;i++){if(x[i].href.includes('consent/basic/log')){x[i].click();break;check='true'}} return check")))
							{
								break;
							}
						}
						if (D7A424AE("[href=\"/home.php\"]"))
						{
							method_18("[href=\"/home.php\"]");
						}
					}
					if (GetURL().Contains("facebook.com/si/actor_experience/actor_gateway"))
					{
						method_18("[data-sigil=\"touchable\"]");
						F8091028(1.0);
					}
					if (D7A424AE("button[value=\"OK\"]"))
					{
						method_18("button[value=\"OK\"]");
						F8091028(1.0);
					}
					if (D7A424AE("[data-store-id=\"2\"]>span"))
					{
						method_18("[data-store-id=\"2\"]>span");
						F8091028(1.0);
					}
					if (D7A424AE("[data-nt=\"FB:HEADER_FOOTER_VIEW\"]>div>div>div>span>span"))
					{
						method_18("[data-nt=\"FB:HEADER_FOOTER_VIEW\"]>div>div>div>span>span");
						F8091028(3.0);
					}
					if (D7A424AE("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]"))
					{
						bool flag = false;
						for (int l = 0; l < 5; l++)
						{
							if (flag)
							{
								break;
							}
							string text2 = method_15(3.0, new List<string> { "#qf_skip_dialog_skip_link", "#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]" });
							string text3 = text2;
							string text4 = text3;
							if (!(text4 == "#qf_skip_dialog_skip_link"))
							{
								if (!(text4 == "#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]"))
								{
									flag = true;
									continue;
								}
								method_18(text2);
								F8091028(2.0);
							}
							else
							{
								method_21(text2);
								F8091028(1.0);
							}
						}
					}
					method_18("[name=\"primary_consent_button\"]");
					F8091028(2.0);
					if (D7A424AE("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]"))
					{
						method_18("#nux-nav-button,[href^=\"/a/nux/wizard/nav.php\"]");
						if (D7A424AE("#qf_skip_dialog_skip_link", 10.0) && !E11EB838("#qf_skip_dialog_skip_link"))
						{
							method_14("document.getElementById('qf_skip_dialog_skip_link').click()");
						}
					}
				}
				break;
			}
			case 1:
			{
				if (!GetURL().StartsWith("https://www.facebook.com/legal_consent"))
				{
					break;
				}
				for (int m = 0; m < 5; m++)
				{
					if (!D7A424AE("button"))
					{
						break;
					}
					method_21("button");
					F8091028(1.0);
				}
				break;
			}
			case 3:
				if (D7A424AE("[name=\"accept_only_essential\"][value=\"0\"]"))
				{
					method_18("[name=\"accept_only_essential\"][value=\"0\"]");
				}
				break;
			}
			A7B3F62B(EE3B6F92: true);
			switch (CA294803)
			{
			case FE33ED1C.const_1:
				return -2;
			case FE33ED1C.DDA575B2:
				return 0;
			case FE33ED1C.C2301331:
				return 2;
			case FE33ED1C.C323FF1D:
				return 1;
			case FE33ED1C.CDBBFE27:
				return -3;
			case FE33ED1C.const_6:
				break;
			case FE33ED1C.const_7:
				return 3;
			}
		}
		catch
		{
		}
		return 0;
	}

	internal string method_131(string string_10)
	{
		string string_11 = "[{\"name\":\"password\", \"value\":\"" + C234EEAA + "\", \"type\":\"text\"},{\"name\":\"otp\", \"value\":\"" + string_10 + "\", \"type\":\"text\"}]";
		return method_66("TurnOn2FA", string_11);
	}

	internal string A799E836(string string_10)
	{
		string string_11 = "[{\"name\":\"password\", \"value\":\"" + C234EEAA + "\", \"type\":\"text\"},{\"name\":\"otp\", \"value\":\"" + string_10 + "\", \"type\":\"text\"}]";
		return method_66("TurnOff2FA", string_11);
	}

	internal string method_132(string string_10, string FD99741A)
	{
		string string_11 = "[{\"name\":\"password\", \"value\":\"" + C234EEAA + "\", \"type\":\"text\"},{\"name\":\"newpassword\", \"value\":\"" + string_10 + "\", \"type\":\"text\"},{\"name\":\"otp\", \"value\":\"" + FD99741A + "\", \"type\":\"text\"}]";
		return method_66("ChangePass", string_11);
	}

	internal string method_133(string string_10)
	{
		string string_11 = "[{\"name\":\"password\", \"value\":\"" + C234EEAA + "\", \"type\":\"text\"},{\"name\":\"otp\", \"value\":\"" + string_10 + "\", \"type\":\"text\"}]";
		return method_66("DeletePhone", string_11);
	}

	internal string method_134(string C9ACAC2E, string string_10)
	{
		string string_11 = "[{\"name\":\"password\", \"value\":\"" + C234EEAA + "\", \"type\":\"text\"},{\"name\":\"email\", \"value\":\"" + C9ACAC2E.ToLower() + "\", \"type\":\"text\"},{\"name\":\"otp\", \"value\":\"" + string_10 + "\", \"type\":\"text\"}]";
		return method_66("DeleteOtherEmail", string_11);
	}

	internal string method_135(string string_10, string string_11)
	{
		string string_12 = "[{\"name\":\"password\", \"value\":\"" + C234EEAA + "\", \"type\":\"text\"},{\"name\":\"email\", \"value\":\"" + string_10.ToLower() + "\", \"type\":\"text\"},{\"name\":\"otp\", \"value\":\"" + string_11 + "\", \"type\":\"text\"}]";
		return method_66("AddMailAccountCenter", string_12);
	}

	internal string method_136(string BE218399, string string_10)
	{
		string string_11 = "[{\"name\":\"email\", \"value\":\"" + BE218399.ToLower() + "\", \"type\":\"text\"},{\"name\":\"otp\", \"value\":\"" + string_10 + "\", \"type\":\"text\"}]";
		return method_66("SubmitOtpAddMail", string_11);
	}

	internal bool method_137(string B0A70F8C)
	{
		method_12("https://mbasic.facebook.com/entercode.php?cp=" + B0A70F8C.smethod_3() + "&source_verified=m_settings&redirect_to_unified_contact_setting_page");
		string string_ = "[href*=\"/entercode.php\"][href*=\"step=resend\"]";
		if (D7A424AE(string_, 30.0))
		{
			F8091028(2.0);
			method_21(string_);
			return true;
		}
		return false;
	}

	public string method_138(string string_10, string string_11, string string_12, string string_13, int int_4)
	{
		if (CD930D04())
		{
			return "";
		}
		return RunCodeChrome($"ResolveFunCaptcha('{string_10}', '{string_11}', '{string_12}', '{string_13}', {int_4})");
	}

	public bool method_139(int int_4)
	{
		if (CD930D04())
		{
			return false;
		}
		string text = RunCodeChrome($"SwitchToFrame({int_4})");
		return text.ToLower() == "true";
	}

	public bool method_140()
	{
		if (CD930D04())
		{
			return false;
		}
		string text = RunCodeChrome("SwitchToParentFrame()");
		return text.ToLower() == "true";
	}

	internal void method_141(string B5A618AE, int int_4)
	{
		method_12("https://www.facebook.com/profile.php?sk=about_work_and_education&locale=en_US");
		F8091028(2.0);
		int tickCount = Environment.TickCount;
		for (int num = 60; !CD930D04() && !E184CD03() && Environment.TickCount - tickCount < num * 1000; F8091028(2.0))
		{
			string text = method_15(0.0, new List<string> { "//*[text()=\"Add a workplace\"]", "//*[@aria-label=\"Company\"]//input", "//input[@aria-label=\"Company\"]" });
			switch (text)
			{
			case "//input[@aria-label=\"Company\"]":
			case "//*[@aria-label=\"Company\"]//input":
				if (!D7A424AE("[role=\"listbox\"]>li"))
				{
					EEB5149C(text);
					method_22(text, B5A618AE);
					F8091028(2.0);
					break;
				}
				method_18("[role=\"listbox\"]>li");
				F8091028(2.0);
				method_19("[aria-label*=\"Save\" i]");
				F8091028(2.0);
				method_33(text, 60);
				return;
			case "//*[text()=\"Add a workplace\"]":
				if (D7A424AE("//*[starts-with(text(),\"Works at \")]"))
				{
					switch (int_4)
					{
					case 2:
						if (D7A424AE("//*[@role=\"menuitem\"]//*[text()=\"Delete workplace\"]"))
						{
							method_18("//*[@role=\"menuitem\"]//*[text()=\"Delete workplace\"]");
						}
						else if (D7A424AE("[role=\"dialog\"] [aria-label=\"Confirm\"]"))
						{
							method_18("[role=\"dialog\"] [aria-label=\"Confirm\"]");
						}
						else
						{
							method_18("//*[@aria-label=\"Options\"][./parent::*/parent::*//*[starts-with(text(),\"Works at \")]]");
						}
						continue;
					case 1:
						return;
					}
				}
				method_19(text);
				break;
			}
		}
	}

	private void CF0AA19C()
	{
		int tickCount = Environment.TickCount;
		int num = 60;
		while (!CD930D04() && !E184CD03() && Environment.TickCount - tickCount < num * 1000)
		{
			string text = method_15(0.0, new List<string> { "[href^=\"/profile/edit/exp/work/detail/\"]", "[href*=\"/editprofile/experience/delete/\"]" });
			if (!(text == ""))
			{
				method_18(text);
				F8091028(1.0);
				continue;
			}
			break;
		}
	}

	internal void method_142(string E004C38F, int F000E1BD)
	{
		method_12("https://www.facebook.com/profile.php?sk=about_work_and_education&locale=en_US");
		F8091028(2.0);
		int tickCount = Environment.TickCount;
		for (int num = 60; !CD930D04() && !E184CD03() && Environment.TickCount - tickCount < num * 1000; F8091028(2.0))
		{
			string text = method_15(0.0, new List<string> { "//*[text()=\"Add high school\"]", "//*[@aria-label=\"School\"]//input", "//input[@aria-label=\"School\"]" });
			switch (text)
			{
			case "//*[@aria-label=\"School\"]//input":
			case "//input[@aria-label=\"School\"]":
				if (!D7A424AE("[role=\"listbox\"]>li"))
				{
					EEB5149C(text);
					method_22(text, E004C38F);
					F8091028(2.0);
					break;
				}
				method_18("[role=\"listbox\"]>li");
				F8091028(2.0);
				method_19("[aria-label*=\"Save\" i]");
				F8091028(2.0);
				method_33(text, 60);
				return;
			case "//*[text()=\"Add high school\"]":
				if (D7A424AE("//*[starts-with(text(),\"Went to \")]"))
				{
					switch (F000E1BD)
					{
					case 2:
						if (D7A424AE("//*[@role=\"menuitem\"]//*[text()=\"Delete school\"]"))
						{
							method_18("//*[@role=\"menuitem\"]//*[text()=\"Delete school\"]");
						}
						else if (D7A424AE("[role=\"dialog\"] [aria-label=\"Confirm\"]"))
						{
							method_18("[role=\"dialog\"] [aria-label=\"Confirm\"]");
						}
						else
						{
							method_18("//*[@aria-label=\"Options\"][./parent::*/parent::*//*[starts-with(text(),\"Went to \")]]");
						}
						continue;
					case 1:
						return;
					}
				}
				method_19(text);
				break;
			}
		}
	}

	private void method_143()
	{
		int tickCount = Environment.TickCount;
		int num = 60;
		while (!CD930D04() && !E184CD03() && Environment.TickCount - tickCount < num * 1000)
		{
			string text = method_15(0.0, new List<string> { "#education [href^=\"/profile/edit/exp/edu/detail/\"]", "[href*=\"/editprofile/experience/delete/\"]" });
			if (!(text == ""))
			{
				method_18(text);
				F8091028(1.0);
				continue;
			}
			break;
		}
	}

	internal void B516A6BD(string A8A14327, int C623D73F)
	{
		method_12("https://www.facebook.com/profile.php?sk=about_work_and_education&locale=en_US");
		F8091028(2.0);
		int tickCount = Environment.TickCount;
		for (int num = 60; !CD930D04() && !E184CD03() && Environment.TickCount - tickCount < num * 1000; F8091028(2.0))
		{
			string text = method_15(0.0, new List<string> { "//*[text()=\"Add college\"]", "//*[@aria-label=\"School\"]//input", "//input[@aria-label=\"School\"]" });
			switch (text)
			{
			case "//*[@aria-label=\"School\"]//input":
			case "//input[@aria-label=\"School\"]":
				if (!D7A424AE("[role=\"listbox\"]>li"))
				{
					EEB5149C(text);
					method_22(text, A8A14327);
					F8091028(2.0);
					break;
				}
				method_18("[role=\"listbox\"]>li");
				F8091028(2.0);
				method_19("[aria-label*=\"Save\" i]");
				F8091028(2.0);
				method_33(text, 60);
				return;
			case "//*[text()=\"Add college\"]":
				if (D7A424AE("//*[starts-with(text(),\"Studied at \")]"))
				{
					switch (C623D73F)
					{
					case 2:
						if (D7A424AE("//*[@role=\"menuitem\"]//*[text()=\"Delete school\"]"))
						{
							method_18("//*[@role=\"menuitem\"]//*[text()=\"Delete school\"]");
						}
						else if (D7A424AE("[role=\"dialog\"] [aria-label=\"Confirm\"]"))
						{
							method_18("[role=\"dialog\"] [aria-label=\"Confirm\"]");
						}
						else
						{
							method_18("//*[@aria-label=\"Options\"][./parent::*/parent::*//*[starts-with(text(),\"Studied at \")]]");
						}
						continue;
					case 1:
						return;
					}
				}
				method_19(text);
				break;
			}
		}
	}

	internal void D60F4C83(string E01EBE1C)
	{
		method_12("https://www.facebook.com/profile.php?sk=about_places&locale=en_US");
		F8091028(2.0);
		int tickCount = Environment.TickCount;
		int num = 60;
		while (!CD930D04() && !E184CD03() && Environment.TickCount - tickCount < num * 1000)
		{
			string text = method_15(0.0, new List<string> { "//*[text()=\"Add current city\"]", "//input[@aria-label=\"Current city\"]", "//*[@aria-label=\"Options\"][./parent::*/parent::*//*[text()=\"Current city\"]]" });
			switch (text)
			{
			case "//*[@aria-label=\"Options\"][./parent::*/parent::*//*[text()=\"Current city\"]]":
				if (D7A424AE("//*[text()=\"Edit current city\"]"))
				{
					method_18("//*[text()=\"Edit current city\"]");
				}
				else
				{
					method_19(text);
				}
				break;
			case "//input[@aria-label=\"Current city\"]":
				if (!D7A424AE("[role=\"listbox\"]>li"))
				{
					EEB5149C(text);
					method_22(text, E01EBE1C);
					F8091028(2.0);
					break;
				}
				method_18("[role=\"listbox\"]>li");
				F8091028(2.0);
				method_19("[aria-label*=\"Save\" i]");
				F8091028(2.0);
				method_33(text, 60);
				return;
			case "//*[text()=\"Add current city\"]":
				method_19(text);
				break;
			}
			F8091028(2.0);
		}
	}

	internal void method_144(string string_10)
	{
		method_12("https://www.facebook.com/profile.php?sk=about_places&locale=en_US");
		F8091028(2.0);
		int tickCount = Environment.TickCount;
		int num = 60;
		while (!CD930D04() && !E184CD03() && Environment.TickCount - tickCount < num * 1000)
		{
			string text = method_15(0.0, new List<string> { "//*[text()=\"Add hometown\"]", "//input[@aria-label=\"Hometown\"]", "//*[@aria-label=\"Options\"][./parent::*/parent::*//*[text()=\"Hometown\"]]" });
			switch (text)
			{
			case "//*[@aria-label=\"Options\"][./parent::*/parent::*//*[text()=\"Hometown\"]]":
				if (D7A424AE("//*[text()=\"Edit hometown\"]"))
				{
					method_18("//*[text()=\"Edit hometown\"]");
				}
				else
				{
					method_19(text);
				}
				break;
			case "//input[@aria-label=\"Hometown\"]":
				if (!D7A424AE("[role=\"listbox\"]>li"))
				{
					EEB5149C(text);
					method_22(text, string_10);
					F8091028(2.0);
					break;
				}
				method_18("[role=\"listbox\"]>li");
				F8091028(2.0);
				method_19("[aria-label*=\"Save\" i]");
				F8091028(2.0);
				method_33(text, 60);
				return;
			case "//*[text()=\"Add hometown\"]":
				method_19(text);
				break;
			}
			F8091028(2.0);
		}
	}

	internal bool method_145(string FDBE5012)
	{
		if (!D7A424AE("[type=\"file\"]", 15.0))
		{
			return false;
		}
		method_53();
		F8091028(1.0);
		method_24("[type=\"file\"]", FDBE5012);
		F8091028(1.0);
		if (D7A424AE("[name=\"action_upload_image\"]"))
		{
			method_18("[name=\"action_upload_image\"]");
		}
		else
		{
			method_33(".html-div [role=\"button\"][aria-disabled=\"true\"]", 60);
			method_18(".html-div [role=\"button\"]:has(div>[role=\"none\"])");
			F8091028(2.0);
			method_33(".html-div [role=\"button\"][aria-disabled=\"true\"]", 60);
		}
		method_54();
		return true;
	}

	public string BB357610()
	{
		string text = "9e5f94bc-e8a4-4e73-b8be-63364c29d753";
		string string_ = "https://login.microsoftonline.com/common/oauth2/v2.0/authorize?client_id=" + text + "&response_type=code&redirect_uri=https%3A%2F%2Flocalhost%2F&response_mode=query&scope=offline_access https://outlook.office.com/IMAP.AccessAsUser.All https://outlook.office.com/POP.AccessAsUser.All https://outlook.office.com/EWS.AccessAsUser.All https://outlook.office.com/SMTP.Send&state=PvCYEqIiGX";
		method_12(string_);
		string text2 = "";
		for (int i = 0; i < 30; i++)
		{
			text2 = Commom.F914B80B(GetURL(), "code=(.*?)&");
			if (text2 != "")
			{
				break;
			}
			string text3 = method_15(0.0, new List<string> { "#idBtn_Accept", "#iLandingViewAction", "[data-testid=\"appConsentPrimaryButton\"]" });
			if (text3 != "")
			{
				method_17(text3);
			}
			F8091028(2.0);
		}
		if (text2 == "")
		{
			return "";
		}
		GClass0 gClass = new GClass0();
		string_ = "https://login.microsoftonline.com/common/oauth2/v2.0/token";
		List<KeyValuePair<string, string>> list_ = new List<KeyValuePair<string, string>>
		{
			new KeyValuePair<string, string>("client_id", text),
			new KeyValuePair<string, string>("code", text2),
			new KeyValuePair<string, string>("redirect_uri", "https://localhost/"),
			new KeyValuePair<string, string>("grant_type", "authorization_code")
		};
		string d8B49E = method_146(list_);
		string input = gClass.B930129D(string_, d8B49E);
		string value = Regex.Match(input, "\"refresh_token\":\"(.*?)\"").Groups[1].Value;
		if (value == "")
		{
			return "";
		}
		return value + "|" + text;
	}

	public string method_146(List<KeyValuePair<string, string>> list_0)
	{
		return string.Join("&", list_0.Select((KeyValuePair<string, string> keyValuePair_0) => WebUtility.UrlEncode(keyValuePair_0.Key) + "=" + WebUtility.UrlEncode(keyValuePair_0.Value)));
	}

	internal void method_147(List<string> B73D2917)
	{
		string text = "[aria-label$=\" questions\"][role=\"dialog\"]";
		if (D7A424AE(text + " input[type=\"radio\"]"))
		{
			int num = method_30(text + " input[type=\"radio\"]");
			for (int i = 0; i < num; i++)
			{
				method_19(text + " input[type=\"radio\"]|" + i);
			}
		}
		if (D7A424AE(text + " textarea"))
		{
			int num2 = method_30(text + " textarea");
			for (int j = 0; j < num2; j++)
			{
				string string_ = B73D2917[j % B73D2917.Count];
				method_20(text + " textarea|" + j);
				method_22(text + " textarea|" + j, string_);
			}
		}
		if (D7A424AE(text + " input[type=\"checkbox\"]"))
		{
			int num3 = method_30(text + " input[type=\"checkbox\"]");
			for (int k = 0; k < num3; k++)
			{
				method_19(text + " input[type=\"checkbox\"]|" + k);
			}
		}
		method_19("(//*[contains(@aria-label,\" questions\") and @role=\"dialog\"]//*[@aria-label=\"Submit\"])[last()]");
	}

	internal int method_148(string string_10)
	{
		try
		{
			IWebElement toElement = A022661F(string_10);
			Actions actions = new Actions(ChromeDriver_0);
			actions.MoveToElement(toElement).Perform();
		}
		catch (Exception)
		{
		}
		return 0;
	}

	internal void method_149(string BC3D5230)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "1", "Single" },
			{ "2", "In a relationship" },
			{ "5", "Engaged" },
			{ "4", "Married" },
			{ "10", "In a civil union" },
			{ "11", "In a domestic partnership" },
			{ "3", "In an open relationship" },
			{ "6", "It's complicated" },
			{ "8", "Separated" },
			{ "9", "Divorced" },
			{ "7", "Widowed" }
		};
		string text = dictionary[BC3D5230];
		method_12("https://www.facebook.com/profile.php?sk=about_family_and_relationships&locale=en_US");
		F8091028(2.0);
		int tickCount = Environment.TickCount;
		int num = 60;
		while (!CD930D04() && !E184CD03() && Environment.TickCount - tickCount < num * 1000)
		{
			string text2 = method_15(0.0, new List<string> { "//*[text()=\"Add a relationship status\"]", "//*[text()=\"Relationship\"]/ancestor::*//*[@role=\"combobox\"]//span", "//*[@aria-label=\"Edit relationship\"]" });
			switch (text2)
			{
			case "//*[@aria-label=\"Edit relationship\"]":
				if (!D7A424AE("//*[text()=\"" + text + "\"]"))
				{
					method_19(text2);
					break;
				}
				return;
			case "//*[text()=\"Relationship\"]/ancestor::*//*[@role=\"combobox\"]//span":
				if (!D7A424AE("//*[@role=\"option\"]//*[text()=\"" + text + "\"]"))
				{
					method_18(text2);
					break;
				}
				method_18("//*[@role=\"option\"]//*[text()=\"" + text + "\"]");
				F8091028(2.0);
				method_19("[aria-label*=\"Save\" i]");
				F8091028(2.0);
				method_33(text2, 60);
				return;
			case "//*[text()=\"Add a relationship status\"]":
				method_19(text2);
				break;
			}
			F8091028(2.0);
		}
	}

	internal void method_150(string string_10)
	{
		string text = "";
		string text2 = "";
		if (!(string_10 == "1"))
		{
			if (string_10 == "2")
			{
				text = "Male";
				text2 = "he/him";
			}
		}
		else
		{
			text = "Female";
			text2 = "she/her";
		}
		method_12("https://www.facebook.com/profile.php?sk=about_contact_and_basic_info&locale=en_US");
		F8091028(2.0);
		int tickCount = Environment.TickCount;
		int num = 60;
		while (!CD930D04() && !E184CD03() && Environment.TickCount - tickCount < num * 1000)
		{
			string text3 = method_15(0.0, new List<string> { "[aria-label=\"Add your gender\"]", "[aria-haspopup=\"listbox\"][role=\"combobox\"]", "[aria-label=\"Edit gender\" i]" });
			switch (text3)
			{
			case "[aria-label=\"Edit gender\" i]":
				if (!D7A424AE("//*[text()=\"" + text + "\"]"))
				{
					method_19(text3);
					break;
				}
				return;
			case "[aria-haspopup=\"listbox\"][role=\"combobox\"]":
				if (D7A424AE("//*[@role=\"option\"]//*[text()=\"" + text + "\"]"))
				{
					method_18("//*[@role=\"option\"]//*[text()=\"" + text + "\"]");
					F8091028(2.0);
					method_19("[aria-label*=\"Save\" i]");
					F8091028(2.0);
					method_33("[aria-label*=\"Save\" i]", 60);
				}
				else
				{
					method_18(text3);
				}
				break;
			case "[aria-label=\"Add your gender\"]":
				if (D7A424AE("//*[@aria-label=\"Add your gender\"]/ancestor::*//*[text()=\"" + text + "\"]"))
				{
					if (D7A424AE("//*[text()=\"" + text2 + "\"]"))
					{
						if (!D7A424AE("//*[@role=\"option\"]//*[text()=\"" + text2 + "\"]"))
						{
							return;
						}
						method_18("//*[@role=\"option\"]//*[text()=\"" + text2 + "\"]");
						F8091028(2.0);
						method_19("[aria-label*=\"Save\" i]");
						F8091028(2.0);
						method_33("[aria-label*=\"Save\" i]", 60);
					}
					else if (D7A424AE("[aria-haspopup=\"listbox\"][role=\"combobox\"]"))
					{
						method_19("[aria-haspopup=\"listbox\"][role=\"combobox\"]");
					}
					else
					{
						method_18("[aria-label=\"Edit\"]");
					}
				}
				else
				{
					method_19(text3);
				}
				break;
			}
			F8091028(2.0);
		}
	}

	public void method_151(string string_10, string FD14FABB, int int_4)
	{
		if (class59_0 == null)
		{
			return;
		}
		RequestXNet requestXNet = new RequestXNet();
		string text = "{\r\n                \"profileId\": {profileId},\r\n                \"closeBrowser\": false,\r\n                \"parameters\": {input}\r\n            }";
		text = text.Replace("{profileId}", class59_0.C61C311D);
		text = text.Replace("{input}", FD14FABB);
		string json = requestXNet.method_1("http://localhost:1010/api/scripts/execute/" + string_10, text, "application/json");
		if (!Convert.ToBoolean(JObject.Parse(json)["success"]))
		{
			return;
		}
		F8091028(3.0);
		text = "{\r\n                \"profileId\": {profileId}\r\n            }";
		text = text.Replace("{profileId}", class59_0.C61C311D);
		int tickCount = Environment.TickCount;
		while (!CD930D04())
		{
			if (Environment.TickCount - tickCount < int_4 * 1000 && !E184CD03())
			{
				json = requestXNet.method_1("http://localhost:1010/api/scripts/check-status/" + string_10, text, "application/json");
				if (Convert.ToBoolean(JObject.Parse(json)["is_running"]))
				{
					F8091028(3.0);
					continue;
				}
				break;
			}
			text = "{\r\n                        \"profileId\": {profileId},\r\n                        \"closeBrowser\": false,\r\n                    }";
			text = text.Replace("{profileId}", class59_0.C61C311D);
			json = requestXNet.method_1("http://localhost:1010/api/scripts/kill-excute/" + string_10, text, "application/json");
			break;
		}
	}

	public string method_152()
	{
		string result = "";
		method_53();
		try
		{
			method_12("https://www.facebook.com/profile.php?locale=en_US");
			F8091028(2.0);
			int tickCount = Environment.TickCount;
			int num = 60;
			while (!CD930D04() && !E184CD03() && Environment.TickCount - tickCount <= num * 1000)
			{
				string text = method_15(0.0, new List<string> { "[aria-label=\"See options\" i]", "[role=\"listitem\"]" });
				string text2 = text;
				string text3 = text2;
				if (!(text3 == "[aria-label=\"See options\" i]"))
				{
					if (text3 == "[role=\"listitem\"]")
					{
						if (D7A424AE("//*[contains(text(),' waitlist') or contains(text(),' waiting list')]"))
						{
							return "Waitlist";
						}
						return "Enable";
					}
					if (D7A424AE("//*[text()=\"You're on the waitlist!\"]"))
					{
						return "Waitlist";
					}
				}
				else if (D7A424AE("[role=\"menu\"] [role=\"menuitem\"]"))
				{
					if (!D7A424AE("[role=\"menu\"] [role=\"menuitem\"][href*=\"meta_verified\"]"))
					{
						result = "No";
						break;
					}
					method_19("[role=\"menu\"] [role=\"menuitem\"][href*=\"meta_verified\"]");
				}
				else
				{
					method_19(text);
				}
				F8091028(2.0);
			}
		}
		catch (Exception)
		{
		}
		method_54();
		return result;
	}

	internal string BD9F631D(GClass4 AB9B679D)
	{
		B63F06A4 b63F06A4_ = default(B63F06A4);
		b63F06A4_.A61E8287 = this;
		int num = AB9B679D.method_2("nudWallPosts", 8);
		b63F06A4_.bool_0 = AB9B679D.method_3("ckbWallPostLinkShare");
		b63F06A4_.bool_1 = AB9B679D.method_3("ckbWallPostUpAvatarCover");
		b63F06A4_.int_0 = 0;
		bool flag = false;
		try
		{
			string text = method_41();
			if (text == "")
			{
				method_12("https://www.facebook.com");
				text = method_41();
			}
			string text2 = "";
			string text3 = FB94939A();
			string string_ = "https://www.facebook.com/api/graphql/";
			string string_2 = "av=" + text3 + "&__user=" + text3 + "&__a=1&__dyn=&__csr=&__req=&__hs=&dpr=&__ccg=&__rev=&__s=&__hsi=&__comet_req=15&fb_dtsg=" + text + "&jazoest=22037&lsd=" + text2 + "&__spin_r=&__spin_b=&__spin_t=&fb_api_caller_class=RelayModern&variables={\"afterTime\":null,\"beforeTime\":null,\"count\":8,\"cursor\":null,\"gridMediaWidth\":230,\"omitPinnedPost\":true,\"postedBy\":null,\"privacy\":null,\"privacySelectorRenderLocation\":\"COMET_STREAM\",\"renderLocation\":\"timeline\",\"scale\":1,\"taggedInOnly\":null,\"id\":\"" + text3 + "\"}&doc_id=7860607297326640&locale=en_US";
			Struct1 struct1_ = default(Struct1);
			struct1_.string_0 = method_48(string_, string_2);
			b63F06A4_.int_0 = struct1_.string_0.Split('\n').Length - 1;
			if (b63F06A4_.int_0 == 1 && struct1_.string_0.Contains("timeline_grid_feed_units\":{\"edges\":[]}"))
			{
				return "0";
			}
			flag = struct1_.string_0.Split('\n').Last().Contains("\"has_next_page\":true");
			if (b63F06A4_.bool_0 | b63F06A4_.bool_1)
			{
				b63F06A4_.int_0 = 0;
				B8AE01A9(ref b63F06A4_, ref struct1_);
				while (flag && num > b63F06A4_.int_0 && !E184CD03() && !CD930D04())
				{
					string text4 = JObject.Parse(struct1_.string_0.Split('\n').Last())["data"]!["page_info"]!["end_cursor"]!.ToString();
					string_2 = "av=" + text3 + "&__user=" + text3 + "&__a=1&__dyn=&__csr=&__req=&__hs=&dpr=&__ccg=&__rev=&__s=&__hsi=&__comet_req=15&fb_dtsg=" + text + "&jazoest=22037&lsd=" + text2 + "&__spin_r=&__spin_b=&__spin_t=&fb_api_caller_class=RelayModern&variables={\"afterTime\":null,\"beforeTime\":null,\"count\":8,\"cursor\":\"" + text4 + "\",\"gridMediaWidth\":230,\"omitPinnedPost\":true,\"postedBy\":null,\"privacy\":null,\"privacySelectorRenderLocation\":\"COMET_STREAM\",\"renderLocation\":\"timeline\",\"scale\":1,\"taggedInOnly\":null,\"id\":\"" + text3 + "\"}&doc_id=7860607297326640&locale=en_US";
					struct1_.string_0 = method_48(string_, string_2);
					B8AE01A9(ref b63F06A4_, ref struct1_);
					flag = struct1_.string_0.Split('\n').Last().Contains("\"has_next_page\":true");
				}
			}
			else
			{
				while (flag && num > b63F06A4_.int_0 && !E184CD03() && !CD930D04())
				{
					string text5 = JObject.Parse(struct1_.string_0.Split('\n').Last())["data"]!["page_info"]!["end_cursor"]!.ToString();
					string_2 = "av=" + text3 + "&__user=" + text3 + "&__a=1&__dyn=&__csr=&__req=&__hs=&dpr=&__ccg=&__rev=&__s=&__hsi=&__comet_req=15&fb_dtsg=" + text + "&jazoest=22037&lsd=" + text2 + "&__spin_r=&__spin_b=&__spin_t=&fb_api_caller_class=RelayModern&variables={\"afterTime\":null,\"beforeTime\":null,\"count\":8,\"cursor\":\"" + text5 + "\",\"gridMediaWidth\":230,\"omitPinnedPost\":true,\"postedBy\":null,\"privacy\":null,\"privacySelectorRenderLocation\":\"COMET_STREAM\",\"renderLocation\":\"timeline\",\"scale\":1,\"taggedInOnly\":null,\"id\":\"" + text3 + "\"}&doc_id=7860607297326640&locale=en_US";
					struct1_.string_0 = method_48(string_, string_2);
					b63F06A4_.int_0 += struct1_.string_0.Split('\n').Length - 1;
					flag = struct1_.string_0.Split('\n').Last().Contains("\"has_next_page\":true");
				}
			}
		}
		catch (Exception)
		{
		}
		return string.Format("{0}{1}", b63F06A4_.int_0, flag ? "+" : "");
	}

	public GClass4 CE37360F(string BEAC0BA1, string string_10, string AAB42593)
	{
		method_53();
		GClass4 gClass = new GClass4();
		gClass.method_4("success", false);
		gClass.method_4("error", "");
		bool flag = false;
		method_12("https://accountscenter.facebook.com/profiles/" + FB94939A() + "/name/?entrypoint=fb_account_center&locale=en_US");
		F8091028(2.0);
		int tickCount = Environment.TickCount;
		int num = 60;
		while (true)
		{
			if (!CD930D04() && !E184CD03())
			{
				if (Environment.TickCount - tickCount < num * 1000)
				{
					string text = method_15(0.0, new List<string> { "[role=\"dialog\"] input[type=\"text\"][disabled]", "[role=\"dialog\"] input[type=\"text\"]", "[role=\"dialog\"] [role=\"list\"]>[role=\"listitem\"]" });
					switch (text)
					{
					case "[role=\"dialog\"] input[type=\"text\"]":
						if (method_27(text))
						{
							flag = true;
							int num2 = method_30(text);
							if (num2 == 3)
							{
								EEB5149C("[role=\"dialog\"] [type=\"text\"]|0");
								method_22("[role=\"dialog\"] [type=\"text\"]|0", AAB42593);
								F8091028(1.0);
								EEB5149C("[role=\"dialog\"] [type=\"text\"]|1");
								method_22("[role=\"dialog\"] [type=\"text\"]|1", string_10);
							}
							else
							{
								EEB5149C("[role=\"dialog\"] [type=\"text\"]|0");
								method_22("[role=\"dialog\"] [type=\"text\"]|0", string_10 + " " + AAB42593);
							}
							F8091028(1.0);
							EEB5149C($"[role=\"dialog\"] [type=\"text\"]|{num2 - 1}");
							method_22($"[role=\"dialog\"] [type=\"text\"]|{num2 - 1}", BEAC0BA1);
							F8091028(1.0);
						}
						method_18("(//*[@role=\"dialog\"]//*[@role=\"button\"][.//*[@role=\"none\"]//span])[last()]");
						goto IL_01ea;
					default:
						goto IL_01ea;
					case "[role=\"dialog\"] [role=\"list\"]>[role=\"listitem\"]":
						if (flag)
						{
							gClass.method_4("success", true);
						}
						else
						{
							gClass.method_4("error", "fail");
						}
						break;
					case "[role=\"dialog\"] input[type=\"text\"][disabled]":
						if (D7A424AE("//*[text()=\"Leave page?\"]"))
						{
							gClass.method_4("success", true);
						}
						else
						{
							gClass.method_4("error", "fail");
						}
						break;
					}
				}
				else
				{
					gClass.method_4("error", "timeout");
				}
			}
			else
			{
				gClass.method_4("error", "chrome_closed");
			}
			break;
			IL_01ea:
			F8091028(2.0);
		}
		method_54();
		return gClass;
	}

	internal void A80F3C2C(string D3AAD19E)
	{
		string text = Commom.smethod_94(D3AAD19E);
		string text2 = method_41();
		string text3 = "av=" + B4208531 + "&__user=" + B4208531 + "&__a=1&__dyn=&__csr=&__req=&__hs=&dpr=&__ccg=&__rev=&__s=&__hsi=&__comet_req=15&fb_dtsg=" + text2 + "&jazoest=25389&lsd=dXx0C5PYe6DF2HH9mgHWfS&__spin_r=&__spin_b=&__spin_t=&fb_api_caller_class=RelayModern&";
		string string_ = (text3 = text3 + "fb_api_req_friendly_name=useCometFeedUnsubscribeToStoryMutation&variables=%7B%22input%22%3A%7B%22client_mutation_id%22%3A%224%22%2C%22actor_id%22%3A%22" + B4208531 + "%22%2C%22feedback_id%22%3A%22" + Commom.smethod_49("feedback:" + text) + "%22%7D%7D&server_timestamps=true&doc_id=6947353665286869");
		method_48("https://www.facebook.com/api/graphql", string_);
	}

	internal bool method_153()
	{
		bool result = false;
		method_53();
		int tickCount = Environment.TickCount;
		for (int num = 300; !CD930D04() && !E184CD03() && Environment.TickCount - tickCount <= num * 1000; F8091028(2.0))
		{
			string text = method_15(0.0, new List<string> { "[role=\"dialog\"] [aria-label=\"Next\"]", "[role=\"dialog\"] [aria-label=\"Upload\"]:not([aria-disabled])", "[role=\"dialog\"] [aria-label=\"Upload\"]", "[role=\"dialog\"] [aria-label=\"Uploading\"]", "[role=\"dialog\"] [aria-label=\"Finish\"]", "[aria-label=\"Continue\"]" });
			switch (text)
			{
			default:
				if (!GetURL().Contains("828281030927956"))
				{
					continue;
				}
				break;
			case "[aria-label=\"Continue\"]":
				method_18(text);
				continue;
			case "[role=\"dialog\"] [aria-label=\"Upload\"]:not([aria-disabled])":
				method_18(text);
				continue;
			case "[role=\"dialog\"] [aria-label=\"Next\"]":
				method_18(text);
				continue;
			case "[role=\"dialog\"] [aria-label=\"Upload\"]":
			case "[role=\"dialog\"] [aria-label=\"Uploading\"]":
				continue;
			case "[role=\"dialog\"] [aria-label=\"Finish\"]":
				method_18(text);
				result = true;
				break;
			}
			break;
		}
		method_54();
		return result;
	}

	[CompilerGenerated]
	private void method_154()
	{
		try
		{
			if (class59_0 != null)
			{
				class59_0.method_3();
			}
			ChromeDriver_0.Quit();
			if (class59_0 != null && class59_0.C1B1B61F.StartsWith("temp_"))
			{
				Class59.smethod_3(class59_0.C61C311D);
			}
		}
		catch (Exception)
		{
		}
	}

	[CompilerGenerated]
	private bool method_155()
	{
		return method_63(0) || D7A424AE("//*[text()=\"Leave page?\"]");
	}

	[CompilerGenerated]
	private bool DF8624AA()
	{
		return !D7A424AE("[aria-label$=\"...\"]") || method_63(0);
	}

	[CompilerGenerated]
	private void B8AE01A9(ref B63F06A4 b63F06A4_0, ref Struct1 struct1_0)
	{
		string[] array = struct1_0.string_0.Split('\n');
		for (int i = 0; i < array.Length - 1; i++)
		{
			string text = array[i];
			try
			{
				JObject jObject = JObject.Parse(text);
				jObject = ((jObject?["data"]?["node"]?["timeline_grid_feed_units"]?["edges"]?[0] == null) ? (jObject?["data"] as JObject) : (jObject?["data"]?["node"]?["timeline_grid_feed_units"]?["edges"]?[0] as JObject));
				if (!b63F06A4_0.bool_0)
				{
					goto IL_0163;
				}
				bool num = (jObject?["node"]?["attached_story"] as JObject)?.ContainsKey("attachments") ?? false;
				bool flag = num;
				if (!num)
				{
					flag = text.Contains("FBShortsShareAttachment");
				}
				if (!flag)
				{
					goto IL_0163;
				}
				goto end_IL_002a;
				IL_0163:
				bool flag2 = true;
				string text2 = jObject?["node"]?["url"].ToString();
				if (!string.IsNullOrEmpty(text2) && !text2.Contains("/posts/"))
				{
					flag2 = text2.Contains(string_2);
				}
				if (!flag2)
				{
					continue;
				}
				if (b63F06A4_0.bool_1)
				{
					bool flag3 = false;
					try
					{
						string text3 = jObject?["node"]?["title"]?["text"]?.ToString();
						if (!string.IsNullOrEmpty(text3))
						{
							flag3 = text3.Contains("profile picture") || text3.Contains("cover photo");
						}
						if (flag3)
						{
							continue;
						}
					}
					catch (Exception)
					{
					}
				}
				b63F06A4_0.int_0++;
				end_IL_002a:;
			}
			catch (Exception)
			{
			}
		}
	}
}
