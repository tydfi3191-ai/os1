using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x02000864 RID: 2148
public abstract class GClass1161 : GClass1155
{
	// Token: 0x06003E32 RID: 15922 RVA: 0x0002C9F0 File Offset: 0x0002ABF0
	protected GClass1161(GEnum148 genum148_1) : base(genum148_1)
	{
	}

	// Token: 0x06003E33 RID: 15923 RVA: 0x00028082 File Offset: 0x00026282
	protected virtual double GetDecayWeight()
	{
		return 0.9;
	}

	// Token: 0x06003E34 RID: 15924 RVA: 0x0002C84C File Offset: 0x0002AA4C
	protected virtual int GetSectionLength()
	{
		return 400;
	}

	// Token: 0x06003E35 RID: 15925
	protected abstract double StrainValueOf(GClass1142 gclass1142_0);

	// Token: 0x06003E36 RID: 15926 RVA: 0x00197B24 File Offset: 0x00195D24
	protected sealed override double StrainValueAt(GClass1142 gclass1142_0)
	{
		if (gclass1142_0.int_0 == 0)
		{
			this.double_1 = Math.Ceiling(gclass1142_0.double_1 / (double)this.GetSectionLength()) * (double)this.GetSectionLength();
		}
		while (gclass1142_0.double_1 > this.double_1)
		{
			this.method_3();
			this.method_4(this.double_1, gclass1142_0);
			this.double_1 += (double)this.GetSectionLength();
		}
		double num = this.StrainValueOf(gclass1142_0);
		this.double_0 = Math.Max(num, this.double_0);
		return num;
	}

	// Token: 0x06003E37 RID: 15927 RVA: 0x00197BAC File Offset: 0x00195DAC
	public double method_2(double double_2)
	{
		GClass1161.GClass1173 gclass = new GClass1161.GClass1173();
		if (this.list_0.Count == 0)
		{
			return 0.0;
		}
		gclass.double_0 = double_2 * (1.0 - this.GetDecayWeight());
		if (gclass.double_0 == 0.0)
		{
			return (double)this.list_0.Count;
		}
		return this.list_0.Sum(new Func<double, double>(gclass.method_0));
	}

	// Token: 0x06003E38 RID: 15928 RVA: 0x0002CA04 File Offset: 0x0002AC04
	private void method_3()
	{
		this.list_1.Add(this.double_0);
	}

	// Token: 0x06003E39 RID: 15929 RVA: 0x0002CA17 File Offset: 0x0002AC17
	private void method_4(double double_2, GClass1142 gclass1142_0)
	{
		this.double_0 = this.CalculateInitialStrain(double_2, gclass1142_0);
	}

	// Token: 0x06003E3A RID: 15930
	protected abstract double CalculateInitialStrain(double double_2, GClass1142 gclass1142_0);

	// Token: 0x06003E3B RID: 15931 RVA: 0x0002CA27 File Offset: 0x0002AC27
	public IEnumerable<double> method_5()
	{
		List<double> list = this.list_1.ToList<double>();
		list.Add(this.double_0);
		return list;
	}

	// Token: 0x06003E3C RID: 15932 RVA: 0x00197C24 File Offset: 0x00195E24
	public override double DifficultyValue()
	{
		double num = 0.0;
		double num2 = 1.0;
		foreach (double num3 in this.method_5().Where(new Func<double, bool>(GClass1161.GClass1172.instance.method_0)).OrderByDescending(new Func<double, double>(GClass1161.GClass1172.instance.method_1)))
		{
			num += num3 * num2;
			num2 *= this.GetDecayWeight();
		}
		return num;
	}

	// Token: 0x04002D91 RID: 11665
	private double double_0;

	// Token: 0x04002D92 RID: 11666
	private double double_1;

	// Token: 0x04002D93 RID: 11667
	private readonly List<double> list_1 = new List<double>();

	// Token: 0x02000865 RID: 2149
	[Serializable]
	public sealed class GClass1172
	{
		// Token: 0x06003E3D RID: 15933 RVA: 0x000280E2 File Offset: 0x000262E2
		internal bool method_0(double double_0)
		{
			return double_0 > 0.0;
		}

		// Token: 0x06003E3E RID: 15934 RVA: 0x0000BCE6 File Offset: 0x00009EE6
		internal double method_1(double double_0)
		{
			return double_0;
		}

		// Token: 0x04002D94 RID: 11668
		public static readonly GClass1161.GClass1172 instance = new GClass1161.GClass1172();

		// Token: 0x04002D95 RID: 11669
		public static Func<double, bool> func;

		// Token: 0x04002D96 RID: 11670
		public static Func<double, double> func2;
	}

	// Token: 0x02000866 RID: 2150
	public sealed class GClass1173
	{
		// Token: 0x06003E41 RID: 15937 RVA: 0x0002CA4C File Offset: 0x0002AC4C
		internal double method_0(double double_1)
		{
			return 1.1 / (1.0 + Math.Exp(-10.0 * (double_1 / this.double_0 - 0.88)));
		}

		// Token: 0x04002D97 RID: 11671
		public double double_0;
	}
}
