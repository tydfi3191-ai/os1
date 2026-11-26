using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x02000636 RID: 1590
public sealed partial class MoveEvents : GForm1
{
	// Token: 0x06003037 RID: 12343 RVA: 0x00024899 File Offset: 0x00022A99
	public MoveEvents()
	{
		this.InitializeComponent();
	}

	// Token: 0x06003038 RID: 12344 RVA: 0x000248A7 File Offset: 0x00022AA7
	protected override void OnShown(EventArgs e)
	{
		this.gclass572_0 = GClass572.gclass572_0;
		this.amount.SelectAll();
		base.OnShown(e);
	}

	// Token: 0x06003039 RID: 12345 RVA: 0x000248C6 File Offset: 0x00022AC6
	private void button1_Click(object sender, EventArgs e)
	{
		this.method_8();
		base.Close();
	}

	// Token: 0x0600303A RID: 12346 RVA: 0x0012CC2C File Offset: 0x0012AE2C
	private void method_8()
	{
		int int_;
		if (int.TryParse(this.amount.Text, out int_))
		{
			this.gclass572_0.gclass812_0.method_25(int_);
		}
	}

	// Token: 0x0600303B RID: 12347 RVA: 0x0012CC60 File Offset: 0x0012AE60
	private void amount_TextChanged(object sender, EventArgs e)
	{
		int val = 0;
		bool flag = int.TryParse(this.amount.Text, out val);
		this.button1.Enabled = flag;
		if (flag)
		{
			this.trackBar1.Value = Math.Max(-60000, Math.Min(60000, val));
		}
	}

	// Token: 0x0600303C RID: 12348 RVA: 0x0012CCB4 File Offset: 0x0012AEB4
	private void trackBar1_Scroll(object sender, EventArgs e)
	{
		this.amount.Text = this.trackBar1.Value.ToString();
	}

	// Token: 0x0600303D RID: 12349 RVA: 0x00006E54 File Offset: 0x00005054
	private void button2_Click(object sender, EventArgs e)
	{
	}

	// Token: 0x040022C6 RID: 8902
	private GClass572 gclass572_0;

	// Token: 0x040022C7 RID: 8903
	private int int_0;
}
