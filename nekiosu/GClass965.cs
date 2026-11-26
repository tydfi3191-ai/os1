using System;
using System.Collections.Generic;

// Token: 0x020006FE RID: 1790
public static class GClass965
{
	// Token: 0x060034DA RID: 13530 RVA: 0x0015C664 File Offset: 0x0015A864
	public static List<List<T>> smethod_0<T>(IList<T> ilist_0) where T : GInterface51
	{
		List<List<T>> list = new List<List<T>>();
		int i = 0;
		while (i < ilist_0.Count)
		{
			list.Add(GClass965.smethod_1<T>(ilist_0, ref i));
		}
		return list;
	}

	// Token: 0x060034DB RID: 13531 RVA: 0x0015C694 File Offset: 0x0015A894
	private static List<T> smethod_1<T>(IList<T> ilist_0, ref int int_0) where T : GInterface51
	{
		List<T> list = new List<T>
		{
			ilist_0[int_0]
		};
		for (int_0++; int_0 < ilist_0.Count - 1; int_0++)
		{
			T t = ilist_0[int_0];
			double startGap = t.GetStartGap();
			t = ilist_0[int_0 + 1];
			if (!GClass1544.smethod_1(startGap, t.GetStartGap(), 5.0))
			{
				t = ilist_0[int_0 + 1];
				double startGap2 = t.GetStartGap();
				t = ilist_0[int_0];
				if (startGap2 > t.GetStartGap() + 5.0)
				{
					list.Add(ilist_0[int_0]);
					int_0++;
				}
				return list;
			}
			list.Add(ilist_0[int_0]);
		}
		if (ilist_0.Count > 2 && int_0 < ilist_0.Count)
		{
			T t = ilist_0[ilist_0.Count - 1];
			double startGap3 = t.GetStartGap();
			t = ilist_0[ilist_0.Count - 2];
			if (GClass1544.smethod_1(startGap3, t.GetStartGap(), 5.0))
			{
				list.Add(ilist_0[int_0]);
				int_0++;
			}
		}
		return list;
	}
}
