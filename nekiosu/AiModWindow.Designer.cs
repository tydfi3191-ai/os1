// Token: 0x0200062F RID: 1583
public sealed partial class AiModWindow : global::GForm1
{
	// Token: 0x06002FF9 RID: 12281 RVA: 0x00024572 File Offset: 0x00022772
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x06002FFA RID: 12282 RVA: 0x001293DC File Offset: 0x001275DC
	private void InitializeComponent()
	{
		global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new global::System.Windows.Forms.DataGridViewCellStyle();
		global::System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new global::System.Windows.Forms.DataGridViewCellStyle();
		this.dataGridView1 = new global::System.Windows.Forms.DataGridView();
		this.pnlTop = new global::GClass1450();
		this.cb_ds = new global::System.Windows.Forms.CheckBox();
		this.panel2 = new global::System.Windows.Forms.Panel();
		this.tabControl1 = new global::System.Windows.Forms.TabControl();
		this.tabPage1 = new global::System.Windows.Forms.TabPage();
		this.tabPage2 = new global::System.Windows.Forms.TabPage();
		this.tabPage3 = new global::System.Windows.Forms.TabPage();
		this.tabPage4 = new global::System.Windows.Forms.TabPage();
		this.tabPage5 = new global::System.Windows.Forms.TabPage();
		this.tabPage6 = new global::System.Windows.Forms.TabPage();
		this.panel1 = new global::System.Windows.Forms.Panel();
		this.grpRight = new global::System.Windows.Forms.GroupBox();
		this.lblErrors = new global::System.Windows.Forms.Label();
		this.label3 = new global::System.Windows.Forms.Label();
		this.lblWarnings = new global::System.Windows.Forms.Label();
		this.label2 = new global::System.Windows.Forms.Label();
		this.lblDifficulty = new global::System.Windows.Forms.Label();
		this.label1 = new global::System.Windows.Forms.Label();
		this.pnlGlass = new global::GClass1443();
		this.monoErrors = new global::GClass398();
		this.monochromeLabel4 = new global::GClass398();
		this.monoWarnings = new global::GClass398();
		this.monochromeLabel3 = new global::GClass398();
		this.monoDifficulty = new global::GClass398();
		this.monochromeLabel1 = new global::GClass398();
		this.buttonRun = new global::System.Windows.Forms.Button();
		this.SeverityColumn = new global::System.Windows.Forms.DataGridViewImageColumn();
		this.Information = new global::System.Windows.Forms.DataGridViewTextBoxColumn();
		this.Time = new global::System.Windows.Forms.DataGridViewLinkColumn();
		((global::System.ComponentModel.ISupportInitialize)this.dataGridView1).BeginInit();
		this.pnlTop.SuspendLayout();
		this.panel2.SuspendLayout();
		this.tabControl1.SuspendLayout();
		this.panel1.SuspendLayout();
		this.grpRight.SuspendLayout();
		this.pnlGlass.SuspendLayout();
		base.SuspendLayout();
		this.dataGridView1.AllowUserToAddRows = false;
		this.dataGridView1.AllowUserToDeleteRows = false;
		this.dataGridView1.AllowUserToResizeColumns = false;
		this.dataGridView1.AllowUserToResizeRows = false;
		dataGridViewCellStyle.BackColor = global::System.Drawing.Color.WhiteSmoke;
		this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
		this.dataGridView1.AutoSizeColumnsMode = global::System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
		this.dataGridView1.AutoSizeRowsMode = global::System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
		this.dataGridView1.BackgroundColor = global::System.Drawing.SystemColors.ControlLightLight;
		this.dataGridView1.ColumnHeadersHeightSizeMode = global::System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
		this.dataGridView1.Columns.AddRange(new global::System.Windows.Forms.DataGridViewColumn[]
		{
			this.SeverityColumn,
			this.Information,
			this.Time
		});
		dataGridViewCellStyle2.Alignment = global::System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = global::System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new global::System.Drawing.Font("Microsoft YaHei UI", 9f);
		dataGridViewCellStyle2.ForeColor = global::System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = global::System.Drawing.Color.NavajoWhite;
		dataGridViewCellStyle2.SelectionForeColor = global::System.Drawing.Color.Black;
		dataGridViewCellStyle2.WrapMode = global::System.Windows.Forms.DataGridViewTriState.True;
		this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
		this.dataGridView1.Dock = global::System.Windows.Forms.DockStyle.Fill;
		this.dataGridView1.Location = new global::System.Drawing.Point(0, 103);
		this.dataGridView1.MultiSelect = false;
		this.dataGridView1.Name = "dataGridView1";
		this.dataGridView1.RowHeadersVisible = false;
		this.dataGridView1.RowHeadersWidthSizeMode = global::System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
		this.dataGridView1.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
		this.dataGridView1.SelectionMode = global::System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		this.dataGridView1.ShowCellErrors = false;
		this.dataGridView1.ShowEditingIcon = false;
		this.dataGridView1.ShowRowErrors = false;
		this.dataGridView1.Size = new global::System.Drawing.Size(424, 343);
		this.dataGridView1.TabIndex = 3;
		this.dataGridView1.SelectionChanged += new global::System.EventHandler(this.dataGridView1_SelectionChanged);
		this.pnlTop.method_0(false);
		this.pnlTop.Controls.Add(this.cb_ds);
		this.pnlTop.Controls.Add(this.panel2);
		this.pnlTop.Controls.Add(this.panel1);
		this.pnlTop.Controls.Add(this.buttonRun);
		this.pnlTop.Dock = global::System.Windows.Forms.DockStyle.Top;
		this.pnlTop.Location = new global::System.Drawing.Point(0, 0);
		this.pnlTop.Name = "pnlTop";
		this.pnlTop.Padding = new global::System.Windows.Forms.Padding(1);
		this.pnlTop.Size = new global::System.Drawing.Size(424, 103);
		this.pnlTop.TabIndex = 0;
		this.cb_ds.AutoSize = true;
		this.cb_ds.Location = new global::System.Drawing.Point(116, 13);
		this.cb_ds.Name = "cb_ds";
		this.cb_ds.Size = new global::System.Drawing.Size(145, 19);
		this.cb_ds.TabIndex = 13;
		this.cb_ds.Text = "Check distance snap";
		this.cb_ds.UseVisualStyleBackColor = true;
		this.cb_ds.CheckedChanged += delegate(object sender, global::System.EventArgs e)
		{
			this.gclass920_0.method_1(this.cb_ds.Checked);
			this.buttonRun_Click(null, null);
		};
		this.panel2.Controls.Add(this.tabControl1);
		this.panel2.Location = new global::System.Drawing.Point(2, 83);
		this.panel2.Name = "panel2";
		this.panel2.Size = new global::System.Drawing.Size(440, 31);
		this.panel2.TabIndex = 12;
		this.tabControl1.Controls.Add(this.tabPage1);
		this.tabControl1.Controls.Add(this.tabPage2);
		this.tabControl1.Controls.Add(this.tabPage3);
		this.tabControl1.Controls.Add(this.tabPage4);
		this.tabControl1.Controls.Add(this.tabPage5);
		this.tabControl1.Controls.Add(this.tabPage6);
		this.tabControl1.Dock = global::System.Windows.Forms.DockStyle.Fill;
		this.tabControl1.Font = new global::System.Drawing.Font("Segoe UI", 8f);
		this.tabControl1.Location = new global::System.Drawing.Point(0, 0);
		this.tabControl1.Name = "tabControl1";
		this.tabControl1.SelectedIndex = 0;
		this.tabControl1.Size = new global::System.Drawing.Size(440, 31);
		this.tabControl1.TabIndex = 10;
		this.tabControl1.SelectedIndexChanged += delegate(object sender, global::System.EventArgs e)
		{
			this.method_10(this.gclass920_0.dictionary_0[(global::GEnum131)this.tabControl1.SelectedIndex]);
		};
		this.tabPage1.Location = new global::System.Drawing.Point(4, 22);
		this.tabPage1.Name = "tabPage1";
		this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
		this.tabPage1.Size = new global::System.Drawing.Size(432, 5);
		this.tabPage1.TabIndex = 0;
		this.tabPage1.Text = "All";
		this.tabPage1.UseVisualStyleBackColor = true;
		this.tabPage2.Location = new global::System.Drawing.Point(4, 22);
		this.tabPage2.Name = "tabPage2";
		this.tabPage2.Padding = new global::System.Windows.Forms.Padding(3);
		this.tabPage2.Size = new global::System.Drawing.Size(432, 5);
		this.tabPage2.TabIndex = 1;
		this.tabPage2.Text = "Compose";
		this.tabPage2.UseVisualStyleBackColor = true;
		this.tabPage3.Location = new global::System.Drawing.Point(4, 22);
		this.tabPage3.Name = "tabPage3";
		this.tabPage3.Size = new global::System.Drawing.Size(432, 5);
		this.tabPage3.TabIndex = 2;
		this.tabPage3.Text = "Design";
		this.tabPage3.UseVisualStyleBackColor = true;
		this.tabPage4.Location = new global::System.Drawing.Point(4, 22);
		this.tabPage4.Name = "tabPage4";
		this.tabPage4.Size = new global::System.Drawing.Size(432, 5);
		this.tabPage4.TabIndex = 3;
		this.tabPage4.Text = "Timing";
		this.tabPage4.UseVisualStyleBackColor = true;
		this.tabPage5.Location = new global::System.Drawing.Point(4, 22);
		this.tabPage5.Name = "tabPage5";
		this.tabPage5.Size = new global::System.Drawing.Size(432, 5);
		this.tabPage5.TabIndex = 4;
		this.tabPage5.Text = "Meta";
		this.tabPage5.UseVisualStyleBackColor = true;
		this.tabPage6.Location = new global::System.Drawing.Point(4, 22);
		this.tabPage6.Name = "tabPage6";
		this.tabPage6.Padding = new global::System.Windows.Forms.Padding(3);
		this.tabPage6.Size = new global::System.Drawing.Size(432, 5);
		this.tabPage6.TabIndex = 5;
		this.tabPage6.Text = "Mapset";
		this.tabPage6.UseVisualStyleBackColor = true;
		this.panel1.Controls.Add(this.grpRight);
		this.panel1.Controls.Add(this.pnlGlass);
		this.panel1.Dock = global::System.Windows.Forms.DockStyle.Right;
		this.panel1.Location = new global::System.Drawing.Point(274, 1);
		this.panel1.Name = "panel1";
		this.panel1.Size = new global::System.Drawing.Size(149, 101);
		this.panel1.TabIndex = 11;
		this.grpRight.Controls.Add(this.lblErrors);
		this.grpRight.Controls.Add(this.label3);
		this.grpRight.Controls.Add(this.lblWarnings);
		this.grpRight.Controls.Add(this.label2);
		this.grpRight.Controls.Add(this.lblDifficulty);
		this.grpRight.Controls.Add(this.label1);
		this.grpRight.Location = new global::System.Drawing.Point(4, 6);
		this.grpRight.Name = "grpRight";
		this.grpRight.Size = new global::System.Drawing.Size(133, 69);
		this.grpRight.TabIndex = 1;
		this.grpRight.TabStop = false;
		this.lblErrors.AutoSize = true;
		this.lblErrors.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.lblErrors.ForeColor = global::System.Drawing.Color.FromArgb(136, 16, 16);
		this.lblErrors.Location = new global::System.Drawing.Point(63, 46);
		this.lblErrors.Name = "lblErrors";
		this.lblErrors.Size = new global::System.Drawing.Size(39, 13);
		this.lblErrors.TabIndex = 5;
		this.lblErrors.Text = "errors";
		this.label3.AutoSize = true;
		this.label3.Location = new global::System.Drawing.Point(2, 45);
		this.label3.Name = "label3";
		this.label3.Size = new global::System.Drawing.Size(46, 15);
		this.label3.TabIndex = 4;
		this.label3.Text = "Errors:";
		this.lblWarnings.AutoSize = true;
		this.lblWarnings.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.lblWarnings.ForeColor = global::System.Drawing.Color.FromArgb(120, 80, 16);
		this.lblWarnings.Location = new global::System.Drawing.Point(63, 31);
		this.lblWarnings.Name = "lblWarnings";
		this.lblWarnings.Size = new global::System.Drawing.Size(57, 13);
		this.lblWarnings.TabIndex = 3;
		this.lblWarnings.Text = "warnings";
		this.label2.AutoSize = true;
		this.label2.Location = new global::System.Drawing.Point(2, 30);
		this.label2.Name = "label2";
		this.label2.Size = new global::System.Drawing.Size(65, 15);
		this.label2.TabIndex = 2;
		this.label2.Text = "Warnings:";
		this.lblDifficulty.AutoSize = true;
		this.lblDifficulty.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.lblDifficulty.ForeColor = global::System.Drawing.Color.FromArgb(16, 112, 16);
		this.lblDifficulty.Location = new global::System.Drawing.Point(63, 16);
		this.lblDifficulty.Name = "lblDifficulty";
		this.lblDifficulty.Size = new global::System.Drawing.Size(55, 13);
		this.lblDifficulty.TabIndex = 1;
		this.lblDifficulty.Text = "difficulty";
		this.label1.AutoSize = true;
		this.label1.Location = new global::System.Drawing.Point(2, 15);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(59, 15);
		this.label1.TabIndex = 0;
		this.label1.Text = "Difficulty:";
		this.pnlGlass.BackColor = global::System.Drawing.Color.FromArgb(128, 255, 255, 255);
		this.pnlGlass.Controls.Add(this.monoErrors);
		this.pnlGlass.Controls.Add(this.monochromeLabel4);
		this.pnlGlass.Controls.Add(this.monoWarnings);
		this.pnlGlass.Controls.Add(this.monochromeLabel3);
		this.pnlGlass.Controls.Add(this.monoDifficulty);
		this.pnlGlass.Controls.Add(this.monochromeLabel1);
		this.pnlGlass.Location = new global::System.Drawing.Point(12, 0);
		this.pnlGlass.Name = "pnlGlass";
		this.pnlGlass.Size = new global::System.Drawing.Size(135, 65);
		this.pnlGlass.TabIndex = 0;
		this.pnlGlass.Visible = false;
		this.monoErrors.AutoSize = true;
		this.monoErrors.BackColor = global::System.Drawing.Color.Transparent;
		this.monoErrors.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.monoErrors.ForeColor = global::System.Drawing.Color.FromArgb(136, 16, 16);
		this.monoErrors.Location = new global::System.Drawing.Point(63, 41);
		this.monoErrors.Name = "monoErrors";
		this.monoErrors.Size = new global::System.Drawing.Size(39, 13);
		this.monoErrors.TabIndex = 5;
		this.monoErrors.Text = "errors";
		this.monochromeLabel4.AutoSize = true;
		this.monochromeLabel4.BackColor = global::System.Drawing.Color.Transparent;
		this.monochromeLabel4.Location = new global::System.Drawing.Point(3, 40);
		this.monochromeLabel4.Name = "monochromeLabel4";
		this.monochromeLabel4.Size = new global::System.Drawing.Size(46, 15);
		this.monochromeLabel4.TabIndex = 4;
		this.monochromeLabel4.Text = "Errors:";
		this.monoWarnings.AutoSize = true;
		this.monoWarnings.BackColor = global::System.Drawing.Color.Transparent;
		this.monoWarnings.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.monoWarnings.ForeColor = global::System.Drawing.Color.FromArgb(120, 80, 16);
		this.monoWarnings.Location = new global::System.Drawing.Point(63, 26);
		this.monoWarnings.Name = "monoWarnings";
		this.monoWarnings.Size = new global::System.Drawing.Size(57, 13);
		this.monoWarnings.TabIndex = 3;
		this.monoWarnings.Text = "warnings";
		this.monochromeLabel3.AutoSize = true;
		this.monochromeLabel3.BackColor = global::System.Drawing.Color.Transparent;
		this.monochromeLabel3.Location = new global::System.Drawing.Point(3, 25);
		this.monochromeLabel3.Name = "monochromeLabel3";
		this.monochromeLabel3.Size = new global::System.Drawing.Size(65, 15);
		this.monochromeLabel3.TabIndex = 2;
		this.monochromeLabel3.Text = "Warnings:";
		this.monoDifficulty.AutoSize = true;
		this.monoDifficulty.BackColor = global::System.Drawing.Color.Transparent;
		this.monoDifficulty.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.monoDifficulty.ForeColor = global::System.Drawing.Color.FromArgb(16, 112, 16);
		this.monoDifficulty.Location = new global::System.Drawing.Point(63, 11);
		this.monoDifficulty.Name = "monoDifficulty";
		this.monoDifficulty.Size = new global::System.Drawing.Size(55, 13);
		this.monoDifficulty.TabIndex = 1;
		this.monoDifficulty.Text = "difficulty";
		this.monochromeLabel1.AutoSize = true;
		this.monochromeLabel1.BackColor = global::System.Drawing.Color.Transparent;
		this.monochromeLabel1.Location = new global::System.Drawing.Point(3, 10);
		this.monochromeLabel1.Name = "monochromeLabel1";
		this.monochromeLabel1.Size = new global::System.Drawing.Size(59, 15);
		this.monochromeLabel1.TabIndex = 0;
		this.monochromeLabel1.Text = "Difficulty:";
		this.buttonRun.BackColor = global::System.Drawing.Color.Transparent;
		this.buttonRun.Location = new global::System.Drawing.Point(9, 29);
		this.buttonRun.Margin = new global::System.Windows.Forms.Padding(8);
		this.buttonRun.Name = "buttonRun";
		this.buttonRun.Size = new global::System.Drawing.Size(91, 43);
		this.buttonRun.TabIndex = 3;
		this.buttonRun.Text = "Refresh";
		this.buttonRun.UseVisualStyleBackColor = false;
		this.buttonRun.Click += new global::System.EventHandler(this.buttonRun_Click);
		this.SeverityColumn.FillWeight = 25.29443f;
		this.SeverityColumn.HeaderText = string.Empty;
		this.SeverityColumn.MinimumWidth = 14;
		this.SeverityColumn.Name = "SeverityColumn";
		this.Information.FillWeight = 251.94f;
		this.Information.HeaderText = "Information";
		this.Information.Name = "Information";
		this.Information.ReadOnly = true;
		this.Time.FillWeight = 78.6944f;
		this.Time.HeaderText = "Time";
		this.Time.Name = "Time";
		this.Time.ReadOnly = true;
		this.Time.SortMode = global::System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.ClientSize = new global::System.Drawing.Size(424, 446);
		base.Controls.Add(this.dataGridView1);
		base.Controls.Add(this.pnlTop);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.SizableToolWindow;
		base.KeyPreview = true;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		this.MinimumSize = new global::System.Drawing.Size(440, 320);
		base.Name = "AiModWindow";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "AiMod";
		base.KeyPress += delegate(object sender, global::System.Windows.Forms.KeyPressEventArgs e)
		{
			if (e.KeyChar == '\u001b')
			{
				e.Handled = true;
				this.method_8();
			}
		};
		((global::System.ComponentModel.ISupportInitialize)this.dataGridView1).EndInit();
		this.pnlTop.ResumeLayout(false);
		this.pnlTop.PerformLayout();
		this.panel2.ResumeLayout(false);
		this.tabControl1.ResumeLayout(false);
		this.panel1.ResumeLayout(false);
		this.grpRight.ResumeLayout(false);
		this.grpRight.PerformLayout();
		this.pnlGlass.ResumeLayout(false);
		this.pnlGlass.PerformLayout();
		base.ResumeLayout(false);
	}

