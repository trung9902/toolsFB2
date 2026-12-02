using System;
using System.IO;
using Newtonsoft.Json.Linq;

/// <summary>
/// Giới hạn số lời mời kết bạn mỗi ngày cho từng tài khoản, tăng dần theo số ngày sử dụng.
/// Cấu hình + bộ đếm lưu ở settings\friendQuota.json (tự tạo, có thể sửa tay).
/// Ngày N: khoảng ngẫu nhiên [DayFrom + Step*(N-1), DayTo + Step*(N-1)], tối đa Max.
/// </summary>
public static class FriendQuota
{
	private static readonly object Sync = new object();
	private static readonly Random Rng = new Random();

	private static string FilePath
	{
		get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings", "friendQuota.json"); }
	}

	private static JObject Load()
	{
		try
		{
			if (File.Exists(FilePath))
			{
				JObject loaded = JObject.Parse(File.ReadAllText(FilePath));
				if (loaded["config"] == null) loaded["config"] = DefaultConfig();
				if (loaded["accounts"] == null) loaded["accounts"] = new JObject();
				return loaded;
			}
		}
		catch (Exception)
		{
		}
		JObject root = new JObject();
		root["config"] = DefaultConfig();
		root["accounts"] = new JObject();
		return root;
	}

	private static JObject DefaultConfig()
	{
		JObject cfg = new JObject();
		cfg["enabled"] = true;
		cfg["dayFrom"] = 3;
		cfg["dayTo"] = 5;
		cfg["step"] = 3;
		cfg["max"] = 30;
		return cfg;
	}

	private static void Save(JObject root)
	{
		try
		{
			string dir = Path.GetDirectoryName(FilePath);
			if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
			File.WriteAllText(FilePath, root.ToString());
		}
		catch (Exception)
		{
		}
	}

	private static int Int(JToken token, int fallback)
	{
		int v;
		return (token != null && int.TryParse(token.ToString(), out v)) ? v : fallback;
	}

	public static bool IsEnabled()
	{
		lock (Sync)
		{
			JObject root = Load();
			Save(root);
			return Int(root["config"]["enabled"], 1) != 0 && !string.Equals(root["config"]["enabled"].ToString(), "false", StringComparison.OrdinalIgnoreCase);
		}
	}

	/// <summary>Số lời mời còn được gửi hôm nay. Trả về cap, ngày thứ mấy và số đã gửi qua out.</summary>
	public static int Remaining(string uid, out int cap, out int day, out int sent)
	{
		lock (Sync)
		{
			JObject root = Load();
			JObject cfg = (JObject)root["config"];
			JObject accounts = (JObject)root["accounts"];
			string today = DateTime.Now.ToString("yyyy-MM-dd");
			JObject acc = accounts[uid] as JObject;
			if (acc == null)
			{
				acc = new JObject();
				acc["first"] = today;
				acc["date"] = "";
				acc["cap"] = 0;
				acc["sent"] = 0;
				accounts[uid] = acc;
			}
			DateTime first;
			if (!DateTime.TryParse(acc["first"].ToString(), out first)) first = DateTime.Now.Date;
			day = Math.Max(1, (DateTime.Now.Date - first.Date).Days + 1);
			if (acc["date"].ToString() != today)
			{
				int from = Math.Max(0, Int(cfg["dayFrom"], 3));
				int to = Math.Max(from, Int(cfg["dayTo"], 5));
				int step = Math.Max(0, Int(cfg["step"], 3));
				int max = Math.Max(1, Int(cfg["max"], 30));
				int low = Math.Min(max, from + step * (day - 1));
				int high = Math.Min(max, to + step * (day - 1));
				acc["date"] = today;
				acc["cap"] = Rng.Next(low, high + 1);
				acc["sent"] = 0;
			}
			cap = Int(acc["cap"], 0);
			sent = Int(acc["sent"], 0);
			Save(root);
			return Math.Max(0, cap - sent);
		}
	}

	public static void AddSent(string uid, int count)
	{
		if (count <= 0) return;
		lock (Sync)
		{
			JObject root = Load();
			JObject acc = ((JObject)root["accounts"])[uid] as JObject;
			if (acc == null) return;
			acc["sent"] = Int(acc["sent"], 0) + count;
			Save(root);
		}
	}
}
