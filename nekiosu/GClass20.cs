using System;
using System.Collections.ObjectModel;

// Token: 0x02000024 RID: 36
public sealed class GClass20 : KeyedCollection<string, GClass229>
{
	// Token: 0x060000D1 RID: 209 RVA: 0x00006E9A File Offset: 0x0000509A
	protected override string GetKeyForItem(GClass229 item)
	{
		return item.GetText9656_12360();
	}
}
