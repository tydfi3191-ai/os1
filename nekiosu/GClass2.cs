using System;
using System.Runtime.InteropServices;

// Token: 0x0200000C RID: 12
[ComVisible(false)]
[StructLayout(LayoutKind.Sequential)]
public sealed class GClass2
{
	// Token: 0x0600002B RID: 43 RVA: 0x0000679E File Offset: 0x0000499E
	public GClass2()
	{
		this._recoveredType03412942 = (GEnum0)(-1);
	}

	// Token: 0x0600002C RID: 44 RVA: 0x000067AD File Offset: 0x000049AD
	public GClass2(float float_0, float float_1)
	{
		this._recoveredType03412942 = (GEnum0)(-1);
		this.amount3 = float_0;
		this.amount4 = float_1;
	}

	// Token: 0x0600002D RID: 45 RVA: 0x000067CA File Offset: 0x000049CA
	public GClass2(float float_0, float float_1, GEnum0 genum0_0)
	{
		this._recoveredType03412942 = (GEnum0)(-1);
		this.amount3 = float_0;
		this.amount4 = float_1;
		this._recoveredType03412942 = genum0_0;
	}

	// Token: 0x0600002E RID: 46 RVA: 0x000067EE File Offset: 0x000049EE
	public void Method3734()
	{
		this.amount3 = -0.5f;
		this.amount4 = 0.5f;
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00006806 File Offset: 0x00004A06
	public void Method3735()
	{
		this.amount3 = 0.799f;
		this.amount4 = 0.2f;
	}

	// Token: 0x06000030 RID: 48 RVA: 0x0000681E File Offset: 0x00004A1E
	public void Method3736()
	{
		this.amount3 = 0.6f;
		this.amount4 = 0.05f;
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00006836 File Offset: 0x00004A36
	public void Method3737()
	{
		this.amount3 = 0.599f;
		this.amount4 = 1.3f;
	}

	// Token: 0x04000016 RID: 22
	public float amount3;

	// Token: 0x04000017 RID: 23
	public float amount4;

	// Token: 0x04000018 RID: 24
	public GEnum0 _recoveredType03412942;
}
