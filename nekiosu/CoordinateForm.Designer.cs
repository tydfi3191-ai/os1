// Token: 0x02000633 RID: 1587
public sealed partial class CoordinateForm : global::GForm1
{
	// Token: 0x06003026 RID: 12326 RVA: 0x00024782 File Offset: 0x00022982
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x06003027 RID: 12327 RVA: 0x0012BB74 File Offset: 0x00129D74
	private void InitializeComponent()
	{
		this.label1 = new global::System.Windows.Forms.Label();
		this.label2 = new global::System.Windows.Forms.Label();
		this.nud_x = new global::System.Windows.Forms.NumericUpDown();
		this.nud_y = new global::System.Windows.Forms.NumericUpDown();
		this.label3 = new global::System.Windows.Forms.Label();
		this.cb_relative = new global::System.Windows.Forms.CheckBox();
		this.bt_ok = new global::System.Windows.Forms.Button();
		this.bt_cancel = new global::System.Windows.Forms.Button();
		((global::System.ComponentModel.ISupportInitialize)this.nud_x).BeginInit();
		((global::System.ComponentModel.ISupportInitialize)this.nud_y).BeginInit();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Location = new global::System.Drawing.Point(12, 9);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(109, 15);
		this.label1.TabIndex = 0;
		this.label1.Text = "Move note(s) to...";
		this.label2.AutoSize = true;
		this.label2.Location = new global::System.Drawing.Point(12, 35);
		this.label2.Name = "label2";
		this.label2.Size = new global::System.Drawing.Size(18, 15);
		this.label2.TabIndex = 1;
		this.label2.Text = "X:";
		this.nud_x.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.nud_x.Location = new global::System.Drawing.Point(33, 33);
		global::System.Windows.Forms.NumericUpDown numericUpDown = this.nud_x;
		int[] array = new int[4];
		array[0] = 512;
		numericUpDown.Maximum = new decimal(array);
		this.nud_x.Name = "nud_x";
		this.nud_x.Size = new global::System.Drawing.Size(98, 21);
		this.nud_x.TabIndex = 2;
		this.nud_x.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
		this.nud_x.ValueChanged += new global::System.EventHandler(this.nud_x_ValueChanged);
		this.nud_x.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.nud_x_KeyUp);
		this.nud_y.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.nud_y.Location = new global::System.Drawing.Point(171, 33);
		global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.nud_y;
		int[] array2 = new int[4];
		array2[0] = 384;
		numericUpDown2.Maximum = new decimal(array2);
		this.nud_y.Name = "nud_y";
		this.nud_y.Size = new global::System.Drawing.Size(98, 21);
		this.nud_y.TabIndex = 4;
		this.nud_y.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
		this.nud_y.ValueChanged += new global::System.EventHandler(this.nud_y_ValueChanged);
		this.nud_y.KeyUp += new global::System.Windows.Forms.KeyEventHandler(this.nud_y_KeyUp);
		this.label3.AutoSize = true;
		this.label3.Location = new global::System.Drawing.Point(150, 35);
		this.label3.Name = "label3";
		this.label3.Size = new global::System.Drawing.Size(17, 15);
		this.label3.TabIndex = 3;
		this.label3.Text = "Y:";
		this.cb_relative.AutoSize = true;
		this.cb_relative.Location = new global::System.Drawing.Point(15, 63);
		this.cb_relative.Name = "cb_relative";
		this.cb_relative.Size = new global::System.Drawing.Size(136, 19);
		this.cb_relative.TabIndex = 5;
		this.cb_relative.Text = "Relative movement";
		this.cb_relative.UseVisualStyleBackColor = true;
		this.cb_relative.CheckedChanged += new global::System.EventHandler(this.cb_relative_CheckedChanged);
		this.bt_ok.Location = new global::System.Drawing.Point(13, 90);
		this.bt_ok.Name = "bt_ok";
		this.bt_ok.Size = new global::System.Drawing.Size(152, 32);
		this.bt_ok.TabIndex = 6;
		this.bt_ok.Text = "OK";
		this.bt_ok.UseVisualStyleBackColor = true;
		this.bt_ok.Click += new global::System.EventHandler(this.bt_ok_Click);
		this.bt_cancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
		this.bt_cancel.Location = new global::System.Drawing.Point(171, 90);
		this.bt_cancel.Name = "bt_cancel";
		this.bt_cancel.Size = new global::System.Drawing.Size(98, 32);
		this.bt_cancel.TabIndex = 7;
		this.bt_cancel.Text = "Cancel";
		this.bt_cancel.UseVisualStyleBackColor = true;
		this.bt_cancel.Click += delegate(object sender, global::System.EventArgs e)
		{
			this.gclass572_0.gclass902_0.method_19(true, true);
			base.Close();
		};
		base.AcceptButton = this.bt_ok;
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.CancelButton = this.bt_cancel;
		base.ClientSize = new global::System.Drawing.Size(282, 128);
		base.Controls.Add(this.bt_cancel);
		base.Controls.Add(this.bt_ok);
		base.Controls.Add(this.cb_relative);
		base.Controls.Add(this.nud_y);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.nud_x);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.label1);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "CoordinateForm";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Coordinate ";
		base.TopMost = true;
		base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.CoordinateForm_FormClosing);
		((global::System.ComponentModel.ISupportInitialize)this.nud_x).EndInit();
		((global::System.ComponentModel.ISupportInitialize)this.nud_y).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x040022AD RID: 8877
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x040022AE RID: 8878
	private global::System.Windows.Forms.Label label1;

	// Token: 0x040022AF RID: 8879
	private global::System.Windows.Forms.Label label2;

	// Token: 0x040022B0 RID: 8880
	private global::System.Windows.Forms.NumericUpDown nud_x;

	// Token: 0x040022B1 RID: 8881
	private global::System.Windows.Forms.NumericUpDown nud_y;

	// Token: 0x040022B2 RID: 8882
	private global::System.Windows.Forms.Label label3;

	// Token: 0x040022B3 RID: 8883
	private global::System.Windows.Forms.CheckBox cb_relative;

	// Token: 0x040022B4 RID: 8884
	private global::System.Windows.Forms.Button bt_ok;

	// Token: 0x040022B5 RID: 8885
	private global::System.Windows.Forms.Button bt_cancel;
}
