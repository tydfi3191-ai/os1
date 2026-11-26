using System;
using System.Drawing;
using System.Threading;
using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.ES20;

// Token: 0x02000A9A RID: 2714
public partial class GControl1 : NewGLControl
{
	// Token: 0x17000313 RID: 787
	// (get) Token: 0x06004B4E RID: 19278 RVA: 0x000347C2 File Offset: 0x000329C2
	// (set) Token: 0x06004B4F RID: 19279 RVA: 0x000347C9 File Offset: 0x000329C9
	internal static int BufferContextGeneration { get; private set; }

	// Token: 0x06004B50 RID: 19280 RVA: 0x000347D1 File Offset: 0x000329D1
	internal static void smethod_9(IGraphicsContext igraphicsContext_2)
	{
		if (igraphicsContext_2 == null || igraphicsContext_2.IsDisposed)
		{
			throw new InvalidOperationException("A live graphics context is required for buffer rendering.");
		}
		if (GControl1.igraphicsContext_1 == igraphicsContext_2)
		{
			return;
		}
		GControl1.igraphicsContext_1 = igraphicsContext_2;
		GControl1.BufferContextGeneration++;
		GControl1.smethod_10();
	}

	// Token: 0x06004B51 RID: 19281 RVA: 0x001E6BC8 File Offset: 0x001E4DC8
	internal static void smethod_10()
	{
		int[] array = GControl1.int_3;
		int num = 0;
		GControl1.int_3[1] = -1;
		array[num] = -1;
	}

	// Token: 0x06004B52 RID: 19282 RVA: 0x001E6BE8 File Offset: 0x001E4DE8
	internal static void smethod_11(int int_5, int int_6)
	{
		IGraphicsContext currentContext = GraphicsContext.CurrentContext;
		if (currentContext != null && !currentContext.IsDisposed)
		{
			GControl1.smethod_9(currentContext);
			if (int_5 != 0)
			{
				if (int_6 == GControl1.BufferContextGeneration)
				{
					GL.DeleteBuffers(1, ref int_5);
					GControl1.smethod_10();
					return;
				}
			}
			return;
		}
	}

	// Token: 0x06004B53 RID: 19283 RVA: 0x00034809 File Offset: 0x00032A09
	public GControl1(GraphicsMode graphicsMode_1, int int_5, int int_6, GraphicsContextFlags graphicsContextFlags_1) : base(graphicsMode_1, int_5, int_6, graphicsContextFlags_1)
	{
	}

	// Token: 0x06004B54 RID: 19284 RVA: 0x001E6C28 File Offset: 0x001E4E28
	internal void method_10()
	{
		GControl1.smethod_9(base.method_6());
		GControl1.smethod_12();
		GControl1.bool_6 = (NewGLControl.smethod_4() || GControl1.smethod_13("GL_ARB_framebuffer_object"));
		GControl1.bool_7 = (NewGLControl.smethod_4() || GControl1.smethod_13("ARB_vertex_buffer_object"));
		string @string = GL.GetString(7938);
		GControl1.version_0 = new Version(@string.Split(new char[]
		{
			' '
		})[NewGLControl.smethod_4() ? 2 : 0]);
		@string = GL.GetString(35724);
		if (!string.IsNullOrEmpty(@string))
		{
			try
			{
				GControl1.version_1 = new Version(@string.Split(new char[]
				{
					' '
				})[NewGLControl.smethod_4() ? 4 : 0]);
			}
			catch (Exception exception_)
			{
				GClass1479.smethod_3(exception_, "couldn't set GLSL version using string '" + @string + "'", GEnum206.Runtime);
			}
		}
		if (GControl1.version_1 == null)
		{
			GControl1.version_1 = new Version();
		}
		GL.Disable(2929);
		GL.Disable(2960);
		GL.Enable(3042);
		GControl1.int_2 = GL.GetInteger(3379);
		GControl1.gclass1399_0 = GClass1398.smethod_5(GEnum202.Texture2D, GEnum266.Texture, false);
		GControl1.gclass1399_1 = GClass1398.smethod_5(GEnum202.Texture3D, GEnum266.Texture, false);
		GControl1.gclass1399_2 = GClass1398.smethod_5(GEnum202.Colour, GEnum266.Colour, false);
		GControl1.gclass1399_3 = GClass1398.smethod_5(GEnum202.Particle, GEnum266.Texture, false);
		GClass1479.smethod_4(string.Format("GL Initialized\r\n                        GL Version:                 {0}\r\n                        GL Renderer:                {1}\r\n                        GL Shader Language version: {2}\r\n                        GL Vendor:                  {3}\r\n                        GL Extensions:              {4}\r\n                        GL Context:                 {5}", new object[]
		{
			GL.GetString(7938),
			GL.GetString(7937),
			GL.GetString(35724),
			GControl1.smethod_23(),
			GL.GetString(7939),
			base.method_7()
		}), GEnum206.Runtime, (GEnum245)2);
	}

