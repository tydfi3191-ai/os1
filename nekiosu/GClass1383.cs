using System;
using System.Collections.Generic;

// Token: 0x02000A9D RID: 2717
public sealed class GClass1383 : IDisposable, GInterface61
{
	// Token: 0x06004B6E RID: 19310 RVA: 0x000349DE File Offset: 0x00032BDE
	internal void method_0()
	{
		GControl1.gclass1399_2.method_2();
	}

	// Token: 0x06004B6F RID: 19311 RVA: 0x001E728C File Offset: 0x001E548C
	internal void method_1(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct88 gstruct88_0)
	{
		this.gclass1427_0.method_4(new GStruct144
		{
			Position = new GStruct84(gstruct84_0.X, gstruct84_1.Y),
			Colour = gstruct88_0
		});
		this.gclass1427_0.method_4(new GStruct144
		{
			Position = gstruct84_1,
			Colour = gstruct88_0
		});
		this.gclass1427_0.method_4(new GStruct144
		{
			Position = new GStruct84(gstruct84_1.X, gstruct84_0.Y),
			Colour = gstruct88_0
		});
		this.gclass1427_0.method_4(new GStruct144
		{
			Position = gstruct84_0,
			Colour = gstruct88_0
		});
	}

	// Token: 0x06004B70 RID: 19312 RVA: 0x00034A0A File Offset: 0x00032C0A
	internal void method_2()
	{
		this.gclass1427_0.method_5();
		GControl1.gclass1399_2.method_3();
	}

	// Token: 0x06004B71 RID: 19313 RVA: 0x001E734C File Offset: 0x001E554C
	public void DrawPath(GClass1612 gclass1612_0, float float_0, GStruct88 gstruct88_0)
	{
		this.DrawPath(new List<GClass1612>(1)
		{
			gclass1612_0
		}, null, float_0, gstruct88_0);
	}

	// Token: 0x06004B72 RID: 19314 RVA: 0x001E7374 File Offset: 0x001E5574
	public void DrawPath(List<GClass1612> list_0, GClass1612 gclass1612_0, float float_0, GStruct88 gstruct88_0)
	{
		this.method_3(list_0, float_0, gstruct88_0, 0f, "StandardNoGradient", true, false, 15);
	}

	// Token: 0x06004B73 RID: 19315 RVA: 0x001E739C File Offset: 0x001E559C
	internal void method_3(List<GClass1612> list_0, float float_0, GStruct88 gstruct88_0, float float_1, string string_0, bool bool_0, bool bool_1, int int_3)
	{
		GControl1.gclass1399_2.method_2();
		if (int_3 > 15)
		{
			int_3 = 15;
		}
		bool flag = string_0 == "NoBlur";
		bool flag2 = string_0 == "StandardNoGradient";
		int count = list_0.Count;
		for (int i = 0; i < count; i++)
		{
			GClass1612 gclass = list_0[i];
			GClass1613 gclass2 = gclass as GClass1613;
			GStruct84 gstruct = GStruct84.Normalize(gclass.gstruct84_1 - gclass.gstruct84_0);
			GStruct84 gstruct84_ = new GStruct84(float_0 * gstruct.Y, (0f - float_0) * gstruct.X);
			if (gclass2 != null && gclass2.gstruct88_0 != GStruct88.White)
			{
				gstruct88_0 = gclass2.gstruct88_0;
			}
			GStruct84 position = gclass.gstruct84_0 + gstruct84_;
			GStruct84 position2 = gclass.gstruct84_0 - gstruct84_;
			GStruct84 position3 = gclass.gstruct84_1 - gstruct84_;
			GStruct84 position4 = gclass.gstruct84_1 + gstruct84_;
			this.gclass1427_0.method_4(new GStruct144
			{
				Position = position,
				Colour = gstruct88_0
			});
			this.gclass1427_0.method_4(new GStruct144
			{
				Position = position4,
				Colour = gstruct88_0
			});
			GStruct88 colour = gstruct88_0;
			if (!flag)
			{
				if (!flag2)
				{
					colour = new GStruct88(gstruct88_0.R, gstruct88_0.G, gstruct88_0.B, (byte)Math.Max(0, (int)(gstruct88_0.A - 30)));
				}
				this.gclass1427_0.method_4(new GStruct144
				{
					Position = gclass.gstruct84_1,
					Colour = colour
				});
				this.gclass1427_0.method_4(new GStruct144
				{
					Position = gclass.gstruct84_0,
					Colour = colour
				});
				this.gclass1427_0.method_4(new GStruct144
				{
					Position = gclass.gstruct84_0,
					Colour = colour
				});
				this.gclass1427_0.method_4(new GStruct144
				{
					Position = gclass.gstruct84_1,
					Colour = colour
				});
			}
			this.gclass1427_0.method_4(new GStruct144
			{
				Position = position3,
				Colour = gstruct88_0
			});
			this.gclass1427_0.method_4(new GStruct144
			{
				Position = position2,
				Colour = gstruct88_0
			});
			float num = gclass.method_1();
			if (bool_0)
			{
				if (bool_1)
				{
					if (i == 0)
					{
						this.method_4(gclass.gstruct84_0, float_0, (float)((double)num + 7.853981633974483), 3.1415927f, gstruct88_0, !flag2 && !flag, int_3);
					}
					if (i == count - 1)
					{
						this.method_4(gclass.gstruct84_1, float_0, (float)((double)num + 4.71238898038469), 3.1415927f, gstruct88_0, !flag2 && !flag, int_3);
					}
					if (i < count - 1)
					{
						float num2 = list_0[i + 1].method_1();
						float float_2;
						float float_3;
						if (num < num2 - 0.01f)
						{
							float_2 = num2 - num;
							float_3 = (float)((double)num + 4.71238898038469);
						}
						else
						{
							if (num2 >= num - 0.01f)
							{
								goto IL_3C0;
							}
							float_2 = num - num2;
							float_3 = (float)((double)num2 + 7.853981633974483);
						}
						this.method_4(gclass.gstruct84_1, float_0, float_3, float_2, gstruct88_0, !flag2 && !flag, 2);
					}
				}
				else
				{
					this.method_4(gclass.gstruct84_0, float_0, (float)((double)num + 7.853981633974483), 3.1415927f, gstruct88_0, !flag2 && !flag, int_3);
					this.method_4(gclass.gstruct84_1, float_0, (float)((double)num + 4.71238898038469), 3.1415927f, gstruct88_0, !flag2 && !flag, int_3);
				}
			}
			IL_3C0:;
		}
		this.gclass1427_0.method_5();
		this.gclass1428_0.method_5();
		GControl1.gclass1399_2.method_3();
	}

