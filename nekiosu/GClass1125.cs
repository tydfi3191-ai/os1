using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x02000845 RID: 2117
public sealed class GClass1125
{
	// Token: 0x06003D82 RID: 15746 RVA: 0x0002C24E File Offset: 0x0002A44E
	public List<GClass1146> method_0()
	{
		return this.list_0;
	}

	// Token: 0x06003D83 RID: 15747 RVA: 0x0002C256 File Offset: 0x0002A456
	public GClass1146 method_1()
	{
		return this.method_0()[0];
	}

	// Token: 0x06003D84 RID: 15748 RVA: 0x0002C264 File Offset: 0x0002A464
	public GClass1146 method_2()
	{
		return this.method_0().Last<GClass1146>();
	}

	// Token: 0x06003D85 RID: 15749 RVA: 0x0002C271 File Offset: 0x0002A471
	public GEnum171? method_3()
	{
		return this.method_4();
	}

	// Token: 0x06003D86 RID: 15750 RVA: 0x00196408 File Offset: 0x00194608
	private GEnum171? method_4()
	{
		if (this.method_0()[0].gclass1056_0.HasObjectType(GEnum165.Normal))
		{
			GClass1056 gclass1056_ = this.method_0()[0].gclass1056_0;
			return new GEnum171?((gclass1056_.HasClap() || gclass1056_.HasWhistle()) ? ((GEnum171)1) : ((GEnum171)0));
		}
		return null;
	}

	// Token: 0x06003D87 RID: 15751 RVA: 0x0002C279 File Offset: 0x0002A479
	public int method_5()
	{
		return this.method_0().Count;
	}

	// Token: 0x04002D32 RID: 11570
	private List<GClass1146> list_0 = new List<GClass1146>();

	// Token: 0x04002D33 RID: 11571
	public GClass1151 gclass1151_0;

	// Token: 0x04002D34 RID: 11572
	public int int_0;
}
