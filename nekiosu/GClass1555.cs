using System;
using System.Runtime.InteropServices;

// Token: 0x02000BE8 RID: 3048
public sealed class GClass1555
{
	// Token: 0x06005346 RID: 21318
	[DllImport("/System/Library/Frameworks/Carbon.framework/Versions/Current/Carbon")]
	internal static extern GEnum235 DMGetGDeviceByDisplayID(IntPtr intptr_0, out IntPtr intptr_1, bool bool_0);

	// Token: 0x06005347 RID: 21319
	[DllImport("/System/Library/Frameworks/Carbon.framework/Versions/Current/Carbon")]
	private static extern IntPtr GetControlBounds(IntPtr intptr_0, out GStruct159 gstruct159_0);

	// Token: 0x06005348 RID: 21320 RVA: 0x0020EDB4 File Offset: 0x0020CFB4
	internal static GStruct159 smethod_0(IntPtr intptr_0)
	{
		GStruct159 result;
		GClass1555.GetControlBounds(intptr_0, out result);
		return result;
	}

	// Token: 0x06005349 RID: 21321
	[DllImport("/System/Library/Frameworks/Carbon.framework/Versions/Current/Carbon")]
	internal static extern IntPtr GetControlOwner(IntPtr intptr_0);

	// Token: 0x0600534A RID: 21322
	[DllImport("/System/Library/Frameworks/Carbon.framework/Versions/Current/Carbon")]
	internal static extern IntPtr GetWindowPort(IntPtr intptr_0);
}
