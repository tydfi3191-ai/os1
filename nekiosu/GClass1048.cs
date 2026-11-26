using System;

// Token: 0x0200077C RID: 1916
public sealed class GClass1048 : GClass1046
{
	// Token: 0x06003844 RID: 14404 RVA: 0x00026CC4 File Offset: 0x00024EC4
	public GClass1048(GEnum162 genum162_1, bool bool_2, bool bool_3) : base(genum162_1, bool_2, bool_3)
	{
	}

	// Token: 0x06003845 RID: 14405 RVA: 0x00175980 File Offset: 0x00173B80
	public override int GetBaseScore()
	{
		GEnum162 genum = this.genum162_0 & (GEnum162)(-8);
		if (genum <= (GEnum162)33554432)
		{
			if (genum == (GEnum162)16777216)
			{
				return 50;
			}
			if (genum == (GEnum162)33554432)
			{
				return 100;
			}
		}
		else
		{
			if (genum == (GEnum162)67108864)
			{
				return 200;
			}
			if (genum == (GEnum162)134217728 || genum == (GEnum162)268435456)
			{
				return 300;
			}
		}
		return base.GetBaseScore();
	}
}
