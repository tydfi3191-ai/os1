using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using OpenTK;

// Token: 0x0200049F RID: 1183
public sealed class GClass565 : GClass563
{
	// Token: 0x060023F7 RID: 9207 RVA: 0x0001C62B File Offset: 0x0001A82B
	private void method_0(object sender, EventArgs e)
	{
		this.method_17(this.genum123_0, false, null, false);
	}

	// Token: 0x060023F8 RID: 9208 RVA: 0x0001C62B File Offset: 0x0001A82B
	private void method_1(object sender, EventArgs e)
	{
		this.method_17(this.genum123_0, false, null, false);
	}

	// Token: 0x060023F9 RID: 9209 RVA: 0x0001C63C File Offset: 0x0001A83C
	private void method_2(object sender, EventArgs e)
	{
		this.method_35();
		if (GClass1486.gclass1494_11.GetValue() == GEnum218.LocalPerformance)
		{
			this.method_47(false);
		}
	}

	// Token: 0x060023FA RID: 9210 RVA: 0x0001C658 File Offset: 0x0001A858
	private void method_3(object sender, EventArgs e)
	{
		this.method_17(this.genum123_0, false, null, false);
		this.method_35();
	}

	// Token: 0x060023FB RID: 9211 RVA: 0x0001C66F File Offset: 0x0001A86F
	internal void method_4(GClass1051 gclass1051_4)
	{
		if (gclass1051_4 != null)
		{
			this.gclass575_0.method_86(gclass1051_4, true, null, false);
		}
	}

