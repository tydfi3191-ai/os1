using System;

// Token: 0x020006F9 RID: 1785
public sealed class GClass1165 : GClass1164
{
	// Token: 0x060034C7 RID: 13511 RVA: 0x00027262 File Offset: 0x00025462
	public GClass1165(GEnum148 genum148_1) : base(genum148_1)
	{
	}

	// Token: 0x060034C8 RID: 13512 RVA: 0x0002726B File Offset: 0x0002546B
	protected override double GetStrainWeight()
	{
		return 0.12;
	}

	// Token: 0x060034C9 RID: 13513 RVA: 0x00027276 File Offset: 0x00025476
	protected override double GetDecayBase()
	{
		return 0.8;
	}

	// Token: 0x060034CA RID: 13514 RVA: 0x00027281 File Offset: 0x00025481
	protected override double CalculateObjectStrain(GClass1142 gclass1142_0)
	{
		return GClass956.smethod_1(gclass1142_0);
	}
}
