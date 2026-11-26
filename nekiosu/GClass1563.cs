using System;
using System.Runtime.InteropServices;

// Token: 0x02000BF2 RID: 3058
public sealed class GClass1563
{
	// Token: 0x06005376 RID: 21366
	[DllImport("libdl.dylib")]
	private static extern bool NSIsSymbolNameDefined(string string_0);

	// Token: 0x06005377 RID: 21367
	[DllImport("libdl.dylib")]
	private static extern bool NSIsSymbolNameDefined(IntPtr intptr_0);

	// Token: 0x06005378 RID: 21368
	[DllImport("libdl.dylib")]
	private static extern IntPtr NSLookupAndBindSymbol(string string_0);

	// Token: 0x06005379 RID: 21369
	[DllImport("libdl.dylib")]
	private static extern IntPtr NSLookupAndBindSymbol(IntPtr intptr_0);

	// Token: 0x0600537A RID: 21370
	[DllImport("libdl.dylib")]
	private static extern IntPtr NSAddressOfSymbol(IntPtr intptr_0);

	// Token: 0x0600537B RID: 21371
	[DllImport("libdl.dylib")]
	private static extern IntPtr dlopen(string string_0, int int_0);

	// Token: 0x0600537C RID: 21372
	[DllImport("libdl.dylib")]
	private static extern int dlclose(IntPtr intptr_0);

	// Token: 0x0600537D RID: 21373
	[DllImport("libdl.dylib")]
	private static extern IntPtr dlsym(IntPtr intptr_0, string string_0);

	// Token: 0x0600537E RID: 21374 RVA: 0x0020F62C File Offset: 0x0020D82C
	public static IntPtr smethod_0(string string_0)
	{
		IntPtr intPtr = Marshal.AllocHGlobal(string_0.Length + 2);
		IntPtr result;
		try
		{
			Marshal.WriteByte(intPtr, 95);
			for (int i = 0; i < string_0.Length; i++)
			{
				Marshal.WriteByte(intPtr, i + 1, (byte)string_0[i]);
			}
			Marshal.WriteByte(intPtr, string_0.Length + 1, 0);
			result = GClass1563.smethod_1(intPtr);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
		return result;
	}

	// Token: 0x0600537F RID: 21375 RVA: 0x0020F6A4 File Offset: 0x0020D8A4
	public static IntPtr smethod_1(IntPtr intptr_0)
	{
		IntPtr intPtr = IntPtr.Zero;
		if (GClass1563.NSIsSymbolNameDefined(intptr_0))
		{
			intPtr = GClass1563.NSLookupAndBindSymbol(intptr_0);
			if (intPtr != IntPtr.Zero)
			{
				intPtr = GClass1563.NSAddressOfSymbol(intPtr);
			}
		}
		return intPtr;
	}
}
