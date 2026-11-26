using System;
using System.Linq;

// Token: 0x0200074E RID: 1870
[Attribute2]
public sealed class GClass1163 : GClass1161
{
	// Token: 0x060036F9 RID: 14073 RVA: 0x00028604 File Offset: 0x00026804
	public GClass1163(GEnum148 genum148_1, int int_1) : base(genum148_1)
	{
		this.int_0 = int_1;
		this.bool_0 = ((genum148_1 & GEnum148.Hidden) > GEnum148.None);
	}

	// Token: 0x060036FA RID: 14074 RVA: 0x00028620 File Offset: 0x00026820
	private double method_6(double double_3)
	{
		return GClass1147.smethod_10(0.15, double_3 / 1000.0);
	}

	// Token: 0x060036FB RID: 14075 RVA: 0x0002863B File Offset: 0x0002683B
	protected override double CalculateInitialStrain(double double_3, GClass1142 gclass1142_0)
	{
		return this.double_2 * this.method_6(double_3 - gclass1142_0.method_0(0).double_1);
	}

	// Token: 0x060036FC RID: 14076 RVA: 0x0016F310 File Offset: 0x0016D510
	protected override double StrainValueOf(GClass1142 gclass1142_0)
	{
		if ((this.genum148_0 & GEnum148.Flashlight) == GEnum148.None)
		{
			return 0.0;
		}
		this.double_2 *= this.method_6(gclass1142_0.double_0);
		this.double_2 += this.method_7(gclass1142_0) * 0.058;
		return this.double_2;
	}

	// Token: 0x060036FD RID: 14077 RVA: 0x0016F374 File Offset: 0x0016D574
	private double method_7(GClass1142 gclass1142_0)
	{
		double num = GClass986.smethod_0(gclass1142_0, this.bool_0);
		if ((this.genum148_0 & GEnum148.TouchDevice) > GEnum148.None)
		{
			num = GClass1147.smethod_10(num, 0.9);
		}
		if ((this.genum148_0 & GEnum148.Relax) > GEnum148.None)
		{
			num *= 0.7;
		}
		if ((this.genum148_0 & GEnum148.Relax2) > GEnum148.None)
		{
			num *= 0.4;
		}
		return num * (0.985 + GClass1147.smethod_11(Math.Max(0.0, ((GClass1143)gclass1142_0).method_33()), 2) / 4000.0);
	}

	// Token: 0x060036FE RID: 14078 RVA: 0x0016F414 File Offset: 0x0016D614
	public override double DifficultyValue()
	{
		return base.method_5().Sum() * (0.7 + 0.1 * Math.Min(1.0, (double)this.int_0 / 200.0) + ((this.int_0 > 200) ? (0.2 * Math.Min(1.0, (double)(this.int_0 - 200) / 200.0)) : 0.0));
	}

	// Token: 0x060036FF RID: 14079 RVA: 0x00028658 File Offset: 0x00026858
	public static double smethod_0(double double_3)
	{
		return 25.0 * GClass1147.smethod_11(double_3, 2);
	}

	// Token: 0x040028E9 RID: 10473
	private readonly int int_0;

	// Token: 0x040028EA RID: 10474
	private readonly bool bool_0;

	// Token: 0x040028EB RID: 10475
	private double double_2;
}
