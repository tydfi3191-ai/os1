using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

// Token: 0x02000A92 RID: 2706
internal static class Class152
{
	// Token: 0x06004B11 RID: 19217 RVA: 0x001E5E70 File Offset: 0x001E4070
	internal static List<Class152.Class153> Get()
	{
		GClass1494<string> gclass1494_ = GClass1486.gclass1494_3;
		string text;
		if (gclass1494_ != null)
		{
			if ((text = gclass1494_.GetValue()) != null)
			{
				goto IL_1A;
			}
		}
		text = string.Empty;
		IL_1A:
		string text2 = text;
		if (text2 != Class152.string_0)
		{
			Class152.list_0 = Class152.smethod_4(text2);
			Class152.string_0 = text2;
		}
		return (from class153_0 in Class152.list_0
		select new Class152.Class153
		{
			double_0 = class153_0.double_0,
			double_1 = class153_0.double_1,
			double_2 = class153_0.double_2
		}).ToList<Class152.Class153>();
	}

	// Token: 0x06004B12 RID: 19218 RVA: 0x001E5EE0 File Offset: 0x001E40E0
	internal static void Set(List<Class152.Class153> list_1)
	{
		string value = string.Join(";", from class153_0 in (from class153_0 in list_1
		where !double.IsNaN(class153_0.double_0) && !double.IsNaN(class153_0.double_1)
		select class153_0).Take(6)
		select string.Concat(new string[]
		{
			Class152.smethod_3(class153_0.double_0),
			"-",
			Class152.smethod_3(class153_0.double_1),
			"=",
			Class152.smethod_3(class153_0.double_2)
		}));
		GClass1494<string> gclass1494_ = GClass1486.gclass1494_3;
		if (gclass1494_ == null)
		{
			return;
		}
		gclass1494_.SetValue(value);
	}

	// Token: 0x06004B13 RID: 19219 RVA: 0x001E5F58 File Offset: 0x001E4158
	internal static double smethod_0()
	{
		double? num = Class150.Get(GClass1507.smethod_4());
		if (num != null)
		{
			return num.Value;
		}
		Class152.Class153 @class = Class152.smethod_1();
		if (@class != null)
		{
			return Math.Max(0.1, Math.Min(3.0, @class.double_2));
		}
		GClass934 gclass = GClass567.gclass934_0;
		GEnum149? genum = (gclass != null) ? new GEnum149?(gclass.genum149_0) : null;
		if (Class152.Get().Count != 0 && genum.GetValueOrDefault() != GEnum149.Taiko && genum.GetValueOrDefault() != GEnum149.OsuMania)
		{
			return 1.0;
		}
		return GClass1486.gclass1492_0.GetValue();
	}

	// Token: 0x06004B14 RID: 19220 RVA: 0x001E6000 File Offset: 0x001E4200
	internal static Class152.Class153 smethod_1()
	{
		GClass934 gclass = GClass567.gclass934_0;
		GEnum149? genum = (gclass != null) ? new GEnum149?(gclass.genum149_0) : null;
		if (genum.GetValueOrDefault() != GEnum149.Taiko)
		{
			if (genum.GetValueOrDefault() != GEnum149.OsuMania)
			{
				double? approachRate = Class152.smethod_2();
				if (approachRate == null)
				{
					return null;
				}
				return Class152.Get().FirstOrDefault((Class152.Class153 class153_0) => class153_0.method_0(approachRate.Value));
			}
		}
		return null;
	}

