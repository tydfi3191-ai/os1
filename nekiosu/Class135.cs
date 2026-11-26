using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020009EA RID: 2538
internal static class Class135
{
	// Token: 0x060046D3 RID: 18131 RVA: 0x001CAF98 File Offset: 0x001C9198
	internal static GClass499 smethod_0()
	{
		GClass499 gclass = Class125.smethod_1("profile", "Display statistics of a user");
		GClass499 gclass2 = Class125.smethod_2(3, "embed", "Choose an embed type");
		gclass2["choices"] = new GClass497(new ValueTuple<string, string>[]
		{
			new ValueTuple<string, string>("Compact", "compact"),
			new ValueTuple<string, string>("User statistics", "user_stats"),
			new ValueTuple<string, string>("Top100 statistics", "top100_stats"),
			new ValueTuple<string, string>("Top100 mods", "top100_mods"),
			new ValueTuple<string, string>("Top100 mappers", "top100_mappers")
		}.Select(delegate(ValueTuple<string, string> valueTuple_0)
		{
			GClass499 gclass3 = new GClass499();
			gclass3["name"] = valueTuple_0.Item1;
			gclass3["value"] = valueTuple_0.Item2;
			return gclass3;
		}));
		gclass["options"] = new GClass497(new object[]
		{
			Class125.smethod_3(true),
			gclass2
		});
		return gclass;
	}

	// Token: 0x060046D4 RID: 18132 RVA: 0x001CB094 File Offset: 0x001C9294
	internal static void smethod_1(GClass499 gclass499_0)
	{
		Dictionary<string, GClass495> dictionary_ = Class125.Options(gclass499_);
		GEnum149 genum149_ = Class125.Mode(dictionary_);
		Class135.Class136 state = new Class135.Class136
		{
			genum149_0 = genum149_,
			string_0 = (Class125.Text(dictionary_, "embed") ?? "compact"),
			string_1 = Class126.Origin(gclass499_),
			list_0 = Class145.smethod_2(100, genum149_)
		};
		Class129.Start(gclass499_, 1, 1, 0, delegate(Class129.Class130 class130_0, GClass499 gclass499_0)
		{
			Class126.Class128 @class = new Class126.Class128(delegate()
			{
				GClass499 gclass;
				try
				{
					gclass = Class135.smethod_2(state);
				}
				catch (Exception exception_)
				{
					GClass1479.smethod_3(exception_, "building a profile embed", GEnum206.Runtime);
					GClass499 gclass2 = new GClass499();
					gclass2["description"] = "Something went wrong.";
					gclass2["color"] = 15158332;
					gclass = gclass2;
				}
				byte[] array = Class126.smethod_46();
				if (array != null)
				{
					GClass499 gclass3 = gclass;
					string key = "thumbnail";
					GClass499 gclass4 = new GClass499();
					gclass4["url"] = "attachment://avatar.jpg";
					gclass3[key] = gclass4;
				}
				GClass499 gclass5 = new GClass499();
				gclass5["embeds"] = new GClass497(gclass);
				gclass5["components"] = new GClass497(Class129.Menu(class130_0, Class135.valueTuple_0, state.string_0));
				GClass499 gclass499_2 = gclass5;
				Class129.Edit(class130_0, gclass499_0, gclass499_2, (array != null) ? "avatar.jpg" : null, array);
			});
			Class126.smethod_45(@class, state.genum149_0);
			if (state.string_0 == "top100_stats" || state.string_0 == "user_stats")
			{
				foreach (Class139.Class140 class2 in state.list_0)
				{
					Class126.smethod_33(class2.class81_0, class2.gclass1051_0, class2.gclass934_0, @class);
				}
			}
			@class.Start((state.string_0 == "top100_stats") ? 20000 : 8000);
		}, delegate(Class129.Class130 class130_0, string string_0)
		{
			if (Class135.valueTuple_0.Any(([TupleElementNames(new string[]
			{
				"Value",
				"Label",
				"Description"
			})] ValueTuple<string, string, string> valueTuple_0) => valueTuple_0.Item1 == string_0))
			{
				state.string_0 = string_0;
			}
		}, false);
	}

