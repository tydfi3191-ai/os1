using System;
using System.Collections.Generic;

// Token: 0x02000752 RID: 1874
[Attribute2]
public abstract class GClass1159 : GClass1155
{
	// Token: 0x0600370C RID: 14092 RVA: 0x0016F6FC File Offset: 0x0016D8FC
	protected GClass1159(GEnum148 genum148_1, double double_6 = 0.9, int int_1 = 400) : base(genum148_1)
	{
		this.double_0 = double_6;
		this.int_0 = int_1;
		this.double_4 = 11.0 / (1.0 - this.double_0);
	}

	// Token: 0x0600370D RID: 14093
	protected abstract double StrainValueOf(GClass1142 gclass1142_0);

	// Token: 0x0600370E RID: 14094 RVA: 0x0016F754 File Offset: 0x0016D954
	protected sealed override double StrainValueAt(GClass1142 gclass1142_0)
	{
		if (gclass1142_0.int_0 == 0)
		{
			this.double_2 = gclass1142_0.double_1;
			this.double_3 = this.double_2 + (double)this.int_0;
			this.double_1 = this.StrainValueOf(gclass1142_0);
			return this.double_1;
		}
		this.method_2(gclass1142_0);
		double num = this.StrainValueOf(gclass1142_0);
		if (num > this.double_1)
		{
			this.list_2.Clear();
			this.method_3(gclass1142_0.double_1 - this.double_2);
			this.double_2 = gclass1142_0.double_1;
			this.double_3 = this.double_2 + (double)this.int_0;
			this.double_1 = num;
		}
		else
		{
			while (this.list_2.Count > 0 && this.list_2[this.list_2.Count - 1].double_0 < num)
			{
				this.list_2.RemoveAt(this.list_2.Count - 1);
			}
			this.list_2.Add(new GClass1159.GStruct122(num, gclass1142_0.double_1));
		}
		return num;
	}

	// Token: 0x0600370F RID: 14095 RVA: 0x0016F85C File Offset: 0x0016DA5C
	private void method_2(GClass1142 gclass1142_0)
	{
		while (gclass1142_0.double_1 > this.double_3)
		{
			this.method_3(this.double_3 - this.double_2);
			this.double_2 = this.double_3;
			if (this.list_2.Count > 0)
			{
				GClass1159.GStruct122 gstruct = this.list_2[0];
				this.list_2.RemoveAt(0);
				this.double_3 = gstruct.double_1 + (double)this.int_0;
				this.method_4(this.double_2, gclass1142_0);
				this.double_1 = Math.Max(this.double_1, gstruct.double_0);
			}
			else
			{
				this.double_3 = this.double_2 + (double)this.int_0;
				this.method_4(this.double_2, gclass1142_0);
			}
		}
	}

	// Token: 0x06003710 RID: 14096 RVA: 0x0016F924 File Offset: 0x0016DB24
	private void method_3(double double_6)
	{
		this.list_1.Method11157(new GClass1159.GStruct121(this.double_1, double_6));
		this.double_5 += double_6;
		while (this.double_5 > this.double_4 * (double)this.int_0)
		{
			this.double_5 -= this.list_1[this.list_1.Count - 1].method_1();
			this.list_1.RemoveAt(this.list_1.Count - 1);
		}
	}

	// Token: 0x06003711 RID: 14097 RVA: 0x000286E4 File Offset: 0x000268E4
	private void method_4(double double_6, GClass1142 gclass1142_0)
	{
		this.double_1 = this.CalculateInitialStrain(double_6, gclass1142_0);
	}

	// Token: 0x06003712 RID: 14098
	protected abstract double CalculateInitialStrain(double double_6, GClass1142 gclass1142_0);

	// Token: 0x06003713 RID: 14099 RVA: 0x0016F9B4 File Offset: 0x0016DBB4
	public double method_5(double double_6)
	{
		if (this.list_0.Count == 0)
		{
			return 0.0;
		}
		double num = double_6 * (1.0 - this.double_0);
		if (num == 0.0)
		{
			return (double)this.list_0.Count;
		}
		double num2 = 0.0;
		foreach (double num3 in this.list_0)
		{
			num2 += GClass1147.smethod_2(num3 / num, 0.88, 10.0, 1.1);
		}
		return num2;
	}

	// Token: 0x06003714 RID: 14100 RVA: 0x0016FA78 File Offset: 0x0016DC78
	public IEnumerable<GClass1159.GStruct121> method_6()
	{
		List<GClass1159.GStruct121> collection = new List<GClass1159.GStruct121>(this.list_1);
		double num = this.double_5;
		this.method_3(this.double_3 - this.double_2);
		IEnumerable<GClass1159.GStruct121> result = new List<GClass1159.GStruct121>(this.list_1);
		this.list_1.Clear();
		this.list_1.AddRange(collection);
		this.double_5 = num;
		return result;
	}

	// Token: 0x040028F3 RID: 10483
	protected readonly double double_0;

	// Token: 0x040028F4 RID: 10484
	protected readonly int int_0;

	// Token: 0x040028F5 RID: 10485
	private double double_1;

	// Token: 0x040028F6 RID: 10486
	private double double_2;

	// Token: 0x040028F7 RID: 10487
	private double double_3;

	// Token: 0x040028F8 RID: 10488
	private readonly double double_4;

	// Token: 0x040028F9 RID: 10489
	private readonly List<GClass1159.GStruct121> list_1 = new List<GClass1159.GStruct121>();

	// Token: 0x040028FA RID: 10490
	private double double_5;

	// Token: 0x040028FB RID: 10491
	private readonly List<GClass1159.GStruct122> list_2 = new List<GClass1159.GStruct122>();

	// Token: 0x02000753 RID: 1875
	[GAttribute13]
	[Attribute2]
	public struct GStruct121 : IComparable<GClass1159.GStruct121>
	{
		// Token: 0x06003715 RID: 14101 RVA: 0x000286F4 File Offset: 0x000268F4
		public GStruct121(double double_2, double double_3)
		{
			this.double_0 = double_2;
			this.double_1 = Math.Round(double_3);
		}

		// Token: 0x06003716 RID: 14102 RVA: 0x00028709 File Offset: 0x00026909
		public double method_0()
		{
			return this.double_0;
		}

		// Token: 0x06003717 RID: 14103 RVA: 0x00028711 File Offset: 0x00026911
		public double method_1()
		{
			return this.double_1;
		}

		// Token: 0x06003718 RID: 14104 RVA: 0x0016FAD4 File Offset: 0x0016DCD4
		public int CompareTo(GClass1159.GStruct121 other)
		{
			return other.method_0().CompareTo(this.method_0());
		}

		// Token: 0x040028FC RID: 10492
		private readonly double double_0;

		// Token: 0x040028FD RID: 10493
		private readonly double double_1;
	}

	// Token: 0x02000754 RID: 1876
	[GAttribute13]
	[Attribute2]
	public struct GStruct122
	{
		// Token: 0x06003719 RID: 14105 RVA: 0x00028719 File Offset: 0x00026919
		public GStruct122(double double_2, double double_3)
		{
			this.double_0 = double_2;
			this.double_1 = double_3;
		}

		// Token: 0x040028FE RID: 10494
		public readonly double double_0;

		// Token: 0x040028FF RID: 10495
		public readonly double double_1;
	}
}