	// Token: 0x06004B15 RID: 19221 RVA: 0x001E607C File Offset: 0x001E427C
	internal static double? smethod_2()
	{
		GClass934 gclass = GClass567.gclass934_0;
		if (gclass == null)
		{
			return null;
		}
		if (gclass == Class152.gclass934_0)
		{
			return Class152.nullable_0;
		}
		GClass567 gclass567_ = GClass567.gclass567_0;
		GClass1095 gclass2 = (gclass567_ != null) ? gclass567_.gclass1095_0 : null;
		GClass1051 gclass3 = GClass1507.smethod_4();
		if (gclass2 == null || gclass3 == null)
		{
			return null;
		}
		Class152.gclass934_0 = gclass;
		Class152.nullable_0 = null;
		if (gclass.genum149_0 != GEnum149.Osu && gclass.genum149_0 != GEnum149.CatchTheBeat)
		{
			return null;
		}
		float num = gclass2.method_13(GEnum170.ApproachRate, gclass3.float_0);
		if (GClass1117.smethod_0(num))
		{
			return null;
		}
		GEnum148 genum148_ = gclass.gclass615_0;
		double num2 = GClass1095.smethod_7((double)num, 1.4, genum148_);
		double num3 = GClass1124.smethod_16(genum148_, gclass.gclass1123_0);
		if (num3 != 1.0)
		{
			double num4 = ((num2 > 5.0) ? (1200.0 - 750.0 * (num2 - 5.0) / 5.0) : (1200.0 + 600.0 * (5.0 - num2) / 5.0)) / num3;
			num2 = ((num4 > 1200.0) ? (5.0 - (num4 - 1200.0) / 120.0) : (5.0 + (1200.0 - num4) / 150.0));
		}
		Class152.nullable_0 = new double?(Math.Round(num2, 2));
		return Class152.nullable_0;
	}

	// Token: 0x06004B16 RID: 19222 RVA: 0x001E6238 File Offset: 0x001E4438
	internal static string smethod_3(double double_2)
	{
		return Math.Round(double_2, 2).ToString("0.0#", CultureInfo.InvariantCulture);
	}

	// Token: 0x06004B17 RID: 19223 RVA: 0x001E6260 File Offset: 0x001E4460
	private static List<Class152.Class153> smethod_4(string string_1)
	{
		List<Class152.Class153> list = new List<Class152.Class153>();
		foreach (string text in (string_1 ?? string.Empty).Split(new char[]
		{
			';'
		}, StringSplitOptions.RemoveEmptyEntries))
		{
			int num = text.IndexOf('=');
			int num2 = (num > 1) ? text.IndexOf('-', 1) : -1;
			double d;
			double d2;
			double num3;
			if (num2 > 0 && num2 < num && double.TryParse(text.Substring(0, num2), NumberStyles.Float, CultureInfo.InvariantCulture, out d) && double.TryParse(text.Substring(num2 + 1, num - num2 - 1), NumberStyles.Float, CultureInfo.InvariantCulture, out d2) && double.TryParse(text.Substring(num + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out num3) && !double.IsNaN(d) && !double.IsNaN(d2) && !double.IsNaN(num3) && !double.IsInfinity(d) && !double.IsInfinity(d2) && !double.IsInfinity(num3))
			{
				list.Add(new Class152.Class153
				{
					double_0 = d,
					double_1 = d2,
					double_2 = Math.Max(0.1, Math.Min(3.0, num3))
				});
				if (list.Count == 6)
				{
					break;
				}
			}
		}
		return list;
	}

	// Token: 0x04003800 RID: 14336
	internal const int int_0 = 6;

	// Token: 0x04003801 RID: 14337
	internal const double double_0 = 0.1;

	// Token: 0x04003802 RID: 14338
	internal const double double_1 = 3.0;

	// Token: 0x04003803 RID: 14339
	private static string string_0;

	// Token: 0x04003804 RID: 14340
	private static List<Class152.Class153> list_0 = new List<Class152.Class153>();

	// Token: 0x04003805 RID: 14341
	private static GClass934 gclass934_0;

	// Token: 0x04003806 RID: 14342
	private static double? nullable_0;

	// Token: 0x02000A93 RID: 2707
	internal sealed class Class153
	{
		// Token: 0x06004B19 RID: 19225 RVA: 0x001E63B8 File Offset: 0x001E45B8
		public bool method_0(double double_3)
		{
			return double_3 >= Math.Min(this.double_0, this.double_1) - 0.0001 && double_3 <= Math.Max(this.double_0, this.double_1) + 0.0001;
		}

		// Token: 0x04003807 RID: 14343
		public double double_0;

		// Token: 0x04003808 RID: 14344
		public double double_1;

		// Token: 0x04003809 RID: 14345
		public double double_2;
	}
}
