using System;

// Token: 0x020008B1 RID: 2225
public sealed class GClass1212 : GClass1208
{
	// Token: 0x06003FAE RID: 16302 RVA: 0x0019B9A0 File Offset: 0x00199BA0
	public GClass1212(string string_0, GDelegate130 gdelegate130_1 = null)
	{
		this.gclass1367_0 = new GClass1367(string_0, 12f, new GStruct84(0f, 0f), new GStruct84(244f, 0f), 1f, true, GStruct88.White, true);
		this.gclass1367_0.genum270_0 = (GEnum270)0;
		this.gclass1367_0.bool_1 = true;
		this.gclass1367_0.method_2(new EventHandler(this.method_18));
		this.gclass1367_0.bool_2 = true;
		this.gclass1405_0.method_11(this.gclass1367_0);
		base.method_2(this.gclass1367_0.GetTextSize() + new GStruct84(0f, 0f));
		base.method_9(string_0);
		if (gdelegate130_1 != null)
		{
			this.gdelegate130_0 = gdelegate130_1;
		}
	}

	// Token: 0x06003FAF RID: 16303 RVA: 0x0002D858 File Offset: 0x0002BA58
	internal void method_17(GStruct88 gstruct88_0)
	{
		this.gclass1367_0.gstruct88_0 = gstruct88_0;
	}

	// Token: 0x06003FB0 RID: 16304 RVA: 0x0002D866 File Offset: 0x0002BA66
	private void method_18(object sender, EventArgs e)
	{
		if (this.gdelegate130_0 != null)
		{
			this.gdelegate130_0();
		}
	}

	// Token: 0x06003FB1 RID: 16305 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool IsHeader()
	{
		return false;
	}

	// Token: 0x06003FB2 RID: 16306 RVA: 0x0002D87B File Offset: 0x0002BA7B
	internal void method_19(string string_0)
	{
		this.gclass1367_0.SetText(string_0);
	}

	// Token: 0x04002E8D RID: 11917
	private GClass1367 gclass1367_0;

	// Token: 0x04002E8E RID: 11918
	internal GDelegate130 gdelegate130_0;
}
