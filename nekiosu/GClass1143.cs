using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x02000741 RID: 1857
[Attribute2]
public sealed class GClass1143 : GClass1142
{
	// Token: 0x06003693 RID: 13971 RVA: 0x0016CB48 File Offset: 0x0016AD48
	public GClass1143(GClass1056 gclass1056_2, GClass1056 gclass1056_3, double double_16, double double_17, float float_1, int int_1, int int_2, List<GClass1142> list_1) : base(gclass1056_2, gclass1056_3, double_16, list_1, int_2, 0.0)
	{
		this.method_31(float_1);
		this.double_4 = Math.Max(this.double_0, 25.0);
		GClass1142 gclass = base.method_0(0);
		this.method_3((gclass != null) ? Math.Max(this.double_1 - gclass.double_2, 25.0) : this.double_4);
		this.method_5((double)int_1);
		if (this.gclass1056_0 is GClass1062)
		{
			double_17 = 0.0;
		}
		double num = double_17 / double_16;
		this.method_27(2.0 * num);
		this.method_37();
		this.method_36(double_16);
	}

	// Token: 0x06003694 RID: 13972 RVA: 0x000281EF File Offset: 0x000263EF
	public double method_2()
	{
		return this.double_5;
	}

	// Token: 0x06003695 RID: 13973 RVA: 0x000281F7 File Offset: 0x000263F7
	private void method_3(double double_16)
	{
		this.double_5 = double_16;
	}

	// Token: 0x06003696 RID: 13974 RVA: 0x00028200 File Offset: 0x00026400
	private double method_4()
	{
		return this.double_6;
	}

	// Token: 0x06003697 RID: 13975 RVA: 0x00028208 File Offset: 0x00026408
	private void method_5(double double_16)
	{
		this.double_6 = double_16;
	}

	// Token: 0x06003698 RID: 13976 RVA: 0x00028211 File Offset: 0x00026411
	public double method_6()
	{
		return this.method_4() / this.double_3;
	}

	// Token: 0x06003699 RID: 13977 RVA: 0x00028220 File Offset: 0x00026420
	public double method_7()
	{
		return this.double_7;
	}

	// Token: 0x0600369A RID: 13978 RVA: 0x00028228 File Offset: 0x00026428
	private void method_8(double double_16)
	{
		this.double_7 = double_16;
	}

	// Token: 0x0600369B RID: 13979 RVA: 0x00028231 File Offset: 0x00026431
	public double method_9()
	{
		return this.double_8;
	}

	// Token: 0x0600369C RID: 13980 RVA: 0x00028239 File Offset: 0x00026439
	private void method_10(double double_16)
	{
		this.double_8 = double_16;
	}

	// Token: 0x0600369D RID: 13981 RVA: 0x00028242 File Offset: 0x00026442
	private void method_11(double double_16)
	{
		this.double_9 = double_16;
	}

	// Token: 0x0600369E RID: 13982 RVA: 0x0002824B File Offset: 0x0002644B
	public double method_12()
	{
		return this.double_10;
	}

	// Token: 0x0600369F RID: 13983 RVA: 0x00028253 File Offset: 0x00026453
	private void method_13(double double_16)
	{
		this.double_10 = double_16;
	}

	// Token: 0x060036A0 RID: 13984 RVA: 0x0002825C File Offset: 0x0002645C
	public double method_14()
	{
		return this.double_11;
	}

	// Token: 0x060036A1 RID: 13985 RVA: 0x00028264 File Offset: 0x00026464
	private void method_15(double double_16)
	{
		this.double_11 = double_16;
	}

	// Token: 0x060036A2 RID: 13986 RVA: 0x0002826D File Offset: 0x0002646D
	public double method_16()
	{
		return this.double_12;
	}

	// Token: 0x060036A3 RID: 13987 RVA: 0x00028275 File Offset: 0x00026475
	private void method_17(double double_16)
	{
		this.double_12 = double_16;
	}

	// Token: 0x060036A4 RID: 13988 RVA: 0x0002827E File Offset: 0x0002647E
	public GStruct84? method_18()
	{
		return this.nullable_0;
	}

	// Token: 0x060036A5 RID: 13989 RVA: 0x00028286 File Offset: 0x00026486
	private void method_19(GStruct84? nullable_3)
	{
		this.nullable_0 = nullable_3;
	}

