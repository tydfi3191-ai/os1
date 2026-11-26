using System;
using System.Runtime.InteropServices;

// Token: 0x020002A7 RID: 679
[StructLayout(LayoutKind.Explicit)]
public struct GStruct51
{
	// Token: 0x040009B0 RID: 2480
	public static bool flag = new GStruct51
	{
		amount = 2.584282340946878E+43
	}.number == 5256416082139472972UL;

	// Token: 0x040009B1 RID: 2481
	[FieldOffset(0)]
	private ulong number;

	// Token: 0x040009B2 RID: 2482
	[FieldOffset(0)]
	private double amount;
}
