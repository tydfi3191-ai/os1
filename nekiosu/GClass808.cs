using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

// Token: 0x0200056C RID: 1388
public class GClass808 : GClass807
{
	// Token: 0x06002A6C RID: 10860 RVA: 0x000FD258 File Offset: 0x000FB458
	public GClass808(GClass572 gclass572_1) : base(gclass572_1)
	{
		this.list_1 = new List<GClass1056>();
		this.list_0 = new List<GClass1056>();
		this.bool_21 = (gclass572_1.genum149_0 == GEnum149.Taiko);
		GClass1595.smethod_2(new GClass1595.GDelegate113(this.method_13));
		this.int_1 = -1;
	}

	// Token: 0x06002A6D RID: 10861 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool HasGrid()
	{
		return true;
	}

	// Token: 0x06002A6E RID: 10862 RVA: 0x00020933 File Offset: 0x0001EB33
	private GStruct84 method_1()
	{
		return GClass1328.gstruct84_0;
	}

	// Token: 0x06002A6F RID: 10863 RVA: 0x0002093A File Offset: 0x0001EB3A
	private GStruct84 method_2()
	{
		return GClass1187.gclass1387_0.method_13(this.method_1());
	}

	// Token: 0x06002A70 RID: 10864 RVA: 0x0002094C File Offset: 0x0001EB4C
	internal override bool IsEditingSliderPath()
	{
		return this.gclass1058_2 != null || this.int_1 >= 0 || (GClass1595.bool_0 && this.gclass1058_1 != null);
	}

	// Token: 0x06002A71 RID: 10865 RVA: 0x000FD2FC File Offset: 0x000FB4FC
	protected override void InitializeState()
	{
		if (this.gclass1095_0.list_3.Count > 0)
		{
			this.method_62((GClass808.GEnum130)0);
		}
		else
		{
			this.method_62((GClass808.GEnum130)1);
		}
		this.method_44(GEnum139.NewCombo | GEnum139.Whistle | GEnum139.Finish | GEnum139.GridSnap | GEnum139.DistSnap | GEnum139.NoteLock | GEnum139.Clap);
		this.method_23(GClass1486.gclass1493_6);
		this.method_25(GClass1486.gclass1492_3);
	}

