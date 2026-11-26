using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

// Token: 0x020009DD RID: 2525
internal static class Class132
{
	// Token: 0x060046A4 RID: 18084 RVA: 0x001C8CBC File Offset: 0x001C6EBC
	internal static GClass499 smethod_0()
	{
		GClass499 gclass = Class125.smethod_1("nochoke", "How the top plays would look like with only full combos");
		GClass499 gclass2 = Class125.smethod_2(4, "miss_limit", "Only unchoke scores with at most this many misses");
		gclass2["min_value"] = 0;
		GClass499 gclass3 = Class125.smethod_2(3, "version", "Specify a version to unchoke scores");
		GClass499 gclass4 = gclass3;
		string key = "choices";
		object[] array = new object[2];
		int num = 0;
		GClass499 gclass5 = new GClass499();
		gclass5["name"] = "Unchoke";
		gclass5["value"] = "unchoke";
		array[num] = gclass5;
		int num2 = 1;
		GClass499 gclass6 = new GClass499();
		gclass6["name"] = "Perfect";
		gclass6["value"] = "perfect";
		array[num2] = gclass6;
		gclass4[key] = new GClass497(array);
		GClass499 gclass7 = Class125.smethod_2(3, "filter", "Filter out certain scores");
		GClass499 gclass8 = gclass7;
		string key2 = "choices";
		object[] array2 = new object[2];
		int num3 = 0;
		GClass499 gclass9 = new GClass499();
		gclass9["name"] = "Only keep chokes";
		gclass9["value"] = "only_chokes";
		array2[num3] = gclass9;
		int num4 = 1;
		GClass499 gclass10 = new GClass499();
		gclass10["name"] = "Remove all chokes";
		gclass10["value"] = "remove_chokes";
		array2[num4] = gclass10;
		gclass8[key2] = new GClass497(array2);
		gclass["options"] = new GClass497(new object[]
		{
			Class125.smethod_3(false),
			gclass2,
			gclass3,
			gclass7
		});
		return gclass;
	}

	// Token: 0x060046A5 RID: 18085 RVA: 0x001C8E40 File Offset: 0x001C7040
	internal static void smethod_1(GClass499 gclass499_0)
	{
		Dictionary<string, GClass495> dictionary = Class125.Options(gclass499_0);
		GClass495 gclass495_;
		int missLimit = dictionary.TryGetValue("miss_limit", out gclass495_) ? ((int?)gclass495_).GetValueOrDefault(int.MaxValue) : int.MaxValue;
		bool perfect = Class125.Text(dictionary, "version") == "perfect";
		string filter = Class125.Text(dictionary, "filter");
		GEnum149 mode = Class125.Mode(dictionary);
		List<Class139.Class140> items = Class145.smethod_2(200, mode);
		Class129.smethod_2(gclass499_0);
		Class126.Class128 @class = new Class126.Class128(delegate()
		{
			Class132.Show(gclass499_0, mode, items, missLimit, perfect, filter);
		});
		foreach (Class139.Class140 class2 in items)
		{
			Class126.smethod_33(class2.class81_0, class2.gclass1051_0, class2.gclass934_0, @class);
		}
		@class.Start(30000);
	}

	// Token: 0x060046A6 RID: 18086 RVA: 0x001C8F6C File Offset: 0x001C716C
	private static Class132.Class133 Unchoke(Class139.Class140 class140_0, int int_1, bool bool_0)
	{
		Class126.smethod_34(class140_0.class81_0, class140_0.gclass1051_0, class140_0.gclass934_0);
		Class80.Class81 class81_ = class140_0.class81_0;
		Class132.Class133 @class = new Class132.Class133
		{
			class140_0 = class140_0,
			double_0 = class81_.nullable_1.GetValueOrDefault(),
			string_0 = class81_.string_6,
			double_1 = class81_.double_0,
			int_0 = class81_.int_8
		};
		GClass1127 gclass = (class140_0.gclass1051_0 == null || class140_0.gclass934_0 == null) ? null : Class82.smethod_3(class140_0.gclass934_0, class140_0.gclass1051_0, null);
		if (gclass == null || class81_.int_7 > int_1)
		{
			return @class;
		}
		if (bool_0)
		{
			Class82.Struct3 struct3_ = (class81_.genum149_0 != GEnum149.Taiko || class81_.int_7 != 0) ? Class82.smethod_6(gclass, class81_.genum148_0) : Class126.smethod_31(class81_);
			@class.bool_0 = true;
			@class.double_0 = Class82.smethod_11(gclass, struct3_);
			struct3_.genum148_0 = class81_.genum148_0;
			@class.string_0 = Class126.Grade(class81_.genum149_0, struct3_);
			@class.double_1 = Class126.Accuracy(class81_.genum149_0, struct3_);
			@class.int_0 = Class132.smethod_2(gclass, class81_);
			return @class;
		}
		if (Class126.smethod_28(class81_))
		{
			return @class;
		}
		Class82.Struct3 struct3_2;
		double? num = Class126.Unchoke(gclass, Class126.smethod_31(class81_), out struct3_2);
		if (num == null)
		{
			return @class;
		}
		@class.bool_0 = true;
		@class.double_0 = num.Value;
		struct3_2.genum148_0 = class81_.genum148_0;
		@class.string_0 = Class126.Grade(class81_.genum149_0, struct3_2);
		@class.double_1 = Class126.Accuracy(class81_.genum149_0, struct3_2);
		@class.int_0 = Class132.smethod_2(gclass, class81_);
		return @class;
	}