	// Token: 0x06004B55 RID: 19285 RVA: 0x00034816 File Offset: 0x00032A16
	private static void smethod_12()
	{
		if (GClass1189.smethod_6())
		{
			GClass1189.smethod_7(false);
			if (GClass1189.smethod_6() || GClass1189.smethod_0() != GEnum241.OK)
			{
				GClass1479.smethod_4(string.Format("Failed to disable ThreadedOptimisations: {0}", GClass1189.smethod_0()), GEnum206.Runtime, (GEnum245)2);
			}
		}
	}

	// Token: 0x06004B56 RID: 19286 RVA: 0x001E6DE4 File Offset: 0x001E4FE4
	internal static bool smethod_13(string string_1)
	{
		try
		{
			if (string.IsNullOrEmpty(GControl1.string_0))
			{
				GControl1.string_0 = GL.GetString(7939);
			}
			return GControl1.string_0.Contains(string_1);
		}
		catch
		{
		}
		return false;
	}

	// Token: 0x06004B57 RID: 19287 RVA: 0x001E6E30 File Offset: 0x001E5030
	internal static void smethod_14(Rectangle? nullable_1)
	{
		Rectangle rectangle = nullable_1 ?? GControl1.rectangle_1;
		if (rectangle.Width < 0)
		{
			rectangle.X += rectangle.Width;
			rectangle.Width = -rectangle.Width;
		}
		if (rectangle.Height < 0)
		{
			rectangle.Y += rectangle.Height;
			rectangle.Height = -rectangle.Height;
		}
		if (GControl1.rectangle_0 == rectangle)
		{
			return;
		}
		bool flag = GControl1.rectangle_0 != GControl1.rectangle_1;
		bool flag2 = rectangle != GControl1.rectangle_1;
		GControl1.rectangle_0 = rectangle;
		if (flag != flag2)
		{
			if (!flag2)
			{
				GL.Disable(3089);
				return;
			}
			GL.Enable(3089);
		}
		if (flag2)
		{
			GL.Scissor(GControl1.rectangle_0.X, GControl1.rectangle_0.Y, GControl1.rectangle_0.Width, GControl1.rectangle_0.Height);
		}
	}

