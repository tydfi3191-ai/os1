using System;
using System.Collections.Generic;
using System.Drawing;
using OpenTK.Graphics.ES20;

// Token: 0x02000819 RID: 2073
[Attribute2]
public abstract class GClass1103 : IDisposable, GInterface50, GInterface61
{
	// Token: 0x06003C48 RID: 15432 RVA: 0x001924C8 File Offset: 0x001906C8
	public GClass1103()
	{
		this.method_0();
	}

	// Token: 0x06003C49 RID: 15433 RVA: 0x00192540 File Offset: 0x00190740
	internal void method_0()
	{
		if (!this.bool_0)
		{
			this.int_4 = 6;
			this.int_2 = 4;
			this.int_0 = 6;
			this.int_5 = 26;
			this.int_3 = 24;
			this.int_1 = 72;
			this.method_5();
			this.bool_0 = true;
		}
		if (!this.bool_1)
		{
			this.method_4();
			this.bool_1 = true;
		}
	}

	// Token: 0x06003C4A RID: 15434 RVA: 0x0002B3D1 File Offset: 0x000295D1
	public List<GStruct88> GetComboColours()
	{
		return this.list_0;
	}

	// Token: 0x06003C4B RID: 15435 RVA: 0x001925A4 File Offset: 0x001907A4
	public void SetComboColours(List<GStruct88> list_1)
	{
		if (list_1.Count != this.list_0.Count)
		{
			this.list_0 = new List<GStruct88>(list_1);
			if (this.bool_1)
			{
				this.method_1();
			}
			return;
		}
		int i = 0;
		while (i < list_1.Count)
		{
			if (!(list_1[i] != this.list_0[i]))
			{
				i++;
			}
			else
			{
				this.list_0 = new List<GStruct88>(list_1);
				if (this.bool_1)
				{
					this.method_1();
					return;
				}
				return;
			}
		}
	}

	// Token: 0x06003C4C RID: 15436 RVA: 0x0002B3D9 File Offset: 0x000295D9
	public GStruct88 GetFallbackColour()
	{
		return this.gstruct88_0;
	}

	// Token: 0x06003C4D RID: 15437 RVA: 0x0002B3E1 File Offset: 0x000295E1
	public void SetFallbackColour(GStruct88 gstruct88_3)
	{
		if (!(this.gstruct88_0 == gstruct88_3))
		{
			this.gstruct88_0 = gstruct88_3;
			if (this.bool_1)
			{
				this.method_2();
			}
		}
	}

	// Token: 0x06003C4E RID: 15438 RVA: 0x0002B406 File Offset: 0x00029606
	public GStruct88 GetDefaultColour()
	{
		return this.gstruct88_1;
	}

	// Token: 0x06003C4F RID: 15439 RVA: 0x0002B40E File Offset: 0x0002960E
	public void SetDefaultColour(GStruct88 gstruct88_3)
	{
		if (!(this.gstruct88_1 == gstruct88_3))
		{
			this.gstruct88_1 = gstruct88_3;
			if (this.bool_1)
			{
				this.method_3();
			}
		}
	}

	// Token: 0x06003C50 RID: 15440 RVA: 0x0002B433 File Offset: 0x00029633
	public GStruct88 GetBorderColour()
	{
		return this.gstruct88_2;
	}

	// Token: 0x06003C51 RID: 15441 RVA: 0x0002B43B File Offset: 0x0002963B
	public void SetBorderColour(GStruct88 gstruct88_3)
	{
		if (!(this.gstruct88_2 == gstruct88_3))
		{
			this.gstruct88_2 = gstruct88_3;
			if (this.bool_1)
			{
				this.method_4();
			}
		}
	}

	// Token: 0x06003C52 RID: 15442 RVA: 0x0002B460 File Offset: 0x00029660
	public float GetBodyWidth()
	{
		return this.float_0;
	}

