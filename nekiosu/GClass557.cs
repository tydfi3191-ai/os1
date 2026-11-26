using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x0200094E RID: 2382
public sealed class GClass557 : GClass539
{
	// Token: 0x06004366 RID: 17254 RVA: 0x001B3470 File Offset: 0x001B1670
	public GClass557(GClass566 gclass566_0, bool bool_15 = false) : base(string.Empty, true)
	{
		this.bool_9 = bool_15;
		this.gclass934_0 = gclass566_0.gclass934_0;
		this.int_0 = (bool_15 ? -1 : GClass928.smethod_4(this.gclass934_0, true, true));
		if (GClass1187.smethod_6() && !bool_15)
		{
			GClass1298 gclass = new GClass1298(string.Concat(new string[]
			{
				GClass526.string_2,
				"/web/osu-rate.php?u=",
				GClass1486.gclass1494_23,
				"&p=",
				GClass1486.gclass1276_0.method_0(GEnum180.Hashed),
				"&c=",
				GClass1507.smethod_4().string_8
			}), Array.Empty<object>());
			gclass.method_8(new GClass1298.GDelegate105(this.method_30));
			gclass.Start();
		}
		this.int_1 = 20;
		int num = 820 - GClass1187.gclass1433_0.method_0();
		int num2 = (GClass1187.gclass1433_0.method_0() - num) / 2;
		bool flag;
		GClass1360 gclass2 = new GClass1367((flag = (this.int_0 > -1)) ? string.Format(GClass1311.smethod_0(GEnum116.RankingDialog_LocalRanking), this.int_0) : string.Empty, (float)(flag ? 22 : 18), new GStruct84((float)num2, (float)this.int_1), 0.95f, true, flag ? new GStruct88(byte.MaxValue, 203, 33) : new GStruct88(64, 51, 8))
		{
			genum275_0 = GEnum275.Centre
		};
		GClass1413 item = new GClass1413(GEnum201.Fade, 0f, 1f, 0, 400, (GEnum264)0);
		gclass2.list_0.Add(item);
		this.AddSprite(gclass2);
		this.int_1 += 20;
		int num3 = GClass1187.gclass1433_0.method_0() - 160;
		this.gclass1352_1 = new GClass1352(GClass1311.smethod_0(GEnum116.RankingDialog_SaveReplay), 0.7f, new GStruct84((float)num3, 10f), 0.95f, false, 0f);
		this.gclass1352_0 = new GClass1352(GClass1311.smethod_0(GEnum116.RankingDialog_AddOnlineFavourite), 0.7f, new GStruct84((float)num3, 30f), 0.95f, GClass1507.smethod_4().bool_19, 0f);
		if (!bool_15)
		{
			this.gclass1405_0.method_13<GClass1360>(this.gclass1352_1.list_0);
		}
		this.bool_5 = (!bool_15 && this.gclass934_0.method_8() > (GEnum98)0);
		if (this.bool_5)
		{
			this.int_1 += 20;
			GClass1187.gclass1279_0.method_15(new GStruct84((float)(num2 - 100), (float)this.int_1), false, 0);
			GClass1187.gclass1279_0.method_23(false);
			this.gclass1405_0.method_13<GClass1360>(GClass1187.gclass1279_0.list_0);
			if (this.gclass934_0.method_8() < (GEnum98)2)
			{
				this.gclass934_0.method_34(new GDelegate85(this.method_11));
				this.gclass1367_0 = new GClass1367(GClass1311.smethod_0(GEnum116.RankingDialog_LoadingResults), 22f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 180f), GStruct84.Zero, 1f, true, GStruct88.White, false);
				this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, 0, 200, (GEnum264)1));
				this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Scale, 0f, 1.2f, 0, 200, (GEnum264)1));
				this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Scale, 1.2f, 1f, 200, 1200, (GEnum264)1));
				this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Scale, 1f, 1.1f, 1200, 2400, (GEnum264)1));
				this.gclass1367_0.list_0[this.gclass1367_0.list_0.Count - 1].bool_0 = true;
				this.gclass1367_0.list_0[this.gclass1367_0.list_0.Count - 1].int_2 = 1200;
				this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Scale, 1.1f, 1f, 2400, 3600, (GEnum264)2));
				this.gclass1367_0.list_0[this.gclass1367_0.list_0.Count - 1].bool_0 = true;
				this.gclass1367_0.list_0[this.gclass1367_0.list_0.Count - 1].int_2 = 1200;
				this.gclass1367_0.genum275_0 = GEnum275.Centre;
				this.gclass1405_0.method_11(this.gclass1367_0);
			}
			else
			{
				this.method_11(this.gclass934_0);
			}
		}
		this.method_12();
		this.gclass1360_0.method_8(true);
		GStruct88 gstruct88_ = new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 220);
		GClass1360 gclass1360_ = new GClass1360(GClass1422.smethod_1("ranking-dialog-middle", (GEnum199)1, null), new GStruct84(168.75f, 0f), 0.5f, true, gstruct88_)
		{
			gstruct84_2 = new GStruct84(((float)GClass1187.gclass1433_0.method_0() - 343.75f) * 1.6f, 1f)
		};
		GClass557.smethod_1(gclass1360_);
		this.AddSprite(gclass1360_);
		GClass1360 gclass1360_2 = new GClass1360(GClass1422.smethod_1("ranking-dialog-left", (GEnum199)1, null), new GStruct84(0f, 0f), 0.5f, true, gstruct88_);
		GClass557.smethod_1(gclass1360_2);
		this.AddSprite(gclass1360_2);
		gclass1360_2 = new GClass1360(GClass1422.smethod_1("ranking-dialog-right", (GEnum199)1, null), (GEnum196)8, GEnum275.TopRight, (GEnum263)0, new GStruct84(0f, 0f), 0.5f, true, gstruct88_, null);
		GClass557.smethod_1(gclass1360_2);
		this.AddSprite(gclass1360_2);
		GClass1360 gclass1360_3 = new GClass1360(GClass1422.smethod_1("ranking-dialog-middle", (GEnum199)1, null), new GStruct84(168.75f, 0f), 0.5f, true, gstruct88_)
		{
			gstruct84_2 = new GStruct84(((float)GClass1187.gclass1433_0.method_0() - 343.75f) * 1.6f, 1f)
		};
		GClass557.smethod_0(gclass1360_3);
		this.AddSprite(gclass1360_3);
		gclass1360_3 = new GClass1360(GClass1422.smethod_1("ranking-dialog-left", (GEnum199)1, null), new GStruct84(0f, 0f), 0.5f, true, gstruct88_);
		GClass557.smethod_0(gclass1360_3);
		this.AddSprite(gclass1360_3);
		gclass1360_3 = new GClass1360(GClass1422.smethod_1("ranking-dialog-right", (GEnum199)1, null), (GEnum196)8, GEnum275.TopRight, (GEnum263)0, new GStruct84(0f, 0f), 0.5f, true, gstruct88_, null);
		GClass557.smethod_0(gclass1360_3);
		this.AddSprite(gclass1360_3);
		this.gclass1367_1 = new GClass1367(GClass1311.smethod_0(GEnum116.RankingDialog_CheckingMapRating), 16f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 355f), 0.98f, true, GStruct88.White);
		this.gclass1367_1.genum275_0 = GEnum275.Centre;
		this.gclass1367_1.method_61(GStruct88.OrangeRed);
		int num4 = 25;
		for (int i = 0; i < 10; i++)
		{
			this.gclass1360_1[i] = new GClass1360(GClass1422.smethod_1("star3", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2 - 144 + 32 * i), this.gclass1367_1.gstruct84_1.Y + (float)num4), 0.98f, true, new GStruct88(0, 0, 0, 50), null);
			this.gclass1360_1[i].int_0 = i + 1;
			this.gclass1360_1[i] = new GClass1360(GClass1422.smethod_1("star3", (GEnum199)1, null), (GEnum196)6, GEnum275.Centre, (GEnum263)0, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2 - 144 + 32 * i), this.gclass1367_1.gstruct84_1.Y + (float)num4), 0.99f, true, GStruct88.TransparentWhite, null);
			this.gclass1360_1[i].int_0 = i + 1;
		}
	}

	// Token: 0x06004367 RID: 17255 RVA: 0x001B3C9C File Offset: 0x001B1E9C
	private static void smethod_0(GClass1360 gclass1360_2)
	{
		if (gclass1360_2.int_6 <= 0)
		{
			return;
		}
		float num = (float)gclass1360_2.int_6 / 709f;
		float num2 = (float)((int)(477f * num));
		gclass1360_2.int_5 = (int)(300f * num);
		gclass1360_2.int_2 = (int)(170f * num);
		float num3 = num2 * 0.625f;
		gclass1360_2.gstruct84_1 = new GStruct84(gclass1360_2.gstruct84_1.X, gclass1360_2.gstruct84_1.Y + num3);
		gclass1360_2.gstruct84_0 = gclass1360_2.gstruct84_1;
		gclass1360_2.gstruct84_2 = new GStruct84(gclass1360_2.gstruct84_2.X, (480f - num3) / ((float)gclass1360_2.int_2 * 0.625f));
	}

	// Token: 0x06004368 RID: 17256 RVA: 0x000304E5 File Offset: 0x0002E6E5
	private static void smethod_1(GClass1360 gclass1360_2)
	{
		if (gclass1360_2.int_6 > 0)
		{
			gclass1360_2.int_2 = (int)((float)gclass1360_2.int_6 * 0.67277855f);
		}
	}

	// Token: 0x06004369 RID: 17257 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool KeepsChatOpen()
	{
		return true;
	}

	// Token: 0x0600436A RID: 17258 RVA: 0x00030504 File Offset: 0x0002E704
	private void method_11(object object_0)
	{
		GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_27), true);
	}

	// Token: 0x0600436B RID: 17259 RVA: 0x0003051E File Offset: 0x0002E71E
	internal override void Show()
	{
		if (this.gclass934_0.method_8() == (GEnum98)2)
		{
			GClass1187.gclass1279_0.method_22();
			this.bool_8 = true;
		}
		base.Show();
	}

	// Token: 0x0600436C RID: 17260 RVA: 0x00006E54 File Offset: 0x00005054
	protected override void SubscribeInput()
	{
	}

	// Token: 0x0600436D RID: 17261 RVA: 0x00030545 File Offset: 0x0002E745
	protected override void Dispose(bool bool_15)
	{
		this.bool_14 = true;
		this.gclass1405_1.Dispose();
		this.gclass934_0.method_35(new GDelegate85(this.method_11));
		base.Dispose(bool_15);
	}

	// Token: 0x0600436E RID: 17262 RVA: 0x00030577 File Offset: 0x0002E777
	internal override void AddSprite(GClass1360 gclass1360_2)
	{
		if (this.bool_11)
		{
			this.gclass1405_1.method_11(gclass1360_2);
			return;
		}
		base.AddSprite(gclass1360_2);
	}

	// Token: 0x0600436F RID: 17263 RVA: 0x001B3D48 File Offset: 0x001B1F48
	private void method_12()
	{
		if (this.bool_5 || this.bool_10 || this.bool_4 || this.bool_14)
		{
			return;
		}
		GClass1051 gclass = GClass1507.smethod_4();
		this.method_17(gclass);
		if (Class82.smethod_1(this.gclass934_0, gclass) && this.gclass934_0.bool_1)
		{
			if (this.gclass1367_0 == null)
			{
				this.gclass1367_0 = new GClass1367(string.Empty, 22f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 180f), GStruct84.Zero, 1f, true, GStruct88.White, false);
				this.gclass1367_0.genum275_0 = GEnum275.Centre;
				this.gclass1405_0.method_11(this.gclass1367_0);
			}
			else
			{
				this.gclass1367_0.list_0.Clear();
				this.gclass1367_0.float_2 = 1f;
				this.gclass1367_0.float_3 = 1f;
			}
			this.method_13();
			return;
		}
		if (this.bool_13 && this.gclass1367_0 == null)
		{
			this.gclass1367_0 = new GClass1367(string.Empty, 22f, new GStruct84((float)(GClass1187.gclass1433_0.method_0() / 2), 180f), GStruct84.Zero, 1f, true, GStruct88.White, false);
			this.gclass1367_0.genum275_0 = GEnum275.Centre;
			this.gclass1405_0.method_11(this.gclass1367_0);
		}
		if (this.method_19())
		{
			return;
		}
		if (this.gclass934_0.bool_1 && gclass != null)
		{
			this.method_15(gclass);
			return;
		}
		this.method_26(null, null, null);
	}

	// Token: 0x06004370 RID: 17264 RVA: 0x001B3EF8 File Offset: 0x001B20F8
	private void method_13()
	{
		try
		{
			if (!this.bool_10 && !this.bool_4 && !this.bool_14)
			{
				GClass1051 gclass = GClass1507.smethod_4();
				double? num = Class82.Get(this.gclass934_0, gclass, new Action(this.method_13));
				if (num == null)
				{
					if (Class82.HasFailed(this.gclass934_0, gclass))
					{
						if (!this.method_19())
						{
							this.method_15(gclass);
						}
					}
					else
					{
						this.gclass1367_0.SetText("Calculating performance...");
					}
				}
				else
				{
					double? nullable_ = Class82.smethod_2(this.gclass934_0, gclass, null);
					List<GClass934> list = GClass928.smethod_2(gclass.string_8, this.gclass934_0.genum149_0);
					if (this.bool_9)
					{
						if (this.method_21())
						{
							Class62.Class63 @class = this.method_14();
							this.method_20(@class, @class, num, null);
							this.string_5 = this.string_6;
						}
						this.string_2 = this.method_16(this.gclass934_0, list);
						if (this.method_21())
						{
							Class62.Class63 class2 = this.method_14();
							int? num2 = Class62.smethod_75(class2.double_0, new Action(this.method_13), new GEnum149?(this.gclass934_0.genum149_0));
							if (this.method_23(class2.double_0, class2.double_0))
							{
								return;
							}
							this.string_1 = GClass557.smethod_6(class2, class2, num2, num2);
						}
						this.method_26(num, num, nullable_);
					}
					else
					{
						double? nullable_2 = null;
						if (list != null)
						{
							foreach (GClass934 gclass2 in list)
							{
								if (gclass2 != this.gclass934_0 && gclass2.bool_1 && Class82.smethod_1(gclass2, gclass) && this.method_22(gclass2))
								{
									double? num3 = Class62.smethod_29(gclass2);
									double? num4 = (num3 != null) ? num3 : Class82.Get(gclass2, gclass, new Action(this.method_13));
									if (num4 != null || !Class82.HasFailed(gclass2, gclass))
									{
										if (num4 == null)
										{
											this.gclass1367_0.SetText("Calculating performance...");
											return;
										}
										nullable_2 = new double?((nullable_2 != null) ? Math.Max(nullable_2.Value, num4.Value) : num4.Value);
									}
								}
							}
						}
						this.string_2 = this.method_16(this.gclass934_0, list);
						Class62.Class63 class3 = this.method_14();
						Class62.Class63 class4 = Class62.smethod_36(this.gclass934_0, num);
						int? nullable_3 = Class62.smethod_75(class3.double_0, new Action(this.method_13), new GEnum149?(this.gclass934_0.genum149_0));
						int? nullable_4 = Class70.Get(class4.double_0, new Action(this.method_13), this.gclass934_0.genum149_0);
						bool flag = this.method_23(class3.double_0, class4.double_0);
						if (!this.method_19() && !flag)
						{
							this.method_20(class3, class4, num, nullable_2);
							this.string_2 = this.method_16(this.gclass934_0, list);
							this.string_1 = GClass557.smethod_6(class3, class4, nullable_3, nullable_4);
							this.method_26(num, nullable_2, nullable_);
						}
					}
				}
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "the local results table", GEnum206.Runtime);
			this.method_26(null, null, null);
		}
	}

	// Token: 0x06004371 RID: 17265 RVA: 0x001B42A8 File Offset: 0x001B24A8
	private Class62.Class63 method_14()
	{
		return Class62.smethod_38(null, null, GClass1486.gclass1494_23.GetValue() ?? string.Empty, this.gclass934_0.genum149_0);
	}

	// Token: 0x06004372 RID: 17266 RVA: 0x001B42E4 File Offset: 0x001B24E4
	private void method_15(GClass1051 gclass1051_0)
	{
		List<GClass934> list_ = GClass928.smethod_2(gclass1051_0.string_8, this.gclass934_0.genum149_0);
		this.string_2 = this.method_16(this.gclass934_0, list_);
		if (this.method_21())
		{
			Class62.Class63 @class = this.method_14();
			Class62.Class63 class63_ = this.bool_9 ? @class : Class62.smethod_36(this.gclass934_0, null);
			int? num = Class62.smethod_75(@class.double_0, null, new GEnum149?(this.gclass934_0.genum149_0));
			this.string_1 = GClass557.smethod_6(@class, class63_, num, num);
		}
		this.method_26(null, null, null);
	}

	// Token: 0x06004373 RID: 17267 RVA: 0x001B439C File Offset: 0x001B259C
	private string method_16(GClass934 gclass934_1, List<GClass934> list_2)
	{
		list_2 = (list_2 ?? new List<GClass934>());
		List<GClass934> list = list_2;
		list_2 = list_2.FindAll((GClass934 gclass934_0) => gclass934_0 == gclass934_1 || !Class62.smethod_30(gclass934_0));
		GClass934 previous = null;
		if (!this.bool_9)
		{
			using (List<GClass934>.Enumerator enumerator = list_2.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass934 gclass = enumerator.Current;
					if (gclass != gclass934_1 && gclass.bool_1 && this.method_22(gclass) && (previous == null || gclass.GetScore() > previous.GetScore()))
					{
						previous = gclass;
					}
				}
				goto IL_BF;
			}
		}
		previous = gclass934_1;
		IL_BF:
		IFormatProvider numberFormatInfo_ = GClass1187.numberFormatInfo_0;
		string text = (previous == null) ? string.Empty : (1 + list.FindAll((GClass934 gclass934_0) => gclass934_0 != previous && (this.bool_9 || gclass934_0 != gclass934_1) && (gclass934_0.GetScore() > previous.GetScore() || (gclass934_0.GetScore() == previous.GetScore() && gclass934_0.dateTime_0 < previous.dateTime_0))).Count).ToString(numberFormatInfo_);
		string text2 = (1 + list.FindAll(delegate(GClass934 gclass934_0)
		{
			if (gclass934_0 == gclass934_1)
			{
				return false;
			}
			if (!this.bool_9)
			{
				return gclass934_0.GetScore() >= gclass934_1.GetScore();
			}
			return gclass934_0.GetScore() > gclass934_1.GetScore() || (gclass934_0.GetScore() == gclass934_1.GetScore() && gclass934_0.dateTime_0 < gclass934_1.dateTime_0);
		}).Count).ToString(numberFormatInfo_);
		if (this.string_4 != null)
		{
			text = this.string_3;
			text2 = this.string_4;
		}
		else if (this.string_6 != null)
		{
			text = this.string_5;
			text2 = this.string_6;
		}
		return string.Concat(new string[]
		{
			"|rankBefore:",
			text,
			"|rankAfter:",
			text2,
			"|accuracyBefore:",
			(previous == null) ? string.Empty : ((double)previous.CalculateAccuracy() * 100.0).ToString("0.####", numberFormatInfo_),
			"|accuracyAfter:",
			((double)gclass934_1.CalculateAccuracy() * 100.0).ToString("0.####", numberFormatInfo_),
			"|maxComboBefore:",
			(previous == null) ? string.Empty : previous.int_0.ToString(numberFormatInfo_),
			"|maxComboAfter:",
			gclass934_1.int_0.ToString(numberFormatInfo_),
			"|rankedScoreBefore:",
			(previous == null) ? string.Empty : previous.GetScore().ToString(numberFormatInfo_),
			"|rankedScoreAfter:",
			gclass934_1.GetScore().ToString(numberFormatInfo_),
			"|totalScoreBefore:",
			(previous == null) ? string.Empty : previous.GetScore().ToString(numberFormatInfo_),
			"|totalScoreAfter:",
			gclass934_1.GetScore().ToString(numberFormatInfo_)
		});
	}

	// Token: 0x06004374 RID: 17268 RVA: 0x001B468C File Offset: 0x001B288C
	private void method_17(GClass1051 gclass1051_0)
	{
		if (this.bool_12)
		{
			return;
		}
		this.bool_12 = true;
		GEnum148 genum = GEnum148.Relax | GEnum148.Relax2 | GEnum148.Cinema | GEnum148.ScoreV2;
		if (this.gclass934_0.genum149_0 != GEnum149.OsuMania)
		{
			genum |= (GEnum148.Random | GEnum148.Mirror);
		}
		if (!this.bool_9 && this.gclass934_0.bool_1 && this.gclass934_0.bool_4 && !GClass516.FullyOffline && GClass1297.smethod_1(gclass1051_0, GEnum218.Top) && GClass567.smethod_0() == this.gclass934_0.genum149_0 && GClass942.smethod_3(this.gclass934_0.gclass615_0) && (this.gclass934_0.gclass615_0 & genum) == GEnum148.None && !Class62.smethod_68(this.gclass934_0))
		{
			this.bool_13 = true;
			long playScore = (long)this.gclass934_0.GetScore();
			string player = this.gclass934_0.string_1 ?? string.Empty;
			GClass1297.smethod_7(gclass1051_0, this.gclass934_0.genum149_0, null, delegate(List<string> list_0, int int_0, string string_0)
			{
				this.bool_13 = false;
				if (list_0 != null)
				{
					this.method_18(list_0, int_0, playScore, player);
				}
				this.method_12();
			});
			return;
		}
	}

	// Token: 0x06004375 RID: 17269 RVA: 0x001B47BC File Offset: 0x001B29BC
	private void method_18(List<string> list_2, int int_6, long long_0, string string_7)
	{
		string b = GClass557.smethod_2(string_7);
		int num = 0;
		long num2 = -1L;
		List<long> list = new List<long>();
		for (int i = 0; i < list_2.Count; i++)
		{
			string[] array = list_2[i].Split(new char[]
			{
				'|'
			});
			long num3;
			if (array.Length < 3 || !long.TryParse(array[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out num3))
			{
				return;
			}
			if (num == 0 && GClass557.smethod_2(array[1]) == b)
			{
				num = i + 1;
				num2 = num3;
			}
			else
			{
				list.Add(num3);
			}
		}
		IFormatProvider numberFormatInfo_ = GClass1187.numberFormatInfo_0;
		if (num > 0 && num2 >= long_)
		{
			this.string_3 = (this.string_4 = num.ToString(numberFormatInfo_));
			return;
		}
		int num4 = 1 + list.FindAll((long long_0) => long_0 >= long_).Count;
		if (num4 > list.Count && num == 0 && (int_6 > list_2.Count || list_2.Count >= 100))
		{
			return;
		}
		this.string_3 = ((num > 0) ? num.ToString(numberFormatInfo_) : string.Empty);
		this.string_4 = num4.ToString(numberFormatInfo_);
	}

	// Token: 0x06004376 RID: 17270 RVA: 0x00030595 File Offset: 0x0002E795
	private static string smethod_2(string string_7)
	{
		return (string_7 ?? string.Empty).Trim().Replace('_', ' ').ToLowerInvariant();
	}

	// Token: 0x06004377 RID: 17271 RVA: 0x001B4900 File Offset: 0x001B2B00
	private bool method_19()
	{
		if (!this.bool_13)
		{
			return false;
		}
		if (this.int_5 < 0)
		{
			this.int_5 = GClass1187.int_2;
			GClass1187.gclass621_0.method_1(new GDelegate130(this.method_12), 5050, false);
		}
		if (GClass1187.int_2 - this.int_5 >= 5000)
		{
			return false;
		}
		GClass1367 gclass = this.gclass1367_0;
		if (gclass != null)
		{
			gclass.SetText("Calculating performance...");
		}
		return true;
	}

	// Token: 0x06004378 RID: 17272 RVA: 0x001B4974 File Offset: 0x001B2B74
	private void method_20(Class62.Class63 class63_0, Class62.Class63 class63_1, double? nullable_0, double? nullable_1)
	{
		GClass557.<>c__DisplayClass55_0 CS$<>8__locals1 = new GClass557.<>c__DisplayClass55_0();
		CS$<>8__locals1.<>4__this = this;
		this.string_5 = (this.string_6 = null);
		GClass1051 gclass = GClass1507.smethod_4();
		GClass557.<>c__DisplayClass55_0 CS$<>8__locals2 = CS$<>8__locals1;
		string group;
		if (gclass != null && gclass.int_2 > 0)
		{
			string str = "#";
			int num = gclass.int_2;
			group = str + num.ToString();
		}
		else
		{
			group = this.gclass934_0.string_0;
		}
		CS$<>8__locals2.group = group;
		int num2 = GClass557.smethod_5(class63_1, (Class62.Class64 class64_0) => class64_0.gclass934_0 == CS$<>8__locals1.<>4__this.gclass934_0);
		if (num2 == 0 && nullable_0 != null)
		{
			num2 = GClass557.smethod_3(class63_1, nullable_0.Value);
		}
		int num3 = GClass557.smethod_5(class63_0, (Class62.Class64 class64_0) => GClass557.smethod_4(class64_0) == CS$<>8__locals1.group);
		if (num3 == 0 && nullable_1 != null)
		{
			num3 = GClass557.smethod_3(class63_0, nullable_1.Value);
		}
		if (num2 > 0)
		{
			IFormatProvider numberFormatInfo_ = GClass1187.numberFormatInfo_0;
			this.string_6 = num2.ToString(numberFormatInfo_);
			this.string_5 = ((num3 > 0) ? num3.ToString(numberFormatInfo_) : string.Empty);
		}
	}

	// Token: 0x06004379 RID: 17273 RVA: 0x001B4A74 File Offset: 0x001B2C74
	private static int smethod_3(Class62.Class63 class63_0, double double_0)
	{
		return 1 + class63_0.list_0.FindAll((Class62.Class64 class64_0) => !class64_0.bool_0 && class64_0.double_0 > double_0).Count;
	}

	// Token: 0x0600437A RID: 17274 RVA: 0x000305B4 File Offset: 0x0002E7B4
	private static string smethod_4(Class62.Class64 class64_0)
	{
		if (class64_0.int_0 <= 0)
		{
			return class64_0.string_0;
		}
		return "#" + class64_0.int_0.ToString();
	}

	// Token: 0x0600437B RID: 17275 RVA: 0x001B4AAC File Offset: 0x001B2CAC
	private static int smethod_5(Class62.Class63 class63_0, Predicate<Class62.Class64> predicate_0)
	{
		int num = 0;
		foreach (Class62.Class64 @class in class63_0.list_0)
		{
			if (!@class.bool_0)
			{
				num++;
				if (predicate_0(@class))
				{
					return num;
				}
			}
		}
		return 0;
	}

	// Token: 0x0600437C RID: 17276 RVA: 0x000305DB File Offset: 0x0002E7DB
	private bool method_21()
	{
		return string.Equals(this.gclass934_0.string_1 ?? string.Empty, GClass1486.gclass1494_23.GetValue() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
	}

	// Token: 0x0600437D RID: 17277 RVA: 0x0003060A File Offset: 0x0002E80A
	private bool method_22(GClass934 gclass934_1)
	{
		return gclass934_1.genum149_0 == this.gclass934_0.genum149_0 && Class62.smethod_27(gclass934_1, this.gclass934_0.string_1);
	}

	// Token: 0x0600437E RID: 17278 RVA: 0x001B4B18 File Offset: 0x001B2D18
	private bool method_23(double double_0, double double_1)
	{
		if (Class70.smethod_2(double_0, this.gclass934_0.genum149_0) && Class70.smethod_2(double_1, this.gclass934_0.genum149_0))
		{
			return false;
		}
		if (this.int_4 < 0)
		{
			this.int_4 = GClass1187.int_2;
			GClass1187.gclass621_0.method_1(new GDelegate130(this.method_13), 5050, false);
		}
		if (GClass1187.int_2 - this.int_4 >= 5000)
		{
			return false;
		}
		GClass1367 gclass = this.gclass1367_0;
		if (gclass != null)
		{
			gclass.SetText("Calculating performance...");
		}
		return true;
	}

	// Token: 0x0600437F RID: 17279 RVA: 0x001B4BAC File Offset: 0x001B2DAC
	private static string smethod_6(Class62.Class63 class63_0, Class62.Class63 class63_1, int? nullable_0, int? nullable_1)
	{
		IFormatProvider numberFormatInfo_ = GClass1187.numberFormatInfo_0;
		string text = (nullable_1 != null) ? ("|rankBefore:" + ((nullable_0 != null) ? nullable_0.Value.ToString(numberFormatInfo_) : string.Empty) + "|rankAfter:" + nullable_1.Value.ToString(numberFormatInfo_)) : string.Empty;
		return string.Concat(new string[]
		{
			text,
			"|ppBefore:",
			class63_0.double_0.ToString("0.##", numberFormatInfo_),
			"|ppAfter:",
			class63_1.double_0.ToString("0.##", numberFormatInfo_),
			"|accuracyBefore:",
			(class63_0.double_1 * 100.0).ToString("0.####", numberFormatInfo_),
			"|accuracyAfter:",
			(class63_1.double_1 * 100.0).ToString("0.####", numberFormatInfo_),
			"|maxComboBefore:",
			class63_0.int_2.ToString(numberFormatInfo_),
			"|maxComboAfter:",
			class63_1.int_2.ToString(numberFormatInfo_),
			"|rankedScoreBefore:",
			class63_0.long_1.ToString(numberFormatInfo_),
			"|rankedScoreAfter:",
			class63_1.long_1.ToString(numberFormatInfo_),
			"|totalScoreBefore:",
			class63_0.long_0.ToString(numberFormatInfo_),
			"|totalScoreAfter:",
			class63_1.long_0.ToString(numberFormatInfo_)
		});
	}

	// Token: 0x06004380 RID: 17280 RVA: 0x001B4D40 File Offset: 0x001B2F40
	private void method_24(Dictionary<string, string> dictionary_0, float float_1, int int_6, int int_7, int int_8)
	{
		GStruct88 gstruct88_ = new GStruct88(42, 48, 48);
		GStruct88 gstruct = new GStruct88(40, 40, 40);
		GStruct88 gstruct2 = new GStruct88(214, 112, 28);
		GStruct88 gstruct3 = new GStruct88(130, 130, 130);
		IFormatProvider numberFormatInfo_ = GClass1187.numberFormatInfo_0;
		string string_ = "-\n ";
		GStruct88 gstruct88_2 = gstruct3;
		GStruct88 gstruct88_3 = gstruct;
		string s;
		float num;
		if (dictionary_0.TryGetValue("ppIfFc", out s) && float.TryParse(s, NumberStyles.Float, numberFormatInfo_, out num))
		{
			float num2 = (float)Math.Round((double)num) - (float)Math.Round((double)float_1);
			string_ = num.ToString("#,0", numberFormatInfo_) + "pp\n" + ((num2 > 0f) ? ("(+" + num2.ToString("#,0", numberFormatInfo_) + "pp)") : "-");
			gstruct88_2 = ((num2 > 0f) ? GStruct88.White : gstruct3);
			gstruct88_3 = ((num2 > 0f) ? gstruct2 : gstruct);
		}
		string string_2 = "-\n ";
		GStruct88 gstruct88_4 = gstruct3;
		GStruct88 gstruct88_5 = gstruct;
		string s2;
		float num3;
		if (dictionary_0.TryGetValue("ppPeak", out s2) && float.TryParse(s2, NumberStyles.Float, numberFormatInfo_, out num3))
		{
			float num4 = (float)Math.Round((double)num3) - (float)Math.Round((double)float_1);
			string_2 = num3.ToString("#,0", numberFormatInfo_) + "pp\n" + ((num4 > 0f) ? ("(+" + num4.ToString("#,0", numberFormatInfo_) + "pp)") : "-");
			gstruct88_4 = GStruct88.White;
			gstruct88_5 = gstruct2;
		}
		this.AddSprite(new GClass1360(GClass1187.gclass1380_0, new GStruct84((float)(int_6 - 4), (float)(int_7 - 4)), 0.93f, true, new GStruct88(14, 14, 18))
		{
			gstruct84_2 = new GStruct84(124.8f, 121.6f),
			float_3 = 0f,
			list_0 = 
			{
				new GClass1413(GEnum201.Fade, 0f, 1f, int_8 + 100, int_8 + 400, (GEnum264)0)
			}
		});
		this.method_25("If FC", int_6, int_7, gstruct88_, GStruct88.White, true, int_8, "pp of this play as a full combo: its 100s and 50s kept, the misses counted as 300s");
		this.method_25(string_, int_6, int_7 + 10, gstruct88_3, gstruct88_2, false, int_8, null);
		this.method_25("Peak pp", int_6, int_7 + 34, gstruct88_, GStruct88.White, true, int_8, "The highest pp this play reached on its way");
		this.method_25(string_2, int_6, int_7 + 44, gstruct88_5, gstruct88_4, false, int_8, null);
	}

	// Token: 0x06004381 RID: 17281 RVA: 0x001B4FBC File Offset: 0x001B31BC
	private void method_25(string string_7, int int_6, int int_7, GStruct88 gstruct88_0, GStruct88 gstruct88_1, bool bool_15, int int_8, string string_8)
	{
		GClass1367 gclass = new GClass1367(string_7, bool_15 ? 9f : 11f, new GStruct84((float)int_6, (float)int_7), new GStruct84(69f, 0f), 0.95f, true, GStruct88.White, false);
		gclass.method_57(gstruct88_0);
		gclass.method_61(gstruct88_1);
		gclass.method_53(bool_15);
		gclass.float_3 = 0f;
		gclass.genum270_0 = (GEnum270)2;
		if (string_8 != null)
		{
			gclass.bool_1 = true;
			gclass.string_0 = string_8;
		}
		gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, int_8 + 200 + (int_6 + int_7 - 150) / 4, int_8 + 200 + (int_6 + int_7 - 150) * 2, (GEnum264)0));
		this.AddSprite(gclass);
	}

	// Token: 0x06004382 RID: 17282 RVA: 0x001B508C File Offset: 0x001B328C
	private void method_26(double? nullable_0, double? nullable_1, double? nullable_2)
	{
		if (this.bool_10)
		{
			return;
		}
		this.bool_10 = true;
		string text = (nullable_0 != null) ? ("|ppBefore:" + ((nullable_1 != null) ? nullable_1.Value.ToString("0.##", GClass1187.numberFormatInfo_0) : string.Empty) + "|ppAfter:" + nullable_0.Value.ToString("0.##", GClass1187.numberFormatInfo_0)) : string.Empty;
		if (nullable_0 != null && nullable_2 != null)
		{
			text = text + "|ppIfFc:" + nullable_2.Value.ToString("0.##", GClass1187.numberFormatInfo_0);
		}
		double? num = Class58.smethod_0(this.gclass934_0);
		if (num != null)
		{
			num = ((nullable_0 != null) ? new double?(Math.Max(num.Value, nullable_0.Value)) : num);
			Class62.smethod_42(this.gclass934_0, num.Value);
		}
		else
		{
			num = Class62.smethod_45(this.gclass934_0);
		}
		if (nullable_0 != null && num != null)
		{
			text = text + "|ppPeak:" + num.Value.ToString("0.##", GClass1187.numberFormatInfo_0);
		}
		string text2 = (this.string_4 != null) ? "Beatmap Ranking" : ((this.string_6 != null) ? "Top play" : "Local Ranking");
		string response = string.Concat(new string[]
		{
			"beatmapId:0\nchartId:beatmap|chartName:",
			text2,
			this.string_2,
			text,
			"\nchartId:overall|chartName:Overall Ranking",
			this.string_1,
			"\n"
		});
		GClass1187.gclass621_0.Schedule(delegate()
		{
			if (!this.bool_4 && this.gclass934_0.string_3 == null)
			{
				this.gclass934_0.string_3 = response;
				this.method_27();
			}
		}, true);
	}

	// Token: 0x06004383 RID: 17283 RVA: 0x001B5264 File Offset: 0x001B3464
	private void method_27()
	{
		GClass557.GClass1263 gclass = new GClass557.GClass1263();
		gclass.gclass557_0 = this;
		GEnum113 genum113_ = GClass1187.genum113_1;
		if (genum113_ != GEnum113.Rank && genum113_ != GEnum113.RankingVs && genum113_ - GEnum113.RankingTagCoop > 1)
		{
			this.bool_7 = false;
			this.gclass934_0.string_3 = null;
			return;
		}
		if (GClass1507.smethod_4() != null && this.gclass934_0 != null && this.gclass934_0.string_3 != null && this.gclass934_0.string_3.StartsWith("beatmapId"))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			gclass.dictionary_0 = new Dictionary<string, string>();
			this.bool_11 = true;
			try
			{
				GClass557.GStruct132 gstruct = default(GClass557.GStruct132);
				gstruct.int_2 = base.method_1();
				if (this.bool_0 && !this.bool_8 && this.bool_5)
				{
					GClass1187.gclass1279_0.method_22();
				}
				if (this.gclass1367_0 != null)
				{
					this.gclass1367_0.list_0.Clear();
					this.gclass1367_0.float_2 = 1f;
					this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, gstruct.int_2, gstruct.int_2 + 500, (GEnum264)0));
				}
				GClass1380 gclass1380_;
				switch (this.gclass934_0.genum149_0)
				{
				case GEnum149.Taiko:
					gclass1380_ = GClass1422.smethod_1("mode-taiko", (GEnum199)7, null);
					break;
				case GEnum149.CatchTheBeat:
					gclass1380_ = GClass1422.smethod_1("mode-fruits", (GEnum199)7, null);
					break;
				case GEnum149.OsuMania:
					gclass1380_ = GClass1422.smethod_1("mode-mania", (GEnum199)7, null);
					break;
				default:
					gclass1380_ = GClass1422.smethod_1("mode-osu", (GEnum199)7, null);
					break;
				}
				GClass1360 gclass2 = new GClass1360(gclass1380_, (GEnum196)8, GEnum275.Centre, (GEnum263)0, new GStruct84(100f, 230f), 0.94f, true, GStruct88.TransparentWhite, null)
				{
					float_2 = 0.8f
				};
				gclass2.list_0.Add(new GClass1413(GEnum201.Rotation, 0f, 0.1f, gstruct.int_2, gstruct.int_2 + 5000, (GEnum264)1));
				gclass2.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.1f, gstruct.int_2, gstruct.int_2 + 2000, (GEnum264)0));
				gclass2.bool_7 = true;
				this.AddSprite(gclass2);
				GStruct88 gstruct88_ = new GStruct88(42, 48, 48, 0);
				gstruct.gstruct88_1 = new GStruct88(103, 157, 17, byte.MaxValue);
				gstruct.gstruct88_2 = new GStruct88(203, 35, 18, byte.MaxValue);
				gstruct.gstruct88_0 = new GStruct88(31, 175, 231, byte.MaxValue);
				int num = 3 + (GClass1187.gclass1433_0.method_0() - 640) / 2;
				gstruct.int_1 = 170;
				gstruct.int_0 = num;
				gstruct.gclass1367_0 = null;
				new GClass1413(GEnum201.Fade, 0.78431374f, 1f, 0, 100, (GEnum264)1);
				gstruct.int_0 += 100;
				gstruct.gclass1367_0 = new GClass1367("Rank", 9f, new GStruct84((float)gstruct.int_0, (float)gstruct.int_1), new GStruct84(69f, 0f), 0.95f, true, GStruct88.White, false);
				gstruct.gclass1367_0.method_57(gstruct88_);
				gstruct.gclass1367_0.method_53(true);
				gstruct.gclass1367_0.float_3 = 0f;
				gstruct.gclass1367_0.genum270_0 = (GEnum270)2;
				gstruct.gclass1367_0.bool_1 = true;
				gstruct.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) / 4, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) * 2, (GEnum264)0));
				this.AddSprite(gstruct.gclass1367_0);
				gstruct.int_0 += 70;
				gstruct.gclass1367_0 = new GClass1367(GClass1311.smethod_0(GEnum116.RankingDialog_Accuracy), 9f, new GStruct84((float)gstruct.int_0, (float)gstruct.int_1), new GStruct84(69f, 0f), 0.95f, true, GStruct88.White, false);
				gstruct.gclass1367_0.method_57(gstruct88_);
				gstruct.gclass1367_0.method_53(true);
				gstruct.gclass1367_0.float_3 = 0f;
				gstruct.gclass1367_0.genum270_0 = (GEnum270)2;
				gstruct.gclass1367_0.bool_1 = true;
				gstruct.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) / 4, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) * 2, (GEnum264)0));
				this.AddSprite(gstruct.gclass1367_0);
				gstruct.int_0 += 70;
				gstruct.gclass1367_0 = new GClass1367("Max Combo", 9f, new GStruct84((float)gstruct.int_0, (float)gstruct.int_1), new GStruct84(69f, 0f), 0.95f, true, GStruct88.White, false);
				gstruct.gclass1367_0.method_57(gstruct88_);
				gstruct.gclass1367_0.method_53(true);
				gstruct.gclass1367_0.float_3 = 0f;
				gstruct.gclass1367_0.genum270_0 = (GEnum270)2;
				gstruct.gclass1367_0.bool_1 = true;
				gstruct.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) / 4, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) * 2, (GEnum264)0));
				this.AddSprite(gstruct.gclass1367_0);
				gstruct.int_0 += 70;
				int num2 = this.bool_10 ? 90 : 110;
				gstruct.gclass1367_0 = new GClass1367(GClass1311.smethod_0(GEnum116.RankingDialog_RankedScore), 9f, new GStruct84((float)gstruct.int_0, (float)gstruct.int_1), new GStruct84((float)(num2 - 1), 0f), 0.95f, true, GStruct88.White, false);
				gstruct.gclass1367_0.method_57(gstruct88_);
				gstruct.gclass1367_0.method_53(true);
				gstruct.gclass1367_0.float_3 = 0f;
				gstruct.gclass1367_0.genum270_0 = (GEnum270)2;
				gstruct.gclass1367_0.bool_1 = true;
				gstruct.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) / 4, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) * 2, (GEnum264)0));
				this.AddSprite(gstruct.gclass1367_0);
				gstruct.int_0 += num2;
				gstruct.gclass1367_0 = new GClass1367(GClass1311.smethod_0(GEnum116.RankingDialog_TotalScore), 9f, new GStruct84((float)gstruct.int_0, (float)gstruct.int_1), new GStruct84((float)(num2 - 1), 0f), 0.95f, true, GStruct88.White, false);
				gstruct.gclass1367_0.method_57(gstruct88_);
				gstruct.gclass1367_0.method_53(true);
				gstruct.gclass1367_0.float_3 = 0f;
				gstruct.gclass1367_0.genum270_0 = (GEnum270)2;
				gstruct.gclass1367_0.bool_1 = true;
				gstruct.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) / 4, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) * 2, (GEnum264)0));
				this.AddSprite(gstruct.gclass1367_0);
				gstruct.int_0 += num2;
				gstruct.gclass1367_0 = new GClass1367("Performance", 9f, new GStruct84((float)gstruct.int_0, (float)gstruct.int_1), new GStruct84(69f, 0f), 0.95f, true, GStruct88.White, false);
				gstruct.gclass1367_0.method_57(gstruct88_);
				gstruct.gclass1367_0.method_53(true);
				gstruct.gclass1367_0.float_3 = 0f;
				gstruct.gclass1367_0.genum270_0 = (GEnum270)2;
				gstruct.gclass1367_0.bool_1 = true;
				gstruct.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) / 4, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) * 2, (GEnum264)0));
				this.AddSprite(gstruct.gclass1367_0);
				int num3 = 310 + num2 * 2 + 70;
				int int_ = num + num3 + 10;
				int int_2 = gstruct.int_1;
				GClass1360 gclass3 = new GClass1360(GClass1187.gclass1380_0, new GStruct84((float)(num - 4), (float)(gstruct.int_1 - 4)), 0.93f, true, new GStruct88(14, 14, 18));
				gclass3.gstruct84_2 = new GStruct84((float)(num3 + 8) * 1.6f, (float)(10 + 24 * (Array.FindAll<string>(this.gclass934_0.string_3.Split(new char[]
				{
					'\n'
				}), (string string_0) => string_0.Length > 0).Length - 1) + 8) * 1.6f);
				gclass3.float_3 = 0f;
				gclass3.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, gstruct.int_2 + 100, gstruct.int_2 + 400, (GEnum264)0));
				this.AddSprite(gclass3);
				gstruct.int_1 += 10;
				string[] array = this.gclass934_0.string_3.Split(new char[]
				{
					'\n'
				});
				foreach (string text in array[0].Split(new char[]
				{
					'|'
				}))
				{
					if (text.Length != 0 && !text.Contains("error:"))
					{
						int num4 = text.IndexOf(':');
						if (num4 >= 0)
						{
							dictionary[text.Remove(num4).Trim()] = text.Substring(num4 + 1).Trim();
						}
					}
				}
				if (dictionary.ContainsKey("beatmapPlaycount"))
				{
					DateTime now = DateTime.Now;
					string arg = "unknown";
					if (!string.IsNullOrEmpty(dictionary["approvedDate"]) && DateTime.TryParse(dictionary["approvedDate"], GClass1187.numberFormatInfo_0, DateTimeStyles.None, out now))
					{
						arg = now.ToString("MMM, yyyy", GClass1187.numberFormatInfo_0);
					}
					int num5 = (int)((float)int.Parse(dictionary["beatmapPasscount"]) / (float)int.Parse(dictionary["beatmapPlaycount"]) * 100f);
					gstruct.gclass1367_0 = new GClass1367(string.Concat(new string[]
					{
						string.Format("{0} by {1}", GClass1507.smethod_4().string_13, GClass1507.smethod_4().string_12),
						"\n",
						string.Format(GClass1311.smethod_0(GEnum116.RankingDialog_PlaysSince), int.Parse(dictionary["beatmapPlaycount"]), arg),
						" | ",
						string.Format(GClass1311.smethod_0(GEnum116.RankingDialog_PassRate), num5)
					}), 14f, new GStruct84(170f, 301f), 0.951f, true, GStruct88.White);
					gstruct.gclass1367_0.method_61(new GStruct88(byte.MaxValue, byte.MaxValue, byte.MaxValue, 200));
					gstruct.gclass1367_0.genum270_0 = (GEnum270)2;
					this.AddSprite(gstruct.gclass1367_0);
				}
				GClass557.GStruct131 gstruct2 = default(GClass557.GStruct131);
				gstruct2.int_0 = 1;
				while (gstruct2.int_0 < array.Length)
				{
					GClass557.GClass1265 chartRow = new GClass557.GClass1265();
					chartRow.gclass1263_0 = gclass;
					chartRow.int_0 = gstruct2.int_0;
					string text2 = array[gstruct2.int_0];
					if (text2.Length != 0)
					{
						chartRow.gclass1263_0.dictionary_0 = new Dictionary<string, string>();
						foreach (string text3 in text2.Split(new char[]
						{
							'|'
						}))
						{
							if (text3.Length != 0)
							{
								int num6 = text3.IndexOf(':');
								if (num6 >= 0)
								{
									chartRow.gclass1263_0.dictionary_0[text3.Remove(num6).Trim()] = text3.Substring(num6 + 1).Trim();
								}
							}
						}
						if (chartRow.gclass1263_0.dictionary_0.Count != 0)
						{
							chartRow.gstruct88_0 = ((gstruct2.int_0 % 2 == 0) ? new GStruct88(20, 20, 20) : new GStruct88(40, 40, 40));
							gstruct.int_0 = num;
							chartRow.eventHandler_0 = new EventHandler(chartRow.method_0);
							chartRow.eventHandler_1 = delegate(object sender, EventArgs e)
							{
								chartRow.gclass1263_0.gclass557_0.gclass1405_1.method_15("chart" + chartRow.int_0.ToString()).ForEach(delegate(GClass1357 gclass1357_0)
								{
									gclass1357_0.method_23(0.9f, 100, (GEnum264)2);
								});
								GClass1367 gclass6 = sender as GClass1367;
								gclass6.int_8 = 0;
								gclass6.bool_21 = true;
							};
							chartRow.double_0 = 0.0;
							chartRow.double_1 = 0.0;
							chartRow.double_2 = 0.0;
							bool flag = chartRow.gclass1263_0.dictionary_0["chartId"] == "beatmap";
							if (chartRow.gclass1263_0.dictionary_0.ContainsKey("chartEndDate") && chartRow.gclass1263_0.dictionary_0["chartEndDate"].Length > 0)
							{
								int days = (DateTime.Parse(chartRow.gclass1263_0.dictionary_0["chartEndDate"], GClass1187.numberFormatInfo_0) - DateTime.Today).Days;
								int num7 = chartRow.gclass1263_0.dictionary_0["chartName"].Split(new char[]
								{
									'\n'
								}).Length;
								gstruct.gclass1367_0 = new GClass1367("(" + days.ToString() + ((days != 1) ? " days" : " day") + " left)", 8f, new GStruct84((float)(gstruct.int_0 + 2), (float)(gstruct.int_1 + (num7 + 1) * 12)), new GStruct84(95f, 0f), 0.951f, true, GStruct88.White, false);
								gstruct.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) / 4, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) * 2, (GEnum264)0));
								gstruct.gclass1367_0.float_3 = 0f;
								gstruct.gclass1367_0.genum270_0 = (GEnum270)2;
								gstruct.gclass1367_0.object_0 = "chart" + gstruct2.int_0.ToString();
								this.AddSprite(gstruct.gclass1367_0);
							}
							gstruct.gclass1367_0 = new GClass1367(chartRow.gclass1263_0.dictionary_0["chartName"] + "\n\t", 11f, new GStruct84((float)gstruct.int_0, (float)gstruct.int_1), new GStruct84(99f, 0f), 0.95f, true, GStruct88.Orange, false);
							gstruct.gclass1367_0.method_57(chartRow.gstruct88_0);
							gstruct.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) / 4, gstruct.int_2 + 200 + (gstruct.int_0 + gstruct.int_1 - 150) * 2, (GEnum264)0));
							gstruct.gclass1367_0.method_53(true);
							gstruct.gclass1367_0.float_3 = 0f;
							gstruct.gclass1367_0.genum270_0 = (GEnum270)2;
							gstruct.gclass1367_0.method_34(chartRow.eventHandler_0);
							gstruct.gclass1367_0.method_36(chartRow.eventHandler_1);
							gstruct.gclass1367_0.bool_1 = true;
							if (chartRow.gclass1263_0.dictionary_0.ContainsKey("chartUrl"))
							{
								GClass557.GClass1266 gclass4 = new GClass557.GClass1266();
								gclass4.string_0 = chartRow.gclass1263_0.dictionary_0["chartUrl"];
								gstruct.gclass1367_0.string_0 = "Click to view this ranking on the site.";
								gstruct.gclass1367_0.method_2(new EventHandler(gclass4.method_0));
							}
							if (chartRow.gclass1263_0.dictionary_0["chartId"] == "overall" && this.gclass934_0 != null && chartRow.gclass1263_0.dictionary_0.ContainsKey("onlineScoreId"))
							{
								this.gclass934_0.long_0 = long.Parse(chartRow.gclass1263_0.dictionary_0["onlineScoreId"]);
							}
							gstruct.gclass1367_0.object_0 = "chart" + gstruct2.int_0.ToString();
							this.AddSprite(gstruct.gclass1367_0);
							gstruct.int_0 += 100;
							chartRow.method_1("rank", "#{i:#,0}", 70, true, flag, ref gstruct, ref gstruct2);
							chartRow.method_1("accuracy", "{i:0.00}%", 70, false, flag, ref gstruct, ref gstruct2);
							chartRow.method_1("maxCombo", "{i:#,0}x", 70, false, flag, ref gstruct, ref gstruct2);
							chartRow.method_1("rankedScore", "{i:#,0}", num2, false, flag, ref gstruct, ref gstruct2);
							chartRow.method_1("totalScore", "{i:#,0}", num2, false, flag, ref gstruct, ref gstruct2);
							chartRow.method_1("pp", "{i:#,0}pp", 70, false, flag, ref gstruct, ref gstruct2);
							if (this.bool_10 && flag)
							{
								this.method_24(chartRow.gclass1263_0.dictionary_0, (float)chartRow.double_0, int_, int_2, gstruct.int_2);
							}
							gstruct.int_1 += 24;
						}
					}
					gstruct2.int_0++;
				}
			}
			catch (Exception exception_)
			{
				GClass1233.smethod_4("An error occurred when displaying the new ranking screen!\nThis has been reported and will be fixed soon!", GStruct88.Red, 5000, null);
				GClass1274 gclass5 = new GClass1274(exception_);
				string text4 = "response: \"" + this.gclass934_0.string_3 + "\"\n";
				if (dictionary != null)
				{
					foreach (KeyValuePair<string, string> keyValuePair in dictionary)
					{
						text4 = string.Concat(new string[]
						{
							text4,
							keyValuePair.Key,
							" - ",
							keyValuePair.Value,
							"\n"
						});
					}
				}
				text4 += "\n\n";
				if (gclass.dictionary_0 != null)
				{
					foreach (KeyValuePair<string, string> keyValuePair2 in gclass.dictionary_0)
					{
						text4 = string.Concat(new string[]
						{
							text4,
							keyValuePair2.Key,
							" - ",
							keyValuePair2.Value,
							"\n"
						});
					}
				}
				gclass5.string_0 = text4;
				GClass1275.smethod_0(gclass5);
			}
			finally
			{
				this.bool_11 = false;
			}
			this.gclass934_0.string_3 = null;
			return;
		}
		this.bool_7 = false;
	}

	// Token: 0x06004384 RID: 17284 RVA: 0x001B675C File Offset: 0x001B495C
	internal override void Close(bool bool_15 = false)
	{
		if (!this.bool_0)
		{
			return;
		}
		foreach (GClass1357 gclass in this.gclass1405_1.list_2)
		{
			GClass1360 gclass2 = (GClass1360)gclass;
			gclass2.method_15(120, (GEnum264)0, 0);
			gclass2.bool_1 = false;
			gclass2.bool_0 = false;
		}
		if (this.gclass934_0 != null)
		{
			this.gclass934_0.string_3 = null;
		}
		if (this.bool_5)
		{
			if (this.gclass1352_0 != null && this.gclass1352_0.method_3() && !GClass1507.smethod_4().bool_19)
			{
				GClass1507.smethod_4().bool_19 = true;
				GClass1298 gclass3 = new GClass1298(string.Format(GClass1285.smethod_23(), GClass1486.gclass1494_23, GClass1486.gclass1276_0.method_0(GEnum180.Hashed), GClass1507.smethod_4().int_3), Array.Empty<object>());
				gclass3.method_8(new GClass1298.GDelegate105(GClass557.GClass1264.rankingDialogCallbacks.method_1));
				gclass3.Start();
			}
			if (GClass1187.gclass1279_0.list_0 != null)
			{
				GClass1187.gclass1279_0.method_23(true);
				if (this.gclass1405_0 != null)
				{
					foreach (GClass1360 gclass1357_ in GClass1187.gclass1279_0.list_0)
					{
						this.gclass1405_0.Remove(gclass1357_);
					}
				}
				if (this.gclass1405_0 != null)
				{
					this.gclass1405_0.method_19<GClass1360>(GClass1187.gclass1279_0.list_0);
				}
			}
		}
		if (this.int_0 > -1)
		{
			if (this.gclass1352_1.method_3())
			{
				GClass928.smethod_19(this.gclass934_0, true);
			}
			Class62.smethod_28(this.gclass934_0);
			GClass928.smethod_4(this.gclass934_0, false, true);
		}
		base.Close(bool_15);
	}

	// Token: 0x06004385 RID: 17285 RVA: 0x001B6938 File Offset: 0x001B4B38
	protected void method_28(object sender, EventArgs e)
	{
		this.int_2 = ((GClass1360)sender2).int_0;
		foreach (GClass1360 gclass in this.gclass1360_1)
		{
			if (gclass.int_0 > this.int_2)
			{
				gclass.object_0 = GStruct88.Black;
			}
			else
			{
				gclass.object_0 = GStruct88.YellowGreen;
			}
			if (gclass.float_2 > 1f)
			{
				gclass.list_0.Add(new GClass1413(GEnum201.Scale, gclass.float_2, 1f, GClass1187.int_2, GClass1187.int_2 + 500, (GEnum264)0));
			}
		}
		string text = string.Concat(new string[]
		{
			"Vote (",
			this.int_2.ToString(),
			" star",
			(this.int_2 > 1) ? "s" : string.Empty,
			")"
		});
		if (this.gclass1349_0 == null)
		{
			this.gclass1349_0 = new GClass1349(text, new GStruct84(this.gclass1360_1[9].gstruct84_1.X + 32f, this.gclass1360_1[0].gstruct84_1.Y - 11f), new GStruct84(140f, 24f), 0.98f, GStruct88.YellowGreen, delegate(object sender, EventArgs e)
			{
				GClass1298 gclass2 = new GClass1298(string.Concat(new string[]
				{
					GClass526.string_2,
					"/web/osu-rate.php?u=",
					GClass1486.gclass1494_23,
					"&p=",
					GClass1486.gclass1276_0.method_0(GEnum180.Hashed),
					"&c=",
					GClass1507.smethod_4().string_8,
					"&v=",
					this.int_2.ToString()
				}), Array.Empty<object>());
				gclass2.method_8(new GClass1298.GDelegate105(this.method_29));
				this.bool_6 = false;
				foreach (GClass1360 gclass3 in this.gclass1360_1)
				{
					gclass3.bool_1 = false;
					if (gclass3.int_0 > this.int_2)
					{
						gclass3.method_38(GStruct88.Black, 500, false, (GEnum264)0);
					}
					else
					{
						gclass3.method_38(GStruct88.YellowGreen, 500, false, (GEnum264)0);
					}
					if (gclass3.float_2 > 1f)
					{
						gclass3.list_0.Add(new GClass1413(GEnum201.Scale, gclass3.float_2, 1f, GClass1187.int_2, GClass1187.int_2 + 500, (GEnum264)0));
					}
				}
				this.gclass1367_1.SetText(GClass1311.smethod_0(GEnum116.RankingDialog_SendingRating));
				this.gclass1349_0.Hide();
				gclass2.Start();
			}, true, false, null, true);
			this.gclass1405_0.method_13<GClass1360>(this.gclass1349_0.list_0);
			this.gclass1405_0.method_13<GClass1360>(this.gclass1349_0.list_0);
		}
		else
		{
			this.gclass1349_0.gclass1367_0.SetText(text);
		}
		this.gclass1349_0.list_0.ForEach(new Action<GClass1360>(GClass557.GClass1264.rankingDialogCallbacks.method_2));
	}

	// Token: 0x06004386 RID: 17286 RVA: 0x00030632 File Offset: 0x0002E832
	internal override bool OnKeyDown(GEnum104 genum104_0)
	{
		if (this.bool_0 && !GClass1328.smethod_3())
		{
			if (genum104_0 == GEnum104.Enter || genum104_0 == GEnum104.Escape)
			{
				this.Close(false);
			}
			return true;
		}
		return false;
	}

	// Token: 0x06004387 RID: 17287 RVA: 0x001B6B04 File Offset: 0x001B4D04
	protected void method_29(GClass1298 gclass1298_0, Exception exception_0)
	{
		if (exception_0 == null)
		{
			string text = gclass1298_0.method_11();
			if (text.IndexOf('\n') > 0)
			{
				text = text.Substring(text.IndexOf('\n') + 1);
			}
			this.gclass1367_1.SetText(string.Format(GClass1311.smethod_0(GEnum116.RankingDialog_RatingResult), text));
			this.method_31(float.Parse(text, GClass1187.numberFormatInfo_0));
		}
	}

	// Token: 0x06004388 RID: 17288 RVA: 0x001B6B64 File Offset: 0x001B4D64
	public override void Update()
	{
		if (this.bool_0 && this.bool_7 && this.bool_5)
		{
			if (this.gclass934_0.int_3 > 0)
			{
				this.gclass1367_0.SetText(string.Format(GClass1311.smethod_0(GEnum116.RankingDialog_OnlineRanking), this.gclass934_0.int_3));
				this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Scale, 1f, 1.1f, GClass1187.int_2, GClass1187.int_2 + 100, (GEnum264)1));
				this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Scale, 1.1f, 1f, GClass1187.int_2 + 100, GClass1187.int_2 + 200, (GEnum264)2));
				this.gclass1367_0.method_61(GStruct88.YellowGreen);
			}
			else
			{
				this.gclass1367_0.SetText(GClass1311.smethod_0(GEnum116.RankingDialog_OnlineRankingHigherPrevious));
				this.gclass1367_0.method_39(GStruct88.OrangeRed, 400);
				this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Rotation, 0f, 0.1f, GClass1187.int_2, GClass1187.int_2 + 50, (GEnum264)0));
				this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Rotation, 0.1f, -0.1f, GClass1187.int_2 + 50, GClass1187.int_2 + 150, (GEnum264)0));
				this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Rotation, -0.1f, 0f, GClass1187.int_2 + 150, GClass1187.int_2 + 200, (GEnum264)0));
			}
			if (!this.bool_8)
			{
				GClass1187.gclass1279_0.method_22();
				this.bool_8 = true;
			}
			this.bool_7 = false;
		}
		if (!this.bool_6)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < 10; i++)
		{
			if (this.gclass1360_1[i].IsHovered())
			{
				num = i;
			}
		}
		for (int j = 0; j < 10; j++)
		{
			this.gclass1360_1[j].method_38((j <= num) ? GStruct88.White : ((this.gclass1360_1[j].object_0 == null) ? new GStruct88(35, 162, byte.MaxValue) : ((GStruct88)this.gclass1360_1[j].object_0)), 100, false, (GEnum264)0);
		}
	}

	// Token: 0x06004389 RID: 17289 RVA: 0x001B6DB0 File Offset: 0x001B4FB0
	protected void method_30(GClass1298 gclass1298_0, Exception exception_0)
	{
		if (exception_0 != null)
		{
			return;
		}
		string[] array = gclass1298_0.method_11().Split(new char[]
		{
			'\n'
		});
		int num = base.method_1();
		this.bool_6 = (array[0] == "ok");
		if (this.bool_6 && this.gclass934_0.genum149_0 == GClass1507.smethod_4().method_2())
		{
			this.gclass1367_1.SetText(GClass1311.smethod_0(GEnum116.RankingDialog_RatingSuggestion));
			for (int i = 0; i < 10; i++)
			{
				this.gclass1360_1[i].method_2(new EventHandler(this.method_28));
				this.gclass1360_1[i].method_38(new GStruct88(66, 173, byte.MaxValue, byte.MaxValue), 100, false, (GEnum264)0);
				this.gclass1360_1[i].list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num + i * 50, num + i * 200, (GEnum264)1));
				this.gclass1360_1[i].bool_1 = true;
				GClass1413 gclass = new GClass1413(GEnum201.Scale, 1f, 1.5f, 0, 300, (GEnum264)0);
				gclass.genum264_0 = (GEnum264)1;
				this.gclass1360_1[i].gclass1413_1 = gclass;
			}
			return;
		}
		this.gclass1367_1.SetText("Rating is not available ");
		string a = array[0];
		if (!(a == "alreadyvoted") && !(a == "owner"))
		{
			if (!(a == "auth fail"))
			{
				if (!(a == "no exist"))
				{
					if (a == "not ranked")
					{
						GClass1367 gclass2 = this.gclass1367_1;
						gclass2.SetText(gclass2.GetText() + "because this beatmap is not a ranked map.");
					}
				}
				else
				{
					GClass1367 gclass3 = this.gclass1367_1;
					gclass3.SetText(gclass3.GetText() + "because this beatmap has not been submitted yet.");
				}
			}
			else
			{
				GClass1367 gclass4 = this.gclass1367_1;
				gclass4.SetText(gclass4.GetText() + "because you are not logged in.");
			}
		}
		if (array.Length > 1)
		{
			this.gclass1367_1.SetText("This map has an average rating of ");
			float num2 = float.Parse(array[1], GClass1187.numberFormatInfo_0);
			this.method_31(num2);
			GClass1367 gclass5 = this.gclass1367_1;
			gclass5.SetText(gclass5.GetText() + Math.Round((double)num2, 2).ToString());
		}
		this.gclass1367_1.method_61(GStruct88.OrangeRed);
	}

	// Token: 0x0600438A RID: 17290 RVA: 0x001B7004 File Offset: 0x001B5204
	private void method_31(float float_1)
	{
		int num = base.method_1();
		for (int i = 0; i < 10; i++)
		{
			if (float_1 > (float)i)
			{
				GStruct88 gstruct = new GStruct88(253, 222, 48, byte.MaxValue);
				this.gclass1360_1[i].float_3 = 0f;
				if (float_1 < (float)(i + 1))
				{
					gstruct = new GStruct88(253, 183, 43, byte.MaxValue);
					this.gclass1360_1[i].list_0.Add(new GClass1413(GEnum201.Fade, 0f, float_1 - (float)((int)float_1), num + i * 50, num + i * 200, (GEnum264)1));
				}
				else
				{
					this.gclass1360_1[i].list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, num + i * 50, num + i * 200, (GEnum264)1));
				}
				this.gclass1360_1[i].list_0.Add(new GClass1413(GEnum201.Scale, 1.5f, 1f, num + i * 50, num + i * 200, (GEnum264)1));
				if (this.gclass1360_1[i].bool_3)
				{
					this.gclass1360_1[i].method_38(gstruct, 100, false, (GEnum264)0);
				}
				else
				{
					this.gclass1360_1[i].gstruct88_0 = gstruct;
				}
			}
			else if (this.gclass1360_1[i].bool_3)
			{
				this.gclass1360_1[i].method_15(100, (GEnum264)0, 0);
			}
			else
			{
				this.gclass1360_1[i].gstruct88_0 = GStruct88.TransparentWhite;
				this.gclass1360_1[i].float_3 = 1f;
				this.gclass1360_1[i].int_3 = 0;
			}
		}
	}

	// Token: 0x0600438B RID: 17291 RVA: 0x00030657 File Offset: 0x0002E857
	internal static string smethod_7(int int_6, ref GClass557.GStruct133 gstruct133_0)
	{
		return gstruct133_0.string_0.Replace("i", int_6.ToString());
	}

	// Token: 0x04003158 RID: 12632
	private readonly GClass1352 gclass1352_0;

	// Token: 0x04003159 RID: 12633
	private readonly int int_0;

	// Token: 0x0400315A RID: 12634
	private GClass1367 gclass1367_0;

	// Token: 0x0400315B RID: 12635
	private readonly bool bool_5;

	// Token: 0x0400315C RID: 12636
	private readonly GClass1367 gclass1367_1;

	// Token: 0x0400315D RID: 12637
	private readonly GClass934 gclass934_0;

	// Token: 0x0400315E RID: 12638
	private readonly GClass1360[] gclass1360_1 = new GClass1360[10];

	// Token: 0x0400315F RID: 12639
	private readonly int int_1;

	// Token: 0x04003160 RID: 12640
	private bool bool_6;

	// Token: 0x04003161 RID: 12641
	internal GClass1352 gclass1352_1;

	// Token: 0x04003162 RID: 12642
	private bool bool_7;

	// Token: 0x04003163 RID: 12643
	private GClass1349 gclass1349_0;

	// Token: 0x04003164 RID: 12644
	private int int_2 = -1;

	// Token: 0x04003165 RID: 12645
	private bool bool_8;

	// Token: 0x04003166 RID: 12646
	private readonly bool bool_9;

	// Token: 0x04003167 RID: 12647
	private bool bool_10;

	// Token: 0x04003168 RID: 12648
	internal readonly GClass1405 gclass1405_1 = new GClass1405(true)
	{
		bool_1 = false
	};

	// Token: 0x04003169 RID: 12649
	private bool bool_11;

	// Token: 0x0400316A RID: 12650
	private string string_1 = string.Empty;

	// Token: 0x0400316B RID: 12651
	private string string_2 = string.Empty;

	// Token: 0x0400316C RID: 12652
	private const int int_3 = 5000;

	// Token: 0x0400316D RID: 12653
	private int int_4 = -1;

	// Token: 0x0400316E RID: 12654
	private bool bool_12;

	// Token: 0x0400316F RID: 12655
	private bool bool_13;

	// Token: 0x04003170 RID: 12656
	private int int_5 = -1;

	// Token: 0x04003171 RID: 12657
	private string string_3;

	// Token: 0x04003172 RID: 12658
	private string string_4;

	// Token: 0x04003173 RID: 12659
	private string string_5;

	// Token: 0x04003174 RID: 12660
	private string string_6;

	// Token: 0x04003175 RID: 12661
	private bool bool_14;

	// Token: 0x0200094F RID: 2383
	public sealed class GClass1263
	{
		// Token: 0x04003176 RID: 12662
		public GClass557 gclass557_0;

		// Token: 0x04003177 RID: 12663
		public Dictionary<string, string> dictionary_0;
	}

	// Token: 0x02000950 RID: 2384
	[Serializable]
	public sealed class GClass1264
	{
		// Token: 0x0600438E RID: 17294 RVA: 0x00030670 File Offset: 0x0002E870
		internal void method_0(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_23(1f, 100, (GEnum264)1);
		}

		// Token: 0x0600438F RID: 17295 RVA: 0x001B72F0 File Offset: 0x001B54F0
		internal void method_1(GClass1298 gclass1298_0, Exception exception_0)
		{
			string text = gclass1298_0.method_11();
			if (!string.IsNullOrEmpty(text))
			{
				GClass1233.smethod_1(text, 2000, (GEnum197)0);
				return;
			}
			GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.RankingDialog_OnlineFavouriteAdded), 1000, (GEnum197)0);
		}

		// Token: 0x06004390 RID: 17296 RVA: 0x00030680 File Offset: 0x0002E880
		internal void method_2(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_39(GStruct88.White, 500);
		}

		// Token: 0x04003178 RID: 12664
		public static readonly GClass557.GClass1264 rankingDialogCallbacks = new GClass557.GClass1264();

		// Token: 0x04003179 RID: 12665
		public static Action<GClass1357> action;

		// Token: 0x0400317A RID: 12666
		public static Action<GClass1357> action2;

		// Token: 0x0400317B RID: 12667
		public static GClass1298.GDelegate105 requestCompletedHandler;

		// Token: 0x0400317C RID: 12668
		public static Action<GClass1360> action3;
	}

	// Token: 0x02000951 RID: 2385
	[StructLayout(LayoutKind.Auto)]
	public struct GStruct131
	{
		// Token: 0x0400317D RID: 12669
		public int int_0;
	}

	// Token: 0x02000952 RID: 2386
	[StructLayout(LayoutKind.Auto)]
	public struct GStruct132
	{
		// Token: 0x0400317E RID: 12670
		public GClass1367 gclass1367_0;

		// Token: 0x0400317F RID: 12671
		public int int_0;

		// Token: 0x04003180 RID: 12672
		public int int_1;

		// Token: 0x04003181 RID: 12673
		public GStruct88 gstruct88_0;

		// Token: 0x04003182 RID: 12674
		public int int_2;

		// Token: 0x04003183 RID: 12675
		public GStruct88 gstruct88_1;

		// Token: 0x04003184 RID: 12676
		public GStruct88 gstruct88_2;
	}

	// Token: 0x02000953 RID: 2387
	public sealed class GClass1265
	{
		// Token: 0x06004393 RID: 17299 RVA: 0x001B7330 File Offset: 0x001B5530
		internal void method_0(object sender, EventArgs e)
		{
			this.gclass1263_0.gclass557_0.gclass1405_1.method_15("chart" + this.int_0.ToString()).ForEach(new Action<GClass1357>(GClass557.GClass1264.rankingDialogCallbacks.method_0));
			GClass1367 gclass = sender as GClass1367;
			gclass.int_8 = 1;
			gclass.method_59(GStruct88.White);
			gclass.bool_21 = true;
		}

		// Token: 0x06004394 RID: 17300 RVA: 0x001B739C File Offset: 0x001B559C
		internal void method_1(string string_0, string string_1, int int_1, bool bool_0, bool bool_1, ref GClass557.GStruct132 gstruct132_0, ref GClass557.GStruct131 gstruct131_0)
		{
			GClass557.GStruct133 gstruct = default(GClass557.GStruct133);
			gstruct.string_0 = string_1;
			if (this.gclass1263_0.dictionary_0.ContainsKey(string_0 + "After"))
			{
				bool flag = double.TryParse(this.gclass1263_0.dictionary_0[string_0 + "After"], NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, GClass1187.numberFormatInfo_0, out this.double_0);
				bool flag2 = double.TryParse(this.gclass1263_0.dictionary_0[string_0 + "Before"], NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, GClass1187.numberFormatInfo_0, out this.double_1);
				bool flag3 = (string_0 == "pp" && flag2) || this.double_1 > 0.0;
				bool flag4 = (string_0 == "pp" && flag) || this.double_0 > 0.0;
				int digits = (string_0 == "accuracy") ? 2 : 0;
				this.double_2 = Math.Round(this.double_0, digits) - Math.Round(this.double_1, digits);
				this.double_2 = Math.Round(this.double_2, digits);
				bool flag5 = bool_0 ? (this.double_2 < 0.0) : (this.double_2 > 0.0);
				if (!flag3 && flag4)
				{
					gstruct132_0.gclass1367_0 = new GClass1367(string.Format(GClass557.smethod_7(0, ref gstruct), this.double_0) + "\n" + ((!flag3) ? "new!" : "-"), 11f, new GStruct84((float)gstruct132_0.int_0, (float)gstruct132_0.int_1), new GStruct84((float)(int_1 - 1), 0f), 0.95f, true, GStruct88.White, this.double_2 != 0.0);
					gstruct132_0.gclass1367_0.method_57((this.double_2 == 0.0) ? this.gstruct88_0 : gstruct132_0.gstruct88_0);
					gstruct132_0.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, gstruct132_0.int_2 + 200 + (gstruct132_0.int_0 + gstruct132_0.int_1 - 150) / 4, gstruct132_0.int_2 + 200 + (gstruct132_0.int_0 + gstruct132_0.int_1 - 150) * 2, (GEnum264)0));
					gstruct132_0.gclass1367_0.float_3 = 0f;
					gstruct132_0.gclass1367_0.genum270_0 = (GEnum270)2;
					gstruct132_0.gclass1367_0.method_34(this.eventHandler_0);
					gstruct132_0.gclass1367_0.method_36(this.eventHandler_1);
					gstruct132_0.gclass1367_0.object_0 = "chart" + gstruct131_0.int_0.ToString();
					gstruct132_0.gclass1367_0.bool_1 = true;
					this.gclass1263_0.gclass557_0.AddSprite(gstruct132_0.gclass1367_0);
				}
				else if (!flag5 && bool_1 && !this.gclass1263_0.gclass557_0.bool_9)
				{
					gstruct132_0.gclass1367_0 = new GClass1367(string.Format("your best: " + (flag3 ? GClass557.smethod_7(0, ref gstruct) : "-"), this.double_1), 8f, new GStruct84((float)(gstruct132_0.int_0 + 2), (float)(gstruct132_0.int_1 + 12)), new GStruct84((float)(int_1 - 1 - 4), 0f), 0.951f, true, GStruct88.White, false);
					gstruct132_0.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, gstruct132_0.int_2 + 200 + (gstruct132_0.int_0 + gstruct132_0.int_1 - 150) / 4, gstruct132_0.int_2 + 200 + (gstruct132_0.int_0 + gstruct132_0.int_1 - 150) * 2, (GEnum264)0));
					gstruct132_0.gclass1367_0.float_3 = 0f;
					gstruct132_0.gclass1367_0.genum270_0 = (GEnum270)2;
					gstruct132_0.gclass1367_0.object_0 = "chart" + gstruct131_0.int_0.ToString();
					this.gclass1263_0.gclass557_0.AddSprite(gstruct132_0.gclass1367_0);
					gstruct132_0.gclass1367_0 = new GClass1367(string.Format((flag4 ? GClass557.smethod_7(0, ref gstruct) : "-") + "\n\t", this.double_0), 11f, new GStruct84((float)gstruct132_0.int_0, (float)gstruct132_0.int_1), new GStruct84((float)(int_1 - 1), 0f), 0.95f, true, GStruct88.White, false);
					gstruct132_0.gclass1367_0.method_57(this.gstruct88_0);
					gstruct132_0.gclass1367_0.method_61(GStruct88.Gray);
					gstruct132_0.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, gstruct132_0.int_2 + 200 + (gstruct132_0.int_0 + gstruct132_0.int_1 - 150) / 4, gstruct132_0.int_2 + 200 + (gstruct132_0.int_0 + gstruct132_0.int_1 - 150) * 2, (GEnum264)0));
					gstruct132_0.gclass1367_0.float_3 = 0f;
					gstruct132_0.gclass1367_0.genum270_0 = (GEnum270)2;
					gstruct132_0.gclass1367_0.method_34(this.eventHandler_0);
					gstruct132_0.gclass1367_0.method_36(this.eventHandler_1);
					gstruct132_0.gclass1367_0.object_0 = "chart" + gstruct131_0.int_0.ToString();
					gstruct132_0.gclass1367_0.bool_1 = true;
					this.gclass1263_0.gclass557_0.AddSprite(gstruct132_0.gclass1367_0);
				}
				else
				{
					gstruct132_0.gclass1367_0 = new GClass1367(string.Format(GClass557.smethod_7(0, ref gstruct) + "\n" + ((this.double_2 != 0.0) ? ("({1}" + GClass557.smethod_7(2, ref gstruct) + ")") : "-"), this.double_0, flag5 ? "+" : "-", Math.Abs(this.double_2)), 11f, new GStruct84((float)gstruct132_0.int_0, (float)gstruct132_0.int_1), new GStruct84((float)(int_1 - 1), 0f), 0.95f, true, GStruct88.White, false);
					gstruct132_0.gclass1367_0.method_57((this.double_2 == 0.0) ? this.gstruct88_0 : (flag5 ? gstruct132_0.gstruct88_1 : gstruct132_0.gstruct88_2));
					gstruct132_0.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, gstruct132_0.int_2 + 200 + (gstruct132_0.int_0 + gstruct132_0.int_1 - 150) / 4, gstruct132_0.int_2 + 200 + (gstruct132_0.int_0 + gstruct132_0.int_1 - 150) * 2, (GEnum264)0));
					gstruct132_0.gclass1367_0.float_3 = 0f;
					gstruct132_0.gclass1367_0.genum270_0 = (GEnum270)2;
					gstruct132_0.gclass1367_0.method_34(this.eventHandler_0);
					gstruct132_0.gclass1367_0.method_36(this.eventHandler_1);
					gstruct132_0.gclass1367_0.object_0 = "chart" + gstruct131_0.int_0.ToString();
					gstruct132_0.gclass1367_0.bool_1 = true;
					this.gclass1263_0.gclass557_0.AddSprite(gstruct132_0.gclass1367_0);
				}
			}
			else
			{
				gstruct132_0.gclass1367_0 = new GClass1367("-\n ", 11f, new GStruct84((float)gstruct132_0.int_0, (float)gstruct132_0.int_1), new GStruct84((float)(int_1 - 1), 0f), 0.95f, true, GStruct88.White, false);
				gstruct132_0.gclass1367_0.method_57(this.gstruct88_0);
				gstruct132_0.gclass1367_0.method_61(GStruct88.Gray);
				gstruct132_0.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, gstruct132_0.int_2 + 200 + (gstruct132_0.int_0 + gstruct132_0.int_1 - 150) / 4, gstruct132_0.int_2 + 200 + (gstruct132_0.int_0 + gstruct132_0.int_1 - 150) * 2, (GEnum264)0));
				gstruct132_0.gclass1367_0.float_3 = 0f;
				gstruct132_0.gclass1367_0.genum270_0 = (GEnum270)2;
				gstruct132_0.gclass1367_0.method_34(this.eventHandler_0);
				gstruct132_0.gclass1367_0.method_36(this.eventHandler_1);
				gstruct132_0.gclass1367_0.object_0 = "chart" + gstruct131_0.int_0.ToString();
				gstruct132_0.gclass1367_0.bool_1 = true;
				this.gclass1263_0.gclass557_0.AddSprite(gstruct132_0.gclass1367_0);
			}
			string a;
			if (string_0 == "pp" && this.gclass1263_0.dictionary_0.TryGetValue("chartId", out a) && a == "beatmap" && !this.gclass1263_0.dictionary_0.ContainsKey("ppAfter"))
			{
				GClass934 gclass934_ = this.gclass1263_0.gclass557_0.gclass934_0;
				gstruct132_0.gclass1367_0.string_0 = ((!gclass934_.bool_1) ? "A failed play gives no pp." : "The pp of this play could not be worked out.");
			}
			gstruct132_0.int_0 += int_1;
		}

		// Token: 0x06004395 RID: 17301 RVA: 0x001B7D58 File Offset: 0x001B5F58
		internal void method_2(string string_0, int int_1, GStruct88 gstruct88_1, GStruct88 gstruct88_2, ref GClass557.GStruct132 gstruct132_0, ref GClass557.GStruct131 gstruct131_0)
		{
			gstruct132_0.gclass1367_0 = new GClass1367(string_0, 11f, new GStruct84((float)gstruct132_0.int_0, (float)gstruct132_0.int_1), new GStruct84((float)(int_1 - 1), 0f), 0.95f, true, GStruct88.White, false);
			gstruct132_0.gclass1367_0.method_57(gstruct88_1);
			gstruct132_0.gclass1367_0.method_61(gstruct88_2);
			gstruct132_0.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, gstruct132_0.int_2 + 200 + (gstruct132_0.int_0 + gstruct132_0.int_1 - 150) / 4, gstruct132_0.int_2 + 200 + (gstruct132_0.int_0 + gstruct132_0.int_1 - 150) * 2, (GEnum264)0));
			gstruct132_0.gclass1367_0.float_3 = 0f;
			gstruct132_0.gclass1367_0.genum270_0 = (GEnum270)2;
			gstruct132_0.gclass1367_0.method_34(this.eventHandler_0);
			gstruct132_0.gclass1367_0.method_36(this.eventHandler_1);
			gstruct132_0.gclass1367_0.object_0 = "chart" + gstruct131_0.int_0.ToString();
			gstruct132_0.gclass1367_0.bool_1 = true;
			this.gclass1263_0.gclass557_0.AddSprite(gstruct132_0.gclass1367_0);
			gstruct132_0.int_0 += int_1;
		}

		// Token: 0x04003185 RID: 12677
		public int int_0;

		// Token: 0x04003186 RID: 12678
		public double double_0;

		// Token: 0x04003187 RID: 12679
		public double double_1;

		// Token: 0x04003188 RID: 12680
		public double double_2;

		// Token: 0x04003189 RID: 12681
		public GStruct88 gstruct88_0;

		// Token: 0x0400318A RID: 12682
		public EventHandler eventHandler_0;

		// Token: 0x0400318B RID: 12683
		public EventHandler eventHandler_1;

		// Token: 0x0400318C RID: 12684
		public GClass557.GClass1263 gclass1263_0;
	}

	// Token: 0x02000954 RID: 2388
	public sealed class GClass1266
	{
		// Token: 0x06004397 RID: 17303 RVA: 0x0003069E File Offset: 0x0002E89E
		internal void method_0(object sender, EventArgs e)
		{
			GClass1187.smethod_52(this.string_0);
		}

		// Token: 0x0400318D RID: 12685
		public string string_0;
	}

	// Token: 0x02000955 RID: 2389
	[StructLayout(LayoutKind.Auto)]
	public struct GStruct133
	{
		// Token: 0x0400318E RID: 12686
		public string string_0;
	}
}
