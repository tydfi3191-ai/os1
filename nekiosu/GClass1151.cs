using System;
using System.Collections.Generic;

// Token: 0x02000855 RID: 2133
public sealed class GClass1151
{
	// Token: 0x06003DEA RID: 15850 RVA: 0x0002C6B9 File Offset: 0x0002A8B9
	public GClass1146 method_0()
	{
		return this.list_0[0].method_1();
	}

	// Token: 0x06003DEB RID: 15851 RVA: 0x0019723C File Offset: 0x0019543C
	public bool method_1(GClass1151 gclass1151_0)
	{
		if (this.method_2(gclass1151_0) && gclass1151_0.list_0.Count == this.list_0.Count)
		{
			GEnum171? genum = gclass1151_0.list_0[0].method_3();
			GEnum171? genum2 = this.list_0[0].method_3();
			return genum.GetValueOrDefault() == genum2.GetValueOrDefault() & genum != null == (genum2 != null);
		}
		return false;
	}

	// Token: 0x06003DEC RID: 15852 RVA: 0x0002C6CC File Offset: 0x0002A8CC
	public bool method_2(GClass1151 gclass1151_0)
	{
		return gclass1151_0.list_0[0].method_5() == this.list_0[0].method_5();
	}

	// Token: 0x04002D66 RID: 11622
	public readonly List<GClass1125> list_0 = new List<GClass1125>();

	// Token: 0x04002D67 RID: 11623
	public GClass1154 gclass1154_0;

	// Token: 0x04002D68 RID: 11624
	public int int_0;
}
