using System;

// Token: 0x02000439 RID: 1081
public static class GClass610
{
	// Token: 0x060021B1 RID: 8625 RVA: 0x000B51E8 File Offset: 0x000B33E8
	public static float smethod_0(string string_0, float float_0, bool bool_0)
	{
		float num = float.Parse(string_0, GClass1187.numberFormatInfo_0);
		if (!bool_0)
		{
			return num;
		}
		if (num < 0f - float_0)
		{
			throw new OverflowException("Value is too low");
		}
		if (num > float_0)
		{
			throw new OverflowException("Value is too high");
		}
		if (float.IsNaN(num))
		{
			throw new FormatException("Not a number");
		}
		return num;
	}

	// Token: 0x060021B2 RID: 8626 RVA: 0x000B5240 File Offset: 0x000B3440
	public static double smethod_1(string string_0, double double_0, bool bool_0)
	{
		double num = double.Parse(string_0, GClass1187.numberFormatInfo_0);
		if (!bool_0)
		{
			return num;
		}
		if (num < 0.0 - double_0)
		{
			throw new OverflowException("Value is too low");
		}
		if (num > double_0)
		{
			throw new OverflowException("Value is too high");
		}
		if (double.IsNaN(num))
		{
			throw new FormatException("Not a number");
		}
		return num;
	}

	// Token: 0x060021B3 RID: 8627 RVA: 0x000B529C File Offset: 0x000B349C
	public static int smethod_2(string string_0, int int_0, bool bool_0)
	{
		int num = int.Parse(string_0, GClass1187.numberFormatInfo_0);
		if (!bool_0)
		{
			return num;
		}
		if (num < -int_0)
		{
			throw new OverflowException("Value is too low");
		}
		if (num > int_0)
		{
			throw new OverflowException("Value is too high");
		}
		return num;
	}
}
