using System;

// Token: 0x02000AA7 RID: 2727
public sealed class GClass1387
{
	// Token: 0x06004BAC RID: 19372 RVA: 0x00034D0C File Offset: 0x00032F0C
	internal GClass1387(GClass1433 gclass1433_1)
	{
		this.gclass1433_0 = gclass1433_1;
		this.float_2 = 1f;
		this.method_1((float)gclass1433_1.int_0 * 0.8f);
		this.method_3((float)gclass1433_1.int_1 * 0.8f);
	}

	// Token: 0x06004BAD RID: 19373 RVA: 0x00034D4C File Offset: 0x00032F4C
	internal float method_0()
	{
		return this.float_0;
	}

	// Token: 0x06004BAE RID: 19374 RVA: 0x00034D54 File Offset: 0x00032F54
	internal void method_1(float float_3)
	{
		this.float_0 = float_3;
	}

	// Token: 0x06004BAF RID: 19375 RVA: 0x00034D5D File Offset: 0x00032F5D
	internal float method_2()
	{
		return this.float_1;
	}

	// Token: 0x06004BB0 RID: 19376 RVA: 0x00034D65 File Offset: 0x00032F65
	internal void method_3(float float_3)
	{
		this.float_1 = float_3;
	}

	// Token: 0x06004BB1 RID: 19377 RVA: 0x00034D6E File Offset: 0x00032F6E
	internal GStruct84 method_4()
	{
		return this.gstruct84_0;
	}

	// Token: 0x06004BB2 RID: 19378 RVA: 0x00034D76 File Offset: 0x00032F76
	private void method_5(GStruct84 gstruct84_2)
	{
		this.gstruct84_0 = gstruct84_2;
	}

	// Token: 0x06004BB3 RID: 19379 RVA: 0x00034D7F File Offset: 0x00032F7F
	internal GStruct84 method_6()
	{
		return this.gstruct84_1;
	}

	// Token: 0x06004BB4 RID: 19380 RVA: 0x00034D87 File Offset: 0x00032F87
	private void method_7(GStruct84 gstruct84_2)
	{
		this.gstruct84_1 = gstruct84_2;
	}

	// Token: 0x06004BB5 RID: 19381 RVA: 0x00034D90 File Offset: 0x00032F90
	internal float method_8()
	{
		return this.method_2() / 384f;
	}

	// Token: 0x06004BB6 RID: 19382 RVA: 0x00034D9E File Offset: 0x00032F9E
	internal float method_9()
	{
		return this.method_2() / 384f / this.gclass1433_0.method_2();
	}

	// Token: 0x06004BB7 RID: 19383 RVA: 0x00034DB8 File Offset: 0x00032FB8
	private float method_10()
	{
		return 1f / (this.float_2 * this.float_2 * 640f * 480f);
	}

	// Token: 0x06004BB8 RID: 19384 RVA: 0x001E8ECC File Offset: 0x001E70CC
	internal void method_11(float float_3, bool bool_1)
	{
		if (this.float_2 != float_3 || bool_1)
		{
			bool flag = GClass1187.genum113_1 != GEnum113.Edit && GClass567.smethod_0() == GEnum149.Osu;
			this.float_2 = float_3;
			this.bool_0 = flag;
			this.method_1(512f * this.gclass1433_0.method_2() * float_3);
			this.method_3(384f * this.gclass1433_0.method_2() * float_3);
			float num = flag ? (-16f * this.gclass1433_0.method_2()) : 0f;
			this.method_5(new GStruct84(((float)this.gclass1433_0.int_0 - this.method_0()) / 2f, ((float)this.gclass1433_0.int_1 - this.method_2()) / 4f * 3f + num));
			this.method_7(new GStruct84(0f, ((float)this.gclass1433_0.int_1 - this.method_2()) / 4f * 3f + num));
			GClass1095.smethod_2(true);
		}
	}

	// Token: 0x06004BB9 RID: 19385 RVA: 0x00034DD9 File Offset: 0x00032FD9
	internal float method_12(float float_3)
	{
		return (float_3 - this.method_6().X) / this.method_8();
	}

	// Token: 0x06004BBA RID: 19386 RVA: 0x00034DEF File Offset: 0x00032FEF
	internal GStruct84 method_13(GStruct84 gstruct84_2)
	{
		return (gstruct84_2 - this.method_4()) / this.method_8();
	}

	// Token: 0x06004BBB RID: 19387 RVA: 0x00034E08 File Offset: 0x00033008
	internal float method_14(float float_3)
	{
		return float_3 * this.method_8() + this.method_4().X;
	}

