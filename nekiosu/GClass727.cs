using System;
using System.Collections.Generic;

// Token: 0x020007B5 RID: 1973
public sealed class GClass727 : GClass722
{
	// Token: 0x0600398A RID: 14730 RVA: 0x00029BC7 File Offset: 0x00027DC7
	internal GClass727(GClass567 gclass567_1) : base(gclass567_1)
	{
	}

	// Token: 0x0600398B RID: 14731 RVA: 0x00029BF1 File Offset: 0x00027DF1
	internal override GStruct84 GetScoreboardPosition()
	{
		return new GStruct84(0f, 100f);
	}

	// Token: 0x0600398C RID: 14732 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool ShouldShowBeatmapMessages()
	{
		return true;
	}

	// Token: 0x0600398D RID: 14733 RVA: 0x00029C02 File Offset: 0x00027E02
	internal override GStruct84 GetReplayCursorPosition()
	{
		if (this.gclass1362_0 != null)
		{
			return new GStruct84(this.gclass1362_0.gstruct84_1.X, 9999f);
		}
		return base.GetReplayCursorPosition();
	}

	// Token: 0x0600398E RID: 14734 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool ShouldShowScoreboard()
	{
		return true;
	}

	// Token: 0x0600398F RID: 14735 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool AllowsScoreSubmission()
	{
		return true;
	}

	// Token: 0x06003990 RID: 14736 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CanResumeWithoutCursorClick()
	{
		return true;
	}

	// Token: 0x06003991 RID: 14737 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool Method5894()
	{
		return false;
	}

	// Token: 0x06003992 RID: 14738 RVA: 0x0002690E File Offset: 0x00024B0E
	internal override bool ShouldHideCursor()
	{
		return GClass567.bool_7 || base.ShouldHideCursor() || GClass1328.smethod_0();
	}

	// Token: 0x06003993 RID: 14739 RVA: 0x0017FC70 File Offset: 0x0017DE70
	internal override bool AreAllObjectsJudged()
	{
		return this.gclass934_0.GetJudgementCount() == this.gclass1095_0.list_3.FindAll((GClass1056 gclass1056_0) => !(gclass1056_0 is GClass1073)).Count;
	}

	// Token: 0x06003994 RID: 14740 RVA: 0x00029C2D File Offset: 0x00027E2D
	internal override bool CapturesCursor()
	{
		return GClass567.bool_10 || base.CapturesCursor();
	}

	// Token: 0x06003995 RID: 14741 RVA: 0x0017FCC0 File Offset: 0x0017DEC0
	internal override void InitializeHealthDrain()
	{
		this.int_1 = this.gclass1095_0.int_18;
		float num;
		if ((this.gclass934_0.gclass615_0 & GEnum148.HalfTime) <= GEnum148.None)
		{
			num = (((this.gclass934_0.gclass615_0 & GEnum148.DoubleTime) > GEnum148.None) ? ((float)GClass1124.smethod_18(GEnum148.DoubleTime)) : 1f);
		}
		else
		{
			num = (float)GClass1124.smethod_18(GEnum148.HalfTime);
		}
		this.float_3 = num;
		this.gclass729_0.double_1 = this.method_20();
		if ((GClass567.gclass934_0.gclass615_0 & GEnum148.HalfTime) > GEnum148.None)
		{
			this.gclass729_0.double_1 *= GClass1124.smethod_18(GEnum148.HalfTime);
		}
		this.method_12();
		base.InitializeHealthDrain();
	}

	// Token: 0x06003996 RID: 14742 RVA: 0x00029C3E File Offset: 0x00027E3E
	protected override void CreateScoreMeter()
	{
		if (GClass1486.gclass1494_13 != GEnum163.None)
		{
			this.gclass533_0 = new GClass534(GClass1187.gclass1187_0, this.gclass1095_0);
		}
	}

	// Token: 0x06003997 RID: 14743 RVA: 0x00029C62 File Offset: 0x00027E62
	private void method_12()
	{
		(this.gclass1095_0 as GClass1100).method_64(this.float_0);
	}

	// Token: 0x06003998 RID: 14744 RVA: 0x00029C7A File Offset: 0x00027E7A
	internal override void OnReplayObjectsRebuilt()
	{
		this.method_12();
		this.method_14();
		this.gclass1056_0 = null;
		this.list_0.Clear();
	}

	// Token: 0x06003999 RID: 14745 RVA: 0x00029C9A File Offset: 0x00027E9A
	internal override void UpdateHealthDrain()
	{
		if (this.gclass567_0.bool_24)
		{
			this.gclass729_0.Drain(this.gclass729_0.double_1 * (double)(GClass1519.int_4 - GClass1519.int_6));
		}
		base.UpdateHealthDrain();
	}

