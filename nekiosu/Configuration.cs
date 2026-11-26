using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x02000912 RID: 2322
public sealed partial class Configuration : GForm2
{
	// Token: 0x0600421B RID: 16923 RVA: 0x0002F5A2 File Offset: 0x0002D7A2
	public Configuration()
	{
		this.InitializeComponent();
		this.method_9();
	}

	// Token: 0x0600421C RID: 16924 RVA: 0x001AA198 File Offset: 0x001A8398
	protected void method_9()
	{
		this.checkBoxFullScreen.Checked = GClass1486.gclass1491_124.method_0();
		this.releaseStreams.Items.Clear();
		foreach (GClass1205 gclass in GClass582.smethod_1())
		{
			this.releaseStreams.Items.Add(gclass);
			if ((GEnum118)gclass.object_0 == GClass1486.gclass1494_28.GetValue())
			{
				this.releaseStreams.SelectedItem = gclass;
			}
		}
		this.comboBoxFrameLimiter.Items.Clear();
		foreach (GClass1205 gclass2 in GClass582.smethod_3())
		{
			this.comboBoxFrameLimiter.Items.Add(gclass2);
			if ((GEnum209)gclass2.object_0 == GClass1486.gclass1494_29.GetValue())
			{
				this.comboBoxFrameLimiter.SelectedItem = gclass2;
			}
		}
		this.comboBoxResolutions.Items.Clear();
		GClass582.smethod_8(this.gclass1376_0);
		foreach (GClass1367 gclass3 in this.gclass1376_0.list_1)
		{
			if (!(gclass3 is GClass1369))
			{
				GClass1205 gclass4 = new GClass1205(gclass3.GetText(), gclass3.object_0);
				this.comboBoxResolutions.Items.Add(gclass4);
				if ((string)gclass3.object_0 == (string)this.gclass1376_0.object_0)
				{
					this.comboBoxResolutions.SelectedItem = gclass4;
				}
			}
		}
		this.checkBoxCompatibilityMode.Checked = GClass1486.gclass1491_144.method_0();
	}

	// Token: 0x0600421D RID: 16925 RVA: 0x001AA388 File Offset: 0x001A8588
	protected void buttonStartOsu_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.OK;
		try
		{
			GClass1486.smethod_5();
			GClass527.smethod_5();
		}
		catch
		{
			base.DialogResult = DialogResult.Abort;
		}
		base.Close();
	}

	// Token: 0x0600421E RID: 16926 RVA: 0x0002F5DC File Offset: 0x0002D7DC
	protected void buttonResetSettings_Click(object sender, EventArgs e)
	{
		GClass1486.gclass1494_29.method_2();
		GClass1486.gclass1493_16.method_9();
		GClass1486.gclass1493_10.method_9();
		GClass1486.gclass1493_17.method_9();
		GClass1486.gclass1493_11.method_9();
		this.method_9();
	}

	// Token: 0x0600421F RID: 16927 RVA: 0x001AA3C8 File Offset: 0x001A85C8
	private void buttonRepair_Click(object sender, EventArgs e)
	{
		try
		{
			GClass1486.smethod_5();
		}
		catch
		{
		}
		GClass527.smethod_14(false, null);
	}

	// Token: 0x06004220 RID: 16928 RVA: 0x0002F616 File Offset: 0x0002D816
	private void Configuration_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (e.CloseReason == CloseReason.WindowsShutDown || base.DialogResult == DialogResult.Cancel)
		{
			GClass527.smethod_15();
		}
	}

	// Token: 0x06004221 RID: 16929 RVA: 0x001AA3F8 File Offset: 0x001A85F8
	private void releaseStreams_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass1486.gclass1494_28.SetValue((GEnum118)((GClass1205)this.releaseStreams.SelectedItem).object_0);
		this.buttonStartOsu.Enabled = (this.genum118_0 == GClass1486.gclass1494_28.GetValue());
		this.buttonResetSettings.Enabled = (this.genum118_0 == GClass1486.gclass1494_28.GetValue());
	}

	// Token: 0x06004222 RID: 16930 RVA: 0x0002F62F File Offset: 0x0002D82F
	private void comboBoxFrameLimiter_SelectedIndexChanged(object sender, EventArgs e)
	{
		GClass1486.gclass1494_29.SetValue((GEnum209)((GClass1205)this.comboBoxFrameLimiter.SelectedItem).object_0);
	}

	// Token: 0x06004223 RID: 16931 RVA: 0x0002F655 File Offset: 0x0002D855
	private void checkBoxFullScreen_CheckedChanged(object sender, EventArgs e)
	{
		GClass1486.gclass1491_124.method_1(this.checkBoxFullScreen.Checked);
		this.method_9();
	}

	// Token: 0x06004224 RID: 16932 RVA: 0x0002F672 File Offset: 0x0002D872
	private void checkBoxCompatibilityMode_CheckedChanged(object sender, EventArgs e)
	{
		GClass1486.gclass1491_144.method_1(this.checkBoxCompatibilityMode.Checked);
	}

	// Token: 0x04003040 RID: 12352
	private GEnum118 genum118_0 = GClass1486.gclass1494_28.GetValue();

	// Token: 0x04003041 RID: 12353
	private GClass1376 gclass1376_0 = new GClass1376(null, string.Empty, GStruct84.Zero);
}
