using System;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Platform;
using OpenTK.Platform.MacOS;

// Token: 0x02000BE5 RID: 3045
public sealed class GClass1553 : IDisposable, IGraphicsContext, IGraphicsContextInternal
{
	// Token: 0x17000322 RID: 802
	// (get) Token: 0x06005326 RID: 21286 RVA: 0x000399DC File Offset: 0x00037BDC
	public bool IsCurrent
	{
		get
		{
			return this.contextHandle_0.Handle == GClass394.aglGetCurrentContext();
		}
	}

	// Token: 0x17000323 RID: 803
	// (get) Token: 0x06005327 RID: 21287 RVA: 0x0020E9E4 File Offset: 0x0020CBE4
	// (set) Token: 0x06005328 RID: 21288 RVA: 0x000399F3 File Offset: 0x00037BF3
	public int SwapInterval
	{
		get
		{
			int result = 0;
			if (GClass394.aglGetInteger(this.contextHandle_0.Handle, (GClass394.GEnum66)222, out result))
			{
				return result;
			}
			this.method_3("aglGetInteger");
			return 0;
		}
		set
		{
			if (!GClass394.aglSetInteger(this.contextHandle_0.Handle, (GClass394.GEnum66)222, ref value))
			{
				this.method_3("aglSetInteger");
			}
		}
	}

	// Token: 0x17000324 RID: 804
	// (get) Token: 0x06005329 RID: 21289 RVA: 0x00039A19 File Offset: 0x00037C19
	public bool IsDisposed
	{
		get
		{
			return this.bool_0;
		}
	}

	// Token: 0x17000325 RID: 805
	// (get) Token: 0x0600532A RID: 21290 RVA: 0x00039A21 File Offset: 0x00037C21
	// (set) Token: 0x0600532B RID: 21291 RVA: 0x00039A2C File Offset: 0x00037C2C
	public bool VSync
	{
		get
		{
			return this.SwapInterval != 0;
		}
		set
		{
			this.SwapInterval = ((value > false) ? 1 : 0);
		}
	}

	// Token: 0x17000326 RID: 806
	// (get) Token: 0x0600532C RID: 21292 RVA: 0x00039A38 File Offset: 0x00037C38
	public GraphicsMode GraphicsMode
	{
		get
		{
			return this.graphicsMode_0;
		}
	}

	// Token: 0x17000327 RID: 807
	// (get) Token: 0x0600532D RID: 21293 RVA: 0x00039A40 File Offset: 0x00037C40
	// (set) Token: 0x0600532E RID: 21294 RVA: 0x00039A48 File Offset: 0x00037C48
	public bool ErrorChecking
	{
		get
		{
			return this.bool_1;
		}
		set
		{
			this.bool_1 = value;
		}
	}

	// Token: 0x17000328 RID: 808
	// (get) Token: 0x0600532F RID: 21295 RVA: 0x0001264C File Offset: 0x0001084C
	public IGraphicsContext Implementation
	{
		get
		{
			return this;
		}
	}

	// Token: 0x17000329 RID: 809
	// (get) Token: 0x06005330 RID: 21296 RVA: 0x00039A51 File Offset: 0x00037C51
	public ContextHandle Context
	{
		get
		{
			return this.contextHandle_0;
		}
	}

	// Token: 0x06005331 RID: 21297 RVA: 0x0020EA1C File Offset: 0x0020CC1C
	public GClass1553(GraphicsMode graphicsMode_1, IWindowInfo iwindowInfo_1, IGraphicsContext igraphicsContext_1, GetInt getInt_2, GetInt getInt_3)
	{
		IntPtr intPtr = IntPtr.Zero;
		this.getInt_0 = getInt_2;
		this.getInt_1 = getInt_3;
		this.iwindowInfo_0 = iwindowInfo_1;
		if (igraphicsContext_1 is GClass1553)
		{
			intPtr = ((GClass1553)igraphicsContext_1).contextHandle_0.Handle;
		}
		else if (igraphicsContext_1 is GraphicsContext)
		{
			intPtr = ((igraphicsContext_1 != null) ? (igraphicsContext_1 as IGraphicsContextInternal).Context : ((ContextHandle)IntPtr.Zero)).Handle;
		}
		intPtr == IntPtr.Zero;
		this.method_0(graphicsMode_1, this.iwindowInfo_0, intPtr, true);
	}