	// Token: 0x060036A6 RID: 13990 RVA: 0x0002828F File Offset: 0x0002648F
	public double method_20()
	{
		return this.double_13;
	}

	// Token: 0x060036A7 RID: 13991 RVA: 0x00028297 File Offset: 0x00026497
	private void method_21(double double_16)
	{
		this.double_13 = double_16;
	}

	// Token: 0x060036A8 RID: 13992 RVA: 0x000282A0 File Offset: 0x000264A0
	public double method_22()
	{
		return this.double_14;
	}

	// Token: 0x060036A9 RID: 13993 RVA: 0x000282A8 File Offset: 0x000264A8
	private void method_23(double double_16)
	{
		this.double_14 = double_16;
	}

	// Token: 0x060036AA RID: 13994 RVA: 0x000282B1 File Offset: 0x000264B1
	public double? method_24()
	{
		return this.nullable_1;
	}

	// Token: 0x060036AB RID: 13995 RVA: 0x000282B9 File Offset: 0x000264B9
	private void method_25(double? nullable_3)
	{
		this.nullable_1 = nullable_3;
	}

	// Token: 0x060036AC RID: 13996 RVA: 0x000282C2 File Offset: 0x000264C2
	public double method_26()
	{
		return this.double_15;
	}

	// Token: 0x060036AD RID: 13997 RVA: 0x000282CA File Offset: 0x000264CA
	private void method_27(double double_16)
	{
		this.double_15 = double_16;
	}

	// Token: 0x060036AE RID: 13998 RVA: 0x000282D3 File Offset: 0x000264D3
	public double? method_28()
	{
		return this.nullable_2;
	}

	// Token: 0x060036AF RID: 13999 RVA: 0x000282DB File Offset: 0x000264DB
	private void method_29(double? nullable_3)
	{
		this.nullable_2 = nullable_3;
	}

	// Token: 0x060036B0 RID: 14000 RVA: 0x000282E4 File Offset: 0x000264E4
	public float method_30()
	{
		return this.float_0;
	}

	// Token: 0x060036B1 RID: 14001 RVA: 0x000282EC File Offset: 0x000264EC
	private void method_31(float float_1)
	{
		this.float_0 = float_1;
	}

	// Token: 0x060036B2 RID: 14002 RVA: 0x000282F5 File Offset: 0x000264F5
	public double method_32()
	{
		return Math.Max(1.0, 1.0 + (double)((30f - this.method_30()) / 70f));
	}

	// Token: 0x060036B3 RID: 14003 RVA: 0x00028322 File Offset: 0x00026522
	public double method_33()
	{
		return (79.5 - this.method_26() / 2.0) / 6.0;
	}

	// Token: 0x060036B4 RID: 14004 RVA: 0x0016CC08 File Offset: 0x0016AE08
	public double method_34(double double_16, bool bool_0)
	{
		if (double_16 > (double)this.gclass1056_0.int_0)
		{
			return 0.0;
		}
		double num = (double)this.gclass1056_0.int_0 - this.method_4();
		double num2 = 400.0 * Math.Min(1.0, this.method_4() / 450.0);
		if (bool_0)
		{
			double num3 = (double)this.gclass1056_0.int_0 - this.method_4() + num2;
			double num4 = this.method_4() * 0.3;
			return Math.Min(GClass1614.smethod_19((double_16 - num) / num2, 0.0, 1.0), 1.0 - GClass1614.smethod_19((double_16 - num3) / num4, 0.0, 1.0));
		}
		return GClass1614.smethod_19((double_16 - num) / num2, 0.0, 1.0);
	}

	// Token: 0x060036B5 RID: 14005 RVA: 0x0016CCFC File Offset: 0x0016AEFC
	public double method_35(GClass1143 gclass1143_0)
	{
		if (gclass1143_0 == null)
		{
			return 0.0;
		}
		double num = Math.Max(1.0, this.double_0);
		double val = Math.Abs(Math.Max(1.0, gclass1143_0.double_0) - num);
		double double_ = num / Math.Max(num, val);
		double num2 = GClass1147.smethod_11(Math.Min(1.0, num / this.method_26()), 5);
		double num3 = GClass1147.smethod_11(GClass1147.smethod_9(this.method_9(), 100.0, 50.0), 2);
		return 1.0 - GClass1147.smethod_10(double_, num3 * (1.0 - num2));
	}

