using System;
using System.Runtime.InteropServices;
using OpenTK.Graphics.ES20;

// Token: 0x02000AA3 RID: 2723
public sealed class GClass1420 : GClass1419
{
	// Token: 0x06004B87 RID: 19335 RVA: 0x00034AD4 File Offset: 0x00032CD4
	public GClass1420(int int_8, int int_9)
	{
		this.SetWidth_10759(int_8);
		this.SetHeight_10757(int_9);
	}

	// Token: 0x06004B88 RID: 19336 RVA: 0x00034AEA File Offset: 0x00032CEA
	public override int GetHeight_10756()
	{
		return this.int_2;
	}

	// Token: 0x06004B89 RID: 19337 RVA: 0x00034AF2 File Offset: 0x00032CF2
	public override void SetHeight_10757(int int_8)
	{
		this.int_2 = int_8;
	}

	// Token: 0x06004B8A RID: 19338 RVA: 0x00034AFB File Offset: 0x00032CFB
	public override int GetWidth_10758()
	{
		return this.int_3;
	}

	// Token: 0x06004B8B RID: 19339 RVA: 0x00034B03 File Offset: 0x00032D03
	public override void SetWidth_10759(int int_8)
	{
		this.int_3 = int_8;
	}

	// Token: 0x06004B8C RID: 19340 RVA: 0x00034B0C File Offset: 0x00032D0C
	public override bool HasContent()
	{
		return this.int_6 > 0 || this.byte_0 != null;
	}

	// Token: 0x06004B8D RID: 19341 RVA: 0x00034B22 File Offset: 0x00032D22
	public override int GetTextureId()
	{
		if (this.byte_0 != null)
		{
			this.FlushPendingUpload();
		}
		return this.int_6;
	}

	// Token: 0x06004B8E RID: 19342 RVA: 0x00034B39 File Offset: 0x00032D39
	public static void smethod_6()
	{
		GClass1420.gclass1426_0 = new GClass1427<GStruct140>(1, 100);
	}

	// Token: 0x06004B8F RID: 19343 RVA: 0x00034B48 File Offset: 0x00032D48
	protected override void DisposeCore(bool bool_2)
	{
		base.DisposeCore(bool_2);
		this.method_1();
	}

	// Token: 0x06004B90 RID: 19344 RVA: 0x001E8408 File Offset: 0x001E6608
	private void method_1()
	{
		GClass1420.GClass1386 textureDeleter = new GClass1420.GClass1386();
		lock (this)
		{
			if (this.byte_0 != null)
			{
				GClass1419.smethod_5(this.byte_0);
			}
			this.byte_0 = null;
		}
		textureDeleter.int_0 = this.int_6;
		GControl3 gcontrol = GClass1187.smethod_0();
		if (textureDeleter.int_0 > 0 && gcontrol != null && !gcontrol.IsDisposed)
		{
			GClass1187.gclass621_0.Schedule(delegate()
			{
				try
				{
					GClass1187.gclass1472_0.method_5(GEnum276.TextureUnload);
					GL.DeleteTextures(1, new int[]
					{
						textureDeleter.int_0
					});
				}
				catch
				{
				}
			}, true);
			this.int_6 = 0;
			return;
		}
	}

	// Token: 0x06004B91 RID: 19345 RVA: 0x001E84B8 File Offset: 0x001E66B8
	private static void smethod_7(ref GStruct84 gstruct84_0, float float_0, float float_1)
	{
		float x = gstruct84_0.X;
		gstruct84_0.X = gstruct84_0.X * float_1 - gstruct84_0.Y * float_0;
		gstruct84_0.Y = x * float_0 + gstruct84_0.Y * float_1;
	}

