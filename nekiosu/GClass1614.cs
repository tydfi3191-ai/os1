using System;
using System.Collections.Generic;
using System.Drawing;

// Token: 0x02000C70 RID: 3184
public sealed class GClass1614
{
	// Token: 0x060054FD RID: 21757 RVA: 0x0003A5A0 File Offset: 0x000387A0
	internal static List<GStruct84> smethod_0(List<GStruct84> list_0)
	{
		return new GClass1614.GClass1615(list_0).method_2();
	}

	// Token: 0x060054FE RID: 21758 RVA: 0x00214BB0 File Offset: 0x00212DB0
	internal static List<GStruct84> smethod_1(List<GStruct84> list_0)
	{
		int count = list_0.Count;
		GStruct84[] array = new GStruct84[count];
		List<GStruct84> list = new List<GStruct84>();
		int num = 50 * count;
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < count; j++)
			{
				array[j] = list_0[j];
			}
			for (int k = 0; k < count; k++)
			{
				for (int l = 0; l < count - k - 1; l++)
				{
					GStruct84.Lerp(ref array[l], ref array[l + 1], (float)i / (float)num, out array[l]);
				}
			}
			list.Add(array[0]);
		}
		return list;
	}

	// Token: 0x060054FF RID: 21759 RVA: 0x0003A5AD File Offset: 0x000387AD
	internal static bool smethod_2(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct84 gstruct84_2)
	{
		return (gstruct84_1.X - gstruct84_0.X) * (gstruct84_2.Y - gstruct84_0.Y) - (gstruct84_2.X - gstruct84_0.X) * (gstruct84_1.Y - gstruct84_0.Y) == 0f;
	}

	// Token: 0x06005500 RID: 21760 RVA: 0x0003A5ED File Offset: 0x000387ED
	internal static Color smethod_3(GStruct88 gstruct88_0)
	{
		return Color.FromArgb((int)gstruct88_0.A, (int)gstruct88_0.R, (int)gstruct88_0.G, (int)gstruct88_0.B);
	}

	// Token: 0x06005501 RID: 21761 RVA: 0x00214C64 File Offset: 0x00212E64
	internal static void smethod_4(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct84 gstruct84_2, out GStruct84 gstruct84_3, out float float_0, out double double_1, out double double_2)
	{
		float num = 2f * (gstruct84_0.X * (gstruct84_1.Y - gstruct84_2.Y) + gstruct84_1.X * (gstruct84_2.Y - gstruct84_0.Y) + gstruct84_2.X * (gstruct84_0.Y - gstruct84_1.Y));
		float num2 = gstruct84_0.LengthSquared();
		float num3 = gstruct84_1.LengthSquared();
		float num4 = gstruct84_2.LengthSquared();
		gstruct84_3 = new GStruct84((num2 * (gstruct84_1.Y - gstruct84_2.Y) + num3 * (gstruct84_2.Y - gstruct84_0.Y) + num4 * (gstruct84_0.Y - gstruct84_1.Y)) / num, (num2 * (gstruct84_2.X - gstruct84_1.X) + num3 * (gstruct84_0.X - gstruct84_2.X) + num4 * (gstruct84_1.X - gstruct84_0.X)) / num);
		float_0 = GStruct84.Distance(gstruct84_3, gstruct84_0);
		double_1 = GClass1614.smethod_5(gstruct84_0, gstruct84_3);
		double num5 = GClass1614.smethod_5(gstruct84_1, gstruct84_3);
		double_2 = GClass1614.smethod_5(gstruct84_2, gstruct84_3);
		while (num5 < double_1)
		{
			num5 += 6.2831854820251465;
		}
		while (double_2 < double_1)
		{
			double_2 += 6.2831854820251465;
		}
		if (num5 > double_2)
		{
			double_2 -= 6.2831854820251465;
		}
	}

	// Token: 0x06005502 RID: 21762 RVA: 0x0003A60C File Offset: 0x0003880C
	internal static double smethod_5(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return Math.Atan2((double)(gstruct84_0.Y - gstruct84_1.Y), (double)(gstruct84_0.X - gstruct84_1.X));
	}

	// Token: 0x06005503 RID: 21763 RVA: 0x0003A62F File Offset: 0x0003882F
	internal static GStruct84 smethod_6(GStruct84 gstruct84_0, float float_0, double double_1)
	{
		return new GStruct84((float)(Math.Cos(double_1) * (double)float_0), (float)(Math.Sin(double_1) * (double)float_0)) + gstruct84_0;
	}

	// Token: 0x06005504 RID: 21764 RVA: 0x0003A650 File Offset: 0x00038850
	internal static float smethod_7(float float_0, float float_1, float float_2, float float_3)
	{
		return (float)GClass1614.smethod_13((GEnum264)4, (double)float_0, (double)float_1, (double)(float_2 - float_1), (double)float_3);
	}

	// Token: 0x06005505 RID: 21765 RVA: 0x0003A663 File Offset: 0x00038863
	internal static float smethod_8(float float_0, float float_1, float float_2, float float_3)
	{
		return (float)GClass1614.smethod_13((GEnum264)3, (double)float_0, (double)float_1, (double)(float_2 - float_1), (double)float_3);
	}

	// Token: 0x06005506 RID: 21766 RVA: 0x00214DC0 File Offset: 0x00212FC0
	public static GStruct88 smethod_9(GStruct88 gstruct88_0, GStruct88 gstruct88_1, int int_0, int int_1, int int_2, GEnum264 genum264_0)
	{
		if (gstruct88_0 == gstruct88_1)
		{
			return gstruct88_0;
		}
		int num = int_0 - int_1;
		int num2 = int_2 - int_1;
		if (num2 != 0 && num != 0)
		{
			return new GStruct88((byte)Math.Max(0.0, Math.Min(255.0, GClass1614.smethod_13(genum264_0, (double)num, (double)gstruct88_0.R, (double)(gstruct88_1.R - gstruct88_0.R), (double)num2))), (byte)Math.Max(0.0, Math.Min(255.0, GClass1614.smethod_13(genum264_0, (double)num, (double)gstruct88_0.G, (double)(gstruct88_1.G - gstruct88_0.G), (double)num2))), (byte)Math.Max(0.0, Math.Min(255.0, GClass1614.smethod_13(genum264_0, (double)num, (double)gstruct88_0.B, (double)(gstruct88_1.B - gstruct88_0.B), (double)num2))), (byte)Math.Max(0.0, Math.Min(255.0, GClass1614.smethod_13(genum264_0, (double)num, (double)gstruct88_0.A, (double)(gstruct88_1.A - gstruct88_0.A), (double)num2))));
		}
		return gstruct88_0;
	}

	// Token: 0x06005507 RID: 21767 RVA: 0x00214EE8 File Offset: 0x002130E8
	public static float smethod_10(float float_0, float float_1, int int_0, int int_1, int int_2, GEnum264 genum264_0)
	{
		if (float_0 == float_1)
		{
			return float_0;
		}
		int num = int_0 - int_1;
		int num2 = int_2 - int_1;
		if (num == 0)
		{
			return float_0;
		}
		if (num2 == 0)
		{
			return float_1;
		}
		return (float)GClass1614.smethod_13(genum264_0, (double)num, (double)float_0, (double)(float_1 - float_0), (double)num2);
	}

	// Token: 0x06005508 RID: 21768 RVA: 0x00214F20 File Offset: 0x00213120
	internal static GStruct84 smethod_11(GStruct84 gstruct84_0, GStruct84 gstruct84_1, double double_1, double double_2, float float_0, GEnum264 genum264_0)
	{
		float num = (float)(double_1 - double_2);
		float num2 = (float)((double)float_0 - double_2);
		if (num2 != 0f)
		{
			if (num != 0f)
			{
				return new GStruct84((float)GClass1614.smethod_13(genum264_0, (double)num, (double)gstruct84_0.X, (double)(gstruct84_1.X - gstruct84_0.X), (double)num2), (float)GClass1614.smethod_13(genum264_0, (double)num, (double)gstruct84_0.Y, (double)(gstruct84_1.Y - gstruct84_0.Y), (double)num2));
			}
		}
		return gstruct84_0;
	}

	// Token: 0x06005509 RID: 21769 RVA: 0x00214F94 File Offset: 0x00213194
	internal static GStruct182 smethod_12(GStruct182 gstruct182_0, GStruct182 gstruct182_1, double double_1, double double_2, float float_0, GEnum264 genum264_0)
	{
		float num = (float)(double_1 - double_2);
		float num2 = (float)((double)float_0 - double_2);
		if (num2 != 0f)
		{
			if (num != 0f)
			{
				return new GStruct182((float)GClass1614.smethod_13(genum264_0, (double)num, (double)gstruct182_0.X, (double)(gstruct182_1.X - gstruct182_0.X), (double)num2), (float)GClass1614.smethod_13(genum264_0, (double)num, (double)gstruct182_0.Y, (double)(gstruct182_1.Y - gstruct182_0.Y), (double)num2), (float)GClass1614.smethod_13(genum264_0, (double)num, (double)gstruct182_0.Width, (double)(gstruct182_1.Width - gstruct182_0.Width), (double)num2), (float)GClass1614.smethod_13(genum264_0, (double)num, (double)gstruct182_0.Height, (double)(gstruct182_1.Height - gstruct182_0.Height), (double)num2));
			}
		}
		return gstruct182_0;
	}

	// Token: 0x0600550A RID: 21770 RVA: 0x00215050 File Offset: 0x00213250
	internal static double smethod_13(GEnum264 genum264_0, double double_1, double double_2, double double_3, double double_4)
	{
		if (double_3 != 0.0 && double_1 != 0.0)
		{
			if (double_4 != 0.0)
			{
				if (double_1 == double_4)
				{
					return double_2 + double_3;
				}
				switch (genum264_0)
				{
				case (GEnum264)1:
				case (GEnum264)4:
					return (0.0 - double_3) * (double_1 /= double_4) * (double_1 - 2.0) + double_2;
				case (GEnum264)2:
				case (GEnum264)3:
					return double_3 * (double_1 /= double_4) * double_1 + double_2;
				case (GEnum264)5:
					if ((double_1 /= double_4 / 2.0) < 1.0)
					{
						return double_3 / 2.0 * double_1 * double_1 + double_2;
					}
					return (0.0 - double_3) / 2.0 * ((double_1 -= 1.0) * (double_1 - 2.0) - 1.0) + double_2;
				case (GEnum264)6:
					return double_3 * (double_1 /= double_4) * double_1 * double_1 + double_2;
				case (GEnum264)7:
					return double_3 * ((double_1 = double_1 / double_4 - 1.0) * double_1 * double_1 + 1.0) + double_2;
				case (GEnum264)8:
					if ((double_1 /= double_4 / 2.0) < 1.0)
					{
						return double_3 / 2.0 * double_1 * double_1 * double_1 + double_2;
					}
					return double_3 / 2.0 * ((double_1 -= 2.0) * double_1 * double_1 + 2.0) + double_2;
				case (GEnum264)9:
					return double_3 * (double_1 /= double_4) * double_1 * double_1 * double_1 + double_2;
				case (GEnum264)10:
					return (0.0 - double_3) * ((double_1 = double_1 / double_4 - 1.0) * double_1 * double_1 * double_1 - 1.0) + double_2;
				case (GEnum264)11:
					if ((double_1 /= double_4 / 2.0) < 1.0)
					{
						return double_3 / 2.0 * double_1 * double_1 * double_1 * double_1 + double_2;
					}
					return (0.0 - double_3) / 2.0 * ((double_1 -= 2.0) * double_1 * double_1 * double_1 - 2.0) + double_2;
				case (GEnum264)12:
					return double_3 * (double_1 /= double_4) * double_1 * double_1 * double_1 * double_1 + double_2;
				case (GEnum264)13:
					return double_3 * ((double_1 = double_1 / double_4 - 1.0) * double_1 * double_1 * double_1 * double_1 + 1.0) + double_2;
				case (GEnum264)14:
					if ((double_1 /= double_4 / 2.0) < 1.0)
					{
						return double_3 / 2.0 * double_1 * double_1 * double_1 * double_1 * double_1 + double_2;
					}
					return double_3 / 2.0 * ((double_1 -= 2.0) * double_1 * double_1 * double_1 * double_1 + 2.0) + double_2;
				case (GEnum264)15:
					return (0.0 - double_3) * Math.Cos(double_1 / double_4 * 1.5707963705062866) + double_3 + double_2;
				case (GEnum264)16:
					return double_3 * Math.Sin(double_1 / double_4 * 1.5707963705062866) + double_2;
				case (GEnum264)17:
					return (0.0 - double_3) / 2.0 * (Math.Cos(3.1415927410125732 * double_1 / double_4) - 1.0) + double_2;
				case (GEnum264)18:
					return double_3 * Math.Pow(2.0, 10.0 * (double_1 / double_4 - 1.0)) + double_2;
				case (GEnum264)19:
					if (double_1 != double_4)
					{
						return double_3 * (0.0 - Math.Pow(2.0, -10.0 * double_1 / double_4) + 1.0) + double_2;
					}
					return double_2 + double_3;
				case (GEnum264)20:
					if ((double_1 /= double_4 / 2.0) < 1.0)
					{
						return double_3 / 2.0 * Math.Pow(2.0, 10.0 * (double_1 - 1.0)) + double_2;
					}
					return double_3 / 2.0 * (0.0 - Math.Pow(2.0, -10.0 * (double_1 -= 1.0)) + 2.0) + double_2;
				case (GEnum264)21:
					return (0.0 - double_3) * (Math.Sqrt(1.0 - (double_1 /= double_4) * double_1) - 1.0) + double_2;
				case (GEnum264)22:
					return double_3 * Math.Sqrt(1.0 - (double_1 = double_1 / double_4 - 1.0) * double_1) + double_2;
				case (GEnum264)23:
					if ((double_1 /= double_4 / 2.0) < 1.0)
					{
						return (0.0 - double_3) / 2.0 * (Math.Sqrt(1.0 - double_1 * double_1) - 1.0) + double_2;
					}
					return double_3 / 2.0 * (Math.Sqrt(1.0 - (double_1 -= 2.0) * double_1) + 1.0) + double_2;
				case (GEnum264)24:
				{
					if ((double_1 /= double_4) == 1.0)
					{
						return double_2 + double_3;
					}
					double num = double_4 * 0.3;
					double num2 = double_3;
					double num3;
					if (num2 < Math.Abs(double_3))
					{
						num2 = double_3;
						num3 = num / 4.0;
					}
					else
					{
						num3 = num / 6.2831854820251465 * Math.Asin(double_3 / num2);
					}
					return 0.0 - num2 * Math.Pow(2.0, 10.0 * (double_1 -= 1.0)) * Math.Sin((double_1 * double_4 - num3) * 6.2831854820251465 / num) + double_2;
				}
				case (GEnum264)25:
				{
					if ((double_1 /= double_4) == 1.0)
					{
						return double_2 + double_3;
					}
					double num4 = double_4 * 0.3;
					double num5 = double_3;
					double num6;
					if (num5 < Math.Abs(double_3))
					{
						num5 = double_3;
						num6 = num4 / 4.0;
					}
					else
					{
						num6 = num4 / 6.2831854820251465 * Math.Asin(double_3 / num5);
					}
					return num5 * Math.Pow(2.0, -10.0 * double_1) * Math.Sin((double_1 * double_4 - num6) * 6.2831854820251465 / num4) + double_3 + double_2;
				}
				case (GEnum264)26:
				{
					if ((double_1 /= double_4) == 1.0)
					{
						return double_2 + double_3;
					}
					double num7 = double_4 * 0.3;
					double num8 = double_3;
					double num9;
					if (num8 < Math.Abs(double_3))
					{
						num8 = double_3;
						num9 = num7 / 4.0;
					}
					else
					{
						num9 = num7 / 6.2831854820251465 * Math.Asin(double_3 / num8);
					}
					return num8 * Math.Pow(2.0, -10.0 * double_1) * Math.Sin((0.5 * double_1 * double_4 - num9) * 6.2831854820251465 / num7) + double_3 + double_2;
				}
				case (GEnum264)27:
				{
					if ((double_1 /= double_4) == 1.0)
					{
						return double_2 + double_3;
					}
					double num10 = double_4 * 0.3;
					double num11 = double_3;
					double num12;
					if (num11 < Math.Abs(double_3))
					{
						num11 = double_3;
						num12 = num10 / 4.0;
					}
					else
					{
						num12 = num10 / 6.2831854820251465 * Math.Asin(double_3 / num11);
					}
					return num11 * Math.Pow(2.0, -10.0 * double_1) * Math.Sin((0.25 * double_1 * double_4 - num12) * 6.2831854820251465 / num10) + double_3 + double_2;
				}
				case (GEnum264)28:
				{
					if ((double_1 /= double_4 / 2.0) == 2.0)
					{
						return double_2 + double_3;
					}
					double num13 = double_4 * 0.44999999999999996;
					double num14 = double_3;
					double num15;
					if (num14 < Math.Abs(double_3))
					{
						num14 = double_3;
						num15 = num13 / 4.0;
					}
					else
					{
						num15 = num13 / 6.2831854820251465 * Math.Asin(double_3 / num14);
					}
					if (double_1 < 1.0)
					{
						return -0.5 * (num14 * Math.Pow(2.0, 10.0 * (double_1 -= 1.0)) * Math.Sin((double_1 * double_4 - num15) * 6.2831854820251465 / num13)) + double_2;
					}
					return num14 * Math.Pow(2.0, -10.0 * (double_1 -= 1.0)) * Math.Sin((double_1 * double_4 - num15) * 6.2831854820251465 / num13) * 0.5 + double_3 + double_2;
				}
				case (GEnum264)29:
				{
					double num16 = 1.70158;
					return double_3 * (double_1 /= double_4) * double_1 * (2.70158 * double_1 - num16) + double_2;
				}
				case (GEnum264)30:
				{
					double num17 = 1.70158;
					return double_3 * ((double_1 = double_1 / double_4 - 1.0) * double_1 * (2.70158 * double_1 + num17) + 1.0) + double_2;
				}
				case (GEnum264)31:
				{
					double num18 = 1.70158;
					if ((double_1 /= double_4 / 2.0) < 1.0)
					{
						return double_3 / 2.0 * (double_1 * double_1 * (((num18 *= 1.525) + 1.0) * double_1 - num18)) + double_2;
					}
					return double_3 / 2.0 * ((double_1 -= 2.0) * double_1 * (((num18 *= 1.525) + 1.0) * double_1 + num18) + 2.0) + double_2;
				}
				case (GEnum264)32:
					return double_3 - GClass1614.smethod_13((GEnum264)33, double_4 - double_1, 0.0, double_3, double_4) + double_2;
				case (GEnum264)33:
					if ((double_1 /= double_4) < 0.36363636363636365)
					{
						return double_3 * (7.5625 * double_1 * double_1) + double_2;
					}
					if (double_1 < 0.7272727272727273)
					{
						return double_3 * (7.5625 * (double_1 -= 0.5454545454545454) * double_1 + 0.75) + double_2;
					}
					if (double_1 < 0.9090909090909091)
					{
						return double_3 * (7.5625 * (double_1 -= 0.8181818181818182) * double_1 + 0.9375) + double_2;
					}
					return double_3 * (7.5625 * (double_1 -= 0.9545454545454546) * double_1 + 0.984375) + double_2;
				case (GEnum264)34:
					if (double_1 < double_4 / 2.0)
					{
						return GClass1614.smethod_13((GEnum264)32, double_1 * 2.0, 0.0, double_3, double_4) * 0.5 + double_2;
					}
					return GClass1614.smethod_13((GEnum264)33, double_1 * 2.0 - double_4, 0.0, double_3, double_4) * 0.5 + double_3 * 0.5 + double_2;
				default:
					return double_3 * (double_1 / double_4) + double_2;
				}
			}
		}
		return double_2;
	}

	// Token: 0x0600550B RID: 21771 RVA: 0x0003A676 File Offset: 0x00038876
	public static float smethod_14(float float_0)
	{
		return float_0 * 0.017453292f;
	}

	// Token: 0x0600550C RID: 21772 RVA: 0x0003A67F File Offset: 0x0003887F
	public static float Min(float float_0, float float_1)
	{
		return Math.Min(float_0, float_1);
	}

	// Token: 0x0600550D RID: 21773 RVA: 0x0003A688 File Offset: 0x00038888
	public static float Max(float float_0, float float_1)
	{
		return Math.Max(float_0, float_1);
	}

	// Token: 0x0600550E RID: 21774 RVA: 0x0003A691 File Offset: 0x00038891
	public static float smethod_15(float float_0, float float_1, float float_2)
	{
		return float_0 + (float_1 - float_0) * float_2;
	}

	// Token: 0x0600550F RID: 21775 RVA: 0x0003A691 File Offset: 0x00038891
	public static double smethod_16(double double_1, double double_2, double double_3)
	{
		return double_1 + (double_2 - double_1) * double_3;
	}

	// Token: 0x06005510 RID: 21776 RVA: 0x0003A69A File Offset: 0x0003889A
	internal static int smethod_17(int int_0, int int_1, int int_2)
	{
		if (int_0 > int_2)
		{
			return int_2;
		}
		if (int_0 < int_1)
		{
			return int_1;
		}
		return int_0;
	}

	// Token: 0x06005511 RID: 21777 RVA: 0x0003A6A9 File Offset: 0x000388A9
	internal static float smethod_18(float float_0, float float_1, float float_2)
	{
		if (float.IsNaN(float_1) || float.IsNaN(float_2))
		{
			return float.NaN;
		}
		if (float_0 > float_2)
		{
			return float_2;
		}
		if (float_0 < float_1)
		{
			return float_1;
		}
		return float_0;
	}

	// Token: 0x06005512 RID: 21778 RVA: 0x0003A6CE File Offset: 0x000388CE
	internal static double smethod_19(double double_1, double double_2, double double_3)
	{
		if (double.IsNaN(double_2) || double.IsNaN(double_3))
		{
			return double.NaN;
		}
		if (double_1 > double_3)
		{
			return double_3;
		}
		if (double_1 < double_2)
		{
			return double_2;
		}
		return double_1;
	}

	// Token: 0x06005513 RID: 21779 RVA: 0x00215C04 File Offset: 0x00213E04
	internal static double smethod_20(double double_1, uint uint_0)
	{
		double num = Math.Pow(10.0, uint_0);
		return Math.Floor(double_1 * num) / num;
	}

	// Token: 0x06005514 RID: 21780 RVA: 0x0003A6F7 File Offset: 0x000388F7
	internal static GStruct84 smethod_21(GStruct84 gstruct84_0, float float_0)
	{
		return new GStruct84(gstruct84_0.X, float_0 - gstruct84_0.Y);
	}

	// Token: 0x06005515 RID: 21781 RVA: 0x0003A70C File Offset: 0x0003890C
	internal static GStruct84 smethod_22(GStruct84 gstruct84_0, float float_0)
	{
		return new GStruct84(float_0 - gstruct84_0.X, gstruct84_0.Y);
	}

	// Token: 0x06005516 RID: 21782 RVA: 0x0003A721 File Offset: 0x00038921
	internal static GStruct84 smethod_23(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return new GStruct84(0f - (gstruct84_0.Y - gstruct84_1.Y) + gstruct84_1.X, gstruct84_0.X - gstruct84_1.X + gstruct84_1.Y);
	}

	// Token: 0x06005517 RID: 21783 RVA: 0x0003A756 File Offset: 0x00038956
	internal static GStruct84 smethod_24(GStruct84 gstruct84_0, GStruct84 gstruct84_1)
	{
		return new GStruct84(gstruct84_0.Y - gstruct84_1.Y + gstruct84_1.X, 0f - (gstruct84_0.X - gstruct84_1.X) + gstruct84_1.Y);
	}

	// Token: 0x06005518 RID: 21784 RVA: 0x00215C30 File Offset: 0x00213E30
	internal static GStruct84 smethod_25(GStruct84 gstruct84_0, GStruct84 gstruct84_1, int int_0)
	{
		int_0 = -int_0;
		gstruct84_0.X -= gstruct84_1.X;
		gstruct84_0.Y -= gstruct84_1.Y;
		GStruct84 result = default(GStruct84);
		result.X = (float)((double)gstruct84_0.X * Math.Cos((double)((float)int_0 / 180f) * 3.141592653589793) + (double)gstruct84_0.Y * Math.Sin((double)((float)int_0 / 180f) * 3.141592653589793));
		result.Y = (float)((double)gstruct84_0.X * (0.0 - Math.Sin((double)((float)int_0 / 180f) * 3.141592653589793)) + (double)gstruct84_0.Y * Math.Cos((double)((float)int_0 / 180f) * 3.141592653589793));
		result.X += gstruct84_1.X;
		result.Y += gstruct84_1.Y;
		return result;
	}

	// Token: 0x06005519 RID: 21785 RVA: 0x0003A78B File Offset: 0x0003898B
	internal static GStruct84 smethod_26(GStruct84 gstruct84_0, GStruct84 gstruct84_1, float float_0)
	{
		return float_0 * gstruct84_0 + (1f - float_0) * gstruct84_1;
	}

	// Token: 0x0600551A RID: 21786 RVA: 0x00215D2C File Offset: 0x00213F2C
	internal static GStruct84 smethod_27(GStruct84 gstruct84_0, GStruct84 gstruct84_1, GStruct84 gstruct84_2)
	{
		return new GStruct84(gstruct84_2.X * gstruct84_0.X + (1f - gstruct84_2.X) * gstruct84_1.X, gstruct84_2.Y * gstruct84_0.Y + (1f - gstruct84_2.Y) * gstruct84_1.Y);
	}

	// Token: 0x0600551B RID: 21787 RVA: 0x0003A7A6 File Offset: 0x000389A6
	internal static double smethod_28(double double_1, int int_0)
	{
		if (int_0 == 0)
		{
			return 0.0;
		}
		return double_1 / (2.0 * Math.Sin(3.141592653589793 / (double)int_0));
	}

	// Token: 0x0600551C RID: 21788 RVA: 0x0003A7D2 File Offset: 0x000389D2
	internal static double smethod_29(double double_1, int int_0)
	{
		if (int_0 == 0)
		{
			return 0.0;
		}
		return double_1 / (1.0 / (2.0 * Math.Sin(3.141592653589793 / (double)int_0)));
	}

	// Token: 0x0600551D RID: 21789 RVA: 0x00215D80 File Offset: 0x00213F80
	internal static GStruct84 smethod_30(double double_1, int int_0, GStruct84 gstruct84_0, double double_2, int int_1)
	{
		return new GStruct84((float)(double_1 * Math.Cos((double)(6.2831855f / (float)int_0 * (float)int_1) + double_2)) + gstruct84_0.X, (float)(double_1 * Math.Sin((double)(6.2831855f / (float)int_0 * (float)int_1) + double_2)) + gstruct84_0.Y);
	}

	// Token: 0x0600551E RID: 21790 RVA: 0x00215DD0 File Offset: 0x00213FD0
	internal static GStruct84 smethod_31(GClass1612 gclass1612_0, GClass1612 gclass1612_1)
	{
		float num = gclass1612_0.gstruct84_1.Y - gclass1612_0.gstruct84_0.Y;
		float num2 = gclass1612_0.gstruct84_0.X - gclass1612_0.gstruct84_1.X;
		float num3 = num * gclass1612_0.gstruct84_0.X + num2 * gclass1612_0.gstruct84_0.Y;
		float num4 = gclass1612_1.gstruct84_1.Y - gclass1612_1.gstruct84_0.Y;
		float num5 = gclass1612_1.gstruct84_0.X - gclass1612_1.gstruct84_1.X;
		float num6 = num4 * gclass1612_1.gstruct84_0.X + num5 * gclass1612_1.gstruct84_0.Y;
		float num7 = num * num5 - num4 * num2;
		if (num7 == 0f)
		{
			throw new ArgumentException("Lines are parallel");
		}
		float float_ = (num5 * num3 - num2 * num6) / num7;
		float float_2 = (num * num6 - num4 * num3) / num7;
		return new GStruct84(float_, float_2);
	}

	// Token: 0x04004333 RID: 17203
	private static readonly double[] double_0 = new double[]
	{
		1.0,
		1.0,
		2.0,
		6.0,
		24.0,
		120.0,
		720.0,
		5040.0,
		40320.0,
		362880.0,
		3628800.0,
		39916800.0,
		479001600.0,
		6227020800.0,
		87178291200.0,
		1307674368000.0,
		20922789888000.0,
		355687428096000.0,
		6402373705728000.0,
		1.21645100408832E+17,
		2.43290200817664E+18,
		5.109094217170944E+19,
		1.1240007277776077E+21,
		2.585201673888498E+22,
		6.204484017332394E+23,
		1.5511210043330986E+25,
		4.0329146112660565E+26,
		1.0888869450418352E+28,
		3.0488834461171387E+29,
		8.841761993739702E+30,
		2.6525285981219107E+32,
		8.222838654177922E+33,
		2.631308369336935E+35
	};

	// Token: 0x02000C71 RID: 3185
	public sealed class GClass1615
	{
		// Token: 0x06005521 RID: 21793 RVA: 0x00215EB8 File Offset: 0x002140B8
		public GClass1615(List<GStruct84> list_1)
		{
			this.list_0 = list_1;
			this.int_0 = list_1.Count;
			this.gstruct84_0 = new GStruct84[this.int_0];
			this.gstruct84_1 = new GStruct84[this.int_0 * 2 - 1];
		}

		// Token: 0x06005522 RID: 21794 RVA: 0x0015FE40 File Offset: 0x0015E040
		private static bool smethod_0(GStruct84[] gstruct84_2)
		{
			for (int i = 1; i < gstruct84_2.Length - 1; i++)
			{
				if ((gstruct84_2[i - 1] - 2f * gstruct84_2[i] + gstruct84_2[i + 1]).LengthSquared() > 0.25f)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06005523 RID: 21795 RVA: 0x00215F04 File Offset: 0x00214104
		private void method_0(GStruct84[] gstruct84_2, GStruct84[] gstruct84_3, GStruct84[] gstruct84_4)
		{
			GStruct84[] array = this.gstruct84_0;
			for (int i = 0; i < this.int_0; i++)
			{
				array[i] = gstruct84_2[i];
			}
			for (int j = 0; j < this.int_0; j++)
			{
				gstruct84_3[j] = array[0];
				gstruct84_4[this.int_0 - j - 1] = array[this.int_0 - j - 1];
				for (int k = 0; k < this.int_0 - j - 1; k++)
				{
					array[k] = (array[k] + array[k + 1]) / 2f;
				}
			}
		}

		// Token: 0x06005524 RID: 21796 RVA: 0x00215FB4 File Offset: 0x002141B4
		private void method_1(GStruct84[] gstruct84_2, List<GStruct84> list_1)
		{
			GStruct84[] array = this.gstruct84_1;
			GStruct84[] array2 = this.gstruct84_0;
			this.method_0(gstruct84_2, array, array2);
			for (int i = 0; i < this.int_0 - 1; i++)
			{
				array[this.int_0 + i] = array2[i + 1];
			}
			list_1.Add(gstruct84_2[0]);
			for (int j = 1; j < this.int_0 - 1; j++)
			{
				int num = 2 * j;
				GStruct84 item = 0.25f * (array[num - 1] + 2f * array[num] + array[num + 1]);
				list_1.Add(item);
			}
		}

		// Token: 0x06005525 RID: 21797 RVA: 0x0021606C File Offset: 0x0021426C
		public List<GStruct84> method_2()
		{
			List<GStruct84> list = new List<GStruct84>();
			if (this.int_0 == 0)
			{
				return list;
			}
			Stack<GStruct84[]> stack = new Stack<GStruct84[]>();
			Stack<GStruct84[]> stack2 = new Stack<GStruct84[]>();
			stack.Push(this.list_0.ToArray());
			GStruct84[] array = this.gstruct84_1;
			while (stack.Count > 0)
			{
				GStruct84[] array2 = stack.Pop();
				if (GClass1614.GClass1615.smethod_0(array2))
				{
					this.method_1(array2, list);
					stack2.Push(array2);
				}
				else
				{
					GStruct84[] array3 = (stack2.Count > 0) ? stack2.Pop() : new GStruct84[this.int_0];
					this.method_0(array2, array, array3);
					for (int i = 0; i < this.int_0; i++)
					{
						array2[i] = array[i];
					}
					stack.Push(array3);
					stack.Push(array2);
				}
			}
			list.Add(this.list_0[this.int_0 - 1]);
			return list;
		}

		// Token: 0x04004334 RID: 17204
		private int int_0;

		// Token: 0x04004335 RID: 17205
		private List<GStruct84> list_0;

		// Token: 0x04004336 RID: 17206
		private GStruct84[] gstruct84_0;

		// Token: 0x04004337 RID: 17207
		private GStruct84[] gstruct84_1;
	}
}
