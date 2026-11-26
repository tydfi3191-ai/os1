using System;
using System.Collections.Generic;

// Token: 0x02000C36 RID: 3126
public sealed class GClass1603 : IComparer<GClass1593>
{
	// Token: 0x0600545F RID: 21599 RVA: 0x0020FFC0 File Offset: 0x0020E1C0
	public int Compare(GClass1593 x, GClass1593 y)
	{
		return y.GetPriority().CompareTo(x.GetPriority());
	}
}
