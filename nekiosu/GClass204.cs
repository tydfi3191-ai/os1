using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

// Token: 0x02000196 RID: 406
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass204<[GAttribute17(2)] TItem, [GAttribute17(2)] TItem2> : IEnumerable, IEnumerable<KeyValuePair<TItem, TItem2>>, IDictionary, ICollection, GInterface8, IDictionary<TItem, TItem2>, ICollection<KeyValuePair<TItem, TItem2>>
{
	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x06000D3F RID: 3391 RVA: 0x0000E7D3 File Offset: 0x0000C9D3
	public ICollection<TItem> Keys
	{
		get
		{
			if (this._iDictionary7878 != null)
			{
				return this._iDictionary7878.Keys.Cast<TItem>().ToList<TItem>();
			}
			return this.GetIDictionary7879_10037().Keys;
		}
	}

	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x06000D40 RID: 3392 RVA: 0x0000E7FE File Offset: 0x0000C9FE
	public ICollection<TItem2> Values
	{
		get
		{
			if (this._iDictionary7878 != null)
			{
				return this._iDictionary7878.Values.Cast<TItem2>().ToList<TItem2>();
			}
			return this.GetIDictionary7879_10037().Values;
		}
	}

	// Token: 0x170000A9 RID: 169
	public TItem2 this[TItem key]
	{
		get
		{
			if (this._iDictionary7878 != null)
			{
				return (TItem2)((object)this._iDictionary7878[key]);
			}
			return this.GetIDictionary7879_10037()[key];
		}
		set
		{
			if (this._iDictionary7878 != null)
			{
				this._iDictionary7878[key] = value;
				return;
			}
			this.GetIDictionary7879_10037()[key] = value;
		}
	}

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x06000D43 RID: 3395 RVA: 0x0000E885 File Offset: 0x0000CA85
	public int Count
	{
		get
		{
			if (this._iDictionary7878 != null)
			{
				return this._iDictionary7878.Count;
			}
			return this.GetIDictionary7879_10037().Count;
		}
	}

	// Token: 0x170000AB RID: 171
	// (get) Token: 0x06000D44 RID: 3396 RVA: 0x0000E8A6 File Offset: 0x0000CAA6
	public bool IsReadOnly
	{
		get
		{
			if (this._iDictionary7878 != null)
			{
				return this._iDictionary7878.IsReadOnly;
			}
			return this.GetIDictionary7879_10037().IsReadOnly;
		}
	}

	// Token: 0x06000D45 RID: 3397 RVA: 0x0000E8C7 File Offset: 0x0000CAC7
	private object Method10035(object object_0)
	{
		if (this._iDictionary7878 != null)
		{
			return this._iDictionary7878[object_0];
		}
		return this.GetIDictionary7879_10037()[(TItem)((object)object_0)];
	}

	// Token: 0x06000D46 RID: 3398 RVA: 0x0000E8F4 File Offset: 0x0000CAF4
	private void Method10036(object object_0, object object_1)
	{
		if (this._iDictionary7878 != null)
		{
			this._iDictionary7878[object_0] = object_1;
			return;
		}
		this.GetIDictionary7879_10037()[(TItem)((object)object_0)] = (TItem2)((object)object_1);
	}

	// Token: 0x170000AC RID: 172
	object IDictionary.this[object key]
	{
		get
		{
			return this.Method10035(key);
		}
		set
		{
			this.Method10036(key, value);
		}
	}

	// Token: 0x06000D49 RID: 3401 RVA: 0x0000E936 File Offset: 0x0000CB36
	public GClass204(IDictionary idictionary_0)
	{
		GClass228.Method12216(idictionary_0, "dictionary");
		this._iDictionary7878 = idictionary_0;
	}

	// Token: 0x06000D4A RID: 3402 RVA: 0x0000E950 File Offset: 0x0000CB50
	public GClass204(IDictionary<TItem, TItem2> idictionary_0)
	{
		GClass228.Method12216(idictionary_0, "dictionary");
		this._iDictionary7879 = idictionary_0;
	}

	// Token: 0x06000D4B RID: 3403 RVA: 0x0000E96A File Offset: 0x0000CB6A
	internal IDictionary<TItem, TItem2> GetIDictionary7879_10037()
	{
		return this._iDictionary7879;
	}

	// Token: 0x06000D4C RID: 3404 RVA: 0x0000E972 File Offset: 0x0000CB72
	public void Add(TItem key, TItem2 value)
	{
		if (this._iDictionary7878 != null)
		{
			this._iDictionary7878.Add(key, value);
			return;
		}
		if (this._iDictionary7879 == null)
		{
			throw new NotSupportedException();
		}
		this._iDictionary7879.Add(key, value);
	}

	// Token: 0x06000D4D RID: 3405 RVA: 0x0000E9AF File Offset: 0x0000CBAF
	public bool ContainsKey(TItem key)
	{
		if (this._iDictionary7878 != null)
		{
			return this._iDictionary7878.Contains(key);
		}
		return this.GetIDictionary7879_10037().ContainsKey(key);
	}

	// Token: 0x06000D4E RID: 3406 RVA: 0x0000E9D7 File Offset: 0x0000CBD7
	public bool Remove(TItem key)
	{
		if (this._iDictionary7878 == null)
		{
			return this.GetIDictionary7879_10037().Remove(key);
		}
		if (this._iDictionary7878.Contains(key))
		{
			this._iDictionary7878.Remove(key);
			return true;
		}
		return false;
	}

	// Token: 0x06000D4F RID: 3407 RVA: 0x0005F384 File Offset: 0x0005D584
	public bool TryGetValue(TItem key, [GAttribute17(2)] out TItem2 value)
	{
		if (this._iDictionary7878 == null)
		{
			return this.GetIDictionary7879_10037().TryGetValue(key, out value);
		}
		if (!this._iDictionary7878.Contains(key))
		{
			value = default(TItem2);
			return false;
		}
		value = (TItem2)((object)this._iDictionary7878[key]);
		return true;
	}

	// Token: 0x06000D50 RID: 3408 RVA: 0x0000EA15 File Offset: 0x0000CC15
	public void Add([GAttribute17(new byte[]
	{
		0,
		1,
		1
	})] KeyValuePair<TItem, TItem2> item)
	{
		if (this._iDictionary7878 != null)
		{
			((IList)this._iDictionary7878).Add(item);
			return;
		}
		IDictionary<TItem, TItem2> iDictionary = this._iDictionary7879;
		if (iDictionary == null)
		{
			return;
		}
		iDictionary.Add(item);
	}

	// Token: 0x06000D51 RID: 3409 RVA: 0x0000EA48 File Offset: 0x0000CC48
	public void Clear()
	{
		if (this._iDictionary7878 != null)
		{
			this._iDictionary7878.Clear();
			return;
		}
		this.GetIDictionary7879_10037().Clear();
	}

	// Token: 0x06000D52 RID: 3410 RVA: 0x0000EA69 File Offset: 0x0000CC69
	public bool Contains([GAttribute17(new byte[]
	{
		0,
		1,
		1
	})] KeyValuePair<TItem, TItem2> item)
	{
		if (this._iDictionary7878 != null)
		{
			return ((IList)this._iDictionary7878).Contains(item);
		}
		return this.GetIDictionary7879_10037().Contains(item);
	}

	// Token: 0x06000D53 RID: 3411 RVA: 0x0005F3E0 File Offset: 0x0005D5E0
	public void CopyTo([GAttribute17(new byte[]
	{
		1,
		0,
		1,
		1
	})] KeyValuePair<TItem, TItem2>[] array, int arrayIndex)
	{
		if (this._iDictionary7878 != null)
		{
			foreach (object obj in this._iDictionary7878)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				array[arrayIndex++] = new KeyValuePair<TItem, TItem2>((TItem)((object)dictionaryEntry.Key), (TItem2)((object)dictionaryEntry.Value));
			}
			return;
		}
		this.GetIDictionary7879_10037().CopyTo(array, arrayIndex);
	}

	// Token: 0x06000D54 RID: 3412 RVA: 0x0005F474 File Offset: 0x0005D674
	public bool Remove([GAttribute17(new byte[]
	{
		0,
		1,
		1
	})] KeyValuePair<TItem, TItem2> item)
	{
		if (this._iDictionary7878 == null)
		{
			return this.GetIDictionary7879_10037().Remove(item);
		}
		if (!this._iDictionary7878.Contains(item.Key))
		{
			return true;
		}
		if (object.Equals(this._iDictionary7878[item.Key], item.Value))
		{
			this._iDictionary7878.Remove(item.Key);
			return true;
		}
		return false;
	}

	// Token: 0x06000D55 RID: 3413 RVA: 0x0000EA96 File Offset: 0x0000CC96
	[return: GAttribute17(new byte[]
	{
		1,
		0,
		1,
		1
	})]
	public IEnumerator<KeyValuePair<TItem, TItem2>> GetEnumerator()
	{
		if (this._iDictionary7878 != null)
		{
			return this._iDictionary7878.Cast<DictionaryEntry>().Select(new Func<DictionaryEntry, KeyValuePair<TItem, TItem2>>(GClass204<TItem, TItem2>.GClass205._recoveredType18037875.Method10034)).GetEnumerator();
		}
		return this.GetIDictionary7879_10037().GetEnumerator();
	}

	// Token: 0x06000D56 RID: 3414 RVA: 0x0000EAD1 File Offset: 0x0000CCD1
	private IEnumerator Method10038()
	{
		return this.GetEnumerator();
	}

	// Token: 0x06000D57 RID: 3415 RVA: 0x0000EAD9 File Offset: 0x0000CCD9
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.Method10038();
	}

	// Token: 0x06000D58 RID: 3416 RVA: 0x0000EAE1 File Offset: 0x0000CCE1
	private void Method10039(object object_0, [GAttribute17(2)] object object_1)
	{
		if (this._iDictionary7878 != null)
		{
			this._iDictionary7878.Add(object_0, object_1);
			return;
		}
		this.GetIDictionary7879_10037().Add((TItem)((object)object_0), (TItem2)((object)object_1));
	}

	// Token: 0x06000D59 RID: 3417 RVA: 0x0000EB10 File Offset: 0x0000CD10
	void IDictionary.Add(object key, [GAttribute17(2)] object value)
	{
		this.Method10039(key, value);
	}

	// Token: 0x06000D5A RID: 3418 RVA: 0x0000EB1A File Offset: 0x0000CD1A
	private IDictionaryEnumerator Method10040()
	{
		if (this._iDictionary7878 != null)
		{
			return this._iDictionary7878.GetEnumerator();
		}
		return new GClass204<TItem, TItem2>.GStruct32<TItem, TItem2>(this.GetIDictionary7879_10037().GetEnumerator());
	}

	// Token: 0x06000D5B RID: 3419 RVA: 0x0000EB45 File Offset: 0x0000CD45
	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return this.Method10040();
	}

	// Token: 0x06000D5C RID: 3420 RVA: 0x0000EB4D File Offset: 0x0000CD4D
	private bool Method10041(object object_0)
	{
		if (this._iDictionary7879 != null)
		{
			return this._iDictionary7879.ContainsKey((TItem)((object)object_0));
		}
		return this._iDictionary7878.Contains(object_0);
	}

	// Token: 0x06000D5D RID: 3421 RVA: 0x0000EB75 File Offset: 0x0000CD75
	bool IDictionary.Contains(object key)
	{
		return this.Method10041(key);
	}

	// Token: 0x06000D5E RID: 3422 RVA: 0x0000EB7E File Offset: 0x0000CD7E
	private bool Method10042()
	{
		return this._iDictionary7879 == null && this._iDictionary7878.IsFixedSize;
	}

	// Token: 0x170000AD RID: 173
	// (get) Token: 0x06000D5F RID: 3423 RVA: 0x0000EB95 File Offset: 0x0000CD95
	bool IDictionary.IsFixedSize
	{
		get
		{
			return this.Method10042();
		}
	}

	// Token: 0x06000D60 RID: 3424 RVA: 0x0000EB9D File Offset: 0x0000CD9D
	private ICollection Method10043()
	{
		if (this._iDictionary7879 != null)
		{
			return this._iDictionary7879.Keys.ToList<TItem>();
		}
		return this._iDictionary7878.Keys;
	}

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x06000D61 RID: 3425 RVA: 0x0000EBC3 File Offset: 0x0000CDC3
	ICollection IDictionary.Keys
	{
		get
		{
			return this.Method10043();
		}
	}

	// Token: 0x06000D62 RID: 3426 RVA: 0x0000EBCB File Offset: 0x0000CDCB
	public void Remove(object key)
	{
		if (this._iDictionary7878 != null)
		{
			this._iDictionary7878.Remove(key);
			return;
		}
		this.GetIDictionary7879_10037().Remove((TItem)((object)key));
	}

	// Token: 0x06000D63 RID: 3427 RVA: 0x0000EBF4 File Offset: 0x0000CDF4
	private ICollection Method10044()
	{
		if (this._iDictionary7879 != null)
		{
			return this._iDictionary7879.Values.ToList<TItem2>();
		}
		return this._iDictionary7878.Values;
	}

	// Token: 0x170000AF RID: 175
	// (get) Token: 0x06000D64 RID: 3428 RVA: 0x0000EC1A File Offset: 0x0000CE1A
	ICollection IDictionary.Values
	{
		get
		{
			return this.Method10044();
		}
	}

	// Token: 0x06000D65 RID: 3429 RVA: 0x0000EC22 File Offset: 0x0000CE22
	private void Method10045(Array array_0, int int_0)
	{
		if (this._iDictionary7878 != null)
		{
			this._iDictionary7878.CopyTo(array_0, int_0);
			return;
		}
		this.GetIDictionary7879_10037().CopyTo((KeyValuePair<TItem, TItem2>[])array_0, int_0);
	}

	// Token: 0x06000D66 RID: 3430 RVA: 0x0000EC4C File Offset: 0x0000CE4C
	void ICollection.CopyTo(Array array, int index)
	{
		this.Method10045(array, index);
	}

	// Token: 0x06000D67 RID: 3431 RVA: 0x0000EC56 File Offset: 0x0000CE56
	private bool Method10046()
	{
		return this._iDictionary7878 != null && this._iDictionary7878.IsSynchronized;
	}

	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x06000D68 RID: 3432 RVA: 0x0000EC6D File Offset: 0x0000CE6D
	bool ICollection.IsSynchronized
	{
		get
		{
			return this.Method10046();
		}
	}

	// Token: 0x06000D69 RID: 3433 RVA: 0x0000EC75 File Offset: 0x0000CE75
	private object Method10047()
	{
		if (this._value7880 == null)
		{
			Interlocked.CompareExchange(ref this._value7880, new object(), null);
		}
		return this._value7880;
	}

	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x06000D6A RID: 3434 RVA: 0x0000EC97 File Offset: 0x0000CE97
	object ICollection.SyncRoot
	{
		get
		{
			return this.Method10047();
		}
	}

	// Token: 0x06000D6B RID: 3435 RVA: 0x0000EC9F File Offset: 0x0000CE9F
	public object Method10048()
	{
		if (this._iDictionary7878 != null)
		{
			return this._iDictionary7878;
		}
		return this.GetIDictionary7879_10037();
	}

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x06000D6C RID: 3436 RVA: 0x0000ECB6 File Offset: 0x0000CEB6
	object GInterface8.Value7881
	{
		get
		{
			return this.Method10048();
		}
	}

	// Token: 0x04000667 RID: 1639
	[GAttribute17(2)]
	private readonly IDictionary _iDictionary7878;

	// Token: 0x04000668 RID: 1640
	[GAttribute17(new byte[]
	{
		2,
		1,
		1
	})]
	private readonly IDictionary<TItem, TItem2> _iDictionary7879;

	// Token: 0x04000669 RID: 1641
	[GAttribute17(2)]
	private object _value7880;

	// Token: 0x02000197 RID: 407
	[Serializable]
	public sealed class GClass205
	{
		// Token: 0x06000D6D RID: 3437 RVA: 0x0000ECBE File Offset: 0x0000CEBE
		[GAttribute18(0)]
		internal KeyValuePair<TItem, TItem2> Method10034(DictionaryEntry dictionaryEntry_0)
		{
			return new KeyValuePair<TItem, TItem2>((TItem)((object)dictionaryEntry_0.Key), (TItem2)((object)dictionaryEntry_0.Value));
		}

		// Token: 0x0400066A RID: 1642
		[GAttribute17(0)]
		public static readonly GClass204<TItem, TItem2>.GClass205 _recoveredType18037875 = new GClass204<TItem, TItem2>.GClass205();

		// Token: 0x0400066B RID: 1643
		[GAttribute17(0)]
		public static Func<DictionaryEntry, KeyValuePair<TItem, TItem2>> _func7876;
	}

	// Token: 0x02000198 RID: 408
	[GAttribute17(0)]
	[GAttribute13]
	public struct GStruct32<[GAttribute17(2)] TItem, [GAttribute17(2)] TItem2> : IEnumerator, IDictionaryEnumerator
	{
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x0000ECE9 File Offset: 0x0000CEE9
		public DictionaryEntry Entry
		{
			get
			{
				return (DictionaryEntry)this.Current;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x0005F4F8 File Offset: 0x0005D6F8
		public object Key
		{
			get
			{
				return this.Entry.Key;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x0005F514 File Offset: 0x0005D714
		[GAttribute17(2)]
		public object Value
		{
			[GAttribute18(2)]
			get
			{
				return this.Entry.Value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x0005F530 File Offset: 0x0005D730
		public object Current
		{
			get
			{
				KeyValuePair<TItem, TItem2> keyValuePair = this._iEnumerator7877.Current;
				object key = keyValuePair.Key;
				keyValuePair = this._iEnumerator7877.Current;
				return new DictionaryEntry(key, keyValuePair.Value);
			}
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0000ECF6 File Offset: 0x0000CEF6
		public GStruct32([GAttribute17(new byte[]
		{
			1,
			0,
			1,
			1
		})] IEnumerator<KeyValuePair<TItem, TItem2>> ienumerator_0)
		{
			GClass228.Method12216(ienumerator_0, "e");
			this._iEnumerator7877 = ienumerator_0;
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0000ED0A File Offset: 0x0000CF0A
		public bool MoveNext()
		{
			return this._iEnumerator7877.MoveNext();
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0000ED17 File Offset: 0x0000CF17
		public void Reset()
		{
			this._iEnumerator7877.Reset();
		}

		// Token: 0x0400066C RID: 1644
		[GAttribute17(new byte[]
		{
			1,
			0,
			1,
			1
		})]
		private readonly IEnumerator<KeyValuePair<TItem, TItem2>> _iEnumerator7877;
	}
}
