using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

// Token: 0x0200076A RID: 1898
public sealed class GClass1005 : IDisposable, IEnumerable, IEnumerable<GClass1005>
{
	// Token: 0x060037BD RID: 14269 RVA: 0x0017308C File Offset: 0x0017128C
	internal GClass1005(GClass647 gclass647_1, bool bool_3 = false, float float_5 = 0f, float float_6 = 480f, float float_7 = float.NaN, float float_8 = 1f, int int_2 = 0, int int_3 = 0)
	{
		this.method_11(bool_3);
		this.method_24(float_6);
		this.gclass647_0 = gclass647_1;
		this.int_1 = int_2;
		this.method_1(int_3);
		if (!bool_3)
		{
			this.gclass1405_0 = new GClass1405(true);
			this.gclass1405_1 = new GClass1405(true);
			this.gclass1405_2 = new GClass1405(true);
			this.gclass1405_3 = new GClass1405(true);
			this.gclass1360_1 = new GClass1360(this.gclass647_0.method_16("StageHint", "mania-stage-hint", this.method_7()), (GEnum196)6, GEnum275.CentreLeft, (GEnum263)1, new GStruct84(0f, this.method_35()), 0.62f, true, GStruct88.White, null);
			this.gclass1360_1.float_3 = 0.9f;
			this.gclass1360_1.gstruct84_2 = new GStruct84(0f, 0.9f);
			this.gclass1360_1.float_2 = 1.6026f;
			this.gclass1360_1.method_42(this.method_31());
			this.gclass1405_0.method_11(this.gclass1360_1);
			GClass1360 gclass = new GClass1360(this.gclass647_0.method_16("StageLeft", "mania-stage-left", this.method_7()), (GEnum196)6, GEnum275.TopRight, (GEnum263)1, new GStruct84(0.05f, this.method_25()), 0.8f, true, GStruct88.White, null);
			gclass.gstruct84_2 = new GStruct84(this.method_36(), this.method_23() / (float)gclass.int_6 * 1.6f);
			this.gclass1405_1.method_11(gclass);
			this.gclass1360_0 = new GClass1360(this.gclass647_0.method_16("StageRight", "mania-stage-right", this.method_7()), (GEnum196)6, GEnum275.TopLeft, (GEnum263)1, new GStruct84(0.05f, this.method_25()), 0.8f, true, GStruct88.White, null);
			this.gclass1360_0.gstruct84_2 = new GStruct84(this.method_36(), this.method_23() / (float)this.gclass1360_0.int_6 * 1.6f);
			this.gclass1405_1.method_11(this.gclass1360_0);
			GClass1380[] array = this.gclass647_0.method_17("StageBottom", "mania-stage-bottom", this.method_7());
			if (array != null && array.Length != 0)
			{
				this.gclass1362_0 = new GClass1362(array, (GEnum196)6, this.method_50(GEnum275.BottomCentre), (GEnum263)1, new GStruct84(0f, this.method_32()), 0.94f, true, GStruct88.White);
				this.gclass1362_0.method_52(16.66666603088379);
				this.gclass1362_0.float_2 = 1.6f;
				this.gclass1405_2.method_11(this.gclass1362_0);
			}
			if (this.gclass647_0.JudgementLine)
			{
				this.gclass1360_2 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, this.method_50(GEnum275.TopLeft), (GEnum263)1, new GStruct84(0f, this.method_35()), 0.62f, true, this.gclass647_0.method_15("JudgementLine"), null);
				this.gclass1360_2.float_3 = 0.9f;
				this.gclass1360_2.gstruct84_2 = new GStruct84(0f, 0.7f);
				this.gclass1360_2.float_2 = 1.6026f;
				this.gclass1405_0.method_11(this.gclass1360_2);
			}
			gclass = new GClass1360(GClass1422.smethod_1("mania-stage-light", (GEnum199)1, null), (GEnum196)6, GEnum275.BottomRight, (GEnum263)1, new GStruct84(0f, this.method_25()), 0.5f, true, GStruct88.TransparentWhite, null);
			gclass.float_1 = -1.5707964f;
			gclass.gstruct84_2 = new GStruct84(this.method_23() / (float)gclass.int_7, 0.27f) * 1.6f;
			this.gclass1405_1.method_11(gclass);
			this.gclass1360_3 = new GClass1360(GClass1422.smethod_1("mania-stage-light", (GEnum199)1, null), (GEnum196)6, GEnum275.BottomLeft, (GEnum263)1, new GStruct84(0f, this.method_25()), 0.5f, true, GStruct88.TransparentWhite, null);
			this.gclass1360_3.float_1 = 1.5707964f;
			this.gclass1360_3.gstruct84_2 = new GStruct84(this.method_23() / (float)this.gclass1360_3.int_7, 0.27f) * 1.6f;
			this.gclass1405_1.method_11(this.gclass1360_3);
			this.gclass1362_1 = new GClass1362(null, (GEnum196)6, GEnum275.Centre, (GEnum263)1, new GStruct84(0f, this.method_46((float)this.gclass647_0.ScorePosition)), 0.998f, true, GStruct88.White);
			this.gclass1362_1.method_52(50.0);
			this.gclass1405_2.method_11(this.gclass1362_1);
			foreach (string text in new string[]
			{
				"0",
				"50",
				"100",
				"200",
				"300",
				"300g"
			})
			{
				this.dictionary_0.Add(text, this.gclass647_0.method_17("Hit" + text, "mania-hit" + text, this.method_7()));
			}
			if (this.method_9())
			{
				bool flag = (GClass567.gclass934_0.gclass615_0 & GEnum148.Hidden) > GEnum148.None;
				GClass1380 gclass2 = GClass1422.smethod_1("mania-stage-hidden", (GEnum199)1, null);
				if (gclass2 == null)
				{
					GClass1187.SetMode(GEnum113.Menu, false);
				}
				if (this.method_31())
				{
					this.gclass1360_4 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, (!flag) ? GEnum275.BottomLeft : GEnum275.TopLeft, (GEnum263)1, new GStruct84(0f, flag ? this.method_35() : 480f), 0.81f, true, GStruct88.Black, null);
					this.gclass1360_5 = new GClass1360(gclass2, (GEnum196)6, (!flag) ? GEnum275.BottomLeft : GEnum275.TopLeft, (GEnum263)1, new GStruct84(0f, flag ? (this.method_35() + 100f) : 200f), 0.81f, true, GStruct88.TransparentWhite, null);
				}
				else
				{
					this.gclass1360_4 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)6, flag ? GEnum275.BottomLeft : GEnum275.TopLeft, (GEnum263)1, new GStruct84(0f, flag ? this.method_35() : 0f), 0.81f, true, GStruct88.Black, null);
					this.gclass1360_5 = new GClass1360(gclass2, (GEnum196)6, flag ? GEnum275.BottomLeft : GEnum275.TopLeft, (GEnum263)1, new GStruct84(0f, flag ? (this.method_35() - 100f) : 100f), 0.81f, true, GStruct88.TransparentWhite, null);
				}
				this.gclass1405_2.method_11(this.gclass1360_4);
				this.gclass1405_2.method_11(this.gclass1360_5);
			}
		}
		this.method_28(float.IsNaN(float_7) ? this.gclass647_0.ColumnStart : float_7);
		this.method_26(float_5);
		if (!bool_3 && int_3 == 0)
		{
			float float_9 = Math.Min(this.method_27(), (float)GClass1187.gclass1433_0.method_0() - this.gclass647_0.ColumnRight);
			float num = Math.Min(this.gclass647_0.ColumnRight, (float)GClass1187.gclass1433_0.method_0() - this.method_27());
			this.method_28(float_9);
			float num2 = 0f;
			for (int j = 0; j < this.gclass647_0.Columns; j++)
			{
				num2 += this.gclass647_0.ColumnWidth[j] + ((j > 0) ? this.gclass647_0.ColumnSpacing[j - 1] : 0f);
			}
			float num3 = num2;
			float num4;
			if (this.gclass647_0.method_13())
			{
				if (this.method_45() != -1)
				{
					num4 = this.gclass647_0.StageSeparation;
					goto IL_785;
				}
			}
			num4 = 0f;
			IL_785:
			num2 = num3 + num4;
			float num5 = this.method_27() + num2 + num;
			float num6 = Math.Max(0f, num5 - (float)GClass1187.gclass1433_0.method_0());
			float_8 = (num2 - num6) / num2;
		}
		this.float_1 = float_8;
		for (int k = int_3; k < int_3 + this.method_44(); k++)
		{
			this.list_0.Add(new GClass996(this, k, float_8));
		}
		if (!bool_3)
		{
			this.gclass1405_3.method_25(new GStruct182(this.method_27(), this.method_25(), this.float_0, this.method_23()));
			this.gclass1405_3.bool_4 = true;
		}
		if (!bool_3)
		{
			this.gclass1360_1.gstruct84_2.X = this.float_0 / (float)this.gclass1360_1.int_7;
			GClass1360 gclass3 = this.gclass1360_0;
			gclass3.gstruct84_1.X = gclass3.gstruct84_1.X + this.float_0;
			if (this.gclass1362_0 != null)
			{
				GClass1362 gclass4 = this.gclass1362_0;
				gclass4.gstruct84_1.X = gclass4.gstruct84_1.X + this.float_0 / 2f;
			}
			if (this.gclass1360_2 != null)
			{
				this.gclass1360_2.gstruct84_2.X = this.float_0;
			}
			GClass1360 gclass5 = this.gclass1360_3;
			gclass5.gstruct84_1.X = gclass5.gstruct84_1.X + this.float_0;
			GClass1362 gclass6 = this.gclass1362_1;
			gclass6.gstruct84_1.X = gclass6.gstruct84_1.X + this.float_0 / 2f;
			if (GClass651.gclass646_0.Version >= 2.4 || this.method_36() < 1f)
			{
				this.gclass1362_1.gstruct84_2 = GStruct84.One * this.method_38();
			}
			if (this.method_9())
			{
				bool flag2 = (GClass567.gclass934_0.gclass615_0 & GEnum148.Hidden) > GEnum148.None;
				this.gclass1360_4.gstruct84_2 = new GStruct84(this.float_0 * 1.6f, 160f);
				this.gclass1360_4.float_3 = 0f;
				this.gclass1360_5.gstruct84_2 = new GStruct84(this.float_0 * 1.6f, 0.72f);
				if ((!flag2 && !this.method_31()) || (flag2 && this.method_31()))
				{
					this.gclass1360_5.method_42(true);
				}
				this.gclass1360_5.float_3 = 0f;
			}
			if (this.method_45() == -1)
			{
				this.gclass731_0 = new GClass731(this);
			}
		}
		if (this.method_45() != -1)
		{
			float_7 = this.method_27() + this.float_0 + this.gclass647_0.StageSeparation * float_8;
			this.method_4(new GClass1005(this.gclass647_0, bool_3, float_5, float_6, float_7, float_8, int_2 + 1, int_3 + this.method_44()));
			this.list_0.AddRange(this.method_3().list_0);
			this.gclass731_0 = this.method_3().gclass731_0;
		}
		this.method_13();
	}

	// Token: 0x060037BE RID: 14270 RVA: 0x00173AF8 File Offset: 0x00171CF8
	internal GClass1005(GClass1095 gclass1095_0) : this(new GClass647(GClass1005.smethod_3(gclass1095_0.gclass1051_0, gclass1095_0.gclass615_0)), true, 0f, 480f, float.NaN, 1f, 0, 0)
	{
	}

	// Token: 0x060037BF RID: 14271 RVA: 0x00028E5B File Offset: 0x0002705B
	static GClass1005()
	{
		GClass1005.smethod_4();
	}

	// Token: 0x060037C0 RID: 14272 RVA: 0x00028E62 File Offset: 0x00027062
	internal int method_0()
	{
		return this.int_0;
	}

	// Token: 0x060037C1 RID: 14273 RVA: 0x00028E6A File Offset: 0x0002706A
	private void method_1(int int_2)
	{
		this.int_0 = int_2;
	}

	// Token: 0x060037C2 RID: 14274 RVA: 0x00028E73 File Offset: 0x00027073
	private int method_2()
	{
		return this.gclass647_0.Columns - this.method_0();
	}

	// Token: 0x060037C3 RID: 14275 RVA: 0x00028E87 File Offset: 0x00027087
	internal GClass1005 method_3()
	{
		return this.gclass1005_0;
	}

	// Token: 0x060037C4 RID: 14276 RVA: 0x00028E8F File Offset: 0x0002708F
	private void method_4(GClass1005 gclass1005_1)
	{
		this.gclass1005_0 = gclass1005_1;
	}

	// Token: 0x060037C5 RID: 14277 RVA: 0x00028E98 File Offset: 0x00027098
	internal GClass1003 method_5()
	{
		return GClass1002.smethod_2(this.gclass647_0.Columns, this.gclass647_0.method_13() ? GEnum155.Split : GEnum155.Normal);
	}

	// Token: 0x060037C6 RID: 14278 RVA: 0x00028EBB File Offset: 0x000270BB
	internal bool method_6()
	{
		return this.bool_0;
	}

	// Token: 0x060037C7 RID: 14279 RVA: 0x00028EC3 File Offset: 0x000270C3
	internal GEnum199 method_7()
	{
		if (GClass1507.smethod_4().method_2() != GEnum149.OsuMania)
		{
			return (GEnum199)3;
		}
		return (GEnum199)7;
	}

	// Token: 0x060037C8 RID: 14280 RVA: 0x00173B40 File Offset: 0x00171D40
	internal GEnum158 method_8()
	{
		if (!this.method_40())
		{
			return GEnum158.None;
		}
		if (this.int_1 % 2 == 0)
		{
			return this.gclass647_0.SpecialStyle;
		}
		if (this.gclass647_0.SpecialStyle == GEnum158.Left)
		{
			return GEnum158.Right;
		}
		if (this.gclass647_0.SpecialStyle == GEnum158.Right)
		{
			return GEnum158.Left;
		}
		return GEnum158.None;
	}

	// Token: 0x060037C9 RID: 14281 RVA: 0x00173B90 File Offset: 0x00171D90
	private bool method_9()
	{
		return GClass567.gclass934_0 != null && (GClass567.gclass934_0.gclass615_0 & (GEnum148.Hidden | GEnum148.FadeIn)) > GEnum148.None;
	}

	// Token: 0x060037CA RID: 14282 RVA: 0x00028ED5 File Offset: 0x000270D5
	internal bool method_10()
	{
		return this.bool_1;
	}

	// Token: 0x060037CB RID: 14283 RVA: 0x00028EDD File Offset: 0x000270DD
	private void method_11(bool bool_3)
	{
		this.bool_1 = bool_3;
	}

	// Token: 0x060037CC RID: 14284 RVA: 0x00028EE6 File Offset: 0x000270E6
	private void method_12(bool bool_3)
	{
		this.bool_2 = bool_3;
	}

	// Token: 0x060037CD RID: 14285 RVA: 0x00173BC0 File Offset: 0x00171DC0
	private void method_13()
	{
		int num = Math.Min(this.int_1, 1);
		int num2 = this.method_44();
		bool flag = this.method_40() && this.method_8() > GEnum158.None;
		GClass1001 gclass = this.method_5().method_2();
		if (gclass != null)
		{
			foreach (GClass996 gclass2 in this.list_0)
			{
				gclass2.method_16(gclass[gclass2, (GEnum154)0]);
			}
			if (flag)
			{
				this.list_0[this.method_43()].method_18(gclass[num, (GEnum154)1]);
			}
			return;
		}
		int num3 = 0;
		if (flag)
		{
			num2--;
			num3 = ((this.method_43() == 0) ? 1 : 0);
			this.list_0[this.method_43()].method_16(GClass1338.genum104_1[num]);
			this.list_0[this.method_43()].method_18(GClass1338.genum104_2[num]);
		}
		int num4 = Math.Max(0, GClass1338.int_0[num] - num2 / 2);
		bool flag2 = num2 % 2 == 0 && num2 < 10;
		for (int i = 0; i < num2; i++)
		{
			if (flag2 && (num4 == GClass1338.int_0[0] || num4 == GClass1338.int_0[1]))
			{
				num4++;
			}
			this.list_0[i + num3].method_16(GClass1338.genum104_0[num4++]);
		}
	}

	// Token: 0x060037CE RID: 14286 RVA: 0x00173D44 File Offset: 0x00171F44
	internal void method_14()
	{
		foreach (GClass1005 gclass in this)
		{
			gclass.method_13();
		}
	}

	// Token: 0x060037CF RID: 14287 RVA: 0x00173D8C File Offset: 0x00171F8C
	internal void method_15(GClass1001 gclass1001_0)
	{
		if (gclass1001_0 == null)
		{
			return;
		}
		foreach (GClass1005 gclass in this)
		{
			foreach (GClass996 gclass2 in gclass.list_0)
			{
				gclass1001_0[gclass2, (GEnum154)0] = gclass2.method_15();
			}
			if (gclass.method_40() && gclass.method_8() != GEnum158.None)
			{
				gclass1001_0[Math.Min(gclass.int_1, 1), (GEnum154)1] = gclass.list_0[gclass.method_43()].method_17();
			}
		}
	}

	// Token: 0x060037D0 RID: 14288 RVA: 0x00173E60 File Offset: 0x00172060
	private GClass1380[] method_16(GEnum162 genum162_0)
	{
		if (genum162_0 <= (GEnum162)33554432)
		{
			if (genum162_0 == (GEnum162)16777216)
			{
				return this.dictionary_0["50"];
			}
			if (genum162_0 == (GEnum162)33554432)
			{
				return this.dictionary_0["100"];
			}
		}
		else
		{
			if (genum162_0 == (GEnum162)67108864)
			{
				return this.dictionary_0["200"];
			}
			if (genum162_0 == (GEnum162)134217728)
			{
				return this.dictionary_0["300"];
			}
			if (genum162_0 == (GEnum162)268435456)
			{
				return this.dictionary_0["300g"];
			}
		}
		return this.dictionary_0["0"];
	}

	// Token: 0x060037D1 RID: 14289 RVA: 0x00173F10 File Offset: 0x00172110
	internal void method_17(GEnum162 genum162_0)
	{
		if (genum162_0 != (GEnum162)(-1048576))
		{
			this.gclass1362_1.method_54(this.method_16(genum162_0));
			this.gclass1362_1.method_58();
			this.gclass1362_1.list_0.Clear();
			this.gclass1362_1.float_1 = 0f;
			float num = 1f;
			this.gclass1362_1.list_0.Add(new GClass1413(GEnum201.Fade, this.gclass1362_1.float_3, 1f, GClass1519.int_4, GClass1519.int_4 + 20, (GEnum264)1));
			if (genum162_0 == (GEnum162)(-65536))
			{
				this.gclass1362_1.list_0.Add(new GClass1413(GEnum201.Scale, num * 1.2f, num, GClass1519.int_4, GClass1519.int_4 + 100, (GEnum264)1));
				this.gclass1362_1.list_0.Add(new GClass1413(GEnum201.Rotation, 0f, GClass1545.smethod_6(-0.1f, 0.1f), GClass1519.int_4, GClass1519.int_4 + 100, (GEnum264)1));
			}
			else
			{
				this.gclass1362_1.list_0.Add(new GClass1413(GEnum201.Scale, num * 0.8f, num, GClass1519.int_4, GClass1519.int_4 + 40, (GEnum264)0));
				this.gclass1362_1.list_0.Add(new GClass1413(GEnum201.Scale, num, num * 0.7f, GClass1519.int_4, GClass1519.int_4 + 80, (GEnum264)0));
				this.gclass1362_1.list_0.Add(new GClass1413(GEnum201.Scale, num * 0.7f, num * 0.4f, GClass1519.int_4 + 180, GClass1519.int_4 + 220, (GEnum264)2));
			}
			this.gclass1362_1.list_0.Add(new GClass1413(GEnum201.Fade, 1f, 0f, GClass1519.int_4 + 180, GClass1519.int_4 + 220, (GEnum264)2));
		}
	}

	// Token: 0x060037D2 RID: 14290 RVA: 0x001740DC File Offset: 0x001722DC
	internal void method_18()
	{
		foreach (GClass1005 gclass in this)
		{
			gclass.gclass1405_1.method_21();
		}
		foreach (GClass1005 gclass2 in this)
		{
			gclass2.gclass1405_0.method_21();
		}
	}

	// Token: 0x060037D3 RID: 14291 RVA: 0x00174164 File Offset: 0x00172364
	internal void method_19()
	{
		foreach (GClass1005 gclass in this)
		{
			gclass.gclass1405_3.method_21();
			gclass.gclass1405_2.method_21();
		}
	}

	// Token: 0x060037D4 RID: 14292 RVA: 0x001741BC File Offset: 0x001723BC
	internal void method_20()
	{
		foreach (GClass1005 gclass in this)
		{
			gclass.method_49();
		}
		if (!GClass1328.smethod_0())
		{
			this.list_0.ForEach(delegate(GClass996 gclass996_0)
			{
				gclass996_0.method_24();
			});
		}
	}

	// Token: 0x060037D5 RID: 14293 RVA: 0x00028EEF File Offset: 0x000270EF
	public void Dispose()
	{
		this.method_21(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060037D6 RID: 14294 RVA: 0x00174234 File Offset: 0x00172434
	protected void method_21(bool bool_3)
	{
		if (bool_3)
		{
			if (!this.method_10())
			{
				this.gclass1405_0.Dispose();
				this.gclass1405_1.Dispose();
				this.gclass1405_2.Dispose();
			}
			GClass1405 gclass = this.gclass1405_3;
			if (gclass != null)
			{
				gclass.Dispose();
			}
			GClass1005 gclass2 = this.method_3();
			if (gclass2 != null)
			{
				gclass2.Dispose();
			}
			this.method_12(true);
		}
	}

	// Token: 0x060037D7 RID: 14295 RVA: 0x00028EFE File Offset: 0x000270FE
	public IEnumerator<GClass1005> GetEnumerator()
	{
		return new GClass1005.GClass1008(0)
		{
			gclass1005_1 = this
		};
	}

	// Token: 0x060037D8 RID: 14296 RVA: 0x00028F0D File Offset: 0x0002710D
	private IEnumerator method_22()
	{
		return this.GetEnumerator();
	}

	// Token: 0x060037D9 RID: 14297 RVA: 0x00028F15 File Offset: 0x00027115
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.method_22();
	}

	// Token: 0x060037DA RID: 14298 RVA: 0x00028F1D File Offset: 0x0002711D
	internal float method_23()
	{
		return this.float_2;
	}

	// Token: 0x060037DB RID: 14299 RVA: 0x00028F25 File Offset: 0x00027125
	private void method_24(float float_5)
	{
		this.float_2 = float_5;
	}

	// Token: 0x060037DC RID: 14300 RVA: 0x00028F2E File Offset: 0x0002712E
	internal float method_25()
	{
		return this.float_3;
	}

	// Token: 0x060037DD RID: 14301 RVA: 0x00174298 File Offset: 0x00172498
	internal void method_26(float float_5)
	{
		GClass1005.GClass1010 setTopClosure = new GClass1005.GClass1010();
		setTopClosure.gclass1005_0 = this;
		setTopClosure.float_0 = float_5;
		if (!this.method_10())
		{
			this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(setTopClosure.method_0));
			this.gclass1405_2.list_2.ForEach(delegate(GClass1357 gclass1357_0)
			{
				gclass1357_0.gstruct84_1.Y = gclass1357_0.gstruct84_1.Y - (setTopClosure.gclass1005_0.float_3 - setTopClosure.float_0);
			});
			this.gclass1405_1.list_2.ForEach(delegate(GClass1357 gclass1357_0)
			{
				gclass1357_0.gstruct84_1.Y = gclass1357_0.gstruct84_1.Y - (setTopClosure.gclass1005_0.float_3 - setTopClosure.float_0);
			});
			this.gclass1405_3.method_25(new GStruct182(this.method_27(), this.method_25(), this.float_0, this.method_23()));
		}
		this.float_3 = setTopClosure.float_0;
	}

	// Token: 0x060037DE RID: 14302 RVA: 0x00028F36 File Offset: 0x00027136
	internal float method_27()
	{
		return this.float_4;
	}

	// Token: 0x060037DF RID: 14303 RVA: 0x0017436C File Offset: 0x0017256C
	internal void method_28(float float_5)
	{
		GClass1005.GClass1011 setLeftClosure = new GClass1005.GClass1011();
		setLeftClosure.gclass1005_0 = this;
		setLeftClosure.float_0 = float_5;
		if (!this.method_10())
		{
			this.gclass1405_0.list_2.ForEach(new Action<GClass1357>(setLeftClosure.method_0));
			this.gclass1405_2.list_2.ForEach(new Action<GClass1357>(setLeftClosure.method_1));
			this.gclass1405_1.list_2.ForEach(delegate(GClass1357 gclass1357_0)
			{
				gclass1357_0.gstruct84_1.X = gclass1357_0.gstruct84_1.X - (setLeftClosure.gclass1005_0.float_4 - setLeftClosure.float_0);
			});
			this.gclass1405_3.method_25(new GStruct182(this.method_27(), this.method_25(), this.float_0, this.method_23()));
		}
		this.float_4 = setLeftClosure.float_0;
	}

	// Token: 0x060037E0 RID: 14304 RVA: 0x00028F3E File Offset: 0x0002713E
	internal float method_29()
	{
		return this.method_27() + this.float_0;
	}

	// Token: 0x060037E1 RID: 14305 RVA: 0x00028F4D File Offset: 0x0002714D
	internal float method_30()
	{
		return this.method_25() + this.method_23();
	}

	// Token: 0x060037E2 RID: 14306 RVA: 0x00028F5C File Offset: 0x0002715C
	internal bool method_31()
	{
		return this.gclass647_0.UpsideDown;
	}

	// Token: 0x060037E3 RID: 14307 RVA: 0x00028F69 File Offset: 0x00027169
	internal float method_32()
	{
		if (!this.method_31())
		{
			return this.method_30();
		}
		return this.method_25();
	}

	// Token: 0x060037E4 RID: 14308 RVA: 0x00028F80 File Offset: 0x00027180
	internal float method_33()
	{
		if (!this.method_10())
		{
			return this.gclass1405_0.float_0;
		}
		return 0f;
	}

	// Token: 0x060037E5 RID: 14309 RVA: 0x00174444 File Offset: 0x00172644
	internal void method_34(float float_5)
	{
		if (!this.method_10())
		{
			GClass1405 gclass = this.gclass1405_1;
			GClass1405 gclass2 = this.gclass1405_2;
			GClass1405 gclass3 = this.gclass1405_0;
			this.gclass1405_3.float_0 = float_5;
			gclass3.float_0 = float_5;
			gclass2.float_0 = float_5;
			gclass.float_0 = float_5;
		}
		if (this.method_3() != null)
		{
			this.method_3().method_34(this.method_33());
		}
	}

	// Token: 0x060037E6 RID: 14310 RVA: 0x00028F9B File Offset: 0x0002719B
	internal float method_35()
	{
		return this.method_46((float)this.gclass647_0.HitPosition);
	}

	// Token: 0x060037E7 RID: 14311 RVA: 0x00028FAF File Offset: 0x000271AF
	internal float method_36()
	{
		return this.method_23() / 480f;
	}

	// Token: 0x060037E8 RID: 14312 RVA: 0x001744A8 File Offset: 0x001726A8
	internal float method_37()
	{
		GClass1005.GClass1009 gclass = new GClass1005.GClass1009();
		if (this.gclass647_0.Columns == 0)
		{
			return 0f;
		}
		gclass.float_0 = 0f;
		this.gclass647_0.ColumnWidth.ForEach(new Action<float>(gclass.method_0));
		return gclass.float_0 * this.float_1 / (float)(30 * this.gclass647_0.Columns);
	}

	// Token: 0x060037E9 RID: 14313 RVA: 0x00028FBD File Offset: 0x000271BD
	internal float method_38()
	{
		return Math.Min(this.method_37(), this.method_36());
	}

	// Token: 0x060037EA RID: 14314 RVA: 0x00174514 File Offset: 0x00172714
	internal float method_39()
	{
		GClass1005.GClass1007 gclass = new GClass1005.GClass1007();
		gclass.float_0 = float.MaxValue;
		this.gclass647_0.ColumnWidth.ForEach(new Action<float>(gclass.method_0));
		return gclass.float_0 * this.float_1;
	}

	// Token: 0x060037EB RID: 14315 RVA: 0x00028FD0 File Offset: 0x000271D0
	internal bool method_40()
	{
		return this.method_44() > 4 && (this.method_44() & 1) == 0;
	}

	// Token: 0x060037EC RID: 14316 RVA: 0x00028FE8 File Offset: 0x000271E8
	internal bool method_41()
	{
		return this.method_40() && this.gclass647_0 != null && this.method_8() == GEnum158.Right;
	}

	// Token: 0x060037ED RID: 14317 RVA: 0x00029005 File Offset: 0x00027205
	internal int method_42()
	{
		if (this.list_0.Count != 8)
		{
			return this.method_0();
		}
		return this.method_0() + 1;
	}

	// Token: 0x060037EE RID: 14318 RVA: 0x00029024 File Offset: 0x00027224
	internal int method_43()
	{
		if (this.method_44() % 2 != 0)
		{
			return 2 + (this.method_44() - 5) / 2;
		}
		if (this.method_8() == GEnum158.None || !this.method_40())
		{
			return -1;
		}
		if (this.method_8() != GEnum158.Left)
		{
			return this.method_44() - 1;
		}
		return 0;
	}

	// Token: 0x060037EF RID: 14319 RVA: 0x00029062 File Offset: 0x00027262
	internal int method_44()
	{
		if (this.gclass647_0.method_13() && this.int_1 <= 0)
		{
			return (this.method_2() + 1) / 2;
		}
		return this.method_2();
	}

	// Token: 0x060037F0 RID: 14320 RVA: 0x0002908B File Offset: 0x0002728B
	internal int method_45()
	{
		if (this.gclass647_0.method_13() && this.int_1 <= 0 && this.method_2() > this.method_44())
		{
			return this.method_2() - this.method_44();
		}
		return -1;
	}

	// Token: 0x060037F1 RID: 14321 RVA: 0x000290C0 File Offset: 0x000272C0
	internal float method_46(float float_5)
	{
		float_5 = (this.method_31() ? (480f - float_5) : float_5);
		return this.method_25() + float_5 * this.method_36();
	}

	// Token: 0x060037F2 RID: 14322 RVA: 0x000290E5 File Offset: 0x000272E5
	internal GStruct182 method_47(float float_5, float float_6)
	{
		float_5 = this.method_46(float_5);
		float_6 = this.method_46(float_6);
		return GStruct182.smethod_0(this.method_27(), Math.Min(float_5, float_6), this.method_27() + this.float_0, Math.Max(float_5, float_6));
	}

	// Token: 0x060037F3 RID: 14323 RVA: 0x0017455C File Offset: 0x0017275C
	internal int method_48(GStruct84 gstruct84_0, bool bool_3)
	{
		if (bool_3 && this.list_0.Count == 8)
		{
			return Math.Min((int)Math.Floor((double)(Math.Max(0f, gstruct84_0.X) / 73.14286f)), 6) + 1;
		}
		float num = 512f / (float)this.list_0.Count;
		return Math.Min((int)Math.Floor((double)(gstruct84_0.X / num)), this.list_0.Count - 1);
	}

	// Token: 0x060037F4 RID: 14324 RVA: 0x001745D4 File Offset: 0x001727D4
	private static int smethod_0(GClass1051 gclass1051_0)
	{
		float num = (float)(gclass1051_0.ushort_1 + gclass1051_0.ushort_2) / (float)gclass1051_0.int_12;
		if ((double)num < 0.2)
		{
			return 7;
		}
		if ((double)num >= 0.3 && Math.Round((double)gclass1051_0.float_1) < 5.0)
		{
			if ((double)num <= 0.6)
			{
				return Math.Max(4, Math.Min((int)Math.Round((double)gclass1051_0.float_3) + 1, 7));
			}
			if (Math.Round((double)gclass1051_0.float_3) <= 4.0)
			{
				return 4;
			}
			return 5;
		}
		else
		{
			if (Math.Round((double)gclass1051_0.float_3) <= 5.0)
			{
				return 6;
			}
			return 7;
		}
	}

	// Token: 0x060037F5 RID: 14325 RVA: 0x0002911F File Offset: 0x0002731F
	internal static int smethod_1(GClass1051 gclass1051_0)
	{
		if (gclass1051_0.method_2() == GEnum149.OsuMania)
		{
			return (int)Math.Round((double)gclass1051_0.float_1);
		}
		return GClass1005.smethod_0(gclass1051_0);
	}

	// Token: 0x060037F6 RID: 14326 RVA: 0x0002913E File Offset: 0x0002733E
	internal static int smethod_2(GClass1051 gclass1051_0)
	{
		if (gclass1051_0 == null)
		{
			return 4;
		}
		return GClass1005.smethod_3(gclass1051_0, GClass1328.smethod_0() ? GClass1328.gclass934_0.gclass615_0.method_0() : GClass942.genum148_0);
	}

	// Token: 0x060037F7 RID: 14327 RVA: 0x0017468C File Offset: 0x0017288C
	internal static int smethod_3(GClass1051 gclass1051_0, GEnum148 genum148_0)
	{
		if (gclass1051_0 == null)
		{
			return 4;
		}
		if (gclass1051_0.method_2() == GEnum149.OsuMania)
		{
			return (int)Math.Round((double)gclass1051_0.float_1);
		}
		GEnum148 genum = genum148_0 & GEnum148.KeyMod & ~GEnum148.KeyCoop;
		int num = (genum <= GEnum148.None || (genum & genum - 1) != GEnum148.None) ? GClass1005.smethod_0(gclass1051_0) : Convert.ToInt32(genum.ToString().Substring(3));
		if ((genum148_0 & GEnum148.KeyCoop) > GEnum148.None)
		{
			return num * 2;
		}
		return num;
	}

	// Token: 0x060037F8 RID: 14328 RVA: 0x00174700 File Offset: 0x00172900
	private static void smethod_4()
	{
		GClass1005.nullable_0 = new GEnum148?[19];
		int i = 1;
		while (i <= 18)
		{
			GEnum148 genum = GEnum148.None;
			int num = i;
			if (i <= 9)
			{
				goto IL_28;
			}
			if (i % 2 == 0)
			{
				num /= 2;
				genum = GEnum148.KeyCoop;
				goto IL_28;
			}
			IL_5F:
			i++;
			continue;
			IL_28:
			GClass1005.nullable_0[i] = new GEnum148?(genum | (GEnum148)Enum.Parse(typeof(GEnum148), "Key" + num.ToString()));
			goto IL_5F;
		}
	}

	// Token: 0x060037F9 RID: 14329 RVA: 0x00174778 File Offset: 0x00172978
	internal static GEnum148 smethod_5(GClass1051 gclass1051_0, GEnum148 genum148_0)
	{
		GEnum148 genum = genum148_0 & ~(GEnum148.Key4 | GEnum148.Key5 | GEnum148.Key6 | GEnum148.Key7 | GEnum148.Key8 | GEnum148.Key9 | GEnum148.KeyCoop | GEnum148.Key1 | GEnum148.Key3 | GEnum148.Key2);
		int num = GClass1005.smethod_3(gclass1051_0, genum148_0);
		if (GClass1005.smethod_1(gclass1051_0) == num)
		{
			return genum;
		}
		return genum | GClass1005.nullable_0[num].Value;
	}

	// Token: 0x060037FA RID: 14330 RVA: 0x001747B4 File Offset: 0x001729B4
	private void method_49()
	{
		if (!this.method_9())
		{
			return;
		}
		if (this.gclass1360_4 != null && this.gclass1360_5 != null)
		{
			if (GClass567.bool_6)
			{
				return;
			}
			if (GClass635.bool_1)
			{
				if (this.gclass1360_4.float_3 > 0f)
				{
					this.gclass1360_4.float_3 -= 0.016667f * (float)GClass1187.double_0;
				}
				if (this.gclass1360_4.float_3 < 0f)
				{
					this.gclass1360_4.float_3 = 0f;
				}
				if (this.gclass1360_5.float_3 > 0f)
				{
					this.gclass1360_5.float_3 -= 0.016667f * (float)GClass1187.double_0;
				}
				if (this.gclass1360_5.float_3 < 0f)
				{
					this.gclass1360_5.float_3 = 0f;
				}
				return;
			}
			if (this.gclass1360_4.float_3 < 1f)
			{
				this.gclass1360_4.float_3 += 0.026667f * (float)GClass1187.double_0;
			}
			if (this.gclass1360_4.float_3 > 1f)
			{
				this.gclass1360_4.float_3 = 1f;
			}
			if (this.gclass1360_5.float_3 < 1f)
			{
				this.gclass1360_5.float_3 += 0.026667f * (float)GClass1187.double_0;
			}
			if (this.gclass1360_5.float_3 > 1f)
			{
				this.gclass1360_5.float_3 = 1f;
			}
			float num = (float)Math.Min(400, 160 + GClass567.gclass567_0.gclass722_0.gclass717_0.GetCombo() / 2);
			if (this.gclass1360_4.gstruct84_2.Y > num)
			{
				GClass1360 gclass = this.gclass1360_4;
				gclass.gstruct84_2.Y = gclass.gstruct84_2.Y - 2f * (float)GClass1187.double_0;
			}
			if (this.gclass1360_4.gstruct84_2.Y < num)
			{
				this.gclass1360_4.gstruct84_2.Y = num;
			}
			if (this.method_31())
			{
				if ((GClass567.gclass934_0.gclass615_0 & GEnum148.Hidden) > GEnum148.None)
				{
					this.gclass1360_5.gstruct84_1.Y = this.method_35() + this.gclass1360_4.gstruct84_2.Y / 1.6f;
					return;
				}
				this.gclass1360_5.gstruct84_1.Y = 480f - this.gclass1360_4.gstruct84_2.Y / 1.6f;
				return;
			}
			else
			{
				if ((GClass567.gclass934_0.gclass615_0 & GEnum148.Hidden) > GEnum148.None)
				{
					this.gclass1360_5.gstruct84_1.Y = this.method_35() - this.gclass1360_4.gstruct84_2.Y / 1.6f;
					return;
				}
				this.gclass1360_5.gstruct84_1.Y = this.gclass1360_4.gstruct84_2.Y / 1.6f;
			}
		}
	}

	// Token: 0x060037FB RID: 14331 RVA: 0x00174A9C File Offset: 0x00172C9C
	internal GEnum275 method_50(GEnum275 genum275_0)
	{
		if (!this.method_31())
		{
			return genum275_0;
		}
		switch (genum275_0)
		{
		case GEnum275.TopLeft:
			return GEnum275.BottomLeft;
		case GEnum275.TopRight:
			return GEnum275.BottomRight;
		case GEnum275.BottomCentre:
			return GEnum275.TopCentre;
		case GEnum275.TopCentre:
			return GEnum275.BottomCentre;
		case GEnum275.BottomLeft:
			return GEnum275.TopLeft;
		case GEnum275.BottomRight:
			return GEnum275.TopRight;
		}
		return genum275_0;
	}

	// Token: 0x0400294C RID: 10572
	private int int_0;

	// Token: 0x0400294D RID: 10573
	private int int_1;

	// Token: 0x0400294E RID: 10574
	private GClass1005 gclass1005_0;

	// Token: 0x0400294F RID: 10575
	internal GClass647 gclass647_0;

	// Token: 0x04002950 RID: 10576
	internal GClass1405 gclass1405_0;

	// Token: 0x04002951 RID: 10577
	internal GClass1405 gclass1405_1;

	// Token: 0x04002952 RID: 10578
	internal GClass1405 gclass1405_2;

	// Token: 0x04002953 RID: 10579
	internal GClass1405 gclass1405_3;

	// Token: 0x04002954 RID: 10580
	internal GClass731 gclass731_0;

	// Token: 0x04002955 RID: 10581
	private GClass1360 gclass1360_0;

	// Token: 0x04002956 RID: 10582
	private GClass1360 gclass1360_1;

	// Token: 0x04002957 RID: 10583
	private GClass1362 gclass1362_0;

	// Token: 0x04002958 RID: 10584
	private GClass1360 gclass1360_2;

	// Token: 0x04002959 RID: 10585
	private GClass1360 gclass1360_3;

	// Token: 0x0400295A RID: 10586
	private GClass1362 gclass1362_1;

	// Token: 0x0400295B RID: 10587
	private GClass1360 gclass1360_4;

	// Token: 0x0400295C RID: 10588
	private GClass1360 gclass1360_5;

	// Token: 0x0400295D RID: 10589
	private Dictionary<string, GClass1380[]> dictionary_0 = new Dictionary<string, GClass1380[]>(6);

	// Token: 0x0400295E RID: 10590
	internal List<GClass996> list_0 = new List<GClass996>();

	// Token: 0x0400295F RID: 10591
	internal float float_0;

	// Token: 0x04002960 RID: 10592
	private float float_1;

	// Token: 0x04002961 RID: 10593
	private bool bool_0;

	// Token: 0x04002962 RID: 10594
	private bool bool_1;

	// Token: 0x04002963 RID: 10595
	private bool bool_2;

	// Token: 0x04002964 RID: 10596
	private float float_2;

	// Token: 0x04002965 RID: 10597
	private float float_3;

	// Token: 0x04002966 RID: 10598
	private float float_4;

	// Token: 0x04002967 RID: 10599
	private static GEnum148?[] nullable_0;

	// Token: 0x0200076B RID: 1899
	[Serializable]
	public sealed class GClass1006
	{
		// Token: 0x04002968 RID: 10600
		public static readonly GClass1005.GClass1006 instance = new GClass1005.GClass1006();

		// Token: 0x04002969 RID: 10601
		public static Action<GClass996> action;

		// Token: 0x0400296A RID: 10602
		public static Action<GClass996> action2;
	}

	// Token: 0x0200076C RID: 1900
	public sealed class GClass1007
	{
		// Token: 0x060037FE RID: 14334 RVA: 0x00029174 File Offset: 0x00027374
		internal void method_0(float float_1)
		{
			this.float_0 = Math.Min(this.float_0, float_1);
		}

		// Token: 0x0400296B RID: 10603
		public float float_0;
	}

	// Token: 0x0200076D RID: 1901
	public sealed class GClass1008 : IDisposable, IEnumerator, IEnumerator<GClass1005>
	{
		// Token: 0x06003800 RID: 14336 RVA: 0x00029188 File Offset: 0x00027388
		[DebuggerHidden]
		public GClass1008(int int_1)
		{
			this.int_0 = int_1;
		}

		// Token: 0x06003801 RID: 14337 RVA: 0x00006E54 File Offset: 0x00005054
		[DebuggerHidden]
		private void method_0()
		{
		}

		// Token: 0x06003802 RID: 14338 RVA: 0x00029197 File Offset: 0x00027397
		void IDisposable.Dispose()
		{
			this.method_0();
		}

		// Token: 0x06003803 RID: 14339 RVA: 0x00174B00 File Offset: 0x00172D00
		private bool method_1()
		{
			int num = this.int_0;
			GClass1005 gclass = this.gclass1005_1;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				this.int_0 = -1;
				this.gclass1005_2 = this.gclass1005_2.method_3();
			}
			else
			{
				this.int_0 = -1;
				this.gclass1005_2 = gclass;
			}
			if (this.gclass1005_2 != null)
			{
				this.gclass1005_0 = this.gclass1005_2;
				this.int_0 = 1;
				return true;
			}
			return false;
		}

		// Token: 0x06003804 RID: 14340 RVA: 0x0002919F File Offset: 0x0002739F
		bool IEnumerator.MoveNext()
		{
			return this.method_1();
		}

		// Token: 0x06003805 RID: 14341 RVA: 0x000291A7 File Offset: 0x000273A7
		[DebuggerHidden]
		private GClass1005 method_2()
		{
			return this.gclass1005_0;
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06003806 RID: 14342 RVA: 0x000291AF File Offset: 0x000273AF
		GClass1005 IEnumerator<GClass1005>.Current
		{
			get
			{
				return this.method_2();
			}
		}

		// Token: 0x06003807 RID: 14343 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void method_3()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003808 RID: 14344 RVA: 0x000291B7 File Offset: 0x000273B7
		void IEnumerator.Reset()
		{
			this.method_3();
		}

		// Token: 0x06003809 RID: 14345 RVA: 0x000291A7 File Offset: 0x000273A7
		[DebuggerHidden]
		private object method_4()
		{
			return this.gclass1005_0;
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x0600380A RID: 14346 RVA: 0x000291BF File Offset: 0x000273BF
		object IEnumerator.Current
		{
			get
			{
				return this.method_4();
			}
		}

		// Token: 0x0400296C RID: 10604
		private int int_0;

		// Token: 0x0400296D RID: 10605
		private GClass1005 gclass1005_0;

		// Token: 0x0400296E RID: 10606
		public GClass1005 gclass1005_1;

		// Token: 0x0400296F RID: 10607
		private GClass1005 gclass1005_2;
	}

	// Token: 0x0200076E RID: 1902
	public sealed class GClass1009
	{
		// Token: 0x0600380B RID: 14347 RVA: 0x000291C7 File Offset: 0x000273C7
		internal void method_0(float float_1)
		{
			this.float_0 += float_1;
		}

		// Token: 0x04002970 RID: 10608
		public float float_0;
	}

	// Token: 0x0200076F RID: 1903
	public sealed class GClass1010
	{
		// Token: 0x0600380D RID: 14349 RVA: 0x000291D7 File Offset: 0x000273D7
		internal void method_0(GClass1357 gclass1357_0)
		{
			gclass1357_0.gstruct84_1.Y = gclass1357_0.gstruct84_1.Y - (this.gclass1005_0.float_3 - this.float_0);
		}

		// Token: 0x04002971 RID: 10609
		public GClass1005 gclass1005_0;

		// Token: 0x04002972 RID: 10610
		public float float_0;
	}

	// Token: 0x02000770 RID: 1904
	public sealed class GClass1011
	{
		// Token: 0x0600380F RID: 14351 RVA: 0x000291FA File Offset: 0x000273FA
		internal void method_0(GClass1357 gclass1357_0)
		{
			gclass1357_0.gstruct84_1.X = gclass1357_0.gstruct84_1.X - (this.gclass1005_0.float_4 - this.float_0);
		}

		// Token: 0x06003810 RID: 14352 RVA: 0x000291FA File Offset: 0x000273FA
		internal void method_1(GClass1357 gclass1357_0)
		{
			gclass1357_0.gstruct84_1.X = gclass1357_0.gstruct84_1.X - (this.gclass1005_0.float_4 - this.float_0);
		}

		// Token: 0x04002973 RID: 10611
		public GClass1005 gclass1005_0;

		// Token: 0x04002974 RID: 10612
		public float float_0;
	}
}
