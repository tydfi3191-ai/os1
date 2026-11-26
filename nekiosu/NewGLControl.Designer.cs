// Token: 0x02000A98 RID: 2712
public partial class NewGLControl : global::System.Windows.Forms.Form
{
	// Token: 0x06004B48 RID: 19272 RVA: 0x000347A3 File Offset: 0x000329A3
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x06004B49 RID: 19273 RVA: 0x001E6B7C File Offset: 0x001E4D7C
	private void InitializeComponent()
	{
		base.SuspendLayout();
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = global::System.Drawing.Color.Black;
		base.Name = "NewGLControl";
		base.ResumeLayout(false);
	}

	// Token: 0x04003822 RID: 14370
	private global::System.ComponentModel.IContainer icontainer_0;
}
