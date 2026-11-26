using System;
using OpenTK;

// Token: 0x02000A84 RID: 2692
public sealed class GClass1359 : GClass1357
{
	// Token: 0x06004A7C RID: 19068 RVA: 0x001E2B8C File Offset: 0x001E0D8C
	public GClass1359(bool bool_7 = true) : base(bool_7)
	{
		this.gclass1430_0 = new GClass1430<GStruct143>(1, 35044);
		this.method_26(GStruct88.White);
		this.method_27(new GStruct88(54, 72, 78, byte.MaxValue));
		this.method_28(new GStruct88(17, 136, 170, byte.MaxValue));
	}

	// Token: 0x06004A7D RID: 19069 RVA: 0x001E2C10 File Offset: 0x001E0E10
	internal void method_26(GStruct88 gstruct88_4)
	{
		if (!(gstruct88_4 == this.gstruct88_1))
		{
			this.gstruct88_1 = gstruct88_4;
			this.vector4_0 = new Vector4((float)gstruct88_4.R, (float)gstruct88_4.G, (float)gstruct88_4.B, (float)gstruct88_4.A) / 255f;
		}
	}

	// Token: 0x06004A7E RID: 19070 RVA: 0x001E2C64 File Offset: 0x001E0E64
	internal void method_27(GStruct88 gstruct88_4)
	{
		if (!(gstruct88_4 == this.gstruct88_2))
		{
			this.gstruct88_2 = gstruct88_4;
			this.vector4_1 = new Vector4((float)gstruct88_4.R, (float)gstruct88_4.G, (float)gstruct88_4.B, (float)gstruct88_4.A) / 255f;
		}
	}

	// Token: 0x06004A7F RID: 19071 RVA: 0x001E2CB8 File Offset: 0x001E0EB8
	internal void method_28(GStruct88 gstruct88_4)
	{
		if (!(gstruct88_4 == this.gstruct88_3))
		{
			this.gstruct88_3 = gstruct88_4;
			this.vector4_2 = new Vector4((float)gstruct88_4.R, (float)gstruct88_4.G, (float)gstruct88_4.B, (float)gstruct88_4.A) / 255f;
		}
	}

	// Token: 0x06004A80 RID: 19072 RVA: 0x001E2D0C File Offset: 0x001E0F0C
	public override GEnum273 Update()
	{
		GEnum273 genum = base.Update();
		if (genum != (GEnum273)0)
		{
			return genum;
		}
		if (this.float_3 <= 0f)
		{
			return (GEnum273)1;
		}
		return base.Update();
	}

	// Token: 0x06004A81 RID: 19073 RVA: 0x001E2D3C File Offset: 0x001E0F3C
	public override bool Draw()
	{
		if (!base.Draw())
		{
			return false;
		}
		this.float_7 = (float)Math.Min(1.0, (double)this.float_7);
		float num = this.float_4 * this.float_2 * GClass1187.gclass1433_0.method_8();
		float num2 = this.float_6 * this.float_2 * GClass1187.gclass1433_0.method_8();
		float num3 = (float)Math.Min((double)num, Math.Max(0.0, (double)((this.float_4 - this.float_5) * this.float_2 * GClass1187.gclass1433_0.method_8())));
		GStruct84 gstruct = this.gstruct84_1 * GClass1187.gclass1433_0.method_2();
		this.gclass1430_0.gparam_0[0].Position = gstruct + new GStruct84(0f - num - num2, 0f - num - num2);
		this.gclass1430_0.gparam_0[1].Position = gstruct + new GStruct84(0f - num - num2, num + num2);
		this.gclass1430_0.gparam_0[2].Position = gstruct + new GStruct84(num + num2, num + num2);
		this.gclass1430_0.gparam_0[3].Position = gstruct + new GStruct84(num + num2, 0f - num - num2);
		this.gclass1430_0.method_5();
		GClass1359.gclass1399_0.gclass608_0["m_CenterPos"] = new Vector2(gstruct.X, gstruct.Y);
		GClass1359.gclass1399_0.gclass608_0["m_OuterRadius"] = num;
		GClass1359.gclass1399_0.gclass608_0["m_InnerRadius"] = num3;
		GClass1359.gclass1399_0.gclass608_0["m_OuterGlowRadius"] = num + num2;
		GClass1359.gclass1399_0.gclass608_0["m_InnerGlowRadius"] = num3 - num2;
		GClass1359.gclass1399_0.gclass608_0["m_Alpha"] = this.float_3;
		GClass1359.gclass1399_0.gclass608_0["m_GlowColour"] = this.vector4_2;
		GClass1359.gclass1399_0.gclass608_0["m_RingBackgroundColour"] = this.vector4_1;
		GClass1359.gclass1399_0.gclass608_0["m_RingForegroundColour"] = this.vector4_0;
		GClass1359.gclass1399_0.gclass608_0["m_Progress"] = this.float_7;
		GControl1.smethod_22(1, 1);
		GClass1359.gclass1399_0.method_2();
		this.gclass1430_0.method_3();
		GClass1359.gclass1399_0.method_3();
		return true;
	}

	// Token: 0x0400377E RID: 14206
	internal float float_4 = 10f;

	// Token: 0x0400377F RID: 14207
	internal float float_5 = 4f;

	// Token: 0x04003780 RID: 14208
	internal float float_6 = 10f;

	// Token: 0x04003781 RID: 14209
	internal float float_7;

	// Token: 0x04003782 RID: 14210
	private Vector4 vector4_0;

	// Token: 0x04003783 RID: 14211
	private GStruct88 gstruct88_1;

	// Token: 0x04003784 RID: 14212
	private Vector4 vector4_1;

	// Token: 0x04003785 RID: 14213
	private GStruct88 gstruct88_2;

	// Token: 0x04003786 RID: 14214
	private Vector4 vector4_2;

	// Token: 0x04003787 RID: 14215
	private GStruct88 gstruct88_3;

	// Token: 0x04003788 RID: 14216
	private static GClass1399 gclass1399_0 = GClass1398.smethod_5(GEnum202.Position, GEnum266.CircularProgressBar, false);

	// Token: 0x04003789 RID: 14217
	private GClass1430<GStruct143> gclass1430_0;
}
