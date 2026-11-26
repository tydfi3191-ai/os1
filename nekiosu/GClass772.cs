using System;
using System.Collections.Generic;

// Token: 0x02000651 RID: 1617
public sealed class GClass772 : GClass770
{
	// Token: 0x06003162 RID: 12642 RVA: 0x00140B78 File Offset: 0x0013ED78
	protected override void _0006_2000_2007_200B_2007_2009_200A_2004_2003_2006_200B_2009_200B_2006()
	{
		List<GClass1539> list = GClass1519.smethod_80().FindAll((GClass1539 gclass1539_0) => gclass1539_0.method_2());
		for (int i = 0; i < list.Count; i++)
		{
			if (i < list.Count - 1 && list[i + 1].double_1 - list[i].double_1 < GClass1519.smethod_87(list[i].double_1, false) * 4.0)
			{
				this.list_0.Add(new GClass789((GEnum137)2, GClass1311.smethod_0(GEnum116.AITimingTaiko_KiaiToggledTooOften)));
			}
		}
		base._0006_2000_2007_200B_2007_2009_200A_2004_2003_2006_200B_2009_200B_2006();
	}

	// Token: 0x02000652 RID: 1618
	[Serializable]
	public sealed class GClass923
	{
		// Token: 0x04002463 RID: 9315
		public static readonly GClass772.GClass923 instance = new GClass772.GClass923();

		// Token: 0x04002464 RID: 9316
		public static Predicate<GClass1539> predicate;
	}
}
