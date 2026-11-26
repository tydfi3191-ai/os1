using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x020004C7 RID: 1223
[Attribute2]
public class GClass567 : GClass563
{
	// Token: 0x06002515 RID: 9493 RVA: 0x000CDA40 File Offset: 0x000CBC40
	protected virtual void PrepareBreakIndicators()
	{
		this.queue_0 = new Queue<int>();
		if (this.gclass722_0.ShouldShowBreakSections() && this.gclass635_0.list_0.Count > 0)
		{
			this.gclass1360_6 = new GClass1360(GClass1422.smethod_1("section-pass", (GEnum199)7, null), (GEnum196)10, GEnum275.Centre, (GEnum263)1, GStruct84.Zero, 1f, true, GStruct88.TransparentWhite, null);
			this.gclass1360_5 = new GClass1360(GClass1422.smethod_1("section-fail", (GEnum199)7, null), (GEnum196)10, GEnum275.Centre, (GEnum263)1, GStruct84.Zero, 1f, true, GStruct88.TransparentWhite, null);
			this.gclass1405_2.method_11(this.gclass1360_6);
			this.gclass1405_2.method_11(this.gclass1360_5);
		}
		foreach (GClass634 gclass in this.gclass635_0.list_0)
		{
			if (this.gclass722_0.ShouldShowBreakSections())
			{
				int num = Math.Min(2, this.gclass1095_0.int_0 / 200);
				int num2 = Math.Min(5, (gclass.GetDuration() + 200) / 200) + num;
				int int_ = gclass.int_0 - 200 * (num2 - num);
				this.method_45(num2, int_);
			}
			if (gclass.int_0 > GClass1519.int_4 && gclass.int_2 > this.gclass1095_0.list_3[0].int_0)
			{
				this.queue_0.Enqueue(this.gclass1095_0.list_3[this.gclass1095_0.method_56(gclass)].int_1);
			}
		}
		this.gclass1405_2.method_13<GClass1360>(this.list_0);
	}

	// Token: 0x06002516 RID: 9494 RVA: 0x000CDC04 File Offset: 0x000CBE04
	internal void method_0(bool bool_69)
	{
		if (this.bool_34 != bool_69)
		{
			this.bool_34 = bool_69;
			this.gclass1095_0.gclass1405_0.float_1 = (bool_69 ? 0.5f : 0f);
			this.gclass1095_0.gclass1405_0.float_2 = (bool_69 ? 0.65f : 0f);
			this.gclass1095_0.LoadComboColours(bool_69);
			GClass651.smethod_11(this.gclass1095_0);
			GClass1095.smethod_11();
			Class114 class114_ = this.gclass1095_0.class114_0;
			if (class114_ == null)
			{
				return;
			}
			class114_.Refresh();
		}
	}

	// Token: 0x06002517 RID: 9495 RVA: 0x000CDC90 File Offset: 0x000CBE90
	public void method_1()
	{
		if (this.gclass722_0.gclass729_0 != null && this.gclass722_0.gclass729_0.method_2() <= 0.0 && (GClass567.gclass934_0.gclass615_0 & GEnum148.NoFail) <= GEnum148.None && !GClass567.gclass934_0.bool_8 && (!GClass567.bool_10 || GClass1486.gclass1491_25.method_0()) && !GClass567.bool_11 && (!GClass1328.smethod_0() || GClass1328.bool_17) && !GClass1187.bool_15 && (GClass567.smethod_0() != GEnum149.Taiko || GClass1519.int_4 > this.gclass1095_0.list_3[0].int_1))
		{
			this.HandleFailure();
		}
	}

	// Token: 0x06002518 RID: 9496 RVA: 0x0001D44E File Offset: 0x0001B64E
	private bool method_2()
	{
		return this.queue_0.Count == 0 || GClass1519.int_4 <= this.queue_0.Peek() || this.gclass1051_0.int_6 < 8;
	}

	// Token: 0x06002519 RID: 9497 RVA: 0x000CDD44 File Offset: 0x000CBF44
	private void method_3()
	{
		if (GClass635.bool_1)
		{
			this.int_11 = GClass1519.int_4;
			if (GClass1187.bool_4)
			{
				int num = this.int_6;
				this.int_6 = num + 1;
				if (num > 1)
				{
					this.int_6 = 0;
					this.method_33(null);
				}
			}
			if (this.queue_0.Count > 0)
			{
				while (this.queue_0.Peek() < GClass1519.int_4)
				{
					this.queue_0.Dequeue();
					if (this.queue_0.Count == 0)
					{
						break;
					}
				}
			}
		}
		if (this.int_11 >= 0 && this.gclass1095_0.list_4.FindIndex((GClass1056 gclass1056_2) => gclass1056_2.int_0 <= GClass1519.int_4 && gclass1056_2.int_0 >= this.int_11) >= 0)
		{
			this.int_11 = -1;
		}
	}

