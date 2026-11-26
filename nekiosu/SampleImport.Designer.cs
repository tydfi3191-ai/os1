// Token: 0x0200063E RID: 1598
public sealed partial class SampleImport : global::GForm1
{
	// Token: 0x0600307F RID: 12415 RVA: 0x00024BED File Offset: 0x00022DED
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x06003080 RID: 12416 RVA: 0x0012F7E4 File Offset: 0x0012D9E4
	private void InitializeComponent()
	{
		this.icontainer_0 = new global::System.ComponentModel.Container();
		this.b_cancel = new global::System.Windows.Forms.Button();
		this.b_apply = new global::System.Windows.Forms.Button();
		this.b_open = new global::System.Windows.Forms.Button();
		this.b_reset = new global::System.Windows.Forms.Button();
		this.b_play = new global::System.Windows.Forms.Button();
		this.lb_sample = new global::System.Windows.Forms.ListBox();
		this.nud_vol = new global::System.Windows.Forms.NumericUpDown();
		this.label1 = new global::System.Windows.Forms.Label();
		this.b_del = new global::System.Windows.Forms.Button();
		this.groupBox1 = new global::System.Windows.Forms.GroupBox();
		this.nud_custom = new global::System.Windows.Forms.NumericUpDown();
		this.cb_basic = new global::System.Windows.Forms.CheckBox();
		this.label3 = new global::System.Windows.Forms.Label();
		this.toolTip_0 = new global::System.Windows.Forms.ToolTip(this.icontainer_0);
		this.b_sample = new global::System.Windows.Forms.Button();
		this.b_list = new global::System.Windows.Forms.Button();
		((global::System.ComponentModel.ISupportInitialize)this.nud_vol).BeginInit();
		this.groupBox1.SuspendLayout();
		((global::System.ComponentModel.ISupportInitialize)this.nud_custom).BeginInit();
		base.SuspendLayout();
		this.b_cancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
		this.b_cancel.Location = new global::System.Drawing.Point(333, 305);
		this.b_cancel.Name = "b_cancel";
		this.b_cancel.Size = new global::System.Drawing.Size(86, 30);
		this.b_cancel.TabIndex = 4;
		this.b_cancel.Text = "Cancel";
		this.b_cancel.UseVisualStyleBackColor = true;
		this.b_cancel.Click += new global::System.EventHandler(this.b_cancel_Click);
		this.b_apply.Location = new global::System.Drawing.Point(283, 219);
		this.b_apply.Name = "b_apply";
		this.b_apply.Size = new global::System.Drawing.Size(86, 30);
		this.b_apply.TabIndex = 3;
		this.b_apply.Text = "Apply";
		this.toolTip_0.SetToolTip(this.b_apply, "Apply to selected notes");
		this.b_apply.UseVisualStyleBackColor = true;
		this.b_apply.Click += delegate(object sender, global::System.EventArgs e)
		{
			if (this.cb_basic.Checked)
			{
				this.gclass572_0.gclass808_0.method_55((int)this.nud_custom.Value, (int)this.nud_vol.Value);
			}
			else
			{
				if (this.lb_sample.SelectedItem == null)
				{
					global::GClass1233.smethod_1("You havn't selected a sample yet.", 2000, (global::GEnum197)0);
					return;
				}
				string a = this.lb_sample.SelectedItem.ToString();
				if (a == "None")
				{
					this.gclass572_0.gclass808_0.method_54(string.Empty, (int)this.nud_vol.Value);
				}
				else
				{
					this.gclass572_0.gclass808_0.method_54(a, (int)this.nud_vol.Value);
				}
			}
			global::GClass1233.smethod_1("Done", 1000, (global::GEnum197)0);
		};
		this.b_open.Location = new global::System.Drawing.Point(232, 178);
		this.b_open.Name = "b_open";
		this.b_open.Size = new global::System.Drawing.Size(86, 30);
		this.b_open.TabIndex = 6;
		this.b_open.Text = "Import";
		this.b_open.UseVisualStyleBackColor = true;
		this.b_open.Click += new global::System.EventHandler(this.b_open_Click);
		this.b_reset.Location = new global::System.Drawing.Point(232, 305);
		this.b_reset.Name = "b_reset";
		this.b_reset.Size = new global::System.Drawing.Size(86, 30);
		this.b_reset.TabIndex = 14;
		this.b_reset.Text = "Reset";
		this.toolTip_0.SetToolTip(this.b_reset, "Reset selected notes' sample");
		this.b_reset.UseVisualStyleBackColor = true;
		this.b_reset.Click += new global::System.EventHandler(this.b_reset_Click);
		this.b_play.Location = new global::System.Drawing.Point(284, 136);
		this.b_play.Name = "b_play";
		this.b_play.Size = new global::System.Drawing.Size(86, 30);
		this.b_play.TabIndex = 15;
		this.b_play.Text = "Play";
		this.b_play.UseVisualStyleBackColor = true;
		this.b_play.Click += new global::System.EventHandler(this.b_play_Click);
		this.lb_sample.FormattingEnabled = true;
		this.lb_sample.ItemHeight = 12;
		this.lb_sample.Location = new global::System.Drawing.Point(8, 11);
		this.lb_sample.Name = "lb_sample";
		this.lb_sample.Size = new global::System.Drawing.Size(204, 328);
		this.lb_sample.TabIndex = 16;
		this.lb_sample.SelectedIndexChanged += delegate(object sender, global::System.EventArgs e)
		{
			if (this.lb_sample.SelectedItem != null)
			{
				string a = this.lb_sample.SelectedItem.ToString();
				if (a == "None")
				{
					global::SampleImport.string_0 = string.Empty;
					return;
				}
				global::SampleImport.string_0 = a;
			}
		};
		this.lb_sample.DoubleClick += new global::System.EventHandler(this.lb_sample_DoubleClick);
		global::System.Windows.Forms.NumericUpDown numericUpDown = this.nud_vol;
		int[] array = new int[4];
		array[0] = 5;
		numericUpDown.Increment = new decimal(array);
		this.nud_vol.Location = new global::System.Drawing.Point(95, 58);
		global::System.Windows.Forms.NumericUpDown numericUpDown2 = this.nud_vol;
		int[] array2 = new int[4];
		array2[0] = 8;
		numericUpDown2.Minimum = new decimal(array2);
		this.nud_vol.Name = "nud_vol";
		this.nud_vol.Size = new global::System.Drawing.Size(85, 21);
		this.nud_vol.TabIndex = 17;
		this.nud_vol.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
		global::System.Windows.Forms.NumericUpDown numericUpDown3 = this.nud_vol;
		int[] array3 = new int[4];
		array3[0] = 70;
		numericUpDown3.Value = new decimal(array3);
		this.label1.AutoSize = true;
		this.label1.Location = new global::System.Drawing.Point(12, 60);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(51, 15);
		this.label1.TabIndex = 18;
		this.label1.Text = "Volume";
		this.b_del.Location = new global::System.Drawing.Point(334, 178);
		this.b_del.Name = "b_del";
		this.b_del.Size = new global::System.Drawing.Size(85, 29);
		this.b_del.TabIndex = 19;
		this.b_del.Text = "Delete";
		this.b_del.UseVisualStyleBackColor = true;
		this.b_del.Click += delegate(object sender, global::System.EventArgs e)
		{
			if (this.lb_sample.SelectedItem != null)
			{
				string text = this.lb_sample.SelectedItem.ToString();
				if (!(text == "None"))
				{
					global::GClass1519.smethod_49(text.Substring(0, text.LastIndexOf('.')));
					this.lb_sample.Items.RemoveAt(this.lb_sample.SelectedIndex);
					global::SampleImport.list_0.Remove(text);
					string path = global::System.IO.Path.Combine(global::GClass1507.smethod_4().method_42(), text);
					if (global::System.IO.File.Exists(path))
					{
						global::System.IO.File.Delete(path);
					}
				}
			}
		};
		this.groupBox1.Controls.Add(this.nud_vol);
		this.groupBox1.Controls.Add(this.nud_custom);
		this.groupBox1.Controls.Add(this.label1);
		this.groupBox1.Controls.Add(this.cb_basic);
		this.groupBox1.Controls.Add(this.label3);
		this.groupBox1.Location = new global::System.Drawing.Point(232, 3);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new global::System.Drawing.Size(187, 119);
		this.groupBox1.TabIndex = 20;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Basic";
		this.nud_custom.Location = new global::System.Drawing.Point(95, 26);
		global::System.Windows.Forms.NumericUpDown numericUpDown4 = this.nud_custom;
		int[] array4 = new int[4];
		array4[0] = 1000;
		numericUpDown4.Maximum = new decimal(array4);
		this.nud_custom.Name = "nud_custom";
		this.nud_custom.Size = new global::System.Drawing.Size(85, 21);
		this.nud_custom.TabIndex = 21;
		this.nud_custom.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
		this.toolTip_0.SetToolTip(this.nud_custom, "0: Default\r\n1-1000: Custom");
		this.cb_basic.AutoSize = true;
		this.cb_basic.Location = new global::System.Drawing.Point(15, 92);
		this.cb_basic.Name = "cb_basic";
		this.cb_basic.Size = new global::System.Drawing.Size(128, 19);
		this.cb_basic.TabIndex = 2;
		this.cb_basic.Text = "Use basic sample";
		this.cb_basic.UseVisualStyleBackColor = true;
		this.label3.AutoSize = true;
		this.label3.Location = new global::System.Drawing.Point(12, 28);
		this.label3.Name = "label3";
		this.label3.Size = new global::System.Drawing.Size(69, 15);
		this.label3.TabIndex = 1;
		this.label3.Text = "CustomSet";
		this.b_sample.Location = new global::System.Drawing.Point(232, 262);
		this.b_sample.Name = "b_sample";
		this.b_sample.Size = new global::System.Drawing.Size(86, 30);
		this.b_sample.TabIndex = 21;
		this.b_sample.Text = "Sample";
		this.toolTip_0.SetToolTip(this.b_sample, "Add as a sample event");
		this.b_sample.UseVisualStyleBackColor = true;
		this.b_sample.Click += new global::System.EventHandler(this.b_sample_Click);
		this.b_list.Location = new global::System.Drawing.Point(334, 262);
		this.b_list.Name = "b_list";
		this.b_list.Size = new global::System.Drawing.Size(86, 30);
		this.b_list.TabIndex = 22;
		this.b_list.Text = "Sample List";
		this.b_list.UseVisualStyleBackColor = true;
		this.b_list.Click += delegate(object sender, global::System.EventArgs e)
		{
			new global::SampleList().ShowDialog(global::GClass1187.smethod_0());
		};
		base.AcceptButton = this.b_apply;
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.CancelButton = this.b_cancel;
		base.ClientSize = new global::System.Drawing.Size(431, 351);
		base.Controls.Add(this.b_list);
		base.Controls.Add(this.b_sample);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.b_del);
		base.Controls.Add(this.lb_sample);
		base.Controls.Add(this.b_play);
		base.Controls.Add(this.b_reset);
		base.Controls.Add(this.b_open);
		base.Controls.Add(this.b_cancel);
		base.Controls.Add(this.b_apply);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "SampleImport";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Sample import";
		base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.SampleImport_FormClosing);
		((global::System.ComponentModel.ISupportInitialize)this.nud_vol).EndInit();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		((global::System.ComponentModel.ISupportInitialize)this.nud_custom).EndInit();
		base.ResumeLayout(false);
	}

	// Token: 0x0400230A RID: 8970
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x0400230B RID: 8971
	private global::System.Windows.Forms.Button b_cancel;

	// Token: 0x0400230C RID: 8972
	private global::System.Windows.Forms.Button b_apply;

	// Token: 0x0400230D RID: 8973
	private global::System.Windows.Forms.Button b_open;

	// Token: 0x0400230E RID: 8974
	private global::System.Windows.Forms.Button b_reset;

	// Token: 0x0400230F RID: 8975
	private global::System.Windows.Forms.Button b_play;

	// Token: 0x04002310 RID: 8976
	private global::System.Windows.Forms.ListBox lb_sample;

	// Token: 0x04002311 RID: 8977
	private global::System.Windows.Forms.NumericUpDown nud_vol;

	// Token: 0x04002312 RID: 8978
	private global::System.Windows.Forms.Label label1;

	// Token: 0x04002313 RID: 8979
	private global::System.Windows.Forms.Button b_del;

	// Token: 0x04002314 RID: 8980
	private global::System.Windows.Forms.GroupBox groupBox1;

	// Token: 0x04002315 RID: 8981
	private global::System.Windows.Forms.NumericUpDown nud_custom;

	// Token: 0x04002316 RID: 8982
	private global::System.Windows.Forms.CheckBox cb_basic;

	// Token: 0x04002317 RID: 8983
	private global::System.Windows.Forms.Label label3;

	// Token: 0x04002318 RID: 8984
	private global::System.Windows.Forms.ToolTip toolTip_0;

	// Token: 0x04002319 RID: 8985
	private global::System.Windows.Forms.Button b_sample;

	// Token: 0x0400231A RID: 8986
	private global::System.Windows.Forms.Button b_list;
}
