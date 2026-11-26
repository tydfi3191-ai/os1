using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;

// Token: 0x020001A2 RID: 418
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass218<[GAttribute17(2)] TItem> : IEnumerable<TItem>, IList, IEnumerable, ICollection, GInterface9, ICollection<TItem>
{
	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x06000D91 RID: 3473 RVA: 0x0000EE20 File Offset: 0x0000D020
	public int Count
	{
		get
		{
			if (this._iCollection8357 != null)
			{
				return this._iCollection8357.Count;
			}
			return this._iList8356.Count;
		}
	}

	// Token: 0x170000BA RID: 186
	// (get) Token: 0x06000D92 RID: 3474 RVA: 0x0000EE41 File Offset: 0x0000D041
	public bool IsReadOnly
	{
		get
		{
			if (this._iCollection8357 != null)
			{
				return this._iCollection8357.IsReadOnly;
			}
			return this._iList8356.IsReadOnly;
		}
	}

	// Token: 0x06000D93 RID: 3475 RVA: 0x0000EE62 File Offset: 0x0000D062
	private object Method10734(int int_0)
	{
		if (this._iCollection8357 != null)
		{
			throw new InvalidOperationException("Wrapped ICollection<T> does not support indexer.");
		}
		return this._iList8356[int_0];
	}

	// Token: 0x06000D94 RID: 3476 RVA: 0x0000EE83 File Offset: 0x0000D083
	private void Method10735(int int_0, object object_0)
	{
		if (this._iCollection8357 != null)
		{
			throw new InvalidOperationException("Wrapped ICollection<T> does not support indexer.");
		}
		GClass218<TItem>.Method10747(object_0);
		this._iList8356[int_0] = (TItem)((object)object_0);
	}

	// Token: 0x170000BB RID: 187
	object IList.this[int index]
	{
		get
		{
			return this.Method10734(index);
		}
		set
		{
			this.Method10735(index, value);
		}
	}

	// Token: 0x06000D97 RID: 3479 RVA: 0x0005F578 File Offset: 0x0005D778
	public GClass218(IList ilist_0)
	{
		GClass228.Method12216(ilist_0, "list");
		ICollection<TItem> collection = ilist_0 as ICollection<TItem>;
		if (collection != null)
		{
			this._iCollection8357 = collection;
			return;
		}
		this._iList8356 = ilist_0;
	}

	// Token: 0x06000D98 RID: 3480 RVA: 0x0000EEC8 File Offset: 0x0000D0C8
	public GClass218(ICollection<TItem> icollection_0)
	{
		GClass228.Method12216(icollection_0, "list");
		this._iCollection8357 = icollection_0;
	}

	// Token: 0x06000D99 RID: 3481 RVA: 0x0000EEE2 File Offset: 0x0000D0E2
	public void Add(TItem item)
	{
		if (this._iCollection8357 != null)
		{
			this._iCollection8357.Add(item);
			return;
		}
		this._iList8356.Add(item);
	}

	// Token: 0x06000D9A RID: 3482 RVA: 0x0000EF0B File Offset: 0x0000D10B
	public void Clear()
	{
		if (this._iCollection8357 != null)
		{
			this._iCollection8357.Clear();
			return;
		}
		this._iList8356.Clear();
	}

	// Token: 0x06000D9B RID: 3483 RVA: 0x0000EF2C File Offset: 0x0000D12C
	public bool Contains(TItem item)
	{
		if (this._iCollection8357 != null)
		{
			return this._iCollection8357.Contains(item);
		}
		return this._iList8356.Contains(item);
	}

	// Token: 0x06000D9C RID: 3484 RVA: 0x0000EF54 File Offset: 0x0000D154
	public void CopyTo(TItem[] array, int arrayIndex)
	{
		if (this._iCollection8357 != null)
		{
			this._iCollection8357.CopyTo(array, arrayIndex);
			return;
		}
		this._iList8356.CopyTo(array, arrayIndex);
	}

	// Token: 0x06000D9D RID: 3485 RVA: 0x0000EF79 File Offset: 0x0000D179
	public bool Remove(TItem item)
	{
		if (this._iCollection8357 != null)
		{
			return this._iCollection8357.Remove(item);
		}
		bool flag = this._iList8356.Contains(item);
		if (flag)
		{
			this._iList8356.Remove(item);
		}
		return flag;
	}

	// Token: 0x06000D9E RID: 3486 RVA: 0x0005F5B0 File Offset: 0x0005D7B0
	public IEnumerator<TItem> GetEnumerator()
	{
		IEnumerable<TItem> iCollection = this._iCollection8357;
		return (iCollection ?? this._iList8356.Cast<TItem>()).GetEnumerator();
	}

	// Token: 0x06000D9F RID: 3487 RVA: 0x0005F5DC File Offset: 0x0005D7DC
	private IEnumerator Method10736()
	{
		IEnumerable iCollection = this._iCollection8357;
		return (iCollection ?? this._iList8356).GetEnumerator();
	}

	// Token: 0x06000DA0 RID: 3488 RVA: 0x0000EFB5 File Offset: 0x0000D1B5
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.Method10736();
	}

	// Token: 0x06000DA1 RID: 3489 RVA: 0x0000EFBD File Offset: 0x0000D1BD
	[GAttribute18(2)]
	private int Method10737(object object_0)
	{
		GClass218<TItem>.Method10747(object_0);
		this.Add((TItem)((object)object_0));
		return this.Count - 1;
	}

	// Token: 0x06000DA2 RID: 3490 RVA: 0x0000EFD9 File Offset: 0x0000D1D9
	int IList.Add(object value)
	{
		return this.Method10737(value);
	}

	// Token: 0x06000DA3 RID: 3491 RVA: 0x0000EFE2 File Offset: 0x0000D1E2
	[GAttribute18(2)]
	private bool Method10738(object object_0)
	{
		return GClass218<TItem>.Method10748(object_0) && this.Contains((TItem)((object)object_0));
	}

	// Token: 0x06000DA4 RID: 3492 RVA: 0x0000EFFA File Offset: 0x0000D1FA
	bool IList.Contains(object value)
	{
		return this.Method10738(value);
	}

	// Token: 0x06000DA5 RID: 3493 RVA: 0x0000F003 File Offset: 0x0000D203
	[GAttribute18(2)]
	private int Method10739(object object_0)
	{
		if (this._iCollection8357 != null)
		{
			throw new InvalidOperationException("Wrapped ICollection<T> does not support IndexOf.");
		}
		if (GClass218<TItem>.Method10748(object_0))
		{
			return this._iList8356.IndexOf((TItem)((object)object_0));
		}
		return -1;
	}

	// Token: 0x06000DA6 RID: 3494 RVA: 0x0000F038 File Offset: 0x0000D238
	int IList.IndexOf(object value)
	{
		return this.Method10739(value);
	}

	// Token: 0x06000DA7 RID: 3495 RVA: 0x0000F041 File Offset: 0x0000D241
	private void Method10740(int int_0)
	{
		if (this._iCollection8357 != null)
		{
			throw new InvalidOperationException("Wrapped ICollection<T> does not support RemoveAt.");
		}
		this._iList8356.RemoveAt(int_0);
	}

	// Token: 0x06000DA8 RID: 3496 RVA: 0x0000F062 File Offset: 0x0000D262
	void IList.RemoveAt(int index)
	{
		this.Method10740(index);
	}

	// Token: 0x06000DA9 RID: 3497 RVA: 0x0000F06B File Offset: 0x0000D26B
	[GAttribute18(2)]
	private void Method10741(int int_0, object object_0)
	{
		if (this._iCollection8357 != null)
		{
			throw new InvalidOperationException("Wrapped ICollection<T> does not support Insert.");
		}
		GClass218<TItem>.Method10747(object_0);
		this._iList8356.Insert(int_0, (TItem)((object)object_0));
	}

	// Token: 0x06000DAA RID: 3498 RVA: 0x0000F09D File Offset: 0x0000D29D
	void IList.Insert(int index, object value)
	{
		this.Method10741(index, value);
	}

	// Token: 0x06000DAB RID: 3499 RVA: 0x0000F0A7 File Offset: 0x0000D2A7
	private bool Method10742()
	{
		if (this._iCollection8357 != null)
		{
			return this._iCollection8357.IsReadOnly;
		}
		return this._iList8356.IsFixedSize;
	}

	// Token: 0x170000BC RID: 188
	// (get) Token: 0x06000DAC RID: 3500 RVA: 0x0000F0C8 File Offset: 0x0000D2C8
	bool IList.IsFixedSize
	{
		get
		{
			return this.Method10742();
		}
	}

	// Token: 0x06000DAD RID: 3501 RVA: 0x0000F0D0 File Offset: 0x0000D2D0
	[GAttribute18(2)]
	private void Method10743(object object_0)
	{
		if (GClass218<TItem>.Method10748(object_0))
		{
			this.Remove((TItem)((object)object_0));
		}
	}

	// Token: 0x06000DAE RID: 3502 RVA: 0x0000F0E7 File Offset: 0x0000D2E7
	void IList.Remove(object value)
	{
		this.Method10743(value);
	}

	// Token: 0x06000DAF RID: 3503 RVA: 0x0000F0F0 File Offset: 0x0000D2F0
	private void Method10744(Array array_0, int int_0)
	{
		this.CopyTo((TItem[])array_0, int_0);
	}

	// Token: 0x06000DB0 RID: 3504 RVA: 0x0000F0FF File Offset: 0x0000D2FF
	void ICollection.CopyTo(Array array, int index)
	{
		this.Method10744(array, index);
	}

	// Token: 0x06000DB1 RID: 3505 RVA: 0x000090C4 File Offset: 0x000072C4
	private bool Method10745()
	{
		return false;
	}

	// Token: 0x170000BD RID: 189
	// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x0000F109 File Offset: 0x0000D309
	bool ICollection.IsSynchronized
	{
		get
		{
			return this.Method10745();
		}
	}

	// Token: 0x06000DB3 RID: 3507 RVA: 0x0000F111 File Offset: 0x0000D311
	private object Method10746()
	{
		if (this._value8358 == null)
		{
			Interlocked.CompareExchange(ref this._value8358, new object(), null);
		}
		return this._value8358;
	}

	// Token: 0x170000BE RID: 190
	// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0000F133 File Offset: 0x0000D333
	object ICollection.SyncRoot
	{
		get
		{
			return this.Method10746();
		}
	}

	// Token: 0x06000DB5 RID: 3509 RVA: 0x0000F13B File Offset: 0x0000D33B
	[GAttribute18(2)]
	private static void Method10747(object object_0)
	{
		if (!GClass218<TItem>.Method10748(object_0))
		{
			throw new ArgumentException("The value '{0}' is not of type '{1}' and cannot be used in this generic collection.".Method6825(CultureInfo.InvariantCulture, object_0, typeof(TItem)), "#=zUkSU2UA=");
		}
	}

	// Token: 0x06000DB6 RID: 3510 RVA: 0x0000F16A File Offset: 0x0000D36A
	[GAttribute18(2)]
	private static bool Method10748(object object_0)
	{
		return object_0 is TItem || (object_0 == null && (!typeof(TItem).Method6714() || GClass279.IsNullableType(typeof(TItem))));
	}

	// Token: 0x06000DB7 RID: 3511 RVA: 0x0000F19C File Offset: 0x0000D39C
	public object Method10749()
	{
		return this._iCollection8357 ?? this._iList8356;
	}

	// Token: 0x170000BF RID: 191
	// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x0000F1AE File Offset: 0x0000D3AE
	object GInterface9.Value8359
	{
		get
		{
			return this.Method10749();
		}
	}

	// Token: 0x0400067C RID: 1660
	[GAttribute17(2)]
	private readonly IList _iList8356;

	// Token: 0x0400067D RID: 1661
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private readonly ICollection<TItem> _iCollection8357;

	// Token: 0x0400067E RID: 1662
	[GAttribute17(2)]
	private object _value8358;
}
