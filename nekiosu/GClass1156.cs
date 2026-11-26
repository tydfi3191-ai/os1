using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200073A RID: 1850
[Attribute2]
public abstract class GClass1156 : GClass1155
{
	// Token: 0x06003664 RID: 13924 RVA: 0x00028079 File Offset: 0x00026279
	protected GClass1156(GEnum148 genum148_1) : base(genum148_1)
	{
	}

	// Token: 0x06003665 RID: 13925 RVA: 0x00027299 File Offset: 0x00025499
	protected virtual double GetHarmonicScale()
	{
		return 1.0;
	}

	// Token: 0x06003666 RID: 13926 RVA: 0x00028082 File Offset: 0x00026282
	protected virtual double GetIndexExponent()
	{
		return 0.9;
	}

	// Token: 0x06003667 RID: 13927
	protected abstract double CalculateObjectStrain(GClass1142 gclass1142_0);

	// Token: 0x06003668 RID: 13928 RVA: 0x0002808D File Offset: 0x0002628D
	protected sealed override double StrainValueAt(GClass1142 gclass1142_0)
	{
		return this.CalculateObjectStrain(gclass1142_0);
	}

	// Token: 0x06003669 RID: 13929 RVA: 0x0000BCE6 File Offset: 0x00009EE6
	protected virtual List<double> PreprocessValues(List<double> list_1)
	{
		return list_1;
	}

	// Token: 0x0600366A RID: 13930 RVA: 0x0016BD8C File Offset: 0x00169F8C
	public override double DifficultyValue()
	{
		if (this.list_0.Count == 0)
		{
			return 0.0;
		}
		List<double> list = this.list_0;
		if (list.Count == 0)
		{
			return 0.0;
		}
		list = this.PreprocessValues(list);
		double num = 0.0;
		int num2 = 0;
		this.double_0 = 0.0;
		foreach (double num3 in from double_0 in list.OrderByDescending(new Func<double, double>(GClass1156.GClass987.instance.method_0))
		where double_0 > 0.0
		select double_0)
		{
			double num4 = (1.0 + this.GetHarmonicScale() / (double)(1 + num2)) / (GClass1147.smethod_10((double)num2, this.GetIndexExponent()) + 1.0 + this.GetHarmonicScale() / (double)(1 + num2));
			this.double_0 += num4;
			num += num3 * num4;
			num2++;
		}
		return num;
	}

	// Token: 0x0600366B RID: 13931 RVA: 0x00028096 File Offset: 0x00026296
	public virtual double CountTopWeightedObjectDifficulties(double double_1)
	{
		return this.method_2(this.list_0, double_1, 0.88, 10.0);
	}

	// Token: 0x0600366C RID: 13932 RVA: 0x0016BEB4 File Offset: 0x0016A0B4
	protected double method_2(List<double> list_1, double double_1, double double_2, double double_3)
	{
		if (list_1.Count != 0)
		{
			if (this.double_0 != 0.0)
			{
				double num = double_1 / this.double_0;
				if (num == 0.0)
				{
					return 0.0;
				}
				double num2 = 0.0;
				foreach (double num3 in list_1)
				{
					num2 += GClass1147.smethod_2(num3 / num, double_2, double_3, 1.1);
				}
				return num2;
			}
		}
		return 0.0;
	}

	// Token: 0x0600366D RID: 13933 RVA: 0x000280B7 File Offset: 0x000262B7
	public static double smethod_0(double double_1)
	{
		return 4.0 * GClass1147.smethod_11(double_1, 3);
	}

	// Token: 0x04002886 RID: 10374
	protected double double_0;

	// Token: 0x0200073B RID: 1851
	[Attribute2]
	[Serializable]
	public sealed class GClass987
	{
		// Token: 0x0600366E RID: 13934 RVA: 0x0000BCE6 File Offset: 0x00009EE6
		internal double method_0(double double_0)
		{
			return double_0;
		}

		// Token: 0x04002887 RID: 10375
		public static readonly GClass1156.GClass987 instance = new GClass1156.GClass987();

		// Token: 0x04002888 RID: 10376
		public static Func<double, double> func;

		// Token: 0x04002889 RID: 10377
		public static Func<double, bool> func2;
	}
}
