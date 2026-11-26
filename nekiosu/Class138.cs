using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

// Token: 0x020009F3 RID: 2547
internal static class Class138
{
	// Token: 0x06004722 RID: 18210 RVA: 0x001CD2EC File Offset: 0x001CB4EC
	internal static GClass499 smethod_0(GEnum149? nullable_0 = null)
	{
		GClass497 gclass = new GClass497();
		GClass499 gclass2;
		if (nullable_0 != null)
		{
			switch (nullable_0.GetValueOrDefault())
			{
			case GEnum149.Taiko:
				gclass2 = Class125.smethod_1("rt", "Display a user's most recent taiko play");
				goto IL_7F;
			case GEnum149.CatchTheBeat:
				gclass2 = Class125.smethod_1("rc", "Display a user's most recent ctb play");
				goto IL_7F;
			case GEnum149.OsuMania:
				gclass2 = Class125.smethod_1("rm", "Display a user's most recent mania play");
				goto IL_7F;
			}
		}
		gclass2 = Class125.smethod_1("rs", "Show a user's recent score");
		gclass.Add(Class125.smethod_3(true));
		IL_7F:
		gclass.Add(Class125.smethod_2(3, "index", "Choose the recent score's index or `random`"));
		gclass.Add(Class125.smethod_4());
		gclass.Add(Class125.smethod_2(5, "passes", "Specify whether only passes should be considered"));
		gclass2["options"] = gclass;
		return gclass2;
	}

	// Token: 0x06004723 RID: 18211 RVA: 0x001CD3BC File Offset: 0x001CB5BC
	internal static void smethod_1(GClass499 gclass499_0, GEnum149? nullable_0)
	{
		Class138.<>c__DisplayClass1_0 CS$<>8__locals1 = new Class138.<>c__DisplayClass1_0();
		Dictionary<string, GClass495> dictionary_ = Class125.Options(gclass499_0);
		CS$<>8__locals1.mode = (nullable_0 ?? Class125.Mode(dictionary_));
		Class138.<>c__DisplayClass1_0 CS$<>8__locals2 = CS$<>8__locals1;
		string text = Class125.Text(dictionary_, "grade");
		CS$<>8__locals2.grade = ((text != null) ? text.ToUpperInvariant() : null);
		CS$<>8__locals1.passes = Class125.smethod_5(dictionary_, "passes");
		string text2 = Class125.Text(dictionary_, "index");
		string text3 = (text2 != null) ? text2.Trim() : null;
		if (CS$<>8__locals1.grade == "F" && CS$<>8__locals1.passes.GetValueOrDefault())
		{
			Class126.smethod_57(gclass499_0, ":clown:");
			return;
		}
		string profileName = Class126.ProfileName;
		List<Class80.Class81> list = (from class81_0 in Class80.Get(profileName)
		where class81_0.genum149_0 == CS$<>8__locals1.mode
		select class81_0).ToList<Class80.Class81>();
		if (list.Count == 0)
		{
			Class126.smethod_57(gclass499_0, string.Concat(new string[]
			{
				"No recent ",
				Class126.smethod_41(CS$<>8__locals1.mode),
				"plays found for user `",
				profileName,
				"`"
			}));
			return;
		}
		if (CS$<>8__locals1.grade != null)
		{
			List<Class80.Class81> list2;
			if (!(CS$<>8__locals1.grade == "F"))
			{
				list2 = (from class81_0 in list
				where class81_0.bool_2 && Class126.smethod_12(class81_0.string_6) == CS$<>8__locals1.grade
				select class81_0).ToList<Class80.Class81>();
			}
			else
			{
				list2 = (from class81_0 in list
				where !class81_0.bool_2
				select class81_0).ToList<Class80.Class81>();
			}
			list = list2;
		}
		else if (CS$<>8__locals1.passes != null)
		{
			list = (from class81_0 in list
			where class81_0.bool_2 == CS$<>8__locals1.passes.Value
			select class81_0).ToList<Class80.Class81>();
		}
		int num = 0;
		if (!(text3 == "random") && !(text3 == "?"))
		{
			if (!string.IsNullOrEmpty(text3))
			{
				if (!int.TryParse(text3, NumberStyles.None, CultureInfo.InvariantCulture, out num))
				{
					Class126.smethod_57(gclass499_0, "Failed to parse index. Must be an integer between 1 and 100 or `random` / `?`.");
					return;
				}
				num = Math.Max(0, num - 1);
			}
		}
		else
		{
			num = ((list.Count > 0) ? new Random().Next(list.Count) : 0);
		}
		if (num >= list.Count)
		{
			int count = list.Count;
			Class126.smethod_57(gclass499_0, string.Concat(new string[]
			{
				"There ",
				(count != 1) ? "are" : "is",
				" only ",
				count.ToString(),
				" score",
				(count != 1) ? "s" : string.Empty,
				" in `",
				profileName,
				"`'",
				profileName.EndsWith("s", StringComparison.Ordinal) ? string.Empty : "s",
				" recent history."
			}));
			return;
		}
		List<Class139.Class140> list_ = list.Select(delegate(Class80.Class81 class81_0)
		{
			Class139.Class140 @class = new Class139.Class140();
			@class.class81_0 = class81_0;
			@class.gclass1051_0 = GClass1507.smethod_7(class81_0.string_1);
			@class.func_0 = delegate(Class139.Class140 class140_0)
			{
				if (!class140_0.class81_0.bool_2)
				{
					return null;
				}
				return Class139.smethod_5(class140_0.class81_0, class140_0.gclass1051_0);
			};
			return @class;
		}).ToList<Class139.Class140>();
		Class139.smethod_7(gclass499_0, list_, num, "Try #" + Class80.smethod_4(list, num).ToString(), num, false);
	}
}
