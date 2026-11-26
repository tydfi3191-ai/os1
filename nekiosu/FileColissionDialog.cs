using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x0200091A RID: 2330
public sealed partial class FileColissionDialog : Form
{
	// Token: 0x0600425A RID: 16986 RVA: 0x001AC3BC File Offset: 0x001AA5BC
	public FileColissionDialog(string string_0, int int_0, DateTime dateTime_0, string string_1, int int_1, DateTime dateTime_1)
	{
		this.InitializeComponent();
		this.LblLocationExtracted.Text = string_0;
		this.LblFilesizeExtracted.Text = string.Format("{0} KB", int_0 / 1024);
		this.LblModifiedExtracted.Text = dateTime_0.ToString();
		this.LblLocationOsz2.Text = string_1;
		this.LblFilesizeOsz2.Text = string.Format("{0} KB", int_1 / 1024);
		this.LblModifiedOsz2.Text = dateTime_1.ToString();
		base.DialogResult = DialogResult.Ignore;
	}

	// Token: 0x0600425B RID: 16987 RVA: 0x0002F896 File Offset: 0x0002DA96
	public FileColissionDialog.GEnum177 method_0()
	{
		return this.genum177_0;
	}

	// Token: 0x0600425C RID: 16988 RVA: 0x0002F89E File Offset: 0x0002DA9E
	private void method_1(FileColissionDialog.GEnum177 genum177_1)
	{
		this.genum177_0 = genum177_1;
	}

	// Token: 0x0600425D RID: 16989 RVA: 0x001AC45C File Offset: 0x001AA65C
	private void BtnNoToAll_Click(object sender, EventArgs e)
	{
		if (sender is Button)
		{
			if (sender.Equals(this.BtnYes))
			{
				this.method_1((FileColissionDialog.GEnum177)1);
			}
			else if (sender.Equals(this.BtnYesToAll))
			{
				this.method_1((FileColissionDialog.GEnum177)2);
			}
			else if (sender.Equals(this.BtnNo))
			{
				this.method_1((FileColissionDialog.GEnum177)3);
			}
			else if (sender.Equals(this.BtnNoToAll))
			{
				this.method_1((FileColissionDialog.GEnum177)4);
			}
			base.DialogResult = DialogResult.OK;
			base.Close();
		}
	}

	// Token: 0x0600425E RID: 16990 RVA: 0x00006E54 File Offset: 0x00005054
	private void LblFilesizeExtracted_Click(object sender, EventArgs e)
	{
	}

	// Token: 0x04003073 RID: 12403
	private FileColissionDialog.GEnum177 genum177_0;

	// Token: 0x0200091B RID: 2331
	public enum GEnum177
	{

	}
}