	// Token: 0x060046D5 RID: 18133 RVA: 0x001CB120 File Offset: 0x001C9320
	private static GClass499 smethod_2(Class135.Class136 class136_0)
	{
		foreach (Class139.Class140 @class in class136_0.list_0)
		{
			Class126.smethod_34(@class.class81_0, @class.gclass1051_0, @class.gclass934_0);
		}
		Class62.Class63 class2 = Class62.smethod_3(class136_0.genum149_0);
		string profileName = Class126.ProfileName;
		if (class2 != null)
		{
			Class76.Note(Class62.smethod_4(profileName, class136_0.genum149_0), 0, class2.double_1 * 100.0);
		}
		GClass499 gclass = new GClass499();
		gclass["color"] = 2067276;
		gclass["author"] = Class126.Author(class136_0.genum149_0);
		GClass499 gclass2 = gclass;
		string string_ = class136_0.string_0;
		if (!(string_ == "user_stats"))
		{
			if (!(string_ == "top100_stats"))
			{
				if (!(string_ == "top100_mods"))
				{
					if (!(string_ == "top100_mappers"))
					{
						gclass2["description"] = Class135.Compact(class136_0, class2, profileName);
						Class135.smethod_4(gclass2, class136_0.genum149_0);
					}
					else
					{
						gclass2["description"] = Class135.smethod_3("Top100 mappers", class136_0.genum149_0) + Class135.smethod_13(class136_0.list_0);
					}
				}
				else
				{
					Class135.smethod_11(gclass2, class136_0.list_0, class136_0.genum149_0);
				}
			}
			else
			{
				gclass2["description"] = Class135.smethod_3("Top100 statistics", class136_0.genum149_0) + Class135.smethod_8(class136_0.list_0, class136_0.genum149_0);
			}
		}
		else
		{
			Class135.smethod_6(gclass2, class136_0, class2, profileName);
			Class135.smethod_4(gclass2, class136_0.genum149_0);
		}
		return gclass2;
	}

	// Token: 0x060046D6 RID: 18134 RVA: 0x001CB2F4 File Offset: 0x001C94F4
	private static string smethod_3(string string_0, GEnum149 genum149_0)
	{
		string text = (Class124.OwnerId != null) ? (" for <@" + Class124.OwnerId + ">") : string.Empty;
		return string.Concat(new string[]
		{
			"__**",
			Class126.Emote(Class126.smethod_42(genum149_0), string.Empty),
			" ",
			string_0,
			text,
			":**__\n"
		});
	}

