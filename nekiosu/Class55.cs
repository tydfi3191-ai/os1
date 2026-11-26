using System;
using System.Collections.Generic;
using System.Globalization;

// Token: 0x0200065B RID: 1627
[Attribute2]
internal static class Class55
{
	// Token: 0x06003188 RID: 12680 RVA: 0x001416DC File Offset: 0x0013F8DC
	internal static void Start()
	{
		if (GClass516.FullyOffline)
		{
			return;
		}
		if (!GClass1297.IsConfigured)
		{
			GClass1233.smethod_4("Import Bancho data needs the osu! API: set it up first in Options (Online rankings).", GStruct88.Orange, 6000, null);
			return;
		}
		string profile = GClass1486.gclass1494_23.GetValue() ?? string.Empty;
		if (profile.Trim().Length == 0)
		{
			GClass1233.smethod_4("Import Bancho data needs a profile name: the name of your osu! account.", GStruct88.Orange, 5000, null);
			return;
		}
		if (Class55.bool_0)
		{
			return;
		}
		Class55.bool_0 = true;
		GEnum149 mode = Class62.Mode;
		GClass1233.smethod_4(string.Concat(new string[]
		{
			"Bancho: looking up the best ",
			Class55.smethod_1(mode),
			" plays of ",
			profile,
			"..."
		}), GStruct88.YellowGreen, 3000, null);
		GClass1187.smethod_3(delegate
		{
			Class55.Class56 fetched = null;
			string failure = null;
			try
			{
				fetched = Class55.smethod_2(profile.Trim(), mode);
			}
			catch (Exception ex)
			{
				failure = ((ex is InvalidOperationException || ex is ArgumentException) ? ex.Message : "The plays could not be retrieved.");
				GClass1479.smethod_4("Bancho: matching " + profile + " failed: " + ex.Message, GEnum206.Runtime, (GEnum245)2);
			}
			GClass1187.gclass621_0.Schedule(delegate()
			{
				Class55.bool_0 = false;
				if (failure != null)
				{
					GClass1233.smethod_4("Bancho: " + failure, GStruct88.OrangeRed, 6000, null);
					return;
				}
				if (fetched == null)
				{
					GClass1233.smethod_4("Bancho: there is no osu! account named " + profile + " (or it is restricted).", GStruct88.Orange, 6000, null);
					return;
				}
				Class55.smethod_3(profile, fetched);
			}, true);
		});
	}

	// Token: 0x06003189 RID: 12681 RVA: 0x0002556C File Offset: 0x0002376C
	internal static string smethod_0(GEnum149 genum149_0)
	{
		switch (genum149_0)
		{
		case GEnum149.Taiko:
			return "taiko";
		case GEnum149.CatchTheBeat:
			return "fruits";
		case GEnum149.OsuMania:
			return "mania";
		default:
			return "osu";
		}
	}

	// Token: 0x0600318A RID: 12682 RVA: 0x00025599 File Offset: 0x00023799
	internal static string smethod_1(GEnum149 genum149_0)
	{
		switch (genum149_0)
		{
		case GEnum149.Taiko:
			return "osu!taiko";
		case GEnum149.CatchTheBeat:
			return "osu!catch";
		case GEnum149.OsuMania:
			return "osu!mania";
		default:
			return "osu!standard";
		}
	}

