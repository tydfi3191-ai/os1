using System;

// Token: 0x020007B0 RID: 1968
public static class GClass1024
{
	// Token: 0x06003978 RID: 14712 RVA: 0x0017F680 File Offset: 0x0017D880
	public static double smethod_0(GClass1130 gclass1130_0, GClass1024.GStruct123 gstruct123_0)
	{
		if (gclass1130_0 == null)
		{
			return 0.0;
		}
		int num = Math.Max(0, gstruct123_0.int_5);
		double num2 = (double)(gstruct123_0.int_0 + gstruct123_0.int_3 + gstruct123_0.int_1 + gstruct123_0.int_2 + gstruct123_0.int_4 + num);
		double val = (num2 == 0.0) ? 0.0 : ((double)(gstruct123_0.int_0 * 320 + gstruct123_0.int_1 * 300 + gstruct123_0.int_2 * 200 + gstruct123_0.int_3 * 100 + gstruct123_0.int_4 * 50) / (num2 * 320.0));
		double num3 = Math.Max(0.0, Math.Min(1.0, val));
		double num4 = 1.0;
		if ((gstruct123_0.genum148_0 & GEnum148.NoFail) != GEnum148.None)
		{
			num4 *= 0.75;
		}
		if ((gstruct123_0.genum148_0 & GEnum148.Easy) != GEnum148.None)
		{
			num4 *= 0.5;
		}
		return 8.0 * Math.Pow(Math.Max(gclass1130_0.double_0 - 0.15, 0.05), 2.2) * Math.Max(0.0, 5.0 * num3 - 4.0) * (1.0 + 0.1 * Math.Min(1.0, num2 / 1500.0)) * num4;
	}

	// Token: 0x020007B1 RID: 1969
	public struct GStruct123
	{
		// Token: 0x04002A93 RID: 10899
		public GEnum148 genum148_0;

		// Token: 0x04002A94 RID: 10900
		public int int_0;

		// Token: 0x04002A95 RID: 10901
		public int int_1;

		// Token: 0x04002A96 RID: 10902
		public int int_2;

		// Token: 0x04002A97 RID: 10903
		public int int_3;

		// Token: 0x04002A98 RID: 10904
		public int int_4;

		// Token: 0x04002A99 RID: 10905
		public int int_5;
	}
}
