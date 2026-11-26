using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows.Forms;
using OpenTK.Graphics;
using OpenTK.Platform;

// Token: 0x020002B9 RID: 697
public sealed class GClass391 : GInterface37
{
	// Token: 0x06001500 RID: 5376 RVA: 0x000750A4 File Offset: 0x000732A4
	public GClass391(GraphicsMode graphicsMode_0, Control control_0, GraphicsContextFlags graphicsContextFlags_0)
	{
		this.graphicsMode2 = graphicsMode_0;
		this.iWindowInfo = Utilities.CreateWindowsWindowInfo(control_0.Handle);
		if ((graphicsContextFlags_0 & 240) > 0)
		{
			this.iWindowInfo = Utilities.CreateAngleWindowInfo(this.iWindowInfo);
		}
	}

	// Token: 0x06001501 RID: 5377
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll")]
	private static extern bool PeekMessage(ref GClass391.GStruct54 gstruct54_0, IntPtr intptr_0, int int_0, int int_1, int int_2);

	// Token: 0x06001502 RID: 5378 RVA: 0x00013607 File Offset: 0x00011807
	public IGraphicsContext CreateContext(int int_0, int int_1, GraphicsContextFlags graphicsContextFlags_0)
	{
		return new GraphicsContext(this.graphicsMode2, this.iWindowInfo, int_0, int_1, graphicsContextFlags_0);
	}

	// Token: 0x06001503 RID: 5379 RVA: 0x0001361D File Offset: 0x0001181D
	public bool Method9556()
	{
		return !GClass391.PeekMessage(ref this.msg, IntPtr.Zero, 0, 0, 0);
	}

	// Token: 0x06001504 RID: 5380 RVA: 0x00013635 File Offset: 0x00011835
	public IWindowInfo GetWindowInfo()
	{
		return this.iWindowInfo;
	}

	// Token: 0x040009DD RID: 2525
	private GClass391.GStruct54 msg;

	// Token: 0x040009DE RID: 2526
	private IWindowInfo iWindowInfo;

	// Token: 0x040009DF RID: 2527
	private GraphicsMode graphicsMode2;

	// Token: 0x020002BA RID: 698
	public struct GStruct53
	{
		// Token: 0x06001505 RID: 5381 RVA: 0x0001363D File Offset: 0x0001183D
		public GStruct53(int int_0, int int_1)
		{
			this.x = int_0;
			this.y = int_1;
		}

		// Token: 0x06001506 RID: 5382 RVA: 0x0001364D File Offset: 0x0001184D
		public Point ToPoint()
		{
			return new Point(this.x, this.y);
		}

		// Token: 0x06001507 RID: 5383 RVA: 0x000750EC File Offset: 0x000732EC
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"Point {",
				this.x.ToString(),
				", ",
				this.y.ToString(),
				")"
			});
		}

		// Token: 0x040009E0 RID: 2528
		public int x;

		// Token: 0x040009E1 RID: 2529
		public int y;
	}

	// Token: 0x020002BB RID: 699
	public struct GStruct54
	{
		// Token: 0x06001508 RID: 5384 RVA: 0x00075138 File Offset: 0x00073338
		public override string ToString()
		{
			return string.Format("msg=0x{0:x} ({1}) hwnd=0x{2:x} wparam=0x{3:x} lparam=0x{4:x} pt=0x{5:x}", new object[]
			{
				(int)this.message,
				this.message.ToString(),
				this.hwnd.ToInt32(),
				this.wParam.ToInt32(),
				this.lParam.ToInt32(),
				this.point
			});
		}

		// Token: 0x040009E2 RID: 2530
		public IntPtr hwnd;

		// Token: 0x040009E3 RID: 2531
		public uint message;

		// Token: 0x040009E4 RID: 2532
		public IntPtr wParam;

		// Token: 0x040009E5 RID: 2533
		public IntPtr lParam;

		// Token: 0x040009E6 RID: 2534
		public uint time;

		// Token: 0x040009E7 RID: 2535
		public GClass391.GStruct53 point;
	}
}
