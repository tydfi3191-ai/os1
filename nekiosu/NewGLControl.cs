using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Platform;

// Token: 0x02000A98 RID: 2712
public partial class NewGLControl : Form
{
	// Token: 0x17000310 RID: 784
	// (get) Token: 0x06004B27 RID: 19239 RVA: 0x001E6640 File Offset: 0x001E4840
	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			if (Configuration.RunningOnWindows)
			{
				createParams.ClassStyle |= 35;
			}
			return createParams;
		}
	}

	// Token: 0x17000311 RID: 785
	// (get) Token: 0x06004B28 RID: 19240 RVA: 0x001E666C File Offset: 0x001E486C
	[Description("The aspect ratio of the client area of this GLControl.")]
	public float Amount1275
	{
		get
		{
			this.method_3();
			return (float)base.ClientSize.Width / (float)base.ClientSize.Height;
		}
	}

	// Token: 0x17000312 RID: 786
	// (get) Token: 0x06004B29 RID: 19241 RVA: 0x000345DC File Offset: 0x000327DC
	// (set) Token: 0x06004B2A RID: 19242 RVA: 0x00034615 File Offset: 0x00032815
	[Description("Indicates whether GLControl updates are synced to the monitor's refresh rate.")]
	public bool Flag1276
	{
		get
		{
			if (!base.IsHandleCreated)
			{
				return this.nullable_0 == null || this.nullable_0.Value;
			}
			this.method_3();
			return this.method_6().SwapInterval != 0;
		}
		set
		{
			if (!base.IsHandleCreated)
			{
				this.nullable_0 = new bool?(value);
				return;
			}
			this.method_3();
			this.method_6().SwapInterval = ((value > false) ? 1 : 0);
		}
	}

	// Token: 0x06004B2B RID: 19243 RVA: 0x00034641 File Offset: 0x00032841
	public NewGLControl() : this(GraphicsMode.Default)
	{
	}

	// Token: 0x06004B2C RID: 19244 RVA: 0x0003464E File Offset: 0x0003284E
	public NewGLControl(GraphicsMode graphicsMode_1) : this(graphicsMode_1, 1, 0, 0)
	{
	}

	// Token: 0x06004B2D RID: 19245 RVA: 0x001E66A0 File Offset: 0x001E48A0
	public NewGLControl(GraphicsMode graphicsMode_1, int int_2, int int_3, GraphicsContextFlags graphicsContextFlags_1)
	{
		if (graphicsMode_1 == null)
		{
			throw new ArgumentNullException("#=zB5lEg5c=");
		}
		Toolkit.Init(new ToolkitOptions
		{
			Backend = 1
		});
		base.SetStyle(ControlStyles.Opaque, true);
		base.SetStyle(ControlStyles.UserPaint, true);
		base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
		this.DoubleBuffered = false;
		this.graphicsMode_0 = graphicsMode_1;
		this.int_0 = int_2;
		this.int_1 = int_3;
		this.graphicsContextFlags_0 = graphicsContextFlags_1;
		this.bool_1 = (base.DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime);
		this.InitializeComponent();
	}

	// Token: 0x06004B2E RID: 19246 RVA: 0x0003465A File Offset: 0x0003285A
	public static bool smethod_0()
	{
		return NewGLControl.bool_2;
	}

	// Token: 0x06004B2F RID: 19247 RVA: 0x00034661 File Offset: 0x00032861
	private static void smethod_1(bool bool_6)
	{
		NewGLControl.bool_2 = bool_6;
	}

	// Token: 0x06004B30 RID: 19248 RVA: 0x00034669 File Offset: 0x00032869
	public static bool smethod_2()
	{
		return NewGLControl.bool_3;
	}

	// Token: 0x06004B31 RID: 19249 RVA: 0x00034670 File Offset: 0x00032870
	private static void smethod_3(bool bool_6)
	{
		NewGLControl.bool_3 = bool_6;
	}

	// Token: 0x06004B32 RID: 19250 RVA: 0x00034678 File Offset: 0x00032878
	public static bool smethod_4()
	{
		return NewGLControl.bool_4;
	}

	// Token: 0x06004B33 RID: 19251 RVA: 0x0003467F File Offset: 0x0003287F
	private static void smethod_5(bool bool_6)
	{
		NewGLControl.bool_4 = bool_6;
	}

	// Token: 0x06004B34 RID: 19252 RVA: 0x00034687 File Offset: 0x00032887
	public static bool smethod_6()
	{
		return NewGLControl.bool_5;
	}

	// Token: 0x06004B35 RID: 19253 RVA: 0x0003468E File Offset: 0x0003288E
	private static void smethod_7(bool bool_6)
	{
		NewGLControl.bool_5 = bool_6;
	}

	// Token: 0x06004B36 RID: 19254 RVA: 0x001E6734 File Offset: 0x001E4934
	private GraphicsContextFlags method_0(GraphicsContextFlags graphicsContextFlags_1)
	{
		Control control = null;
		IGraphicsContext graphicsContext = null;
		GInterface37 ginterface = null;
		Exception ex = null;
		if (graphicsContextFlags_1 <= 16)
		{
			if (graphicsContextFlags_1 == null)
			{
				goto IL_32;
			}
			if (graphicsContextFlags_1 == 16)
			{
				return this.method_0(32);
			}
		}
		else if (graphicsContextFlags_1 == 32 || graphicsContextFlags_1 == 64)
		{
			goto IL_32;
		}
		return this.method_0(0);
		IL_32:
		try
		{
			control = new Control();
			control.CreateControl();
			if (graphicsContextFlags_1 != 32)
			{
				if (graphicsContextFlags_1 == 64)
				{
					this.int_0 = 3;
				}
			}
			else
			{
				this.int_0 = 2;
			}
			GInterface37 ginterface2;
			if (!this.bool_1)
			{
				ginterface2 = new GClass1560().method_0(this.graphicsMode_0, control, graphicsContextFlags_1);
			}
			else
			{
				ginterface2 = new GClass392();
			}
			ginterface = ginterface2;
			graphicsContext = ginterface.CreateContext(this.int_0, this.int_1, graphicsContextFlags_1);
			graphicsContext.MakeCurrent(ginterface.GetWindowInfo());
			if (!this.bool_1)
			{
				((IGraphicsContextInternal)graphicsContext).LoadAll();
			}
			if (graphicsContextFlags_1 == null && new Version(GL.GetString(7938).Split(new char[]
			{
				' '
			})[0]) < new Version(this.int_0, this.int_1))
			{
				NewGLControl.smethod_3(true);
				throw new Exception("Unsupported version, using ANGLE.");
			}
			NewGLControl.smethod_7(GClass1189.smethod_4());
			if (graphicsContextFlags_1 == null && GClass1486.gclass1491_124 && GClass1486.gclass1491_145 && NewGLControl.smethod_6())
			{
				NewGLControl.smethod_3(true);
				throw new Exception("Optimus user detected, using ANGLE.");
			}
			if ((graphicsContextFlags_1 & 240) > 0)
			{
				NewGLControl.smethod_5(true);
			}
		}
		catch (Exception ex)
		{
		}
		if (control != null)
		{
			control.Dispose();
		}
		if (graphicsContext != null)
		{
			graphicsContext.Dispose();
		}
		if (ginterface != null)
		{
			IWindowInfo windowInfo = ginterface.GetWindowInfo();
			if (windowInfo != null)
			{
				windowInfo.Dispose();
			}
		}
		if (ex != null)
		{
			GClass1479.smethod_4("Renderer " + graphicsContextFlags_1.ToString() + " not used: " + ex.Message, GEnum206.Runtime, (GEnum245)2);
			GraphicsContextFlags result;
			if (graphicsContextFlags_1 != null)
			{
				if (graphicsContextFlags_1 != 64)
				{
					throw new GException24(ex);
				}
				result = this.method_0(32);
			}
			else
			{
				result = this.method_0(16);
			}
			return result;
		}
		return graphicsContextFlags_1;
	}

	// Token: 0x06004B37 RID: 19255 RVA: 0x00034696 File Offset: 0x00032896
	private GInterface37 method_1()
	{
		this.method_3();
		return this.ginterface37_0;
	}

	// Token: 0x06004B38 RID: 19256 RVA: 0x000346A4 File Offset: 0x000328A4
	[Conditional("DEBUG")]
	private void method_2(string string_0)
	{
		bool isCurrent = this.method_6().IsCurrent;
	}

	// Token: 0x06004B39 RID: 19257 RVA: 0x001E692C File Offset: 0x001E4B2C
	private void method_3()
	{
		if (base.IsDisposed)
		{
			throw new ObjectDisposedException(base.GetType().Name);
		}
		if (!base.IsHandleCreated)
		{
			base.CreateControl();
		}
		if (this.ginterface37_0 == null || this.igraphicsContext_0 == null || this.igraphicsContext_0.IsDisposed)
		{
			base.RecreateHandle();
		}
	}

	// Token: 0x06004B3A RID: 19258 RVA: 0x001E6984 File Offset: 0x001E4B84
	protected override void OnHandleCreated(EventArgs e)
	{
		IGraphicsContext graphicsContext = this.igraphicsContext_0;
		if (graphicsContext != null)
		{
			graphicsContext.Dispose();
		}
		GInterface37 ginterface = this.ginterface37_0;
		if (ginterface != null)
		{
			IWindowInfo windowInfo = ginterface.GetWindowInfo();
			if (windowInfo != null)
			{
				windowInfo.Dispose();
			}
		}
		this.graphicsContextFlags_0 = this.method_0(this.graphicsContextFlags_0);
		if ((this.graphicsContextFlags_0 & 32) > 0)
		{
			if (GClass1486.gclass1491_124)
			{
				NewGLControl.smethod_1(false);
				this.graphicsContextFlags_0 |= 256;
			}
			else
			{
				NewGLControl.smethod_1(true);
			}
		}
		GInterface37 ginterface2;
		if (!this.bool_1)
		{
			ginterface2 = new GClass1560().method_0(this.graphicsMode_0, this, this.graphicsContextFlags_0);
		}
		else
		{
			ginterface2 = new GClass392();
		}
		this.ginterface37_0 = ginterface2;
		this.igraphicsContext_0 = this.ginterface37_0.CreateContext(this.int_0, this.int_1, this.graphicsContextFlags_0);
		this.method_5();
		if (!this.bool_1)
		{
			((IGraphicsContextInternal)this.igraphicsContext_0).LoadAll();
		}
		if (this.nullable_0 != null)
		{
			this.method_6().SwapInterval = ((this.nullable_0.Value > false) ? 1 : 0);
			this.nullable_0 = null;
		}
		base.OnHandleCreated(e);
		if (this.bool_0)
		{
			this.OnResize(EventArgs.Empty);
			this.bool_0 = false;
		}
	}

	// Token: 0x06004B3B RID: 19259 RVA: 0x001E6ACC File Offset: 0x001E4CCC
	protected override void OnHandleDestroyed(EventArgs e)
	{
		base.OnHandleDestroyed(e);
		if (this.igraphicsContext_0 != null)
		{
			this.igraphicsContext_0.Dispose();
			this.igraphicsContext_0 = null;
		}
		if (this.ginterface37_0 != null)
		{
			this.ginterface37_0.GetWindowInfo().Dispose();
			this.ginterface37_0 = null;
		}
	}

	// Token: 0x06004B3C RID: 19260 RVA: 0x000346B2 File Offset: 0x000328B2
	protected override void OnPaint(PaintEventArgs e)
	{
		this.method_3();
		if (this.bool_1)
		{
			e.Graphics.Clear(this.BackColor);
		}
		base.OnPaint(e);
	}

	// Token: 0x06004B3D RID: 19261 RVA: 0x001E6B1C File Offset: 0x001E4D1C
	protected override void OnResize(EventArgs e)
	{
		if (!base.IsHandleCreated)
		{
			this.bool_0 = true;
			return;
		}
		if (Configuration.RunningOnMacOS)
		{
			NewGLControl.GDelegate115 method = new NewGLControl.GDelegate115(this.method_4);
			base.BeginInvoke(method);
		}
		else if (this.igraphicsContext_0 != null)
		{
			this.igraphicsContext_0.Update(this.method_1().GetWindowInfo());
		}
		base.OnResize(e);
	}

	// Token: 0x06004B3E RID: 19262 RVA: 0x000346DA File Offset: 0x000328DA
	public void method_4()
	{
		if (this.igraphicsContext_0 != null)
		{
			this.igraphicsContext_0.Update(this.method_1().GetWindowInfo());
		}
	}

	// Token: 0x06004B3F RID: 19263 RVA: 0x000346FA File Offset: 0x000328FA
	protected override void OnParentChanged(EventArgs e)
	{
		if (this.igraphicsContext_0 != null)
		{
			this.igraphicsContext_0.Update(this.method_1().GetWindowInfo());
		}
		base.OnParentChanged(e);
	}

	// Token: 0x06004B40 RID: 19264 RVA: 0x00034721 File Offset: 0x00032921
	public virtual void PresentFrame()
	{
		this.method_3();
		this.method_6().SwapBuffers();
	}

	// Token: 0x06004B41 RID: 19265 RVA: 0x00034734 File Offset: 0x00032934
	public void method_5()
	{
		this.method_3();
		this.method_6().MakeCurrent(this.method_1().GetWindowInfo());
	}

	// Token: 0x06004B42 RID: 19266 RVA: 0x00034752 File Offset: 0x00032952
	public IGraphicsContext method_6()
	{
		this.method_3();
		return this.igraphicsContext_0;
	}

	// Token: 0x06004B43 RID: 19267 RVA: 0x00034760 File Offset: 0x00032960
	public GraphicsMode method_7()
	{
		this.method_3();
		return this.method_6().GraphicsMode;
	}

	// Token: 0x06004B44 RID: 19268 RVA: 0x00034773 File Offset: 0x00032973
	public GraphicsContextFlags method_8()
	{
		return this.graphicsContextFlags_0;
	}

	// Token: 0x06004B45 RID: 19269 RVA: 0x0003477B File Offset: 0x0003297B
	public IWindowInfo method_9()
	{
		return this.ginterface37_0.GetWindowInfo();
	}

	// Token: 0x06004B46 RID: 19270 RVA: 0x00034788 File Offset: 0x00032988
	public static void smethod_8()
	{
		if (NewGLControl.smethod_4())
		{
			NewGLControl.eglToggleWindowed();
		}
		NewGLControl.smethod_1(!NewGLControl.smethod_0());
	}

	// Token: 0x06004B47 RID: 19271
	[DllImport("libEGL.dll")]
	private static extern void eglToggleWindowed();

	// Token: 0x04003815 RID: 14357
	private IGraphicsContext igraphicsContext_0;

	// Token: 0x04003816 RID: 14358
	private GInterface37 ginterface37_0;

	// Token: 0x04003817 RID: 14359
	private GraphicsMode graphicsMode_0;

	// Token: 0x04003818 RID: 14360
	private int int_0;

	// Token: 0x04003819 RID: 14361
	private int int_1;

	// Token: 0x0400381A RID: 14362
	private GraphicsContextFlags graphicsContextFlags_0;

	// Token: 0x0400381B RID: 14363
	private bool? nullable_0;

	// Token: 0x0400381C RID: 14364
	private bool bool_0;

	// Token: 0x0400381D RID: 14365
	private readonly bool bool_1;

	// Token: 0x0400381E RID: 14366
	private static bool bool_2;

	// Token: 0x0400381F RID: 14367
	private static bool bool_3;

	// Token: 0x04003820 RID: 14368
	private static bool bool_4;

	// Token: 0x04003821 RID: 14369
	private static bool bool_5;

	// Token: 0x02000A99 RID: 2713
	// (Invoke) Token: 0x06004B4B RID: 19275
	public delegate void GDelegate115();
}
