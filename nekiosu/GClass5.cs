using System;
using System.Runtime.InteropServices;

// Token: 0x0200000F RID: 15
[ComVisible(false)]
[StructLayout(LayoutKind.Sequential)]
public sealed class GClass5
{
	// Token: 0x06000037 RID: 55 RVA: 0x000068BD File Offset: 0x00004ABD
	public GClass5()
	{
		this._recoveredType03414498 = (GEnum0)(-1);
	}

	// Token: 0x06000038 RID: 56 RVA: 0x000068CC File Offset: 0x00004ACC
	public GClass5(float float_0, float float_1, float float_2, float float_3)
	{
		this._recoveredType03414498 = (GEnum0)(-1);
		this.amount5 = float_0;
		this.amount6 = float_1;
		this.amount7 = float_2;
		this.amount8 = float_3;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x000068F8 File Offset: 0x00004AF8
	public GClass5(float float_0, float float_1, float float_2, float float_3, GEnum0 genum0_0)
	{
		this._recoveredType03414498 = (GEnum0)(-1);
		this.amount5 = float_0;
		this.amount6 = float_1;
		this.amount7 = float_2;
		this.amount8 = float_3;
		this._recoveredType03414498 = genum0_0;
	}

	// Token: 0x0600003A RID: 58 RVA: 0x0000692C File Offset: 0x00004B2C
	public void Method5669()
	{
		this.amount5 = 0.999f;
		this.amount6 = 0.999f;
		this.amount7 = 0f;
		this.amount8 = 0.2f;
	}

	// Token: 0x0600003B RID: 59 RVA: 0x0000695A File Offset: 0x00004B5A
	public void Method5670()
	{
		this.amount5 = 0.999f;
		this.amount6 = 0.999f;
		this.amount7 = 0.7f;
		this.amount8 = 0.5f;
	}

	// Token: 0x0600003C RID: 60 RVA: 0x00006988 File Offset: 0x00004B88
	public void Method5671()
	{
		this.amount5 = 0.999f;
		this.amount6 = 0.999f;
		this.amount7 = -0.7f;
		this.amount8 = 0.8f;
	}

	// Token: 0x04000022 RID: 34
	public float amount5;

	// Token: 0x04000023 RID: 35
	public float amount6;

	// Token: 0x04000024 RID: 36
	public float amount7;

	// Token: 0x04000025 RID: 37
	public float amount8;

	// Token: 0x04000026 RID: 38
	public GEnum0 _recoveredType03414498;
}
