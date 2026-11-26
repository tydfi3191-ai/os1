using System;
using System.Collections.Generic;

// Token: 0x020006DC RID: 1756
public sealed class GClass1059 : GClass1058
{
	// Token: 0x0600341A RID: 13338 RVA: 0x00157730 File Offset: 0x00155930
	internal GClass1059(GClass1095 gclass1095_1, GStruct84 gstruct84_6, int int_24, bool bool_21, GEnum223 genum223_1, GEnum167 genum167_2, int int_25, double double_9, List<GStruct84> list_14, List<GEnum223> list_15, bool bool_22) : base(gclass1095_1, gstruct84_6, int_24, bool_21, genum223_1, genum167_2, int_25, double_9, list_14, list_15, 0)
	{
		base.SetComboColour(new GStruct88(252, 184, 6));
		this.bool_3 = bool_22;
	}

	// Token: 0x0600341B RID: 13339 RVA: 0x00026CCF File Offset: 0x00024ECF
	private bool method_45()
	{
		return this.genum223_0.smethod_1(GEnum223.Finish);
	}

	// Token: 0x0600341C RID: 13340 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool IsHeadJudged()
	{
		return true;
	}

	// Token: 0x0600341D RID: 13341 RVA: 0x00026CDD File Offset: 0x00024EDD
	public override GStruct84 GetEndPosition()
	{
		return this.gstruct84_0;
	}

	// Token: 0x0600341E RID: 13342 RVA: 0x00006E54 File Offset: 0x00005054
	public override void SetEndPosition(GStruct84 gstruct84_6)
	{
	}

	// Token: 0x0600341F RID: 13343 RVA: 0x00026CE5 File Offset: 0x00024EE5
	public override int GetComboNumber()
	{
		return -1;
	}

	// Token: 0x06003420 RID: 13344 RVA: 0x00026CE8 File Offset: 0x00024EE8
	public override void SetComboNumber(int int_24)
	{
		base.SetComboNumber(-1);
	}

	// Token: 0x06003421 RID: 13345 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void GenerateSliderEvents()
	{
	}

	// Token: 0x06003422 RID: 13346 RVA: 0x00157788 File Offset: 0x00155988
	internal override List<GClass1360> CreateLightingSprites()
	{
		List<GClass1360> list_ = this.list_2;
		if (list_ != null)
		{
			list_.ForEach(new Action<GClass1360>(GClass1059.GClass951.instance.method_0));
		}
		List<GClass1360> list = new List<GClass1360>();
		list.Add(this.gclass1076_0.list_1[0].Clone());
		list.Add(this.gclass1360_4.Clone());
		list.Add(this.gclass1360_3.Clone());
		List<GClass1360> result = list;
		this.list_2 = list;
		return result;
	}

