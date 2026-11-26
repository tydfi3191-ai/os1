using System;

// Token: 0x02000853 RID: 2131
public static class GClass1147
{
	// Token: 0x06003DD9 RID: 15833 RVA: 0x0002C5A3 File Offset: 0x0002A7A3
	public static double smethod_0(double double_0, int int_0)
	{
		return 60000.0 / (double)int_0 / double_0;
	}

	// Token: 0x06003DDA RID: 15834 RVA: 0x0002C5B3 File Offset: 0x0002A7B3
	public static double smethod_1(double double_0, int int_0)
	{
		return 60000.0 / (double_0 * (double)int_0);
	}

	// Token: 0x06003DDB RID: 15835 RVA: 0x0002C5C3 File Offset: 0x0002A7C3
	public static double smethod_2(double double_0, double double_1, double double_2, double double_3)
	{
		return double_3 / (1.0 + Math.Exp(double_2 * (double_1 - double_0)));
	}

	// Token: 0x06003DDC RID: 15836 RVA: 0x0002C5DB File Offset: 0x0002A7DB
	public static double smethod_3(double double_0, double double_1)
	{
		return double_1 / (1.0 + Math.Exp(double_0));
	}

	// Token: 0x06003DDD RID: 15837 RVA: 0x00196F0C File Offset: 0x0019510C
	public static double smethod_4(double double_0, double[] double_1)
	{
		double num = 0.0;
		foreach (double double_2 in double_1)
		{
			num += GClass1147.smethod_10(double_2, double_0);
		}
		return GClass1147.smethod_10(num, 1.0 / double_0);
	}

	// Token: 0x06003DDE RID: 15838 RVA: 0x0002C5EF File Offset: 0x0002A7EF
	public static double smethod_5(double double_0, double double_1, double double_2, double double_3)
	{
		return double_3 * Math.Exp(2.718281828459045 * (0.0 - Math.Pow(double_0 - double_1, 2.0) / Math.Pow(double_2, 2.0)));
	}

	// Token: 0x06003DDF RID: 15839 RVA: 0x00196F54 File Offset: 0x00195154
	public static double smethod_6(double double_0)
	{
		double_0 = 0.5 - Math.Abs(double_0 - 0.5);
		double_0 = GClass1614.smethod_19(double_0 * 2.0, 0.0, 1.0);
		return double_0 * double_0 * (3.0 - 2.0 * double_0);
	}

	// Token: 0x06003DE0 RID: 15840 RVA: 0x0002C62D File Offset: 0x0002A82D
	public static double smethod_7(double double_0, double double_1, double double_2)
	{
		double_0 = GClass1614.smethod_19((double_0 - double_1) / (double_2 - double_1), 0.0, 1.0);
		return double_0 * double_0 * (3.0 - 2.0 * double_0);
	}

	// Token: 0x06003DE1 RID: 15841 RVA: 0x00196FBC File Offset: 0x001951BC
	public static double smethod_8(double double_0, double double_1, double double_2)
	{
		double_0 = GClass1614.smethod_19((double_0 - double_1) / (double_2 - double_1), 0.0, 1.0);
		return double_0 * double_0 * double_0 * (double_0 * (6.0 * double_0 - 15.0) + 10.0);
	}

	// Token: 0x06003DE2 RID: 15842 RVA: 0x0002C668 File Offset: 0x0002A868
	public static double smethod_9(double double_0, double double_1, double double_2)
	{
		return GClass1614.smethod_19((double_0 - double_1) / (double_2 - double_1), 0.0, 1.0);
	}

	// Token: 0x06003DE3 RID: 15843 RVA: 0x0002C688 File Offset: 0x0002A888
	public static double smethod_10(double double_0, double double_1)
	{
		return Math.Pow(double_0, double_1);
	}

	// Token: 0x06003DE4 RID: 15844 RVA: 0x00197010 File Offset: 0x00195210
	public static double smethod_11(double double_0, int int_0)
	{
		double result;
		switch (int_0)
		{
		case 0:
			result = 1.0;
			break;
		case 1:
			result = double_0;
			break;
		case 2:
			result = double_0 * double_0;
			break;
		case 3:
			result = double_0 * double_0 * double_0;
			break;
		case 4:
			result = double_0 * double_0 * double_0 * double_0;
			break;
		case 5:
			result = double_0 * double_0 * double_0 * double_0 * double_0;
			break;
		default:
			result = Math.Pow(double_0, (double)int_0);
			break;
		}
		return result;
	}

	// Token: 0x06003DE5 RID: 15845 RVA: 0x0002C691 File Offset: 0x0002A891
	public static double smethod_12(double double_0)
	{
		return GClass1147.smethod_10(double_0, 0.3333333333333333);
	}

	// Token: 0x06003DE6 RID: 15846 RVA: 0x0002C6A2 File Offset: 0x0002A8A2
	public static double smethod_13(double double_0)
	{
		return double_0 * 3.141592653589793 / 180.0;
	}

	// Token: 0x06003DE7 RID: 15847 RVA: 0x0019707C File Offset: 0x0019527C
	public static double smethod_14(double double_0)
	{
		if (double_0 == 0.0)
		{
			return 0.0;
		}
		if (double.IsPositiveInfinity(double_0))
		{
			return 1.0;
		}
		if (double.IsNegativeInfinity(double_0))
		{
			return -1.0;
		}
		if (double.IsNaN(double_0))
		{
			return double.NaN;
		}
		double num = 1.0 / (1.0 + 0.3275911 * Math.Abs(double_0));
		double num2 = num * (0.254829592 + num * (-0.284496736 + num * (1.421413741 + num * (-1.453152027 + num * 1.061405429))));
		double num3 = 1.0 - num2 * Math.Exp(-double_0 * double_0);
		if (double_0 < 0.0)
		{
			return -num3;
		}
		return num3;
	}

	// Token: 0x06003DE8 RID: 15848 RVA: 0x0019715C File Offset: 0x0019535C
	public static double smethod_15(double double_0)
	{
		if (double_0 <= -1.0)
		{
			return double.NegativeInfinity;
		}
		if (double_0 >= 1.0)
		{
			return double.PositiveInfinity;
		}
		if (double_0 == 0.0)
		{
			return 0.0;
		}
		double num = (double)Math.Sign(double_0);
		double_0 = Math.Abs(double_0);
		double num2 = Math.Log(1.0 - double_0 * double_0);
		double num3 = 4.330746750799873 + num2 / 2.0;
		double num4 = num2 / 0.147;
		double d = Math.Sqrt(num3 * num3 - num4) - num3;
		double num5 = (double_0 >= 0.85) ? GClass1147.smethod_11((double_0 - 0.85) / 0.293, 8) : 0.0;
		return num * (Math.Sqrt(d) + num5);
	}
}
