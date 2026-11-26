using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

// Token: 0x02000BFA RID: 3066
public static class GClass1568
{
	// Token: 0x060053A0 RID: 21408
	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	internal static extern IntPtr GetProcAddress(IntPtr intptr_0, string string_0);

	// Token: 0x060053A1 RID: 21409
	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	public static extern IntPtr GetModuleHandle(string string_0);

	// Token: 0x060053A2 RID: 21410
	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool AllocConsole();

	// Token: 0x060053A3 RID: 21411
	[DllImport("user32.dll")]
	public static extern bool RegisterTouchWindow(IntPtr intptr_0, int int_0);

	// Token: 0x060053A4 RID: 21412
	[DllImport("kernel32.dll")]
	internal static extern ushort GlobalAddAtom(string string_0);

	// Token: 0x060053A5 RID: 21413
	[DllImport("kernel32.dll")]
	internal static extern ushort GlobalDeleteAtom(ushort ushort_0);

	// Token: 0x060053A6 RID: 21414
	[DllImport("user32.dll")]
	internal static extern int SetProp(IntPtr intptr_0, string string_0, int int_0);

	// Token: 0x060053A7 RID: 21415
	[DllImport("user32.dll")]
	internal static extern int RemoveProp(IntPtr intptr_0, string string_0);

	// Token: 0x060053A8 RID: 21416
	[DllImport("user32.dll")]
	public static extern int GetSystemMetrics(int int_0);

	// Token: 0x060053A9 RID: 21417
	[DllImport("user32.dll")]
	public static extern bool RegisterRawInputDevices([MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] GStruct175[] gstruct175_0, int int_0, int int_1);

	// Token: 0x060053AA RID: 21418
	[DllImport("user32.dll")]
	public static extern bool GetTouchInputInfo(IntPtr intptr_0, int int_0, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [Out] GStruct165[] gstruct165_0, int int_1);

	// Token: 0x060053AB RID: 21419
	[DllImport("user32.dll")]
	public static extern bool CloseTouchInputHandle(IntPtr intptr_0);

	// Token: 0x060053AC RID: 21420
	[DllImport("user32.dll")]
	public static extern int GetRawInputData(IntPtr intptr_0, GEnum237 genum237_0, out GStruct177 gstruct177_0, ref int int_0, int int_1);

	// Token: 0x060053AD RID: 21421
	[DllImport("user32.dll")]
	public static extern bool GetPointerInfo(int int_0, out GStruct174 gstruct174_0);

	// Token: 0x060053AE RID: 21422
	[DllImport("user32.dll", SetLastError = true)]
	private static extern int SetWindowLong(IntPtr intptr_0, GClass1568.GEnum239 genum239_0, int int_0);

	// Token: 0x060053AF RID: 21423
	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr SetWindowLongPtr(IntPtr intptr_0, GClass1568.GEnum239 genum239_0, IntPtr intptr_1);

	// Token: 0x060053B0 RID: 21424
	[DllImport("user32.dll")]
	public static extern long GetWindowLong(IntPtr intptr_0, GClass1568.GEnum239 genum239_0);

	// Token: 0x060053B1 RID: 21425
	[DllImport("user32.dll")]
	public static extern int SetWindowPos(IntPtr intptr_0, IntPtr intptr_1, int int_0, int int_1, int int_2, int int_3, int int_4);

	// Token: 0x060053B2 RID: 21426
	[DllImport("kernel32.dll")]
	public static extern uint SetThreadExecutionState(GClass1568.GEnum240 genum240_0);

	// Token: 0x060053B3 RID: 21427
	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetDiskFreeSpaceEx(string string_0, out ulong ulong_0, out ulong ulong_1, out ulong ulong_2);

	// Token: 0x02000BFB RID: 3067
	public static class GClass1569
	{
		// Token: 0x060053B4 RID: 21428 RVA: 0x00039D85 File Offset: 0x00037F85
		internal static GStruct83 smethod_0()
		{
			return new GStruct83(GClass1568.GetSystemMetrics(76), GClass1568.GetSystemMetrics(77), GClass1568.GetSystemMetrics(78), GClass1568.GetSystemMetrics(79));
		}

		// Token: 0x02000BFC RID: 3068
		public sealed class GClass1570 : NativeWindow
		{
			// Token: 0x060053B5 RID: 21429 RVA: 0x00039DA8 File Offset: 0x00037FA8
			internal GClass1570(IntPtr intptr_0)
			{
				base.AssignHandle(intptr_0);
			}

			// Token: 0x060053B6 RID: 21430 RVA: 0x0020F960 File Offset: 0x0020DB60
			internal void method_0(GDelegate132 gdelegate132_1)
			{
				GDelegate132 gdelegate = this.gdelegate132_0;
				GDelegate132 gdelegate2;
				do
				{
					gdelegate2 = gdelegate;
					GDelegate132 value = (GDelegate132)Delegate.Combine(gdelegate2, gdelegate132_1);
					gdelegate = Interlocked.CompareExchange<GDelegate132>(ref this.gdelegate132_0, value, gdelegate2);
				}
				while (gdelegate != gdelegate2);
			}

			// Token: 0x060053B7 RID: 21431 RVA: 0x00039DB7 File Offset: 0x00037FB7
			internal void method_1()
			{
				this.ReleaseHandle();
			}

			// Token: 0x060053B8 RID: 21432 RVA: 0x0020F998 File Offset: 0x0020DB98
			protected override void WndProc(ref Message m)
			{
				if (this.gdelegate132_0 != null)
				{
					this.gdelegate132_0(ref m);
				}
				if (m.Result.ToInt32() < 0)
				{
					m.Result = new IntPtr(-m.Result.ToInt32() - 1);
					return;
				}
				base.WndProc(ref m);
			}

			// Token: 0x04003F7D RID: 16253
			private GDelegate132 gdelegate132_0;
		}
	}

	// Token: 0x02000BFD RID: 3069
	public enum GEnum239
	{

	}

	// Token: 0x02000BFE RID: 3070
	public enum GEnum240 : uint
	{

	}
}
