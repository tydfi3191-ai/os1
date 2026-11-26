using System;

// Token: 0x020008E6 RID: 2278
public sealed class GClass543 : GClass539
{
	// Token: 0x06004112 RID: 16658 RVA: 0x001A4160 File Offset: 0x001A2360
	public GClass543(GEnum147 genum147_0) : base("Flashlight", true)
	{
		GClass543 <>4__this = this;
		float num = (float)GClass1187.gclass1433_0.method_0() / 2f;
		this.gclass1405_0.method_11(new GClass1367("This is client side only: replays and scores stay the same", 14f, new GStruct84(0f, this.float_0 - 30f), GStruct84.Zero, 0.94f, true, GStruct88.LightGray, true)
		{
			genum196_0 = (GEnum196)7,
			genum275_0 = GEnum275.Centre
		});
		GClass1367 gclass = new GClass1367("Starting combo", 16f, new GStruct84(num - 230f, this.float_0), 0.94f, true, GStruct88.White);
		gclass.genum275_0 = GEnum275.CentreLeft;
		this.gclass1405_0.method_11(gclass);
		this.gclass1401_0 = new GClass1401(this.gclass1405_0, 0.0, 200.0, (double)GClass1486.gclass1493_2.method_5(), new GStruct84(num - 100f, this.float_0), 200);
		this.gclass1401_0.double_5 = 5.0;
		this.list_1.Add(this.gclass1401_0);
		this.gclass1401_0.gdelegate116_0 = delegate(bool bool_0)
		{
			GClass1486.gclass1493_2.method_6((int)Math.Round(<>4__this.gclass1401_0.double_1));
			<>4__this.method_11();
		};
		this.gclass1367_0 = new GClass1367(string.Empty, 16f, new GStruct84(num + 115f, this.float_0), 0.94f, true, GStruct88.White);
		this.gclass1367_0.genum275_0 = GEnum275.CentreLeft;
		this.gclass1405_0.method_11(this.gclass1367_0);
		this.method_11();
		this.float_0 += 35f;
		GClass1352 gclass2 = new GClass1352("Keep the flashlight size when the combo breaks", 0.8f, new GStruct84(num - 230f, this.float_0 - 8f), 0.94f, GClass1486.gclass1491_27.method_0(), 0f);
		gclass2.method_8(delegate(object object_0, bool bool_0)
		{
			GClass1486.gclass1491_27.method_1(bool_0);
		});
		this.gclass1405_0.method_13<GClass1360>(gclass2.list_0);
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

	// Token: 0x06004113 RID: 16659 RVA: 0x001A43C4 File Offset: 0x001A25C4
	private void method_11()
	{
		int num = GClass1486.gclass1493_2.method_5();
		this.gclass1367_0.SetText((num == 0) ? "0 (default)" : num.ToString());
	}

	// Token: 0x06004114 RID: 16660 RVA: 0x001A43F8 File Offset: 0x001A25F8
	public override void Update()
	{
		base.Update();
		bool flag;
		if ((flag = (GClass1340.smethod_1() == GEnum103.Pressed)) && this.bool_0)
		{
			if (!this.bool_6)
			{
				this.bool_5 = this.gclass1401_0.method_24();
			}
		}
		else
		{
			this.bool_5 = false;
		}
		if (this.bool_5)
		{
			this.gclass1401_0.method_26();
		}
		this.bool_6 = flag;
	}

	// Token: 0x04002F96 RID: 12182
	private readonly GClass1401 gclass1401_0;

	// Token: 0x04002F97 RID: 12183
	private readonly GClass1367 gclass1367_0;

	// Token: 0x04002F98 RID: 12184
	private bool bool_5;

	// Token: 0x04002F99 RID: 12185
	private bool bool_6;
}
