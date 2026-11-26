using System;

// Token: 0x020006DF RID: 1759
public sealed class GClass1077 : GClass1076
{
	// Token: 0x06003439 RID: 13369 RVA: 0x00158620 File Offset: 0x00156820
	public GClass1077(GClass1095 gclass1095_1, GStruct84 gstruct84_2, int int_17, bool bool_17, GEnum223 genum223_1, bool bool_18) : base(gclass1095_1, gstruct84_2, int_17, bool_17, genum223_1, 0)
	{
		this.method_8(false);
		this.method_10((this.genum223_0 & ~GEnum223.Finish & ~GEnum223.Normal) == GEnum223.None);
		float circleScale = this.GetCircleScale();
		foreach (GClass1360 gclass in this.list_1)
		{
			gclass.float_2 *= circleScale;
		}
		if (this.method_9())
		{
			this.SetComboColour(new GStruct88(235, 69, 44));
		}
		else
		{
			this.SetComboColour(new GStruct88(67, 142, 172));
		}
		if (this.gclass1362_0 != null)
		{
			this.gclass1362_0.bool_18 = false;
		}
		this.list_1.ForEach(new Action<GClass1360>(GClass1077.GClass953.instance.method_0));
		if (this.gclass1360_1 != null)
		{
			this.gclass1360_1.int_7 = Math.Min(256, this.gclass1360_1.int_7);
			this.gclass1360_1.int_6 = Math.Min(256, this.gclass1360_1.int_6);
			this.gclass1360_1.UpdateOriginOffset();
		}
		if (this.gclass1362_0 != null)
		{
			this.gclass1362_0.int_7 = Math.Min(256, this.gclass1362_0.int_7);
			this.gclass1362_0.int_6 = Math.Min(256, this.gclass1362_0.int_6);
			this.gclass1362_0.UpdateOriginOffset();
		}
		this.bool_3 = bool_18;
	}

	// Token: 0x0600343A RID: 13370 RVA: 0x00026DF4 File Offset: 0x00024FF4
	private void method_8(bool bool_17)
	{
		this.bool_10 = bool_17;
	}

	// Token: 0x0600343B RID: 13371 RVA: 0x00026DFD File Offset: 0x00024FFD
	internal bool method_9()
	{
		return this.bool_11;
	}

	// Token: 0x0600343C RID: 13372 RVA: 0x00026E05 File Offset: 0x00025005
	private void method_10(bool bool_17)
	{
		this.bool_11 = bool_17;
	}

	// Token: 0x0600343D RID: 13373 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool ShouldShowApproachCircle()
	{
		return false;
	}

	// Token: 0x0600343E RID: 13374 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool ShouldShowComboNumber()
	{
		return false;
	}

	// Token: 0x0600343F RID: 13375 RVA: 0x00026CE5 File Offset: 0x00024EE5
	public override int GetComboNumber()
	{
		return -1;
	}

	// Token: 0x06003440 RID: 13376 RVA: 0x00026E0E File Offset: 0x0002500E
	public override void SetComboNumber(int int_17)
	{
		base.SetComboNumber(-1);
	}

	// Token: 0x06003441 RID: 13377 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void ApplyComboColourFade()
	{
	}

	// Token: 0x06003442 RID: 13378 RVA: 0x00022933 File Offset: 0x00020B33
	protected override float GetSamplePan()
	{
		return 0f;
	}

	// Token: 0x06003443 RID: 13379 RVA: 0x001587BC File Offset: 0x001569BC
	internal override void PlayHitSound()
	{
		GClass1539 gclass = this.gclass1095_0.gclass1051_0.method_89((double)(this.int_0 + 5));
		int int_ = (this.int_12 != 0) ? this.int_12 : gclass.int_0;
		GClass1095.smethod_9(new GStruct146(this.genum223_0, gclass.genum225_0, gclass.genum224_0, int_, GEnum225.None));
		if (this.genum223_0.smethod_1(GEnum223.Finish))
		{
			GClass1519.smethod_29(new GStruct146(this.method_9() ? GEnum223.Finish : GEnum223.Whistle, gclass.genum225_0, gclass.genum224_0, int_, GEnum225.None), this.GetSamplePan(), true);
		}
	}

