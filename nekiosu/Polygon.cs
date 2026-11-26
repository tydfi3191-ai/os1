using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x0200063C RID: 1596
public sealed partial class Polygon : GForm1
{
	// Token: 0x06003055 RID: 12373 RVA: 0x000249C5 File Offset: 0x00022BC5
	public Polygon()
	{
		this.InitializeComponent();
	}

	// Token: 0x06003056 RID: 12374 RVA: 0x0012DD30 File Offset: 0x0012BF30
	private double method_8()
	{
		double double_ = (double)this.trDS.Value / 10.0;
		int num = (int)this.nudCount.Value;
		float num2 = GClass1614.smethod_14((float)this.trAngle.Value);
		double double_2 = GClass1519.smethod_87((double)this.gclass572_0.method_95(), false) / (double)this.gclass572_0.method_87();
		double sliderVelocityAt = this.gclass572_0.gclass808_0.gclass1095_0.GetSliderVelocityAt(GClass1519.int_4);
		double double_3 = GClass572.smethod_5(double_, sliderVelocityAt, double_2);
		double num3 = GClass1614.smethod_28(double_3, num);
		GStruct84 gstruct = this.gclass572_0.gclass808_0.method_80(true);
		for (int i = 0; i < num; i++)
		{
			GStruct84 gstruct2 = GClass1614.smethod_30(num3, num, gstruct, (double)num2, i);
			if (!GClass1187.gclass1387_0.method_23(gstruct2))
			{
				double num4 = (double)GStruct84.Distance(this.method_11(gstruct2, gstruct), gstruct);
				if (num4 < num3)
				{
					num3 = num4;
					double_3 = GClass1614.smethod_29(num3, num);
				}
			}
		}
		return GClass572.smethod_6(double_3, sliderVelocityAt, double_2);
	}

