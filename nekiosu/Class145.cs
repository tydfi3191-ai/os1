using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;

// Token: 0x02000A0D RID: 2573
internal static class Class145
{
	// Token: 0x17000303 RID: 771
	// (get) Token: 0x0600477F RID: 18303 RVA: 0x0002FCD4 File Offset: 0x0002DED4
	private static int TopCount
	{
		get
		{
			return Math.Max(100, Math.Min(1000, GClass1486.gclass1493_3.method_5()));
		}
	}

	// Token: 0x06004780 RID: 18304 RVA: 0x001D0E14 File Offset: 0x001CF014
	internal static GClass499 smethod_0(bool bool_0)
	{
		GClass499 gclass = bool_0 ? Class125.smethod_1("rb", "Display the user's top plays sorted by date") : Class125.smethod_1("top", "Display the user's top plays");
		GClass497 gclass2 = new GClass497
		{
			Class125.smethod_3(true)
		};
		if (!bool_0)
		{
			GClass499 gclass3 = Class125.smethod_2(3, "sort", "Choose how the scores should be ordered");
			gclass3["choices"] = new GClass497(Class145.valueTuple_0.Select(delegate([TupleElementNames(new string[]
			{
				"Value",
				"Name"
			})] ValueTuple<string, string> valueTuple_0)
			{
				GClass499 gclass9 = new GClass499();
				gclass9["name"] = valueTuple_0.Item2;
				gclass9["value"] = valueTuple_0.Item1;
				return gclass9;
			}));
			gclass2.Add(gclass3);
		}
		gclass2.Add(Class125.smethod_2(3, "mods", "Filter mods (`+mods` for included, `+mods!` for exact, `-mods!` for excluded)"));
		gclass2.Add(Class125.smethod_2(3, "index", "Choose a specific score index or `random`"));
		gclass2.Add(Class125.smethod_2(5, "reverse", "Reverse the resulting score list"));
		gclass2.Add(Class125.smethod_2(3, "query", "Specify a search query containing artist, difficulty, AR, BPM, ..."));
		gclass2.Add(Class125.smethod_4());
		gclass2.Add(Class125.smethod_2(5, "perfect_combo", "Filter out all scores that don't have a perfect combo"));
		GClass499 gclass4 = Class125.smethod_2(3, "size", bool_0 ? "Condense top plays" : "Size of the embed");
		GClass499 gclass5 = gclass4;
		string key = "choices";
		object[] array = new object[3];
		int num = 0;
		GClass499 gclass6 = new GClass499();
		gclass6["name"] = "Condensed";
		gclass6["value"] = "condensed";
		array[num] = gclass6;
		int num2 = 1;
		GClass499 gclass7 = new GClass499();
		gclass7["name"] = "Detailed";
		gclass7["value"] = "detailed";
		array[num2] = gclass7;
		int num3 = 2;
		GClass499 gclass8 = new GClass499();
		gclass8["name"] = "Single";
		gclass8["value"] = "single";
		array[num3] = gclass8;
		gclass5[key] = new GClass497(array);
		gclass2.Add(gclass4);
		gclass["options"] = gclass2;
		return gclass;
	}

	// Token: 0x06004781 RID: 18305 RVA: 0x001D1000 File Offset: 0x001CF200
	internal static void smethod_1(GClass499 gclass499_0, bool bool_0)
	{
		Class145.<>c__DisplayClass7_0 CS$<>8__locals1 = new Class145.<>c__DisplayClass7_0();
		CS$<>8__locals1.interaction = gclass499_0;
		Dictionary<string, GClass495> dictionary_ = Class125.Options(CS$<>8__locals1.interaction);
		Class145.<>c__DisplayClass7_0 CS$<>8__locals2 = CS$<>8__locals1;
		Class145.Class146 @class = new Class145.Class146();
		@class.genum149_0 = Class125.Mode(dictionary_);
		@class.string_0 = (bool_0 ? "date" : (Class125.Text(dictionary_, "sort") ?? "pp"));
		string text = Class125.Text(dictionary_, "index");
		@class.string_1 = ((text != null) ? text.Trim() : null);
		@class.bool_0 = Class125.smethod_5(dictionary_, "reverse").GetValueOrDefault();
		string text2 = Class125.Text(dictionary_, "grade");
		@class.string_2 = ((text2 != null) ? text2.ToUpperInvariant() : null);
		@class.nullable_0 = Class125.smethod_5(dictionary_, "perfect_combo");
		@class.string_3 = (Class125.Text(dictionary_, "size") ?? "condensed");
		CS$<>8__locals2.args = @class;
		string text3 = Class125.Text(dictionary_, "mods");
		if (text3 != null)
		{
			CS$<>8__locals1.args.class147_0 = Class145.Class147.smethod_0(text3);
			if (CS$<>8__locals1.args.class147_0 == null)
			{
				Class126.smethod_57(CS$<>8__locals1.interaction, "Failed to parse mods.\nIf you want included mods, specify it e.g. as `+hrdt`.\nIf you want exact mods, specify it e.g. as `+hdhr!`.\nAnd if you want to exclude mods, specify it e.g. as `-hdnf!`.");
				return;
			}
		}
		string text4 = Class125.Text(dictionary_, "query");
		if (!string.IsNullOrWhiteSpace(text4))
		{
			CS$<>8__locals1.args.class149_0 = Class145.Class149.smethod_0(text4);
		}
		CS$<>8__locals1.items = Class145.smethod_2(Class145.TopCount, CS$<>8__locals1.args.genum149_0);
		CS$<>8__locals1.args.int_0 = Class145.TopCount;
		Class129.smethod_2(CS$<>8__locals1.interaction);
		bool flag = CS$<>8__locals1.args.string_0 == "stars" || CS$<>8__locals1.args.nullable_0 != null || (CS$<>8__locals1.args.class149_0 != null && CS$<>8__locals1.args.class149_0.NeedsDifficulty);
		bool flag2 = CS$<>8__locals1.args.string_0 == "ranked_date" || (CS$<>8__locals1.args.class149_0 != null && !CS$<>8__locals1.args.class149_0.class148_13.IsEmpty);
		Class126.Class128 class2 = new Class126.Class128(delegate()
		{
			Class145.Show(CS$<>8__locals1.interaction, CS$<>8__locals1.args, CS$<>8__locals1.items);
		});
		foreach (Class139.Class140 class3 in CS$<>8__locals1.items)
		{
			if (flag)
			{
				Class126.smethod_33(class3.class81_0, class3.gclass1051_0, class3.gclass934_0, class2);
			}
			if (flag2)
			{
				Class126.smethod_48(class3.class81_0.int_0, class2);
			}
		}
		class2.Start((flag || flag2) ? 20000 : 0);
	}

	// Token: 0x06004782 RID: 18306 RVA: 0x001D12B0 File Offset: 0x001CF4B0
	internal static List<Class139.Class140> smethod_2(int int_1, GEnum149 genum149_0)
	{
		Class62.Class63 @class = Class62.smethod_3(genum149_0);
		List<Class62.Class64> source;
		if (@class != null)
		{
			if ((source = @class.list_0) != null)
			{
				goto IL_1B;
			}
		}
		source = new List<Class62.Class64>();
		IL_1B:
		List<Class62.Class64> list = (from class64_0 in source
		where !class64_0.bool_0 && class64_0.gclass934_0 != null
		select class64_0).Take(int_1).ToList<Class62.Class64>();
		List<Class139.Class140> list2 = new List<Class139.Class140>();
		for (int i = 0; i < list.Count; i++)
		{
			Class62.Class64 class2 = list[i];
			GClass1051 gclass = class2.gclass1051_0 ?? GClass1507.smethod_7(class2.string_0);
			Class80.Class81 class3 = Class80.smethod_1(class2.gclass934_0, gclass);
			class3.nullable_1 = new double?(class2.double_0);
			class3.bool_2 = true;
			if (class3.int_0 <= 0)
			{
				class3.int_0 = class2.int_0;
			}
			if (gclass == null)
			{
				class3.string_3 = (class2.string_1 ?? class2.string_0);
			}
			List<Class139.Class140> list3 = list2;
			Class139.Class140 class4 = new Class139.Class140();
			class4.class81_0 = class3;
			class4.gclass1051_0 = gclass;
			class4.gclass934_0 = class2.gclass934_0;
			class4.int_0 = i + 1;
			class4.func_0 = ((Class139.Class140 class140_0) => "Personal Best #" + class140_0.int_0.ToString());
			list3.Add(class4);
		}
		return list2;
	}

