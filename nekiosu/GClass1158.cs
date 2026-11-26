using System;
using System.Collections.Generic;

// Token: 0x02000755 RID: 1877
[Attribute2]
public sealed class GClass1158 : GClass1156
{
	// Token: 0x0600371A RID: 14106 RVA: 0x00028729 File Offset: 0x00026929
	public GClass1158(GEnum148 genum148_1) : base(genum148_1)
	{
	}

	// Token: 0x0600371B RID: 14107 RVA: 0x0002873D File Offset: 0x0002693D
	protected override double GetHarmonicScale()
	{
		return 20.0;
	}

	// Token: 0x0600371C RID: 14108 RVA: 0x00028082 File Offset: 0x00026282
	protected override double GetIndexExponent()
	{
		return 0.9;
	}

	// Token: 0x0600371D RID: 14109 RVA: 0x00028748 File Offset: 0x00026948
	private double method_3(double double_2)
	{
		return GClass1147.smethod_10(0.3, double_2 / 1000.0);
	}

	// Token: 0x0600371E RID: 14110 RVA: 0x0016FAF8 File Offset: 0x0016DCF8
	protected override double CalculateObjectStrain(GClass1142 gclass1142_0)
	{
		if ((this.genum148_0 & GEnum148.Relax) > GEnum148.None)
		{
			return 0.0;
		}
		double num = this.method_3(((GClass1143)gclass1142_0).double_4);
		this.double_1 *= num;
		this.double_1 += this.method_6(gclass1142_0) * (1.0 - num) * 1.16;
		double num2 = GClass990.smethod_0(gclass1142_0);
		double num3 = this.double_1 * num2;
		if (gclass1142_0.gclass1056_0 is GClass1058)
		{
			this.list_1.Add(num3);
		}
		return num3;
	}

	// Token: 0x0600371F RID: 14111 RVA: 0x0016FB94 File Offset: 0x0016DD94
	public double method_4()
	{
		if (this.list_0.Count == 0)
		{
			return 0.0;
		}
		double num = 0.0;
		foreach (double val in this.list_0)
		{
			num = Math.Max(num, val);
		}
		if (num == 0.0)
		{
			return 0.0;
		}
		double num2 = 0.0;
		foreach (double num3 in this.list_0)
		{
			num2 += GClass1147.smethod_2(num3 / num, 0.5, 12.0, 1.0);
		}
		return num2;
	}

	// Token: 0x06003720 RID: 14112 RVA: 0x00028763 File Offset: 0x00026963
	public double method_5(double double_2)
	{
		return base.method_2(this.list_1, double_2, 0.88, 10.0);
	}

	// Token: 0x06003721 RID: 14113 RVA: 0x0016FC90 File Offset: 0x0016DE90
	private double method_6(GClass1142 gclass1142_0)
	{
		double num = GClass992.smethod_0(gclass1142_0);
		if ((this.genum148_0 & GEnum148.Relax2) > GEnum148.None)
		{
			num *= 0.5;
		}
		return num;
	}

	// Token: 0x04002900 RID: 10496
	private double double_1;

	// Token: 0x04002901 RID: 10497
	private readonly List<double> list_1 = new List<double>();
}
