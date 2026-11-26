using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

// Token: 0x02000122 RID: 290
[GAttribute18(1)]
[GAttribute17(0)]
public static class GClass131
{
	// Token: 0x06000A68 RID: 2664 RVA: 0x0000CE18 File Offset: 0x0000B018
	public static bool Method3165<[GAttribute17(2)] T>(ICollection<T> icollection_0)
	{
		return icollection_0 == null || icollection_0.Count == 0;
	}

	// Token: 0x06000A69 RID: 2665 RVA: 0x0005A404 File Offset: 0x00058604
	public static void Method3166<[GAttribute17(2)] T>(this IList<T> ilist_0, IEnumerable<T> ienumerable_0)
	{
		if (ilist_0 == null)
		{
			throw new ArgumentNullException("#=z_TdWuEA=");
		}
		if (ienumerable_0 == null)
		{
			return;
		}
		foreach (T item in ienumerable_0)
		{
			ilist_0.Add(item);
		}
	}

	// Token: 0x06000A6A RID: 2666 RVA: 0x0000CE28 File Offset: 0x0000B028
	public static bool Method3167(Type type_0)
	{
		GClass228.Method12216(type_0, "type");
		return typeof(IDictionary).IsAssignableFrom(type_0) || GClass279.Method3895(type_0, typeof(IDictionary<, >));
	}

	// Token: 0x06000A6B RID: 2667 RVA: 0x0005A460 File Offset: 0x00058660
	[return: GAttribute17(2)]
	public static ConstructorInfo Method3168(Type type_0, Type type_1)
	{
		Type type_2 = typeof(IList<>).MakeGenericType(new Type[]
		{
			type_1
		});
		return GClass131.Method3168(type_0, type_1, type_2);
	}

	// Token: 0x06000A6C RID: 2668 RVA: 0x0005A490 File Offset: 0x00058690
	[return: GAttribute17(2)]
	public static ConstructorInfo Method3168(Type type_0, Type type_1, Type type_2)
	{
		Type left = typeof(IEnumerable<>).MakeGenericType(new Type[]
		{
			type_1
		});
		ConstructorInfo constructorInfo = null;
		foreach (ConstructorInfo constructorInfo2 in type_0.GetConstructors(BindingFlags.Instance | BindingFlags.Public))
		{
			IList<ParameterInfo> parameters = constructorInfo2.GetParameters();
			if (parameters.Count == 1)
			{
				Type parameterType = parameters[0].ParameterType;
				if (left == parameterType)
				{
					constructorInfo = constructorInfo2;
					return constructorInfo;
				}
				if (constructorInfo == null && parameterType.IsAssignableFrom(type_2))
				{
					constructorInfo = constructorInfo2;
				}
			}
		}
		return constructorInfo;
	}

	// Token: 0x06000A6D RID: 2669 RVA: 0x0000CE5E File Offset: 0x0000B05E
	public static bool Method3170<[GAttribute17(2)] T>(this IList<T> ilist_0, T gparam_0)
	{
		return ilist_0.Method3170(gparam_0, EqualityComparer<T>.Default);
	}

	// Token: 0x06000A6E RID: 2670 RVA: 0x0000CE6C File Offset: 0x0000B06C
	public static bool Method3170<[GAttribute17(2)] T>(this IList<T> ilist_0, T gparam_0, IEqualityComparer<T> iequalityComparer_0)
	{
		if (ilist_0.Method3172(gparam_0, iequalityComparer_0))
		{
			return false;
		}
		ilist_0.Add(gparam_0);
		return true;
	}