	// Token: 0x06003444 RID: 13380 RVA: 0x00158854 File Offset: 0x00156A54
	internal override bool HitTest(GStruct84 gstruct84_2, bool bool_17, float float_0)
	{
		this.bool_13 = this.bool_12;
		this.bool_12 = false;
		this.bool_14 = false;
		this.bool_16 = false;
		bool flag = false;
		if (GClass1328.bool_4 || GClass1328.bool_6 || GClass567.bool_10)
		{
			if (!this.method_9() && !GClass567.bool_10)
			{
				this.bool_16 = true;
			}
			else
			{
				flag = true;
				this.bool_12 = GClass1328.bool_4;
				this.bool_14 = (GClass1328.bool_4 && GClass1328.bool_6);
			}
		}
		if (GClass1328.bool_19 || GClass1328.bool_21)
		{
			if (this.method_9() && !GClass567.bool_10)
			{
				this.bool_16 = true;
			}
			else
			{
				flag = true;
				this.bool_12 = GClass1328.bool_19;
				this.bool_14 = (GClass1328.bool_19 && GClass1328.bool_21);
			}
		}
		if (this.bool_16 && !this.bool_9)
		{
			return Math.Abs(this.int_0 - GClass1519.int_4) <= this.gclass1095_0.int_1 && !this.bool_1;
		}
		this.bool_15 = (this.bool_9 && this.method_11());
		bool flag2 = GClass1328.bool_4 || GClass1328.bool_6;
		if (this.bool_15)
		{
			if (flag2)
			{
				if (!GClass1328.bool_3 || !GClass1328.bool_5)
				{
					this.bool_15 = false;
				}
			}
			else if (!GClass1328.bool_18 || !GClass1328.bool_20)
			{
				this.bool_15 = false;
			}
			this.bool_15 &= (GClass1519.int_4 - this.int_16 < 30);
		}
		return ((Math.Abs(this.int_0 - GClass1519.int_4) <= this.gclass1095_0.int_1 && !this.bool_9) || this.bool_15) && flag && !this.bool_1;
	}

	// Token: 0x06003445 RID: 13381 RVA: 0x00026CCF File Offset: 0x00024ECF
	private bool method_11()
	{
		return this.genum223_0.smethod_1(GEnum223.Finish);
	}

	// Token: 0x06003446 RID: 13382 RVA: 0x00026E17 File Offset: 0x00025017
	internal override string GetCircleTextureName()
	{
		if (!this.method_11())
		{
			return "taikohitcircle";
		}
		return "taikobigcircle";
	}

