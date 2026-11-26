using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x0200063D RID: 1597
public sealed partial class RotateBy : GForm1
{
	// Token: 0x06003068 RID: 12392 RVA: 0x00024AF7 File Offset: 0x00022CF7
	public RotateBy()
	{
		this.InitializeComponent();
	}

	// Token: 0x06003069 RID: 12393 RVA: 0x0012EB58 File Offset: 0x0012CD58
	protected override void OnShown(EventArgs e)
	{
		this.gclass572_0 = GClass572.gclass572_0;
		this.gclass572_0.method_52();
		this.gclass572_0.gclass902_0.method_15((GEnum142)0, (GEnum141)25, (GEnum140)16, null);
		this.gclass572_0.gclass902_0.method_23<GClass1056>(this.gclass572_0.gclass808_0.list_1, false);
		this.angle.SelectAll();
		base.OnShown(e);
	}

	// Token: 0x0600306A RID: 12394 RVA: 0x0012EBCC File Offset: 0x0012CDCC
	private void method_8()
	{
		int num;
		if (int.TryParse(this.angle.Text, out num))
		{
			this.gclass572_0.gclass808_0.method_77(-this.int_0, this.bool_1);
			this.int_0 = ((!this.radAnticlockwise.Checked) ? 1 : -1) * num;
			this.bool_1 = this.radPlayfield.Checked;
			this.gclass572_0.gclass808_0.method_77(this.int_0, this.bool_1);
		}
	}

	// Token: 0x0600306B RID: 12395 RVA: 0x0012EC50 File Offset: 0x0012CE50
	private void angle_TextChanged(object sender, EventArgs e)
	{
		int num = 0;
		bool flag = int.TryParse(this.angle.Text, out num);
		this.btnOk.Enabled = flag;
		if (flag && num >= -180 && num <= 180)
		{
			this.trRotate.Value = num;
		}
		this.method_8();
	}

	// Token: 0x0600306C RID: 12396 RVA: 0x00024B05 File Offset: 0x00022D05
	private void radPlayfield_CheckedChanged(object sender, EventArgs e)
	{
		this.radSelection.Checked = !this.radPlayfield.Checked;
		this.method_8();
	}

	// Token: 0x0600306D RID: 12397 RVA: 0x00024B26 File Offset: 0x00022D26
	private void btnOk_Click(object sender, EventArgs e)
	{
		this.method_8();
		base.Close();
	}

	// Token: 0x0600306E RID: 12398 RVA: 0x00024B34 File Offset: 0x00022D34
	private void btnCancel_Click(object sender, EventArgs e)
	{
		this.gclass572_0.gclass902_0.method_19(true, true);
	}

	// Token: 0x0600306F RID: 12399 RVA: 0x00024B48 File Offset: 0x00022D48
	private void RotateBy_FormClosing(object sender, FormClosingEventArgs e)
	{
		this.gclass572_0.gclass902_0.method_19(false, false);
	}

	// Token: 0x040022F5 RID: 8949
	private GClass572 gclass572_0;

	// Token: 0x040022F6 RID: 8950
	private int int_0;

	// Token: 0x040022F7 RID: 8951
	private bool bool_1;
}
