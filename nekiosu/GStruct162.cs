using System;
using System.Runtime.InteropServices;

// Token: 0x02000C14 RID: 3092
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 8)]
public struct GStruct162
{
	// Token: 0x0600540C RID: 21516 RVA: 0x00039F28 File Offset: 0x00038128
	public static uint smethod_0()
	{
		return (uint)(Marshal.SizeOf(typeof(GStruct162)) | 131072);
	}

	// Token: 0x04003FB0 RID: 16304
	public uint uint_0;

	// Token: 0x04003FB1 RID: 16305
	public uint uint_1;

	// Token: 0x04003FB2 RID: 16306
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
	public string string_0;

	// Token: 0x04003FB3 RID: 16307
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
	public string string_1;

	// Token: 0x04003FB4 RID: 16308
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
	public string string_2;

	// Token: 0x04003FB5 RID: 16309
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
	public string string_3;
}
