using System;

// Token: 0x020007B2 RID: 1970
public static class GClass1025
{
	// Token: 0x06003979 RID: 14713 RVA: 0x0017F810 File Offset: 0x0017DA10
	public static double smethod_0(GClass1142 gclass1142_0)
	{
		GClass1144 gclass = (GClass1144)gclass1142_0;
		double double_ = gclass.double_1;
		double double_2 = gclass.double_2;
		bool flag = false;
		double num = Math.Abs(double_2 - double_);
		double num2 = 1.0;
		double num3 = 0.0;
		foreach (GClass1144 gclass2 in gclass.latestPerColumn)
		{
			if (gclass2 != null)
			{
				flag |= (GClass1544.smethod_0(gclass2.double_2, double_, 1.0) && GClass1544.smethod_0(double_2, gclass2.double_2, 1.0) && GClass1544.smethod_0(double_, gclass2.double_1, 1.0));
				if (GClass1544.smethod_0(gclass2.double_2, double_2, 1.0) && GClass1544.smethod_0(double_, gclass2.double_1, 1.0))
				{
					num2 = 1.25;
				}
				num = Math.Min(num, Math.Abs(double_2 - gclass2.double_2));
			}
		}
		if (flag)
		{
			num3 = GClass1147.smethod_2(num, 30.0, 0.27, 1.0);
		}
		return (1.0 + num3) * num2;
	}
}