	// Token: 0x06003C53 RID: 15443 RVA: 0x0002B468 File Offset: 0x00029668
	public void SetBodyWidth(float float_1)
	{
		if (this.float_0 != float_1)
		{
			this.float_0 = float_1;
			if (this.bool_1)
			{
				this.method_4();
			}
		}
	}

	// Token: 0x06003C54 RID: 15444 RVA: 0x00192628 File Offset: 0x00190828
	public void SetColours(List<GStruct88> list_1, GStruct88 gstruct88_3, GStruct88 gstruct88_4, GStruct88 gstruct88_5, float float_1)
	{
		if (!(this.gstruct88_2 != gstruct88_5))
		{
			if (this.float_0 == float_1)
			{
				this.SetComboColours(list_1);
				this.SetFallbackColour(gstruct88_3);
				this.SetDefaultColour(gstruct88_4);
				return;
			}
		}
		this.list_0 = new List<GStruct88>(list_1);
		this.gstruct88_0 = gstruct88_3;
		this.gstruct88_1 = gstruct88_4;
		this.gstruct88_2 = gstruct88_5;
		this.float_0 = float_1;
		if (this.bool_1)
		{
			this.method_4();
			return;
		}
	}

	// Token: 0x06003C55 RID: 15445 RVA: 0x00009E06 File Offset: 0x00008006
	public bool IsSliderBody()
	{
		return true;
	}

	// Token: 0x06003C56 RID: 15446 RVA: 0x001926A0 File Offset: 0x001908A0
	private void method_1()
	{
		int count = this.list_0.Count;
		if (count == 0)
		{
			this.gclass1419_0 = new GClass1419[1];
			this.gclass1419_0[0] = this.CreateTexture(GStruct88.TransparentBlack, this.gstruct88_2);
			return;
		}
		if (this.gclass1419_0 != null)
		{
			foreach (GClass1419 gclass in this.gclass1419_0)
			{
				if (gclass != null)
				{
					gclass.Dispose();
				}
			}
		}
		this.gclass1419_0 = new GClass1419[count];
		for (int j = 0; j < count; j++)
		{
			this.gclass1419_0[j] = this.CreateTexture(this.list_0[j], this.gstruct88_2);
		}
	}

	// Token: 0x06003C57 RID: 15447 RVA: 0x0002B488 File Offset: 0x00029688
	private void method_2()
	{
		if (this.gclass1419_2 != null)
		{
			this.gclass1419_2.Dispose();
		}
		this.gclass1419_2 = this.CreateTexture(this.gstruct88_0, this.gstruct88_2);
	}

	// Token: 0x06003C58 RID: 15448 RVA: 0x0002B4B5 File Offset: 0x000296B5
	private void method_3()
	{
		if (this.gclass1419_1 != null)
		{
			this.gclass1419_1.Dispose();
		}
		this.gclass1419_1 = this.CreateTexture(this.gstruct88_1, this.gstruct88_2);
	}

	// Token: 0x06003C59 RID: 15449 RVA: 0x0002B4E2 File Offset: 0x000296E2
	private void method_4()
	{
		this.method_1();
		this.method_2();
		this.method_3();
	}

	// Token: 0x06003C5A RID: 15450
	protected abstract GClass1419 CreateTexture(GStruct88 gstruct88_3, GStruct88 gstruct88_4);

	// Token: 0x06003C5B RID: 15451
	protected abstract Size GetTextureSize();

	// Token: 0x06003C5C RID: 15452 RVA: 0x00192748 File Offset: 0x00190948
	private void method_5()
	{
		this.gstruct85_0 = new GStruct85[this.int_5 - 1];
		float num = 0.1308997f;
		this.gstruct85_0[0] = new GStruct85(0f, -1f, 0f);
		for (int i = 1; i < 24; i++)
		{
			float num2 = (float)i * num;
			this.gstruct85_0[i] = new GStruct85((float)Math.Sin((double)num2), 0f - (float)Math.Cos((double)num2), 0f);
		}
		this.gstruct85_0[24] = new GStruct85(0f, 1f, 0f);
	}