	// Token: 0x06004B92 RID: 19346 RVA: 0x001E84F8 File Offset: 0x001E66F8
	public override void Draw(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct88 gstruct88_0, GStruct84 gstruct84_2, float float_0, GStruct83? nullable_0, GClass1426<GStruct140> gclass1426_1 = null)
	{
		if (this.TryBind())
		{
			GStruct83 gstruct = (nullable_0 == null) ? new GStruct83(0, 0, this.GetWidth_10758(), this.GetHeight_10756()) : nullable_0.Value;
			float num = (float)gstruct.Height * Math.Abs(gstruct84_2.Y);
			float num2 = (float)gstruct.Width * Math.Abs(gstruct84_2.X);
			GStruct84 gstruct84_3 = new GStruct84(gstruct84_1.X * num2 / (float)gstruct.Width, gstruct84_1.Y * num / (float)gstruct.Height);
			GStruct84 gstruct2 = new GStruct84(0f, 0f);
			GStruct84 gstruct3 = new GStruct84(num2, 0f);
			GStruct84 gstruct4 = new GStruct84(0f, num);
			GStruct84 gstruct5 = new GStruct84(num2, num);
			gstruct2 -= gstruct84_3;
			gstruct3 -= gstruct84_3;
			gstruct4 -= gstruct84_3;
			gstruct5 -= gstruct84_3;
			if (float_0 != 0f)
			{
				float float_ = (float)Math.Sin((double)float_0);
				float float_2 = (float)Math.Cos((double)float_0);
				GClass1420.smethod_7(ref gstruct2, float_, float_2);
				GClass1420.smethod_7(ref gstruct3, float_, float_2);
				GClass1420.smethod_7(ref gstruct4, float_, float_2);
				GClass1420.smethod_7(ref gstruct5, float_, float_2);
			}
			gstruct2 += gstruct84_0;
			gstruct3 += gstruct84_0;
			gstruct4 += gstruct84_0;
			gstruct5 += gstruct84_0;
			GStruct182 gstruct6 = new GStruct182((float)gstruct.X / (float)this.int_1, (float)gstruct.Y / (float)this.int_0, (float)gstruct.Width / (float)this.int_1, (float)gstruct.Height / (float)this.int_0);
			if (gstruct84_2.Y < 0f)
			{
				gstruct6.Y = gstruct6.method_3();
				gstruct6.Height = 0f - gstruct6.Height;
			}
			if (gstruct84_2.X < 0f)
			{
				gstruct6.X = gstruct6.method_2();
				gstruct6.Width = 0f - gstruct6.Width;
			}
			if (gclass1426_1 == null)
			{
				gclass1426_1 = GClass1420.gclass1426_0;
			}
			gclass1426_1.method_4(new GStruct140
			{
				Position = gstruct4,
				TexturePosition = new GStruct84(gstruct6.method_0(), gstruct6.method_3()),
				Colour = gstruct88_0
			});
			gclass1426_1.method_4(new GStruct140
			{
				Position = gstruct5,
				TexturePosition = new GStruct84(gstruct6.method_2(), gstruct6.method_3()),
				Colour = gstruct88_0
			});
			gclass1426_1.method_4(new GStruct140
			{
				Position = gstruct3,
				TexturePosition = new GStruct84(gstruct6.method_2(), gstruct6.method_1()),
				Colour = gstruct88_0
			});
			gclass1426_1.method_4(new GStruct140
			{
				Position = gstruct2,
				TexturePosition = new GStruct84(gstruct6.method_0(), gstruct6.method_1()),
				Colour = gstruct88_0
			});
		}
	}

	// Token: 0x06004B93 RID: 19347 RVA: 0x00034B57 File Offset: 0x00032D57
	private void method_2()
	{
		this.textureWrapMode_1 = this.textureWrapMode_0;
		GL.TexParameter(3553, 10242, this.textureWrapMode_1);
		GL.TexParameter(3553, 10243, this.textureWrapMode_1);
	}

	// Token: 0x06004B94 RID: 19348 RVA: 0x001E87F4 File Offset: 0x001E69F4
	public void method_3(byte[] byte_2, GStruct83 gstruct83_1, int int_8, PixelFormat pixelFormat_1)
	{
		lock (this)
		{
			if (this.byte_0 != null)
			{
				GClass1419.smethod_5(this.byte_0);
			}
			this.pixelFormat_0 = pixelFormat_1;
			this.int_7 = int_8;
			this.gstruct83_0 = gstruct83_1;
			this.byte_0 = byte_2;
			this.bool_0 = false;
			base.method_0();
		}
	}

	// Token: 0x06004B95 RID: 19349 RVA: 0x00034B8F File Offset: 0x00032D8F
	public override void UploadPixels(byte[] byte_2, int int_8 = 0, PixelFormat pixelFormat_1 = 6408)
	{
		this.method_3(byte_2, new GStruct83(0, 0, this.int_3, this.int_2), int_8, pixelFormat_1);
	}

	// Token: 0x06004B96 RID: 19350 RVA: 0x00034BAD File Offset: 0x00032DAD
	public override bool TryBind()
	{
		this.FlushPendingUpload();
		if (this.int_6 <= 0)
		{
			return false;
		}
		if (this.bool_0)
		{
			return false;
		}
		GControl1.smethod_20(this.int_6);
		if (this.textureWrapMode_1 != this.textureWrapMode_0)
		{
			this.method_2();
		}
		return true;
	}

