using System;
using System.Collections.Generic;

// Token: 0x0200047B RID: 1147
public sealed class GClass564 : GClass563
{
	// Token: 0x060022E2 RID: 8930 RVA: 0x000BAA08 File Offset: 0x000B8C08
	public GClass564(GClass1186 gclass1186_1) : base(gclass1186_1)
	{
		if (GClass1519.genum277_0 == (GEnum277)1)
		{
			this.bool_1 = true;
			GClass1519.smethod_106();
		}
		this.gclass1405_1 = new GClass1405(true);
		this.gclass560_0 = new GClass560(new GStruct83(0, 82, GClass1187.gclass1433_0.method_0() - 4 - 120, 350), GStruct84.Zero, true, 0f, GEnum192.Default);
		this.gclass1405_2 = new GClass1405(true);
		this.gclass1367_1 = new GClass1367(GClass1311.smethod_0(GEnum116.SongSelection_TypeToBegin), 11f, new GStruct84(20f, 40f), 1f, true, GStruct88.YellowGreen);
		this.gclass1367_1.method_53(true);
		this.gclass1405_1.method_11(this.gclass1367_1);
		this.gclass1367_0 = new GClass1367(string.Empty, 16f, new GStruct84(20f, 80f), 1f, true, GStruct88.White);
		this.gclass1405_1.method_11(this.gclass1367_0);
		this.gclass1415_0 = new GClass1415(18, new GStruct84(20f, 20f), 300f, false, 1.1f);
		this.gclass1415_0.method_3(delegate(GClass1414 gclass1414_0, bool bool_4)
		{
			this.int_0 = GClass1187.int_2 + 600;
		});
		this.gclass1405_2.method_13<GClass1360>(this.gclass1415_0.list_0);
		this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("searching", (GEnum199)1, null), new GStruct84(320f, 240f), 1f, true, GStruct88.TransparentWhite);
		this.gclass1360_0.genum275_0 = GEnum275.Centre;
		this.gclass1360_0.UpdateOriginOffset();
		GClass1187.gclass1405_0.method_11(this.gclass1360_0);
		this.gclass1345_0 = new GClass1345(new EventHandler(GClass564.GClass660.instance.method_0), true, false);
		this.gclass1405_2.method_13<GClass1360>(this.gclass1345_0.list_0);
		GClass1349 gclass = new GClass1349(GClass1311.smethod_0(GEnum116.OnlineSelection_New), new GStruct84(330f, 20f), new GStruct84(100f, 20f), 1f, GStruct88.Orange, new EventHandler(this.method_8), true, false, null, true);
		this.gclass1405_1.method_13<GClass1360>(gclass.list_0);
		gclass = new GClass1349(GClass1311.smethod_0(GEnum116.OnlineSelection_TopRated), new GStruct84(435f, 20f), new GStruct84(100f, 20f), 1f, GStruct88.OrangeRed, new EventHandler(this.method_9), true, false, null, true);
		this.gclass1405_1.method_13<GClass1360>(gclass.list_0);
		gclass = new GClass1349(GClass1311.smethod_0(GEnum116.OnlineSelection_MostPlayed), new GStruct84(540f, 20f), new GStruct84(100f, 20f), 1f, GStruct88.SkyBlue, new EventHandler(this.method_10), true, false, null, true);
		this.gclass1405_1.method_13<GClass1360>(gclass.list_0);
		GClass1367 gclass2 = new GClass1367(GClass1311.smethod_0(GEnum116.OnlineSelection_Status), 11f, new GStruct84(5f, 55f), 1f, true, GStruct88.White);
		gclass2.method_53(true);
		this.gclass1405_1.method_11(gclass2);
		this.gclass1352_0 = new GClass1352(GClass1311.smethod_0(GEnum116.OnlineSelection_ShowAlreadyDownloadedMaps), 0.88f, new GStruct84(320f, 54f), 1f, false, 0f);
		this.gclass1405_1.method_13<GClass1360>(this.gclass1352_0.list_0);
		this.gclass1352_0.method_8(new GDelegate127(this.method_0));
		this.gclass1376_0 = new GClass1376(this.gclass1405_2, string.Empty, new GStruct84(50f, 54f));
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.MapStatus_All), 4);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.MapStatus_Ranked), 0);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.MapStatus_RankedPlayed), 7);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.MapStatus_Loved), 8);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.MapStatus_Qualified), 3);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.MapStatus_Pending), 2);
		this.gclass1376_0.method_9(GClass1311.smethod_0(GEnum116.MapStatus_Graveyard), 5);
		this.gclass1376_0.method_17(4, true);
		this.gclass1376_0.method_0(new EventHandler(this.method_1));
		gclass2 = new GClass1367(GClass1311.smethod_0(GEnum116.OnlineSelection_Mode), 11f, new GStruct84(180f, 55f), 1f, true, GStruct88.White);
		gclass2.method_53(true);
		this.gclass1405_1.method_11(gclass2);
		this.gclass1376_1 = new GClass1376(this.gclass1405_2, string.Empty, new GStruct84(220f, 54f), 85f, 1f);
		this.gclass1376_1.method_9("All", -1);
		this.gclass1376_1.method_9("osu!", 0);
		this.gclass1376_1.method_9("osu!taiko", 1);
		this.gclass1376_1.method_9("osu!catch", 2);
		this.gclass1376_1.method_9("osu!mania", 3);
		this.gclass1376_1.method_17(-1, true);
		this.gclass1376_1.method_0(new EventHandler(this.method_2));
		GClass1595.smethod_4(new GClass1595.GDelegate114(this.method_3));
	}

	// Token: 0x060022E3 RID: 8931 RVA: 0x0001BB00 File Offset: 0x00019D00
	public override void Initialize()
	{
		this.gclass1376_0.method_17(0, false);
		base.Initialize();
	}

	// Token: 0x060022E4 RID: 8932 RVA: 0x0001BB1B File Offset: 0x00019D1B
	private void method_0(object object_0, bool bool_4)
	{
		this.method_4(true);
	}

	// Token: 0x060022E5 RID: 8933 RVA: 0x0001BB24 File Offset: 0x00019D24
	private void method_1(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(this.string_0))
		{
			this.string_0 = "Newest";
		}
		this.method_4(true);
	}

	// Token: 0x060022E6 RID: 8934 RVA: 0x0001BB24 File Offset: 0x00019D24
	private void method_2(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(this.string_0))
		{
			this.string_0 = "Newest";
		}
		this.method_4(true);
	}

	// Token: 0x060022E7 RID: 8935 RVA: 0x000BAFF0 File Offset: 0x000B91F0
	protected override void Dispose(bool bool_4)
	{
		this.list_0.ForEach(new Action<GClass1306>(GClass564.GClass660.instance.method_1));
		GClass1595.smethod_5(new GClass1595.GDelegate114(this.method_3));
		this.gclass1405_1.Dispose();
		this.gclass1405_2.Dispose();
		this.gclass560_0.Dispose();
		this.gclass1415_0.Dispose();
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
		GClass1187.gclass1405_0.Remove(this.gclass1360_0);
		base.Dispose(bool_4);
		if (this.bool_1)
		{
			GClass1519.smethod_106();
		}
	}

	// Token: 0x060022E8 RID: 8936 RVA: 0x0001BB45 File Offset: 0x00019D45
	private bool method_3(object object_0, GEnum104 genum104_0, bool bool_4)
	{
		if (!bool_4)
		{
			return false;
		}
		if (genum104_0 == GEnum104.Enter)
		{
			this.int_0 = GClass1187.int_2;
			return true;
		}
		if (genum104_0 == GEnum104.Escape)
		{
			this.gclass1345_0.method_2();
			return true;
		}
		return false;
	}

	// Token: 0x060022E9 RID: 8937 RVA: 0x000BB09C File Offset: 0x000B929C
	private void method_4(bool bool_4)
	{
		if (!this.bool_2)
		{
			if (bool_4)
			{
				this.int_1 = 0;
				this.bool_3 = false;
			}
			this.bool_2 = true;
			if (bool_4 || this.ginterface52_0 == null)
			{
				this.ginterface52_0 = GClass1290.Current;
			}
			this.method_5();
			this.gclass1367_1.SetText(GClass1311.smethod_0(bool_4 ? GEnum116.General_Searching : GEnum116.General_Loading));
			if (bool_4)
			{
				this.gclass1360_0.FadeIn(200, (GEnum264)0, 0);
				this.list_0.ForEach(new Action<GClass1306>(GClass564.GClass660.instance.method_2));
			}
		}
	}

	// Token: 0x060022EA RID: 8938 RVA: 0x000BB138 File Offset: 0x000B9338
	private void method_5()
	{
		GClass1298 gclass = new GClass1298(this.ginterface52_0.GetSearchUrl((int)this.gclass1376_0.object_0, this.string_0, (int)this.gclass1376_1.object_0, this.int_1), Array.Empty<object>());
		gclass.method_8(new GClass1298.GDelegate105(this.method_7));
		gclass.Start();
	}

	// Token: 0x060022EB RID: 8939 RVA: 0x000BB1A0 File Offset: 0x000B93A0
	private string method_6(GClass1298 gclass1298_0, Exception exception_0)
	{
		if (exception_0 != null)
		{
			return null;
		}
		string result;
		try
		{
			string text = this.ginterface52_0.ToDirectSearch(gclass1298_0.method_11() ?? string.Empty);
			int num = (text != null) ? text.IndexOf('\n') : -1;
			int num2;
			result = ((text == null || !int.TryParse((num < 0) ? text.Trim() : text.Substring(0, num).Trim(), out num2)) ? null : text);
		}
		catch (Exception)
		{
			result = null;
		}
		return result;
	}

	// Token: 0x060022EC RID: 8940 RVA: 0x000BB220 File Offset: 0x000B9420
	private void method_7(GClass1298 gclass1298_0, Exception exception_0)
	{
		string text = this.method_6(gclass1298_0, exception_0);
		if (text != null)
		{
			List<GClass1306> obj = this.list_0;
			lock (obj)
			{
				if (this.int_1 == 0)
				{
					this.list_0.ForEach(delegate(GClass1306 gclass1306_0)
					{
						gclass1306_0.method_10();
					});
					this.list_0.Clear();
					this.gclass560_0.method_19(GStruct84.Zero, 0f);
				}
				try
				{
					string[] array = text.Split(new char[]
					{
						'\n'
					});
					int num = int.Parse(array[0]);
					this.string_1 = string.Empty;
					if (num < 0)
					{
						this.gclass1367_1.SetText("Error: " + array[1]);
					}
					else
					{
						for (int i = 1; i < array.Length; i++)
						{
							GClass564.GClass661 CS_0024_003C_003E8__locals10 = new GClass564.GClass661();
							CS_0024_003C_003E8__locals10.gclass564_0 = this;
							if (array[i].Length != 0)
							{
								CS_0024_003C_003E8__locals10.gclass1306_0 = new GClass1306(array[i]);
								CS_0024_003C_003E8__locals10.gclass1306_0.ginterface52_0 = this.ginterface52_0;
								CS_0024_003C_003E8__locals10.gclass1306_0.method_8(delegate(object sender, EventArgs e)
								{
									List<GClass1306> obj2 = CS_0024_003C_003E8__locals10.gclass564_0.list_0;
									lock (obj2)
									{
										CS_0024_003C_003E8__locals10.gclass564_0.list_0.Remove(CS_0024_003C_003E8__locals10.gclass1306_0);
									}
									CS_0024_003C_003E8__locals10.gclass564_0.bool_0 = true;
									CS_0024_003C_003E8__locals10.gclass1306_0.method_10();
								});
								if (this.gclass1352_0.method_3() || !CS_0024_003C_003E8__locals10.gclass1306_0.bool_1)
								{
									this.list_0.Add(CS_0024_003C_003E8__locals10.gclass1306_0);
								}
							}
						}
						this.bool_3 = (num > 100 && this.int_1 != 39);
						num = Math.Min(100, num);
						int num2 = this.int_1 * 100 + num;
						if (this.bool_3)
						{
							this.gclass1367_1.SetText(string.Format(GClass1311.smethod_0(GEnum116.SongSelection_MatchesFound), num2.ToString() + "+"));
						}
						else
						{
							this.gclass1367_1.SetText(string.Format(GClass1311.smethod_0((num2 != 1) ? GEnum116.SongSelection_MatchesFound : GEnum116.SongSelection_MatchFound), num2));
						}
					}
				}
				catch
				{
				}
			}
			this.bool_0 = true;
			return;
		}
		GInterface52 ginterface = GClass1290.Next(this.ginterface52_0, null);
		if (ginterface != null)
		{
			this.ginterface52_0 = ginterface;
			this.method_5();
			return;
		}
		this.gclass1367_1.SetText("Could not reach any beatmap mirror.");
		this.bool_0 = true;
	}

	// Token: 0x060022ED RID: 8941 RVA: 0x0001BB71 File Offset: 0x00019D71
	public override void Draw()
	{
		this.gclass1405_1.method_21();
		this.gclass560_0.method_20();
		this.gclass1405_2.method_21();
		base.Draw();
	}

	// Token: 0x060022EE RID: 8942 RVA: 0x000BB4CC File Offset: 0x000B96CC
	public override void Update()
	{
		this.gclass1415_0.method_23(true);
		bool flag;
		if (this.string_0 == null)
		{
			this.string_0 = "Newest";
			this.bool_2 = false;
			this.method_4(true);
			flag = false;
		}
		else
		{
			flag = (this.int_0 >= 0 && this.int_0 <= GClass1187.int_2);
		}
		if (flag)
		{
			bool flag2 = this.gclass1415_0.GetText() != this.string_0;
			if (this.gclass1415_0.GetText().Length == 0)
			{
				if (flag2 && this.string_0 != "Newest" && this.string_0 != "Top Rated" && this.string_0 != "Most Played")
				{
					this.string_0 = "Newest";
					this.method_4(true);
				}
			}
			else if (!this.bool_2 && flag2)
			{
				this.string_0 = this.gclass1415_0.GetText();
				this.method_4(true);
				this.int_0 = -1;
			}
		}
		this.gclass560_0.Update();
		if (this.gclass560_0.gstruct84_3.Y > this.gclass560_0.gstruct84_2.Y - this.gclass560_0.gstruct182_0.Height && this.bool_3 && !this.bool_2)
		{
			this.int_1++;
			this.method_4(false);
		}
		if (this.bool_0)
		{
			this.gclass1360_0.method_15(200, (GEnum264)0, 0);
			int num = 0;
			List<GClass1306> obj = this.list_0;
			lock (obj)
			{
				foreach (GClass1306 gclass in this.list_0)
				{
					if (gclass.method_4(new GStruct84(10f, (float)num), !this.gclass1376_0.object_0.Equals(2) && !this.gclass1376_0.object_0.Equals(5) && !this.gclass1376_0.object_0.Equals(4)))
					{
						this.gclass560_0.gclass1405_0.method_13<GClass1360>(gclass.list_0);
					}
					num += 30;
				}
			}
			this.gclass560_0.method_16(new GStruct84(640f, (float)(num + 30)));
			this.bool_2 = false;
			this.bool_0 = false;
		}
		base.Update();
	}

	// Token: 0x060022EF RID: 8943 RVA: 0x0001BB9C File Offset: 0x00019D9C
	private void method_8(object sender, EventArgs e)
	{
		this.string_0 = "Newest";
		this.gclass1415_0.method_26();
		this.gclass1376_0.method_17(0, false);
	}

	// Token: 0x060022F0 RID: 8944 RVA: 0x0001BBC7 File Offset: 0x00019DC7
	private void method_9(object sender, EventArgs e)
	{
		this.string_0 = "Top Rated";
		this.gclass1415_0.method_26();
		this.gclass1376_0.method_17(0, false);
	}

	// Token: 0x060022F1 RID: 8945 RVA: 0x0001BBF2 File Offset: 0x00019DF2
	private void method_10(object sender, EventArgs e)
	{
		this.string_0 = "Most Played";
		this.gclass1415_0.method_26();
		this.gclass1376_0.method_17(0, false);
	}

	// Token: 0x04001828 RID: 6184
	private readonly List<GClass1306> list_0 = new List<GClass1306>();

	// Token: 0x04001829 RID: 6185
	private readonly GClass1352 gclass1352_0;

	// Token: 0x0400182A RID: 6186
	private readonly GClass1376 gclass1376_0;

	// Token: 0x0400182B RID: 6187
	private readonly GClass1376 gclass1376_1;

	// Token: 0x0400182C RID: 6188
	private readonly GClass1360 gclass1360_0;

	// Token: 0x0400182D RID: 6189
	private readonly GClass1367 gclass1367_0;

	// Token: 0x0400182E RID: 6190
	private readonly GClass560 gclass560_0;

	// Token: 0x0400182F RID: 6191
	private readonly GClass1367 gclass1367_1;

	// Token: 0x04001830 RID: 6192
	private readonly GClass1415 gclass1415_0;

	// Token: 0x04001831 RID: 6193
	private readonly GClass1405 gclass1405_1;

	// Token: 0x04001832 RID: 6194
	private readonly GClass1405 gclass1405_2;

	// Token: 0x04001833 RID: 6195
	private string string_0;

	// Token: 0x04001834 RID: 6196
	private bool bool_0;

	// Token: 0x04001835 RID: 6197
	private readonly bool bool_1;

	// Token: 0x04001836 RID: 6198
	private GClass1345 gclass1345_0;

	// Token: 0x04001837 RID: 6199
	private int int_0;

	// Token: 0x04001838 RID: 6200
	private bool bool_2;

	// Token: 0x04001839 RID: 6201
	private string string_1;

	// Token: 0x0400183A RID: 6202
	private string string_2;

	// Token: 0x0400183B RID: 6203
	private int int_1;

	// Token: 0x0400183C RID: 6204
	private bool bool_3;

	// Token: 0x0400183D RID: 6205
	private GInterface52 ginterface52_0;

	// Token: 0x0200047C RID: 1148
	[Serializable]
	public sealed class GClass660
	{
		// Token: 0x060022F3 RID: 8947 RVA: 0x0001BC30 File Offset: 0x00019E30
		internal void method_0(object sender, EventArgs e)
		{
			GClass1187.SetMode(GEnum113.Menu, false);
		}

		// Token: 0x060022F4 RID: 8948 RVA: 0x0001BC39 File Offset: 0x00019E39
		internal void method_1(GClass1306 gclass1306_0)
		{
			gclass1306_0.method_10();
		}

		// Token: 0x060022F5 RID: 8949 RVA: 0x0001BC41 File Offset: 0x00019E41
		internal void method_2(GClass1306 gclass1306_0)
		{
			gclass1306_0.method_11();
		}

		// Token: 0x0400183E RID: 6206
		public static readonly GClass564.GClass660 instance = new GClass564.GClass660();

		// Token: 0x0400183F RID: 6207
		public static EventHandler eventHandler;

		// Token: 0x04001840 RID: 6208
		public static Action<GClass1306> action;

		// Token: 0x04001841 RID: 6209
		public static Action<GClass1306> action2;

		// Token: 0x04001842 RID: 6210
		public static Action<GClass1306> action3;
	}

	// Token: 0x0200047D RID: 1149
	public sealed class GClass661
	{
		// Token: 0x04001843 RID: 6211
		public GClass1306 gclass1306_0;

		// Token: 0x04001844 RID: 6212
		public GClass564 gclass564_0;
	}
}
