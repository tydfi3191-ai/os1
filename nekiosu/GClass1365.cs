using System;

// Token: 0x02000AA0 RID: 2720
public sealed class GClass1365 : GClass1360
{
	// Token: 0x06004B7C RID: 19324 RVA: 0x001E7A04 File Offset: 0x001E5C04
	internal GClass1365(int int_12, float float_12, float float_13, GClass1380 gclass1380_1, GEnum196 genum196_1, GEnum275 genum275_1, GEnum263 genum263_1, GStruct84 gstruct84_9, float float_14, bool bool_17, GStruct88 gstruct88_2) : base(gclass1380_1, genum196_1, genum275_1, genum263_1, gstruct84_9, float_14, bool_17, gstruct88_2, null)
	{
		this.int_8 = int_12;
		this.float_9 = float_12;
		this.float_10 = float_13;
		this.int_10 = base.method_9();
	}

	// Token: 0x06004B7D RID: 19325 RVA: 0x00034A5A File Offset: 0x00032C5A
	internal override void ReleaseResources(bool bool_17)
	{
		base.ReleaseResources(bool_17);
		if (!bool_17 && this.gclass1430_0 != null)
		{
			this.gclass1430_0.Dispose();
			this.gclass1430_0 = null;
		}
	}

	// Token: 0x06004B7E RID: 19326 RVA: 0x00034A80 File Offset: 0x00032C80
	public override GEnum273 Update()
	{
		if (base.method_9() - this.int_10 > this.int_11)
		{
			this.bool_0 = false;
		}
		return base.Update();
	}

	// Token: 0x06004B7F RID: 19327 RVA: 0x001E7A54 File Offset: 0x001E5C54
	public override bool Draw()
	{
		if (this.bool_5)
		{
			return false;
		}
		GClass1405.gclass1405_0.method_29(this.bool_7);
		GClass1380 texture = this.GetTexture();
		if (texture != null && !texture.method_4())
		{
			GStruct84 gstruct84_ = new GStruct84(this.gstruct182_0.X + this.gstruct84_8.X, this.gstruct182_0.Y + this.gstruct84_8.Y);
			if (this.gclass1430_0 == null)
			{
				if (!this.bool_0)
				{
					return false;
				}
				this.gclass1430_0 = new GClass1430<GStruct139>(this.int_8, 35044);
				GStruct182 gstruct = new GStruct182(0f, 0f, (float)texture.method_0() / (float)GClass1419.smethod_0(texture.method_0()), (float)texture.method_1() / (float)GClass1419.smethod_0(texture.method_1()));
				for (int i = 0; i < this.int_8; i++)
				{
					int num = i * 4;
					int num2 = GClass1545.smethod_1(this.int_9 / 3, this.int_9);
					double num3 = GClass1545.smethod_3(6.283185307179586);
					GStruct84 direction = this.gstruct84_7 * new GStruct84((float)Math.Cos(num3), (float)Math.Sin(num3)) * (float)GClass1545.smethod_3((double)this.float_9);
					if (num2 > this.int_11)
					{
						this.int_11 = num2;
					}
					this.gclass1430_0.gparam_0[num].Position = gstruct84_ + new GStruct84((0f - this.gstruct182_0.Width) / 2f, (0f - this.gstruct182_0.Height) / 2f);
					this.gclass1430_0.gparam_0[num].TexturePosition = new GStruct84(0f, 0f);
					this.gclass1430_0.gparam_0[num].Colour = GStruct88.White;
					this.gclass1430_0.gparam_0[num].Time = (float)num2;
					this.gclass1430_0.gparam_0[num].Direction = direction;
					this.gclass1430_0.gparam_0[num + 1].Position = gstruct84_ + new GStruct84((0f - this.gstruct182_0.Width) / 2f, this.gstruct182_0.Height / 2f);
					this.gclass1430_0.gparam_0[num + 1].TexturePosition = new GStruct84(0f, gstruct.Height);
					this.gclass1430_0.gparam_0[num + 1].Colour = GStruct88.White;
					this.gclass1430_0.gparam_0[num + 1].Time = (float)num2;
					this.gclass1430_0.gparam_0[num + 1].Direction = direction;
					this.gclass1430_0.gparam_0[num + 2].Position = gstruct84_ + new GStruct84(this.gstruct182_0.Width / 2f, this.gstruct182_0.Height / 2f);
					this.gclass1430_0.gparam_0[num + 2].TexturePosition = new GStruct84(gstruct.Width, gstruct.Height);
					this.gclass1430_0.gparam_0[num + 2].Colour = GStruct88.White;
					this.gclass1430_0.gparam_0[num + 2].Time = (float)num2;
					this.gclass1430_0.gparam_0[num + 2].Direction = direction;
					this.gclass1430_0.gparam_0[num + 3].Position = gstruct84_ + new GStruct84(this.gstruct182_0.Width / 2f, (0f - this.gstruct182_0.Height) / 2f);
					this.gclass1430_0.gparam_0[num + 3].TexturePosition = new GStruct84(gstruct.Width, 0f);
					this.gclass1430_0.gparam_0[num + 3].Colour = GStruct88.White;
					this.gclass1430_0.gparam_0[num + 3].Time = (float)num2;
					this.gclass1430_0.gparam_0[num + 3].Direction = direction;
				}
				this.gclass1430_0.method_5();
			}
			if (texture.gpuTexture != null && texture.gpuTexture.TryBind())
			{
				GControl1.gclass1399_3.gclass608_0["g_Gravity"] = this.float_10;
				GControl1.gclass1399_3.gclass608_0["g_FadeClock"] = (float)this.int_9 * this.float_11 + (float)(base.method_9() - this.int_10) * (1f - this.float_11);
				GControl1.gclass1399_3.method_2();
				this.gclass1430_0.method_3();
				GControl1.gclass1399_3.method_3();
			}
			return true;
		}
		return true;
	}

	// Token: 0x04003840 RID: 14400
	private GClass1430<GStruct139> gclass1430_0;

	// Token: 0x04003841 RID: 14401
	private readonly int int_8;

	// Token: 0x04003842 RID: 14402
	private readonly float float_9;

	// Token: 0x04003843 RID: 14403
	private readonly float float_10;

	// Token: 0x04003844 RID: 14404
	internal int int_9 = 1200;

	// Token: 0x04003845 RID: 14405
	internal float float_11;

	// Token: 0x04003846 RID: 14406
	private readonly int int_10;

	// Token: 0x04003847 RID: 14407
	private int int_11;
}
