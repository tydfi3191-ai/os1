using System;

// Token: 0x020008EC RID: 2284
public sealed class GClass545 : GClass539
{
	// Token: 0x06004121 RID: 16673 RVA: 0x001A4590 File Offset: 0x001A2790
	public GClass545() : base("Mirror", true)
	{
		float num = (float)GClass1187.gclass1433_0.method_0() / 2f;
		this.gclass1405_0.method_11(new GClass1367("Flip objects on the chosen axes.", 14f, new GStruct84(0f, this.float_0 - 30f), GStruct84.Zero, 0.94f, true, GStruct88.LightGray, true)
		{
			genum196_0 = (GEnum196)7,
			genum275_0 = GEnum275.Centre
		});
		this.gclass1367_0 = new GClass1367("Flipped axes", 16f, new GStruct84(num - 230f, this.float_0), 0.94f, true, GStruct88.White);
		this.gclass1367_0.genum275_0 = GEnum275.CentreLeft;
		this.gclass1405_0.method_11(this.gclass1367_0);
		this.gclass1376_0 = new GClass1376(this.gclass1405_0, string.Empty, new GStruct84(num - 100f, this.float_0 - 9f), 200f, 0.96f);
		this.gclass1376_0.method_9("Horizontal", GEnum168.Horizontal);
		this.gclass1376_0.method_9("Vertical", GEnum168.Vertical);
		this.gclass1376_0.method_9("Both", GEnum168.Both);
		this.gclass1376_0.method_17(GClass1116.SelectedMirrorAxes, true);
		this.gclass1376_0.method_0(delegate(object sender, EventArgs e)
		{
			if (GClass1116.MirrorEnabled)
			{
				object object_ = this.gclass1376_0.object_0;
				if (object_ is GEnum168)
				{
					GEnum168 genum168_ = (GEnum168)object_;
					GClass1116.smethod_9(true, genum168_);
				}
			}
		});
		this.float_0 += 45f;
		this.gclass1349_0 = base.method_6(GClass545.smethod_0(), GClass545.smethod_1(), delegate(object sender, EventArgs e)
		{
			GClass1116.smethod_9(!GClass1116.MirrorEnabled, GClass1116.SelectedMirrorAxes);
			this.Refresh();
		}, false, false, true);
		base.method_6("Back", GStruct88.Gray, null, true, false, true);
		base.method_2(delegate(object sender, EventArgs e)
		{
			if (GClass1187.genum113_1 == GEnum113.SelectPlay)
			{
				GClass1187.smethod_10(new GClass542());
			}
		});
	}

	// Token: 0x06004122 RID: 16674 RVA: 0x0002E9CD File Offset: 0x0002CBCD
	private static string smethod_0()
	{
		if (!GClass1116.MirrorEnabled)
		{
			return "Enable Mirror";
		}
		return "Disable Mirror";
	}

	// Token: 0x06004123 RID: 16675 RVA: 0x0002E9E1 File Offset: 0x0002CBE1
	private static GStruct88 smethod_1()
	{
		if (!GClass1116.MirrorEnabled)
		{
			return GStruct88.YellowGreen;
		}
		return GStruct88.OrangeRed;
	}

	// Token: 0x06004124 RID: 16676 RVA: 0x0002E9F5 File Offset: 0x0002CBF5
	internal override void OnShown()
	{
		base.OnShown();
		this.Refresh();
	}

	// Token: 0x06004125 RID: 16677 RVA: 0x001A4778 File Offset: 0x001A2978
	private void Refresh()
	{
		bool mirrorEnabled = GClass1116.MirrorEnabled;
		this.gclass1349_0.gclass1367_0.SetText(GClass545.smethod_0());
		this.gclass1349_0.method_3(GClass545.smethod_1());
		this.gclass1376_0.method_4(mirrorEnabled);
		this.gclass1367_0.method_23(mirrorEnabled ? 1f : 0.4f, 100, (GEnum264)0);
	}

	// Token: 0x06004126 RID: 16678 RVA: 0x0002EA03 File Offset: 0x0002CC03
	protected override void Dispose(bool bool_5)
	{
		this.gclass1376_0.method_16();
		base.Dispose(bool_5);
	}

	// Token: 0x04002FA1 RID: 12193
	private readonly GClass1349 gclass1349_0;

	// Token: 0x04002FA2 RID: 12194
	private readonly GClass1376 gclass1376_0;

	// Token: 0x04002FA3 RID: 12195
	private readonly GClass1367 gclass1367_0;
}
