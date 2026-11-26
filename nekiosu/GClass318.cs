using System;

// Token: 0x0200023E RID: 574
public sealed class GClass318 : GClass304
{
	// Token: 0x060011B1 RID: 4529 RVA: 0x00011A49 File Offset: 0x0000FC49
	public GClass318() : base(19)
	{
	}

	// Token: 0x060011B2 RID: 4530 RVA: 0x00011A53 File Offset: 0x0000FC53
	public bool GetFlag0582_982()
	{
		return this.flag2;
	}

	// Token: 0x060011B3 RID: 4531 RVA: 0x00011A5B File Offset: 0x0000FC5B
	public void SetFlag0582_983(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x060011B4 RID: 4532 RVA: 0x00011A64 File Offset: 0x0000FC64
	public override object Method1135()
	{
		return this.GetFlag0582_982();
	}

	// Token: 0x060011B5 RID: 4533 RVA: 0x00011A71 File Offset: 0x0000FC71
	public override void Method1136(object object_0)
	{
		this.SetFlag0582_983(Convert.ToBoolean(object_0));
	}

	// Token: 0x060011B6 RID: 4534 RVA: 0x0006E12C File Offset: 0x0006C32C
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		switch (gclass304_0.GetNumber0636_1112())
		{
		case 7:
			this.SetFlag0582_983(Convert.ToBoolean(((GClass324)gclass304_0).GetValue0650_1133()));
			return this;
		case 9:
			this.SetFlag0582_983(Convert.ToBoolean(((GClass309)gclass304_0).GetUInt160074_195()));
			return this;
		case 10:
			this.SetFlag0582_983(Convert.ToBoolean(((GClass320)gclass304_0).GetEnum0597_1005()));
			return this;
		case 14:
			this.SetFlag0582_983(Convert.ToBoolean(((GClass316)gclass304_0).GetUIntPtr0505_797()));
			return this;
		case 15:
			this.SetFlag0582_983(Convert.ToBoolean(((GClass315)gclass304_0).GetNumber0284_789()));
			return this;
		case 17:
			this.SetFlag0582_983(Convert.ToBoolean(((GClass306)gclass304_0).GetNumber0023_90()));
			return this;
		case 18:
			this.SetFlag0582_983(Convert.ToBoolean(((GClass312)gclass304_0).GetSByte0149_302()));
			return this;
		case 19:
			this.SetFlag0582_983(((GClass318)gclass304_0).GetFlag0582_982());
			return this;
		case 20:
			this.SetFlag0582_983(Convert.ToBoolean(((GClass314)gclass304_0).GetInt160253_734()));
			return this;
		case 21:
			this.SetFlag0582_983(Convert.ToBoolean(((GClass310)gclass304_0).GetNumber0087_234()));
			return this;
		case 22:
			this.SetFlag0582_983(Convert.ToBoolean(((GClass311)gclass304_0).GetIntPtr0108_295()));
			return this;
		case 23:
			this.SetFlag0582_983(Convert.ToBoolean(((GClass319)gclass304_0).GetByte0596_999()));
			return this;
		case 26:
			this.SetFlag0582_983(Convert.ToBoolean(((GClass307)gclass304_0).GetNumber0024_96()));
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x060011B7 RID: 4535 RVA: 0x00011A7F File Offset: 0x0000FC7F
	public override GClass304 Method1138()
	{
		GClass318 gclass = new GClass318();
		gclass.SetFlag0582_983(this.flag2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x040008BD RID: 2237
	private bool flag2;
}
