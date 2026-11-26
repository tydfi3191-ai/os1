using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02000119 RID: 281
public sealed class GClass210 : GClass207, IEnumerable, IEnumerable<GClass124>
{
	// Token: 0x06000A3E RID: 2622 RVA: 0x0005988C File Offset: 0x00057A8C
	public void Method2239(string string_0, GClass207 gclass207_0)
	{
		List<GClass124> list = this.list2;
		GClass124 gclass = new GClass124();
		gclass.SetRecoveredType21551339_1961(new GClass214(string_0, false));
		gclass.SetRecoveredType18311340_1963(gclass207_0);
		list.Add(gclass);
		gclass207_0.SetRecoveredType18318041_10256(this);
	}

	// Token: 0x06000A3F RID: 2623 RVA: 0x0000A9FA File Offset: 0x00008BFA
	public override GEnum39 GetRegex_12135()
	{
		return GEnum39.Object;
	}

	// Token: 0x06000A40 RID: 2624 RVA: 0x0000CCB5 File Offset: 0x0000AEB5
	public IEnumerator<GClass124> GetEnumerator()
	{
		return this.list2.GetEnumerator();
	}

	// Token: 0x06000A41 RID: 2625 RVA: 0x0000CCC7 File Offset: 0x0000AEC7
	private IEnumerator Method2241()
	{
		return this.GetEnumerator();
	}

	// Token: 0x06000A42 RID: 2626 RVA: 0x0000CCCF File Offset: 0x0000AECF
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.Method2241();
	}

	// Token: 0x04000516 RID: 1302
	private readonly List<GClass124> list2 = new List<GClass124>();
}
