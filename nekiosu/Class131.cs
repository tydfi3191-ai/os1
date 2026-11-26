using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020009D5 RID: 2517
internal static class Class131
{
	// Token: 0x0600467C RID: 18044 RVA: 0x0003217E File Offset: 0x0003037E
	internal static GClass499 smethod_0()
	{
		return Class125.smethod_1("mostplayed", "Display the most played maps of a user");
	}

	// Token: 0x0600467D RID: 18045 RVA: 0x001C790C File Offset: 0x001C5B0C
	internal static GClass499 smethod_1()
	{
		GClass499 gclass = Class125.smethod_1("rl", "Show all recent plays of a user");
		GClass499 gclass2 = Class125.smethod_2(3, "sort", "Choose how the scores should be ordered");
		gclass2["choices"] = new GClass497(Class131.valueTuple_0.Select(delegate([TupleElementNames(new string[]
		{
			"Value",
			"Name"
		})] ValueTuple<string, string> valueTuple_0)
		{
			GClass499 gclass3 = new GClass499();
			gclass3["name"] = valueTuple_0.Item2;
			gclass3["value"] = valueTuple_0.Item1;
			return gclass3;
		}));
		gclass["options"] = new GClass497
		{
			Class125.smethod_3(true),
			Class125.smethod_2(3, "query", "Specify a search query containing artist, difficulty, AR, BPM, ..."),
			Class125.smethod_4(),
			gclass2,
			Class125.smethod_2(5, "passes", "Specify whether only passes should be considered"),
			Class125.smethod_2(3, "mods", "Specify mods (`+mods` for included, `+mods!` for exact, `-mods!` for excluded)")
		};
		return gclass;
	}

