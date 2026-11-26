// Token: 0x02000640 RID: 1600
public sealed partial class SampleList : global::GForm1
{
	// Token: 0x0600308B RID: 12427 RVA: 0x00024C44 File Offset: 0x00022E44
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x0600308C RID: 12428 RVA: 0x001304C8 File Offset: 0x0012E6C8
	private void InitializeComponent()
	{
		this.lb_sample = new global::System.Windows.Forms.ListBox();
		this.b_close = new global::System.Windows.Forms.Button();
		this.b_del = new global::System.Windows.Forms.Button();
		base.SuspendLayout();
		this.lb_sample.FormattingEnabled = true;
		this.lb_sample.ItemHeight = 12;
		this.lb_sample.Location = new global::System.Drawing.Point(12, 12);
		this.lb_sample.Name = "lb_sample";
		this.lb_sample.SelectionMode = global::System.Windows.Forms.SelectionMode.MultiExtended;
		this.lb_sample.Size = new global::System.Drawing.Size(262, 328);
		this.lb_sample.TabIndex = 17;
		this.b_close.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
		this.b_close.Location = new global::System.Drawing.Point(187, 350);
		this.b_close.Name = "b_close";
		this.b_close.Size = new global::System.Drawing.Size(87, 30);
		this.b_close.TabIndex = 18;
		this.b_close.Text = "Close";
		this.b_close.UseVisualStyleBackColor = true;
		this.b_close.Click += new global::System.EventHandler(this.b_close_Click);
		this.b_del.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
		this.b_del.Location = new global::System.Drawing.Point(12, 350);
		this.b_del.Name = "b_del";
		this.b_del.Size = new global::System.Drawing.Size(159, 30);
		this.b_del.TabIndex = 19;
		this.b_del.Text = "Delete";
		this.b_del.UseVisualStyleBackColor = true;
		this.b_del.Click += delegate(object sender, global::System.EventArgs e)
		{
			if (this.lb_sample.SelectedItems != null && this.lb_sample.SelectedItems.Count != 0)
			{
				this.gclass572_0.gclass902_0.method_14((global::GEnum142)2, (global::GEnum141)9, null);
				foreach (object obj in this.lb_sample.SelectedItems)
				{
					global::GClass631 gclass = (global::GClass631)obj;
					this.gclass572_0.gclass902_0.method_22(gclass, false);
					this.gclass572_0.gclass635_0.method_7(gclass);
				}
				this.gclass572_0.gclass902_0.method_19(false, false);
			}
		};
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.CancelButton = this.b_close;
		base.ClientSize = new global::System.Drawing.Size(286, 392);
		base.Controls.Add(this.b_del);
		base.Controls.Add(this.b_close);
		base.Controls.Add(this.lb_sample);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "SampleList";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Sample events list";
		base.ResumeLayout(false);
	}

	// Token: 0x0400231E RID: 8990
	private global::System.ComponentModel.IContainer icontainer_0;

	// Token: 0x0400231F RID: 8991
	private global::System.Windows.Forms.ListBox lb_sample;

	// Token: 0x04002320 RID: 8992
	private global::System.Windows.Forms.Button b_close;

	// Token: 0x04002321 RID: 8993
	private global::System.Windows.Forms.Button b_del;
}
