using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020006EA RID: 1770
public static class GClass956
{
	// Token: 0x0600348F RID: 13455 RVA: 0x0015ABF8 File Offset: 0x00158DF8
	private static double smethod_0(GClass1146 gclass1146_0, double double_0, int int_0)
	{
		GClass956.GClass957 CS_0024_003C_003E8__locals5 = new GClass956.GClass957();
		int num = 0;
		double num2 = 0.0;
		CS_0024_003C_003E8__locals5.list_0 = new List<double>();
		GClass1146 gclass = gclass1146_0;
		GClass1146 gclass2 = (GClass1146)gclass.method_0(1);
		int i = 0;
		while (i < int_0)
		{
			if (gclass.int_0 > 1)
			{
				double double_ = gclass.gclass1181_0.double_0;
				double double_2 = gclass2.gclass1181_0.double_0;
				CS_0024_003C_003E8__locals5.list_0.Add(double_);
				if (Math.Abs(1.0 - double_ / double_2) > double_4)
				{
					gclass = gclass2;
					i++;
					continue;
				}
				num++;
				num2 += double_;
			}
			IL_A8:
			if (num > 0)
			{
				return 1.0 - num2 / (double)(num + 1) * 0.8;
			}
			if (CS_0024_003C_003E8__locals5.list_0.Count <= 1)
			{
				return 1.0;
			}
			double double_3 = CS_0024_003C_003E8__locals5.list_0.Max((double double_0) => Math.Abs(double_0 - CS_0024_003C_003E8__locals5.list_0.Average()));
			return 0.7 + 0.3 * GClass1147.smethod_8(double_3, 0.0, 1.0);
		}
		goto IL_A8;
	}

	// Token: 0x06003490 RID: 13456 RVA: 0x0015AD34 File Offset: 0x00158F34
	public static double smethod_1(GClass1142 gclass1142_0)
	{
		GClass1146 gclass = (GClass1146)gclass1142_0;
		GClass1152 gclass1152_ = gclass.gclass1152_0;
		double num = 0.0;
		GClass1125 gclass1125_ = gclass1152_.gclass1125_0;
		if (((gclass1125_ != null) ? gclass1125_.method_1() : null) == gclass1142_0)
		{
			num += GClass956.smethod_2(gclass1152_.gclass1125_0);
		}
		GClass1151 gclass1151_ = gclass1152_.gclass1151_0;
		if (((gclass1151_ != null) ? gclass1151_.method_0() : null) == gclass1142_0)
		{
			num += GClass956.smethod_3(gclass1152_.gclass1151_0);
		}
		GClass1154 gclass1154_ = gclass1152_.gclass1154_0;
		if (((gclass1154_ != null) ? gclass1154_.method_0() : null) == gclass1142_0)
		{
			num += GClass956.smethod_4(gclass1152_.gclass1154_0);
		}
		double num2 = GClass956.smethod_0(gclass, 0.01, 64);
		return num * num2;
	}

	// Token: 0x06003491 RID: 13457 RVA: 0x0015ADD8 File Offset: 0x00158FD8
	private static double smethod_2(GClass1125 gclass1125_0)
	{
		return GClass1147.smethod_3(2.718281828459045 * (double)gclass1125_0.int_0 - 5.43656365691809, 1.0) * GClass956.smethod_3(gclass1125_0.gclass1151_0) * 0.5;
	}

	// Token: 0x06003492 RID: 13458 RVA: 0x00027068 File Offset: 0x00025268
	private static double smethod_3(GClass1151 gclass1151_0)
	{
		return GClass1147.smethod_3(2.718281828459045 * (double)gclass1151_0.int_0 - 5.43656365691809, 1.0) * GClass956.smethod_4(gclass1151_0.gclass1154_0);
	}

	// Token: 0x06003493 RID: 13459 RVA: 0x0002709F File Offset: 0x0002529F
	private static double smethod_4(GClass1154 gclass1154_0)
	{
		return 2.0 * (1.0 - GClass1147.smethod_3(2.718281828459045 * (double)gclass1154_0.method_1() - 5.43656365691809, 1.0));
	}

	// Token: 0x020006EB RID: 1771
	public sealed class GClass957
	{
		// Token: 0x0400270B RID: 9995
		public List<double> list_0;
	}
}
