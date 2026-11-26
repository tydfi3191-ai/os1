using System;

// Token: 0x0200071C RID: 1820
[Attribute2]
public class GClass1063 : GClass1062
{
	// Token: 0x060035CD RID: 13773 RVA: 0x00166058 File Offset: 0x00164258
	internal GClass1063(GClass1095 gclass1095_1, int int_20, int int_21, GEnum223 genum223_1) : base(gclass1095_1, int_20, int_21, genum223_1)
	{
		if (gclass1095_1.gclass1405_0 != null)
		{
			this.CreateSprites();
		}
		this.InitializeTimingAndAnimations();
		if (gclass1095_1.gclass1405_0 != null)
		{
			this.CreateFeedbackSprites();
		}
	}

	// Token: 0x060035CE RID: 13774 RVA: 0x00027BA1 File Offset: 0x00025DA1
	internal int method_8()
	{
		return (int)this.float_0;
	}

	// Token: 0x060035CF RID: 13775 RVA: 0x00009E06 File Offset: 0x00008006
	public override int GetComboNumber()
	{
		return 1;
	}

	// Token: 0x060035D0 RID: 13776 RVA: 0x00006E54 File Offset: 0x00005054
	public override void SetComboNumber(int int_20)
	{
	}

	// Token: 0x060035D1 RID: 13777 RVA: 0x00026CDD File Offset: 0x00024EDD
	public override GStruct84 GetEndPosition()
	{
		return this.gstruct84_0;
	}

	// Token: 0x060035D2 RID: 13778 RVA: 0x00027BAA File Offset: 0x00025DAA
	public override void SetEndPosition(GStruct84 gstruct84_3)
	{
		this.gstruct84_0 = gstruct84_3;
	}

	// Token: 0x060035D3 RID: 13779 RVA: 0x00027BB3 File Offset: 0x00025DB3
	internal override bool IsActive()
	{
		return GClass1519.int_4 >= this.int_0 - GClass1095.int_6 && GClass1519.int_4 <= this.int_1;
	}

	// Token: 0x060035D4 RID: 13780 RVA: 0x00027BDA File Offset: 0x00025DDA
	protected virtual GClass1413 CreateFadeIn()
	{
		return new GClass1413(GEnum201.Fade, 0f, 1f, this.int_0 - GClass1095.int_6, this.int_0, (GEnum264)0);
	}

