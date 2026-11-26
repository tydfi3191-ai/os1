using System;

// Token: 0x02000859 RID: 2137
public sealed class GClass1150 : GClass1148
{
	// Token: 0x06003DFC RID: 15868 RVA: 0x0002C79F File Offset: 0x0002A99F
	public GClass1150(GEnum148 genum148_1)
	{
		this.genum148_0 = genum148_1;
	}

	// Token: 0x06003DFD RID: 15869 RVA: 0x0002C7AE File Offset: 0x0002A9AE
	public GEnum148 method_0()
	{
		return this.genum148_0;
	}

	// Token: 0x06003DFE RID: 15870 RVA: 0x0002C7B6 File Offset: 0x0002A9B6
	public override int GetHashCode()
	{
		return new GClass1171<Type, GEnum148>(base.GetType(), this.method_0()).GetHashCode();
	}

	// Token: 0x04002D71 RID: 11633
	private readonly GEnum148 genum148_0;
}