	// Token: 0x06003057 RID: 12375 RVA: 0x0012DE38 File Offset: 0x0012C038
	private bool method_9()
	{
		double double_ = (double)this.trDS.Value / 10.0;
		int num = (int)this.nudCount.Value;
		float num2 = GClass1614.smethod_14((float)this.trAngle.Value);
		double double_2 = GClass1519.smethod_87((double)this.gclass572_0.method_95(), false) / (double)this.gclass572_0.method_87();
		double sliderVelocityAt = this.gclass572_0.gclass808_0.gclass1095_0.GetSliderVelocityAt(GClass1519.int_4);
		double double_3 = GClass1614.smethod_28(GClass572.smethod_5(double_, sliderVelocityAt, double_2), num);
		GStruct84 gstruct84_ = this.gclass572_0.gclass808_0.method_80(true);
		for (int i = 0; i < num; i++)
		{
			GStruct84 gstruct84_2 = GClass1614.smethod_30(double_3, num, gstruct84_, (double)num2, i);
			if (!GClass1187.gclass1387_0.method_23(gstruct84_2))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003058 RID: 12376 RVA: 0x0012DF0C File Offset: 0x0012C10C
	protected override void OnShown(EventArgs e)
	{
		this.gclass572_0 = GClass572.gclass572_0;
		this.gclass572_0.method_52();
		this.gclass572_0.gclass902_0.method_18((GEnum142)0, null);
		this.gclass572_0.gclass902_0.bool_7 = false;
		this.nudCount.Select();
		this.double_0 = GClass1486.gclass1492_3.GetValue();
		this.method_13();
		this.double_0 = -1.0;
		this.gclass572_0.gclass808_0.ClearSelection();
		this.gclass572_0.gclass808_0.method_62((GClass808.GEnum130)0);
		this.gclass572_0.method_1(false);
		this.gclass572_0.gclass902_0.bool_7 = true;
		base.OnShown(e);
		this.method_12();
		if (this.gclass572_0.bool_12)
		{
			this.gclass572_0.bool_14 = true;
		}
	}

	// Token: 0x06003059 RID: 12377 RVA: 0x000249E2 File Offset: 0x00022BE2
	private double method_10(TrackBar trackBar_0, double double_1)
	{
		return GClass1614.smethod_19(double_1, (double)trackBar_0.Minimum, (double)trackBar_0.Maximum);
	}

	// Token: 0x0600305A RID: 12378 RVA: 0x0012DFF0 File Offset: 0x0012C1F0
	private GStruct84 method_11(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		GClass1612 gclass1612_ = new GClass1612(gstruct84_0, gstruct84_1);
		GClass1612 gclass1612_2;
		if (gstruct84_0.X < 0f)
		{
			gclass1612_2 = new GClass1612(GStruct84.Zero, new GStruct84(0f, 384f));
		}
		else if (gstruct84_0.X > 512f)
		{
			gclass1612_2 = new GClass1612(new GStruct84(512f, 0f), new GStruct84(512f, 384f));
		}
		else if (gstruct84_0.Y < 0f)
		{
			gclass1612_2 = new GClass1612(GStruct84.Zero, new GStruct84(512f, 0f));
		}
		else
		{
			if (gstruct84_0.Y <= 384f)
			{
				return gstruct84_0;
			}
			gclass1612_2 = new GClass1612(new GStruct84(0f, 384f), new GStruct84(512f, 384f));
		}
		return GClass1614.smethod_31(gclass1612_, gclass1612_2);
	}

	// Token: 0x0600305B RID: 12379 RVA: 0x0012E0C8 File Offset: 0x0012C2C8
	private void method_12()
	{
		this.decimal_0 = this.nudCount.Value;
		this.gclass572_0.gclass808_0.method_60((int)this.nudCount.Value, (int)this.nudRepeat.Value, (double)GClass1614.smethod_14((float)this.trAngle.Value), (double)this.trDS.Value / 10.0);
	}

	// Token: 0x0600305C RID: 12380 RVA: 0x000246D9 File Offset: 0x000228D9
	private void btnOk_Click(object sender, EventArgs e)
	{
		base.Close();
	}

	// Token: 0x0600305D RID: 12381 RVA: 0x000249F8 File Offset: 0x00022BF8
	private void btnCancel_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass902_0.method_19(true, true);
	}

	// Token: 0x0600305E RID: 12382 RVA: 0x0012E140 File Offset: 0x0012C340
	private void trDS_Scroll(object sender, EventArgs e)
	{
		if (!this.bool_1)
		{
			this.trDS.Value = (int)this.method_10(this.trDS, Math.Min(this.method_8() * 10.0, (double)this.trDS.Value));
			this.method_12();
		}
	}

	// Token: 0x0600305F RID: 12383 RVA: 0x00024A0C File Offset: 0x00022C0C
	private void trDS_ValueChanged(object sender, EventArgs e)
	{
		this.lblDSVal.Text = string.Format("{0:0.0#}×", (double)this.trDS.Value / 10.0);
	}

	// Token: 0x06003060 RID: 12384 RVA: 0x00024A3E File Offset: 0x00022C3E
	private void trAngle_MouseUp(object sender, EventArgs e)
	{
		this.double_0 = -1.0;
	}

	// Token: 0x06003061 RID: 12385 RVA: 0x00024A4F File Offset: 0x00022C4F
	private void nudRepeat_ValueChanged(object sender, EventArgs e)
	{
		this.method_12();
		this.gclass572_0.bool_14 = true;
	}

	// Token: 0x06003062 RID: 12386 RVA: 0x0012E194 File Offset: 0x0012C394
	private void nudCount_ValueChanged(object sender, EventArgs e)
	{
		if (!this.bool_1)
		{
			if (!this.method_9())
			{
				this.bool_1 = true;
				this.nudCount.Value = this.decimal_0;
				this.bool_1 = false;
				return;
			}
			this.method_12();
			this.gclass572_0.bool_14 = true;
		}
	}

	// Token: 0x06003063 RID: 12387 RVA: 0x0012E1E4 File Offset: 0x0012C3E4
	private void method_13()
	{
		if (this.double_0 == -1.0)
		{
			this.double_0 = (double)this.trDS.Value / 10.0;
		}
		else
		{
			this.trDS.Value = (int)(this.double_0 * 10.0);
		}
		this.trDS.Value = (int)this.method_10(this.trDS, Math.Min(this.method_8() * 10.0, (double)this.trDS.Value));
	}

	// Token: 0x040022E3 RID: 8931
	private GClass572 gclass572_0;

	// Token: 0x040022E4 RID: 8932
	private double double_0 = -1.0;

	// Token: 0x040022E5 RID: 8933
	private decimal decimal_0;

	// Token: 0x040022E6 RID: 8934
	private bool bool_1;
}
