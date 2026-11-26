using System;
using System.Runtime.InteropServices;

// Token: 0x020002A3 RID: 675
[StructLayout(LayoutKind.Explicit)]
public struct GStruct50
{
	// Token: 0x040009A0 RID: 2464
	public static bool flag = new GStruct50
	{
		amount = 81679030f
	}.number == 1285278295U;

	// Token: 0x040009A1 RID: 2465
	[FieldOffset(0)]
	private uint number;

	// Token: 0x040009A2 RID: 2466
	[FieldOffset(0)]
	private float amount;
}