	// Token: 0x0600318B RID: 12683 RVA: 0x001417CC File Offset: 0x0013F9CC
	private static Class55.Class56 smethod_2(string string_0, GEnum149 genum149_0)
	{
		string text = GClass518.smethod_4(string_0, Class55.smethod_0(genum149_0));
		if (text == null)
		{
			return null;
		}
		GClass499 gclass = GClass499.Parse(text);
		long num = GClass1297.smethod_11(gclass["id"]);
		if (num <= 0L)
		{
			return null;
		}
		Class55.Class56 @class = new Class55.Class56
		{
			genum149_0 = genum149_0,
			string_0 = (GClass1297.Text(gclass["username"]) ?? string_0),
			long_0 = num
		};
		string text2 = GClass1297.Text(gclass["country_code"]);
		@class.string_1 = (Class57.smethod_0(text2) ? text2.ToUpperInvariant() : null);
		try
		{
			GClass495 gclass2 = gclass["statistics"];
			GClass501 gclass3 = ((gclass2 != null) ? gclass2["pp"] : null) as GClass501;
			object obj = (gclass3 != null) ? gclass3.Value : null;
			@class.double_0 = ((obj == null) ? 0.0 : Convert.ToDouble(obj, CultureInfo.InvariantCulture));
		}
		catch (Exception)
		{
			@class.double_0 = 0.0;
		}
		for (int i = 0; i < 200; i += 100)
		{
			GClass497 gclass4 = GClass495.Parse(GClass518.smethod_5(num, i, 100, Class55.smethod_0(genum149_0))) as GClass497;
			if (gclass4 == null)
			{
				throw new InvalidOperationException("The osu! API answered with something other than a list of plays.");
			}
			@class.list_0.AddRange(gclass4);
			if (gclass4.Count < 100)
			{
				return @class;
			}
		}
		return @class;
	}

	// Token: 0x0600318C RID: 12684 RVA: 0x0014193C File Offset: 0x0013FB3C
	private static void smethod_3(string string_0, Class55.Class56 class56_0)
	{
		if (!string.Equals(GClass1486.gclass1494_23.GetValue() ?? string.Empty, string_0, StringComparison.Ordinal))
		{
			GClass1233.smethod_4("Bancho: the profile was changed meanwhile; nothing was added.", GStruct88.Orange, 5000, null);
			return;
		}
		if (class56_0.list_0.Count == 0)
		{
			GClass1233.smethod_4(string.Concat(new string[]
			{
				"Bancho: the osu! account ",
				class56_0.string_0,
				" has no ",
				Class55.smethod_1(class56_0.genum149_0),
				" plays set in osu!stable."
			}), GStruct88.Orange, 6000, null);
			return;
		}
		string text = string.Equals(class56_0.string_0, string_0.Trim(), StringComparison.OrdinalIgnoreCase) ? string.Empty : " (found by an earlier name)";
		GClass1187.smethod_10(new GClass554(string.Concat(new string[]
		{
			"Add the best ",
			class56_0.list_0.Count.ToString(),
			" ",
			Class55.smethod_1(class56_0.genum149_0),
			" plays of the osu! account ",
			class56_0.string_0,
			text,
			" to the profile ",
			string_0,
			"?"
		}), delegate(object sender, EventArgs e)
		{
			Class55.Apply(string_0, class56_0);
			GClass1187.smethod_10(new Class13(false));
		}, null, true));
	}

