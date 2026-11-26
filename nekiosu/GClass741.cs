using System;

// Token: 0x02000B0B RID: 2827
public sealed class GClass741 : GClass733
{
	// Token: 0x06004EA3 RID: 20131 RVA: 0x001F8D70 File Offset: 0x001F6F70
	public GClass741(GClass582 gclass582_0) : base(true)
	{
		GClass741.GClass1453 optionsToggleHandler = new GClass741.GClass1453
		{
			gclass582_0 = gclass582_0
		};
		GClass1405 gclass1405_ = this.gclass1405_0;
		GClass1360 gclass = new GClass1360(GClass1422.smethod_1("back-button-layer", (GEnum199)1, null), (GEnum196)9, GEnum275.CentreLeft, (GEnum263)0, GStruct84.Zero, 0.91f, true, this.gstruct88_0, null)
		{
			int_4 = 120
		};
		GClass1360 gclass1357_ = gclass;
		this.gclass1360_0 = gclass;
		gclass1405_.method_11(gclass1357_);
		GClass1405 gclass1405_2 = this.gclass1405_0;
		GClass1369 gclass2 = new GClass1369(GEnum265.gear, 18f, new GStruct84(10f, 0f))
		{
			float_0 = 0.92f,
			genum196_0 = (GEnum196)9,
			genum275_0 = GEnum275.Centre
		};
		GClass1369 gclass1357_2 = gclass2;
		this.gclass1369_0 = gclass2;
		gclass1405_2.method_11(gclass1357_2);
		this.gclass1360_0.bool_1 = true;
		this.gclass1360_0.method_2(delegate(object sender, EventArgs e)
		{
			optionsToggleHandler.gclass582_0.method_20();
		});
		this.gclass1405_0.bool_7 = true;
	}

	// Token: 0x04003A9F RID: 15007
	private GClass1360 gclass1360_0;

	// Token: 0x04003AA0 RID: 15008
	private GClass1369 gclass1369_0;

	// Token: 0x04003AA1 RID: 15009
	private GStruct88 gstruct88_0 = new GStruct88(238, 51, 153);

	// Token: 0x02000B0C RID: 2828
	public sealed class GClass1453
	{
		// Token: 0x06004EA4 RID: 20132 RVA: 0x00036C5F File Offset: 0x00034E5F
		internal void method_0(object sender, EventArgs e)
		{
			this.gclass582_0.method_20();
		}

		// Token: 0x04003AA2 RID: 15010
		public GClass582 gclass582_0;
	}
}
