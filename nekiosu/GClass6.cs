using System;
using System.Runtime.InteropServices;

// Token: 0x02000010 RID: 16
[ComVisible(false)]
[StructLayout(LayoutKind.Sequential)]
public sealed class GClass6
{
	// Token: 0x0600003D RID: 61 RVA: 0x000069B6 File Offset: 0x00004BB6
	public GClass6()
	{
		this.amount6 = 1f;
		this._recoveredType03414809 = (GEnum0)(-1);
	}

	// Token: 0x0600003E RID: 62 RVA: 0x000069D0 File Offset: 0x00004BD0
	public GClass6(float float_0, float float_1, float float_2, float float_3, float float_4)
	{
		this.amount6 = 1f;
		this._recoveredType03414809 = (GEnum0)(-1);
		this.amount6 = float_0;
		this.amount7 = float_1;
		this.amount8 = float_2;
		this.amount9 = float_3;
		this.amount10 = float_4;
	}

	// Token: 0x0600003F RID: 63 RVA: 0x0003B36C File Offset: 0x0003956C
	public GClass6(float float_0, float float_1, float float_2, float float_3, float float_4, GEnum0 genum0_0)
	{
		this.amount6 = 1f;
		this._recoveredType03414809 = (GEnum0)(-1);
		this.amount6 = float_0;
		this.amount7 = float_1;
		this.amount8 = float_2;
		this.amount9 = float_3;
		this.amount10 = float_4;
		this._recoveredType03414809 = genum0_0;
	}

	// Token: 0x06000040 RID: 64 RVA: 0x00006A0F File Offset: 0x00004C0F
	public void Method6090()
	{
		this.amount6 = 0.92f;
		this.amount7 = 0.02f;
		this.amount8 = 0.01f;
		this.amount9 = 1f;
		this.amount10 = 0.5f;
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00006A48 File Offset: 0x00004C48
	public void Method6091()
	{
		this.amount6 = 0.94f;
		this.amount7 = 0.03f;
		this.amount8 = 0.01f;
		this.amount9 = 1f;
		this.amount10 = 0.35f;
	}

	// Token: 0x06000042 RID: 66 RVA: 0x00006A81 File Offset: 0x00004C81
	public void Method6092()
	{
		this.amount6 = 0.98f;
		this.amount7 = 0.04f;
		this.amount8 = 0.02f;
		this.amount9 = 2f;
		this.amount10 = 0.2f;
	}

	// Token: 0x04000027 RID: 39
	public float amount6;

	// Token: 0x04000028 RID: 40
	public float amount7;

	// Token: 0x04000029 RID: 41
	public float amount8;

	// Token: 0x0400002A RID: 42
	public float amount9;

	// Token: 0x0400002B RID: 43
	public float amount10;

	// Token: 0x0400002C RID: 44
	public GEnum0 _recoveredType03414809;
}