	// Token: 0x0600318D RID: 12685 RVA: 0x00141ABC File Offset: 0x0013FCBC
	private static void Apply(string string_0, Class55.Class56 class56_0)
	{
		Dictionary<string, List<GClass934>> dictionary = new Dictionary<string, List<GClass934>>();
		foreach (KeyValuePair<string, List<GClass934>> keyValuePair in GClass928.smethod_5(true))
		{
			dictionary[keyValuePair.Key] = keyValuePair.Value;
		}
		List<GClass934> list = new List<GClass934>();
		int num = 0;
		int num2 = 0;
		bool flag = false;
		foreach (GClass495 gclass495_ in class56_0.list_0)
		{
			bool flag2 = Class55.smethod_5(gclass495_);
			double double_;
			int num3;
			int int_;
			string string_;
			GClass934 score = Class55.smethod_6(gclass495_, string_0, class56_0.genum149_0, out double_, out num3, out int_, out string_);
			if (score == null)
			{
				num2++;
			}
			else
			{
				List<GClass934> list2;
				GClass934 gclass = dictionary.TryGetValue(score.string_0, out list2) ? list2.Find((GClass934 gclass934_0) => Class55.smethod_7(gclass934_0, score, string_0)) : null;
				if (gclass != null)
				{
					num++;
					if (flag2)
					{
						Class62.smethod_50(gclass, double_, num3, int_, string_, true);
					}
					if (gclass.long_0 <= 0L && score.long_0 > 0L)
					{
						gclass.long_0 = score.long_0;
						flag = true;
					}
				}
				else
				{
					Class62.smethod_50(score, double_, num3, int_, string_, flag2);
					list.Add(score);
				}
			}
		}
		double num4 = -1.0;
		if (class56_0.double_0 > 0.0)
		{
			List<double> list3 = new List<double>();
			foreach (GClass495 gclass2 in class56_0.list_0)
			{
				try
				{
					GClass501 gclass3 = gclass2["pp"] as GClass501;
					object obj = (gclass3 != null) ? gclass3.Value : null;
					if (obj != null)
					{
						list3.Add(Convert.ToDouble(obj, CultureInfo.InvariantCulture));
					}
				}
				catch (Exception)
				{
				}
			}
			list3.Sort((double double_0, double double_1) => double_1.CompareTo(double_0));
			double num5 = 0.0;
			double num6 = 1.0;
			foreach (double num7 in list3)
			{
				num5 += num7 * num6;
				num6 *= 0.95;
			}
			num4 = Math.Max(0.0, class56_0.double_0 - num5);
			Class62.smethod_53(string_0, num4, class56_0.genum149_0);
		}
		Class62.Save();
		int num8 = (list.Count > 0) ? GClass928.smethod_26(list) : 0;
		num += list.Count - num8;
		if (flag)
		{
			GClass928.smethod_16(true);
		}
		string text = string.Equals(class56_0.string_0, string_0, StringComparison.OrdinalIgnoreCase) ? string.Empty : (" (account " + class56_0.string_0 + ")");
		string text2 = string.Concat(new string[]
		{
			"Bancho",
			text,
			": ",
			num8.ToString(),
			" of the best ",
			class56_0.list_0.Count.ToString(),
			" ",
			Class55.smethod_1(class56_0.genum149_0),
			" play(s) added to ",
			string_0
		});
		if (num > 0)
		{
			text2 = text2 + ", " + num.ToString() + " were here already";
		}
		if (num2 > 0)
		{
			text2 = text2 + ", " + num2.ToString() + " could not be read";
		}
		if (num4 >= 0.0)
		{
			text2 += string.Format(GClass1187.numberFormatInfo_0, ". Bonus pp as on Bancho: {0:0.##}pp", num4);
		}
		text2 += ".";
		GClass1479.smethod_4(text2, GEnum206.Runtime, (GEnum245)2);
		GClass1233.smethod_4(text2, (num8 > 0) ? GStruct88.YellowGreen : GStruct88.Orange, 8000, null);
		Class62.smethod_6();
		Class55.smethod_4(string_0, class56_0.long_0);
		if (class56_0.string_1 != null && Class62.smethod_10(string_0) == null)
		{
			Class62.smethod_11(string_0, class56_0.string_1);
		}
	}

	// Token: 0x0600318E RID: 12686 RVA: 0x00141FD8 File Offset: 0x001401D8
	private static void smethod_4(string string_0, long long_0)
	{
		if (long_0 > 0L && !Class78.smethod_1(string_0))
		{
			GClass1187.smethod_3(delegate
			{
				byte[] image = null;
				try
				{
					image = GClass518.smethod_9(long_0);
				}
				catch (Exception ex)
				{
					GClass1479.smethod_4("Bancho: the avatar of " + string_0 + " could not be fetched: " + ex.Message, GEnum206.Runtime, (GEnum245)2);
				}
				if (image != null)
				{
					GClass1187.gclass621_0.Schedule(delegate()
					{
						if (!Class78.smethod_1(string_0))
						{
							Class78.smethod_3(string_0, image);
						}
					}, true);
				}
			});
			return;
		}
	}

	// Token: 0x0600318F RID: 12687 RVA: 0x000255C6 File Offset: 0x000237C6
	private static bool smethod_5(GClass495 gclass495_0)
	{
		return GClass1297.Text(gclass495_0["type"]) == "solo_score" || GClass1297.smethod_11(gclass495_0["best_id"]) <= 0L;
	}

