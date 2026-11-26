using System;
using System.Drawing;

// Token: 0x020005BD RID: 1469
public sealed class GEventArgs9 : EventArgs
{
	// Token: 0x06002D9B RID: 11675 RVA: 0x00022AC0 File Offset: 0x00020CC0
	internal GEventArgs9(GEnum138 genum138_1, Point point_1)
	{
		this.genum138_0 = genum138_1;
		this.point_0 = point_1;
	}

	// Token: 0x04002174 RID: 8564
	internal GEnum138 genum138_0;

	// Token: 0x04002175 RID: 8565
	internal readonly Point point_0;
}
