using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Token: 0x02000AFA RID: 2810
[ComVisible(false)]
public partial class GForm0 : Form
{
	// Token: 0x06004E2C RID: 20012 RVA: 0x001F6878 File Offset: 0x001F4A78
	public GForm0()
	{
		base.Opacity = 0.0;
		this.timer_0 = new Timer();
		this.timer_0.Interval = 10;
		this.timer_0.Tick += this.timer_0_Tick;
		this.timer_0.Start();
	}

	// Token: 0x06004E2D RID: 20013 RVA: 0x001F68D4 File Offset: 0x001F4AD4
	private void timer_0_Tick(object sender, EventArgs e)
	{
		if (!base.IsDisposed)
		{
			if (base.Opacity != 1.0)
			{
				try
				{
					base.Opacity = Math.Min(1.0, base.Opacity + Math.Max(0.009999999776482582, (1.0 - base.Opacity) * 0.1));
				}
				catch
				{
				}
				return;
			}
		}
		this.timer_0.Stop();
		this.bool_0 = true;
	}

	// Token: 0x04003A4D RID: 14925
	private Timer timer_0;

	// Token: 0x04003A4E RID: 14926
	private bool bool_0;
}
