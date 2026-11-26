using System;

// Token: 0x02000BC8 RID: 3016
public static class GClass1545
{
	// Token: 0x060052EC RID: 21228 RVA: 0x0003981A File Offset: 0x00037A1A
	internal static int smethod_0(int int_0)
	{
		return GClass1545.random_0.Next(int_0);
	}

	// Token: 0x060052ED RID: 21229 RVA: 0x00039827 File Offset: 0x00037A27
	internal static int smethod_1(int int_0, int int_1)
	{
		return GClass1545.random_0.Next(int_0, int_1);
	}

	// Token: 0x060052EE RID: 21230 RVA: 0x00039835 File Offset: 0x00037A35
	internal static double smethod_2()
	{
		return GClass1545.random_0.NextDouble();
	}

	// Token: 0x060052EF RID: 21231 RVA: 0x00039841 File Offset: 0x00037A41
	internal static double smethod_3(double double_0)
	{
		if (double_0 < 0.0)
		{
			throw new ArgumentOutOfRangeException("#=zyRqf7oE=", "The given maximum value must be greater than or equal to 0.");
		}
		return GClass1545.random_0.NextDouble() * double_0;
	}

	// Token: 0x060052F0 RID: 21232 RVA: 0x0003986B File Offset: 0x00037A6B
	internal static float smethod_4()
	{
		return (float)GClass1545.random_0.NextDouble();
	}

	// Token: 0x060052F1 RID: 21233 RVA: 0x00039878 File Offset: 0x00037A78
	internal static float smethod_5(float float_0)
	{
		if (float_0 < 0f)
		{
			throw new ArgumentOutOfRangeException("#=zyRqf7oE=", "The given maximum value must be greater than or equal to 0.");
		}
		return GClass1545.smethod_4() * float_0;
	}

	// Token: 0x060052F2 RID: 21234 RVA: 0x00039899 File Offset: 0x00037A99
	internal static float smethod_6(float float_0, float float_1)
	{
		if (float_0 > float_1)
		{
			throw new ArgumentOutOfRangeException("#=z6tWuDg4=", "The given minimum value must be less than or equal to the given maximum value.");
		}
		return float_0 + GClass1545.smethod_4() * (float_1 - float_0);
	}

	// Token: 0x060052F3 RID: 21235 RVA: 0x000398BA File Offset: 0x00037ABA
	internal static bool smethod_7(double double_0)
	{
		return GClass1545.smethod_2() < double_0;
	}

	// Token: 0x04003F19 RID: 16153
	private static Random random_0 = new Random();
}
