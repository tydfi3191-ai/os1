using System;

// Token: 0x020007B3 RID: 1971
public sealed class GClass1168 : GClass1164
{
	// Token: 0x0600397A RID: 14714 RVA: 0x00029B37 File Offset: 0x00027D37
	public GClass1168(GEnum148 genum148_1, int int_0) : base(genum148_1)
	{
		this.double_3 = new double[int_0];
		this.double_5 = 1.0;
	}

	// Token: 0x0600397B RID: 14715 RVA: 0x00027299 File Offset: 0x00025499
	protected override double GetStrainWeight()
	{
		return 1.0;
	}

	// Token: 0x0600397C RID: 14716 RVA: 0x00027299 File Offset: 0x00025499
	protected override double GetDecayBase()
	{
		return 1.0;
	}

	// Token: 0x0600397D RID: 14717 RVA: 0x0017F954 File Offset: 0x0017DB54
	protected override double CalculateObjectStrain(GClass1142 gclass1142_0)
	{
		GClass1144 gclass = (GClass1144)gclass1142_0;
		this.double_3[gclass.columnIndex] = this.method_9(this.double_3[gclass.columnIndex], gclass.timeSincePreviousInColumn, 0.125);
		this.double_3[gclass.columnIndex] += GClass1023.smethod_0(gclass1142_0);
		this.double_4 = ((gclass.double_0 <= 1.0) ? Math.Max(this.double_4, this.double_3[gclass.columnIndex]) : this.double_3[gclass.columnIndex]);
		this.double_5 = this.method_9(this.double_5, gclass.double_0, 0.3);
		this.double_5 += GClass1025.smethod_0(gclass1142_0);
		return this.double_4 + this.double_5 - base.method_6();
	}

	// Token: 0x0600397E RID: 14718 RVA: 0x0017FA38 File Offset: 0x0017DC38
	protected override double CalculateInitialStrain(double double_6, GClass1142 gclass1142_0)
	{
		return this.method_9(this.double_4, double_6 - gclass1142_0.method_0(0).double_1, 0.125) + this.method_9(this.double_5, double_6 - gclass1142_0.method_0(0).double_1, 0.3);
	}

	// Token: 0x0600397F RID: 14719 RVA: 0x00029B5B File Offset: 0x00027D5B
	private double method_9(double double_6, double double_7, double double_8)
	{
		return double_6 * GClass1147.smethod_10(double_8, double_7 / 1000.0);
	}

	// Token: 0x04002A9A RID: 10906
	private readonly double[] double_3;

	// Token: 0x04002A9B RID: 10907
	private double double_4;

	// Token: 0x04002A9C RID: 10908
	private double double_5;
}