	// Token: 0x0600399A RID: 14746 RVA: 0x0017FD84 File Offset: 0x0017DF84
	internal override void OnJudgementApplied(GEnum162 genum162_0, double double_5, bool bool_8, GClass1056 gclass1056_1)
	{
		if (gclass1056_1 == this.gclass1056_0)
		{
			this.method_14();
			this.gclass1056_0 = null;
		}
		if (genum162_0 != (GEnum162)16 && double_5 > 0.0)
		{
			this.method_14();
			this.method_13(gclass1056_1 as GClass1072);
			GClass1343.smethod_3(GClass567.bool_33 ? 64 : 32);
			this.gclass729_0.PulseMarker();
			if (this.gclass729_0.method_2() > 180.0)
			{
				this.gclass729_0.AddMarkerBurst();
			}
		}
	}

	// Token: 0x0600399B RID: 14747 RVA: 0x0017FE0C File Offset: 0x0017E00C
	private void method_13(GClass1072 gclass1072_0)
	{
		if (gclass1072_0.method_8())
		{
			GClass1056 gclass = gclass1072_0.gclass1056_0;
			float num = Math.Abs(gclass.gstruct84_0.X - this.gclass1362_0.gstruct84_1.X);
			float num2 = Math.Max(1f, (float)(gclass.int_0 - GClass1519.int_4) - 16.666666f);
			this.method_16();
			this.float_4 = num / num2;
			this.int_6 = ((gclass.gstruct84_0.X > this.gclass1362_0.gstruct84_1.X) ? 1 : -1);
			this.gclass1056_0 = gclass1072_0.gclass1056_0;
		}
	}

	// Token: 0x0600399C RID: 14748 RVA: 0x00029CD2 File Offset: 0x00027ED2
	private void method_14()
	{
		this.float_4 = 1f;
		this.int_6 = 0;
		this.bool_3 = false;
	}

	// Token: 0x0600399D RID: 14749 RVA: 0x0017FEB0 File Offset: 0x0017E0B0
	internal override void CreateModSprites()
	{
		if (GClass651.gclass646_0.Version < 2.3)
		{
			this.gclass1380_1 = (this.gclass1380_2 = (this.gclass1380_3 = GClass1422.smethod_4("fruit-ryuuta", (GEnum199)7, true)));
		}
		if (this.gclass1380_1 == null)
		{
			this.gclass1380_1 = GClass1422.smethod_4("fruit-catcher-idle", (GEnum199)7, true);
			this.gclass1380_2 = GClass1422.smethod_4("fruit-catcher-fail", (GEnum199)7, true);
			this.gclass1380_3 = GClass1422.smethod_4("fruit-catcher-kiai", (GEnum199)7, true);
		}
		this.gclass1362_0 = new GClass1362(this.gclass1380_1, (GEnum196)1, GEnum275.Custom, (GEnum263)0, new GStruct84(256f, 340f), 0.81f, true, GStruct88.White);
		this.gclass1362_0.method_60();
		this.gclass1362_0.gstruct84_5 = new GStruct84((float)(this.gclass1362_0.int_3 / 2), 16f);
		this.gclass1362_0.float_2 = 0.7f;
		this.gclass615_0 = this.gclass1362_0.gstruct84_1.X;
		this.gclass1095_0.gclass1405_0.method_11(this.gclass1362_0);
		this.float_0 = 305f / GClass1187.gclass1387_0.method_8() * this.gclass1095_0.float_2 * 0.7f;
		this.float_1 = this.float_0 / 2f;
		this.float_2 = this.float_0 * 0.1f;
		if (GClass1486.gclass1491_58)
		{
			if (GClass651.gclass646_0.Version >= 2.3)
			{
				this.gclass1380_0 = GClass1422.smethod_4("comboburst-fruits", (GEnum199)7, true);
			}
			if (this.gclass1380_0 == null)
			{
				this.gclass1380_0 = GClass1422.smethod_4("comboburst", (GEnum199)7, true);
			}
		}
		base.CreateModSprites();
	}