	// Token: 0x06003190 RID: 12688 RVA: 0x0014202C File Offset: 0x0014022C
	private static GClass934 smethod_6(GClass495 gclass495_0, string string_0, GEnum149 genum149_0, out double double_0, out int int_2, out int int_3, out string string_1)
	{
		double_0 = 0.0;
		int_2 = -1;
		int_3 = 0;
		string_1 = null;
		GClass495 gclass = gclass495_0["beatmap"];
		string text = GClass1297.Text((gclass != null) ? gclass["checksum"] : null);
		GClass495 gclass2 = gclass495_0["statistics"];
		if (text != null && text.Length == 32 && gclass2 != null && !(GClass1297.Text(gclass495_0["mode"]) != Class55.smethod_0(genum149_0)))
		{
			GClass501 gclass3 = gclass495_0["passed"] as GClass501;
			if ((((gclass3 != null) ? gclass3.Value : null) as bool?).GetValueOrDefault())
			{
				long num = GClass1297.smethod_14(gclass495_0["created_at"]);
				if (num <= 0L)
				{
					return null;
				}
				GClass934 gclass4 = GClass941.Create(genum149_0, string_0, null, false);
				gclass4.string_0 = text.ToLowerInvariant();
				gclass4.string_1 = string_0;
				gclass4.bool_1 = true;
				gclass4.dateTime_0 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds((double)num);
				gclass4.ushort_1 = Class55.smethod_8(gclass2["count_300"]);
				gclass4.ushort_0 = Class55.smethod_8(gclass2["count_100"]);
				gclass4.ushort_2 = Class55.smethod_8(gclass2["count_50"]);
				gclass4.ushort_3 = Class55.smethod_8(gclass2["count_geki"]);
				gclass4.ushort_4 = Class55.smethod_8(gclass2["count_katu"]);
				gclass4.ushort_5 = Class55.smethod_8(gclass2["count_miss"]);
				gclass4.SetRawScore((int)Math.Max(0L, Math.Min(2147483647L, GClass1297.smethod_11(gclass495_0["score"]))));
				gclass4.int_0 = (int)Class55.smethod_8(gclass495_0["max_combo"]);
				GClass934 gclass5 = gclass4;
				GClass501 gclass6 = gclass495_0["perfect"] as GClass501;
				gclass5.bool_3 = (((gclass6 != null) ? gclass6.Value : null) as bool?).GetValueOrDefault();
				gclass4.gclass615_0 = GClass1297.smethod_9(gclass495_0["mods"]);
				gclass4.long_0 = GClass1297.smethod_11(gclass495_0["id"]);
				try
				{
					GClass501 gclass7 = gclass495_0["pp"] as GClass501;
					object obj = (gclass7 != null) ? gclass7.Value : null;
					double_0 = ((obj == null) ? 0.0 : Convert.ToDouble(obj, CultureInfo.InvariantCulture));
				}
				catch (Exception)
				{
					double_0 = 0.0;
				}
				string a = GClass1297.Text(gclass["status"]);
				if (!(a == "ranked"))
				{
					if (!(a == "approved"))
					{
						if (!(a == "qualified"))
						{
							if (a == "loved")
							{
								int_2 = 7;
							}
						}
						else
						{
							int_2 = 6;
						}
					}
					else
					{
						int_2 = 5;
					}
				}
				else
				{
					int_2 = 4;
				}
				int_3 = (int)Math.Max(0L, Math.Min(2147483647L, GClass1297.smethod_11(gclass["id"])));
				GClass495 gclass8 = gclass495_0["beatmapset"];
				string text2 = GClass1297.Text((gclass8 != null) ? gclass8["artist"] : null);
				string text3 = GClass1297.Text((gclass8 != null) ? gclass8["title"] : null);
				string text4 = GClass1297.Text(gclass["version"]);
				if (!string.IsNullOrEmpty(text3))
				{
					string_1 = (string.IsNullOrEmpty(text2) ? text3 : (text2 + " - " + text3)) + (string.IsNullOrEmpty(text4) ? string.Empty : (" [" + text4 + "]"));
				}
				return gclass4;
			}
		}
		return null;
	}

