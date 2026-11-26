using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

// Token: 0x020004EE RID: 1262
[Attribute2]
public sealed class GClass577 : GClass562
{
	// Token: 0x0600269E RID: 9886 RVA: 0x000DEAEC File Offset: 0x000DCCEC
	public GClass577(GClass567 gclass567_1) : base(GClass1187.gclass1187_0)
	{
		this.gclass567_0 = gclass567_1;
	}

	// Token: 0x0600269F RID: 9887 RVA: 0x0001E369 File Offset: 0x0001C569
	private bool method_0()
	{
		return GClass1507.smethod_4().int_2 > 0 && GClass1187.smethod_6();
	}

	// Token: 0x060026A0 RID: 9888 RVA: 0x000DEB4C File Offset: 0x000DCD4C
	public override void Initialize()
	{
		this.gclass1405_0 = new GClass1405(true);
		this.gclass1405_0.bool_1 = false;
		if (GClass1328.smethod_0())
		{
			this.method_9();
			this.method_7();
			if (!GClass1328.bool_16)
			{
				this.gclass1405_1 = new GClass1405(true);
				this.gclass1405_1.bool_1 = false;
				this.gclass710_0 = new GClass710(this.gclass567_0, this.gclass1405_1);
			}
			if (this.method_0())
			{
				this.method_1();
			}
			base.Initialize();
		}
	}

