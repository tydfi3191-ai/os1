using System;

// Token: 0x020008FF RID: 2303
public sealed class GClass552 : GClass539
{
	// Token: 0x060041AE RID: 16814 RVA: 0x001A7A84 File Offset: 0x001A5C84
	public GClass552(GEnum147 genum147_0) : base("Relax", true)
	{
		float float_ = (float)GClass1187.gclass1433_0.method_0() / 2f - 230f;
		float num = this.float_0 - 20f;
		this.gclass1405_0.method_11(new GClass1367("Client side only: replays and scores stay the same (except the last two)", 14f, new GStruct84(0f, num - 10f), GStruct84.Zero, 0.94f, true, GStruct88.LightGray, true)
		{
			genum196_0 = (GEnum196)7,
			genum275_0 = GEnum275.Centre
		});
		num += 20f;
		this.method_11("Show misses", GClass1486.gclass1491_22, float_, num);
		num += 24f;
		this.method_11("Combo break sound", GClass1486.gclass1491_23, float_, num);
		num += 24f;
		this.method_11("Save scores to the local rankings", GClass1486.gclass1491_24, float_, num);
		num += 24f;
		this.method_11("Allow failing", GClass1486.gclass1491_25, float_, num);
		num += 24f;
		this.method_11("Hit on time (no 12 ms early offset)", GClass1486.gclass1491_26, float_, num);
		num += 24f;
		this.method_11("Normal score multiplier (not 0x)", GClass1486.gclass1491_21, float_, num);
		this.float_0 = num + 40f;
		base.method_6("Back", GStruct88.Gray, null, true, false, true);
		base.method_2(delegate(object sender, EventArgs e)
		{
			if (GClass1187.genum113_1 == GEnum113.SelectPlay)
			{
				GClass1187.smethod_10(new GClass546(genum147_0));
			}
		});
	}

	// Token: 0x060041AF RID: 16815 RVA: 0x001A7BEC File Offset: 0x001A5DEC
	private void method_11(string string_1, GClass1491 gclass1491_0, float float_1, float float_2)
	{
		GClass1352 gclass = new GClass1352(string_1, 0.8f, new GStruct84(float_1, float_2), 0.94f, gclass1491_0.method_0(), 0f);
		gclass.method_8(delegate(object object_0, bool bool_0)
		{
			gclass1491_0.method_1(bool_0);
		});
		this.gclass1405_0.method_13<GClass1360>(gclass.list_0);
	}
}
