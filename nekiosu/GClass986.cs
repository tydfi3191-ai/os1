using System;

// Token: 0x02000739 RID: 1849
[Attribute2]
public static class GClass986
{
	// Token: 0x06003663 RID: 13923 RVA: 0x0016BAC4 File Offset: 0x00169CC4
	public static double smethod_0(GClass1142 gclass1142_0, bool bool_0)
	{
		if (gclass1142_0.gclass1056_0 is GClass1062)
		{
			return 0.0;
		}
		GClass1143 gclass = (GClass1143)gclass1142_0;
		GClass1056 gclass1056_ = gclass.gclass1056_0;
		double num = 52.0 / (double)gclass.method_30();
		double num2 = 1.0;
		double num3 = 0.0;
		double num4 = 0.0;
		GClass1143 gclass2 = gclass;
		double num5 = 0.0;
		for (int i = 0; i < Math.Min(gclass1142_0.int_0, 10); i++)
		{
			GClass1143 gclass3 = (GClass1143)gclass1142_0.method_0(i);
			GClass1056 gclass1056_2 = gclass3.gclass1056_0;
			num3 += gclass2.double_4;
			if (!(gclass3.gclass1056_0 is GClass1062))
			{
				double num6 = (double)(gclass1056_.gstruct84_0 - gclass1056_2.GetEndPosition()).Length();
				if (i == 0)
				{
					num2 = Math.Min(1.0, num6 / 75.0);
				}
				double num7 = Math.Min(1.0, gclass3.method_9() / num / 25.0);
				double num8 = 1.0 + 0.4 * (1.0 - gclass.method_34((double)gclass1056_2.int_0, bool_0));
				num4 += num7 * num8 * num * num6 / num3;
				if (gclass3.method_24() != null && gclass.method_24() != null && Math.Abs(gclass3.method_24().Value - gclass.method_24().Value) < 0.02)
				{
					num5 += Math.Max(1.0 - 0.1 * (double)i, 0.0);
				}
			}
			gclass2 = gclass3;
		}
		num4 = GClass1147.smethod_10(num2 * num4, 2.0);
		if (bool_0)
		{
			num4 *= 1.2;
		}
		num4 *= 0.2 + 0.8 / (num5 + 1.0);
		double num9 = 0.0;
		GClass1058 gclass4 = gclass.gclass1056_0 as GClass1058;
		if (gclass4 != null)
		{
			double num10 = gclass.method_20() / num;
			num9 = GClass1147.smethod_10(Math.Max(0.0, num10 / gclass.method_16() - 0.5), 0.5);
			num9 *= num10;
			if (gclass4.list_8.Count > 0)
			{
				num9 /= (double)(gclass4.list_8.Count + 1);
			}
		}
		return num4 + num9 * 1.3;
	}
}
