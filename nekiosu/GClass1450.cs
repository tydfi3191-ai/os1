using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

// Token: 0x02000B06 RID: 2822
public sealed class GClass1450 : Panel
{
	// Token: 0x06004E7A RID: 20090 RVA: 0x00036A99 File Offset: 0x00034C99
	public void method_0(bool bool_1)
	{
		this.bool_0 = bool_1;
	}

	// Token: 0x06004E7B RID: 20091 RVA: 0x001F8298 File Offset: 0x001F6498
	protected override void OnPaintBackground(PaintEventArgs e)
	{
		if (this.BackColor.A < 255)
		{
			Graphics graphics = e.Graphics;
			graphics.CompositingMode = CompositingMode.SourceCopy;
			graphics.Clear(Color.FromArgb(0, 0, 0, 0));
			return;
		}
		base.OnPaintBackground(e);
	}

	// Token: 0x06004E7C RID: 20092 RVA: 0x00036AA2 File Offset: 0x00034CA2
	protected override void WndProc(ref Message msg)
	{
		base.WndProc(ref msg);
		if (msg.Msg == 132 && this.bool_0)
		{
			msg.Result = (IntPtr)(-1);
		}
	}

	// Token: 0x04003A89 RID: 14985
	private bool bool_0;
}
