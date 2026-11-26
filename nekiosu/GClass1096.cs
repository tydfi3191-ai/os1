using System;
using System.Collections.Generic;

// Token: 0x020006E2 RID: 1762
public sealed class GClass1096 : GClass1095
{
	// Token: 0x06003454 RID: 13396 RVA: 0x00026EA4 File Offset: 0x000250A4
	internal GClass1096(bool bool_4 = true) : base(bool_4)
	{
		this.bool_3 = bool_4;
	}

	// Token: 0x06003455 RID: 13397 RVA: 0x00026EB4 File Offset: 0x000250B4
	public override void Dispose()
	{
		if (this.gclass1051_0 != null)
		{
			this.gclass1051_0.float_1 = this.float_4;
			this.gclass1051_0.double_0 = this.double_2;
		}
		base.Dispose();
	}

	// Token: 0x06003456 RID: 13398 RVA: 0x00026EE6 File Offset: 0x000250E6
	protected override void OnBeatmapChanged()
	{
		this.float_4 = this.gclass1051_0.float_1;
		this.double_2 = this.gclass1051_0.double_0;
	}

	// Token: 0x06003457 RID: 13399 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool UsesComboEndJudgements()
	{
		return false;
	}

	// Token: 0x06003458 RID: 13400 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool UsesComboColours()
	{
		return false;
	}

	// Token: 0x06003459 RID: 13401 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool UsesHitLighting()
	{
		return false;
	}

	// Token: 0x0600345A RID: 13402 RVA: 0x00026F0A File Offset: 0x0002510A
	internal override GClass1083 CreateHitObjectFactory()
	{
		return new GClass1084(this);
	}

