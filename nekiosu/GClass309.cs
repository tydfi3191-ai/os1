using System;

// Token: 0x02000235 RID: 565
public sealed class GClass309 : GClass304
{
	// Token: 0x06001171 RID: 4465 RVA: 0x0001178F File Offset: 0x0000F98F
	public GClass309() : base(9)
	{
	}

	// Token: 0x06001172 RID: 4466 RVA: 0x00011799 File Offset: 0x0000F999
	public ushort GetUInt160074_195()
	{
		return this.uInt2;
	}

	// Token: 0x06001173 RID: 4467 RVA: 0x000117A1 File Offset: 0x0000F9A1
	public void SetUInt160074_196(ushort ushort_0)
	{
		this.uInt2 = ushort_0;
	}

	// Token: 0x06001174 RID: 4468 RVA: 0x000117AA File Offset: 0x0000F9AA
	public override object Method1135()
	{
		return this.GetUInt160074_195();
	}

	// Token: 0x06001175 RID: 4469 RVA: 0x0006D060 File Offset: 0x0006B260
	public override void Method1136(object object_0)
	{
		if (object_0 is short)
		{
			this.SetUInt160074_196((ushort)((short)object_0));
			return;
		}
		if (object_0 is int)
		{
			this.SetUInt160074_196((ushort)((int)object_0));
			return;
		}
		if (object_0 is long)
		{
			this.SetUInt160074_196((ushort)((long)object_0));
			return;
		}
		if (object_0 is uint)
		{
			this.SetUInt160074_196((ushort)((uint)object_0));
			return;
		}
		if (object_0 is ulong)
		{
			this.SetUInt160074_196((ushort)((ulong)object_0));
			return;
		}
		if (object_0 is float)
		{
			this.SetUInt160074_196((ushort)((float)object_0));
			return;
		}
		if (object_0 is double)
		{
			this.SetUInt160074_196((ushort)((double)object_0));
			return;
		}
		this.SetUInt160074_196(Convert.ToUInt16(object_0));
	}

	// Token: 0x06001176 RID: 4470 RVA: 0x000117B7 File Offset: 0x0000F9B7
	public override GClass304 Method1138()
	{
		GClass309 gclass = new GClass309();
		gclass.SetUInt160074_196(this.uInt2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x06001177 RID: 4471 RVA: 0x0006D114 File Offset: 0x0006B314
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		switch (gclass304_0.GetNumber0636_1112())
		{
		case 7:
			this.SetUInt160074_196(Convert.ToUInt16(((GClass324)gclass304_0).GetValue0650_1133()));
			return this;
		case 9:
			this.SetUInt160074_196(((GClass309)gclass304_0).GetUInt160074_195());
			return this;
		case 10:
			this.SetUInt160074_196(Convert.ToUInt16(((GClass320)gclass304_0).GetEnum0597_1005()));
			return this;
		case 11:
			this.SetUInt160074_196((ushort)((GClass308)gclass304_0).GetAmount0028_108());
			return this;
		case 14:
			this.SetUInt160074_196((ushort)((uint)((GClass316)gclass304_0).GetUIntPtr0505_797()));
			return this;
		case 15:
			this.SetUInt160074_196((ushort)((GClass315)gclass304_0).GetNumber0284_789());
			return this;
		case 17:
			this.SetUInt160074_196((ushort)((GClass306)gclass304_0).GetNumber0023_90());
			return this;
		case 18:
			this.SetUInt160074_196((ushort)((GClass312)gclass304_0).GetSByte0149_302());
			return this;
		case 19:
			this.SetUInt160074_196((ushort)Convert.ToByte(((GClass318)gclass304_0).GetFlag0582_982()));
			return this;
		case 20:
			this.SetUInt160074_196((ushort)((GClass314)gclass304_0).GetInt160253_734());
			return this;
		case 21:
			this.SetUInt160074_196((ushort)((GClass310)gclass304_0).GetNumber0087_234());
			return this;
		case 22:
			this.SetUInt160074_196((ushort)((int)((GClass311)gclass304_0).GetIntPtr0108_295()));
			return this;
		case 23:
			this.SetUInt160074_196((ushort)((GClass319)gclass304_0).GetByte0596_999());
			return this;
		case 24:
			this.SetUInt160074_196((ushort)((GClass305)gclass304_0).GetAmount0020_67());
			return this;
		case 26:
			this.SetUInt160074_196((ushort)((GClass307)gclass304_0).GetNumber0024_96());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x040008B4 RID: 2228
	private ushort uInt2;
}
