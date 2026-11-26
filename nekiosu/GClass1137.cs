using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020007DD RID: 2013
public sealed class GClass1137 : GClass1133
{
	// Token: 0x06003A83 RID: 14979 RVA: 0x0002715C File Offset: 0x0002535C
	public GClass1137(GClass1051 gclass1051_1) : base(gclass1051_1)
	{
	}

	// Token: 0x06003A84 RID: 14980 RVA: 0x0000A863 File Offset: 0x00008A63
	protected override GEnum149 GetPlayMode()
	{
		return GEnum149.CatchTheBeat;
	}

	// Token: 0x06003A85 RID: 14981 RVA: 0x0002999A File Offset: 0x00027B9A
	public override GClass1148[] GetModOptions()
	{
		return new GClass1148[]
		{
			new GClass1150(GEnum148.DoubleTime),
			new GClass1150(GEnum148.HalfTime),
			new GClass1150(GEnum148.Easy),
			new GClass1150(GEnum148.HardRock)
		};
	}

	// Token: 0x06003A86 RID: 14982 RVA: 0x00027197 File Offset: 0x00025397
	public static GEnum148 smethod_5()
	{
		return GEnum148.Easy | GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.HalfTime;
	}

	// Token: 0x06003A87 RID: 14983 RVA: 0x0002A54E File Offset: 0x0002874E
	internal override GClass1095 CreateHitObjectManager()
	{
		return new GClass1100(false);
	}

	// Token: 0x06003A88 RID: 14984 RVA: 0x00185058 File Offset: 0x00183258
	protected override double Calculate(Dictionary<string, string> dictionary_0)
	{
		this.gclass1131_0 = null;
		GClass1116 gclass1116_ = this.gclass1116_0;
		GClass1131 gclass = (((gclass1116_ != null) ? gclass1116_.gclass1115_0 : null) == null) ? this.method_11() : null;
		if (gclass == null)
		{
			List<KeyValuePair<double, GClass1131>> list = this.list_1;
			if (list != null)
			{
				list.Clear();
			}
			gclass = (GClass1131)base.method_10();
			gclass.int_0 = this.list_0.Count((GClass1056 gclass1056_0) => !(gclass1056_0 is GClass1073) && !(gclass1056_0 is GClass1075));
			gclass.double_1 = GClass1095.smethod_7((double)this.gclass1095_0.method_13(GEnum170.ApproachRate, this.gclass1051_0.float_0), 1.4, this.gclass1095_0.gclass615_0);
			gclass.double_2 = this.double_0;
			gclass.int_3 = this.list_0.Count((GClass1056 gclass1056_0) => gclass1056_0 is GClass1075);
			gclass.int_2 = this.list_0.Count((GClass1056 gclass1056_0) => gclass1056_0 is GClass1074 && !(gclass1056_0 is GClass1075));
			gclass.int_1 = gclass.int_0 - gclass.int_2;
		}
		this.gclass1131_0 = gclass;
		if (dictionary_0 != null)
		{
			dictionary_0.Add("Aim", gclass.double_0.ToString("0.00", GClass1187.numberFormatInfo_0));
			double num = (double)this.gclass1095_0.int_0 / this.double_0;
			dictionary_0.Add("AR", ((num > 1200.0) ? ((0.0 - (num - 1800.0)) / 120.0) : ((0.0 - (num - 1200.0)) / 150.0 + 5.0)).ToString("0.00", GClass1187.numberFormatInfo_0));
			dictionary_0.Add("Max combo", this.list_0.Count.ToString(GClass1187.numberFormatInfo_0));
		}
		return gclass.double_0;
	}

