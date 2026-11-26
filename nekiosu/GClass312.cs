using System;

// Token: 0x02000238 RID: 568
public sealed class GClass312 : GClass304
{
	// Token: 0x06001186 RID: 4486 RVA: 0x00011872 File Offset: 0x0000FA72
	public GClass312() : base(18)
	{
	}

	// Token: 0x06001187 RID: 4487 RVA: 0x0001187C File Offset: 0x0000FA7C
	public sbyte GetSByte0149_302()
	{
		return this.sByte2;
	}

	// Token: 0x06001188 RID: 4488 RVA: 0x00011884 File Offset: 0x0000FA84
	public void SetSByte0149_303(sbyte sbyte_0)
	{
		this.sByte2 = sbyte_0;
	}

	// Token: 0x06001189 RID: 4489 RVA: 0x0001188D File Offset: 0x0000FA8D
	public override object Method1135()
	{
		return this.GetSByte0149_302();
	}

	// Token: 0x0600118A RID: 4490 RVA: 0x0006D750 File Offset: 0x0006B950
	public override void Method1136(object object_0)
	{
		if (object_0 is byte)
		{
			this.SetSByte0149_303((sbyte)((byte)object_0));
			return;
		}
		if (object_0 is short)
		{
			this.SetSByte0149_303((sbyte)((short)object_0));
			return;
		}
		if (object_0 is int)
		{
			this.SetSByte0149_303((sbyte)((int)object_0));
			return;
		}
		if (object_0 is long)
		{
			this.SetSByte0149_303((sbyte)((long)object_0));
			return;
		}
		if (object_0 is ushort)
		{
			this.SetSByte0149_303((sbyte)((ushort)object_0));
			return;
		}
		if (object_0 is uint)
		{
			this.SetSByte0149_303((sbyte)((uint)object_0));
			return;
		}
		if (object_0 is ulong)
		{
			this.SetSByte0149_303((sbyte)((ulong)object_0));
			return;
		}
		if (object_0 is float)
		{
			this.SetSByte0149_303((sbyte)((float)object_0));
			return;
		}
		if (object_0 is double)
		{
			this.SetSByte0149_303((sbyte)((double)object_0));
			return;
		}
		this.SetSByte0149_303(Convert.ToSByte(object_0));
	}

	// Token: 0x0600118B RID: 4491 RVA: 0x0001189A File Offset: 0x0000FA9A
	public override GClass304 Method1138()
	{
		GClass312 gclass = new GClass312();
		gclass.SetSByte0149_303(this.sByte2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x0600118C RID: 4492 RVA: 0x0006D830 File Offset: 0x0006BA30
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		switch (gclass304_0.GetNumber0636_1112())
		{
		case 7:
			this.SetSByte0149_303(Convert.ToSByte(((GClass324)gclass304_0).GetValue0650_1133()));
			return this;
		case 9:
			this.SetSByte0149_303((sbyte)((GClass309)gclass304_0).GetUInt160074_195());
			return this;
		case 10:
			this.SetSByte0149_303(Convert.ToSByte(((GClass320)gclass304_0).GetEnum0597_1005()));
			return this;
		case 11:
			this.SetSByte0149_303((sbyte)((GClass308)gclass304_0).GetAmount0028_108());
			return this;
		case 15:
			this.SetSByte0149_303((sbyte)((GClass315)gclass304_0).GetNumber0284_789());
			return this;
		case 17:
			this.SetSByte0149_303((sbyte)((GClass306)gclass304_0).GetNumber0023_90());
			return this;
		case 18:
			this.SetSByte0149_303(((GClass312)gclass304_0).GetSByte0149_302());
			return this;
		case 19:
			this.SetSByte0149_303(Convert.ToSByte(((GClass318)gclass304_0).GetFlag0582_982()));
			return this;
		case 20:
			this.SetSByte0149_303((sbyte)((GClass314)gclass304_0).GetInt160253_734());
			return this;
		case 21:
			this.SetSByte0149_303((sbyte)((GClass310)gclass304_0).GetNumber0087_234());
			return this;
		case 22:
			this.SetSByte0149_303((sbyte)((int)((GClass311)gclass304_0).GetIntPtr0108_295()));
			return this;
		case 23:
			this.SetSByte0149_303((sbyte)((GClass319)gclass304_0).GetByte0596_999());
			return this;
		case 24:
			this.SetSByte0149_303((sbyte)((GClass305)gclass304_0).GetAmount0020_67());
			return this;
		case 26:
			this.SetSByte0149_303((sbyte)((GClass307)gclass304_0).GetNumber0024_96());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x040008B7 RID: 2231
	private sbyte sByte2;
}