	// Token: 0x06004B58 RID: 19288 RVA: 0x001E6F30 File Offset: 0x001E5130
	internal static void smethod_15(Rectangle? nullable_1)
	{
		if (nullable_1 != null)
		{
			GControl1.rectangle_1 = nullable_1.Value;
			if (GControl1.rectangle_1.Width < 0)
			{
				GControl1.rectangle_1.X = GControl1.rectangle_1.X + GControl1.rectangle_1.Width;
				GControl1.rectangle_1.Width = -GControl1.rectangle_1.Width;
			}
			if (GControl1.rectangle_1.Height < 0)
			{
				GControl1.rectangle_1.Y = GControl1.rectangle_1.Y + GControl1.rectangle_1.Height;
				GControl1.rectangle_1.Height = -GControl1.rectangle_1.Height;
			}
			GL.Viewport(GControl1.rectangle_1.Left, GControl1.rectangle_1.Top, GControl1.rectangle_1.Width, GControl1.rectangle_1.Height);
		}
		else
		{
			Vector2 vector;
			vector..ctor(0f, (float)GClass1187.int_11);
			if (GClass1486.gclass1491_142)
			{
				Vector2 vector2;
				vector2..ctor((float)(GClass1187.size_0.Width - GClass1187.gclass1433_0.int_0) / 2f, (float)(GClass1187.size_0.Height - GClass1187.gclass1433_0.int_1 - GClass1187.smethod_16()) / 2f);
				vector += vector2 * new Vector2((float)(100 + GClass1486.gclass1493_23), (float)(100 - GClass1486.gclass1493_24)) / 100f;
			}
			GControl1.rectangle_1 = new Rectangle((int)vector.X, (int)vector.Y, GClass1187.gclass1433_0.int_0, GClass1187.gclass1433_0.int_1);
			GL.Viewport(GControl1.rectangle_1.Left, GControl1.rectangle_1.Top, GControl1.rectangle_1.Width, GControl1.rectangle_1.Height);
			GControl1.smethod_16(null);
		}
		GControl1.smethod_14(new Rectangle?(GControl1.rectangle_1));
	}

	// Token: 0x06004B59 RID: 19289 RVA: 0x001E7114 File Offset: 0x001E5314
	internal static void smethod_16(Rectangle? nullable_1)
	{
		GControl1.rectangle_2 = (nullable_1 ?? new Rectangle(0, 0, GClass1187.gclass1433_0.int_0, GClass1187.gclass1433_0.int_1));
		GControl1.matrix4_0 = Matrix4.CreateOrthographicOffCenter((float)GControl1.rectangle_2.Left, (float)GControl1.rectangle_2.Right, (float)GControl1.rectangle_2.Bottom, (float)GControl1.rectangle_2.Top, -1f, 1f);
		GClass1399.smethod_0("g_ProjMatrix", GControl1.matrix4_0);
	}

	// Token: 0x06004B5A RID: 19290 RVA: 0x0003484E File Offset: 0x00032A4E
	internal static GStruct83 smethod_17()
	{
		return new GStruct83(0, GClass1187.gclass1433_0.int_1 - GControl1.rectangle_1.Height, GControl1.rectangle_1.Width, GControl1.rectangle_1.Height);
	}

	// Token: 0x06004B5B RID: 19291 RVA: 0x0003487F File Offset: 0x00032A7F
	internal static void smethod_18()
	{
		GControl1.smethod_9(GraphicsContext.CurrentContext);
		GControl1.smethod_10();
		GControl1.int_4 = -1;
		GControl1.blendingFactorSrc_0 = 0;
		GControl1.blendingFactorDest_0 = 0;
		GControl1.rectangle_0 = new Rectangle(0, 0, 0, 0);
	}

	// Token: 0x06004B5C RID: 19292 RVA: 0x001E71AC File Offset: 0x001E53AC
	internal static bool smethod_19(BufferTarget bufferTarget_0, int int_5)
	{
		int num = bufferTarget_0 - 34962;
		if (GControl1.int_3[num] == int_5)
		{
			return false;
		}
		GControl1.int_3[num] = int_5;
		GL.BindBuffer(bufferTarget_0, int_5);
		return true;
	}

	// Token: 0x06004B5D RID: 19293 RVA: 0x000348B0 File Offset: 0x00032AB0
	internal static void smethod_20(int int_5)
	{
		if (GControl1.int_4 != int_5)
		{
			if (GClass1405.gclass1405_0 != null)
			{
				GClass1405.gclass1405_0.method_28().method_5();
			}
			GL.BindTexture(3553, int_5);
			GControl1.int_4 = int_5;
		}
	}

