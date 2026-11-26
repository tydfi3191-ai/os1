using System;

// Token: 0x020007D8 RID: 2008
public static class GClass1038
{
	// Token: 0x06003A5A RID: 14938 RVA: 0x001839B4 File Offset: 0x00181BB4
	public static double smethod_0(GClass1131 gclass1131_0, GClass1038.GStruct124 gstruct124_0)
	{
		if (gclass1131_0 == null)
		{
			return 0.0;
		}
		int num = Math.Max(0, gstruct124_0.int_4);
		double double_ = (double)Math.Max(0, Math.Min(gclass1131_0.int_0, gstruct124_0.int_5));
		double num2 = GClass1147.smethod_10(5.0 * Math.Max(1.0, gclass1131_0.double_0 / 0.0049) - 4.0, 2.0) / 100000.0;
		int num3 = num + gstruct124_0.int_1 + gstruct124_0.int_0;
		double num4 = 0.95 + 0.3 * Math.Min(1.0, (double)num3 / 2500.0) + ((num3 > 2500) ? (Math.Log10((double)num3 / 2500.0) * 0.475) : 0.0);
		num2 *= num4;
		num2 *= GClass1147.smethod_11(0.97, num);
		if (gclass1131_0.int_0 > 0)
		{
			num2 *= Math.Min(GClass1147.smethod_10(double_, 0.35) / GClass1147.smethod_10((double)gclass1131_0.int_0, 0.35), 1.0);
		}
		double num5 = GClass1038.smethod_1(gclass1131_0.double_1, 1800.0, 1200.0, 450.0) / gclass1131_0.double_2;
		double num6 = (num5 > 1200.0) ? (-(num5 - 1800.0) / 120.0) : (-(num5 - 1200.0) / 150.0 + 5.0);
		double num7 = 1.0;
		if (num6 > 9.0)
		{
			num7 += 0.1 * (num6 - 9.0);
		}
		if (num6 > 10.0)
		{
			num7 += 0.1 * (num6 - 10.0);
		}
		else if (num6 < 8.0)
		{
			num7 += 0.025 * (8.0 - num6);
		}
		num2 *= num7;
		if ((gstruct124_0.genum148_0 & GEnum148.Hidden) != GEnum148.None)
		{
			if (num6 <= 10.0)
			{
				num2 *= 1.05 + 0.075 * (10.0 - num6);
			}
			else if (num6 > 10.0)
			{
				num2 *= 1.01 + 0.04 * (11.0 - Math.Min(11.0, num6));
			}
		}
		if ((gstruct124_0.genum148_0 & GEnum148.Flashlight) != GEnum148.None)
		{
			num2 *= 1.35 * num4;
		}
		int num8 = gstruct124_0.int_2 + gstruct124_0.int_1 + gstruct124_0.int_0 + num + gstruct124_0.int_3;
		double double_2 = (num8 == 0) ? 0.0 : Math.Max(0.0, Math.Min(1.0, (double)(gstruct124_0.int_2 + gstruct124_0.int_1 + gstruct124_0.int_0) / (double)num8));
		num2 *= GClass1147.smethod_10(double_2, 5.5);
		if ((gstruct124_0.genum148_0 & GEnum148.NoFail) != GEnum148.None)
		{
			num2 *= Math.Max(0.9, 1.0 - 0.02 * (double)num);
		}
		return num2;
	}

	// Token: 0x06003A5B RID: 14939 RVA: 0x00183D48 File Offset: 0x00181F48
	private static double smethod_1(double double_0, double double_1, double double_2, double double_3)
	{
		if (double_0 > 5.0)
		{
			return double_2 + (double_3 - double_2) * ((double_0 - 5.0) / 5.0);
		}
		if (double_0 < 5.0)
		{
			return double_2 + (double_2 - double_1) * ((double_0 - 5.0) / 5.0);
		}
		return double_2;
	}

	// Token: 0x020007D9 RID: 2009
	public struct GStruct124
	{
		// Token: 0x04002B04 RID: 11012
		public GEnum148 genum148_0;

		// Token: 0x04002B05 RID: 11013
		public int int_0;

		// Token: 0x04002B06 RID: 11014
		public int int_1;

		// Token: 0x04002B07 RID: 11015
		public int int_2;

		// Token: 0x04002B08 RID: 11016
		public int int_3;

		// Token: 0x04002B09 RID: 11017
		public int int_4;

		// Token: 0x04002B0A RID: 11018
		public int int_5;
	}
}
