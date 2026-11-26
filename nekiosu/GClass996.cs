using System;

// Token: 0x02000757 RID: 1879
public sealed class GClass996
{
	// Token: 0x06003724 RID: 14116 RVA: 0x0016FCC0 File Offset: 0x0016DEC0
	internal GClass996(GClass1005 gclass1005_1, int int_1, float float_3)
	{
		this.method_1(gclass1005_1);
		this.int_0 = int_1;
		this.float_2 = float_3;
		float num = (int_1 > 0) ? (gclass1005_1.gclass647_0.ColumnSpacing[int_1 - 1] * float_3) : 0f;
		this.method_3(gclass1005_1.method_27() + gclass1005_1.float_0 + num);
		this.method_5(gclass1005_1.gclass647_0.ColumnWidth[int_1] * float_3);
		gclass1005_1.float_0 += this.method_4() + num;
		if (!gclass1005_1.method_10())
		{
			float num2 = this.method_0().method_23() - Math.Abs(this.method_0().method_32() - this.method_0().method_35());
			if (gclass1005_1.gclass647_0.ColumnLineWidth[int_1] > 0f)
			{
				this.method_12(new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, gclass1005_1.method_50(GEnum275.BottomLeft), (GEnum263)1, new GStruct84(0f, gclass1005_1.method_35()), 0.61f, true, gclass1005_1.gclass647_0.method_15("ColumnLine"), null)
				{
					gstruct84_2 = new GStruct84(0.74f * gclass1005_1.gclass647_0.ColumnLineWidth[int_1], num2 * 1.6f)
				}, gclass1005_1.gclass1405_0);
			}
			this.method_12(new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, GEnum275.TopLeft, (GEnum263)1, new GStruct84(0f, gclass1005_1.method_25()), 0.6f, true, gclass1005_1.gclass647_0.method_15(string.Format("{0}", int_1 + 1)), null)
			{
				gstruct84_2 = new GStruct84(this.method_4(), gclass1005_1.method_23()),
				float_2 = 1.6f
			}, gclass1005_1.gclass1405_0);
			if ((gclass1005_1.gclass647_0.ColumnLineWidth[int_1 + 1] > 0f && GClass651.gclass646_0.Version >= 2.4) || int_1 == gclass1005_1.gclass647_0.Columns - 1)
			{
				this.method_12(new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, gclass1005_1.method_50(GEnum275.BottomLeft), (GEnum263)1, new GStruct84(this.method_4() - ((int_1 == gclass1005_1.gclass647_0.Columns - 1) ? 0.1f : 0f), gclass1005_1.method_35()), 0.61f, true, gclass1005_1.gclass647_0.method_15("ColumnLine"), null)
				{
					gstruct84_2 = new GStruct84(0.74f * gclass1005_1.gclass647_0.ColumnLineWidth[int_1 + 1], num2 * 1.6f)
				}, gclass1005_1.gclass1405_0);
			}
			GClass1405 gclass1405_ = gclass1005_1.gclass647_0.KeysUnderNotes ? gclass1005_1.gclass1405_0 : gclass1005_1.gclass1405_2;
			GClass1380 gclass = gclass1005_1.gclass647_0.method_16(string.Format("KeyImage{0}", int_1), this.method_10(), gclass1005_1.method_7());
			GClass1360 gclass2 = new GClass1360(gclass, (GEnum196)6, gclass1005_1.method_50(GEnum275.BottomCentre), (GEnum263)1, new GStruct84(this.method_4() / 2f, gclass1005_1.method_32()), 0.92f, true, GStruct88.White, null);
			gclass2.gstruct84_2 = new GStruct84(this.method_4() * 1.6f / (float)gclass.method_2(), gclass1005_1.method_36());
			gclass2.method_42(gclass1005_1.gclass647_0.method_18("Key", int_1, string.Empty, true));
			this.gclass1360_0 = gclass2;
			this.method_12(this.gclass1360_0, gclass1405_);
			gclass = gclass1005_1.gclass647_0.method_16(string.Format("KeyImage{0}D", int_1), this.method_10() + "D", gclass1005_1.method_7());
			GClass1360 gclass3 = new GClass1360(gclass, (GEnum196)6, gclass1005_1.method_50(GEnum275.BottomCentre), (GEnum263)1, new GStruct84(this.method_4() / 2f, gclass1005_1.method_32()), 0.925f, true, GStruct88.White, null);
			gclass3.gstruct84_2 = new GStruct84(this.method_4() * 1.6f / (float)gclass.method_2(), gclass1005_1.method_36());
			gclass3.method_42(this.gclass1360_0.method_41());
			gclass3.float_3 = 0f;
			this.gclass1360_1 = gclass3;
			this.method_12(this.gclass1360_1, gclass1405_);
			this.gclass1362_0 = new GClass1362(gclass1005_1.gclass647_0.method_17("StageLight", "mania-stage-light", gclass1005_1.method_7()), (GEnum196)6, gclass1005_1.method_50(GEnum275.BottomLeft), (GEnum263)1, new GStruct84(0f, gclass1005_1.method_46((float)this.method_0().gclass647_0.LightPosition)), 0.72f, true, gclass1005_1.gclass647_0.method_15(string.Format("Light{0}", int_1 + 1)));
			this.gclass1362_0.float_3 = 0f;
			this.gclass1362_0.method_52((double)(1000f / (float)gclass1005_1.gclass647_0.LightFramePerSecond));
			this.gclass1362_0.bool_18 = false;
			this.gclass1362_0.genum204_0 = GEnum204.LoopForever;
			this.gclass1362_0.gstruct84_2 = new GStruct84(this.method_4() * 1.6f / (float)this.gclass1362_0.int_7, gclass1005_1.method_36());
			this.method_12(this.gclass1362_0, gclass1005_1.gclass1405_0);
			GClass1367 gclass4 = new GClass1367(string.Empty, this.method_4() / 2f, new GStruct84(this.method_4() / 2f, gclass1005_1.method_46(480f - (float)this.gclass1360_0.int_2 / 1.6f / 2f)), 0.93f, true, gclass1005_1.gclass647_0.method_15("KeyWarning"));
			gclass4.method_53(true);
			gclass4.genum275_0 = GEnum275.Centre;
			gclass4.float_2 = gclass1005_1.method_36();
			this.gclass1367_0 = gclass4;
			this.method_12(this.gclass1367_0, gclass1005_1.gclass1405_2);
			this.gclass1380_0 = gclass1005_1.gclass647_0.method_17("LightingN", "lightingN", gclass1005_1.method_7());
			GClass1380[] array = gclass1005_1.gclass647_0.method_17("LightingL", "lightingL", gclass1005_1.method_7());
			if (array == null || array.Length == 0)
			{
				array = new GClass1380[this.gclass1380_0.Length];
				this.gclass1380_0.CopyTo(array, 0);
			}
			this.gclass1362_1 = new GClass1362(array, (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(this.method_4() / 2f, gclass1005_1.method_35()), 0.98f, true, GStruct88.White);
			this.gclass1362_1.float_2 = this.method_0().gclass647_0.method_22(int_1) * float_3;
			this.gclass1362_1.float_3 = 0f;
			this.gclass1362_1.bool_7 = true;
			if (array != null)
			{
				this.gclass1362_1.method_52(Math.Max((double)(170f / (float)array.Length), 16.666666666666668));
			}
			this.method_12(this.gclass1362_1, gclass1005_1.gclass1405_2);
		}
	}

	// Token: 0x06003725 RID: 14117 RVA: 0x0002879F File Offset: 0x0002699F
	internal GClass1005 method_0()
	{
		return this.gclass1005_0;
	}

	// Token: 0x06003726 RID: 14118 RVA: 0x000287A7 File Offset: 0x000269A7
	private void method_1(GClass1005 gclass1005_1)
	{
		this.gclass1005_0 = gclass1005_1;
	}

	// Token: 0x06003727 RID: 14119 RVA: 0x000287B0 File Offset: 0x000269B0
	internal float method_2()
	{
		return this.float_0;
	}

	// Token: 0x06003728 RID: 14120 RVA: 0x000287B8 File Offset: 0x000269B8
	private void method_3(float float_3)
	{
		this.float_0 = float_3;
	}

	// Token: 0x06003729 RID: 14121 RVA: 0x000287C1 File Offset: 0x000269C1
	internal float method_4()
	{
		return this.float_1;
	}

	// Token: 0x0600372A RID: 14122 RVA: 0x000287C9 File Offset: 0x000269C9
	private void method_5(float float_3)
	{
		this.float_1 = float_3;
	}

	// Token: 0x0600372B RID: 14123 RVA: 0x00170378 File Offset: 0x0016E578
	internal int method_6()
	{
		return (int)(((this.int_0 >= this.method_0().gclass647_0.Columns) ? ((float)this.int_0 - 0.5f) : (0.5f + (float)this.int_0)) * (512f / (float)this.method_0().gclass647_0.Columns));
	}

	// Token: 0x0600372C RID: 14124 RVA: 0x001703D4 File Offset: 0x0016E5D4
	internal GEnum153 method_7()
	{
		int num = this.int_0 - this.method_0().method_0();
		bool flag = this.method_0().method_8() != GEnum158.None && this.method_0().method_40();
		GEnum158 genum = this.method_0().method_8();
		int num2 = this.method_0().method_43();
		if (flag && genum == GEnum158.Right)
		{
			num2 = this.method_0().method_44() - 1;
		}
		else if (flag)
		{
			num2 = 0;
		}
		if (num == num2)
		{
			return (GEnum153)2;
		}
		if (flag)
		{
			if ((num % 2 == 1 && genum == GEnum158.Right) || (num % 2 == 0 && genum == GEnum158.Left))
			{
				return (GEnum153)1;
			}
		}
		else
		{
			int num3 = (int)Math.Floor((double)((float)this.method_0().method_44() / 2f));
			if ((this.method_0().method_44() % 2 == 1 && (num < num3 || num > num3) && num % 2 == 1) || (this.method_0().method_44() % 2 == 0 && ((num < num3 && num % 2 == 1) || (num >= num3 && num % 2 == 0))))
			{
				return (GEnum153)1;
			}
		}
		return (GEnum153)0;
	}

	// Token: 0x0600372D RID: 14125 RVA: 0x001704C4 File Offset: 0x0016E6C4
	internal GStruct88 method_8()
	{
		GEnum153 genum = this.method_7();
		GStruct88 white;
		if (genum != (GEnum153)1)
		{
			if (genum != (GEnum153)2)
			{
				white = GStruct88.White;
			}
			else
			{
				white = GClass996.gstruct88_1;
			}
		}
		else
		{
			white = GClass996.gstruct88_0;
		}
		return white;
	}

	// Token: 0x0600372E RID: 14126 RVA: 0x001704F8 File Offset: 0x0016E6F8
	internal string method_9()
	{
		GEnum153 genum = this.method_7();
		string result;
		if (genum != (GEnum153)1)
		{
			if (genum != (GEnum153)2)
			{
				result = "1";
			}
			else
			{
				result = "S";
			}
		}
		else
		{
			result = "2";
		}
		return result;
	}

	// Token: 0x0600372F RID: 14127 RVA: 0x000287D2 File Offset: 0x000269D2
	internal string method_10()
	{
		return "mania-key" + this.method_9();
	}

	// Token: 0x06003730 RID: 14128 RVA: 0x000287E4 File Offset: 0x000269E4
	internal string method_11()
	{
		return "mania-note" + this.method_9();
	}

	// Token: 0x06003731 RID: 14129 RVA: 0x000287F6 File Offset: 0x000269F6
	public static implicit operator int(GClass996 gclass996_0)
	{
		return gclass996_0.int_0;
	}

	// Token: 0x06003732 RID: 14130 RVA: 0x000287FE File Offset: 0x000269FE
	private void method_12(GClass1360 gclass1360_2, GClass1405 gclass1405_0)
	{
		gclass1405_0.method_11(gclass1360_2);
		gclass1360_2.gstruct84_1.X = this.method_2() + gclass1360_2.gstruct84_1.X;
	}

	// Token: 0x06003733 RID: 14131 RVA: 0x0017052C File Offset: 0x0016E72C
	internal void method_13()
	{
		if (!this.method_0().method_10())
		{
			this.gclass1367_0.SetText(GClass1338.smethod_10(this.method_15()) + ((this.method_17() != GEnum104.None) ? ("\n" + GClass1338.smethod_10(this.method_17())) : string.Empty));
			this.gclass1367_0.list_0.Clear();
			this.gclass1367_0.float_3 = 1f;
			if (!this.method_0().method_6())
			{
				this.gclass1367_0.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1187.int_2 + 500, GClass1187.int_2 + 3500, (GEnum264)0));
			}
		}
	}

	// Token: 0x06003734 RID: 14132 RVA: 0x001705EC File Offset: 0x0016E7EC
	internal void method_14()
	{
		GClass1362 gclass = new GClass1362(this.gclass1380_0, (GEnum196)6, GEnum275.Centre, (GEnum263)2, new GStruct84(this.method_4() / 2f, this.method_0().method_35()), 0.98f, false, GStruct88.White);
		gclass.float_2 = this.method_0().gclass647_0.method_21(this.int_0) * this.float_2;
		gclass.bool_7 = true;
		gclass.genum204_0 = GEnum204.LoopOnce;
		if (this.gclass1380_0 != null)
		{
			gclass.method_52(Math.Max((double)(170f / (float)this.gclass1380_0.Length), 16.666666666666668));
		}
		gclass.method_14(80);
		gclass.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4 + 80, GClass1519.int_4 + 200, (GEnum264)0));
		this.method_12(gclass, this.method_0().gclass1405_2);
	}

	// Token: 0x06003735 RID: 14133 RVA: 0x00028824 File Offset: 0x00026A24
	internal GEnum104 method_15()
	{
		return this.genum104_0;
	}

	// Token: 0x06003736 RID: 14134 RVA: 0x0002882C File Offset: 0x00026A2C
	internal void method_16(GEnum104 genum104_2)
	{
		this.genum104_0 = genum104_2;
		this.method_13();
	}

	// Token: 0x06003737 RID: 14135 RVA: 0x0002883B File Offset: 0x00026A3B
	internal GEnum104 method_17()
	{
		return this.genum104_1;
	}

	// Token: 0x06003738 RID: 14136 RVA: 0x00028843 File Offset: 0x00026A43
	internal void method_18(GEnum104 genum104_2)
	{
		this.genum104_1 = genum104_2;
		this.method_13();
	}

	// Token: 0x06003739 RID: 14137 RVA: 0x00028852 File Offset: 0x00026A52
	internal int method_19()
	{
		return (int)Math.Pow(2.0, (double)this.int_0);
	}

	// Token: 0x0600373A RID: 14138 RVA: 0x0002886A File Offset: 0x00026A6A
	internal bool method_20()
	{
		return this.bool_0;
	}

	// Token: 0x0600373B RID: 14139 RVA: 0x001706D8 File Offset: 0x0016E8D8
	internal void method_21(bool bool_4)
	{
		if (this.bool_0 != bool_4)
		{
			this.bool_0 = bool_4;
			if (this.method_20())
			{
				this.gclass1362_1.method_58();
				this.gclass1362_1.FadeIn(80, (GEnum264)0, 0);
				return;
			}
			this.gclass1362_1.method_15(120, (GEnum264)0, 0);
		}
	}

	// Token: 0x0600373C RID: 14140 RVA: 0x00028872 File Offset: 0x00026A72
	internal bool method_22()
	{
		return this.bool_3;
	}

	// Token: 0x0600373D RID: 14141 RVA: 0x00170728 File Offset: 0x0016E928
	internal void method_23(bool bool_4)
	{
		this.bool_2 = this.bool_3;
		if (this.bool_3 == bool_4)
		{
			return;
		}
		this.bool_3 = bool_4;
		if (!this.method_0().method_10())
		{
			if (this.bool_3)
			{
				this.gclass1360_1.FadeIn(0, (GEnum264)0, 0);
				this.gclass1360_0.method_15(0, (GEnum264)0, 0);
				this.gclass1362_0.method_58();
				this.gclass1362_0.bool_18 = true;
				this.gclass1362_0.SetTexture(this.gclass1362_0.method_53()[0]);
				this.gclass1362_0.list_0.Clear();
				this.gclass1362_0.float_3 = 1f;
				this.gclass1362_0.gstruct84_2.Y = (this.method_0().method_31() ? (0f - this.method_0().method_36()) : this.method_0().method_36());
				return;
			}
			this.gclass1360_1.list_0.Clear();
			this.gclass1360_1.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4 + 80, GClass1519.int_4 + 80, (GEnum264)0));
			this.gclass1360_0.list_0.Clear();
			this.gclass1360_0.list_0.Add(new GClass1413(GEnum201.Fade, 0f, 1f, GClass1519.int_4 + 80, GClass1519.int_4 + 80, (GEnum264)0));
			int num = (int)(400.0 * (100.0 / GClass1519.smethod_77()));
			this.gclass1362_0.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4, GClass1519.int_4 + num, (GEnum264)0));
			this.gclass1362_0.list_0.Add(new GClass1413(GEnum201.VectorScale, new GStruct84(this.gclass1362_0.gstruct84_2.X, this.method_0().method_31() ? (0f - this.method_0().method_36()) : this.method_0().method_36()), new GStruct84(this.gclass1362_0.gstruct84_2.X, 0f), GClass1519.int_4, GClass1519.int_4 + num, (GEnum264)0));
		}
	}

	// Token: 0x0600373E RID: 14142 RVA: 0x00170960 File Offset: 0x0016EB60
	internal void method_24()
	{
		bool flag = false;
		if (!this.bool_1)
		{
			flag = ((this.method_15() <= (GEnum104)300) ? GClass1595.smethod_9(this.method_15()) : GClass1594.list_0.Contains(this.method_15()));
			if (this.method_0().method_43() == this)
			{
				flag = ((this.method_17() <= (GEnum104)300) ? (flag | GClass1595.smethod_9(this.method_17())) : (flag | GClass1594.list_0.Contains(this.method_17())));
			}
		}
		if (GClass1328.smethod_5() && GClass1328.smethod_6().Count > 0)
		{
			for (int i = 0; i < GClass1328.smethod_6().Count; i++)
			{
				GStruct84 gstruct = GClass1328.smethod_6()[i];
				if (gstruct.X > this.method_2() && gstruct.X < this.method_2() + this.method_4() && gstruct.Y > this.method_0().method_25() && gstruct.Y < this.method_0().method_30())
				{
					this.bool_1 = true;
					flag = true;
				}
				else
				{
					this.bool_1 = false;
				}
			}
		}
		else
		{
			this.bool_1 = false;
		}
		this.method_23(flag);
	}

	// Token: 0x04002902 RID: 10498
	private static readonly GStruct88 gstruct88_0 = new GStruct88(250, 170, 212);

	// Token: 0x04002903 RID: 10499
	private static readonly GStruct88 gstruct88_1 = new GStruct88(247, 236, 0);

	// Token: 0x04002904 RID: 10500
	private GClass1005 gclass1005_0;

	// Token: 0x04002905 RID: 10501
	private GClass1360 gclass1360_0;

	// Token: 0x04002906 RID: 10502
	private GClass1360 gclass1360_1;

	// Token: 0x04002907 RID: 10503
	private GClass1367 gclass1367_0;

	// Token: 0x04002908 RID: 10504
	private GClass1362 gclass1362_0;

	// Token: 0x04002909 RID: 10505
	private GClass1380[] gclass1380_0;

	// Token: 0x0400290A RID: 10506
	private GClass1362 gclass1362_1;

	// Token: 0x0400290B RID: 10507
	private int int_0;

	// Token: 0x0400290C RID: 10508
	private float float_0;

	// Token: 0x0400290D RID: 10509
	private float float_1;

	// Token: 0x0400290E RID: 10510
	private float float_2;

	// Token: 0x0400290F RID: 10511
	private GEnum104 genum104_0;

	// Token: 0x04002910 RID: 10512
	private GEnum104 genum104_1;

	// Token: 0x04002911 RID: 10513
	private bool bool_0;

	// Token: 0x04002912 RID: 10514
	private bool bool_1;

	// Token: 0x04002913 RID: 10515
	internal bool bool_2;

	// Token: 0x04002914 RID: 10516
	private bool bool_3;
}
