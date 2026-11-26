using System;
using System.Linq;

// Token: 0x02000871 RID: 2161
public sealed class GClass1181
{
	// Token: 0x06003E60 RID: 15968 RVA: 0x001980C4 File Offset: 0x001962C4
	public GClass1181(GClass1146 gclass1146_0)
	{
		GClass1181.GClass1182 CS_0024_003C_003E8__locals2 = new GClass1181.GClass1182();
		GClass1142 gclass = gclass1146_0.method_0(0);
		if (gclass == null)
		{
			this.double_0 = 1.0;
			return;
		}
		CS_0024_003C_003E8__locals2.double_0 = gclass1146_0.double_0 / gclass.double_0;
		double num = (from double_0 in GClass1181.double_1
		orderby Math.Abs(double_0 - CS_0024_003C_003E8__locals2.double_0)
		select double_0).First<double>();
		this.double_0 = num;
	}

	// Token: 0x04002DAB RID: 11691
	public GClass1177 gclass1177_0;

	// Token: 0x04002DAC RID: 11692
	public GClass1179 gclass1179_0;

	// Token: 0x04002DAD RID: 11693
	public readonly double double_0;

	// Token: 0x04002DAE RID: 11694
	private static readonly double[] double_1 = new double[]
	{
		1.0,
		2.0,
		0.5,
		3.0,
		0.3333333333333333,
		1.5,
		0.6666666666666666,
		1.25,
		0.8
	};

	// Token: 0x02000872 RID: 2162
	public sealed class GClass1182
	{
		// Token: 0x04002DAF RID: 11695
		public double double_0;
	}
}