	// Token: 0x060046A7 RID: 18087 RVA: 0x001C9110 File Offset: 0x001C7310
	private static int smethod_2(GClass1127 gclass1127_0, Class80.Class81 class81_0)
	{
		GClass1129 gclass = gclass1127_0 as GClass1129;
		if (gclass == null)
		{
			GClass1128 gclass2 = gclass1127_0 as GClass1128;
			if (gclass2 != null)
			{
				return gclass2.int_0;
			}
			GClass1131 gclass3 = gclass1127_0 as GClass1131;
			if (gclass3 == null)
			{
				return class81_0.int_9;
			}
			return gclass3.int_0;
		}
		else
		{
			if (gclass.int_1 <= 0)
			{
				return gclass.int_0;
			}
			return gclass.int_1;
		}
	}

	// Token: 0x060046A8 RID: 18088 RVA: 0x001C9168 File Offset: 0x001C7368
	private static void Show(GClass499 gclass499_0, GEnum149 genum149_0, List<Class139.Class140> list_0, int int_1, bool bool_0, string string_0)
	{
		List<Class132.Class133> entries = (from class140_0 in list_0
		select Class132.Unchoke(class140_0, int_1, bool_0)).ToList<Class132.Class133>();
		Class62.Class63 @class = Class62.smethod_3(genum149_0);
		double num = (@class != null) ? @class.double_0 : 0.0;
		double num2 = 0.0;
		for (int i = 0; i < entries.Count; i++)
		{
			num2 += entries[i].class140_0.class81_0.nullable_1.GetValueOrDefault() * Math.Pow(0.95, (double)i);
		}
		double num3 = num - num2;
		entries.Sort((Class132.Class133 class133_0, Class132.Class133 class133_1) => class133_1.double_0.CompareTo(class133_0.double_0));
		double unchokedPp = 0.0;
		for (int j = 0; j < entries.Count; j++)
		{
			unchokedPp += entries[j].double_0 * Math.Pow(0.95, (double)j);
		}
		unchokedPp = Math.Round(unchokedPp + num3, 2);
		if (string_0 == "only_chokes")
		{
			entries = (from class133_0 in entries
			where class133_0.bool_0
			select class133_0).ToList<Class132.Class133>();
		}
		else if (string_0 == "remove_chokes")
		{
			entries = (from class133_0 in entries
			where !class133_0.bool_0
			select class133_0).ToList<Class132.Class133>();
		}
		string content = string.Concat(new string[]
		{
			bool_0 ? "Perfect" : "No-choke",
			" top ",
			Class126.smethod_41(genum149_0),
			"scores for `",
			Class126.ProfileName,
			"`",
			(string_0 == "only_chokes") ? " (only chokes)" : ((string_0 == "remove_chokes") ? " (removed chokes)" : string.Empty),
			":"
		});
		double double_ = Math.Round(unchokedPp - num, 2);
		string title = string.Concat(new string[]
		{
			"Total pp: ",
			Class126.smethod_0(num),
			" → **",
			Class126.smethod_0(unchokedPp),
			"pp** (+",
			Class126.smethod_0(double_),
			")"
		});
		Class129.Start(gclass499_, entries.Count, 5, 0, delegate(Class129.Class130 class130_0, GClass499 gclass499_0)
		{
			Class126.Class128 class2 = new Class126.Class128(delegate()
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (Class132.Class133 class3 in entries.Skip(class130_0.int_0).Take(class130_0.int_2))
				{
					Class80.Class81 class81_ = class3.class140_0.class81_0;
					string text = string.IsNullOrEmpty(class81_.string_4) ? Class126.smethod_4(class81_.string_3) : (Class126.smethod_4(class81_.string_3) + " [" + Class126.smethod_4(class81_.string_4) + "]");
					string value = (class81_.int_0 > 0) ? string.Concat(new string[]
					{
						"[",
						text,
						"](",
						GClass522.smethod_2(class81_.int_0),
						")"
					}) : text;
					string value2 = class3.bool_0 ? (" • *Removed " + class81_.int_7.ToString() + Class126.Emote("miss", " miss") + "*") : ((class81_.int_7 > 0) ? " • *Skipped :track_next:*" : string.Empty);
					stringBuilder.Append("**#").Append(class3.class140_0.int_0).Append(' ').Append(value).Append(" +").Append(Class126.smethod_17(class81_)).Append("** [").Append((class81_.nullable_4 != null) ? Class126.smethod_1(class81_.nullable_4.Value) : "-").Append("★]\n");
					stringBuilder.Append(Class126.smethod_11(class3.string_0)).Append(' ').Append(Class126.smethod_1(class81_.nullable_1.GetValueOrDefault())).Append(" → **").Append(Class126.smethod_1(class3.double_0)).Append("pp**/").Append((class81_.nullable_3 != null) ? Class126.smethod_1(class81_.nullable_3.Value) : "-").Append("PP • ").Append(Class126.smethod_1(class81_.double_0)).Append(" → **").Append(Class126.smethod_1(class3.double_1)).Append("%**\n");
					stringBuilder.Append("[ ").Append(class81_.int_8).Append(" → **").Append(class3.int_0).Append("x**/").Append((class81_.int_9 > 0) ? (class81_.int_9.ToString() + "x") : "-").Append(" ]").Append(value2).Append(" • <t:").Append(Class126.smethod_6(class81_.dateTime_0)).Append(":R>\n");
				}
				string text2 = "Page " + class130_0.Page.ToString() + "/" + class130_0.LastPage.ToString();
				int? num4 = Class70.Get(unchokedPp, null, genum149_0);
				if (num4 != null)
				{
					int valueOrDefault = num4.GetValueOrDefault();
					text2 = string.Concat(new string[]
					{
						text2,
						" • The current rank for ",
						Class126.smethod_2(unchokedPp),
						"pp is approx. #",
						Class126.smethod_3((long)valueOrDefault)
					});
				}
				byte[] array = Class126.smethod_46();
				GClass499 gclass = new GClass499();
				gclass["color"] = 2067276;
				gclass["author"] = Class126.Author(genum149_0);
				gclass["title"] = title;
				gclass["description"] = stringBuilder.ToString();
				string key = "footer";
				GClass499 gclass2 = new GClass499();
				gclass2["text"] = text2;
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
				gclass6["content"] = content;
				gclass6["embeds"] = new GClass497(gclass3);
				gclass6["components"] = Class129.Buttons(class130_0);
				GClass499 gclass499_2 = gclass6;
				Class129.Edit(class130_0, gclass499_0, gclass499_2, (array != null) ? "avatar.jpg" : null, array);
			});
			Class126.smethod_45(class2, genum149_0);
			Action action = class2.method_0();
			if (Class70.Get(unchokedPp, action, genum149_0) != null || Class70.smethod_2(unchokedPp, genum149_0))
			{
				action();
			}
			class2.Start(8000);
		}, null, true);
	}

	// Token: 0x040033A1 RID: 13217
	private const int int_0 = 30000;

	// Token: 0x020009DE RID: 2526
	private sealed class Class133
	{
		// Token: 0x040033A2 RID: 13218
		public Class139.Class140 class140_0;

		// Token: 0x040033A3 RID: 13219
		public bool bool_0;

		// Token: 0x040033A4 RID: 13220
		public double double_0;

		// Token: 0x040033A5 RID: 13221
		public string string_0;

		// Token: 0x040033A6 RID: 13222
		public double double_1;

		// Token: 0x040033A7 RID: 13223
		public int int_0;
	}
}
