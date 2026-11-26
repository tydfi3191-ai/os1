using System;
using System.Collections.Generic;

// Token: 0x02000902 RID: 2306
public sealed class GClass538 : GClass531
{
	// Token: 0x060041B4 RID: 16820 RVA: 0x0002F0ED File Offset: 0x0002D2ED
	public GClass538(GClass1186 gclass1186_1) : base(gclass1186_1)
	{
	}

	// Token: 0x060041B5 RID: 16821 RVA: 0x001A7C54 File Offset: 0x001A5E54
	public override void Initialize()
	{
		this.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)8, GEnum275.TopLeft, (GEnum263)0, new GStruct84(2f, 50f), 0.68f, true, new GStruct88(0, 0, 0, 180), null);
		this.gclass1360_0.float_2 = 1.6f;
		this.gclass1360_0.gstruct84_2 = new GStruct84(120f, 270f);
		this.gclass1405_0.method_11(this.gclass1360_0);
		GClass1367 gclass = new GClass1367("osu!direct", 14f, new GStruct84(2f, 50f), 1f, true, GStruct88.YellowGreen);
		gclass.genum196_0 = (GEnum196)8;
		gclass.method_53(true);
		GClass1367 gclass1357_ = gclass;
		this.gclass1405_0.method_11(gclass1357_);
		GClass1367 gclass2 = new GClass1367("panel", 12f, new GStruct84(-38f, 58f), 1f, true, GStruct88.White);
		gclass2.genum196_0 = (GEnum196)8;
		gclass2.method_53(true);
		this.gclass1405_0.method_11(gclass2);
		this.gclass1405_0.bool_1 = false;
		base.Initialize();
	}

	// Token: 0x060041B6 RID: 16822 RVA: 0x0002F129 File Offset: 0x0002D329
	internal void method_0()
	{
		this.method_1(false);
	}

	// Token: 0x060041B7 RID: 16823 RVA: 0x001A7D6C File Offset: 0x001A5F6C
	internal void method_1(bool bool_6)
	{
		this.int_0 = GClass1187.int_2;
		if (bool_6)
		{
			this.int_0 += 2000;
		}
		if (!this.bool_5)
		{
			GClass1519.smethod_23("select-expand", 100, (GEnum199)3, false);
			this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(this.method_7));
			this.bool_5 = true;
		}
	}

	// Token: 0x060041B8 RID: 16824 RVA: 0x001A7DD4 File Offset: 0x001A5FD4
	internal void method_2()
	{
		GClass538.GClass1246 gclass = new GClass538.GClass1246();
		if (!this.bool_5)
		{
			return;
		}
		if (this.bool_4)
		{
			gclass.int_0 = 400;
		}
		else
		{
			gclass.int_0 = 0;
			this.gclass1405_0.list_2.ForEach(delegate(GClass1357 gclass1357_0)
			{
				gclass1357_0.method_12();
			});
		}
		if (this.int_0 + 800 <= GClass1187.int_2)
		{
			this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(gclass.Move));
			if (!this.bool_4)
			{
				this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(GClass538.GClass1243.directOverlayCallbacks.method_0));
			}
			this.bool_5 = false;
			this.bool_4 = true;
		}
	}

	// Token: 0x060041B9 RID: 16825 RVA: 0x001A7EA0 File Offset: 0x001A60A0
	internal void method_3()
	{
		if (!GClass1187.bool_6 && !GClass567.bool_7 && (!this.bool_3 || !(this.gclass1360_0.gstruct84_1 == this.gclass1360_0.gstruct84_0)))
		{
			float num = (float)((GClass1187.genum113_1 == GEnum113.OnlineSelection) ? (GClass1187.gclass1433_0.method_1() - 70) : 250);
			this.gclass1360_0.gstruct84_2.Y = num + 20f;
			this.gclass1405_0.bool_15 = (GClass538.gclass1306_0 != null);
			this.gclass1405_0.method_21();
			this.gclass560_0.method_18(new GStruct182((float)((int)Math.Ceiling((double)(this.gclass1360_0.method_26().X + 1f))), 70f, 120f, (float)((int)num)));
			this.gclass560_0.gclass1405_0.bool_15 = (this.bool_5 && !this.gclass1405_0.bool_15);
			this.gclass560_0.gclass1405_0.float_0 = (GClass538.gclass1306_0 == null);
			this.gclass560_0.method_20();
		}
	}

	// Token: 0x060041BA RID: 16826 RVA: 0x001A7FC8 File Offset: 0x001A61C8
	public override void Update()
	{
		this.gclass560_0.Update();
		if (GClass538.gclass1531_0 != null)
		{
			if (GClass538.gclass1531_0.IsPlaying() && !this.method_4())
			{
				GClass538.gclass1531_0.SetVolume(GClass1519.smethod_39() / 100f);
				if (!GClass1519.smethod_9())
				{
					GClass538.bool_0 = true;
					GClass1519.smethod_106();
				}
			}
			else
			{
				GClass538.smethod_1();
			}
		}
		if (GClass538.queue_0.Count > 0)
		{
			this.method_5(GClass538.queue_0.Dequeue());
		}
		if (GClass1187.genum113_1 == GEnum113.Play && !GClass567.bool_6 && !GClass1328.smethod_0())
		{
			GClass538.smethod_0();
		}
		if (GClass538.list_0.Count <= 0 && GClass538.gclass1306_0 == null)
		{
			if (GClass1187.genum113_1 == GEnum113.OnlineSelection)
			{
				this.bool_4 = false;
			}
		}
		else
		{
			this.bool_4 = true;
		}
		this.bool_2 = (GClass1187.genum113_1 == GEnum113.OnlineSelection || GClass538.gclass1306_0 != null);
		this.bool_3 = (GClass538.list_0.Count == 0 && !this.bool_2);
		if (!this.bool_3 && (this.bool_2 || (!GClass567.bool_7 && (this.gclass1360_0.gstruct182_0.method_7(GClass1340.smethod_16()) || GClass1340.smethod_20().X > (float)GClass1187.gclass1433_0.int_0))))
		{
			this.method_0();
		}
		else
		{
			this.method_2();
		}
		if (GClass538.bool_1)
		{
			int num = 0;
			int num2 = GClass538.list_0.FindAll(new Predicate<GClass1309>(GClass538.GClass1243.directOverlayCallbacks.method_1)).Count;
			GClass538.bool_1 = false;
			int i = 0;
			while (i < GClass538.list_0.Count)
			{
				GClass1309 gclass = GClass538.list_0[i];
				if (gclass.genum185_0 == (GEnum185)0 && num2 < 2)
				{
					gclass.Start();
					num2++;
					goto IL_2C5;
				}
				if (gclass.genum185_0 != (GEnum185)3)
				{
					goto IL_2C5;
				}
				if (gclass.list_0 != null)
				{
					foreach (GClass1360 gclass2 in gclass.list_0)
					{
						if (!this.bool_5 && (!GClass567.bool_7 || GClass1486.gclass1491_95.method_0()))
						{
							this.gclass560_0.gclass1405_0.Remove(gclass2);
							GClass1187.gclass1405_2.method_11(gclass2);
							gclass2.genum196_0 = (GEnum196)8;
							gclass2.gstruct84_1 = new GStruct84(2f, gclass2.gstruct84_1.Y + 50f + 20f);
							gclass2.method_15(2500, (GEnum264)0, 0);
							gclass2.method_18(new GStruct84(120f, gclass2.gstruct84_1.Y), 800, (GEnum264)1);
						}
						else
						{
							gclass2.method_15(300, (GEnum264)0, 0);
						}
						gclass2.bool_0 = false;
					}
				}
				GClass538.list_0.RemoveAt(i--);
				GClass538.bool_1 = true;
				IL_2FB:
				i++;
				continue;
				IL_2C5:
				if (gclass.method_6(new GStruct84(0f, (float)num)))
				{
					this.gclass560_0.gclass1405_0.method_13<GClass1360>(gclass.list_0);
					this.method_1(true);
				}
				num += 20;
				goto IL_2FB;
			}
			this.gclass560_0.method_16(new GStruct84(120f, (float)(num + 40)));
		}
		base.Update();
	}

	// Token: 0x060041BB RID: 16827 RVA: 0x0002F132 File Offset: 0x0002D332
	private bool method_4()
	{
		return GClass1328.smethod_0() && GClass1187.genum113_1 == GEnum113.Play;
	}

	// Token: 0x060041BC RID: 16828 RVA: 0x001A8314 File Offset: 0x001A6514
	private void method_5(GClass1306 gclass1306_1)
	{
		GClass538.GClass1245 setSelection = new GClass538.GClass1245();
		setSelection.gclass538_0 = this;
		setSelection.gclass1306_0 = gclass1306_1;
		if (GClass538.gclass1306_0 != null)
		{
			GClass538.smethod_0();
		}
		if ((GClass1187.bool_7 || (GClass1486.gclass1491_3 && setSelection.gclass1306_0.bool_4)) && !setSelection.gclass1306_0.bool_1 && !setSelection.gclass1306_0.method_2())
		{
			setSelection.gclass1306_0.Download(GClass1486.gclass1491_4);
			return;
		}
		if (GClass1187.bool_6)
		{
			return;
		}
		this.gclass1360_0.method_39(GStruct88.Gray, 500);
		if (GClass538.list_1 != null)
		{
			GClass538.list_1.ForEach(delegate(GClass1360 gclass1360_0)
			{
				gclass1360_0.method_15(100, (GEnum264)0, 0);
				gclass1360_0.bool_0 = false;
			});
		}
		if (this.gclass1298_0 != null)
		{
			this.gclass1298_0.method_17();
		}
		if (this.gclass1298_1 != null)
		{
			this.gclass1298_1.method_17();
		}
		GClass538.gclass1306_0 = setSelection.gclass1306_0;
		GClass538.list_1 = new List<GClass1360>();
		GClass1367 gclass = new GClass1367(setSelection.gclass1306_0.string_0, 12f, new GStruct84(this.gclass1360_0.gstruct84_1.X, 74f), 1f, true, GStruct88.Orchid);
		gclass.genum196_0 = (GEnum196)8;
		gclass.method_53(true);
		GClass538.list_1.Add(gclass);
		gclass = new GClass1367(setSelection.gclass1306_0.string_2, 12f, new GStruct84(this.gclass1360_0.gstruct84_1.X, 86f), 1f, true, GStruct88.White);
		gclass.genum196_0 = (GEnum196)8;
		gclass.method_53(true);
		GClass538.list_1.Add(gclass);
		gclass = new GClass1367("by " + setSelection.gclass1306_0.string_1, 12f, new GStruct84(this.gclass1360_0.gstruct84_1.X, 98f), 1f, true, GStruct88.White);
		gclass.genum196_0 = (GEnum196)8;
		GClass538.list_1.Add(gclass);
		this.gclass1360_1 = new GClass1360(null, (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(this.gclass1360_0.gstruct84_1.X - 60f, 160f), 1f, true, GStruct88.TransparentWhite, null);
		this.gclass1360_1.bool_6 = true;
		this.gclass1360_1.float_2 = 0.7f;
		float num = 162f;
		this.gclass1298_0 = new GClass1298(GClass1290.smethod_1(setSelection.gclass1306_0.ginterface52_0, (GInterface52 ginterface52_0) => ginterface52_0.GetCoverUrl(setSelection.gclass1306_0.int_0)), Array.Empty<object>());
		this.gclass1298_0.method_8(delegate(GClass1298 gclass1298_0, Exception exception_0)
		{
			GClass538.GClass1244 thumbnailApplication = new GClass538.GClass1244();
			thumbnailApplication.gclass1245_0 = setSelection;
			thumbnailApplication.byte_0 = GClass1294.smethod_0(gclass1298_0.method_12(), 160, 120);
			if (exception_0 == null && thumbnailApplication.byte_0.Length != 0)
			{
				GClass1187.gclass621_0.Schedule(delegate()
				{
					thumbnailApplication.gclass1245_0.gclass538_0.gclass1360_1.SetTexture(GClass1380.smethod_6(thumbnailApplication.byte_0));
					GClass651.smethod_23(thumbnailApplication.gclass1245_0.gclass538_0.gclass1360_1.GetTexture());
					thumbnailApplication.gclass1245_0.gclass538_0.method_6();
				}, false);
			}
		});
		this.gclass1298_0.Start();
		if (!this.method_4())
		{
			this.gclass1298_1 = new GClass1298(GClass1290.smethod_1(setSelection.gclass1306_0.ginterface52_0, (GInterface52 ginterface52_0) => ginterface52_0.GetPreviewUrl(setSelection.gclass1306_0.int_0)), Array.Empty<object>());
			this.gclass1298_1.method_8(delegate(GClass1298 gclass1298_0, Exception exception_0)
			{
				GClass538.GClass1250 gclass3 = new GClass538.GClass1250();
				gclass3.gclass1245_0 = setSelection;
				gclass3.byte_0 = gclass1298_0.method_12();
				if (exception_0 == null && gclass3.byte_0.Length != 0)
				{
					GClass1187.gclass621_0.Schedule(new GDelegate130(gclass3.Play), false);
				}
			});
			this.gclass1298_1.Start();
		}
		bool flag = GClass1507.smethod_17(setSelection.gclass1306_0.int_0) != null;
		float num2 = (!flag || setSelection.gclass1306_0.method_2() || !setSelection.gclass1306_0.bool_2) ? ((flag || (!setSelection.gclass1306_0.method_2() && setSelection.gclass1306_0.bool_2)) ? 20f : 25f) : 16.25f;
		GClass1349 gclass2;
		if (flag)
		{
			gclass2 = new GClass1349("Go to map", new GStruct84(this.gclass1360_0.gstruct84_1.X, 50f + num), new GStruct84(120f, num2), 0.92f, GStruct88.SkyBlue, new EventHandler(setSelection.method_0), false, true, null, true);
			GClass538.list_1.AddRange(gclass2.list_0);
			num += num2 + 2f;
		}
		gclass2 = new GClass1349(setSelection.gclass1306_0.method_2() ? "Cancel DL" : "Download", new GStruct84(this.gclass1360_0.gstruct84_1.X, 50f + num), new GStruct84(120f, num2), 0.92f, GStruct88.Bisque, new EventHandler(setSelection.method_1), false, true, null, true);
		GClass538.list_1.AddRange(gclass2.list_0);
		num += num2 + 2f;
		if (!setSelection.gclass1306_0.method_2() && setSelection.gclass1306_0.bool_2)
		{
			gclass2 = new GClass1349("DL NoVideo", new GStruct84(this.gclass1360_0.gstruct84_1.X, 50f + num), new GStruct84(120f, num2), 0.92f, GStruct88.BlueViolet, new EventHandler(setSelection.method_2), false, true, null, true);
			GClass538.list_1.AddRange(gclass2.list_0);
			num += num2 + 2f;
		}
		gclass2 = new GClass1349("Cancel", new GStruct84(this.gclass1360_0.gstruct84_1.X, 50f + num), new GStruct84(120f, num2), 0.92f, GStruct88.Gray, new EventHandler(GClass538.GClass1243.directOverlayCallbacks.method_2), false, true, null, true);
		GClass538.list_1.AddRange(gclass2.list_0);
		num += num2 + 2f;
		if (setSelection.gclass1306_0.int_2 > 0)
		{
			gclass2 = new GClass1349("View Post", new GStruct84(this.gclass1360_0.gstruct84_1.X, 50f + num), new GStruct84(120f, num2), 0.92f, GStruct88.YellowGreen, new EventHandler(setSelection.method_3), false, true, null, true);
			GClass538.list_1.AddRange(gclass2.list_0);
		}
		else
		{
			gclass2 = new GClass1349("View Thread", new GStruct84(this.gclass1360_0.gstruct84_1.X, 50f + num), new GStruct84(120f, num2), 0.92f, GStruct88.YellowGreen, new EventHandler(setSelection.method_4), false, true, null, true);
			GClass538.list_1.AddRange(gclass2.list_0);
		}
		num += num2 + 2f;
		gclass2 = new GClass1349("View Listing", new GStruct84(this.gclass1360_0.gstruct84_1.X, 50f + num), new GStruct84(120f, num2), 0.92f, GStruct88.OrangeRed, new EventHandler(setSelection.method_5), false, true, null, true);
		GClass538.list_1.AddRange(gclass2.list_0);
		GClass538.list_1.ForEach(new Action<GClass1360>(GClass538.GClass1243.directOverlayCallbacks.method_3));
		GClass538.list_1.Add(this.gclass1360_1);
		this.gclass1405_0.method_13<GClass1360>(GClass538.list_1);
	}

	// Token: 0x060041BD RID: 16829 RVA: 0x001A8ABC File Offset: 0x001A6CBC
	private void method_6()
	{
		if (this.gclass1360_1.GetTexture() != null)
		{
			if (this.method_4() || GClass538.gclass1531_0 != null)
			{
				this.gclass1360_1.method_23(1f, 400, (GEnum264)1);
				this.gclass1360_1.method_24(1.2f, 600, (GEnum264)25);
				return;
			}
			this.gclass1360_1.method_23(0.6f, 5000, (GEnum264)1);
			this.gclass1360_1.method_24(1.2f, 20000, (GEnum264)1);
		}
	}

	// Token: 0x060041BE RID: 16830 RVA: 0x001A8B44 File Offset: 0x001A6D44
	private static void smethod_0()
	{
		GClass538.smethod_1();
		if (GClass538.list_1 != null)
		{
			GClass538.list_1.ForEach(delegate(GClass1360 gclass1360_0)
			{
				gclass1360_0.method_15(100, (GEnum264)0, 0);
				gclass1360_0.bool_0 = false;
			});
		}
		GClass538.gclass1306_0 = null;
		GClass538.bool_0 = false;
	}

	// Token: 0x060041BF RID: 16831 RVA: 0x0002F145 File Offset: 0x0002D345
	private static void smethod_1()
	{
		if (GClass538.gclass1531_0 != null)
		{
			GClass538.gclass1531_0.Dispose();
			GClass538.gclass1531_0 = null;
			if (GClass538.bool_0 && GClass1187.genum113_1 != GEnum113.OnlineSelection && GClass1187.genum113_1 != GEnum113.Play)
			{
				GClass1519.bool_0 = true;
				GClass1519.smethod_106();
			}
		}
	}

	// Token: 0x060041C0 RID: 16832 RVA: 0x001A8B94 File Offset: 0x001A6D94
	public static GClass1309 smethod_2(GClass1306 gclass1306_1, bool bool_6)
	{
		GClass538.GClass1249 downloadQueueRequest = new GClass538.GClass1249();
		downloadQueueRequest.gclass1306_0 = gclass1306_1;
		if (GClass538.list_0.Find((GClass1309 gclass1309_0) => gclass1309_0.gclass1306_0.int_0 == downloadQueueRequest.gclass1306_0.int_0) != null)
		{
			GClass1233.smethod_1("This beatmap is already being downloaded!", 2000, (GEnum197)0);
			return null;
		}
		GClass1187.gclass621_0.Schedule(delegate()
		{
			if (GClass538.gclass1306_0 == downloadQueueRequest.gclass1306_0)
			{
				GClass538.smethod_0();
			}
		}, false);
		GClass1309 gclass = new GClass1309(downloadQueueRequest.gclass1306_0, bool_6);
		GClass538.smethod_3(gclass);
		return gclass;
	}

	// Token: 0x060041C1 RID: 16833 RVA: 0x0002F182 File Offset: 0x0002D382
	public static bool smethod_3(GClass1309 gclass1309_0)
	{
		if (GClass538.list_0.Contains(gclass1309_0))
		{
			return false;
		}
		GClass538.list_0.Add(gclass1309_0);
		GClass538.bool_1 = true;
		return true;
	}

	// Token: 0x060041C2 RID: 16834 RVA: 0x001A8C18 File Offset: 0x001A6E18
	public static void smethod_4(GEnum184 genum184_0, int int_1, EventHandler eventHandler_1, EventHandler eventHandler_2, bool bool_6)
	{
		GClass538.GClass1247 gclass = new GClass538.GClass1247();
		gclass.eventHandler_0 = eventHandler_2;
		gclass.genum184_0 = genum184_0;
		gclass.int_0 = int_1;
		gclass.bool_0 = bool_6;
		gclass.eventHandler_1 = eventHandler_1;
		if (GClass1290.smethod_3(gclass.genum184_0.ToString().ToLower()[0]))
		{
			GClass1306.smethod_1(gclass.genum184_0, gclass.int_0.ToString(), new EventHandler(gclass.method_0));
			return;
		}
		GClass538.smethod_6(gclass.genum184_0, gclass.int_0);
	}

	// Token: 0x060041C3 RID: 16835 RVA: 0x001A8CA8 File Offset: 0x001A6EA8
	public static void smethod_5(string string_0, EventHandler eventHandler_1, EventHandler eventHandler_2)
	{
		GClass538.GClass1248 gclass = new GClass538.GClass1248();
		gclass.eventHandler_0 = eventHandler_2;
		gclass.eventHandler_1 = eventHandler_1;
		if (GClass1290.smethod_3('c'))
		{
			GClass1306.smethod_1(GEnum184.Checksum, string_0, new EventHandler(gclass.method_0));
			return;
		}
		if (gclass.eventHandler_0 != null)
		{
			gclass.eventHandler_0(null, null);
		}
	}

	// Token: 0x060041C4 RID: 16836 RVA: 0x001A8CFC File Offset: 0x001A6EFC
	private static void smethod_6(GEnum184 genum184_0, int int_1)
	{
		switch (genum184_0)
		{
		case GEnum184.Set:
			GClass1187.smethod_52(string.Format(GClass1285.smethod_6(), int_1));
			return;
		case GEnum184.Beatmap:
			GClass1187.smethod_52(string.Format(GClass1285.smethod_5(), int_1));
			return;
		case GEnum184.Topic:
			GClass1187.smethod_52(string.Format(GClass1285.smethod_2(), int_1));
			return;
		case GEnum184.Post:
			GClass1187.smethod_52(string.Format(GClass1285.smethod_4(), int_1));
			return;
		default:
			return;
		}
	}

	// Token: 0x060041C5 RID: 16837 RVA: 0x0002F1A5 File Offset: 0x0002D3A5
	internal static void smethod_7(GClass1306 gclass1306_1)
	{
		if (!GClass538.queue_0.Contains(gclass1306_1) && GClass538.gclass1306_0 != gclass1306_1)
		{
			GClass538.queue_0.Enqueue(gclass1306_1);
		}
	}

	// Token: 0x060041C6 RID: 16838 RVA: 0x0002F1C7 File Offset: 0x0002D3C7
	private void method_7(GClass1357 gclass1357_0)
	{
		gclass1357_0.method_19(gclass1357_0.gstruct84_1.X + (120f - this.gclass1360_0.gstruct84_1.X), 400, (GEnum264)1);
	}

	// Token: 0x04002FF6 RID: 12278
	private static readonly Queue<GClass1306> queue_0 = new Queue<GClass1306>();

	// Token: 0x04002FF7 RID: 12279
	internal static List<GClass1309> list_0 = new List<GClass1309>();

	// Token: 0x04002FF8 RID: 12280
	internal static GClass1306 gclass1306_0;

	// Token: 0x04002FF9 RID: 12281
	private static List<GClass1360> list_1;

	// Token: 0x04002FFA RID: 12282
	internal static bool bool_0;

	// Token: 0x04002FFB RID: 12283
	internal static bool bool_1;

	// Token: 0x04002FFC RID: 12284
	private readonly GClass560 gclass560_0 = new GClass560(new GStruct83(120, 70, 120, 250), GStruct84.Zero, true, 0f, GEnum192.Default);

	// Token: 0x04002FFD RID: 12285
	private readonly GClass1405 gclass1405_0 = new GClass1405(true);

	// Token: 0x04002FFE RID: 12286
	private bool bool_2;

	// Token: 0x04002FFF RID: 12287
	private GClass1360 gclass1360_0;

	// Token: 0x04003000 RID: 12288
	private int int_0;

	// Token: 0x04003001 RID: 12289
	private bool bool_3;

	// Token: 0x04003002 RID: 12290
	private bool bool_4;

	// Token: 0x04003003 RID: 12291
	internal bool bool_5;

	// Token: 0x04003004 RID: 12292
	private static GClass1531 gclass1531_0;

	// Token: 0x04003005 RID: 12293
	private GClass1298 gclass1298_0;

	// Token: 0x04003006 RID: 12294
	private GClass1298 gclass1298_1;

	// Token: 0x04003007 RID: 12295
	private GClass1360 gclass1360_1;

	// Token: 0x02000903 RID: 2307
	[Serializable]
	public sealed class GClass1243
	{
		// Token: 0x060041C8 RID: 16840 RVA: 0x0002F20D File Offset: 0x0002D40D
		internal void method_0(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_13();
		}

		// Token: 0x060041C9 RID: 16841 RVA: 0x0002F215 File Offset: 0x0002D415
		internal bool method_1(GClass1309 gclass1309_0)
		{
			return gclass1309_0.genum185_0 > (GEnum185)0;
		}

		// Token: 0x060041CA RID: 16842 RVA: 0x0002F220 File Offset: 0x0002D420
		internal void method_2(object sender, EventArgs e)
		{
			GClass538.smethod_0();
		}

		// Token: 0x060041CB RID: 16843 RVA: 0x0002F227 File Offset: 0x0002D427
		internal void method_3(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_14(100);
		}

		// Token: 0x04003008 RID: 12296
		public static readonly GClass538.GClass1243 directOverlayCallbacks = new GClass538.GClass1243();

		// Token: 0x04003009 RID: 12297
		public static Action<GClass1357> action;

		// Token: 0x0400300A RID: 12298
		public static Action<GClass1357> action2;

		// Token: 0x0400300B RID: 12299
		public static Predicate<GClass1309> predicate;

		// Token: 0x0400300C RID: 12300
		public static Action<GClass1360> action3;

		// Token: 0x0400300D RID: 12301
		public static EventHandler eventHandler;

		// Token: 0x0400300E RID: 12302
		public static Action<GClass1360> action4;

		// Token: 0x0400300F RID: 12303
		public static Action<GClass1360> action5;
	}

	// Token: 0x02000904 RID: 2308
	public sealed class GClass1244
	{
		// Token: 0x060041CE RID: 16846 RVA: 0x001A8D78 File Offset: 0x001A6F78
		internal void Apply()
		{
			this.gclass1245_0.gclass538_0.gclass1360_1.SetTexture(GClass1380.smethod_6(this.byte_0));
			GClass651.smethod_23(this.gclass1245_0.gclass538_0.gclass1360_1.GetTexture());
			this.gclass1245_0.gclass538_0.method_6();
		}

		// Token: 0x04003010 RID: 12304
		public byte[] byte_0;

		// Token: 0x04003011 RID: 12305
		public GClass538.GClass1245 gclass1245_0;
	}

	// Token: 0x02000905 RID: 2309
	public sealed class GClass1245
	{
		// Token: 0x060041D0 RID: 16848 RVA: 0x001A8DD0 File Offset: 0x001A6FD0
		internal void method_0(object sender, EventArgs e)
		{
			if (GClass567.gclass567_0 == null)
			{
				GClass1507.SetCurrentBeatmap((this.gclass1306_0.int_5 > 0) ? GClass1507.smethod_16(this.gclass1306_0.int_5) : GClass1507.smethod_17(this.gclass1306_0.int_0));
				GClass1187.SetMode(GEnum113.SelectPlay, true);
				GClass538.smethod_0();
			}
		}

		// Token: 0x060041D1 RID: 16849 RVA: 0x0002F23E File Offset: 0x0002D43E
		internal void method_1(object sender, EventArgs e)
		{
			this.gclass1306_0.Download(false);
			GClass538.smethod_0();
		}

		// Token: 0x060041D2 RID: 16850 RVA: 0x0002F251 File Offset: 0x0002D451
		internal void method_2(object sender, EventArgs e)
		{
			this.gclass1306_0.Download(true);
			GClass538.smethod_0();
		}

		// Token: 0x060041D3 RID: 16851 RVA: 0x0002F264 File Offset: 0x0002D464
		internal void method_3(object sender, EventArgs e)
		{
			GClass1187.smethod_52(string.Format(GClass1285.smethod_4(), this.gclass1306_0.int_2));
		}

		// Token: 0x060041D4 RID: 16852 RVA: 0x0002F285 File Offset: 0x0002D485
		internal void method_4(object sender, EventArgs e)
		{
			this.method_6(true);
		}

		// Token: 0x060041D5 RID: 16853 RVA: 0x0002F28E File Offset: 0x0002D48E
		internal void method_5(object sender, EventArgs e)
		{
			this.method_6(false);
		}

		// Token: 0x060041D6 RID: 16854 RVA: 0x0002F297 File Offset: 0x0002D497
		private void method_6(bool bool_0)
		{
			if (!GClass516.smethod_21(this.gclass1306_0.int_0, this.gclass1306_0.int_5, bool_0))
			{
				GClass1233.smethod_4("This beatmap's page could not be opened.", GStruct88.OrangeRed, 4000, null);
			}
		}

		// Token: 0x04003012 RID: 12306
		public GClass538 gclass538_0;

		// Token: 0x04003013 RID: 12307
		public GClass1306 gclass1306_0;
	}

	// Token: 0x02000906 RID: 2310
	public sealed class GClass1246
	{
		// Token: 0x060041D8 RID: 16856 RVA: 0x0002F2CC File Offset: 0x0002D4CC
		internal void Move(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_18(new GStruct84(gclass1357_0.gstruct84_0.X, gclass1357_0.gstruct84_0.Y), this.int_0, (GEnum264)1);
		}

		// Token: 0x04003014 RID: 12308
		public int int_0;
	}

	// Token: 0x02000907 RID: 2311
	public sealed class GClass1247
	{
		// Token: 0x060041DA RID: 16858 RVA: 0x001A8E28 File Offset: 0x001A7028
		internal void method_0(object sender, EventArgs e)
		{
			GClass1306 gclass = sender as GClass1306;
			if (gclass != null)
			{
				gclass.bool_4 = this.bool_0;
				GClass538.smethod_7(gclass);
				gclass.method_8(this.eventHandler_1);
				return;
			}
			if (this.eventHandler_0 == null)
			{
				GClass538.smethod_6(this.genum184_0, this.int_0);
				return;
			}
			this.eventHandler_0(null, null);
		}

		// Token: 0x04003015 RID: 12309
		public EventHandler eventHandler_0;

		// Token: 0x04003016 RID: 12310
		public GEnum184 genum184_0;

		// Token: 0x04003017 RID: 12311
		public int int_0;

		// Token: 0x04003018 RID: 12312
		public bool bool_0;

		// Token: 0x04003019 RID: 12313
		public EventHandler eventHandler_1;
	}

	// Token: 0x02000908 RID: 2312
	public sealed class GClass1248
	{
		// Token: 0x060041DC RID: 16860 RVA: 0x001A8E88 File Offset: 0x001A7088
		internal void method_0(object sender, EventArgs e)
		{
			GClass1306 gclass = sender as GClass1306;
			if (gclass == null)
			{
				if (this.eventHandler_0 != null)
				{
					this.eventHandler_0(null, null);
					return;
				}
			}
			else
			{
				GClass538.smethod_7(gclass);
				gclass.method_8(this.eventHandler_1);
			}
		}

		// Token: 0x0400301A RID: 12314
		public EventHandler eventHandler_0;

		// Token: 0x0400301B RID: 12315
		public EventHandler eventHandler_1;
	}

	// Token: 0x02000909 RID: 2313
	public sealed class GClass1249
	{
		// Token: 0x0400301C RID: 12316
		public GClass1306 gclass1306_0;
	}

	// Token: 0x0200090A RID: 2314
	public sealed class GClass1250
	{
		// Token: 0x060041DF RID: 16863 RVA: 0x001A8EC8 File Offset: 0x001A70C8
		internal void Play()
		{
			if (GClass538.gclass1306_0 != this.gclass1245_0.gclass1306_0)
			{
				return;
			}
			GClass538.bool_0 = (GClass1519.genum277_0 == (GEnum277)1);
			try
			{
				GClass538.gclass1531_0 = GClass1519.smethod_95(this.byte_0, false);
				if (GClass538.bool_0 && GClass1187.genum113_1 != GEnum113.OnlineSelection && GClass1187.genum113_1 != GEnum113.Play)
				{
					GClass1519.bool_0 = false;
					GClass1519.smethod_106();
				}
				GClass538.gclass1531_0.Play(true);
			}
			catch (GException25)
			{
			}
			this.gclass1245_0.gclass538_0.method_6();
		}

		// Token: 0x0400301D RID: 12317
		public byte[] byte_0;

		// Token: 0x0400301E RID: 12318
		public GClass538.GClass1245 gclass1245_0;
	}
}
