using System;

// Token: 0x020007AF RID: 1967
public static class GClass1023
{
	// Token: 0x06003977 RID: 14711 RVA: 0x0017F5EC File Offset: 0x0017D7EC
	public static double smethod_0(GClass1142 gclass1142_0)
	{
		GClass1144 gclass = (GClass1144)gclass1142_0;
		double double_ = gclass.double_1;
		double double_2 = gclass.double_2;
		double num = 1.0;
		foreach (GClass1144 gclass2 in gclass.latestPerColumn)
		{
			if (gclass2 != null && GClass1544.smethod_0(gclass2.double_2, double_2, 1.0) && GClass1544.smethod_0(double_, gclass2.double_1, 1.0))
			{
				num = 1.25;
				IL_7C:
				return 2.0 * num;
			}
		}
		goto IL_7C;
	}
}
