using System;

// Token: 0x020006DB RID: 1755
public sealed class GClass1047 : GClass1046
{
	// Token: 0x06003418 RID: 13336 RVA: 0x00026CC4 File Offset: 0x00024EC4
	public GClass1047(GEnum162 genum162_1, bool bool_2, bool bool_3) : base(genum162_1, bool_2, bool_3)
	{
	}

	// Token: 0x06003419 RID: 13337 RVA: 0x001576F4 File Offset: 0x001558F4
	public override int GetBaseScore()
	{
		GEnum162 genum = this.genum162_0 & (GEnum162)(-8);
		int result = 0;
		if ((genum & (GEnum162)1536) > (GEnum162)0)
		{
			result = 300;
		}
		else if ((genum & (GEnum162)32768) > (GEnum162)0)
		{
			result = 200;
		}
		return result;
	}
}
