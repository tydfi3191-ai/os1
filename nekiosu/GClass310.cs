using System;

// Token: 0x02000236 RID: 566
public sealed class GClass310 : GClass304
{
	// Token: 0x06001178 RID: 4472 RVA: 0x000117D6 File Offset: 0x0000F9D6
	public GClass310() : base(21)
	{
	}

	// Token: 0x06001179 RID: 4473 RVA: 0x000117E0 File Offset: 0x0000F9E0
	public uint GetNumber0087_234()
	{
		return this.number2;
	}

	// Token: 0x0600117A RID: 4474 RVA: 0x000117E8 File Offset: 0x0000F9E8
	public void SetNumber0087_235(uint uint_0)
	{
		this.number2 = uint_0;
	}

	// Token: 0x0600117B RID: 4475 RVA: 0x000117F1 File Offset: 0x0000F9F1
	public override object Method1135()
	{
		return this.GetNumber0087_234();
	}

	// Token: 0x0600117C RID: 4476 RVA: 0x0006D2F4 File Offset: 0x0006B4F4
	public override void Method1136(object object_0)
	{
		if (object_0 is short)
		{
			this.SetNumber0087_235((uint)((short)object_0));
			return;
		}
		if (object_0 is int)
		{
			this.SetNumber0087_235((uint)((int)object_0));
			return;
		}
		if (object_0 is long)
		{
			this.SetNumber0087_235((uint)((long)object_0));
			return;
		}
		if (object_0 is ulong)
		{
			this.SetNumber0087_235((uint)((ulong)object_0));
			return;
		}
		if (object_0 is float)
		{
			this.SetNumber0087_235((uint)((float)object_0));
			return;
		}
		if (object_0 is double)
		{
			this.SetNumber0087_235((uint)((double)object_0));
			return;
		}
		this.SetNumber0087_235(Convert.ToUInt32(object_0));
	}

	// Token: 0x0600117D RID: 4477 RVA: 0x000117FE File Offset: 0x0000F9FE
	public override GClass304 Method1138()
	{
		GClass310 gclass = new GClass310();
		gclass.SetNumber0087_235(this.number2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x0600117E RID: 4478 RVA: 0x0006D390 File Offset: 0x0006B590
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		switch (gclass304_0.GetNumber0636_1112())
		{
		case 7:
			this.SetNumber0087_235(Convert.ToUInt32(((GClass324)gclass304_0).GetValue0650_1133()));
			return this;
		case 9:
			this.SetNumber0087_235((uint)((GClass309)gclass304_0).GetUInt160074_195());
			return this;
		case 10:
			this.SetNumber0087_235(Convert.ToUInt32(((GClass320)gclass304_0).GetEnum0597_1005()));
			return this;
		case 11:
			this.SetNumber0087_235((uint)((GClass308)gclass304_0).GetAmount0028_108());
			return this;
		case 14:
			this.SetNumber0087_235((uint)((GClass316)gclass304_0).GetUIntPtr0505_797());
			return this;
		case 15:
			this.SetNumber0087_235((uint)((GClass315)gclass304_0).GetNumber0284_789());
			return this;
		case 17:
			this.SetNumber0087_235((uint)((GClass306)gclass304_0).GetNumber0023_90());
			return this;
		case 18:
			this.SetNumber0087_235((uint)((GClass312)gclass304_0).GetSByte0149_302());
			return this;
		case 19:
			this.SetNumber0087_235((uint)Convert.ToByte(((GClass318)gclass304_0).GetFlag0582_982()));
			return this;
		case 20:
			this.SetNumber0087_235((uint)((GClass314)gclass304_0).GetInt160253_734());
			return this;
		case 21:
			this.SetNumber0087_235(((GClass310)gclass304_0).GetNumber0087_234());
			return this;
		case 22:
			this.SetNumber0087_235((uint)((int)((GClass311)gclass304_0).GetIntPtr0108_295()));
			return this;
		case 23:
			this.SetNumber0087_235((uint)((GClass319)gclass304_0).GetByte0596_999());
			return this;
		case 24:
			this.SetNumber0087_235((uint)((GClass305)gclass304_0).GetAmount0020_67());
			return this;
		case 26:
			this.SetNumber0087_235((uint)((GClass307)gclass304_0).GetNumber0024_96());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x040008B5 RID: 2229
	private uint number2;
}
