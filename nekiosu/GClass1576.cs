using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Token: 0x02000C07 RID: 3079
public sealed class GClass1576
{
	// Token: 0x060053D4 RID: 21460 RVA: 0x0020FAD8 File Offset: 0x0020DCD8
	internal static bool smethod_0()
	{
		try
		{
			if (Environment.OSVersion.Version.Major < 6)
			{
				return false;
			}
			return GClass1576.GClass1577.DwmIsCompositionEnabled();
		}
		catch
		{
		}
		return false;
	}

	// Token: 0x060053D5 RID: 21461 RVA: 0x00039EB5 File Offset: 0x000380B5
	internal static bool smethod_1()
	{
		return Environment.OSVersion.Version.Major >= 6 && Application.RenderWithVisualStyles;
	}

	// Token: 0x060053D6 RID: 21462 RVA: 0x0020FB1C File Offset: 0x0020DD1C
	internal static void smethod_2(Control control_0)
	{
		if (GClass1576.smethod_0())
		{
			int num = 2;
			GClass1576.GClass1577.DwmSetWindowAttribute(control_0.Handle, 2, ref num, 4);
		}
	}

	// Token: 0x060053D7 RID: 21463 RVA: 0x0020FB44 File Offset: 0x0020DD44
	internal static void smethod_3(Control control_0)
	{
		if (GClass1576.smethod_0())
		{
			int num = 0;
			GClass1576.GClass1577.DwmSetWindowAttribute(control_0.Handle, 2, ref num, 4);
		}
	}

	// Token: 0x060053D8 RID: 21464 RVA: 0x0020FB6C File Offset: 0x0020DD6C
	internal static void smethod_4(Control control_0, string string_0, string string_1)
	{
		int num;
		if (Application.RenderWithVisualStyles && (num = GClass1576.GClass1581.SetWindowTheme(control_0.Handle, string_0, string_1)) < 0)
		{
			throw new InvalidOperationException("SetWindowTheme failed with error " + num.ToString());
		}
	}

	// Token: 0x060053D9 RID: 21465 RVA: 0x00039ED0 File Offset: 0x000380D0
	internal static void smethod_5(Control control_0, string string_0)
	{
		GClass1576.smethod_4(control_0, string_0, null);
	}

	// Token: 0x060053DA RID: 21466 RVA: 0x00039EDA File Offset: 0x000380DA
	internal static void smethod_6(Control control_0)
	{
		GClass1576.smethod_4(control_0, null, null);
	}

	// Token: 0x02000C08 RID: 3080
	public sealed class GClass1577
	{
		// Token: 0x060053DC RID: 21468
		[DllImport("dwmapi.dll", PreserveSig = false)]
		public static extern void DwmEnableBlurBehindWindow(IntPtr intptr_0, GClass1576.GClass1577.GClass1579 gclass1579_0);

		// Token: 0x060053DD RID: 21469
		[DllImport("dwmapi.dll", PreserveSig = false)]
		public static extern void DwmExtendFrameIntoClientArea(IntPtr intptr_0, GClass1576.GClass1577.GClass1578 gclass1578_0);

		// Token: 0x060053DE RID: 21470
		[DllImport("dwmapi.dll", PreserveSig = false)]
		public static extern bool DwmIsCompositionEnabled();

		// Token: 0x060053DF RID: 21471
		[DllImport("dwmapi.dll", PreserveSig = false)]
		public static extern void DwmEnableComposition(bool bool_0);

		// Token: 0x060053E0 RID: 21472
		[DllImport("dwmapi.dll", PreserveSig = false)]
		public static extern void DwmGetColorizationColor(out int int_0, [MarshalAs(UnmanagedType.Bool)] out bool bool_0);

		// Token: 0x060053E1 RID: 21473
		[DllImport("dwmapi.dll", PreserveSig = false)]
		public static extern IntPtr DwmRegisterThumbnail(IntPtr intptr_0, IntPtr intptr_1);

		// Token: 0x060053E2 RID: 21474
		[DllImport("dwmapi.dll", PreserveSig = false)]
		public static extern void DwmUnregisterThumbnail(IntPtr intptr_0);

