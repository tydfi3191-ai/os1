using System;
using System.Collections.Generic;

// Token: 0x02000621 RID: 1569
public abstract class GClass878 : GClass861
{
	// Token: 0x06002FA5 RID: 12197 RVA: 0x00023DAD File Offset: 0x00021FAD
	protected GClass878(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
	}

	// Token: 0x06002FA6 RID: 12198 RVA: 0x000240B9 File Offset: 0x000222B9
	protected void method_19()
	{
		base.method_16();
		this.list_11 = new List<GStruct84>();
		this.list_12 = new List<GStruct84>();
	}

	// Token: 0x06002FA7 RID: 12199 RVA: 0x00127FB4 File Offset: 0x001261B4
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		foreach (GClass1413 gclass in this.list_6)
		{
			GClass15.Method12592<GStruct84>(this.list_11, num, ref gclass.gstruct84_0);
			GClass15.Method12592<GStruct84>(this.list_12, num, ref gclass.gstruct84_1);
			GClass15.Method12592<int>(this.list_9, num, ref gclass.int_0);
			GClass15.Method12592<int>(this.list_10, num, ref gclass.int_1);
			num++;
		}
	}

	// Token: 0x06002FA8 RID: 12200 RVA: 0x00128050 File Offset: 0x00126250
	protected void method_20(GClass1413 gclass1413_0)
	{
		this.list_9.Add(gclass1413_0.int_0);
		this.list_10.Add(gclass1413_0.int_1);
		this.list_11.Add(gclass1413_0.gstruct84_0);
		this.list_12.Add(gclass1413_0.gstruct84_1);
	}

	// Token: 0x0400225D RID: 8797
	protected GStruct84 gstruct84_0;

	// Token: 0x0400225E RID: 8798
	protected List<GStruct84> list_11;

	// Token: 0x0400225F RID: 8799
	protected List<GStruct84> list_12;
}
