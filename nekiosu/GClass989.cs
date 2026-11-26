using System;

// Token: 0x02000742 RID: 1858
[Attribute2]
public static class GClass989
{
	// Token: 0x060036BB RID: 14011 RVA: 0x0016D3A0 File Offset: 0x0016B5A0
	public static double smethod_0(GClass1129 gclass1129_0, GClass989.GStruct120 gstruct120_0)
	{
		if (gclass1129_0 == null || !gclass1129_0.bool_0)
		{
			return 0.0;
		}
		bool bool_ = false;
		if (Class95.smethod_0(gstruct120_0.genum148_0))
		{
			GEnum152 genum152_ = gclass1129_0.genum152_0;
			if (genum152_ != GEnum152.NoNerfs)
			{
				if (genum152_ == GEnum152.Akatsuki)
				{
					if (gclass1129_0.gclass984_0 != null)
					{
						return GClass985.smethod_22(gclass1129_0.gclass984_0, gstruct120_0.genum148_0, gstruct120_0.int_0, gstruct120_0.int_1, gstruct120_0.int_2, gstruct120_0.int_3, gstruct120_0.int_4, gstruct120_0.bool_0);
					}
					return 0.0;
				}
			}
			else
			{
				gstruct120_0.genum148_0 &= ~GEnum148.Relax;
				bool_ = true;
			}
		}
		GClass989.Class94 @class = new GClass989.Class94
		{
			gclass1129_0 = gclass1129_0,
			gstruct120_0 = gstruct120_0,
			bool_0 = bool_
		};
		@class.bool_1 = @class.method_0(GEnum148.ScoreV2);
		int totalHits = @class.TotalHits;
		@class.double_0 = ((totalHits > 0) ? GClass989.smethod_18((double)(gstruct120_0.int_0 * 6 + gstruct120_0.int_1 * 2 + gstruct120_0.int_2) / (double)(totalHits * 6), 0.0, 1.0) : 0.0);
		@class.int_0 = (int)GClass989.smethod_18((double)gstruct120_0.int_4, 0.0, (double)gclass1129_0.int_0);
		@class.double_2 = (79.5 - gclass1129_0.double_15) / 6.0;
		double num = GClass989.smethod_7(@class);
		if (!@class.bool_1 && gstruct120_0.long_0 > 0L)
		{
			@class.double_1 = GClass989.smethod_8(@class);
		}
		else
		{
			@class.double_1 = num;
		}
		@class.double_1 = Math.Max((double)gstruct120_0.int_3, @class.double_1);
		@class.double_1 = Math.Min((double)totalHits, @class.double_1);
		@class.double_1 = Math.Max(0.0, @class.double_1);
		if (@class.double_1 > 0.0)
		{
			@class.double_3 = GClass989.smethod_13(@class, gclass1129_0.double_10);
			@class.double_4 = GClass989.smethod_13(@class, gclass1129_0.double_11);
		}
		double num2 = 1.12;
		if (@class.method_0(GEnum148.NoFail))
		{
			num2 *= Math.Max(0.9, 1.0 - 0.02 * @class.double_1);
		}
		if (@class.method_0(GEnum148.SpunOut) && totalHits > 0)
		{
			num2 *= 1.0 - GClass1147.smethod_10((double)gclass1129_0.int_4 / (double)totalHits, 0.85);
		}
		if (@class.method_0(GEnum148.Relax))
		{
			double num3 = 0.75 * Math.Max(0.0, (@class.double_2 > 0.0) ? (1.0 - @class.double_2 / 13.33) : 1.0);
			double num4 = Math.Max(0.0, (@class.double_2 > 0.0) ? (1.0 - GClass1147.smethod_11(@class.double_2 / 13.33, 5)) : 1.0);
			@class.double_1 = Math.Min(@class.double_1 + (double)gstruct120_0.int_1 * num3 + (double)gstruct120_0.int_2 * num4, (double)totalHits);
		}
		@class.nullable_0 = GClass989.smethod_14(@class);
		double num5 = GClass989.smethod_2(@class);
		double num6 = GClass989.smethod_3(@class);
		double num7 = GClass989.smethod_4(@class);
		double double_ = GClass989.smethod_6(@class);
		double double_2 = GClass989.smethod_5(@class);
		double num8 = GClass989.smethod_1(double_, double_2);
		double num9 = GClass1147.smethod_4(1.1, new double[]
		{
			num5,
			num6,
			num7,
			num8
		}) * num2;
		if (!double.IsNaN(num9) && !double.IsInfinity(num9))
		{
			return num9;
		}
		return 0.0;
	}

