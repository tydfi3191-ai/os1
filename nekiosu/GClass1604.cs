using System;
using System.Drawing;
using System.Runtime.InteropServices;

// Token: 0x02000C3C RID: 3132
[ComVisible(false)]
public static class GClass1604
{
	// Token: 0x06005473 RID: 21619
	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool GetCursorPos(out GClass1604.GStruct173 gstruct173_0);

	// Token: 0x06005474 RID: 21620
	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int int_0);

	// Token: 0x06005475 RID: 21621
	[DllImport("user32.dll")]
	private static extern bool ScreenToClient(IntPtr intptr_1, ref GClass1604.GStruct173 gstruct173_0);

	// Token: 0x06005476 RID: 21622
	[DllImport("user32.dll")]
	private static extern bool ClientToScreen(IntPtr intptr_1, ref GClass1604.GStruct173 gstruct173_0);

	// Token: 0x06005477 RID: 21623
	[DllImport("user32.dll")]
	private static extern bool SetCursorPos(int int_0, int int_1);

	// Token: 0x06005478 RID: 21624 RVA: 0x0003A07E File Offset: 0x0003827E
	public static void smethod_0(IntPtr intptr_1)
	{
		if (GClass1604.intptr_0 != intptr_1)
		{
			GClass1604.intptr_0 = intptr_1;
		}
	}

	// Token: 0x040040C8 RID: 16584
	internal static object object_0 = new object();

	// Token: 0x040040C9 RID: 16585
	internal static IntPtr intptr_0;

	// Token: 0x02000C3D RID: 3133
	public struct GStruct173
	{
		// Token: 0x0600547A RID: 21626 RVA: 0x0003A09F File Offset: 0x0003829F
		public GStruct173(int int_2, int int_3)
		{
			this.int_0 = int_2;
			this.int_1 = int_3;
		}

		// Token: 0x0600547B RID: 21627 RVA: 0x0003A0AF File Offset: 0x000382AF
		public GStruct173(Point point_0)
		{
			this = new GClass1604.GStruct173(point_0.X, point_0.Y);
		}

		// Token: 0x0600547C RID: 21628 RVA: 0x0003A0C5 File Offset: 0x000382C5
		public static implicit operator Point(GClass1604.GStruct173 gstruct173_0)
		{
			return new Point(gstruct173_0.int_0, gstruct173_0.int_1);
		}

		// Token: 0x0600547D RID: 21629 RVA: 0x0003A0D8 File Offset: 0x000382D8
		public static implicit operator GClass1604.GStruct173(Point point_0)
		{
			return new GClass1604.GStruct173(point_0.X, point_0.Y);
		}

		// Token: 0x040040CA RID: 16586
		public int int_0;

		// Token: 0x040040CB RID: 16587
		public int int_1;
	}
}
