using System;

// Token: 0x020008C7 RID: 2247
public sealed class GClass1215 : GClass1208
{
	// Token: 0x0600407E RID: 16510 RVA: 0x001A13A8 File Offset: 0x0019F5A8
	public GClass1215(GEnum116 genum116_0, GEnum265 genum265_1 = GEnum265.circle)
	{
		this.genum265_0 = genum265_1;
		base.method_9(genum265_1.ToString());
		base.method_9(genum116_0.ToString());
		this.string_0 = GClass1311.smethod_0(genum116_0);
		base.method_9(this.string_0);
		GClass1367 gclass = new GClass1367(this.string_0.ToUpper(), 24f, GStruct84.Zero, 0f, true, GClass651.gstruct88_3);
		gclass.float_3 = 0.4f;
		gclass.genum275_0 = GEnum275.TopRight;
		gclass.genum196_0 = (GEnum196)8;
		gclass.method_62(false);
		this.gclass1367_0 = gclass;
		this.gclass1405_0.method_11(this.gclass1367_0);
		base.method_2(new GStruct84(0f, 10f));
		base.method_9(this.string_0);
	}

	// Token: 0x0600407F RID: 16511 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool IsHeader()
	{
		return true;
	}

	// Token: 0x06004080 RID: 16512 RVA: 0x001A1480 File Offset: 0x0019F680
	public void method_17(bool bool_3)
	{
		if (bool_3 != this.bool_2)
		{
			this.bool_2 = bool_3;
			if (this.bool_2)
			{
				this.gclass1367_0.FadeIn(100, (GEnum264)0, 0);
				this.gclass1367_0.method_38(GClass1607.smethod_1(GClass651.gstruct88_3, 0.4f), 100, false, (GEnum264)0);
				return;
			}
			this.gclass1367_0.method_23(0.4f, 100, (GEnum264)0);
			this.gclass1367_0.method_38(GClass651.gstruct88_3, 100, false, (GEnum264)0);
		}
	}

	// Token: 0x04002F27 RID: 12071
	internal GEnum265 genum265_0;

	// Token: 0x04002F28 RID: 12072
	internal string string_0;

	// Token: 0x04002F29 RID: 12073
	private bool bool_2;

	// Token: 0x04002F2A RID: 12074
	private GClass1367 gclass1367_0;
}
