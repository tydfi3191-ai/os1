// Token: 0x02000641 RID: 1601
public sealed partial class ScaleBy : global::System.Windows.Forms.Form
{
	// Token: 0x06003099 RID: 12441 RVA: 0x00024CF0 File Offset: 0x00022EF0
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x0600309A RID: 12442 RVA: 0x00130A98 File Offset: 0x0012EC98
	private void InitializeComponent()
	{
		this.gbOrigin = new global::System.Windows.Forms.GroupBox();
		this.radPlayfield = new global::System.Windows.Forms.RadioButton();
		this.radSelection = new global::System.Windows.Forms.RadioButton();
		this.btnCancel = new global::System.Windows.Forms.Button();
		this.trScale = new global::System.Windows.Forms.TrackBar();
		this.lblMul = new global::System.Windows.Forms.Label();
		this.txtScale = new global::System.Windows.Forms.TextBox();
		this.lblScale = new global::System.Windows.Forms.Label();
		base.AcceptButton = (this.btnOk = new global::System.Windows.Forms.Button());
		this.gbApplyTo = new global::System.Windows.Forms.GroupBox();
		this.chkAxisY = new global::System.Windows.Forms.CheckBox();
		this.chkAxisX = new global::System.Windows.Forms.CheckBox();
		this.gbOrigin.SuspendLayout();
		((global::System.ComponentModel.ISupportInitialize)this.trScale).BeginInit();
		this.gbApplyTo.SuspendLayout();
		base.SuspendLayout();
		this.gbOrigin.Controls.Add(this.radPlayfield);
		this.gbOrigin.Controls.Add(this.radSelection);
		this.gbOrigin.Location = new global::System.Drawing.Point(12, 73);
		this.gbOrigin.Name = "gbOrigin";
		this.gbOrigin.Size = new global::System.Drawing.Size(144, 73);
		this.gbOrigin.TabIndex = 19;
		this.gbOrigin.TabStop = false;
		this.gbOrigin.Text = "Origin";
		this.radPlayfield.AutoSize = true;
		this.radPlayfield.Checked = true;
		this.radPlayfield.Location = new global::System.Drawing.Point(10, 20);
		this.radPlayfield.Name = "radPlayfield";
		this.radPlayfield.Size = new global::System.Drawing.Size(108, 19);
		this.radPlayfield.TabIndex = 8;
		this.radPlayfield.TabStop = true;
		this.radPlayfield.Text = "Playfield Centre";
		this.radPlayfield.UseVisualStyleBackColor = true;
		this.radSelection.AutoSize = true;
		this.radSelection.Location = new global::System.Drawing.Point(10, 41);
		this.radSelection.Name = "radSelection";
		this.radSelection.Size = new global::System.Drawing.Size(111, 19);
		this.radSelection.TabIndex = 9;
		this.radSelection.Text = "Selection Centre";
		this.radSelection.UseVisualStyleBackColor = true;
		this.radSelection.CheckedChanged += new global::System.EventHandler(this.radSelection_CheckedChanged);
		this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new global::System.Drawing.Point(162, 152);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new global::System.Drawing.Size(95, 34);
		this.btnCancel.TabIndex = 15;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
		this.trScale.LargeChange = 100;
		this.trScale.Location = new global::System.Drawing.Point(12, 28);
		this.trScale.Maximum = 2000;
		this.trScale.Minimum = 100;
		this.trScale.Name = "trScale";
		this.trScale.Size = new global::System.Drawing.Size(174, 45);
		this.trScale.SmallChange = 10;
		this.trScale.TabIndex = 20;
		this.trScale.TickFrequency = 100;
		this.trScale.Value = 100;
		this.trScale.Scroll += new global::System.EventHandler(this.trScale_Scroll);
		this.trScale.MouseCaptureChanged += delegate(object sender, global::System.EventArgs e)
		{
			this.gclass572_0.method_12(true, false);
		};
		this.lblMul.AutoSize = true;
		this.lblMul.Location = new global::System.Drawing.Point(242, 30);
		this.lblMul.Name = "lblMul";
		this.lblMul.Size = new global::System.Drawing.Size(15, 15);
		this.lblMul.TabIndex = 17;
		this.lblMul.Text = "×";
		this.txtScale.Location = new global::System.Drawing.Point(192, 29);
		this.txtScale.Name = "txtScale";
		this.txtScale.Size = new global::System.Drawing.Size(48, 23);
		this.txtScale.TabIndex = 13;
		this.txtScale.Text = "0";
		this.txtScale.TextChanged += delegate(object sender, global::System.EventArgs e)
		{
			float float_;
			if (float.TryParse(this.txtScale.Text, out float_))
			{
				this.method_3(float_, false);
			}
		};
		this.lblScale.AutoSize = true;
		this.lblScale.Location = new global::System.Drawing.Point(14, 9);
		this.lblScale.Name = "lblScale";
		this.lblScale.Size = new global::System.Drawing.Size(207, 15);
		this.lblScale.TabIndex = 16;
		this.lblScale.Text = "Scale the selected objects’ spacing by:";
		this.btnOk.Location = new global::System.Drawing.Point(12, 152);
		this.btnOk.Name = "btnOk";
		this.btnOk.Size = new global::System.Drawing.Size(144, 34);
		this.btnOk.TabIndex = 14;
		this.btnOk.Text = "OK";
		this.btnOk.UseVisualStyleBackColor = true;
		this.btnOk.Click += new global::System.EventHandler(this.btnOk_Click);
		this.gbApplyTo.Controls.Add(this.chkAxisY);
		this.gbApplyTo.Controls.Add(this.chkAxisX);
		this.gbApplyTo.Location = new global::System.Drawing.Point(162, 73);
		this.gbApplyTo.Name = "gbApplyTo";
		this.gbApplyTo.Size = new global::System.Drawing.Size(94, 73);
		this.gbApplyTo.TabIndex = 21;
		this.gbApplyTo.TabStop = false;
		this.gbApplyTo.Text = "Apply to";
		this.chkAxisY.AutoSize = true;
		this.chkAxisY.Checked = true;
		this.chkAxisY.CheckState = global::System.Windows.Forms.CheckState.Checked;
		this.chkAxisY.Location = new global::System.Drawing.Point(9, 42);
		this.chkAxisY.Name = "chkAxisY";
		this.chkAxisY.Size = new global::System.Drawing.Size(57, 19);
		this.chkAxisY.TabIndex = 1;
		this.chkAxisY.Text = "Y-axis";
		this.chkAxisY.UseVisualStyleBackColor = true;
		this.chkAxisY.CheckedChanged += delegate(object sender, global::System.EventArgs e)
		{
			this.method_2();
			this.btnOk.Enabled = (this.chkAxisX.Checked || this.chkAxisY.Checked);
		};
		this.chkAxisX.AutoSize = true;
		this.chkAxisX.Checked = true;
		this.chkAxisX.CheckState = global::System.Windows.Forms.CheckState.Checked;
		this.chkAxisX.Location = new global::System.Drawing.Point(9, 20);
		this.chkAxisX.Name = "chkAxisX";
		this.chkAxisX.Size = new global::System.Drawing.Size(57, 19);
		this.chkAxisX.TabIndex = 0;
		this.chkAxisX.Text = "X-axis";
		this.chkAxisX.UseVisualStyleBackColor = true;
		this.chkAxisX.CheckedChanged += new global::System.EventHandler(this.chkAxisX_CheckedChanged);
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.ClientSize = new global::System.Drawing.Size(268, 198);
		base.Controls.Add(this.gbApplyTo);
		base.Controls.Add(this.gbOrigin);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.trScale);
		base.Controls.Add(this.lblMul);
		base.Controls.Add(this.txtScale);
		base.Controls.Add(this.lblScale);
		base.Controls.Add(this.btnOk);
		this.Font = new global::System.Drawing.Font("Segoe UI", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ScaleBy";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Scale by";
		base.TopMost = true;
		base.FormClosing += delegate(object sender, global::System.Windows.Forms.FormClosingEventArgs e)
		{
			this.gclass572_0.gclass902_0.method_19(false, false);
		};
		this.gbOrigin.ResumeLayout(false);
		this.gbOrigin.PerformLayout();
		((global::System.ComponentModel.ISupportInitialize)this.trScale).EndInit();
		this.gbApplyTo.ResumeLayout(false);
		this.gbApplyTo.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x04002329 RID: 9001
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x0400232A RID: 9002
	private global::System.Windows.Forms.GroupBox gbOrigin;

	// Token: 0x0400232B RID: 9003
	private global::System.Windows.Forms.GroupBox gbApplyTo;

	// Token: 0x0400232C RID: 9004
	private global::System.Windows.Forms.RadioButton radPlayfield;

	// Token: 0x0400232D RID: 9005
	private global::System.Windows.Forms.RadioButton radSelection;

	// Token: 0x0400232E RID: 9006
	private global::System.Windows.Forms.Button btnOk;

	// Token: 0x0400232F RID: 9007
	private global::System.Windows.Forms.Button btnCancel;

	// Token: 0x04002330 RID: 9008
	private global::System.Windows.Forms.TrackBar trScale;

	// Token: 0x04002331 RID: 9009
	private global::System.Windows.Forms.Label lblMul;

	// Token: 0x04002332 RID: 9010
	private global::System.Windows.Forms.TextBox txtScale;

	// Token: 0x04002333 RID: 9011
	private global::System.Windows.Forms.Label lblScale;

	// Token: 0x04002334 RID: 9012
	private global::System.Windows.Forms.CheckBox chkAxisX;

	// Token: 0x04002335 RID: 9013
	private global::System.Windows.Forms.CheckBox chkAxisY;
}
