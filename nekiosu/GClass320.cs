using System;

// Token: 0x02000240 RID: 576
public sealed class GClass320 : GClass304
{
	// Token: 0x060011BF RID: 4543 RVA: 0x00011AE5 File Offset: 0x0000FCE5
	public GClass320() : base(10)
	{
	}

	// Token: 0x060011C0 RID: 4544 RVA: 0x00011AEF File Offset: 0x0000FCEF
	public GClass320(Enum enum_0) : this()
	{
		this.enumValue2 = (Enum)(enum_0 ?? GClass320.GEnum56.Value);
	}

	// Token: 0x060011C1 RID: 4545 RVA: 0x00011B0D File Offset: 0x0000FD0D
	public Enum GetEnum0597_1005()
	{
		return this.enumValue2;
	}

	// Token: 0x060011C2 RID: 4546 RVA: 0x00011B15 File Offset: 0x0000FD15
	public void Method1006(Enum enum_0)
	{
		if (enum_0 == null)
		{
			throw new ArgumentException();
		}
		this.enumValue2 = enum_0;
	}

	// Token: 0x060011C3 RID: 4547 RVA: 0x00011B27 File Offset: 0x0000FD27
	public override object Method1135()
	{
		return this.GetEnum0597_1005();
	}

	// Token: 0x060011C4 RID: 4548 RVA: 0x00011B2F File Offset: 0x0000FD2F
	public override void Method1136(object object_0)
	{
		this.Method1006((Enum)Enum.Parse(this.GetEnum0597_1005().GetType(), object_0.ToString()));
	}

	// Token: 0x060011C5 RID: 4549 RVA: 0x0006E5B0 File Offset: 0x0006C7B0
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		int number0636_ = gclass304_0.GetNumber0636_1112();
		switch (number0636_)
		{
		case 7:
			this.Method1006((Enum)Enum.ToObject(this.enumValue2.GetType(), ((GClass324)gclass304_0).GetValue0650_1133()));
			return this;
		case 8:
		case 11:
		case 12:
		case 13:
		case 14:
		case 16:
		case 19:
		case 22:
			break;
		case 9:
			this.Method1006((Enum)Enum.ToObject(this.enumValue2.GetType(), ((GClass309)gclass304_0).GetUInt160074_195()));
			return this;
		case 10:
		{
			Type type = this.enumValue2.GetType();
			Enum enum0597_ = ((GClass320)gclass304_0).GetEnum0597_1005();
			if (enum0597_.GetType() == type)
			{
				this.Method1006(enum0597_);
				return this;
			}
			this.Method1006((Enum)Enum.ToObject(type, enum0597_));
			return this;
		}
		case 15:
			this.Method1006((Enum)Enum.ToObject(this.enumValue2.GetType(), ((GClass315)gclass304_0).GetNumber0284_789()));
			return this;
		case 17:
			this.Method1006((Enum)Enum.ToObject(this.enumValue2.GetType(), ((GClass306)gclass304_0).GetNumber0023_90()));
			return this;
		case 18:
			this.Method1006((Enum)Enum.ToObject(this.enumValue2.GetType(), ((GClass312)gclass304_0).GetSByte0149_302()));
			return this;
		case 20:
			this.Method1006((Enum)Enum.ToObject(this.enumValue2.GetType(), ((GClass314)gclass304_0).GetInt160253_734()));
			return this;
		case 21:
			this.Method1006((Enum)Enum.ToObject(this.enumValue2.GetType(), ((GClass310)gclass304_0).GetNumber0087_234()));
			return this;
		case 23:
			this.Method1006((Enum)Enum.ToObject(this.enumValue2.GetType(), ((GClass319)gclass304_0).GetByte0596_999()));
			return this;
		default:
			if (number0636_ == 26)
			{
				this.Method1006((Enum)Enum.ToObject(this.enumValue2.GetType(), ((GClass307)gclass304_0).GetNumber0024_96()));
				return this;
			}
			break;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x060011C6 RID: 4550 RVA: 0x00011B52 File Offset: 0x0000FD52
	public override GClass304 Method1138()
	{
		GClass320 gclass = new GClass320(this.enumValue2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x040008BF RID: 2239
	private Enum enumValue2;

	// Token: 0x02000241 RID: 577
	public enum GEnum56
	{
		// Token: 0x040008C1 RID: 2241
		Value
	}
}
