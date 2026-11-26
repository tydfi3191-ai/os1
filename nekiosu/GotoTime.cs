using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x02000634 RID: 1588
public sealed partial class GotoTime : GForm1
{
	// Token: 0x06003029 RID: 12329 RVA: 0x0012C140 File Offset: 0x0012A340
	public GotoTime(string string_0)
	{
		this.InitializeComponent();
		this.time.Text = string_0;
		this.time.SelectAll();
		if (GClass1576.smethod_1())
		{
			base.method_5(new EventHandler<GEventArgs9>(this.method_8));
			this.Text = string.Empty;
			return;
		}
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		this.label1.Visible = false;
		this.time.Location = new Point(12, 12);
		base.ClientSize = new Size(base.ClientSize.Width, this.time.Height + 24);
		if (!Application.RenderWithVisualStyles)
		{
			this.BackColor = SystemColors.Control;
		}
	}

	// Token: 0x0600302A RID: 12330 RVA: 0x000247BB File Offset: 0x000229BB
	private void method_8(object sender, GEventArgs9 e)
	{
		e.genum138_0 = (GEnum138)1;
	}

	// Token: 0x0600302B RID: 12331 RVA: 0x000247C4 File Offset: 0x000229C4
	private void GotoTime_KeyPress(object sender, KeyPressEventArgs e)
	{
		if ((short)e.KeyChar == 27 || (short)e.KeyChar == 13)
		{
			base.Close();
		}
	}
}
