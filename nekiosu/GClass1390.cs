using System;
using System.Collections.Generic;

// Token: 0x02000AB0 RID: 2736
public static class GClass1390
{
	// Token: 0x06004BEA RID: 19434 RVA: 0x00035152 File Offset: 0x00033352
	internal static bool smethod_0(GClass1366 gclass1366_0)
	{
		return GClass1390.list_0.Remove(gclass1366_0) || GClass1390.list_1.Remove(gclass1366_0);
	}

	// Token: 0x06004BEB RID: 19435 RVA: 0x0003516E File Offset: 0x0003336E
	internal static void smethod_1(GClass1366 gclass1366_0, bool bool_0)
	{
		if (gclass1366_0 != null)
		{
			if (bool_0)
			{
				GClass1390.list_0.Add(gclass1366_0);
				return;
			}
			GClass1390.list_1.Add(gclass1366_0);
		}
	}

	// Token: 0x06004BEC RID: 19436 RVA: 0x001E94F4 File Offset: 0x001E76F4
	internal static void smethod_2()
	{
		try
		{
			for (int i = 0; i < GClass1390.list_0.Count; i++)
			{
				if (GClass1390.list_0[i].method_49())
				{
					GClass1390.list_0.RemoveAt(i--);
				}
			}
		}
		catch
		{
		}
	}

	// Token: 0x06004BED RID: 19437 RVA: 0x001E954C File Offset: 0x001E774C
	public static void smethod_3()
	{
		foreach (GClass1366 gclass in GClass1390.list_0)
		{
			gclass.method_50();
		}
		foreach (GClass1366 gclass2 in GClass1390.list_1)
		{
			gclass2.method_50();
		}
		GClass1390.list_0.Clear();
		GClass1390.list_1.Clear();
	}

	// Token: 0x04003880 RID: 14464
	internal static List<GClass1366> list_0 = new List<GClass1366>();

	// Token: 0x04003881 RID: 14465
	internal static List<GClass1366> list_1 = new List<GClass1366>();
}
