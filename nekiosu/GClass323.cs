using System;

// Token: 0x02000245 RID: 581
public sealed class GClass323 : GClass304
{
	// Token: 0x060011E0 RID: 4576 RVA: 0x00011C83 File Offset: 0x0000FE83
	public GClass323() : base(4)
	{
	}

	// Token: 0x060011E1 RID: 4577 RVA: 0x00011C8C File Offset: 0x0000FE8C
	public char GetChar0638_1117()
	{
		return this.charValue2;
	}

	// Token: 0x060011E2 RID: 4578 RVA: 0x00011C94 File Offset: 0x0000FE94
	public void SetChar0638_1118(char char_0)
	{
		this.charValue2 = char_0;
	}

	// Token: 0x060011E3 RID: 4579 RVA: 0x00011C9D File Offset: 0x0000FE9D
	public override object Method1135()
	{
		return this.GetChar0638_1117();
	}

	// Token: 0x060011E4 RID: 4580 RVA: 0x00011CAA File Offset: 0x0000FEAA
	public override void Method1136(object object_0)
	{
		this.SetChar0638_1118(Convert.ToChar(object_0));
	}

	// Token: 0x060011E5 RID: 4581 RVA: 0x0006EB24 File Offset: 0x0006CD24
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		switch (gclass304_0.GetNumber0636_1112())
		{
		case 4:
			this.SetChar0638_1118(((GClass323)gclass304_0).GetChar0638_1117());
			return this;
		case 7:
			this.SetChar0638_1118(Convert.ToChar(((GClass324)gclass304_0).GetValue0650_1133()));
			return this;
		case 9:
			this.SetChar0638_1118((char)((GClass309)gclass304_0).GetUInt160074_195());
			return this;
		case 10:
			this.SetChar0638_1118(Convert.ToChar(((GClass320)gclass304_0).GetEnum0597_1005()));
			return this;
		case 14:
			this.SetChar0638_1118((char)((uint)((GClass316)gclass304_0).GetUIntPtr0505_797()));
			return this;
		case 15:
			this.SetChar0638_1118((char)((GClass315)gclass304_0).GetNumber0284_789());
			return this;
		case 17:
			this.SetChar0638_1118((char)((GClass306)gclass304_0).GetNumber0023_90());
			return this;
		case 18:
			this.SetChar0638_1118((char)((GClass312)gclass304_0).GetSByte0149_302());
			return this;
		case 19:
			this.SetChar0638_1118(Convert.ToChar(((GClass318)gclass304_0).GetFlag0582_982()));
			return this;
		case 20:
			this.SetChar0638_1118((char)((GClass314)gclass304_0).GetInt160253_734());
			return this;
		case 21:
			this.SetChar0638_1118((char)((GClass310)gclass304_0).GetNumber0087_234());
			return this;
		case 22:
			this.SetChar0638_1118((char)((int)((GClass311)gclass304_0).GetIntPtr0108_295()));
			return this;
		case 23:
			this.SetChar0638_1118((char)((GClass319)gclass304_0).GetByte0596_999());
			return this;
		case 26:
			this.SetChar0638_1118((char)((GClass307)gclass304_0).GetNumber0024_96());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x060011E6 RID: 4582 RVA: 0x00011CB8 File Offset: 0x0000FEB8
	public override GClass304 Method1138()
	{
		GClass323 gclass = new GClass323();
		gclass.SetChar0638_1118(this.charValue2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x040008C6 RID: 2246
	private char charValue2;
}
