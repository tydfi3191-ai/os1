// Token: 0x02000645 RID: 1605
public sealed partial class TimingEntry : global::GForm1
{
	// Token: 0x060030F7 RID: 12535 RVA: 0x00024F98 File Offset: 0x00023198
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x060030F8 RID: 12536 RVA: 0x00139898 File Offset: 0x00137A98
	private void InitializeComponent()
	{
		this.icontainer_0 = new global::System.ComponentModel.Container();
		this.toolTip_0 = new global::System.Windows.Forms.ToolTip(this.icontainer_0);
		this.chkAdjustBookmarkAndPreview = new global::System.Windows.Forms.CheckBox();
		this.nudCustom = new global::System.Windows.Forms.NumericUpDown();
		this.buttonOk = new global::System.Windows.Forms.Button();
		this.btnCancel = new global::System.Windows.Forms.Button();
		this.tabsLeft = new global::System.Windows.Forms.TabControl();
		this.tabTiming = new global::System.Windows.Forms.TabPage();
		this.grpTimingSignature = new global::System.Windows.Forms.GroupBox();
		this.lblCustomSignature = new global::System.Windows.Forms.Label();
		this.udMetronome = new global::System.Windows.Forms.NumericUpDown();
		this.radCustomSignature = new global::System.Windows.Forms.RadioButton();
		this.radTimingQuad = new global::System.Windows.Forms.RadioButton();
		this.radTimingTriple = new global::System.Windows.Forms.RadioButton();
		this.grpTimingGeneral = new global::System.Windows.Forms.GroupBox();
		this.udTimingOffset = new global::System.Windows.Forms.NumericUpDown();
		this.udBpm = new global::System.Windows.Forms.NumericUpDown();
		this.btnTimingUseCurrent = new global::System.Windows.Forms.Button();
		this.lblTimingOffset = new global::System.Windows.Forms.Label();
		this.lblBpm = new global::System.Windows.Forms.Label();
		this.tabGameplay = new global::System.Windows.Forms.TabPage();
		this.grpDifficulty = new global::System.Windows.Forms.GroupBox();
		this.udSliderMultiplier = new global::System.Windows.Forms.NumericUpDown();
		this.radSliderCustom = new global::System.Windows.Forms.RadioButton();
		this.radSlider150 = new global::System.Windows.Forms.RadioButton();
		this.radSlider100 = new global::System.Windows.Forms.RadioButton();
		this.radSlider75 = new global::System.Windows.Forms.RadioButton();
		this.lblSliderMultiplier = new global::System.Windows.Forms.Label();
		this.grpGameplayGeneral = new global::System.Windows.Forms.GroupBox();
		this.udGameplayOffset = new global::System.Windows.Forms.NumericUpDown();
		this.btnGameplayUseCurrent = new global::System.Windows.Forms.Button();
		this.lblGameplayOffset = new global::System.Windows.Forms.Label();
		this.tabBulk = new global::System.Windows.Forms.TabPage();
		this.grpBulkDifficulty = new global::System.Windows.Forms.GroupBox();
		this.udBulkSliderMultiplier = new global::System.Windows.Forms.NumericUpDown();
		this.radBulkSliderCustom = new global::System.Windows.Forms.RadioButton();
		this.radBulkSlider150 = new global::System.Windows.Forms.RadioButton();
		this.radBulkSlider100 = new global::System.Windows.Forms.RadioButton();
		this.radBulkSlider75 = new global::System.Windows.Forms.RadioButton();
		this.grpBulkTimeSignature = new global::System.Windows.Forms.GroupBox();
		this.lblBulkCustomSignature = new global::System.Windows.Forms.Label();
		this.udBulkMetronome = new global::System.Windows.Forms.NumericUpDown();
		this.radBulkCustomSignature = new global::System.Windows.Forms.RadioButton();
		this.radBulkTimingQuad = new global::System.Windows.Forms.RadioButton();
		this.radBulkTimingTriple = new global::System.Windows.Forms.RadioButton();
		this.grpBulkGeneral = new global::System.Windows.Forms.GroupBox();
		this.udBulkMove = new global::System.Windows.Forms.NumericUpDown();
		this.btnBulkMove = new global::System.Windows.Forms.Button();
		this.lblBulkMove = new global::System.Windows.Forms.Label();
		this.tabAudio = new global::System.Windows.Forms.TabPage();
		this.grpVolume = new global::System.Windows.Forms.GroupBox();
		this.button4 = new global::System.Windows.Forms.Button();
		this.button3 = new global::System.Windows.Forms.Button();
		this.button2 = new global::System.Windows.Forms.Button();
		this.button1 = new global::System.Windows.Forms.Button();
		this.lblVolume = new global::System.Windows.Forms.Label();
		this.udVolume = new global::System.Windows.Forms.NumericUpDown();
		this.tbVolume = new global::System.Windows.Forms.TrackBar();
		this.grpSampleset = new global::System.Windows.Forms.GroupBox();
		this.panel2 = new global::System.Windows.Forms.Panel();
		this.listSampleset = new global::System.Windows.Forms.ListBox();
		this.linkLabel1 = new global::System.Windows.Forms.LinkLabel();
		this.radSamplesetCustom2 = new global::System.Windows.Forms.RadioButton();
		this.radSamplesetCustom1 = new global::System.Windows.Forms.RadioButton();
		this.radSamplesetDefault = new global::System.Windows.Forms.RadioButton();
		this.tabStyle = new global::System.Windows.Forms.TabPage();
		this.grpEffects = new global::System.Windows.Forms.GroupBox();
		this.panel3 = new global::System.Windows.Forms.Panel();
		this.labelOmitBarline = new global::System.Windows.Forms.Label();
		this.chkOmitBarline = new global::System.Windows.Forms.CheckBox();
		this.panel1 = new global::System.Windows.Forms.Panel();
		this.lblKiai = new global::System.Windows.Forms.Label();
		this.chkKiai = new global::System.Windows.Forms.CheckBox();
		this.tabsRight = new global::System.Windows.Forms.TabControl();
		this.tabAll = new global::System.Windows.Forms.TabPage();
		this.tabReds = new global::System.Windows.Forms.TabPage();
		this.tabGreens = new global::System.Windows.Forms.TabPage();
		this.pnlTimingPoints = new global::System.Windows.Forms.Panel();
		this.listTimingPoints = new global::GClass1444();
		this.columnHeader_0 = new global::System.Windows.Forms.ColumnHeader();
		this.columnHeader_1 = new global::System.Windows.Forms.ColumnHeader();
		this.columnHeader_2 = new global::System.Windows.Forms.ColumnHeader();
		this.columnHeader_3 = new global::System.Windows.Forms.ColumnHeader();
		this.columnHeader_4 = new global::System.Windows.Forms.ColumnHeader();
		this.columnHeader_5 = new global::System.Windows.Forms.ColumnHeader();
		this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.icontainer_0);
		this.addControlPointToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem2 = new global::System.Windows.Forms.ToolStripSeparator();
		this.cutToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
		this.copyToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
		this.pasteToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
		this.deleteToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
		this.toolStripMenuItem1 = new global::System.Windows.Forms.ToolStripSeparator();
		this.selectAllToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
		this.imageList_0 = new global::System.Windows.Forms.ImageList(this.icontainer_0);
		this.grpTimingScale = new global::System.Windows.Forms.GroupBox();
		this.udBeatSnap = new global::System.Windows.Forms.DomainUpDown();
		this.lblBeatSnap = new global::System.Windows.Forms.Label();
		this.chkResnapSliders = new global::System.Windows.Forms.CheckBox();
		this.chkSnapObjects = new global::System.Windows.Forms.CheckBox();
		this.chkScaleObjects = new global::System.Windows.Forms.CheckBox();
		this.chkInherit = new global::System.Windows.Forms.CheckBox();
		this.pnlToolStrip = new global::System.Windows.Forms.Panel();
		this.toolStrip1 = new global::System.Windows.Forms.ToolStrip();
		this.toolAdd = new global::System.Windows.Forms.ToolStripButton();
		this.toolRemove = new global::System.Windows.Forms.ToolStripButton();
		((global::System.ComponentModel.ISupportInitialize)this.nudCustom).BeginInit();
		this.tabsLeft.SuspendLayout();
		this.tabTiming.SuspendLayout();
		this.grpTimingSignature.SuspendLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udMetronome).BeginInit();
		this.grpTimingGeneral.SuspendLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udTimingOffset).BeginInit();
		((global::System.ComponentModel.ISupportInitialize)this.udBpm).BeginInit();
		this.tabGameplay.SuspendLayout();
		this.grpDifficulty.SuspendLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udSliderMultiplier).BeginInit();
		this.grpGameplayGeneral.SuspendLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udGameplayOffset).BeginInit();
		this.tabBulk.SuspendLayout();
		this.grpBulkDifficulty.SuspendLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udBulkSliderMultiplier).BeginInit();
		this.grpBulkTimeSignature.SuspendLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udBulkMetronome).BeginInit();
		this.grpBulkGeneral.SuspendLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udBulkMove).BeginInit();
		this.tabAudio.SuspendLayout();
		this.grpVolume.SuspendLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udVolume).BeginInit();
		((global::System.ComponentModel.ISupportInitialize)this.tbVolume).BeginInit();
		this.grpSampleset.SuspendLayout();
		this.panel2.SuspendLayout();
		this.tabStyle.SuspendLayout();
		this.grpEffects.SuspendLayout();
		this.panel3.SuspendLayout();
		this.panel1.SuspendLayout();
		this.tabsRight.SuspendLayout();
		this.pnlTimingPoints.SuspendLayout();
		this.contextMenuStrip1.SuspendLayout();
		this.grpTimingScale.SuspendLayout();
		this.pnlToolStrip.SuspendLayout();
		this.toolStrip1.SuspendLayout();
		base.SuspendLayout();
		this.toolTip_0.AutomaticDelay = 300;
		this.toolTip_0.AutoPopDelay = 10000;
		this.toolTip_0.InitialDelay = 300;
		this.toolTip_0.ReshowDelay = 60;
		this.chkAdjustBookmarkAndPreview.AutoSize = true;
		this.chkAdjustBookmarkAndPreview.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.chkAdjustBookmarkAndPreview.Location = new global::System.Drawing.Point(191, 43);
		this.chkAdjustBookmarkAndPreview.Name = "chkAdjustBookmarkAndPreview";
		this.chkAdjustBookmarkAndPreview.Size = new global::System.Drawing.Size(228, 20);
		this.chkAdjustBookmarkAndPreview.TabIndex = 5;
		this.chkAdjustBookmarkAndPreview.Text = "Adjust bookmarks and audio preview";
		this.toolTip_0.SetToolTip(this.chkAdjustBookmarkAndPreview, "Will be adjusted based on the offset change of the first control point only.");
		this.chkAdjustBookmarkAndPreview.UseVisualStyleBackColor = true;
		this.nudCustom.Location = new global::System.Drawing.Point(133, 64);
		global::System.Windows.Forms.NumericUpDown numericUpDown = this.nudCustom;
		int[] array = new int[4];
		array[0] = 2;
		numericUpDown.Minimum = new decimal(array);
		this.nudCustom.Name = "nudCustom";
		this.nudCustom.Size = new global::System.Drawing.Size(54, 20);
		this.nudCustom.TabIndex = 6;
		this.toolTip_0.SetToolTip(this.nudCustom, "Custom sample set number");
		global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.nudCustom;
		int[] array2 = new int[4];
		array2[0] = 2;
		numericUpDown2.Value = new decimal(array2);
		this.nudCustom.ValueChanged += new global::System.EventHandler(this.nudCustom_ValueChanged);
		this.buttonOk.DialogResult = global::System.Windows.Forms.DialogResult.OK;
		this.buttonOk.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.buttonOk.Location = new global::System.Drawing.Point(4, 383);
		this.buttonOk.Name = "buttonOk";
		this.buttonOk.Size = new global::System.Drawing.Size(397, 35);
		this.buttonOk.TabIndex = 2;
		this.buttonOk.Text = "OK";
		this.buttonOk.UseVisualStyleBackColor = true;
		this.buttonOk.Click += new global::System.EventHandler(this.buttonOk_Click);
		this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.OK;
		this.btnCancel.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.btnCancel.Location = new global::System.Drawing.Point(407, 383);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new global::System.Drawing.Size(171, 35);
		this.btnCancel.TabIndex = 9;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
		this.tabsLeft.Controls.Add(this.tabTiming);
		this.tabsLeft.Controls.Add(this.tabGameplay);
		this.tabsLeft.Controls.Add(this.tabBulk);
		this.tabsLeft.Controls.Add(this.tabAudio);
		this.tabsLeft.Controls.Add(this.tabStyle);
		this.tabsLeft.Location = new global::System.Drawing.Point(4, 4);
		this.tabsLeft.Name = "tabsLeft";
		this.tabsLeft.SelectedIndex = 0;
		this.tabsLeft.Size = new global::System.Drawing.Size(238, 297);
		this.tabsLeft.TabIndex = 10;
		this.tabTiming.Controls.Add(this.grpTimingSignature);
		this.tabTiming.Controls.Add(this.grpTimingGeneral);
		this.tabTiming.Location = new global::System.Drawing.Point(4, 22);
		this.tabTiming.Name = "tabTiming";
		this.tabTiming.Padding = new global::System.Windows.Forms.Padding(3);
		this.tabTiming.Size = new global::System.Drawing.Size(230, 271);
		this.tabTiming.TabIndex = 0;
		this.tabTiming.Text = "Timing";
		this.grpTimingSignature.Controls.Add(this.lblCustomSignature);
		this.grpTimingSignature.Controls.Add(this.udMetronome);
		this.grpTimingSignature.Controls.Add(this.radCustomSignature);
		this.grpTimingSignature.Controls.Add(this.radTimingQuad);
		this.grpTimingSignature.Controls.Add(this.radTimingTriple);
		this.grpTimingSignature.Location = new global::System.Drawing.Point(6, 141);
		this.grpTimingSignature.Name = "grpTimingSignature";
		this.grpTimingSignature.Size = new global::System.Drawing.Size(218, 124);
		this.grpTimingSignature.TabIndex = 1;
		this.grpTimingSignature.TabStop = false;
		this.grpTimingSignature.Text = "Time Signature (metronome)";
		this.lblCustomSignature.AutoSize = true;
		this.lblCustomSignature.Location = new global::System.Drawing.Point(123, 75);
		this.lblCustomSignature.Name = "lblCustomSignature";
		this.lblCustomSignature.Size = new global::System.Drawing.Size(21, 15);
		this.lblCustomSignature.TabIndex = 4;
		this.lblCustomSignature.Text = "/ 4";
		this.udMetronome.Location = new global::System.Drawing.Point(73, 73);
		global::System.Windows.Forms.NumericUpDown numericUpDown3 = this.udMetronome;
		int[] array3 = new int[4];
		array3[0] = 8;
		numericUpDown3.Maximum = new decimal(array3);
		global::System.Windows.Forms.NumericUpDown numericUpDown4 = this.udMetronome;
		int[] array4 = new int[4];
		array4[0] = 5;
		numericUpDown4.Minimum = new decimal(array4);
		this.udMetronome.Name = "udMetronome";
		this.udMetronome.Size = new global::System.Drawing.Size(44, 20);
		this.udMetronome.TabIndex = 3;
		global::System.Windows.Forms.NumericUpDown numericUpDown5 = this.udMetronome;
		int[] array5 = new int[4];
		array5[0] = 5;
		numericUpDown5.Value = new decimal(array5);
		this.udMetronome.ValueChanged += new global::System.EventHandler(this.udMetronome_ValueChanged);
		this.radCustomSignature.AutoSize = true;
		this.radCustomSignature.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radCustomSignature.Location = new global::System.Drawing.Point(9, 73);
		this.radCustomSignature.Name = "radCustomSignature";
		this.radCustomSignature.Size = new global::System.Drawing.Size(64, 20);
		this.radCustomSignature.TabIndex = 2;
		this.radCustomSignature.TabStop = true;
		this.radCustomSignature.Text = "Other:";
		this.radCustomSignature.UseVisualStyleBackColor = true;
		this.radCustomSignature.CheckedChanged += new global::System.EventHandler(this.radCustomSignature_CheckedChanged);
		this.radTimingQuad.AutoSize = true;
		this.radTimingQuad.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radTimingQuad.Location = new global::System.Drawing.Point(9, 52);
		this.radTimingQuad.Name = "radTimingQuad";
		this.radTimingQuad.Size = new global::System.Drawing.Size(114, 20);
		this.radTimingQuad.TabIndex = 1;
		this.radTimingQuad.TabStop = true;
		this.radTimingQuad.Text = "4 / 4 (common)";
		this.radTimingQuad.UseVisualStyleBackColor = true;
		this.radTimingQuad.CheckedChanged += delegate(object sender, global::System.EventArgs e)
		{
			if (!this.bool_1 && this.radTimingQuad.Checked)
			{
				this.radTimingTriple.Checked = false;
				this.radCustomSignature.Checked = false;
				this.udMetronome.Enabled = false;
				this.udMetronome.Value = 5m;
				this.method_12((global::GEnum226)4);
				this.method_14();
			}
		};
		this.radTimingTriple.AutoSize = true;
		this.radTimingTriple.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radTimingTriple.Location = new global::System.Drawing.Point(9, 31);
		this.radTimingTriple.Name = "radTimingTriple";
		this.radTimingTriple.Size = new global::System.Drawing.Size(92, 20);
		this.radTimingTriple.TabIndex = 0;
		this.radTimingTriple.TabStop = true;
		this.radTimingTriple.Text = "3 / 4 (waltz)";
		this.radTimingTriple.UseVisualStyleBackColor = true;
		this.radTimingTriple.CheckedChanged += new global::System.EventHandler(this.radTimingTriple_CheckedChanged);
		this.grpTimingGeneral.Controls.Add(this.udTimingOffset);
		this.grpTimingGeneral.Controls.Add(this.udBpm);
		this.grpTimingGeneral.Controls.Add(this.btnTimingUseCurrent);
		this.grpTimingGeneral.Controls.Add(this.lblTimingOffset);
		this.grpTimingGeneral.Controls.Add(this.lblBpm);
		this.grpTimingGeneral.Location = new global::System.Drawing.Point(6, 6);
		this.grpTimingGeneral.Name = "grpTimingGeneral";
		this.grpTimingGeneral.Size = new global::System.Drawing.Size(218, 129);
		this.grpTimingGeneral.TabIndex = 0;
		this.grpTimingGeneral.TabStop = false;
		this.grpTimingGeneral.Text = "General";
		this.udTimingOffset.Location = new global::System.Drawing.Point(65, 47);
		global::System.Windows.Forms.NumericUpDown numericUpDown6 = this.udTimingOffset;
		int[] array6 = new int[4];
		array6[0] = 100000000;
		numericUpDown6.Maximum = new decimal(array6);
		this.udTimingOffset.Minimum = new decimal(new int[]
		{
			100000000,
			0,
			0,
			int.MinValue
		});
		this.udTimingOffset.Name = "udTimingOffset";
		this.udTimingOffset.Size = new global::System.Drawing.Size(147, 20);
		this.udTimingOffset.TabIndex = 6;
		this.udTimingOffset.ValueChanged += new global::System.EventHandler(this.udTimingOffset_ValueChanged);
		this.udBpm.DecimalPlaces = 3;
		this.udBpm.Location = new global::System.Drawing.Point(65, 17);
		global::System.Windows.Forms.NumericUpDown numericUpDown7 = this.udBpm;
		int[] array7 = new int[4];
		array7[0] = 10000;
		numericUpDown7.Maximum = new decimal(array7);
		global::System.Windows.Forms.NumericUpDown numericUpDown8 = this.udBpm;
		int[] array8 = new int[4];
		array8[0] = 15;
		numericUpDown8.Minimum = new decimal(array8);
		this.udBpm.Name = "udBpm";
		this.udBpm.Size = new global::System.Drawing.Size(147, 20);
		this.udBpm.TabIndex = 5;
		global::System.Windows.Forms.NumericUpDown numericUpDown9 = this.udBpm;
		int[] array9 = new int[4];
		array9[0] = 15;
		numericUpDown9.Value = new decimal(array9);
		this.udBpm.ValueChanged += new global::System.EventHandler(this.udBpm_ValueChanged);
		this.btnTimingUseCurrent.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.btnTimingUseCurrent.Location = new global::System.Drawing.Point(6, 81);
		this.btnTimingUseCurrent.Name = "btnTimingUseCurrent";
		this.btnTimingUseCurrent.Size = new global::System.Drawing.Size(206, 42);
		this.btnTimingUseCurrent.TabIndex = 4;
		this.btnTimingUseCurrent.Text = "Use Current Time";
		this.btnTimingUseCurrent.UseVisualStyleBackColor = true;
		this.btnTimingUseCurrent.Click += new global::System.EventHandler(this.btnTimingUseCurrent_Click);
		this.lblTimingOffset.AutoSize = true;
		this.lblTimingOffset.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Bold);
		this.lblTimingOffset.Location = new global::System.Drawing.Point(6, 49);
		this.lblTimingOffset.Name = "lblTimingOffset";
		this.lblTimingOffset.Size = new global::System.Drawing.Size(43, 15);
		this.lblTimingOffset.TabIndex = 1;
		this.lblTimingOffset.Text = "Offset";
		this.lblBpm.AutoSize = true;
		this.lblBpm.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Bold);
		this.lblBpm.Location = new global::System.Drawing.Point(6, 19);
		this.lblBpm.Name = "lblBpm";
		this.lblBpm.Size = new global::System.Drawing.Size(33, 15);
		this.lblBpm.TabIndex = 0;
		this.lblBpm.Text = "BPM";
		this.tabGameplay.Controls.Add(this.grpDifficulty);
		this.tabGameplay.Controls.Add(this.grpGameplayGeneral);
		this.tabGameplay.Location = new global::System.Drawing.Point(4, 22);
		this.tabGameplay.Name = "tabGameplay";
		this.tabGameplay.Padding = new global::System.Windows.Forms.Padding(3);
		this.tabGameplay.Size = new global::System.Drawing.Size(230, 271);
		this.tabGameplay.TabIndex = 1;
		this.tabGameplay.Text = "Timing";
		this.grpDifficulty.Controls.Add(this.udSliderMultiplier);
		this.grpDifficulty.Controls.Add(this.radSliderCustom);
		this.grpDifficulty.Controls.Add(this.radSlider150);
		this.grpDifficulty.Controls.Add(this.radSlider100);
		this.grpDifficulty.Controls.Add(this.radSlider75);
		this.grpDifficulty.Controls.Add(this.lblSliderMultiplier);
		this.grpDifficulty.Location = new global::System.Drawing.Point(6, 141);
		this.grpDifficulty.Name = "grpDifficulty";
		this.grpDifficulty.Size = new global::System.Drawing.Size(218, 124);
		this.grpDifficulty.TabIndex = 3;
		this.grpDifficulty.TabStop = false;
		this.grpDifficulty.Text = "Difficulty";
		this.udSliderMultiplier.DecimalPlaces = 2;
		this.udSliderMultiplier.Increment = new decimal(new int[]
		{
			1,
			0,
			0,
			65536
		});
		this.udSliderMultiplier.Location = new global::System.Drawing.Point(91, 62);
		global::System.Windows.Forms.NumericUpDown numericUpDown10 = this.udSliderMultiplier;
		int[] array10 = new int[4];
		array10[0] = 2;
		numericUpDown10.Maximum = new decimal(array10);
		this.udSliderMultiplier.Minimum = new decimal(new int[]
		{
			5,
			0,
			0,
			65536
		});
		this.udSliderMultiplier.Name = "udSliderMultiplier";
		this.udSliderMultiplier.Size = new global::System.Drawing.Size(61, 20);
		this.udSliderMultiplier.TabIndex = 5;
		global::System.Windows.Forms.NumericUpDown numericUpDown11 = this.udSliderMultiplier;
		int[] array11 = new int[4];
		array11[0] = 1;
		numericUpDown11.Value = new decimal(array11);
		this.udSliderMultiplier.ValueChanged += new global::System.EventHandler(this.udSliderMultiplier_ValueChanged);
		this.radSliderCustom.AutoSize = true;
		this.radSliderCustom.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radSliderCustom.Location = new global::System.Drawing.Point(9, 63);
		this.radSliderCustom.Name = "radSliderCustom";
		this.radSliderCustom.Size = new global::System.Drawing.Size(76, 20);
		this.radSliderCustom.TabIndex = 4;
		this.radSliderCustom.TabStop = true;
		this.radSliderCustom.Text = "Custom:";
		this.radSliderCustom.UseVisualStyleBackColor = true;
		this.radSliderCustom.CheckedChanged += new global::System.EventHandler(this.radSliderCustom_CheckedChanged);
		this.radSlider150.AutoSize = true;
		this.radSlider150.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radSlider150.Location = new global::System.Drawing.Point(135, 37);
		this.radSlider150.Name = "radSlider150";
		this.radSlider150.Size = new global::System.Drawing.Size(51, 20);
		this.radSlider150.TabIndex = 3;
		this.radSlider150.TabStop = true;
		this.radSlider150.Text = "1.5x";
		this.radSlider150.UseVisualStyleBackColor = true;
		this.radSlider150.CheckedChanged += delegate(object sender, global::System.EventArgs e)
		{
			if (!this.bool_1 && this.radSlider150.Checked)
			{
				this.radSlider75.Checked = false;
				this.radSlider100.Checked = false;
				this.radSliderCustom.Checked = false;
				this.udSliderMultiplier.Enabled = false;
				this.bool_1 = true;
				this.udSliderMultiplier.Value = 1.5m;
				this.bool_1 = false;
				this.gclass572_0.gclass902_0.method_12((global::GEnum141)18, (global::GEnum140)0);
				this.gclass572_0.gclass902_0.method_22(this.gclass1539_1, false);
				this.gclass1539_1.double_0 = -66.6666666666667;
				this.method_14();
			}
		};
		this.radSlider100.AutoSize = true;
		this.radSlider100.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radSlider100.Location = new global::System.Drawing.Point(72, 37);
		this.radSlider100.Name = "radSlider100";
		this.radSlider100.Size = new global::System.Drawing.Size(51, 20);
		this.radSlider100.TabIndex = 2;
		this.radSlider100.TabStop = true;
		this.radSlider100.Text = "1.0x";
		this.radSlider100.UseVisualStyleBackColor = true;
		this.radSlider100.CheckedChanged += delegate(object sender, global::System.EventArgs e)
		{
			if (!this.bool_1 && this.radSlider100.Checked)
			{
				this.radSlider75.Checked = false;
				this.radSlider150.Checked = false;
				this.radSliderCustom.Checked = false;
				this.udSliderMultiplier.Enabled = false;
				this.bool_1 = true;
				this.udSliderMultiplier.Value = 1.0m;
				this.bool_1 = false;
				this.gclass572_0.gclass902_0.method_12((global::GEnum141)18, (global::GEnum140)0);
				this.gclass572_0.gclass902_0.method_22(this.gclass1539_1, false);
				this.gclass1539_1.double_0 = -100.0;
				this.method_14();
			}
		};
		this.radSlider75.AutoSize = true;
		this.radSlider75.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radSlider75.Location = new global::System.Drawing.Point(9, 37);
		this.radSlider75.Name = "radSlider75";
		this.radSlider75.Size = new global::System.Drawing.Size(57, 20);
		this.radSlider75.TabIndex = 1;
		this.radSlider75.TabStop = true;
		this.radSlider75.Text = "0.75x";
		this.radSlider75.UseVisualStyleBackColor = true;
		this.radSlider75.CheckedChanged += delegate(object sender, global::System.EventArgs e)
		{
			if (!this.bool_1 && this.radSlider75.Checked)
			{
				this.radSlider100.Checked = false;
				this.radSlider150.Checked = false;
				this.radSliderCustom.Checked = false;
				this.udSliderMultiplier.Enabled = false;
				this.bool_1 = true;
				this.udSliderMultiplier.Value = 0.750000000000002m;
				this.bool_1 = false;
				this.gclass572_0.gclass902_0.method_12((global::GEnum141)18, (global::GEnum140)0);
				this.gclass572_0.gclass902_0.method_22(this.gclass1539_1, false);
				this.gclass1539_1.double_0 = -133.333333333333;
				this.method_14();
			}
		};
		this.lblSliderMultiplier.AutoSize = true;
		this.lblSliderMultiplier.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Bold);
		this.lblSliderMultiplier.Location = new global::System.Drawing.Point(6, 19);
		this.lblSliderMultiplier.Name = "lblSliderMultiplier";
		this.lblSliderMultiplier.Size = new global::System.Drawing.Size(146, 15);
		this.lblSliderMultiplier.TabIndex = 0;
		this.lblSliderMultiplier.Text = "Slider velocity multiplier:";
		this.grpGameplayGeneral.Controls.Add(this.udGameplayOffset);
		this.grpGameplayGeneral.Controls.Add(this.btnGameplayUseCurrent);
		this.grpGameplayGeneral.Controls.Add(this.lblGameplayOffset);
		this.grpGameplayGeneral.Location = new global::System.Drawing.Point(6, 6);
		this.grpGameplayGeneral.Name = "grpGameplayGeneral";
		this.grpGameplayGeneral.Size = new global::System.Drawing.Size(218, 129);
		this.grpGameplayGeneral.TabIndex = 2;
		this.grpGameplayGeneral.TabStop = false;
		this.grpGameplayGeneral.Text = "General";
		this.udGameplayOffset.Location = new global::System.Drawing.Point(65, 34);
		global::System.Windows.Forms.NumericUpDown numericUpDown12 = this.udGameplayOffset;
		int[] array12 = new int[4];
		array12[0] = 100000000;
		numericUpDown12.Maximum = new decimal(array12);
		this.udGameplayOffset.Minimum = new decimal(new int[]
		{
			100,
			0,
			0,
			int.MinValue
		});
		this.udGameplayOffset.Name = "udGameplayOffset";
		this.udGameplayOffset.Size = new global::System.Drawing.Size(147, 20);
		this.udGameplayOffset.TabIndex = 7;
		this.udGameplayOffset.ValueChanged += new global::System.EventHandler(this.udGameplayOffset_ValueChanged);
		this.btnGameplayUseCurrent.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.btnGameplayUseCurrent.Location = new global::System.Drawing.Point(6, 81);
		this.btnGameplayUseCurrent.Name = "btnGameplayUseCurrent";
		this.btnGameplayUseCurrent.Size = new global::System.Drawing.Size(206, 42);
		this.btnGameplayUseCurrent.TabIndex = 4;
		this.btnGameplayUseCurrent.Text = "Use Current Time";
		this.btnGameplayUseCurrent.UseVisualStyleBackColor = true;
		this.btnGameplayUseCurrent.Click += new global::System.EventHandler(this.btnGameplayUseCurrent_Click);
		this.lblGameplayOffset.AutoSize = true;
		this.lblGameplayOffset.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Bold);
		this.lblGameplayOffset.Location = new global::System.Drawing.Point(6, 36);
		this.lblGameplayOffset.Name = "lblGameplayOffset";
		this.lblGameplayOffset.Size = new global::System.Drawing.Size(43, 15);
		this.lblGameplayOffset.TabIndex = 1;
		this.lblGameplayOffset.Text = "Offset";
		this.tabBulk.Controls.Add(this.grpBulkDifficulty);
		this.tabBulk.Controls.Add(this.grpBulkTimeSignature);
		this.tabBulk.Controls.Add(this.grpBulkGeneral);
		this.tabBulk.Location = new global::System.Drawing.Point(4, 22);
		this.tabBulk.Name = "tabBulk";
		this.tabBulk.Size = new global::System.Drawing.Size(230, 271);
		this.tabBulk.TabIndex = 4;
		this.tabBulk.Text = "Timing";
		this.grpBulkDifficulty.Controls.Add(this.udBulkSliderMultiplier);
		this.grpBulkDifficulty.Controls.Add(this.radBulkSliderCustom);
		this.grpBulkDifficulty.Controls.Add(this.radBulkSlider150);
		this.grpBulkDifficulty.Controls.Add(this.radBulkSlider100);
		this.grpBulkDifficulty.Controls.Add(this.radBulkSlider75);
		this.grpBulkDifficulty.Location = new global::System.Drawing.Point(6, 186);
		this.grpBulkDifficulty.Name = "grpBulkDifficulty";
		this.grpBulkDifficulty.Size = new global::System.Drawing.Size(218, 77);
		this.grpBulkDifficulty.TabIndex = 4;
		this.grpBulkDifficulty.TabStop = false;
		this.grpBulkDifficulty.Text = "Slider velocity multiplier";
		this.udBulkSliderMultiplier.DecimalPlaces = 2;
		this.udBulkSliderMultiplier.Increment = new decimal(new int[]
		{
			1,
			0,
			0,
			65536
		});
		this.udBulkSliderMultiplier.Location = new global::System.Drawing.Point(91, 47);
		global::System.Windows.Forms.NumericUpDown numericUpDown13 = this.udBulkSliderMultiplier;
		int[] array13 = new int[4];
		array13[0] = 2;
		numericUpDown13.Maximum = new decimal(array13);
		this.udBulkSliderMultiplier.Minimum = new decimal(new int[]
		{
			5,
			0,
			0,
			65536
		});
		this.udBulkSliderMultiplier.Name = "udBulkSliderMultiplier";
		this.udBulkSliderMultiplier.Size = new global::System.Drawing.Size(61, 20);
		this.udBulkSliderMultiplier.TabIndex = 5;
		global::System.Windows.Forms.NumericUpDown numericUpDown14 = this.udBulkSliderMultiplier;
		int[] array14 = new int[4];
		array14[0] = 1;
		numericUpDown14.Value = new decimal(array14);
		this.udBulkSliderMultiplier.ValueChanged += new global::System.EventHandler(this.udBulkSliderMultiplier_ValueChanged);
		this.radBulkSliderCustom.AutoSize = true;
		this.radBulkSliderCustom.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radBulkSliderCustom.Location = new global::System.Drawing.Point(9, 48);
		this.radBulkSliderCustom.Name = "radBulkSliderCustom";
		this.radBulkSliderCustom.Size = new global::System.Drawing.Size(76, 20);
		this.radBulkSliderCustom.TabIndex = 4;
		this.radBulkSliderCustom.TabStop = true;
		this.radBulkSliderCustom.Text = "Custom:";
		this.radBulkSliderCustom.UseVisualStyleBackColor = true;
		this.radBulkSliderCustom.CheckedChanged += new global::System.EventHandler(this.radBulkSliderCustom_CheckedChanged);
		this.radBulkSlider150.AutoSize = true;
		this.radBulkSlider150.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radBulkSlider150.Location = new global::System.Drawing.Point(135, 22);
		this.radBulkSlider150.Name = "radBulkSlider150";
		this.radBulkSlider150.Size = new global::System.Drawing.Size(51, 20);
		this.radBulkSlider150.TabIndex = 3;
		this.radBulkSlider150.TabStop = true;
		this.radBulkSlider150.Text = "1.5x";
		this.radBulkSlider150.UseVisualStyleBackColor = true;
		this.radBulkSlider150.CheckedChanged += delegate(object sender, global::System.EventArgs e)
		{
			if (!this.bool_1 && this.radBulkSlider150.Checked)
			{
				this.radBulkSlider75.Checked = false;
				this.radBulkSlider100.Checked = false;
				this.radBulkSliderCustom.Checked = false;
				this.udBulkSliderMultiplier.Enabled = false;
				this.bool_1 = true;
				this.udBulkSliderMultiplier.Value = 1.5m;
				this.bool_1 = false;
				this.gclass572_0.gclass902_0.method_12((global::GEnum141)18, (global::GEnum140)0);
				foreach (global::GClass1539 gclass in this.list_2)
				{
					if (!gclass.method_0())
					{
						this.gclass572_0.gclass902_0.method_22(gclass, false);
						gclass.double_0 = -66.6666666666667;
					}
				}
				this.method_14();
			}
		};
		this.radBulkSlider100.AutoSize = true;
		this.radBulkSlider100.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radBulkSlider100.Location = new global::System.Drawing.Point(72, 22);
		this.radBulkSlider100.Name = "radBulkSlider100";
		this.radBulkSlider100.Size = new global::System.Drawing.Size(51, 20);
		this.radBulkSlider100.TabIndex = 2;
		this.radBulkSlider100.TabStop = true;
		this.radBulkSlider100.Text = "1.0x";
		this.radBulkSlider100.UseVisualStyleBackColor = true;
		this.radBulkSlider100.CheckedChanged += new global::System.EventHandler(this.radBulkSlider100_CheckedChanged);
		this.radBulkSlider75.AutoSize = true;
		this.radBulkSlider75.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radBulkSlider75.Location = new global::System.Drawing.Point(9, 22);
		this.radBulkSlider75.Name = "radBulkSlider75";
		this.radBulkSlider75.Size = new global::System.Drawing.Size(57, 20);
		this.radBulkSlider75.TabIndex = 1;
		this.radBulkSlider75.TabStop = true;
		this.radBulkSlider75.Text = "0.75x";
		this.radBulkSlider75.UseVisualStyleBackColor = true;
		this.radBulkSlider75.CheckedChanged += delegate(object sender, global::System.EventArgs e)
		{
			if (!this.bool_1 && this.radBulkSlider75.Checked)
			{
				this.radBulkSlider100.Checked = false;
				this.radBulkSlider150.Checked = false;
				this.radBulkSliderCustom.Checked = false;
				this.udBulkSliderMultiplier.Enabled = false;
				this.bool_1 = true;
				this.udBulkSliderMultiplier.Value = 0.750000000000002m;
				this.bool_1 = false;
				this.gclass572_0.gclass902_0.method_12((global::GEnum141)18, (global::GEnum140)0);
				foreach (global::GClass1539 gclass in this.list_2)
				{
					if (!gclass.method_0())
					{
						this.gclass572_0.gclass902_0.method_22(gclass, false);
						gclass.double_0 = -133.333333333333;
					}
				}
				this.method_14();
			}
		};
		this.grpBulkTimeSignature.Controls.Add(this.lblBulkCustomSignature);
		this.grpBulkTimeSignature.Controls.Add(this.udBulkMetronome);
		this.grpBulkTimeSignature.Controls.Add(this.radBulkCustomSignature);
		this.grpBulkTimeSignature.Controls.Add(this.radBulkTimingQuad);
		this.grpBulkTimeSignature.Controls.Add(this.radBulkTimingTriple);
		this.grpBulkTimeSignature.Location = new global::System.Drawing.Point(6, 83);
		this.grpBulkTimeSignature.Name = "grpBulkTimeSignature";
		this.grpBulkTimeSignature.Size = new global::System.Drawing.Size(218, 97);
		this.grpBulkTimeSignature.TabIndex = 2;
		this.grpBulkTimeSignature.TabStop = false;
		this.grpBulkTimeSignature.Text = "Time Signature (metronome)";
		this.lblBulkCustomSignature.AutoSize = true;
		this.lblBulkCustomSignature.Location = new global::System.Drawing.Point(123, 66);
		this.lblBulkCustomSignature.Name = "lblBulkCustomSignature";
		this.lblBulkCustomSignature.Size = new global::System.Drawing.Size(21, 15);
		this.lblBulkCustomSignature.TabIndex = 4;
		this.lblBulkCustomSignature.Text = "/ 4";
		this.udBulkMetronome.Location = new global::System.Drawing.Point(73, 64);
		global::System.Windows.Forms.NumericUpDown numericUpDown15 = this.udBulkMetronome;
		int[] array15 = new int[4];
		array15[0] = 7;
		numericUpDown15.Maximum = new decimal(array15);
		global::System.Windows.Forms.NumericUpDown numericUpDown16 = this.udBulkMetronome;
		int[] array16 = new int[4];
		array16[0] = 5;
		numericUpDown16.Minimum = new decimal(array16);
		this.udBulkMetronome.Name = "udBulkMetronome";
		this.udBulkMetronome.Size = new global::System.Drawing.Size(44, 20);
		this.udBulkMetronome.TabIndex = 3;
		global::System.Windows.Forms.NumericUpDown numericUpDown17 = this.udBulkMetronome;
		int[] array17 = new int[4];
		array17[0] = 5;
		numericUpDown17.Value = new decimal(array17);
		this.udBulkMetronome.ValueChanged += new global::System.EventHandler(this.udBulkMetronome_ValueChanged);
		this.radBulkCustomSignature.AutoSize = true;
		this.radBulkCustomSignature.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radBulkCustomSignature.Location = new global::System.Drawing.Point(9, 64);
		this.radBulkCustomSignature.Name = "radBulkCustomSignature";
		this.radBulkCustomSignature.Size = new global::System.Drawing.Size(64, 20);
		this.radBulkCustomSignature.TabIndex = 2;
		this.radBulkCustomSignature.TabStop = true;
		this.radBulkCustomSignature.Text = "Other:";
		this.radBulkCustomSignature.UseVisualStyleBackColor = true;
		this.radBulkCustomSignature.CheckedChanged += new global::System.EventHandler(this.radBulkCustomSignature_CheckedChanged);
		this.radBulkTimingQuad.AutoSize = true;
		this.radBulkTimingQuad.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radBulkTimingQuad.Location = new global::System.Drawing.Point(9, 43);
		this.radBulkTimingQuad.Name = "radBulkTimingQuad";
		this.radBulkTimingQuad.Size = new global::System.Drawing.Size(114, 20);
		this.radBulkTimingQuad.TabIndex = 1;
		this.radBulkTimingQuad.TabStop = true;
		this.radBulkTimingQuad.Text = "4 / 4 (common)";
		this.radBulkTimingQuad.UseVisualStyleBackColor = true;
		this.radBulkTimingQuad.CheckedChanged += new global::System.EventHandler(this.radBulkTimingQuad_CheckedChanged);
		this.radBulkTimingTriple.AutoSize = true;
		this.radBulkTimingTriple.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radBulkTimingTriple.Location = new global::System.Drawing.Point(9, 22);
		this.radBulkTimingTriple.Name = "radBulkTimingTriple";
		this.radBulkTimingTriple.Size = new global::System.Drawing.Size(92, 20);
		this.radBulkTimingTriple.TabIndex = 0;
		this.radBulkTimingTriple.TabStop = true;
		this.radBulkTimingTriple.Text = "3 / 4 (waltz)";
		this.radBulkTimingTriple.UseVisualStyleBackColor = true;
		this.radBulkTimingTriple.CheckedChanged += delegate(object sender, global::System.EventArgs e)
		{
			if (!this.bool_1 && this.radBulkTimingTriple.Checked)
			{
				this.radBulkTimingQuad.Checked = false;
				this.radBulkCustomSignature.Checked = false;
				this.udBulkMetronome.Enabled = false;
				this.bool_1 = true;
				this.udBulkMetronome.Value = 5m;
				this.bool_1 = false;
				this.method_12((global::GEnum226)3);
				this.method_14();
			}
		};
		this.grpBulkGeneral.Controls.Add(this.udBulkMove);
		this.grpBulkGeneral.Controls.Add(this.btnBulkMove);
		this.grpBulkGeneral.Controls.Add(this.lblBulkMove);
		this.grpBulkGeneral.Location = new global::System.Drawing.Point(6, 6);
		this.grpBulkGeneral.Name = "grpBulkGeneral";
		this.grpBulkGeneral.Size = new global::System.Drawing.Size(218, 71);
		this.grpBulkGeneral.TabIndex = 0;
		this.grpBulkGeneral.TabStop = false;
		this.grpBulkGeneral.Text = "General";
		this.udBulkMove.Location = new global::System.Drawing.Point(9, 39);
		global::System.Windows.Forms.NumericUpDown numericUpDown18 = this.udBulkMove;
		int[] array18 = new int[4];
		array18[0] = 300000;
		numericUpDown18.Maximum = new decimal(array18);
		this.udBulkMove.Minimum = new decimal(new int[]
		{
			300000,
			0,
			0,
			int.MinValue
		});
		this.udBulkMove.Name = "udBulkMove";
		this.udBulkMove.Size = new global::System.Drawing.Size(120, 20);
		this.udBulkMove.TabIndex = 3;
		this.udBulkMove.Enter += new global::System.EventHandler(this.udBulkMove_Enter);
		this.udBulkMove.Leave += delegate(object sender, global::System.EventArgs e)
		{
			base.AcceptButton = this.buttonOk;
		};
		this.btnBulkMove.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.btnBulkMove.Location = new global::System.Drawing.Point(137, 37);
		this.btnBulkMove.Name = "btnBulkMove";
		this.btnBulkMove.Size = new global::System.Drawing.Size(75, 23);
		this.btnBulkMove.TabIndex = 2;
		this.btnBulkMove.Text = "Move";
		this.btnBulkMove.UseVisualStyleBackColor = true;
		this.btnBulkMove.Click += new global::System.EventHandler(this.btnBulkMove_Click);
		this.lblBulkMove.AutoSize = true;
		this.lblBulkMove.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Bold);
		this.lblBulkMove.Location = new global::System.Drawing.Point(6, 19);
		this.lblBulkMove.Name = "lblBulkMove";
		this.lblBulkMove.Size = new global::System.Drawing.Size(150, 15);
		this.lblBulkMove.TabIndex = 0;
		this.lblBulkMove.Text = "Move selected offsets by:";
		this.tabAudio.Controls.Add(this.grpVolume);
		this.tabAudio.Controls.Add(this.grpSampleset);
		this.tabAudio.Location = new global::System.Drawing.Point(4, 22);
		this.tabAudio.Name = "tabAudio";
		this.tabAudio.Size = new global::System.Drawing.Size(230, 271);
		this.tabAudio.TabIndex = 2;
		this.tabAudio.Text = "Audio";
		this.grpVolume.Controls.Add(this.button4);
		this.grpVolume.Controls.Add(this.button3);
		this.grpVolume.Controls.Add(this.button2);
		this.grpVolume.Controls.Add(this.button1);
		this.grpVolume.Controls.Add(this.lblVolume);
		this.grpVolume.Controls.Add(this.udVolume);
		this.grpVolume.Controls.Add(this.tbVolume);
		this.grpVolume.Location = new global::System.Drawing.Point(6, 143);
		this.grpVolume.Name = "grpVolume";
		this.grpVolume.Size = new global::System.Drawing.Size(218, 123);
		this.grpVolume.TabIndex = 4;
		this.grpVolume.TabStop = false;
		this.grpVolume.Text = "Volume";
		this.button4.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.button4.Location = new global::System.Drawing.Point(114, 89);
		this.button4.Name = "button4";
		this.button4.Size = new global::System.Drawing.Size(96, 25);
		this.button4.TabIndex = 7;
		this.button4.Text = "Clap";
		this.button4.UseVisualStyleBackColor = true;
		this.button4.Click += new global::System.EventHandler(this.button4_Click);
		this.button3.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.button3.Location = new global::System.Drawing.Point(114, 58);
		this.button3.Name = "button3";
		this.button3.Size = new global::System.Drawing.Size(96, 25);
		this.button3.TabIndex = 6;
		this.button3.Text = "Finish";
		this.button3.UseVisualStyleBackColor = true;
		this.button3.Click += new global::System.EventHandler(this.button3_Click);
		this.button2.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.button2.Location = new global::System.Drawing.Point(9, 89);
		this.button2.Name = "button2";
		this.button2.Size = new global::System.Drawing.Size(96, 25);
		this.button2.TabIndex = 5;
		this.button2.Text = "Whistle";
		this.button2.UseVisualStyleBackColor = true;
		this.button2.Click += new global::System.EventHandler(this.button2_Click);
		this.button1.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.button1.Location = new global::System.Drawing.Point(9, 58);
		this.button1.Name = "button1";
		this.button1.Size = new global::System.Drawing.Size(96, 25);
		this.button1.TabIndex = 4;
		this.button1.Text = "Hit";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new global::System.EventHandler(this.button1_Click);
		this.lblVolume.AutoSize = true;
		this.lblVolume.Location = new global::System.Drawing.Point(199, 27);
		this.lblVolume.Name = "lblVolume";
		this.lblVolume.Size = new global::System.Drawing.Size(17, 15);
		this.lblVolume.TabIndex = 2;
		this.lblVolume.Text = "%";
		this.udVolume.Location = new global::System.Drawing.Point(156, 23);
		this.udVolume.Name = "udVolume";
		this.udVolume.Size = new global::System.Drawing.Size(43, 20);
		this.udVolume.TabIndex = 1;
		this.udVolume.ValueChanged += delegate(object sender, global::System.EventArgs e)
		{
			if (!this.bool_1)
			{
				this.bool_1 = true;
				this.udVolume.Value = global::System.Math.Min(100m, global::System.Math.Max(5m, this.udVolume.Value));
				this.tbVolume.Value = (int)this.udVolume.Value;
				this.bool_1 = false;
				this.gclass572_0.gclass902_0.method_12((global::GEnum141)19, (global::GEnum140)0);
				this.gclass572_0.gclass902_0.method_23<global::GClass1539>(this.list_2, false);
				foreach (global::GClass1539 gclass in this.list_2)
				{
					gclass.int_0 = (int)this.udVolume.Value;
				}
				this.method_14();
			}
		};
		this.tbVolume.LargeChange = 10;
		this.tbVolume.Location = new global::System.Drawing.Point(2, 20);
		this.tbVolume.Maximum = 100;
		this.tbVolume.Minimum = 5;
		this.tbVolume.Name = "tbVolume";
		this.tbVolume.Size = new global::System.Drawing.Size(147, 45);
		this.tbVolume.TabIndex = 0;
		this.tbVolume.TickFrequency = 5;
		this.tbVolume.Value = 5;
		this.tbVolume.ValueChanged += new global::System.EventHandler(this.tbVolume_ValueChanged);
		this.grpSampleset.Controls.Add(this.nudCustom);
		this.grpSampleset.Controls.Add(this.panel2);
		this.grpSampleset.Controls.Add(this.linkLabel1);
		this.grpSampleset.Controls.Add(this.radSamplesetCustom2);
		this.grpSampleset.Controls.Add(this.radSamplesetCustom1);
		this.grpSampleset.Controls.Add(this.radSamplesetDefault);
		this.grpSampleset.Location = new global::System.Drawing.Point(6, 6);
		this.grpSampleset.Name = "grpSampleset";
		this.grpSampleset.Size = new global::System.Drawing.Size(218, 117);
		this.grpSampleset.TabIndex = 3;
		this.grpSampleset.TabStop = false;
		this.grpSampleset.Text = "Sampleset";
		this.panel2.Controls.Add(this.listSampleset);
		this.panel2.Location = new global::System.Drawing.Point(8, 22);
		this.panel2.Name = "panel2";
		this.panel2.Size = new global::System.Drawing.Size(103, 62);
		this.panel2.TabIndex = 5;
		this.listSampleset.Dock = global::System.Windows.Forms.DockStyle.Fill;
		this.listSampleset.FormattingEnabled = true;
		this.listSampleset.Items.AddRange(new object[]
		{
			"Normal",
			"Soft",
			"Drum"
		});
		this.listSampleset.Location = new global::System.Drawing.Point(0, 0);
		this.listSampleset.Name = "listSampleset";
		this.listSampleset.Size = new global::System.Drawing.Size(103, 62);
		this.listSampleset.TabIndex = 3;
		this.listSampleset.SelectedIndexChanged += delegate(object sender, global::System.EventArgs e)
		{
			if (!this.bool_1 && this.listSampleset.SelectedItem != null)
			{
				global::GEnum225 genum225_ = (global::GEnum225)global::System.Enum.Parse(typeof(global::GEnum225), this.listSampleset.SelectedItem.ToString());
				this.gclass572_0.gclass902_0.method_12((global::GEnum141)3, (global::GEnum140)0);
				this.gclass572_0.gclass902_0.method_23<global::GClass1539>(this.list_2, false);
				foreach (global::GClass1539 gclass in this.list_2)
				{
					gclass.genum225_0 = genum225_;
				}
				this.method_14();
			}
		};
		this.linkLabel1.ActiveLinkColor = global::System.Drawing.SystemColors.Highlight;
		this.linkLabel1.AutoSize = true;
		this.linkLabel1.LinkColor = global::System.Drawing.SystemColors.HotTrack;
		this.linkLabel1.Location = new global::System.Drawing.Point(6, 93);
		this.linkLabel1.Name = "linkLabel1";
		this.linkLabel1.Size = new global::System.Drawing.Size(204, 15);
		this.linkLabel1.TabIndex = 4;
		this.linkLabel1.TabStop = true;
		this.linkLabel1.Text = "How to add custom sample overrides";
		this.linkLabel1.LinkClicked += delegate(object sender, global::System.Windows.Forms.LinkLabelLinkClickedEventArgs e)
		{
			global::GClass1187.smethod_52(global::GClass1285.smethod_20());
		};
		this.radSamplesetCustom2.AutoSize = true;
		this.radSamplesetCustom2.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radSamplesetCustom2.Location = new global::System.Drawing.Point(117, 64);
		this.radSamplesetCustom2.Name = "radSamplesetCustom2";
		this.radSamplesetCustom2.Size = new global::System.Drawing.Size(34, 20);
		this.radSamplesetCustom2.TabIndex = 2;
		this.radSamplesetCustom2.TabStop = true;
		this.radSamplesetCustom2.Text = " ";
		this.radSamplesetCustom2.UseVisualStyleBackColor = true;
		this.radSamplesetCustom2.CheckedChanged += delegate(object sender, global::System.EventArgs e)
		{
			if (!this.bool_1)
			{
				if (this.radSamplesetCustom2.Checked)
				{
					this.nudCustom.Enabled = true;
					this.radSamplesetDefault.Checked = false;
					this.radSamplesetCustom1.Checked = false;
					this.gclass572_0.gclass902_0.method_12((global::GEnum141)22, (global::GEnum140)0);
					this.gclass572_0.gclass902_0.method_23<global::GClass1539>(this.list_2, false);
					foreach (global::GClass1539 gclass in this.list_2)
					{
						gclass.genum224_0 = (global::GEnum224)((int)this.nudCustom.Value);
					}
					this.method_14();
					return;
				}
				this.nudCustom.Enabled = false;
			}
		};
		this.radSamplesetCustom1.AutoSize = true;
		this.radSamplesetCustom1.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radSamplesetCustom1.Location = new global::System.Drawing.Point(117, 43);
		this.radSamplesetCustom1.Name = "radSamplesetCustom1";
		this.radSamplesetCustom1.Size = new global::System.Drawing.Size(82, 20);
		this.radSamplesetCustom1.TabIndex = 1;
		this.radSamplesetCustom1.TabStop = true;
		this.radSamplesetCustom1.Text = "Custom 1";
		this.radSamplesetCustom1.UseVisualStyleBackColor = true;
		this.radSamplesetCustom1.CheckedChanged += new global::System.EventHandler(this.radSamplesetCustom1_CheckedChanged);
		this.radSamplesetDefault.AutoSize = true;
		this.radSamplesetDefault.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radSamplesetDefault.Location = new global::System.Drawing.Point(117, 22);
		this.radSamplesetDefault.Name = "radSamplesetDefault";
		this.radSamplesetDefault.Size = new global::System.Drawing.Size(69, 20);
		this.radSamplesetDefault.TabIndex = 0;
		this.radSamplesetDefault.TabStop = true;
		this.radSamplesetDefault.Text = "Default";
		this.radSamplesetDefault.UseVisualStyleBackColor = true;
		this.radSamplesetDefault.CheckedChanged += new global::System.EventHandler(this.radSamplesetDefault_CheckedChanged);
		this.tabStyle.Controls.Add(this.grpEffects);
		this.tabStyle.Location = new global::System.Drawing.Point(4, 22);
		this.tabStyle.Name = "tabStyle";
		this.tabStyle.Size = new global::System.Drawing.Size(230, 271);
		this.tabStyle.TabIndex = 3;
		this.tabStyle.Text = "Style";
		this.grpEffects.Controls.Add(this.panel3);
		this.grpEffects.Controls.Add(this.chkOmitBarline);
		this.grpEffects.Controls.Add(this.panel1);
		this.grpEffects.Controls.Add(this.chkKiai);
		this.grpEffects.Location = new global::System.Drawing.Point(6, 6);
		this.grpEffects.Name = "grpEffects";
		this.grpEffects.Size = new global::System.Drawing.Size(218, 222);
		this.grpEffects.TabIndex = 0;
		this.grpEffects.TabStop = false;
		this.grpEffects.Text = "Effects";
		this.panel3.Controls.Add(this.labelOmitBarline);
		this.panel3.Location = new global::System.Drawing.Point(6, 162);
		this.panel3.Name = "panel3";
		this.panel3.Size = new global::System.Drawing.Size(206, 49);
		this.panel3.TabIndex = 4;
		this.labelOmitBarline.Dock = global::System.Windows.Forms.DockStyle.Fill;
		this.labelOmitBarline.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.labelOmitBarline.Location = new global::System.Drawing.Point(0, 0);
		this.labelOmitBarline.Name = "labelOmitBarline";
		this.labelOmitBarline.Size = new global::System.Drawing.Size(206, 49);
		this.labelOmitBarline.TabIndex = 0;
		this.labelOmitBarline.Text = "Use this to remove the first bar line from this section in Taiko and Mania modes.";
		this.chkOmitBarline.AutoSize = true;
		this.chkOmitBarline.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.chkOmitBarline.Location = new global::System.Drawing.Point(9, 135);
		this.chkOmitBarline.Name = "chkOmitBarline";
		this.chkOmitBarline.Size = new global::System.Drawing.Size(124, 20);
		this.chkOmitBarline.TabIndex = 3;
		this.chkOmitBarline.Text = "Omit first bar line";
		this.chkOmitBarline.UseVisualStyleBackColor = true;
		this.chkOmitBarline.CheckedChanged += delegate(object sender, global::System.EventArgs e)
		{
			if (!this.bool_1)
			{
				this.gclass572_0.gclass902_0.method_12((global::GEnum141)23, (global::GEnum140)0);
				foreach (global::GClass1539 gclass in this.list_2)
				{
					if (gclass.method_0())
					{
						this.gclass572_0.gclass902_0.method_22(gclass, false);
						if (this.chkOmitBarline.Checked)
						{
							gclass.genum227_0 |= (global::GEnum227)8;
						}
						else
						{
							gclass.genum227_0 &= (global::GEnum227)-9;
						}
					}
				}
				this.chkOmitBarline.ThreeState = false;
				this.method_14();
			}
		};
		this.panel1.Controls.Add(this.lblKiai);
		this.panel1.Location = new global::System.Drawing.Point(6, 48);
		this.panel1.Name = "panel1";
		this.panel1.Size = new global::System.Drawing.Size(206, 83);
		this.panel1.TabIndex = 2;
		this.lblKiai.Dock = global::System.Windows.Forms.DockStyle.Fill;
		this.lblKiai.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.lblKiai.Location = new global::System.Drawing.Point(0, 0);
		this.lblKiai.Name = "lblKiai";
		this.lblKiai.Size = new global::System.Drawing.Size(206, 83);
		this.lblKiai.TabIndex = 1;
		this.lblKiai.Text = "Fountains, flying stars, flashing beats. This is what you could call the \"epic chorus\" mode in osu!. It will emphasize a particular part of a song. Please don't overuse it.";
		this.chkKiai.AutoSize = true;
		this.chkKiai.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.chkKiai.Location = new global::System.Drawing.Point(9, 22);
		this.chkKiai.Name = "chkKiai";
		this.chkKiai.Size = new global::System.Drawing.Size(85, 20);
		this.chkKiai.TabIndex = 0;
		this.chkKiai.Text = "Kiai Mode";
		this.chkKiai.UseVisualStyleBackColor = true;
		this.chkKiai.CheckedChanged += delegate(object sender, global::System.EventArgs e)
		{
			if (!this.bool_1)
			{
				bool flag = true;
				this.gclass572_0.gclass902_0.method_12((global::GEnum141)20, (global::GEnum140)0);
				foreach (global::GClass1539 gclass in this.list_2)
				{
					if (flag && this.method_23(gclass))
					{
						gclass.method_3(false);
						flag = false;
					}
					else
					{
						flag = false;
						if (gclass.method_2() != this.chkKiai.Checked)
						{
							this.gclass572_0.gclass902_0.method_22(gclass, false);
							gclass.method_3(this.chkKiai.Checked);
						}
					}
				}
				this.chkKiai.ThreeState = false;
				this.method_14();
			}
		};
		this.tabsRight.Controls.Add(this.tabAll);
		this.tabsRight.Controls.Add(this.tabReds);
		this.tabsRight.Controls.Add(this.tabGreens);
		this.tabsRight.Location = new global::System.Drawing.Point(248, 4);
		this.tabsRight.Name = "tabsRight";
		this.tabsRight.SelectedIndex = 0;
		this.tabsRight.Size = new global::System.Drawing.Size(330, 272);
		this.tabsRight.TabIndex = 11;
		this.tabsRight.SelectedIndexChanged += delegate(object sender, global::System.EventArgs e)
		{
			switch (this.tabsRight.SelectedIndex)
			{
			case 0:
				this.method_22(true, true);
				break;
			case 1:
				this.method_22(true, false);
				break;
			case 2:
				this.method_22(false, true);
				break;
			}
			global::GForm1.smethod_1(this.listTimingPoints);
			this.method_19(0);
			this.method_15(false);
			if (this.listTimingPoints.Items.Count > 0)
			{
				this.listTimingPoints.SelectedIndices.Add(0);
			}
			this.method_30();
			global::GForm1.smethod_2(this.listTimingPoints);
			this.method_24(true);
			this.tabsRight.Focus();
		};
		this.tabAll.BackColor = global::System.Drawing.Color.Transparent;
		this.tabAll.Location = new global::System.Drawing.Point(4, 22);
		this.tabAll.Name = "tabAll";
		this.tabAll.Padding = new global::System.Windows.Forms.Padding(3);
		this.tabAll.Size = new global::System.Drawing.Size(322, 246);
		this.tabAll.TabIndex = 0;
		this.tabAll.Text = "All";
		this.tabAll.UseVisualStyleBackColor = true;
		this.tabReds.BackColor = global::System.Drawing.Color.Transparent;
		this.tabReds.Location = new global::System.Drawing.Point(4, 22);
		this.tabReds.Name = "tabReds";
		this.tabReds.Padding = new global::System.Windows.Forms.Padding(3);
		this.tabReds.Size = new global::System.Drawing.Size(322, 246);
		this.tabReds.TabIndex = 1;
		this.tabReds.Text = "Timing Points";
		this.tabReds.UseVisualStyleBackColor = true;
		this.tabGreens.BackColor = global::System.Drawing.Color.Transparent;
		this.tabGreens.Location = new global::System.Drawing.Point(4, 22);
		this.tabGreens.Name = "tabGreens";
		this.tabGreens.Size = new global::System.Drawing.Size(322, 246);
		this.tabGreens.TabIndex = 2;
		this.tabGreens.Text = "Inherited Points";
		this.tabGreens.UseVisualStyleBackColor = true;
		this.pnlTimingPoints.BackColor = global::System.Drawing.Color.Transparent;
		this.pnlTimingPoints.Controls.Add(this.listTimingPoints);
		this.pnlTimingPoints.Location = new global::System.Drawing.Point(251, 28);
		this.pnlTimingPoints.Name = "pnlTimingPoints";
		this.pnlTimingPoints.Size = new global::System.Drawing.Size(323, 245);
		this.pnlTimingPoints.TabIndex = 12;
		this.listTimingPoints.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
		this.listTimingPoints.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[]
		{
			this.columnHeader_0,
			this.columnHeader_1,
			this.columnHeader_2,
			this.columnHeader_3,
			this.columnHeader_4,
			this.columnHeader_5
		});
		this.listTimingPoints.ContextMenuStrip = this.contextMenuStrip1;
		this.listTimingPoints.Dock = global::System.Windows.Forms.DockStyle.Fill;
		this.listTimingPoints.FullRowSelect = true;
		this.listTimingPoints.HeaderStyle = global::System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this.listTimingPoints.HideSelection = false;
		this.listTimingPoints.Location = new global::System.Drawing.Point(0, 0);
		this.listTimingPoints.Name = "listTimingPoints";
		this.listTimingPoints.Size = new global::System.Drawing.Size(323, 245);
		this.listTimingPoints.SmallImageList = this.imageList_0;
		this.listTimingPoints.TabIndex = 0;
		this.listTimingPoints.UseCompatibleStateImageBehavior = false;
		this.listTimingPoints.View = global::System.Windows.Forms.View.Details;
		this.listTimingPoints.ItemActivate += new global::System.EventHandler(this.listTimingPoints_ItemActivate);
		this.listTimingPoints.SelectedIndexChanged += new global::System.EventHandler(this.listTimingPoints_SelectedIndexChanged);
		this.listTimingPoints.Click += new global::System.EventHandler(this.listTimingPoints_Click);
		this.listTimingPoints.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.listTimingPoints_KeyDown);
		this.listTimingPoints.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.listTimingPoints_KeyUp);
		this.listTimingPoints.Leave += new global::System.EventHandler(this.listTimingPoints_Leave);
		this.listTimingPoints.MouseUp += delegate(object sender, global::System.Windows.Forms.MouseEventArgs e)
		{
			if (this.bool_4)
			{
				this.method_24(true);
			}
		};
		this.columnHeader_0.Text = "Offset";
		this.columnHeader_0.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Right;
		this.columnHeader_0.Width = 81;
		this.columnHeader_1.Text = "BPM";
		this.columnHeader_1.Width = 58;
		this.columnHeader_2.Text = "Meter";
		this.columnHeader_2.Width = 44;
		this.columnHeader_3.Text = "Sample";
		this.columnHeader_3.Width = 51;
		this.columnHeader_4.Text = "Vol.";
		this.columnHeader_4.Width = 45;
		this.columnHeader_5.Text = "Ki";
		this.columnHeader_5.Width = 25;
		this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
		{
			this.addControlPointToolStripMenuItem,
			this.toolStripMenuItem2,
			this.cutToolStripMenuItem,
			this.copyToolStripMenuItem,
			this.pasteToolStripMenuItem,
			this.deleteToolStripMenuItem,
			this.toolStripMenuItem1,
			this.selectAllToolStripMenuItem
		});
		this.contextMenuStrip1.Name = "contextMenuStrip1";
		this.contextMenuStrip1.Size = new global::System.Drawing.Size(171, 148);
		this.contextMenuStrip1.Opening += new global::System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
		this.addControlPointToolStripMenuItem.Name = "addControlPointToolStripMenuItem";
		this.addControlPointToolStripMenuItem.Size = new global::System.Drawing.Size(170, 22);
		this.addControlPointToolStripMenuItem.Text = "A&dd Control Point";
		this.addControlPointToolStripMenuItem.Click += new global::System.EventHandler(this.addControlPointToolStripMenuItem_Click);
		this.toolStripMenuItem2.Name = "toolStripMenuItem2";
		this.toolStripMenuItem2.Size = new global::System.Drawing.Size(167, 6);
		this.cutToolStripMenuItem.Name = "cutToolStripMenuItem";
		this.cutToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+X";
		this.cutToolStripMenuItem.Size = new global::System.Drawing.Size(170, 22);
		this.cutToolStripMenuItem.Text = "Cu&t";
		this.cutToolStripMenuItem.Click += new global::System.EventHandler(this.cutToolStripMenuItem_Click);
		this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
		this.copyToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+C";
		this.copyToolStripMenuItem.Size = new global::System.Drawing.Size(170, 22);
		this.copyToolStripMenuItem.Text = "&Copy";
		this.copyToolStripMenuItem.Click += new global::System.EventHandler(this.copyToolStripMenuItem_Click);
		this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
		this.pasteToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+V";
		this.pasteToolStripMenuItem.Size = new global::System.Drawing.Size(170, 22);
		this.pasteToolStripMenuItem.Text = "&Paste";
		this.pasteToolStripMenuItem.Click += delegate(object sender, global::System.EventArgs e)
		{
			this.method_11();
		};
		this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
		this.deleteToolStripMenuItem.ShortcutKeyDisplayString = "Del";
		this.deleteToolStripMenuItem.Size = new global::System.Drawing.Size(170, 22);
		this.deleteToolStripMenuItem.Text = "De&lete";
		this.deleteToolStripMenuItem.Click += new global::System.EventHandler(this.deleteToolStripMenuItem_Click);
		this.toolStripMenuItem1.Name = "toolStripMenuItem1";
		this.toolStripMenuItem1.Size = new global::System.Drawing.Size(167, 6);
		this.selectAllToolStripMenuItem.Name = "selectAllToolStripMenuItem";
		this.selectAllToolStripMenuItem.ShortcutKeyDisplayString = "Ctrl+A";
		this.selectAllToolStripMenuItem.Size = new global::System.Drawing.Size(170, 22);
		this.selectAllToolStripMenuItem.Text = "Select &All";
		this.selectAllToolStripMenuItem.Click += new global::System.EventHandler(this.selectAllToolStripMenuItem_Click);
		this.imageList_0.ColorDepth = global::System.Windows.Forms.ColorDepth.Depth24Bit;
		this.imageList_0.ImageSize = new global::System.Drawing.Size(16, 16);
		this.imageList_0.TransparentColor = global::System.Drawing.Color.Transparent;
		this.grpTimingScale.Controls.Add(this.chkAdjustBookmarkAndPreview);
		this.grpTimingScale.Controls.Add(this.udBeatSnap);
		this.grpTimingScale.Controls.Add(this.lblBeatSnap);
		this.grpTimingScale.Controls.Add(this.chkResnapSliders);
		this.grpTimingScale.Controls.Add(this.chkSnapObjects);
		this.grpTimingScale.Controls.Add(this.chkScaleObjects);
		this.grpTimingScale.Location = new global::System.Drawing.Point(4, 303);
		this.grpTimingScale.Name = "grpTimingScale";
		this.grpTimingScale.Size = new global::System.Drawing.Size(574, 74);
		this.grpTimingScale.TabIndex = 12;
		this.grpTimingScale.TabStop = false;
		this.grpTimingScale.Text = "When applying timing changes...";
		this.udBeatSnap.Items.Add("1/1");
		this.udBeatSnap.Items.Add("1/2");
		this.udBeatSnap.Items.Add("1/3");
		this.udBeatSnap.Items.Add("1/4");
		this.udBeatSnap.Items.Add("1/5");
		this.udBeatSnap.Items.Add("1/6");
		this.udBeatSnap.Items.Add("1/7");
		this.udBeatSnap.Items.Add("1/8");
		this.udBeatSnap.Items.Add("1/9");
		this.udBeatSnap.Items.Add("1/12");
		this.udBeatSnap.Items.Add("1/24");
		this.udBeatSnap.Location = new global::System.Drawing.Point(478, 22);
		this.udBeatSnap.Name = "udBeatSnap";
		this.udBeatSnap.Size = new global::System.Drawing.Size(48, 20);
		this.udBeatSnap.TabIndex = 4;
		this.udBeatSnap.Text = "1/4";
		this.lblBeatSnap.AutoSize = true;
		this.lblBeatSnap.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.lblBeatSnap.Location = new global::System.Drawing.Point(340, 24);
		this.lblBeatSnap.Name = "lblBeatSnap";
		this.lblBeatSnap.Size = new global::System.Drawing.Size(132, 15);
		this.lblBeatSnap.TabIndex = 3;
		this.lblBeatSnap.Text = "Use beat snap divisor of";
		this.chkResnapSliders.AutoSize = true;
		this.chkResnapSliders.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.chkResnapSliders.Location = new global::System.Drawing.Point(191, 22);
		this.chkResnapSliders.Name = "chkResnapSliders";
		this.chkResnapSliders.Size = new global::System.Drawing.Size(143, 20);
		this.chkResnapSliders.TabIndex = 2;
		this.chkResnapSliders.Text = "Resnap slider lengths";
		this.chkResnapSliders.UseVisualStyleBackColor = true;
		this.chkSnapObjects.AutoSize = true;
		this.chkSnapObjects.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.chkSnapObjects.Location = new global::System.Drawing.Point(8, 43);
		this.chkSnapObjects.Name = "chkSnapObjects";
		this.chkSnapObjects.Size = new global::System.Drawing.Size(176, 20);
		this.chkSnapObjects.TabIndex = 1;
		this.chkSnapObjects.Text = "Snap objects to new timing";
		this.chkSnapObjects.UseVisualStyleBackColor = true;
		this.chkScaleObjects.AutoSize = true;
		this.chkScaleObjects.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.chkScaleObjects.Location = new global::System.Drawing.Point(8, 22);
		this.chkScaleObjects.Name = "chkScaleObjects";
		this.chkScaleObjects.Size = new global::System.Drawing.Size(177, 20);
		this.chkScaleObjects.TabIndex = 0;
		this.chkScaleObjects.Text = "Scale objects to new timing";
		this.chkScaleObjects.UseVisualStyleBackColor = true;
		this.chkInherit.AutoSize = true;
		this.chkInherit.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.chkInherit.Location = new global::System.Drawing.Point(252, 282);
		this.chkInherit.Name = "chkInherit";
		this.chkInherit.Size = new global::System.Drawing.Size(196, 20);
		this.chkInherit.TabIndex = 15;
		this.chkInherit.Text = "Inherit previous timing settings";
		this.chkInherit.UseVisualStyleBackColor = true;
		this.chkInherit.CheckedChanged += new global::System.EventHandler(this.chkInherit_CheckedChanged);
		this.pnlToolStrip.Controls.Add(this.toolStrip1);
		this.pnlToolStrip.Location = new global::System.Drawing.Point(509, 278);
		this.pnlToolStrip.Name = "pnlToolStrip";
		this.pnlToolStrip.Size = new global::System.Drawing.Size(64, 25);
		this.pnlToolStrip.TabIndex = 16;
		this.toolStrip1.BackColor = global::System.Drawing.SystemColors.Control;
		this.toolStrip1.GripStyle = global::System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.toolStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[]
		{
			this.toolAdd,
			this.toolRemove
		});
		this.toolStrip1.Location = new global::System.Drawing.Point(0, 0);
		this.toolStrip1.Name = "toolStrip1";
		this.toolStrip1.Padding = new global::System.Windows.Forms.Padding(0);
		this.toolStrip1.RenderMode = global::System.Windows.Forms.ToolStripRenderMode.System;
		this.toolStrip1.Size = new global::System.Drawing.Size(64, 27);
		this.toolStrip1.TabIndex = 0;
		this.toolStrip1.Text = "toolStrip1";
		this.toolAdd.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolAdd.Image = global::GClass466.GetAddImage();
		this.toolAdd.ImageTransparentColor = global::System.Drawing.Color.Magenta;
		this.toolAdd.Margin = new global::System.Windows.Forms.Padding(0, 1, 8, 2);
		this.toolAdd.Name = "toolAdd";
		this.toolAdd.Overflow = global::System.Windows.Forms.ToolStripItemOverflow.Never;
		this.toolAdd.Padding = new global::System.Windows.Forms.Padding(2);
		this.toolAdd.Size = new global::System.Drawing.Size(24, 24);
		this.toolAdd.Text = "Add Timing Section";
		this.toolAdd.Click += new global::System.EventHandler(this.toolAdd_Click);
		this.toolRemove.DisplayStyle = global::System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.toolRemove.Image = global::GClass466.GetSubImage();
		this.toolRemove.ImageTransparentColor = global::System.Drawing.Color.Magenta;
		this.toolRemove.Name = "toolRemove";
		this.toolRemove.Padding = new global::System.Windows.Forms.Padding(2);
		this.toolRemove.Size = new global::System.Drawing.Size(24, 24);
		this.toolRemove.Text = "Remove Timing Section";
		this.toolRemove.Click += delegate(object sender, global::System.EventArgs e)
		{
			if (this.listTimingPoints.SelectedIndices.Count != 0)
			{
				int num = global::System.Math.Max(this.listTimingPoints.SelectedIndices[0] - 1, 0);
				this.gclass572_0.gclass902_0.method_12((global::GEnum141)9, (global::GEnum140)0);
				this.gclass572_0.gclass902_0.method_23<global::GClass1539>(this.list_2, false);
				foreach (global::GClass1539 item in this.list_2)
				{
					this.list_0.Remove(item);
				}
				global::GForm1.smethod_1(this.listTimingPoints);
				this.bool_1 = true;
				foreach (object obj in this.listTimingPoints.Items)
				{
					global::System.Windows.Forms.ListViewItem listViewItem = (global::System.Windows.Forms.ListViewItem)obj;
					if (listViewItem.Selected)
					{
						this.listTimingPoints.Items.Remove(listViewItem);
					}
				}
				this.bool_1 = false;
				this.method_16();
				if (num < this.list_0.Count)
				{
					this.listTimingPoints.SelectedIndices.Add(num);
				}
				else if (this.list_0.Count > 0)
				{
					this.listTimingPoints.SelectedIndices.Add(this.list_0.Count - 1);
				}
				global::GForm1.smethod_2(this.listTimingPoints);
				this.method_30();
				this.method_24(true);
				this.method_18(num);
				this.listTimingPoints.Focus();
				this.bool_2 = true;
				global::GForm1.smethod_2(this.listTimingPoints);
			}
		};
		base.AcceptButton = this.buttonOk;
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new global::System.Drawing.Size(582, 422);
		base.Controls.Add(this.pnlTimingPoints);
		base.Controls.Add(this.chkInherit);
		base.Controls.Add(this.grpTimingScale);
		base.Controls.Add(this.pnlToolStrip);
		base.Controls.Add(this.tabsRight);
		base.Controls.Add(this.tabsLeft);
		base.Controls.Add(this.buttonOk);
		base.Controls.Add(this.btnCancel);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "TimingEntry";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Timing and Control Points";
		base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.TimingEntry_FormClosing);
		base.Load += new global::System.EventHandler(this.TimingEntry_Load);
		((global::System.ComponentModel.ISupportInitialize)this.nudCustom).EndInit();
		this.tabsLeft.ResumeLayout(false);
		this.tabTiming.ResumeLayout(false);
		this.grpTimingSignature.ResumeLayout(false);
		this.grpTimingSignature.PerformLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udMetronome).EndInit();
		this.grpTimingGeneral.ResumeLayout(false);
		this.grpTimingGeneral.PerformLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udTimingOffset).EndInit();
		((global::System.ComponentModel.ISupportInitialize)this.udBpm).EndInit();
		this.tabGameplay.ResumeLayout(false);
		this.grpDifficulty.ResumeLayout(false);
		this.grpDifficulty.PerformLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udSliderMultiplier).EndInit();
		this.grpGameplayGeneral.ResumeLayout(false);
		this.grpGameplayGeneral.PerformLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udGameplayOffset).EndInit();
		this.tabBulk.ResumeLayout(false);
		this.grpBulkDifficulty.ResumeLayout(false);
		this.grpBulkDifficulty.PerformLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udBulkSliderMultiplier).EndInit();
		this.grpBulkTimeSignature.ResumeLayout(false);
		this.grpBulkTimeSignature.PerformLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udBulkMetronome).EndInit();
		this.grpBulkGeneral.ResumeLayout(false);
		this.grpBulkGeneral.PerformLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udBulkMove).EndInit();
		this.tabAudio.ResumeLayout(false);
		this.grpVolume.ResumeLayout(false);
		this.grpVolume.PerformLayout();
		((global::System.ComponentModel.ISupportInitialize)this.udVolume).EndInit();
		((global::System.ComponentModel.ISupportInitialize)this.tbVolume).EndInit();
		this.grpSampleset.ResumeLayout(false);
		this.grpSampleset.PerformLayout();
		this.panel2.ResumeLayout(false);
		this.tabStyle.ResumeLayout(false);
		this.grpEffects.ResumeLayout(false);
		this.grpEffects.PerformLayout();
		this.panel3.ResumeLayout(false);
		this.panel1.ResumeLayout(false);
		this.tabsRight.ResumeLayout(false);
		this.pnlTimingPoints.ResumeLayout(false);
		this.contextMenuStrip1.ResumeLayout(false);
		this.grpTimingScale.ResumeLayout(false);
		this.grpTimingScale.PerformLayout();
		this.pnlToolStrip.ResumeLayout(false);
		this.pnlToolStrip.PerformLayout();
		this.toolStrip1.ResumeLayout(false);
		this.toolStrip1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x040023E0 RID: 9184
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x040023E1 RID: 9185
	private global::System.Windows.Forms.Button buttonOk;

	// Token: 0x040023E2 RID: 9186
	private global::System.Windows.Forms.Button btnCancel;

	// Token: 0x040023E3 RID: 9187
	private global::System.Windows.Forms.ToolTip toolTip_0;

	// Token: 0x040023E4 RID: 9188
	private global::System.Windows.Forms.TabControl tabsLeft;

	// Token: 0x040023E5 RID: 9189
	private global::System.Windows.Forms.TabPage tabTiming;

	// Token: 0x040023E6 RID: 9190
	private global::System.Windows.Forms.TabPage tabGameplay;

	// Token: 0x040023E7 RID: 9191
	private global::System.Windows.Forms.TabPage tabAudio;

	// Token: 0x040023E8 RID: 9192
	private global::System.Windows.Forms.TabPage tabStyle;

	// Token: 0x040023E9 RID: 9193
	private global::System.Windows.Forms.TabControl tabsRight;

	// Token: 0x040023EA RID: 9194
	private global::System.Windows.Forms.TabPage tabAll;

	// Token: 0x040023EB RID: 9195
	private global::System.Windows.Forms.Panel pnlTimingPoints;

	// Token: 0x040023EC RID: 9196
	private global::System.Windows.Forms.TabPage tabReds;

	// Token: 0x040023ED RID: 9197
	private global::System.Windows.Forms.TabPage tabGreens;

	// Token: 0x040023EE RID: 9198
	private global::System.Windows.Forms.GroupBox grpTimingScale;

	// Token: 0x040023EF RID: 9199
	private global::System.Windows.Forms.CheckBox chkInherit;

	// Token: 0x040023F0 RID: 9200
	private global::System.Windows.Forms.Panel pnlToolStrip;

	// Token: 0x040023F1 RID: 9201
	private global::System.Windows.Forms.ToolStrip toolStrip1;

	// Token: 0x040023F2 RID: 9202
	private global::System.Windows.Forms.ToolStripButton toolAdd;

	// Token: 0x040023F3 RID: 9203
	private global::System.Windows.Forms.ToolStripButton toolRemove;

	// Token: 0x040023F4 RID: 9204
	private global::GClass1444 listTimingPoints;

	// Token: 0x040023F5 RID: 9205
	private global::System.Windows.Forms.ColumnHeader columnHeader_0;

	// Token: 0x040023F6 RID: 9206
	private global::System.Windows.Forms.ColumnHeader columnHeader_1;

	// Token: 0x040023F7 RID: 9207
	private global::System.Windows.Forms.ColumnHeader columnHeader_2;

	// Token: 0x040023F8 RID: 9208
	private global::System.Windows.Forms.ColumnHeader columnHeader_3;

	// Token: 0x040023F9 RID: 9209
	private global::System.Windows.Forms.ColumnHeader columnHeader_4;

	// Token: 0x040023FA RID: 9210
	private global::System.Windows.Forms.ImageList imageList_0;

	// Token: 0x040023FB RID: 9211
	private global::System.Windows.Forms.GroupBox grpTimingGeneral;

	// Token: 0x040023FC RID: 9212
	private global::System.Windows.Forms.GroupBox grpTimingSignature;

	// Token: 0x040023FD RID: 9213
	private global::System.Windows.Forms.Button btnTimingUseCurrent;

	// Token: 0x040023FE RID: 9214
	private global::System.Windows.Forms.Label lblTimingOffset;

	// Token: 0x040023FF RID: 9215
	private global::System.Windows.Forms.Label lblBpm;

	// Token: 0x04002400 RID: 9216
	private global::System.Windows.Forms.Label lblCustomSignature;

	// Token: 0x04002401 RID: 9217
	private global::System.Windows.Forms.NumericUpDown udMetronome;

	// Token: 0x04002402 RID: 9218
	private global::System.Windows.Forms.RadioButton radCustomSignature;

	// Token: 0x04002403 RID: 9219
	private global::System.Windows.Forms.RadioButton radTimingQuad;

	// Token: 0x04002404 RID: 9220
	private global::System.Windows.Forms.RadioButton radTimingTriple;

	// Token: 0x04002405 RID: 9221
	private global::System.Windows.Forms.GroupBox grpDifficulty;

	// Token: 0x04002406 RID: 9222
	private global::System.Windows.Forms.GroupBox grpGameplayGeneral;

	// Token: 0x04002407 RID: 9223
	private global::System.Windows.Forms.Button btnGameplayUseCurrent;

	// Token: 0x04002408 RID: 9224
	private global::System.Windows.Forms.Label lblGameplayOffset;

	// Token: 0x04002409 RID: 9225
	private global::System.Windows.Forms.NumericUpDown udSliderMultiplier;

	// Token: 0x0400240A RID: 9226
	private global::System.Windows.Forms.RadioButton radSliderCustom;

	// Token: 0x0400240B RID: 9227
	private global::System.Windows.Forms.RadioButton radSlider150;

	// Token: 0x0400240C RID: 9228
	private global::System.Windows.Forms.RadioButton radSlider100;

	// Token: 0x0400240D RID: 9229
	private global::System.Windows.Forms.RadioButton radSlider75;

	// Token: 0x0400240E RID: 9230
	private global::System.Windows.Forms.Label lblSliderMultiplier;

	// Token: 0x0400240F RID: 9231
	private global::System.Windows.Forms.ColumnHeader columnHeader_5;

	// Token: 0x04002410 RID: 9232
	private global::System.Windows.Forms.TabPage tabBulk;

	// Token: 0x04002411 RID: 9233
	private global::System.Windows.Forms.GroupBox grpBulkGeneral;

	// Token: 0x04002412 RID: 9234
	private global::System.Windows.Forms.NumericUpDown udBulkMove;

	// Token: 0x04002413 RID: 9235
	private global::System.Windows.Forms.Button btnBulkMove;

	// Token: 0x04002414 RID: 9236
	private global::System.Windows.Forms.Label lblBulkMove;

	// Token: 0x04002415 RID: 9237
	private global::System.Windows.Forms.GroupBox grpBulkTimeSignature;

	// Token: 0x04002416 RID: 9238
	private global::System.Windows.Forms.Label lblBulkCustomSignature;

	// Token: 0x04002417 RID: 9239
	private global::System.Windows.Forms.NumericUpDown udBulkMetronome;

	// Token: 0x04002418 RID: 9240
	private global::System.Windows.Forms.RadioButton radBulkCustomSignature;

	// Token: 0x04002419 RID: 9241
	private global::System.Windows.Forms.RadioButton radBulkTimingQuad;

	// Token: 0x0400241A RID: 9242
	private global::System.Windows.Forms.RadioButton radBulkTimingTriple;

	// Token: 0x0400241B RID: 9243
	private global::System.Windows.Forms.GroupBox grpBulkDifficulty;

	// Token: 0x0400241C RID: 9244
	private global::System.Windows.Forms.NumericUpDown udBulkSliderMultiplier;

	// Token: 0x0400241D RID: 9245
	private global::System.Windows.Forms.RadioButton radBulkSliderCustom;

	// Token: 0x0400241E RID: 9246
	private global::System.Windows.Forms.RadioButton radBulkSlider150;

	// Token: 0x0400241F RID: 9247
	private global::System.Windows.Forms.RadioButton radBulkSlider100;

	// Token: 0x04002420 RID: 9248
	private global::System.Windows.Forms.RadioButton radBulkSlider75;

	// Token: 0x04002421 RID: 9249
	private global::System.Windows.Forms.GroupBox grpSampleset;

	// Token: 0x04002422 RID: 9250
	private global::System.Windows.Forms.Button button4;

	// Token: 0x04002423 RID: 9251
	private global::System.Windows.Forms.Button button3;

	// Token: 0x04002424 RID: 9252
	private global::System.Windows.Forms.Button button2;

	// Token: 0x04002425 RID: 9253
	private global::System.Windows.Forms.Button button1;

	// Token: 0x04002426 RID: 9254
	private global::System.Windows.Forms.RadioButton radSamplesetCustom1;

	// Token: 0x04002427 RID: 9255
	private global::System.Windows.Forms.RadioButton radSamplesetDefault;

	// Token: 0x04002428 RID: 9256
	private global::System.Windows.Forms.GroupBox grpVolume;

	// Token: 0x04002429 RID: 9257
	private global::System.Windows.Forms.Label lblVolume;

	// Token: 0x0400242A RID: 9258
	private global::System.Windows.Forms.NumericUpDown udVolume;

	// Token: 0x0400242B RID: 9259
	private global::System.Windows.Forms.TrackBar tbVolume;

	// Token: 0x0400242C RID: 9260
	private global::System.Windows.Forms.LinkLabel linkLabel1;

	// Token: 0x0400242D RID: 9261
	private global::System.Windows.Forms.ListBox listSampleset;

	// Token: 0x0400242E RID: 9262
	private global::System.Windows.Forms.GroupBox grpEffects;

	// Token: 0x0400242F RID: 9263
	private global::System.Windows.Forms.Label lblKiai;

	// Token: 0x04002430 RID: 9264
	private global::System.Windows.Forms.CheckBox chkKiai;

	// Token: 0x04002431 RID: 9265
	private global::System.Windows.Forms.CheckBox chkResnapSliders;

	// Token: 0x04002432 RID: 9266
	private global::System.Windows.Forms.CheckBox chkSnapObjects;

	// Token: 0x04002433 RID: 9267
	private global::System.Windows.Forms.CheckBox chkScaleObjects;

	// Token: 0x04002434 RID: 9268
	private global::System.Windows.Forms.DomainUpDown udBeatSnap;

	// Token: 0x04002435 RID: 9269
	private global::System.Windows.Forms.Label lblBeatSnap;

	// Token: 0x04002436 RID: 9270
	private global::System.Windows.Forms.NumericUpDown udTimingOffset;

	// Token: 0x04002437 RID: 9271
	private global::System.Windows.Forms.NumericUpDown udBpm;

	// Token: 0x04002438 RID: 9272
	private global::System.Windows.Forms.NumericUpDown udGameplayOffset;

	// Token: 0x04002439 RID: 9273
	private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;

	// Token: 0x0400243A RID: 9274
	private global::System.Windows.Forms.ToolStripMenuItem cutToolStripMenuItem;

	// Token: 0x0400243B RID: 9275
	private global::System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;

	// Token: 0x0400243C RID: 9276
	private global::System.Windows.Forms.ToolStripMenuItem pasteToolStripMenuItem;

	// Token: 0x0400243D RID: 9277
	private global::System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;

	// Token: 0x0400243E RID: 9278
	private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;

	// Token: 0x0400243F RID: 9279
	private global::System.Windows.Forms.ToolStripMenuItem selectAllToolStripMenuItem;

	// Token: 0x04002440 RID: 9280
	private global::System.Windows.Forms.ToolStripMenuItem addControlPointToolStripMenuItem;

	// Token: 0x04002441 RID: 9281
	private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;

	// Token: 0x04002442 RID: 9282
	private global::System.Windows.Forms.CheckBox chkAdjustBookmarkAndPreview;

	// Token: 0x04002443 RID: 9283
	private global::System.Windows.Forms.Panel panel1;

	// Token: 0x04002444 RID: 9284
	private global::System.Windows.Forms.Panel panel2;

	// Token: 0x04002445 RID: 9285
	private global::System.Windows.Forms.Panel panel3;

	// Token: 0x04002446 RID: 9286
	private global::System.Windows.Forms.Label labelOmitBarline;

	// Token: 0x04002447 RID: 9287
	private global::System.Windows.Forms.NumericUpDown nudCustom;

	// Token: 0x04002448 RID: 9288
	private global::System.Windows.Forms.RadioButton radSamplesetCustom2;

	// Token: 0x04002449 RID: 9289
	private global::System.Windows.Forms.CheckBox chkOmitBarline;
}
