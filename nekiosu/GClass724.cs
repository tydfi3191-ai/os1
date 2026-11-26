using System;
using System.Collections.Generic;

// Token: 0x02000703 RID: 1795
[Attribute2]
public class GClass724 : GClass722
{
	// Token: 0x060034EF RID: 13551 RVA: 0x000273BD File Offset: 0x000255BD
	public GClass724(GClass567 gclass567_1) : base(gclass567_1)
	{
	}

	// Token: 0x060034F0 RID: 13552 RVA: 0x000273D1 File Offset: 0x000255D1
	internal override void Initialize()
	{
		this.gclass1380_1 = GClass1422.smethod_1("cursor-smoke", (GEnum199)7, null);
		base.Initialize();
	}

	// Token: 0x060034F1 RID: 13553 RVA: 0x000273EB File Offset: 0x000255EB
	internal override GClass1095 CreateHitObjectManager()
	{
		if (GClass567.smethod_2())
		{
			return new GClass1098();
		}
		return new GClass1097(true);
	}

	// Token: 0x060034F2 RID: 13554 RVA: 0x0015CD68 File Offset: 0x0015AF68
	internal override void InitializeHealthDrain()
	{
		if (this.gclass729_0 != null)
		{
			this.gclass729_0.double_1 = this.CalculateHealthDrain();
			if ((GClass567.gclass934_0.gclass615_0 & GEnum148.HalfTime) > GEnum148.None)
			{
				this.gclass729_0.double_1 *= GClass1124.smethod_18(GEnum148.HalfTime);
			}
			base.InitializeHealthDrain();
		}
	}

	// Token: 0x060034F3 RID: 13555 RVA: 0x0015CDC8 File Offset: 0x0015AFC8
	internal override void PreloadJudgementTextures()
	{
		base.PreloadJudgementTextures();
		GClass1422.smethod_4("particle50", (GEnum199)7, true);
		GClass1422.smethod_4("particle100", (GEnum199)7, true);
		GClass1422.smethod_4("particle300", (GEnum199)7, true);
		GClass1422.smethod_4("sliderpoint30", (GEnum199)7, true);
		GClass1422.smethod_4("sliderpoint10", (GEnum199)7, true);
	}

	// Token: 0x060034F4 RID: 13556 RVA: 0x0015CE1C File Offset: 0x0015B01C
	internal override bool ShouldHideCursor()
	{
		if (!GClass567.bool_7 && (this.gclass1095_0.int_17 + 1 >= this.gclass1095_0.int_18 || Math.Abs(this.gclass1095_0.list_3[this.gclass1095_0.int_17 + 1].int_0 - GClass1519.int_4) > 3000) && GStruct84.Distance(GClass1340.smethod_20(), this.gstruct84_0) < 3f && !GClass1328.bool_8 && !GClass1328.bool_23)
		{
			this.double_4 += GClass1187.double_8;
		}
		else
		{
			this.double_4 = 0.0;
		}
		this.gstruct84_0 = GClass1340.smethod_20();
		return this.double_4 > 3000.0 && !GClass1328.smethod_0();
	}

	// Token: 0x060034F5 RID: 13557 RVA: 0x00027400 File Offset: 0x00025600
	internal override void CreateModSprites()
	{
		if (GClass1486.gclass1491_58)
		{
			this.gclass1380_0 = GClass1422.smethod_4("comboburst", (GEnum199)7, true);
		}
		base.CreateModSprites();
	}

	// Token: 0x060034F6 RID: 13558 RVA: 0x0015CEF0 File Offset: 0x0015B0F0
	internal override void UpdateHealthDrain()
	{
		if (this.gclass729_0 != null && this.gclass567_0.bool_24)
		{
			this.gclass729_0.Drain(this.gclass729_0.double_1 / 1.0 * (double)(GClass1519.int_4 - GClass1519.int_6) * (double)(GClass567.bool_3 ? 0.25f : 1f));
		}
		base.UpdateHealthDrain();
	}