	// Token: 0x060046D7 RID: 18135 RVA: 0x001CB364 File Offset: 0x001C9564
	private static string Compact(Class135.Class136 class136_0, Class62.Class63 class63_0, string string_0)
	{
		double double_ = ((class63_0 != null) ? class63_0.double_1 : 0.0) * 100.0;
		double double_2 = Class135.Level((class63_0 != null) ? class63_0.long_0 : 0L);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Accuracy: [`").Append(Class126.smethod_1(double_)).Append("%`](").Append(class136_0.string_1).Append(" \"").Append(double_.ToString(CultureInfo.InvariantCulture)).Append("\") • ");
		stringBuilder.Append("Level: [`").Append(Class126.smethod_1(double_2)).Append("`](").Append(class136_0.string_1).Append(" \"Total score until next level: ").Append(Class126.smethod_3(Class135.smethod_5(double_2, (class63_0 != null) ? class63_0.long_0 : 0L))).Append("\")\n");
		stringBuilder.Append("Playcount: `").Append(Class126.smethod_3((long)((class63_0 != null) ? class63_0.int_0 : 0))).Append("` (`").Append((long)(Class62.smethod_12(string_0, class136_0.genum149_0) / 3600.0)).Append(" hrs`)");
		Class76.Class77 @class = Class76.Get(Class62.smethod_4(string_0, class136_0.genum149_0));
		if (@class != null && @class.int_0 > 0)
		{
			stringBuilder.Append("\nPeak rank: `#").Append(Class126.smethod_3((long)@class.int_0)).Append("` (<t:").Append(Class126.smethod_6(@class.dateTime_0)).Append(":d>)");
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060046D8 RID: 18136 RVA: 0x001CB520 File Offset: 0x001C9720
	private static void smethod_4(GClass499 gclass499_0, GEnum149 genum149_0)
	{
		List<GClass934> list = Class62.smethod_16(Class126.ProfileName);
		if (list != null && list.Count != 0)
		{
			DateTime dateTime_ = list.Min((GClass934 gclass934_0) => gclass934_0.dateTime_0).ToUniversalTime();
			gclass499_0["footer"] = Class126.smethod_13(string.Concat(new string[]
			{
				"Playing since ",
				dateTime_.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
				" (",
				Class126.smethod_7(dateTime_),
				")"
			}), Class126.smethod_42(genum149_0));
			return;
		}
	}

	// Token: 0x060046D9 RID: 18137 RVA: 0x001CB5D0 File Offset: 0x001C97D0
	private static double Level(long long_0)
	{
		long[] long_ = GClass1279.long_0;
		long num = long_0;
		double num2 = 0.0;
		while (num > 0L)
		{
			long num3 = long_[Math.Min(long_.Length - 1, (int)Math.Round(num2))];
			num2 += Math.Min(1.0, (double)num / (double)num3);
			num -= num3;
		}
		return num2 + 1.0;
	}

	// Token: 0x060046DA RID: 18138 RVA: 0x001CB638 File Offset: 0x001C9838
	private static long smethod_5(double double_0, long long_0)
	{
		long[] long_ = GClass1279.long_0;
		int num = (int)Math.Ceiling(double_0);
		if ((double)num <= double_0)
		{
			num++;
		}
		long num2 = 0L;
		for (int i = 0; i < num - 1; i++)
		{
			num2 += long_[Math.Min(long_.Length - 1, i)];
		}
		return Math.Max(0L, num2 - long_0);
	}

	// Token: 0x060046DB RID: 18139 RVA: 0x001CB698 File Offset: 0x001C9898
	private static void smethod_6(GClass499 gclass499_0, Class135.Class136 class136_0, Class62.Class63 class63_0, string string_0)
	{
		string str = (Class124.OwnerId != null) ? (" for <@" + Class124.OwnerId + ">") : string.Empty;
		gclass499_0["description"] = "__**User statistics" + str + ":**__";
		double num = ((class63_0 != null) ? class63_0.double_1 : 0.0) * 100.0;
		double num2 = (class63_0 != null) ? class63_0.double_0 : 0.0;
		double double_ = Class135.Level((class63_0 != null) ? class63_0.long_0 : 0L);
		Class76.Class77 @class = Class76.Get(Class62.smethod_4(string_0, class136_0.genum149_0));
		List<Class62.Class64> source;
		if (class63_0 != null)
		{
			if ((source = class63_0.list_0) != null)
			{
				goto IL_BA;
			}
		}
		source = new List<Class62.Class64>();
		IL_BA:
		List<Class62.Class64> list = (from class64_0 in source
		where !class64_0.bool_0
		select class64_0).ToList<Class62.Class64>();
		double num3 = list.Sum((Class62.Class64 class64_0) => class64_0.double_0 * class64_0.double_2);
		Class135.<>c__DisplayClass10_0 CS$<>8__locals1;
		CS$<>8__locals1.grades = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (Class62.Class64 class2 in list)
		{
			GClass934 gclass934_ = class2.gclass934_0;
			if (gclass934_ == null)
			{
				goto IL_154;
			}
			string text;
			if ((text = gclass934_.CalculateGrade().ToString()) == null)
			{
				goto IL_154;
			}
			IL_15A:
			string key = text;
			int num4;
			CS$<>8__locals1.grades.TryGetValue(key, out num4);
			CS$<>8__locals1.grades[key] = num4 + 1;
			continue;
			IL_154:
			text = string.Empty;
			goto IL_15A;
		}
		double double_2 = (Math.Abs(num2) <= 1.401298464324817E-45) ? 1.0 : ((class136_0.genum149_0 == GEnum149.Taiko) ? (Math.Pow(num2, 0.35) * 0.27) : (Math.Pow(num2, 0.4) * 0.195));
		string string_ = (@class == null || @class.int_0 <= 0) ? "-" : ("#" + Class126.smethod_3((long)@class.int_0) + " " + Class135.smethod_15(@class.dateTime_0));
		string string_2 = (@class == null || @class.double_0 <= 0.0) ? "-" : string.Concat(new string[]
		{
			"[",
			Class126.smethod_1(Math.Max(@class.double_0, num)),
			"%](",
			class136_0.string_1,
			" \"",
			Math.Max(@class.double_0, num).ToString(CultureInfo.InvariantCulture),
			"%\") ",
			Class135.smethod_15(@class.dateTime_1)
		});
		GClass497 value = new GClass497
		{
			Class135.smethod_7("Peak rank", string_, true),
			Class135.smethod_7("Top score PP", (list.Count > 0) ? (Class126.smethod_1(list[0].double_0) + "pp") : "-", true),
			Class135.smethod_7("Level", string.Concat(new string[]
			{
				"[",
				Class126.smethod_1(double_),
				"](",
				class136_0.string_1,
				" \"Total score until next level: ",
				Class126.smethod_3(Class135.smethod_5(double_, (class63_0 != null) ? class63_0.long_0 : 0L)),
				"\")"
			}), true),
			Class135.smethod_7("Total score", Class126.smethod_3((class63_0 != null) ? class63_0.long_0 : 0L), true),
			Class135.smethod_7("Bonus PP", (list.Count > 0) ? (Class126.smethod_1(Math.Max(0.0, num2 - num3)) + "pp") : "-", true),
			Class135.smethod_7("Ranked score", Class126.smethod_3((class63_0 != null) ? class63_0.long_1 : 0L), true),
			Class135.smethod_7("Peak accuracy", string_2, true),
			Class135.smethod_7("Accuracy", string.Concat(new string[]
			{
				"[",
				Class126.smethod_1(num),
				"%](",
				class136_0.string_1,
				" \"",
				num.ToString(CultureInfo.InvariantCulture),
				"%\")"
			}), true),
			Class135.smethod_7("Recommended", Class126.smethod_0(double_2) + "★", true),
			Class135.smethod_7("Max combo", Class126.smethod_3((long)((class63_0 != null) ? class63_0.int_2 : 0)), true),
			Class135.smethod_7("Combined grades", string.Concat(new string[]
			{
				Class135.smethod_16("X"),
				(Class135.smethod_14("XH", ref CS$<>8__locals1) + Class135.smethod_14("X", ref CS$<>8__locals1)).ToString(),
				" ",
				Class135.smethod_16("S"),
				(Class135.smethod_14("SH", ref CS$<>8__locals1) + Class135.smethod_14("S", ref CS$<>8__locals1)).ToString()
			}), true),
			Class135.smethod_7("Beatmaps", Class126.smethod_3((long)((class63_0 != null) ? class63_0.int_1 : 0)), true),
			Class135.smethod_7("Grades", string.Concat(new string[]
			{
				Class135.smethod_16("XH"),
				Class135.smethod_14("XH", ref CS$<>8__locals1).ToString(),
				" ",
				Class135.smethod_16("X"),
				Class135.smethod_14("X", ref CS$<>8__locals1).ToString(),
				" ",
				Class135.smethod_16("SH"),
				Class135.smethod_14("SH", ref CS$<>8__locals1).ToString(),
				" ",
				Class135.smethod_16("S"),
				Class135.smethod_14("S", ref CS$<>8__locals1).ToString(),
				" ",
				Class135.smethod_16("A"),
				Class135.smethod_14("A", ref CS$<>8__locals1).ToString()
			}), false),
			Class135.smethod_7("Play count / time", Class126.smethod_3((long)((class63_0 != null) ? class63_0.int_0 : 0)) + " / " + ((long)(Class62.smethod_12(string_0, class136_0.genum149_0) / 3600.0)).ToString() + " hrs", true)
		};
		gclass499_0["fields"] = value;
	}

	// Token: 0x060046DC RID: 18140 RVA: 0x000323CC File Offset: 0x000305CC
	private static GClass499 smethod_7(string string_0, string string_1, bool bool_0 = true)
	{
		GClass499 gclass = new GClass499();
		gclass["name"] = string_0;
		gclass["value"] = string_1;
		gclass["inline"] = bool_0;
		return gclass;
	}

	// Token: 0x060046DD RID: 18141 RVA: 0x001CBDAC File Offset: 0x001C9FAC
	private static string smethod_8(List<Class139.Class140> list_0, GEnum149 genum149_0)
	{
		if (list_0.Count == 0)
		{
			return "No top scores :(";
		}
		Class135.Class137 @class = new Class135.Class137();
		Class135.Class137 class2 = new Class135.Class137();
		Class135.Class137 class3 = new Class135.Class137();
		Class135.Class137 class4 = new Class135.Class137();
		Class135.Class137 class5 = new Class135.Class137();
		Class135.Class137 class6 = new Class135.Class137();
		Class135.Class137 class7 = new Class135.Class137();
		Class135.Class137 class8 = new Class135.Class137();
		Class135.Class137 class9 = new Class135.Class137();
		Class135.Class137 class10 = new Class135.Class137();
		Class135.Class137 class11 = new Class135.Class137();
		foreach (Class139.Class140 class12 in list_0)
		{
			Class80.Class81 class81_ = class12.class81_0;
			@class.method_0(class81_.double_0);
			class2.method_0((double)class81_.int_8);
			class3.method_0((double)class81_.int_7);
			class4.method_0(class81_.nullable_1.GetValueOrDefault());
			double num = Class126.smethod_35(class81_, class12.gclass1051_0);
			if (num > 0.0)
			{
				class5.method_0(num);
			}
			if (class12.gclass1051_0 != null)
			{
				class6.method_0(Class126.smethod_22(class81_, GEnum170.ApproachRate));
				class7.method_0(Class126.smethod_22(class81_, GEnum170.CircleSize));
				class8.method_0(Class126.smethod_22(class81_, GEnum170.DrainRate));
				class9.method_0(Class126.smethod_22(class81_, GEnum170.OverallDifficulty));
				class10.method_0(Class126.smethod_26(class81_));
				class11.method_0(Class126.smethod_27(class81_));
			}
		}
		ValueTuple<string, string, string, string>[] array = new ValueTuple<string, string, string, string>[11];
		array[0] = new ValueTuple<string, string, string, string>("Accuracy", Class135.smethod_17(@class.double_0), Class135.smethod_17(@class.Avg), Class135.smethod_17(@class.double_1));
		array[1] = new ValueTuple<string, string, string, string>("Combo", Class135.smethod_18(class2.double_0), Class135.smethod_17(class2.Avg), Class135.smethod_18(class2.double_1));
		array[2] = new ValueTuple<string, string, string, string>("Misses", Class135.smethod_18(class3.double_0), Class135.smethod_17(class3.Avg), Class135.smethod_18(class3.double_1));
		array[3] = new ValueTuple<string, string, string, string>("PP", Class135.smethod_17(class4.double_0), Class135.smethod_17(class4.Avg), Class135.smethod_17(class4.double_1));
		array[4] = new ValueTuple<string, string, string, string>("Stars", (class5.int_0 > 0) ? Class135.smethod_17(class5.double_0) : "-", (class5.int_0 > 0) ? Class135.smethod_17(class5.Avg) : "-", (class5.int_0 > 0) ? Class135.smethod_17(class5.double_1) : "-");
		array[5] = new ValueTuple<string, string, string, string>("BPM", Class135.smethod_9(class10, new Func<double, string>(Class135.smethod_17), (Class135.Class137 class137_0) => class137_0.double_0), Class135.smethod_9(class10, new Func<double, string>(Class135.smethod_17), (Class135.Class137 class137_0) => class137_0.Avg), Class135.smethod_9(class10, new Func<double, string>(Class135.smethod_17), (Class135.Class137 class137_0) => class137_0.double_1));
		array[6] = new ValueTuple<string, string, string, string>("HP", Class135.smethod_9(class8, new Func<double, string>(Class135.smethod_17), (Class135.Class137 class137_0) => class137_0.double_0), Class135.smethod_9(class8, new Func<double, string>(Class135.smethod_17), (Class135.Class137 class137_0) => class137_0.Avg), Class135.smethod_9(class8, new Func<double, string>(Class135.smethod_17), (Class135.Class137 class137_0) => class137_0.double_1));
		array[7] = new ValueTuple<string, string, string, string>("AR", Class135.smethod_9(class6, new Func<double, string>(Class135.smethod_17), (Class135.Class137 class137_0) => class137_0.double_0), Class135.smethod_9(class6, new Func<double, string>(Class135.smethod_17), (Class135.Class137 class137_0) => class137_0.Avg), Class135.smethod_9(class6, new Func<double, string>(Class135.smethod_17), (Class135.Class137 class137_0) => class137_0.double_1));
		array[8] = new ValueTuple<string, string, string, string>("CS", Class135.smethod_9(class7, new Func<double, string>(Class135.smethod_17), (Class135.Class137 class137_0) => class137_0.double_0), Class135.smethod_9(class7, new Func<double, string>(Class135.smethod_17), (Class135.Class137 class137_0) => class137_0.Avg), Class135.smethod_9(class7, new Func<double, string>(Class135.smethod_17), (Class135.Class137 class137_0) => class137_0.double_1));
		array[9] = new ValueTuple<string, string, string, string>("OD", Class135.smethod_9(class9, new Func<double, string>(Class135.smethod_17), (Class135.Class137 class137_0) => class137_0.double_0), Class135.smethod_9(class9, new Func<double, string>(Class135.smethod_17), (Class135.Class137 class137_0) => class137_0.Avg), Class135.smethod_9(class9, new Func<double, string>(Class135.smethod_17), (Class135.Class137 class137_0) => class137_0.double_1));
		array[10] = new ValueTuple<string, string, string, string>("Length", Class135.smethod_9(class11, new Func<double, string>(Class135.smethod_19), (Class135.Class137 class137_0) => class137_0.double_0), Class135.smethod_9(class11, new Func<double, string>(Class135.smethod_19), (Class135.Class137 class137_0) => class137_0.Avg), Class135.smethod_9(class11, new Func<double, string>(Class135.smethod_19), (Class135.Class137 class137_0) => class137_0.double_1));
		ValueTuple<string, string, string, string>[] array2 = array;
		int num2 = Math.Max("Minimum".Length, array2.Max(([TupleElementNames(new string[]
		{
			"Label",
			"Min",
			"Avg",
			"Max"
		})] ValueTuple<string, string, string, string> valueTuple_0) => valueTuple_0.Item2.Length));
		int num3 = Math.Max("Average".Length, array2.Max(([TupleElementNames(new string[]
		{
			"Label",
			"Min",
			"Avg",
			"Max"
		})] ValueTuple<string, string, string, string> valueTuple_0) => valueTuple_0.Item3.Length));
		int num4 = Math.Max("Maximum".Length, array2.Max(([TupleElementNames(new string[]
		{
			"Label",
			"Min",
			"Avg",
			"Max"
		})] ValueTuple<string, string, string, string> valueTuple_0) => valueTuple_0.Item4.Length));
		StringBuilder stringBuilder = new StringBuilder("```\n");
		stringBuilder.Append("         | ").Append(Class135.smethod_10("Minimum", num2)).Append(" | ").Append(Class135.smethod_10("Average", num3)).Append(" | ").Append(Class135.smethod_10("Maximum", num4)).Append('\n');
		stringBuilder.Append(new string('-', 9)).Append("+-").Append(new string('-', num2)).Append("-+-").Append(new string('-', num3)).Append("-+-").Append(new string('-', num4)).Append('\n');
		HashSet<string> hashSet;
		if (genum149_0 != GEnum149.CatchTheBeat)
		{
			if (genum149_0 != GEnum149.Taiko && genum149_0 != GEnum149.OsuMania)
			{
				hashSet = new HashSet<string>();
			}
			else
			{
				HashSet<string> hashSet2 = new HashSet<string>();
				hashSet2.Add("AR");
				hashSet = hashSet2;
				hashSet2.Add("CS");
			}
		}
		else
		{
			(hashSet = new HashSet<string>()).Add("OD");
		}
		HashSet<string> hashSet3 = hashSet;
		foreach (ValueTuple<string, string, string, string> valueTuple in array2)
		{
			string item = valueTuple.Item1;
			string item2 = valueTuple.Item2;
			string item3 = valueTuple.Item3;
			string item4 = valueTuple.Item4;
			if (!hashSet3.Contains(item))
			{
				stringBuilder.Append(item.PadRight(9)).Append("| ").Append(Class135.smethod_10(item2, num2)).Append(" | ").Append(Class135.smethod_10(item3, num3)).Append(" | ").Append(Class135.smethod_10(item4, num4)).Append('\n');
			}
		}
		return stringBuilder.Append("```").ToString();
	}

	// Token: 0x060046DE RID: 18142 RVA: 0x00032406 File Offset: 0x00030606
	private static string smethod_9(Class135.Class137 class137_0, Func<double, string> func_0, Func<Class135.Class137, double> func_1)
	{
		if (class137_0.int_0 <= 0)
		{
			return "-";
		}
		return func_0(func_1(class137_0));
	}

	// Token: 0x060046DF RID: 18143 RVA: 0x001CC6B8 File Offset: 0x001CA8B8
	private static string smethod_10(string string_0, int int_0)
	{
		int num = Math.Max(0, int_0 - string_0.Length);
		int num2 = num / 2;
		return new string(' ', num2) + string_0 + new string(' ', num - num2);
	}

	// Token: 0x060046E0 RID: 18144 RVA: 0x001CC6F0 File Offset: 0x001CA8F0
	private static void smethod_11(GClass499 gclass499_0, List<Class139.Class140> list_0, GEnum149 genum149_0)
	{
		if (list_0.Count == 0)
		{
			gclass499_0["description"] = Class135.smethod_3("Top100 mods", genum149_0) + "No top scores :(";
			return;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		Dictionary<string, int> dictionary2 = new Dictionary<string, int>(StringComparer.Ordinal);
		Dictionary<string, double> dictionary3 = new Dictionary<string, double>(StringComparer.Ordinal);
		Dictionary<string, int> sizes = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (Class139.Class140 @class in list_0)
		{
			List<string> list = Class126.smethod_15(@class.class81_0);
			string key = Class126.smethod_16(@class.class81_0);
			sizes[key] = list.Count;
			int num;
			dictionary2.TryGetValue(key, out num);
			dictionary2[key] = num + 1;
			double num2 = Math.Pow(0.95, (double)(@class.int_0 - 1));
			double num3;
			dictionary3.TryGetValue(key, out num3);
			dictionary3[key] = num3 + @class.class81_0.nullable_1.GetValueOrDefault() * num2;
			foreach (string key2 in list)
			{
				int num4;
				dictionary.TryGetValue(key2, out num4);
				dictionary[key2] = num4 + 1;
			}
		}
		GClass497 gclass = new GClass497();
		string text = Class135.smethod_12((from keyValuePair_0 in dictionary
		orderby keyValuePair_0.Value descending
		select new ValueTuple<string, string, int>(keyValuePair_0.Key, base.method_0(keyValuePair_0.Value).ToString(CultureInfo.InvariantCulture), 1)).ToList<ValueTuple<string, string, int>>(), "%", 4);
		if (text != null)
		{
			gclass.Add(Class135.smethod_7("Favourite mods", text, false));
		}
		string text2 = Class135.smethod_12((from keyValuePair_0 in dictionary2
		orderby keyValuePair_0.Value descending
		select new ValueTuple<string, string, int>(keyValuePair_0.Key, base.method_0(keyValuePair_0.Value).ToString(CultureInfo.InvariantCulture), sizes[keyValuePair_0.Key])).ToList<ValueTuple<string, string, int>>(), "%", 3);
		if (text2 != null)
		{
			gclass.Add(Class135.smethod_7("Favourite mod combinations", text2, false));
		}
		string text3 = Class135.smethod_12((from keyValuePair_0 in dictionary3
		orderby keyValuePair_0.Value descending
		select new ValueTuple<string, string, int>(keyValuePair_0.Key, keyValuePair_0.Value.ToString("0.0", CultureInfo.InvariantCulture), sizes[keyValuePair_0.Key])).ToList<ValueTuple<string, string, int>>(), string.Empty, 3);
		if (text3 != null)
		{
			gclass.Add(Class135.smethod_7("Profitable mod combinations (pp)", text3, false));
		}
		gclass499_0["description"] = Class135.smethod_3("Top100 mods", genum149_0);
		gclass499_0["fields"] = gclass;
	}

	// Token: 0x060046E1 RID: 18145 RVA: 0x001CC9E4 File Offset: 0x001CABE4
	private static string smethod_12([TupleElementNames(new string[]
	{
		"Mods",
		"Value",
		"Count"
	})] List<ValueTuple<string, string, int>> list_0, string string_0, int int_0)
	{
		if (list_0.Count == 0)
		{
			return null;
		}
		int[] array = new int[int_0];
		int[] array2 = new int[int_0];
		for (int i = 0; i < list_0.Count; i++)
		{
			array[i % int_0] = Math.Max(array[i % int_0], list_0[i].Item3);
			array2[i % int_0] = Math.Max(array2[i % int_0], list_0[i].Item2.Length);
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int j = 0; j < list_0.Count; j++)
		{
			int num = j % int_0;
			if (j > 0)
			{
				stringBuilder.Append((num == 0) ? "\n" : " • ");
			}
			int totalWidth = array2[num] + (Math.Max(1, array[num]) - Math.Max(1, list_0[j].Item3)) * 2;
			stringBuilder.Append('`').Append(list_0[j].Item1).Append(':').Append(list_0[j].Item2.PadLeft(totalWidth)).Append(string_0).Append('`');
		}
		return Class126.smethod_5(stringBuilder.ToString(), 1024);
	}

	// Token: 0x060046E2 RID: 18146 RVA: 0x001CCB18 File Offset: 0x001CAD18
	private static string smethod_13(List<Class139.Class140> list_0)
	{
		if (list_0.Count == 0)
		{
			return "No top scores :(";
		}
		List<ValueTuple<string, int, double>> list = (from igrouping_0 in (from class140_0 in list_0
		where !string.IsNullOrEmpty(class140_0.class81_0.string_5)
		select class140_0).GroupBy((Class139.Class140 class140_0) => class140_0.class81_0.string_5, StringComparer.OrdinalIgnoreCase)
		select new ValueTuple<string, int, double>(igrouping_0.First<Class139.Class140>().class81_0.string_5, igrouping_0.Count<Class139.Class140>(), igrouping_0.Sum((Class139.Class140 class140_0) => class140_0.class81_0.nullable_1.GetValueOrDefault() * Math.Pow(0.95, (double)(class140_0.int_0 - 1)))) into valueTuple_0
		orderby valueTuple_0.Item2 descending, valueTuple_0.Item3 descending
		select valueTuple_0).Take(10).ToList<ValueTuple<string, int, double>>();
		if (list.Count == 0)
		{
			return "No top scores :(";
		}
		List<ValueTuple<string, string, string>> list2 = (from valueTuple_0 in list
		select new ValueTuple<string, string, string>(valueTuple_0.Item1, Class126.smethod_1(valueTuple_0.Item3), valueTuple_0.Item2.ToString(CultureInfo.InvariantCulture))).ToList<ValueTuple<string, string, string>>();
		int num = list2.Max(([TupleElementNames(new string[]
		{
			"Name",
			"Pp",
			"Count"
		})] ValueTuple<string, string, string> valueTuple_0) => valueTuple_0.Item1.Length);
		int num2 = Math.Max(2, list2.Max(([TupleElementNames(new string[]
		{
			"Name",
			"Pp",
			"Count"
		})] ValueTuple<string, string, string> valueTuple_0) => valueTuple_0.Item2.Length));
		int num3 = Math.Max(1, list2.Max(([TupleElementNames(new string[]
		{
			"Name",
			"Pp",
			"Count"
		})] ValueTuple<string, string, string> valueTuple_0) => valueTuple_0.Item3.Length));
		StringBuilder stringBuilder = new StringBuilder("```\n");
		stringBuilder.Append(" ".PadRight(num)).Append(" | ").Append(Class135.smethod_10("PP", num2)).Append(" | ").Append(Class135.smethod_10("#", num3)).Append('\n');
		stringBuilder.Append(new string('-', num)).Append("-+-").Append(new string('-', num2)).Append("-+-").Append(new string('-', num3)).Append("-\n");
		foreach (ValueTuple<string, string, string> valueTuple in list2)
		{
			string item = valueTuple.Item1;
			string item2 = valueTuple.Item2;
			string item3 = valueTuple.Item3;
			stringBuilder.Append(item.PadRight(num)).Append(" | ").Append(item2.PadLeft(num2)).Append(" | ").Append(item3.PadLeft(num3)).Append('\n');
		}
		return stringBuilder.Append("```").ToString();
	}

	// Token: 0x060046E4 RID: 18148 RVA: 0x001CCEA0 File Offset: 0x001CB0A0
	[CompilerGenerated]
	internal static int smethod_14(string string_0, ref Class135.<>c__DisplayClass10_0 <>c__DisplayClass10_0_0)
	{
		int result;
		if (!<>c__DisplayClass10_0_0.grades.TryGetValue(string_0, out result))
		{
			return 0;
		}
		return result;
	}

	// Token: 0x060046E5 RID: 18149 RVA: 0x001CCEC0 File Offset: 0x001CB0C0
	[CompilerGenerated]
	internal static string smethod_15(DateTime dateTime_0)
	{
		return string.Concat(new string[]
		{
			"('",
			(dateTime_0.Year % 100).ToString("00", CultureInfo.InvariantCulture),
			"/",
			dateTime_0.Month.ToString("00", CultureInfo.InvariantCulture),
			")"
		});
	}

	// Token: 0x060046E6 RID: 18150 RVA: 0x00032424 File Offset: 0x00030624
	[CompilerGenerated]
	internal static string smethod_16(string string_0)
	{
		return Class126.smethod_11(string_0);
	}

	// Token: 0x060046E7 RID: 18151 RVA: 0x0003242C File Offset: 0x0003062C
	[CompilerGenerated]
	internal static string smethod_17(double double_0)
	{
		return Class126.smethod_1(double_0);
	}

	// Token: 0x060046E8 RID: 18152 RVA: 0x001CCF2C File Offset: 0x001CB12C
	[CompilerGenerated]
	internal static string smethod_18(double double_0)
	{
		return ((long)double_0).ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x060046E9 RID: 18153 RVA: 0x00032434 File Offset: 0x00030634
	[CompilerGenerated]
	internal static string smethod_19(double double_0)
	{
		return Class126.smethod_8((int)double_0);
	}

	// Token: 0x040033D6 RID: 13270
	[TupleElementNames(new string[]
	{
		"Value",
		"Label",
		"Description"
	})]
	private static readonly ValueTuple<string, string, string>[] valueTuple_0 = new ValueTuple<string, string, string>[]
	{
		new ValueTuple<string, string, string>("compact", "Compact", "Compact user statistics"),
		new ValueTuple<string, string, string>("user_stats", "User Statistics", "Extended user statistics"),
		new ValueTuple<string, string, string>("top100_stats", "Top100 Statistics", "Min-Avg-Max values for top100 scores"),
		new ValueTuple<string, string, string>("top100_mods", "Top100 Mods", "Favourite mods in top100 scores"),
		new ValueTuple<string, string, string>("top100_mappers", "Top100 Mappers", "Mapper appearances in top100 scores")
	};

	// Token: 0x020009EB RID: 2539
	private sealed class Class136
	{
		// Token: 0x040033D7 RID: 13271
		public GEnum149 genum149_0;

		// Token: 0x040033D8 RID: 13272
		public string string_0;

		// Token: 0x040033D9 RID: 13273
		public string string_1;

		// Token: 0x040033DA RID: 13274
		public List<Class139.Class140> list_0;
	}

	// Token: 0x020009EC RID: 2540
	private sealed class Class137
	{
		// Token: 0x060046EB RID: 18155 RVA: 0x001CCF48 File Offset: 0x001CB148
		public void method_0(double double_3)
		{
			this.double_0 = Math.Min(this.double_0, double_3);
			this.double_1 = Math.Max(this.double_1, double_3);
			this.double_2 += double_3;
			this.int_0++;
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060046EC RID: 18156 RVA: 0x0003243D File Offset: 0x0003063D
		public double Avg
		{
			get
			{
				if (this.int_0 <= 0)
				{
					return 0.0;
				}
				return this.double_2 / (double)this.int_0;
			}
		}

		// Token: 0x040033DB RID: 13275
		public double double_0 = double.MaxValue;

		// Token: 0x040033DC RID: 13276
		public double double_1 = double.MinValue;

		// Token: 0x040033DD RID: 13277
		public double double_2;

		// Token: 0x040033DE RID: 13278
		public int int_0;
	}
}