	// Token: 0x06003423 RID: 13347 RVA: 0x00157804 File Offset: 0x00155A04
	public double method_46()
	{
		if (this.double_7 == 0.0)
		{
			GClass934 gclass934_ = GClass567.gclass934_0;
			if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) == null)
			{
				double num;
				if (this.gclass1095_0.gclass1051_0.int_6 >= 8)
				{
					if (this.gclass1095_0.gclass1051_0.double_1 != 3.0 && this.gclass1095_0.gclass1051_0.double_1 != 6.0)
					{
						if (this.gclass1095_0.gclass1051_0.double_1 != 1.5)
						{
							num = GClass1519.smethod_87((double)this.int_0, false) / 8.0;
							goto IL_DC;
						}
					}
					num = GClass1519.smethod_87((double)this.int_0, false) / 6.0;
				}
				else
				{
					num = GClass1519.smethod_87((double)this.int_0, true) / 8.0;
				}
				IL_DC:
				double num2;
				for (num2 = num; num2 < 60.0; num2 *= 2.0)
				{
				}
				while (num2 > 120.0)
				{
					num2 /= 2.0;
				}
				this.double_7 = num2;
			}
			else if (this.gclass1095_0.gclass1051_0.double_1 == 3.0)
			{
				this.double_7 = GClass1519.smethod_87((double)this.int_0, false) / 3.0;
			}
			else
			{
				this.double_7 = GClass1519.smethod_87((double)this.int_0, false) / 4.0;
			}
		}
		return this.double_7;
	}

	// Token: 0x06003424 RID: 13348 RVA: 0x00026CF1 File Offset: 0x00024EF1
	internal override bool HitTest(GStruct84 gstruct84_6, bool bool_21, float float_4)
	{
		return this._000F_2007_2000_2004_200A_2000_2007_200B_2005_2005_2003_200A_200B_2008_2002_200B_2007_2009_2009_2000() <= GClass1519.int_4 && this._0003_2002_200A_2007_2007_2004_200A_2006_200A_2005_2005_2007_2009_2008_2002_2001_2005_2003_2001_200B() >= GClass1519.int_4 && !this.bool_1;
	}

	// Token: 0x06003425 RID: 13349 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override GEnum162 JudgeHead()
	{
		return (GEnum162)0;
	}

	// Token: 0x06003426 RID: 13350 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void SetComboColour(GStruct88 gstruct88_1)
	{
	}

	// Token: 0x06003427 RID: 13351 RVA: 0x00157988 File Offset: 0x00155B88
	internal override GEnum162 GetOrCalculateJudgement()
	{
		this.bool_1 = true;
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) == null)
		{
			return (GEnum162)0;
		}
		if (this.nullable_1 == null)
		{
			this.nullable_1 = new double?(Math.Min(0.3, 0.1 + 0.03333333333333333 * (double)this.gclass1095_0.method_13(GEnum170.OverallDifficulty, this.gclass1095_0.gclass1051_0.float_3)));
		}
		double num = (double)this.int_23;
		double? num2 = (double)this.list_13.Count * this.nullable_1;
		if (num >= num2.GetValueOrDefault() & num2 != null)
		{
			GEnum162 genum = (GEnum162)1024;
			if (base.HasFinish())
			{
				genum |= (GEnum162)65536;
			}
			return genum;
		}
		if (this.int_23 >= 1)
		{
			GEnum162 genum2 = (GEnum162)512;
			if (base.HasFinish())
			{
				genum2 |= (GEnum162)65536;
			}
			return genum2;
		}
		return (GEnum162)(-131072);
	}

	// Token: 0x06003428 RID: 13352 RVA: 0x00026D18 File Offset: 0x00024F18
	internal override int _0003_2002_200A_2007_2007_2004_200A_2006_200A_2005_2005_2007_2009_2008_2002_2001_2005_2003_2001_200B()
	{
		if (!this.bool_19)
		{
			return base._0003_2002_200A_2007_2007_2004_200A_2006_200A_2005_2005_2007_2009_2008_2002_2001_2005_2003_2001_200B();
		}
		return base._0003_2002_200A_2007_2007_2004_200A_2006_200A_2005_2005_2007_2009_2008_2002_2001_2005_2003_2001_200B() + (int)this.method_46();
	}

	// Token: 0x06003429 RID: 13353 RVA: 0x00026D37 File Offset: 0x00024F37
	internal override int _000F_2007_2000_2004_200A_2000_2007_200B_2005_2005_2003_200A_200B_2008_2002_200B_2007_2009_2009_2000()
	{
		return base._000F_2007_2000_2004_200A_2000_2007_200B_2005_2005_2003_200A_200B_2008_2002_200B_2007_2009_2009_2000() - (int)this.method_46();
	}

	// Token: 0x0600342A RID: 13354 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void PrepareRendering()
	{
	}

	// Token: 0x0600342B RID: 13355 RVA: 0x00157AA8 File Offset: 0x00155CA8
	internal override void Update()
	{
		if (GClass1187.bool_4)
		{
			if (this.float_3 < this.float_2)
			{
				this.float_3 += 0.4f;
			}
			else
			{
				this.float_3 = this.float_2;
			}
			this.float_1 = Math.Max(0f, 1f - this.float_3 / 10f);
			GStruct88 gstruct = new GStruct88(252, (byte)(184f * this.float_1), (byte)(6f * this.float_1));
			if (this.gstruct88_0 != gstruct)
			{
				this.gclass1076_0.SetComboColour(this.gstruct88_0);
				this.gstruct88_0 = gstruct;
				this.gclass1360_4.gstruct88_0 = gstruct;
				this.gclass1360_3.gstruct88_0 = gstruct;
			}
			this.float_2 = Math.Max(0f, this.float_2 - 0.2f);
		}
		base.Update();
		this.gclass1362_0.method_44(false);
	}

	// Token: 0x0600342C RID: 13356 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Shake()
	{
	}

	// Token: 0x0600342D RID: 13357 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void RebuildPathAndTiming(bool bool_21 = true)
	{
	}

	// Token: 0x0600342E RID: 13358 RVA: 0x00157BA4 File Offset: 0x00155DA4
	protected override void CreateHeadCircle()
	{
		this.gclass1076_0 = (GClass1076)this.gclass1095_0.gclass1083_0.CreateCircle(this.gstruct84_0, this.int_0, false, this.genum223_0, 0, GEnum225.None, GEnum225.None, GEnum224.Default, 0, string.Empty);
		this.gclass1076_0.SetComboColour(this.gstruct88_0);
	}

	// Token: 0x0600342F RID: 13359 RVA: 0x00157BFC File Offset: 0x00155DFC
	internal void method_47(bool bool_21, double double_9)
	{
		if (!bool_21 && this.gclass1360_4 != null)
		{
			return;
		}
		List<GClass1056> list_ = this.gclass1095_0.list_3;
		int num = list_.IndexOf(this);
		if (num < list_.Count - 1 && list_[num + 1]._000F_2007_2000_2004_200A_2000_2007_200B_2005_2005_2003_200A_200B_2008_2002_200B_2007_2009_2009_2000() - (this.int_1 + (int)this.method_46()) <= (int)this.method_46())
		{
			this.bool_19 = false;
		}
		float num2 = (!this.genum223_0.smethod_1(GEnum223.Finish)) ? 0.65f : 1f;
		this.double_0 *= (double)this.int_2;
		double num3 = this.gclass1095_0.double_0 * this.gclass1095_0.gclass1051_0.double_1;
		double num4 = this.gclass1095_0.gclass1051_0.method_87((double)this.int_0, true);
		this.int_1 = this.int_0 + (int)(this.double_0 / num3 * num4);
		this.double_0 *= double_9;
		this.gclass1360_4 = new GClass1360(GClass1422.smethod_1("taiko-roll-middle", (GEnum199)7, null), (GEnum196)2, GEnum275.TopLeft, (GEnum263)1, new GStruct84(this.gstruct84_0.X, this.gstruct84_0.Y - this.gclass1095_0.float_0 * num2), GClass1405.smethod_4((float)(this.int_1 + 10)), false, new GStruct88(252, 184, 6), null);
		this.gclass1360_4.gstruct84_2 = new GStruct84((float)this.double_0 * GClass1187.gclass1433_0.method_2() / this.gclass1095_0.float_2 * (1f / num2), 1f);
		this.gclass1360_4.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, this.int_0 - this.gclass1095_0.int_0, this.int_0, (GEnum264)0));
		this.gclass1360_4.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, this.int_1, this.int_1 + this.gclass1095_0.int_14, (GEnum264)0));
		this.gclass1405_0.method_11(this.gclass1360_4);
		this.list_1.Add(this.gclass1360_4);
		this.list_0.Add(this.gclass1360_4);
		this.gclass1360_3 = new GClass1360(GClass1422.smethod_1("taiko-roll-end", (GEnum199)7, null), (GEnum196)2, GEnum275.TopLeft, (GEnum263)1, new GStruct84(this.gstruct84_0.X, this.gstruct84_0.Y - this.gclass1095_0.float_0 * num2), GClass1405.smethod_4((float)(this.int_1 + 8)), false, new GStruct88(252, 184, 6), null);
		this.gclass1360_3.gstruct84_5 = new GStruct84((float)(0.0 - this.double_0) * GClass1187.gclass1433_0.method_2() / this.gclass1095_0.float_2 * (1f / num2), 0f);
		this.gclass1360_3.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, this.int_0 - this.gclass1095_0.int_0, this.int_0, (GEnum264)0));
		this.gclass1360_3.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, this.int_1, this.int_1 + this.gclass1095_0.int_14, (GEnum264)0));
		this.gclass1405_0.method_11(this.gclass1360_3);
		this.list_1.Add(this.gclass1360_3);
		this.list_0.Add(this.gclass1360_3);
		this.gclass1362_0.list_0.Add(new GClass1413(this.gclass1076_0.gstruct84_0, this.gclass1076_0.gstruct84_0, this.int_0 - 500, this.int_1, (GEnum264)0));
		this.gclass1362_1.list_0.Add(new GClass1413(this.gclass1076_0.gstruct84_0, this.gclass1076_0.gstruct84_0, this.int_0, this.int_1, (GEnum264)0));
		this.gclass1368_0 = new GClass1368(string.Empty, GClass651.gclass646_0.FontScore, (float)GClass651.gclass646_0.FontScoreOverlap, (GEnum196)2, GEnum275.Centre, (GEnum263)1, GClass1096.gstruct84_0, 0.9f, false, GStruct88.White, true, (GEnum199)7);
		this.gclass1368_0.float_2 = 0.8f;
		this.gclass1368_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, this.int_0, this.int_0, (GEnum264)0));
		this.gclass1368_0.list_0.Add(new GClass1413(GEnum201.Fade, 0.6f, 0f, this.int_1, this.int_1 + 300, (GEnum264)0));
		this.gclass1405_0.method_11(this.gclass1368_0);
		int num5 = 0;
		for (double num6 = (double)this.int_0; num6 < (double)this._0003_2002_200A_2007_2007_2004_200A_2006_200A_2005_2005_2007_2009_2008_2002_2001_2005_2003_2001_200B(); num6 += this.method_46())
		{
			if (num6 == (double)this.int_0)
			{
				this.list_13.Add(new GClass1059.GClass952((int)num6, null));
				num5++;
			}
			else
			{
				bool flag = (this.gclass1095_0.gclass1051_0.double_1 == 3.0 || this.gclass1095_0.gclass1051_0.double_1 == 6.0 || this.gclass1095_0.gclass1051_0.double_1 == 1.5) ? (num5 % 3 == 0) : ((num5 & 3) == 0);
				GClass1360 gclass = new GClass1360(GClass1422.smethod_1("sliderscorepoint", (GEnum199)7, null), (GEnum196)2, GEnum275.Centre, (GEnum263)1, new GStruct84(this.gstruct84_0.X, this.gstruct84_0.Y), GClass1405.smethod_4((float)(this.int_0 + 1)), false, flag ? GStruct88.Yellow : GStruct88.White, this);
				if (!flag)
				{
					gclass.float_2 *= 0.8f;
				}
				GClass1360 gclass2 = gclass;
				gclass2.gstruct84_5.X = gclass2.gstruct84_5.X - (float)(this.double_0 * (double)((float)(num6 - (double)this.int_0)) / (double)base.GetDuration()) * GClass1187.gclass1433_0.method_2() / this.gclass1095_0.float_2 / gclass.float_2 * (1f / num2);
				gclass.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, this.int_0 - this.gclass1095_0.int_0, this.int_0, (GEnum264)0));
				gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, this.int_1, this.int_1 + this.gclass1095_0.int_14, (GEnum264)0));
				this.list_13.Add(new GClass1059.GClass952((int)num6, gclass));
				this.gclass1405_0.method_11(gclass);
				this.list_1.Add(gclass);
				this.list_0.Add(gclass);
				num5++;
			}
		}
		if (num2 != 1f)
		{
			foreach (GClass1360 gclass3 in this.list_1)
			{
				gclass3.float_2 *= num2;
			}
		}
		for (int i = 0; i < this.gclass1076_0.list_1.Count; i++)
		{
			GClass1360 gclass4 = this.gclass1076_0.list_1[i];
			foreach (GClass1413 gclass5 in gclass4.list_0)
			{
				if (gclass5.genum201_0 == GEnum201.Fade && gclass5.float_0 == 1f)
				{
					gclass5.int_0 = this.int_1;
					gclass5.int_1 = this.int_1;
				}
			}
			this.list_1.Add(gclass4);
			this.list_0.Add(gclass4);
			this.gclass1405_0.method_11(gclass4);
		}
	}

	// Token: 0x06003430 RID: 13360 RVA: 0x001583F4 File Offset: 0x001565F4
	internal override GEnum162 JudgeAtPosition(GStruct84 gstruct84_6)
	{
		if (this.bool_1)
		{
			return (GEnum162)0;
		}
		bool flag;
		if (!(flag = GClass1340.bool_1))
		{
			return (GEnum162)0;
		}
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) == null)
		{
			double num = this.method_46();
			if (!GClass567.bool_10)
			{
				if (this.double_8 == 0.0)
				{
					this.double_8 = (double)this.int_0;
				}
				else if (Math.Abs((double)GClass1519.int_4 - (this.double_8 + num)) < num / 2.0)
				{
					this.double_8 += num;
				}
				else if (Math.Abs((double)GClass1519.int_4 - (this.double_8 + num * 2.0)) < num)
				{
					this.double_8 += num * 2.0;
				}
				else if (Math.Abs((double)GClass1519.int_4 - (this.double_8 + num * 4.0)) < num)
				{
					this.double_8 += num * 4.0;
				}
				else
				{
					flag = false;
				}
			}
			this.bool_20 = flag;
			if (!flag)
			{
				double num2;
				for (num2 = (double)this.int_0; num2 < (double)GClass1519.int_4; num2 += num * 2.0)
				{
				}
				this.double_8 = (double)((int)num2);
				return (GEnum162)0;
			}
		}
		else
		{
			this.bool_20 = flag;
		}
		GClass1059.GClass952 gclass = this.list_13.Find(new Predicate<GClass1059.GClass952>(this.method_48));
		if (gclass == null)
		{
			return (GEnum162)0;
		}
		gclass.Hit();
		this.int_23++;
		this.gclass1368_0.SetText(this.int_23.ToString());
		if (GClass1519.int_4 < this.int_1)
		{
			this.gclass1368_0.list_0.RemoveAll(new Predicate<GClass1413>(GClass1059.GClass951.instance.method_1));
			GClass1413 gclass2 = new GClass1413(GEnum201.Fade, 1f, 0.6f, GClass1519.int_4, GClass1519.int_4 + 300, (GEnum264)0);
			gclass2.byte_0 = 1;
			this.gclass1368_0.list_0.Add(gclass2);
		}
		this.float_2 += 2f;
		if (this.method_45())
		{
			return (GEnum162)98304;
		}
		return (GEnum162)32768;
	}

	// Token: 0x06003431 RID: 13361 RVA: 0x00026D47 File Offset: 0x00024F47
	protected override int GetPreemptTime()
	{
		return (int)(600.0 / this.gclass1095_0.GetSliderVelocityAt(this.int_0) / 0.6000000238418579 * 1000.0);
	}

	// Token: 0x06003432 RID: 13362 RVA: 0x00026D79 File Offset: 0x00024F79
	private bool method_48(GClass1059.GClass952 gclass952_0)
	{
		return (double)Math.Abs(gclass952_0.int_0 - GClass1519.int_4) < this.method_46() / 2.0 && !gclass952_0.bool_0;
	}

	// Token: 0x040026CC RID: 9932
	private GClass1368 gclass1368_0;

	// Token: 0x040026CD RID: 9933
	private int int_23;

	// Token: 0x040026CE RID: 9934
	private float float_1;

	// Token: 0x040026CF RID: 9935
	private float float_2;

	// Token: 0x040026D0 RID: 9936
	private float float_3;

	// Token: 0x040026D1 RID: 9937
	private GClass1360 gclass1360_3;

	// Token: 0x040026D2 RID: 9938
	private GClass1360 gclass1360_4;

	// Token: 0x040026D3 RID: 9939
	private bool bool_19 = true;

	// Token: 0x040026D4 RID: 9940
	private double double_7;

	// Token: 0x040026D5 RID: 9941
	private double? nullable_1;

	// Token: 0x040026D6 RID: 9942
	private double double_8;

	// Token: 0x040026D7 RID: 9943
	internal bool bool_20;

	// Token: 0x040026D8 RID: 9944
	internal readonly List<GClass1059.GClass952> list_13 = new List<GClass1059.GClass952>();

	// Token: 0x020006DD RID: 1757
	[Serializable]
	public sealed class GClass951
	{
		// Token: 0x06003433 RID: 13363 RVA: 0x00026DAA File Offset: 0x00024FAA
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_12();
		}

		// Token: 0x06003434 RID: 13364 RVA: 0x0001E859 File Offset: 0x0001CA59
		internal bool method_1(GClass1413 gclass1413_0)
		{
			return gclass1413_0.byte_0 == 1;
		}

		// Token: 0x040026D9 RID: 9945
		public static readonly GClass1059.GClass951 instance = new GClass1059.GClass951();

		// Token: 0x040026DA RID: 9946
		public static Action<GClass1360> action;

		// Token: 0x040026DB RID: 9947
		public static Predicate<GClass1413> predicate;
	}

	// Token: 0x020006DE RID: 1758
	public sealed class GClass952
	{
		// Token: 0x06003437 RID: 13367 RVA: 0x00026DBE File Offset: 0x00024FBE
		internal GClass952(int int_1, GClass1360 gclass1360_1)
		{
			this.int_0 = int_1;
			this.gclass1360_0 = gclass1360_1;
		}

		// Token: 0x06003438 RID: 13368 RVA: 0x00026DD4 File Offset: 0x00024FD4
		internal void Hit()
		{
			this.bool_0 = true;
			if (this.gclass1360_0 != null)
			{
				this.gclass1360_0.method_15(40, (GEnum264)0, 0);
			}
		}

		// Token: 0x040026DC RID: 9948
		internal readonly int int_0;

		// Token: 0x040026DD RID: 9949
		internal readonly GClass1360 gclass1360_0;

		// Token: 0x040026DE RID: 9950
		internal bool bool_0;
	}
}