	// Token: 0x06005332 RID: 21298 RVA: 0x0020EAB4 File Offset: 0x0020CCB4
	private void method_0(GraphicsMode graphicsMode_1, IWindowInfo iwindowInfo_1, IntPtr intptr_0, bool bool_3)
	{
		GClass399 gclass = new GClass399();
		IntPtr intptr_;
		this.method_4(gclass.Method12900(graphicsMode_1.ColorFormat, graphicsMode_1.Depth, graphicsMode_1.Stencil, graphicsMode_1.Samples, graphicsMode_1.AccumulatorFormat, graphicsMode_1.Buffers, graphicsMode_1.Stereo, out intptr_));
		this.method_3("aglChoosePixelFormat");
		this.contextHandle_0 = new ContextHandle(GClass394.aglCreateContext(intptr_, intptr_0));
		this.method_3("aglCreateContext");
		GClass394.aglDestroyPixelFormat(intptr_);
		this.method_3("aglDestroyPixelFormat");
		this.method_2(iwindowInfo_1);
		this.method_1(iwindowInfo_1);
		this.Update(iwindowInfo_1);
		this.MakeCurrent(iwindowInfo_1);
		this.igraphicsContext_0 = new GraphicsContext(this.contextHandle_0, new GraphicsContext.GetAddressDelegate(this.GetAddress), () => new ContextHandle(GClass394.aglGetCurrentContext()));
	}

	// Token: 0x06005333 RID: 21299 RVA: 0x0020EB94 File Offset: 0x0020CD94
	private void method_1(IWindowInfo iwindowInfo_1)
	{
		GStruct159 gstruct = GClass1555.smethod_0(iwindowInfo_1.Handle);
		int[] array = new int[4];
		if (this.getInt_0 != null)
		{
			array[0] = (int)gstruct.method_0() + this.getInt_0.Invoke();
		}
		else
		{
			array[0] = (int)gstruct.method_0();
		}
		if (this.getInt_1 != null)
		{
			array[1] = (int)gstruct.method_1() + this.getInt_1.Invoke();
		}
		else
		{
			array[1] = (int)gstruct.method_1();
		}
		array[2] = (int)gstruct.method_2();
		array[3] = (int)gstruct.method_3();
		GClass394.aglSetInteger(this.contextHandle_0.Handle, (GClass394.GEnum66)202, array);
		this.method_3("aglSetInteger");
		GClass394.aglEnable(this.contextHandle_0.Handle, (GClass394.GEnum66)202);
		this.method_3("aglEnable");
	}

	// Token: 0x06005334 RID: 21300 RVA: 0x0020EC60 File Offset: 0x0020CE60
	private void method_2(IWindowInfo iwindowInfo_1)
	{
		IntPtr intptr_ = GClass1553.smethod_0(iwindowInfo_1);
		GClass394.Method9032(this.contextHandle_0.Handle, intptr_);
		this.method_3("aglSetDrawable");
	}

	// Token: 0x06005335 RID: 21301 RVA: 0x00039A59 File Offset: 0x00037C59
	private static IntPtr smethod_0(IWindowInfo iwindowInfo_1)
	{
		return GClass1555.GetWindowPort(GClass1555.GetControlOwner(iwindowInfo_1.Handle));
	}

	// Token: 0x06005336 RID: 21302 RVA: 0x00039A6B File Offset: 0x00037C6B
	public void Update(IWindowInfo iwindowInfo_1)
	{
		this.method_2(iwindowInfo_1);
		this.method_1(iwindowInfo_1);
		GClass394.aglUpdateContext(this.contextHandle_0.Handle);
	}

	// Token: 0x06005337 RID: 21303 RVA: 0x0020EC90 File Offset: 0x0020CE90
	private void method_3(string string_0)
	{
		GClass394.GEnum72 genum = GClass394.aglGetError();
		if (genum != GClass394.GEnum72.NoError)
		{
			throw new Exception(string.Format("AGL Error from function {0}: {1}  {2}", string_0, genum, GClass394.Method9034(genum)));
		}
	}

