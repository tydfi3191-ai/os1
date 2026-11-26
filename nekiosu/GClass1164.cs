using System;

// Token: 0x02000863 RID: 2147
public abstract class GClass1164 : GClass1161
{
	// Token: 0x06003E29 RID: 15913 RVA: 0x0002C965 File Offset: 0x0002AB65
	protected GClass1164(GEnum148 genum148_1) : base(genum148_1)
	{
	}

	// Token: 0x06003E2A RID: 15914
	protected abstract double GetStrainWeight();

	// Token: 0x06003E2B RID: 15915
	protected abstract double GetDecayBase();

	// Token: 0x06003E2C RID: 15916 RVA: 0x0002C96E File Offset: 0x0002AB6E
	protected double method_6()
	{
		return this.double_2;
	}

	// Token: 0x06003E2D RID: 15917 RVA: 0x0002C976 File Offset: 0x0002AB76
	private void method_7(double double_3)
	{
		this.double_2 = double_3;
	}

	// Token: 0x06003E2E RID: 15918 RVA: 0x0002C97F File Offset: 0x0002AB7F
	protected override double CalculateInitialStrain(double double_3, GClass1142 gclass1142_0)
	{
		return this.method_6() * this.method_8(double_3 - gclass1142_0.method_0(0).double_1);
	}

	// Token: 0x06003E2F RID: 15919 RVA: 0x0002C99C File Offset: 0x0002AB9C
	protected override double StrainValueOf(GClass1142 gclass1142_0)
	{
		this.method_7(this.method_6() * this.method_8(gclass1142_0.double_0));
		this.method_7(this.method_6() + this.CalculateObjectStrain(gclass1142_0) * this.GetStrainWeight());
		return this.method_6();
	}

	// Token: 0x06003E30 RID: 15920
	protected abstract double CalculateObjectStrain(GClass1142 gclass1142_0);

	// Token: 0x06003E31 RID: 15921 RVA: 0x0002C9D8 File Offset: 0x0002ABD8
	private double method_8(double double_3)
	{
		return GClass1147.smethod_10(this.GetDecayBase(), double_3 / 1000.0);
	}

	// Token: 0x04002D90 RID: 11664
	private double double_2;
}
