// Token: 0x02000634 RID: 1588
public sealed partial class GotoTime : global::GForm1
{
	// Token: 0x0600302C RID: 12332 RVA: 0x000247E2 File Offset: 0x000229E2
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x0600302D RID: 12333 RVA: 0x0012C1F8 File Offset: 0x0012A3F8
	private void InitializeComponent()
	{
		this.label1 = new global::System.Windows.Forms.Label();
		this.time = new global::System.Windows.Forms.TextBox();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Bold);
		this.label1.Location = new global::System.Drawing.Point(12, 10);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(259, 15);
		this.label1.TabIndex = 5;
		this.label1.Text = "Jump to time: [mm:ss:ms] (combonumbers,...)";
		this.time.Location = new global::System.Drawing.Point(12, 30);
		this.time.Name = "time";
		this.time.Size = new global::System.Drawing.Size(287, 20);
		this.time.TabIndex = 0;
		this.time.TextChanged += delegate(object sender, global::System.EventArgs e)
		{
			global::GClass572.smethod_4(this.time.Text.Trim());
		};
		this.time.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.GotoTime_KeyPress);
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = global::System.Drawing.SystemColors.ControlLightLight;
		base.ClientSize = new global::System.Drawing.Size(311, 43);
		base.ControlBox = false;
		base.Controls.Add(this.time);
		base.Controls.Add(this.label1);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "GotoTime";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.Manual;
		this.Text = "Jump to time: [mm:ss:ms] (combonumbers,...)";
		base.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.GotoTime_KeyPress);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x040022B6 RID: 8886
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x040022B7 RID: 8887
	private global::System.Windows.Forms.TextBox time;

	// Token: 0x040022B8 RID: 8888
	private global::System.Windows.Forms.Label label1;
}