	// Token: 0x060036BC RID: 14012 RVA: 0x0016D788 File Offset: 0x0016B988
	private static double smethod_1(double double_3, double double_4)
	{
		if (double_3 <= 0.0)
		{
			return double_4;
		}
		if (double_4 <= 0.0)
		{
			return double_3;
		}
		return GClass1147.smethod_4(1.1, new double[]
		{
			double_3,
			double_4 * GClass989.smethod_18(double_4 / double_3, 0.25, 1.0)
		});
	}

	// Token: 0x060036BD RID: 14013 RVA: 0x0016D7E8 File Offset: 0x0016B9E8
	private static double smethod_2(GClass989.Class94 class94_0)
	{
		GClass1129 gclass1129_ = class94_0.gclass1129_0;
		if (class94_0.method_0(GEnum148.Relax2))
		{
			return 0.0;
		}
		double num = gclass1129_.double_1;
		if (gclass1129_.int_3 > 0 && gclass1129_.double_2 > 0.0)
		{
			double num2 = GClass989.smethod_18((double)Math.Min(class94_0.TotalImperfectHits, gclass1129_.int_0 - class94_0.int_0), 0.0, gclass1129_.double_2);
			double num3 = (1.0 - gclass1129_.double_6) * GClass1147.smethod_11(1.0 - num2 / gclass1129_.double_2, 3) + gclass1129_.double_6;
			num *= num3;
		}
		double num4 = 4.0 * GClass1147.smethod_11(num, 3);
		int totalHits = class94_0.TotalHits;
		double num5 = 0.95 + 0.35 * Math.Min(1.0, (double)totalHits / 2000.0) + ((totalHits > 2000) ? (Math.Log10((double)totalHits / 2000.0) * 0.5) : 0.0);
		num4 *= num5;
		if (class94_0.double_1 > 0.0)
		{
			double double_ = Math.Min(class94_0.double_1 + class94_0.double_3, (double)class94_0.TotalImperfectHits);
			num4 *= GClass989.smethod_17(double_, gclass1129_.double_7);
		}
		return num4 * class94_0.double_0;
	}

	// Token: 0x060036BE RID: 14014 RVA: 0x0016D95C File Offset: 0x0016BB5C
	private static double smethod_3(GClass989.Class94 class94_0)
	{
		GClass1129 gclass1129_ = class94_0.gclass1129_0;
		if (!class94_0.method_0(GEnum148.Relax) && class94_0.nullable_0 != null)
		{
			double num = GClass1156.smethod_0(gclass1129_.double_3);
			if (class94_0.double_1 > 0.0)
			{
				double double_ = Math.Min(class94_0.double_1 + class94_0.double_4, (double)class94_0.TotalImperfectHits);
				num *= GClass989.smethod_17(double_, gclass1129_.double_8);
			}
			num *= GClass989.smethod_16(class94_0);
			double num2 = GClass1147.smethod_14(20.0 * GClass1147.smethod_10(4.0 / gclass1129_.double_3, 0.35) / class94_0.nullable_0.Value);
			return num * GClass1147.smethod_11(num2, 2);
		}
		return 0.0;
	}

	// Token: 0x060036BF RID: 14015 RVA: 0x0016DA2C File Offset: 0x0016BC2C
	private static double smethod_4(GClass989.Class94 class94_0)
	{
		GClass1129 gclass1129_ = class94_0.gclass1129_0;
		if (class94_0.method_0(GEnum148.Relax))
		{
			return 0.0;
		}
		int num = gclass1129_.int_2;
		if (class94_0.bool_1)
		{
			num += gclass1129_.int_3;
		}
		double num2 = 0.0;
		if (num > 0)
		{
			num2 = (double)((class94_0.gstruct120_0.int_0 - Math.Max(class94_0.TotalHits - num, 0)) * 6 + class94_0.gstruct120_0.int_1 * 2 + class94_0.gstruct120_0.int_2) / (double)(num * 6);
		}
		if (num2 < 0.0)
		{
			num2 = 0.0;
		}
		return GClass1147.smethod_10(1.52163, class94_0.double_2) * GClass1147.smethod_11(num2, 24) * 2.83 * ((num < 1000) ? GClass1147.smethod_10((double)num / 1000.0, 0.3) : GClass1147.smethod_10((double)num / 1000.0, 0.1));
	}

