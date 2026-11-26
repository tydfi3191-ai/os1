using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020009C7 RID: 2503
internal static class Class126
{
	// Token: 0x0600460E RID: 17934 RVA: 0x001C4DB4 File Offset: 0x001C2FB4
	internal static string smethod_0(double double_0)
	{
		return Math.Round(double_0, 2).ToString("0.##", CultureInfo.InvariantCulture);
	}

	// Token: 0x0600460F RID: 17935 RVA: 0x00031CF0 File Offset: 0x0002FEF0
	internal static string smethod_1(double double_0)
	{
		return double_0.ToString("0.00", CultureInfo.InvariantCulture);
	}

	// Token: 0x06004610 RID: 17936 RVA: 0x00031D03 File Offset: 0x0002FF03
	internal static string smethod_2(double double_0)
	{
		return double_0.ToString("#,0.##", CultureInfo.InvariantCulture);
	}

	// Token: 0x06004611 RID: 17937 RVA: 0x00031D16 File Offset: 0x0002FF16
	internal static string smethod_3(long long_0)
	{
		return long_0.ToString("#,0", CultureInfo.InvariantCulture);
	}

	// Token: 0x06004612 RID: 17938 RVA: 0x001C4DDC File Offset: 0x001C2FDC
	internal static string smethod_4(string string_4)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in string_4 ?? string.Empty)
		{
			if (c == '\\' || c == '*' || c == '_' || c == '~' || c == '`' || c == '|' || c == '>')
			{
				stringBuilder.Append('\\');
			}
			stringBuilder.Append(c);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06004613 RID: 17939 RVA: 0x00031D29 File Offset: 0x0002FF29
	internal static string smethod_5(string string_4, int int_5)
	{
		if (string_4.Length > int_5)
		{
			return string_4.Substring(0, int_5 - 1) + "…";
		}
		return string_4;
	}

	// Token: 0x06004614 RID: 17940 RVA: 0x001C4E50 File Offset: 0x001C3050
	internal static string smethod_6(DateTime dateTime_1)
	{
		return new DateTimeOffset(DateTime.SpecifyKind(dateTime_1, DateTimeKind.Utc)).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x06004615 RID: 17941 RVA: 0x001C4E80 File Offset: 0x001C3080
	internal static string smethod_7(DateTime dateTime_1)
	{
		DateTime utcNow = DateTime.UtcNow;
		long num = Math.Max(0L, (long)(utcNow - dateTime_1).TotalSeconds);
		long num2;
		string text;
		if (num < 60L)
		{
			num2 = num;
			text = "second";
		}
		else if (num < 3600L)
		{
			num2 = num / 60L;
			text = "minute";
		}
		else if (num < 86400L)
		{
			num2 = num / 3600L;
			text = "hour";
		}
		else if (num < 604800L)
		{
			num2 = num / 86400L;
			text = "day";
		}
		else if (num < 2419200L)
		{
			num2 = num / 604800L;
			text = "week";
		}
		else
		{
			long num3 = (long)(12 * (utcNow.Year - dateTime_1.Year) + utcNow.Month - dateTime_1.Month);
			if (utcNow.Day < dateTime_1.Day)
			{
				num3 -= 1L;
			}
			if (num3 < 12L)
			{
				num2 = Math.Max(1L, num3);
				text = "month";
			}
			else
			{
				num2 = num3 / 12L;
				text = "year";
			}
		}
		return string.Concat(new string[]
		{
			num2.ToString(),
			" ",
			text,
			(num2 == 1L) ? string.Empty : "s",
			" ago"
		});
	}

	// Token: 0x06004616 RID: 17942 RVA: 0x001C5018 File Offset: 0x001C3218
	internal static string smethod_8(int int_5)
	{
		return (int_5 / 60).ToString() + ":" + (int_5 % 60).ToString("00", CultureInfo.InvariantCulture);
	}

	// Token: 0x06004617 RID: 17943 RVA: 0x001C5054 File Offset: 0x001C3254
	internal static string Emote(string string_4, string string_5)
	{
		string text = Class124.Emote(string_4);
		if (text.Length <= 0)
		{
			return string_5;
		}
		return text;
	}

	// Token: 0x06004618 RID: 17944 RVA: 0x001C5074 File Offset: 0x001C3274
	internal static string smethod_9(string string_4)
	{
		string text = Class124.Emote(string_4);
		int num = text.LastIndexOf(':');
		if (num <= 0)
		{
			return null;
		}
		return text.Substring(num + 1).TrimEnd(new char[]
		{
			'>'
		});
	}

	// Token: 0x06004619 RID: 17945 RVA: 0x001C50B0 File Offset: 0x001C32B0
	internal static string smethod_10(string string_4)
	{
		string text = Class126.smethod_9(string_4);
		if (text == null)
		{
			return null;
		}
		return "https://cdn.discordapp.com/emojis/" + text + ".png";
	}

	// Token: 0x0600461A RID: 17946 RVA: 0x00031D4A File Offset: 0x0002FF4A
	internal static string smethod_11(string string_4)
	{
		return Class126.Emote((string_4.Length == 1) ? (string_4 + "_") : string_4, string_4);
	}

	// Token: 0x0600461B RID: 17947 RVA: 0x00031D69 File Offset: 0x0002FF69
	internal static string smethod_12(string string_4)
	{
		if (string_4 == "X" || string_4 == "XH")
		{
			return "SS";
		}
		if (!(string_4 == "SH"))
		{
			return string_4;
		}
		return "S";
	}

	// Token: 0x0600461C RID: 17948 RVA: 0x001C50DC File Offset: 0x001C32DC
	internal static GClass499 smethod_13(string string_4, string string_5 = "osu_std")
	{
		GClass499 gclass = new GClass499();
		gclass["text"] = string_4;
		GClass499 gclass2 = gclass;
		string text = Class126.smethod_10(string_5);
		if (text != null)
		{
			gclass2["icon_url"] = text;
		}
		return gclass2;
	}

	// Token: 0x0600461D RID: 17949 RVA: 0x00031D9F File Offset: 0x0002FF9F
	internal static GEnum148 smethod_14(GEnum148 genum148_0)
	{
		if ((genum148_0 & GEnum148.Nightcore) != GEnum148.None)
		{
			genum148_0 &= ~GEnum148.DoubleTime;
		}
		if ((genum148_0 & GEnum148.Perfect) != GEnum148.None)
		{
			genum148_0 &= ~GEnum148.SuddenDeath;
		}
		return genum148_0;
	}

	// Token: 0x0600461E RID: 17950 RVA: 0x001C511C File Offset: 0x001C331C
	internal static List<string> smethod_15(Class80.Class81 class81_0)
	{
		GEnum148 mods = Class126.smethod_14(class81_0.genum148_0);
		List<string> list = (from keyValuePair_0 in Class126.keyValuePair_0
		where (mods & keyValuePair_0.Key) > GEnum148.None
		select keyValuePair_0.Value).ToList<string>();
		if (class81_0.dictionary_0 != null)
		{
			list.Add("DA");
		}
		foreach (string item in (class81_0.list_0 ?? new List<string>()))
		{
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	// Token: 0x0600461F RID: 17951 RVA: 0x001C51F0 File Offset: 0x001C33F0
	internal static string smethod_16(Class80.Class81 class81_0)
	{
		List<string> list = Class126.smethod_15(class81_0);
		if (list.Count <= 0)
		{
			return "NM";
		}
		return string.Concat(list);
	}

	// Token: 0x06004620 RID: 17952 RVA: 0x001C521C File Offset: 0x001C341C
	internal static string smethod_17(Class80.Class81 class81_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string text in Class126.smethod_15(class81_0))
		{
			stringBuilder.Append(text);
			if (class81_0.nullable_0 != null && (text == "DT" || text == "NC" || text == "HT"))
			{
				stringBuilder.Append('(').Append(Class126.smethod_0(class81_0.nullable_0.Value)).Append("x)");
			}
		}
		if (stringBuilder.Length <= 0)
		{
			return "NM";
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06004621 RID: 17953 RVA: 0x00031DC0 File Offset: 0x0002FFC0
	internal static int smethod_18(Class80.Class81 class81_0)
	{
		return Class126.smethod_15(class81_0).Count;
	}

	// Token: 0x06004622 RID: 17954 RVA: 0x00031DCD File Offset: 0x0002FFCD
	internal static GClass1118 smethod_19(Class80.Class81 class81_0)
	{
		if (class81_0.dictionary_0 != null && class81_0.dictionary_0.Count > 0)
		{
			return new GClass1118(class81_0.dictionary_0, class81_0.bool_1);
		}
		return null;
	}

	// Token: 0x06004623 RID: 17955 RVA: 0x00031DF8 File Offset: 0x0002FFF8
	internal static GClass1123 smethod_20(Class80.Class81 class81_0)
	{
		if (class81_0.nullable_0 == null)
		{
			return null;
		}
		return new GClass1123(class81_0.nullable_0.Value, class81_0.bool_0);
	}

	// Token: 0x06004624 RID: 17956 RVA: 0x00031E1F File Offset: 0x0003001F
	internal static double smethod_21(Class80.Class81 class81_0)
	{
		return GClass1124.smethod_16(class81_0.genum148_0, Class126.smethod_20(class81_0));
	}

	// Token: 0x06004625 RID: 17957 RVA: 0x00031E32 File Offset: 0x00030032
	internal static double smethod_22(Class80.Class81 class81_0, GEnum170 genum170_0)
	{
		GClass1118 gclass = Class126.smethod_19(class81_0);
		return Class126.smethod_24(genum170_0, (double)((gclass != null) ? gclass.Apply(genum170_0, Class126.smethod_23(class81_0, genum170_0)) : Class126.smethod_23(class81_0, genum170_0)), class81_0.genum148_0, Class126.smethod_21(class81_0));
	}

	// Token: 0x06004626 RID: 17958 RVA: 0x001C52E8 File Offset: 0x001C34E8
	private static float smethod_23(Class80.Class81 class81_0, GEnum170 genum170_0)
	{
		switch (genum170_0)
		{
		case GEnum170.CircleSize:
			return class81_0.float_0;
		case GEnum170.OverallDifficulty:
			return class81_0.float_2;
		case GEnum170.ApproachRate:
			return class81_0.float_1;
		}
		return class81_0.float_3;
	}

	// Token: 0x06004627 RID: 17959 RVA: 0x001C5330 File Offset: 0x001C3530
	private static double smethod_24(GEnum170 genum170_0, double double_0, GEnum148 genum148_0, double double_1)
	{
		if ((genum148_0 & GEnum148.Easy) != GEnum148.None)
		{
			double_0 = Math.Max(0.0, double_0 / 2.0);
		}
		if ((genum148_0 & GEnum148.HardRock) != GEnum148.None)
		{
			double_0 = Math.Min(10.0, double_0 * ((genum170_0 == GEnum170.CircleSize) ? 1.3 : 1.4));
		}
		if (double_1 == 1.0)
		{
			return double_0;
		}
		if (genum170_0 == GEnum170.ApproachRate)
		{
			double num = ((double_0 > 5.0) ? (1200.0 - 150.0 * (double_0 - 5.0)) : (1200.0 + 120.0 * (5.0 - double_0))) / double_1;
			if (num <= 1200.0)
			{
				return 5.0 + (1200.0 - num) / 150.0;
			}
			return 5.0 - (num - 1200.0) / 120.0;
		}
		else
		{
			if (genum170_0 == GEnum170.OverallDifficulty)
			{
				return (80.0 - (80.0 - 6.0 * double_0) / double_1) / 6.0;
			}
			return double_0;
		}
	}

	// Token: 0x06004628 RID: 17960 RVA: 0x001C5470 File Offset: 0x001C3670
	internal static string smethod_25(Class80.Class81 class81_0, GEnum170 genum170_0, string string_4)
	{
		double num = Class126.smethod_22(class81_0, genum170_0);
		string text = string_4 + ": " + Class126.smethod_0(num);
		if (class81_0.dictionary_0 != null && class81_0.dictionary_0.ContainsKey(genum170_0))
		{
			double value = Class126.smethod_24(genum170_0, (double)Class126.smethod_23(class81_0, genum170_0), class81_0.genum148_0, Class126.smethod_21(class81_0));
			if (Math.Round(num, 2) > Math.Round(value, 2))
			{
				text += "⬆";
			}
			else if (Math.Round(num, 2) < Math.Round(value, 2))
			{
				text += "⬇";
			}
		}
		return text;
	}

	// Token: 0x06004629 RID: 17961 RVA: 0x00031E67 File Offset: 0x00030067
	internal static double smethod_26(Class80.Class81 class81_0)
	{
		return class81_0.double_1 * Class126.smethod_21(class81_0);
	}

	// Token: 0x0600462A RID: 17962 RVA: 0x00031E76 File Offset: 0x00030076
	internal static double smethod_27(Class80.Class81 class81_0)
	{
		return (double)class81_0.int_12 / Class126.smethod_21(class81_0);
	}

	// Token: 0x0600462B RID: 17963 RVA: 0x001C5504 File Offset: 0x001C3704
	internal static bool smethod_28(Class80.Class81 class81_0)
	{
		if (!class81_0.bool_2 || class81_0.int_7 > 0)
		{
			return false;
		}
		int int_ = class81_0.int_9;
		switch (class81_0.genum149_0)
		{
		case GEnum149.Taiko:
		case GEnum149.OsuMania:
			return true;
		case GEnum149.CatchTheBeat:
			return int_ > 0 && class81_0.int_8 == int_;
		default:
			return int_ > 0 && class81_0.int_8 >= int_ - Math.Max(int_ / 500, 4);
		}
	}

	// Token: 0x0600462C RID: 17964 RVA: 0x00031E86 File Offset: 0x00030086
	private static bool smethod_29(Class80.Class81 class81_0)
	{
		return class81_0.nullable_4 != null && class81_0.nullable_3 != null && (class81_0.int_9 > 0 || class81_0.genum149_0 == GEnum149.OsuMania);
	}

	// Token: 0x0600462D RID: 17965 RVA: 0x001C5578 File Offset: 0x001C3778
	internal static void smethod_30(Class80.Class81 class81_0, GClass1127 gclass1127_0)
	{
		Class82.Struct3 struct3_ = Class126.smethod_31(class81_0);
		double value = class81_0.nullable_1.GetValueOrDefault();
		if (class81_0.nullable_1 == null)
		{
			value = Class82.smethod_11(gclass1127_0, struct3_);
			class81_0.nullable_1 = new double?(value);
		}
		double? nullable_ = class81_0.nullable_2;
		if (nullable_ == null)
		{
			Class82.Struct3 @struct;
			class81_0.nullable_2 = Class126.Unchoke(gclass1127_0, struct3_, out @struct);
		}
		value = class81_0.nullable_3.GetValueOrDefault();
		if (class81_0.nullable_3 == null)
		{
			value = Class82.smethod_5(gclass1127_0, class81_0.genum148_0);
			class81_0.nullable_3 = new double?(value);
		}
		value = class81_0.nullable_4.GetValueOrDefault();
		if (class81_0.nullable_4 == null)
		{
			value = Class82.StarRating(gclass1127_0);
			class81_0.nullable_4 = new double?(value);
		}
		GClass1129 gclass = gclass1127_0 as GClass1129;
		if (gclass == null)
		{
			GClass1128 gclass2 = gclass1127_0 as GClass1128;
			if (gclass2 == null)
			{
				GClass1131 gclass3 = gclass1127_0 as GClass1131;
				if (gclass3 == null)
				{
					GClass1130 gclass4 = gclass1127_0 as GClass1130;
					if (gclass4 == null)
					{
						return;
					}
					if (class81_0.int_10 <= 0)
					{
						class81_0.int_10 = gclass4.int_0;
					}
				}
				else
				{
					if (class81_0.int_9 <= 0)
					{
						class81_0.int_9 = gclass3.int_0;
					}
					if (class81_0.int_10 <= 0)
					{
						class81_0.int_10 = gclass3.int_0;
						return;
					}
				}
			}
			else
			{
				if (class81_0.int_9 <= 0)
				{
					class81_0.int_9 = gclass2.int_0;
				}
				if (class81_0.int_10 <= 0)
				{
					class81_0.int_10 = gclass2.int_0;
					return;
				}
			}
		}
		else
		{
			if (class81_0.int_9 <= 0)
			{
				class81_0.int_9 = ((gclass.int_1 > 0) ? gclass.int_1 : gclass.int_0);
			}
			if (class81_0.int_10 <= 0)
			{
				class81_0.int_10 = gclass.int_2 + gclass.int_3 + gclass.int_4;
				return;
			}
		}
	}

	// Token: 0x0600462E RID: 17966 RVA: 0x001C5740 File Offset: 0x001C3940
	internal static Class82.Struct3 smethod_31(Class80.Class81 class81_0)
	{
		return new Class82.Struct3
		{
			genum148_0 = class81_0.genum148_0,
			int_0 = class81_0.int_2,
			int_1 = class81_0.int_3,
			int_2 = class81_0.int_4,
			int_3 = class81_0.int_5,
			int_4 = class81_0.int_6,
			int_5 = class81_0.int_7,
			int_6 = class81_0.int_8,
			long_0 = class81_0.long_0,
			bool_0 = class81_0.bool_4
		};
	}

	// Token: 0x0600462F RID: 17967 RVA: 0x001C57D8 File Offset: 0x001C39D8
	internal static double? Unchoke(GClass1127 gclass1127_0, Class82.Struct3 struct3_0, out Class82.Struct3 struct3_1)
	{
		struct3_1 = struct3_0;
		struct3_1.int_5 = 0;
		struct3_1.bool_1 = true;
		struct3_1.long_0 = 0L;
		GClass1129 gclass = gclass1127_0 as GClass1129;
		if (gclass == null)
		{
			GClass1128 gclass2 = gclass1127_0 as GClass1128;
			if (gclass2 == null)
			{
				GClass1131 gclass3 = gclass1127_0 as GClass1131;
				if (gclass3 == null)
				{
					return null;
				}
				int num = struct3_0.int_0 + struct3_0.int_1 + struct3_0.int_5;
				int num2 = Math.Max(0, gclass3.int_0 - num);
				int num3 = Math.Max(0, num2 - Math.Max(0, gclass3.int_2 - struct3_0.int_1));
				int num4 = num2 - num3;
				struct3_1.int_0 = struct3_0.int_0 + num3;
				struct3_1.int_1 = struct3_0.int_1 + num4;
				struct3_1.int_4 = struct3_0.int_4;
				struct3_1.int_2 = Math.Max(0, gclass3.int_3 - struct3_0.int_4);
				struct3_1.int_6 = gclass3.int_0;
			}
			else
			{
				Class126.smethod_32(gclass2.int_0, struct3_0, ref struct3_1);
				struct3_1.int_6 = gclass2.int_0;
			}
		}
		else
		{
			Class126.smethod_32(gclass.int_2 + gclass.int_3 + gclass.int_4, struct3_0, ref struct3_1);
			struct3_1.int_6 = gclass.int_0;
		}
		return new double?(Class82.smethod_11(gclass1127_0, struct3_1));
	}

	// Token: 0x06004630 RID: 17968 RVA: 0x001C5928 File Offset: 0x001C3B28
	private static void smethod_32(int int_5, Class82.Struct3 struct3_0, ref Class82.Struct3 struct3_1)
	{
		int num = struct3_0.int_0 + struct3_0.int_1 + struct3_0.int_2 + struct3_0.int_5;
		int num2 = struct3_0.int_0 + Math.Max(0, int_5 - num);
		int num3 = Math.Max(1, int_5 - struct3_0.int_5);
		int num4 = (int)Math.Ceiling((1.0 - (double)num2 / (double)num3) * (double)struct3_0.int_5);
		struct3_1.int_0 = num2 + Math.Max(0, struct3_0.int_5 - num4);
		struct3_1.int_1 = struct3_0.int_1 + num4;
		struct3_1.int_2 = struct3_0.int_2;
	}

	// Token: 0x06004631 RID: 17969 RVA: 0x001C59C0 File Offset: 0x001C3BC0
	internal static string Grade(int int_5, int int_6, int int_7, int int_8, GEnum148 genum148_0)
	{
		int num = int_5 + int_6 + int_7 + int_8;
		if (num == 0)
		{
			return "D";
		}
		bool flag = (genum148_0 & (GEnum148.Hidden | GEnum148.Flashlight | GEnum148.FadeIn)) > GEnum148.None;
		double num2 = (double)int_5 / (double)num;
		double num3 = (double)int_7 / (double)num;
		if (int_5 == num)
		{
			if (!flag)
			{
				return "X";
			}
			return "XH";
		}
		else if (num2 > 0.9 && num3 <= 0.01 && int_8 == 0)
		{
			if (!flag)
			{
				return "S";
			}
			return "SH";
		}
		else
		{
			if ((num2 > 0.8 && int_8 == 0) || num2 > 0.9)
			{
				return "A";
			}
			if ((num2 > 0.7 && int_8 == 0) || num2 > 0.8)
			{
				return "B";
			}
			if (num2 <= 0.6)
			{
				return "D";
			}
			return "C";
		}
	}

	// Token: 0x06004632 RID: 17970 RVA: 0x001C5A8C File Offset: 0x001C3C8C
	internal static double Accuracy(int int_5, int int_6, int int_7, int int_8)
	{
		int num = int_5 + int_6 + int_7 + int_8;
		if (num <= 0)
		{
			return 0.0;
		}
		return 100.0 * (300.0 * (double)int_5 + 100.0 * (double)int_6 + 50.0 * (double)int_7) / (300.0 * (double)num);
	}

	// Token: 0x06004633 RID: 17971 RVA: 0x001C5AEC File Offset: 0x001C3CEC
	internal static bool smethod_33(Class80.Class81 class81_0, GClass1051 gclass1051_0, GClass934 gclass934_0, Class126.Class128 class128_0)
	{
		if (Class126.smethod_29(class81_0))
		{
			return true;
		}
		if (!Class82.smethod_0(gclass1051_0, class81_0.genum149_0))
		{
			return false;
		}
		Action action = class128_0.method_0();
		GClass1127 gclass = (gclass934_0 != null) ? Class82.smethod_3(gclass934_0, gclass1051_0, action) : Class82.smethod_4(gclass1051_0, class81_0.genum149_0, class81_0.genum148_0, Class126.smethod_19(class81_0), Class126.smethod_20(class81_0), action);
		if (gclass == null)
		{
			if ((gclass934_0 != null) ? Class82.HasFailed(gclass934_0, gclass1051_0) : Class82.HasFailed(gclass1051_0, class81_0.genum149_0, class81_0.genum148_0, Class126.smethod_19(class81_0), Class126.smethod_20(class81_0)))
			{
				action();
			}
			return false;
		}
		action();
		Class126.smethod_30(class81_0, gclass);
		return true;
	}

	// Token: 0x06004634 RID: 17972 RVA: 0x001C5B8C File Offset: 0x001C3D8C
	internal static void smethod_34(Class80.Class81 class81_0, GClass1051 gclass1051_0, GClass934 gclass934_0)
	{
		if (!Class126.smethod_29(class81_0) && Class82.smethod_0(gclass1051_0, class81_0.genum149_0))
		{
			GClass1127 gclass = (gclass934_0 != null) ? Class82.smethod_3(gclass934_0, gclass1051_0, null) : Class82.smethod_4(gclass1051_0, class81_0.genum149_0, class81_0.genum148_0, Class126.smethod_19(class81_0), Class126.smethod_20(class81_0), null);
			if (gclass != null)
			{
				Class126.smethod_30(class81_0, gclass);
			}
			return;
		}
	}

	// Token: 0x06004635 RID: 17973 RVA: 0x001C5BE8 File Offset: 0x001C3DE8
	internal static double smethod_35(Class80.Class81 class81_0, GClass1051 gclass1051_0)
	{
		if (class81_0.nullable_4 != null)
		{
			return class81_0.nullable_4.Value;
		}
		if (gclass1051_0 != null && class81_0.nullable_0 == null && (class81_0.dictionary_0 == null || class81_0.dictionary_0.Count <= 0))
		{
			double result;
			try
			{
				result = gclass1051_0.method_17(class81_0.genum149_0, class81_0.genum148_0);
			}
			catch (Exception)
			{
				result = 0.0;
			}
			return result;
		}
		return 0.0;
	}

	// Token: 0x06004636 RID: 17974 RVA: 0x001C5C74 File Offset: 0x001C3E74
	internal static string smethod_36(Class80.Class81 class81_0)
	{
		string text = string.IsNullOrEmpty(class81_0.string_2) ? Class126.smethod_4(class81_0.string_3) : (Class126.smethod_4(class81_0.string_2) + " - " + Class126.smethod_4(class81_0.string_3));
		if (!string.IsNullOrEmpty(class81_0.string_4))
		{
			return text + " [" + Class126.smethod_4(class81_0.string_4) + "]";
		}
		return text;
	}

	// Token: 0x06004637 RID: 17975 RVA: 0x001C5CE8 File Offset: 0x001C3EE8
	internal static string smethod_37(Class80.Class81 class81_0)
	{
		string text = Class126.smethod_4(class81_0.string_3);
		if (!string.IsNullOrEmpty(class81_0.string_4))
		{
			return text + " [" + Class126.smethod_4(class81_0.string_4) + "]";
		}
		return text;
	}

	// Token: 0x06004638 RID: 17976 RVA: 0x001C5D2C File Offset: 0x001C3F2C
	internal static string smethod_38(Class80.Class81 class81_0)
	{
		string text = class81_0.string_2 ?? string.Empty;
		string text2 = class81_0.string_3 ?? string.Empty;
		string text3 = class81_0.string_4 ?? string.Empty;
		if (text3.Length == 0)
		{
			return Class126.smethod_4((text2.Length <= 42) ? text2 : (text2.Substring(0, 39) + "..."));
		}
		if (text.Length + text2.Length + text3.Length + 6 <= 42)
		{
			return string.Concat(new string[]
			{
				Class126.smethod_4(text),
				" - ",
				Class126.smethod_4(text2),
				" [",
				Class126.smethod_4(text3),
				"]"
			});
		}
		if (text2.Length + text3.Length + 3 <= 42)
		{
			return Class126.smethod_4(text2) + " [" + Class126.smethod_4(text3) + "]";
		}
		if (text3.Length <= 18)
		{
			return Class126.smethod_4(Class126.smethod_58(text2, 42 - text3.Length - 3 - 3)) + " [" + Class126.smethod_4(text3) + "]";
		}
		if (text2.Length <= 18)
		{
			return Class126.smethod_4(text2) + " [" + Class126.smethod_4(Class126.smethod_58(text3, 42 - text2.Length - 3 - 3)) + "]";
		}
		return Class126.smethod_4(Class126.smethod_58(text2, Math.Max(15, 16))) + " [" + Class126.smethod_4(Class126.smethod_58(text3, Math.Max(15, 16))) + "]";
	}

	// Token: 0x06004639 RID: 17977 RVA: 0x00031EB8 File Offset: 0x000300B8
	internal static GEnum149 smethod_39(string string_4, GEnum149 genum149_0)
	{
		if (string_4 == "osu")
		{
			return GEnum149.Osu;
		}
		if (string_4 == "taiko")
		{
			return GEnum149.Taiko;
		}
		if (string_4 == "ctb")
		{
			return GEnum149.CatchTheBeat;
		}
		if (!(string_4 == "mania"))
		{
			return genum149_0;
		}
		return GEnum149.OsuMania;
	}

	// Token: 0x0600463A RID: 17978 RVA: 0x00031EF7 File Offset: 0x000300F7
	internal static string smethod_40(GEnum149 genum149_0)
	{
		switch (genum149_0)
		{
		case GEnum149.Taiko:
			return "Taiko";
		case GEnum149.CatchTheBeat:
			return "Catch";
		case GEnum149.OsuMania:
			return "Mania";
		default:
			return "osu!";
		}
	}

	// Token: 0x0600463B RID: 17979 RVA: 0x00031F24 File Offset: 0x00030124
	internal static string smethod_41(GEnum149 genum149_0)
	{
		switch (genum149_0)
		{
		case GEnum149.Taiko:
			return "taiko ";
		case GEnum149.CatchTheBeat:
			return "ctb ";
		case GEnum149.OsuMania:
			return "mania ";
		default:
			return string.Empty;
		}
	}

	// Token: 0x0600463C RID: 17980 RVA: 0x00031F51 File Offset: 0x00030151
	internal static string smethod_42(GEnum149 genum149_0)
	{
		switch (genum149_0)
		{
		case GEnum149.Taiko:
			return "osu_taiko";
		case GEnum149.CatchTheBeat:
			return "osu_ctb";
		case GEnum149.OsuMania:
			return "osu_mania";
		default:
			return "osu_std";
		}
	}

	// Token: 0x0600463D RID: 17981 RVA: 0x001C5EC8 File Offset: 0x001C40C8
	internal static string smethod_43(Class80.Class81 class81_0)
	{
		GEnum149 genum149_ = class81_0.genum149_0;
		if (genum149_ == GEnum149.Taiko)
		{
			return string.Concat(new string[]
			{
				"{",
				class81_0.int_2.ToString(),
				"/",
				class81_0.int_3.ToString(),
				"/",
				class81_0.int_7.ToString(),
				"}"
			});
		}
		if (genum149_ != GEnum149.OsuMania)
		{
			return string.Concat(new string[]
			{
				"{",
				class81_0.int_2.ToString(),
				"/",
				class81_0.int_3.ToString(),
				"/",
				class81_0.int_4.ToString(),
				"/",
				class81_0.int_7.ToString(),
				"}"
			});
		}
		return string.Concat(new string[]
		{
			"{",
			class81_0.int_5.ToString(),
			"/",
			class81_0.int_2.ToString(),
			"/",
			class81_0.int_6.ToString(),
			"/",
			class81_0.int_3.ToString(),
			"/",
			class81_0.int_4.ToString(),
			"/",
			class81_0.int_7.ToString(),
			"}"
		});
	}

	// Token: 0x0600463E RID: 17982 RVA: 0x001C6048 File Offset: 0x001C4248
	internal static string Keys(Class80.Class81 class81_0, GClass1051 gclass1051_0)
	{
		string text = (from keyValuePair_0 in Class126.keyValuePair_0
		where (class81_0.genum148_0 & keyValuePair_0.Key) != GEnum148.None && keyValuePair_0.Value.EndsWith("K", StringComparison.Ordinal)
		select keyValuePair_0.Value).FirstOrDefault<string>();
		if (text != null)
		{
			return "[" + text + "]";
		}
		return "[" + ((gclass1051_0 != null) ? GClass1005.smethod_3(gclass1051_0, class81_0.genum148_0) : ((int)Math.Round((double)class81_0.float_0))).ToString() + "K]";
	}

	// Token: 0x0600463F RID: 17983 RVA: 0x001C60F8 File Offset: 0x001C42F8
	private static GClass934 smethod_44(GEnum149 genum149_0, Class82.Struct3 struct3_0)
	{
		GClass934 gclass = GClass941.Create(genum149_0, string.Empty, null, false);
		gclass.bool_1 = true;
		gclass.gclass615_0 = struct3_0.genum148_0;
		gclass.ushort_1 = (ushort)Math.Max(0, Math.Min(65535, struct3_0.int_0));
		gclass.ushort_0 = (ushort)Math.Max(0, Math.Min(65535, struct3_0.int_1));
		gclass.ushort_2 = (ushort)Math.Max(0, Math.Min(65535, struct3_0.int_2));
		gclass.ushort_3 = (ushort)Math.Max(0, Math.Min(65535, struct3_0.int_3));
		gclass.ushort_4 = (ushort)Math.Max(0, Math.Min(65535, struct3_0.int_4));
		gclass.ushort_5 = (ushort)Math.Max(0, Math.Min(65535, struct3_0.int_5));
		gclass.int_0 = (int)((ushort)Math.Max(0, Math.Min(65535, struct3_0.int_6)));
		return gclass;
	}

	// Token: 0x06004640 RID: 17984 RVA: 0x001C61F8 File Offset: 0x001C43F8
	internal static string Grade(GEnum149 genum149_0, Class82.Struct3 struct3_0)
	{
		return Class126.smethod_44(genum149_0, struct3_0).CalculateGrade().ToString();
	}

	// Token: 0x06004641 RID: 17985 RVA: 0x00031F7E File Offset: 0x0003017E
	internal static double Accuracy(GEnum149 genum149_0, Class82.Struct3 struct3_0)
	{
		return (double)Class126.smethod_44(genum149_0, struct3_0).CalculateAccuracy() * 100.0;
	}

	// Token: 0x170002FB RID: 763
	// (get) Token: 0x06004642 RID: 17986 RVA: 0x000260CF File Offset: 0x000242CF
	internal static string ProfileName
	{
		get
		{
			return GClass1486.gclass1494_23.GetValue() ?? string.Empty;
		}
	}

	// Token: 0x06004643 RID: 17987 RVA: 0x001C6220 File Offset: 0x001C4420
	internal static GClass499 Author(GEnum149 genum149_0 = GEnum149.Osu)
	{
		string profileName = Class126.ProfileName;
		Class62.Class63 @class = Class62.smethod_3(genum149_0);
		double num = (@class != null) ? @class.double_0 : 0.0;
		string text = Class62.smethod_10(profileName);
		string str = profileName + ": " + Class126.smethod_2(num) + "pp";
		int? num2 = Class62.smethod_75(num, null, new GEnum149?(genum149_0));
		int? num3 = Class60.Get(text, num, null, genum149_0);
		List<string> list = new List<string>();
		if (num2 != null && num2.Value > 0)
		{
			list.Add("#" + Class126.smethod_3((long)num2.Value));
		}
		if (num3 != null && num3.Value > 0)
		{
			list.Add(text.ToUpperInvariant() + Class126.smethod_3((long)num3.Value));
		}
		if (list.Count > 0)
		{
			str = str + " (" + string.Join(" ", list) + ")";
		}
		GClass499 gclass = new GClass499();
		gclass["name"] = str;
		GClass499 gclass2 = gclass;
		if (Class57.smethod_0(text))
		{
			gclass2["icon_url"] = "https://osuflags.omkserver.nl/" + text.ToUpperInvariant() + "-256.png";
		}
		return gclass2;
	}

	// Token: 0x06004644 RID: 17988 RVA: 0x001C635C File Offset: 0x001C455C
	internal static void smethod_45(Class126.Class128 class128_0, GEnum149 genum149_0 = GEnum149.Osu)
	{
		Class62.Class63 @class = Class62.smethod_3(genum149_0);
		double num = (@class != null) ? @class.double_0 : 0.0;
		Action action = class128_0.method_0();
		if (Class62.smethod_75(num, action, new GEnum149?(genum149_0)) != null || Class70.smethod_2(num, genum149_0))
		{
			action();
		}
		string text = Class62.smethod_10(Class126.ProfileName);
		Action action2 = class128_0.method_0();
		if (Class60.Get(text, num, action2, genum149_0) != null || Class60.smethod_2(text, num, genum149_0))
		{
			action2();
		}
	}

	// Token: 0x06004645 RID: 17989 RVA: 0x001C63E8 File Offset: 0x001C45E8
	internal static byte[] smethod_46()
	{
		string profileName = Class126.ProfileName;
		byte[] result;
		try
		{
			if (!Class78.smethod_1(profileName))
			{
				result = null;
			}
			else
			{
				string path = Class78.smethod_0(profileName);
				DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(path);
				if (Class126.byte_0 == null || Class126.string_2 != profileName || Class126.dateTime_0 != lastWriteTimeUtc)
				{
					Class126.byte_0 = File.ReadAllBytes(path);
					Class126.string_2 = profileName;
					Class126.dateTime_0 = lastWriteTimeUtc;
				}
				result = Class126.byte_0;
			}
		}
		catch (Exception)
		{
			result = null;
		}
		return result;
	}

	// Token: 0x06004646 RID: 17990 RVA: 0x001C646C File Offset: 0x001C466C
	internal static string Origin(GClass499 gclass499_0)
	{
		string str = ((string)gclass499_0["guild_id"]) ?? "@me";
		string str2 = ((string)gclass499_0["channel_id"]) ?? ((string)gclass499_0.SelectToken("channel.id"));
		return "https://discord.com/channels/" + str + "/" + str2;
	}

	// Token: 0x06004647 RID: 17991 RVA: 0x001C64CC File Offset: 0x001C46CC
	internal static Class126.Class127 smethod_47(int int_5)
	{
		Class126.smethod_54();
		Class126.Class127 result;
		if (!Class126.dictionary_0.TryGetValue(int_5, out result))
		{
			return null;
		}
		return result;
	}

	// Token: 0x06004648 RID: 17992 RVA: 0x001C64F0 File Offset: 0x001C46F0
	internal static void smethod_48(int int_5, Class126.Class128 class128_0)
	{
		Class126.smethod_54();
		if (int_5 <= 0 || GClass516.FullyOffline)
		{
			return;
		}
		Class126.Class127 @class;
		if (Class126.dictionary_0.TryGetValue(int_5, out @class) && (@class.int_0 == 1 || @class.int_0 == 2 || @class.int_0 == 4 || DateTime.UtcNow - @class.dateTime_0 < Class126.timeSpan_0))
		{
			return;
		}
		Action item = class128_0.method_0();
		List<Action> list;
		if (!Class126.dictionary_1.TryGetValue(int_5, out list))
		{
			list = (Class126.dictionary_1[int_5] = new List<Action>());
		}
		list.Add(item);
		if (Class126.hashSet_0.Add(int_5))
		{
			Class126.queue_0.Enqueue(int_5);
			Class126.smethod_49();
		}
	}

	// Token: 0x06004649 RID: 17993 RVA: 0x001C65A8 File Offset: 0x001C47A8
	private static void smethod_49()
	{
		while (Class126.int_4 < 4 && Class126.queue_0.Count > 0)
		{
			Class126.int_4++;
			int int_ = Class126.queue_0.Dequeue();
			IEnumerable<GInterface52> source = GClass1290.smethod_0();
			Func<GInterface52, bool> predicate;
			if ((predicate = Class126.<>O.<0>__CanLookUp) == null)
			{
				predicate = (Class126.<>O.<0>__CanLookUp = new Func<GInterface52, bool>(Class126.smethod_51));
			}
			Class126.smethod_52(int_, source.FirstOrDefault(predicate));
		}
	}

	// Token: 0x0600464A RID: 17994 RVA: 0x001C6610 File Offset: 0x001C4810
	internal static int Approved(Class80.Class81 class81_0, GClass1051 gclass1051_0)
	{
		Class126.Class127 @class = Class126.smethod_47(class81_0.int_0);
		if (@class != null && @class.int_0 != -2147483648)
		{
			return @class.int_0;
		}
		switch ((gclass1051_0 != null) ? gclass1051_0.genum215_0 : ((GEnum215)0))
		{
		case (GEnum215)2:
			return 0;
		case (GEnum215)4:
			return 1;
		case (GEnum215)5:
			return 2;
		case (GEnum215)6:
			return 3;
		case (GEnum215)7:
			return 4;
		}
		return int.MinValue;
	}

	// Token: 0x0600464B RID: 17995 RVA: 0x001C6680 File Offset: 0x001C4880
	internal static string smethod_50(int int_5)
	{
		switch (int_5)
		{
		case -2:
			return "Graveyard";
		case -1:
			return "WIP";
		case 0:
			return "Pending";
		case 1:
			return "Ranked";
		case 2:
			return "Approved";
		case 3:
			return "Qualified";
		case 4:
			return "Loved";
		default:
			return null;
		}
	}

	// Token: 0x0600464C RID: 17996 RVA: 0x00031F97 File Offset: 0x00030197
	private static bool smethod_51(GInterface52 ginterface52_0)
	{
		return ginterface52_0.GetBeatmapInfoUrl(1) != null;
	}

	// Token: 0x0600464D RID: 17997 RVA: 0x001C66E0 File Offset: 0x001C48E0
	private static void smethod_52(int int_5, GInterface52 ginterface52_0)
	{
		if (ginterface52_0 == null)
		{
			Class126.smethod_53(int_5, null);
			return;
		}
		GClass1298 gclass = new GClass1298(ginterface52_0.GetBeatmapInfoUrl(int_5), Array.Empty<object>());
		gclass.method_8(delegate(GClass1298 gclass1298_0, Exception exception_0)
		{
			Class126.Class127 info = null;
			try
			{
				string text = (exception_0 == null) ? ginterface52_0.ToBeatmapRows(gclass1298_0.method_11(), int_5, null) : null;
				if (text == null && exception_0 != null && GClass1290.smethod_2(exception_0))
				{
					text = "[]";
				}
				if (text != null)
				{
					GClass497 gclass2 = Class123.smethod_5(text) as GClass497;
					if (gclass2 != null)
					{
						GClass495 gclass3 = gclass2.FirstOrDefault<GClass495>();
						info = new Class126.Class127
						{
							int_0 = ((gclass3 == null) ? int.MinValue : ((int?)gclass3["approved"]).GetValueOrDefault(int.MinValue)),
							nullable_0 = ((gclass3 == null) ? null : Class123.Date(gclass3["approved_date"])),
							dateTime_0 = DateTime.UtcNow
						};
					}
				}
			}
			catch (Exception)
			{
			}
			GClass1187.gclass621_0.Schedule(delegate()
			{
				if (info == null)
				{
					GInterface52 mirror = ginterface52_0;
					Func<GInterface52, bool> func_;
					if ((func_ = Class126.<>O.<0>__CanLookUp) == null)
					{
						func_ = (Class126.<>O.<0>__CanLookUp = new Func<GInterface52, bool>(Class126.smethod_51));
					}
					GInterface52 ginterface = GClass1290.Next(mirror, func_);
					if (ginterface != null)
					{
						Class126.smethod_52(int_5, ginterface);
						return;
					}
				}
				if (info == null)
				{
					GClass1479.smethod_4("Discord bot: no mirror answered about beatmap " + int_5.ToString() + ((exception_0 != null) ? (" (" + exception_0.Message + ")") : string.Empty), GEnum206.Runtime, (GEnum245)2);
				}
				Class126.smethod_53(int_5, info);
			}, false);
		});
		gclass.Start();
	}

	// Token: 0x0600464E RID: 17998 RVA: 0x001C6748 File Offset: 0x001C4948
	private static void smethod_53(int int_5, Class126.Class127 class127_0)
	{
		Class126.hashSet_0.Remove(int_5);
		Class126.int_4--;
		Class126.smethod_49();
		if (class127_0 != null)
		{
			Class126.dictionary_0[int_5] = class127_0;
			Class126.bool_0 = true;
		}
		List<Action> list;
		if (Class126.dictionary_1.TryGetValue(int_5, out list))
		{
			Class126.dictionary_1.Remove(int_5);
			foreach (Action action in list)
			{
				action();
			}
		}
		if (Class126.hashSet_0.Count == 0 && Class126.bool_0)
		{
			Class126.smethod_55();
		}
	}

	// Token: 0x170002FC RID: 764
	// (get) Token: 0x0600464F RID: 17999 RVA: 0x00031FA3 File Offset: 0x000301A3
	private static string MapInfoPath
	{
		get
		{
			return GClass515.smethod_1("nekiosu.discord-maps.json");
		}
	}

	// Token: 0x06004650 RID: 18000 RVA: 0x001C67FC File Offset: 0x001C49FC
	private static void smethod_54()
	{
		if (Class126.dictionary_0 != null)
		{
			return;
		}
		Class126.dictionary_0 = new Dictionary<int, Class126.Class127>();
		try
		{
			if (File.Exists(Class126.MapInfoPath))
			{
				foreach (GClass500 gclass in GClass499.Parse(File.ReadAllText(Class126.MapInfoPath, Encoding.UTF8)).Properties())
				{
					int key;
					if (int.TryParse(gclass.Name, NumberStyles.Integer, CultureInfo.InvariantCulture, out key))
					{
						GClass499 gclass2 = gclass.Value as GClass499;
						if (gclass2 != null)
						{
							Class126.dictionary_0[key] = new Class126.Class127
							{
								int_0 = ((int?)gclass2["approved"]).GetValueOrDefault(int.MinValue),
								nullable_0 = Class123.Date(gclass2["ranked"]),
								dateTime_0 = (Class123.Date(gclass2["checked"]) ?? DateTime.MinValue)
							};
						}
					}
				}
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "reading nekiosu.discord-maps.json", GEnum206.Runtime);
		}
	}

	// Token: 0x06004651 RID: 18001 RVA: 0x001C693C File Offset: 0x001C4B3C
	private static void smethod_55()
	{
		Class126.bool_0 = false;
		try
		{
			GClass499 gclass = new GClass499();
			foreach (KeyValuePair<int, Class126.Class127> keyValuePair in Class126.dictionary_0)
			{
				GClass499 gclass2 = gclass;
				string key = keyValuePair.Key.ToString(CultureInfo.InvariantCulture);
				GClass499 gclass3 = new GClass499();
				gclass3["approved"] = keyValuePair.Value.int_0;
				string key2 = "ranked";
				Class126.Class127 value = keyValuePair.Value;
				gclass3[key2] = ((value.nullable_0 != null) ? value.nullable_0.GetValueOrDefault().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) : null);
				gclass3["checked"] = keyValuePair.Value.dateTime_0.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
				gclass2[key] = gclass3;
			}
			byte[] bytes = Encoding.UTF8.GetBytes(gclass.ToString((GEnum20)0, Array.Empty<GClass470>()));
			using (GStream17 gstream = new GStream17(Class126.MapInfoPath))
			{
				gstream.Write(bytes, 0, bytes.Length);
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "saving nekiosu.discord-maps.json", GEnum206.Runtime);
		}
	}

	// Token: 0x06004652 RID: 18002 RVA: 0x001C6AC8 File Offset: 0x001C4CC8
	internal static GClass499 smethod_56(string string_4)
	{
		GClass499 gclass = new GClass499();
		string key = "embeds";
		GClass499 gclass2 = new GClass499();
		gclass2["description"] = string_4;
		gclass2["color"] = 15158332;
		gclass[key] = new GClass497(gclass2);
		return gclass;
	}

	// Token: 0x06004653 RID: 18003 RVA: 0x00031FAF File Offset: 0x000301AF
	internal static void smethod_57(GClass499 gclass499_0, string string_4)
	{
		GClass499 gclass = new GClass499();
		gclass["type"] = 4;
		gclass["data"] = Class126.smethod_56(string_4);
		Class124.smethod_10(gclass499_0, gclass);
	}

	// Token: 0x06004655 RID: 18005 RVA: 0x00031FDE File Offset: 0x000301DE
	[CompilerGenerated]
	internal static string smethod_58(string string_4, int int_5)
	{
		if (string_4.Length > int_5 + 3)
		{
			return string_4.Substring(0, Math.Max(0, int_5)) + "...";
		}
		return string_4;
	}

	// Token: 0x04003344 RID: 13124
	internal const int int_0 = 2067276;

	// Token: 0x04003345 RID: 13125
	internal const int int_1 = 15158332;

	// Token: 0x04003346 RID: 13126
	internal const int int_2 = 8000;

	// Token: 0x04003347 RID: 13127
	internal const string string_0 = "avatar.jpg";

	// Token: 0x04003348 RID: 13128
	internal static readonly KeyValuePair<GEnum148, string>[] keyValuePair_0 = new KeyValuePair<GEnum148, string>[]
	{
		new KeyValuePair<GEnum148, string>(GEnum148.NoFail, "NF"),
		new KeyValuePair<GEnum148, string>(GEnum148.Easy, "EZ"),
		new KeyValuePair<GEnum148, string>(GEnum148.TouchDevice, "TD"),
		new KeyValuePair<GEnum148, string>(GEnum148.Hidden, "HD"),
		new KeyValuePair<GEnum148, string>(GEnum148.HardRock, "HR"),
		new KeyValuePair<GEnum148, string>(GEnum148.SuddenDeath, "SD"),
		new KeyValuePair<GEnum148, string>(GEnum148.DoubleTime, "DT"),
		new KeyValuePair<GEnum148, string>(GEnum148.Relax, "RX"),
		new KeyValuePair<GEnum148, string>(GEnum148.HalfTime, "HT"),
		new KeyValuePair<GEnum148, string>(GEnum148.Nightcore, "NC"),
		new KeyValuePair<GEnum148, string>(GEnum148.Flashlight, "FL"),
		new KeyValuePair<GEnum148, string>(GEnum148.Autoplay, "AT"),
		new KeyValuePair<GEnum148, string>(GEnum148.SpunOut, "SO"),
		new KeyValuePair<GEnum148, string>(GEnum148.Relax2, "AP"),
		new KeyValuePair<GEnum148, string>(GEnum148.Perfect, "PF"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key4, "4K"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key5, "5K"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key6, "6K"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key7, "7K"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key8, "8K"),
		new KeyValuePair<GEnum148, string>(GEnum148.FadeIn, "FI"),
		new KeyValuePair<GEnum148, string>(GEnum148.Random, "RD"),
		new KeyValuePair<GEnum148, string>(GEnum148.Cinema, "CN"),
		new KeyValuePair<GEnum148, string>(GEnum148.Target, "TP"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key9, "9K"),
		new KeyValuePair<GEnum148, string>(GEnum148.KeyCoop, "DS"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key1, "1K"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key3, "3K"),
		new KeyValuePair<GEnum148, string>(GEnum148.Key2, "2K"),
		new KeyValuePair<GEnum148, string>(GEnum148.ScoreV2, "SV2"),
		new KeyValuePair<GEnum148, string>(GEnum148.Mirror, "MR")
	};

	// Token: 0x04003349 RID: 13129
	internal static readonly string[] string_1 = new string[]
	{
		"DA",
		"NL",
		"MR",
		"RD",
		"AL",
		"SG",
		"PR"
	};

	// Token: 0x0400334A RID: 13130
	private static byte[] byte_0;

	// Token: 0x0400334B RID: 13131
	private static string string_2;

	// Token: 0x0400334C RID: 13132
	private static DateTime dateTime_0;

	// Token: 0x0400334D RID: 13133
	private const string string_3 = "nekiosu.discord-maps.json";

	// Token: 0x0400334E RID: 13134
	private static readonly TimeSpan timeSpan_0 = TimeSpan.FromDays(1.0);

	// Token: 0x0400334F RID: 13135
	private static Dictionary<int, Class126.Class127> dictionary_0;

	// Token: 0x04003350 RID: 13136
	private static readonly HashSet<int> hashSet_0 = new HashSet<int>();

	// Token: 0x04003351 RID: 13137
	private static readonly Dictionary<int, List<Action>> dictionary_1 = new Dictionary<int, List<Action>>();

	// Token: 0x04003352 RID: 13138
	private static bool bool_0;

	// Token: 0x04003353 RID: 13139
	private const int int_3 = 4;

	// Token: 0x04003354 RID: 13140
	private static readonly Queue<int> queue_0 = new Queue<int>();

	// Token: 0x04003355 RID: 13141
	private static int int_4;

	// Token: 0x020009C8 RID: 2504
	internal sealed class Class127
	{
		// Token: 0x04003356 RID: 13142
		public int int_0;

		// Token: 0x04003357 RID: 13143
		public DateTime? nullable_0;

		// Token: 0x04003358 RID: 13144
		public DateTime dateTime_0;
	}

	// Token: 0x020009C9 RID: 2505
	internal sealed class Class128
	{
		// Token: 0x06004657 RID: 18007 RVA: 0x00032005 File Offset: 0x00030205
		internal Class128(Action action_1)
		{
			this.action_0 = action_1;
		}

		// Token: 0x06004658 RID: 18008 RVA: 0x0003201B File Offset: 0x0003021B
		internal Action method_0()
		{
			this.int_0++;
			bool called = false;
			return delegate()
			{
				if (called)
				{
					return;
				}
				called = true;
				this.Done();
			};
		}

		// Token: 0x06004659 RID: 18009 RVA: 0x00032049 File Offset: 0x00030249
		internal void Start(int int_1 = 8000)
		{
			GClass1187.gclass621_0.method_1(new GDelegate130(this.Finish), int_1, false);
			this.Done();
		}

		// Token: 0x0600465A RID: 18010 RVA: 0x001C6E4C File Offset: 0x001C504C
		private void Done()
		{
			int num = this.int_0 - 1;
			this.int_0 = num;
			if (num <= 0)
			{
				this.Finish();
			}
		}

		// Token: 0x0600465B RID: 18011 RVA: 0x001C6E74 File Offset: 0x001C5074
		private void Finish()
		{
			if (this.bool_0)
			{
				return;
			}
			this.bool_0 = true;
			try
			{
				this.action_0();
			}
			catch (Exception exception_)
			{
				GClass1479.smethod_3(exception_, "a Discord command", GEnum206.Runtime);
			}
		}

		// Token: 0x04003359 RID: 13145
		private readonly Action action_0;

		// Token: 0x0400335A RID: 13146
		private int int_0 = 1;

		// Token: 0x0400335B RID: 13147
		private bool bool_0;
	}

	// Token: 0x020009CB RID: 2507
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x0400335E RID: 13150
		public static Func<GInterface52, bool> <0>__CanLookUp;
	}
}
