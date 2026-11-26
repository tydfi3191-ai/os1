using System;
using System.Runtime.InteropServices;

// Token: 0x02000C15 RID: 3093
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 8)]
public struct GStruct163
{
	// Token: 0x0600540D RID: 21517 RVA: 0x00039F3F File Offset: 0x0003813F
	public static uint smethod_0()
	{
		return (uint)(Marshal.SizeOf(typeof(GStruct163)) | 65536);
	}

	// Token: 0x04003FB6 RID: 16310
	public uint uint_0;

	// Token: 0x04003FB7 RID: 16311
	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 2048)]
	public string string_0;

	// Token: 0x04003FB8 RID: 16312
	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
	public uint[] uint_1;

	// Token: 0x04003FB9 RID: 16313
	public uint uint_2;

	// Token: 0x04003FBA RID: 16314
	public uint uint_3;

	// Token: 0x04003FBB RID: 16315
	public uint uint_4;
}
