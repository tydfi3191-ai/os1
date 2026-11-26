using System;
using System.Windows.Forms;
using OpenTK.Graphics;

// Token: 0x02000AFB RID: 2811
public partial class GControl2 : GControl1
{
	// Token: 0x06004E2E RID: 20014 RVA: 0x001F6968 File Offset: 0x001F4B68
	public GControl2(GraphicsContextFlags graphicsContextFlags_1) : base(GraphicsMode.Default, 2, 0, graphicsContextFlags_1)
	{
		base.Opacity = 0.0;
		this.timer_0 = new Timer();
		this.timer_0.Interval = 10;
		this.timer_0.Tick += this.timer_0_Tick;
		this.timer_0.Start();
	}

	// Token: 0x06004E2F RID: 20015 RVA: 0x001F69CC File Offset: 0x001F4BCC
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
	}

	// Token: 0x04003A4F RID: 14927
	private Timer timer_0;
}