	// Token: 0x060036C0 RID: 14016 RVA: 0x0016DB38 File Offset: 0x0016BD38
	private static double smethod_5(GClass989.Class94 class94_0)
	{
		GClass1129 gclass1129_ = class94_0.gclass1129_0;
		if (class94_0.method_0(GEnum148.Flashlight) && gclass1129_.nullable_0 != null)
		{
			double num = 25.0 * GClass1147.smethod_11(gclass1129_.nullable_0.Value, 2);
			int totalHits = class94_0.TotalHits;
			if (class94_0.double_1 > 0.0 && totalHits > 0)
			{
				num *= 0.97 * GClass1147.smethod_10(1.0 - GClass1147.smethod_10(class94_0.double_1 / (double)totalHits, 0.775), GClass1147.smethod_10(class94_0.double_1, 0.875));
			}
			double num2 = (gclass1129_.int_0 <= 0) ? 1.0 : Math.Min(GClass1147.smethod_10((double)class94_0.int_0, 0.8) / GClass1147.smethod_10((double)gclass1129_.int_0, 0.8), 1.0);
			num *= num2;
			return num * (0.5 + class94_0.double_0 / 2.0);
		}
		return 0.0;
	}

	// Token: 0x060036C1 RID: 14017 RVA: 0x0016DC64 File Offset: 0x0016BE64
	private static double smethod_6(GClass989.Class94 class94_0)
	{
		double num = GClass1156.smethod_0(class94_0.gclass1129_0.double_5);
		if (class94_0.double_1 > 0.0)
		{
			num *= GClass989.smethod_17(class94_0.double_1 + class94_0.double_3, class94_0.gclass1129_0.double_9);
		}
		return num * GClass1147.smethod_11(class94_0.double_0, 3);
	}

	// Token: 0x060036C2 RID: 14018 RVA: 0x0016DCC4 File Offset: 0x0016BEC4
	private static double smethod_7(GClass989.Class94 class94_0)
	{
		GClass1129 gclass1129_ = class94_0.gclass1129_0;
		int int_ = class94_0.gstruct120_0.int_3;
		if (gclass1129_.int_3 <= 0)
		{
			return (double)int_;
		}
		double num = (double)int_;
		double num2 = 0.04 + 0.06 * GClass1147.smethod_11(Math.Min(gclass1129_.double_10, 1.0), 2);
		double num3 = (double)gclass1129_.int_0 - Math.Min(4.0 + num2 * (double)gclass1129_.int_3, (double)gclass1129_.int_3);
		if ((double)class94_0.int_0 < num3)
		{
			num = num3 / Math.Max(1.0, (double)class94_0.int_0);
		}
		num = Math.Min(num, (double)class94_0.TotalImperfectHits);
		int num4 = Math.Min(gclass1129_.int_3, (gclass1129_.int_0 - class94_0.int_0) / 2);
		if (num - (double)int_ > (double)num4)
		{
			num = (double)(int_ + num4);
		}
		return num;
	}

	// Token: 0x060036C3 RID: 14019 RVA: 0x0016DDAC File Offset: 0x0016BFAC
	private static double smethod_8(GClass989.Class94 class94_0)
	{
		GClass1129 gclass1129_ = class94_0.gclass1129_0;
		if (gclass1129_.int_0 == 0 || class94_0.gstruct120_0.long_0 <= 0L)
		{
			return 0.0;
		}
		double double_ = gclass1129_.double_13 * GClass989.smethod_12(class94_0);
		double double_2 = GClass989.smethod_10(gclass1129_);
		double num = GClass989.smethod_11(class94_0);
		double num2 = GClass989.smethod_9(class94_0, (double)class94_0.gstruct120_0.int_4, double_2, double_);
		double num3 = (double)class94_0.gstruct120_0.long_0 - num2;
		if (num3 <= 0.0)
		{
			return num;
		}
		double double_3 = (double)(gclass1129_.int_0 - class94_0.gstruct120_0.int_4);
		return Math.Min(Math.Max(GClass989.smethod_9(class94_0, double_3, double_2, double_) / num3, 1.0), num);
	}

