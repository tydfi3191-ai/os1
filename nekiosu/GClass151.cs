using System;
using System.Collections.Concurrent;

// Token: 0x02000147 RID: 327
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass151<TItem, [GAttribute17(2)] TItem2>
{
	// Token: 0x06000B41 RID: 2881 RVA: 0x0000D5F6 File Offset: 0x0000B7F6
	public GClass151(Func<TItem, TItem2> func_0)
	{
		GClass228.Method12216(func_0, "creator");
		this._func3694 = func_0;
		this._concurrentDictionary3693 = new ConcurrentDictionary<TItem, TItem2>();
	}

	// Token: 0x06000B42 RID: 2882 RVA: 0x0000D61B File Offset: 0x0000B81B
	public TItem2 Method4701(TItem gparam_0)
	{
		return this._concurrentDictionary3693.GetOrAdd(gparam_0, this._func3694);
	}

	// Token: 0x0400058D RID: 1421
	private readonly ConcurrentDictionary<TItem, TItem2> _concurrentDictionary3693;

	// Token: 0x0400058E RID: 1422
	private readonly Func<TItem, TItem2> _func3694;
}
