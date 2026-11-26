using System;
using System.Collections.Generic;

// Token: 0x020007AE RID: 1966
public sealed class GClass1144 : GClass1142
{
	// Token: 0x1700029D RID: 669
	// (get) Token: 0x0600396D RID: 14701 RVA: 0x00029ABF File Offset: 0x00027CBF
	// (set) Token: 0x0600396E RID: 14702 RVA: 0x00029AC7 File Offset: 0x00027CC7
	public int columnIndex { get; private set; }

	// Token: 0x1700029E RID: 670
	// (get) Token: 0x0600396F RID: 14703 RVA: 0x00029AD0 File Offset: 0x00027CD0
	// (set) Token: 0x06003970 RID: 14704 RVA: 0x00029AD8 File Offset: 0x00027CD8
	public GClass1144[] latestPerColumn { get; private set; }

	// Token: 0x1700029F RID: 671
	// (get) Token: 0x06003971 RID: 14705 RVA: 0x00029AE1 File Offset: 0x00027CE1
	// (set) Token: 0x06003972 RID: 14706 RVA: 0x00029AE9 File Offset: 0x00027CE9
	public double timeSincePreviousInColumn { get; private set; }

	// Token: 0x06003973 RID: 14707 RVA: 0x00029AF2 File Offset: 0x00027CF2
	public GClass1144(GClass1056 gclass1056_2, GClass1056 gclass1056_3, double double_4, List<GClass1142> list_2, List<GClass1142>[] list_3, int int_2, int int_3) : base(gclass1056_2, gclass1056_3, double_4, list_2, int_2, 0.0)
	{
		this.method_2(list_2, list_3, int_2, int_3);
	}

	// Token: 0x06003974 RID: 14708 RVA: 0x00029B18 File Offset: 0x00027D18
	public GClass1144(double double_4, double double_5, double double_6, double double_7, List<GClass1142> list_2, List<GClass1142>[] list_3, int int_2, int int_3) : base(double_4, double_5, double_6, double_7, list_2, int_2)
	{
		this.method_2(list_2, list_3, int_2, int_3);
	}

	// Token: 0x06003975 RID: 14709 RVA: 0x0017F4A4 File Offset: 0x0017D6A4
	private void method_2(List<GClass1142> list_2, List<GClass1142>[] list_3, int int_2, int int_3)
	{
		int num = list_3.Length;
		this.list_1 = list_3;
		this.columnIndex = int_3;
		this.int_1 = list_3[this.columnIndex].Count;
		this.latestPerColumn = new GClass1144[num];
		double double_ = this.double_1;
		GClass1144 gclass = this.method_3(0);
		this.timeSincePreviousInColumn = ((double_ - ((gclass != null) ? new double?(gclass.double_1) : null)) ?? this.double_1);
		if (int_2 > 0)
		{
			GClass1144 gclass2 = (GClass1144)list_2[int_2 - 1];
			for (int i = 0; i < gclass2.latestPerColumn.Length; i++)
			{
				this.latestPerColumn[i] = gclass2.latestPerColumn[i];
			}
			this.latestPerColumn[gclass2.columnIndex] = gclass2;
		}
	}

	// Token: 0x06003976 RID: 14710 RVA: 0x0017F5A0 File Offset: 0x0017D7A0
	public GClass1144 method_3(int int_2)
	{
		int num = this.int_1 - (int_2 + 1);
		if (num >= 0 && num < this.list_1[this.columnIndex].Count)
		{
			return (GClass1144)this.list_1[this.columnIndex][num];
		}
		return null;
	}

	// Token: 0x04002A8E RID: 10894
	private List<GClass1142>[] list_1;

	// Token: 0x04002A8F RID: 10895
	private int int_1;
}
