using System;
using System.Runtime.InteropServices;

// Token: 0x0200000D RID: 13
[ComVisible(false)]
[StructLayout(LayoutKind.Sequential)]
public sealed class GClass3
{
	// Token: 0x06000032 RID: 50 RVA: 0x0000684E File Offset: 0x00004A4E
	public GClass3()
	{
		this.number2 = 1200;
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00006861 File Offset: 0x00004A61
	public GClass3(float float_0, int int_0)
	{
		this.number2 = 1200;
		this.amount2 = float_0;
		this.number2 = int_0;
	}

	// Token: 0x04000019 RID: 25
	public float amount2;

	// Token: 0x0400001A RID: 26
	public int number2;
}
