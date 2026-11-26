using System;

// Token: 0x020008E9 RID: 2281
public sealed class GClass544 : GClass539
{
	// Token: 0x0600411B RID: 16667 RVA: 0x001A445C File Offset: 0x001A265C
	public GClass544(GEnum147 genum147_0) : base("Hidden", true)
	{
		float num = (float)GClass1187.gclass1433_0.method_0() / 2f;
		this.gclass1405_0.method_11(new GClass1367("Play with no approach circles and fading circles/sliders.", 14f, new GStruct84(0f, this.float_0 - 30f), GStruct84.Zero, 0.94f, true, GStruct88.LightGray, true)
		{
			genum196_0 = (GEnum196)7,
			genum275_0 = GEnum275.Centre
		});
		GClass1352 gclass = new GClass1352("Only fade approach circles", 0.8f, new GStruct84(num - 230f, this.float_0 - 8f), 0.94f, GClass1486.gclass1491_47.method_0(), 0f);
		gclass.method_8(delegate(object object_0, bool bool_0)
		{
			GClass1486.gclass1491_47.method_1(bool_0);
			GClass942.smethod_2();
		});
		this.gclass1405_0.method_13<GClass1360>(gclass.list_0);
		this.float_0 += 45f;
		base.method_6("Back", GStruct88.Gray, null, true, false, true);
		base.method_2(delegate(object sender, EventArgs e)
		{
			if (GClass1187.genum113_1 == GEnum113.SelectPlay)
			{
				GClass1187.smethod_10(new GClass546(genum147_0));
			}
		});
	}
}
