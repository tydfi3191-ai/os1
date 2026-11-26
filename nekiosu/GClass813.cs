using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

// Token: 0x020005CB RID: 1483
public sealed class GClass813 : GClass807
{
	// Token: 0x06002DCC RID: 11724 RVA: 0x00022C1E File Offset: 0x00020E1E
	internal GClass813(GClass572 gclass572_1) : base(gclass572_1)
	{
		this.gclass1405_1 = new GClass1405();
		this.list_0 = new List<GClass1539>();
	}

	// Token: 0x06002DCD RID: 11725 RVA: 0x000209CD File Offset: 0x0001EBCD
	internal override bool IsInputEnabled()
	{
		return base.IsInputEnabled();
	}

	// Token: 0x06002DCE RID: 11726 RVA: 0x00022C4F File Offset: 0x00020E4F
	internal override void SetInputEnabled(bool bool_9)
	{
		base.SetInputEnabled(bool_9);
		this.gclass1405_1.bool_6 = bool_9;
		if (this.gclass579_0 != null)
		{
			this.gclass579_0.method_0(bool_9);
		}
	}

	// Token: 0x06002DCF RID: 11727 RVA: 0x0011EED4 File Offset: 0x0011D0D4
	internal override void CopySelection()
	{
		this.list_0.Clear();
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < GClass1519.smethod_80().Count; i++)
		{
			GClass1539 gclass = GClass1519.smethod_80()[i];
			if (gclass.method_0())
			{
				stringBuilder.AppendFormat("{2}. Offset: {0:#,0}ms\tBPM: {1:#.00#}\n", gclass.double_1, gclass.method_7(), i + 1);
			}
			else
			{
				stringBuilder.AppendFormat("{2}. Offset: {0:#,0}ms\tBPM: Inherited ({1}x)\n", gclass.double_1, Math.Round(-100.0 / gclass.double_0, 1), i + 1);
			}
		}
		try
		{
			Clipboard.SetText(stringBuilder.ToString());
		}
		catch (Exception)
		{
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.General_Editor_ClipboardNotAvailable));
		}
	}

	// Token: 0x06002DD0 RID: 11728 RVA: 0x0011EFB4 File Offset: 0x0011D1B4
	internal override void Paste()
	{
		if (this.list_0 != null && this.list_0.Count != 0)
		{
			this.gclass902_0.bool_7 = false;
			double num = this.list_0[0].double_1;
			foreach (GClass1539 gclass in this.list_0)
			{
				GClass1539 gclass2 = (GClass1539)gclass.Clone();
				gclass2.double_1 = (double)GClass1519.int_4 + (gclass.double_1 - num);
				this.method_17(gclass.method_0(), gclass2);
			}
			this.gclass902_0.bool_7 = true;
			this.gclass902_0.method_19(false, false);
			return;
		}
	}

	// Token: 0x06002DD1 RID: 11729 RVA: 0x0011F084 File Offset: 0x0011D284
	protected override void CreateInterface()
	{
		this.gclass579_0 = new GClass579(GClass1187.gclass1187_0, this.gclass572_0);
		this.gclass578_0 = this.gclass579_0.gclass578_0;
		this.gclass1405_1.method_11(new GClass1360(GClass1422.smethod_1("editor-timing-window-bg", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(120f, 85f), 0f, true, GStruct88.White, GEnum134.Timing));
		int num = 120;
		int num2 = 30;
		this.gclass1405_1.method_11(new GClass1360(GClass1422.smethod_1("editor-beat-selector-back", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(258f, 120f), 0.2f, true, GStruct88.White, GEnum134.Timing));
		GClass1360 gclass = new GClass1360(GClass1422.smethod_1("editor-beat-selector-buttonleft", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(270f, 130f), 0.9f, true, GStruct88.White, GEnum134.Timing);
		gclass.bool_1 = true;
		gclass.gclass1413_1 = new GClass1413(GStruct88.White, GStruct88.Orange, 0, 140);
		gclass.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.2f, 1f, 0, 200, (GEnum264)0);
		gclass.string_0 = string.Concat(new string[]
		{
			GClass1311.smethod_0(GEnum116.Editor_Timing_DecreaseBPM),
			"\n",
			GClass1311.smethod_0(GEnum116.EditorModeTiming_HoldShiftForLargerChanges),
			"\n",
			GClass1311.smethod_0(GEnum116.EditorModeTiming_HoldCtrlForSmallerChanges)
		});
		gclass.method_2(new EventHandler(this.method_6));
		this.gclass1405_1.method_11(gclass);
		gclass = new GClass1360(GClass1422.smethod_1("editor-beat-selector-buttonright", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(382f, 130f), 0.9f, true, GStruct88.White, GEnum134.Timing);
		gclass.bool_1 = true;
		gclass.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.2f, 1f, 0, 200, (GEnum264)0);
		gclass.gclass1413_1 = new GClass1413(GStruct88.White, GStruct88.Orange, 0, 140);
		gclass.string_0 = string.Concat(new string[]
		{
			GClass1311.smethod_0(GEnum116.Editor_Timing_IncreaseBPM),
			"\n",
			GClass1311.smethod_0(GEnum116.EditorModeTiming_HoldShiftForLargerChanges),
			"\n",
			GClass1311.smethod_0(GEnum116.EditorModeTiming_HoldCtrlForSmallerChanges)
		});
		gclass.method_2(new EventHandler(this.method_7));
		this.gclass1405_1.method_11(gclass);
		this.gclass1367_0 = new GClass1367(string.Empty, 14f, new GStruct84(324f, 130f), 0.9f, true, GStruct88.White);
		this.gclass1367_0.object_0 = GEnum134.Timing;
		this.gclass1367_0.genum275_0 = GEnum275.Centre;
		this.gclass1367_0.bool_1 = true;
		this.gclass1367_0.gclass1413_1 = new GClass1413(GStruct88.White, GStruct88.YellowGreen, 0, 200);
		this.gclass1367_0.method_2(new EventHandler(this.method_29));
		this.gclass1367_0.string_0 = GClass1311.smethod_0(GEnum116.EditorModeTiming_ClickToFineTuneTooltip);
		this.gclass1405_1.method_11(this.gclass1367_0);
		GClass1367 gclass2 = new GClass1367("BPM:", 14f, new GStruct84(155f, 123f), 0.9f, true, GStruct88.White);
		gclass2.genum270_0 = (GEnum270)3;
		gclass2.gstruct84_9 = new GStruct84(100f, 20f);
		gclass2.object_0 = GEnum134.Timing;
		this.gclass1405_1.method_11(gclass2);
		num = 150;
		this.gclass1367_5 = new GClass1367(GClass1311.smethod_0(GEnum116.EditorModeTiming_TimingMenuNote), 14f, new GStruct84(145f, 150f), 0.9f, true, GStruct88.White);
		this.gclass1367_5.object_0 = GEnum134.Timing;
		this.gclass1405_1.method_11(this.gclass1367_5);
		num = 186;
		this.gclass1405_1.method_11(new GClass1360(GClass1422.smethod_1("editor-beat-selector-back", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(258f, 186f), 0.2f, true, GStruct88.White, GEnum134.Timing));
		gclass = new GClass1360(GClass1422.smethod_1("editor-beat-selector-buttonleft", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(270f, 196f), 0.9f, true, GStruct88.White, GEnum134.Timing);
		gclass.bool_1 = true;
		gclass.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.2f, 1f, 0, 200, (GEnum264)0);
		gclass.method_2(delegate(object sender, EventArgs e)
		{
			if (!this.bool_2 && GClass1519.smethod_74())
			{
				this.bool_2 = true;
				this.gclass1539_0 = GClass1519.smethod_80()[GClass1519.int_18];
				this.gclass902_0.method_17((GEnum142)1, (GEnum141)0, this.gclass1539_0);
			}
			this.method_11();
			this.gclass1405_1.method_26();
		});
		gclass.gclass1413_1 = new GClass1413(GStruct88.White, GStruct88.Orange, 0, 140);
		gclass.string_0 = string.Concat(new string[]
		{
			GClass1311.smethod_0(GEnum116.General_DecreaseOffset),
			"\n",
			GClass1311.smethod_0(GEnum116.EditorModeTiming_HoldShiftForLargerChanges),
			"\n",
			GClass1311.smethod_0(GEnum116.EditorModeTiming_HoldCtrlForSmallerChanges)
		});
		this.gclass1405_1.method_11(gclass);
		gclass = new GClass1360(GClass1422.smethod_1("editor-beat-selector-buttonright", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(382f, 196f), 0.9f, true, GStruct88.White, GEnum134.Timing);
		gclass.bool_1 = true;
		gclass.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.2f, 1f, 0, 200, (GEnum264)0);
		gclass.gclass1413_1 = new GClass1413(GStruct88.White, GStruct88.Orange, 0, 140);
		gclass.string_0 = string.Concat(new string[]
		{
			GClass1311.smethod_0(GEnum116.General_IncreaseOffset),
			"\n",
			GClass1311.smethod_0(GEnum116.EditorModeTiming_HoldShiftForLargerChanges),
			"\n",
			GClass1311.smethod_0(GEnum116.EditorModeTiming_HoldCtrlForSmallerChanges)
		});
		gclass.method_2(new EventHandler(this.method_5));
		this.gclass1405_1.method_11(gclass);
		this.gclass1367_2 = new GClass1367(string.Empty, 14f, new GStruct84(324f, 196f), 0.9f, true, GStruct88.White);
		this.gclass1367_2.object_0 = GEnum134.Timing;
		this.gclass1367_2.genum275_0 = GEnum275.Centre;
		this.gclass1367_2.bool_1 = true;
		this.gclass1367_2.gclass1413_1 = new GClass1413(GStruct88.White, GStruct88.YellowGreen, 0, 200);
		this.gclass1367_2.method_2(new EventHandler(this.method_30));
		this.gclass1367_2.string_0 = GClass1311.smethod_0(GEnum116.EditorModeTiming_ClickToFineTuneTooltip);
		this.gclass1405_1.method_11(this.gclass1367_2);
		gclass2 = new GClass1367(GClass1311.smethod_0(GEnum116.General_Offset) + ":", 14f, new GStruct84(155f, 189f), 0.9f, true, GStruct88.White);
		gclass2.genum270_0 = (GEnum270)3;
		gclass2.gstruct84_9 = new GStruct84(100f, 20f);
		gclass2.object_0 = GEnum134.Timing;
		this.gclass1405_1.method_11(gclass2);
		gclass = new GClass1360(GClass1422.smethod_1("editor-timing-manual", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(455f, 146f), 0.9f, true, GStruct88.White, GEnum134.Timing);
		gclass.bool_1 = true;
		gclass.gclass1413_1 = new GClass1413(GEnum201.Scale, 1f, 1.1f, 0, 200, (GEnum264)0);
		gclass.method_2(delegate(object sender, EventArgs e)
		{
			this.method_2();
		});
		gclass.string_0 = GClass1311.smethod_0(GEnum116.EditorModeTiming_TimingSetupTooltip);
		this.gclass1405_1.method_11(gclass);
		num = 216;
		this.gclass1352_0 = new GClass1352(GClass1311.smethod_0(GEnum116.EditorModeTiming_MoveAlreadyPlacedNotes), new GStruct84(145f, 216f), 0.9f, true);
		this.gclass1352_0.method_5(GClass1311.smethod_0(GEnum116.EditorModeTiming_MoveAlreadyPlacedTooltip));
		foreach (GClass1360 gclass3 in this.gclass1352_0.list_0)
		{
			gclass3.object_0 = GEnum134.Timing;
		}
		this.gclass1405_1.method_13<GClass1360>(this.gclass1352_0.list_0);
		num += 60;
		gclass2 = new GClass1367(GClass1311.smethod_0(GEnum116.Editor_Timing_SliderVelocity) + ":", 14f, new GStruct84(155f, (float)(num + 3)), 0.9f, true, GStruct88.White);
		gclass2.genum270_0 = (GEnum270)3;
		gclass2.gstruct84_9 = new GStruct84(100f, 20f);
		gclass2.object_0 = GEnum134.Timing;
		this.gclass1405_1.method_11(gclass2);
		this.gclass1405_1.method_11(new GClass1360(GClass1422.smethod_1("editor-beat-selector-back", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(258f, (float)num), 0.2f, true, GStruct88.White, GEnum134.Timing));
		gclass = new GClass1360(GClass1422.smethod_1("editor-beat-selector-buttonleft", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(270f, (float)(num + 10)), 0.9f, true, GStruct88.White, GEnum134.Timing);
		gclass.bool_1 = true;
		gclass.gclass1413_1 = new GClass1413(GStruct88.White, GStruct88.Orange, 0, 140);
		gclass.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.2f, 1f, 0, 200, (GEnum264)0);
		gclass.method_2(new EventHandler(this.method_14));
		this.gclass1405_1.method_11(gclass);
		gclass = new GClass1360(GClass1422.smethod_1("editor-beat-selector-buttonright", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(382f, (float)(num + 10)), 0.9f, true, GStruct88.White, GEnum134.Timing);
		gclass.bool_1 = true;
		gclass.gclass1413_1 = new GClass1413(GStruct88.White, GStruct88.Orange, 0, 140);
		gclass.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.2f, 1f, 0, 200, (GEnum264)0);
		gclass.method_2(delegate(object sender, EventArgs e)
		{
			if (!this.bool_2)
			{
				this.bool_2 = true;
				this.gclass902_0.method_14((GEnum142)1, (GEnum141)16, null);
				this.gclass902_0.method_26();
			}
			if (GClass1595.bool_0)
			{
				GClass1507.smethod_4().double_0 = Math.Min(3.5999999046325684, GClass1507.smethod_4().double_0 + 0.01);
			}
			else
			{
				GClass1507.smethod_4().double_0 = Math.Min(3.5999999046325684, GClass1507.smethod_4().double_0 + 0.1);
			}
			this.bool_6 = true;
			this.gclass1405_1.method_26();
		});
		this.gclass1405_1.method_11(gclass);
		this.gclass1367_4 = new GClass1367(string.Empty, 14f, new GStruct84(324f, (float)(num + 10)), 0.9f, true, GStruct88.White);
		this.gclass1367_4.object_0 = GEnum134.Timing;
		this.gclass1367_4.genum275_0 = GEnum275.Centre;
		this.gclass1405_1.method_11(this.gclass1367_4);
		num += num2;
		gclass2 = new GClass1367(GClass1311.smethod_0(GEnum116.Editor_Timing_SliderTickRate) + ":", 14f, new GStruct84(155f, (float)(num + 3)), 0.9f, true, GStruct88.White);
		gclass2.genum270_0 = (GEnum270)3;
		gclass2.gstruct84_9 = new GStruct84(100f, 20f);
		gclass2.object_0 = GEnum134.Timing;
		this.gclass1405_1.method_11(gclass2);
		this.gclass1405_1.method_11(new GClass1360(GClass1422.smethod_1("editor-beat-selector-back", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(258f, (float)num), 0.2f, true, GStruct88.White, GEnum134.Timing));
		gclass = new GClass1360(GClass1422.smethod_1("editor-beat-selector-buttonleft", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(270f, (float)(num + 10)), 0.9f, true, GStruct88.White, GEnum134.Timing);
		gclass.gclass1413_1 = new GClass1413(GStruct88.White, GStruct88.Orange, 0, 140);
		gclass.bool_1 = true;
		gclass.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.2f, 1f, 0, 200, (GEnum264)0);
		gclass.method_2(new EventHandler(this.method_13));
		this.gclass1405_1.method_11(gclass);
		gclass = new GClass1360(GClass1422.smethod_1("editor-beat-selector-buttonright", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(382f, (float)(num + 10)), 0.9f, true, GStruct88.White, GEnum134.Timing);
		gclass.bool_1 = true;
		gclass.gclass1413_1 = new GClass1413(GStruct88.White, GStruct88.Orange, 0, 140);
		gclass.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.2f, 1f, 0, 200, (GEnum264)0);
		gclass.method_2(new EventHandler(this.method_12));
		this.gclass1405_1.method_11(gclass);
		this.gclass1367_3 = new GClass1367(string.Empty, 14f, new GStruct84(324f, (float)(num + 10)), 0.9f, true, GStruct88.White);
		this.gclass1367_3.object_0 = GEnum134.Timing;
		this.gclass1367_3.genum275_0 = GEnum275.Centre;
		this.gclass1405_1.method_11(this.gclass1367_3);
		this.gclass1367_1 = new GClass1367(string.Empty, 13f, new GStruct84(200f, 20f), 1f, true, GStruct88.White);
		this.gclass1367_1.genum196_0 = (GEnum196)8;
		this.gclass1367_1.genum275_0 = GEnum275.TopRight;
		this.gclass1367_1.object_0 = GEnum134.Timing;
		this.gclass1405_0.method_11(this.gclass1367_1);
	}

	// Token: 0x06002DD2 RID: 11730 RVA: 0x0011FD70 File Offset: 0x0011DF70
	internal void method_1(bool bool_9)
	{
		if (!bool_9 && GClass1340.smethod_1() != GEnum103.Released)
		{
			return;
		}
		this.bool_2 = false;
		GEnum140 genum = (GEnum140)256;
		if (this.bool_6)
		{
			this.gclass902_0.bool_3 = true;
			this.gclass1095_0.RecalculateDifficulty(false, true, true);
			if (!this.bool_3)
			{
				this.gclass902_0.method_18((GEnum142)0, null);
				this.gclass902_0.method_12((GEnum141)7, genum);
				this.gclass1095_0.method_14(false, true);
				this.gclass572_0.bool_12 = true;
			}
			this.bool_3 = false;
		}
		if (this.bool_5)
		{
			this.gclass902_0.bool_3 = true;
			if (this.gclass1352_0.method_3() || this.bool_7)
			{
				GClass813.GClass826 shift = new GClass813.GClass826();
				shift.gclass813_0 = this;
				GClass1519.smethod_69(true);
				List<GClass1539> list = GClass1519.smethod_82();
				GClass1539 gclass = (this.gclass1539_0 != null) ? this.gclass1539_0 : GClass1519.smethod_80()[GClass1519.int_18];
				int num = list.IndexOf(gclass);
				double num2 = gclass.double_1;
				shift.double_0 = ((num < list.Count - 1) ? list[num + 1].double_1 : ((double)GClass1519.smethod_8()));
				shift.int_0 = (int)(num2 - this.double_1);
				List<GClass1056> list2 = this.gclass1095_0.list_3.FindAll((GClass1056 gclass1056_0) => (double)gclass1056_0.int_0 < shift.double_0 && (double)gclass1056_0.int_0 >= shift.gclass813_0.double_1);
				if (list2.Count > 0)
				{
					this.gclass902_0.method_18((GEnum142)0, new bool?(true));
					this.gclass902_0.method_12((GEnum141)0, genum | (GEnum140)2048);
					this.gclass902_0.method_12((GEnum141)7, genum);
					this.gclass902_0.method_23<GClass1056>(list2, false);
					list2.ForEach(new Action<GClass1056>(shift.method_0));
					this.gclass572_0.bool_12 = true;
					this.gclass902_0.method_3(false);
				}
			}
		}
		if (this.bool_4)
		{
			GClass813.GClass828 gclass2 = new GClass813.GClass828();
			gclass2.gclass813_0 = this;
			this.gclass902_0.bool_3 = true;
			bool flag = this.gclass1352_0.method_3();
			List<GClass1539> list3 = GClass1519.smethod_82();
			GClass1539 gclass3 = (this.gclass1539_0 != null) ? this.gclass1539_0 : GClass1519.smethod_80()[GClass1519.int_18];
			int num3 = list3.IndexOf(gclass3);
			gclass2.double_1 = gclass3.double_1;
			gclass2.double_0 = ((num3 < list3.Count - 1) ? list3[num3 + 1].double_1 : ((double)GClass1519.smethod_8()));
			gclass2.double_2 = gclass3.double_0 / this.double_0;
			if (flag)
			{
				List<GClass1056> list4 = this.gclass1095_0.list_3.FindAll(new Predicate<GClass1056>(gclass2.method_0));
				if (list4.Count > 0)
				{
					this.gclass902_0.method_18((GEnum142)0, new bool?(true));
					this.gclass902_0.method_12((GEnum141)0, genum | (GEnum140)2048);
					this.gclass902_0.method_12((GEnum141)7, genum);
					this.gclass902_0.method_23<GClass1056>(list4, false);
					list4.ForEach(new Action<GClass1056>(gclass2.method_1));
					this.gclass572_0.bool_12 = true;
					this.gclass902_0.method_3(false);
				}
			}
		}
		if (this.bool_4 || this.bool_5)
		{
			this.gclass1095_0.method_0(true);
		}
		this.gclass1539_0 = null;
		this.bool_4 = false;
		this.bool_5 = false;
		this.bool_6 = false;
		this.bool_7 = false;
		this.gclass572_0.method_15(true);
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002DD3 RID: 11731 RVA: 0x00022C78 File Offset: 0x00020E78
	internal override void Update()
	{
		this.method_1(false);
		this.gclass579_0.Update();
		if (GClass1519.int_18 != this.int_0)
		{
			this.int_0 = GClass1519.int_18;
			GClass1187.editorControl_0.method_13(GClass1519.smethod_83());
		}
	}

	// Token: 0x06002DD4 RID: 11732 RVA: 0x00120110 File Offset: 0x0011E310
	internal override void UpdateTimelineObjects()
	{
		foreach (GClass1539 gclass in GClass1519.smethod_80())
		{
			if (gclass.double_1 >= (double)this.gclass572_0.int_5 && gclass.double_1 <= (double)this.gclass572_0.int_6)
			{
				float num = this.gclass572_0.method_92(gclass.double_1) - 4f;
				byte b = (byte)Math.Min(255.0, 255.0 * ((double)Math.Max(0f, Math.Min(num - (float)this.gclass572_0.int_1, (float)this.gclass572_0.int_8 - (num - (float)this.gclass572_0.int_1))) / 40.0));
				GStruct88 gstruct = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, b);
				string text = (!gclass.method_0()) ? string.Format("{0}x", (gclass.double_0 < 0.0) ? Math.Round(-100.0 / gclass.double_0, 1) : 1.0) : ((gclass.double_0 != 0.0) ? string.Format("{0:0}bpm", 1000.0 / gclass.double_0 * 60.0) : "-");
				GStruct84 gstruct2 = new GStruct84(num, (float)(this.gclass572_0.int_2 + this.gclass572_0.int_0 - 37));
				float num2 = GClass1405.smethod_4((float)((int)gclass.double_1));
				GStruct88 gstruct3 = gclass.method_0() ? gstruct : new GStruct88(180, 210, 254, b);
				GStruct84 gstruct4 = new GStruct84(num + 6f, (float)(this.gclass572_0.int_2 + this.gclass572_0.int_0 - 27));
				float num3 = GClass1405.smethod_4((float)((int)gclass.double_1 - 2));
				List<GClass1357> list;
				if (!this.dictionary_0.TryGetValue(gclass, out list))
				{
					GClass813.GClass827 seek = new GClass813.GClass827();
					list = new List<GClass1357>();
					list.Add(new GClass1360(GClass1422.smethod_1("editor-timeline-timinginfo", (GEnum199)7, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, gstruct2, num2, true, gstruct3, null)
					{
						bool_1 = true
					});
					List<GClass1357> list2 = list;
					GClass1367 gclass2 = new GClass1367(text, 14f, gstruct4, num3, true, GStruct88.White);
					gclass2.method_63(true);
					gclass2.method_59(GStruct88.Black);
					list2.Add(gclass2);
					seek.int_0 = (int)gclass.double_1;
					list[0].method_2(delegate(object sender, EventArgs e)
					{
						GClass1519.smethod_3(seek.int_0, false, false);
					});
					this.dictionary_0.Add(gclass, list);
				}
				else
				{
					list[0].gstruct84_1 = gstruct2;
					list[0].float_0 = num2;
					list[0].float_3 = (float)b / 255f;
					list[0].gstruct88_0 = gstruct3;
					list[1].gstruct84_1 = gstruct4;
					list[1].float_0 = num3;
					((GClass1367)list[1]).SetText(text);
				}
				this.gclass572_0.gclass1405_4.method_11(list[0]);
				this.gclass572_0.gclass1405_4.method_11(list[1]);
			}
		}
	}

	// Token: 0x06002DD5 RID: 11733 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void DrawTimelineOverlay()
	{
	}

	// Token: 0x06002DD6 RID: 11734 RVA: 0x001204B4 File Offset: 0x0011E6B4
	internal override void Activate()
	{
		this.gclass902_0.method_19(false, false);
		this.gclass902_0.bool_8 = true;
		GClass1405 gclass = this.gclass1405_1;
		GClass579 gclass2 = this.gclass579_0;
		float float_ = 1f;
		float float_2 = 1f;
		gclass2.method_1(float_);
		gclass.float_0 = float_2;
		GClass1187.gclass1387_0.method_11(1f, false);
		this.gclass572_0.method_29();
		this.gclass572_0.int_7 = 6;
		if (!this.bool_8)
		{
			GClass572 gclass572_ = this.gclass572_0;
			gclass572_.method_90(gclass572_.method_89() * 0.4f);
		}
		this.bool_8 = true;
		base.Activate();
		this.gclass902_0.bool_8 = false;
	}

	// Token: 0x06002DD7 RID: 11735 RVA: 0x0012055C File Offset: 0x0011E75C
	internal override void Deactivate()
	{
		this.method_1(false);
		GClass1405 gclass = this.gclass1405_1;
		GClass579 gclass2 = this.gclass579_0;
		float float_ = 0f;
		float float_2 = 0f;
		gclass2.method_1(float_);
		gclass.float_0 = float_2;
		GClass572 gclass572_ = this.gclass572_0;
		gclass572_.method_90(gclass572_.method_89() / 0.4f);
		this.bool_8 = false;
		this.gclass1539_0 = null;
		GClass1328.smethod_18();
		base.Deactivate();
	}

	// Token: 0x06002DD8 RID: 11736 RVA: 0x001205C4 File Offset: 0x0011E7C4
	internal override void Dispose()
	{
		this.gclass579_0.method_2();
		if (this.gclass1405_1 != null)
		{
			this.gclass1405_1.Dispose();
		}
		foreach (KeyValuePair<GClass1539, List<GClass1357>> keyValuePair in this.dictionary_0)
		{
			for (int i = 0; i < keyValuePair.Value.Count; i++)
			{
				keyValuePair.Value[i].Dispose();
			}
		}
		base.Dispose();
	}

	// Token: 0x06002DD9 RID: 11737 RVA: 0x00120660 File Offset: 0x0011E860
	internal override void Draw()
	{
		bool flag;
		if ((!(flag = (this.gclass1539_0 != null)) && GClass1519.smethod_74()) || (flag && this.gclass1539_0.double_0 > 0.0))
		{
			this.gclass1367_0.SetText(string.Format("{0:0.###}", 60000.0 / (flag ? this.gclass1539_0.double_0 : GClass1519.smethod_75())));
			this.gclass1367_2.SetText(string.Format("{0:#,0}", flag ? this.gclass1539_0.double_1 : GClass1519.smethod_78()));
			this.gclass1367_4.SetText(string.Format("{0:N2}", GClass1507.smethod_4().double_0));
			this.gclass1367_3.SetText(string.Format("{0}", GClass1507.smethod_4().double_1));
			this.gclass1367_1.SetText(string.Format("{0}:{1}", this.gclass579_0.int_2, this.gclass579_0.int_0));
		}
		else
		{
			this.gclass1367_1.SetText(GClass1311.smethod_0(GEnum116.EditorModeTiming_TimingSectionNotTimed));
			this.gclass1367_0.SetText("-");
			this.gclass1367_2.SetText("-");
		}
		this.gclass1405_1.method_21();
		base.Draw();
		this.gclass579_0.Draw();
	}

	// Token: 0x06002DDA RID: 11738 RVA: 0x00022CB3 File Offset: 0x00020EB3
	internal void method_2()
	{
		this.method_3((GEnum144)0);
	}

	// Token: 0x06002DDB RID: 11739 RVA: 0x00022CBC File Offset: 0x00020EBC
	internal void method_3(GEnum144 genum144_0)
	{
		this.method_4(genum144_0, true);
	}

	// Token: 0x06002DDC RID: 11740 RVA: 0x001207DC File Offset: 0x0011E9DC
	internal void method_4(GEnum144 genum144_0, bool bool_9)
	{
		if (this.gclass572_0.genum134_0 != GEnum134.Timing)
		{
			this.gclass572_0.method_52();
		}
		else
		{
			this.method_1(true);
		}
		GClass1187.smethod_65(true);
		this.double_0 = GClass1519.smethod_75();
		this.double_1 = GClass1519.smethod_78();
		int num = (int)new TimingEntry(this.gclass572_0, genum144_0, bool_9, this.gclass572_0.genum134_0 == GEnum134.Timing).ShowDialog(GClass1187.smethod_0());
		GClass1187.smethod_65(false);
		GClass1519.smethod_69(true);
		this.gclass902_0.bool_6 = false;
		if (num != 2 && this.gclass572_0.genum134_0 != GEnum134.Timing)
		{
			this.Update();
		}
	}

	// Token: 0x06002DDD RID: 11741 RVA: 0x0012087C File Offset: 0x0011EA7C
	private void method_5(object sender, EventArgs e)
	{
		if (!this.bool_2 && GClass1519.smethod_74())
		{
			this.bool_2 = true;
			this.gclass1539_0 = GClass1519.smethod_80()[GClass1519.int_18];
			this.gclass902_0.method_17((GEnum142)1, (GEnum141)0, this.gclass1539_0);
		}
		this.method_10();
		this.gclass1405_1.method_26();
	}

	// Token: 0x06002DDE RID: 11742 RVA: 0x001208D8 File Offset: 0x0011EAD8
	private void method_6(object sender, EventArgs e)
	{
		if (!this.bool_2 && GClass1519.smethod_74())
		{
			this.bool_2 = true;
			this.gclass1539_0 = GClass1519.smethod_80()[GClass1519.int_18];
			this.gclass902_0.method_17((GEnum142)1, (GEnum141)18, this.gclass1539_0);
		}
		this.method_9();
		this.gclass1405_1.method_26();
	}

	// Token: 0x06002DDF RID: 11743 RVA: 0x00120938 File Offset: 0x0011EB38
	private void method_7(object sender, EventArgs e)
	{
		if (!this.bool_2 && GClass1519.smethod_74())
		{
			this.bool_2 = true;
			this.gclass1539_0 = GClass1519.smethod_80()[GClass1519.int_18];
			this.gclass902_0.method_17((GEnum142)1, (GEnum141)18, this.gclass1539_0);
		}
		this.method_8();
		this.gclass1405_1.method_26();
	}

	// Token: 0x06002DE0 RID: 11744 RVA: 0x00120998 File Offset: 0x0011EB98
	private void method_8()
	{
		bool flag;
		if ((!(flag = (this.gclass1539_0 != null)) && GClass1519.smethod_74()) || (flag && this.gclass1539_0.double_0 > 0.0))
		{
			if (!this.bool_4)
			{
				this.double_0 = (flag ? this.gclass1539_0.double_0 : GClass1519.smethod_75());
				this.bool_4 = true;
			}
			GClass1539 gclass = (this.gclass1539_0 != null) ? this.gclass1539_0 : GClass1519.smethod_80()[GClass1519.int_18];
			double num = 1.0;
			if (GClass1595.bool_2)
			{
				num = 5.0;
			}
			else if (GClass1595.bool_0)
			{
				num = 0.25;
			}
			gclass.double_0 = 60000.0 / (gclass.method_7() + num);
		}
	}

	// Token: 0x06002DE1 RID: 11745 RVA: 0x00120A68 File Offset: 0x0011EC68
	private void method_9()
	{
		bool flag;
		if ((!(flag = (this.gclass1539_0 != null)) && GClass1519.smethod_74()) || (flag && this.gclass1539_0.double_0 > 0.0))
		{
			if (!this.bool_4)
			{
				this.double_0 = (flag ? this.gclass1539_0.double_0 : GClass1519.smethod_75());
				this.bool_4 = true;
			}
			GClass1539 gclass = (this.gclass1539_0 != null) ? this.gclass1539_0 : GClass1519.smethod_80()[GClass1519.int_18];
			double num = 1.0;
			if (GClass1595.bool_2)
			{
				num = 5.0;
			}
			else if (GClass1595.bool_0)
			{
				num = 0.25;
			}
			gclass.double_0 = 60000.0 / (gclass.method_7() - num);
		}
	}

	// Token: 0x06002DE2 RID: 11746 RVA: 0x00120B38 File Offset: 0x0011ED38
	private void method_10()
	{
		bool flag;
		if (((flag = (this.gclass1539_0 != null)) || !GClass1519.smethod_74()) && (!flag || this.gclass1539_0.double_0 <= 0.0))
		{
			return;
		}
		if (!this.bool_5)
		{
			this.double_1 = (flag ? this.gclass1539_0.double_1 : GClass1519.smethod_78());
			this.bool_5 = true;
		}
		if (flag)
		{
			if (GClass1595.bool_2)
			{
				this.gclass1539_0.double_1 += 10.0;
				return;
			}
			if (GClass1595.bool_0)
			{
				this.gclass1539_0.double_1 += 1.0;
				return;
			}
			this.gclass1539_0.double_1 += 2.0;
			return;
		}
		else
		{
			if (GClass1595.bool_2)
			{
				GClass1519.smethod_79(GClass1519.smethod_78() + 10.0);
				return;
			}
			if (GClass1595.bool_0)
			{
				GClass1519.smethod_79(GClass1519.smethod_78() + 1.0);
				return;
			}
			GClass1519.smethod_79(GClass1519.smethod_78() + 2.0);
			return;
		}
	}

	// Token: 0x06002DE3 RID: 11747 RVA: 0x00120C54 File Offset: 0x0011EE54
	private void method_11()
	{
		bool flag;
		if (((flag = (this.gclass1539_0 != null)) || !GClass1519.smethod_74()) && (!flag || this.gclass1539_0.double_0 <= 0.0))
		{
			return;
		}
		if (!this.bool_5)
		{
			this.double_1 = (flag ? this.gclass1539_0.double_1 : GClass1519.smethod_78());
			this.bool_5 = true;
		}
		if (flag)
		{
			if (GClass1595.bool_2)
			{
				this.gclass1539_0.double_1 -= 10.0;
				return;
			}
			if (GClass1595.bool_0)
			{
				this.gclass1539_0.double_1 -= 1.0;
				return;
			}
			this.gclass1539_0.double_1 -= 2.0;
			return;
		}
		else
		{
			if (GClass1595.bool_2)
			{
				GClass1519.smethod_79(GClass1519.smethod_78() - 10.0);
				return;
			}
			if (GClass1595.bool_0)
			{
				GClass1519.smethod_79(GClass1519.smethod_78() - 1.0);
				return;
			}
			GClass1519.smethod_79(GClass1519.smethod_78() - 2.0);
			return;
		}
	}

	// Token: 0x06002DE4 RID: 11748 RVA: 0x00120D70 File Offset: 0x0011EF70
	private void method_12(object sender, EventArgs e)
	{
		if (GClass1507.smethod_4().double_1 < 4.0)
		{
			if (!this.bool_2)
			{
				this.bool_2 = true;
				this.gclass902_0.method_14((GEnum142)1, (GEnum141)17, null);
				this.gclass902_0.method_26();
			}
			GClass1507.smethod_4().double_1 = (double)((int)GClass1507.smethod_4().double_1 + 1);
			this.bool_3 = true;
			this.bool_6 = true;
		}
	}

	// Token: 0x06002DE5 RID: 11749 RVA: 0x00120DEC File Offset: 0x0011EFEC
	private void method_13(object sender, EventArgs e)
	{
		if (GClass1507.smethod_4().double_1 > 1.0)
		{
			if (!this.bool_2)
			{
				this.bool_2 = true;
				this.gclass902_0.method_14((GEnum142)1, (GEnum141)17, null);
				this.gclass902_0.method_26();
			}
			GClass1507.smethod_4().double_1 = (double)((int)GClass1507.smethod_4().double_1 - 1);
			this.bool_3 = true;
			this.bool_6 = true;
		}
	}

	// Token: 0x06002DE6 RID: 11750 RVA: 0x00120E68 File Offset: 0x0011F068
	private void method_14(object sender, EventArgs e)
	{
		if (!this.bool_2)
		{
			this.bool_2 = true;
			this.gclass902_0.method_14((GEnum142)1, (GEnum141)16, null);
			this.gclass902_0.method_26();
		}
		if (GClass1595.bool_0)
		{
			GClass1507.smethod_4().double_0 = Math.Max(0.4000000059604645, GClass1507.smethod_4().double_0 - 0.01);
		}
		else
		{
			GClass1507.smethod_4().double_0 = Math.Max(0.4000000059604645, GClass1507.smethod_4().double_0 - 0.1);
		}
		this.bool_6 = true;
		this.gclass1405_1.method_26();
	}

	// Token: 0x06002DE7 RID: 11751 RVA: 0x00120F1C File Offset: 0x0011F11C
	internal override bool HandleKey(GEnum104 genum104_0, bool bool_9)
	{
		if (genum104_0 == GEnum104.M && GClass1595.bool_0)
		{
			this.method_21(false, null);
			return true;
		}
		if (genum104_0 == GEnum104.L && !GClass1595.bool_0)
		{
			this.method_24(0);
			return true;
		}
		if (genum104_0 == GEnum104.T && bool_9)
		{
			this.gclass578_0.method_1();
			return true;
		}
		if (genum104_0 == GEnum104.R)
		{
			this.method_19();
			return true;
		}
		return base.HandleKey(genum104_0, bool_9);
	}

	// Token: 0x06002DE8 RID: 11752 RVA: 0x00120F88 File Offset: 0x0011F188
	internal void method_15(GEnum226 genum226_0)
	{
		if (GClass1519.smethod_80().Count != 0)
		{
			GClass1187.editorControl_0.method_13(genum226_0);
			GClass1539 gclass = GClass1519.smethod_70();
			if (gclass != null)
			{
				this.gclass902_0.method_17((GEnum142)1, (GEnum141)21, gclass);
				GClass1519.smethod_84(genum226_0);
				this.gclass572_0.gclass813_0.method_20();
				this.gclass902_0.method_19(false, false);
			}
		}
	}

	// Token: 0x06002DE9 RID: 11753 RVA: 0x00120FE8 File Offset: 0x0011F1E8
	internal void method_16()
	{
		if (this.gclass1095_0.int_18 == 0)
		{
			return;
		}
		this.gclass902_0.method_18((GEnum142)0, null);
		foreach (GClass1056 gclass in this.gclass1095_0.list_3)
		{
			GClass1058 gclass2 = gclass as GClass1058;
			if (gclass2 != null)
			{
				this.gclass902_0.method_13((GEnum142)0, (GEnum141)7, (GEnum140)256);
				this.gclass902_0.method_22(gclass2, false);
				gclass2.double_0 = 0.0;
				gclass2.RebuildPathAndTiming(true);
			}
			this.gclass572_0.bool_12 = true;
			this.gclass572_0.method_15(true);
		}
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002DEA RID: 11754 RVA: 0x001210C0 File Offset: 0x0011F2C0
	internal void method_17(bool bool_9, GClass1539 gclass1539_1)
	{
		bool flag = gclass1539_1 == null;
		if (bool_9)
		{
			flag &= (this.gclass572_0.genum134_0 != GEnum134.Timing);
		}
		if (GClass1519.smethod_74())
		{
			if (!bool_9 && (double)GClass1519.int_4 < GClass1519.smethod_80()[0].double_1)
			{
				return;
			}
			this.gclass572_0.method_52();
			double double_ = bool_9 ? GClass1519.smethod_75() : GClass1519.smethod_72().double_0;
			if (gclass1539_1 == null)
			{
				gclass1539_1 = new GClass1539((double)GClass1519.int_4, double_);
				gclass1539_1.method_1(bool_9);
				if (GClass1519.int_19 >= 0)
				{
					GClass1539 gclass = GClass1519.smethod_72();
					gclass1539_1.int_0 = gclass.int_0;
					gclass1539_1.genum226_0 = gclass.genum226_0;
					gclass1539_1.method_3(GClass1519.smethod_62());
				}
			}
			this.gclass902_0.method_17((GEnum142)1, (GEnum141)8, gclass1539_1);
			GClass1519.smethod_80().Add(gclass1539_1);
		}
		GClass1519.smethod_69(true);
		if (flag)
		{
			this.method_3((GEnum144)3);
			this.gclass902_0.bool_6 = true;
			return;
		}
		if (gclass1539_1 != null)
		{
			this.gclass902_0.method_19(false, false);
		}
	}

	// Token: 0x06002DEB RID: 11755 RVA: 0x001211C0 File Offset: 0x0011F3C0
	internal void method_18()
	{
		if (GClass1519.smethod_75() > 0.0 && GClass1519.int_19 >= 0 && (GClass1519.smethod_82().Count != 1 || GClass1519.int_19 != GClass1519.int_18))
		{
			this.gclass572_0.gclass808_0.method_5(false);
			this.gclass902_0.method_17((GEnum142)1, (GEnum141)9, GClass1519.smethod_80()[GClass1519.int_19]);
			GClass1519.smethod_80().RemoveAt(GClass1519.int_19);
			this.gclass902_0.method_19(false, false);
			GClass1519.smethod_68();
			GClass1519.smethod_69(true);
		}
	}

	// Token: 0x06002DEC RID: 11756 RVA: 0x00121254 File Offset: 0x0011F454
	internal void method_19()
	{
		if (!this.bool_2)
		{
			if (GClass1519.int_18 >= 0)
			{
				GClass1539 gclass = GClass1519.smethod_80()[GClass1519.int_18];
				this.gclass902_0.method_18((GEnum142)1, null);
				this.gclass902_0.method_12((GEnum141)0, (GEnum140)0);
				this.gclass902_0.method_12((GEnum141)18, (GEnum140)0);
				this.gclass902_0.method_21(gclass);
				gclass.double_0 = 0.0;
				gclass.double_1 = ((GClass1519.int_18 == 0) ? 0.0 : (GClass1519.smethod_80()[GClass1519.int_18 - 1].double_1 + 1000.0));
				gclass.method_1(true);
				this.gclass902_0.method_19(false, false);
				GClass1519.smethod_3((int)gclass.double_1, false, false);
			}
			else
			{
				GClass1519.Pause();
			}
			this.gclass578_0.method_2();
			GClass1519.smethod_69(true);
		}
	}

	// Token: 0x06002DED RID: 11757 RVA: 0x00121344 File Offset: 0x0011F544
	internal void method_20()
	{
		GClass1519.smethod_82().Sort();
		for (int i = GClass1519.int_18; i <= GClass1519.int_19; i++)
		{
			GClass1539 gclass = GClass1519.smethod_80()[i];
			this.gclass902_0.method_22(gclass, false);
			gclass.genum226_0 = GClass1519.smethod_83();
		}
	}

	// Token: 0x06002DEE RID: 11758 RVA: 0x00121398 File Offset: 0x0011F598
	internal void method_21(bool bool_9, int? nullable_0)
	{
		if (GClass1519.smethod_82().Count != 0 && !this.bool_2)
		{
			if (nullable_0 == null)
			{
				nullable_0 = new int?(this.gclass572_0.method_87());
			}
			List<GClass1539> list = GClass1519.smethod_82();
			int num = 0;
			int num2;
			if (bool_9)
			{
				num = list.IndexOf(GClass1519.smethod_80()[num]);
				num2 = num + 1;
			}
			else
			{
				num2 = list.Count;
			}
			double num3 = list[num].double_1;
			double num4 = (num2 == list.Count) ? ((double)GClass1519.smethod_8()) : list[num2].double_1;
			GEnum140 genum140_ = (GEnum140)256;
			this.gclass902_0.method_18((GEnum142)0, new bool?(true));
			this.gclass902_0.method_12((GEnum141)0, (GEnum140)2304);
			this.gclass902_0.method_12((GEnum141)7, (GEnum140)256);
			foreach (GClass1056 gclass in this.gclass572_0.gclass1095_0.list_3)
			{
				if ((double)gclass.int_0 >= num3 && (double)gclass.int_0 <= num4)
				{
					GClass1539 gclass1539_ = (!bool_9) ? GClass1519.smethod_89((double)gclass.int_0, list) : list[num];
					this.gclass902_0.method_22(gclass, false);
					int startTime = (int)this.method_22((double)gclass.int_0, gclass1539_, nullable_0);
					gclass.SetStartTime(startTime);
					if (gclass.HasObjectType(GEnum165.Spinner) || gclass.HasObjectType(GEnum165.Hold))
					{
						gclass.SetEndTime((int)this.method_22((double)gclass.int_1, gclass1539_, nullable_0));
					}
				}
			}
			this.gclass902_0.method_3(false);
			if (!this.gclass572_0.gclass813_0.bool_7)
			{
				this.gclass902_0.method_12((GEnum141)7, genum140_);
				this.gclass1095_0.method_0(true);
				this.gclass1095_0.method_15(false);
				this.gclass572_0.method_1(true);
				this.gclass572_0.method_15(true);
			}
			return;
		}
	}

	// Token: 0x06002DEF RID: 11759 RVA: 0x001215AC File Offset: 0x0011F7AC
	private double method_22(double double_2, GClass1539 gclass1539_1, int? nullable_0)
	{
		double num = double_2 - gclass1539_1.double_1;
		if (nullable_0 != null)
		{
			double a = num / (gclass1539_1.double_0 / (double)nullable_0.Value);
			return gclass1539_1.double_1 + Math.Round(a) * (gclass1539_1.double_0 / (double)nullable_0.Value);
		}
		double num2 = num / (gclass1539_1.double_0 / 16.0);
		double num3 = num / (gclass1539_1.double_0 / 12.0);
		double num4 = Math.Abs(Math.Round(num2) - num2);
		double num5 = Math.Abs(Math.Round(num3) - num3);
		if (num4 < num5)
		{
			return gclass1539_1.double_1 + Math.Round(num2) * (gclass1539_1.double_0 / 16.0);
		}
		return gclass1539_1.double_1 + Math.Round(num3) * (gclass1539_1.double_0 / 12.0);
	}

	// Token: 0x06002DF0 RID: 11760 RVA: 0x00121680 File Offset: 0x0011F880
	internal void method_23(int int_1)
	{
		this.gclass902_0.method_14((GEnum142)0, (GEnum141)0, null);
		this.gclass902_0.method_12((GEnum141)7, (GEnum140)256);
		this.gclass902_0.method_20<GClass1056>(this.gclass572_0.gclass1095_0.list_3);
		foreach (GClass1056 gclass in this.gclass572_0.gclass1095_0.list_3)
		{
			gclass.SetStartTime(Math.Min(GClass1519.smethod_8(), Math.Max(0, gclass.int_0 + int_1)));
		}
		this.gclass1095_0.method_0(true);
		this.gclass1095_0.method_15(false);
		this.gclass572_0.method_1(true);
		this.gclass572_0.method_13(true);
	}

	// Token: 0x06002DF1 RID: 11761 RVA: 0x00121768 File Offset: 0x0011F968
	internal void method_24(int int_1)
	{
		if (this.gclass572_0.gclass808_0.list_1.Count == 0)
		{
			return;
		}
		double num = GClass1519.smethod_87((double)this.gclass572_0.gclass808_0.list_1[0].int_0, false) / (double)this.gclass572_0.method_87();
		this.gclass902_0.method_15((GEnum142)0, (GEnum141)0, (GEnum140)256, null);
		this.gclass902_0.method_12((GEnum141)7, (GEnum140)256);
		this.gclass902_0.method_20<GClass1056>(this.gclass572_0.gclass808_0.list_1);
		foreach (GClass1056 gclass in this.gclass572_0.gclass808_0.list_1)
		{
			gclass.SetStartTime(this.method_26((double)gclass.int_0) + (int)((double)int_1 * num));
		}
		this.gclass1095_0.method_0(true);
		this.gclass572_0.method_1(true);
		this.gclass572_0.method_15(true);
	}

	// Token: 0x06002DF2 RID: 11762 RVA: 0x0012188C File Offset: 0x0011FA8C
	internal int method_25(double double_2)
	{
		int num = this.method_28(double_2, 16, double_2);
		int num2 = this.method_28(double_2, 12, double_2);
		if (Math.Abs((double)num - double_2) > Math.Abs((double)num2 - double_2))
		{
			return num2;
		}
		return num;
	}

	// Token: 0x06002DF3 RID: 11763 RVA: 0x00022CC6 File Offset: 0x00020EC6
	internal int method_26(double double_2)
	{
		return this.method_28(double_2, this.gclass572_0.method_87(), double_2);
	}

	// Token: 0x06002DF4 RID: 11764 RVA: 0x00022CDB File Offset: 0x00020EDB
	internal int method_27(double double_2, double double_3)
	{
		return this.method_28(double_2, this.gclass572_0.method_87(), double_3);
	}

	// Token: 0x06002DF5 RID: 11765 RVA: 0x001218C8 File Offset: 0x0011FAC8
	internal int method_28(double double_2, int int_1, double double_3)
	{
		if (GClass1519.smethod_80().Count == 0)
		{
			return (int)double_2;
		}
		double num = GClass1519.smethod_85(double_3);
		double num2 = GClass1519.smethod_87(double_3, false) / (double)int_1;
		int num3 = (double_2 - num >= 0.0) ? ((int)((double_2 - num) / num2)) : ((int)((double_2 - num) / num2) - 1);
		int num4 = (int)((double)num3 * num2 + num);
		int num5 = (int)((double)(num3 + 1) * num2 + num);
		if (double_3 != double_2)
		{
			if ((double)num4 == double_3)
			{
				return num5;
			}
			if ((double)num5 == double_3)
			{
				return num4;
			}
		}
		if (double_2 - (double)num4 >= (double)num5 - double_2)
		{
			return num5;
		}
		return num4;
	}

	// Token: 0x06002DF6 RID: 11766 RVA: 0x00006E54 File Offset: 0x00005054
	protected override void InitializeState()
	{
	}

	// Token: 0x06002DF7 RID: 11767 RVA: 0x00022CF0 File Offset: 0x00020EF0
	private void method_29(object sender, EventArgs e)
	{
		this.method_4((GEnum144)1, false);
	}

	// Token: 0x06002DF8 RID: 11768 RVA: 0x00022CFA File Offset: 0x00020EFA
	private void method_30(object sender, EventArgs e)
	{
		this.method_4((GEnum144)2, false);
	}

	// Token: 0x040021A5 RID: 8613
	private bool bool_2;

	// Token: 0x040021A6 RID: 8614
	private int int_0 = -1;

	// Token: 0x040021A7 RID: 8615
	internal GClass579 gclass579_0;

	// Token: 0x040021A8 RID: 8616
	private GClass578 gclass578_0;

	// Token: 0x040021A9 RID: 8617
	internal GClass1367 gclass1367_0;

	// Token: 0x040021AA RID: 8618
	internal GClass1367 gclass1367_1;

	// Token: 0x040021AB RID: 8619
	internal GClass1367 gclass1367_2;

	// Token: 0x040021AC RID: 8620
	private GClass1352 gclass1352_0;

	// Token: 0x040021AD RID: 8621
	private GClass1367 gclass1367_3;

	// Token: 0x040021AE RID: 8622
	private bool bool_3;

	// Token: 0x040021AF RID: 8623
	private GClass1367 gclass1367_4;

	// Token: 0x040021B0 RID: 8624
	private GClass1367 gclass1367_5;

	// Token: 0x040021B1 RID: 8625
	private double double_0;

	// Token: 0x040021B2 RID: 8626
	private double double_1;

	// Token: 0x040021B3 RID: 8627
	internal bool bool_4;

	// Token: 0x040021B4 RID: 8628
	internal bool bool_5;

	// Token: 0x040021B5 RID: 8629
	internal bool bool_6;

	// Token: 0x040021B6 RID: 8630
	internal bool bool_7;

	// Token: 0x040021B7 RID: 8631
	private GClass1539 gclass1539_0;

	// Token: 0x040021B8 RID: 8632
	internal List<GClass1539> list_0;

	// Token: 0x040021B9 RID: 8633
	private Dictionary<GClass1539, List<GClass1357>> dictionary_0 = new Dictionary<GClass1539, List<GClass1357>>();

	// Token: 0x040021BA RID: 8634
	private bool bool_8;

	// Token: 0x040021BB RID: 8635
	private GClass1405 gclass1405_1;

	// Token: 0x020005CC RID: 1484
	public sealed class GClass826
	{
		// Token: 0x06002DFC RID: 11772 RVA: 0x00022D0C File Offset: 0x00020F0C
		internal void method_0(GClass1056 gclass1056_0)
		{
			gclass1056_0.SetStartTime(gclass1056_0.int_0 + this.int_0);
		}

		// Token: 0x040021BC RID: 8636
		public double double_0;

		// Token: 0x040021BD RID: 8637
		public int int_0;

		// Token: 0x040021BE RID: 8638
		public GClass813 gclass813_0;
	}

	// Token: 0x020005CD RID: 1485
	public sealed class GClass827
	{
		// Token: 0x040021BF RID: 8639
		public int int_0;
	}

	// Token: 0x020005CE RID: 1486
	public sealed class GClass828
	{
		// Token: 0x06002DFF RID: 11775 RVA: 0x00022D21 File Offset: 0x00020F21
		internal bool method_0(GClass1056 gclass1056_0)
		{
			return (double)gclass1056_0.int_0 < this.double_0 && (double)gclass1056_0.int_0 >= this.gclass813_0.double_1;
		}

		// Token: 0x06002E00 RID: 11776 RVA: 0x00022D4B File Offset: 0x00020F4B
		internal void method_1(GClass1056 gclass1056_0)
		{
			gclass1056_0.SetStartTime((int)(((double)gclass1056_0.int_0 - this.double_1) * this.double_2 + this.double_1));
		}

		// Token: 0x040021C0 RID: 8640
		public double double_0;

		// Token: 0x040021C1 RID: 8641
		public double double_1;

		// Token: 0x040021C2 RID: 8642
		public double double_2;

		// Token: 0x040021C3 RID: 8643
		public GClass813 gclass813_0;
	}
}