	// Token: 0x060034F7 RID: 13559 RVA: 0x0015CF5C File Offset: 0x0015B15C
	internal override void UpdateFlashlight()
	{
		if (this.gclass1360_0 != null)
		{
			GStruct84 gstruct84_ = new GStruct84(Math.Max(0f, Math.Min(640f, (GClass1328.gclass1360_0.gstruct84_1.X - (float)GClass1187.gclass1433_0.method_3()) / GClass1187.gclass1433_0.method_2())) + GClass1187.gclass1433_0.method_4(), Math.Max(0f, Math.Min(480f, GClass1328.gclass1360_0.gstruct84_1.Y / GClass1187.gclass1433_0.method_2())));
			if (this.gclass1360_0 != null)
			{
				this.gclass1360_0.gstruct84_1 = GClass1614.smethod_11(this.gclass1360_0.gstruct84_1, gstruct84_, (double)((float)GClass1187.double_8), 0.0, 120f, (GEnum264)1);
			}
		}
		base.UpdateFlashlight();
	}

	// Token: 0x060034F8 RID: 13560 RVA: 0x0015D030 File Offset: 0x0015B230
	internal override void UpdateModeInputEffects()
	{
		if (GClass1187.bool_4)
		{
			if ((!GClass1328.smethod_0() && GClass1595.smethod_9(GClass1338.smethod_7(GEnum189.OsuSmoke))) || (GClass1328.smethod_0() && GClass1328.gclass1183_0 != null && (GClass1328.gclass1183_0.genum186_0 & GEnum186.Smoke) > GEnum186.None))
			{
				float num = (this.gclass1360_2 != null) ? GStruct84.Distance(this.gclass1360_2.gstruct84_1, GClass1328.gstruct84_0) : 0f;
				float num2 = Math.Max(2f, (this.gclass1360_2 != null) ? ((float)this.gclass1360_2.int_3 * 0.625f * GClass1187.gclass1433_0.method_2() / 4f) : 0f);
				int num3 = Math.Max(1, (int)(num / num2));
				GStruct84 gstruct84_ = GClass1328.gstruct84_0;
				if (this.gclass1360_2 == null || this.gclass1360_2.gstruct84_1 != gstruct84_)
				{
					GStruct84 gstruct84_2 = (this.gclass1360_2 != null) ? (this.gclass1360_2.gstruct84_1 + GStruct84.Normalize(gstruct84_ - this.gclass1360_2.gstruct84_1) * Math.Min(num, num2)) : GClass1328.gstruct84_0;
					for (int i = 0; i < num3; i++)
					{
						GClass1360 gclass = new GClass1360(this.gclass1380_1, (GEnum196)16, GEnum275.Centre, (GEnum263)0, GStruct84.Lerp(gstruct84_2, gstruct84_, (float)i / (float)num3), 1f, false, GStruct88.White, null);
						gclass.bool_7 = true;
						gclass.float_3 = 0.6f;
						gclass.float_2 = 0.5f;
						gclass.float_1 = GClass1545.smethod_5(10f);
						gclass.method_25(gclass.float_1 + GClass1545.smethod_6(-0.25f, 0.25f), 500, (GEnum264)1);
						gclass.method_24(gclass.float_2, 2000, (GEnum264)1);
						gclass.method_15(4000, (GEnum264)0, 0);
						this.gclass567_0.gclass1405_4.method_11(gclass);
						this.list_0.Add(gclass);
						this.gclass1360_2 = gclass;
					}
				}
				if (this.list_0.Count > 50 && GStruct84.Distance(this.gclass1360_2.gstruct84_1, this.list_0[0].gstruct84_1) < 10f)
				{
					this.method_12();
				}
			}
			else
			{
				this.method_12();
				this.gclass1360_2 = null;
			}
		}
		base.UpdateModeInputEffects();
	}

