using System;
using System.Collections.Generic;

// Token: 0x02000496 RID: 1174
public sealed class GClass674 : IComparer<GClass675>
{
	// Token: 0x060023B6 RID: 9142 RVA: 0x0001C328 File Offset: 0x0001A528
	internal GClass674(Comparison<GClass1051> comparison_1)
	{
		this.comparison_0 = comparison_1;
	}

	// Token: 0x060023B7 RID: 9143 RVA: 0x0001C337 File Offset: 0x0001A537
	public int Compare(GClass675 x, GClass675 y)
	{
		if (x == y)
		{
			return 0;
		}
		if (x.gclass1051_0 == null)
		{
			return -1;
		}
		if (y.gclass1051_0 == null)
		{
			return 1;
		}
		return this.comparison_0(x.gclass1051_0, y.gclass1051_0);
	}

	// Token: 0x040018CD RID: 6349
	private Comparison<GClass1051> comparison_0;
}
