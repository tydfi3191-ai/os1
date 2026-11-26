using System;

// Token: 0x02000810 RID: 2064
[Attribute2]
public sealed class GClass1079 : GClass1076
{
	// Token: 0x06003C13 RID: 15379 RVA: 0x0019137C File Offset: 0x0018F57C
	internal GClass1079(GClass1095 gclass1095_1, GStruct84 gstruct84_2, int int_16, bool bool_10, GEnum223 genum223_1, int int_17 = 0) : this(gclass1095_1, gstruct84_2, int_16, bool_10, genum223_1.smethod_1(GEnum223.Whistle), genum223_1.smethod_1(GEnum223.Finish), genum223_1.smethod_1(GEnum223.Clap), int_17)
	{
	}

	// Token: 0x06003C14 RID: 15380 RVA: 0x001913B0 File Offset: 0x0018F5B0
	internal GClass1079(GClass1095 gclass1095_1, GStruct84 gstruct84_2, int int_16, bool bool_10 = false, bool bool_11 = false, bool bool_12 = false, bool bool_13 = false, int int_17 = 0) : base(gclass1095_1, gstruct84_2, int_16, bool_10, bool_11, bool_12, bool_13, int_17)
	{
		this.genum165_0 = GEnum165.Hold;
		this.bool_9 = false;
	}

	// Token: 0x06003C15 RID: 15381 RVA: 0x001913E4 File Offset: 0x0018F5E4
	internal override void SetStartTime(int int_16)
	{
		int num = int_16 - this.int_0;
		this.int_0 = int_16;
		this.int_1 += num;
	}

	// Token: 0x06003C16 RID: 15382 RVA: 0x000277F0 File Offset: 0x000259F0
	internal override void SetEndTime(int int_16)
	{
		this.int_1 = int_16;
	}

	// Token: 0x06003C17 RID: 15383 RVA: 0x00191410 File Offset: 0x0018F610
	internal override GClass1056 Clone()
	{
		GClass1079 gclass = new GClass1079(this.gclass1095_0, this.gstruct84_0, this.int_0, false, this.genum223_0, this.int_4);
		gclass.gstruct84_1 = this.gstruct84_1;
		gclass.int_1 = this.int_1;
		gclass.SetComboNumber(this.GetComboNumber());
		gclass.method_3(base.method_2());
		gclass.genum225_0 = this.genum225_0;
		gclass.genum225_1 = this.genum225_1;
		gclass.genum224_0 = this.genum224_0;
		gclass.int_12 = this.int_12;
		gclass.int_11 = this.int_11;
		gclass.string_1 = this.string_1;
		gclass.SetComboColour(this.gstruct88_0);
		return gclass;
	}

	// Token: 0x06003C18 RID: 15384 RVA: 0x001914C8 File Offset: 0x0018F6C8
	internal GClass1056 method_8()
	{
		GClass1076 gclass = new GClass1076(this.gclass1095_0, this.gstruct84_0, this.int_0, false, this.genum223_0, this.int_4);
		gclass.SetComboNumber(this.GetComboNumber());
		gclass.method_3(base.method_2());
		gclass.genum225_0 = this.genum225_0;
		gclass.genum225_1 = this.genum225_1;
		gclass.genum224_0 = this.genum224_0;
		gclass.int_12 = this.int_12;
		gclass.int_11 = this.int_11;
		gclass.string_1 = this.string_1;
		gclass.SetComboColour(this.gstruct88_0);
		return gclass;
	}

	// Token: 0x06003C19 RID: 15385 RVA: 0x0002B295 File Offset: 0x00029495
	internal override void PlayHitSound()
	{
		if (Math.Abs(GClass1519.int_4 - this.int_1) >= Math.Abs(GClass1519.int_4 - this.int_0))
		{
			base.PlayHitSound();
		}
	}

	// Token: 0x04002C54 RID: 11348
	internal bool bool_9;
}
