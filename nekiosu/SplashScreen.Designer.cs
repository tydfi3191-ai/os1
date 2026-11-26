// Token: 0x02000969 RID: 2409
public sealed partial class SplashScreen : global::GForm1
{
	// Token: 0x060043E4 RID: 17380 RVA: 0x00030996 File Offset: 0x0002EB96
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x060043E5 RID: 17381 RVA: 0x001B9B18 File Offset: 0x001B7D18
	private void InitializeComponent()
	{
		base.SuspendLayout();
		base.ClientSize = new global::System.Drawing.Size(300, 300);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "SplashScreen";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "osu! (loading)";
		base.ResumeLayout(false);
	}

	// Token: 0x040031C5 RID: 12741
	private global::System.ComponentModel.IContainer icontainer_0;
}
