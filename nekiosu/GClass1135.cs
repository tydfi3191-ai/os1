using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200073E RID: 1854
[Attribute2]
public sealed class GClass1135 : GClass1133
{
	// Token: 0x06003675 RID: 13941 RVA: 0x00028116 File Offset: 0x00026316
	public GClass1135(GClass1051 gclass1051_1) : base(gclass1051_1)
	{
	}

	// Token: 0x06003676 RID: 13942 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override GEnum149 GetPlayMode()
	{
		return GEnum149.Osu;
	}

	// Token: 0x06003677 RID: 13943 RVA: 0x00028126 File Offset: 0x00026326
	private static GEnum148 smethod_5()
	{
		return GEnum148.Easy | GEnum148.Hidden | GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.HalfTime | GEnum148.Flashlight;
	}

	// Token: 0x06003678 RID: 13944 RVA: 0x0016BF68 File Offset: 0x0016A168
	public override GClass1148[] GetModOptions()
	{
		return new GClass1148[]
		{
			new GClass1150(GEnum148.HalfTime),
			new GClass1150(GEnum148.DoubleTime),
			new GClass1150(GEnum148.Easy),
			new GClass1150(GEnum148.HardRock),
			new GClass1150(GEnum148.Flashlight),
			new GClass1150(GEnum148.Hidden)
		};
	}

	// Token: 0x06003679 RID: 13945 RVA: 0x0002812D File Offset: 0x0002632D
	public static GEnum148 smethod_6(GEnum148 genum148_0)
	{
		return GClass1135.smethod_5() & genum148_0;
	}

	// Token: 0x0600367A RID: 13946 RVA: 0x00028136 File Offset: 0x00026336
	internal override GClass1095 CreateHitObjectManager()
	{
		return new GClass1097(false);
	}

	// Token: 0x0600367B RID: 13947 RVA: 0x0002813E File Offset: 0x0002633E
	protected override bool RequiresReload(GEnum148 genum148_0)
	{
		return ((this.gclass1095_0.gclass615_0 ^ genum148_0) & (GEnum148.Easy | GEnum148.HardRock)) > GEnum148.None;
	}

	// Token: 0x0600367C RID: 13948 RVA: 0x0016BFBC File Offset: 0x0016A1BC
	protected override void ProcessHitObjects()
	{
		foreach (GClass1056 gclass in this.list_0)
		{
			GClass1058 gclass2 = gclass as GClass1058;
			GClass1058 gclass3;
			if (gclass2 == null)
			{
				gclass3 = gclass2;
				if (gclass2 != null)
				{
					goto IL_31;
				}
			}
			else
			{
				gclass2.RebuildPathAndTiming(false);
				gclass3 = gclass2;
				if (gclass2 != null)
				{
					goto IL_31;
				}
			}
			continue;
			IL_31:
			gclass3.GenerateSliderEvents();
		}
	}

	// Token: 0x0600367D RID: 13949 RVA: 0x0016C028 File Offset: 0x0016A228
	protected override double Calculate(Dictionary<string, string> dictionary_0)
	{
		GClass1129 gclass = (GClass1129)base.method_10();
		this.gclass1129_0 = gclass;
		if (this.bool_1)
		{
			this.method_11(gclass);
		}
		if (dictionary_0 != null)
		{
			dictionary_0.Add("Strain", gclass.double_0.ToString("0.00", GClass1187.numberFormatInfo_0));
			dictionary_0.Add("Hit window 300", ((double)this.gclass1095_0.int_3 / this.double_0).ToString("0.00", GClass1187.numberFormatInfo_0));
		}
		return gclass.double_0;
	}

	// Token: 0x0600367E RID: 13950 RVA: 0x0016C0B0 File Offset: 0x0016A2B0
	private void method_11(GClass1129 gclass1129_1)
	{
		gclass1129_1.genum152_0 = this.genum152_0;
		if (this.list_1 != null)
		{
			foreach (KeyValuePair<double, GClass1129> keyValuePair in this.list_1)
			{
				keyValuePair.Value.genum152_0 = this.genum152_0;
			}
		}
		GEnum148 genum = this.gclass1095_0.gclass615_0;
		if (this.genum152_0 != GEnum152.Akatsuki || !Class95.smethod_0(genum))
		{
			return;
		}
		bool bool_ = this.gclass1095_0.gclass1116_0 != null && this.gclass1095_0.gclass1116_0.FlipsHorizontally;
		bool flag = (genum & GEnum148.HardRock) > GEnum148.None;
		GClass984[] array = GClass985.smethod_21(this.gclass1051_0.method_47(this.gclass1051_0.string_16), genum, this.gclass1118_0, this.double_0, this.gclass1095_0.RandomLayoutForDifficulty, bool_, flag, this.list_1 != null);
		if (array == null)
		{
			return;
		}
		gclass1129_1.gclass984_0 = array[array.Length - 1];
		if (this.list_1 != null)
		{
			foreach (KeyValuePair<double, GClass1129> keyValuePair2 in this.list_1)
			{
				keyValuePair2.Value.gclass984_0 = array[Math.Max(0, Math.Min(array.Length - 1, keyValuePair2.Value.int_5))];
			}
		}
	}

