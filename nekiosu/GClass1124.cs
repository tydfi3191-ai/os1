using System;
using System.Globalization;

// Token: 0x02000844 RID: 2116
public static class GClass1124
{
	// Token: 0x06003D69 RID: 15721 RVA: 0x0002C038 File Offset: 0x0002A238
	public static bool smethod_0(GEnum148 genum148_1)
	{
		return (genum148_1 & (GEnum148.DoubleTime | GEnum148.Nightcore)) > GEnum148.None;
	}

	// Token: 0x170002D1 RID: 721
	// (get) Token: 0x06003D6A RID: 15722 RVA: 0x0002C044 File Offset: 0x0002A244
	public static bool NoLimits
	{
		get
		{
			GClass1491 gclass1491_ = GClass1486.gclass1491_46;
			return gclass1491_ != null && gclass1491_.method_0();
		}
	}

	// Token: 0x06003D6B RID: 15723 RVA: 0x0002C056 File Offset: 0x0002A256
	public static void smethod_1(bool bool_2)
	{
		if (GClass1124.NoLimits == bool_2)
		{
			return;
		}
		GClass1491 gclass1491_ = GClass1486.gclass1491_46;
		if (gclass1491_ != null)
		{
			gclass1491_.method_1(bool_2);
		}
		GClass1124.smethod_12(GEnum148.DoubleTime, GClass1124.double_3);
		GClass1124.smethod_12(GEnum148.HalfTime, GClass1124.double_4);
		GClass942.smethod_2();
	}

	// Token: 0x06003D6C RID: 15724 RVA: 0x0002C092 File Offset: 0x0002A292
	public static double smethod_2(GEnum148 genum148_1)
	{
		return GClass1124.smethod_4(genum148_1, GClass1124.NoLimits);
	}

	// Token: 0x06003D6D RID: 15725 RVA: 0x0002C09F File Offset: 0x0002A29F
	public static double smethod_3(GEnum148 genum148_1)
	{
		return GClass1124.smethod_5(genum148_1, GClass1124.NoLimits);
	}

	// Token: 0x06003D6E RID: 15726 RVA: 0x0002C0AC File Offset: 0x0002A2AC
	public static double smethod_4(GEnum148 genum148_1, bool bool_2)
	{
		if (GClass1124.smethod_0(genum148_1))
		{
			return 1.01;
		}
		if (!bool_2)
		{
			return 0.5;
		}
		return 0.1;
	}

	// Token: 0x06003D6F RID: 15727 RVA: 0x0002C0D6 File Offset: 0x0002A2D6
	public static double smethod_5(GEnum148 genum148_1, bool bool_2)
	{
		if (!GClass1124.smethod_0(genum148_1))
		{
			return 0.99;
		}
		if (!bool_2)
		{
			return 2.0;
		}
		return 5.0;
	}

	// Token: 0x06003D70 RID: 15728 RVA: 0x0002C100 File Offset: 0x0002A300
	public static bool smethod_6(double double_5)
	{
		return double_5 < 0.495 || double_5 > 2.005;
	}

	// Token: 0x06003D71 RID: 15729 RVA: 0x0002C11C File Offset: 0x0002A31C
	public static double smethod_7(GEnum148 genum148_1)
	{
		if (!GClass1124.smethod_0(genum148_1))
		{
			return 0.75;
		}
		return 1.5;
	}

	// Token: 0x06003D72 RID: 15730 RVA: 0x0002C139 File Offset: 0x0002A339
	public static double smethod_8(GEnum148 genum148_1)
	{
		if (!GClass1124.smethod_0(genum148_1))
		{
			return GClass1124.double_4;
		}
		return GClass1124.double_3;
	}

	// Token: 0x06003D73 RID: 15731 RVA: 0x0002C14E File Offset: 0x0002A34E
	public static bool smethod_9(GEnum148 genum148_1)
	{
		if (!GClass1124.smethod_0(genum148_1))
		{
			return GClass1124.bool_1;
		}
		return GClass1124.bool_0;
	}

