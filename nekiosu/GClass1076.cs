using System;

// Token: 0x020007FC RID: 2044
[Attribute2]
public class GClass1076 : GClass1067
{
	// Token: 0x06003B13 RID: 15123 RVA: 0x0018848C File Offset: 0x0018668C
	internal GClass1076(GClass1095 gclass1095_1 = null) : this(gclass1095_1, GStruct84.Zero, 0, false, false, false, false, 0)
	{
	}

	// Token: 0x06003B14 RID: 15124 RVA: 0x001884AC File Offset: 0x001866AC
	internal GClass1076(GClass1095 gclass1095_1, GStruct84 gstruct84_2, int int_16, bool bool_9, GEnum223 genum223_1, int int_17 = 0) : this(gclass1095_1, gstruct84_2, int_16, bool_9, genum223_1.smethod_1(GEnum223.Whistle), genum223_1.smethod_1(GEnum223.Finish), genum223_1.smethod_1(GEnum223.Clap), int_17)
	{
	}

	// Token: 0x06003B15 RID: 15125 RVA: 0x001884E0 File Offset: 0x001866E0
	internal GClass1076(GClass1095 gclass1095_1, GStruct84 gstruct84_2, int int_16 = 0, bool bool_9 = false, bool bool_10 = false, bool bool_11 = false, bool bool_12 = false, int int_17 = 0) : base(gclass1095_1)
	{
		this.gstruct84_0 = gstruct84_2;
		this.gstruct84_1 = gstruct84_2;
		this.int_0 = int_16;
		this.int_1 = int_16;
		this.genum165_0 = GEnum165.Normal;
		this.genum223_0 = GEnum223.None;
		this.genum225_0 = GEnum225.None;
		this.genum225_1 = GEnum225.None;
		if (bool_9)
		{
			this.genum165_0 |= GEnum165.NewCombo;
			this.int_4 = int_17;
		}
		if (bool_10)
		{
			this.genum223_0 |= GEnum223.Whistle;
		}
		if (bool_11)
		{
			this.genum223_0 |= GEnum223.Finish;
		}
		if (bool_12)
		{
			this.genum223_0 |= GEnum223.Clap;
		}
		if (((gclass1095_1 != null) ? gclass1095_1.gclass1405_0 : null) == null)
		{
			return;
		}
		int preemptTime = this.GetPreemptTime();
		bool flag = (this.gclass1095_0.gclass615_0 & GEnum148.Hidden) > GEnum148.None;
		bool flag2 = this.ShouldShowApproachCircle() && !gclass1095_1.method_12() && (!flag || (gclass1095_1.list_3.Count == 0 && GClass1486.gclass1491_140));
		GStruct88 white = GStruct88.White;
		GClass1380 gclass1380_ = GClass1422.smethod_1("approachcircle", (GEnum199)7, null);
		GClass1380 gclass = GClass1422.smethod_0(new string[]
		{
			this.GetCircleTextureName(),
			"hitcircle"
		}, (GEnum199)7);
		GClass1380[] array;
		if (this is GClass1077)
		{
			array = GClass1422.smethod_4(((gclass != null) ? gclass.string_1 : "hitcircle") + "overlay", (GEnum199)7, true);
		}
		else
		{
			(array = new GClass1380[1])[0] = GClass1422.smethod_1(((gclass != null) ? gclass.string_1 : "hitcircle") + "overlay", (GEnum199)7, null);
		}
		GClass1380[] gclass1380_2 = array;
		this.gclass1360_0 = new GClass1360(gclass1380_, (GEnum196)1, GEnum275.Centre, (GEnum263)1, this.gstruct84_0, GClass1405.smethod_3((float)(2000 + this.int_0 - preemptTime)), false, white, null);
		if (flag2)
		{
			this.list_1.Add(this.gclass1360_0);
		}
		this.gclass1360_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 0.9f, int_16 - preemptTime, Math.Min(int_16, int_16 - preemptTime + GClass1095.int_6 * 2), (GEnum264)0));
		this.gclass1360_0.list_0.Add(new GClass1413(GEnum201.Scale, 4f, 1f, int_16 - preemptTime, int_16, (GEnum264)0));
		this.gclass1360_1 = new GClass1360(gclass, (GEnum196)1, GEnum275.Centre, (GEnum263)1, this.gstruct84_0, GClass1405.smethod_4((float)this.int_0), false, white, null)
		{
			int_0 = 1
		};
		this.list_1.Add(this.gclass1360_1);
		this.list_0.Add(this.gclass1360_1);
		this.gclass1362_0 = new GClass1362(gclass1380_2, (GEnum196)1, GEnum275.Centre, (GEnum263)1, this.gstruct84_0, GClass1405.smethod_4((float)(this.int_0 - ((!this.gclass1095_0.method_30()) ? 1 : 2))), false, GStruct88.White);
		this.gclass1362_0.method_52(500.0);
		this.list_1.Add(this.gclass1362_0);
		this.list_0.Add(this.gclass1362_0);
		this.gclass1360_2 = new GClass1368(null, GClass651.gclass646_0.FontHitCircle, (float)GClass651.gclass646_0.FontHitCircleOverlap, (GEnum196)1, GEnum275.Centre, (GEnum263)1, this.gstruct84_0, GClass1405.smethod_4((float)(this.int_0 - (this.gclass1095_0.method_30() ? 1 : 2))), false, GStruct88.White, true, (GEnum199)7);
		this.gclass1360_2.float_2 = 0.8f;
		if (this.ShouldShowComboNumber())
		{
			this.list_1.Add(this.gclass1360_2);
		}
		GClass1413 gclass2 = (!flag || gclass1095_1.IsInfiniteApproach) ? new GClass1413(GEnum201.Fade, 0f, 1f, int_16 - preemptTime, int_16 - preemptTime + GClass1095.int_6, (GEnum264)0) : new GClass1413(GEnum201.Fade, 0f, 1f, int_16 - preemptTime, int_16 - (int)((double)preemptTime * 0.6), (GEnum264)0);
		this.gclass1360_1.list_0.Add(gclass2.Clone());
		this.gclass1362_0.list_0.Add(gclass2.Clone());
		this.gclass1360_2.list_0.Add(gclass2.Clone());
		if (GClass1187.genum113_1 == GEnum113.Edit)
		{
			this.gclass1360_3 = new GClass1360(GClass1422.smethod_1("hitcircleselect", (GEnum199)7, null), (GEnum196)1, GEnum275.Centre, (GEnum263)0, this.gstruct84_0, GClass1405.smethod_4((float)(this.int_0 - 3)), true, GStruct88.TransparentWhite, null);
			this.list_1.Add(this.gclass1360_3);
			if (GClass1486.gclass1491_67)
			{
				this.ApplyJudgementAnimation(true);
			}
			else
			{
				gclass2 = new GClass1413(GEnum201.Fade, 1f, 0f, int_16, int_16 + this.gclass1095_0.method_23(), (GEnum264)0);
				this.gclass1360_1.list_0.Add(gclass2.Clone());
				this.gclass1362_0.list_0.Add(gclass2.Clone());
				this.gclass1360_2.list_0.Add(gclass2.Clone());
				this.gclass1360_0.list_0.Add(gclass2.Clone());
			}
			this.gclass1360_0.list_0.Add(new GClass1413(GEnum201.Scale, 1f, 1.1f, int_16, int_16 + 100, (GEnum264)0));
			return;
		}
		this.ResetJudgementState();
	}

	// Token: 0x06003B16 RID: 15126 RVA: 0x0002AAF5 File Offset: 0x00028CF5
	internal virtual string GetCircleTextureName()
	{
		return "hitcircle";
	}

	// Token: 0x06003B17 RID: 15127 RVA: 0x00009E06 File Offset: 0x00008006
	protected virtual bool ShouldShowComboNumber()
	{
		return true;
	}

	// Token: 0x06003B18 RID: 15128 RVA: 0x00009E06 File Offset: 0x00008006
	protected virtual bool ShouldShowApproachCircle()
	{
		return true;
	}

	// Token: 0x06003B19 RID: 15129 RVA: 0x0002AAFC File Offset: 0x00028CFC
	internal override void SetEndTime(int int_16)
	{
		throw new Exception();
	}

	// Token: 0x06003B1A RID: 15130 RVA: 0x001889E4 File Offset: 0x00186BE4
	internal override GClass1056 Clone()
	{
		GClass1076 gclass = new GClass1076(this.gclass1095_0, this.gstruct84_0, this.int_0, this.genum165_0.smethod_0(GEnum165.NewCombo), this.genum223_0, this.int_4);
		gclass.gstruct84_1 = this.gstruct84_1;
		gclass.SetComboColour(this.gstruct88_0);
		gclass.SetComboNumber(this.GetComboNumber());
		gclass.method_3(base.method_2());
		gclass.genum225_0 = this.genum225_0;
		gclass.genum225_1 = this.genum225_1;
		gclass.genum224_0 = this.genum224_0;
		gclass.int_12 = this.int_12;
		gclass.int_11 = this.int_11;
		gclass.string_1 = this.string_1;
		return gclass;
	}

	// Token: 0x06003B1B RID: 15131 RVA: 0x00188A98 File Offset: 0x00186C98
	internal override void SetPosition(GStruct84 gstruct84_2, bool bool_9 = false)
	{
		base.SetPosition(gstruct84_2, bool_9);
		foreach (GClass1360 gclass in this.list_1)
		{
			gclass.gstruct84_1 = gstruct84_2;
		}
	}

	// Token: 0x06003B1C RID: 15132 RVA: 0x00188AF4 File Offset: 0x00186CF4
	internal override void SetStartTime(int int_16)
	{
		int int_17 = int_16 - this.int_0;
		this.int_0 = int_16;
		this.int_1 = this.int_0;
		this.gclass1360_0.method_22(int_17);
		this.gclass1360_1.method_22(int_17);
		this.gclass1362_0.method_22(int_17);
		this.gclass1360_2.method_22(int_17);
		this.gclass1360_3.method_22(int_17);
	}

	// Token: 0x06003B1D RID: 15133 RVA: 0x0002AB03 File Offset: 0x00028D03
	internal override void OnSelected()
	{
		this.gclass1360_3.FadeIn(50, (GEnum264)0, 0);
	}

	// Token: 0x06003B1E RID: 15134 RVA: 0x0002AB14 File Offset: 0x00028D14
	internal override void OnDeselected()
	{
		this.gclass1360_3.method_15(50, (GEnum264)0, 0);
	}

	// Token: 0x06003B1F RID: 15135 RVA: 0x00188B5C File Offset: 0x00186D5C
	internal override void ResetJudgementState()
	{
		base.ResetJudgementState();
		GEnum148 genum = this.gclass1095_0.gclass615_0;
		bool flag = (genum & GEnum148.Hidden) > GEnum148.None;
		bool flag2 = this.ShouldShowApproachCircle() && !this.gclass1095_0.method_12() && (!flag || this.gclass1095_0.list_3.Count == 0);
		bool flag3 = GClass1119.smethod_2(genum);
		int num = this.gclass1095_0.IsInfiniteApproach ? this.gclass1095_0.HiddenPreemptTime : this.GetPreemptTime();
		GClass1413 gclass;
		if (!flag3)
		{
			(gclass = new GClass1413(GEnum201.Fade, 1f, 0f, this.int_0 + this.gclass1095_0.int_2, this.int_0 + this.gclass1095_0.int_1, (GEnum264)0)).byte_0 = 148;
		}
		else
		{
			(gclass = new GClass1413(GEnum201.Fade, 1f, 0f, this.int_0 - (int)((double)num * 0.6), this.int_0 - (int)((double)num * 0.3), (GEnum264)0)).byte_0 = 148;
		}
		GClass1413 gclass2 = gclass;
		this.gclass1360_1.list_0.Add(gclass2.Clone());
		this.gclass1362_0.list_0.Add(gclass2.Clone());
		this.gclass1360_2.list_0.Add(gclass2.Clone());
		if (flag2 && flag)
		{
			this.gclass1360_0.list_0.Add(gclass2.Clone());
		}
		this.gclass1360_1.float_2 = 1f;
		this.gclass1362_0.float_2 = 1f;
		this.gclass1360_2.float_2 = 0.8f;
	}

	// Token: 0x06003B20 RID: 15136 RVA: 0x00188CFC File Offset: 0x00186EFC
	internal override void ApplyJudgementAnimation(bool bool_9)
	{
		base.ApplyJudgementAnimation(bool_9);
		int num = (GClass1187.genum113_1 != GEnum113.Edit) ? GClass1519.int_4 : this.int_0;
		if (bool_9 && GClass1187.genum113_1 != GEnum113.Edit && !(this is GClass1077) && GClass1486.gclass1491_39.method_0())
		{
			foreach (GClass1360 gclass in new GClass1360[]
			{
				this.gclass1360_1,
				this.gclass1362_0,
				this.gclass1360_2,
				this.gclass1360_0
			})
			{
				gclass.list_0.Add(new GClass1413(GEnum201.Fade, gclass.float_3, 0f, num, num, (GEnum264)0)
				{
					byte_0 = 148
				});
			}
			return;
		}
		if (!bool_9)
		{
			bool flag = GClass1119.smethod_2(this.gclass1095_0.gclass615_0 & GEnum148.Hidden);
			this.gclass1360_1.list_0.Add(new GClass1413(GEnum201.Fade, (!flag) ? this.gclass1360_1.float_3 : 0f, 0f, num, num + 60, (GEnum264)0)
			{
				byte_0 = 148
			});
			this.gclass1362_0.list_0.Add(new GClass1413(GEnum201.Fade, (!flag) ? this.gclass1362_0.float_3 : 0f, 0f, num, num + 60, (GEnum264)0)
			{
				byte_0 = 148
			});
			this.gclass1360_2.list_0.Add(new GClass1413(GEnum201.Fade, (!flag) ? this.gclass1360_2.float_3 : 0f, 0f, num, num + 60, (GEnum264)0)
			{
				byte_0 = 148
			});
			this.gclass1360_0.list_0.Add(new GClass1413(GEnum201.Fade, (!flag) ? this.gclass1360_0.float_3 : 0f, 0f, num, num + 60, (GEnum264)0)
			{
				byte_0 = 148
			});
			this.gclass1360_1.float_2 = this.GetCircleScale();
			this.gclass1362_0.float_2 = this.GetCircleScale();
			this.gclass1360_2.float_2 = 0.8f;
			return;
		}
		GClass1413 gclass2 = new GClass1413(GEnum201.Scale, 1f, 1.4f, num, num + GClass1095.int_7, (GEnum264)1)
		{
			byte_0 = 148
		};
		this.gclass1360_1.list_0.Add(gclass2);
		this.gclass1360_1.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num, num + GClass1095.int_7, (GEnum264)0)
		{
			byte_0 = 148
		});
		this.gclass1362_0.list_0.Add(gclass2.Clone());
		this.gclass1362_0.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num, num + GClass1095.int_7, (GEnum264)0)
		{
			byte_0 = 148
		});
		this.gclass1360_0.list_0.Add(new GClass1413(GEnum201.Fade, this.gclass1360_0.float_3, 0f, num, num, (GEnum264)0)
		{
			byte_0 = 148
		});
		if (GClass651.smethod_20())
		{
			this.gclass1360_2.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, num, num + 60, (GEnum264)0)
			{
				byte_0 = 148
			});
			return;
		}
		this.gclass1360_2.list_0.Add(new GClass1413(GEnum201.Scale, 0.8f, 1.12f, num, num + GClass1095.int_7, (GEnum264)1)
		{
			byte_0 = 148
		});
		this.gclass1360_2.list_0.Add(new GClass1413(GEnum201.Fade, this.gclass1360_2.float_3, 0f, num, num + GClass1095.int_7, (GEnum264)0)
		{
			byte_0 = 148
		});
	}

	// Token: 0x06003B21 RID: 15137 RVA: 0x0002AB25 File Offset: 0x00028D25
	public override int GetComboNumber()
	{
		return this.int_15;
	}

	// Token: 0x06003B22 RID: 15138 RVA: 0x0018909C File Offset: 0x0018729C
	public override void SetComboNumber(int int_16)
	{
		GClass1367 gclass = this.gclass1360_2 as GClass1367;
		if (gclass != null)
		{
			gclass.SetText((int_16 > 0) ? int_16.ToString() : string.Empty);
		}
		this.int_15 = int_16;
	}

	// Token: 0x06003B23 RID: 15139 RVA: 0x00026CDD File Offset: 0x00024EDD
	public override GStruct84 GetEndPosition()
	{
		return this.gstruct84_0;
	}

	// Token: 0x06003B24 RID: 15140 RVA: 0x00006E54 File Offset: 0x00005054
	public override void SetEndPosition(GStruct84 gstruct84_2)
	{
	}

	// Token: 0x06003B25 RID: 15141 RVA: 0x0002AB2D File Offset: 0x00028D2D
	internal override bool IsActive()
	{
		return GClass1519.int_4 >= this.int_0 - this.GetPreemptTime() && GClass1519.int_4 <= this.int_1 + GClass1095.int_7 + this.gclass1095_0.method_23();
	}

	// Token: 0x06003B26 RID: 15142 RVA: 0x001890D8 File Offset: 0x001872D8
	internal override void SetComboColour(GStruct88 gstruct88_1)
	{
		if (this.gclass1095_0.gclass1405_0 != null && gstruct88_1 != this.gstruct88_0)
		{
			this.gclass1360_1.gstruct88_0 = gstruct88_1;
			this.gclass1360_0.gstruct88_0 = gstruct88_1;
			if (GClass1187.genum113_1 == GEnum113.Edit && !GClass1486.gclass1491_67)
			{
				if (this.gclass1413_0 != null)
				{
					this.gclass1360_1.list_0.Remove(this.gclass1413_0);
				}
				this.gclass1360_1.list_0.Add(this.gclass1413_0 = new GClass1413(gstruct88_1, GStruct88.White, this.int_0 - 5, this.int_1 - 5));
			}
			this.gstruct88_0 = gstruct88_1;
			base.SetComboColour(gstruct88_1);
			this.ApplyComboColourFade();
			return;
		}
	}

	// Token: 0x06003B27 RID: 15143 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override GEnum162 JudgeAtPosition(GStruct84 gstruct84_2)
	{
		return (GEnum162)0;
	}

	// Token: 0x06003B28 RID: 15144 RVA: 0x0002AB67 File Offset: 0x00028D67
	protected virtual float GetCircleScale()
	{
		return 1f;
	}

	// Token: 0x04002BBD RID: 11197
	private int int_15;

	// Token: 0x04002BBE RID: 11198
	internal GClass1360 gclass1360_0;

	// Token: 0x04002BBF RID: 11199
	internal GClass1360 gclass1360_1;

	// Token: 0x04002BC0 RID: 11200
	internal GClass1362 gclass1362_0;

	// Token: 0x04002BC1 RID: 11201
	internal GClass1360 gclass1360_2;

	// Token: 0x04002BC2 RID: 11202
	internal GClass1360 gclass1360_3;

	// Token: 0x04002BC3 RID: 11203
	private GClass1413 gclass1413_0;
}