	// Token: 0x06004783 RID: 18307 RVA: 0x001D13F8 File Offset: 0x001CF5F8
	private static void Show(GClass499 gclass499_0, Class145.Class146 class146_0, List<Class139.Class140> list_0)
	{
		foreach (Class139.Class140 @class in list_0)
		{
			Class126.smethod_34(@class.class81_0, @class.gclass1051_0, @class.gclass934_0);
		}
		int count = list_0.Count;
		List<Class139.Class140> items = (from class140_0 in list_0
		where Class145.smethod_3(class140_0, class146_0)
		select class140_0).ToList<Class139.Class140>();
		Class145.smethod_4(items, class146_0.string_0);
		if (class146_0.bool_0)
		{
			items.Reverse();
		}
		string profileName = Class126.ProfileName;
		int? nullable_ = null;
		if (!(class146_0.string_1 == "random") && !(class146_0.string_1 == "?"))
		{
			if (!string.IsNullOrEmpty(class146_0.string_1))
			{
				int num;
				if (!int.TryParse(class146_0.string_1, NumberStyles.None, CultureInfo.InvariantCulture, out num))
				{
					Class124.smethod_11(gclass499_, Class126.smethod_56("Failed to parse index. Must be an integer between 1 and " + class146_0.int_0.ToString() + " or `random` / `?`."));
					return;
				}
				if (num > items.Count)
				{
					Class124.smethod_11(gclass499_, Class126.smethod_56(string.Concat(new string[]
					{
						"`",
						profileName,
						"` only has ",
						items.Count.ToString(),
						" top scores",
						(count > items.Count) ? " with the specified properties" : string.Empty
					})));
					return;
				}
				nullable_ = new int?(num);
			}
		}
		else
		{
			nullable_ = ((items.Count > 0) ? new int?(new Random().Next(1, items.Count + 1)) : null);
		}
		int? num2 = (nullable_ != null) ? new int?(Math.Max(0, nullable_.Value - 1)) : ((items.Count == 1) ? new int?(0) : null);
		string content = Class145.smethod_5(profileName, class146_0, items.Count, nullable_);
		if ((num2 != null || class146_0.string_3 == "single") && items.Count > 0)
		{
			Class139.smethod_7(gclass499_, items, num2.GetValueOrDefault(), content, (num2 != null) ? num2.Value : -1, true);
			return;
		}
		bool condensed = class146_0.string_3 != "detailed";
		Class129.Start(gclass499_, items.Count, condensed ? 10 : 5, 0, delegate(Class129.Class130 class130_0, GClass499 gclass499_0)
		{
			List<Class139.Class140> page = items.Skip(class130_0.int_0).Take(class130_0.int_2).ToList<Class139.Class140>();
			Class126.Class128 class2 = new Class126.Class128(delegate()
			{
				foreach (Class139.Class140 class4 in page)
				{
					Class126.smethod_34(class4.class81_0, class4.gclass1051_0, class4.gclass934_0);
				}
				byte[] array = Class126.smethod_46();
				GClass499 gclass = new GClass499();
				gclass["color"] = 2067276;
				gclass["author"] = Class126.Author(class146_0.genum149_0);
				gclass["description"] = (condensed ? Class145.Condensed(page, class146_0.string_0) : Class145.Detailed(page, class146_0.string_0));
				GClass499 gclass2 = gclass;
				string key = "footer";
				GClass499 gclass3 = new GClass499();
				gclass3["text"] = string.Concat(new string[]
				{
					"Page ",
					class130_0.Page.ToString(),
					"/",
					class130_0.LastPage.ToString(),
					" • Mode: ",
					Class126.smethod_40(class146_0.genum149_0)
				});
				gclass2[key] = gclass3;
				GClass499 gclass4 = gclass;
				if (array != null)
				{
					GClass499 gclass5 = gclass4;
					string key2 = "thumbnail";
					GClass499 gclass6 = new GClass499();
					gclass6["url"] = "attachment://avatar.jpg";
					gclass5[key2] = gclass6;
				}
				GClass499 gclass7 = new GClass499();
				gclass7["content"] = (content ?? string.Empty);
				gclass7["embeds"] = new GClass497(gclass4);
				gclass7["components"] = Class129.Buttons(class130_0);
				GClass499 gclass499_2 = gclass7;
				Class129.Edit(class130_0, gclass499_0, gclass499_2, (array != null) ? "avatar.jpg" : null, array);
			});
			foreach (Class139.Class140 class3 in page)
			{
				Class126.smethod_33(class3.class81_0, class3.gclass1051_0, class3.gclass934_0, class2);
				if (class146_0.string_0 == "ranked_date")
				{
					Class126.smethod_48(class3.class81_0.int_0, class2);
				}
			}
			Class126.smethod_45(class2, class146_0.genum149_0);
			class2.Start(8000);
		}, null, true);
	}

	// Token: 0x06004784 RID: 18308 RVA: 0x001D1714 File Offset: 0x001CF914
	private static bool smethod_3(Class139.Class140 class140_0, Class145.Class146 class146_0)
	{
		Class80.Class81 class81_ = class140_0.class81_0;
		return (class146_0.string_2 == null || !(Class126.smethod_12(class81_.string_6) != class146_0.string_2)) && (class146_0.class147_0 == null || class146_0.class147_0.method_0(class81_)) && (class146_0.class149_0 == null || class146_0.class149_0.method_2(class140_0)) && (class146_0.nullable_0 == null || class146_0.nullable_0.Value == (class81_.int_9 > 0 && class81_.int_8 == class81_.int_9));
	}