	// Token: 0x06000A6F RID: 2671 RVA: 0x0005A520 File Offset: 0x00058720
	public static bool Method3172<[GAttribute17(2)] TSource>(this IEnumerable<TSource> ienumerable_0, TSource gparam_0, IEqualityComparer<TSource> iequalityComparer_0)
	{
		if (iequalityComparer_0 == null)
		{
			iequalityComparer_0 = EqualityComparer<TSource>.Default;
		}
		if (ienumerable_0 == null)
		{
			throw new ArgumentNullException("#=zUCAUQIw=");
		}
		foreach (TSource x in ienumerable_0)
		{
			if (iequalityComparer_0.Equals(x, gparam_0))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000A70 RID: 2672 RVA: 0x0005A58C File Offset: 0x0005878C
	public static bool Method3173<[GAttribute17(2)] T>(this IList<T> ilist_0, IEnumerable<T> ienumerable_0, IEqualityComparer<T> iequalityComparer_0)
	{
		bool result = true;
		foreach (T gparam_ in ienumerable_0)
		{
			if (!ilist_0.Method3170(gparam_, iequalityComparer_0))
			{
				result = false;
			}
		}
		return result;
	}

	// Token: 0x06000A71 RID: 2673 RVA: 0x0005A5E0 File Offset: 0x000587E0
	public static int Method3174<[GAttribute17(2)] T>(this IEnumerable<T> ienumerable_0, Func<T, bool> func_0)
	{
		int num = 0;
		foreach (T arg in ienumerable_0)
		{
			if (func_0(arg))
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	// Token: 0x06000A72 RID: 2674 RVA: 0x0005A638 File Offset: 0x00058838
	public static bool Method3175<[GAttribute17(2)] T>(this List<T> list_0, T gparam_0, IEqualityComparer iequalityComparer_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			if (iequalityComparer_0.Equals(gparam_0, list_0[i]))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000A73 RID: 2675 RVA: 0x0005A674 File Offset: 0x00058874
	public static int Method3176<[GAttribute17(2)] T>(this List<T> list_0, T gparam_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			if (gparam_0 == list_0[i])
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000A74 RID: 2676 RVA: 0x0005A6AC File Offset: 0x000588AC
	public static void Method3177<[GAttribute17(2)] T>(this List<T> list_0)
	{
		int i = 0;
		int num = list_0.Count - 1;
		while (i < num)
		{
			T value = list_0[i];
			list_0[i] = list_0[num];
			list_0[num] = value;
			i++;
			num--;
		}
	}

	// Token: 0x06000A75 RID: 2677 RVA: 0x0005A6F0 File Offset: 0x000588F0
	private static IList<int> Method3178(IList ilist_0, int int_0)
	{
		IList<int> list = new List<int>();
		IList list2 = ilist_0;
		for (;;)
		{
			list.Add(list2.Count);
			if (list.Count == int_0 || list2.Count == 0)
			{
				break;
			}
			IList list3 = list2[0] as IList;
			if (list3 == null)
			{
				break;
			}
			list2 = list3;
		}
		return list;
	}

	// Token: 0x06000A76 RID: 2678 RVA: 0x0005A73C File Offset: 0x0005893C
	private static void Method3179(IList ilist_0, Array array_0, int[] int_0)
	{
		int num = int_0.Length;
		if (num == array_0.Rank)
		{
			array_0.SetValue(GClass131.Method3180(ilist_0, int_0), int_0);
			return;
		}
		int length = array_0.GetLength(num);
		if (((IList)GClass131.Method3180(ilist_0, int_0)).Count != length)
		{
			throw new Exception("Cannot deserialize non-cubical array as multidimensional array.");
		}
		int[] array = new int[num + 1];
		for (int i = 0; i < num; i++)
		{
			array[i] = int_0[i];
		}
		for (int j = 0; j < array_0.GetLength(num); j++)
		{
			array[num] = j;
			GClass131.Method3179(ilist_0, array_0, array);
		}
	}

	// Token: 0x06000A77 RID: 2679 RVA: 0x0005A7CC File Offset: 0x000589CC
	private static object Method3180(IList ilist_0, int[] int_0)
	{
		IList list = ilist_0;
		for (int i = 0; i < int_0.Length; i++)
		{
			int index = int_0[i];
			if (i == int_0.Length - 1)
			{
				return list[index];
			}
			list = (IList)list[index];
		}
		return list;
	}

	// Token: 0x06000A78 RID: 2680 RVA: 0x0005A810 File Offset: 0x00058A10
	public static Array Method3181(IList ilist_0, Type type_0, int int_0)
	{
		IList<int> list = GClass131.Method3178(ilist_0, int_0);
		while (list.Count < int_0)
		{
			list.Add(0);
		}
		Array array = Array.CreateInstance(type_0, list.ToArray<int>());
		GClass131.Method3179(ilist_0, array, GClass131.GetItemArray2540_3182<int>());
		return array;
	}

	// Token: 0x06000A79 RID: 2681 RVA: 0x0000CE82 File Offset: 0x0000B082
	public static T[] GetItemArray2540_3182<[GAttribute17(2)] T>()
	{
		return GClass131.GClass132<T>._itemArray2540;
	}

	// Token: 0x02000123 RID: 291
	[GAttribute18(0)]
	public static class GClass132<[GAttribute17(2)] TItem>
	{
		// Token: 0x04000521 RID: 1313
		[GAttribute17(1)]
		public static readonly TItem[] _itemArray2540 = new TItem[0];
	}
}
