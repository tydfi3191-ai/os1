using System;
using System.Collections.Generic;
using System.Globalization;

// Token: 0x020001CB RID: 459
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass238<TItem, TItem2>
{
	// Token: 0x06000E94 RID: 3732 RVA: 0x0000FA21 File Offset: 0x0000DC21
	public GClass238() : this(EqualityComparer<TItem>.Default, EqualityComparer<TItem2>.Default)
	{
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x0000FA33 File Offset: 0x0000DC33
	public GClass238(IEqualityComparer<TItem> iequalityComparer_0, IEqualityComparer<TItem2> iequalityComparer_1) : this(iequalityComparer_0, iequalityComparer_1, "Duplicate item already exists for '{0}'.", "Duplicate item already exists for '{0}'.")
	{
	}

	// Token: 0x06000E96 RID: 3734 RVA: 0x0000FA47 File Offset: 0x0000DC47
	public GClass238(IEqualityComparer<TItem> iequalityComparer_0, IEqualityComparer<TItem2> iequalityComparer_1, string string_0, string string_1)
	{
		this._iDictionary10428 = new Dictionary<TItem, TItem2>(iequalityComparer_0);
		this._iDictionary10429 = new Dictionary<TItem2, TItem>(iequalityComparer_1);
		this._text10430 = string_0;
		this._text10431 = string_1;
	}

	// Token: 0x06000E97 RID: 3735 RVA: 0x00060C0C File Offset: 0x0005EE0C
	public void Method13499(TItem gparam_0, TItem2 gparam_1)
	{
		TItem2 titem;
		if (this._iDictionary10428.TryGetValue(gparam_0, out titem))
		{
			object obj = gparam_1;
			if (!titem.Equals(obj))
			{
				throw new ArgumentException(this._text10430.Method6825(CultureInfo.InvariantCulture, gparam_0));
			}
		}
		TItem titem2;
		if (this._iDictionary10429.TryGetValue(gparam_1, out titem2))
		{
			object obj2 = gparam_0;
			if (!titem2.Equals(obj2))
			{
				throw new ArgumentException(this._text10431.Method6825(CultureInfo.InvariantCulture, gparam_1));
			}
		}
		this._iDictionary10428.Add(gparam_0, gparam_1);
		this._iDictionary10429.Add(gparam_1, gparam_0);
	}

	// Token: 0x06000E98 RID: 3736 RVA: 0x0000FA76 File Offset: 0x0000DC76
	public bool Method13500(TItem gparam_0, [GAttribute17(2)] [GAttribute16(true)] out TItem2 gparam_1)
	{
		return this._iDictionary10428.TryGetValue(gparam_0, out gparam_1);
	}

	// Token: 0x06000E99 RID: 3737 RVA: 0x0000FA85 File Offset: 0x0000DC85
	public bool Method13501(TItem2 gparam_0, [GAttribute16(true)] [GAttribute17(2)] out TItem gparam_1)
	{
		return this._iDictionary10429.TryGetValue(gparam_0, out gparam_1);
	}

	// Token: 0x0400071D RID: 1821
	private readonly IDictionary<TItem, TItem2> _iDictionary10428;

	// Token: 0x0400071E RID: 1822
	private readonly IDictionary<TItem2, TItem> _iDictionary10429;

	// Token: 0x0400071F RID: 1823
	private readonly string _text10430;

	// Token: 0x04000720 RID: 1824
	private readonly string _text10431;
}