	// Token: 0x06003C5D RID: 15453 RVA: 0x001927F0 File Offset: 0x001909F0
	public void DrawPath(GClass1612 gclass1612_0, float float_1, GStruct88 gstruct88_3)
	{
		this.DrawPath(new List<GClass1612>(1)
		{
			gclass1612_0
		}, null, float_1, gstruct88_3);
	}

	// Token: 0x06003C5E RID: 15454 RVA: 0x0002B4F6 File Offset: 0x000296F6
	public void DrawPath(List<GClass1612> list_1, GClass1612 gclass1612_0, float float_1, GStruct88 gstruct88_3)
	{
		this.DrawPath(list_1, gclass1612_0, float_1, gstruct88_3, this.gstruct88_2);
	}

	// Token: 0x06003C5F RID: 15455 RVA: 0x00192818 File Offset: 0x00190A18
	public void DrawPath(List<GClass1612> list_1, GClass1612 gclass1612_0, float float_1, GStruct88 gstruct88_3, GStruct88 gstruct88_4)
	{
		GClass1419 gclass = this.CreateTexture(gstruct88_3, gstruct88_4);
		this.method_8(list_1, float_1, gclass, gclass1612_0);
		gclass.Dispose();
	}

	// Token: 0x06003C60 RID: 15456 RVA: 0x00192840 File Offset: 0x00190A40
	public void DrawPath(List<GClass1612> list_1, GClass1612 gclass1612_0, float float_1, int int_6)
	{
		if (int_6 == -2)
		{
			this.method_8(list_1, float_1, this.gclass1419_2, gclass1612_0);
			return;
		}
		if (int_6 == -1)
		{
			this.method_8(list_1, float_1, this.gclass1419_1, gclass1612_0);
			return;
		}
		if (int_6 < this.gclass1419_0.Length && int_6 >= 0)
		{
			this.method_8(list_1, float_1, this.gclass1419_0[int_6], gclass1612_0);
			return;
		}
		this.method_8(list_1, float_1, this.gclass1419_1, gclass1612_0);
	}

	// Token: 0x06003C61 RID: 15457 RVA: 0x0002B509 File Offset: 0x00029709
	public void DrawPath(List<GClass1612> list_1, GClass1612 gclass1612_0, float float_1, int int_6, GStruct88 gstruct88_3)
	{
		this.DrawPath(list_1, gclass1612_0, float_1, this.list_0[int_6], gstruct88_3);
	}

	// Token: 0x06003C62 RID: 15458 RVA: 0x001928AC File Offset: 0x00190AAC
	private void method_6(GStruct78 gstruct78_0)
	{
		this.gclass1427_0.method_4(new GStruct141
		{
			Position = GStruct85.Transform(new GStruct85(-0.0003f, -1f, 0f), gstruct78_0),
			TexturePosition = new GStruct84(0f, 0f),
			Colour = GStruct88.White
		});
		this.gclass1427_0.method_4(new GStruct141
		{
			Position = GStruct85.Transform(new GStruct85(1.0003f, -1f, 0f), gstruct78_0),
			TexturePosition = new GStruct84(0f, 0f),
			Colour = GStruct88.White
		});
		GStruct85 position = GStruct85.Transform(new GStruct85(1.0003f, 0.0001f, 1f), gstruct78_0);
		GStruct85 position2 = GStruct85.Transform(new GStruct85(-0.0003f, 0.0001f, 1f), gstruct78_0);
		for (int i = 0; i < 2; i++)
		{
			this.gclass1427_0.method_4(new GStruct141
			{
				Position = position,
				TexturePosition = new GStruct84(1f - 1f / (float)this.GetTextureSize().Width, 0f),
				Colour = GStruct88.White
			});
			this.gclass1427_0.method_4(new GStruct141
			{
				Position = position2,
				TexturePosition = new GStruct84(1f - 1f / (float)this.GetTextureSize().Width, 0f),
				Colour = GStruct88.White
			});
		}
		this.gclass1427_0.method_4(new GStruct141
		{
			Position = GStruct85.Transform(new GStruct85(-0.0003f, 1f, 0f), gstruct78_0),
			TexturePosition = new GStruct84(0f, 0f),
			Colour = GStruct88.White
		});
		this.gclass1427_0.method_4(new GStruct141
		{
			Position = GStruct85.Transform(new GStruct85(1.0003f, 1f, 0f), gstruct78_0),
			TexturePosition = new GStruct84(0f, 0f),
			Colour = GStruct88.White
		});
	}

