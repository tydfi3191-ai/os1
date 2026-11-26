using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x0200064A RID: 1610
public sealed partial class VolumeDialog : GForm1
{
	// Token: 0x06003147 RID: 12615 RVA: 0x00025285 File Offset: 0x00023485
	public VolumeDialog()
	{
		this.InitializeComponent();
	}

	// Token: 0x06003148 RID: 12616 RVA: 0x001403F0 File Offset: 0x0013E5F0
	protected override void OnShown(EventArgs e)
	{
		this.tr_music.Value = GClass1519.gclass1493_2.method_5();
		this.tr_sample.Value = GClass1519.gclass1493_0.method_5();
		this.lb_music.Text = GClass1519.gclass1493_2.method_5().ToString();
		this.lb_sample.Text = GClass1519.gclass1493_0.method_5().ToString();
		base.OnShown(e);
	}

	// Token: 0x06003149 RID: 12617 RVA: 0x00140468 File Offset: 0x0013E668
	private void tr_sample_Scroll(object sender, EventArgs e)
	{
		this.lb_sample.Text = this.tr_sample.Value.ToString();
		GClass1519.gclass1493_0.method_6(this.tr_sample.Value);
	}
}
