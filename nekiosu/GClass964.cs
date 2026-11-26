using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020006FD RID: 1789
public static class GClass964
{
	// Token: 0x060034D7 RID: 13527 RVA: 0x0015C478 File Offset: 0x0015A678
	public static void smethod_0(List<GClass1146> list_0)
	{
		List<GClass1177> list = GClass964.smethod_1(list_0);
		foreach (GClass1177 gclass in list)
		{
			foreach (GClass1146 gclass2 in gclass.list_0)
			{
				gclass2.gclass1181_0.gclass1177_0 = gclass;
			}
		}
		foreach (GClass1179 gclass3 in GClass964.smethod_2(list))
		{
			foreach (GClass1146 gclass4 in gclass3.method_5())
			{
				gclass4.gclass1181_0.gclass1179_0 = gclass3;
			}
		}
	}

	// Token: 0x060034D8 RID: 13528 RVA: 0x0015C594 File Offset: 0x0015A794
	private static List<GClass1177> smethod_1(List<GClass1146> list_0)
	{
		List<GClass1177> list = new List<GClass1177>();
		foreach (List<GClass1146> list_ in GClass965.smethod_0<GClass1146>(list_0))
		{
			list.Add(new GClass1177(list.LastOrDefault<GClass1177>(), list_));
		}
		return list;
	}

	// Token: 0x060034D9 RID: 13529 RVA: 0x0015C5FC File Offset: 0x0015A7FC
	private static List<GClass1179> smethod_2(List<GClass1177> list_0)
	{
		List<GClass1179> list = new List<GClass1179>();
		foreach (List<GClass1177> list_ in GClass965.smethod_0<GClass1177>(list_0))
		{
			list.Add(new GClass1179(list.LastOrDefault<GClass1179>(), list_));
		}
		return list;
	}
}
