// Token: 0x0200091A RID: 2330
public sealed partial class FileColissionDialog : global::System.Windows.Forms.Form
{
	// Token: 0x0600425F RID: 16991 RVA: 0x0002F8A7 File Offset: 0x0002DAA7
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x06004260 RID: 16992 RVA: 0x001AC4D8 File Offset: 0x001AA6D8
	private void InitializeComponent()
	{
		this.BtnYes = new global::System.Windows.Forms.Button();
		this.BtnNo = new global::System.Windows.Forms.Button();
		this.BtnYesToAll = new global::System.Windows.Forms.Button();
		this.BtnNoToAll = new global::System.Windows.Forms.Button();
		this.label1 = new global::System.Windows.Forms.Label();
		this.panel1 = new global::System.Windows.Forms.Panel();
		this.LblModifiedExtracted = new global::System.Windows.Forms.Label();
		this.LblFilesizeExtracted = new global::System.Windows.Forms.Label();
		this.label5 = new global::System.Windows.Forms.Label();
		this.LblLocationExtracted = new global::System.Windows.Forms.Label();
		this.label2 = new global::System.Windows.Forms.Label();
		this.label6 = new global::System.Windows.Forms.Label();
		this.panel2 = new global::System.Windows.Forms.Panel();
		this.LblModifiedOsz2 = new global::System.Windows.Forms.Label();
		this.LblFilesizeOsz2 = new global::System.Windows.Forms.Label();
		this.label8 = new global::System.Windows.Forms.Label();
		this.LblLocationOsz2 = new global::System.Windows.Forms.Label();
		this.label11 = new global::System.Windows.Forms.Label();
		global::System.Windows.Forms.Label label = new global::System.Windows.Forms.Label();
		global::System.Windows.Forms.Label label2 = new global::System.Windows.Forms.Label();
		this.panel1.SuspendLayout();
		this.panel2.SuspendLayout();
		base.SuspendLayout();
		label.AutoSize = true;
		label.Location = new global::System.Drawing.Point(4, 33);
		label.Name = "label4";
		label.Size = new global::System.Drawing.Size(44, 13);
		label.TabIndex = 2;
		label.Text = "Filesize:";
		label2.AutoSize = true;
		label2.Location = new global::System.Drawing.Point(4, 29);
		label2.Name = "label9";
		label2.Size = new global::System.Drawing.Size(44, 13);
		label2.TabIndex = 2;
		label2.Text = "Filesize:";
		this.BtnYes.Location = new global::System.Drawing.Point(80, 241);
		this.BtnYes.Name = "BtnYes";
		this.BtnYes.Size = new global::System.Drawing.Size(75, 23);
		this.BtnYes.TabIndex = 0;
		this.BtnYes.Text = "Yes";
		this.BtnYes.UseVisualStyleBackColor = true;
		this.BtnYes.Click += new global::System.EventHandler(this.BtnNoToAll_Click);
		this.BtnNo.Location = new global::System.Drawing.Point(176, 241);
		this.BtnNo.Name = "BtnNo";
		this.BtnNo.Size = new global::System.Drawing.Size(75, 23);
		this.BtnNo.TabIndex = 1;
		this.BtnNo.Text = "No";
		this.BtnNo.UseVisualStyleBackColor = true;
		this.BtnNo.Click += new global::System.EventHandler(this.BtnNoToAll_Click);
		this.BtnYesToAll.Location = new global::System.Drawing.Point(276, 241);
		this.BtnYesToAll.Name = "BtnYesToAll";
		this.BtnYesToAll.Size = new global::System.Drawing.Size(75, 23);
		this.BtnYesToAll.TabIndex = 2;
		this.BtnYesToAll.Text = "Yes to all";
		this.BtnYesToAll.UseVisualStyleBackColor = true;
		this.BtnYesToAll.Click += new global::System.EventHandler(this.BtnNoToAll_Click);
		this.BtnNoToAll.Location = new global::System.Drawing.Point(373, 241);
		this.BtnNoToAll.Name = "BtnNoToAll";
		this.BtnNoToAll.Size = new global::System.Drawing.Size(75, 23);
		this.BtnNoToAll.TabIndex = 3;
		this.BtnNoToAll.Text = "No to all";
		this.BtnNoToAll.UseVisualStyleBackColor = true;
		this.BtnNoToAll.Click += new global::System.EventHandler(this.BtnNoToAll_Click);
		this.label1.Location = new global::System.Drawing.Point(34, 21);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(249, 16);
		this.label1.TabIndex = 4;
		this.label1.Text = "Do you want to replace the following file?";
		this.panel1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.panel1.Controls.Add(this.LblModifiedExtracted);
		this.panel1.Controls.Add(this.LblFilesizeExtracted);
		this.panel1.Controls.Add(this.label5);
		this.panel1.Controls.Add(label);
		this.panel1.Controls.Add(this.LblLocationExtracted);
		this.panel1.Controls.Add(this.label2);
		this.panel1.Location = new global::System.Drawing.Point(40, 45);
		this.panel1.Name = "panel1";
		this.panel1.Size = new global::System.Drawing.Size(470, 66);
		this.panel1.TabIndex = 5;
		this.LblModifiedExtracted.Location = new global::System.Drawing.Point(87, 46);
		this.LblModifiedExtracted.Name = "LblModifiedExtracted";
		this.LblModifiedExtracted.Size = new global::System.Drawing.Size(378, 13);
		this.LblModifiedExtracted.TabIndex = 5;
		this.LblFilesizeExtracted.Location = new global::System.Drawing.Point(87, 33);
		this.LblFilesizeExtracted.Name = "LblFilesizeExtracted";
		this.LblFilesizeExtracted.Size = new global::System.Drawing.Size(378, 13);
		this.LblFilesizeExtracted.TabIndex = 4;
		this.LblFilesizeExtracted.Click += new global::System.EventHandler(this.LblFilesizeExtracted_Click);
		this.label5.AutoSize = true;
		this.label5.Location = new global::System.Drawing.Point(4, 46);
		this.label5.Name = "label5";
		this.label5.Size = new global::System.Drawing.Size(75, 13);
		this.label5.TabIndex = 3;
		this.label5.Text = "Date modified:";
		this.LblLocationExtracted.Location = new global::System.Drawing.Point(84, 4);
		this.LblLocationExtracted.Name = "LblLocationExtracted";
		this.LblLocationExtracted.Size = new global::System.Drawing.Size(381, 26);
		this.LblLocationExtracted.TabIndex = 1;
		this.label2.AutoSize = true;
		this.label2.Location = new global::System.Drawing.Point(4, 4);
		this.label2.Name = "label2";
		this.label2.Size = new global::System.Drawing.Size(51, 13);
		this.label2.TabIndex = 0;
		this.label2.Text = "Location:";
		this.label6.AutoSize = true;
		this.label6.Location = new global::System.Drawing.Point(37, 124);
		this.label6.Name = "label6";
		this.label6.Size = new global::System.Drawing.Size(29, 13);
		this.label6.TabIndex = 6;
		this.label6.Text = "With";
		this.panel2.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.panel2.Controls.Add(this.LblModifiedOsz2);
		this.panel2.Controls.Add(this.LblFilesizeOsz2);
		this.panel2.Controls.Add(this.label8);
		this.panel2.Controls.Add(label2);
		this.panel2.Controls.Add(this.LblLocationOsz2);
		this.panel2.Controls.Add(this.label11);
		this.panel2.Location = new global::System.Drawing.Point(40, 153);
		this.panel2.Name = "panel2";
		this.panel2.Size = new global::System.Drawing.Size(470, 67);
		this.panel2.TabIndex = 7;
		this.LblModifiedOsz2.Location = new global::System.Drawing.Point(87, 42);
		this.LblModifiedOsz2.Name = "LblModifiedOsz2";
		this.LblModifiedOsz2.Size = new global::System.Drawing.Size(378, 13);
		this.LblModifiedOsz2.TabIndex = 5;
		this.LblFilesizeOsz2.Location = new global::System.Drawing.Point(87, 29);
		this.LblFilesizeOsz2.Name = "LblFilesizeOsz2";
		this.LblFilesizeOsz2.Size = new global::System.Drawing.Size(382, 13);
		this.LblFilesizeOsz2.TabIndex = 4;
		this.label8.AutoSize = true;
		this.label8.Location = new global::System.Drawing.Point(4, 42);
		this.label8.Name = "label8";
		this.label8.Size = new global::System.Drawing.Size(75, 13);
		this.label8.TabIndex = 3;
		this.label8.Text = "Date modified:";
		this.LblLocationOsz2.Location = new global::System.Drawing.Point(84, 4);
		this.LblLocationOsz2.Name = "LblLocationOsz2";
		this.LblLocationOsz2.Size = new global::System.Drawing.Size(381, 25);
		this.LblLocationOsz2.TabIndex = 1;
		this.label11.AutoSize = true;
		this.label11.Location = new global::System.Drawing.Point(4, 4);
		this.label11.Name = "label11";
		this.label11.Size = new global::System.Drawing.Size(51, 13);
		this.label11.TabIndex = 0;
		this.label11.Text = "Location:";
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.ClientSize = new global::System.Drawing.Size(557, 288);
		base.ControlBox = false;
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.label6);
		base.Controls.Add(this.panel1);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.BtnNoToAll);
		base.Controls.Add(this.BtnYesToAll);
		base.Controls.Add(this.BtnNo);
		base.Controls.Add(this.BtnYes);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "FileColissionDialog";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		this.Text = "Replace File?";
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		this.panel2.ResumeLayout(false);
		this.panel2.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x04003074 RID: 12404
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x04003075 RID: 12405
	private global::System.Windows.Forms.Button BtnYes;

	// Token: 0x04003076 RID: 12406
	private global::System.Windows.Forms.Button BtnNo;

	// Token: 0x04003077 RID: 12407
	private global::System.Windows.Forms.Button BtnYesToAll;

	// Token: 0x04003078 RID: 12408
	private global::System.Windows.Forms.Button BtnNoToAll;

	// Token: 0x04003079 RID: 12409
	private global::System.Windows.Forms.Label label1;

	// Token: 0x0400307A RID: 12410
	private global::System.Windows.Forms.Panel panel1;

	// Token: 0x0400307B RID: 12411
	private global::System.Windows.Forms.Label LblModifiedExtracted;

	// Token: 0x0400307C RID: 12412
	private global::System.Windows.Forms.Label LblFilesizeExtracted;

	// Token: 0x0400307D RID: 12413
	private global::System.Windows.Forms.Label label5;

	// Token: 0x0400307E RID: 12414
	private global::System.Windows.Forms.Label LblLocationExtracted;

	// Token: 0x0400307F RID: 12415
	private global::System.Windows.Forms.Label label2;

	// Token: 0x04003080 RID: 12416
	private global::System.Windows.Forms.Label label6;

	// Token: 0x04003081 RID: 12417
	private global::System.Windows.Forms.Panel panel2;

	// Token: 0x04003082 RID: 12418
	private global::System.Windows.Forms.Label LblModifiedOsz2;

	// Token: 0x04003083 RID: 12419
	private global::System.Windows.Forms.Label LblFilesizeOsz2;

	// Token: 0x04003084 RID: 12420
	private global::System.Windows.Forms.Label label8;

	// Token: 0x04003085 RID: 12421
	private global::System.Windows.Forms.Label LblLocationOsz2;

	// Token: 0x04003086 RID: 12422
	private global::System.Windows.Forms.Label label11;
}