	// Token: 0x060034F9 RID: 13561 RVA: 0x0015D288 File Offset: 0x0015B488
	private void method_12()
	{
		if (this.list_0.Count <= 0)
		{
			return;
		}
		int num = 0;
		foreach (GClass1360 gclass in this.list_0)
		{
			if (gclass.float_3 != 0f)
			{
				GClass1413 gclass2 = gclass.list_0.Find(new Predicate<GClass1413>(GClass724.GClass968.Instance.method_0));
				gclass2.float_0 = 1f;
				gclass2.int_0 = GClass1187.int_2 + num;
				gclass2.int_1 = GClass1187.int_2 + num + 8000;
				gclass2.genum264_0 = (GEnum264)2;
				num += 2;
			}
		}
		this.list_0.Clear();
	}

	// Token: 0x060034FA RID: 13562 RVA: 0x00027426 File Offset: 0x00025626
	internal override void ApplyJudgement(GEnum162 genum162_0, GClass1056 gclass1056_0)
	{
		if (gclass1056_0.bool_0 && gclass1056_0.bool_1 && genum162_0 != (GEnum162)0)
		{
			this.gclass567_0.method_8(genum162_0);
		}
		base.ApplyJudgement(genum162_0, gclass1056_0);
	}

	// Token: 0x060034FB RID: 13563 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CapturesCursor()
	{
		return true;
	}

	// Token: 0x060034FC RID: 13564 RVA: 0x0015D350 File Offset: 0x0015B550
	private static int smethod_0(List<GClass1183> list_1, GClass1183 gclass1183_0)
	{
		int i = list_1.BinarySearch(gclass1183_0, GClass724.icomparer_0);
		if (i < 0)
		{
			i = ~i;
		}
		else
		{
			while (i < list_1.Count)
			{
				if (gclass1183_0.int_0 != list_1[i].int_0)
				{
					break;
				}
				i++;
			}
		}
		return i;
	}

	// Token: 0x060034FD RID: 13565 RVA: 0x0002744F File Offset: 0x0002564F
	private static void smethod_1(List<GClass1183> list_1, GClass1183 gclass1183_0)
	{
		list_1.Insert(GClass724.smethod_0(list_1, gclass1183_0), gclass1183_0);
	}

	// Token: 0x060034FE RID: 13566 RVA: 0x0002745F File Offset: 0x0002565F
	private static GStruct84 smethod_2(float float_0, float float_1)
	{
		return new GStruct84((float)(Math.Cos((double)float_0) * (double)float_1), (float)(Math.Sin((double)float_0) * (double)float_1));
	}

