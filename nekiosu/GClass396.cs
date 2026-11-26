using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using OpenTK.Graphics;
using OpenTK.Platform;

// Token: 0x020002CB RID: 715
public sealed class GClass396 : GInterface37
{
	// Token: 0x0600155C RID: 5468 RVA: 0x0001379F File Offset: 0x0001199F
	public GClass396(GraphicsMode graphicsMode_0, Control control_0)
	{
		this.graphicsMode2 = graphicsMode_0;
		this.iWindowInfo = Utilities.CreateSdl2WindowInfo(control_0.Handle);
	}

	// Token: 0x0600155D RID: 5469 RVA: 0x000137BF File Offset: 0x000119BF
	public IGraphicsContext CreateContext(int int_0, int int_1, GraphicsContextFlags graphicsContextFlags_0)
	{
		return new GraphicsContext(this.graphicsMode2, this.iWindowInfo, int_0, int_1, graphicsContextFlags_0);
	}

	// Token: 0x0600155E RID: 5470 RVA: 0x000137D5 File Offset: 0x000119D5
	public bool Method9556()
	{
		return GClass396.GClass397.SDL_HasEvents(0, 65535);
	}

	// Token: 0x0600155F RID: 5471 RVA: 0x000137E2 File Offset: 0x000119E2
	public IWindowInfo GetWindowInfo()
	{
		return this.iWindowInfo;
	}

	// Token: 0x04000A19 RID: 2585
	private IWindowInfo iWindowInfo;

	// Token: 0x04000A1A RID: 2586
	private GraphicsMode graphicsMode2;

	// Token: 0x020002CC RID: 716
	public static class GClass397
	{
		// Token: 0x06001560 RID: 5472
		[DllImport("SDL2.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern bool SDL_HasEvents(int int_0, int int_1);
	}
}
