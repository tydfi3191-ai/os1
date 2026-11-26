using System;
using System.Runtime.InteropServices;

// Token: 0x02000C16 RID: 3094
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct GStruct164
{
	// Token: 0x0600540E RID: 21518 RVA: 0x00039F56 File Offset: 0x00038156
	public static uint smethod_0()
	{
		return (uint)(Marshal.SizeOf(typeof(GStruct164)) | 65536);
	}

	// Token: 0x04003FBC RID: 16316
	public uint uint_0;

	// Token: 0x04003FBD RID: 16317
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
	public string string_0;

	// Token: 0x04003FBE RID: 16318
	public GEnum96 genum96_0;

	// Token: 0x04003FBF RID: 16319
	public uint uint_1;

	// Token: 0x04003FC0 RID: 16320
	public uint uint_2;

	// Token: 0x04003FC1 RID: 16321
	public uint uint_3;

	// Token: 0x04003FC2 RID: 16322
	public uint uint_4;

	// Token: 0x04003FC3 RID: 16323
	public uint uint_5;

	// Token: 0x04003FC4 RID: 16324
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
	public string string_1;

	// Token: 0x04003FC5 RID: 16325
	public uint uint_6;

	// Token: 0x04003FC6 RID: 16326
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
	public string string_2;
}
