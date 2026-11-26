using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x02000641 RID: 1601
public sealed partial class ScaleBy : Form
{
	// Token: 0x0600308E RID: 12430 RVA: 0x00024C63 File Offset: 0x00022E63
	public ScaleBy()
	{
		this.InitializeComponent();
	}

	// Token: 0x0600308F RID: 12431 RVA: 0x00130808 File Offset: 0x0012EA08
	protected override void OnShown(EventArgs e)
	{
		this.gclass572_0 = GClass572.gclass572_0;
		this.gclass572_0.method_52();
		this.gclass572_0.gclass902_0.method_16<GClass1056>((GEnum142)0, (GEnum141)28, this.gclass572_0.gclass808_0.list_1);
		this.float_0 = 1f;
		this.method_3(1f, true);
		this.txtScale.SelectAll();
		base.OnShown(e);
	}

	// Token: 0x06003090 RID: 12432 RVA: 0x00130878 File Offset: 0x0012EA78
	public void method_0(float float_3)
	{
		int num = (int)(float_3 * 1000f);
		if ((float)num >= this.float_2 * 1000f)
		{
			throw new ArgumentOutOfRangeException();
		}
		this.float_1 = (float)num * 0.001f;
		this.trScale.Minimum = num;
	}

	// Token: 0x06003091 RID: 12433 RVA: 0x001308C0 File Offset: 0x0012EAC0
	public void method_1(float float_3)
	{
		int num = (int)(float_3 * 1000f);
		if ((float)num <= this.float_1 * 1000f)
		{
			throw new ArgumentOutOfRangeException();
		}
		this.float_2 = (float)num * 0.001f;
		this.trScale.Maximum = num;
	}

	// Token: 0x06003092 RID: 12434 RVA: 0x00130908 File Offset: 0x0012EB08
	private void method_2()
	{
		float num = (float)this.trScale.Value * 0.001f;
		this.gclass572_0.gclass808_0.method_78(new GStruct84(this.bool_1 ? (1f / this.float_0) : 1f, this.bool_2 ? (1f / this.float_0) : 1f), this.bool_0);
		this.float_0 = num;
		this.bool_0 = this.radPlayfield.Checked;
		this.bool_1 = this.chkAxisX.Checked;
		this.bool_2 = this.chkAxisY.Checked;
		this.gclass572_0.gclass808_0.method_78(new GStruct84(this.bool_1 ? num : 1f, this.bool_2 ? num : 1f), this.radPlayfield.Checked);
	}

	// Token: 0x06003093 RID: 12435 RVA: 0x001309F4 File Offset: 0x0012EBF4
	private void method_3(float float_3, bool bool_3)
	{
		float num = Math.Max(Math.Min(float_3, this.float_2), this.float_1);
		int value = (int)(num * 1000f);
		if (!this.trScale.Focused || bool_3)
		{
			this.trScale.Value = value;
		}
		if (!this.txtScale.Focused || bool_3)
		{
			this.txtScale.Text = num.ToString("0.000");
		}
		this.method_2();
	}

	// Token: 0x06003094 RID: 12436 RVA: 0x00024C87 File Offset: 0x00022E87
	private void radSelection_CheckedChanged(object sender, EventArgs e)
	{
		this.radPlayfield.Checked = !this.radSelection.Checked;
		this.method_2();
	}

	// Token: 0x06003095 RID: 12437 RVA: 0x00130A70 File Offset: 0x0012EC70
	private void trScale_Scroll(object sender, EventArgs e)
	{
		float float_ = (float)this.trScale.Value * 0.001f;
		this.method_3(float_, false);
	}

	// Token: 0x06003096 RID: 12438 RVA: 0x000246D9 File Offset: 0x000228D9
	private void btnOk_Click(object sender, EventArgs e)
	{
		base.Close();
	}

	// Token: 0x06003097 RID: 12439 RVA: 0x00024CA8 File Offset: 0x00022EA8
	private void btnCancel_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass902_0.method_19(true, true);
		base.Close();
	}

	// Token: 0x06003098 RID: 12440 RVA: 0x00024CC2 File Offset: 0x00022EC2
	private void chkAxisX_CheckedChanged(object sender, EventArgs e)
	{
		this.method_2();
		this.btnOk.Enabled = (this.chkAxisX.Checked || this.chkAxisY.Checked);
	}

	// Token: 0x04002322 RID: 8994
	private GClass572 gclass572_0;

	// Token: 0x04002323 RID: 8995
	private float float_0;

	// Token: 0x04002324 RID: 8996
	private bool bool_0;

	// Token: 0x04002325 RID: 8997
	private bool bool_1;

	// Token: 0x04002326 RID: 8998
	private bool bool_2;

	// Token: 0x04002327 RID: 8999
	private float float_1 = 0.5f;

	// Token: 0x04002328 RID: 9000
	private float float_2 = 2f;
}
