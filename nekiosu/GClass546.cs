using System;
using System.Collections.Generic;

// Token: 0x020008F1 RID: 2289
public sealed class GClass546 : GClass539
{
	// Token: 0x06004137 RID: 16695 RVA: 0x001A4BB8 File Offset: 0x001A2DB8
	public GClass546(GEnum147 genum147_1) : base(GClass1311.smethod_0(GEnum116.ModSelection_Title), true)
	{
		this.genum147_0 = genum147_1;
		if (GClass1187.genum113_1 == GEnum113.SelectPlay && (this.genum147_0 & (GEnum147)2) > (GEnum147)0 && GClass546.ShowsRateHint)
		{
			GClass1367 gclass = GClass546.smethod_0(this.float_0);
			this.gclass1405_0.method_11(gclass);
			this.float_0 += gclass.GetTextSize().Y;
		}
		GClass1405 gclass1405_ = this.gclass1405_0;
		GClass1367 gclass2 = new GClass1367(string.Empty, 30f, new GStruct84(0f, this.float_0 - 20f), GStruct84.Zero, 0.94f, true, GStruct88.White, true)
		{
			genum196_0 = (GEnum196)7
		};
		GClass1367 gclass1357_ = gclass2;
		this.gclass1367_0 = gclass2;
		gclass1405_.method_11(gclass1357_);
		this.gclass1367_0.genum275_0 = GEnum275.Centre;
		this.float_0 += this.gclass1367_0.GetTextSize().Y + 35f;
		this.float_1 = this.float_0;
		this.gclass1405_0.method_11(new GClass1367(GClass1311.smethod_0(GEnum116.ModSelection_Reduction), 24f, new GStruct84(20f, this.float_0 - 13f), GStruct84.Zero, 0.94f, true, GStruct88.LimeGreen, true));
		if ((this.genum147_0 & (GEnum147)10) > (GEnum147)0)
		{
			this.method_11(new GClass1240(this.method_12(0, 0), new GEnum148[]
			{
				GEnum148.Easy
			}));
		}
		if ((this.genum147_0 & (GEnum147)10) > (GEnum147)0)
		{
			this.method_11(new GClass1240(this.method_12(0, 1), new GEnum148[]
			{
				GEnum148.NoFail
			}));
		}
		if ((this.genum147_0 & (GEnum147)2) > (GEnum147)0)
		{
			this.method_11(new GClass1240(this.method_12(0, 2), new GEnum148[]
			{
				GEnum148.HalfTime
			}));
		}
		this.float_0 += 60f;
		this.gclass1405_0.method_11(new GClass1367(GClass1311.smethod_0(GEnum116.ModSelection_Increase), 24f, new GStruct84(20f, this.float_0 - 13f), GStruct84.Zero, 0.94f, true, GStruct88.OrangeRed, true));
		if ((this.genum147_0 & (GEnum147)10) > (GEnum147)0)
		{
			this.method_11(new GClass1240(this.method_12(1, 0), new GEnum148[]
			{
				GEnum148.HardRock
			}));
		}
		if ((this.genum147_0 & (GEnum147)4) > (GEnum147)0)
		{
			this.method_11(new GClass1240(this.method_12(1, 1), new GEnum148[]
			{
				GEnum148.SuddenDeath,
				GEnum148.Perfect
			}));
		}
		else if ((this.genum147_0 & (GEnum147)10) > (GEnum147)0)
		{
			this.method_11(new GClass1240(this.method_12(1, 1), new GEnum148[]
			{
				GEnum148.SuddenDeath
			}));
		}
		if ((this.genum147_0 & (GEnum147)2) > (GEnum147)0)
		{
			this.method_11(new GClass1240(this.method_12(1, 2), new GEnum148[]
			{
				GEnum148.DoubleTime,
				GEnum148.Nightcore
			}));
		}
		if ((this.genum147_0 & (GEnum147)10) > (GEnum147)0)
		{
			if (GClass567.smethod_0() == GEnum149.OsuMania)
			{
				this.method_11(new GClass1240(this.method_12(1, 3), new GEnum148[]
				{
					GEnum148.FadeIn,
					GEnum148.Hidden
				}));
			}
			else
			{
				this.method_11(new GClass1240(this.method_12(1, 3), new GEnum148[]
				{
					GEnum148.Hidden
				}));
			}
			this.method_11(new GClass1240(this.method_12(1, 4), new GEnum148[]
			{
				GEnum148.Flashlight
			}));
		}
		this.float_0 += 60f;
		this.gclass1405_0.method_11(new GClass1367(GClass1311.smethod_0(GEnum116.ModSelection_Special), 24f, new GStruct84(20f, this.float_0 - 13f), GStruct84.Zero, 0.94f, true, GStruct88.White, true));
		int num = 0;
		if ((this.genum147_0 & (GEnum147)10) > (GEnum147)0)
		{
			if (GClass567.smethod_0() == GEnum149.OsuMania)
			{
				this.method_11(new GClass1240(this.method_12(2, num++), new GEnum148[]
				{
					GEnum148.Key4,
					GEnum148.Key5,
					GEnum148.Key6,
					GEnum148.Key7,
					GEnum148.Key8,
					GEnum148.Key9,
					GEnum148.Key1,
					GEnum148.Key2,
					GEnum148.Key3
				}));
				this.method_11(new GClass1240(this.method_12(2, num++), new GEnum148[]
				{
					GEnum148.KeyCoop
				}));
				this.method_11(new GClass1240(this.method_12(2, num++), new GEnum148[]
				{
					GEnum148.Mirror
				}));
				this.method_11(new GClass1240(this.method_12(2, num++), new GEnum148[]
				{
					GEnum148.Random
				}));
			}
			else
			{
				this.method_11(new GClass1240(this.method_12(2, num++), new GEnum148[]
				{
					GEnum148.Relax
				}));
			}
			if (GClass567.smethod_0() == GEnum149.Osu)
			{
				this.method_11(new GClass1240(this.method_12(2, num++), new GEnum148[]
				{
					GEnum148.Relax2
				}));
				this.method_11(new GClass1240(this.method_12(2, num++), new GEnum148[]
				{
					GEnum148.SpunOut
				}));
			}
		}
		if ((this.genum147_0 & (GEnum147)4) > (GEnum147)0)
		{
			this.method_11(new GClass1240(this.method_12(2, num++), new GEnum148[]
			{
				GEnum148.Autoplay,
				GEnum148.Cinema
			}));
		}
		if ((this.genum147_0 & (GEnum147)4) > (GEnum147)0)
		{
			this.method_11(new GClass1240(this.method_12(2, num++), new GEnum148[]
			{
				GEnum148.ScoreV2
			}));
		}
		this.float_0 += 60f;
		base.method_6(GClass1311.smethod_0(GEnum116.ModSelection_Reset), GStruct88.OrangeRed, delegate(object sender, EventArgs e)
		{
			bool flag2 = GClass1132.smethod_1(GClass942.genum148_0) > GEnum148.None;
			GClass942.smethod_4();
			this.method_16();
			if (flag2)
			{
				GClass942.smethod_2();
			}
		}, false, false, true);
		bool flag;
		if (flag = (GClass1187.genum113_1 == GEnum113.SelectPlay))
		{
			GClass1349 gclass1349_ = base.method_6("Next", GStruct88.YellowGreen, delegate(object sender, EventArgs e)
			{
				this.Close(false);
				GClass1187.smethod_10(new GClass542());
			}, false, true, true);
			base.method_5(gclass1349_);
			this.float_0 -= 50f;
		}
		base.method_6(GClass1311.smethod_0(GEnum116.General_Close), GStruct88.Gray, new EventHandler(this.method_15), true, flag, !flag);
	}

