using System;

// Token: 0x0200022E RID: 558
public sealed class GClass305 : GClass304
{
	// Token: 0x0600114B RID: 4427 RVA: 0x000115F6 File Offset: 0x0000F7F6
	public GClass305() : base(24)
	{
	}

	// Token: 0x0600114C RID: 4428 RVA: 0x00011600 File Offset: 0x0000F800
	public float GetAmount0020_67()
	{
		return this.amount2;
	}

	// Token: 0x0600114D RID: 4429 RVA: 0x00011608 File Offset: 0x0000F808
	public void SetAmount0020_68(float float_0)
	{
		this.amount2 = float_0;
	}

	// Token: 0x0600114E RID: 4430 RVA: 0x00011611 File Offset: 0x0000F811
	public override object Method1135()
	{
		return this.GetAmount0020_67();
	}

	// Token: 0x0600114F RID: 4431 RVA: 0x0001161E File Offset: 0x0000F81E
	public override void Method1136(object object_0)
	{
		this.SetAmount0020_68(Convert.ToSingle(object_0));
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x0001162C File Offset: 0x0000F82C
	public override GClass304 Method1138()
	{
		GClass305 gclass = new GClass305();
		gclass.SetAmount0020_68(this.amount2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x0006C468 File Offset: 0x0006A668
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		switch (gclass304_0.GetNumber0636_1112())
		{
		case 7:
			this.SetAmount0020_68((float)((GClass324)gclass304_0).GetValue0650_1133());
			return this;
		case 9:
			this.SetAmount0020_68((float)((GClass309)gclass304_0).GetUInt160074_195());
			return this;
		case 10:
			this.SetAmount0020_68(Convert.ToSingle(((GClass320)gclass304_0).GetEnum0597_1005()));
			return this;
		case 11:
			this.SetAmount0020_68((float)((GClass308)gclass304_0).GetAmount0028_108());
			return this;
		case 15:
			this.SetAmount0020_68((float)((GClass315)gclass304_0).GetNumber0284_789());
			return this;
		case 17:
			this.SetAmount0020_68(((GClass306)gclass304_0).GetNumber0023_90());
			return this;
		case 18:
			this.SetAmount0020_68((float)((GClass312)gclass304_0).GetSByte0149_302());
			return this;
		case 20:
			this.SetAmount0020_68((float)((GClass314)gclass304_0).GetInt160253_734());
			return this;
		case 21:
			this.SetAmount0020_68(((GClass310)gclass304_0).GetNumber0087_234());
			return this;
		case 23:
			this.SetAmount0020_68((float)((GClass319)gclass304_0).GetByte0596_999());
			return this;
		case 24:
			this.SetAmount0020_68(((GClass305)gclass304_0).GetAmount0020_67());
			return this;
		case 26:
			this.SetAmount0020_68((float)((GClass307)gclass304_0).GetNumber0024_96());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x040008A7 RID: 2215
	private float amount2;
}
