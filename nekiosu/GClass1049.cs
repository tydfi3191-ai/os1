using System;

// Token: 0x020007BE RID: 1982
public sealed class GClass1049 : GClass1046
{
	// Token: 0x060039D1 RID: 14801 RVA: 0x00026CC4 File Offset: 0x00024EC4
	public GClass1049(GEnum162 genum162_1, bool bool_2, bool bool_3) : base(genum162_1, bool_2, bool_3)
	{
	}

	// Token: 0x060039D2 RID: 14802 RVA: 0x00181D84 File Offset: 0x0017FF84
	public override int GetBaseScore()
	{
		GEnum162 genum = this.genum162_0 & (GEnum162)(-8);
		int result;
		if (genum != (GEnum162)2048)
		{
			if (genum != (GEnum162)16384)
			{
				result = base.GetBaseScore();
			}
			else
			{
				result = 200;
			}
		}
		else
		{
			result = 100;
		}
		return result;
	}
}
