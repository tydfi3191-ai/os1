using System;
using System.Collections.Generic;

// Token: 0x02000720 RID: 1824
[Attribute2]
public sealed class GClass1098 : GClass1097
{
	// Token: 0x060035F6 RID: 13814 RVA: 0x00167BC4 File Offset: 0x00165DC4
	protected override void OnBeatmapChanged()
	{
		if (GClass1328.smethod_0() && (GClass1328.gclass934_0.gclass615_0 & GEnum148.Target) > GEnum148.None)
		{
			this.random_2 = new Random(GClass1328.gclass934_0.int_8);
			return;
		}
		this.random_2 = new Random(GClass567.int_4);
	}

	// Token: 0x060035F7 RID: 13815 RVA: 0x00167C18 File Offset: 0x00165E18
	internal override void AddHitObject(GClass1056 gclass1056_2, bool bool_4 = false, bool bool_5 = true)
	{
		if (!this.bool_3)
		{
			if (this.int_20 < 0)
			{
				this.int_20 = gclass1056_2.int_0;
			}
			this.int_21 = gclass1056_2.int_1;
			if (gclass1056_2.IsNewCombo())
			{
				this.list_7.Add(gclass1056_2.int_0);
			}
			this.list_8.Add(gclass1056_2);
			return;
		}
		base.AddHitObject(gclass1056_2, bool_4, bool_5);
	}

	// Token: 0x060035F8 RID: 13816 RVA: 0x00027CFB File Offset: 0x00025EFB
	internal override void RecalculateDifficulty(bool bool_4, bool bool_5, bool bool_6 = false)
	{
		base.RecalculateDifficulty(bool_4, bool_5, true);
		if (this.gclass1051_0 != null)
		{
			this.int_0 = 1500;
		}
	}

	// Token: 0x060035F9 RID: 13817 RVA: 0x00167C80 File Offset: 0x00165E80
	internal override GEnum162 JudgeHitObject(GClass1056 gclass1056_2)
	{
		if (gclass1056_2.bool_1)
		{
			return (GEnum162)0;
		}
		GEnum162 genum = base.JudgeHitObject(gclass1056_2);
		if (genum > (GEnum162)0)
		{
			float num = (float)(this.random_2.NextDouble() * 3.141592653589793 * 2.0);
			for (int i = 0; i < 5; i++)
			{
				double num2 = this.double_2[i] + (double)num;
				double num3 = 300.0 + this.random_2.NextDouble() * 100.0;
				GEnum162 genum2 = genum & (GEnum162)520095488;
				if (genum2 != (GEnum162)256)
				{
					if (genum2 == (GEnum162)512)
					{
						num3 *= 0.4;
					}
				}
				else
				{
					num3 *= 0.01;
				}
				num3 *= Math.Pow((double)((GClass1078)gclass1056_2).float_0, 4.0);
				GStruct84 value = new GStruct84((float)(num3 * Math.Cos(num2)), (float)(num3 * Math.Sin(num2)));
				GClass1360 gclass = new GClass1360(GClass1422.smethod_1("target-pt-" + (i + 1).ToString(), (GEnum199)7, null), (GEnum196)1, GEnum275.Centre, (GEnum263)2, gclass1056_2.GetEndPosition(), 0.99f, false, gclass1056_2.gstruct88_0, null);
				gclass.float_1 = num;
				gclass.method_24(gclass.float_2 * 0.8f, 600, (GEnum264)0);
				gclass.method_16(600);
				this.gclass1405_0.method_11(gclass);
				this.gclass1385_0.method_1(gclass, new GStruct84?(value), false).float_0 = 100f;
				gclass = new GClass1360(GClass1422.smethod_1("targetoverlay-pt-" + (i + 1).ToString(), (GEnum199)7, null), (GEnum196)1, GEnum275.Centre, (GEnum263)2, gclass1056_2.GetEndPosition(), 1f, false, GStruct88.White, null);
				gclass.float_1 = num;
				gclass.method_24(gclass.float_2 * 0.8f, 600, (GEnum264)0);
				gclass.method_16(600);
				this.gclass1405_0.method_11(gclass);
				this.gclass1385_0.method_1(gclass, new GStruct84?(value), false).float_0 = 100f;
			}
		}
		return genum;
	}

