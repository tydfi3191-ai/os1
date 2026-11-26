using System;

// Token: 0x02000AAA RID: 2730
public sealed class GClass583 : GClass562
{
	// Token: 0x06004BCC RID: 19404 RVA: 0x00034FB2 File Offset: 0x000331B2
	public GClass583() : base(GClass1187.gclass1187_0)
	{
		this.Initialize();
	}

	// Token: 0x06004BCD RID: 19405 RVA: 0x00034FDB File Offset: 0x000331DB
	private float method_0()
	{
		return (float)((double)(this.float_2 - 0.5f) * 3.141592653589793);
	}

	// Token: 0x06004BCE RID: 19406 RVA: 0x001E9038 File Offset: 0x001E7238
	public override void Draw()
	{
		if (this.float_0 > 0f)
		{
			if (this.float_3 != 0f)
			{
				this.float_3 = (float)Math.Min((double)this.float_3, 1.0);
				try
				{
					float num = (float)((double)this.float_3 * 6.283185307179586 + (double)this.method_0());
					float num2 = this.float_1 * GClass1187.gclass1433_0.method_2();
					GStruct84 position = this.gstruct84_0 * GClass1187.gclass1433_0.method_2();
					float num3;
					float num4;
					if (num < this.method_0())
					{
						num3 = num;
						num4 = this.method_0();
					}
					else
					{
						num3 = this.method_0();
						num4 = num;
					}
					if (num4 > num3)
					{
						GControl1.gclass1399_2.method_2();
						if (this.gclass1428_0 == null)
						{
							this.gclass1428_0 = new GClass1428<GStruct144>(42, 1, 6);
						}
						this.gclass1428_0.method_4(new GStruct144
						{
							Position = position,
							Colour = this.gstruct88_0
						});
						GStruct84 gstruct84_;
						for (float num5 = num3; num5 < num4; num5 += 0.15707964f)
						{
							gstruct84_ = new GStruct84((float)Math.Cos((double)num5), (float)Math.Sin((double)num5)) * num2;
							this.gclass1428_0.method_4(new GStruct144
							{
								Position = position + gstruct84_,
								Colour = this.gstruct88_0
							});
						}
						gstruct84_ = new GStruct84((float)Math.Cos((double)num4), (float)Math.Sin((double)num4)) * num2;
						this.gclass1428_0.method_4(new GStruct144
						{
							Position = position + gstruct84_,
							Colour = this.gstruct88_0
						});
						this.gclass1428_0.method_5();
						GControl1.gclass1399_2.method_3();
					}
				}
				catch (InvalidOperationException)
				{
				}
				return;
			}
		}
	}

	// Token: 0x04003869 RID: 14441
	internal GStruct84 gstruct84_0;

	// Token: 0x0400386A RID: 14442
	internal float float_0 = 1f;

	// Token: 0x0400386B RID: 14443
	internal GStruct88 gstruct88_0;

	// Token: 0x0400386C RID: 14444
	internal float float_1 = 10f;

	// Token: 0x0400386D RID: 14445
	internal float float_2;

	// Token: 0x0400386E RID: 14446
	internal float float_3;

	// Token: 0x0400386F RID: 14447
	private GClass1428<GStruct144> gclass1428_0;
}
