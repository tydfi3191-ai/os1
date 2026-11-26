using System;
using System.Runtime.InteropServices;

// Token: 0x0200000E RID: 14
[ComVisible(false)]
[StructLayout(LayoutKind.Sequential)]
public sealed class GClass4
{
	// Token: 0x06000034 RID: 52 RVA: 0x00006882 File Offset: 0x00004A82
	public GClass4()
	{
		this.amount6 = 44100f;
		this.amount7 = 1f;
		this.amount8 = 0.1f;
		this.amount9 = 1000f;
		this._recoveredType03414093 = (GEnum0)(-1);
	}

	// Token: 0x06000035 RID: 53 RVA: 0x0003B27C File Offset: 0x0003947C
	public GClass4(int int_0, float float_0, float float_1, float float_2, float float_3, float float_4)
	{
		this.amount6 = 44100f;
		this.amount7 = 1f;
		this.amount8 = 0.1f;
		this.amount9 = 1000f;
		this._recoveredType03414093 = (GEnum0)(-1);
		this.number2 = int_0;
		this.amount6 = float_0;
		this.amount7 = float_1;
		this.amount8 = float_2;
		this.amount9 = float_3;
		this.amount10 = float_4;
	}

	// Token: 0x06000036 RID: 54 RVA: 0x0003B2F0 File Offset: 0x000394F0
	public GClass4(int int_0, float float_0, float float_1, float float_2, float float_3, float float_4, GEnum0 genum0_0)
	{
		this.amount6 = 44100f;
		this.amount7 = 1f;
		this.amount8 = 0.1f;
		this.amount9 = 1000f;
		this._recoveredType03414093 = (GEnum0)(-1);
		this.number2 = int_0;
		this.amount6 = float_0;
		this.amount7 = float_1;
		this.amount8 = float_2;
		this.amount9 = float_3;
		this.amount10 = float_4;
		this._recoveredType03414093 = genum0_0;
	}

	// Token: 0x0400001B RID: 27
	public int number2;

	// Token: 0x0400001C RID: 28
	public float amount6;

	// Token: 0x0400001D RID: 29
	public float amount7;

	// Token: 0x0400001E RID: 30
	public float amount8;

	// Token: 0x0400001F RID: 31
	public float amount9;

	// Token: 0x04000020 RID: 32
	public float amount10;

	// Token: 0x04000021 RID: 33
	public GEnum0 _recoveredType03414093;
}
