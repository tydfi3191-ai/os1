using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

// Token: 0x02000638 RID: 1592
public sealed partial class OpenDialog : GForm1
{
	// Token: 0x06003049 RID: 12361 RVA: 0x0012D63C File Offset: 0x0012B83C
	internal OpenDialog(bool bool_2)
	{
		this.gclass572_0 = GClass572.gclass572_0;
		this.InitializeComponent();
		this.bool_1 = bool_2;
		if (bool_2)
		{
			this.checkBoxAutosave.Visible = false;
		}
		base.TopLevel = true;
		this.list_0 = new List<GClass1505>();
		List<string> list = new List<string>(GClass1507.smethod_4().bool_10 ? GClass1507.smethod_4().method_53().method_16() : Directory.GetFiles(GClass1507.smethod_4().method_42(), "*.osu"));
		if (GClass1507.smethod_4().method_51() != null)
		{
			string[] files = Directory.GetFiles(GClass1507.smethod_4().method_51(), "*.osu");
			for (int i = 0; i < files.Length; i++)
			{
				OpenDialog.GClass916 openDialogClosure = new OpenDialog.GClass916
				{
					string_0 = files[i]
				};
				if (!list.Exists((string string_0) => string_0.EndsWith(Path.GetFileName(openDialogClosure.string_0))))
				{
					list.Add(openDialogClosure.string_0);
				}
			}
		}
		if (GClass1507.smethod_4().method_51() != null)
		{
			GClass1507.smethod_35(GClass1507.smethod_4().method_51());
		}
		foreach (string path in list)
		{
			GClass1505 gclass = new GClass1505();
			GClass1051 gclass2 = GClass1507.smethod_6(Path.GetFileName(path));
			if (gclass2 == null)
			{
				gclass.string_1 = "?NEW? " + Path.GetFileName(path);
				gclass.string_0 = Path.GetFileName(path);
				gclass.double_0 = 10.0;
			}
			else
			{
				gclass.gclass1051_0 = gclass2;
				gclass.string_0 = gclass2.string_16;
				gclass.string_1 = string.Format("{0}", gclass2.string_21);
				gclass.double_0 = gclass2.method_33();
			}
			this.list_0.Method11157(gclass);
		}
		foreach (GClass1505 item in this.list_0)
		{
			this.listBox1.Items.Add(item);
		}
		if (!bool_2)
		{
			this.method_8(GClass1507.smethod_4());
			return;
		}
		GClass1505 item2 = new GClass1505
		{
			string_1 = "None"
		};
		this.list_0.Insert(0, item2);
		this.listBox1.Items.Insert(0, item2);
		if (this.gclass572_0.gclass808_0.gclass1095_1 == null)
		{
			this.listBox1.SelectedIndex = 0;
			return;
		}
		this.method_8(this.gclass572_0.gclass808_0.gclass1095_1.gclass1051_0);
	}

	// Token: 0x0600304A RID: 12362 RVA: 0x0012D8F4 File Offset: 0x0012BAF4
	private void method_8(GClass1051 gclass1051_0)
	{
		OpenDialog.GClass915 gclass = new OpenDialog.GClass915();
		gclass.gclass1051_0 = gclass1051_0;
		int num = this.list_0.FindIndex(new Predicate<GClass1505>(gclass.method_0));
		if (num >= 0)
		{
			this.listBox1.SelectedIndex = num;
		}
	}

	// Token: 0x0600304B RID: 12363 RVA: 0x0002494D File Offset: 0x00022B4D
	internal string method_9()
	{
		return ((GClass1505)this.listBox1.SelectedItem).string_0;
	}

	// Token: 0x0600304C RID: 12364 RVA: 0x00024964 File Offset: 0x00022B64
	private void OpenDialog_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			base.Close();
		}
	}

	// Token: 0x040022D8 RID: 8920
	private GClass572 gclass572_0;

	// Token: 0x040022D9 RID: 8921
	private List<GClass1505> list_0;

	// Token: 0x040022DA RID: 8922
	private bool bool_1;

	// Token: 0x02000639 RID: 1593
	public sealed class GClass915
	{
		// Token: 0x06003050 RID: 12368 RVA: 0x00024995 File Offset: 0x00022B95
		internal bool method_0(GClass1505 gclass1505_0)
		{
			return gclass1505_0.string_0 == this.gclass1051_0.string_16;
		}

		// Token: 0x040022E0 RID: 8928
		public GClass1051 gclass1051_0;
	}

	// Token: 0x0200063A RID: 1594
	public sealed class GClass916
	{
		// Token: 0x040022E1 RID: 8929
		public string string_0;
	}
}