	// Token: 0x060034FF RID: 13567 RVA: 0x0015D398 File Offset: 0x0015B598
	internal override void GenerateAutoplayReplay()
	{
		int num = 0;
		bool flag;
		GEnum264 genum = (!(flag = ((GClass942.genum148_0 & GEnum148.Relax2) > GEnum148.None))) ? ((GEnum264)1) : ((GEnum264)8);
		GClass1328.gclass934_0.list_1 = new List<GClass1183>();
		List<GClass1183> list_ = GClass1328.gclass934_0.list_1;
		GClass724.smethod_1(list_, new GClass1183(-100000, 256f, 500f, GEnum186.None));
		GClass724.smethod_1(list_, new GClass1183(this.gclass1095_0.list_3[0].int_0 - 1500, 256f, 500f, GEnum186.None));
		GClass724.smethod_1(list_, new GClass1183(this.gclass1095_0.list_3[0].int_0 - 1000, 256f, 192f, GEnum186.None));
		float num2 = (float)GClass1095.smethod_4(16.666666666666668);
		GStruct84 gstruct = new GStruct84(256f, 192f);
		int num3 = (int)GClass1095.smethod_4(100.0);
		for (int i = 0; i < this.gclass1095_0.int_18; i++)
		{
			GClass1056 gclass = this.gclass1095_0.list_3[i];
			if (gclass.int_1 < GClass1328.int_2)
			{
				gclass.bool_1 = true;
			}
			else
			{
				int num4 = (gclass is GClass1063) ? 1 : 0;
				if (flag && i > 0)
				{
					GClass1056 gclass2 = this.gclass1095_0.list_3[i - 1];
					if (gclass.int_0 - 400 > gclass2.int_1 + this.gclass1095_0.int_1 + 50)
					{
						if (!(gclass2 is GClass1062) && gclass.int_0 - gclass2.int_1 < 1000)
						{
							GClass724.smethod_1(list_, new GClass1183(gclass2.int_1 + this.gclass1095_0.int_1, gclass2.GetEndPosition().X, gclass2.GetEndPosition().Y, GEnum186.None));
						}
						if (!(gclass is GClass1062))
						{
							GClass724.smethod_1(list_, new GClass1183(gclass.int_0 - 400, gclass.gstruct84_0.X, gclass.gstruct84_0.Y, GEnum186.None));
						}
					}
					else if (gclass.int_0 - this.gclass1095_0.int_1 > gclass2.int_1 + this.gclass1095_0.int_1 + 50)
					{
						if (!(gclass2 is GClass1062) && gclass.int_0 - gclass2.int_1 < 1000)
						{
							GClass724.smethod_1(list_, new GClass1183(gclass2.int_1 + this.gclass1095_0.int_1, gclass2.GetEndPosition().X, gclass2.GetEndPosition().Y, GEnum186.None));
						}
						if (!(gclass is GClass1062))
						{
							GClass724.smethod_1(list_, new GClass1183(gclass.int_0 - this.gclass1095_0.int_1, gclass.gstruct84_0.X, gclass.gstruct84_0.Y, GEnum186.None));
						}
					}
					else if (gclass.int_0 - this.gclass1095_0.int_2 > gclass2.int_1 + this.gclass1095_0.int_2 + 50)
					{
						if (!(gclass2 is GClass1062) && gclass.int_0 - gclass2.int_1 < 1000)
						{
							GClass724.smethod_1(list_, new GClass1183(gclass2.int_1 + this.gclass1095_0.int_2, gclass2.GetEndPosition().X, gclass2.GetEndPosition().Y, GEnum186.None));
						}
						if (!(gclass is GClass1062))
						{
							GClass724.smethod_1(list_, new GClass1183(gclass.int_0 - this.gclass1095_0.int_2, gclass.gstruct84_0.X, gclass.gstruct84_0.Y, GEnum186.None));
						}
					}
				}
				GStruct84 gstruct2 = gclass.gstruct84_0;
				GEnum264 genum264_ = genum;
				float num5 = -1f;
				if (gclass is GClass1062)
				{
					gstruct2.X = list_[list_.Count - 1].float_0;
					gstruct2.Y = list_[list_.Count - 1].float_1;
					GStruct84 gstruct3 = gstruct - gstruct2;
					float num6 = gstruct3.Length();
					float float_ = (float)Math.Sqrt((double)(num6 * num6 - 2500f));
					if (num6 <= 50f)
					{
						gstruct2 = ((gstruct3.Length() <= 0f) ? (gstruct + new GStruct84(0f, -50f)) : (gstruct - gstruct3 * (50f / gstruct3.Length())));
					}
					else
					{
						float num7 = (float)Math.Asin((double)(50f / num6));
						num5 = ((num7 <= 0f) ? 1f : -1f);
						gstruct3.X = gstruct3.X * (float)Math.Cos((double)num7) - gstruct3.Y * (float)Math.Sin((double)num7);
						gstruct3.Y = gstruct3.X * (float)Math.Sin((double)num7) + gstruct3.Y * (float)Math.Cos((double)num7);
						gstruct3.Normalize();
						gstruct3 *= float_;
						gstruct2 += gstruct3;
						genum264_ = (GEnum264)2;
					}
				}
				if (list_.Count > 0)
				{
					GClass1183 gclass3 = list_[list_.Count - 1];
					int num8 = gclass.int_0 - (int)Math.Max(0.0, (double)(this.gclass1095_0.int_0 - num3));
					if (num8 > gclass3.int_0)
					{
						gclass3 = new GClass1183(num8, gclass3.float_0, gclass3.float_1, gclass3.genum186_0);
						GClass724.smethod_1(list_, gclass3);
					}
					GStruct84 gstruct84_ = new GStruct84(gclass3.float_0, gclass3.float_1);
					GClass1097 gclass4 = this.gclass1095_0 as GClass1097;
					double num9 = GClass1095.smethod_5((double)(gclass.int_0 - gclass3.int_0), GClass942.genum148_0);
					if (gclass4 != null && num9 > 0.0 && ((double)(gstruct84_ - gstruct2).Length() > (double)gclass4.float_0 * (1.5 + 100.0 / num9) || num9 >= 266.0))
					{
						for (float num10 = (float)gclass3.int_0 + num2; num10 < (float)gclass.int_0; num10 += num2)
						{
							GStruct84 gstruct4 = GClass1614.smethod_11(gstruct84_, gstruct2, (double)num10, (double)gclass3.int_0, (float)gclass.int_0, genum264_);
							GClass724.smethod_1(list_, new GClass1183((int)num10, gstruct4.X, gstruct4.Y, gclass3.genum186_0));
						}
						num = 0;
					}
					else
					{
						num++;
					}
				}
				GEnum186 genum2 = (num % 2 == 0) ? GEnum186.Left1 : GEnum186.Right1;
				GClass1183 gclass5 = new GClass1183(gclass.int_0, gstruct2.X, gstruct2.Y, genum2);
				GClass1183 gclass6 = new GClass1183(gclass.int_1 + num4, gclass.GetEndPosition().X, gclass.GetEndPosition().Y, GEnum186.None);
				int num11 = GClass724.smethod_0(list_, gclass5) - 1;
				if (num11 >= 0)
				{
					GEnum186 genum186_ = list_[num11].genum186_0;
					if (genum186_ != GEnum186.None)
					{
						if (genum186_ == genum2)
						{
							genum2 = ((GEnum186.Left1 | GEnum186.Right1) & ~genum2);
							gclass5.method_0(genum2);
						}
						int num12 = GClass724.smethod_0(list_, gclass6);
						if (num11 < list_.Count - 1)
						{
							list_.RemoveRange(num11 + 1, Math.Max(0, num12 - (num11 + 1)));
						}
						for (int j = num11 + 1; j < list_.Count; j++)
						{
							if (j < list_.Count - 1 || list_[j].genum186_0 == genum186_)
							{
								list_[j].method_0(genum2);
							}
						}
					}
				}
				GClass724.smethod_1(list_, gclass5);
				if (gclass is GClass1063)
				{
					GStruct84 gstruct5 = gstruct2 - gstruct;
					float num13 = (gstruct5.Length() == 0f) ? 0f : ((float)Math.Atan2((double)gstruct5.Y, (double)gstruct5.X));
					float num15;
					for (float num14 = (float)gclass.int_0 + num2; num14 < (float)gclass.int_1; num14 += num2)
					{
						num15 = (float)GClass1095.smethod_6((double)(num14 - (float)gclass.int_0)) * num5;
						GStruct84 gstruct6 = gstruct + GClass724.smethod_2(num15 / 20f + num13, 50f);
						GClass724.smethod_1(list_, new GClass1183((int)num14, gstruct6.X, gstruct6.Y, genum2));
					}
					num15 = (float)GClass1095.smethod_6((double)(gclass.int_1 - gclass.int_0)) * num5;
					GStruct84 gstruct7 = gstruct + GClass724.smethod_2(num15 / 20f + num13, 50f);
					GClass724.smethod_1(list_, new GClass1183(gclass.int_1, gstruct7.X, gstruct7.Y, genum2));
					gclass6.float_0 = gstruct7.X;
					gclass6.float_1 = gstruct7.Y;
				}
				else if (gclass is GClass1058)
				{
					GClass1058 gclass7 = gclass as GClass1058;
					int num16 = 0;
					foreach (GClass1413 gclass8 in gclass7.gclass1362_1.list_0.FindAll(new Predicate<GClass1413>(GClass724.GClass968.Instance.method_1)))
					{
						if (num16 == 0 || (float)(gclass8.int_1 - num16) >= num2)
						{
							if ((float)(gclass8.int_1 - gclass8.int_0) > num2 * 2f)
							{
								for (float num17 = (float)gclass8.int_0 + num2; num17 < (float)gclass8.int_1; num17 += num2)
								{
									GStruct84 gstruct8 = GClass1614.smethod_11(gclass8.gstruct84_0, gclass8.gstruct84_1, (double)num17, (double)gclass8.int_0, (float)gclass8.int_1, gclass8.genum264_0);
									GClass724.smethod_1(list_, new GClass1183((int)num17, gstruct8.X, gstruct8.Y, genum2));
								}
							}
							else
							{
								GClass724.smethod_1(list_, new GClass1183(gclass8.int_0, gclass8.gstruct84_0.X, gclass8.gstruct84_0.Y, genum2));
								num16 = gclass8.int_0;
							}
						}
					}
					GClass724.smethod_1(list_, new GClass1183(gclass.int_1, gclass.GetEndPosition().X, gclass.GetEndPosition().Y, genum2));
				}
				if (list_[list_.Count - 1].int_0 <= gclass6.int_0)
				{
					GClass724.smethod_1(list_, gclass6);
				}
			}
		}
		GClass567.gclass934_0.list_1 = GClass1328.gclass934_0.list_1;
		GClass567.gclass934_0.string_1 = "osu!";
	}

