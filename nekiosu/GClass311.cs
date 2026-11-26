using System;

// Token: 0x02000237 RID: 567
public sealed class GClass311 : GClass304
{
	// Token: 0x0600117F RID: 4479 RVA: 0x0001181D File Offset: 0x0000FA1D
	public GClass311() : base(22)
	{
	}

	// Token: 0x06001180 RID: 4480 RVA: 0x00011827 File Offset: 0x0000FA27
	public IntPtr GetIntPtr0108_295()
	{
		return this.intPtr2;
	}

	// Token: 0x06001181 RID: 4481 RVA: 0x0001182F File Offset: 0x0000FA2F
	public void SetIntPtr0108_296(IntPtr intptr_0)
	{
		this.intPtr2 = intptr_0;
	}

	// Token: 0x06001182 RID: 4482 RVA: 0x00011838 File Offset: 0x0000FA38
	public override GClass304 Method1138()
	{
		GClass311 gclass = new GClass311();
		gclass.SetIntPtr0108_296(this.intPtr2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x00011857 File Offset: 0x0000FA57
	public override object Method1135()
	{
		return this.GetIntPtr0108_295();
	}

	// Token: 0x06001184 RID: 4484 RVA: 0x00011864 File Offset: 0x0000FA64
	public override void Method1136(object object_0)
	{
		this.SetIntPtr0108_296((IntPtr)object_0);
	}

	// Token: 0x06001185 RID: 4485 RVA: 0x0006D564 File Offset: 0x0006B764
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		switch (gclass304_0.GetNumber0636_1112())
		{
		case 7:
			this.SetIntPtr0108_296((IntPtr)((GClass324)gclass304_0).GetValue0650_1133());
			return this;
		case 9:
			this.SetIntPtr0108_296((IntPtr)((int)((GClass309)gclass304_0).GetUInt160074_195()));
			return this;
		case 10:
			this.SetIntPtr0108_296(new IntPtr(Convert.ToInt64(((GClass320)gclass304_0).GetEnum0597_1005())));
			return this;
		case 11:
			this.SetIntPtr0108_296((IntPtr)((long)((GClass308)gclass304_0).GetAmount0028_108()));
			return this;
		case 12:
		{
			GClass322 gclass = (GClass322)gclass304_0;
			this.SetIntPtr0108_296(gclass.Method1088());
			return this;
		}
		case 15:
			this.SetIntPtr0108_296((IntPtr)((GClass315)gclass304_0).GetNumber0284_789());
			return this;
		case 17:
			this.SetIntPtr0108_296((IntPtr)((long)((GClass306)gclass304_0).GetNumber0023_90()));
			return this;
		case 18:
			this.SetIntPtr0108_296((IntPtr)((int)((GClass312)gclass304_0).GetSByte0149_302()));
			return this;
		case 20:
			this.SetIntPtr0108_296((IntPtr)((int)((GClass314)gclass304_0).GetInt160253_734()));
			return this;
		case 21:
			this.SetIntPtr0108_296((IntPtr)((long)((ulong)((GClass310)gclass304_0).GetNumber0087_234())));
			return this;
		case 22:
			this.SetIntPtr0108_296(((GClass311)gclass304_0).GetIntPtr0108_295());
			return this;
		case 23:
			this.SetIntPtr0108_296((IntPtr)((int)((GClass319)gclass304_0).GetByte0596_999()));
			return this;
		case 24:
			this.SetIntPtr0108_296((IntPtr)((long)((GClass305)gclass304_0).GetAmount0020_67()));
			return this;
		case 26:
			this.SetIntPtr0108_296((IntPtr)((GClass307)gclass304_0).GetNumber0024_96());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x040008B6 RID: 2230
	private IntPtr intPtr2;
}
