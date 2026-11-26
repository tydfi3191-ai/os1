using System;

// Token: 0x02000125 RID: 293
public static class GClass134
{
	// Token: 0x06000A81 RID: 2689 RVA: 0x0005ABAC File Offset: 0x00058DAC
	public static int Method3211(ulong ulong_0)
	{
		if (ulong_0 < 10000000000UL)
		{
			if (ulong_0 < 10UL)
			{
				return 1;
			}
			if (ulong_0 < 100UL)
			{
				return 2;
			}
			if (ulong_0 < 1000UL)
			{
				return 3;
			}
			if (ulong_0 < 10000UL)
			{
				return 4;
			}
			if (ulong_0 < 100000UL)
			{
				return 5;
			}
			if (ulong_0 < 1000000UL)
			{
				return 6;
			}
			if (ulong_0 < 10000000UL)
			{
				return 7;
			}
			if (ulong_0 < 100000000UL)
			{
				return 8;
			}
			if (ulong_0 < 1000000000UL)
			{
				return 9;
			}
			return 10;
		}
		else
		{
			if (ulong_0 < 100000000000UL)
			{
				return 11;
			}
			if (ulong_0 < 1000000000000UL)
			{
				return 12;
			}
			if (ulong_0 < 10000000000000UL)
			{
				return 13;
			}
			if (ulong_0 < 100000000000000UL)
			{
				return 14;
			}
			if (ulong_0 < 1000000000000000UL)
			{
				return 15;
			}
			if (ulong_0 < 10000000000000000UL)
			{
				return 16;
			}
			if (ulong_0 < 100000000000000000UL)
			{
				return 17;
			}
			if (ulong_0 < 1000000000000000000UL)
			{
				return 18;
			}
			if (ulong_0 < 10000000000000000000UL)
			{
				return 19;
			}
			return 20;
		}
	}

	// Token: 0x06000A82 RID: 2690 RVA: 0x0000CEAE File Offset: 0x0000B0AE
	public static char Method3212(int int_0)
	{
		if (int_0 <= 9)
		{
			return (char)(int_0 + 48);
		}
		return (char)(int_0 - 10 + 97);
	}

	// Token: 0x06000A83 RID: 2691 RVA: 0x0000CEC3 File Offset: 0x0000B0C3
	public static int? Method3213(int? nullable_0, int? nullable_1)
	{
		if (nullable_0 == null)
		{
			return nullable_1;
		}
		if (nullable_1 == null)
		{
			return nullable_0;
		}
		return new int?(Math.Min(nullable_0.GetValueOrDefault(), nullable_1.GetValueOrDefault()));
	}

	// Token: 0x06000A84 RID: 2692 RVA: 0x0000CEF3 File Offset: 0x0000B0F3
	public static int? Method3214(int? nullable_0, int? nullable_1)
	{
		if (nullable_0 == null)
		{
			return nullable_1;
		}
		if (nullable_1 == null)
		{
			return nullable_0;
		}
		return new int?(Math.Max(nullable_0.GetValueOrDefault(), nullable_1.GetValueOrDefault()));
	}

	// Token: 0x06000A85 RID: 2693 RVA: 0x0000CF23 File Offset: 0x0000B123
	public static double? Method3214(double? nullable_0, double? nullable_1)
	{
		if (nullable_0 == null)
		{
			return nullable_1;
		}
		if (nullable_1 == null)
		{
			return nullable_0;
		}
		return new double?(Math.Max(nullable_0.GetValueOrDefault(), nullable_1.GetValueOrDefault()));
	}

	// Token: 0x06000A86 RID: 2694 RVA: 0x0005ACD4 File Offset: 0x00058ED4
	public static bool Method3216(double double_0, double double_1)
	{
		if (double_0 == double_1)
		{
			return true;
		}
		double num = (Math.Abs(double_0) + Math.Abs(double_1) + 10.0) * 2.220446049250313E-16;
		double num2 = double_0 - double_1;
		return 0.0 - num < num2 && num > num2;
	}
}
