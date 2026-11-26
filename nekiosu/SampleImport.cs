using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

// Token: 0x0200063E RID: 1598
public sealed partial class SampleImport : GForm1
{
	// Token: 0x06003074 RID: 12404 RVA: 0x00024B9C File Offset: 0x00022D9C
	public SampleImport()
	{
		this.InitializeComponent();
	}

	// Token: 0x06003075 RID: 12405 RVA: 0x0012F500 File Offset: 0x0012D700
	protected override void OnShown(EventArgs e)
	{
		this.gclass572_0 = GClass572.gclass572_0;
		this.gclass572_0.method_52();
		if (SampleImport.list_0 == null)
		{
			SampleImport.list_0 = GClass1519.smethod_50();
		}
		this.lb_sample.Items.Add("None");
		ListBox.ObjectCollection items = this.lb_sample.Items;
		object[] array = SampleImport.list_0.ToArray();
		object[] items2 = array;
		items.AddRange(items2);
		base.OnShown(e);
	}

	// Token: 0x06003076 RID: 12406 RVA: 0x00024BAA File Offset: 0x00022DAA
	internal static void smethod_3()
	{
		if (SampleImport.list_0 != null)
		{
			SampleImport.list_0.Clear();
		}
		SampleImport.list_0 = null;
	}

	// Token: 0x06003077 RID: 12407 RVA: 0x0012F570 File Offset: 0x0012D770
	private void b_open_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Filter = "Sample file|*.wav;*.ogg;*.mp3";
		if (openFileDialog.ShowDialog(GClass1187.smethod_0()) == DialogResult.OK)
		{
			this.method_8(openFileDialog.FileName);
		}
	}

	// Token: 0x06003078 RID: 12408 RVA: 0x0012F5A8 File Offset: 0x0012D7A8
	private void b_play_Click(object sender, EventArgs e)
	{
		if (this.lb_sample.SelectedItem == null)
		{
			return;
		}
		string text = this.lb_sample.SelectedItem.ToString();
		if (!(text == "None"))
		{
			if (this.gclass1538_0 != null)
			{
				this.gclass1538_0.method_11(true);
				this.gclass1538_0 = null;
			}
			int num = GClass1519.smethod_48(text, false, false, false);
			if (num != -1)
			{
				this.gclass1538_0 = GClass1519.smethod_28(num, (int)this.nud_vol.Value, 0f, false, 1f, false);
			}
		}
	}

	// Token: 0x06003079 RID: 12409 RVA: 0x0012F634 File Offset: 0x0012D834
	private void method_8(string string_1)
	{
		try
		{
			string text = string_1.Substring(string_1.LastIndexOf(Path.DirectorySeparatorChar) + 1);
			string text2 = Path.Combine(GClass1507.smethod_4().method_42(), text);
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
			File.Copy(string_1, text2);
			bool flag = GClass1519.smethod_48(text, false, false, true) != 0;
			MessageBox.Show("Loaded!");
			this.lb_sample.Items.Add(text);
			SampleImport.list_0.Add(text);
			if (!flag)
			{
				GClass1233.smethod_1("You have added an invaild sample", 2000, (GEnum197)0);
			}
		}
		catch (Exception)
		{
			MessageBox.Show("An error occurred during the import process.  This could mean the wav/mp3/ogg file is unreadable by osu!");
		}
	}

	// Token: 0x0600307A RID: 12410 RVA: 0x000246D9 File Offset: 0x000228D9
	private void b_cancel_Click(object sender, EventArgs e)
	{
		base.Close();
	}

	// Token: 0x0600307B RID: 12411 RVA: 0x0012F6E0 File Offset: 0x0012D8E0
	private void b_reset_Click(object sender, EventArgs e)
	{
		if (this.cb_basic.Checked)
		{
			this.gclass572_0.gclass808_0.method_55(0, 0);
		}
		else
		{
			this.gclass572_0.gclass808_0.method_54(string.Empty, 0);
		}
		GClass1233.smethod_1("Selected objects' hit samples have been reset.", 2000, (GEnum197)0);
	}

	// Token: 0x0600307C RID: 12412 RVA: 0x00024BC3 File Offset: 0x00022DC3
	private void lb_sample_DoubleClick(object sender, EventArgs e)
	{
		this.b_play_Click(null, null);
	}

	// Token: 0x0600307D RID: 12413 RVA: 0x0012F734 File Offset: 0x0012D934
	private void b_sample_Click(object sender, EventArgs e)
	{
		if (this.lb_sample.SelectedItem != null)
		{
			string text = this.lb_sample.SelectedItem.ToString();
			if (!(text == "None"))
			{
				GClass631 gclass = new GClass631(GClass1519.smethod_48(text, false, false, false), text, GClass1519.int_4, GEnum120.Background, (int)this.nud_vol.Value);
				gclass.bool_2 = true;
				this.gclass572_0.gclass902_0.method_17((GEnum142)2, (GEnum141)8, gclass);
				this.gclass572_0.gclass635_0.method_4(gclass);
				this.gclass572_0.gclass902_0.method_19(false, false);
				GClass1233.smethod_1("Done", 1000, (GEnum197)0);
			}
		}
	}

	// Token: 0x0600307E RID: 12414 RVA: 0x00024BCD File Offset: 0x00022DCD
	private void SampleImport_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (this.gclass1538_0 != null)
		{
			this.gclass1538_0.method_11(true);
		}
		SampleImport.string_0 = string.Empty;
	}

	// Token: 0x04002305 RID: 8965
	private GClass572 gclass572_0;

	// Token: 0x04002306 RID: 8966
	internal static string string_0 = string.Empty;

	// Token: 0x04002307 RID: 8967
	private static List<string> list_0;

	// Token: 0x04002308 RID: 8968
	private bool bool_1;

	// Token: 0x04002309 RID: 8969
	private GClass1538 gclass1538_0;
}
