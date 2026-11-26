using System;

// Token: 0x020006F0 RID: 1776
public static class GClass960
{
	// Token: 0x060034A1 RID: 13473 RVA: 0x0015B2C8 File Offset: 0x001594C8
	public static double smethod_0(GClass1142 gclass1142_0)
	{
		if (!gclass1142_0.gclass1056_0.HasObjectType(GEnum165.Normal))
		{
			return 0.0;
		}
		GClass1146 gclass = (GClass1146)gclass1142_0;
		GClass1146 gclass2 = gclass1142_0.method_0(1) as GClass1146;
		GClass1146 gclass3 = gclass.method_2(GClass960.smethod_2(gclass) - 1);
		double num = 0.5;
		if (gclass2 == null)
		{
			return num;
		}
		if (gclass3 != null)
		{
			num += GClass960.smethod_1(gclass.double_1 - gclass3.double_1) + 0.5 * GClass960.smethod_1(gclass.double_1 - gclass2.double_1);
		}
		return num;
	}

	// Token: 0x060034A2 RID: 13474 RVA: 0x00027136 File Offset: 0x00025336
	private static double smethod_1(double double_0)
	{
		double_0 = Math.Max(double_0, 1.0);
		return 20.0 / double_0;
	}

	// Token: 0x060034A3 RID: 13475 RVA: 0x0015B358 File Offset: 0x00159558
	private static int smethod_2(GClass1146 gclass1146_0)
	{
		GClass1142 gclass = gclass1146_0.gclass1152_0.method_0();
		GClass1142 gclass2 = gclass1146_0.gclass1152_0.method_1();
		if (gclass != null && gclass1146_0.double_1 - gclass.double_1 < 300.0)
		{
			return 2;
		}
		if (gclass2 != null && gclass2.double_1 - gclass1146_0.double_1 < 300.0)
		{
			return 2;
		}
		return 8;
	}
}
