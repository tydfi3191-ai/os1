using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200086F RID: 2159
public sealed class GClass1179
{
	// Token: 0x06003E56 RID: 15958 RVA: 0x0002CB10 File Offset: 0x0002AD10
	public GClass1179(GClass1179 gclass1179_1, List<GClass1177> list_0)
	{
		this.gclass1179_0 = gclass1179_1;
		this.ilist_0 = list_0;
	}

	// Token: 0x06003E57 RID: 15959 RVA: 0x0002CB26 File Offset: 0x0002AD26
	public IList<GClass1177> method_0()
	{
		return this.ilist_0;
	}

	// Token: 0x06003E58 RID: 15960 RVA: 0x0002CB2E File Offset: 0x0002AD2E
	public GClass1179 method_1()
	{
		return this.gclass1179_0;
	}

	// Token: 0x06003E59 RID: 15961 RVA: 0x0002CB36 File Offset: 0x0002AD36
	public double method_2()
	{
		if (this.method_0().Count <= 1)
		{
			return this.method_0()[0].GetStartGap();
		}
		return this.method_0()[1].GetStartGap();
	}

	// Token: 0x06003E5A RID: 15962 RVA: 0x0019805C File Offset: 0x0019625C
	public double method_3()
	{
		double num = this.method_2();
		GClass1179 gclass = this.method_1();
		return (num / ((gclass != null) ? new double?(gclass.method_2()) : null)).GetValueOrDefault(1.0);
	}

	// Token: 0x06003E5B RID: 15963 RVA: 0x0002CB69 File Offset: 0x0002AD69
	public GClass1146 method_4()
	{
		return this.method_0()[0].method_0();
	}

	// Token: 0x06003E5C RID: 15964 RVA: 0x0002CB7C File Offset: 0x0002AD7C
	public IEnumerable<GClass1146> method_5()
	{
		return this.method_0().SelectMany(new Func<GClass1177, IEnumerable<GClass1146>>(GClass1179.GClass1180.instance.method_0));
	}

	// Token: 0x04002DA7 RID: 11687
	private readonly IList<GClass1177> ilist_0;

	// Token: 0x04002DA8 RID: 11688
	private readonly GClass1179 gclass1179_0;

	// Token: 0x02000870 RID: 2160
	[Serializable]
	public sealed class GClass1180
	{
		// Token: 0x06003E5D RID: 15965 RVA: 0x0002CB99 File Offset: 0x0002AD99
		internal IEnumerable<GClass1146> method_0(GClass1177 gclass1177_0)
		{
			return gclass1177_0.list_0;
		}

		// Token: 0x04002DA9 RID: 11689
		public static readonly GClass1179.GClass1180 instance = new GClass1179.GClass1180();

		// Token: 0x04002DAA RID: 11690
		public static Func<GClass1177, IEnumerable<GClass1146>> func;
	}
}