	// Token: 0x06005338 RID: 21304 RVA: 0x0020ECC4 File Offset: 0x0020CEC4
	public void SwapBuffers()
	{
		if (this.bool_2)
		{
			this.bool_2 = false;
			this.method_2(this.iwindowInfo_0);
			this.Update(this.iwindowInfo_0);
		}
		GClass394.aglSwapBuffers(this.contextHandle_0.Handle);
		this.method_3("aglSwapBuffers");
	}

	// Token: 0x06005339 RID: 21305 RVA: 0x00039A8C File Offset: 0x00037C8C
	public void MakeCurrent(IWindowInfo iwindowInfo_1)
	{
		if (!GClass394.Method9031(this.contextHandle_0.Handle))
		{
			this.method_3("aglSetCurrentContext");
		}
	}

	// Token: 0x0600533A RID: 21306 RVA: 0x00039AAB File Offset: 0x00037CAB
	public void method_4(GraphicsMode graphicsMode_1)
	{
		this.graphicsMode_0 = graphicsMode_1;
	}

	// Token: 0x0600533B RID: 21307 RVA: 0x00039AB4 File Offset: 0x00037CB4
	public void LoadAll()
	{
		this.igraphicsContext_0.LoadAll();
	}

	// Token: 0x0600533C RID: 21308 RVA: 0x0020ED14 File Offset: 0x0020CF14
	~GClass1553()
	{
		this.method_5(false);
	}

	// Token: 0x0600533D RID: 21309 RVA: 0x00039AC1 File Offset: 0x00037CC1
	public void Dispose()
	{
		this.method_5(true);
	}

	// Token: 0x0600533E RID: 21310 RVA: 0x0020ED44 File Offset: 0x0020CF44
	private void method_5(bool bool_3)
	{
		if (this.IsDisposed || this.contextHandle_0.Handle == IntPtr.Zero)
		{
			return;
		}
		GClass394.Method9031(IntPtr.Zero);
		if (GClass394.Method9030(this.contextHandle_0.Handle))
		{
			this.contextHandle_0 = ContextHandle.Zero;
			return;
		}
		if (bool_3)
		{
			throw new Exception(GClass394.Method9034(GClass394.aglGetError()));
		}
		this.bool_0 = true;
	}

	// Token: 0x0600533F RID: 21311 RVA: 0x00039ACA File Offset: 0x00037CCA
	public IntPtr GetAddress(string string_0)
	{
		return GClass1563.smethod_0(string_0);
	}

	// Token: 0x06005340 RID: 21312 RVA: 0x00039AD2 File Offset: 0x00037CD2
	public IntPtr GetAddress(IntPtr intptr_0)
	{
		return GClass1563.smethod_1(intptr_0);
	}

	// Token: 0x04003F40 RID: 16192
	private ContextHandle contextHandle_0;

	// Token: 0x04003F41 RID: 16193
	private GraphicsMode graphicsMode_0;

	// Token: 0x04003F42 RID: 16194
	private IWindowInfo iwindowInfo_0;

	// Token: 0x04003F43 RID: 16195
	private IGraphicsContext igraphicsContext_0;

	// Token: 0x04003F44 RID: 16196
	private bool bool_0;

	// Token: 0x04003F45 RID: 16197
	private bool bool_1;

	// Token: 0x04003F46 RID: 16198
	private readonly GetInt getInt_0;

	// Token: 0x04003F47 RID: 16199
	private readonly GetInt getInt_1;

	// Token: 0x04003F48 RID: 16200
	private bool bool_2 = true;

	// Token: 0x02000BE6 RID: 3046
	[Serializable]
	public sealed class GClass1554
	{
		// Token: 0x04003F49 RID: 16201
		public static readonly GClass1553.GClass1554 instance = new GClass1553.GClass1554();

		// Token: 0x04003F4A RID: 16202
		public static GraphicsContext.GetCurrentContextDelegate getCurrentContextDelegate;
	}
}
