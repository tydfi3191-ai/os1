using System;

// Token: 0x020005A5 RID: 1445
public sealed class GClass806
{
	// Token: 0x06002CEC RID: 11500 RVA: 0x000224BC File Offset: 0x000206BC
	internal GClass806(GClass572 gclass572_1, GClass1493 gclass1493_1 = null) : this(gclass572_1, (GEnum135)((gclass1493_1 != null) ? gclass1493_1.method_5() : GClass1486.gclass1493_7.method_5()))
	{
		this.gclass1493_0 = gclass1493_1;
	}

	// Token: 0x06002CED RID: 11501 RVA: 0x00117450 File Offset: 0x00115650
	internal GClass806(GClass572 gclass572_1, GEnum135 genum135_1)
	{
		this.gclass572_0 = gclass572_1;
		this.method_2(genum135_1, false);
	}

	// Token: 0x06002CEE RID: 11502 RVA: 0x000224E1 File Offset: 0x000206E1
	public GEnum135 method_0()
	{
		return this.genum135_0;
	}

	// Token: 0x06002CEF RID: 11503 RVA: 0x000224E9 File Offset: 0x000206E9
	protected void method_1(GEnum135 genum135_1)
	{
		this.genum135_0 = genum135_1;
	}

	// Token: 0x06002CF0 RID: 11504 RVA: 0x001174B4 File Offset: 0x001156B4
	internal void method_2(GEnum135 genum135_1, bool bool_1)
	{
		genum135_1 = GClass806.smethod_0(genum135_1);
		if (this.method_0() != genum135_1)
		{
			this.method_1(genum135_1);
			if (this.gclass1493_0 != null)
			{
				this.gclass1493_0.method_6((int)this.method_0());
			}
			if (bool_1)
			{
				GClass1233.smethod_1("Grid Size: " + genum135_1.ToString(), 1000, (GEnum197)0);
			}
			GClass1187.editorControl_0.method_6(genum135_1);
		}
	}

	// Token: 0x06002CF1 RID: 11505 RVA: 0x000224F2 File Offset: 0x000206F2
	internal int method_3(float float_0)
	{
		return (int)((GEnum135)Math.Round((double)(float_0 / (float)this.method_0())) * this.method_0());
	}

	// Token: 0x06002CF2 RID: 11506 RVA: 0x00117524 File Offset: 0x00115724
	internal void method_4()
	{
		if (this.method_0() >= (GEnum135)1 && this.bool_0)
		{
			float num = GClass1187.gclass1387_0.method_8() * (float)this.method_0();
			GStruct84 gstruct84_ = GClass1187.gclass1387_0.method_4();
			GClass1187.gclass1382_0.method_1();
			bool flag = false;
			for (float num2 = 0f; num2 <= GClass1187.gclass1387_0.method_0() + 1f; num2 += num)
			{
				if (!flag && num2 >= GClass1187.gclass1387_0.method_0() / 2f - 1f)
				{
					flag = true;
					GClass1187.gclass1382_0.method_2(new GStruct84(num2, 0f) + gstruct84_, this.gstruct88_1);
					GClass1187.gclass1382_0.method_2(new GStruct84(num2, GClass1187.gclass1387_0.method_2()) + gstruct84_, this.gstruct88_1);
				}
				else
				{
					GClass1187.gclass1382_0.method_2(new GStruct84(num2, 0f) + gstruct84_, this.gstruct88_0);
					GClass1187.gclass1382_0.method_2(new GStruct84(num2, GClass1187.gclass1387_0.method_2()) + gstruct84_, this.gstruct88_0);
				}
			}
			flag = false;
			for (float num3 = 0f; num3 <= GClass1187.gclass1387_0.method_2() + 1f; num3 += num)
			{
				if (!flag && num3 >= GClass1187.gclass1387_0.method_2() / 2f - 1f)
				{
					flag = true;
					GClass1187.gclass1382_0.method_2(new GStruct84(0f, num3) + gstruct84_, this.gstruct88_1);
					GClass1187.gclass1382_0.method_2(new GStruct84(GClass1187.gclass1387_0.method_0(), num3) + gstruct84_, this.gstruct88_1);
				}
				else
				{
					GClass1187.gclass1382_0.method_2(new GStruct84(0f, num3) + gstruct84_, this.gstruct88_0);
					GClass1187.gclass1382_0.method_2(new GStruct84(GClass1187.gclass1387_0.method_0(), num3) + gstruct84_, this.gstruct88_0);
				}
			}
			if (this.gclass572_0.genum134_0 == GEnum134.Design)
			{
				float num4 = (float)((int)((float)GClass1187.gclass1433_0.int_0 * GClass1187.gclass1387_0.method_9()));
				float num5 = (float)((int)((float)GClass1187.gclass1433_0.int_1 * GClass1187.gclass1387_0.method_9()));
				float num6 = ((float)GClass1187.gclass1433_0.int_0 - num4) / 2f + (float)GClass1187.gclass1433_0.method_3();
				float num7 = ((float)GClass1187.gclass1433_0.int_1 - num5) / 4f * 3f;
				num4 = 640f * GClass1187.gclass1387_0.method_8();
				num5 = 480f * GClass1187.gclass1387_0.method_8();
				GClass1187.gclass1382_0.method_2(new GStruct84(num6, num7), this.gstruct88_0);
				GClass1187.gclass1382_0.method_2(new GStruct84(num6 + num4, num7), this.gstruct88_0);
				GClass1187.gclass1382_0.method_2(new GStruct84(num6 + num4, num7), this.gstruct88_0);
				GClass1187.gclass1382_0.method_2(new GStruct84(num6 + num4, num7 + num5), this.gstruct88_0);
				GClass1187.gclass1382_0.method_2(new GStruct84(num6 + num4, num7 + num5), this.gstruct88_0);
				GClass1187.gclass1382_0.method_2(new GStruct84(num6, num7 + num5), this.gstruct88_0);
				GClass1187.gclass1382_0.method_2(new GStruct84(num6, num7 + num5), this.gstruct88_0);
				GClass1187.gclass1382_0.method_2(new GStruct84(num6, num7), this.gstruct88_0);
			}
			GClass1187.gclass1382_0.method_3();
			return;
		}
	}

	// Token: 0x06002CF3 RID: 11507 RVA: 0x0002250B File Offset: 0x0002070B
	internal static GEnum135 smethod_0(GEnum135 genum135_1)
	{
		return (GEnum135)GClass1614.smethod_17((int)genum135_1, 4, 32);
	}

	// Token: 0x06002CF4 RID: 11508 RVA: 0x001178B8 File Offset: 0x00115AB8
	internal static GEnum135 smethod_1(GEnum135 genum135_1)
	{
		GEnum135 genum = genum135_1 * (GEnum135)2;
		if (genum > GEnum135.Large)
		{
			return GEnum135.Tiny;
		}
		return genum;
	}

	// Token: 0x0400210F RID: 8463
	protected GStruct88 gstruct88_0 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 25);

	// Token: 0x04002110 RID: 8464
	protected GStruct88 gstruct88_1 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 75);

	// Token: 0x04002111 RID: 8465
	private GClass572 gclass572_0;

	// Token: 0x04002112 RID: 8466
	private GEnum135 genum135_0;

	// Token: 0x04002113 RID: 8467
	protected GClass1493 gclass1493_0;

	// Token: 0x04002114 RID: 8468
	internal bool bool_0 = true;
}
