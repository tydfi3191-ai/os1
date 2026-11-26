using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

// Token: 0x02000599 RID: 1433
public sealed class GClass812 : GClass807
{
	// Token: 0x06002BFF RID: 11263 RVA: 0x0010E534 File Offset: 0x0010C734
	private void method_1()
	{
		GClass1367 gclass = new GClass1367(GClass1311.smethod_0(GEnum116.EditorModeDesign_LayerToggles), 10f, new GStruct84(0f, 80f), 1f, true, GStruct88.White);
		gclass.method_53(true);
		gclass.method_62(true);
		this.gclass1405_0.method_11(gclass);
		this.gclass1352_2 = new GClass1352(GClass1311.smethod_0(GEnum116.General_Background), 0.7f, new GStruct84(2f, 95f), 1f, true, 0f);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_2.list_0);
		this.gclass1352_2.method_8(new GDelegate127(this.method_8));
		this.gclass1352_3 = new GClass1352(GClass1311.smethod_0(GEnum116.Editor_Design_Failing), 0.7f, new GStruct84(2f, 110f), 1f, true, 0f);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_3.list_0);
		this.gclass1352_3.method_8(new GDelegate127(this.method_9));
		this.gclass1352_6 = new GClass1352(GClass1311.smethod_0(GEnum116.Editor_Design_Passing), 0.7f, new GStruct84(2f, 125f), 1f, true, 0f);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_6.list_0);
		this.gclass1352_6.method_8(new GDelegate127(this.method_10));
		this.gclass1352_4 = new GClass1352(GClass1311.smethod_0(GEnum116.General_Foreground), 0.7f, new GStruct84(2f, 140f), 1f, true, 0f);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_4.list_0);
		this.gclass1352_4.method_8(new GDelegate127(this.method_11));
		this.gclass1352_5 = new GClass1352("Overlay", 0.7f, new GStruct84(2f, 155f), 1f, true, 0f);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_5.list_0);
		this.gclass1352_5.method_8(new GDelegate127(this.method_12));
		this.gclass1352_1 = new GClass1352(GClass1311.smethod_0(GEnum116.Editor_Design_HitObjects), 0.7f, new GStruct84(2f, 170f), 1f, false, 0f);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_1.list_0);
		this.gclass1352_1.method_8(new GDelegate127(this.method_13));
		gclass = new GClass1367(GClass1311.smethod_0(GEnum116.Editor_Design_Transformation), 10f, new GStruct84(0f, 200f), 1f, true, GStruct88.White);
		gclass.method_53(true);
		gclass.method_62(true);
		this.gclass1405_0.method_11(gclass);
		this.genum201_0 = GEnum201.Movement;
		this.gclass1352_12 = new GClass1352(GClass1311.smethod_0(GEnum116.General_Move), 0.7f, new GStruct84(2f, 215f), 1f, true, 0f);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_12.list_0);
		this.gclass1352_12.method_8(new GDelegate127(this.method_47));
		this.gclass1352_14 = new GClass1352(GClass1311.smethod_0(GEnum116.General_Scale), 0.7f, new GStruct84(2f, 230f), 1f, false, 0f);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_14.list_0);
		this.gclass1352_14.method_8(new GDelegate127(this.method_48));
		this.gclass1352_9 = new GClass1352(GClass1311.smethod_0(GEnum116.General_Fade), 0.7f, new GStruct84(2f, 245f), 1f, false, 0f);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_9.list_0);
		this.gclass1352_9.method_8(delegate(object object_0, bool bool_7)
		{
			this.method_43(GEnum201.Fade);
		});
		this.gclass1352_13 = new GClass1352(GClass1311.smethod_0(GEnum116.General_Rotate), 0.7f, new GStruct84(2f, 260f), 1f, false, 0f);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_13.list_0);
		this.gclass1352_13.method_8(new GDelegate127(this.method_49));
		this.gclass1352_16 = new GClass1352(GClass1311.smethod_0(GEnum116.General_Colour), 0.7f, new GStruct84(2f, 275f), 1f, false, 0f);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_16.list_0);
		this.gclass1352_16.method_8(new GDelegate127(this.method_50));
		gclass = new GClass1367(GClass1311.smethod_0(GEnum116.Editor_Design_Tweening), 10f, new GStruct84(0f, 290f), 1f, true, GStruct88.White);
		gclass.method_53(true);
		gclass.method_62(true);
		this.gclass1405_0.method_11(gclass);
		this.gclass1352_19 = new GClass1352(GClass1311.smethod_0(GEnum116.General_Enabled), 0.7f, new GStruct84(2f, 305f), 1f, false, 0f);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_19.list_0);
		this.gclass1352_19.method_8(delegate(object object_0, bool bool_7)
		{
			this.method_34(bool_7);
		});
		gclass = new GClass1367(GClass1311.smethod_0(GEnum116.Editor_Design_Easing), 10f, new GStruct84(0f, 320f), 1f, true, GStruct88.White);
		gclass.method_53(true);
		gclass.method_62(true);
		this.gclass1405_0.method_11(gclass);
		this.gclass1352_17 = new GClass1352(GClass1311.smethod_0(GEnum116.General_In), 0.7f, new GStruct84(2f, 335f), 1f, false, 0f);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_17.list_0);
		this.gclass1352_17.method_8(new GDelegate127(this.method_39));
		this.gclass1352_18 = new GClass1352(GClass1311.smethod_0(GEnum116.General_Out), 0.7f, new GStruct84(2f, 350f), 1f, false, 0f);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_18.list_0);
		this.gclass1352_18.method_8(new GDelegate127(this.method_40));
		gclass = new GClass1367(GClass1311.smethod_0(GEnum116.General_Origin), 10f, new GStruct84(0f, 380f), 1f, true, GStruct88.White);
		gclass.method_53(true);
		gclass.method_62(true);
		this.gclass1405_0.method_11(gclass);
		this.gclass1352_8 = new GClass1352(GClass1311.smethod_0(GEnum116.General_TopLeft), 0.7f, new GStruct84(2f, 395f), 1f, true, 0f);
		this.gclass1352_8.method_8(new GDelegate127(this.method_14));
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_8.list_0);
		this.gclass1352_7 = new GClass1352(GClass1311.smethod_0(GEnum116.General_Centre), 0.7f, new GStruct84(2f, 410f), 1f, false, 0f);
		this.gclass1352_7.method_8(delegate(object object_0, bool bool_7)
		{
			this.method_4(GEnum275.Centre);
		});
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_7.list_0);
		gclass = new GClass1367(GClass1311.smethod_0(GEnum116.General_Advanced), 10f, new GStruct84(0f, 440f), 1f, true, GStruct88.White);
		gclass.method_53(true);
		gclass.method_62(true);
		this.gclass1405_0.method_11(gclass);
		this.gclass1352_0 = new GClass1352(GClass1311.smethod_0(GEnum116.Editor_Design_DiffSpecific), 0.7f, new GStruct84(2f, 455f), 1f, false, 0f);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_0.list_0);
		this.gclass1352_0.method_8(new GDelegate127(this.method_15));
	}

	// Token: 0x06002C00 RID: 11264 RVA: 0x0010ED6C File Offset: 0x0010CF6C
	private void method_2()
	{
		GClass1360 gclass = new GClass1360(GClass1187.gclass1380_0, new GStruct84(0f, 66f), 0f, true, new GStruct88(0, 0, 0, 130));
		gclass.float_2 = 1.6f;
		gclass.gstruct84_2 = new GStruct84(160f, 396f);
		this.gclass1405_1.method_11(gclass);
		this.gclass1352_15 = new GClass1352(GClass1311.smethod_0(GEnum116.Editor_Design_VectorScale), 0.7f, new GStruct84(72f, 215f), 1f, false, 0f);
		this.gclass1405_1.method_13<GClass1360>(this.gclass1352_15.list_0);
		this.gclass1352_15.method_8(delegate(object object_0, bool bool_7)
		{
			this.method_43(GEnum201.VectorScale);
		});
		this.gclass1352_10 = new GClass1352(GClass1311.smethod_0(GEnum116.Editor_Design_HorizontalFlip), 0.7f, new GStruct84(72f, 230f), 1f, false, 0f);
		this.gclass1405_1.method_13<GClass1360>(this.gclass1352_10.list_0);
		this.gclass1352_10.method_8(new GDelegate127(this.method_51));
		this.gclass1352_11 = new GClass1352(GClass1311.smethod_0(GEnum116.Editor_Design_VerticalFlip), 0.7f, new GStruct84(72f, 245f), 1f, false, 0f);
		this.gclass1405_1.method_13<GClass1360>(this.gclass1352_11.list_0);
		this.gclass1352_11.method_8(new GDelegate127(this.method_52));
	}

	// Token: 0x06002C01 RID: 11265 RVA: 0x000217F7 File Offset: 0x0001F9F7
	private void method_3(bool bool_7)
	{
		if (this.bool_2 != bool_7)
		{
			this.gclass1352_0.method_6(bool_7);
			this.bool_2 = bool_7;
			if (this.gclass629_1 != null)
			{
				this.gclass629_1.bool_2 = bool_7;
			}
		}
	}

	// Token: 0x06002C02 RID: 11266 RVA: 0x0010EEF8 File Offset: 0x0010D0F8
	private void method_4(GEnum275 genum275_1)
	{
		if (this.genum275_0 != genum275_1)
		{
			this.genum275_0 = genum275_1;
			this.gclass1352_8.method_6(genum275_1 == GEnum275.TopLeft);
			this.gclass1352_7.method_6(genum275_1 == GEnum275.Centre);
			if (this.gclass629_1 != null)
			{
				this.gclass902_0.method_17((GEnum142)2, (GEnum141)35, this.gclass629_1);
				this.gclass629_1.gclass1360_0.genum275_0 = genum275_1;
				this.gclass629_1.gclass1360_0.UpdateOriginOffset();
				this.gclass902_0.method_19(false, false);
			}
		}
	}

	// Token: 0x06002C03 RID: 11267 RVA: 0x0010EF80 File Offset: 0x0010D180
	internal void method_5(GEnum120 genum120_0)
	{
		this.gclass635_0.method_16(genum120_0);
		this.gclass1352_2.method_6(this.gclass635_0.bool_9[0]);
		this.gclass1352_4.method_6(this.gclass635_0.bool_9[3]);
		this.gclass1352_5.method_6(this.gclass635_0.bool_9[4]);
		this.gclass1352_3.method_6(this.gclass635_0.bool_9[1]);
		this.gclass1352_6.method_6(this.gclass635_0.bool_9[2]);
		this.gclass561_0.bool_11 = true;
	}

	// Token: 0x06002C04 RID: 11268 RVA: 0x0010F020 File Offset: 0x0010D220
	private void method_6()
	{
		if (GClass1187.bool_4 && !this.bool_4)
		{
			if (GClass1340.smethod_20().X < 40f * GClass1187.gclass1433_0.method_2() && this.IsInputEnabled())
			{
				this.gclass1405_1.float_0 = Math.Min(1f, this.gclass1405_1.float_0 + 0.08f);
				return;
			}
			if (GClass1340.smethod_20().X > 160f * GClass1187.gclass1433_0.method_2() || !this.IsInputEnabled())
			{
				this.gclass1405_1.float_0 = Math.Max(0f, this.gclass1405_1.float_0 - 0.08f);
				return;
			}
			if (this.gclass1405_1.float_0 < 1f && this.gclass1405_1.float_0 > 0.5f)
			{
				this.gclass1405_1.float_0 = Math.Min(1f, this.gclass1405_1.float_0 + 0.08f);
			}
		}
	}

	// Token: 0x06002C05 RID: 11269 RVA: 0x00021829 File Offset: 0x0001FA29
	public void method_7(bool bool_7)
	{
		this.bool_5 = bool_7;
		this.gclass1095_0.gclass1405_0.float_0 = (this.bool_5 ? 1f : 0.05f);
	}

	// Token: 0x06002C06 RID: 11270 RVA: 0x00021856 File Offset: 0x0001FA56
	private void method_8(object object_0, bool bool_7)
	{
		this.method_5(GEnum120.Background);
	}

	// Token: 0x06002C07 RID: 11271 RVA: 0x0002185F File Offset: 0x0001FA5F
	private void method_9(object object_0, bool bool_7)
	{
		this.method_5(GEnum120.Fail);
	}

	// Token: 0x06002C08 RID: 11272 RVA: 0x00021868 File Offset: 0x0001FA68
	private void method_10(object object_0, bool bool_7)
	{
		this.method_5(GEnum120.Pass);
	}

	// Token: 0x06002C09 RID: 11273 RVA: 0x00021871 File Offset: 0x0001FA71
	private void method_11(object object_0, bool bool_7)
	{
		this.method_5(GEnum120.Foreground);
	}

	// Token: 0x06002C0A RID: 11274 RVA: 0x0002187A File Offset: 0x0001FA7A
	private void method_12(object object_0, bool bool_7)
	{
		this.method_5(GEnum120.Overlay);
	}

	// Token: 0x06002C0B RID: 11275 RVA: 0x00021883 File Offset: 0x0001FA83
	private void method_13(object object_0, bool bool_7)
	{
		this.method_7(bool_7);
	}

	// Token: 0x06002C0C RID: 11276 RVA: 0x0002188C File Offset: 0x0001FA8C
	private void method_14(object object_0, bool bool_7)
	{
		this.method_4(GEnum275.TopLeft);
	}

	// Token: 0x06002C0D RID: 11277 RVA: 0x00021895 File Offset: 0x0001FA95
	private void method_15(object object_0, bool bool_7)
	{
		this.method_3(bool_7);
	}

	// Token: 0x06002C0E RID: 11278 RVA: 0x0002189E File Offset: 0x0001FA9E
	private void method_16(GClass1360 gclass1360_0)
	{
		gclass1360_0.string_0 = string.Format(GClass1311.smethod_0(GEnum116.EditorModeDesign_VideoOffsetTooltip), this.gclass629_3.int_2);
	}

	// Token: 0x06002C0F RID: 11279 RVA: 0x000218C5 File Offset: 0x0001FAC5
	public GClass812(GClass572 gclass572_1) : base(gclass572_1)
	{
		this.gclass561_0 = new GClass561();
	}

	// Token: 0x06002C10 RID: 11280 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool HasGrid()
	{
		return true;
	}

	// Token: 0x06002C11 RID: 11281 RVA: 0x000218E4 File Offset: 0x0001FAE4
	protected override void InitializeState()
	{
		this.OnBeatmapLoaded();
	}

	// Token: 0x06002C12 RID: 11282 RVA: 0x000218EC File Offset: 0x0001FAEC
	internal override void CreateGrid()
	{
		this.gclass806_0 = new GClass806(this.gclass572_0, GClass1486.gclass1493_8);
	}

	// Token: 0x06002C13 RID: 11283 RVA: 0x0010F124 File Offset: 0x0010D324
	protected override void CreateInterface()
	{
		this.gclass1405_1 = new GClass1405(true);
		this.gclass1405_1.float_0 = 0f;
		this.gclass1367_0 = new GClass1367(string.Empty, 10f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 200), 28f), GStruct84.Zero, 1f, true, GStruct88.White, true);
		this.gclass1367_0.bool_20 = false;
		this.gclass1367_0.bool_17 = false;
		this.gclass1367_0.method_62(true);
		this.gclass1367_1 = new GClass1367(string.Empty, 10f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 200), 56f), GStruct84.Zero, 1f, true, GStruct88.White, true);
		this.gclass1367_1.bool_20 = false;
		this.gclass1367_1.bool_17 = false;
		this.gclass1367_1.method_62(true);
		this.gclass1405_0.method_11(this.gclass1367_0);
		this.gclass1405_0.method_11(this.gclass1367_1);
		this.method_1();
		this.method_2();
		GClass1349 gclass = new GClass1349(GClass1311.smethod_0(GEnum116.Editor_Design_BackgroundImageVideo), new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 180), 6f), new GStruct84(170f, 22.5f), 1f, new GStruct88(112, 152, 252), new EventHandler(this.method_18), true, false, null, true);
		this.gclass1405_0.method_13<GClass1360>(gclass.list_0);
		this.gclass1401_0 = new GClass1401(this.gclass1405_0, -3000.0, 3000.0, (double)((this.gclass629_3 != null) ? this.gclass629_3.int_2 : 0), new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 130), 52f), 125);
		this.gclass1367_4 = new GClass1367(GClass1311.smethod_0(GEnum116.EditorModeDesign_VideoOffset), 12f, new GStruct84((float)this.gclass1401_0.int_0 / 2f + this.gclass1401_0.method_3().X, 32f), 1f, true, GStruct88.White);
		this.gclass1367_4.object_0 = GEnum134.Design;
		this.gclass1367_4.genum275_0 = GEnum275.TopCentre;
		this.gclass1405_0.method_11(this.gclass1367_4);
		this.gclass1401_0.method_6(false);
		this.gclass1401_0.bool_3 = true;
		this.gclass1367_4.float_3 = 0f;
		GClass1367 gclass2 = new GClass1367(GClass1311.smethod_0(GEnum116.EditorModeDesign_KeyframeControl), 10f, new GStruct84(160f, 64f), 1f, true, GStruct88.White);
		gclass2.method_53(true);
		gclass2.method_62(true);
		this.gclass1405_0.method_11(gclass2);
		GClass1360 gclass3 = new GClass1360(GClass1422.smethod_1("editor-timeline-plus", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(250f, 70f), 1f, true, GStruct88.White, null);
		gclass3.float_2 = 0.8f;
		gclass3.bool_1 = true;
		gclass3.gclass1413_0 = new GClass1413(GEnum201.Scale, 0.9f, 0.8f, 0, 200, (GEnum264)0);
		gclass3.method_2(new EventHandler(this.method_36));
		this.gclass1405_0.method_11(gclass3);
		gclass3 = new GClass1360(GClass1422.smethod_1("editor-timeline-minus", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(265f, 70f), 1f, true, GStruct88.White, null);
		gclass3.float_2 = 0.8f;
		gclass3.bool_1 = true;
		gclass3.gclass1413_0 = new GClass1413(GEnum201.Scale, 0.9f, 0.8f, 0, 200, (GEnum264)0);
		gclass3.method_2(new EventHandler(this.method_37));
		this.gclass1405_0.method_11(gclass3);
		gclass3 = new GClass1360(GClass1422.smethod_1("editor-timeline-left", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(280f, 70f), 1f, true, GStruct88.White, null);
		gclass3.float_2 = 0.8f;
		gclass3.bool_1 = true;
		gclass3.gclass1413_0 = new GClass1413(GEnum201.Scale, 0.9f, 0.8f, 0, 200, (GEnum264)0);
		gclass3.method_2(delegate(object sender, EventArgs e)
		{
			this.method_32();
		});
		this.gclass1405_0.method_11(gclass3);
		gclass3 = new GClass1360(GClass1422.smethod_1("editor-timeline-right", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(295f, 70f), 1f, true, GStruct88.White, null);
		gclass3.float_2 = 0.8f;
		gclass3.bool_1 = true;
		gclass3.gclass1413_0 = new GClass1413(GEnum201.Scale, 0.9f, 0.8f, 0, 200, (GEnum264)0);
		gclass3.method_2(new EventHandler(this.method_38));
		this.gclass1405_0.method_11(gclass3);
		gclass = new GClass1349("Sprite\nLibrary", new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 70), 372f), new GStruct84(66f, 40f), 1f, GStruct88.YellowGreen, new EventHandler(this.method_20), true, false, null, true);
		this.gclass1405_0.method_13<GClass1360>(gclass.list_0);
		this.gclass1367_2 = new GClass1367(string.Empty, 8f, new GStruct84(-1f, -1f), GStruct84.Zero, 1f, true, GStruct88.White, true);
		this.gclass1367_2.bool_20 = false;
		this.gclass1367_2.bool_17 = false;
		this.gclass1367_2.genum196_0 = (GEnum196)5;
		this.gclass1405_0.method_11(this.gclass1367_2);
		this.gclass1367_3 = new GClass1367("Movement\nScale\nFade\nRotation", 8.4f, new GStruct84((float)this.gclass572_0.int_1, (float)this.gclass572_0.int_2), 1f, true, GStruct88.White);
		this.gclass1367_3.method_53(true);
		this.gclass1367_3.method_62(true);
		this.gclass1405_0.method_11(this.gclass1367_3);
		gclass3 = new GClass1360(GClass1422.smethod_1("editor-button-play", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)(this.gclass572_0.int_1 + 5), 70f), 1f, true, GStruct88.White, null);
		gclass3.float_1 = 1.5707964f;
		gclass3.float_2 = 0.7f;
		gclass3.bool_1 = true;
		gclass3.gclass1413_0 = new GClass1413(GEnum201.Scale, 0.8f, 0.7f, 0, 200, (GEnum264)0);
		gclass3.method_2(delegate(object sender, EventArgs e)
		{
			this.method_41(false);
		});
		this.gclass1405_0.method_11(gclass3);
		gclass3 = new GClass1360(GClass1422.smethod_1("editor-button-play", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)(this.gclass572_0.int_1 + 20), 70f), 1f, true, GStruct88.White, null);
		gclass3.float_1 = -1.5707964f;
		gclass3.float_2 = 0.7f;
		gclass3.bool_1 = true;
		gclass3.gclass1413_0 = new GClass1413(GEnum201.Scale, 0.8f, 0.7f, 0, 200, (GEnum264)0);
		gclass3.method_2(new EventHandler(this.method_46));
		this.gclass1405_0.method_11(gclass3);
		base.CreateInterface();
	}

	// Token: 0x06002C14 RID: 11284 RVA: 0x0010F858 File Offset: 0x0010DA58
	internal override void Update()
	{
		this.gclass1095_0.method_57();
		this.gstruct84_2 = GClass1340.smethod_20();
		float num = (float)GClass1187.gclass1433_0.int_0 * GClass1187.gclass1387_0.method_9();
		float num2 = (float)GClass1187.gclass1433_0.int_1 * GClass1187.gclass1387_0.method_9();
		GStruct84 gstruct = new GStruct84(((float)GClass1187.gclass1433_0.int_0 - num) / 2f + (float)GClass1187.gclass1433_0.method_3(), ((float)GClass1187.gclass1433_0.int_1 - num2) / 4f * 3f);
		this.gstruct84_2 -= gstruct;
		this.gstruct84_2 = this.gstruct84_2 / num2 * 480f;
		this.method_6();
		if (GClass1187.bool_4)
		{
			float num3 = GClass1187.gclass1387_0.method_27(GClass1187.gclass584_0.method_0() + this.gclass635_0.gclass1405_1.int_3 + this.gclass635_0.gclass1405_0.int_3 + this.gclass635_0.gclass1405_2.int_3 + this.gclass635_0.gclass1405_3.int_3);
			this.gclass1367_1.gstruct88_0 = ((num3 > 5f) ? GStruct88.Red : GStruct88.White);
			this.gclass1367_1.method_53(num3 > 5f);
			this.gclass1367_0.SetText(string.Format("x:{0:0} y:{1:0}\n{2:#,0}ms", this.gstruct84_2.X, this.gstruct84_2.Y, GClass1519.int_4));
			this.gclass1367_1.SetText(string.Format("SB Load:{0:0.00}x", num3));
		}
		if (this.gclass629_3 != null)
		{
			this.gclass1401_0.method_6(true);
			this.gclass1367_4.float_3 = 1f;
			if (this.gclass1401_0.method_13())
			{
				int startTime = (int)this.gclass1401_0.double_1;
				this.gclass629_3.SetStartTime(startTime);
				this.gclass1401_0.list_0.ForEach(new Action<GClass1360>(this.method_16));
			}
		}
		else
		{
			this.gclass1401_0.method_6(false);
			this.gclass1367_4.float_3 = 0f;
		}
		if (this.gclass629_1 != null)
		{
			this.list_1 = this.gclass629_1.gclass1360_0.list_0.FindAll(new Predicate<GClass1413>(this.method_53));
			GClass1413 gclass = this.list_1.Find(new Predicate<GClass1413>(GClass812.GClass801.Instance.method_0));
			this.bool_2 = this.gclass629_1.bool_2;
			this.gclass1352_0.method_6(this.bool_2);
			this.genum275_0 = this.gclass629_1.gclass1360_0.genum275_0;
			this.gclass1352_8.method_6(this.genum275_0 == GEnum275.TopLeft);
			this.gclass1352_7.method_6(this.genum275_0 == GEnum275.Centre);
			this.gclass1352_19.method_6(gclass != null);
			this.genum264_0 = ((gclass != null) ? gclass.genum264_0 : ((GEnum264)0));
			this.gclass1352_17.method_6(this.genum264_0 == (GEnum264)2);
			this.gclass1352_18.method_6(this.genum264_0 == (GEnum264)1);
			this.gclass1352_10.method_6(this.gclass629_1.gclass1360_0.list_0.FindAll(new Predicate<GClass1413>(GClass812.GClass801.Instance.method_1)).Count > 0);
			this.gclass1352_11.method_6(this.gclass629_1.gclass1360_0.list_0.FindAll(new Predicate<GClass1413>(GClass812.GClass801.Instance.method_2)).Count > 0);
			this.gclass1367_2.gstruct84_1 = ((this.gclass629_1.gclass1360_0.float_1 == 0f) ? new GStruct84(this.gclass629_1.gclass1360_0.gstruct182_0.method_0(), this.gclass629_1.gclass1360_0.gstruct182_0.method_1()) : new GStruct84(this.gclass629_1.gclass1360_0.gstruct84_3.X, this.gclass629_1.gclass1360_0.gstruct84_3.Y));
			this.gclass1367_2.SetText(string.Concat(new string[]
			{
				this.gclass629_1.string_0,
				" (",
				this.gclass629_1.genum120_0.ToString(),
				(this.gclass629_1.int_1 > 0) ? (" - line " + this.gclass629_1.int_1.ToString()) : string.Empty,
				")\n"
			}));
			this.gclass1367_2.float_3 = 1f;
		}
		else
		{
			this.gclass1367_2.float_3 = 0f;
			this.gclass1352_19.method_6(false);
			this.gclass1352_17.method_6(false);
			this.gclass1352_18.method_6(false);
		}
		if (this.bool_4)
		{
			if (GClass1595.bool_2)
			{
				if (Math.Abs(this.gstruct84_1.X - this.gstruct84_2.X) > Math.Abs(this.gstruct84_1.Y - this.gstruct84_2.Y))
				{
					this.gstruct84_2.Y = this.gstruct84_1.Y;
				}
				else
				{
					this.gstruct84_2.X = this.gstruct84_1.X;
				}
			}
			GClass1413 gclass2 = null;
			if (this.genum201_0 != GEnum201.Colour)
			{
				this.method_30(GClass1519.int_4, out gclass2, true);
			}
		}
		else
		{
			this.gclass629_0 = null;
			this.list_0.Clear();
			if (!this.gclass572_0.bool_11 && this.gclass1405_1.float_0 < 1f)
			{
				this.list_2 = this.gclass635_0.method_2();
				if (this.list_2.Count > 0)
				{
					bool flag = GClass1595.bool_2;
					int count = this.list_2.Count;
					int num4 = (this.int_0 - 1 + count) % count;
					bool flag2 = true;
					int num5 = num4;
					while (num5 != num4 || flag2)
					{
						flag2 = false;
						GClass629 gclass3 = this.list_2[num5];
						if (gclass3.gclass1360_0.bool_3 && GClass812.smethod_0(gclass3))
						{
							if (this.gclass629_0 == null)
							{
								this.gclass629_0 = gclass3;
								if (!flag)
								{
									break;
								}
							}
							else if (flag)
							{
								this.list_0.Add(gclass3);
							}
						}
						num5 = (num5 - 1 + count) % count;
					}
				}
			}
		}
		if (this.bool_3 && this.genum201_1 != GEnum201.None)
		{
			int num6 = this.gclass572_0.method_94(GClass1328.gstruct82_0.X);
			if (!GClass1595.bool_2)
			{
				num6 = this.gclass572_0.gclass813_0.method_26((double)(num6 - this.int_1));
			}
			int num7 = num6 - this.gclass629_1.gclass1360_0.list_0.Find(new Predicate<GClass1413>(this.method_54)).int_0;
			bool flag3 = true;
			int i = 0;
			while (i < this.gclass629_1.gclass1360_0.list_0.Count)
			{
				GClass1413 gclass4 = this.gclass629_1.gclass1360_0.list_0[i];
				if (gclass4.genum201_0 != this.genum201_1 || (gclass4.int_0 + num7 >= 0 && gclass4.int_0 + num7 < GClass1519.smethod_8()))
				{
					i++;
				}
				else
				{
					flag3 = false;
					IL_759:
					if (flag3)
					{
						for (int j = 0; j < this.gclass629_1.gclass1360_0.list_0.Count; j++)
						{
							GClass1413 gclass5 = this.gclass629_1.gclass1360_0.list_0[j];
							if (gclass5.genum201_0 == this.genum201_1)
							{
								gclass5.int_0 += num7;
								gclass5.int_1 += num7;
							}
						}
						this.gclass629_1.gclass1360_0.list_0.Sort();
						goto IL_7E1;
					}
					goto IL_7E1;
				}
			}
			goto IL_759;
		}
		IL_7E1:
		this.gclass561_0.method_40();
	}

	// Token: 0x06002C15 RID: 11285 RVA: 0x00110054 File Offset: 0x0010E254
	internal override void Activate()
	{
		this.gclass902_0.method_19(false, false);
		this.gclass902_0.bool_8 = true;
		GClass1187.gclass1387_0.method_11(0.78125f, true);
		this.gclass572_0.method_29();
		this.gclass572_0.int_7 = 6;
		GClass1187.gclass1387_0.method_24(0f, -16f);
		this.gclass572_0.gclass635_0.gclass1405_1.gstruct84_0 = new GStruct84(0f, 0f);
		this.gclass572_0.gclass635_0.gclass1405_0.gstruct84_0 = new GStruct84(0f, 0f);
		this.gclass572_0.gclass635_0.gclass1405_2.gstruct84_0 = new GStruct84(0f, 0f);
		this.gclass572_0.gclass635_0.gclass1405_3.gstruct84_0 = new GStruct84(0f, 0f);
		this.method_7(this.bool_5);
		this.gclass635_0.gclass1405_1.bool_10 = true;
		this.gclass635_0.gclass1405_2.bool_10 = true;
		this.gclass635_0.gclass1405_0.bool_10 = true;
		this.gclass635_0.gclass1405_3.bool_10 = true;
		this.gclass561_0.method_6(1f);
		GClass1519.bool_3 = true;
		base.Activate();
		this.gclass902_0.bool_8 = false;
	}

	// Token: 0x06002C16 RID: 11286 RVA: 0x001101C0 File Offset: 0x0010E3C0
	internal override void Deactivate()
	{
		this.gclass561_0.method_6(0f);
		this.gclass1405_1.float_0 = 0f;
		this.gclass1095_0.gclass1405_0.float_0 = 1f;
		GClass1519.bool_3 = false;
		this.gclass635_0.gclass1405_2.bool_10 = false;
		this.gclass635_0.gclass1405_1.bool_10 = false;
		this.gclass635_0.gclass1405_0.bool_10 = false;
		this.gclass635_0.gclass1405_3.bool_10 = false;
		GClass1328.smethod_18();
		base.Deactivate();
	}

	// Token: 0x06002C17 RID: 11287 RVA: 0x00110258 File Offset: 0x0010E458
	internal override void Draw()
	{
		if (this.gclass629_0 != null)
		{
			foreach (GClass629 gclass in this.list_0)
			{
				if (gclass != this.gclass629_1)
				{
					this.method_17(gclass, GStruct88.Silver);
				}
			}
			this.method_17(this.gclass629_0, (this.gclass629_0 == this.gclass629_1) ? GStruct88.White : GStruct88.Silver);
		}
		this.gclass561_0.method_20();
		if (this.gclass629_1 != null && this.gclass629_0 != this.gclass629_1)
		{
			this.method_17(this.gclass629_1, GStruct88.White);
		}
		this.gclass1405_1.method_21();
		base.Draw();
	}

	// Token: 0x06002C18 RID: 11288 RVA: 0x00021904 File Offset: 0x0001FB04
	internal override void Dispose()
	{
		if (this.gclass1405_1 != null)
		{
			this.gclass1405_1.Dispose();
		}
		this.gclass561_0.Dispose();
		base.Dispose();
	}

	// Token: 0x06002C19 RID: 11289 RVA: 0x0011032C File Offset: 0x0010E52C
	internal override void OnBeatmapLoaded()
	{
		if (this.gclass1352_2 != null)
		{
			this.gclass1352_2.method_6(true);
			this.gclass1352_3.method_6(true);
			this.gclass1352_6.method_6(true);
			this.gclass1352_4.method_6(true);
			this.gclass1352_5.method_6(true);
			this.method_26(null, false);
			this.int_0 = -1;
			this.gclass629_0 = null;
			this.list_0.Clear();
			this.gclass561_0.bool_11 = true;
			this.gclass635_0 = this.gclass1095_0.gclass635_0;
			if (this.gclass635_0 != null)
			{
				this.method_23();
			}
			if (this.bool_0)
			{
				this.gclass635_0.gclass1405_2.bool_10 = true;
				this.gclass635_0.gclass1405_0.bool_10 = true;
				this.gclass635_0.gclass1405_1.bool_10 = true;
				this.gclass635_0.gclass1405_3.bool_10 = true;
			}
		}
	}

	// Token: 0x06002C1A RID: 11290 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void UpdateTimelineObjects()
	{
	}

	// Token: 0x06002C1B RID: 11291 RVA: 0x00110418 File Offset: 0x0010E618
	internal override void DrawTimelineOverlay()
	{
		GClass1187.gclass1382_0.method_1();
		float num = (float)this.gclass572_0.gstruct83_2.Height / 4f;
		GClass1187.gclass1382_0.method_2(new GStruct84((float)this.gclass572_0.gstruct83_2.GetLeft(), (float)this.gclass572_0.gstruct83_2.GetTop() + num), GStruct88.Gray);
		GClass1187.gclass1382_0.method_2(new GStruct84((float)this.gclass572_0.gstruct83_2.GetRight(), (float)this.gclass572_0.gstruct83_2.GetTop() + num), GStruct88.Gray);
		GClass1187.gclass1382_0.method_2(new GStruct84((float)this.gclass572_0.gstruct83_2.GetLeft(), (float)this.gclass572_0.gstruct83_2.GetTop() + num * 2f), GStruct88.Gray);
		GClass1187.gclass1382_0.method_2(new GStruct84((float)this.gclass572_0.gstruct83_2.GetRight(), (float)this.gclass572_0.gstruct83_2.GetTop() + num * 2f), GStruct88.Gray);
		GClass1187.gclass1382_0.method_2(new GStruct84((float)this.gclass572_0.gstruct83_2.GetLeft(), (float)this.gclass572_0.gstruct83_2.GetTop() + num * 3f), GStruct88.Gray);
		GClass1187.gclass1382_0.method_2(new GStruct84((float)this.gclass572_0.gstruct83_2.GetRight(), (float)this.gclass572_0.gstruct83_2.GetTop() + num * 3f), GStruct88.Gray);
		if (this.gclass629_1 != null)
		{
			foreach (GClass1413 gclass in this.gclass629_1.gclass1360_0.list_0)
			{
				if ((this.int_2 != 0 || gclass.genum201_0 != GEnum201.Colour) && (this.int_2 != 1 || gclass.genum201_0 != GEnum201.Movement))
				{
					bool flag = false;
					bool flag2 = false;
					float num2 = 0f;
					float num3 = 0f;
					float num4 = (float)this.gclass572_0.gstruct83_2.GetTop() - num * (float)this.int_2;
					GEnum201 genum = gclass.genum201_0;
					GStruct88 gstruct88_;
					if (genum <= GEnum201.Rotation)
					{
						if (genum != GEnum201.Fade)
						{
							if (genum != GEnum201.Scale)
							{
								if (genum != GEnum201.Rotation)
								{
									goto IL_2A5;
								}
								gstruct88_ = GStruct88.Yellow;
								num4 += num * 3f;
							}
							else
							{
								gstruct88_ = GStruct88.OrangeRed;
								num4 += num;
							}
						}
						else
						{
							gstruct88_ = GStruct88.Pink;
							num4 += num * 2f;
						}
					}
					else
					{
						if (genum <= GEnum201.ParameterFlipHorizontal)
						{
							if (genum == GEnum201.Colour)
							{
								num4 += num * 4f;
								gstruct88_ = GStruct88.BlanchedAlmond;
								goto IL_2D0;
							}
							if (genum != GEnum201.ParameterFlipHorizontal)
							{
								goto IL_2A5;
							}
						}
						else if (genum != GEnum201.ParameterFlipVertical)
						{
							if (genum != GEnum201.VectorScale)
							{
								goto IL_2A5;
							}
							gstruct88_ = GStruct88.Yellow;
							num4 += num;
							goto IL_2D0;
						}
						num4 += num * 3f;
						gstruct88_ = GStruct88.LightBlue;
					}
					IL_2D0:
					if (gclass.int_0 >= this.gclass572_0.int_5 && gclass.int_0 <= this.gclass572_0.int_6)
					{
						flag = true;
						num2 = this.gclass572_0.method_93((double)gclass.int_0);
						GClass1187.gclass1382_0.method_2(new GStruct84(num2, num4), GStruct88.Beige);
						GClass1187.gclass1382_0.method_2(new GStruct84(num2, num4 + 0.49f * num), GStruct88.Beige);
					}
					if (gclass.int_1 >= this.gclass572_0.int_5 && gclass.int_1 <= this.gclass572_0.int_6)
					{
						flag2 = true;
						num3 = this.gclass572_0.method_93((double)gclass.int_1);
						GClass1187.gclass1382_0.method_2(new GStruct84(num3, num4 + 0.51f * num), GStruct88.Beige);
						GClass1187.gclass1382_0.method_2(new GStruct84(num3, num4 + num), GStruct88.Beige);
					}
					if (!flag && !flag2 && (gclass.int_0 >= this.gclass572_0.int_5 || gclass.int_1 <= this.gclass572_0.int_6))
					{
						continue;
					}
					if (flag)
					{
						GClass1187.gclass1382_0.method_2(new GStruct84(num2, num4 + 0.5f * num), gstruct88_);
					}
					else
					{
						GClass1187.gclass1382_0.method_2(new GStruct84((float)this.gclass572_0.gstruct83_2.GetLeft(), num4 + 0.5f * num), gstruct88_);
					}
					if (flag2)
					{
						GClass1187.gclass1382_0.method_2(new GStruct84(num3, num4 + 0.5f * num), gstruct88_);
						continue;
					}
					GClass1187.gclass1382_0.method_2(new GStruct84((float)this.gclass572_0.gstruct83_2.GetRight(), num4 + 0.5f * num), gstruct88_);
					continue;
					IL_2A5:
					gstruct88_ = GStruct88.YellowGreen;
					goto IL_2D0;
				}
			}
		}
		GClass1187.gclass1382_0.method_3();
	}

	// Token: 0x06002C1C RID: 11292 RVA: 0x0002192A File Offset: 0x0001FB2A
	private void method_17(GClass629 gclass629_4, GStruct88 gstruct88_0)
	{
		gclass629_4.gclass1360_0.method_31(gstruct88_0, 4);
	}

	// Token: 0x06002C1D RID: 11293 RVA: 0x00021939 File Offset: 0x0001FB39
	private void method_18(object sender, EventArgs e)
	{
		this.method_19(null);
	}

	// Token: 0x06002C1E RID: 11294 RVA: 0x001108F4 File Offset: 0x0010EAF4
	internal override void Paste()
	{
		if (this.gclass629_2 != null)
		{
			GClass629 gclass = this.gclass629_2.Clone();
			if (gclass.gclass1360_0 != null && gclass.gclass1360_0.list_0.Count > 0)
			{
				int num = GClass1519.int_4 - gclass.gclass1360_0.list_0[0].int_0;
				gclass.gclass1360_0.method_22(num);
			}
			this.gclass902_0.method_15((GEnum142)2, (GEnum141)8, (GEnum140)131072, null);
			this.gclass902_0.method_22(gclass, false);
			this.gclass635_0.method_4(gclass);
			this.gclass902_0.method_19(false, false);
		}
	}

	// Token: 0x06002C1F RID: 11295 RVA: 0x001109A0 File Offset: 0x0010EBA0
	internal override void CopySelection()
	{
		if (this.gclass629_1 != null)
		{
			this.gclass629_2 = this.gclass629_1;
		}
		try
		{
			Clipboard.SetText(GClass1519.int_7.ToString());
		}
		catch (Exception)
		{
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.General_Editor_ClipboardNotAvailable));
		}
	}

	// Token: 0x06002C20 RID: 11296 RVA: 0x001109F8 File Offset: 0x0010EBF8
	internal void method_19(string string_0)
	{
		if (string_0 == null)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.InitialDirectory = Path.GetFullPath(GClass1507.smethod_4().method_42());
			openFileDialog.RestoreDirectory = true;
			if (DialogResult.Cancel != openFileDialog.ShowDialog(GClass1187.smethod_0()))
			{
				this.method_19(openFileDialog.FileName);
			}
			return;
		}
		try
		{
			string path = Path.GetFileName(string_0).Replace(",", string.Empty);
			string text = Path.Combine(GClass1507.smethod_4().method_42(), path);
			if (string_0.IndexOf(GClass1507.smethod_4().method_42(), StringComparison.CurrentCultureIgnoreCase) < 0)
			{
				try
				{
					File.Delete(text);
					File.Copy(string_0, text);
				}
				catch (Exception ex)
				{
					MessageBox.Show(GClass1311.smethod_0(GEnum116.EditorModeDesign_ErrorCopyingBackgroundFile) + ex.Message);
				}
			}
			text = GClass607.smethod_1(text, 2560, 1440);
			GClass629 gclass = this.gclass635_0.method_6(Path.GetFileName(text), 0);
			this.gclass902_0.bool_3 = true;
			for (int i = 0; i < this.gclass635_0.list_1.Count; i++)
			{
				if (this.gclass635_0.list_1[i] != gclass && this.gclass635_0.list_1[i].genum119_0 == gclass.genum119_0)
				{
					this.gclass635_0.method_7(this.gclass635_0.list_1[i]);
					i--;
				}
			}
			if (gclass != null && gclass.genum119_0 == GEnum119.Video)
			{
				this.gclass629_3 = gclass;
				this.gclass1401_0.method_22((double)gclass.int_2, false, false);
			}
			else if (gclass != null && gclass.genum119_0 == GEnum119.Background)
			{
				GClass1507.smethod_4().string_7 = Path.GetFileName(text);
			}
			this.gclass902_0.bool_3 = true;
			this.gclass635_0.method_25();
			this.gclass635_0.method_24();
		}
		catch (Exception)
		{
			MessageBox.Show(GClass1311.smethod_0(GEnum116.EditorModeDesign_ErrorDuringImportProcess));
		}
	}

	// Token: 0x06002C21 RID: 11297 RVA: 0x00021942 File Offset: 0x0001FB42
	private void method_20(object sender, EventArgs e)
	{
		this.method_21();
	}

	// Token: 0x06002C22 RID: 11298 RVA: 0x00110C08 File Offset: 0x0010EE08
	private void method_21()
	{
		GClass812.GClass800 gclass = new GClass812.GClass800();
		gclass.gclass812_0 = this;
		gclass.gclass559_0 = new GClass559();
		gclass.gclass559_0.method_2(new EventHandler(gclass.method_0));
		GClass1187.smethod_10(gclass.gclass559_0);
	}

	// Token: 0x06002C23 RID: 11299 RVA: 0x00110C50 File Offset: 0x0010EE50
	internal void method_22(GClass629 gclass629_4, GEnum120 genum120_0, int int_3)
	{
		this.gclass635_0.method_7(gclass629_4);
		if (int_3 < 0)
		{
			gclass629_4.genum120_0 = genum120_0;
			this.gclass635_0.method_4(gclass629_4);
		}
		else
		{
			this.gclass635_0.method_5(gclass629_4, genum120_0, int_3);
		}
		if (!this.gclass635_0.bool_9[(int)genum120_0])
		{
			this.ClearSelection();
		}
		this.gclass561_0.bool_11 = true;
	}

	// Token: 0x06002C24 RID: 11300 RVA: 0x00110CB4 File Offset: 0x0010EEB4
	internal void method_23()
	{
		GClass629 gclass = this.gclass635_0.list_1.Find(new Predicate<GClass629>(GClass812.GClass801.Instance.method_5));
		if (gclass != null)
		{
			this.gclass629_3 = gclass;
			if (this.gclass1401_0 != null)
			{
				this.gclass1401_0.method_22((double)gclass.int_2, false, false);
			}
		}
	}

	// Token: 0x06002C25 RID: 11301 RVA: 0x00110D08 File Offset: 0x0010EF08
	private void method_24()
	{
		if (this.gclass629_1 != null)
		{
			this.gclass902_0.method_15((GEnum142)2, (GEnum141)9, (GEnum140)131072, null);
			this.gclass902_0.method_22(this.gclass629_1, false);
			this.gclass635_0.method_7(this.gclass629_1);
			this.gclass902_0.method_19(false, false);
			this.gclass629_1 = null;
			this.int_0 = -1;
			this.gclass561_0.bool_11 = true;
		}
	}

	// Token: 0x06002C26 RID: 11302 RVA: 0x00110D84 File Offset: 0x0010EF84
	internal void method_25(int int_3)
	{
		if (int_3 == 0)
		{
			return;
		}
		this.gclass902_0.method_18((GEnum142)2, null);
		this.gclass902_0.method_12((GEnum141)0, (GEnum140)2048);
		foreach (GClass629 gclass in this.gclass635_0.list_1)
		{
			if (gclass is GClass631 || gclass is GClass632 || gclass is GClass630 || gclass is GClass633)
			{
				this.gclass902_0.method_22(gclass, false);
				gclass.int_2 += int_3;
				gclass.int_0 += int_3;
				if (gclass.gclass1360_0 != null)
				{
					foreach (GClass1413 gclass2 in gclass.gclass1360_0.list_0)
					{
						gclass2.int_0 += int_3;
						gclass2.int_1 += int_3;
					}
					if (gclass.gclass1360_0.list_1 != null)
					{
						foreach (GClass1423 gclass3 in gclass.gclass1360_0.list_1)
						{
							gclass3.int_1 += int_3;
						}
					}
				}
				foreach (List<GClass1424> list in gclass.dictionary_0.Values)
				{
					foreach (GClass1424 gclass4 in list)
					{
						gclass4.int_1 += int_3;
						gclass4.int_3 += int_3;
						gclass4.int_2 += int_3;
					}
				}
			}
		}
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002C27 RID: 11303 RVA: 0x000209CD File Offset: 0x0001EBCD
	internal override bool IsInputEnabled()
	{
		return base.IsInputEnabled();
	}

	// Token: 0x06002C28 RID: 11304 RVA: 0x0002194A File Offset: 0x0001FB4A
	internal override void SetInputEnabled(bool bool_7)
	{
		base.SetInputEnabled(bool_7);
		this.gclass1405_1.bool_6 = bool_7;
	}

	// Token: 0x06002C29 RID: 11305 RVA: 0x0002195F File Offset: 0x0001FB5F
	private static bool smethod_0(GClass629 gclass629_4)
	{
		return gclass629_4.gclass1360_0.ContainsPoint(GClass1340.smethod_20(), 4);
	}

	// Token: 0x06002C2A RID: 11306 RVA: 0x00110FFC File Offset: 0x0010F1FC
	internal override bool HandleClick()
	{
		if (!this.IsInputEnabled())
		{
			return false;
		}
		if (this.gclass572_0.gclass1405_1.gclass1360_1 != null || this.gclass1405_0.gclass1360_1 != null)
		{
			return false;
		}
		if (this.gclass572_0.bool_10 || this.gclass572_0.bool_11)
		{
			return false;
		}
		if (!this.bool_6 && this.gclass629_1 != null && this.gclass629_1 != this.gclass629_0 && GClass812.smethod_0(this.gclass629_1))
		{
			this.bool_6 = true;
			return false;
		}
		if (this.gclass629_0 != null)
		{
			this.method_26(this.gclass629_0, false);
			return true;
		}
		if (this.gclass572_0.bool_9)
		{
			this.method_26(null, false);
			return true;
		}
		return base.HandleClick();
	}

	// Token: 0x06002C2B RID: 11307 RVA: 0x001110C0 File Offset: 0x0010F2C0
	internal override bool HandleRelease()
	{
		bool flag = false;
		if (!this.bool_4 && this.bool_6)
		{
			flag = this.HandleClick();
		}
		this.bool_6 = false;
		return flag || base.HandleRelease();
	}

	// Token: 0x06002C2C RID: 11308 RVA: 0x001110F8 File Offset: 0x0010F2F8
	internal override bool HandleDragStart()
	{
		if (this.gclass572_0.bool_11)
		{
			return false;
		}
		if (this.gclass572_0.bool_10)
		{
			if (this.gclass629_1 != null && this.gclass629_1.gclass1360_0 != null)
			{
				float num = (float)this.gclass572_0.gstruct83_2.Height / 4f;
				int i = 0;
				while (i < this.gclass629_1.gclass1360_0.list_0.Count)
				{
					float num2 = (float)this.gclass572_0.gstruct83_2.GetTop() - (float)this.int_2 * num;
					GClass1413 gclass = this.gclass629_1.gclass1360_0.list_0[i];
					GEnum201 genum = gclass.genum201_0;
					if (genum <= GEnum201.Scale)
					{
						if (genum != GEnum201.Fade)
						{
							if (genum == GEnum201.Scale)
							{
								num2 += num;
							}
						}
						else
						{
							num2 += num * 2f;
						}
					}
					else if (genum != GEnum201.Rotation)
					{
						if (genum == GEnum201.Colour)
						{
							num2 += num * 4f;
						}
					}
					else
					{
						num2 += num * 3f;
					}
					if (!new GStruct182(this.gclass572_0.method_93((double)gclass.int_0), num2, this.gclass572_0.method_93((double)gclass.int_1) - this.gclass572_0.method_93((double)gclass.int_0), num).method_7(new GStruct82(GClass1328.gstruct82_0.X, GClass1328.gstruct82_0.Y)))
					{
						i++;
					}
					else
					{
						this.genum201_1 = gclass.genum201_0;
						this.int_1 = this.gclass572_0.method_94((int)GClass1340.smethod_20().X) - gclass.int_0;
						IL_18C:
						if (this.genum201_1 != GEnum201.None)
						{
							this.gstruct84_1 = new GStruct84((float)GClass1328.gstruct82_0.X, (float)GClass1328.gstruct82_0.Y);
							this.bool_3 = true;
							base.HandleDragStart();
							return true;
						}
						return false;
					}
				}
				goto IL_18C;
			}
			return false;
		}
		else
		{
			if (this.gclass572_0.genum133_0 != (GEnum133)2 && this.gclass572_0.genum133_0 != (GEnum133)0)
			{
				return false;
			}
			if (this.gclass629_0 == null && (this.gclass629_1 == null || !GClass812.smethod_0(this.gclass629_1)))
			{
				return false;
			}
			if (this.gclass572_0.gclass1405_1.gclass1360_1 != null || this.gclass1405_0.gclass1360_1 != null)
			{
				return false;
			}
			if (this.gclass629_1 == null)
			{
				return false;
			}
			this.gclass902_0.method_18((GEnum142)2, null);
			GEnum201 genum = this.genum201_0;
			switch (genum)
			{
			case GEnum201.Movement:
				this.gclass902_0.method_12((GEnum141)1, (GEnum140)0);
				this.gstruct84_0 = this.gclass629_1.gclass1360_0.gstruct84_1 - this.gstruct84_2;
				break;
			case GEnum201.Fade:
				this.gclass902_0.method_12((GEnum141)27, (GEnum140)0);
				this.float_0 = this.gclass629_1.gclass1360_0.float_3;
				break;
			case GEnum201.Movement | GEnum201.Fade:
				break;
			case GEnum201.Scale:
				this.gclass902_0.method_12((GEnum141)28, (GEnum140)0);
				this.float_0 = this.gclass629_1.gclass1360_0.float_2;
				break;
			default:
				if (genum != GEnum201.Rotation)
				{
					if (genum == GEnum201.VectorScale)
					{
						this.gclass902_0.method_12((GEnum141)32, (GEnum140)0);
						this.float_0 = this.gclass629_1.gclass1360_0.gstruct84_2.X;
						this.float_1 = this.gclass629_1.gclass1360_0.gstruct84_2.Y;
					}
				}
				else
				{
					this.gclass902_0.method_12((GEnum141)25, (GEnum140)0);
					this.float_0 = this.gclass629_1.gclass1360_0.float_1;
				}
				break;
			}
			this.gclass902_0.method_22(this.gclass629_1, false);
			this.gstruct84_1 = this.gstruct84_2;
			this.bool_4 = true;
			this.gclass902_0.bool_3 = true;
			base.HandleDragStart();
			return true;
		}
	}

	// Token: 0x06002C2D RID: 11309 RVA: 0x00021972 File Offset: 0x0001FB72
	internal override void HandleDragEnd()
	{
		this.bool_4 = false;
		this.bool_3 = false;
		this.genum201_1 = GEnum201.None;
		this.gclass902_0.method_19(false, false);
		base.HandleDragEnd();
	}

	// Token: 0x06002C2E RID: 11310 RVA: 0x001114A8 File Offset: 0x0010F6A8
	internal override bool HandleKey(GEnum104 genum104_0, bool bool_7)
	{
		if (bool_7)
		{
			if (GClass1595.bool_0)
			{
				switch (genum104_0)
				{
				case GEnum104.D1:
					this.method_5(GEnum120.Background);
					return true;
				case GEnum104.D2:
					this.method_5(GEnum120.Fail);
					return true;
				case GEnum104.D3:
					this.method_5(GEnum120.Pass);
					return true;
				case GEnum104.D4:
					this.method_5(GEnum120.Foreground);
					return true;
				default:
					if (genum104_0 == GEnum104.V)
					{
						this.Paste();
						return true;
					}
					if (genum104_0 == GEnum104.X)
					{
						if (this.gclass629_1 != null)
						{
							this.gclass629_2 = this.gclass629_1.Clone();
							this.method_24();
							return true;
						}
					}
					break;
				}
			}
			else
			{
				if (genum104_0 == GEnum104.I)
				{
					this.method_21();
					return true;
				}
				if (this.gclass629_1 != null)
				{
					if (genum104_0 <= GEnum104.A)
					{
						if (genum104_0 == GEnum104.Delete)
						{
							this.method_24();
							return true;
						}
						if (genum104_0 == GEnum104.A)
						{
							this.method_45(-1f, 0f);
							return true;
						}
					}
					else
					{
						if (genum104_0 == GEnum104.D)
						{
							this.method_45(1f, 0f);
							return true;
						}
						if (genum104_0 == GEnum104.S)
						{
							this.method_45(0f, 1f);
							return true;
						}
						if (genum104_0 == GEnum104.W)
						{
							this.method_45(0f, -1f);
							return true;
						}
					}
				}
			}
		}
		if (this.gclass1401_0.method_13())
		{
			if (GClass1595.bool_2)
			{
				this.gclass1401_0.double_4 = 1.0;
			}
			else
			{
				this.gclass1401_0.double_4 = 10.0;
			}
			return true;
		}
		return base.HandleKey(genum104_0, bool_7);
	}

	// Token: 0x06002C2F RID: 11311 RVA: 0x0002199C File Offset: 0x0001FB9C
	internal override void ClearSelection()
	{
		this.method_26(null, true);
		base.ClearSelection();
	}

	// Token: 0x06002C30 RID: 11312 RVA: 0x0011160C File Offset: 0x0010F80C
	internal void method_26(GClass629 gclass629_4, bool bool_7)
	{
		this.gclass629_1 = gclass629_4;
		if (bool_7)
		{
			this.Update();
		}
		if (gclass629_4 != null)
		{
			this.int_0 = this.list_2.IndexOf(this.gclass629_1);
		}
		else
		{
			this.int_0 = -1;
		}
		this.gclass561_0.method_39(this.gclass629_1);
	}

	// Token: 0x06002C31 RID: 11313 RVA: 0x00111660 File Offset: 0x0010F860
	private void method_27(GStruct88 gstruct88_0)
	{
		GClass1413 gclass = null;
		this.method_30(GClass1519.int_4, out gclass, true);
		if (gclass != null)
		{
			if (gclass.int_0 == GClass1519.int_4)
			{
				gclass.gstruct88_0 = gstruct88_0;
			}
			if (gclass.int_1 == GClass1519.int_4)
			{
				gclass.gstruct88_1 = gstruct88_0;
			}
			GClass1413 gclass2 = this.list_1.Find((GClass1413 gclass1413_0) => gclass1413_0.int_1 == GClass1519.int_4);
			if (gclass2 != null && gclass2 != gclass)
			{
				gclass2.gstruct88_1 = gstruct88_0;
			}
		}
	}

	// Token: 0x06002C32 RID: 11314 RVA: 0x001116E4 File Offset: 0x0010F8E4
	private void method_28(GClass1413 gclass1413_0)
	{
		if (this.bool_4)
		{
			GEnum201 genum = this.genum201_0;
			switch (genum)
			{
			case GEnum201.Movement:
				gclass1413_0.gstruct84_1 = this.gstruct84_2 + this.gstruct84_0;
				break;
			case GEnum201.Fade:
				gclass1413_0.float_1 = GClass1614.smethod_18((this.float_0 * 200f + this.gstruct84_1.Y - this.gstruct84_2.Y) / 200f, 0f, 1f);
				break;
			case GEnum201.Movement | GEnum201.Fade:
				break;
			case GEnum201.Scale:
				gclass1413_0.float_1 = GClass1614.smethod_18((this.float_0 * 100f + this.gstruct84_1.Y - this.gstruct84_2.Y) / 100f, 0.1f, 5f);
				break;
			default:
				if (genum != GEnum201.Rotation)
				{
					if (genum == GEnum201.VectorScale)
					{
						gclass1413_0.gstruct84_1 = new GStruct84(GClass1614.smethod_18((this.float_0 * 100f + this.gstruct84_1.X - this.gstruct84_2.X) / 100f, 0.1f, 5f), GClass1614.smethod_18((this.float_1 * 100f + this.gstruct84_1.Y - this.gstruct84_2.Y) / 100f, 0.1f, 5f));
					}
				}
				else
				{
					gclass1413_0.float_1 = GClass1614.smethod_18((this.float_0 * 50f + this.gstruct84_1.Y - this.gstruct84_2.Y) / 50f, -50f, 50f);
				}
				break;
			}
		}
		else
		{
			GEnum201 genum = this.genum201_0;
			switch (genum)
			{
			case GEnum201.Movement:
				gclass1413_0.gstruct84_1 = this.gclass629_1.gclass1360_0.gstruct84_1;
				break;
			case GEnum201.Fade:
				gclass1413_0.float_1 = this.gclass629_1.gclass1360_0.float_3;
				break;
			case GEnum201.Movement | GEnum201.Fade:
				break;
			case GEnum201.Scale:
				gclass1413_0.float_1 = this.gclass629_1.gclass1360_0.float_2;
				break;
			default:
				if (genum != GEnum201.Rotation)
				{
					if (genum == GEnum201.VectorScale)
					{
						gclass1413_0.gstruct84_1 = this.gclass629_1.gclass1360_0.gstruct84_2;
					}
				}
				else
				{
					gclass1413_0.float_1 = this.gclass629_1.gclass1360_0.float_1;
				}
				break;
			}
		}
		this.gclass902_0.bool_3 = true;
	}

	// Token: 0x06002C33 RID: 11315 RVA: 0x00111948 File Offset: 0x0010FB48
	private void method_29(GClass1413 gclass1413_0)
	{
		if (this.bool_4)
		{
			GEnum201 genum = this.genum201_0;
			switch (genum)
			{
			case GEnum201.Movement:
				gclass1413_0.gstruct84_0 = this.gstruct84_2 + this.gstruct84_0;
				break;
			case GEnum201.Fade:
				gclass1413_0.float_0 = GClass1614.smethod_18((this.float_0 * 200f + this.gstruct84_1.Y - this.gstruct84_2.Y) / 200f, 0f, 1f);
				break;
			case GEnum201.Movement | GEnum201.Fade:
				break;
			case GEnum201.Scale:
				gclass1413_0.float_0 = GClass1614.smethod_18((this.float_0 * 100f + this.gstruct84_1.Y - this.gstruct84_2.Y) / 100f, 0.1f, 5f);
				break;
			default:
				if (genum != GEnum201.Rotation)
				{
					if (genum == GEnum201.VectorScale)
					{
						gclass1413_0.gstruct84_0 = new GStruct84(GClass1614.smethod_18((this.float_0 * 100f + this.gstruct84_1.X - this.gstruct84_2.X) / 100f, 0.1f, 5f), GClass1614.smethod_18((this.float_1 * 100f + this.gstruct84_1.Y - this.gstruct84_2.Y) / 100f, 0.1f, 5f));
					}
				}
				else
				{
					gclass1413_0.float_0 = GClass1614.smethod_18((this.float_0 * 50f + this.gstruct84_1.Y - this.gstruct84_2.Y) / 50f, -50f, 50f);
				}
				break;
			}
		}
		else
		{
			GEnum201 genum = this.genum201_0;
			switch (genum)
			{
			case GEnum201.Movement:
				gclass1413_0.gstruct84_0 = this.gclass629_1.gclass1360_0.gstruct84_1;
				break;
			case GEnum201.Fade:
				gclass1413_0.float_0 = this.gclass629_1.gclass1360_0.float_3;
				break;
			case GEnum201.Movement | GEnum201.Fade:
				break;
			case GEnum201.Scale:
				gclass1413_0.float_0 = this.gclass629_1.gclass1360_0.float_2;
				break;
			default:
				if (genum != GEnum201.Rotation)
				{
					if (genum == GEnum201.VectorScale)
					{
						gclass1413_0.gstruct84_0 = this.gclass629_1.gclass1360_0.gstruct84_2;
					}
				}
				else
				{
					gclass1413_0.float_0 = this.gclass629_1.gclass1360_0.float_1;
				}
				break;
			}
		}
		this.gclass902_0.bool_3 = true;
	}

	// Token: 0x06002C34 RID: 11316 RVA: 0x00111BAC File Offset: 0x0010FDAC
	internal int method_30(int int_3, out GClass1413 gclass1413_0, bool bool_7)
	{
		GClass812.GClass802 gclass = new GClass812.GClass802();
		this.gclass902_0.bool_3 = true;
		int num = -1;
		gclass.gclass1413_0 = null;
		gclass1413_0 = null;
		if (this.gclass629_1 == null)
		{
			return num;
		}
		GClass1360 gclass1360_ = this.gclass629_1.gclass1360_0;
		int i = this.list_1.Count - 1;
		while (i >= 0)
		{
			GClass1413 gclass2 = this.list_1[i];
			if (gclass2.int_1 == int_3)
			{
				gclass.gclass1413_0 = gclass2;
				num = gclass1360_.list_0.IndexOf(gclass2);
			}
			else if (gclass2.int_0 == int_3)
			{
				gclass.gclass1413_0 = gclass2;
				num = gclass1360_.list_0.IndexOf(gclass2);
			}
			else if (gclass2.int_0 == gclass2.int_1)
			{
				if (gclass2.int_1 > int_3)
				{
					gclass2.int_0 = int_3;
				}
				else
				{
					gclass2.int_1 = int_3;
				}
				gclass.gclass1413_0 = gclass2;
				num = gclass1360_.list_0.IndexOf(gclass2);
			}
			else if (gclass2.int_0 <= int_3 || i != 0)
			{
				if (i != this.list_1.Count - 1 || gclass2.int_1 >= GClass1519.int_4)
				{
					if (gclass2.int_1 > int_3)
					{
						if (gclass2.int_0 < int_3)
						{
							gclass.gclass1413_0 = new GClass1413
							{
								int_0 = int_3,
								int_1 = gclass2.int_1,
								genum201_0 = this.genum201_0,
								gstruct84_1 = gclass2.gstruct84_1,
								float_1 = gclass2.float_1,
								gstruct88_1 = gclass2.gstruct88_1
							};
							gclass2.int_1 = int_3;
							num = gclass1360_.list_0.IndexOf(gclass2) + 1;
							this.gclass902_0.method_12((GEnum141)30, (GEnum140)0);
							this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, gclass.gclass1413_0, num), false);
							gclass1360_.list_0.Insert(num, gclass.gclass1413_0);
							break;
						}
						if (this.list_1[i - 1].int_1 < int_3)
						{
							num = gclass1360_.list_0.IndexOf(gclass2);
							gclass.gclass1413_0 = new GClass1413
							{
								int_0 = int_3,
								int_1 = gclass2.int_0,
								genum201_0 = this.genum201_0,
								gstruct84_1 = gclass2.gstruct84_0,
								float_1 = gclass2.float_0,
								gstruct88_1 = gclass2.gstruct88_0
							};
							this.gclass902_0.method_12((GEnum141)30, (GEnum140)0);
							this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, gclass.gclass1413_0, num), false);
							gclass1360_.list_0.Insert(num, gclass.gclass1413_0);
							gclass.gclass1413_0 = new GClass1413
							{
								int_0 = this.list_1[i - 1].int_1,
								int_1 = int_3,
								genum201_0 = this.genum201_0,
								gstruct84_0 = this.list_1[i - 1].gstruct84_1,
								float_0 = this.list_1[i - 1].float_1,
								gstruct88_0 = this.list_1[i - 1].gstruct88_1
							};
							this.gclass902_0.method_12((GEnum141)30, (GEnum140)0);
							this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, gclass.gclass1413_0, num), false);
							gclass1360_.list_0.Insert(num, gclass.gclass1413_0);
							break;
						}
					}
					i--;
					continue;
				}
				gclass.gclass1413_0 = new GClass1413
				{
					int_0 = gclass2.int_1,
					int_1 = int_3,
					genum201_0 = this.genum201_0,
					gstruct84_0 = gclass2.gstruct84_1,
					float_0 = gclass2.float_1,
					gstruct88_0 = gclass2.gstruct88_1
				};
				num = gclass1360_.list_0.IndexOf(gclass2) + 1;
				this.gclass902_0.method_12((GEnum141)30, (GEnum140)0);
				this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, gclass.gclass1413_0, num), false);
				gclass1360_.list_0.Insert(num, gclass.gclass1413_0);
			}
			else
			{
				gclass.gclass1413_0 = new GClass1413
				{
					int_0 = int_3,
					int_1 = gclass2.int_0,
					genum201_0 = this.genum201_0,
					gstruct84_1 = gclass2.gstruct84_0,
					float_1 = gclass2.float_0,
					gstruct88_1 = gclass2.gstruct88_0
				};
				num = gclass1360_.list_0.IndexOf(gclass2);
				this.gclass902_0.method_12((GEnum141)30, (GEnum140)0);
				this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, gclass.gclass1413_0, num), false);
				gclass1360_.list_0.Insert(num, gclass.gclass1413_0);
			}
			IL_4C5:
			if (gclass.gclass1413_0 == null)
			{
				if (!bool_7)
				{
					return -1;
				}
				gclass.gclass1413_0 = new GClass1413
				{
					int_0 = int_3,
					int_1 = int_3,
					genum201_0 = this.genum201_0
				};
				this.gclass902_0.method_12((GEnum141)30, (GEnum140)0);
				this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, gclass.gclass1413_0, 0), false);
				gclass1360_.list_0.Insert(0, gclass.gclass1413_0);
			}
			bool flag = gclass.gclass1413_0.int_0 == GClass1519.int_4;
			bool flag2 = gclass.gclass1413_0.int_1 == GClass1519.int_4;
			if (flag && flag2)
			{
				this.method_29(gclass.gclass1413_0);
				this.method_28(gclass.gclass1413_0);
			}
			else if (flag2)
			{
				this.method_28(gclass.gclass1413_0);
				GClass1413 gclass3 = this.list_1.Find(new Predicate<GClass1413>(gclass.method_0));
				if (gclass3 != null)
				{
					this.method_29(gclass3);
				}
			}
			else if (flag)
			{
				this.method_29(gclass.gclass1413_0);
				GClass1413 gclass4 = this.list_1.Find(new Predicate<GClass1413>(gclass.method_1));
				if (gclass4 != null)
				{
					this.method_28(gclass4);
				}
			}
			gclass1413_0 = gclass.gclass1413_0;
			return num;
		}
		goto IL_4C5;
	}

	// Token: 0x06002C35 RID: 11317 RVA: 0x001121AC File Offset: 0x001103AC
	internal void method_31(int int_3)
	{
		if (this.gclass629_1 == null)
		{
			return;
		}
		int num = -1;
		int num2 = -1;
		int i = 0;
		while (i < this.list_1.Count)
		{
			GClass1413 gclass = this.list_1[i];
			if (gclass.int_0 == int_3 && gclass.int_1 == int_3)
			{
				this.gclass902_0.method_12((GEnum141)31, (GEnum140)0);
				this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, gclass, this.gclass629_1.gclass1360_0.list_0.IndexOf(gclass)), false);
				this.gclass629_1.gclass1360_0.list_0.Remove(gclass);
				return;
			}
			if (gclass.int_0 == int_3)
			{
				num2 = i;
				IL_B2:
				if (num >= 0 && num2 >= 0)
				{
					GClass1413 gclass2 = this.list_1[num2];
					GClass1413 gclass3 = this.list_1[num];
					this.gclass902_0.method_12((GEnum141)31, (GEnum140)0);
					this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, gclass2, this.gclass629_1.gclass1360_0.list_0.IndexOf(gclass2)), false);
					this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, gclass3, this.gclass629_1.gclass1360_0.list_0.IndexOf(gclass3)), false);
					this.gclass629_1.gclass1360_0.list_0.Remove(gclass2);
					this.gclass629_1.gclass1360_0.list_0.Remove(gclass3);
					GClass1413 gclass4 = new GClass1413();
					gclass4.genum201_0 = gclass3.genum201_0;
					gclass4.gstruct84_1 = gclass2.gstruct84_1;
					gclass4.float_1 = gclass2.float_1;
					gclass4.gstruct88_1 = gclass2.gstruct88_1;
					gclass4.gstruct84_0 = gclass3.gstruct84_0;
					gclass4.float_0 = gclass3.float_0;
					gclass4.gstruct88_0 = gclass3.gstruct88_0;
					gclass4.int_0 = gclass3.int_0;
					gclass4.int_1 = gclass2.int_1;
					this.gclass902_0.method_12((GEnum141)30, (GEnum140)0);
					this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, gclass4, num), false);
					this.gclass629_1.gclass1360_0.list_0.Insert(num, gclass4);
					return;
				}
				if (num >= 0)
				{
					GClass1413 gclass5 = this.list_1[num];
					gclass5.int_1 = gclass5.int_0;
					gclass5.gstruct84_1 = gclass5.gstruct84_0;
					gclass5.float_1 = gclass5.float_0;
					gclass5.gstruct88_1 = gclass5.gstruct88_0;
				}
				if (num2 >= 0)
				{
					GClass1413 gclass6 = this.list_1[num2];
					gclass6.int_0 = gclass6.int_1;
					gclass6.gstruct84_0 = gclass6.gstruct84_1;
					gclass6.float_0 = gclass6.float_1;
					gclass6.gstruct88_0 = gclass6.gstruct88_1;
				}
				return;
			}
			else
			{
				if (gclass.int_1 == int_3)
				{
					num = i;
				}
				i++;
			}
		}
		goto IL_B2;
	}

	// Token: 0x06002C36 RID: 11318 RVA: 0x00112478 File Offset: 0x00110678
	private void method_32()
	{
		if (this.gclass629_1 == null)
		{
			return;
		}
		GClass1413 gclass = this.list_1.FindLast(new Predicate<GClass1413>(GClass812.GClass801.Instance.method_6));
		if (gclass != null)
		{
			if (gclass.int_1 < GClass1519.int_4)
			{
				GClass1519.smethod_3(gclass.int_1, false, false);
				return;
			}
			if (gclass.int_0 < GClass1519.int_4)
			{
				GClass1519.smethod_3(gclass.int_0, false, false);
			}
		}
	}

	// Token: 0x06002C37 RID: 11319 RVA: 0x001124E4 File Offset: 0x001106E4
	private void method_33()
	{
		if (this.gclass629_1 == null)
		{
			return;
		}
		GClass1413 gclass = this.list_1.Find((GClass1413 gclass1413_0) => gclass1413_0.int_0 > GClass1519.int_4 || gclass1413_0.int_1 > GClass1519.int_4);
		if (gclass != null)
		{
			if (gclass.int_0 > GClass1519.int_4)
			{
				GClass1519.smethod_3(gclass.int_0, false, false);
				return;
			}
			if (gclass.int_1 > GClass1519.int_4)
			{
				GClass1519.smethod_3(gclass.int_1, false, false);
			}
		}
	}

	// Token: 0x06002C38 RID: 11320 RVA: 0x00112560 File Offset: 0x00110760
	private void method_34(bool bool_7)
	{
		if (this.gclass629_1 == null)
		{
			return;
		}
		if (!bool_7)
		{
			this.gclass1352_17.method_6(false);
			this.gclass1352_18.method_6(false);
		}
		this.gclass902_0.method_17((GEnum142)2, (GEnum141)33, this.gclass629_1);
		if (bool_7)
		{
			int num = this.list_1.FindIndex(new Predicate<GClass1413>(GClass812.GClass801.Instance.method_7));
			if (num >= 0)
			{
				this.gclass902_0.method_19(true, false);
				return;
			}
			num = this.list_1.FindLastIndex(new Predicate<GClass1413>(GClass812.GClass801.Instance.method_8));
			if (num < 0)
			{
				this.gclass902_0.method_19(true, false);
				return;
			}
			GClass1413 gclass = this.list_1[num];
			int num2 = -1;
			GClass1413 gclass2;
			if (gclass.int_0 == gclass.int_1)
			{
				num2 = this.gclass629_1.gclass1360_0.list_0.IndexOf(gclass);
				gclass2 = gclass;
			}
			else
			{
				gclass2 = gclass.Clone();
				gclass2.int_0 = gclass2.int_1;
				gclass2.float_0 = gclass2.float_1;
				gclass2.gstruct84_0 = gclass2.gstruct84_1;
				gclass2.gstruct88_0 = gclass2.gstruct88_1;
			}
			num = this.list_1.FindIndex(new Predicate<GClass1413>(GClass812.GClass801.Instance.method_9));
			if (num < 0)
			{
				this.gclass902_0.method_19(true, false);
				return;
			}
			if (num2 >= 0)
			{
				this.gclass902_0.method_12((GEnum141)31, (GEnum140)0);
				this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, this.gclass629_1.gclass1360_0.list_0[num2], num2), false);
				this.gclass629_1.gclass1360_0.list_0.RemoveAt(num2);
			}
			gclass = this.list_1[num];
			if (gclass.int_0 == gclass.int_1)
			{
				num2 = this.gclass629_1.gclass1360_0.list_0.IndexOf(gclass);
				this.gclass902_0.method_12((GEnum141)31, (GEnum140)0);
				this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, this.gclass629_1.gclass1360_0.list_0[num2], num2), false);
				this.gclass629_1.gclass1360_0.list_0.RemoveAt(num2);
			}
			gclass2.float_1 = gclass.float_0;
			gclass2.gstruct84_1 = gclass.gstruct84_0;
			gclass2.gstruct88_1 = gclass.gstruct88_0;
			gclass2.int_1 = gclass.int_0;
			this.gclass902_0.method_12((GEnum141)30, (GEnum140)0);
			if (num2 >= 0)
			{
				this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, gclass2, num2), false);
				this.gclass629_1.gclass1360_0.list_0.Insert(num2, gclass2);
			}
			else
			{
				this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, gclass2, num + 1), false);
				this.gclass629_1.gclass1360_0.list_0.Insert(num + 1, gclass2);
			}
		}
		else
		{
			int num3 = this.list_1.FindIndex(new Predicate<GClass1413>(GClass812.GClass801.Instance.method_10));
			if (num3 < 0)
			{
				this.gclass902_0.method_19(true, false);
				return;
			}
			GClass1413 gclass3 = this.list_1[num3];
			int index = this.gclass629_1.gclass1360_0.list_0.IndexOf(gclass3);
			this.gclass902_0.method_12((GEnum141)31, (GEnum140)0);
			this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, this.gclass629_1.gclass1360_0.list_0[index], index), false);
			this.gclass629_1.gclass1360_0.list_0.RemoveAt(index);
			if (num3 == this.list_1.Count - 1 || this.list_1[num3 + 1].int_0 != gclass3.int_1)
			{
				GClass1413 gclass4 = gclass3.Clone();
				gclass4.int_0 = gclass4.int_1;
				gclass4.float_0 = gclass4.float_1;
				gclass4.gstruct84_0 = gclass4.gstruct84_1;
				gclass4.gstruct88_0 = gclass4.gstruct88_1;
				this.gclass902_0.method_12((GEnum141)30, (GEnum140)0);
				this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, gclass4, index), false);
				this.gclass629_1.gclass1360_0.list_0.Insert(index, gclass4);
			}
			if (num3 == 0 || this.list_1[num3 - 1].int_1 != gclass3.int_0)
			{
				GClass1413 gclass5 = gclass3.Clone();
				gclass5.int_1 = gclass5.int_0;
				gclass5.float_1 = gclass5.float_0;
				gclass5.gstruct84_1 = gclass5.gstruct84_0;
				gclass5.gstruct88_1 = gclass5.gstruct88_0;
				this.gclass902_0.method_12((GEnum141)30, (GEnum140)0);
				this.gclass902_0.method_22(new GClass898.GClass832(this.gclass629_1, gclass5, index), false);
				this.gclass629_1.gclass1360_0.list_0.Insert(index, gclass5);
			}
		}
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002C39 RID: 11321 RVA: 0x00112A48 File Offset: 0x00110C48
	private void method_35(GEnum264 genum264_1)
	{
		if (this.gclass629_1 != null)
		{
			this.genum264_0 = genum264_1;
			this.gclass1352_17.method_6(this.genum264_0 == (GEnum264)2);
			this.gclass1352_18.method_6(this.genum264_0 == (GEnum264)1);
			if (!this.gclass1352_19.method_3() && this.genum264_0 != (GEnum264)0)
			{
				this.gclass1352_19.method_4(true);
			}
			GClass1413 gclass = this.list_1.Find(new Predicate<GClass1413>(GClass812.GClass801.Instance.method_11));
			if (gclass != null)
			{
				this.gclass902_0.method_17((GEnum142)2, (GEnum141)34, this.gclass629_1);
				this.gclass902_0.method_22(gclass, false);
				gclass.genum264_0 = this.genum264_0;
				this.gclass902_0.method_19(false, false);
			}
		}
	}

	// Token: 0x06002C3A RID: 11322 RVA: 0x00112B0C File Offset: 0x00110D0C
	private void method_36(object sender, EventArgs e)
	{
		if (this.gclass629_1 == null)
		{
			return;
		}
		this.method_44();
		if (this.genum201_0 != GEnum201.Colour)
		{
			GClass1413 gclass;
			this.method_30(GClass1519.int_4, out gclass, true);
		}
		else
		{
			ColorDialog colorDialog = new ColorDialog();
			if (colorDialog.ShowDialog() == DialogResult.OK)
			{
				this.method_27(new GStruct88(colorDialog.Color.R, colorDialog.Color.G, colorDialog.Color.B));
			}
		}
		this.gclass902_0.method_19(false, false);
	}

	// Token: 0x06002C3B RID: 11323 RVA: 0x000219AC File Offset: 0x0001FBAC
	private void method_37(object sender, EventArgs e)
	{
		if (this.gclass629_1 != null)
		{
			this.method_44();
			this.method_31(GClass1519.int_4);
			this.gclass902_0.method_19(false, false);
		}
	}

	// Token: 0x06002C3C RID: 11324 RVA: 0x000219D4 File Offset: 0x0001FBD4
	private void method_38(object sender, EventArgs e)
	{
		this.method_33();
	}

	// Token: 0x06002C3D RID: 11325 RVA: 0x000219DC File Offset: 0x0001FBDC
	private void method_39(object object_0, bool bool_7)
	{
		this.method_35(bool_7 ? ((GEnum264)2) : ((GEnum264)0));
	}

	// Token: 0x06002C3E RID: 11326 RVA: 0x000219EB File Offset: 0x0001FBEB
	private void method_40(object object_0, bool bool_7)
	{
		this.method_35(bool_7 ? ((GEnum264)1) : ((GEnum264)0));
	}

	// Token: 0x06002C3F RID: 11327 RVA: 0x00112B94 File Offset: 0x00110D94
	private void method_41(bool bool_7)
	{
		if (this.int_2 == 0 && !bool_7)
		{
			this.int_2 = 1;
			this.gclass1367_3.SetText("Scale\nFade\nRotation\nColour");
			return;
		}
		if (this.int_2 == 1 && bool_7)
		{
			this.int_2 = 0;
			this.gclass1367_3.SetText("Movement\nScale\nFade\nRotation");
		}
	}

	// Token: 0x06002C40 RID: 11328 RVA: 0x00112BE8 File Offset: 0x00110DE8
	private void method_42(GEnum201 genum201_2, bool bool_7)
	{
		if (this.gclass629_1 != null)
		{
			GEnum201 genum = this.genum201_0;
			this.genum201_0 = genum201_2;
			this.method_44();
			this.list_1 = this.gclass629_1.gclass1360_0.list_0.FindAll((GClass1413 gclass1413_0) => gclass1413_0.genum201_0 == this.genum201_0);
			GClass1413 gclass;
			this.method_30(GClass1519.int_4, out gclass, true);
			if (!bool_7)
			{
				this.gclass902_0.method_12((GEnum141)31, (GEnum140)0);
				this.gclass902_0.method_22(gclass, false);
				this.gclass629_1.gclass1360_0.list_0.Remove(gclass);
			}
			this.gclass902_0.method_19(false, false);
			this.genum201_0 = genum;
		}
	}

	// Token: 0x06002C41 RID: 11329 RVA: 0x00112C94 File Offset: 0x00110E94
	private void method_43(GEnum201 genum201_2)
	{
		if (this.genum201_0 != genum201_2)
		{
			this.gclass1352_9.method_6(genum201_2 == GEnum201.Fade);
			this.gclass1352_14.method_6(genum201_2 == GEnum201.Scale);
			this.gclass1352_15.method_6(genum201_2 == GEnum201.VectorScale);
			this.gclass1352_12.method_6(genum201_2 == GEnum201.Movement);
			this.gclass1352_13.method_6(genum201_2 == GEnum201.Rotation);
			this.gclass1352_16.method_6(genum201_2 == GEnum201.Colour);
			this.genum201_0 = genum201_2;
		}
	}

	// Token: 0x06002C42 RID: 11330 RVA: 0x00112D10 File Offset: 0x00110F10
	private void method_44()
	{
		if (this.gclass629_1 != null)
		{
			this.gclass902_0.method_18((GEnum142)2, null);
			GEnum201 genum = this.genum201_0;
			if (genum <= GEnum201.Colour)
			{
				switch (genum)
				{
				case GEnum201.Movement:
					this.gclass902_0.method_12((GEnum141)1, (GEnum140)0);
					break;
				case GEnum201.Fade:
					this.gclass902_0.method_12((GEnum141)27, (GEnum140)0);
					break;
				case GEnum201.Movement | GEnum201.Fade:
					break;
				case GEnum201.Scale:
					this.gclass902_0.method_12((GEnum141)28, (GEnum140)0);
					break;
				default:
					if (genum != GEnum201.Rotation)
					{
						if (genum == GEnum201.Colour)
						{
							this.gclass902_0.method_12((GEnum141)29, (GEnum140)0);
						}
					}
					else
					{
						this.gclass902_0.method_12((GEnum141)25, (GEnum140)0);
					}
					break;
				}
			}
			else if (genum != GEnum201.ParameterFlipHorizontal)
			{
				if (genum != GEnum201.ParameterFlipVertical)
				{
					if (genum == GEnum201.VectorScale)
					{
						this.gclass902_0.method_12((GEnum141)32, (GEnum140)0);
					}
				}
				else
				{
					this.gclass902_0.method_12((GEnum141)24, (GEnum140)2);
				}
			}
			else
			{
				this.gclass902_0.method_12((GEnum141)24, (GEnum140)1);
			}
			this.gclass902_0.method_22(this.gclass629_1, false);
		}
	}

	// Token: 0x06002C43 RID: 11331 RVA: 0x00112E18 File Offset: 0x00111018
	private void method_45(float float_2, float float_3)
	{
		GClass812.GClass803 gclass = new GClass812.GClass803();
		if (this.gclass629_1 == null)
		{
			return;
		}
		gclass.genum201_0 = this.genum201_0;
		if (this.genum201_0 != GEnum201.Movement)
		{
			this.genum201_0 = GEnum201.Movement;
			this.list_1 = this.gclass629_1.gclass1360_0.list_0.FindAll(new Predicate<GClass1413>(GClass812.GClass801.Instance.method_3));
		}
		this.gclass902_0.method_17((GEnum142)2, (GEnum141)1, this.gclass629_1);
		GClass1413 gclass2;
		this.method_30(GClass1519.int_4, out gclass2, true);
		if (gclass2 == null)
		{
			this.gclass902_0.method_19(false, false);
			return;
		}
		GStruct84 gstruct = new GStruct84(float_2, float_3);
		if (gclass2.int_0 == GClass1519.int_4)
		{
			gclass2.gstruct84_0 += gstruct;
		}
		if (gclass2.int_1 == GClass1519.int_4)
		{
			gclass2.gstruct84_1 += gstruct;
		}
		GClass1413 gclass3 = this.list_1.Find(new Predicate<GClass1413>(GClass812.GClass801.Instance.method_4));
		if (gclass3 != null && gclass3 != gclass2)
		{
			gclass3.gstruct84_1 += gstruct;
		}
		this.gclass902_0.method_19(false, false);
		if (gclass.genum201_0 != this.genum201_0)
		{
			this.genum201_0 = gclass.genum201_0;
			this.list_1 = this.gclass629_1.gclass1360_0.list_0.FindAll(new Predicate<GClass1413>(gclass.method_0));
		}
	}

	// Token: 0x06002C44 RID: 11332 RVA: 0x000219FA File Offset: 0x0001FBFA
	private void method_46(object sender, EventArgs e)
	{
		this.method_41(true);
	}

	// Token: 0x06002C45 RID: 11333 RVA: 0x00021A03 File Offset: 0x0001FC03
	private void method_47(object object_0, bool bool_7)
	{
		this.method_43(GEnum201.Movement);
	}

	// Token: 0x06002C46 RID: 11334 RVA: 0x00021A0C File Offset: 0x0001FC0C
	private void method_48(object object_0, bool bool_7)
	{
		this.method_43(GEnum201.Scale);
	}

	// Token: 0x06002C47 RID: 11335 RVA: 0x00021A15 File Offset: 0x0001FC15
	private void method_49(object object_0, bool bool_7)
	{
		this.method_43(GEnum201.Rotation);
	}

	// Token: 0x06002C48 RID: 11336 RVA: 0x00021A1E File Offset: 0x0001FC1E
	private void method_50(object object_0, bool bool_7)
	{
		this.method_43(GEnum201.Colour);
	}

	// Token: 0x06002C49 RID: 11337 RVA: 0x00021A28 File Offset: 0x0001FC28
	private void method_51(object object_0, bool bool_7)
	{
		this.method_42(GEnum201.ParameterFlipHorizontal, bool_7);
	}

	// Token: 0x06002C4A RID: 11338 RVA: 0x00021A33 File Offset: 0x0001FC33
	private void method_52(object object_0, bool bool_7)
	{
		this.method_42(GEnum201.ParameterFlipVertical, bool_7);
	}

	// Token: 0x06002C4B RID: 11339 RVA: 0x00021A3E File Offset: 0x0001FC3E
	private bool method_53(GClass1413 gclass1413_0)
	{
		return gclass1413_0.genum201_0 == this.genum201_0;
	}

	// Token: 0x06002C4C RID: 11340 RVA: 0x00021A4E File Offset: 0x0001FC4E
	private bool method_54(GClass1413 gclass1413_0)
	{
		return gclass1413_0.genum201_0 == this.genum201_1;
	}

	// Token: 0x04002039 RID: 8249
	internal GClass561 gclass561_0;

	// Token: 0x0400203A RID: 8250
	private GClass1367 gclass1367_0;

	// Token: 0x0400203B RID: 8251
	private GClass1367 gclass1367_1;

	// Token: 0x0400203C RID: 8252
	private GClass1367 gclass1367_2;

	// Token: 0x0400203D RID: 8253
	private GClass1405 gclass1405_1;

	// Token: 0x0400203E RID: 8254
	private GClass1352 gclass1352_0;

	// Token: 0x0400203F RID: 8255
	private GClass1352 gclass1352_1;

	// Token: 0x04002040 RID: 8256
	private GClass1352 gclass1352_2;

	// Token: 0x04002041 RID: 8257
	private GClass1352 gclass1352_3;

	// Token: 0x04002042 RID: 8258
	private GClass1352 gclass1352_4;

	// Token: 0x04002043 RID: 8259
	private GClass1352 gclass1352_5;

	// Token: 0x04002044 RID: 8260
	private GClass1352 gclass1352_6;

	// Token: 0x04002045 RID: 8261
	private GClass1352 gclass1352_7;

	// Token: 0x04002046 RID: 8262
	private GClass1352 gclass1352_8;

	// Token: 0x04002047 RID: 8263
	private GClass1352 gclass1352_9;

	// Token: 0x04002048 RID: 8264
	private GClass1352 gclass1352_10;

	// Token: 0x04002049 RID: 8265
	private GClass1352 gclass1352_11;

	// Token: 0x0400204A RID: 8266
	private GClass1352 gclass1352_12;

	// Token: 0x0400204B RID: 8267
	private GClass1352 gclass1352_13;

	// Token: 0x0400204C RID: 8268
	private GClass1352 gclass1352_14;

	// Token: 0x0400204D RID: 8269
	private GClass1352 gclass1352_15;

	// Token: 0x0400204E RID: 8270
	private GClass1352 gclass1352_16;

	// Token: 0x0400204F RID: 8271
	private GClass1352 gclass1352_17;

	// Token: 0x04002050 RID: 8272
	private GClass1352 gclass1352_18;

	// Token: 0x04002051 RID: 8273
	private GClass1352 gclass1352_19;

	// Token: 0x04002052 RID: 8274
	private bool bool_2;

	// Token: 0x04002053 RID: 8275
	private bool bool_3;

	// Token: 0x04002054 RID: 8276
	private GEnum264 genum264_0;

	// Token: 0x04002055 RID: 8277
	private GEnum275 genum275_0;

	// Token: 0x04002056 RID: 8278
	internal GEnum201 genum201_0;

	// Token: 0x04002057 RID: 8279
	private GEnum201 genum201_1;

	// Token: 0x04002058 RID: 8280
	private GStruct84 gstruct84_0;

	// Token: 0x04002059 RID: 8281
	private GStruct84 gstruct84_1;

	// Token: 0x0400205A RID: 8282
	private float float_0;

	// Token: 0x0400205B RID: 8283
	private float float_1;

	// Token: 0x0400205C RID: 8284
	private GClass635 gclass635_0;

	// Token: 0x0400205D RID: 8285
	private GClass629 gclass629_0;

	// Token: 0x0400205E RID: 8286
	private List<GClass629> list_0 = new List<GClass629>();

	// Token: 0x0400205F RID: 8287
	private bool bool_4;

	// Token: 0x04002060 RID: 8288
	private GStruct84 gstruct84_2;

	// Token: 0x04002061 RID: 8289
	internal GClass629 gclass629_1;

	// Token: 0x04002062 RID: 8290
	private GClass629 gclass629_2;

	// Token: 0x04002063 RID: 8291
	private List<GClass1413> list_1;

	// Token: 0x04002064 RID: 8292
	internal int int_0;

	// Token: 0x04002065 RID: 8293
	private int int_1;

	// Token: 0x04002066 RID: 8294
	public bool bool_5;

	// Token: 0x04002067 RID: 8295
	private List<GClass629> list_2;

	// Token: 0x04002068 RID: 8296
	private int int_2;

	// Token: 0x04002069 RID: 8297
	private GClass1367 gclass1367_3;

	// Token: 0x0400206A RID: 8298
	private GClass1367 gclass1367_4;

	// Token: 0x0400206B RID: 8299
	private GClass629 gclass629_3;

	// Token: 0x0400206C RID: 8300
	private GClass1401 gclass1401_0;

	// Token: 0x0400206D RID: 8301
	private bool bool_6;

	// Token: 0x0200059A RID: 1434
	public sealed class GClass800
	{
		// Token: 0x06002C54 RID: 11348 RVA: 0x00112F78 File Offset: 0x00111178
		internal void method_0(object sender, EventArgs e)
		{
			if (this.gclass559_0.string_1 != null)
			{
				GClass629 gclass = (!this.gclass559_0.bool_6) ? new GClass632(this.gclass559_0.string_1, new GStruct84(320f, 240f), GEnum275.Centre, GEnum120.Foreground, false) : new GClass630(this.gclass559_0.string_1, new GStruct84(320f, 240f), GEnum275.Centre, GEnum120.Foreground, this.gclass559_0.int_2, this.gclass559_0.double_0, false, GEnum204.LoopForever);
				this.gclass812_0.gclass902_0.method_15((GEnum142)2, (GEnum141)8, (GEnum140)131072, null);
				this.gclass812_0.gclass902_0.method_22(gclass, false);
				this.gclass812_0.gclass635_0.method_4(gclass);
				this.gclass812_0.method_26(gclass, true);
				this.gclass812_0.method_44();
				GClass1413 gclass2;
				this.gclass812_0.method_30(GClass1519.int_4, out gclass2, true);
				this.gclass812_0.gclass902_0.method_19(false, false);
				this.gclass812_0.gclass561_0.bool_11 = true;
			}
		}

		// Token: 0x0400206E RID: 8302
		public GClass559 gclass559_0;

		// Token: 0x0400206F RID: 8303
		public GClass812 gclass812_0;
	}

	// Token: 0x0200059B RID: 1435
	[Serializable]
	public sealed class GClass801
	{
		// Token: 0x06002C56 RID: 11350 RVA: 0x00021A97 File Offset: 0x0001FC97
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.int_0 <= GClass1519.int_4 && gclass1413_0.int_1 >= GClass1519.int_4;
		}

		// Token: 0x06002C57 RID: 11351 RVA: 0x00021AB8 File Offset: 0x0001FCB8
		internal bool method_1(GClass1413 gclass1413_0)
		{
			return gclass1413_0.int_0 <= GClass1519.int_4 && gclass1413_0.int_1 >= GClass1519.int_4 && gclass1413_0.genum201_0 == GEnum201.ParameterFlipHorizontal;
		}

		// Token: 0x06002C58 RID: 11352 RVA: 0x00021AE0 File Offset: 0x0001FCE0
		internal bool method_2(GClass1413 gclass1413_0)
		{
			return gclass1413_0.int_0 <= GClass1519.int_4 && gclass1413_0.int_1 >= GClass1519.int_4 && gclass1413_0.genum201_0 == GEnum201.ParameterFlipVertical;
		}

		// Token: 0x06002C59 RID: 11353 RVA: 0x0001DD50 File Offset: 0x0001BF50
		internal bool method_3(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Movement;
		}

		// Token: 0x06002C5A RID: 11354 RVA: 0x00021B08 File Offset: 0x0001FD08
		internal bool method_4(GClass1413 gclass1413_0)
		{
			return gclass1413_0.int_1 == GClass1519.int_4;
		}

		// Token: 0x06002C5B RID: 11355 RVA: 0x00021B17 File Offset: 0x0001FD17
		internal bool method_5(GClass629 gclass629_0)
		{
			return gclass629_0.genum119_0 == GEnum119.Video;
		}

		// Token: 0x06002C5C RID: 11356 RVA: 0x00021B22 File Offset: 0x0001FD22
		internal bool method_6(GClass1413 gclass1413_0)
		{
			return gclass1413_0.int_0 < GClass1519.int_4 || gclass1413_0.int_1 < GClass1519.int_4;
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x00021A97 File Offset: 0x0001FC97
		internal bool method_7(GClass1413 gclass1413_0)
		{
			return gclass1413_0.int_0 <= GClass1519.int_4 && gclass1413_0.int_1 >= GClass1519.int_4;
		}

		// Token: 0x06002C5E RID: 11358 RVA: 0x00021B40 File Offset: 0x0001FD40
		internal bool method_8(GClass1413 gclass1413_0)
		{
			return gclass1413_0.int_1 < GClass1519.int_4;
		}

		// Token: 0x06002C5F RID: 11359 RVA: 0x00021B4F File Offset: 0x0001FD4F
		internal bool method_9(GClass1413 gclass1413_0)
		{
			return gclass1413_0.int_0 > GClass1519.int_4;
		}

		// Token: 0x06002C60 RID: 11360 RVA: 0x00021A97 File Offset: 0x0001FC97
		internal bool method_10(GClass1413 gclass1413_0)
		{
			return gclass1413_0.int_0 <= GClass1519.int_4 && gclass1413_0.int_1 >= GClass1519.int_4;
		}

		// Token: 0x06002C61 RID: 11361 RVA: 0x00021A97 File Offset: 0x0001FC97
		internal bool method_11(GClass1413 gclass1413_0)
		{
			return gclass1413_0.int_0 <= GClass1519.int_4 && gclass1413_0.int_1 >= GClass1519.int_4;
		}

		// Token: 0x04002070 RID: 8304
		public static readonly GClass812.GClass801 Instance = new GClass812.GClass801();

		// Token: 0x04002071 RID: 8305
		public static Predicate<GClass1413> predicate;

		// Token: 0x04002072 RID: 8306
		public static Predicate<GClass1413> predicate2;

		// Token: 0x04002073 RID: 8307
		public static Predicate<GClass1413> predicate3;

		// Token: 0x04002074 RID: 8308
		public static Predicate<GClass1413> predicate4;

		// Token: 0x04002075 RID: 8309
		public static Predicate<GClass1413> predicate5;

		// Token: 0x04002076 RID: 8310
		public static Predicate<GClass1413> predicate6;

		// Token: 0x04002077 RID: 8311
		public static Predicate<GClass629> predicate7;

		// Token: 0x04002078 RID: 8312
		public static Predicate<GClass1413> predicate8;

		// Token: 0x04002079 RID: 8313
		public static Predicate<GClass1413> predicate9;

		// Token: 0x0400207A RID: 8314
		public static Predicate<GClass1413> predicate10;

		// Token: 0x0400207B RID: 8315
		public static Predicate<GClass1413> predicate11;

		// Token: 0x0400207C RID: 8316
		public static Predicate<GClass1413> predicate12;

		// Token: 0x0400207D RID: 8317
		public static Predicate<GClass1413> predicate13;

		// Token: 0x0400207E RID: 8318
		public static Predicate<GClass1413> predicate14;
	}

	// Token: 0x0200059C RID: 1436
	public sealed class GClass802
	{
		// Token: 0x06002C64 RID: 11364 RVA: 0x00021B6A File Offset: 0x0001FD6A
		internal bool method_0(GClass1413 gclass1413_1)
		{
			return gclass1413_1.int_0 == this.gclass1413_0.int_1;
		}

		// Token: 0x06002C65 RID: 11365 RVA: 0x00021B7F File Offset: 0x0001FD7F
		internal bool method_1(GClass1413 gclass1413_1)
		{
			return gclass1413_1.int_1 == this.gclass1413_0.int_0;
		}

		// Token: 0x0400207F RID: 8319
		public GClass1413 gclass1413_0;
	}

	// Token: 0x0200059D RID: 1437
	public sealed class GClass803
	{
		// Token: 0x06002C67 RID: 11367 RVA: 0x00021B94 File Offset: 0x0001FD94
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == this.genum201_0;
		}

		// Token: 0x04002080 RID: 8320
		public GEnum201 genum201_0;
	}
}