	// Token: 0x0600367F RID: 13951 RVA: 0x0016C238 File Offset: 0x0016A438
	protected override GClass1127 CreateDifficultyAttributes(GClass1155[] gclass1155_0)
	{
		if (this.list_0.Count == 0)
		{
			return new GClass1129
			{
				genum148_0 = this.gclass1095_0.gclass615_0
			};
		}
		GClass1160 gclass = gclass1155_0.OfType<GClass1160>().Single((GClass1160 gclass1160_0) => gclass1160_0.bool_0);
		GClass1158 gclass2 = gclass1155_0.OfType<GClass1158>().Single<GClass1158>();
		GClass1163 gclass3 = gclass1155_0.OfType<GClass1163>().SingleOrDefault<GClass1163>();
		GClass1157 gclass4 = gclass1155_0.OfType<GClass1157>().Single<GClass1157>();
		double double_ = gclass.DifficultyValue();
		double num = gclass2.DifficultyValue();
		double num2 = gclass4.DifficultyValue();
		double num3 = this.method_14(double_);
		double num4 = this.method_15(num);
		double num5 = this.method_15(num2);
		double num6 = 0.0;
		if (gclass3 != null)
		{
			num6 = this.method_15(gclass3.DifficultyValue());
		}
		double num7 = GClass1135.smethod_10(num3);
		double num8 = GClass1156.smethod_0(num4);
		double double_2 = GClass1156.smethod_0(num5);
		double double_3 = GClass1163.smethod_0(num6);
		double num9 = GClass1135.smethod_11(double_2, double_3);
		double double_4 = GClass1135.smethod_12(GClass1147.smethod_4(1.1, new double[]
		{
			num7,
			num8,
			num9
		}));
		GClass1129 gclass5 = new GClass1129
		{
			double_0 = double_4,
			genum148_0 = this.gclass1095_0.gclass615_0
		};
		if (this.bool_1)
		{
			this.method_13(gclass5, gclass1155_0, gclass, gclass2, gclass4, double_, num, num2, num3, num4, num5, (gclass3 != null) ? new double?(num6) : null);
		}
		return gclass5;
	}

	// Token: 0x06003680 RID: 13952 RVA: 0x0016C3C4 File Offset: 0x0016A5C4
	protected override void OnObjectProcessed(GClass1142 gclass1142_0, GClass1155[] gclass1155_0)
	{
		if (this.list_1 == null)
		{
			return;
		}
		if (this.list_1.Count == 0)
		{
			this.int_1 = 0;
		}
		while (this.int_1 < this.list_0.Count && this.list_0[this.int_1].int_0 <= gclass1142_0.gclass1056_0.int_0)
		{
			this.int_1++;
		}
		base.method_7();
		this.int_0 = this.int_1;
		try
		{
			GClass1129 gclass = (GClass1129)this.CreateDifficultyAttributes(gclass1155_0);
			gclass.gclass1155_0 = null;
			gclass.int_5 = this.int_1;
			this.list_1.Add(new KeyValuePair<double, GClass1129>((double)gclass1142_0.gclass1056_0.int_1, gclass));
		}
		finally
		{
			this.int_0 = -1;
		}
	}

	// Token: 0x06003681 RID: 13953 RVA: 0x00028158 File Offset: 0x00026358
	private int method_12()
	{
		if (this.int_0 >= 0)
		{
			return Math.Min(this.int_0, this.list_0.Count);
		}
		return this.list_0.Count;
	}

	// Token: 0x06003682 RID: 13954 RVA: 0x0016C4A0 File Offset: 0x0016A6A0
	internal static int smethod_7(List<GClass1056> list_2)
	{
		int num = 0;
		foreach (GClass1056 gclass1056_ in list_2)
		{
			num += GClass1135.smethod_8(gclass1056_);
		}
		return num;
	}

