using System;

// Token: 0x020006F7 RID: 1783
public static class GClass963
{
	// Token: 0x060034C1 RID: 13505 RVA: 0x0015C138 File Offset: 0x0015A338
	public static double smethod_0(GClass1146 gclass1146_0)
	{
		GClass963.GStruct119 gstruct = new GClass963.GStruct119(480.0, 640.0);
		GClass963.GStruct119 gstruct2 = new GClass963.GStruct119(360.0, 480.0);
		double num = Math.Max(1.0, gclass1146_0.double_4);
		double num2 = 0.5 * GClass1147.smethod_2(num, gstruct2.method_2(), 1.0 / (gstruct2.method_3() / 10.0), 1.0);
		double num3 = GClass1147.smethod_2(21000.0 / num / Math.Max(1.0, gclass1146_0.double_0), 0.925, 15.0, 1.0);
		double num4 = (1.0 - 0.33 * num3) * GClass1147.smethod_2(num, gstruct.method_2() + 8.0 * num3, (1.0 + 0.5 * num3) / (gstruct.method_3() / 10.0), 1.0);
		return num2 + num4;
	}

	// Token: 0x020006F8 RID: 1784
	[GAttribute13]
	public struct GStruct119
	{
		// Token: 0x060034C2 RID: 13506 RVA: 0x0002721A File Offset: 0x0002541A
		public GStruct119(double double_2, double double_3)
		{
			this.double_0 = double_2;
			this.double_1 = double_3;
		}

		// Token: 0x060034C3 RID: 13507 RVA: 0x0002722A File Offset: 0x0002542A
		public double method_0()
		{
			return this.double_0;
		}

		// Token: 0x060034C4 RID: 13508 RVA: 0x00027232 File Offset: 0x00025432
		public double method_1()
		{
			return this.double_1;
		}

		// Token: 0x060034C5 RID: 13509 RVA: 0x0002723A File Offset: 0x0002543A
		public double method_2()
		{
			return (this.method_1() + this.method_0()) / 2.0;
		}

		// Token: 0x060034C6 RID: 13510 RVA: 0x00027253 File Offset: 0x00025453
		public double method_3()
		{
			return this.method_1() - this.method_0();
		}

		// Token: 0x04002731 RID: 10033
		private readonly double double_0;

		// Token: 0x04002732 RID: 10034
		private readonly double double_1;
	}
}
