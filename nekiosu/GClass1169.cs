using System;

// Token: 0x020007D6 RID: 2006
public sealed class GClass1169 : GClass1164
{
	// Token: 0x06003A53 RID: 14931 RVA: 0x00027262 File Offset: 0x00025462
	public GClass1169(GEnum148 genum148_1) : base(genum148_1)
	{
	}

	// Token: 0x06003A54 RID: 14932 RVA: 0x00027299 File Offset: 0x00025499
	protected override double GetStrainWeight()
	{
		return 1.0;
	}

	// Token: 0x06003A55 RID: 14933 RVA: 0x0002A32B File Offset: 0x0002852B
	protected override double GetDecayBase()
	{
		return 0.2;
	}

	// Token: 0x06003A56 RID: 14934 RVA: 0x0002A336 File Offset: 0x00028536
	protected override double GetDecayWeight()
	{
		return 0.94;
	}

	// Token: 0x06003A57 RID: 14935 RVA: 0x0002A341 File Offset: 0x00028541
	protected override int GetSectionLength()
	{
		return 750;
	}

	// Token: 0x06003A58 RID: 14936 RVA: 0x0002A348 File Offset: 0x00028548
	protected override double CalculateObjectStrain(GClass1142 gclass1142_0)
	{
		return GClass1037.smethod_0(gclass1142_0);
	}
}
