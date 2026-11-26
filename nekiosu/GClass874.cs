using System;
using System.Collections.Generic;

// Token: 0x0200061E RID: 1566
public abstract class GClass874 : GClass861
{
	// Token: 0x06002F9A RID: 12186 RVA: 0x00023DAD File Offset: 0x00021FAD
	protected GClass874(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
	}

	// Token: 0x06002F9B RID: 12187 RVA: 0x0002406E File Offset: 0x0002226E
	protected void method_19()
	{
		base.method_16();
		this.list_11 = new List<float>();
		this.list_12 = new List<float>();
	}

	// Token: 0x06002F9C RID: 12188 RVA: 0x00127DC0 File Offset: 0x00125FC0
	internal override void Apply(GEnum143 genum143_0)
	{
		GClass629 gclass = (GClass629)this.list_2[0];
		int num = 0;
		foreach (GClass1413 gclass2 in this.list_6)
		{
			GClass15.Method12592<float>(this.list_11, num, ref gclass2.float_0);
			GClass15.Method12592<float>(this.list_12, num, ref gclass2.float_1);
			GClass15.Method12592<int>(this.list_9, num, ref gclass2.int_0);
			GClass15.Method12592<int>(this.list_10, num, ref gclass2.int_1);
			num++;
		}
	}

	// Token: 0x06002F9D RID: 12189 RVA: 0x00127E70 File Offset: 0x00126070
	protected void method_20(GClass1413 gclass1413_0)
	{
		this.list_9.Add(gclass1413_0.int_0);
		this.list_10.Add(gclass1413_0.int_1);
		this.list_11.Add(gclass1413_0.float_0);
		this.list_12.Add(gclass1413_0.float_1);
	}

	// Token: 0x04002258 RID: 8792
	protected List<float> list_11;

	// Token: 0x04002259 RID: 8793
	protected List<float> list_12;
}
