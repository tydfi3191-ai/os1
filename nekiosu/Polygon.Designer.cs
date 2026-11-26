// Token: 0x0200063C RID: 1596
public sealed partial class Polygon : global::GForm1
{
	// Token: 0x06003064 RID: 12388 RVA: 0x00024A63 File Offset: 0x00022C63
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x06003065 RID: 12389 RVA: 0x0012E278 File Offset: 0x0012C478
	private void InitializeComponent()
	{
		this.btnCancel = new global::System.Windows.Forms.Button();
		this.trDS = new global::System.Windows.Forms.TrackBar();
		base.AcceptButton = (this.btnOk = new global::System.Windows.Forms.Button());
		this.lblDS = new global::System.Windows.Forms.Label();
		this.lblOffset = new global::System.Windows.Forms.Label();
		this.trAngle = new global::System.Windows.Forms.TrackBar();
		this.lblDSVal = new global::System.Windows.Forms.Label();
		this.lblAngleVal = new global::System.Windows.Forms.Label();
		this.lblRepeat = new global::System.Windows.Forms.Label();
		this.lblEdge = new global::System.Windows.Forms.Label();
		this.nudRepeat = new global::System.Windows.Forms.NumericUpDown();
		this.nudCount = new global::System.Windows.Forms.NumericUpDown();
		this.label1 = new global::System.Windows.Forms.Label();
		((global::System.ComponentModel.ISupportInitialize)this.trDS).BeginInit();
		((global::System.ComponentModel.ISupportInitialize)this.trAngle).BeginInit();
		((global::System.ComponentModel.ISupportInitialize)this.nudRepeat).BeginInit();
		((global::System.ComponentModel.ISupportInitialize)this.nudCount).BeginInit();
		base.SuspendLayout();
		this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new global::System.Drawing.Point(242, 163);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new global::System.Drawing.Size(95, 34);
		this.btnCancel.TabIndex = 15;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
		this.trDS.Location = new global::System.Drawing.Point(138, 40);
		this.trDS.Maximum = (int)global::GClass1486.gclass1492_3.method_2() * 10;
		this.trDS.Minimum = 1;
		this.trDS.Name = "trDS";
		this.trDS.Size = new global::System.Drawing.Size(205, 45);
		this.trDS.TabIndex = 1;
		this.trDS.Value = 1;
		this.trDS.ValueChanged += new global::System.EventHandler(this.trDS_ValueChanged);
		this.trDS.Scroll += new global::System.EventHandler(this.trDS_Scroll);
		this.btnOk.Location = new global::System.Drawing.Point(10, 163);
		this.btnOk.Name = "btnOk";
		this.btnOk.Size = new global::System.Drawing.Size(226, 34);
		this.btnOk.TabIndex = 14;
		this.btnOk.Text = "OK";
		this.btnOk.UseVisualStyleBackColor = true;
		this.btnOk.Click += new global::System.EventHandler(this.btnOk_Click);
		this.lblDS.AutoSize = true;
		this.lblDS.Location = new global::System.Drawing.Point(12, 45);
		this.lblDS.Name = "lblDS";
		this.lblDS.Size = new global::System.Drawing.Size(89, 17);
		this.lblDS.TabIndex = 22;
		this.lblDS.Text = "Distance snap";
		this.lblOffset.AutoSize = true;
		this.lblOffset.Location = new global::System.Drawing.Point(12, 81);
		this.lblOffset.Name = "lblOffset";
		this.lblOffset.Size = new global::System.Drawing.Size(79, 17);
		this.lblOffset.TabIndex = 23;
		this.lblOffset.Text = "Offset angle";
		this.trAngle.Location = new global::System.Drawing.Point(138, 77);
		this.trAngle.Maximum = 180;
		this.trAngle.Name = "trAngle";
		this.trAngle.Size = new global::System.Drawing.Size(205, 45);
		this.trAngle.TabIndex = 24;
		this.trAngle.TickFrequency = 45;
		this.trAngle.Scroll += delegate(object sender, global::System.EventArgs e)
		{
			if (!this.bool_1)
			{
				this.method_13();
				this.lblAngleVal.Text = string.Format("{0}°", this.trAngle.Value);
				this.method_12();
			}
		};
		this.trAngle.MouseUp += new global::System.Windows.Forms.MouseEventHandler(this.trAngle_MouseUp);
		this.lblDSVal.AutoSize = true;
		this.lblDSVal.Location = new global::System.Drawing.Point(110, 46);
		this.lblDSVal.Name = "lblDSVal";
		this.lblDSVal.Size = new global::System.Drawing.Size(15, 17);
		this.lblDSVal.TabIndex = 25;
		this.lblDSVal.Text = string.Format("{0:0.0#}×", (double)this.trDS.Value / 10.0);
		this.lblAngleVal.AutoSize = true;
		this.lblAngleVal.Location = new global::System.Drawing.Point(110, 81);
		this.lblAngleVal.Name = "lblAngleVal";
		this.lblAngleVal.Size = new global::System.Drawing.Size(20, 17);
		this.lblAngleVal.TabIndex = 26;
		this.lblAngleVal.Text = "0°";
		this.lblRepeat.AutoSize = true;
		this.lblRepeat.Location = new global::System.Drawing.Point(27, 127);
		this.lblRepeat.Name = "lblRepeat";
		this.lblRepeat.Size = new global::System.Drawing.Size(49, 17);
		this.lblRepeat.TabIndex = 27;
		this.lblRepeat.Text = "Repeat";
		this.lblEdge.AutoSize = true;
		this.lblEdge.Location = new global::System.Drawing.Point(186, 127);
		this.lblEdge.Name = "lblEdge";
		this.lblEdge.Size = new global::System.Drawing.Size(43, 17);
		this.lblEdge.TabIndex = 28;
		this.lblEdge.Text = "Points";
		this.nudRepeat.Location = new global::System.Drawing.Point(76, 124);
		global::System.Windows.Forms.NumericUpDown numericUpDown = this.nudRepeat;
		int[] array = new int[4];
		array[0] = 10;
		numericUpDown.Maximum = new decimal(array);
		global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.nudRepeat;
		int[] array2 = new int[4];
		array2[0] = 1;
		numericUpDown2.Minimum = new decimal(array2);
		this.nudRepeat.Name = "nudRepeat";
		this.nudRepeat.Size = new global::System.Drawing.Size(62, 21);
		this.nudRepeat.TabIndex = 29;
		this.nudRepeat.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
		global::System.Windows.Forms.NumericUpDown numericUpDown3 = this.nudRepeat;
		int[] array3 = new int[4];
		array3[0] = 1;
		numericUpDown3.Value = new decimal(array3);
		this.nudRepeat.ValueChanged += new global::System.EventHandler(this.nudRepeat_ValueChanged);
		this.nudCount.Location = new global::System.Drawing.Point(253, 125);
		this.nudCount.Minimum = 3m;
		this.nudCount.Name = "nudCount";
		this.nudCount.Size = new global::System.Drawing.Size(77, 21);
		this.nudCount.TabIndex = 30;
		this.nudCount.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
		global::System.Windows.Forms.NumericUpDown numericUpDown4 = this.nudCount;
		int[] array4 = new int[4];
		array4[0] = 3;
		numericUpDown4.Value = new decimal(array4);
		this.nudCount.ValueChanged += new global::System.EventHandler(this.nudCount_ValueChanged);
		this.label1.AutoSize = true;
		this.label1.Location = new global::System.Drawing.Point(15, 13);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(300, 17);
		this.label1.TabIndex = 31;
		this.label1.Text = "Try smaller distance snap if you need more points";
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.ClientSize = new global::System.Drawing.Size(349, 213);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.nudCount);
		base.Controls.Add(this.nudRepeat);
		base.Controls.Add(this.lblEdge);
		base.Controls.Add(this.lblRepeat);
		base.Controls.Add(this.lblAngleVal);
		base.Controls.Add(this.lblDSVal);
		base.Controls.Add(this.lblOffset);
		base.Controls.Add(this.lblDS);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnOk);
		base.Controls.Add(this.trAngle);
		base.Controls.Add(this.trDS);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Polygon";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Polygonal Circle Creation";
		base.TopMost = true;
		base.FormClosing += delegate(object sender, global::System.Windows.Forms.FormClosingEventArgs e)
		{
			if (this.gclass572_0.bool_12)
			{
				this.gclass572_0.bool_14 = true;
				this.gclass572_0.method_1(true);
				return;
			}
			this.gclass572_0.gclass902_0.method_19(false, false);
		};
		((global::System.ComponentModel.ISupportInitialize)this.trDS).EndInit();
		((global::System.ComponentModel.ISupportInitialize)this.trAngle).EndInit();
		((global::System.ComponentModel.ISupportInitialize)this.nudRepeat).EndInit();
		((global::System.ComponentModel.ISupportInitialize)this.nudCount).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x040022E7 RID: 8935
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x040022E8 RID: 8936
	private global::System.Windows.Forms.Button btnCancel;

	// Token: 0x040022E9 RID: 8937
	private global::System.Windows.Forms.TrackBar trDS;

	// Token: 0x040022EA RID: 8938
	private global::System.Windows.Forms.Button btnOk;

	// Token: 0x040022EB RID: 8939
	private global::System.Windows.Forms.Label lblDS;

	// Token: 0x040022EC RID: 8940
	private global::System.Windows.Forms.Label lblOffset;

	// Token: 0x040022ED RID: 8941
	private global::System.Windows.Forms.TrackBar trAngle;

	// Token: 0x040022EE RID: 8942
	private global::System.Windows.Forms.Label lblDSVal;

	// Token: 0x040022EF RID: 8943
	private global::System.Windows.Forms.Label lblAngleVal;

	// Token: 0x040022F0 RID: 8944
	private global::System.Windows.Forms.Label lblRepeat;

	// Token: 0x040022F1 RID: 8945
	private global::System.Windows.Forms.Label lblEdge;

	// Token: 0x040022F2 RID: 8946
	private global::System.Windows.Forms.NumericUpDown nudRepeat;

	// Token: 0x040022F3 RID: 8947
	private global::System.Windows.Forms.NumericUpDown nudCount;

	// Token: 0x040022F4 RID: 8948
	private global::System.Windows.Forms.Label label1;
}
