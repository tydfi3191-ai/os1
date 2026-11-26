using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020006F2 RID: 1778
public sealed class GClass1134 : GClass1133
{
	// Token: 0x060034A5 RID: 13477 RVA: 0x0002715C File Offset: 0x0002535C
	public GClass1134(GClass1051 gclass1051_1) : base(gclass1051_1)
	{
	}

	// Token: 0x060034A6 RID: 13478 RVA: 0x00009E06 File Offset: 0x00008006
	protected override GEnum149 GetPlayMode()
	{
		return GEnum149.Taiko;
	}

	// Token: 0x060034A7 RID: 13479 RVA: 0x00027165 File Offset: 0x00025365
	public override GClass1148[] GetModOptions()
	{
		return new GClass1148[]
		{
			new GClass1150(GEnum148.DoubleTime),
			new GClass1150(GEnum148.HalfTime),
			new GClass1150(GEnum148.HardRock),
			new GClass1150(GEnum148.Easy)
		};
	}

	// Token: 0x060034A8 RID: 13480 RVA: 0x00027197 File Offset: 0x00025397
	public static GEnum148 smethod_5()
	{
		return GEnum148.Easy | GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.HalfTime;
	}

	// Token: 0x060034A9 RID: 13481 RVA: 0x0002719E File Offset: 0x0002539E
	internal override GClass1095 CreateHitObjectManager()
	{
		return new GClass1096(false);
	}

	// Token: 0x060034AA RID: 13482 RVA: 0x0015B3B8 File Offset: 0x001595B8
	protected override double Calculate(Dictionary<string, string> dictionary_0)
	{
		GClass1128 gclass = (GClass1128)base.method_10();
		if (dictionary_0 != null)
		{
			dictionary_0.Add("Strain", gclass.double_0.ToString("0.00", GClass1187.numberFormatInfo_0));
			dictionary_0.Add("Hit window 300", ((double)this.gclass1095_0.int_3 / this.double_0).ToString("0.00", GClass1187.numberFormatInfo_0));
		}
		return gclass.double_0;
	}

