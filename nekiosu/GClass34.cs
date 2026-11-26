using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

// Token: 0x02000037 RID: 55
[ComVisible(false)]
public static class GClass34
{
	// Token: 0x06000178 RID: 376 RVA: 0x00040258 File Offset: 0x0003E458
	public static T FindFromIndex<T>(this List<T> list_0, Predicate<T> predicate_0, int int_0)
	{
		if (!list_0.IsValidIndex(int_0))
		{
			return default(T);
		}
		int int_ = list_0.FindIndex(int_0, list_0.Count - int_0 - 1, predicate_0);
		return list_0.GetAtIndexOrDefault(int_);
	}

	// Token: 0x06000179 RID: 377 RVA: 0x00040294 File Offset: 0x0003E494
	public static int Method11157<T>(this List<T> list_0, T gparam_0)
	{
		int num = list_0.BinarySearch(gparam_0);
		if (num < 0)
		{
			num = ~num;
		}
		list_0.Insert(num, gparam_0);
		return num;
	}

	// Token: 0x0600017A RID: 378 RVA: 0x000402BC File Offset: 0x0003E4BC
	public static int Method11157<T>(this List<T> list_0, T gparam_0, IComparer<T> icomparer_0)
	{
		int num = list_0.BinarySearch(gparam_0, icomparer_0);
		if (num < 0)
		{
			num = ~num;
		}
		list_0.Insert(num, gparam_0);
		return num;
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00007408 File Offset: 0x00005608
	public static bool IsValidIndex<T>(this List<T> list_0, int int_0)
	{
		return int_0 >= 0 && int_0 < list_0.Count;
	}

	// Token: 0x0600017C RID: 380 RVA: 0x000402E4 File Offset: 0x0003E4E4
	public static T GetAtIndexOrDefault<T>(this List<T> list_0, int int_0)
	{
		if (!list_0.IsValidIndex(int_0))
		{
			return default(T);
		}
		return list_0[int_0];
	}

	// Token: 0x0600017D RID: 381 RVA: 0x0004030C File Offset: 0x0003E50C
	public static bool ElementsEqual<T>(this List<T> list_0, List<T> list_1)
	{
		GClass34.GClass35<T> gclass = new GClass34.GClass35<T>();
		gclass._list8791 = list_1;
		return list_0.Count == gclass._list8791.Count && !list_0.Where(new Func<T, int, bool>(gclass.Method11155)).Any<T>();
	}

	// Token: 0x0600017E RID: 382 RVA: 0x00007419 File Offset: 0x00005619
	public static double GetElapsedMilliseconds(this Stopwatch stopwatch_0)
	{
		return (double)stopwatch_0.ElapsedTicks / (double)Stopwatch.Frequency * 1000.0;
	}

	// Token: 0x0600017F RID: 383 RVA: 0x00040358 File Offset: 0x0003E558
	public static string ToDimensionString(this Size size_0)
	{
		return size_0.Width.ToString() + "x" + size_0.Height.ToString();
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00040390 File Offset: 0x0003E590
	public static void WriteLineUtf8(this Stream stream_0, string string_0)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(string_0 + "\r\n");
		stream_0.Write(bytes, 0, bytes.Length);
	}

	// Token: 0x06000181 RID: 385 RVA: 0x000403C0 File Offset: 0x0003E5C0
	public static string ToUnsecureString(this SecureString secureString_0)
	{
		IntPtr ptr = Marshal.SecureStringToBSTR(secureString_0);
		string result;
		try
		{
			result = Marshal.PtrToStringBSTR(ptr);
		}
		finally
		{
			Marshal.FreeBSTR(ptr);
		}
		return result;
	}

	// Token: 0x02000038 RID: 56
	public sealed class GClass35<TItem>
	{
		// Token: 0x06000182 RID: 386 RVA: 0x000403F8 File Offset: 0x0003E5F8
		internal bool Method11155(TItem gparam_0, int int_0)
		{
			ref TItem ptr = ref gparam_0;
			if (default(TItem) == null)
			{
				TItem titem = gparam_0;
				ptr = ref titem;
			}
			return !ptr.Equals(this._list8791[int_0]);
		}

		// Token: 0x0400008E RID: 142
		public List<TItem> _list8791;
	}
}