	// Token: 0x06003C63 RID: 15459 RVA: 0x00192B08 File Offset: 0x00190D08
	private void method_7(int int_6, GStruct78 gstruct78_0)
	{
		if (int_6 != 0)
		{
			GStruct85 position = GStruct85.Transform(new GStruct85(0f, 0f, 1f), gstruct78_0);
			GStruct85 position2 = GStruct85.Transform(this.gstruct85_0[0], gstruct78_0);
			for (int i = 0; i <= int_6 - 1; i++)
			{
				this.gclass1428_0.method_4(new GStruct141
				{
					Position = position,
					TexturePosition = new GStruct84(1f - 1f / (float)this.GetTextureSize().Width, 0f),
					Colour = GStruct88.White
				});
				this.gclass1428_0.method_4(new GStruct141
				{
					Position = position2,
					TexturePosition = new GStruct84(0f, 0f),
					Colour = GStruct88.White
				});
				position2 = GStruct85.Transform(this.gstruct85_0[i + 1], gstruct78_0);
				this.gclass1428_0.method_4(new GStruct141
				{
					Position = position2,
					TexturePosition = new GStruct84(0f, 0f),
					Colour = GStruct88.White
				});
			}
		}
	}

	// Token: 0x06003C64 RID: 15460 RVA: 0x00192C44 File Offset: 0x00190E44
	private void method_8(List<GClass1612> list_1, float float_1, GClass1419 gclass1419_3, GClass1612 gclass1612_0)
	{
		GL.Disable(2884);
		GL.Disable(3042);
		GL.Enable(2929);
		GL.DepthMask(true);
		GL.DepthFunc(515);
		GL.Clear(256);
		GControl1.gclass1399_1.method_2();
		GControl1.smethod_20(gclass1419_3.GetTextureId());
		GL.TexParameter(3553, 10241, 9729);
		GL.TexParameter(3553, 10240, 9729);
		int count = list_1.Count;
		for (int i = 1; i < count; i++)
		{
			this.method_9(gclass1612_0, list_1[i - 1], list_1[i], float_1);
			gclass1612_0 = list_1[i - 1];
		}
		this.method_9(gclass1612_0, list_1[count - 1], null, float_1);
		this.gclass1427_0.method_5();
		this.gclass1428_0.method_5();
		GControl1.gclass1399_1.method_3();
		GL.Disable(2929);
		GL.DepthMask(false);
		GL.Enable(3042);
	}

	// Token: 0x06003C65 RID: 15461 RVA: 0x00192D4C File Offset: 0x00190F4C
	private void method_9(GClass1612 gclass1612_0, GClass1612 gclass1612_1, GClass1612 gclass1612_2, float float_1)
	{
		GStruct78 gstruct78_ = new GStruct78(gclass1612_1.method_0(), 0f, 0f, 0f, 0f, float_1, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f) * gclass1612_1.method_5();
		this.method_6(gstruct78_);
		bool flag;
		int num;
		if (gclass1612_2 == null)
		{
			flag = false;
			num = this.int_3;
		}
		else
		{
			float num2 = gclass1612_2.method_1() - gclass1612_1.method_1();
			if ((double)num2 > 3.141592653589793)
			{
				num2 -= 6.2831855f;
			}
			if ((double)num2 < -3.141592653589793)
			{
				num2 += 6.2831855f;
			}
			if (num2 < 0f)
			{
				flag = true;
				num = (int)Math.Ceiling((double)((0f - num2) * 24f) / 3.141592653589793 + 0.0);
			}
			else if (num2 > 0f)
			{
				flag = false;
				num = (int)Math.Ceiling((double)(num2 * 24f) / 3.141592653589793 + 0.0);
			}
			else
			{
				flag = false;
				num = 0;
			}
		}
		num = Math.Min(num, this.int_3);
		gstruct78_ = ((!flag) ? (new GStruct78(float_1, 0f, 0f, 0f, 0f, float_1, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f) * gclass1612_1.method_6()) : (new GStruct78(float_1, 0f, 0f, 0f, 0f, 0f - float_1, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f) * gclass1612_1.method_6()));
		this.method_7(num, gstruct78_);
		bool flag2 = false;
		if (gclass1612_0 == null)
		{
			flag2 = true;
		}
		else if (gclass1612_1.gstruct84_0 != gclass1612_0.gstruct84_1)
		{
			flag2 = true;
		}
		if (flag2)
		{
			gstruct78_ = new GStruct78(0f - float_1, 0f, 0f, 0f, 0f, 0f - float_1, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f) * gclass1612_1.method_5();
			this.method_7(this.int_3, gstruct78_);
		}
	}

