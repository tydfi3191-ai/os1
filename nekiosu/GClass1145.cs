using System;
using System.Collections.Generic;

// Token: 0x020007D5 RID: 2005
public sealed class GClass1145 : GClass1142
{
	// Token: 0x06003A49 RID: 14921 RVA: 0x00183518 File Offset: 0x00181718
	public GClass1145(GClass1056 gclass1056_2, GClass1056 gclass1056_3, double double_5, float float_6, List<GClass1142> list_1, int int_1) : base(gclass1056_2, gclass1056_3, double_5, list_1, int_1, 0.0)
	{
		float num = 41f / float_6;
		this.float_0 = this.gclass1056_0.gstruct84_0.X * num;
		this.float_1 = this.gclass1056_1.gstruct84_0.X * num;
		this.double_4 = Math.Max(40.0, this.double_0);
		this.method_10();
	}

	// Token: 0x06003A4A RID: 14922 RVA: 0x0002A2E7 File Offset: 0x000284E7
	public float method_2()
	{
		return this.float_2;
	}

	// Token: 0x06003A4B RID: 14923 RVA: 0x0002A2EF File Offset: 0x000284EF
	private void method_3(float float_6)
	{
		this.float_2 = float_6;
	}

	// Token: 0x06003A4C RID: 14924 RVA: 0x0002A2F8 File Offset: 0x000284F8
	public float method_4()
	{
		return this.float_3;
	}

	// Token: 0x06003A4D RID: 14925 RVA: 0x0002A300 File Offset: 0x00028500
	private void method_5(float float_6)
	{
		this.float_3 = float_6;
	}

	// Token: 0x06003A4E RID: 14926 RVA: 0x0002A309 File Offset: 0x00028509
	public float method_6()
	{
		return this.float_4;
	}

	// Token: 0x06003A4F RID: 14927 RVA: 0x0002A311 File Offset: 0x00028511
	private void method_7(float float_6)
	{
		this.float_4 = float_6;
	}

	// Token: 0x06003A50 RID: 14928 RVA: 0x0002A31A File Offset: 0x0002851A
	public float method_8()
	{
		return this.float_5;
	}

	// Token: 0x06003A51 RID: 14929 RVA: 0x0002A322 File Offset: 0x00028522
	private void method_9(float float_6)
	{
		this.float_5 = float_6;
	}

	// Token: 0x06003A52 RID: 14930 RVA: 0x00183594 File Offset: 0x00181794
	private void method_10()
	{
		this.method_5((this.int_0 == 0) ? this.float_1 : ((GClass1145)base.method_0(0)).method_2());
		this.method_3(GClass1614.smethod_18(this.method_4(), this.float_0 - 25f, this.float_0 + 25f));
		this.method_7(this.method_2() - this.method_4());
		this.method_9(this.float_0 - this.method_4());
		if (((GClass1072)this.gclass1056_1).method_8())
		{
			this.method_3(this.float_0);
		}
	}

	// Token: 0x04002AFD RID: 11005
	public readonly float float_0;

	// Token: 0x04002AFE RID: 11006
	public readonly float float_1;

	// Token: 0x04002AFF RID: 11007
	private float float_2;

	// Token: 0x04002B00 RID: 11008
	private float float_3;

	// Token: 0x04002B01 RID: 11009
	private float float_4;

	// Token: 0x04002B02 RID: 11010
	private float float_5;

	// Token: 0x04002B03 RID: 11011
	public readonly double double_4;
}