	// Token: 0x06003A89 RID: 14985 RVA: 0x00185278 File Offset: 0x00183478
	private GClass1131 method_11()
	{
		GClass1131 result;
		try
		{
			List<KeyValuePair<double, GClass1131>> list = this.list_1;
			if (list != null)
			{
				list.Clear();
			}
			List<KeyValuePair<double, double>> list2 = (this.class117_0 != null) ? new List<KeyValuePair<double, double>>() : null;
			byte[] byte_ = this.gclass1051_0.method_47(this.gclass1051_0.string_16);
			GEnum148 genum148_ = this.gclass1095_0.gclass615_0;
			GClass1118 gclass1118_ = this.gclass1118_0;
			double double_ = this.double_0;
			GClass1116 gclass1116_ = this.gclass1116_0;
			GClass1131 gclass = Class108.smethod_0(byte_, genum148_, gclass1118_, double_, gclass1116_ != null && gclass1116_.nullable_0 != null, this.list_1, null, list2);
			if (list2 != null && gclass != null && this.list_0 != null && this.list_0.Count > 0)
			{
				this.class117_0.list_0.Clear();
				this.class117_0.list_1.Clear();
				this.class117_0.list_0.AddRange(from keyValuePair_0 in list2
				select keyValuePair_0.Key);
				this.class117_0.list_1.Add((from keyValuePair_0 in list2
				select keyValuePair_0.Value).ToArray<double>());
				this.class117_0.double_0 = (double)this.list_0.Min((GClass1056 gclass1056_0) => gclass1056_0.int_0);
				this.class117_0.double_1 = (double)this.list_0.Max((GClass1056 gclass1056_0) => gclass1056_0.int_1);
				this.class117_0.double_2 = this.double_0;
			}
			result = gclass;
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "lazer's osu!catch difficulty for " + this.gclass1051_0.string_16, GEnum206.Runtime);
			result = null;
		}
		return result;
	}

	// Token: 0x06003A8A RID: 14986 RVA: 0x0002A556 File Offset: 0x00028756
	protected override GClass1155[] CreateSkills(GEnum148 genum148_0)
	{
		return new GClass1155[]
		{
			new GClass1169(genum148_0)
		};
	}

	// Token: 0x06003A8B RID: 14987 RVA: 0x00185474 File Offset: 0x00183674
	protected override GClass1127 CreateDifficultyAttributes(GClass1155[] gclass1155_0)
	{
		if (this.list_0.Count == 0)
		{
			return new GClass1131
			{
				genum148_0 = this.gclass1095_0.gclass615_0
			};
		}
		return new GClass1131
		{
			double_0 = Math.Sqrt(gclass1155_0.OfType<GClass1169>().Single<GClass1169>().DifficultyValue()) * 4.59,
			genum148_0 = this.gclass1095_0.gclass615_0
		};
	}

	// Token: 0x06003A8C RID: 14988 RVA: 0x0002813E File Offset: 0x0002633E
	protected override bool RequiresReload(GEnum148 genum148_0)
	{
		return ((this.gclass1095_0.gclass615_0 ^ genum148_0) & (GEnum148.Easy | GEnum148.HardRock)) > GEnum148.None;
	}

	// Token: 0x06003A8D RID: 14989 RVA: 0x001854EC File Offset: 0x001836EC
	protected override IEnumerable<GClass1142> CreateDifficultyHitObjects()
	{
		GClass1056 gclass = null;
		List<GClass1142> list = new List<GClass1142>(this.list_0.Count);
		float num = 305f / GClass1187.gclass1387_0.method_8() * this.gclass1095_0.float_2 * 0.7f;
		((GClass1100)this.gclass1095_0).method_64(num);
		float num2 = num * 0.5f;
		num2 *= 0.8f;
		num2 *= 1f - Math.Max(0f, this.gclass1095_0.method_13(GEnum170.CircleSize, this.gclass1051_0.float_1) - 5.5f) * 0.0625f;
		foreach (GClass1056 gclass2 in this.list_0)
		{
			if (!(gclass2 is GClass1073) && !(gclass2 is GClass1075))
			{
				if (gclass != null)
				{
					list.Add(new GClass1145(gclass2, gclass, this.double_0, num2, list, list.Count));
				}
				gclass = gclass2;
			}
		}
		return list;
	}

	// Token: 0x04002B1D RID: 11037
	internal GClass1131 gclass1131_0;

	// Token: 0x04002B1E RID: 11038
	internal List<KeyValuePair<double, GClass1131>> list_1;
}
