// Token: 0x02000632 RID: 1586
public sealed partial class ConvertToStream : global::GForm1
{
	// Token: 0x06003017 RID: 12311 RVA: 0x00024728 File Offset: 0x00022928
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x06003018 RID: 12312 RVA: 0x0012AEC0 File Offset: 0x001290C0
	private void InitializeComponent()
	{
		this.btnOk = new global::System.Windows.Forms.Button();
		this.btnCancel = new global::System.Windows.Forms.Button();
		this.domainBeatSnap = new global::System.Windows.Forms.DomainUpDown();
		this.label2 = new global::System.Windows.Forms.Label();
		this.label1 = new global::System.Windows.Forms.Label();
		this.numericDistanceSnap = new global::System.Windows.Forms.NumericUpDown();
		this.radCount = new global::System.Windows.Forms.RadioButton();
		this.numericCount = new global::System.Windows.Forms.NumericUpDown();
		this.radDistanceSnap = new global::System.Windows.Forms.RadioButton();
		this.trackDistanceSnap = new global::System.Windows.Forms.TrackBar();
		this.trackCount = new global::System.Windows.Forms.TrackBar();
		((global::System.ComponentModel.ISupportInitialize)this.numericDistanceSnap).BeginInit();
		((global::System.ComponentModel.ISupportInitialize)this.numericCount).BeginInit();
		((global::System.ComponentModel.ISupportInitialize)this.trackDistanceSnap).BeginInit();
		((global::System.ComponentModel.ISupportInitialize)this.trackCount).BeginInit();
		base.SuspendLayout();
		this.btnOk.DialogResult = global::System.Windows.Forms.DialogResult.OK;
		this.btnOk.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.btnOk.Location = new global::System.Drawing.Point(12, 138);
		this.btnOk.Name = "btnOk";
		this.btnOk.Size = new global::System.Drawing.Size(170, 34);
		this.btnOk.TabIndex = 8;
		this.btnOk.Text = "OK";
		this.btnOk.UseVisualStyleBackColor = true;
		this.btnOk.Click += new global::System.EventHandler(this.btnOk_Click);
		this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.btnCancel.Location = new global::System.Drawing.Point(188, 138);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new global::System.Drawing.Size(110, 34);
		this.btnCancel.TabIndex = 9;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
		this.domainBeatSnap.Items.Add("1/1");
		this.domainBeatSnap.Items.Add("1/2");
		this.domainBeatSnap.Items.Add("1/3");
		this.domainBeatSnap.Items.Add("1/4");
		this.domainBeatSnap.Items.Add("1/6");
		this.domainBeatSnap.Items.Add("1/8");
		this.domainBeatSnap.Location = new global::System.Drawing.Point(236, 102);
		this.domainBeatSnap.Name = "domainBeatSnap";
		this.domainBeatSnap.Size = new global::System.Drawing.Size(50, 20);
		this.domainBeatSnap.TabIndex = 7;
		this.domainBeatSnap.Text = "fixme";
		this.domainBeatSnap.SelectedItemChanged += new global::System.EventHandler(this.domainBeatSnap_SelectedItemChanged);
		this.label2.AutoSize = true;
		this.label2.Location = new global::System.Drawing.Point(130, 104);
		this.label2.Name = "label2";
		this.label2.Size = new global::System.Drawing.Size(99, 15);
		this.label2.TabIndex = 8;
		this.label2.Text = "Beat snap divisor:";
		this.label1.AutoSize = true;
		this.label1.Location = new global::System.Drawing.Point(286, 54);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(12, 15);
		this.label1.TabIndex = 7;
		this.label1.Text = "x";
		this.numericDistanceSnap.DecimalPlaces = 2;
		this.numericDistanceSnap.Increment = new decimal(new int[]
		{
			1,
			0,
			0,
			65536
		});
		this.numericDistanceSnap.Location = new global::System.Drawing.Point(236, 57);
		global::System.Windows.Forms.NumericUpDown numericUpDown = this.numericDistanceSnap;
		int[] array = new int[4];
		array[0] = 9;
		numericUpDown.Maximum = new decimal(array);
		this.numericDistanceSnap.Minimum = new decimal(new int[]
		{
			1,
			0,
			0,
			65536
		});
		this.numericDistanceSnap.Name = "numericDistanceSnap";
		this.numericDistanceSnap.Size = new global::System.Drawing.Size(50, 20);
		this.numericDistanceSnap.TabIndex = 6;
		this.numericDistanceSnap.Value = new decimal(new int[]
		{
			10,
			0,
			0,
			65536
		});
		this.numericDistanceSnap.ValueChanged += new global::System.EventHandler(this.numericDistanceSnap_ValueChanged);
		this.numericDistanceSnap.MouseCaptureChanged += new global::System.EventHandler(this.trackCount_MouseCaptureChanged);
		this.radCount.AutoSize = true;
		this.radCount.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radCount.Location = new global::System.Drawing.Point(12, 12);
		this.radCount.Name = "radCount";
		this.radCount.Size = new global::System.Drawing.Size(114, 20);
		this.radCount.TabIndex = 0;
		this.radCount.Text = "By object count";
		this.radCount.UseVisualStyleBackColor = true;
		this.radCount.CheckedChanged += delegate(object sender, global::System.EventArgs e)
		{
			if (this.radCount.Checked)
			{
				this.radDistanceSnap.Checked = false;
				this.trackCount.Enabled = true;
				this.numericCount.Enabled = true;
				this.trackDistanceSnap.Enabled = false;
				this.numericDistanceSnap.Enabled = false;
				this.method_10();
			}
		};
		this.numericCount.Enabled = false;
		this.numericCount.Location = new global::System.Drawing.Point(236, 12);
		global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.numericCount;
		int[] array2 = new int[4];
		array2[0] = 1;
		numericUpDown2.Minimum = new decimal(array2);
		this.numericCount.Name = "numericCount";
		this.numericCount.Size = new global::System.Drawing.Size(50, 20);
		this.numericCount.TabIndex = 4;
		global::System.Windows.Forms.NumericUpDown numericUpDown3 = this.numericCount;
		int[] array3 = new int[4];
		array3[0] = 5;
		numericUpDown3.Value = new decimal(array3);
		this.numericCount.ValueChanged += delegate(object sender, global::System.EventArgs e)
		{
			if (!this.bool_1)
			{
				this.bool_1 = true;
				this.method_8(this.trackCount, (int)this.numericCount.Value);
				this.bool_1 = false;
				this.method_10();
				this.gclass572_0.method_12(true, false);
			}
		};
		this.numericCount.MouseCaptureChanged += new global::System.EventHandler(this.trackCount_MouseCaptureChanged);
		this.radDistanceSnap.AutoSize = true;
		this.radDistanceSnap.Checked = true;
		this.radDistanceSnap.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.radDistanceSnap.Location = new global::System.Drawing.Point(12, 57);
		this.radDistanceSnap.Name = "radDistanceSnap";
		this.radDistanceSnap.Size = new global::System.Drawing.Size(119, 20);
		this.radDistanceSnap.TabIndex = 1;
		this.radDistanceSnap.TabStop = true;
		this.radDistanceSnap.Text = "By distance snap";
		this.radDistanceSnap.UseVisualStyleBackColor = true;
		this.radDistanceSnap.CheckedChanged += new global::System.EventHandler(this.radDistanceSnap_CheckedChanged);
		this.trackDistanceSnap.Location = new global::System.Drawing.Point(125, 52);
		this.trackDistanceSnap.Maximum = 500;
		this.trackDistanceSnap.Minimum = 10;
		this.trackDistanceSnap.Name = "trackDistanceSnap";
		this.trackDistanceSnap.Size = new global::System.Drawing.Size(104, 45);
		this.trackDistanceSnap.TabIndex = 5;
		this.trackDistanceSnap.TickFrequency = 50;
		this.trackDistanceSnap.Value = 100;
		this.trackDistanceSnap.Scroll += delegate(object sender, global::System.EventArgs e)
		{
			if (!this.bool_1)
			{
				this.bool_1 = true;
				this.method_9(this.numericDistanceSnap, this.trackDistanceSnap.Value * 0.01m);
				this.bool_1 = false;
				this.method_10();
			}
		};
		this.trackDistanceSnap.MouseCaptureChanged += new global::System.EventHandler(this.trackCount_MouseCaptureChanged);
		this.trackCount.Enabled = false;
		this.trackCount.LargeChange = 4;
		this.trackCount.Location = new global::System.Drawing.Point(125, 7);
		this.trackCount.Maximum = 17;
		this.trackCount.Minimum = 1;
		this.trackCount.Name = "trackCount";
		this.trackCount.Size = new global::System.Drawing.Size(104, 45);
		this.trackCount.TabIndex = 3;
		this.trackCount.TickFrequency = 4;
		this.trackCount.Value = 5;
		this.trackCount.ValueChanged += new global::System.EventHandler(this.trackCount_ValueChanged);
		this.trackCount.MouseCaptureChanged += new global::System.EventHandler(this.trackCount_MouseCaptureChanged);
		base.AcceptButton = this.btnOk;
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new global::System.Drawing.Size(310, 184);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnOk);
		base.Controls.Add(this.domainBeatSnap);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.numericDistanceSnap);
		base.Controls.Add(this.radCount);
		base.Controls.Add(this.numericCount);
		base.Controls.Add(this.radDistanceSnap);
		base.Controls.Add(this.trackDistanceSnap);
		base.Controls.Add(this.trackCount);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ConvertToStream";
		base.Opacity = 1.0;
		this.Text = "Convert slider to stream";
		base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.ConvertToStream_FormClosing);
		((global::System.ComponentModel.ISupportInitialize)this.numericDistanceSnap).EndInit();
		((global::System.ComponentModel.ISupportInitialize)this.numericCount).EndInit();
		((global::System.ComponentModel.ISupportInitialize)this.trackDistanceSnap).EndInit();
		((global::System.ComponentModel.ISupportInitialize)this.trackCount).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x0400229F RID: 8863
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x040022A0 RID: 8864
	private global::System.Windows.Forms.RadioButton radCount;

	// Token: 0x040022A1 RID: 8865
	private global::System.Windows.Forms.RadioButton radDistanceSnap;

	// Token: 0x040022A2 RID: 8866
	private global::System.Windows.Forms.TrackBar trackCount;

	// Token: 0x040022A3 RID: 8867
	private global::System.Windows.Forms.TrackBar trackDistanceSnap;

	// Token: 0x040022A4 RID: 8868
	private global::System.Windows.Forms.NumericUpDown numericCount;

	// Token: 0x040022A5 RID: 8869
	private global::System.Windows.Forms.NumericUpDown numericDistanceSnap;

	// Token: 0x040022A6 RID: 8870
	private global::System.Windows.Forms.Label label1;

	// Token: 0x040022A7 RID: 8871
	private global::System.Windows.Forms.Label label2;

	// Token: 0x040022A8 RID: 8872
	private global::System.Windows.Forms.DomainUpDown domainBeatSnap;

	// Token: 0x040022A9 RID: 8873
	private global::System.Windows.Forms.Button btnOk;

	// Token: 0x040022AA RID: 8874
	private global::System.Windows.Forms.Button btnCancel;
}
