using System;

// Token: 0x0200023F RID: 575
public sealed class GClass319 : GClass304
{
	// Token: 0x060011B8 RID: 4536 RVA: 0x00011A9E File Offset: 0x0000FC9E
	public GClass319() : base(23)
	{
	}

	// Token: 0x060011B9 RID: 4537 RVA: 0x00011AA8 File Offset: 0x0000FCA8
	public byte GetByte0596_999()
	{
		return this.byteValue2;
	}

	// Token: 0x060011BA RID: 4538 RVA: 0x00011AB0 File Offset: 0x0000FCB0
	public void SetByte0596_1000(byte byte_0)
	{
		this.byteValue2 = byte_0;
	}

	// Token: 0x060011BB RID: 4539 RVA: 0x00011AB9 File Offset: 0x0000FCB9
	public override GClass304 Method1138()
	{
		GClass319 gclass = new GClass319();
		gclass.SetByte0596_1000(this.byteValue2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x060011BC RID: 4540 RVA: 0x00011AD8 File Offset: 0x0000FCD8
	public override object Method1135()
	{
		return this.GetByte0596_999();
	}

	// Token: 0x060011BD RID: 4541 RVA: 0x0006E304 File Offset: 0x0006C504
	public override void Method1136(object object_0)
	{
		if (object_0 is short)
		{
			this.SetByte0596_1000((byte)((short)object_0));
			return;
		}
		if (object_0 is int)
		{
			this.SetByte0596_1000((byte)((int)object_0));
			return;
		}
		if (object_0 is long)
		{
			this.SetByte0596_1000((byte)((long)object_0));
			return;
		}
		if (object_0 is ushort)
		{
			this.SetByte0596_1000((byte)((ushort)object_0));
			return;
		}
		if (object_0 is uint)
		{
			this.SetByte0596_1000((byte)((uint)object_0));
			return;
		}
		if (object_0 is ulong)
		{
			this.SetByte0596_1000((byte)((ulong)object_0));
			return;
		}
		if (object_0 is float)
		{
			this.SetByte0596_1000((byte)((float)object_0));
			return;
		}
		if (object_0 is double)
		{
			this.SetByte0596_1000((byte)((double)object_0));
			return;
		}
		this.SetByte0596_1000(Convert.ToByte(object_0));
	}

	// Token: 0x060011BE RID: 4542 RVA: 0x0006E3D0 File Offset: 0x0006C5D0
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		switch (gclass304_0.GetNumber0636_1112())
		{
		case 7:
			this.SetByte0596_1000(Convert.ToByte(((GClass324)gclass304_0).GetValue0650_1133()));
			return this;
		case 9:
			this.SetByte0596_1000((byte)((GClass309)gclass304_0).GetUInt160074_195());
			return this;
		case 10:
			this.SetByte0596_1000(Convert.ToByte(((GClass320)gclass304_0).GetEnum0597_1005()));
			return this;
		case 11:
			this.SetByte0596_1000((byte)((GClass308)gclass304_0).GetAmount0028_108());
			return this;
		case 14:
			this.SetByte0596_1000((byte)((uint)((GClass316)gclass304_0).GetUIntPtr0505_797()));
			return this;
		case 15:
			this.SetByte0596_1000((byte)((GClass315)gclass304_0).GetNumber0284_789());
			return this;
		case 17:
			this.SetByte0596_1000((byte)((GClass306)gclass304_0).GetNumber0023_90());
			return this;
		case 18:
			this.SetByte0596_1000((byte)((GClass312)gclass304_0).GetSByte0149_302());
			return this;
		case 19:
			this.SetByte0596_1000(Convert.ToByte(((GClass318)gclass304_0).GetFlag0582_982()));
			return this;
		case 20:
			this.SetByte0596_1000((byte)((GClass314)gclass304_0).GetInt160253_734());
			return this;
		case 21:
			this.SetByte0596_1000((byte)((GClass310)gclass304_0).GetNumber0087_234());
			return this;
		case 22:
			this.SetByte0596_1000((byte)((int)((GClass311)gclass304_0).GetIntPtr0108_295()));
			return this;
		case 23:
			this.SetByte0596_1000(((GClass319)gclass304_0).GetByte0596_999());
			return this;
		case 24:
			this.SetByte0596_1000((byte)((GClass305)gclass304_0).GetAmount0020_67());
			return this;
		case 26:
			this.SetByte0596_1000((byte)((GClass307)gclass304_0).GetNumber0024_96());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x040008BE RID: 2238
	private byte byteValue2;
}
