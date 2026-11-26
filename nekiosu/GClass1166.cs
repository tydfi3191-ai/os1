using System;

// Token: 0x020006FA RID: 1786
public sealed class GClass1166 : GClass1164
{
	// Token: 0x060034CB RID: 13515 RVA: 0x00027289 File Offset: 0x00025489
	public GClass1166(GEnum148 genum148_1, double double_4) : base(genum148_1)
	{
		this.double_3 = double_4;
	}

	// Token: 0x060034CC RID: 13516 RVA: 0x00027299 File Offset: 0x00025499
	protected override double GetStrainWeight()
	{
		return 1.0;
	}

	// Token: 0x060034CD RID: 13517 RVA: 0x000272A4 File Offset: 0x000254A4
	protected override double GetDecayBase()
	{
		return 0.4;
	}

	// Token: 0x060034CE RID: 13518 RVA: 0x0015C26C File Offset: 0x0015A46C
	protected override double CalculateObjectStrain(GClass1142 gclass1142_0)
	{
		double num = GClass958.smethod_0(gclass1142_0, this.double_3);
		double double_ = GClass960.smethod_0(gclass1142_0) - 0.5;
		return num * GClass1147.smethod_2(double_, 0.06666666666666667, 50.0, 1.0);
	}

	// Token: 0x04002733 RID: 10035
	private readonly double double_3;
}
