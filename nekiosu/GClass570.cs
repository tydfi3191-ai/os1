using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using osu_ui;

// Token: 0x02000553 RID: 1363
public sealed class GClass570 : GClass563
{
	// Token: 0x060029DB RID: 10715 RVA: 0x000F82B0 File Offset: 0x000F64B0
	private void method_0()
	{
		GClass570.GClass746 gclass = new GClass570.GClass746();
		gclass.gclass570_0 = this;
		if (GClass1187.long_1 < 5L)
		{
			GClass1187.gclass621_0.method_1(new GDelegate130(this.method_0), 50, false);
			return;
		}
		if (GClass1486.gclass1491_138)
		{
			GClass1187.gclass621_0.method_1(delegate
			{
				GClass1519.Pause();
			}, 0, false);
		}
		GClass1187.gclass621_0.method_1(new GDelegate130(GClass570.GClass749.instance.method_0), 100, false);
		GClass570.bool_0 = false;
		this.gclass1360_10.float_2 = 0.9f;
		this.gclass1360_10.gstruct84_2 = new GStruct84(1f, 0f);
		this.gclass1360_10.method_14(1800);
		this.gclass1360_10.list_0.Add(new GClass1413(GEnum201.VectorScale, new GStruct84(1f, 0f), new GStruct84(1f, 1f), GClass1187.int_2 + 200, GClass1187.int_2 + 600, (GEnum264)1));
		GClass589.smethod_1(false);
		gclass.int_0 = 120;
		GClass1187.gclass621_0.method_1(new GDelegate130(gclass.method_0), GClass570.int_4 - gclass.int_0, false);
	}

	// Token: 0x060029DC RID: 10716 RVA: 0x000202B2 File Offset: 0x0001E4B2
	private bool method_1(bool bool_3)
	{
		this.int_3 = GClass1187.int_2;
		if (GClass570.bool_2)
		{
			if (!bool_3)
			{
				GClass1519.smethod_26(new string[]
				{
					"menu-osu",
					"menuhit"
				});
			}
			return true;
		}
		return false;
	}

	// Token: 0x060029DD RID: 10717 RVA: 0x000202E8 File Offset: 0x0001E4E8
	private void method_2(object sender, EventArgs e)
	{
		GClass1187.smethod_62(new EventHandler(this.method_2));
	}

	// Token: 0x060029DE RID: 10718 RVA: 0x000F8410 File Offset: 0x000F6610
	private void method_3()
	{
		if (!GClass1328.bool_13)
		{
			return;
		}
		bool flag = (double)GStruct84.Distance(GClass1328.gstruct84_0, GClass1328.gstruct84_4) > 5.0 * GClass1187.double_0;
		if (!GClass570.bool_2 && flag && GClass1187.gclass1187_0.method_1())
		{
			this.int_3 = GClass1187.int_2;
		}
		if (this.int_3 > 0 && GClass1187.int_2 - this.int_3 > 6000 != GClass570.bool_2)
		{
			this.method_4(!GClass570.bool_2, false);
		}
		if (!GClass1187.bool_6)
		{
			if (flag || GClass1187.int_2 - this.int_3 < 6000)
			{
				GClass589.gclass1405_0.float_0 = (this.gclass1405_4.float_0 = (float)Math.Min(1.0, (double)GClass589.gclass1405_0.float_0 + 0.07999999821186066 * GClass1187.double_0));
				return;
			}
			GClass589.gclass1405_0.float_0 = (this.gclass1405_4.float_0 = (float)Math.Max(0.009999999776482582, (double)GClass589.gclass1405_0.float_0 - 0.0010000000474974513 * GClass1187.double_0));
		}
	}

	// Token: 0x060029DF RID: 10719 RVA: 0x000F8544 File Offset: 0x000F6744
	private void method_4(bool bool_3, bool bool_4)
	{
		GClass570.GClass747 idleTransition = new GClass570.GClass747();
		idleTransition.bool_0 = bool_4;
		idleTransition.gclass570_0 = this;
		GClass570.bool_2 = bool_3;
		GClass1187.gclass584_0.float_0 = (GClass570.bool_2 ? 1f : 0.4f);
		if (GClass570.bool_2)
		{
			this.dictionary_0[this.genum129_0].ForEach(new Action<GClass1360>(idleTransition.method_0));
			this.list_0.ForEach(delegate(GClass1360 gclass1360_0)
			{
				gclass1360_0.method_15((!idleTransition.bool_0) ? 500 : 0, (GEnum264)0, 0);
			});
			this.gclass1360_4.method_18(new GStruct84(0f, this.gclass1360_5.gstruct84_1.Y), (!idleTransition.bool_0) ? 2000 : 0, (GEnum264)1);
			this.gclass1360_5.method_18(new GStruct84(0f, this.gclass1360_5.gstruct84_1.Y), (!idleTransition.bool_0) ? 2000 : 0, (GEnum264)1);
			return;
		}
		this.list_0.ForEach(new Action<GClass1360>(idleTransition.method_1));
		this.dictionary_0[this.genum129_0].ForEach(delegate(GClass1360 gclass1360_0)
		{
			if (gclass1360_0.int_0 == (int)idleTransition.gclass570_0.genum129_0)
			{
				gclass1360_0.FadeIn(350, (GEnum264)0, 0);
				gclass1360_0.gstruct84_1 = gclass1360_0.gstruct84_0 - new GStruct84(100f, 0f);
				gclass1360_0.method_18(gclass1360_0.gstruct84_0, 400, (GEnum264)1);
			}
			if (gclass1360_0.int_0 != -1)
			{
				gclass1360_0.bool_1 = true;
			}
		});
		this.gclass1360_4.method_18(this.gclass1360_4.gstruct84_0, 400, (GEnum264)1);
		this.gclass1360_5.method_18(this.gclass1360_4.gstruct84_0, 400, (GEnum264)1);
	}

	// Token: 0x060029E0 RID: 10720 RVA: 0x000F86D8 File Offset: 0x000F68D8
	private void method_5(string[] string_4, int? nullable_0)
	{
		try
		{
			foreach (string text in string_4.OrderBy(new Func<string, double>(new GClass570.GClass748
			{
				gclass1543_0 = new GClass1543(DateTime.UtcNow.Year * 1000 + DateTime.UtcNow.DayOfYear / 7)
			}.method_0)).Take(nullable_0.GetValueOrDefault(int.MaxValue)))
			{
				GClass538.smethod_3(new GClass1309(int.Parse(text.Split(new char[]
				{
					' '
				})[0]), text, text.Replace(".osz", string.Empty).Substring(text.IndexOf("-")).Trim(), false, 0));
			}
		}
		catch
		{
		}
	}

	// Token: 0x060029E1 RID: 10721 RVA: 0x000202FB File Offset: 0x0001E4FB
	private static void smethod_0()
	{
		GClass570.gclass1303_0 = new GClass1303();
		GClass570.gclass1552_1 = null;
	}

	// Token: 0x060029E2 RID: 10722 RVA: 0x000F87CC File Offset: 0x000F69CC
	internal GClass570(GClass1186 gclass1186_1) : base(gclass1186_1)
	{
	}

