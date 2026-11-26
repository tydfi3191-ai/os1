using System;
using System.Runtime.InteropServices;

// Token: 0x02000012 RID: 18
[ComVisible(false)]
[StructLayout(LayoutKind.Sequential)]
public sealed class GClass8
{
	// Token: 0x0600004E RID: 78 RVA: 0x00006B05 File Offset: 0x00004D05
	public GClass8()
	{
		this.number2 = 1200;
	}

	// Token: 0x0600004F RID: 79 RVA: 0x00006B18 File Offset: 0x00004D18
	public GClass8(float float_0, int int_0)
	{
		this.number2 = 1200;
		this.amount2 = float_0;
		this.number2 = int_0;
	}

	// Token: 0x04000034 RID: 52
	public float amount2;

	// Token: 0x04000035 RID: 53
	public int number2;
}
