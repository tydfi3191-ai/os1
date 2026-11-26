using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200085B RID: 2139
public sealed class GClass1146 : GClass1142, GInterface51
{
	// Token: 0x06003E04 RID: 15876 RVA: 0x001973A0 File Offset: 0x001955A0
	public GClass1146(GClass1056 gclass1056_2, GClass1056 gclass1056_3, double double_5, List<GClass1142> list_3, List<GClass1146> list_4, List<GClass1146> list_5, List<GClass1146> list_6, int int_3, GClass1095 gclass1095_0, double double_6, Func<double, double> func_0 = null, double double_7 = 0.0) : base(gclass1056_2, gclass1056_3, double_5, list_3, int_3, double_7)
	{
		this.list_2 = list_6;
		this.gclass1152_0 = new GClass1152();
		this.gclass1181_0 = new GClass1181(this);
		GEnum171? genum = null;
		if (gclass1056_2.HasObjectType(GEnum165.Normal))
		{
			genum = new GEnum171?((gclass1056_2.HasClap() || gclass1056_2.HasWhistle()) ? ((GEnum171)1) : ((GEnum171)0));
		}
		if (genum != null)
		{
			GEnum171 valueOrDefault = genum.GetValueOrDefault();
			if (valueOrDefault != (GEnum171)0)
			{
				if (valueOrDefault == (GEnum171)1)
				{
					this.int_1 = list_5.Count;
					list_5.Add(this);
					this.list_1 = list_5;
				}
			}
			else
			{
				this.int_1 = list_4.Count;
				list_4.Add(this);
				this.list_1 = list_4;
			}
		}
		if (gclass1056_2.HasObjectType(GEnum165.Normal))
		{
			this.int_2 = list_6.Count;
			list_6.Add(this);
		}
		double double_8 = this.double_1 * double_5 - double_7;
		GClass1539 gclass = gclass1095_0.gclass1051_0.method_90(double_8);
		double num = GClass1146.smethod_0(gclass1095_0, double_6, double_8, double_5, func_0);
		this.double_4 = gclass.method_7() * num;
	}

	// Token: 0x06003E05 RID: 15877 RVA: 0x001974B4 File Offset: 0x001956B4
	private static double smethod_0(GClass1095 gclass1095_0, double double_5, double double_6, double double_7, Func<double, double> func_0)
	{
		double num = 1.0;
		if (func_0 != null)
		{
			num = func_0(double_6);
		}
		else if (gclass1095_0.gclass1051_0.method_2() == GEnum149.Taiko)
		{
			GClass1539 gclass = gclass1095_0.gclass1051_0.method_89(double_6);
			num = Math.Min(10.0, Math.Max(0.01, (gclass != null) ? gclass.method_6() : 1.0));
		}
		return double_5 * num * double_7;
	}

	// Token: 0x06003E06 RID: 15878 RVA: 0x0002C7F0 File Offset: 0x0002A9F0
	public GClass1146 method_2(int int_3)
	{
		List<GClass1146> list = this.list_1;
		if (list == null)
		{
			return null;
		}
		return list.ElementAtOrDefault(this.int_1 - (int_3 + 1));
	}

	// Token: 0x06003E07 RID: 15879 RVA: 0x0002C80D File Offset: 0x0002AA0D
	public GClass1146 method_3(int int_3)
	{
		return this.list_2.ElementAtOrDefault(this.int_2 - (int_3 + 1));
	}

	// Token: 0x06003E08 RID: 15880 RVA: 0x0002C824 File Offset: 0x0002AA24
	public GClass1146 method_4(int int_3)
	{
		return this.list_2.ElementAtOrDefault(this.int_2 + (int_3 + 1));
	}

	// Token: 0x06003E09 RID: 15881 RVA: 0x0002C83B File Offset: 0x0002AA3B
	public double GetStartGap()
	{
		return this.double_0;
	}

	// Token: 0x04002D74 RID: 11636
	private readonly List<GClass1146> list_1;

	// Token: 0x04002D75 RID: 11637
	public readonly int int_1;

	// Token: 0x04002D76 RID: 11638
	private readonly List<GClass1146> list_2;

	// Token: 0x04002D77 RID: 11639
	public readonly int int_2;

	// Token: 0x04002D78 RID: 11640
	public readonly GClass1181 gclass1181_0;

	// Token: 0x04002D79 RID: 11641
	public readonly GClass1152 gclass1152_0;

	// Token: 0x04002D7A RID: 11642
	public double double_4;
}
