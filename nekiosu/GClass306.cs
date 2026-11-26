using System;

// Token: 0x0200022F RID: 559
public sealed class GClass306 : GClass304
{
	// Token: 0x06001152 RID: 4434 RVA: 0x0001164B File Offset: 0x0000F84B
	public GClass306() : base(17)
	{
	}

	// Token: 0x06001153 RID: 4435 RVA: 0x00011655 File Offset: 0x0000F855
	public ulong GetNumber0023_90()
	{
		return this.number2;
	}

	// Token: 0x06001154 RID: 4436 RVA: 0x0001165D File Offset: 0x0000F85D
	public void SetNumber0023_91(ulong ulong_0)
	{
		this.number2 = ulong_0;
	}

	// Token: 0x06001155 RID: 4437 RVA: 0x00011666 File Offset: 0x0000F866
	public override object Method1135()
	{
		return this.GetNumber0023_90();
	}

	// Token: 0x06001156 RID: 4438 RVA: 0x0006C5F4 File Offset: 0x0006A7F4
	public override void Method1136(object object_0)
	{
		if (object_0 is short)
		{
			this.SetNumber0023_91((ulong)((long)((short)object_0)));
			return;
		}
		if (object_0 is int)
		{
			this.SetNumber0023_91((ulong)((long)((int)object_0)));
			return;
		}
		if (object_0 is long)
		{
			this.SetNumber0023_91((ulong)((long)object_0));
			return;
		}
		if (object_0 is float)
		{
			this.SetNumber0023_91((ulong)((float)object_0));
			return;
		}
		if (object_0 is double)
		{
			this.SetNumber0023_91((ulong)((double)object_0));
			return;
		}
		this.SetNumber0023_91(Convert.ToUInt64(object_0));
	}

	// Token: 0x06001157 RID: 4439 RVA: 0x00011673 File Offset: 0x0000F873
	public override GClass304 Method1138()
	{
		GClass306 gclass = new GClass306();
		gclass.SetNumber0023_91(this.number2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x06001158 RID: 4440 RVA: 0x0006C67C File Offset: 0x0006A87C
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		switch (gclass304_0.GetNumber0636_1112())
		{
		case 7:
			this.SetNumber0023_91(Convert.ToUInt64(((GClass324)gclass304_0).GetValue0650_1133()));
			return this;
		case 9:
			this.SetNumber0023_91((ulong)((GClass309)gclass304_0).GetUInt160074_195());
			return this;
		case 10:
			this.SetNumber0023_91(Convert.ToUInt64(((GClass320)gclass304_0).GetEnum0597_1005()));
			return this;
		case 11:
			this.SetNumber0023_91((ulong)((GClass308)gclass304_0).GetAmount0028_108());
			return this;
		case 14:
			this.SetNumber0023_91((ulong)((GClass316)gclass304_0).GetUIntPtr0505_797());
			return this;
		case 15:
			this.SetNumber0023_91((ulong)((long)((GClass315)gclass304_0).GetNumber0284_789()));
			return this;
		case 17:
			this.SetNumber0023_91(((GClass306)gclass304_0).GetNumber0023_90());
			return this;
		case 18:
			this.SetNumber0023_91((ulong)((long)((GClass312)gclass304_0).GetSByte0149_302()));
			return this;
		case 19:
			this.SetNumber0023_91((ulong)Convert.ToByte(((GClass318)gclass304_0).GetFlag0582_982()));
			return this;
		case 20:
			this.SetNumber0023_91((ulong)((long)((GClass314)gclass304_0).GetInt160253_734()));
			return this;
		case 21:
			this.SetNumber0023_91((ulong)((GClass310)gclass304_0).GetNumber0087_234());
			return this;
		case 22:
			this.SetNumber0023_91((ulong)((long)((GClass311)gclass304_0).GetIntPtr0108_295()));
			return this;
		case 23:
			this.SetNumber0023_91((ulong)((GClass319)gclass304_0).GetByte0596_999());
			return this;
		case 24:
			this.SetNumber0023_91((ulong)((GClass305)gclass304_0).GetAmount0020_67());
			return this;
		case 26:
			this.SetNumber0023_91((ulong)((GClass307)gclass304_0).GetNumber0024_96());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x040008A8 RID: 2216
	private ulong number2;
}
