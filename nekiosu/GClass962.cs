using System;

// Token: 0x020006F5 RID: 1781
public static class GClass962
{
	// Token: 0x060034BC RID: 13500 RVA: 0x0015BBD8 File Offset: 0x00159DD8
	public static double smethod_0(GClass1128 gclass1128_0, GClass962.GStruct118 gstruct118_0)
	{
		if (gclass1128_0 == null)
		{
			return 0.0;
		}
		int int_ = gstruct118_0.int_0;
		int num = Math.Max(0, gstruct118_0.int_2);
		int num2 = int_ + gstruct118_0.int_1 + num;
		double double_ = gclass1128_0.double_7;
		double? nullable_ = (int_ == 0 || double_ <= 0.0 || num2 == 0) ? null : new double?(GClass962.smethod_4((double)int_ / (double)num2, num2, double_) * 10.0);
		double double_2 = (double)num2 * gclass1128_0.double_6;
		bool bool_ = gclass1128_0.bool_0;
		double num3 = GClass962.smethod_2(gstruct118_0, gclass1128_0, bool_, true, nullable_, num2, double_2, double_) * 1.08;
		double num4 = GClass962.smethod_3(gstruct118_0, gclass1128_0, bool_, nullable_, num2, double_2, double_) * 1.1;
		return num3 + num4;
	}

	// Token: 0x060034BD RID: 13501 RVA: 0x0002720D File Offset: 0x0002540D
	private static bool smethod_1(GClass962.GStruct118 gstruct118_0, GEnum148 genum148_0)
	{
		return (gstruct118_0.genum148_0 & genum148_0) > GEnum148.None;
	}

	// Token: 0x060034BE RID: 13502 RVA: 0x0015BCA0 File Offset: 0x00159EA0
	private static double smethod_2(GClass962.GStruct118 gstruct118_0, GClass1128 gclass1128_0, bool bool_0, bool bool_1, double? nullable_0, int int_0, double double_1, double double_2)
	{
		if (nullable_0 != null)
		{
			if (double_1 != 0.0)
			{
				double num = GClass962.smethod_4(1.0, int_0, double_2) * 10.0;
				double num2 = GClass962.smethod_4(0.8, int_0, double_2) * 10.0;
				double num3 = GClass1147.smethod_9(gclass1128_0.double_1 / gclass1128_0.double_0, 0.15, 0.4);
				double num4 = 1.0 - GClass1147.smethod_2(nullable_0.Value, (num + num2) / 2.0, 10.0 / (num2 - num), 0.25 * GClass1147.smethod_11(num3, 3));
				double num5 = 5.0 * Math.Max(1.0, gclass1128_0.double_0 * num4 / 0.11) - 4.0;
				double num6 = Math.Min(GClass1147.smethod_11(num5, 3) / 69052.51, GClass1147.smethod_10(num5, 2.25) / 1250.0);
				num6 *= 1.0 + 0.1 * Math.Max(0.0, gclass1128_0.double_0 - 10.0);
				double num7 = 1.0 + 0.25 * double_1 / (double_1 + 4000.0);
				num6 *= num7;
				double num8 = 0.97 + 0.03 * double_1 / (double_1 + 1500.0);
				num6 *= GClass1147.smethod_11(num8, Math.Max(0, gstruct118_0.int_2));
				if (GClass962.smethod_1(gstruct118_0, GEnum148.Hidden))
				{
					double num9 = bool_0 ? 0.025 : 0.1;
					if (!GClass962.smethod_1(gstruct118_0, GEnum148.Flashlight))
					{
						if (!bool_1)
						{
							num9 *= 0.2;
						}
						if (GClass962.smethod_1(gstruct118_0, GEnum148.Easy) && bool_1)
						{
							num9 *= 0.5;
						}
					}
					num6 *= 1.0 + num9;
				}
				if (GClass962.smethod_1(gstruct118_0, GEnum148.Flashlight))
				{
					num6 *= Math.Max(1.0, 1.05 - Math.Min(gclass1128_0.double_5 / 50.0, 1.0) * num7);
				}
				double double_3 = 2.0 + gclass1128_0.double_5;
				double num10 = 500.0 - 100.0 * (gclass1128_0.double_5 * 3.0);
				return num6 * GClass1147.smethod_10(GClass1147.smethod_14(num10 / (1.414213562373095 * nullable_0.Value)), double_3);
			}
		}
		return 0.0;
	}

	// Token: 0x060034BF RID: 13503 RVA: 0x0015BF90 File Offset: 0x0015A190
	private static double smethod_3(GClass962.GStruct118 gstruct118_0, GClass1128 gclass1128_0, bool bool_0, double? nullable_0, int int_0, double double_1, double double_2)
	{
		if (double_2 > 0.0 && nullable_0 != null)
		{
			double num = 470.0 * GClass1147.smethod_10(0.9885, nullable_0.Value);
			num *= 1.0 + GClass1147.smethod_11(50.0 / nullable_0.Value, 2) * GClass1147.smethod_10(gclass1128_0.double_0, 2.8) / 600.0;
			if (GClass962.smethod_1(gstruct118_0, GEnum148.Hidden) && !bool_0)
			{
				num *= 1.075;
			}
			num *= 1.0 + 0.3 * double_1 / (double_1 + 4000.0);
			double num2 = Math.Min(1.15, GClass1147.smethod_10((double)int_0 / 1500.0, 0.3));
			if (GClass962.smethod_1(gstruct118_0, GEnum148.Flashlight) && GClass962.smethod_1(gstruct118_0, GEnum148.Hidden) && !bool_0)
			{
				num *= Math.Max(1.0, 1.05 * num2);
			}
			return num;
		}
		return 0.0;
	}

	// Token: 0x060034C0 RID: 13504 RVA: 0x0015C0C4 File Offset: 0x0015A2C4
	private static double smethod_4(double double_1, int int_0, double double_2)
	{
		double num = (double)int_0;
		double num2 = (num * double_1 + 2.7059472155252142) / (num + 5.4118944310504284) - 2.32634787404 / (num + 5.4118944310504284) * Math.Sqrt(num * double_1 * (1.0 - double_1) + 1.3529736077626071);
		return double_2 / (1.414213562373095 * GClass1147.smethod_15(num2));
	}

	// Token: 0x0400272C RID: 10028
	private const double double_0 = 1.414213562373095;

	// Token: 0x020006F6 RID: 1782
	public struct GStruct118
	{
		// Token: 0x0400272D RID: 10029
		public GEnum148 genum148_0;

		// Token: 0x0400272E RID: 10030
		public int int_0;

		// Token: 0x0400272F RID: 10031
		public int int_1;

		// Token: 0x04002730 RID: 10032
		public int int_2;
	}
}
