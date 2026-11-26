using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x02000635 RID: 1589
public sealed partial class ImportBMS : GForm1
{
	// Token: 0x0600302F RID: 12335 RVA: 0x00024819 File Offset: 0x00022A19
	public ImportBMS()
	{
		this.InitializeComponent();
	}

	// Token: 0x06003030 RID: 12336 RVA: 0x00024827 File Offset: 0x00022A27
	protected override void OnShown(EventArgs e)
	{
		this.cb_encode.SelectedIndex = 0;
		base.OnShown(e);
	}

	// Token: 0x06003031 RID: 12337 RVA: 0x0002483C File Offset: 0x00022A3C
	private void b_file_Click(object sender, EventArgs e)
	{
		if (this.openFileDialog_0.ShowDialog() == DialogResult.OK)
		{
			this.tb_file.Text = this.openFileDialog_0.FileName;
		}
	}

	// Token: 0x06003032 RID: 12338 RVA: 0x00024862 File Offset: 0x00022A62
	private void cb_meta_CheckedChanged(object sender, EventArgs e)
	{
		this.cb_encode.Enabled = this.cb_meta.Checked;
	}

	// Token: 0x06003033 RID: 12339 RVA: 0x000246D9 File Offset: 0x000228D9
	private void b_cancel_Click(object sender, EventArgs e)
	{
		base.Close();
	}

	// Token: 0x06003034 RID: 12340 RVA: 0x0012C3D8 File Offset: 0x0012A5D8
	private void b_start_Click(object sender, EventArgs e)
	{
		if (this.tb_file.Text == string.Empty)
		{
			MessageBox.Show("Select a bms file first!");
			return;
		}
		GClass572 gclass572_ = GClass572.gclass572_0;
		if (this.cb_clear.Checked)
		{
			gclass572_.gclass1095_0.method_5();
		}
		if (!this.cb_effect.Checked)
		{
			gclass572_.gclass635_0.list_2.Clear();
		}
		GClass785 gclass = new GClass785(gclass572_);
		gclass.bool_2 = this.cb_image.Checked;
		gclass.bool_0 = this.cb_sample.Checked;
		gclass.bool_1 = this.cb_effect.Checked;
		gclass.bool_3 = this.cb_meta.Checked;
		if (gclass.method_0(this.tb_file.Text, this.cb_encode.SelectedItem.ToString()))
		{
			gclass.Reset();
			base.Close();
			gclass572_.gclass1095_0.method_38(false, false, false, false);
			GClass1187.SetMode(GEnum113.Edit, true);
			return;
		}
		base.Close();
	}
}
