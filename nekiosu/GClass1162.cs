using System;

// Token: 0x020006FB RID: 1787
public sealed class GClass1162 : GClass1161
{
	// Token: 0x060034CF RID: 13519 RVA: 0x000272AF File Offset: 0x000254AF
	public GClass1162(GEnum148 genum148_1, bool bool_2, bool bool_3) : base(genum148_1)
	{
		this.bool_0 = bool_2;
		this.bool_1 = bool_3;
	}

	// Token: 0x060034D0 RID: 13520 RVA: 0x000272C6 File Offset: 0x000254C6
	private double method_6(double double_3)
	{
		return GClass1147.smethod_10(0.4, double_3 / 1000.0);
	}

	// Token: 0x060034D1 RID: 13521 RVA: 0x0015C2B8 File Offset: 0x0015A4B8
	protected override double StrainValueOf(GClass1142 gclass1142_0)
	{
		this.double_2 *= this.method_6(gclass1142_0.double_0);
		double num = GClass960.smethod_0(gclass1142_0) * 1.1;
		GClass1146 gclass = gclass1142_0 as GClass1146;
		int? num2;
		if (gclass != null)
		{
			GClass1125 gclass1125_ = gclass.gclass1152_0.gclass1125_0;
			num2 = ((gclass1125_ != null) ? new int?(gclass1125_.method_0().IndexOf(gclass)) : null);
		}
		else
		{
			num2 = null;
		}
		int? num3 = num2;
		int valueOrDefault = num3.GetValueOrDefault();
		double num4 = this.bool_1 ? 1.0 : (1.0 + 0.5 * GClass1147.smethod_9((double)valueOrDefault, 5.0, 20.0));
		if (!this.bool_0)
		{
			num *= num4;
		}
		this.double_2 += num;
		if (!this.bool_0)
		{
			return this.double_2;
		}
		return GClass1147.smethod_3((double)(-(double)(valueOrDefault - 10)) / 2.0, this.double_2);
	}

	// Token: 0x060034D2 RID: 13522 RVA: 0x000272E1 File Offset: 0x000254E1
	protected override double CalculateInitialStrain(double double_3, GClass1142 gclass1142_0)
	{
		if (!this.bool_0)
		{
			return this.double_2 * this.method_6(double_3 - gclass1142_0.method_0(0).double_1);
		}
		return 0.0;
	}

	// Token: 0x04002734 RID: 10036
	public readonly bool bool_0;

	// Token: 0x04002735 RID: 10037
	private readonly bool bool_1;

	// Token: 0x04002736 RID: 10038
	private double double_2;
}
