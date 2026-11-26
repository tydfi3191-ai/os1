using System;
using System.Collections.Generic;

// Token: 0x0200085A RID: 2138
public abstract class GClass1155
{
	// Token: 0x06003DFF RID: 15871 RVA: 0x0002C7CE File Offset: 0x0002A9CE
	protected GClass1155(GEnum148 genum148_1)
	{
		this.genum148_0 = genum148_1;
	}

	// Token: 0x06003E00 RID: 15872 RVA: 0x0019737C File Offset: 0x0019557C
	public void method_0(GClass1142 gclass1142_0)
	{
		double item = this.StrainValueAt(gclass1142_0);
		this.list_0.Add(item);
	}

	// Token: 0x06003E01 RID: 15873 RVA: 0x0002C7E8 File Offset: 0x0002A9E8
	public IReadOnlyList<double> method_1()
	{
		return this.list_0;
	}

	// Token: 0x06003E02 RID: 15874
	protected abstract double StrainValueAt(GClass1142 gclass1142_0);

	// Token: 0x06003E03 RID: 15875
	public abstract double DifficultyValue();

	// Token: 0x04002D72 RID: 11634
	protected readonly GEnum148 genum148_0;

	// Token: 0x04002D73 RID: 11635
	protected readonly List<double> list_0 = new List<double>();
}