	// Token: 0x0600251A RID: 9498 RVA: 0x000CDE00 File Offset: 0x000CC000
	private void method_4()
	{
		if (GClass1519.float_1 <= 101f)
		{
			if (GClass1187.genum102_0 == (GEnum102)2)
			{
				this.EnterFailurePause();
			}
			return;
		}
		if (!GClass1187.bool_4)
		{
			return;
		}
		GClass1627.BASS_ChannelSetAttribute(GClass1519.gclass1531_0.method_0(), (GEnum280)1, GClass1519.float_1 * GClass1519.gclass1531_0.GetPitchFactor());
		if (this.gclass1095_0.gclass1405_0.float_0 > 0f)
		{
			this.gclass1095_0.gclass1405_0.float_0 = Math.Max(0f, this.gclass1095_0.gclass1405_0.float_0 - 0.007f);
		}
		this.gclass722_0.SetPlayfieldOpacity(this.gclass1095_0.gclass1405_0.float_0);
		foreach (GClass1056 gclass in this.gclass1095_0.list_4)
		{
			foreach (GClass1360 gclass2 in gclass.list_1)
			{
				gclass2.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.genum201_0 == GEnum201.Movement);
				gclass2.bool_0 = true;
				gclass2.gstruct84_1 = new GStruct84(gclass2.gstruct84_1.X, (gclass2.gstruct84_1.Y < 0f) ? (gclass2.gstruct84_1.Y * 0.6f) : (gclass2.gstruct84_1.Y * 1.01f));
				if (gclass2.float_1 == 0f)
				{
					gclass2.float_1 += GClass1545.smethod_6(-0.02f, 0.02f);
				}
				else if (gclass2.float_1 > 0f)
				{
					gclass2.float_1 += 0.01f;
				}
				else
				{
					gclass2.float_1 -= 0.01f;
				}
			}
		}
		GClass1519.float_1 -= 300f;
	}

	// Token: 0x0600251B RID: 9499 RVA: 0x000CE048 File Offset: 0x000CC248
	protected internal void method_5()
	{
		if (!this.bool_20 && !this.bool_24 && !GClass567.bool_8 && !this.IsPracticeLooping && ((GClass1519.int_4 > 0 && GClass1519.genum277_0 == (GEnum277)0 && !this.bool_67 && !this.bool_52) || GClass1519.int_4 > (this.PracticeObjectsEnd ?? this.int_17) + 200))
		{
			GClass567.gclass934_0.list_4.Add(this.gclass722_0.IsSectionPassing());
			this.method_10(GClass567.gclass934_0.list_4.FindAll(new Predicate<bool>(GClass567.GClass702.Instance.method_13)).Count > GClass567.gclass934_0.list_4.FindAll((bool bool_0) => !bool_0).Count);
			if (GClass1328.smethod_0() || GClass1187.bool_15 || GClass567.gclass934_0.bool_8 || !this.ValidateCompletionObjectCounts() || this.gclass722_0.AreAllObjectsJudged())
			{
				this.CompleteGameplay();
				return;
			}
			GClass567.gclass934_0.method_17();
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.Player_ErrorDuringScoreCalculation));
			this.CompleteGameplay();
		}
	}

	// Token: 0x0600251C RID: 9500 RVA: 0x0001D481 File Offset: 0x0001B681
	protected virtual void CompleteGameplay()
	{
		this.gclass1405_2.method_19<GClass1360>(this.list_0);
		this.gclass722_0.FinalizeScore();
	}

	// Token: 0x0600251D RID: 9501 RVA: 0x00009E06 File Offset: 0x00008006
	protected virtual bool ValidateCompletionObjectCounts()
	{
		return true;
	}

	// Token: 0x0600251E RID: 9502 RVA: 0x000CE1A0 File Offset: 0x000CC3A0
	private void method_6()
	{
		if (!this.bool_9 && this.gclass722_0.ShouldShowBreakSections())
		{
			GClass567.gclass934_0.list_4.Add(GClass567.bool_5);
			int duration = GClass635.gclass634_0.GetDuration();
			int num = (duration / 2 > 2880) ? (GClass635.gclass634_0.int_2 + duration / 2) : (GClass635.gclass634_0.int_0 - 2880);
			if (GClass567.bool_5)
			{
				GClass1519.gclass1550_0.method_1(new GClass1537(num + 20, GClass1519.smethod_47("sectionpass", false, true, (GEnum199)7), 100, false));
				this.gclass1360_6.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num + 20, num + 20, (GEnum264)0));
				this.gclass1360_6.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num + 100, num + 100, (GEnum264)0));
				this.gclass1360_6.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num + 160, num + 160, (GEnum264)0));
				this.gclass1360_6.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num + 230, num + 230, (GEnum264)0));
				this.gclass1360_6.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num + 280, num + 280, (GEnum264)0));
				this.gclass1360_6.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num + 1280, num + 1480, (GEnum264)0));
				return;
			}
			GClass1519.gclass1550_0.method_1(new GClass1537(num + 130, GClass1519.smethod_47("sectionfail", false, true, (GEnum199)7), 100, false));
			this.gclass1360_5.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num + 130, num + 130, (GEnum264)0));
			this.gclass1360_5.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num + 230, num + 230, (GEnum264)0));
			this.gclass1360_5.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num + 280, num + 280, (GEnum264)0));
			this.gclass1360_5.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num + 1280, num + 1480, (GEnum264)0));
		}
	}

	// Token: 0x0600251F RID: 9503 RVA: 0x000CE430 File Offset: 0x000CC630
	private void method_7()
	{
		if (this.bool_9)
		{
			return;
		}
		if ((GClass942.genum148_0 & GEnum148.Cinema) > GEnum148.None)
		{
			return;
		}
		this.GetCurrentScore().bool_1 = true;
		GEnum146 genum = this.GetCurrentScore().CalculateGrade();
		this.GetCurrentScore().bool_1 = false;
		if (genum < GEnum146.F)
		{
			GStruct84 gstruct84_ = (GClass1486.gclass1494_0 != GEnum198.Pie) ? this.gclass722_0.gclass742_0.gstruct84_0 : (this.gclass1378_0.gstruct84_0 + new GStruct84(28f, 0f));
			GClass1360 gclass = new GClass1360(GClass1422.smethod_1("ranking-" + genum.ToString() + "-small", (GEnum199)7, null), (GEnum196)8, GEnum275.Centre, (GEnum263)1, gstruct84_, 0.9f, false, GStruct88.TransparentWhite, null);
			if (this.gclass1491_0.method_0())
			{
				gclass.object_0 = "rankletter";
				gclass.float_2 = 0.5f;
				gclass.bool_7 = true;
				gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4 + 400, GClass1519.int_4 + 1600, (GEnum264)1));
				gclass.list_0.Add(new GClass1413(GEnum201.Scale, 0.8f, 1.3f, GClass1519.int_4 + 400, GClass1519.int_4 + 1600, (GEnum264)1));
				this.gclass1405_3.method_11(gclass);
				gclass = new GClass1360(GClass1422.smethod_1("ranking-" + genum.ToString() + "-small", (GEnum199)7, null), (GEnum196)8, GEnum275.Centre, (GEnum263)1, gstruct84_, 0.9f, false, GStruct88.TransparentWhite, null);
				gclass.object_0 = "rankletter";
				gclass.float_2 = 0.8f;
			}
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1519.int_4 + 400, GClass1519.int_4 + 700, (GEnum264)1));
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass635.gclass634_0.int_0 - 1000, GClass635.gclass634_0.int_0 - 700, (GEnum264)2));
			this.gclass1405_8.method_11(gclass);
		}
	}

	// Token: 0x06002520 RID: 9504 RVA: 0x0001D49F File Offset: 0x0001B69F
	internal virtual void HandleFailure()
	{
		this.gclass722_0.HandleFailure(false);
	}

	// Token: 0x06002521 RID: 9505 RVA: 0x0001D4AE File Offset: 0x0001B6AE
	protected virtual void EnterFailurePause()
	{
		this.RequestPauseToggle();
	}

	// Token: 0x06002522 RID: 9506 RVA: 0x0001D4B6 File Offset: 0x0001B6B6
	internal void method_8(GEnum162 genum162_0)
	{
		this.method_10((genum162_0 & (GEnum162)4) > (GEnum162)0);
	}

	// Token: 0x06002523 RID: 9507 RVA: 0x0001D4C4 File Offset: 0x0001B6C4
	internal void method_9()
	{
		this.method_10(this.gclass722_0.IsSectionPassing());
	}

	// Token: 0x06002524 RID: 9508 RVA: 0x000CE66C File Offset: 0x000CC86C
	internal void method_10(bool bool_69)
	{
		if (!this.bool_9 && bool_69 != GClass567.bool_5)
		{
			this.gclass722_0.OnSectionPassStateChanged(bool_69);
			GClass567.bool_5 = bool_69;
			if (GClass567.genum149_0 != GEnum149.Taiko && this.gclass635_0.bool_12 && !this.gclass1051_0.bool_25)
			{
				this.gclass635_0.method_13(0.2f);
			}
		}
	}

	// Token: 0x06002525 RID: 9509 RVA: 0x000CE6D0 File Offset: 0x000CC8D0
	internal void method_11()
	{
		if (GClass1187.bool_15)
		{
			GClass1328.smethod_1(false);
			GClass1187.SetMode(GEnum113.Edit, false);
			return;
		}
		if (GClass567.gclass934_0.CalculateGrade() == GEnum146.F)
		{
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.Player_ErrorDuringScoreCalculation));
			GClass1187.SetMode(GEnum113.SelectPlay, false);
			return;
		}
		this.ShowResultsScreen(false);
	}

	// Token: 0x06002526 RID: 9510 RVA: 0x0001D4D7 File Offset: 0x0001B6D7
	internal virtual void ShowResultsScreen(bool bool_69)
	{
		GClass1187.SetMode(GEnum113.Rank, false);
	}

	// Token: 0x06002527 RID: 9511 RVA: 0x000CE720 File Offset: 0x000CC920
	private int method_12()
	{
		return (int)(GClass567.gclass934_0.ushort_1 + GClass567.gclass934_0.ushort_0 + GClass567.gclass934_0.ushort_2 + GClass567.gclass934_0.ushort_3 + GClass567.gclass934_0.ushort_4 + GClass567.gclass934_0.ushort_5);
	}

	// Token: 0x06002528 RID: 9512 RVA: 0x000CE770 File Offset: 0x000CC970
	internal GClass567() : base(GClass1187.gclass1187_0)
	{
		GClass567.gclass567_0 = this;
	}

	// Token: 0x06002529 RID: 9513 RVA: 0x0001D4E0 File Offset: 0x0001B6E0
	internal static GEnum149 smethod_0()
	{
		return GClass567.genum149_0;
	}

	// Token: 0x0600252A RID: 9514 RVA: 0x000CE820 File Offset: 0x000CCA20
	internal static void smethod_1(GEnum149 genum149_2)
	{
		if (genum149_2 == GClass567.genum149_0)
		{
			return;
		}
		GClass567.genum149_0 = genum149_2;
		if (GClass1507.list_0 != null)
		{
			GClass1507.list_0.ForEach(delegate(GClass1051 gclass1051_0)
			{
				gclass1051_0.list_1.Clear();
				gclass1051_0.gclass934_0 = null;
			});
		}
	}

	// Token: 0x0600252B RID: 9515 RVA: 0x000CE86C File Offset: 0x000CCA6C
	internal static bool smethod_2()
	{
		return ((GClass942.genum148_0 & GEnum148.Target) > GEnum148.None && !GClass1328.smethod_0()) || (GClass1328.gclass934_0 != null && (GClass1328.gclass934_0.gclass615_0 & GEnum148.Target) > GEnum148.None);
	}

	// Token: 0x0600252C RID: 9516 RVA: 0x000CE8B4 File Offset: 0x000CCAB4
	internal static void smethod_3(bool bool_69)
	{
		GClass567.GClass703 gclass = new GClass567.GClass703();
		gclass.bool_0 = bool_69;
		if ((GClass1187.genum113_1 != GEnum113.Play || GClass1328.smethod_0()) && GClass1187.genum102_0 == (GEnum102)2)
		{
			gclass.gclass1051_0 = null;
			int num = (GClass1507.list_0.Count > 0) ? 100 : 0;
			while (--num > 0 && (gclass.gclass1051_0 == null || gclass.gclass1051_0.method_37() != GClass567.smethod_0() || !gclass.gclass1051_0.bool_4 || gclass.gclass1051_0.int_17 <= 0))
			{
				gclass.gclass1051_0 = GClass1507.list_0[GClass1545.smethod_1(0, GClass1507.list_0.Count)];
			}
			if (gclass.gclass1051_0 == null)
			{
				GClass1187.SetMode(GEnum113.Menu, false);
				GClass1233.smethod_3("Failed to find a map to preview with! Please download more beatmaps!");
				return;
			}
			GClass1187.smethod_54(new GDelegate130(gclass.method_0));
			GClass1187.SetMode(GEnum113.Play, true);
		}
	}

	// Token: 0x0600252D RID: 9517 RVA: 0x000CE998 File Offset: 0x000CCB98
	public override void Initialize()
	{
		this.gclass1051_0 = GClass1507.smethod_4();
		GClass1187.gclass1187_0.method_4(new EventHandler(this.method_57));
		GClass1187.gclass1187_0.method_6(new EventHandler(this.method_57));
		this.bool_30 = !GClass1328.smethod_0();
		if (GClass1328.smethod_0())
		{
			GClass567.smethod_1((GClass1328.gclass934_0 != null) ? GClass1328.gclass934_0.genum149_0 : GEnum149.Osu);
		}
		if (!GClass1328.smethod_0() && (GClass942.genum148_0 & GEnum148.Autoplay) <= GEnum148.None)
		{
			GClass567.int_4 = GClass1187.int_2;
		}
		this.genum149_1 = GClass567.smethod_0();
		if (this.gclass1051_0.method_2() != GEnum149.Osu)
		{
			GClass567.smethod_1(this.gclass1051_0.method_2());
			GClass1187.gclass1387_0.method_11(1f, true);
		}
		if ((GClass942.genum148_0 & GEnum148.Cinema) > GEnum148.None)
		{
			if (GClass1328.smethod_0())
			{
				GClass942.genum148_0 &= ~(GEnum148.Autoplay | GEnum148.Cinema);
			}
			else
			{
				if (this.gclass1051_0.method_2() == GEnum149.Osu)
				{
					GClass567.smethod_1(GEnum149.Osu);
				}
				GClass635.int_2 = 0;
				GClass635.smethod_1(true);
				GClass635.smethod_3(true);
				GClass651.bool_0 = false;
				GClass1519.bool_1 = false;
			}
		}
		else if (Class37.IsPending)
		{
			GClass1051 gclass = GClass1507.smethod_4();
			object obj = gclass != null && gclass.bool_27;
			GClass635.int_2 = 70;
			GClass635.smethod_1(false);
			GClass635.smethod_3(false);
			object obj2 = obj;
			GClass651.bool_0 = ((obj2 != null) ? gclass.bool_24 : GClass1486.gclass1491_78);
			GClass1519.bool_1 = ((obj2 != null) ? gclass.bool_23 : GClass1486.gclass1491_77);
		}
		else if (!GClass1187.bool_15)
		{
			this.gclass532_0 = new GClass532(GClass1187.gclass1187_0);
		}
		this.method_47(null);
		if (!GClass567.bool_28 && GClass1486.gclass1491_88)
		{
			GClass567.bool_28 = true;
			GClass1233.smethod_4(string.Format(GClass1311.smethod_0(GEnum116.InputManager_MouseButtonsDisabledWarning), GClass1338.smethod_7(GEnum189.DisableMouseButtons)), GStruct88.Beige, 10000, null);
		}
		if (GClass1519.gclass1493_2 == 0 || GClass1519.gclass1493_3 == 0)
		{
			GClass1233.smethod_4(GClass1311.smethod_0(GEnum116.Player_MusicVolumeWarning), GStruct88.Red, 5000, new GDelegate130(GClass567.GClass702.Instance.method_0));
		}
		GClass942.smethod_6(GEnum148.None);
		if ((GClass942.genum148_0 & GEnum148.Flashlight) > GEnum148.None && GClass1486.gclass1491_153 != null)
		{
			GClass1486.gclass1491_153.method_1(false);
		}
		this.bool_43 = false;
		GClass567.bool_10 = ((GClass942.genum148_0 & GEnum148.Relax) > GEnum148.None && !GClass1328.smethod_0());
		GClass567.bool_11 = ((GClass942.genum148_0 & GEnum148.Relax2) > GEnum148.None && !GClass1328.smethod_0());
		this.gclass1491_0 = ((GClass567.bool_10 || GClass567.bool_11) ? GClass1486.gclass1491_126 : GClass1486.gclass1491_125);
		if (!GClass567.bool_29 && !this.gclass1491_0 && !GClass567.bool_10 && !GClass567.bool_11)
		{
			GClass567.bool_29 = true;
			GClass1233.smethod_4(string.Format(GClass1311.smethod_0(GEnum116.Player_InterfaceDisabledWarning), "Shift + " + GClass1338.smethod_7(GEnum189.ToggleScoreboard).ToString()), GStruct88.Beige, 10000, null);
		}
		if (!GClass1328.bool_16)
		{
			int num = (!GClass1187.bool_15 && (GClass942.genum148_0 & GEnum148.Autoplay) > GEnum148.None && GClass1187.genum113_2 == GEnum113.Play && !GClass567.bool_21) ? 1 : 0;
			bool flag;
			if ((flag = ((byte)num > 0)) || (!GClass1328.smethod_0() && (GClass1187.bool_15 || (GClass942.genum148_0 & GEnum148.Autoplay) > GEnum148.None || GClass567.bool_11)))
			{
				this.bool_43 = true;
				if (!GClass1187.bool_15 && !GClass567.bool_11)
				{
					GClass1328.smethod_1(true);
				}
				if (flag)
				{
					GClass1328.int_2 = GClass1519.int_4;
				}
				GClass1328.gclass934_0 = GClass941.Create(GClass567.genum149_0, "osu!", this.gclass1051_0, false);
				GClass1328.gclass934_0.gclass615_0 = GClass942.genum148_0;
				GClass1328.gclass934_0.gclass1118_0 = GClass1117.smethod_2(GClass567.genum149_0);
				GClass1328.gclass934_0.gclass1123_0 = GClass1124.smethod_15(GClass942.genum148_0);
				GClass1328.gclass934_0.bool_6 = GClass1120.smethod_2(GClass567.genum149_0);
				GClass1328.gclass934_0.gclass1116_0 = GClass1116.smethod_12(GClass567.genum149_0, GClass942.genum148_0);
			}
		}
		this.gclass1405_2 = new GClass1405(true)
		{
			bool_4 = true
		};
		this.gclass1405_4 = new GClass1405(true)
		{
			bool_4 = true,
			float_0 = 0f
		};
		this.gclass1405_7 = new GClass1405
		{
			bool_4 = true,
			float_0 = 0f,
			bool_9 = true
		};
		this.gclass1405_8 = new GClass1405(true)
		{
			bool_4 = true,
			float_0 = 0f,
			bool_9 = true
		};
		Class49.float_3 = 0f;
		Class49.float_4 = 0f;
		this.gclass1405_5 = new GClass1405(true)
		{
			float_0 = 0f
		};
		this.gclass1405_6 = new GClass1405(true);
		this.gclass1405_9 = new GClass1405(true)
		{
			bool_4 = true,
			bool_1 = false
		};
		this.gclass1405_10 = new GClass1405(true)
		{
			bool_4 = true
		};
		this.gclass1405_3 = new GClass1405(true)
		{
			bool_4 = true
		};
		GClass567.bool_6 = false;
		GClass567.bool_0 = false;
		GClass567.bool_8 = false;
		GClass567.bool_2 = false;
		GClass567.bool_3 = false;
		GClass567.bool_1 = false;
		GClass567.bool_18 = true;
		GClass567.bool_23 = false;
		GClass567.bool_40 = false;
		GClass567.bool_19 = false;
		GClass567.bool_33 = false;
		GClass567.bool_36 = false;
		this.bool_27 = false;
		if (GClass567.bool_45 && this.gclass532_0 != null)
		{
			this.gclass532_0.bool_5 = true;
		}
		GClass567.bool_45 = false;
		this.bool_9 = (this.gclass1051_0.string_3 == "osu! tutorial");
		GClass567.int_0 = 0;
		if (GClass1187.genum113_2 != GEnum113.Play)
		{
			GClass567.int_1 = 0;
		}
		if (GClass567.gclass1405_1 == null)
		{
			GClass567.gclass1405_1 = new GClass1405(true);
		}
		this.gclass1360_7 = GClass757.smethod_0(GClass651.smethod_25());
		this.gclass1360_7.float_3 = 0f;
		GClass1413 item = new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.smethod_28(this.gclass1360_7.genum263_0) - (int)GClass1187.double_8 + 1000, GClass1187.smethod_28(this.gclass1360_7.genum263_0) + 1400, (GEnum264)0);
		this.gclass1360_7.list_0.Add(item);
		GClass567.gclass1405_1.method_11(this.gclass1360_7);
		this.bool_31 = (!GClass567.bool_21 && !GClass1328.smethod_0() && !GClass1187.bool_15);
		if (!GClass567.bool_21)
		{
			GClass567.smethod_17();
		}
		this.bool_44 = (GClass1187.genum113_2 == GEnum113.Play);
		if (this.bool_31 && this.gclass532_0 != null && this.gclass532_0.method_2())
		{
			this.gclass532_0.method_21(!GClass1328.smethod_0(), this.bool_44);
		}
		this.gclass734_0 = new GClass734(delegate()
		{
			int num2 = GClass1187.int_2;
			switch (GClass567.smethod_0())
			{
			case GEnum149.Osu:
				if (GClass567.smethod_2())
				{
					this.gclass722_0 = new GClass725(this);
				}
				else
				{
					this.gclass722_0 = new GClass724(this);
				}
				break;
			case GEnum149.Taiko:
				this.gclass722_0 = new GClass723(this);
				break;
			case GEnum149.CatchTheBeat:
				this.gclass722_0 = new GClass727(this);
				break;
			case GEnum149.OsuMania:
				this.gclass722_0 = new GClass726(this);
				break;
			}
			GEnum149 genum = this.gclass1051_0.method_2();
			bool flag2 = this.gclass1051_0.bool_8;
			this.gclass1051_0.method_63();
			bool flag3 = flag2 && genum != this.gclass1051_0.method_2();
			GEnum149 genum2 = GClass567.smethod_0();
			if ((genum2 == GEnum149.Osu || genum2 == GEnum149.CatchTheBeat) && GClass1507.smethod_4().int_12 >= 7000 && (GClass942.genum148_0 & GEnum148.ScoreV2) <= GEnum148.None)
			{
				GClass942.genum148_0 |= GEnum148.ScoreV2;
			}
			this.method_127(this.gclass1051_0, true);
			this.gclass1095_0 = this.gclass722_0.gclass1095_0;
			this.method_48();
			if (!GClass1328.smethod_0())
			{
				this.gclass1051_0.dateTime_0 = DateTime.UtcNow;
				if (GClass1187.gclass736_0 != null)
				{
					GClass1187.gclass736_0.method_3();
				}
			}
			else
			{
				this.bool_27 = true;
			}
			this.gclass722_0.ApplyBeatmapSkinPreference();
			bool flag4 = false;
			try
			{
				this.method_50();
			}
			catch (GException25)
			{
				flag4 = true;
			}
			this.gclass1095_0.gclass1118_0 = GClass567.gclass934_0.gclass1118_0;
			this.gclass1095_0.gclass1123_0 = GClass567.gclass934_0.gclass1123_0;
			this.gclass1095_0.gclass1116_0 = GClass567.gclass934_0.gclass1116_0;
			this.gclass1095_0.method_4(this.gclass1051_0, GClass567.gclass934_0.gclass615_0);
			this.gclass1095_0.method_33(false, false);
			if (this.gclass1095_0.int_18 == 0 || (GClass1519.smethod_80() != null && GClass1519.smethod_80().Count == 0))
			{
				base.Initialize();
				this.ReturnToSongSelect();
				GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.Player_CantLoadBeatmap));
				return;
			}
			foreach (GClass1056 gclass2 in this.gclass1095_0.list_3)
			{
				if (gclass2.int_1 > this.int_17)
				{
					this.int_17 = gclass2.int_1;
				}
				if (gclass2.int_0 < this.int_18)
				{
					this.int_18 = gclass2.int_0;
				}
			}
			this.gclass635_0 = this.gclass1095_0.gclass635_0;
			this.method_53();
			if (GClass1328.smethod_0())
			{
				this.PrepareReplayPlayback();
			}
			this.gclass722_0.Initialize();
			if (!GClass1328.smethod_0())
			{
				this.PrepareReplayPlayback();
			}
			if (GClass1187.gclass736_0 != null)
			{
				this.gclass722_0.gclass717_0.method_2(new GDelegate130(this.method_131));
			}
			this.gclass722_0.SetPlayfieldOpacity(0f);
			this.method_127(this.gclass1051_0, false);
			this.gclass1095_0.method_24(true);
			GClass513.smethod_4(this.gclass1095_0);
			Class58.smethod_2(GClass567.gclass934_0, GClass1507.smethod_4());
			if (GClass1519.gclass1531_0 == null || GClass1519.gclass1531_0.IsDirectStream() || flag4)
			{
				this.ReturnToSongSelect();
				GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.Player_CantLoadAudio));
				return;
			}
			this.PrepareGameplayEffects();
			if (!this.bool_43 && GClass1328.smethod_0() && !GClass1328.bool_16 && GClass1328.gclass934_0.list_1.Count == 0)
			{
				GClass1187.SetMode(GEnum113.SelectPlay, false);
				GClass1328.smethod_1(false);
				GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.Player_CantLoadReplay));
				return;
			}
			if (this.bool_43)
			{
				this.gclass722_0.GenerateAutoplayReplay();
				if (GClass567.bool_11 && !GClass1328.smethod_0())
				{
					GClass567.gclass934_0.list_1 = new List<GClass1183>();
					GClass567.gclass934_0.string_1 = GClass1486.gclass1494_23;
				}
				else
				{
					GClass1328.gclass934_0 = GClass567.gclass934_0;
				}
			}
			GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_14), false);
			this.method_44();
			this.method_46();
			this.method_58();
			this.CreateSpectatorList();
			this.bool_25 = this.method_129();
			this.LoadScoreboard();
			this.PrepareBreakIndicators();
			if (GClass1486.gclass1491_79 || GClass1328.smethod_0())
			{
				genum2 = GClass567.smethod_0();
				if (genum2 == GEnum149.Osu || genum2 == GEnum149.CatchTheBeat)
				{
					this.gclass576_0 = new GClass576();
					Class45.smethod_13("keys", "Key overlay", Enum4.CentreRight, this.gclass576_0.Layer, new GStruct84(Class49.WindowWidth, 200f));
				}
			}
			this.method_51();
			this.method_25();
			if (this.gclass532_0 != null)
			{
				this.gclass532_0.method_4();
			}
			if (this.bool_31 && !this.bool_44 && Thread.CurrentThread != GClass1187.thread_0)
			{
				int int_ = ((this.gclass1051_0.genum215_0 == (GEnum215)6) ? 5000 : 1000) - (GClass1187.int_2 - num2);
				this.method_49(int_);
			}
			GClass567.bool_21 = false;
			if (flag3)
			{
				GClass934 gclass3 = GClass567.gclass934_0;
				if (gclass3 == null)
				{
					return;
				}
				gclass3.method_17();
			}
		}, new GDelegate69(this.HandleBeatmapLoadCompleted));
		GClass1187.gclass584_0.bool_0 = false;
		base.Initialize();
	}

	// Token: 0x0600252E RID: 9518 RVA: 0x000CF098 File Offset: 0x000CD298
	protected override void Dispose(bool bool_69)
	{
		GClass734 gclass = this.gclass734_0;
		if (gclass != null)
		{
			gclass.Dispose();
		}
		this.method_78();
		GClass1531 gclass2 = GClass1519.gclass1531_0;
		if (gclass2 != null)
		{
			gclass2.SetPitchShift(0f);
		}
		GClass942.nullable_0 = null;
		GClass567.bool_65 = false;
		GClass567.bool_66 = false;
		if (this.bool_43 && GClass1187.genum113_0 != GEnum113.Play)
		{
			GClass942.genum148_0 &= ~(GEnum148.Autoplay | GEnum148.Cinema);
		}
		if (this.gclass1531_0 != null && this.gclass1531_0 != GClass1519.gclass1531_0 && this.gclass1531_0.IsDirectStream())
		{
			this.gclass1531_0.Dispose();
		}
		GClass567.smethod_7(false);
		GClass1519.smethod_24(this.gclass1538_0);
		GClass1538 gclass3 = this.gclass1538_0;
		if (gclass3 != null)
		{
			gclass3.Dispose();
		}
		GClass1187.gclass1187_0.method_5(new EventHandler(this.method_57));
		GClass1187.gclass1187_0.method_7(new EventHandler(this.method_57));
		this.genum99_0 = (GEnum99)6;
		GClass567.bool_10 = false;
		GClass567.bool_11 = false;
		GClass567.bool_23 = false;
		GClass567.bool_6 = false;
		GClass567.gclass934_0 = this.GetCurrentScore();
		GClass567.gclass567_0 = null;
		GClass567.gclass1367_0 = null;
		this.method_128();
		GClass1519.smethod_97();
		GClass1519.smethod_7();
		this.method_27();
		if (!GClass1519.bool_4)
		{
			GClass1519.smethod_38(100.0);
			GClass1627.BASS_ChannelSetAttribute(GClass1519.gclass1531_0.method_0(), (GEnum280)1, GClass1519.float_1);
		}
		if (this.gclass1095_0 != null)
		{
			this.gclass1095_0.Dispose();
		}
		if (this.gclass1405_2 != null)
		{
			this.gclass1405_2.Dispose();
		}
		if (this.gclass1405_4 != null)
		{
			this.gclass1405_4.Dispose();
		}
		if (this.gclass1405_3 != null)
		{
			this.gclass1405_3.Dispose();
		}
		if (this.gclass1405_7 != null)
		{
			this.gclass1405_7.Dispose();
		}
		if (this.gclass1405_8 != null)
		{
			this.gclass1405_8.Dispose();
		}
		if (this.gclass1405_5 != null)
		{
			this.gclass1405_5.Dispose();
		}
		if (this.gclass1405_6 != null)
		{
			this.gclass1405_6.Dispose();
		}
		if (this.gclass1405_9 != null)
		{
			this.gclass1405_9.Dispose();
		}
		if (this.gclass1405_10 != null)
		{
			this.gclass1405_10.Dispose();
		}
		if (GClass567.gclass1405_1 != null)
		{
			GClass567.gclass1405_1.list_2.ForEach(delegate(GClass1357 gclass1357_0)
			{
				GClass1360 gclass4 = gclass1357_0 as GClass1360;
				if (gclass4 != null && gclass4.GetTexture() != null)
				{
					gclass4.GetTexture().bool_2 = true;
				}
			});
			GClass567.gclass1405_1.Dispose();
			GClass567.gclass1405_1 = null;
		}
		if (this.gclass1378_0 != null)
		{
			this.gclass1378_0.Dispose();
		}
		if (this.gclass532_0 != null)
		{
			this.gclass532_0.Dispose();
		}
		if (this.gclass576_0 != null)
		{
			this.gclass576_0.Dispose();
		}
		if (GClass567.gclass715_0 != null)
		{
			GClass567.gclass715_0.Dispose();
			GClass567.gclass715_0 = null;
		}
		if (this.bool_30)
		{
			GClass567.int_3++;
			if (GClass567.bool_21)
			{
				GClass567.int_2++;
			}
			else
			{
				GClass567.int_2 = 0;
			}
		}
		if (this.gclass722_0 != null)
		{
			this.gclass722_0.Dispose();
		}
		GClass1328.int_1 = 0;
		GClass567.smethod_1(this.genum149_1);
		base.Dispose(bool_69);
		if (GClass1187.bool_6)
		{
			GClass1187.gclass1367_0.float_3 = 1f;
		}
	}

	// Token: 0x0600252F RID: 9519 RVA: 0x000CF3C0 File Offset: 0x000CD5C0
	public override void Update()
	{
		this.method_18();
		if (this.method_54())
		{
			return;
		}
		this.method_63();
		if (this.gclass576_0 != null)
		{
			this.gclass576_0.Update();
		}
		float num = this.gclass1491_0.method_0() > false;
		float num2 = (!this.gclass734_0.bool_1) ? 0f : ((GClass1519.int_4 >= -1000 || this.int_15 <= 6000) ? ((!this.bool_20) ? 1f : 0f) : 0f);
		if (GClass1187.bool_6)
		{
			GClass1187.gclass1367_0.float_3 = Math.Min(1f, 1f - this.gclass1405_7.float_1);
		}
		if ((GClass567.bool_6 || GClass567.bool_23) && this.list_1 != null && GClass1519.int_4 < this.int_15)
		{
			this.gclass1362_0.float_3 = (1f - this.list_1[0].float_3) * 0.6f;
		}
		if (this.gclass1405_4.float_0 != num2)
		{
			this.gclass1405_4.float_0 = GClass1614.smethod_18(this.gclass1405_4.float_0 + ((num2 < this.gclass1405_4.float_0) ? -0.07f : 0.07f) * (float)GClass1187.double_0, 0f, 1f);
			if (this.gclass1095_0 != null)
			{
				this.gclass1095_0.gclass1405_0.float_0 = this.gclass1405_4.float_0;
			}
			if (this.gclass722_0 != null)
			{
				this.gclass722_0.SetPlayfieldOpacity(this.gclass1405_4.float_0);
			}
		}
		if (this.gclass1405_7.float_0 != num && !this.bool_20)
		{
			this.gclass1405_8.float_0 = (this.gclass1405_7.float_0 = GClass1614.smethod_18(this.gclass1405_7.float_0 + ((num < this.gclass1405_7.float_0) ? -0.07f : 0.07f) * (float)GClass1187.double_0, 0f, 1f));
		}
		else if (this.bool_20)
		{
			this.gclass1405_8.float_0 = (this.gclass1405_7.float_0 = this.gclass1405_4.float_0 * num);
		}
		float num3 = this.bool_20 ? this.gclass1405_4.float_0 : 1f;
		if (Class49.float_4 != num3)
		{
			Class49.float_4 = (this.bool_20 ? num3 : GClass1614.smethod_18(Class49.float_4 + ((num3 < Class49.float_4) ? -0.07f : 0.07f) * (float)GClass1187.double_0, 0f, 1f));
		}
		Class49.float_3 = this.gclass1405_7.float_0;
		if (this.genum99_0 == (GEnum99)0 || GClass1187.genum102_0 == (GEnum102)0)
		{
			this.method_67();
			return;
		}
		if (this.genum99_0 == (GEnum99)1 && GClass1519.int_4 >= this.int_15)
		{
			this.method_42();
			this.genum99_0 = (GEnum99)2;
		}
		if (GClass567.int_1 > 0 && !GClass567.bool_6 && !GClass567.bool_23)
		{
			this.TrySkip();
		}
		this.method_60();
		if (GClass567.bool_6)
		{
			float num4 = (GClass1187.gclass1187_0.method_1() ? 0.05f : -0.05f) * (float)GClass1187.double_0;
			if (this.gclass1538_0 != null)
			{
				this.gclass1538_0.method_1(GClass1614.smethod_18(this.gclass1538_0.method_0() + num4, 0f, 1f));
			}
		}
		if (GClass1519.int_4 >= this.int_15 && GClass1519.genum277_0 == (GEnum277)1)
		{
			if (!this.bool_20)
			{
				if (this.gclass1362_0.bool_3 && this.gclass1362_0.int_0 != -1)
				{
					this.gclass1362_0.int_0 = -1;
					this.HideSkipButton();
				}
			}
			else if (!this.gclass1362_0.bool_3 && this.gclass1362_0.list_0.Count == 0 && this.gclass635_0.int_0 - GClass1519.int_4 > 3000)
			{
				GClass567.bool_40 = true;
				this.gclass1362_0.bool_1 = true;
				this.gclass1362_0.list_0.Clear();
				this.gclass1362_0.FadeIn(300, (GEnum264)0, 0);
			}
		}
		if (this.gclass532_0 != null)
		{
			this.gclass532_0.Update();
			this.gclass1405_9.bool_6 = !this.gclass532_0.bool_0;
			if (this.gclass1362_0.int_0 != -1)
			{
				this.gclass1362_0.bool_1 = (!this.gclass532_0.bool_0 && !GClass567.bool_6);
			}
		}
		this.gclass635_0.method_11();
		if (!GClass1187.gclass1187_0.method_1() && GClass567.bool_7 && !GClass567.bool_6)
		{
			this.method_57(this, null);
		}
		if ((GClass942.genum148_0 & GEnum148.Cinema) <= GEnum148.None && GClass1187.genum102_0 == (GEnum102)2)
		{
			if ((GClass1595.bool_0 && GClass1595.smethod_9(GEnum104.R)) || GClass1595.smethod_9(GClass1338.smethod_7(GEnum189.QuickRetry)))
			{
				if (GClass1187.double_7 <= 0.0)
				{
					GClass1187.gclass1405_4.method_14(true);
					GClass1187.gclass1360_0.method_8(false);
					GClass1187.gclass1405_4.method_11(GClass1187.gclass1360_0);
				}
				GClass1187.double_7 = Math.Min(100.0, GClass1187.double_7 + (double)(10f * (float)GClass1187.double_0));
				if (GClass1187.double_7 == 100.0)
				{
					GClass567.smethod_14(true);
				}
			}
			else if (GClass1187.double_7 > 0.0)
			{
				GClass1187.double_7 = Math.Max(0.0, GClass1187.double_7 - (double)(3f * (float)GClass1187.double_0));
			}
		}
		if (GClass567.bool_6)
		{
			this.method_67();
			return;
		}
		if (GClass567.bool_23)
		{
			if (!this.bool_22 || (this.list_1 != null && (this.list_1.Count <= 0 || this.list_1[0].bool_3)))
			{
				this.method_67();
				return;
			}
			this.method_69();
			this.gclass1362_0.bool_1 = true;
			if (GClass1519.smethod_9() && !GClass567.bool_8 && !this.bool_52)
			{
				GClass1519.smethod_106();
			}
		}
		if (GClass567.bool_18 && GClass1519.double_2 >= (double)(this.int_25 + Math.Min(0, GClass1519.int_8)) && GClass1187.genum102_0 == (GEnum102)2 && this.bool_41)
		{
			GClass567.bool_18 = false;
			if (GClass1519.bool_2)
			{
				GClass1519.smethod_7();
				if (GClass1519.int_4 > 1000)
				{
					GClass1519.smethod_3(GClass1519.int_4, false, true);
				}
			}
			GClass1519.smethod_108();
		}
		this.method_108();
		this.method_76();
		GClass1531 gclass = GClass1519.gclass1531_0;
		if (gclass != null)
		{
			GClass934 gclass2 = GClass567.gclass934_0;
			gclass.SetPitchShift((gclass2 != null) ? gclass2.float_0 : 0f);
		}
		if (GClass1519.genum277_0 == (GEnum277)0 && !GClass567.bool_8 && !GClass567.bool_18 && !GClass567.bool_19 && !this.bool_67 && !this.bool_52)
		{
			GClass1519.smethod_5();
			GClass567.bool_19 = true;
		}
		this.gclass722_0.UpdateModeInputEffects();
		this.method_31();
		this.gclass1095_0.RebuildTimeWindowObjects();
		if (!GClass1328.smethod_0() || GClass1328.bool_25 || this.bool_43)
		{
			if (this.nullable_0 != null)
			{
				int? num5 = this.nullable_0;
				int num6 = GClass1519.int_4;
				if (!(num5.GetValueOrDefault() <= num6 & num5 != null))
				{
					goto IL_755;
				}
			}
			this.nullable_0 = new int?(GClass1519.int_4);
			this.gclass722_0.JudgeCurrentObject();
			this.method_20();
		}
		IL_755:
		this.gclass1095_0.UpdateTimeWindowObjects();
		this.gclass722_0.method_7();
		this.method_19();
		this.method_32();
		this.UpdateScoreboard();
		this.method_22();
		if (this.gclass1367_1 != null)
		{
			float num7 = (GClass567.gclass715_0 == null) ? 1f : GClass567.gclass715_0.gclass1405_0.float_0;
			this.gclass1367_1.float_3 = (GClass567.bool_6 ? Math.Max(num7, this.gclass1405_9.float_0) : num7);
		}
		if (GClass567.smethod_0() == GEnum149.Taiko)
		{
			this.method_1();
		}
		bool flag = this.int_12 != GClass567.gclass934_0.GetScore() || (int)GClass567.gclass934_0.ushort_5 != this.int_9 || GClass567.bool_0 != this.bool_14;
		GClass717 gclass717_ = this.gclass722_0.gclass717_0;
		int num8 = (gclass717_ != null) ? gclass717_.GetCombo() : 0;
		int num9 = this.method_12();
		bool flag2 = GClass1328.smethod_0() && (num8 != this.int_13 || num9 != this.int_14);
		if (flag || flag2)
		{
			this.RecordScoreSnapshot();
			this.bool_14 = GClass567.bool_0;
			this.int_12 = GClass567.gclass934_0.GetScore();
			this.int_9 = (int)GClass567.gclass934_0.ushort_5;
			this.int_13 = num8;
			this.int_14 = num9;
			if (flag)
			{
				this.bool_15 = true;
			}
		}
		if (GClass567.bool_0)
		{
			this.method_4();
			this.method_67();
			return;
		}
		if (GClass567.bool_8 && this.gclass722_0.gclass729_0.method_0() > this.gclass722_0.gclass729_0.method_2() - 5.0)
		{
			GClass567.bool_8 = false;
			GClass1519.smethod_28(GClass1519.smethod_47("gos", false, true, (GEnum199)7), 100, 0f, false, 1f, false);
			GClass1519.smethod_108();
		}
		if (GClass567.bool_10 && GClass567.smethod_0() != GEnum149.Taiko)
		{
			int num10 = GClass1486.gclass1491_26.method_0() ? 1 : 12;
			foreach (GClass1056 gclass3 in this.gclass1095_0.list_4)
			{
				if (gclass3.int_0 - GClass1519.int_4 < num10 && ((gclass3.HasObjectType(GEnum165.Normal) && !gclass3.bool_1) || (gclass3.HasObjectType(GEnum165.Slider) && !((GClass1058)gclass3).IsHeadJudged())))
				{
					this.method_38(this, null);
					if (GClass1187.bool_4)
					{
						GClass1328.gclass1360_0.list_0.Add(new GClass1413(GStruct88.Pink, GStruct88.White, GClass1187.int_2, GClass1187.int_2 + 150));
					}
				}
			}
		}
		bool flag3 = GClass567.bool_33 && !GClass1486.gclass1491_40.method_0();
		if ((GClass567.bool_10 || GClass567.bool_11 || (flag3 && (GClass1328.genum103_0 == GEnum103.Pressed || GClass1328.genum103_5 == GEnum103.Pressed))) && GClass1187.bool_4 && (GClass567.bool_2 || GClass567.bool_3))
		{
			this.method_33(null);
		}
		if (flag3)
		{
			this.gclass722_0.ApplyKiaiHitLighting();
		}
		this.method_3();
		if (GClass1187.genum102_0 == (GEnum102)2 && !GClass567.bool_18)
		{
			this.bool_24 = ((!GClass1187.bool_15 || GClass1519.int_6 > GClass1187.int_7) && (!GClass1328.smethod_0() || GClass1328.int_2 < GClass1519.int_6) && GClass1519.int_4 >= this.gclass1095_0.list_3[0].int_0 - this.gclass1095_0.LeadInPreemptTime && GClass1519.int_4 <= (this.PracticeObjectsEnd ?? this.gclass1095_0.list_3[this.gclass1095_0.int_18 - 1].int_1) && this.int_11 < 0 && GClass1519.genum277_0 != (GEnum277)0 && this.method_2());
			this.method_5();
			int? practiceObjectsEnd = this.PracticeObjectsEnd;
			if ((practiceObjectsEnd ?? this.int_17) + 3000 <= GClass1519.int_4 && (practiceObjectsEnd != null || this.gclass635_0.list_1.Count == 0 || this.gclass635_0.int_0 - 500 <= GClass1519.int_4) && this.bool_20)
			{
				this.method_11();
			}
			if (GClass635.bool_1 && GClass635.gclass634_0 != null && GClass1519.int_4 > this.gclass1095_0.list_3[0].int_0 && !this.bool_12 && this.gclass1095_0.list_4.Find(new Predicate<GClass1056>(GClass567.GClass702.Instance.method_10)) == null)
			{
				this.method_9();
				this.gclass722_0.method_5();
				this.bool_12 = true;
				if (GClass635.gclass634_0.GetDuration() > 5000 && GClass567.gclass934_0.GetJudgementCount() > 5)
				{
					this.method_7();
				}
				if (GClass635.gclass634_0.GetDuration() > 2880 && !this.bool_20 && !GClass567.bool_0)
				{
					this.method_6();
				}
			}
			else if (!GClass635.bool_1 && !this.bool_20 && !GClass567.bool_0 && this.bool_12)
			{
				this.bool_12 = false;
				this.gclass722_0.method_6();
			}
		}
		this.method_107();
		this.method_39();
		if (!GClass635.bool_1 && !this.bool_20)
		{
			this.gclass722_0.gclass717_0.UpdateVisibility();
		}
		base.Update();
		this.bool_32 = false;
		this.method_67();
	}

	// Token: 0x06002530 RID: 9520 RVA: 0x000D00D8 File Offset: 0x000CE2D8
	public override void Draw()
	{
		if (this.genum99_0 != (GEnum99)0)
		{
			if (this.gclass722_0.gclass717_0.GetCombo() == 0)
			{
				this.int_7 = 0;
			}
			if (this.gclass722_0.IsComboBurstThreshold() && this.int_7 < this.gclass722_0.gclass717_0.GetCombo())
			{
				this.bool_13 = true;
			}
			GClass1056 gclass = this.gclass1095_0.list_4.Find(new Predicate<GClass1056>(GClass567.GClass702.Instance.method_14));
			bool flag;
			if (!(flag = (!(this.gclass722_0 is GClass723) && GClass651.gclass646_0.SpinnerFadePlayfield && gclass != null && this.CanFadePlayfieldForSpinner())) || gclass.list_1[0].float_3 != 1f)
			{
				if (flag && GClass1187.gclass1433_0.method_6())
				{
					this.gclass635_0.gclass1405_1.float_1 = Math.Max(this.gclass635_0.gclass1405_1.float_1, ((float)GClass635.int_2 + gclass.list_1[0].float_3 * (float)(100 - GClass635.int_2)) / 100f);
				}
				if (this.gclass635_0.gclass1405_1.float_1 < 0.99f)
				{
					this.gclass635_0.method_8();
					if (this.gclass1051_0.bool_14)
					{
						this.gclass635_0.method_9();
					}
				}
				this.method_23();
				if (!this.gclass1051_0.bool_14)
				{
					this.gclass635_0.method_9();
				}
			}
			this.gclass1405_6.float_1 = GClass635.gclass635_0.gclass1405_1.float_1;
			this.gclass1405_6.method_21();
			this.gclass1405_5.method_21();
			this.gclass1405_4.method_21();
			this.DrawGameplay();
			this.DrawScoreboard();
			if ((GClass942.genum148_0 & GEnum148.Cinema) <= GEnum148.None && this.gclass576_0 != null && GClass1486.gclass1491_79 && !GClass1328.smethod_0())
			{
				this.gclass576_0.Draw();
			}
			this.gclass1405_2.method_21();
			this.gclass1405_3.float_0 = ((!GClass567.bool_6 || this.list_1 == null) ? 1f : (1f - this.list_1[0].float_3));
			this.gclass1405_3.method_21();
			this.DrawAdditionalOverlay();
			this.gclass1405_7.method_21();
			if (this.gclass1378_0 != null)
			{
				this.gclass1378_0.Draw();
			}
			this.gclass1405_8.method_21();
			this.method_77();
			if (this.gclass576_0 != null && GClass1328.smethod_0())
			{
				this.gclass576_0.Draw();
			}
			if (GClass567.bool_6 || GClass567.bool_23)
			{
				this.gclass1405_9.method_21();
			}
			this.gclass1405_10.method_21();
		}
		if (!this.gclass734_0.bool_1)
		{
			if (GClass567.gclass1405_1 != null)
			{
				GClass567.gclass1405_1.method_21();
			}
			this.gclass1405_6.method_21();
			this.gclass734_0.Draw();
		}
		if (this.gclass532_0 != null)
		{
			this.gclass532_0.method_23();
		}
		base.Draw();
	}

	// Token: 0x06002531 RID: 9521 RVA: 0x000D03E4 File Offset: 0x000CE5E4
	internal string method_13()
	{
		string[] array = new string[19];
		array[0] = "play state ";
		int num = 1;
		int num2 = (int)this.genum99_0;
		array[num] = num2.ToString();
		array[2] = ", loaded ";
		int num3 = 3;
		GClass734 gclass = this.gclass734_0;
		array[num3] = (gclass != null && gclass.bool_1).ToString();
		array[4] = ", started ";
		array[5] = GClass567.bool_36.ToString();
		array[6] = ", paused ";
		array[7] = GClass567.bool_6.ToString();
		array[8] = ", waiting to resume ";
		array[9] = GClass567.bool_23.ToString();
		array[10] = ", completed ";
		array[11] = this.bool_20.ToString();
		array[12] = ", failed ";
		array[13] = GClass567.bool_0.ToString();
		array[14] = ", visual settings ";
		array[15] = ((this.gclass532_0 == null) ? "none" : (this.gclass532_0.bool_0 ? "open" : "closed"));
		array[16] = ", audio ";
		array[17] = GClass1519.int_4.ToString();
		array[18] = " ms";
		return string.Concat(array);
	}

	// Token: 0x06002532 RID: 9522 RVA: 0x000D0500 File Offset: 0x000CE700
	internal static void smethod_4()
	{
		GClass567 gclass = GClass567.gclass567_0;
		if (GClass1187.genum113_1 == GEnum113.Play && gclass != null)
		{
			if (GClass567.gclass934_0 != GClass567.gclass934_1)
			{
				GClass567.smethod_5();
				GClass567.gclass934_1 = GClass567.gclass934_0;
				GClass1051 gclass2 = GClass1507.smethod_4();
				GClass567.string_0 = ((gclass2 != null) ? gclass2.string_8 : null);
				GClass567.bool_47 = (GClass567.gclass934_0 != null && !GClass567.gclass934_0.bool_8 && !GClass1328.smethod_0() && GClass567.smethod_0() == GEnum149.Osu && (GClass567.gclass934_0.gclass615_0 & (GEnum148.Autoplay | GEnum148.Cinema)) == GEnum148.None);
				GClass567.bool_48 = false;
			}
			GClass567.bool_48 |= GClass567.bool_0;
			if (!GClass567.bool_6 && !GClass567.bool_23 && !GClass567.bool_0 && !gclass.bool_20 && gclass.genum99_0 != (GEnum99)0 && GClass1519.int_4 >= 0 && !GClass1328.smethod_0() && GClass567.gclass934_0 != null && (GClass567.gclass934_0.gclass615_0 & (GEnum148.Autoplay | GEnum148.Cinema)) == GEnum148.None && (!GClass567.gclass934_0.bool_8 || (GClass1486.gclass1491_16.method_0() && !gclass.bool_52)))
			{
				Class62.smethod_9(GClass1187.double_0 * 16.666666666666668, GClass567.gclass934_0.genum149_0);
				GClass567.bool_46 = true;
			}
			return;
		}
		GClass567.smethod_5();
		if (GClass567.bool_46)
		{
			GClass567.bool_46 = false;
			Class62.Save();
		}
	}

	// Token: 0x06002533 RID: 9523 RVA: 0x000D0664 File Offset: 0x000CE864
	private static void smethod_5()
	{
		GClass934 gclass = GClass567.gclass934_1;
		GClass567.gclass934_1 = null;
		if (gclass != null && GClass567.bool_47 && !GClass567.bool_48 && !gclass.bool_1)
		{
			if (gclass.int_0 >= 30 || gclass.GetScore() >= 10000)
			{
				Class62.smethod_13(GClass567.string_0);
				GClass567.bool_46 = true;
			}
			return;
		}
	}

	// Token: 0x06002534 RID: 9524 RVA: 0x000D06C0 File Offset: 0x000CE8C0
	public static void smethod_6()
	{
		if (GClass1187.genum113_1 == GEnum113.Play && GClass567.gclass567_0 != null)
		{
			try
			{
				GClass567.bool_7 = (!GClass567.bool_19 && GClass567.gclass567_0.genum99_0 == (GEnum99)2 && GClass567.gclass567_0.gclass1095_0 != null && GClass567.gclass567_0.gclass1095_0.int_18 > 0 && GClass567.bool_36 && GClass1519.int_4 >= GClass567.gclass567_0.gclass1095_0.GetFirstGameplayHitObject()._000F_2007_2000_2004_200A_2000_2007_200B_2005_2005_2003_200A_200B_2008_2002_200B_2007_2009_2009_2000() - GClass567.gclass567_0.gclass1095_0.LeadInPreemptTime && GClass1519.int_4 <= GClass567.gclass567_0.gclass1095_0.GetLastGameplayHitObject()._0005_200B_2002_2000_2005_200A_2005_2008_2004_2007_2005_2007_2006_2008_2007_2004_2001_2002_2007_2007_2007_2004_2002_2003_2009_2009_2001() + GClass567.gclass567_0.gclass1095_0.int_1 && !GClass567.bool_0 && !GClass567.bool_6 && !GClass635.bool_1 && !GClass567.gclass934_0.bool_1 && (!GClass1328.smethod_0() || GClass1328.bool_12 || GClass567.bool_11) && !GClass567.gclass567_0.bool_52);
			}
			catch
			{
				GClass567.bool_7 = false;
			}
			return;
		}
		GClass567.bool_7 = false;
	}

	// Token: 0x06002535 RID: 9525 RVA: 0x000D07F0 File Offset: 0x000CE9F0
	private static void smethod_7(bool bool_69)
	{
		if (GClass567.bool_37 && !GClass1486.gclass1491_149)
		{
			try
			{
				GClass567.smethod_8(bool_69);
			}
			catch
			{
				GClass567.bool_37 = false;
			}
			return;
		}
	}

	// Token: 0x06002536 RID: 9526 RVA: 0x0001D4E7 File Offset: 0x0001B6E7
	private static void smethod_8(bool bool_69)
	{
		GCSettings.LatencyMode = ((!bool_69) ? GCLatencyMode.Interactive : GCLatencyMode.LowLatency);
	}

	// Token: 0x06002537 RID: 9527 RVA: 0x000D0834 File Offset: 0x000CEA34
	private void method_14()
	{
		if (GClass1486.gclass1494_0 == GEnum198.Off)
		{
			Class45.smethod_1("progress", "Song progress", "How far the song is", delegate
			{
				GClass1486.gclass1494_0.SetValue(GEnum198.Pie);
				this.method_14();
				return Class45.smethod_4("progress");
			});
			return;
		}
		Class49 placement = Class45.smethod_5("progress", "Song progress", GClass567.smethod_9(), delegate
		{
			this.method_15(null);
		}, null);
		if (placement == null)
		{
			return;
		}
		Class50 @class = placement.method_2(Class50.smethod_2("style", "Style", "A pie by the accuracy, or a bar (the option of the same name).", "pie", new string[]
		{
			"pie",
			"topright",
			"bottomright",
			"bottom"
		}, new string[]
		{
			"Pie",
			"Bar at the top right",
			"Bar at the bottom right",
			"Bar along the bottom"
		}));
		@class.func_3 = delegate()
		{
			if (GClass1486.gclass1494_0 != GEnum198.Off)
			{
				return GClass1486.gclass1494_0.ToString().ToLowerInvariant();
			}
			return "pie";
		};
		@class.action_0 = delegate(string string_0)
		{
			GClass1486.gclass1494_0.SetValue((string_0 == "topright") ? GEnum198.TopRight : ((string_0 == "bottomright") ? GEnum198.BottomRight : ((string_0 == "bottom") ? GEnum198.Bottom : GEnum198.Pie)));
		};
		Func<bool> func_ = () => !(this.gclass1378_0 is GClass1379);
		placement.method_2(Class50.smethod_0("show_graph", "Show difficulty graph", "Whether a graph displaying difficulty throughout the beatmap should be shown.", false)).func_2 = func_;
		placement.method_2(Class50.smethod_0("show_time", "Show time", "Whether the passed and remaining time should be shown.", false)).func_2 = func_;
		placement.action_0 = delegate(string string_0)
		{
			this.method_16(placement);
		};
		if (placement.method_5("show_graph") || placement.method_5("show_time"))
		{
			this.method_16(placement);
		}
	}

	// Token: 0x06002538 RID: 9528 RVA: 0x000D0A0C File Offset: 0x000CEC0C
	private static Enum4 smethod_9()
	{
		GEnum198 genum = GClass1486.gclass1494_0;
		if (genum == GEnum198.BottomRight)
		{
			return Enum4.BottomRight;
		}
		if (genum != GEnum198.Bottom)
		{
			return Enum4.TopRight;
		}
		return Enum4.BottomLeft;
	}

	// Token: 0x06002539 RID: 9529 RVA: 0x000D0A34 File Offset: 0x000CEC34
	private void method_15(Class49 class49_0)
	{
		GEnum198 genum = GClass1486.gclass1494_0;
		if (genum != GEnum198.Pie && genum != GEnum198.Off)
		{
			this.gclass1378_0 = new GClass1378(this.gclass1405_8, genum, this.gclass722_0.gclass742_0.method_1());
			if (class49_0 != null && this.gclass1095_0.list_3.Count > 0)
			{
				this.gclass1378_0.method_2(class49_0.method_5("show_graph"), class49_0.method_5("show_time"), this.gclass1095_0.list_3, this.gclass1095_0.list_3[0].int_0, this.int_17);
			}
			return;
		}
		this.gclass1378_0 = new GClass1379(this.gclass1405_8, this.gclass722_0.gclass742_0.gstruct84_0);
	}

	// Token: 0x0600253A RID: 9530 RVA: 0x000D0AFC File Offset: 0x000CECFC
	private void method_16(Class49 class49_0)
	{
		GClass1378 gclass = this.gclass1378_0;
		if (gclass != null)
		{
			gclass.method_4();
		}
		Class45.smethod_6(class49_0, GClass567.smethod_9(), delegate
		{
			this.method_15(class49_0);
		});
		this.method_19();
	}

	// Token: 0x0600253B RID: 9531 RVA: 0x000D0B50 File Offset: 0x000CED50
	protected virtual void CreateSpectatorList()
	{
		this.gclass1367_1 = new GClass1367(string.Empty, 11f, new GStruct84(0f, 80f), 1f, true, GStruct88.White);
		this.gclass1367_1.method_62(true);
		if (!GClass1187.bool_6 && ((!GClass1328.smethod_0() && GClass1486.gclass1491_100) || GClass1328.bool_16))
		{
			this.gclass1405_10.method_11(this.gclass1367_1);
		}
	}

	// Token: 0x0600253C RID: 9532 RVA: 0x000D0BCC File Offset: 0x000CEDCC
	protected virtual void LoadScoreboard()
	{
		this.genum218_0 = GClass1486.gclass1494_11;
		if (this.gclass1051_0.genum215_0 < (GEnum215)4 || this.genum218_0 == GEnum218.Local)
		{
			this.genum218_0 = GEnum218.Local;
			this.method_17();
			return;
		}
		List<GClass934> list = this.gclass1051_0.list_1;
		if (list != null && list.Count > 0)
		{
			this.method_17();
			return;
		}
		this.gclass1051_0.method_76(true, false, GClass1486.gclass1494_11, new GDelegate124(this.method_24));
	}

	// Token: 0x0600253D RID: 9533 RVA: 0x000D0C50 File Offset: 0x000CEE50
	private void method_17()
	{
		this.method_43();
		if (GClass1187.bool_6 || !this.gclass722_0.ShouldShowScoreboard() || GClass567.gclass715_0 != null)
		{
			return;
		}
		List<GClass934> list = this.gclass1051_0.list_1;
		List<GClass934> list2 = (list == null || list.Count <= 0) ? GClass928.smethod_2(this.gclass1051_0.string_8, GClass567.smethod_0()) : this.gclass1051_0.list_1;
		if (list2 != null && list2.Count != 0)
		{
			list2 = new List<GClass934>(list2);
			this.gclass744_0 = new GClass744(0, GClass567.gclass934_0.string_1 ?? "-", GClass567.smethod_0());
			this.gclass744_0.bool_1 = true;
			GClass567.gclass715_0 = new GClass715(6, this.gclass744_0, this.gclass722_0.GetScoreboardPosition(), GClass1328.smethod_0() || GClass1486.gclass1491_98.method_0());
			if (this.gclass722_0.IsScoreboardMirrored())
			{
				GClass567.gclass715_0.method_2(true);
			}
			GClass567.gclass715_0.bool_2 = true;
			if (GClass1328.smethod_0() || GClass1486.gclass1491_98)
			{
				GClass567.gclass715_0.method_5(string.Format(GClass1311.smethod_0(GEnum116.Player_ToggleScoreboard), GClass1338.smethod_7(GEnum189.ToggleScoreboard).ToString()));
			}
			GClass567.gclass715_0.bool_1 = true;
			GClass567.gclass715_0.gclass1405_0.float_0 = 0f;
			GClass744 gclass = null;
			foreach (GClass934 gclass2 in list2)
			{
				GClass567.gclass715_0.int_2++;
				bool flag = gclass2.string_1 == this.gclass744_0.string_0;
				if (this.genum218_0 > GEnum218.Local && flag)
				{
					if ((this.gclass1051_0.gclass934_0 == null || this.gclass1051_0.gclass934_0.GetScore() != gclass2.GetScore() || this.genum218_0 != GEnum218.Top) && (GClass1328.gclass934_0 == null || !(gclass2.dateTime_0 == GClass1328.gclass934_0.dateTime_0)))
					{
						gclass = new GClass744(gclass2.int_3, gclass2, GClass567.smethod_0());
					}
				}
				else
				{
					GClass744 gclass744_ = new GClass744(gclass2.int_3, gclass2, GClass567.smethod_0());
					GClass567.gclass715_0.method_0(gclass744_);
				}
			}
			if (this.gclass1051_0.gclass934_0 != null && (!GClass1328.smethod_0() || GClass1328.gclass934_0.string_1 != GClass1187.gclass1279_0.method_0()) && gclass == null)
			{
				gclass = new GClass744(this.gclass1051_0.gclass934_0.int_3, this.gclass1051_0.gclass934_0, GClass567.smethod_0());
			}
			if (gclass != null)
			{
				gclass.bool_1 = true;
				gclass.bool_4 = false;
				GClass567.gclass715_0.method_0(gclass);
				gclass.gclass1360_0.gstruct88_0 = new GStruct88(byte.MaxValue, 69, 0, 150);
			}
			GClass567.gclass715_0.SortAndLayout(false);
			GClass567.gclass715_0.method_3(false);
			return;
		}
	}

	// Token: 0x0600253E RID: 9534 RVA: 0x000D0F6C File Offset: 0x000CF16C
	protected void method_18()
	{
		if (this.genum99_0 != (GEnum99)0 && this.gclass722_0 != null && (GClass567.gclass934_0.gclass615_0 & GEnum148.Flashlight) > GEnum148.None)
		{
			this.gclass722_0.UpdateFlashlight();
		}
	}

	// Token: 0x0600253F RID: 9535 RVA: 0x000D0FAC File Offset: 0x000CF1AC
	private void method_19()
	{
		float num = (GClass1519.int_4 <= this.gclass1095_0.list_3[0].int_0) ? (-1f + ((float)GClass1519.int_4 + (float)this.int_25) / (float)(this.int_25 + this.gclass1095_0.list_3[0].int_0)) : (((float)GClass1519.int_4 - (float)this.gclass1095_0.list_3[0].int_0) / (float)(this.int_17 - this.gclass1095_0.list_3[0].int_0));
		if (this.gclass1378_0 != null)
		{
			this.gclass1378_0.SetProgress(GClass1614.smethod_18(num, -2f, 1f));
			int num2 = this.gclass1095_0.list_3[0].int_0;
			GClass722 gclass = this.gclass722_0;
			double? num3;
			if (gclass == null)
			{
				num3 = null;
			}
			else
			{
				Class34 class34_ = gclass.class34_0;
				num3 = ((class34_ != null) ? new double?(class34_.double_0) : null);
			}
			double? num4 = num3;
			double valueOrDefault = num4.GetValueOrDefault(1.0);
			int num5 = GClass1519.int_4;
			int num6 = (int)GClass1614.smethod_18((float)(num5 - num2) / (float)Math.Max(1, this.int_17 - num2) * 100f, 0f, 100f);
			this.gclass1378_0.method_3((double)(num5 - num2) / valueOrDefault, (double)(this.int_17 - Math.Max(num5, num2)) / valueOrDefault, num6);
		}
	}

	// Token: 0x06002540 RID: 9536 RVA: 0x0001D4F5 File Offset: 0x0001B6F5
	protected void method_20()
	{
		this.gclass722_0.gclass742_0.SetScore(this.GetCurrentScore().GetScore());
		this.gclass722_0.gclass742_0.method_3(this.method_21() * 100f);
	}

	// Token: 0x06002541 RID: 9537 RVA: 0x000D112C File Offset: 0x000CF32C
	private float method_21()
	{
		GClass934 currentScore = this.GetCurrentScore();
		Class49 @class = Class45.smethod_4("accuracy");
		string a = (@class != null) ? @class.method_4("mode") : null;
		int num = (this.gclass1095_0 != null) ? this.gclass1095_0.int_18 : 0;
		if ((!(a != "max") || !(a != "min")) && GClass567.smethod_0() == GEnum149.Osu && num > 0)
		{
			int num2 = (int)(currentScore.ushort_1 + currentScore.ushort_0 + currentScore.ushort_2 + currentScore.ushort_5);
			int num3 = Math.Max(0, num - num2);
			int num4 = (int)currentScore.ushort_1 + ((a == "max") ? num3 : 0);
			return (float)((int)(currentScore.ushort_2 * 50 + currentScore.ushort_0 * 100) + num4 * 300) / ((float)Math.Max(num, num2) * 300f);
		}
		return currentScore.CalculateAccuracy();
	}

	// Token: 0x06002542 RID: 9538 RVA: 0x000D1210 File Offset: 0x000CF410
	protected virtual void UpdateScoreboard()
	{
		if (GClass567.gclass715_0 != null && this.gclass744_0 != null)
		{
			if (GClass1187.bool_4)
			{
				if (!this.bool_20 && !GClass567.bool_0 && (GClass635.bool_1 || GClass567.gclass715_0.bool_0))
				{
					if (GClass567.gclass715_0.gclass1405_0.float_0 < 1f)
					{
						GClass567.gclass715_0.gclass1405_0.float_0 = Math.Min(1f, GClass567.gclass715_0.gclass1405_0.float_0 + 0.08f);
					}
				}
				else if (GClass567.gclass715_0.gclass1405_0.float_0 > 0f)
				{
					GClass567.gclass715_0.gclass1405_0.float_0 = Math.Max(0f, GClass567.gclass715_0.gclass1405_0.float_0 - 0.08f);
				}
			}
			if (this.gclass744_0 != null && this.gclass744_0.int_3 != GClass567.gclass934_0.GetScore())
			{
				this.gclass744_0.SetScore(GClass567.gclass934_0, null);
				GClass567.gclass715_0.SortAndLayout(false);
			}
			return;
		}
	}

	// Token: 0x06002543 RID: 9539 RVA: 0x0001D52E File Offset: 0x0001B72E
	protected virtual void DrawGameplay()
	{
		this.gclass722_0.BeforeObjectUpdate();
		this.gclass1095_0.method_6();
		this.gclass722_0.AfterObjectUpdate();
		this.gclass635_0.method_10();
		this.gclass722_0.Draw();
	}

	// Token: 0x06002544 RID: 9540 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void DrawAdditionalOverlay()
	{
	}

	// Token: 0x06002545 RID: 9541 RVA: 0x0001D567 File Offset: 0x0001B767
	protected virtual void DrawScoreboard()
	{
		if (GClass567.gclass715_0 != null)
		{
			GClass567.gclass715_0.method_4();
		}
	}

	// Token: 0x06002546 RID: 9542 RVA: 0x000D1330 File Offset: 0x000CF530
	protected virtual bool CanShowLowHealthWarning()
	{
		return (GClass942.genum148_0 & GEnum148.NoFail) <= GEnum148.None && (GClass567.gclass934_0 == null || !GClass567.gclass934_0.bool_8);
	}

	// Token: 0x06002547 RID: 9543 RVA: 0x000D1360 File Offset: 0x000CF560
	private void method_22()
	{
		if (!GClass1486.gclass1491_49)
		{
			return;
		}
		if (GClass567.bool_6)
		{
			GClass1346.bool_1 = false;
			return;
		}
		if (this.gclass722_0.gclass729_0 != null && this.gclass722_0.gclass729_0.method_2() < 40.0 && !GClass1187.bool_15 && (!GClass567.bool_10 || GClass1486.gclass1491_25.method_0()) && !GClass567.bool_11 && this.gclass722_0.ShouldShowLowHealthEffect() && this.CanShowLowHealthWarning() && GClass1187.genum102_0 == (GEnum102)2)
		{
			GClass1346.bool_1 = true;
			if (!GClass567.bool_0)
			{
				GClass1346.float_1 = 0.0001f;
				GClass1346.float_0 = 1f;
				GClass1346.float_2 = (float)Math.Max(0.0, (40.0 - this.gclass722_0.gclass729_0.method_0()) / 160.0);
				GClass1346.bool_2 = false;
				GClass1346.bool_0 = false;
				return;
			}
			if (GClass1187.bool_4)
			{
				GClass1346.float_1 = 0.006f * ((GClass1519.float_0 - GClass1519.float_1) / GClass1519.float_0);
				GClass1346.float_2 = (float)Math.Max(0.0, (40.0 - this.gclass722_0.gclass729_0.method_0()) / 160.0);
				GClass1346.bool_2 = false;
				GClass1346.bool_0 = false;
				GClass1346.float_0 = Math.Min(1f, GClass1346.float_0 + 0.01f);
				return;
			}
		}
		else
		{
			if (GClass567.bool_3 && !GClass1346.bool_1)
			{
				GClass1063 gclass = (GClass1063)this.gclass1056_0;
				GClass1346.float_1 = 0.008f;
				GClass1346.float_2 = 0f;
				GClass1346.bool_1 = true;
				GClass1346.bool_2 = false;
				GClass1346.bool_0 = true;
				GClass1346.float_0 = Math.Min(0.5f, Math.Max(0f, (float)(Math.Abs(gclass.method_8()) - gclass.int_16 + 1) / ((float)gclass.int_16 * 0.6f)));
				return;
			}
			if (this.float_0 > 0f)
			{
				GClass1346.float_1 = 0.0001f;
				GClass1346.float_2 = 0f;
				GClass1346.bool_1 = true;
				GClass1346.bool_2 = false;
				GClass1346.bool_0 = true;
				GClass1346.float_0 = this.float_0 * 0.2f;
				this.float_0 -= (float)(0.05 * GClass1187.double_0);
				return;
			}
			GClass1346.bool_1 = false;
		}
	}

	// Token: 0x06002548 RID: 9544 RVA: 0x000D15D8 File Offset: 0x000CF7D8
	internal void method_23()
	{
		if (GClass567.bool_3 || !this.bool_13 || this.gclass722_0.gclass717_0.int_0 < 29)
		{
			return;
		}
		if ((GClass942.genum148_0 & GEnum148.Cinema) > GEnum148.None)
		{
			return;
		}
		if (GClass651.gclass646_0.ComboSoundBursts.Count == 0)
		{
			int num = GClass1519.smethod_47("comboburst-" + this.int_5.ToString(), false, true, (GEnum199)7);
			if (num == -1)
			{
				if (this.int_5 > 0)
				{
					num = GClass1519.smethod_47("comboburst-0", false, true, (GEnum199)7);
					this.int_5 = 1;
				}
				else
				{
					num = GClass1519.smethod_47("comboburst", false, true, (GEnum199)7);
				}
			}
			else
			{
				this.int_5++;
			}
			GClass1519.smethod_28(num, 100, 0f, false, 1f, true);
		}
		if (GClass635.int_2 != 100)
		{
			this.gclass635_0.method_13(GClass1486.gclass1491_58 ? 0.8f : 0.4f);
			this.float_0 = 1f;
		}
		this.gclass722_0.ShowComboBurst();
		this.int_7 = this.gclass722_0.gclass717_0.GetCombo();
		this.bool_13 = false;
	}

	// Token: 0x06002549 RID: 9545 RVA: 0x00009E06 File Offset: 0x00008006
	protected virtual bool CanFadePlayfieldForSpinner()
	{
		return true;
	}

	// Token: 0x0600254A RID: 9546 RVA: 0x0001D57A File Offset: 0x0001B77A
	private void method_24(GClass1051 gclass1051_1)
	{
		this.method_17();
	}

	// Token: 0x0600254B RID: 9547 RVA: 0x000D1708 File Offset: 0x000CF908
	public virtual bool CanHideGameplayCursor()
	{
		if (Class37.IsOpen)
		{
			return false;
		}
		if (this.IsPracticeHeld)
		{
			return false;
		}
		GClass722 gclass = this.gclass722_0;
		if (gclass != null && gclass.ShouldHideCursor() && !GClass567.bool_6)
		{
			GClass532 gclass2 = this.gclass532_0;
			if (gclass2 == null || gclass2.bool_7)
			{
				return GClass1187.gclass539_0 == null;
			}
		}
		return false;
	}

	// Token: 0x0600254C RID: 9548 RVA: 0x0001D582 File Offset: 0x0001B782
	internal static void smethod_10()
	{
		if (GClass1187.genum113_1 != GEnum113.Play)
		{
			return;
		}
		GClass1328.smethod_1(false);
		GClass1187.SetMode(GEnum113.SelectPlay, true);
	}

	// Token: 0x0600254D RID: 9549 RVA: 0x000D1760 File Offset: 0x000CF960
	private void method_25()
	{
		GClass1328.smethod_39((GEnum249)8, new GDelegate134(this.method_70), GEnum192.Default, (GEnum193)0);
		GClass1328.smethod_39((GEnum249)7, new GDelegate134(this.method_38), GEnum192.Default, (GEnum193)0);
		GClass1595.smethod_0(new GClass1595.GDelegate113(this.HandleGameplayKeyDown));
		GClass1519.smethod_91(new GClass1519.GDelegate125(this.method_28));
		GClass1519.smethod_65(new GDelegate130(this.method_26));
		this.gclass1095_0.method_20(new GClass1095.GDelegate87(this.method_41));
	}

	// Token: 0x0600254E RID: 9550 RVA: 0x0001D59A File Offset: 0x0001B79A
	private void method_26()
	{
		this.bool_32 = true;
	}

	// Token: 0x0600254F RID: 9551 RVA: 0x000D17E0 File Offset: 0x000CF9E0
	private void method_27()
	{
		GClass1595.smethod_1(new GClass1595.GDelegate113(this.HandleGameplayKeyDown));
		GClass1519.smethod_92(new GClass1519.GDelegate125(this.method_28));
		GClass1519.smethod_66(new GDelegate130(this.method_26));
		if (this.gclass1095_0 != null)
		{
			this.gclass1095_0.method_21(new GClass1095.GDelegate87(this.method_41));
		}
	}

	// Token: 0x06002550 RID: 9552 RVA: 0x0001D5A3 File Offset: 0x0001B7A3
	private void method_28(GClass1539 gclass1539_0)
	{
		if (GClass567.bool_33 != gclass1539_0.method_2())
		{
			GClass567.bool_33 = gclass1539_0.method_2();
			if (!GClass567.bool_33 || !GClass1486.gclass1491_40.method_0())
			{
				this.gclass722_0.OnKiaiStateChanged(GClass567.bool_33);
			}
		}
	}

	// Token: 0x06002551 RID: 9553 RVA: 0x000D1840 File Offset: 0x000CFA40
	protected virtual bool HandleGameplayKeyDown(object object_0, GEnum104 genum104_0)
	{
		if (GClass1187.genum102_0 != (GEnum102)2)
		{
			return false;
		}
		GEnum189 genum = GClass1338.smethod_15(genum104_0);
		if (!this.gclass734_0.bool_1)
		{
			if (genum != GEnum189.Pause)
			{
				if (genum104_0 != GEnum104.Escape)
				{
					return false;
				}
			}
			return this.ReturnToSongSelect();
		}
		this.bool_26 = true;
		if (this.method_80(genum104_0))
		{
			return true;
		}
		if (genum != GEnum189.Pause)
		{
			if (genum104_0 != GEnum104.Escape)
			{
				if (genum104_0 == GClass1338.smethod_7(GEnum189.Skip))
				{
					this.method_64(null, null);
					return true;
				}
				if (GClass567.genum149_0 == GEnum149.OsuMania)
				{
					if ((GClass1595.bool_0 && genum104_0 == GEnum104.OemPlus) || genum == GEnum189.IncreaseSpeed)
					{
						this.method_29(1);
						return true;
					}
					if ((GClass1595.bool_0 && genum104_0 == GEnum104.OemMinus) || genum == GEnum189.DecreaseSpeed)
					{
						this.method_29(-1);
						return true;
					}
				}
				switch (genum)
				{
				case GEnum189.IncreaseSpeed:
					if (GClass567.smethod_0() == GEnum149.OsuMania)
					{
						this.method_29(1);
						return true;
					}
					break;
				case GEnum189.DecreaseSpeed:
					if (GClass567.genum149_0 == GEnum149.OsuMania)
					{
						this.method_29(-1);
						return true;
					}
					break;
				case GEnum189.ToggleScoreboard:
					if (GClass1595.bool_1)
					{
						return false;
					}
					if (GClass1595.bool_2)
					{
						this.gclass1491_0.method_3();
						GClass1233.smethod_1(GClass1311.smethod_0(this.gclass1491_0 ? GEnum116.Player_InterfaceEnabled : GEnum116.Player_InterfaceDisabled), 1000, (GEnum197)0);
					}
					else
					{
						if (GClass567.gclass715_0 == null)
						{
							return false;
						}
						GClass567.gclass715_0.bool_0 = !GClass567.gclass715_0.bool_0;
						if (GClass635.bool_1)
						{
							if (!GClass567.gclass715_0.bool_0)
							{
								GClass567.gclass715_0.method_5(GClass1311.smethod_0(GEnum116.Player_ScoreBoardShowStatus));
							}
							else
							{
								GClass567.gclass715_0.method_5(GClass1311.smethod_0(GEnum116.Player_ScoreBoardShowStatus2));
							}
						}
						if (!GClass1328.smethod_0())
						{
							GClass1486.gclass1491_98.method_1(GClass567.gclass715_0.bool_0);
						}
					}
					return true;
				case GEnum189.IncreaseAudioOffset:
					this.method_30(GClass1595.bool_1 ? 1 : 5);
					return true;
				case GEnum189.DecreaseAudioOffset:
					this.method_30(GClass1595.bool_1 ? -1 : -5);
					return true;
				}
				if (GClass567.bool_6 && !GClass1328.smethod_0())
				{
					if (GClass567.bool_0 && GClass567.gclass934_0 != null)
					{
						if (genum104_0 == GEnum104.F1)
						{
							this.method_128();
							GClass1328.gclass934_0 = GClass567.gclass934_0;
							GClass1328.smethod_1(true);
							GClass1328.bool_17 = true;
							GClass1187.smethod_71(GEnum113.Play, true, 0);
							return true;
						}
						if (genum104_0 == GEnum104.F2)
						{
							GClass928.smethod_19(GClass567.gclass934_0, true);
							return true;
						}
					}
					switch (GClass567.smethod_0())
					{
					case GEnum149.Osu:
						if (genum != GEnum189.Skip && genum104_0 != GEnum104.Enter)
						{
							if (genum104_0 != GEnum104.Space)
							{
								if (genum104_0 == GEnum104.Up)
								{
									return this.method_66(-1);
								}
								if (genum104_0 == GEnum104.Down)
								{
									return this.method_66(1);
								}
								break;
							}
						}
						return this.method_66(0);
					case GEnum149.Taiko:
						if (genum != GEnum189.Skip && genum104_0 != GEnum104.Enter && genum104_0 != GEnum104.Space && genum != GEnum189.TaikoInnerLeft)
						{
							if (genum != GEnum189.TaikoInnerRight)
							{
								if (genum104_0 != GEnum104.Down)
								{
									if (genum != GEnum189.TaikoOuterRight)
									{
										if (genum104_0 == GEnum104.Up || genum == GEnum189.TaikoOuterLeft)
										{
											return this.method_66(-1);
										}
										break;
									}
								}
								return this.method_66(1);
							}
						}
						return this.method_66(0);
					case GEnum149.CatchTheBeat:
						if (genum != GEnum189.Skip && genum104_0 != GEnum104.Enter && genum104_0 != GEnum104.Space)
						{
							if (genum != GEnum189.FruitsDash)
							{
								if (genum104_0 != GEnum104.Down)
								{
									if (genum != GEnum189.FruitsRight)
									{
										if (genum104_0 == GEnum104.Up || genum == GEnum189.FruitsLeft)
										{
											return this.method_66(-1);
										}
										break;
									}
								}
								return this.method_66(1);
							}
						}
						return this.method_66(0);
					case GEnum149.OsuMania:
						if (genum != GEnum189.Skip && genum104_0 != GEnum104.Enter)
						{
							if (genum104_0 != (GEnum104)341)
							{
								if (genum104_0 <= GEnum104.Down)
								{
									if (genum104_0 == GEnum104.Up)
									{
										goto IL_27D;
									}
									if (genum104_0 != GEnum104.Down)
									{
										break;
									}
								}
								else
								{
									if (genum104_0 == (GEnum104)342)
									{
										goto IL_27D;
									}
									if (genum104_0 != (GEnum104)343)
									{
										break;
									}
								}
								return this.method_66(1);
								IL_27D:
								return this.method_66(-1);
							}
						}
						return this.method_66(0);
					}
				}
				return false;
			}
		}
		if (this.bool_20)
		{
			this.method_11();
		}
		else if (!GClass1328.smethod_0() && !GClass567.bool_0)
		{
			this.RequestPauseToggle();
		}
		else
		{
			if (GClass1187.bool_15)
			{
				GClass1328.smethod_1(false);
				GClass1187.SetMode(GEnum113.Edit, false);
			}
			else if (GClass1328.smethod_0())
			{
				GClass567.smethod_10();
				this.genum99_0 = (GEnum99)7;
			}
			if (GClass567.bool_6)
			{
				if (GClass1187.bool_15)
				{
					GClass1187.SetMode(GEnum113.Edit, false);
				}
				else
				{
					GClass1187.SetMode(GEnum113.SelectPlay, false);
				}
			}
			else
			{
				GClass1519.float_1 = 300f;
			}
		}
		return true;
	}

	// Token: 0x06002552 RID: 9554 RVA: 0x000D1C40 File Offset: 0x000CFE40
	private void method_29(int int_40)
	{
		if (GClass1519.int_4 <= this.int_18 + 5000 || GClass1328.smethod_0() || GClass1187.bool_15 || GClass1486.gclass1491_43.method_0())
		{
			GClass1004.smethod_2(int_40);
			((GClass1099)this.gclass1095_0).method_62(GClass1519.int_4);
		}
	}

	// Token: 0x06002553 RID: 9555 RVA: 0x000D1C98 File Offset: 0x000CFE98
	private void method_30(int int_40)
	{
		if (!GClass567.bool_6 && !GClass567.bool_23)
		{
			if ((GClass1519.int_4 <= this.int_18 + 10000 || GClass1187.bool_15 || GClass635.bool_1 || GClass1486.gclass1491_43.method_0()) && GClass1187.int_2 - this.int_19 >= 150)
			{
				this.int_19 = GClass1187.int_2;
				this.gclass1051_0.int_14 = Math.Max(-1000, Math.Min(1000, this.gclass1051_0.int_14 + int_40));
				GClass1233.smethod_1(string.Format(GClass1311.smethod_0(GEnum116.Player_LocalBeatmapOffsetSet), this.gclass1051_0.int_14), 1000, (GEnum197)0);
			}
			return;
		}
		GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.Player_OffsetChangeUnpause), 1000, (GEnum197)0);
	}

	// Token: 0x06002554 RID: 9556 RVA: 0x000D1D70 File Offset: 0x000CFF70
	internal void method_31()
	{
		this.gclass1056_0 = (GClass567.bool_0 ? null : this.gclass1095_0.list_4.Find(new Predicate<GClass1056>(GClass567.GClass702.Instance.method_11)));
		GClass567.bool_2 = (this.gclass1056_0 != null && this.gclass1056_0.HasObjectType(GEnum165.Slider));
		GClass567.bool_3 = (this.gclass1056_0 != null && this.gclass1056_0.HasObjectType(GEnum165.Spinner));
		this.bool_4 = (!GClass567.bool_0 && this.gclass1095_0.list_4.Find(new Predicate<GClass1056>(GClass567.GClass702.Instance.method_12)) != null);
	}

	// Token: 0x06002555 RID: 9557 RVA: 0x000D1E18 File Offset: 0x000D0018
	private void method_32()
	{
		if (GClass1187.bool_4)
		{
			this.gstruct84_0 = GClass1328.gclass1360_0.gstruct84_1 / GClass1187.gclass1433_0.method_2() - this.gstruct84_1;
			this.gstruct84_1 = GClass1328.gclass1360_0.gstruct84_1 / GClass1187.gclass1433_0.method_2();
		}
	}

	// Token: 0x06002556 RID: 9558 RVA: 0x000D1E78 File Offset: 0x000D0078
	private void method_33(GStruct88? nullable_22)
	{
		if (!GClass1519.smethod_9() && !this.CanHideGameplayCursor() && (!GClass567.bool_7 || this.gclass722_0.CapturesCursor()))
		{
			if (nullable_22 == null)
			{
				nullable_22 = new GStruct88?(this.gstruct88_0);
			}
			int num = GClass1187.int_2 + GClass1545.smethod_1(300, 1000);
			GClass1360 gclass = new GClass1360(this.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(GClass1328.gclass1360_0.gstruct84_1.X, GClass1328.gclass1360_0.gstruct84_1.Y) / GClass1187.gclass1433_0.method_2(), 0.05f, false, nullable_22.Value, null);
			GClass1413 gclass2 = new GClass1413(GEnum201.Scale, 1f, GClass1545.smethod_5(GClass1486.gclass1491_91 ? 1.1f : 2f), GClass1187.int_2, num, (GEnum264)0);
			GClass1413 item = new GClass1413(GEnum201.Fade, GClass1328.gclass1360_0.float_3, 0f, GClass1187.int_2, num, (GEnum264)0);
			GClass1413 gclass3 = new GClass1413(GEnum201.Rotation, (float)(GClass1545.smethod_2() * 4.0 - 2.0), GClass1545.smethod_6(-2f, 2f), GClass1187.int_2, num, (GEnum264)0);
			GStruct84 value = this.gstruct84_0 * 4f;
			if ((GClass567.bool_10 || GClass567.bool_11 || (GClass567.bool_33 && !GClass1486.gclass1491_40.method_0())) && !GClass635.bool_1)
			{
				if (!GClass567.bool_2 && !GClass567.bool_3)
				{
					value = new GStruct84((float)GClass1545.smethod_1(-500, 500), (float)GClass1545.smethod_1(-500, 500));
				}
			}
			else if (GClass1328.genum103_0 == GEnum103.Pressed && GClass1328.genum103_5 == GEnum103.Pressed)
			{
				value += new GStruct84((float)GClass1545.smethod_1(-460, 460), (float)GClass1545.smethod_1(-160, 160));
			}
			else if (GClass1328.genum103_0 == GEnum103.Pressed)
			{
				value += new GStruct84((float)GClass1545.smethod_1(-460, 0), (float)GClass1545.smethod_1(-40, 40));
			}
			else if (GClass1328.genum103_5 == GEnum103.Pressed)
			{
				value += new GStruct84((float)GClass1545.smethod_1(0, 460), (float)GClass1545.smethod_1(-40, 40));
			}
			gclass2.genum264_0 = (GEnum264)1;
			gclass3.genum264_0 = (GEnum264)1;
			gclass.list_0.Add(gclass2);
			gclass.list_0.Add(item);
			gclass.list_0.Add(gclass3);
			gclass.bool_7 = true;
			this.gclass1405_3.method_11(gclass);
			GClass1187.gclass1385_0.method_1(gclass, new GStruct84?(value), false);
			return;
		}
	}

	// Token: 0x06002557 RID: 9559 RVA: 0x000D2124 File Offset: 0x000D0324
	public void method_34(GDelegate86 gdelegate86_1)
	{
		GDelegate86 gdelegate = this.gdelegate86_0;
		GDelegate86 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate86 value = (GDelegate86)Delegate.Combine(gdelegate2, gdelegate86_1);
			gdelegate = Interlocked.CompareExchange<GDelegate86>(ref this.gdelegate86_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06002558 RID: 9560 RVA: 0x000D215C File Offset: 0x000D035C
	public void method_35(GDelegate86 gdelegate86_1)
	{
		GDelegate86 gdelegate = this.gdelegate86_0;
		GDelegate86 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate86 value = (GDelegate86)Delegate.Remove(gdelegate2, gdelegate86_1);
			gdelegate = Interlocked.CompareExchange<GDelegate86>(ref this.gdelegate86_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06002559 RID: 9561 RVA: 0x000D2194 File Offset: 0x000D0394
	internal void method_36(GClass1056 gclass1056_2, int? nullable_22)
	{
		if (GClass567.gclass934_0.list_2 != null)
		{
			if (nullable_22 != null)
			{
				GClass567.gclass934_0.list_2.Add(nullable_22.Value);
			}
			else
			{
				GClass567.gclass934_0.list_2.Add(GClass1519.int_4 - gclass1056_2.int_0);
			}
		}
		if (this.gclass722_0.gclass533_0 != null)
		{
			this.gclass722_0.gclass533_0.OnHitOffset(gclass1056_2, nullable_22);
		}
	}

	// Token: 0x0600255A RID: 9562 RVA: 0x0001D5E0 File Offset: 0x0001B7E0
	internal void method_37(double double_2)
	{
		if (GClass567.smethod_0() == GEnum149.Osu && GClass567.gclass934_0.list_3 != null)
		{
			GClass567.gclass934_0.list_3.Add((int)double_2);
		}
	}

	// Token: 0x0600255B RID: 9563 RVA: 0x000D2208 File Offset: 0x000D0408
	private bool method_38(object object_0, EventArgs eventArgs_0)
	{
		if (GClass1187.genum102_0 == (GEnum102)0)
		{
			return false;
		}
		if (GClass567.bool_0 || (GClass567.bool_6 && !GClass1328.smethod_0()) || GClass567.bool_23 || GClass567.bool_8 || this.bool_52)
		{
			return false;
		}
		if (!GClass1340.bool_1 && !GClass567.bool_10 && GClass567.smethod_0() != GEnum149.Taiko)
		{
			return false;
		}
		if (GClass567.bool_10 && object_0 == null && GClass567.smethod_0() != GEnum149.Taiko)
		{
			return false;
		}
		if (GClass567.bool_19)
		{
			return false;
		}
		GStruct84 gstruct84_ = GClass1328.smethod_0() ? GClass1328.gstruct84_1 : GClass1187.gclass1387_0.method_13(GClass1328.gstruct84_0);
		GClass1056 gclass = GClass966.smethod_4(this.gclass1095_0, gstruct84_, GClass567.bool_11 ? 100f : this.gclass1095_0.float_0);
		GClass567.Enum1 enum1_ = (gclass != null || !GClass1328.smethod_0() || GClass567.smethod_0() != GEnum149.Osu) ? GClass567.Enum1.Neutral : this.method_133();
		if (gclass != null)
		{
			this.bool_26 = true;
			this.int_20 = GClass1187.int_2;
			GEnum164 hitAttemptDisposition = this.gclass722_0.GetHitAttemptDisposition(gclass);
			if (hitAttemptDisposition != (GEnum164)1)
			{
				if (hitAttemptDisposition == (GEnum164)2)
				{
					if (gclass.HasObjectType(GEnum165.Normal))
					{
						GEnum162 genum = this.gclass1095_0.JudgeHitObject(gclass);
						enum1_ = GClass567.smethod_24(genum);
						this.bool_15 = true;
						if (gclass.bool_1)
						{
							GClass966.smethod_3(this.gclass1095_0, gclass);
						}
						if (genum > (GEnum162)0)
						{
							if (GClass567.bool_10 || GClass567.bool_11)
							{
								for (int i = 0; i < ((!GClass1486.gclass1491_91) ? 6 : 5); i++)
								{
									this.method_33(new GStruct88?(gclass.gstruct88_0));
								}
							}
							this.method_36(gclass, null);
							Class34 class34_ = this.gclass722_0.class34_0;
							if (class34_ != null)
							{
								class34_.method_14(gstruct84_, gclass, this.gclass1095_0.float_0);
							}
							this.OnObjectHit(gclass);
						}
					}
					else if (gclass.HasObjectType(GEnum165.Slider))
					{
						GClass1058 gclass2 = gclass as GClass1058;
						if (!gclass2.IsHeadJudged())
						{
							if (gclass2.JudgeHead() > (GEnum162)0)
							{
								enum1_ = this.method_134(gclass);
								this.gclass1056_0 = gclass;
								this.gclass722_0.ApplyJudgement((GEnum162)64, gclass);
								this.bool_15 = true;
								this.method_36(gclass, null);
								Class34 class34_2 = this.gclass722_0.class34_0;
								if (class34_2 != null)
								{
									class34_2.method_14(gstruct84_, gclass, this.gclass1095_0.float_0);
								}
								if (GClass567.bool_10 || GClass567.bool_11)
								{
									for (int j = 0; j < 6; j++)
									{
										this.method_33(new GStruct88?(gclass.gstruct88_0));
									}
								}
							}
							else
							{
								enum1_ = GClass567.Enum1.Miss;
								this.gclass722_0.ApplyJudgement((GEnum162)(-262144), gclass);
							}
							GClass966.smethod_3(this.gclass1095_0, gclass);
						}
					}
				}
			}
			else
			{
				gclass.Shake();
			}
		}
		this.method_132(gstruct84_, enum1_);
		if (this.gdelegate86_0 != null)
		{
			this.gdelegate86_0(gclass);
		}
		return true;
	}

	// Token: 0x0600255C RID: 9564 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void OnObjectHit(GClass1056 gclass1056_2)
	{
	}

	// Token: 0x0600255D RID: 9565 RVA: 0x000D24DC File Offset: 0x000D06DC
	private void method_39()
	{
		if (GClass567.smethod_0() == GEnum149.OsuMania && GClass1328.smethod_5() && GClass1328.smethod_6().Count > 0)
		{
			this.bool_26 = true;
		}
		if (GClass567.smethod_0() == GEnum149.Osu && (!GClass1328.smethod_0() || GClass1328.bool_15))
		{
			this.gstruct84_4 = this.gclass722_0.GetReplayCursorPosition();
			if (!(this.gstruct84_4 == this.nullable_1))
			{
				this.bool_39 = false;
				if (this.gclass1095_0.method_47(this.gstruct84_4.X, this.gstruct84_4.Y, true) != null)
				{
					this.gstruct84_3 = this.gclass1095_0.method_47(this.gstruct84_4.X, this.gstruct84_4.Y, true).GetCurrentPosition();
					this.bool_39 = true;
				}
				this.float_2 = ((this.nullable_1 != null) ? GStruct84.Distance(this.gstruct84_4, this.nullable_1.Value) : 0f);
				this.method_40();
				this.int_21 = this.int_22;
				this.int_22 = GClass1187.int_2;
				this.nullable_2 = this.nullable_1;
				this.nullable_1 = new GStruct84?(this.gstruct84_4);
				this.float_3 = this.float_2;
			}
			return;
		}
	}

	// Token: 0x0600255E RID: 9566 RVA: 0x000D263C File Offset: 0x000D083C
	private void method_40()
	{
		if (!GClass635.bool_1 && !GClass567.bool_3)
		{
			if (this.bool_38)
			{
				if (this.float_2 < 10f && GClass1187.int_2 - this.int_20 < 74)
				{
					this.double_0 += 1.0;
				}
				this.bool_38 = false;
			}
			if (this.float_2 > 100f && this.bool_39)
			{
				this.bool_38 = true;
				return;
			}
		}
		else
		{
			this.bool_38 = false;
		}
	}

	// Token: 0x0600255F RID: 9567 RVA: 0x000D26C0 File Offset: 0x000D08C0
	private void method_41(GEnum162 genum162_0, string string_2, GClass1056 gclass1056_2)
	{
		this.gclass1056_1 = gclass1056_2;
		this.gclass722_0.ApplyJudgement(genum162_0, gclass1056_2);
		if ((genum162_0 & (GEnum162)520095494) > (GEnum162)0 && this.gclass1095_0.gclass1056_0.double_1 > 0.0)
		{
			GClass567.gclass934_0.list_0.Add(new GStruct84((float)GClass1519.int_4, (float)Math.Min(1.0, this.gclass722_0.gclass729_0.method_2() / this.gclass1095_0.gclass1056_0.double_1)));
		}
	}

	// Token: 0x06002560 RID: 9568 RVA: 0x000D2750 File Offset: 0x000D0950
	private void method_42()
	{
		foreach (GClass1360 gclass in this.list_2)
		{
			gclass.method_15(200, (GEnum264)0, 0);
		}
		this.list_2.Clear();
	}

	// Token: 0x06002561 RID: 9569 RVA: 0x000D27B4 File Offset: 0x000D09B4
	private void method_43()
	{
		if (this.bool_9)
		{
			return;
		}
		if (GClass567.int_2 > 1)
		{
			GClass1367 gclass = new GClass1367(string.Format(GClass1311.smethod_0(GEnum116.Player_RetriesCounting), GClass567.int_2), 14f, new GStruct84(0f, 30f), 1f, false, GStruct88.White);
			gclass.method_53(true);
			gclass.GetTextSize();
			gclass.list_0.Add(new GClass1413(new GStruct84(-20f, 30f), gclass.gstruct84_0, GClass1187.int_2 + 1000, GClass1187.int_2 + 1500, (GEnum264)1));
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + 1000, GClass1187.int_2 + 1500, (GEnum264)0));
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 3500, GClass1187.int_2 + 4500, (GEnum264)0));
			this.gclass1405_8.method_11(gclass);
		}
		if (!GClass1187.bool_15 && this.gclass722_0.ShouldShowBeatmapMessages() && !string.IsNullOrEmpty(this.gclass1051_0.string_17))
		{
			string[] array = this.gclass1051_0.string_17.Split(new char[]
			{
				'\n'
			});
			List<GClass1367> list = new List<GClass1367>();
			GStruct84 gstruct = new GStruct84(0f, -90f);
			int num = 200;
			int num2 = 3800 + array.Length * 800;
			float num3 = 1f;
			foreach (string text in array)
			{
				float num4 = 40f;
				bool flag = true;
				GStruct88 gstruct88_ = GStruct88.White;
				int num5 = 500;
				string string_ = text;
				if (text.Length != 0)
				{
					int num6 = 0;
					if (text[0] == '[')
					{
						try
						{
							string[] array3 = text.Substring(1, text.IndexOf(']') - 1).Split(new char[]
							{
								','
							});
							for (int j = 0; j < array3.Length; j++)
							{
								string[] array4 = array3[j].Split(new char[]
								{
									':'
								});
								if (array4.Length == 2)
								{
									string a = array4[0];
									if (!(a == "size"))
									{
										if (!(a == "bold"))
										{
											if (!(a == "colour"))
											{
												if (!(a == "wait"))
												{
													if (!(a == "time"))
													{
														if (a == "hold")
														{
															num2 = num + int.Parse(array4[1]);
															num6++;
														}
													}
													else
													{
														num = int.Parse(array4[1]);
														num2 = num + 4000 + array.Length * 800;
														num6++;
													}
												}
												else
												{
													num5 = int.Parse(array4[1]);
													num6++;
												}
											}
											else
											{
												string[] array5 = array4[1].Split(new char[]
												{
													'.'
												});
												if (array5.Length == 3)
												{
													gstruct88_ = new GStruct88(byte.Parse(array5[0]), byte.Parse(array5[1]), byte.Parse(array5[2]));
												}
												num6++;
											}
										}
										else
										{
											flag = (array4[1] == "1");
											num6++;
										}
									}
									else
									{
										float.TryParse(array4[1], out num4);
										num6++;
									}
								}
							}
							goto IL_520;
						}
						catch
						{
							goto IL_520;
						}
						IL_37A:
						string_ = text.Substring(text.IndexOf(']') + 1);
						goto IL_38E;
						IL_520:
						if (num6 > 0)
						{
							goto IL_37A;
						}
					}
					IL_38E:
					num += num5;
					num2 += num5;
					GClass1367 gclass2 = new GClass1367(string_, num4, gstruct, 0.87f, false, gstruct88_);
					gclass2.genum263_0 = (GEnum263)1;
					gclass2.method_62(true);
					gclass2.method_53(flag);
					gclass2.genum196_0 = (GEnum196)10;
					gclass2.genum275_0 = GEnum275.Centre;
					gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, (int)((float)num * num3), (int)((float)(num + 500) * num3), (GEnum264)0));
					gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, (int)((float)num2 * num3), (int)((float)(num2 + 500) * num3), (GEnum264)0));
					list.Add(gclass2);
					gclass2 = new GClass1367(string_, num4 * 2f, gstruct, 0.86f, false, gstruct88_);
					gclass2.genum263_0 = (GEnum263)1;
					gclass2.bool_7 = true;
					gclass2.method_62(true);
					gclass2.method_53(flag);
					gclass2.genum196_0 = (GEnum196)10;
					gclass2.genum275_0 = GEnum275.Centre;
					gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.1f, (int)((float)num * num3), (int)((float)(num + 500) * num3), (GEnum264)0));
					gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 0.1f, 0f, (int)((float)num2 * num3), (int)((float)(num2 + 500) * num3), (GEnum264)0));
					list.Add(gclass2);
					num += 200;
					gstruct.Y += 60f * (num4 / 40f);
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				bool flag2 = (k / 2 & 1) == 0;
				bool flag3 = k % 2 == 1;
				GClass1367 gclass3 = list[k];
				float num7 = gclass3.GetTextSize().X * 0.625f / 2f;
				GClass1367 gclass4 = gclass3;
				gclass4.gstruct84_1.Y = gclass4.gstruct84_1.Y - (50f + gstruct.Y / 2f);
				if (flag2)
				{
					gclass3.list_0.Add(new GClass1413(gclass3.gstruct84_1 - new GStruct84(flag3 ? num7 : 50f, 0f), gclass3.gstruct84_1 - new GStruct84(flag3 ? (0f - num7) : -50f, 0f), gclass3.list_0[0].int_0, gclass3.list_0[1].int_1, (GEnum264)0));
				}
				else
				{
					gclass3.list_0.Add(new GClass1413(gclass3.gstruct84_1 - new GStruct84(flag3 ? (0f - num7) : -50f, 0f), gclass3.gstruct84_1 - new GStruct84(flag3 ? num7 : 50f, 0f), gclass3.list_0[0].int_0, gclass3.list_0[1].int_1, (GEnum264)0));
				}
				this.gclass1405_6.method_11(gclass3);
			}
			return;
		}
	}

	// Token: 0x06002562 RID: 9570 RVA: 0x000D2E9C File Offset: 0x000D109C
	private void method_44()
	{
		if (this.gclass722_0.ShouldShowBreakSections())
		{
			GClass1380 gclass = GClass1422.smethod_0(new string[]
			{
				"arrow-warning",
				"play-warningarrow"
			}, (GEnum199)3);
			GStruct88 gstruct88_ = (!GClass651.smethod_20() || !gclass.string_1.Contains("play-")) ? GStruct88.White : GStruct88.Red;
			GStruct84 gstruct84_ = new GStruct84(80f, 100f);
			this.list_0.Add(new GClass1360(gclass, (GEnum196)6, GEnum275.Centre, (GEnum263)1, gstruct84_, 1f, false, gstruct88_, null));
			this.list_0.Add(new GClass1360(gclass, (GEnum196)12, GEnum275.Centre, (GEnum263)1, gstruct84_, 1f, false, gstruct88_, null));
			this.list_0.Add(new GClass1360(gclass, (GEnum196)8, GEnum275.Centre, (GEnum263)1, gstruct84_, 1f, false, gstruct88_, null));
			this.list_0.Add(new GClass1360(gclass, (GEnum196)14, GEnum275.Centre, (GEnum263)1, gstruct84_, 1f, false, gstruct88_, null));
			this.list_0[2].method_44(true);
			this.list_0[3].method_44(true);
		}
	}

	// Token: 0x06002563 RID: 9571 RVA: 0x000D2FA8 File Offset: 0x000D11A8
	internal void method_45(int int_40, int int_41)
	{
		GClass567.GClass704 animations = new GClass567.GClass704();
		animations.gclass1413_0 = new GClass1413(GEnum201.Fade, 1f, 1f, int_41, int_41 + 100, (GEnum264)0)
		{
			bool_0 = true,
			int_2 = 100,
			int_3 = int_40
		};
		animations.gclass1413_1 = new GClass1413(GEnum201.Fade, 0f, 0f, int_41 + 100, int_41 + 200, (GEnum264)0)
		{
			bool_0 = true,
			int_2 = 100,
			int_3 = int_40
		};
		this.list_0.ForEach(delegate(GClass1360 gclass1360_0)
		{
			gclass1360_0.list_0.Add(animations.gclass1413_0);
			gclass1360_0.list_0.Add(animations.gclass1413_1);
		});
	}

	// Token: 0x06002564 RID: 9572 RVA: 0x000D3054 File Offset: 0x000D1254
	private void method_46()
	{
		double num = (double)this.gclass1095_0.list_3[0].int_0;
		double num2 = GClass1519.smethod_86(num);
		double num3 = GClass1519.smethod_87(num, true);
		if (num3 <= 0.0)
		{
			num3 = GClass1519.smethod_87(0.0, true);
		}
		if (num3 <= 0.0)
		{
			return;
		}
		double num4 = num2 - 5.0;
		double num5 = num3;
		if (num5 <= 333.0)
		{
			num5 *= 2.0;
		}
		if (this.gclass1051_0.genum216_0 == (GEnum216)3)
		{
			num5 /= 2.0;
		}
		else if (this.gclass1051_0.genum216_0 == (GEnum216)2)
		{
			num5 *= 2.0;
		}
		num -= num5 * (double)this.gclass1051_0.int_9;
		if (num4 >= num)
		{
			while (num4 > num - num5)
			{
				num4 -= num5;
			}
		}
		int num6 = 1;
		while (num4 < num - num5 / (double)num6)
		{
			num4 += num5;
			double num7 = (double)((float)(num4 - num2)) / num3 % 4.0;
			num6 = ((num7 <= 1.5 || num7 >= 3.5) ? 1 : 2);
		}
		num4 -= num5;
		bool flag = num4 - 4.0 * num5 > 0.0;
		int num8 = (int)num4;
		int num9 = (int)num5;
		bool flag2;
		if (!(flag2 = ((GClass567.gclass934_0.gclass615_0 & GEnum148.Target) > GEnum148.None)) && (!flag || this.gclass1051_0.genum216_0 == (GEnum216)0 || !this.gclass722_0.ShouldPlayCountdown() || GClass1486.gclass1491_41.method_0()))
		{
			if (this.gclass1095_0.list_3[0].int_0 > 6000)
			{
				int int_ = this.gclass1095_0.list_3[0].int_0 - this.gclass1095_0.LeadInPreemptTime - 900;
				int int_2 = 5 + Math.Min(2, this.gclass1095_0.LeadInPreemptTime / 200);
				this.method_45(int_2, int_);
			}
			return;
		}
		this.int_15 = num8 - 6 * num9;
		this.int_16 = num8 - 3 * num9;
		GClass1360 gclass = new GClass1360(GClass1422.smethod_1("ready", (GEnum199)7, null), (GEnum196)10, GEnum275.Centre, (GEnum263)1, new GStruct84(0f, 0f), 0.91f, false, GStruct88.TransparentWhite, null);
		if (!flag2)
		{
			GClass1519.gclass1550_0.method_1(new GClass1537((int)((double)num8 - 5.9 * (double)num9), GClass1519.smethod_47("readys", false, true, (GEnum199)7), 100, false));
		}
		gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num8 - 6 * num9, num8 - 5 * num9, (GEnum264)0));
		if (!GClass651.smethod_20())
		{
			gclass.list_0.Add(new GClass1413(GEnum201.Scale, 3f, 1f, num8 - 6 * num9, num8 - 5 * num9, (GEnum264)0));
			gclass.list_0.Add(new GClass1413(GEnum201.Rotation, -0.4f, 0f, num8 - 6 * num9, num8 - 5 * num9, (GEnum264)0));
		}
		gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num8 - 4 * num9, num8 - 3 * num9, (GEnum264)0));
		gclass.list_0.Add(new GClass1413(GEnum201.Scale, 1f, GClass651.smethod_20() ? 1.2f : 1.8f, num8 - 4 * num9, num8 - 3 * num9, (GEnum264)0));
		GClass1360 gclass2 = new GClass1360(GClass1422.smethod_1("count1", (GEnum199)7, null), (GEnum196)10, GEnum275.Centre, (GEnum263)1, new GStruct84(0f, 0f), 0.88f, false, GStruct88.TransparentWhite, null);
		GClass1360 gclass3 = new GClass1360(GClass1422.smethod_1("count3", (GEnum199)7, null), (GEnum196)10, GClass651.smethod_20() ? GEnum275.Centre : GEnum275.CentreRight, (GEnum263)1, GClass651.smethod_20() ? new GStruct84(0f, 0f) : new GStruct84((float)gclass2.int_7 / -6.8f, 0f), 0.9f, false, GStruct88.TransparentWhite, null);
		GClass1360 gclass4 = new GClass1360(GClass1422.smethod_1("count2", (GEnum199)7, null), (GEnum196)10, GClass651.smethod_20() ? GEnum275.Centre : GEnum275.CentreLeft, (GEnum263)1, GClass651.smethod_20() ? new GStruct84(0f, 0f) : new GStruct84((float)gclass2.int_7 / 6.8f, 0f), 0.89f, false, GStruct88.TransparentWhite, null);
		GClass1360 gclass5 = new GClass1360(GClass1422.smethod_1("go", (GEnum199)7, null), (GEnum196)10, GEnum275.Centre, (GEnum263)1, new GStruct84(0f, 0f), 0.91f, false, GStruct88.TransparentWhite, null);
		if (!flag2)
		{
			if (GClass1519.smethod_47("count3s", false, true, (GEnum199)7) != -1)
			{
				GClass1519.gclass1550_0.method_1(new GClass1537(num8 - 3 * num9, GClass1519.smethod_47("count3s", false, true, (GEnum199)7), 100, false));
				GClass1519.gclass1550_0.method_1(new GClass1537(num8 - 2 * num9, GClass1519.smethod_47("count2s", false, true, (GEnum199)7), 100, false));
				GClass1519.gclass1550_0.method_1(new GClass1537(num8 - num9, GClass1519.smethod_47("count1s", false, true, (GEnum199)7), 100, false));
				GClass1519.gclass1550_0.method_1(new GClass1537(num8, GClass1519.smethod_47("gos", false, true, (GEnum199)7), 100, false));
			}
			else
			{
				GClass1519.gclass1550_0.method_1(new GClass1537(num8 - 3 * num9, GClass1519.smethod_47("count", false, true, (GEnum199)7), 100, false));
				GClass1519.gclass1550_0.method_1(new GClass1537(num8 - 2 * num9, GClass1519.smethod_47("count", false, true, (GEnum199)7), 100, false));
				GClass1519.gclass1550_0.method_1(new GClass1537(num8 - num9, GClass1519.smethod_47("count", false, true, (GEnum199)7), 100, false));
				GClass1519.gclass1550_0.method_1(new GClass1537(num8, GClass1519.smethod_47("count", false, true, (GEnum199)7), 100, false));
			}
		}
		gclass3.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num8 - (int)(3.2 * (double)num9), num8 - 3 * num9, (GEnum264)0));
		gclass4.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num8 - (int)(2.2 * (double)num9), num8 - 2 * num9, (GEnum264)0));
		gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num8 - (int)(1.2 * (double)num9), num8 - num9, (GEnum264)0));
		if (GClass651.smethod_20())
		{
			gclass3.list_0.Add(new GClass1413(GEnum201.Scale, 1.4f, 1f, num8 - (int)(3.2 * (double)num9), num8 - 3 * num9, (GEnum264)0));
			gclass4.list_0.Add(new GClass1413(GEnum201.Scale, 1.4f, 1f, num8 - (int)(2.2 * (double)num9), num8 - 2 * num9, (GEnum264)0));
			gclass2.list_0.Add(new GClass1413(GEnum201.Scale, 1.4f, 1f, num8 - (int)(1.2 * (double)num9), num8 - num9, (GEnum264)0));
			gclass3.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num8 - (int)(2.2 * (double)num9), num8 - (int)(2.0 * (double)num9), (GEnum264)0));
			gclass4.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num8 - (int)(1.2 * (double)num9), num8 - (int)((double)num9), (GEnum264)0));
			gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num8 - (int)(0.2 * (double)num9), num8 - (int)(0.0 * (double)num9), (GEnum264)0));
		}
		else
		{
			gclass3.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num8 - (int)(0.2 * (double)num9), num8 + (int)(0.2 * (double)num9), (GEnum264)0));
			gclass4.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num8 - (int)(0.2 * (double)num9), num8 + (int)(0.2 * (double)num9), (GEnum264)0));
			gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num8 - (int)(0.2 * (double)num9), num8 + (int)(0.2 * (double)num9), (GEnum264)0));
		}
		if (GClass651.smethod_20())
		{
			gclass5.list_0.Add(new GClass1413(GEnum201.Scale, 1.4f, 1f, num8 - (int)(0.6 * (double)num9), num8 + (int)(0.2 * (double)num9), (GEnum264)0));
			gclass5.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num8 - (int)(0.2 * (double)num9), num8, (GEnum264)0));
		}
		else
		{
			gclass5.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num8 - (int)(0.6 * (double)num9), num8, (GEnum264)0));
			GClass1413 gclass6 = new GClass1413(GEnum201.Rotation, -4f, 0f, num8 - (int)(0.6 * (double)num9), num8 + (int)(0.2 * (double)num9), (GEnum264)0);
			gclass6.genum264_0 = (GEnum264)1;
			gclass5.list_0.Add(gclass6);
			gclass6 = new GClass1413(GEnum201.Scale, 0.2f, 1f, num8 - (int)(0.6 * (double)num9), num8 + (int)(0.2 * (double)num9), (GEnum264)0);
			gclass6.genum264_0 = (GEnum264)1;
			gclass5.list_0.Add(gclass6);
		}
		gclass5.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num8 + (int)(0.3 * (double)num9), num8 + num9, (GEnum264)0));
		gclass.bool_10 = true;
		gclass3.bool_10 = true;
		gclass4.bool_10 = true;
		gclass2.bool_10 = true;
		gclass5.bool_10 = true;
		this.gclass1405_4.method_11(gclass);
		this.gclass1405_4.method_11(gclass3);
		this.gclass1405_4.method_11(gclass4);
		this.gclass1405_4.method_11(gclass2);
		this.gclass1405_4.method_11(gclass5);
	}

	// Token: 0x06002565 RID: 9573 RVA: 0x000D3AC4 File Offset: 0x000D1CC4
	private void method_47(object object_0)
	{
		if (GClass1187.genum113_1 != GEnum113.Play)
		{
			return;
		}
		GEnum215 genum215_ = this.gclass1051_0.genum215_0;
		if (genum215_ <= (GEnum215)2)
		{
			if (genum215_ != (GEnum215)0 && genum215_ != (GEnum215)2)
			{
				return;
			}
			this.gclass1051_0.method_78(new GDelegate124(this.method_47));
			if (this.gclass1051_0.bool_5 && !GClass567.bool_21)
			{
				GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.Player_LazerOnlyWarning), 5000, (GEnum197)1);
				return;
			}
		}
		else if (genum215_ != (GEnum215)6)
		{
			if (genum215_ != (GEnum215)7)
			{
				return;
			}
			if (!GClass567.bool_21)
			{
				GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.Player_LovedWarning), 5000, (GEnum197)1);
			}
		}
		else if (!GClass567.bool_21)
		{
			GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.Player_QualifiedWarning), 5000, (GEnum197)1);
			return;
		}
	}

	// Token: 0x06002566 RID: 9574 RVA: 0x000D3B78 File Offset: 0x000D1D78
	private void method_48()
	{
		if (this.gclass1051_0.bool_22 && !GClass567.bool_21 && !GClass1187.bool_15)
		{
			GClass1360 gclass = new GClass1360(GClass1422.smethod_1("epilepsy", (GEnum199)1, null), (GEnum196)10, GEnum275.Centre, (GEnum263)0, GStruct84.Zero, 1f, false, GStruct88.TransparentWhite, null);
			gclass.FadeIn(200, (GEnum264)0, 0);
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 3000, GClass1187.int_2 + 3400, (GEnum264)0));
			this.gclass1405_6.method_11(gclass);
			this.list_2.Add(gclass);
		}
	}

	// Token: 0x06002567 RID: 9575 RVA: 0x000D3C24 File Offset: 0x000D1E24
	protected virtual void LoadGameplay()
	{
		int num = GClass1187.int_2;
		switch (GClass567.smethod_0())
		{
		case GEnum149.Osu:
			if (GClass567.smethod_2())
			{
				this.gclass722_0 = new GClass725(this);
			}
			else
			{
				this.gclass722_0 = new GClass724(this);
			}
			break;
		case GEnum149.Taiko:
			this.gclass722_0 = new GClass723(this);
			break;
		case GEnum149.CatchTheBeat:
			this.gclass722_0 = new GClass727(this);
			break;
		case GEnum149.OsuMania:
			this.gclass722_0 = new GClass726(this);
			break;
		}
		GEnum149 genum = this.gclass1051_0.method_2();
		bool flag = this.gclass1051_0.bool_8;
		this.gclass1051_0.method_63();
		bool flag2 = flag && genum != this.gclass1051_0.method_2();
		GEnum149 genum2 = GClass567.smethod_0();
		if ((genum2 == GEnum149.Osu || genum2 == GEnum149.CatchTheBeat) && GClass1507.smethod_4().int_12 >= 7000 && (GClass942.genum148_0 & GEnum148.ScoreV2) <= GEnum148.None)
		{
			GClass942.genum148_0 |= GEnum148.ScoreV2;
		}
		this.method_127(this.gclass1051_0, true);
		this.gclass1095_0 = this.gclass722_0.gclass1095_0;
		this.method_48();
		if (!GClass1328.smethod_0())
		{
			this.gclass1051_0.dateTime_0 = DateTime.UtcNow;
			if (GClass1187.gclass736_0 != null)
			{
				GClass1187.gclass736_0.method_3();
			}
		}
		else
		{
			this.bool_27 = true;
		}
		this.gclass722_0.ApplyBeatmapSkinPreference();
		bool flag3 = false;
		try
		{
			this.method_50();
		}
		catch (GException25)
		{
			flag3 = true;
		}
		this.gclass1095_0.gclass1118_0 = GClass567.gclass934_0.gclass1118_0;
		this.gclass1095_0.gclass1123_0 = GClass567.gclass934_0.gclass1123_0;
		this.gclass1095_0.gclass1116_0 = GClass567.gclass934_0.gclass1116_0;
		this.gclass1095_0.method_4(this.gclass1051_0, GClass567.gclass934_0.gclass615_0);
		this.gclass1095_0.method_33(false, false);
		if (this.gclass1095_0.int_18 == 0 || (GClass1519.smethod_80() != null && GClass1519.smethod_80().Count == 0))
		{
			base.Initialize();
			this.ReturnToSongSelect();
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.Player_CantLoadBeatmap));
			return;
		}
		foreach (GClass1056 gclass in this.gclass1095_0.list_3)
		{
			if (gclass.int_1 > this.int_17)
			{
				this.int_17 = gclass.int_1;
			}
			if (gclass.int_0 < this.int_18)
			{
				this.int_18 = gclass.int_0;
			}
		}
		this.gclass635_0 = this.gclass1095_0.gclass635_0;
		this.method_53();
		if (GClass1328.smethod_0())
		{
			this.PrepareReplayPlayback();
		}
		this.gclass722_0.Initialize();
		if (!GClass1328.smethod_0())
		{
			this.PrepareReplayPlayback();
		}
		if (GClass1187.gclass736_0 != null)
		{
			this.gclass722_0.gclass717_0.method_2(new GDelegate130(this.method_131));
		}
		this.gclass722_0.SetPlayfieldOpacity(0f);
		this.method_127(this.gclass1051_0, false);
		this.gclass1095_0.method_24(true);
		GClass513.smethod_4(this.gclass1095_0);
		Class58.smethod_2(GClass567.gclass934_0, GClass1507.smethod_4());
		if (GClass1519.gclass1531_0 == null || GClass1519.gclass1531_0.IsDirectStream() || flag3)
		{
			this.ReturnToSongSelect();
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.Player_CantLoadAudio));
			return;
		}
		this.PrepareGameplayEffects();
		if (!this.bool_43 && GClass1328.smethod_0() && !GClass1328.bool_16 && GClass1328.gclass934_0.list_1.Count == 0)
		{
			GClass1187.SetMode(GEnum113.SelectPlay, false);
			GClass1328.smethod_1(false);
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.Player_CantLoadReplay));
			return;
		}
		if (this.bool_43)
		{
			this.gclass722_0.GenerateAutoplayReplay();
			if (GClass567.bool_11 && !GClass1328.smethod_0())
			{
				GClass567.gclass934_0.list_1 = new List<GClass1183>();
				GClass567.gclass934_0.string_1 = GClass1486.gclass1494_23;
			}
			else
			{
				GClass1328.gclass934_0 = GClass567.gclass934_0;
			}
		}
		GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_14), false);
		this.method_44();
		this.method_46();
		this.method_58();
		this.CreateSpectatorList();
		this.bool_25 = this.method_129();
		this.LoadScoreboard();
		this.PrepareBreakIndicators();
		if (GClass1486.gclass1491_79 || GClass1328.smethod_0())
		{
			genum2 = GClass567.smethod_0();
			if (genum2 == GEnum149.Osu || genum2 == GEnum149.CatchTheBeat)
			{
				this.gclass576_0 = new GClass576();
				Class45.smethod_13("keys", "Key overlay", Enum4.CentreRight, this.gclass576_0.Layer, new GStruct84(Class49.WindowWidth, 200f));
			}
		}
		this.method_51();
		this.method_25();
		if (this.gclass532_0 != null)
		{
			this.gclass532_0.method_4();
		}
		if (this.bool_31 && !this.bool_44 && Thread.CurrentThread != GClass1187.thread_0)
		{
			int int_ = ((this.gclass1051_0.genum215_0 == (GEnum215)6) ? 5000 : 1000) - (GClass1187.int_2 - num);
			this.method_49(int_);
		}
		GClass567.bool_21 = false;
		if (flag2)
		{
			GClass934 gclass2 = GClass567.gclass934_0;
			if (gclass2 == null)
			{
				return;
			}
			gclass2.method_17();
		}
	}

	// Token: 0x06002568 RID: 9576 RVA: 0x000D4150 File Offset: 0x000D2350
	private void method_49(int int_40)
	{
		int num = Environment.TickCount + int_40;
		int num2 = int_40;
		while (num2 > 0 && (this.gclass734_0 == null || !this.gclass734_0.IsDisposed))
		{
			Thread.Sleep(Math.Min(20, num2));
			num2 = num - Environment.TickCount;
		}
	}

	// Token: 0x06002569 RID: 9577 RVA: 0x000D4198 File Offset: 0x000D2398
	protected virtual bool HandleBeatmapLoadCompleted(bool bool_69)
	{
		GClass567.<>c__DisplayClass228_0 CS$<>8__locals1;
		CS$<>8__locals1.<>4__this = this;
		GClass1328.int_2 = 0;
		if (!bool_69)
		{
			GClass1187.SetMode(GClass1187.smethod_72(), true);
			GClass1233.smethod_4(GClass1311.smethod_0(GEnum116.Player_CantLoadBeatmap), GStruct88.Red, 5000, null);
			GClass1275.smethod_0(new GClass1274(this.gclass734_0.exception_0));
			return true;
		}
		GClass1187.smethod_82(this.gclass1051_0.string_13);
		GClass567.smethod_7(true);
		this.bool_42 = true;
		if (GClass567.gclass1405_1 != null)
		{
			GClass567.gclass1405_1.list_2.ForEach(new Action<GClass1357>(GClass567.GClass702.Instance.method_2));
		}
		CS$<>8__locals1.modAnimationDelay = 0;
		CS$<>8__locals1.modDepthOffset = 0f;
		CS$<>8__locals1.modPositionX = 30;
		Class49 @class = Class45.smethod_2(Class49.smethod_3("mods", "Mod icons", Enum4.TopRight, new GStruct84(Class49.WindowWidth - (float)CS$<>8__locals1.modPositionX, 94f), true, null));
		@class.bool_9 = true;
		CS$<>8__locals1.modIcons = new Class52(@class, GClass1328.smethod_0() && !Class37.IsOpen);
		Class49.Struct2 @struct = Class49.smethod_6(@class);
		foreach (object obj in Enum.GetValues(typeof(GEnum148)))
		{
			GEnum148 genum = (GEnum148)obj;
			GEnum148 genum2 = GClass567.gclass934_0.gclass615_0;
			GEnum148 genum3 = genum;
			if ((genum2 & genum3) > GEnum148.None && (genum & genum - 1) == GEnum148.None && (genum != GEnum148.DoubleTime || (GClass567.gclass934_0.gclass615_0 & GEnum148.Nightcore) <= GEnum148.None) && (genum != GEnum148.SuddenDeath || (GClass567.gclass934_0.gclass615_0 & GEnum148.Perfect) <= GEnum148.None))
			{
				GClass1413 gclass = new GClass1413(GEnum201.Scale, 2f, 1f, GClass1187.int_2 + CS$<>8__locals1.modAnimationDelay, GClass1187.int_2 + CS$<>8__locals1.modAnimationDelay + 400, (GEnum264)0);
				gclass.genum264_0 = (GEnum264)1;
				GClass1413 item = new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + CS$<>8__locals1.modAnimationDelay, GClass1187.int_2 + CS$<>8__locals1.modAnimationDelay + 400, (GEnum264)0);
				GClass1360 gclass2 = new GClass1360(GClass1422.smethod_1("selection-mod-" + genum.ToString().ToLower(), (GEnum199)7, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84((float)CS$<>8__locals1.modPositionX, 94f), 0.9f + CS$<>8__locals1.modDepthOffset, GClass1328.smethod_0(), GStruct88.TransparentWhite, null);
				if (GClass1328.smethod_0())
				{
					gclass2.bool_1 = true;
					gclass2.method_2(new EventHandler(this.method_104));
					gclass2.int_0 = (int)genum;
					if (genum == GEnum148.Hidden && GClass567.gclass934_0.bool_7)
					{
						gclass2.string_0 = "Hidden: approach circles only";
					}
				}
				else
				{
					gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + CS$<>8__locals1.modAnimationDelay, GClass1187.int_2 + CS$<>8__locals1.modAnimationDelay + 5000, (GEnum264)0));
				}
				gclass2.list_0.Add(item);
				gclass2.list_0.Add(gclass);
				this.gclass1405_8.method_11(gclass2);
				GClass1367 gclass3 = null;
				if ((genum == GEnum148.DoubleTime || genum == GEnum148.Nightcore || genum == GEnum148.HalfTime) && GClass567.gclass934_0.gclass1123_0 != null && Math.Abs(GClass567.gclass934_0.gclass1123_0.Rate - GClass1124.smethod_16(genum, null)) > 0.005)
				{
					GClass1367 gclass4 = new GClass1367(GClass567.gclass934_0.gclass1123_0.method_0(), 12f, new GStruct84((float)CS$<>8__locals1.modPositionX, 118f), 0.9f + CS$<>8__locals1.modDepthOffset, GClass1328.smethod_0(), GStruct88.TransparentWhite);
					gclass4.genum196_0 = (GEnum196)8;
					gclass4.genum275_0 = GEnum275.Centre;
					gclass4.method_62(true);
					if (!GClass1328.smethod_0())
					{
						gclass4.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + CS$<>8__locals1.modAnimationDelay, GClass1187.int_2 + CS$<>8__locals1.modAnimationDelay + 5000, (GEnum264)0));
					}
					gclass4.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + CS$<>8__locals1.modAnimationDelay, GClass1187.int_2 + CS$<>8__locals1.modAnimationDelay + 400, (GEnum264)0));
					this.gclass1405_8.method_11(gclass4);
					gclass3 = gclass4;
				}
				CS$<>8__locals1.modIcons.method_0(gclass2, gclass3);
				CS$<>8__locals1.modAnimationDelay += 500;
				CS$<>8__locals1.modDepthOffset += 1E-05f;
				CS$<>8__locals1.modPositionX += (GClass1328.smethod_0() ? 50 : 10);
			}
		}
		if (GClass567.gclass934_0.gclass1118_0 != null)
		{
			this.method_138("selection-mod-difficultyadjust", GClass567.gclass934_0.gclass1118_0.IsEmpty ? "Difficulty Adjust" : ("Difficulty Adjust: " + GClass567.gclass934_0.gclass1118_0.method_0()), ref CS$<>8__locals1);
		}
		if (GClass567.gclass934_0.bool_6)
		{
			this.method_138("selection-mod-nonotelock", "No Notelock: played with osu!lazer's note lock", ref CS$<>8__locals1);
		}
		if (GClass567.gclass934_0.bool_8 || (GClass1328.smethod_0() && GClass1328.gclass934_0 != null && GClass1328.gclass934_0.bool_8))
		{
			this.method_138("selection-mod-practice", "Practice", ref CS$<>8__locals1);
		}
		if (GClass567.gclass934_0.gclass1116_0 != null)
		{
			GEnum149 genum4 = GClass567.gclass934_0.genum149_0;
			if (GClass567.gclass934_0.gclass1116_0.nullable_0 != null)
			{
				this.method_138("selection-mod-mirror", (genum4 == GEnum149.Taiko) ? "Mirror: dons and kats swapped" : ((genum4 == GEnum149.CatchTheBeat) ? "Mirror: fruits flipped horizontally" : ("Mirror: objects flipped (" + GClass1116.smethod_0(GClass567.gclass934_0.gclass1116_0.nullable_0.Value) + ")")), ref CS$<>8__locals1);
			}
			if (GClass567.gclass934_0.gclass1116_0.gclass1115_0 != null)
			{
				this.method_138("selection-mod-random", (genum4 == GEnum149.Taiko || genum4 == GEnum149.CatchTheBeat) ? string.Concat(new string[]
				{
					"Random: seed ",
					GClass567.gclass934_0.gclass1116_0.gclass1115_0.int_0.ToString(),
					", randomness ",
					GClass567.gclass934_0.gclass1116_0.gclass1115_0.int_4.ToString(),
					"%"
				}) : ("Random: seed " + GClass567.gclass934_0.gclass1116_0.gclass1115_0.int_0.ToString() + ", angle sharpness " + GClass567.gclass934_0.gclass1116_0.gclass1115_0.float_3.ToString("0.0", GClass1187.numberFormatInfo_0)), ref CS$<>8__locals1);
			}
			if (GClass567.gclass934_0.gclass1116_0.genum169_1 == GEnum169.Alternate)
			{
				this.method_138("selection-mod-alternate", "Alternate: the same button cannot be used twice in a row", ref CS$<>8__locals1);
			}
			else if (GClass567.gclass934_0.gclass1116_0.genum169_1 == GEnum169.SingleTap)
			{
				this.method_138("selection-mod-singletap", "Single Tap: only one button can be used", ref CS$<>8__locals1);
			}
		}
		@struct.Dispose();
		CS$<>8__locals1.modIcons.Apply();
		this.gclass722_0.OnModDisplayShown();
		return false;
	}

	// Token: 0x0600256A RID: 9578 RVA: 0x000D48F4 File Offset: 0x000D2AF4
	private void method_50()
	{
		GClass1519.bool_4 = ((GClass567.gclass934_0.gclass615_0 & GEnum148.Nightcore) > GEnum148.None);
		GClass1519.bool_5 = (GClass567.gclass934_0.gclass1123_0 != null && GClass567.gclass934_0.gclass1123_0.AdjustPitch);
		if ((GClass567.gclass934_0.gclass615_0 & GEnum148.DoubleTime) > GEnum148.None)
		{
			GClass1519.smethod_38(GClass1124.smethod_16(GClass567.gclass934_0.gclass615_0, GClass567.gclass934_0.gclass1123_0) * 100.0);
		}
		else if ((GClass567.gclass934_0.gclass615_0 & GEnum148.HalfTime) > GEnum148.None)
		{
			GClass1519.smethod_38(GClass1124.smethod_16(GClass567.gclass934_0.gclass615_0, GClass567.gclass934_0.gclass1123_0) * 100.0);
		}
		this.gclass1531_0 = GClass1519.gclass1531_0;
		if (this.gclass1531_0 != null)
		{
			this.float_1 = this.gclass1531_0.GetVolume();
		}
		if (GClass1519.smethod_98(this.gclass1051_0, false, false, GClass1519.smethod_10() != this.gclass1051_0, false))
		{
			GClass1519.Pause();
		}
		GClass1519.smethod_4();
	}

	// Token: 0x0600256B RID: 9579 RVA: 0x000D4A18 File Offset: 0x000D2C18
	private void method_51()
	{
		if ((!GClass1187.bool_15 || GClass1187.int_7 <= this.gclass1095_0.list_3[0].int_0) && GClass1328.int_2 <= 0)
		{
			return;
		}
		GClass1519.double_2 = (double)this.int_25;
		for (int i = 0; i < this.gclass1095_0.int_18; i++)
		{
			if (this.gclass1095_0.list_3[i].int_1 <= GClass1519.int_4)
			{
				this.gclass1095_0.list_3[i].bool_1 = true;
				this.gclass722_0.gclass729_0.SetHealth(this.gclass1095_0.list_3[i].double_1);
			}
		}
		GClass567.bool_33 = GClass1519.smethod_72().method_2();
	}

	// Token: 0x0600256C RID: 9580 RVA: 0x000D4AE0 File Offset: 0x000D2CE0
	protected void method_52(int int_40)
	{
		if (this.genum99_0 != (GEnum99)6)
		{
			if (this.genum99_0 != (GEnum99)7)
			{
				GClass1519.smethod_97();
				GClass1519.bool_4 = ((GClass567.gclass934_0.gclass615_0 & GEnum148.Nightcore) > GEnum148.None);
				GClass1519.bool_5 = (GClass567.gclass934_0.gclass1123_0 != null && GClass567.gclass934_0.gclass1123_0.AdjustPitch);
				if ((GClass567.gclass934_0.gclass615_0 & GEnum148.DoubleTime) > GEnum148.None)
				{
					GClass1519.smethod_38(GClass1124.smethod_16(GClass567.gclass934_0.gclass615_0, GClass567.gclass934_0.gclass1123_0) * 100.0);
				}
				else if ((GClass567.gclass934_0.gclass615_0 & GEnum148.HalfTime) > GEnum148.None)
				{
					GClass1519.smethod_38(GClass1124.smethod_16(GClass567.gclass934_0.gclass615_0, GClass567.gclass934_0.gclass1123_0) * 100.0);
				}
				GClass1519.smethod_45(100, false);
				if (this.int_25 > int_40)
				{
					GClass1519.smethod_6(-this.int_25, false);
				}
				else
				{
					GClass1519.double_2 = (double)this.int_25;
					GClass1519.smethod_3(int_40, false, false);
				}
				this.bool_41 = true;
				return;
			}
		}
	}

	// Token: 0x0600256D RID: 9581 RVA: 0x000D4C14 File Offset: 0x000D2E14
	private void method_53()
	{
		this.int_24 = 0;
		if (GClass1187.bool_15)
		{
			this.int_24 = GClass1187.int_7;
		}
		else if (GClass1328.smethod_0() && GClass1328.int_2 > 0)
		{
			this.int_24 = GClass1328.int_2 + 5;
		}
		this.int_25 = this.gclass1051_0.int_1;
		this.int_25 = Math.Max(-this.gclass635_0.int_1, this.int_25);
		int num = (GClass567.genum149_0 == GEnum149.OsuMania) ? 1800 : Math.Max(1800, this.gclass1095_0.LeadInPreemptTime);
		int num2 = (this.gclass1095_0.list_3.Count > 0) ? this.gclass1095_0.list_3[0].int_0 : 0;
		this.int_25 = Math.Max(num - num2, this.int_25);
		if (this.gclass1051_0.int_6 > 3 && GClass1519.int_18 >= 0)
		{
			GClass1519.smethod_58(GClass1519.smethod_80()[GClass1519.int_19].genum225_0, false);
		}
		if (this.gclass1051_0.int_14 != 0)
		{
			GClass1233.smethod_1(string.Format(GClass1311.smethod_0(GEnum116.Player_LocalBeatmapOffset), this.gclass1051_0.int_14), 1000, (GEnum197)0);
		}
		GClass1519.smethod_69(true);
	}

	// Token: 0x0600256E RID: 9582 RVA: 0x000D4D5C File Offset: 0x000D2F5C
	protected virtual void PrepareGameplayEffects()
	{
		GClass1422.smethod_4("lighting", (GEnum199)7, true);
		this.gclass1380_0 = GClass1422.smethod_1("star2", (GEnum199)7, null);
		this.gstruct88_0 = GClass651.gclass646_0.Colours["StarBreakAdditive"];
		this.gclass722_0.PreloadJudgementTextures();
	}

	// Token: 0x0600256F RID: 9583 RVA: 0x0001D606 File Offset: 0x0001B806
	protected virtual bool ReturnToSongSelect()
	{
		GClass1187.SetMode(GEnum113.SelectPlay, false);
		return true;
	}

	// Token: 0x06002570 RID: 9584 RVA: 0x00009E06 File Offset: 0x00008006
	protected virtual bool CanFinishLoadingTransition()
	{
		return true;
	}

	// Token: 0x06002571 RID: 9585 RVA: 0x000D4DB0 File Offset: 0x000D2FB0
	internal bool method_54()
	{
		if (this.gclass734_0 == null)
		{
			return false;
		}
		if (this.gclass734_0.bool_1)
		{
			return false;
		}
		this.gclass734_0.Update();
		GClass532 gclass = this.gclass532_0;
		if (gclass != null)
		{
			gclass.Update();
		}
		if (this.gclass1531_0 != null)
		{
			if (this.float_1 > (this.bool_42 ? 0f : 0.4f))
			{
				this.float_1 -= (float)(0.02 * GClass1187.double_0);
			}
			this.gclass1531_0.SetVolume(Math.Max(0f, this.float_1));
		}
		if (this.bool_42 && GClass567.bool_45)
		{
			GClass1187.smethod_71(GClass1187.genum113_1, true, 0);
			this.bool_42 = false;
			return true;
		}
		if (this.bool_42 && this.CanFinishLoadingTransition() && (this.gclass1531_0 == null || this.float_1 <= 0f) && (GClass567.gclass1405_1 == null || GClass567.gclass1405_1.list_2.Count == 0 || GClass567.gclass1405_1.list_2.TrueForAll(new Predicate<GClass1357>(GClass567.GClass702.Instance.method_9))) && (this.gclass532_0 == null || !this.gclass532_0.bool_0) && !Class12.IsOpen)
		{
			this.gclass734_0.method_1();
			GClass567.bool_36 = true;
			GClass1519.bool_3 = true;
			GClass1519.smethod_4();
			if (this.int_25 > this.int_24)
			{
				GClass1519.smethod_6(-this.int_25, true);
			}
			GClass635 gclass2 = this.gclass635_0;
			if (gclass2 != null)
			{
				gclass2.method_24();
			}
			GClass1187.gclass621_0.method_1(new GDelegate130(this.method_55), (GClass1187.bool_15 || GClass1328.smethod_0()) ? 0 : GClass1545.smethod_1(0, 600), false);
		}
		else if (GClass1187.bool_15 && this.int_24 >= this.int_25)
		{
			GClass1519.int_4 = this.int_24;
			GClass1519.int_5 = this.int_24;
		}
		else
		{
			GClass1519.int_4 = -this.int_25;
			GClass1519.int_5 = -this.int_25;
			GClass1378 gclass3 = this.gclass1378_0;
			if (gclass3 != null)
			{
				gclass3.SetProgress((float)((this.int_25 != 0) ? -1 : 0));
			}
		}
		GClass635 gclass4 = this.gclass635_0;
		if (gclass4 != null)
		{
			gclass4.method_11();
		}
		return true;
	}

	// Token: 0x06002572 RID: 9586 RVA: 0x0001D610 File Offset: 0x0001B810
	private void method_55()
	{
		if (this.gclass1531_0 != null && GClass1519.gclass1531_0 != this.gclass1531_0 && this.gclass1531_0.IsDirectStream())
		{
			this.gclass1531_0.Dispose();
		}
		this.method_52(this.int_24);
	}

	// Token: 0x06002573 RID: 9587 RVA: 0x0001D64B File Offset: 0x0001B84B
	internal bool method_56()
	{
		return this.gclass1362_0 != null && this.gclass1362_0.IsHovered();
	}

	// Token: 0x06002574 RID: 9588 RVA: 0x0001D662 File Offset: 0x0001B862
	public static bool smethod_11()
	{
		return GClass567.gclass567_0 != null && GClass567.gclass567_0.int_15 > 0 && GClass1519.int_4 < GClass567.gclass567_0.int_15;
	}

	// Token: 0x06002575 RID: 9589 RVA: 0x000D4FF0 File Offset: 0x000D31F0
	private void method_57(object sender, EventArgs e)
	{
		if (!GClass567.bool_6)
		{
			if (!GClass567.bool_7)
			{
				return;
			}
			this.RequestPauseToggle();
		}
		if (this.list_1 == null)
		{
			return;
		}
		using (List<GClass1360>.Enumerator enumerator = this.list_1.FindAll(new Predicate<GClass1360>(GClass567.GClass702.Instance.method_1)).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass567.GClass705 activation = new GClass567.GClass705();
				activation.gclass1360_0 = enumerator.Current;
				if (GClass1187.gclass1187_0.method_1())
				{
					GClass1187.gclass621_0.method_1(delegate
					{
						activation.gclass1360_0.bool_1 = true;
						activation.gclass1360_0.method_38(GStruct88.White, 100, false, (GEnum264)0);
					}, 500, false);
				}
				else
				{
					activation.gclass1360_0.bool_1 = false;
					activation.gclass1360_0.method_38(GStruct88.DarkGray, 100, false, (GEnum264)0);
				}
			}
		}
	}

	// Token: 0x06002576 RID: 9590 RVA: 0x000D50E4 File Offset: 0x000D32E4
	private void method_58()
	{
		this.gclass1362_0 = new GClass1362(GClass1422.smethod_4("play-skip", (GEnum199)7, true), (GEnum196)8, GEnum275.BottomRight, (GEnum263)0, new GStruct84(0f, 480f), GClass1187.gclass1433_0.method_6() > false, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 153));
		this.gclass1362_0.method_60();
		this.gclass1362_0.method_2(new EventHandler(this.method_64));
		this.gclass1362_0.bool_1 = (this.gclass532_0 == null);
		this.gclass1362_0.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.6f, 1f, 0, 300, (GEnum264)0);
		this.gclass1362_0.float_3 = 0f;
		int num = this.int_15;
		if (this.int_15 == 0)
		{
			int num2 = this.int_15 = GClass1519.int_4;
			num = ((!GClass1519.smethod_74()) ? (this.gclass1095_0.list_3[0].int_0 - 2000) : ((int)((double)this.gclass1095_0.list_3[0].int_0 - GClass1519.smethod_75() * (double)((GClass1519.smethod_75() < 500.0) ? 8 : 4))));
		}
		if (num - Math.Min(this.int_24, -this.int_25) > 1200 + this.gclass1095_0.LeadInPreemptTime)
		{
			this.int_15 = num;
			this.gclass1362_0.FadeIn(400, (GEnum264)0, 0);
			this.gclass1405_10.method_11(this.gclass1362_0);
			this.genum99_0 = (GEnum99)1;
		}
		else
		{
			this.genum99_0 = (GEnum99)2;
			this.int_15 = 0;
		}
		if (GClass1328.smethod_0() && (!GClass1328.bool_16 || GClass1328.int_2 != 0))
		{
			if (GClass567.int_1 > 0)
			{
				this.TrySkip();
			}
		}
		else
		{
			GClass567.gclass934_0.list_1.Insert(0, new GClass1183(0, 256f, -500f, GEnum186.None));
			GClass567.gclass934_0.list_1.Insert(1, new GClass1183(this.int_15 - 1, 256f, -500f, GEnum186.None));
		}
		this.gclass1362_1 = new GClass1362(GClass1422.smethod_4("play-skip", (GEnum199)7, true), (GEnum196)8, GEnum275.BottomRight, (GEnum263)0, new GStruct84(0f, 480f), GClass1187.gclass1433_0.method_6() > false, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 153));
		this.gclass1362_1.method_60();
		this.gclass1362_1.method_2(new EventHandler(this.method_64));
		this.gclass1362_1.bool_1 = false;
		this.gclass1362_1.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.6f, 1f, 0, 300, (GEnum264)0);
		this.gclass1362_1.float_3 = 0f;
		this.gclass1405_10.method_11(this.gclass1362_1);
	}

	// Token: 0x06002577 RID: 9591 RVA: 0x000D53C0 File Offset: 0x000D35C0
	private int method_59()
	{
		GClass634 gclass634_ = GClass635.gclass634_0;
		if (GClass1486.gclass1491_42.method_0() && gclass634_ != null && !GClass1328.smethod_0() && !this.bool_20 && !GClass567.bool_6 && !GClass567.bool_23 && this.bool_41)
		{
			if (GClass1187.genum113_1 == GEnum113.Play)
			{
				int num = GClass1519.int_4;
				int num2 = gclass634_.int_0 - 1000;
				if (num >= gclass634_.int_2 + 500 && num2 - num >= 1500)
				{
					return num2;
				}
				return -1;
			}
		}
		return -1;
	}

	// Token: 0x06002578 RID: 9592 RVA: 0x000D5444 File Offset: 0x000D3644
	private void method_60()
	{
		if (this.gclass1362_1 == null)
		{
			return;
		}
		bool flag;
		if ((flag = (this.method_59() >= 0)) == this.bool_49)
		{
			return;
		}
		this.bool_49 = flag;
		this.gclass1362_1.list_0.Clear();
		this.gclass1362_1.bool_1 = flag;
		if (flag)
		{
			this.gclass1362_1.FadeIn(300, (GEnum264)0, 0);
			return;
		}
		this.gclass1362_1.SetHovered(false);
		this.gclass1362_1.method_15(200, (GEnum264)0, 0);
	}

	// Token: 0x06002579 RID: 9593 RVA: 0x000D54C8 File Offset: 0x000D36C8
	private bool method_61()
	{
		int num = this.method_59();
		if (num < 0)
		{
			return false;
		}
		GClass1519.smethod_27("menuhit", 1f, (GEnum199)3);
		GClass1519.smethod_109();
		GClass1519.smethod_3(num, false, false);
		this.method_60();
		return true;
	}

	// Token: 0x0600257A RID: 9594 RVA: 0x000D5508 File Offset: 0x000D3708
	internal void method_62()
	{
		if (GClass567.bool_6 || GClass567.bool_0 || GClass1328.smethod_0())
		{
			GClass567.smethod_12();
			return;
		}
		if (this.bool_41 && !this.bool_20 && !GClass567.bool_23)
		{
			this.bool_51 = true;
			this.RequestPauseToggle();
			return;
		}
	}

	// Token: 0x0600257B RID: 9595 RVA: 0x0001D68D File Offset: 0x0001B88D
	private void method_63()
	{
		if (!this.bool_51)
		{
			return;
		}
		if (GClass567.bool_6)
		{
			this.bool_51 = false;
			GClass567.smethod_12();
			return;
		}
		if (!this.bool_35)
		{
			this.bool_51 = false;
		}
	}

	// Token: 0x0600257C RID: 9596 RVA: 0x0001D6BB File Offset: 0x0001B8BB
	private static void smethod_12()
	{
		GClass1187.gclass582_0.method_39(false);
		GClass1187.gclass582_0.method_11(true);
	}

	// Token: 0x0600257D RID: 9597 RVA: 0x0001D6D3 File Offset: 0x0001B8D3
	private void method_64(object sender, EventArgs e)
	{
		GClass1187.gclass621_0.method_1(new GDelegate130(this.method_71), GClass1545.smethod_1(0, 300), false);
	}

	// Token: 0x0600257E RID: 9598 RVA: 0x0001D6F8 File Offset: 0x0001B8F8
	internal static void smethod_13()
	{
		if (GClass567.gclass567_0 != null)
		{
			GClass567.int_1 = Math.Max(0, GClass567.int_1) + 1;
		}
	}

	// Token: 0x0600257F RID: 9599 RVA: 0x000D5558 File Offset: 0x000D3758
	internal virtual bool TrySkip()
	{
		if (GClass1187.genum113_1 == GEnum113.Play && !GClass567.bool_6 && !GClass567.bool_23 && this.bool_41)
		{
			if (GClass1519.int_4 < this.int_15 && !this.bool_20)
			{
				if (!GClass567.bool_1)
				{
					if (this.genum99_0 == (GEnum99)1)
					{
						GClass1187.double_7 = 80.0;
						GClass1187.genum102_0 = (GEnum102)1;
						GClass1519.smethod_27("menuhit", 1f, (GEnum199)3);
						this.method_42();
						bool flag = this.method_65();
						bool flag2;
						if (!flag)
						{
							GClass567.bool_1 = true;
							this.gclass1362_0.bool_1 = false;
							this.genum99_0 = (GEnum99)2;
							flag2 = flag;
							if (!flag)
							{
								goto IL_B5;
							}
						}
						else
						{
							flag2 = flag;
							if (!flag)
							{
								goto IL_B5;
							}
						}
						int num = 0;
						goto IL_C5;
						IL_B5:
						num = this.int_15 + GClass1545.smethod_1(-80, 90);
						IL_C5:
						GClass1519.smethod_109();
						GClass1519.smethod_3(num, false, false);
						if (!flag2)
						{
							this.gclass722_0.RecoverHealthForBreak();
						}
						GClass567.int_1--;
						return true;
					}
				}
				return false;
			}
			if ((!this.bool_50 || !this.method_61()) && GClass567.bool_40 && !this.bool_17)
			{
				this.bool_17 = true;
				GClass1519.smethod_27("menuhit", 1f, (GEnum199)3);
				this.method_11();
				this.genum99_0 = (GEnum99)6;
			}
			return true;
		}
		return false;
	}

	// Token: 0x06002580 RID: 9600 RVA: 0x000D569C File Offset: 0x000D389C
	protected bool method_65()
	{
		int num = (this.int_25 < 10000) ? (-this.int_25) : 0;
		return GClass1519.int_4 < num - (GClass1328.smethod_0() ? 50 : 0) && this.int_15 > 6000;
	}

	// Token: 0x06002581 RID: 9601 RVA: 0x000D56E8 File Offset: 0x000D38E8
	private bool method_66(int int_40)
	{
		if (int_40 != 0)
		{
			if (this.int_23 < 0)
			{
				this.int_23 = ((int_40 == -1) ? 2 : ((GClass567.bool_0 > false) ? 1 : 0));
				GClass1380 gclass = GClass1422.smethod_0(new string[]
				{
					"arrow-pause",
					"play-warningarrow"
				}, (GEnum199)3);
				GStruct88 gstruct88_ = (!GClass1187.bool_20 || !gclass.string_1.Contains("play-warningarrow")) ? GStruct88.White : new GStruct88(0, 114, byte.MaxValue);
				GClass1360 gclass2 = new GClass1360(gclass, (GEnum196)10, GEnum275.Centre, (GEnum263)0, new GStruct84(-170f, this.list_1[this.int_23 + 2].gstruct84_1.Y), 1f, true, gstruct88_, null);
				gclass2.float_2 = 0.8f;
				gclass2.method_14(300);
				gclass2.list_0.Add(new GClass1413(GEnum201.MovementX, gclass2.gstruct84_1.X - 170f, gclass2.gstruct84_1.X, GClass1187.int_2, GClass1187.int_2 + 300, (GEnum264)2));
				GClass1413 gclass3 = new GClass1413(GEnum201.MovementX, gclass2.gstruct84_1.X, gclass2.gstruct84_1.X - 45f, GClass1187.int_2 + 300, GClass1187.int_2 + 600, (GEnum264)1);
				gclass3.bool_0 = true;
				gclass3.int_2 = 300;
				gclass3.byte_0 = 101;
				gclass2.list_0.Add(gclass3);
				gclass3 = new GClass1413(GEnum201.MovementX, gclass2.gstruct84_1.X - 45f, gclass2.gstruct84_1.X, GClass1187.int_2 + 600, GClass1187.int_2 + 900, (GEnum264)2);
				gclass3.bool_0 = true;
				gclass3.int_2 = 300;
				gclass3.byte_0 = 102;
				gclass2.list_0.Add(gclass3);
				this.gclass1405_9.method_11(gclass2);
				this.list_3.Add(gclass2);
				gclass2 = new GClass1360(gclass, (GEnum196)10, GEnum275.Centre, (GEnum263)0, new GStruct84(170f, this.list_1[this.int_23 + 2].gstruct84_1.Y), 1f, true, gstruct88_, null);
				gclass2.method_44(true);
				gclass2.float_2 = 0.8f;
				gclass2.method_14(300);
				gclass2.list_0.Add(new GClass1413(GEnum201.MovementX, gclass2.gstruct84_1.X + 170f, gclass2.gstruct84_1.X, GClass1187.int_2, GClass1187.int_2 + 300, (GEnum264)2));
				gclass3 = new GClass1413(GEnum201.MovementX, gclass2.gstruct84_1.X, gclass2.gstruct84_1.X + 45f, GClass1187.int_2 + 300, GClass1187.int_2 + 600, (GEnum264)1);
				gclass3.bool_0 = true;
				gclass3.int_2 = 300;
				gclass3.byte_0 = 201;
				gclass2.list_0.Add(gclass3);
				gclass3 = new GClass1413(GEnum201.MovementX, gclass2.gstruct84_1.X + 45f, gclass2.gstruct84_1.X, GClass1187.int_2 + 600, GClass1187.int_2 + 900, (GEnum264)2);
				gclass3.bool_0 = true;
				gclass3.int_2 = 300;
				gclass3.byte_0 = 202;
				gclass2.list_0.Add(gclass3);
				this.gclass1405_9.method_11(gclass2);
				this.list_3.Add(gclass2);
			}
			else
			{
				GClass1519.smethod_23("pause-hover", 100, (GEnum199)3, false);
				this.int_23 = (GClass567.bool_0 ? ((this.int_23 + int_40 + 1) % 2 + 1) : ((this.int_23 + int_40 + 3) % 3));
				this.list_3.ForEach(delegate(GClass1360 gclass1360_9)
				{
					gclass1360_9.list_0.RemoveAll(new Predicate<GClass1413>(GClass567.GClass702.Instance.method_3));
					gclass1360_9.list_0.Add(new GClass1413(GEnum201.MovementY, gclass1360_9.gstruct84_1.Y, this.list_1[this.int_23 + 2].gstruct84_1.Y, GClass1187.int_2, GClass1187.int_2 + 100, (GEnum264)1));
				});
			}
			return true;
		}
		switch (this.int_23)
		{
		case 0:
			this.gclass1360_2.method_0(true);
			return true;
		case 1:
			this.gclass1360_3.method_0(true);
			return true;
		case 2:
			this.gclass1360_4.method_0(true);
			return true;
		default:
			this.RequestPauseToggle();
			return true;
		}
	}

	// Token: 0x06002582 RID: 9602 RVA: 0x0001D713 File Offset: 0x0001B913
	internal virtual void RequestPauseToggle()
	{
		if (!this.bool_35)
		{
			this.bool_35 = true;
			this.long_0 = (long)GClass1519.int_4;
		}
	}

	// Token: 0x06002583 RID: 9603 RVA: 0x000D5B0C File Offset: 0x000D3D0C
	private void method_67()
	{
		if ((!GClass567.bool_6 && this.bool_4 && (long)GClass1519.int_4 - this.long_0 < 1000L) || !this.bool_35)
		{
			return;
		}
		this.bool_35 = false;
		if (this.gclass1405_2 == null || (GClass567.bool_0 && GClass567.bool_6) || !this.bool_41)
		{
			return;
		}
		if (!GClass1519.bool_2 && !GClass1187.bool_15 && !GClass567.bool_0 && !GClass1328.smethod_0() && !GClass567.bool_23 && !GClass567.bool_6 && !GClass635.bool_1 && this.int_8 != 0 && GClass1519.int_4 - this.int_8 < 1000)
		{
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.Player_WaitBeforePausing));
			return;
		}
		if (this.bool_20)
		{
			this.method_11();
			return;
		}
		GClass567.bool_6 = !GClass567.bool_6;
		this.int_23 = -1;
		GClass567.smethod_7(!GClass567.bool_6);
		if (!GClass567.bool_6)
		{
			GClass567.bool_23 = true;
			GClass1538 gclass = this.gclass1538_0;
			if (gclass != null)
			{
				gclass.Pause();
			}
			this.list_3.ForEach(new Action<GClass1360>(GClass567.GClass702.Instance.method_8));
			this.list_3.Clear();
			if (!GClass1519.bool_2 && !GClass1328.smethod_0() && !(this is GClass568) && !this.gclass722_0.CanResumeWithoutCursorClick() && !GClass567.bool_11 && !GClass567.bool_10 && !this.bool_60)
			{
				if (this.gclass1360_0 == null)
				{
					if (!GClass635.bool_1)
					{
						this.gclass1360_0 = new GClass1364(GClass1422.smethod_1("cursor", (GEnum199)1, null), this.gstruct84_2, 0.99f, true, GStruct88.Orange, 20);
						this.gclass1360_0.genum196_0 = (GEnum196)16;
						this.gclass1360_0.bool_1 = true;
						this.gclass1360_0.string_0 = GClass1311.smethod_0(GEnum116.Player_ClickToResume);
						this.gclass1360_0.float_2 = 1.2f;
						this.gclass1360_0.gclass1413_1 = new GClass1413(GStruct88.Orange, GStruct88.White, 0, 200);
						this.gclass1360_0.method_2(delegate(object sender, EventArgs e)
						{
							if (!this.list_1[0].bool_3)
							{
								((GClass1360)sender).bool_1 = false;
								this.bool_22 = true;
							}
						});
						this.gclass1360_0.object_0 = "pausecursor";
						this.gclass1405_2.method_11(this.gclass1360_0);
						this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("cursor", (GEnum199)1, null), (GEnum196)16, GEnum275.Centre, (GEnum263)0, this.gstruct84_2, 1f, true, GStruct88.Orange, null);
						this.gclass1360_0.object_0 = "pausecursor";
						this.gclass1360_0.bool_7 = true;
						this.gclass1405_2.method_11(this.gclass1360_0);
						GClass1413 gclass2 = new GClass1413(GEnum201.Scale, 1.2f, 3f, GClass1187.int_2, GClass1187.int_2 + 1000, (GEnum264)0);
						gclass2.bool_0 = true;
						this.gclass1360_0.list_0.Add(gclass2);
						gclass2 = new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2, GClass1187.int_2 + 1000, (GEnum264)1);
						gclass2.bool_0 = true;
						this.gclass1360_0.list_0.Add(gclass2);
						this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("unpause", (GEnum199)1, null), (GEnum196)10, GEnum275.Centre, (GEnum263)0, GStruct84.Zero, 0.9f, true, GStruct88.White, null);
						this.gclass1405_2.method_11(this.gclass1360_1);
						this.gclass1360_1.object_0 = "pausecursor";
					}
					else
					{
						this.bool_22 = true;
					}
				}
			}
			else
			{
				this.bool_22 = true;
			}
			if (this.list_1 != null)
			{
				this.list_1[0].method_15((!GClass1187.bool_6) ? 800 : 0, (GEnum264)0, 0);
				this.list_1[1].method_15((!GClass1187.bool_6) ? 800 : 0, (GEnum264)0, 0);
				this.list_1[2].method_15((!GClass1187.bool_6) ? 300 : 0, (GEnum264)0, 0);
				this.list_1[3].method_15((!GClass1187.bool_6) ? 300 : 0, (GEnum264)0, 0);
				if (this.list_1.Count > 4)
				{
					this.list_1[2].bool_1 = false;
					this.list_1[3].bool_1 = false;
					this.list_1[4].bool_1 = false;
					this.list_1[4].method_15((!GClass1187.bool_6) ? 300 : 0, (GEnum264)0, 0);
				}
			}
			return;
		}
		if (this.gclass1538_0 == null)
		{
			this.gclass1538_0 = GClass1519.smethod_28(GClass1519.smethod_47("pause-loop", true, true, (GEnum199)7), 0, 0f, false, 1f, false);
		}
		else
		{
			this.gclass1538_0.Play(true, false);
		}
		if (this.gclass1538_0 != null)
		{
			this.gclass1538_0.method_1(0f);
		}
		if (this.gclass1360_0 == null)
		{
			this.gstruct84_2 = new GStruct84(GClass1614.smethod_18(GClass1328.gstruct84_0.X, 1f, (float)(GClass1187.gclass1433_0.int_0 - 1)), GClass1614.smethod_18(GClass1328.gstruct84_0.Y, 1f, (float)(GClass1187.gclass1433_0.int_1 - 1)));
		}
		this.method_69();
		this.int_8 = GClass1519.int_4;
		foreach (GClass1056 gclass3 in this.gclass1095_0.list_4)
		{
			gclass3.StopHitSounds();
		}
		this.gclass1362_0.bool_1 = false;
		if (!GClass1519.smethod_9())
		{
			GClass1519.smethod_106();
		}
		if (this.list_1 == null)
		{
			this.list_1 = new List<GClass1360>();
			GClass1360 gclass4 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.98f, true, GStruct88.TransparentBlack, null);
			gclass4.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.int_0, (float)GClass1187.gclass1433_0.int_1);
			gclass4.bool_15 = false;
			this.list_1.Add(gclass4);
			string str = "pause-overlay";
			GClass1380 gclass5 = null;
			if (!GClass651.bool_0)
			{
				gclass5 = GClass1422.smethod_1(str + ".jpg", (GEnum199)4, null);
			}
			if (gclass5 == null)
			{
				gclass5 = GClass1422.smethod_1(str, (GEnum199)7, null);
			}
			gclass4 = new GClass1360(gclass5, (GEnum196)10, GEnum275.Centre, (GEnum263)0, GStruct84.Zero, 0.985f, true, GStruct88.TransparentWhite, null);
			this.list_1.Add(gclass4);
			if (GClass1328.smethod_0())
			{
				gclass4 = new GClass1360(GClass1422.smethod_1("menu-nekiosu", (GEnum199)1, null), (GEnum196)10, GEnum275.Centre, (GEnum263)0, GStruct84.Zero, 0.99f, true, new GStruct88(100, 100, 100, 0), null);
				if (GClass1187.bool_6)
				{
					gclass4.method_8(true);
				}
				gclass4.float_2 = 0.6f;
				this.list_1.Add(gclass4);
				GClass567.gclass1367_0 = new GClass1367(string.Empty, 20f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 240f), 1f, true, GStruct88.TransparentWhite);
				if (GClass1187.bool_6)
				{
					GClass567.gclass1367_0.method_8(true);
				}
				GClass567.gclass1367_0.genum275_0 = GEnum275.Centre;
				this.list_1.Add(GClass567.gclass1367_0);
			}
			else
			{
				this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("pause-continue", (GEnum199)7, null), (GEnum196)10, GEnum275.Centre, (GEnum263)0, new GStruct84(0f, -100f), 0.998f, true, GStruct88.TransparentWhite, null);
				this.gclass1360_2.method_34(new EventHandler(GClass567.GClass702.Instance.method_4));
				this.gclass1360_2.method_2(new EventHandler(this.method_72));
				this.gclass1360_2.method_2(new EventHandler(this.method_68));
				this.gclass1360_2.bool_1 = true;
				this.gclass1360_2.gclass1413_1 = new GClass1413(GEnum201.Scale, 1f, 1.1f, 0, 120, (GEnum264)1);
				this.gclass1360_2.gclass1413_1.genum264_0 = (GEnum264)1;
				this.list_1.Add(this.gclass1360_2);
				this.gclass1360_3 = new GClass1360(GClass1422.smethod_1("pause-retry", (GEnum199)7, null), (GEnum196)10, GEnum275.Centre, (GEnum263)0, new GStruct84(0f, 10f), 0.998f, true, GStruct88.TransparentWhite, null);
				this.gclass1360_3.method_34(delegate(object sender, EventArgs e)
				{
					if (GClass1187.gclass1187_0.method_1())
					{
						GClass1519.smethod_26(new string[]
						{
							"pause-retry-hover",
							"pause-hover"
						});
					}
				});
				this.gclass1360_3.object_0 = "retry";
				this.gclass1360_3.method_2(new EventHandler(GClass567.GClass702.Instance.method_5));
				this.gclass1360_3.method_2(new EventHandler(this.method_68));
				this.gclass1360_3.bool_1 = true;
				this.gclass1360_3.gclass1413_1 = new GClass1413(GEnum201.Scale, 1f, 1.1f, 0, 120, (GEnum264)1);
				this.gclass1360_3.gclass1413_1.genum264_0 = (GEnum264)1;
				this.list_1.Add(this.gclass1360_3);
				this.gclass1360_4 = new GClass1360(GClass1422.smethod_1("pause-back", (GEnum199)7, null), (GEnum196)10, GEnum275.Centre, (GEnum263)0, new GStruct84(0f, 120f), 0.998f, true, GStruct88.TransparentWhite, null);
				this.gclass1360_4.method_34(new EventHandler(GClass567.GClass702.Instance.method_6));
				this.gclass1360_4.object_0 = "back";
				this.gclass1360_4.method_2(new EventHandler(GClass567.GClass702.Instance.method_7));
				this.gclass1360_4.method_2(new EventHandler(this.method_68));
				this.gclass1360_4.bool_1 = true;
				this.gclass1360_4.gclass1413_1 = new GClass1413(GEnum201.Scale, 1f, 1.1f, 0, 120, (GEnum264)1);
				this.gclass1360_4.gclass1413_1.genum264_0 = (GEnum264)1;
				this.list_1.Add(this.gclass1360_4);
			}
			this.gclass1405_9.method_13<GClass1360>(this.list_1);
		}
		if (GClass1328.smethod_0())
		{
			this.list_1[0].list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.5f, GClass1187.int_2, GClass1187.int_2 + 500, (GEnum264)0));
			this.list_1[2].FadeIn(500, (GEnum264)0, 0);
			this.list_1[3].FadeIn(500, (GEnum264)0, 0);
			return;
		}
		this.list_1[0].list_0.Clear();
		if (GClass651.smethod_20())
		{
			this.list_1[0].list_0.Add(new GClass1413(GEnum201.Fade, this.list_1[0].float_3, 0.8f, GClass1187.int_2, GClass1187.int_2 + 300, (GEnum264)0));
		}
		else
		{
			this.list_1[0].list_0.Add(new GClass1413(GEnum201.Fade, this.list_1[0].float_3, 0.95f, GClass1187.int_2, GClass1187.int_2 + 300, (GEnum264)0));
		}
		if (!GClass567.bool_0)
		{
			this.list_1[1].FadeIn(300, (GEnum264)0, 0);
			this.list_1[2].FadeIn(300, (GEnum264)0, 0);
		}
		else
		{
			GClass1360 gclass6 = new GClass1360(GClass1422.smethod_1("fail-background", (GEnum199)7, null), (GEnum196)10, GEnum275.Centre, (GEnum263)0, GStruct84.Zero, 0.985f, true, GStruct88.TransparentWhite, null);
			gclass6.float_2 = 768f / (float)gclass6.int_6;
			gclass6.method_14(600);
			this.gclass1405_9.method_11(gclass6);
			GClass1367 gclass7 = new GClass1367(GClass1311.smethod_0(GEnum116.Player_PressToViewReplay) + "\nPress F2 to save replay", 16f, new GStruct84(10f, 10f), 0.987f, true, GStruct88.White);
			gclass7.method_53(true);
			gclass7.method_62(true);
			this.gclass1405_9.method_11(gclass7);
		}
		this.list_1[3].FadeIn(300, (GEnum264)0, 0);
		this.list_1[4].FadeIn(300, (GEnum264)0, 0);
		this.list_1[2].bool_1 = true;
		this.list_1[3].bool_1 = true;
		this.list_1[4].bool_1 = true;
	}

	// Token: 0x06002584 RID: 9604 RVA: 0x000D674C File Offset: 0x000D494C
	internal static void smethod_14(bool bool_69)
	{
		GClass1519.smethod_23("pause-retry-click", 100, (GEnum199)3, false);
		GClass567.bool_21 = true;
		GClass567 gclass = GClass567.gclass567_0;
		if (gclass != null)
		{
			gclass.method_81();
		}
		if (GClass567.gclass567_0 != null)
		{
			GClass567.gclass567_0.genum99_0 = (GEnum99)6;
		}
		if (bool_69)
		{
			GClass567.smethod_13();
			GClass1187.SetMode(GEnum113.Play, true);
			GClass1187.double_7 = 100.0;
			return;
		}
		GClass1187.SetMode(GEnum113.Play, true);
	}

	// Token: 0x06002585 RID: 9605 RVA: 0x000D67B8 File Offset: 0x000D49B8
	private void method_68(object sender, EventArgs e)
	{
		GClass1360 gclass = sender as GClass1360;
		if (gclass != null)
		{
			GClass1360 gclass2 = gclass.Clone();
			gclass2.float_0 += 0.001f;
			gclass2.bool_7 = true;
			gclass2.method_16(400);
			gclass2.bool_0 = false;
			gclass2.method_24(gclass2.float_2 * 1.01f, 400, (GEnum264)0);
			this.gclass1405_9.method_11(gclass2);
		}
	}

	// Token: 0x06002586 RID: 9606 RVA: 0x0001D730 File Offset: 0x0001B930
	private void HandleResumeCursorClicked(object sender, EventArgs e)
	{
		if (!this.list_1[0].bool_3)
		{
			((GClass1360)sender).bool_1 = false;
			this.bool_22 = true;
		}
	}

	// Token: 0x06002587 RID: 9607 RVA: 0x0001D758 File Offset: 0x0001B958
	protected virtual void HideSkipButton()
	{
		this.gclass1362_0.SetHovered(false);
		this.gclass1362_0.bool_1 = false;
		this.gclass1362_0.list_0.Clear();
		this.gclass1362_0.method_15(200, (GEnum264)0, 0);
	}

	// Token: 0x06002588 RID: 9608 RVA: 0x000D6828 File Offset: 0x000D4A28
	private void method_69()
	{
		if (this.gclass1360_0 != null)
		{
			foreach (GClass1357 gclass in this.gclass1405_2.method_15("pausecursor"))
			{
				GClass1360 gclass2 = (GClass1360)gclass;
				gclass2.bool_0 = false;
				gclass2.method_15(40, (GEnum264)0, 0);
			}
			this.gclass1360_0 = null;
			this.gclass1360_1 = null;
		}
		GClass567.bool_23 = false;
		this.bool_22 = false;
	}

	// Token: 0x06002589 RID: 9609 RVA: 0x0001D794 File Offset: 0x0001B994
	private bool method_70(object object_0, EventArgs eventArgs_0)
	{
		if (GClass1187.genum102_0 == (GEnum102)0)
		{
			return false;
		}
		if (GClass1340.smethod_5() == GEnum103.Pressed && GClass1187.genum113_1 == GEnum113.Play && !GClass1486.gclass1491_89 && !GClass1328.smethod_0())
		{
			this.RequestPauseToggle();
			return true;
		}
		return false;
	}

	// Token: 0x0600258A RID: 9610 RVA: 0x000D68B8 File Offset: 0x000D4AB8
	private void method_71()
	{
		this.bool_50 = true;
		try
		{
			this.TrySkip();
		}
		finally
		{
			this.bool_50 = false;
		}
	}

	// Token: 0x0600258B RID: 9611 RVA: 0x0001D7CB File Offset: 0x0001B9CB
	private void method_72(object sender, EventArgs e)
	{
		GClass1519.smethod_27("pause-continue-click", 1f, (GEnum199)3);
		this.RequestPauseToggle();
	}

	// Token: 0x1700023A RID: 570
	// (get) Token: 0x0600258C RID: 9612 RVA: 0x000D68F0 File Offset: 0x000D4AF0
	internal bool CanPracticeSeek
	{
		get
		{
			return GClass567.gclass934_0 != null && GClass567.gclass934_0.bool_8 && !GClass1328.smethod_0() && this.gclass1095_0 != null && this.gclass1095_0.list_3.Count > 0 && GClass567.bool_36 && this.bool_41 && !this.bool_20 && !GClass567.bool_0 && !GClass567.bool_19 && !GClass567.bool_6 && !GClass567.bool_23 && this.genum99_0 != (GEnum99)6 && this.genum99_0 != (GEnum99)7;
		}
	}

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x0600258D RID: 9613 RVA: 0x000090C4 File Offset: 0x000072C4
	internal bool IsPracticeShiftLocked
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600258E RID: 9614 RVA: 0x0001D7E4 File Offset: 0x0001B9E4
	private void method_73()
	{
		this.bool_53 = false;
	}

	// Token: 0x1700023C RID: 572
	// (get) Token: 0x0600258F RID: 9615 RVA: 0x0001D7ED File Offset: 0x0001B9ED
	internal bool IsPracticeHeld
	{
		get
		{
			return this.bool_52 && this.nullable_5 == null;
		}
	}

	// Token: 0x1700023D RID: 573
	// (get) Token: 0x06002590 RID: 9616 RVA: 0x000D697C File Offset: 0x000D4B7C
	internal int? PracticeJumpTime
	{
		get
		{
			GClass934 gclass = GClass567.gclass934_0;
			if (gclass == null)
			{
				return null;
			}
			return gclass.nullable_0;
		}
	}

	// Token: 0x1700023E RID: 574
	// (get) Token: 0x06002591 RID: 9617 RVA: 0x0001D807 File Offset: 0x0001BA07
	internal List<Struct14> PracticeSegmentList
	{
		get
		{
			GClass1051 gclass = GClass1507.smethod_4();
			return Class116.smethod_0((gclass != null) ? gclass.string_8 : null);
		}
	}

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x06002592 RID: 9618 RVA: 0x0001D81F File Offset: 0x0001BA1F
	internal Struct14? ActivePracticeSegment
	{
		get
		{
			if (this.nullable_3 == null)
			{
				return this.nullable_11;
			}
			return this.nullable_10;
		}
	}

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x06002593 RID: 9619 RVA: 0x000D69A4 File Offset: 0x000D4BA4
	internal int? PracticeObjectsEnd
	{
		get
		{
			if (!GClass1328.smethod_0())
			{
				if (GClass567.gclass934_0 != null && GClass567.gclass934_0.bool_8)
				{
					return this.nullable_12;
				}
				return null;
			}
			else
			{
				GClass934 gclass = GClass1328.gclass934_0;
				if (gclass != null && gclass.bool_8 && gclass.nullable_1 != null && this.gclass1095_0 != null)
				{
					int? num = this.nullable_13;
					int? num2 = gclass.nullable_1;
					if (!(num.GetValueOrDefault() == num2.GetValueOrDefault() & num != null == (num2 != null)))
					{
						this.nullable_13 = gclass.nullable_1;
						this.int_30 = this.method_74(gclass.nullable_0.GetValueOrDefault(int.MinValue), gclass.nullable_1.Value);
					}
					return new int?(this.int_30);
				}
				return null;
			}
		}
	}

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x06002594 RID: 9620 RVA: 0x0001D83B File Offset: 0x0001BA3B
	private bool IsPracticeLooping
	{
		get
		{
			return !GClass1328.smethod_0() && this.nullable_11 != null && GClass1486.gclass1491_20.method_0();
		}
	}

	// Token: 0x06002595 RID: 9621 RVA: 0x000D6A84 File Offset: 0x000D4C84
	private static int smethod_15(GClass1056 gclass1056_2)
	{
		GClass1072 gclass = gclass1056_2 as GClass1072;
		if (gclass != null)
		{
			if (gclass.int_15 != -2147483648)
			{
				return gclass.int_15;
			}
		}
		return gclass1056_2.int_0;
	}

	// Token: 0x06002596 RID: 9622 RVA: 0x000D6AB8 File Offset: 0x000D4CB8
	private static int smethod_16(GClass1056 gclass1056_2)
	{
		GClass1072 gclass = gclass1056_2 as GClass1072;
		if (gclass != null)
		{
			if (gclass.int_15 != -2147483648)
			{
				return gclass.int_16;
			}
		}
		return gclass1056_2.int_1;
	}

	// Token: 0x06002597 RID: 9623 RVA: 0x000D6AEC File Offset: 0x000D4CEC
	private int method_74(int int_40, int int_41)
	{
		int num = int.MinValue;
		foreach (GClass1056 gclass in this.gclass1095_0.list_3)
		{
			if (GClass567.smethod_15(gclass) >= int_40 && GClass567.smethod_15(gclass) <= int_41)
			{
				num = Math.Max(num, Math.Max(gclass.int_1, GClass567.smethod_16(gclass)));
			}
		}
		if (num != -2147483648)
		{
			return num;
		}
		return int_41;
	}

	// Token: 0x17000242 RID: 578
	// (get) Token: 0x06002598 RID: 9624 RVA: 0x0001D85D File Offset: 0x0001BA5D
	internal List<int> PracticeCheckpointTimes
	{
		get
		{
			GClass1051 gclass = GClass1507.smethod_4();
			return Class116.Get((gclass != null) ? gclass.string_8 : null);
		}
	}

	// Token: 0x17000243 RID: 579
	// (get) Token: 0x06002599 RID: 9625 RVA: 0x0001D875 File Offset: 0x0001BA75
	internal int PracticeFirstObjectTime
	{
		get
		{
			return this.gclass1095_0.list_3[0].int_0;
		}
	}

	// Token: 0x17000244 RID: 580
	// (get) Token: 0x0600259A RID: 9626 RVA: 0x0001D88D File Offset: 0x0001BA8D
	internal int PracticeLastObjectTime
	{
		get
		{
			return this.gclass1095_0.list_3[this.gclass1095_0.list_3.Count - 1].int_0;
		}
	}

	// Token: 0x17000245 RID: 581
	// (get) Token: 0x0600259B RID: 9627 RVA: 0x000D6B7C File Offset: 0x000D4D7C
	internal bool IsPracticeHoldDown
	{
		get
		{
			GEnum104 genum = GClass1338.smethod_7(GEnum189.PracticeHold);
			return genum != GEnum104.None && GClass1595.smethod_9(genum) && !this.method_75(genum);
		}
	}

	// Token: 0x0600259C RID: 9628 RVA: 0x000D6BA8 File Offset: 0x000D4DA8
	private bool method_75(GEnum104 genum104_0)
	{
		switch (GClass567.smethod_0())
		{
		case GEnum149.Osu:
			return genum104_0 == GClass1338.smethod_7(GEnum189.OsuLeft) || genum104_0 == GClass1338.smethod_7(GEnum189.OsuRight) || genum104_0 == GClass1338.smethod_7(GEnum189.OsuSmoke);
		case GEnum149.Taiko:
			return genum104_0 == GClass1338.smethod_7(GEnum189.TaikoInnerLeft) || genum104_0 == GClass1338.smethod_7(GEnum189.TaikoInnerRight) || genum104_0 == GClass1338.smethod_7(GEnum189.TaikoOuterLeft) || genum104_0 == GClass1338.smethod_7(GEnum189.TaikoOuterRight);
		case GEnum149.CatchTheBeat:
			return genum104_0 == GClass1338.smethod_7(GEnum189.FruitsLeft) || genum104_0 == GClass1338.smethod_7(GEnum189.FruitsRight) || genum104_0 == GClass1338.smethod_7(GEnum189.FruitsDash);
		case GEnum149.OsuMania:
		{
			GClass1095 gclass = this.gclass1095_0;
			if (((gclass != null) ? gclass.gclass1005_0 : null) != null)
			{
				using (List<GClass996>.Enumerator enumerator = this.gclass1095_0.gclass1005_0.list_0.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GClass996 gclass2 = enumerator.Current;
						if (gclass2.method_15() != genum104_0)
						{
							if (gclass2.method_17() != genum104_0)
							{
								continue;
							}
						}
						return true;
					}
					return false;
				}
				bool result;
				return result;
			}
			return false;
		}
		default:
			return false;
		}
	}

	// Token: 0x0600259D RID: 9629 RVA: 0x000D6CB4 File Offset: 0x000D4EB4
	private void method_76()
	{
		if (GClass567.gclass934_0 != null && GClass567.gclass934_0.bool_8 && this.gclass734_0.bool_1)
		{
			if (this.class20_0 == null)
			{
				this.class20_0 = new Class20(this);
			}
			if (this.nullable_7 != null && this.CanPracticeSeek)
			{
				int value = this.nullable_7.Value;
				Struct14? nullable_ = this.nullable_8;
				bool bool_ = this.bool_58;
				this.nullable_7 = null;
				this.nullable_8 = null;
				this.bool_60 = false;
				this.method_83(value, nullable_, true, bool_);
			}
			if (this.gclass934_2 != GClass567.gclass934_0 && this.CanPracticeSeek)
			{
				this.gclass934_2 = GClass567.gclass934_0;
				Struct15? practiceAutoStartPoint = this.PracticeAutoStartPoint;
				string a = GClass567.string_1;
				GClass1051 gclass = GClass1507.smethod_4();
				int? num = (a == ((gclass != null) ? gclass.string_8 : null)) ? GClass567.nullable_14 : null;
				Struct14? nullable_2 = GClass567.nullable_15;
				GClass567.smethod_17();
				if (num != null)
				{
					this.method_83(num.Value, nullable_2, false, nullable_2 == null);
				}
				else if (practiceAutoStartPoint != null)
				{
					this.method_83(practiceAutoStartPoint.Value.int_0, practiceAutoStartPoint.Value.nullable_0, false, practiceAutoStartPoint.Value.nullable_0 == null);
				}
			}
			if (this.nullable_17 != null && GClass1187.int_2 >= this.nullable_17.Value && this.nullable_3 == null)
			{
				this.nullable_17 = null;
				Class58.smethod_2(GClass567.gclass934_0, GClass1507.smethod_4());
			}
			if (this.IsPracticeLooping && !this.bool_52 && this.nullable_3 == null && this.nullable_12 != null && GClass1519.int_4 > this.nullable_12.Value + 200 && this.CanPracticeSeek)
			{
				this.method_86(this.nullable_11.Value);
			}
			bool flag;
			if ((flag = (this.IsPracticeHoldDown && !this.bool_59)) && !this.bool_54 && !this.IsPracticeShiftLocked && this.CanPracticeSeek)
			{
				this.bool_53 = !this.bool_53;
			}
			this.bool_54 = flag;
			if (this.IsPracticeShiftLocked || !this.CanPracticeSeek)
			{
				this.bool_53 = false;
			}
			if (this.bool_53)
			{
				this.nullable_5 = null;
				if (!this.bool_52 || !GClass1519.smethod_9())
				{
					if (!GClass1519.smethod_9())
					{
						GClass1519.smethod_106();
					}
					foreach (GClass1056 gclass2 in this.gclass1095_0.list_4)
					{
						gclass2.StopHitSounds();
					}
					if (!this.bool_52)
					{
						this.nullable_6 = null;
						this.bool_55 = false;
					}
					this.bool_52 = true;
				}
			}
			else if (this.bool_52)
			{
				if (this.bool_56 && this.CanPracticeSeek && this.nullable_3 == null)
				{
					this.bool_56 = false;
					this.method_99(this.nullable_16 ?? (this.nullable_6 ?? GClass1519.int_4), true, null, null, true);
				}
				if (this.nullable_5 == null)
				{
					this.nullable_5 = new int?(GClass1187.int_2 + (this.bool_55 ? 0 : 1000));
				}
				bool flag2 = this.nullable_3 != null || this.nullable_7 != null;
				if ((!this.CanPracticeSeek && !flag2) || (this.CanPracticeSeek && GClass1187.int_2 >= this.nullable_5.Value && !flag2))
				{
					if (this.bool_55)
					{
						this.method_73();
					}
					this.bool_52 = false;
					this.nullable_5 = null;
					this.nullable_6 = null;
					if (this.CanPracticeSeek && GClass1519.smethod_9())
					{
						GClass1519.smethod_106();
					}
				}
			}
			this.class20_0.method_7();
			return;
		}
	}

	// Token: 0x0600259E RID: 9630 RVA: 0x0001D8B6 File Offset: 0x0001BAB6
	private void method_77()
	{
		if (this.class20_0 != null && !GClass567.bool_6 && !GClass567.bool_23)
		{
			this.class20_0.method_13();
		}
	}

	// Token: 0x0600259F RID: 9631 RVA: 0x000D7114 File Offset: 0x000D5314
	private void method_78()
	{
		Class20 @class = this.class20_0;
		if (@class != null)
		{
			@class.Dispose();
		}
		this.class20_0 = null;
		this.nullable_3 = null;
		this.nullable_4 = null;
		this.nullable_7 = null;
		this.nullable_8 = null;
		this.nullable_10 = null;
		this.bool_60 = false;
		this.bool_52 = false;
		this.nullable_5 = null;
		this.bool_53 = false;
	}

	// Token: 0x060025A0 RID: 9632 RVA: 0x000D7198 File Offset: 0x000D5398
	private int method_79(out bool bool_69)
	{
		GClass934 gclass = GClass567.gclass934_0;
		int? num = (gclass != null) ? gclass.nullable_0 : null;
		bool flag = num != null && GClass1519.int_4 < num.Value;
		bool_69 = (this.nullable_3 != null || this.nullable_7 != null || this.nullable_6 != null || flag);
		int? num2 = this.nullable_16;
		if (num2 != null)
		{
			return num2.GetValueOrDefault();
		}
		int? num3 = this.nullable_3;
		if (num3 != null)
		{
			return num3.GetValueOrDefault();
		}
		int? num4 = this.nullable_7;
		if (num4 != null)
		{
			return num4.GetValueOrDefault();
		}
		int? num5 = this.nullable_6;
		if (num5 != null)
		{
			return num5.GetValueOrDefault();
		}
		if (!flag)
		{
			return GClass1519.int_4;
		}
		return num.Value;
	}

	// Token: 0x060025A1 RID: 9633 RVA: 0x000D7278 File Offset: 0x000D5478
	private bool method_80(GEnum104 genum104_0)
	{
		if (genum104_0 == GClass1338.smethod_7(GEnum189.Skip) && this.IsPracticeHeld && !this.bool_59 && this.CanPracticeSeek && !GClass567.bool_6 && GClass567.gclass934_0 != null && GClass567.gclass934_0.bool_8 && !GClass1328.smethod_0() && !this.method_75(genum104_0))
		{
			bool flag;
			this.method_99(this.method_79(out flag), true, null, null, true);
			return true;
		}
		GEnum189 genum = GClass1338.smethod_8(genum104_0, GEnum190.Practice);
		if (genum == GEnum189.None || genum == GEnum189.PracticeHold || GClass567.gclass934_0 == null || !GClass567.gclass934_0.bool_8 || GClass1328.smethod_0() || GClass567.bool_0 || this.bool_20 || this.method_75(genum104_0))
		{
			return false;
		}
		bool flag2;
		if (!(flag2 = GClass567.bool_6) && !this.CanPracticeSeek)
		{
			return false;
		}
		GClass1051 gclass = GClass1507.smethod_4();
		string text = (gclass != null) ? gclass.string_8 : null;
		bool flag3;
		int point = this.method_79(out flag3);
		List<int> list = Class116.Get(text);
		List<Struct14> source = Class116.smethod_0(text);
		Struct14? active = this.ActivePracticeSegment;
		int? num = null;
		Struct14? nullable_ = null;
		switch (genum)
		{
		case GEnum189.PracticePreviousCheckpoint:
		case GEnum189.PracticeNextCheckpoint:
		{
			List<KeyValuePair<int, Struct14?>> list2 = (from keyValuePair_0 in (from int_0 in list
			select new KeyValuePair<int, Struct14?>(int_0, null)).Concat(from struct14_0 in source.Where(new Func<Struct14, bool>(this.method_88))
			select new KeyValuePair<int, Struct14?>(struct14_0.int_0, new Struct14?(struct14_0)))
			orderby keyValuePair_0.Key, ((keyValuePair_0.Value != null) > false) ? 1 : 0
			select keyValuePair_0).ThenBy(delegate(KeyValuePair<int, Struct14?> keyValuePair_0)
			{
				if (keyValuePair_0.Value == null)
				{
					return 0;
				}
				Struct14? @struct;
				return @struct.GetValueOrDefault().int_1;
			}).ToList<KeyValuePair<int, Struct14?>>();
			if (list2.Count == 0)
			{
				GClass567.smethod_19("No checkpoints or segments yet (on the seek bar: a right-click adds a checkpoint, a right-drag a segment)");
				return true;
			}
			bool flag4 = genum == GEnum189.PracticeNextCheckpoint;
			int? checkpointStop = this.method_82(point, list);
			int num2 = (active != null) ? list2.FindIndex((KeyValuePair<int, Struct14?> keyValuePair_0) => keyValuePair_0.Value != null && keyValuePair_0.Value.Value.Equals(active.Value)) : ((checkpointStop != null) ? list2.FindIndex((KeyValuePair<int, Struct14?> keyValuePair_0) => keyValuePair_0.Value == null && keyValuePair_0.Key == checkpointStop.Value) : (flag3 ? list2.FindIndex((KeyValuePair<int, Struct14?> keyValuePair_0) => keyValuePair_0.Value == null && keyValuePair_0.Key == point) : -1));
			int num3;
			if (num2 >= 0)
			{
				num3 = num2 + (flag4 ? 1 : -1);
			}
			else if (flag4)
			{
				num3 = list2.FindIndex((KeyValuePair<int, Struct14?> keyValuePair_0) => keyValuePair_0.Key > point);
			}
			else
			{
				int before = point - (flag3 ? 1 : 1000);
				num3 = list2.FindLastIndex((KeyValuePair<int, Struct14?> keyValuePair_0) => keyValuePair_0.Key <= before);
			}
			if (num3 < 0 || num3 >= list2.Count)
			{
				GClass567.smethod_19(flag4 ? "No later checkpoint or segment" : "No earlier checkpoint or segment");
				return true;
			}
			num = new int?(list2[num3].Key);
			nullable_ = list2[num3].Value;
			break;
		}
		case GEnum189.PracticeLeaveSegment:
		{
			bool result;
			if (result = (Class116.smethod_12(text) != null))
			{
				Class116.smethod_13(text, null);
				GClass567.smethod_19("Plays of this beatmap start from the beginning again");
			}
			if (active == null)
			{
				return result;
			}
			num = new int?(point);
			break;
		}
		case GEnum189.PracticeRename:
			if (this.IsPracticeHeld && this.class20_0 != null && !this.bool_59)
			{
				if (this.class20_0.HoveredSegment != null)
				{
					this.method_93(this.class20_0.HoveredSegment.Value);
				}
				else if (this.class20_0.HoveredCheckpoint != null)
				{
					this.method_92(this.class20_0.HoveredCheckpoint.Value);
				}
				else
				{
					GClass567.smethod_19("Point at a checkpoint or segment on the seek bar to rename it");
				}
				return true;
			}
			return false;
		default:
			return false;
		}
		if (nullable_ != null && !this.method_88(nullable_.Value))
		{
			GClass567.smethod_18(nullable_.Value);
			return true;
		}
		if (num != null && genum != GEnum189.PracticeLeaveSegment)
		{
			GClass567.smethod_19(this.method_91(num.Value, nullable_));
		}
		if (num != null)
		{
			if (flag2)
			{
				this.nullable_7 = new int?(num.Value);
				this.nullable_8 = nullable_;
				this.bool_58 = (nullable_ == null && genum != GEnum189.PracticeLeaveSegment);
				this.bool_52 = true;
				this.nullable_5 = null;
				this.bool_60 = true;
				this.RequestPauseToggle();
			}
			else
			{
				this.method_83(num.Value, nullable_, true, nullable_ == null && genum != GEnum189.PracticeLeaveSegment);
			}
		}
		return true;
	}

	// Token: 0x060025A2 RID: 9634 RVA: 0x0001D8D9 File Offset: 0x0001BAD9
	internal static void smethod_17()
	{
		GClass567.string_1 = null;
		GClass567.nullable_14 = null;
		GClass567.nullable_15 = null;
	}

	// Token: 0x060025A3 RID: 9635 RVA: 0x000D77A8 File Offset: 0x000D59A8
	internal void method_81()
	{
		GClass567.smethod_17();
		if (GClass567.gclass934_0 != null && GClass567.gclass934_0.bool_8 && !GClass1328.smethod_0() && this.gclass734_0.bool_1)
		{
			GClass1051 gclass = GClass1507.smethod_4();
			string text = (gclass != null) ? gclass.string_8 : null;
			bool flag;
			int point = this.method_79(out flag);
			List<int> list = Class116.Get(text);
			Struct14? activePracticeSegment = this.ActivePracticeSegment;
			if (activePracticeSegment != null)
			{
				GClass567.nullable_15 = activePracticeSegment;
				GClass567.nullable_14 = new int?(activePracticeSegment.Value.int_0);
			}
			else
			{
				int? num = this.method_82(point, list);
				GClass567.nullable_14 = ((num != null) ? num : (list.Exists((int int_0) => int_0 <= point) ? new int?(list.FindLast((int int_0) => int_0 <= point)) : null));
			}
			GClass567.string_1 = ((GClass567.nullable_14 != null) ? text : null);
			return;
		}
	}

	// Token: 0x060025A4 RID: 9636 RVA: 0x000D78B8 File Offset: 0x000D5AB8
	private int? method_82(int int_40, List<int> list_7)
	{
		if (this.nullable_9 != null && int_40 <= this.nullable_9.Value + 1000 && list_7.Contains(this.nullable_9.Value))
		{
			return this.nullable_9;
		}
		return null;
	}

	// Token: 0x060025A5 RID: 9637 RVA: 0x000D790C File Offset: 0x000D5B0C
	private void method_83(int int_40, Struct14? nullable_22, bool bool_69 = true, bool bool_70 = false)
	{
		if (nullable_22 != null && !this.method_88(nullable_22.Value))
		{
			GClass567.smethod_18(nullable_22.Value);
			return;
		}
		this.method_99(int_40, true, new int?(Math.Max(0, GClass1486.gclass1493_1.method_5())), nullable_22, bool_69);
		this.nullable_9 = ((!bool_70 || this.nullable_3 == null) ? null : new int?(int_40));
	}

	// Token: 0x17000246 RID: 582
	// (get) Token: 0x060025A6 RID: 9638 RVA: 0x0001D8F7 File Offset: 0x0001BAF7
	internal Struct15? PracticeAutoStartPoint
	{
		get
		{
			GClass1051 gclass = GClass1507.smethod_4();
			return Class116.smethod_12((gclass != null) ? gclass.string_8 : null);
		}
	}

	// Token: 0x060025A7 RID: 9639 RVA: 0x000D7988 File Offset: 0x000D5B88
	internal void method_84(Struct15 struct15_0)
	{
		GClass1051 gclass = GClass1507.smethod_4();
		string text = (gclass != null) ? gclass.string_8 : null;
		Struct15? @struct = Class116.smethod_12(text);
		bool flag;
		if (!(flag = ((@struct == null) ? false : ((struct15_0.nullable_0 != null) ? @struct.Value.method_1(struct15_0.nullable_0.Value) : @struct.Value.method_0(struct15_0.int_0)))) && struct15_0.nullable_0 != null && !this.method_88(struct15_0.nullable_0.Value))
		{
			GClass567.smethod_18(struct15_0.nullable_0.Value);
			return;
		}
		Class116.smethod_13(text, flag ? null : new Struct15?(struct15_0));
		GClass567.smethod_19(flag ? "Plays of this beatmap start from the beginning again" : ("Plays of this beatmap start at " + ((struct15_0.nullable_0 != null) ? ("the segment " + Class20.smethod_3(struct15_0.nullable_0.Value.int_0) + " - " + Class20.smethod_3(struct15_0.nullable_0.Value.int_1)) : Class20.smethod_3(struct15_0.int_0))));
	}

	// Token: 0x060025A8 RID: 9640 RVA: 0x000D7ABC File Offset: 0x000D5CBC
	internal void method_85(int int_40)
	{
		GClass567.smethod_19(this.method_91(int_40, null));
		this.method_83(int_40, null, true, true);
	}

	// Token: 0x060025A9 RID: 9641 RVA: 0x0001D90F File Offset: 0x0001BB0F
	internal void method_86(Struct14 struct14_0)
	{
		if (this.method_88(struct14_0))
		{
			GClass567.smethod_19(this.method_91(struct14_0.int_0, new Struct14?(struct14_0)));
		}
		this.method_83(struct14_0.int_0, new Struct14?(struct14_0), true, false);
	}

	// Token: 0x060025AA RID: 9642 RVA: 0x000D7AF0 File Offset: 0x000D5CF0
	internal void method_87(Struct14 struct14_0)
	{
		Class20.smethod_3(struct14_0.int_0) + " - " + Class20.smethod_3(struct14_0.int_1);
		if (struct14_0.int_1 - struct14_0.int_0 < 1000)
		{
			GClass567.smethod_19("A segment is at least a second long");
			return;
		}
		if (!this.method_88(struct14_0))
		{
			GClass567.smethod_18(struct14_0);
			return;
		}
		GClass1051 gclass = GClass1507.smethod_4();
		GClass567.smethod_19(Class116.smethod_15((gclass != null) ? gclass.string_8 : null, struct14_0) ? (this.method_91(struct14_0.int_0, new Struct14?(struct14_0)) + " added") : "There is a segment like it already");
	}

	// Token: 0x060025AB RID: 9643 RVA: 0x000D7B90 File Offset: 0x000D5D90
	internal bool method_88(Struct14 struct14_0)
	{
		if (this.gclass1095_0 == null)
		{
			return false;
		}
		foreach (GClass1056 gclass1056_ in this.gclass1095_0.list_3)
		{
			if (GClass567.smethod_15(gclass1056_) >= struct14_0.int_0 && GClass567.smethod_15(gclass1056_) <= struct14_0.int_1)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060025AC RID: 9644 RVA: 0x0001D945 File Offset: 0x0001BB45
	private static void smethod_18(Struct14 struct14_0)
	{
		GClass567.smethod_19("There are no notes between " + Class20.smethod_3(struct14_0.int_0) + " and " + Class20.smethod_3(struct14_0.int_1));
	}

	// Token: 0x060025AD RID: 9645 RVA: 0x000D7C10 File Offset: 0x000D5E10
	internal void method_89(int int_40)
	{
		GClass1051 gclass = GClass1507.smethod_4();
		GClass567.smethod_19(Class116.smethod_14((gclass != null) ? gclass.string_8 : null, int_40) ? (this.method_91(int_40, null) + " added") : "There is a checkpoint here already");
	}

	// Token: 0x060025AE RID: 9646 RVA: 0x000D7C5C File Offset: 0x000D5E5C
	internal void method_90(int int_40)
	{
		string str = this.method_91(int_40, null);
		GClass1051 gclass = GClass1507.smethod_4();
		if (Class116.smethod_17((gclass != null) ? gclass.string_8 : null, int_40) != null)
		{
			GClass567.smethod_19(str + " removed");
		}
	}

	// Token: 0x17000247 RID: 583
	// (get) Token: 0x060025AF RID: 9647 RVA: 0x0001D971 File Offset: 0x0001BB71
	internal bool IsPracticeRenaming
	{
		get
		{
			return this.bool_59;
		}
	}

	// Token: 0x060025B0 RID: 9648 RVA: 0x000D7CAC File Offset: 0x000D5EAC
	internal string method_91(int int_40, Struct14? nullable_22)
	{
		GClass1051 gclass = GClass1507.smethod_4();
		string text = (gclass != null) ? gclass.string_8 : null;
		if (nullable_22 == null)
		{
			return Class116.smethod_1(text, int_40) + ": " + Class20.smethod_3(int_40);
		}
		return string.Concat(new string[]
		{
			Class116.smethod_2(text, nullable_22.Value),
			": ",
			Class20.smethod_3(nullable_22.Value.int_0),
			" - ",
			Class20.smethod_3(nullable_22.Value.int_1)
		});
	}

	// Token: 0x060025B1 RID: 9649 RVA: 0x000D7D40 File Offset: 0x000D5F40
	private void method_92(int int_40)
	{
		GClass567.<>c__DisplayClass350_0 CS$<>8__locals1 = new GClass567.<>c__DisplayClass350_0();
		CS$<>8__locals1.time = int_40;
		CS$<>8__locals1.<>4__this = this;
		GClass567.<>c__DisplayClass350_0 CS$<>8__locals2 = CS$<>8__locals1;
		GClass1051 gclass = GClass1507.smethod_4();
		CS$<>8__locals2.beatmapHash = ((gclass != null) ? gclass.string_8 : null);
		this.method_94(this.method_91(CS$<>8__locals1.time, null), Class116.smethod_3(CS$<>8__locals1.beatmapHash, CS$<>8__locals1.time), delegate(string string_0)
		{
			Class116.smethod_5(CS$<>8__locals1.beatmapHash, CS$<>8__locals1.time, string_0);
			GClass567.smethod_19(CS$<>8__locals1.<>4__this.method_91(CS$<>8__locals1.time, null));
		});
	}

	// Token: 0x060025B2 RID: 9650 RVA: 0x000D7DB0 File Offset: 0x000D5FB0
	private void method_93(Struct14 struct14_0)
	{
		GClass567.<>c__DisplayClass351_0 CS$<>8__locals1 = new GClass567.<>c__DisplayClass351_0();
		CS$<>8__locals1.segment = struct14_0;
		CS$<>8__locals1.<>4__this = this;
		GClass567.<>c__DisplayClass351_0 CS$<>8__locals2 = CS$<>8__locals1;
		GClass1051 gclass = GClass1507.smethod_4();
		CS$<>8__locals2.beatmapHash = ((gclass != null) ? gclass.string_8 : null);
		this.method_94(this.method_91(CS$<>8__locals1.segment.int_0, new Struct14?(CS$<>8__locals1.segment)), Class116.smethod_4(CS$<>8__locals1.beatmapHash, CS$<>8__locals1.segment), delegate(string string_0)
		{
			Class116.smethod_6(CS$<>8__locals1.beatmapHash, CS$<>8__locals1.segment, string_0);
			GClass567.smethod_19(CS$<>8__locals1.<>4__this.method_91(CS$<>8__locals1.segment.int_0, new Struct14?(CS$<>8__locals1.segment)));
		});
	}

	// Token: 0x060025B3 RID: 9651 RVA: 0x0001D979 File Offset: 0x0001BB79
	private void method_94(string string_2, string string_3, Action<string> action_0)
	{
		this.bool_59 = true;
		GClass1187.smethod_10(new GClass549(string_2, string_3 ?? string.Empty, action_0, delegate()
		{
			this.bool_59 = false;
			this.bool_54 = this.IsPracticeHoldDown;
			Class20 @class = this.class20_0;
			if (@class == null)
			{
				return;
			}
			@class.method_0();
		}));
	}

	// Token: 0x060025B4 RID: 9652 RVA: 0x0001D9A4 File Offset: 0x0001BBA4
	internal void method_95(Struct14 struct14_0)
	{
		string str = this.method_91(struct14_0.int_0, new Struct14?(struct14_0));
		GClass1051 gclass = GClass1507.smethod_4();
		Class116.smethod_16((gclass != null) ? gclass.string_8 : null, struct14_0);
		GClass567.smethod_19(str + " removed");
	}

	// Token: 0x060025B5 RID: 9653 RVA: 0x0001D9DE File Offset: 0x0001BBDE
	private static void smethod_19(string string_2)
	{
		GClass1233.smethod_1(string_2, 1000, (GEnum197)0);
	}

	// Token: 0x060025B6 RID: 9654 RVA: 0x000D7E28 File Offset: 0x000D6028
	internal void method_96(int int_40)
	{
		this.method_97((this.nullable_16 ?? (this.nullable_3 ?? (this.nullable_6 ?? GClass1519.int_4))) + int_40, false);
	}

	// Token: 0x060025B7 RID: 9655 RVA: 0x000D7E90 File Offset: 0x000D6090
	internal void method_97(int int_40, bool bool_69)
	{
		if (!this.CanPracticeSeek || !this.IsPracticeHeld)
		{
			return;
		}
		int num = Math.Max(this.PracticeFirstObjectTime, Math.Min(this.PracticeLastObjectTime, int_40));
		if (!this.bool_62)
		{
			this.nullable_16 = new int?(num);
			if (this.nullable_3 == null)
			{
				this.method_99(this.PracticeFirstObjectTime, false, null, null, true);
				this.bool_63 = true;
			}
			return;
		}
		if (this.nullable_3 == null && (!bool_69 || Math.Abs(GClass1187.int_2 - this.int_31) >= 40))
		{
			this.nullable_16 = null;
			this.int_31 = GClass1187.int_2;
			if (num != GClass1519.int_4)
			{
				this.method_121(num);
			}
			this.gclass1095_0.RebuildTimeWindowObjects();
			foreach (GClass1056 gclass in this.list_4)
			{
				if (!this.gclass1095_0.list_4.Contains(gclass))
				{
					GClass567.smethod_20(gclass, true);
				}
			}
			this.list_4.Clear();
			foreach (GClass1056 gclass2 in this.gclass1095_0.list_4)
			{
				GClass567.smethod_20(gclass2, GClass567.smethod_16(gclass2) < num);
				this.list_4.Add(gclass2);
			}
			this.nullable_6 = new int?(num);
			this.bool_56 = true;
			GClass567.gclass934_0.nullable_0 = new int?(num);
			GClass567.gclass934_0.nullable_1 = null;
			this.nullable_17 = new int?(GClass1187.int_2 + 300);
			return;
		}
		this.nullable_16 = new int?(num);
	}

	// Token: 0x060025B8 RID: 9656 RVA: 0x000D8090 File Offset: 0x000D6290
	private void method_98()
	{
		this.bool_62 = true;
		this.list_4.Clear();
		foreach (GClass1056 gclass1056_ in this.gclass1095_0.list_3)
		{
			GClass567.smethod_20(gclass1056_, true);
		}
		if (this.nullable_16 != null)
		{
			this.method_97(this.nullable_16.Value, false);
		}
	}

	// Token: 0x060025B9 RID: 9657 RVA: 0x000D8118 File Offset: 0x000D6318
	private static void smethod_20(GClass1056 gclass1056_2, bool bool_69)
	{
		if (gclass1056_2 is GClass1069)
		{
			return;
		}
		gclass1056_2.bool_1 = bool_69;
		foreach (GClass1360 gclass in gclass1056_2.list_1)
		{
			gclass.method_8(bool_69);
		}
		GClass1058 gclass2 = gclass1056_2 as GClass1058;
		if (gclass2 != null && gclass2.gclass1076_0 != null)
		{
			gclass2.gclass1076_0.bool_1 = bool_69;
			foreach (GClass1360 gclass3 in gclass2.gclass1076_0.list_1)
			{
				gclass3.method_8(bool_69);
			}
		}
	}

	// Token: 0x060025BA RID: 9658 RVA: 0x000D81E0 File Offset: 0x000D63E0
	internal void method_99(int int_40, bool bool_69 = false, int? nullable_22 = null, Struct14? nullable_23 = null, bool bool_70 = true)
	{
		if (!this.CanPracticeSeek)
		{
			return;
		}
		if (bool_69 && bool_70)
		{
			this.method_73();
			this.bool_55 = true;
		}
		this.bool_57 = (!bool_69 && this.IsPracticeHeld);
		this.bool_63 = false;
		if (bool_69)
		{
			this.bool_56 = false;
		}
		this.nullable_4 = nullable_22;
		this.nullable_10 = nullable_23;
		this.nullable_9 = null;
		bool flag = this.nullable_3 != null;
		this.nullable_3 = new int?(Math.Max(this.PracticeFirstObjectTime, Math.Min(this.PracticeLastObjectTime, int_40)));
		if (flag)
		{
			return;
		}
		GClass1187.gclass621_0.Schedule(delegate()
		{
			int? num = this.nullable_3;
			int? num2 = this.nullable_4;
			Struct14? nullable_24 = this.nullable_10;
			bool bool_71 = this.bool_57;
			bool bool_72 = this.bool_63;
			this.bool_63 = false;
			this.nullable_3 = null;
			this.nullable_4 = null;
			this.nullable_10 = null;
			if (num != null && this.CanPracticeSeek)
			{
				if (num2 != null)
				{
					if (!GClass1519.smethod_9())
					{
						GClass1519.smethod_106();
					}
					this.bool_52 = true;
					this.nullable_5 = new int?(GClass1187.int_2 + num2.Value);
				}
				this.method_101(num.Value, nullable_24, bool_71, bool_72);
			}
		}, true);
	}

	// Token: 0x060025BB RID: 9659 RVA: 0x000D8290 File Offset: 0x000D6490
	private void method_100(bool bool_69)
	{
		if (bool_69 && !this.bool_64)
		{
			return;
		}
		this.bool_64 = !bool_69;
		this.gclass1095_0.gclass1405_0.bool_4 = (bool_69 && this.gclass1095_0.int_0 < 86400000);
		if (!bool_69)
		{
			this.gclass1095_0.gclass1405_0.method_2();
		}
		if (this.gclass1095_0.gclass1005_0 != null)
		{
			foreach (GClass1005 gclass in this.gclass1095_0.gclass1005_0)
			{
				if (gclass.gclass1405_3 != null)
				{
					gclass.gclass1405_3.bool_4 = bool_69;
					if (!bool_69)
					{
						gclass.gclass1405_3.method_2();
					}
				}
			}
		}
	}

	// Token: 0x060025BC RID: 9660 RVA: 0x000D835C File Offset: 0x000D655C
	private void method_101(int int_40, Struct14? nullable_22, bool bool_69 = false, bool bool_70 = false)
	{
		int num = int_40;
		List<GClass1056> list = this.gclass1095_0.list_3;
		for (int i = 0; i < 16; i++)
		{
			bool flag = false;
			foreach (GClass1056 gclass1056_ in list)
			{
				int num2 = GClass567.smethod_15(gclass1056_);
				int num3 = GClass567.smethod_16(gclass1056_);
				if (num2 < num && num3 >= num && num3 > num2)
				{
					num = num2;
					flag = true;
				}
			}
			if (!flag)
			{
				break;
			}
		}
		foreach (GClass1056 gclass in this.gclass1095_0.list_4)
		{
			gclass.StopHitSounds();
		}
		GClass1519.smethod_109();
		this.gclass1056_0 = null;
		this.method_135(this.gclass1095_0.gclass615_0, num);
		this.method_100(true);
		this.gclass1095_0.method_34(this.gclass1095_0.gclass615_0);
		this.method_102(num, (nullable_22 != null) ? new int?(nullable_22.GetValueOrDefault().int_1) : null);
		if (bool_70)
		{
			this.method_100(false);
		}
		this.gclass1095_0.RebuildTimeWindowObjects();
		this.gclass722_0.OnReplayObjectsRebuilt();
		this.nullable_11 = nullable_22;
		this.nullable_12 = ((nullable_22 != null) ? new int?(this.method_74(num, nullable_22.Value.int_1)) : null);
		this.gclass1095_0.int_15 = 0;
		this.gclass1095_0.int_16 = 0;
		GClass1328.smethod_19();
		GClass967.Reset();
		this.method_126(int.MinValue);
		List<int> list2 = GClass567.gclass934_0.list_2;
		if (list2 != null)
		{
			list2.Clear();
		}
		List<GStruct84> list3 = GClass567.gclass934_0.list_0;
		if (list3 != null)
		{
			list3.Clear();
		}
		this.nullable_0 = null;
		this.int_8 = 0;
		int num4 = Math.Max(0, num - 2000);
		int num5;
		if (!GClass567.bool_18)
		{
			if ((num5 = (GClass1519.bool_2 ? 1 : 0)) == 0)
			{
				goto IL_212;
			}
		}
		else
		{
			num5 = 1;
		}
		GClass567.bool_18 = false;
		GClass1519.smethod_7();
		IL_212:
		List<GClass1183> list4 = GClass567.gclass934_0.list_1;
		if (list4 != null && list4.Count > 2)
		{
			list4.RemoveRange(2, list4.Count - 2);
		}
		if (list4 != null && list4.Count == 2 && list4[1].int_0 >= num4)
		{
			list4[1].int_0 = Math.Max(list4[0].int_0, num4 - 1);
		}
		GClass567.gclass934_0.nullable_0 = new int?(num);
		GClass567.gclass934_0.nullable_1 = ((nullable_22 != null) ? new int?(nullable_22.GetValueOrDefault().int_1) : null);
		this.nullable_17 = (bool_70 ? null : (bool_69 ? new int?(GClass1187.int_2 + 300) : null));
		if (!bool_70 && !bool_69)
		{
			Class58.smethod_2(GClass567.gclass934_0, GClass1507.smethod_4());
		}
		this.bool_56 = bool_69;
		if (this.IsPracticeHeld)
		{
			this.nullable_6 = new int?(num);
			this.bool_55 = true;
		}
		this.method_121(bool_69 ? num : num4);
		if (num5 != 0 && !this.bool_52)
		{
			GClass1519.smethod_108();
		}
		this.bool_62 = false;
		this.list_4.Clear();
		if (bool_70)
		{
			this.method_98();
			return;
		}
		this.nullable_16 = null;
	}

	// Token: 0x060025BD RID: 9661 RVA: 0x000D86EC File Offset: 0x000D68EC
	private void method_102(int int_40, int? nullable_22)
	{
		foreach (GClass1056 gclass in this.gclass1095_0.list_3)
		{
			if (GClass567.smethod_15(gclass) < int_40 || (nullable_22 != null && GClass567.smethod_15(gclass) > nullable_22.Value))
			{
				gclass.bool_1 = true;
				GClass1058 gclass2 = gclass as GClass1058;
				if (gclass2 != null && gclass2.gclass1076_0 != null)
				{
					gclass2.gclass1076_0.bool_1 = true;
				}
				GClass567.smethod_22(gclass);
			}
		}
	}

	// Token: 0x17000248 RID: 584
	// (get) Token: 0x060025BE RID: 9662 RVA: 0x000D878C File Offset: 0x000D698C
	private static int? ReplayPracticeStart
	{
		get
		{
			GClass934 gclass = GClass1328.gclass934_0;
			if (GClass1328.smethod_0() && gclass != null && gclass.bool_8)
			{
				return gclass.nullable_0;
			}
			return null;
		}
	}

	// Token: 0x17000249 RID: 585
	// (get) Token: 0x060025BF RID: 9663 RVA: 0x000D87C4 File Offset: 0x000D69C4
	private static int ReplaySeekFloor
	{
		get
		{
			int? replayPracticeStart = GClass567.ReplayPracticeStart;
			if (replayPracticeStart == null)
			{
				return 0;
			}
			return Math.Max(0, replayPracticeStart.Value - 2000);
		}
	}

	// Token: 0x060025C0 RID: 9664 RVA: 0x000D87F8 File Offset: 0x000D69F8
	private void method_103()
	{
		if (this.bool_61 || GClass567.bool_65 || this.nullable_18 != null || !this.CanControlReplay)
		{
			return;
		}
		this.bool_61 = true;
		if (GClass567.ReplayPracticeStart == null)
		{
			return;
		}
		int replaySeekFloor = GClass567.ReplaySeekFloor;
		this.nullable_19 = null;
		this.method_123(replaySeekFloor);
		this.method_117(replaySeekFloor, true);
	}

	// Token: 0x060025C1 RID: 9665 RVA: 0x000D8864 File Offset: 0x000D6A64
	private void method_104(object sender, EventArgs e)
	{
		GClass1360 gclass = sender as GClass1360;
		if (gclass == null)
		{
			return;
		}
		GEnum148 genum148_ = (GEnum148)gclass.int_0;
		bool flag = gclass.float_3 == 1f;
		if (this.method_105(genum148_, flag))
		{
			if (flag)
			{
				gclass.float_3 = 0.5f;
				return;
			}
			gclass.float_3 = 1f;
		}
	}

	// Token: 0x060025C2 RID: 9666 RVA: 0x000D88B8 File Offset: 0x000D6AB8
	private bool method_105(GEnum148 genum148_0, bool bool_69)
	{
		GEnum148 mod = genum148_0;
		if (mod > GEnum148.HardRock)
		{
			if (mod <= GEnum148.HalfTime)
			{
				if (mod != GEnum148.DoubleTime)
				{
					if (mod != GEnum148.HalfTime)
					{
						return false;
					}
					this.method_111(bool_69 ? (1.0 / GClass1124.smethod_18(GEnum148.HalfTime)) : GClass1124.smethod_18(GEnum148.HalfTime));
					return true;
				}
			}
			else if (mod != GEnum148.Nightcore)
			{
				if (mod == GEnum148.Flashlight)
				{
					if (this.gclass722_0.gclass1360_0 != null)
					{
						if (bool_69)
						{
							this.gclass722_0.gclass1360_0.float_3 = 0.4f;
							if (this.gclass722_0.gclass1360_1 != null)
							{
								this.gclass722_0.gclass1360_1.gstruct88_0 = new GStruct88(0, 0, 0, 120);
							}
						}
						else
						{
							this.gclass722_0.gclass1360_0.float_3 = 1f;
							if (this.gclass722_0.gclass1360_1 != null)
							{
								this.gclass722_0.gclass1360_1.gstruct88_0 = new GStruct88(0, 0, 0, byte.MaxValue);
							}
						}
					}
					return true;
				}
				return false;
			}
			this.method_111(bool_69 ? (1.0 / GClass1124.smethod_18(GEnum148.DoubleTime)) : GClass1124.smethod_18(GEnum148.DoubleTime));
			return true;
		}
		if (mod == GEnum148.Easy || mod == GEnum148.Hidden || mod == GEnum148.HardRock)
		{
			if (GClass567.smethod_0() == GEnum149.Osu && this.gclass1095_0 != null)
			{
				GClass1187.gclass621_0.Schedule(delegate()
				{
					this.method_106(genum148_0, !bool_69);
				}, true);
				return true;
			}
			return false;
		}
		return false;
	}

	// Token: 0x060025C3 RID: 9667 RVA: 0x000D8A50 File Offset: 0x000D6C50
	private void method_106(GEnum148 genum148_0, bool bool_69)
	{
		if (this.gclass1095_0 != null && this.genum99_0 != (GEnum99)6)
		{
			if (this.genum99_0 != (GEnum99)7)
			{
				GEnum148 genum = this.gclass1095_0.gclass615_0;
				genum = (bool_69 ? (genum | genum148_0) : (genum & ~genum148_0));
				if (genum148_0 == GEnum148.HardRock)
				{
					GClass934 gclass = GClass1328.gclass934_0;
					GClass567.smethod_21((gclass != null) ? gclass.list_1 : null);
					if (GClass567.gclass934_0 != null)
					{
						List<GClass1183> list = GClass567.gclass934_0.list_1;
						GClass934 gclass2 = GClass1328.gclass934_0;
						if (list != ((gclass2 != null) ? gclass2.list_1 : null))
						{
							GClass567.smethod_21(GClass567.gclass934_0.list_1);
						}
					}
				}
				if (this.CanControlReplay)
				{
					this.method_116(genum, genum148_0 == GEnum148.Hidden);
					return;
				}
				this.method_125(genum, GClass1519.int_4);
				return;
			}
		}
	}

	// Token: 0x060025C4 RID: 9668 RVA: 0x000D8B10 File Offset: 0x000D6D10
	private static void smethod_21(List<GClass1183> list_7)
	{
		if (list_7 == null)
		{
			return;
		}
		foreach (GClass1183 gclass in list_7)
		{
			gclass.float_1 = 384f - gclass.float_1;
		}
	}

	// Token: 0x060025C5 RID: 9669 RVA: 0x0001D9EC File Offset: 0x0001BBEC
	protected virtual void PrepareReplayPlayback()
	{
		if (!GClass1187.bool_15 && !GClass567.bool_11 && !GClass567.bool_10)
		{
			GClass1328.smethod_1(false);
		}
	}

	// Token: 0x060025C6 RID: 9670 RVA: 0x000D8B70 File Offset: 0x000D6D70
	private void method_107()
	{
		if ((!GClass1328.smethod_0() || (GClass1328.bool_16 && GClass1328.int_2 == 0)) && GClass1519.genum277_0 == (GEnum277)1 && !GClass567.bool_0 && !GClass567.bool_6 && !(this is GClass568) && !GClass567.bool_23)
		{
			GEnum186 genum = GClass1340.smethod_40(GClass1328.bool_3, GClass1328.bool_5, GClass1328.bool_18, GClass1328.bool_20, GClass1595.smethod_9(GClass1338.smethod_7(GEnum189.OsuSmoke)));
			GStruct84 replayCursorPosition = this.gclass722_0.GetReplayCursorPosition();
			if (GClass1328.bool_11 && GClass1328.genum186_0 == genum)
			{
				GEnum186 genum2 = genum;
				if (GClass1328.bool_4)
				{
					genum &= ~GEnum186.Left1;
				}
				if (GClass1328.bool_6)
				{
					genum &= ~GEnum186.Left2;
				}
				if (GClass1328.bool_4)
				{
					genum &= ~GEnum186.Right1;
				}
				if (GClass1328.bool_21)
				{
					genum &= ~GEnum186.Right2;
				}
				if (genum != genum2)
				{
					GClass1183 item = new GClass1183(GClass1519.int_4 - 1, replayCursorPosition.X, replayCursorPosition.Y, genum);
					GClass567.gclass934_0.list_1.Add(item);
				}
			}
			GClass1183 item2 = (GClass567.smethod_0() != GEnum149.OsuMania) ? new GClass1183(GClass1519.int_4, replayCursorPosition.X, replayCursorPosition.Y, genum) : new GClass1183(GClass1519.int_4, (float)GClass1328.smethod_21(), (float)GClass1004.double_0, GEnum186.None);
			this.bool_16 = ((GClass567.bool_3 && GClass1187.bool_4) || this.bool_15 || GClass1328.genum186_0 != genum);
			if (this.gclass722_0.gclass717_0.GetCombo() != this.gclass722_0.gclass717_0.int_2)
			{
				this.gclass722_0.gclass717_0.int_2 = this.gclass722_0.gclass717_0.GetCombo();
				this.bool_16 = true;
			}
			this.bool_16 |= this.gclass722_0.ShouldProcessHitInput();
			GClass1328.genum186_0 = genum;
			if (GClass1187.bool_4 || this.bool_16)
			{
				GClass567.gclass934_0.list_1.Add(item2);
				this.bool_15 = false;
			}
			return;
		}
	}

	// Token: 0x1700024A RID: 586
	// (get) Token: 0x060025C7 RID: 9671 RVA: 0x0001DA09 File Offset: 0x0001BC09
	internal bool IsReplayViewerPaused
	{
		get
		{
			return this.bool_67;
		}
	}

	// Token: 0x1700024B RID: 587
	// (get) Token: 0x060025C8 RID: 9672 RVA: 0x0001DA11 File Offset: 0x0001BC11
	internal double ReplayUserRate
	{
		get
		{
			return this.double_1;
		}
	}

	// Token: 0x1700024C RID: 588
	// (get) Token: 0x060025C9 RID: 9673 RVA: 0x0001DA19 File Offset: 0x0001BC19
	internal int ReplayEndTime
	{
		get
		{
			return this.int_17;
		}
	}

	// Token: 0x1700024D RID: 589
	// (get) Token: 0x060025CA RID: 9674 RVA: 0x000D8D60 File Offset: 0x000D6F60
	internal bool CanControlReplay
	{
		get
		{
			return GClass1328.smethod_0() && !GClass1328.bool_16 && GClass1328.gclass934_0 != null && GClass1328.gclass934_0.list_1 != null && GClass1328.gclass934_0.list_1.Count > 1 && this.gclass1095_0 != null && GClass567.bool_36 && this.bool_41 && !this.bool_20 && !GClass567.bool_0 && !GClass567.bool_6 && !GClass1519.bool_2 && this.genum99_0 != (GEnum99)6 && this.genum99_0 != (GEnum99)7;
		}
	}

	// Token: 0x060025CB RID: 9675 RVA: 0x000D8DEC File Offset: 0x000D6FEC
	private void method_108()
	{
		if (!GClass1328.smethod_0())
		{
			return;
		}
		if (this.CanControlReplay)
		{
			this.method_112();
		}
		this.method_103();
		if (this.bool_67 && !GClass1519.smethod_9())
		{
			this.bool_67 = false;
		}
		GClass934 gclass = GClass1328.gclass934_0;
		List<GClass1183> list = (gclass != null) ? gclass.list_1 : null;
		int num = GClass1328.int_1;
		bool flag = list == null || num >= list.Count - 1;
		if (GClass567.bool_65 && (flag || list[num + 1].int_0 > this.int_34))
		{
			GClass567.bool_65 = false;
			this.method_120();
			if (!GClass1519.smethod_9() && Math.Abs(GClass1519.int_7 - GClass1519.int_8 - this.int_34) > 40)
			{
				int num2 = GClass1519.int_4;
				this.method_121(this.int_34);
				GClass1519.int_4 = num2;
			}
		}
		if (!GClass567.bool_65 && GClass567.bool_66 && (flag || GClass1519.smethod_9() || GClass1519.int_7 - GClass1519.int_8 - list[num].int_0 <= 40))
		{
			GClass567.bool_66 = false;
		}
	}

	// Token: 0x060025CC RID: 9676 RVA: 0x000D8F00 File Offset: 0x000D7100
	internal void method_109()
	{
		if (!this.CanControlReplay)
		{
			return;
		}
		if (this.bool_67)
		{
			this.bool_67 = false;
			if (GClass1519.smethod_9())
			{
				GClass1519.smethod_106();
				return;
			}
		}
		else
		{
			if (!GClass1519.smethod_9())
			{
				GClass1519.smethod_106();
			}
			this.bool_67 = true;
			foreach (GClass1056 gclass in this.gclass1095_0.list_4)
			{
				gclass.StopHitSounds();
			}
		}
	}

	// Token: 0x060025CD RID: 9677 RVA: 0x000D8F90 File Offset: 0x000D7190
	internal void method_110(double double_2)
	{
		double_2 = Math.Max(0.1, Math.Min(2.0, Math.Round(double_2 * 100.0) / 100.0));
		if (Math.Abs(double_2 - this.double_1) >= 0.001 && GClass1328.smethod_0())
		{
			this.double_1 = double_2;
			this.method_112();
			return;
		}
	}

	// Token: 0x1700024E RID: 590
	// (get) Token: 0x060025CE RID: 9678 RVA: 0x000D9004 File Offset: 0x000D7204
	private double ReplayModRate
	{
		get
		{
			double num = this.nullable_20.GetValueOrDefault();
			if (this.nullable_20 == null)
			{
				num = GClass1124.smethod_16(GClass567.gclass934_0.gclass615_0, GClass567.gclass934_0.gclass1123_0);
				this.nullable_20 = new double?(num);
				return num;
			}
			return num;
		}
	}

	// Token: 0x060025CF RID: 9679 RVA: 0x0001DA21 File Offset: 0x0001BC21
	internal void method_111(double double_2)
	{
		this.nullable_20 = new double?(this.ReplayModRate * double_2);
		this.method_112();
	}

	// Token: 0x060025D0 RID: 9680 RVA: 0x000D9058 File Offset: 0x000D7258
	private void method_112()
	{
		double num = 100.0 * this.ReplayModRate * this.double_1;
		if (Math.Abs(GClass1519.smethod_37() - num) > 0.01)
		{
			GClass1519.smethod_38(num);
		}
	}

	// Token: 0x060025D1 RID: 9681 RVA: 0x000D909C File Offset: 0x000D729C
	internal void method_113(double double_2)
	{
		int num = this.nullable_18 ?? (GClass567.bool_65 ? this.int_34 : GClass1519.int_4);
		this.method_114(num + (int)Math.Round(double_2 * 1000.0));
	}

	// Token: 0x060025D2 RID: 9682 RVA: 0x0001DA3C File Offset: 0x0001BC3C
	internal void method_114(int int_40)
	{
		if (!this.CanControlReplay)
		{
			return;
		}
		this.method_118(Math.Max(GClass567.ReplaySeekFloor, Math.Min(int_40, this.int_17)));
	}

	// Token: 0x060025D3 RID: 9683 RVA: 0x000D90F0 File Offset: 0x000D72F0
	internal void method_115(int int_40)
	{
		if (!this.CanControlReplay || GClass567.bool_65 || this.nullable_18 != null)
		{
			return;
		}
		if (!this.bool_67)
		{
			this.method_109();
		}
		List<GClass1183> list = GClass1328.gclass934_0.list_1;
		int num = GClass1328.int_1;
		if (int_40 > 0)
		{
			int num2 = num + 1;
			while (num2 < list.Count - 1 && list[num2].int_0 <= list[num].int_0)
			{
				num2++;
			}
			if (num2 < list.Count && list[num2].int_0 <= this.int_17)
			{
				this.method_118(list[num2].int_0);
				return;
			}
			return;
		}
		else
		{
			int num3 = num - 1;
			while (num3 > 0 && list[num3].int_0 >= list[num].int_0)
			{
				num3--;
			}
			if (num3 < 0)
			{
				return;
			}
			this.method_118(Math.Max(0, list[num3].int_0));
			return;
		}
	}

	// Token: 0x060025D4 RID: 9684 RVA: 0x000D91EC File Offset: 0x000D73EC
	private void method_116(GEnum148 genum148_0, bool bool_69)
	{
		int int_ = GClass567.bool_65 ? this.int_34 : GClass1519.int_4;
		int int_2 = this.method_122(int_);
		this.nullable_19 = null;
		this.method_124(int_2, genum148_0);
		if (!bool_69)
		{
			this.list_5.RemoveRange(this.int_35, this.list_5.Count - this.int_35);
		}
		this.int_34 = int_;
		GClass567.bool_65 = true;
		GClass567.bool_66 = true;
	}

	// Token: 0x060025D5 RID: 9685 RVA: 0x0001DA63 File Offset: 0x0001BC63
	private void method_117(int int_40, bool bool_69)
	{
		this.int_34 = int_40;
		GClass567.bool_65 = true;
		GClass567.bool_66 = bool_69;
		this.method_121(int_40);
	}

	// Token: 0x060025D6 RID: 9686 RVA: 0x000D9264 File Offset: 0x000D7464
	private void method_118(int int_40)
	{
		if (GClass567.ReplayPracticeStart != null)
		{
			int_40 = Math.Max(int_40, GClass567.ReplaySeekFloor);
		}
		bool flag = this.nullable_18 != null;
		this.nullable_18 = new int?(int_40);
		if (flag)
		{
			return;
		}
		GClass1187.gclass621_0.Schedule(delegate()
		{
			int? num = this.nullable_18;
			this.nullable_18 = null;
			if (num == null || !this.CanControlReplay)
			{
				return;
			}
			int num2 = GClass1328.gclass934_0.list_1[GClass1328.int_1].int_0;
			if (num.Value >= num2)
			{
				this.method_117(num.Value, num.Value - num2 > 150);
				return;
			}
			this.nullable_19 = null;
			foreach (GStruct116 gstruct in GClass567.gclass934_0.list_5)
			{
				if (gstruct.int_1 > num.Value)
				{
					break;
				}
				this.nullable_19 = new GStruct116?(gstruct);
			}
			this.method_123(this.method_122(num.Value));
			this.method_117(num.Value, true);
		}, true);
	}

	// Token: 0x060025D7 RID: 9687 RVA: 0x000D92C0 File Offset: 0x000D74C0
	internal void method_119(GEnum162 genum162_0, GClass1056 gclass1056_2)
	{
		if (!GClass1328.smethod_0() || GClass1328.bool_16 || this.bool_68)
		{
			return;
		}
		int[] array = new int[]
		{
			GClass1519.int_4,
			gclass1056_2.int_0,
			(int)genum162_0
		};
		if (this.int_35 >= this.list_5.Count)
		{
			this.list_5.Add(array);
			this.int_35 = this.list_5.Count;
			return;
		}
		List<int[]> list = this.list_5;
		int num = this.int_35;
		this.int_35 = num + 1;
		int[] array2 = list[num];
		if (array2[0] == array[0] && array2[1] == array[1] && array2[2] == array[2])
		{
			return;
		}
		this.bool_68 = true;
		GClass1058 gclass = gclass1056_2 as GClass1058;
		GClass1183 gclass1183_ = GClass1328.gclass1183_0;
		string[] array3 = new string[67];
		array3[0] = "Replay rewind diverged: expected [time ";
		array3[1] = array2[0].ToString();
		array3[2] = ", object ";
		array3[3] = array2[1].ToString();
		array3[4] = ", result ";
		array3[5] = array2[2].ToString();
		array3[6] = "] got [time ";
		array3[7] = array[0].ToString();
		array3[8] = ", object ";
		array3[9] = array[1].ToString();
		array3[10] = ", result ";
		array3[11] = array[2].ToString();
		array3[12] = "] | target ";
		array3[13] = this.int_34.ToString();
		array3[14] = ", clean point ";
		array3[15] = this.int_36.ToString();
		array3[16] = ", catching up ";
		array3[17] = GClass567.bool_65.ToString();
		array3[18] = ", viewer paused ";
		array3[19] = this.bool_67.ToString();
		array3[20] = " | frame ";
		array3[21] = GClass1328.int_1.ToString();
		array3[22] = " t=";
		array3[23] = ((gclass1183_ == null) ? 0 : gclass1183_.int_0).ToString();
		array3[24] = " buttons ";
		array3[25] = ((gclass1183_ == null) ? "-" : gclass1183_.genum186_0.ToString());
		array3[26] = " cursor ";
		int num2 = 27;
		GStruct84 gstruct = GClass1328.gstruct84_1;
		array3[num2] = gstruct.ToString();
		array3[28] = " | left ";
		array3[29] = GClass1328.genum103_0.ToString();
		array3[30] = "/";
		array3[31] = GClass1328.bool_8.ToString();
		array3[32] = " right ";
		array3[33] = GClass1328.genum103_5.ToString();
		array3[34] = "/";
		array3[35] = GClass1328.bool_23.ToString();
		array3[36] = " held ";
		array3[37] = GClass1340.bool_2.ToString();
		array3[38] = " pressed ";
		array3[39] = GClass1340.bool_1.ToString();
		array3[40] = " buttons ";
		array3[41] = GClass1340.mouseButtons_2.ToString();
		array3[42] = " last ";
		array3[43] = GClass1340.mouseButtons_0.ToString();
		array3[44] = " previous ";
		array3[45] = GClass1340.mouseButtons_1.ToString();
		array3[46] = " | object type ";
		array3[47] = gclass1056_2.GetType().Name;
		array3[48] = " ";
		int num3 = 49;
		num = gclass1056_2.int_0;
		array3[num3] = num.ToString();
		array3[50] = "-";
		int num4 = 51;
		num = gclass1056_2.int_1;
		array3[num4] = num.ToString();
		array3[52] = " at ";
		int num5 = 53;
		gstruct = gclass1056_2.gstruct84_0;
		array3[num5] = gstruct.ToString();
		array3[54] = " judged ";
		int num6 = 55;
		bool flag = gclass1056_2.bool_1;
		array3[num6] = flag.ToString();
		int num7 = 56;
		string text;
		if (gclass != null)
		{
			string[] array4 = new string[8];
			array4[0] = " tracking ";
			int num8 = 1;
			flag = gclass.bool_16;
			array4[num8] = flag.ToString();
			array4[2] = " head judged ";
			array4[3] = gclass.IsHeadJudged().ToString();
			array4[4] = " collected ";
			int num9 = 5;
			num = gclass.int_19;
			array4[num9] = num.ToString();
			array4[6] = " missed ";
			int num10 = 7;
			num = gclass.int_22;
			array4[num10] = num.ToString();
			text = string.Concat(array4);
		}
		else
		{
			text = string.Empty;
		}
		array3[num7] = text;
		array3[57] = " | window ";
		array3[58] = this.gclass1095_0.list_4.Count.ToString();
		array3[59] = " objects, hit windows ";
		int num11 = 60;
		num = this.gclass1095_0.int_3;
		array3[num11] = num.ToString();
		array3[61] = "/";
		int num12 = 62;
		num = this.gclass1095_0.int_2;
		array3[num12] = num.ToString();
		array3[63] = "/";
		int num13 = 64;
		num = this.gclass1095_0.int_1;
		array3[num13] = num.ToString();
		array3[65] = ", radius ";
		int num14 = 66;
		float num15 = this.gclass1095_0.float_0;
		array3[num14] = num15.ToString();
		GClass1479.smethod_4(string.Concat(array3), GEnum206.Runtime, (GEnum245)2);
	}

	// Token: 0x060025D8 RID: 9688 RVA: 0x000D97F0 File Offset: 0x000D79F0
	private void method_120()
	{
		if (this.nullable_19 == null)
		{
			return;
		}
		GStruct116 value = this.nullable_19.Value;
		this.nullable_19 = null;
		if (value.int_1 >= GClass1519.int_4)
		{
			return;
		}
		if (value.ushort_1 != GClass567.gclass934_0.ushort_1 || value.ushort_0 != GClass567.gclass934_0.ushort_0 || value.ushort_2 != GClass567.gclass934_0.ushort_2 || value.ushort_5 != GClass567.gclass934_0.ushort_5)
		{
			GClass1479.smethod_4(string.Concat(new string[]
			{
				"Replay rewind mismatch at ",
				this.int_34.ToString(),
				" ms (frame ",
				GClass1328.int_1.ToString(),
				"): expected 300/100/50/miss ",
				value.ushort_1.ToString(),
				"/",
				value.ushort_0.ToString(),
				"/",
				value.ushort_2.ToString(),
				"/",
				value.ushort_5.ToString(),
				" (recorded at ",
				value.int_1.ToString(),
				"), got ",
				GClass567.gclass934_0.ushort_1.ToString(),
				"/",
				GClass567.gclass934_0.ushort_0.ToString(),
				"/",
				GClass567.gclass934_0.ushort_2.ToString(),
				"/",
				GClass567.gclass934_0.ushort_5.ToString()
			}), GEnum206.Runtime, (GEnum245)2);
		}
	}

	// Token: 0x060025D9 RID: 9689 RVA: 0x0001DA7F File Offset: 0x0001BC7F
	private void method_121(int int_40)
	{
		bool flag = GClass1519.smethod_9();
		GClass1519.smethod_109();
		GClass1519.smethod_3(int_40, false, true);
		if (flag)
		{
			GClass1519.genum277_0 = (GEnum277)0;
		}
	}

	// Token: 0x060025DA RID: 9690 RVA: 0x000D99A4 File Offset: 0x000D7BA4
	private int method_122(int int_40)
	{
		int num = Math.Max(this.gclass1095_0.int_1, 200) + 30;
		int num2 = int_40;
		List<GClass1056> list = this.gclass1095_0.list_3;
		for (int i = list.Count - 1; i >= 0; i--)
		{
			GClass1056 gclass = list[i];
			if (gclass.int_0 - 410 <= num2)
			{
				if (this.gclass1095_0.GetReplayOpenUntil(gclass) + num < num2)
				{
					if (gclass.int_0 + this.gclass1095_0.int_4 + 1000 + num < num2)
					{
						break;
					}
				}
				else
				{
					num2 = gclass.int_0 - 410 - 1;
				}
			}
		}
		return num2;
	}

	// Token: 0x060025DB RID: 9691 RVA: 0x0001DA9B File Offset: 0x0001BC9B
	private void method_123(int int_40)
	{
		this.method_124(int_40, this.gclass1095_0.gclass615_0);
	}

	// Token: 0x060025DC RID: 9692 RVA: 0x000D9A48 File Offset: 0x000D7C48
	private void method_124(int int_40, GEnum148 genum148_0)
	{
		GClass567.bool_65 = false;
		GClass567.bool_66 = false;
		foreach (GClass1056 gclass in this.gclass1095_0.list_4)
		{
			gclass.StopHitSounds();
		}
		this.method_125(genum148_0, int_40);
		this.gclass1095_0.int_15 = 0;
		this.gclass1095_0.int_16 = 0;
		List<GClass1183> list = GClass1328.gclass934_0.list_1;
		int num = 0;
		int num2 = 0;
		while (num2 < list.Count && list[num2].int_0 <= int_40)
		{
			num = num2;
			num2++;
		}
		GClass1328.int_1 = num;
		GClass1328.bool_17 = false;
		GClass1328.smethod_19();
		GClass967.Reset();
		this.method_126(int_40);
		this.int_36 = int_40;
		this.bool_68 = false;
		this.int_35 = this.list_5.Count;
		for (int i = 0; i < this.list_5.Count; i++)
		{
			if (this.list_5[i][0] > int_40)
			{
				this.int_35 = i;
				IL_106:
				this.nullable_0 = null;
				return;
			}
		}
		goto IL_106;
	}

	// Token: 0x060025DD RID: 9693 RVA: 0x000D9B78 File Offset: 0x000D7D78
	private void method_125(GEnum148 genum148_0, int int_40)
	{
		this.gclass1056_0 = null;
		this.method_135(genum148_0, int_40);
		this.gclass1095_0.method_34(genum148_0);
		bool flag = GClass567.smethod_0() > GEnum149.Osu;
		foreach (GClass1056 gclass in this.gclass1095_0.list_3)
		{
			if (gclass.int_1 < int_40)
			{
				gclass.bool_1 = true;
				GClass1058 gclass2 = gclass as GClass1058;
				if (gclass2 != null)
				{
					gclass2.gclass1076_0.bool_1 = true;
				}
				if (flag)
				{
					GClass567.smethod_22(gclass);
				}
			}
		}
		int? replayPracticeStart = GClass567.ReplayPracticeStart;
		if (replayPracticeStart != null)
		{
			this.method_102(replayPracticeStart.Value, GClass1328.gclass934_0.nullable_1);
		}
		this.gclass1095_0.RebuildTimeWindowObjects();
		this.gclass722_0.OnReplayObjectsRebuilt();
	}

	// Token: 0x060025DE RID: 9694 RVA: 0x000D9C5C File Offset: 0x000D7E5C
	private static void smethod_22(GClass1056 gclass1056_2)
	{
		GClass1069 gclass = gclass1056_2 as GClass1069;
		if (gclass != null)
		{
			gclass.HideSprites();
			return;
		}
		foreach (GClass1360 gclass2 in gclass1056_2.list_1)
		{
			gclass2.method_8(true);
		}
		GClass1058 gclass3 = gclass1056_2 as GClass1058;
		if (gclass3 != null && gclass3.gclass1076_0 != null)
		{
			foreach (GClass1360 gclass4 in gclass3.gclass1076_0.list_1)
			{
				gclass4.method_8(true);
			}
		}
	}

	// Token: 0x060025DF RID: 9695 RVA: 0x000D9D18 File Offset: 0x000D7F18
	private void method_126(int int_40)
	{
		GClass567.gclass934_0.list_5.RemoveAll((GStruct116 gstruct116_0) => gstruct116_0.int_1 > int_40);
		bool flag;
		GStruct116 gstruct = (flag = (GClass567.gclass934_0.list_5.Count > 0)) ? GClass567.gclass934_0.list_5[GClass567.gclass934_0.list_5.Count - 1] : default(GStruct116);
		GClass567.gclass934_0.ushort_1 = gstruct.ushort_1;
		GClass567.gclass934_0.ushort_0 = gstruct.ushort_0;
		GClass567.gclass934_0.ushort_2 = gstruct.ushort_2;
		GClass567.gclass934_0.ushort_3 = gstruct.ushort_3;
		GClass567.gclass934_0.ushort_4 = gstruct.ushort_4;
		GClass567.gclass934_0.ushort_5 = gstruct.ushort_5;
		GClass567.gclass934_0.int_0 = (int)gstruct.ushort_7;
		GClass567.gclass934_0.bool_3 = gstruct.bool_1;
		GClass717 gclass717_ = this.gclass722_0.gclass717_0;
		if (gclass717_ != null)
		{
			gclass717_.method_1((int)gstruct.ushort_6);
		}
		if (GClass567.gclass934_0.gclass1040_0 == null)
		{
			GClass567.gclass934_0.SetRawScore(gstruct.int_2);
			GClass567.gclass934_0.double_0 = (double)gstruct.int_2;
		}
		else
		{
			int num;
			if (!flag)
			{
				GClass567.gclass934_0.gclass1040_0.method_0(0);
			}
			else if (this.dictionary_0.TryGetValue(gstruct.int_1, out num))
			{
				GClass567.gclass934_0.gclass1040_0.method_0(num);
			}
			GClass567.gclass934_0.gclass1040_0.double_0 = gstruct.double_0;
			GClass567.gclass934_0.gclass1040_0.double_1 = gstruct.double_1;
		}
		if (this.gclass722_0.gclass729_0 != null)
		{
			if (flag)
			{
				this.gclass722_0.gclass729_0.SetHealth((double)gstruct.int_0);
			}
			else
			{
				this.gclass722_0.gclass729_0.ResetToFull();
			}
		}
		this.int_12 = GClass567.gclass934_0.GetScore();
		this.int_9 = (int)GClass567.gclass934_0.ushort_5;
		GClass717 gclass717_2 = this.gclass722_0.gclass717_0;
		this.int_13 = ((gclass717_2 != null) ? gclass717_2.GetCombo() : 0);
		this.int_14 = this.method_12();
		this.bool_15 = true;
	}

	// Token: 0x060025E0 RID: 9696 RVA: 0x000D9F4C File Offset: 0x000D814C
	protected void method_127(GClass1051 gclass1051_1, bool bool_69)
	{
		object object_ = GClass1328.object_0;
		lock (object_)
		{
			string text = string.Empty;
			GClass934 gclass = GClass1328.gclass934_0;
			bool flag2;
			text = ((!(flag2 = (GClass1328.smethod_0() && gclass != null))) ? GClass1486.gclass1494_23.GetValue() : gclass.string_1);
			if (bool_69)
			{
				GClass567.gclass934_0 = GClass941.Create(GClass567.genum149_0, text, gclass1051_1, this.IsScoreV2());
			}
			GClass567.gclass934_0.gclass615_0 = (flag2 ? gclass.gclass615_0 : GClass942.genum148_0);
			GClass567.gclass934_0.bool_9 = (flag2 ? (gclass.bool_9 || Class62.smethod_44(gclass)) : (!GClass1187.bool_15 && GClass1486.gclass1491_21.method_0()));
			GClass942.nullable_0 = new bool?(GClass567.gclass934_0.bool_9);
			GClass567.gclass934_0.gclass1118_0 = (flag2 ? gclass.gclass1118_0 : (GClass1187.bool_15 ? null : GClass1117.smethod_2(GClass567.genum149_0)));
			GClass567.gclass934_0.bool_6 = (flag2 ? gclass.bool_6 : (!GClass1187.bool_15 && GClass1120.smethod_2(GClass567.genum149_0)));
			GClass567.gclass934_0.bool_7 = (flag2 ? gclass.bool_7 : GClass1119.smethod_0(GClass567.genum149_0, GClass567.gclass934_0.gclass615_0));
			GClass567.gclass934_0.bool_8 = (flag2 ? gclass.bool_8 : (!GClass1328.smethod_0() && !GClass1187.bool_15 && GClass1122.Enabled));
			GClass567.gclass934_0.nullable_0 = (flag2 ? gclass.nullable_0 : null);
			GClass567.gclass934_0.nullable_1 = (flag2 ? gclass.nullable_1 : null);
			GClass567.gclass934_0.float_0 = ((!flag2 || (GClass942.genum148_0 & GEnum148.Autoplay) != GEnum148.None) ? GClass1121.Current : gclass.float_0);
			GClass567.gclass934_0.gclass1116_0 = (flag2 ? gclass.gclass1116_0 : ((bool_69 || GClass567.gclass934_0.gclass1116_0 == null) ? (GClass1187.bool_15 ? null : GClass1116.smethod_12(GClass567.genum149_0, GClass942.genum148_0)) : GClass567.gclass934_0.gclass1116_0));
			GClass967.Reset();
			GClass567.gclass934_0.gclass1123_0 = (flag2 ? gclass.gclass1123_0 : (GClass1187.bool_15 ? null : GClass1124.smethod_15(GClass942.genum148_0)));
			if (flag2 && !GClass1328.bool_16)
			{
				GClass567.gclass934_0.list_1 = GClass1328.gclass934_0.list_1;
			}
			if (GClass1328.smethod_0() || GClass1187.bool_15)
			{
				GClass567.gclass934_0.method_17();
			}
			this.gclass722_0.method_9(!bool_69);
			if (this.gclass1095_0 != null && GClass567.genum149_0 == GEnum149.Osu && this.gclass1095_0.list_3.Count > 0)
			{
				GClass567.gclass934_0.int_1 = GClass1135.smethod_7(this.gclass1095_0.list_3);
				GClass567.gclass934_0.int_2 = this.gclass1095_0.list_3.Count;
			}
			else if (this.gclass1095_0 != null && GClass567.genum149_0 == GEnum149.OsuMania)
			{
				GClass726 gclass2 = this.gclass722_0 as GClass726;
				if (gclass2 != null && gclass2.int_1 > 0)
				{
					GClass567.gclass934_0.int_1 = gclass2.int_1 + gclass2.int_7;
					GClass567.gclass934_0.int_2 = this.gclass1095_0.list_3.Count;
				}
			}
			if (this.gclass1095_0 != null)
			{
				this.gclass1095_0.int_15 = 0;
				this.gclass1095_0.int_16 = 0;
			}
			GClass567.bool_5 = true;
			GClass567.gclass934_0.int_5 = GClass1187.int_2;
		}
	}

	// Token: 0x060025E1 RID: 9697 RVA: 0x000DA30C File Offset: 0x000D850C
	internal void method_128()
	{
		if (GClass567.gclass934_0 == null)
		{
			return;
		}
		GClass567.gclass934_0.bool_5 = this.gclass1095_0.bool_0;
		if (!GClass1328.smethod_0())
		{
			GClass567.gclass934_0.int_8 = GClass567.int_4;
			GClass567.gclass934_0.dateTime_0 = DateTime.UtcNow;
		}
		if (GClass1486.gclass1491_71)
		{
			return;
		}
		if (this.bool_25 && this.method_129() && this.method_130())
		{
			if (!GClass567.gclass934_0.bool_1)
			{
				if (!GClass567.bool_0)
				{
					GClass567.gclass934_0.bool_2 = true;
				}
				GClass567.gclass934_0.int_4 = ((GClass567.int_0 == 0) ? GClass1519.int_4 : GClass567.int_0);
			}
			else if (GClass1187.gclass736_0 != null)
			{
				GClass1187.gclass736_0.method_6();
			}
			if (this.double_0 > 10.0)
			{
				GClass615<GEnum148> gclass615_ = GClass567.gclass934_0.gclass615_0;
				gclass615_.method_1(gclass615_.method_0() | GEnum148.TouchDevice);
			}
			if (GClass567.int_0 > 0)
			{
				GClass567.gclass934_0.bool_1 = false;
			}
			if (GClass567.gclass934_0.bool_8 && GClass567.gclass934_0.nullable_0 != null && GClass567.genum149_0 == GEnum149.Osu && this.gclass1095_0 != null)
			{
				int windowStart = GClass567.gclass934_0.nullable_0.Value;
				int windowEnd = GClass567.gclass934_0.nullable_1.GetValueOrDefault(int.MaxValue);
				List<GClass1056> list = this.gclass1095_0.list_3.FindAll((GClass1056 gclass1056_0) => gclass1056_0.int_0 >= windowStart && gclass1056_0.int_0 <= windowEnd);
				if (list.Count > 0)
				{
					GClass567.gclass934_0.int_1 = GClass1135.smethod_7(list);
					GClass567.gclass934_0.int_2 = list.Count;
				}
			}
			GClass567.gclass934_0.method_19();
			if (this.gclass1051_0.bool_13)
			{
				this.gclass1051_0.bool_13 = false;
				return;
			}
		}
		else
		{
			GClass567.gclass934_0.method_17();
		}
	}

	// Token: 0x060025E2 RID: 9698 RVA: 0x0001DAB4 File Offset: 0x0001BCB4
	internal virtual GClass934 GetCurrentScore()
	{
		return GClass567.gclass934_0;
	}

	// Token: 0x060025E3 RID: 9699 RVA: 0x000DA4F4 File Offset: 0x000D86F4
	protected virtual void RecordScoreSnapshot()
	{
		int count = GClass567.gclass934_0.list_5.Count;
		if (count != 0 && GClass1519.int_4 <= GClass567.gclass934_0.list_5[count - 1].int_1)
		{
			if (!GClass1328.smethod_0() || GClass1519.int_4 != GClass567.gclass934_0.list_5[count - 1].int_1)
			{
				return;
			}
			GClass567.gclass934_0.list_5[count - 1] = GClass567.smethod_23();
		}
		else
		{
			GClass567.gclass934_0.list_5.Add(GClass567.smethod_23());
		}
		if (GClass567.gclass934_0.gclass1040_0 != null && GClass1328.smethod_0())
		{
			this.dictionary_0[GClass1519.int_4] = GClass567.gclass934_0.gclass1040_0.EventCount;
		}
	}

	// Token: 0x060025E4 RID: 9700 RVA: 0x000DA5B8 File Offset: 0x000D87B8
	protected virtual bool IsScoreV2()
	{
		if (GClass1328.smethod_0() && GClass1328.gclass934_0 != null)
		{
			return (GClass1328.gclass934_0.gclass615_0 & GEnum148.ScoreV2) > GEnum148.None;
		}
		return (GClass942.genum148_0 & GEnum148.ScoreV2) > GEnum148.None;
	}

	// Token: 0x060025E5 RID: 9701 RVA: 0x000DA5FC File Offset: 0x000D87FC
	public static GStruct116 smethod_23()
	{
		GStruct116 gstruct;
		try
		{
			GClass567 gclass = GClass567.gclass567_0;
			if (gclass == null)
			{
				gstruct = default(GStruct116);
				gstruct = gstruct;
			}
			else
			{
				GStruct116 gstruct2 = default(GStruct116);
				gstruct2.ushort_1 = GClass567.gclass934_0.ushort_1;
				gstruct2.ushort_0 = GClass567.gclass934_0.ushort_0;
				gstruct2.ushort_2 = GClass567.gclass934_0.ushort_2;
				gstruct2.ushort_3 = GClass567.gclass934_0.ushort_3;
				gstruct2.ushort_4 = GClass567.gclass934_0.ushort_4;
				gstruct2.ushort_5 = GClass567.gclass934_0.ushort_5;
				gstruct2.int_2 = GClass567.gclass934_0.GetScore();
				gstruct2.ushort_7 = (ushort)GClass567.gclass934_0.int_0;
				gstruct2.ushort_6 = (ushort)gclass.gclass722_0.gclass717_0.GetCombo();
				gstruct2.bool_1 = GClass567.gclass934_0.bool_3;
				gstruct2.int_0 = ((gclass.gclass722_0.gclass729_0 != null) ? ((int)gclass.gclass722_0.gclass729_0.method_2()) : 0);
				gstruct2.int_1 = GClass1519.int_4;
				gstruct2.bool_0 = !GClass567.bool_0;
				gstruct2.bool_2 = (GClass567.gclass934_0.gclass1040_0 != null);
				GClass1040 gclass1040_ = GClass567.gclass934_0.gclass1040_0;
				gstruct2.double_0 = ((gclass1040_ != null) ? gclass1040_.double_0 : 0.0);
				GClass1040 gclass1040_2 = GClass567.gclass934_0.gclass1040_0;
				gstruct2.double_1 = ((gclass1040_2 != null) ? gclass1040_2.double_1 : 0.0);
				gstruct = gstruct2;
			}
		}
		catch
		{
			GStruct116 gstruct2 = default(GStruct116);
			gstruct = gstruct2;
		}
		return gstruct;
	}

	// Token: 0x060025E6 RID: 9702 RVA: 0x000DA7AC File Offset: 0x000D89AC
	private bool method_129()
	{
		return !GClass1328.smethod_0() && !GClass1187.bool_15 && this.gclass722_0.AllowsScoreSubmission() && GClass1507.smethod_4().genum215_0 != (GEnum215)1 && GClass942.smethod_3(GClass567.gclass934_0.gclass615_0) && GClass567.gclass934_0.bool_4 && (!GClass1507.smethod_4().bool_3 || GClass1507.smethod_4().bool_10);
	}

	// Token: 0x060025E7 RID: 9703 RVA: 0x000DA820 File Offset: 0x000D8A20
	private bool method_130()
	{
		return (GClass1519.int_4 - this.int_15 > 8000 || GClass567.gclass934_0.bool_1) && (GClass567.gclass934_0.GetScore() > 10000 || GClass567.gclass934_0.bool_1) && GClass567.gclass934_0.bool_4 && this.gclass722_0.int_4 > 0 && this.bool_26;
	}

	// Token: 0x060025E8 RID: 9704 RVA: 0x0001DABB File Offset: 0x0001BCBB
	private void method_131()
	{
		if (this.bool_25 && this.gclass722_0.gclass717_0.GetCombo() > 0 && this.gclass722_0.gclass717_0.GetCombo() % 100 == 0)
		{
			GClass1187.gclass736_0.method_6();
		}
	}

	// Token: 0x060025E9 RID: 9705 RVA: 0x000DA88C File Offset: 0x000D8A8C
	private void method_132(GStruct84 gstruct84_5, GClass567.Enum1 enum1_0)
	{
		if (!GClass1328.smethod_0() || GClass567.smethod_0() != GEnum149.Osu || this.gclass1095_0 == null)
		{
			return;
		}
		int num = GClass1519.int_4;
		long item = (long)num << 24 ^ (long)((int)Math.Round((double)gstruct84_5.X)) << 12 ^ (long)((int)Math.Round((double)gstruct84_5.Y));
		if (!this.hashSet_0.Add(item))
		{
			return;
		}
		this.nullable_21 = new GEnum148?(this.gclass1095_0.gclass615_0);
		bool flag = GClass1328.bool_23 && !GClass1328.bool_8;
		GClass567.Struct1 item2 = new GClass567.Struct1
		{
			int_0 = num,
			gstruct84_0 = gstruct84_5,
			enum1_0 = enum1_0,
			bool_0 = flag
		};
		int num2 = this.list_6.Count;
		while (num2 > 0 && this.list_6[num2 - 1].int_0 > num)
		{
			num2--;
		}
		this.list_6.Insert(num2, item2);
	}

	// Token: 0x060025EA RID: 9706 RVA: 0x000DA990 File Offset: 0x000D8B90
	private GClass567.Enum1 method_133()
	{
		int num = GClass1519.int_4;
		int num2 = this.gclass1095_0.int_1;
		using (List<GClass1056>.Enumerator enumerator = this.gclass1095_0.list_3.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass1056 gclass = enumerator.Current;
				if (gclass.int_0 - num2 > num)
				{
					break;
				}
				if (Math.Abs(gclass.int_0 - num) <= num2)
				{
					GClass1058 gclass2 = gclass as GClass1058;
					if ((gclass2 != null) ? (!gclass2.IsHeadJudged()) : (gclass.HasObjectType(GEnum165.Normal) && !gclass.bool_1))
					{
						return GClass567.Enum1.Miss;
					}
				}
			}
			return GClass567.Enum1.Neutral;
		}
		GClass567.Enum1 result;
		return result;
	}

	// Token: 0x060025EB RID: 9707 RVA: 0x0001DAF8 File Offset: 0x0001BCF8
	private GClass567.Enum1 method_134(GClass1056 gclass1056_2)
	{
		if (Math.Abs(GClass1519.int_4 - gclass1056_2.int_0) > this.gclass1095_0.int_3)
		{
			return GClass567.Enum1.Ok;
		}
		return GClass567.Enum1.Great;
	}

	// Token: 0x060025EC RID: 9708 RVA: 0x000DAA4C File Offset: 0x000D8C4C
	private static GClass567.Enum1 smethod_24(GEnum162 genum162_0)
	{
		if (genum162_0 < (GEnum162)0)
		{
			return GClass567.Enum1.Miss;
		}
		if ((genum162_0 & (GEnum162)1024) != (GEnum162)0)
		{
			return GClass567.Enum1.Great;
		}
		if ((genum162_0 & (GEnum162)768) == (GEnum162)0)
		{
			return GClass567.Enum1.Neutral;
		}
		return GClass567.Enum1.Ok;
	}

	// Token: 0x060025ED RID: 9709 RVA: 0x000DAA78 File Offset: 0x000D8C78
	private void method_135(GEnum148 genum148_0, int int_40)
	{
		this.gclass1360_8 = null;
		GClass722 gclass = this.gclass722_0;
		if (gclass != null)
		{
			Class34 class34_ = gclass.class34_0;
			if (class34_ != null)
			{
				class34_.method_15();
			}
		}
		if (this.nullable_21 != null && this.nullable_21.Value != genum148_0)
		{
			this.list_6.Clear();
			this.hashSet_0.Clear();
			return;
		}
		this.list_6.RemoveAll((GClass567.Struct1 struct1_0) => struct1_0.int_0 >= int_40);
		this.hashSet_0.Clear();
		foreach (GClass567.Struct1 @struct in this.list_6)
		{
			this.hashSet_0.Add((long)@struct.int_0 << 24 ^ (long)((int)Math.Round((double)@struct.gstruct84_0.X)) << 12 ^ (long)((int)Math.Round((double)@struct.gstruct84_0.Y)));
		}
	}

	// Token: 0x060025EE RID: 9710 RVA: 0x000DAB8C File Offset: 0x000D8D8C
	internal void method_136()
	{
		GClass1095 gclass = this.gclass1095_0;
		GClass1405 gclass2 = (gclass != null) ? gclass.gclass1405_0 : null;
		if (gclass2 != null && GClass567.smethod_0() == GEnum149.Osu)
		{
			if (this.gclass1360_8 == null || this.gclass1405_11 != gclass2)
			{
				this.method_137(gclass2);
			}
			int num = GClass1519.int_4;
			int i = 0;
			if (GClass1486.gclass1491_45.method_0())
			{
				int num2 = this.list_6.Count - 1;
				while (num2 >= 0 && i < 24)
				{
					GClass567.Struct1 @struct = this.list_6[num2];
					int num3 = num - @struct.int_0;
					if (num3 >= 0)
					{
						if (num3 >= 900)
						{
							break;
						}
						float num4 = (num3 <= 300) ? 1f : (1f - (float)(num3 - 300) / 600f);
						if (@struct.enum1_0 == GClass567.Enum1.Neutral)
						{
							num4 *= 0.5f;
						}
						GStruct88 gstruct = @struct.bool_0 ? new GStruct88(byte.MaxValue, 150, 40) : new GStruct88(70, 220, 90);
						for (int j = 0; j < 2; j++)
						{
							GClass1360 gclass3 = this.gclass1360_8[i * 2 + j];
							gclass3.gstruct84_1 = @struct.gstruct84_0;
							gclass3.gstruct88_0 = gstruct;
							gclass3.float_3 = num4;
						}
						i++;
					}
					num2--;
				}
			}
			while (i < 24)
			{
				this.gclass1360_8[i * 2].float_3 = 0f;
				this.gclass1360_8[i * 2 + 1].float_3 = 0f;
				i++;
			}
			return;
		}
	}

	// Token: 0x060025EF RID: 9711 RVA: 0x000DAD18 File Offset: 0x000D8F18
	private void method_137(GClass1405 gclass1405_12)
	{
		this.gclass1405_11 = gclass1405_12;
		this.gclass1360_8 = new GClass1360[48];
		GStruct84 gstruct = new GStruct84(0.17f, 0.035f) * (float)GClass1095.int_9;
		for (int i = 0; i < this.gclass1360_8.Length; i++)
		{
			GClass1360 gclass = new GClass1360(GClass1187.gclass1380_0, (GEnum196)1, GEnum275.Centre, (GEnum263)1, GStruct84.Zero, 0.99f, true, GStruct88.White, null);
			gclass.gstruct84_2 = gstruct;
			gclass.float_1 = ((i % 2 == 0) ? 0.7853982f : -0.7853982f);
			gclass.float_3 = 0f;
			this.gclass1360_8[i] = gclass;
			gclass1405_12.method_11(gclass);
		}
	}

	// Token: 0x060025F3 RID: 9715 RVA: 0x000DADC0 File Offset: 0x000D8FC0
	[CompilerGenerated]
	private void method_138(string string_2, string string_3, ref GClass567.<>c__DisplayClass228_0 <>c__DisplayClass228_0_0)
	{
		GClass1360 gclass = new GClass1360(GClass1422.smethod_1(string_2, (GEnum199)7, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84((float)<>c__DisplayClass228_0_0.modPositionX, 94f), 0.9f + <>c__DisplayClass228_0_0.modDepthOffset, GClass1328.smethod_0(), GStruct88.TransparentWhite, null);
		if (GClass1328.smethod_0())
		{
			gclass.bool_1 = true;
			gclass.string_0 = string_3;
		}
		else
		{
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + <>c__DisplayClass228_0_0.modAnimationDelay, GClass1187.int_2 + <>c__DisplayClass228_0_0.modAnimationDelay + 5000, (GEnum264)0));
		}
		gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + <>c__DisplayClass228_0_0.modAnimationDelay, GClass1187.int_2 + <>c__DisplayClass228_0_0.modAnimationDelay + 400, (GEnum264)0));
		gclass.list_0.Add(new GClass1413(GEnum201.Scale, 2f, 1f, GClass1187.int_2 + <>c__DisplayClass228_0_0.modAnimationDelay, GClass1187.int_2 + <>c__DisplayClass228_0_0.modAnimationDelay + 400, (GEnum264)0)
		{
			genum264_0 = (GEnum264)1
		});
		this.gclass1405_8.method_11(gclass);
		<>c__DisplayClass228_0_0.modIcons.method_0(gclass, null);
		<>c__DisplayClass228_0_0.modAnimationDelay += 500;
		<>c__DisplayClass228_0_0.modDepthOffset += 1E-05f;
		<>c__DisplayClass228_0_0.modPositionX += (GClass1328.smethod_0() ? 50 : 10);
	}

	// Token: 0x04001A0B RID: 6667
	internal static bool bool_0;

	// Token: 0x04001A0C RID: 6668
	internal static int int_0;

	// Token: 0x04001A0D RID: 6669
	internal static bool bool_1;

	// Token: 0x04001A0E RID: 6670
	internal static GClass567 gclass567_0;

	// Token: 0x04001A0F RID: 6671
	internal static bool bool_2;

	// Token: 0x04001A10 RID: 6672
	internal static bool bool_3;

	// Token: 0x04001A11 RID: 6673
	internal bool bool_4;

	// Token: 0x04001A12 RID: 6674
	private static GEnum149 genum149_0;

	// Token: 0x04001A13 RID: 6675
	internal static bool bool_5 = true;

	// Token: 0x04001A14 RID: 6676
	internal static bool bool_6;

	// Token: 0x04001A15 RID: 6677
	internal static bool bool_7;

	// Token: 0x04001A16 RID: 6678
	protected static int int_1 = 0;

	// Token: 0x04001A17 RID: 6679
	internal static bool bool_8;

	// Token: 0x04001A18 RID: 6680
	private bool bool_9;

	// Token: 0x04001A19 RID: 6681
	internal static int int_2;

	// Token: 0x04001A1A RID: 6682
	internal static int int_3;

	// Token: 0x04001A1B RID: 6683
	internal static int int_4 = 0;

	// Token: 0x04001A1C RID: 6684
	public static bool bool_10;

	// Token: 0x04001A1D RID: 6685
	public static bool bool_11;

	// Token: 0x04001A1E RID: 6686
	public static GClass1367 gclass1367_0;

	// Token: 0x04001A1F RID: 6687
	internal static GClass715 gclass715_0;

	// Token: 0x04001A20 RID: 6688
	internal readonly List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04001A21 RID: 6689
	internal GClass1056 gclass1056_0;

	// Token: 0x04001A22 RID: 6690
	internal float float_0;

	// Token: 0x04001A23 RID: 6691
	internal bool bool_12;

	// Token: 0x04001A24 RID: 6692
	private int int_5;

	// Token: 0x04001A25 RID: 6693
	private GClass532 gclass532_0;

	// Token: 0x04001A26 RID: 6694
	private int int_6;

	// Token: 0x04001A27 RID: 6695
	private bool bool_13;

	// Token: 0x04001A28 RID: 6696
	private int int_7;

	// Token: 0x04001A29 RID: 6697
	internal GClass635 gclass635_0;

	// Token: 0x04001A2A RID: 6698
	protected bool bool_14;

	// Token: 0x04001A2B RID: 6699
	internal bool bool_15;

	// Token: 0x04001A2C RID: 6700
	private bool bool_16;

	// Token: 0x04001A2D RID: 6701
	private bool bool_17;

	// Token: 0x04001A2E RID: 6702
	internal GClass1095 gclass1095_0;

	// Token: 0x04001A2F RID: 6703
	private int int_8;

	// Token: 0x04001A30 RID: 6704
	private static bool bool_18;

	// Token: 0x04001A31 RID: 6705
	protected int int_9;

	// Token: 0x04001A32 RID: 6706
	private GStruct84 gstruct84_0;

	// Token: 0x04001A33 RID: 6707
	private GStruct84 gstruct84_1;

	// Token: 0x04001A34 RID: 6708
	internal static bool bool_19;

	// Token: 0x04001A35 RID: 6709
	internal bool bool_20;

	// Token: 0x04001A36 RID: 6710
	internal GClass1360 gclass1360_0;

	// Token: 0x04001A37 RID: 6711
	private GClass1360 gclass1360_1;

	// Token: 0x04001A38 RID: 6712
	private GStruct84 gstruct84_2;

	// Token: 0x04001A39 RID: 6713
	private List<GClass1360> list_1;

	// Token: 0x04001A3A RID: 6714
	private GClass1360 gclass1360_2;

	// Token: 0x04001A3B RID: 6715
	private GClass1360 gclass1360_3;

	// Token: 0x04001A3C RID: 6716
	private GClass1360 gclass1360_4;

	// Token: 0x04001A3D RID: 6717
	private GClass1378 gclass1378_0;

	// Token: 0x04001A3E RID: 6718
	private int int_10 = -1;

	// Token: 0x04001A3F RID: 6719
	private int int_11 = -1;

	// Token: 0x04001A40 RID: 6720
	internal static bool bool_21;

	// Token: 0x04001A41 RID: 6721
	internal GClass722 gclass722_0;

	// Token: 0x04001A42 RID: 6722
	private GClass1360 gclass1360_5;

	// Token: 0x04001A43 RID: 6723
	private GClass1360 gclass1360_6;

	// Token: 0x04001A44 RID: 6724
	private Queue<int> queue_0;

	// Token: 0x04001A45 RID: 6725
	protected internal GClass744 gclass744_0;

	// Token: 0x04001A46 RID: 6726
	protected int int_12;

	// Token: 0x04001A47 RID: 6727
	private int int_13;

	// Token: 0x04001A48 RID: 6728
	private int int_14;

	// Token: 0x04001A49 RID: 6729
	private GClass1362 gclass1362_0;

	// Token: 0x04001A4A RID: 6730
	internal int int_15;

	// Token: 0x04001A4B RID: 6731
	internal int int_16;

	// Token: 0x04001A4C RID: 6732
	protected GClass1367 gclass1367_1;

	// Token: 0x04001A4D RID: 6733
	public static GClass1405 gclass1405_1;

	// Token: 0x04001A4E RID: 6734
	internal GClass1405 gclass1405_2;

	// Token: 0x04001A4F RID: 6735
	internal GClass1405 gclass1405_3;

	// Token: 0x04001A50 RID: 6736
	internal GClass1405 gclass1405_4;

	// Token: 0x04001A51 RID: 6737
	internal GClass1405 gclass1405_5;

	// Token: 0x04001A52 RID: 6738
	internal GClass1405 gclass1405_6;

	// Token: 0x04001A53 RID: 6739
	internal GClass1405 gclass1405_7;

	// Token: 0x04001A54 RID: 6740
	internal GClass1405 gclass1405_8;

	// Token: 0x04001A55 RID: 6741
	internal GClass1405 gclass1405_9;

	// Token: 0x04001A56 RID: 6742
	internal GClass1405 gclass1405_10;

	// Token: 0x04001A57 RID: 6743
	internal GEnum99 genum99_0;

	// Token: 0x04001A58 RID: 6744
	internal GClass1380 gclass1380_0;

	// Token: 0x04001A59 RID: 6745
	private bool bool_22;

	// Token: 0x04001A5A RID: 6746
	internal static bool bool_23;

	// Token: 0x04001A5B RID: 6747
	private int int_17 = int.MinValue;

	// Token: 0x04001A5C RID: 6748
	private int int_18 = int.MaxValue;

	// Token: 0x04001A5D RID: 6749
	protected GClass576 gclass576_0;

	// Token: 0x04001A5E RID: 6750
	private GClass1491 gclass1491_0;

	// Token: 0x04001A5F RID: 6751
	internal static GClass934 gclass934_0;

	// Token: 0x04001A60 RID: 6752
	internal bool bool_24;

	// Token: 0x04001A61 RID: 6753
	private bool bool_25;

	// Token: 0x04001A62 RID: 6754
	private bool bool_26;

	// Token: 0x04001A63 RID: 6755
	private GEnum149 genum149_1;

	// Token: 0x04001A64 RID: 6756
	private bool bool_27;

	// Token: 0x04001A65 RID: 6757
	protected GClass734 gclass734_0;

	// Token: 0x04001A66 RID: 6758
	private static bool bool_28;

	// Token: 0x04001A67 RID: 6759
	private static bool bool_29;

	// Token: 0x04001A68 RID: 6760
	private bool bool_30 = true;

	// Token: 0x04001A69 RID: 6761
	private bool bool_31;

	// Token: 0x04001A6A RID: 6762
	private List<GClass1360> list_2 = new List<GClass1360>();

	// Token: 0x04001A6B RID: 6763
	private GClass1531 gclass1531_0;

	// Token: 0x04001A6C RID: 6764
	private float float_1;

	// Token: 0x04001A6D RID: 6765
	internal bool bool_32;

	// Token: 0x04001A6E RID: 6766
	internal static bool bool_33;

	// Token: 0x04001A6F RID: 6767
	private bool bool_34;

	// Token: 0x04001A70 RID: 6768
	private int int_19;

	// Token: 0x04001A71 RID: 6769
	private GClass1538 gclass1538_0;

	// Token: 0x04001A72 RID: 6770
	private bool bool_35;

	// Token: 0x04001A73 RID: 6771
	private long long_0;

	// Token: 0x04001A74 RID: 6772
	internal static bool bool_36;

	// Token: 0x04001A75 RID: 6773
	private int? nullable_0;

	// Token: 0x04001A76 RID: 6774
	private GDelegate86 gdelegate86_0;

	// Token: 0x04001A77 RID: 6775
	private static bool bool_37 = true;

	// Token: 0x04001A78 RID: 6776
	private double double_0;

	// Token: 0x04001A79 RID: 6777
	private bool bool_38;

	// Token: 0x04001A7A RID: 6778
	private int int_20;

	// Token: 0x04001A7B RID: 6779
	private bool bool_39;

	// Token: 0x04001A7C RID: 6780
	private GStruct84 gstruct84_3;

	// Token: 0x04001A7D RID: 6781
	private float float_2;

	// Token: 0x04001A7E RID: 6782
	private float float_3;

	// Token: 0x04001A7F RID: 6783
	private int int_21;

	// Token: 0x04001A80 RID: 6784
	private int int_22;

	// Token: 0x04001A81 RID: 6785
	private GStruct84 gstruct84_4;

	// Token: 0x04001A82 RID: 6786
	private GStruct84? nullable_1;

	// Token: 0x04001A83 RID: 6787
	private GStruct84? nullable_2;

	// Token: 0x04001A84 RID: 6788
	internal GClass1056 gclass1056_1;

	// Token: 0x04001A85 RID: 6789
	internal static bool bool_40;

	// Token: 0x04001A86 RID: 6790
	private GStruct88 gstruct88_0;

	// Token: 0x04001A87 RID: 6791
	private int int_23;

	// Token: 0x04001A88 RID: 6792
	private List<GClass1360> list_3 = new List<GClass1360>();

	// Token: 0x04001A89 RID: 6793
	private bool bool_41;

	// Token: 0x04001A8A RID: 6794
	private bool bool_42;

	// Token: 0x04001A8B RID: 6795
	private int int_24;

	// Token: 0x04001A8C RID: 6796
	internal bool bool_43;

	// Token: 0x04001A8D RID: 6797
	private bool bool_44;

	// Token: 0x04001A8E RID: 6798
	private GEnum218 genum218_0;

	// Token: 0x04001A8F RID: 6799
	public static bool bool_45;

	// Token: 0x04001A90 RID: 6800
	internal int int_25;

	// Token: 0x04001A91 RID: 6801
	private GClass1360 gclass1360_7;

	// Token: 0x04001A92 RID: 6802
	private GClass1051 gclass1051_0;

	// Token: 0x04001A93 RID: 6803
	private static bool bool_46;

	// Token: 0x04001A94 RID: 6804
	private static GClass934 gclass934_1;

	// Token: 0x04001A95 RID: 6805
	private static string string_0;

	// Token: 0x04001A96 RID: 6806
	private static bool bool_47;

	// Token: 0x04001A97 RID: 6807
	private static bool bool_48;

	// Token: 0x04001A98 RID: 6808
	private GClass1362 gclass1362_1;

	// Token: 0x04001A99 RID: 6809
	private bool bool_49;

	// Token: 0x04001A9A RID: 6810
	private bool bool_50;

	// Token: 0x04001A9B RID: 6811
	private bool bool_51;

	// Token: 0x04001A9C RID: 6812
	private const int int_26 = 2000;

	// Token: 0x04001A9D RID: 6813
	private const int int_27 = 1000;

	// Token: 0x04001A9E RID: 6814
	internal const int int_28 = 1000;

	// Token: 0x04001A9F RID: 6815
	private const int int_29 = 1000;

	// Token: 0x04001AA0 RID: 6816
	private Class20 class20_0;

	// Token: 0x04001AA1 RID: 6817
	private int? nullable_3;

	// Token: 0x04001AA2 RID: 6818
	private int? nullable_4;

	// Token: 0x04001AA3 RID: 6819
	private bool bool_52;

	// Token: 0x04001AA4 RID: 6820
	private int? nullable_5;

	// Token: 0x04001AA5 RID: 6821
	private bool bool_53;

	// Token: 0x04001AA6 RID: 6822
	private bool bool_54;

	// Token: 0x04001AA7 RID: 6823
	private bool bool_55;

	// Token: 0x04001AA8 RID: 6824
	private bool bool_56;

	// Token: 0x04001AA9 RID: 6825
	private bool bool_57;

	// Token: 0x04001AAA RID: 6826
	private int? nullable_6;

	// Token: 0x04001AAB RID: 6827
	private int? nullable_7;

	// Token: 0x04001AAC RID: 6828
	private Struct14? nullable_8;

	// Token: 0x04001AAD RID: 6829
	private bool bool_58;

	// Token: 0x04001AAE RID: 6830
	private int? nullable_9;

	// Token: 0x04001AAF RID: 6831
	private Struct14? nullable_10;

	// Token: 0x04001AB0 RID: 6832
	private Struct14? nullable_11;

	// Token: 0x04001AB1 RID: 6833
	private int? nullable_12;

	// Token: 0x04001AB2 RID: 6834
	private bool bool_59;

	// Token: 0x04001AB3 RID: 6835
	private int? nullable_13;

	// Token: 0x04001AB4 RID: 6836
	private int int_30;

	// Token: 0x04001AB5 RID: 6837
	private bool bool_60;

	// Token: 0x04001AB6 RID: 6838
	private bool bool_61;

	// Token: 0x04001AB7 RID: 6839
	private GClass934 gclass934_2;

	// Token: 0x04001AB8 RID: 6840
	private static string string_1;

	// Token: 0x04001AB9 RID: 6841
	private static int? nullable_14;

	// Token: 0x04001ABA RID: 6842
	private static Struct14? nullable_15;

	// Token: 0x04001ABB RID: 6843
	private bool bool_62;

	// Token: 0x04001ABC RID: 6844
	private int? nullable_16;

	// Token: 0x04001ABD RID: 6845
	private readonly List<GClass1056> list_4 = new List<GClass1056>();

	// Token: 0x04001ABE RID: 6846
	private int int_31;

	// Token: 0x04001ABF RID: 6847
	private bool bool_63;

	// Token: 0x04001AC0 RID: 6848
	private int? nullable_17;

	// Token: 0x04001AC1 RID: 6849
	private const int int_32 = 300;

	// Token: 0x04001AC2 RID: 6850
	private bool bool_64;

	// Token: 0x04001AC3 RID: 6851
	internal const int int_33 = 1000;

	// Token: 0x04001AC4 RID: 6852
	internal static bool bool_65;

	// Token: 0x04001AC5 RID: 6853
	internal static bool bool_66;

	// Token: 0x04001AC6 RID: 6854
	private bool bool_67;

	// Token: 0x04001AC7 RID: 6855
	private double double_1 = 1.0;

	// Token: 0x04001AC8 RID: 6856
	private int int_34;

	// Token: 0x04001AC9 RID: 6857
	private int? nullable_18;

	// Token: 0x04001ACA RID: 6858
	private GStruct116? nullable_19;

	// Token: 0x04001ACB RID: 6859
	private readonly List<int[]> list_5 = new List<int[]>();

	// Token: 0x04001ACC RID: 6860
	private int int_35;

	// Token: 0x04001ACD RID: 6861
	private bool bool_68;

	// Token: 0x04001ACE RID: 6862
	private int int_36;

	// Token: 0x04001ACF RID: 6863
	private double? nullable_20;

	// Token: 0x04001AD0 RID: 6864
	private readonly Dictionary<int, int> dictionary_0 = new Dictionary<int, int>();

	// Token: 0x04001AD1 RID: 6865
	private const int int_37 = 24;

	// Token: 0x04001AD2 RID: 6866
	private const int int_38 = 300;

	// Token: 0x04001AD3 RID: 6867
	private const int int_39 = 600;

	// Token: 0x04001AD4 RID: 6868
	private readonly List<GClass567.Struct1> list_6 = new List<GClass567.Struct1>();

	// Token: 0x04001AD5 RID: 6869
	private readonly HashSet<long> hashSet_0 = new HashSet<long>();

	// Token: 0x04001AD6 RID: 6870
	private GEnum148? nullable_21;

	// Token: 0x04001AD7 RID: 6871
	private GClass1360[] gclass1360_8;

	// Token: 0x04001AD8 RID: 6872
	private GClass1405 gclass1405_11;

	// Token: 0x020004C8 RID: 1224
	[Attribute2]
	[Serializable]
	public sealed class GClass702
	{
		// Token: 0x060025F9 RID: 9721 RVA: 0x000DB15C File Offset: 0x000D935C
		internal void method_0()
		{
			if (GClass1519.gclass1493_2 == 0)
			{
				GClass1519.gclass1493_2.method_6(GClass1519.gclass1493_2.method_7());
			}
			if (GClass1519.gclass1493_3 == 0)
			{
				GClass1519.gclass1493_3.method_6(GClass1519.gclass1493_3.method_7());
			}
		}

		// Token: 0x060025FA RID: 9722 RVA: 0x0001DB7C File Offset: 0x0001BD7C
		internal bool method_1(GClass1360 gclass1360_0)
		{
			return gclass1360_0.object_0 == "back" || gclass1360_0.object_0 == "retry";
		}

		// Token: 0x060025FB RID: 9723 RVA: 0x0001CB0B File Offset: 0x0001AD0B
		internal void method_2(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_15(500, (GEnum264)0, 0);
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x0001DB9A File Offset: 0x0001BD9A
		internal bool method_3(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.MovementY;
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x0001DBA9 File Offset: 0x0001BDA9
		internal void method_4(object sender, EventArgs e)
		{
			if (GClass1187.gclass1187_0.method_1())
			{
				GClass1519.smethod_26(new string[]
				{
					"pause-continue-hover",
					"pause-hover"
				});
			}
		}

		// Token: 0x060025FE RID: 9726 RVA: 0x0001DBD3 File Offset: 0x0001BDD3
		internal void method_5(object sender, EventArgs e)
		{
			GClass567.smethod_14(false);
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x0001DBDB File Offset: 0x0001BDDB
		internal void method_6(object sender, EventArgs e)
		{
			if (GClass1187.gclass1187_0.method_1())
			{
				GClass1519.smethod_26(new string[]
				{
					"pause-back-hover",
					"pause-hover"
				});
			}
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x0001DC05 File Offset: 0x0001BE05
		internal void method_7(object sender, EventArgs e)
		{
			GClass1519.smethod_27("pause-back-click", 1f, (GEnum199)3);
			if (GClass1187.bool_15)
			{
				GClass1187.SetMode(GEnum113.Edit, false);
				return;
			}
			GClass1187.SetMode(GEnum113.SelectPlay, false);
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x0001DC2E File Offset: 0x0001BE2E
		internal void method_8(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_15(200, (GEnum264)0, 0);
			gclass1360_0.bool_0 = false;
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x0001DC44 File Offset: 0x0001BE44
		internal bool method_9(GClass1357 gclass1357_0)
		{
			return gclass1357_0.float_3 == 0f;
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x0001DC53 File Offset: 0x0001BE53
		internal bool method_10(GClass1056 gclass1056_0)
		{
			return !gclass1056_0.bool_1 && Math.Abs(gclass1056_0.int_1 - GClass1519.int_4) < 500;
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x0001DC77 File Offset: 0x0001BE77
		internal bool method_11(GClass1056 gclass1056_0)
		{
			return gclass1056_0.int_0 != gclass1056_0.int_1 && gclass1056_0._000F_2007_2000_2004_200A_2000_2007_200B_2005_2005_2003_200A_200B_2008_2002_200B_2007_2009_2009_2000() <= GClass1519.int_4 && (gclass1056_0._0003_2002_200A_2007_2007_2004_200A_2006_200A_2005_2005_2007_2009_2008_2002_2001_2005_2003_2001_200B() >= GClass1519.int_4 || !gclass1056_0.bool_1);
		}

		// Token: 0x06002605 RID: 9733 RVA: 0x0001DCAE File Offset: 0x0001BEAE
		internal bool method_12(GClass1056 gclass1056_0)
		{
			return gclass1056_0.HasObjectType(GEnum165.Spinner) && Math.Abs(gclass1056_0.int_0 - GClass1519.int_4) < 150;
		}

		// Token: 0x06002606 RID: 9734 RVA: 0x0000BCE6 File Offset: 0x00009EE6
		internal bool method_13(bool bool_0)
		{
			return bool_0;
		}

		// Token: 0x06002607 RID: 9735 RVA: 0x0001DCD3 File Offset: 0x0001BED3
		internal bool method_14(GClass1056 gclass1056_0)
		{
			return gclass1056_0 is GClass1063 && !gclass1056_0.bool_1 && gclass1056_0.list_1[0].bool_3;
		}

		// Token: 0x04001AD9 RID: 6873
		public static readonly GClass567.GClass702 Instance = new GClass567.GClass702();

		// Token: 0x04001ADA RID: 6874
		public static Action<GClass1051> action;

		// Token: 0x04001ADB RID: 6875
		public static GDelegate130 voidDelegate;

		// Token: 0x04001ADC RID: 6876
		public static Predicate<GClass1360> predicate;

		// Token: 0x04001ADD RID: 6877
		public static Action<GClass1357> action2;

		// Token: 0x04001ADE RID: 6878
		public static Predicate<GClass1413> predicate2;

		// Token: 0x04001ADF RID: 6879
		public static EventHandler eventHandler;

		// Token: 0x04001AE0 RID: 6880
		public static EventHandler eventHandler2;

		// Token: 0x04001AE1 RID: 6881
		public static EventHandler eventHandler3;

		// Token: 0x04001AE2 RID: 6882
		public static EventHandler eventHandler4;

		// Token: 0x04001AE3 RID: 6883
		public static EventHandler eventHandler5;

		// Token: 0x04001AE4 RID: 6884
		public static Action<GClass1360> action3;

		// Token: 0x04001AE5 RID: 6885
		public static Action<GClass1357> action4;

		// Token: 0x04001AE6 RID: 6886
		public static Predicate<GClass1357> predicate3;

		// Token: 0x04001AE7 RID: 6887
		public static Predicate<GClass1056> predicate4;

		// Token: 0x04001AE8 RID: 6888
		public static Predicate<GClass1413> predicate5;

		// Token: 0x04001AE9 RID: 6889
		public static Predicate<GClass1056> predicate6;

		// Token: 0x04001AEA RID: 6890
		public static Predicate<GClass1056> predicate7;

		// Token: 0x04001AEB RID: 6891
		public static Predicate<bool> predicate8;

		// Token: 0x04001AEC RID: 6892
		public static Predicate<bool> predicate9;

		// Token: 0x04001AED RID: 6893
		public static Predicate<GClass1056> predicate10;

		// Token: 0x04001AEE RID: 6894
		public static GDelegate130 voidDelegate2;

		// Token: 0x04001AEF RID: 6895
		public static GDelegate130 voidDelegate3;

		// Token: 0x04001AF0 RID: 6896
		public static GDelegate130 voidDelegate4;

		// Token: 0x04001AF1 RID: 6897
		public static GDelegate130 voidDelegate5;

		// Token: 0x04001AF2 RID: 6898
		public static GDelegate130 voidDelegate6;
	}

	// Token: 0x020004C9 RID: 1225
	[Attribute2]
	public sealed class GClass703
	{
		// Token: 0x0600260A RID: 9738 RVA: 0x0001DD04 File Offset: 0x0001BF04
		internal void method_0()
		{
			GClass942.genum148_0 = GEnum148.Autoplay;
			GClass1507.SetCurrentBeatmap(this.gclass1051_0);
			GClass1328.smethod_1(false);
			if (this.bool_0)
			{
				GClass1328.int_2 = this.gclass1051_0.int_15;
			}
			GClass1187.gclass582_0.method_11(true);
		}

		// Token: 0x04001AF3 RID: 6899
		public GClass1051 gclass1051_0;

		// Token: 0x04001AF4 RID: 6900
		public bool bool_0;
	}

	// Token: 0x020004CA RID: 1226
	[Attribute2]
	public sealed class GClass704
	{
		// Token: 0x04001AF5 RID: 6901
		public GClass1413 gclass1413_0;

		// Token: 0x04001AF6 RID: 6902
		public GClass1413 gclass1413_1;
	}

	// Token: 0x020004CB RID: 1227
	[Attribute2]
	public sealed class GClass705
	{
		// Token: 0x04001AF7 RID: 6903
		public GClass1360 gclass1360_0;
	}

	// Token: 0x020004CC RID: 1228
	[Attribute2]
	internal enum Enum1
	{
		// Token: 0x04001AF9 RID: 6905
		Neutral,
		// Token: 0x04001AFA RID: 6906
		Great,
		// Token: 0x04001AFB RID: 6907
		Ok,
		// Token: 0x04001AFC RID: 6908
		Miss
	}

	// Token: 0x020004CD RID: 1229
	[Attribute2]
	private struct Struct1
	{
		// Token: 0x04001AFD RID: 6909
		public int int_0;

		// Token: 0x04001AFE RID: 6910
		public GStruct84 gstruct84_0;

		// Token: 0x04001AFF RID: 6911
		public GClass567.Enum1 enum1_0;

		// Token: 0x04001B00 RID: 6912
		public bool bool_0;
	}
}
