using System;

// Token: 0x0200023A RID: 570
public sealed class GClass314 : GClass304
{
	// Token: 0x06001194 RID: 4500 RVA: 0x00011908 File Offset: 0x0000FB08
	public GClass314() : base(20)
	{
	}

	// Token: 0x06001195 RID: 4501 RVA: 0x00011912 File Offset: 0x0000FB12
	public short GetInt160253_734()
	{
		return this.intValue2;
	}

	// Token: 0x06001196 RID: 4502 RVA: 0x0001191A File Offset: 0x0000FB1A
	public void SetInt160253_735(short short_0)
	{
		this.intValue2 = short_0;
	}

	// Token: 0x06001197 RID: 4503 RVA: 0x00011923 File Offset: 0x0000FB23
	public override object Method1135()
	{
		return this.GetInt160253_734();
	}

	// Token: 0x06001198 RID: 4504 RVA: 0x0006DA4C File Offset: 0x0006BC4C
	public override void Method1136(object object_0)
	{
		if (object_0 is int)
		{
			this.SetInt160253_735((short)((int)object_0));
			return;
		}
		if (object_0 is long)
		{
			this.SetInt160253_735((short)((long)object_0));
			return;
		}
		if (object_0 is ushort)
		{
			this.SetInt160253_735((short)((ushort)object_0));
			return;
		}
		if (object_0 is uint)
		{
			this.SetInt160253_735((short)((uint)object_0));
			return;
		}
		if (object_0 is ulong)
		{
			this.SetInt160253_735((short)((ulong)object_0));
			return;
		}
		if (object_0 is float)
		{
			this.SetInt160253_735((short)((float)object_0));
			return;
		}
		if (object_0 is double)
		{
			this.SetInt160253_735((short)((double)object_0));
			return;
		}
		this.SetInt160253_735(Convert.ToInt16(object_0));
	}

	// Token: 0x06001199 RID: 4505 RVA: 0x00011930 File Offset: 0x0000FB30
	public override GClass304 Method1138()
	{
		GClass314 gclass = new GClass314();
		gclass.SetInt160253_735(this.intValue2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x0600119A RID: 4506 RVA: 0x0006DB00 File Offset: 0x0006BD00
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		switch (gclass304_0.GetNumber0636_1112())
		{
		case 7:
			this.SetInt160253_735(Convert.ToInt16(((GClass324)gclass304_0).GetValue0650_1133()));
			return this;
		case 9:
			this.SetInt160253_735((short)((GClass309)gclass304_0).GetUInt160074_195());
			return this;
		case 10:
			this.SetInt160253_735(Convert.ToInt16(((GClass320)gclass304_0).GetEnum0597_1005()));
			return this;
		case 11:
			this.SetInt160253_735((short)((GClass308)gclass304_0).GetAmount0028_108());
			return this;
		case 15:
			this.SetInt160253_735((short)((GClass315)gclass304_0).GetNumber0284_789());
			return this;
		case 17:
			this.SetInt160253_735((short)((GClass306)gclass304_0).GetNumber0023_90());
			return this;
		case 18:
			this.SetInt160253_735((short)((GClass312)gclass304_0).GetSByte0149_302());
			return this;
		case 19:
			this.SetInt160253_735((short)Convert.ToByte(((GClass318)gclass304_0).GetFlag0582_982()));
			return this;
		case 20:
			this.SetInt160253_735(((GClass314)gclass304_0).GetInt160253_734());
			return this;
		case 21:
			this.SetInt160253_735((short)((GClass310)gclass304_0).GetNumber0087_234());
			return this;
		case 22:
			this.SetInt160253_735((short)((int)((GClass311)gclass304_0).GetIntPtr0108_295()));
			return this;
		case 23:
			this.SetInt160253_735((short)((GClass319)gclass304_0).GetByte0596_999());
			return this;
		case 24:
			this.SetInt160253_735((short)((GClass305)gclass304_0).GetAmount0020_67());
			return this;
		case 26:
			this.SetInt160253_735((short)((GClass307)gclass304_0).GetNumber0024_96());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x040008B9 RID: 2233
	private short intValue2;
}
