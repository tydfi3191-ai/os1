using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// Token: 0x02000B00 RID: 2816
public sealed class GClass1446 : LinkLabel
{
	// Token: 0x06004E58 RID: 20056
	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern IntPtr LoadCursor(IntPtr intptr_0, int int_0);

	// Token: 0x06004E59 RID: 20057 RVA: 0x00036958 File Offset: 0x00034B58
	protected override void OnMouseMove(MouseEventArgs e)
	{
		base.OnMouseMove(e);
		if (base.OverrideCursor == Cursors.Hand)
		{
			base.OverrideCursor = new Cursor(GClass1446.LoadCursor(IntPtr.Zero, 32649));
		}
	}
}
