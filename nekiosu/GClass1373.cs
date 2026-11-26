using System;
using System.Drawing;
using System.Windows.Forms;

// Token: 0x02000B10 RID: 2832
public sealed class GClass1373 : GClass1360
{
	// Token: 0x06004EAC RID: 20140 RVA: 0x001F8F08 File Offset: 0x001F7108
	internal GClass1373(string string_1, GStruct84 gstruct84_9, GStruct84 gstruct84_10, float float_9, GStruct88 gstruct88_2) : base(null, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, gstruct84_9, float_9, true, gstruct88_2, null)
	{
		this.bool_15 = false;
		this.webBrowser_0 = new WebBrowser();
		this.webBrowser_0.ScriptErrorsSuppressed = true;
		this.webBrowser_0.ScrollBarsEnabled = false;
		this.webBrowser_0.Width = (int)gstruct84_10.X;
		this.webBrowser_0.Height = (int)gstruct84_10.Y;
		this.int_7 = (int)gstruct84_10.X;
		this.int_6 = (int)gstruct84_10.Y;
		this.int_3 = this.int_7;
		this.int_2 = this.int_6;
		this.nullable_2 = new bool?(true);
		this.webBrowser_0.ProgressChanged += this.webBrowser_0_ProgressChanged;
		this.method_48(string_1);
	}

	// Token: 0x06004EAD RID: 20141 RVA: 0x00036CC7 File Offset: 0x00034EC7
	internal void method_48(string string_1)
	{
		this.bool_17 = false;
		if (string_1 != null)
		{
			this.webBrowser_0.Navigate(string_1);
		}
	}

	// Token: 0x06004EAE RID: 20142 RVA: 0x00036CDF File Offset: 0x00034EDF
	private void webBrowser_0_ProgressChanged(object sender, WebBrowserProgressChangedEventArgs e)
	{
		if (e.CurrentProgress == e.MaximumProgress && !this.bool_17)
		{
			this.bool_17 = true;
			GClass1187.gclass621_0.method_1(new GDelegate130(this.method_49), 300, false);
		}
	}

	// Token: 0x06004EAF RID: 20143 RVA: 0x001F8FD0 File Offset: 0x001F71D0
	public override void Dispose()
	{
		if (this.bool_6)
		{
			if (this.webBrowser_0 != null)
			{
				this.webBrowser_0.Dispose();
			}
			if (this.gclass1380_1 != null)
			{
				this.gclass1380_1.Dispose();
			}
			if (this.bitmap_0 != null)
			{
				this.bitmap_0.Dispose();
			}
		}
		base.Dispose();
	}

	// Token: 0x06004EB0 RID: 20144 RVA: 0x00036D1B File Offset: 0x00034F1B
	internal override GClass1380 GetTexture()
	{
		return this.gclass1380_1;
	}

	// Token: 0x06004EB1 RID: 20145 RVA: 0x001F9024 File Offset: 0x001F7224
	private void method_49()
	{
		try
		{
			if (this.bitmap_0 == null)
			{
				this.bitmap_0 = new Bitmap(this.int_7, this.int_6);
			}
			this.webBrowser_0.DrawToBitmap(this.bitmap_0, new Rectangle(0, 0, this.int_7, this.int_6));
			if (this.gclass1380_1 == null)
			{
				this.gclass1380_1 = GClass1380.smethod_5(this.bitmap_0, null);
			}
			else
			{
				this.gclass1380_1.method_8(this.bitmap_0);
			}
			if (this.gdelegate130_1 != null)
			{
				this.gdelegate130_1();
			}
		}
		catch
		{
		}
	}

	// Token: 0x04003AA8 RID: 15016
	private WebBrowser webBrowser_0;

	// Token: 0x04003AA9 RID: 15017
	private GClass1380 gclass1380_1;

	// Token: 0x04003AAA RID: 15018
	private Bitmap bitmap_0;

	// Token: 0x04003AAB RID: 15019
	private GDelegate130 gdelegate130_1;

	// Token: 0x04003AAC RID: 15020
	private bool bool_17;
}