	// Token: 0x060036C4 RID: 14020 RVA: 0x0016DE78 File Offset: 0x0016C078
	private static double smethod_9(GClass989.Class94 class94_0, double double_3, double double_4, double double_5)
	{
		double num = double_3 / double_4 - 1.0;
		double num2 = ((double_4 > 0.0) ? ((2.0 * (double_4 - 1.0) + (num - 1.0) * double_4) * num / 2.0) : 0.0) * (class94_0.double_0 * 300.0 / 25.0 * double_5);
		double num3 = (double)(class94_0.TotalHits - class94_0.gstruct120_0.int_3) * double_3 / (double)class94_0.gclass1129_0.int_0;
		double num4 = (300.0 + class94_0.gclass1129_0.double_12) * class94_0.double_0 * num3;
		return num2 + num4;
	}

	// Token: 0x060036C5 RID: 14021 RVA: 0x0016DF3C File Offset: 0x0016C13C
	private static double smethod_10(GClass1129 gclass1129_0)
	{
		double num = gclass1129_0.double_14;
		num /= 12.0 * gclass1129_0.double_13;
		return ((double)gclass1129_0.int_0 - 2.0) * (double)gclass1129_0.int_0 / Math.Max((double)gclass1129_0.int_0 + 2.0 * (num - 1.0), 1.0);
	}

	// Token: 0x060036C6 RID: 14022 RVA: 0x0016DFA8 File Offset: 0x0016C1A8
	private static double smethod_11(GClass989.Class94 class94_0)
	{
		GClass1129 gclass1129_ = class94_0.gclass1129_0;
		int int_ = class94_0.gstruct120_0.int_3;
		if (gclass1129_.int_3 <= 0)
		{
			return (double)int_;
		}
		double num = 0.0;
		double num2 = 0.04 + 0.06 * GClass1147.smethod_11(Math.Min(gclass1129_.double_10, 1.0), 2);
		double num3 = (double)gclass1129_.int_0 - Math.Min(4.0 + num2 * (double)gclass1129_.int_3, (double)gclass1129_.int_3);
		if ((double)class94_0.gstruct120_0.int_4 < num3)
		{
			num = GClass1147.smethod_10(num3 / Math.Max(1.0, (double)class94_0.gstruct120_0.int_4), 2.5);
		}
		num = Math.Min(num, (double)class94_0.TotalImperfectHits);
		int num4 = Math.Min(gclass1129_.int_3, (gclass1129_.int_0 - class94_0.gstruct120_0.int_4) / 2);
		if (num - (double)int_ > (double)num4)
		{
			num = (double)(int_ + num4);
		}
		return num;
	}

	// Token: 0x060036C7 RID: 14023 RVA: 0x0016E0B4 File Offset: 0x0016C2B4
	private static double smethod_12(GClass989.Class94 class94_0)
	{
		if (!class94_0.method_0(GEnum148.Relax2) && ((!class94_0.bool_0 && !class94_0.method_0(GEnum148.Relax)) || class94_0.gstruct120_0.bool_1))
		{
			double num = 1.0;
			if (class94_0.method_0(GEnum148.NoFail))
			{
				num *= (class94_0.bool_1 ? 1.0 : 0.5);
			}
			if (class94_0.method_0(GEnum148.Easy))
			{
				num *= 0.5;
			}
			if (class94_0.method_0(GEnum148.HalfTime))
			{
				num *= 0.3;
			}
			if (class94_0.method_0(GEnum148.Hidden))
			{
				num *= 1.06;
			}
			if (class94_0.method_0(GEnum148.HardRock))
			{
				num *= (class94_0.bool_1 ? 1.1 : 1.06);
			}
			if (class94_0.method_0(GEnum148.DoubleTime))
			{
				num *= (class94_0.bool_1 ? 1.2 : 1.12);
			}
			if (class94_0.method_0(GEnum148.Flashlight))
			{
				num *= 1.12;
			}
			if (class94_0.method_0(GEnum148.SpunOut))
			{
				num *= 0.9;
			}
			return num;
		}
		return 0.0;
	}