	// Token: 0x06003500 RID: 13568 RVA: 0x0015DE64 File Offset: 0x0015C064
	internal virtual double CalculateHealthDrain()
	{
		double num = 0.05;
		double double_ = (double)GClass1117.smethod_4(GEnum170.DrainRate, GClass1507.smethod_4().float_2);
		double difficultyRange = this.gclass1095_0.GetDifficultyRange(double_, 195.0, 160.0, 60.0);
		double difficultyRange2 = this.gclass1095_0.GetDifficultyRange(double_, 198.0, 170.0, 80.0);
		double difficultyRange3 = this.gclass1095_0.GetDifficultyRange(double_, 198.0, 180.0, 80.0);
		double difficultyRange4 = this.gclass1095_0.GetDifficultyRange(double_, 8.0, 4.0, 0.0);
		for (;;)
		{
			IL_463:
			this.int_1 = 0;
			this.gclass729_0.ResetToFull();
			this.gclass717_0.SetCombo(0);
			GClass567.gclass934_0.ResetJudgements(false);
			double num2 = this.gclass729_0.method_2();
			int num3 = this.gclass1095_0.list_3[0].int_0 - this.gclass1095_0.int_0;
			bool flag = false;
			int count = this.gclass567_0.gclass635_0.list_0.Count;
			int num4 = 0;
			int num5 = 0;
			int i = 0;
			while (i < this.gclass1095_0.int_18)
			{
				GClass1056 gclass = this.gclass1095_0.list_3[i];
				int num6 = num3;
				int num7 = 0;
				if (count > 0 && num4 < count)
				{
					GClass629 gclass2 = this.gclass567_0.gclass635_0.list_0[num4];
					if (gclass2.int_2 >= num6 && gclass2.int_0 <= gclass.int_0)
					{
						num7 = ((GClass1507.smethod_4().int_6 < 8) ? gclass2.GetDuration() : (gclass2.int_0 - num6));
						num4++;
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
					double num8 = num * (double)(gclass.int_1 - gclass.int_0);
					double num9 = Math.Max(0.0, num8 - this.gclass729_0.method_2());
					this.gclass729_0.Drain(num8);
					if (gclass.HasObjectType(GEnum165.Slider))
					{
						GClass1058 gclass3 = (GClass1058)gclass;
						int num10 = gclass3.list_8.Count + 2;
						int num11 = gclass3.list_9.Count - gclass3.list_8.Count - 1;
						this.int_1 += num10 + num11 - 1;
						for (int j = 0; j < num10; j++)
						{
							this.ApplyJudgement((GEnum162)64, gclass);
						}
						for (int k = 0; k < num11; k++)
						{
							this.ApplyJudgement((GEnum162)8, gclass);
						}
					}
					else if (gclass.HasObjectType(GEnum165.Spinner))
					{
						GClass1063 gclass4 = (GClass1063)gclass;
						for (int l = 0; l < gclass4.int_16; l++)
						{
							this.ApplyJudgement((GEnum162)8192, gclass);
						}
					}
					if (num9 <= 0.0 || this.gclass729_0.method_2() - num9 > difficultyRange)
					{
						if (i != this.gclass1095_0.int_18 - 1 && !this.gclass1095_0.list_3[i + 1].IsNewCombo())
						{
							this.ApplyJudgement((GEnum162)1024, gclass);
						}
						else
						{
							this.ApplyJudgement((GEnum162)1028, gclass);
							if (this.gclass729_0.method_2() < difficultyRange2 && ++num5 > 2)
							{
								this.double_0 *= 1.07;
								this.double_1 *= 1.03;
								flag = true;
								break;
							}
						}
						this.int_1++;
						gclass.double_1 = this.gclass729_0.method_2();
						i++;
						continue;
					}
					flag = true;
					num *= 0.96;
				}
				else
				{
					flag = true;
					num *= 0.96;
				}
				IL_3A5:
				if (!flag && this.gclass729_0.method_2() < difficultyRange3)
				{
					flag = true;
					num *= 0.94;
					this.double_0 *= 1.01;
					this.double_1 *= 1.01;
				}
				double num12 = (this.gclass729_0.method_4() - 200.0) / (double)this.gclass1095_0.int_18;
				if (!flag && num12 < difficultyRange4)
				{
					flag = true;
					num *= 0.96;
					this.double_0 *= 1.02;
					this.double_1 *= 1.01;
				}
				if (flag)
				{
					goto IL_463;
				}
				goto IL_4E5;
			}
			goto IL_3A5;
		}
		IL_4E5:
		if (GClass1187.bool_15)
		{
			GClass568 gclass5 = this.gclass567_0 as GClass568;
			if (gclass5 != null)
			{
				gclass5.int_43 = GClass567.gclass934_0.GetScore();
				gclass5.int_42 = this.gclass717_0.GetCombo();
			}
		}
		return num;
	}

	// Token: 0x04002745 RID: 10053
	private GClass1360 gclass1360_2;

	// Token: 0x04002746 RID: 10054
	private List<GClass1360> list_0 = new List<GClass1360>();

	// Token: 0x04002747 RID: 10055
	private GClass1380 gclass1380_1;

	// Token: 0x04002748 RID: 10056
	private static IComparer<GClass1183> icomparer_0 = new GClass724.GClass969();

	// Token: 0x02000704 RID: 1796
	[Attribute2]
	[Serializable]
	public sealed class GClass968
	{
		// Token: 0x06003502 RID: 13570 RVA: 0x0001EEA7 File Offset: 0x0001D0A7
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Fade;
		}

		// Token: 0x06003503 RID: 13571 RVA: 0x0001DD50 File Offset: 0x0001BF50
		internal bool method_1(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Movement;
		}

		// Token: 0x04002749 RID: 10057
		public static readonly GClass724.GClass968 Instance = new GClass724.GClass968();

		// Token: 0x0400274A RID: 10058
		public static Predicate<GClass1413> predicate;

		// Token: 0x0400274B RID: 10059
		public static Predicate<GClass1413> predicate2;
	}

	// Token: 0x02000705 RID: 1797
	[Attribute2]
	public sealed class GClass969 : IComparer<GClass1183>
	{
		// Token: 0x06003506 RID: 13574 RVA: 0x00027494 File Offset: 0x00025694
		public int Compare(GClass1183 x, GClass1183 y)
		{
			return x.int_0.CompareTo(y.int_0);
		}
	}
}
