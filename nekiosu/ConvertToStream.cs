using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x02000632 RID: 1586
public sealed partial class ConvertToStream : GForm1
{
	// Token: 0x06003009 RID: 12297 RVA: 0x0012AAB4 File Offset: 0x00128CB4
	internal ConvertToStream(GClass1058 gclass1058_1)
	{
		this.gclass572_0 = GClass572.gclass572_0;
		this.gclass572_0.method_52();
		this.InitializeComponent();
		this.gclass1058_0 = gclass1058_1;
		this.bool_1 = true;
		int num = this.gclass572_0.method_87();
		if (num != 3)
		{
			if (num != 6)
			{
				this.domainBeatSnap.SelectedIndex = 3;
				goto IL_60;
			}
		}
		this.domainBeatSnap.SelectedIndex = 2;
		IL_60:
		this.bool_1 = false;
	}

	// Token: 0x0600300A RID: 12298 RVA: 0x0012AB28 File Offset: 0x00128D28
	protected override void OnShown(EventArgs e)
	{
		this.gclass572_0 = GClass572.gclass572_0;
		this.gclass572_0.gclass902_0.method_17((GEnum142)0, (GEnum141)9, this.gclass1058_0);
		this.gclass572_0.method_29();
		this.gclass572_0.gclass1095_0.method_19(this.gclass1058_0, false);
		this.method_10();
		base.OnShown(e);
	}

	// Token: 0x0600300B RID: 12299 RVA: 0x0012AB8C File Offset: 0x00128D8C
	private void radDistanceSnap_CheckedChanged(object sender, EventArgs e)
	{
		if (this.radDistanceSnap.Checked)
		{
			this.radCount.Checked = false;
			this.trackCount.Enabled = false;
			this.numericCount.Enabled = false;
			this.trackDistanceSnap.Enabled = true;
			this.numericDistanceSnap.Enabled = true;
			this.method_10();
		}
	}

	// Token: 0x0600300C RID: 12300 RVA: 0x0002462B File Offset: 0x0002282B
	private void method_8(TrackBar trackBar_0, int int_0)
	{
		if (int_0 <= trackBar_0.Minimum)
		{
			trackBar_0.Value = trackBar_0.Minimum;
			return;
		}
		if (int_0 >= trackBar_0.Maximum)
		{
			trackBar_0.Value = trackBar_0.Maximum;
			return;
		}
		trackBar_0.Value = int_0;
	}

	// Token: 0x0600300D RID: 12301 RVA: 0x00024660 File Offset: 0x00022860
	private void method_9(NumericUpDown numericUpDown_0, decimal decimal_0)
	{
		if (decimal_0 <= numericUpDown_0.Minimum)
		{
			numericUpDown_0.Value = numericUpDown_0.Minimum;
			return;
		}
		if (decimal_0 >= numericUpDown_0.Maximum)
		{
			numericUpDown_0.Value = numericUpDown_0.Maximum;
			return;
		}
		numericUpDown_0.Value = decimal_0;
	}

	// Token: 0x0600300E RID: 12302 RVA: 0x0002469F File Offset: 0x0002289F
	private void trackCount_ValueChanged(object sender, EventArgs e)
	{
		if (!this.bool_1)
		{
			this.bool_1 = true;
			this.method_9(this.numericCount, this.trackCount.Value);
			this.bool_1 = false;
			this.method_10();
		}
	}

	// Token: 0x0600300F RID: 12303 RVA: 0x0012ABE8 File Offset: 0x00128DE8
	private void numericDistanceSnap_ValueChanged(object sender, EventArgs e)
	{
		if (!this.bool_1)
		{
			this.bool_1 = true;
			this.method_8(this.trackDistanceSnap, (int)(this.numericDistanceSnap.Value * 100.0m));
			this.bool_1 = false;
			this.method_10();
			this.gclass572_0.method_12(true, false);
		}
	}

	// Token: 0x06003010 RID: 12304 RVA: 0x000246D9 File Offset: 0x000228D9
	private void btnOk_Click(object sender, EventArgs e)
	{
		base.Close();
	}