	// Token: 0x0600399E RID: 14750 RVA: 0x00180070 File Offset: 0x0017E270
	internal override void UpdateModeInputEffects()
	{
		if (this.bool_0 && !GClass567.bool_6)
		{
			int num = 0;
			if (!GClass1328.smethod_0())
			{
				GClass1328.bool_3 |= GClass1595.smethod_9(GClass1338.smethod_7(GEnum189.FruitsDash));
				GClass1328.bool_3 |= GClass1594.smethod_2(GClass1338.smethod_7(GEnum189.FruitsDash));
				GClass1328.bool_4 |= GClass1328.bool_3;
				if (GClass1328.bool_4)
				{
					GClass1328.genum103_0 = GEnum103.Pressed;
				}
			}
			this.bool_4 = (GClass1328.genum103_0 == GEnum103.Pressed);
			if (this.bool_4)
			{
				num += 4;
			}
			float num2 = this.float_3 * this.float_4;
			if (!this.bool_4)
			{
				num2 /= 2f;
			}
			if (!GClass1328.smethod_0() && !GClass567.bool_10)
			{
				if (GClass1187.double_8 > 33.0)
				{
					return;
				}
				if (Math.Abs(this.gclass1362_0.gstruct84_1.X - this.gclass615_0) > 0.01f)
				{
					this.gclass1362_0.gstruct84_1.X = this.gclass615_0;
					this.gclass934_0.method_17();
				}
				if (this.bool_6 = (GClass1595.smethod_9(GClass1338.smethod_7(GEnum189.FruitsRight)) || GClass1594.smethod_2(GClass1338.smethod_7(GEnum189.FruitsRight))))
				{
					num++;
					this.gclass1362_0.gstruct84_1.X = (float)((double)this.gclass1362_0.gstruct84_1.X + (double)num2 * GClass1187.double_8);
					this.gclass1362_0.method_44(false);
				}
				if (this.bool_5 = (GClass1595.smethod_9(GClass1338.smethod_7(GEnum189.FruitsLeft)) || GClass1594.smethod_2(GClass1338.smethod_7(GEnum189.FruitsLeft))))
				{
					num += 2;
					this.gclass1362_0.gstruct84_1.X = (float)((double)this.gclass1362_0.gstruct84_1.X - (double)num2 * GClass1187.double_8);
					this.gclass1362_0.method_44(true);
				}
			}
			else
			{
				float x = GClass1328.gstruct84_1.X;
				if (GClass1328.bool_15)
				{
					this.bool_5 = (this.gclass1362_0.gstruct84_1.X > x);
					this.bool_6 = (this.gclass1362_0.gstruct84_1.X < x);
				}
				if (this.gclass1362_0.gstruct84_1.X != x)
				{
					this.gclass1362_0.method_44(this.gclass1362_0.gstruct84_1.X > x);
					this.gclass1362_0.gstruct84_1.X = x;
				}
			}
			this.method_15();
			this.bool_2 = (num != this.int_7);
			this.int_7 = num;
			this.gclass1362_0.gstruct84_1.X = GClass1614.smethod_18(this.gclass1362_0.gstruct84_1.X, 0f, 512f);
			this.gclass615_0.method_1(this.gclass1362_0.gstruct84_1.X);
			return;
		}
	}

	// Token: 0x0600399F RID: 14751 RVA: 0x00180350 File Offset: 0x0017E550
	private void method_15()
	{
		if (this.bool_7 != (this.float_4 != 1f) && (GClass942.genum148_0 & GEnum148.Cinema) <= GEnum148.None)
		{
			this.bool_7 = (this.float_4 != 1f);
			this.gclass1362_0.method_38(this.bool_7 ? GClass651.smethod_5().ColourHyperDash : GStruct88.White, 100, false, (GEnum264)0);
			if (this.gclass567_0.gclass635_0.gclass629_0 != null && this.gclass567_0.gclass635_0.gclass629_0.gclass1360_0 != null)
			{
				this.gclass567_0.gclass635_0.gclass629_0.gclass1360_0.method_38(this.bool_7 ? new GStruct88(100, 100, 100) : GStruct88.White, 100, false, (GEnum264)0);
			}
		}
		if (this.float_4 != 1f && this.gclass1056_0 != null && ((this.int_6 > 0 && this.gclass1362_0.gstruct84_1.X >= this.gclass1056_0.gstruct84_0.X) || (this.int_6 < 0 && this.gclass1362_0.gstruct84_1.X <= this.gclass1056_0.gstruct84_0.X)))
		{
			this.gclass1362_0.gstruct84_1.X = this.gclass1056_0.gstruct84_0.X;
			this.method_14();
			this.bool_3 = true;
			this.method_16();
		}
	}

	// Token: 0x060039A0 RID: 14752 RVA: 0x001804D0 File Offset: 0x0017E6D0
	private void method_16()
	{
		GClass1360 gclass = new GClass1360(this.gclass1362_0.GetTexture(), (GEnum196)1, GEnum275.Centre, (GEnum263)0, this.gclass1362_0.gstruct84_1 + new GStruct84(0f, (float)this.gclass1362_0.int_2 * 0.18f), 0.84f, false, GClass651.smethod_5().method_13(), null);
		gclass.method_44(this.gclass1362_0.method_43());
		gclass.bool_7 = true;
		gclass.float_2 = 0.71f;
		gclass.method_15(1200, (GEnum264)0, 0);
		gclass.list_0.Add(new GClass1413(GEnum201.Scale, gclass.float_2, gclass.float_2 * 1.2f, GClass1187.int_2, GClass1187.int_2 + 1200, (GEnum264)2));
		this.gclass1095_0.gclass1405_0.method_11(gclass);
	}

	// Token: 0x060039A1 RID: 14753 RVA: 0x00029CED File Offset: 0x00027EED
	internal override bool ShouldProcessHitInput()
	{
		return this.bool_2;
	}