	// Token: 0x06004B5E RID: 19294 RVA: 0x000348E1 File Offset: 0x00032AE1
	internal static void smethod_21()
	{
		GL.BlendFunc(GControl1.blendingFactorSrc_0, GControl1.blendingFactorDest_0);
	}

	// Token: 0x06004B5F RID: 19295 RVA: 0x000348F2 File Offset: 0x00032AF2
	internal static void smethod_22(BlendingFactorSrc blendingFactorSrc_1, BlendingFactorDest blendingFactorDest_1)
	{
		if (!GClass1486.gclass1491_152 && (GControl1.blendingFactorSrc_0 != blendingFactorSrc_1 || GControl1.blendingFactorDest_0 != blendingFactorDest_1))
		{
			GL.BlendFunc(blendingFactorSrc_1, blendingFactorDest_1);
			GControl1.blendingFactorSrc_0 = blendingFactorSrc_1;
			GControl1.blendingFactorDest_0 = blendingFactorDest_1;
		}
	}

	// Token: 0x06004B60 RID: 19296 RVA: 0x00034923 File Offset: 0x00032B23
	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		GControl1.autoResetEvent_0.Set();
	}

	// Token: 0x06004B61 RID: 19297 RVA: 0x00034937 File Offset: 0x00032B37
	public override void PresentFrame()
	{
		base.PresentFrame();
		if (GClass1486.gclass1491_132)
		{
			GClass1187.gclass1472_0.method_6(GEnum205.Draw);
			this.method_11();
			GClass1187.gclass1472_0.method_8(GEnum205.Draw);
		}
	}

	// Token: 0x06004B62 RID: 19298 RVA: 0x00034967 File Offset: 0x00032B67
	public void method_11()
	{
		GL.Flush();
		GL.Finish();
	}

	// Token: 0x06004B63 RID: 19299 RVA: 0x00034973 File Offset: 0x00032B73
	public static string smethod_23()
	{
		return GL.GetString(7936);
	}

	// Token: 0x04003823 RID: 14371
	private static string string_0;

	// Token: 0x04003824 RID: 14372
	internal static int int_2;

	// Token: 0x04003825 RID: 14373
	internal static Version version_0;

	// Token: 0x04003826 RID: 14374
	internal static Version version_1;

	// Token: 0x04003827 RID: 14375
	internal static bool bool_6;

	// Token: 0x04003828 RID: 14376
	internal static bool bool_7;

	// Token: 0x04003829 RID: 14377
	internal static Matrix4 matrix4_0;

	// Token: 0x0400382A RID: 14378
	internal static GClass1399 gclass1399_0;

	// Token: 0x0400382B RID: 14379
	internal static GClass1399 gclass1399_1;

	// Token: 0x0400382C RID: 14380
	internal static GClass1399 gclass1399_2;

	// Token: 0x0400382D RID: 14381
	internal static GClass1399 gclass1399_3;

	// Token: 0x0400382E RID: 14382
	internal static AutoResetEvent autoResetEvent_0 = new AutoResetEvent(false);

	// Token: 0x0400382F RID: 14383
	internal static Rectangle rectangle_0;

	// Token: 0x04003830 RID: 14384
	internal static Rectangle rectangle_1;

	// Token: 0x04003831 RID: 14385
	internal static Rectangle rectangle_2;

	// Token: 0x04003832 RID: 14386
	private static int[] int_3 = new int[]
	{
		-1,
		-1
	};

	// Token: 0x04003833 RID: 14387
	private static IGraphicsContext igraphicsContext_1;

	// Token: 0x04003835 RID: 14389
	private static int int_4 = -1;

	// Token: 0x04003836 RID: 14390
	private static BlendingFactorSrc blendingFactorSrc_0;

	// Token: 0x04003837 RID: 14391
	private static BlendingFactorDest blendingFactorDest_0;
}
