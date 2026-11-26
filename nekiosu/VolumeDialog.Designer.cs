// Token: 0x0200064A RID: 1610
public sealed partial class VolumeDialog : global::GForm1
{
	// Token: 0x0600314A RID: 12618 RVA: 0x00025293 File Offset: 0x00023493
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x0600314B RID: 12619 RVA: 0x001404A8 File Offset: 0x0013E6A8
	private void InitializeComponent()
	{
		this.tr_music = new global::System.Windows.Forms.TrackBar();
		this.label1 = new global::System.Windows.Forms.Label();
		this.lb_music = new global::System.Windows.Forms.Label();
		this.lb_sample = new global::System.Windows.Forms.Label();
		this.label4 = new global::System.Windows.Forms.Label();
		this.tr_sample = new global::System.Windows.Forms.TrackBar();
		((global::System.ComponentModel.ISupportInitialize)this.tr_music).BeginInit();
		((global::System.ComponentModel.ISupportInitialize)this.tr_sample).BeginInit();
		base.SuspendLayout();
		this.tr_music.Location = new global::System.Drawing.Point(51, 12);
		this.tr_music.Maximum = 100;
		this.tr_music.Name = "tr_music";
		this.tr_music.Size = new global::System.Drawing.Size(240, 45);
		this.tr_music.TabIndex = 0;
		this.tr_music.TickStyle = global::System.Windows.Forms.TickStyle.None;
		this.tr_music.Scroll += delegate(object sender, global::System.EventArgs e)
		{
			this.lb_music.Text = this.tr_music.Value.ToString();
			global::GClass1519.gclass1493_2.method_6(this.tr_music.Value);
		};
		this.label1.AutoSize = true;
		this.label1.Location = new global::System.Drawing.Point(8, 17);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(35, 12);
		this.label1.TabIndex = 1;
		this.label1.Text = "Music";
		this.lb_music.AutoSize = true;
		this.lb_music.Location = new global::System.Drawing.Point(296, 17);
		this.lb_music.Name = "lb_music";
		this.lb_music.Size = new global::System.Drawing.Size(11, 12);
		this.lb_music.TabIndex = 2;
		this.lb_music.Text = "0";
		this.lb_sample.AutoSize = true;
		this.lb_sample.Location = new global::System.Drawing.Point(296, 52);
		this.lb_sample.Name = "lb_sample";
		this.lb_sample.Size = new global::System.Drawing.Size(11, 12);
		this.lb_sample.TabIndex = 5;
		this.lb_sample.Text = "0";
		this.label4.AutoSize = true;
		this.label4.Location = new global::System.Drawing.Point(7, 52);
		this.label4.Name = "label4";
		this.label4.Size = new global::System.Drawing.Size(41, 12);
		this.label4.TabIndex = 4;
		this.label4.Text = "Sample";
		this.tr_sample.Location = new global::System.Drawing.Point(51, 47);
		this.tr_sample.Maximum = 100;
		this.tr_sample.Name = "tr_sample";
		this.tr_sample.Size = new global::System.Drawing.Size(240, 45);
		this.tr_sample.TabIndex = 3;
		this.tr_sample.TickStyle = global::System.Windows.Forms.TickStyle.None;
		this.tr_sample.Scroll += new global::System.EventHandler(this.tr_sample_Scroll);
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.ClientSize = new global::System.Drawing.Size(324, 89);
		base.Controls.Add(this.lb_sample);
		base.Controls.Add(this.label4);
		base.Controls.Add(this.tr_sample);
		base.Controls.Add(this.lb_music);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.tr_music);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "VolumeDialog";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Volume";
		((global::System.ComponentModel.ISupportInitialize)this.tr_music).EndInit();
		((global::System.ComponentModel.ISupportInitialize)this.tr_sample).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	// Token: 0x04002452 RID: 9298
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x04002453 RID: 9299
	private global::System.Windows.Forms.TrackBar tr_music;

	// Token: 0x04002454 RID: 9300
	private global::System.Windows.Forms.Label label1;

	// Token: 0x04002455 RID: 9301
	private global::System.Windows.Forms.Label lb_music;

	// Token: 0x04002456 RID: 9302
	private global::System.Windows.Forms.Label lb_sample;

	// Token: 0x04002457 RID: 9303
	private global::System.Windows.Forms.Label label4;

	// Token: 0x04002458 RID: 9304
	private global::System.Windows.Forms.TrackBar tr_sample;
}