	// Token: 0x06003011 RID: 12305 RVA: 0x000246E1 File Offset: 0x000228E1
	private void btnCancel_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass902_0.method_19(true, true);
	}

	// Token: 0x06003012 RID: 12306 RVA: 0x0012AC50 File Offset: 0x00128E50
	private void method_10()
	{
		int int_ = this.gclass1058_0.int_0;
		double num = this.gclass1058_0.double_0;
		double num2 = (double)this.method_11();
		int num3;
		double num4;
		if (this.radCount.Checked)
		{
			num3 = (int)this.numericCount.Value;
			num4 = num / (double)Math.Max(1, num3 - 1);
		}
		else
		{
			num4 = this.gclass1058_0.double_4 * GClass1519.smethod_87((double)int_, false) * (double)this.numericDistanceSnap.Value / (num2 * 1000.0);
			num3 = (int)((num + 1.0) / num4) + 1;
		}
		if (num4 != this.double_0 && num3 != 0)
		{
			double num5 = 0.0;
			double num6 = GClass1519.smethod_87((double)int_, false) / num2;
			double num7 = (double)int_;
			this.gclass572_0.gclass902_0.bool_7 = false;
			this.gclass572_0.gclass808_0.DeleteSelection();
			this.gclass572_0.method_1(false);
			this.gclass572_0.gclass902_0.bool_7 = true;
			this.gclass572_0.gclass902_0.method_13((GEnum142)0, (GEnum141)8, (GEnum140)0);
			bool bool_ = true;
			for (int i = 0; i < num3; i++)
			{
				GStruct84 gstruct84_ = this.gclass1058_0.method_28((float)num5);
				GClass1076 gclass = new GClass1076(this.gclass572_0.gclass1095_0, gstruct84_, (int)num7, i == 0 && this.gclass1058_0.IsNewCombo(), false, false, false, 0);
				this.gclass572_0.gclass1095_0.AddHitObject(gclass, true, true);
				this.gclass572_0.gclass808_0.SelectObject(gclass);
				this.gclass572_0.gclass902_0.method_22(gclass, bool_);
				bool_ = false;
				num7 += num6;
				num5 += num4;
			}
			this.gclass572_0.gclass902_0.method_25<GClass1056>(this.gclass572_0.gclass1095_0.list_5, (GEnum140)65536, false);
			this.gclass572_0.gclass1095_0.list_5.Clear();
			this.gclass572_0.gclass1095_0.method_0(true);
			this.gclass572_0.bool_12 = true;
		}
	}

	// Token: 0x06003013 RID: 12307 RVA: 0x0012AE6C File Offset: 0x0012906C
	private int method_11()
	{
		int result;
		switch (this.domainBeatSnap.SelectedIndex)
		{
		case 0:
			result = 1;
			break;
		case 1:
			result = 2;
			break;
		case 2:
			result = 3;
			break;
		case 3:
			result = 4;
			break;
		case 4:
			result = 6;
			break;
		case 5:
			result = 8;
			break;
		default:
			result = 1;
			break;
		}
		return result;
	}

	// Token: 0x06003014 RID: 12308 RVA: 0x000246F5 File Offset: 0x000228F5
	private void domainBeatSnap_SelectedItemChanged(object sender, EventArgs e)
	{
		if (!this.bool_1)
		{
			this.method_10();
		}
	}

	// Token: 0x06003015 RID: 12309 RVA: 0x00024705 File Offset: 0x00022905
	private void ConvertToStream_FormClosing(object sender, FormClosingEventArgs e)
	{
		this.gclass572_0.gclass902_0.method_19(false, false);
	}

	// Token: 0x06003016 RID: 12310 RVA: 0x00024719 File Offset: 0x00022919
	private void trackCount_MouseCaptureChanged(object sender, EventArgs e)
	{
		this.gclass572_0.method_12(true, false);
	}

	// Token: 0x0400229B RID: 8859
	private GClass572 gclass572_0;

	// Token: 0x0400229C RID: 8860
	private GClass1058 gclass1058_0;

	// Token: 0x0400229D RID: 8861
	private bool bool_1;

	// Token: 0x0400229E RID: 8862
	private double double_0;
}
