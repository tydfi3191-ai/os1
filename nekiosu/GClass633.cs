using System;
using System.IO;

// Token: 0x02000467 RID: 1127
public sealed class GClass633 : GClass629
{
	// Token: 0x06002283 RID: 8835 RVA: 0x0001B72C File Offset: 0x0001992C
	internal GClass633(GClass1374 gclass1374_1, string string_1, int int_3)
	{
		this.gclass1374_0 = gclass1374_1;
		this.bool_1 = true;
		this.genum119_0 = GEnum119.Video;
		this.string_0 = Path.GetFileName(string_1);
		this.gclass1360_0 = gclass1374_1;
		this.int_2 = int_3;
		this.bool_0 = true;
	}

	// Token: 0x06002284 RID: 8836 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool LoadTextures()
	{
		return false;
	}

	// Token: 0x06002285 RID: 8837 RVA: 0x0001B76A File Offset: 0x0001996A
	internal override void SetStartTime(int int_3)
	{
		if (this.gclass1374_0 != null)
		{
			this.gclass1374_0.method_49(int_3);
		}
		this.int_2 = int_3;
	}

	// Token: 0x06002286 RID: 8838 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void SetEndTime(int int_3)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06002287 RID: 8839 RVA: 0x0001B787 File Offset: 0x00019987
	internal override GClass629 Clone()
	{
		return new GClass633(this.gclass1374_0, this.string_0, this.int_2);
	}

	// Token: 0x040017E7 RID: 6119
	internal GClass1374 gclass1374_0;
}
