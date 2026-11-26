using System;
using System.Globalization;

// Token: 0x020008FC RID: 2300
public sealed class GClass551 : GClass539
{
	// Token: 0x06004193 RID: 16787 RVA: 0x001A7008 File Offset: 0x001A5208
	public GClass551(GEnum148 genum148_1, GEnum147 genum147_0) : base(GClass1124.smethod_0(genum148_1) ? "Double Time" : "Half Time", true)
	{
		GClass551 <>4__this = this;
		this.genum148_0 = (GClass1124.smethod_0(genum148_1) ? GEnum148.DoubleTime : GEnum148.HalfTime);
		float num = (float)GClass1187.gclass1433_0.method_0() / 2f;
		this.class120_0 = Class120.Create(this.gclass1405_0);
		if (this.class120_0 != null)
		{
			this.float_0 += 30f;
		}
		this.gclass1367_2 = new GClass1367(this.method_12(), 14f, new GStruct84(0f, this.float_0 - 30f), GStruct84.Zero, 0.94f, true, GStruct88.LightGray, true)
		{
			genum196_0 = (GEnum196)7,
			genum275_0 = GEnum275.Centre
		};
		this.gclass1405_0.method_11(this.gclass1367_2);
		GClass1367 gclass = new GClass1367((this.genum148_0 == GEnum148.DoubleTime) ? "Speed increase" : "Speed decrease", 16f, new GStruct84(num - 230f, this.float_0), 0.94f, true, GStruct88.White);
		gclass.genum275_0 = GEnum275.CentreLeft;
		this.gclass1405_0.method_11(gclass);
		this.gclass1401_0 = new GClass1401(this.gclass1405_0, GClass1124.smethod_2(this.genum148_0), GClass1124.smethod_3(this.genum148_0), GClass1124.smethod_8(this.genum148_0), new GStruct84(num - 100f, this.float_0), 200);
		this.gclass1401_0.double_5 = 0.05;
		this.list_1.Add(this.gclass1401_0);
		this.gclass1401_0.gdelegate116_0 = delegate(bool bool_0)
		{
			if (!<>4__this.bool_5 && <>4__this.method_13())
			{
				GClass1124.smethod_11(<>4__this.genum148_0, <>4__this.gclass1401_0.double_1);
				<>4__this.Refresh();
			}
		};
		this.gstruct84_1 = new GStruct84(num + 115f, this.float_0);
		this.gclass1367_0 = new GClass1367(string.Empty, 16f, this.gstruct84_1, 0.94f, true, GStruct88.White);
		this.gclass1367_0.genum275_0 = GEnum275.CentreLeft;
		this.gclass1367_0.bool_1 = true;
		this.gclass1367_0.string_0 = "Click to type the speed";
		this.gclass1367_0.method_2(delegate(object sender, EventArgs e)
		{
			<>4__this.method_18();
		});
		this.gclass1405_0.method_11(this.gclass1367_0);
		this.gclass1367_1 = new GClass1367("reset", 14f, new GStruct84(num + 165f, this.float_0), 0.94f, true, GStruct88.Gray);
		this.gclass1367_1.genum275_0 = GEnum275.CentreLeft;
		this.gclass1367_1.gclass1413_1 = new GClass1413(GStruct88.Gray, GStruct88.White, 0, 100);
		this.gclass1367_1.method_2(delegate(object sender, EventArgs e)
		{
			GClass1124.smethod_11(<>4__this.genum148_0, GClass1124.smethod_7(<>4__this.genum148_0));
			<>4__this.Refresh();
		});
		this.gclass1405_0.method_11(this.gclass1367_1);
		this.float_0 += 35f;
		this.gclass1352_0 = new GClass1352("Adjust pitch (the pitch follows the speed)", 0.8f, new GStruct84(num - 230f, this.float_0 - 8f), 0.94f, GClass1124.smethod_9(this.genum148_0), 0f);
		this.gclass1352_0.method_8(delegate(object object_0, bool bool_0)
		{
			GClass1124.smethod_13(<>4__this.genum148_0, bool_0);
		});
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_0.list_0);
		this.float_0 += 35f;
		this.gclass1352_1 = new GClass1352((this.genum148_0 == GEnum148.DoubleTime) ? "No Limits (up to 5.00x)" : "No Limits (down to 0.10x)", 0.8f, new GStruct84(num - 230f, this.float_0 - 8f), 0.94f, GClass1124.NoLimits, 0f);
		this.gclass1352_1.method_8(delegate(object object_0, bool bool_0)
		{
			GClass1124.smethod_1(bool_0);
			<>4__this.Refresh();
		});
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_1.list_0);
		this.float_0 += 45f;
		this.gclass1349_0 = base.method_6(this.method_16(), this.method_17(), delegate(object sender, EventArgs e)
		{
			<>4__this.method_15(!<>4__this.method_13());
			<>4__this.Refresh();
		}, false, false, true);
		base.method_6("Back", GStruct88.Gray, null, true, false, true);
		base.method_2(delegate(object sender, EventArgs e)
		{
			if (GClass1187.genum113_1 == GEnum113.SelectPlay)
			{
				GClass1187.smethod_10(new GClass546(genum147_0));
			}
		});
	}

	// Token: 0x06004194 RID: 16788 RVA: 0x0002EF1B File Offset: 0x0002D11B
	private bool method_11()
	{
		return this.method_13() && GClass1124.smethod_6(GClass1124.smethod_8(this.genum148_0));
	}

	// Token: 0x06004195 RID: 16789 RVA: 0x0002EF37 File Offset: 0x0002D137
	private string method_12()
	{
		if (this.method_11())
		{
			return "Past lazer's limits: the replay might not play on lazer.";
		}
		if (this.genum148_0 != GEnum148.DoubleTime)
		{
			return "Play the beatmap slower than normal.";
		}
		return "Play the beatmap faster than normal.";
	}

	// Token: 0x06004196 RID: 16790 RVA: 0x0002EF5C File Offset: 0x0002D15C
	private bool method_13()
	{
		return (GClass942.genum148_0 & ((this.genum148_0 == GEnum148.DoubleTime) ? (GEnum148.DoubleTime | GEnum148.Nightcore) : GEnum148.HalfTime)) > GEnum148.None;
	}

	// Token: 0x06004197 RID: 16791 RVA: 0x0002EF7D File Offset: 0x0002D17D
	private bool method_14()
	{
		return this.genum148_0 == GEnum148.DoubleTime && (GClass942.genum148_0 & GEnum148.Nightcore) > GEnum148.None;
	}

	// Token: 0x06004198 RID: 16792 RVA: 0x001A7448 File Offset: 0x001A5648
	private void method_15(bool bool_8)
	{
		if (bool_8)
		{
			GClass942.genum148_0 |= this.genum148_0;
			GClass942.smethod_6(this.genum148_0);
		}
		else
		{
			GClass942.genum148_0 &= ~((this.genum148_0 == GEnum148.DoubleTime) ? (GEnum148.DoubleTime | GEnum148.Nightcore) : GEnum148.HalfTime);
			GClass942.smethod_6(GEnum148.None);
		}
		GClass942.smethod_2();
	}

	// Token: 0x06004199 RID: 16793 RVA: 0x0002EF99 File Offset: 0x0002D199
	private string method_16()
	{
		if (!this.method_13())
		{
			return "Enable Rate Change";
		}
		return "Disable Rate Change";
	}

	// Token: 0x0600419A RID: 16794 RVA: 0x0002EFAE File Offset: 0x0002D1AE
	private GStruct88 method_17()
	{
		if (!this.method_13())
		{
			return GStruct88.YellowGreen;
		}
		return GStruct88.OrangeRed;
	}

	// Token: 0x0600419B RID: 16795 RVA: 0x0002EFC3 File Offset: 0x0002D1C3
	internal override void OnShown()
	{
		base.OnShown();
		this.Refresh();
	}

	// Token: 0x0600419C RID: 16796 RVA: 0x001A74A4 File Offset: 0x001A56A4
	public override void Update()
	{
		base.Update();
		bool flag;
		if ((flag = (GClass1340.smethod_1() == GEnum103.Pressed)) && this.bool_0 && this.method_13())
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
		Class120 @class = this.class120_0;
		if (@class == null)
		{
			return;
		}
		@class.method_0();
	}

	// Token: 0x0600419D RID: 16797 RVA: 0x001A7520 File Offset: 0x001A5720
	internal override bool OnKeyDown(GEnum104 genum104_0)
	{
		if (this.gclass1414_0 != null && this.gclass1414_0.method_0())
		{
			return false;
		}
		if (GClass1124.smethod_20(genum104_0))
		{
			this.Refresh();
			return true;
		}
		if ((genum104_0 == GEnum104.Left || genum104_0 == GEnum104.Right) && this.method_13())
		{
			GClass1124.smethod_11(this.genum148_0, GClass1124.smethod_8(this.genum148_0) + ((genum104_0 == GEnum104.Right) ? 0.01 : -0.01));
			this.Refresh();
			return true;
		}
		return base.OnKeyDown(genum104_0);
	}

	// Token: 0x0600419E RID: 16798 RVA: 0x001A75A8 File Offset: 0x001A57A8
	private void method_18()
	{
		if (this.gclass1414_0 == null && this.method_13())
		{
			this.gclass1414_0 = new GClass1414(GClass1124.smethod_8(this.genum148_0).ToString("0.00", CultureInfo.InvariantCulture), 16f, this.gstruct84_1 - new GStruct84(0f, 9f), 60f, 0.95f, false);
			this.gclass1414_0.int_0 = 6;
			this.gclass1414_0.method_2(delegate(GClass1414 gclass1414_1, bool bool_8)
			{
				string s = (this.gclass1414_0.GetText() ?? string.Empty).Trim().TrimEnd(new char[]
				{
					'x',
					'X'
				}).Replace(',', '.');
				double double_;
				if (bool_8 && double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double_))
				{
					GClass1124.smethod_11(this.genum148_0, double_);
				}
				this.method_19();
			});
			this.gclass1405_0.method_13<GClass1360>(this.gclass1414_0.list_0);
			this.gclass1367_0.float_3 = 0f;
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

	// Token: 0x0600419F RID: 16799 RVA: 0x001A7680 File Offset: 0x001A5880
	private void method_19()
	{
		GClass1414 box = this.gclass1414_0;
		this.gclass1414_0 = null;
		if (box != null)
		{
			GClass1187.gclass621_0.Schedule(delegate()
			{
				this.gclass1405_0.method_19<GClass1360>(box.list_0);
				box.Dispose();
			}, true);
		}
		this.Refresh();
	}

	// Token: 0x060041A0 RID: 16800 RVA: 0x0002EFD1 File Offset: 0x0002D1D1
	protected override void Dispose(bool bool_8)
	{
		GClass1414 gclass = this.gclass1414_0;
		if (gclass != null)
		{
			gclass.Dispose();
		}
		base.Dispose(bool_8);
	}

	// Token: 0x060041A1 RID: 16801 RVA: 0x001A76D4 File Offset: 0x001A58D4
	private void Refresh()
	{
		bool flag = this.method_13();
		bool flag2 = GClass1124.smethod_10(this.genum148_0);
		this.bool_5 = true;
		this.gclass1401_0.method_21(GClass1124.smethod_2(this.genum148_0), GClass1124.smethod_3(this.genum148_0), GClass1124.smethod_8(this.genum148_0));
		this.gclass1401_0.method_1(!flag);
		for (int i = 0; i < this.gclass1401_0.list_0.Count; i++)
		{
			float num = (i == this.gclass1401_0.list_0.Count - 1) ? 0.5f : 1f;
			this.gclass1401_0.list_0[i].method_23(num * (flag ? 1f : 0.3f), 140, (GEnum264)0);
		}
		this.bool_5 = false;
		string text = GClass1124.smethod_21(GClass1124.smethod_8(this.genum148_0));
		this.gclass1367_0.SetText(flag2 ? text : (text + " (default)"));
		this.gclass1367_0.bool_1 = flag;
		this.gclass1367_0.method_23((this.gclass1414_0 != null) ? 0f : ((!flag) ? 0.3f : (flag2 ? 1f : 0.6f)), 140, (GEnum264)0);
		bool flag3 = flag && flag2;
		this.gclass1367_1.bool_1 = flag3;
		this.gclass1367_1.method_23(flag3 ? 1f : 0f, 140, (GEnum264)0);
		bool flag4 = flag && !this.method_14();
		this.gclass1352_0.method_6(this.method_14() || GClass1124.smethod_9(this.genum148_0));
		this.gclass1352_0.method_1(flag4);
		foreach (GClass1360 gclass in this.gclass1352_0.list_0)
		{
			gclass.method_23(flag4 ? 1f : 0.3f, 140, (GEnum264)0);
		}
		this.gclass1352_1.method_6(GClass1124.NoLimits);
		this.gclass1352_1.method_1(flag);
		foreach (GClass1360 gclass2 in this.gclass1352_1.list_0)
		{
			gclass2.method_23(flag ? 1f : 0.3f, 140, (GEnum264)0);
		}
		this.gclass1367_2.SetText(this.method_12());
		this.gclass1367_2.gstruct88_0 = (this.method_11() ? GStruct88.Orange : GStruct88.LightGray);
		this.gclass1349_0.gclass1367_0.SetText(this.method_16());
		this.gclass1349_0.method_3(this.method_17());
	}

	// Token: 0x04002FE1 RID: 12257
	private const float float_1 = 0.3f;

	// Token: 0x04002FE2 RID: 12258
	private readonly GEnum148 genum148_0;

	// Token: 0x04002FE3 RID: 12259
	private readonly GClass1401 gclass1401_0;

	// Token: 0x04002FE4 RID: 12260
	private readonly GClass1367 gclass1367_0;

	// Token: 0x04002FE5 RID: 12261
	private readonly GClass1367 gclass1367_1;

	// Token: 0x04002FE6 RID: 12262
	private readonly GClass1352 gclass1352_0;

	// Token: 0x04002FE7 RID: 12263
	private readonly GClass1352 gclass1352_1;

	// Token: 0x04002FE8 RID: 12264
	private readonly GClass1367 gclass1367_2;

	// Token: 0x04002FE9 RID: 12265
	private readonly GClass1349 gclass1349_0;

	// Token: 0x04002FEA RID: 12266
	private readonly GStruct84 gstruct84_1;

	// Token: 0x04002FEB RID: 12267
	private GClass1414 gclass1414_0;

	// Token: 0x04002FEC RID: 12268
	private bool bool_5;

	// Token: 0x04002FED RID: 12269
	private bool bool_6;

	// Token: 0x04002FEE RID: 12270
	private bool bool_7;

	// Token: 0x04002FEF RID: 12271
	private readonly Class120 class120_0;
}
