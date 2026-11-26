using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;

// Token: 0x02000878 RID: 2168
public sealed class GClass1188
{
	// Token: 0x06003E97 RID: 16023
	[DllImport("user32.dll")]
	private static extern bool EnumDisplaySettings(string string_0, int int_0, ref GClass1188.GStruct126 gstruct126_0);

	// Token: 0x06003E98 RID: 16024
	[DllImport("user32.dll")]
	public static extern int ChangeDisplaySettingsEx(string string_0, ref GClass1188.GStruct126 gstruct126_0, IntPtr intptr_0, int int_0, IntPtr intptr_1);

	// Token: 0x06003E99 RID: 16025
	[DllImport("user32.dll")]
	public static extern int ChangeDisplaySettingsEx(string string_0, IntPtr intptr_0, IntPtr intptr_1, int int_0, IntPtr intptr_2);

	// Token: 0x06003E9A RID: 16026
	[DllImport("user32.dll")]
	private static extern bool GetMonitorInfo(IntPtr intptr_0, ref GClass1188.GStruct128 gstruct128_0);

	// Token: 0x06003E9B RID: 16027
	[DllImport("user32.dll")]
	private static extern IntPtr MonitorFromWindow(IntPtr intptr_0, uint uint_0);

	// Token: 0x06003E9C RID: 16028 RVA: 0x00198624 File Offset: 0x00196824
	public static bool smethod_0(int int_0, int int_1, int? nullable_0, bool bool_0)
	{
		GClass1188.GStruct128 gstruct = new GClass1188.GStruct128
		{
			int_0 = 72
		};
		GClass1188.GetMonitorInfo(GClass1188.MonitorFromWindow(GClass1187.gclass1187_0.method_3().GetWindowHandle(), 2U), ref gstruct);
		GClass1188.GStruct126 gstruct2 = default(GClass1188.GStruct126);
		gstruct2.short_2 = (short)Marshal.SizeOf(gstruct2);
		if (!GClass1188.EnumDisplaySettings(gstruct.string_0, -1, ref gstruct2))
		{
			return false;
		}
		if (gstruct2.int_1 == int_0 && gstruct2.int_2 == int_1 && (nullable_0 == null || nullable_0.Value == gstruct2.int_4))
		{
			return true;
		}
		gstruct2.int_1 = int_0;
		gstruct2.int_2 = int_1;
		gstruct2.int_0 = 1572864;
		if (nullable_0 != null)
		{
			gstruct2.int_4 = nullable_0.Value;
			gstruct2.int_0 |= 4194304;
		}
		bool flag = GClass1188.ChangeDisplaySettingsEx(gstruct.string_0, ref gstruct2, IntPtr.Zero, 2, IntPtr.Zero) == 0;
		if (bool_0)
		{
			return flag;
		}
		return flag & GClass1188.ChangeDisplaySettingsEx(gstruct.string_0, ref gstruct2, IntPtr.Zero, 4, IntPtr.Zero) == 0;
	}

	// Token: 0x06003E9D RID: 16029 RVA: 0x00198740 File Offset: 0x00196940
	public static bool smethod_1()
	{
		GClass1188.GStruct128 gstruct = new GClass1188.GStruct128
		{
			int_0 = 72
		};
		GClass1188.GetMonitorInfo(GClass1188.MonitorFromWindow(GClass1187.gclass1187_0.method_3().GetWindowHandle(), 2U), ref gstruct);
		GClass1188.GStruct126 gstruct2 = default(GClass1188.GStruct126);
		gstruct2.short_2 = (short)Marshal.SizeOf(gstruct2);
		GClass1188.GStruct126 gstruct3 = default(GClass1188.GStruct126);
		gstruct3.short_2 = (short)Marshal.SizeOf(gstruct3);
		return GClass1188.EnumDisplaySettings(gstruct.string_0, -1, ref gstruct2) && GClass1188.EnumDisplaySettings(gstruct.string_0, -2, ref gstruct3) && ((gstruct2.int_1 == gstruct3.int_1 && gstruct2.int_2 == gstruct3.int_2 && gstruct2.int_4 == gstruct3.int_4) || GClass1188.ChangeDisplaySettingsEx(gstruct.string_0, IntPtr.Zero, IntPtr.Zero, 0, IntPtr.Zero) == 0);
	}

	// Token: 0x06003E9E RID: 16030 RVA: 0x00198820 File Offset: 0x00196A20
	internal static List<Size> smethod_2()
	{
		GClass1188.GStruct128 gstruct = new GClass1188.GStruct128
		{
			int_0 = 72
		};
		GClass1188.GetMonitorInfo(GClass1188.MonitorFromWindow(GClass1187.gclass1187_0.method_3().GetWindowHandle(), 2U), ref gstruct);
		List<Size> list = new List<Size>();
		GClass1188.GStruct126 gstruct2 = default(GClass1188.GStruct126);
		int num = 0;
		while (GClass1188.EnumDisplaySettings(gstruct.string_0, num++, ref gstruct2))
		{
			list.Add(new Size(gstruct2.int_1, gstruct2.int_2));
		}
		return list;
	}

	// Token: 0x06003E9F RID: 16031 RVA: 0x0019889C File Offset: 0x00196A9C
	internal static Size smethod_3()
	{
		List<Size> list = GClass1188.smethod_2();
		Size result = new Size(640, 480);
		foreach (Size size in list)
		{
			if (size.Width > result.Width || (size.Width == result.Width && size.Height > result.Height))
			{
				result = size;
			}
		}
		return result;
	}

