using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

// Token: 0x020002CD RID: 717
public sealed class GClass398 : Label
{
	// Token: 0x06001561 RID: 5473 RVA: 0x000753F8 File Offset: 0x000735F8
	protected override void OnPaint(PaintEventArgs e)
	{
		if (this.BackColor.A < 255)
		{
			Graphics graphics = e.Graphics;
			Bitmap bitmap = new Bitmap(base.Size.Width, base.Size.Height, PixelFormat.Format32bppArgb);
			Graphics graphics2 = Graphics.FromImage(bitmap);
			graphics2.Clear(Color.Black);
			graphics2.DrawString(this.Text, this.Font, this.solidBrush, new PointF(0f, 0f), this.stringFormat);
			this.Method12197(bitmap, this.ForeColor);
			graphics.DrawImageUnscaled(bitmap, new Point(0, 0));
			return;
		}
		base.OnPaint(e);
	}

	// Token: 0x06001562 RID: 5474 RVA: 0x000754AC File Offset: 0x000736AC
	private unsafe void Method12197(Bitmap bitmap_0, Color color_0)
	{
		Rectangle rect = new Rectangle(0, 0, bitmap_0.Width, bitmap_0.Height);
		int num = bitmap_0.Width * 4;
		int height = bitmap_0.Height;
		BitmapData bitmapData = bitmap_0.LockBits(rect, ImageLockMode.ReadWrite, PixelFormat.Format32bppArgb);
		int stride = bitmapData.Stride;
		byte r = color_0.R;
		byte g = color_0.G;
		byte b = color_0.B;
		byte* ptr = (byte*)((void*)bitmapData.Scan0);
		for (int i = 0; i < height; i++)
		{
			int num2 = i * stride;
			for (int j = 0; j < num; j += 4)
			{
				byte b2 = ptr[num2 + j + 1];
				ptr[num2 + j] = b;
				ptr[num2 + j + 1] = g;
				ptr[num2 + j + 2] = r;
				ptr[num2 + j + 3] = b2;
			}
		}
		bitmap_0.UnlockBits(bitmapData);
	}

	// Token: 0x04000A1B RID: 2587
	private StringFormat stringFormat = new StringFormat();

	// Token: 0x04000A1C RID: 2588
	private SolidBrush solidBrush = new SolidBrush(Color.White);
}
