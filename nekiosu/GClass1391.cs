using System;
using System.Drawing;
using OpenTK.Graphics.ES20;

// Token: 0x02000AB1 RID: 2737
public sealed class GClass1391 : IDisposable
{
	// Token: 0x06004BEF RID: 19439 RVA: 0x000351A3 File Offset: 0x000333A3
	internal GClass1391(int int_6, int int_7, RenderbufferInternalFormat? nullable_1 = null) : this(new GClass1420(int_6, int_7), nullable_1)
	{
	}

	// Token: 0x06004BF0 RID: 19440 RVA: 0x001E95F4 File Offset: 0x001E77F4
	internal GClass1391(GClass1420 gclass1420_0, RenderbufferInternalFormat? nullable_1 = null)
	{
		this.method_1(gclass1420_0);
		this.nullable_0 = nullable_1;
		this.rectangle_2 = new Rectangle(0, 0, this.method_2(), this.method_3());
		this.method_0().UploadPixels(new byte[0], 0, 6408);
		this.method_0().FlushPendingUpload();
		if (GControl1.bool_6)
		{
			this.int_3 = GClass1391.int_2;
			GClass1391.int_2 = (this.int_4 = GL.GenFramebuffer());
			GL.BindFramebuffer(36160, this.int_4);
			GL.FramebufferTexture2D(36160, 36064, 3553, this.method_0().GetTextureId(), 0);
			GControl1.smethod_20(0);
			if (nullable_1 != null)
			{
				this.int_5 = GL.GenRenderbuffer();
				GL.BindRenderbuffer(36161, this.int_5);
				GL.RenderbufferStorage(36161, 33189, this.method_2(), this.method_3());
				GL.FramebufferRenderbuffer(36160, 36096, 36161, this.int_5);
				GClass1391.smethod_1(GClass1391.smethod_0() + 1);
			}
			GClass1391.int_2 = this.int_3;
			GL.BindFramebuffer(36160, this.int_3);
			GClass1391.smethod_3(GClass1391.smethod_2() + 1);
		}
	}

	// Token: 0x06004BF1 RID: 19441 RVA: 0x000351B3 File Offset: 0x000333B3
	internal static int smethod_0()
	{
		return GClass1391.int_0;
	}

	// Token: 0x06004BF2 RID: 19442 RVA: 0x000351BA File Offset: 0x000333BA
	private static void smethod_1(int int_6)
	{
		GClass1391.int_0 = int_6;
	}

	// Token: 0x06004BF3 RID: 19443 RVA: 0x000351C2 File Offset: 0x000333C2
	internal static int smethod_2()
	{
		return GClass1391.int_1;
	}

	// Token: 0x06004BF4 RID: 19444 RVA: 0x000351C9 File Offset: 0x000333C9
	private static void smethod_3(int int_6)
	{
		GClass1391.int_1 = int_6;
	}

	// Token: 0x06004BF5 RID: 19445 RVA: 0x000351D1 File Offset: 0x000333D1
	internal GClass1419 method_0()
	{
		return this.gclass1419_0;
	}

	// Token: 0x06004BF6 RID: 19446 RVA: 0x000351D9 File Offset: 0x000333D9
	private void method_1(GClass1419 gclass1419_1)
	{
		this.gclass1419_0 = gclass1419_1;
	}

	// Token: 0x06004BF7 RID: 19447 RVA: 0x000351E2 File Offset: 0x000333E2
	internal int method_2()
	{
		return this.method_0().GetWidth_10758();
	}

	// Token: 0x06004BF8 RID: 19448 RVA: 0x000351EF File Offset: 0x000333EF
	internal int method_3()
	{
		return this.method_0().GetHeight_10756();
	}

	// Token: 0x06004BF9 RID: 19449 RVA: 0x001E974C File Offset: 0x001E794C
	~GClass1391()
	{
		this.method_4(false);
	}

