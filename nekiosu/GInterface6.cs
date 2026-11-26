using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000121 RID: 289
[GAttribute18(1)]
[ComVisible(false)]
public interface GInterface6<[GAttribute17(0)] out TItem> : IEnumerable<TItem>, IEnumerable where TItem : GClass495
{
	// Token: 0x17000083 RID: 131
	GInterface6<GClass495> this[object object_0]
	{
		get;
	}
}
