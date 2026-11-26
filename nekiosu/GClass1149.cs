using System;
using System.Linq;

// Token: 0x02000847 RID: 2119
public sealed class GClass1149 : GClass1148
{
	// Token: 0x06003D89 RID: 15753 RVA: 0x0002C299 File Offset: 0x0002A499
	public GClass1149(params GEnum148[] genum148_0)
	{
		this.gclass1148_0 = genum148_0.Select(new Func<GEnum148, GClass1148>(GClass1149.GClass1126.instance.method_0)).ToArray<GClass1148>();
	}

	// Token: 0x06003D8A RID: 15754 RVA: 0x0002C2C2 File Offset: 0x0002A4C2
	public GClass1149(params GClass1148[] gclass1148_1)
	{
		this.gclass1148_0 = gclass1148_1;
	}

	// Token: 0x06003D8B RID: 15755 RVA: 0x0002C2D1 File Offset: 0x0002A4D1
	public GClass1148[] method_0()
	{
		return this.gclass1148_0;
	}

	// Token: 0x06003D8C RID: 15756 RVA: 0x0002C2D9 File Offset: 0x0002A4D9
	public override int GetHashCode()
	{
		return new GClass1171<Type, GClass1148[]>(base.GetType(), this.method_0()).GetHashCode();
	}

	// Token: 0x04002D36 RID: 11574
	private readonly GClass1148[] gclass1148_0;

	// Token: 0x02000848 RID: 2120
	[Serializable]
	public sealed class GClass1126
	{
		// Token: 0x06003D8D RID: 15757 RVA: 0x0002C2F1 File Offset: 0x0002A4F1
		internal GClass1148 method_0(GEnum148 genum148_0)
		{
			return new GClass1150(genum148_0);
		}

		// Token: 0x04002D37 RID: 11575
		public static readonly GClass1149.GClass1126 instance = new GClass1149.GClass1126();

		// Token: 0x04002D38 RID: 11576
		public static Func<GEnum148, GClass1148> func;
	}
}
