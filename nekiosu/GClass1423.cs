using System;
using System.Collections.Generic;

// Token: 0x02000AE0 RID: 2784
public class GClass1423
{
	// Token: 0x06004DA1 RID: 19873 RVA: 0x000361A5 File Offset: 0x000343A5
	internal GClass1423(int int_2, int int_3)
	{
		this.int_0 = int_3;
		this.int_1 = int_2;
	}

	// Token: 0x06004DA2 RID: 19874 RVA: 0x001F43FC File Offset: 0x001F25FC
	internal GClass1423 Clone()
	{
		GClass1423 gclass = new GClass1423(this.int_1, this.int_0);
		foreach (GClass1413 gclass2 in this.list_0)
		{
			gclass.list_0.Add(gclass2.Clone());
		}
		return gclass;
	}

	// Token: 0x06004DA3 RID: 19875 RVA: 0x001F4470 File Offset: 0x001F2670
	internal virtual List<GClass1413> GenerateTransformations()
	{
		if (this.list_0.Count == 0)
		{
			return null;
		}
		List<GClass1413> list = new List<GClass1413>();
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < this.list_0.Count; i++)
		{
			if (this.list_0[i].int_0 < num2 || num2 == -1)
			{
				num2 = this.list_0[i].int_0;
			}
			if (this.list_0[i].int_1 > num || num == -1)
			{
				num = this.list_0[i].int_1;
			}
		}
		int num3 = num - num2;
		for (int j = 0; j < this.list_0.Count; j++)
		{
			GClass1413 gclass = this.list_0[j].Clone();
			gclass.bool_1 = true;
			if (this.int_0 > 1)
			{
				gclass.bool_0 = true;
				gclass.int_2 = num3 - (gclass.int_1 - gclass.int_0);
				gclass.int_3 = this.int_0;
			}
			gclass.int_0 += this.int_1;
			gclass.int_1 += this.int_1;
			list.Add(gclass);
		}
		return list;
	}

	// Token: 0x040039E3 RID: 14819
	internal int int_0 = 1;

	// Token: 0x040039E4 RID: 14820
	internal int int_1;

	// Token: 0x040039E5 RID: 14821
	internal List<GClass1413> list_0 = new List<GClass1413>();
}
