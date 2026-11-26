// Token: 0x02000635 RID: 1589
public sealed partial class ImportBMS : global::GForm1
{
	// Token: 0x06003035 RID: 12341 RVA: 0x0002487A File Offset: 0x00022A7A
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x06003036 RID: 12342 RVA: 0x0012C4DC File Offset: 0x0012A6DC
	private void InitializeComponent()
	{
		this.b_file = new global::System.Windows.Forms.Button();
		this.tb_file = new global::System.Windows.Forms.TextBox();
		this.cb_meta = new global::System.Windows.Forms.CheckBox();
		this.label1 = new global::System.Windows.Forms.Label();
		this.cb_encode = new global::System.Windows.Forms.ComboBox();
		this.cb_image = new global::System.Windows.Forms.CheckBox();
		this.cb_sample = new global::System.Windows.Forms.CheckBox();
		this.cb_clear = new global::System.Windows.Forms.CheckBox();
		this.b_start = new global::System.Windows.Forms.Button();
		this.b_cancel = new global::System.Windows.Forms.Button();
		this.openFileDialog_0 = new global::System.Windows.Forms.OpenFileDialog();
		this.cb_effect = new global::System.Windows.Forms.CheckBox();
		base.SuspendLayout();
		this.b_file.Location = new global::System.Drawing.Point(11, 11);
		this.b_file.Name = "b_file";
		this.b_file.Size = new global::System.Drawing.Size(75, 23);
		this.b_file.TabIndex = 0;
		this.b_file.Text = "Select file";
		this.b_file.UseVisualStyleBackColor = true;
		this.b_file.Click += new global::System.EventHandler(this.b_file_Click);
		this.tb_file.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.tb_file.Location = new global::System.Drawing.Point(92, 12);
		this.tb_file.Name = "tb_file";
		this.tb_file.ReadOnly = true;
		this.tb_file.Size = new global::System.Drawing.Size(244, 21);
		this.tb_file.TabIndex = 1;
		this.cb_meta.AutoSize = true;
		this.cb_meta.Location = new global::System.Drawing.Point(12, 48);
		this.cb_meta.Name = "cb_meta";
		this.cb_meta.Size = new global::System.Drawing.Size(115, 21);
		this.cb_meta.TabIndex = 2;
		this.cb_meta.Text = "Override meta ";
		this.cb_meta.UseVisualStyleBackColor = true;
		this.cb_meta.CheckedChanged += new global::System.EventHandler(this.cb_meta_CheckedChanged);
		this.label1.AutoSize = true;
		this.label1.Location = new global::System.Drawing.Point(153, 49);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(74, 17);
		this.label1.TabIndex = 3;
		this.label1.Text = "File encode";
		this.cb_encode.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cb_encode.Enabled = false;
		this.cb_encode.FormattingEnabled = true;
		this.cb_encode.Items.AddRange(new object[]
		{
			"utf-8",
			"gb2312",
			"big5",
			"shift_jis"
		});
		this.cb_encode.Location = new global::System.Drawing.Point(233, 49);
		this.cb_encode.Name = "cb_encode";
		this.cb_encode.Size = new global::System.Drawing.Size(103, 20);
		this.cb_encode.TabIndex = 4;
		this.cb_image.AutoSize = true;
		this.cb_image.Checked = true;
		this.cb_image.CheckState = global::System.Windows.Forms.CheckState.Checked;
		this.cb_image.Location = new global::System.Drawing.Point(12, 79);
		this.cb_image.Name = "cb_image";
		this.cb_image.Size = new global::System.Drawing.Size(193, 21);
		this.cb_image.TabIndex = 5;
		this.cb_image.Text = "Override background image";
		this.cb_image.UseVisualStyleBackColor = true;
		this.cb_sample.AutoSize = true;
		this.cb_sample.Location = new global::System.Drawing.Point(12, 112);
		this.cb_sample.Name = "cb_sample";
		this.cb_sample.Size = new global::System.Drawing.Size(148, 21);
		this.cb_sample.TabIndex = 6;
		this.cb_sample.Text = "Ignore note samples";
		this.cb_sample.UseVisualStyleBackColor = true;
		this.cb_clear.AutoSize = true;
		this.cb_clear.Checked = true;
		this.cb_clear.CheckState = global::System.Windows.Forms.CheckState.Checked;
		this.cb_clear.Location = new global::System.Drawing.Point(12, 183);
		this.cb_clear.Name = "cb_clear";
		this.cb_clear.Size = new global::System.Drawing.Size(196, 21);
		this.cb_clear.TabIndex = 7;
		this.cb_clear.Text = "Clear all notes before import";
		this.cb_clear.UseVisualStyleBackColor = true;
		this.b_start.Location = new global::System.Drawing.Point(12, 226);
		this.b_start.Name = "b_start";
		this.b_start.Size = new global::System.Drawing.Size(215, 38);
		this.b_start.TabIndex = 8;
		this.b_start.Text = "Start";
		this.b_start.UseVisualStyleBackColor = true;
		this.b_start.Click += new global::System.EventHandler(this.b_start_Click);
		this.b_cancel.Location = new global::System.Drawing.Point(244, 226);
		this.b_cancel.Name = "b_cancel";
		this.b_cancel.Size = new global::System.Drawing.Size(93, 38);
		this.b_cancel.TabIndex = 9;
		this.b_cancel.Text = "Cancel";
		this.b_cancel.UseVisualStyleBackColor = true;
		this.b_cancel.Click += new global::System.EventHandler(this.b_cancel_Click);
		this.openFileDialog_0.FileName = "openFileDialog1";
		this.openFileDialog_0.Filter = "BMS file|*.bms;*.bme";
		this.cb_effect.AutoSize = true;
		this.cb_effect.Location = new global::System.Drawing.Point(12, 144);
		this.cb_effect.Name = "cb_effect";
		this.cb_effect.Size = new global::System.Drawing.Size(154, 21);
		this.cb_effect.TabIndex = 10;
		this.cb_effect.Text = "Ignore effect samples";
		this.cb_effect.UseVisualStyleBackColor = true;
		base.AcceptButton = this.b_start;
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.ClientSize = new global::System.Drawing.Size(349, 282);
		base.Controls.Add(this.cb_effect);
		base.Controls.Add(this.b_cancel);
		base.Controls.Add(this.b_start);
		base.Controls.Add(this.cb_clear);
		base.Controls.Add(this.cb_sample);
		base.Controls.Add(this.cb_image);
		base.Controls.Add(this.cb_encode);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.cb_meta);
		base.Controls.Add(this.tb_file);
		base.Controls.Add(this.b_file);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "ImportBMS";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Import from bms";
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x040022B9 RID: 8889
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x040022BA RID: 8890
	private global::System.Windows.Forms.Button b_file;

	// Token: 0x040022BB RID: 8891
	private global::System.Windows.Forms.TextBox tb_file;

	// Token: 0x040022BC RID: 8892
	private global::System.Windows.Forms.CheckBox cb_meta;

	// Token: 0x040022BD RID: 8893
	private global::System.Windows.Forms.Label label1;

	// Token: 0x040022BE RID: 8894
	private global::System.Windows.Forms.ComboBox cb_encode;

	// Token: 0x040022BF RID: 8895
	private global::System.Windows.Forms.CheckBox cb_image;

	// Token: 0x040022C0 RID: 8896
	private global::System.Windows.Forms.CheckBox cb_sample;

	// Token: 0x040022C1 RID: 8897
	private global::System.Windows.Forms.CheckBox cb_clear;

	// Token: 0x040022C2 RID: 8898
	private global::System.Windows.Forms.Button b_start;

	// Token: 0x040022C3 RID: 8899
	private global::System.Windows.Forms.Button b_cancel;

	// Token: 0x040022C4 RID: 8900
	private global::System.Windows.Forms.OpenFileDialog openFileDialog_0;

	// Token: 0x040022C5 RID: 8901
	private global::System.Windows.Forms.CheckBox cb_effect;
}
