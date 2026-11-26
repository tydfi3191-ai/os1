using System;
using System.Runtime.InteropServices;

// Token: 0x02000011 RID: 17
[ComVisible(false)]
[StructLayout(LayoutKind.Sequential)]
public sealed class GClass7
{
	// Token: 0x06000043 RID: 67 RVA: 0x00006ABA File Offset: 0x00004CBA
	public GClass7()
	{
		this._recoveredType03415541 = (GEnum0)(-1);
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00006AC9 File Offset: 0x00004CC9
	public GClass7(float float_0, float float_1, float float_2, float float_3, float float_4, float float_5)
	{
		this._recoveredType03415541 = (GEnum0)(-1);
		this.amount7 = float_0;
		this.amount8 = float_1;
		this.amount9 = float_2;
		this.amount10 = float_3;
		this.amount11 = float_4;
		this.amount12 = float_5;
	}

	// Token: 0x06000045 RID: 69 RVA: 0x0003B3C0 File Offset: 0x000395C0
	public GClass7(float float_0, float float_1, float float_2, float float_3, float float_4, float float_5, GEnum0 genum0_0)
	{
		this._recoveredType03415541 = (GEnum0)(-1);
		this.amount7 = float_0;
		this.amount8 = float_1;
		this.amount9 = float_2;
		this.amount10 = float_3;
		this.amount11 = float_4;
		this.amount12 = float_5;
		this._recoveredType03415541 = genum0_0;
	}

	// Token: 0x06000046 RID: 70 RVA: 0x0003B410 File Offset: 0x00039610
	public void Method6979()
	{
		this.amount7 = 1f;
		this.amount8 = 0.35f;
		this.amount9 = 0.5f;
		this.amount10 = 1f;
		this.amount11 = 5f;
		this.amount12 = 1f;
	}

	// Token: 0x06000047 RID: 71 RVA: 0x0003B460 File Offset: 0x00039660
	public void Method6980()
	{
		this.amount7 = 0.7f;
		this.amount8 = 0.25f;
		this.amount9 = 0.5f;
		this.amount10 = 1f;
		this.amount11 = 200f;
		this.amount12 = 50f;
	}

	// Token: 0x06000048 RID: 72 RVA: 0x0003B4B0 File Offset: 0x000396B0
	public void Method6981()
	{
		this.amount7 = 0.9f;
		this.amount8 = 0.45f;
		this.amount9 = 0.5f;
		this.amount10 = 1f;
		this.amount11 = 100f;
		this.amount12 = 25f;
	}

	// Token: 0x06000049 RID: 73 RVA: 0x0003B500 File Offset: 0x00039700
	public void Method6982()
	{
		this.amount7 = 0.9f;
		this.amount8 = 0.35f;
		this.amount9 = 0.5f;
		this.amount10 = 1f;
		this.amount11 = 50f;
		this.amount12 = 200f;
	}

	// Token: 0x0600004A RID: 74 RVA: 0x0003B550 File Offset: 0x00039750
	public void Method6983()
	{
		this.amount7 = 0.9f;
		this.amount8 = 0.35f;
		this.amount9 = 0.5f;
		this.amount10 = 1f;
		this.amount11 = 400f;
		this.amount12 = 200f;
	}

	// Token: 0x0600004B RID: 75 RVA: 0x0003B5A0 File Offset: 0x000397A0
	public void Method6984()
	{
		this.amount7 = 0.9f;
		this.amount8 = -0.2f;
		this.amount9 = 0.5f;
		this.amount10 = 1f;
		this.amount11 = 400f;
		this.amount12 = 400f;
	}

	// Token: 0x0600004C RID: 76 RVA: 0x0003B5F0 File Offset: 0x000397F0
	public void Method6985()
	{
		this.amount7 = 0.9f;
		this.amount8 = -0.4f;
		this.amount9 = 0.5f;
		this.amount10 = 1f;
		this.amount11 = 2f;
		this.amount12 = 1f;
	}

	// Token: 0x0600004D RID: 77 RVA: 0x0003B640 File Offset: 0x00039840
	public void Method6986()
	{
		this.amount7 = 0.3f;
		this.amount8 = 0.4f;
		this.amount9 = 0.5f;
		this.amount10 = 1f;
		this.amount11 = 10f;
		this.amount12 = 5f;
	}

	// Token: 0x0400002D RID: 45
	public float amount7;

	// Token: 0x0400002E RID: 46
	public float amount8;

	// Token: 0x0400002F RID: 47
	public float amount9;

	// Token: 0x04000030 RID: 48
	public float amount10;

	// Token: 0x04000031 RID: 49
	public float amount11;

	// Token: 0x04000032 RID: 50
	public float amount12;

	// Token: 0x04000033 RID: 51
	public GEnum0 _recoveredType03415541;
}
