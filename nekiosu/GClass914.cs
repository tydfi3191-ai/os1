using System;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x02000631 RID: 1585
public sealed class GClass914 : Button
{
	// Token: 0x06003002 RID: 12290 RVA: 0x0012A7DC File Offset: 0x001289DC
	public GClass914()
	{
		if (GClass914.bitmap_0 == null)
		{
			GClass914.bitmap_0 = GClass466.GetGlassButtonImage();
		}
		base.MouseEnter += delegate(object sender, EventArgs e)
		{
			this.bool_0 = true;
			base.Invalidate();
		};
		base.MouseLeave += this.GClass914_MouseLeave;
	}

	// Token: 0x06003003 RID: 12291 RVA: 0x000245ED File Offset: 0x000227ED
	public Color method_0()
	{
		return this.color_0;
	}

	// Token: 0x06003004 RID: 12292 RVA: 0x000245F5 File Offset: 0x000227F5
	public void method_1(Color color_1)
	{
		this.color_0 = color_1;
		base.Invalidate();
	}

	// Token: 0x06003005 RID: 12293 RVA: 0x00024604 File Offset: 0x00022804
	protected override void OnPaintBackground(PaintEventArgs e)
	{
		base.OnPaintBackground(e);
	}

	// Token: 0x06003006 RID: 12294 RVA: 0x0012A82C File Offset: 0x00128A2C
	protected override void OnPaint(PaintEventArgs e)
	{
		this.OnPaintBackground(e);
		Graphics graphics = e.Graphics;
		int width = base.Width;
		int height = base.Height;
		Brush brush = new SolidBrush(this.color_0);
		if (width >= 22 && height >= 22)
		{
			graphics.FillRectangle(brush, 3, 1, width - 6, 1);
			graphics.FillRectangle(brush, 2, 2, width - 4, 1);
			graphics.FillRectangle(brush, 1, 3, width - 2, height - 6);
			graphics.FillRectangle(brush, 2, height - 3, width - 4, 1);
			graphics.FillRectangle(brush, 3, height - 2, width - 6, 1);
			int num = (!this.bool_0) ? 1 : 2;
			for (int i = 0; i < num; i++)
			{
				graphics.DrawImage(GClass914.bitmap_0, new Rectangle(0, 0, 11, 11), new Rectangle(0, 0, 11, 11), GraphicsUnit.Pixel);
				graphics.DrawImage(GClass914.bitmap_0, new Rectangle(width - 11, 0, 11, 11), new Rectangle(21, 0, 11, 11), GraphicsUnit.Pixel);
				graphics.DrawImage(GClass914.bitmap_0, new Rectangle(0, height - 11, 11, 11), new Rectangle(0, 21, 11, 11), GraphicsUnit.Pixel);
				graphics.DrawImage(GClass914.bitmap_0, new Rectangle(width - 11, height - 11, 11, 11), new Rectangle(21, 21, 11, 11), GraphicsUnit.Pixel);
				graphics.DrawImage(GClass914.bitmap_0, new Rectangle(11, 0, width - 22, 11), new Rectangle(11, 0, 10, 11), GraphicsUnit.Pixel);
				graphics.DrawImage(GClass914.bitmap_0, new Rectangle(0, 11, 11, height - 22), new Rectangle(0, 11, 11, 10), GraphicsUnit.Pixel);
				graphics.DrawImage(GClass914.bitmap_0, new Rectangle(11, height - 11, width - 22, 11), new Rectangle(11, 21, 10, 11), GraphicsUnit.Pixel);
				graphics.DrawImage(GClass914.bitmap_0, new Rectangle(width - 11, 11, 11, height - 22), new Rectangle(21, 11, 11, 10), GraphicsUnit.Pixel);
			}
			Brush brush2 = new SolidBrush(this.ForeColor);
			Brush brush3 = new SolidBrush(Color.FromArgb(191, 0, 0, 0));
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			Point p = new Point(width / 2, height / 2);
			graphics.DrawString(this.Text, this.Font, brush3, new Point(p.X, p.Y + 1), stringFormat);
			graphics.DrawString(this.Text, this.Font, brush2, p, stringFormat);
			return;
		}
		graphics.FillRectangle(brush, 0, 0, width, height);
	}

	// Token: 0x06003007 RID: 12295 RVA: 0x0002460D File Offset: 0x0002280D
	private void GClass914_MouseLeave(object sender, EventArgs e)
	{
		this.bool_0 = false;
		base.Invalidate();
	}

	// Token: 0x04002297 RID: 8855
	private static Bitmap bitmap_0;

	// Token: 0x04002298 RID: 8856
	private Color color_0;

	// Token: 0x04002299 RID: 8857
	private bool bool_0;

	// Token: 0x0400229A RID: 8858
	public bool bool_1 = true;
}
