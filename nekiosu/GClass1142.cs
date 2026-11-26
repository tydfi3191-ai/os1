using System;
using System.Collections.Generic;

// Token: 0x02000852 RID: 2130
public class GClass1142
{
	// Token: 0x06003DD5 RID: 15829 RVA: 0x00196E00 File Offset: 0x00195000
	public GClass1142(GClass1056 gclass1056_2, GClass1056 gclass1056_3, double double_4, List<GClass1142> list_1, int int_1, double double_5 = 0.0)
	{
		this.list_0 = list_1;
		this.gclass1056_0 = gclass1056_2;
		this.gclass1056_1 = gclass1056_3;
		this.double_0 = (gclass1056_2.DifficultyStartTime - gclass1056_3.DifficultyStartTime) / double_4;
		this.double_1 = (gclass1056_2.DifficultyStartTime + double_5) / double_4;
		double num;
		if (gclass1056_2.nullable_0 != null)
		{
			if (gclass1056_2.int_1 == gclass1056_2.int_0)
			{
				num = gclass1056_2.nullable_0.Value;
				goto IL_74;
			}
		}
		num = (double)gclass1056_2.int_1;
		IL_74:
		this.double_2 = (num + double_5) / double_4;
		this.int_0 = int_1;
		this.double_3 = double_4;
	}

	// Token: 0x06003DD6 RID: 15830 RVA: 0x0002C563 File Offset: 0x0002A763
	public GClass1142(double double_4, double double_5, double double_6, double double_7, List<GClass1142> list_1, int int_1)
	{
		this.list_0 = list_1;
		this.double_0 = (double_4 - double_6) / double_7;
		this.double_1 = double_4 / double_7;
		this.double_2 = double_5 / double_7;
		this.int_0 = int_1;
		this.double_3 = double_7;
	}

	// Token: 0x06003DD7 RID: 15831 RVA: 0x00196E9C File Offset: 0x0019509C
	public GClass1142 method_0(int int_1)
	{
		int num = this.int_0 - (int_1 + 1);
		if (num >= 0 && num < this.list_0.Count)
		{
			return this.list_0[num];
		}
		return null;
	}

	// Token: 0x06003DD8 RID: 15832 RVA: 0x00196ED4 File Offset: 0x001950D4
	public GClass1142 method_1(int int_1)
	{
		int num = this.int_0 + (int_1 + 1);
		if (num >= 0 && num < this.list_0.Count)
		{
			return this.list_0[num];
		}
		return null;
	}

	// Token: 0x04002D5E RID: 11614
	private readonly List<GClass1142> list_0;

	// Token: 0x04002D5F RID: 11615
	public readonly GClass1056 gclass1056_0;

	// Token: 0x04002D60 RID: 11616
	public readonly GClass1056 gclass1056_1;

	// Token: 0x04002D61 RID: 11617
	public readonly double double_0;

	// Token: 0x04002D62 RID: 11618
	public readonly double double_1;

	// Token: 0x04002D63 RID: 11619
	public readonly double double_2;

	// Token: 0x04002D64 RID: 11620
	public readonly double double_3;

	// Token: 0x04002D65 RID: 11621
	public readonly int int_0;
}
