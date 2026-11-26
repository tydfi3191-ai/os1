using System;

// Token: 0x02000723 RID: 1827
[Attribute2]
public static class GClass980
{
	// Token: 0x06003601 RID: 13825 RVA: 0x00168450 File Offset: 0x00166650
	public static double smethod_0(GClass1142 gclass1142_0, bool bool_0)
	{
		if (!(gclass1142_0.gclass1056_0 is GClass1062) && gclass1142_0.int_0 > 1 && !(gclass1142_0.method_0(0).gclass1056_0 is GClass1062))
		{
			GClass1143 gclass = (GClass1143)gclass1142_0;
			GClass1143 gclass2 = (GClass1143)gclass1142_0.method_0(0);
			GClass1143 gclass3 = (GClass1143)gclass1142_0.method_0(2);
			double num = bool_0 ? gclass.method_9() : gclass.method_7();
			double num2 = num / gclass.double_4;
			if (gclass2.gclass1056_0 is GClass1057 && bool_0)
			{
				double num3 = gclass2.method_20() + gclass.method_9();
				num2 = Math.Max(num2, num3 / gclass.double_4);
			}
			double num4 = bool_0 ? gclass2.method_9() : gclass2.method_7();
			double num5 = num4 / gclass2.double_4;
			double num6 = num2;
			num6 *= GClass980.smethod_2(gclass, gclass2);
			if (gclass.method_24() != null && gclass2.method_24() != null)
			{
				double value = gclass.method_24().Value;
				double value2 = gclass2.method_24().Value;
				double num7 = Math.Min(num2, num5);
				double num8 = 0.0;
				if (Math.Max(gclass.double_4, gclass2.double_4) < 1.25 * Math.Min(gclass.double_4, gclass2.double_4))
				{
					num8 = GClass980.smethod_4(value);
					num8 *= 0.08 + 0.92 * (1.0 - Math.Min(num8, GClass1147.smethod_11(GClass980.smethod_4(value2), 3)));
					num8 *= num7 * GClass1147.smethod_8(GClass1147.smethod_1(gclass.double_4, 2), 300.0, 400.0) * GClass1147.smethod_8(num, 0.0, 200.0);
				}
				double num9 = GClass980.smethod_3(value);
				num9 *= 0.25 + 0.75 * (1.0 - Math.Min(num9, GClass1147.smethod_11(GClass980.smethod_3(value2), 3)));
				double val = num / GClass1147.smethod_10(gclass.double_4, 1.45);
				double val2 = num4 / GClass1147.smethod_10(gclass2.double_4, 1.45);
				if (gclass2.gclass1056_0 is GClass1057 && bool_0)
				{
					double num10 = gclass2.method_20() + gclass.method_9();
					val = Math.Max(val, num10 / GClass1147.smethod_10(gclass.double_4, 1.45));
				}
				num9 *= Math.Min(val, val2);
				if (gclass3 != null)
				{
					GClass1056 gclass1056_ = gclass2.gclass1056_0;
					float num11 = (gclass3.gclass1056_0.gstruct84_0 - gclass1056_.gstruct84_0).Length();
					if (num11 < 1f)
					{
						num9 *= 1.0 - 0.55 * (double)(1f - num11);
					}
				}
				num6 += Math.Max(num8 * 2.41, num9 * 9.67);
				double num12 = num7 * GClass1147.smethod_8(num, 50.0, 100.0) * GClass1147.smethod_10(GClass1147.smethod_9(num, 300.0, 100.0), 1.8) * GClass1147.smethod_8(value, GClass1147.smethod_13(110.0), GClass1147.smethod_13(60.0)) * GClass1147.smethod_8(num4, 50.0, 100.0) * GClass1147.smethod_10(GClass1147.smethod_9(num4, 300.0, 100.0), 1.8) * GClass1147.smethod_8(value2, GClass1147.smethod_13(110.0), GClass1147.smethod_13(60.0));
				num6 += num12 * 1.02;
			}
			if (Math.Max(num5, num2) != 0.0)
			{
				if (bool_0)
				{
					num2 = num / gclass.double_4;
				}
				double num13 = GClass1147.smethod_7(Math.Abs(num5 - num2) / Math.Max(num5, num2), 0.0, 1.0);
				double num14 = Math.Min(125.0 / Math.Min(gclass.double_4, gclass2.double_4), Math.Abs(num5 - num2)) * num13;
				num14 *= GClass1147.smethod_11(Math.Min(gclass.double_4, gclass2.double_4) / Math.Max(gclass.double_4, gclass2.double_4), 2);
				num6 += num14 * 0.9;
			}
			if (gclass.gclass1056_0 is GClass1057 && bool_0)
			{
				double num15 = gclass.method_14() / gclass.method_16();
				num6 += ((num15 < 1.0) ? num15 : GClass1147.smethod_10(num15, 0.75)) * 1.5;
			}
			num6 *= gclass.method_32();
			return num6 * GClass980.smethod_1(gclass.double_4);
		}
		return 0.0;
	}

	// Token: 0x06003602 RID: 13826 RVA: 0x00027D48 File Offset: 0x00025F48
	private static double smethod_1(double double_0)
	{
		return 1.0 / (1.0 - GClass1147.smethod_10(0.03, GClass1147.smethod_10(double_0 / 1000.0, 0.65)));
	}

	// Token: 0x06003603 RID: 13827 RVA: 0x00168990 File Offset: 0x00166B90
	private static double smethod_2(GClass1143 gclass1143_0, GClass1143 gclass1143_1)
	{
		if (gclass1143_0.method_24() != null && gclass1143_1.method_24() != null)
		{
			double num = 0.0;
			int num2 = 0;
			while ((double)num2 < 6.0)
			{
				GClass1143 gclass = (GClass1143)gclass1143_0.method_0(num2);
				if (gclass == null || Math.Max(gclass1143_0.double_4, gclass.double_4) > 1.1 * Math.Min(gclass1143_0.double_4, gclass.double_4))
				{
					break;
				}
				if (gclass.method_28() != null && gclass1143_0.method_28() != null)
				{
					double val = Math.Abs(gclass1143_0.method_28().Value - gclass.method_28().Value);
					num += Math.Cos(8.0 * Math.Min(GClass1147.smethod_13(11.25), val));
				}
				num2++;
			}
			double num3 = GClass1147.smethod_11(Math.Min(0.5 / num, 1.0), 2);
			double num4 = GClass1147.smethod_8(gclass1143_0.method_9(), 0.0, 100.0);
			double value = gclass1143_0.method_24().Value;
			double value2 = gclass1143_1.method_24().Value;
			double num5 = Math.Cos(2.0 * Math.Min(GClass1147.smethod_13(45.0), Math.Abs(value - value2) * num4));
			double num6 = 1.0 - 0.15 * GClass980.smethod_4(value2) * num5;
			return GClass1147.smethod_11(num6 + (1.0 - num6) * num3 * 0.5 * num4, 2);
		}
		return 1.0;
	}

	// Token: 0x06003604 RID: 13828 RVA: 0x00027D85 File Offset: 0x00025F85
	private static double smethod_3(double double_0)
	{
		return GClass1147.smethod_7(double_0, GClass1147.smethod_13(40.0), GClass1147.smethod_13(140.0));
	}

	// Token: 0x06003605 RID: 13829 RVA: 0x00027DA9 File Offset: 0x00025FA9
	public static double smethod_4(double double_0)
	{
		return GClass1147.smethod_7(double_0, GClass1147.smethod_13(140.0), GClass1147.smethod_13(40.0));
	}
}