	// Token: 0x170002D6 RID: 726
	// (get) Token: 0x06004138 RID: 16696 RVA: 0x0002EAC1 File Offset: 0x0002CCC1
	private static bool ShowsRateHint
	{
		get
		{
			return !GClass1486.gclass1491_35.method_0() || !GClass1486.gclass1491_36.method_0();
		}
	}

	// Token: 0x06004139 RID: 16697 RVA: 0x001A51B0 File Offset: 0x001A33B0
	private static GClass1367 smethod_0(float float_2)
	{
		return new GClass1367("Right-click HT or DT to change the speed (rate change).", 24f, new GStruct84(2f, float_2 - 50f), new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 2), 0f), 0.92f, true, new GStruct88(byte.MaxValue, 204, 34), true);
	}

	// Token: 0x0600413A RID: 16698 RVA: 0x001A520C File Offset: 0x001A340C
	internal static float smethod_1()
	{
		string text = GClass1311.smethod_0(GEnum116.ModSelection_Title);
		float num = 0f;
		if (!string.IsNullOrEmpty(text))
		{
			GClass1367 gclass = new GClass1367(text, 24f, new GStruct84(2f, 2f), new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 2), 0f), 0.92f, true, GStruct88.White, true);
			num = gclass.GetTextSize().Y + gclass.gstruct84_1.Y + 50f;
		}
		if (!GClass546.ShowsRateHint)
		{
			return num;
		}
		return num + GClass546.smethod_0(num).GetTextSize().Y;
	}

	// Token: 0x0600413B RID: 16699 RVA: 0x001A52AC File Offset: 0x001A34AC
	private void method_11(GClass1240 gclass1240_0)
	{
		gclass1240_0.eventHandler_0 = (EventHandler)Delegate.Combine(gclass1240_0.eventHandler_0, new EventHandler(this.method_14));
		foreach (GEnum148 key in gclass1240_0.list_1)
		{
			this.dictionary_0.Add(key, gclass1240_0);
		}
		this.gclass1405_0.method_13<GClass1360>(gclass1240_0.list_0);
		GEnum148 rateMod = gclass1240_0.list_1[0];
		if (GClass1187.genum113_1 == GEnum113.SelectPlay && rateMod == GEnum148.Relax)
		{
			gclass1240_0.action_0 = delegate()
			{
				this.Close(false);
				GClass1187.smethod_10(new GClass552(this.genum147_0));
			};
			GClass1360 gclass = gclass1240_0.list_0[0];
			gclass.string_0 += "\nRight-click for its settings.";
		}
		if (GClass1187.genum113_1 == GEnum113.SelectPlay && rateMod == GEnum148.Flashlight)
		{
			gclass1240_0.action_0 = delegate()
			{
				this.Close(false);
				GClass1187.smethod_10(new GClass543(this.genum147_0));
			};
			GClass1360 gclass2 = gclass1240_0.list_0[0];
			gclass2.string_0 += "\nRight-click for its settings.";
		}
		if (GClass1187.genum113_1 == GEnum113.SelectPlay && rateMod == GEnum148.Hidden && GClass1116.SelectedPlayMode == GEnum149.Osu)
		{
			gclass1240_0.action_0 = delegate()
			{
				this.Close(false);
				GClass1187.smethod_10(new GClass544(this.genum147_0));
			};
			GClass1360 gclass3 = gclass1240_0.list_0[0];
			gclass3.string_0 += "\nRight-click for its settings.";
		}
		if (GClass1187.genum113_1 == GEnum113.SelectPlay && (rateMod == GEnum148.DoubleTime || rateMod == GEnum148.HalfTime))
		{
			gclass1240_0.action_0 = delegate()
			{
				((rateMod == GEnum148.DoubleTime) ? GClass1486.gclass1491_36 : GClass1486.gclass1491_35).method_1(true);
				this.Close(false);
				GClass1187.smethod_10(new GClass551(rateMod, this.genum147_0));
			};
			GClass1360 gclass4 = gclass1240_0.list_0[0];
			gclass4.string_0 += "\nRight-click to change the speed.";
			GClass1367 gclass5 = new GClass1367(string.Empty, 12f, gclass1240_0.list_0[0].gstruct84_0 + new GStruct84(0f, 34f), 0.95f, true, GStruct88.White);
			gclass5.genum275_0 = GEnum275.Centre;
			this.gclass1405_0.method_11(gclass5);
			this.dictionary_1[rateMod] = gclass5;
		}
	}

	// Token: 0x0600413C RID: 16700 RVA: 0x0002EADE File Offset: 0x0002CCDE
	internal GStruct84 method_12(int int_0, int int_1)
	{
		return new GStruct84((float)(240 + int_1 * 66), this.float_1 + (float)(int_0 * 60));
	}

	// Token: 0x0600413D RID: 16701 RVA: 0x001A54F0 File Offset: 0x001A36F0
	internal bool method_13(GEnum148 genum148_0, bool? nullable_0, bool bool_6)
	{
		GClass1240 gclass = null;
		if (!this.dictionary_0.TryGetValue(genum148_0, out gclass))
		{
			return false;
		}
		if (nullable_0 == null)
		{
			if (gclass.genum148_0 != genum148_0)
			{
				if (gclass.list_1[0] != genum148_0)
				{
					gclass.method_0(true, genum148_0, bool_6);
					return true;
				}
			}
			gclass.method_1(false);
		}
		else
		{
			gclass.method_0(nullable_0.Value, genum148_0, bool_6);
		}
		return true;
	}

	// Token: 0x0600413E RID: 16702 RVA: 0x001A5558 File Offset: 0x001A3758
	private void method_14(object sender, EventArgs e)
	{
		if (this.bool_0 && !this.bool_5)
		{
			GClass1240 gclass = sender as GClass1240;
			if (gclass != null)
			{
				GEnum148 genum148_ = GClass942.genum148_0;
				foreach (GEnum148 genum in gclass.list_1)
				{
					GClass942.genum148_0 &= ~genum;
				}
				GClass942.genum148_0 |= gclass.genum148_0;
				GClass942.smethod_6(gclass.genum148_0);
				this.bool_5 = true;
				this.method_16();
				this.bool_5 = false;
				if (GClass1132.smethod_1(genum148_) != GClass1132.smethod_1(GClass942.genum148_0))
				{
					GClass942.smethod_2();
				}
				return;
			}
		}
	}

	// Token: 0x0600413F RID: 16703 RVA: 0x0002EAFC File Offset: 0x0002CCFC
	internal override void Show()
	{
		base.Show();
	}

	// Token: 0x06004140 RID: 16704 RVA: 0x0002EB04 File Offset: 0x0002CD04
	internal override void OnShown()
	{
		this.bool_5 = true;
		this.method_16();
		this.bool_5 = false;
		base.OnShown();
	}

	// Token: 0x06004141 RID: 16705 RVA: 0x00006E54 File Offset: 0x00005054
	private void method_15(object sender, EventArgs e)
	{
	}

	// Token: 0x06004142 RID: 16706 RVA: 0x001A5624 File Offset: 0x001A3824
	private void method_16()
	{
		GClass942.smethod_6(GEnum148.None);
		long num = 1L;
		while (num <= 1073741824L)
		{
			GEnum148 genum = (GEnum148)num;
			GEnum148 genum2 = genum;
			GEnum148 genum148_ = GClass942.genum148_0;
			GEnum148 genum3 = genum2;
			bool flag;
			if (flag = ((genum148_ & genum3) > GEnum148.None))
			{
				goto IL_5C;
			}
			GClass1240 gclass = null;
			if (!this.dictionary_0.TryGetValue(genum, out gclass) || gclass.genum148_0 == GEnum148.None || flag)
			{
				goto IL_5C;
			}
			genum2 = gclass.genum148_0;
			GEnum148 genum148_2 = GClass942.genum148_0;
			genum3 = genum2;
			if ((genum148_2 & genum3) <= GEnum148.None)
			{
				goto IL_5C;
			}
			IL_6C:
			num *= 2L;
			continue;
			IL_5C:
			this.method_13(genum, new bool?(flag), false);
			goto IL_6C;
		}
		this.method_17();
	}

	// Token: 0x06004143 RID: 16707 RVA: 0x001A56BC File Offset: 0x001A38BC
	private void method_17()
	{
		foreach (KeyValuePair<GEnum148, GClass1367> keyValuePair in this.dictionary_1)
		{
			GClass1123 gclass = GClass1124.smethod_15(GClass942.genum148_0);
			bool flag = gclass != null && GClass1124.smethod_0(GClass942.genum148_0) == (keyValuePair.Key == GEnum148.DoubleTime);
			keyValuePair.Value.SetText((!flag || !GClass1124.smethod_10(keyValuePair.Key)) ? string.Empty : gclass.method_0());
		}
		double num = GClass942.smethod_7();
		this.gclass1367_0.SetText(string.Format("Score Multiplier: {0:0.00}x", num));
		if (num > 1.0)
		{
			this.gclass1367_0.method_38(GStruct88.GreenYellow, 400, false, (GEnum264)0);
			return;
		}
		if (num < 1.0)
		{
			this.gclass1367_0.method_38(GStruct88.OrangeRed, 400, false, (GEnum264)0);
			return;
		}
		this.gclass1367_0.method_38(GStruct88.White, 400, false, (GEnum264)0);
	}

	// Token: 0x06004144 RID: 16708 RVA: 0x0002EB20 File Offset: 0x0002CD20
	public override void Update()
	{
		base.Update();
		if (GClass1187.genum113_1 == GEnum113.Play)
		{
			this.Close(true);
		}
	}

	// Token: 0x06004145 RID: 16709 RVA: 0x001A57E4 File Offset: 0x001A39E4
	internal static GEnum148 smethod_2(GEnum104 genum104_0)
	{
		switch (GClass1338.smethod_8(genum104_0, GEnum190.ModSelect))
		{
		case GEnum189.Easy:
			return GEnum148.Easy;
		case GEnum189.NoFail:
			return GEnum148.NoFail;
		case GEnum189.HalfTime:
			return GEnum148.HalfTime;
		case GEnum189.HardRock:
			return GEnum148.HardRock;
		case GEnum189.SuddenDeath:
			if (GClass1595.bool_2)
			{
				return GEnum148.Perfect;
			}
			return GEnum148.SuddenDeath;
		case GEnum189.DoubleTime:
			if (GClass1595.bool_2)
			{
				return GEnum148.Nightcore;
			}
			return GEnum148.DoubleTime;
		case GEnum189.Hidden:
			if (!GClass1595.bool_2 && GClass567.smethod_0() == GEnum149.OsuMania)
			{
				return GEnum148.FadeIn;
			}
			return GEnum148.Hidden;
		case GEnum189.Flashlight:
			return GEnum148.Flashlight;
		case GEnum189.Relax:
			if (GClass567.smethod_0() == GEnum149.OsuMania)
			{
				return GEnum148.Key4;
			}
			return GEnum148.Relax;
		case GEnum189.Autopilot:
			if (GClass567.smethod_0() == GEnum149.OsuMania)
			{
				return GEnum148.Random;
			}
			return GEnum148.Relax2;
		case GEnum189.SpunOut:
			return GEnum148.SpunOut;
		case GEnum189.Auto:
			if (GClass1595.bool_2)
			{
				return GEnum148.Cinema;
			}
			return GEnum148.Autoplay;
		case GEnum189.ScoreV2:
			return GEnum148.ScoreV2;
		default:
			return GEnum148.None;
		}
	}

	// Token: 0x06004146 RID: 16710 RVA: 0x001A58C8 File Offset: 0x001A3AC8
	internal override bool OnKeyDown(GEnum104 genum104_0)
	{
		if (GClass1124.smethod_20(genum104_0))
		{
			this.method_16();
			return true;
		}
		GEnum148 genum = GClass546.smethod_2(genum104_0);
		if (genum != GEnum148.None)
		{
			this.method_13(genum, null, true);
			return true;
		}
		if (GClass567.smethod_0() == GEnum149.OsuMania)
		{
			switch (genum104_0)
			{
			case GEnum104.D0:
				if ((GClass942.genum148_0 | GEnum148.KeyMod) != GEnum148.None)
				{
					this.method_13(GEnum148.Key4, new bool?(false), true);
				}
				return true;
			case GEnum104.D3:
				genum = GEnum148.Key3;
				break;
			case GEnum104.D4:
				genum = GEnum148.Key4;
				break;
			case GEnum104.D5:
				genum = GEnum148.Key5;
				break;
			case GEnum104.D6:
				genum = GEnum148.Key6;
				break;
			case GEnum104.D7:
				genum = GEnum148.Key7;
				break;
			case GEnum104.D8:
				genum = GEnum148.Key8;
				break;
			case GEnum104.D9:
				genum = GEnum148.Key9;
				break;
			}
			if (genum != GEnum148.None)
			{
				GEnum148 genum2 = genum;
				GEnum148 genum148_ = GClass942.genum148_0;
				GEnum148 genum3 = genum2;
				if ((genum148_ & genum3) <= GEnum148.None)
				{
					this.method_13(genum, new bool?(true), true);
				}
				return true;
			}
		}
		if (genum104_0 == GEnum104.F1)
		{
			this.Close(false);
			return true;
		}
		return base.OnKeyDown(genum104_0);
	}

	// Token: 0x06004147 RID: 16711 RVA: 0x0002EB37 File Offset: 0x0002CD37
	internal override void Close(bool bool_6 = false)
	{
		base.Close(bool_6);
	}

	// Token: 0x04002FB0 RID: 12208
	private float float_1;

	// Token: 0x04002FB1 RID: 12209
	private GClass1367 gclass1367_0;

	// Token: 0x04002FB2 RID: 12210
	private readonly GEnum147 genum147_0;

	// Token: 0x04002FB3 RID: 12211
	private Dictionary<GEnum148, GClass1240> dictionary_0 = new Dictionary<GEnum148, GClass1240>();

	// Token: 0x04002FB4 RID: 12212
	private bool bool_5;

	// Token: 0x04002FB5 RID: 12213
	private readonly Dictionary<GEnum148, GClass1367> dictionary_1 = new Dictionary<GEnum148, GClass1367>();
}
