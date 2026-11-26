using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x020000AB RID: 171
public sealed class GClass209 : GClass207, IEnumerable, IEnumerable<GClass207>
{
	// Token: 0x06000443 RID: 1091 RVA: 0x00008348 File Offset: 0x00006548
	public void AddToken(GClass207 gclass207_0)
	{
		this.list.Add(gclass207_0);
		gclass207_0.SetRecoveredType18318041_10256(this);
	}

	// Token: 0x06000444 RID: 1092 RVA: 0x0000835D File Offset: 0x0000655D
	public override GEnum39 GetRegex_12135()
	{
		return GEnum39.Array;
	}

	// Token: 0x06000445 RID: 1093 RVA: 0x00008360 File Offset: 0x00006560
	public IEnumerator<GClass207> GetEnumerator()
	{
		return this.list.GetEnumerator();
	}

	// Token: 0x06000446 RID: 1094 RVA: 0x00008372 File Offset: 0x00006572
	private IEnumerator Method9497()
	{
		return this.GetEnumerator();
	}

	// Token: 0x06000447 RID: 1095 RVA: 0x0000837A File Offset: 0x0000657A
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.Method9497();
	}

	// Token: 0x040003B9 RID: 953
	private readonly List<GClass207> list = new List<GClass207>();
}
