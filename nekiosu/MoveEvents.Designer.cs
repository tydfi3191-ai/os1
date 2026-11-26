// Token: 0x02000636 RID: 1590
public sealed partial class MoveEvents : global::GForm1
{
	// Token: 0x0600303E RID: 12350 RVA: 0x000248D4 File Offset: 0x00022AD4
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x0600303F RID: 12351 RVA: 0x0012CCE0 File Offset: 0x0012AEE0
	private void InitializeComponent()
	{
		this.label1 = new global::System.Windows.Forms.Label();
		this.amount = new global::System.Windows.Forms.TextBox();
		this.trackBar1 = new global::System.Windows.Forms.TrackBar();
		this.button1 = new global::System.Windows.Forms.Button();
		this.button2 = new global::System.Windows.Forms.Button();
		this.label2 = new global::System.Windows.Forms.Label();
		((global::System.ComponentModel.ISupportInitialize)this.trackBar1).BeginInit();
		base.SuspendLayout();
		this.label1.AutoSize = true;
		this.label1.Location = new global::System.Drawing.Point(9, 9);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(241, 15);
		this.label1.TabIndex = 5;
		this.label1.Text = "Enter the number of milliseconds to shift by:";
		this.amount.Location = new global::System.Drawing.Point(187, 29);
		this.amount.Name = "amount";
		this.amount.Size = new global::System.Drawing.Size(83, 20);
		this.amount.TabIndex = 0;
		this.amount.Text = "0";
		this.amount.TextChanged += new global::System.EventHandler(this.amount_TextChanged);
		this.trackBar1.LargeChange = 45;
		this.trackBar1.Location = new global::System.Drawing.Point(7, 28);
		this.trackBar1.Maximum = 60000;
		this.trackBar1.Minimum = -60000;
		this.trackBar1.Name = "trackBar1";
		this.trackBar1.Size = new global::System.Drawing.Size(174, 45);
		this.trackBar1.TabIndex = 12;
		this.trackBar1.TickFrequency = 5000;
		this.trackBar1.Scroll += new global::System.EventHandler(this.trackBar1_Scroll);
		this.button1.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.button1.Location = new global::System.Drawing.Point(12, 81);
		this.button1.Name = "button1";
		this.button1.Size = new global::System.Drawing.Size(169, 34);
		this.button1.TabIndex = 1;
		this.button1.Text = "OK";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new global::System.EventHandler(this.button1_Click);
		this.button2.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
		this.button2.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.button2.Location = new global::System.Drawing.Point(187, 81);
		this.button2.Name = "button2";
		this.button2.Size = new global::System.Drawing.Size(110, 34);
		this.button2.TabIndex = 2;
		this.button2.Text = "Cancel";
		this.button2.UseVisualStyleBackColor = true;
		this.button2.Click += new global::System.EventHandler(this.button2_Click);
		this.label2.AutoSize = true;
		this.label2.Location = new global::System.Drawing.Point(274, 33);
		this.label2.Name = "label2";
		this.label2.Size = new global::System.Drawing.Size(23, 15);
		this.label2.TabIndex = 7;
		this.label2.Text = "ms";
		base.AcceptButton = this.button1;
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.CancelButton = this.button2;
		base.ClientSize = new global::System.Drawing.Size(309, 127);
		base.Controls.Add(this.trackBar1);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.amount);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.button2);
		base.Controls.Add(this.button1);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "MoveEvents";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Move all events...";
		((global::System.ComponentModel.ISupportInitialize)this.trackBar1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x040022C8 RID: 8904
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x040022C9 RID: 8905
	private global::System.Windows.Forms.Label label1;

	// Token: 0x040022CA RID: 8906
	private global::System.Windows.Forms.TextBox amount;

	// Token: 0x040022CB RID: 8907
	private global::System.Windows.Forms.TrackBar trackBar1;

	// Token: 0x040022CC RID: 8908
	private global::System.Windows.Forms.Button button1;

	// Token: 0x040022CD RID: 8909
	private global::System.Windows.Forms.Button button2;

	// Token: 0x040022CE RID: 8910
	private global::System.Windows.Forms.Label label2;
}
