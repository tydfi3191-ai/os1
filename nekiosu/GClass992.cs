using System;

// Token: 0x02000749 RID: 1865
[Attribute2]
public static class GClass992
{
	// Token: 0x060036E4 RID: 14052 RVA: 0x0016EBD0 File Offset: 0x0016CDD0
	public static double smethod_0(GClass1142 gclass1142_0)
	{
		if (gclass1142_0.gclass1056_0 is GClass1062)
		{
			return 0.0;
		}
		GClass1143 gclass = (GClass1143)gclass1142_0;
		double num = gclass.double_4;
		double num2 = 1.0 - gclass.method_35((GClass1143)gclass.method_1(0));
		num /= GClass1614.smethod_19(num / gclass.method_26() / 0.93, 0.92, 1.0);
		double num3 = 0.0;
		if (GClass1147.smethod_1(num, 4) > 200.0)
		{
			num3 = 0.75 * GClass1147.smethod_11((GClass1147.smethod_0(200.0, 4) - num) / 40.0, 2);
		}
		return (1.0 + num3) * 1000.0 / num * GClass992.smethod_1(gclass.double_4) * num2;
	}

	// Token: 0x060036E5 RID: 14053 RVA: 0x00028519 File Offset: 0x00026719
	private static double smethod_1(double double_0)
	{
		return 1.0 / (1.0 - GClass1147.smethod_10(0.3, double_0 / 1000.0));
	}
}