	// Token: 0x06004B74 RID: 19316 RVA: 0x001E7794 File Offset: 0x001E5994
	private void method_4(GStruct84 gstruct84_0, float float_0, float float_1, float float_2, GStruct88 gstruct88_0, bool bool_0, int int_3)
	{
		float num = float_2 / (float)int_3;
		GStruct88 colour = bool_0 ? new GStruct88(gstruct88_0.R, gstruct88_0.G, gstruct88_0.B, (byte)Math.Max(0, (int)(gstruct88_0.A - 30))) : gstruct88_0;
		GStruct144 gparam_ = new GStruct144
		{
			Position = gstruct84_0,
			Colour = colour
		};
		GStruct144 gparam_2 = default(GStruct144);
		float num2 = float_2 + float_1;
		float num3 = float_1;
		for (int i = 0; i <= int_3; i++)
		{
			if (bool_0)
			{
				double num4 = Math.Sin(Math.Abs((double)(num3 - float_1) - 1.5707963267948966));
				colour = new GStruct88(gstruct88_0.R, gstruct88_0.G, gstruct88_0.B, (byte)Math.Max(0.0, (double)gstruct88_0.A - 30.0 * (1.0 - num4)));
			}
			GStruct84 gstruct84_ = new GStruct84((float)Math.Cos((double)num3), (float)Math.Sin((double)num3));
			GStruct144 gstruct = new GStruct144
			{
				Position = gstruct84_0 + gstruct84_ * float_0,
				Colour = colour
			};
			if (i > 0)
			{
				this.gclass1428_0.method_4(gparam_);
				this.gclass1428_0.method_4(gstruct);
				this.gclass1428_0.method_4(gparam_2);
			}
			gparam_2 = gstruct;
			num3 += num;
			if (num3 > num2)
			{
				num3 = num2;
			}
		}
	}

	// Token: 0x06004B75 RID: 19317 RVA: 0x001E7908 File Offset: 0x001E5B08
	public void method_5(double double_0, double double_1, GStruct88 gstruct88_0)
	{
		this.method_1(new GStruct84((float)(double_0 - 2.0), (float)(double_1 - 2.0)), new GStruct84((float)(double_0 + 2.0), (float)(double_1 + 2.0)), gstruct88_0);
	}

	// Token: 0x06004B76 RID: 19318 RVA: 0x000090C4 File Offset: 0x000072C4
	public bool IsSliderBody()
	{
		return false;
	}

	// Token: 0x06004B77 RID: 19319 RVA: 0x001E7958 File Offset: 0x001E5B58
	~GClass1383()
	{
		this.method_6(false);
	}

	// Token: 0x06004B78 RID: 19320 RVA: 0x00034A21 File Offset: 0x00032C21
	public void Dispose()
	{
		this.method_6(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06004B79 RID: 19321 RVA: 0x00006E54 File Offset: 0x00005054
	protected void method_6(bool bool_0)
	{
	}

	// Token: 0x04003839 RID: 14393
	private int int_0;

	// Token: 0x0400383A RID: 14394
	private int int_1;

	// Token: 0x0400383B RID: 14395
	private int int_2;

	// Token: 0x0400383C RID: 14396
	private GClass1427<GStruct144> gclass1427_0 = new GClass1427<GStruct144>(100, 20);

	// Token: 0x0400383D RID: 14397
	private GClass1428<GStruct144> gclass1428_0 = new GClass1428<GStruct144>(4500, 20, 4);
}