	// Token: 0x060035FA RID: 13818 RVA: 0x00167EA8 File Offset: 0x001660A8
	protected internal override void PrepareHitObjects()
	{
		GClass1098.GClass979 breakFinder = new GClass1098.GClass979();
		this.bool_3 = true;
		this.gclass1051_0.float_5 = 0f;
		breakFinder.double_0 = (double)this.int_20;
		int num = 0;
		GStruct84 gstruct = new GStruct84(256f, 197f);
		double num2 = 0.0;
		double num3 = this.random_2.NextDouble() * 3.141592653589793 * 2.0;
		GStruct84 gstruct2 = default(GStruct84);
		Predicate<GClass634> <>9__0;
		while (breakFinder.double_0 < (double)this.int_21)
		{
			double num4 = (breakFinder.double_0 - (double)this.int_20) / (double)(this.int_21 - this.int_20);
			bool flag = (num & 7) == 0;
			if (this.int_22 < this.list_7.Count && breakFinder.double_0 >= (double)this.list_7[this.int_22])
			{
				this.int_22++;
			}
			if (flag)
			{
				num2 = (double)this.float_0 + (double)((int)(num4 * 40.0)) / 40.0 * 333.0;
			}
			double num5 = this.gclass1051_0.method_89(breakFinder.double_0).method_2() ? 1.2 : 1.0;
			if (flag)
			{
				num5 *= 1.5;
			}
			num3 += (this.random_2.NextDouble() - 0.5) * 2.0;
			gstruct2.X = gstruct.X + (float)(num2 * num5 * Math.Cos(num3));
			gstruct2.Y = gstruct.Y + (float)(num2 * num5 * Math.Sin(num3));
			int num6 = 0;
			for (;;)
			{
				if (gstruct2.X >= 0f && gstruct2.Y >= 0f && gstruct2.X <= 512f && gstruct2.Y <= 384f)
				{
					if (num2 <= (double)this.float_0)
					{
						break;
					}
					if (!this.method_58(gstruct2, num6))
					{
						break;
					}
				}
				num3 = this.random_2.NextDouble() * 3.141592653589793 * 2.0;
				gstruct2.X = gstruct.X + (float)(num2 * num5 * Math.Cos(num3));
				gstruct2.Y = gstruct.Y + (float)(num2 * num5 * Math.Sin(num3));
				if (++num6 > 10)
				{
					num5 *= 0.9;
				}
			}
			IL_297:
			gstruct = gstruct2;
			GClass1078 gclass = new GClass1078(this, gstruct + new GStruct84(0f, -10f), (int)breakFinder.double_0, flag, GEnum223.Normal, 0);
			List<GClass634> list_ = this.gclass635_0.list_0;
			Predicate<GClass634> match;
			if ((match = <>9__0) == null)
			{
				match = (<>9__0 = ((GClass634 gclass634_0) => (double)gclass634_0.int_2 <= breakFinder.double_0 && (double)gclass634_0.int_0 >= breakFinder.double_0));
			}
			if (list_.Find(match) == null)
			{
				int num7 = this.list_8.BinarySearch(gclass);
				if (num7 < 0)
				{
					num7 = ~num7 - 1;
				}
				if (num7 >= 0 && num7 > this.int_23 && num7 < this.list_8.Count)
				{
					this.int_23 = num7;
					GClass1056 gclass2 = this.list_8[num7];
					gclass.genum225_0 = gclass2.genum225_0;
					gclass.genum225_1 = gclass2.genum225_1;
					gclass.genum223_0 = gclass2.genum223_0;
					gclass.genum224_0 = gclass2.genum224_0;
				}
				foreach (GClass1360 gclass3 in gclass.list_1)
				{
					gclass3.list_0.Add(new GClass1413(GEnum201.Scale, gclass3.float_2 * 0.5f, gclass3.float_2, (int)breakFinder.double_0 - this.int_0, (int)breakFinder.double_0, (GEnum264)0));
				}
				this.AddCircle(gclass);
			}
			num++;
			breakFinder.double_0 += this.gclass1051_0.method_87(breakFinder.double_0, false);
			continue;
			goto IL_297;
		}
		base.method_0(false);
		base.PrepareHitObjects();
	}

	// Token: 0x060035FB RID: 13819 RVA: 0x0016831C File Offset: 0x0016651C
	private bool method_58(GStruct84 gstruct84_0, int int_24)
	{
		int num = 5;
		float num2 = 2.5f * (1f - (float)int_24 / 10f);
		int num3 = 0;
		while (num3++ < num && this.int_18 - num3 - 1 >= 0)
		{
			if (GStruct84.Distance(gstruct84_0, this.list_3[this.int_18 - num3 - 1].gstruct84_0) < this.float_0 * num2)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060035FC RID: 13820 RVA: 0x00168388 File Offset: 0x00166588
	internal override void RebuildTimeWindowObjects()
	{
		this.gclass1385_0.method_2();
		foreach (GClass1056 gclass in this.list_4)
		{
			gclass.gstruct84_0 = gclass.list_1[0].gstruct84_1;
		}
		base.RebuildTimeWindowObjects();
	}

	// Token: 0x060035FD RID: 13821 RVA: 0x001683FC File Offset: 0x001665FC
	public GClass1098() : base(true)
	{
	}

	// Token: 0x0400280C RID: 10252
	private bool bool_3;

	// Token: 0x0400280D RID: 10253
	private int int_20 = -1;

	// Token: 0x0400280E RID: 10254
	private int int_21;

	// Token: 0x0400280F RID: 10255
	private int int_22;

	// Token: 0x04002810 RID: 10256
	private List<int> list_7 = new List<int>();

	// Token: 0x04002811 RID: 10257
	private List<GClass1056> list_8 = new List<GClass1056>();

	// Token: 0x04002812 RID: 10258
	private Random random_2;

	// Token: 0x04002813 RID: 10259
	private double[] double_2 = new double[]
	{
		-1.5707963267948966,
		0.0,
		1.0471975511965976,
		1.5707963267948966,
		3.141592653589793
	};

	// Token: 0x04002814 RID: 10260
	private int int_23;

	// Token: 0x04002815 RID: 10261
	private GClass1385 gclass1385_0 = new GClass1385();

	// Token: 0x02000721 RID: 1825
	[Attribute2]
	public sealed class GClass979
	{
		// Token: 0x04002816 RID: 10262
		public double double_0;
	}
}
