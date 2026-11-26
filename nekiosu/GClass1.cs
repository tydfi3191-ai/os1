using System;
using System.Runtime.InteropServices;

// Token: 0x0200000B RID: 11
[ComVisible(false)]
[StructLayout(LayoutKind.Sequential)]
public sealed class GClass1
{
	// Token: 0x06000024 RID: 36 RVA: 0x00006753 File Offset: 0x00004953
	public GClass1()
	{
		this._recoveredType03412928 = (GEnum0)(-1);
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00006762 File Offset: 0x00004962
	public GClass1(float float_0, float float_1, float float_2, float float_3, float float_4, float float_5)
	{
		this._recoveredType03412928 = (GEnum0)(-1);
		this.amount7 = float_0;
		this.amount8 = float_1;
		this.amount9 = float_2;
		this.amount10 = float_3;
		this.amount11 = float_4;
		this.amount12 = float_5;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x0003B0EC File Offset: 0x000392EC
	public GClass1(float float_0, float float_1, float float_2, float float_3, float float_4, float float_5, GEnum0 genum0_0)
	{
		this._recoveredType03412928 = (GEnum0)(-1);
		this.amount7 = float_0;
		this.amount8 = float_1;
		this.amount9 = float_2;
		this.amount10 = float_3;
		this.amount11 = float_4;
		this.amount12 = float_5;
		this._recoveredType03412928 = genum0_0;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x0003B13C File Offset: 0x0003933C
	public void Method3702()
	{
		this.amount7 = -1f;
		this.amount8 = 1f;
		this.amount9 = 0.06f;
		this.amount10 = 0.2f;
		this.amount11 = 6f;
		this.amount12 = 100f;
	}

	// Token: 0x06000028 RID: 40 RVA: 0x0003B18C File Offset: 0x0003938C
	public void Method3703()
	{
		this.amount7 = 0.5f;
		this.amount8 = 1.5f;
		this.amount9 = 0.5f;
		this.amount10 = 2f;
		this.amount11 = 4.3f;
		this.amount12 = 50f;
	}

	// Token: 0x06000029 RID: 41 RVA: 0x0003B1DC File Offset: 0x000393DC
	public void Method3704()
	{
		this.amount7 = 0.5f;
		this.amount8 = 1.5f;
		this.amount9 = 0.5f;
		this.amount10 = 5f;
		this.amount11 = 5.3f;
		this.amount12 = 50f;
	}

	// Token: 0x0600002A RID: 42 RVA: 0x0003B22C File Offset: 0x0003942C
	public void Method3705()
	{
		this.amount7 = 0.5f;
		this.amount8 = 1.5f;
		this.amount9 = 0.5f;
		this.amount10 = 5f;
		this.amount11 = 4.3f;
		this.amount12 = 500f;
	}

	// Token: 0x0400000F RID: 15
	public float amount7;

	// Token: 0x04000010 RID: 16
	public float amount8;

	// Token: 0x04000011 RID: 17
	public float amount9;

	// Token: 0x04000012 RID: 18
	public float amount10;

	// Token: 0x04000013 RID: 19
	public float amount11;

	// Token: 0x04000014 RID: 20
	public float amount12;

	// Token: 0x04000015 RID: 21
	public GEnum0 _recoveredType03412928;
}