	// Token: 0x06004BFA RID: 19450 RVA: 0x000351FC File Offset: 0x000333FC
	public void Dispose()
	{
		this.method_4(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06004BFB RID: 19451 RVA: 0x0003520B File Offset: 0x0003340B
	protected void method_4(bool bool_2)
	{
		if (this.bool_1)
		{
			return;
		}
		this.bool_1 = true;
		GClass1187.gclass621_0.Schedule(delegate()
		{
			this.method_6();
			if (this.int_4 != -1)
			{
				GL.DeleteFramebuffer(this.int_4);
				GClass1391.smethod_3(GClass1391.smethod_2() - 1);
			}
			if (this.int_5 != -1)
			{
				GL.DeleteRenderbuffer(this.int_5);
				GClass1391.smethod_1(GClass1391.smethod_0() - 1);
			}
			this.int_5 = -1;
			this.int_4 = -1;
		}, false);
	}

	// Token: 0x06004BFC RID: 19452 RVA: 0x001E977C File Offset: 0x001E797C
	internal void method_5()
	{
		if (!this.bool_0)
		{
			this.rectangle_0 = GControl1.rectangle_1;
			this.rectangle_1 = GControl1.rectangle_2;
			if (GControl1.bool_6)
			{
				this.int_3 = GClass1391.int_2;
				GClass1391.int_2 = this.int_4;
				GL.BindFramebuffer(36160, this.int_4);
			}
			GL.Clear(16640);
			if (this.rectangle_2 != this.rectangle_0)
			{
				GControl1.smethod_15(new Rectangle?(this.rectangle_2));
				GControl1.smethod_16(new Rectangle?(this.rectangle_2));
			}
			this.bool_0 = true;
		}
	}

	// Token: 0x06004BFD RID: 19453 RVA: 0x001E981C File Offset: 0x001E7A1C
	internal void method_6()
	{
		if (this.bool_0)
		{
			if (GControl1.bool_6)
			{
				GClass1391.int_2 = this.int_3;
				GL.BindFramebuffer(36160, this.int_3);
			}
			else
			{
				GControl1.smethod_20(this.method_0().GetTextureId());
				GL.TexParameter(3553, 10241, 9729);
				GL.TexParameter(3553, 10240, 9729);
				GL.CopyTexImage2D(3553, 0, 6408, 0, 0, this.method_2(), this.method_3(), 0);
			}
			if (GControl1.rectangle_1 != this.rectangle_0)
			{
				GControl1.smethod_15(new Rectangle?(this.rectangle_0));
				GControl1.smethod_16(new Rectangle?(this.rectangle_1));
			}
			this.bool_0 = false;
		}
	}

	// Token: 0x06004BFE RID: 19454 RVA: 0x001E98E8 File Offset: 0x001E7AE8
	private void method_7()
	{
		this.method_6();
		if (this.int_4 != -1)
		{
			GL.DeleteFramebuffer(this.int_4);
			GClass1391.smethod_3(GClass1391.smethod_2() - 1);
		}
		if (this.int_5 != -1)
		{
			GL.DeleteRenderbuffer(this.int_5);
			GClass1391.smethod_1(GClass1391.smethod_0() - 1);
		}
		this.int_5 = -1;
		this.int_4 = -1;
	}

	// Token: 0x04003882 RID: 14466
	private static int int_0;

	// Token: 0x04003883 RID: 14467
	private static int int_1;

	// Token: 0x04003884 RID: 14468
	private GClass1419 gclass1419_0;

	// Token: 0x04003885 RID: 14469
	private static int int_2;

	// Token: 0x04003886 RID: 14470
	private int int_3;

	// Token: 0x04003887 RID: 14471
	private Rectangle rectangle_0;

	// Token: 0x04003888 RID: 14472
	private Rectangle rectangle_1;

	// Token: 0x04003889 RID: 14473
	private Rectangle rectangle_2;

	// Token: 0x0400388A RID: 14474
	private bool bool_0;

	// Token: 0x0400388B RID: 14475
	private bool bool_1;

	// Token: 0x0400388C RID: 14476
	private int int_4 = -1;

	// Token: 0x0400388D RID: 14477
	private int int_5 = -1;

	// Token: 0x0400388E RID: 14478
	private RenderbufferInternalFormat? nullable_0;
}
