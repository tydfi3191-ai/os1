using System;
using System.Collections.Generic;
using System.Globalization;

// Token: 0x020008DE RID: 2270
public sealed class GClass541 : GClass539
{
	// Token: 0x060040D4 RID: 16596 RVA: 0x001A2A2C File Offset: 0x001A0C2C
	public GClass541() : base("Difficulty Adjust", true)
	{
		float num = (float)GClass1187.gclass1433_0.method_0() / 2f;
		this.class120_0 = Class120.Create(this.gclass1405_0);
		if (this.class120_0 != null)
		{
			this.float_0 += 30f;
		}
		this.gclass1367_0 = new GClass1367(GClass541.smethod_1(), 14f, new GStruct84(0f, this.float_0 - 30f), GStruct84.Zero, 0.94f, true, GStruct88.LightGray, true)
		{
			genum196_0 = (GEnum196)7,
			genum275_0 = GEnum275.Centre
		};
		this.gclass1405_0.method_11(this.gclass1367_0);
		GEnum170[] array = GClass1117.smethod_13(GClass1116.SelectedPlayMode);
		for (int i = 0; i < array.Length; i++)
		{
			GEnum170 genum170_ = array[i];
			GClass541.Class121 row = new GClass541.Class121
			{
				genum170_0 = genum170_
			};
			GClass1367 gclass = new GClass1367(GClass1117.smethod_14(genum170_), 16f, new GStruct84(num - 230f, this.float_0), 0.94f, true, GStruct88.White);
			gclass.genum275_0 = GEnum275.CentreLeft;
			this.gclass1405_0.method_11(gclass);
			row.gclass1401_0 = new GClass1401(this.gclass1405_0, (double)GClass1117.smethod_16(genum170_), (double)GClass1117.smethod_17(genum170_), (double)GClass541.smethod_4(genum170_), new GStruct84(num - 100f, this.float_0), 200);
			row.gclass1401_0.double_5 = 0.10000000149011612;
			this.list_1.Add(row.gclass1401_0);
			row.gclass1401_0.gdelegate116_0 = delegate(bool bool_0)
			{
				if (!this.bool_5 && GClass1117.Enabled)
				{
					GClass1117.smethod_11(row.genum170_0, new float?((float)row.gclass1401_0.double_1));
					this.method_13();
				}
			};
			row.gclass1367_0 = new GClass1367(string.Empty, 16f, new GStruct84(num + 115f, this.float_0), 0.94f, true, GStruct88.White);
			row.gclass1367_0.genum275_0 = GEnum275.CentreLeft;
			row.gclass1367_0.string_0 = "Click to type the value";
			row.gclass1367_0.method_2(delegate(object sender, EventArgs e)
			{
				this.method_11(row);
			});
			this.gclass1405_0.method_11(row.gclass1367_0);
			row.gclass1367_1 = new GClass1367("reset", 14f, new GStruct84(num + 155f, this.float_0), 0.94f, true, GStruct88.Gray);
			row.gclass1367_1.genum275_0 = GEnum275.CentreLeft;
			row.gclass1367_1.gclass1413_1 = new GClass1413(GStruct88.Gray, GStruct88.White, 0, 100);
			row.gclass1367_1.method_2(delegate(object sender, EventArgs e)
			{
				GClass1117.smethod_11(row.genum170_0, null);
				this.method_13();
			});
			this.gclass1405_0.method_11(row.gclass1367_1);
			this.list_2.Add(row);
			this.float_0 += 35f;
		}
		this.gclass1352_0 = new GClass1352("Extended Limits (beyond normal 0-10 ranges)", 0.8f, new GStruct84(num - 230f, this.float_0 - 8f), 0.94f, GClass1117.ExtendedLimits, 0f);
		this.gclass1352_0.method_8(delegate(object object_0, bool bool_7)
		{
			GClass1117.smethod_6(bool_7);
			this.method_13();
		});
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_0.list_0);
		this.float_0 += 35f;
		this.gclass1352_1 = new GClass1352("No Limits (beyond Extended Limits)", 0.8f, new GStruct84(num - 230f, this.float_0 - 8f), 0.94f, GClass1117.NoLimits, 0f);
		this.gclass1352_1.method_8(delegate(object object_0, bool bool_7)
		{
			GClass1117.smethod_7(bool_7);
			this.method_13();
		});
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_1.list_0);
		this.float_0 += 45f;
		this.gclass1349_0 = base.method_6(GClass541.smethod_2(), GClass541.smethod_3(), delegate(object sender, EventArgs e)
		{
			GClass1117.smethod_5(!GClass1117.Enabled);
			this.method_13();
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

	// Token: 0x060040D5 RID: 16597 RVA: 0x0002E5A9 File Offset: 0x0002C7A9
	private static bool smethod_0()
	{
		return GClass1117.smethod_9(GClass1116.SelectedPlayMode);
	}

	// Token: 0x060040D6 RID: 16598 RVA: 0x0002E5B5 File Offset: 0x0002C7B5
	private static string smethod_1()
	{
		if (!GClass541.smethod_0())
		{
			return "Override a beatmap's difficulty settings.";
		}
		return "Past lazer's limits: the replay might not play on lazer.";
	}

	// Token: 0x060040D7 RID: 16599 RVA: 0x0002E5C9 File Offset: 0x0002C7C9
	private static string smethod_2()
	{
		if (!GClass1117.Enabled)
		{
			return "Enable Difficulty Adjust";
		}
		return "Disable Difficulty Adjust";
	}

	// Token: 0x060040D8 RID: 16600 RVA: 0x0002E5DD File Offset: 0x0002C7DD
	private static GStruct88 smethod_3()
	{
		if (!GClass1117.Enabled)
		{
			return GStruct88.YellowGreen;
		}
		return GStruct88.OrangeRed;
	}

	// Token: 0x060040D9 RID: 16601 RVA: 0x0002E5F1 File Offset: 0x0002C7F1
	internal override void OnShown()
	{
		base.OnShown();
		this.method_13();
	}

	// Token: 0x060040DA RID: 16602 RVA: 0x001A2EB4 File Offset: 0x001A10B4
	public override void Update()
	{
		base.Update();
		bool flag;
		if ((flag = (GClass1340.smethod_1() == GEnum103.Pressed)) && this.bool_0 && GClass1117.Enabled)
		{
			if (!this.bool_6)
			{
				this.class121_0 = this.list_2.Find((GClass541.Class121 class121_0) => class121_0.gclass1401_0.method_24());
			}
		}
		else
		{
			this.class121_0 = null;
		}
		GClass541.Class121 @class = this.class121_0;
		if (@class != null)
		{
			@class.gclass1401_0.method_26();
		}
		this.bool_6 = flag;
		Class120 class2 = this.class120_0;
		if (class2 == null)
		{
			return;
		}
		class2.method_0();
	}

	// Token: 0x060040DB RID: 16603 RVA: 0x0002E5FF File Offset: 0x0002C7FF
	internal override bool OnKeyDown(GEnum104 genum104_0)
	{
		return (this.gclass1414_0 == null || !this.gclass1414_0.method_0()) && base.OnKeyDown(genum104_0);
	}

	// Token: 0x060040DC RID: 16604 RVA: 0x001A2F50 File Offset: 0x001A1150
	private void method_11(GClass541.Class121 class121_2)
	{
		if (this.gclass1414_0 == null && GClass1117.Enabled)
		{
			this.class121_1 = class121_2;
			this.gclass1414_0 = new GClass1414(GClass1117.smethod_1(class121_2.genum170_0, GClass541.smethod_4(class121_2.genum170_0)), 16f, class121_2.gclass1367_0.gstruct84_1 - new GStruct84(0f, 9f), 60f, 0.95f, false);
			this.gclass1414_0.int_0 = 6;
			this.gclass1414_0.method_2(delegate(GClass1414 gclass1414_1, bool bool_7)
			{
				string text = (this.gclass1414_0.GetText() ?? string.Empty).Trim().Replace(',', '.');
				float value;
				if (bool_7 && this.class121_1.genum170_0 == GEnum170.ApproachRate && text.StartsWith("-inf", StringComparison.OrdinalIgnoreCase))
				{
					GClass1117.smethod_11(this.class121_1.genum170_0, new float?(-101f));
				}
				else if (bool_7 && float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
				{
					GClass1117.smethod_11(this.class121_1.genum170_0, new float?(value));
				}
				this.method_12();
			});
			this.gclass1405_0.method_13<GClass1360>(this.gclass1414_0.list_0);
			class121_2.gclass1367_0.float_3 = 0f;
			this.method_13();
			GClass1187.gclass621_0.Schedule(delegate()
			{
				GClass1414 gclass = this.gclass1414_0;
				if (gclass == null)
				{
					return;
				}
				gclass.method_15();
			}, true);
			return;
		}
	}

	// Token: 0x060040DD RID: 16605 RVA: 0x001A3034 File Offset: 0x001A1234
	private void method_12()
	{
		GClass1414 box = this.gclass1414_0;
		this.gclass1414_0 = null;
		this.class121_1 = null;
		if (box != null)
		{
			GClass1187.gclass621_0.Schedule(delegate()
			{
				this.gclass1405_0.method_19<GClass1360>(box.list_0);
				box.Dispose();
			}, true);
		}
		this.method_13();
	}

	// Token: 0x060040DE RID: 16606 RVA: 0x0002E61F File Offset: 0x0002C81F
	protected override void Dispose(bool bool_7)
	{
		GClass1414 gclass = this.gclass1414_0;
		if (gclass != null)
		{
			gclass.Dispose();
		}
		base.Dispose(bool_7);
	}

	// Token: 0x060040DF RID: 16607 RVA: 0x001A3090 File Offset: 0x001A1290
	private static float smethod_4(GEnum170 genum170_0)
	{
		float? num = GClass1117.smethod_10(genum170_0);
		if (num == null)
		{
			return GClass541.smethod_5(genum170_0);
		}
		return num.GetValueOrDefault();
	}

	// Token: 0x060040E0 RID: 16608 RVA: 0x001A30BC File Offset: 0x001A12BC
	private static float smethod_5(GEnum170 genum170_0)
	{
		GClass1051 gclass = GClass1507.smethod_4();
		if (gclass == null)
		{
			return 5f;
		}
		switch (genum170_0)
		{
		case GEnum170.CircleSize:
			return gclass.float_1;
		case GEnum170.DrainRate:
			return gclass.float_2;
		case GEnum170.OverallDifficulty:
			return gclass.float_3;
		default:
			return gclass.float_0;
		}
	}

	// Token: 0x060040E1 RID: 16609 RVA: 0x001A3108 File Offset: 0x001A1308
	private void method_13()
	{
		bool enabled = GClass1117.Enabled;
		this.bool_5 = true;
		foreach (GClass541.Class121 @class in this.list_2)
		{
			float? num = GClass1117.smethod_10(@class.genum170_0);
			@class.gclass1401_0.method_21((double)GClass1117.smethod_16(@class.genum170_0), (double)GClass1117.smethod_17(@class.genum170_0), (double)GClass541.smethod_4(@class.genum170_0));
			@class.gclass1401_0.method_1(!enabled);
			for (int i = 0; i < @class.gclass1401_0.list_0.Count; i++)
			{
				float num2 = (i == @class.gclass1401_0.list_0.Count - 1) ? 0.5f : 1f;
				@class.gclass1401_0.list_0[i].method_23(num2 * (enabled ? 1f : 0.3f), 140, (GEnum264)0);
			}
			string text = GClass1117.smethod_1(@class.genum170_0, GClass541.smethod_4(@class.genum170_0));
			@class.gclass1367_0.SetText((num != null) ? text : (text + " (default)"));
			@class.gclass1367_0.bool_1 = enabled;
			@class.gclass1367_0.method_23((@class == this.class121_1) ? 0f : ((!enabled) ? 0.3f : ((num != null) ? 1f : 0.6f)), 140, (GEnum264)0);
			bool flag = enabled && num != null && @class != this.class121_1;
			@class.gclass1367_1.bool_1 = flag;
			@class.gclass1367_1.method_23(flag ? 1f : 0f, 140, (GEnum264)0);
		}
		this.bool_5 = false;
		this.gclass1367_0.SetText(GClass541.smethod_1());
		this.gclass1367_0.gstruct88_0 = (GClass541.smethod_0() ? GStruct88.Orange : GStruct88.LightGray);
		this.gclass1349_0.gclass1367_0.SetText(GClass541.smethod_2());
		this.gclass1349_0.method_3(GClass541.smethod_3());
	}

	// Token: 0x04002F66 RID: 12134
	private const float float_1 = 0.3f;

	// Token: 0x04002F67 RID: 12135
	private readonly List<GClass541.Class121> list_2 = new List<GClass541.Class121>();

	// Token: 0x04002F68 RID: 12136
	private readonly GClass1352 gclass1352_0;

	// Token: 0x04002F69 RID: 12137
	private readonly GClass1352 gclass1352_1;

	// Token: 0x04002F6A RID: 12138
	private readonly GClass1367 gclass1367_0;

	// Token: 0x04002F6B RID: 12139
	private readonly GClass1349 gclass1349_0;

	// Token: 0x04002F6C RID: 12140
	private bool bool_5;

	// Token: 0x04002F6D RID: 12141
	private GClass541.Class121 class121_0;

	// Token: 0x04002F6E RID: 12142
	private bool bool_6;

	// Token: 0x04002F6F RID: 12143
	private GClass1414 gclass1414_0;

	// Token: 0x04002F70 RID: 12144
	private GClass541.Class121 class121_1;

	// Token: 0x04002F71 RID: 12145
	private readonly Class120 class120_0;

	// Token: 0x020008DF RID: 2271
	private sealed class Class121
	{
		// Token: 0x04002F72 RID: 12146
		public GEnum170 genum170_0;

		// Token: 0x04002F73 RID: 12147
		public GClass1401 gclass1401_0;

		// Token: 0x04002F74 RID: 12148
		public GClass1367 gclass1367_0;

		// Token: 0x04002F75 RID: 12149
		public GClass1367 gclass1367_1;
	}
}
