using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020006ED RID: 1773
public static class GClass958
{
	// Token: 0x06003497 RID: 13463 RVA: 0x0015AE24 File Offset: 0x00159024
	public static double smethod_0(GClass1142 gclass1142_0, double double_0)
	{
		GClass1181 gclass1181_ = ((GClass1146)gclass1142_0).gclass1181_0;
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		GClass1177 gclass1177_ = gclass1181_.gclass1177_0;
		if (((gclass1177_ != null) ? gclass1177_.method_0() : null) == gclass1142_0)
		{
			num += 10.0 * GClass958.smethod_1(gclass1181_.gclass1177_0, double_0);
			num3 = GClass958.smethod_2(gclass1181_.gclass1177_0, double_0, 0.1);
			num4 = GClass958.smethod_3(gclass1181_.gclass1177_0.gclass1177_0);
		}
		GClass1179 gclass1179_ = gclass1181_.gclass1179_0;
		if (((gclass1179_ != null) ? gclass1179_.method_4() : null) == gclass1142_0)
		{
			num2 += 1.15 * GClass958.smethod_4(gclass1181_.gclass1179_0.method_3(), 8);
		}
		return 0.0 + Math.Max(num, num2) * num3 * num4;
	}

	// Token: 0x06003498 RID: 13464 RVA: 0x0015AF08 File Offset: 0x00159108
	private static double smethod_1(GClass1177 gclass1177_0, double double_0)
	{
		double num = GClass958.smethod_4(gclass1177_0.double_0, 8);
		GClass1177 gclass1177_ = gclass1177_0.gclass1177_0;
		double? num2 = (gclass1177_ != null) ? gclass1177_.nullable_0 : null;
		num *= GClass958.smethod_2(gclass1177_0, double_0, 0.1);
		if (num2 != null && gclass1177_0.list_0.Count > 1)
		{
			double num3 = num2.Value * (double)gclass1177_0.list_0.Count;
			double num4 = gclass1177_0.method_2() - num3;
			if (num4 > 0.0)
			{
				num *= GClass1147.smethod_2(num4 / double_0, 0.35, 2.0, 1.0);
			}
		}
		num *= GClass1147.smethod_2(gclass1177_0.method_2() / double_0, 0.3, 2.0, 1.0);
		return GClass1147.smethod_10(num, 0.75);
	}

	// Token: 0x06003499 RID: 13465 RVA: 0x0015AFF4 File Offset: 0x001591F4
	private static double smethod_2(GClass1177 gclass1177_0, double double_0, double double_1)
	{
		GClass958.GStruct117 gstruct = default(GClass958.GStruct117);
		gstruct.double_0 = double_1;
		double val = GClass958.smethod_6(gclass1177_0, 3, ref gstruct);
		double val2 = (gclass1177_0.list_0.Count < 6) ? GClass958.smethod_6(gclass1177_0, 4, ref gstruct) : 1.0;
		double num = Math.Max(1.0 - gclass1177_0.method_2() * 2.0 / double_0, 0.5);
		return Math.Min(val, val2) * num;
	}

	// Token: 0x0600349A RID: 13466 RVA: 0x0015B070 File Offset: 0x00159270
	private static double smethod_3(GClass1177 gclass1177_0)
	{
		if (gclass1177_0 == null)
		{
			return 1.0;
		}
		double double_ = gclass1177_0.method_0().double_0;
		double valueOrDefault = gclass1177_0.nullable_0.GetValueOrDefault(double_);
		double double_2 = (double)gclass1177_0.list_0.Count;
		double num = GClass1147.smethod_2(double_ / Math.Max(valueOrDefault, 1.0), 1.75, 20.0, 1.0);
		double num2 = GClass1147.smethod_9(double_2, 8.0, 2.0);
		return 1.0 - 0.75 * num * num2;
	}

	// Token: 0x0600349B RID: 13467 RVA: 0x0015B114 File Offset: 0x00159314
	private static double smethod_4(double double_0, int int_0)
	{
		double num = 0.0;
		double_0 = ((double.IsNaN(double_0) || double.IsInfinity(double_0)) ? 0.0 : double_0);
		for (int i = 1; i <= int_0; i++)
		{
			num += GClass958.smethod_5(double_0, i, 4.0, 1.0);
		}
		num += (double)int_0 / (1.0 + double_0);
		num += GClass1147.smethod_5(double_0, 1.0, 0.5, 1.0);
		num -= GClass1147.smethod_5(double_0, 1.0, 0.3, 1.0);
		num = Math.Max(num, 0.0);
		return num / Math.Sqrt(8.0);
	}

	// Token: 0x0600349C RID: 13468 RVA: 0x000270F7 File Offset: 0x000252F7
	private static double smethod_5(double double_0, int int_0, double double_1, double double_2)
	{
		return (0.0 - double_2) * GClass1147.smethod_10(Math.Cos((double)int_0 * 3.141592653589793 * double_0), double_1);
	}

	// Token: 0x0600349D RID: 13469 RVA: 0x0015B1EC File Offset: 0x001593EC
	internal static double smethod_6(GClass1177 gclass1177_0, int int_0, ref GClass958.GStruct117 gstruct117_0)
	{
		List<double?> list = new List<double?>();
		GClass1177 gclass = gclass1177_0;
		int num = 0;
		while (num < int_0 && gclass != null)
		{
			list.Add(gclass.nullable_0);
			gclass = gclass.gclass1177_0;
			num++;
		}
		list.RemoveAll(new Predicate<double?>(GClass958.GClass959.instance.method_0));
		if (list.Count < int_0)
		{
			return 1.0;
		}
		for (int i = 0; i < list.Count; i++)
		{
			for (int j = i + 1; j < list.Count; j++)
			{
				double num2 = list[i].Value / list[j].Value;
				if (Math.Abs(1.0 - num2) <= gstruct117_0.double_0)
				{
					return 0.8;
				}
			}
		}
		return 1.0;
	}

	// Token: 0x020006EE RID: 1774
	[Serializable]
	public sealed class GClass959
	{
		// Token: 0x0600349E RID: 13470 RVA: 0x0002711E File Offset: 0x0002531E
		internal bool method_0(double? nullable_0)
		{
			return nullable_0 == null;
		}

		// Token: 0x0400270D RID: 9997
		public static readonly GClass958.GClass959 instance = new GClass958.GClass959();

		// Token: 0x0400270E RID: 9998
		public static Predicate<double?> predicate;
	}

	// Token: 0x020006EF RID: 1775
	[StructLayout(LayoutKind.Auto)]
	public struct GStruct117
	{
		// Token: 0x0400270F RID: 9999
		public double double_0;
	}
}
