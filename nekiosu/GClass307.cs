using System;

// Token: 0x02000230 RID: 560
public sealed class GClass307 : GClass304
{
	// Token: 0x06001159 RID: 4441 RVA: 0x00011692 File Offset: 0x0000F892
	public GClass307() : base(26)
	{
	}

	// Token: 0x0600115A RID: 4442 RVA: 0x0001169C File Offset: 0x0000F89C
	public GClass307(long long_0) : this()
	{
		this.number2 = long_0;
	}

	// Token: 0x0600115B RID: 4443 RVA: 0x000116AB File Offset: 0x0000F8AB
	public long GetNumber0024_96()
	{
		return this.number2;
	}

	// Token: 0x0600115C RID: 4444 RVA: 0x000116B3 File Offset: 0x0000F8B3
	public void SetNumber0024_97(long long_0)
	{
		this.number2 = long_0;
	}

	// Token: 0x0600115D RID: 4445 RVA: 0x000116BC File Offset: 0x0000F8BC
	public override object Method1135()
	{
		return this.GetNumber0024_96();
	}

	// Token: 0x0600115E RID: 4446 RVA: 0x0006C858 File Offset: 0x0006AA58
	public override void Method1136(object object_0)
	{
		if (object_0 is ulong)
		{
			this.SetNumber0024_97((long)((ulong)object_0));
			return;
		}
		if (object_0 is float)
		{
			this.SetNumber0024_97((long)((float)object_0));
			return;
		}
		if (object_0 is double)
		{
			this.SetNumber0024_97((long)((double)object_0));
			return;
		}
		this.SetNumber0024_97(Convert.ToInt64(object_0));
	}

	// Token: 0x0600115F RID: 4447 RVA: 0x000116C9 File Offset: 0x0000F8C9
	public override GClass304 Method1138()
	{
		GClass307 gclass = new GClass307();
		gclass.SetNumber0024_97(this.number2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x06001160 RID: 4448 RVA: 0x0006C8B4 File Offset: 0x0006AAB4
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		switch (gclass304_0.GetNumber0636_1112())
		{
		case 7:
			this.SetNumber0024_97(Convert.ToInt64(((GClass324)gclass304_0).GetValue0650_1133()));
			return this;
		case 9:
			this.SetNumber0024_97((long)((ulong)((GClass309)gclass304_0).GetUInt160074_195()));
			return this;
		case 10:
			this.SetNumber0024_97(Convert.ToInt64(((GClass320)gclass304_0).GetEnum0597_1005()));
			return this;
		case 11:
			this.SetNumber0024_97((long)((GClass308)gclass304_0).GetAmount0028_108());
			return this;
		case 14:
			this.SetNumber0024_97((long)((ulong)((GClass316)gclass304_0).GetUIntPtr0505_797()));
			return this;
		case 15:
			this.SetNumber0024_97((long)((GClass315)gclass304_0).GetNumber0284_789());
			return this;
		case 17:
			this.SetNumber0024_97((long)((GClass306)gclass304_0).GetNumber0023_90());
			return this;
		case 18:
			this.SetNumber0024_97((long)((GClass312)gclass304_0).GetSByte0149_302());
			return this;
		case 19:
			this.SetNumber0024_97((long)((ulong)Convert.ToByte(((GClass318)gclass304_0).GetFlag0582_982())));
			return this;
		case 20:
			this.SetNumber0024_97((long)((GClass314)gclass304_0).GetInt160253_734());
			return this;
		case 21:
			this.SetNumber0024_97((long)((ulong)((GClass310)gclass304_0).GetNumber0087_234()));
			return this;
		case 22:
			this.SetNumber0024_97((long)((GClass311)gclass304_0).GetIntPtr0108_295());
			return this;
		case 23:
			this.SetNumber0024_97((long)((ulong)((GClass319)gclass304_0).GetByte0596_999()));
			return this;
		case 24:
			this.SetNumber0024_97((long)((GClass305)gclass304_0).GetAmount0020_67());
			return this;
		case 26:
			this.SetNumber0024_97(((GClass307)gclass304_0).GetNumber0024_96());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x040008A9 RID: 2217
	private long number2;
}
