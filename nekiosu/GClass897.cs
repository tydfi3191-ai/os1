using System;

// Token: 0x020005D6 RID: 1494
public sealed class GClass897 : GClass894
{
	// Token: 0x06002E1F RID: 11807 RVA: 0x00022F5A File Offset: 0x0002115A
	public GClass897(GClass902 gclass902_1)
	{
		base.method_6((GEnum142)4, gclass902_1);
	}

	// Token: 0x06002E20 RID: 11808 RVA: 0x00022F6A File Offset: 0x0002116A
	internal override GClass833 CreateAction(GEnum141 genum141_0, GEnum140 genum140_0)
	{
		if (genum141_0 != (GEnum141)0)
		{
			throw new NotImplementedException();
		}
		return new GClass860(this, genum140_0);
	}
}
