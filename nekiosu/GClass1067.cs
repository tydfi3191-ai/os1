using System;

// Token: 0x0200082A RID: 2090
[Attribute2]
public abstract class GClass1067 : GClass1056
{
	// Token: 0x06003CA9 RID: 15529 RVA: 0x0002B6E4 File Offset: 0x000298E4
	protected GClass1067(GClass1095 gclass1095_1) : base(gclass1095_1)
	{
	}

	// Token: 0x06003CAA RID: 15530 RVA: 0x00193D7C File Offset: 0x00191F7C
	internal override GEnum162 GetOrCalculateJudgement()
	{
		this.bool_1 = true;
		int num = Math.Abs(GClass1519.int_4 - this.int_0);
		if (this.bool_8)
		{
			this.bool_8 = false;
			this.genum162_0 = (GEnum162)(-131072);
		}
		else if (num < this.gclass1095_0.int_3)
		{
			this.genum162_0 = (GEnum162)1024;
		}
		else if (num < this.gclass1095_0.int_2)
		{
			this.genum162_0 = (GEnum162)512;
		}
		else if (num < this.gclass1095_0.int_1)
		{
			this.genum162_0 = (GEnum162)256;
		}
		else
		{
			this.genum162_0 = (GEnum162)(-131072);
		}
		if (this.genum162_0 > (GEnum162)0)
		{
			this.PlayHitSound();
		}
		this.ApplyJudgementAnimation(this.genum162_0 > (GEnum162)0);
		return this.genum162_0;
	}

	// Token: 0x04002CCF RID: 11471
	internal bool bool_8;
}