	// Token: 0x060036B6 RID: 14006 RVA: 0x0016CDB4 File Offset: 0x0016AFB4
	private void method_36(double double_16)
	{
		GClass1058 gclass = this.gclass1056_0 as GClass1058;
		if (gclass != null)
		{
			this.method_15(this.method_20() * Math.Max(1.0, GClass1147.smethod_10((double)gclass.list_8.Count, 0.3)));
			this.method_17(Math.Max(this.method_22() / double_16, 25.0));
		}
		this.method_13(this.double_4);
		if (!(this.gclass1056_0 is GClass1062) && !(this.gclass1056_1 is GClass1062))
		{
			float num = 50f / this.method_30();
			GClass1143 gclass2 = base.method_0(0) as GClass1143;
			GClass1143 gclass3 = base.method_0(1) as GClass1143;
			GStruct84 gstruct84_ = (gclass2 != null) ? this.method_40(gclass2) : this.gclass1056_1.gstruct84_0;
			this.method_8((double)((this.gclass1056_1.gstruct84_0 - this.gclass1056_0.gstruct84_0).Length() * num));
			this.method_10((double)((this.gclass1056_0.gstruct84_0 - gstruct84_).Length() * num));
			this.method_11(this.method_9());
			GClass1058 gclass4 = this.gclass1056_1 as GClass1058;
			if (gclass4 != null && gclass2 != null)
			{
				double num2 = Math.Max(gclass2.method_22() / double_16, 25.0);
				this.method_13(Math.Max(this.double_4 - num2, 25.0));
				float num3 = GStruct84.Subtract(gclass4.method_22().OfType<GClass1109>().Single<GClass1109>().GetPosition(), this.gclass1056_0.gstruct84_0).Length() * num;
				this.method_11(Math.Max(0.0, Math.Min(this.method_9() - 30.00000762939453, (double)(num3 - 120.00001f))));
			}
			if (gclass3 != null && !(gclass3.gclass1056_0 is GClass1062))
			{
				GClass1057 gclass5 = ((gclass2 != null) ? gclass2.gclass1056_0 : null) as GClass1057;
				if (gclass5 != null && gclass2.method_14() > 0.0)
				{
					gstruct84_ = gclass5.gstruct84_0;
				}
				GStruct84 gstruct = this.method_40(gclass3);
				double val = this.method_39(this.gclass1056_0.gstruct84_0, gstruct84_, gstruct);
				double val2 = this.method_38(gclass2, gstruct);
				GStruct84 gstruct2 = this.gclass1056_0.gstruct84_0 - gstruct84_;
				this.method_29(new double?(Math.Atan2((double)Math.Abs(gstruct2.Y), (double)Math.Abs(gstruct2.X))));
				this.method_25(new double?(Math.Min(val, val2)));
			}
			return;
		}
	}