	// Token: 0x06003683 RID: 13955 RVA: 0x0016C4F4 File Offset: 0x0016A6F4
	private static int smethod_8(GClass1056 gclass1056_0)
	{
		GClass1058 gclass = gclass1056_0 as GClass1058;
		if (gclass == null)
		{
			return 1;
		}
		return 1 + gclass.list_9.Count;
	}

	// Token: 0x06003684 RID: 13956 RVA: 0x0016C51C File Offset: 0x0016A71C
	private void method_13(GClass1129 gclass1129_1, GClass1155[] gclass1155_0, GClass1160 gclass1160_0, GClass1158 gclass1158_0, GClass1157 gclass1157_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double? nullable_2)
	{
		GClass1160 gclass = gclass1155_0.OfType<GClass1160>().First((GClass1160 gclass1160_0) => !gclass1160_0.bool_0);
		double num = gclass.DifficultyValue();
		double num2 = this.method_14(num);
		gclass1129_1.double_1 = double_4;
		gclass1129_1.double_3 = double_5;
		gclass1129_1.double_5 = double_6;
		gclass1129_1.nullable_0 = nullable_2;
		gclass1129_1.double_6 = ((double_1 > 0.0) ? (num2 / double_4) : 1.0);
		gclass1129_1.double_7 = gclass1160_.method_5(double_1);
		gclass1129_1.double_8 = gclass1158_0.CountTopWeightedObjectDifficulties(double_2);
		gclass1129_1.double_9 = gclass1157_0.CountTopWeightedObjectDifficulties(double_3);
		gclass1129_1.double_4 = gclass1158_0.method_4();
		gclass1129_1.double_2 = gclass1160_.method_8();
		double num3 = gclass.method_9(num);
		double num4 = gclass.method_5(num);
		gclass1129_1.double_10 = num3 / Math.Max(1.0, num4 - num3);
		double num5 = gclass1158_0.method_5(double_2);
		gclass1129_1.double_11 = num5 / Math.Max(1.0, gclass1129_1.double_8 - num5);
		double num6 = (double)this.gclass1051_0.method_14();
		int num7 = 0;
		int num8 = 0;
		long num9 = 0L;
		int num10 = 0;
		int num11 = 0;
		double num12 = 0.0;
		int num13 = this.method_12();
		for (int i = 0; i < num13; i++)
		{
			GClass1056 gclass2 = this.list_0[i];
			num8 += GClass1135.smethod_8(gclass2);
			GClass1058 gclass3 = gclass2 as GClass1058;
			if (gclass3 != null)
			{
				int num14 = 0;
				int num15 = 0;
				foreach (GClass1105 gclass4 in gclass3.method_22())
				{
					if (gclass4 is GClass1110)
					{
						num14++;
					}
					else if (gclass4 is GClass1108)
					{
						num15++;
					}
				}
				gclass1129_1.int_3++;
				num10 += 2 + num15;
				num11 += num14;
				num7 += 2 + num15 + num14;
				num9 += (long)((int)((double)Math.Max(0, num7 - 1) * (12.0 * num6)));
			}
			else
			{
				if (gclass2.HasObjectType(GEnum165.Spinner))
				{
					gclass1129_1.int_4++;
					num12 += GClass1135.smethod_9((double)(gclass2.int_1 - gclass2.int_0) / 1000.0);
				}
				else
				{
					gclass1129_1.int_2++;
				}
				num9 += (long)((int)((double)Math.Max(0, num7 - 1) * (12.0 * num6)));
				num7++;
			}
		}
		gclass1129_1.int_0 = num7;
		gclass1129_1.int_1 = num8;
		gclass1129_1.double_14 = (double)num9;
		gclass1129_1.double_13 = num6;
		gclass1129_1.double_12 = ((num13 > 0) ? (((double)num10 * 30.0 + (double)num11 * 10.0 + num12) / (double)num13) : 0.0);
		double double_7 = (double)this.gclass1095_0.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3);
		gclass1129_1.double_18 = this.double_0;
		gclass1129_1.double_15 = (Math.Floor(this.gclass1095_0.GetDifficultyRange(double_7, 80.0, 50.0, 20.0)) - 0.5) / this.double_0;
		gclass1129_1.double_16 = (Math.Floor(this.gclass1095_0.GetDifficultyRange(double_7, 140.0, 100.0, 60.0)) - 0.5) / this.double_0;
		gclass1129_1.double_17 = (Math.Floor(this.gclass1095_0.GetDifficultyRange(double_7, 200.0, 150.0, 100.0)) - 0.5) / this.double_0;
		gclass1129_1.bool_0 = true;
	}

	// Token: 0x06003685 RID: 13957 RVA: 0x0016C930 File Offset: 0x0016AB30
	private static double smethod_9(double double_1)
	{
		int num = (int)(double_1 * 7.95 * 2.0);
		int num2 = (int)(double_1 * 3.0) + 3;
		int num3 = num / 2;
		int num4 = Math.Max(0, (num - num2) / 2 - num3 / 2);
		return 100.0 * (double)num3 + 1000.0 * (double)num4;
	}

	// Token: 0x06003686 RID: 13958 RVA: 0x000280B7 File Offset: 0x000262B7
	private static double smethod_10(double double_1)
	{
		return 4.0 * GClass1147.smethod_11(double_1, 3);
	}

	// Token: 0x06003687 RID: 13959 RVA: 0x0016C990 File Offset: 0x0016AB90
	private static double smethod_11(double double_1, double double_2)
	{
		if (double_1 <= 0.0)
		{
			return double_2;
		}
		if (double_2 <= 0.0)
		{
			return double_1;
		}
		return GClass1147.smethod_4(1.1, new double[]
		{
			double_1,
			double_2 * GClass1614.smethod_19(double_2 / double_1, 0.25, 1.0)
		});
	}

	// Token: 0x06003688 RID: 13960 RVA: 0x00028185 File Offset: 0x00026385
	private double method_14(double double_1)
	{
		return GClass1147.smethod_10(double_1, 0.63) * 0.02275;
	}

	// Token: 0x06003689 RID: 13961 RVA: 0x000281A0 File Offset: 0x000263A0
	private double method_15(double double_1)
	{
		return Math.Sqrt(double_1) * 0.0675;
	}

	// Token: 0x0600368A RID: 13962 RVA: 0x000281B2 File Offset: 0x000263B2
	private static double smethod_12(double double_1)
	{
		return GClass1147.smethod_12(double_1 * 1.12);
	}

	// Token: 0x0600368B RID: 13963 RVA: 0x0016C9F0 File Offset: 0x0016ABF0
	protected override IEnumerable<GClass1142> CreateDifficultyHitObjects()
	{
		List<GClass1142> list = new List<GClass1142>(this.list_0.Count);
		double double_ = Math.Floor(this.gclass1095_0.GetDifficultyRange((double)this.gclass1095_0.method_13(GEnum170.OverallDifficulty, this.gclass1051_0.float_3), 80.0, 50.0, 20.0)) - 0.5;
		int num = this.gclass1095_0.IsInfiniteApproach ? 13800 : this.gclass1095_0.int_0;
		for (int i = 1; i < this.list_0.Count; i++)
		{
			list.Add(new GClass1143(this.list_0[i], this.list_0[i - 1], this.double_0, double_, this.gclass1095_0.float_0, num, list.Count, list));
		}
		return list;
	}

	// Token: 0x0600368C RID: 13964 RVA: 0x0016CAD4 File Offset: 0x0016ACD4
	protected override GClass1155[] CreateSkills(GEnum148 genum148_0)
	{
		List<GClass1155> list = new List<GClass1155>
		{
			new GClass1160(genum148_0, true),
			new GClass1158(genum148_0),
			new GClass1157(genum148_0)
		};
		if ((genum148_0 & GEnum148.Flashlight) > GEnum148.None)
		{
			list.Add(new GClass1163(genum148_0, this.list_0.Count));
		}
		if (this.bool_1)
		{
			list.Add(new GClass1160(genum148_0, false));
		}
		return list.ToArray();
	}

	// Token: 0x040028A8 RID: 10408
	internal GEnum152 genum152_0;

	// Token: 0x040028A9 RID: 10409
	internal bool bool_1;

	// Token: 0x040028AA RID: 10410
	internal List<KeyValuePair<double, GClass1129>> list_1;

	// Token: 0x040028AB RID: 10411
	private int int_0 = -1;

	// Token: 0x040028AC RID: 10412
	private int int_1;

	// Token: 0x040028AD RID: 10413
	internal GClass1129 gclass1129_0;

	// Token: 0x0200073F RID: 1855
	[Attribute2]
	[Serializable]
	public sealed class GClass988
	{
		// Token: 0x040028AE RID: 10414
		public static readonly GClass1135.GClass988 instance = new GClass1135.GClass988();

		// Token: 0x040028AF RID: 10415
		public static Func<GClass1160, bool> func;
	}
}
