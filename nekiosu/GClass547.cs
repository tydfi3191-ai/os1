using System;

// Token: 0x020008F3 RID: 2291
public sealed class GClass547 : GClass539
{
	// Token: 0x0600414F RID: 16719 RVA: 0x001A5A20 File Offset: 0x001A3C20
	public GClass547() : base("Pitch", true)
	{
		float num = (float)GClass1187.gclass1433_0.method_0() / 2f;
		this.gclass1405_0.method_11(new GClass1367("Change the music's pitch.", 14f, new GStruct84(0f, this.float_0 - 30f), GStruct84.Zero, 0.94f, true, GStruct88.LightGray, true)
		{
			genum196_0 = (GEnum196)7,
			genum275_0 = GEnum275.Centre
		});
		GClass1367 gclass = new GClass1367("Semitones", 16f, new GStruct84(num - 230f, this.float_0), 0.94f, true, GStruct88.White);
		gclass.genum275_0 = GEnum275.CentreLeft;
		this.gclass1405_0.method_11(gclass);
		this.gclass1401_0 = new GClass1401(this.gclass1405_0, -12.0, 12.0, GClass1121.Semitones, new GStruct84(num - 100f, this.float_0), 200);
		this.gclass1401_0.double_5 = 0.5;
		this.list_1.Add(this.gclass1401_0);
		this.gclass1401_0.gdelegate116_0 = delegate(bool bool_8)
		{
			if (!this.bool_5 && GClass1121.Enabled)
			{
				GClass1121.smethod_1(this.gclass1401_0.double_1);
				this.Refresh();
			}
		};
		this.gclass1367_0 = new GClass1367(string.Empty, 16f, new GStruct84(num + 115f, this.float_0), 0.94f, true, GStruct88.White);
		this.gclass1367_0.genum275_0 = GEnum275.CentreLeft;
		this.gclass1405_0.method_11(this.gclass1367_0);
		this.float_0 += 45f;
		this.gclass1349_0 = base.method_6(GClass547.smethod_0(), GClass547.smethod_1(), delegate(object sender, EventArgs e)
		{
			GClass1121.smethod_0(!GClass1121.Enabled);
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

	// Token: 0x06004150 RID: 16720 RVA: 0x0002EBDD File Offset: 0x0002CDDD
	private static string smethod_0()
	{
		if (!GClass1121.Enabled)
		{
			return "Enable Pitch";
		}
		return "Disable Pitch";
	}

	// Token: 0x06004151 RID: 16721 RVA: 0x0002EBF1 File Offset: 0x0002CDF1
	private static GStruct88 smethod_1()
	{
		if (!GClass1121.Enabled)
		{
			return GStruct88.YellowGreen;
		}
		return GStruct88.OrangeRed;
	}

	// Token: 0x06004152 RID: 16722 RVA: 0x0002EC05 File Offset: 0x0002CE05
	internal override void OnShown()
	{
		base.OnShown();
		this.Refresh();
	}

	// Token: 0x06004153 RID: 16723 RVA: 0x001A5C18 File Offset: 0x001A3E18
	public override void Update()
	{
		base.Update();
		bool flag;
		if ((flag = (GClass1340.smethod_1() == GEnum103.Pressed)) && this.bool_0 && GClass1121.Enabled)
		{
			if (!this.bool_7)
			{
				this.bool_6 = this.gclass1401_0.method_24();
			}
		}
		else
		{
			this.bool_6 = false;
		}
		if (this.bool_6)
		{
			this.gclass1401_0.method_26();
		}
		this.bool_7 = flag;
	}

	// Token: 0x06004154 RID: 16724 RVA: 0x001A5C84 File Offset: 0x001A3E84
	internal override bool OnKeyDown(GEnum104 genum104_0)
	{
		if ((genum104_0 == GEnum104.Left || genum104_0 == GEnum104.Right) && GClass1121.Enabled)
		{
			GClass1121.smethod_1(GClass1121.Semitones + ((genum104_0 == GEnum104.Right) ? 0.5 : -0.5));
			this.Refresh();
			return true;
		}
		return base.OnKeyDown(genum104_0);
	}

	// Token: 0x06004155 RID: 16725 RVA: 0x001A5CD8 File Offset: 0x001A3ED8
	private void Refresh()
	{
		bool enabled = GClass1121.Enabled;
		this.bool_5 = true;
		this.gclass1401_0.method_21(-12.0, 12.0, GClass1121.Semitones);
		this.gclass1401_0.method_1(!enabled);
		for (int i = 0; i < this.gclass1401_0.list_0.Count; i++)
		{
			float num = (i == this.gclass1401_0.list_0.Count - 1) ? 0.5f : 1f;
			this.gclass1401_0.list_0[i].method_23(num * (enabled ? 1f : 0.3f), 140, (GEnum264)0);
		}
		this.bool_5 = false;
		this.gclass1367_0.SetText(GClass1121.smethod_2(GClass1121.Semitones));
		this.gclass1367_0.method_23(enabled ? 1f : 0.3f, 140, (GEnum264)0);
		this.gclass1349_0.gclass1367_0.SetText(GClass547.smethod_0());
		this.gclass1349_0.method_3(GClass547.smethod_1());
	}

	// Token: 0x04002FB8 RID: 12216
	private const float float_1 = 0.3f;

	// Token: 0x04002FB9 RID: 12217
	private readonly GClass1401 gclass1401_0;

	// Token: 0x04002FBA RID: 12218
	private readonly GClass1367 gclass1367_0;

	// Token: 0x04002FBB RID: 12219
	private readonly GClass1349 gclass1349_0;

	// Token: 0x04002FBC RID: 12220
	private bool bool_5;

	// Token: 0x04002FBD RID: 12221
	private bool bool_6;

	// Token: 0x04002FBE RID: 12222
	private bool bool_7;
}
