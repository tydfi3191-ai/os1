using System;
using System.Collections.Generic;

// Token: 0x0200060A RID: 1546
public abstract class GClass862 : GClass861
{
	// Token: 0x06002F4B RID: 12107 RVA: 0x00023DAD File Offset: 0x00021FAD
	protected GClass862(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
	}

	// Token: 0x06002F4C RID: 12108 RVA: 0x00023DB7 File Offset: 0x00021FB7
	protected void method_19()
	{
		base.method_16();
		this.list_11 = new List<GStruct88>();
		this.list_12 = new List<GStruct88>();
	}

	// Token: 0x06002F4D RID: 12109 RVA: 0x001268A0 File Offset: 0x00124AA0
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		foreach (GClass1413 gclass in this.list_6)
		{
			GClass15.Method12592<GStruct88>(this.list_11, num, ref gclass.gstruct88_0);
			GClass15.Method12592<GStruct88>(this.list_12, num, ref gclass.gstruct88_1);
			GClass15.Method12592<int>(this.list_9, num, ref gclass.int_0);
			GClass15.Method12592<int>(this.list_10, num, ref gclass.int_1);
			num++;
		}
	}

	// Token: 0x0400223A RID: 8762
	protected List<GStruct88> list_11;

	// Token: 0x0400223B RID: 8763
	protected List<GStruct88> list_12;
}
