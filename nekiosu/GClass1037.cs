using System;

// Token: 0x020007D7 RID: 2007
public static class GClass1037
{
	// Token: 0x06003A59 RID: 14937 RVA: 0x00183638 File Offset: 0x00181838
	public static double smethod_0(GClass1142 gclass1142_0)
	{
		GClass1145 gclass = (GClass1145)gclass1142_0;
		GClass1145 gclass2 = (GClass1145)gclass1142_0.method_0(0);
		GClass1145 gclass3 = (GClass1145)gclass1142_0.method_0(1);
		double double_ = gclass1142_0.double_3;
		double num = gclass.double_4 + 13.0 + 3.0 / double_;
		double num2 = GClass1147.smethod_10((double)Math.Abs(gclass.method_6()), 1.3) / 510.0;
		double num3 = Math.Sqrt(num);
		double num4 = 0.0;
		if ((double)Math.Abs(gclass.method_6()) > 0.1)
		{
			if (gclass1142_0.int_0 >= 1 && (double)Math.Abs(gclass2.method_6()) > 0.1 && Math.Sign(gclass.method_6()) != Math.Sign(gclass2.method_6()))
			{
				double num5 = (double)(Math.Min(50f, Math.Abs(gclass.method_6())) / 50f);
				double num6 = Math.Max((double)(Math.Min(70f, Math.Abs(gclass2.method_6())) / 70f), 0.38);
				num2 += 21.0 / Math.Sqrt(gclass2.double_4 + 16.0) * num5 * num6 * Math.Max(1.0 - GClass1147.smethod_11(num / 1000.0, 3), 0.0);
			}
			num2 += 12.5 * (double)Math.Min(Math.Abs(gclass.method_6()), 82f) / 246.0 / num3;
		}
		int num7 = 0;
		for (int i = 0; i < Math.Min(gclass1142_0.int_0, 10); i++)
		{
			GClass1145 gclass4 = (GClass1145)gclass.method_0(i);
			if (Math.Sign(gclass.method_6()) != Math.Sign(gclass4.method_6()) || gclass.method_6() == 0f || gclass4.method_6() == 0f)
			{
				break;
			}
			double num8 = Math.Abs((double)gclass.method_6() / gclass.double_4);
			double num9 = Math.Abs((double)gclass4.method_6() / gclass4.double_4);
			if (Math.Abs(num8 / num9 - 1.0) > 0.05)
			{
				break;
			}
			num7++;
		}
		num2 *= GClass1147.smethod_11(0.7, num7);
		GClass1072 gclass5 = (GClass1072)gclass.gclass1056_1;
		if (gclass5.float_0 <= 20f)
		{
			if (!gclass5.method_8())
			{
				num4 += 5.7;
			}
			num2 *= 1.0 + num4 * (double)((20f - gclass5.float_0) / 20f) * GClass1147.smethod_10(Math.Min(gclass.double_4 * double_, 265.0) / 265.0, 1.5);
		}
		if (gclass1142_0.int_0 >= 2 && Math.Abs(gclass.method_8()) <= 82f && gclass.method_8() == 0f - gclass2.method_8() && gclass2.method_8() == 0f - gclass3.method_8() && gclass.double_4 == gclass2.double_4 && gclass2.double_4 == gclass3.double_4)
		{
			num2 = 0.0;
		}
		return num2 / num;
	}
}