	// Token: 0x060039A2 RID: 14754 RVA: 0x001805A4 File Offset: 0x0017E7A4
	internal override void JudgeCurrentObject()
	{
		if (GClass567.bool_0)
		{
			return;
		}
		foreach (GClass1056 gclass in this.gclass1095_0.list_4)
		{
			GClass727.GClass1027 judgeCurrentObjectClosure = new GClass727.GClass1027();
			judgeCurrentObjectClosure.gclass1072_0 = (gclass as GClass1072);
			if (judgeCurrentObjectClosure.gclass1072_0 != null && GClass1519.int_4 >= judgeCurrentObjectClosure.gclass1072_0.int_0 && !judgeCurrentObjectClosure.gclass1072_0.bool_1)
			{
				if (this.gclass1362_0.gstruct84_1.X - this.float_1 + this.float_2 < judgeCurrentObjectClosure.gclass1072_0.gstruct84_0.X && this.gclass1362_0.gstruct84_1.X + this.float_1 - this.float_2 > judgeCurrentObjectClosure.gclass1072_0.gstruct84_0.X)
				{
					GClass567.gclass567_0.method_36(judgeCurrentObjectClosure.gclass1072_0, new int?((int)(this.gclass1362_0.gstruct84_1.X - judgeCurrentObjectClosure.gclass1072_0.gstruct84_0.X)));
					judgeCurrentObjectClosure.gclass1072_0.bool_9 = true;
				}
				else
				{
					judgeCurrentObjectClosure.gclass1072_0.bool_9 = false;
				}
				this.gclass1095_0.JudgeHitObject(judgeCurrentObjectClosure.gclass1072_0);
				if (judgeCurrentObjectClosure.gclass1072_0.bool_9)
				{
					this.gclass1362_0.method_54((judgeCurrentObjectClosure.gclass1072_0 is GClass1073 || (GClass1519.smethod_62() && !GClass1486.gclass1491_40.method_0())) ? this.gclass1380_3 : this.gclass1380_1);
					this.gclass720_0.method_4(judgeCurrentObjectClosure.gclass1072_0.gstruct88_0);
					foreach (GClass1360 gclass2 in judgeCurrentObjectClosure.gclass1072_0.list_1)
					{
						gclass2.list_0.RemoveAll(new Predicate<GClass1413>(GClass727.GClass1026.instance.method_0));
						gclass2.float_2 *= 0.5f;
					}
					judgeCurrentObjectClosure.gclass1072_0.gstruct84_2.X = judgeCurrentObjectClosure.gclass1072_0.gstruct84_0.X - this.gclass1362_0.gstruct84_1.X;
					judgeCurrentObjectClosure.gclass1072_0.gstruct84_2.Y = -5f;
					while (this.list_0.Find((GClass1072 gclass1072_0) => GStruct84.DistanceSquared(gclass1072_0.gstruct84_2, judgeCurrentObjectClosure.gclass1072_0.gstruct84_2) < 100f) != null)
					{
						GClass1072 gclass1072_ = judgeCurrentObjectClosure.gclass1072_0;
						gclass1072_.gstruct84_2.X = gclass1072_.gstruct84_2.X + (float)GClass1545.smethod_1(-5, 5);
						GClass1072 gclass1072_2 = judgeCurrentObjectClosure.gclass1072_0;
						gclass1072_2.gstruct84_2.Y = gclass1072_2.gstruct84_2.Y - (float)GClass1545.smethod_1(0, 5);
					}
					if (judgeCurrentObjectClosure.gclass1072_0 is GClass1074)
					{
						this.method_17(judgeCurrentObjectClosure.gclass1072_0);
						this.method_19(judgeCurrentObjectClosure.gclass1072_0, false);
					}
					else if (judgeCurrentObjectClosure.gclass1072_0 is GClass1075)
					{
						this.method_19(judgeCurrentObjectClosure.gclass1072_0, false);
					}
					else
					{
						this.method_17(judgeCurrentObjectClosure.gclass1072_0);
						this.list_0.Add(judgeCurrentObjectClosure.gclass1072_0);
						foreach (GClass1360 gclass3 in judgeCurrentObjectClosure.gclass1072_0.list_1)
						{
							gclass3.bool_0 = true;
						}
					}
					this.method_18(true);
				}
				else
				{
					if (!(judgeCurrentObjectClosure.gclass1072_0 is GClass1073))
					{
						this.gclass1362_0.method_54(this.gclass1380_2);
					}
					foreach (GClass1360 gclass4 in judgeCurrentObjectClosure.gclass1072_0.list_1)
					{
						gclass4.list_0.Add(new GClass1413(GEnum201.Rotation, 0f, 2f, GClass1519.int_4, GClass1519.int_4 + 500, (GEnum264)0));
					}
					this.method_18(false);
				}
			}
		}
		base.JudgeCurrentObject();
	}