	// Token: 0x060029E3 RID: 10723 RVA: 0x000F8EE4 File Offset: 0x000F70E4
	public override void Initialize()
	{
		base.Initialize();
		if (GClass1187.bool_6)
		{
			GClass567.gclass934_0 = null;
		}
		GClass1328.smethod_1(false);
		GClass1595.smethod_0(new GClass1595.GDelegate113(this.method_19));
		GClass1594.smethod_0(new GClass1594.GDelegate112(this.method_9));
		GClass1187.smethod_56(new GDelegate130(this.method_8));
		this.gclass1405_2 = new GClass1405(true)
		{
			bool_7 = true
		};
		this.gclass1405_3 = new GClass1405(true)
		{
			bool_7 = true
		};
		this.gclass1405_4 = new GClass1405(true);
		if (GClass570.bool_0)
		{
			try
			{
				if (GClass1507.list_0.Count == 0 && Directory.GetFiles(GClass1507.string_0).Length + Directory.GetDirectories(GClass1507.string_0).Length < 6)
				{
					this.method_5(new string[]
					{
						"1011011 nekodex - new beginnings.osz",
						"1388906 Raphlesia & BilliumMoto - My Love.osz"
					}, null);
					this.method_5(this.string_0, new int?(8));
					this.method_5(this.string_1, new int?(3));
					this.method_5(this.string_2, new int?(3));
					this.method_5(this.string_3, new int?(3));
				}
			}
			catch
			{
			}
			GClass1328.bool_13 = false;
			GClass1519.bool_0 = false;
			if (GClass1486.gclass1491_138)
			{
				try
				{
					GClass1051 gclass = new GClass1051();
					gclass.method_54(new GClass1322(ResourcesStore.ResourceManager.GetStream("bgm_welcome_circles"), false));
					gclass.string_6 = "circles.ogg";
					gclass.string_0 = "nekodex";
					gclass.string_3 = "circles!";
					gclass.string_16 = "nekodex - circles! (peppy).osu";
					gclass.string_19 = "nekodex - circles!";
					this.gclass1051_0 = gclass;
				}
				catch
				{
					this.gclass1051_0 = null;
				}
				if (this.gclass1051_0 != null)
				{
					GClass1519.smethod_98(this.gclass1051_0, false, true, true, false);
					GClass1507.SetCurrentBeatmap(this.gclass1051_0);
				}
			}
			this.gclass1405_1 = new GClass1405(true);
			this.gclass1360_9 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)5, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0.9999f, true, GStruct88.Black, null);
			this.gclass1360_9.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.int_0, (float)GClass1187.gclass1433_0.int_1);
			this.gclass1360_10 = new GClass1360(GClass1422.smethod_1("welcome_text", (!Class156.bool_0) ? ((GEnum199)1) : ((GEnum199)7), null), (GEnum196)10, GEnum275.Centre, (GEnum263)0, new GStruct84(0f, 0f), 1f, true, GStruct88.White, null);
			this.gclass1360_10.gstruct84_2 = GStruct84.Zero;
			this.gclass1405_1.method_11(this.gclass1360_9);
			this.gclass1405_1.method_11(this.gclass1360_10);
			GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_0), false);
		}
		else
		{
			this.method_22();
			GClass1187.gdelegate130_6 = (GDelegate130)Delegate.Combine(GClass1187.gdelegate130_6, new GDelegate130(this.method_22));
			this.method_21();
			this.method_6(true);
		}
		GClass570.smethod_0();
		this.gclass1360_4 = new GClass1364(GClass1422.smethod_1("menu-nekiosu", (GEnum199)1, null), new GStruct84(-120f, 0f), 0.98f, true, GStruct88.White, 300);
		this.gclass1360_4.genum196_0 = (GEnum196)10;
		this.gclass1360_4.method_2(new EventHandler(this.method_12));
		this.gclass1360_4.bool_1 = true;
		this.gclass1405_3.method_11(this.gclass1360_4);
		this.gclass587_0.gstruct84_0 = new GStruct84((float)GClass1187.gclass1433_0.method_0(), (float)GClass1187.gclass1433_0.method_1()) / 2f + new GStruct84(0f, 0f);
		foreach (object obj in Enum.GetValues(typeof(GClass570.GEnum129)))
		{
			GClass570.GEnum129 key = (GClass570.GEnum129)obj;
			this.dictionary_0.Add(key, new List<GClass1360>());
		}
		this.gclass1360_13 = this.method_10("play", new GStruct84(-100f, -125f), delegate(object sender, EventArgs e)
		{
			if (!GClass527.bool_0 && GClass1519.smethod_13())
			{
				GClass1187.SetMode(GEnum113.SelectPlay, false);
				this.method_15(sender);
			}
		}, GClass570.GEnum129.Main);
		this.gclass1360_14 = this.method_10("edit", new GStruct84(-100f, -60f), new EventHandler(this.method_16), GClass570.GEnum129.Main);
		this.gclass1360_15 = this.method_10("options", new GStruct84(-100f, 5f), new EventHandler(this.method_17), GClass570.GEnum129.Main);
		this.gclass1360_16 = this.method_10("exit", new GStruct84(-100f, 70f), new EventHandler(this.method_18), GClass570.GEnum129.Main);
		this.gclass1360_17 = this.method_10("freeplay", new GStruct84(-100f, -60f), delegate(object sender, EventArgs e)
		{
			GClass1187.SetMode(GEnum113.SelectPlay, false);
			this.method_15(sender);
		}, GClass570.GEnum129.Play);
		this.gclass1360_18 = this.method_10("back", new GStruct84(-100f, 5f), new EventHandler(this.method_13), GClass570.GEnum129.Play);
		this.gclass1360_5 = new GClass1360(GClass1422.smethod_1("menu-nekiosu", (GEnum199)1, null), (GEnum196)10, GEnum275.Centre, (GEnum263)0, new GStruct84(-120f, 0f), 0.981f, true, GStruct88.White, null);
		if (GClass1486.gclass1491_91)
		{
			this.gclass1360_5.method_8(true);
		}
		this.gclass1405_3.method_11(this.gclass1360_5);
		GClass1367 gclass2 = new GClass1367(string.Empty, 14f, new GStruct84(210f, 0f), GStruct84.Zero, 0.95f, true, GStruct88.White, false);
		gclass2.method_62(true);
		this.gclass1367_0 = gclass2;
		this.gclass1405_4.method_11(this.gclass1367_0);
		this.list_0.Add(this.gclass1367_0);
		this.method_25();
		string value = GClass570.smethod_1();
		if (!string.IsNullOrEmpty(value))
		{
			this.gclass1367_3 = new GClass1367(value, 16f, new GStruct84(0f, 52f), new GStruct84((float)GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.method_2(), 0f), 0.989f, false, GStruct88.White, false);
			this.gclass1367_3.genum196_0 = (GEnum196)13;
			this.gclass1367_3.genum270_0 = (GEnum270)2;
			this.gclass1367_3.genum275_0 = GEnum275.TopCentre;
			this.gclass1367_3.method_62(true);
			this.gclass1367_3.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + GClass570.int_4, GClass1187.int_2 + GClass570.int_4 + 1000, (GEnum264)0));
			this.gclass1367_3.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + GClass570.int_4 + 12000, GClass1187.int_2 + GClass570.int_4 + 12500, (GEnum264)0));
			this.gclass1405_4.method_11(this.gclass1367_3);
		}
		this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("menu-bat", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.method_2() - 50f, (float)GClass1187.gclass1433_0.int_1 / GClass1187.gclass1433_0.method_2() - 30f), 0.96f, true, GStruct88.TransparentWhite, null);
		this.gclass1360_2.string_0 = GClass1311.smethod_0(GEnum116.Menu_BAT);
		this.gclass1360_2.bool_1 = true;
		this.gclass1405_4.method_11(this.gclass1360_2);
		this.gclass1360_3 = new GClass1360(GClass1422.smethod_1("menu-subscriber", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.method_2() - 20f, (float)GClass1187.gclass1433_0.int_1 / GClass1187.gclass1433_0.method_2() - 30f), 0.96f, true, GStruct88.TransparentWhite, null);
		this.gclass1360_3.string_0 = GClass1311.smethod_0(GEnum116.Menu_Supporter);
		this.gclass1360_3.bool_1 = true;
		this.gclass1405_4.method_11(this.gclass1360_3);
		this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("menu-osudirect", (GEnum199)1, null), (GEnum196)11, GEnum275.CentreRight, (GEnum263)0, new GStruct84(0f, 0f), 0.95f, true, GStruct88.TransparentWhite, null);
		this.gclass1405_4.method_11(this.gclass1360_1);
		this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("menu-osudirect-over", (GEnum199)1, null), (GEnum196)11, GEnum275.CentreRight, (GEnum263)0, new GStruct84(0f, 0f), 0.96f, true, GStruct88.White, null);
		this.gclass1360_0.float_3 = 0.01f;
		this.gclass1405_4.method_11(this.gclass1360_0);
		this.gclass1360_0.bool_1 = true;
		this.gclass1360_0.method_34(delegate(object sender, EventArgs e)
		{
			if (GClass1187.gclass1187_0.method_1())
			{
				GClass1519.smethod_26(new string[]
				{
					"menu-direct-hover",
					"menuclick"
				});
			}
		});
		this.gclass1360_0.method_2(new EventHandler(this.method_20));
		this.gclass1360_6 = new GClass1360(GClass1422.smethod_1("menu-flash", (GEnum199)1, null), GEnum275.CentreLeft, new GStruct84(0f, 240f), 0.05f, true, GStruct88.TransparentWhite);
		this.gclass1360_6.bool_13 = true;
		this.gclass1360_6.bool_7 = true;
		this.gclass1360_6.gstruct84_2 = new GStruct84(-1f, 4f);
		this.gclass1405_2.method_11(this.gclass1360_6);
		this.gclass1360_7 = new GClass1360(GClass1422.smethod_1("menu-flash", (GEnum199)1, null), GEnum275.CentreRight, new GStruct84((float)GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.method_2(), 240f), 0.05f, true, GStruct88.TransparentWhite);
		this.gclass1360_7.bool_7 = true;
		this.gclass1360_7.bool_13 = true;
		this.gclass1360_7.gstruct84_2 = new GStruct84(1f, 4f);
		this.gclass1405_2.method_11(this.gclass1360_7);
		this.gclass1360_11 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0f, true, GStruct88.Black, null);
		this.gclass1360_11.float_3 = (GClass570.bool_0 ? 0f : 0.4f);
		this.gclass1360_11.float_2 = 1.6f;
		this.gclass1360_11.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.method_0(), 54f);
		this.gclass1405_4.method_11(this.gclass1360_11);
		this.gclass1360_12 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)12, GEnum275.BottomLeft, (GEnum263)0, GStruct84.Zero, 0f, true, GStruct88.Black, null);
		this.gclass1360_12.float_3 = (GClass570.bool_0 ? 0f : 0.4f);
		this.gclass1360_12.float_2 = 1.6f;
		this.gclass1360_12.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.method_0(), 54f);
		this.gclass1405_4.method_11(this.gclass1360_12);
		this.method_24(true);
		this.gclass1380_0 = GClass1422.smethod_1("star2", (GEnum199)1, null);
		GClass1187.smethod_61(new EventHandler(this.method_2));
		if (GClass570.bool_0)
		{
			GClass1187.double_7 = 0.0;
		}
		this.method_4(true, true);
		this.gclass1367_2 = new GClass1367(null, 10f, new GStruct84(0f, (float)(GClass1187.gclass1433_0.method_1() - 34)), 1f, true, GStruct88.White);
		this.gclass1367_2.method_61(GStruct88.White);
		this.gclass1367_2.genum275_0 = GEnum275.TopLeft;
		this.gclass1367_2.genum270_0 = (GEnum270)2;
		this.gclass1405_4.method_11(this.gclass1367_2);
		GClass1187.smethod_77(false, false);
		GClass1187.gclass584_0.float_0 = 1f;
	}

	// Token: 0x060029E4 RID: 10724 RVA: 0x0002030D File Offset: 0x0001E50D
	private void method_6(bool bool_3)
	{
		this.gclass587_0.method_4(GClass651.dictionary_1["MenuGlow"], bool_3);
	}

	// Token: 0x060029E5 RID: 10725 RVA: 0x000F9AE8 File Offset: 0x000F7CE8
	protected override void Dispose(bool bool_3)
	{
		GClass1187.gdelegate130_6 = (GDelegate130)Delegate.Remove(GClass1187.gdelegate130_6, new GDelegate130(this.method_22));
		GClass1595.smethod_1(new GClass1595.GDelegate113(this.method_19));
		GClass1594.smethod_1(new GClass1594.GDelegate112(this.method_9));
		GClass1187.smethod_62(new EventHandler(this.method_2));
		GClass1187.smethod_57(new GDelegate130(this.method_8));
		if (this.gclass1405_2 != null)
		{
			this.gclass1405_2.Dispose();
		}
		if (this.gclass1405_4 != null)
		{
			this.gclass1405_4.Dispose();
		}
		if (this.gclass1405_1 != null)
		{
			this.gclass1405_1.Dispose();
		}
		if (this.gclass1405_3 != null)
		{
			this.gclass1405_3.Dispose();
		}
		if (this.gclass1367_1 != null)
		{
			this.gclass1367_1.bool_0 = false;
		}
		if (this.gclass587_0 != null)
		{
			this.gclass587_0.Dispose();
		}
		if (this.gclass586_0 != null)
		{
			this.gclass586_0.Dispose();
		}
		if (this.gclass1531_0 != null)
		{
			this.gclass1531_0.Dispose();
		}
		if (GClass570.gclass1552_0 != null)
		{
			GClass570.gclass1552_0.Cancel();
			GClass570.gclass1552_0 = null;
		}
		if (GClass570.gclass1552_1 != null)
		{
			GClass570.gclass1552_1.Cancel();
			GClass570.gclass1552_1 = null;
		}
		base.Dispose(bool_3);
	}

	// Token: 0x060029E6 RID: 10726 RVA: 0x000F9C28 File Offset: 0x000F7E28
	public override void Draw()
	{
		this.gclass1405_2.method_21();
		if (this.float_5 < 100f)
		{
			this.gclass1405_3.method_21();
		}
		if (this.gclass1405_1 != null)
		{
			this.gclass1405_1.method_21();
		}
		this.gclass587_0.Draw();
		if (this.float_5 >= 100f)
		{
			this.gclass1405_3.method_21();
		}
		this.gclass1405_4.method_21();
		if (this.float_5 >= 0f)
		{
			this.gclass586_0.Draw();
		}
		base.Draw();
	}

	// Token: 0x060029E7 RID: 10727 RVA: 0x000F9CBC File Offset: 0x000F7EBC
	private void method_7()
	{
		GClass1360 gclass = new GClass1360(GClass1422.smethod_1("menu-osu-shockwave", (GEnum199)1, null), (GEnum196)10, GEnum275.Centre, (GEnum263)0, this.gclass1360_4.gstruct84_1, 0.2f, false, GStruct88.White, null);
		gclass.bool_7 = true;
		gclass.float_3 = 0.1f * this.float_4;
		gclass.method_15(1000, (GEnum264)0, 0);
		gclass.list_0.Add(new GClass1413(GEnum201.Scale, this.gclass1360_4.float_2, this.gclass1360_4.float_2 * 1.4f, GClass1187.int_2, GClass1187.int_2 + 1000, (GEnum264)1));
		this.gclass1405_2.method_11(gclass);
	}

	// Token: 0x060029E8 RID: 10728 RVA: 0x000F9D68 File Offset: 0x000F7F68
	public override void Update()
	{
		if (this.float_5 > 100f && !GClass1187.bool_6)
		{
			this.gclass587_0.float_0 = 1.6f;
			this.gclass587_0.gclass1531_0 = null;
			if (GClass1486.gclass1491_102)
			{
				float num = GClass1328.gstruct84_0.X - (float)(GClass1187.gclass1433_0.int_0 / 2);
				float num2 = GClass1328.gstruct84_0.Y - (float)(GClass1187.gclass1433_0.int_1 / 2);
				GClass1405 gclass = this.gclass1405_3;
				GStruct84 gstruct = this.gclass1405_2.gstruct84_0 = new GStruct84(num, num2) / GClass1187.gclass1433_0.method_2() / 60f;
				gclass.gstruct84_0 = gstruct;
			}
			else
			{
				GClass1405 gclass2 = this.gclass1405_3;
				GStruct84 gstruct = this.gclass1405_2.gstruct84_0 = GStruct84.Zero;
				gclass2.gstruct84_0 = gstruct;
			}
		}
		if (this.float_5 <= 100f && GClass1187.genum102_0 != (GEnum102)0)
		{
			if (this.float_5 >= 0f && GClass1187.bool_4 && GClass1187.int_2 > 1000)
			{
				this.float_5 += 5f;
			}
			if (this.float_5 < 0f)
			{
				this.gclass587_0.float_0 = 2f;
				this.gclass587_0.float_3 = 0.1f;
			}
			else
			{
				this.gclass587_0.float_0 = 1.6f;
				this.gclass587_0.gclass1531_0 = null;
			}
		}
		if (!GClass1187.gclass1187_0.method_1() && GClass1519.int_14 > 40)
		{
			GClass1051 gclass3 = this.gclass1051_0;
			GClass1531 gclass4 = GClass1519.gclass1531_0;
			if (gclass3 == ((gclass4 != null) ? gclass4.gclass1051_0 : null))
			{
				GClass1519.smethod_45(GClass1519.int_14 - 5, true);
			}
		}
		if (this.bool_1 != GClass1519.smethod_62())
		{
			this.bool_1 = GClass1519.smethod_62();
			if (this.bool_1 && (this.int_2 == 0 || GClass1187.int_2 - this.int_2 > 500) && Math.Abs((double)GClass1519.int_4 - GClass1519.smethod_72().double_1) < 500.0)
			{
				int num3 = GClass1545.smethod_1(-1, 2);
				for (int i = 0; i < 100; i++)
				{
					int num4 = GClass1187.int_2 + i * 10;
					int int_ = num4 + GClass1545.smethod_1(300, 1300);
					GClass1413 gclass5 = new GClass1413(GEnum201.Scale, 1f, GClass1545.smethod_6(1f, GClass1486.gclass1491_91 ? 2.1f : 2.8f), num4, int_, (GEnum264)0);
					GClass1413 gclass6 = new GClass1413(GEnum201.Fade, 1f, 0f, num4, int_, (GEnum264)0);
					GClass1413 gclass7 = new GClass1413(GEnum201.Rotation, GClass1545.smethod_6(-2f, 2f), GClass1545.smethod_6(-2f, 2f), num4, int_, (GEnum264)0);
					gclass5.genum264_0 = (GEnum264)1;
					gclass6.genum264_0 = (GEnum264)1;
					gclass7.genum264_0 = (GEnum264)1;
					GStruct84 gstruct = new GStruct84(100f, 490f);
					GClass1360 gclass8 = new GClass1360(this.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct, 1f, false, GStruct88.White, null);
					gclass8.bool_7 = true;
					gclass8.list_0.Add(gclass5);
					gclass8.list_0.Add(gclass6);
					gclass8.list_0.Add(gclass7);
					this.gclass1405_2.method_11(gclass8);
					GClass1187.gclass1385_0.method_1(gclass8, new GStruct84?(new GStruct84((float)num3 * ((float)i - 50f) / 50f * 450f + (float)GClass1545.smethod_1(-50, 50), (float)GClass1545.smethod_1(-800, -700))), true).float_0 = 80f;
					gstruct = new GStruct84((float)(GClass1187.gclass1433_0.method_0() - 100), 490f);
					GClass1360 gclass9 = new GClass1360(this.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct, 1f, false, GStruct88.White, null);
					gclass9.bool_7 = true;
					gclass9.list_0.Add(gclass5);
					gclass9.list_0.Add(gclass6);
					gclass9.list_0.Add(gclass7);
					this.gclass1405_2.method_11(gclass9);
					GClass1187.gclass1385_0.method_1(gclass9, new GStruct84?(new GStruct84((float)num3 * ((float)i - 50f) / 50f * -450f + (float)GClass1545.smethod_1(-50, 50), (float)GClass1545.smethod_1(-800, -700))), true).float_0 = 80f;
				}
				this.int_2 = GClass1187.int_2;
			}
		}
		if (GClass1187.genum113_0 == GEnum113.Exit)
		{
			this.float_0 -= (float)(GClass1187.double_0 * 0.003);
			this.gclass1360_4.float_1 += (float)(GClass1187.double_0 * 0.001);
			this.gclass1360_5.float_1 += (float)(GClass1187.double_0 * 0.001);
			this.gclass1360_4.float_3 -= (float)(GClass1187.double_0 * 0.002);
			this.gclass1360_5.float_3 -= (float)(GClass1187.double_0 * 0.002);
		}
		else if (!this.gclass1360_4.IsHovered() && this.float_0 >= 0f)
		{
			this.float_0 = Math.Max(this.float_0 - (float)(0.012 * GClass1187.double_0), 0f);
		}
		else
		{
			this.float_0 = Math.Min(this.float_0 + (float)(0.012 * GClass1187.double_0), 0.1f);
		}
		int num5 = 32768;
		float num9;
		float num10;
		if (GClass1519.gclass1531_0 != null && !GClass1519.gclass1531_0.IsStreamAvailable())
		{
			int num6 = 0;
			try
			{
				num6 = Class160.smethod_9(GClass1519.gclass1531_0.method_0());
			}
			catch
			{
			}
			int num7 = GClass1625.smethod_7(num6);
			int num8 = GClass1625.smethod_6(num6);
			num5 = num7 + num8;
			num9 = Math.Min(1f, Math.Max(0f, (float)(2 * num7 - 20000) / 45536f) / 2f);
			num10 = Math.Min(1f, Math.Max(0f, (float)(2 * num8 - 20000) / 45536f) / 2f);
		}
		else
		{
			num9 = 0.5f;
			num10 = 0.5f;
		}
		this.method_3();
		if (GClass1519.smethod_9())
		{
			this.gclass1360_6.method_15(50, (GEnum264)0, 0);
			this.gclass1360_7.method_15(50, (GEnum264)0, 0);
		}
		else if (GClass1519.bool_12 && (GClass1519.smethod_62() || (GClass1519.int_17 % (int)GClass1519.smethod_83() == 0 && GClass1519.int_17 > 0)) && GClass1187.genum102_0 == (GEnum102)2)
		{
			int num11 = Math.Max(300, (int)GClass1519.smethod_75());
			if (!GClass1519.smethod_62() || GClass1519.int_17 % 2 == 0)
			{
				this.gclass1360_6.list_0.RemoveAll((GClass1413 gclass1413_0) => gclass1413_0.genum201_0 == GEnum201.Fade);
				this.gclass1360_6.list_0.Add(new GClass1413(GEnum201.Fade, this.gclass1360_6.float_3, num9, GClass1187.int_2, GClass1187.int_2 + 64, (GEnum264)0));
				this.gclass1360_6.list_0.Add(new GClass1413(GEnum201.Fade, num9, 0f, GClass1187.int_2 + 64, GClass1187.int_2 + num11, (GEnum264)2));
			}
			if (!GClass1519.smethod_62() || GClass1519.int_17 % 2 == 1)
			{
				this.gclass1360_7.list_0.RemoveAll(new Predicate<GClass1413>(GClass570.GClass749.instance.method_2));
				this.gclass1360_7.list_0.Add(new GClass1413(GEnum201.Fade, this.gclass1360_7.float_3, num10, GClass1187.int_2, GClass1187.int_2 + 64, (GEnum264)0));
				this.gclass1360_7.list_0.Add(new GClass1413(GEnum201.Fade, num10, 0f, GClass1187.int_2 + 64, GClass1187.int_2 + num11, (GEnum264)2));
			}
		}
		if (GClass1187.int_2 - this.int_0 >= 1000)
		{
			this.int_0 += 1000;
			this.method_25();
		}
		if (GClass1187.bool_4)
		{
			float num12 = GClass1519.smethod_62() ? 1f : (0.6f + Math.Min(1f, Math.Max(0f, (float)(num5 - 30000) / 35536f)) * 0.4f);
			this.float_6 = (float)num5 / 65536f * (float)GClass1519.int_14 / 100f;
			this.float_7 = this.float_7 * 0.9f + 0.1f * this.float_6;
			this.float_4 = this.float_4 * 0.8f + 0.2f * num12;
			if (num12 > this.float_3)
			{
				this.float_3 = Math.Min(1f, this.float_3 + 0.05f);
			}
			else
			{
				this.float_3 = Math.Max(0f, this.float_3 - 0.0007f);
			}
			if (GClass1187.genum117_0 == GEnum117.Updating)
			{
				this.gclass1367_2.SetText(GClass1474.smethod_2(true));
			}
			else
			{
				this.gclass1367_2.SetText(null);
			}
		}
		int num13 = this.int_1;
		float num14 = 0f;
		int num15 = 0;
		this.int_1 = 0;
		if (this.float_5 < 0f && this.gclass1360_9 != null)
		{
			this.gclass1360_10.float_2 += (float)(0.0008 * GClass1187.double_0);
		}
		if (GClass1519.smethod_9())
		{
			num14 = (float)(GClass1187.int_2 % 1000);
			num15 = 1000;
			this.int_1 = GClass1187.int_2 / 1000;
		}
		else if (GClass1507.smethod_4() != null && !GClass1519.smethod_9() && GClass1519.smethod_74() && GClass1519.smethod_63() > 0.0)
		{
			num14 = (float)((int)(((double)GClass1519.int_4 + GClass1187.double_0 * 16.666666666666668 - GClass1519.smethod_78()) % GClass1519.smethod_75()));
			this.int_1 = (int)(((double)GClass1519.int_4 + GClass1187.double_0 * 16.666666666666668 - GClass1519.smethod_78()) / GClass1519.smethod_75());
			num15 = (int)GClass1519.smethod_75();
		}
		if (num13 != this.int_1)
		{
			if (this.gclass1360_4.IsHovered() && GClass1187.gclass1187_0.method_1() && (GClass1519.int_18 > 0 || this.int_1 >= 16))
			{
				GClass1519.smethod_23("heartbeat", GClass1519.int_14, (GEnum199)3, false);
			}
			this.method_7();
		}
		bool flag = GClass1519.smethod_62() && !GClass1519.smethod_9();
		if (GClass1519.bool_12)
		{
			this.float_2 = this.float_4;
		}
		float num16 = 1f - (this.float_6 - this.float_7) / 0.5f;
		float num17 = (num15 > 0) ? (num14 / (float)num15) : 0.5f;
		num15 = 1;
		float num18 = (float)Math.Pow(0.5, GClass1187.double_0);
		num14 = (this.float_1 = this.float_1 * num18 + GClass1614.smethod_18(1f - (num17 * 0.5f + num16 * 0.5f), 0f, 1f) * (1f - num18));
		this.gclass1360_4.float_2 = GClass1614.smethod_7(num14, 1.05f + this.float_0, 1f + this.float_0, 1f);
		this.gclass1360_5.float_3 = GClass1614.smethod_7(num14, flag ? 0.1f : 0.4f, 0f, (float)num15) * this.float_2;
		this.gclass1360_5.float_2 = GClass1614.smethod_7(num14, 1.05f + this.float_0, 1.08f + this.float_0, (float)num15);
		this.gclass1360_5.bool_7 = flag;
		this.gclass587_0.gstruct84_0 = -this.gclass1405_2.gstruct84_0 + this.gclass1360_4.gstruct84_1 + new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), (float)(GClass1187.gclass1433_0.method_1() / 2));
		this.gclass587_0.method_1(GClass1614.smethod_8((float)num15 - num14, 1.05f + this.float_0, 1.08f + this.float_0, (float)num15) * 150f + (float)((this.float_5 < 0f) ? 8 : 0));
		if (this.float_5 < 100f)
		{
			this.gclass587_0.float_3 = 0.2f * ((float)GClass1187.int_2 / (float)GClass570.int_4);
		}
		else
		{
			this.gclass587_0.float_3 = (1f - this.gclass1360_4.gstruct84_1.X / -120f * 0.7f) * (flag ? 1f : 0.7f);
		}
		this.gclass587_0.Update();
		if (this.float_5 >= 0f)
		{
			this.gclass586_0.Update();
		}
		base.Update();
	}

	// Token: 0x060029E9 RID: 10729 RVA: 0x0002032A File Offset: 0x0001E52A
	private void method_8()
	{
		this.method_15(null);
	}

	// Token: 0x060029EA RID: 10730 RVA: 0x000FAA60 File Offset: 0x000F8C60
	private void method_9(object object_0, List<GEnum104> list_2)
	{
		GEnum104 genum = list_2[0];
		if (genum != (GEnum104)340)
		{
			if (genum == (GEnum104)341)
			{
				this.method_19(null, GEnum104.P);
				return;
			}
		}
		else
		{
			this.method_19(null, GEnum104.Escape);
		}
	}

	// Token: 0x060029EB RID: 10731 RVA: 0x000FAA9C File Offset: 0x000F8C9C
	private GClass1360 method_10(string string_4, GStruct84 gstruct84_0, EventHandler eventHandler_1, GClass570.GEnum129 genum129_1)
	{
		GClass570.GClass750 sounds = new GClass570.GClass750();
		sounds.string_0 = string_4;
		GClass1360 gclass = new GClass1360(GClass1422.smethod_1("menu-button-" + sounds.string_0, (GEnum199)1, null), (GEnum196)10, GEnum275.TopLeft, (GEnum263)0, gstruct84_0, 0.8f - (float)genum129_1 / 10f, true, (genum129_1 == this.genum129_0) ? GStruct88.White : GStruct88.TransparentWhite, null);
		GClass1360 gclass2 = new GClass1360(GClass1422.smethod_1("menu-button-" + sounds.string_0 + "-over", (GEnum199)1, null), (GEnum196)10, GEnum275.TopLeft, (GEnum263)0, gstruct84_0, 0.81f - (float)genum129_1 / 10f, true, GStruct88.TransparentWhite, null);
		gclass.list_2 = new List<GClass1413>
		{
			new GClass1413(gclass.gstruct84_1, gclass.gstruct84_1 + new GStruct84(20f, 0f), 0, 580, (GEnum264)0)
			{
				genum264_0 = (GEnum264)25
			}
		};
		gclass.list_3 = new List<GClass1413>
		{
			new GClass1413(GStruct84.Zero, gclass.gstruct84_1, 0, 400, (GEnum264)1)
			{
				genum264_0 = (GEnum264)7
			}
		};
		gclass.method_34(delegate(object sender, EventArgs e)
		{
			GClass1360 gclass3 = sender as GClass1360;
			if (this.genum129_0 == (GClass570.GEnum129)gclass3.int_0 && gclass3.object_0 != null)
			{
				GClass1360 gclass4 = (GClass1360)gclass3.object_0;
				gclass4.list_0.Clear();
				gclass4.list_0.AddRange(gclass3.list_0);
				gclass4.FadeIn(30, (GEnum264)0, 0);
			}
		});
		gclass.method_36(new EventHandler(this.method_11));
		gclass.object_0 = gclass2;
		gclass.int_0 = (int)genum129_1;
		gclass.bool_1 = true;
		gclass.method_2(eventHandler_1);
		gclass.method_2(delegate(object sender, EventArgs e)
		{
			GClass1360 gclass3 = (GClass1360)sender;
			if (!gclass3.GetTexture().string_1.Contains("-play") && !gclass3.GetTexture().string_1.Contains("-back"))
			{
				GClass1360 gclass4 = gclass3.Clone();
				gclass4.bool_0 = false;
				gclass4.bool_7 = true;
				gclass4.float_0 = this.gclass1360_4.float_0 - 0.001f;
				gclass4.gstruct88_0 = new GStruct88(0, 78, 165, byte.MaxValue);
				gclass4.float_3 = 0.6f;
				if (gclass4.list_0.Find(new Predicate<GClass1413>(GClass570.GClass749.instance.method_1)) == null)
				{
					gclass4.method_15(500, (GEnum264)0, 0);
				}
				this.gclass1405_2.method_11(gclass4);
			}
		});
		gclass2.int_0 = -1;
		this.gclass1405_3.method_11(gclass);
		this.gclass1405_3.method_11(gclass2);
		this.dictionary_0[genum129_1].Add(gclass);
		this.dictionary_0[genum129_1].Add(gclass2);
		gclass.method_34(new EventHandler(sounds.method_0));
		gclass.method_2(delegate(object sender, EventArgs e)
		{
			GClass1519.smethod_26(new string[]
			{
				"menu-" + sounds.string_0 + "-click",
				sounds.string_0.Contains("back") ? "menuback" : "menuhit"
			});
		});
		return gclass;
	}

	// Token: 0x060029EC RID: 10732 RVA: 0x000FACA4 File Offset: 0x000F8EA4
	private void method_11(object sender, EventArgs e)
	{
		GClass1360 gclass = sender as GClass1360;
		if (gclass.object_0 != null && gclass.int_0 == (int)this.genum129_0)
		{
			GClass1360 gclass2 = (GClass1360)gclass.object_0;
			gclass2.list_0.Clear();
			gclass2.list_0.AddRange(gclass.list_0);
			gclass2.method_15(500, (GEnum264)0, 0);
		}
	}

	// Token: 0x060029ED RID: 10733 RVA: 0x00020333 File Offset: 0x0001E533
	private void method_12(object sender, EventArgs e)
	{
		this.float_0 -= 0.08f;
		if (!this.method_1(false))
		{
			if (this.genum129_0 == GClass570.GEnum129.Main)
			{
				this.gclass1360_13.method_0(true);
				return;
			}
			this.gclass1360_17.method_0(true);
		}
	}

	// Token: 0x060029EE RID: 10734 RVA: 0x00020373 File Offset: 0x0001E573
	private void method_13(object sender, EventArgs e)
	{
		this.method_14(GClass570.GEnum129.Main);
	}

	// Token: 0x060029EF RID: 10735 RVA: 0x000FAD04 File Offset: 0x000F8F04
	private void method_14(GClass570.GEnum129 genum129_1)
	{
		if (this.genum129_0 == genum129_1)
		{
			return;
		}
		bool flag = genum129_1 < this.genum129_0;
		this.genum129_0 = genum129_1;
		foreach (KeyValuePair<GClass570.GEnum129, List<GClass1360>> keyValuePair in this.dictionary_0)
		{
			if (this.genum129_0 == keyValuePair.Key)
			{
				using (List<GClass1360>.Enumerator enumerator2 = keyValuePair.Value.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						GClass1360 gclass = enumerator2.Current;
						gclass.list_0.Clear();
						gclass.gstruct84_1 = gclass.gstruct84_0;
						if (!gclass.GetTexture().string_1.Contains("-over"))
						{
							gclass.bool_1 = true;
						}
						if (gclass.int_0 == (int)this.genum129_0)
						{
							gclass.FadeIn(80, (GEnum264)0, 0);
							gclass.gstruct84_1 = gclass.gstruct84_0 + new GStruct84((float)(flag ? 15 : -30), 0f);
							gclass.method_18(gclass.gstruct84_0, 200, (GEnum264)1);
						}
					}
					continue;
				}
			}
			foreach (GClass1360 gclass2 in keyValuePair.Value)
			{
				gclass2.list_0.RemoveAll(new Predicate<GClass1413>(GClass570.GClass749.instance.method_3));
				gclass2.method_15(160, (GEnum264)0, 0);
				gclass2.bool_1 = false;
			}
		}
	}

	// Token: 0x060029F0 RID: 10736 RVA: 0x000FAEE8 File Offset: 0x000F90E8
	private void method_15(object object_0)
	{
		foreach (KeyValuePair<GClass570.GEnum129, List<GClass1360>> keyValuePair in this.dictionary_0)
		{
			foreach (GClass1360 gclass in keyValuePair.Value)
			{
				if (object_0 == null || (gclass != object_0 && gclass != ((GClass1360)object_0).object_0))
				{
					gclass.list_0.Clear();
					gclass.method_21(new GStruct84(-50f, 0f), 100, (GEnum264)0);
					gclass.method_15(100, (GEnum264)0, 0);
				}
			}
		}
	}

	// Token: 0x060029F1 RID: 10737 RVA: 0x0002037C File Offset: 0x0001E57C
	private void method_16(object sender, EventArgs e)
	{
		if (!GClass527.bool_0 && GClass1519.smethod_13() && !this.method_1(false))
		{
			GClass567.smethod_1(GEnum149.Osu);
			GClass1187.SetMode(GEnum113.SelectEdit, false);
			this.method_15(sender);
		}
	}

	// Token: 0x060029F2 RID: 10738 RVA: 0x000203A9 File Offset: 0x0001E5A9
	private void method_17(object sender, EventArgs e)
	{
		if (!this.method_1(false))
		{
			GClass1187.gclass582_0.method_39(false);
			GClass1187.gclass582_0.method_11(true);
		}
	}

	// Token: 0x060029F3 RID: 10739 RVA: 0x000203CA File Offset: 0x0001E5CA
	private void method_18(object sender, EventArgs e)
	{
		if (!this.method_1(false) && !GClass1187.bool_26)
		{
			GClass1187.smethod_12(false);
		}
	}

	// Token: 0x060029F4 RID: 10740 RVA: 0x000FAFB8 File Offset: 0x000F91B8
	private bool method_19(object object_0, GEnum104 genum104_0)
	{
		if (this.genum129_0 == GClass570.GEnum129.Main)
		{
			if (genum104_0 != GEnum104.Escape)
			{
				switch (genum104_0)
				{
				case GEnum104.D:
					this.method_20(null, null);
					return true;
				case GEnum104.E:
					this.gclass1360_14.method_0(true);
					return true;
				case GEnum104.F:
					GClass1486.gclass1491_73.method_3();
					return true;
				default:
					switch (genum104_0)
					{
					case GEnum104.O:
						this.gclass1360_15.method_0(true);
						return true;
					case GEnum104.P:
						this.gclass1360_4.method_0(true);
						return true;
					case GEnum104.Q:
						break;
					default:
						return false;
					}
					break;
				}
			}
			GClass1187.smethod_12(true);
			return true;
		}
		if (this.method_1(false))
		{
			return false;
		}
		if (genum104_0 == GEnum104.Escape || genum104_0 == GEnum104.B)
		{
			this.gclass1360_18.method_0(true);
			return true;
		}
		if (genum104_0 == GEnum104.P)
		{
			this.gclass1360_4.method_0(true);
			return true;
		}
		return false;
	}

	// Token: 0x060029F5 RID: 10741 RVA: 0x000203E2 File Offset: 0x0001E5E2
	private void method_20(object sender, EventArgs e)
	{
		if (GClass516.FullyOffline)
		{
			return;
		}
		GClass1519.smethod_26(new string[]
		{
			"menu-direct-click",
			"menuhit"
		});
		GClass1187.SetMode(GEnum113.OnlineSelection, false);
	}

	// Token: 0x060029F6 RID: 10742 RVA: 0x000FB084 File Offset: 0x000F9284
	private void method_21()
	{
		GClass1187.gclass1279_0.method_15(new GStruct84(0f, 0f), false, 0);
		GClass1187.gclass1279_0.list_0[0].float_0 = 0.8f;
		if (!GClass1187.bool_6)
		{
			this.gclass1405_4.method_13<GClass1360>(GClass1187.gclass1279_0.list_0);
		}
	}

	// Token: 0x060029F7 RID: 10743 RVA: 0x00020410 File Offset: 0x0001E610
	private void method_22()
	{
		if (GClass1187.genum117_0 == GEnum117.NeedsRestart)
		{
			this.method_28();
			return;
		}
		this.method_29();
	}

	// Token: 0x060029F8 RID: 10744 RVA: 0x00020427 File Offset: 0x0001E627
	private void method_23()
	{
		this.method_24(false);
	}

	// Token: 0x060029F9 RID: 10745 RVA: 0x000FB0E4 File Offset: 0x000F92E4
	private void method_24(bool bool_3)
	{
		if (!GClass1187.bool_6 && this.float_5 >= 0f)
		{
			this.gclass1360_2.method_15(100, (GEnum264)0, 0);
			this.gclass1360_3.method_15(100, (GEnum264)0, 0);
			if (GClass516.FullyOffline)
			{
				this.gclass1360_0.bool_1 = false;
				this.gclass1360_0.method_15(0, (GEnum264)0, 0);
				this.gclass1360_1.method_15(0, (GEnum264)0, 0);
			}
			else
			{
				this.gclass1360_0.method_23(0.01f, 200, (GEnum264)0);
				this.gclass1360_0.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.01f, 1f, 0, 140, (GEnum264)0);
				this.gclass1360_1.FadeIn(200, (GEnum264)0, 0);
			}
			this.method_6(false);
		}
	}

	// Token: 0x060029FA RID: 10746 RVA: 0x000FB1AC File Offset: 0x000F93AC
	private static string smethod_1()
	{
		if (GClass1187.bool_6)
		{
			return string.Empty;
		}
		if (!string.IsNullOrEmpty(GClass526.string_0))
		{
			return string.Concat(new string[]
			{
				"Welcome to osu!",
				GClass526.string_0,
				" (",
				GClass526.smethod_2(),
				")."
			});
		}
		if (!GClass1486.gclass1491_136)
		{
			return string.Empty;
		}
		int num = GClass1486.gclass1493_13 % 30;
		GClass1486.gclass1493_13.method_6((num + 1) % 30);
		return GClass1311.smethod_0(GEnum116.MenuTip_1 + num);
	}

	// Token: 0x060029FB RID: 10747 RVA: 0x000FB244 File Offset: 0x000F9444
	private void method_25()
	{
		string text;
		if (GClass1486.gclass1494_23.GetValue().Length > 0)
		{
			int num = GClass1187.int_2;
			int num2 = num / 3600000;
			int num3 = num - num2 * 3600000;
			int num4 = num3 / 60000;
			int num5 = (num3 - num4 * 60000) / 1000;
			object arg = (num2 > 0) ? string.Format("{0:00}:{1:00}:{2:00}", num2, num4, num5) : ((num4 <= 0) ? string.Format(GClass1311.smethod_0(GEnum116.Menu_RunningSeconds), num5) : string.Format("{0:00}:{1:00}", num4, num5));
			text = string.Format(GClass1311.smethod_0(GEnum116.Menu_GeneralInformation), GClass1507.list_0.Count, arg, DateTime.Now.ToShortTimeString());
		}
		else
		{
			text = string.Format(GClass1311.smethod_0(GEnum116.Menu_GeneralInformation_Offline), GClass1507.list_0.Count);
		}
		this.gclass1367_0.SetText(text);
	}

	// Token: 0x060029FC RID: 10748 RVA: 0x000FB344 File Offset: 0x000F9544
	private void method_26()
	{
		this.gclass1360_8.list_0.RemoveAll(new Predicate<GClass1413>(GClass570.GClass749.instance.method_4));
		this.gclass1360_8.list_0.Add(new GClass1413(GEnum201.Rotation, this.gclass1360_8.float_1, this.gclass1360_8.float_1 + 3.1415927f, GClass1187.int_2, GClass1187.int_2 + 1500, (GEnum264)1)
		{
			bool_0 = true,
			int_2 = 2500
		});
		this.gclass1360_8.list_0.Add(new GClass1413(GEnum201.Rotation, this.gclass1360_8.float_1 + 3.1415927f, this.gclass1360_8.float_1 + 6.2831855f, GClass1187.int_2 + 2500, GClass1187.int_2 + 4000, (GEnum264)2)
		{
			bool_0 = true,
			int_2 = 2500
		});
	}

	// Token: 0x060029FD RID: 10749 RVA: 0x000FB428 File Offset: 0x000F9628
	private void method_27()
	{
		this.gclass1360_8.list_0.RemoveAll(new Predicate<GClass1413>(GClass570.GClass749.instance.method_5));
		this.gclass1360_8.list_0.Add(new GClass1413(GEnum201.Rotation, this.gclass1360_8.float_1, this.gclass1360_8.float_1 + 6.2831855f, GClass1187.int_2, GClass1187.int_2 + 2000, (GEnum264)0)
		{
			bool_0 = true
		});
	}

	// Token: 0x060029FE RID: 10750 RVA: 0x000FB4A0 File Offset: 0x000F96A0
	private void method_28()
	{
		if (this.gclass1360_8 == null)
		{
			if (this.gclass1371_0 != null)
			{
				this.gclass1371_0.method_15(500, (GEnum264)0, 0);
			}
			if (this.gclass1367_3 != null && this.gclass1367_3.GetText().Length > 60)
			{
				this.gclass1367_3.method_15(500, (GEnum264)0, 0);
			}
			this.gclass1360_8 = new GClass1360(GClass1422.smethod_1("menu-update", (GEnum199)1, null), (GEnum196)13, GEnum275.Centre, (GEnum263)0, new GStruct84(0f, 22f), 0.96f, true, GStruct88.TransparentWhite, null);
			this.gclass1360_8.FadeIn(500, (GEnum264)0, 0);
			this.list_1.Add(this.gclass1360_8);
			this.gclass1405_4.method_11(this.gclass1360_8);
			this.method_26();
			GClass1413 gclass = new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 1500, GClass1187.int_2 + 2000, (GEnum264)0)
			{
				bool_0 = true,
				int_2 = 4000
			};
			GClass1413 gclass2 = new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2 + 3500, GClass1187.int_2 + 4000, (GEnum264)0)
			{
				bool_0 = true,
				int_2 = 4000
			};
			GClass1367 gclass3 = new GClass1367(GClass1311.smethod_0(GEnum116.Update_ClickToUpdate1), 14f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), (float)GClass1187.gclass1433_0.method_1() - 22f), 0.97f, true, GStruct88.White);
			this.method_30(gclass3);
			gclass3.method_14(500);
			gclass3.list_0.Add(gclass.Clone());
			gclass3.list_0.Add(gclass2.Clone());
			this.gclass1405_4.method_11(gclass3);
			this.list_1.Add(gclass3);
			GClass1367 gclass4 = new GClass1367(GClass1311.smethod_0(GEnum116.Update_ClickToUpdate2), 14f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), (float)GClass1187.gclass1433_0.method_1() - 22f), 0.97f, true, GStruct88.TransparentWhite);
			this.method_30(gclass4);
			gclass4.list_0.Add(gclass.method_1());
			gclass4.list_0.Add(gclass2.method_1());
			this.gclass1405_4.method_11(gclass4);
			this.list_1.Add(gclass4);
		}
	}

	// Token: 0x060029FF RID: 10751 RVA: 0x000FB6F8 File Offset: 0x000F98F8
	private void method_29()
	{
		this.list_1.ForEach(new Action<GClass1360>(GClass570.GClass749.instance.method_6));
		this.list_1.Clear();
		if (this.gclass1371_0 != null)
		{
			this.gclass1371_0.FadeIn(500, (GEnum264)0, 0);
		}
		this.gclass1360_8 = null;
	}

	// Token: 0x06002A00 RID: 10752 RVA: 0x000FB74C File Offset: 0x000F994C
	private void method_30(GClass1367 gclass1367_4)
	{
		gclass1367_4.method_34(new EventHandler(this.method_31));
		gclass1367_4.method_36(new EventHandler(this.method_32));
		gclass1367_4.bool_1 = true;
		gclass1367_4.method_63(true);
		gclass1367_4.method_53(true);
		gclass1367_4.method_59(new GStruct88(0, 0, 0, 100));
		gclass1367_4.genum275_0 = GEnum275.Centre;
		gclass1367_4.method_2(new EventHandler(GClass570.GClass749.instance.method_10));
	}

	// Token: 0x06002A01 RID: 10753 RVA: 0x00020430 File Offset: 0x0001E630
	private void method_31(object sender, EventArgs e)
	{
		this.list_1.ForEach(new Action<GClass1360>(GClass570.GClass749.instance.method_7));
		this.method_27();
	}

	// Token: 0x06002A02 RID: 10754 RVA: 0x00020453 File Offset: 0x0001E653
	private void method_32(object sender, EventArgs e)
	{
		if (this.list_1.Find(new Predicate<GClass1360>(GClass570.GClass749.instance.method_8)) == null)
		{
			this.list_1.ForEach(new Action<GClass1360>(GClass570.GClass749.instance.method_9));
			this.method_26();
		}
	}

	// Token: 0x04001E7C RID: 7804
	internal static bool bool_0 = true;

	// Token: 0x04001E7D RID: 7805
	private readonly Dictionary<GClass570.GEnum129, List<GClass1360>> dictionary_0 = new Dictionary<GClass570.GEnum129, List<GClass1360>>();

	// Token: 0x04001E7E RID: 7806
	private GClass570.GEnum129 genum129_0;

	// Token: 0x04001E7F RID: 7807
	private GClass1367 gclass1367_0;

	// Token: 0x04001E80 RID: 7808
	private GClass1371 gclass1371_0;

	// Token: 0x04001E81 RID: 7809
	private GClass1360 gclass1360_0;

	// Token: 0x04001E82 RID: 7810
	private GClass1360 gclass1360_1;

	// Token: 0x04001E83 RID: 7811
	private GClass1360 gclass1360_2;

	// Token: 0x04001E84 RID: 7812
	private GClass1360 gclass1360_3;

	// Token: 0x04001E85 RID: 7813
	private int int_0;

	// Token: 0x04001E86 RID: 7814
	private GClass1360 gclass1360_4;

	// Token: 0x04001E87 RID: 7815
	private GClass1360 gclass1360_5;

	// Token: 0x04001E88 RID: 7816
	private GClass1405 gclass1405_1;

	// Token: 0x04001E89 RID: 7817
	private GClass1405 gclass1405_2;

	// Token: 0x04001E8A RID: 7818
	private GClass1405 gclass1405_3;

	// Token: 0x04001E8B RID: 7819
	private GClass1405 gclass1405_4;

	// Token: 0x04001E8C RID: 7820
	private GClass587 gclass587_0 = new GClass587();

	// Token: 0x04001E8D RID: 7821
	private GClass586 gclass586_0 = new GClass586();

	// Token: 0x04001E8E RID: 7822
	private string[] string_0 = new string[]
	{
		"682286 Yuyoyuppe - Emerald Galaxy.osz",
		"682287 baker - For a Dead Girl+.osz",
		"682289 Hige Driver - I Wanna Feel Your Love (feat. shully).osz",
		"682290 Hige Driver - Miracle Sugite Yabai (feat. shully).osz",
		"682416 Hige Driver - Palette.osz",
		"682595 baker - Kimi ga Kimi ga -vocanico remix-.osz",
		"716211 yuki. - Spring Signal.osz",
		"716213 dark cat - BUBBLE TEA (feat. juu & cinders).osz",
		"716215 LukHash - CLONED.osz",
		"716219 IAHN - Snowdrop.osz",
		"716249 *namirin - Senaka Awase no Kuukyo (with Kakichoco).osz",
		"716390 sakuraburst - SHA.osz",
		"716441 Fractal Dreamers - Paradigm Shift.osz",
		"729808 Thaehan - Leprechaun.osz",
		"751771 Cranky - Hanaarashi.osz",
		"751772 Cranky - Ran.osz",
		"751773 Cranky - Feline, the White....osz",
		"751774 Function Phantom - Variable.osz",
		"751779 Rin - Daishibyo set 14 ~ Sado no Futatsuiwa.osz",
		"751782 Fractal Dreamers - Fata Morgana.osz",
		"751785 Cranky - Chandelier - King.osz",
		"751846 Fractal Dreamers - Celestial Horizon.osz",
		"751866 Rin - Moriya set 08 ReEdit ~ Youkai no Yama.osz",
		"751894 Fractal Dreamers - Blue Haven.osz",
		"751896 Cranky - Rave 2 Rave.osz",
		"751932 Cranky - La fuite des jours.osz",
		"751972 Cranky - CHASER.osz",
		"779173 Thaehan - Superpower.osz",
		"780932 VINXIS - A Centralized View.osz",
		"785572 S3RL - I'll See You Again (feat. Chi Chi).osz",
		"785650 yuki. feat. setsunan - Hello! World.osz",
		"785677 Dictate - Militant.osz",
		"785731 S3RL - Catchit (Radio Edit).osz",
		"785774 LukHash - GLITCH.osz",
		"786498 Trial & Error - Tokoyami no keiyaku KEGARETA-SHOUJO feat. GUMI.osz",
		"789374 Pulse - LP.osz",
		"789528 James Portland - Sky.osz",
		"789529 Lexurus - Gravity.osz",
		"789544 Andromedik - Invasion.osz",
		"789905 Gourski x Himmes - Silence.osz",
		"791667 cYsmix - Babaroque (Short Ver.).osz",
		"791798 cYsmix - Behind the Walls.osz",
		"791845 cYsmix - Little Knight.osz",
		"792241 cYsmix - Eden.osz",
		"792396 cYsmix - The Ballad of a Mindless Girl.osz",
		"795432 Phonetic - Journey.osz",
		"831322 DJ'TEKINA//SOMETHING - Hidamari no Uta.osz",
		"847764 Cranky - Crocus.osz",
		"847776 Culprate & Joe Ford - Gaucho.osz",
		"847812 J. Pachelbel - Canon (Cranky Remix).osz",
		"847900 Cranky - Time Alter.osz",
		"847930 LukHash - 8BIT FAIRY TALE.osz",
		"848003 Culprate - Aurora.osz",
		"848068 nanobii - popsicle beach.osz",
		"848090 Trial & Error - DAI*TAN SENSATION feat. Nanahira, Mii, Aitsuki Nakuru (Short Ver.).osz",
		"848259 Culprate & Skorpion - Jester.osz",
		"848976 Dictate - Treason.osz",
		"851543 Culprate - Florn.osz",
		"864748 Thaehan - Angry Birds Epic (Remix).osz",
		"873667 OISHII - ONIGIRI FREEWAY.osz",
		"876227 Culprate, Keota & Sophie Meiers - Mechanic Heartbeat.osz",
		"880487 cYsmix - Peer Gynt.osz",
		"883088 Wisp X - Somewhere I'd Rather Be.osz",
		"891333 HyuN - White Aura.osz",
		"891334 HyuN - Wild Card.osz",
		"891337 HyuN feat. LyuU - Cross Over.osz",
		"891338 HyuN & Ritoru - Apocalypse in Love.osz",
		"891339 HyuN feat. Ato - Asu wa Ame ga Yamukara.osz",
		"891345 HyuN - Infinity Heaven.osz",
		"891348 HyuN - Guitian.osz",
		"891356 HyuN - Legend of Genesis.osz",
		"891366 HyuN - Illusion of Inflict.osz",
		"891417 HyuN feat. Yu-A - My life is for you.osz",
		"891441 HyuN - You'Re aRleAdY dEAd.osz",
		"891632 HyuN feat. YURI - Disorder.osz",
		"891712 HyuN - Tokyo's Starlight.osz",
		"901091 *namirin - Ciel etoile.osz",
		"916990 *namirin - Koishiteiku Planet.osz",
		"929284 tieff - Sense of Nostalgia.osz",
		"933940 Ben Briggs - Yes (Maybe).osz",
		"934415 Ben Briggs - Fearless Living.osz",
		"934627 Ben Briggs - New Game Plus.osz",
		"934666 Ben Briggs - Wave Island.osz",
		"936126 siromaru + cranky - conflict.osz",
		"940377 onumi - ARROGANCE.osz",
		"940597 tieff - Take Your Swimsuit.osz",
		"941085 tieff - Our Story.osz",
		"949297 tieff - Sunflower.osz",
		"952380 Ben Briggs - Why Are We Yelling.osz",
		"954272 *namirin - Kanzen Shouri*Esper Girl.osz",
		"955866 KIRA & Heartbreaker - B.B.F (feat. Hatsune Miku & Kagamine Rin).osz",
		"961320 Kuba Oms - All In All.osz",
		"964553 The Flashbulb - You Take the World's Weight Away.osz",
		"965651 Fractal Dreamers - Ad Astra.osz",
		"966225 The Flashbulb - Passage D.osz",
		"966324 DJ'TEKINA//SOMETHING - Hidamari no Uta.osz",
		"972810 James Landino & Kabuki - Birdsong.osz",
		"972932 James Landino - Hide And Seek.osz",
		"977276 The Flashbulb - Mellann.osz",
		"981616 *namirin - Mizutamari Tobikoete (with Nanahira).osz",
		"985788 Loki - Wizard's Tower.osz",
		"996628 OISHII - ONIGIRI FREEWAY.osz",
		"996898 HyuN - White Aura.osz",
		"1003554 yuki. - Nadeshiko Sensation.osz",
		"1014936 Thaehan - Bwa !.osz",
		"1019827 UNDEAD CORPORATION - Sad Dream.osz",
		"1020213 Creo - Idolize.osz",
		"1021450 Thaehan - Chiptune & Baroque.osz",
		"1388993 Kuba Oms - My Love (Redside Remix) (feat. Hatsune Miku).osz"
	};

	// Token: 0x04001E8F RID: 7823
	private string[] string_1 = new string[]
	{
		"707824 Fractal Dreamers - Fortuna Redux.osz",
		"789553 Cranky - Ran.osz",
		"827822 Function Phantom - Neuronecia.osz",
		"847323 Nakanojojo - Bittersweet (feat. Kuishinboakachan a.k.a Kiato).osz",
		"847433 Trial & Error - Tokoyami no keiyaku KEGARETA-SHOUJO feat. GUMI.osz",
		"847576 dark cat - hot chocolate.osz",
		"847957 Wisp X - Final Moments.osz",
		"876282 VINXIS - Greetings.osz",
		"876648 Thaehan - Angry Birds Epic (Remix).osz",
		"877069 IAHN - Transform (Original Mix).osz",
		"877496 Thaehan - Leprechaun.osz",
		"877935 Thaehan - Overpowered.osz",
		"878344 yuki. - Be Your Light.osz",
		"918446 VINXIS - Facade.osz",
		"918903 LukHash - Ghosts.osz",
		"919251 *namirin - Hitokoto no Kyori.osz",
		"919704 S3RL - I Will Pick You Up (feat. Tamika).osz",
		"921535 SOOOO - Raven Haven.osz",
		"927206 *namirin - Kanzen Shouri*Esper Girl.osz",
		"927544 Camellia feat. Nanahira - Kansoku Eisei.osz",
		"930806 Nakanojojo - Pararara (feat. Amekoya).osz",
		"931741 Camellia - Quaoar.osz",
		"935699 Rin - Mythic set ~ Heart-Stirring Urban Legends.osz",
		"935732 Thaehan - Yuujou.osz",
		"941145 Function Phantom - Euclid.osz",
		"942334 Dictate - Cauldron.osz",
		"946540 nanobii - astral blast.osz",
		"948844 Rin - Kishinjou set 01 ~ Mist Lake.osz",
		"949122 Wisp X - Petal.osz",
		"951618 Rin - Kishinjou set 02 ~ Mermaid from the Uncharted Land.osz",
		"957412 Rin - Lunatic set 16 ~ The Space Shrine Maiden Returns Home.osz",
		"961335 Thaehan - Insert Coin.osz",
		"965178 The Flashbulb - DIDJ PVC.osz",
		"966087 The Flashbulb - Creep.osz",
		"966277 The Flashbulb - Amen Iraq.osz",
		"966407 LukHash - ROOM 12.osz",
		"966451 The Flashbulb - Six Acid Strings.osz",
		"972301 BilliumMoto - four veiled stars.osz",
		"973173 nanobii - popsicle beach.osz",
		"973954 BilliumMoto - Rocky Buinne (Short Ver.).osz",
		"975435 BilliumMoto - life flashes before weeb eyes.osz",
		"978759 L. V. Beethoven - Moonlight Sonata (Cranky Remix).osz",
		"982559 BilliumMoto - HDHR.osz",
		"984361 The Flashbulb - Ninedump.osz",
		"1023681 Inferi - The Ruin of Mankind.osz",
		"1034358 ALEPH - The Evil Spirit.osz",
		"1037567 ALEPH - Scintillations.osz"
	};

	// Token: 0x04001E90 RID: 7824
	private string[] string_2 = new string[]
	{
		"554256 Helblinde - When Time Sleeps.osz",
		"693123 yuki. - Nadeshiko Sensation.osz",
		"767009 OISHII - PIZZA PLAZA.osz",
		"767346 Thaehan - Bwa !.osz",
		"815162 VINXIS - Greetings.osz",
		"840964 cYsmix - Breeze.osz",
		"932657 Wisp X - Eventide.osz",
		"933700 onumi - CONFUSION PART ONE.osz",
		"933984 onumi - PERSONALITY.osz",
		"934785 onumi - FAKE.osz",
		"936545 onumi - REGRET PART ONE.osz",
		"943803 Fractal Dreamers - Everything for a Dream.osz",
		"943876 S3RL - I Will Pick You Up (feat. Tamika).osz",
		"955808 Trial & Error - Tokoyami no keiyaku KEGARETA-SHOUJO feat. GUMI (Short Ver.).osz",
		"957808 Fractal Dreamers - Module_410.osz",
		"957842 antiPLUR - One Life Left to Live.osz",
		"966240 Creo - Challenger.osz",
		"972302 VINXIS - A Centralized View.osz",
		"972887 HyuN - Illusion of Inflict.osz",
		"1008600 LukHash - WHEN AN ANGEL DIES.osz",
		"1032103 LukHash - H8 U.osz"
	};

	// Token: 0x04001E91 RID: 7825
	private string[] string_3 = new string[]
	{
		"943516 antiPLUR - Clockwork Spooks.osz",
		"946394 VINXIS - Three Times The Original Charm.osz",
		"966408 antiPLUR - One Life Left to Live.osz",
		"971561 antiPLUR - Runengon.osz",
		"983864 James Landino - Shiba Island.osz",
		"989512 BilliumMoto - 1xMISS.osz",
		"994104 James Landino - Reaction feat. Slyleaf.osz",
		"1003217 nekodex - circles!.osz",
		"1009907 James Landino & Kabuki - Birdsong.osz",
		"1015169 Thaehan - Insert Coin.osz"
	};

	// Token: 0x04001E92 RID: 7826
	private GClass1360 gclass1360_6;

	// Token: 0x04001E93 RID: 7827
	private GClass1360 gclass1360_7;

	// Token: 0x04001E94 RID: 7828
	private static GClass1303 gclass1303_0;

	// Token: 0x04001E95 RID: 7829
	private List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04001E96 RID: 7830
	private float float_0;

	// Token: 0x04001E97 RID: 7831
	private int int_1;

	// Token: 0x04001E98 RID: 7832
	private bool bool_1;

	// Token: 0x04001E99 RID: 7833
	private int int_2;

	// Token: 0x04001E9A RID: 7834
	private float float_1;

	// Token: 0x04001E9B RID: 7835
	private float float_2;

	// Token: 0x04001E9C RID: 7836
	internal static bool bool_2;

	// Token: 0x04001E9D RID: 7837
	private int int_3;

	// Token: 0x04001E9E RID: 7838
	private float float_3 = 0.5f;

	// Token: 0x04001E9F RID: 7839
	private float float_4 = 0.5f;

	// Token: 0x04001EA0 RID: 7840
	private GClass1380 gclass1380_0;

	// Token: 0x04001EA1 RID: 7841
	private static long long_0;

	// Token: 0x04001EA2 RID: 7842
	private GClass1367 gclass1367_1;

	// Token: 0x04001EA3 RID: 7843
	private GClass1367 gclass1367_2;

	// Token: 0x04001EA4 RID: 7844
	private float float_5 = (float)(GClass570.bool_0 ? -1 : 101);

	// Token: 0x04001EA5 RID: 7845
	private List<GClass1360> list_1 = new List<GClass1360>();

	// Token: 0x04001EA6 RID: 7846
	private GClass1360 gclass1360_8;

	// Token: 0x04001EA7 RID: 7847
	private GClass1360 gclass1360_9;

	// Token: 0x04001EA8 RID: 7848
	private GClass1360 gclass1360_10;

	// Token: 0x04001EA9 RID: 7849
	private float float_6;

	// Token: 0x04001EAA RID: 7850
	private float float_7;

	// Token: 0x04001EAB RID: 7851
	private GClass1531 gclass1531_0;

	// Token: 0x04001EAC RID: 7852
	private GClass1051 gclass1051_0;

	// Token: 0x04001EAD RID: 7853
	public static int int_4 = 2558;

	// Token: 0x04001EAE RID: 7854
	private GClass1360 gclass1360_11;

	// Token: 0x04001EAF RID: 7855
	private GClass1360 gclass1360_12;

	// Token: 0x04001EB0 RID: 7856
	private GClass1367 gclass1367_3;

	// Token: 0x04001EB1 RID: 7857
	private GClass1360 gclass1360_13;

	// Token: 0x04001EB2 RID: 7858
	private GClass1360 gclass1360_14;

	// Token: 0x04001EB3 RID: 7859
	private GClass1360 gclass1360_15;

	// Token: 0x04001EB4 RID: 7860
	private GClass1360 gclass1360_16;

	// Token: 0x04001EB5 RID: 7861
	private GClass1360 gclass1360_17;

	// Token: 0x04001EB6 RID: 7862
	private GClass1360 gclass1360_18;

	// Token: 0x04001EB7 RID: 7863
	private static GClass1552 gclass1552_0;

	// Token: 0x04001EB8 RID: 7864
	private static GClass1552 gclass1552_1;

	// Token: 0x02000554 RID: 1364
	public sealed class GClass746
	{
		// Token: 0x06002A06 RID: 10758 RVA: 0x000FB7C0 File Offset: 0x000F99C0
		internal void method_0()
		{
			this.gclass570_0.gclass1360_10.method_15(this.int_0, (GEnum264)0, 0);
			this.gclass570_0.gclass1360_9.method_15(this.int_0 * 2, (GEnum264)0, 0);
			this.gclass570_0.float_5 = 0f;
			GClass1519.bool_0 = true;
			GClass589.smethod_1(true);
			this.gclass570_0.method_22();
			GClass1187.gdelegate130_6 = (GDelegate130)Delegate.Combine(GClass1187.gdelegate130_6, new GDelegate130(this.gclass570_0.method_22));
			this.gclass570_0.method_21();
			GClass1187.gclass1279_0.method_22();
			this.gclass570_0.gclass1360_11.method_23(0.4f, 500, (GEnum264)0);
			this.gclass570_0.gclass1360_12.method_23(0.4f, 500, (GEnum264)0);
			this.gclass570_0.method_23();
			if (GClass584.gclass1360_0 != null)
			{
				GClass584.gclass1360_0.method_23(1f, 100, (GEnum264)0);
			}
			if (GClass1187.gclass1187_0.method_1() && GClass1340.smethod_0())
			{
				GClass1328.smethod_34(new GStruct84((float)(GClass1187.gclass1433_0.int_0 / 2), (float)(GClass1187.gclass1433_0.int_1 / 2 + (int)(60f * GClass1187.gclass1433_0.method_2()))));
			}
			GClass1328.bool_13 = true;
			GClass1187.gclass621_0.method_1(new GDelegate130(this.method_1), 800, false);
		}

		// Token: 0x06002A07 RID: 10759 RVA: 0x000204D3 File Offset: 0x0001E6D3
		internal void method_1()
		{
			if (GClass1187.genum113_1 == GEnum113.Menu)
			{
				this.gclass570_0.method_25();
			}
		}

		// Token: 0x04001EB9 RID: 7865
		public GClass570 gclass570_0;

		// Token: 0x04001EBA RID: 7866
		public int int_0;
	}

	// Token: 0x02000555 RID: 1365
	public sealed class GClass747
	{
		// Token: 0x06002A09 RID: 10761 RVA: 0x000FB928 File Offset: 0x000F9B28
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_15((!this.bool_0) ? 500 : 0, (GEnum264)0, 0);
			gclass1360_0.bool_1 = false;
			gclass1360_0.method_18(gclass1360_0.gstruct84_0 - new GStruct84(100f, 0f), 2000, (GEnum264)1);
		}

		// Token: 0x06002A0A RID: 10762 RVA: 0x000204E7 File Offset: 0x0001E6E7
		internal void method_1(GClass1360 gclass1360_0)
		{
			gclass1360_0.FadeIn((!this.bool_0) ? 500 : 0, (GEnum264)0, 0);
		}

		// Token: 0x04001EBB RID: 7867
		public bool bool_0;

		// Token: 0x04001EBC RID: 7868
		public GClass570 gclass570_0;
	}

	// Token: 0x02000556 RID: 1366
	public sealed class GClass748
	{
		// Token: 0x06002A0C RID: 10764 RVA: 0x00020501 File Offset: 0x0001E701
		internal double method_0(string string_0)
		{
			return this.gclass1543_0.method_2();
		}

		// Token: 0x04001EBD RID: 7869
		public GClass1543 gclass1543_0;
	}

	// Token: 0x02000557 RID: 1367
	[Serializable]
	public sealed class GClass749
	{
		// Token: 0x06002A0E RID: 10766 RVA: 0x0002050E File Offset: 0x0001E70E
		internal void method_0()
		{
			if (GClass1486.gclass1491_139)
			{
				GClass1519.smethod_23("welcome", 100, (!Class156.bool_0) ? ((GEnum199)1) : ((GEnum199)3), false);
			}
		}

		// Token: 0x06002A0F RID: 10767 RVA: 0x0001EEA7 File Offset: 0x0001D0A7
		internal bool method_1(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Fade;
		}

		// Token: 0x06002A10 RID: 10768 RVA: 0x0001EEA7 File Offset: 0x0001D0A7
		internal bool method_2(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Fade;
		}

		// Token: 0x06002A11 RID: 10769 RVA: 0x0001DD50 File Offset: 0x0001BF50
		internal bool method_3(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Movement;
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x00020535 File Offset: 0x0001E735
		internal bool method_4(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Rotation;
		}

		// Token: 0x06002A13 RID: 10771 RVA: 0x00020535 File Offset: 0x0001E735
		internal bool method_5(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Rotation;
		}

		// Token: 0x06002A14 RID: 10772 RVA: 0x00020540 File Offset: 0x0001E740
		internal void method_6(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_15(100, (GEnum264)0, 0);
			gclass1360_0.bool_0 = false;
		}

		// Token: 0x06002A15 RID: 10773 RVA: 0x00020553 File Offset: 0x0001E753
		internal void method_7(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_38(GStruct88.YellowGreen, 100, false, (GEnum264)0);
			gclass1360_0.method_24(1.1f, 500, (GEnum264)1);
		}

		// Token: 0x06002A16 RID: 10774 RVA: 0x00020577 File Offset: 0x0001E777
		internal bool method_8(GClass1360 gclass1360_0)
		{
			return gclass1360_0.IsHovered();
		}

		// Token: 0x06002A17 RID: 10775 RVA: 0x0002057F File Offset: 0x0001E77F
		internal void method_9(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_38(GStruct88.White, 100, false, (GEnum264)0);
			gclass1360_0.method_24(1f, 500, (GEnum264)1);
		}

		// Token: 0x06002A18 RID: 10776 RVA: 0x000205A3 File Offset: 0x0001E7A3
		internal void method_10(object sender, EventArgs e)
		{
			GClass1187.smethod_79(true);
		}

		// Token: 0x04001EBE RID: 7870
		public static readonly GClass570.GClass749 instance = new GClass570.GClass749();

		// Token: 0x04001EBF RID: 7871
		public static GDelegate130 voidDelegate;

		// Token: 0x04001EC0 RID: 7872
		public static GDelegate130 voidDelegate2;

		// Token: 0x04001EC1 RID: 7873
		public static EventHandler eventHandler;

		// Token: 0x04001EC2 RID: 7874
		public static GDelegate130 voidDelegate3;

		// Token: 0x04001EC3 RID: 7875
		public static Func<GClass1302, bool> cachedIsCurrentMenuImage;

		// Token: 0x04001EC4 RID: 7876
		public static GDelegate130 voidDelegate4;

		// Token: 0x04001EC5 RID: 7877
		public static Predicate<GClass1413> predicate;

		// Token: 0x04001EC6 RID: 7878
		public static Predicate<GClass1413> predicate2;

		// Token: 0x04001EC7 RID: 7879
		public static Predicate<GClass1413> predicate3;

		// Token: 0x04001EC8 RID: 7880
		public static Predicate<GClass1413> predicate4;

		// Token: 0x04001EC9 RID: 7881
		public static Predicate<GClass1413> predicate5;

		// Token: 0x04001ECA RID: 7882
		public static Predicate<GClass1413> predicate6;

		// Token: 0x04001ECB RID: 7883
		public static Action<GClass1360> action;

		// Token: 0x04001ECC RID: 7884
		public static Action<GClass1360> action2;

		// Token: 0x04001ECD RID: 7885
		public static Predicate<GClass1360> predicate7;

		// Token: 0x04001ECE RID: 7886
		public static Action<GClass1360> action3;

		// Token: 0x04001ECF RID: 7887
		public static EventHandler eventHandler2;
	}

	// Token: 0x02000558 RID: 1368
	public enum GEnum129
	{
		// Token: 0x04001ED1 RID: 7889
		Main,
		// Token: 0x04001ED2 RID: 7890
		Play
	}

	// Token: 0x02000559 RID: 1369
	public sealed class GClass750
	{
		// Token: 0x06002A1B RID: 10779 RVA: 0x000205B7 File Offset: 0x0001E7B7
		internal void method_0(object sender, EventArgs e)
		{
			if (GClass1187.gclass1187_0.method_1())
			{
				GClass1519.smethod_26(new string[]
				{
					"menu-" + this.string_0 + "-hover",
					"menuclick"
				});
			}
		}

		// Token: 0x04001ED3 RID: 7891
		public string string_0;
	}
}
