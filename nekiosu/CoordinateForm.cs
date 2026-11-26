using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x02000633 RID: 1587
public sealed partial class CoordinateForm : GForm1
{
	// Token: 0x0600301C RID: 12316 RVA: 0x00024747 File Offset: 0x00022947
	public CoordinateForm()
	{
		this.InitializeComponent();
	}

	// Token: 0x0600301D RID: 12317 RVA: 0x0012B93C File Offset: 0x00129B3C
	protected override void OnShown(EventArgs e)
	{
		this.gclass572_0 = GClass572.gclass572_0;
		if (this.gclass572_0.gclass808_0.list_1.Count == 1)
		{
			GClass1056 gclass = this.gclass572_0.gclass808_0.list_1[0];
			float value = GClass1614.smethod_18(gclass.gstruct84_1.X, (float)this.nud_x.Minimum, (float)this.nud_x.Maximum);
			float value2 = GClass1614.smethod_18(gclass.gstruct84_1.Y, (float)this.nud_y.Minimum, (float)this.nud_y.Maximum);
			this.nud_y.Value = (decimal)value2;
			this.nud_x.Value = (decimal)value;
			this.cb_relative.Checked = false;
		}
		else
		{
			this.cb_relative.Checked = true;
			this.gstruct84_0 = default(GStruct84);
		}
		base.OnShown(e);
	}

	// Token: 0x0600301E RID: 12318 RVA: 0x000246D9 File Offset: 0x000228D9
	private void bt_ok_Click(object sender, EventArgs e)
	{
		base.Close();
	}

	// Token: 0x0600301F RID: 12319 RVA: 0x0012BA3C File Offset: 0x00129C3C
	private void method_8()
	{
		this.gclass572_0.gclass902_0.bool_7 = true;
		this.gclass572_0.gclass902_0.method_19(false, false);
		this.gclass572_0.gclass902_0.bool_7 = false;
		int num = (int)this.nud_x.Value;
		int num2 = (int)this.nud_y.Value;
		bool @checked;
		if (@checked = this.cb_relative.Checked)
		{
			this.gclass572_0.gclass808_0.method_79(num - (int)this.gstruct84_0.X, num2 - (int)this.gstruct84_0.Y, @checked);
		}
		else
		{
			this.gclass572_0.gclass808_0.method_79(num, num2, @checked);
		}
		this.gstruct84_0.X = (float)num;
		this.gstruct84_0.Y = (float)num2;
	}

	// Token: 0x06003020 RID: 12320 RVA: 0x00024755 File Offset: 0x00022955
	private void nud_x_ValueChanged(object sender, EventArgs e)
	{
		this.method_8();
	}

	// Token: 0x06003021 RID: 12321 RVA: 0x00024755 File Offset: 0x00022955
	private void nud_y_ValueChanged(object sender, EventArgs e)
	{
		this.method_8();
	}

	// Token: 0x06003022 RID: 12322 RVA: 0x0012BB0C File Offset: 0x00129D0C
	private void cb_relative_CheckedChanged(object sender, EventArgs e)
	{
		if (this.cb_relative.Checked)
		{
			this.nud_x.Minimum = -512m;
			this.nud_y.Minimum = -384m;
			return;
		}
		this.nud_x.Minimum = 0m;
		this.nud_y.Minimum = 0m;
	}

	// Token: 0x06003023 RID: 12323 RVA: 0x00024755 File Offset: 0x00022955
	private void nud_x_KeyUp(object sender, KeyEventArgs e)
	{
		this.method_8();
	}

	// Token: 0x06003024 RID: 12324 RVA: 0x00024755 File Offset: 0x00022955
	private void nud_y_KeyUp(object sender, KeyEventArgs e)
	{
		this.method_8();
	}

	// Token: 0x06003025 RID: 12325 RVA: 0x0002475D File Offset: 0x0002295D
	private void CoordinateForm_FormClosing(object sender, FormClosingEventArgs e)
	{
		this.gclass572_0.gclass902_0.bool_7 = true;
		this.gclass572_0.gclass902_0.method_19(false, false);
	}

	// Token: 0x040022AB RID: 8875
	private GClass572 gclass572_0;

	// Token: 0x040022AC RID: 8876
	private GStruct84 gstruct84_0;
}
