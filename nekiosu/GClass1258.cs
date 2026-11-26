using System;

// Token: 0x02000922 RID: 2338
public sealed class GClass1258
{
	// Token: 0x06004282 RID: 17026 RVA: 0x001ADB58 File Offset: 0x001ABD58
	internal GClass1258(GClass555 gclass555_1, GClass1051 gclass1051_1, int int_0)
	{
		this.gclass555_0 = gclass555_1;
		this.gclass1051_0 = gclass1051_1;
		this.gclass1367_0 = new GClass1367(gclass1051_1.method_10(), 20f, new GStruct84(0f, (float)(int_0 * 30 + 5)), 2f, true, GStruct88.White);
		this.gclass1363_0 = new GClass1363(new GStruct84(0f, (float)(int_0 * 30)), new GStruct84(640f * GClass1187.gclass1433_0.method_5() - 30f, 30f), 1f, new GStruct88(50, 50, 50))
		{
			float_3 = 0.01f,
			bool_7 = true,
			bool_1 = true,
			bool_2 = true
		};
		this.gclass1363_0.method_34(new EventHandler(this.method_0));
		this.gclass1363_0.method_36(new EventHandler(this.method_1));
		this.gclass1363_0.method_2(new EventHandler(this.OnClick));
	}

	// Token: 0x06004283 RID: 17027 RVA: 0x0002FA44 File Offset: 0x0002DC44
	private void method_0(object sender, EventArgs e)
	{
		this.gclass1363_0.method_23(0.6f, 100, (GEnum264)0);
	}

	// Token: 0x06004284 RID: 17028 RVA: 0x0002FA59 File Offset: 0x0002DC59
	private void method_1(object sender, EventArgs e)
	{
		this.gclass1363_0.method_23(0.001f, 20, (GEnum264)0);
	}

	// Token: 0x06004285 RID: 17029 RVA: 0x001ADC5C File Offset: 0x001ABE5C
	private void OnClick(object sender, EventArgs e)
	{
		if (this.gclass555_0.gclass1051_0 != null && this.gclass555_0.gclass1051_0.string_11 == this.gclass1051_0.string_11)
		{
			this.gclass555_0.bool_5 = true;
		}
		this.gclass555_0.gclass1051_0 = this.gclass1051_0;
		this.gclass555_0.method_18(true, false);
	}

	// Token: 0x040030A5 RID: 12453
	internal GClass1367 gclass1367_0;

	// Token: 0x040030A6 RID: 12454
	internal GClass1363 gclass1363_0;

	// Token: 0x040030A7 RID: 12455
	internal GClass1051 gclass1051_0;

	// Token: 0x040030A8 RID: 12456
	private GClass555 gclass555_0;
}