	// Token: 0x06004785 RID: 18309 RVA: 0x001D17B4 File Offset: 0x001CF9B4
	private static void smethod_4(List<Class139.Class140> list_0, string string_1)
	{
		Comparison<Class139.Class140> comparison2;
		if (string_1 != null)
		{
			switch (string_1.Length)
			{
			case 2:
			{
				char c = string_1[0];
				if (c <= 'c')
				{
					if (c != 'a')
					{
						if (c == 'c')
						{
							if (string_1 == "cs")
							{
								comparison2 = Class145.smethod_11((Class139.Class140 class140_0) => Class126.smethod_22(class140_0.class81_0, GEnum170.CircleSize));
								goto IL_41C;
							}
						}
					}
					else if (string_1 == "ar")
					{
						comparison2 = Class145.smethod_11((Class139.Class140 class140_0) => Class126.smethod_22(class140_0.class81_0, GEnum170.ApproachRate));
						goto IL_41C;
					}
				}
				else if (c != 'h')
				{
					if (c == 'o')
					{
						if (string_1 == "od")
						{
							comparison2 = Class145.smethod_11((Class139.Class140 class140_0) => Class126.smethod_22(class140_0.class81_0, GEnum170.OverallDifficulty));
							goto IL_41C;
						}
					}
				}
				else if (string_1 == "hp")
				{
					comparison2 = Class145.smethod_11((Class139.Class140 class140_0) => Class126.smethod_22(class140_0.class81_0, GEnum170.DrainRate));
					goto IL_41C;
				}
				break;
			}
			case 3:
			{
				char c = string_1[0];
				if (c != 'a')
				{
					if (c != 'b')
					{
						if (c == 'l')
						{
							if (string_1 == "len")
							{
								comparison2 = Class145.smethod_11((Class139.Class140 class140_0) => Class126.smethod_27(class140_0.class81_0));
								goto IL_41C;
							}
						}
					}
					else if (string_1 == "bpm")
					{
						comparison2 = Class145.smethod_11((Class139.Class140 class140_0) => Class126.smethod_26(class140_0.class81_0));
						goto IL_41C;
					}
				}
				else if (string_1 == "acc")
				{
					comparison2 = Class145.smethod_11((Class139.Class140 class140_0) => class140_0.class81_0.double_0);
					goto IL_41C;
				}
				break;
			}
			case 4:
			{
				char c = string_1[0];
				if (c != 'd')
				{
					if (c == 'm')
					{
						if (string_1 == "miss")
						{
							comparison2 = delegate(Class139.Class140 class140_0, Class139.Class140 class140_1)
							{
								int num = class140_1.class81_0.int_7.CompareTo(class140_0.class81_0.int_7);
								if (num != 0)
								{
									return num;
								}
								double value = (double)class140_0.class81_0.int_7 / (double)Math.Max(1, class140_0.class81_0.TotalHits);
								int num2 = ((double)class140_1.class81_0.int_7 / (double)Math.Max(1, class140_1.class81_0.TotalHits)).CompareTo(value);
								if (num2 == 0)
								{
									return class140_1.class81_0.TotalHits.CompareTo(class140_0.class81_0.TotalHits);
								}
								return num2;
							};
							goto IL_41C;
						}
					}
				}
				else if (string_1 == "date")
				{
					comparison2 = Class145.smethod_11((Class139.Class140 class140_0) => (double)class140_0.class81_0.dateTime_0.Ticks);
					goto IL_41C;
				}
				break;
			}
			case 5:
			{
				char c = string_1[1];
				if (c != 'c')
				{
					if (c != 'o')
					{
						if (c == 't')
						{
							if (string_1 == "stars")
							{
								comparison2 = Class145.smethod_11((Class139.Class140 class140_0) => Class126.smethod_35(class140_0.class81_0, class140_0.gclass1051_0));
								goto IL_41C;
							}
						}
					}
					else if (string_1 == "combo")
					{
						comparison2 = Class145.smethod_11((Class139.Class140 class140_0) => (double)class140_0.class81_0.int_8);
						goto IL_41C;
					}
				}
				else if (string_1 == "score")
				{
					comparison2 = Class145.smethod_11((Class139.Class140 class140_0) => (double)class140_0.class81_0.long_0);
					goto IL_41C;
				}
				break;
			}
			case 10:
				if (string_1 == "mods_count")
				{
					comparison2 = Class145.smethod_11((Class139.Class140 class140_0) => (double)Class126.smethod_18(class140_0.class81_0));
					goto IL_41C;
				}
				break;
			case 11:
				if (string_1 == "ranked_date")
				{
					comparison2 = Class145.smethod_11(delegate(Class139.Class140 class140_0)
					{
						Class126.Class127 @class = Class126.smethod_47(class140_0.class81_0.int_0);
						return (double)((@class != null) ? ((@class.nullable_0 != null) ? new long?(@class.nullable_0.GetValueOrDefault().Ticks) : null) : null).GetValueOrDefault();
					});
					goto IL_41C;
				}
				break;
			}
		}
		comparison2 = Class145.smethod_11((Class139.Class140 class140_0) => class140_0.class81_0.nullable_1.GetValueOrDefault());
		IL_41C:
		Comparison<Class139.Class140> comparison = comparison2;
		List<ValueTuple<Class139.Class140, int>> list = list_0.Select((Class139.Class140 class140_0, int int_0) => new ValueTuple<Class139.Class140, int>(class140_0, int_0)).ToList<ValueTuple<Class139.Class140, int>>();
		list.Sort(delegate([TupleElementNames(new string[]
		{
			"item",
			"i"
		})] ValueTuple<Class139.Class140, int> valueTuple_0, [TupleElementNames(new string[]
		{
			"item",
			"i"
		})] ValueTuple<Class139.Class140, int> valueTuple_1)
		{
			int num = comparison(valueTuple_0.Item1, valueTuple_1.Item1);
			if (num == 0)
			{
				return valueTuple_0.Item2.CompareTo(valueTuple_1.Item2);
			}
			return num;
		});
		list_0.Clear();
		list_0.AddRange(from valueTuple_0 in list
		select valueTuple_0.Item1);
	}