	// Token: 0x060026A1 RID: 9889 RVA: 0x000DEBD0 File Offset: 0x000DCDD0
	private void method_1()
	{
		if (GClass1187.smethod_6())
		{
			this.gclass1360_3 = new GClass1360(GClass1422.smethod_1("commentbox", (GEnum199)1, null), (GEnum196)8, GEnum275.TopRight, (GEnum263)0, new GStruct84(70f, this.gclass1360_1.gstruct84_1.Y - 24f), 0.95f, true, GStruct88.TransparentWhite, "play");
			this.gclass1360_3.int_2 = 52;
			this.list_0.Add(this.gclass1360_3);
			this.gclass1405_0.method_11(this.gclass1360_3);
			this.gclass1360_4 = new GClass1360(GClass1422.smethod_1("commentbox", (GEnum199)1, null), (GEnum196)8, GEnum275.TopRight, (GEnum263)0, new GStruct84(70f, this.gclass1360_1.gstruct84_1.Y - 24f), 0.95f, true, GStruct88.TransparentWhite, "play");
			this.gclass1360_4.int_2 = 1;
			this.gclass1360_4.int_5 = 52;
			this.gclass1360_4.gstruct84_2 = new GStruct84(1f, 0f);
			GClass1360 gclass = this.gclass1360_4;
			gclass.gstruct84_1.Y = gclass.gstruct84_1.Y + 32.5f;
			this.list_0.Add(this.gclass1360_4);
			this.gclass1405_0.method_11(this.gclass1360_4);
			this.gclass1360_5 = new GClass1360(GClass1422.smethod_1("commentbox", (GEnum199)1, null), (GEnum196)8, GEnum275.TopRight, (GEnum263)0, new GStruct84(70f, this.gclass1360_1.gstruct84_1.Y - 24f + 32.5f), 0.95f, true, GStruct88.TransparentWhite, "play");
			this.gclass1360_5.int_2 = 49;
			this.gclass1360_5.int_5 = 53;
			this.list_0.Add(this.gclass1360_5);
			this.gclass1405_0.method_11(this.gclass1360_5);
			float num = (float)this.gclass1360_3.int_3 * 0.625f;
			this.gclass1414_0 = new GClass1414("Click to add a comment at the current time!", 12f, new GStruct84(this.gclass1360_3.method_26().X - num + 6f, this.gclass1360_3.gstruct84_1.Y + 17f + 6f), num - 24f, 1f, false);
			this.gclass1414_0.method_14(new GStruct88(51, 197, 234, 150));
			this.gclass1414_0.gclass1367_0.float_3 = 0f;
			this.gclass1414_0.gclass1367_0.int_8 = 0;
			this.gclass1414_0.method_4(new GClass1414.GDelegate118(this.method_11));
			this.gclass1414_0.bool_5 = false;
			this.gclass1414_0.method_2(new GClass1414.GDelegate118(this.method_12));
			this.gclass1414_0.int_0 = 80;
			this.gclass1414_0.method_3(new GClass1414.GDelegate118(this.method_2));
			this.list_0.AddRange(this.gclass1414_0.list_0);
			this.gclass1405_0.method_13<GClass1360>(this.gclass1414_0.list_0);
			this.gclass1352_0 = new GClass1352("Difficulty", 0.7f, new GStruct84(this.gclass1360_3.method_26().X - 250f, this.gclass1360_3.method_26().Y + 5f), 1f, false, 0f);
			this.gclass1405_0.method_13<GClass1360>(this.gclass1352_0.list_0);
			this.gclass1352_0.method_8(new GDelegate127(this.method_4));
			this.gclass1352_0.Hide(true);
			this.gclass1352_0.method_5("Comment on this particular difficulty");
			this.list_0.AddRange(this.gclass1352_0.list_0);
			this.gclass1405_0.method_13<GClass1360>(this.gclass1352_0.list_0);
			this.gclass1352_1 = new GClass1352("Song", 0.7f, new GStruct84(this.gclass1360_3.method_26().X - 170f, this.gclass1360_3.method_26().Y + 5f), 1f, false, 0f);
			this.gclass1405_0.method_13<GClass1360>(this.gclass1352_1.list_0);
			this.gclass1352_1.method_8(new GDelegate127(this.method_4));
			this.gclass1352_1.method_5("Comment on this collection of beatmaps or the song");
			this.gclass1352_1.Hide(true);
			this.list_0.AddRange(this.gclass1352_1.list_0);
			this.gclass1405_0.method_13<GClass1360>(this.gclass1352_1.list_0);
			this.gclass1352_2 = new GClass1352("Player", 0.7f, new GStruct84(this.gclass1360_3.method_26().X - 90f, this.gclass1360_3.method_26().Y + 5f), 1f, false, 0f);
			this.gclass1405_0.method_13<GClass1360>(this.gclass1352_2.list_0);
			this.gclass1352_2.method_5("Comment on the current replay (the specific person playing)");
			this.gclass1352_2.method_8(new GDelegate127(this.method_4));
			this.gclass1352_2.Hide(true);
			if (GClass1328.gclass934_0.bool_0)
			{
				this.list_0.AddRange(this.gclass1352_2.list_0);
				this.gclass1405_0.method_13<GClass1360>(this.gclass1352_2.list_0);
			}
			this.gstruct84_0 = new GStruct84(this.gclass1360_5.method_26().X - 250f, this.gclass1360_5.method_26().Y + 5f);
			this.gclass1352_3 = new GClass1352("Show Comments", 0.7f, this.gstruct84_0, 1f, GClass1486.gclass1491_99, 0f);
			this.gclass1405_0.method_13<GClass1360>(this.gclass1352_3.list_0);
			this.gclass1352_3.method_8(new GDelegate127(this.method_6));
			this.gclass1352_3.Hide(true);
			this.list_0.AddRange(this.gclass1352_3.list_0);
			this.gclass1405_0.method_13<GClass1360>(this.gclass1352_3.list_0);
			this.gclass1360_6 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, this.gstruct84_0 + new GStruct84(124f, 1f), 0.96f, true, GStruct88.TransparentWhite, null);
			this.gclass1360_6.float_3 = 0f;
			this.gclass1360_6.gstruct84_2 = new GStruct84(20f, 20f);
			this.gclass1360_6.bool_1 = true;
			this.gclass1360_6.method_2(new EventHandler(this.method_19));
			if (Class156.bool_0)
			{
				this.list_0.Add(this.gclass1360_6);
				this.gclass1405_0.method_11(this.gclass1360_6);
				GClass1367 gclass2 = new GClass1367("Colour", 10.5f, this.gstruct84_0 + new GStruct84(94f, 2f), 0.96f, true, GStruct88.TransparentWhite);
				this.list_0.Add(gclass2);
				this.gclass1405_0.method_11(gclass2);
			}
			if (GClass1486.gclass1491_99)
			{
				this.method_5();
			}
		}
	}

	// Token: 0x060026A2 RID: 9890 RVA: 0x0001E37F File Offset: 0x0001C57F
	private void method_2(GClass1414 gclass1414_1, bool bool_2)
	{
		this.method_3();
	}

	// Token: 0x060026A3 RID: 9891 RVA: 0x000DF31C File Offset: 0x000DD51C
	private void method_3()
	{
		float num = this.gclass1414_0.gclass1367_0.GetTextSize().Y - 13.6f;
		this.gclass1360_4.gstruct84_2.Y = num * 1.6f;
		this.gclass1360_5.gstruct84_1.Y = this.gclass1360_5.gstruct84_0.Y + num;
	}

	// Token: 0x060026A4 RID: 9892 RVA: 0x000DF380 File Offset: 0x000DD580
	private void method_4(object object_0, bool bool_2)
	{
		if (object_0 == this.gclass1352_2)
		{
			if (!GClass1328.gclass934_0.bool_0)
			{
				GClass1233.smethod_4("This replay is not stored online.  You can't comment on local replays.", GStruct88.Red, 4000, null);
			}
			else
			{
				this.genum126_0 = GEnum126.Replay;
			}
		}
		else if (object_0 == this.gclass1352_1)
		{
			this.genum126_0 = GEnum126.Song;
		}
		else if (object_0 == this.gclass1352_0)
		{
			this.genum126_0 = GEnum126.Map;
		}
		this.gclass1352_2.method_6(this.genum126_0 == GEnum126.Replay);
		this.gclass1352_1.method_6(this.genum126_0 == GEnum126.Song);
		this.gclass1352_0.method_6(this.genum126_0 == GEnum126.Map);
	}

	// Token: 0x060026A5 RID: 9893 RVA: 0x000DF420 File Offset: 0x000DD620
	private void method_5()
	{
		if (!this.bool_1)
		{
			this.bool_1 = true;
			GClass1298 gclass = new GClass1298(GClass526.string_2 + "/web/osu-comment.php", Array.Empty<object>());
			gclass.method_20("u", GClass1486.gclass1494_23);
			gclass.method_20("p", GClass1486.gclass1276_0.method_0(GEnum180.Hashed).ToString());
			gclass.method_20("b", GClass1507.smethod_4().int_2.ToString());
			gclass.method_20("s", GClass1507.smethod_4().int_3.ToString());
			gclass.method_20("r", GClass1328.gclass934_0.long_0.ToString(GClass1187.numberFormatInfo_0));
			string string_ = "m";
			int genum149_ = (int)GClass1328.gclass934_0.genum149_0;
			gclass.method_20(string_, genum149_.ToString(GClass1187.numberFormatInfo_0));
			gclass.method_20("a", "get");
			gclass.method_8(new GClass1298.GDelegate105(this.method_13));
			gclass.Start();
		}
	}

	// Token: 0x060026A6 RID: 9894 RVA: 0x000DF528 File Offset: 0x000DD728
	private void method_6(object object_0, bool bool_2)
	{
		GClass577.GClass713 gclass = new GClass577.GClass713();
		gclass.bool_0 = bool_2;
		this.method_5();
		GClass1486.gclass1491_99.method_1(gclass.bool_0);
		this.list_1.ForEach(new Action<GClass1360>(gclass.Apply));
	}

	// Token: 0x060026A7 RID: 9895 RVA: 0x000DF570 File Offset: 0x000DD770
	private void method_7()
	{
		GClass1413 gclass1413_ = new GClass1413(GStruct88.White, new GStruct88(byte.MaxValue, 247, 197), 0, 100);
		int num = 85;
		this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("overlay-collections", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(40f, 85f), 1f, true, GStruct88.White, "play");
		this.gclass1360_2.method_14(500);
		this.gclass1360_2.gclass1413_1 = gclass1413_;
		this.gclass1360_2.bool_1 = true;
		this.gclass1360_2.method_2(delegate(object sender, EventArgs e)
		{
			GClass1187.smethod_10(new GClass553(null));
		});
		this.gclass1405_0.method_11(this.gclass1360_2);
		num += 20;
		if (this.method_0())
		{
			this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("overlay-discussion", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(40f, (float)num), 1f, true, GStruct88.White, "play");
			this.gclass1360_1.method_14(500);
			this.gclass1360_1.gclass1413_1 = gclass1413_;
			this.gclass1360_1.bool_1 = true;
			this.gclass1360_1.method_2(new EventHandler(this.method_8));
			this.gclass1405_0.method_11(this.gclass1360_1);
			num += 20;
		}
		this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("overlay-endreplay", (GEnum199)1, null), (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(40f, (float)num), 1f, true, GStruct88.White, "play");
		this.gclass1360_0.method_14(500);
		this.gclass1360_0.gclass1413_1 = gclass1413_;
		this.gclass1360_0.bool_1 = true;
		this.gclass1360_0.method_2(new EventHandler(this.method_10));
		this.gclass1405_0.method_11(this.gclass1360_0);
		num += 20;
	}

	// Token: 0x060026A8 RID: 9896 RVA: 0x000DF768 File Offset: 0x000DD968
	private void method_8(object sender, EventArgs e)
	{
		this.bool_0 = !this.bool_0;
		if (this.bool_0)
		{
			this.list_0.ForEach(delegate(GClass1360 gclass1360_0)
			{
				gclass1360_0.FadeIn(100, (GEnum264)0, 0);
			});
			this.gclass1360_1.SetTexture(GClass1422.smethod_1("overlay-discussion2", (GEnum199)1, null));
			return;
		}
		this.list_0.ForEach(new Action<GClass1360>(GClass577.GClass711.replayOverlayCallbacks.method_0));
		this.gclass1360_1.SetTexture(GClass1422.smethod_1("overlay-discussion", (GEnum199)1, null));
	}

	// Token: 0x060026A9 RID: 9897 RVA: 0x000DF800 File Offset: 0x000DDA00
	private void method_9()
	{
		GClass1367 gclass = new GClass1367("REPLAY MODE - Watching " + GClass1328.gclass934_0.string_1 + " play " + GClass1507.smethod_4().string_13, 13f, new GStruct84(320f, 460f), GStruct84.Zero, 0.4f, true, GStruct88.White, true);
		GClass1413 gclass2 = new GClass1413(GEnum201.Fade, 0f, 1f, GClass1187.int_2, GClass1187.int_2 + 4000, (GEnum264)0);
		gclass.list_0.Add(gclass2);
		gclass2 = new GClass1413(new GStruct84((float)GClass1187.gclass1433_0.method_0(), 60f), new GStruct84(0f - gclass.GetTextSize().X, 60f), GClass1187.int_2, GClass1187.int_2 + (int)(gclass.GetTextSize().X * 52f), (GEnum264)0);
		gclass2.bool_0 = true;
		gclass.list_0.Add(gclass2);
		this.gclass1405_0.method_11(gclass);
	}

	// Token: 0x060026AA RID: 9898 RVA: 0x0001E387 File Offset: 0x0001C587
	private void method_10(object sender, EventArgs e)
	{
		GClass567.smethod_10();
		this.gclass567_0.genum99_0 = (GEnum99)7;
	}

	// Token: 0x060026AB RID: 9899 RVA: 0x0001E39A File Offset: 0x0001C59A
	private void method_11(GClass1414 gclass1414_1, bool bool_2)
	{
		if (gclass1414_1.GetText() == "Click to add a comment at the current time!")
		{
			gclass1414_1.SetText(string.Empty);
		}
		if (!GClass567.bool_6)
		{
			GClass567.gclass567_0.RequestPauseToggle();
			this.int_0 = GClass1519.int_4;
		}
	}

	// Token: 0x060026AC RID: 9900 RVA: 0x000DF8FC File Offset: 0x000DDAFC
	private void method_12(GClass1414 gclass1414_1, bool bool_2)
	{
		if (this.genum126_0 == GEnum126.None && bool_2)
		{
			GClass1233.smethod_1("Select a target for your comment first!", 1500, (GEnum197)0);
			this.gclass1414_0.method_15();
			return;
		}
		if (bool_2 && this.gclass1414_0.GetText().Length > 0)
		{
			GClass1298 gclass = new GClass1298(GClass526.string_2 + "/web/osu-comment.php", Array.Empty<object>());
			gclass.method_20("u", GClass1486.gclass1494_23);
			gclass.method_20("p", GClass1486.gclass1276_0.method_0(GEnum180.Hashed).ToString());
			gclass.method_20("s", GClass1507.smethod_4().int_3.ToString());
			gclass.method_20("b", GClass1507.smethod_4().int_2.ToString(GClass1187.numberFormatInfo_0));
			string string_ = "m";
			int genum149_ = (int)GClass1328.gclass934_0.genum149_0;
			gclass.method_20(string_, genum149_.ToString(GClass1187.numberFormatInfo_0));
			gclass.method_20("r", GClass1328.gclass934_0.long_0.ToString(GClass1187.numberFormatInfo_0));
			gclass.method_20("target", this.genum126_0.ToString().ToLower());
			if (this.gclass1360_6.gstruct88_0 != GStruct88.White && this.gclass1360_6.gstruct88_0 != GStruct88.TransparentWhite)
			{
				string string_2 = GClass1607.smethod_5(this.gclass1360_6.gstruct88_0);
				gclass.method_20("f", string_2);
			}
			gclass.method_20("a", "post");
			gclass.method_20("starttime", this.int_0.ToString());
			gclass.method_20("comment", this.gclass1414_0.GetText());
			gclass.method_8(delegate(GClass1298 gclass1298_0, Exception exception_0)
			{
				GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_20), false);
			});
			gclass.Start();
			this.gclass1414_0.SetEnabled(false);
			this.gclass1414_0.SetText("Sending...");
		}
		if (this.gclass1414_0.GetText().Length == 0)
		{
			this.gclass1414_0.SetText("Click to add a comment at the current time!");
		}
		this.method_3();
		if (GClass567.bool_6)
		{
			GClass567.gclass567_0.RequestPauseToggle();
		}
	}

	// Token: 0x060026AD RID: 9901 RVA: 0x000DFB2C File Offset: 0x000DDD2C
	private void method_13(GClass1298 gclass1298_0, Exception exception_0)
	{
		GClass577.GClass712 commentsResponse = new GClass577.GClass712();
		commentsResponse.gclass577_0 = this;
		commentsResponse.gclass1298_0 = gclass1298_0;
		if (exception_0 != null)
		{
			return;
		}
		GClass1187.gclass621_0.Schedule(delegate()
		{
			if (commentsResponse.gclass577_0.int_6 < 0)
			{
				foreach (string text in commentsResponse.gclass1298_0.method_11().Split(new char[]
				{
					'\n'
				}))
				{
					if (text.Length != 0)
					{
						string[] array2 = text.Split(new char[]
						{
							'\t'
						});
						if (array2.Length >= 4)
						{
							int num;
							int.TryParse(array2[0], NumberStyles.Integer, GClass1187.numberFormatInfo_0, out num);
							if (num != 0)
							{
								GEnum126 genum126_ = (GEnum126)Enum.Parse(typeof(GEnum126), array2[1], true);
								string string_ = array2[2];
								string string_2 = array2[3];
								commentsResponse.gclass577_0.list_2.Method11157(new GClass709(num, genum126_, string_, string_2));
							}
						}
					}
				}
				commentsResponse.gclass577_0.int_6 = 0;
				GClass1187.gclass621_0.Schedule(new GDelegate130(commentsResponse.gclass577_0.method_14), true);
			}
		}, false);
	}

	// Token: 0x060026AE RID: 9902 RVA: 0x000DFB80 File Offset: 0x000DDD80
	private void method_14()
	{
		if (this.list_2 == null || this.list_2.Count == 0)
		{
			return;
		}
		GClass709 gclass = this.list_2[this.int_6];
		int num = gclass.method_0();
		this.method_16(gclass.genum126_0);
		bool flag;
		if (flag = (gclass.genum126_0 != GEnum126.Replay))
		{
			if (this.int_4 == 0 || this.int_4 < gclass.int_0 || this.float_0 > 300f)
			{
				this.float_0 = 80f;
				this.int_4 = gclass.int_0 + num;
			}
		}
		else if (this.int_5 == 0 || this.int_5 < gclass.int_0 || this.float_1 < 300f)
		{
			this.float_1 = 420f;
			this.int_5 = gclass.int_0 + num;
		}
		GClass1367 gclass2 = new GClass1367(gclass.string_1, 14f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 240f), 0.8f, false, GStruct88.White);
		gclass2.genum275_0 = GEnum275.TopCentre;
		gclass2.method_53(true);
		gclass2.method_62(true);
		bool flag2 = true;
		string[] array = gclass.string_0.Split(new char[]
		{
			'|'
		});
		string a = array[0];
		if (!(a == "player"))
		{
			if (!(a == "creator"))
			{
				if (!(a == "bat"))
				{
					if (a == "subscriber")
					{
						gclass2.method_61(new GStruct88(byte.MaxValue, 223, 46));
						gclass2.method_65(17f);
					}
				}
				else
				{
					gclass2.method_61(GStruct88.OrangeRed);
					gclass2.method_65(20f);
				}
			}
			else
			{
				gclass2.method_61(new GStruct88(51, 224, byte.MaxValue));
				gclass2.method_65(18f);
				flag2 = false;
				gclass2.gstruct84_1 = new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 40f);
				num = Math.Min(5000, Math.Max(3000, num));
			}
		}
		else
		{
			gclass2.method_61(new GStruct88(33, 246, 22));
			flag2 = false;
			gclass2.method_65(18f);
			gclass2.gstruct84_1 = new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 440f);
			num = Math.Min(5000, Math.Max(3000, num));
		}
		if (array.Length > 1)
		{
			gclass2.method_61(GClass1607.smethod_6(array[1]));
		}
		GStruct84 textSize = gclass2.GetTextSize();
		gclass2.genum263_0 = (GEnum263)1;
		if (flag2)
		{
			GStruct84 gstruct84_ = new GStruct84((float)GClass1187.gclass1433_0.method_0() + textSize.X / 2f, flag ? this.float_0 : this.float_1);
			new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), flag ? this.float_0 : this.float_1);
			GStruct84 gstruct84_2 = new GStruct84((0f - textSize.X) / 2f, flag ? this.float_0 : this.float_1);
			gclass2.list_0.Add(new GClass1413(gstruct84_, gstruct84_2, gclass.int_0, gclass.int_0 + num, (GEnum264)0));
			if (flag)
			{
				this.float_0 += textSize.Y;
			}
			else
			{
				this.float_1 -= textSize.Y;
			}
		}
		else
		{
			gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, gclass.int_0, gclass.int_0 + 200, (GEnum264)0));
			gclass2.list_0.Add(new GClass1413(GEnum201.Scale, 1.8f, 1f, gclass.int_0, gclass.int_0 + 200, (GEnum264)1));
			gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 1f, gclass.int_0 + num, gclass.int_0 + num + 100, (GEnum264)0));
		}
		this.list_1.Add(gclass2);
		this.gclass1405_0.method_11(gclass2);
		if (!GClass1486.gclass1491_99)
		{
			gclass2.method_8(true);
		}
		this.int_6++;
		if (this.int_6 == this.list_2.Count)
		{
			this.method_15();
			return;
		}
		GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_14), true);
	}

	// Token: 0x060026AF RID: 9903 RVA: 0x000DFFEC File Offset: 0x000DE1EC
	private void method_15()
	{
		this.gclass1352_0.method_2(string.Format("Difficulty ({0:#,0})", this.int_1));
		this.gclass1352_2.method_2(string.Format("Player ({0:#,0})", this.int_2));
		this.gclass1352_1.method_2(string.Format("Song ({0:#,0})", this.int_3));
	}

	// Token: 0x060026B0 RID: 9904 RVA: 0x000E005C File Offset: 0x000DE25C
	private void method_16(GEnum126 genum126_1)
	{
		switch (genum126_1)
		{
		case GEnum126.Map:
			this.int_1++;
			return;
		case GEnum126.Song:
			this.int_3++;
			return;
		case GEnum126.Replay:
			this.int_2++;
			return;
		default:
			return;
		}
	}

	// Token: 0x060026B1 RID: 9905 RVA: 0x0001E3D5 File Offset: 0x0001C5D5
	protected override void Dispose(bool bool_2)
	{
		this.gclass1405_0.Dispose();
		GClass1405 gclass = this.gclass1405_1;
		if (gclass != null)
		{
			gclass.Dispose();
		}
		if (this.gclass1414_0 != null)
		{
			this.gclass1414_0.Dispose();
		}
		base.Dispose(bool_2);
	}

	// Token: 0x060026B2 RID: 9906 RVA: 0x0001E40D File Offset: 0x0001C60D
	public override void Draw()
	{
		if (!GClass1187.bool_6)
		{
			this.gclass1405_0.method_21();
			base.Draw();
		}
	}

	// Token: 0x060026B3 RID: 9907 RVA: 0x0001E428 File Offset: 0x0001C628
	internal void method_17()
	{
		if (!GClass1187.bool_6)
		{
			GClass1405 gclass = this.gclass1405_1;
			if (gclass == null)
			{
				return;
			}
			gclass.method_21();
		}
	}

	// Token: 0x060026B4 RID: 9908 RVA: 0x000E00AC File Offset: 0x000DE2AC
	public override void Update()
	{
		if (this.gclass1414_0 != null && !this.gclass1414_0.IsEnabled() && GClass1519.int_4 - this.int_0 > 5000)
		{
			this.gclass1414_0.SetText("Click to add a comment at the current time!");
			this.gclass1414_0.SetEnabled(true);
		}
		GClass710 gclass = this.gclass710_0;
		if (gclass != null)
		{
			gclass.method_1();
		}
		base.Update();
	}

	// Token: 0x060026B5 RID: 9909 RVA: 0x000E0114 File Offset: 0x000DE314
	internal void method_18(int int_7)
	{
		GClass577.GClass714 gclass = new GClass577.GClass714();
		gclass.int_0 = 55;
		if (this.gclass1360_0 != null)
		{
			this.gclass1360_0.method_21(new GStruct84(0f, (float)gclass.int_0), 500, (GEnum264)1);
		}
		if (this.gclass1360_1 != null)
		{
			this.gclass1360_1.method_21(new GStruct84(0f, (float)gclass.int_0), 500, (GEnum264)1);
		}
		if (this.gclass1360_2 != null)
		{
			this.gclass1360_2.method_21(new GStruct84(0f, (float)gclass.int_0), 500, (GEnum264)1);
		}
		this.list_0.ForEach(new Action<GClass1360>(gclass.Move));
	}

	// Token: 0x060026B6 RID: 9910 RVA: 0x000E01C4 File Offset: 0x000DE3C4
	private void method_19(object sender, EventArgs e)
	{
		if (GClass1187.bool_23)
		{
			GClass1233.smethod_4("Exit fullscreen mode to use the colour pick feature.", GStruct88.Red, 2000, null);
			return;
		}
		ColorDialog colorDialog = new ColorDialog();
		if (colorDialog.ShowDialog(GClass1187.smethod_0()) == DialogResult.OK)
		{
			this.gclass1360_6.gstruct88_0 = new GStruct88(colorDialog.Color.R, colorDialog.Color.G, colorDialog.Color.B);
		}
	}

	// Token: 0x060026B7 RID: 9911 RVA: 0x0001E442 File Offset: 0x0001C642
	private void method_20()
	{
		this.method_16(this.genum126_0);
		this.method_15();
		this.gclass1414_0.SetText("Please wait before commenting again...");
		GClass1233.smethod_4("Your comment has been submitted!", GStruct88.Orange, 3000, null);
	}

	// Token: 0x04001BA7 RID: 7079
	private GClass1405 gclass1405_0;

	// Token: 0x04001BA8 RID: 7080
	private GClass1414 gclass1414_0;

	// Token: 0x04001BA9 RID: 7081
	private GClass1360 gclass1360_0;

	// Token: 0x04001BAA RID: 7082
	private GClass1360 gclass1360_1;

	// Token: 0x04001BAB RID: 7083
	private GClass1360 gclass1360_2;

	// Token: 0x04001BAC RID: 7084
	private GClass1360 gclass1360_3;

	// Token: 0x04001BAD RID: 7085
	private GClass1360 gclass1360_4;

	// Token: 0x04001BAE RID: 7086
	private GClass1360 gclass1360_5;

	// Token: 0x04001BAF RID: 7087
	private GClass1360 gclass1360_6;

	// Token: 0x04001BB0 RID: 7088
	private bool bool_0;

	// Token: 0x04001BB1 RID: 7089
	private List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04001BB2 RID: 7090
	private List<GClass1360> list_1 = new List<GClass1360>();

	// Token: 0x04001BB3 RID: 7091
	private GEnum126 genum126_0;

	// Token: 0x04001BB4 RID: 7092
	private int int_0;

	// Token: 0x04001BB5 RID: 7093
	private GClass567 gclass567_0;

	// Token: 0x04001BB6 RID: 7094
	private bool bool_1;

	// Token: 0x04001BB7 RID: 7095
	private GClass1352 gclass1352_0;

	// Token: 0x04001BB8 RID: 7096
	private GClass1352 gclass1352_1;

	// Token: 0x04001BB9 RID: 7097
	private GClass1352 gclass1352_2;

	// Token: 0x04001BBA RID: 7098
	private int int_1;

	// Token: 0x04001BBB RID: 7099
	private int int_2;

	// Token: 0x04001BBC RID: 7100
	private int int_3;

	// Token: 0x04001BBD RID: 7101
	private float float_0 = 80f;

	// Token: 0x04001BBE RID: 7102
	private int int_4;

	// Token: 0x04001BBF RID: 7103
	private float float_1 = 420f;

	// Token: 0x04001BC0 RID: 7104
	private int int_5;

	// Token: 0x04001BC1 RID: 7105
	private List<GClass709> list_2 = new List<GClass709>();

	// Token: 0x04001BC2 RID: 7106
	private int int_6 = -1;

	// Token: 0x04001BC3 RID: 7107
	private GClass1352 gclass1352_3;

	// Token: 0x04001BC4 RID: 7108
	private GClass710 gclass710_0;

	// Token: 0x04001BC5 RID: 7109
	private GClass1405 gclass1405_1;

	// Token: 0x04001BC6 RID: 7110
	private GStruct84 gstruct84_0;

	// Token: 0x020004EF RID: 1263
	[Attribute2]
	[Serializable]
	public sealed class GClass711
	{
		// Token: 0x060026B9 RID: 9913 RVA: 0x0001E495 File Offset: 0x0001C695
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_15(100, (GEnum264)0, 0);
		}

		// Token: 0x04001BC7 RID: 7111
		public static readonly GClass577.GClass711 replayOverlayCallbacks = new GClass577.GClass711();

		// Token: 0x04001BC8 RID: 7112
		public static EventHandler eventHandler;

		// Token: 0x04001BC9 RID: 7113
		public static Action<GClass1360> action;

		// Token: 0x04001BCA RID: 7114
		public static Action<GClass1360> action2;
	}

	// Token: 0x020004F0 RID: 1264
	[Attribute2]
	public sealed class GClass712
	{
		// Token: 0x060026BC RID: 9916 RVA: 0x000E023C File Offset: 0x000DE43C
		internal void Apply()
		{
			if (this.gclass577_0.int_6 >= 0)
			{
				return;
			}
			foreach (string text in this.gclass1298_0.method_11().Split(new char[]
			{
				'\n'
			}))
			{
				if (text.Length != 0)
				{
					string[] array2 = text.Split(new char[]
					{
						'\t'
					});
					if (array2.Length >= 4)
					{
						int num;
						int.TryParse(array2[0], NumberStyles.Integer, GClass1187.numberFormatInfo_0, out num);
						if (num != 0)
						{
							GEnum126 genum126_ = (GEnum126)Enum.Parse(typeof(GEnum126), array2[1], true);
							string string_ = array2[2];
							string string_2 = array2[3];
							this.gclass577_0.list_2.Method11157(new GClass709(num, genum126_, string_, string_2));
						}
					}
				}
			}
			this.gclass577_0.int_6 = 0;
			GClass1187.gclass621_0.Schedule(new GDelegate130(this.gclass577_0.method_14), true);
		}

		// Token: 0x04001BCB RID: 7115
		public GClass577 gclass577_0;

		// Token: 0x04001BCC RID: 7116
		public GClass1298 gclass1298_0;
	}

	// Token: 0x020004F1 RID: 1265
	[Attribute2]
	public sealed class GClass713
	{
		// Token: 0x060026BE RID: 9918 RVA: 0x0001E4AD File Offset: 0x0001C6AD
		internal void Apply(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_8(!this.bool_0);
		}

		// Token: 0x04001BCD RID: 7117
		public bool bool_0;
	}

	// Token: 0x020004F2 RID: 1266
	[Attribute2]
	public sealed class GClass714
	{
		// Token: 0x060026C0 RID: 9920 RVA: 0x0001E4BE File Offset: 0x0001C6BE
		internal void Move(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_21(new GStruct84(0f, (float)this.int_0), 500, (GEnum264)1);
			gclass1360_0.gstruct84_0.Y = gclass1360_0.gstruct84_0.Y + (float)this.int_0;
		}

		// Token: 0x04001BCE RID: 7118
		public int int_0;
	}
}