	// Token: 0x060039A3 RID: 14755 RVA: 0x00180A90 File Offset: 0x0017EC90
	internal override void UpdateModeState()
	{
		this.list_0.ForEach(new Action<GClass1072>(this.method_21));
		this.list_1.ForEach(new Action<GClass1360>(this.method_22));
		this.list_1.RemoveAll(new Predicate<GClass1360>(GClass727.GClass1026.instance.method_1));
		if (this.bool_4 && GClass1187.int_2 - this.int_8 > 16)
		{
			GClass1360 gclass = new GClass1360(this.gclass1362_0.GetTexture(), (GEnum196)1, GEnum275.TopCentre, (GEnum263)0, this.gclass1362_0.gstruct84_1, 0.84f, false, this.gclass1362_0.gstruct88_0, null);
			gclass.float_3 = 0.5f;
			gclass.method_44(this.gclass1362_0.method_43());
			gclass.bool_7 = true;
			GClass1360 gclass2 = gclass;
			gclass2.gstruct84_5.Y = gclass2.gstruct84_5.Y + 16f;
			gclass.float_2 = 0.71f;
			gclass.method_15((this.gclass1362_0.gstruct84_1.X != this.gstruct84_1.X) ? 250 : 100, (GEnum264)0, 0);
			this.gclass1095_0.gclass1405_0.method_11(gclass);
			this.gstruct84_1 = this.gclass1362_0.gstruct84_1;
			this.int_8 = GClass1187.int_2;
		}
		if (this.gclass1362_0.method_53() != this.gclass1380_2)
		{
			this.gclass1362_0.method_54((!GClass1519.smethod_62() || GClass1486.gclass1491_40.method_0()) ? this.gclass1380_1 : this.gclass1380_3);
		}
	}

	// Token: 0x060039A4 RID: 14756 RVA: 0x00180C14 File Offset: 0x0017EE14
	private void method_17(GClass1056 gclass1056_1)
	{
		if ((GClass942.genum148_0 & GEnum148.Cinema) <= GEnum148.None)
		{
			float num = GClass1614.smethod_18(((GClass1072)gclass1056_1).gstruct84_2.X, 0f - this.float_1 + this.float_2 * 3f, this.float_1 - this.float_2 * 3f);
			if (!(gclass1056_1 is GClass1074))
			{
				float num2 = GClass1614.smethod_18((float)this.gclass717_0.GetCombo() / 200f, 0.35f, 1.125f);
				GClass1360 gclass = new GClass1360(GClass1422.smethod_1("scoreboard-explosion-2", (GEnum199)1, null), (GEnum196)1, GEnum275.CentreLeft, (GEnum263)0, gclass1056_1.gstruct84_0, 0.99f, false, gclass1056_1.gstruct88_0, null);
				gclass.bool_7 = true;
				gclass.float_1 = -1.5707964f;
				gclass.method_15(300, (GEnum264)0, 0);
				gclass.list_0.Add(new GClass1413(GEnum201.VectorScale, new GStruct84(1f, 0.9f), new GStruct84(16f * num2, 1.1f), GClass1187.int_2, GClass1187.int_2 + 160, (GEnum264)1));
				this.gclass1405_2.method_11(gclass);
				gclass.bool_3 = true;
				gclass.gstruct84_0 = new GStruct84(num, 0f);
				this.list_1.Add(gclass);
			}
			GClass1360 gclass2 = new GClass1360(GClass1422.smethod_1("scoreboard-explosion-1", (GEnum199)1, null), (GEnum196)1, GEnum275.CentreLeft, (GEnum263)0, gclass1056_1.gstruct84_0, 1f, false, gclass1056_1.gstruct88_0, null);
			gclass2.float_1 = -1.5707964f;
			this.gclass1405_2.method_11(gclass2);
			gclass2.bool_7 = true;
			gclass2.method_15(700, (GEnum264)0, 0);
			gclass2.list_0.Add(new GClass1413(GEnum201.VectorScale, new GStruct84(0.9f, 1f), new GStruct84(0.9f, 1.3f), GClass1187.int_2, GClass1187.int_2 + 500, (GEnum264)1));
			gclass2.bool_3 = true;
			gclass2.gstruct84_0 = new GStruct84(num, 0f);
			this.list_1.Add(gclass2);
		}
	}