	// Token: 0x060036C8 RID: 14024 RVA: 0x0016E1FC File Offset: 0x0016C3FC
	private static double smethod_13(GClass989.Class94 class94_0, double double_3)
	{
		int num = class94_0.gstruct120_0.int_1 + class94_0.gstruct120_0.int_2;
		if (num != 0 && class94_0.gclass1129_0.int_0 > 0)
		{
			double num2 = 1.0 - (double)class94_0.int_0 / (double)class94_0.gclass1129_0.int_0;
			double num3 = Math.Min((double)num, class94_0.double_1 * double_3);
			double num4 = ((double)num - num3 + 4.5) / ((double)num + 4.0);
			num3 *= GClass1147.smethod_7(class94_0.double_1, 1.0, 2.0);
			return num3 * num4 * GClass1147.smethod_2(num2, 0.33, 15.0, 1.0);
		}
		return 0.0;
	}

	// Token: 0x060036C9 RID: 14025 RVA: 0x0016E2D4 File Offset: 0x0016C4D4
	private static double? smethod_14(GClass989.Class94 class94_0)
	{
		if (class94_0.TotalSuccessfulHits == 0)
		{
			return null;
		}
		double num = class94_0.gclass1129_0.double_4;
		num += ((double)class94_0.TotalHits - class94_0.gclass1129_0.double_4) * 0.1;
		double num2 = Math.Min((double)class94_0.gstruct120_0.int_3, num);
		double num3 = Math.Min((double)class94_0.gstruct120_0.int_2, num - num2);
		double num4 = Math.Min((double)class94_0.gstruct120_0.int_1, num - num2 - num3);
		double double_ = Math.Max(0.0, num - num2 - num3 - num4);
		return GClass989.smethod_15(class94_0, double_, num4, num3);
	}

	// Token: 0x060036CA RID: 14026 RVA: 0x0016E380 File Offset: 0x0016C580
	private static double? smethod_15(GClass989.Class94 class94_0, double double_3, double double_4, double double_5)
	{
		if (double_3 + double_4 + double_5 <= 0.0)
		{
			return null;
		}
		double double_6 = class94_0.gclass1129_0.double_15;
		double double_7 = class94_0.gclass1129_0.double_16;
		double double_8 = class94_0.gclass1129_0.double_17;
		double num = Math.Max(1.0, double_3 + double_4);
		double num2 = double_3 / num;
		double num3 = Math.Min(num2, (num * num2 + 2.7059472155252142) / (num + 5.4118944310504284) - 2.32634787404 / (num + 5.4118944310504284) * Math.Sqrt(num * num2 * (1.0 - num2) + 1.3529736077626071));
		double num4;
		if (num3 > 0.01)
		{
			num4 = double_6 / (1.414213562373095 * GClass1147.smethod_15(num3));
			double num5 = Math.Sqrt(0.6366197723675814) * double_7 * Math.Exp(-0.5 * GClass1147.smethod_11(double_7 / num4, 2)) / (num4 * GClass1147.smethod_14(double_7 / (1.414213562373095 * num4)));
			num4 *= Math.Sqrt(1.0 - num5);
		}
		else
		{
			num4 = double_7 / Math.Sqrt(3.0);
		}
		double num6 = (double_8 * double_8 + double_7 * double_8 + double_7 * double_7) / 3.0;
		return new double?(Math.Sqrt(((double_3 + double_4) * GClass1147.smethod_11(num4, 2) + double_5 * num6) / (double_3 + double_4 + double_5)));
	}

