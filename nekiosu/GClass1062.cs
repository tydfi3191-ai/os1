using System;

// Token: 0x02000829 RID: 2089
[Attribute2]
public abstract class GClass1062 : GClass1056
{
	// Token: 0x06003CA7 RID: 15527 RVA: 0x00193CB8 File Offset: 0x00191EB8
	protected GClass1062(GClass1095 gclass1095_1, int int_15, int int_16, GEnum223 genum223_1) : base(gclass1095_1)
	{
		this.gstruct84_0 = new GStruct84(256f, 192f);
		this.gstruct84_1 = this.gstruct84_0;
		this.int_0 = int_15;
		this.int_1 = int_16;
		this.genum165_0 = GEnum165.Spinner;
		if (this.gclass1095_0.gclass1051_0.int_6 <= 8)
		{
			this.genum165_0 |= GEnum165.NewCombo;
		}
		this.genum223_0 = genum223_1;
		this.gstruct88_0 = GStruct88.Gray;
	}

	// Token: 0x06003CA8 RID: 15528 RVA: 0x00193D38 File Offset: 0x00191F38
	internal override void PlayHitSound()
	{
		GClass1539 gclass = this.gclass1095_0.gclass1051_0.method_89((double)this.int_1);
		if (gclass != null)
		{
			base.method_6(gclass, this.genum223_0, this.genum225_0, this.genum225_1);
		}
	}
}
