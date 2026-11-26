using System;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x0200096E RID: 2414
public partial class GForm2 : GForm1
{
	// Token: 0x0600440C RID: 17420 RVA: 0x00030B26 File Offset: 0x0002ED26
	protected override void OnLoad(EventArgs e)
	{
		this.method_8(this);
		base.OnLoad(e);
	}

	// Token: 0x0600440D RID: 17421 RVA: 0x001BAB50 File Offset: 0x001B8D50
	private void method_8(Control control_0)
	{
		this.BackColor = Color.White;
		foreach (object obj in control_0.Controls)
		{
			Control control_ = (Control)obj;
			this.method_8(control_);
		}
	}
}
