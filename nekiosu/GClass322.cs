using System;
using System.Reflection;

// Token: 0x02000243 RID: 579
public sealed class GClass322 : GClass304
{
	// Token: 0x060011CF RID: 4559 RVA: 0x00011BD9 File Offset: 0x0000FDD9
	public GClass322() : base(12)
	{
	}

	// Token: 0x060011D0 RID: 4560 RVA: 0x00011BE3 File Offset: 0x0000FDE3
	public MethodBase GetMethodBase0628_1086()
	{
		return this.methodBase2;
	}

	// Token: 0x060011D1 RID: 4561 RVA: 0x00011BEB File Offset: 0x0000FDEB
	public void SetMethodBase0628_1087(MethodBase methodBase_0)
	{
		this.methodBase2 = methodBase_0;
	}

	// Token: 0x060011D2 RID: 4562 RVA: 0x0006E904 File Offset: 0x0006CB04
	public IntPtr Method1088()
	{
		return this.GetMethodBase0628_1086().MethodHandle.GetFunctionPointer();
	}

	// Token: 0x060011D3 RID: 4563 RVA: 0x00011BF4 File Offset: 0x0000FDF4
	public override object Method1135()
	{
		return this.GetMethodBase0628_1086();
	}

	// Token: 0x060011D4 RID: 4564 RVA: 0x00011BFC File Offset: 0x0000FDFC
	public override void Method1136(object object_0)
	{
		this.SetMethodBase0628_1087((MethodBase)object_0);
	}

	// Token: 0x060011D5 RID: 4565 RVA: 0x00011C0A File Offset: 0x0000FE0A
	public override GClass304 Method1137(GClass304 gclass304_0)
	{
		base.SetType0637_1116(gclass304_0.GetType0637_1115());
		if (gclass304_0.GetNumber0636_1112() == 12)
		{
			this.SetMethodBase0628_1087(((GClass322)gclass304_0).GetMethodBase0628_1086());
			return this;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x060011D6 RID: 4566 RVA: 0x00011C3C File Offset: 0x0000FE3C
	public override GClass304 Method1138()
	{
		GClass322 gclass = new GClass322();
		gclass.SetMethodBase0628_1087(this.methodBase2);
		gclass.SetType0637_1116(base.GetType0637_1115());
		return gclass;
	}

	// Token: 0x040008C3 RID: 2243
	private MethodBase methodBase2;
}
