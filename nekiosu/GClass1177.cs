using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x0200086C RID: 2156
public sealed class GClass1177 : GInterface51
{
	// Token: 0x06003E4E RID: 15950 RVA: 0x00197EC4 File Offset: 0x001960C4
	public GClass1177(GClass1177 gclass1177_1, List<GClass1146> list_1)
	{
		GClass1177.GClass1178 intervalLookup = new GClass1177.GClass1178();
		this.gclass1177_0 = gclass1177_1;
		this.list_0 = list_1;
		intervalLookup.dictionary_0 = GClass1174.smethod_0(list_1, 5.0);
		List<double> list = (from gclass1146_0 in list_1.Skip(1)
		select intervalLookup.dictionary_0[gclass1146_0]).ToList<double>();
		double num = (list.Count > 0) ? Math.Round(list[0]) : 0.0;
		double? num2;
		if (list.Count > 0)
		{
			num2 = ((gclass1177_1 != null) ? gclass1177_1.nullable_0 : null);
			if (num2 != null)
			{
				double valueOrDefault = num2.GetValueOrDefault();
				if (Math.Abs(num - valueOrDefault) <= 5.0)
				{
					this.nullable_0 = new double?(valueOrDefault);
					goto IL_ED;
				}
			}
			this.nullable_0 = new double?(num);
		}
		IL_ED:
		num2 = ((gclass1177_1 != null) ? gclass1177_1.nullable_0 : null);
		double num3;
		if (num2 != null)
		{
			double valueOrDefault2 = num2.GetValueOrDefault();
			num2 = this.nullable_0;
			if (num2 != null)
			{
				num3 = num2.GetValueOrDefault() / valueOrDefault2;
				goto IL_13E;
			}
		}
		num3 = 1.0;
		IL_13E:
		this.double_0 = num3;
		if (gclass1177_1 != null)
		{
			if (Math.Abs(this.method_1() - gclass1177_1.method_1()) <= 5.0)
			{
				this.double_1 = 0.0;
				return;
			}
			this.double_1 = this.method_1() - gclass1177_1.method_1();
		}
	}

	// Token: 0x06003E4F RID: 15951 RVA: 0x0002CAA3 File Offset: 0x0002ACA3
	public GClass1146 method_0()
	{
		return this.list_0[0];
	}

	// Token: 0x06003E50 RID: 15952 RVA: 0x0002CAB1 File Offset: 0x0002ACB1
	public double method_1()
	{
		return this.list_0[0].double_1;
	}

	// Token: 0x06003E51 RID: 15953 RVA: 0x0002CAC4 File Offset: 0x0002ACC4
	public double method_2()
	{
		return this.list_0[this.list_0.Count - 1].double_1 - this.list_0[0].double_1;
	}

	// Token: 0x06003E52 RID: 15954 RVA: 0x0002CAF5 File Offset: 0x0002ACF5
	[CompilerGenerated]
	public double GetStartGap()
	{
		return this.double_1;
	}

	// Token: 0x04002DA0 RID: 11680
	public readonly List<GClass1146> list_0;

	// Token: 0x04002DA1 RID: 11681
	public readonly GClass1177 gclass1177_0;

	// Token: 0x04002DA2 RID: 11682
	public readonly double? nullable_0;

	// Token: 0x04002DA3 RID: 11683
	public readonly double double_0;

	// Token: 0x04002DA4 RID: 11684
	private readonly double double_1 = double.PositiveInfinity;

	// Token: 0x0200086D RID: 2157
	public sealed class GClass1178
	{
		// Token: 0x04002DA5 RID: 11685
		public Dictionary<GClass1146, double> dictionary_0;
	}
}
