using System;
using System.Runtime.InteropServices;

// Token: 0x02000C03 RID: 3075
[ComVisible(false)]
public static class GClass1574
{
	// Token: 0x060053C4 RID: 21444 RVA: 0x0020FA10 File Offset: 0x0020DC10
	public static bool smethod_0()
	{
		if (GClass1574.nullable_0 == null)
		{
			try
			{
				IntPtr procAddress = GClass1574.GetProcAddress(GClass1574.GetModuleHandle("ntdll.dll"), "wine_get_version");
				GClass1574.nullable_0 = new bool?(procAddress != IntPtr.Zero);
			}
			catch
			{
				GClass1574.nullable_0 = new bool?(true);
			}
		}
		return GClass1574.nullable_0.Value;
	}

	// Token: 0x060053C5 RID: 21445
	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr intptr_0, string string_0);

	// Token: 0x060053C6 RID: 21446
	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	private static extern IntPtr GetModuleHandle(string string_0);

	// Token: 0x060053C7 RID: 21447
	[DllImport("ntdll.dll", SetLastError = true)]
	private static extern uint RtlGetVersion(ref GClass1574.GStruct158 gstruct158_0);

	// Token: 0x04003F86 RID: 16262
	private static bool? nullable_0;

	// Token: 0x02000C04 RID: 3076
	public struct GStruct158
	{
		// Token: 0x04003F87 RID: 16263
		public uint uint_0;

		// Token: 0x04003F88 RID: 16264
		public uint uint_1;

		// Token: 0x04003F89 RID: 16265
		public uint uint_2;

		// Token: 0x04003F8A RID: 16266
		public uint uint_3;

		// Token: 0x04003F8B RID: 16267
		public uint uint_4;

		// Token: 0x04003F8C RID: 16268
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string string_0;

		// Token: 0x04003F8D RID: 16269
		public ushort ushort_0;

		// Token: 0x04003F8E RID: 16270
		public ushort ushort_1;

		// Token: 0x04003F8F RID: 16271
		public ushort ushort_2;

		// Token: 0x04003F90 RID: 16272
		public byte byte_0;

		// Token: 0x04003F91 RID: 16273
		public byte byte_1;
	}
}
