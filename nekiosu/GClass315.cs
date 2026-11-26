using System;

// Token: 0x0200023B RID: 571
public sealed class GClass315 : GClass304
{
	// Token: 0x0600119B RID: 4507 RVA: 0x0001194F File Offset: 0x0000FB4F
	public GClass315() : base(15)
	{
	}

	// Token: 0x0600119C RID: 4508 RVA: 0x00011959 File Offset: 0x0000FB59
	public GClass315(int int_0) : this()
	{
		this.number2 = int_0;
	}

	// Token: 0x0600119D RID: 4509 RVA: 0x00011968 File Offset: 0x0000FB68
	public int GetNumber0284_789()
	{
		return this.number2;
	}

	// Token: 0x0600119E RID: 4510 RVA: 0x00011970 File Offset: 0x0000FB70
	public void SetNumber0284_790(int int_0)
	{
		this.number2 = int_0;
	}

	// Token: 0x0600119F RID: 4511 RVA: 0x00011979 File Offset: 0x0000FB79
	public override object Method1135()
	{
		return this.GetNumber0284_789();
	}

	// Token: 0x060011A0 RID: 4512 RVA: 0x0006DCC0 File Offset: 0x0006BEC0
	public override void Method1136(object object_0)
	{
		if (object_0 is long)
		{
			this.SetNumber0284_790((int)((long)object_0));
			return;
		}
		if (object_0 is ushort)
		{
			this.SetNumber0284_790((int)((ushort)object_0));
			return;
		}
		if (object_0 is uint)
		{
			this.SetNumber0284_790((int)((uint)object_0));
			return;
		}
		if (object_0 is ulong)
		{
			this.SetNumber0284_790((int)((ulong)object_0));
			return;
		}
		if (object_0 is float)
		{
			this.SetNumber0284_790((int)((float)object_0));
			return;
		}
		if (object_0 is double)
		{
			this.SetNumber0284_790((int)((double)object_0));
			return;
		}
		this.SetNumber0284_790(Convert.ToInt32(object_0));
	}

	// Token: 0x060011A1 RID: 4513 RVA: 0x00011986 File Offset: 0x0000FB86
	public override GClass304 Method1138()
	{
		GClass315 gclass = new GClass315();
		gclass.SetNumber0284_790(this.number2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x060011A2 RID: 4514 RVA: 0x0006DD5C File Offset: 0x0006BF5C
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		switch (gclass304_0.GetNumber0636_1112())
		{
		case 7:
			this.SetNumber0284_790(Convert.ToInt32(((GClass324)gclass304_0).GetValue0650_1133()));
			return this;
		case 9:
			this.SetNumber0284_790((int)((GClass309)gclass304_0).GetUInt160074_195());
			return this;
		case 10:
			this.SetNumber0284_790(Convert.ToInt32(((GClass320)gclass304_0).GetEnum0597_1005()));
			return this;
		case 11:
			this.SetNumber0284_790((int)((GClass308)gclass304_0).GetAmount0028_108());
			return this;
		case 14:
			this.SetNumber0284_790((int)((uint)((GClass316)gclass304_0).GetUIntPtr0505_797()));
			return this;
		case 15:
			this.SetNumber0284_790(((GClass315)gclass304_0).GetNumber0284_789());
			return this;
		case 17:
			this.SetNumber0284_790((int)((GClass306)gclass304_0).GetNumber0023_90());
			return this;
		case 18:
			this.SetNumber0284_790((int)((GClass312)gclass304_0).GetSByte0149_302());
			return this;
		case 19:
			this.SetNumber0284_790((int)Convert.ToByte(((GClass318)gclass304_0).GetFlag0582_982()));
			return this;
		case 20:
			this.SetNumber0284_790((int)((GClass314)gclass304_0).GetInt160253_734());
			return this;
		case 21:
			this.SetNumber0284_790((int)((GClass310)gclass304_0).GetNumber0087_234());
			return this;
		case 22:
			this.SetNumber0284_790((int)((GClass311)gclass304_0).GetIntPtr0108_295());
			return this;
		case 23:
			this.SetNumber0284_790((int)((GClass319)gclass304_0).GetByte0596_999());
			return this;
		case 24:
			this.SetNumber0284_790((int)((GClass305)gclass304_0).GetAmount0020_67());
			return this;
		case 26:
			this.SetNumber0284_790(Convert.ToInt32(((GClass307)gclass304_0).GetNumber0024_96()));
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x040008BA RID: 2234
	private int number2;
}
