// Token: 0x02000637 RID: 1591
public sealed partial class MoveNotes : global::GForm1
{
	// Token: 0x06003047 RID: 12359 RVA: 0x0002492E File Offset: 0x00022B2E
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x06003048 RID: 12360 RVA: 0x0012D1E8 File Offset: 0x0012B3E8
	private void InitializeComponent()
	{
		this.label1 = new global::System.Windows.Forms.Label();
		this.amount = new global::System.Windows.Forms.TextBox();
		this.trOffset = new global::System.Windows.Forms.TrackBar();
		this.btnOk = new global::System.Windows.Forms.Button();
		this.btnCancel = new global::System.Windows.Forms.Button();
		this.label2 = new global::System.Windows.Forms.Label();
		((global::System.ComponentModel.ISupportInitialize)this.trOffset).BeginInit();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Location = new global::System.Drawing.Point(9, 9);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(265, 17);
		this.label1.TabIndex = 5;
		this.label1.Text = "Enter the number of milliseconds to shift by:";
		this.amount.Location = new global::System.Drawing.Point(187, 29);
		this.amount.Name = "amount";
		this.amount.Size = new global::System.Drawing.Size(83, 21);
		this.amount.TabIndex = 0;
		this.amount.Text = "0";
		this.amount.TextChanged += new global::System.EventHandler(this.amount_TextChanged);
		this.trOffset.LargeChange = 45;
		this.trOffset.Location = new global::System.Drawing.Point(7, 28);
		this.trOffset.Maximum = 60000;
		this.trOffset.Minimum = -60000;
		this.trOffset.Name = "trOffset";
		this.trOffset.Size = new global::System.Drawing.Size(174, 45);
		this.trOffset.TabIndex = 12;
		this.trOffset.TickFrequency = 5000;
		this.trOffset.Scroll += new global::System.EventHandler(this.trOffset_Scroll);
		this.btnOk.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.btnOk.Location = new global::System.Drawing.Point(12, 81);
		this.btnOk.Name = "btnOk";
		this.btnOk.Size = new global::System.Drawing.Size(169, 34);
		this.btnOk.TabIndex = 1;
		this.btnOk.Text = "OK";
		this.btnOk.UseVisualStyleBackColor = true;
		this.btnOk.Click += new global::System.EventHandler(this.btnOk_Click);
		this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.btnCancel.Location = new global::System.Drawing.Point(187, 81);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new global::System.Drawing.Size(110, 34);
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
		this.label2.AutoSize = true;
		this.label2.Location = new global::System.Drawing.Point(274, 33);
		this.label2.Name = "label2";
		this.label2.Size = new global::System.Drawing.Size(25, 17);
		this.label2.TabIndex = 7;
		this.label2.Text = "ms";
		base.AcceptButton = this.btnOk;
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.CancelButton = this.btnCancel;
		base.ClientSize = new global::System.Drawing.Size(309, 127);
		base.Controls.Add(this.trOffset);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.amount);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnOk);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "MoveNotes";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Move all notes...";
		((global::System.ComponentModel.ISupportInitialize)this.trOffset).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x040022D1 RID: 8913
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x040022D2 RID: 8914
	private global::System.Windows.Forms.Label label1;

	// Token: 0x040022D3 RID: 8915
	private global::System.Windows.Forms.TextBox amount;

	// Token: 0x040022D4 RID: 8916
	private global::System.Windows.Forms.TrackBar trOffset;

	// Token: 0x040022D5 RID: 8917
	private global::System.Windows.Forms.Button btnOk;

	// Token: 0x040022D6 RID: 8918
	private global::System.Windows.Forms.Button btnCancel;

	// Token: 0x040022D7 RID: 8919
	private global::System.Windows.Forms.Label label2;
}
