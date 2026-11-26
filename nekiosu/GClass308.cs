using System;

// Token: 0x02000231 RID: 561
public sealed class GClass308 : GClass304
{
	// Token: 0x06001161 RID: 4449 RVA: 0x000116E8 File Offset: 0x0000F8E8
	public GClass308() : base(11)
	{
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x000116F2 File Offset: 0x0000F8F2
	public double GetAmount0028_108()
	{
		return this.amount2;
	}

	// Token: 0x06001163 RID: 4451 RVA: 0x000116FA File Offset: 0x0000F8FA
	public void SetAmount0028_109(double double_0)
	{
		this.amount2 = double_0;
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x00011703 File Offset: 0x0000F903
	public override object Method1135()
	{
		return this.GetAmount0028_108();
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x00011710 File Offset: 0x0000F910
	public override void Method1136(object object_0)
	{
		this.SetAmount0028_109(Convert.ToDouble(object_0));
	}

	// Token: 0x06001166 RID: 4454 RVA: 0x0001171E File Offset: 0x0000F91E
	public override GClass304 Method1138()
	{
		GClass308 gclass = new GClass308();
		gclass.SetAmount0028_109(this.amount2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x06001167 RID: 4455 RVA: 0x0006CA90 File Offset: 0x0006AC90
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		switch (gclass304_0.GetNumber0636_1112())
		{
		case 7:
			this.SetAmount0028_109((double)((GClass324)gclass304_0).GetValue0650_1133());
			return this;
		case 9:
			this.SetAmount0028_109((double)((GClass309)gclass304_0).GetUInt160074_195());
			return this;
		case 11:
			this.SetAmount0028_109(((GClass308)gclass304_0).GetAmount0028_108());
			return this;
		case 15:
			this.SetAmount0028_109((double)((GClass315)gclass304_0).GetNumber0284_789());
			return this;
		case 17:
			this.SetAmount0028_109(((GClass306)gclass304_0).GetNumber0023_90());
			return this;
		case 18:
			this.SetAmount0028_109((double)((GClass312)gclass304_0).GetSByte0149_302());
			return this;
		case 20:
			this.SetAmount0028_109((double)((GClass314)gclass304_0).GetInt160253_734());
			return this;
		case 21:
			this.SetAmount0028_109(((GClass310)gclass304_0).GetNumber0087_234());
			return this;
		case 23:
			this.SetAmount0028_109((double)((GClass319)gclass304_0).GetByte0596_999());
			return this;
		case 24:
			this.SetAmount0028_109((double)((GClass305)gclass304_0).GetAmount0020_67());
			return this;
		case 26:
			this.SetAmount0028_109((double)((GClass307)gclass304_0).GetNumber0024_96());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x040008AA RID: 2218
	private double amount2;
}