	// Token: 0x06004BBC RID: 19388 RVA: 0x00034E1E File Offset: 0x0003301E
	internal float method_15(float float_3)
	{
		return float_3 * this.method_8() + this.method_4().Y;
	}

	// Token: 0x06004BBD RID: 19389 RVA: 0x00034E34 File Offset: 0x00033034
	internal GStruct84 method_16(GStruct84 gstruct84_2)
	{
		this.method_17(ref gstruct84_2);
		return gstruct84_2;
	}

	// Token: 0x06004BBE RID: 19390 RVA: 0x00034E3F File Offset: 0x0003303F
	internal void method_17(ref GStruct84 gstruct84_2)
	{
		GStruct84.Multiply(ref gstruct84_2, this.method_8(), out gstruct84_2);
		gstruct84_2 = GStruct84.Add(gstruct84_2, this.method_4());
	}

	// Token: 0x06004BBF RID: 19391 RVA: 0x00034E65 File Offset: 0x00033065
	internal void method_18(ref GStruct84 gstruct84_2)
	{
		GStruct84.Multiply(ref gstruct84_2, this.method_8(), out gstruct84_2);
		gstruct84_2 = GStruct84.Add(gstruct84_2, this.method_6());
	}

	// Token: 0x06004BC0 RID: 19392 RVA: 0x00034E8B File Offset: 0x0003308B
	internal void method_19(ref GClass1612 gclass1612_0)
	{
		this.method_17(ref gclass1612_0.gstruct84_0);
		this.method_17(ref gclass1612_0.gstruct84_1);
	}

	// Token: 0x06004BC1 RID: 19393 RVA: 0x00034EA7 File Offset: 0x000330A7
	internal GClass1612 method_20(GClass1612 gclass1612_0)
	{
		return new GClass1612(this.method_16(gclass1612_0.gstruct84_0), this.method_16(gclass1612_0.gstruct84_1));
	}

	// Token: 0x06004BC2 RID: 19394 RVA: 0x001E8FD8 File Offset: 0x001E71D8
	internal bool method_21(GStruct84 gstruct84_2)
	{
		return this.method_26().Contains(new GStruct82((int)gstruct84_2.X, (int)gstruct84_2.Y));
	}

	// Token: 0x06004BC3 RID: 19395 RVA: 0x001E9008 File Offset: 0x001E7208
	internal bool method_22(GStruct84 gstruct84_2)
	{
		return this.method_25().Contains(new GStruct82((int)gstruct84_2.X, (int)gstruct84_2.Y));
	}

	// Token: 0x06004BC4 RID: 19396 RVA: 0x00034EC6 File Offset: 0x000330C6
	internal bool method_23(GStruct84 gstruct84_2)
	{
		return gstruct84_2.X >= 0f && gstruct84_2.X <= 512f && gstruct84_2.Y >= 0f && gstruct84_2.Y <= 384f;
	}

	// Token: 0x06004BC5 RID: 19397 RVA: 0x00034F01 File Offset: 0x00033101
	internal void method_24(float float_3, float float_4)
	{
		this.method_5(new GStruct84(this.method_4().X + float_3, this.method_4().Y + float_4));
	}

	// Token: 0x06004BC6 RID: 19398 RVA: 0x00034F28 File Offset: 0x00033128
	internal GStruct83 method_25()
	{
		return new GStruct83(0, 0, 513, 385);
	}

	// Token: 0x06004BC7 RID: 19399 RVA: 0x00034F3B File Offset: 0x0003313B
	internal GStruct83 method_26()
	{
		return new GStruct83((int)this.method_4().X, (int)this.method_4().Y, (int)this.method_0(), (int)this.method_2());
	}

	// Token: 0x06004BC8 RID: 19400 RVA: 0x00034F68 File Offset: 0x00033168
	internal float method_27(int int_0)
	{
		return this.method_10() * (float)int_0;
	}

	// Token: 0x0400385D RID: 14429
	private float float_0;

	// Token: 0x0400385E RID: 14430
	private float float_1;

	// Token: 0x0400385F RID: 14431
	private GStruct84 gstruct84_0;

	// Token: 0x04003860 RID: 14432
	private GStruct84 gstruct84_1;

	// Token: 0x04003861 RID: 14433
	internal float float_2;

	// Token: 0x04003862 RID: 14434
	internal bool bool_0;

	// Token: 0x04003863 RID: 14435
	private GClass1433 gclass1433_0;
}
