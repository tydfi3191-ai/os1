using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using OpenTK.Graphics;
using OpenTK.Platform;

// Token: 0x020002C9 RID: 713
public sealed class GClass395 : GInterface37
{
	// Token: 0x06001551 RID: 5457 RVA: 0x000751B8 File Offset: 0x000733B8
	internal GClass395(GraphicsMode graphicsMode_0, Control control_0)
	{
		if (graphicsMode_0 == null)
		{
			throw new ArgumentNullException("#=zB5lEg5c=");
		}
		if (control_0 == null)
		{
			throw new ArgumentNullException("#=zz7wbM4E=");
		}
		this.graphicsMode2 = new GraphicsMode(new ColorFormat(graphicsMode_0.ColorFormat.Red, graphicsMode_0.ColorFormat.Green, graphicsMode_0.ColorFormat.Blue, 0), graphicsMode_0.Depth, graphicsMode_0.Stencil, graphicsMode_0.Samples, graphicsMode_0.AccumulatorFormat, graphicsMode_0.Buffers, graphicsMode_0.Stereo);
		if (this.xplatUiX11Type == null)
		{
			throw new PlatformNotSupportedException("System.Windows.Forms.XplatUIX11 missing. Unsupported platform or Mono runtime version, aborting.");
		}
		this.display = (IntPtr)GClass395.GetStaticField(this.xplatUiX11Type, "DisplayHandle");
		this.rootWindow = (IntPtr)GClass395.GetStaticField(this.xplatUiX11Type, "RootWindow");
		int num = (int)GClass395.GetStaticField(this.xplatUiX11Type, "ScreenNo");
		this.iWindowInfo = Utilities.CreateX11WindowInfo(this.display, num, control_0.Handle, this.rootWindow, IntPtr.Zero);
	}

	// Token: 0x06001552 RID: 5458
	[DllImport("libX11")]
	private static extern IntPtr XCreateColormap(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2, int int_0);

	// Token: 0x06001553 RID: 5459
	[DllImport("libX11")]
	private static extern IntPtr XGetVisualInfo(IntPtr intptr_0, IntPtr intptr_1, ref GClass395.GStruct55 gstruct55_0, out int int_0);

	// Token: 0x06001554 RID: 5460 RVA: 0x00013754 File Offset: 0x00011954
	private static IntPtr GetVisualInfo(IntPtr intptr_0, int int_0, ref GClass395.GStruct55 gstruct55_0, out int int_1)
	{
		return GClass395.XGetVisualInfo(intptr_0, (IntPtr)int_0, ref gstruct55_0, out int_1);
	}

	// Token: 0x06001555 RID: 5461
	[DllImport("libX11")]
	private static extern int XPending(IntPtr intptr_0);

	// Token: 0x06001556 RID: 5462 RVA: 0x000752E0 File Offset: 0x000734E0
	public IGraphicsContext CreateContext(int int_0, int int_1, GraphicsContextFlags graphicsContextFlags_0)
	{
		GraphicsContext graphicsContext = new GraphicsContext(this.graphicsMode2, this.GetWindowInfo(), int_0, int_1, graphicsContextFlags_0);
		this.graphicsMode2 = graphicsContext.GraphicsMode;
		GClass395.GStruct55 gstruct = new GClass395.GStruct55
		{
			visualId = this.graphicsMode2.Index.Value
		};
		int num;
		gstruct = (GClass395.GStruct55)Marshal.PtrToStructure(GClass395.GetVisualInfo(this.display, 1, ref gstruct, out num), typeof(GClass395.GStruct55));
		GClass395.SetStaticField(this.xplatUiX11Type, "CustomVisual", gstruct.visual);
		GClass395.SetStaticField(this.xplatUiX11Type, "CustomColormap", GClass395.XCreateColormap(this.display, this.rootWindow, gstruct.visual, 0));
		return graphicsContext;
	}

	// Token: 0x06001557 RID: 5463 RVA: 0x00013764 File Offset: 0x00011964
	public bool Method9556()
	{
		return GClass395.XPending(this.display) == 0;
	}

	// Token: 0x06001558 RID: 5464 RVA: 0x00013774 File Offset: 0x00011974
	public IWindowInfo GetWindowInfo()
	{
		return this.iWindowInfo;
	}

	// Token: 0x06001559 RID: 5465 RVA: 0x0001377C File Offset: 0x0001197C
	private static object GetStaticField(Type type_0, string string_0)
	{
		return type_0.GetField(string_0, BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
	}

	// Token: 0x0600155A RID: 5466 RVA: 0x0001378D File Offset: 0x0001198D
	private static void SetStaticField(Type type_0, string string_0, object object_0)
	{
		type_0.GetField(string_0, BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, object_0);
	}

	// Token: 0x04000A0A RID: 2570
	private GraphicsMode graphicsMode2;

	// Token: 0x04000A0B RID: 2571
	private IWindowInfo iWindowInfo;

	// Token: 0x04000A0C RID: 2572
	private IntPtr display;

	// Token: 0x04000A0D RID: 2573
	private IntPtr rootWindow;

	// Token: 0x04000A0E RID: 2574
	private Type xplatUiX11Type = Type.GetType("System.Windows.Forms.XplatUIX11, System.Windows.Forms");

	// Token: 0x020002CA RID: 714
	public struct GStruct55
	{
		// Token: 0x0600155B RID: 5467 RVA: 0x000753A0 File Offset: 0x000735A0
		public override string ToString()
		{
			return string.Format("id ({0}), screen ({1}), depth ({2}), class ({3})", new object[]
			{
				this.visualId,
				this.screen,
				this.depth,
				this.visualClass
			});
		}

		// Token: 0x04000A0F RID: 2575
		public IntPtr visual;

		// Token: 0x04000A10 RID: 2576
		public IntPtr visualId;

		// Token: 0x04000A11 RID: 2577
		public int screen;

		// Token: 0x04000A12 RID: 2578
		public int depth;

		// Token: 0x04000A13 RID: 2579
		public int visualClass;

		// Token: 0x04000A14 RID: 2580
		public long redMask;

		// Token: 0x04000A15 RID: 2581
		public long greenMask;

		// Token: 0x04000A16 RID: 2582
		public long blueMask;

		// Token: 0x04000A17 RID: 2583
		public int colormapSize;

		// Token: 0x04000A18 RID: 2584
		public int bitsPerRgb;
	}
}
