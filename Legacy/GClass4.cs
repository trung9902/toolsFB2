using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Linq;

public class GClass4
{
	internal string string_0;

	internal JObject jobject_0;

	public GClass4(string string_1, bool F79F9AB5 = false)
	{
		try
		{
			if (F79F9AB5)
			{
				if (string_1.Trim() == "")
				{
					string_1 = "{}";
				}
				try
				{
					if (JToken.Parse(string_1) is JObject jobject)
					{
						jobject_0 = jobject;
						return;
					}
					Commom.Log("GClass4 config parse failed: token is not a JSON object");
				}
				catch (Exception ex)
				{
					Commom.Log("GClass4 config parse failed: " + ex.Message);
				}
				jobject_0 = new JObject();
				return;
			}
			string_0 = "settings\\" + string_1 + ".json";
			if (!File.Exists(string_0))
			{
				using (File.AppendText(string_0))
				{
				}
			}
			jobject_0 = JObject.Parse(File.ReadAllText(string_0));
		}
		catch
		{
			jobject_0 = new JObject();
		}
	}

	public GClass4()
	{
		jobject_0 = new JObject();
	}

	public string BDB80B23(string C19D25AB, string E7BC1925 = "")
	{
		string result = E7BC1925;
		try
		{
			result = ((jobject_0[C19D25AB] == null) ? E7BC1925 : jobject_0[C19D25AB]!.ToString());
		}
		catch
		{
		}
		return result;
	}

	public bool method_0(string string_1)
	{
		return jobject_0.ContainsKey(string_1);
	}

	public List<string> method_1(string string_1, int F4076A09 = 0)
	{
		List<string> list = new List<string>();
		try
		{
			string text = BDB80B23(string_1).Replace("\r\n", "\n");
			list = ((F4076A09 != 0) ? System.Text.RegularExpressions.Regex.Split(text, "\\n\\s*\\|\\s*\\n").Where((string string_2) => string_2.Length > 0).ToList() : text.Split(new string[1] { "\n" }, StringSplitOptions.RemoveEmptyEntries).ToList());
			list = Commom.smethod_36(list);
		}
		catch
		{
		}
		return list;
	}

	public int method_2(string string_1, int E0B32829 = 0)
	{
		int result = E0B32829;
		try
		{
			if (jobject_0[string_1] != null)
			{
				string text = jobject_0[string_1]!.ToString().Trim();
				if (int.TryParse(text, out var result2))
				{
					result = result2;
				}
				else if (decimal.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var result3) && result3 >= -2147483648m && result3 <= 2147483647m)
				{
					result = (int)Math.Round(result3);
				}
			}
		}
		catch
		{
		}
		return result;
	}

	public bool method_3(string string_1, bool C9B3010F = false)
	{
		bool result = C9B3010F;
		try
		{
			if (jobject_0[string_1] != null)
			{
				switch (jobject_0[string_1]!.ToString().Trim().ToLowerInvariant())
				{
				case "true":
				case "1":
				case "yes":
					result = true;
					break;
				case "false":
				case "0":
				case "no":
					result = false;
					break;
				}
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	public void method_4(string string_1, object object_0)
	{
		try
		{
			if (object_0.GetType() == typeof(bool))
			{
				jobject_0[string_1] = (JToken)object_0.ToString().ToLower();
			}
			else
			{
				jobject_0[string_1] = (JToken)object_0.ToString();
			}
		}
		catch (Exception ex)
		{
			Commom.Log("GClass4.method_4 failed for key '" + string_1 + "': " + ex.Message);
		}
	}

	public void FD3CCF90(string B60D428D, List<string> list_0)
	{
		try
		{
			if (list_0.Any((string FE0FDEB2) => FE0FDEB2.Contains("\n")))
			{
				jobject_0[B60D428D] = (JToken)string.Join("\n|\n", list_0).ToString();
			}
			else
			{
				jobject_0[B60D428D] = (JToken)string.Join("\n", list_0).ToString();
			}
		}
		catch
		{
		}
	}

	public void method_5(string string_1)
	{
		try
		{
			jobject_0.Remove(string_1);
		}
		catch
		{
		}
	}

	public void AEBFED04(string string_1 = "")
	{
		for (int i = 0; i < 5; i++)
		{
			try
			{
				if (string_1 == "")
				{
					string_1 = string_0;
				}
				File.WriteAllText(string_1, jobject_0.ToString());
				return;
			}
			catch
			{
			}
			Commom.smethod_52(1.0);
		}
		Commom.Log("GClass4.AEBFED04 gave up writing '" + string_1 + "' after 5 attempts");
	}

	public string ED11179C()
	{
		string result = "";
		try
		{
			result = jobject_0.ToString().Replace("\r\n", "");
		}
		catch (Exception)
		{
		}
		return result;
	}
}