	// Token: 0x0600345B RID: 13403 RVA: 0x00158DE4 File Offset: 0x00156FE4
	internal override void RecalculateDifficulty(bool bool_4, bool bool_5, bool bool_6 = true)
	{
		if (this.gclass1051_0 != null)
		{
			if (bool_6)
			{
				this.gclass1051_0.float_1 = 2f;
				this.gclass1051_0.double_0 = this.double_2 * 1.399999976158142;
			}
			base.RecalculateDifficulty(bool_4, bool_5, true);
			this.float_3 = GClass1187.gclass1387_0.method_0() / 8f * 1.42f;
			this.float_0 = this.float_3 / 2f / GClass1187.gclass1387_0.method_8();
			this.float_2 = this.float_3 / (float)GClass1095.int_9;
			if (this.gclass1405_0 != null)
			{
				this.gclass1405_0.float_4 = this.float_2;
			}
			this.int_1 = (int)this.GetDifficultyRange((double)base.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3), 135.0, 95.0, 70.0);
			this.int_2 = (int)this.GetDifficultyRange((double)base.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3), 120.0, 80.0, 50.0);
			this.int_3 = (int)this.GetDifficultyRange((double)base.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3), 50.0, 35.0, 20.0);
			double val = 5000.0;
			double num = 600.0;
			GClass1539 gclass = GClass14.ListFirstOrDefault<GClass1539>(this.gclass1051_0.list_2);
			this.int_0 = (int)Math.Min(val, num / this.GetSliderVelocityAt((int)((gclass != null) ? gclass.double_1 : 0.0)) / 0.6000000238418579 * 1000.0);
		}
	}

	// Token: 0x0600345C RID: 13404 RVA: 0x00158FA8 File Offset: 0x001571A8
	protected internal override void AddSlider(GClass1057 gclass1057_0)
	{
		GClass1059 gclass = (GClass1059)gclass1057_0;
		gclass.double_0 *= 1.399999976158142;
		double num = gclass.double_0;
		num *= (double)gclass.int_2;
		double num2 = this.double_0 * this.gclass1051_0.double_1;
		double num3 = this.gclass1051_0.method_87((double)gclass.int_0, true);
		gclass.int_1 = gclass.int_0 + (int)(num / num2 * num3);
		double sliderVelocityAt = this.GetSliderVelocityAt(gclass.int_0);
		num3 = this.gclass1051_0.method_87((double)gclass.int_0, this.gclass1051_0.int_6 < 8);
		double num4 = Math.Min(num3 / this.gclass1051_0.double_1, (double)(gclass.int_1 - gclass.int_0) / (double)gclass.int_2);
		if (num4 > 0.0 && this.gclass1051_0.method_2() != GEnum149.Taiko && num / sliderVelocityAt * 1000.0 < 2.0 * num3)
		{
			int num5 = 0;
			for (double num6 = (double)gclass.int_0; num6 <= (double)gclass.int_1 + num4 / 8.0; num6 += num4)
			{
				GClass1067 gclass2;
				if (gclass.bool_14)
				{
					gclass2 = this.gclass1083_0.CreateCircle(GStruct84.Zero, (int)num6, false, gclass.genum223_0, 0, GEnum225.None, GEnum225.None, GEnum224.Default, 0, string.Empty);
				}
				else
				{
					gclass2 = this.gclass1083_0.CreateCircle(GStruct84.Zero, (int)num6, false, gclass.list_10[num5], 0, GEnum225.None, GEnum225.None, GEnum224.Default, 0, string.Empty);
					num5 = (num5 + 1) % gclass.list_10.Count;
				}
				gclass2.nullable_0 = new double?(num6);
				this.AddHitObject(gclass2, false, true);
			}
			return;
		}
		base.AddSlider(gclass);
	}

	// Token: 0x0600345D RID: 13405 RVA: 0x00159178 File Offset: 0x00157378
	protected internal override void PrepareHitObjects()
	{
		if (GClass1187.genum113_1 == GEnum113.Edit)
		{
			return;
		}
		this.int_18 = this.list_3.Count;
		if (this.int_18 == 0 || !this.bool_3)
		{
			return;
		}
		GStruct84 gstruct = GClass1096.gstruct84_0;
		int num = GClass1187.gclass1433_0.method_0() - 40;
		double num2 = 1.0;
		GClass934 gclass934_ = GClass567.gclass934_0;
		bool flag;
		if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) != null)
		{
			flag = ((this.gclass615_0 & GEnum148.Hidden) > GEnum148.None);
		}
		else
		{
			int num3 = ((this.gclass615_0 & GEnum148.Hidden) > GEnum148.None && (this.gclass615_0 & GEnum148.HardRock) <= GEnum148.None) ? 1 : 0;
			flag = ((byte)num3 > 0);
		}
		if (flag)
		{
			num = 600;
			this.gclass1405_0.method_25(new GStruct182(0f, 0f, 640f, (float)GClass1187.gclass1433_0.method_1()));
		}
		if ((this.gclass615_0 & GEnum148.HardRock) > GEnum148.None)
		{
			num2 *= 1.399999976158142;
			GClass934 gclass934_2 = GClass567.gclass934_0;
			if (((gclass934_2 != null) ? gclass934_2.gclass1040_0 : null) == null || (this.gclass615_0 & GEnum148.Hidden) <= GEnum148.None)
			{
				num2 *= (double)((float)GClass1187.gclass1433_0.method_0() / 640f);
			}
		}
		else if ((this.gclass615_0 & GEnum148.Easy) > GEnum148.None)
		{
			num2 *= 0.800000011920929;
		}
		for (int i = 0; i < this.int_18; i++)
		{
			GClass1056 gclass = this.list_3[i];
			gclass.SetPosition(gstruct, false);
			double num4 = 300.0;
			double num5 = this.GetSliderVelocityAt(gclass.int_0) * num2;
			if (gclass is GClass1059)
			{
				GClass1059 gclass2 = (GClass1059)gclass;
				gclass2.method_47(true, num2);
				num4 += gclass2.double_0;
			}
			int num6 = (int)((double)num / num5 * 1000.0);
			int num7 = (int)(300.0 / num5 * 1000.0);
			GClass1064 gclass3 = gclass as GClass1064;
			if (gclass3 != null)
			{
				GClass1360 gclass1360_ = gclass3.gclass1360_11;
				gclass1360_.list_0.Add(new GClass1413(new GStruct84(gclass1360_.gstruct84_1.X + (float)num, gclass1360_.gstruct84_1.Y), new GStruct84(gclass1360_.gstruct84_1.X, gclass1360_.gstruct84_1.Y), gclass.int_0 - num6, gclass.int_0, (GEnum264)0));
				gclass1360_.list_0.Add(new GClass1413(new GStruct84(gclass1360_.gstruct84_1.X, gclass1360_.gstruct84_1.Y), new GStruct84(256f, 196f), gclass.int_0, gclass.int_0 + 200, (GEnum264)0));
				gclass1360_.list_0.Add(new GClass1413(GEnum201.Scale, 1f, 3f, gclass.int_0, gclass.int_0 + 200, (GEnum264)1));
				gclass1360_.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, gclass.int_0, gclass.int_0 + 200, (GEnum264)0));
			}
			else
			{
				for (int j = 0; j < gclass.list_1.Count; j++)
				{
					GClass1360 gclass4 = gclass.list_1[j];
					gclass4.list_0.Add(new GClass1413(new GStruct84(gclass4.gstruct84_1.X + (float)num, gclass4.gstruct84_1.Y), new GStruct84(gclass4.gstruct84_1.X, gclass4.gstruct84_1.Y), gclass.int_0 - num6, gclass.int_0, (GEnum264)0));
					gclass4.list_0.Add(new GClass1413(new GStruct84(gclass4.gstruct84_1.X, gclass4.gstruct84_1.Y), new GStruct84(gclass4.gstruct84_1.X - (float)num4, gclass4.gstruct84_1.Y), gclass.int_0, gclass.int_1 + num7, (GEnum264)0));
				}
			}
		}
		int num8 = this.list_3[this.int_18 - 1].int_1 + 1;
		List<GClass1539> list = this.gclass1051_0.method_82();
		if (list != null && list.Count != 0)
		{
			int num9 = 0;
			double num10 = list[0].double_1;
			double num11 = list[0].double_0 * (double)list[0].genum226_0;
			num10 -= num11 * (double)((int)(num10 / num11));
			if (num10 < 0.0)
			{
				num10 += num11;
			}
			GClass1380 gclass1380_ = GClass1422.smethod_1("taiko-barline", (GEnum199)3, null);
			while (num10 <= (double)num8)
			{
				GClass1539 gclass5 = list[num9];
				if (num10 > gclass5.double_1 || (gclass5.genum227_0 & (GEnum227)8) == (GEnum227)0)
				{
					GClass1360 gclass6 = new GClass1360(gclass1380_, (GEnum196)2, GEnum275.Centre, (GEnum263)1, gstruct, 0.0006f, false, GStruct88.White, null);
					gclass6.float_2 = 0.88f;
					int num12 = (int)num10;
					double num13 = this.GetSliderVelocityAt(num12) * num2;
					int num14 = (int)((double)num / num13 * 1000.0);
					int num15 = (int)(300.0 / num13 * 1000.0);
					this.gclass1405_0.method_11(gclass6);
					gclass6.list_0.Add(new GClass1413(new GStruct84(gclass6.gstruct84_1.X + (float)num, gclass6.gstruct84_1.Y), new GStruct84(gclass6.gstruct84_1.X, gclass6.gstruct84_1.Y), num12 - num14, num12, (GEnum264)0));
					gclass6.list_0.Add(new GClass1413(new GStruct84(gclass6.gstruct84_1.X, gclass6.gstruct84_1.Y), new GStruct84(gclass6.gstruct84_1.X - 300f, gclass6.gstruct84_1.Y), num12, num12 + num15, (GEnum264)0));
				}
				double num16 = gclass5.double_0 * (double)gclass5.genum226_0;
				if (num16 < 0.001)
				{
					if (num9 + 1 >= list.Count)
					{
						break;
					}
					num9++;
					num10 = list[num9].double_1;
				}
				num10 += num16;
				if (num9 + 1 < list.Count && num10 >= list[num9 + 1].double_1)
				{
					num9++;
					num10 = list[num9].double_1;
				}
			}
			return;
		}
	}

	// Token: 0x0600345E RID: 13406 RVA: 0x00159808 File Offset: 0x00157A08
	protected override void AnimateSpinnerJudgement(GClass1360 gclass1360_0)
	{
		gclass1360_0.list_0.Add(new GClass1413(new GStruct84(320f, 240f), new GStruct84(320f, 150f), GClass1519.int_4, GClass1519.int_4 + GClass1095.int_11 * 2, (GEnum264)1));
		gclass1360_0.list_0.Add(new GClass1413(GEnum201.Scale, 0.4f, 1f, GClass1519.int_4, GClass1519.int_4 + GClass1095.int_11 * 2, (GEnum264)1));
		gclass1360_0.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4 + GClass1095.int_11 * 3, (int)((double)GClass1519.int_4 + (double)GClass1095.int_11 * 5.5), (GEnum264)0));
	}

	// Token: 0x0600345F RID: 13407 RVA: 0x001598C8 File Offset: 0x00157AC8
	protected override void AnimateHitJudgement(GClass1360 gclass1360_0, bool bool_4 = true, bool bool_5 = false)
	{
		if (bool_4)
		{
			gclass1360_0.list_0.Add(new GClass1413(GEnum201.Scale, 0.6f, 1.1f, GClass1519.int_4, (int)((double)GClass1519.int_4 + (double)GClass1095.int_11 * 0.8), (GEnum264)0));
			gclass1360_0.list_0.Add(new GClass1413(GEnum201.Scale, 1.1f, 0.9f, GClass1519.int_4 + GClass1095.int_11, (int)((double)GClass1519.int_4 + (double)GClass1095.int_11 * 1.2), (GEnum264)0));
			gclass1360_0.list_0.Add(new GClass1413(GEnum201.Scale, 0.9f, 1f, GClass1519.int_4 + GClass1095.int_11, (int)((double)GClass1519.int_4 + (double)GClass1095.int_11 * 1.4), (GEnum264)0));
		}
		gclass1360_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1519.int_4, GClass1519.int_4 + GClass1095.int_11, (GEnum264)0));
		gclass1360_0.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4 + GClass1095.int_11, (int)((double)GClass1519.int_4 + (double)GClass1095.int_11 * 2.5), (GEnum264)0));
	}

	// Token: 0x06003460 RID: 13408 RVA: 0x00026F12 File Offset: 0x00025112
	protected override void OnJudgementSpriteCreated(GClass1360 gclass1360_0)
	{
		gclass1360_0.genum196_0 = (GEnum196)2;
		base.OnJudgementSpriteCreated(gclass1360_0);
	}

	// Token: 0x06003461 RID: 13409 RVA: 0x00159A00 File Offset: 0x00157C00
	public override GClass1380[] GetJudgementTextures(string string_0)
	{
		GClass1380[] array = GClass1422.smethod_4("taiko-" + string_0, (GEnum199)7, true);
		if (array == null || array.Length == 0)
		{
			array = GClass1422.smethod_4(string_0, (GEnum199)7, true);
		}
		return array;
	}

	// Token: 0x040026EC RID: 9964
	private readonly bool bool_3;

	// Token: 0x040026ED RID: 9965
	private float float_4;

	// Token: 0x040026EE RID: 9966
	private double double_2;

	// Token: 0x040026EF RID: 9967
	internal static readonly GStruct84 gstruct84_0 = new GStruct84(160f, 125f);
}
