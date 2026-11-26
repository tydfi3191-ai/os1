using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x020001C5 RID: 453
[ComVisible(false)]
public sealed class GClass236 : IEqualityComparer<GClass495>
{
	// Token: 0x06000E73 RID: 3699 RVA: 0x0000F89E File Offset: 0x0000DA9E
	[GAttribute18(2)]
	public bool Equals(GClass495 x, GClass495 y)
	{
		return GClass495.DeepEquals(x, y);
	}

	// Token: 0x06000E74 RID: 3700 RVA: 0x0000F8A7 File Offset: 0x0000DAA7
	[GAttribute18(1)]
	public int GetHashCode(GClass495 obj)
	{
		if (obj == null)
		{
			return 0;
		}
		return obj.Method14364();
	}
}
