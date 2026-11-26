// Token: 0x02000912 RID: 2322
public sealed partial class Configuration : global::GForm2
{
	// Token: 0x06004225 RID: 16933 RVA: 0x0002F689 File Offset: 0x0002D889
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x06004226 RID: 16934 RVA: 0x001AA464 File Offset: 0x001A8664
	private void InitializeComponent()
	{
		this.groupBox2 = new global::System.Windows.Forms.GroupBox();
		this.label3 = new global::System.Windows.Forms.Label();
		this.releaseStreams = new global::System.Windows.Forms.ComboBox();
		this.panel1 = new global::System.Windows.Forms.Panel();
		this.buttonRepair = new global::System.Windows.Forms.Button();
		this.buttonStartOsu = new global::System.Windows.Forms.Button();
		this.buttonResetSettings = new global::System.Windows.Forms.Button();
		this.groupBox1 = new global::System.Windows.Forms.GroupBox();
		this.comboBoxResolutions = new global::System.Windows.Forms.ComboBox();
		this.checkBoxFullScreen = new global::System.Windows.Forms.CheckBox();
		this.labelResolution = new global::System.Windows.Forms.Label();
		this.labelFrameLimiter = new global::System.Windows.Forms.Label();
		this.comboBoxFrameLimiter = new global::System.Windows.Forms.ComboBox();
		this.labelRenderer = new global::System.Windows.Forms.Label();
		this.checkBoxCompatibilityMode = new global::System.Windows.Forms.CheckBox();
		this.groupBox2.SuspendLayout();
		this.panel1.SuspendLayout();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		this.groupBox2.Controls.Add(this.label3);
		this.groupBox2.Controls.Add(this.releaseStreams);
		this.groupBox2.Location = new global::System.Drawing.Point(13, 142);
		this.groupBox2.Name = "groupBox2";
		this.groupBox2.Size = new global::System.Drawing.Size(336, 69);
		this.groupBox2.TabIndex = 4;
		this.groupBox2.TabStop = false;
		this.groupBox2.Text = "Recovery";
		this.label3.AutoSize = true;
		this.label3.ForeColor = global::System.Drawing.Color.Black;
		this.label3.Location = new global::System.Drawing.Point(5, 33);
		this.label3.Margin = new global::System.Windows.Forms.Padding(2, 0, 2, 0);
		this.label3.Name = "label3";
		this.label3.Size = new global::System.Drawing.Size(89, 15);
		this.label3.TabIndex = 1;
		this.label3.Text = "Release Stream:";
		this.releaseStreams.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.releaseStreams.FormattingEnabled = true;
		this.releaseStreams.Location = new global::System.Drawing.Point(99, 30);
		this.releaseStreams.Margin = new global::System.Windows.Forms.Padding(2, 3, 2, 3);
		this.releaseStreams.Name = "releaseStreams";
		this.releaseStreams.Size = new global::System.Drawing.Size(227, 21);
		this.releaseStreams.TabIndex = 0;
		this.releaseStreams.SelectedIndexChanged += new global::System.EventHandler(this.releaseStreams_SelectedIndexChanged);
		this.panel1.BackColor = global::System.Drawing.Color.FromArgb(85, 85, 85);
		this.panel1.Controls.Add(this.buttonRepair);
		this.panel1.Controls.Add(this.buttonStartOsu);
		this.panel1.Controls.Add(this.buttonResetSettings);
		this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
		this.panel1.Location = new global::System.Drawing.Point(0, 228);
		this.panel1.Name = "panel1";
		this.panel1.Size = new global::System.Drawing.Size(361, 141);
		this.panel1.TabIndex = 8;
		this.buttonRepair.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
		this.buttonRepair.FlatAppearance.BorderSize = 0;
		this.buttonRepair.FlatAppearance.MouseDownBackColor = global::System.Drawing.Color.FromArgb(205, 18, 18);
		this.buttonRepair.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(180, 44, 44);
		this.buttonRepair.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
		this.buttonRepair.Font = new global::System.Drawing.Font("Segoe UI Semibold", 11.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.buttonRepair.ForeColor = global::System.Drawing.Color.White;
		this.buttonRepair.Location = new global::System.Drawing.Point(7, 98);
		this.buttonRepair.Name = "buttonRepair";
		this.buttonRepair.Size = new global::System.Drawing.Size(350, 35);
		this.buttonRepair.TabIndex = 7;
		this.buttonRepair.Text = "repair osu!";
		this.buttonRepair.UseVisualStyleBackColor = true;
		this.buttonRepair.Click += new global::System.EventHandler(this.buttonRepair_Click);
		this.buttonStartOsu.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
		this.buttonStartOsu.FlatAppearance.BorderSize = 0;
		this.buttonStartOsu.FlatAppearance.MouseDownBackColor = global::System.Drawing.Color.FromArgb(61, 172, 220);
		this.buttonStartOsu.FlatAppearance.MouseOverBackColor = global::System.Drawing.Color.FromArgb(50, 127, 161);
		this.buttonStartOsu.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
		this.buttonStartOsu.Font = new global::System.Drawing.Font("Segoe UI", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.buttonStartOsu.ForeColor = global::System.Drawing.Color.White;
		this.buttonStartOsu.Location = new global::System.Drawing.Point(7, 14);
		this.buttonStartOsu.Name = "buttonStartOsu";
		this.buttonStartOsu.Size = new global::System.Drawing.Size(350, 35);
		this.buttonStartOsu.TabIndex = 2;
		this.buttonStartOsu.Text = "start osu!";
		this.buttonStartOsu.UseVisualStyleBackColor = true;
		this.buttonStartOsu.Click += new global::System.EventHandler(this.buttonStartOsu_Click);
		this.buttonResetSettings.FlatAppearance.BorderColor = global::System.Drawing.Color.DimGray;
		this.buttonResetSettings.FlatAppearance.BorderSize = 0;
		this.buttonResetSettings.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
		this.buttonResetSettings.Font = new global::System.Drawing.Font("Segoe UI", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.buttonResetSettings.ForeColor = global::System.Drawing.Color.White;
		this.buttonResetSettings.Location = new global::System.Drawing.Point(7, 57);
		this.buttonResetSettings.Name = "buttonResetSettings";
		this.buttonResetSettings.Size = new global::System.Drawing.Size(350, 35);
		this.buttonResetSettings.TabIndex = 6;
		this.buttonResetSettings.Text = "reset settings";
		this.buttonResetSettings.UseVisualStyleBackColor = true;
		this.buttonResetSettings.Click += new global::System.EventHandler(this.buttonResetSettings_Click);
		this.groupBox1.Controls.Add(this.checkBoxCompatibilityMode);
		this.groupBox1.Controls.Add(this.labelRenderer);
		this.groupBox1.Controls.Add(this.comboBoxResolutions);
		this.groupBox1.Controls.Add(this.checkBoxFullScreen);
		this.groupBox1.Controls.Add(this.labelResolution);
		this.groupBox1.Controls.Add(this.labelFrameLimiter);
		this.groupBox1.Controls.Add(this.comboBoxFrameLimiter);
		this.groupBox1.Location = new global::System.Drawing.Point(12, 12);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new global::System.Drawing.Size(336, 122);
		this.groupBox1.TabIndex = 1;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Graphics";
		this.comboBoxResolutions.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBoxResolutions.FormattingEnabled = true;
		this.comboBoxResolutions.Location = new global::System.Drawing.Point(100, 25);
		this.comboBoxResolutions.Margin = new global::System.Windows.Forms.Padding(2, 3, 2, 3);
		this.comboBoxResolutions.Name = "comboBoxResolutions";
		this.comboBoxResolutions.Size = new global::System.Drawing.Size(141, 21);
		this.comboBoxResolutions.TabIndex = 3;
		this.comboBoxResolutions.SelectedIndexChanged += delegate(object sender, global::System.EventArgs e)
		{
			global::GClass1205 gclass = (global::GClass1205)this.comboBoxResolutions.SelectedItem;
			if (gclass.object_0 == null)
			{
				if (this.comboBoxResolutions.Items.Count <= this.comboBoxResolutions.SelectedIndex + 1)
				{
					return;
				}
				gclass = (global::GClass1205)this.comboBoxResolutions.SelectedItem;
			}
			string[] array = ((string)gclass.object_0).Split(new char[]
			{
				'x'
			});
			int int_ = int.Parse(array[0]);
			int int_2 = int.Parse(array[1]);
			if (global::GClass1486.gclass1491_124.method_0())
			{
				global::GClass1486.gclass1493_17.method_6(int_);
				global::GClass1486.gclass1493_11.method_6(int_2);
				return;
			}
			global::GClass1486.gclass1493_16.method_6(int_);
			global::GClass1486.gclass1493_10.method_6(int_2);
		};
		this.checkBoxFullScreen.AutoSize = true;
		this.checkBoxFullScreen.ForeColor = global::System.Drawing.Color.Black;
		this.checkBoxFullScreen.Location = new global::System.Drawing.Point(248, 27);
		this.checkBoxFullScreen.Margin = new global::System.Windows.Forms.Padding(2, 3, 2, 3);
		this.checkBoxFullScreen.Name = "checkBoxFullScreen";
		this.checkBoxFullScreen.Size = new global::System.Drawing.Size(83, 19);
		this.checkBoxFullScreen.TabIndex = 2;
		this.checkBoxFullScreen.Text = "Full Screen";
		this.checkBoxFullScreen.UseVisualStyleBackColor = true;
		this.checkBoxFullScreen.CheckedChanged += new global::System.EventHandler(this.checkBoxFullScreen_CheckedChanged);
		this.labelResolution.AutoSize = true;
		this.labelResolution.ForeColor = global::System.Drawing.Color.Black;
		this.labelResolution.Location = new global::System.Drawing.Point(5, 29);
		this.labelResolution.Margin = new global::System.Windows.Forms.Padding(2, 0, 2, 0);
		this.labelResolution.Name = "labelResolution";
		this.labelResolution.Size = new global::System.Drawing.Size(63, 15);
		this.labelResolution.TabIndex = 1;
		this.labelResolution.Text = "Resolution";
		this.labelFrameLimiter.AutoSize = true;
		this.labelFrameLimiter.ForeColor = global::System.Drawing.Color.Black;
		this.labelFrameLimiter.Location = new global::System.Drawing.Point(5, 58);
		this.labelFrameLimiter.Margin = new global::System.Windows.Forms.Padding(2, 0, 2, 0);
		this.labelFrameLimiter.Name = "labelFrameLimiter";
		this.labelFrameLimiter.Size = new global::System.Drawing.Size(80, 15);
		this.labelFrameLimiter.TabIndex = 1;
		this.labelFrameLimiter.Text = "Frame Limiter";
		this.comboBoxFrameLimiter.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBoxFrameLimiter.FormattingEnabled = true;
		this.comboBoxFrameLimiter.Location = new global::System.Drawing.Point(100, 55);
		this.comboBoxFrameLimiter.Margin = new global::System.Windows.Forms.Padding(2, 3, 2, 3);
		this.comboBoxFrameLimiter.Name = "comboBoxFrameLimiter";
		this.comboBoxFrameLimiter.Size = new global::System.Drawing.Size(227, 21);
		this.comboBoxFrameLimiter.TabIndex = 0;
		this.comboBoxFrameLimiter.SelectedIndexChanged += new global::System.EventHandler(this.comboBoxFrameLimiter_SelectedIndexChanged);
		this.labelRenderer.AutoSize = true;
		this.labelRenderer.Location = new global::System.Drawing.Point(5, 87);
		this.labelRenderer.Name = "labelRenderer";
		this.labelRenderer.Size = new global::System.Drawing.Size(54, 15);
		this.labelRenderer.TabIndex = 4;
		this.labelRenderer.Text = "Renderer";
		this.checkBoxCompatibilityMode.AutoSize = true;
		this.checkBoxCompatibilityMode.Location = new global::System.Drawing.Point(100, 87);
		this.checkBoxCompatibilityMode.Name = "checkBoxCompatibilityMode";
		this.checkBoxCompatibilityMode.Size = new global::System.Drawing.Size(132, 19);
		this.checkBoxCompatibilityMode.TabIndex = 5;
		this.checkBoxCompatibilityMode.Text = "Compatibility Mode";
		this.checkBoxCompatibilityMode.UseVisualStyleBackColor = true;
		this.checkBoxCompatibilityMode.CheckedChanged += new global::System.EventHandler(this.checkBoxCompatibilityMode_CheckedChanged);
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoSizeMode = global::System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.BackColor = global::System.Drawing.SystemColors.Control;
		base.ClientSize = new global::System.Drawing.Size(361, 369);
		base.Controls.Add(this.groupBox2);
		base.Controls.Add(this.panel1);
		base.Controls.Add(this.groupBox1);
		this.Font = new global::System.Drawing.Font("Segoe UI", 9f);
		this.ForeColor = global::System.Drawing.Color.Black;
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Margin = new global::System.Windows.Forms.Padding(2, 3, 2, 3);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Configuration";
		base.Opacity = 1.0;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "nekiosu configuration";
		base.TopMost = true;
		base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.Configuration_FormClosing);
		this.groupBox2.ResumeLayout(false);
		this.groupBox2.PerformLayout();
		this.panel1.ResumeLayout(false);
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		base.ResumeLayout(false);
	}

	// Token: 0x04003042 RID: 12354
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x04003043 RID: 12355
	private global::System.Windows.Forms.Label labelFrameLimiter;

	// Token: 0x04003044 RID: 12356
	private global::System.Windows.Forms.ComboBox comboBoxFrameLimiter;

	// Token: 0x04003045 RID: 12357
	private global::System.Windows.Forms.CheckBox checkBoxFullScreen;

	// Token: 0x04003046 RID: 12358
	private global::System.Windows.Forms.Label labelResolution;

	// Token: 0x04003047 RID: 12359
	private global::System.Windows.Forms.GroupBox groupBox1;

	// Token: 0x04003048 RID: 12360
	private global::System.Windows.Forms.Panel panel1;

	// Token: 0x04003049 RID: 12361
	private global::System.Windows.Forms.Button buttonStartOsu;

	// Token: 0x0400304A RID: 12362
	private global::System.Windows.Forms.Button buttonResetSettings;

	// Token: 0x0400304B RID: 12363
	private global::System.Windows.Forms.GroupBox groupBox2;

	// Token: 0x0400304C RID: 12364
	private global::System.Windows.Forms.Label label3;

	// Token: 0x0400304D RID: 12365
	private global::System.Windows.Forms.ComboBox releaseStreams;

	// Token: 0x0400304E RID: 12366
	private global::System.Windows.Forms.Button buttonRepair;

	// Token: 0x0400304F RID: 12367
	private global::System.Windows.Forms.ComboBox comboBoxResolutions;

	// Token: 0x04003050 RID: 12368
	private global::System.Windows.Forms.CheckBox checkBoxCompatibilityMode;

	// Token: 0x04003051 RID: 12369
	private global::System.Windows.Forms.Label labelRenderer;
}