		// Token: 0x060053E3 RID: 21475
		[DllImport("dwmapi.dll", PreserveSig = false)]
		public static extern void DwmUpdateThumbnailProperties(IntPtr intptr_0, GClass1576.GClass1577.GClass1580 gclass1580_0);

		// Token: 0x060053E4 RID: 21476
		[DllImport("dwmapi.dll", PreserveSig = false)]
		public static extern void DwmQueryThumbnailSourceSize(IntPtr intptr_0, out Size size_0);

		// Token: 0x060053E5 RID: 21477
		[DllImport("dwmapi.dll", PreserveSig = false)]
		public static extern void DwmGetWindowAttribute(IntPtr intptr_0, int int_0, out int int_1);

		// Token: 0x060053E6 RID: 21478
		[DllImport("dwmapi.dll", PreserveSig = false)]
		public static extern void DwmSetWindowAttribute(IntPtr intptr_0, int int_0, ref int int_1, int int_2);

		// Token: 0x02000C09 RID: 3081
		public struct GStruct160
		{
			// Token: 0x060053E8 RID: 21480 RVA: 0x00039EE4 File Offset: 0x000380E4
			public GStruct160(int int_4, int int_5, int int_6, int int_7)
			{
				this.int_0 = int_4;
				this.int_1 = int_5;
				this.int_2 = int_6;
				this.int_3 = int_7;
			}

			// Token: 0x04003F96 RID: 16278
			public int int_0;

			// Token: 0x04003F97 RID: 16279
			public int int_1;

			// Token: 0x04003F98 RID: 16280
			public int int_2;

			// Token: 0x04003F99 RID: 16281
			public int int_3;
		}

		// Token: 0x02000C0A RID: 3082
		[StructLayout(LayoutKind.Sequential)]
		public sealed class GClass1578
		{
			// Token: 0x060053E9 RID: 21481 RVA: 0x00039F03 File Offset: 0x00038103
			public GClass1578(int int_4, int int_5, int int_6, int int_7)
			{
				this.int_0 = int_4;
				this.int_1 = int_5;
				this.int_2 = int_6;
				this.int_3 = int_7;
			}

			// Token: 0x04003F9A RID: 16282
			public int int_0;

			// Token: 0x04003F9B RID: 16283
			public int int_1;

			// Token: 0x04003F9C RID: 16284
			public int int_2;

			// Token: 0x04003F9D RID: 16285
			public int int_3;
		}

		// Token: 0x02000C0B RID: 3083
		[StructLayout(LayoutKind.Sequential)]
		public sealed class GClass1579
		{
			// Token: 0x04003F9E RID: 16286
			public uint uint_0;

			// Token: 0x04003F9F RID: 16287
			[MarshalAs(UnmanagedType.Bool)]
			public bool bool_0;

			// Token: 0x04003FA0 RID: 16288
			public IntPtr intptr_0;

			// Token: 0x04003FA1 RID: 16289
			[MarshalAs(UnmanagedType.Bool)]
			public bool bool_1;
		}

		// Token: 0x02000C0C RID: 3084
		[StructLayout(LayoutKind.Sequential)]
		public sealed class GClass1580
		{
			// Token: 0x04003FA2 RID: 16290
			public uint uint_0;

			// Token: 0x04003FA3 RID: 16291
			public GClass1576.GClass1577.GStruct160 gstruct160_0;

			// Token: 0x04003FA4 RID: 16292
			public GClass1576.GClass1577.GStruct160 gstruct160_1;

			// Token: 0x04003FA5 RID: 16293
			public byte byte_0;

			// Token: 0x04003FA6 RID: 16294
			[MarshalAs(UnmanagedType.Bool)]
			public bool bool_0;

			// Token: 0x04003FA7 RID: 16295
			[MarshalAs(UnmanagedType.Bool)]
			public bool bool_1;
		}
	}

	// Token: 0x02000C0D RID: 3085
	public sealed class GClass1581
	{
		// Token: 0x060053EC RID: 21484
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		public static extern int SetWindowTheme(IntPtr intptr_0, string string_0, string string_1);
	}
}