	// Token: 0x060023FC RID: 9212 RVA: 0x000C0E2C File Offset: 0x000BF02C
	private void method_5(object object_0, GClass1051 gclass1051_4)
	{
		this.bool_5 = false;
		GClass1051 gclass = GClass1507.smethod_4();
		if (gclass1051_4 != null)
		{
			GClass1507.SetCurrentBeatmap(gclass1051_4);
		}
		bool flag;
		if (((flag = (gclass != GClass1507.smethod_4())) || this.bool_4) && gclass != null)
		{
			gclass.method_79();
		}
		if (this.gclass560_0 != null)
		{
			GClass1360 gclass2 = GClass1405.gclass1360_0;
			if (gclass2 != null && gclass2.object_0 is GClass934)
			{
				GClass1405.gclass1360_0 = null;
			}
		}
		if (GClass1507.smethod_4() == null)
		{
			return;
		}
		if (flag || this.bool_12)
		{
			this.method_35();
		}
		bool flag2 = true;
		bool bool_ = !flag && (!this.bool_4 || (GClass1519.gclass1531_0 != null && GClass1519.int_4 > 10000 && (double)GClass1519.int_4 < GClass1519.gclass1531_0.double_0 - 10000.0));
		this.bool_4 = false;
		if (!this.gclass575_0.bool_0 && (flag || this.bool_12))
		{
			bool flag3;
			if ((flag3 = (gclass != null && GClass1507.smethod_4().string_11 == gclass.string_11)) && !this.bool_12)
			{
				bool_ = true;
				GClass1519.smethod_23("select-difficulty", 100, (GEnum199)3, false);
			}
			else
			{
				GClass1519.smethod_23("select-expand", 100, (GEnum199)3, false);
			}
			this.method_37();
			if (!GClass1507.smethod_4().bool_8 && GClass1507.smethod_4().bool_4 && !GClass1507.smethod_4().method_63())
			{
				if (!GClass571.smethod_11(true, GClass1507.smethod_4()))
				{
					GClass1233.smethod_4("Beatmap\n\n\"" + GClass1507.smethod_4().string_11 + "\"\n\ncould not be loaded. Files are probably in a bad state, you should delete them.", GStruct88.DarkRed, 10000, delegate
					{
						GClass1187.smethod_50(GClass1507.smethod_4().method_42());
					});
				}
				return;
			}
			if (!this.bool_12 && flag3 && gclass.string_7 == GClass1507.smethod_4().string_7)
			{
				flag2 = false;
			}
			try
			{
				this.method_38(GClass1507.smethod_4(), bool_);
			}
			catch
			{
				GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.SongSelection_AudioError));
				this.bool_5 = true;
			}
			this.bool_12 = false;
			this.gclass1367_0.list_0.Clear();
			this.gclass1367_0.float_3 = 0f;
			this.gclass1367_1.list_0.Clear();
			this.gclass1367_1.float_3 = 0f;
			this.gclass1367_2.list_0.Clear();
			this.gclass1367_2.float_3 = 0f;
			this.gclass1367_3.list_0.Clear();
			this.gclass1367_3.float_3 = 0f;
			this.gclass1367_4.list_0.Clear();
			this.gclass1367_4.float_3 = 0f;
			this.gclass1367_5.list_0.Clear();
			this.gclass1367_5.float_3 = 0f;
			this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2, GClass1187.int_2 + 400, (GEnum264)0));
			this.gclass1367_1.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + 100, GClass1187.int_2 + 500, (GEnum264)0));
			this.gclass1367_2.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + 200, GClass1187.int_2 + 600, (GEnum264)0));
			this.gclass1367_3.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + 200, GClass1187.int_2 + 700, (GEnum264)0));
			this.gclass1367_4.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + 300, GClass1187.int_2 + 800, (GEnum264)0));
			this.gclass1367_5.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + 300, GClass1187.int_2 + 800, (GEnum264)0));
			if (this.gclass1367_11 != null)
			{
				this.gclass1367_11.list_0.Clear();
				this.gclass1367_11.float_3 = 0f;
				this.gclass1367_11.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + 400, GClass1187.int_2 + 900, (GEnum264)0));
			}
			this.method_47(false);
			this.gclass1360_13.list_0.Clear();
			this.gclass1360_13.list_0.Add(new GClass1413(GEnum201.Fade, 0.1f, 0f, GClass1187.int_2, GClass1187.int_2 + 500, (GEnum264)0));
			this.method_32(true);
		}
		if (flag2)
		{
			GClass1187.gclass584_0.method_5((GEnum94)1, null);
		}
	}

	// Token: 0x060023FD RID: 9213 RVA: 0x0001C683 File Offset: 0x0001A883
	private void method_6(object object_0, GClass675 gclass675_1)
	{
		GClass1519.smethod_23("select-expand", 100, (GEnum199)3, false);
	}

	// Token: 0x060023FE RID: 9214 RVA: 0x0001C694 File Offset: 0x0001A894
	private void method_7(object object_0, GClass675 gclass675_1)
	{
		if (gclass675_1 is GClass676)
		{
			if (this.gclass575_0.gclass1494_0.GetValue() == GEnum123.Collection)
			{
				this.method_55(gclass675_1);
				return;
			}
		}
		else
		{
			this.method_54();
		}
	}

	// Token: 0x060023FF RID: 9215 RVA: 0x0001C6C0 File Offset: 0x0001A8C0
	private void method_8(object object_0, GClass675 gclass675_1)
	{
		this.StartPlay();
	}

	// Token: 0x06002400 RID: 9216 RVA: 0x00006E54 File Offset: 0x00005054
	private void method_9(object object_0, GClass675 gclass675_1)
	{
	}

	// Token: 0x06002401 RID: 9217 RVA: 0x000C1308 File Offset: 0x000BF508
	private void method_10(GEnum123 genum123_1)
	{
		GEnum125 genum = this.gclass575_0.gclass1494_1.GetValue();
		switch (genum123_1)
		{
		case GEnum123.Artist:
			genum = GEnum125.Artist;
			break;
		case GEnum123.BPM:
			break;
		case GEnum123.Creator:
			genum = GEnum125.Creator;
			break;
		case GEnum123.Date:
			genum = GEnum125.Date;
			break;
		case GEnum123.Difficulty:
			genum = GEnum125.Difficulty;
			break;
		case GEnum123.Length:
			genum = GEnum125.Length;
			break;
		default:
			if (genum123_1 == GEnum123.Title)
			{
				genum = GEnum125.Title;
			}
			break;
		}
		if (genum != this.gclass575_0.gclass1494_1.GetValue())
		{
			this.gclass575_0.gclass1494_1.SetValue(genum);
			this.gclass1376_1.method_17(genum, true);
		}
	}

	// Token: 0x06002402 RID: 9218 RVA: 0x000C139C File Offset: 0x000BF59C
	private void method_11(object sender, EventArgs e)
	{
		if (sender != null)
		{
			GEnum123 genum = (GEnum123)sender;
			if (genum != this.genum123_0)
			{
				this.method_10(genum);
				this.method_17(genum, false, null, false);
			}
		}
	}

	// Token: 0x06002403 RID: 9219 RVA: 0x000C13D0 File Offset: 0x000BF5D0
	private void method_12(object object_0, List<GClass1051> list_3)
	{
		this.method_25();
		if (!this.bool_7)
		{
			if (this.gclass575_0.list_0.Count == 0)
			{
				this.bool_12 = true;
				GClass589.smethod_5(true, true);
				this.method_17(GEnum123.None, false, null, true);
			}
			else
			{
				this.method_78(true);
			}
			this.method_28();
		}
	}

	// Token: 0x06002404 RID: 9220 RVA: 0x000C1428 File Offset: 0x000BF628
	private void method_13(object sender, EventArgs e)
	{
		if (GClass1595.bool_2)
		{
			this.gclass575_0.method_56();
			this.gclass575_0.method_57();
		}
		else if (this.gclass575_0.bool_0)
		{
			this.gclass575_0.method_56();
		}
		else
		{
			this.gclass575_0.method_54();
		}
		GClass1519.smethod_19(null, "click-short-confirm", 1f, true);
	}

	// Token: 0x06002405 RID: 9221 RVA: 0x0001C6C8 File Offset: 0x0001A8C8
	private void method_14()
	{
		this.gclass1360_8.bool_1 = false;
		if (this.gclass1360_15 != null)
		{
			this.gclass1360_15.bool_1 = false;
		}
		GClass1507.SetCurrentBeatmap(null);
		this.method_47(false);
		GClass1187.gclass584_0.method_5((GEnum94)1, null);
	}

	// Token: 0x06002406 RID: 9222 RVA: 0x0001C703 File Offset: 0x0001A903
	private void method_15()
	{
		this.bool_12 = true;
		this.gclass1360_8.bool_1 = true;
		if (this.gclass1360_15 != null)
		{
			this.gclass1360_15.bool_1 = true;
		}
	}

	// Token: 0x06002407 RID: 9223 RVA: 0x0001C72C File Offset: 0x0001A92C
	private void method_16()
	{
		this.gclass1461_0.method_3(this.genum123_0, true, true);
		this.gclass1376_0.method_17(this.genum123_0, true);
	}

	// Token: 0x06002408 RID: 9224 RVA: 0x000C1494 File Offset: 0x000BF694
	private void method_17(GEnum123 genum123_1, bool bool_14, string string_4, bool bool_15)
	{
		GClass565.GClass682 gclass = new GClass565.GClass682();
		gclass.gclass565_0 = this;
		gclass.genum123_0 = genum123_1;
		gclass.bool_0 = bool_14;
		gclass.string_0 = string_4;
		gclass.bool_1 = bool_15;
		if (!GClass1507.bool_3 && gclass.genum123_0 == GEnum123.Online_Favourites)
		{
			GClass1507.smethod_24(new GDelegate130(gclass.method_0));
			GClass1507.smethod_26();
		}
		if (gclass.genum123_0 == GEnum123.None)
		{
			gclass.genum123_0 = GEnum123.Search;
		}
		this.genum123_0 = gclass.genum123_0;
		this.method_16();
		this.gclass575_0.bool_1 = false;
		this.gclass575_0.method_52(250);
		this.gclass575_0.double_2 = 500.0;
		this.gclass575_0.method_21(gclass.genum123_0, !this.bool_3 && !this.bool_2, new GDelegate130(gclass.method_2));
	}

	// Token: 0x06002409 RID: 9225 RVA: 0x000C1578 File Offset: 0x000BF778
	private void method_18(object sender, EventArgs e)
	{
		GEnum125 genum = (GEnum125)sender;
		if (genum != this.gclass575_0.gclass1494_1.GetValue())
		{
			this.gclass575_0.gclass1494_1.SetValue(genum);
			this.gclass575_0.method_96();
		}
	}

	// Token: 0x0600240A RID: 9226 RVA: 0x000C15BC File Offset: 0x000BF7BC
	internal GClass565(GClass1186 gclass1186_1) : base(gclass1186_1)
	{
		GClass675.smethod_1();
		this.bool_4 = (GClass1187.genum113_2 == GEnum113.Play);
		GClass348 gclass = new GClass348();
		gclass.SetMaxWorkerThreads(1);
		gclass.Method9344(true);
		gclass.SetIdleTimeout(1000);
		gclass.SetThreadPriority(ThreadPriority.BelowNormal);
		this.gclass364_0 = new GClass364(gclass);
		this.gclass1051_0 = GClass1507.smethod_4();
		this.bool_3 = (GClass1187.genum113_1 == GEnum113.SelectPlay);
		this.bool_2 = (GClass1187.genum113_1 == GEnum113.SelectMulti);
		if (!this.bool_2 && this.bool_3)
		{
			GClass567.smethod_1(GClass565.gclass1494_0);
		}
		GClass928.smethod_3();
		GClass1496.smethod_4();
		if (GClass1507.smethod_4() != null)
		{
			GClass1507.smethod_4().list_1.Clear();
		}
		GClass567.gclass934_0 = null;
		object object_ = GClass1328.object_0;
		lock (object_)
		{
			GClass1328.smethod_1(false);
			GClass1328.bool_16 = false;
		}
		this.method_25();
		if ((GClass1507.smethod_4() == null || string.IsNullOrEmpty(GClass1507.smethod_4().string_11) || !GClass1507.smethod_4().bool_4) && (GClass1187.genum113_1 == GEnum113.SelectPlay || GClass1187.genum113_1 == GEnum113.SelectMulti || GClass1187.genum113_1 == GEnum113.SelectEdit))
		{
			if (GClass928.dictionary_1.Count == 0)
			{
				GClass1051 gclass2 = GClass1507.list_0.FirstOrDefault(new Func<GClass1051, bool>(GClass565.GClass683.Instance.method_0));
				if (gclass2 != null)
				{
					GClass589.smethod_6(gclass2, true, true);
				}
				else
				{
					GClass589.smethod_5(true, true);
				}
			}
			else
			{
				GClass589.smethod_5(true, true);
			}
		}
		GClass1595.smethod_4(new GClass1595.GDelegate114(this.method_42));
		GClass1595.smethod_2(new GClass1595.GDelegate113(this.method_41));
		GClass1594.smethod_0(new GClass1594.GDelegate112(this.method_40));
		GClass942.smethod_0(new GClass942.GDelegate83(this.method_72));
		GClass1486.gclass1492_6.SubscribeChanged(new EventHandler(this.method_0));
		GClass1486.gclass1492_7.SubscribeChanged(new EventHandler(this.method_0));
		GClass1486.gclass1491_129.SubscribeChanged(new EventHandler(this.method_1));
		GClass1486.gclass1491_103.SubscribeChanged(new EventHandler(this.method_3));
		GClass1486.gclass1493_0.SubscribeChanged(new EventHandler(this.method_2));
		this.gclass575_0 = new GClass575(gclass1186_1);
		this.gclass575_0.method_2(new GClass575.GDelegate75(this.method_5));
		this.gclass575_0.method_4(new GClass575.GDelegate74(this.method_6));
		this.gclass575_0.method_6(new GClass575.GDelegate74(this.method_7));
		this.gclass575_0.method_8(new GClass575.GDelegate74(this.method_8));
		this.gclass575_0.method_10(new GClass575.GDelegate74(this.method_29));
		this.gclass575_0.method_12(new GClass575.GDelegate74(this.method_9));
		this.gclass575_0.method_14(new GDelegate130(this.method_14));
		this.gclass575_0.method_16(new GDelegate130(this.method_15));
		GClass1507.smethod_1(new GClass1507.GDelegate123(this.method_12));
		if (GClass567.gclass1405_1 != null)
		{
			this.gclass1405_3 = GClass567.gclass1405_1;
		}
		else
		{
			this.gclass1405_3 = new GClass1405(true);
		}
		this.gclass560_0 = new GClass560(new GStruct83(-5, 92, 290, 267), GStruct84.Zero, true, 0f, GEnum192.Default)
		{
			bool_1 = true,
			bool_7 = true
		};
		this.gclass1405_2 = new GClass1405(true);
		this.gclass1405_4 = new GClass1405(true);
		this.gclass1405_1 = new GClass1405(true);
		this.gclass1367_0 = new GClass1367(" ", 18f, new GStruct84(21f, -3f), GStruct84.Zero, 0.79f, true, GStruct88.White, false);
		this.gclass1367_0.GetTextSize();
		this.gclass1405_1.method_11(this.gclass1367_0);
		this.gclass1367_1 = new GClass1367(string.Empty, 12f, new GStruct84(23f, 12f), GStruct84.Zero, 0.79f, true, GStruct88.White, false);
		this.gclass1405_1.method_11(this.gclass1367_1);
		this.gclass1367_2 = new GClass1367(string.Empty, 12f, new GStruct84(1f, 24f), GStruct84.Zero, 0.79f, true, GStruct88.White, false);
		this.gclass1405_1.method_11(this.gclass1367_2);
		this.gclass1367_3 = new GClass1367(string.Empty, 12f, new GStruct84(1f, 36f), GStruct84.Zero, 0.79f, true, GStruct88.White, false);
		this.gclass1405_1.method_11(this.gclass1367_3);
		this.gclass1367_4 = new GClass1367(string.Empty, 8f, new GStruct84(1f, 48f), GStruct84.Zero, 1f, true, GStruct88.White, false);
		this.gclass1405_1.method_11(this.gclass1367_4);
		this.gclass1367_5 = new GClass1367(string.Empty, 8f, new GStruct84(1f, 56f), GStruct84.Zero, 1f, true, GStruct88.White, false);
		this.gclass1405_1.method_11(this.gclass1367_5);
		this.gclass1367_11 = new GClass1367(string.Empty, 8f, new GStruct84(1f, 56f), GStruct84.Zero, 1f, true, new GStruct88(byte.MaxValue, 214, 102), false);
		this.gclass1367_11.string_0 = "pp of a full combo with the selected mods, at these accuracies (100s only)";
		this.gclass1367_11.bool_1 = true;
		this.gclass1405_1.method_11(this.gclass1367_11);
		this.gclass1367_7 = new GClass1367(string.Empty, 20f, new GStruct84(5f, -1f), 1f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 128))
		{
			genum196_0 = (GEnum196)8,
			genum275_0 = GEnum275.TopRight,
			object_0 = 0.0
		};
		this.gclass1405_1.method_11(this.gclass1367_7);
		this.gclass1380_3 = GClass1422.smethod_1("selection-ranked", (GEnum199)1, null);
		this.gclass1380_4 = GClass1422.smethod_1("selection-question", (GEnum199)1, null);
		this.gclass1380_2 = GClass1422.smethod_1("selection-approved", (GEnum199)1, null);
		this.gclass1380_1 = GClass1422.smethod_1("selection-loved", (GEnum199)1, null);
		this.gclass1360_12 = new GClass1360(this.gclass1380_3, (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(12f, 12f), 0.78f, true, GStruct88.TransparentWhite, null);
		this.gclass1405_1.method_11(this.gclass1360_12);
		this.gclass1360_13 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 1f, true, GStruct88.TransparentWhite, null);
		this.gclass1360_13.bool_15 = false;
		this.gclass1360_13.bool_7 = true;
		this.gclass1360_13.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.int_0, (float)GClass1187.gclass1433_0.int_1);
		this.gclass1405_1.method_11(this.gclass1360_13);
		this.gclass1360_9 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)8, GEnum275.TopLeft, (GEnum263)0, new GStruct84(3f, 73f), 0.88f, true, new GStruct88(0, 0, 0, 128), null);
		this.gclass1360_9.float_2 = 1.6f;
		this.gclass1360_9.gstruct84_2 = new GStruct84(3f, 330f);
		this.gclass1360_10 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)8, GEnum275.TopLeft, (GEnum263)0, new GStruct84(3f, 73f), 0.89f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue), null);
		this.gclass1360_10.float_2 = 1.6f;
		this.gclass1360_10.gstruct84_2 = new GStruct84(3f, 20f);
		this.gclass1405_1.method_11(this.gclass1360_9);
		this.gclass1405_1.method_11(this.gclass1360_10);
		if (!this.bool_3 && !this.bool_2)
		{
			GClass565.GClass684 dropHintHover = new GClass565.GClass684();
			GClass942.genum148_0 = GEnum148.None;
			dropHintHover.gclass1360_0 = new GClass1360(GClass1422.smethod_1("selection-drop", (GEnum199)1, null), new GStruct84(117f, 220f), 0.5f, true, GStruct88.White);
			dropHintHover.gclass1360_0.genum275_0 = GEnum275.Centre;
			dropHintHover.gclass1360_0.UpdateOriginOffset();
			dropHintHover.gclass1360_0.float_2 = 0.85f;
			dropHintHover.gclass1360_0.bool_1 = true;
			dropHintHover.gclass1360_0.method_34(delegate(object sender, EventArgs e)
			{
				dropHintHover.gclass1360_0.method_24(0.75f, 2000, (GEnum264)1);
			});
			dropHintHover.gclass1360_0.method_36(new EventHandler(dropHintHover.method_0));
			this.gclass1405_1.method_11(dropHintHover.gclass1360_0);
			GClass1360 gclass3 = new GClass1360(GClass1422.smethod_1("featured", (GEnum199)1, null), new GStruct84(10f, 280f), 0.5f, true, GStruct88.White)
			{
				float_2 = 0.85f
			};
			this.gclass1405_1.method_11(gclass3);
			gclass3 = new GClass1360(GClass1422.smethod_1("featured-hover", (GEnum199)1, null), new GStruct84(10f, 280f), 0.55f, true, GStruct88.White);
			gclass3.float_3 = 0.01f;
			gclass3.bool_1 = true;
			gclass3.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.01f, 1f, 0, 150, (GEnum264)0);
			gclass3.method_2(new EventHandler(GClass565.GClass683.Instance.method_3));
			gclass3.float_2 = 0.85f;
			this.gclass1405_1.method_11(gclass3);
		}
		else
		{
			int num;
			int num2;
			if (!GClass651.smethod_20())
			{
				num = ((GClass1422.smethod_1("selection-mods", (GEnum199)7, null).genum199_0 == (GEnum199)1) ? 1 : 0);
				if (num == 0)
				{
					num2 = 6;
					goto IL_A37;
				}
			}
			else
			{
				num = 1;
			}
			num2 = 12;
			IL_A37:
			GEnum196 genum196_ = (GEnum196)num2;
			GEnum275 genum275_ = (num != 0) ? GEnum275.BottomLeft : GEnum275.TopLeft;
			float float_ = (float)((num == 0) ? 426 : 0);
			float num3 = (float)(GClass1187.gclass1433_0.method_6() ? 140 : 120);
			if (GClass565.bool_11)
			{
				this.gclass1360_17 = new GClass1360(GClass1422.smethod_1("selection-mode", (GEnum199)7, null), genum196_, genum275_, (GEnum263)0, new GStruct84(num3, float_), 0.95f, true, GStruct88.White, null);
				this.gclass1405_1.method_11(this.gclass1360_17);
				this.gclass1360_17 = new GClass1360(GClass1422.smethod_1("selection-mode-over", (GEnum199)7, null), genum196_, genum275_, (GEnum263)0, new GStruct84(num3, float_), 0.96f, true, GStruct88.White, null);
				this.gclass1360_17.float_3 = 0.01f;
				this.gclass1360_17.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.01f, 1f, 0, 100, (GEnum264)0);
				this.gclass1360_17.bool_1 = true;
				this.gclass1360_17.method_34(new EventHandler(GClass565.GClass683.Instance.method_1));
				this.gclass1360_17.method_2(new EventHandler(this.method_76));
				this.gclass1405_1.method_11(this.gclass1360_17);
				this.gclass1448_0 = new GClass1448(this.gclass1405_1);
				float num4 = 80f;
				GStruct84 gstruct = new GStruct84(num3, 344f);
				for (int i = 0; i < 4; i++)
				{
					GClass565.GClass685 modeButton = new GClass565.GClass685();
					modeButton.gclass565_0 = this;
					modeButton.genum149_0 = (GEnum149)i;
					GClass565.GClass685 modeButton2 = modeButton;
					GClass1380 gclass4;
					switch (modeButton.genum149_0)
					{
					case GEnum149.Taiko:
						gclass4 = GClass1422.smethod_1("mode-taiko-med", (GEnum199)7, null);
						break;
					case GEnum149.CatchTheBeat:
						gclass4 = GClass1422.smethod_1("mode-fruits-med", (GEnum199)7, null);
						break;
					case GEnum149.OsuMania:
						gclass4 = GClass1422.smethod_1("mode-mania-med", (GEnum199)7, null);
						break;
					default:
						gclass4 = GClass1422.smethod_1("mode-osu-med", (GEnum199)7, null);
						break;
					}
					modeButton2.gclass1360_0 = new GClass1360(gclass4, (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct + new GStruct84(num4 / 2f, num4 / 2f), 0.991f, true, GStruct88.TransparentWhite, null);
					this.gclass1405_2.method_11(modeButton.gclass1360_0);
					GClass1367 gclass5 = new GClass1367(GClass944.smethod_0(modeButton.genum149_0), 24f, gstruct + new GStruct84(num4 + 10f, num4 / 2f), 0.992f, true, GStruct88.TransparentWhite);
					gclass5.genum275_0 = GEnum275.CentreLeft;
					gclass5.method_53(true);
					gclass5.method_62(true);
					modeButton.gclass1367_0 = gclass5;
					this.gclass1405_2.method_11(modeButton.gclass1367_0);
					GClass1447 gclass6 = new GClass1447(this.gclass1448_0, this.gclass1405_2, new GStruct84(num4 * 3.5f * 1.6f, num4 * 1.6f), gstruct, false);
					gclass6.list_0.Add(modeButton.gclass1360_0);
					gclass6.list_0.Add(modeButton.gclass1367_0);
					gclass6.gclass1360_0.method_34(delegate(object sender, EventArgs e)
					{
						GClass1519.smethod_19(null, "click-short", 1f, false);
						GClass1380 texture = modeButton.gclass1360_0.GetTexture();
						if (texture != null && texture.genum199_0 == (GEnum199)1)
						{
							modeButton.gclass1360_0.method_24(1.1f, 1000, (GEnum264)25);
						}
						modeButton.gclass1367_0.method_18(modeButton.gclass1367_0.gstruct84_0 + new GStruct84(10f, 0f), 300, (GEnum264)1);
					});
					gclass6.gclass1360_0.method_36(delegate(object sender, EventArgs e)
					{
						GClass1380 texture = modeButton.gclass1360_0.GetTexture();
						if (texture != null && texture.genum199_0 == (GEnum199)1)
						{
							modeButton.gclass1360_0.method_24(1f, 1000, (GEnum264)25);
						}
						modeButton.gclass1367_0.method_18(modeButton.gclass1367_0.gstruct84_0, 300, (GEnum264)1);
					});
					gclass6.method_0(new EventHandler(modeButton.OnClick));
					this.gclass1448_0.list_0.Add(gclass6);
					gstruct.Y -= num4;
				}
				num3 += 57.6f;
			}
			if (!this.bool_2)
			{
				this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("selection-mods", (GEnum199)7, null), genum196_, genum275_, (GEnum263)0, new GStruct84(num3, float_), 0.95f, true, GStruct88.White, null);
				this.gclass1405_1.method_11(this.gclass1360_0);
				this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("selection-mods-over", (GEnum199)7, null), genum196_, genum275_, (GEnum263)0, new GStruct84(num3, float_), 0.96f, true, GStruct88.White, null);
				this.gclass1360_0.float_3 = 0.01f;
				this.gclass1360_0.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.01f, 1f, 0, 100, (GEnum264)0);
				this.gclass1360_0.method_34(new EventHandler(GClass565.GClass683.Instance.method_2));
				this.gclass1360_0.bool_1 = true;
				this.gclass1360_0.method_2(new EventHandler(this.method_73));
				this.gclass1405_1.method_11(this.gclass1360_0);
				num3 += 48f;
			}
			if (this.bool_2 || this.bool_3)
			{
				this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("selection-random", (GEnum199)7, null), genum196_, genum275_, (GEnum263)0, new GStruct84(num3, float_), 0.95f, true, GStruct88.White, null);
				this.gclass1405_1.method_11(this.gclass1360_2);
				this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("selection-random-over", (GEnum199)7, null), genum196_, genum275_, (GEnum263)0, new GStruct84(num3, float_), 0.96f, true, GStruct88.White, null);
				this.gclass1360_2.float_3 = 0.01f;
				this.gclass1360_2.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.01f, 1f, 0, 100, (GEnum264)0);
				this.gclass1360_2.method_34(delegate(object sender, EventArgs e)
				{
					GClass1519.smethod_19(null, "click-short", 1f, false);
				});
				this.gclass1360_2.bool_1 = true;
				this.gclass1360_2.method_2(new EventHandler(this.method_13));
				this.gclass1405_1.method_11(this.gclass1360_2);
				num3 += 48f;
			}
			this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("selection-options", (GEnum199)7, null), genum196_, genum275_, (GEnum263)0, new GStruct84(num3, float_), 0.95f, true, GStruct88.White, null);
			this.gclass1405_1.method_11(this.gclass1360_1);
			this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("selection-options-over", (GEnum199)7, null), genum196_, genum275_, (GEnum263)0, new GStruct84(num3, float_), 0.96f, true, GStruct88.White, null);
			this.gclass1360_1.float_3 = 0.01f;
			this.gclass1360_1.method_34(delegate(object sender, EventArgs e)
			{
				GClass1519.smethod_19(null, "click-short", 1f, false);
			});
			this.gclass1360_1.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.01f, 1f, 0, 100, (GEnum264)0);
			this.gclass1360_1.bool_1 = true;
			this.gclass1360_1.method_2(new EventHandler(this.method_26));
			this.gclass1405_1.method_11(this.gclass1360_1);
			num3 += 48f;
			num3 += 48f;
			GClass1187.gclass1279_0.method_15(new GStruct84(num3, 429f), false, 0);
			this.gclass1405_1.method_13<GClass1360>(GClass1187.gclass1279_0.list_0);
			Class62.smethod_6();
		}
		if (this.bool_3 || this.bool_2)
		{
			if (!Class156.bool_0)
			{
				new GStruct88(30, 30, 30);
			}
			else
			{
				GStruct88 black = GStruct88.Black;
			}
			this.gclass1376_2 = new GClass1376(this.gclass1405_1, string.Empty, new GStruct84(5f, 73.5f), 190f, 1f);
			this.gclass1376_2.gclass1367_0.method_59(new GStruct88(31, 184, byte.MaxValue, 180));
			this.gclass1376_2.gclass1367_0.method_65(14f);
			if (GClass1486.gclass1494_11.GetValue() == GEnum218.Country || GClass1486.gclass1494_11.GetValue() == GEnum218.Friends)
			{
				GClass1486.gclass1494_11.SetValue(GEnum218.Top);
			}
			this.gclass1376_2.method_9(GClass1311.smethod_0(GEnum116.SongSelection_Rank_Local), GEnum218.Local);
			this.gclass1376_2.method_9("Local Ranking (pp)", GEnum218.LocalPerformance);
			if (GClass516.FullyOffline)
			{
				if (GClass1486.gclass1494_11.GetValue() != GEnum218.Local && GClass1486.gclass1494_11.GetValue() != GEnum218.LocalPerformance)
				{
					GClass1486.gclass1494_11.SetValue(GEnum218.Local);
				}
			}
			else
			{
				this.gclass1376_2.method_9(GClass1311.smethod_0(GEnum116.SongSelection_Rank_Top), GEnum218.Top);
				this.gclass1376_2.method_9(GClass1311.smethod_0(GEnum116.SongSelection_Rank_Mod), GEnum218.SelectedMod);
			}
			this.gclass1376_2.method_17(GClass1486.gclass1494_11.GetValue(), true);
			this.gclass1376_2.method_0(new EventHandler(this.method_53));
		}
		this.gclass1360_3 = new GClass1360(GClass1422.smethod_1("rank-forum", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(214f, 81f), 0.95f, true, GStruct88.TransparentWhite, null);
		this.gclass1360_3.int_3 = 25;
		this.gclass1360_3.int_2 = 25;
		this.gclass1360_3.method_2(delegate(object sender, EventArgs e)
		{
			GClass539 gclass9 = new GClass539(GClass1311.smethod_0(GEnum116.SongSelection_OpenOptions), true);
			gclass9.method_6(GClass1311.smethod_0(GEnum116.SongSelection_ListingScores), GStruct88.OrangeRed, new EventHandler(GClass565.GClass683.Instance.method_10), true, false, true);
			gclass9.method_6(GClass1311.smethod_0(GEnum116.SongSelection_Topic), GStruct88.YellowGreen, new EventHandler(GClass565.GClass683.Instance.method_11), true, false, true);
			gclass9.method_6(GClass1311.smethod_0(GEnum116.General_Cancel), GStruct88.Gray, null, true, false, true);
			GClass1187.smethod_10(gclass9);
		});
		this.gclass1360_3.bool_1 = true;
		this.gclass1360_3.string_0 = GClass1311.smethod_0(GEnum116.SongSelection_WebAccess);
		this.gclass1360_3.gclass1413_0 = new GClass1413(GEnum201.Scale, 1.1f, 1f, 0, 50, (GEnum264)0);
		this.gclass1405_1.method_11(this.gclass1360_3);
		this.gclass1360_6 = new GClass1360(GClass1422.smethod_1("menu-nekiosu", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(40f, 450f), 0.9f, true, GStruct88.White, null);
		this.gclass1360_6.float_2 = 0.4f;
		this.gclass1405_1.method_11(this.gclass1360_6);
		this.gclass1360_7 = new GClass1360(GClass1422.smethod_1("menu-nekiosu", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(40f, 450f), 0.91f, true, GStruct88.White, null);
		this.gclass1360_7.float_2 = 0.4f;
		this.gclass1405_1.method_11(this.gclass1360_7);
		this.gclass1360_8 = new GClass1364(GClass1422.smethod_1("menu-nekiosu", (GEnum199)1, null), new GStruct84(40f, 450f), 1f, true, GStruct88.White, 250)
		{
			genum196_0 = (GEnum196)8,
			genum275_0 = GEnum275.Centre
		};
		this.gclass1360_8.float_3 = 0.01f;
		this.gclass1360_8.method_2(new EventHandler(this.method_75));
		this.gclass1360_8.bool_1 = true;
		this.gclass1360_8.float_2 = 0.55f;
		this.gclass1360_8.float_4 = -100f;
		this.gclass1360_8.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.01f, 1f, 0, 100, (GEnum264)0);
		this.gclass1405_1.method_11(this.gclass1360_8);
		this.gclass1345_0 = new GClass1345(new EventHandler(this.method_27), true, false);
		if (!this.bool_2)
		{
			this.gclass1405_1.method_13<GClass1360>(this.gclass1345_0.list_0);
		}
		this.gclass1461_0 = new GClass1461(this.gclass1405_1, 6, new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 55), 49f), 0.87f, true, GStruct88.Crimson, 0, true);
		this.gclass1461_0.float_1 = 0.8f;
		GClass1367 gclass7 = new GClass1367(GClass1311.smethod_0(GEnum116.SongSelection_Sort), 22f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 130), 40f), 0.86f, true, new GStruct88(174, 210, 139))
		{
			genum275_0 = GEnum275.BottomRight
		};
		this.gclass1405_1.method_11(gclass7);
		float x = gclass7.GetTextSize().X;
		this.gclass1367_10 = new GClass1367(" ", 12f, new GStruct84(5f, -1f), 1f, true, GStruct88.White)
		{
			genum196_0 = (GEnum196)8,
			genum275_0 = GEnum275.TopRight,
			float_3 = 0f
		};
		this.gclass1405_1.method_11(this.gclass1367_10);
		this.gclass1376_1 = new GClass1376(this.gclass1405_1, "Choice2", new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 130), 18f));
		this.gclass1376_1.gstruct88_1 = new GStruct88(174, 210, 139);
		this.gclass1376_1.gclass1367_0.method_59(GClass1607.smethod_2(this.gclass1376_1.gstruct88_1, 0.2f));
		this.gclass1376_1.gclass1367_0.int_8 = 1;
		gclass7 = new GClass1367(GClass1311.smethod_0(GEnum116.SongSelection_Group), 22f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 140 - 118) - x, 40f), 0.86f, true, new GStruct88(146, 195, 230))
		{
			genum275_0 = GEnum275.BottomRight
		};
		this.gclass1405_1.method_11(gclass7);
		this.gclass1376_0 = new GClass1376(this.gclass1405_1, "Choice1", new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 140 - 118) - x, 18f));
		this.gclass1376_0.gstruct88_1 = new GStruct88(146, 195, 230);
		this.gclass1376_0.gclass1367_0.method_59(GClass1607.smethod_2(this.gclass1376_0.gstruct88_1, 0.2f));
		this.gclass1376_0.gclass1367_0.int_8 = 1;
		this.gclass1376_0.method_0(delegate(object sender, EventArgs e)
		{
			this.method_11(sender, null);
		});
		this.gclass1376_1.method_0(new EventHandler(this.method_18));
		this.gclass1376_1.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByArtist), GEnum125.Artist);
		this.gclass1376_1.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByBPM), GEnum125.BPM);
		this.gclass1376_1.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByCreator), GEnum125.Creator);
		this.gclass1376_1.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByDateAdded), GEnum125.Date);
		this.gclass1376_1.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByDifficulty), GEnum125.Difficulty);
		this.gclass1376_1.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByLength), GEnum125.Length);
		this.gclass1376_1.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByRankAchieved), GEnum125.Rank);
		this.gclass1376_1.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByTitle), GEnum125.Title);
		this.gclass1376_1.list_0.ForEach(new Action<GClass1360>(GClass565.GClass683.Instance.method_4));
		this.gclass1376_1.method_17(this.gclass575_0.gclass1494_1.GetValue(), true);
		this.gclass1461_0.AddTab(GClass1311.smethod_0(GEnum116.SongSelection_NoGrouping), GEnum123.Search, false);
		if (!this.bool_3 && !this.bool_2)
		{
			this.gclass1461_0.AddTab(GClass1311.smethod_0(GEnum116.SongSelection_MyMaps), GEnum123.My_Maps, false);
			this.gclass1461_0.AddTab(GClass1311.smethod_0(GEnum116.SongSelection_ByCreator), GEnum123.Creator, false);
		}
		else
		{
			this.gclass1461_0.AddTab(GClass1311.smethod_0(GEnum116.SongSelection_ByDifficulty), GEnum123.Difficulty, false);
			this.gclass1461_0.AddTab(GClass1311.smethod_0(GEnum116.SongSelection_ByArtist), GEnum123.Artist, false);
		}
		this.gclass1461_0.AddTab(GClass1311.smethod_0(GEnum116.SongSelection_RecentlyPlayed), GEnum123.Last_Played, false);
		if (GClass1187.gclass1433_0.method_0() > 720)
		{
			this.gclass1461_0.AddTab(GClass1311.smethod_0(GEnum116.SongSelection_Collections), GEnum123.Collection, false);
		}
		this.gclass1461_0.method_0(new EventHandler(this.method_11));
		this.gclass1367_9 = new GClass1367(GClass1311.smethod_0(GEnum116.SongSelection_Search), 13f, new GStruct84(220f, 54f), GStruct84.Zero, 0.81f, true, GStruct88.White, false);
		this.gclass1367_9.genum196_0 = (GEnum196)8;
		this.gclass1367_9.method_53(true);
		this.gclass1367_9.method_61(GStruct88.GreenYellow);
		this.gclass1405_1.method_11(this.gclass1367_9);
		this.gclass1415_0 = new GClass1415(13, new GStruct84(this.gclass1367_9.method_26().X + this.gclass1367_9.GetTextSize().X, 54f), 174f, true, 0.98f);
		this.gclass1415_0.method_21(false);
		this.gclass1415_0.method_23(!GClass1187.gclass582_0.method_10());
		this.gclass1415_0.method_25(GClass1311.smethod_0(GEnum116.SongSelection_TypeToBegin));
		this.gclass1415_0.gclass1367_0.method_53(true);
		this.gclass1415_0.method_3(new GClass1414.GDelegate118(this.method_77));
		this.gclass1405_1.method_13<GClass1360>(this.gclass1415_0.list_0);
		this.gclass1367_8 = new GClass1367(string.Empty, 11f, new GStruct84(220f, 66f), GStruct84.Zero, 0.81f, true, GStruct88.White, false);
		this.gclass1367_8.method_53(true);
		this.gclass1367_8.genum196_0 = (GEnum196)8;
		this.gclass1405_1.method_11(this.gclass1367_8);
		this.gclass1360_11 = new GClass1360(GClass1422.smethod_1("menu-button-background", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(14f, 46f), 0.69f, true, new GStruct88(0, 0, 0, 102), null);
		this.gclass1405_1.method_11(this.gclass1360_11);
		this.gclass1360_16 = new GClass1360(GClass1422.smethod_1("songselect-top", (GEnum199)7, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, 0f), 0.7f, true, GStruct88.White, null);
		this.gclass1405_1.method_11(this.gclass1360_16);
		if (GClass1187.gclass1433_0.int_0 > 1366)
		{
			this.gclass1360_16 = new GClass1360(GClass1422.smethod_1("songselect-top", (GEnum199)7, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(1365f / GClass1187.gclass1433_0.method_2(), 0f), 0.7f, true, GStruct88.White, null);
			this.gclass1360_16.int_4 = 1365;
			this.gclass1360_16.int_3 = 1;
			this.gclass1360_16.gstruct84_2 = new GStruct84((float)(GClass1187.gclass1433_0.int_0 - 1365), 1f);
			this.gclass1405_1.method_11(this.gclass1360_16);
		}
		GClass1360 gclass8 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(0f, -10f), 0f, true, GStruct88.Black, null)
		{
			gstruct84_2 = new GStruct84((float)(GClass1187.gclass1433_0.method_0() + 1) * 1.6f, 97f),
			bool_1 = true
		};
		if (this.gclass1360_16.GetTexture().genum199_0 != (GEnum199)1)
		{
			gclass8.float_3 = 0.001f;
		}
		this.gclass1405_1.method_11(gclass8);
		gclass8 = new GClass1360(GClass1422.smethod_1("songselect-bottom", (GEnum199)7, null), (GEnum196)6, GEnum275.BottomLeft, (GEnum263)0, new GStruct84(0f, 480f), 0.7f, true, GStruct88.White, null);
		gclass8.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.method_2() / ((float)gclass8.int_3 * 0.625f), 1f);
		gclass8.bool_1 = true;
		this.gclass1405_1.method_11(gclass8);
		this.gclass1360_18 = GClass757.smethod_0(GStruct88.White);
		this.gclass1360_18.genum196_0 = (GEnum196)6;
		this.gclass1360_18.gstruct84_1 = new GStruct84(118f, 200f);
		this.gclass1360_18.method_15(0, (GEnum264)0, 0);
		this.gclass1405_1.method_11(this.gclass1360_18);
		bool flag2;
		if (flag2 = (GClass1507.gclass1051_0 != null))
		{
			GClass1507.SetCurrentBeatmap(GClass1507.gclass1051_0);
			GClass1507.gclass1051_0 = null;
		}
		this.method_17(this.gclass575_0.gclass1494_0.GetValue(), GClass565.string_1 != null || flag2, GClass565.string_1, flag2);
		GClass565.string_1 = null;
		if (!string.IsNullOrEmpty(GClass565.string_0))
		{
			this.gclass1415_0.SetText(GClass565.string_0);
			this.method_78(true);
			GClass565.string_0 = null;
		}
		GClass1187.smethod_54(delegate
		{
			if (GClass1187.genum113_0 != GEnum113.Menu)
			{
				GClass565.string_0 = (string.IsNullOrEmpty(this.gclass1415_0.GetText()) ? null : this.gclass1415_0.GetText());
			}
		});
		this.gclass1367_6 = new GClass1367(string.Empty, 30f, new GStruct84(60f, 397f), 0.3f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 128));
		this.gclass1367_6.method_63(true);
		this.gclass1405_1.method_11(this.gclass1367_6);
		this.method_70();
	}

	// Token: 0x0600240B RID: 9227 RVA: 0x0001C75F File Offset: 0x0001A95F
	private bool method_19()
	{
		return this.bool_0;
	}

	// Token: 0x0600240C RID: 9228 RVA: 0x0001C767 File Offset: 0x0001A967
	private void method_20(bool bool_14)
	{
		this.bool_0 = bool_14;
		this.gclass575_0.bool_1 = this.bool_0;
	}

	// Token: 0x0600240D RID: 9229 RVA: 0x0001C781 File Offset: 0x0001A981
	private bool method_21()
	{
		return GClass1486.gclass1494_11 != GEnum218.Local && GClass1486.gclass1494_11 != GEnum218.LocalPerformance;
	}

	// Token: 0x0600240E RID: 9230 RVA: 0x000C34FC File Offset: 0x000C16FC
	private void method_22()
	{
		if (this.int_3 != GClass1291.Version)
		{
			this.int_3 = GClass1291.Version;
			GClass1051 gclass = GClass1507.smethod_4();
			if (gclass != null)
			{
				this.method_37();
				int num = (int)(gclass.genum215_0 * (GEnum215)2 + ((gclass.bool_18 > false) ? 1 : 0));
				if (gclass != this.gclass1051_2 || num != this.int_4)
				{
					bool flag = gclass == this.gclass1051_2;
					this.gclass1051_2 = gclass;
					this.int_4 = num;
					if (flag)
					{
						this.method_47(false);
					}
				}
			}
		}
		if (this.bool_3)
		{
			if (GClass1187.genum113_1 == GEnum113.SelectPlay)
			{
				GEnum148 genum148_ = GClass942.genum148_0;
				GClass1123 gclass2 = GClass1124.smethod_15(genum148_);
				double num2 = GClass1124.smethod_16(genum148_, gclass2) * 100.0;
				bool flag2 = (genum148_ & GEnum148.Nightcore) != GEnum148.None || (gclass2 != null && gclass2.AdjustPitch);
				if (!GClass1486.gclass1491_5.method_0())
				{
					num2 = 100.0;
					flag2 = false;
				}
				GClass1531 gclass3 = GClass1519.gclass1531_0;
				float num3 = GClass1121.Current;
				if ((Math.Abs(num2 - 100.0) > 0.01 || num3 != 0f) && gclass3 != null && !gclass3.bool_0 && gclass3.IsDirectStream() && gclass3.gclass1051_0 != null && gclass3 != this.gclass1531_0)
				{
					this.gclass1531_0 = gclass3;
					try
					{
						int num4 = GClass1519.int_4;
						bool flag3 = GClass1519.genum277_0 == (GEnum277)1;
						GClass1519.smethod_98(gclass3.gclass1051_0, false, false, true, false);
						GClass1519.gclass1531_0.Seek((double)num4);
						if (flag3)
						{
							GClass1519.gclass1531_0.Play(false);
						}
					}
					catch (Exception)
					{
						return;
					}
				}
				if (GClass1519.bool_5 != flag2 || Math.Abs(GClass1519.smethod_37() - num2) > 0.01)
				{
					GClass1519.bool_5 = flag2;
					GClass1519.smethod_38(num2);
				}
				GClass1531 gclass4 = GClass1519.gclass1531_0;
				if (gclass4 == null)
				{
					return;
				}
				gclass4.SetPitchShift(num3);
				return;
			}
		}
	}

	// Token: 0x0600240F RID: 9231 RVA: 0x000C36CC File Offset: 0x000C18CC
	private void method_23()
	{
		if (this.bool_3 && GClass1187.genum113_1 != GEnum113.Play && GClass1187.genum113_0 != GEnum113.Play)
		{
			GClass1519.bool_5 = false;
			GClass1519.smethod_38(100.0);
			GClass1531 gclass = GClass1519.gclass1531_0;
			if (gclass == null)
			{
				return;
			}
			gclass.SetPitchShift(0f);
		}
	}

	// Token: 0x06002410 RID: 9232 RVA: 0x000C371C File Offset: 0x000C191C
	protected override void Dispose(bool bool_14)
	{
		this.method_23();
		if (this.gclass575_0.bool_0)
		{
			this.gclass575_0.method_56();
			this.method_39(true);
		}
		bool flag = GClass1187.genum113_1 == GEnum113.Play;
		this.method_24(flag);
		this.gclass575_0.Dispose();
		GClass1376 gclass = this.gclass1376_2;
		if (gclass != null)
		{
			gclass.method_16();
		}
		GClass1376 gclass2 = this.gclass1376_1;
		if (gclass2 != null)
		{
			gclass2.method_16();
		}
		GClass1376 gclass3 = this.gclass1376_0;
		if (gclass3 != null)
		{
			gclass3.method_16();
		}
		if (this.gclass1448_0 != null)
		{
			this.gclass1448_0.Dispose();
		}
		if (this.gclass1405_1 != null)
		{
			this.gclass1405_1.Dispose();
		}
		if (this.gclass1405_2 != null)
		{
			this.gclass1405_2.Dispose();
		}
		if (this.gclass1405_4 != null)
		{
			this.gclass1405_4.Dispose();
		}
		if (this.gclass560_0 != null)
		{
			this.gclass560_0.Dispose();
		}
		if (!flag)
		{
			this.gclass1405_3.Dispose();
		}
		this.bool_7 = true;
		base.Dispose(bool_14);
	}

	// Token: 0x06002411 RID: 9233 RVA: 0x000C3818 File Offset: 0x000C1A18
	private void method_24(bool bool_14)
	{
		if (this.bool_8)
		{
			return;
		}
		if (bool_14)
		{
			this.gclass1405_3.list_2.ForEach(new Action<GClass1357>(GClass565.GClass683.Instance.method_5));
			GClass567.gclass1405_1 = this.gclass1405_3;
		}
		try
		{
			GClass364 calculator = this.gclass364_0;
			new Thread(delegate()
			{
				try
				{
					calculator.Method4890(true, 5000);
					calculator.Dispose();
				}
				catch
				{
				}
			})
			{
				IsBackground = true,
				Name = "Song select difficulty shutdown"
			}.Start();
		}
		catch
		{
		}
		GClass565.bool_11 = true;
		GClass565.gclass1494_0.SetValue(GClass567.smethod_0());
		GClass1595.smethod_5(new GClass1595.GDelegate114(this.method_42));
		GClass1595.smethod_3(new GClass1595.GDelegate113(this.method_41));
		GClass1594.smethod_1(new GClass1594.GDelegate112(this.method_40));
		GClass1507.smethod_2(new GClass1507.GDelegate123(this.method_12));
		this.gclass575_0.method_3(new GClass575.GDelegate75(this.method_5));
		this.gclass575_0.method_5(new GClass575.GDelegate74(this.method_6));
		this.gclass575_0.method_7(new GClass575.GDelegate74(this.method_7));
		this.gclass575_0.method_9(new GClass575.GDelegate74(this.method_8));
		this.gclass575_0.method_11(new GClass575.GDelegate74(this.method_29));
		this.gclass575_0.method_13(new GClass575.GDelegate74(this.method_9));
		this.gclass575_0.method_15(new GDelegate130(this.method_14));
		this.gclass575_0.method_17(new GDelegate130(this.method_15));
		GClass676 gclass = this.gclass575_0.method_72();
		GClass565.string_1 = ((gclass == null || !gclass.method_20()) ? null : gclass.GetDisplayTitle());
		GClass942.smethod_1(new GClass942.GDelegate83(this.method_72));
		GClass1486.gclass1492_6.UnsubscribeChanged(new EventHandler(this.method_0));
		GClass1486.gclass1492_7.UnsubscribeChanged(new EventHandler(this.method_0));
		GClass1486.gclass1491_129.UnsubscribeChanged(new EventHandler(this.method_1));
		GClass1486.gclass1491_103.UnsubscribeChanged(new EventHandler(this.method_3));
		GClass1486.gclass1493_0.UnsubscribeChanged(new EventHandler(this.method_2));
		if (this.thread_0 != null)
		{
			this.thread_0.Abort();
		}
		this.gclass1415_0.Dispose();
		this.bool_8 = true;
	}

	// Token: 0x06002412 RID: 9234 RVA: 0x000C3A84 File Offset: 0x000C1C84
	private bool method_25()
	{
		if (GClass1507.list_0.Count != 0 && (!this.bool_3 || GClass1507.list_0.Count - GClass1507.int_2 != 0))
		{
			return true;
		}
		this.bool_7 = true;
		if (Class156.bool_0 && !GClass516.FullyOffline)
		{
			GClass1187.SetMode(GEnum113.OnlineSelection, false);
		}
		else
		{
			int num = 5000;
			GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.SongSelection_NoBeatmaps), 5000, (GEnum197)0);
			GClass1187.gclass621_0.method_1(new GDelegate130(GClass565.GClass683.Instance.method_12), 2500, false);
			GClass1187.gclass621_0.method_1(delegate
			{
				GClass1187.SetMode(GEnum113.Menu, false);
			}, num, false);
		}
		return false;
	}

	// Token: 0x06002413 RID: 9235 RVA: 0x000C3B44 File Offset: 0x000C1D44
	private void method_26(object sender, EventArgs e)
	{
		GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
		this.method_54();
	}

	// Token: 0x06002414 RID: 9236 RVA: 0x000C3B70 File Offset: 0x000C1D70
	public override void Update()
	{
		this.method_22();
		if (GClass1187.gclass539_0 != null)
		{
			this.bool_6 = true;
			this.method_20(false);
		}
		if (!this.bool_1)
		{
			GClass1327.smethod_3(14000);
			this.gclass560_0.Update();
			if (this.gclass1360_4 != null && GClass1187.bool_4)
			{
				this.gclass1360_4.float_3 = (float)((80.0 - GClass1519.double_3 * 30.0) / 255.0) * ((this.gclass1360_14 == null) ? 1f : (1f - this.gclass1360_14.float_3 / 2f));
			}
			if (GClass1187.gclass539_0 == null && this.bool_6)
			{
				this.bool_6 = false;
				this.method_20(true);
			}
			this.gclass1415_0.method_23(this.method_19() && !GClass1187.gclass582_0.method_10());
		}
		if (this.gclass1360_13.float_3 > 0f && GClass1187.genum102_0 == (GEnum102)2)
		{
			GClass1346.float_1 = 0.004f;
			GClass1346.float_2 = 0f;
			GClass1346.bool_1 = true;
			GClass1346.bool_2 = false;
			GClass1346.bool_0 = true;
			GClass1346.float_0 = this.gclass1360_13.float_3 / 1.18f;
		}
		string text = GClass942.smethod_13(GClass942.genum148_0, false);
		GClass1123 gclass = this.bool_3 ? GClass1124.smethod_15(GClass942.genum148_0) : null;
		if (gclass != null && GClass1124.smethod_10(GClass942.genum148_0))
		{
			text = text + " (" + gclass.method_0() + ")";
		}
		if (this.bool_3 && GClass1117.Enabled)
		{
			text = text + ((text.Length > 0) ? "," : string.Empty) + "DifficultyAdjust";
		}
		if (this.bool_3 && GClass1120.smethod_2(GClass567.smethod_0()))
		{
			text = text + ((text.Length > 0) ? "," : string.Empty) + "NoNotelock";
		}
		if (this.bool_3 && GClass1122.Enabled)
		{
			text = text + ((text.Length > 0) ? "," : string.Empty) + "Practice";
		}
		if (this.bool_3 && GClass1121.Enabled)
		{
			text = text + ((text.Length > 0) ? "," : string.Empty) + "Pitch " + GClass1121.smethod_2(GClass1121.Semitones);
		}
		if (this.bool_3)
		{
			GClass1116 gclass2 = GClass1116.smethod_12(GClass567.smethod_0(), GClass942.genum148_0);
			if (gclass2 != null)
			{
				foreach (string str in gclass2.method_1())
				{
					text = text + ((text.Length > 0) ? "," : string.Empty) + str;
				}
			}
		}
		this.gclass1367_6.SetText(text);
		if (!this.bool_7)
		{
			this.method_78(false);
			this.gclass575_0.bool_2 = (GClass1405.gclass1360_0 == null);
			this.gclass575_0.Update();
			if (!this.bool_1 && this.gclass575_0.bool_1)
			{
				this.gclass575_0.double_2 = 0.0;
			}
			this.method_32(false);
			if (!this.bool_8)
			{
				this.method_39(false);
				this.method_30();
			}
			this.method_43();
			this.gclass1360_10.method_18(new GStruct84(this.gclass1360_10.gstruct84_1.X, 73f + (float)(310.0 * this.gclass575_0.method_59())), 30, (GEnum264)1);
			base.Update();
		}
	}

	// Token: 0x06002415 RID: 9237 RVA: 0x000C3F0C File Offset: 0x000C210C
	public override void Draw()
	{
		if (this.bool_7)
		{
			return;
		}
		if (this.gclass575_0.bool_1 && !this.bool_1 && this.gclass575_0.method_77() && this.gclass575_0.method_74().method_14() && !this.gclass575_0.bool_0 && GClass1519.int_4 != GClass1519.int_6 && GClass1519.smethod_74() && GClass1519.smethod_75() > 150.0 && Math.Abs((double)(GClass1519.int_4 + 300) - GClass1519.smethod_78()) % GClass1519.smethod_75() < Math.Min(100.0, GClass1519.smethod_75() / 10.0))
		{
			if (this.gclass1380_0 == null)
			{
				this.gclass1380_0 = GClass1422.smethod_1("star2", (GEnum199)7, null);
			}
			for (int i = 0; i < 5; i++)
			{
				GClass1360 gclass = new GClass1360(this.gclass1380_0, (GEnum196)8, GEnum275.Centre, (GEnum263)0, GStruct84.Zero, 0.111f, false, GStruct88.White, null);
				gclass.bool_7 = true;
				gclass.float_2 = 0.8f;
				GClass1413 gclass2 = new GClass1413(GEnum201.Scale, 1f, 2f, GClass1187.int_2, GClass1187.int_2 + 1000, (GEnum264)0);
				gclass2.genum264_0 = (GEnum264)1;
				gclass.list_0.Add(gclass2);
				gclass2 = new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2, GClass1187.int_2 + 1000, (GEnum264)0);
				gclass2.genum264_0 = (GEnum264)1;
				gclass.list_0.Add(gclass2);
				gclass2 = new GClass1413(GEnum201.Rotation, GClass1545.smethod_6(-2f, 2f), GClass1545.smethod_6(-2f, 2f), GClass1187.int_2, GClass1187.int_2 + 1000, (GEnum264)0);
				gclass2.genum264_0 = (GEnum264)1;
				gclass.list_0.Add(gclass2);
				GStruct84 gstruct = new GStruct84(-100f, (float)(this.gclass575_0.method_74().vector2d_0.Y + this.gclass575_0.method_61()) + (float)GClass1545.smethod_1(-20, 20));
				GStruct84 gstruct84_ = gstruct + new GStruct84((float)GClass1545.smethod_1(140, 900), 0f);
				gclass2 = new GClass1413(gstruct, gstruct84_, GClass1187.int_2, GClass1187.int_2 + 1000, (GEnum264)0);
				gclass2.genum264_0 = (GEnum264)1;
				gclass.list_0.Add(gclass2);
				this.gclass1405_3.method_11(gclass);
			}
		}
		int num = GClass1187.int_2 % 1000;
		int num2 = 1000;
		if (GClass1507.smethod_4() != null && !this.gclass575_0.bool_0 && GClass1519.smethod_74() && GClass1519.smethod_63() > 0.0)
		{
			num = (int)(GClass1519.smethod_63() % GClass1519.smethod_75());
			num2 = (int)GClass1519.smethod_75();
		}
		this.gclass1360_6.float_2 = GClass1614.smethod_7((float)num, 0.45f, 0.4f, (float)num2);
		this.gclass1360_7.float_3 = GClass1614.smethod_7((float)num, 0.7f, 0f, (float)num2);
		this.gclass1360_7.float_2 = GClass1614.smethod_7((float)num, 0.45f, 0.49f, (float)num2);
		base.Draw();
		this.gclass1405_3.method_21();
		this.gclass575_0.Draw();
		this.gclass1405_4.method_21();
		this.gclass560_0.method_20();
		this.gclass1405_2.method_21();
		this.gclass1405_1.method_21();
	}

	// Token: 0x06002416 RID: 9238 RVA: 0x000C4284 File Offset: 0x000C2484
	public override void Initialize()
	{
		if (this.method_25())
		{
			base.Initialize();
			GClass942.smethod_6(GEnum148.None);
			bool flag = this.gclass575_0.bool_1;
			this.method_20(true);
			this.gclass575_0.bool_1 = flag;
			if (!GClass565.bool_13 && (this.bool_3 || this.bool_2) && (!GClass1486.gclass1492_6.method_4() || !GClass1486.gclass1492_7.method_4()))
			{
				GClass565.bool_13 = true;
				GClass1233.smethod_4(GClass1311.smethod_0(GEnum116.SongSelection_DifficultyFilteredWarning), GStruct88.Beige, 10000, new GDelegate130(GClass565.GClass683.Instance.method_16));
			}
		}
	}

	// Token: 0x06002417 RID: 9239 RVA: 0x000C4328 File Offset: 0x000C2528
	private void method_27(object sender, EventArgs e)
	{
		this.method_20(false);
		if (this.bool_2)
		{
			if (this.gclass1051_0 != null)
			{
				GClass1507.SetCurrentBeatmap(this.gclass1051_0);
				try
				{
					GClass1519.smethod_98(GClass1507.smethod_4(), false, true, true, false);
				}
				catch
				{
				}
			}
			GClass1187.SetMode(GEnum113.MatchSetup, false);
			return;
		}
		GClass1187.SetMode(GEnum113.Menu, false);
	}

	// Token: 0x06002418 RID: 9240 RVA: 0x000C438C File Offset: 0x000C258C
	private static List<string> smethod_0(string string_4)
	{
		GClass565.GClass687 quoteState = new GClass565.GClass687();
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		quoteState.int_1 = string_4.Count((char char_0) => char_0 == '"');
		if (quoteState.int_1 % 2 != 0)
		{
			quoteState.int_1--;
		}
		quoteState.int_0 = 0;
		quoteState.char_0 = ' ';
		quoteState.bool_0 = false;
		Func<bool> func = () => quoteState.int_0 < quoteState.int_1 && (quoteState.bool_0 || quoteState.char_0 == '=');
		foreach (char c in string_4)
		{
			if (c != ' ' | quoteState.bool_0)
			{
				if (c == '"' && func())
				{
					quoteState.bool_0 = !quoteState.bool_0;
					quoteState.int_0++;
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			else
			{
				string text = stringBuilder.ToString();
				if (text != string.Empty)
				{
					list.Add(text);
				}
				stringBuilder.Clear();
			}
			quoteState.char_0 = c;
		}
		if (stringBuilder.Length > 0)
		{
			list.Add(stringBuilder.ToString());
		}
		return list;
	}

	// Token: 0x06002419 RID: 9241 RVA: 0x000C450C File Offset: 0x000C270C
	private static GClass565.GDelegate78 smethod_1(string string_4)
	{
		GClass565.GClass686 textFilter = new GClass565.GClass686();
		textFilter.string_0 = string_4;
		Match match = GClass565.regex_0.Match(textFilter.string_0);
		if (match.Success)
		{
			GClass565.GClass689 comparisonFilter = new GClass565.GClass689();
			string a = match.Groups[1].Value.ToLower();
			comparisonFilter.string_0 = match.Groups[2].Value;
			comparisonFilter.string_1 = match.Groups[3].Value.ToLower();
			if (comparisonFilter.string_0 == "=")
			{
				comparisonFilter.string_0 = "==";
			}
			Match match2 = GClass565.regex_1.Match(comparisonFilter.string_1);
			if (match2.Success)
			{
				comparisonFilter.double_0 = double.Parse(match2.Groups[0].Value, GClass1187.numberFormatInfo_0);
				GClass565.GClass688 dateFilter = new GClass565.GClass688();
				dateFilter.gclass689_0 = comparisonFilter;
				uint num = GClass1546.smethod_0(a);
				if (num > 1646985254U)
				{
					if (num <= 2072037248U)
					{
						if (num != 1746258028U)
						{
							if (num != 1798586254U)
							{
								if (num != 2072037248U)
								{
									goto IL_3FA;
								}
								if (a == "speed")
								{
									return new GClass565.GDelegate78(dateFilter.gclass689_0.method_4);
								}
								goto IL_3FA;
							}
							else
							{
								if (a == "od")
								{
									return (GClass1051 gclass1051_0) => GClass565.smethod_2<double>(Math.Round((double)gclass1051_0.float_3, 1), dateFilter.gclass689_0.string_0, dateFilter.gclass689_0.double_0);
								}
								goto IL_3FA;
							}
						}
						else if (!(a == "key"))
						{
							goto IL_3FA;
						}
					}
					else if (num <= 2979745817U)
					{
						if (num != 2211460629U)
						{
							if (num != 2979745817U)
							{
								goto IL_3FA;
							}
							if (a == "drain")
							{
								return new GClass565.GDelegate78(dateFilter.gclass689_0.method_6);
							}
							goto IL_3FA;
						}
						else
						{
							if (a == "length")
							{
								return new GClass565.GDelegate78(dateFilter.gclass689_0.method_5);
							}
							goto IL_3FA;
						}
					}
					else if (num != 3510316913U)
					{
						if (num != 4182378701U || !(a == "keys"))
						{
							goto IL_3FA;
						}
					}
					else
					{
						if (a == "star")
						{
							goto IL_3ED;
						}
						goto IL_3FA;
					}
					return new GClass565.GDelegate78(dateFilter.gclass689_0.method_3);
				}
				if (num <= 1362809445U)
				{
					if (num != 1117382050U)
					{
						if (num != 1177122803U)
						{
							if (num != 1362809445U)
							{
								goto IL_3FA;
							}
							if (a == "hp")
							{
								return new GClass565.GDelegate78(dateFilter.gclass689_0.method_1);
							}
							goto IL_3FA;
						}
						else
						{
							if (a == "cs")
							{
								return new GClass565.GDelegate78(dateFilter.gclass689_0.method_0);
							}
							goto IL_3FA;
						}
					}
					else
					{
						if (a == "played")
						{
							try
							{
								dateFilter.dateTime_0 = DateTime.UtcNow.AddDays(0.0 - dateFilter.gclass689_0.double_0);
							}
							catch (ArgumentOutOfRangeException)
							{
								dateFilter.dateTime_0 = ((dateFilter.gclass689_0.double_0 > 0.0) ? DateTime.MinValue : DateTime.MaxValue);
							}
							return (GClass1051 gclass1051_0) => GClass565.smethod_2<DateTime>(dateFilter.dateTime_0, dateFilter.gclass689_0.string_0, gclass1051_0.dateTime_0);
						}
						goto IL_3FA;
					}
				}
				else if (num != 1562713850U)
				{
					if (num != 1575106246U)
					{
						if (num != 1646985254U || !(a == "stars"))
						{
							goto IL_3FA;
						}
					}
					else
					{
						if (a == "bpm")
						{
							return (GClass1051 gclass1051_0) => GClass565.smethod_2<double>(Math.Round((double)gclass1051_0.method_84().Z), dateFilter.gclass689_0.string_0, dateFilter.gclass689_0.double_0);
						}
						goto IL_3FA;
					}
				}
				else
				{
					if (a == "ar")
					{
						return new GClass565.GDelegate78(dateFilter.gclass689_0.method_2);
					}
					goto IL_3FA;
				}
				IL_3ED:
				return (GClass1051 gclass1051_0) => GClass565.smethod_2<double>(GClass1614.smethod_20(gclass1051_0.method_32(true), 2U), dateFilter.gclass689_0.string_0, dateFilter.gclass689_0.double_0);
			}
			IL_3FA:
			GClass565.GClass690 gclass = new GClass565.GClass690();
			uint num2 = GClass1546.smethod_0(a);
			if (num2 <= 668295191U)
			{
				if (num2 != 164617456U)
				{
					if (num2 != 572804318U)
					{
						if (num2 == 668295191U)
						{
							if (a == "creator")
							{
								return new GClass565.GDelegate78(comparisonFilter.method_11);
							}
						}
					}
					else if (a == "artist")
					{
						return new GClass565.GDelegate78(comparisonFilter.method_12);
					}
				}
				else if (a == "difficulty")
				{
					return new GClass565.GDelegate78(comparisonFilter.method_13);
				}
			}
			else if (num2 <= 2556802313U)
			{
				if (num2 != 1726876437U)
				{
					if (num2 == 2556802313U)
					{
						if (a == "title")
						{
							return delegate(GClass1051 gclass1051_0)
							{
								string text = gclass1051_0.string_3;
								return (text != null && text.ToLower().Contains(comparisonFilter.string_1)) == (comparisonFilter.string_0 == "==");
							};
						}
					}
				}
				else if (a == "unplayed")
				{
					gclass.dateTime_0 = DateTime.MinValue.AddDays(1.0);
					if (string.IsNullOrEmpty(comparisonFilter.string_1))
					{
						return new GClass565.GDelegate78(gclass.method_0);
					}
				}
			}
			else if (num2 != 3125508079U)
			{
				if (num2 == 3966689298U)
				{
					if (a == "mode")
					{
						comparisonFilter.double_0 = GClass565.smethod_4(comparisonFilter.string_1, GClass565.keyValuePair_0);
						return new GClass565.GDelegate78(comparisonFilter.method_7);
					}
				}
			}
			else if (a == "status")
			{
				comparisonFilter.double_0 = GClass565.smethod_4(comparisonFilter.string_1, GClass565.keyValuePair_1);
				if (comparisonFilter.double_0 == 4.0)
				{
					string a2 = comparisonFilter.string_0;
					if (!(a2 == ">") && !(a2 == "<="))
					{
						if (a2 == "==")
						{
							return new GClass565.GDelegate78(comparisonFilter.method_8);
						}
						if (a2 == "!=")
						{
							return new GClass565.GDelegate78(comparisonFilter.method_9);
						}
					}
					else
					{
						comparisonFilter.double_0 = 5.0;
					}
				}
				return new GClass565.GDelegate78(comparisonFilter.method_10);
			}
		}
		if (int.TryParse(textFilter.string_0, out textFilter.int_0))
		{
			return (GClass1051 gclass1051_0) => gclass1051_0.int_2 == textFilter.int_0 || gclass1051_0.int_3 == textFilter.int_0 || gclass1051_0.int_5 == textFilter.int_0 || GClass565.smethod_3(gclass1051_0, textFilter.string_0);
		}
		return new GClass565.GDelegate78(textFilter.method_0);
	}

	// Token: 0x0600241A RID: 9242 RVA: 0x000C4BC0 File Offset: 0x000C2DC0
	private static bool smethod_2<T>(T gparam_0, string string_4, T gparam_1) where T : IComparable<T>
	{
		int num = gparam_0.CompareTo(gparam_1);
		if (string_4 == "<")
		{
			return num < 0;
		}
		if (string_4 == ">")
		{
			return num > 0;
		}
		if (string_4 == "==")
		{
			return num == 0;
		}
		if (string_4 == ">=")
		{
			return num >= 0;
		}
		if (!(string_4 == "<="))
		{
			return string_4 == "!=" && num != 0;
		}
		return num <= 0;
	}

	// Token: 0x0600241B RID: 9243 RVA: 0x000C4C50 File Offset: 0x000C2E50
	private static bool smethod_3(GClass1051 gclass1051_4, string string_4)
	{
		return gclass1051_4.string_13.IndexOf(string_4, StringComparison.InvariantCultureIgnoreCase) >= 0 || gclass1051_4.string_12.IndexOf(string_4, StringComparison.InvariantCultureIgnoreCase) >= 0 || gclass1051_4.string_2.IndexOf(string_4, StringComparison.InvariantCultureIgnoreCase) >= 0 || gclass1051_4.string_20.IndexOf(string_4, StringComparison.InvariantCultureIgnoreCase) >= 0 || (gclass1051_4.string_1 != null && gclass1051_4.string_1.IndexOf(string_4, StringComparison.InvariantCultureIgnoreCase) >= 0) || (gclass1051_4.string_4 != null && gclass1051_4.string_4.IndexOf(string_4, StringComparison.InvariantCultureIgnoreCase) >= 0);
	}

	// Token: 0x0600241C RID: 9244 RVA: 0x000C4CDC File Offset: 0x000C2EDC
	private static double smethod_4(string string_4, KeyValuePair<double, string>[] keyValuePair_2)
	{
		if (string_4.Length == 0)
		{
			return double.NaN;
		}
		foreach (KeyValuePair<double, string> keyValuePair in keyValuePair_2)
		{
			if (keyValuePair.Value.StartsWith(string_4))
			{
				return keyValuePair.Key;
			}
		}
		return double.NaN;
	}

	// Token: 0x0600241D RID: 9245 RVA: 0x0001C7A1 File Offset: 0x0001A9A1
	private void method_28()
	{
		this.gclass364_0.Method8344();
		this.int_2 = 0;
		this.method_35();
		this.gclass575_0.method_40();
	}

	// Token: 0x0600241E RID: 9246 RVA: 0x000C4D34 File Offset: 0x000C2F34
	private void method_29(object object_0, GClass675 gclass675_1)
	{
		if (gclass675_1.gclass1051_0 != null && gclass675_1.gclass1051_0.method_35())
		{
			GClass1051 gclass = this.gclass575_0.method_73();
			bool flag = gclass != null && gclass.string_11 == gclass675_1.gclass1051_0.string_11;
			this.method_31(gclass675_1.gclass1051_0, (!flag) ? ((GEnum59)1) : ((GEnum59)2));
		}
	}

	// Token: 0x0600241F RID: 9247 RVA: 0x000C4D94 File Offset: 0x000C2F94
	private void method_30()
	{
		while (this.int_2 < GClass1507.list_0.Count)
		{
			GClass1051 gclass = GClass1507.list_0[this.int_2];
			this.int_2++;
			if (gclass.method_35())
			{
				this.method_31(gclass, (GEnum59)0);
				if (this.hashSet_0.Count > 50 && !GClass1507.bool_0)
				{
					GClass1233.smethod_3("Beatmap difficulty calculation is running in the background. Performance at song select may be lower than usual.");
					GClass1507.bool_0 = true;
				}
				return;
			}
		}
		if (GClass1507.bool_0 && this.hashSet_0.Count == 0)
		{
			GClass1233.smethod_4("Background difficulty calculation finished.", GStruct88.YellowGreen, 4000, null);
			GClass1507.bool_0 = false;
		}
	}

	// Token: 0x06002420 RID: 9248 RVA: 0x000C4E3C File Offset: 0x000C303C
	internal void method_31(GClass1051 gclass1051_4, GEnum59 genum59_0)
	{
		GClass565.GClass691 gclass = new GClass565.GClass691();
		gclass.gclass565_0 = this;
		gclass.gclass1051_0 = gclass1051_4;
		HashSet<int> obj = this.hashSet_0;
		lock (obj)
		{
			this.hashSet_0.Add(gclass.gclass1051_0.int_2);
		}
		if (this.gclass1367_10.float_3 == 0f)
		{
			this.gclass1367_10.method_13();
			this.gclass1367_10.SetText("Difficulty calculation in progress...");
		}
		gclass.gclass1051_0.method_24(this.gclass364_0, genum59_0, new GDelegate130(gclass.method_0));
	}

	// Token: 0x06002421 RID: 9249 RVA: 0x0001C7C6 File Offset: 0x0001A9C6
	private void method_32(bool bool_14)
	{
		if (GClass1507.smethod_4() != null && GClass1507.smethod_4().method_37() == GEnum149.OsuMania)
		{
			if (bool_14)
			{
				GClass1004.smethod_0(false);
			}
			this.gclass1367_7.SetText(GClass1004.smethod_3());
			return;
		}
		this.gclass1367_7.SetText(string.Empty);
	}

	// Token: 0x06002422 RID: 9250 RVA: 0x000C4EEC File Offset: 0x000C30EC
	internal void method_33()
	{
		if (this.hashSet_0.Count <= 0)
		{
			this.gclass1367_10.SetText(string.Empty);
			this.gclass1367_10.method_12();
			return;
		}
		this.gclass1367_10.method_13();
		this.gclass1367_10.SetText(string.Format("Difficulty calculation in progress ({0} beatmaps remaining)", this.hashSet_0.Count));
	}

	// Token: 0x06002423 RID: 9251 RVA: 0x000C4F54 File Offset: 0x000C3154
	private static int smethod_5(GClass1051 gclass1051_4)
	{
		GEnum148 genum148_ = GClass942.genum148_0;
		if ((genum148_ & (GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.Nightcore)) != GEnum148.None)
		{
			return 1;
		}
		if ((genum148_ & (GEnum148.Easy | GEnum148.HalfTime)) != GEnum148.None)
		{
			return -1;
		}
		double num = 0.0;
		num += (double)(GClass1117.smethod_3(GEnum170.CircleSize, gclass1051_4.float_1) - gclass1051_4.float_1);
		num += (double)(GClass1117.smethod_3(GEnum170.ApproachRate, gclass1051_4.float_0) - gclass1051_4.float_0);
		num += (double)(GClass1117.smethod_3(GEnum170.OverallDifficulty, gclass1051_4.float_3) - gclass1051_4.float_3);
		num += (double)(GClass1117.smethod_3(GEnum170.DrainRate, gclass1051_4.float_2) - gclass1051_4.float_2);
		if (!double.IsNaN(num))
		{
			return Math.Sign(Math.Round(num, 2));
		}
		return 0;
	}

	// Token: 0x06002424 RID: 9252 RVA: 0x0001C806 File Offset: 0x0001AA06
	internal GClass1367[] method_34()
	{
		return new GClass1367[]
		{
			this.gclass1367_2,
			this.gclass1367_3,
			this.gclass1367_4,
			this.gclass1367_5,
			this.gclass1367_11
		};
	}

	// Token: 0x06002425 RID: 9253 RVA: 0x000C4FFC File Offset: 0x000C31FC
	internal void method_35()
	{
		if (!this.gclass575_0.bool_0 && GClass1507.smethod_4() != null)
		{
			GClass1051 gclass = GClass1507.smethod_4();
			GStruct85 gstruct85_ = gclass.method_84();
			double num = GClass1095.smethod_6((double)gclass.int_17);
			this.gclass1367_0.SetText(gclass.method_11());
			if ((GClass942.genum148_0 & GEnum148.DoubleTime) > GEnum148.None)
			{
				this.gclass1367_2.method_61(new GStruct88(246, 154, 161));
				gstruct85_ *= (float)GClass1124.smethod_18(GClass942.genum148_0);
			}
			else if ((GClass942.genum148_0 & GEnum148.HalfTime) > GEnum148.None)
			{
				this.gclass1367_2.method_61(GStruct88.LightBlue);
				gstruct85_ *= (float)GClass1124.smethod_18(GClass942.genum148_0);
			}
			else
			{
				this.gclass1367_2.method_61(GStruct88.White);
			}
			int num2 = (int)num / 60000;
			int num3 = (int)(num % 60000.0) / 1000;
			this.gclass1367_2.method_53(true);
			this.gclass1367_2.SetText(string.Format(GClass1311.smethod_0(GEnum116.SongSelection_BeatmapInfo), new object[]
			{
				num2,
				num3,
				GClass1051.smethod_1(gstruct85_),
				gclass.int_12
			}));
			this.gclass1367_3.SetText(string.Format(GClass1311.smethod_0(GEnum116.SongSelection_BeatmapInfo2), gclass.ushort_0, gclass.ushort_1, gclass.ushort_2));
			if (GClass1507.smethod_4().string_12.Length > 0)
			{
				this.gclass1367_1.SetText(string.Format(GClass1311.smethod_0(GEnum116.SongSelection_BeatmapInfoCreator), gclass.string_12));
			}
			else
			{
				this.gclass1367_1.SetText(string.Empty);
			}
			int num4 = GClass565.smethod_5(gclass);
			this.gclass1367_4.method_61((num4 > 0) ? new GStruct88(246, 154, 161) : ((num4 < 0) ? GStruct88.LightBlue : GStruct88.White));
			string[] array = gclass.method_38().Split(new string[]
			{
				"\r\n",
				"\n"
			}, StringSplitOptions.None);
			this.gclass1367_4.SetText(array[0]);
			this.gclass1367_4.string_0 = gclass.method_39();
			this.gclass1367_4.bool_1 = (this.gclass1367_4.string_0 != string.Empty);
			if (array.Length == 2)
			{
				this.gclass1367_5.SetText(array[1]);
			}
			else
			{
				this.gclass1367_5.SetText(string.Empty);
			}
			this.method_36(gclass, array.Length == 2);
			return;
		}
	}

	// Token: 0x06002426 RID: 9254 RVA: 0x000C529C File Offset: 0x000C349C
	private void method_36(GClass1051 gclass1051_4, bool bool_14)
	{
		if (this.gclass1367_11 == null)
		{
			return;
		}
		this.gclass1367_11.gstruct84_1 = new GStruct84(1f, bool_14 ? 64f : 56f);
		GEnum149 genum149_ = (gclass1051_4 != null) ? gclass1051_4.method_37() : GEnum149.Osu;
		if (!Class82.smethod_0(gclass1051_4, genum149_))
		{
			this.gclass1367_11.SetText(string.Empty);
			return;
		}
		this.action_0 = (this.action_0 ?? delegate()
		{
			if (GClass1187.gclass563_0 == this)
			{
				this.method_35();
			}
		});
		GEnum148 genum148_ = GClass942.genum148_0;
		GClass1127 gclass = Class82.smethod_4(gclass1051_4, genum149_, GClass1119.smethod_1(genum149_, genum148_), GClass1117.smethod_2(genum149_), GClass1124.smethod_15(genum148_), this.action_0);
		if (gclass == null)
		{
			this.gclass1367_11.SetText("pp: calculating...");
			return;
		}
		double[] array = new double[]
		{
			1.0,
			0.99,
			0.98,
			0.95
		};
		string[] array2 = new string[]
		{
			"SS",
			"99%",
			"98%",
			"95%"
		};
		StringBuilder stringBuilder = new StringBuilder("pp:");
		for (int i = 0; i < array.Length; i++)
		{
			double a = Class82.smethod_11(gclass, Class82.smethod_8(gclass, genum148_, array[i]));
			stringBuilder.Append((i == 0) ? " " : "  ·  ").Append(array2[i]).Append(' ').Append(Math.Round(a).ToString("0", GClass1187.numberFormatInfo_0));
		}
		this.gclass1367_11.SetText(stringBuilder.ToString());
	}

	// Token: 0x06002427 RID: 9255 RVA: 0x000C541C File Offset: 0x000C361C
	private void method_37()
	{
		GClass1380 texture = this.gclass1360_12.GetTexture();
		bool flag = true;
		this.gclass1360_12.list_0.Clear();
		switch (GClass1507.smethod_4().genum215_0)
		{
		case (GEnum215)4:
			texture = this.gclass1380_3;
			break;
		case (GEnum215)5:
		case (GEnum215)6:
			texture = this.gclass1380_2;
			break;
		case (GEnum215)7:
			texture = this.gclass1380_1;
			break;
		default:
			texture = this.gclass1380_4;
			break;
		}
		switch (GClass1507.smethod_4().genum215_0)
		{
		case (GEnum215)1:
		{
			this.gclass1360_12.method_15(500, (GEnum264)0, 0);
			GClass1413 gclass = new GClass1413(GEnum201.Scale, 1f, 0.8f, GClass1187.int_2, GClass1187.int_2 + 500, (GEnum264)0);
			gclass.genum264_0 = (GEnum264)1;
			this.gclass1360_12.list_0.Add(gclass);
			flag = false;
			break;
		}
		case (GEnum215)4:
		case (GEnum215)6:
		case (GEnum215)7:
		{
			GClass1413 gclass2 = new GClass1413(GEnum201.Scale, 0.92f, 1.4f, GClass1187.int_2, GClass1187.int_2 + 200, (GEnum264)0);
			gclass2.genum264_0 = (GEnum264)2;
			GClass1413 gclass3 = new GClass1413(GEnum201.Scale, 1.4f, 1f, GClass1187.int_2 + 200, GClass1187.int_2 + 400, (GEnum264)0);
			gclass3.genum264_0 = (GEnum264)2;
			this.gclass1360_12.list_0.Add(gclass2);
			this.gclass1360_12.list_0.Add(gclass3);
			break;
		}
		case (GEnum215)5:
		{
			GClass1413 gclass4 = new GClass1413(GEnum201.Rotation, -0.4f, 0f, GClass1187.int_2, GClass1187.int_2 + 400, (GEnum264)0);
			gclass4.genum264_0 = (GEnum264)1;
			GClass1413 gclass5 = new GClass1413(GEnum201.Scale, 1.4f, 1f, GClass1187.int_2, GClass1187.int_2 + 400, (GEnum264)0);
			gclass5.genum264_0 = (GEnum264)1;
			this.gclass1360_12.list_0.Add(gclass4);
			this.gclass1360_12.list_0.Add(gclass5);
			break;
		}
		}
		if (flag)
		{
			if (texture != this.gclass1360_12.GetTexture())
			{
				this.gclass1360_12.SetTexture(texture);
				this.gclass1360_12.method_14(400);
				return;
			}
			this.gclass1360_12.FadeIn(400, (GEnum264)0, 0);
		}
	}

	// Token: 0x06002428 RID: 9256 RVA: 0x0001C83B File Offset: 0x0001AA3B
	private void method_38(GClass1051 gclass1051_4, bool bool_14)
	{
		if (bool_14)
		{
			if (this.thread_0 == null || this.gclass1051_1 != GClass1507.smethod_4() || this.genum102_0 == (GEnum102)2)
			{
				GClass1519.smethod_105(GClass1507.smethod_4(), bool_14, true, true);
				return;
			}
		}
		else
		{
			this.genum102_0 = (GEnum102)0;
		}
	}

	// Token: 0x06002429 RID: 9257 RVA: 0x000C5650 File Offset: 0x000C3850
	private void method_39(bool bool_14)
	{
		if (this.bool_5)
		{
			return;
		}
		if ((GClass1187.bool_4 || bool_14) && this.genum102_0 == (GEnum102)0)
		{
			GClass1519.smethod_45(GClass1519.int_14 - 8, false);
			if (GClass1519.int_14 <= 10)
			{
				try
				{
					if (GClass1507.smethod_4() != null)
					{
						GClass1519.smethod_105(GClass1507.smethod_4(), false, true, true);
						this.genum102_0 = (GEnum102)2;
					}
				}
				catch (Exception)
				{
					GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.SongSelection_AudioError));
					this.bool_5 = true;
				}
			}
		}
		try
		{
			if (GClass1519.genum277_0 == (GEnum277)0 && GClass1519.bool_0 && GClass1507.list_0.Count > 0 && GClass1187.genum102_0 == (GEnum102)2)
			{
				if (GClass1507.smethod_4() == null)
				{
					GClass1507.SetCurrentBeatmap(GClass1507.list_0[0]);
				}
				GClass1519.smethod_105(GClass1507.smethod_4(), true, true, true);
			}
		}
		catch
		{
			this.bool_5 = true;
		}
	}

	// Token: 0x0600242A RID: 9258 RVA: 0x000C5738 File Offset: 0x000C3938
	private void method_40(object object_0, List<GEnum104> list_3)
	{
		GEnum104 genum = list_3[0];
		if (genum == (GEnum104)340)
		{
			this.method_42(null, GEnum104.Escape, true);
			return;
		}
		if (genum != (GEnum104)341)
		{
			return;
		}
		this.method_42(null, GEnum104.Enter, true);
	}

	// Token: 0x0600242B RID: 9259 RVA: 0x0001C874 File Offset: 0x0001AA74
	private bool method_41(object object_0, GEnum104 genum104_0)
	{
		if (genum104_0 == GEnum104.F2)
		{
			this.gclass575_0.method_56();
			return true;
		}
		return false;
	}

	// Token: 0x0600242C RID: 9260 RVA: 0x000C5778 File Offset: 0x000C3978
	private bool method_42(object object_0, GEnum104 genum104_0, bool bool_14)
	{
		if (!this.method_19())
		{
			return false;
		}
		if (bool_14)
		{
			if (!this.bool_2 && GClass1124.smethod_20(genum104_0))
			{
				return true;
			}
			if (GClass1507.smethod_4() != null && GClass1507.smethod_4().method_37() == GEnum149.OsuMania)
			{
				if (GClass1595.bool_0 && (genum104_0 == GEnum104.OemPlus || genum104_0 == GClass1338.smethod_7(GEnum189.IncreaseSpeed)))
				{
					GClass1004.smethod_2(1);
					return true;
				}
				if (GClass1595.bool_0 && (genum104_0 == GEnum104.OemMinus || genum104_0 == GClass1338.smethod_7(GEnum189.DecreaseSpeed)))
				{
					GClass1004.smethod_2(-1);
					return true;
				}
			}
			if (genum104_0 <= GEnum104.Delete)
			{
				if (genum104_0 == GEnum104.Escape)
				{
					if (this.gclass575_0.bool_0)
					{
						this.gclass575_0.method_56();
					}
					else if (this.bool_9)
					{
						this.method_79();
					}
					else
					{
						GClass1345 gclass = this.gclass1345_0;
						if (gclass != null)
						{
							gclass.method_2();
						}
					}
					return true;
				}
				if (genum104_0 == GEnum104.Delete)
				{
					if (GClass1595.bool_2)
					{
						this.method_59(null, null);
						return true;
					}
				}
			}
			else if (genum104_0 - GEnum104.D1 > 3)
			{
				if (genum104_0 != GEnum104.A)
				{
					switch (genum104_0)
					{
					case GEnum104.F1:
						this.method_73(null, null);
						return true;
					case GEnum104.F2:
						if (bool_14)
						{
							this.method_13(null, null);
						}
						return true;
					case GEnum104.F3:
						if (!this.gclass575_0.bool_0)
						{
							this.method_54();
						}
						return true;
					case GEnum104.F4:
						this.method_74(null, null);
						return true;
					case GEnum104.F5:
						GClass571.smethod_11(true, null);
						return true;
					}
				}
				else
				{
					if (!this.bool_3)
					{
						return false;
					}
					if (GClass1595.bool_0 && !this.bool_2)
					{
						GClass942.genum148_0 ^= GEnum148.Autoplay;
						GClass942.smethod_6(GEnum148.None);
						return true;
					}
				}
			}
			else if (GClass1595.bool_0 && GClass565.bool_11)
			{
				GEnum149 genum149_ = (GEnum149)(genum104_0 - 49);
				this.method_71(genum149_);
				return true;
			}
		}
		this.method_78(false);
		return false;
	}

	// Token: 0x0600242D RID: 9261 RVA: 0x000C5928 File Offset: 0x000C3B28
	private void method_43()
	{
		this.gclass1405_4.method_14(false);
		if (this.gclass675_0 != null)
		{
			GStruct84 gstruct = GClass1340.smethod_20() / GClass1187.gclass1433_0.method_2() - new GStruct84(150f, 0f);
			this.gclass675_0.vector2d_0 = new Vector2d((double)gstruct.X, (double)gstruct.Y);
			this.gclass675_0.method_19(Vector2d.Zero);
			this.gclass675_0.method_17(this.gclass1405_4);
		}
	}

	// Token: 0x0600242E RID: 9262 RVA: 0x0001C889 File Offset: 0x0001AA89
	private void method_44()
	{
		GClass1187.gclass621_0.Schedule(delegate()
		{
			this.method_46(false);
		}, false);
	}

	// Token: 0x0600242F RID: 9263 RVA: 0x0001C8A3 File Offset: 0x0001AAA3
	internal void method_45(GEnum148 genum148_0)
	{
		if (GClass942.genum148_0 != genum148_0 && GClass1486.gclass1494_11 == GEnum218.SelectedMod)
		{
			this.method_46(true);
		}
	}

	// Token: 0x06002430 RID: 9264 RVA: 0x000C59B4 File Offset: 0x000C3BB4
	private void method_46(bool bool_14)
	{
		bool flag;
		if ((flag = (this.bool_3 || this.bool_2)) && !GClass1297.smethod_1(GClass1507.smethod_4(), GClass1486.gclass1494_11.GetValue()))
		{
			GClass1297.smethod_4(GClass1507.smethod_4(), GClass1486.gclass1494_11.GetValue());
			this.method_47(true);
			return;
		}
		GClass1051 gclass = GClass1507.smethod_4();
		if (gclass != null && (bool_14 || !gclass.method_72()))
		{
			if (this.gclass1360_18 != null)
			{
				this.gclass1360_18.FadeIn(200, (GEnum264)0, 0);
			}
			if (flag)
			{
				this.method_52();
			}
			gclass.method_76(flag, bool_14, (!flag) ? GEnum218.Top : GClass1486.gclass1494_11.GetValue(), delegate(GClass1051 gclass1051_4)
			{
				if (GClass1507.smethod_4() == gclass1051_4)
				{
					if (gclass1051_4.int_13 != 0 || !string.IsNullOrEmpty(gclass1051_4.string_10))
					{
						this.method_35();
					}
					this.method_47(true);
				}
			});
			return;
		}
	}

	// Token: 0x06002431 RID: 9265 RVA: 0x000C5A64 File Offset: 0x000C3C64
	internal void method_47(bool bool_14)
	{
		if (this.bool_1)
		{
			return;
		}
		this.method_66();
		if (this.gclass1360_15 != null)
		{
			this.gclass1360_15.bool_0 = false;
			this.gclass1360_15.bool_1 = false;
			this.gclass1360_15.method_15(200, (GEnum264)0, 0);
			GClass1360 gclass = this.gclass1360_15.object_0 as GClass1360;
			if (gclass != null)
			{
				gclass.bool_0 = false;
				gclass.method_15(200, (GEnum264)0, 0);
			}
		}
		if (GClass1507.smethod_4() != null && GClass1507.smethod_4().int_2 != 0)
		{
			this.gclass1360_3.bool_1 = true;
			this.gclass1360_3.list_0.Clear();
			this.gclass1360_3.list_0.Add(new GClass1413(GEnum201.Fade, this.gclass1360_3.float_3, 1f, GClass1187.int_2, GClass1187.int_2 + 300, (GEnum264)0));
		}
		else
		{
			this.gclass1360_3.bool_1 = false;
			this.gclass1360_3.method_15(300, (GEnum264)0, 0);
		}
		this.gclass1360_18.method_15(50, (GEnum264)0, 0);
		if (GClass1507.smethod_4() == null)
		{
			this.method_52();
			return;
		}
		if (!this.bool_3 && !this.bool_2)
		{
			if (GClass1507.smethod_4().genum215_0 >= (GEnum215)4 || GClass1507.smethod_4().bool_18 || bool_14)
			{
				this.method_51();
				return;
			}
			this.method_46(false);
			return;
		}
		else
		{
			this.method_52();
			GClass1297.smethod_3(GClass1507.smethod_4(), GClass1486.gclass1494_11.GetValue());
			this.list_2 = new List<GClass934>();
			bool flag = GClass1486.gclass1494_11.GetValue() == GEnum218.LocalPerformance;
			this.dictionary_0.Clear();
			if (!this.method_21() && !flag)
			{
				GClass1486.gclass1494_11.SetValue(GEnum218.Local);
			}
			if (GClass1486.gclass1494_11.GetValue() != GEnum218.Local && !flag && !GClass1297.smethod_1(GClass1507.smethod_4(), GClass1486.gclass1494_11.GetValue()))
			{
				GClass1297.smethod_4(GClass1507.smethod_4(), GClass1486.gclass1494_11.GetValue());
				GClass1507.smethod_4().genum218_0 = GClass1486.gclass1494_11.GetValue();
				this.method_51();
				return;
			}
			if (GClass1486.gclass1494_11.GetValue() != GEnum218.Local && !flag)
			{
				if ((GClass1507.smethod_4().list_1.Count == 0 || GClass1507.smethod_4().genum218_0 != GClass1486.gclass1494_11.GetValue()) && !GClass1507.smethod_4().method_72() && !bool_14)
				{
					this.method_46(false);
					return;
				}
				this.list_2.AddRange(GClass1507.smethod_4().list_1);
				if (GClass1486.gclass1494_11 == GEnum218.Friends && GClass1507.smethod_4().gclass934_0 != null)
				{
					if (this.list_2.Find((GClass934 gclass934_0) => gclass934_0.string_1 == GClass1507.smethod_4().gclass934_0.string_1) == null)
					{
						this.list_2.Method11157((GClass934)GClass1507.smethod_4().gclass934_0.Clone());
					}
					for (int i = 0; i < this.list_2.Count; i++)
					{
						this.list_2[i].int_3 = i + 1;
					}
				}
			}
			else
			{
				GClass1507.smethod_4().genum218_0 = GClass1486.gclass1494_11.GetValue();
				List<GClass934> list = GClass928.smethod_2(GClass1507.smethod_4().string_8, GClass1507.smethod_4().method_37());
				if (flag && list != null)
				{
					list = this.method_48(list, GClass1507.smethod_4());
				}
				if (list != null && list.Count > 0 && !this.list_2.Contains(list[0]))
				{
					int num = 1;
					foreach (GClass934 gclass2 in list)
					{
						gclass2.int_3 = num++;
						this.list_2.Add(gclass2);
					}
				}
			}
			GClass1507.smethod_4().list_1 = this.list_2;
			int num2 = 1;
			int num3 = 4;
			if (this.list_2 != null && this.list_2.Count > 0)
			{
				for (int j = 0; j < this.list_2.Count; j++)
				{
					GClass934 gclass3 = this.list_2[j];
					this.method_50(gclass3, (float)num3, num2++, gclass3.int_3, (j < this.list_2.Count - 1) ? (gclass3.GetScore() - this.list_2[j + 1].GetScore()) : 0, null);
					num3 += 33;
				}
				if (this.method_21())
				{
					GClass1367 gclass4 = new GClass1367(GClass1311.smethod_0(GEnum116.SongSelection_OnlineRecord), 14f, new GStruct84(120f, 362f), GStruct84.Zero, 0.05f, true, GStruct88.TransparentWhite, false);
					gclass4.method_62(true);
					gclass4.genum275_0 = GEnum275.TopCentre;
					gclass4.method_61(GStruct88.White);
					gclass4.method_53(true);
					this.list_1.Add(gclass4);
					gclass4.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2, GClass1187.int_2 + 600, (GEnum264)0));
					this.method_50(GClass1507.smethod_4().gclass934_0, 382f, 9, (GClass1507.smethod_4().gclass934_0 != null) ? GClass1507.smethod_4().gclass934_0.int_3 : 0, 0, this.list_1);
					if (GClass1507.smethod_4().gclass934_0 != null && GClass1486.gclass1494_11.GetValue() != GEnum218.SelectedMod && GClass1507.smethod_4().method_70() != GClass1507.smethod_4().gclass934_0.CalculateGrade())
					{
						GClass1507.smethod_4().method_71(GClass1507.smethod_4().gclass934_0.CalculateGrade());
						this.gclass575_0.method_37();
					}
				}
				this.gclass560_0.method_16(new GStruct84(50f, (float)(this.list_2.Count * 33)));
			}
			else
			{
				this.method_51();
				this.gclass560_0.method_16(GStruct84.Zero);
			}
			this.gclass560_0.method_24(0f, -0.99f);
			if (GClass1187.gclass1279_0 != null)
			{
				int num4 = this.list_2.FindIndex(new Predicate<GClass934>(GClass565.GClass683.Instance.method_14));
				if (num4 >= 8 && this.list_2.Count > 8)
				{
					this.gclass560_0.method_24(Math.Max(0f, this.gclass560_0.gstruct84_2.Y - this.gclass560_0.method_3()) * ((float)(num4 - 7) / (float)(this.list_2.Count - 8)), -0.99f);
				}
			}
			this.gclass1405_2.method_13<GClass1360>(this.list_1);
			this.method_37();
			return;
		}
	}

	// Token: 0x06002432 RID: 9266 RVA: 0x000C60F0 File Offset: 0x000C42F0
	private List<GClass934> method_48(List<GClass934> list_3, GClass1051 gclass1051_4)
	{
		foreach (GClass934 gclass in list_3)
		{
			double? num = Class82.Get(gclass, gclass1051_4, new Action(this.method_49));
			if (num != null)
			{
				this.dictionary_0[gclass] = num.Value;
			}
		}
		List<GClass934> list = new List<GClass934>(list_3);
		list.Sort(delegate(GClass934 gclass934_0, GClass934 gclass934_1)
		{
			double num2;
			double value = this.dictionary_0.TryGetValue(gclass934_0, out num2) ? num2 : -1.0;
			double num4;
			int num3 = (this.dictionary_0.TryGetValue(gclass934_1, out num4) ? num4 : -1.0).CompareTo(value);
			if (num3 == 0)
			{
				return gclass934_1.GetScore().CompareTo(gclass934_0.GetScore());
			}
			return num3;
		});
		return list;
	}

	// Token: 0x06002433 RID: 9267 RVA: 0x0001C8C1 File Offset: 0x0001AAC1
	private void method_49()
	{
		if (GClass1187.gclass563_0 == this && GClass1486.gclass1494_11.GetValue() == GEnum218.LocalPerformance && !this.bool_1)
		{
			this.method_47(false);
		}
	}

	// Token: 0x06002434 RID: 9268 RVA: 0x000C6180 File Offset: 0x000C4380
	private void method_50(GClass934 gclass934_0, float float_0, int int_5, int int_6, int int_7, List<GClass1360> list_3)
	{
		GClass565.GClass692 hoverState = new GClass565.GClass692();
		GStruct84 gstruct84_ = new GStruct84(200f, 0f);
		float num = (float)((list_3 != null) ? 3 : 0);
		int num2 = Math.Min((int_5 - 1) * 50, 2500) + GClass1187.int_2;
		GClass1413 item = new GClass1413(GEnum201.Fade, 0f, 1f, num2, num2 + 200, (GEnum264)0);
		bool flag;
		string text = (!(flag = (list_3 != null))) ? gclass934_0.string_1 : ((gclass934_0 == null) ? GClass1311.smethod_0(GEnum116.SongSelection_NoPersonalRecordSet) : ((int_6 <= 0) ? gclass934_0.string_1 : ((GClass1507.smethod_4().int_4 <= 0 || GClass1507.smethod_4().int_4 <= int_6) ? string.Format("#{0:#,0} {1}", int_6, gclass934_0.string_1) : string.Format("#{0:#,0} of {1:#,0}", int_6, GClass1507.smethod_4().int_4))));
		GStruct88 transparentWhite = GStruct88.TransparentWhite;
		hoverState.gclass1367_0 = new GClass1367((int_6 > 0) ? int_6.ToString() : string.Empty, 18f, new GStruct84(18f + num, float_0 + 15f), GStruct84.Zero, 0.6f, true, transparentWhite, true);
		hoverState.gclass1367_0.genum275_0 = GEnum275.Centre;
		hoverState.gclass1367_0.method_63(true);
		hoverState.gclass1367_0.method_53(true);
		if (list_3 != null)
		{
			list_3.Add(hoverState.gclass1367_0);
		}
		else
		{
			this.gclass560_0.gclass1405_0.method_11(hoverState.gclass1367_0);
		}
		hoverState.gclass1371_0 = null;
		if (gclass934_0 != null && gclass934_0.gclass1279_0 != null && gclass934_0.gclass1279_0.int_1 > 0)
		{
			hoverState.gclass1371_0 = new GClass1371(null, null, (gclass934_0.gclass1279_0.int_1 != GClass1187.gclass1279_0.int_1) ? 500 : 0, new GStruct84(18f + num, float_0 + 15.4f), 0.45f);
			gclass934_0.gclass1279_0.method_5(hoverState.gclass1371_0, 46f);
			if (list_3 != null)
			{
				list_3.Add(hoverState.gclass1371_0);
			}
			else
			{
				this.gclass560_0.gclass1405_0.method_11(hoverState.gclass1371_0);
			}
		}
		bool flag2 = false;
		bool flag3;
		if (!flag && gclass934_0 != null && gclass934_0.gclass1279_0 != null)
		{
			int num3 = gclass934_0.gclass1279_0.int_1;
			GClass1279 gclass1279_ = GClass1187.gclass1279_0;
			int? num4 = (gclass1279_ != null) ? new int?(gclass1279_.int_1) : null;
			flag3 = (num3 == num4.GetValueOrDefault() & num4 != null);
		}
		else
		{
			flag3 = false;
		}
		bool flag4 = flag3 | (!flag && gclass934_0 != null && gclass934_0.long_0 == 0L && this.method_21());
		if (flag2 && GClass1486.gclass1494_11.GetValue() != GEnum218.Friends)
		{
			transparentWhite = new GStruct88(byte.MaxValue, 235, 115, 0);
		}
		else if (flag4)
		{
			transparentWhite = new GStruct88(115, 235, byte.MaxValue, 0);
		}
		int num5 = 400;
		GClass1360 gclass = new GClass1367(text, 16f, new GStruct84(58f + num, (gclass934_0 != null) ? float_0 : (float_0 + 6f)), GStruct84.Zero, 0.4f, true, transparentWhite, true);
		GClass1413 gclass2 = new GClass1413(gclass.gstruct84_0 - gstruct84_, gclass.gstruct84_0, num2, num2 + num5, (GEnum264)0);
		gclass2.genum264_0 = (GEnum264)30;
		gclass.list_0.Add(gclass2);
		gclass.list_0.Add(item);
		if (list_3 != null)
		{
			list_3.Add(gclass);
		}
		else
		{
			this.gclass560_0.gclass1405_0.method_11(gclass);
		}
		if (gclass934_0 != null)
		{
			gclass = new GClass1367(string.Format(GClass1311.smethod_0(GEnum116.SongSelection_ScoreList), gclass934_0.GetScore(), gclass934_0.int_0), 12f, new GStruct84(58f + num, 15f + float_0), GStruct84.Zero, 0.4f, true, GStruct88.TransparentWhite, true);
			gclass2 = new GClass1413(gclass.gstruct84_0 - gstruct84_, gclass.gstruct84_0, num2, num2 + num5, (GEnum264)0);
			gclass2.genum264_0 = (GEnum264)30;
			gclass.list_0.Add(gclass2);
			gclass.list_0.Add(item);
			if (list_3 != null)
			{
				list_3.Add(gclass);
			}
			else
			{
				this.gclass560_0.gclass1405_0.method_11(gclass);
			}
			double num6;
			GClass1367 gclass3 = new GClass1367(string.Concat(new string[]
			{
				gclass934_0.method_0(),
				"\n",
				string.Format("{0:0.00}%", gclass934_0.CalculateAccuracy() * 100f),
				"\n",
				this.dictionary_0.TryGetValue(gclass934_0, out num6) ? (num6.ToString("#,0", GClass1187.numberFormatInfo_0) + "pp") : ((int_7 > 0) ? ("+" + int_7.ToString("#,0")) : "-")
			}), 10f, new GStruct84(236f + num, float_0), new GStruct84(100f, 0f), 0.4f, true, GStruct88.TransparentWhite, true);
			gclass3.method_63(true);
			gclass3.bool_17 = false;
			gclass3.genum270_0 = (GEnum270)3;
			gclass3.genum275_0 = GEnum275.TopRight;
			gclass2 = new GClass1413(gclass3.gstruct84_0 - gstruct84_, gclass3.gstruct84_0, num2, num2 + num5, (GEnum264)0);
			gclass2.genum264_0 = (GEnum264)30;
			gclass3.list_0.Add(gclass2);
			gclass3.list_0.Add(item);
			if (list_3 != null)
			{
				list_3.Add(gclass3);
			}
			else
			{
				this.gclass560_0.gclass1405_0.method_11(gclass3);
			}
		}
		DateTime dateTime = DateTime.Now;
		if (gclass934_0 != null)
		{
			try
			{
				gclass = new GClass1360(GClass1422.smethod_1(string.Format("ranking-{0}-small", gclass934_0.CalculateGrade()), (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84(46f + num, 14.6f + float_0), 0.4f, true, GStruct88.TransparentWhite, null);
				gclass2 = new GClass1413(gclass.gstruct84_0 - gstruct84_, gclass.gstruct84_0, num2, num2 + num5, (GEnum264)0);
				gclass2.genum264_0 = (GEnum264)30;
				gclass.list_0.Add(gclass2);
				gclass.list_0.Add(item);
				if (list_3 != null)
				{
					list_3.Add(gclass);
				}
				else
				{
					this.gclass560_0.gclass1405_0.method_11(gclass);
				}
			}
			catch (Exception)
			{
			}
			dateTime = gclass934_0.dateTime_0.ToLocalTime();
			double totalHours = (DateTime.Now - dateTime).TotalHours;
			if (totalHours < 96.0)
			{
				GClass1369 gclass4 = new GClass1369(GEnum265.arrow_circle_o_up, 18f, new GStruct84(248f + num, 15f + float_0))
				{
					float_0 = 0.4f,
					bool_0 = true,
					gstruct88_0 = GStruct88.TransparentWhite,
					float_3 = 0f
				};
				gclass2 = new GClass1413(gclass4.gstruct84_0 - gstruct84_, gclass4.gstruct84_0, num2, num2 + num5, (GEnum264)0);
				gclass2.genum264_0 = (GEnum264)30;
				gclass4.list_0.Add(gclass2);
				gclass4.list_0.Add(item);
				if (list_3 != null)
				{
					list_3.Add(gclass4);
				}
				else
				{
					this.gclass560_0.gclass1405_0.method_11(gclass4);
				}
				((int)totalHours).ToString() + "h";
				GClass1367 gclass5 = new GClass1367((totalHours > 47.0) ? (((int)(totalHours / 24.0)).ToString() + "d") : ((totalHours >= 1.0) ? (((int)totalHours).ToString() + "h") : ((totalHours <= 0.016666666666666666) ? (((int)(totalHours * 3600.0)).ToString() + "s") : (((int)(totalHours * 60.0)).ToString() + "m"))), 10f, new GStruct84(258f + num, 15f + float_0), new GStruct84(100f, 0f), 0.4f, true, GStruct88.TransparentWhite, true);
				gclass5.method_63(true);
				gclass5.bool_17 = false;
				gclass5.genum275_0 = GEnum275.CentreLeft;
				gclass2 = new GClass1413(gclass5.gstruct84_0 - gstruct84_, gclass5.gstruct84_0, num2, num2 + num5, (GEnum264)0);
				gclass2.genum264_0 = (GEnum264)30;
				gclass5.list_0.Add(gclass2);
				gclass5.list_0.Add(item);
				if (list_3 != null)
				{
					list_3.Add(gclass5);
				}
				else
				{
					this.gclass560_0.gclass1405_0.method_11(gclass5);
				}
			}
		}
		item = new GClass1413(GEnum201.Fade, 0f, 0.3f, num2, num2 + 200, (GEnum264)0);
		gclass = new GClass1360(GClass1422.smethod_1("menu-button-background", (GEnum199)7, null), (GEnum196)6, GEnum275.CentreLeft, (GEnum263)0, new GStruct84(num, 15f + float_0), 0.12f + (float)int_5 / 1000f, true, new GStruct88(0, 0, 0, 120), gclass934_0);
		if (gclass934_0 != null)
		{
			if (gclass934_0.genum149_0 == GEnum149.OsuMania)
			{
				gclass.string_0 = string.Format(GClass1311.smethod_0(GEnum116.SongSelection_TooltipScoreMania), new object[]
				{
					dateTime,
					gclass934_0.ushort_3,
					gclass934_0.ushort_1,
					gclass934_0.ushort_4,
					(int)(gclass934_0.ushort_0 + gclass934_0.ushort_2 + gclass934_0.ushort_5),
					gclass934_0.CalculateAccuracy() * 100f,
					gclass934_0.method_1()
				});
			}
			else
			{
				gclass.string_0 = string.Format(GClass1311.smethod_0(GEnum116.SongSelection_TooltipScore), new object[]
				{
					dateTime,
					gclass934_0.ushort_1,
					gclass934_0.ushort_0,
					gclass934_0.ushort_2,
					gclass934_0.ushort_5,
					gclass934_0.CalculateAccuracy() * 100f,
					gclass934_0.method_1()
				});
			}
			gclass.method_2(delegate(object sender, EventArgs e)
			{
				if (!this.bool_2)
				{
					bool flag5 = GClass1340.mouseButtons_3 == MouseButtons.Right;
					GClass1519.smethod_27("menuhit", 1f, (GEnum199)3);
					GClass934 gclass8 = (GClass934)((GClass1360)sender).object_0;
					if (gclass8 != null && flag5)
					{
						GClass1187.smethod_10(new GClass558(gclass8));
						return;
					}
					GClass1328.gclass934_0 = gclass8;
					GClass1328.smethod_1(true);
					GClass1187.SetMode(GEnum113.Rank, false);
				}
			});
			gclass.bool_2 = true;
			gclass.bool_1 = true;
			gclass.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.3f, 0.6f, 0, 200, (GEnum264)0);
			gclass.method_34(delegate(object sender, EventArgs e)
			{
				hoverState.gclass1367_0.FadeIn(100, (GEnum264)0, 0);
				GClass1371 gclass1371_ = hoverState.gclass1371_0;
				if (gclass1371_ != null)
				{
					gclass1371_.method_38(GStruct88.DarkGray, 100, false, (GEnum264)0);
				}
				GClass1519.smethod_19(null, "click-short", 1f, false);
			});
			gclass.method_36(new EventHandler(hoverState.method_0));
		}
		gclass2 = new GClass1413(gclass.gstruct84_0 - gstruct84_, gclass.gstruct84_0, num2, num2 + num5, (GEnum264)0);
		gclass2.genum264_0 = (GEnum264)30;
		gclass.float_3 = 0f;
		gclass.list_0.Add(gclass2);
		gclass.list_0.Add(item);
		gclass.float_2 = 0.55f;
		int num7 = 150;
		int num8 = 900;
		int num9 = 1050;
		int i;
		for (i = 0; i < num9; i += (int)Math.Max(100.0, Math.Min(GClass1519.smethod_75() * 2.0, (double)(num9 * 5))))
		{
		}
		i -= num9;
		int num10 = num2 + (int)(GClass1519.smethod_75() * (1.0 - GClass1519.double_3)) - num7;
		GClass1413 gclass6 = new GClass1413(new GStruct88(0, 0, 0, byte.MaxValue), new GStruct88(100, 100, 100, byte.MaxValue), num10, num10 + num7);
		gclass6.genum264_0 = (GEnum264)2;
		gclass6.int_2 = num8 + i;
		gclass6.bool_0 = true;
		gclass.list_0.Add(gclass6);
		GClass1413 gclass7 = new GClass1413(new GStruct88(100, 100, 100, byte.MaxValue), new GStruct88(0, 0, 0, byte.MaxValue), num10 + num7, num10 + num7 + num8);
		gclass7.genum264_0 = (GEnum264)1;
		gclass7.int_2 = num7 + i;
		gclass7.bool_0 = true;
		gclass.list_0.Add(gclass7);
		if (list_3 != null)
		{
			list_3.Add(gclass);
		}
		else
		{
			this.gclass560_0.gclass1405_0.method_11(gclass);
		}
		this.gclass560_0.gclass1405_0.list_2.ForEach(delegate(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_5(new GStruct182?(new GStruct182(0f, 92f, 640f, 267f)));
		});
	}

	// Token: 0x06002435 RID: 9269 RVA: 0x000C6E28 File Offset: 0x000C5028
	private void method_51()
	{
		if (GClass1507.smethod_4() == null)
		{
			return;
		}
		if (this.gclass1360_15 != null)
		{
			this.gclass1360_15.bool_0 = false;
			this.gclass1360_15.list_0.Clear();
			this.gclass1360_15.float_3 = 0f;
		}
		GStruct84 gstruct = this.bool_3 ? new GStruct84(118f, 170f) : new GStruct84(118f, 100f);
		this.gclass1360_15 = new GClass1360(GClass1422.smethod_1("selection-norecords", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct, 0.12f, true, GStruct88.TransparentWhite, null);
		this.gclass1360_15.FadeIn(400, (GEnum264)0, 0);
		this.gclass1360_15.method_18(this.gclass1360_15.gstruct84_1 + new GStruct84(0f, 30f), 400, (GEnum264)1);
		this.gclass1405_2.method_11(this.gclass1360_15);
		if (!this.method_21() && this.bool_3)
		{
			return;
		}
		if (GClass1507.smethod_4().bool_18)
		{
			this.gclass1360_15.SetTexture(GClass1422.smethod_1("selection-update", (GEnum199)1, null));
			this.gclass1360_15.method_2(new EventHandler(this.method_63));
			this.gclass1360_15.gclass1413_1 = new GClass1413(GStruct88.White, GStruct88.LimeGreen, 0, 200);
			this.gclass1360_15.bool_1 = true;
			GClass1360 gclass = new GClass1360(GClass1422.smethod_1("selection-update", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct + new GStruct84(0f, 30f), 0.13f, true, GStruct88.TransparentWhite, null);
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0f, GClass1187.int_2, GClass1187.int_2 + 400, (GEnum264)0));
			GClass1413 gclass2 = new GClass1413(GEnum201.Scale, 1f, 2f, GClass1187.int_2 + 400, GClass1187.int_2 + 1400, (GEnum264)0);
			gclass2.bool_0 = true;
			gclass2.genum264_0 = (GEnum264)1;
			gclass.list_0.Add(gclass2);
			gclass2 = new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 400, GClass1187.int_2 + 1400, (GEnum264)0);
			gclass2.bool_0 = true;
			gclass2.genum264_0 = (GEnum264)1;
			gclass.list_0.Add(gclass2);
			this.gclass1360_15.object_0 = gclass;
			this.gclass1405_1.method_11(gclass);
			return;
		}
		switch (GClass1507.smethod_4().genum215_0)
		{
		case (GEnum215)0:
			this.gclass1360_15.SetTexture(GClass1422.smethod_1("selection-unknown", (GEnum199)1, null));
			break;
		case (GEnum215)1:
			this.gclass1360_15.SetTexture(GClass1422.smethod_1("selection-notsubmitted", (GEnum199)1, null));
			break;
		case (GEnum215)2:
			this.gclass1360_15.SetTexture(GClass1422.smethod_1("selection-notranked", (GEnum199)1, null));
			break;
		case (GEnum215)4:
		case (GEnum215)5:
		case (GEnum215)6:
		case (GEnum215)7:
			if (!this.bool_3)
			{
				this.gclass1360_15.SetTexture(GClass1422.smethod_1("selection-latestranked", (GEnum199)1, null));
			}
			break;
		}
		if (GClass1507.smethod_4().bool_5)
		{
			this.gclass1360_15.SetTexture(GClass1422.smethod_1("selection-lazeronly", (GEnum199)1, null));
		}
	}

	// Token: 0x06002436 RID: 9270 RVA: 0x0001C8E7 File Offset: 0x0001AAE7
	private void method_52()
	{
		this.list_2 = null;
		this.list_1.ForEach(new Action<GClass1360>(GClass565.GClass683.Instance.method_15));
		this.list_1.Clear();
		this.gclass560_0.method_30(true, true);
	}

	// Token: 0x06002437 RID: 9271 RVA: 0x000C7150 File Offset: 0x000C5350
	private void method_53(object sender, EventArgs e)
	{
		GClass1486.gclass1494_11.SetValue((GEnum218)this.gclass1376_2.object_0);
		switch (GClass1486.gclass1494_11.GetValue())
		{
		case GEnum218.SelectedMod:
			if (!GClass1297.IsConfigured)
			{
				goto IL_4E;
			}
			break;
		case GEnum218.Friends:
		case GEnum218.Country:
			goto IL_4E;
		}
		this.method_46(true);
		return;
		IL_4E:
		GClass1233.smethod_1("Set up the osu! API in Options (Online) to use this ranking.", 5000, (GEnum197)0);
		GClass1376 gclass = this.gclass1376_2;
		GClass1486.gclass1494_11.SetValue(GEnum218.Top);
		gclass.method_17(GEnum218.Top, false);
	}

	// Token: 0x06002438 RID: 9272 RVA: 0x000C71DC File Offset: 0x000C53DC
	private void method_54()
	{
		if (GClass1507.smethod_4() != null && !this.bool_1)
		{
			GStruct88 yellowGreen = GStruct88.YellowGreen;
			GStruct88 gstruct88_ = new GStruct88(208, 125, 216);
			GClass539 gclass = new GClass539(string.Format(GClass1311.smethod_0(GEnum116.SongSelection_ThisBeatmap), GClass1507.smethod_4().string_19), true);
			gclass.method_6(GClass1311.smethod_0(GEnum116.SongSelection_Collection), yellowGreen, new EventHandler(this.method_68), true, false, true);
			gclass.method_6(GClass1311.smethod_0(GEnum116.SongSelection_Delete), GStruct88.OrangeRed, new EventHandler(this.method_59), true, false, true);
			if (this.bool_3)
			{
				gclass.method_6(GClass1311.smethod_0(GEnum116.SongSelection_RemoveFromUnplayed), gstruct88_, new EventHandler(this.method_58), true, false, true);
				gclass.method_6(GClass1311.smethod_0(GEnum116.SongSelection_ClearLocalScores), gstruct88_, new EventHandler(this.method_57), true, false, true);
				gclass.method_6(GClass1311.smethod_0(GEnum116.SongSelection_Edit), GStruct88.OrangeRed, new EventHandler(this.method_56), true, false, true);
			}
			if (GClass1507.smethod_4().bool_18 && GClass1291.smethod_3(GClass1507.smethod_4()))
			{
				gclass.method_6("Update to the latest version", GStruct88.YellowGreen, delegate(object sender, EventArgs e)
				{
					this.method_63(null, e);
				}, true, false, true);
			}
			gclass.method_6(GClass1311.smethod_0(GEnum116.General_Cancel), GStruct88.Gray, null, true, false, true);
			GClass1187.smethod_10(gclass);
		}
	}

	// Token: 0x06002439 RID: 9273 RVA: 0x000C7340 File Offset: 0x000C5540
	private void method_55(GClass675 gclass675_1)
	{
		GClass565.GClass697 gclass = new GClass565.GClass697();
		gclass.gclass565_0 = this;
		if (!this.bool_1)
		{
			gclass.string_0 = gclass675_1.GetDisplayTitle();
			if (GClass1496.smethod_0().ContainsKey(gclass.string_0))
			{
				GClass539 gclass2 = new GClass539(string.Format(GClass1311.smethod_0(GEnum116.SongSelection_ThisCollection), gclass.string_0), true);
				gclass2.method_6(GClass1311.smethod_0(GEnum116.SongSelection_Delete), GStruct88.OrangeRed, new EventHandler(gclass.Delete), true, false, true);
				gclass2.method_6(GClass1311.smethod_0(GEnum116.General_Cancel), GStruct88.Gray, null, true, false, true);
				GClass1187.smethod_10(gclass2);
			}
		}
	}

	// Token: 0x0600243A RID: 9274 RVA: 0x0001C923 File Offset: 0x0001AB23
	private void method_56(object sender, EventArgs e)
	{
		GClass1187.SetMode(GEnum113.Edit, false);
	}

	// Token: 0x0600243B RID: 9275 RVA: 0x0001C92C File Offset: 0x0001AB2C
	private void method_57(object sender, EventArgs e)
	{
		GClass1187.smethod_10(new GClass554("Are you sure you want to delete all local scores on this beatmap?", new EventHandler(this.method_69), null, true));
	}

	// Token: 0x0600243C RID: 9276 RVA: 0x000C73DC File Offset: 0x000C55DC
	private void method_58(object sender, EventArgs e)
	{
		GClass1507.smethod_4().bool_13 = false;
		GClass1233.smethod_4(string.Format(GClass1311.smethod_0(GEnum116.SongSelection_RemovedFromUnplayedSongs), GClass1507.smethod_4().string_19), GStruct88.SkyBlue, 3000, null);
		this.method_17(this.gclass575_0.gclass1494_0.GetValue(), false, null, false);
	}

	// Token: 0x0600243D RID: 9277 RVA: 0x000C7438 File Offset: 0x000C5638
	private void method_59(object sender, EventArgs e)
	{
		GClass539 gclass = new GClass539(string.Format(GClass1311.smethod_0(GEnum116.SongSelection_DeleteFromDisk), GClass1507.smethod_4().string_13), true);
		if (GClass1507.list_0.FindAll((GClass1051 gclass1051_0) => gclass1051_0.string_11 == GClass1507.smethod_4().string_11).Count > 1 && !GClass1507.smethod_4().bool_10)
		{
			gclass.method_6(GClass1311.smethod_0(GEnum116.SongSelection_DeleteAllDifficulties), GStruct88.OrangeRed, new EventHandler(this.method_62), true, false, true);
			gclass.method_6(GClass1311.smethod_0(GEnum116.SongSelection_DeleteOnlyThisDifficulty), GStruct88.OrangeRed, new EventHandler(this.method_61), true, false, true);
			gclass.method_6(GClass1311.smethod_0(GEnum116.SongSelection_DeleteAllVisible), GStruct88.Red, delegate(object sender, EventArgs e)
			{
				GClass565.GClass695 gclass2 = new GClass565.GClass695();
				gclass2.list_0 = new List<GClass1051>();
				foreach (GClass675 gclass3 in this.gclass575_0.list_0)
				{
					if (gclass3.gclass1051_0 != null && !gclass3.bool_4 && (gclass3.gclass675_1 == null || gclass3.gclass675_1.method_24() == (GEnum124)3))
					{
						gclass2.list_0.Add(gclass3.gclass1051_0);
					}
				}
				if (gclass2.list_0.Count == 0)
				{
					GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.SongSelection_NoMapsVisible));
					return;
				}
				if (gclass2.list_0.Count == GClass1507.list_0.Count)
				{
					GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.SongSelection_CantDeleteAllMaps));
					return;
				}
				GClass1187.smethod_10(new GClass554(string.Format(GClass1311.smethod_0(GEnum116.SongSelection_ConfirmDeleteManyBeatmaps), gclass2.list_0.Count), new EventHandler(gclass2.method_0), null, true));
			}, true, false, true);
		}
		else
		{
			gclass.method_6(GClass1311.smethod_0(GEnum116.SongSelection_DeleteThisBeatmap), GStruct88.OrangeRed, new EventHandler(this.method_62), true, false, true);
		}
		gclass.method_6(GClass1311.smethod_0(GEnum116.SongSelection_NoCancel), GStruct88.Gray, null, true, false, true);
		GClass1187.smethod_10(gclass);
	}

	// Token: 0x0600243E RID: 9278 RVA: 0x000C7558 File Offset: 0x000C5758
	private void method_60()
	{
		GClass928.smethod_20(GClass1507.smethod_4().string_8);
		GClass1233.smethod_4(string.Format(GClass1311.smethod_0(GEnum116.SongSelection_ClearedScores), GClass1507.smethod_4().string_19), GStruct88.LimeGreen, 3000, null);
		this.method_47(false);
	}

	// Token: 0x0600243F RID: 9279 RVA: 0x0001C94B File Offset: 0x0001AB4B
	private void method_61(object sender, EventArgs e)
	{
		GClass1507.smethod_18(GClass1507.smethod_4(), false);
	}

	// Token: 0x06002440 RID: 9280 RVA: 0x0001C958 File Offset: 0x0001AB58
	private void method_62(object sender, EventArgs e)
	{
		GClass1233.smethod_4(string.Format(GClass1311.smethod_0(GEnum116.SongSelection_DeletedFromDisk), GClass1507.smethod_4().string_13), GStruct88.Red, 3000, null);
		GClass1507.smethod_18(GClass1507.smethod_4(), true);
	}

	// Token: 0x06002441 RID: 9281 RVA: 0x000C75A4 File Offset: 0x000C57A4
	private void method_63(object sender, EventArgs e)
	{
		GClass565.GClass693 clickContext = new GClass565.GClass693();
		clickContext.gclass565_0 = this;
		clickContext.object_0 = sender2;
		clickContext.eventArgs_0 = e2;
		if (GClass1507.smethod_4() != null && GClass1507.smethod_4().bool_18)
		{
			GClass1187.smethod_65(true);
			if (GClass1507.smethod_4().string_12 == GClass1486.gclass1494_23)
			{
				GClass539 gclass = new GClass539(GClass1311.smethod_0(GEnum116.SongSelection_WarningDestroyChanges), false);
				gclass.method_6(GClass1311.smethod_0(GEnum116.SongSelection_DiscardLocalChanges), GStruct88.OrangeRed, delegate(object sender, EventArgs e)
				{
					clickContext.gclass565_0.method_64(clickContext.object_0, clickContext.eventArgs_0);
				}, true, false, true);
				gclass.method_6(GClass1311.smethod_0(GEnum116.SongSelection_KeepLocalChanges), GStruct88.Gray, null, true, false, true);
				GClass1187.smethod_10(gclass);
			}
			else
			{
				this.method_64(clickContext.object_0, clickContext.eventArgs_0);
			}
			GClass1187.smethod_65(false);
			return;
		}
		GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.SongSelection_UpdateNotAvailable));
	}

	// Token: 0x06002442 RID: 9282 RVA: 0x000C76A8 File Offset: 0x000C58A8
	private void method_64(object sender, EventArgs e)
	{
		GClass1360 gclass = sender as GClass1360;
		if (gclass != null)
		{
			gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0.2f, GClass1187.int_2, GClass1187.int_2 + 400, (GEnum264)0));
			GClass1360 gclass2 = gclass.object_0 as GClass1360;
			if (gclass2 != null)
			{
				gclass2.list_0[0] = gclass2.list_0[0].method_1();
				gclass2.list_0[1] = gclass2.list_0[1].method_1();
			}
			gclass.bool_1 = false;
		}
		this.method_65(GClass1507.smethod_4());
	}

	// Token: 0x06002443 RID: 9283 RVA: 0x000C7748 File Offset: 0x000C5948
	private void method_65(GClass1051 gclass1051_4)
	{
		if (gclass1051_4 == null)
		{
			return;
		}
		GClass1233.smethod_3("Updating " + gclass1051_4.string_13 + "...");
		GClass1291.smethod_19(gclass1051_4, delegate(bool bool_0, string string_0)
		{
			if (bool_0)
			{
				GClass1233.smethod_4(gclass1051_4.string_13 + " was updated to the latest version.", GStruct88.YellowGreen, 4000, null);
			}
			else
			{
				GClass1233.smethod_4(string_0, GStruct88.OrangeRed, 5000, null);
			}
			if (GClass1187.gclass563_0 == this && GClass1507.smethod_4() == gclass1051_4)
			{
				if (bool_0)
				{
					this.method_46(true);
					return;
				}
				this.method_47(false);
			}
		});
	}

	// Token: 0x06002444 RID: 9284 RVA: 0x000C77A8 File Offset: 0x000C59A8
	private void method_66()
	{
		GClass1051 beatmap = GClass1507.smethod_4();
		if (beatmap != null && beatmap != this.gclass1051_3 && (beatmap.int_3 > 0 || beatmap.int_2 <= 0))
		{
			this.gclass1051_3 = beatmap;
			GClass1187.gclass621_0.method_1(delegate
			{
				if (GClass1187.gclass563_0 == this)
				{
					if (GClass1507.smethod_4() == beatmap)
					{
						GClass1291.smethod_4(beatmap, delegate
						{
							if (GClass1187.gclass563_0 == this && GClass1507.smethod_4() == beatmap && !this.bool_1)
							{
								this.method_47(false);
								return;
							}
						});
						return;
					}
				}
			}, 700, false);
			return;
		}
	}

	// Token: 0x06002445 RID: 9285 RVA: 0x000C782C File Offset: 0x000C5A2C
	private void method_67(bool bool_14)
	{
		GClass565.GClass694 gclass = new GClass565.GClass694();
		gclass.bool_0 = bool_14;
		gclass.gclass565_0 = this;
		GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), false);
	}

	// Token: 0x06002446 RID: 9286 RVA: 0x000C7868 File Offset: 0x000C5A68
	private void method_68(object sender, EventArgs e)
	{
		GClass676 gclass = this.gclass575_0.method_72();
		GClass565.string_1 = ((gclass == null || !gclass.method_20()) ? null : gclass.GetDisplayTitle());
		GClass1187.smethod_10(new GClass553(delegate(object sender, EventArgs e)
		{
			if (this.gclass575_0.gclass1494_0.GetValue() == GEnum123.Collection)
			{
				this.method_17(GEnum123.Collection, GClass565.string_1 != null, GClass565.string_1, false);
			}
		}));
	}

	// Token: 0x06002447 RID: 9287 RVA: 0x0001C98E File Offset: 0x0001AB8E
	private void method_69(object sender, EventArgs e)
	{
		this.method_60();
	}

	// Token: 0x06002448 RID: 9288 RVA: 0x000C78B0 File Offset: 0x000C5AB0
	internal static bool smethod_6()
	{
		GClass565 gclass = GClass1187.gclass563_0 as GClass565;
		if (gclass != null && GClass1187.genum113_1 == GEnum113.SelectPlay && GClass1507.smethod_4() != null)
		{
			Class37.smethod_0((GClass942.genum148_0 & GEnum148.Autoplay) > GEnum148.None);
			GClass942.genum148_0 |= GEnum148.Autoplay;
			gclass.StartPlay();
			return true;
		}
		return false;
	}

	// Token: 0x06002449 RID: 9289 RVA: 0x000C7908 File Offset: 0x000C5B08
	private void StartPlay()
	{
		if (GClass1507.smethod_4() != null && !this.gclass575_0.bool_0)
		{
			if (GClass1187.genum102_0 == (GEnum102)2)
			{
				if (!this.bool_1)
				{
					this.gclass1360_18.method_15(80, (GEnum264)0, 0);
					this.method_20(false);
					if (DateTime.Now.Month == 4 && DateTime.Now.Day == 1 && new Random().Next(20) == 1)
					{
						GClass1519.smethod_27("achoo", 1f, (GEnum199)3);
					}
					else
					{
						GClass1519.smethod_27("menuhit", 1f, (GEnum199)3);
					}
				}
				GClass1405.gclass1360_0 = null;
				this.gclass1405_2.bool_6 = false;
				this.gclass1405_1.bool_6 = false;
				GEnum113 genum113_ = GClass1187.genum113_1;
				if (genum113_ == GEnum113.SelectEdit)
				{
					GClass1187.SetMode(GEnum113.Edit, false);
					return;
				}
				if (genum113_ != GEnum113.SelectMulti)
				{
					if (GClass1595.bool_0)
					{
						GClass942.genum148_0 |= GEnum148.Autoplay;
						if (GClass1595.bool_2)
						{
							GClass942.genum148_0 |= GEnum148.Cinema;
						}
					}
					if (this.gclass1376_2 != null)
					{
						this.gclass1376_2.method_7();
					}
					this.bool_1 = true;
					this.gclass575_0.double_2 = 500.0;
					if (this.gclass1360_14 != null)
					{
						GClass1360 gclass = this.gclass1360_14.Clone();
						gclass.float_0 += 0.01f;
						gclass.bool_7 = true;
						gclass.method_24(gclass.float_2 + 0.04f, 1000, (GEnum264)1);
						gclass.method_16(1000);
						this.gclass1405_3.method_11(gclass);
					}
					if (this.gclass1360_15 != null)
					{
						this.gclass1360_15.method_15(80, (GEnum264)0, 0);
						this.gclass1360_15.bool_1 = false;
						GClass1360 gclass2 = this.gclass1360_15.object_0 as GClass1360;
						if (gclass2 != null)
						{
							gclass2.method_15(80, (GEnum264)0, 0);
						}
					}
					this.gclass1405_1.list_2.ForEach(new Action<GClass1357>(GClass565.GClass683.Instance.method_6));
					this.gclass1405_2.list_2.ForEach(new Action<GClass1357>(GClass565.GClass683.Instance.method_7));
					this.gclass560_0.gclass1405_0.list_2.ForEach(new Action<GClass1357>(GClass565.GClass683.Instance.method_8));
					this.gclass1360_9.method_15(100, (GEnum264)0, 0);
					this.gclass1360_10.method_15(100, (GEnum264)0, 0);
					this.gclass1360_4.method_38(GStruct88.SkyBlue, 1000, false, (GEnum264)0);
					this.gclass1360_4.method_15(1000, (GEnum264)0, 0);
					this.gclass1360_4.list_0.Add(new GClass1413(GEnum201.Scale, 1f, 2f, GClass1187.int_2, GClass1187.int_2 + 4000, (GEnum264)1));
					this.gclass1360_4.list_0.Add(new GClass1413(GEnum201.Rotation, 0f, 1f, GClass1187.int_2, GClass1187.int_2 + 4000, (GEnum264)2));
					this.method_24(true);
					GClass1187.smethod_71(GEnum113.Play, false, 1000);
					return;
				}
				GClass1187.SetMode(GEnum113.MatchSetup, false);
				return;
			}
		}
	}

	// Token: 0x0600244A RID: 9290 RVA: 0x000C7C10 File Offset: 0x000C5E10
	private void method_70()
	{
		if (this.gclass1360_5 != null)
		{
			this.gclass1405_1.Remove(this.gclass1360_5);
			this.gclass1360_5 = null;
		}
		if (this.gclass1360_4 != null)
		{
			this.gclass1360_4.bool_0 = false;
			this.gclass1360_4.method_15(300, (GEnum264)0, 0);
			this.gclass1360_4 = null;
		}
		if (this.bool_3 || this.bool_2)
		{
			switch (GClass567.smethod_0())
			{
			case GEnum149.Taiko:
				this.gclass1360_4 = new GClass1360(GClass1422.smethod_1("mode-taiko", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 240f), 0.12f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 70), null);
				break;
			case GEnum149.CatchTheBeat:
				this.gclass1360_4 = new GClass1360(GClass1422.smethod_1("mode-fruits", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 240f), 0.12f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 70), null);
				break;
			case GEnum149.OsuMania:
				this.gclass1360_4 = new GClass1360(GClass1422.smethod_1("mode-mania", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 240f), 0.12f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 70), null);
				break;
			default:
				this.gclass1360_4 = new GClass1360(GClass1422.smethod_1("mode-osu", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 240f), 0.12f, true, new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 70), null);
				break;
			}
			this.gclass1360_4.bool_7 = true;
			this.gclass1405_3.method_11(this.gclass1360_4);
			if (GClass565.bool_11)
			{
				GClass1380 gclass;
				switch (GClass567.smethod_0())
				{
				case GEnum149.Taiko:
					gclass = GClass1422.smethod_1("mode-taiko-small", (GEnum199)7, null);
					break;
				case GEnum149.CatchTheBeat:
					gclass = GClass1422.smethod_1("mode-fruits-small", (GEnum199)7, null);
					break;
				case GEnum149.OsuMania:
					gclass = GClass1422.smethod_1("mode-mania-small", (GEnum199)7, null);
					break;
				default:
					gclass = GClass1422.smethod_1("mode-osu-small", (GEnum199)7, null);
					break;
				}
				GClass1380 gclass2 = gclass;
				float num = (float)(GClass1187.gclass1433_0.method_6() ? 140 : 120);
				this.gclass1360_5 = new GClass1360(gclass2, (GEnum196)12, GEnum275.Centre, (GEnum263)0, new GStruct84(num + 28.8f, 35f), 0.97f, true, GStruct88.White, null);
				this.gclass1360_5.bool_7 = true;
				this.gclass1405_1.method_11(this.gclass1360_5);
				this.gclass1360_5.float_2 = 0f;
				this.gclass1360_5.method_24(1f, 1000, (GEnum264)25);
			}
		}
		this.method_28();
		this.gclass575_0.method_37();
		this.gclass1376_0.method_12();
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_NoGrouping), GEnum123.Search);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByArtist), GEnum123.Artist);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByBPM), GEnum123.BPM);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByCreator), GEnum123.Creator);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByDateAdded), GEnum123.Date);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByDifficulty), GEnum123.Difficulty);
		if (GClass567.smethod_0() == GEnum149.OsuMania)
		{
			this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByKeyCount), GEnum123.Mania_Keys);
		}
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByLength), GEnum123.Length);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByMode), GEnum123.Mode);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByRankAchieved), GEnum123.Rank);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_ByTitle), GEnum123.Title);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_Collections), GEnum123.Collection);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_Favourites), GEnum123.Online_Favourites);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_MyMaps), GEnum123.My_Maps);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_RankedStatus), GEnum123.RankedStatus);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.SongSelection_RecentlyPlayed), GEnum123.Last_Played);
		this.gclass1376_0.list_0.ForEach(new Action<GClass1360>(GClass565.GClass683.Instance.method_9));
		if (GClass567.smethod_0() != GEnum149.OsuMania && this.genum123_0 == GEnum123.Mania_Keys)
		{
			this.method_17(GEnum123.Search, false, null, false);
		}
		else
		{
			this.method_16();
		}
		GClass942.smethod_6(GEnum148.None);
	}

	// Token: 0x0600244B RID: 9291 RVA: 0x0001C996 File Offset: 0x0001AB96
	private void method_71(GEnum149 genum149_0)
	{
		if (GClass567.smethod_0() != genum149_0)
		{
			GClass567.smethod_1(genum149_0);
			Class62.SetMode(genum149_0);
			if (GClass1507.smethod_4() != null && GClass1507.smethod_4().method_2() == GEnum149.Osu)
			{
				this.method_46(true);
			}
			this.method_70();
		}
	}

	// Token: 0x0600244C RID: 9292 RVA: 0x0001C9CC File Offset: 0x0001ABCC
	private void method_72(object object_0, GEnum148 genum148_0)
	{
		this.method_28();
	}

	// Token: 0x0600244D RID: 9293 RVA: 0x000C8118 File Offset: 0x000C6318
	internal static void smethod_7()
	{
		GClass565 gclass = GClass1187.gclass563_0 as GClass565;
		if (gclass != null)
		{
			gclass.method_73(null, null);
		}
	}

	// Token: 0x0600244E RID: 9294 RVA: 0x000C813C File Offset: 0x000C633C
	private void method_73(object sender, EventArgs e)
	{
		GClass565.GClass698 gclass = new GClass565.GClass698();
		gclass.gclass565_0 = this;
		if (this.bool_3)
		{
			GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
			this.gclass575_0.method_56();
			gclass.genum148_0 = GClass942.genum148_0;
			GClass546 gclass2 = new GClass546((GEnum147)15);
			gclass2.method_2(new EventHandler(gclass.method_0));
			GClass1187.smethod_10(gclass2);
		}
	}

	// Token: 0x0600244F RID: 9295 RVA: 0x000C81AC File Offset: 0x000C63AC
	private void method_74(object sender, EventArgs e)
	{
		if (this.bool_3)
		{
			GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
			this.gclass575_0.method_56();
			GClass1187.smethod_10(new GClass542());
		}
	}

	// Token: 0x06002450 RID: 9296 RVA: 0x000C81F0 File Offset: 0x000C63F0
	private void method_75(object sender, EventArgs e)
	{
		if (GClass1187.genum102_0 == (GEnum102)2)
		{
			this.gclass1360_8.list_0.Clear();
			GClass1413 gclass = new GClass1413(GEnum201.Scale, 0.6f, 2f, GClass1187.int_2, GClass1187.int_2 + 800, (GEnum264)0);
			gclass.genum264_0 = (GEnum264)1;
			this.gclass1360_8.list_0.Add(gclass);
			this.gclass1360_8.float_3 = 1f;
			this.gclass1360_8.method_23(0.01f, 100, (GEnum264)0);
			this.gclass1360_8.bool_1 = false;
			this.gclass1360_6.gstruct84_1 = new GStruct84(900f, 900f);
			this.gclass1360_7.gstruct84_1 = new GStruct84(900f, 900f);
			this.StartPlay();
		}
	}

	// Token: 0x06002451 RID: 9297 RVA: 0x000C82BC File Offset: 0x000C64BC
	private void method_76(object sender, EventArgs e)
	{
		GClass1519.smethod_19(null, "select-expand", 1f, false);
		GClass1448 gclass = this.gclass1448_0;
		if (gclass == null)
		{
			return;
		}
		gclass.method_0();
	}

	// Token: 0x06002452 RID: 9298 RVA: 0x0001C9D4 File Offset: 0x0001ABD4
	private void method_77(GClass1414 gclass1414_0, bool bool_14)
	{
		this.bool_10 = (this.bool_10 || bool_14);
	}

	// Token: 0x06002453 RID: 9299 RVA: 0x000C82F4 File Offset: 0x000C64F4
	private void method_78(bool bool_14)
	{
		bool flag = bool_14;
		if (this.bool_10)
		{
			this.bool_10 = false;
			if (this.gclass1415_0.GetText().Length == 0)
			{
				return;
			}
			flag = true;
		}
		bool flag2 = !this.gclass575_0.bool_0 && ((this.int_1 >= 0 && this.int_1 <= GClass1187.int_2) || bool_14);
		if (this.gclass1415_0.GetText().Length <= 0 || (!flag && !flag2))
		{
			if (this.gclass1415_0.GetText().Length == 0)
			{
				this.method_79();
			}
			return;
		}
		this.int_1 = GClass1187.int_2 + 300;
		this.method_80();
		if (!flag2)
		{
			this.gclass1367_8.SetText(GClass1311.smethod_0(GEnum116.SongSelection_Searching));
			return;
		}
		this.gclass575_0.method_47();
		int num = 0;
		int num2 = -1;
		this.int_1 = -1;
		this.string_3 = this.gclass1415_0.GetText();
		string string_ = this.gclass1415_0.GetText().ToLower();
		foreach (GClass675 gclass in this.gclass575_0.list_0)
		{
			gclass.bool_4 = (!(gclass is GClass676) && !gclass.gclass1051_0.bool_4 && GClass1187.genum113_1 == GEnum113.SelectPlay);
		}
		foreach (string string_2 in GClass565.smethod_0(string_))
		{
			GClass565.GDelegate78 gdelegate = GClass565.smethod_1(string_2);
			foreach (GClass675 gclass2 in this.gclass575_0.list_0)
			{
				if (!gclass2.bool_4 && !(gclass2 is GClass676) && !gdelegate(gclass2.gclass1051_0))
				{
					gclass2.bool_4 = true;
				}
			}
		}
		this.gclass575_0.method_39();
		this.gclass575_0.method_64(0.0);
		bool flag3 = true;
		for (int i = 0; i < this.gclass575_0.list_0.Count; i++)
		{
			GClass675 gclass3 = this.gclass575_0.list_0[i];
			if (!gclass3.bool_4 && !(gclass3 is GClass676))
			{
				num++;
				if (flag3)
				{
					if (num2 == -1)
					{
						num2 = i;
					}
					else if (gclass3.method_3())
					{
						flag3 = false;
					}
				}
			}
		}
		GClass675 gclass4 = this.gclass575_0.method_74();
		if (flag3 && num2 > 0 && (gclass4 == null || gclass4.bool_4 || gclass4.int_1 != this.gclass575_0.list_0[num2].int_1))
		{
			this.gclass575_0.method_85(num2, true);
		}
		this.method_81(num);
	}

	// Token: 0x06002454 RID: 9300 RVA: 0x000C85F0 File Offset: 0x000C67F0
	private void method_79()
	{
		if (!this.bool_9)
		{
			return;
		}
		this.gclass575_0.method_47();
		this.string_3 = string.Empty;
		GClass1328.gclass1255_0.Clear();
		foreach (GClass675 gclass in this.gclass575_0.list_0)
		{
			gclass.bool_4 = false;
		}
		this.bool_9 = false;
		this.int_1 = -1;
		this.gclass575_0.method_39();
		this.gclass575_0.method_64(0.0);
		this.gclass1415_0.method_26();
		this.gclass1360_11.list_0.Add(new GClass1413(GEnum201.Fade, this.gclass1360_11.float_3, 0.4f, GClass1187.int_2, GClass1187.int_2 + 200, (GEnum264)0));
		this.gclass1360_11.list_0.Add(new GClass1413(new GStruct84(this.gclass1360_11.gstruct84_1.X, 54f), new GStruct84(this.gclass1360_11.gstruct84_1.X, 46f), GClass1187.int_2, GClass1187.int_2 + 200, (GEnum264)1));
		this.gclass1367_8.method_15(200, (GEnum264)0, 0);
	}

	// Token: 0x06002455 RID: 9301 RVA: 0x000C874C File Offset: 0x000C694C
	private void method_80()
	{
		if (!this.bool_9)
		{
			this.gclass1360_11.list_0.Add(new GClass1413(GEnum201.Fade, this.gclass1360_11.float_3, 0.95f, GClass1187.int_2, GClass1187.int_2 + 300, (GEnum264)0));
			this.gclass1360_11.list_0.Add(new GClass1413(new GStruct84(this.gclass1360_11.gstruct84_1.X, 46f), new GStruct84(this.gclass1360_11.gstruct84_1.X, 54f), GClass1187.int_2, GClass1187.int_2 + 200, (GEnum264)1));
			this.gclass1367_8.FadeIn(300, (GEnum264)0, 0);
			this.bool_9 = true;
		}
	}

	// Token: 0x06002456 RID: 9302 RVA: 0x000C8810 File Offset: 0x000C6A10
	private void method_81(int int_5)
	{
		if (this.bool_9)
		{
			if (int_5 > 1)
			{
				this.gclass1367_8.SetText(string.Format(GClass1311.smethod_0(GEnum116.SongSelection_MatchesFound), int_5));
				return;
			}
			if (int_5 > 0)
			{
				this.gclass1367_8.SetText(string.Format(GClass1311.smethod_0(GEnum116.SongSelection_MatchFound), int_5));
				return;
			}
			this.gclass1367_8.SetText(GClass1311.smethod_0(GEnum116.SongSelection_Reset));
		}
	}

	// Token: 0x0400190B RID: 6411
	private bool bool_0;

	// Token: 0x0400190C RID: 6412
	private bool bool_1;

	// Token: 0x0400190D RID: 6413
	private readonly GClass1360 gclass1360_0;

	// Token: 0x0400190E RID: 6414
	private readonly GClass1360 gclass1360_1;

	// Token: 0x0400190F RID: 6415
	private readonly GClass1360 gclass1360_2;

	// Token: 0x04001910 RID: 6416
	private readonly GClass1367 gclass1367_0;

	// Token: 0x04001911 RID: 6417
	private readonly GClass1367 gclass1367_1;

	// Token: 0x04001912 RID: 6418
	private readonly GClass1367 gclass1367_2;

	// Token: 0x04001913 RID: 6419
	private readonly GClass1367 gclass1367_3;

	// Token: 0x04001914 RID: 6420
	private readonly GClass1367 gclass1367_4;

	// Token: 0x04001915 RID: 6421
	private readonly GClass1367 gclass1367_5;

	// Token: 0x04001916 RID: 6422
	private readonly GClass1376 gclass1376_0;

	// Token: 0x04001917 RID: 6423
	private readonly GClass1376 gclass1376_1;

	// Token: 0x04001918 RID: 6424
	private readonly GClass1051 gclass1051_0;

	// Token: 0x04001919 RID: 6425
	private readonly GClass1367 gclass1367_6;

	// Token: 0x0400191A RID: 6426
	private readonly GClass1367 gclass1367_7;

	// Token: 0x0400191B RID: 6427
	private readonly bool bool_2;

	// Token: 0x0400191C RID: 6428
	private readonly bool bool_3;

	// Token: 0x0400191D RID: 6429
	private readonly GClass1360 gclass1360_3;

	// Token: 0x0400191E RID: 6430
	private readonly List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x0400191F RID: 6431
	private GClass1360 gclass1360_4;

	// Token: 0x04001920 RID: 6432
	private GClass1360 gclass1360_5;

	// Token: 0x04001921 RID: 6433
	private readonly GClass1360 gclass1360_6;

	// Token: 0x04001922 RID: 6434
	private readonly GClass1360 gclass1360_7;

	// Token: 0x04001923 RID: 6435
	private readonly GClass1360 gclass1360_8;

	// Token: 0x04001924 RID: 6436
	private readonly GClass1360 gclass1360_9;

	// Token: 0x04001925 RID: 6437
	private readonly GClass1360 gclass1360_10;

	// Token: 0x04001926 RID: 6438
	private readonly GClass1360 gclass1360_11;

	// Token: 0x04001927 RID: 6439
	private readonly GClass1367 gclass1367_8;

	// Token: 0x04001928 RID: 6440
	private GClass1415 gclass1415_0;

	// Token: 0x04001929 RID: 6441
	private GClass1345 gclass1345_0;

	// Token: 0x0400192A RID: 6442
	private bool bool_4;

	// Token: 0x0400192B RID: 6443
	private static string string_0;

	// Token: 0x0400192C RID: 6444
	private static string string_1;

	// Token: 0x0400192D RID: 6445
	private readonly GClass1367 gclass1367_9;

	// Token: 0x0400192E RID: 6446
	private readonly GClass1405 gclass1405_1;

	// Token: 0x0400192F RID: 6447
	private readonly GClass1405 gclass1405_2;

	// Token: 0x04001930 RID: 6448
	private readonly GClass1405 gclass1405_3;

	// Token: 0x04001931 RID: 6449
	private readonly GClass1405 gclass1405_4;

	// Token: 0x04001932 RID: 6450
	private readonly GClass560 gclass560_0;

	// Token: 0x04001933 RID: 6451
	private GClass1380 gclass1380_0;

	// Token: 0x04001934 RID: 6452
	private readonly GClass1360 gclass1360_12;

	// Token: 0x04001935 RID: 6453
	private readonly GClass1380 gclass1380_1;

	// Token: 0x04001936 RID: 6454
	private readonly GClass1380 gclass1380_2;

	// Token: 0x04001937 RID: 6455
	private readonly GClass1380 gclass1380_3;

	// Token: 0x04001938 RID: 6456
	private readonly GClass1380 gclass1380_4;

	// Token: 0x04001939 RID: 6457
	private readonly GClass1461 gclass1461_0;

	// Token: 0x0400193A RID: 6458
	private readonly GClass1360 gclass1360_13;

	// Token: 0x0400193B RID: 6459
	private int int_0 = -1;

	// Token: 0x0400193C RID: 6460
	private GClass675 gclass675_0;

	// Token: 0x0400193D RID: 6461
	private bool bool_5;

	// Token: 0x0400193E RID: 6462
	internal GClass1360 gclass1360_14;

	// Token: 0x0400193F RID: 6463
	private GClass1360 gclass1360_15;

	// Token: 0x04001940 RID: 6464
	private bool bool_6;

	// Token: 0x04001941 RID: 6465
	private bool bool_7;

	// Token: 0x04001942 RID: 6466
	private bool bool_8;

	// Token: 0x04001943 RID: 6467
	private string string_2;

	// Token: 0x04001944 RID: 6468
	private int int_1 = -1;

	// Token: 0x04001945 RID: 6469
	private bool bool_9;

	// Token: 0x04001946 RID: 6470
	private string string_3;

	// Token: 0x04001947 RID: 6471
	private bool bool_10;

	// Token: 0x04001948 RID: 6472
	private GEnum123 genum123_0;

	// Token: 0x04001949 RID: 6473
	private GClass364 gclass364_0;

	// Token: 0x0400194A RID: 6474
	private int int_2;

	// Token: 0x0400194B RID: 6475
	private List<GClass1360> list_1 = new List<GClass1360>();

	// Token: 0x0400194C RID: 6476
	private GClass1360 gclass1360_16;

	// Token: 0x0400194D RID: 6477
	private GClass1360 gclass1360_17;

	// Token: 0x0400194E RID: 6478
	private GClass1448 gclass1448_0;

	// Token: 0x0400194F RID: 6479
	public static bool bool_11 = true;

	// Token: 0x04001950 RID: 6480
	internal static GClass1494<GEnum149> gclass1494_0;

	// Token: 0x04001951 RID: 6481
	private List<GClass934> list_2;

	// Token: 0x04001952 RID: 6482
	private GClass1376 gclass1376_2;

	// Token: 0x04001953 RID: 6483
	private GClass1360 gclass1360_18;

	// Token: 0x04001954 RID: 6484
	private bool bool_12 = true;

	// Token: 0x04001955 RID: 6485
	private GClass575 gclass575_0;

	// Token: 0x04001956 RID: 6486
	private static bool bool_13;

	// Token: 0x04001957 RID: 6487
	private GClass1367 gclass1367_10;

	// Token: 0x04001958 RID: 6488
	private HashSet<int> hashSet_0 = new HashSet<int>();

	// Token: 0x04001959 RID: 6489
	private static Regex regex_0 = new Regex("^(\\w*)([<>=]=?|!=)(.*)$");

	// Token: 0x0400195A RID: 6490
	private static Regex regex_1 = new Regex("(?x)\r\n            ^\r\n            [+-]?\r\n            (?:\r\n                # start with digit\r\n                (?>\\d+) \\.?\r\n                |\r\n                # start with point\r\n                \\. \\d\r\n            )\r\n            \\d*\r\n            (?: e [+-]? \\d+ )?  # possible exponent\r\n            $\r\n        ");

	// Token: 0x0400195B RID: 6491
	private static KeyValuePair<double, string>[] keyValuePair_0 = new KeyValuePair<double, string>[]
	{
		new KeyValuePair<double, string>(0.0, "osu!"),
		new KeyValuePair<double, string>(1.0, "taiko"),
		new KeyValuePair<double, string>(2.0, "catchthebeat"),
		new KeyValuePair<double, string>(2.0, "ctb"),
		new KeyValuePair<double, string>(3.0, "osu!mania"),
		new KeyValuePair<double, string>(3.0, "osumania"),
		new KeyValuePair<double, string>(3.0, "mania"),
		new KeyValuePair<double, string>(3.0, "o!m")
	};

	// Token: 0x0400195C RID: 6492
	private static KeyValuePair<double, string>[] keyValuePair_1 = new KeyValuePair<double, string>[]
	{
		new KeyValuePair<double, string>(0.0, "unknown"),
		new KeyValuePair<double, string>(1.0, "notsubmitted"),
		new KeyValuePair<double, string>(2.0, "pending"),
		new KeyValuePair<double, string>(4.0, "ranked"),
		new KeyValuePair<double, string>(5.0, "approved"),
		new KeyValuePair<double, string>(6.0, "qualified"),
		new KeyValuePair<double, string>(7.0, "loved")
	};

	// Token: 0x0400195D RID: 6493
	private GEnum102 genum102_0 = (GEnum102)2;

	// Token: 0x0400195E RID: 6494
	private Thread thread_0;

	// Token: 0x0400195F RID: 6495
	private GClass1051 gclass1051_1;

	// Token: 0x04001960 RID: 6496
	private GClass1531 gclass1531_0;

	// Token: 0x04001961 RID: 6497
	private int int_3;

	// Token: 0x04001962 RID: 6498
	private GClass1051 gclass1051_2;

	// Token: 0x04001963 RID: 6499
	private int int_4;

	// Token: 0x04001964 RID: 6500
	private GClass1367 gclass1367_11;

	// Token: 0x04001965 RID: 6501
	private Action action_0;

	// Token: 0x04001966 RID: 6502
	private readonly Dictionary<GClass934, double> dictionary_0 = new Dictionary<GClass934, double>();

	// Token: 0x04001967 RID: 6503
	private GClass1051 gclass1051_3;

	// Token: 0x020004A0 RID: 1184
	public sealed class GClass682
	{
		// Token: 0x06002461 RID: 9313 RVA: 0x0001CA97 File Offset: 0x0001AC97
		internal void method_0()
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_1), false);
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x0001CAB1 File Offset: 0x0001ACB1
		internal void method_1()
		{
			if (GClass1187.gclass563_0 == this.gclass565_0)
			{
				this.gclass565_0.method_17(this.genum123_0, this.bool_0, this.string_0, this.bool_1);
			}
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x000C8BDC File Offset: 0x000C6DDC
		internal void method_2()
		{
			if (GClass1187.gclass563_0 == this.gclass565_0 && !this.gclass565_0.bool_1)
			{
				this.gclass565_0.gclass575_0.bool_1 = true;
				this.gclass565_0.gclass575_0.bool_4 = true;
				this.gclass565_0.gclass575_0.method_86(GClass1507.smethod_4(), this.bool_0, this.string_0, this.bool_1);
				this.gclass565_0.method_78(true);
				this.gclass565_0.gclass575_0.method_64(0.0);
			}
		}

		// Token: 0x04001968 RID: 6504
		public GClass565 gclass565_0;

		// Token: 0x04001969 RID: 6505
		public GEnum123 genum123_0;

		// Token: 0x0400196A RID: 6506
		public bool bool_0;

		// Token: 0x0400196B RID: 6507
		public string string_0;

		// Token: 0x0400196C RID: 6508
		public bool bool_1;
	}

	// Token: 0x020004A1 RID: 1185
	[Serializable]
	public sealed class GClass683
	{
		// Token: 0x06002465 RID: 9317 RVA: 0x0001CAE3 File Offset: 0x0001ACE3
		internal bool method_0(GClass1051 gclass1051_0)
		{
			return gclass1051_0.int_3 == 1011011;
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x000C8C74 File Offset: 0x000C6E74
		internal void method_1(object sender, EventArgs e)
		{
			GClass1519.smethod_19(null, "click-short", 1f, false);
		}

		// Token: 0x06002467 RID: 9319 RVA: 0x000C8C74 File Offset: 0x000C6E74
		internal void method_2(object sender, EventArgs e)
		{
			GClass1519.smethod_19(null, "click-short", 1f, false);
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x0001CAF2 File Offset: 0x0001ACF2
		internal void method_3(object sender, EventArgs e)
		{
			GClass1187.smethod_52("https://osu.offline.invalid/beatmaps/artists");
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x0001CAFE File Offset: 0x0001ACFE
		internal void method_4(GClass1360 gclass1360_0)
		{
			gclass1360_0.float_4 = -999f;
		}

		// Token: 0x0600246A RID: 9322 RVA: 0x000C8C9C File Offset: 0x000C6E9C
		internal void method_5(GClass1357 gclass1357_0)
		{
			GClass1360 gclass = gclass1357_0 as GClass1360;
			if (gclass != null && gclass.GetTexture() != null)
			{
				gclass.GetTexture().bool_2 = false;
			}
		}

		// Token: 0x0600246B RID: 9323 RVA: 0x000C8CC8 File Offset: 0x000C6EC8
		internal void method_6(GClass1357 gclass1357_0)
		{
			if (gclass1357_0.gstruct84_1.Y > 240f)
			{
				gclass1357_0.method_21(new GStruct84(0f, 110f), 800, (GEnum264)1);
				return;
			}
			gclass1357_0.method_21(new GStruct84(0f, -110f), 800, (GEnum264)1);
		}

		// Token: 0x0600246C RID: 9324 RVA: 0x0001CB0B File Offset: 0x0001AD0B
		internal void method_7(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_15(500, (GEnum264)0, 0);
		}

		// Token: 0x0600246D RID: 9325 RVA: 0x0001CB1A File Offset: 0x0001AD1A
		internal void method_8(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_15(500, (GEnum264)0, 0);
			gclass1357_0.bool_1 = false;
		}

		// Token: 0x0600246E RID: 9326 RVA: 0x0001CAFE File Offset: 0x0001ACFE
		internal void method_9(GClass1360 gclass1360_0)
		{
			gclass1360_0.float_4 = -999f;
		}

		// Token: 0x0600246F RID: 9327 RVA: 0x0001CB30 File Offset: 0x0001AD30
		internal void method_10(object sender, EventArgs e)
		{
			GClass565.GClass683.smethod_0(false);
		}

		// Token: 0x06002470 RID: 9328 RVA: 0x0001CB38 File Offset: 0x0001AD38
		internal void method_11(object sender, EventArgs e)
		{
			GClass565.GClass683.smethod_0(true);
		}

		// Token: 0x06002471 RID: 9329 RVA: 0x000C8D20 File Offset: 0x000C6F20
		private static void smethod_0(bool bool_0)
		{
			GClass1051 gclass = GClass1507.smethod_4();
			if (gclass == null || !GClass516.smethod_21(gclass.int_3, gclass.int_2, bool_0))
			{
				GClass1233.smethod_4("This beatmap's page could not be opened.", GStruct88.OrangeRed, 4000, null);
			}
		}

		// Token: 0x06002472 RID: 9330 RVA: 0x0001CB40 File Offset: 0x0001AD40
		internal void method_12()
		{
			GClass1187.smethod_52(GClass526.string_2 + "/?p=beatmaplist");
		}

		// Token: 0x06002473 RID: 9331 RVA: 0x0001CB56 File Offset: 0x0001AD56
		internal void method_13(GClass1051 gclass1051_0)
		{
			GClass1507.smethod_18(gclass1051_0, false);
		}

		// Token: 0x06002474 RID: 9332 RVA: 0x0001CB5F File Offset: 0x0001AD5F
		internal bool method_14(GClass934 gclass934_0)
		{
			return gclass934_0.string_1 == GClass1187.gclass1279_0.method_0();
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x0001CB76 File Offset: 0x0001AD76
		internal void method_15(GClass1360 gclass1360_0)
		{
			gclass1360_0.bool_1 = false;
			gclass1360_0.gclass1413_1 = null;
			gclass1360_0.float_0 -= 0.01f;
			gclass1360_0.method_15(500, (GEnum264)0, 0);
			gclass1360_0.bool_0 = false;
		}

		// Token: 0x06002476 RID: 9334 RVA: 0x0001CBAC File Offset: 0x0001ADAC
		internal void method_16()
		{
			if (!GClass1187.gclass582_0.method_12())
			{
				GClass565.bool_13 = false;
				return;
			}
			GClass1187.gclass582_0.method_39(false);
			GClass1187.gclass582_0.method_11(true);
			GClass1187.gclass582_0.method_29(GClass1187.gclass582_0.gclass1214_0);
		}

		// Token: 0x0400196D RID: 6509
		public static readonly GClass565.GClass683 Instance = new GClass565.GClass683();

		// Token: 0x0400196E RID: 6510
		public static Func<GClass1051, bool> func;

		// Token: 0x0400196F RID: 6511
		public static EventHandler eventHandler;

		// Token: 0x04001970 RID: 6512
		public static EventHandler eventHandler2;

		// Token: 0x04001971 RID: 6513
		public static EventHandler eventHandler3;

		// Token: 0x04001972 RID: 6514
		public static EventHandler eventHandler4;

		// Token: 0x04001973 RID: 6515
		public static EventHandler eventHandler5;

		// Token: 0x04001974 RID: 6516
		public static Action<GClass1360> action;

		// Token: 0x04001975 RID: 6517
		public static Action<GClass1357> action2;

		// Token: 0x04001976 RID: 6518
		public static Action<GClass1357> action3;

		// Token: 0x04001977 RID: 6519
		public static Action<GClass1357> action4;

		// Token: 0x04001978 RID: 6520
		public static Action<GClass1357> action5;

		// Token: 0x04001979 RID: 6521
		public static Action<GClass1360> action6;

		// Token: 0x0400197A RID: 6522
		public static GDelegate130 voidDelegate;

		// Token: 0x0400197B RID: 6523
		public static EventHandler eventHandler6;

		// Token: 0x0400197C RID: 6524
		public static EventHandler eventHandler7;

		// Token: 0x0400197D RID: 6525
		public static GDelegate130 voidDelegate2;

		// Token: 0x0400197E RID: 6526
		public static GDelegate130 voidDelegate3;

		// Token: 0x0400197F RID: 6527
		public static Predicate<GClass1051> predicate;

		// Token: 0x04001980 RID: 6528
		public static Action<GClass1051> action7;

		// Token: 0x04001981 RID: 6529
		public static Func<char, bool> func2;

		// Token: 0x04001982 RID: 6530
		public static Predicate<GClass934> predicate2;

		// Token: 0x04001983 RID: 6531
		public static Predicate<GClass934> predicate3;

		// Token: 0x04001984 RID: 6532
		public static Action<GClass1357> action8;

		// Token: 0x04001985 RID: 6533
		public static Action<GClass1360> action9;

		// Token: 0x04001986 RID: 6534
		public static Action<GClass1360> action10;

		// Token: 0x04001987 RID: 6535
		public static GDelegate130 voidDelegate4;
	}

	// Token: 0x020004A2 RID: 1186
	public sealed class GClass684
	{
		// Token: 0x06002479 RID: 9337 RVA: 0x0001CBF7 File Offset: 0x0001ADF7
		internal void method_0(object sender, EventArgs e)
		{
			this.gclass1360_0.method_24(0.85f, 2000, (GEnum264)1);
		}

		// Token: 0x04001988 RID: 6536
		public GClass1360 gclass1360_0;
	}

	// Token: 0x020004A3 RID: 1187
	public sealed class GClass685
	{
		// Token: 0x0600247B RID: 9339 RVA: 0x000C8D60 File Offset: 0x000C6F60
		internal void OnClick(object sender, EventArgs e)
		{
			GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
			this.gclass565_0.method_71(this.genum149_0);
		}

		// Token: 0x04001989 RID: 6537
		public GClass1360 gclass1360_0;

		// Token: 0x0400198A RID: 6538
		public GClass1367 gclass1367_0;

		// Token: 0x0400198B RID: 6539
		public GEnum149 genum149_0;

		// Token: 0x0400198C RID: 6540
		public GClass565 gclass565_0;
	}

	// Token: 0x020004A4 RID: 1188
	public sealed class GClass686
	{
		// Token: 0x0600247D RID: 9341 RVA: 0x0001CC10 File Offset: 0x0001AE10
		internal bool method_0(GClass1051 gclass1051_0)
		{
			return GClass565.smethod_3(gclass1051_0, this.string_0);
		}

		// Token: 0x0400198D RID: 6541
		public int int_0;

		// Token: 0x0400198E RID: 6542
		public string string_0;
	}

	// Token: 0x020004A5 RID: 1189
	public sealed class GClass687
	{
		// Token: 0x0400198F RID: 6543
		public int int_0;

		// Token: 0x04001990 RID: 6544
		public int int_1;

		// Token: 0x04001991 RID: 6545
		public bool bool_0;

		// Token: 0x04001992 RID: 6546
		public char char_0;
	}

	// Token: 0x020004A6 RID: 1190
	// (Invoke) Token: 0x06002481 RID: 9345
	public delegate bool GDelegate78(GClass1051 gclass1051_0);

	// Token: 0x020004A7 RID: 1191
	public sealed class GClass688
	{
		// Token: 0x04001993 RID: 6547
		public DateTime dateTime_0;

		// Token: 0x04001994 RID: 6548
		public GClass565.GClass689 gclass689_0;
	}

	// Token: 0x020004A8 RID: 1192
	public sealed class GClass689
	{
		// Token: 0x06002485 RID: 9349 RVA: 0x0001CC1E File Offset: 0x0001AE1E
		internal bool method_0(GClass1051 gclass1051_0)
		{
			return GClass565.smethod_2<double>(Math.Round((double)gclass1051_0.float_1, 1), this.string_0, this.double_0) && gclass1051_0.method_2() != GEnum149.OsuMania && gclass1051_0.method_2() != GEnum149.Taiko;
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x0001CC57 File Offset: 0x0001AE57
		internal bool method_1(GClass1051 gclass1051_0)
		{
			return GClass565.smethod_2<double>(Math.Round((double)gclass1051_0.float_2, 1), this.string_0, this.double_0);
		}

		// Token: 0x06002487 RID: 9351 RVA: 0x0001CC77 File Offset: 0x0001AE77
		internal bool method_2(GClass1051 gclass1051_0)
		{
			return GClass565.smethod_2<double>(Math.Round((double)gclass1051_0.float_0, 1), this.string_0, this.double_0) && gclass1051_0.method_2() != GEnum149.OsuMania && gclass1051_0.method_2() != GEnum149.Taiko;
		}

		// Token: 0x06002488 RID: 9352 RVA: 0x0001CCB0 File Offset: 0x0001AEB0
		internal bool method_3(GClass1051 gclass1051_0)
		{
			return GClass565.smethod_2<double>((double)GClass1005.smethod_2(gclass1051_0), this.string_0, this.double_0) && (gclass1051_0.method_2() == GEnum149.OsuMania || gclass1051_0.method_2() == GEnum149.Osu);
		}

		// Token: 0x06002489 RID: 9353 RVA: 0x0001CCE2 File Offset: 0x0001AEE2
		internal bool method_4(GClass1051 gclass1051_0)
		{
			return GClass565.smethod_2<double>((double)gclass1051_0.int_19, this.string_0, this.double_0) && (gclass1051_0.method_2() == GEnum149.OsuMania || gclass1051_0.method_2() == GEnum149.Osu);
		}

		// Token: 0x0600248A RID: 9354 RVA: 0x0001CD14 File Offset: 0x0001AF14
		internal bool method_5(GClass1051 gclass1051_0)
		{
			return GClass565.smethod_2<double>((double)(gclass1051_0.int_17 / 1000), this.string_0, this.double_0);
		}

		// Token: 0x0600248B RID: 9355 RVA: 0x0001CD34 File Offset: 0x0001AF34
		internal bool method_6(GClass1051 gclass1051_0)
		{
			return GClass565.smethod_2<double>((double)Math.Max(gclass1051_0.int_11, gclass1051_0.int_10), this.string_0, this.double_0);
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x0001CD59 File Offset: 0x0001AF59
		internal bool method_7(GClass1051 gclass1051_0)
		{
			return GClass565.smethod_2<double>((double)gclass1051_0.method_2(), this.string_0, this.double_0);
		}

		// Token: 0x0600248D RID: 9357 RVA: 0x0001CD73 File Offset: 0x0001AF73
		internal bool method_8(GClass1051 gclass1051_0)
		{
			return GClass565.smethod_2<double>((double)gclass1051_0.genum215_0, this.string_0, this.double_0) || GClass565.smethod_2<double>((double)gclass1051_0.genum215_0, this.string_0, this.double_0 + 1.0);
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x0001CDB3 File Offset: 0x0001AFB3
		internal bool method_9(GClass1051 gclass1051_0)
		{
			return GClass565.smethod_2<double>((double)gclass1051_0.genum215_0, this.string_0, this.double_0) && GClass565.smethod_2<double>((double)gclass1051_0.genum215_0, this.string_0, this.double_0 + 1.0);
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x0001CDF3 File Offset: 0x0001AFF3
		internal bool method_10(GClass1051 gclass1051_0)
		{
			return GClass565.smethod_2<double>((double)gclass1051_0.genum215_0, this.string_0, this.double_0);
		}

		// Token: 0x06002490 RID: 9360 RVA: 0x0001CE0D File Offset: 0x0001B00D
		internal bool method_11(GClass1051 gclass1051_0)
		{
			string string_ = gclass1051_0.string_12;
			return (string_ != null && string_.ToLower().Contains(this.string_1)) == (this.string_0 == "==");
		}

		// Token: 0x06002491 RID: 9361 RVA: 0x000C8D98 File Offset: 0x000C6F98
		internal bool method_12(GClass1051 gclass1051_0)
		{
			string text = gclass1051_0.string_0;
			bool flag;
			if (text != null && text.ToLower().Contains(this.string_1))
			{
				flag = true;
			}
			else
			{
				string text2 = gclass1051_0.string_1;
				flag = (text2 != null && text2.ToLower().Contains(this.string_1));
			}
			return flag == (this.string_0 == "==");
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x0001CE3E File Offset: 0x0001B03E
		internal bool method_13(GClass1051 gclass1051_0)
		{
			string string_ = gclass1051_0.string_21;
			return (string_ != null && string_.ToLower().Contains(this.string_1)) == (this.string_0 == "==");
		}

		// Token: 0x04001995 RID: 6549
		public string string_0;

		// Token: 0x04001996 RID: 6550
		public double double_0;

		// Token: 0x04001997 RID: 6551
		public string string_1;
	}

	// Token: 0x020004A9 RID: 1193
	public sealed class GClass690
	{
		// Token: 0x06002494 RID: 9364 RVA: 0x0001CE6F File Offset: 0x0001B06F
		internal bool method_0(GClass1051 gclass1051_0)
		{
			return gclass1051_0.method_70() == GEnum146.N && GClass565.smethod_2<DateTime>(gclass1051_0.dateTime_0, "<", this.dateTime_0);
		}

		// Token: 0x04001998 RID: 6552
		public DateTime dateTime_0;
	}

	// Token: 0x020004AA RID: 1194
	public sealed class GClass691
	{
		// Token: 0x06002496 RID: 9366 RVA: 0x000C8DF4 File Offset: 0x000C6FF4
		internal void method_0()
		{
			HashSet<int> hashSet_ = this.gclass565_0.hashSet_0;
			lock (hashSet_)
			{
				this.gclass565_0.hashSet_0.Remove(this.gclass1051_0.int_2);
			}
			if (this.gclass565_0.bool_8)
			{
				return;
			}
			this.gclass565_0.method_33();
			if (this.gclass1051_0 == GClass1507.smethod_4())
			{
				this.gclass565_0.method_35();
			}
		}

		// Token: 0x04001999 RID: 6553
		public GClass565 gclass565_0;

		// Token: 0x0400199A RID: 6554
		public GClass1051 gclass1051_0;
	}

	// Token: 0x020004AB RID: 1195
	public sealed class GClass692
	{
		// Token: 0x06002498 RID: 9368 RVA: 0x0001CE93 File Offset: 0x0001B093
		internal void method_0(object sender, EventArgs e)
		{
			this.gclass1367_0.method_15(100, (GEnum264)0, 0);
			GClass1371 gclass = this.gclass1371_0;
			if (gclass == null)
			{
				return;
			}
			gclass.method_38(GStruct88.White, 100, false, (GEnum264)0);
		}

		// Token: 0x0400199B RID: 6555
		public GClass1367 gclass1367_0;

		// Token: 0x0400199C RID: 6556
		public GClass1371 gclass1371_0;
	}

	// Token: 0x020004AC RID: 1196
	public sealed class GClass693
	{
		// Token: 0x0400199D RID: 6557
		public GClass565 gclass565_0;

		// Token: 0x0400199E RID: 6558
		public object object_0;

		// Token: 0x0400199F RID: 6559
		public EventArgs eventArgs_0;
	}

	// Token: 0x020004AD RID: 1197
	public sealed class GClass694
	{
		// Token: 0x0600249B RID: 9371 RVA: 0x0001CEBE File Offset: 0x0001B0BE
		internal void method_0()
		{
			if (this.bool_0)
			{
				this.gclass565_0.method_46(true);
			}
			else
			{
				this.gclass565_0.method_51();
				GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.SongSelection_UpdateNotAvailable));
			}
			GClass1507.fileSystemWatcher_0.EnableRaisingEvents = true;
		}

		// Token: 0x040019A0 RID: 6560
		public bool bool_0;

		// Token: 0x040019A1 RID: 6561
		public GClass565 gclass565_0;
	}

	// Token: 0x020004AE RID: 1198
	public sealed class GClass695
	{
		// Token: 0x0600249D RID: 9373 RVA: 0x0001CEFB File Offset: 0x0001B0FB
		internal void method_0(object sender, EventArgs e)
		{
			this.list_0.ForEach(new Action<GClass1051>(GClass565.GClass683.Instance.method_13));
		}

		// Token: 0x040019A2 RID: 6562
		public List<GClass1051> list_0;
	}

	// Token: 0x020004AF RID: 1199
	public sealed class GClass696
	{
		// Token: 0x0600249F RID: 9375 RVA: 0x000C8E80 File Offset: 0x000C7080
		internal void method_0(GClass1298 gclass1298_0, Exception exception_0)
		{
			if (exception_0 == null)
			{
				GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_1), false);
			}
			else
			{
				try
				{
					File.Delete(this.gclass565_0.string_2);
				}
				catch
				{
				}
			}
			this.gclass565_0.method_67(this.eventArgs_0 == null);
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x0001CF18 File Offset: 0x0001B118
		internal void method_1()
		{
			this.gclass1051_0.method_55();
		}

		// Token: 0x040019A3 RID: 6563
		public GClass1051 gclass1051_0;

		// Token: 0x040019A4 RID: 6564
		public GClass565 gclass565_0;

		// Token: 0x040019A5 RID: 6565
		public EventArgs eventArgs_0;
	}

	// Token: 0x020004B0 RID: 1200
	public sealed class GClass697
	{
		// Token: 0x060024A2 RID: 9378 RVA: 0x0001CF25 File Offset: 0x0001B125
		internal void Delete(object sender, EventArgs e)
		{
			GClass1496.smethod_9(this.string_0);
			this.gclass565_0.method_17(this.gclass565_0.genum123_0, false, null, false);
		}

		// Token: 0x040019A6 RID: 6566
		public string string_0;

		// Token: 0x040019A7 RID: 6567
		public GClass565 gclass565_0;
	}

	// Token: 0x020004B1 RID: 1201
	public sealed class GClass698
	{
		// Token: 0x060024A4 RID: 9380 RVA: 0x0001CF4B File Offset: 0x0001B14B
		internal void method_0(object sender, EventArgs e)
		{
			if (GClass942.genum148_0 != this.genum148_0 && GClass1486.gclass1494_11 == GEnum218.SelectedMod)
			{
				this.gclass565_0.method_46(true);
			}
		}

		// Token: 0x040019A8 RID: 6568
		public GEnum148 genum148_0;

		// Token: 0x040019A9 RID: 6569
		public GClass565 gclass565_0;
	}
}
