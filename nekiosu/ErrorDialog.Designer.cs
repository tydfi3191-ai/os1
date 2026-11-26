// Token: 0x02000917 RID: 2327
public sealed partial class ErrorDialog : global::GForm2
{
	// Token: 0x06004255 RID: 16981 RVA: 0x0002F877 File Offset: 0x0002DA77
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x06004256 RID: 16982 RVA: 0x001ABB24 File Offset: 0x001A9D24
	private void InitializeComponent()
	{
		this.textBoxDetails = new global::System.Windows.Forms.TextBox();
		this.label1 = new global::System.Windows.Forms.Label();
		this.pippiBox = new global::System.Windows.Forms.PictureBox();
		this.panel1 = new global::System.Windows.Forms.Panel();
		this.buttonRestart = new global::System.Windows.Forms.Button();
		this.buttonReport = new global::System.Windows.Forms.Button();
		((global::System.ComponentModel.ISupportInitialize)this.pippiBox).BeginInit();
		this.panel1.SuspendLayout();
		base.SuspendLayout();
		this.textBoxDetails.BackColor = global::System.Drawing.Color.White;
		this.textBoxDetails.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
		this.textBoxDetails.ForeColor = global::System.Drawing.Color.Gray;
		this.textBoxDetails.Location = new global::System.Drawing.Point(0, 87);
		this.textBoxDetails.Multiline = true;
		this.textBoxDetails.Name = "textBoxDetails";
		this.textBoxDetails.ReadOnly = true;
		this.textBoxDetails.Size = new global::System.Drawing.Size(364, 374);
		this.textBoxDetails.TabIndex = 9;
		this.textBoxDetails.Visible = false;
		this.textBoxDetails.Click += new global::System.EventHandler(this.textBoxDetails_Click);
		this.label1.BackColor = global::System.Drawing.Color.Transparent;
		this.label1.Dock = global::System.Windows.Forms.DockStyle.Top;
		this.label1.Font = new global::System.Drawing.Font("Segoe UI Semilight", 26.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.label1.ForeColor = global::System.Drawing.Color.FromArgb(40, 106, 151);
		this.label1.Location = new global::System.Drawing.Point(0, 0);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(364, 88);
		this.label1.TabIndex = 8;
		this.label1.Text = "nekiosu crashed";
		this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
		this.pippiBox.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom;
		this.pippiBox.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.None;
		this.pippiBox.Image = global::GClass466.GetOsuCrashImage();
		this.pippiBox.Location = new global::System.Drawing.Point(-7, 87);
		this.pippiBox.Name = "pippiBox";
		this.pippiBox.Size = new global::System.Drawing.Size(375, 374);
		this.pippiBox.TabIndex = 4;
		this.pippiBox.TabStop = false;
		this.pippiBox.Click += new global::System.EventHandler(this.pippiBox_Click);
		this.panel1.BackColor = global::System.Drawing.Color.FromArgb(85, 85, 85);
		this.panel1.Controls.Add(this.buttonRestart);
		this.panel1.Controls.Add(this.buttonReport);
		this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
		this.panel1.Location = new global::System.Drawing.Point(0, 461);
		this.panel1.Name = "panel1";
		this.panel1.Size = new global::System.Drawing.Size(364, 100);
		this.panel1.TabIndex = 7;
		this.buttonRestart.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
		this.buttonRestart.FlatAppearance.BorderSize = 0;
		this.buttonRestart.FlatAppearance.MouseDownBackColor = global::System.Drawing.Color.FromArgb(61, 172, 220);
		this.buttonRestart.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(50, 127, 161);
		this.buttonRestart.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
		this.buttonRestart.Font = new global::System.Drawing.Font("Segoe UI", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.buttonRestart.ForeColor = global::System.Drawing.Color.White;
		this.buttonRestart.Location = new global::System.Drawing.Point(7, 14);
		this.buttonRestart.Name = "buttonRestart";
		this.buttonRestart.Size = new global::System.Drawing.Size(350, 35);
		this.buttonRestart.TabIndex = 2;
		this.buttonRestart.Text = "restart osu!";
		this.buttonRestart.UseVisualStyleBackColor = true;
		this.buttonRestart.Click += new global::System.EventHandler(this.buttonRestart_Click);
		this.buttonReport.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
		this.buttonReport.FlatAppearance.BorderSize = 0;
		this.buttonReport.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
		this.buttonReport.Font = new global::System.Drawing.Font("Segoe UI", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.buttonReport.ForeColor = global::System.Drawing.Color.White;
		this.buttonReport.Location = new global::System.Drawing.Point(7, 57);
		this.buttonReport.Name = "buttonReport";
		this.buttonReport.Size = new global::System.Drawing.Size(350, 35);
		this.buttonReport.TabIndex = 6;
		this.buttonReport.Text = "report an issue...";
		this.buttonReport.UseVisualStyleBackColor = true;
		this.buttonReport.Click += new global::System.EventHandler(this.buttonReport_Click);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
		this.BackColor = global::System.Drawing.Color.White;
		base.ClientSize = new global::System.Drawing.Size(364, 561);
		base.Controls.Add(this.textBoxDetails);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.pippiBox);
		base.Controls.Add(this.panel1);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ErrorDialog";
		base.Opacity = 1.0;
		base.ShowIcon = false;
		base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "oh no!";
		base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.ErrorDialog_FormClosing);
		base.MouseLeave += new global::System.EventHandler(this.ErrorDialog_MouseLeave);
		((global::System.ComponentModel.ISupportInitialize)this.pippiBox).EndInit();
		this.panel1.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x04003068 RID: 12392
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x04003069 RID: 12393
	private global::System.Windows.Forms.Button buttonRestart;

	// Token: 0x0400306A RID: 12394
	private global::System.Windows.Forms.PictureBox pippiBox;

	// Token: 0x0400306B RID: 12395
	private global::System.Windows.Forms.Button buttonReport;

	// Token: 0x0400306C RID: 12396
	private global::System.Windows.Forms.Panel panel1;

	// Token: 0x0400306D RID: 12397
	private global::System.Windows.Forms.Label label1;

	// Token: 0x0400306E RID: 12398
	private global::System.Windows.Forms.TextBox textBoxDetails;
}
