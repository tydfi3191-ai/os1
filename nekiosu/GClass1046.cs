using System;

// Token: 0x020007F2 RID: 2034
[Attribute2]
public class GClass1046
{
	// Token: 0x06003AE7 RID: 15079 RVA: 0x0002A8F4 File Offset: 0x00028AF4
	public GClass1046(GEnum162 genum162_1, bool bool_2, bool bool_3)
	{
		this.genum162_0 = genum162_1;
		this.bool_1 = bool_2;
		this.bool_0 = bool_3;
	}

	// Token: 0x06003AE8 RID: 15080 RVA: 0x00187BB0 File Offset: 0x00185DB0
	public virtual int GetBaseScore()
	{
		GEnum162 genum = this.genum162_0 & (GEnum162)(-8);
		if (genum <= (GEnum162)256)
		{
			if (genum <= (GEnum162)64)
			{
				if (genum == (GEnum162)8)
				{
					return 10;
				}
				if (genum != (GEnum162)64)
				{
					return 0;
				}
			}
			else if (genum != (GEnum162)128)
			{
				if (genum != (GEnum162)256)
				{
					return 0;
				}
				return 50;
			}
			return 30;
		}
		if (genum <= (GEnum162)1024)
		{
			if (genum == (GEnum162)512)
			{
				return 100;
			}
			if (genum == (GEnum162)1024)
			{
				return 300;
			}
		}
		else
		{
			if (genum == (GEnum162)8192)
			{
				return 100;
			}
			if (genum == (GEnum162)16384)
			{
				return 500;
			}
		}
		return 0;
	}

	// Token: 0x04002BA1 RID: 11169
	public bool bool_0;

	// Token: 0x04002BA2 RID: 11170
	public bool bool_1;

	// Token: 0x04002BA3 RID: 11171
	public int int_0;

	// Token: 0x04002BA4 RID: 11172
	public GEnum162 genum162_0;
}
