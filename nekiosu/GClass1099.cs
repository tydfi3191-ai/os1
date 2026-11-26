using System;
using System.Collections.Generic;

// Token: 0x02000789 RID: 1929
public sealed class GClass1099 : GClass1095
{
	// Token: 0x06003896 RID: 14486 RVA: 0x00178408 File Offset: 0x00176608
	internal GClass1099(bool bool_5 = true) : base(bool_5)
	{
		this.bool_4 = bool_5;
		this.int_31 = 0;
		this.int_32 = 0;
	}

	// Token: 0x06003897 RID: 14487 RVA: 0x00009E06 File Offset: 0x00008006
	protected override bool UsesFullWindowCoordinates()
	{
		return true;
	}

	// Token: 0x06003898 RID: 14488 RVA: 0x000294CE File Offset: 0x000276CE
	internal override GClass1056 GetLastGameplayHitObject()
	{
		return this.gclass1056_2;
	}

	// Token: 0x06003899 RID: 14489 RVA: 0x00178470 File Offset: 0x00176670
	protected override void OnBeatmapChanged()
	{
		if (this.gclass1405_0 != null)
		{
			this.gclass1005_0 = new GClass1005(GClass651.smethod_16(GClass1005.smethod_3(this.gclass1051_0, this.gclass615_0), this.gclass615_0), false, 0f, 480f, float.NaN, 1f, 0, 0);
		}
		else
		{
			this.gclass1005_0 = new GClass1005(this);
		}
		this.gclass1069_0 = new GClass1069[this.gclass1005_0.list_0.Count];
		this.int_30 = new int[this.gclass1005_0.list_0.Count];
		this.int_29 = new int[this.gclass1005_0.list_0.Count];
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>(this.gclass1005_0.list_0.Count);
		Random random = new Random(GClass567.int_4);
		for (int i = 0; i < this.gclass1005_0.list_0.Count; i++)
		{
			if (this.gclass1005_0.method_40() && i == 0)
			{
				if (this.gclass1005_0.method_41())
				{
					this.int_29[0] = this.gclass1005_0.list_0.Count - 1;
					dictionary[this.gclass1005_0.list_0.Count - 1] = true;
				}
				else
				{
					this.int_29[0] = 0;
					dictionary[0] = true;
				}
			}
			else
			{
				int num = random.Next(0, this.gclass1005_0.list_0.Count);
				while (dictionary.ContainsKey(num))
				{
					num = random.Next(0, this.gclass1005_0.list_0.Count);
				}
				this.int_29[i] = num;
				dictionary[num] = true;
			}
		}
		dictionary.Clear();
	}

	// Token: 0x0600389A RID: 14490 RVA: 0x000294D6 File Offset: 0x000276D6
	public override void Dispose()
	{
		if (this.gclass1005_0 != null)
		{
			this.gclass1005_0.Dispose();
		}
		base.Dispose();
	}

	// Token: 0x0600389B RID: 14491 RVA: 0x00178628 File Offset: 0x00176828
	protected override void OnHitObjectsReloading()
	{
		this.int_23 = int.MaxValue;
		this.int_24 = int.MinValue;
		this.int_25 = int.MinValue;
		this.int_26 = 0;
		this.int_27 = 0;
		this.gclass1056_2 = null;
		Array.Clear(this.gclass1069_0, 0, this.gclass1069_0.Length);
		Array.Clear(this.int_30, 0, this.int_30.Length);
		if (this.bool_4)
		{
			foreach (GClass996 gclass in this.gclass1005_0.list_0)
			{
				gclass.method_21(false);
			}
		}
	}

	// Token: 0x0600389C RID: 14492 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool UsesComboEndJudgements()
	{
		return false;
	}

	// Token: 0x0600389D RID: 14493 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool UsesComboColours()
	{
		return false;
	}

	// Token: 0x0600389E RID: 14494 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool UsesHitLighting()
	{
		return false;
	}

	// Token: 0x0600389F RID: 14495 RVA: 0x000294F1 File Offset: 0x000276F1
	internal override GClass1083 CreateHitObjectFactory()
	{
		return new GClass1086(this);
	}

	// Token: 0x060038A0 RID: 14496 RVA: 0x001786E8 File Offset: 0x001768E8
	private int method_58(double double_2)
	{
		if ((this.gclass615_0 & GEnum148.HardRock) > GEnum148.None)
		{
			double_2 /= 1.4;
		}
		else if ((this.gclass615_0 & GEnum148.Easy) > GEnum148.None)
		{
			double_2 *= 1.4;
		}
		if ((this.gclass615_0 & GEnum148.DoubleTime) > GEnum148.None)
		{
			double_2 *= GClass1124.smethod_16(this.gclass615_0, this.gclass1123_0);
		}
		else if ((this.gclass615_0 & GEnum148.HalfTime) > GEnum148.None)
		{
			double_2 *= GClass1124.smethod_16(this.gclass615_0, this.gclass1123_0);
		}
		return (int)double_2;
	}

	// Token: 0x060038A1 RID: 14497 RVA: 0x00178790 File Offset: 0x00176990
	public override double GetDifficultyRange(double double_2, double double_3, double double_4, double double_5)
	{
		if (double_2 > 5.0)
		{
			return double_4 + (double_5 - double_4) * (double_2 - 5.0) / 5.0;
		}
		if (double_2 < 5.0)
		{
			return double_4 - (double_4 - double_3) * (5.0 - double_2) / 5.0;
		}
		return double_4;
	}

