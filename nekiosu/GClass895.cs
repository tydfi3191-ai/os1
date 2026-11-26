using System;

// Token: 0x020005D1 RID: 1489
public sealed class GClass895 : GClass894
{
	// Token: 0x06002E06 RID: 11782 RVA: 0x00022DB8 File Offset: 0x00020FB8
	public GClass895(GClass902 gclass902_1)
	{
		base.method_6((GEnum142)3, gclass902_1);
	}

	// Token: 0x06002E07 RID: 11783 RVA: 0x00121A54 File Offset: 0x0011FC54
	internal override GClass833 CreateAction(GEnum141 genum141_0, GEnum140 genum140_0)
	{
		GClass833 result;
		if (genum141_0 != (GEnum141)0)
		{
			if (genum141_0 != (GEnum141)8)
			{
				if (genum141_0 != (GEnum141)9)
				{
					throw new NotImplementedException();
				}
				result = new GClass837(this, genum140_0);
			}
			else
			{
				result = new GClass835(this, genum140_0);
			}
		}
		else
		{
			result = new GClass836(this, genum140_0);
		}
		return result;
	}
}