	// Token: 0x06003191 RID: 12689 RVA: 0x00142420 File Offset: 0x00140620
	private static bool smethod_7(GClass934 gclass934_0, GClass934 gclass934_1, string string_0)
	{
		return gclass934_0 != null && gclass934_0.genum149_0 == gclass934_1.genum149_0 && string.Equals(gclass934_0.string_1 ?? string.Empty, string_0, StringComparison.OrdinalIgnoreCase) && ((gclass934_0.long_0 > 0L && gclass934_0.long_0 == gclass934_1.long_0) || (gclass934_0.GetScore() == gclass934_1.GetScore() && gclass934_0.ushort_1 == gclass934_1.ushort_1 && gclass934_0.ushort_0 == gclass934_1.ushort_0 && gclass934_0.ushort_2 == gclass934_1.ushort_2 && gclass934_0.ushort_5 == gclass934_1.ushort_5 && ((gclass934_1.genum149_0 != GEnum149.OsuMania && gclass934_1.genum149_0 != GEnum149.CatchTheBeat) || (gclass934_0.ushort_3 == gclass934_1.ushort_3 && gclass934_0.ushort_4 == gclass934_1.ushort_4)) && (gclass934_0.gclass615_0 & (GEnum148.NoFail | GEnum148.Easy | GEnum148.Hidden | GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.HalfTime | GEnum148.Flashlight | GEnum148.SpunOut | GEnum148.Key4 | GEnum148.Key5 | GEnum148.Key6 | GEnum148.Key7 | GEnum148.Key8 | GEnum148.FadeIn | GEnum148.Random | GEnum148.Key9 | GEnum148.KeyCoop | GEnum148.Key1 | GEnum148.Key3 | GEnum148.Key2 | GEnum148.Mirror)) == (gclass934_1.gclass615_0 & (GEnum148.NoFail | GEnum148.Easy | GEnum148.Hidden | GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.HalfTime | GEnum148.Flashlight | GEnum148.SpunOut | GEnum148.Key4 | GEnum148.Key5 | GEnum148.Key6 | GEnum148.Key7 | GEnum148.Key8 | GEnum148.FadeIn | GEnum148.Random | GEnum148.Key9 | GEnum148.KeyCoop | GEnum148.Key1 | GEnum148.Key3 | GEnum148.Key2 | GEnum148.Mirror)) && (gclass934_0.dateTime_0.ToUniversalTime() - gclass934_1.dateTime_0).Duration() <= Class55.timeSpan_0));
	}

	// Token: 0x06003192 RID: 12690 RVA: 0x00025604 File Offset: 0x00023804
	private static ushort smethod_8(GClass495 gclass495_0)
	{
		return (ushort)Math.Max(0L, Math.Min(65535L, GClass1297.smethod_11(gclass495_0)));
	}

	// Token: 0x04002483 RID: 9347
	private const int int_0 = 100;

	// Token: 0x04002484 RID: 9348
	private const int int_1 = 200;

	// Token: 0x04002485 RID: 9349
	private static readonly TimeSpan timeSpan_0 = TimeSpan.FromMinutes(5.0);

	// Token: 0x04002486 RID: 9350
	private static bool bool_0;

	// Token: 0x04002487 RID: 9351
	private const GEnum148 genum148_0 = GEnum148.NoFail | GEnum148.Easy | GEnum148.Hidden | GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.HalfTime | GEnum148.Flashlight | GEnum148.SpunOut | GEnum148.Key4 | GEnum148.Key5 | GEnum148.Key6 | GEnum148.Key7 | GEnum148.Key8 | GEnum148.FadeIn | GEnum148.Random | GEnum148.Key9 | GEnum148.KeyCoop | GEnum148.Key1 | GEnum148.Key3 | GEnum148.Key2 | GEnum148.Mirror;

	// Token: 0x0200065C RID: 1628
	[Attribute2]
	private sealed class Class56
	{
		// Token: 0x04002488 RID: 9352
		public GEnum149 genum149_0;

		// Token: 0x04002489 RID: 9353
		public string string_0;

		// Token: 0x0400248A RID: 9354
		public long long_0;

		// Token: 0x0400248B RID: 9355
		public double double_0;

		// Token: 0x0400248C RID: 9356
		public string string_1;

		// Token: 0x0400248D RID: 9357
		public readonly List<GClass495> list_0 = new List<GClass495>();
	}
}
