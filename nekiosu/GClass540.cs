using System;

// Token: 0x02000769 RID: 1897
public sealed class GClass540 : GClass539
{
	// Token: 0x060037AB RID: 14251 RVA: 0x001726BC File Offset: 0x001708BC
	internal GClass540() : base(GClass1311.smethod_0(GEnum116.Options_TabSkin_CustonKey), false)
	{
		GClass651.smethod_24();
		this.gclass1405_0.bool_15 = true;
		GClass1345 gclass = new GClass1345(new EventHandler(this.method_17), false, true);
		this.gclass1405_0.method_13<GClass1360>(gclass.list_0);
		int num = 225 + (int)GClass1187.gclass1433_0.method_4();
		int num2 = 80;
		int num3 = 35;
		this.gclass1376_0 = new GClass1376(this.gclass1405_0, string.Empty, new GStruct84((float)(num + 10), 80f), 75f, 1f);
		int i = 1;
		while (i <= 18)
		{
			this.gclass1376_0.method_9(this.method_16(i, i >= 10), i);
			this.method_15(ref i);
		}
		this.gclass1376_0.method_0(new EventHandler(this.method_18));
		this.gclass1352_0 = new GClass1352(GClass1311.smethod_0(GEnum116.Options_TabSkin_SplitLayout), new GStruct84((float)(num + 105), (float)num2), 0.8f, false);
		this.gclass1352_0.method_8(new GDelegate127(this.method_19));
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_0.list_0);
		this.gclass1376_1 = new GClass1376(this.gclass1405_0, string.Empty, new GStruct84((float)(num - 65), 300f), 150f, 0.8f, false, false);
		this.gclass1376_1.method_9(GClass1311.smethod_0(GEnum116.Options_ManiaSpecial_Normal), 0);
		this.gclass1376_1.method_9(GClass1311.smethod_0(GEnum116.Options_ManiaSpecial_Left), 1);
		this.gclass1376_1.method_9(GClass1311.smethod_0(GEnum116.Options_ManiaSpecial_Right), 2);
		this.gclass1376_1.method_0(delegate(object sender, EventArgs e)
		{
			int num4 = (int)sender;
			if (num4 != 1)
			{
				if (num4 != 2)
				{
					this.gclass1005_0.gclass647_0.SpecialStyle = GEnum158.None;
				}
				else
				{
					this.gclass1005_0.gclass647_0.SpecialStyle = GEnum158.Right;
				}
			}
			else
			{
				this.gclass1005_0.gclass647_0.SpecialStyle = GEnum158.Left;
			}
			GClass651.smethod_15();
			this.method_11(false);
		});
		this.gclass1352_3 = new GClass1352(GClass1311.smethod_0(GEnum116.Options_TabSkin_BindAlternateSpecialKeys), new GStruct84((float)(num + 105), 300f), 0.8f, false);
		this.gclass1352_3.method_8(delegate(object object_0, bool bool_5)
		{
			this.method_11(false);
		});
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_3.list_0);
		num2 = 300 + num3;
		this.gclass1352_1 = new GClass1352(GClass1311.smethod_0(GEnum116.Options_TabSkin_UpsiedDown), new GStruct84((float)num, (float)num2), 0.8f, false);
		this.gclass1352_1.method_8(new GDelegate127(this.method_20));
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_1.list_0);
		num2 += num3;
		this.gclass1352_2 = new GClass1352(GClass1311.smethod_0(GEnum116.Options_TabSkin_ShowJudgement), new GStruct84((float)num, (float)num2), 0.8f, false);
		this.gclass1352_2.method_8(new GDelegate127(this.method_21));
		this.gclass1405_0.method_13<GClass1360>(this.gclass1352_2.list_0);
		this.gclass1376_0.method_17(this.int_0, false);
	}

	// Token: 0x060037AC RID: 14252 RVA: 0x00028D4D File Offset: 0x00026F4D
	protected override void Dispose(bool bool_5)
	{
		this.method_13();
		GClass1376 gclass = this.gclass1376_0;
		if (gclass != null)
		{
			gclass.method_16();
		}
		GClass1376 gclass2 = this.gclass1376_1;
		if (gclass2 != null)
		{
			gclass2.method_16();
		}
		base.Dispose(bool_5);
	}

	// Token: 0x060037AD RID: 14253 RVA: 0x001729C0 File Offset: 0x00170BC0
	internal void method_11(bool bool_5)
	{
		this.int_1 = 0;
		this.gclass1405_0.list_2.FindAll(new Predicate<GClass1357>(this.method_22)).ForEach(delegate(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_15(50, (GEnum264)0, 0);
			gclass1357_0.bool_0 = false;
			this.gclass1405_0.Remove(gclass1357_0);
		});
		this.method_13();
		GClass647 gclass = GClass651.smethod_16(this.int_0, GEnum148.None);
		this.gclass1352_0.method_1(this.int_0 > 1 && gclass.SplitStagesFromSkin == null);
		if (!bool_5)
		{
			gclass.method_14(this.gclass1352_0.method_3());
		}
		this.gclass1352_0.method_6(gclass.method_13());
		this.gclass1376_0.gclass1367_0.SetText(this.method_16(this.int_0, gclass.method_13()));
		this.gclass1005_0 = new GClass1005(gclass, true, 0f, 480f, float.NaN, 1f, 0, 0);
		this.gclass1005_0.method_15(this.gclass1005_0.method_5().method_2());
		this.gclass1376_1.method_4(this.gclass1005_0.method_40());
		GEnum158 genum = this.gclass1005_0.method_8();
		if (genum != GEnum158.Left)
		{
			if (genum != GEnum158.Right)
			{
				this.gclass1376_1.method_17(0, true);
			}
			else
			{
				this.gclass1376_1.method_17(2, true);
			}
		}
		else
		{
			this.gclass1376_1.method_17(1, true);
		}
		this.gclass1352_3.method_1(this.gclass1005_0.method_8() > GEnum158.None);
		if (this.gclass1005_0.method_8() == GEnum158.None)
		{
			this.gclass1352_3.method_6(false);
		}
		this.gclass1352_2.method_6(gclass.JudgementLine);
		this.gclass1352_1.method_6(gclass.UpsideDown);
		float num = 40f;
		float num2 = gclass.method_13() ? 1f : 0f;
		float num3 = ((float)this.int_0 + num2) * num;
		float num4 = Math.Min(1f, (float)GClass1187.gclass1433_0.method_0() / num3);
		num3 *= num4;
		num *= num4;
		float num5 = ((float)GClass1187.gclass1433_0.method_0() - num3) / 2f;
		this.gclass1360_1 = new GClass1360(GClass1422.smethod_0(new string[]
		{
			"arrow-generic",
			"play-warningarrow"
		}, (GEnum199)1), (GEnum196)6, GEnum275.CentreLeft, (GEnum263)0, new GStruct84(0f, 100f), 0.92f, true, GClass1187.bool_20 ? GStruct88.SkyBlue : GStruct88.White, null);
		this.gclass1360_1.object_0 = this;
		this.gclass1360_1.float_1 = 1.5707964f;
		this.gclass1405_0.method_11(this.gclass1360_1);
		this.gclass1367_0 = new GClass1367[this.int_0];
		int num6 = 0;
		for (int i = 0; i < this.int_0; i++)
		{
			bool flag = false;
			if (this.gclass1352_3.method_3())
			{
				flag = true;
				foreach (GClass1005 gclass2 in this.gclass1005_0)
				{
					if (i == gclass2.list_0[gclass2.method_43()])
					{
						flag = false;
					}
				}
			}
			if (!flag)
			{
				GClass1360 gclass3 = new GClass1360(GClass1422.smethod_1("mania-key1D", (GEnum199)1, null), (GEnum196)6, GEnum275.TopLeft, (GEnum263)0, new GStruct84(num5, 192f), 0.92f, true, this.gclass1005_0.list_0[i].method_8(), null);
				gclass3.gstruct84_2 = 1.3f * new GStruct84(num4, 1f);
				gclass3.object_0 = this;
				this.gclass1405_0.method_11(gclass3);
				this.gclass1367_0[i] = new GClass1367(this.method_14(i), (float)Math.Max(1, (int)Math.Round((double)(14f * num4))), new GStruct84(num5 + num / 2f, 232f), 0.93f, true, GStruct88.White);
				this.gclass1367_0[i].method_63(true);
				this.gclass1367_0[i].genum275_0 = GEnum275.Centre;
				this.gclass1367_0[i].object_0 = this;
				this.gclass1367_0[i].int_0 = num6;
				this.gclass1405_0.method_11(this.gclass1367_0[i]);
				if (num6++ == 0)
				{
					this.int_1 = i;
					this.gclass1360_1.gstruct84_1.X = num5 + num / 2f;
				}
			}
			num5 += num + num * ((i == this.gclass1005_0.method_44() - 1) ? num2 : 0f);
		}
	}

	// Token: 0x060037AE RID: 14254 RVA: 0x00172E60 File Offset: 0x00171060
	private void method_12(GEnum104 genum104_0)
	{
		GClass1003 gclass = this.gclass1005_0.method_5();
		if (gclass.method_0() < 0)
		{
			gclass.method_5(0, null);
			gclass.method_1(0);
			this.gclass1005_0.method_15(gclass.method_2());
		}
		GEnum154 genum154_ = this.gclass1352_3.method_3() ? ((GEnum154)1) : ((GEnum154)0);
		gclass.method_2()[this.gclass1367_0[this.int_1].int_0, genum154_] = genum104_0;
		this.gclass1005_0.method_14();
		for (int i = 0; i < this.int_0; i++)
		{
			if (this.gclass1367_0[i] != null)
			{
				this.gclass1367_0[i].SetText(this.method_14(i));
			}
		}
		int num;
		do
		{
			num = this.int_1 + 1;
			this.int_1 = num;
		}
		while (num < this.int_0 && this.gclass1367_0[this.int_1] == null);
		if (this.int_1 >= this.int_0)
		{
			if (this.method_15(ref this.int_0) > 18)
			{
				this.int_0 = 1;
			}
			this.gclass1376_0.method_17(this.int_0, false);
			return;
		}
		this.gclass1360_1.method_19(this.gclass1367_0[this.int_1].gstruct84_1.X, 300, (GEnum264)1);
	}

	// Token: 0x060037AF RID: 14255 RVA: 0x00028D7E File Offset: 0x00026F7E
	internal override bool OnKeyDown(GEnum104 genum104_0)
	{
		if (genum104_0 == GEnum104.Escape)
		{
			this.Close(false);
		}
		else
		{
			this.method_12(genum104_0);
		}
		return true;
	}

	// Token: 0x060037B0 RID: 14256 RVA: 0x00028D96 File Offset: 0x00026F96
	private void method_13()
	{
		if (this.gclass1005_0 != null)
		{
			this.gclass1005_0.Dispose();
			this.gclass1005_0 = null;
		}
	}

	// Token: 0x060037B1 RID: 14257 RVA: 0x00172FA0 File Offset: 0x001711A0
	private string method_14(int int_2)
	{
		return GClass1338.smethod_10(this.gclass1352_3.method_3() ? this.gclass1005_0.list_0[int_2].method_17() : this.gclass1005_0.list_0[int_2].method_15());
	}

	// Token: 0x060037B2 RID: 14258 RVA: 0x00028DB2 File Offset: 0x00026FB2
	private int method_15(ref int int_2)
	{
		int_2++;
		if (int_2 > 10 && int_2 % 2 != 0)
		{
			int_2++;
		}
		return int_2;
	}

	// Token: 0x060037B3 RID: 14259 RVA: 0x00172FF0 File Offset: 0x001711F0
	private string method_16(int int_2, bool bool_5)
	{
		if (bool_5 && int_2 % 2 == 0)
		{
			return (int_2 / 2).ToString() + "K Co-op";
		}
		return int_2.ToString() + "K";
	}

	// Token: 0x060037B4 RID: 14260 RVA: 0x00028DCE File Offset: 0x00026FCE
	private void method_17(object sender, EventArgs e)
	{
		this.Close(false);
	}

	// Token: 0x060037B5 RID: 14261 RVA: 0x00028DD7 File Offset: 0x00026FD7
	private void method_18(object sender, EventArgs e)
	{
		this.int_0 = (int)sender;
		this.gclass1352_3.method_6(false);
		this.method_11(true);
	}

	// Token: 0x060037B6 RID: 14262 RVA: 0x00028DF8 File Offset: 0x00026FF8
	private void method_19(object object_0, bool bool_5)
	{
		this.method_11(false);
	}

	// Token: 0x060037B7 RID: 14263 RVA: 0x00028E01 File Offset: 0x00027001
	private void method_20(object object_0, bool bool_5)
	{
		this.gclass1005_0.gclass647_0.UpsideDown = bool_5;
		GClass651.smethod_15();
	}

	// Token: 0x060037B8 RID: 14264 RVA: 0x00028E19 File Offset: 0x00027019
	private void method_21(object object_0, bool bool_5)
	{
		this.gclass1005_0.gclass647_0.JudgementLine = bool_5;
		GClass651.smethod_15();
	}

	// Token: 0x060037B9 RID: 14265 RVA: 0x00028E31 File Offset: 0x00027031
	private bool method_22(GClass1357 gclass1357_0)
	{
		return gclass1357_0.object_0 == this;
	}

	// Token: 0x04002941 RID: 10561
	private int int_0 = 4;

	// Token: 0x04002942 RID: 10562
	private int int_1;

	// Token: 0x04002943 RID: 10563
	private GClass1367[] gclass1367_0;

	// Token: 0x04002944 RID: 10564
	private GClass1360 gclass1360_1;

	// Token: 0x04002945 RID: 10565
	private GClass1376 gclass1376_0;

	// Token: 0x04002946 RID: 10566
	private GClass1352 gclass1352_0;

	// Token: 0x04002947 RID: 10567
	private GClass1352 gclass1352_1;

	// Token: 0x04002948 RID: 10568
	private GClass1352 gclass1352_2;

	// Token: 0x04002949 RID: 10569
	private GClass1376 gclass1376_1;

	// Token: 0x0400294A RID: 10570
	private GClass1352 gclass1352_3;

	// Token: 0x0400294B RID: 10571
	private GClass1005 gclass1005_0;
}