	// Token: 0x060038A2 RID: 14498 RVA: 0x001787F0 File Offset: 0x001769F0
	internal override void RecalculateDifficulty(bool bool_5, bool bool_6, bool bool_7 = false)
	{
		base.RecalculateDifficulty(bool_5, bool_6, true);
		if (this.gclass1051_0 != null)
		{
			GClass934 gclass934_ = GClass567.gclass934_0;
			if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) != null)
			{
				this.int_21 = this.method_58(this.GetDifficultyRange((double)base.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3), 22.4, 19.4, 13.9));
				this.int_3 = this.method_58(this.GetDifficultyRange((double)base.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3), 64.0, 49.0, 34.0));
				this.int_22 = this.method_58(this.GetDifficultyRange((double)base.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3), 97.0, 82.0, 67.0));
				this.int_2 = this.method_58(this.GetDifficultyRange((double)base.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3), 127.0, 112.0, 97.0));
				this.int_1 = this.method_58(this.GetDifficultyRange((double)base.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3), 151.0, 136.0, 121.0));
				this.int_20 = (int)this.GetDifficultyRange((double)base.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3), 188.0, 173.0, 158.0);
				return;
			}
			if (this.gclass1051_0.method_2() == GEnum149.OsuMania)
			{
				float num = Math.Min(10f, Math.Max(0f, 10f - base.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3)));
				this.int_21 = this.method_58(16.0);
				this.int_3 = this.method_58((double)(34f + 3f * num));
				this.int_22 = this.method_58((double)(67f + 3f * num));
				this.int_2 = this.method_58((double)(97f + 3f * num));
				this.int_1 = this.method_58((double)(121f + 3f * num));
				this.int_20 = this.method_58((double)(158f + 3f * num));
				return;
			}
			if (Math.Round((double)base.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3)) > 4.0)
			{
				this.int_21 = this.method_58(16.0);
				this.int_3 = this.method_58(34.0);
				this.int_22 = this.method_58(67.0);
				this.int_2 = this.method_58(97.0);
				this.int_1 = this.method_58(121.0);
				this.int_20 = this.method_58(158.0);
				return;
			}
			this.int_21 = this.method_58(16.0);
			this.int_3 = this.method_58(47.0);
			this.int_22 = this.method_58(77.0);
			this.int_2 = this.method_58(97.0);
			this.int_1 = this.method_58(121.0);
			this.int_20 = this.method_58(158.0);
		}
	}

	// Token: 0x060038A3 RID: 14499 RVA: 0x00178B9C File Offset: 0x00176D9C
	internal int method_59(int int_33)
	{
		int num = int_33;
		if ((this.gclass615_0 & GEnum148.Random) > GEnum148.None)
		{
			num = this.int_29[int_33];
		}
		else if (this.gclass1005_0.method_41())
		{
			num = ((int_33 != 0) ? (int_33 - 1) : (this.gclass1005_0.list_0.Count - 1));
		}
		if ((this.gclass615_0 & GEnum148.Mirror) > GEnum148.None)
		{
			num = this.gclass1005_0.list_0.Count - 1 - num;
		}
		return num;
	}

	// Token: 0x060038A4 RID: 14500 RVA: 0x00178C1C File Offset: 0x00176E1C
	private void method_60(GClass1069 gclass1069_1)
	{
		GEnum160 genum160_ = gclass1069_1.genum160_0;
		if (genum160_ == (GEnum160)0)
		{
			this.int_26++;
			return;
		}
		if (genum160_ != (GEnum160)1)
		{
			return;
		}
		this.int_27++;
	}

	// Token: 0x060038A5 RID: 14501 RVA: 0x000294F9 File Offset: 0x000276F9
	internal override void AddHitObject(GClass1056 gclass1056_3, bool bool_5 = false, bool bool_6 = false)
	{
		base.AddHitObject(gclass1056_3, bool_5, false);
	}

	// Token: 0x060038A6 RID: 14502 RVA: 0x00178C58 File Offset: 0x00176E58
	private void method_61(GClass1069 gclass1069_1)
	{
		if (gclass1069_1.int_0 < this.int_23)
		{
			this.int_23 = gclass1069_1.int_0;
		}
		if (gclass1069_1.int_1 > this.int_24)
		{
			this.int_24 = gclass1069_1.int_1;
			this.gclass1056_2 = gclass1069_1;
		}
		if (gclass1069_1.int_1 - gclass1069_1.int_0 > this.int_25)
		{
			this.int_25 = gclass1069_1.int_1 - gclass1069_1.int_0;
		}
		this.method_60(gclass1069_1);
		this.AddHitObject(gclass1069_1, false, false);
	}

	// Token: 0x060038A7 RID: 14503 RVA: 0x00178CD8 File Offset: 0x00176ED8
	protected internal override void AddCircle(GClass1067 gclass1067_0)
	{
		GClass1069 gclass = gclass1067_0 as GClass1069;
		if (gclass != null)
		{
			this.method_61(gclass);
			return;
		}
		foreach (GClass1069 gclass1069_ in ((GClass1068)gclass1067_0).list_3)
		{
			this.method_61(gclass1069_);
		}
	}

	// Token: 0x060038A8 RID: 14504 RVA: 0x00178D44 File Offset: 0x00176F44
	protected internal override void AddSlider(GClass1057 gclass1057_0)
	{
		foreach (GClass1069 gclass1069_ in ((GClass1060)gclass1057_0).list_13)
		{
			this.method_61(gclass1069_);
		}
	}

	// Token: 0x060038A9 RID: 14505 RVA: 0x00178DA0 File Offset: 0x00176FA0
	protected internal override void AddSpinner(GClass1062 gclass1062_0)
	{
		foreach (GClass1069 gclass1069_ in ((GClass1065)gclass1062_0).list_3)
		{
			this.method_61(gclass1069_);
		}
	}

	// Token: 0x060038AA RID: 14506 RVA: 0x00178DFC File Offset: 0x00176FFC
	protected internal override void PrepareHitObjects()
	{
		this.int_0 = Math.Max((int)GClass1004.smethod_6(0, this.gclass1005_0.gclass647_0.HitPosition), this.int_25) + 200;
		this.int_28 = this.int_26 + this.int_27;
		this.gclass1051_0.method_2();
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (gclass934_ != null && (gclass934_.gclass615_0 & GEnum148.Perfect) > GEnum148.None)
		{
			this.bool_3 = true;
		}
		this.method_62(-1);
	}

	// Token: 0x060038AB RID: 14507 RVA: 0x00178E84 File Offset: 0x00177084
	internal void method_62(int int_33)
	{
		if (!this.bool_4)
		{
			return;
		}
		bool flag = false;
		bool upsideDown = this.gclass1005_0.gclass647_0.UpsideDown;
		if (int_33 > this.int_24)
		{
			return;
		}
		if (GClass1519.genum277_0 == (GEnum277)1)
		{
			GClass1519.smethod_106();
			flag = true;
		}
		if (this.list_7 != null)
		{
			this.list_7.ForEach(new Action<GClass1360>(GClass1099.GClass1018.instance.method_0));
			this.list_7.Clear();
		}
		else
		{
			this.list_7 = new List<GClass1360>();
		}
		foreach (GClass1056 gclass in this.list_3)
		{
			if (!((GClass1069)gclass).bool_11)
			{
				gclass.list_1.ForEach(new Action<GClass1360>(GClass1099.GClass1018.instance.method_1));
			}
		}
		foreach (GClass1005 gclass2 in this.gclass1005_0)
		{
			gclass2.gclass1405_3.method_14(false);
			gclass2.gclass1405_3.method_1(true);
		}
		List<GClass1539> list = (this.gclass1051_0.method_2() != GEnum149.OsuMania) ? this.gclass1051_0.method_82() : this.gclass1051_0.list_2;
		if (list.Count != 0 && this.list_3.Count != 0)
		{
			this.list_8 = new List<GClass1539>();
			this.list_9 = new List<GClass1539>();
			double double_ = list[0].double_0;
			foreach (GClass1539 gclass3 in list)
			{
				GClass1539 gclass4 = new GClass1539();
				gclass4.method_1(false);
				gclass4.double_0 = ((gclass3.double_0 < 0.0) ? (double_ * (double)gclass3.method_5()) : gclass3.double_0);
				gclass4.genum226_0 = gclass3.genum226_0;
				gclass4.double_1 = gclass3.double_1;
				gclass4.genum227_0 = gclass3.genum227_0;
				if (this.list_8.Count > 0 && gclass4.double_1 <= this.list_8[this.list_8.Count - 1].double_1)
				{
					this.list_8.RemoveAt(this.list_8.Count - 1);
				}
				if (this.list_8.Count == 0 || gclass4.double_0 != this.list_8[this.list_8.Count - 1].double_0)
				{
					this.list_8.Add(gclass4);
				}
				if (gclass3.double_0 >= 0.0)
				{
					this.list_9.Add(gclass4);
					double_ = gclass4.double_0;
				}
			}
			double num;
			for (num = list[0].double_1; num >= 0.0; num -= list[0].double_0 * (double)list[0].genum226_0)
			{
			}
			num -= list[0].double_0 * (double)list[0].genum226_0;
			this.list_8[0].double_1 = num;
			this.list_9[0].double_1 = num;
			this.list_8.Add(new GClass1539
			{
				double_1 = double.PositiveInfinity
			});
			for (int i = 0; i < this.list_3.Count; i++)
			{
				GClass1069 gclass5 = (GClass1069)this.list_3[i];
				GClass1070 gclass6 = this.list_3[i] as GClass1070;
				if (!gclass5.bool_11)
				{
					float num2 = this.method_67(gclass5.gclass1362_0);
					this.method_63(gclass5.gclass1362_0, (double)gclass5.int_0, (double)num2, 0f, 0.0);
					if (gclass6 != null)
					{
						float num3 = this.method_67(gclass6.gclass1362_2);
						this.method_63(gclass6.gclass1362_2, (double)gclass5.int_1, (double)num3, 0f, 0.0);
						this.method_63(gclass6.gclass1362_1, (double)gclass5.int_0, (double)(num2 / 2f), (0f - num2) / 2f, (double)(gclass5.int_1 - gclass5.int_0));
						float num4 = 0f;
						float num5 = 0f;
						if (gclass6.float_0 > 0f)
						{
							num4 = gclass6.gclass1362_1.list_0.Find(new Predicate<GClass1413>(GClass1099.GClass1018.instance.method_3)).float_0;
							num5 = gclass6.gclass1362_1.list_0.FindLast(new Predicate<GClass1413>(GClass1099.GClass1018.instance.method_4)).float_1;
						}
						float num6 = Math.Abs(num5 - num4) * 1.6f;
						gclass6.gclass1362_1.gstruct84_2.Y = (gclass6.gclass1362_1.method_41() ? -1f : 1f);
						if (gclass6.gclass1362_1.bool_17)
						{
							gclass6.gclass1362_1.bool_8 = false;
							gclass6.gclass1362_1.bool_17 = false;
							gclass6.gclass1362_1.ResetSourceRectangle();
						}
						GEnum157 genum = this.gclass1005_0.gclass647_0.method_20(gclass5.gclass996_0);
						if (genum == GEnum157.Stretch)
						{
							GClass1362 gclass1362_ = gclass6.gclass1362_1;
							gclass1362_.gstruct84_2.Y = gclass1362_.gstruct84_2.Y * (num6 / (float)gclass6.gclass1362_1.int_2);
						}
						else
						{
							gclass6.gclass1362_1.bool_8 = true;
							GClass1362 gclass1362_2 = gclass6.gclass1362_1;
							gclass1362_2.gstruct84_2.Y = gclass1362_2.gstruct84_2.Y * this.gclass1005_0.method_36();
							float num7 = (float)gclass6.gclass1362_1.int_2 / this.gclass1005_0.method_36();
							gclass6.gclass1362_1.int_2 = (gclass6.gclass1362_1.int_6 = (int)(num6 / this.gclass1005_0.method_36()));
							gclass6.gclass1362_1.bool_17 = true;
							if (genum != GEnum157.RepeatTop)
							{
								if (genum != GEnum157.RepeatTopAndBottom)
								{
									gclass6.gclass1362_1.int_5 = 0;
								}
								else
								{
									gclass6.gclass1362_1.int_5 = (int)((num7 - num6) / 2f);
								}
							}
							else
							{
								gclass6.gclass1362_1.int_5 = (int)(num7 - num6);
							}
						}
						gclass6.gclass1362_1.UpdateOriginOffset();
						if (gclass6.bool_14 || gclass6.bool_15)
						{
							this.method_69(gclass6);
						}
						if (gclass6.bool_15)
						{
							this.method_70(gclass6);
						}
					}
					gclass5.gclass996_0.method_0().gclass1405_3.method_13<GClass1360>(gclass5.list_1);
				}
			}
			if (!GClass1486.gclass1491_76)
			{
				GStruct88 gstruct88_ = this.gclass1005_0.gclass647_0.method_15("Barline");
				for (int j = 0; j < this.list_9.Count; j++)
				{
					double num8 = this.list_9[j].double_1;
					double num9 = (double)(this.int_24 + 1);
					if (j + 1 < this.list_9.Count)
					{
						num9 = this.list_9[j + 1].double_1 - 1.0;
					}
					if (num9 >= (double)(int_33 - 1000))
					{
						while (num8 < num9)
						{
							foreach (GClass1005 gclass7 in this.gclass1005_0)
							{
								if (num8 > this.list_9[j].double_1 || (this.list_9[j].genum227_0 & (GEnum227)8) == (GEnum227)0)
								{
									GClass1360 gclass8 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.CentreLeft, (GEnum263)1, new GStruct84(0f, -100f), 0.62f, false, gstruct88_, null);
									gclass8.gstruct84_2 = new GStruct84(gclass7.float_0 * 1.6f, this.gclass1005_0.gclass647_0.BarlineHeight);
									this.method_63(gclass8, num8, (double)this.gclass1005_0.gclass647_0.BarlineHeight, 0f, 0.0);
									this.list_7.Add(gclass8);
									gclass7.gclass1405_3.method_11(gclass8);
								}
							}
							double num10 = this.list_9[j].double_0 * (double)this.list_9[j].genum226_0;
							if (num10 < 0.001)
							{
								break;
							}
							num8 += num10;
						}
					}
				}
			}
			int num11 = this.int_23 - 1000;
			int num12 = 0;
			while ((double)num11 > this.list_8[0].double_1 && num12 < 3)
			{
				foreach (GClass1005 gclass9 in this.gclass1005_0)
				{
					GClass1360 gclass10 = new GClass1360(this.gclass1005_0.gclass647_0.method_16("WarningArrow", "mania-warningarrow", this.gclass1005_0.method_7()), (GEnum196)6, this.gclass1005_0.method_50(GEnum275.TopCentre), (GEnum263)1, new GStruct84(gclass9.float_0 / 2f, 0f), 0.63f, false, GStruct88.White, null);
					if (GClass651.gclass646_0.Version >= 2.4 || gclass9.method_36() < 1f)
					{
						gclass10.float_2 = gclass9.method_38();
					}
					gclass10.method_42(upsideDown);
					this.method_63(gclass10, (double)num11, (double)(0f - this.method_67(gclass10)), 0f, 0.0);
					this.list_7.Add(gclass10);
					gclass9.gclass1405_3.method_11(gclass10);
				}
				num11 -= 1000;
				num12++;
			}
			foreach (GClass1005 gclass11 in this.gclass1005_0)
			{
				gclass11.gclass1405_3.method_1(false);
			}
			if (flag)
			{
				GClass1519.smethod_106();
			}
			return;
		}
	}

	// Token: 0x060038AC RID: 14508 RVA: 0x0017994C File Offset: 0x00177B4C
	private void method_63(GClass1360 gclass1360_0, double double_2, double double_3, float float_4, double double_4)
	{
		int int_ = GClass1099.smethod_16(double_2, this.list_8);
		this.method_64(gclass1360_0, double_2, int_, double_3, float_4);
		this.method_65(gclass1360_0, double_2, int_, double_3, float_4, double_4);
		gclass1360_0.list_0.Sort();
	}

	// Token: 0x060038AD RID: 14509 RVA: 0x0017998C File Offset: 0x00177B8C
	private void method_64(GClass1360 gclass1360_0, double double_2, int int_33, double double_3, float float_4)
	{
		double num = (double)this.gclass1005_0.gclass647_0.HitPosition;
		double num2 = Math.Min(double_3, 0.0);
		for (int i = int_33; i >= 0; i--)
		{
			double num3 = this.list_8[i].double_1;
			double num4 = num - GClass1004.smethod_5(this.list_8[i].double_0, double_2 - num3);
			if (num3 != double_2)
			{
				if (num4 < num2)
				{
					num3 = double_2 - GClass1004.smethod_7(this.list_8[i].double_0, num - num2);
					num4 = num2;
				}
				gclass1360_0.list_0.Add(new GClass1413(GEnum201.MovementY, this.method_66((float)(num4 + (double)float_4)), this.method_66((float)(num + (double)float_4)), (int)num3, (int)double_2, (GEnum264)0)
				{
					byte_0 = 1
				});
				if (num4 == num2)
				{
					break;
				}
				double_2 = num3;
				num = num4;
			}
		}
	}

	// Token: 0x060038AE RID: 14510 RVA: 0x00179A6C File Offset: 0x00177C6C
	private void method_65(GClass1360 gclass1360_0, double double_2, int int_33, double double_3, float float_4, double double_4)
	{
		double num = (double)this.gclass1005_0.gclass647_0.HitPosition;
		double num2 = double.PositiveInfinity;
		double num3 = double_2 + double_4;
		byte byte_ = 2;
		int num4 = int_33;
		while (num4 + 1 < this.list_8.Count)
		{
			for (;;)
			{
				double num5 = Math.Min(this.list_8[num4 + 1].double_1, num3);
				double num6 = num + GClass1004.smethod_5(this.list_8[num4].double_0, num5 - double_2);
				if (double_2 != num5)
				{
					if (num6 > num2)
					{
						num5 = double_2 + GClass1004.smethod_7(this.list_8[num4].double_0, num2 - num);
						num6 = num2;
					}
					gclass1360_0.list_0.Add(new GClass1413(GEnum201.MovementY, this.method_66((float)num + float_4), this.method_66((float)num6 + float_4), (int)double_2, (int)num5, (GEnum264)0)
					{
						byte_0 = byte_
					});
					if (num6 == num2)
					{
						return;
					}
					double_2 = num5;
					num = num6;
				}
				if (num5 != num3)
				{
					break;
				}
				num2 = num6 - (double)this.gclass1005_0.gclass647_0.HitPosition + 480.0 + Math.Max(double_3, 0.0);
				num3 = double.PositiveInfinity;
				byte_ = 3;
			}
			num4++;
		}
	}

	// Token: 0x060038AF RID: 14511 RVA: 0x00179BBC File Offset: 0x00177DBC
	private static int smethod_16(double double_2, List<GClass1539> list_10)
	{
		GClass1539 gclass = new GClass1539();
		gclass.double_1 = double_2;
		gclass.method_1(true);
		GClass1539 item = gclass;
		int num = list_10.BinarySearch(item);
		if (num < 0)
		{
			num = ~num;
		}
		if (--num < 0)
		{
			num = 0;
		}
		return num;
	}

	// Token: 0x060038B0 RID: 14512 RVA: 0x00029504 File Offset: 0x00027704
	internal float method_66(float float_4)
	{
		float_4 = (this.gclass1005_0.method_31() ? (480f - float_4) : float_4);
		return float_4 * this.gclass1005_0.method_36();
	}

	// Token: 0x060038B1 RID: 14513 RVA: 0x0002952C File Offset: 0x0002772C
	internal float method_67(GClass1360 gclass1360_0)
	{
		return Math.Abs((float)gclass1360_0.int_2 / 1.6f * gclass1360_0.float_2 * gclass1360_0.gstruct84_2.Y / this.gclass1005_0.method_36());
	}

	// Token: 0x060038B2 RID: 14514 RVA: 0x00179BF8 File Offset: 0x00177DF8
	internal override void RebuildTimeWindowObjects()
	{
		int num = this.list_3.BinarySearch(new GClass1082(this, GClass1519.int_4 - this.int_0 - 200));
		if (num < 0)
		{
			num = ~num;
		}
		int num2 = num;
		while (num2 < this.int_18 - 1 && this.list_3[num2].int_0 <= GClass1519.int_4 + 300)
		{
			num2++;
		}
		if (num == this.int_18)
		{
			this.list_4.Clear();
			return;
		}
		this.list_4 = this.list_3.GetRange(num, 1 + num2 - num);
	}

	// Token: 0x060038B3 RID: 14515 RVA: 0x00179C90 File Offset: 0x00177E90
	internal override void UpdateTimeWindowObjects()
	{
		GClass567.bool_2 = false;
		bool[] array = new bool[this.gclass1005_0.list_0.Count];
		GClass1069[] array2 = new GClass1069[this.gclass1005_0.list_0.Count];
		GClass934 gclass934_ = GClass567.gclass934_0;
		bool flag;
		if (flag = (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) != null))
		{
			bool[] array3 = new bool[this.gclass1005_0.list_0.Count];
			for (int i = this.list_4.Count - 1; i >= 0; i--)
			{
				GClass1069 gclass = (GClass1069)this.list_4[i];
				GClass1069 gclass2 = array2[gclass.gclass996_0];
				if (!array3[gclass.gclass996_0])
				{
					if (gclass.bool_1)
					{
						array3[gclass.gclass996_0] = true;
					}
					else if (array2[gclass.gclass996_0] != null && GClass1519.int_4 >= gclass.int_0)
					{
						int num = Math.Min(gclass.int_0 + this.int_1, gclass2.int_0 - 1);
						num += Math.Max(0, gclass2.int_0 - gclass.int_0 - this.int_1 - this.int_1);
						if (GClass1519.int_4 <= num)
						{
							array2[gclass.gclass996_0] = gclass;
						}
						array3[gclass.gclass996_0] = true;
					}
					else
					{
						array2[gclass.gclass996_0] = gclass;
					}
				}
			}
		}
		foreach (GClass1056 gclass3 in this.list_4)
		{
			GClass1069 gclass4 = (GClass1069)gclass3;
			GClass1070 gclass5 = gclass4 as GClass1070;
			gclass4.Update();
			if (gclass4.bool_1)
			{
				if (!flag && gclass4.int_0 > GClass1519.int_4)
				{
					array[gclass4.gclass996_0] = true;
				}
			}
			else if (!array[gclass4.gclass996_0] && GClass1519.int_4 >= gclass4.int_0 - this.int_20 && !this.method_68(gclass3))
			{
				if (gclass4.gclass996_0.method_22() && !gclass4.gclass996_0.bool_2)
				{
					if (!flag || gclass4 == array2[gclass4.gclass996_0])
					{
						if (gclass4.genum160_0 != (GEnum160)0)
						{
							if (gclass4.genum160_0 != (GEnum160)2)
							{
								if (gclass4.genum160_0 == (GEnum160)1 && !gclass4.bool_9)
								{
									GClass567.bool_2 = true;
									gclass4.int_16 = GClass1519.int_4;
									array[gclass4.gclass996_0] = true;
									this.gclass1069_0[gclass4.gclass996_0] = null;
									gclass4.bool_9 = true;
									gclass5.int_21++;
									if (gclass5.int_21 <= 1)
									{
										GClass567.gclass567_0.method_36(gclass4, null);
									}
									this.method_72(gclass5);
									gclass4.gclass996_0.method_21(true);
									continue;
								}
								continue;
							}
						}
						gclass4.bool_9 = true;
						gclass4.int_16 = GClass1519.int_4;
						array[gclass4.gclass996_0] = true;
						this.gclass1069_0[gclass4.gclass996_0] = null;
						GClass567.gclass567_0.method_36(gclass4, null);
						this.JudgeHitObject(gclass4);
					}
				}
				else if (gclass4.gclass996_0.method_22() && gclass4.gclass996_0.bool_2)
				{
					if (gclass4.genum160_0 == (GEnum160)1 && gclass4.bool_9)
					{
						array[gclass4.gclass996_0] = true;
						this.gclass1069_0[gclass4.gclass996_0] = null;
						this.method_71(gclass5);
						GClass567.bool_2 = true;
						gclass4.gclass996_0.method_21(true);
					}
				}
				else if (!gclass4.gclass996_0.method_22())
				{
					if (gclass4.genum160_0 == (GEnum160)1)
					{
						if (gclass4.bool_9)
						{
							gclass4.bool_9 = false;
							gclass4.int_17 = GClass1519.int_4;
							gclass5.int_22++;
							if (gclass5.int_22 <= 1)
							{
								GClass567.gclass567_0.method_36(gclass4, new int?(GClass1519.int_4 - gclass4.int_1));
							}
							this.JudgeHitObject(gclass4);
						}
						else if (!gclass5.bool_10)
						{
							this.JudgeHitObject(gclass4);
						}
					}
					gclass4.gclass996_0.method_21(false);
				}
			}
		}
		if (GClass567.gclass567_0.genum99_0 != (GEnum99)2)
		{
			return;
		}
		GClass1099.GClass1019 gclass6 = new GClass1099.GClass1019();
		gclass6.int_0 = 0;
		while (gclass6.int_0 < this.gclass1005_0.list_0.Count)
		{
			GClass996 gclass7 = this.gclass1005_0.list_0[gclass6.int_0];
			if (gclass7.method_22() && !gclass7.bool_2)
			{
				this.int_30[gclass6.int_0] = GClass1519.int_4;
			}
			else if (!gclass7.method_22() && gclass7.bool_2 && this.int_30[gclass6.int_0] != 0)
			{
				int num2 = GClass1519.int_4 - this.int_30[gclass6.int_0];
				if (num2 < 20)
				{
					this.int_31 += 2;
				}
				else if (num2 < 38)
				{
					this.int_31++;
				}
				if (num2 < 100)
				{
					this.int_32++;
				}
			}
			if (!array[gclass6.int_0] && gclass7.method_22() && !gclass7.bool_2)
			{
				if (this.gclass1069_0[gclass6.int_0] == null)
				{
					GClass1069 gclass8 = (GClass1069)this.list_3.Find(new Predicate<GClass1056>(gclass6.method_0));
					this.gclass1069_0[gclass6.int_0] = gclass8;
				}
				if (this.gclass1069_0[gclass6.int_0] != null)
				{
					this.gclass1069_0[gclass6.int_0].PlayHitSound();
				}
			}
			gclass6.int_0++;
		}
	}

	// Token: 0x060038B4 RID: 14516 RVA: 0x0017A2C8 File Offset: 0x001784C8
	private bool method_68(GClass1056 gclass1056_3)
	{
		GClass1069 gclass = (GClass1069)gclass1056_3;
		GClass1070 gclass2 = gclass as GClass1070;
		float num = (float)this.int_2;
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) != null && gclass2 != null)
		{
			num *= 1.5f;
			if (GClass1519.int_4 >= gclass2.int_0 + this.int_2 && !gclass2.bool_16)
			{
				this.method_72(gclass2);
			}
		}
		if ((float)GClass1519.int_4 >= (float)gclass.int_1 + num && !gclass.bool_1)
		{
			this.JudgeHitObject(gclass);
			return true;
		}
		return false;
	}

	// Token: 0x060038B5 RID: 14517 RVA: 0x0017A354 File Offset: 0x00178554
	internal void method_69(GClass1070 gclass1070_0)
	{
		gclass1070_0.gclass1362_0.list_0.RemoveAll(new Predicate<GClass1413>(GClass1099.GClass1018.instance.method_5));
		float num = this.method_66((float)this.gclass1005_0.gclass647_0.HitPosition);
		int num2 = gclass1070_0.int_1 + this.int_1;
		gclass1070_0.gclass1362_0.list_0.Method11157(new GClass1413(GEnum201.MovementY, num, num, num2, num2, (GEnum264)0)
		{
			byte_0 = 4
		});
		GClass1357 gclass1362_ = gclass1070_0.gclass1362_2;
		GClass1357 gclass1362_2 = gclass1070_0.gclass1362_1;
		GStruct182? nullable_ = new GStruct182?(gclass1070_0.gclass996_0.method_0().method_47(0f, (float)this.gclass1005_0.gclass647_0.HitPosition - this.method_67(gclass1070_0.gclass1362_0) / 2f));
		gclass1362_2.method_5(nullable_);
		gclass1362_.method_5(nullable_);
		gclass1070_0.bool_14 = true;
	}

	// Token: 0x060038B6 RID: 14518 RVA: 0x0017A430 File Offset: 0x00178630
	internal void method_70(GClass1070 gclass1070_0)
	{
		if (!gclass1070_0.bool_14)
		{
			return;
		}
		gclass1070_0.gclass1362_0.list_0.RemoveAll(new Predicate<GClass1413>(GClass1099.GClass1018.instance.method_6));
		int num = gclass1070_0.bool_15 ? gclass1070_0.int_20 : Math.Max(gclass1070_0.int_0, GClass1519.int_4);
		this.method_65(gclass1070_0.gclass1362_0, (double)num, GClass1099.smethod_16((double)num, this.list_8), (double)this.method_67(gclass1070_0.gclass1362_0), 0f, 0.0);
		gclass1070_0.gclass1362_0.list_0.Sort();
		GStruct182 gstruct = gclass1070_0.gclass1362_1.method_4().Value;
		foreach (GClass1413 gclass in gclass1070_0.gclass1362_0.list_0)
		{
			if (gclass.genum201_0 == GEnum201.MovementY && gclass.byte_0 == 3)
			{
				float num2 = gclass.float_1 - gclass.float_0;
				GStruct182 gstruct2 = new GStruct182(gstruct.X, gstruct.Y + Math.Min(num2, 0f), gstruct.Width, gstruct.Height + Math.Abs(num2));
				GClass1413 item = new GClass1413(gstruct, gstruct2, gclass.int_0, gclass.int_1, (GEnum264)0);
				gclass1070_0.gclass1362_1.list_0.Add(item);
				gclass1070_0.gclass1362_2.list_0.Add(item);
				gstruct = gstruct2;
			}
		}
		gclass1070_0.gclass1362_1.list_0.Sort();
		gclass1070_0.gclass1362_2.list_0.Sort();
		gclass1070_0.bool_14 = false;
		gclass1070_0.bool_15 = true;
		gclass1070_0.int_20 = num;
	}

	// Token: 0x060038B7 RID: 14519 RVA: 0x0017A608 File Offset: 0x00178808
	internal GEnum162 method_71(GClass1070 gclass1070_0)
	{
		this.gclass1056_0 = gclass1070_0;
		GEnum162 genum = gclass1070_0.method_11();
		if (genum > (GEnum162)0)
		{
			base.method_22(genum, string.Empty, gclass1070_0);
		}
		return genum;
	}

	// Token: 0x060038B8 RID: 14520 RVA: 0x0017A638 File Offset: 0x00178838
	internal GEnum162 method_72(GClass1070 gclass1070_0)
	{
		this.gclass1056_0 = gclass1070_0;
		GEnum162 genum = gclass1070_0.method_12();
		if (genum == (GEnum162)0)
		{
			return genum;
		}
		if (this.gclass1005_0.gclass647_0.SeparateScore)
		{
			gclass1070_0.gclass996_0.method_0().method_17(genum);
		}
		else
		{
			foreach (GClass1005 gclass in this.gclass1005_0)
			{
				gclass.method_17(genum);
			}
		}
		if (genum > (GEnum162)0)
		{
			GClass567.gclass567_0.OnObjectHit(gclass1070_0);
			gclass1070_0.gclass996_0.method_14();
		}
		base.method_22(genum, string.Empty, gclass1070_0);
		return genum;
	}

	// Token: 0x060038B9 RID: 14521 RVA: 0x0017A6E4 File Offset: 0x001788E4
	internal override GEnum162 JudgeHitObject(GClass1056 gclass1056_3)
	{
		if (gclass1056_3.bool_1)
		{
			return (GEnum162)0;
		}
		this.gclass1056_0 = gclass1056_3;
		GEnum162 genum = gclass1056_3.GetOrCalculateJudgement();
		int num = this.list_3.BinarySearch(gclass1056_3);
		this.int_17 = ((num < 0) ? (~num) : num);
		if (genum == (GEnum162)0)
		{
			return genum;
		}
		if (this.bool_3 && genum < (GEnum162)134217728)
		{
			genum = (GEnum162)(-65536);
		}
		GClass1069 gclass = (GClass1069)gclass1056_3;
		if (this.gclass1005_0.gclass647_0.SeparateScore)
		{
			gclass.gclass996_0.method_0().method_17(genum);
		}
		else
		{
			foreach (GClass1005 gclass2 in this.gclass1005_0)
			{
				gclass2.method_17(genum);
			}
		}
		if (genum > (GEnum162)0)
		{
			GClass567.gclass567_0.OnObjectHit(gclass1056_3);
			gclass.gclass996_0.method_14();
		}
		gclass.gclass996_0.method_21(false);
		base.method_22(genum, string.Empty, gclass1056_3);
		return genum;
	}

	// Token: 0x040029CD RID: 10701
	internal int int_20 = 178;

	// Token: 0x040029CE RID: 10702
	internal int int_21 = 20;

	// Token: 0x040029CF RID: 10703
	internal int int_22 = 60;

	// Token: 0x040029D0 RID: 10704
	internal int int_23 = int.MaxValue;

	// Token: 0x040029D1 RID: 10705
	internal int int_24 = int.MinValue;

	// Token: 0x040029D2 RID: 10706
	internal int int_25 = int.MinValue;

	// Token: 0x040029D3 RID: 10707
	internal int int_26;

	// Token: 0x040029D4 RID: 10708
	internal int int_27;

	// Token: 0x040029D5 RID: 10709
	internal int int_28;

	// Token: 0x040029D6 RID: 10710
	protected List<GClass1360> list_7;

	// Token: 0x040029D7 RID: 10711
	private List<GClass1539> list_8;

	// Token: 0x040029D8 RID: 10712
	private List<GClass1539> list_9;

	// Token: 0x040029D9 RID: 10713
	private bool bool_3;

	// Token: 0x040029DA RID: 10714
	private GClass1069[] gclass1069_0;

	// Token: 0x040029DB RID: 10715
	private int[] int_29;

	// Token: 0x040029DC RID: 10716
	private int[] int_30;

	// Token: 0x040029DD RID: 10717
	internal int int_31;

	// Token: 0x040029DE RID: 10718
	private int int_32;

	// Token: 0x040029DF RID: 10719
	private GClass1056 gclass1056_2;

	// Token: 0x040029E0 RID: 10720
	private readonly bool bool_4;

	// Token: 0x0200078A RID: 1930
	[Serializable]
	public sealed class GClass1018
	{
		// Token: 0x060038BA RID: 14522 RVA: 0x00026E72 File Offset: 0x00025072
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.list_0.Clear();
		}

		// Token: 0x060038BB RID: 14523 RVA: 0x0002955F File Offset: 0x0002775F
		internal void method_1(GClass1360 gclass1360_0)
		{
			gclass1360_0.list_0.RemoveAll(new Predicate<GClass1413>(GClass1099.GClass1018.instance.method_2));
		}

		// Token: 0x060038BC RID: 14524 RVA: 0x0002957D File Offset: 0x0002777D
		internal bool method_2(GClass1413 gclass1413_0)
		{
			return (gclass1413_0.genum201_0 & (GEnum201.MovementY | GEnum201.ClipRectangle)) > GEnum201.None;
		}

		// Token: 0x060038BD RID: 14525 RVA: 0x0002958E File Offset: 0x0002778E
		internal bool method_3(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.MovementY && gclass1413_0.byte_0 == 2;
		}

		// Token: 0x060038BE RID: 14526 RVA: 0x0002958E File Offset: 0x0002778E
		internal bool method_4(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.MovementY && gclass1413_0.byte_0 == 2;
		}

		// Token: 0x060038BF RID: 14527 RVA: 0x000295A8 File Offset: 0x000277A8
		internal bool method_5(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.MovementY && gclass1413_0.byte_0 == 3;
		}

		// Token: 0x060038C0 RID: 14528 RVA: 0x000295C2 File Offset: 0x000277C2
		internal bool method_6(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.MovementY && gclass1413_0.byte_0 == 4;
		}

		// Token: 0x040029E1 RID: 10721
		public static readonly GClass1099.GClass1018 instance = new GClass1099.GClass1018();

		// Token: 0x040029E2 RID: 10722
		public static Action<GClass1360> action;

		// Token: 0x040029E3 RID: 10723
		public static Predicate<GClass1413> predicate;

		// Token: 0x040029E4 RID: 10724
		public static Action<GClass1360> action2;

		// Token: 0x040029E5 RID: 10725
		public static Predicate<GClass1413> predicate2;

		// Token: 0x040029E6 RID: 10726
		public static Predicate<GClass1413> predicate3;

		// Token: 0x040029E7 RID: 10727
		public static Predicate<GClass1413> predicate4;

		// Token: 0x040029E8 RID: 10728
		public static Predicate<GClass1413> predicate5;
	}

	// Token: 0x0200078B RID: 1931
	public sealed class GClass1019
	{
		// Token: 0x060038C3 RID: 14531 RVA: 0x000295E8 File Offset: 0x000277E8
		internal bool method_0(GClass1056 gclass1056_0)
		{
			return gclass1056_0.int_0 > GClass1519.int_4 && ((GClass1069)gclass1056_0).gclass996_0 == this.int_0;
		}

		// Token: 0x040029E9 RID: 10729
		public int int_0;
	}
}
