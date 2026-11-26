using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;

// Token: 0x02000A1E RID: 2590
public sealed class GClass1306
{
	// Token: 0x060047D8 RID: 18392 RVA: 0x001D4778 File Offset: 0x001D2978
	internal GClass1306(string string_5, GEnum184 genum184_0, string string_6)
	{
		string[] array = string_5.Split(new char[]
		{
			'|'
		});
		int num = 0;
		string[] array2 = array;
		int num2 = 0;
		num = 1;
		this.string_3 = array2[num2];
		string[] array3 = array;
		int num3 = 1;
		num = 2;
		this.string_0 = array3[num3];
		string[] array4 = array;
		int num4 = 2;
		num = 3;
		this.string_2 = array4[num4];
		string[] array5 = array;
		int num5 = 3;
		num = 4;
		this.string_1 = array5[num5];
		string[] array6 = array;
		int num6 = 4;
		num = 5;
		string a = array6[num6];
		if (!(a == "1"))
		{
			if (!(a == "2"))
			{
				if (!(a == "3"))
				{
					if (!(a == "4"))
					{
						this.genum215_0 = (GEnum215)2;
					}
					else
					{
						this.genum215_0 = (GEnum215)7;
					}
				}
				else
				{
					this.genum215_0 = (GEnum215)6;
				}
			}
			else
			{
				this.genum215_0 = (GEnum215)5;
			}
		}
		else
		{
			this.genum215_0 = (GEnum215)4;
		}
		float.TryParse(array[num++], NumberStyles.Any, GClass1187.numberFormatInfo_0, out this.float_0);
		try
		{
			this.dateTime_0 = Convert.ToDateTime(array[num++]);
		}
		catch
		{
			this.dateTime_0 = DateTime.Now;
		}
		this.int_0 = int.Parse(array[num++]);
		this.int_1 = int.Parse(array[num++]);
		this.bool_2 = (array[num++] == "1");
		this.bool_3 = (array[num++] == "1");
		this.int_4 = int.Parse(array[num++]);
		if (this.bool_2 && array[num].Length > 0)
		{
			this.int_3 = int.Parse(array[num++]);
		}
		num = 13;
		if (13 < array.Length)
		{
			this.string_4 = array[num++].Split(new char[]
			{
				','
			});
		}
		if (genum184_0 == GEnum184.Post)
		{
			this.int_2 = int.Parse(string_6);
		}
		this.bool_1 = (GClass1507.smethod_17(this.int_0) != null);
		GClass1309 gclass = GClass538.list_0.Find(new Predicate<GClass1309>(this.method_12));
		if (gclass != null)
		{
			this.bool_0 = true;
			this.gclass1309_0 = gclass;
			GClass1309 gclass2 = this.gclass1309_0;
			gclass2.gdelegate110_0 = (GDelegate110)Delegate.Combine(gclass2.gdelegate110_0, new GDelegate110(this.method_9));
			GClass1309 gclass3 = this.gclass1309_0;
			gclass3.gdelegate108_0 = (GDelegate108)Delegate.Combine(gclass3.gdelegate108_0, new GDelegate108(this.method_7));
			GClass1309 gclass4 = this.gclass1309_0;
			gclass4.gdelegate109_0 = (GDelegate109)Delegate.Combine(gclass4.gdelegate109_0, new GDelegate109(this.method_6));
		}
	}

	// Token: 0x060047D9 RID: 18393 RVA: 0x00032B87 File Offset: 0x00030D87
	internal GClass1306(string string_5) : this(string_5, GEnum184.Set, string.Empty)
	{
	}

	// Token: 0x060047DA RID: 18394 RVA: 0x00032B96 File Offset: 0x00030D96
	private static int smethod_0()
	{
		return GClass1187.gclass1433_0.method_0() - 120 - 30;
	}