	// Token: 0x060034AB RID: 13483 RVA: 0x0015B42C File Offset: 0x0015962C
	protected override GClass1155[] CreateSkills(GEnum148 genum148_0)
	{
		this.bool_2 = (this.gclass1051_0.method_2() == GEnum149.Osu);
		this.bool_1 = ((genum148_0 & GEnum148.Relax) > GEnum148.None);
		double num = Math.Floor(this.gclass1095_0.GetDifficultyRange((double)this.gclass1095_0.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3), 50.0, 35.0, 20.0)) - 0.5;
		this.double_3 = num / this.double_0;
		return new GClass1155[]
		{
			new GClass1166(genum148_0, 2.0 * num / this.double_0),
			new GClass1167(genum148_0),
			new GClass1165(genum148_0),
			new GClass1162(genum148_0, false, this.bool_2),
			new GClass1162(genum148_0, true, this.bool_2)
		};
	}

	// Token: 0x060034AC RID: 13484 RVA: 0x0015B50C File Offset: 0x0015970C
	protected override IEnumerable<GClass1142> CreateDifficultyHitObjects()
	{
		List<GClass1142> list = new List<GClass1142>();
		List<GClass1146> list_ = new List<GClass1146>();
		List<GClass1146> list_2 = new List<GClass1146>();
		List<GClass1146> list2 = new List<GClass1146>();
		double num = this.gclass1095_0.gclass1051_0.double_0 / 1.399999976158142;
		if ((this.gclass1095_0.gclass615_0 & GEnum148.Easy) > GEnum148.None)
		{
			num *= 0.8;
		}
		else if ((this.gclass1095_0.gclass615_0 & GEnum148.HardRock) > GEnum148.None)
		{
			num *= 1.8666666666666665;
		}
		Func<double, double> func_ = (this.gclass1095_0.gclass1051_0.method_2() == GEnum149.Osu) ? new Func<double, double>(new Class85(this.gclass1095_0.gclass1051_0).method_0) : null;
		List<GClass1056> list3 = (from gclass1056_0 in this.list_0
		orderby gclass1056_0.DifficultyStartTime
		select gclass1056_0).ToList<GClass1056>();
		double num2 = (double)((this.gclass1095_0.gclass1051_0.int_6 < 5) ? 24 : 0);
		for (int i = 2; i < list3.Count; i++)
		{
			list.Add(new GClass1146(list3[i], list3[i - 1], this.double_0, list, list_, list_2, list2, list.Count, this.gclass1095_0, num, func_, num2));
		}
		GClass955.smethod_0(list);
		GClass964.smethod_0(list2);
		this.int_0 = list.Count;
		return list;
	}

	// Token: 0x060034AD RID: 13485 RVA: 0x0015B680 File Offset: 0x00159880
	protected override GClass1127 CreateDifficultyAttributes(GClass1155[] gclass1155_0)
	{
		return this.gclass1128_0 = this.method_11(gclass1155_0);
	}

	// Token: 0x060034AE RID: 13486 RVA: 0x0015B6A0 File Offset: 0x001598A0
	protected override void OnObjectProcessed(GClass1142 gclass1142_0, GClass1155[] gclass1155_0)
	{
		if (this.list_1 == null)
		{
			return;
		}
		int num = Math.Max(1, this.int_0 / 400);
		if (gclass1142_0.int_0 % num != 0 && gclass1142_0.int_0 != this.int_0 - 1)
		{
			return;
		}
		base.method_7();
		GClass1128 gclass = this.method_11(gclass1155_0);
		gclass.gclass1155_0 = null;
		this.list_1.Add(new KeyValuePair<double, GClass1128>((double)gclass1142_0.gclass1056_0.int_1, gclass));
	}

	// Token: 0x060034AF RID: 13487 RVA: 0x0015B718 File Offset: 0x00159918
	private GClass1128 method_11(GClass1155[] gclass1155_0)
	{
		if (this.list_0.Count == 0)
		{
			return new GClass1128
			{
				genum148_0 = this.gclass1095_0.gclass615_0,
				gclass1155_0 = gclass1155_0
			};
		}
		GClass1166 gclass = gclass1155_0.OfType<GClass1166>().Single<GClass1166>();
		GClass1167 gclass2 = gclass1155_0.OfType<GClass1167>().Single<GClass1167>();
		GClass1165 gclass3 = gclass1155_0.OfType<GClass1165>().Single<GClass1165>();
		GClass1162 gclass4 = gclass1155_0.OfType<GClass1162>().Single(new Func<GClass1162, bool>(GClass1134.GClass961.instance.method_0));
		GClass1155 gclass5 = gclass1155_0.OfType<GClass1162>().Single((GClass1162 gclass1162_0) => gclass1162_0.bool_0);
		double num = gclass4.DifficultyValue();
		double num2 = gclass.DifficultyValue() * 0.06496875;
		double num3 = gclass2.DifficultyValue() * 0.0084375;
		double num4 = gclass3.DifficultyValue() * 0.031640625000000006;
		double num5 = num * 0.037546875;
		double num6 = gclass5.DifficultyValue() * 0.037546875;
		double num7 = (num5 == 0.0) ? 1.0 : GClass1147.smethod_11(num6 / num5, 5);
		double double_ = gclass4.method_2(num);
		this.double_2 = GClass1147.smethod_10(num5 * num4, 0.1);
		this.double_1 = 1.0 + 0.15 * GClass1147.smethod_9(double_, 1000.0, 1555.0);
		double num9;
		double num8 = GClass1134.smethod_6(this.method_12(gclass, gclass2, gclass3, gclass4, out num9) * 1.4);
		double num10 = num8 / (num2 + num3 + num4 + num5);
		GClass1128 gclass6 = new GClass1128();
		gclass6.double_0 = num8;
		gclass6.genum148_0 = this.gclass1095_0.gclass615_0;
		gclass6.double_1 = num2 * num10;
		gclass6.double_2 = num3 * num10;
		gclass6.double_3 = num4 * num10;
		gclass6.double_4 = num5 * num10;
		gclass6.double_5 = num7;
		gclass6.double_6 = num9;
		gclass6.double_7 = this.double_3;
		gclass6.bool_0 = this.bool_2;
		gclass6.int_0 = this.list_0.Count((GClass1056 gclass1056_0) => gclass1056_0 is GClass1077);
		return gclass6;
	}

	// Token: 0x060034B0 RID: 13488 RVA: 0x0015B96C File Offset: 0x00159B6C
	private double method_12(GClass1166 gclass1166_0, GClass1167 gclass1167_0, GClass1165 gclass1165_0, GClass1162 gclass1162_0, out double double_8)
	{
		List<double> list = this.method_13(gclass1166_0.method_5().ToList<double>(), gclass1167_0.method_5().ToList<double>(), gclass1165_0.method_5().ToList<double>(), gclass1162_0.method_5().ToList<double>());
		if (list.Count == 0)
		{
			double_8 = 0.0;
			return 0.0;
		}
		double num = 0.0;
		double num2 = 1.0;
		foreach (double num3 in list.OrderByDescending(new Func<double, double>(GClass1134.GClass961.instance.method_1)))
		{
			num += num3 * num2;
			num2 *= 0.9;
		}
		List<double> list2 = this.method_13(gclass1166_0.method_1(), gclass1167_0.method_1(), gclass1165_0.method_1(), gclass1162_0.method_1());
		if (list2.Count == 0)
		{
			double_8 = 0.0;
			return 0.0;
		}
		double num4 = list2.OrderByDescending(new Func<double, double>(GClass1134.GClass961.instance.method_1)).Take(1 + list2.Count / 20).Average();
		double_8 = list2.Sum() / (num4 * (double)list2.Count);
		return num;
	}

	// Token: 0x060034B1 RID: 13489 RVA: 0x0015BAC4 File Offset: 0x00159CC4
	private List<double> method_13(IReadOnlyList<double> ireadOnlyList_0, IReadOnlyList<double> ireadOnlyList_1, IReadOnlyList<double> ireadOnlyList_2, IReadOnlyList<double> ireadOnlyList_3)
	{
		List<double> list = new List<double>();
		for (int i = 0; i < ireadOnlyList_2.Count; i++)
		{
			double num = ireadOnlyList_0[i] * 0.06496875 * this.double_2;
			double num2 = ireadOnlyList_1[i] * 0.0084375;
			double num3 = this.bool_1 ? 0.0 : (ireadOnlyList_2[i] * 0.031640625000000006);
			double num4 = ireadOnlyList_3[i] * 0.037546875 * this.double_1;
			num4 /= ((this.bool_2 || this.bool_1) ? 1.5 : 1.0);
			double num5 = GClass1147.smethod_4(2.0, new double[]
			{
				GClass1147.smethod_4(1.5, new double[]
				{
					num3,
					num4
				}),
				num,
				num2
			});
			if (num5 > 0.0)
			{
				list.Add(num5);
			}
		}
		return list;
	}

	// Token: 0x060034B2 RID: 13490 RVA: 0x000271A6 File Offset: 0x000253A6
	private static double smethod_6(double double_8)
	{
		if (double_8 < 0.0)
		{
			return double_8;
		}
		return 10.43 * Math.Log(double_8 / 8.0 + 1.0);
	}

	// Token: 0x04002719 RID: 10009
	private double double_1;

	// Token: 0x0400271A RID: 10010
	private double double_2;

	// Token: 0x0400271B RID: 10011
	private bool bool_1;

	// Token: 0x0400271C RID: 10012
	private bool bool_2;

	// Token: 0x0400271D RID: 10013
	private double double_3;

	// Token: 0x0400271E RID: 10014
	internal GClass1128 gclass1128_0;

	// Token: 0x0400271F RID: 10015
	internal List<KeyValuePair<double, GClass1128>> list_1;

	// Token: 0x04002720 RID: 10016
	private int int_0;

	// Token: 0x04002721 RID: 10017
	private const double double_4 = 0.06496875;

	// Token: 0x04002722 RID: 10018
	private const double double_5 = 0.0084375;

	// Token: 0x04002723 RID: 10019
	private const double double_6 = 0.031640625000000006;

	// Token: 0x04002724 RID: 10020
	private const double double_7 = 0.037546875;

	// Token: 0x020006F3 RID: 1779
	[Serializable]
	public sealed class GClass961
	{
		// Token: 0x060034B3 RID: 13491 RVA: 0x000271DA File Offset: 0x000253DA
		internal bool method_0(GClass1162 gclass1162_0)
		{
			return !gclass1162_0.bool_0;
		}

		// Token: 0x060034B4 RID: 13492 RVA: 0x0000BCE6 File Offset: 0x00009EE6
		internal double method_1(double double_0)
		{
			return double_0;
		}

		// Token: 0x04002725 RID: 10021
		public static readonly GClass1134.GClass961 instance = new GClass1134.GClass961();

		// Token: 0x04002726 RID: 10022
		public static Func<GClass1162, bool> func;

		// Token: 0x04002727 RID: 10023
		public static Func<double, double> func2;
	}
}
