using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x02000969 RID: 2409
public sealed partial class SplashScreen : GForm1
{
	// Token: 0x060043DD RID: 17373 RVA: 0x001B99E0 File Offset: 0x001B7BE0
	public SplashScreen(Bitmap bitmap_1)
	{
		this.InitializeComponent();
		this.bitmap_0 = bitmap_1;
		SplashScreen.splashScreen_0 = this;
		if (GClass1576.smethod_0())
		{
			base.Opacity = 0.0;
		}
		this.timer_1 = new Timer();
		this.timer_1.Interval = 30;
		this.timer_1.Tick += this.timer_1_Tick;
		this.timer_1.Start();
	}

	// Token: 0x060043DE RID: 17374 RVA: 0x001B9A60 File Offset: 0x001B7C60
	private void timer_1_Tick(object sender, EventArgs e)
	{
		if (base.Opacity < 0.8)
		{
			base.Opacity += (1.0 - base.Opacity) * 0.1;
		}
		if (GClass1187.smethod_0() != null && GClass1187.smethod_0().Created)
		{
			this.method_8();
		}
	}

	// Token: 0x060043DF RID: 17375 RVA: 0x00030941 File Offset: 0x0002EB41
	public static void smethod_3()
	{
		SplashScreen splashScreen = SplashScreen.splashScreen_0;
		if (splashScreen == null)
		{
			return;
		}
		splashScreen.method_8();
	}

	// Token: 0x060043E0 RID: 17376 RVA: 0x00030952 File Offset: 0x0002EB52
	private void method_8()
	{
		base.method_3(new MethodInvoker(this.method_9));
	}

	// Token: 0x060043E1 RID: 17377 RVA: 0x00006E54 File Offset: 0x00005054
	protected override void OnPaintBackground(PaintEventArgs e)
	{
	}

	// Token: 0x060043E2 RID: 17378 RVA: 0x00030966 File Offset: 0x0002EB66
	protected override void OnClosing(CancelEventArgs e)
	{
		if (this.timer_1.Enabled)
		{
			e.Cancel = true;
		}
		if (this.bitmap_0 != null)
		{
			this.bitmap_0.Dispose();
		}
		base.OnClosing(e);
	}

	// Token: 0x060043E3 RID: 17379 RVA: 0x001B9AC0 File Offset: 0x001B7CC0
	protected override void OnPaint(PaintEventArgs e)
	{
		if (this.bool_1)
		{
			this.bool_1 = false;
			base.Show();
			base.method_1();
		}
		e.Graphics.DrawImage(this.bitmap_0, new Rectangle(0, 0, this.bitmap_0.Width, this.bitmap_0.Height));
	}

	// Token: 0x060043E6 RID: 17382 RVA: 0x001B9B88 File Offset: 0x001B7D88
	private void method_9()
	{
		try
		{
			this.timer_1.Stop();
			base.Close();
			base.Dispose();
			SplashScreen.splashScreen_0 = null;
		}
		catch
		{
		}
	}

	// Token: 0x040031C1 RID: 12737
	private Timer timer_1;

	// Token: 0x040031C2 RID: 12738
	private static SplashScreen splashScreen_0;

	// Token: 0x040031C3 RID: 12739
	private Bitmap bitmap_0;

	// Token: 0x040031C4 RID: 12740
	private bool bool_1 = true;
}