	// Token: 0x06003C66 RID: 15462 RVA: 0x00192FE8 File Offset: 0x001911E8
	~GClass1103()
	{
		this.DisposeCore(false);
	}

	// Token: 0x06003C67 RID: 15463 RVA: 0x0002B523 File Offset: 0x00029723
	public void Dispose()
	{
		this.DisposeCore(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003C68 RID: 15464 RVA: 0x00193018 File Offset: 0x00191218
	protected virtual void DisposeCore(bool bool_2)
	{
		if (bool_2 && this.gclass1419_0 != null)
		{
			foreach (GClass1419 idisposable_ in this.gclass1419_0)
			{
				this.method_10(idisposable_);
			}
			this.method_10(this.gclass1419_1);
			this.method_10(this.gclass1419_2);
		}
	}

	// Token: 0x06003C69 RID: 15465 RVA: 0x0002B532 File Offset: 0x00029732
	private void method_10(IDisposable idisposable_0)
	{
		if (idisposable_0 != null)
		{
			idisposable_0.Dispose();
		}
	}

	// Token: 0x04002C7B RID: 11387
	private int int_0;

	// Token: 0x04002C7C RID: 11388
	private int int_1;

	// Token: 0x04002C7D RID: 11389
	private int int_2;

	// Token: 0x04002C7E RID: 11390
	private int int_3;

	// Token: 0x04002C7F RID: 11391
	private int int_4;

	// Token: 0x04002C80 RID: 11392
	private int int_5;

	// Token: 0x04002C81 RID: 11393
	protected GClass1419[] gclass1419_0;

	// Token: 0x04002C82 RID: 11394
	protected GClass1419 gclass1419_1;

	// Token: 0x04002C83 RID: 11395
	protected GClass1419 gclass1419_2;

	// Token: 0x04002C84 RID: 11396
	private GStruct85[] gstruct85_0;

	// Token: 0x04002C85 RID: 11397
	private bool bool_0;

	// Token: 0x04002C86 RID: 11398
	private bool bool_1;

	// Token: 0x04002C87 RID: 11399
	private List<GStruct88> list_0 = new List<GStruct88>();

	// Token: 0x04002C88 RID: 11400
	private GStruct88 gstruct88_0 = GStruct88.Gray;

	// Token: 0x04002C89 RID: 11401
	private GStruct88 gstruct88_1 = GStruct88.Gray;

	// Token: 0x04002C8A RID: 11402
	private GStruct88 gstruct88_2 = GStruct88.White;

	// Token: 0x04002C8B RID: 11403
	private float float_0 = 64f;

	// Token: 0x04002C8C RID: 11404
	private GClass1427<GStruct141> gclass1427_0 = new GClass1427<GStruct141>(200, 10);

	// Token: 0x04002C8D RID: 11405
	private GClass1428<GStruct141> gclass1428_0 = new GClass1428<GStruct141>(7200, 10, 4);
}
