using System;

// Token: 0x0200062B RID: 1579
public abstract class GClass881 : GClass833
{
	// Token: 0x06002FDB RID: 12251 RVA: 0x0002373D File Offset: 0x0002193D
	internal GClass881(GClass899 gclass899_0, GEnum140 genum140_1) : base(gclass899_0, genum140_1)
	{
	}

	// Token: 0x06002FDC RID: 12252 RVA: 0x00128890 File Offset: 0x00126A90
	internal void method_14(GClass881.GDelegate82 gdelegate82_0)
	{
		for (int i = base.method_7(); i < this.list_2.Count; i++)
		{
			GClass1539 gclass1539_ = (GClass1539)this.list_2[i];
			gdelegate82_0(gclass1539_);
		}
	}

	// Token: 0x0200062C RID: 1580
	// (Invoke) Token: 0x06002FDE RID: 12254
	public delegate void GDelegate82(GClass1539 gclass1539_0);
}