	// Token: 0x06003EA0 RID: 16032 RVA: 0x0019892C File Offset: 0x00196B2C
	private static GClass1188.GStruct126? smethod_4()
	{
		GClass1188.GStruct128 gstruct = new GClass1188.GStruct128
		{
			int_0 = 72
		};
		GClass1188.GetMonitorInfo(GClass1188.MonitorFromWindow(GClass1187.gclass1187_0.method_3().GetWindowHandle(), 2U), ref gstruct);
		GClass1188.GStruct126 gstruct2 = default(GClass1188.GStruct126);
		gstruct2.short_2 = (short)Marshal.SizeOf(gstruct2);
		if (!GClass1188.EnumDisplaySettings(gstruct.string_0, -1, ref gstruct2))
		{
			return null;
		}
		return new GClass1188.GStruct126?(gstruct2);
	}

	// Token: 0x06003EA1 RID: 16033 RVA: 0x001989A4 File Offset: 0x00196BA4
	internal static int smethod_5()
	{
		GClass1188.GStruct126? gstruct = GClass1188.smethod_4();
		if (gstruct == null)
		{
			return 0;
		}
		return gstruct.Value.int_4;
	}

	// Token: 0x06003EA2 RID: 16034 RVA: 0x001989D0 File Offset: 0x00196BD0
	internal static Size smethod_6()
	{
		GClass1188.GStruct128 gstruct = new GClass1188.GStruct128
		{
			int_0 = 40
		};
		GClass1188.GetMonitorInfo(GClass1188.MonitorFromWindow(GClass1187.gclass1187_0.method_3().GetWindowHandle(), 2U), ref gstruct);
		return new Size(gstruct.gstruct127_0.int_2 - gstruct.gstruct127_0.int_0, gstruct.gstruct127_0.int_3 - gstruct.gstruct127_0.int_1);
	}

	// Token: 0x06003EA3 RID: 16035 RVA: 0x00198A40 File Offset: 0x00196C40
	internal static Point smethod_7()
	{
		GClass1188.GStruct128 gstruct = new GClass1188.GStruct128
		{
			int_0 = 40
		};
		GClass1188.GetMonitorInfo(GClass1188.MonitorFromWindow(GClass1187.gclass1187_0.method_3().GetWindowHandle(), 2U), ref gstruct);
		return new Point(gstruct.gstruct127_0.int_0, gstruct.gstruct127_0.int_1);
	}

	// Token: 0x02000879 RID: 2169
	public struct GStruct126
	{
		// Token: 0x04002DC8 RID: 11720
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string string_0;

		// Token: 0x04002DC9 RID: 11721
		public short short_0;

		// Token: 0x04002DCA RID: 11722
		public short short_1;

		// Token: 0x04002DCB RID: 11723
		public short short_2;

		// Token: 0x04002DCC RID: 11724
		public short short_3;

		// Token: 0x04002DCD RID: 11725
		public int int_0;

		// Token: 0x04002DCE RID: 11726
		public short short_4;

		// Token: 0x04002DCF RID: 11727
		public short short_5;

		// Token: 0x04002DD0 RID: 11728
		public short short_6;

		// Token: 0x04002DD1 RID: 11729
		public short short_7;

		// Token: 0x04002DD2 RID: 11730
		public short short_8;

		// Token: 0x04002DD3 RID: 11731
		public short short_9;

		// Token: 0x04002DD4 RID: 11732
		public short short_10;

		// Token: 0x04002DD5 RID: 11733
		public short short_11;

		// Token: 0x04002DD6 RID: 11734
		public short short_12;

		// Token: 0x04002DD7 RID: 11735
		public short short_13;

		// Token: 0x04002DD8 RID: 11736
		public short short_14;

		// Token: 0x04002DD9 RID: 11737
		public short short_15;

		// Token: 0x04002DDA RID: 11738
		public short short_16;

		// Token: 0x04002DDB RID: 11739
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string string_1;

		// Token: 0x04002DDC RID: 11740
		public short short_17;

		// Token: 0x04002DDD RID: 11741
		public short short_18;

		// Token: 0x04002DDE RID: 11742
		public int int_1;

		// Token: 0x04002DDF RID: 11743
		public int int_2;

		// Token: 0x04002DE0 RID: 11744
		public int int_3;

		// Token: 0x04002DE1 RID: 11745
		public int int_4;

		// Token: 0x04002DE2 RID: 11746
		public int int_5;

		// Token: 0x04002DE3 RID: 11747
		public int int_6;

		// Token: 0x04002DE4 RID: 11748
		public int int_7;

		// Token: 0x04002DE5 RID: 11749
		public int int_8;

		// Token: 0x04002DE6 RID: 11750
		public int int_9;

		// Token: 0x04002DE7 RID: 11751
		public int int_10;

		// Token: 0x04002DE8 RID: 11752
		public int int_11;

		// Token: 0x04002DE9 RID: 11753
		public int int_12;
	}

	// Token: 0x0200087A RID: 2170
	public struct GStruct127
	{
		// Token: 0x04002DEA RID: 11754
		public int int_0;

		// Token: 0x04002DEB RID: 11755
		public int int_1;

		// Token: 0x04002DEC RID: 11756
		public int int_2;

		// Token: 0x04002DED RID: 11757
		public int int_3;
	}

	// Token: 0x0200087B RID: 2171
	public struct GStruct128
	{
		// Token: 0x04002DEE RID: 11758
		public int int_0;

		// Token: 0x04002DEF RID: 11759
		public GClass1188.GStruct127 gstruct127_0;

		// Token: 0x04002DF0 RID: 11760
		public GClass1188.GStruct127 gstruct127_1;

		// Token: 0x04002DF1 RID: 11761
		public uint uint_0;

		// Token: 0x04002DF2 RID: 11762
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string string_0;
	}
}
