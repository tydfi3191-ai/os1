using System;

// Token: 0x0200023C RID: 572
public sealed class GClass316 : GClass304
{
	// Token: 0x060011A3 RID: 4515 RVA: 0x000119A5 File Offset: 0x0000FBA5
	public GClass316() : base(14)
	{
	}

	// Token: 0x060011A4 RID: 4516 RVA: 0x000119AF File Offset: 0x0000FBAF
	public UIntPtr GetUIntPtr0505_797()
	{
		return this.uIntPtr2;
	}

	// Token: 0x060011A5 RID: 4517 RVA: 0x000119B7 File Offset: 0x0000FBB7
	public void SetUIntPtr0505_798(UIntPtr uintptr_0)
	{
		this.uIntPtr2 = uintptr_0;
	}

	// Token: 0x060011A6 RID: 4518 RVA: 0x000119C0 File Offset: 0x0000FBC0
	public override GClass304 Method1138()
	{
		GClass316 gclass = new GClass316();
		gclass.SetUIntPtr0505_798(this.uIntPtr2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x060011A7 RID: 4519 RVA: 0x000119DF File Offset: 0x0000FBDF
	public override object Method1135()
	{
		return this.GetUIntPtr0505_797();
	}

	// Token: 0x060011A8 RID: 4520 RVA: 0x000119EC File Offset: 0x0000FBEC
	public override void Method1136(object object_0)
	{
		this.SetUIntPtr0505_798((UIntPtr)object_0);
	}

	// Token: 0x060011A9 RID: 4521 RVA: 0x0006DF38 File Offset: 0x0006C138
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		switch (gclass304_0.GetNumber0636_1112())
		{
		case 7:
			this.SetUIntPtr0505_798((UIntPtr)((GClass324)gclass304_0).GetValue0650_1133());
			return this;
		case 9:
			this.SetUIntPtr0505_798((UIntPtr)((uint)((GClass309)gclass304_0).GetUInt160074_195()));
			return this;
		case 10:
			this.SetUIntPtr0505_798(new UIntPtr(Convert.ToUInt64(((GClass320)gclass304_0).GetEnum0597_1005())));
			return this;
		case 11:
			this.SetUIntPtr0505_798((UIntPtr)((ulong)((GClass308)gclass304_0).GetAmount0028_108()));
			return this;
		case 14:
			this.SetUIntPtr0505_798(((GClass316)gclass304_0).GetUIntPtr0505_797());
			return this;
		case 15:
			this.SetUIntPtr0505_798((UIntPtr)((ulong)((long)((GClass315)gclass304_0).GetNumber0284_789())));
			return this;
		case 17:
			this.SetUIntPtr0505_798((UIntPtr)((GClass306)gclass304_0).GetNumber0023_90());
			return this;
		case 21:
			this.SetUIntPtr0505_798((UIntPtr)((GClass310)gclass304_0).GetNumber0087_234());
			return this;
		case 23:
			this.SetUIntPtr0505_798((UIntPtr)((uint)((GClass319)gclass304_0).GetByte0596_999()));
			return this;
		case 24:
			this.SetUIntPtr0505_798((UIntPtr)((ulong)((GClass305)gclass304_0).GetAmount0020_67()));
			return this;
		case 26:
			this.SetUIntPtr0505_798((UIntPtr)((ulong)((GClass307)gclass304_0).GetNumber0024_96()));
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x040008BB RID: 2235
	private UIntPtr uIntPtr2;
}
