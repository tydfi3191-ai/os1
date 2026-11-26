using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x020009E3 RID: 2531
internal static class Class134
{
	// Token: 0x060046B6 RID: 18102 RVA: 0x001C99FC File Offset: 0x001C7BFC
	internal static GClass499 smethod_0()
	{
		GClass499 gclass = Class125.smethod_1("pp", "How many pp is a user missing to reach the given amount?");
		GClass499 gclass2 = Class125.smethod_2(3, "pp", "Specify a target total pp amount");
		gclass2["required"] = true;
		GClass499 gclass3 = Class125.smethod_2(10, "each", "Fill a top200 with scores of this many pp until the target total pp are reached");
		gclass3["min_value"] = 0;
		GClass499 gclass4 = Class125.smethod_2(4, "amount", "Specify an amount of scores to set to reach the target pp");
		gclass4["min_value"] = 1;
		gclass4["max_value"] = 100;
		gclass["options"] = new GClass497(new object[]
		{
			gclass2,
			Class125.smethod_3(true),
			gclass3,
			gclass4
		});
		return gclass;
	}

	// Token: 0x060046B7 RID: 18103 RVA: 0x001C9AC0 File Offset: 0x001C7CC0
	internal static GClass499 smethod_1()
	{
		GClass499 gclass = Class125.smethod_1("whatif", "Display the impact of a new X pp score for a user");
		GClass499 gclass2 = Class125.smethod_2(10, "pp", "Specify a pp amount");
		gclass2["required"] = true;
		gclass2["min_value"] = 0;
		GClass499 gclass3 = Class125.smethod_2(4, "count", "Specify how many times a score should be added, defaults to 1");
		gclass3["min_value"] = 1;
		gclass3["max_value"] = 1000;
		gclass["options"] = new GClass497(new object[]
		{
			gclass2,
			Class125.smethod_3(true),
			gclass3
		});
		return gclass;
	}

