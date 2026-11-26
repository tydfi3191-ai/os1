// Token: 0x02000638 RID: 1592
public sealed partial class OpenDialog : global::GForm1
{
	// Token: 0x0600304D RID: 12365 RVA: 0x00024976 File Offset: 0x00022B76
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x0600304E RID: 12366 RVA: 0x0012D938 File Offset: 0x0012BB38
	private void InitializeComponent()
	{
		this.listBox1 = new global::System.Windows.Forms.ListBox();
		this.label1 = new global::System.Windows.Forms.Label();
		this.checkBoxAutosave = new global::System.Windows.Forms.CheckBox();
		this.panel1 = new global::System.Windows.Forms.Panel();
		this.panel1.SuspendLayout();
		base.SuspendLayout();
		this.listBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
		this.listBox1.FormattingEnabled = true;
		this.listBox1.Location = new global::System.Drawing.Point(0, 0);
		this.listBox1.Margin = new global::System.Windows.Forms.Padding(0);
		this.listBox1.Name = "listBox1";
		this.listBox1.Size = new global::System.Drawing.Size(165, 116);
		this.listBox1.TabIndex = 0;
		this.listBox1.SelectedIndexChanged += delegate(object sender, global::System.EventArgs e)
		{
			string string_ = global::GClass1507.smethod_4().string_16;
			string fileName = global::System.IO.Path.GetFileName(this.method_9());
			if (!(string_ == fileName))
			{
				if (this.bool_1)
				{
					if (fileName == null)
					{
						this.gclass572_0.method_61(null);
						return;
					}
					global::GClass1051 gclass = global::GClass1507.smethod_6(fileName);
					if (gclass != null && gclass != global::GClass1507.smethod_4() && gclass.method_2() == global::GEnum149.OsuMania && !this.gclass572_0.method_61(gclass))
					{
						global::System.Windows.Forms.MessageBox.Show("Cannot load this file!");
						return;
					}
				}
				else
				{
					if (this.checkBoxAutosave.Checked)
					{
						this.gclass572_0.method_63(false);
					}
					else if (!this.gclass572_0.method_63(true))
					{
						this.method_8(global::GClass1507.smethod_4());
						return;
					}
					if (!global::GClass1507.smethod_5(fileName, true))
					{
						global::GClass1507.smethod_32(false);
						global::GClass1507.smethod_5(fileName, true);
					}
					global::GClass1051 gclass2 = global::GClass1507.smethod_4();
					if (gclass2 != null)
					{
						if (gclass2.string_16 != string_)
						{
							this.gclass572_0.method_32(gclass2, false, false);
							this.gclass572_0.gclass902_0.method_33();
							return;
						}
					}
					else
					{
						global::GClass1507.smethod_5(string_, true);
						global::System.Windows.Forms.MessageBox.Show("Cannot load this file!");
					}
				}
			}
		};
		this.label1.Location = new global::System.Drawing.Point(4, 2);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(159, 18);
		this.label1.TabIndex = 1;
		this.label1.Text = "Available Difficulties:";
		this.checkBoxAutosave.AutoSize = true;
		this.checkBoxAutosave.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.checkBoxAutosave.Location = new global::System.Drawing.Point(7, 142);
		this.checkBoxAutosave.Name = "checkBoxAutosave";
		this.checkBoxAutosave.Size = new global::System.Drawing.Size(160, 20);
		this.checkBoxAutosave.TabIndex = 1;
		this.checkBoxAutosave.Text = "Save without prompting";
		this.checkBoxAutosave.UseVisualStyleBackColor = true;
		this.panel1.Controls.Add(this.listBox1);
		this.panel1.Location = new global::System.Drawing.Point(7, 20);
		this.panel1.Name = "panel1";
		this.panel1.Size = new global::System.Drawing.Size(165, 116);
		this.panel1.TabIndex = 0;
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.ClientSize = new global::System.Drawing.Size(179, 166);
		base.Controls.Add(this.panel1);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.checkBoxAutosave);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		base.KeyPreview = true;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "OpenDialog";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.Manual;
		this.Text = "Difficulty Selection";
		base.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.OpenDialog_KeyDown);
		this.panel1.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x040022DB RID: 8923
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x040022DC RID: 8924
	private global::System.Windows.Forms.ListBox listBox1;

	// Token: 0x040022DD RID: 8925
	private global::System.Windows.Forms.Label label1;

	// Token: 0x040022DE RID: 8926
	private global::System.Windows.Forms.CheckBox checkBoxAutosave;

	// Token: 0x040022DF RID: 8927
	private global::System.Windows.Forms.Panel panel1;
}