	// Token: 0x060039A5 RID: 14757 RVA: 0x00180E24 File Offset: 0x0017F024
	private void method_18(bool bool_8)
	{
		if (!this.gclass1095_0.list_3[this.gclass1095_0.int_17].bool_0)
		{
			return;
		}
		if (this.gclass1095_0.gclass1056_0 is GClass1073)
		{
			foreach (GClass1072 gclass1072_ in this.list_0)
			{
				this.method_19(gclass1072_, true);
			}
			((GClass1073)this.gclass1095_0.gclass1056_0).method_10();
			GClass1360 gclass = new GClass1360(GClass1422.smethod_1("scoreboard-explosion-1", (GEnum199)1, null), (GEnum196)1, GEnum275.CentreLeft, (GEnum263)0, GStruct84.Zero, 0.99f, false, GStruct88.White, null);
			gclass.bool_7 = true;
			gclass.float_1 = -1.5707964f;
			gclass.method_15(800, (GEnum264)0, 0);
			gclass.list_0.Add(new GClass1413(GEnum201.VectorScale, new GStruct84(0f, 1.8f), new GStruct84(4f, 2.2f), GClass1187.int_2, GClass1187.int_2 + 500, (GEnum264)1));
			gclass.bool_3 = true;
			this.list_1.Add(gclass);
			this.gclass1405_2.method_11(gclass);
		}
		else
		{
			if (bool_8)
			{
				using (List<GClass1072>.Enumerator enumerator = this.list_0.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GClass1072 gclass1072_2 = enumerator.Current;
						this.method_19(gclass1072_2, false);
					}
					goto IL_1FE;
				}
			}
			foreach (GClass1072 gclass2 in this.list_0)
			{
				foreach (GClass1360 gclass3 in gclass2.list_1)
				{
					GClass1187.gclass1385_0.method_1(gclass3, null, false);
					gclass3.method_15(1000, (GEnum264)0, 0);
					gclass3.bool_0 = false;
				}
			}
		}
		IL_1FE:
		this.list_0.Clear();
	}

	// Token: 0x060039A6 RID: 14758 RVA: 0x00181070 File Offset: 0x0017F270
	private void method_19(GClass1072 gclass1072_0, bool bool_8)
	{
		GStruct84 value = new GStruct84(gclass1072_0.gstruct84_2.X * 4f, (float)(bool_8 ? -400 : -120));
		foreach (GClass1360 gclass in gclass1072_0.list_1)
		{
			gclass.bool_0 = false;
			gclass.method_15(2000, (GEnum264)0, 0);
			GClass1187.gclass1385_0.method_1(gclass, new GStruct84?(value), false);
		}
	}

	// Token: 0x060039A7 RID: 14759 RVA: 0x00029CF5 File Offset: 0x00027EF5
	internal override void UpdateComboDisplay()
	{
		this.gclass720_0.method_3(GClass1187.gclass1387_0.method_14(this.gclass1362_0.gstruct84_1.X) / GClass1187.gclass1433_0.method_2());
	}

	// Token: 0x060039A8 RID: 14760 RVA: 0x00029D27 File Offset: 0x00027F27
	internal override GClass1095 CreateHitObjectManager()
	{
		return new GClass1100(true);
	}

	// Token: 0x060039A9 RID: 14761 RVA: 0x00029D2F File Offset: 0x00027F2F
	internal override void CreateComboCounter()
	{
		this.gclass720_0 = new GClass720(this.gclass1405_1);
		this.gclass717_0 = this.gclass720_0;
	}

	// Token: 0x060039AA RID: 14762 RVA: 0x0018110C File Offset: 0x0017F30C
	internal override void UpdateFlashlight()
	{
		if (this.gclass1360_0.GetTexture() == null || this.gclass1405_3.list_2.Count == 0 || !this.gclass1360_0.GetTexture().gpuTexture.HasContent())
		{
			return;
		}
		this.gclass1360_0.gstruct84_1 = GClass1187.gclass1387_0.method_16(this.gclass1362_0.gstruct84_1) / GClass1187.gclass1433_0.method_2();
		if (GClass567.bool_6)
		{
			return;
		}
		GClass1058 gclass = this.gclass567_0.gclass1056_0 as GClass1058;
		if (gclass != null && gclass.bool_16)
		{
			if (!this.gclass1360_1.bool_3)
			{
				this.gclass1360_1.float_3 = 0.8f;
			}
		}
		else if (this.gclass1360_1.bool_3)
		{
			this.gclass1360_1.float_3 = 0f;
		}
		float num = 8f;
		if (!GClass635.bool_1)
		{
			num = ((this.gclass717_0.GetCombo() < 100) ? 5.2f : ((this.gclass717_0.GetCombo() >= 200) ? 4f : 4.6f));
		}
		if (this.gclass1360_0.float_2 > num)
		{
			this.gclass1360_0.float_2 = (float)Math.Max((double)this.gclass1360_0.float_2 - 0.1 * GClass1187.double_0, (double)num);
			return;
		}
		if (this.gclass1360_0.float_2 < num)
		{
			this.gclass1360_0.float_2 = (float)Math.Min((double)this.gclass1360_0.float_2 + 0.1 * GClass1187.double_0, (double)num);
		}
	}

	// Token: 0x060039AB RID: 14763 RVA: 0x00027426 File Offset: 0x00025626
	internal override void ApplyJudgement(GEnum162 genum162_0, GClass1056 gclass1056_1)
	{
		if (gclass1056_1.bool_0 && gclass1056_1.bool_1 && genum162_0 != (GEnum162)0)
		{
			this.gclass567_0.method_8(genum162_0);
		}
		base.ApplyJudgement(genum162_0, gclass1056_1);
	}

	// Token: 0x060039AC RID: 14764 RVA: 0x001812A8 File Offset: 0x0017F4A8
	internal override void GenerateAutoplayReplay()
	{
		GClass1328.gclass934_0.list_1 = new List<GClass1183>();
		List<GClass1183> list = GClass1328.gclass934_0.list_1;
		list.Add(new GClass1183(-100000, 256f, 490f, GEnum186.None));
		float num = this.float_3 * 0.5f;
		float num2 = this.float_3;
		float num3 = 256f;
		int num4 = 0;
		for (int i = 0; i < this.gclass1095_0.int_18; i++)
		{
			GClass1056 gclass = this.gclass1095_0.list_3[i];
			if (gclass.int_1 < GClass1328.int_2)
			{
				gclass.bool_1 = true;
			}
			else
			{
				float num5 = Math.Abs(num3 - gclass.gstruct84_0.X);
				int num6 = gclass.int_0 - num4;
				float num7 = num5 / (float)num6;
				bool flag = num7 > num && gclass.int_0 != 0;
				bool flag2 = num7 > num2 && gclass.int_0 != 0;
				if (num3 - this.float_1 + this.float_2 < gclass.gstruct84_0.X && num3 + this.float_1 - this.float_2 > gclass.gstruct84_0.X)
				{
					num4 = gclass.int_1;
					list.Add(new GClass1183(gclass.int_0, num3, 490f, GEnum186.None));
				}
				else
				{
					if (gclass is GClass1073)
					{
						list.Add(new GClass1183(gclass.int_0, gclass.gstruct84_0.X, 490f, GEnum186.Left1));
					}
					else if (flag2)
					{
						list.Add(new GClass1183(gclass.int_0 - num6 + 1, num3, 490f, GEnum186.Left1));
						list.Add(new GClass1183(gclass.int_0, gclass.gstruct84_0.X, 490f, GEnum186.None));
					}
					else if (flag)
					{
						int num8 = ((int)(num5 / num) - num6) / 2;
						float num9 = GClass1614.smethod_15(num3, gclass.gstruct84_0.X, (float)num8 / (float)num6);
						list.Add(new GClass1183(gclass.int_0 - num6 + 1, num3, 490f, GEnum186.Left1));
						list.Add(new GClass1183(gclass.int_0 - num6 + num8, num9, 490f, GEnum186.None));
						list.Add(new GClass1183(gclass.int_0, gclass.gstruct84_0.X, 490f, GEnum186.None));
					}
					else
					{
						int num10 = (int)(num5 / num);
						list.Add(new GClass1183(gclass.int_0 - num10, num3, 490f, GEnum186.Right1));
						list.Add(new GClass1183(gclass.int_0, gclass.gstruct84_0.X, 490f, GEnum186.None));
					}
					num4 = gclass.int_1;
					num3 = gclass.gstruct84_0.X;
				}
			}
		}
		GClass567.gclass934_0.list_1 = GClass1328.gclass934_0.list_1;
		GClass567.gclass934_0.string_1 = "salad!";
	}

	// Token: 0x060039AD RID: 14765 RVA: 0x00181594 File Offset: 0x0017F794
	internal double method_20()
	{
		double num = 0.05;
		double difficultyRange = this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), 195.0, 160.0, 60.0);
		double difficultyRange2 = this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), 198.0, 170.0, 80.0);
		double difficultyRange3 = this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), 198.0, 180.0, 80.0);
		double difficultyRange4 = this.gclass1095_0.GetDifficultyRange((double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2), 8.0, 4.0, 0.0);
		for (;;)
		{
			IL_3AC:
			this.int_1 = 0;
			this.gclass729_0.ResetToFull();
			this.gclass717_0.SetCombo(0);
			GClass567.gclass934_0.ResetJudgements(false);
			double num2 = this.gclass729_0.method_2();
			int num3 = this.gclass1095_0.list_3[0].int_0 - this.gclass1095_0.int_0;
			bool flag = false;
			int num4 = 0;
			int count = this.gclass567_0.gclass635_0.list_0.Count;
			int num5 = 0;
			int i = 0;
			while (i < this.gclass1095_0.int_18)
			{
				GClass1056 gclass = this.gclass1095_0.list_3[i];
				int num6 = num3;
				int num7 = 0;
				if (count > 0 && num5 < count)
				{
					GClass629 gclass2 = this.gclass567_0.gclass635_0.list_0[num5];
					if (gclass2.int_2 >= num6 && gclass2.int_0 <= gclass.int_0)
					{
						num7 = gclass2.GetDuration();
						num5++;
					}
				}
				this.gclass729_0.Drain(num * (double)(gclass.int_0 - num3 - num7));
				num3 = gclass.int_1;
				if (this.gclass729_0.method_2() < num2)
				{
					num2 = this.gclass729_0.method_2();
				}
				if (this.gclass729_0.method_2() > difficultyRange)
				{
					if (gclass is GClass1074)
					{
						this.ApplyJudgement((GEnum162)2048, gclass);
					}
					else if (gclass is GClass1075)
					{
						this.ApplyJudgement((GEnum162)16, gclass);
					}
					else if (gclass is GClass1073)
					{
						this.gclass729_0.AddHealth(this.double_1 / 2.0);
					}
					else if (i != this.gclass1095_0.int_18 - 1 && !this.gclass1095_0.list_3[i + 1].IsNewCombo())
					{
						this.ApplyJudgement((GEnum162)1024, gclass);
					}
					else
					{
						this.ApplyJudgement((GEnum162)1028, gclass);
						if (this.gclass729_0.method_2() < difficultyRange2 && ++num4 > 2)
						{
							this.double_0 *= 1.07;
							this.double_1 *= 1.03;
							flag = true;
							break;
						}
					}
					if (!(gclass is GClass1075) && !(gclass is GClass1073))
					{
						this.int_1++;
					}
					gclass.double_1 = this.gclass729_0.method_2();
					i++;
					continue;
				}
				flag = true;
				num *= 0.96;
				IL_2EF:
				if (!flag && this.gclass729_0.method_2() < difficultyRange3)
				{
					flag = true;
					num *= 0.94;
					this.double_0 *= 1.01;
					this.double_1 *= 1.01;
				}
				double num8 = (this.gclass729_0.method_4() - 200.0) / (double)this.gclass1095_0.int_18;
				if (!flag && num8 < difficultyRange4)
				{
					flag = true;
					num *= 0.96;
					this.double_0 *= 1.02;
					this.double_1 *= 1.01;
				}
				if (flag)
				{
					goto IL_3AC;
				}
				goto IL_42E;
			}
			goto IL_2EF;
		}
		IL_42E:
		if (GClass1187.bool_15)
		{
			GClass568 gclass3 = this.gclass567_0 as GClass568;
			if (gclass3 != null)
			{
				gclass3.int_43 = GClass567.gclass934_0.GetScore();
				gclass3.int_42 = this.gclass717_0.GetCombo();
			}
		}
		return num;
	}

	// Token: 0x060039AE RID: 14766 RVA: 0x00029D4E File Offset: 0x00027F4E
	private void method_21(GClass1072 gclass1072_0)
	{
		gclass1072_0.SetPosition(this.gclass1362_0.gstruct84_1 + gclass1072_0.gstruct84_2, false);
	}

	// Token: 0x060039AF RID: 14767 RVA: 0x00029D6D File Offset: 0x00027F6D
	private void method_22(GClass1360 gclass1360_2)
	{
		gclass1360_2.gstruct84_1 = this.gclass1362_0.gstruct84_1 + gclass1360_2.gstruct84_0;
	}

	// Token: 0x04002A9D RID: 10909
	private readonly List<GClass1072> list_0 = new List<GClass1072>();

	// Token: 0x04002A9E RID: 10910
	private readonly List<GClass1360> list_1 = new List<GClass1360>();

	// Token: 0x04002A9F RID: 10911
	private GClass1362 gclass1362_0;

	// Token: 0x04002AA0 RID: 10912
	private float float_0;

	// Token: 0x04002AA1 RID: 10913
	internal float float_1;

	// Token: 0x04002AA2 RID: 10914
	private float float_2;

	// Token: 0x04002AA3 RID: 10915
	private GClass720 gclass720_0;

	// Token: 0x04002AA4 RID: 10916
	private GClass1380[] gclass1380_1;

	// Token: 0x04002AA5 RID: 10917
	private GClass1380[] gclass1380_2;

	// Token: 0x04002AA6 RID: 10918
	private GClass1380[] gclass1380_3;

	// Token: 0x04002AA7 RID: 10919
	internal float float_3;

	// Token: 0x04002AA8 RID: 10920
	private float float_4 = 1f;

	// Token: 0x04002AA9 RID: 10921
	private int int_6;

	// Token: 0x04002AAA RID: 10922
	private bool bool_2;

	// Token: 0x04002AAB RID: 10923
	private int int_7;

	// Token: 0x04002AAC RID: 10924
	private GClass1056 gclass1056_0;

	// Token: 0x04002AAD RID: 10925
	private bool bool_3;

	// Token: 0x04002AAE RID: 10926
	internal bool bool_4;

	// Token: 0x04002AAF RID: 10927
	private GClass615<float> gclass615_0;

	// Token: 0x04002AB0 RID: 10928
	internal bool bool_5;

	// Token: 0x04002AB1 RID: 10929
	internal bool bool_6;

	// Token: 0x04002AB2 RID: 10930
	private bool bool_7;

	// Token: 0x04002AB3 RID: 10931
	private GStruct84 gstruct84_1;

	// Token: 0x04002AB4 RID: 10932
	private int int_8;

	// Token: 0x020007B6 RID: 1974
	[Serializable]
	public sealed class GClass1026
	{
		// Token: 0x060039B0 RID: 14768 RVA: 0x00029D8B File Offset: 0x00027F8B
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Movement || gclass1413_0.genum201_0 == GEnum201.Scale;
		}

		// Token: 0x060039B1 RID: 14769 RVA: 0x00029DA1 File Offset: 0x00027FA1
		internal bool method_1(GClass1360 gclass1360_0)
		{
			return !gclass1360_0.bool_3;
		}

		// Token: 0x04002AB5 RID: 10933
		public static readonly GClass727.GClass1026 instance = new GClass727.GClass1026();

		// Token: 0x04002AB6 RID: 10934
		public static Predicate<GClass1056> predicate;

		// Token: 0x04002AB7 RID: 10935
		public static Predicate<GClass1413> predicate2;

		// Token: 0x04002AB8 RID: 10936
		public static Predicate<GClass1360> predicate3;
	}

	// Token: 0x020007B7 RID: 1975
	public sealed class GClass1027
	{
		// Token: 0x04002AB9 RID: 10937
		public GClass1072 gclass1072_0;
	}
}
