using System;

// Token: 0x020006D7 RID: 1751
public sealed class GClass743 : GClass742
{
	// Token: 0x06003408 RID: 13320 RVA: 0x00026B5D File Offset: 0x00024D5D
	internal GClass743(GClass1405 gclass1405_1) : base(gclass1405_1)
	{
		GClass1368 gclass1368_ = this.gclass1368_1;
		gclass1368_.gstruct84_1.Y = gclass1368_.gstruct84_1.Y + this.gstruct84_1.Y * 0.8f;
	}

	// Token: 0x06003409 RID: 13321 RVA: 0x00157440 File Offset: 0x00155640
	internal override void SetScore(int int_1)
	{
		int num = int_1 - this.int_0;
		if (num > 0)
		{
			GStruct84 gstruct = new GStruct84(10f, this.gclass1368_0.gstruct84_1.Y + this.gstruct84_1.Y);
			GClass1368 gclass = new GClass1368(num.ToString(), GClass651.gclass646_0.FontScore, (float)GClass651.gclass646_0.FontScoreOverlap, this.gclass1368_1.genum196_0, GEnum275.TopRight, (GEnum263)0, gstruct, 0.95f, false, GStruct88.Red, true, (GEnum199)7);
			gclass.float_2 = this.float_0 * 0.8f;
			this.gclass1405_0.method_11(gclass);
			gclass.method_14(60);
			gclass.list_0.Add(new GClass1413(gstruct + new GStruct84((float)(GClass1545.smethod_7(0.5) ? 10 : -10), 0f), gstruct, GClass1187.int_2, GClass1187.int_2 + 100, (GEnum264)1));
			gclass.list_0.Add(new GClass1413(gstruct, gstruct + new GStruct84(0f, -30f), GClass1187.int_2 + 300, GClass1187.int_2 + 420, (GEnum264)2));
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 300, GClass1187.int_2 + 420, (GEnum264)2));
		}
		base.SetScore(int_1);
	}
}
