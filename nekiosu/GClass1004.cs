using System;

// Token: 0x02000768 RID: 1896
public static class GClass1004
{
	// Token: 0x060037A2 RID: 14242 RVA: 0x0017245C File Offset: 0x0017065C
	internal static void smethod_0(bool bool_1)
	{
		int num;
		if (GClass1507.smethod_4() == null)
		{
			num = GClass1486.gclass1493_12.method_5();
			GClass1004.double_2 = 100.0;
		}
		else
		{
			num = ((!GClass1486.gclass1491_121 || GClass1507.smethod_4().int_19 <= 0) ? GClass1486.gclass1493_12.method_5() : GClass1507.smethod_4().int_19);
			GClass1004.double_2 = (double)GClass1507.smethod_4().method_84().Z;
		}
		GClass1004.bool_0 = false;
		GClass1004.smethod_1((double)num, bool_1, (GEnum161)0);
	}

	// Token: 0x060037A3 RID: 14243 RVA: 0x001724E0 File Offset: 0x001706E0
	internal static bool smethod_1(double double_3, bool bool_1, GEnum161 genum161_0)
	{
		if (!bool_1 && GClass1004.bool_0)
		{
			return false;
		}
		GEnum148 genum = (!GClass1328.smethod_0() || GClass1328.gclass934_0 == null) ? GClass942.genum148_0 : GClass1328.gclass934_0.gclass615_0.method_0();
		double num = GClass1004.double_2;
		double num2;
		if ((genum & GEnum148.DoubleTime) <= GEnum148.None)
		{
			num2 = (((genum & GEnum148.HalfTime) > GEnum148.None) ? GClass1124.smethod_18(GEnum148.HalfTime) : 1.0);
		}
		else
		{
			num2 = GClass1124.smethod_18(GEnum148.DoubleTime);
		}
		GClass1004.double_1 = num * num2;
		double num3 = GClass1004.double_0;
		if (genum161_0 == (GEnum161)1)
		{
			GClass1004.double_0 = double_3;
			GClass1004.int_0 = GClass1614.smethod_17((int)Math.Round(GClass1004.double_0 * (GClass1486.gclass1491_122 ? 1.0 : (GClass1004.double_1 / 100.0))), 1, 40);
		}
		else
		{
			GClass1004.int_0 = GClass1614.smethod_17((int)Math.Round(double_3), 1, 40);
			GClass1004.double_0 = (double)GClass1004.int_0 * (GClass1486.gclass1491_122 ? 1.0 : (100.0 / Math.Max(GClass1004.double_1, 1.0)));
		}
		if (bool_1)
		{
			GClass1004.bool_0 = true;
			if (!GClass1328.smethod_0())
			{
				GClass1486.gclass1493_12.method_6(GClass1004.int_0);
				if (GClass1507.smethod_4() != null && GClass1486.gclass1491_121)
				{
					GClass1507.smethod_4().int_19 = GClass1004.int_0;
				}
			}
		}
		return GClass1004.double_0 != num3;
	}

	// Token: 0x060037A4 RID: 14244 RVA: 0x00028C96 File Offset: 0x00026E96
	internal static void smethod_2(int int_1)
	{
		GClass1004.smethod_1((double)(GClass1004.int_0 + int_1), true, (GEnum161)0);
		GClass1233.smethod_1(string.Format(GClass1311.smethod_0(GEnum116.ConfigMania_OsuManiaSpeedSet), GClass1004.smethod_3()), 1750, (GEnum197)0);
	}

	// Token: 0x060037A5 RID: 14245 RVA: 0x00028CC7 File Offset: 0x00026EC7
	internal static string smethod_3()
	{
		return string.Format("{0:0} ({1})", GClass1004.int_0, GClass1486.gclass1491_122 ? GClass1311.smethod_0(GEnum116.ConfigMania_BPMscale) : GClass1311.smethod_0(GEnum116.ConfigMania_Fixed));
	}

	// Token: 0x060037A6 RID: 14246 RVA: 0x00172650 File Offset: 0x00170850
	internal static double smethod_4(int int_1)
	{
		GClass1095 gclass = null;
		if (GClass1187.genum113_1 == GEnum113.Play)
		{
			gclass = GClass567.gclass567_0.gclass1095_0;
		}
		else if (GClass1187.genum113_1 == GEnum113.Edit)
		{
			gclass = GClass572.gclass572_0.gclass1095_0;
		}
		if (gclass == null)
		{
			return GClass1519.smethod_87((double)int_1, GClass1507.smethod_4().method_2() == GEnum149.OsuMania);
		}
		return gclass.gclass1051_0.method_87((double)int_1, gclass.gclass1051_0.method_2() == GEnum149.OsuMania);
	}

	// Token: 0x060037A7 RID: 14247 RVA: 0x00028CFF File Offset: 0x00026EFF
	internal static double smethod_5(double double_3, double double_4)
	{
		return 21.0 * GClass1004.double_0 * double_4 / double_3;
	}

	// Token: 0x060037A8 RID: 14248 RVA: 0x00028D14 File Offset: 0x00026F14
	internal static double smethod_6(int int_1, int int_2)
	{
		return (double)int_2 * GClass1004.smethod_4(int_1) / 21.0 / GClass1004.double_0;
	}

	// Token: 0x060037A9 RID: 14249 RVA: 0x00028D2F File Offset: 0x00026F2F
	internal static double smethod_7(double double_3, double double_4)
	{
		return double_4 * double_3 / 21.0 / GClass1004.double_0;
	}

	// Token: 0x0400293C RID: 10556
	private static bool bool_0;

	// Token: 0x0400293D RID: 10557
	internal static int int_0 = 12;

	// Token: 0x0400293E RID: 10558
	internal static double double_0;

	// Token: 0x0400293F RID: 10559
	internal static double double_1;

	// Token: 0x04002940 RID: 10560
	private static double double_2;
}
