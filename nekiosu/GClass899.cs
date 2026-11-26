using System;

// Token: 0x020005D9 RID: 1497
public sealed class GClass899 : GClass894
{
	// Token: 0x06002E24 RID: 11812 RVA: 0x00022FA9 File Offset: 0x000211A9
	public GClass899(GClass902 gclass902_1)
	{
		base.method_6((GEnum142)1, gclass902_1);
	}

	// Token: 0x06002E25 RID: 11813 RVA: 0x00121E24 File Offset: 0x00120024
	internal override GClass833 CreateAction(GEnum141 genum141_0, GEnum140 genum140_0)
	{
		if (genum141_0 != (GEnum141)0)
		{
			switch (genum141_0)
			{
			case (GEnum141)3:
				return new GClass891(this, genum140_0);
			case (GEnum141)8:
				return new GClass884(this, genum140_0);
			case (GEnum141)9:
				return new GClass889(this, genum140_0);
			case (GEnum141)16:
				return new GClass882(this, genum140_0);
			case (GEnum141)17:
				return new GClass883(this, genum140_0);
			case (GEnum141)18:
				return new GClass885(this, genum140_0);
			case (GEnum141)19:
				return new GClass893(this, genum140_0);
			case (GEnum141)20:
				return new GClass887(this, genum140_0);
			case (GEnum141)21:
				return new GClass892(this, genum140_0);
			case (GEnum141)22:
				return new GClass890(this, genum140_0);
			case (GEnum141)23:
				return new GClass886(this, genum140_0);
			}
			throw new NotImplementedException();
		}
		return new GClass888(this, genum140_0);
	}
}
