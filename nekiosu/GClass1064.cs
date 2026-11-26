using System;

// Token: 0x020006E3 RID: 1763
public sealed class GClass1064 : GClass1063
{
	// Token: 0x06003463 RID: 13411 RVA: 0x00159A34 File Offset: 0x00157C34
	public GClass1064(GClass1095 gclass1095_1, int int_23, int int_24, GEnum223 genum223_1) : base(gclass1095_1, int_23, int_24, genum223_1)
	{
		this.int_16 = (int)Math.Max(1f, (float)this.int_16 * 1.65f);
		if ((this.gclass1095_0.gclass615_0 & GEnum148.DoubleTime) > GEnum148.None)
		{
			this.int_16 = Math.Max(1, (int)((float)this.int_16 * (float)(1.0 - 0.5 * (GClass1124.smethod_16(this.gclass1095_0.gclass615_0, this.gclass1095_0.gclass1123_0) - 1.0))));
		}
		if ((this.gclass1095_0.gclass615_0 & GEnum148.HalfTime) > GEnum148.None)
		{
			this.int_16 = Math.Max(1, (int)((float)this.int_16 * (float)(1.0 + 2.0 * (1.0 - GClass1124.smethod_16(this.gclass1095_0.gclass615_0, this.gclass1095_0.gclass1123_0)))));
		}
		this.int_22 = this.int_16;
		if (this.gclass1095_0.gclass1405_0 != null)
		{
			this.gclass1368_0.list_0.AddRange(this.gclass1360_1.list_0);
			this.gclass1368_0.SetText((this.int_16 + 1).ToString());
			this.gclass1360_11 = new GClass1360(GClass1422.smethod_1("spinner-warning", (GEnum199)7, null), (GEnum196)2, GEnum275.Centre, (GEnum263)1, this.gstruct84_0, GClass1405.smethod_4((float)(this.int_0 + 1)), false, GStruct88.White, null);
			this.list_1.Add(this.gclass1360_11);
			this.gclass1360_11.int_0 = -5;
			this.list_0.Add(this.gclass1360_11);
			this.gclass1360_11.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, int_23 - this.gclass1095_0.int_0, int_23 - (int)((double)this.gclass1095_0.int_0 * 0.6), (GEnum264)0));
		}
		this.bool_3 = false;
	}

	// Token: 0x06003464 RID: 13412 RVA: 0x00026F38 File Offset: 0x00025138
	protected override GClass1413 CreateFadeIn()
	{
		return new GClass1413(GEnum201.Fade, 0f, 1f, this.int_0 - 1, this.int_0 + 200, (GEnum264)0);
	}

	// Token: 0x06003465 RID: 13413 RVA: 0x00159C48 File Offset: 0x00157E48
	internal override void CreateSprites()
	{
		if (GClass1187.gclass1387_0.bool_0)
		{
			this.int_19 -= 16;
		}
		this.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.method_0() / Math.Max(1f, GClass1187.gclass1433_0.method_5()) / 2f, (float)(this.int_19 + 219));
		GStruct88 gstruct;
		if (GClass1187.genum113_1 == GEnum113.Play && ((this.gclass1095_0.gclass615_0 & GEnum148.SpunOut) > GEnum148.None || GClass567.bool_11))
		{
			gstruct = GStruct88.Gray;
		}
		else
		{
			gstruct = GStruct88.White;
		}
		GStruct88 gstruct2 = gstruct;
		this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("spinner-circle", (GEnum199)3, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.gstruct84_2, GClass1405.smethod_4((float)this.int_1), false, gstruct2, null);
		this.list_1.Add(this.gclass1360_1);
		if ((this.gclass1095_0.gclass615_0 & GEnum148.Hidden) <= GEnum148.None)
		{
			this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("spinner-approachcircle", (GEnum199)3, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.gstruct84_2, GClass1405.smethod_4((float)(this.int_1 - 2)), false, gstruct2, null);
			this.list_1.Add(this.gclass1360_0);
		}
		this.gclass1368_0 = new GClass1368(string.Empty, GClass651.gclass646_0.FontScore, (float)GClass651.gclass646_0.FontScoreOverlap, (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(this.gstruct84_2.X, this.gstruct84_2.Y + 80f), GClass1405.smethod_4((float)(this.int_1 - 3)), false, gstruct2, true, (GEnum199)7);
		this.list_1.Add(this.gclass1368_0);
		this.gclass1360_1.float_2 *= 0.8f;
	}

	// Token: 0x06003466 RID: 13414 RVA: 0x00026F5F File Offset: 0x0002515F
	public override GStruct84 GetEndPosition()
	{
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) != null)
		{
			return new GStruct84(this.gstruct84_2.X, this.gstruct84_0.Y);
		}
		return base.GetEndPosition();
	}

	// Token: 0x06003467 RID: 13415 RVA: 0x00026F96 File Offset: 0x00025196
	public override void SetEndPosition(GStruct84 gstruct84_3)
	{
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) == null)
		{
			base.SetEndPosition(gstruct84_3);
		}
	}

	// Token: 0x06003468 RID: 13416 RVA: 0x00006E54 File Offset: 0x00005054
	protected override void CreateFeedbackSprites()
	{
	}

	// Token: 0x06003469 RID: 13417 RVA: 0x00159E00 File Offset: 0x00158000
	protected override void InitializeTimingAndAnimations()
	{
		base.InitializeTimingAndAnimations();
		if (this.gclass1360_0 != null)
		{
			this.gclass1360_0.float_2 *= 0.8f;
			this.gclass1360_0.list_0.ForEach(delegate(GClass1413 gclass1413_0)
			{
				gclass1413_0.float_0 *= 0.8f;
				gclass1413_0.float_1 *= 0.8f;
			});
		}
	}

	// Token: 0x0600346A RID: 13418 RVA: 0x00026FB2 File Offset: 0x000251B2
	internal override void SetPosition(GStruct84 gstruct84_3, bool bool_10 = false)
	{
		if (this.gclass1360_11 != null)
		{
			this.gclass1360_11.gstruct84_1 = gstruct84_3;
		}
		base.SetPosition(gstruct84_3, bool_10);
	}

	// Token: 0x0600346B RID: 13419 RVA: 0x00159E64 File Offset: 0x00158064
	internal override GEnum162 GetOrCalculateJudgement()
	{
		this.bool_1 = true;
		this.double_5 = 0.0;
		this.StopHitSounds();
		if (this.int_16 >= 0)
		{
			GClass934 gclass934_ = GClass567.gclass934_0;
			if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) == null || this.int_16 >= this.int_22 / 2)
			{
				GClass934 gclass934_2 = GClass567.gclass934_0;
				if (((gclass934_2 != null) ? gclass934_2.gclass1040_0 : null) != null)
				{
					return (GEnum162)(-131072);
				}
				return (GEnum162)(-524288);
			}
		}
		GClass1519.smethod_23("spinner-osu", GClass1519.smethod_43(GClass1519.smethod_44()), (GEnum199)7, true);
		if (this.gclass1360_0 != null)
		{
			this.gclass1360_0.list_0.Clear();
		}
		this.gclass1360_1.list_0.RemoveAll(new Predicate<GClass1413>(GClass1064.GClass954.instance.method_0));
		this.gclass1360_1.list_0.Add(new GClass1413(GEnum201.Scale, this.gclass1360_1.float_2, this.gclass1360_1.float_2 + 0.05f, GClass1519.int_4, GClass1519.int_4 + 300, (GEnum264)1));
		this.list_1.ForEach(new Action<GClass1360>(GClass1064.GClass954.instance.method_1));
		this.int_1 = GClass1519.int_4;
		GClass934 gclass934_3 = GClass567.gclass934_0;
		if (((gclass934_3 != null) ? gclass934_3.gclass1040_0 : null) == null)
		{
			return (GEnum162)2097152;
		}
		if (this.int_16 < 0)
		{
			return (GEnum162)2098176;
		}
		return (GEnum162)2097664;
	}

	// Token: 0x0600346C RID: 13420 RVA: 0x00159FC0 File Offset: 0x001581C0
	internal override bool HitTest(GStruct84 gstruct84_3, bool bool_10, float float_1)
	{
		return (!bool_10 && this.IsActive()) || (this.int_0 - this.gclass1095_0.int_0 <= GClass1519.int_4 && this.int_0 + this.gclass1095_0.int_1 >= GClass1519.int_4 && !this.bool_1);
	}

	// Token: 0x0600346D RID: 13421 RVA: 0x00026FD0 File Offset: 0x000251D0
	internal override void PrepareRendering()
	{
		base.PrepareRendering();
	}

	// Token: 0x0600346E RID: 13422 RVA: 0x0015A018 File Offset: 0x00158218
	internal override GEnum162 JudgeAtPosition(GStruct84 gstruct84_3)
	{
		if (GClass1519.int_4 < this.int_0 || this.bool_9)
		{
			return (GEnum162)0;
		}
		if (GClass1519.int_4 < this.int_21)
		{
			return (GEnum162)0;
		}
		if (GClass1519.int_4 < this.int_20)
		{
			return (GEnum162)0;
		}
		bool flag = false;
		bool flag2 = GClass1328.bool_4 || GClass1328.bool_6;
		bool flag3 = GClass1328.bool_19 || GClass1328.bool_21;
		if (GClass567.bool_10 && (flag2 || flag3))
		{
			flag = true;
		}
		if (GClass1519.int_4 - this.int_21 < 30)
		{
			GClass934 gclass934_ = GClass567.gclass934_0;
			if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) == null)
			{
				goto IL_FF;
			}
		}
		if (!GClass567.bool_10)
		{
			if (flag2)
			{
				if (this.byte_0 == 1)
				{
					GClass934 gclass934_2 = GClass567.gclass934_0;
					if (((gclass934_2 != null) ? gclass934_2.gclass1040_0 : null) == null)
					{
						this.int_21 = GClass1519.int_4;
					}
					return (GEnum162)0;
				}
				flag = true;
				this.byte_0 = 1;
			}
			else if (flag3)
			{
				if (this.byte_0 == 2)
				{
					GClass934 gclass934_3 = GClass567.gclass934_0;
					if (((gclass934_3 != null) ? gclass934_3.gclass1040_0 : null) == null)
					{
						this.int_21 = GClass1519.int_4;
					}
					return (GEnum162)0;
				}
				flag = true;
				this.byte_0 = 2;
			}
		}
		IL_FF:
		if (flag)
		{
			this.int_20 = GClass1519.int_4;
			this.double_6 += 0.03;
			this.int_16--;
			this.gclass1368_0.SetText((this.int_16 + 1).ToString());
			this.gclass1360_1.list_0.RemoveAll(new Predicate<GClass1413>(GClass1064.GClass954.instance.method_2));
			this.gclass1360_1.list_0.Add(new GClass1413(GEnum201.Scale, Math.Min(0.94f, this.gclass1360_1.float_2 + 0.02f), 0.8f, GClass1519.int_4, GClass1519.int_4 + 400, (GEnum264)1));
			this.gclass1368_0.list_0.RemoveAll(new Predicate<GClass1413>(GClass1064.GClass954.instance.method_3));
			this.gclass1368_0.list_0.Add(new GClass1413(GEnum201.Scale, this.gclass1368_0.float_2, 1.6f - 0.6f * (float)this.int_16 / (float)this.int_22, GClass1519.int_4, GClass1519.int_4 + 60, (GEnum264)1));
		}
		if (this.int_16 < 0 && !this.bool_9)
		{
			this.int_1 = GClass1519.int_4;
			this.bool_9 = true;
		}
		this.double_6 *= Math.Pow(0.88, GClass1187.double_0);
		if (!flag)
		{
			return (GEnum162)0;
		}
		return (GEnum162)1048576;
	}

	// Token: 0x0600346F RID: 13423 RVA: 0x00026D47 File Offset: 0x00024F47
	protected override int GetPreemptTime()
	{
		return (int)(600.0 / this.gclass1095_0.GetSliderVelocityAt(this.int_0) / 0.6000000238418579 * 1000.0);
	}

	// Token: 0x040026F0 RID: 9968
	private bool bool_9;

	// Token: 0x040026F1 RID: 9969
	private byte byte_0;

	// Token: 0x040026F2 RID: 9970
	private int int_20;

	// Token: 0x040026F3 RID: 9971
	private int int_21;

	// Token: 0x040026F4 RID: 9972
	internal GClass1360 gclass1360_11;

	// Token: 0x040026F5 RID: 9973
	internal int int_22;

	// Token: 0x020006E4 RID: 1764
	[Serializable]
	public sealed class GClass954
	{
		// Token: 0x06003470 RID: 13424 RVA: 0x0001D37E File Offset: 0x0001B57E
		internal bool method_0(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Scale;
		}

		// Token: 0x06003471 RID: 13425 RVA: 0x00025551 File Offset: 0x00023751
		internal void method_1(GClass1360 gclass1360_0)
		{
			gclass1360_0.method_15(300, (GEnum264)0, 0);
		}

		// Token: 0x06003472 RID: 13426 RVA: 0x0001D37E File Offset: 0x0001B57E
		internal bool method_2(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Scale;
		}

		// Token: 0x06003473 RID: 13427 RVA: 0x0001D37E File Offset: 0x0001B57E
		internal bool method_3(GClass1413 gclass1413_0)
		{
			return gclass1413_0.genum201_0 == GEnum201.Scale;
		}

		// Token: 0x040026F6 RID: 9974
		public static readonly GClass1064.GClass954 instance = new GClass1064.GClass954();

		// Token: 0x040026F7 RID: 9975
		public static Action<GClass1413> action;

		// Token: 0x040026F8 RID: 9976
		public static Predicate<GClass1413> predicate;

		// Token: 0x040026F9 RID: 9977
		public static Action<GClass1360> action2;

		// Token: 0x040026FA RID: 9978
		public static Predicate<GClass1413> predicate2;

		// Token: 0x040026FB RID: 9979
		public static Predicate<GClass1413> predicate3;
	}
}