	// Token: 0x060035D5 RID: 13781 RVA: 0x001660AC File Offset: 0x001642AC
	protected virtual void CreateFeedbackSprites()
	{
		if (GClass1187.genum113_1 == GEnum113.Play)
		{
			this.gclass1360_9 = new GClass1360(GClass1422.smethod_1("spinner-spin", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(this.gstruct84_2.X, (float)(this.int_19 + 335)), GClass1405.smethod_2((float)(this.int_0 + 6)), false, GStruct88.White, null);
			this.gclass1360_9.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, this.int_0 - GClass1095.int_6 / 2, this.int_0, (GEnum264)0));
			this.gclass1360_9.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, this.int_1 - Math.Min(400, this.int_1 - this.int_0), this.int_1, (GEnum264)0));
			this.list_1.Add(this.gclass1360_9);
			this.gclass1360_7 = new GClass1360(GClass1422.smethod_1("spinner-clear", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(this.gstruct84_2.X, (float)(this.int_19 + 115)), GClass1405.smethod_2((float)(this.int_0 + 7)), false, GStruct88.White, null);
			this.gclass1360_7.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0f, this.int_0, this.int_1, (GEnum264)0));
			this.list_1.Add(this.gclass1360_7);
		}
		if (this.bool_8)
		{
			this.gclass1360_5 = new GClass1360(GClass1422.smethod_1("spinner-glow", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(this.gstruct84_2.X, (float)(this.int_19 + 219)), GClass1405.smethod_2((float)(this.int_0 - 1)), false, GStruct88.TransparentWhite, null);
			this.gclass1360_5.bool_7 = true;
			this.gclass1360_5.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0f, this.int_0, this.int_1, (GEnum264)0));
			this.list_1.Add(this.gclass1360_5);
			GClass1357 gclass = this.gclass1360_3;
			GClass1357 gclass2 = this.gclass1360_4;
			GClass1357 gclass3 = this.gclass1360_1;
			GClass1357 gclass4 = this.gclass1360_2;
			GClass1357 gclass5 = this.gclass1360_5;
			float float_ = 0.8f;
			float num = 0.8f;
			gclass5.float_2 = float_;
			float float_2 = num;
			num = 0.8f;
			gclass4.float_2 = float_2;
			float float_3 = num;
			num = 0.8f;
			gclass3.float_2 = float_3;
			float float_4 = num;
			num = 0.8f;
			gclass2.float_2 = float_4;
			gclass.float_2 = num;
		}
	}

	// Token: 0x060035D6 RID: 13782 RVA: 0x0016631C File Offset: 0x0016451C
	internal virtual void CreateSprites()
	{
		this.bool_8 = (GClass651.smethod_20() && (GClass651.bool_0 || GClass1422.smethod_1("spinner-circle", (GEnum199)4, null) == null) && GClass1422.smethod_1("spinner-background", (GEnum199)2, null) == null);
		if (GClass1187.gclass1387_0.bool_0)
		{
			this.int_19 -= 16;
		}
		this.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.method_0() / Math.Max(1f, GClass1187.gclass1433_0.method_5()) / 2f, (float)(this.int_19 + 219));
		GStruct88 gstruct;
		if (GClass1187.genum113_1 == GEnum113.Play && GClass567.gclass934_0 != null && ((this.gclass1095_0.gclass615_0 & GEnum148.SpunOut) > GEnum148.None || GClass567.bool_11))
		{
			gstruct = GStruct88.Gray;
		}
		else
		{
			gstruct = GStruct88.White;
		}
		GStruct88 gstruct2 = gstruct;
		if (GClass1187.genum113_1 == GEnum113.Play && GClass651.gclass646_0.SpinnerFadePlayfield)
		{
			this.list_1.Add(new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)1, new GStruct84(0f, 0f), GClass1405.smethod_2((float)(this.int_0 - 1)), false, GStruct88.Black, null)
			{
				float_2 = 1.6f,
				gstruct84_2 = new GStruct84(640f, (float)this.int_19)
			});
			if (GClass1187.gclass1387_0.bool_0)
			{
				this.list_1.Add(new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)1, new GStruct84(0f, 461f), GClass1405.smethod_2((float)(this.int_0 - 1)), false, GStruct88.Black, null)
				{
					float_2 = 1.6f,
					gstruct84_2 = new GStruct84(640f, 19f)
				});
			}
		}
		if (this.bool_8)
		{
			this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("spinner-top", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.gstruct84_2, GClass1405.smethod_2((float)(this.int_0 + 1)), false, gstruct2, null);
			this.list_1.Add(this.gclass1360_1);
			this.gclass1360_2 = new GClass1360(GClass1422.smethod_1("spinner-bottom", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.gstruct84_2, GClass1405.smethod_2((float)this.int_0), false, gstruct2, null);
			this.list_1.Add(this.gclass1360_2);
			this.gclass1360_3 = new GClass1360(GClass1422.smethod_1("spinner-middle", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.gstruct84_2, GClass1405.smethod_2((float)(this.int_0 + 3)), false, GStruct88.TransparentWhite, null);
			this.list_1.Add(this.gclass1360_3);
			this.gclass1360_4 = new GClass1360(GClass1422.smethod_1("spinner-middle2", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.gstruct84_2, GClass1405.smethod_2((float)(this.int_0 + 2)), false, GStruct88.TransparentWhite, null);
			this.list_1.Add(this.gclass1360_4);
		}
		else
		{
			GClass1380 gclass = null;
			if (!GClass651.bool_0)
			{
				gclass = GClass1422.smethod_1("spinner-background.jpg", (GEnum199)4, null);
			}
			if (gclass == null)
			{
				gclass = GClass1422.smethod_1("spinner-background", (GEnum199)6, null);
			}
			GStruct88 gstruct88_ = GClass651.dictionary_1.ContainsKey("SpinnerBackground") ? GClass651.dictionary_1["SpinnerBackground"] : new GStruct88(100, 100, 100, byte.MaxValue);
			this.gclass1360_6 = new GClass1360(gclass, (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.gstruct84_2, GClass1405.smethod_2((float)(this.int_0 - 1)), false, gstruct88_, null);
			this.list_1.Add(this.gclass1360_6);
			this.gclass1360_1 = new GClass1360(GClass1422.smethod_1("spinner-circle", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.gstruct84_2, GClass1405.smethod_2((float)this.int_0), false, gstruct2, null);
			this.list_1.Add(this.gclass1360_1);
			this.gclass1360_10 = new GClass1360(GClass1422.smethod_1("spinner-metre", (GEnum199)7, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)1, new GStruct84(this.gstruct84_2.X - 320f, (float)this.int_19), GClass1405.smethod_2((float)(this.int_0 + 1)), false, gstruct2, null);
			this.gclass1360_10.int_2 = 0;
			this.list_1.Add(this.gclass1360_10);
		}
		if (GClass1187.genum113_1 == GEnum113.Play)
		{
			this.gclass1360_8 = new GClass1360(GClass1422.smethod_1("spinner-rpm", (GEnum199)7, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)1, new GStruct84(this.gstruct84_2.X - 87f, 445f), GClass1405.smethod_2((float)(this.int_0 + 3)), false, gstruct2, null);
			this.gclass1368_1 = new GClass1368(string.Empty, GClass651.gclass646_0.FontScore, (float)GClass651.gclass646_0.FontScoreOverlap, (GEnum196)6, GEnum275.TopRight, (GEnum263)1, new GStruct84(this.gstruct84_2.X + 80f, 448f), GClass1405.smethod_2((float)(this.int_0 + 4)), false, gstruct2, true, (GEnum199)7)
			{
				float_2 = 0.9f
			};
			this.list_1.Add(this.gclass1368_1);
			this.list_1.Add(this.gclass1360_8);
		}
		if (this.gclass1360_1.GetTexture().genum199_0 != (GEnum199)1 && (this.gclass1095_0.gclass615_0 & GEnum148.Hidden) <= GEnum148.None && !this.gclass1095_0.method_12())
		{
			this.gclass1360_0 = new GClass1360(GClass1422.smethod_1("spinner-approachcircle", (GEnum199)7, null), (GEnum196)6, GEnum275.Centre, (GEnum263)1, this.gstruct84_2, GClass1405.smethod_2((float)(this.int_0 + 2)), false, gstruct2, null);
			this.list_1.Add(this.gclass1360_0);
		}
		this.gclass1368_0 = new GClass1368(string.Empty, GClass651.gclass646_0.FontScore, (float)GClass651.gclass646_0.FontScoreOverlap, (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(this.gstruct84_2.X, (float)(this.int_19 + 299)), GClass1405.smethod_2((float)(this.int_0 + 3)), false, gstruct2, true, (GEnum199)7);
		this.list_1.Add(this.gclass1368_0);
	}

	// Token: 0x060035D7 RID: 13783 RVA: 0x001668DC File Offset: 0x00164ADC
	protected virtual void InitializeTimingAndAnimations()
	{
		foreach (GClass1360 gclass in this.list_1)
		{
			if (gclass.int_0 != -5)
			{
				gclass.list_0.Clear();
				gclass.list_0.Add(this.CreateFadeIn());
				gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, this.int_1, this.int_1 + GClass1095.int_7, (GEnum264)0));
			}
		}
		GClass1360 gclass2 = this.gclass1360_0;
		if (gclass2 != null)
		{
			gclass2.list_0.Add(new GClass1413(GEnum201.Scale, 1.86f, 0.1f, this.int_0, this.int_1, (GEnum264)0));
		}
		if (GClass1187.genum113_1 == GEnum113.Edit)
		{
			this.gclass1413_0 = new GClass1413(GEnum201.Rotation, 0f, 0f, this.int_0, this.int_1, (GEnum264)0);
			GClass1360 gclass3 = this.gclass1360_1;
			if (gclass3 != null)
			{
				gclass3.list_0.Add(this.gclass1413_0);
			}
		}
		GClass1368 gclass4 = this.gclass1368_1;
		if (gclass4 != null)
		{
			gclass4.list_0.Add(new GClass1413(this.gclass1368_1.gstruct84_1 + new GStruct84(0f, 50f), this.gclass1368_1.gstruct84_1, this.int_0 - GClass1095.int_6, this.int_0, (GEnum264)1));
		}
		GClass1360 gclass5 = this.gclass1360_8;
		if (gclass5 != null)
		{
			gclass5.list_0.Add(new GClass1413(this.gclass1360_8.gstruct84_1 + new GStruct84(0f, 50f), this.gclass1360_8.gstruct84_1, this.int_0 - GClass1095.int_6, this.int_0, (GEnum264)1));
		}
		this.float_0 = 0f;
		this.int_16 = (int)((double)((float)base.GetDuration() / 1000f) * this.gclass1095_0.double_1);
		this.double_3 = 8E-05 + Math.Max(0.0, (5000.0 - (double)base.GetDuration()) / 1000.0 / 2000.0);
	}

	// Token: 0x060035D8 RID: 13784 RVA: 0x00166B18 File Offset: 0x00164D18
	internal override void Update()
	{
		if (!this.bool_1 && GClass1519.int_4 >= this.int_0)
		{
			double num = Math.Pow(0.9, (double)GClass1328.int_3 / 16.666666666666668);
			this.double_4 = this.double_4 * num + (1.0 - num) * (Math.Abs(this.double_5) * 1000.0) / 6.283185307179586 * 60.0;
			if (this.gclass1368_1 != null)
			{
				this.gclass1368_1.SetText(string.Format("{0:#,0}", this.double_4));
			}
			GClass567 gclass567_ = GClass567.gclass567_0;
			if (gclass567_ != null)
			{
				gclass567_.method_37(this.double_4);
			}
			if (this.gclass1360_3 != null)
			{
				this.gclass1360_3.gstruct88_0 = GClass1607.smethod_3(GStruct88.White, GStruct88.Red, (float)(GClass1519.int_4 - this.int_0) / (float)base.GetDuration());
			}
			if (GClass1187.genum113_1 == GEnum113.Edit)
			{
				this.gclass1413_0.float_1 = (float)((double)this.int_16 * 3.141592653589793);
				this.float_0 = (float)((double)((GClass1519.int_4 - this.int_0) / 1000) * this.gclass1095_0.double_1);
			}
			else if (GClass1519.int_4 < this.int_1 && GClass1519.int_4 > this.int_0 && !GClass567.bool_8 && GClass1328.int_3 > 0)
			{
				double num2 = GClass1095.smethod_5(this.double_3 * (double)GClass1328.int_3, this.gclass1095_0.gclass615_0);
				if ((GClass1187.genum113_1 != GEnum113.Play || (this.gclass1095_0.gclass615_0 & GEnum148.SpunOut) <= GEnum148.None) && !GClass567.bool_11)
				{
					if (this.double_6 > this.double_5)
					{
						this.double_5 += Math.Min(this.double_6 - this.double_5, (this.double_5 >= 0.0 || !GClass567.bool_10) ? num2 : (num2 / 4.0));
					}
					else
					{
						this.double_5 += Math.Max(this.double_6 - this.double_5, (this.double_5 <= 0.0 || !GClass567.bool_10) ? (0.0 - num2) : ((0.0 - num2) / 4.0));
					}
				}
				else
				{
					this.double_5 = 0.03;
				}
				this.double_5 = Math.Max(-0.05, Math.Min(this.double_5, 0.05));
				float num3 = (float)(this.double_5 * (double)GClass1328.int_3);
				float num4 = (this.gclass1360_4 == null || this.gclass1360_4.GetTexture() == null) ? 1f : 0.5f;
				this.gclass1360_1.float_1 += (float)GClass1095.smethod_5((double)(num3 * num4), this.gclass1095_0.gclass615_0);
				if (this.gclass1360_4 != null)
				{
					this.gclass1360_4.float_1 += (float)GClass1095.smethod_5((double)num3, this.gclass1095_0.gclass615_0);
					this.gclass1360_2.float_1 = this.gclass1360_1.float_1 / 3f;
				}
				if (this.double_5 != 0.0)
				{
					this.method_11();
				}
				else
				{
					this.StopHitSounds();
				}
				this.float_0 += Math.Min(1f, Math.Abs((float)((double)num3 / 3.141592653589793)));
			}
			this.method_12(Math.Abs(this.float_0) / (float)this.int_16 * 100f);
			GClass1063.GEnum151 genum = this.genum151_0;
			if (genum != (GClass1063.GEnum151)0)
			{
				if (genum != (GClass1063.GEnum151)1)
				{
					return;
				}
				if (this.int_17 >= this.method_10())
				{
					if (this.gclass1360_5 != null)
					{
						this.gclass1360_5.gstruct88_0 = new GStruct88(3, 151, byte.MaxValue);
					}
					if (this.gclass1360_9 != null)
					{
						this.gclass1360_9.method_15(100, (GEnum264)0, 0);
						this.gclass1360_7.list_0.Clear();
						this.gclass1360_7.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1519.int_4, Math.Min(this.int_1, GClass1519.int_4 + 400), (GEnum264)1));
						this.gclass1360_7.list_0.Add(new GClass1413(GEnum201.Scale, 2f, 0.8f, GClass1519.int_4, Math.Min(this.int_1, GClass1519.int_4 + 240), (GEnum264)1));
						this.gclass1360_7.list_0.Add(new GClass1413(GEnum201.Scale, 0.8f, 1f, Math.Min(this.int_1, GClass1519.int_4 + 240), Math.Min(this.int_1, GClass1519.int_4 + 400), (GEnum264)0));
						this.gclass1360_7.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, this.int_1 - 50, this.int_1, (GEnum264)0));
					}
					this.genum151_0 = (GClass1063.GEnum151)2;
				}
			}
			else if (this.int_17 >= this.GetMinimumHalfTurns())
			{
				GClass1360 gclass = this.gclass1360_9;
				if (gclass != null)
				{
					gclass.method_15(300, (GEnum264)0, 0);
				}
				this.genum151_0 = (GClass1063.GEnum151)1;
				return;
			}
			return;
		}
	}

	// Token: 0x060035D9 RID: 13785 RVA: 0x00167088 File Offset: 0x00165288
	internal override GEnum162 JudgeAtPosition(GStruct84 gstruct84_3)
	{
		GEnum162 result = (GEnum162)0;
		if (!GClass1328.bool_25)
		{
			return (GEnum162)0;
		}
		double num = (GClass1328.int_4 > 0) ? ((double)(GClass1519.int_4 - GClass1328.int_4)) : 16.666666666666668;
		if (num < 0.0)
		{
			return result;
		}
		GStruct84 gstruct = gstruct84_3 - this.gclass1360_1.gstruct84_3;
		double num2 = Math.Atan2((double)gstruct.Y, (double)gstruct.X);
		if (this.nullable_1 == null)
		{
			if (this.method_9())
			{
				this.nullable_1 = new double?(0.0);
			}
			else
			{
				this.nullable_1 = new double?(num2);
			}
		}
		double num3 = num2 - this.nullable_1.Value;
		double? num4 = num2 - this.nullable_1;
		double num5 = -3.141592653589793;
		if (num4.GetValueOrDefault() < num5 & num4 != null)
		{
			num3 = 6.283185307179586 + num2 - this.nullable_1.Value;
		}
		else
		{
			num4 = this.nullable_1 - num2;
			num5 = -3.141592653589793;
			if (num4.GetValueOrDefault() < num5 & num4 != null)
			{
				num3 = -6.283185307179586 - this.nullable_1.Value + num2;
			}
		}
		double num6 = Math.Pow(0.999, num);
		this.double_7 = num6 * this.double_7 + (1.0 - num6) * num;
		if (num3 == 0.0)
		{
			int num7 = this.int_18;
			this.int_18 = num7 + 1;
			this.double_6 = ((num7 < 1) ? (this.double_6 / 3.0) : 0.0);
		}
		else
		{
			this.int_18 = 0;
			if (!GClass567.bool_10 && ((GClass1328.genum103_0 == GEnum103.Released && GClass1328.genum103_5 == GEnum103.Released) || GClass1519.int_4 < this.int_0 || GClass1519.int_4 > this.int_1))
			{
				num3 = 0.0;
			}
			if (Math.Abs(num3) < 3.141592653589793)
			{
				if (GClass1095.smethod_5(this.double_7, this.gclass1095_0.gclass615_0) > 17.333332697550457)
				{
					double num8 = GClass1095.smethod_5(num, this.gclass1095_0.gclass615_0);
					this.double_6 = ((num8 > 0.0) ? (num3 / num8) : 0.0);
				}
				else
				{
					this.double_6 = num3 / 16.666666666666668;
				}
			}
			else
			{
				this.double_6 = 0.0;
			}
		}
		this.nullable_1 = new double?(num2);
		if (this.method_8() == this.int_15)
		{
			return (GEnum162)0;
		}
		this.int_17++;
		if (GClass651.gclass646_0.SpinnerFrequencyModulate)
		{
			GClass1519.smethod_22((float)this.int_17 / (float)this.int_16);
		}
		if (this.int_17 > this.int_16 + 3 && (this.int_17 - (this.int_16 + 3)) % 2 == 0)
		{
			if (this.gclass1360_5 != null)
			{
				this.gclass1360_5.method_39(GStruct88.White, 200);
			}
			result = (GEnum162)16384;
			if ((GClass942.genum148_0 & GEnum148.Cinema) <= GEnum148.None)
			{
				GClass1519.smethod_23("spinnerbonus", GClass1519.smethod_43(GClass1519.smethod_44()), (GEnum199)7, true);
			}
			this.gclass1368_0.SetText((1000 * (this.int_17 - (this.int_16 + 3)) / 2).ToString());
			this.gclass1368_0.list_0.Clear();
			this.gclass1368_0.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4, GClass1519.int_4 + 800, (GEnum264)0));
			this.gclass1368_0.list_0.Add(new GClass1413(GEnum201.Scale, 2f, 1.28f, GClass1519.int_4, GClass1519.int_4 + 800, (GEnum264)0));
			this.gclass1368_0.list_0[0].genum264_0 = (GEnum264)1;
			this.gclass1368_0.list_0[1].genum264_0 = (GEnum264)1;
			this.gclass1368_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0f, this.int_1 + 800, this.int_1 + 800, (GEnum264)0));
		}
		else if (this.int_17 > 1 && this.int_17 % 2 == 0)
		{
			result = (GEnum162)8192;
		}
		else if (this.int_17 > 1)
		{
			result = (GEnum162)4096;
		}
		this.int_15 = this.method_8();
		return result;
	}

	// Token: 0x060035DA RID: 13786 RVA: 0x0016755C File Offset: 0x0016575C
	private bool method_9()
	{
		GClass934 gclass934_ = GClass1328.gclass934_0;
		DateTime? dateTime = (gclass934_ != null) ? new DateTime?(gclass934_.dateTime_0) : null;
		DateTime t = new DateTime(2019, 5, 10);
		if (!(dateTime < t))
		{
			GClass934 gclass934_2 = GClass1328.gclass934_0;
			return gclass934_2 != null && gclass934_2.int_7 < 20190510;
		}
		return true;
	}

	// Token: 0x060035DB RID: 13787 RVA: 0x00027BFF File Offset: 0x00025DFF
	private int GetMinimumHalfTurns()
	{
		if (!this.method_9())
		{
			return Math.Max(0, this.int_16 / 4);
		}
		return this.int_16;
	}

	// Token: 0x060035DC RID: 13788 RVA: 0x00027C1E File Offset: 0x00025E1E
	private int method_10()
	{
		if (!this.method_9())
		{
			return this.int_16;
		}
		return this.int_16 + 1;
	}

	// Token: 0x060035DD RID: 13789 RVA: 0x001675CC File Offset: 0x001657CC
	internal override GEnum162 GetOrCalculateJudgement()
	{
		this.StopHitSounds();
		GClass1360 gclass = this.gclass1360_5;
		if (gclass != null)
		{
			gclass.method_15(300, (GEnum264)0, 0);
		}
		this.bool_1 = true;
		if (this.method_9())
		{
			if (this.int_17 < this.GetMinimumHalfTurns())
			{
				return (GEnum162)(-131072);
			}
			this.PlayHitSound();
			if (this.int_17 > this.method_10())
			{
				return (GEnum162)1024;
			}
			if (this.int_17 > this.method_10() - 1)
			{
				return (GEnum162)512;
			}
			return (GEnum162)256;
		}
		else
		{
			if (this.int_16 == 0)
			{
				this.PlayHitSound();
				return (GEnum162)1024;
			}
			if (this.int_17 < this.GetMinimumHalfTurns())
			{
				return (GEnum162)(-131072);
			}
			this.PlayHitSound();
			if (this.int_17 > this.method_10())
			{
				return (GEnum162)1024;
			}
			if (this.int_17 > this.method_10() - 2)
			{
				return (GEnum162)512;
			}
			return (GEnum162)256;
		}
	}

	// Token: 0x060035DE RID: 13790 RVA: 0x001676B0 File Offset: 0x001658B0
	private void method_11()
	{
		GClass1519.smethod_31(GClass651.gclass646_0.SpinnerFrequencyModulate ? new float?((float)this.int_17 / (float)this.int_16) : null);
	}

	// Token: 0x060035DF RID: 13791 RVA: 0x00027C37 File Offset: 0x00025E37
	internal override void StopHitSounds()
	{
		GClass1519.smethod_34();
	}

	// Token: 0x060035E0 RID: 13792 RVA: 0x001676F0 File Offset: 0x001658F0
	private void method_12(float float_1)
	{
		if (this.gclass1360_5 != null)
		{
			if (this.genum151_0 < (GClass1063.GEnum151)2)
			{
				this.gclass1360_5.gstruct88_0 = new GStruct88(3, 151, byte.MaxValue);
				GClass1413 gclass = (this.gclass1360_5.list_0.Count > 0) ? this.gclass1360_5.list_0[0] : null;
				if (gclass != null)
				{
					gclass.float_0 = (gclass.float_1 = Math.Min(1f, float_1 / 100f));
				}
				this.gclass1360_3.float_2 = (this.gclass1360_4.float_2 = (this.gclass1360_1.float_2 = (this.gclass1360_2.float_2 = (this.gclass1360_5.float_2 = 0.8f + GClass1614.smethod_7(float_1 / 100f, 0f, 0.2f, 1f)))));
			}
			return;
		}
		float_1 = Math.Min(99f, float_1);
		int num = (int)float_1 / 10;
		if (GClass651.gclass646_0.SpinnerNoBlink || GClass1545.smethod_7((double)((float)((int)float_1 % 10) / 10f)))
		{
			num++;
		}
		if (this.gclass1360_10 != null)
		{
			this.gclass1360_10.int_5 = (int)(69.2 * (double)(10 - num));
			this.gclass1360_10.int_2 = (int)(69.2 * (double)num);
			this.gclass1360_10.gstruct84_1.Y = (float)((double)this.int_19 + 43.25 * (double)(10 - num));
		}
	}

	// Token: 0x060035E1 RID: 13793 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void SetComboColour(GStruct88 gstruct88_1)
	{
	}

	// Token: 0x060035E2 RID: 13794 RVA: 0x0016787C File Offset: 0x00165A7C
	internal override GClass1056 Clone()
	{
		GClass1063 gclass = new GClass1063(this.gclass1095_0, this.int_0, this.int_1, this.genum223_0);
		gclass.method_3(base.method_2());
		gclass.SetNewCombo(this.IsNewCombo());
		gclass.genum225_0 = this.genum225_0;
		gclass.genum225_1 = this.genum225_1;
		gclass.int_12 = this.int_12;
		gclass.int_11 = this.int_11;
		gclass.string_1 = this.string_1;
		return gclass;
	}

	// Token: 0x060035E3 RID: 13795 RVA: 0x00027C3E File Offset: 0x00025E3E
	internal override void OnSelected()
	{
		this.gclass1360_1.gstruct88_0 = GStruct88.BlueViolet;
	}

	// Token: 0x060035E4 RID: 13796 RVA: 0x00027C50 File Offset: 0x00025E50
	internal override void OnDeselected()
	{
		this.gclass1360_1.gstruct88_0 = GStruct88.White;
	}

	// Token: 0x060035E5 RID: 13797 RVA: 0x001678FC File Offset: 0x00165AFC
	internal override void SetStartTime(int int_20)
	{
		int num = int_20 - this.int_0;
		this.int_0 += num;
		this.SetEndTime(this.int_1 + num);
	}

	// Token: 0x060035E6 RID: 13798 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void SetPosition(GStruct84 gstruct84_3, bool bool_9 = false)
	{
	}

	// Token: 0x060035E7 RID: 13799 RVA: 0x00167930 File Offset: 0x00165B30
	internal override void SetEndTime(int int_20)
	{
		int num = -1;
		if (base.GetDuration() >= this.gclass1095_0.int_4)
		{
			num = base.GetDuration();
		}
		this.int_1 = Math.Max(this.int_0, int_20);
		this.InitializeTimingAndAnimations();
		if (!this.gclass1095_0.list_3.Contains(this))
		{
			return;
		}
		if (num < 0)
		{
			this.gclass1095_0.method_17(this, true);
			return;
		}
		if (base.GetDuration() < this.gclass1095_0.int_4)
		{
			this.gclass1095_0.int_5--;
			if (this.gclass1095_0.int_5 == 0)
			{
				this.gclass1095_0.method_16();
				return;
			}
		}
		else if (base.GetDuration() > num)
		{
			this.gclass1095_0.method_17(this, true);
		}
	}

	// Token: 0x060035E8 RID: 13800 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void Shake()
	{
	}

	// Token: 0x060035E9 RID: 13801 RVA: 0x00027C62 File Offset: 0x00025E62
	internal override void ResetJudgementState()
	{
		base.ResetJudgementState();
	}

	// Token: 0x040027E8 RID: 10216
	protected GClass1360 gclass1360_0;

	// Token: 0x040027E9 RID: 10217
	private bool bool_8;

	// Token: 0x040027EA RID: 10218
	protected GClass1413 gclass1413_0;

	// Token: 0x040027EB RID: 10219
	private double? nullable_1;

	// Token: 0x040027EC RID: 10220
	private int int_15;

	// Token: 0x040027ED RID: 10221
	private double double_3;

	// Token: 0x040027EE RID: 10222
	internal int int_16;

	// Token: 0x040027EF RID: 10223
	private double double_4;

	// Token: 0x040027F0 RID: 10224
	private int int_17;

	// Token: 0x040027F1 RID: 10225
	protected GClass1360 gclass1360_1;

	// Token: 0x040027F2 RID: 10226
	protected GClass1368 gclass1368_0;

	// Token: 0x040027F3 RID: 10227
	private GClass1360 gclass1360_2;

	// Token: 0x040027F4 RID: 10228
	private GClass1360 gclass1360_3;

	// Token: 0x040027F5 RID: 10229
	private GClass1360 gclass1360_4;

	// Token: 0x040027F6 RID: 10230
	private GClass1360 gclass1360_5;

	// Token: 0x040027F7 RID: 10231
	private GClass1360 gclass1360_6;

	// Token: 0x040027F8 RID: 10232
	private GClass1360 gclass1360_7;

	// Token: 0x040027F9 RID: 10233
	private GClass1360 gclass1360_8;

	// Token: 0x040027FA RID: 10234
	private GClass1360 gclass1360_9;

	// Token: 0x040027FB RID: 10235
	private GClass1360 gclass1360_10;

	// Token: 0x040027FC RID: 10236
	private GClass1368 gclass1368_1;

	// Token: 0x040027FD RID: 10237
	internal double double_5;

	// Token: 0x040027FE RID: 10238
	protected double double_6;

	// Token: 0x040027FF RID: 10239
	private int int_18;

	// Token: 0x04002800 RID: 10240
	protected int int_19 = 45;

	// Token: 0x04002801 RID: 10241
	private GClass1063.GEnum151 genum151_0;

	// Token: 0x04002802 RID: 10242
	private float float_0;

	// Token: 0x04002803 RID: 10243
	protected GStruct84 gstruct84_2;

	// Token: 0x04002804 RID: 10244
	private double double_7 = 16.666666666666668;

	// Token: 0x0200071D RID: 1821
	[Attribute2]
	public enum GEnum151
	{

	}
}