	// Token: 0x06004B97 RID: 19351 RVA: 0x001E8868 File Offset: 0x001E6A68
	public override bool FlushPendingUpload()
	{
		if (GClass1486.gclass1491_153)
		{
			return false;
		}
		if (this.bool_1)
		{
			return false;
		}
		bool result;
		lock (this)
		{
			if (this.byte_0 != null)
			{
				GCHandle? gchandle;
				IntPtr intPtr;
				if (this.byte_0.Length == 0)
				{
					gchandle = null;
					intPtr = IntPtr.Zero;
				}
				else
				{
					gchandle = new GCHandle?(GCHandle.Alloc(this.byte_0, GCHandleType.Pinned));
					intPtr = gchandle.Value.AddrOfPinnedObject();
				}
				try
				{
					if (this.int_7 > 0)
					{
						return false;
					}
					if (this.int_6 > 0 && this.int_4 >= this.int_3 && this.int_5 >= this.int_2)
					{
						if (intPtr != IntPtr.Zero)
						{
							GClass1187.gclass1472_0.method_5(GEnum276.TextureUpload);
							GControl1.smethod_20(this.int_6);
							GL.TexSubImage2D(3553, this.int_7, this.gstruct83_0.X, this.gstruct83_0.Y, this.gstruct83_0.Width, this.gstruct83_0.Height, this.pixelFormat_0, 5121, intPtr);
						}
					}
					else
					{
						GClass1187.gclass1472_0.method_5(GEnum276.TextureGen);
						this.int_4 = this.int_3;
						this.int_5 = this.int_2;
						this.int_1 = GClass1419.smethod_0(this.int_3);
						this.int_0 = GClass1419.smethod_0(this.int_2);
						if (this.int_6 <= 0)
						{
							int[] array = new int[1];
							GL.GenTextures(1, array);
							this.int_6 = array[0];
							GControl1.smethod_20(this.int_6);
							GL.TexParameter(3553, 10241, 9729);
							GL.TexParameter(3553, 10240, 9729);
							this.method_2();
						}
						else
						{
							GControl1.smethod_20(this.int_6);
						}
						if ((this.int_1 == this.gstruct83_0.Width && this.int_0 == this.gstruct83_0.Height) || intPtr == IntPtr.Zero)
						{
							GL.TexImage2D(3553, this.int_7, 6408, this.int_1, this.int_0, 0, this.pixelFormat_0, 5121, intPtr);
						}
						else
						{
							if (GClass1420.byte_1.Length < this.int_1 * this.int_0 * 4)
							{
								GClass1420.byte_1 = new byte[this.int_1 * this.int_0 * 4];
							}
							GCHandle gchandle2 = GCHandle.Alloc(GClass1420.byte_1, GCHandleType.Pinned);
							GL.TexImage2D(3553, this.int_7, 6408, this.int_1, this.int_0, 0, this.pixelFormat_0, 5121, gchandle2.AddrOfPinnedObject());
							gchandle2.Free();
							GL.TexSubImage2D(3553, this.int_7, this.gstruct83_0.X, this.gstruct83_0.Y, this.gstruct83_0.Width, this.gstruct83_0.Height, this.pixelFormat_0, 5121, intPtr);
						}
					}
					return true;
				}
				finally
				{
					if (gchandle != null)
					{
						gchandle.Value.Free();
					}
					if (this.byte_0 != null)
					{
						GClass1419.smethod_5(this.byte_0);
					}
					this.byte_0 = null;
				}
			}
			result = false;
		}
		return result;
	}

	// Token: 0x0400384B RID: 14411
	private int int_0;

	// Token: 0x0400384C RID: 14412
	private int int_1;

	// Token: 0x0400384D RID: 14413
	private int int_2;

	// Token: 0x0400384E RID: 14414
	private int int_3;

	// Token: 0x0400384F RID: 14415
	private int int_4;

	// Token: 0x04003850 RID: 14416
	private int int_5;

	// Token: 0x04003851 RID: 14417
	private TextureWrapMode textureWrapMode_1;

	// Token: 0x04003852 RID: 14418
	private int int_6;

	// Token: 0x04003853 RID: 14419
	private int int_7;

	// Token: 0x04003854 RID: 14420
	private PixelFormat pixelFormat_0;

	// Token: 0x04003855 RID: 14421
	private GStruct83 gstruct83_0;

	// Token: 0x04003856 RID: 14422
	private byte[] byte_0;

	// Token: 0x04003857 RID: 14423
	private static GClass1426<GStruct140> gclass1426_0;

	// Token: 0x04003858 RID: 14424
	private static byte[] byte_1 = new byte[0];

	// Token: 0x02000AA4 RID: 2724
	public sealed class GClass1386
	{
		// Token: 0x04003859 RID: 14425
		public int int_0;
	}
}
