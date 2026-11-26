using System;

// Token: 0x02000724 RID: 1828
[Attribute2]
public static class GClass981
{
	// Token: 0x06003606 RID: 13830 RVA: 0x00168B84 File Offset: 0x00166D84
	public static double smethod_0(GClass1142 gclass1142_0, bool bool_0)
	{
		if (!(gclass1142_0.gclass1056_0 is GClass1062) && gclass1142_0.int_0 > 1 && !(gclass1142_0.method_0(0).gclass1056_0 is GClass1062))
		{
			GClass1143 gclass = (GClass1143)gclass1142_0;
			GClass1143 gclass2 = (GClass1143)gclass1142_0.method_0(0);
			GClass1143 gclass1143_ = (GClass1143)gclass1142_0.method_0(1);
			double num = bool_0 ? gclass.method_9() : gclass.method_7();
			double num2 = bool_0 ? gclass2.method_9() : gclass2.method_7();
			double num3 = num / gclass.double_4;
			if (gclass2.gclass1056_0 is GClass1057 && bool_0)
			{
				double num4 = gclass2.method_20() + gclass.method_9();
				num3 = Math.Max(num3, num4 / gclass.double_4);
			}
			double num5 = num2 / gclass2.double_4;
			double num6 = num3;
			num6 *= Math.Sqrt(gclass.method_32());
			num6 *= 1.0 + Math.Min(0.25, GClass1147.smethod_11((Math.Max(gclass.double_4, gclass2.double_4) - Math.Min(gclass.double_4, gclass2.double_4)) / 50.0, 4));
			if (gclass.method_24() != null && gclass2.method_24() != null)
			{
				double num7 = Math.Sin(Math.Abs(gclass.method_24().Value - gclass2.method_24().Value) / 2.0) * 180.0 / (gclass.double_4 * 0.1);
				num6 *= 0.8 + Math.Sqrt(num7 / 270.0);
			}
			double num8 = 1.0;
			if (gclass1142_0.int_0 > 2)
			{
				double num9 = GClass981.smethod_1(gclass, gclass2);
				double num10 = GClass981.smethod_1(gclass, gclass1143_);
				double num11 = GClass981.smethod_1(gclass2, gclass1143_);
				num8 = 1.0 - num9 * num10 * num11;
			}
			if (gclass.method_24() != null)
			{
				num6 += num3 * GClass980.smethod_4(gclass.method_24().Value) * num8;
			}
			if (Math.Max(num5, num3) != 0.0)
			{
				if (bool_0)
				{
					num3 = num / gclass.double_4;
				}
				double num12 = GClass1147.smethod_7(Math.Abs(num5 - num3) / Math.Max(num5, num3), 0.0, 1.0);
				double num13 = Math.Min(125.0 / Math.Min(gclass.double_4, gclass2.double_4), Math.Abs(num5 - num3));
				num6 += num13 * num12 * num8 * 0.52;
			}
			if (gclass.gclass1056_0 is GClass1057 && bool_0)
			{
				num6 += gclass.method_14() / gclass.method_16();
			}
			num6 = GClass1147.smethod_10(num6, 1.45);
			return num6 * GClass1147.smethod_8(num, 0.0, 50.0);
		}
		return 0.0;
	}

	// Token: 0x06003607 RID: 13831 RVA: 0x00168EA8 File Offset: 0x001670A8
	private static double smethod_1(GClass1143 gclass1143_0, GClass1143 gclass1143_1)
	{
		GClass1055 gclass1056_ = gclass1143_0.gclass1056_0;
		GStruct84 gstruct84_ = gclass1143_1.gclass1056_0.gstruct84_0;
		double num = (double)GStruct84.Distance(gclass1056_.gstruct84_0, gstruct84_);
		return GClass1614.smethod_19(1.0 - GClass1147.smethod_11(Math.Max(num - (double)gclass1143_0.method_30(), 0.0) / (double)gclass1143_0.method_30(), 2), 0.0, 1.0);
	}
}
