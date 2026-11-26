using System;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x02000929 RID: 2345
public static class GClass1262
{
	// Token: 0x0600429C RID: 17052 RVA: 0x0002FC0F File Offset: 0x0002DE0F
	public static DialogResult smethod_0(string string_0)
	{
		return GClass1262.smethod_2(string_0, "nekiosu", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
	}

	// Token: 0x0600429D RID: 17053 RVA: 0x0002FC20 File Offset: 0x0002DE20
	public static DialogResult smethod_1(string string_0, string string_1, MessageBoxButtons messageBoxButtons_0)
	{
		return GClass1262.smethod_2(string_0, string_1, messageBoxButtons_0, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
	}

	// Token: 0x0600429E RID: 17054 RVA: 0x001AE4C0 File Offset: 0x001AC6C0
	public static DialogResult smethod_2(string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0, MessageBoxDefaultButton messageBoxDefaultButton_0)
	{
		SplashScreen.smethod_3();
		Form form = new Form();
		form.ShowInTaskbar = false;
		form.Size = new Size(1, 1);
		form.StartPosition = FormStartPosition.Manual;
		Rectangle virtualScreen = SystemInformation.VirtualScreen;
		form.Location = new Point(virtualScreen.Bottom + 10, virtualScreen.Right + 10);
		form.Show();
		form.Focus();
		form.BringToFront();
		form.TopMost = true;
		DialogResult result = MessageBox.Show(form, string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
		form.Dispose();
		return result;
	}
}