	// Token: 0x060046B8 RID: 18104 RVA: 0x001C9B70 File Offset: 0x001C7D70
	private static List<double> smethod_2(GEnum149 genum149_0)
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
		return (from class64_0 in (from class64_0 in source
		where !class64_0.bool_0
		select class64_0).Take(200)
		select class64_0.double_0).ToList<double>();
	}

	// Token: 0x060046B9 RID: 18105 RVA: 0x001C9BF0 File Offset: 0x001C7DF0
	private static double smethod_3(IEnumerable<double> ienumerable_0)
	{
		double num = 0.0;
		int num2 = 0;
		foreach (double num3 in ienumerable_0)
		{
			num += num3 * Math.Pow(0.95, (double)num2++);
		}
		return num;
	}

	// Token: 0x060046BA RID: 18106 RVA: 0x001C9C58 File Offset: 0x001C7E58
	[return: TupleElementNames(new string[]
	{
		"Required",
		"Index"
	})]
	private static ValueTuple<double, int> smethod_4(double double_1, double double_2, IList<double> ilist_0)
	{
		double num = double_1;
		double num2 = 0.0;
		for (int i = ilist_0.Count - 1; i >= 0; i--)
		{
			double num3 = Math.Pow(0.95, (double)i) * ilist_0[i];
			double num4 = num3 * 0.95;
			if (num + num2 + num4 >= double_2)
			{
				return new ValueTuple<double, int>((double_2 - num - num2) / Math.Pow(0.95, (double)(i + 1)), i + 1);
			}
			num2 += num4;
			num -= num3;
		}
		return new ValueTuple<double, int>(double_2 - num - num2, 0);
	}

	// Token: 0x060046BB RID: 18107 RVA: 0x001C9CE8 File Offset: 0x001C7EE8
	private static string smethod_5(int int_0)
	{
		int num = int_0 % 100;
		if (num - 11 <= 2)
		{
			return "th";
		}
		switch (int_0 % 10)
		{
		case 1:
			return "st";
		case 2:
			return "nd";
		case 3:
			return "rd";
		default:
			return "th";
		}
	}

	// Token: 0x060046BC RID: 18108 RVA: 0x00032351 File Offset: 0x00030551
	private static string C(double double_1)
	{
		return Class126.smethod_2(double_1);
	}

	// Token: 0x060046BD RID: 18109 RVA: 0x001C9D38 File Offset: 0x001C7F38
	internal static void smethod_6(GClass499 gclass499_0)
	{
		Dictionary<string, GClass495> dictionary = Class125.Options(gclass499_0);
		string text = (Class125.Text(dictionary, "pp") ?? string.Empty).Trim();
		bool flag = text.StartsWith("+", StringComparison.Ordinal);
		double num;
		if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out num))
		{
			Class126.smethod_57(gclass499_0, "Failed to parse pp. Be sure to specify a decimal number.");
			return;
		}
		if (num < 0.0)
		{
			Class126.smethod_57(gclass499_0, "The pp number must be non-negative");
			return;
		}
		if (num > 9007199254740992.0)
		{
			Class126.smethod_57(gclass499_0, "Number too large");
			return;
		}
		double? num2 = Class125.smethod_6(dictionary, "each");
		GClass495 gclass495_;
		int? num3 = dictionary.TryGetValue("amount", out gclass495_) ? ((int?)gclass495_) : null;
		GEnum149 genum = Class125.Mode(dictionary);
		string text2 = Class126.smethod_4(Class126.ProfileName);
		Class62.Class63 @class = Class62.smethod_3(genum);
		double num4 = (@class != null) ? @class.double_0 : 0.0;
		double goal = flag ? (num4 + num) : num;
		List<double> list = Class134.smethod_2(genum);
		string string_;
		if (list.Count == 0)
		{
			string_ = "No top scores found";
		}
		else if (num4 > goal)
		{
			string_ = string.Concat(new string[]
			{
				text2,
				" has ",
				Class134.C(num4),
				"pp which is already more than ",
				Class134.C(goal),
				"pp."
			});
		}
		else if (num2 == null && (num3 == null || num3.Value == 1))
		{
			ValueTuple<double, int> valueTuple = Class134.smethod_4(num4, goal, list);
			double item = valueTuple.Item1;
			int item2 = valueTuple.Item2;
			string_ = string.Concat(new string[]
			{
				"To reach ",
				Class134.C(goal),
				"pp with one additional score, ",
				text2,
				" needs to perform a **",
				Class134.C(item),
				"pp** score which would be their ",
				(item2 >= 200) ? "~" : string.Empty,
				(item2 + 1).ToString(),
				Class134.smethod_5(item2 + 1),
				" top play"
			});
		}
		else if (num2 != null && num2.Value < list[list.Count - 1])
		{
			string_ = string.Concat(new string[]
			{
				"New top200 scores require at least **",
				Class134.C(list[list.Count - 1]),
				"pp** for ",
				text2,
				" so ",
				Class134.C(goal),
				" total pp can't be reached with ",
				Class134.C(num2.Value),
				"pp scores."
			});
		}
		else if (num2 != null)
		{
			string_ = Class134.smethod_7(text2, num4, goal, num2.Value, list);
		}
		else
		{
			int value = num3.Value;
			double num5 = Enumerable.Range(0, value).Sum((int int_0) => Math.Pow(0.95, (double)int_0));
			double double_ = num4 + (goal - num4) / num5;
			double required = Class134.smethod_4(num4, double_, list).Item1;
			int num6 = list.Count((double double_0) => double_0 >= required);
			if (list.Count >= 100 && required < list[list.Count - 1])
			{
				required = Math.Max(0.0, list[list.Count - 1] - 0.01);
			}
			string text3 = (num6 >= 200) ? "outside of the top 200" : ("at personal bests #" + (num6 + 1).ToString() + " to #" + (num6 + value).ToString());
			string_ = string.Concat(new string[]
			{
				"To reach ",
				Class134.C(goal),
				"pp with ",
				value.ToString(),
				" additional score",
				(value == 1) ? string.Empty : "s",
				" of the same pp, each of them would need to be **",
				Class134.C(required),
				"pp**, placing them ",
				text3,
				" for ",
				text2,
				"."
			});
		}
		string string_2 = string.Concat(new string[]
		{
			"What scores is ",
			text2,
			" missing to reach ",
			Class134.C(goal),
			"pp?"
		});
		Class134.smethod_9(gclass499_0, genum, string_2, string_, new double?(goal), (int int_0) => "The current rank for " + Class134.C(goal) + "pp is approx. #" + Class126.smethod_3((long)int_0), false);
	}

	// Token: 0x060046BE RID: 18110 RVA: 0x001CA230 File Offset: 0x001C8430
	private static string smethod_7(string string_0, double double_1, double double_2, double double_3, List<double> list_0)
	{
		ValueTuple<double, int> valueTuple = Class134.smethod_4(double_4, double_2, list_0);
		double item = valueTuple.Item1;
		int item2 = valueTuple.Item2;
		if (item < double_3)
		{
			return string.Concat(new string[]
			{
				"To reach ",
				Class134.C(double_2),
				"pp with one additional score, ",
				string_0,
				" needs to perform a **",
				Class134.C(item),
				"pp** score which would be their ",
				(item2 + 1).ToString(),
				Class134.smethod_5(item2 + 1),
				" top play"
			});
		}
		int num = list_0.Count((double double_0) => double_0 >= double_3);
		double num2 = 0.0;
		for (int i = 0; i < num; i++)
		{
			num2 += list_0[i] * Math.Pow(0.95, (double)i);
		}
		double num3 = 0.0;
		for (int j = num; j < list_0.Count; j++)
		{
			num3 += list_0[j] * Math.Pow(0.95, (double)j);
		}
		double num4 = Math.Max(double_4 - (num2 + num3), 0.0);
		num2 += num4;
		int? num5 = null;
		int count = list_0.Count;
		int k = num;
		while (k < count)
		{
			double num6 = 0.0;
			for (int l = num; l < count; l++)
			{
				num6 += list_0[l] * Math.Pow(0.95, (double)(k + 1 + (l - num)));
			}
			double num7 = Math.Pow(0.95, (double)k);
			if (num2 + num7 * double_3 + num6 < double_2)
			{
				num2 += num7 * double_3;
				k++;
			}
			else
			{
				num5 = new int?(k - num);
				IL_1E8:
				if (num5 == null)
				{
					double num8 = 0.0;
					for (int m = num; m < count; m++)
					{
						num8 += list_0[m] * Math.Pow(0.95, (double)(count + (m - num)));
					}
					num2 += num8;
					if (num2 >= double_2)
					{
						num5 = new int?(count - num);
					}
				}
				if (num5 != null)
				{
					List<double> list = new List<double>(list_0);
					list.AddRange(Enumerable.Repeat<double>(double_3, num5.Value));
					list.Sort((double double_0, double double_1) => double_1.CompareTo(double_0));
					double item3 = Class134.smethod_4(Class134.smethod_3(list) + num4, double_2, list).Item1;
					return string.Concat(new string[]
					{
						"To reach ",
						Class134.C(double_2),
						"pp, ",
						string_0,
						" needs to perform **",
						num5.Value.ToString(),
						"** more ",
						Class134.C(double_3),
						"pp score",
						(num5.Value != 1) ? "s" : string.Empty,
						" and one **",
						Class134.C(item3),
						"pp** score."
					});
				}
				int num9 = count - num;
				return string.Concat(new string[]
				{
					"Filling up ",
					string_0,
					"'",
					(num != 1) ? "s" : string.Empty,
					" top scores with ",
					num9.ToString(),
					" new ",
					Class134.C(double_3),
					"pp score",
					(num9 != 1) ? "s" : string.Empty,
					" would only lead to ",
					(num >= 200) ? "roughly " : string.Empty,
					"**",
					Class134.C(num2),
					"pp** which is still less than ",
					Class134.C(double_2),
					"pp."
				});
			}
		}
		goto IL_1E8;
	}

	// Token: 0x060046BF RID: 18111 RVA: 0x001CA65C File Offset: 0x001C885C
	internal static void smethod_8(GClass499 gclass499_0)
	{
		Class134.<>c__DisplayClass10_0 CS$<>8__locals1 = new Class134.<>c__DisplayClass10_0();
		CS$<>8__locals1.interaction = gclass499_0;
		Dictionary<string, GClass495> dictionary = Class125.Options(CS$<>8__locals1.interaction);
		CS$<>8__locals1.pp = Class125.smethod_6(dictionary, "pp").GetValueOrDefault();
		GClass495 gclass495_;
		int num = dictionary.TryGetValue("count", out gclass495_) ? ((int?)gclass495_).GetValueOrDefault(1) : 1;
		if (CS$<>8__locals1.pp < 0.0)
		{
			Class126.smethod_57(CS$<>8__locals1.interaction, "The pp number must be non-negative");
			return;
		}
		if (CS$<>8__locals1.pp > 9007199254740992.0)
		{
			Class126.smethod_57(CS$<>8__locals1.interaction, "Number too large");
			return;
		}
		CS$<>8__locals1.mode = Class125.Mode(dictionary);
		string text = Class126.smethod_4(Class126.ProfileName);
		Class134.<>c__DisplayClass10_0 CS$<>8__locals2 = CS$<>8__locals1;
		Class62.Class63 @class = Class62.smethod_3(CS$<>8__locals1.mode);
		CS$<>8__locals2.statsPp = ((@class != null) ? @class.double_0 : 0.0);
		CS$<>8__locals1.pps = Class134.smethod_2(CS$<>8__locals1.mode);
		CS$<>8__locals1.title = ((num <= 1) ? string.Concat(new string[]
		{
			"What if ",
			text,
			" got a new ",
			Class126.smethod_0(CS$<>8__locals1.pp),
			"pp score?"
		}) : string.Concat(new string[]
		{
			"What if ",
			text,
			" got ",
			num.ToString(),
			" new ",
			Class126.smethod_0(CS$<>8__locals1.pp),
			"pp scores?"
		}));
		if (CS$<>8__locals1.pps.Count == 200 && CS$<>8__locals1.pp < CS$<>8__locals1.pps[CS$<>8__locals1.pps.Count - 1])
		{
			Class134.smethod_9(CS$<>8__locals1.interaction, CS$<>8__locals1.mode, CS$<>8__locals1.title, string.Concat(new string[]
			{
				"A ",
				Class126.smethod_0(CS$<>8__locals1.pp),
				"pp play wouldn't even be in ",
				text,
				"'s top 200 plays.\nThere would not be any significant pp change."
			}), null, null, false);
			return;
		}
		if (CS$<>8__locals1.pps.Count == 0)
		{
			CS$<>8__locals1.newPp = Class134.smethod_3(Enumerable.Repeat<double>(CS$<>8__locals1.pp, num));
			CS$<>8__locals1.lead = ((num == 1) ? string.Concat(new string[]
			{
				"A ",
				Class134.C(CS$<>8__locals1.pp),
				"pp play would be ",
				text,
				"'s #1 best play.\nTheir pp would change by **+",
				Class134.C(CS$<>8__locals1.pp),
				"** to **",
				Class134.C(CS$<>8__locals1.pp),
				"pp**"
			}) : string.Concat(new string[]
			{
				"A ",
				Class134.C(CS$<>8__locals1.pp),
				"pp play would be ",
				text,
				"'s #1 best play.\nAdding ",
				num.ToString(),
				" of them would change their pp by **+",
				Class134.C(CS$<>8__locals1.pp),
				"** to **",
				Class134.C(CS$<>8__locals1.pp),
				"pp**"
			}));
		}
		else
		{
			double num2 = Math.Max(CS$<>8__locals1.statsPp - Class134.smethod_3(CS$<>8__locals1.pps), 0.0);
			int num3 = CS$<>8__locals1.pps.FindIndex((double double_0) => double_0 < CS$<>8__locals1.pp);
			num3 = ((num3 < 0) ? (CS$<>8__locals1.pps.Count - 1) : num3);
			List<double> list = new List<double>(CS$<>8__locals1.pps);
			list.AddRange(Enumerable.Repeat<double>(CS$<>8__locals1.pp, num));
			list.Sort((double double_0, double double_1) => double_1.CompareTo(double_0));
			CS$<>8__locals1.newPp = Class134.smethod_3(list) + num2;
			string text2 = "+" + Class126.smethod_1(Math.Max(0.0, CS$<>8__locals1.newPp - CS$<>8__locals1.statsPp));
			CS$<>8__locals1.lead = ((num == 1) ? string.Concat(new string[]
			{
				"A ",
				Class126.smethod_0(CS$<>8__locals1.pp),
				"pp play would be ",
				text,
				"'s #",
				(num3 + 1).ToString(),
				" best play.\nTheir pp would change by **",
				text2,
				"** to **",
				Class134.C(CS$<>8__locals1.newPp),
				"pp**"
			}) : string.Concat(new string[]
			{
				"A ",
				Class126.smethod_0(CS$<>8__locals1.pp),
				"pp play would be ",
				text,
				"'s #",
				(num3 + 1).ToString(),
				" best play.\nAdding ",
				num.ToString(),
				" of them would change their pp by **",
				text2,
				"** to **",
				Class134.C(CS$<>8__locals1.newPp),
				"pp**"
			}));
		}
		double num4 = (CS$<>8__locals1.pps.Count > 0) ? CS$<>8__locals1.pps[0] : 0.0;
		CS$<>8__locals1.banned = (CS$<>8__locals1.pps.Count > 0 && CS$<>8__locals1.pp > num4 * 2.0 && CS$<>8__locals1.pp > 30.0);
		CS$<>8__locals1.current = Class62.smethod_75(CS$<>8__locals1.statsPp, null, new GEnum149?(CS$<>8__locals1.mode));
		Action action_ = delegate()
		{
			int? num5 = Class70.Get(CS$<>8__locals1.newPp, null, CS$<>8__locals1.mode);
			string text3 = CS$<>8__locals1.lead;
			if (num5 != null)
			{
				int num6 = CS$<>8__locals1.current ?? Class62.smethod_75(CS$<>8__locals1.statsPp, null, new GEnum149?(CS$<>8__locals1.mode)).GetValueOrDefault();
				text3 = string.Concat(new string[]
				{
					text3,
					(CS$<>8__locals1.pps.Count == 0) ? "\nand" : " and",
					" they would reach approx. rank #",
					Class126.smethod_3((long)((num6 > 0) ? Math.Min(num5.Value, num6) : num5.Value)),
					(num6 > 0) ? (" (+" + Class126.smethod_3((long)Math.Max(0, num6 - num5.Value)) + ")") : string.Empty,
					"."
				});
			}
			else
			{
				text3 += ".";
			}
			if (CS$<>8__locals1.banned)
			{
				text3 += "\nThey'd probably also get banned :^)";
			}
			Class134.smethod_9(CS$<>8__locals1.interaction, CS$<>8__locals1.mode, CS$<>8__locals1.title, text3, null, null, true);
		};
		Class129.smethod_2(CS$<>8__locals1.interaction);
		Class126.Class128 class2 = new Class126.Class128(action_);
		Action action = class2.method_0();
		if (Class70.Get(CS$<>8__locals1.newPp, action, CS$<>8__locals1.mode) != null || Class70.smethod_2(CS$<>8__locals1.newPp, CS$<>8__locals1.mode))
		{
			action();
		}
		Class126.smethod_45(class2, CS$<>8__locals1.mode);
		class2.Start(8000);
	}

	// Token: 0x060046C0 RID: 18112 RVA: 0x001CAC4C File Offset: 0x001C8E4C
	private static void smethod_9(GClass499 gclass499_0, GEnum149 genum149_0, string string_0, string string_1, double? nullable_0, Func<int, string> func_0, bool bool_0 = false)
	{
		if (!bool_0)
		{
			Class129.smethod_2(gclass499_0);
		}
		Class126.Class128 @class = new Class126.Class128(delegate()
		{
			byte[] array = Class126.smethod_46();
			GClass499 gclass = new GClass499();
			gclass["color"] = 2067276;
			gclass["author"] = Class126.Author(genum149_0);
			gclass["title"] = Class126.smethod_5(string_0, 256);
			gclass["description"] = string_1;
			GClass499 gclass2 = gclass;
			if (nullable_0 != null && func_0 != null)
			{
				int? num = Class70.Get(nullable_0.Value, null, genum149_0);
				if (num != null)
				{
					int valueOrDefault = num.GetValueOrDefault();
					GClass499 gclass3 = gclass2;
					string key = "footer";
					GClass499 gclass4 = new GClass499();
					gclass4["text"] = func_0(valueOrDefault);
					gclass3[key] = gclass4;
				}
			}
			if (array != null)
			{
				GClass499 gclass5 = gclass2;
				string key2 = "thumbnail";
				GClass499 gclass6 = new GClass499();
				gclass6["url"] = "attachment://avatar.jpg";
				gclass5[key2] = gclass6;
			}
			GClass499 interaction = gclass499_0;
			GClass499 gclass7 = new GClass499();
			gclass7["embeds"] = new GClass497(gclass2);
			Class124.smethod_12(interaction, gclass7, (array != null) ? "avatar.jpg" : null, array);
		});
		Class126.smethod_45(@class, genum149_0);
		if (nullable_0 != null)
		{
			Action action = @class.method_0();
			if (Class70.Get(nullable_0.Value, action, genum149_0) != null || Class70.smethod_2(nullable_0.Value, genum149_0))
			{
				action();
			}
		}
		@class.Start(8000);
	}

	// Token: 0x040033BC RID: 13244
	private const double double_0 = 0.95;
}
