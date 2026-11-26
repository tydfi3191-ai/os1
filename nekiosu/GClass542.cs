using System;
using System.Collections.Generic;

// Token: 0x020008E3 RID: 2275
public sealed class GClass542 : GClass539
{
	// Token: 0x060040F2 RID: 16626 RVA: 0x001A3488 File Offset: 0x001A1688
	public GClass542() : base("Extra Mods", true)
	{
		this.float_0 = Math.Max(this.float_0, GClass546.smethod_1());
		GClass1367 gclass1357_ = new GClass1367("Click a mod to turn it on or change its settings.", 14f, new GStruct84(0f, this.float_0 - 20f), GStruct84.Zero, 0.94f, true, GStruct88.LightGray, true)
		{
			genum196_0 = (GEnum196)7,
			genum275_0 = GEnum275.Centre
		};
		this.gclass1405_0.method_11(gclass1357_);
		this.float_0 += new GClass1367(string.Empty, 30f, GStruct84.Zero, GStruct84.Zero, 0.94f, true, GStruct88.White, true).GetTextSize().Y + 35f;
		float float_ = this.float_0 + 180f;
		this.gclass1405_0.method_11(new GClass1367("Conversion", 24f, new GStruct84(20f, this.float_0 - 13f), GStruct84.Zero, 0.94f, true, new GStruct88(178, 132, byte.MaxValue), true));
		GStruct84 gstruct84_ = new GStruct84(240f, this.float_0);
		this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("selection-mod-difficultyadjust", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_, 0.94f, true, GStruct88.White, null);
		this.gclass1360_1.string_0 = "Difficulty Adjust: override a beatmap's difficulty settings.";
		this.gclass1360_1.bool_1 = true;
		this.gclass1360_1.method_34(delegate(object sender, EventArgs e)
		{
			GClass1519.smethod_19(null, "click-short", 1f, false);
		});
		this.gclass1360_1.method_2(new EventHandler(this.method_11));
		this.gclass1405_0.method_11(this.gclass1360_1);
		this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("lighting", (GEnum199)1, null), GEnum275.Centre, gstruct84_, 0.99f, true, GStruct88.SkyBlue);
		this.gclass1360_2.float_3 = 0f;
		this.gclass1360_2.bool_7 = true;
		this.gclass1405_0.method_11(this.gclass1360_2);
		this.gclass1367_0 = new GClass1367(string.Empty, 14f, new GStruct84(219f, this.float_0 + 38f), 0.94f, true, GStruct88.White);
		this.gclass1367_0.genum275_0 = GEnum275.CentreLeft;
		this.gclass1405_0.method_11(this.gclass1367_0);
		if (GClass1120.smethod_1(GClass1116.SelectedPlayMode))
		{
			GStruct84 gstruct84_2 = new GStruct84(306f, this.float_0);
			this.gclass1360_3 = new GClass1360(GClass1422.smethod_1("selection-mod-nonotelock", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_2, 0.94f, true, GStruct88.White, null);
			this.gclass1360_3.string_0 = "No Notelock: osu!lazer's lenient note lock.";
			this.gclass1360_3.bool_1 = true;
			this.gclass1360_3.method_34(delegate(object sender, EventArgs e)
			{
				GClass1519.smethod_19(null, "click-short", 1f, false);
			});
			this.gclass1360_3.method_2(delegate(object sender, EventArgs e)
			{
				GClass1120.smethod_0(!GClass1120.Enabled);
				this.Refresh(true, GClass1120.Enabled);
			});
			this.gclass1405_0.method_11(this.gclass1360_3);
			this.gclass1360_4 = new GClass1360(GClass1422.smethod_1("lighting", (GEnum199)1, null), GEnum275.Centre, gstruct84_2, 0.99f, true, GStruct88.SkyBlue);
			this.gclass1360_4.float_3 = 0f;
			this.gclass1360_4.bool_7 = true;
			this.gclass1405_0.method_11(this.gclass1360_4);
		}
		GEnum149 selectedPlayMode = GClass1116.SelectedPlayMode;
		this.bool_6 = (selectedPlayMode == GEnum149.Taiko);
		if (GClass1116.smethod_4(selectedPlayMode))
		{
			List<GClass542.Enum16> list = new List<GClass542.Enum16>();
			if (GClass1116.smethod_5(selectedPlayMode))
			{
				list.Add(GClass542.Enum16.Mirror);
			}
			if (GClass1116.smethod_6(selectedPlayMode))
			{
				list.Add(GClass542.Enum16.Random);
			}
			if (GClass1116.smethod_7(selectedPlayMode))
			{
				list.Add(GClass542.Enum16.Alternate);
				list.Add(GClass542.Enum16.SingleTap);
			}
			this.enum16_0 = list.ToArray();
			this.gclass1360_9 = new GClass1360[this.enum16_0.Length];
			this.gclass1360_10 = new GClass1360[this.enum16_0.Length];
			int num = (this.gclass1360_3 != null) ? 2 : 1;
			for (int i = 0; i < this.enum16_0.Length; i++)
			{
				string string_;
				string string_2;
				EventHandler eventHandler_;
				switch (this.enum16_0[i])
				{
				case GClass542.Enum16.Mirror:
					string_ = "selection-mod-mirror";
					string_2 = ((selectedPlayMode == GEnum149.Taiko) ? "Mirror: dons become kats, kats become dons. Cannot be combined with Random." : ((selectedPlayMode == GEnum149.CatchTheBeat) ? "Mirror: fruits are flipped horizontally." : "Mirror: flip objects on the chosen axes. Cannot be combined with Hard Rock."));
					eventHandler_ = new EventHandler(this.method_12);
					break;
				case GClass542.Enum16.Random:
					string_ = "selection-mod-random";
					string_2 = ((selectedPlayMode == GEnum149.Taiko) ? "Random: shuffle around the colours! Cannot be combined with Mirror." : ((selectedPlayMode == GEnum149.CatchTheBeat) ? "Random: every jump keeps its size but may switch direction." : "Random: it never gets boring! Every object is moved to a new place.\nCannot be combined with Target Practice."));
					eventHandler_ = new EventHandler(this.method_13);
					break;
				case GClass542.Enum16.Alternate:
					string_ = "selection-mod-alternate";
					string_2 = "Alternate: don't use the same button twice in a row!\nCannot be combined with Single Tap, Auto, Relax or Cinema.";
					eventHandler_ = new EventHandler(this.method_20);
					break;
				default:
					string_ = "selection-mod-singletap";
					string_2 = "Single Tap: you must only use one button!\nCannot be combined with Alternate, Auto, Relax or Cinema.";
					eventHandler_ = new EventHandler(this.method_21);
					break;
				}
				GStruct84 gstruct84_3 = new GStruct84(240f + 66f * (float)(i + num), this.float_0);
				this.gclass1360_9[i] = new GClass1360(GClass1422.smethod_1(string_, (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_3, 0.94f, true, GStruct88.White, null);
				this.gclass1360_9[i].string_0 = string_2;
				this.gclass1360_9[i].bool_1 = true;
				this.gclass1360_9[i].method_34(delegate(object sender, EventArgs e)
				{
					GClass1519.smethod_19(null, "click-short", 1f, false);
				});
				this.gclass1360_9[i].method_2(eventHandler_);
				this.gclass1405_0.method_11(this.gclass1360_9[i]);
				this.gclass1360_10[i] = new GClass1360(GClass1422.smethod_1("lighting", (GEnum199)1, null), GEnum275.Centre, gstruct84_3, 0.99f, true, GStruct88.SkyBlue);
				this.gclass1360_10[i].float_3 = 0f;
				this.gclass1360_10[i].bool_7 = true;
				this.gclass1405_0.method_11(this.gclass1360_10[i]);
			}
		}
		float num2 = this.float_0 + 120f;
		this.gclass1405_0.method_11(new GClass1367("Other", 24f, new GStruct84(20f, num2 - 13f), GStruct84.Zero, 0.94f, true, new GStruct88(byte.MaxValue, 102, 170), true));
		GStruct84 gstruct84_4 = new GStruct84(240f, num2);
		this.gclass1360_5 = new GClass1360(GClass1422.smethod_1("selection-mod-practice", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_4, 0.94f, true, GStruct88.White, null);
		this.gclass1360_5.string_0 = "Practice: jump anywhere in the beatmap.";
		this.gclass1360_5.bool_1 = true;
		this.gclass1360_5.method_34(delegate(object sender, EventArgs e)
		{
			GClass1519.smethod_19(null, "click-short", 1f, false);
		});
		this.gclass1360_5.method_2(delegate(object sender, EventArgs e)
		{
			this.method_19(GClass1340.smethod_3() == GEnum103.Pressed);
		});
		this.gclass1405_0.method_11(this.gclass1360_5);
		this.gclass1360_6 = new GClass1360(GClass1422.smethod_1("lighting", (GEnum199)1, null), GEnum275.Centre, gstruct84_4, 0.99f, true, GStruct88.SkyBlue);
		this.gclass1360_6.float_3 = 0f;
		this.gclass1360_6.bool_7 = true;
		this.gclass1405_0.method_11(this.gclass1360_6);
		GStruct84 gstruct84_5 = new GStruct84(306f, num2);
		this.gclass1360_7 = new GClass1360(GClass1422.smethod_1("selection-mod-pitch", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_5, 0.94f, true, GStruct88.White, null);
		this.gclass1360_7.string_0 = "Pitch: change the music's pitch.";
		this.gclass1360_7.bool_1 = true;
		this.gclass1360_7.method_34(delegate(object sender, EventArgs e)
		{
			GClass1519.smethod_19(null, "click-short", 1f, false);
		});
		this.gclass1360_7.method_2(delegate(object sender, EventArgs e)
		{
			this.method_18(GClass1340.smethod_3() == GEnum103.Pressed);
		});
		this.gclass1405_0.method_11(this.gclass1360_7);
		this.gclass1360_8 = new GClass1360(GClass1422.smethod_1("lighting", (GEnum199)1, null), GEnum275.Centre, gstruct84_5, 0.99f, true, GStruct88.SkyBlue);
		this.gclass1360_8.float_3 = 0f;
		this.gclass1360_8.bool_7 = true;
		this.gclass1405_0.method_11(this.gclass1360_8);
		if (this.bool_6 && GClass1116.MirrorEnabled && GClass1116.RandomEnabled)
		{
			GClass1116.smethod_9(false, GClass1116.SelectedMirrorAxes);
		}
		this.float_0 = float_;
		base.method_6("Reset all extra mods", GStruct88.OrangeRed, delegate(object sender, EventArgs e)
		{
			GClass1120.smethod_0(false);
			GClass1116.Reset();
			GClass1117.smethod_5(false);
			GClass1122.smethod_0(false);
			GClass1121.smethod_0(false);
			this.Refresh(true, false);
		}, false, false, true);
		GClass1349 gclass1349_ = base.method_6("Previous", GStruct88.YellowGreen, delegate(object sender, EventArgs e)
		{
			this.Close(false);
			GClass565.smethod_7();
		}, false, true, true);
		base.method_5(gclass1349_);
		this.float_0 -= 50f;
		base.method_6("Close", GStruct88.Gray, null, true, true, false);
	}

	// Token: 0x060040F3 RID: 16627 RVA: 0x0002E6E4 File Offset: 0x0002C8E4
	internal override void OnShown()
	{
		this.Refresh(false, true);
		base.OnShown();
	}

	// Token: 0x060040F4 RID: 16628 RVA: 0x0002E6F4 File Offset: 0x0002C8F4
	private void method_11(object sender, EventArgs e)
	{
		this.method_14(GClass1340.smethod_3() == GEnum103.Pressed);
	}

	// Token: 0x060040F5 RID: 16629 RVA: 0x0002E704 File Offset: 0x0002C904
	private void method_12(object sender, EventArgs e)
	{
		this.method_15(GClass1340.smethod_3() == GEnum103.Pressed);
	}

	// Token: 0x060040F6 RID: 16630 RVA: 0x0002E714 File Offset: 0x0002C914
	private void method_13(object sender, EventArgs e)
	{
		this.method_16(GClass1340.smethod_3() == GEnum103.Pressed);
	}

	// Token: 0x060040F7 RID: 16631 RVA: 0x0002E724 File Offset: 0x0002C924
	private void method_14(bool bool_7)
	{
		if (bool_7)
		{
			GClass1117.smethod_5(!GClass1117.Enabled);
			this.Refresh(true, GClass1117.Enabled);
			return;
		}
		this.method_17(new GClass541());
	}

	// Token: 0x060040F8 RID: 16632 RVA: 0x0002E74E File Offset: 0x0002C94E
	private void method_15(bool bool_7)
	{
		if (!bool_7 && GClass1116.smethod_8(GClass1116.SelectedPlayMode))
		{
			this.method_17(new GClass545());
			return;
		}
		GClass1116.smethod_9(!GClass1116.MirrorEnabled, GClass1116.SelectedMirrorAxes);
		this.Refresh(true, GClass1116.MirrorEnabled);
	}

	// Token: 0x060040F9 RID: 16633 RVA: 0x0002E789 File Offset: 0x0002C989
	private void method_16(bool bool_7)
	{
		if (bool_7)
		{
			GClass1116.smethod_1(!GClass1116.RandomEnabled, GClass1116.SelectedRandomSeed, GClass1116.SelectedAngleSharpness);
			this.Refresh(true, GClass1116.RandomEnabled);
			return;
		}
		this.method_17(new GClass550());
	}

	// Token: 0x060040FA RID: 16634 RVA: 0x001A3D68 File Offset: 0x001A1F68
	private void method_17(GClass539 gclass539_0)
	{
		GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
		this.bool_5 = true;
		this.Close(false);
		GClass1187.smethod_10(gclass539_0);
	}

	// Token: 0x060040FB RID: 16635 RVA: 0x0002E7BD File Offset: 0x0002C9BD
	private void method_18(bool bool_7)
	{
		if (bool_7)
		{
			GClass1121.smethod_0(!GClass1121.Enabled);
			this.Refresh(true, GClass1121.Enabled);
			return;
		}
		this.method_17(new GClass547());
	}

	// Token: 0x060040FC RID: 16636 RVA: 0x0002E7E7 File Offset: 0x0002C9E7
	private void method_19(bool bool_7)
	{
		if (bool_7)
		{
			GClass1122.smethod_0(!GClass1122.Enabled);
			this.Refresh(true, GClass1122.Enabled);
			return;
		}
		this.method_17(new GClass548());
	}

	// Token: 0x060040FD RID: 16637 RVA: 0x0002E811 File Offset: 0x0002CA11
	private void method_20(object sender, EventArgs e)
	{
		this.method_22(GEnum169.Alternate);
	}

	// Token: 0x060040FE RID: 16638 RVA: 0x0002E81A File Offset: 0x0002CA1A
	private void method_21(object sender, EventArgs e)
	{
		this.method_22(GEnum169.SingleTap);
	}

	// Token: 0x060040FF RID: 16639 RVA: 0x001A3DA4 File Offset: 0x001A1FA4
	private void method_22(GEnum169 genum169_0)
	{
		bool bool_;
		GClass1116.smethod_10((bool_ = (GClass1116.SelectedInput != genum169_0)) ? genum169_0 : GEnum169.None);
		this.Refresh(true, bool_);
	}

	// Token: 0x06004100 RID: 16640 RVA: 0x0002E823 File Offset: 0x0002CA23
	private static bool smethod_0(GClass542.Enum16 enum16_1)
	{
		switch (enum16_1)
		{
		case GClass542.Enum16.Mirror:
			return GClass1116.MirrorEnabled;
		case GClass542.Enum16.Random:
			return GClass1116.RandomEnabled;
		case GClass542.Enum16.Alternate:
			return GClass1116.SelectedInput == GEnum169.Alternate;
		default:
			return GClass1116.SelectedInput == GEnum169.SingleTap;
		}
	}

	// Token: 0x06004101 RID: 16641 RVA: 0x0002E854 File Offset: 0x0002CA54
	private bool method_23(GClass542.Enum16 enum16_1)
	{
		return this.enum16_0 != null && Array.IndexOf<GClass542.Enum16>(this.enum16_0, enum16_1) >= 0;
	}

	// Token: 0x06004102 RID: 16642 RVA: 0x001A3DD4 File Offset: 0x001A1FD4
	private void Refresh(bool bool_7, bool bool_8 = true)
	{
		if (this.gclass1360_9 != null)
		{
			for (int i = 0; i < this.gclass1360_9.Length; i++)
			{
				bool flag = GClass542.smethod_0(this.enum16_0[i]);
				this.gclass1360_9[i].method_24(flag ? 1.2f : 1f, 400, (GEnum264)25);
				this.gclass1360_9[i].method_25(flag ? 0.1f : 0f, 400, (GEnum264)25);
				this.gclass1360_10[i].method_23(flag ? 0.2f : 0f, 100, (GEnum264)0);
			}
		}
		bool enabled = GClass1117.Enabled;
		this.gclass1360_1.method_24(enabled ? 1.2f : 1f, 400, (GEnum264)25);
		this.gclass1360_1.method_25(enabled ? 0.1f : 0f, 400, (GEnum264)25);
		this.gclass1360_2.method_23(enabled ? 0.2f : 0f, 100, (GEnum264)0);
		string text = GClass1117.smethod_22(GClass1116.SelectedPlayMode);
		this.gclass1367_0.SetText((!enabled || text.Length <= 0) ? string.Empty : ("Difficulty Adjust: " + text));
		if (this.gclass1360_3 != null)
		{
			bool enabled2 = GClass1120.Enabled;
			this.gclass1360_3.method_24(enabled2 ? 1.2f : 1f, 400, (GEnum264)25);
			this.gclass1360_3.method_25(enabled2 ? 0.1f : 0f, 400, (GEnum264)25);
			this.gclass1360_4.method_23(enabled2 ? 0.2f : 0f, 100, (GEnum264)0);
		}
		bool enabled3 = GClass1122.Enabled;
		this.gclass1360_5.method_24(enabled3 ? 1.2f : 1f, 400, (GEnum264)25);
		this.gclass1360_5.method_25(enabled3 ? 0.1f : 0f, 400, (GEnum264)25);
		this.gclass1360_6.method_23(enabled3 ? 0.2f : 0f, 100, (GEnum264)0);
		bool enabled4 = GClass1121.Enabled;
		this.gclass1360_7.method_24(enabled4 ? 1.2f : 1f, 400, (GEnum264)25);
		this.gclass1360_7.method_25(enabled4 ? 0.1f : 0f, 400, (GEnum264)25);
		this.gclass1360_8.method_23(enabled4 ? 0.2f : 0f, 100, (GEnum264)0);
		if (bool_7)
		{
			GClass1519.smethod_19(null, bool_8 ? "check-on" : "check-off", 1f, false);
		}
	}

	// Token: 0x06004103 RID: 16643 RVA: 0x001A4084 File Offset: 0x001A2284
	private bool method_24(GEnum189 genum189_0)
	{
		switch (genum189_0)
		{
		case GEnum189.ExtraDifficultyAdjust:
			this.method_14(GClass1117.Enabled);
			return true;
		case GEnum189.ExtraNoNotelock:
			if (this.gclass1360_3 == null)
			{
				return false;
			}
			GClass1120.smethod_0(!GClass1120.Enabled);
			this.Refresh(true, GClass1120.Enabled);
			return true;
		case GEnum189.ExtraMirror:
			if (!this.method_23(GClass542.Enum16.Mirror))
			{
				return false;
			}
			this.method_15(GClass1116.MirrorEnabled);
			return true;
		case GEnum189.ExtraRandom:
			if (!this.method_23(GClass542.Enum16.Random))
			{
				return false;
			}
			this.method_16(GClass1116.RandomEnabled);
			return true;
		case GEnum189.ExtraAlternate:
			if (!this.method_23(GClass542.Enum16.Alternate))
			{
				return false;
			}
			this.method_22(GEnum169.Alternate);
			return true;
		case GEnum189.ExtraSingleTap:
			if (!this.method_23(GClass542.Enum16.SingleTap))
			{
				return false;
			}
			this.method_22(GEnum169.SingleTap);
			return true;
		case GEnum189.ExtraPractice:
			this.method_19(GClass1122.Enabled);
			return true;
		case GEnum189.ExtraPitch:
			this.method_18(GClass1121.Enabled);
			return true;
		default:
			return false;
		}
	}

	// Token: 0x06004104 RID: 16644 RVA: 0x0002E872 File Offset: 0x0002CA72
	internal override bool OnKeyDown(GEnum104 genum104_0)
	{
		if (genum104_0 == GEnum104.F4)
		{
			this.Close(false);
			return true;
		}
		return this.method_24(GClass1338.smethod_8(genum104_0, GEnum190.ExtraMods)) || base.OnKeyDown(genum104_0);
	}

	// Token: 0x06004105 RID: 16645 RVA: 0x0002E89A File Offset: 0x0002CA9A
	public override void Update()
	{
		base.Update();
		if (GClass1187.genum113_1 == GEnum113.Play && !this.bool_5)
		{
			this.Close(true);
		}
	}

	// Token: 0x04002F7D RID: 12157
	private readonly GClass1360 gclass1360_1;

	// Token: 0x04002F7E RID: 12158
	private readonly GClass1360 gclass1360_2;

	// Token: 0x04002F7F RID: 12159
	private readonly GClass1367 gclass1367_0;

	// Token: 0x04002F80 RID: 12160
	private readonly GClass1360 gclass1360_3;

	// Token: 0x04002F81 RID: 12161
	private readonly GClass1360 gclass1360_4;

	// Token: 0x04002F82 RID: 12162
	private readonly GClass1360 gclass1360_5;

	// Token: 0x04002F83 RID: 12163
	private readonly GClass1360 gclass1360_6;

	// Token: 0x04002F84 RID: 12164
	private readonly GClass1360 gclass1360_7;

	// Token: 0x04002F85 RID: 12165
	private readonly GClass1360 gclass1360_8;

	// Token: 0x04002F86 RID: 12166
	private bool bool_5;

	// Token: 0x04002F87 RID: 12167
	private GClass542.Enum16[] enum16_0;

	// Token: 0x04002F88 RID: 12168
	private GClass1360[] gclass1360_9;

	// Token: 0x04002F89 RID: 12169
	private GClass1360[] gclass1360_10;

	// Token: 0x04002F8A RID: 12170
	private readonly bool bool_6;

	// Token: 0x020008E4 RID: 2276
	private enum Enum16
	{
		// Token: 0x04002F8C RID: 12172
		Mirror,
		// Token: 0x04002F8D RID: 12173
		Random,
		// Token: 0x04002F8E RID: 12174
		Alternate,
		// Token: 0x04002F8F RID: 12175
		SingleTap
	}
}
