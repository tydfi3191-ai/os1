using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

// Token: 0x020001C6 RID: 454
[GAttribute17(0)]
[GAttribute18(1)]
[ComVisible(false)]
[GAttribute13]
public struct GStruct34<[GAttribute17(0)] TItem> : IEnumerable<TItem>, IEnumerable, GInterface6<TItem>, IEquatable<GStruct34<TItem>> where TItem : GClass495
{
	// Token: 0x170000CB RID: 203
	public GInterface6<GClass495> this[object object_0]
	{
		get
		{
			if (this._iEnumerable10042 == null)
			{
				return GStruct34<GClass495>._recoveredType235310041;
			}
			return new GStruct34<GClass495>(this._iEnumerable10042.Method5753(object_0));
		}
	}

	// Token: 0x06000E77 RID: 3703 RVA: 0x0000F8DF File Offset: 0x0000DADF
	public GStruct34(IEnumerable<TItem> ienumerable_0)
	{
		GClass228.Method12216(ienumerable_0, "enumerable");
		this._iEnumerable10042 = ienumerable_0;
	}

	// Token: 0x06000E78 RID: 3704 RVA: 0x0000F8F3 File Offset: 0x0000DAF3
	public IEnumerator<TItem> GetEnumerator()
	{
		return ((IEnumerable<TItem>)(this._iEnumerable10042 ?? GStruct34<TItem>._recoveredType235310041)).GetEnumerator();
	}

	// Token: 0x06000E79 RID: 3705 RVA: 0x0000F913 File Offset: 0x0000DB13
	private IEnumerator Method12883()
	{
		return this.GetEnumerator();
	}

	// Token: 0x06000E7A RID: 3706 RVA: 0x0000F91B File Offset: 0x0000DB1B
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.Method12883();
	}

	// Token: 0x06000E7B RID: 3707 RVA: 0x0000F923 File Offset: 0x0000DB23
	public bool Equals([GAttribute17(new byte[]
	{
		0,
		1
	})] GStruct34<TItem> other)
	{
		return object.Equals(this._iEnumerable10042, other._iEnumerable10042);
	}

	// Token: 0x06000E7C RID: 3708 RVA: 0x000608EC File Offset: 0x0005EAEC
	[GAttribute18(2)]
	public override bool Equals(object obj)
	{
		if (obj is GStruct34<TItem>)
		{
			GStruct34<TItem> other = (GStruct34<TItem>)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x06000E7D RID: 3709 RVA: 0x0000F936 File Offset: 0x0000DB36
	public override int GetHashCode()
	{
		if (this._iEnumerable10042 == null)
		{
			return 0;
		}
		return this._iEnumerable10042.GetHashCode();
	}

	// Token: 0x04000716 RID: 1814
	[GAttribute17(new byte[]
	{
		0,
		1
	})]
	public static readonly GStruct34<TItem> _recoveredType235310041 = new GStruct34<TItem>(Enumerable.Empty<TItem>());

	// Token: 0x04000717 RID: 1815
	private readonly IEnumerable<TItem> _iEnumerable10042;
}
