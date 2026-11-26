using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x02000640 RID: 1600
public sealed partial class SampleList : GForm1
{
	// Token: 0x06003088 RID: 12424 RVA: 0x00024C36 File Offset: 0x00022E36
	public SampleList()
	{
		this.InitializeComponent();
	}

	// Token: 0x06003089 RID: 12425 RVA: 0x00130420 File Offset: 0x0012E620
	protected override void OnShown(EventArgs e)
	{
		this.gclass572_0 = GClass572.gclass572_0;
		foreach (GClass631 gclass in this.gclass572_0.gclass635_0.list_2)
		{
			this.lb_sample.Items.Add(gclass);
			if (gclass.int_2 == GClass1519.int_4)
			{
				this.lb_sample.SetSelected(this.lb_sample.Items.Count - 1, true);
			}
		}
		base.OnShown(e);
	}

	// Token: 0x0600308A RID: 12426 RVA: 0x000246D9 File Offset: 0x000228D9
	private void b_close_Click(object sender, EventArgs e)
	{
		base.Close();
	}

	// Token: 0x0400231D RID: 8989
	private GClass572 gclass572_0;
}
