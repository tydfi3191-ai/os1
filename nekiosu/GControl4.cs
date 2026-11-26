using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x02000AE8 RID: 2792
public sealed class GControl4 : UserControl
{
	// Token: 0x06004DDC RID: 19932 RVA: 0x001F4E50 File Offset: 0x001F3050
	public GControl4()
	{
		this.BackColor = Color.FromArgb(85, 85, 85);
		this.method_7();
		this.timer_0.Interval = 16;
		this.timer_0.Tick += this.timer_0_Tick;
		this.timer_0.Start();
		this.DoubleBuffered = true;
	}

	// Token: 0x06004DDD RID: 19933 RVA: 0x000364A6 File Offset: 0x000346A6
	private float method_0()
	{
		return (float)(this.int_2 - this.int_0) / (float)(this.int_1 - this.int_0);
	}

	// Token: 0x06004DDE RID: 19934 RVA: 0x001F4EDC File Offset: 0x001F30DC
	private void timer_0_Tick(object sender, EventArgs e)
	{
		if (this.method_0() <= 0f)
		{
			this.float_1 += 0.05f;
			this.float_0 = 1f;
			base.Invalidate();
			return;
		}
		if (Math.Abs(this.float_0 - this.method_0()) > 0.005f)
		{
			if (this.float_1 != 0f)
			{
				this.float_0 = (this.method_1() > 0.5f);
				this.float_1 = 0f;
			}
			else
			{
				this.float_0 = this.float_0 * 0.9f + this.method_0() * 0.1f;
			}
			base.Invalidate();
		}
	}

	// Token: 0x06004DDF RID: 19935 RVA: 0x000364C5 File Offset: 0x000346C5
	private float method_1()
	{
		return (float)Math.Max(0.0, Math.Sin((double)this.float_1));
	}

	// Token: 0x06004DE0 RID: 19936 RVA: 0x001F4F88 File Offset: 0x001F3188
	protected override void OnPaint(PaintEventArgs e)
	{
		SolidBrush solidBrush = new SolidBrush(Color.FromArgb((this.method_0() <= 0f) ? ((int)(255f * this.method_1())) : 255, this.color_0));
		try
		{
			RectangleF rect = base.ClientRectangle;
			rect.Width = 1f + rect.Width * this.float_0;
			e.Graphics.FillRectangle(solidBrush, rect);
		}
		finally
		{
			((IDisposable)solidBrush).Dispose();
		}
	}

	// Token: 0x06004DE1 RID: 19937 RVA: 0x001F5014 File Offset: 0x001F3214
	public void method_2(int int_3)
	{
		if (int_3 < 0)
		{
			this.int_0 = 0;
		}
		if (int_3 > this.int_1)
		{
			this.int_0 = int_3;
			this.int_0 = int_3;
		}
		if (this.int_2 < this.int_0)
		{
			this.int_2 = this.int_0;
		}
		base.Invalidate();
	}

	// Token: 0x06004DE2 RID: 19938 RVA: 0x000364E2 File Offset: 0x000346E2
	public void method_3(int int_3)
	{
		if (int_3 < this.int_0)
		{
			this.int_0 = int_3;
		}
		this.int_1 = int_3;
		if (this.int_2 > this.int_1)
		{
			this.int_2 = this.int_1;
		}
		base.Invalidate();
	}

	// Token: 0x06004DE3 RID: 19939 RVA: 0x0003651B File Offset: 0x0003471B
	public int method_4()
	{
		return this.int_2;
	}

	// Token: 0x06004DE4 RID: 19940 RVA: 0x001F5064 File Offset: 0x001F3264
	public void method_5(int int_3)
	{
		float num = (float)this.int_2;
		if (int_3 < this.int_0)
		{
			this.int_2 = this.int_0;
		}
		else if (int_3 > this.int_1)
		{
			this.int_2 = this.int_1;
		}
		else
		{
			this.int_2 = int_3;
		}
		Rectangle clientRectangle = base.ClientRectangle;
		Rectangle clientRectangle2 = base.ClientRectangle;
		float num2 = (float)(this.int_2 - this.int_0) / (float)(this.int_1 - this.int_0);
		clientRectangle.Width = (int)((float)clientRectangle.Width * num2);
		num2 = (num - (float)this.int_0) / (float)(this.int_1 - this.int_0);
		clientRectangle2.Width = (int)((float)clientRectangle2.Width * num2);
		Rectangle rc = default(Rectangle);
		if (clientRectangle.Width > clientRectangle2.Width)
		{
			rc.X = clientRectangle2.Size.Width;
			rc.Width = clientRectangle.Width - clientRectangle2.Width;
		}
		else
		{
			rc.X = clientRectangle.Size.Width;
			rc.Width = clientRectangle2.Width - clientRectangle.Width;
		}
		rc.Height = base.Height;
		base.Invalidate(rc);
	}

	// Token: 0x06004DE5 RID: 19941 RVA: 0x00036523 File Offset: 0x00034723
	public void method_6(Color color_1)
	{
		this.color_0 = color_1;
		base.Invalidate();
	}

	// Token: 0x06004DE6 RID: 19942 RVA: 0x00036532 File Offset: 0x00034732
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x06004DE7 RID: 19943 RVA: 0x00036551 File Offset: 0x00034751
	private void method_7()
	{
		this.icontainer_0 = new Container();
		base.AutoScaleMode = AutoScaleMode.Font;
	}

	// Token: 0x04003A10 RID: 14864
	private Timer timer_0 = new Timer();

	// Token: 0x04003A11 RID: 14865
	private float float_0;

	// Token: 0x04003A12 RID: 14866
	private float float_1;

	// Token: 0x04003A13 RID: 14867
	private int int_0;

	// Token: 0x04003A14 RID: 14868
	private int int_1 = 100;

	// Token: 0x04003A15 RID: 14869
	private int int_2;

	// Token: 0x04003A16 RID: 14870
	private Color color_0 = Color.FromArgb(255, 102, 170);

	// Token: 0x04003A17 RID: 14871
	private IContainer icontainer_0;
}
