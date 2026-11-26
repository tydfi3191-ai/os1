using System;

// Token: 0x020006FC RID: 1788
public sealed class GClass1167 : GClass1164
{
	// Token: 0x060034D3 RID: 13523 RVA: 0x00027262 File Offset: 0x00025462
	public GClass1167(GEnum148 genum148_1) : base(genum148_1)
	{
	}

	// Token: 0x060034D4 RID: 13524 RVA: 0x00027299 File Offset: 0x00025499
	protected override double GetStrainWeight()
	{
		return 1.0;
	}

	// Token: 0x060034D5 RID: 13525 RVA: 0x000272A4 File Offset: 0x000254A4
	protected override double GetDecayBase()
	{
		return 0.4;
	}

	// Token: 0x060034D6 RID: 13526 RVA: 0x0015C3C0 File Offset: 0x0015A5C0
	protected override double CalculateObjectStrain(GClass1142 gclass1142_0)
	{
		if (!gclass1142_0.gclass1056_0.HasObjectType(GEnum165.Normal))
		{
			return 0.0;
		}
		GClass1146 gclass = (GClass1146)gclass1142_0;
		GClass1125 gclass1125_ = gclass.gclass1152_0.gclass1125_0;
		int num = (gclass1125_ != null) ? gclass1125_.method_0().IndexOf(gclass) : 0;
		this.double_3 *= GClass1147.smethod_2((double)num, 4.0, -0.04, 0.5) + 0.5;
		this.double_3 *= this.GetDecayBase();
		this.double_3 += GClass963.smethod_0(gclass) * this.GetStrainWeight();
		return this.double_3;
	}

	// Token: 0x04002737 RID: 10039
	private double double_3;
}
