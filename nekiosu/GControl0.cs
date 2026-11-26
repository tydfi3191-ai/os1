using System;
using System.Text;
using System.Windows.Forms;

// Token: 0x0200092A RID: 2346
public sealed class GControl0 : TextInputControl
{
	// Token: 0x170002D9 RID: 729
	// (get) Token: 0x0600429F RID: 17055 RVA: 0x0002FC2D File Offset: 0x0002DE2D
	// (set) Token: 0x060042A0 RID: 17056 RVA: 0x0002FC47 File Offset: 0x0002DE47
	public override string Text
	{
		get
		{
			return this.method_15('*', this.TextBox.Text.Length);
		}
		set
		{
			base.Text = value;
			this.method_14(value);
		}
	}

	// Token: 0x060042A1 RID: 17057 RVA: 0x0002FC57 File Offset: 0x0002DE57
	public GControl0(GClass1414 gclass1414_1) : base(gclass1414_1)
	{
		this.method_14(this.TextBox.Text);
		base.method_9(new GDelegate130(this.method_12));
		base.method_10(new KeyEventHandler(this.method_16));
	}

	// Token: 0x060042A2 RID: 17058 RVA: 0x0002FC95 File Offset: 0x0002DE95
	private void method_12()
	{
		this.method_14(this.TextBox.Text);
	}

	// Token: 0x060042A3 RID: 17059 RVA: 0x0002FCA8 File Offset: 0x0002DEA8
	internal string method_13()
	{
		return this.string_1;
	}

	// Token: 0x060042A4 RID: 17060 RVA: 0x0002FCB0 File Offset: 0x0002DEB0
	private void method_14(string string_2)
	{
		this.string_1 = string_2;
	}

	// Token: 0x060042A5 RID: 17061 RVA: 0x001AE544 File Offset: 0x001AC744
	private string method_15(char char_0, int int_0)
	{
		StringBuilder stringBuilder = new StringBuilder(int_0);
		for (int i = 0; i < int_0; i++)
		{
			stringBuilder.Append(char_0);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x060042A6 RID: 17062 RVA: 0x0002FCB9 File Offset: 0x0002DEB9
	private void method_16(object sender, KeyEventArgs e)
	{
		if (e.Control && e.KeyCode == Keys.C)
		{
			e.SuppressKeyPress = true;
		}
	}

	// Token: 0x040030BA RID: 12474
	private string string_1;
}
