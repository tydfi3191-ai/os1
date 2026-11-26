using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200074F RID: 1871
[Attribute2]
public sealed class GClass1157 : GClass1156
{
	// Token: 0x06003700 RID: 14080 RVA: 0x0002866B File Offset: 0x0002686B
	public GClass1157(GEnum148 genum148_1) : base(genum148_1)
	{
		this.bool_0 = ((this.genum148_0 & GEnum148.Hidden) > GEnum148.None);
	}

	// Token: 0x06003701 RID: 14081 RVA: 0x00028690 File Offset: 0x00026890
	private double method_3(double double_2)
	{
		return GClass1147.smethod_10(0.8, double_2 / 1000.0);
	}

	// Token: 0x06003702 RID: 14082 RVA: 0x0016F4A8 File Offset: 0x0016D6A8
	protected override double CalculateObjectStrain(GClass1142 gclass1142_0)
	{
		this.list_1.Add(gclass1142_0);
		double num = this.method_3(gclass1142_0.double_0);
		this.double_1 *= num;
		this.double_1 += this.method_4(gclass1142_0) * (1.0 - num) * 2.5;
		return this.double_1;
	}

	// Token: 0x06003703 RID: 14083 RVA: 0x0016F50C File Offset: 0x0016D70C
	private double method_4(GClass1142 gclass1142_0)
	{
		double num = GClass982.smethod_0(gclass1142_0, this.bool_0);
		if ((this.genum148_0 & GEnum148.TouchDevice) > GEnum148.None)
		{
			num = GClass1147.smethod_10(num, 0.89);
		}
		if ((this.genum148_0 & GEnum148.Relax) > GEnum148.None)
		{
			num *= 0.4;
		}
		if ((this.genum148_0 & GEnum148.Relax2) > GEnum148.None)
		{
			num *= 0.1;
		}
		return num * (0.825 + GClass1147.smethod_10(Math.Max(0.0, ((GClass1143)gclass1142_0).method_33()), 2.2) / 1125.0);
	}

	// Token: 0x06003704 RID: 14084 RVA: 0x0016F5B4 File Offset: 0x0016D7B4
	protected override List<double> PreprocessValues(List<double> list_2)
	{
		list_2 = (from double_0 in list_2
		where double_0 > 0.0
		select double_0).ToList<double>();
		int num = this.method_5();
		for (int i = 0; i < Math.Min(list_2.Count, num); i++)
		{
			double double_ = Math.Log10(GClass1614.smethod_16(1.0, 10.0, GClass1614.smethod_19((double)i / (double)num, 0.0, 1.0)));
			List<double> list = list_2;
			int index = i;
			list[index] *= GClass1614.smethod_16(0.0, 1.0, double_);
		}
		return list_2;
	}

	// Token: 0x06003705 RID: 14085 RVA: 0x000286AB File Offset: 0x000268AB
	public override double CountTopWeightedObjectDifficulties(double double_2)
	{
		return base.method_2(this.list_0, double_2, 1.15, 5.0);
	}

	// Token: 0x06003706 RID: 14086 RVA: 0x0016F674 File Offset: 0x0016D874
	private int method_5()
	{
		if (this.list_1.Count == 0)
		{
			return 0;
		}
		double num = this.list_1.First<GClass1142>().double_1 + 60000.0;
		int num2 = 0;
		using (List<GClass1142>.Enumerator enumerator = this.list_1.GetEnumerator())
		{
			while (enumerator.MoveNext() && enumerator.Current.double_1 <= num)
			{
				num2++;
			}
		}
		return num2;
	}

	// Token: 0x040028EC RID: 10476
	private readonly List<GClass1142> list_1 = new List<GClass1142>();

	// Token: 0x040028ED RID: 10477
	private readonly bool bool_0;

	// Token: 0x040028EE RID: 10478
	private double double_1;

	// Token: 0x02000750 RID: 1872
	[Attribute2]
	[Serializable]
	public sealed class GClass995
	{
		// Token: 0x040028EF RID: 10479
		public static readonly GClass1157.GClass995 instance = new GClass1157.GClass995();

		// Token: 0x040028F0 RID: 10480
		public static Func<double, bool> func;
	}
}