	// Token: 0x06003D74 RID: 15732 RVA: 0x0002C163 File Offset: 0x0002A363
	public static bool smethod_10(GEnum148 genum148_1)
	{
		return Math.Abs(GClass1124.smethod_8(genum148_1) - GClass1124.smethod_7(genum148_1)) > 0.005;
	}

	// Token: 0x06003D75 RID: 15733 RVA: 0x0002C182 File Offset: 0x0002A382
	public static void smethod_11(GEnum148 genum148_1, double double_5)
	{
		GClass1124.smethod_12(genum148_1, double_5);
		GClass942.smethod_2();
	}

	// Token: 0x06003D76 RID: 15734 RVA: 0x00196168 File Offset: 0x00194368
	private static void smethod_12(GEnum148 genum148_1, double double_5)
	{
		double_5 = Math.Round(Math.Max(GClass1124.smethod_2(genum148_1), Math.Min(GClass1124.smethod_3(genum148_1), double_5)) / 0.01) * 0.01;
		if (GClass1124.smethod_0(genum148_1))
		{
			GClass1124.double_3 = double_5;
			return;
		}
		GClass1124.double_4 = double_5;
	}

	// Token: 0x06003D77 RID: 15735 RVA: 0x0002C190 File Offset: 0x0002A390
	public static void smethod_13(GEnum148 genum148_1, bool bool_2)
	{
		if (GClass1124.smethod_0(genum148_1))
		{
			GClass1124.bool_0 = bool_2;
		}
		else
		{
			GClass1124.bool_1 = bool_2;
		}
		GClass942.smethod_2();
	}

	// Token: 0x06003D78 RID: 15736 RVA: 0x0002C1AD File Offset: 0x0002A3AD
	public static void Reset(GEnum148 genum148_1)
	{
		if (GClass1124.smethod_0(genum148_1))
		{
			GClass1124.double_3 = 1.5;
			GClass1124.bool_0 = false;
			return;
		}
		GClass1124.double_4 = 0.75;
		GClass1124.bool_1 = false;
	}

	// Token: 0x06003D79 RID: 15737 RVA: 0x0002C1E0 File Offset: 0x0002A3E0
	public static void smethod_14(GEnum148 genum148_1)
	{
		if ((genum148_1 & (GEnum148.DoubleTime | GEnum148.Nightcore)) == GEnum148.None)
		{
			GClass1124.Reset(GEnum148.DoubleTime);
		}
		if ((genum148_1 & GEnum148.HalfTime) == GEnum148.None)
		{
			GClass1124.Reset(GEnum148.HalfTime);
		}
	}

	// Token: 0x06003D7A RID: 15738 RVA: 0x001961BC File Offset: 0x001943BC
	public static GClass1123 smethod_15(GEnum148 genum148_1)
	{
		GEnum148 genum = ((genum148_1 & (GEnum148.DoubleTime | GEnum148.Nightcore)) != GEnum148.None) ? GEnum148.DoubleTime : (((genum148_1 & GEnum148.HalfTime) != GEnum148.None) ? GEnum148.HalfTime : GEnum148.None);
		if (genum == GEnum148.None)
		{
			return null;
		}
		bool flag = GClass1124.smethod_9(genum) && (genum148_1 & GEnum148.Nightcore) == GEnum148.None;
		if (!GClass1124.smethod_10(genum) && !flag)
		{
			return null;
		}
		return new GClass1123(GClass1124.smethod_8(genum), flag);
	}

	// Token: 0x06003D7B RID: 15739 RVA: 0x0019621C File Offset: 0x0019441C
	public static double smethod_16(GEnum148 genum148_1, GClass1123 gclass1123_0)
	{
		if ((genum148_1 & (GEnum148.DoubleTime | GEnum148.Nightcore)) != GEnum148.None)
		{
			if (gclass1123_0 == null)
			{
				return 1.5;
			}
			return gclass1123_0.Rate;
		}
		else
		{
			if ((genum148_1 & GEnum148.HalfTime) == GEnum148.None)
			{
				return 1.0;
			}
			if (gclass1123_0 == null)
			{
				return 0.75;
			}
			return gclass1123_0.Rate;
		}
	}