	// Token: 0x060047DB RID: 18395 RVA: 0x001D4A00 File Offset: 0x001D2C00
	internal string method_0()
	{
		if (this.string_3.Contains(".osz2"))
		{
			return GClass605.smethod_1(string.Concat(new string[]
			{
				this.int_0.ToString(),
				" ",
				this.string_0,
				" - ",
				this.string_2,
				".osz2"
			}));
		}
		return GClass605.smethod_1(string.Concat(new string[]
		{
			this.int_0.ToString(),
			" ",
			this.string_0,
			" - ",
			this.string_2,
			".osz"
		}));
	}

	// Token: 0x060047DC RID: 18396 RVA: 0x00032BA8 File Offset: 0x00030DA8
	internal bool method_1()
	{
		if (this.gclass1309_0 == null && !string.IsNullOrEmpty(this.string_3))
		{
			this.bool_1 = false;
			this.Download(true);
			return this.gclass1309_0 != null;
		}
		return this.gclass1309_0 != null;
	}

	// Token: 0x060047DD RID: 18397 RVA: 0x00032BE0 File Offset: 0x00030DE0
	internal bool method_2()
	{
		return this.gclass1309_0 != null;
	}

	// Token: 0x060047DE RID: 18398 RVA: 0x00032BEB File Offset: 0x00030DEB
	public bool method_3()
	{
		return this.int_0 >= 709149;
	}

	// Token: 0x060047DF RID: 18399 RVA: 0x001D4AB8 File Offset: 0x001D2CB8
	internal static void smethod_1(GEnum184 genum184_0, string string_5, EventHandler eventHandler_1)
	{
		GClass1306.GClass1308 gclass = new GClass1306.GClass1308();
		gclass.genum184_0 = genum184_0;
		gclass.string_0 = string_5;
		gclass.eventHandler_0 = eventHandler_1;
		GInterface52 ginterface = GClass1290.smethod_0().FirstOrDefault(new Func<GInterface52, bool>(gclass.method_1));
		if (ginterface != null && !string.IsNullOrEmpty(gclass.string_0))
		{
			if (!GClass1187.bool_6)
			{
				GClass1233.smethod_1("Looking up beatmap...", 1000, (GEnum197)0);
			}
			gclass.Start(ginterface);
		}
	}

