using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

// Token: 0x020009AB RID: 2475
public static class GClass1297
{
	// Token: 0x170002ED RID: 749
	// (get) Token: 0x0600456A RID: 17770 RVA: 0x000317E0 File Offset: 0x0002F9E0
	public static bool IsConfigured
	{
		get
		{
			GClass1297.smethod_0();
			return GClass1486.gclass1491_37.method_0() && GClass518.IsConfigured;
		}
	}

	// Token: 0x170002EE RID: 750
	// (get) Token: 0x0600456B RID: 17771 RVA: 0x000317FA File Offset: 0x0002F9FA
	public static bool HasKey
	{
		get
		{
			GClass1297.smethod_0();
			return GClass518.IsConfigured;
		}
	}

	// Token: 0x170002EF RID: 751
	// (get) Token: 0x0600456C RID: 17772 RVA: 0x00031806 File Offset: 0x0002FA06
	public static string ClientId
	{
		get
		{
			return GClass1486.gclass1494_4.GetValue() ?? string.Empty;
		}
	}

	// Token: 0x0600456D RID: 17773 RVA: 0x001C1B10 File Offset: 0x001BFD10
	private static void smethod_0()
	{
		if (GClass1297.bool_0)
		{
			return;
		}
		GClass1297.bool_0 = true;
		try
		{
			GClass518.smethod_0(GClass1297.ClientId, GClass1297.smethod_16(GClass1486.gclass1494_5.GetValue()));
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x0600456E RID: 17774 RVA: 0x0003181B File Offset: 0x0002FA1B
	public static bool smethod_1(GClass1051 gclass1051_0, GEnum218 genum218_0)
	{
		return gclass1051_0 != null && (genum218_0 == GEnum218.Top || genum218_0 == GEnum218.SelectedMod) && gclass1051_0.int_2 > 0 && !gclass1051_0.bool_18 && gclass1051_0.genum215_0 >= (GEnum215)4 && GClass1297.IsConfigured;
	}

	// Token: 0x0600456F RID: 17775 RVA: 0x001C1B5C File Offset: 0x001BFD5C
	private static string smethod_2(GEnum215 genum215_0)
	{
		switch (genum215_0)
		{
		case (GEnum215)0:
			return "unknown";
		case (GEnum215)1:
			return "not submitted";
		case (GEnum215)2:
			return "pending";
		case (GEnum215)4:
			return "ranked";
		case (GEnum215)5:
			return "approved";
		case (GEnum215)6:
			return "qualified";
		case (GEnum215)7:
			return "loved";
		}
		int num = (int)genum215_0;
		return num.ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x06004570 RID: 17776 RVA: 0x001C1BCC File Offset: 0x001BFDCC
	internal static void smethod_3(GClass1051 gclass1051_0, GEnum218 genum218_0)
	{
		if (gclass1051_0 == null)
		{
			return;
		}
		GClass1297.smethod_0();
		bool flag = GClass1297.smethod_1(gclass1051_0, genum218_0);
		string a = string.Format(CultureInfo.InvariantCulture, "Ranking: beatmap {0} (set {1}) \"{2} - {3} [{4}]\", status {5}, update available {6}, file {7}; ranking {8}; API key {9}, API on {10}, fully offline {11}, signed in {12}; {13}", new object[]
		{
			gclass1051_0.int_2,
			gclass1051_0.int_3,
			gclass1051_0.string_0,
			gclass1051_0.string_3,
			gclass1051_0.string_21,
			GClass1297.smethod_2(gclass1051_0.genum215_0),
			gclass1051_0.bool_18,
			gclass1051_0.string_8,
			genum218_0,
			GClass1297.HasKey,
			GClass1486.gclass1491_37.method_0(),
			GClass516.FullyOffline,
			GClass1187.smethod_6(),
			flag ? "asking the osu! API" : "not asking"
		});
		if (a == GClass1297.string_1)
		{
			return;
		}
		GClass1297.string_1 = a;
		GClass1479.smethod_4(a, GEnum206.Runtime, (GEnum245)2);
	}

	// Token: 0x06004571 RID: 17777 RVA: 0x001C1CD4 File Offset: 0x001BFED4
	internal static void smethod_4(GClass1051 gclass1051_0, GEnum218 genum218_0)
	{
		if (gclass1051_0 != null && (genum218_0 == GEnum218.Top || genum218_0 == GEnum218.SelectedMod) && GClass1297.hashSet_0.Add(gclass1051_0.string_8 ?? string.Empty))
		{
			string text = (!GClass1297.IsConfigured) ? (GClass1297.HasKey ? "the osu! API is turned off" : "no osu! API key is set") : ((gclass1051_0.int_2 <= 0) ? "it has no beatmap ID" : (gclass1051_0.bool_18 ? "an update is available for it" : ((gclass1051_0.genum215_0 < (GEnum215)4) ? ("its status is " + gclass1051_0.genum215_0.ToString() + " (only ranked, approved, qualified and loved maps have one)") : null)));
			if (text != null)
			{
				string str = "Online ranking not asked for beatmap ";
				int int_ = gclass1051_0.int_2;
				GClass1479.smethod_4(str + int_.ToString() + ": " + text, GEnum206.Runtime, (GEnum245)2);
			}
			return;
		}
	}

	// Token: 0x06004572 RID: 17778 RVA: 0x001C1DA8 File Offset: 0x001BFFA8
	public static void smethod_5(string string_2, string string_3, Action<bool, string> action_0)
	{
		GClass1297.smethod_0();
		string_2 = (string_2 ?? string.Empty).Trim();
		string_3 = (string_3 ?? string.Empty).Trim();
		string previousId = GClass1297.ClientId;
		string previousSecret = GClass1297.smethod_16(GClass1486.gclass1494_5.GetValue());
		if (string_2.Length == 0)
		{
			GClass1297.smethod_6(string.Empty, string.Empty);
			action_0(false, "Online rankings are turned off.");
			return;
		}
		if (string_3.Length == 0)
		{
			string_3 = previousSecret;
		}
		GClass1187.smethod_3(delegate
		{
			string failure = null;
			try
			{
				GClass518.smethod_0(string_2, string_3);
				GClass518.smethod_1();
			}
			catch (Exception ex)
			{
				failure = ((ex is InvalidOperationException || ex is ArgumentException) ? ex.Message : "The osu! API could not be reached.");
			}
			GClass1187.gclass621_0.Schedule(delegate()
			{
				if (failure != null)
				{
					try
					{
						GClass518.smethod_0(previousId, previousSecret);
					}
					catch (Exception)
					{
					}
					action_0(false, failure);
					return;
				}
				GClass1297.smethod_6(string_2, string_3);
				action_0(true, "Connected. Online rankings are available in song select.");
			}, false);
		});
	}

	// Token: 0x06004573 RID: 17779 RVA: 0x001C1E84 File Offset: 0x001C0084
	private static void smethod_6(string string_2, string string_3)
	{
		GClass1486.gclass1494_4.SetValue(string_2);
		GClass1486.gclass1494_5.SetValue(GClass1297.smethod_15(string_3));
		try
		{
			GClass518.smethod_0(string_2, string_3);
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06004574 RID: 17780 RVA: 0x001C1EC8 File Offset: 0x001C00C8
	public static void smethod_7(GClass1051 gclass1051_0, GEnum149 genum149_0, GEnum148? nullable_0, Action<List<string>, int, string> action_0)
	{
		int beatmapId = gclass1051_0.int_2;
		string mode = (genum149_0 == GEnum149.Taiko) ? "taiko" : ((genum149_0 == GEnum149.CatchTheBeat) ? "fruits" : ((genum149_0 == GEnum149.OsuMania) ? "mania" : "osu"));
		string[] mods = (nullable_0 != null) ? GClass1297.smethod_8(nullable_0.Value) : null;
		GClass1479.smethod_4(string.Concat(new string[]
		{
			"Online ranking for beatmap ",
			beatmapId.ToString(),
			" (",
			mode,
			(mods != null) ? (", " + string.Join("", mods)) : string.Empty,
			"): asking"
		}), GEnum206.Runtime, (GEnum245)2);
		GClass1187.smethod_3(delegate
		{
			List<string> lines = null;
			int total = 0;
			string failure = null;
			try
			{
				lines = GClass1297.smethod_10(GClass518.smethod_2(beatmapId, mode, mods, true, 100), out total);
				GClass1479.smethod_4(string.Concat(new string[]
				{
					"Online ranking for beatmap ",
					beatmapId.ToString(),
					" (",
					mode,
					(mods != null) ? (", " + string.Join("", mods)) : string.Empty,
					"): ",
					lines.Count.ToString(),
					" score(s) of ",
					total.ToString()
				}), GEnum206.Runtime, (GEnum245)2);
			}
			catch (Exception ex)
			{
				failure = ((ex is InvalidOperationException) ? ex.Message : "Scores could not be retrieved.");
				GClass1479.smethod_4("Online ranking for beatmap " + beatmapId.ToString() + " failed: " + ex.Message, GEnum206.Runtime, (GEnum245)2);
			}
			GClass1187.gclass621_0.Schedule(delegate()
			{
				action_0(lines, total, failure);
			}, false);
		});
	}

	// Token: 0x06004575 RID: 17781 RVA: 0x001C1FB8 File Offset: 0x001C01B8
	private static string[] smethod_8(GEnum148 genum148_0)
	{
		GClass1297.<>c__DisplayClass19_0 CS$<>8__locals1;
		CS$<>8__locals1.mods = genum148_0;
		CS$<>8__locals1.acronyms = new List<string>();
		GClass1297.smethod_17(GEnum148.NoFail, "NF", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.Easy, "EZ", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.Hidden, "HD", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.HardRock, "HR", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.DoubleTime, "DT", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.Nightcore, "DT", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.HalfTime, "HT", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.Flashlight, "FL", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.SpunOut, "SO", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.FadeIn, "FI", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.Key1, "1K", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.Key2, "2K", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.Key3, "3K", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.Key4, "4K", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.Key5, "5K", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.Key6, "6K", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.Key7, "7K", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.Key8, "8K", ref CS$<>8__locals1);
		GClass1297.smethod_17(GEnum148.Key9, "9K", ref CS$<>8__locals1);
		if (CS$<>8__locals1.acronyms.Count == 0)
		{
			CS$<>8__locals1.acronyms.Add("NM");
		}
		return CS$<>8__locals1.acronyms.ToArray();
	}

	// Token: 0x06004576 RID: 17782 RVA: 0x001C2134 File Offset: 0x001C0334
	internal static GEnum148 smethod_9(GClass495 gclass495_0)
	{
		GEnum148 genum = GEnum148.None;
		GClass497 gclass = gclass495_0 as GClass497;
		if (gclass == null)
		{
			return genum;
		}
		foreach (GClass495 gclass2 in gclass)
		{
			string text = (gclass2 is GClass499) ? GClass1297.Text(gclass2["acronym"]) : GClass1297.Text(gclass2);
			if (text != null)
			{
				int length = text.Length;
				if (length != 2)
				{
					if (length != 3)
					{
						continue;
					}
					if (!(text == "SV2"))
					{
						continue;
					}
				}
				else
				{
					switch (text[0])
					{
					case '1':
						if (text == "1K")
						{
							genum |= GEnum148.Key1;
							continue;
						}
						continue;
					case '2':
						if (text == "2K")
						{
							genum |= GEnum148.Key2;
							continue;
						}
						continue;
					case '3':
						if (text == "3K")
						{
							genum |= GEnum148.Key3;
							continue;
						}
						continue;
					case '4':
						if (text == "4K")
						{
							genum |= GEnum148.Key4;
							continue;
						}
						continue;
					case '5':
						if (text == "5K")
						{
							genum |= GEnum148.Key5;
							continue;
						}
						continue;
					case '6':
						if (text == "6K")
						{
							genum |= GEnum148.Key6;
							continue;
						}
						continue;
					case '7':
						if (text == "7K")
						{
							genum |= GEnum148.Key7;
							continue;
						}
						continue;
					case '8':
						if (text == "8K")
						{
							genum |= GEnum148.Key8;
							continue;
						}
						continue;
					case '9':
						if (text == "9K")
						{
							genum |= GEnum148.Key9;
							continue;
						}
						continue;
					case ':':
					case ';':
					case '<':
					case '=':
					case '>':
					case '?':
					case '@':
					case 'B':
					case 'C':
					case 'G':
					case 'I':
					case 'J':
					case 'K':
					case 'L':
					case 'O':
					case 'Q':
					case 'U':
						continue;
					case 'A':
						if (text == "AP")
						{
							genum |= GEnum148.Relax2;
							continue;
						}
						continue;
					case 'D':
						if (text == "DT")
						{
							genum |= GEnum148.DoubleTime;
							continue;
						}
						continue;
					case 'E':
						if (text == "EZ")
						{
							genum |= GEnum148.Easy;
							continue;
						}
						continue;
					case 'F':
						if (text == "FL")
						{
							genum |= GEnum148.Flashlight;
							continue;
						}
						if (text == "FI")
						{
							genum |= GEnum148.FadeIn;
							continue;
						}
						continue;
					case 'H':
						if (text == "HD")
						{
							genum |= GEnum148.Hidden;
							continue;
						}
						if (text == "HR")
						{
							genum |= GEnum148.HardRock;
							continue;
						}
						if (text == "HT")
						{
							genum |= GEnum148.HalfTime;
							continue;
						}
						continue;
					case 'M':
						if (text == "MR")
						{
							genum |= GEnum148.Mirror;
							continue;
						}
						continue;
					case 'N':
						if (text == "NF")
						{
							genum |= GEnum148.NoFail;
							continue;
						}
						if (text == "NC")
						{
							genum |= (GEnum148.DoubleTime | GEnum148.Nightcore);
							continue;
						}
						continue;
					case 'P':
						if (text == "PF")
						{
							genum |= (GEnum148.SuddenDeath | GEnum148.Perfect);
							continue;
						}
						continue;
					case 'R':
						if (text == "RX")
						{
							genum |= GEnum148.Relax;
							continue;
						}
						if (text == "RD")
						{
							genum |= GEnum148.Random;
							continue;
						}
						continue;
					case 'S':
						if (text == "SD")
						{
							genum |= GEnum148.SuddenDeath;
							continue;
						}
						if (text == "SO")
						{
							genum |= GEnum148.SpunOut;
							continue;
						}
						continue;
					case 'T':
						if (text == "TD")
						{
							genum |= GEnum148.TouchDevice;
							continue;
						}
						continue;
					case 'V':
						if (!(text == "V2"))
						{
							continue;
						}
						break;
					default:
						continue;
					}
				}
				genum |= GEnum148.ScoreV2;
			}
		}
		return genum;
	}

	// Token: 0x06004577 RID: 17783 RVA: 0x001C2580 File Offset: 0x001C0780
	private static List<string> smethod_10(string string_2, out int int_0)
	{
		List<string> list = new List<string>();
		GClass499 gclass = GClass499.Parse(string_2);
		int_0 = (int)GClass1297.smethod_11(gclass["score_count"]);
		GClass497 gclass2 = gclass["scores"] as GClass497;
		if (gclass2 == null)
		{
			return list;
		}
		int num = 1;
		foreach (GClass495 gclass3 in gclass2)
		{
			GClass495 gclass4 = gclass3["statistics"];
			GClass495 gclass5 = gclass3["user"];
			string text = (GClass1297.Text((gclass5 != null) ? gclass5["username"] : null) ?? string.Empty).Replace('|', ' ').Replace('\n', ' ');
			if (text.Length != 0)
			{
				GClass501 gclass6 = gclass3["pp"] as GClass501;
				if (((gclass6 != null) ? gclass6.Value : null) != null)
				{
					try
					{
						double value = Convert.ToDouble(((GClass501)gclass3["pp"]).Value, CultureInfo.InvariantCulture);
						Dictionary<long, double> obj = GClass1297.dictionary_0;
						lock (obj)
						{
							GClass1297.dictionary_0[GClass1297.smethod_11(gclass3["id"])] = value;
						}
					}
					catch (Exception)
					{
					}
				}
				list.Add(string.Join("|", new string[]
				{
					GClass1297.smethod_11(gclass3["id"]).ToString(CultureInfo.InvariantCulture),
					text,
					Math.Min(2147483647L, GClass1297.smethod_11(gclass3["score"])).ToString(CultureInfo.InvariantCulture),
					GClass1297.smethod_12(gclass3["max_combo"]),
					GClass1297.smethod_12((gclass4 != null) ? gclass4["count_50"] : null),
					GClass1297.smethod_12((gclass4 != null) ? gclass4["count_100"] : null),
					GClass1297.smethod_12((gclass4 != null) ? gclass4["count_300"] : null),
					GClass1297.smethod_12((gclass4 != null) ? gclass4["count_miss"] : null),
					GClass1297.smethod_12((gclass4 != null) ? gclass4["count_katu"] : null),
					GClass1297.smethod_12((gclass4 != null) ? gclass4["count_geki"] : null),
					GClass1297.smethod_13(gclass3["perfect"]),
					((int)GClass1297.smethod_9(gclass3["mods"])).ToString(CultureInfo.InvariantCulture),
					GClass1297.smethod_11(gclass3["user_id"]).ToString(CultureInfo.InvariantCulture),
					num++.ToString(CultureInfo.InvariantCulture),
					GClass1297.smethod_14(gclass3["created_at"]).ToString(CultureInfo.InvariantCulture),
					GClass1297.smethod_13(gclass3["replay"])
				}));
			}
		}
		if (int_0 < list.Count)
		{
			int_0 = list.Count;
		}
		return list;
	}

	// Token: 0x06004578 RID: 17784 RVA: 0x001C2900 File Offset: 0x001C0B00
	internal static string Text(GClass495 gclass495_0)
	{
		GClass501 gclass = gclass495_0 as GClass501;
		object obj = (gclass != null) ? gclass.Value : null;
		if (obj != null)
		{
			return Convert.ToString(obj, CultureInfo.InvariantCulture);
		}
		return null;
	}

	// Token: 0x06004579 RID: 17785 RVA: 0x001C2930 File Offset: 0x001C0B30
	internal static long smethod_11(GClass495 gclass495_0)
	{
		GClass501 gclass = gclass495_0 as GClass501;
		object obj = (gclass != null) ? gclass.Value : null;
		long result;
		try
		{
			result = ((obj == null) ? 0L : Convert.ToInt64(obj, CultureInfo.InvariantCulture));
		}
		catch (Exception)
		{
			result = 0L;
		}
		return result;
	}

	// Token: 0x0600457A RID: 17786 RVA: 0x001C298C File Offset: 0x001C0B8C
	private static string smethod_12(GClass495 gclass495_0)
	{
		return Math.Max(0L, Math.Min(65535L, GClass1297.smethod_11(gclass495_0))).ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x0600457B RID: 17787 RVA: 0x001C29C8 File Offset: 0x001C0BC8
	private static string smethod_13(GClass495 gclass495_0)
	{
		GClass501 gclass = gclass495_0 as GClass501;
		object obj = (gclass != null) ? gclass.Value : null;
		bool flag;
		bool flag2;
		if (obj is bool)
		{
			flag = (bool)obj;
			flag2 = true;
		}
		else
		{
			flag2 = false;
		}
		if (!flag2 || !flag)
		{
			return "0";
		}
		return "1";
	}

	// Token: 0x0600457C RID: 17788 RVA: 0x001C2A0C File Offset: 0x001C0C0C
	internal static long smethod_14(GClass495 gclass495_0)
	{
		GClass501 gclass = gclass495_0 as GClass501;
		object obj = (gclass != null) ? gclass.Value : null;
		DateTime d;
		if (obj is DateTime)
		{
			d = ((DateTime)obj).ToUniversalTime();
		}
		else if (obj is DateTimeOffset)
		{
			d = ((DateTimeOffset)obj).UtcDateTime;
		}
		else if (!DateTime.TryParse(Convert.ToString(obj, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out d))
		{
			return 0L;
		}
		return (long)(d - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
	}

	// Token: 0x0600457D RID: 17789 RVA: 0x00031849 File Offset: 0x0002FA49
	internal static string smethod_15(string string_2)
	{
		if (string.IsNullOrEmpty(string_2))
		{
			return string.Empty;
		}
		return "dpapi:" + Convert.ToBase64String(ProtectedData.Protect(Encoding.UTF8.GetBytes(string_2), null, DataProtectionScope.CurrentUser));
	}

	// Token: 0x0600457E RID: 17790 RVA: 0x001C2AA4 File Offset: 0x001C0CA4
	internal static string smethod_16(string string_2)
	{
		if (!string.IsNullOrEmpty(string_2) && string_2.StartsWith("dpapi:", StringComparison.Ordinal))
		{
			string result;
			try
			{
				result = Encoding.UTF8.GetString(ProtectedData.Unprotect(Convert.FromBase64String(string_2.Substring("dpapi:".Length)), null, DataProtectionScope.CurrentUser));
			}
			catch (Exception)
			{
				result = string.Empty;
			}
			return result;
		}
		return string.Empty;
	}

	// Token: 0x06004580 RID: 17792 RVA: 0x00031890 File Offset: 0x0002FA90
	[CompilerGenerated]
	internal static void smethod_17(GEnum148 genum148_0, string string_2, ref GClass1297.<>c__DisplayClass19_0 <>c__DisplayClass19_0_0)
	{
		if ((<>c__DisplayClass19_0_0.mods & genum148_0) > GEnum148.None && !<>c__DisplayClass19_0_0.acronyms.Contains(string_2))
		{
			<>c__DisplayClass19_0_0.acronyms.Add(string_2);
		}
	}

	// Token: 0x040032D3 RID: 13011
	private const string string_0 = "dpapi:";

	// Token: 0x040032D4 RID: 13012
	internal static readonly Dictionary<long, double> dictionary_0 = new Dictionary<long, double>();

	// Token: 0x040032D5 RID: 13013
	private static bool bool_0;

	// Token: 0x040032D6 RID: 13014
	private static readonly HashSet<string> hashSet_0 = new HashSet<string>();

	// Token: 0x040032D7 RID: 13015
	private static string string_1;
}