	// Token: 0x060036B7 RID: 14007 RVA: 0x0016D064 File Offset: 0x0016B264
	private void method_37()
	{
		GClass1058 gclass = this.gclass1056_0 as GClass1058;
		if (gclass != null && this.method_18() == null)
		{
			double num = Math.Max((double)(gclass.int_0 + gclass.GetDuration()) + -36.0, (double)gclass.int_0 + (double)gclass.GetDuration() / 2.0);
			List<GClass1105> list = gclass.method_22().ToList<GClass1105>();
			GClass1110 gclass2 = gclass.method_22().OfType<GClass1110>().LastOrDefault<GClass1110>();
			if (gclass2 != null && gclass2.GetTime() > num)
			{
				num = gclass2.GetTime();
				List<GClass1105> list2 = list.ToList<GClass1105>();
				list2.Remove(gclass2);
				list2.Add(gclass2);
				list = list2;
			}
			this.method_23(num - (double)gclass.int_0);
			int num2 = gclass.GetDuration() / gclass.method_20();
			double num3 = this.method_22() / (double)num2;
			num3 = ((num3 % 2.0 < 1.0) ? (num3 % 1.0) : (1.0 - num3 % 1.0));
			this.method_19(new GStruct84?(gclass.gstruct84_0 + gclass.method_26(num3)));
			GStruct84 gstruct = gclass.gstruct84_0;
			double num4 = (double)(50f / this.method_30());
			for (int i = 1; i < list.Count; i++)
			{
				GClass1106 gclass3 = (GClass1106)list[i];
				GStruct84 gstruct84_ = GStruct84.Subtract(gclass3.GetPosition(), gstruct);
				double num5 = num4 * (double)gstruct84_.Length();
				double num6 = 90.0;
				if (i == list.Count - 1)
				{
					GStruct84 gstruct2 = GStruct84.Subtract(this.method_18().Value, gstruct);
					if (gstruct2.Length() < gstruct84_.Length())
					{
						gstruct84_ = gstruct2;
					}
					num5 = num4 * (double)gstruct84_.Length();
				}
				else if (gclass3 is GClass1108)
				{
					num6 = 50.0;
				}
				if (num5 > num6)
				{
					gstruct = GStruct84.Add(gstruct, GStruct84.Multiply(gstruct84_, (float)((num5 - num6) / num5)));
					num5 *= (num5 - num6) / num5;
					this.method_21(this.method_20() + (double)((float)num5));
				}
				if (i == list.Count - 1)
				{
					this.method_19(new GStruct84?(gstruct));
				}
			}
			return;
		}
	}

	// Token: 0x060036B8 RID: 14008 RVA: 0x0016D2B4 File Offset: 0x0016B4B4
	private double method_38(GClass1143 gclass1143_0, GStruct84 gstruct84_0)
	{
		GStruct84 gstruct84_ = this.method_40(gclass1143_0);
		GClass1058 gclass = gclass1143_0.gclass1056_0 as GClass1058;
		if (gclass != null && gclass1143_0.method_14() > 0.0)
		{
			gstruct84_0 = ((GClass1106)gclass.method_22()[gclass.method_22().Count - 2]).GetPosition();
		}
		return this.method_39(this.gclass1056_0.gstruct84_0, gstruct84_, gstruct84_0);
	}

	// Token: 0x060036B9 RID: 14009 RVA: 0x0016D320 File Offset: 0x0016B520
	private double method_39(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct84 gstruct84_2)
	{
		GStruct84 gstruct = gstruct84_2 - gstruct84_1;
		GStruct84 gstruct2 = gstruct84_0 - gstruct84_1;
		float num = GStruct84.Dot(gstruct, gstruct2);
		return Math.Abs(Math.Atan2((double)(gstruct.X * gstruct2.Y - gstruct.Y * gstruct2.X), (double)num));
	}

	// Token: 0x060036BA RID: 14010 RVA: 0x0016D370 File Offset: 0x0016B570
	private GStruct84 method_40(GClass1143 gclass1143_0)
	{
		GStruct84? gstruct = gclass1143_0.method_18();
		if (gstruct == null)
		{
			return gclass1143_0.gclass1056_0.gstruct84_0;
		}
		return gstruct.GetValueOrDefault();
	}

	// Token: 0x040028B3 RID: 10419
	public readonly double double_4;

	// Token: 0x040028B4 RID: 10420
	private double double_5;

	// Token: 0x040028B5 RID: 10421
	private double double_6;

	// Token: 0x040028B6 RID: 10422
	private double double_7;

	// Token: 0x040028B7 RID: 10423
	private double double_8;

	// Token: 0x040028B8 RID: 10424
	private double double_9;

	// Token: 0x040028B9 RID: 10425
	private double double_10;

	// Token: 0x040028BA RID: 10426
	private double double_11;

	// Token: 0x040028BB RID: 10427
	private double double_12;

	// Token: 0x040028BC RID: 10428
	private GStruct84? nullable_0;

	// Token: 0x040028BD RID: 10429
	private double double_13;

	// Token: 0x040028BE RID: 10430
	private double double_14;

	// Token: 0x040028BF RID: 10431
	private double? nullable_1;

	// Token: 0x040028C0 RID: 10432
	private double double_15;

	// Token: 0x040028C1 RID: 10433
	private double? nullable_2;

	// Token: 0x040028C2 RID: 10434
	private float float_0;
}