	// Token: 0x060047E0 RID: 18400 RVA: 0x001D4B28 File Offset: 0x001D2D28
	internal bool method_4(GStruct84 gstruct84_0, bool bool_5)
	{
		bool result;
		if (result = (this.list_0 == null))
		{
			this.list_0 = new List<GClass1360>();
			this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, gstruct84_0, 0.8f, true, this.bool_1 ? new GStruct88(134, 180, byte.MaxValue, 100) : new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 25), null);
			this.gclass1360_0.gstruct84_2 = new GStruct84((float)GClass1306.smethod_0(), 28f);
			this.gclass1360_0.float_2 = 1.6f;
			if (!this.bool_1)
			{
				this.gclass1360_0.method_34(new EventHandler(this.method_13));
				this.gclass1360_0.method_36(new EventHandler(this.method_14));
			}
			this.gclass1360_0.bool_1 = true;
			this.gclass1360_0.bool_2 = true;
			this.gclass1360_0.method_2(new EventHandler(this.method_15));
			this.gclass1360_3 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, gstruct84_0, 0.801f, true, new GStruct88(163, 236, 85, 200), null);
			this.gclass1360_3.gstruct84_2 = new GStruct84(0f, 28f);
			this.gclass1360_3.float_2 = 1.6f;
			this.list_0.Add(this.gclass1360_3);
			this.gclass1371_0 = new GClass1371(GClass1290.smethod_1(this.ginterface52_0, (GInterface52 ginterface52_1) => ginterface52_1.GetThumbnailUrl(this.int_0)), Path.Combine(GClass527.smethod_3(), "Data", "bt", this.int_0.ToString() + ".jpg"), 500, gstruct84_0, 0.8f);
			this.gclass1371_0.int_11 = 80;
			this.gclass1371_0.int_12 = 60;
			this.gclass1371_0.float_2 = 0.65f;
			this.list_0.Add(this.gclass1371_0);
			this.gclass1371_0.method_55(new GDelegate130(this.method_16));
			this.list_0.Add(this.gclass1360_0);
			string str;
			switch (this.genum215_0)
			{
			case (GEnum215)4:
				str = "ranked";
				break;
			case (GEnum215)5:
			case (GEnum215)6:
				str = "approved";
				break;
			case (GEnum215)7:
				str = "loved";
				break;
			default:
				str = "question";
				break;
			}
			this.gclass1360_4 = new GClass1360(GClass1422.smethod_1("selection-" + str, (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_0 + new GStruct84((float)(GClass1306.smethod_0() - 12), 19f), 0.9f, true, GStruct88.TransparentWhite, null);
			this.gclass1360_4.float_2 = 0.8f;
			this.list_0.Add(this.gclass1360_4);
			this.gclass1367_0 = new GClass1367((this.string_0.Length > 0) ? (this.string_0 + " - " + this.string_2) : this.string_2, 12f, gstruct84_0 + new GStruct84(32f, 0f), 0.9f, true, GStruct88.White);
			this.gclass1367_0.method_53(true);
			this.list_0.Add(this.gclass1367_0);
			this.gclass1367_1 = new GClass1367(this.string_1, 12f, gstruct84_0 + new GStruct84((float)GClass1306.smethod_0(), 0f), 0.9f, true, GStruct88.White);
			this.gclass1367_1.genum275_0 = GEnum275.TopRight;
			this.gclass1367_1.method_53(true);
			this.list_0.Add(this.gclass1367_1);
			this.gclass1367_2 = new GClass1367((bool_5 ? "Ranked: " : "Last Updated: ") + this.dateTime_0.ToString(), 10f, gstruct84_0 + new GStruct84(32f, 11f), 0.9f, true, GStruct88.White);
			this.list_0.Add(this.gclass1367_2);
			if (this.string_4 != null && this.string_4.Length != 0)
			{
				int num = GClass1306.smethod_0() - 60;
				string text = "mode-taiko-small";
				foreach (string text2 in this.string_4.Reverse<string>())
				{
					int num2 = text2.LastIndexOf('@');
					if (num2 > 0 && num2 < text2.Length - 1)
					{
						string a = text2.Substring(num2 + 1);
						text = ((a == "1") ? "mode-taiko-small" : ((a == "2") ? "mode-fruits-small" : ((!(a == "3")) ? "mode-osu-small" : "mode-mania-small")));
					}
					GClass1360 gclass = new GClass1360(GClass1422.smethod_1(text, (GEnum199)1, null), (GEnum196)6, GEnum275.CentreLeft, (GEnum263)0, gstruct84_0 + new GStruct84((float)num, 19f), 0.81f, true, GStruct88.White, null);
					gclass.bool_1 = true;
					gclass.string_0 = ((num2 >= 0) ? text2.Remove(num2) : text2);
					gclass.float_2 = 0.78f;
					gclass.gclass1413_1 = new GClass1413(GStruct88.White, GStruct88.Orange, 0, 200);
					gclass.method_2(new EventHandler(this.method_17));
					this.list_0.Add(gclass);
					num -= 20;
					if (num < GClass1306.smethod_0() - 70 - 240)
					{
						break;
					}
				}
			}
			if (this.genum215_0 == (GEnum215)4 || this.genum215_0 == (GEnum215)5 || this.genum215_0 == (GEnum215)7)
			{
				this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("levelbar", (GEnum199)1, null), gstruct84_0 + new GStruct84(0f, 23f), 0.84f, true, GStruct88.Black);
				this.gclass1360_1.method_44(true);
				this.gclass1360_1.int_3 = 180;
				this.list_0.Add(this.gclass1360_1);
				GStruct88 gstruct88_ = (this.float_0 > 9f) ? new GStruct88(250, 83, 38, byte.MaxValue) : ((this.float_0 > 8f) ? new GStruct88(250, 218, 38, byte.MaxValue) : ((this.float_0 <= 7f) ? new GStruct88(178, 207, 222, byte.MaxValue) : new GStruct88(38, 123, 250, byte.MaxValue)));
				this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("levelbar", (GEnum199)1, null), gstruct84_0 + new GStruct84(0f, 23f), 0.85f, true, gstruct88_);
				this.gclass1360_2.int_3 = (int)(180f * ((this.float_0 - 4f) / 6f));
				this.gclass1360_2.method_44(true);
				this.list_0.Add(this.gclass1360_2);
				this.gclass1360_2.list_0.Add(new GClass1413(GEnum201.VectorScale, new GStruct84(0f, 1f), new GStruct84(1f, 1f), GClass1187.int_2, GClass1187.int_2 + (int)(this.float_0 * 100f), (GEnum264)1));
			}
			using (List<GClass1360>.Enumerator enumerator2 = this.list_0.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					GClass1360 gclass2 = enumerator2.Current;
					gclass2.method_14(300);
				}
				return result;
			}
		}
		GStruct84 gstruct84_ = this.list_0[1].gstruct84_0;
		foreach (GClass1360 gclass3 in this.list_0)
		{
			GStruct84 gstruct84_2 = gstruct84_0 + (gclass3.gstruct84_0 - gstruct84_);
			gclass3.method_18(gstruct84_2, GClass1306.smethod_0(), (GEnum264)1);
		}
		return result;
	}

	// Token: 0x060047E1 RID: 18401 RVA: 0x001D5384 File Offset: 0x001D3584
	internal void Download(bool bool_5)
	{
		if (GClass1187.bool_6 && this.bool_2)
		{
			bool_5 = true;
		}
		GClass1479.smethod_4("Downloading " + this.string_2, GEnum206.Runtime, (GEnum245)1);
		if (this.gclass1309_0 != null)
		{
			this.gclass1309_0.method_11(true);
			return;
		}
		if (string.IsNullOrEmpty(this.string_3))
		{
			GClass1233.smethod_1("Can't download this file (please report this)", 2000, (GEnum197)0);
			return;
		}
		if (this.bool_1)
		{
			GClass539 gclass = new GClass539("You already have a copy of this beatmap!  Are you sure you want to download it again?", true);
			gclass.method_6("Yes, redownload this map!", GStruct88.YellowGreen, delegate(object sender, EventArgs e)
			{
				this.bool_1 = false;
				this.Download(false);
				this.bool_1 = true;
			}, true, false, true);
			gclass.method_6("No, forget it.", GStruct88.OrangeRed, new EventHandler(GClass1306.GClass1307.directBeatmapSetCallbacks.method_0), true, false, true);
			GClass1187.smethod_10(gclass);
			return;
		}
		if ((this.gclass1309_0 = GClass538.smethod_2(this, bool_5)) != null)
		{
			GClass1309 gclass2 = this.gclass1309_0;
			gclass2.gdelegate110_0 = (GDelegate110)Delegate.Combine(gclass2.gdelegate110_0, new GDelegate110(this.method_9));
			GClass1309 gclass3 = this.gclass1309_0;
			gclass3.gdelegate108_0 = (GDelegate108)Delegate.Combine(gclass3.gdelegate108_0, new GDelegate108(this.method_7));
			GClass1309 gclass4 = this.gclass1309_0;
			gclass4.gdelegate109_0 = (GDelegate109)Delegate.Combine(gclass4.gdelegate109_0, new GDelegate109(this.method_6));
			this.bool_0 = true;
			if (this.list_0 != null)
			{
				this.gclass1360_0.method_38(GStruct88.YellowGreen, GClass1306.smethod_0(), false, (GEnum264)0);
				GClass1187.gclass621_0.method_1(new GDelegate130(this.method_18), GClass1306.smethod_0(), false);
				GClass1367 gclass5 = this.gclass1367_0;
				gclass5.SetText(gclass5.GetText() + " [Downloading]");
			}
		}
	}

	// Token: 0x060047E2 RID: 18402 RVA: 0x001D5534 File Offset: 0x001D3734
	private void method_5()
	{
		if (this.list_0 != null)
		{
			this.gclass1360_0.method_38(this.bool_1 ? new GStruct88(134, 180, byte.MaxValue, 100) : new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 25), GClass1306.smethod_0(), false, (GEnum264)0);
			GClass1357 gclass = this.gclass1360_3;
			GClass1306.smethod_0();
			gclass.gstruct84_2 = new GStruct84(0f, 28f);
			this.gclass1367_0.SetText(this.gclass1367_0.GetText().Replace(" [Downloading]", string.Empty));
		}
		this.bool_0 = false;
		this.gclass1309_0 = null;
	}

	// Token: 0x060047E3 RID: 18403 RVA: 0x001D55E8 File Offset: 0x001D37E8
	private void method_6(double double_0)
	{
		Action<double> action = this.action_0;
		if (action != null)
		{
			action(double_0);
		}
		float num = (float)double_0;
		if (this.list_0 != null)
		{
			this.gclass1360_3.gstruct84_2 = new GStruct84(num * (float)GClass1306.smethod_0(), 28f);
		}
	}

	// Token: 0x060047E4 RID: 18404 RVA: 0x001D5630 File Offset: 0x001D3830
	private void method_7(bool bool_5)
	{
		Action<bool> action = this.action_1;
		if (action != null)
		{
			action(bool_5);
		}
		if (bool_5)
		{
			GClass1233.smethod_4("Finished downloading " + this.string_2, GStruct88.White, 3000, null);
			if (this.eventHandler_0 != null)
			{
				this.eventHandler_0(this, null);
				return;
			}
		}
		else
		{
			this.method_5();
		}
	}

	// Token: 0x060047E5 RID: 18405 RVA: 0x001D5690 File Offset: 0x001D3890
	internal void method_8(EventHandler eventHandler_1)
	{
		EventHandler eventHandler = this.eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_1);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x060047E6 RID: 18406 RVA: 0x00032BFD File Offset: 0x00030DFD
	private void method_9()
	{
		if (GClass1187.genum113_1 != GEnum113.Play)
		{
			GClass1233.smethod_1("Downloading " + this.string_2, 1000, (GEnum197)0);
		}
	}

	// Token: 0x060047E7 RID: 18407 RVA: 0x00032C22 File Offset: 0x00030E22
	internal void method_10()
	{
		if (this.list_0 != null)
		{
			this.list_0.ForEach(new Action<GClass1360>(GClass1306.GClass1307.directBeatmapSetCallbacks.method_1));
			this.gclass1371_0.Dispose();
		}
	}

	// Token: 0x060047E8 RID: 18408 RVA: 0x00032C52 File Offset: 0x00030E52
	internal void method_11()
	{
		if (this.list_0 != null)
		{
			this.gclass1371_0.Dispose();
			this.list_0.ForEach(delegate(GClass1360 gclass1360_0)
			{
				gclass1360_0.method_15(1000, (GEnum264)0, 0);
			});
		}
	}

	// Token: 0x060047E9 RID: 18409 RVA: 0x00032C91 File Offset: 0x00030E91
	private bool method_12(GClass1309 gclass1309_1)
	{
		return gclass1309_1.method_2() == this.string_3;
	}

	// Token: 0x060047EA RID: 18410 RVA: 0x001D56C8 File Offset: 0x001D38C8
	private void method_13(object sender, EventArgs e)
	{
		this.gclass1360_0.method_38(GClass1607.smethod_7(this.gclass1360_0.gstruct88_0, 50), 100, false, (GEnum264)0);
		GClass1519.smethod_19(null, "click-short", 1f, false);
	}

	// Token: 0x060047EB RID: 18411 RVA: 0x00032CA4 File Offset: 0x00030EA4
	private void method_14(object sender, EventArgs e)
	{
		if (!this.bool_0)
		{
			this.gclass1360_0.method_38(GClass1607.smethod_7(this.gclass1360_0.gstruct88_0, 25), 100, false, (GEnum264)0);
		}
	}

	// Token: 0x060047EC RID: 18412 RVA: 0x001D5710 File Offset: 0x001D3910
	private void method_15(object sender, EventArgs e)
	{
		GClass1519.smethod_19(null, "click-short-confirm", 1f, false);
		if (GClass538.gclass1306_0 == this)
		{
			this.Download(false);
			return;
		}
		GClass538.smethod_7(this);
	}

	// Token: 0x060047ED RID: 18413 RVA: 0x00032CD0 File Offset: 0x00030ED0
	private void method_16()
	{
		this.gclass1371_0.method_14(400);
	}

	// Token: 0x060047EE RID: 18414 RVA: 0x00032CE3 File Offset: 0x00030EE3
	private void method_17(object sender, EventArgs e)
	{
		this.gclass1360_0.method_0(true);
	}

	// Token: 0x060047EF RID: 18415 RVA: 0x00032CF2 File Offset: 0x00030EF2
	private void method_18()
	{
		this.gclass1360_0.method_38(GClass1607.smethod_7(this.gclass1360_0.gstruct88_0, 25), 800, false, (GEnum264)0);
	}

	// Token: 0x040034DE RID: 13534
	internal readonly string string_0;

	// Token: 0x040034DF RID: 13535
	internal readonly string string_1;

	// Token: 0x040034E0 RID: 13536
	private readonly DateTime dateTime_0;

	// Token: 0x040034E1 RID: 13537
	private readonly float float_0;

	// Token: 0x040034E2 RID: 13538
	internal readonly int int_0;

	// Token: 0x040034E3 RID: 13539
	private readonly GEnum215 genum215_0;

	// Token: 0x040034E4 RID: 13540
	internal readonly int int_1;

	// Token: 0x040034E5 RID: 13541
	internal readonly int int_2;

	// Token: 0x040034E6 RID: 13542
	internal readonly string string_2;

	// Token: 0x040034E7 RID: 13543
	private GClass1360 gclass1360_0;

	// Token: 0x040034E8 RID: 13544
	private bool bool_0;

	// Token: 0x040034E9 RID: 13545
	internal bool bool_1;

	// Token: 0x040034EA RID: 13546
	internal string string_3;

	// Token: 0x040034EB RID: 13547
	internal bool bool_2;

	// Token: 0x040034EC RID: 13548
	private GClass1367 gclass1367_0;

	// Token: 0x040034ED RID: 13549
	private GClass1367 gclass1367_1;

	// Token: 0x040034EE RID: 13550
	private GClass1367 gclass1367_2;

	// Token: 0x040034EF RID: 13551
	private GClass1360 gclass1360_1;

	// Token: 0x040034F0 RID: 13552
	private GClass1360 gclass1360_2;

	// Token: 0x040034F1 RID: 13553
	private GClass1309 gclass1309_0;

	// Token: 0x040034F2 RID: 13554
	private GClass1360 gclass1360_3;

	// Token: 0x040034F3 RID: 13555
	private GClass1371 gclass1371_0;

	// Token: 0x040034F4 RID: 13556
	internal List<GClass1360> list_0;

	// Token: 0x040034F5 RID: 13557
	private GClass1360 gclass1360_4;

	// Token: 0x040034F6 RID: 13558
	internal int int_3;

	// Token: 0x040034F7 RID: 13559
	internal int int_4;

	// Token: 0x040034F8 RID: 13560
	private bool bool_3;

	// Token: 0x040034F9 RID: 13561
	internal int int_5;

	// Token: 0x040034FA RID: 13562
	internal string[] string_4;

	// Token: 0x040034FB RID: 13563
	public bool bool_4;

	// Token: 0x040034FC RID: 13564
	private EventHandler eventHandler_0;

	// Token: 0x040034FD RID: 13565
	internal Action<double> action_0;

	// Token: 0x040034FE RID: 13566
	internal Action<bool> action_1;

	// Token: 0x040034FF RID: 13567
	internal GInterface52 ginterface52_0 = GClass1290.Current;

	// Token: 0x02000A1F RID: 2591
	[Serializable]
	public sealed class GClass1307
	{
		// Token: 0x060047F2 RID: 18418 RVA: 0x00006E54 File Offset: 0x00005054
		internal void method_0(object sender, EventArgs e)
		{
		}

		// Token: 0x060047F3 RID: 18419 RVA: 0x00032D3E File Offset: 0x00030F3E
		internal void method_1(GClass1360 gclass1360_0)
		{
			gclass1360_0.bool_1 = false;
			gclass1360_0.method_15(300, (GEnum264)0, 0);
			gclass1360_0.method_21(new GStruct84(50f, 0f), 300, (GEnum264)0);
			gclass1360_0.bool_0 = false;
		}

		// Token: 0x04003500 RID: 13568
		public static readonly GClass1306.GClass1307 directBeatmapSetCallbacks = new GClass1306.GClass1307();

		// Token: 0x04003501 RID: 13569
		public static EventHandler eventHandler;

		// Token: 0x04003502 RID: 13570
		public static Action<GClass1360> action;

		// Token: 0x04003503 RID: 13571
		public static Action<GClass1360> action2;
	}

	// Token: 0x02000A20 RID: 2592
	public sealed class GClass1308
	{
		// Token: 0x060047F6 RID: 18422 RVA: 0x00032D82 File Offset: 0x00030F82
		internal char method_0()
		{
			return this.genum184_0.ToString().ToLower()[0];
		}

		// Token: 0x060047F7 RID: 18423 RVA: 0x00032DA0 File Offset: 0x00030FA0
		internal bool method_1(GInterface52 ginterface52_1)
		{
			return ginterface52_1.SupportsLookup(this.method_0());
		}

		// Token: 0x060047F8 RID: 18424 RVA: 0x001D574C File Offset: 0x001D394C
		internal void Start(GInterface52 ginterface52_1)
		{
			this.ginterface52_0 = ginterface52_1;
			this.gclass1298_0 = new GClass1298(this.ginterface52_0.GetLookupUrl(this.method_0(), this.string_0), Array.Empty<object>());
			this.gclass1298_0.method_8(new GClass1298.GDelegate105(this.method_2));
			this.gclass1298_0.Start();
		}

		// Token: 0x060047F9 RID: 18425 RVA: 0x001D57AC File Offset: 0x001D39AC
		internal void method_2(GClass1298 gclass1298_1, Exception exception_0)
		{
			string text = string.Empty;
			try
			{
				text = ((exception_0 == null) ? (this.ginterface52_0.ToDirectSet(this.gclass1298_0.method_11() ?? string.Empty) ?? string.Empty).Trim() : string.Empty);
			}
			catch (Exception)
			{
			}
			if (text.Length == 0)
			{
				GInterface52 ginterface = GClass1290.Next(this.ginterface52_0, new Func<GInterface52, bool>(this.method_1));
				if (ginterface != null)
				{
					this.Start(ginterface);
					return;
				}
			}
			GClass1306 gclass = null;
			if (text.Length > 0)
			{
				try
				{
					gclass = new GClass1306(text, this.genum184_0, this.string_0);
				}
				catch (Exception)
				{
				}
			}
			if (gclass != null)
			{
				gclass.ginterface52_0 = this.ginterface52_0;
				if (this.genum184_0 == GEnum184.Beatmap)
				{
					try
					{
						gclass.int_5 = int.Parse(this.string_0);
					}
					catch
					{
					}
				}
				this.eventHandler_0(gclass, null);
				return;
			}
			this.eventHandler_0(null, null);
		}

		// Token: 0x04003504 RID: 13572
		public GClass1298 gclass1298_0;

		// Token: 0x04003505 RID: 13573
		public GEnum184 genum184_0;

		// Token: 0x04003506 RID: 13574
		public string string_0;

		// Token: 0x04003507 RID: 13575
		public EventHandler eventHandler_0;

		// Token: 0x04003508 RID: 13576
		public GInterface52 ginterface52_0;
	}
}
