// Token: 0x0200063D RID: 1597
public sealed partial class RotateBy : global::GForm1
{
	// Token: 0x06003070 RID: 12400 RVA: 0x00024B5C File Offset: 0x00022D5C
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x06003071 RID: 12401 RVA: 0x0012ECA4 File Offset: 0x0012CEA4
	private void InitializeComponent()
	{
		this.btnCancel = new global::System.Windows.Forms.Button();
		this.btnOk = new global::System.Windows.Forms.Button();
		this.lblRotate = new global::System.Windows.Forms.Label();
		this.angle = new global::System.Windows.Forms.TextBox();
		this.lblDegree = new global::System.Windows.Forms.Label();
		this.radClockwise = new global::System.Windows.Forms.RadioButton();
		this.radAnticlockwise = new global::System.Windows.Forms.RadioButton();
		this.gbDirection = new global::System.Windows.Forms.GroupBox();
		this.gbOrigin = new global::System.Windows.Forms.GroupBox();
		this.radPlayfield = new global::System.Windows.Forms.RadioButton();
		this.radSelection = new global::System.Windows.Forms.RadioButton();
		this.trRotate = new global::System.Windows.Forms.TrackBar();
		this.gbDirection.SuspendLayout();
		this.gbOrigin.SuspendLayout();
		((global::System.ComponentModel.ISupportInitialize)this.trRotate).BeginInit();
		base.SuspendLayout();
		this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.Location = new global::System.Drawing.Point(202, 155);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new global::System.Drawing.Size(86, 34);
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
		this.btnOk.Location = new global::System.Drawing.Point(12, 155);
		this.btnOk.Name = "btnOk";
		this.btnOk.Size = new global::System.Drawing.Size(182, 34);
		this.btnOk.TabIndex = 1;
		this.btnOk.Text = "OK";
		this.btnOk.UseVisualStyleBackColor = true;
		this.btnOk.Click += new global::System.EventHandler(this.btnOk_Click);
		this.lblRotate.AutoSize = true;
		this.lblRotate.Location = new global::System.Drawing.Point(22, 11);
		this.lblRotate.Name = "lblRotate";
		this.lblRotate.Size = new global::System.Drawing.Size(162, 14);
		this.lblRotate.TabIndex = 5;
		this.lblRotate.Text = "Enter an angle to rotate by:";
		this.angle.Location = new global::System.Drawing.Point(200, 31);
		this.angle.Name = "angle";
		this.angle.Size = new global::System.Drawing.Size(48, 20);
		this.angle.TabIndex = 0;
		this.angle.Text = "0";
		this.angle.TextChanged += new global::System.EventHandler(this.angle_TextChanged);
		this.lblDegree.AutoSize = true;
		this.lblDegree.Location = new global::System.Drawing.Point(250, 32);
		this.lblDegree.Name = "lblDegree";
		this.lblDegree.Size = new global::System.Drawing.Size(13, 14);
		this.lblDegree.TabIndex = 7;
		this.lblDegree.Text = "°";
		this.radClockwise.AutoSize = true;
		this.radClockwise.Checked = true;
		this.radClockwise.Location = new global::System.Drawing.Point(15, 20);
		this.radClockwise.Name = "radClockwise";
		this.radClockwise.Size = new global::System.Drawing.Size(77, 18);
		this.radClockwise.TabIndex = 8;
		this.radClockwise.TabStop = true;
		this.radClockwise.Text = "Clockwise";
		this.radClockwise.UseVisualStyleBackColor = true;
		this.radClockwise.CheckedChanged += delegate(object sender, global::System.EventArgs e)
		{
			this.radAnticlockwise.Checked = !this.radClockwise.Checked;
			this.method_8();
		};
		this.radAnticlockwise.AutoSize = true;
		this.radAnticlockwise.Location = new global::System.Drawing.Point(15, 41);
		this.radAnticlockwise.Name = "radAnticlockwise";
		this.radAnticlockwise.Size = new global::System.Drawing.Size(103, 18);
		this.radAnticlockwise.TabIndex = 9;
		this.radAnticlockwise.Text = "Anti-Clockwise";
		this.radAnticlockwise.UseVisualStyleBackColor = true;
		this.gbDirection.Controls.Add(this.radClockwise);
		this.gbDirection.Controls.Add(this.radAnticlockwise);
		this.gbDirection.Location = new global::System.Drawing.Point(12, 76);
		this.gbDirection.Name = "gbDirection";
		this.gbDirection.Size = new global::System.Drawing.Size(132, 73);
		this.gbDirection.TabIndex = 10;
		this.gbDirection.TabStop = false;
		this.gbDirection.Text = "Direction";
		this.gbOrigin.Controls.Add(this.radPlayfield);
		this.gbOrigin.Controls.Add(this.radSelection);
		this.gbOrigin.Location = new global::System.Drawing.Point(154, 76);
		this.gbOrigin.Name = "gbOrigin";
		this.gbOrigin.Size = new global::System.Drawing.Size(134, 73);
		this.gbOrigin.TabIndex = 11;
		this.gbOrigin.TabStop = false;
		this.gbOrigin.Text = "Origin";
		this.radPlayfield.AutoSize = true;
		this.radPlayfield.Checked = true;
		this.radPlayfield.Location = new global::System.Drawing.Point(15, 20);
		this.radPlayfield.Name = "radPlayfield";
		this.radPlayfield.Size = new global::System.Drawing.Size(109, 18);
		this.radPlayfield.TabIndex = 8;
		this.radPlayfield.TabStop = true;
		this.radPlayfield.Text = "Playfield Centre";
		this.radPlayfield.UseVisualStyleBackColor = true;
		this.radPlayfield.CheckedChanged += new global::System.EventHandler(this.radPlayfield_CheckedChanged);
		this.radSelection.AutoSize = true;
		this.radSelection.Location = new global::System.Drawing.Point(15, 41);
		this.radSelection.Name = "radSelection";
		this.radSelection.Size = new global::System.Drawing.Size(116, 18);
		this.radSelection.TabIndex = 9;
		this.radSelection.Text = "Selection Centre";
		this.radSelection.UseVisualStyleBackColor = true;
		this.trRotate.LargeChange = 45;
		this.trRotate.Location = new global::System.Drawing.Point(20, 30);
		this.trRotate.Maximum = 180;
		this.trRotate.Minimum = -180;
		this.trRotate.Name = "trRotate";
		this.trRotate.Size = new global::System.Drawing.Size(174, 42);
		this.trRotate.TabIndex = 12;
		this.trRotate.TickFrequency = 45;
		this.trRotate.Scroll += delegate(object sender, global::System.EventArgs e)
		{
			this.angle.Text = this.trRotate.Value.ToString();
		};
		base.AcceptButton = this.btnOk;
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new global::System.Drawing.Size(297, 201);
		base.Controls.Add(this.trRotate);
		base.Controls.Add(this.gbOrigin);
		base.Controls.Add(this.gbDirection);
		base.Controls.Add(this.lblDegree);
		base.Controls.Add(this.angle);
		base.Controls.Add(this.lblRotate);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnOk);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "RotateBy";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Rotate by";
		base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.RotateBy_FormClosing);
		this.gbDirection.ResumeLayout(false);
		this.gbDirection.PerformLayout();
		this.gbOrigin.ResumeLayout(false);
		this.gbOrigin.PerformLayout();
		((global::System.ComponentModel.ISupportInitialize)this.trRotate).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x040022F8 RID: 8952
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x040022F9 RID: 8953
	private global::System.Windows.Forms.Button btnCancel;

	// Token: 0x040022FA RID: 8954
	private global::System.Windows.Forms.Button btnOk;

	// Token: 0x040022FB RID: 8955
	private global::System.Windows.Forms.Label lblRotate;

	// Token: 0x040022FC RID: 8956
	private global::System.Windows.Forms.TextBox angle;

	// Token: 0x040022FD RID: 8957
	private global::System.Windows.Forms.Label lblDegree;

	// Token: 0x040022FE RID: 8958
	private global::System.Windows.Forms.RadioButton radClockwise;

	// Token: 0x040022FF RID: 8959
	private global::System.Windows.Forms.RadioButton radAnticlockwise;

	// Token: 0x04002300 RID: 8960
	private global::System.Windows.Forms.GroupBox gbDirection;

	// Token: 0x04002301 RID: 8961
	private global::System.Windows.Forms.GroupBox gbOrigin;

	// Token: 0x04002302 RID: 8962
	private global::System.Windows.Forms.RadioButton radPlayfield;

	// Token: 0x04002303 RID: 8963
	private global::System.Windows.Forms.RadioButton radSelection;

	// Token: 0x04002304 RID: 8964
	private global::System.Windows.Forms.TrackBar trRotate;
}
