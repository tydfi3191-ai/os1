using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

// Token: 0x02000C2B RID: 3115
public sealed class GClass1592
{
	// Token: 0x06005449 RID: 21577
	[DllImport("hid.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern void HidD_GetHidGuid(out Guid guid_0);

	// Token: 0x0600544A RID: 21578
	[DllImport("hid.dll")]
	public static extern bool HidD_GetAttributes(IntPtr intptr_0, ref GClass1592.GStruct168 gstruct168_0);

	// Token: 0x0600544B RID: 21579
	[DllImport("hid.dll")]
	internal static extern bool HidD_SetOutputReport(IntPtr intptr_0, byte[] byte_0, uint uint_0);

	// Token: 0x0600544C RID: 21580
	[DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern IntPtr SetupDiGetClassDevs(ref Guid guid_0, [MarshalAs(UnmanagedType.LPTStr)] string string_0, IntPtr intptr_0, uint uint_0);

	// Token: 0x0600544D RID: 21581
	[DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern bool SetupDiEnumDeviceInterfaces(IntPtr intptr_0, IntPtr intptr_1, ref Guid guid_0, int int_0, ref GClass1592.GStruct171 gstruct171_0);

	// Token: 0x0600544E RID: 21582
	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr intptr_0, ref GClass1592.GStruct171 gstruct171_0, IntPtr intptr_1, uint uint_0, out uint uint_1, IntPtr intptr_2);

	// Token: 0x0600544F RID: 21583
	[DllImport("setupapi.dll", SetLastError = true)]
	public static extern bool SetupDiGetDeviceInterfaceDetail(IntPtr intptr_0, ref GClass1592.GStruct171 gstruct171_0, ref GClass1592.GStruct170 gstruct170_0, uint uint_0, out uint uint_1, IntPtr intptr_1);

	// Token: 0x06005450 RID: 21584
	[DllImport("setupapi.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern ushort SetupDiDestroyDeviceInfoList(IntPtr intptr_0);

	// Token: 0x06005451 RID: 21585
	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern SafeFileHandle CreateFile(string string_0, [MarshalAs(UnmanagedType.U4)] FileAccess fileAccess_0, [MarshalAs(UnmanagedType.U4)] FileShare fileShare_0, IntPtr intptr_0, [MarshalAs(UnmanagedType.U4)] FileMode fileMode_0, [MarshalAs(UnmanagedType.U4)] GClass1592.GEnum246 genum246_0, IntPtr intptr_1);

	// Token: 0x06005452 RID: 21586
	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool CloseHandle(IntPtr intptr_0);

	// Token: 0x02000C2C RID: 3116
	public struct GStruct168
	{
		// Token: 0x0400405D RID: 16477
		public int int_0;

		// Token: 0x0400405E RID: 16478
		public short short_0;

		// Token: 0x0400405F RID: 16479
		public short short_1;

		// Token: 0x04004060 RID: 16480
		public short short_2;
	}

	// Token: 0x02000C2D RID: 3117
	public enum GEnum246 : uint
	{

	}

	// Token: 0x02000C2E RID: 3118
	public struct GStruct169
	{
		// Token: 0x04004062 RID: 16482
		public uint uint_0;

		// Token: 0x04004063 RID: 16483
		public Guid guid_0;

		// Token: 0x04004064 RID: 16484
		public uint uint_1;

		// Token: 0x04004065 RID: 16485
		public IntPtr intptr_0;
	}

	// Token: 0x02000C2F RID: 3119
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct GStruct170
	{
		// Token: 0x04004066 RID: 16486
		public uint uint_0;

		// Token: 0x04004067 RID: 16487
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string string_0;
	}

	// Token: 0x02000C30 RID: 3120
	public struct GStruct171
	{
		// Token: 0x04004068 RID: 16488
		public int int_0;

		// Token: 0x04004069 RID: 16489
		public Guid guid_0;

		// Token: 0x0400406A RID: 16490
		public int int_1;

		// Token: 0x0400406B RID: 16491
		public IntPtr intptr_0;
	}
}
