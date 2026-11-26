using System;
using System.Globalization;

// Token: 0x02000839 RID: 2105
public static class GClass1121
{
	// Token: 0x170002CA RID: 714
	// (get) Token: 0x06003D22 RID: 15650 RVA: 0x0002BCD4 File Offset: 0x00029ED4
	public static bool Enabled
	{
		get
		{
			return GClass1121.bool_0;
		}
	}

	// Token: 0x170002CB RID: 715
	// (get) Token: 0x06003D23 RID: 15651 RVA: 0x0002BCDB File Offset: 0x00029EDB
	public static double Semitones
	{
		get
		{
			return GClass1121.double_4;
		}
	}

	// Token: 0x06003D24 RID: 15652 RVA: 0x0002BCE2 File Offset: 0x00029EE2
	public static void smethod_0(bool bool_1)
	{
		if (GClass1121.bool_0 != bool_1)
		{
			GClass1121.bool_0 = bool_1;
			GClass942.smethod_2();
		}
	}

	// Token: 0x06003D25 RID: 15653 RVA: 0x00194C0C File Offset: 0x00192E0C
	public static void smethod_1(double double_5)
	{
		double num = Math.Round(Math.Max(-12.0, Math.Min(12.0, double_5)) / 0.5) * 0.5;
		if (Math.Abs(num - GClass1121.double_4) > 0.001)
		{
			GClass1121.double_4 = num;
			GClass942.smethod_2();
		}
	}

	// Token: 0x170002CC RID: 716
	// (get) Token: 0x06003D26 RID: 15654 RVA: 0x0002BCF7 File Offset: 0x00029EF7
	public static float Current
	{
		get
		{
			if (!GClass1121.bool_0)
			{
				return 0f;
			}
			return (float)GClass1121.double_4;
		}
	}

	// Token: 0x06003D27 RID: 15655 RVA: 0x0002BD0C File Offset: 0x00029F0C
	public static string smethod_2(double double_5)
	{
		return ((double_5 > 0.0) ? "+" : string.Empty) + double_5.ToString("0.#", CultureInfo.InvariantCulture);
	}

	// Token: 0x04002D0C RID: 11532
	public const double double_0 = -12.0;

	// Token: 0x04002D0D RID: 11533
	public const double double_1 = 12.0;

	// Token: 0x04002D0E RID: 11534
	public const double double_2 = 0.5;

	// Token: 0x04002D0F RID: 11535
	public const double double_3 = 2.0;

	// Token: 0x04002D10 RID: 11536
	private static bool bool_0;

	// Token: 0x04002D11 RID: 11537
	private static double double_4 = 2.0;
}
