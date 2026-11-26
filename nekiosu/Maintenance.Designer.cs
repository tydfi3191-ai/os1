// Token: 0x0200095E RID: 2398
public sealed partial class Maintenance : global::GForm1
{
	// Token: 0x060043C0 RID: 17344 RVA: 0x0003080A File Offset: 0x0002EA0A
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x060043C1 RID: 17345 RVA: 0x001B8BDC File Offset: 0x001B6DDC
	private void InitializeComponent()
	{
		this.label = new global::System.Windows.Forms.Label();
		this.progressBar1 = new global::GControl4();
		this.label1 = new global::System.Windows.Forms.Label();
		this.pictureBox1 = new global::System.Windows.Forms.PictureBox();
		this.linkLabel1 = new global::GClass1446();
		((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
		base.SuspendLayout();
		this.label.BackColor = global::System.Drawing.Color.Transparent;
		this.label.Dock = global::System.Windows.Forms.DockStyle.Bottom;
		this.label.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.label.ForeColor = global::System.Drawing.Color.FromArgb(85, 85, 85);
		this.label.Location = new global::System.Drawing.Point(0, 295);
		this.label.Name = "label";
		this.label.Size = new global::System.Drawing.Size(380, 55);
		this.label.TabIndex = 1;
		this.label.Text = "osu! is performing some maintenance";
		this.label.TextAlign = global::System.Drawing.ContentAlignment.TopCenter;
		this.label.MouseEnter += new global::System.EventHandler(this.label_MouseEnter);
		this.label.MouseLeave += new global::System.EventHandler(this.label_MouseLeave);
		this.progressBar1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
		this.progressBar1.BackColor = global::System.Drawing.Color.FromArgb(85, 85, 85);
		this.progressBar1.ForeColor = global::System.Drawing.Color.FromArgb(255, 102, 170);
		this.progressBar1.Location = new global::System.Drawing.Point(20, 220);
		this.progressBar1.Margin = new global::System.Windows.Forms.Padding(0);
		this.progressBar1.method_3(100);
		this.progressBar1.method_2(0);
		this.progressBar1.Name = "progressBar1";
		this.progressBar1.method_6(global::System.Drawing.Color.FromArgb(255, 102, 170));
		this.progressBar1.Size = new global::System.Drawing.Size(340, 5);
		this.progressBar1.TabIndex = 0;
		this.progressBar1.method_5(0);
		this.label1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
		this.label1.BackColor = global::System.Drawing.Color.Transparent;
		this.label1.Font = new global::System.Drawing.Font("Segoe UI", 20.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = global::System.Drawing.Color.FromArgb(85, 85, 85);
		this.label1.Location = new global::System.Drawing.Point(117, 260);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(146, 35);
		this.label1.TabIndex = 2;
		this.label1.Text = "Hi!";
		this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
		this.pictureBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
		this.pictureBox1.BackColor = global::System.Drawing.Color.Transparent;
		this.pictureBox1.Image = global::GClass466.GetUpdaterLogoImage();
		this.pictureBox1.Location = new global::System.Drawing.Point(117, 37);
		this.pictureBox1.Name = "pictureBox1";
		this.pictureBox1.Size = new global::System.Drawing.Size(146, 146);
		this.pictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.pictureBox1.TabIndex = 3;
		this.pictureBox1.TabStop = false;
		this.linkLabel1.ActiveLinkColor = global::System.Drawing.Color.FromArgb(246, 99, 165);
		this.linkLabel1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
		this.linkLabel1.AutoSize = true;
		this.linkLabel1.BackColor = global::System.Drawing.Color.Transparent;
		this.linkLabel1.LinkColor = global::System.Drawing.Color.FromArgb(56, 56, 56);
		this.linkLabel1.Location = new global::System.Drawing.Point(342, 3);
		this.linkLabel1.Name = "linkLabel1";
		this.linkLabel1.Size = new global::System.Drawing.Size(35, 15);
		this.linkLabel1.TabIndex = 5;
		this.linkLabel1.TabStop = true;
		this.linkLabel1.Text = "help?";
		this.linkLabel1.TextAlign = global::System.Drawing.ContentAlignment.TopRight;
		this.linkLabel1.VisitedLinkColor = global::System.Drawing.Color.FromArgb(56, 56, 56);
		this.linkLabel1.LinkClicked += delegate(object sender, global::System.Windows.Forms.LinkLabelLinkClickedEventArgs e)
		{
			global::GClass516.Start("https://osu.offline.invalid/p/download?help=1");
		};
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = global::System.Drawing.Color.FromArgb(241, 239, 241);
		base.ClientSize = new global::System.Drawing.Size(380, 350);
		base.Controls.Add(this.linkLabel1);
		base.Controls.Add(this.pictureBox1);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.label);
		base.Controls.Add(this.progressBar1);
		this.DoubleBuffered = true;
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Maintenance";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Maintenance";
		base.TopMost = true;
		((global::System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x040031AC RID: 12716
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x040031AD RID: 12717
	private global::GControl4 progressBar1;

	// Token: 0x040031AE RID: 12718
	private global::System.Windows.Forms.Label label;

	// Token: 0x040031AF RID: 12719
	private global::System.Windows.Forms.Label label1;

	// Token: 0x040031B0 RID: 12720
	private global::System.Windows.Forms.PictureBox pictureBox1;

	// Token: 0x040031B1 RID: 12721
	private global::GClass1446 linkLabel1;
}
