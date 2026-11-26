using System;
using System.Collections.Generic;

// Token: 0x02000466 RID: 1126
public sealed class GClass1424 : GClass1423
{
	// Token: 0x06002280 RID: 8832 RVA: 0x0001B705 File Offset: 0x00019905
	public GClass1424(GClass640 gclass640_1, int int_4, int int_5) : base(int_4, 1)
	{
		this.gclass640_0 = gclass640_1;
		this.int_2 = int_5;
		this.int_3 = int_4;
	}

	// Token: 0x06002281 RID: 8833 RVA: 0x000B8EA8 File Offset: 0x000B70A8
	internal override List<GClass1413> GenerateTransformations()
	{
		return this.list_1 = base.GenerateTransformations();
	}

	// Token: 0x06002282 RID: 8834 RVA: 0x0001B724 File Offset: 0x00019924
	public List<GClass1413> method_0()
	{
		return this.list_1;
	}

	// Token: 0x040017E3 RID: 6115
	internal readonly GClass640 gclass640_0;

	// Token: 0x040017E4 RID: 6116
	internal int int_2;

	// Token: 0x040017E5 RID: 6117
	internal int int_3;

	// Token: 0x040017E6 RID: 6118
	private List<GClass1413> list_1;
}
