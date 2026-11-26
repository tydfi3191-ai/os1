using System;
using System.Collections.Generic;

// Token: 0x020007AA RID: 1962
internal static class Class105<T>
{
	// Token: 0x0600394B RID: 14667 RVA: 0x0002996C File Offset: 0x00027B6C
	public static void smethod_0(T[] gparam_0, IComparer<T> icomparer_0)
	{
		if (gparam_0.Length == 0)
		{
			return;
		}
		Class105<T>.smethod_1(gparam_0, 0, gparam_0.Length - 1, icomparer_0, 32);
	}

	// Token: 0x0600394C RID: 14668 RVA: 0x0017EB68 File Offset: 0x0017CD68
	private static void smethod_1(T[] gparam_0, int int_1, int int_2, IComparer<T> icomparer_0, int int_3)
	{
		while (int_3 != 0)
		{
			int num = int_1;
			int num2 = int_2;
			int num3 = num + (num2 - num >> 1);
			Class105<T>.smethod_5(gparam_0, icomparer_0, num, num3);
			Class105<T>.smethod_5(gparam_0, icomparer_0, num, num2);
			Class105<T>.smethod_5(gparam_0, icomparer_0, num3, num2);
			T t = gparam_0[num3];
			for (;;)
			{
				if (icomparer_0.Compare(gparam_0[num], t) >= 0)
				{
					while (icomparer_0.Compare(t, gparam_0[num2]) < 0)
					{
						num2--;
					}
					if (num > num2)
					{
						break;
					}
					if (num < num2)
					{
						T t2 = gparam_0[num];
						gparam_0[num] = gparam_0[num2];
						gparam_0[num2] = t2;
					}
					num++;
					num2--;
					if (num > num2)
					{
						break;
					}
				}
				else
				{
					num++;
				}
			}
			int_3--;
			if (num2 - int_1 <= int_2 - num)
			{
				if (int_1 < num2)
				{
					Class105<T>.smethod_1(gparam_0, int_1, num2, icomparer_0, int_3);
				}
				int_1 = num;
			}
			else
			{
				if (num < int_2)
				{
					Class105<T>.smethod_1(gparam_0, num, int_2, icomparer_0, int_3);
				}
				int_2 = num2;
			}
			if (int_1 >= int_2)
			{
				return;
			}
		}
		Class105<T>.smethod_2(gparam_0, int_1, int_2, icomparer_0);
	}

	// Token: 0x0600394D RID: 14669 RVA: 0x0017EC58 File Offset: 0x0017CE58
	private static void smethod_2(T[] gparam_0, int int_1, int int_2, IComparer<T> icomparer_0)
	{
		int num = int_2 - int_1 + 1;
		for (int i = num / 2; i >= 1; i--)
		{
			Class105<T>.smethod_3(gparam_0, i, num, int_1, icomparer_0);
		}
		for (int j = num; j > 1; j--)
		{
			Class105<T>.smethod_4(gparam_0, int_1, int_1 + j - 1);
			Class105<T>.smethod_3(gparam_0, 1, j - 1, int_1, icomparer_0);
		}
	}

	// Token: 0x0600394E RID: 14670 RVA: 0x0017ECA8 File Offset: 0x0017CEA8
	private static void smethod_3(T[] gparam_0, int int_1, int int_2, int int_3, IComparer<T> icomparer_0)
	{
		T t = gparam_0[int_3 + int_1 - 1];
		while (int_1 <= int_2 / 2)
		{
			int num = 2 * int_1;
			if (num < int_2 && icomparer_0.Compare(gparam_0[int_3 + num - 1], gparam_0[int_3 + num]) < 0)
			{
				num++;
			}
			if (icomparer_0.Compare(t, gparam_0[int_3 + num - 1]) >= 0)
			{
				break;
			}
			gparam_0[int_3 + int_1 - 1] = gparam_0[int_3 + num - 1];
			int_1 = num;
		}
		gparam_0[int_3 + int_1 - 1] = t;
	}

	// Token: 0x0600394F RID: 14671 RVA: 0x0017ED30 File Offset: 0x0017CF30
	private static void smethod_4(T[] gparam_0, int int_1, int int_2)
	{
		if (int_1 != int_2)
		{
			T t = gparam_0[int_1];
			gparam_0[int_1] = gparam_0[int_2];
			gparam_0[int_2] = t;
		}
	}

	// Token: 0x06003950 RID: 14672 RVA: 0x0017ED60 File Offset: 0x0017CF60
	private static void smethod_5(T[] gparam_0, IComparer<T> icomparer_0, int int_1, int int_2)
	{
		if (int_1 != int_2 && icomparer_0.Compare(gparam_0[int_1], gparam_0[int_2]) > 0)
		{
			T t = gparam_0[int_1];
			gparam_0[int_1] = gparam_0[int_2];
			gparam_0[int_2] = t;
		}
	}

	// Token: 0x04002A7F RID: 10879
	private const int int_0 = 32;
}
