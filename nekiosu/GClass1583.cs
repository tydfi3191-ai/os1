using System;
using System.Runtime.InteropServices;

// Token: 0x02000C10 RID: 3088
public sealed class GClass1583
{
	// Token: 0x06005403 RID: 21507
	[DllImport("user32.dll", CharSet = CharSet.Ansi)]
	private static extern int SetWindowsHookExA(int int_1, GClass1583.GDelegate131 gdelegate131_0, IntPtr intptr_0, int int_2);

	// Token: 0x06005404 RID: 21508
	[DllImport("user32.dll")]
	private static extern int UnhookWindowsHookEx(int int_1);

	// Token: 0x06005405 RID: 21509
	[DllImport("user32.dll", CharSet = CharSet.Ansi)]
	private static extern int CallNextHookEx(int int_1, int int_2, int int_3, ref GClass1583.GStruct161 gstruct161_0);

	// Token: 0x04003FA9 RID: 16297
	internal static bool bool_0;

	// Token: 0x04003FAA RID: 16298
	private static int int_0;

	// Token: 0x02000C11 RID: 3089
	// (Invoke) Token: 0x06005408 RID: 21512
	public delegate int GDelegate131(int int_0, int int_1, ref GClass1583.GStruct161 gstruct161_0);

	// Token: 0x02000C12 RID: 3090
	public struct GStruct161
	{
		// Token: 0x04003FAB RID: 16299
		public int int_0;

		// Token: 0x04003FAC RID: 16300
		private int int_1;

		// Token: 0x04003FAD RID: 16301
		public int int_2;

		// Token: 0x04003FAE RID: 16302
		private int int_3;

		// Token: 0x04003FAF RID: 16303
		private int int_4;
	}
}
