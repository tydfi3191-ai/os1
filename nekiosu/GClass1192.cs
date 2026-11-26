using System;
using System.Runtime.InteropServices;

// Token: 0x02000891 RID: 2193
public static class GClass1192
{
	// Token: 0x06003F00 RID: 16128 RVA: 0x0002CEED File Offset: 0x0002B0ED
	private static string smethod_0()
	{
		return "\"" + GClass527.smethod_0() + "\",1";
	}

	// Token: 0x06003F01 RID: 16129 RVA: 0x00009E06 File Offset: 0x00008006
	public static bool smethod_1()
	{
		return true;
	}

	// Token: 0x06003F02 RID: 16130 RVA: 0x00009E06 File Offset: 0x00008006
	public static bool smethod_2()
	{
		return true;
	}

	// Token: 0x06003F03 RID: 16131 RVA: 0x00006E54 File Offset: 0x00005054
	public static void smethod_3()
	{
	}

	// Token: 0x06003F04 RID: 16132 RVA: 0x00006E54 File Offset: 0x00005054
	public static void smethod_4()
	{
	}

	// Token: 0x06003F05 RID: 16133 RVA: 0x00006E54 File Offset: 0x00005054
	private static void smethod_5()
	{
	}

	// Token: 0x06003F06 RID: 16134
	[DllImport("Shell32.dll")]
	private static extern void SHChangeNotify(GClass1192.GEnum175 genum175_0, GClass1192.GEnum174 genum174_0, IntPtr intptr_0, IntPtr intptr_1);

	// Token: 0x04002E0F RID: 11791
	private static readonly string string_0 = GClass527.smethod_0().Replace('/', '\\');

	// Token: 0x04002E10 RID: 11792
	private static readonly GClass1192.GClass1194 gclass1194_0 = new GClass1192.GClass1194("osustable", "Software\\ppy\\osustable\\Capabilities", "osu!");

	// Token: 0x04002E11 RID: 11793
	private static readonly GClass1192.GClass1195[] gclass1195_0 = new GClass1192.GClass1195[]
	{
		new GClass1192.GClass1195(".osz", GClass1575.smethod_0(), GClass1192.smethod_0()),
		new GClass1192.GClass1195(".osz2", GClass1575.smethod_0(), GClass1192.smethod_0()),
		new GClass1192.GClass1195(".osr", GClass1575.smethod_1(), GClass1192.smethod_0()),
		new GClass1192.GClass1195(".osk", GClass1575.smethod_2(), GClass1192.smethod_0())
	};

	// Token: 0x04002E12 RID: 11794
	private static readonly GClass1192.GClass1193[] gclass1193_0 = new GClass1192.GClass1193[]
	{
		new GClass1192.GClass1193("osu", GClass1575.smethod_3(), GClass1192.smethod_0())
	};

	// Token: 0x02000892 RID: 2194
	public enum GEnum174 : uint
	{

	}

	// Token: 0x02000893 RID: 2195
	public sealed class GClass1193
	{
		// Token: 0x06003F08 RID: 16136 RVA: 0x0002CF03 File Offset: 0x0002B103
		public GClass1193(string string_2, GClass1585 gclass1585_1, string string_3)
		{
			this.string_0 = string_2;
			this.gclass1585_0 = gclass1585_1;
			this.string_1 = string_3;
		}

		// Token: 0x06003F09 RID: 16137 RVA: 0x00006E54 File Offset: 0x00005054
		public void method_0()
		{
		}

		// Token: 0x06003F0A RID: 16138 RVA: 0x00006E54 File Offset: 0x00005054
		public void method_1()
		{
		}

		// Token: 0x04002E14 RID: 11796
		private readonly string string_0;

		// Token: 0x04002E15 RID: 11797
		private readonly GClass1585 gclass1585_0;

		// Token: 0x04002E16 RID: 11798
		private readonly string string_1;
	}

	// Token: 0x02000894 RID: 2196
	public sealed class GClass1194
	{
		// Token: 0x06003F0B RID: 16139 RVA: 0x0002CF20 File Offset: 0x0002B120
		public GClass1194(string string_2, string string_3, GClass1585 gclass1585_1)
		{
			this.string_0 = string_2;
			this.string_1 = string_3;
			this.gclass1585_0 = gclass1585_1;
		}

		// Token: 0x06003F0C RID: 16140 RVA: 0x00006E54 File Offset: 0x00005054
		public void method_0()
		{
		}

		// Token: 0x06003F0D RID: 16141 RVA: 0x00006E54 File Offset: 0x00005054
		public void method_1(GClass1192.GClass1195[] gclass1195_0)
		{
		}

		// Token: 0x06003F0E RID: 16142 RVA: 0x00006E54 File Offset: 0x00005054
		public void method_2(GClass1192.GClass1193[] gclass1193_0)
		{
		}

		// Token: 0x06003F0F RID: 16143 RVA: 0x00006E54 File Offset: 0x00005054
		public void method_3()
		{
		}

		// Token: 0x04002E17 RID: 11799
		private readonly string string_0;

		// Token: 0x04002E18 RID: 11800
		private readonly string string_1;

		// Token: 0x04002E19 RID: 11801
		private readonly GClass1585 gclass1585_0;
	}

	// Token: 0x02000895 RID: 2197
	public sealed class GClass1195
	{
		// Token: 0x06003F10 RID: 16144 RVA: 0x0002CF3D File Offset: 0x0002B13D
		public GClass1195(string string_2, GClass1585 gclass1585_1, string string_3)
		{
			this.string_0 = string_2;
			this.gclass1585_0 = gclass1585_1;
			this.string_1 = string_3;
		}

		// Token: 0x06003F11 RID: 16145 RVA: 0x00006E54 File Offset: 0x00005054
		public void method_0()
		{
		}

		// Token: 0x06003F12 RID: 16146 RVA: 0x00006E54 File Offset: 0x00005054
		public void method_1()
		{
		}

		// Token: 0x04002E1A RID: 11802
		private readonly string string_0;

		// Token: 0x04002E1B RID: 11803
		private readonly GClass1585 gclass1585_0;

		// Token: 0x04002E1C RID: 11804
		private readonly string string_1;
	}

	// Token: 0x02000896 RID: 2198
	public enum GEnum175
	{

	}
}
