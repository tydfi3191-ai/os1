using System;
using System.Collections.Generic;

// Token: 0x020005B7 RID: 1463
public sealed class GClass771 : GClass770
{
	// Token: 0x06002D85 RID: 11653 RVA: 0x00022A3D File Offset: 0x00020C3D
	internal GClass771()
	{
	}

	// Token: 0x06002D86 RID: 11654 RVA: 0x0011D1F4 File Offset: 0x0011B3F4
	protected override void _0006_2000_2007_200B_2007_2009_200A_2004_2003_2006_200B_2009_200B_2006()
	{
		if (GClass572.gclass572_0.gclass635_0.list_0.Count > 0)
		{
			this.list_0.Add(new GClass789((GEnum137)1, GClass1311.smethod_0(GEnum116.AITimingMania_NoManiaBreaktime)));
		}
		if (GClass1507.smethod_4().method_12() == GEnum132.Easy)
		{
			List<GClass1539> list = GClass1519.smethod_80().FindAll((GClass1539 gclass1539_0) => gclass1539_0.double_0 < 0.0 && gclass1539_0.double_0 != -100.0);
			if (list.Count > 0 && GClass1507.smethod_4().int_17 / list.Count > 15000)
			{
				this.list_0.Add(new GClass789((GEnum137)1, GClass1311.smethod_0(GEnum116.AITimingMania_TooManySpeedChanges)));
			}
		}
		base._0006_2000_2007_200B_2007_2009_200A_2004_2003_2006_200B_2009_200B_2006();
	}

	// Token: 0x020005B8 RID: 1464
	[Serializable]
	public sealed class GClass819
	{
		// Token: 0x04002166 RID: 8550
		public static readonly GClass771.GClass819 Instance = new GClass771.GClass819();

		// Token: 0x04002167 RID: 8551
		public static Predicate<GClass1539> predicate;
	}
}
