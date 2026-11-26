using System;

// Token: 0x02000AA2 RID: 2722
public sealed class GClass1379 : GClass1378
{
	// Token: 0x06004B84 RID: 19332 RVA: 0x001E8178 File Offset: 0x001E6378
	internal GClass1379(GClass1405 gclass1405_1, GStruct84 gstruct84_1) : base(gclass1405_1, GEnum198.Pie, 34f)
	{
		this.gstruct84_0 = gstruct84_1;
		this.gclass1360_3 = new GClass1360(GClass1422.smethod_1("circularmetre", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, gstruct84_1, 0.95f, true, GStruct88.White, null);
		base.method_0(this.gclass1360_3);
		this.gclass583_0.gstruct84_0 = new GStruct84((float)GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.method_2() - gstruct84_1.X, gstruct84_1.Y);
		this.gclass583_0.float_1 = 10f;
	}

	// Token: 0x06004B85 RID: 19333 RVA: 0x001E821C File Offset: 0x001E641C
	internal override void Draw()
	{
		Class49 class49_ = this.gclass1360_3.class49_0;
		float windowWidth = Class49.WindowWidth;
		GStruct84 gstruct = new GStruct84(windowWidth - this.gstruct84_0.X, this.gstruct84_0.Y);
		if (class49_ != null && !class49_.bool_1 && !Class49.bool_0)
		{
			return;
		}
		this.gclass583_0.gstruct84_0 = ((class49_ == null) ? gstruct : class49_.method_22(gstruct, windowWidth, 480f));
		float num = (class49_ != null) ? class49_.method_0(this.gclass1405_0) : this.gclass1405_0.float_0;
		this.gclass583_0.float_1 = 10f * ((class49_ != null) ? class49_.float_0 : 1f);
		this.gclass583_0.gstruct88_0 = ((this.gclass583_0.float_3 < 0f) ? new GStruct88(199, byte.MaxValue, 47, (byte)((double)(num * (float)this.gclass1360_3.gstruct88_1.A) * 0.6)) : new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)((double)(num * (float)this.gclass1360_3.gstruct88_1.A) * 0.6)));
		if (class49_ != null && class49_.gstruct88_0 != GStruct88.White)
		{
			this.gclass583_0.gstruct88_0 = new GStruct88(this.gclass583_0.gstruct88_0.R * class49_.gstruct88_0.R / byte.MaxValue, this.gclass583_0.gstruct88_0.G * class49_.gstruct88_0.G / byte.MaxValue, this.gclass583_0.gstruct88_0.B * class49_.gstruct88_0.B / byte.MaxValue, this.gclass583_0.gstruct88_0.A);
		}
		this.gclass583_0.Update();
		this.gclass583_0.Draw();
	}

	// Token: 0x06004B86 RID: 19334 RVA: 0x00034AC6 File Offset: 0x00032CC6
	internal override void SetProgress(float float_4)
	{
		this.gclass583_0.float_3 = float_4;
	}

	// Token: 0x04003849 RID: 14409
	private GClass1360 gclass1360_3;

	// Token: 0x0400384A RID: 14410
	private GClass583 gclass583_0 = new GClass583();
}