	// Token: 0x04002277 RID: 8823
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x04002278 RID: 8824
	private global::System.Windows.Forms.DataGridView dataGridView1;

	// Token: 0x04002279 RID: 8825
	private global::System.Windows.Forms.Button buttonRun;

	// Token: 0x0400227A RID: 8826
	private global::System.Windows.Forms.TabControl tabControl1;

	// Token: 0x0400227B RID: 8827
	private global::System.Windows.Forms.TabPage tabPage1;

	// Token: 0x0400227C RID: 8828
	private global::System.Windows.Forms.TabPage tabPage2;

	// Token: 0x0400227D RID: 8829
	private global::System.Windows.Forms.TabPage tabPage3;

	// Token: 0x0400227E RID: 8830
	private global::System.Windows.Forms.TabPage tabPage4;

	// Token: 0x0400227F RID: 8831
	private global::System.Windows.Forms.TabPage tabPage5;

	// Token: 0x04002280 RID: 8832
	private global::GClass1450 pnlTop;

	// Token: 0x04002281 RID: 8833
	private global::System.Windows.Forms.Panel panel1;

	// Token: 0x04002282 RID: 8834
	private global::GClass1443 pnlGlass;

	// Token: 0x04002283 RID: 8835
	private global::GClass398 monoErrors;

