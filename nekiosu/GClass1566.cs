using System;
using System.ComponentModel;
using System.Windows.Forms;
using OpenTK.Graphics;

// Token: 0x02000AFF RID: 2815
public sealed class GClass1566 : GClass1565
{
	// Token: 0x06004E4B RID: 20043 RVA: 0x001F74A4 File Offset: 0x001F56A4
	public GClass1566(GraphicsContextFlags graphicsContextFlags_0)
	{
		this.gcontrol3_0 = new GControl3(graphicsContextFlags_0);
		this.method_9().method_16(delegate(object sender, EventArgs e)
		{
			base.method_8();
		});
		this.method_9().method_14(new EventHandler(this.method_11));
		this.method_9().method_15(new EventHandler(this.method_12));
		this.method_9().method_17(new EventHandler(this.method_13));
		this.method_9().Closing += delegate(object sender, CancelEventArgs e)
		{
			base.method_6();
		};
		this.method_9().Paint += this.method_14;
	}

	// Token: 0x06004E4C RID: 20044 RVA: 0x000368E6 File Offset: 0x00034AE6
	public GControl3 method_9()
	{
		return this.gcontrol3_0;
	}

	// Token: 0x06004E4D RID: 20045 RVA: 0x000368EE File Offset: 0x00034AEE
	public override GStruct83 GetClientBounds()
	{
		return this.method_9().method_12();
	}

	// Token: 0x06004E4E RID: 20046 RVA: 0x000368FB File Offset: 0x00034AFB
	public override bool HasEmptyClientArea()
	{
		return this.method_9().method_13();
	}

	// Token: 0x06004E4F RID: 20047 RVA: 0x00036908 File Offset: 0x00034B08
	public override IntPtr GetWindowHandle()
	{
		return this.method_9().Handle;
	}

	// Token: 0x06004E50 RID: 20048 RVA: 0x00036915 File Offset: 0x00034B15
	internal void method_10()
	{
		this.method_9().Close();
	}

	// Token: 0x06004E51 RID: 20049 RVA: 0x00036922 File Offset: 0x00034B22
	protected override void ApplyTitle(string string_1)
	{
		this.method_9().Text = string_1;
	}

	// Token: 0x06004E52 RID: 20050 RVA: 0x00036930 File Offset: 0x00034B30
	private void method_11(object sender, EventArgs e)
	{
		base.method_4();
	}

	// Token: 0x06004E53 RID: 20051 RVA: 0x00036938 File Offset: 0x00034B38
	private void method_12(object sender, EventArgs e)
	{
		base.method_6();
	}

	// Token: 0x06004E54 RID: 20052 RVA: 0x00036940 File Offset: 0x00034B40
	private void method_13(object sender, EventArgs e)
	{
		base.method_5();
	}

	// Token: 0x06004E55 RID: 20053 RVA: 0x00036948 File Offset: 0x00034B48
	private void method_14(object sender, PaintEventArgs e)
	{
		base.method_7();
	}

	// Token: 0x04003A62 RID: 14946
	private readonly GControl3 gcontrol3_0;
}
