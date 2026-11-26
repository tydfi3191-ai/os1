using System;
using System.Windows.Forms;

// Token: 0x02000AF8 RID: 2808
public sealed class GClass1444 : ListView
{
	// Token: 0x06004E26 RID: 20006 RVA: 0x00036812 File Offset: 0x00034A12
	public GClass1444()
	{
		base.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
		this.method_0();
	}

	// Token: 0x06004E27 RID: 20007 RVA: 0x001F67E4 File Offset: 0x001F49E4
	private void method_0()
	{
		if (!this.bool_0 && base.Columns.Count != 0 && this.bool_1)
		{
			float num = GClass804.smethod_0(this, false) / 96f;
			foreach (object obj in base.Columns)
			{
				ColumnHeader columnHeader = (ColumnHeader)obj;
				columnHeader.Width = (int)((float)columnHeader.Width * num);
			}
			this.bool_0 = true;
			return;
		}
	}

	// Token: 0x06004E28 RID: 20008 RVA: 0x0003682C File Offset: 0x00034A2C
	protected override void OnLayout(LayoutEventArgs levent)
	{
		base.OnLayout(levent);
		this.method_0();
	}

	// Token: 0x06004E29 RID: 20009 RVA: 0x0003683B File Offset: 0x00034A3B
	protected override void OnColumnWidthChanged(ColumnWidthChangedEventArgs e)
	{
		base.OnColumnWidthChanged(e);
		this.bool_1 = true;
	}

	// Token: 0x04003A4B RID: 14923
	private bool bool_0;

	// Token: 0x04003A4C RID: 14924
	private bool bool_1;
}
