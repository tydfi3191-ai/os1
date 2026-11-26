using System;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x02000C25 RID: 3109
public static class GClass1589
{
	// Token: 0x06005437 RID: 21559
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	internal static extern IntPtr SendMessage(IntPtr intptr_0, uint uint_0, IntPtr intptr_1, IntPtr intptr_2);

	// Token: 0x06005438 RID: 21560
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	internal static extern bool PostMessage(IntPtr intptr_0, uint uint_0, long long_0, long long_1);

	// Token: 0x06005439 RID: 21561
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll")]
	private static extern IntPtr FindWindowExA(IntPtr intptr_0, IntPtr intptr_1, string string_0, string string_1);

	// Token: 0x0600543A RID: 21562 RVA: 0x00006E54 File Offset: 0x00005054
	internal static void smethod_0(bool bool_0, string string_0, string string_1, string string_2, string string_3)
	{
	}

	// Token: 0x0600543B RID: 21563 RVA: 0x00006E54 File Offset: 0x00005054
	internal static void smethod_1(bool bool_0, string string_0, string string_1, string string_2, string string_3)
	{
	}

	// Token: 0x0600543C RID: 21564 RVA: 0x00006E54 File Offset: 0x00005054
	internal static void smethod_2(bool bool_0, string string_0, string string_1, string string_2, string string_3)
	{
	}

	// Token: 0x02000C26 RID: 3110
	public struct GStruct166
	{
		// Token: 0x04004050 RID: 16464
		public IntPtr intptr_0;

		// Token: 0x04004051 RID: 16465
		public int int_0;

		// Token: 0x04004052 RID: 16466
		public IntPtr intptr_1;
	}
}