	// Token: 0x04002284 RID: 8836
	private global::GClass398 monochromeLabel4;

	// Token: 0x04002285 RID: 8837
	private global::GClass398 monoWarnings;

	// Token: 0x04002286 RID: 8838
	private global::GClass398 monochromeLabel3;

	// Token: 0x04002287 RID: 8839
	private global::GClass398 monoDifficulty;

	// Token: 0x04002288 RID: 8840
	private global::GClass398 monochromeLabel1;

	// Token: 0x04002289 RID: 8841
	private global::System.Windows.Forms.GroupBox grpRight;

	// Token: 0x0400228A RID: 8842
	private global::System.Windows.Forms.Label lblErrors;

	// Token: 0x0400228B RID: 8843
	private global::System.Windows.Forms.Label label3;

	// Token: 0x0400228C RID: 8844
	private global::System.Windows.Forms.Label lblWarnings;

	// Token: 0x0400228D RID: 8845
	private global::System.Windows.Forms.Label label2;

	// Token: 0x0400228E RID: 8846
	private global::System.Windows.Forms.Label lblDifficulty;

	// Token: 0x0400228F RID: 8847
	private global::System.Windows.Forms.Label label1;

	// Token: 0x04002290 RID: 8848
	private global::System.Windows.Forms.Panel panel2;

	// Token: 0x04002291 RID: 8849
	private global::System.Windows.Forms.TabPage tabPage6;

	// Token: 0x04002292 RID: 8850
	private global::System.Windows.Forms.CheckBox cb_ds;

	// Token: 0x04002293 RID: 8851
	private global::System.Windows.Forms.DataGridViewImageColumn SeverityColumn;

	// Token: 0x04002294 RID: 8852
	private global::System.Windows.Forms.DataGridViewTextBoxColumn Information;

	// Token: 0x04002295 RID: 8853
	private global::System.Windows.Forms.DataGridViewLinkColumn Time;
}
