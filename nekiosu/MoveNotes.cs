using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x02000637 RID: 1591
public sealed partial class MoveNotes : GForm1
{
	// Token: 0x06003040 RID: 12352 RVA: 0x000248F3 File Offset: 0x00022AF3
	public MoveNotes()
	{
		this.InitializeComponent();
	}

	// Token: 0x06003041 RID: 12353 RVA: 0x00024901 File Offset: 0x00022B01
	protected override void OnShown(EventArgs e)
	{
		this.gclass572_0 = GClass572.gclass572_0;
		this.amount.SelectAll();
		base.OnShown(e);
	}

	// Token: 0x06003042 RID: 12354 RVA: 0x0012D134 File Offset: 0x0012B334
	private void method_8()
	{
		int int_;
		if (int.TryParse(this.amount.Text, out int_))
		{
			this.gclass572_0.gclass813_0.method_23(int_);
		}
	}

	// Token: 0x06003043 RID: 12355 RVA: 0x0012D168 File Offset: 0x0012B368
	private void amount_TextChanged(object sender, EventArgs e)
	{
		int val = 0;
		bool flag = int.TryParse(this.amount.Text, out val);
		this.btnOk.Enabled = flag;
		if (flag)
		{
			this.trOffset.Value = Math.Max(-60000, Math.Min(60000, val));
		}
	}

	// Token: 0x06003044 RID: 12356 RVA: 0x0012D1BC File Offset: 0x0012B3BC
	private void trOffset_Scroll(object sender, EventArgs e)
	{
		this.amount.Text = this.trOffset.Value.ToString();
	}

	// Token: 0x06003045 RID: 12357 RVA: 0x00024920 File Offset: 0x00022B20
	private void btnOk_Click(object sender, EventArgs e)
	{
		this.method_8();
		base.Close();
	}

	// Token: 0x06003046 RID: 12358 RVA: 0x00006E54 File Offset: 0x00005054
	private void btnCancel_Click(object sender, EventArgs e)
	{
	}

	// Token: 0x040022CF RID: 8911
	private GClass572 gclass572_0;

	// Token: 0x040022D0 RID: 8912
	private int int_0;
}