	// Token: 0x060036CB RID: 14027 RVA: 0x0016E504 File Offset: 0x0016C704
	private static double smethod_16(GClass989.Class94 class94_0)
	{
		if (class94_0.nullable_0 == null)
		{
			return 0.0;
		}
		double num = GClass1156.smethod_0(class94_0.gclass1129_0.double_3);
		double num2 = 100.0 + 220.0 * GClass1147.smethod_10(22.0 / class94_0.nullable_0.Value, 6.5);
		if (num <= num2)
		{
			return 1.0;
		}
		double num3 = 50.0 * (Math.Log((num - num2) / 50.0 + 1.0) + num2 / 50.0);
		double num4 = 1.0 - GClass1147.smethod_9(class94_0.nullable_0.Value, 22.0, 27.0);
		num3 += (num - num3) * num4;
		return num3 / num;
	}

	// Token: 0x060036CC RID: 14028 RVA: 0x00028348 File Offset: 0x00026548
	private static double smethod_17(double double_3, double double_4)
	{
		return 0.93 / (double_3 / (4.0 * Math.Log(Math.Max(1.0, double_4))) + 1.0);
	}

	// Token: 0x060036CD RID: 14029 RVA: 0x0002837E File Offset: 0x0002657E
	private static double smethod_18(double double_3, double double_4, double double_5)
	{
		return Math.Max(double_4, Math.Min(double_5, double_3));
	}

	// Token: 0x040028C3 RID: 10435
	private const double double_0 = 1.12;

	// Token: 0x040028C4 RID: 10436
	private const double double_1 = 1.1;

	// Token: 0x040028C5 RID: 10437
	private const double double_2 = 1.414213562373095;

	// Token: 0x02000743 RID: 1859
	[Attribute2]
	public struct GStruct120
	{
		// Token: 0x040028C6 RID: 10438
		public GEnum148 genum148_0;

		// Token: 0x040028C7 RID: 10439
		public int int_0;

		// Token: 0x040028C8 RID: 10440
		public int int_1;

		// Token: 0x040028C9 RID: 10441
		public int int_2;

		// Token: 0x040028CA RID: 10442
		public int int_3;

		// Token: 0x040028CB RID: 10443
		public int int_4;

		// Token: 0x040028CC RID: 10444
		public long long_0;

		// Token: 0x040028CD RID: 10445
		public bool bool_0;

		// Token: 0x040028CE RID: 10446
		public bool bool_1;
	}

	// Token: 0x02000744 RID: 1860
	[Attribute2]
	private sealed class Class94
	{
		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060036CE RID: 14030 RVA: 0x0002838D File Offset: 0x0002658D
		public int TotalHits
		{
			get
			{
				return this.gstruct120_0.int_0 + this.gstruct120_0.int_1 + this.gstruct120_0.int_2 + this.gstruct120_0.int_3;
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060036CF RID: 14031 RVA: 0x000283BE File Offset: 0x000265BE
		public int TotalSuccessfulHits
		{
			get
			{
				return this.gstruct120_0.int_0 + this.gstruct120_0.int_1 + this.gstruct120_0.int_2;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x060036D0 RID: 14032 RVA: 0x000283E3 File Offset: 0x000265E3
		public int TotalImperfectHits
		{
			get
			{
				return this.gstruct120_0.int_1 + this.gstruct120_0.int_2 + this.gstruct120_0.int_3;
			}
		}

		// Token: 0x060036D1 RID: 14033 RVA: 0x00028408 File Offset: 0x00026608
		public bool method_0(GEnum148 genum148_0)
		{
			return (this.gstruct120_0.genum148_0 & genum148_0) > GEnum148.None;
		}

		// Token: 0x040028CF RID: 10447
		public GClass1129 gclass1129_0;

		// Token: 0x040028D0 RID: 10448
		public GClass989.GStruct120 gstruct120_0;

		// Token: 0x040028D1 RID: 10449
		public bool bool_0;

		// Token: 0x040028D2 RID: 10450
		public bool bool_1;

		// Token: 0x040028D3 RID: 10451
		public double double_0;

		// Token: 0x040028D4 RID: 10452
		public int int_0;

		// Token: 0x040028D5 RID: 10453
		public double double_1;

		// Token: 0x040028D6 RID: 10454
		public double double_2;

		// Token: 0x040028D7 RID: 10455
		public double? nullable_0;

		// Token: 0x040028D8 RID: 10456
		public double double_3;

		// Token: 0x040028D9 RID: 10457
		public double double_4;
	}
}