	// Token: 0x06003447 RID: 13383 RVA: 0x00158A10 File Offset: 0x00156C10
	internal override GEnum162 GetOrCalculateJudgement()
	{
		int num = Math.Abs(GClass1519.int_4 - this.int_0);
		if (num < this.gclass1095_0.int_3 && !this.bool_16)
		{
			this.genum162_0 = (GEnum162)1024;
		}
		else if (num < this.gclass1095_0.int_2 && !this.bool_16)
		{
			this.genum162_0 = (GEnum162)512;
		}
		else
		{
			this.genum162_0 = (GEnum162)(-131072);
		}
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) == null)
		{
			if (!this.bool_9)
			{
				if (this.method_11() && this.genum162_0 != (GEnum162)(-131072))
				{
					if (this.bool_14)
					{
						this.bool_1 = true;
						this.method_8(true);
						this.genum162_0 |= (GEnum162)65536;
					}
					else
					{
						this.bool_9 = true;
						this.genum162_1 = this.genum162_0;
						this.int_16 = GClass1519.int_4;
						this.genum162_0 |= (GEnum162)4194304;
					}
				}
				else
				{
					this.bool_1 = true;
				}
				if (this.genum162_0 > (GEnum162)0)
				{
					this.PlayHitSound();
				}
				this.ApplyJudgementAnimation(this.genum162_0 > (GEnum162)0);
				return this.genum162_0;
			}
			if (this.method_11())
			{
				this.bool_1 = true;
				if (this.bool_15)
				{
					this.bool_7 = false;
					if (GClass1519.int_4 - this.int_16 < 30 && this.bool_13 != this.bool_12)
					{
						this.method_8(true);
						return this.genum162_1 | (GEnum162)8388608;
					}
				}
			}
			return (GEnum162)0;
		}
		else
		{
			if (this.method_11())
			{
				if (this.genum162_0 != (GEnum162)(-131072))
				{
					if (this.bool_14)
					{
						this.bool_1 = true;
						this.method_8(true);
						this.PlayHitSound();
						this.ApplyJudgementAnimation(true);
						return this.genum162_0 | (GEnum162)65536;
					}
					if (!this.bool_9)
					{
						this.bool_9 = true;
						this.genum162_1 = this.genum162_0;
						this.int_16 = GClass1519.int_4;
						if (this.genum162_0 > (GEnum162)0)
						{
							this.PlayHitSound();
						}
						this.ApplyJudgementAnimation(this.genum162_0 > (GEnum162)0);
						return this.genum162_0 | (GEnum162)4194304;
					}
					if (this.bool_15)
					{
						this.bool_7 = false;
						if (GClass1519.int_4 - this.int_16 < 30 && this.bool_13 != this.bool_12)
						{
							this.bool_1 = true;
							this.method_8(true);
							this.ApplyJudgementAnimation(true);
							return this.genum162_1 | (GEnum162)8388608;
						}
					}
					return (GEnum162)0;
				}
			}
			this.bool_1 = true;
			if (!this.method_11() || (this.method_11() && !this.bool_9))
			{
				if (this.genum162_0 > (GEnum162)0)
				{
					this.PlayHitSound();
				}
				this.ApplyJudgementAnimation(this.genum162_0 > (GEnum162)0);
			}
			if (this.method_11() && this.bool_9)
			{
				return (GEnum162)0;
			}
			return this.genum162_0;
		}
	}

	// Token: 0x06003448 RID: 13384 RVA: 0x00026E2C File Offset: 0x0002502C
	internal override void ApplyJudgementAnimation(bool bool_17)
	{
		if (bool_17)
		{
			this.list_1.ForEach(new Action<GClass1360>(GClass1077.GClass953.instance.method_1));
			return;
		}
		base.ApplyJudgementAnimation(false);
	}

	// Token: 0x06003449 RID: 13385 RVA: 0x00158CD4 File Offset: 0x00156ED4
	protected override int GetPreemptTime()
	{
		float num = 1f;
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (((gclass934_ != null) ? gclass934_.gclass1040_0 : null) != null && (this.gclass1095_0.gclass615_0 & GEnum148.HardRock) > GEnum148.None)
		{
			num = 1.4f;
		}
		return (int)(600.0 / this.gclass1095_0.GetSliderVelocityAt(this.int_0) / 0.6000000238418579 * 1000.0 / (double)num);
	}

	// Token: 0x0600344A RID: 13386 RVA: 0x00026E54 File Offset: 0x00025054
	protected override float GetCircleScale()
	{
		if (!this.method_11())
		{
			return 0.65f;
		}
		return 1f;
	}

	// Token: 0x040026DF RID: 9951
	private bool bool_9;

	// Token: 0x040026E0 RID: 9952
	private int int_16;

	// Token: 0x040026E1 RID: 9953
	private bool bool_10;

	// Token: 0x040026E2 RID: 9954
	private bool bool_11;

	// Token: 0x040026E3 RID: 9955
	private bool bool_12;

	// Token: 0x040026E4 RID: 9956
	private bool bool_13;

	// Token: 0x040026E5 RID: 9957
	private bool bool_14;

	// Token: 0x040026E6 RID: 9958
	private bool bool_15;

	// Token: 0x040026E7 RID: 9959
	private bool bool_16;

	// Token: 0x040026E8 RID: 9960
	private GEnum162 genum162_1;

	// Token: 0x020006E0 RID: 1760
	[Serializable]
	public sealed class GClass953
	{
		// Token: 0x0600344B RID: 13387 RVA: 0x00026E69 File Offset: 0x00025069
		internal void method_0(GClass1360 gclass1360_0)
		{
			gclass1360_0.genum196_0 = (GEnum196)2;
		}

		// Token: 0x0600344C RID: 13388 RVA: 0x00026E72 File Offset: 0x00025072
		internal void method_1(GClass1360 gclass1360_0)
		{
			gclass1360_0.list_0.Clear();
		}

		// Token: 0x040026E9 RID: 9961
		public static readonly GClass1077.GClass953 instance = new GClass1077.GClass953();

		// Token: 0x040026EA RID: 9962
		public static Action<GClass1360> action;

		// Token: 0x040026EB RID: 9963
		public static Action<GClass1360> action2;
	}
}
