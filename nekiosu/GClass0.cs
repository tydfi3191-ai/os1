using System;
using System.Runtime.InteropServices;

// Token: 0x0200000A RID: 10
[ComVisible(false)]
[StructLayout(LayoutKind.Sequential)]
public sealed class GClass0
{
	// Token: 0x06000021 RID: 33 RVA: 0x000066F0 File Offset: 0x000048F0
	public GClass0()
	{
		this._recoveredType03412842 = (GEnum0)(-1);
		this.amount2 = 1f;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x0000670A File Offset: 0x0000490A
	public GClass0(float float_0)
	{
		this._recoveredType03412842 = (GEnum0)(-1);
		this.amount2 = 1f;
		this.amount2 = float_0;
	}

	// Token: 0x06000023 RID: 35 RVA: 0x0000672B File Offset: 0x0000492B
	public GClass0(float float_0, GEnum0 genum0_0)
	{
		this._recoveredType03412842 = (GEnum0)(-1);
		this.amount2 = 1f;
		this.amount2 = float_0;
		this._recoveredType03412842 = genum0_0;
	}

	// Token: 0x0400000D RID: 13
	public GEnum0 _recoveredType03412842;

	// Token: 0x0400000E RID: 14
	public float amount2;
}
