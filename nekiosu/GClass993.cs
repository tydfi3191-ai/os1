using System;

// Token: 0x0200074A RID: 1866
[Attribute2]
public static class GClass993
{
	// Token: 0x060036E6 RID: 14054 RVA: 0x0016ECB8 File Offset: 0x0016CEB8
	public static double smethod_0(GClass1142 gclass1142_0)
	{
		if (gclass1142_0.gclass1056_0 is GClass1062)
		{
			return 0.0;
		}
		GClass1143 gclass = (GClass1143)gclass1142_0;
		double num;
		if (gclass1142_0.int_0 > 0)
		{
			GClass1143 gclass2 = (GClass1143)gclass1142_0.method_0(0);
			if (gclass2 != null)
			{
				num = gclass2.method_20();
				goto IL_4A;
			}
		}
		num = 0.0;
		IL_4A:
		return Math.Min(num + gclass.method_9(), 120.0) / 120.0 * 1000.0 / gclass.double_4 * GClass1147.smethod_10(gclass.method_32(), 1.5) * GClass993.smethod_1(gclass.double_4);
	}

	// Token: 0x060036E7 RID: 14055 RVA: 0x00028548 File Offset: 0x00026748
	private static double smethod_1(double double_0)
	{
		return 1.0 / (1.0 - GClass1147.smethod_10(0.2, double_0 / 1000.0));
	}
}