	// Token: 0x06002A72 RID: 10866 RVA: 0x000FD354 File Offset: 0x000FB554
	protected override void CreateInterface()
	{
		this.gclass1401_0 = new GClass1401(this.gclass1405_0, 1.0, 16.0, 1.0, new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 190), 25f), 140);
		GClass1401 gclass = this.gclass1401_0;
		gclass.gdelegate116_0 = (GClass1401.GDelegate116)Delegate.Combine(gclass.gdelegate116_0, new GClass1401.GDelegate116(this.method_27));
		this.gclass1367_1 = new GClass1367(GClass1311.smethod_0(GEnum116.EditorModeCompose_BeatSnapDivisor) + ":", 14f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 200), 0f), 1f, true, GStruct88.White);
		this.gclass1367_1.object_0 = GEnum134.Compose;
		this.gclass1405_0.method_11(this.gclass1367_1);
		this.gclass1367_0 = new GClass1367(string.Empty, 14f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 40), 15f), 1f, true, GStruct88.White);
		this.gclass1367_0.object_0 = GEnum134.Compose;
		this.gclass1405_0.method_11(this.gclass1367_0);
		GClass1349 gclass2 = new GClass1349(GClass1311.smethod_0(GEnum116.EditorModeCompose_InsertBreakTime), new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 190), 40f), new GStruct84(130f, 22.5f), 1f, new GStruct88(112, 152, 252), delegate(object sender, EventArgs e)
		{
			if (!this.IsEditingSliderPath())
			{
				this.gclass572_0.method_19(GClass1519.int_4, true, true);
				this.gclass902_0.method_19(false, false);
			}
		}, true, false, null, true);
		gclass2.method_5(GClass1311.smethod_0(GEnum116.EditorModeCompose_InsertBreakTooltip));
		this.gclass1405_0.method_13<GClass1360>(gclass2.list_0);
		float num = GClass804.smethod_0(GClass1187.smethod_0(), false) / 96f;
		this.gclass1367_2 = new GClass1367(string.Empty, 10f * num, new GStruct84(70f, 120f), new GStruct84((float)GClass1187.gclass1433_0.int_0 - 140f * GClass1187.gclass1433_0.method_2(), GClass1187.gclass1387_0.method_2()), 1f, true, GStruct88.TransparentWhite, true);
		this.gclass1367_2.gstruct88_0 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 180);
		this.gclass1367_2.nullable_2 = new bool?(true);
		this.gclass1367_2.bool_20 = false;
		this.gclass1367_2.genum270_0 = (GEnum270)2;
		this.gclass1367_2.bool_17 = false;
		this.gclass1405_0.method_11(this.gclass1367_2);
		this.gclass1360_0 = new GClass1360[]
		{
			new GClass1360(GClass1422.smethod_1("editor-draw-select", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 140f), 0.98f, true, GStruct88.TransparentWhite, null),
			new GClass1360(GClass1422.smethod_1("editor-draw-normal", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 200f), 0.98f, true, GStruct88.TransparentWhite, null),
			new GClass1360(GClass1422.smethod_1("editor-draw-slider", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 260f), 0.98f, true, GStruct88.TransparentWhite, null),
			new GClass1360(GClass1422.smethod_1("editor-draw-spinner", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 320f), 0.98f, true, GStruct88.TransparentWhite, null),
			new GClass1360(GClass1422.smethod_1("editor-draw-hold", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 260f), 0.98f, true, GStruct88.TransparentWhite, null)
		};
		this.gclass1360_0[0].string_0 = GClass1311.smethod_0(GEnum116.EditorModeCompose_ComposeToolSelectTooltip);
		this.gclass1360_0[1].string_0 = GClass1311.smethod_0(GEnum116.EditorModeCompose_ComposeToolCircleTooltip);
		this.gclass1360_0[2].string_0 = GClass1311.smethod_0(GEnum116.EditorModeCompose_ComposeToolSliderTooltip);
		this.gclass1360_0[3].string_0 = GClass1311.smethod_0(GEnum116.EditorModeCompose_ComposeToolSpinnerTooltip);
		this.gclass1360_0[4].string_0 = GClass1311.smethod_0(GEnum116.EditorModeCompose_ComposeToolHoldTooltip);
		if (this.gclass572_0.genum149_0 != GEnum149.OsuMania)
		{
			this.gclass1360_0[4].method_8(true);
		}
		else
		{
			this.gclass1360_0[2].method_8(true);
			this.gclass1360_0[3].method_8(true);
		}
		foreach (GClass1360 gclass3 in this.gclass1360_0)
		{
			gclass3.bool_1 = true;
			gclass3.method_2(new EventHandler(this.method_63));
			this.gclass1405_0.method_11(gclass3);
		}
		if (GClass808.dictionary_0 == null)
		{
			GClass808.dictionary_0 = new Dictionary<GEnum139, bool>();
			GClass808.dictionary_0.Add(GEnum139.Finish, false);
			GClass808.dictionary_0.Add(GEnum139.Clap, false);
			GClass808.dictionary_0.Add(GEnum139.Whistle, false);
			GClass808.dictionary_0.Add(GEnum139.NewCombo, false);
			GClass808.dictionary_0.Add(GEnum139.GridSnap, GClass1486.gclass1491_120);
			GClass808.dictionary_0.Add(GEnum139.DistSnap, GClass1486.gclass1491_62);
			GClass808.dictionary_0.Add(GEnum139.NoteLock, false);
		}
		GClass1187.editorControl_0.method_7(GClass1519.smethod_74());
		this.gclass1448_0 = new GClass1448(this.gclass1405_0);
		this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("editor-draw-newcombo-expand", (GEnum199)1, null), (GEnum196)8, GEnum275.TopLeft, (GEnum263)0, new GStruct84(50f, 80f), 2f, true, GStruct88.TransparentWhite, null);
		this.gclass1360_2.bool_1 = true;
		this.gclass1360_2.method_2(delegate(object sender, EventArgs e)
		{
			if (this.gclass1448_0.method_1())
			{
				this.gclass1448_0.Hide();
				return;
			}
			this.gclass1448_0.Show();
		});
		this.gclass1448_0.method_3(new EventHandler(this.method_49));
		this.gclass1405_0.method_11(this.gclass1360_2);
		this.gclass1360_1 = new GClass1360[]
		{
			new GClass1360(GClass1422.smethod_1("editor-draw-newcombo", (GEnum199)1, null), (GEnum196)8, GEnum275.TopLeft, (GEnum263)0, new GStruct84(50f, 80f), 1f, true, GStruct88.TransparentWhite, GEnum139.NewCombo),
			new GClass1360(GClass1422.smethod_1("editor-sound-whistle", (GEnum199)1, null), (GEnum196)8, GEnum275.TopLeft, (GEnum263)0, new GStruct84(50f, 140f), 1f, true, GStruct88.TransparentWhite, GEnum139.Whistle),
			new GClass1360(GClass1422.smethod_1("editor-sound-finish", (GEnum199)1, null), (GEnum196)8, GEnum275.TopLeft, (GEnum263)0, new GStruct84(50f, 180f), 1f, true, GStruct88.TransparentWhite, GEnum139.Finish),
			new GClass1360(GClass1422.smethod_1("editor-sound-clap", (GEnum199)1, null), (GEnum196)8, GEnum275.TopLeft, (GEnum263)0, new GStruct84(50f, 220f), 1f, true, GStruct88.TransparentWhite, GEnum139.Clap),
			new GClass1360(GClass1422.smethod_1("editor-draw-beatsnap", (GEnum199)1, null), (GEnum196)8, GEnum275.TopLeft, (GEnum263)0, new GStruct84(50f, 260f), 1f, true, GStruct88.TransparentWhite, GEnum139.GridSnap),
			new GClass1360(GClass1422.smethod_1("editor-draw-distsnap", (GEnum199)1, null), (GEnum196)8, GEnum275.TopLeft, (GEnum263)0, new GStruct84(50f, 320f), 1f, true, GStruct88.TransparentWhite, GEnum139.DistSnap),
			new GClass1360(GClass1422.smethod_1("editor-draw-lock", (GEnum199)1, null), (GEnum196)8, GEnum275.TopLeft, (GEnum263)0, new GStruct84(50f, 380f), 1f, true, GStruct88.TransparentWhite, GEnum139.NoteLock)
		};
		foreach (GClass1360 gclass4 in this.gclass1360_1)
		{
			gclass4.bool_1 = true;
			gclass4.method_2(delegate(object sender, EventArgs e)
			{
				if (!this.IsEditingSliderPath())
				{
					GEnum139 genum139_ = (GEnum139)((GClass1360)sender).object_0;
					this.method_29(genum139_);
				}
			});
			this.gclass1405_0.method_11(gclass4);
		}
		this.gclass1360_1[0].string_0 = GClass1311.smethod_0(GEnum116.EditorModeCompose_NewComboTooltip);
		this.gclass1360_1[1].string_0 = GClass1311.smethod_0(GEnum116.EditorModeCompose_WhistleTooltip);
		this.gclass1360_1[2].string_0 = GClass1311.smethod_0(GEnum116.EditorModeCompose_FinishTooltip);
		this.gclass1360_1[3].string_0 = GClass1311.smethod_0(GEnum116.EditorModeCompose_ClapTooltip);
		this.gclass1360_1[4].string_0 = GClass1311.smethod_0(GEnum116.EditorModeCompose_GridSnapTooltip);
		this.gclass1360_1[5].string_0 = GClass1311.smethod_0(GEnum116.EditorModeCompose_DistanceSnapTooltip);
		this.gclass1360_1[6].string_0 = GClass1311.smethod_0(GEnum116.EditorModeCompose_NoteLockTooltip);
		this.gclass1367_5 = new GClass1367(string.Empty, 10f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 50), 36f), GStruct84.Zero, 1f, true, GStruct88.White, true);
		this.gclass1367_5.bool_17 = false;
		this.gclass1367_5.method_62(true);
		this.gclass1367_5.bool_1 = true;
		this.gclass1367_5.method_2(new EventHandler(this.method_22));
		this.gclass1405_0.method_11(this.gclass1367_5);
		this.gclass1367_3 = new GClass1367("Sampleset", 10f, new GStruct84(2f, 84f), GStruct84.Zero, 0.97f, true, GStruct88.White, false);
		this.gclass1405_0.method_11(this.gclass1367_3);
		this.gclass1367_4 = new GClass1367("Additions", 10f, new GStruct84(2f, 109f), GStruct84.Zero, 0.97f, true, GStruct88.White, false);
		this.gclass1405_0.method_11(this.gclass1367_4);
		this.gclass1376_0 = new GClass1376(this.gclass1405_0, string.Empty, new GStruct84(0f, 94f), 52f, 0.98f, false, false);
		this.gclass1376_0.method_9("Auto", GEnum225.None);
		this.gclass1376_0.method_9("Normal", GEnum225.Normal);
		this.gclass1376_0.method_9("Soft", GEnum225.Soft);
		this.gclass1376_0.method_9("Drum", GEnum225.Drum);
		this.gclass1376_0.method_17(GEnum225.None, true);
		this.gclass1376_0.method_0(new EventHandler(this.method_33));
		this.gclass1376_1 = new GClass1376(this.gclass1405_0, string.Empty, new GStruct84(0f, 119f), 52f, 0.98f, false, false);
		this.gclass1376_1.method_9("Auto", GEnum225.None);
		this.gclass1376_1.method_9("Normal", GEnum225.Normal);
		this.gclass1376_1.method_9("Soft", GEnum225.Soft);
		this.gclass1376_1.method_9("Drum", GEnum225.Drum);
		this.gclass1376_1.method_17(GEnum225.None, true);
		this.gclass1376_1.method_0(new EventHandler(this.method_34));
		GClass1367 gclass5 = new GClass1367("Break", 16f, GStruct84.Zero, 1f, true, GStruct88.White);
		gclass5.method_8(true);
		this.gclass1367_6 = gclass5;
		this.gclass1405_0.method_11(this.gclass1367_6);
		base.CreateInterface();
	}

	// Token: 0x06002A73 RID: 10867 RVA: 0x000FDE58 File Offset: 0x000FC058
	internal override void Update()
	{
		GClass808.GClass775 gclass = new GClass808.GClass775();
		gclass.gclass808_0 = this;
		this.method_9();
		this.method_39();
		int num = (int)this.method_2().X;
		int num2 = (int)this.method_2().Y;
		float num3 = (float)num;
		float num4 = (float)num2;
		GClass1056 gclass2 = null;
		if (this.list_1.Count > 0)
		{
			num3 -= (float)((int)this.gstruct84_2.X);
			num4 -= (float)((int)this.gstruct84_2.Y);
			if (this.bool_16)
			{
				this.list_1.Sort();
			}
			gclass2 = this.list_1[0];
			if (this.gclass1058_1 != null && !this.gclass1058_1.method_2())
			{
				this.gclass1058_1 = null;
			}
		}
		else
		{
			this.gclass1058_1 = null;
		}
		float num5 = this.gclass1095_0.float_0 * 0.6f;
		this.bool_3 = GClass808.dictionary_0[GEnum139.GridSnap];
		if ((this.gclass572_0.bool_2 || this.gclass1056_0 != null) && this.gclass1058_2 == null && this.int_1 <= 0 && !this.gclass572_0.bool_10)
		{
			int int_ = GClass1519.int_4;
			if (this.list_1.Count > 0)
			{
				int_ = gclass2.int_0;
			}
			int num6 = this.gclass1095_0.list_3.BinarySearch(new GClass1082(this.gclass1095_0, int_ - 1));
			if (num6 < 0)
			{
				num6 = ~num6 - 1;
			}
			gclass.gclass1056_0 = ((num6 < 0 || this.gclass1095_0.list_3[num6] is GClass1063) ? null : this.gclass1095_0.list_3[num6]);
			if (gclass.gclass1056_0 != null)
			{
				GStruct84 gstruct = gclass.gclass1056_0.method_0();
				int num7 = gclass.gclass1056_0.int_1;
				GStruct84 gstruct2 = GStruct84.Normalize(new GStruct84(num3, num4) - gstruct);
				if (GClass808.dictionary_0[GEnum139.DistSnap])
				{
					GStruct84 gstruct3 = gstruct + gstruct2 * (float)(this.gclass1095_0.GetSliderVelocityAt(int_) * this.double_0 * (double)(int_ - num7) / 1000.0);
					if (GClass1187.gclass1387_0.method_23(gstruct3))
					{
						num3 = gstruct3.X;
						num4 = gstruct3.Y;
						if (gclass2 != null)
						{
							GStruct84 gstruct4 = gclass2.gstruct84_0 - gclass2.gstruct84_1;
							num3 -= gstruct4.X;
							num4 -= gstruct4.Y;
						}
						if (this.gclass1360_1[5].gstruct88_0 == GStruct88.Red)
						{
							this.gclass1360_1[5].method_38(GStruct88.White, 100, false, (GEnum264)0);
						}
						if (this.gclass572_0.bool_2 && this.list_1.Count > 0)
						{
							this.gclass1056_1 = gclass2;
						}
					}
					else if (!this.bool_5 && this.gclass572_0.genum133_0 == (GEnum133)2)
					{
						this.gclass1360_1[5].method_38(GStruct88.Red, 100, false, (GEnum264)0);
					}
					if (!GClass808.dictionary_0[GEnum139.GridSnap] && ((GClass1595.bool_2 && !GClass1595.bool_0) || (!GClass1595.bool_2 && GClass1595.bool_0)) && GClass1187.gclass1387_0.method_22(this.method_2()))
					{
						double num8 = Math.Atan2((double)(gstruct3.X - gstruct.X), (double)(gstruct3.Y - gstruct.Y)) * 180.0 / 3.141592653589793;
						Math.Abs(num8);
						int num9 = (int)(Math.Round(num8 / 45.0) * 45.0);
						if (Math.Abs(num8 - (double)num9) < 10.0)
						{
							num9 = -num9 + 90;
							float num10 = GStruct84.Distance(new GStruct84(num3, num4), gstruct);
							GStruct84 gstruct5 = new GStruct84((float)Math.Cos((double)num9 * 3.141592653589793 / 180.0), (float)Math.Sin((double)num9 * 3.141592653589793 / 180.0));
							num3 = gstruct.X + gstruct5.X * num10;
							num4 = gstruct.Y + gstruct5.Y * num10;
							this.gclass1612_0 = new GClass1612(GClass1187.gclass1387_0.method_16(gstruct), GClass1187.gclass1387_0.method_16(gstruct + gstruct5 * num10 * 2f));
							this.bool_3 = false;
						}
					}
					if (GStruct84.Distance(this.method_2(), gstruct) < num5)
					{
						num3 = gclass.gclass1056_0.method_0().X;
						num4 = gclass.gclass1056_0.method_0().Y;
						this.bool_3 = false;
					}
				}
				else
				{
					num5 = this.gclass1095_0.float_0 * 0.15f;
					if (this.list_1.Count > 0)
					{
						if (!this.bool_19)
						{
							float num11 = GStruct84.Distance(gclass2.gstruct84_1, gstruct);
							if ((!this.bool_20 || GStruct84.Distance(this.method_2(), gstruct) < num5) && num11 < num5)
							{
								num3 = gclass.gclass1056_0.method_0().X;
								num4 = gclass.gclass1056_0.method_0().Y;
								this.gstruct84_5 = new GStruct84((float)num, (float)num2);
								this.bool_19 = true;
								this.bool_3 = false;
							}
						}
						else if (GStruct84.Distance(this.method_2(), this.gstruct84_5) > 8f)
						{
							this.bool_19 = false;
						}
						else
						{
							num3 = gstruct.X;
							num4 = gstruct.Y;
							this.bool_3 = false;
						}
					}
					else
					{
						this.bool_20 = false;
						this.bool_19 = false;
					}
				}
			}
			else
			{
				this.bool_20 = false;
				this.bool_19 = false;
			}
			if (!this.gclass572_0.bool_2 || this.bool_5 || this.list_1.Count <= 0 || this.bool_19)
			{
				goto IL_8CC;
			}
			float num12 = this.gclass1095_0.float_0 * 0.15f;
			using (List<GClass1056>.Enumerator enumerator = this.list_1.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass808.GClass776 gclass3 = new GClass808.GClass776();
					gclass3.gclass775_0 = gclass;
					gclass3.gclass1056_0 = enumerator.Current;
					Predicate<GClass1056> predicate_ = new Predicate<GClass1056>(gclass3.method_0);
					GStruct84 gstruct6 = gclass3.gclass1056_0.gstruct84_1 - gclass2.gstruct84_1;
					int num13 = (int)(num3 + gstruct6.X);
					int num14 = (int)(num4 + gstruct6.Y);
					GClass1056 gclass4 = this.gclass1095_0.method_46(num13, num14, num12, true, predicate_);
					if (gclass4 != null)
					{
						if (GStruct84.Distance(gclass3.gclass1056_0.gstruct84_1, gclass4.gstruct84_1) < num12)
						{
							num3 = gclass4.gstruct84_1.X - gstruct6.X;
							num4 = gclass4.gstruct84_1.Y - gstruct6.Y;
							this.bool_3 = false;
							break;
						}
						if (GStruct84.Distance(gclass3.gclass1056_0.gstruct84_1, gclass4.method_1()) < num12)
						{
							num3 = gclass4.method_1().X - gstruct6.X;
							num4 = gclass4.method_1().Y - gstruct6.Y;
							this.bool_3 = false;
							break;
						}
					}
					else if (this.int_1 < 0 && gclass3.gclass1056_0.gstruct84_0 != gclass3.gclass1056_0.GetCurrentPosition())
					{
						GStruct84 gstruct7 = gclass3.gclass1056_0.GetCurrentPosition() - gclass3.gclass1056_0.gstruct84_0;
						num13 += (int)gstruct7.X;
						num14 += (int)gstruct7.Y;
						gclass4 = this.gclass1095_0.method_46(num13, num14, num12, true, predicate_);
						if (gclass4 != null)
						{
							if (GStruct84.Distance(gclass3.gclass1056_0.method_1(), gclass4.gstruct84_1) < num12)
							{
								num3 = gclass4.gstruct84_1.X - gstruct6.X - gstruct7.X;
								num4 = gclass4.gstruct84_1.Y - gstruct6.Y - gstruct7.Y;
								this.bool_3 = false;
								break;
							}
							if (GStruct84.Distance(gclass3.gclass1056_0.method_1(), gclass4.method_1()) < num12)
							{
								num3 = gclass4.method_1().X - gstruct6.X - gstruct7.X;
								num4 = gclass4.method_1().Y - gstruct6.Y - gstruct7.Y;
								this.bool_3 = false;
								break;
							}
						}
					}
				}
				goto IL_8CC;
			}
		}
		if (this.gclass1360_1[5].gstruct88_0 == GStruct88.Red)
		{
			this.gclass1360_1[5].method_38(GStruct88.White, 100, false, (GEnum264)0);
		}
		IL_8CC:
		if (this.bool_3)
		{
			num3 = (float)this.gclass806_0.method_3(num3);
			num4 = (float)this.gclass806_0.method_3(num4);
		}
		bool flag3;
		if (this.gclass572_0.bool_2)
		{
			GEnum133 genum133_ = this.gclass572_0.genum133_0;
			if (genum133_ != (GEnum133)1)
			{
				if (genum133_ == (GEnum133)2)
				{
					if (this.bool_5)
					{
						this.gstruct84_1 = this.method_1();
						GStruct83 gstruct8 = new GStruct83((int)Math.Min(this.gstruct84_0.X, this.gstruct84_1.X), (int)Math.Min(this.gstruct84_0.Y, this.gstruct84_1.Y), (int)Math.Abs(this.gstruct84_1.X - this.gstruct84_0.X), (int)Math.Abs(this.gstruct84_1.Y - this.gstruct84_0.Y));
						foreach (GClass1056 gclass5 in this.gclass1095_0.list_3.FindAll((GClass1056 gclass1056_0) => gclass1056_0.IsActive()))
						{
							if (gstruct8.Contains((int)GClass1187.gclass1387_0.method_14((float)((int)gclass5.gstruct84_0.X)), (int)GClass1187.gclass1387_0.method_15((float)((int)gclass5.gstruct84_0.Y))))
							{
								this.SelectObject(gclass5);
							}
							else
							{
								this.method_19(gclass5);
							}
						}
						if (this.list_1.Count == 0)
						{
							this.method_43();
						}
					}
					else if (this.gclass1058_0 != null && this.gclass1058_0 != this.gclass1058_2 && this.int_1 >= 0)
					{
						GStruct84 gstruct84_ = new GStruct84(num3, num4);
						GStruct84 gstruct9 = this.gclass1058_0.list_5[this.int_1];
						if (!this.gclass902_0.method_4())
						{
							this.gclass902_0.method_14((GEnum142)0, (GEnum141)12, null);
							this.gclass902_0.method_27(this.gclass1058_0, this.int_1);
							if (!this.bool_15)
							{
								this.gclass902_0.bool_6 = true;
							}
						}
						if (gstruct84_ != gstruct9)
						{
							this.gclass572_0.bool_12 = true;
							this.bool_8 = true;
							this.gclass1058_0.method_17(gstruct84_, this.int_1);
						}
					}
					else if (this.list_1.Count > 0 && this.gclass1056_1 != null)
					{
						this.MoveSelectionTo(num3, num4, false);
					}
				}
			}
			else
			{
				this.int_3 = this.gclass572_0.method_94(GClass1328.gstruct82_0.X);
				this.method_57(this.int_3, this.gclass572_0.int_5, this.gclass572_0.int_6);
				if (this.bool_7)
				{
					if (this.gclass1056_1 != null)
					{
						GClass634 gclass6 = this.gclass572_0.method_9(this.gclass1056_1.int_1);
						if (this.gclass1056_1.HasObjectType(GEnum165.Slider))
						{
							GClass1058 gclass7 = (GClass1058)this.gclass1056_1;
							int num15 = gclass7.int_1;
							gclass7.method_14(this.int_3);
							if (gclass7.int_1 != num15)
							{
								this.bool_8 = true;
								this.gclass1056_1 = gclass7;
								this.gclass1095_0.method_0(true);
							}
							else
							{
								gclass6 = null;
							}
						}
						else if (this.gclass1056_1.HasObjectType(GEnum165.Spinner))
						{
							int num16 = this.gclass572_0.gclass813_0.method_26((double)this.int_3);
							if (num16 > this.gclass1056_1.int_0)
							{
								this.bool_8 = true;
								this.gclass1056_1.SetEndTime(num16);
							}
							else
							{
								gclass6 = null;
							}
						}
						else
						{
							gclass6 = null;
						}
						if (gclass6 != null)
						{
							this.gclass572_0.bool_12 = true;
							gclass6.method_9(true, true);
							this.gclass572_0.bool_12 = false;
						}
						this.gclass1056_1.Update();
					}
					else if (this.gclass634_0 != null)
					{
						this.ClearSelection();
						this.gclass572_0.bool_12 = true;
					}
				}
				else
				{
					if (this.bool_5)
					{
						int num17 = Math.Min(Math.Max(this.gclass572_0.int_5, this.int_3), this.gclass572_0.int_6);
						HashSet<GClass1056> hashSet = new HashSet<GClass1056>(this.list_1);
						using (List<GClass1056>.Enumerator enumerator2 = this.gclass1095_0.list_3.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								GClass1056 gclass8 = enumerator2.Current;
								bool flag = hashSet.Contains(gclass8);
								if ((gclass8.int_0 >= this.int_2 && gclass8.int_0 <= num17) || (gclass8.int_0 <= this.int_2 && gclass8.int_0 >= num17) || (gclass8.int_1 >= this.int_2 && gclass8.int_1 <= num17) || (gclass8.int_1 <= this.int_2 && gclass8.int_1 >= num17))
								{
									if (!flag || this.genum130_0 != (GClass808.GEnum130)0)
									{
										this.SelectObject(gclass8);
									}
								}
								else if (flag)
								{
									this.method_19(gclass8);
								}
							}
							goto IL_1625;
						}
					}
					if (this.list_1.Count > 0 && this.gclass1056_1 != null)
					{
						GClass808.GClass774 gclass9 = new GClass808.GClass774();
						int num18 = this.gclass572_0.method_94(GClass1328.gstruct82_0.X);
						num18 = (GClass1595.bool_2 ? (num18 - this.int_0) : this.gclass572_0.gclass813_0.method_26((double)(num18 - this.int_0)));
						gclass9.int_0 = num18 - this.gclass1056_1.int_0;
						bool flag2 = true;
						int i = 0;
						while (i < this.list_1.Count)
						{
							GClass1056 gclass10 = this.list_1[i];
							if (gclass10.int_0 + gclass9.int_0 >= 0 && gclass10.int_0 + gclass9.int_0 < GClass1519.smethod_8())
							{
								i++;
							}
							else
							{
								flag2 = false;
								IL_ED1:
								if (flag2 && !GClass808.dictionary_0[GEnum139.NoteLock] && gclass9.int_0 != 0)
								{
									this.bool_8 = true;
									this.list_1.ForEach(new Action<GClass1056>(gclass9.method_0));
									this.gclass1095_0.method_0(true);
									this.gclass572_0.bool_12 = true;
									this.gclass572_0.method_16(gclass9.int_0 > 0, false, true, true);
									goto IL_1625;
								}
								goto IL_1625;
							}
						}
						goto IL_ED1;
					}
				}
			}
		}
		else
		{
			this.int_1 = -1;
			if (this.gclass1058_0 != null)
			{
				if (this.genum130_0 == (GClass808.GEnum130)0)
				{
					for (int j = 0; j < this.gclass1058_0.list_5.Count; j++)
					{
						if (GStruct84.Distance(this.method_2(), this.gclass1058_0.list_5[j]) < 4f)
						{
							this.int_1 = j;
							break;
						}
					}
				}
				if (this.int_1 >= 0)
				{
					this.gclass572_0.bool_9 = true;
				}
				else if (this.gclass572_0.bool_9 && this.gclass572_0.genum136_0 == (GEnum136)1)
				{
					this.gclass1058_0 = null;
				}
			}
			this.method_8(new GStruct84(num3, num4));
			num3 = (float)((int)num3);
			num4 = (float)((int)num4);
			switch (this.genum130_0)
			{
			case (GClass808.GEnum130)1:
			case (GClass808.GEnum130)2:
			case (GClass808.GEnum130)4:
				if (this.genum130_0 == (GClass808.GEnum130)2 && this.gclass1058_2 != null)
				{
					this.gclass902_0.method_14((GEnum142)0, (GEnum141)14, null);
					this.gclass902_0.method_22(this.gclass1058_2, false);
					int num19 = this.gclass1058_2.int_1;
					this.gclass1058_2.method_13(GClass1519.int_4);
					this.gstruct84_3 = new GStruct84(num3, num4);
					int count = this.gclass1058_2.list_5.Count;
					if (count > 1 && this.gstruct84_3 != this.gclass1058_2.list_5[count - 1])
					{
						this.gclass902_0.method_14((GEnum142)0, (GEnum141)10, null);
						this.gclass902_0.method_27(this.gclass1058_2, count - 1);
					}
					this.gclass1058_2.method_16(this.gstruct84_3);
					this.gclass1058_2.Update();
					if (num19 != this.gclass1058_2.int_1)
					{
						this.gclass572_0.bool_12 = true;
						this.gclass572_0.bool_13 = true;
					}
				}
				else
				{
					if (this.gclass1056_1 != null)
					{
						if (GStruct84.Distance(this.method_2(), this.gclass1056_1.gstruct84_1) < num5)
						{
							num3 = this.gclass1056_1.gstruct84_1.X;
							num4 = this.gclass1056_1.gstruct84_1.Y;
						}
						else if (GStruct84.Distance(this.method_2(), this.gclass1056_1.method_1()) < num5)
						{
							num3 = this.gclass1056_1.method_1().X;
							num4 = this.gclass1056_1.method_1().Y;
						}
					}
					GStruct84 gstruct10 = new GStruct84(num3, num4);
					if (GClass1187.gclass1387_0.method_23(gstruct10))
					{
						this.gclass1056_0 = new GClass1076(this.gclass1095_0, gstruct10, GClass1519.int_4, GClass808.dictionary_0[GEnum139.NewCombo] || this.method_61(), false, false, false, 0)
						{
							bool_1 = true,
							bool_5 = true
						};
						if (this.gclass572_0.genum149_0 == GEnum149.Taiko)
						{
							GStruct88 gstruct11 = new GStruct88(235, 69, 44);
							GStruct88 gstruct12 = new GStruct88(67, 142, 172);
							GStruct88 gstruct13 = new GStruct88(252, 184, 6);
							if (this.genum130_0 == (GClass808.GEnum130)1)
							{
								if (!GClass808.dictionary_0[GEnum139.Whistle] && !GClass808.dictionary_0[GEnum139.Clap])
								{
									this.gclass1056_0.list_1[0].list_0[1].gstruct88_0 = gstruct11;
									this.gclass1056_0.list_1[0].list_0[1].gstruct88_1 = gstruct11;
									this.gclass1056_0.list_1[0].gstruct88_0 = gstruct11;
									this.gclass1056_0.list_1[1].gstruct88_0 = gstruct11;
								}
								else
								{
									this.gclass1056_0.list_1[0].list_0[1].gstruct88_0 = gstruct12;
									this.gclass1056_0.list_1[0].list_0[1].gstruct88_1 = gstruct12;
									this.gclass1056_0.list_1[0].gstruct88_0 = gstruct12;
									this.gclass1056_0.list_1[1].gstruct88_0 = gstruct12;
								}
							}
							else if (this.genum130_0 == (GClass808.GEnum130)2)
							{
								this.gclass1056_0.list_1[0].list_0[1].gstruct88_0 = gstruct13;
								this.gclass1056_0.list_1[0].list_0[1].gstruct88_1 = gstruct13;
								this.gclass1056_0.list_1[0].gstruct88_0 = gstruct13;
								this.gclass1056_0.list_1[1].gstruct88_0 = gstruct13;
							}
						}
						this.gclass1095_0.AddHitObject(this.gclass1056_0, false, true);
						this.gclass1095_0.method_0(false);
					}
				}
				break;
			case (GClass808.GEnum130)3:
				if (this.gclass1063_0 != null)
				{
					int num20 = this.gclass572_0.method_95() + (int)GClass1519.smethod_75();
					if (this.gclass1063_0.int_1 != num20 && num20 > this.gclass1063_0.int_0)
					{
						this.gclass1063_0.SetEndTime(Math.Max(this.gclass1063_0.int_0 + 1, num20));
						this.gclass572_0.bool_12 = true;
						this.gclass572_0.bool_13 = true;
					}
				}
				else
				{
					this.gclass1056_0 = new GClass1063(this.gclass1095_0, GClass1519.int_4, GClass1519.int_4, this.method_28());
					foreach (GClass1360 gclass11 in this.gclass1056_0.list_1)
					{
						gclass11.float_2 = 0.4f;
						if (gclass11.genum275_0 == GEnum275.TopLeft)
						{
							gclass11.list_0.Clear();
						}
					}
					this.gclass1056_0.bool_1 = true;
					this.gclass1056_0.bool_5 = true;
					this.gclass1095_0.AddHitObject(this.gclass1056_0, false, true);
				}
				break;
			}
			this.bool_7 = false;
			if (this.gclass572_0.bool_10)
			{
				if (this.gclass1056_1 != null)
				{
					if (this.list_1.Count <= 1 && (this.gclass1056_1.HasObjectType(GEnum165.Slider) || this.gclass1056_1.HasObjectType(GEnum165.Spinner)))
					{
						this.bool_7 = (Math.Abs((float)GClass1328.gstruct82_0.X - this.gclass572_0.method_93((double)this.gclass1056_1.int_1)) < 6f);
					}
				}
				else
				{
					this.bool_7 = (this.method_4(out flag3) != null);
				}
			}
			if (this.bool_7)
			{
				GClass1340.smethod_26(Cursors.SizeWE);
			}
			else if (this.genum130_0 != (GClass808.GEnum130)0 && GClass1187.gclass1387_0.method_23(this.method_2()))
			{
				GClass1340.smethod_26(Cursors.Cross);
				if (this.list_1.Count > 0)
				{
					this.ClearSelection();
				}
			}
			else
			{
				GClass1340.smethod_25();
			}
		}
		IL_1625:
		if (this.list_1.Count == 1 && this.list_1[0].HasObjectType(GEnum165.Slider))
		{
			this.gclass1058_1 = (GClass1058)this.list_1[0];
			this.gclass1058_0 = this.gclass1058_1;
		}
		else if (this.gclass1058_2 != null)
		{
			this.gclass1058_1 = this.gclass1058_2;
			this.gclass1058_0 = this.gclass1058_2;
		}
		else if (this.gclass1056_1 != null && this.gclass1056_1.HasObjectType(GEnum165.Slider))
		{
			this.gclass1058_0 = (GClass1058)this.gclass1056_1;
		}
		else
		{
			this.gclass1058_1 = null;
			this.gclass1058_0 = this.gclass1058_1;
		}
		if (this.bool_16)
		{
			this.list_1.Sort();
			this.method_51();
			this.method_52();
			this.method_53();
		}
		if (this.gclass572_0.bool_9)
		{
			this.gclass572_0.genum136_0 = (GEnum136)2;
		}
		else if (this.gclass572_0.bool_10)
		{
			this.gclass572_0.genum136_0 = (GEnum136)1;
		}
		else if (this.gclass572_0.bool_11)
		{
			this.gclass572_0.genum136_0 = (GEnum136)3;
		}
		else
		{
			this.gclass572_0.genum136_0 = (GEnum136)0;
		}
		this.gclass1095_0.method_57();
		if (this.gclass634_0 == null)
		{
			this.gclass572_0.method_15(true);
		}
		else
		{
			this.bool_8 |= this.gclass572_0.method_14(this.gclass634_0, this.bool_10, this.gclass572_0.gclass813_0.method_26((double)this.int_3));
		}
		this.gstruct84_4 = new GStruct84(num3, num4);
		if (GClass1187.bool_4)
		{
			this.UpdateInfoText();
		}
		bool flag4 = false;
		flag3 = false;
		this.bool_15 = flag4;
		this.bool_16 = false;
	}

	// Token: 0x06002A74 RID: 10868 RVA: 0x000FF6A0 File Offset: 0x000FD8A0
	internal override void Activate()
	{
		this.gclass902_0.method_19(false, false);
		this.gclass902_0.bool_8 = true;
		GClass1187.gclass1387_0.method_11(1f, false);
		this.gclass572_0.int_7 = 12;
		this.gclass1401_0.method_6(true);
		this.gclass1401_0.method_6(true);
		base.Activate();
		this.gclass902_0.bool_8 = false;
	}

	// Token: 0x06002A75 RID: 10869 RVA: 0x00020973 File Offset: 0x0001EB73
	internal override void Deactivate()
	{
		this.int_1 = -1;
		this.method_65();
		this.ClearSelection();
		GClass1328.smethod_18();
		this.gclass1401_0.method_6(false);
		base.Deactivate();
	}

	// Token: 0x06002A76 RID: 10870 RVA: 0x000FF710 File Offset: 0x000FD910
	internal override void Dispose()
	{
		GClass1486.gclass1492_3.SetValue(this.double_0);
		if (GClass808.dictionary_0 != null)
		{
			GClass1486.gclass1491_62.method_1(GClass808.dictionary_0[GEnum139.DistSnap]);
		}
		if (this.gclass1448_0 != null)
		{
			this.gclass1448_0.Dispose();
		}
		GClass1376 gclass = this.gclass1376_0;
		if (gclass != null)
		{
			gclass.method_16();
		}
		GClass1376 gclass2 = this.gclass1376_1;
		if (gclass2 != null)
		{
			gclass2.method_16();
		}
		GClass1595.smethod_3(new GClass1595.GDelegate113(this.method_13));
		this.method_21();
		if (this.gclass1095_1 != null)
		{
			this.gclass1095_1.Dispose();
			this.gclass1095_1 = null;
		}
		base.Dispose();
	}

	// Token: 0x06002A77 RID: 10871 RVA: 0x000FF7B8 File Offset: 0x000FD9B8
	internal override void Draw()
	{
		base.Draw();
		if (this.bool_5)
		{
			GEnum133 genum133_ = this.gclass572_0.genum133_0;
			if (genum133_ != (GEnum133)1)
			{
				if (genum133_ == (GEnum133)2)
				{
					this.method_11();
				}
			}
			else
			{
				this.method_12();
			}
		}
		if (this.gclass1612_0 != null)
		{
			GClass1187.gclass1382_0.method_1();
			GStruct88 white = GStruct88.White;
			int num = Math.Abs(GClass1187.int_2 % 600 - 300);
			byte byte_ = (byte)(255f * ((float)num / 300f));
			GClass1187.gclass1382_0.method_2(this.gclass1612_0.gstruct84_0, new GStruct88(white.R, white.G, white.B, byte_));
			GClass1187.gclass1382_0.method_2(this.gclass1612_0.gstruct84_1, new GStruct88(white.R, white.G, white.B, 0));
			GClass1187.gclass1382_0.method_3();
			this.gclass1612_0 = null;
		}
		if (this.gclass1058_0 != null && (this.genum130_0 == (GClass808.GEnum130)0 || this.gclass1058_2 != null))
		{
			GClass1187.gclass1383_0.method_0();
			for (int i = 0; i < this.gclass1058_0.list_5.Count; i++)
			{
				bool flag = i > 0 && this.gclass1058_0.list_5[i] == this.gclass1058_0.list_5[i - 1];
				GStruct84 gstruct = GClass1187.gclass1387_0.method_16(this.gclass1058_0.list_5[i]);
				GClass1187.gclass1383_0.method_1(gstruct - GStruct84.One * 4f, gstruct + GStruct84.One * 4f, GClass808.gstruct88_1);
				GClass1187.gclass1383_0.method_1(gstruct - GStruct84.One * 3f, gstruct + GStruct84.One * 3f, flag ? GClass808.gstruct88_3 : ((i == this.int_1) ? GClass808.gstruct88_2 : GClass808.gstruct88_0));
			}
			GClass1187.gclass1383_0.method_2();
			GClass1187.gclass1382_0.method_1();
			for (int j = 1; j < this.gclass1058_0.list_5.Count; j++)
			{
				GClass1187.gclass1382_0.method_2(GClass1187.gclass1387_0.method_16(this.gclass1058_0.list_5[j - 1]), (j - 1 == this.int_1) ? GClass808.gstruct88_2 : GClass808.gstruct88_0);
				GClass1187.gclass1382_0.method_2(GClass1187.gclass1387_0.method_16(this.gclass1058_0.list_5[j]), (j == this.int_1) ? GClass808.gstruct88_2 : GClass808.gstruct88_0);
			}
			GClass1187.gclass1382_0.method_3();
		}
	}

	// Token: 0x06002A78 RID: 10872 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void OnReferenceBeatmapChanged()
	{
	}

	// Token: 0x06002A79 RID: 10873 RVA: 0x0002099F File Offset: 0x0001EB9F
	private bool method_3()
	{
		return this.int_1 >= 0 && this.gclass1058_1 != null && this.gclass1058_2 == null;
	}

	// Token: 0x06002A7A RID: 10874 RVA: 0x000FFA94 File Offset: 0x000FDC94
	private GClass634 method_4(out bool bool_22)
	{
		bool_22 = false;
		GClass634 gclass = this.gclass629_0 as GClass634;
		if (gclass == null)
		{
			return null;
		}
		if (this.gclass572_0.method_94((int)GClass1340.smethod_20().X - 8) <= gclass.int_2)
		{
			return gclass;
		}
		if (this.gclass572_0.method_94((int)GClass1340.smethod_20().X + 8) >= gclass.int_0)
		{
			bool_22 = true;
			return gclass;
		}
		return null;
	}

	// Token: 0x06002A7B RID: 10875 RVA: 0x000FFB00 File Offset: 0x000FDD00
	internal override bool HandleDragStart()
	{
		if (this.bool_11)
		{
			return true;
		}
		this.bool_13 = true;
		this.bool_8 = false;
		this.bool_9 = false;
		this.gclass634_0 = null;
		this.gstruct84_0 = (this.gstruct84_1 = GClass1328.gstruct84_0);
		if (this.gclass572_0.bool_10 && this.int_1 < 0)
		{
			this.gclass572_0.genum133_0 = (GEnum133)1;
			int num = this.gclass572_0.method_94(GClass1328.gstruct82_0.X);
			this.gclass634_0 = this.method_4(out this.bool_10);
			if (this.gclass1056_1 != null)
			{
				this.gclass902_0.method_18((GEnum142)0, null);
				if (this.bool_7)
				{
					if (this.gclass1058_1 != null)
					{
						this.gclass902_0.method_12((GEnum141)14, (GEnum140)0);
						this.gclass902_0.method_22(this.gclass1058_1, false);
					}
					else
					{
						this.gclass902_0.method_12((GEnum141)7, (GEnum140)0);
						this.gclass902_0.method_22(this.gclass1056_1, false);
					}
					this.bool_9 = true;
				}
				else if (this.list_1.Count > 0)
				{
					this.gclass902_0.method_12((GEnum141)0, (GEnum140)0);
					this.gclass902_0.method_12((GEnum141)7, (GEnum140)256);
					this.gclass902_0.method_20<GClass1056>(this.list_1);
					this.bool_9 = true;
				}
				this.int_0 = num - this.gclass1056_1.int_0;
			}
			else if (this.gclass634_0 != null)
			{
				this.gclass902_0.method_18((GEnum142)2, null);
				this.gclass902_0.method_12((GEnum141)0, (GEnum140)2304);
				this.gclass902_0.method_22(this.gclass634_0, false);
				this.bool_9 = true;
				if (this.bool_10)
				{
					this.gclass572_0.int_9 = this.gclass634_0.int_0 - (5000 - this.gclass634_0.method_4(this.gclass1095_0.method_45(this.gclass634_0).int_0));
				}
				else
				{
					this.gclass572_0.int_9 = this.gclass634_0.int_2 + (5000 - this.gclass634_0.method_3(this.gclass1095_0.method_44(this.gclass634_0).int_1));
				}
				this.int_0 = num - (this.bool_10 ? this.gclass634_0.int_0 : this.gclass634_0.int_2);
			}
			else
			{
				this.int_2 = (this.int_3 = num);
				this.bool_5 = true;
				this.ClearSelection();
			}
			this.bool_13 = false;
			return true;
		}
		if (this.int_1 < 0 && this.gclass1056_1 == null && (!this.gclass572_0.bool_9 || this.gclass572_0.bool_11))
		{
			this.bool_13 = false;
			return false;
		}
		this.gclass572_0.genum133_0 = (GEnum133)2;
		this.bool_5 = true;
		if (this.gclass1058_2 != null)
		{
			this.bool_5 = false;
		}
		else if (this.int_1 >= 0)
		{
			this.bool_5 = false;
			this.gclass902_0.method_14((GEnum142)0, (GEnum141)12, null);
			this.gclass902_0.method_27(this.gclass1058_0, this.int_1);
			this.gclass902_0.bool_6 = true;
			this.bool_9 = true;
		}
		else if (this.gclass1063_0 == null)
		{
			this.bool_5 = (this.gclass1056_1 == null || this.gclass1056_1.HasObjectType(GEnum165.Spinner));
			if (GClass808.dictionary_0[GEnum139.NoteLock])
			{
				return true;
			}
			if (this.gclass1056_1 != null && !this.gclass1056_1.HasObjectType(GEnum165.Spinner) && this.gclass1056_1.method_2())
			{
				if (this.list_1.Find((GClass1056 gclass1056_0) => !gclass1056_0.HasObjectType(GEnum165.Spinner)) != null)
				{
					this.gstruct84_2 = this.method_2() - this.list_1[0].gstruct84_0;
					this.gclass902_0.method_16<GClass1056>((GEnum142)0, (GEnum141)1, this.list_1);
					this.bool_9 = true;
				}
			}
		}
		this.bool_13 = false;
		return true;
	}

	// Token: 0x06002A7C RID: 10876 RVA: 0x000FFF0C File Offset: 0x000FE10C
	internal override void HandleDragEnd()
	{
		this.bool_13 = true;
		this.bool_5 = false;
		this.gstruct84_2 = GStruct84.Zero;
		this.int_0 = this.gclass572_0.method_94(GClass1328.gstruct82_0.X);
		this.int_1 = -1;
		this.gclass902_0.bool_6 = false;
		if (this.bool_8)
		{
			this.gclass572_0.method_11(true);
			this.gclass902_0.method_19(false, false);
			if (this.gclass572_0.genum133_0 == (GEnum133)2)
			{
				this.gclass1095_0.method_0(true);
				if (this.gclass1058_1 != null && this.gclass1058_1.list_4.Count > 0)
				{
					this.gclass1058_1.list_4[0].OnSelected();
				}
			}
		}
		else if (this.bool_9)
		{
			this.gclass902_0.method_19(true, false);
		}
		this.bool_8 = false;
		this.bool_9 = false;
		this.gclass634_0 = null;
		if (!this.bool_12)
		{
			this.bool_11 = false;
		}
		this.bool_13 = false;
		base.HandleDragEnd();
	}

	// Token: 0x06002A7D RID: 10877 RVA: 0x00100014 File Offset: 0x000FE214
	internal void method_5(bool bool_22)
	{
		if (bool_22)
		{
			this.gclass902_0.bool_6 = false;
			this.bool_15 = true;
		}
		if (this.gclass902_0.bool_6)
		{
			if (this.method_3())
			{
				this.gclass902_0.method_17((GEnum142)0, (GEnum141)13, this.gclass1058_1);
				this.gclass902_0.method_10((GEnum142)0, false);
				return;
			}
		}
		else
		{
			this.gclass572_0.method_11(true);
			this.gclass902_0.method_19(false, false);
		}
	}

	// Token: 0x06002A7E RID: 10878 RVA: 0x00100088 File Offset: 0x000FE288
	internal void method_6(bool bool_22)
	{
		if (!this.bool_12 && this.gclass572_0.bool_2 && !this.bool_13 && this.gclass572_0.genum133_0 - (GEnum133)1 <= 1 && ((!this.bool_5 && !this.method_3()) || (this.bool_5 && bool_22)))
		{
			this.bool_12 = true;
		}
	}

	// Token: 0x06002A7F RID: 10879 RVA: 0x001000E4 File Offset: 0x000FE2E4
	private void method_7()
	{
		this.gstruct84_2 = GStruct84.Zero;
		this.int_0 = this.gclass572_0.method_94(GClass1328.gstruct82_0.X);
		this.int_2 = (this.int_3 = this.int_0);
	}

	// Token: 0x06002A80 RID: 10880 RVA: 0x0010012C File Offset: 0x000FE32C
	private void method_8(GStruct84 gstruct84_6)
	{
		GStruct84 gstruct = GClass1328.gstruct84_0;
		int num = (int)this.method_2().X;
		int num2 = (int)this.method_2().Y;
		int num3 = (int)gstruct84_6.X;
		int num4 = (int)gstruct84_6.Y;
		GClass1056 gclass = null;
		if (this.gclass572_0.bool_10)
		{
			int num5 = this.gclass572_0.method_94(GClass1328.gstruct82_0.X);
			GClass629 gclass2 = null;
			foreach (GClass634 gclass3 in this.gclass572_0.gclass635_0.list_0)
			{
				if (num5 > gclass3.int_2 && num5 < gclass3.int_0)
				{
					gclass2 = gclass3;
					break;
				}
			}
			this.gclass629_0 = gclass2;
			if (this.gclass1058_2 != null)
			{
				goto IL_333;
			}
			double num6 = 1000.0;
			using (List<GClass1357>.Enumerator enumerator2 = this.gclass572_0.gclass1405_4.list_2.FindAll(new Predicate<GClass1357>(GClass808.GClass773.Instance.method_1)).GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					GClass1357 gclass4 = enumerator2.Current;
					GClass1360 gclass5 = (GClass1360)gclass4;
					GClass1056 gclass6 = (GClass1056)gclass5.object_0;
					double num7 = (double)GStruct84.Distance(gstruct, gclass5.gstruct84_1 * GClass1187.gclass1433_0.method_2());
					bool flag = num5 > gclass6.int_0 && num5 < gclass6.int_1;
					bool flag2 = this.list_1.Contains(gclass6);
					if ((num7 < (double)((float)gclass5.int_3 * gclass5.float_2 * GClass1187.gclass1433_0.method_2() / 5f) && (num7 < num6 || flag2)) || flag)
					{
						num6 = num7;
						gclass = gclass6;
						if (flag2)
						{
							break;
						}
					}
				}
				goto IL_333;
			}
		}
		foreach (GClass1056 gclass7 in this.list_1)
		{
			if (GStruct84.Distance(this.method_2(), gclass7.gstruct84_0) < this.gclass1095_0.float_0)
			{
				gclass = gclass7;
			}
			if (gclass7.HasObjectType(GEnum165.Slider) && gclass7.IsActive())
			{
				GClass1058 gclass8 = gclass7 as GClass1058;
				if (gclass8.list_6 != null)
				{
					foreach (GClass1612 gclass9 in gclass8.list_6)
					{
						if (GStruct84.Distance(this.method_2(), gclass9.gstruct84_0) < this.gclass1095_0.float_0)
						{
							gclass = gclass7;
							break;
						}
					}
				}
			}
			if (gclass != null)
			{
				break;
			}
		}
		if (gclass == null)
		{
			gclass = ((this.genum130_0 == (GClass808.GEnum130)0) ? this.gclass1095_0.method_46(num, num2, this.gclass1095_0.float_0 * 0.8f, false, null) : ((!GClass808.dictionary_0[GEnum139.DistSnap]) ? this.gclass1095_0.method_48((float)num3, (float)num4, false, this.gclass1095_0.float_0 * 0.8f) : this.gclass1095_0.method_48((float)num, (float)num2, false, this.gclass1095_0.float_0 * 0.5f)));
		}
		IL_333:
		this.gclass1056_1 = gclass;
	}

	// Token: 0x06002A81 RID: 10881 RVA: 0x001004A8 File Offset: 0x000FE6A8
	private void method_9()
	{
		if (this.bool_11)
		{
			this.gclass572_0.bool_2 = false;
		}
		if (this.bool_12)
		{
			this.gclass572_0.method_52();
			this.method_7();
			this.method_8(this.method_1());
			this.bool_5 = (this.gclass1056_1 == null || (!this.gclass1056_1.method_2() && this.int_1 < 0));
			if (this.bool_14 && this.bool_5)
			{
				this.bool_11 = true;
				this.bool_14 = false;
			}
			this.bool_12 = false;
		}
	}

	// Token: 0x06002A82 RID: 10882 RVA: 0x000209BD File Offset: 0x0001EBBD
	private void method_10()
	{
		this.gclass1056_1 = null;
		this.gclass1058_0 = null;
	}

	// Token: 0x06002A83 RID: 10883 RVA: 0x00100540 File Offset: 0x000FE740
	private void method_11()
	{
		if (!(this.gstruct84_0 == this.gstruct84_1))
		{
			GStruct88 gstruct = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 180);
			GStruct84 gstruct2 = new GStruct84(this.gstruct84_1.X, this.gstruct84_0.Y);
			GStruct84 gstruct3 = new GStruct84(this.gstruct84_0.X, this.gstruct84_1.Y);
			GClass1187.gclass1382_0.method_1();
			GClass1187.gclass1382_0.method_2(this.gstruct84_0, gstruct);
			GClass1187.gclass1382_0.method_2(gstruct2, gstruct);
			GClass1187.gclass1382_0.method_2(gstruct2, gstruct);
			GClass1187.gclass1382_0.method_2(this.gstruct84_1, gstruct);
			GClass1187.gclass1382_0.method_2(this.gstruct84_1, gstruct);
			GClass1187.gclass1382_0.method_2(gstruct3, gstruct);
			GClass1187.gclass1382_0.method_2(gstruct3, gstruct);
			GClass1187.gclass1382_0.method_2(this.gstruct84_0, gstruct);
			GClass1187.gclass1382_0.method_3();
			GClass1187.gclass1383_0.method_0();
			GClass1187.gclass1383_0.method_1(this.gstruct84_0, this.gstruct84_1, this.gstruct88_4);
			GClass1187.gclass1383_0.method_2();
		}
	}

	// Token: 0x06002A84 RID: 10884 RVA: 0x00100670 File Offset: 0x000FE870
	private void method_12()
	{
		if (this.int_2 != this.int_3)
		{
			float num = Math.Max((float)this.gclass572_0.gstruct83_2.GetLeft(), this.gclass572_0.method_93((double)Math.Min(this.int_2, this.int_3)));
			float num2 = Math.Min((float)this.gclass572_0.gstruct83_2.GetRight(), this.gclass572_0.method_93((double)Math.Max(this.int_2, this.int_3)));
			if (num != num2)
			{
				GClass1187.gclass1383_0.method_0();
				GClass1187.gclass1383_0.method_1(new GStruct84(num, (float)this.gclass572_0.gstruct83_2.GetTop()), new GStruct84(num2, (float)this.gclass572_0.gstruct83_2.GetBottom()), this.gstruct88_5);
				GClass1187.gclass1383_0.method_2();
			}
		}
	}

	// Token: 0x06002A85 RID: 10885 RVA: 0x000209CD File Offset: 0x0001EBCD
	internal override bool IsInputEnabled()
	{
		return base.IsInputEnabled();
	}

	// Token: 0x06002A86 RID: 10886 RVA: 0x000209D5 File Offset: 0x0001EBD5
	internal override void SetInputEnabled(bool bool_22)
	{
		base.SetInputEnabled(bool_22);
		this.gclass1095_0.gclass1405_0.bool_6 = bool_22;
		if (this.gclass1095_1 != null)
		{
			this.gclass1095_1.gclass1405_0.bool_6 = bool_22;
		}
		this.method_62((GClass808.GEnum130)0);
	}

	// Token: 0x06002A87 RID: 10887 RVA: 0x00020A0F File Offset: 0x0001EC0F
	internal override bool HandleWheelDown()
	{
		if (GClass1595.bool_0)
		{
			this.method_23(Math.Max(1, this.gclass572_0.method_87() / 2));
			return true;
		}
		return false;
	}

	// Token: 0x06002A88 RID: 10888 RVA: 0x00020A34 File Offset: 0x0001EC34
	internal override bool HandleWheelUp()
	{
		if (GClass1595.bool_0)
		{
			this.method_23(Math.Min(16, this.gclass572_0.method_87() * 2));
			return true;
		}
		return false;
	}

	// Token: 0x06002A89 RID: 10889 RVA: 0x0010074C File Offset: 0x000FE94C
	internal override bool HandleAltWheelUp()
	{
		if (GClass1595.bool_0)
		{
			GClass808.GEnum130 genum = (GClass808.GEnum130)Math.Max(0.1f, (float)(this.genum130_0 - (GClass808.GEnum130)1));
			if (genum != this.genum130_0)
			{
				this.method_62(genum);
			}
			return true;
		}
		if (!this.gclass1401_0.method_13() && !GClass1187.gclass1387_0.method_23(this.method_2()) && (this.genum130_0 != (GClass808.GEnum130)0 || this.gclass572_0.genum133_0 != (GEnum133)2 || this.bool_5))
		{
			return false;
		}
		this.method_25((double)((float)this.double_0 + (GClass1595.bool_2 ? 0.01f : 0.1f)));
		return true;
	}

	// Token: 0x06002A8A RID: 10890 RVA: 0x001007EC File Offset: 0x000FE9EC
	internal override bool HandleAltWheelDown()
	{
		if (GClass1595.bool_0)
		{
			GClass808.GEnum130 genum = (GClass808.GEnum130)Math.Min(3, (int)(this.genum130_0 + 1));
			if (genum != this.genum130_0)
			{
				this.method_62(genum);
			}
			return true;
		}
		if (!this.gclass1401_0.method_13() && !GClass1187.gclass1387_0.method_23(this.method_2()) && (this.genum130_0 != (GClass808.GEnum130)0 || this.gclass572_0.genum133_0 != (GEnum133)2 || this.bool_5))
		{
			return false;
		}
		this.method_25((double)((float)this.double_0 - (GClass1595.bool_2 ? 0.01f : 0.1f)));
		return true;
	}

	// Token: 0x06002A8B RID: 10891 RVA: 0x00100884 File Offset: 0x000FEA84
	internal override bool HandleDoubleClick()
	{
		if (!this.IsInputEnabled())
		{
			return false;
		}
		if (this.list_1.Count > 0 && ((this.gclass572_0.bool_9 && this.genum130_0 == (GClass808.GEnum130)0) || this.gclass572_0.bool_10))
		{
			GClass1519.smethod_3(this.list_1[0].int_0, false, false);
			return true;
		}
		return false;
	}

	// Token: 0x06002A8C RID: 10892 RVA: 0x001008E8 File Offset: 0x000FEAE8
	internal override bool HandleKey(GEnum104 genum104_0, bool bool_22)
	{
		if (bool_22)
		{
			GEnum189 genum = GClass1338.smethod_8(genum104_0, GEnum190.Universal);
			if (this.gclass572_0.genum149_0 != GEnum149.OsuMania && this.gclass572_0.bool_5 && this.gclass572_0.bool_9 && GClass1519.genum277_0 != (GEnum277)0)
			{
				switch (genum)
				{
				case GEnum189.TaikoInnerLeft:
					this.method_58(false);
					return true;
				case GEnum189.TaikoInnerRight:
					this.method_58(false);
					return true;
				case GEnum189.TaikoOuterLeft:
					this.method_58(true);
					return true;
				case GEnum189.TaikoOuterRight:
					this.method_58(true);
					return true;
				}
			}
			if (GClass1595.bool_2)
			{
				if (genum104_0 <= GEnum104.E)
				{
					switch (genum104_0)
					{
					case GEnum104.D1:
						this.method_23(1);
						return true;
					case GEnum104.D2:
						this.method_23(2);
						return true;
					case GEnum104.D3:
						this.method_23(3);
						return true;
					case GEnum104.D4:
						this.method_23(4);
						return true;
					case GEnum104.D5:
						this.method_23(5);
						return true;
					case GEnum104.D6:
						this.method_23(6);
						return true;
					case GEnum104.D7:
						this.method_23(7);
						return true;
					case GEnum104.D8:
						this.method_23(8);
						return true;
					case GEnum104.D9:
						this.method_23(9);
						return true;
					default:
						if (genum104_0 != GEnum104.E)
						{
							goto IL_407;
						}
						break;
					}
				}
				else if (genum104_0 != GEnum104.Q)
				{
					if (genum104_0 == GEnum104.R)
					{
						if (GClass1595.bool_0)
						{
							this.gclass572_0.method_38();
						}
						else
						{
							this.gclass1376_0.method_17(GEnum225.Drum, false);
						}
						return true;
					}
					if (genum104_0 != GEnum104.W)
					{
						goto IL_407;
					}
				}
				GEnum225 genum2 = (GEnum225)this.gclass1376_0.object_0;
				GEnum225 genum3;
				if (genum104_0 != GEnum104.Q)
				{
					if (genum104_0 != GEnum104.W)
					{
						genum3 = GEnum225.Soft;
					}
					else
					{
						genum3 = GEnum225.Normal;
					}
				}
				else
				{
					genum3 = GEnum225.None;
				}
				GEnum225 genum4 = genum3;
				if (genum4 != genum2)
				{
					if (this.list_1.Count > 0)
					{
						this.gclass902_0.method_19(false, false);
					}
					this.gclass1376_0.method_17(genum4, false);
				}
				return true;
			}
			if (GClass1595.bool_0)
			{
				if (genum104_0 <= GEnum104.M)
				{
					if (genum104_0 == GEnum104.Tab)
					{
						this.method_59();
						return true;
					}
					switch (genum104_0)
					{
					case GEnum104.A:
						this.SelectAll();
						return true;
					case GEnum104.D:
						this.method_17();
						return true;
					case GEnum104.E:
						this.gclass1376_1.method_17(GEnum225.Soft, false);
						return true;
					case GEnum104.G:
						this.method_74();
						return true;
					case GEnum104.H:
						this.FlipHorizontally();
						return true;
					case GEnum104.J:
						this.FlipVertically();
						return true;
					case GEnum104.M:
						this.method_23(this.gclass572_0.method_87() * 2 % 15);
						return true;
					}
				}
				else
				{
					switch (genum104_0)
					{
					case GEnum104.Q:
						this.gclass1376_1.method_17(GEnum225.None, false);
						return true;
					case GEnum104.R:
						this.gclass1376_1.method_17(GEnum225.Drum, false);
						return true;
					case GEnum104.S:
					case GEnum104.T:
					case GEnum104.U:
						break;
					case GEnum104.V:
						this.Paste();
						return true;
					case GEnum104.W:
						this.gclass1376_1.method_17(GEnum225.Normal, false);
						return true;
					case GEnum104.X:
						this.CutSelection();
						return true;
					default:
						if (genum104_0 == GEnum104.OemComma)
						{
							this.method_75();
							return true;
						}
						if (genum104_0 == GEnum104.OemPeriod)
						{
							this.method_76();
							return true;
						}
						break;
					}
				}
			}
			else
			{
				switch (GClass1338.smethod_8(genum104_0, GEnum190.Editor))
				{
				case GEnum189.SelectTool:
					this.method_62((GClass808.GEnum130)0);
					return true;
				case GEnum189.NormalTool:
					this.method_62((GClass808.GEnum130)1);
					return true;
				case GEnum189.SliderTool:
					if (this.gclass572_0.genum149_0 == GEnum149.OsuMania)
					{
						this.method_62((GClass808.GEnum130)4);
					}
					else
					{
						this.method_62((GClass808.GEnum130)2);
					}
					return true;
				case GEnum189.SpinnerTool:
					this.method_62((GClass808.GEnum130)3);
					return true;
				case GEnum189.NewComboToggle:
					this.method_29(GEnum139.NewCombo);
					return true;
				case GEnum189.WhistleToggle:
					this.method_29(GEnum139.Whistle);
					return true;
				case GEnum189.FinishToggle:
					this.method_29(GEnum139.Finish);
					return true;
				case GEnum189.ClapToggle:
					this.method_29(GEnum139.Clap);
					return true;
				case GEnum189.GridSnapToggle:
					this.method_29(GEnum139.GridSnap);
					return true;
				case GEnum189.DistSnapToggle:
					this.method_29(GEnum139.DistSnap);
					return true;
				case GEnum189.NoteLockToggle:
					this.method_29(GEnum139.NoteLock);
					return true;
				case GEnum189.NudgeLeft:
					this.method_72();
					return true;
				case GEnum189.NudgeRight:
					this.method_73();
					return true;
				default:
					if (genum104_0 == GEnum104.Delete)
					{
						this.DeleteSelection();
						return true;
					}
					if (genum104_0 == GEnum104.Add)
					{
						this.method_71();
						return true;
					}
					if (genum104_0 == GEnum104.Subtract)
					{
						this.method_70();
						return true;
					}
					break;
				}
			}
		}
		IL_407:
		if (this.list_1 != null && this.list_1.Count != 0 && GClass1595.bool_0 && !this.bool_21)
		{
			float num = 1f;
			float x = this.list_1[0].gstruct84_1.X;
			float y = this.list_1[0].gstruct84_1.Y;
			if (this.bool_3)
			{
				num = (float)(this.gclass806_0.method_0() / (GEnum135)2) + 0.1f;
			}
			switch (genum104_0)
			{
			case GEnum104.Left:
				this.MoveSelectionTo(x - num, y, true);
				return true;
			case GEnum104.Up:
				this.MoveSelectionTo(x, y - num, true);
				return true;
			case GEnum104.Right:
				this.MoveSelectionTo(x + num, y, true);
				return true;
			case GEnum104.Down:
				this.MoveSelectionTo(x, y + num, true);
				return true;
			}
		}
		return base.HandleKey(genum104_0, bool_22);
	}

	// Token: 0x06002A8D RID: 10893 RVA: 0x00100DE4 File Offset: 0x000FEFE4
	private bool method_13(object object_0, GEnum104 genum104_0)
	{
		if (this.bool_2 && genum104_0 - GEnum104.Left <= 3)
		{
			if (!GClass1595.smethod_9(GEnum104.Up) && !GClass1595.smethod_9(GEnum104.Down) && !GClass1595.smethod_9(GEnum104.Left) && !GClass1595.smethod_9(GEnum104.Right))
			{
				this.gclass902_0.method_19(false, false);
				this.bool_2 = false;
			}
			return true;
		}
		return false;
	}

	// Token: 0x06002A8E RID: 10894 RVA: 0x00100E3C File Offset: 0x000FF03C
	internal override bool HandleClick()
	{
		if (!this.IsInputEnabled())
		{
			return false;
		}
		if (this.IsEditingSliderPath())
		{
			this.gclass1401_0.method_1(true);
		}
		bool flag = GClass1328.genum103_0 == GEnum103.Pressed;
		bool flag2 = GClass1328.genum103_5 == GEnum103.Pressed;
		this.bool_13 = true;
		if (flag)
		{
			GClass1056 gclass = null;
			if (GClass808.dictionary_0[GEnum139.NoteLock] && GClass1595.bool_0 && GClass1595.bool_2 && this.gclass1056_1 != null)
			{
				this.method_42(this.gclass1056_1);
				return true;
			}
			this.bool_17 = (!this.bool_7 || this.gclass1056_1 != this.gclass1063_0);
			if (this.gclass572_0.bool_10 && this.gclass1058_2 == null)
			{
				this.method_62((GClass808.GEnum130)0);
			}
			this.bool_17 = true;
			if (this.genum130_0 != (GClass808.GEnum130)0)
			{
				this.method_64();
				int num = this.gclass572_0.method_95();
				switch (this.genum130_0)
				{
				case (GClass808.GEnum130)1:
					if (GClass1187.gclass1387_0.method_23(this.gstruct84_4) && GClass1187.gclass1387_0.method_23(this.method_2()))
					{
						gclass = new GClass1076(this.gclass1095_0, this.gstruct84_4, num, GClass808.dictionary_0[GEnum139.NewCombo] || this.method_61(), GClass808.dictionary_0[GEnum139.Whistle], GClass808.dictionary_0[GEnum139.Finish], GClass808.dictionary_0[GEnum139.Clap], 0);
					}
					break;
				case (GClass808.GEnum130)2:
					this.bool_11 = true;
					if (this.gclass1058_2 == null)
					{
						if (GClass1187.gclass1387_0.method_23(this.gstruct84_4) && GClass1187.gclass1387_0.method_23(this.method_2()))
						{
							this.gclass1058_2 = new GClass1058(this.gclass1095_0, this.gstruct84_4, num, GClass808.dictionary_0[GEnum139.NewCombo] || this.method_61(), this.method_28(), this.genum167_0, 0, 0.0, null, null, 0)
							{
								bool_10 = true
							};
							gclass = this.gclass1058_2;
						}
					}
					else
					{
						this.gclass1058_2.method_15(false, false);
					}
					break;
				case (GClass808.GEnum130)3:
					if (this.gclass1063_0 == null && !this.gclass572_0.bool_10)
					{
						this.gclass1063_0 = new GClass1063(this.gclass1095_0, num, (int)((double)num + GClass1519.smethod_75()), this.method_28());
						this.gclass1063_0.SetNewCombo(true);
						gclass = this.gclass1063_0;
					}
					break;
				}
				if (gclass != null)
				{
					this.gclass902_0.method_17((GEnum142)0, (GEnum141)8, gclass);
					this.gclass1095_0.AddHitObject(gclass, true, true);
					if (gclass == this.gclass1063_0)
					{
						if (gclass != this.gclass1095_0.method_42())
						{
							int index = this.gclass1095_0.method_53(gclass) + 1;
							GClass1056 gclass2 = this.gclass1095_0.list_3[index];
							if (!gclass2.IsNewCombo())
							{
								this.gclass902_0.method_12((GEnum141)5, (GEnum140)0);
								this.gclass902_0.method_22(gclass2, false);
								gclass2.SetNewCombo(true);
							}
						}
					}
					else if (GClass808.dictionary_0[GEnum139.NewCombo])
					{
						this.method_29(GEnum139.NewCombo);
					}
					gclass.genum225_0 = (GEnum225)this.gclass1376_0.object_0;
					gclass.genum225_1 = (GEnum225)this.gclass1376_1.object_0;
					this.gclass1095_0.method_0(true);
					if (this.gclass1095_0.list_5.Count > 0)
					{
						this.gclass902_0.method_25<GClass1056>(this.gclass1095_0.list_5, (GEnum140)65536, false);
						this.gclass1095_0.list_5.Clear();
					}
					if (gclass is GClass1076)
					{
						this.gclass572_0.method_1(true);
					}
					else
					{
						this.gclass572_0.bool_12 = true;
					}
					return true;
				}
			}
			else
			{
				if (GClass1595.bool_0)
				{
					if (this.gclass1058_1 != null && (this.gclass1056_1 == null || this.gclass1056_1 == this.gclass1058_1) && this.list_1.Count == 1 && !this.gclass572_0.bool_10 && (!this.gclass572_0.bool_2 || this.bool_5 || this.int_1 >= 0))
					{
						GClass1058 gclass3 = this.gclass1058_1;
						if (this.int_1 < 0)
						{
							float num2 = 0f;
							int int_ = 0;
							GStruct84 gstruct = this.method_2();
							for (int i = 1; i < gclass3.list_5.Count; i++)
							{
								GStruct84 gstruct2 = gclass3.list_5[i];
								GStruct84 gstruct3 = gclass3.list_5[i - 1];
								if (!(gstruct3 == gstruct2))
								{
									float num3 = GClass1614.smethod_18(((gstruct.X - gstruct3.X) * (gstruct2.X - gstruct3.X) + (gstruct.Y - gstruct3.Y) * (gstruct2.Y - gstruct3.Y)) / GStruct84.DistanceSquared(gstruct3, gstruct2), 0f, 1f);
									float num4 = GStruct84.DistanceSquared(new GStruct84(gstruct3.X + num3 * (gstruct2.X - gstruct3.X), gstruct3.Y + num3 * (gstruct2.Y - gstruct3.Y)), gstruct);
									if (num2 == 0f || num4 <= num2)
									{
										int_ = i;
										num2 = num4;
									}
								}
							}
							gclass3.method_18(int_, gstruct);
							return true;
						}
						GStruct84 gstruct4 = gclass3.list_5[this.int_1];
						if (this.int_1 != 0 && this.int_1 != gclass3.list_5.Count - 1 && gstruct4 != gclass3.list_5[this.int_1 - 1] && gstruct4 != gclass3.list_5[this.int_1 + 1])
						{
							this.gclass902_0.method_14((GEnum142)0, (GEnum141)7, null);
							this.gclass902_0.method_22(gclass3, true);
							gclass3.method_18(this.int_1, gclass3.list_5[this.int_1]);
							return true;
						}
					}
					if (this.gclass1056_1 != null)
					{
						if (this.gclass1056_1.method_2() && this.list_1.Count > 1)
						{
							this.method_19(this.gclass1056_1);
							this.bool_11 = true;
						}
						else
						{
							this.SelectObject(this.gclass1056_1);
						}
						return true;
					}
				}
				if (this.int_1 >= 0)
				{
					if (this.gclass1058_1 == null && this.gclass1058_0 != null)
					{
						this.gclass1058_1 = this.gclass1058_0;
						this.SelectObject(this.gclass1058_1);
					}
					return true;
				}
				if (this.gclass1056_1 == null)
				{
					if (!this.bool_7 && !this.gclass572_0.bool_11)
					{
						this.ClearSelection();
					}
					return true;
				}
				if (this.bool_7 && this.gclass1056_1 == this.gclass1063_0)
				{
					this.ClearSelection();
					this.SelectObject(this.gclass1063_0);
					this.method_68(this.gclass1063_0.int_1);
					return true;
				}
				if (!this.bool_7 && this.gclass1056_1 == this.gclass1058_1)
				{
					bool flag3 = false;
					for (int j = 0; j < this.gclass1058_1.method_8().Count; j++)
					{
						GClass1076 gclass4 = this.gclass1058_1.method_8()[j];
						bool flag4 = (flag3 || !this.gclass572_0.bool_10) ? (GStruct84.DistanceSquared(this.method_2(), gclass4.gstruct84_0) < this.gclass1095_0.float_0 * this.gclass1095_0.float_0) : (Math.Abs(this.gclass572_0.method_93((double)gclass4.int_0) - (float)GClass1328.gstruct82_0.X) < this.gclass1095_0.float_0 * 0.5f);
						if (gclass4.method_2() != flag4)
						{
							gclass4.method_3(flag4);
							if (flag4)
							{
								gclass4.gclass1360_3.gstruct88_0 = GStruct88.Red;
							}
							else if (j < 2)
							{
								gclass4.OnSelected();
								gclass4.gclass1360_3.gstruct88_0 = GStruct88.White;
							}
							this.bool_16 = true;
						}
						if (flag4)
						{
							flag3 = true;
						}
					}
					this.gclass1058_1.method_11(!flag3);
				}
				if (this.gclass1056_1.method_2())
				{
					return true;
				}
				this.ClearSelection();
				this.SelectObject(this.gclass1056_1);
			}
		}
		else if (flag2)
		{
			if (this.gclass572_0.bool_10 && this.gclass629_0 != null && this.gclass629_0.genum119_0 == GEnum119.Break)
			{
				GClass634 gclass5 = this.gclass629_0 as GClass634;
				if (!this.gclass572_0.method_2(gclass5, true))
				{
					this.gclass572_0.method_20(gclass5, true);
					this.gclass902_0.method_19(false, false);
				}
				return true;
			}
			if (this.gclass1058_2 != null)
			{
				GClass1058 gclass6 = this.gclass1058_2;
				bool bool_ = gclass6.bool_12 || gclass6.list_5.Count <= 1;
				this.method_69(bool_);
			}
			else if (this.gclass1063_0 != null)
			{
				this.method_67();
			}
			else if (this.int_1 >= 0 && this.gclass1058_0 != null && this.gclass1058_0.list_5.Count > 2)
			{
				this.gclass902_0.method_14((GEnum142)0, (GEnum141)11, null);
				this.gclass902_0.method_27(this.gclass1058_1, this.int_1);
				this.gclass1058_0.method_4();
				this.gclass1058_0.list_5.RemoveAt(this.int_1);
				if (this.int_1 == 0)
				{
					this.gclass1058_0.gstruct84_0 = (this.gclass1058_0.gstruct84_1 = this.gclass1058_0.list_5[0]);
					this.gclass1058_0.SetPosition(this.gclass1058_0.list_5[0], false);
				}
				this.gclass1058_0.double_0 = 0.0;
				this.gclass1058_0.RebuildPathAndTiming(true);
				this.gclass572_0.method_1(true);
			}
			else if (this.gclass1056_1 != null)
			{
				if (this.gclass1056_1.method_2())
				{
					this.DeleteSelection();
					this.method_10();
				}
				else if (GClass1519.genum277_0 != (GEnum277)0 && this.genum130_0 != (GClass808.GEnum130)0)
				{
					this.method_29(GEnum139.NewCombo);
				}
				else
				{
					this.gclass902_0.method_17((GEnum142)0, (GEnum141)9, this.gclass1056_1);
					this.gclass1095_0.method_19(this.gclass1056_1, true);
					this.method_10();
					this.gclass572_0.bool_14 = true;
					this.gclass572_0.method_1(true);
				}
			}
			else if (this.genum130_0 - (GClass808.GEnum130)1 <= 1)
			{
				this.method_29(GEnum139.NewCombo);
			}
		}
		return true;
	}

	// Token: 0x06002A8F RID: 10895 RVA: 0x00020A5A File Offset: 0x0001EC5A
	internal override bool HandleRelease()
	{
		if (GClass1328.bool_7)
		{
			this.bool_11 = false;
			this.bool_14 = false;
		}
		this.gclass1401_0.method_1(false);
		return base.HandleRelease();
	}

	// Token: 0x06002A90 RID: 10896 RVA: 0x001018B4 File Offset: 0x000FFAB4
	internal override bool HandleEscape()
	{
		if (this.gclass1058_2 != null)
		{
			this.gclass1095_0.method_19(this.gclass1058_2, true);
			this.gclass1058_2 = null;
			return false;
		}
		if (this.gclass1063_0 != null)
		{
			this.gclass1095_0.method_19(this.gclass1063_0, true);
			this.gclass1063_0 = null;
			return false;
		}
		if (this.list_1.Count > 0)
		{
			this.ClearSelection();
			return false;
		}
		if (this.genum130_0 != (GClass808.GEnum130)0)
		{
			this.method_62((GClass808.GEnum130)0);
			return false;
		}
		return true;
	}

	// Token: 0x06002A91 RID: 10897 RVA: 0x00101934 File Offset: 0x000FFB34
	internal void method_14(List<object> list_3)
	{
		this.ClearSelection();
		foreach (object obj in list_3)
		{
			GClass1056 gclass1056_ = (GClass1056)obj;
			this.SelectObject(gclass1056_);
		}
	}

	// Token: 0x06002A92 RID: 10898 RVA: 0x00101990 File Offset: 0x000FFB90
	internal void method_15()
	{
		this.gclass1058_2 = null;
		this.gclass1063_0 = null;
		this.list_1.Clear();
		this.list_1 = this.gclass1095_0.list_3.FindAll((GClass1056 gclass1056_0) => gclass1056_0.method_2());
		this.bool_16 = true;
		this.gclass1058_1 = null;
		this.int_1 = -1;
		this.gclass1058_0 = null;
	}

	// Token: 0x06002A93 RID: 10899 RVA: 0x00101A08 File Offset: 0x000FFC08
	internal void method_16(GClass1058 gclass1058_3, List<int> list_3, int int_4)
	{
		try
		{
			int num = int_4;
			while (num < list_3.Count && list_3[num] >= 0)
			{
				GClass1076 gclass = gclass1058_3.method_8()[list_3[num]];
				gclass.method_3(true);
				gclass.gclass1360_3.gstruct88_0 = GStruct88.Red;
				num++;
			}
			this.gclass1058_1 = gclass1058_3;
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06002A94 RID: 10900 RVA: 0x00020A83 File Offset: 0x0001EC83
	internal virtual void CutSelection()
	{
		if (this.list_1.Count != 0)
		{
			if (this.gclass572_0.bool_2)
			{
				this.method_6(false);
				this.bool_11 = this.bool_12;
			}
			this.CopySelection();
			this.DeleteSelection();
		}
	}

	// Token: 0x06002A95 RID: 10901 RVA: 0x00101A74 File Offset: 0x000FFC74
	internal void method_17()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.method_5(true);
		this.method_6(false);
		this.bool_14 = this.bool_12;
		List<GClass1056> list = new List<GClass1056>();
		int num = this.list_1[0].int_1;
		int num2 = this.list_1[0].int_0;
		for (int i = 0; i < this.list_1.Count; i++)
		{
			if (this.list_1[i].int_1 > num)
			{
				num = this.list_1[i].int_1;
			}
			if (this.list_1[i].int_0 < num2)
			{
				num2 = this.list_1[i].int_0;
			}
		}
		num = this.gclass572_0.gclass813_0.method_26((double)num + GClass1519.smethod_75());
		this.gclass902_0.method_14((GEnum142)0, (GEnum141)8, null);
		foreach (GClass1056 gclass in this.list_1)
		{
			GClass1056 gclass2 = gclass.Clone();
			if (gclass is GClass1058)
			{
				((GClass1058)gclass2).method_12(num + (gclass.int_0 - num2), false);
			}
			else
			{
				gclass2.SetStartTime(num + (gclass.int_0 - num2));
			}
			list.Add(gclass2);
			this.gclass1095_0.AddHitObject(gclass2, true, true);
		}
		this.gclass902_0.method_23<GClass1056>(list, false);
		this.gclass902_0.method_25<GClass1056>(this.gclass1095_0.list_5, (GEnum140)65536, false);
		this.ClearSelection();
		this.list_1 = list;
		this.method_20();
		this.gclass1095_0.method_0(false);
		this.gclass1095_0.list_5.Clear();
		this.gclass572_0.method_1(true);
	}

	// Token: 0x06002A96 RID: 10902 RVA: 0x00020ABE File Offset: 0x0001ECBE
	internal virtual void DeleteSelection()
	{
		if (this.list_1.Count != 0)
		{
			this.method_18(true);
		}
	}

	// Token: 0x06002A97 RID: 10903 RVA: 0x00101C60 File Offset: 0x000FFE60
	internal void method_18(bool bool_22)
	{
		if (bool_22)
		{
			this.method_5(true);
			this.gclass902_0.method_16<GClass1056>((GEnum142)0, (GEnum141)9, this.list_1);
		}
		this.gclass1095_0.method_18(this.list_1.ToArray());
		this.list_1.Clear();
		this.gclass1095_0.method_0(true);
		this.gclass572_0.bool_14 = true;
		if (bool_22)
		{
			this.gclass572_0.method_1(true);
		}
	}

	// Token: 0x06002A98 RID: 10904 RVA: 0x00101CD4 File Offset: 0x000FFED4
	internal virtual void SelectObjects(GClass1055[] gclass1055_0)
	{
		if (this.gclass634_0 == null)
		{
			this.ClearSelection();
			this.list_1 = new List<GClass1056>();
			foreach (GClass1055 gclass in gclass1055_0)
			{
				this.list_1.Add(gclass as GClass1056);
			}
			this.list_1.ForEach(new Action<GClass1056>(GClass808.GClass773.Instance.method_8));
			this.bool_16 = true;
		}
	}

	// Token: 0x06002A99 RID: 10905 RVA: 0x00101D44 File Offset: 0x000FFF44
	internal virtual void SelectObject(GClass1056 gclass1056_3)
	{
		if (this.gclass634_0 == null)
		{
			if (this.genum130_0 != (GClass808.GEnum130)0)
			{
				this.method_62((GClass808.GEnum130)0);
			}
			if (!this.list_1.Contains(gclass1056_3))
			{
				gclass1056_3.method_3(true);
				this.list_1.Add(gclass1056_3);
				this.bool_16 = true;
			}
		}
	}

	// Token: 0x06002A9A RID: 10906 RVA: 0x00020AD4 File Offset: 0x0001ECD4
	internal void method_19(GClass1056 gclass1056_3)
	{
		if (this.list_1.Contains(gclass1056_3))
		{
			gclass1056_3.method_3(false);
			this.list_1.Remove(gclass1056_3);
			this.bool_16 = true;
		}
	}

	// Token: 0x06002A9B RID: 10907 RVA: 0x00101D90 File Offset: 0x000FFF90
	internal override void SelectAll()
	{
		if (this.gclass634_0 == null)
		{
			this.method_62((GClass808.GEnum130)0);
			this.method_6(true);
			this.ClearSelection();
			this.list_1.AddRange(this.gclass1095_0.list_3);
			this.bool_16 = true;
			this.method_20();
		}
	}

	// Token: 0x06002A9C RID: 10908 RVA: 0x00101DDC File Offset: 0x000FFFDC
	internal override void ClearSelection()
	{
		this.method_43();
		if (this.list_1.Count != 0)
		{
			this.method_6(false);
			this.list_1.ForEach(new Action<GClass1056>(GClass808.GClass773.Instance.method_9));
			if (this.gclass1058_1 != null)
			{
				this.gclass1058_1.method_42();
			}
			this.bool_16 = true;
			this.list_1.Clear();
		}
	}

	// Token: 0x06002A9D RID: 10909 RVA: 0x00020AFF File Offset: 0x0001ECFF
	internal void method_20()
	{
		this.list_1.ForEach(new Action<GClass1056>(GClass808.GClass773.Instance.method_10));
	}

	// Token: 0x06002A9E RID: 10910 RVA: 0x00101E44 File Offset: 0x00100044
	internal override void CopySelection()
	{
		this.method_21();
		this.gclass572_0.gclass813_0.list_0.Clear();
		this.list_1.Sort();
		string text = string.Empty;
		int int_ = GClass1519.int_4;
		if (this.list_1.Count > 0)
		{
			text = " (";
			foreach (GClass1056 gclass in this.list_1)
			{
				text = text + gclass.GetComboNumber().ToString() + ",";
			}
			text = text.Trim(new char[]
			{
				','
			}) + ")";
			int_ = this.list_1[0].int_0;
		}
		string str = string.Format("{0:00}:{1:00}:{2:000}", int_ / 60000, int_ % 60000 / 1000, int_ % 1000);
		try
		{
			Clipboard.SetText(str + text + " - ");
		}
		catch (Exception)
		{
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.General_Editor_ClipboardNotAvailable));
		}
		foreach (GClass1056 gclass2 in this.list_1)
		{
			GClass1056 item = gclass2.Clone();
			this.list_0.Add(item);
		}
		if (this.list_1.Count == 1 && GClass808.dictionary_0[GEnum139.NoteLock])
		{
			this.gclass1056_2 = this.list_1[0];
		}
	}

	// Token: 0x06002A9F RID: 10911 RVA: 0x00102008 File Offset: 0x00100208
	internal override void Paste()
	{
		if (this.list_0 != null && this.list_0.Count != 0)
		{
			this.method_5(true);
			this.gclass902_0.method_14((GEnum142)0, (GEnum141)8, null);
			this.ClearSelection();
			this.method_6(false);
			this.bool_11 = this.bool_12;
			this.list_0.Sort((GClass1056 gclass1056_0, GClass1056 gclass1056_1) => gclass1056_0.int_0.CompareTo(gclass1056_1.int_0));
			int num = (GClass1519.smethod_74() ? this.gclass572_0.gclass813_0.method_26((double)GClass1519.int_4) : GClass1519.int_4) - this.list_0[0].int_0;
			foreach (GClass1056 gclass in this.list_0)
			{
				GClass1056 gclass2 = gclass.Clone();
				if (gclass is GClass1058)
				{
					((GClass1058)gclass2).method_12(gclass2.int_0 + num, false);
				}
				else
				{
					gclass2.SetStartTime(gclass2.int_0 + num);
				}
				gclass2.Update();
				this.gclass1095_0.AddHitObject(gclass2, true, true);
				this.SelectObject(gclass2);
				this.gclass902_0.method_22(gclass2, false);
				this.gclass902_0.method_25<GClass1056>(this.gclass1095_0.list_5, (GEnum140)65536, false);
			}
			this.gclass1095_0.method_0(true);
			this.gclass1095_0.list_5.Clear();
			this.gclass572_0.method_1(true);
			return;
		}
		if (this.gclass572_0.gclass813_0.list_0 != null && this.gclass572_0.gclass813_0.list_0.Count > 0)
		{
			this.gclass572_0.gclass813_0.Paste();
		}
	}

	// Token: 0x06002AA0 RID: 10912 RVA: 0x001021E4 File Offset: 0x001003E4
	internal void method_21()
	{
		if (this.list_0 == null)
		{
			return;
		}
		foreach (GClass1056 gclass in this.list_0)
		{
			gclass.Dispose();
		}
		this.list_0.Clear();
	}

	// Token: 0x06002AA1 RID: 10913 RVA: 0x00009E06 File Offset: 0x00008006
	protected virtual bool SupportsDistanceSpacing()
	{
		return true;
	}

	// Token: 0x06002AA2 RID: 10914 RVA: 0x0010224C File Offset: 0x0010044C
	private void method_22(object sender, EventArgs e)
	{
		if (this.list_1.Count == 0)
		{
			GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.EditorModeCompose_SelectNotesMessage), 1000, (GEnum197)0);
			return;
		}
		if (this.coordinateForm_0 == null)
		{
			this.coordinateForm_0 = new CoordinateForm();
			this.coordinateForm_0.Show(GClass1187.smethod_0());
			this.coordinateForm_0 = null;
		}
	}

	// Token: 0x06002AA3 RID: 10915 RVA: 0x001022A8 File Offset: 0x001004A8
	internal void method_23(int int_4)
	{
		this.bool_18 = true;
		int_4 = this.method_24(int_4);
		this.gclass572_0.method_88(int_4);
		GClass1486.gclass1493_6.method_6(int_4);
		GClass1187.editorControl_0.method_0(int_4);
		if (!this.SupportsDistanceSpacing() || !GClass1595.bool_1)
		{
			this.gclass1401_0.method_22((double)int_4, false, false);
			this.gclass1367_0.SetText("1/" + int_4.ToString());
		}
	}

	// Token: 0x06002AA4 RID: 10916 RVA: 0x00020B1C File Offset: 0x0001ED1C
	internal int method_24(int int_4)
	{
		if (int_4 > 16)
		{
			int_4 = 1;
		}
		if (int_4 >= 10 && int_4 <= 11)
		{
			int_4 = 12;
		}
		if (int_4 > 12 && int_4 < 16)
		{
			int_4 = 16;
		}
		return int_4;
	}

	// Token: 0x06002AA5 RID: 10917 RVA: 0x00102324 File Offset: 0x00100524
	internal void method_25(double double_1)
	{
		double_1 = Math.Round(GClass1614.smethod_19(double_1, GClass1486.gclass1492_3.method_0(), GClass1486.gclass1492_3.method_2()), 2);
		this.double_0 = double_1;
		GClass1486.gclass1492_3.SetValue(double_1);
		if (GClass1595.bool_1)
		{
			this.gclass1401_0.method_22(double_1, false, false);
			this.gclass1367_0.SetText(string.Format("{0:0.0#}x", this.double_0));
		}
	}

	// Token: 0x06002AA6 RID: 10918 RVA: 0x0010239C File Offset: 0x0010059C
	protected void method_26()
	{
		if (!this.gclass1401_0.method_5())
		{
			return;
		}
		if (this.SupportsDistanceSpacing() && GClass1595.bool_1)
		{
			double num = Math.Round(this.gclass1401_0.double_1, (!GClass1595.bool_2) ? 1 : 2);
			if (num != this.double_0)
			{
				this.method_25((double)((float)num));
			}
		}
		else
		{
			int num2 = this.method_24((int)Math.Round(this.gclass1401_0.double_1));
			if (num2 != this.gclass572_0.method_87())
			{
				this.method_23(num2);
				return;
			}
		}
	}

	// Token: 0x06002AA7 RID: 10919 RVA: 0x00102424 File Offset: 0x00100624
	protected virtual string GetDistanceSnapHint(int int_4, GStruct84 gstruct84_6, bool bool_22)
	{
		GClass808.GClass777 match = new GClass808.GClass777();
		match.int_0 = int_4;
		int num;
		int num2;
		GStruct84 gstruct84_7;
		GStruct84 gstruct84_8;
		string arg;
		if (bool_22)
		{
			GClass1056 gclass = this.gclass1095_0.list_3.FindLast(new Predicate<GClass1056>(match.method_0));
			if (gclass == null || gclass is GClass1062)
			{
				return string.Empty;
			}
			num = match.int_0;
			num2 = gclass.int_1;
			gstruct84_7 = gstruct84_6;
			gstruct84_8 = gclass.GetEndPosition();
			arg = "Prev";
		}
		else
		{
			GClass1056 gclass2 = this.gclass1095_0.list_3.Find((GClass1056 gclass1056_0) => gclass1056_0.int_0 > match.int_0 + 1);
			if (gclass2 == null || gclass2 is GClass1062)
			{
				return string.Empty;
			}
			num = gclass2.int_0;
			num2 = match.int_0;
			gstruct84_7 = gclass2.gstruct84_0;
			gstruct84_8 = gstruct84_6;
			arg = "Next";
		}
		int num3 = num - num2;
		if (num3 > 3000)
		{
			return string.Empty;
		}
		double num4 = 1000.0 * (double)this.MeasureDistance(gstruct84_7, gstruct84_8) / (this.gclass1095_0.GetSliderVelocityAt(num) * (double)num3);
		return string.Format("\n{1}: {0:f2}x", num4, arg);
	}

	// Token: 0x06002AA8 RID: 10920 RVA: 0x00020B43 File Offset: 0x0001ED43
	protected virtual float MeasureDistance(GStruct84 gstruct84_6, GStruct84 gstruct84_7)
	{
		return GStruct84.Distance(gstruct84_6, gstruct84_7);
	}

	// Token: 0x06002AA9 RID: 10921 RVA: 0x00102554 File Offset: 0x00100754
	protected virtual void UpdateInfoText()
	{
		string text = string.Empty;
		if (this.gclass1058_0 != null && this.int_1 >= 0)
		{
			if (this.int_1 < this.gclass1058_0.list_5.Count)
			{
				GStruct84 gstruct = this.gclass1058_0.list_5[this.int_1];
				this.gclass1367_5.gstruct88_0 = GStruct88.LightSalmon;
				this.gclass1367_5.SetText(string.Format("x:{0:0} y:{1:0}", gstruct.X, gstruct.Y));
			}
			text += this.GetDistanceSnapHint(this.gclass1058_0.int_0, this.gclass1058_0.gstruct84_0, true);
			text += this.GetDistanceSnapHint(this.gclass1058_0.int_1, this.gclass1058_0.GetEndPosition(), false);
			GClass1367 gclass = this.gclass1367_5;
			gclass.SetText(gclass.GetText() + text);
			return;
		}
		if (this.list_1.Count > 0)
		{
			GClass808.GClass778 gclass2 = new GClass808.GClass778();
			this.gclass1367_5.gstruct88_0 = GStruct88.Yellow;
			gclass2.gclass1056_0 = this.list_1[0];
			gclass2.gclass1056_1 = this.list_1[this.list_1.Count - 1];
			int num = this.gclass1095_0.list_3.FindIndex(new Predicate<GClass1056>(gclass2.method_0));
			int num2 = this.gclass1095_0.list_3.FindIndex(new Predicate<GClass1056>(gclass2.method_1));
			if (!(gclass2.gclass1056_0 is GClass1062))
			{
				if (num > 0)
				{
					text += this.GetDistanceSnapHint(gclass2.gclass1056_0.int_0, gclass2.gclass1056_0.gstruct84_0, true);
				}
				if (num2 < this.gclass1095_0.int_18 - 1 && num2 >= 0)
				{
					text += this.GetDistanceSnapHint(gclass2.gclass1056_1.int_1, gclass2.gclass1056_1.GetEndPosition(), false);
				}
			}
			this.gclass1367_5.SetText(string.Format("x:{0:0} y:{1:0}", gclass2.gclass1056_0.gstruct84_0.X, gclass2.gclass1056_0.gstruct84_0.Y) + text);
			return;
		}
		if (this.genum130_0 != (GClass808.GEnum130)1 && (this.genum130_0 != (GClass808.GEnum130)2 || this.gclass1058_2 != null))
		{
			if (this.genum130_0 != (GClass808.GEnum130)2 || this.gclass1058_2 == null)
			{
				this.gclass1367_5.gstruct88_0 = GStruct88.White;
				this.gclass1367_5.SetText(string.Format("x:{0:0} y:{1:0}", this.gstruct84_4.X, this.gstruct84_4.Y));
			}
			return;
		}
		GStruct84 gstruct2 = this.gstruct84_4;
		text += this.GetDistanceSnapHint(GClass1519.int_4, gstruct2, true);
		text += this.GetDistanceSnapHint(GClass1519.int_4, gstruct2, false);
		this.gclass1367_5.SetText(string.Format("x:{0:0} y:{1:0}", gstruct2.X, gstruct2.Y) + text);
	}

	// Token: 0x06002AAA RID: 10922 RVA: 0x00020B4C File Offset: 0x0001ED4C
	private void method_27(bool bool_22)
	{
		if (!bool_22)
		{
			this.method_26();
		}
	}

	// Token: 0x06002AAB RID: 10923 RVA: 0x00102868 File Offset: 0x00100A68
	private GEnum223 method_28()
	{
		GEnum223 genum = GEnum223.None;
		if (GClass808.dictionary_0[GEnum139.Whistle])
		{
			genum |= GEnum223.Whistle;
		}
		if (GClass808.dictionary_0[GEnum139.Finish])
		{
			genum |= GEnum223.Finish;
		}
		if (GClass808.dictionary_0[GEnum139.Clap])
		{
			genum |= GEnum223.Clap;
		}
		return genum;
	}

	// Token: 0x06002AAC RID: 10924 RVA: 0x00020B57 File Offset: 0x0001ED57
	internal void method_29(GEnum139 genum139_0)
	{
		this.method_31(genum139_0, !GClass808.dictionary_0[genum139_0], true);
	}

	// Token: 0x06002AAD RID: 10925 RVA: 0x00020B6F File Offset: 0x0001ED6F
	internal void method_30(GEnum139 genum139_0, bool bool_22)
	{
		this.method_31(genum139_0, bool_22, false);
	}

	// Token: 0x06002AAE RID: 10926 RVA: 0x001028AC File Offset: 0x00100AAC
	internal void method_31(GEnum139 genum139_0, bool bool_22, bool bool_23)
	{
		if (GClass808.dictionary_0[genum139_0] == bool_22 && !this.gclass902_0.method_6())
		{
			return;
		}
		GClass808.dictionary_0[genum139_0] = bool_22;
		if (this.gclass1405_0.method_15(genum139_0)[0].bool_3)
		{
			this.method_38(genum139_0);
		}
		if (genum139_0 == GEnum139.GridSnap)
		{
			GClass1187.editorControl_0.method_8(bool_22);
			return;
		}
		if (genum139_0 == GEnum139.DistSnap)
		{
			return;
		}
		if (bool_23 && this.list_1.Count != 0)
		{
			if (!this.gclass902_0.method_6())
			{
				GEnum141 genum141_ = (genum139_0 == GEnum139.NewCombo) ? ((GEnum141)5) : ((GEnum141)2);
				this.gclass902_0.method_16<GClass1056>((GEnum142)0, genum141_, this.list_1);
			}
			if (this.gclass1058_1 != null)
			{
				this.method_36(this.gclass1058_1, genum139_0, bool_22);
			}
			else
			{
				foreach (GClass1056 gclass1056_ in this.list_1)
				{
					this.method_36(gclass1056_, genum139_0, bool_22);
				}
			}
			if (genum139_0 == GEnum139.NewCombo)
			{
				this.gclass1095_0.method_0(true);
				this.method_51();
			}
			this.gclass902_0.method_19(false, false);
			return;
		}
	}

	// Token: 0x06002AAF RID: 10927 RVA: 0x001029E8 File Offset: 0x00100BE8
	private void method_32(object sender, EventArgs e)
	{
		if (this.list_1.Count == 1)
		{
			GClass1447 gclass = sender as GClass1447;
			if (gclass != null)
			{
				this.gclass902_0.method_16<GClass1056>((GEnum142)0, (GEnum141)6, this.list_1);
				this.list_1[0].SetNewCombo(true);
				this.list_1[0].int_4 = gclass.int_0;
				this.gclass1095_0.method_0(false);
				this.method_51();
				this.gclass902_0.method_19(false, false);
			}
		}
	}

	// Token: 0x06002AB0 RID: 10928 RVA: 0x00102A68 File Offset: 0x00100C68
	private void method_33(object sender, EventArgs e)
	{
		GEnum225 genum = (GEnum225)this.gclass1376_0.object_0;
		if (this.gclass1058_1 != null)
		{
			this.gclass902_0.method_18((GEnum142)0, null);
			this.gclass902_0.method_12((GEnum141)3, (GEnum140)64);
			this.gclass902_0.method_22(this.gclass1058_1, false);
			bool flag = this.gclass1058_1.gclass1076_0.method_2();
			List<GClass1081> list = this.gclass1058_1.list_4.FindAll((GClass1081 gclass1081_0) => gclass1081_0.method_2());
			this.gclass1058_1.method_40();
			if (!flag && list.Count <= 0)
			{
				if (!this.gclass1058_1.method_10())
				{
					this.gclass1058_1.list_11[0] = genum;
					for (int i = 0; i < this.gclass1058_1.list_4.Count; i++)
					{
						this.gclass1058_1.list_11[i + 1] = genum;
					}
				}
				this.gclass1058_1.genum225_0 = genum;
			}
			else
			{
				if (flag)
				{
					this.gclass1058_1.list_11[0] = genum;
				}
				for (int j = 0; j < this.gclass1058_1.list_4.Count; j++)
				{
					if (this.gclass1058_1.list_4[j].method_2())
					{
						this.gclass1058_1.list_11[j + 1] = genum;
					}
				}
			}
		}
		else if (this.list_1.Count > 0)
		{
			this.gclass902_0.method_18((GEnum142)0, null);
			this.gclass902_0.method_12((GEnum141)3, (GEnum140)64);
			this.gclass902_0.method_23<GClass1056>(this.list_1, false);
			foreach (GClass1056 gclass in this.list_1)
			{
				GClass1058 gclass2 = gclass as GClass1058;
				if (gclass2 != null)
				{
					gclass2.method_40();
					gclass2.list_11[0] = genum;
					for (int k = 0; k < gclass2.list_4.Count; k++)
					{
						gclass2.list_11[k + 1] = genum;
					}
				}
				gclass.genum225_0 = genum;
			}
		}
		this.method_52();
		if (this.gclass1058_2 == null && this.gclass1063_0 == null)
		{
			this.gclass902_0.method_19(false, false);
		}
	}

	// Token: 0x06002AB1 RID: 10929 RVA: 0x00102CEC File Offset: 0x00100EEC
	private void method_34(object sender, EventArgs e)
	{
		GEnum225 genum = (GEnum225)this.gclass1376_1.object_0;
		if (this.gclass1058_1 != null)
		{
			this.gclass902_0.method_18((GEnum142)0, null);
			this.gclass902_0.method_12((GEnum141)3, (GEnum140)128);
			this.gclass902_0.method_22(this.gclass1058_1, false);
			bool flag = this.gclass1058_1.gclass1076_0.method_2();
			List<GClass1081> list = this.gclass1058_1.list_4.FindAll(new Predicate<GClass1081>(GClass808.GClass773.Instance.method_0));
			this.gclass1058_1.method_40();
			if (!flag && list.Count <= 0)
			{
				if (!this.gclass1058_1.method_10())
				{
					this.gclass1058_1.list_12[0] = genum;
					for (int i = 0; i < this.gclass1058_1.list_4.Count; i++)
					{
						this.gclass1058_1.list_12[i + 1] = genum;
					}
				}
				this.gclass1058_1.genum225_1 = genum;
			}
			else
			{
				if (flag)
				{
					this.gclass1058_1.list_12[0] = genum;
				}
				for (int j = 0; j < this.gclass1058_1.list_4.Count; j++)
				{
					if (this.gclass1058_1.list_4[j].method_2())
					{
						this.gclass1058_1.list_12[j + 1] = genum;
					}
				}
			}
		}
		else if (this.list_1.Count > 0)
		{
			this.gclass902_0.method_18((GEnum142)0, null);
			this.gclass902_0.method_12((GEnum141)3, (GEnum140)128);
			this.gclass902_0.method_23<GClass1056>(this.list_1, false);
			foreach (GClass1056 gclass in this.list_1)
			{
				GClass1058 gclass2 = gclass as GClass1058;
				if (gclass2 != null)
				{
					gclass2.method_40();
					gclass2.list_12[0] = genum;
					for (int k = 0; k < gclass2.list_4.Count; k++)
					{
						gclass2.list_12[k + 1] = genum;
					}
				}
				gclass.genum225_1 = genum;
			}
		}
		if (this.gclass1058_2 == null && this.gclass1063_0 == null)
		{
			this.gclass902_0.method_19(false, false);
		}
	}

	// Token: 0x06002AB2 RID: 10930 RVA: 0x00102F60 File Offset: 0x00101160
	private GEnum223 method_35(GEnum139 genum139_0)
	{
		GEnum223 result = GEnum223.None;
		if (genum139_0 != GEnum139.Whistle)
		{
			if (genum139_0 != GEnum139.Finish)
			{
				if (genum139_0 == GEnum139.Clap)
				{
					result = GEnum223.Clap;
				}
			}
			else
			{
				result = GEnum223.Finish;
			}
		}
		else
		{
			result = GEnum223.Whistle;
		}
		return result;
	}

	// Token: 0x06002AB3 RID: 10931 RVA: 0x00102F8C File Offset: 0x0010118C
	private void method_36(GClass1056 gclass1056_3, GEnum139 genum139_0, bool bool_22)
	{
		if (genum139_0 == GEnum139.NewCombo)
		{
			this.method_37(gclass1056_3);
			return;
		}
		GEnum223 genum = this.method_35(genum139_0);
		if (genum != GEnum223.None)
		{
			bool flag = gclass1056_3 == this.gclass1058_1 && this.gclass1058_1.method_9();
			gclass1056_3.SetHitSound(genum, bool_22, flag);
		}
	}

	// Token: 0x06002AB4 RID: 10932 RVA: 0x00102FD4 File Offset: 0x001011D4
	private void method_37(GClass1056 gclass1056_3)
	{
		bool flag;
		gclass1056_3.SetNewCombo(flag = GClass808.dictionary_0[GEnum139.NewCombo]);
		this.gclass1095_0.method_1(gclass1056_3);
		if (!flag)
		{
			gclass1056_3.int_4 = 0;
		}
	}

	// Token: 0x06002AB5 RID: 10933 RVA: 0x0010300C File Offset: 0x0010120C
	private void method_38(GEnum139 genum139_0)
	{
		GClass1357 gclass = this.gclass1405_0.method_15(genum139_0)[0];
		gclass.list_0.Clear();
		if (GClass808.dictionary_0[genum139_0])
		{
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0.9f, GClass1187.int_2, GClass1187.int_2 + 100, (GEnum264)0));
			return;
		}
		gclass.list_0.Add(new GClass1413(GEnum201.Fade, gclass.float_3, 0.4f, GClass1187.int_2, GClass1187.int_2 + 100, (GEnum264)0));
	}

	// Token: 0x06002AB6 RID: 10934 RVA: 0x001030A0 File Offset: 0x001012A0
	private void method_39()
	{
		if (GClass1595.bool_1)
		{
			if (!this.bool_4)
			{
				this.method_29(GEnum139.DistSnap);
				this.gclass1367_1.SetText(GClass1311.smethod_0(GEnum116.EditorModeCompose_DistanceSpacing) + ":");
				this.gclass1401_0.method_21(GClass1486.gclass1492_3.method_0(), GClass1486.gclass1492_3.method_2(), this.double_0);
				this.method_25(this.double_0);
				this.bool_4 = true;
			}
		}
		else if (this.bool_4)
		{
			this.method_29(GEnum139.DistSnap);
			this.gclass1367_1.SetText(GClass1311.smethod_0(GEnum116.EditorModeCompose_BeatSnapDivisor) + ":");
			this.gclass1401_0.method_21(1.0, 16.0, (double)this.gclass572_0.method_87());
			this.method_23(this.gclass572_0.method_87());
			this.bool_4 = false;
		}
		if (GClass1595.bool_2)
		{
			if (!this.bool_6)
			{
				this.method_29(GEnum139.GridSnap);
				this.bool_6 = true;
				return;
			}
		}
		else if (this.bool_6)
		{
			this.method_29(GEnum139.GridSnap);
			this.bool_6 = false;
		}
	}

	// Token: 0x06002AB7 RID: 10935 RVA: 0x00020B7A File Offset: 0x0001ED7A
	internal void method_40()
	{
		this.method_41(this.list_1);
	}

	// Token: 0x06002AB8 RID: 10936 RVA: 0x001031C4 File Offset: 0x001013C4
	private void method_41(List<GClass1056> list_3)
	{
		if (list_3.Count == 0)
		{
			return;
		}
		this.method_5(false);
		int num = 0;
		this.gclass902_0.method_18((GEnum142)0, null);
		this.gclass902_0.method_12((GEnum141)3, (GEnum140)16384);
		this.gclass902_0.method_12((GEnum141)4, (GEnum140)16384);
		this.gclass902_0.method_12((GEnum141)2, (GEnum140)0);
		this.gclass902_0.method_20<GClass1056>(list_3);
		foreach (GClass1056 gclass in list_3)
		{
			GClass1058 gclass2 = gclass as GClass1058;
			if (gclass2 != null)
			{
				gclass2.method_41();
			}
			gclass.genum224_0 = GEnum224.Default;
			gclass.genum225_0 = GEnum225.None;
			gclass.genum225_1 = GEnum225.None;
			gclass.int_12 = 0;
			gclass.string_1 = string.Empty;
			gclass.int_11 = -1;
			gclass.genum223_0 = GEnum223.None;
		}
		if (num > 0)
		{
			GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.EditorModeCompose_SelectedSampleReset), 2000, (GEnum197)0);
		}
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002AB9 RID: 10937 RVA: 0x001032D8 File Offset: 0x001014D8
	protected void method_42(GClass1056 gclass1056_3)
	{
		if (this.gclass1056_2 != null)
		{
			this.gclass902_0.method_18((GEnum142)0, null);
			this.gclass902_0.method_12((GEnum141)3, (GEnum140)16384);
			this.gclass902_0.method_12((GEnum141)4, (GEnum140)16384);
			this.gclass902_0.method_12((GEnum141)2, (GEnum140)0);
			this.gclass902_0.method_21(gclass1056_3);
			gclass1056_3.genum223_0 = this.gclass1056_2.genum223_0;
			gclass1056_3.genum224_0 = this.gclass1056_2.genum224_0;
			gclass1056_3.genum225_0 = this.gclass1056_2.genum225_0;
			gclass1056_3.genum225_1 = this.gclass1056_2.genum225_1;
			gclass1056_3.string_1 = this.gclass1056_2.string_1;
			gclass1056_3.int_11 = this.gclass1056_2.int_11;
			gclass1056_3.int_12 = this.gclass1056_2.int_12;
			this.gclass902_0.method_19(false, false);
			GClass1233.smethod_4(GClass1311.smethod_0(GEnum116.EditorModeCompose_SampleApplied), GStruct88.YellowGreen, 700, null);
			return;
		}
		GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.EditorModeCompose_SelectNoteBeforeSampleCopy), 1500, (GEnum197)0);
	}

	// Token: 0x06002ABA RID: 10938 RVA: 0x00020B88 File Offset: 0x0001ED88
	private void method_43()
	{
		this.method_30(GEnum139.Whistle, false);
		this.method_30(GEnum139.Finish, false);
		this.method_30(GEnum139.Clap, false);
		this.method_30(GEnum139.NewCombo, false);
	}

	// Token: 0x06002ABB RID: 10939 RVA: 0x001033F4 File Offset: 0x001015F4
	private void method_44(GEnum139 genum139_0)
	{
		foreach (object obj in Enum.GetValues(typeof(GEnum139)))
		{
			GEnum139 genum = (GEnum139)obj;
			if ((genum & genum139_0) > (GEnum139)0)
			{
				this.method_38(genum);
			}
			else
			{
				this.gclass1405_0.method_15(genum)[0].method_15(300, (GEnum264)0, 0);
			}
		}
	}

	// Token: 0x06002ABC RID: 10940 RVA: 0x00020BAB File Offset: 0x0001EDAB
	internal void method_45()
	{
		this.method_41(this.gclass1095_0.list_3);
	}

	// Token: 0x06002ABD RID: 10941 RVA: 0x00020BBE File Offset: 0x0001EDBE
	private void method_46(object sender, EventArgs e)
	{
		this.gclass1360_2.list_0.Clear();
		this.gclass1360_2.FadeIn(200, (GEnum264)0, 0);
	}

	// Token: 0x06002ABE RID: 10942 RVA: 0x00103484 File Offset: 0x00101684
	private void method_47(object sender, EventArgs e)
	{
		if (this.gclass1448_0.method_1())
		{
			this.gclass1360_2.list_0.Clear();
			this.gclass1360_2.FadeIn(200, (GEnum264)0, 0);
			return;
		}
		this.gclass1360_2.list_0.Clear();
		this.gclass1360_2.method_23(0.003921569f, 50, (GEnum264)0);
	}

	// Token: 0x06002ABF RID: 10943 RVA: 0x001034E4 File Offset: 0x001016E4
	private void method_48()
	{
		this.gclass1360_2.bool_1 = false;
		this.gclass1360_2.list_0.Clear();
		this.gclass1360_2.method_15(50, (GEnum264)0, 0);
		this.gclass1360_2.method_35(new EventHandler(this.method_46));
		this.gclass1360_2.method_37(new EventHandler(this.method_47));
		this.gclass1360_1[0].SetTexture(GClass1422.smethod_1("editor-draw-newcombo", (GEnum199)1, null));
	}

	// Token: 0x06002AC0 RID: 10944 RVA: 0x00020BE2 File Offset: 0x0001EDE2
	private void method_49(object sender, EventArgs e)
	{
		this.method_47(this, EventArgs.Empty);
	}

	// Token: 0x06002AC1 RID: 10945 RVA: 0x00103564 File Offset: 0x00101764
	private void method_50(GStruct88 gstruct88_6, int int_4, int int_5, bool bool_22, EventHandler eventHandler_0)
	{
		GClass1447 gclass = new GClass1447(this.gclass1448_0, this.gclass1405_0, new GStruct84(32f, 32f), new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 70), (float)(80 + 20 * int_5)), bool_22);
		GClass1360 gclass2 = new GClass1360(GClass1422.smethod_1("hitcircle", (GEnum199)1, null), (GEnum196)3, GEnum275.TopLeft, (GEnum263)0, new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 70), (float)(80 + 20 * int_5)), 2f, true, new GStruct88(gstruct88_6.R, gstruct88_6.G, gstruct88_6.B, 0), null);
		GClass1360 gclass3 = new GClass1360(GClass1422.smethod_1("hitcircleoverlay", (GEnum199)1, null), (GEnum196)3, GEnum275.TopLeft, (GEnum263)0, new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 70), (float)(80 + 20 * int_5)), 3f, true, GStruct88.TransparentWhite, null);
		gclass2.float_2 = 0.15625f;
		gclass3.float_2 = 0.15625f;
		this.gclass1405_0.method_11(gclass2);
		this.gclass1405_0.method_11(gclass3);
		gclass.list_0.Add(gclass2);
		gclass.list_0.Add(gclass3);
		gclass.int_0 = int_4;
		gclass.method_0(new EventHandler(this.method_32));
		this.gclass1448_0.list_0.Add(gclass);
	}

	// Token: 0x06002AC2 RID: 10946 RVA: 0x001036AC File Offset: 0x001018AC
	private void method_51()
	{
		if (this.list_1.Count != 1)
		{
			this.method_48();
			return;
		}
		GClass1056 gclass = this.list_1[0];
		if (!gclass.IsNewCombo())
		{
			this.method_48();
			return;
		}
		this.gclass1360_1[0].SetTexture(GClass1422.smethod_1("editor-draw-newcombo-expandable", (GEnum199)1, null));
		this.gclass1360_2.bool_1 = true;
		this.gclass1360_2.method_34(new EventHandler(this.method_46));
		this.gclass1360_2.method_36(new EventHandler(this.method_47));
		this.gclass1360_2.method_23(0.003921569f, 0, (GEnum264)0);
		this.gclass1448_0.method_2();
		int count = this.gclass1095_0.list_2.Count;
		int num = gclass.int_5 - gclass.int_4;
		if (num < 0)
		{
			num -= num / this.gclass1095_0.list_2.Count * this.gclass1095_0.list_2.Count;
			num += this.gclass1095_0.list_2.Count;
		}
		int num2 = this.gclass572_0.gclass1095_0.method_55(gclass, true) ? count : (count - 1);
		for (int i = 0; i < num2; i++)
		{
			GStruct88 gstruct88_ = this.gclass1095_0.list_2[(num + i) % count];
			this.method_50(gstruct88_, i, i, i == gclass.int_4, new EventHandler(this.method_32));
		}
	}

	// Token: 0x06002AC3 RID: 10947 RVA: 0x0010381C File Offset: 0x00101A1C
	internal void method_52()
	{
		if (this.list_1.Count == 0)
		{
			if (this.bool_16)
			{
				this.gclass1376_0.method_17(GEnum225.None, true);
				this.gclass1376_1.method_17(GEnum225.None, true);
			}
			return;
		}
		if (this.gclass1058_1 != null)
		{
			GEnum225 genum = GEnum225.None;
			GEnum225 genum2 = GEnum225.None;
			if (this.gclass1058_1.bool_14)
			{
				genum = this.gclass1058_1.genum225_0;
				genum2 = this.gclass1058_1.genum225_1;
			}
			else
			{
				int num;
				bool flag;
				if (this.gclass1058_1.gclass1076_0.method_2())
				{
					genum = this.gclass1058_1.list_11[0];
					genum2 = this.gclass1058_1.list_12[0];
					num = 0;
					flag = true;
				}
				else
				{
					num = this.gclass1058_1.list_4.FindIndex((GClass1081 gclass1081_0) => gclass1081_0.method_2());
					if (num >= 0)
					{
						genum = this.gclass1058_1.list_11[num + 1];
						genum2 = this.gclass1058_1.list_12[num + 1];
						flag = true;
					}
					else
					{
						flag = false;
					}
				}
				if (flag)
				{
					bool flag2 = true;
					bool flag3 = true;
					while (flag2 || flag3)
					{
						if (this.gclass1058_1.list_4[num].method_2())
						{
							if (flag2)
							{
								flag2 = (this.gclass1058_1.list_11[num + 1] == genum);
							}
							if (flag3)
							{
								flag3 = (this.gclass1058_1.list_12[num + 1] == genum2);
							}
						}
						num++;
						if (num >= this.gclass1058_1.list_4.Count)
						{
							break;
						}
					}
					if (!flag2)
					{
						genum = GEnum225.None;
					}
					if (!flag3)
					{
						genum2 = GEnum225.None;
					}
				}
				else
				{
					genum = this.gclass1058_1.genum225_0;
					genum2 = this.gclass1058_1.genum225_1;
				}
			}
			this.gclass1376_0.method_17(genum, true);
			this.gclass1376_1.method_17(genum2, true);
			return;
		}
		GEnum225 genum3 = this.list_1[0].genum225_0;
		GEnum225 genum4 = this.list_1[0].genum225_1;
		bool flag4 = true;
		bool flag5 = true;
		foreach (GClass1056 gclass in this.list_1)
		{
			if (flag4)
			{
				flag4 = (gclass.genum225_0 == genum3);
			}
			if (flag5)
			{
				flag5 = (gclass.genum225_1 == genum4);
			}
			if (!flag4 && !flag5)
			{
				break;
			}
		}
		if (!flag4)
		{
			genum3 = GEnum225.None;
		}
		if (!flag5)
		{
			genum4 = GEnum225.None;
		}
		this.gclass1376_0.method_17(genum3, true);
		this.gclass1376_1.method_17(genum4, true);
	}

	// Token: 0x06002AC4 RID: 10948 RVA: 0x00103AE8 File Offset: 0x00101CE8
	internal void method_53()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		if (this.gclass572_0.genum133_0 != (GEnum133)1 && this.genum130_0 != (GClass808.GEnum130)0 && this.gclass572_0.bool_9)
		{
			this.ClearSelection();
			return;
		}
		bool flag = true;
		bool flag2 = true;
		bool flag3 = true;
		bool flag4 = true;
		bool flag5 = flag;
		if (this.gclass1058_1 != null)
		{
			flag2 = this.gclass1058_1.IsNewCombo();
			if (this.gclass1058_1.bool_14)
			{
				flag4 &= this.gclass1058_1.HasWhistle();
				flag5 &= this.gclass1058_1.HasFinish();
				flag3 &= this.gclass1058_1.HasClap();
			}
			else
			{
				int num = 0;
				for (int i = 0; i < this.gclass1058_1.method_8().Count; i++)
				{
					if (this.gclass1058_1.method_8()[i].method_2())
					{
						flag4 &= this.gclass1058_1.list_10[i].smethod_1(GEnum223.Whistle);
						flag5 &= this.gclass1058_1.list_10[i].smethod_1(GEnum223.Finish);
						flag3 &= this.gclass1058_1.list_10[i].smethod_1(GEnum223.Clap);
						num++;
					}
				}
				if (num == 0)
				{
					flag4 &= this.gclass1058_1.HasWhistle();
					flag5 &= this.gclass1058_1.HasFinish();
					flag3 &= this.gclass1058_1.HasClap();
				}
			}
		}
		else
		{
			foreach (GClass1056 gclass in this.list_1)
			{
				flag2 &= gclass.IsNewCombo();
				flag4 &= gclass.HasWhistle();
				flag5 &= gclass.HasFinish();
				flag3 &= gclass.HasClap();
			}
		}
		this.method_30(GEnum139.Whistle, flag4);
		this.method_30(GEnum139.Finish, flag5);
		this.method_30(GEnum139.Clap, flag3);
		this.method_30(GEnum139.NewCombo, flag2);
	}

	// Token: 0x06002AC5 RID: 10949 RVA: 0x00103CDC File Offset: 0x00101EDC
	internal void method_54(string string_0, int int_4)
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.gclass902_0.method_18((GEnum142)0, null);
		this.gclass902_0.method_12((GEnum141)4, (GEnum140)4096);
		this.gclass902_0.method_23<GClass1056>(this.list_1, false);
		foreach (GClass1056 gclass in this.list_1)
		{
			gclass.int_12 = int_4;
			gclass.method_5(string_0);
		}
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002AC6 RID: 10950 RVA: 0x00103D88 File Offset: 0x00101F88
	internal void method_55(int int_4, int int_5)
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.gclass902_0.method_18((GEnum142)0, null);
		this.gclass902_0.method_12((GEnum141)4, (GEnum140)0);
		this.gclass902_0.method_23<GClass1056>(this.list_1, false);
		foreach (GClass1056 gclass in this.list_1)
		{
			gclass.int_12 = int_5;
			gclass.genum224_0 = (GEnum224)int_4;
		}
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002AC7 RID: 10951 RVA: 0x00103E30 File Offset: 0x00102030
	internal void method_56()
	{
		if (this.gclass572_0.genum149_0 != GEnum149.OsuMania)
		{
			return;
		}
		int num = 0;
		List<GClass1056> list_ = this.gclass1095_0.list_3;
		for (int i = 0; i < list_.Count; i++)
		{
			if (list_[i].int_0 != list_[num].int_0)
			{
				int num2 = i - num;
				if (num2 < 1)
				{
					num2 = 1;
				}
				int num3 = GClass1519.smethod_88((double)list_[num].int_0).int_0;
				for (int j = num; j < i; j++)
				{
					list_[j].int_12 = num3 * 4 / 3 / num2;
				}
				num = i;
			}
		}
	}

	// Token: 0x06002AC8 RID: 10952 RVA: 0x00103ED0 File Offset: 0x001020D0
	protected bool method_57(int int_4, int int_5, int int_6)
	{
		if (GClass1519.genum277_0 == (GEnum277)1)
		{
			return true;
		}
		int num = 0;
		if (int_4 > int_6)
		{
			num = (int_4 - int_6) / 2;
		}
		else if (int_4 < int_5)
		{
			num = (int_4 - int_5) / 2;
		}
		bool flag = num != 0;
		if (flag)
		{
			GClass1519.smethod_3(GClass1519.int_4 + num, false, false);
		}
		return flag;
	}

	// Token: 0x06002AC9 RID: 10953 RVA: 0x00103F14 File Offset: 0x00102114
	internal override void UpdateTimelineObjects()
	{
		this.list_2.Clear();
		this.gclass1367_6.GetTextSize();
		foreach (GClass634 gclass in this.gclass572_0.gclass635_0.list_0)
		{
			if (gclass.int_2 >= this.gclass572_0.int_5 && gclass.int_2 <= this.gclass572_0.int_6)
			{
				float num = this.gclass572_0.method_92((double)gclass.int_2);
				GClass1367 gclass2 = (GClass1367)this.gclass1367_6.Clone();
				gclass2.gstruct84_1 = new GStruct84(num + 5f, 35f);
				gclass2.float_3 = 1f;
				this.gclass572_0.gclass1405_4.method_11(gclass2);
			}
		}
		int num2 = -60000;
		int num3 = 0;
		foreach (GClass1056 gclass3 in this.gclass1095_0.list_4)
		{
			if (gclass3 != this.gclass1056_0)
			{
				GClass1058 gclass4 = gclass3 as GClass1058;
				bool flag = gclass3.int_0 >= this.gclass572_0.int_5 && gclass3.int_0 <= this.gclass572_0.int_6;
				bool flag2 = gclass3.int_1 != gclass3.int_0 && gclass3.int_1 >= this.gclass572_0.int_5 && gclass3.int_1 <= this.gclass572_0.int_6;
				if ((gclass3.GetDuration() > 0 && (flag || flag2)) || (gclass3.int_0 < this.gclass572_0.int_5 && gclass3.int_1 > this.gclass572_0.int_6))
				{
					this.list_2.Add(gclass3);
				}
				num3 = ((gclass3.int_0 == num2) ? (num3 + 1) : 0);
				num2 = gclass3.int_0;
				int num4 = 45 - 2 * num3;
				int num5 = 3 * num3;
				int num6 = 0;
				num4 += 0;
				if (flag)
				{
					float num7 = this.gclass572_0.method_92((double)gclass3.int_0);
					byte byte_ = (byte)Math.Min(255.0, 255.0 * (double)Math.Min(num7 - (float)this.gclass572_0.int_1, (float)this.gclass572_0.int_8 - (num7 - (float)this.gclass572_0.int_1)) / 40.0);
					GStruct88 gstruct = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte_);
					GStruct88 gstruct2 = new GStruct88(gclass3.gstruct88_0.R, gclass3.gstruct88_0.G, gclass3.gstruct88_0.B, byte_);
					GStruct88 gstruct3 = new GStruct88(byte.MaxValue, 0, 0, byte_);
					GClass1360 gclass5 = new GClass1360(GClass1422.smethod_1("hitcircle", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(num7, (float)num4), GClass1405.smethod_4((float)(gclass3.int_0 + num5)), true, gstruct2, gclass3);
					gclass5.float_2 = 0.4f;
					GClass1360 gclass6 = new GClass1360(GClass1422.smethod_1("hitcircleoverlay", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(num7, (float)num4), GClass1405.smethod_4((float)(gclass3.int_0 - 1 + num5)), true, gstruct, null);
					gclass6.float_2 = 0.4f;
					GClass1360 gclass7 = new GClass1368(gclass3.GetComboNumber().ToString(), GClass651.gclass646_0.FontHitCircle, (float)GClass651.gclass646_0.FontHitCircleOverlap, (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(num7, (float)(45 - 3 * num3 + num6)), GClass1405.smethod_4((float)(gclass3.int_0 - 2 + num5)), true, gstruct, false, (GEnum199)7);
					gclass7.float_2 = 0.32f;
					if (gclass3.method_2())
					{
						GClass1360 gclass8 = new GClass1360(GClass1422.smethod_1("hitcircleselect", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(num7, (float)num4), GClass1405.smethod_4((float)(gclass3.int_0 - 3 + num5)), true, (gclass4 == null || !gclass4.gclass1076_0.method_2()) ? gstruct : gstruct3, null);
						gclass8.float_2 = 0.4f;
						this.gclass572_0.gclass1405_4.method_11(gclass8);
					}
					this.gclass572_0.gclass1405_4.method_11(gclass5);
					this.gclass572_0.gclass1405_4.method_11(gclass6);
					this.gclass572_0.gclass1405_4.method_11(gclass7);
				}
				if (flag2)
				{
					float num8 = this.gclass572_0.method_92((double)gclass3.int_1);
					byte byte_2 = (byte)Math.Min(255.0, 255.0 * (double)Math.Min(num8 - (float)this.gclass572_0.int_1, (float)this.gclass572_0.int_8 - (num8 - (float)this.gclass572_0.int_1)) / 40.0);
					GStruct88 gstruct4 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte_2);
					GStruct88 gstruct5 = new GStruct88(gclass3.gstruct88_0.R, gclass3.gstruct88_0.G, gclass3.gstruct88_0.B, byte_2);
					GStruct88 gstruct6 = new GStruct88(byte.MaxValue, 0, 0, byte_2);
					GClass1360 gclass9 = new GClass1360(GClass1422.smethod_1("hitcircle", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(num8, (float)num4), GClass1405.smethod_4((float)(gclass3.int_1 + num5)), true, gstruct5, gclass3);
					gclass9.float_2 = 0.4f;
					GClass1360 gclass10 = new GClass1360(GClass1422.smethod_1("hitcircleoverlay", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(num8, (float)num4), GClass1405.smethod_4((float)(gclass3.int_1 - 1 + num5)), true, gstruct4, null);
					gclass10.float_2 = 0.4f;
					if (gclass3.method_2())
					{
						GClass1360 gclass11 = new GClass1360(GClass1422.smethod_1("hitcircleselect", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(num8, (float)num4), GClass1405.smethod_4((float)(gclass3.int_1 - 3 + num5)), true, (gclass4 == null || gclass4.list_4.Count <= 0 || !gclass4.list_4[gclass4.list_4.Count - 1].method_2()) ? gstruct4 : gstruct6, null);
						gclass11.float_2 = 0.4f;
						this.gclass572_0.gclass1405_4.method_11(gclass11);
					}
					this.gclass572_0.gclass1405_4.method_11(gclass9);
					this.gclass572_0.gclass1405_4.method_11(gclass10);
				}
				if (gclass4 != null && (flag || flag2 || (gclass3.int_0 < this.gclass572_0.int_5 && gclass3.int_1 >= this.gclass572_0.int_6)))
				{
					for (int i = 0; i < gclass4.list_8.Count; i++)
					{
						int num9 = gclass4.list_8[i];
						if (num9 >= this.gclass572_0.int_5 && num9 <= this.gclass572_0.int_6)
						{
							float num10 = this.gclass572_0.method_92((double)num9);
							byte byte_3 = (byte)Math.Min(255.0, 255.0 * (double)Math.Min(num10 - (float)this.gclass572_0.int_1, (float)this.gclass572_0.int_8 - (num10 - (float)this.gclass572_0.int_1)) / 40.0);
							GStruct88 gstruct7 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte_3);
							GStruct88 gstruct8 = new GStruct88(gclass3.gstruct88_0.R, gclass3.gstruct88_0.G, gclass3.gstruct88_0.B, byte_3);
							GStruct88 gstruct9 = new GStruct88(0, 0, 0, byte_3);
							GStruct88 gstruct10 = new GStruct88(byte.MaxValue, 0, 0, byte_3);
							GClass1360 gclass12 = new GClass1360(GClass1422.smethod_1("hitcircle", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(num10, (float)num4), GClass1405.smethod_4((float)(num9 + num5)), true, gstruct8, gclass3);
							gclass12.float_2 = 0.4f;
							GClass1360 gclass13 = new GClass1360(GClass1422.smethod_1("hitcircleoverlay", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(num10, (float)num4), GClass1405.smethod_4((float)(num9 - 1 + num5)), true, gstruct7, null);
							gclass13.float_2 = 0.4f;
							GStruct88 gstruct11 = (gclass12.GetTexture().genum199_0 != (GEnum199)1 || (int)(gclass3.gstruct88_0.R + gclass3.gstruct88_0.G + gclass3.gstruct88_0.B) <= 600) ? gstruct7 : gstruct9;
							GClass1360 gclass14 = new GClass1360(GClass1422.smethod_1("reversearrow", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(num10, (float)num4), GClass1405.smethod_4((float)(num9 - 2 + num5)), true, gstruct11, null);
							gclass14.float_2 = 0.4f;
							this.gclass572_0.gclass1405_4.method_11(gclass14);
							if (i < gclass4.list_4.Count && gclass4.list_4[i].method_2())
							{
								GClass1360 gclass15 = new GClass1360(GClass1422.smethod_1("hitcircleselect", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(num10, (float)num4), GClass1405.smethod_4((float)(num9 - 3 + num5)), true, gstruct10, null);
								gclass15.float_2 = 0.4f;
								this.gclass572_0.gclass1405_4.method_11(gclass15);
							}
							this.gclass572_0.gclass1405_4.method_11(gclass12);
							this.gclass572_0.gclass1405_4.method_11(gclass13);
						}
					}
				}
			}
		}
	}

	// Token: 0x06002ACA RID: 10954 RVA: 0x001048C8 File Offset: 0x00102AC8
	internal override void DrawTimelineContent()
	{
		List<GClass1612> list = new List<GClass1612>();
		foreach (GClass1056 gclass in this.list_2)
		{
			float num = this.gclass572_0.method_92((double)gclass.int_0);
			float num2 = this.gclass572_0.method_92((double)gclass.int_1);
			byte b = 170;
			if (num > (float)(this.gclass572_0.int_1 + this.gclass572_0.int_8 / 2))
			{
				b = (byte)Math.Min(170.0, 170.0 * (double)Math.Min(num - (float)this.gclass572_0.int_1, (float)this.gclass572_0.int_8 - (num - (float)this.gclass572_0.int_1)) / 40.0);
			}
			else if (num2 < (float)(this.gclass572_0.int_1 + this.gclass572_0.int_8 / 2))
			{
				b = (byte)Math.Min(170.0, 170.0 * (double)Math.Min(num2 - (float)this.gclass572_0.int_1, (float)this.gclass572_0.int_8 - (num2 - (float)this.gclass572_0.int_1)) / 40.0);
			}
			float num3 = (float)GClass1095.int_9 / 8f * GClass1187.gclass1433_0.method_2() - 1f;
			num = Math.Max(num * GClass1187.gclass1433_0.method_2(), (float)this.gclass572_0.gstruct83_2.GetLeft() + num3);
			num2 = Math.Min(num2 * GClass1187.gclass1433_0.method_2(), (float)this.gclass572_0.gstruct83_2.GetRight() - num3);
			if (num <= num2)
			{
				list.Clear();
				list.Add(new GClass1612(new GStruct84(num, (float)this.gclass572_0.gstruct83_2.GetTop() + 3f * GClass1187.gclass1433_0.method_2() + (float)this.gclass572_0.gstruct83_2.Height / 2f), new GStruct84(num2, (float)this.gclass572_0.gstruct83_2.GetTop() + 3f * GClass1187.gclass1433_0.method_2() + (float)this.gclass572_0.gstruct83_2.Height / 2f)));
				GClass1187.gclass1383_0.method_3(list, num3, new GStruct88(gclass.gstruct88_0.R, gclass.gstruct88_0.G, gclass.gstruct88_0.B, gclass.method_2() ? byte.MaxValue : b), 0f, "Standard", true, false, 15);
			}
		}
		foreach (GClass634 gclass2 in this.gclass572_0.gclass635_0.list_0)
		{
			int num4 = 0;
			int num5 = 0;
			try
			{
				int num6 = this.gclass1095_0.method_54(gclass2);
				num4 = this.gclass1095_0.list_3[num6 - 1].int_1;
				num5 = ((num6 >= this.gclass1095_0.int_18) ? (gclass2.int_0 + this.gclass1095_0.int_0) : this.gclass1095_0.list_3[num6].int_0);
				goto IL_683;
			}
			catch (ArgumentOutOfRangeException)
			{
				num4 = gclass2.int_2;
				num5 = gclass2.int_0 + this.gclass1095_0.int_0;
				goto IL_683;
			}
			goto IL_36D;
			IL_37C:
			if ((this.gclass572_0.int_5 <= num5 && this.gclass572_0.int_6 >= num5) || (this.gclass572_0.int_5 >= num4 && this.gclass572_0.int_6 <= num5))
			{
				goto IL_3BE;
			}
			continue;
			IL_36D:
			if (this.gclass572_0.int_6 < num4)
			{
				goto IL_37C;
			}
			IL_3BE:
			list.Clear();
			GStruct88 gstruct;
			GStruct88 gstruct2;
			if (gclass2.int_0 - gclass2.int_2 < 50)
			{
				gstruct = new GStruct88(byte.MaxValue, 0, 0, 150);
				gstruct2 = new GStruct88(byte.MaxValue, 0, 0, 150);
			}
			else
			{
				gstruct = (gclass2.bool_3 ? new GStruct88(40, 100, 100, 100) : new GStruct88(100, 100, 100, 100));
				gstruct2 = (gclass2.bool_4 ? new GStruct88(40, 100, 100, 100) : new GStruct88(100, 100, 100, 100));
			}
			list.Add(new GClass1612(new GStruct84(this.gclass572_0.method_93((double)gclass2.int_2), (float)this.gclass572_0.gstruct83_2.GetTop() + 3f * GClass1187.gclass1433_0.method_2() + (float)(this.gclass572_0.gstruct83_2.Height / 2)), new GStruct84(this.gclass572_0.method_93((double)gclass2.int_0), (float)this.gclass572_0.gstruct83_2.GetTop() + 3f * GClass1187.gclass1433_0.method_2() + (float)(this.gclass572_0.gstruct83_2.Height / 2))));
			list.Add(new GClass1613(new GStruct84(this.gclass572_0.method_93((double)gclass2.int_0), (float)this.gclass572_0.gstruct83_2.GetTop() + 3f * GClass1187.gclass1433_0.method_2() + (float)(this.gclass572_0.gstruct83_2.Height / 2)), new GStruct84(this.gclass572_0.method_93((double)num5), (float)this.gclass572_0.gstruct83_2.GetTop() + 3f * GClass1187.gclass1433_0.method_2() + (float)(this.gclass572_0.gstruct83_2.Height / 2)), gstruct2));
			list.Add(new GClass1613(new GStruct84(this.gclass572_0.method_93((double)num4), (float)this.gclass572_0.gstruct83_2.GetTop() + 3f * GClass1187.gclass1433_0.method_2() + (float)(this.gclass572_0.gstruct83_2.Height / 2)), new GStruct84(this.gclass572_0.method_93((double)gclass2.int_2), (float)this.gclass572_0.gstruct83_2.GetTop() + 3f * GClass1187.gclass1433_0.method_2() + (float)(this.gclass572_0.gstruct83_2.Height / 2)), gstruct));
			GClass1187.gclass1383_0.method_3(list, (float)(GClass1095.int_9 / 8) * GClass1187.gclass1433_0.method_2() - 1f, new GStruct88(100, 100, 100, 150), 0f, "NoBlur", false, false, 15);
			continue;
			IL_683:
			if (this.gclass572_0.int_5 <= num4)
			{
				goto IL_36D;
			}
			goto IL_37C;
		}
	}

	// Token: 0x06002ACB RID: 10955 RVA: 0x00020BF0 File Offset: 0x0001EDF0
	protected virtual bool IsToolAvailable(GClass808.GEnum130 genum130_1)
	{
		return genum130_1 <= (GClass808.GEnum130)3;
	}

	// Token: 0x06002ACC RID: 10956 RVA: 0x00104FCC File Offset: 0x001031CC
	internal void method_58(bool bool_22)
	{
		this.method_5(true);
		GClass1076 object_ = new GClass1076(this.gclass1095_0, this.gstruct84_4, this.gclass572_0.method_95(), false, (!bool_22) ? GEnum223.Normal : GEnum223.Clap, 0);
		this.gclass902_0.method_14((GEnum142)0, (GEnum141)8, null);
		this.gclass1095_0.AddHitObject(object_, true, true);
		this.gclass1095_0.method_0(true);
		this.gclass902_0.method_22(object_, false);
		this.gclass902_0.method_25<GClass1056>(this.gclass1095_0.list_5, (GEnum140)65536, false);
		this.gclass1095_0.list_5.Clear();
		this.gclass572_0.bool_14 = true;
		this.gclass572_0.method_1(true);
	}

	// Token: 0x06002ACD RID: 10957 RVA: 0x00105088 File Offset: 0x00103288
	internal void method_59()
	{
		this.gclass572_0.bool_5 = !this.gclass572_0.bool_5;
		if (this.gclass572_0.bool_5)
		{
			this.method_62((GClass808.GEnum130)1);
		}
		GClass1233.smethod_1(this.gclass572_0.bool_5 ? GClass1311.smethod_0(GEnum116.EditorModeCompose_LiveMappingEnabled) : GClass1311.smethod_0(GEnum116.EditorModeCompose_LiveMappingDisabled), 3000, (GEnum197)0);
	}

	// Token: 0x06002ACE RID: 10958 RVA: 0x001050F0 File Offset: 0x001032F0
	internal bool method_60(int int_4, int int_5, double double_1, double double_2)
	{
		if (int_4 < 3)
		{
			return false;
		}
		int num = this.gclass572_0.method_95();
		double num2 = GClass1519.smethod_87((double)num, false) / (double)this.gclass572_0.method_87();
		double sliderVelocityAt = this.gclass572_0.gclass808_0.gclass1095_0.GetSliderVelocityAt(GClass1519.int_4);
		double double_3 = GClass1614.smethod_28(GClass572.smethod_5(double_2, sliderVelocityAt, num2), int_4);
		this.method_18(false);
		GStruct84 gstruct = this.method_80(true);
		bool flag = true;
		for (int i = 1; i <= int_4 * int_5; i++)
		{
			GStruct84 gstruct2 = GClass1614.smethod_30(double_3, int_4, gstruct, double_1, i);
			bool flag2 = this.method_61() || (flag && GClass808.dictionary_0[GEnum139.NewCombo]);
			GClass1076 gclass1056_ = new GClass1076(this.gclass1095_0, gstruct2, num, flag2, GClass808.dictionary_0[GEnum139.Whistle], GClass808.dictionary_0[GEnum139.Finish], GClass808.dictionary_0[GEnum139.Clap], 0);
			this.gclass1095_0.AddHitObject(gclass1056_, true, true);
			this.SelectObject(gclass1056_);
			flag = false;
			num = this.gclass572_0.gclass813_0.method_26((double)num + num2);
		}
		this.gclass902_0.method_13((GEnum142)0, (GEnum141)8, (GEnum140)0);
		this.gclass902_0.method_23<GClass1056>(this.list_1, true);
		this.gclass902_0.method_25<GClass1056>(this.gclass1095_0.list_5, (GEnum140)65536, false);
		this.gclass572_0.bool_12 = true;
		this.gclass1095_0.method_0(true);
		this.gclass1095_0.list_5.Clear();
		return true;
	}

	// Token: 0x06002ACF RID: 10959 RVA: 0x00020BF9 File Offset: 0x0001EDF9
	private bool method_61()
	{
		return this.gclass1095_0.list_3.FindLast((GClass1056 gclass1056_3) => gclass1056_3.int_1 < GClass1519.int_4 && gclass1056_3 != this.gclass1056_0) is GClass1062;
	}

	// Token: 0x06002AD0 RID: 10960 RVA: 0x00105274 File Offset: 0x00103474
	internal void method_62(GClass808.GEnum130 genum130_1)
	{
		if (!this.IsToolAvailable(genum130_1))
		{
			return;
		}
		this.method_65();
		if (this.genum130_0 == (GClass808.GEnum130)0 && genum130_1 != this.genum130_0)
		{
			this.ClearSelection();
		}
		this.genum130_0 = genum130_1;
		for (int i = 0; i < this.gclass1360_0.Length; i++)
		{
			if (i != (int)this.genum130_0)
			{
				this.gclass1360_0[i].list_0.Add(new GClass1413(GEnum201.Fade, this.gclass1360_0[i].float_3, 0.4f, GClass1187.int_2, GClass1187.int_2 + 100, (GEnum264)0));
			}
			else
			{
				this.gclass1360_0[i].list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0.9f, GClass1187.int_2, GClass1187.int_2 + 100, (GEnum264)0));
			}
		}
	}

	// Token: 0x06002AD1 RID: 10961 RVA: 0x00105338 File Offset: 0x00103538
	private void method_63(object sender, EventArgs e)
	{
		if (this.IsEditingSliderPath())
		{
			return;
		}
		for (int i = 0; i < this.gclass1360_0.Length; i++)
		{
			if (this.gclass1360_0[i].Equals(sender))
			{
				GClass808.GEnum130 genum130_ = (GClass808.GEnum130)i;
				this.method_62(genum130_);
				return;
			}
		}
	}

	// Token: 0x06002AD2 RID: 10962 RVA: 0x00020C1F File Offset: 0x0001EE1F
	internal void method_64()
	{
		if (this.gclass1056_0 != null)
		{
			this.gclass1095_0.method_19(this.gclass1056_0, true);
		}
	}

	// Token: 0x06002AD3 RID: 10963 RVA: 0x00020C3C File Offset: 0x0001EE3C
	internal void method_65()
	{
		this.method_69(true);
		this.method_67();
	}

	// Token: 0x06002AD4 RID: 10964 RVA: 0x00020C4B File Offset: 0x0001EE4B
	internal bool method_66()
	{
		return this.gclass1058_2 != null || this.gclass1063_0 != null;
	}

	// Token: 0x06002AD5 RID: 10965 RVA: 0x00020C60 File Offset: 0x0001EE60
	private void method_67()
	{
		this.method_68(this.gclass572_0.method_95());
	}

	// Token: 0x06002AD6 RID: 10966 RVA: 0x0010537C File Offset: 0x0010357C
	private void method_68(int int_4)
	{
		if (this.gclass1063_0 != null && this.bool_17)
		{
			if (int_4 != this.gclass1063_0.int_1)
			{
				this.gclass1063_0.SetEndTime(Math.Max(this.gclass1063_0.int_0, int_4));
			}
			if (this.gclass1063_0.int_1 <= this.gclass1063_0.int_0)
			{
				this.gclass1095_0.method_19(this.gclass1063_0, true);
			}
			this.gclass1063_0 = null;
			this.gclass572_0.bool_14 = true;
			this.gclass572_0.method_1(true);
		}
	}

	// Token: 0x06002AD7 RID: 10967 RVA: 0x00105410 File Offset: 0x00103610
	private void method_69(bool bool_22)
	{
		if (this.gclass1058_2 != null && this.bool_17)
		{
			if (this.gclass1058_2.list_5.Count != 1)
			{
				if (this.gclass1058_2.double_0 != 0.0)
				{
					if (bool_22)
					{
						this.gclass1058_2.method_15(true, false);
						goto IL_60;
					}
					goto IL_60;
				}
			}
			this.gclass1095_0.method_19(this.gclass1058_2, true);
			IL_60:
			this.gclass572_0.bool_14 = true;
			this.gclass572_0.method_1(true);
			this.gclass1058_2 = null;
		}
	}

	// Token: 0x06002AD8 RID: 10968 RVA: 0x0010549C File Offset: 0x0010369C
	protected virtual void MoveSelectionTo(float float_0, float float_1, bool bool_22)
	{
		if (GClass808.dictionary_0[GEnum139.NoteLock])
		{
			return;
		}
		List<GClass1056> list = this.list_1.Where(new Func<GClass1056, bool>(GClass808.GClass773.Instance.method_2)).ToList<GClass1056>();
		if (list.Count == 0)
		{
			return;
		}
		if (bool_22 && !this.bool_2)
		{
			this.gclass902_0.method_16<GClass1056>((GEnum142)0, (GEnum141)1, list);
			this.bool_2 = true;
		}
		foreach (GClass1056 gclass in list)
		{
			gclass.method_4();
		}
		bool flag = true;
		GClass1056 gclass2 = GClass14.ListFirstOrDefault<GClass1056>(list);
		if (gclass2 == null)
		{
			return;
		}
		if (this.bool_3)
		{
			float_0 = (float)this.gclass806_0.method_3(float_0);
			float_1 = (float)this.gclass806_0.method_3(float_1);
		}
		float num = Math.Min(512f, Math.Max(0f, float_0)) - gclass2.gstruct84_0.X;
		float num2 = Math.Min(384f, Math.Max(0f, float_1)) - gclass2.gstruct84_0.Y;
		foreach (GClass1056 gclass3 in list)
		{
			if (!GClass1187.gclass1387_0.method_22(new GStruct84(gclass3.gstruct84_0.X + num, gclass3.gstruct84_0.Y + num2)) || !GClass1187.gclass1387_0.method_22(new GStruct84(gclass3.GetCurrentPosition().X + num, gclass3.GetCurrentPosition().Y + num2)))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			if (num != 0f || num2 != 0f)
			{
				this.bool_8 = true;
				foreach (GClass1056 gclass4 in list)
				{
					gclass4.SetPosition(new GStruct84((float)((int)(gclass4.gstruct84_0.X + num)), (float)((int)(gclass4.gstruct84_0.Y + num2))), false);
				}
				return;
			}
		}
	}

	// Token: 0x06002AD9 RID: 10969 RVA: 0x001056D8 File Offset: 0x001038D8
	private void method_70()
	{
		List<GClass1056> list_ = this.gclass1095_0.list_3;
		for (int i = 1; i < list_.Count; i++)
		{
			if (list_[i].method_2() && list_[i - 1].CompareTo(list_[i]) == 0)
			{
				GClass1056 value = list_[i];
				list_[i] = list_[i - 1];
				list_[i - 1] = value;
			}
		}
		this.gclass1095_0.method_0(false);
	}

	// Token: 0x06002ADA RID: 10970 RVA: 0x00105758 File Offset: 0x00103958
	private void method_71()
	{
		List<GClass1056> list_ = this.gclass1095_0.list_3;
		for (int i = 0; i < list_.Count - 1; i++)
		{
			if (list_[i].method_2() && list_[i].CompareTo(list_[i + 1]) == 0)
			{
				GClass1056 value = list_[i + 1];
				list_[i + 1] = list_[i];
				list_[i] = value;
			}
		}
		this.gclass1095_0.method_0(false);
	}

	// Token: 0x06002ADB RID: 10971 RVA: 0x00020C73 File Offset: 0x0001EE73
	internal void method_72()
	{
		if (this.list_1.Count != 0)
		{
			this.method_5(false);
			this.gclass572_0.gclass813_0.method_24(-1);
		}
	}

	// Token: 0x06002ADC RID: 10972 RVA: 0x00020C9A File Offset: 0x0001EE9A
	internal void method_73()
	{
		if (this.list_1.Count != 0)
		{
			this.method_5(false);
			this.gclass572_0.gclass813_0.method_24(1);
		}
	}

	// Token: 0x06002ADD RID: 10973 RVA: 0x001057D8 File Offset: 0x001039D8
	internal void method_74()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.method_5(false);
		this.list_1.Sort();
		this.gclass902_0.method_16<GClass1056>((GEnum142)0, (GEnum141)26, this.list_1);
		this.list_1.ForEach(new Action<GClass1056>(GClass808.GClass773.Instance.method_3));
		this.method_6(false);
		this.bool_14 = this.bool_12;
		int num = this.list_1[0].int_1;
		int num2 = this.list_1[0].int_0;
		bool[] array = new bool[this.list_1.Count];
		for (int i = 0; i < this.list_1.Count; i++)
		{
			array[i] = this.list_1[i].IsNewCombo();
			if (this.list_1[i].int_1 > num)
			{
				num = this.list_1[i].int_1;
			}
			if (this.list_1[i].int_0 < num2)
			{
				num2 = this.list_1[i].int_0;
			}
		}
		bool flag = this.gclass572_0.genum149_0 == GEnum149.OsuMania;
		int num3 = 1;
		foreach (GClass1056 gclass in this.list_1)
		{
			gclass.SetNewCombo(array[this.list_1.Count - num3]);
			num3++;
			int num4 = num2 + (num - gclass.int_1);
			if (!flag)
			{
				gclass.SetStartTime(num4);
				if (gclass.HasObjectType(GEnum165.Slider))
				{
					((GClass1058)gclass).method_19();
				}
			}
			else
			{
				int num5 = this.gclass572_0.gclass813_0.method_25((double)num4);
				if (Math.Abs(num5 - num4) == 1)
				{
					num4 = num5;
				}
				gclass.SetStartTime(num4);
				if (gclass.HasObjectType(GEnum165.Hold))
				{
					int num6 = this.gclass572_0.gclass813_0.method_25((double)gclass.int_1);
					if (Math.Abs(num6 - gclass.int_1) == 1)
					{
						gclass.SetEndTime(num6);
					}
				}
			}
		}
		this.bool_16 = true;
		this.gclass1095_0.method_0(true);
		if (!this.gclass902_0.method_6())
		{
			this.gclass572_0.method_1(true);
		}
	}

	// Token: 0x06002ADE RID: 10974 RVA: 0x00105A48 File Offset: 0x00103C48
	internal virtual void FlipHorizontally()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.method_5(false);
		this.gclass902_0.method_18((GEnum142)0, null);
		this.gclass902_0.method_12((GEnum141)24, (GEnum140)1);
		this.gclass902_0.method_23<GClass1056>(this.list_1, false);
		this.list_1.ForEach(new Action<GClass1056>(GClass808.GClass773.Instance.method_4));
		this.method_6(false);
		this.bool_14 = this.bool_12;
		foreach (GClass1056 gclass in this.list_1)
		{
			GStruct84 gstruct = GClass1614.smethod_22(gclass.gstruct84_0, 512f);
			if (gclass.HasObjectType(GEnum165.Slider))
			{
				GClass1058 gclass2 = (GClass1058)gclass;
				for (int i = 0; i < gclass2.list_5.Count; i++)
				{
					gclass2.list_5[i] = GClass1614.smethod_22(gclass2.list_5[i], 512f);
				}
				gclass2.gclass1076_0.SetPosition(gstruct, false);
				gclass2.gstruct84_0 = (gclass2.gstruct84_1 = gstruct);
				gclass2.RebuildPathAndTiming(true);
			}
			else
			{
				gclass.SetPosition(gstruct, false);
			}
		}
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002ADF RID: 10975 RVA: 0x00105BB8 File Offset: 0x00103DB8
	internal virtual void FlipVertically()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.method_5(false);
		this.gclass902_0.method_18((GEnum142)0, null);
		this.gclass902_0.method_12((GEnum141)24, (GEnum140)2);
		this.gclass902_0.method_23<GClass1056>(this.list_1, false);
		this.list_1.ForEach(new Action<GClass1056>(GClass808.GClass773.Instance.method_5));
		this.method_6(false);
		this.bool_14 = this.bool_12;
		foreach (GClass1056 gclass in this.list_1)
		{
			GStruct84 gstruct = GClass1614.smethod_21(gclass.gstruct84_0, 384f);
			if (gclass.HasObjectType(GEnum165.Slider))
			{
				GClass1058 gclass2 = (GClass1058)gclass;
				for (int i = 0; i < gclass2.list_5.Count; i++)
				{
					gclass2.list_5[i] = GClass1614.smethod_21(gclass2.list_5[i], 384f);
				}
				gclass2.gclass1076_0.SetPosition(gstruct, false);
				gclass2.gstruct84_0 = (gclass2.gstruct84_1 = gstruct);
				gclass2.RebuildPathAndTiming(true);
			}
			else
			{
				gclass.SetPosition(gstruct, false);
			}
		}
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002AE0 RID: 10976 RVA: 0x00105D28 File Offset: 0x00103F28
	internal void method_75()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.method_5(false);
		this.gclass902_0.method_18((GEnum142)0, null);
		this.gclass902_0.method_12((GEnum141)25, (GEnum140)8);
		this.gclass902_0.method_23<GClass1056>(this.list_1, false);
		this.list_1.ForEach(new Action<GClass1056>(GClass808.GClass773.Instance.method_6));
		this.method_6(false);
		this.bool_14 = this.bool_12;
		GStruct84 gstruct = this.method_80(true);
		foreach (GClass1056 gclass in this.list_1)
		{
			GStruct84 gstruct2 = GClass1614.smethod_24(gclass.gstruct84_0, gstruct);
			if (gclass.HasObjectType(GEnum165.Slider))
			{
				GClass1058 gclass2 = (GClass1058)gclass;
				for (int i = 0; i < gclass2.list_5.Count; i++)
				{
					gclass2.list_5[i] = GClass1614.smethod_24(gclass2.list_5[i], gstruct);
				}
				gclass2.gclass1076_0.SetPosition(gstruct2, false);
				gclass2.gstruct84_0 = (gclass2.gstruct84_1 = gstruct2);
				gclass2.RebuildPathAndTiming(true);
			}
			else
			{
				gclass.SetPosition(gstruct2, false);
			}
		}
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002AE1 RID: 10977 RVA: 0x00105E9C File Offset: 0x0010409C
	internal void method_76()
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.method_5(false);
		this.gclass902_0.method_18((GEnum142)0, null);
		this.gclass902_0.method_12((GEnum141)25, (GEnum140)4);
		this.gclass902_0.method_23<GClass1056>(this.list_1, false);
		this.list_1.ForEach(delegate(GClass1056 gclass1056_0)
		{
			gclass1056_0.method_4();
		});
		this.method_6(false);
		this.bool_14 = this.bool_12;
		GStruct84 gstruct = this.method_80(true);
		foreach (GClass1056 gclass in this.list_1)
		{
			GStruct84 gstruct2 = GClass1614.smethod_23(gclass.gstruct84_0, gstruct);
			if (gclass.HasObjectType(GEnum165.Slider))
			{
				GClass1058 gclass2 = (GClass1058)gclass;
				for (int i = 0; i < gclass2.list_5.Count; i++)
				{
					gclass2.list_5[i] = GClass1614.smethod_23(gclass2.list_5[i], gstruct);
				}
				gclass2.gclass1076_0.SetPosition(gstruct2, false);
				gclass2.gstruct84_0 = (gclass2.gstruct84_1 = gstruct2);
				gclass2.RebuildPathAndTiming(true);
			}
			else
			{
				gclass.SetPosition(gstruct2, false);
			}
		}
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002AE2 RID: 10978 RVA: 0x00106020 File Offset: 0x00104220
	internal void method_77(int int_4, bool bool_22)
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.list_1.ForEach(new Action<GClass1056>(GClass808.GClass773.Instance.method_7));
		GStruct84 gstruct = this.method_80(bool_22);
		foreach (GClass1056 gclass in this.list_1)
		{
			GStruct84 gstruct2 = GClass1614.smethod_25(gclass.gstruct84_0, gstruct, int_4);
			if (gclass.HasObjectType(GEnum165.Slider))
			{
				GClass1058 gclass2 = (GClass1058)gclass;
				for (int i = 0; i < gclass2.list_5.Count; i++)
				{
					gclass2.list_5[i] = GClass1614.smethod_25(gclass2.list_5[i], gstruct, int_4);
				}
				gclass2.gclass1076_0.SetPosition(gstruct2, false);
				gclass2.gstruct84_0 = (gclass2.gstruct84_1 = gstruct2);
				gclass2.RebuildPathAndTiming(true);
			}
			else
			{
				gclass.SetPosition(gstruct2, false);
			}
		}
	}

	// Token: 0x06002AE3 RID: 10979 RVA: 0x00106138 File Offset: 0x00104338
	internal void method_78(GStruct84 gstruct84_6, bool bool_22)
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.list_1.ForEach(delegate(GClass1056 gclass1056_0)
		{
			gclass1056_0.method_4();
		});
		GStruct84 gstruct = this.method_80(bool_22);
		foreach (GClass1056 gclass in this.list_1)
		{
			GStruct84 gstruct2 = GClass1614.smethod_27(gclass.gstruct84_0, gstruct, gstruct84_6);
			if (gclass.HasObjectType(GEnum165.Slider))
			{
				GClass1058 gclass2 = (GClass1058)gclass;
				for (int i = 0; i < gclass2.list_5.Count; i++)
				{
					gclass2.list_5[i] = GClass1614.smethod_27(gclass2.list_5[i], gstruct, gstruct84_6);
				}
				gclass2.gclass1076_0.SetPosition(gstruct2, false);
				gclass2.gstruct84_0 = (gclass2.gstruct84_1 = gstruct2);
				gclass2.double_0 = 0.0;
				gclass2.RebuildPathAndTiming(true);
			}
			else
			{
				gclass.SetPosition(gstruct2, false);
			}
		}
		this.gclass572_0.bool_12 = true;
	}

	// Token: 0x06002AE4 RID: 10980 RVA: 0x0010627C File Offset: 0x0010447C
	internal void method_79(int int_4, int int_5, bool bool_22)
	{
		if (this.list_1.Count == 0)
		{
			return;
		}
		this.gclass902_0.method_18((GEnum142)0, null);
		this.gclass902_0.method_12((GEnum141)1, (!bool_22) ? ((GEnum140)256) : ((GEnum140)0));
		this.gclass902_0.method_23<GClass1056>(this.list_1, false);
		this.list_1.ForEach(delegate(GClass1056 gclass1056_0)
		{
			gclass1056_0.method_4();
		});
		foreach (GClass1056 gclass in this.list_1)
		{
			gclass.SetPosition(bool_22 ? new GStruct84(gclass.gstruct84_0.X + (float)int_4, gclass.gstruct84_0.Y + (float)int_5) : new GStruct84((float)int_4, (float)int_5), false);
		}
		this.gclass902_0.method_19(false, false);
		this.gclass902_0.bool_7 = true;
	}

	// Token: 0x06002AE5 RID: 10981 RVA: 0x00106390 File Offset: 0x00104590
	internal GStruct84 method_80(bool bool_22)
	{
		if (bool_22)
		{
			return new GStruct84(256f, 192f);
		}
		GStruct84 result = GStruct84.Zero;
		foreach (GClass1056 gclass in this.list_1)
		{
			result += gclass.gstruct84_1;
		}
		result.X /= (float)this.list_1.Count;
		result.Y /= (float)this.list_1.Count;
		return result;
	}

	// Token: 0x06002AE6 RID: 10982 RVA: 0x00106434 File Offset: 0x00104634
	internal float method_81(bool bool_22)
	{
		if (this.list_1.Count == 0)
		{
			return -1f;
		}
		GStruct84 gstruct = this.method_80(bool_22);
		float num = gstruct.X;
		float num2 = gstruct.Y;
		float num3 = gstruct.X;
		float num4 = gstruct.Y;
		foreach (GClass1056 gclass in this.list_1)
		{
			num = Math.Min(gclass.gstruct84_0.X, num);
			num2 = Math.Min(gclass.gstruct84_0.Y, num2);
			num3 = Math.Max(gclass.gstruct84_0.X, num3);
			num4 = Math.Max(gclass.gstruct84_0.Y, num4);
			if (gclass.HasObjectType(GEnum165.Slider))
			{
				GClass1058 gclass2 = (GClass1058)gclass;
				num = Math.Min(gclass2.GetEndPosition().X, num);
				num2 = Math.Min(gclass2.GetEndPosition().Y, num2);
				num3 = Math.Max(gclass2.GetEndPosition().X, num3);
				num4 = Math.Max(gclass2.GetEndPosition().Y, num4);
			}
		}
		num -= gstruct.X;
		num2 -= gstruct.Y;
		num3 -= gstruct.X;
		num4 -= gstruct.Y;
		float num5 = (0f - gstruct.X) / num;
		float num6 = (0f - gstruct.Y) / num2;
		float num7 = (num3 == 0f) ? num5 : ((512f - gstruct.X) / num3);
		float num8 = (num4 == 0f) ? num6 : ((384f - gstruct.Y) / num4);
		if (num == 0f)
		{
			num5 = num7;
		}
		if (num2 == 0f)
		{
			num6 = num8;
		}
		if (num == 0f && num3 == 0f && num2 == 0f && num4 == 0f)
		{
			return -1f;
		}
		if (num == 0f && num3 == 0f)
		{
			return Math.Min(num6, num8);
		}
		if (num2 == 0f && num4 == 0f)
		{
			return Math.Min(num5, num7);
		}
		return Math.Min(Math.Min(num5, num7), Math.Min(num6, num8));
	}

	// Token: 0x04001F0D RID: 7949
	private static readonly GStruct88 gstruct88_0 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 150);

	// Token: 0x04001F0E RID: 7950
	private static readonly GStruct88 gstruct88_1 = new GStruct88(0, 0, 0, 100);

	// Token: 0x04001F0F RID: 7951
	private static readonly GStruct88 gstruct88_2 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	// Token: 0x04001F10 RID: 7952
	private static readonly GStruct88 gstruct88_3 = new GStruct88(byte.MaxValue, 40, 40, byte.MaxValue);

	// Token: 0x04001F11 RID: 7953
	private GEnum167 genum167_0 = GEnum167.PerfectCurve;

	// Token: 0x04001F12 RID: 7954
	protected readonly GStruct88 gstruct88_4 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 20);

	// Token: 0x04001F13 RID: 7955
	private readonly GStruct88 gstruct88_5 = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 50);

	// Token: 0x04001F14 RID: 7956
	protected bool bool_2;

	// Token: 0x04001F15 RID: 7957
	protected bool bool_3;

	// Token: 0x04001F16 RID: 7958
	internal GClass1401 gclass1401_0;

	// Token: 0x04001F17 RID: 7959
	private GClass1367 gclass1367_0;

	// Token: 0x04001F18 RID: 7960
	private GClass1360[] gclass1360_0;

	// Token: 0x04001F19 RID: 7961
	internal List<GClass1056> list_0;

	// Token: 0x04001F1A RID: 7962
	protected GClass808.GEnum130 genum130_0;

	// Token: 0x04001F1B RID: 7963
	internal GClass1056 gclass1056_0;

	// Token: 0x04001F1C RID: 7964
	private double double_0;

	// Token: 0x04001F1D RID: 7965
	private bool bool_4;

	// Token: 0x04001F1E RID: 7966
	protected GStruct84 gstruct84_0;

	// Token: 0x04001F1F RID: 7967
	protected GStruct84 gstruct84_1;

	// Token: 0x04001F20 RID: 7968
	internal bool bool_5;

	// Token: 0x04001F21 RID: 7969
	private GStruct84 gstruct84_2;

	// Token: 0x04001F22 RID: 7970
	private int int_0;

	// Token: 0x04001F23 RID: 7971
	private bool bool_6;

	// Token: 0x04001F24 RID: 7972
	private GClass629 gclass629_0;

	// Token: 0x04001F25 RID: 7973
	private bool bool_7;

	// Token: 0x04001F26 RID: 7974
	protected GClass1056 gclass1056_1;

	// Token: 0x04001F27 RID: 7975
	private GClass1058 gclass1058_0;

	// Token: 0x04001F28 RID: 7976
	protected bool bool_8;

	// Token: 0x04001F29 RID: 7977
	protected bool bool_9;

	// Token: 0x04001F2A RID: 7978
	private bool bool_10;

	// Token: 0x04001F2B RID: 7979
	private GClass634 gclass634_0;

	// Token: 0x04001F2C RID: 7980
	internal bool bool_11;

	// Token: 0x04001F2D RID: 7981
	internal bool bool_12;

	// Token: 0x04001F2E RID: 7982
	internal bool bool_13;

	// Token: 0x04001F2F RID: 7983
	internal bool bool_14;

	// Token: 0x04001F30 RID: 7984
	private bool bool_15;

	// Token: 0x04001F31 RID: 7985
	internal List<GClass1056> list_1;

	// Token: 0x04001F32 RID: 7986
	internal GClass1058 gclass1058_1;

	// Token: 0x04001F33 RID: 7987
	internal int int_1;

	// Token: 0x04001F34 RID: 7988
	protected bool bool_16;

	// Token: 0x04001F35 RID: 7989
	private GClass1367 gclass1367_1;

	// Token: 0x04001F36 RID: 7990
	private bool bool_17 = true;

	// Token: 0x04001F37 RID: 7991
	internal GClass1058 gclass1058_2;

	// Token: 0x04001F38 RID: 7992
	private GStruct84 gstruct84_3;

	// Token: 0x04001F39 RID: 7993
	private bool bool_18;

	// Token: 0x04001F3A RID: 7994
	private GClass1360[] gclass1360_1;

	// Token: 0x04001F3B RID: 7995
	internal static Dictionary<GEnum139, bool> dictionary_0;

	// Token: 0x04001F3C RID: 7996
	private GClass1063 gclass1063_0;

	// Token: 0x04001F3D RID: 7997
	private int int_2;

	// Token: 0x04001F3E RID: 7998
	private int int_3;

	// Token: 0x04001F3F RID: 7999
	private GClass1367 gclass1367_2;

	// Token: 0x04001F40 RID: 8000
	private GStruct84 gstruct84_4;

	// Token: 0x04001F41 RID: 8001
	private GClass1612 gclass1612_0;

	// Token: 0x04001F42 RID: 8002
	private bool bool_19;

	// Token: 0x04001F43 RID: 8003
	private bool bool_20;

	// Token: 0x04001F44 RID: 8004
	private GStruct84 gstruct84_5;

	// Token: 0x04001F45 RID: 8005
	private GClass1360 gclass1360_2;

	// Token: 0x04001F46 RID: 8006
	private GClass1448 gclass1448_0;

	// Token: 0x04001F47 RID: 8007
	private GClass1367 gclass1367_3;

	// Token: 0x04001F48 RID: 8008
	private GClass1367 gclass1367_4;

	// Token: 0x04001F49 RID: 8009
	internal GClass1376 gclass1376_0;

	// Token: 0x04001F4A RID: 8010
	internal GClass1376 gclass1376_1;

	// Token: 0x04001F4B RID: 8011
	protected GClass1367 gclass1367_5;

	// Token: 0x04001F4C RID: 8012
	protected CoordinateForm coordinateForm_0;

	// Token: 0x04001F4D RID: 8013
	protected GClass1056 gclass1056_2;

	// Token: 0x04001F4E RID: 8014
	private bool bool_21;

	// Token: 0x04001F4F RID: 8015
	internal GClass1095 gclass1095_1;

	// Token: 0x04001F50 RID: 8016
	private List<GClass1056> list_2 = new List<GClass1056>();

	// Token: 0x04001F51 RID: 8017
	private GClass1367 gclass1367_6;

	// Token: 0x0200056D RID: 1389
	[Serializable]
	public sealed class GClass773
	{
		// Token: 0x06002AEC RID: 10988 RVA: 0x00020D2D File Offset: 0x0001EF2D
		internal bool method_0(GClass1081 gclass1081_0)
		{
			return gclass1081_0.method_2();
		}

		// Token: 0x06002AED RID: 10989 RVA: 0x00020D35 File Offset: 0x0001EF35
		internal bool method_1(GClass1357 gclass1357_0)
		{
			return gclass1357_0.object_0 != null;
		}

		// Token: 0x06002AEE RID: 10990 RVA: 0x00020D40 File Offset: 0x0001EF40
		internal bool method_2(GClass1056 gclass1056_0)
		{
			return !(gclass1056_0 is GClass1062);
		}

		// Token: 0x06002AEF RID: 10991 RVA: 0x00020D4E File Offset: 0x0001EF4E
		internal void method_3(GClass1056 gclass1056_0)
		{
			gclass1056_0.method_4();
		}

		// Token: 0x06002AF0 RID: 10992 RVA: 0x00020D4E File Offset: 0x0001EF4E
		internal void method_4(GClass1056 gclass1056_0)
		{
			gclass1056_0.method_4();
		}

		// Token: 0x06002AF1 RID: 10993 RVA: 0x00020D4E File Offset: 0x0001EF4E
		internal void method_5(GClass1056 gclass1056_0)
		{
			gclass1056_0.method_4();
		}

		// Token: 0x06002AF2 RID: 10994 RVA: 0x00020D4E File Offset: 0x0001EF4E
		internal void method_6(GClass1056 gclass1056_0)
		{
			gclass1056_0.method_4();
		}

		// Token: 0x06002AF3 RID: 10995 RVA: 0x00020D4E File Offset: 0x0001EF4E
		internal void method_7(GClass1056 gclass1056_0)
		{
			gclass1056_0.method_4();
		}

		// Token: 0x06002AF4 RID: 10996 RVA: 0x00020D56 File Offset: 0x0001EF56
		internal void method_8(GClass1056 gclass1056_0)
		{
			gclass1056_0.method_3(true);
		}

		// Token: 0x06002AF5 RID: 10997 RVA: 0x00020D5F File Offset: 0x0001EF5F
		internal void method_9(GClass1056 gclass1056_0)
		{
			gclass1056_0.method_3(false);
		}

		// Token: 0x06002AF6 RID: 10998 RVA: 0x00020D56 File Offset: 0x0001EF56
		internal void method_10(GClass1056 gclass1056_0)
		{
			gclass1056_0.method_3(true);
		}

		// Token: 0x04001F52 RID: 8018
		public static readonly GClass808.GClass773 Instance = new GClass808.GClass773();

		// Token: 0x04001F53 RID: 8019
		public static Predicate<GClass1056> predicate;

		// Token: 0x04001F54 RID: 8020
		public static Predicate<GClass1081> predicate2;

		// Token: 0x04001F55 RID: 8021
		public static Predicate<GClass1081> predicate3;

		// Token: 0x04001F56 RID: 8022
		public static Predicate<GClass1357> predicate4;

		// Token: 0x04001F57 RID: 8023
		public static Predicate<GClass1056> predicate5;

		// Token: 0x04001F58 RID: 8024
		public static Func<GClass1056, bool> func;

		// Token: 0x04001F59 RID: 8025
		public static Predicate<GClass1056> predicate6;

		// Token: 0x04001F5A RID: 8026
		public static Action<GClass1056> action;

		// Token: 0x04001F5B RID: 8027
		public static Action<GClass1056> action2;

		// Token: 0x04001F5C RID: 8028
		public static Action<GClass1056> action3;

		// Token: 0x04001F5D RID: 8029
		public static Action<GClass1056> action4;

		// Token: 0x04001F5E RID: 8030
		public static Action<GClass1056> action5;

		// Token: 0x04001F5F RID: 8031
		public static Action<GClass1056> action6;

		// Token: 0x04001F60 RID: 8032
		public static Action<GClass1056> action7;

		// Token: 0x04001F61 RID: 8033
		public static Action<GClass1056> action8;

		// Token: 0x04001F62 RID: 8034
		public static Action<GClass1056> action9;

		// Token: 0x04001F63 RID: 8035
		public static Action<GClass1056> action10;

		// Token: 0x04001F64 RID: 8036
		public static Action<GClass1056> action11;

		// Token: 0x04001F65 RID: 8037
		public static Comparison<GClass1056> comparison;

		// Token: 0x04001F66 RID: 8038
		public static Predicate<GClass1081> predicate7;
	}

	// Token: 0x0200056E RID: 1390
	public enum GEnum130
	{

	}

	// Token: 0x0200056F RID: 1391
	public sealed class GClass774
	{
		// Token: 0x06002AF9 RID: 11001 RVA: 0x00020D74 File Offset: 0x0001EF74
		internal void method_0(GClass1056 gclass1056_0)
		{
			gclass1056_0.SetStartTime(gclass1056_0.int_0 + this.int_0);
		}

		// Token: 0x04001F68 RID: 8040
		public int int_0;
	}

	// Token: 0x02000570 RID: 1392
	public sealed class GClass775
	{
		// Token: 0x04001F69 RID: 8041
		public GClass808 gclass808_0;

		// Token: 0x04001F6A RID: 8042
		public GClass1056 gclass1056_0;
	}

	// Token: 0x02000571 RID: 1393
	public sealed class GClass776
	{
		// Token: 0x06002AFC RID: 11004 RVA: 0x00106714 File Offset: 0x00104914
		internal bool method_0(GClass1056 gclass1056_1)
		{
			if (this.gclass775_0.gclass808_0.list_1.Contains(gclass1056_1))
			{
				return false;
			}
			if (gclass1056_1 == this.gclass775_0.gclass1056_0 && GClass808.dictionary_0[GEnum139.DistSnap])
			{
				return false;
			}
			GClass1058 gclass = gclass1056_1 as GClass1058;
			return gclass1056_1.IsActive() || (gclass != null && gclass.gclass1076_0 != null && gclass.gclass1076_0.IsActive()) || (gclass1056_1.int_1 > this.gclass1056_0.int_0 - this.gclass775_0.gclass808_0.gclass1095_0.int_0 && gclass1056_1.int_0 < this.gclass1056_0.int_1 + this.gclass775_0.gclass808_0.gclass1095_0.int_0);
		}

		// Token: 0x04001F6B RID: 8043
		public GClass1056 gclass1056_0;

		// Token: 0x04001F6C RID: 8044
		public GClass808.GClass775 gclass775_0;
	}

	// Token: 0x02000572 RID: 1394
	public sealed class GClass777
	{
		// Token: 0x06002AFE RID: 11006 RVA: 0x00020D89 File Offset: 0x0001EF89
		internal bool method_0(GClass1056 gclass1056_0)
		{
			return gclass1056_0.int_1 < this.int_0 - 1;
		}

		// Token: 0x04001F6D RID: 8045
		public int int_0;
	}

	// Token: 0x02000573 RID: 1395
	public sealed class GClass778
	{
		// Token: 0x06002B00 RID: 11008 RVA: 0x00020D9B File Offset: 0x0001EF9B
		internal bool method_0(GClass1056 gclass1056_2)
		{
			return gclass1056_2 == this.gclass1056_0;
		}

		// Token: 0x06002B01 RID: 11009 RVA: 0x00020DA6 File Offset: 0x0001EFA6
		internal bool method_1(GClass1056 gclass1056_2)
		{
			return gclass1056_2 == this.gclass1056_1;
		}

		// Token: 0x04001F6E RID: 8046
		public GClass1056 gclass1056_0;

		// Token: 0x04001F6F RID: 8047
		public GClass1056 gclass1056_1;
	}
}