	// Token: 0x06004786 RID: 18310 RVA: 0x001D1C54 File Offset: 0x001CFE54
	private static string smethod_5(string string_1, Class145.Class146 class146_0, int int_1, int? nullable_0)
	{
		bool flag = class146_0.string_2 != null || class146_0.class147_0 != null || class146_0.nullable_0 != null || class146_0.class149_0 != null;
		string text = string_1.EndsWith("s", StringComparison.Ordinal) ? string.Empty : "s";
		if (flag)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("`Order: ").Append(Class145.smethod_6(class146_0.string_0));
			stringBuilder.Append(class146_0.bool_0 ? " (reverse)`" : "`");
			if (class146_0.string_2 != null)
			{
				stringBuilder.Append(" • `Grade: ").Append((class146_0.string_2 == "SS") ? "X" : class146_0.string_2).Append('`');
			}
			if (class146_0.class147_0 != null)
			{
				stringBuilder.Append(" • `Mods: ").Append(class146_0.class147_0.method_1()).Append('`');
			}
			if (class146_0.nullable_0 != null)
			{
				stringBuilder.Append(" • `Perfect combo: ").Append(class146_0.nullable_0.Value ? "true" : "false").Append('`');
			}
			Class145.Class149 class149_ = class146_0.class149_0;
			if (class149_ != null)
			{
				class149_.Display(stringBuilder);
			}
			stringBuilder.Append("\nFound ").Append(int_1).Append(" matching top score").Append((int_1 == 1) ? string.Empty : "s").Append(':');
			return stringBuilder.ToString();
		}
		string text2 = class146_0.bool_0 ? "reversed " : string.Empty;
		string text3 = string.Concat(new string[]
		{
			"`",
			string_1,
			"`'",
			text,
			" top",
			class146_0.int_0.ToString()
		});
		string text4;
		if (nullable_0 != null && nullable_0.Value % 10 == 1)
		{
			if (nullable_0.Value != 11)
			{
				text4 = "st";
				goto IL_25A;
			}
		}
		if (nullable_0 != null && nullable_0.Value % 10 == 2)
		{
			if (nullable_0.Value != 12)
			{
				text4 = "nd";
				goto IL_25A;
			}
		}
		if (nullable_0 != null && nullable_0.Value % 10 == 3)
		{
			if (nullable_0.Value != 13)
			{
				text4 = "rd";
				goto IL_25A;
			}
		}
		text4 = "th";
		IL_25A:
		string text5 = text4;
		string a = class146_0.string_0;
		if (!(a == "date"))
		{
			if (!(a == "pp"))
			{
				return string.Concat(new string[]
				{
					text3,
					" sorted by ",
					text2,
					Class145.smethod_7(class146_0.string_0),
					":"
				});
			}
			if (!class146_0.bool_0)
			{
				return null;
			}
			return text3 + " sorted by reversed pp:";
		}
		else
		{
			if (class146_0.bool_0 && nullable_0 != null && nullable_0.Value <= 1)
			{
				return "Oldest score in " + text3 + ":";
			}
			if (class146_0.bool_0 && nullable_0 != null)
			{
				return string.Concat(new string[]
				{
					nullable_0.Value.ToString(),
					text5,
					" oldest score in ",
					text3,
					":"
				});
			}
			if (class146_0.bool_0)
			{
				return "Oldest scores in " + text3 + ":";
			}
			if (nullable_0 != null && nullable_0.Value <= 1)
			{
				return "Most recent score in " + text3 + ":";
			}
			if (nullable_0 != null)
			{
				return string.Concat(new string[]
				{
					nullable_0.Value.ToString(),
					text5,
					" most recent score in ",
					text3,
					":"
				});
			}
			return "Most recent scores in " + text3 + ":";
		}
	}

	// Token: 0x06004787 RID: 18311 RVA: 0x001D202C File Offset: 0x001D022C
	private static string smethod_6(string string_1)
	{
		if (string_1 != null)
		{
			switch (string_1.Length)
			{
			case 2:
			{
				char c = string_1[0];
				if (c <= 'c')
				{
					if (c != 'a')
					{
						if (c == 'c')
						{
							if (string_1 == "cs")
							{
								return "CS";
							}
						}
					}
					else if (string_1 == "ar")
					{
						return "AR";
					}
				}
				else if (c != 'h')
				{
					if (c == 'o')
					{
						if (string_1 == "od")
						{
							return "OD";
						}
					}
				}
				else if (string_1 == "hp")
				{
					return "HP";
				}
				break;
			}
			case 3:
			{
				char c = string_1[0];
				if (c != 'a')
				{
					if (c != 'b')
					{
						if (c == 'l')
						{
							if (string_1 == "len")
							{
								return "Length";
							}
						}
					}
					else if (string_1 == "bpm")
					{
						return "BPM";
					}
				}
				else if (string_1 == "acc")
				{
					return "Accuracy";
				}
				break;
			}
			case 4:
			{
				char c = string_1[0];
				if (c != 'd')
				{
					if (c == 'm')
					{
						if (string_1 == "miss")
						{
							return "Miss count";
						}
					}
				}
				else if (string_1 == "date")
				{
					return "Date";
				}
				break;
			}
			case 5:
			{
				char c = string_1[1];
				if (c != 'c')
				{
					if (c != 'o')
					{
						if (c == 't')
						{
							if (string_1 == "stars")
							{
								return "Stars";
							}
						}
					}
					else if (string_1 == "combo")
					{
						return "Combo";
					}
				}
				else if (string_1 == "score")
				{
					return "Score";
				}
				break;
			}
			case 10:
				if (string_1 == "mods_count")
				{
					return "Amount of mods";
				}
				break;
			case 11:
				if (string_1 == "ranked_date")
				{
					return "Ranked date";
				}
				break;
			}
		}
		return "Pp";
	}

	// Token: 0x06004788 RID: 18312 RVA: 0x001D2258 File Offset: 0x001D0458
	private static string smethod_7(string string_1)
	{
		if (string_1 != null)
		{
			switch (string_1.Length)
			{
			case 2:
			{
				char c = string_1[0];
				if (c <= 'c')
				{
					if (c != 'a')
					{
						if (c == 'c')
						{
							if (string_1 == "cs")
							{
								return "CS";
							}
						}
					}
					else if (string_1 == "ar")
					{
						return "AR";
					}
				}
				else if (c != 'h')
				{
					if (c == 'o')
					{
						if (string_1 == "od")
						{
							return "OD";
						}
					}
				}
				else if (string_1 == "hp")
				{
					return "HP";
				}
				break;
			}
			case 3:
			{
				char c = string_1[0];
				if (c != 'a')
				{
					if (c != 'b')
					{
						if (c == 'l')
						{
							if (string_1 == "len")
							{
								return "length";
							}
						}
					}
					else if (string_1 == "bpm")
					{
						return "BPM";
					}
				}
				else if (string_1 == "acc")
				{
					return "accuracy";
				}
				break;
			}
			case 4:
				if (string_1 == "miss")
				{
					return "miss count";
				}
				break;
			case 5:
			{
				char c = string_1[1];
				if (c != 'c')
				{
					if (c != 'o')
					{
						if (c == 't')
						{
							if (string_1 == "stars")
							{
								return "stars";
							}
						}
					}
					else if (string_1 == "combo")
					{
						return "combo";
					}
				}
				else if (string_1 == "score")
				{
					return "score";
				}
				break;
			}
			case 10:
				if (string_1 == "mods_count")
				{
					return "amount of mods";
				}
				break;
			case 11:
				if (string_1 == "ranked_date")
				{
					return "ranked date";
				}
				break;
			}
		}
		return "pp";
	}

	// Token: 0x06004789 RID: 18313 RVA: 0x001D2450 File Offset: 0x001D0650
	private static string smethod_8(Class80.Class81 class81_0, string string_1)
	{
		if (class81_0.int_0 <= 0)
		{
			return string_1;
		}
		return string.Concat(new string[]
		{
			"[",
			string_1,
			"](",
			GClass522.smethod_2(class81_0.int_0),
			")"
		});
	}

	// Token: 0x0600478A RID: 18314 RVA: 0x001D24A0 File Offset: 0x001D06A0
	private static string Accuracy(Class80.Class81 class81_0, string string_1)
	{
		if (!(string_1 == "acc"))
		{
			return Class126.smethod_0(class81_0.double_0);
		}
		return Math.Round(class81_0.double_0, 5).ToString("0.#####", CultureInfo.InvariantCulture);
	}

	// Token: 0x0600478B RID: 18315 RVA: 0x001D24E4 File Offset: 0x001D06E4
	private static string Stars(Class139.Class140 class140_0)
	{
		double num = Class126.smethod_35(class140_0.class81_0, class140_0.gclass1051_0);
		if (num <= 0.0)
		{
			return "-";
		}
		return Class126.smethod_0(num);
	}

	// Token: 0x0600478C RID: 18316 RVA: 0x000328E8 File Offset: 0x00030AE8
	private static string smethod_9(Class80.Class81 class81_0)
	{
		if (class81_0.int_9 <= 0)
		{
			return "-";
		}
		return class81_0.int_9.ToString(CultureInfo.InvariantCulture) + "x";
	}

	// Token: 0x0600478D RID: 18317 RVA: 0x001D251C File Offset: 0x001D071C
	private static string Condensed(List<Class139.Class140> list_0, string string_1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Class139.Class140 @class in list_0)
		{
			Class80.Class81 class81_ = @class.class81_0;
			stringBuilder.Append("**#").Append(@class.int_0).Append(' ').Append(Class145.smethod_8(class81_, Class126.smethod_38(class81_))).Append("** [").Append(Class145.Stars(@class)).Append("★]\n");
			if (class81_.genum149_0 == GEnum149.OsuMania)
			{
				string value = (class81_.long_0 < 10000L) ? class81_.long_0.ToString(CultureInfo.InvariantCulture) : ((class81_.long_0 / 1000L).ToString(CultureInfo.InvariantCulture) + "K");
				stringBuilder.Append(Class126.smethod_11(class81_.string_6)).Append(" **").Append(Class126.smethod_0(class81_.nullable_1.GetValueOrDefault())).Append("pp** ").Append(Class145.Accuracy(class81_, string_1)).Append("% `").Append(value).Append("` {").Append(class81_.int_5).Append('/').Append(class81_.int_2).Append("/../").Append(class81_.int_7).Append("} **+").Append(Class126.smethod_17(class81_)).Append("** ").Append(Class145.smethod_10(@class, string_1, true)).Append('\n');
			}
			else
			{
				stringBuilder.Append(Class126.smethod_11(class81_.string_6)).Append(" **").Append(Class126.smethod_0(class81_.nullable_1.GetValueOrDefault())).Append("pp** (").Append(Class145.Accuracy(class81_, string_1)).Append("%) [**").Append(class81_.int_8).Append("x**/").Append(Class145.smethod_9(class81_)).Append("] ");
				if (class81_.int_7 > 0)
				{
					stringBuilder.Append(class81_.int_7).Append(Class126.Emote("miss", " miss")).Append(' ');
				}
				stringBuilder.Append("**+").Append(Class126.smethod_17(class81_)).Append("** ").Append(Class145.smethod_10(@class, string_1, true)).Append('\n');
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600478E RID: 18318 RVA: 0x001D27E0 File Offset: 0x001D09E0
	private static string Detailed(List<Class139.Class140> list_0, string string_1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Class139.Class140 @class in list_0)
		{
			Class80.Class81 class81_ = @class.class81_0;
			string string_2 = string.IsNullOrEmpty(class81_.string_4) ? Class126.smethod_4(class81_.string_3) : (Class126.smethod_4(class81_.string_3) + " [" + Class126.smethod_4(class81_.string_4) + "]");
			string value = (class81_.nullable_4 != null) ? Class126.smethod_1(class81_.nullable_4.Value) : Class145.Stars(@class);
			string value2 = string.Concat(new string[]
			{
				"**",
				Class126.smethod_1(class81_.nullable_1.GetValueOrDefault()),
				"**/",
				(class81_.nullable_3 != null) ? Class126.smethod_1(Math.Max(class81_.nullable_3.Value, class81_.nullable_1.GetValueOrDefault())) : "-",
				"PP"
			});
			stringBuilder.Append("**#").Append(@class.int_0).Append(' ').Append(Class145.smethod_8(class81_, string_2)).Append(" +").Append(Class126.smethod_17(class81_)).Append("** [").Append(value).Append("★]\n");
			stringBuilder.Append(Class126.smethod_11(class81_.string_6)).Append(' ').Append(value2).Append(" • ").Append(Class145.Accuracy(class81_, string_1)).Append("% • ").Append(Class126.smethod_3(class81_.long_0)).Append('\n');
			stringBuilder.Append("[ **").Append(class81_.int_8).Append("x**/").Append(Class145.smethod_9(class81_)).Append(" ] • ").Append(Class126.smethod_43(class81_)).Append(" • ").Append(Class145.smethod_10(@class, string_1, false)).Append('\n');
		}
		return stringBuilder.ToString().TrimEnd(new char[]
		{
			'\n'
		});
	}

	// Token: 0x0600478F RID: 18319 RVA: 0x001D2A48 File Offset: 0x001D0C48
	private static string smethod_10(Class139.Class140 class140_0, string string_1, bool bool_0)
	{
		Class80.Class81 class81_ = class140_0.class81_0;
		if (string_1 != null)
		{
			int length = string_1.Length;
			switch (length)
			{
			case 2:
			{
				char c = string_1[0];
				if (c <= 'c')
				{
					if (c != 'a')
					{
						if (c == 'c')
						{
							if (string_1 == "cs")
							{
								return "`CS " + Class126.smethod_0(Class126.smethod_22(class81_, GEnum170.CircleSize)) + "`";
							}
						}
					}
					else if (string_1 == "ar")
					{
						return "`AR " + Class126.smethod_0(Class126.smethod_22(class81_, GEnum170.ApproachRate)) + "`";
					}
				}
				else if (c != 'h')
				{
					if (c == 'o')
					{
						if (string_1 == "od")
						{
							return "`OD " + Class126.smethod_0(Class126.smethod_22(class81_, GEnum170.OverallDifficulty)) + "`";
						}
					}
				}
				else if (string_1 == "hp")
				{
					return "`HP " + Class126.smethod_0(Class126.smethod_22(class81_, GEnum170.DrainRate)) + "`";
				}
				break;
			}
			case 3:
			{
				char c = string_1[0];
				if (c != 'b')
				{
					if (c == 'l')
					{
						if (string_1 == "len")
						{
							return "`" + Class126.smethod_8((int)Class126.smethod_27(class81_)) + "`";
						}
					}
				}
				else if (string_1 == "bpm")
				{
					return "`" + Class126.smethod_0(Class126.smethod_26(class81_)) + "bpm`";
				}
				break;
			}
			case 4:
				break;
			case 5:
				if (string_1 == "score" && bool_0 && class81_.genum149_0 != GEnum149.OsuMania)
				{
					long long_ = class81_.long_0;
					if (long_ > 1000000000L)
					{
						return "`" + ((double)long_ / 1000000000.0).ToString("0.00", CultureInfo.InvariantCulture) + "bn`";
					}
					if (long_ <= 1000000L)
					{
						return "`" + Class126.smethod_3(long_) + "`";
					}
					return "`" + ((double)long_ / 1000000.0).ToString("0.00", CultureInfo.InvariantCulture) + "m`";
				}
				break;
			default:
				if (length == 11)
				{
					if (string_1 == "ranked_date")
					{
						Class126.Class127 @class = Class126.smethod_47(class81_.int_0);
						DateTime? dateTime = (@class != null) ? @class.nullable_0 : null;
						if (dateTime == null)
						{
							return string.Empty;
						}
						return "<t:" + Class126.smethod_6(dateTime.Value) + ":d>";
					}
				}
				break;
			}
		}
		return "<t:" + Class126.smethod_6(class81_.dateTime_0) + ":R>";
	}

	// Token: 0x06004791 RID: 18321 RVA: 0x00032913 File Offset: 0x00030B13
	[CompilerGenerated]
	internal static Comparison<Class139.Class140> smethod_11(Func<Class139.Class140, double> func_0)
	{
		return (Class139.Class140 class140_0, Class139.Class140 class140_1) => func_0(class140_1).CompareTo(func_0(class140_0));
	}

	// Token: 0x04003482 RID: 13442
	private const int int_0 = 20000;

	// Token: 0x04003483 RID: 13443
	private const string string_0 = "Failed to parse mods.\nIf you want included mods, specify it e.g. as `+hrdt`.\nIf you want exact mods, specify it e.g. as `+hdhr!`.\nAnd if you want to exclude mods, specify it e.g. as `-hdnf!`.";

	// Token: 0x04003484 RID: 13444
	[TupleElementNames(new string[]
	{
		"Value",
		"Name"
	})]
	private static readonly ValueTuple<string, string>[] valueTuple_0 = new ValueTuple<string, string>[]
	{
		new ValueTuple<string, string>("acc", "Accuracy"),
		new ValueTuple<string, string>("ar", "Approach Rate (AR)"),
		new ValueTuple<string, string>("bpm", "BPM"),
		new ValueTuple<string, string>("combo", "Combo"),
		new ValueTuple<string, string>("cs", "Circle Size (CS)"),
		new ValueTuple<string, string>("date", "Date"),
		new ValueTuple<string, string>("hp", "Drain Rate (HP)"),
		new ValueTuple<string, string>("len", "Length"),
		new ValueTuple<string, string>("ranked_date", "Map ranked date"),
		new ValueTuple<string, string>("miss", "Misses"),
		new ValueTuple<string, string>("mods_count", "Mods count"),
		new ValueTuple<string, string>("od", "Overall Difficulty (OD)"),
		new ValueTuple<string, string>("pp", "PP"),
		new ValueTuple<string, string>("score", "Score"),
		new ValueTuple<string, string>("stars", "Stars")
	};

	// Token: 0x02000A0E RID: 2574
	private sealed class Class146
	{
		// Token: 0x04003485 RID: 13445
		public GEnum149 genum149_0;

		// Token: 0x04003486 RID: 13446
		public string string_0 = "pp";

		// Token: 0x04003487 RID: 13447
		public Class145.Class147 class147_0;

		// Token: 0x04003488 RID: 13448
		public string string_1;

		// Token: 0x04003489 RID: 13449
		public bool bool_0;

		// Token: 0x0400348A RID: 13450
		public Class145.Class149 class149_0;

		// Token: 0x0400348B RID: 13451
		public string string_2;

		// Token: 0x0400348C RID: 13452
		public bool? nullable_0;

		// Token: 0x0400348D RID: 13453
		public string string_3 = "condensed";

		// Token: 0x0400348E RID: 13454
		public int int_0 = 200;
	}

	// Token: 0x02000A0F RID: 2575
	internal sealed class Class147
	{
		// Token: 0x06004793 RID: 18323 RVA: 0x001D2E7C File Offset: 0x001D107C
		internal static Class145.Class147 smethod_0(string string_0)
		{
			string_0 = string_0.Trim();
			Match match = Regex.Match(string_0, "^\\+(\\w+)!?$");
			Match match2 = Regex.Match(string_0, "^-(\\w+)!$");
			if (match.Success)
			{
				bool flag;
				List<string> list = Class145.Class147.smethod_1(match.Groups[1].Value, out flag);
				if (list == null)
				{
					return null;
				}
				return new Class145.Class147
				{
					enum20_0 = (string_0.EndsWith("!", StringComparison.Ordinal) ? Class145.Class147.Enum20.Exact : Class145.Class147.Enum20.Include),
					list_0 = list
				};
			}
			else if (match2.Success)
			{
				bool flag2;
				List<string> list2 = Class145.Class147.smethod_1(match2.Groups[1].Value, out flag2);
				if (list2 == null)
				{
					return null;
				}
				return new Class145.Class147
				{
					enum20_0 = Class145.Class147.Enum20.Exclude,
					list_0 = list2,
					bool_0 = flag2
				};
			}
			else
			{
				bool flag;
				List<string> list3 = Class145.Class147.smethod_1(string_0, out flag);
				if (list3 == null)
				{
					return null;
				}
				return new Class145.Class147
				{
					enum20_0 = Class145.Class147.Enum20.Exact,
					list_0 = list3
				};
			}
		}

		// Token: 0x06004794 RID: 18324 RVA: 0x001D2F5C File Offset: 0x001D115C
		private static List<string> smethod_1(string string_0, out bool bool_1)
		{
			bool_1 = false;
			string text = string_0.ToUpperInvariant();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			int i = 0;
			while (i < text.Length)
			{
				if (text.Length - i >= 3 && text.Substring(i, 3) == "SV2")
				{
					hashSet.Add("SV2");
					i += 3;
				}
				else
				{
					if (text.Length - i < 2)
					{
						return null;
					}
					string text2 = text.Substring(i, 2);
					i += 2;
					if (text2 == "NM")
					{
						bool_1 = true;
					}
					else
					{
						if (text2 == "V2")
						{
							text2 = "SV2";
						}
						if (!Class145.Class147.list_1.Contains(text2))
						{
							return null;
						}
						hashSet.Add(text2);
					}
				}
			}
			return Class145.Class147.list_1.Where(new Func<string, bool>(hashSet.Contains)).ToList<string>();
		}

		// Token: 0x06004795 RID: 18325 RVA: 0x001D3034 File Offset: 0x001D1234
		internal bool method_0(Class80.Class81 class81_0)
		{
			List<string> played = Class126.smethod_15(class81_0);
			switch (this.enum20_0)
			{
			case Class145.Class147.Enum20.Include:
				if (this.list_0.Count != 0)
				{
					return this.list_0.All(delegate(string string_0)
					{
						if (string_0 == "DT")
						{
							return played.Contains("DT") || played.Contains("NC");
						}
						if (!(string_0 == "SD"))
						{
							return played.Contains(string_0);
						}
						return played.Contains("SD") || played.Contains("PF");
					});
				}
				break;
			case Class145.Class147.Enum20.Exact:
				if (this.list_0.Count != 0)
				{
					goto IL_75;
				}
				break;
			case Class145.Class147.Enum20.Exclude:
			{
				int num = played.Count((string string_0) => !this.list_0.Contains(string_0) && (!(string_0 == "NC") || !this.list_0.Contains("DT")) && (!(string_0 == "PF") || !this.list_0.Contains("SD")));
				if (!this.bool_0)
				{
					return num == played.Count;
				}
				return num > 0;
			}
			default:
				goto IL_75;
			}
			return played.Count == 0;
			IL_75:
			return played.Count == this.list_0.Count && played.All(new Func<string, bool>(this.list_0.Contains));
		}

		// Token: 0x06004796 RID: 18326 RVA: 0x001D3124 File Offset: 0x001D1324
		internal string method_1()
		{
			string text = (this.list_0.Count > 0) ? string.Concat(this.list_0) : "NM";
			Class145.Class147.Enum20 @enum = this.enum20_0;
			if (@enum == Class145.Class147.Enum20.Include)
			{
				return "Include " + text;
			}
			if (@enum != Class145.Class147.Enum20.Exclude)
			{
				return text;
			}
			if (this.bool_0)
			{
				return "Exclude NM (without " + text + ")";
			}
			return "Exclude " + text;
		}

		// Token: 0x0400348F RID: 13455
		private Class145.Class147.Enum20 enum20_0;

		// Token: 0x04003490 RID: 13456
		private List<string> list_0 = new List<string>();

		// Token: 0x04003491 RID: 13457
		private bool bool_0;

		// Token: 0x04003492 RID: 13458
		private static readonly List<string> list_1 = (from keyValuePair_0 in Class126.keyValuePair_0
		select keyValuePair_0.Value).Concat(Class126.string_1).Distinct<string>().ToList<string>();

		// Token: 0x02000A10 RID: 2576
		private enum Enum20
		{
			// Token: 0x04003494 RID: 13460
			Include,
			// Token: 0x04003495 RID: 13461
			Exact,
			// Token: 0x04003496 RID: 13462
			Exclude
		}
	}

	// Token: 0x02000A13 RID: 2579
	internal sealed class Class148
	{
		// Token: 0x17000304 RID: 772
		// (get) Token: 0x0600479F RID: 18335 RVA: 0x000329A9 File Offset: 0x00030BA9
		public bool IsEmpty
		{
			get
			{
				return this.nullable_0 == null && this.nullable_1 == null;
			}
		}

		// Token: 0x060047A0 RID: 18336 RVA: 0x001D3284 File Offset: 0x001D1484
		public void method_0(string string_0, double double_0, double double_1)
		{
			if (string_0 == "=" || string_0 == ":")
			{
				this.nullable_0 = new double?(double_0 - double_1);
				this.nullable_1 = new double?(double_0 + double_1);
				this.bool_0 = true;
				this.bool_1 = true;
				return;
			}
			if (string_0 == "<")
			{
				this.nullable_1 = new double?(double_0 - double_1);
				return;
			}
			if (string_0 == "<=" || string_0 == "<:")
			{
				this.nullable_1 = new double?(double_0 + double_1);
				this.bool_1 = true;
				return;
			}
			if (!(string_0 == ">"))
			{
				this.nullable_0 = new double?(double_0 - double_1);
				this.bool_0 = true;
				return;
			}
			this.nullable_0 = new double?(double_0 + double_1);
		}

		// Token: 0x060047A1 RID: 18337 RVA: 0x001D3358 File Offset: 0x001D1558
		public bool method_1(double double_0)
		{
			return (this.nullable_0 == null || (double_0 >= this.nullable_0.Value && (double_0 != this.nullable_0.Value || this.bool_0))) && (this.nullable_1 == null || (double_0 <= this.nullable_1.Value && (double_0 != this.nullable_1.Value || this.bool_1)));
		}

		// Token: 0x060047A2 RID: 18338 RVA: 0x001D33CC File Offset: 0x001D15CC
		public string method_2()
		{
			if ((this.bool_2 || this.bool_3) && this.nullable_0 != null && this.nullable_1 != null && this.nullable_0.Value == this.nullable_1.Value)
			{
				return this.method_3(this.nullable_0.Value);
			}
			return string.Concat(new string[]
			{
				this.bool_0 ? "[" : "(",
				(this.nullable_0 != null) ? this.method_3(this.nullable_0.Value) : string.Empty,
				(this.nullable_0 == null || this.nullable_1 == null) ? ".." : ",",
				(this.nullable_1 != null) ? this.method_3(this.nullable_1.Value) : string.Empty,
				this.bool_1 ? "]" : ")"
			});
		}

		// Token: 0x060047A4 RID: 18340 RVA: 0x001D34E0 File Offset: 0x001D16E0
		[CompilerGenerated]
		private string method_3(double double_0)
		{
			if (this.bool_2)
			{
				return new DateTime((long)double_0, DateTimeKind.Utc).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
			}
			if (!this.bool_3)
			{
				return double_0.ToString("0.####", CultureInfo.InvariantCulture);
			}
			return ((long)double_0).ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0400349A RID: 13466
		public double? nullable_0;

		// Token: 0x0400349B RID: 13467
		public double? nullable_1;

		// Token: 0x0400349C RID: 13468
		public bool bool_0;

		// Token: 0x0400349D RID: 13469
		public bool bool_1;

		// Token: 0x0400349E RID: 13470
		public bool bool_2;

		// Token: 0x0400349F RID: 13471
		public bool bool_3;
	}

	// Token: 0x02000A14 RID: 2580
	internal sealed class Class149
	{
		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060047A5 RID: 18341 RVA: 0x000329C8 File Offset: 0x00030BC8
		public bool NeedsDifficulty
		{
			get
			{
				return !this.class148_1.IsEmpty;
			}
		}

		// Token: 0x060047A6 RID: 18342 RVA: 0x001D353C File Offset: 0x001D173C
		internal static Class145.Class149 smethod_0(string string_6)
		{
			Class145.Class149 @class = new Class145.Class149();
			StringBuilder stringBuilder = new StringBuilder(string_6);
			int num = 0;
			foreach (object obj in Class145.Class149.regex_0.Matches(string_6))
			{
				Match match = (Match)obj;
				string string_7 = match.Groups["key"].Value.ToLowerInvariant();
				string string_8 = match.Groups["value"].Value.ToLowerInvariant();
				string value = match.Groups["op"].Value;
				if (@class.method_0(string_7, value, string_8))
				{
					int startIndex = match.Groups["key"].Index - num;
					int num2 = match.Groups["value"].Index + match.Groups["value"].Length - match.Groups["key"].Index;
					stringBuilder.Remove(startIndex, num2);
					num += num2;
				}
			}
			@class.string_5 = stringBuilder.ToString().Trim().ToLowerInvariant();
			@class.string_4 = @class.string_5.Split(new char[]
			{
				' ',
				'\t'
			}, StringSplitOptions.RemoveEmptyEntries);
			return @class;
		}

		// Token: 0x060047A7 RID: 18343 RVA: 0x001D36B8 File Offset: 0x001D18B8
		private bool method_0(string string_6, string string_7, string string_8)
		{
			if (string_6 != null)
			{
				switch (string_6.Length)
				{
				case 2:
				{
					char c = string_6[0];
					if (c <= 'h')
					{
						switch (c)
						{
						case 'a':
							if (string_6 == "ar")
							{
								return Class145.Class149.smethod_1(this.class148_2, string_7, string_8, 0.005);
							}
							return false;
						case 'b':
							return false;
						case 'c':
							if (string_6 == "cs")
							{
								return Class145.Class149.smethod_1(this.class148_3, string_7, string_8, 0.005);
							}
							return false;
						case 'd':
							if (!(string_6 == "dr"))
							{
								return false;
							}
							break;
						default:
							if (c != 'h')
							{
								return false;
							}
							if (!(string_6 == "hp"))
							{
								return false;
							}
							break;
						}
						return Class145.Class149.smethod_1(this.class148_4, string_7, string_8, 0.005);
					}
					if (c != 'o')
					{
						if (c != 'p')
						{
							return false;
						}
						if (string_6 == "pp")
						{
							return Class145.Class149.smethod_1(this.class148_0, string_7, string_8, 0.005);
						}
						return false;
					}
					else
					{
						if (string_6 == "od")
						{
							return Class145.Class149.smethod_1(this.class148_5, string_7, string_8, 0.005);
						}
						return false;
					}
					break;
				}
				case 3:
				{
					char c = string_6[0];
					if (c != 'a')
					{
						if (c != 'b')
						{
							if (c != 'l')
							{
								return false;
							}
							if (!(string_6 == "len"))
							{
								return false;
							}
							goto IL_379;
						}
						else
						{
							if (string_6 == "bpm")
							{
								return Class145.Class149.smethod_1(this.class148_7, string_7, string_8, 0.05);
							}
							return false;
						}
					}
					else
					{
						if (!(string_6 == "acc"))
						{
							return false;
						}
						goto IL_47E;
					}
					break;
				}
				case 4:
				{
					char c = string_6[2];
					if (c <= 'f')
					{
						if (c != 'a')
						{
							if (c != 'f')
							{
								return false;
							}
							if (!(string_6 == "diff"))
							{
								return false;
							}
							goto IL_51E;
						}
						else if (!(string_6 == "star"))
						{
							return false;
						}
					}
					else if (c != 's')
					{
						if (c != 't')
						{
							return false;
						}
						if (!(string_6 == "date"))
						{
							return false;
						}
						goto IL_4BC;
					}
					else
					{
						if (!(string_6 == "miss"))
						{
							return false;
						}
						goto IL_4D7;
					}
					break;
				}
				case 5:
				{
					char c = string_6[1];
					if (c <= 'i')
					{
						if (c != 'c')
						{
							if (c != 'i')
							{
								return false;
							}
							if (string_6 == "title")
							{
								return Class145.Class149.Text(ref this.string_2, string_7, string_8);
							}
							return false;
						}
						else
						{
							if (string_6 == "score")
							{
								return Class145.Class149.smethod_1(this.class148_9, string_7, string_8, 0.0);
							}
							return false;
						}
					}
					else if (c != 'm')
					{
						if (c != 'o')
						{
							if (c != 't')
							{
								return false;
							}
							if (!(string_6 == "stars"))
							{
								return false;
							}
						}
						else
						{
							if (!(string_6 == "combo"))
							{
								return false;
							}
							goto IL_445;
						}
					}
					else
					{
						if (!(string_6 == "nmiss"))
						{
							return false;
						}
						goto IL_4D7;
					}
					break;
				}
				case 6:
				{
					char c = string_6[3];
					switch (c)
					{
					case 'g':
						if (string_6 == "length")
						{
							goto IL_379;
						}
						return false;
					case 'h':
					case 'j':
						return false;
					case 'i':
						if (string_6 == "artist")
						{
							return Class145.Class149.Text(ref this.string_0, string_7, string_8);
						}
						return false;
					case 'k':
						if (!(string_6 == "ranked"))
						{
							return false;
						}
						goto IL_539;
					default:
						if (c != 'p')
						{
							if (c != 's')
							{
								return false;
							}
							if (!(string_6 == "misses"))
							{
								return false;
							}
							goto IL_4D7;
						}
						else
						{
							if (!(string_6 == "mapper"))
							{
								return false;
							}
							goto IL_40B;
						}
						break;
					}
					break;
				}
				case 7:
				{
					char c = string_6[0];
					if (c != 'c')
					{
						if (c != 'n')
						{
							if (c != 'v')
							{
								return false;
							}
							if (!(string_6 == "version"))
							{
								return false;
							}
							goto IL_51E;
						}
						else
						{
							if (!(string_6 == "nmisses"))
							{
								return false;
							}
							goto IL_4D7;
						}
					}
					else
					{
						if (string_6 == "creator")
						{
							goto IL_40B;
						}
						return false;
					}
					break;
				}
				case 8:
				{
					char c = string_6[0];
					if (c != 'a')
					{
						if (c != 'e')
						{
							if (c != 'm')
							{
								return false;
							}
							if (string_6 == "maxcombo")
							{
								goto IL_445;
							}
							return false;
						}
						else
						{
							if (!(string_6 == "ended_at"))
							{
								return false;
							}
							goto IL_4BC;
						}
					}
					else
					{
						if (string_6 == "accuracy")
						{
							goto IL_47E;
						}
						return false;
					}
					break;
				}
				case 9:
				{
					char c = string_6[0];
					if (c != 'c')
					{
						if (c != 's')
						{
							return false;
						}
						if (string_6 == "scoredate")
						{
							goto IL_4BC;
						}
						return false;
					}
					else
					{
						if (string_6 == "countmiss")
						{
							goto IL_4D7;
						}
						return false;
					}
					break;
				}
				case 10:
				{
					char c = string_6[0];
					if (c != 'd')
					{
						if (c != 'r')
						{
							return false;
						}
						if (!(string_6 == "rankeddate"))
						{
							return false;
						}
						goto IL_539;
					}
					else
					{
						if (string_6 == "difficulty")
						{
							goto IL_51E;
						}
						return false;
					}
					break;
				}
				case 11:
					if (string_6 == "ranked_date")
					{
						goto IL_539;
					}
					return false;
				default:
					return false;
				}
				return Class145.Class149.smethod_1(this.class148_1, string_7, string_8, 0.005);
				IL_379:
				return this.method_1(string_7, string_8);
				IL_40B:
				return Class145.Class149.Text(ref this.string_1, string_7, string_8);
				IL_445:
				return Class145.Class149.smethod_1(this.class148_10, string_7, string_8, 0.0);
				IL_47E:
				return Class145.Class149.smethod_1(this.class148_8, string_7, string_8, 0.005);
				IL_4BC:
				return Class145.Class149.smethod_2(this.class148_12, string_7, string_8);
				IL_4D7:
				return Class145.Class149.smethod_1(this.class148_11, string_7, string_8, 0.0);
				IL_51E:
				return Class145.Class149.Text(ref this.string_3, string_7, string_8);
				IL_539:
				return Class145.Class149.smethod_2(this.class148_13, string_7, string_8);
			}
			return false;
		}

		// Token: 0x060047A8 RID: 18344 RVA: 0x001D3C10 File Offset: 0x001D1E10
		private static bool smethod_1(Class145.Class148 class148_14, string string_6, string string_7, double double_0)
		{
			double double_;
			if (!double.TryParse(string_7, NumberStyles.Float, CultureInfo.InvariantCulture, out double_))
			{
				return false;
			}
			class148_14.method_0(string_6, double_, double_0);
			return true;
		}

		// Token: 0x060047A9 RID: 18345 RVA: 0x001D3C40 File Offset: 0x001D1E40
		private bool method_1(string string_6, string string_7)
		{
			double num;
			if (!double.TryParse(string_7.TrimEnd(new char[]
			{
				'm',
				's',
				'h'
			}), NumberStyles.Float, CultureInfo.InvariantCulture, out num))
			{
				return false;
			}
			double num2 = string_7.EndsWith("ms", StringComparison.Ordinal) ? 0.001 : ((double)(string_7.EndsWith("s", StringComparison.Ordinal) ? 1 : (string_7.EndsWith("m", StringComparison.Ordinal) ? 60 : (string_7.EndsWith("h", StringComparison.Ordinal) ? 3600 : 1))));
			this.class148_6.method_0(string_6, num * num2, num2 / 2.0);
			return true;
		}

		// Token: 0x060047AA RID: 18346 RVA: 0x001D3CE8 File Offset: 0x001D1EE8
		private static bool smethod_2(Class145.Class148 class148_14, string string_6, string string_7)
		{
			DateTime dateTime;
			if (!DateTime.TryParseExact(string_7, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out dateTime))
			{
				return false;
			}
			class148_14.method_0(string_6, (double)dateTime.Date.Ticks, 0.0);
			return true;
		}

		// Token: 0x060047AB RID: 18347 RVA: 0x000329D8 File Offset: 0x00030BD8
		private static bool Text(ref string string_6, string string_7, string string_8)
		{
			if (string_7 != "=" && string_7 != ":")
			{
				return false;
			}
			string_6 = string_8.Trim(new char[]
			{
				'"'
			});
			return true;
		}

		// Token: 0x060047AC RID: 18348 RVA: 0x001D3D30 File Offset: 0x001D1F30
		internal bool method_2(Class139.Class140 class140_0)
		{
			Class80.Class81 class81_ = class140_0.class81_0;
			bool flag;
			if ((flag = (this.class148_10.method_1((double)class81_.int_8) && this.class148_11.method_1((double)class81_.int_7) && this.class148_9.method_1((double)class81_.long_0) && this.class148_12.method_1((double)class81_.dateTime_0.Date.Ticks) && this.class148_0.method_1(class81_.nullable_1.GetValueOrDefault()) && this.class148_8.method_1(class81_.double_0) && (this.class148_1.IsEmpty || this.class148_1.method_1(Class126.smethod_35(class81_, class140_0.gclass1051_0))))) && !this.class148_13.IsEmpty)
			{
				Class126.Class127 @class = Class126.smethod_47(class81_.int_0);
				DateTime? dateTime = (@class != null) ? @class.nullable_0 : null;
				flag = (dateTime != null && this.class148_13.method_1((double)dateTime.Value.Date.Ticks));
			}
			if (!flag || !this.class148_2.method_1(Class126.smethod_22(class81_, GEnum170.ApproachRate)) || !this.class148_3.method_1(Class126.smethod_22(class81_, GEnum170.CircleSize)) || !this.class148_4.method_1(Class126.smethod_22(class81_, GEnum170.DrainRate)) || !this.class148_5.method_1(Class126.smethod_22(class81_, GEnum170.OverallDifficulty)) || !this.class148_6.method_1(Class126.smethod_27(class81_)) || !this.class148_7.method_1(Class126.smethod_26(class81_)))
			{
				return false;
			}
			string artist = (class81_.string_2 ?? string.Empty).ToLowerInvariant();
			string creator = (class81_.string_5 ?? string.Empty).ToLowerInvariant();
			string version = (class81_.string_4 ?? string.Empty).ToLowerInvariant();
			string title = (class81_.string_3 ?? string.Empty).ToLowerInvariant();
			return (this.string_0 == null || !(this.string_0 != artist)) && (this.string_1 == null || !(this.string_1 != creator)) && (this.string_3 == null || !(this.string_3 != version)) && (this.string_2 == null || !(this.string_2 != title)) && this.string_4.All((string string_0) => artist.Contains(string_0) || creator.Contains(string_0) || version.Contains(string_0) || title.Contains(string_0));
		}

		// Token: 0x060047AD RID: 18349 RVA: 0x001D3FD4 File Offset: 0x001D21D4
		internal void Display(StringBuilder stringBuilder_0)
		{
			Class145.Class149.<>c__DisplayClass30_0 CS$<>8__locals1;
			CS$<>8__locals1.content = stringBuilder_0;
			Class145.Class149.smethod_3("AR", this.class148_2, ref CS$<>8__locals1);
			Class145.Class149.smethod_3("CS", this.class148_3, ref CS$<>8__locals1);
			Class145.Class149.smethod_3("HP", this.class148_4, ref CS$<>8__locals1);
			Class145.Class149.smethod_3("OD", this.class148_5, ref CS$<>8__locals1);
			Class145.Class149.smethod_3("Length", this.class148_6, ref CS$<>8__locals1);
			Class145.Class149.smethod_3("Stars", this.class148_1, ref CS$<>8__locals1);
			Class145.Class149.smethod_3("PP", this.class148_0, ref CS$<>8__locals1);
			Class145.Class149.smethod_3("BPM", this.class148_7, ref CS$<>8__locals1);
			Class145.Class149.smethod_3("Accuracy", this.class148_8, ref CS$<>8__locals1);
			Class145.Class149.smethod_3("Combo", this.class148_10, ref CS$<>8__locals1);
			Class145.Class149.smethod_3("Misses", this.class148_11, ref CS$<>8__locals1);
			Class145.Class149.smethod_3("Score", this.class148_9, ref CS$<>8__locals1);
			Class145.Class149.smethod_4("Artist", this.string_0, ref CS$<>8__locals1);
			Class145.Class149.smethod_4("Title", this.string_2, ref CS$<>8__locals1);
			Class145.Class149.smethod_4("Version", this.string_3, ref CS$<>8__locals1);
			Class145.Class149.smethod_4("Creator", this.string_1, ref CS$<>8__locals1);
			Class145.Class149.smethod_3("Date", this.class148_12, ref CS$<>8__locals1);
			Class145.Class149.smethod_3("Ranked", this.class148_13, ref CS$<>8__locals1);
			if (this.string_5.Length > 0)
			{
				bool flag;
				if (this.string_0 == null && this.string_2 == null && this.string_3 == null && this.string_1 == null)
				{
					flag = new Class145.Class148[]
					{
						this.class148_0,
						this.class148_1,
						this.class148_2,
						this.class148_3,
						this.class148_4,
						this.class148_5,
						this.class148_6,
						this.class148_7,
						this.class148_8,
						this.class148_9,
						this.class148_10,
						this.class148_11,
						this.class148_12,
						this.class148_13
					}.Any((Class145.Class148 class148_0) => !class148_0.IsEmpty);
				}
				else
				{
					flag = true;
				}
				bool flag2 = flag;
				CS$<>8__locals1.content.Append(" • `").Append(flag2 ? "Remaining query: " : "Query: ").Append(this.string_5).Append('`');
			}
		}

		// Token: 0x060047B0 RID: 18352 RVA: 0x00032A1C File Offset: 0x00030C1C
		[CompilerGenerated]
		internal static void smethod_3(string string_6, Class145.Class148 class148_14, ref Class145.Class149.<>c__DisplayClass30_0 <>c__DisplayClass30_0_0)
		{
			if (!class148_14.IsEmpty)
			{
				<>c__DisplayClass30_0_0.content.Append(" • `").Append(string_6).Append(": ").Append(class148_14.method_2()).Append('`');
			}
		}

		// Token: 0x060047B1 RID: 18353 RVA: 0x00032A59 File Offset: 0x00030C59
		[CompilerGenerated]
		internal static void smethod_4(string string_6, string string_7, ref Class145.Class149.<>c__DisplayClass30_0 <>c__DisplayClass30_0_0)
		{
			if (string_7 != null)
			{
				<>c__DisplayClass30_0_0.content.Append(" • `").Append(string_6).Append(": ").Append(string_7).Append('`');
			}
		}

		// Token: 0x040034A0 RID: 13472
		public readonly Class145.Class148 class148_0 = new Class145.Class148();

		// Token: 0x040034A1 RID: 13473
		public readonly Class145.Class148 class148_1 = new Class145.Class148();

		// Token: 0x040034A2 RID: 13474
		public readonly Class145.Class148 class148_2 = new Class145.Class148();

		// Token: 0x040034A3 RID: 13475
		public readonly Class145.Class148 class148_3 = new Class145.Class148();

		// Token: 0x040034A4 RID: 13476
		public readonly Class145.Class148 class148_4 = new Class145.Class148();

		// Token: 0x040034A5 RID: 13477
		public readonly Class145.Class148 class148_5 = new Class145.Class148();

		// Token: 0x040034A6 RID: 13478
		public readonly Class145.Class148 class148_6 = new Class145.Class148();

		// Token: 0x040034A7 RID: 13479
		public readonly Class145.Class148 class148_7 = new Class145.Class148();

		// Token: 0x040034A8 RID: 13480
		public readonly Class145.Class148 class148_8 = new Class145.Class148();

		// Token: 0x040034A9 RID: 13481
		public readonly Class145.Class148 class148_9 = new Class145.Class148
		{
			bool_3 = true
		};

		// Token: 0x040034AA RID: 13482
		public readonly Class145.Class148 class148_10 = new Class145.Class148
		{
			bool_3 = true
		};

		// Token: 0x040034AB RID: 13483
		public readonly Class145.Class148 class148_11 = new Class145.Class148
		{
			bool_3 = true
		};

		// Token: 0x040034AC RID: 13484
		public readonly Class145.Class148 class148_12 = new Class145.Class148
		{
			bool_2 = true
		};

		// Token: 0x040034AD RID: 13485
		public readonly Class145.Class148 class148_13 = new Class145.Class148
		{
			bool_2 = true
		};

		// Token: 0x040034AE RID: 13486
		public string string_0;

		// Token: 0x040034AF RID: 13487
		public string string_1;

		// Token: 0x040034B0 RID: 13488
		public string string_2;

		// Token: 0x040034B1 RID: 13489
		public string string_3;

		// Token: 0x040034B2 RID: 13490
		public string[] string_4 = new string[0];

		// Token: 0x040034B3 RID: 13491
		private string string_5 = string.Empty;

		// Token: 0x040034B4 RID: 13492
		private static readonly Regex regex_0 = new Regex("\\b(?<key>\\w+)(?<op>(:|=|(>|<)(:|=)?))(?<value>(\".*\")|(\\S*))", RegexOptions.Compiled);
	}
}
