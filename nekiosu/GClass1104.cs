using System;
using System.Drawing;
using OpenTK;
using OpenTK.Graphics.ES20;

// Token: 0x020007FA RID: 2042
[Attribute2]
public sealed class GClass1104 : GClass1103
{
	// Token: 0x06003B0D RID: 15117 RVA: 0x001880F0 File Offset: 0x001862F0
	protected override GClass1419 CreateTexture(GStruct88 gstruct88_3, GStruct88 gstruct88_4)
	{
		GStruct88 gstruct88_5;
		GStruct88 gstruct88_6;
		GClass1104.smethod_0(gstruct88_3, out gstruct88_5, out gstruct88_6);
		return this.method_12(gstruct88_4, gstruct88_5, gstruct88_6);
	}

	// Token: 0x06003B0E RID: 15118 RVA: 0x00188110 File Offset: 0x00186310
	internal static void smethod_0(GStruct88 gstruct88_3, out GStruct88 gstruct88_4, out GStruct88 gstruct88_5)
	{
		GStruct88 gstruct88_6 = new GStruct88(gstruct88_3.R, gstruct88_3.G, gstruct88_3.B, 180);
		gstruct88_4 = GClass1607.smethod_1(gstruct88_6, 0.5f);
		gstruct88_5 = GClass1607.smethod_2(gstruct88_6, 0.1f);
	}

	// Token: 0x06003B0F RID: 15119 RVA: 0x00188160 File Offset: 0x00186360
	private GClass1419 method_11(GStruct88 gstruct88_3, GStruct88 gstruct88_4, GStruct88 gstruct88_5, GStruct88 gstruct88_6, float float_1)
	{
		GClass1391 gclass = new GClass1391(128, 1, null);
		GClass1419 result;
		try
		{
			gclass.method_5();
			GL.Disable(2929);
			GL.Disable(3042);
			GL.ClearColor(0.859f, 0.439f, 0.576f, 1f);
			GL.Clear(16384);
			GL.ClearColor(0f, 0f, 0f, 0f);
			GControl1.gclass1399_2.gclass608_0["g_ProjMatrix"] = Matrix4.CreateOrthographicOffCenter(0f, 1f, 1f, -1f, -1f, 1f);
			GControl1.gclass1399_2.method_2();
			this.gclass1428_1.method_4(new GStruct144
			{
				Position = new GStruct84(-0.5f, 0f),
				Colour = GStruct88.TransparentBlack
			});
			this.gclass1428_1.method_4(new GStruct144
			{
				Position = new GStruct84(0f, 0f),
				Colour = GStruct88.TransparentBlack
			});
			this.gclass1428_1.method_4(new GStruct144
			{
				Position = new GStruct84(0.078125f - float_1, 0f),
				Colour = gstruct88_3
			});
			this.gclass1428_1.method_4(new GStruct144
			{
				Position = new GStruct84(0.078125f + float_1, 0f),
				Colour = gstruct88_4
			});
			this.gclass1428_1.method_4(new GStruct144
			{
				Position = new GStruct84(0.1875f - float_1, 0f),
				Colour = gstruct88_4
			});
			this.gclass1428_1.method_4(new GStruct144
			{
				Position = new GStruct84(0.1875f + float_1, 0f),
				Colour = gstruct88_6
			});
			this.gclass1428_1.method_4(new GStruct144
			{
				Position = new GStruct84(1f, 0f),
				Colour = gstruct88_5
			});
			this.gclass1428_1.method_4(new GStruct144
			{
				Position = new GStruct84(1.5f, 0f),
				Colour = gstruct88_5
			});
			this.gclass1428_1.method_5();
			GControl1.gclass1399_2.method_3();
			GControl1.gclass1399_2.gclass608_0["g_ProjMatrix"] = GControl1.matrix4_0;
			if (!GControl1.bool_6)
			{
				gclass.method_6();
				GL.Clear(16384);
			}
			GL.Enable(3042);
			result = gclass.method_0();
		}
		finally
		{
			((IDisposable)gclass).Dispose();
		}
		return result;
	}

	// Token: 0x06003B10 RID: 15120 RVA: 0x00188444 File Offset: 0x00186644
	private GClass1419 method_12(GStruct88 gstruct88_3, GStruct88 gstruct88_4, GStruct88 gstruct88_5)
	{
		float float_ = Math.Min(Math.Max(0.5f / base.GetBodyWidth(), 0.01171875f), 0.0625f);
		GStruct88 gstruct88_6 = new GStruct88(0, 0, 0, 64);
		return this.method_11(gstruct88_6, gstruct88_3, gstruct88_4, gstruct88_5, float_);
	}

	// Token: 0x06003B11 RID: 15121 RVA: 0x0002AAD2 File Offset: 0x00028CD2
	protected override Size GetTextureSize()
	{
		return new Size(128, 1);
	}

	// Token: 0x04002BBB RID: 11195
	private GClass1428<GStruct144> gclass1428_1 = new GClass1428<GStruct144>(8, 1, 3);
}