	// Token: 0x0600467E RID: 18046 RVA: 0x001C79E4 File Offset: 0x001C5BE4
	internal static void smethod_2(GClass499 gclass499_0)
	{
		List<Class62.Class66> maps = (from class66_0 in Class62.smethod_14(Class126.ProfileName, GEnum149.Osu) ?? new List<Class62.Class66>()
		orderby class66_0.int_0 descending
		select class66_0).ToList<Class62.Class66>();
		Class129.Start(gclass499_, maps.Count, 10, 0, delegate(Class129.Class130 class130_0, GClass499 gclass499_0)
		{
			Class126.Class128 @class = new Class126.Class128(delegate()
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (Class62.Class66 class2 in maps.Skip(class130_0.int_0).Take(class130_0.int_2))
				{
					GClass1051 gclass = class2.gclass1051_0 ?? GClass1507.smethod_7(class2.string_0);
					string text = (gclass != null) ? string.Concat(new string[]
					{
						Class126.smethod_4(gclass.string_0),
						" - ",
						Class126.smethod_4(gclass.string_3),
						" [",
						Class126.smethod_4(gclass.string_21),
						"]"
					}) : Class126.smethod_4(class2.string_1 ?? class2.string_0);
					string value = (gclass == null || gclass.int_2 <= 0) ? text : string.Concat(new string[]
					{
						"[",
						text,
						"](",
						GClass522.smethod_2(gclass.int_2),
						")"
					});
					double num = 0.0;
					try
					{
						num = ((gclass != null) ? gclass.method_17(GEnum149.Osu, GEnum148.None) : 0.0);
					}
					catch (Exception)
					{
					}
					stringBuilder.Append("**[").Append(class2.int_0).Append("]** ").Append(value).Append(" [").Append((num > 0.0) ? Class126.smethod_1(num) : "-").Append("★]\n");
				}
				byte[] array = Class126.smethod_46();
				GClass499 gclass2 = new GClass499();
				gclass2["color"] = 2067276;
				gclass2["author"] = Class126.Author(GEnum149.Osu);
				gclass2["title"] = "Most played maps:";
				gclass2["description"] = ((stringBuilder.Length > 0) ? stringBuilder.ToString() : "No plays");
				string key = "footer";
				GClass499 gclass3 = new GClass499();
				gclass3["text"] = "Page " + class130_0.Page.ToString() + "/" + class130_0.LastPage.ToString();
				gclass2[key] = gclass3;
				GClass499 gclass4 = gclass2;
				if (array != null)
				{
					GClass499 gclass5 = gclass4;
					string key2 = "thumbnail";
					GClass499 gclass6 = new GClass499();
					gclass6["url"] = "attachment://avatar.jpg";
					gclass5[key2] = gclass6;
				}
				GClass499 gclass7 = new GClass499();
				gclass7["embeds"] = new GClass497(gclass4);
				gclass7["components"] = Class129.Buttons(class130_0);
				GClass499 gclass499_2 = gclass7;
				Class129.Edit(class130_0, gclass499_0, gclass499_2, (array != null) ? "avatar.jpg" : null, array);
			});
			Class126.smethod_45(@class, GEnum149.Osu);
			@class.Start(8000);
		}, null, false);
	}

	// Token: 0x0600467F RID: 18047 RVA: 0x001C7A60 File Offset: 0x001C5C60
	internal static void smethod_3(GClass499 gclass499_0)
	{
		Class131.<>c__DisplayClass4_0 CS$<>8__locals1 = new Class131.<>c__DisplayClass4_0();
		CS$<>8__locals1.interaction = gclass499_0;
		Dictionary<string, GClass495> dictionary_ = Class125.Options(CS$<>8__locals1.interaction);
		Class131.<>c__DisplayClass4_0 CS$<>8__locals2 = CS$<>8__locals1;
		string text = Class125.Text(dictionary_, "grade");
		CS$<>8__locals2.grade = ((text != null) ? text.ToUpperInvariant() : null);
		CS$<>8__locals1.passes = Class125.smethod_5(dictionary_, "passes");
		CS$<>8__locals1.sort = Class125.Text(dictionary_, "sort");
		CS$<>8__locals1.query = Class125.Text(dictionary_, "query");
		string text2 = Class125.Text(dictionary_, "mods");
		CS$<>8__locals1.mode = Class125.Mode(dictionary_);
		CS$<>8__locals1.mods = null;
		if (text2 != null)
		{
			CS$<>8__locals1.mods = Class145.Class147.smethod_0(text2);
			if (CS$<>8__locals1.mods == null)
			{
				Class126.smethod_57(CS$<>8__locals1.interaction, "Failed to parse mods.\nIf you want included mods, specify it e.g. as `+hrdt`.\nIf you want exact mods, specify it e.g. as `+hdhr!`.\nAnd if you want to exclude mods, specify it e.g. as `-hdnf!`.");
				return;
			}
		}
		if (CS$<>8__locals1.grade == "F" && CS$<>8__locals1.passes.GetValueOrDefault())
		{
			Class126.smethod_57(CS$<>8__locals1.interaction, ":clown:");
			return;
		}
		string profileName = Class126.ProfileName;
		List<Class80.Class81> list = (from class81_0 in Class80.Get(profileName)
		where class81_0.genum149_0 == CS$<>8__locals1.mode
		select class81_0).ToList<Class80.Class81>();
		if (list.Count == 0)
		{
			Class126.smethod_57(CS$<>8__locals1.interaction, string.Concat(new string[]
			{
				"No recent ",
				Class126.smethod_41(CS$<>8__locals1.mode),
				"plays found for user `",
				profileName,
				"`"
			}));
			return;
		}
		CS$<>8__locals1.criteria = (string.IsNullOrWhiteSpace(CS$<>8__locals1.query) ? null : Class145.Class149.smethod_0(CS$<>8__locals1.query));
		CS$<>8__locals1.items = list.Select((Class80.Class81 class81_0, int int_0) => new Class139.Class140
		{
			class81_0 = class81_0,
			gclass1051_0 = GClass1507.smethod_7(class81_0.string_1),
			int_0 = int_0 + 1
		}).Where(delegate(Class139.Class140 class140_0)
		{
			Class80.Class81 class81_ = class140_0.class81_0;
			return (CS$<>8__locals1.grade == null || !((CS$<>8__locals1.grade == "F") ? class81_.bool_2 : (!class81_.bool_2 || Class126.smethod_12(class81_.string_6) != CS$<>8__locals1.grade))) && (CS$<>8__locals1.grade != null || CS$<>8__locals1.passes == null || class81_.bool_2 == CS$<>8__locals1.passes.Value) && (CS$<>8__locals1.mods == null || CS$<>8__locals1.mods.method_0(class81_)) && (CS$<>8__locals1.criteria == null || CS$<>8__locals1.criteria.method_2(class140_0));
		}).ToList<Class139.Class140>();
		Class129.smethod_2(CS$<>8__locals1.interaction);
		bool flag = CS$<>8__locals1.sort == "stars" || CS$<>8__locals1.sort == "pp" || (CS$<>8__locals1.criteria != null && CS$<>8__locals1.criteria.NeedsDifficulty);
		Class126.Class128 @class = new Class126.Class128(delegate()
		{
			Class131.smethod_5(CS$<>8__locals1.items, CS$<>8__locals1.sort);
			string content = Class131.smethod_6(CS$<>8__locals1.grade, CS$<>8__locals1.mods, CS$<>8__locals1.query);
			Class129.Start(CS$<>8__locals1.interaction, CS$<>8__locals1.items.Count, 10, 0, delegate(Class129.Class130 class130_0, GClass499 gclass499_0)
			{
				List<Class139.Class140> page = CS$<>8__locals1.items.Skip(class130_0.int_0).Take(class130_0.int_2).ToList<Class139.Class140>();
				Class126.Class128 class3 = new Class126.Class128(delegate()
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (Class139.Class140 class5 in page)
					{
						Class126.smethod_34(class5.class81_0, class5.gclass1051_0, null);
						Class80.Class81 class81_ = class5.class81_0;
						string text3 = string.IsNullOrEmpty(class81_.string_4) ? Class126.smethod_4(class81_.string_3) : (Class126.smethod_4(class81_.string_3) + " [" + Class126.smethod_4(class81_.string_4) + "]");
						string value = (class81_.int_0 > 0) ? string.Concat(new string[]
						{
							"[",
							text3,
							"](",
							GClass522.smethod_2(class81_.int_0),
							")"
						}) : text3;
						stringBuilder.Append("**#").Append(class5.int_0).Append(' ').Append(Class131.smethod_4(class81_)).Append('\t').Append(value).Append("** [").Append((class81_.nullable_4 != null) ? Class126.smethod_1(class81_.nullable_4.Value) : "-").Append("★]");
						if (class81_.genum149_0 == GEnum149.OsuMania)
						{
							stringBuilder.Append('\t').Append(Class126.Keys(class81_, class5.gclass1051_0));
						}
						stringBuilder.Append('\n');
						string value2 = ((class81_.nullable_1 != null) ? ("**" + Class126.smethod_1(class81_.nullable_1.Value) + "**") : "-") + "/" + ((class81_.nullable_3 != null) ? Class126.smethod_1(Math.Max(class81_.nullable_3.Value, class81_.nullable_1.GetValueOrDefault())) : "-") + "PP";
						stringBuilder.Append(value2).Append("\t[ **").Append(class81_.int_8).Append("x**/").Append((class81_.int_9 > 0) ? (class81_.int_9.ToString() + "x") : "-").Append(" ]\t(").Append(Class126.smethod_0(class81_.double_0)).Append("%)\t<t:").Append(Class126.smethod_6(class81_.dateTime_0)).Append(":R>\n");
					}
					byte[] array = Class126.smethod_46();
					GClass499 gclass = new GClass499();
					gclass["color"] = 2067276;
					gclass["author"] = Class126.Author(CS$<>8__locals1.mode);
					gclass["title"] = "List of recent scores:";
					gclass["description"] = ((stringBuilder.Length > 0) ? stringBuilder.ToString() : "No recent scores found");
					string key = "footer";
					GClass499 gclass2 = new GClass499();
					gclass2["text"] = "Page " + class130_0.Page.ToString() + "/" + class130_0.LastPage.ToString();
					gclass[key] = gclass2;
					GClass499 gclass3 = gclass;
					if (array != null)
					{
						GClass499 gclass4 = gclass3;
						string key2 = "thumbnail";
						GClass499 gclass5 = new GClass499();
						gclass5["url"] = "attachment://avatar.jpg";
						gclass4[key2] = gclass5;
					}
					GClass499 gclass6 = new GClass499();
					gclass6["content"] = (content ?? string.Empty);
					gclass6["embeds"] = new GClass497(gclass3);
					gclass6["components"] = Class129.Buttons(class130_0);
					GClass499 gclass499_2 = gclass6;
					Class129.Edit(class130_0, gclass499_0, gclass499_2, (array != null) ? "avatar.jpg" : null, array);
				});
				foreach (Class139.Class140 class4 in page)
				{
					Class126.smethod_33(class4.class81_0, class4.gclass1051_0, null, class3);
				}
				Class126.smethod_45(class3, CS$<>8__locals1.mode);
				class3.Start(8000);
			}, null, true);
		});
		foreach (Class139.Class140 class2 in CS$<>8__locals1.items)
		{
			if (flag)
			{
				Class126.smethod_33(class2.class81_0, class2.gclass1051_0, null, @class);
			}
			if (CS$<>8__locals1.sort == "ranked_date")
			{
				Class126.smethod_48(class2.class81_0.int_0, @class);
			}
		}
		@class.Start((flag || CS$<>8__locals1.sort == "ranked_date") ? 20000 : 0);
	}

	// Token: 0x06004680 RID: 18048 RVA: 0x001C7D24 File Offset: 0x001C5F24
	private static string smethod_4(Class80.Class81 class81_0)
	{
		string text = Class126.smethod_17(class81_0);
		string text2 = Class126.smethod_11(class81_0.bool_2 ? class81_0.string_6 : "F");
		if (!class81_0.bool_2 && class81_0.genum149_0 != GEnum149.CatchTheBeat)
		{
			text2 = text2 + "@" + ((class81_0.int_10 > 0) ? (100 * class81_0.TotalHits / class81_0.int_10) : 100).ToString() + "%";
		}
		if (!(text == "NM"))
		{
			return text2 + " +" + text;
		}
		return text2;
	}

	// Token: 0x06004681 RID: 18049 RVA: 0x001C7DB8 File Offset: 0x001C5FB8
	private static void smethod_5(List<Class139.Class140> list_0, string string_0)
	{
		if (string_0 != null && !(string_0 == "date"))
		{
			Func<Class139.Class140, double> key2;
			if (string_0 != null)
			{
				switch (string_0.Length)
				{
				case 2:
					if (string_0 == "pp")
					{
						key2 = ((Class139.Class140 class140_0) => class140_0.class81_0.nullable_1.GetValueOrDefault());
						goto IL_2C1;
					}
					break;
				case 3:
				{
					char c = string_0[0];
					if (c != 'a')
					{
						if (c != 'b')
						{
							if (c == 'l')
							{
								if (string_0 == "len")
								{
									key2 = ((Class139.Class140 class140_0) => Class126.smethod_27(class140_0.class81_0));
									goto IL_2C1;
								}
							}
						}
						else if (string_0 == "bpm")
						{
							key2 = ((Class139.Class140 class140_0) => Class126.smethod_26(class140_0.class81_0));
							goto IL_2C1;
						}
					}
					else if (string_0 == "acc")
					{
						key2 = ((Class139.Class140 class140_0) => class140_0.class81_0.double_0);
						goto IL_2C1;
					}
					break;
				}
				case 5:
				{
					char c = string_0[1];
					if (c != 'c')
					{
						if (c != 'o')
						{
							if (c == 't')
							{
								if (string_0 == "stars")
								{
									key2 = ((Class139.Class140 class140_0) => Class126.smethod_35(class140_0.class81_0, class140_0.gclass1051_0));
									goto IL_2C1;
								}
							}
						}
						else if (string_0 == "combo")
						{
							key2 = ((Class139.Class140 class140_0) => (double)class140_0.class81_0.int_8);
							goto IL_2C1;
						}
					}
					else if (string_0 == "score")
					{
						key2 = ((Class139.Class140 class140_0) => (double)class140_0.class81_0.long_0);
						goto IL_2C1;
					}
					break;
				}
				case 6:
					if (string_0 == "misses")
					{
						key2 = ((Class139.Class140 class140_0) => (double)class140_0.class81_0.int_7);
						goto IL_2C1;
					}
					break;
				case 10:
					if (string_0 == "mods_count")
					{
						key2 = ((Class139.Class140 class140_0) => (double)Class126.smethod_18(class140_0.class81_0));
						goto IL_2C1;
					}
					break;
				case 11:
					if (string_0 == "ranked_date")
					{
						key2 = delegate(Class139.Class140 class140_0)
						{
							Class126.Class127 @class = Class126.smethod_47(class140_0.class81_0.int_0);
							return (double)((@class != null) ? ((@class.nullable_0 != null) ? new long?(@class.nullable_0.GetValueOrDefault().Ticks) : null) : null).GetValueOrDefault();
						};
						goto IL_2C1;
					}
					break;
				}
			}
			key2 = ((Class139.Class140 class140_0) => 0.0);
			IL_2C1:
			Func<Class139.Class140, double> key = key2;
			List<ValueTuple<Class139.Class140, int>> list = list_0.Select((Class139.Class140 class140_0, int int_0) => new ValueTuple<Class139.Class140, int>(class140_0, int_0)).ToList<ValueTuple<Class139.Class140, int>>();
			list.Sort(delegate([TupleElementNames(new string[]
			{
				"Item",
				"Index"
			})] ValueTuple<Class139.Class140, int> valueTuple_0, [TupleElementNames(new string[]
			{
				"Item",
				"Index"
			})] ValueTuple<Class139.Class140, int> valueTuple_1)
			{
				int num = key(valueTuple_1.Item1).CompareTo(key(valueTuple_0.Item1));
				if (num == 0)
				{
					return valueTuple_0.Item2.CompareTo(valueTuple_1.Item2);
				}
				return num;
			});
			list_0.Clear();
			list_0.AddRange(from valueTuple_0 in list
			select valueTuple_0.Item1);
			return;
		}
	}

	// Token: 0x06004682 RID: 18050 RVA: 0x001C80FC File Offset: 0x001C62FC
	private static string smethod_6(string string_0, Class145.Class147 class147_0, string string_1)
	{
		List<string> list = new List<string>();
		if (string_0 != null)
		{
			list.Add("`Grade: " + ((string_0 == "SS") ? "X" : string_0) + "`");
		}
		if (class147_0 != null)
		{
			list.Add("`Mods: " + class147_0.method_1() + "`");
		}
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			list.Add("`Query: " + string_1 + "`");
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return string.Join(" ~ ", list);
	}

	// Token: 0x0400337B RID: 13179
	[TupleElementNames(new string[]
	{
		"Value",
		"Name"
	})]
	private static readonly ValueTuple<string, string>[] valueTuple_0 = new ValueTuple<string, string>[]
	{
		new ValueTuple<string, string>("acc", "Accuracy"),
		new ValueTuple<string, string>("bpm", "BPM"),
		new ValueTuple<string, string>("combo", "Combo"),
		new ValueTuple<string, string>("date", "Date"),
		new ValueTuple<string, string>("len", "Length"),
		new ValueTuple<string, string>("misses", "Misses"),
		new ValueTuple<string, string>("mods_count", "Mods count"),
		new ValueTuple<string, string>("pp", "PP"),
		new ValueTuple<string, string>("ranked_date", "Map ranked date"),
		new ValueTuple<string, string>("score", "Score"),
		new ValueTuple<string, string>("stars", "Stars")
	};
}
