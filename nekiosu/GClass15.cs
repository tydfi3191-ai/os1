using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x0200001D RID: 29
public static class GClass15
{
	// Token: 0x060000A6 RID: 166 RVA: 0x0003DAEC File Offset: 0x0003BCEC
	public static void ClearLists(List<IList> list_0)
	{
		if (list_0 == null)
		{
			return;
		}
		foreach (IList list in list_0)
		{
			if (list != null)
			{
				list.Clear();
			}
		}
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x0003DB44 File Offset: 0x0003BD44
	public static T[] StableSortedCopy<T>(IList<T> ilist_0) where T : IComparable<T>
	{
		KeyValuePair<int, T>[] array = new KeyValuePair<int, T>[ilist_0.Count];
		T[] array2 = new T[ilist_0.Count];
		ilist_0.CopyTo(array2, 0);
		for (int i = 0; i < ilist_0.Count; i++)
		{
			array[i] = new KeyValuePair<int, T>(i, ilist_0[i]);
		}
		Array.Sort<KeyValuePair<int, T>, T>(array, array2, new GClass15.GClass16<T>());
		return array2;
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x0003DBA4 File Offset: 0x0003BDA4
	public static void Method12592<T>(List<T> list_0, int int_0, ref T gparam_0)
	{
		T t = list_0[int_0];
		list_0[int_0] = gparam_0;
		gparam_0 = t;
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x0003DBD0 File Offset: 0x0003BDD0
	public static void Method12592<T>(List<T> list_0, List<T> list_1)
	{
		int i = 0;
		bool flag = 0 < list_0.Count && i < list_1.Count;
		while (flag)
		{
			T value = list_0[i];
			list_0[i] = list_1[i];
			list_1[i] = value;
			i++;
			flag = (i < list_0.Count && i < list_1.Count);
		}
		if (i < list_0.Count)
		{
			while (i < list_0.Count)
			{
				list_1.Add(list_0[i]);
				list_0.RemoveAt(i);
			}
			return;
		}
		if (i < list_1.Count)
		{
			while (i < list_1.Count)
			{
				list_0.Add(list_1[i]);
				list_1.RemoveAt(i);
			}
		}
	}

	// Token: 0x060000AA RID: 170 RVA: 0x00006D77 File Offset: 0x00004F77
	public static void MoveAllTo<T>(List<T> list_0, List<T> list_1)
	{
		list_1.AddRange(list_0);
		list_0.Clear();
	}

	// Token: 0x060000AB RID: 171 RVA: 0x0003DC84 File Offset: 0x0003BE84
	public static void RemoveCommonItems<T>(List<T> list_0, List<T> list_1)
	{
		int num = list_1.Count;
		int num2 = 0;
		while (num2 < list_0.Count && num > 0)
		{
			if (list_1.Remove(list_0[num2]))
			{
				num--;
				list_0.RemoveAt(num2);
				num2--;
			}
			num2++;
		}
	}

	// Token: 0x060000AC RID: 172 RVA: 0x0003DCCC File Offset: 0x0003BECC
	public static bool IsSorted<T>(IList<T> ilist_0, bool bool_0) where T : IComparable<T>
	{
		int i = 1;
		int count = ilist_0.Count;
		while (i < count)
		{
			T t = ilist_0[i - 1];
			int num = t.CompareTo(ilist_0[i]);
			if ((bool_0 && num > 0) || (!bool_0 && num < 0))
			{
				return false;
			}
			i++;
		}
		return true;
	}

	// Token: 0x0200001E RID: 30
	public sealed class GClass16<TItem> : IComparer<KeyValuePair<int, TItem>> where TItem : IComparable<TItem>
	{
		// Token: 0x060000AD RID: 173 RVA: 0x0003DD1C File Offset: 0x0003BF1C
		public int Compare(KeyValuePair<int, TItem> x, KeyValuePair<int, TItem> y)
		{
			TItem value = x.Value;
			int num = value.CompareTo(y.Value);
			if (num == 0)
			{
				return x.Key.CompareTo(y.Key);
			}
			return num;
		}
	}
}
