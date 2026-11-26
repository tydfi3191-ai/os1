using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200074B RID: 1867
[Attribute2]
public sealed class GClass1160 : GClass1159
{
	// Token: 0x060036E8 RID: 14056 RVA: 0x00028577 File Offset: 0x00026777
	public GClass1160(GEnum148 genum148_1, bool bool_1) : base(genum148_1, 0.9, 400)
	{
		this.bool_0 = bool_1;
	}

	// Token: 0x060036E9 RID: 14057 RVA: 0x000285A0 File Offset: 0x000267A0
	private double method_7(double double_7)
	{
		return GClass1147.smethod_10(0.2, double_7 / 1000.0);
	}

	// Token: 0x060036EA RID: 14058 RVA: 0x000285BB File Offset: 0x000267BB
	protected override double CalculateInitialStrain(double double_7, GClass1142 gclass1142_0)
	{
		return this.double_6 * this.method_7(double_7 - gclass1142_0.method_0(0).double_1);
	}

	// Token: 0x060036EB RID: 14059 RVA: 0x0016ED60 File Offset: 0x0016CF60
	protected override double StrainValueOf(GClass1142 gclass1142_0)
	{
		if ((this.genum148_0 & GEnum148.Relax2) > GEnum148.None)
		{
			return 0.0;
		}
		double num = this.method_7(((GClass1143)gclass1142_0).double_4);
		this.double_6 *= num;
		this.double_6 += this.method_10(gclass1142_0) * (1.0 - num);
		if (gclass1142_0.gclass1056_0 is GClass1058)
		{
			this.list_3.Add(this.double_6);
		}
		return this.double_6;
	}

	// Token: 0x060036EC RID: 14060 RVA: 0x0016EDEC File Offset: 0x0016CFEC
	public double method_8()
	{
		if (this.list_3.Count == 0)
		{
			return 0.0;
		}
		double num = this.list_3.Max();
		if (num == 0.0)
		{
			return 0.0;
		}
		double num2 = 0.0;
		foreach (double num3 in this.list_3)
		{
			num2 += GClass1147.smethod_2(num3 / num, 0.5, 12.0, 1.0);
		}
		return num2;
	}

	// Token: 0x060036ED RID: 14061 RVA: 0x0016EEA4 File Offset: 0x0016D0A4
	public double method_9(double double_7)
	{
		if (this.list_3.Count == 0)
		{
			return 0.0;
		}
		double num = double_7 * (1.0 - this.double_0);
		if (num == 0.0)
		{
			return 0.0;
		}
		double num2 = 0.0;
		foreach (double num3 in this.list_3)
		{
			num2 += GClass1147.smethod_2(num3 / num, 0.88, 10.0, 1.1);
		}
		return num2;
	}

	// Token: 0x060036EE RID: 14062 RVA: 0x0016EF64 File Offset: 0x0016D164
	private double method_10(GClass1142 gclass1142_0)
	{
		double double_ = GClass980.smethod_0(gclass1142_0, this.bool_0) * 70.9;
		double double_2 = GClass993.smethod_0(gclass1142_0) * 2.35;
		double double_3 = GClass981.smethod_0(gclass1142_0, this.bool_0) * 242.0;
		return this.method_11(double_, double_2, double_3) * (0.985 + GClass1147.smethod_11(Math.Max(0.0, ((GClass1143)gclass1142_0).method_33()), 2) / 4000.0);
	}

	// Token: 0x060036EF RID: 14063 RVA: 0x0016EFF0 File Offset: 0x0016D1F0
	public override double DifficultyValue()
	{
		double num = 0.0;
		double num2 = 0.0;
		foreach (GClass1159.GStruct121 gstruct in this.method_12())
		{
			double double_ = num2;
			double num3 = num2 + gstruct.method_1() / (double)this.int_0;
			double num4 = GClass1147.smethod_10(this.double_0, double_) - GClass1147.smethod_10(this.double_0, num3);
			num += gstruct.method_0() * num4;
			num2 = num3;
		}
		return num / (1.0 - this.double_0);
	}

	// Token: 0x060036F0 RID: 14064 RVA: 0x0016F0A0 File Offset: 0x0016D2A0
	private double method_11(double double_7, double double_8, double double_9)
	{
		double num = GClass1147.smethod_4(1.2, new double[]
		{
			double_7,
			double_8
		});
		double num2 = GClass1160.smethod_0(double_9 / num);
		double num3 = 1.0 - num2;
		if ((this.genum148_0 & GEnum148.TouchDevice) > GEnum148.None)
		{
			double_7 = GClass1147.smethod_10(double_7, 0.89);
			num = GClass1147.smethod_4(1.2, new double[]
			{
				double_7,
				double_8
			});
		}
		if ((this.genum148_0 & GEnum148.Relax) > GEnum148.None)
		{
			num *= 0.75;
			double_9 *= 0.6;
		}
		return (num * num2 + double_9 * num3) * 1.12;
	}

	// Token: 0x060036F1 RID: 14065 RVA: 0x0016F154 File Offset: 0x0016D354
	private static double smethod_0(double double_7)
	{
		if (double_7 == 0.0)
		{
			return 0.0;
		}
		if (double.IsNaN(double_7))
		{
			return 1.0;
		}
		return GClass1147.smethod_3(-7.27 * Math.Log(double_7), 1.0);
	}

	// Token: 0x060036F2 RID: 14066 RVA: 0x0016F1A8 File Offset: 0x0016D3A8
	private IEnumerable<GClass1159.GStruct121> method_12()
	{
		List<GClass1159.GStruct121> list = base.method_6().Where(new Func<GClass1159.GStruct121, bool>(GClass1160.GClass994.instance.method_0)).ToList<GClass1159.GStruct121>();
		double num = 0.0;
		int num2 = 0;
		while (list.Count > num2 && num < 4000.0)
		{
			GClass1159.GStruct121 gstruct = list[num2];
			for (double num3 = 0.0; num3 < gstruct.method_1(); num3 += 20.0)
			{
				double double_ = Math.Log10(GClass1614.smethod_16(1.0, 10.0, GClass1614.smethod_19((num + num3) / 4000.0, 0.0, 1.0)));
				list.Add(new GClass1159.GStruct121(gstruct.method_0() * GClass1614.smethod_16(0.727, 1.0, double_), Math.Min(20.0, gstruct.method_1() - num3)));
			}
			num += gstruct.method_1();
			num2++;
		}
		return list.Skip(num2).OrderByDescending(delegate(GClass1159.GStruct121 gstruct121_0)
		{
			GClass1159.GStruct121 gstruct2 = gstruct121_0;
			return gstruct2.method_0();
		});
	}

	// Token: 0x040028E1 RID: 10465
	public readonly bool bool_0;

	// Token: 0x040028E2 RID: 10466
	private double double_6;

	// Token: 0x040028E3 RID: 10467
	private readonly List<double> list_3 = new List<double>();

	// Token: 0x0200074C RID: 1868
	[Attribute2]
	[Serializable]
	public sealed class GClass994
	{
		// Token: 0x060036F3 RID: 14067 RVA: 0x000285D8 File Offset: 0x000267D8
		internal bool method_0(GClass1159.GStruct121 gstruct121_0)
		{
			return gstruct121_0.method_0() > 0.0;
		}

		// Token: 0x040028E4 RID: 10468
		public static readonly GClass1160.GClass994 instance = new GClass1160.GClass994();

		// Token: 0x040028E5 RID: 10469
		public static Func<GClass1159.GStruct121, bool> func;

		// Token: 0x040028E6 RID: 10470
		public static Func<GClass1159.GStruct121, double> func2;
	}
}