	// Token: 0x06003D7C RID: 15740 RVA: 0x0019626C File Offset: 0x0019446C
	public static GClass1123 smethod_17(GEnum148 genum148_1)
	{
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (gclass934_ == null)
		{
			return GClass1124.smethod_15(genum148_1);
		}
		return gclass934_.gclass1123_0;
	}

	// Token: 0x06003D7D RID: 15741 RVA: 0x0002C205 File Offset: 0x0002A405
	public static double smethod_18(GEnum148 genum148_1)
	{
		return GClass1124.smethod_16(genum148_1, GClass1124.smethod_17(genum148_1));
	}

	// Token: 0x06003D7E RID: 15742 RVA: 0x00196290 File Offset: 0x00194490
	public static double smethod_19(double double_5)
	{
		GEnum148 genum = GClass942.genum148_0;
		GEnum148 genum2 = ((genum & (GEnum148.DoubleTime | GEnum148.Nightcore)) != GEnum148.None) ? GEnum148.DoubleTime : (((genum & GEnum148.HalfTime) != GEnum148.None) ? GEnum148.HalfTime : GEnum148.None);
		double num = (genum2 == GEnum148.None) ? 1.0 : GClass1124.smethod_8(genum2);
		bool flag = genum2 != GEnum148.None && GClass1124.smethod_9(genum2);
		double num2 = Math.Round((num + double_5) / 0.01) * 0.01;
		if (Math.Abs(num2 - 1.0) < 0.005)
		{
			GClass942.genum148_0 &= ~(GEnum148.DoubleTime | GEnum148.HalfTime | GEnum148.Nightcore);
			GClass942.smethod_6(GEnum148.None);
			GClass942.smethod_2();
			return 1.0;
		}
		GEnum148 genum3 = (num2 > 1.0) ? GEnum148.DoubleTime : GEnum148.HalfTime;
		if (genum3 != genum2)
		{
			GClass942.genum148_0 = ((genum & ~(GEnum148.DoubleTime | GEnum148.HalfTime | GEnum148.Nightcore)) | genum3);
			GClass942.smethod_6(genum3);
			GClass1124.smethod_12(genum3, num2);
			if (GClass1124.smethod_0(genum3))
			{
				GClass1124.bool_0 = flag;
			}
			else
			{
				GClass1124.bool_1 = flag;
			}
			GClass942.smethod_2();
			return GClass1124.smethod_8(genum3);
		}
		GClass1124.smethod_11(genum3, num2);
		return GClass1124.smethod_8(genum3);
	}

	// Token: 0x06003D7F RID: 15743 RVA: 0x001963AC File Offset: 0x001945AC
	public static bool smethod_20(GEnum104 genum104_0)
	{
		GEnum189 genum = GClass1338.smethod_15(genum104_0);
		if (genum != GEnum189.SpeedUp && genum != GEnum189.SpeedDown)
		{
			return false;
		}
		double double_ = GClass1124.smethod_19((genum == GEnum189.SpeedUp) ? 0.05 : -0.05);
		GClass1233.smethod_1("Speed: " + GClass1124.smethod_21(double_), 1000, (GEnum197)0);
		return true;
	}

	// Token: 0x06003D80 RID: 15744 RVA: 0x0002C213 File Offset: 0x0002A413
	public static string smethod_21(double double_5)
	{
		return double_5.ToString("0.00", CultureInfo.InvariantCulture) + "x";
	}

	// Token: 0x04002D2A RID: 11562
	public const double double_0 = 1.5;

	// Token: 0x04002D2B RID: 11563
	public const double double_1 = 0.75;

	// Token: 0x04002D2C RID: 11564
	public const double double_2 = 0.01;

	// Token: 0x04002D2D RID: 11565
	private const GEnum148 genum148_0 = GEnum148.DoubleTime | GEnum148.Nightcore;

	// Token: 0x04002D2E RID: 11566
	private static double double_3 = 1.5;

	// Token: 0x04002D2F RID: 11567
	private static double double_4 = 0.75;

	// Token: 0x04002D30 RID: 11568
	private static bool bool_0;

	// Token: 0x04002D31 RID: 11569
	private static bool bool_1;
}
