using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x020000EA RID: 234
[GAttribute17(0)]
[GAttribute18(1)]
[ComVisible(false)]
public abstract class GClass496 : GClass495, IList, IEnumerable, IList<GClass495>, ICollection<GClass495>, IEnumerable<GClass495>, ITypedList, IBindingList, ICollection, INotifyCollectionChanged
{
	// Token: 0x1700005C RID: 92
	// (get) Token: 0x06000762 RID: 1890
	protected abstract IList<GClass495> ChildrenTokens { get; }

	// Token: 0x1700005D RID: 93
	// (get) Token: 0x06000763 RID: 1891 RVA: 0x0000AAEC File Offset: 0x00008CEC
	public override bool HasValues
	{
		get
		{
			return this.ChildrenTokens.Count > 0;
		}
	}

	// Token: 0x1700005E RID: 94
	// (get) Token: 0x06000764 RID: 1892 RVA: 0x0004DDFC File Offset: 0x0004BFFC
	[GAttribute17(2)]
	public override GClass495 First
	{
		[GAttribute18(2)]
		get
		{
			IList<GClass495> childrenTokens = this.ChildrenTokens;
			if (childrenTokens.Count <= 0)
			{
				return null;
			}
			return childrenTokens[0];
		}
	}

	// Token: 0x1700005F RID: 95
	// (get) Token: 0x06000765 RID: 1893 RVA: 0x0004DE24 File Offset: 0x0004C024
	[GAttribute17(2)]
	public override GClass495 Last
	{
		[GAttribute18(2)]
		get
		{
			IList<GClass495> childrenTokens = this.ChildrenTokens;
			int count = childrenTokens.Count;
			if (count <= 0)
			{
				return null;
			}
			return childrenTokens[count - 1];
		}
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x0000A8DF File Offset: 0x00008ADF
	private object Method7229(int int_0)
	{
		return this.Method14287(int_0);
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x0000AAFC File Offset: 0x00008CFC
	private void Method7230(int int_0, object object_0)
	{
		this.Method14288(int_0, this.Method7286(object_0));
	}

	// Token: 0x17000060 RID: 96
	object IList.this[int index]
	{
		get
		{
			return this.Method7229(index);
		}
		set
		{
			this.Method7230(index, value);
		}
	}

	// Token: 0x17000061 RID: 97
	// (get) Token: 0x0600076A RID: 1898 RVA: 0x0000AB1F File Offset: 0x00008D1F
	public int Count
	{
		get
		{
			return this.ChildrenTokens.Count;
		}
	}

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x0600076B RID: 1899 RVA: 0x0000798A File Offset: 0x00005B8A
	[GAttribute17(2)]
	private PropertyDescriptor PropertyDescriptor5700
	{
		[GAttribute18(2)]
		get
		{
			return null;
		}
	}

	// Token: 0x14000001 RID: 1
	// (add) Token: 0x0600076C RID: 1900 RVA: 0x0000AB2C File Offset: 0x00008D2C
	// (remove) Token: 0x0600076D RID: 1901 RVA: 0x0000AB45 File Offset: 0x00008D45
	public event ListChangedEventHandler ListChanged
	{
		add
		{
			this.listChangedEventHandler2 = (ListChangedEventHandler)Delegate.Combine(this.listChangedEventHandler2, value);
		}
		remove
		{
			this.listChangedEventHandler2 = (ListChangedEventHandler)Delegate.Remove(this.listChangedEventHandler2, value);
		}
	}

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x0600076E RID: 1902 RVA: 0x0000AB5E File Offset: 0x00008D5E
	// (remove) Token: 0x0600076F RID: 1903 RVA: 0x0000AB77 File Offset: 0x00008D77
	[GAttribute17(2)]
	public event NotifyCollectionChangedEventHandler CollectionChanged
	{
		[GAttribute18(2)]
		add
		{
			this.notifyCollectionChangedEventHandler2 = (NotifyCollectionChangedEventHandler)Delegate.Combine(this.notifyCollectionChangedEventHandler2, value);
		}
		[GAttribute18(2)]
		remove
		{
			this.notifyCollectionChangedEventHandler2 = (NotifyCollectionChangedEventHandler)Delegate.Remove(this.notifyCollectionChangedEventHandler2, value);
		}
	}

	// Token: 0x06000770 RID: 1904 RVA: 0x0000AB90 File Offset: 0x00008D90
	internal GClass496()
	{
	}

	// Token: 0x06000771 RID: 1905 RVA: 0x0004DE50 File Offset: 0x0004C050
	internal GClass496(GClass496 gclass496_0, [GAttribute17(2)] GClass150 gclass150_0) : this()
	{
		GClass228.Method12216(gclass496_0, "other");
		bool bool_;
		if (bool_ = (gclass150_0 == null || gclass150_0.GetFlag3606_4588()))
		{
			base.Method14353(this, gclass496_0);
		}
		int num = 0;
		foreach (GClass495 object_ in ((IEnumerable<GClass495>)gclass496_0))
		{
			this.Method7260(num, object_, false, bool_);
			num++;
		}
	}

	// Token: 0x06000772 RID: 1906 RVA: 0x0000AB98 File Offset: 0x00008D98
	public void SetAddingNewEventHandler5696_7231(AddingNewEventHandler addingNewEventHandler_0)
	{
		this.addingNewEventHandler2 = (AddingNewEventHandler)Delegate.Combine(this.addingNewEventHandler2, addingNewEventHandler_0);
	}

	// Token: 0x06000773 RID: 1907 RVA: 0x0000ABB1 File Offset: 0x00008DB1
	public void SetAddingNewEventHandler5696_7232(AddingNewEventHandler addingNewEventHandler_0)
	{
		this.addingNewEventHandler2 = (AddingNewEventHandler)Delegate.Remove(this.addingNewEventHandler2, addingNewEventHandler_0);
	}

	// Token: 0x06000774 RID: 1908 RVA: 0x0000ABCA File Offset: 0x00008DCA
	internal void Method7233()
	{
		if (this.flag3)
		{
			throw new InvalidOperationException("Cannot change {0} during a collection change event.".Method6825(CultureInfo.InvariantCulture, base.GetType()));
		}
	}

	// Token: 0x06000775 RID: 1909 RVA: 0x0000ABEF File Offset: 0x00008DEF
	internal virtual IList<GClass495> Method7234()
	{
		return new List<GClass495>();
	}

	// Token: 0x06000776 RID: 1910 RVA: 0x0000ABF6 File Offset: 0x00008DF6
	protected virtual void Method7235(AddingNewEventArgs addingNewEventArgs_0)
	{
		AddingNewEventHandler addingNewEventHandler = this.addingNewEventHandler2;
		if (addingNewEventHandler == null)
		{
			return;
		}
		addingNewEventHandler(this, addingNewEventArgs_0);
	}

	// Token: 0x06000777 RID: 1911 RVA: 0x0004DECC File Offset: 0x0004C0CC
	protected virtual void Method7236(ListChangedEventArgs listChangedEventArgs_0)
	{
		ListChangedEventHandler listChangedEventHandler = this.listChangedEventHandler2;
		if (listChangedEventHandler != null)
		{
			this.flag3 = true;
			try
			{
				listChangedEventHandler(this, listChangedEventArgs_0);
			}
			finally
			{
				this.flag3 = false;
			}
		}
	}

	// Token: 0x06000778 RID: 1912 RVA: 0x0004DF0C File Offset: 0x0004C10C
	protected virtual void Method7237(NotifyCollectionChangedEventArgs notifyCollectionChangedEventArgs_0)
	{
		NotifyCollectionChangedEventHandler notifyCollectionChangedEventHandler = this.notifyCollectionChangedEventHandler2;
		if (notifyCollectionChangedEventHandler != null)
		{
			this.flag3 = true;
			try
			{
				notifyCollectionChangedEventHandler(this, notifyCollectionChangedEventArgs_0);
			}
			finally
			{
				this.flag3 = false;
			}
		}
	}

	// Token: 0x06000779 RID: 1913 RVA: 0x0004DF4C File Offset: 0x0004C14C
	internal bool Method7238(GClass496 gclass496_0)
	{
		if (gclass496_0 == this)
		{
			return true;
		}
		IList<GClass495> childrenTokens = this.ChildrenTokens;
		IList<GClass495> childrenTokens2 = gclass496_0.ChildrenTokens;
		if (childrenTokens.Count != childrenTokens2.Count)
		{
			return false;
		}
		for (int i = 0; i < childrenTokens.Count; i++)
		{
			if (!childrenTokens[i].Method14356(childrenTokens2[i]))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600077A RID: 1914 RVA: 0x0000AC0A File Offset: 0x00008E0A
	[return: GAttribute17(new byte[]
	{
		0,
		1
	})]
	public override GStruct34<GClass495> Children()
	{
		return new GStruct34<GClass495>(this.ChildrenTokens);
	}

	// Token: 0x0600077B RID: 1915 RVA: 0x0000AC17 File Offset: 0x00008E17
	[GAttribute18(2)]
	[return: GAttribute17(new byte[]
	{
		1,
		2
	})]
	public override IEnumerable<T> Values<T>()
	{
		return this.ChildrenTokens.Method5762<GClass495, T>();
	}

	// Token: 0x0600077C RID: 1916 RVA: 0x0000AC24 File Offset: 0x00008E24
	public IEnumerable<GClass495> Method7239()
	{
		return this.Method7241(false);
	}

	// Token: 0x0600077D RID: 1917 RVA: 0x0000AC2D File Offset: 0x00008E2D
	public IEnumerable<GClass495> Method7240()
	{
		return this.Method7241(true);
	}

	// Token: 0x0600077E RID: 1918 RVA: 0x0000AC36 File Offset: 0x00008E36
	internal IEnumerable<GClass495> Method7241(bool bool_0)
	{
		return new GClass496.GClass97(-2)
		{
			jContainer3 = this,
			flag2 = bool_0
		};
	}

	// Token: 0x0600077F RID: 1919 RVA: 0x0000AC4D File Offset: 0x00008E4D
	[GAttribute18(2)]
	internal bool Method7242([GAttribute16(true)] object object_0)
	{
		return object_0 is IEnumerable && !(object_0 is string) && !(object_0 is GClass495) && !(object_0 is byte[]);
	}

	// Token: 0x06000780 RID: 1920 RVA: 0x0004DFA8 File Offset: 0x0004C1A8
	internal GClass495 Method7243([GAttribute17(2)] GClass495 gclass495_0, bool bool_0, bool bool_1)
	{
		if (gclass495_0 == null)
		{
			return GClass501.CreateNull();
		}
		if (bool_0)
		{
			return gclass495_0;
		}
		if (gclass495_0.Parent != null || gclass495_0 == this || (gclass495_0.HasValues && base.Root == gclass495_0))
		{
			GClass150 gclass150_ = bool_1 ? null : GClass150._recoveredType08253605;
			gclass495_0 = gclass495_0.Method14299(gclass150_);
		}
		return gclass495_0;
	}

	// Token: 0x06000781 RID: 1921
	[GAttribute18(2)]
	internal abstract int Method14291(GClass495 gclass495_0);

	// Token: 0x06000782 RID: 1922 RVA: 0x0004DFF8 File Offset: 0x0004C1F8
	[GAttribute18(2)]
	internal virtual bool Method14292(int int_0, GClass495 gclass495_0, bool bool_0, bool bool_1)
	{
		IList<GClass495> childrenTokens = this.ChildrenTokens;
		if (int_0 > childrenTokens.Count)
		{
			throw new ArgumentOutOfRangeException("#=zEcSd6Vg=", "Index must be within the bounds of the List.");
		}
		this.Method7233();
		gclass495_0 = this.Method7243(gclass495_0, bool_0, bool_1);
		GClass495 gclass = (int_0 == 0) ? null : childrenTokens[int_0 - 1];
		GClass495 gclass2 = (int_0 == childrenTokens.Count) ? null : childrenTokens[int_0];
		this.Method14256(gclass495_0, null);
		gclass495_0.Parent = this;
		gclass495_0.Previous = gclass;
		if (gclass != null)
		{
			gclass.Next = gclass495_0;
		}
		gclass495_0.Next = gclass2;
		if (gclass2 != null)
		{
			gclass2.Previous = gclass495_0;
		}
		childrenTokens.Insert(int_0, gclass495_0);
		if (this.listChangedEventHandler2 != null)
		{
			this.Method7236(new ListChangedEventArgs(ListChangedType.ItemAdded, int_0));
		}
		if (this.notifyCollectionChangedEventHandler2 != null)
		{
			this.Method7237(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, gclass495_0, int_0));
		}
		return true;
	}

	// Token: 0x06000783 RID: 1923 RVA: 0x0004E0C0 File Offset: 0x0004C2C0
	internal virtual void Method14290(int int_0)
	{
		IList<GClass495> childrenTokens = this.ChildrenTokens;
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zEcSd6Vg=", "Index is less than 0.");
		}
		if (int_0 >= childrenTokens.Count)
		{
			throw new ArgumentOutOfRangeException("#=zEcSd6Vg=", "Index is equal to or greater than Count.");
		}
		this.Method7233();
		GClass495 gclass = childrenTokens[int_0];
		GClass495 gclass2 = (int_0 == 0) ? null : childrenTokens[int_0 - 1];
		GClass495 gclass3 = (int_0 == childrenTokens.Count - 1) ? null : childrenTokens[int_0 + 1];
		if (gclass2 != null)
		{
			gclass2.Next = gclass3;
		}
		if (gclass3 != null)
		{
			gclass3.Previous = gclass2;
		}
		gclass.Parent = null;
		gclass.Previous = null;
		gclass.Next = null;
		childrenTokens.RemoveAt(int_0);
		if (this.listChangedEventHandler2 != null)
		{
			this.Method7236(new ListChangedEventArgs(ListChangedType.ItemDeleted, int_0));
		}
		if (this.notifyCollectionChangedEventHandler2 != null)
		{
			this.Method7237(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, gclass, int_0));
		}
	}

	// Token: 0x06000784 RID: 1924 RVA: 0x0004E194 File Offset: 0x0004C394
	[GAttribute18(2)]
	internal virtual bool Method14289(GClass495 gclass495_0)
	{
		if (gclass495_0 != null)
		{
			int num = this.Method14291(gclass495_0);
			if (num >= 0)
			{
				this.Method14290(num);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000785 RID: 1925 RVA: 0x0000AC75 File Offset: 0x00008E75
	internal virtual GClass495 Method14287(int int_0)
	{
		return this.ChildrenTokens[int_0];
	}

	// Token: 0x06000786 RID: 1926 RVA: 0x0004E1BC File Offset: 0x0004C3BC
	[GAttribute18(2)]
	internal virtual void Method14288(int int_0, GClass495 gclass495_0)
	{
		IList<GClass495> childrenTokens = this.ChildrenTokens;
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zEcSd6Vg=", "Index is less than 0.");
		}
		if (int_0 >= childrenTokens.Count)
		{
			throw new ArgumentOutOfRangeException("#=zEcSd6Vg=", "Index is equal to or greater than Count.");
		}
		GClass495 gclass = childrenTokens[int_0];
		if (!GClass496.Method7254(gclass, gclass495_0))
		{
			this.Method7233();
			gclass495_0 = this.Method7243(gclass495_0, false, true);
			this.Method14256(gclass495_0, gclass);
			GClass495 gclass2 = (int_0 == 0) ? null : childrenTokens[int_0 - 1];
			GClass495 gclass3 = (int_0 == childrenTokens.Count - 1) ? null : childrenTokens[int_0 + 1];
			gclass495_0.Parent = this;
			gclass495_0.Previous = gclass2;
			if (gclass2 != null)
			{
				gclass2.Next = gclass495_0;
			}
			gclass495_0.Next = gclass3;
			if (gclass3 != null)
			{
				gclass3.Previous = gclass495_0;
			}
			childrenTokens[int_0] = gclass495_0;
			gclass.Parent = null;
			gclass.Previous = null;
			gclass.Next = null;
			if (this.listChangedEventHandler2 != null)
			{
				this.Method7236(new ListChangedEventArgs(ListChangedType.ItemChanged, int_0));
			}
			if (this.notifyCollectionChangedEventHandler2 != null)
			{
				this.Method7237(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, gclass495_0, gclass, int_0));
			}
		}
	}

	// Token: 0x06000787 RID: 1927 RVA: 0x0004E2C4 File Offset: 0x0004C4C4
	internal virtual void Method14295()
	{
		this.Method7233();
		IList<GClass495> childrenTokens = this.ChildrenTokens;
		foreach (GClass495 gclass in childrenTokens)
		{
			gclass.Parent = null;
			gclass.Previous = null;
			gclass.Next = null;
		}
		childrenTokens.Clear();
		if (this.listChangedEventHandler2 != null)
		{
			this.Method7236(new ListChangedEventArgs(ListChangedType.Reset, -1));
		}
		if (this.notifyCollectionChangedEventHandler2 != null)
		{
			this.Method7237(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
		}
	}

	// Token: 0x06000788 RID: 1928 RVA: 0x0004E358 File Offset: 0x0004C558
	internal virtual void Method7251(GClass495 gclass495_0, GClass495 gclass495_1)
	{
		if (gclass495_0 != null && gclass495_0.Parent == this)
		{
			int int_ = this.Method14291(gclass495_0);
			this.Method14288(int_, gclass495_1);
		}
	}

	// Token: 0x06000789 RID: 1929 RVA: 0x0000AC83 File Offset: 0x00008E83
	[GAttribute18(2)]
	internal virtual bool Method14293(GClass495 gclass495_0)
	{
		return this.Method14291(gclass495_0) != -1;
	}

	// Token: 0x0600078A RID: 1930 RVA: 0x0004E384 File Offset: 0x0004C584
	internal virtual void Method7253(Array array_0, int int_0)
	{
		if (array_0 == null)
		{
			throw new ArgumentNullException("#=zf5dqUaI=");
		}
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException("#=z23ac_4Y=", "arrayIndex is less than 0.");
		}
		if (int_0 >= array_0.Length && int_0 != 0)
		{
			throw new ArgumentException("arrayIndex is equal to or greater than the length of array.");
		}
		if (this.Count > array_0.Length - int_0)
		{
			throw new ArgumentException("The number of elements in the source JObject is greater than the available space from arrayIndex to the end of the destination array.");
		}
		int num = 0;
		foreach (GClass495 value in this.ChildrenTokens)
		{
			array_0.SetValue(value, int_0 + num);
			num++;
		}
	}

	// Token: 0x0600078B RID: 1931 RVA: 0x0004E430 File Offset: 0x0004C630
	internal static bool Method7254(GClass495 gclass495_0, [GAttribute17(2)] GClass495 gclass495_1)
	{
		GClass501 gclass = gclass495_0 as GClass501;
		if (gclass == null)
		{
			return false;
		}
		if (gclass495_1 == null)
		{
			return gclass.Type == GEnum49.Null;
		}
		return gclass.Equals(gclass495_1);
	}

	// Token: 0x0600078C RID: 1932 RVA: 0x0000AC92 File Offset: 0x00008E92
	internal virtual void Method14256(GClass495 gclass495_0, [GAttribute17(2)] GClass495 gclass495_1)
	{
		GClass228.Method12216(gclass495_0, "o");
		if (gclass495_0.Type == GEnum49.Property)
		{
			throw new ArgumentException("Can not add {0} to {1}.".Method6825(CultureInfo.InvariantCulture, gclass495_0.GetType(), base.GetType()));
		}
	}

	// Token: 0x0600078D RID: 1933 RVA: 0x0000ACC9 File Offset: 0x00008EC9
	[GAttribute18(2)]
	public virtual void Method7256(object object_0)
	{
		this.Method7260(this.ChildrenTokens.Count, object_0, false, true);
	}

	// Token: 0x0600078E RID: 1934 RVA: 0x0000ACE0 File Offset: 0x00008EE0
	[GAttribute18(2)]
	internal bool Method7257(object object_0)
	{
		return this.Method7260(this.ChildrenTokens.Count, object_0, false, true);
	}

	// Token: 0x0600078F RID: 1935 RVA: 0x0000ACF6 File Offset: 0x00008EF6
	internal void Method7258(GClass495 gclass495_0)
	{
		this.Method7260(this.ChildrenTokens.Count, gclass495_0, true, true);
	}

	// Token: 0x06000790 RID: 1936 RVA: 0x0000AD0D File Offset: 0x00008F0D
	[GAttribute18(2)]
	public void Method7259(object object_0)
	{
		this.Method7260(0, object_0, false, true);
	}

	// Token: 0x06000791 RID: 1937 RVA: 0x0004E460 File Offset: 0x0004C660
	[GAttribute18(2)]
	internal bool Method7260(int int_0, object object_0, bool bool_0, bool bool_1)
	{
		if (this.Method7242(object_0))
		{
			IEnumerable enumerable = (IEnumerable)object_0;
			int num = int_0;
			foreach (object object_ in enumerable)
			{
				this.Method7260(num, object_, bool_0, bool_1);
				num++;
			}
			return true;
		}
		GClass495 gclass495_ = GClass496.Method7261(object_0);
		return this.Method14292(int_0, gclass495_, bool_0, bool_1);
	}

	// Token: 0x06000792 RID: 1938 RVA: 0x0004E4E0 File Offset: 0x0004C6E0
	internal static GClass495 Method7261([GAttribute17(2)] object object_0)
	{
		GClass495 gclass = object_0 as GClass495;
		if (gclass != null)
		{
			return gclass;
		}
		return new GClass501(object_0);
	}

	// Token: 0x06000793 RID: 1939 RVA: 0x0000AD1A File Offset: 0x00008F1A
	public GClass92 Method7262()
	{
		return new GClass95(this);
	}

	// Token: 0x06000794 RID: 1940 RVA: 0x0000AD22 File Offset: 0x00008F22
	public void Method7263(object object_0)
	{
		this.Method14295();
		this.Method7256(object_0);
	}

	// Token: 0x06000795 RID: 1941 RVA: 0x0000A9B5 File Offset: 0x00008BB5
	public void Method7264()
	{
		this.Method14295();
	}

	// Token: 0x06000796 RID: 1942
	internal abstract void Method14294(object object_0, [GAttribute17(2)] GClass237 gclass237_0);

	// Token: 0x06000797 RID: 1943 RVA: 0x0000AD31 File Offset: 0x00008F31
	[GAttribute18(2)]
	public void Method7266(object object_0)
	{
		if (object_0 != null)
		{
			this.Method7268(object_0);
			this.Method14294(object_0, null);
		}
	}

	// Token: 0x06000798 RID: 1944 RVA: 0x0000AD45 File Offset: 0x00008F45
	[GAttribute18(2)]
	public void Method7266(object object_0, GClass237 gclass237_0)
	{
		if (object_0 != null)
		{
			this.Method7268(object_0);
			this.Method14294(object_0, gclass237_0);
		}
	}

	// Token: 0x06000799 RID: 1945 RVA: 0x0004E500 File Offset: 0x0004C700
	private void Method7268(object object_0)
	{
		if (!object_0.GetType().IsSubclassOf(typeof(GClass495)) && !this.Method7242(object_0))
		{
			throw new ArgumentException("Could not determine JSON object type for type {0}.".Method6825(CultureInfo.InvariantCulture, object_0.GetType()), "#=zdS_Q3f4=");
		}
	}

	// Token: 0x0600079A RID: 1946 RVA: 0x0004E550 File Offset: 0x0004C750
	internal void Method7269(GClass86 gclass86_0, [GAttribute17(2)] GClass168 gclass168_0)
	{
		int depth = gclass86_0.GetDepth();
		if (!gclass86_0.Read())
		{
			throw GException2.Method12886(gclass86_0, "Error reading {0} from JsonReader.".Method6825(CultureInfo.InvariantCulture, base.GetType().Name));
		}
		this.Method7270(gclass86_0, gclass168_0);
		if (gclass86_0.GetDepth() > depth)
		{
			throw GException2.Method12886(gclass86_0, "Unexpected end of content while loading {0}.".Method6825(CultureInfo.InvariantCulture, base.GetType().Name));
		}
	}

	// Token: 0x0600079B RID: 1947 RVA: 0x0004E5C0 File Offset: 0x0004C7C0
	internal void Method7270(GClass86 gclass86_0, [GAttribute17(2)] GClass168 gclass168_0)
	{
		GClass228.Method12216(gclass86_0, "r");
		GInterface5 ginterface5_ = gclass86_0 as GInterface5;
		GClass496 gclass = this;
		for (;;)
		{
			GClass500 gclass2 = gclass as GClass500;
			if (gclass2 != null && gclass2.Value != null)
			{
				if (gclass == this)
				{
					return;
				}
				gclass = gclass.Parent;
			}
			switch (gclass86_0.GetTokenType())
			{
			case GEnum108.None:
				goto IL_1BF;
			case GEnum108.StartObject:
			{
				GClass499 gclass3 = new GClass499();
				gclass3.Method14343(ginterface5_, gclass168_0);
				gclass.Method7256(gclass3);
				gclass = gclass3;
				goto IL_1BF;
			}
			case GEnum108.StartArray:
			{
				GClass497 gclass4 = new GClass497();
				gclass4.Method14343(ginterface5_, gclass168_0);
				gclass.Method7256(gclass4);
				gclass = gclass4;
				goto IL_1BF;
			}
			case GEnum108.StartConstructor:
			{
				GClass498 gclass5 = new GClass498(gclass86_0.GetValue().ToString());
				gclass5.Method14343(ginterface5_, gclass168_0);
				gclass.Method7256(gclass5);
				gclass = gclass5;
				goto IL_1BF;
			}
			case GEnum108.PropertyName:
			{
				GClass500 gclass6 = GClass496.Method7271(gclass86_0, gclass168_0, ginterface5_, gclass);
				if (gclass6 != null)
				{
					gclass = gclass6;
					goto IL_1BF;
				}
				gclass86_0.Skip();
				goto IL_1BF;
			}
			case GEnum108.Comment:
				if (gclass168_0 != null && gclass168_0.GetRecoveredType15785743_7441() == (GEnum42)1)
				{
					GClass501 gclass7 = GClass501.CreateComment(gclass86_0.GetValue().ToString());
					gclass7.Method14343(ginterface5_, gclass168_0);
					gclass.Method7256(gclass7);
					goto IL_1BF;
				}
				goto IL_1BF;
			case GEnum108.Integer:
			case GEnum108.Float:
			case GEnum108.String:
			case GEnum108.Boolean:
			case GEnum108.Date:
			case GEnum108.Bytes:
			{
				GClass501 gclass8 = new GClass501(gclass86_0.GetValue());
				gclass8.Method14343(ginterface5_, gclass168_0);
				gclass.Method7256(gclass8);
				goto IL_1BF;
			}
			case GEnum108.Null:
			{
				GClass501 gclass9 = GClass501.CreateNull();
				gclass9.Method14343(ginterface5_, gclass168_0);
				gclass.Method7256(gclass9);
				goto IL_1BF;
			}
			case GEnum108.Undefined:
			{
				GClass501 gclass10 = GClass501.CreateUndefined();
				gclass10.Method14343(ginterface5_, gclass168_0);
				gclass.Method7256(gclass10);
				goto IL_1BF;
			}
			case GEnum108.EndObject:
				if (gclass == this)
				{
					return;
				}
				gclass = gclass.Parent;
				goto IL_1BF;
			case GEnum108.EndArray:
				if (gclass == this)
				{
					return;
				}
				gclass = gclass.Parent;
				goto IL_1BF;
			case GEnum108.EndConstructor:
				if (gclass == this)
				{
					return;
				}
				gclass = gclass.Parent;
				goto IL_1BF;
			}
			break;
			IL_1BF:
			if (!gclass86_0.Read())
			{
				goto Block_8;
			}
		}
		goto IL_1F3;
		Block_8:
		return;
		IL_1F3:
		throw new InvalidOperationException("The JsonReader should not be on a token of type {0}.".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
	}

	// Token: 0x0600079C RID: 1948 RVA: 0x0004E7E4 File Offset: 0x0004C9E4
	[GAttribute18(2)]
	private static GClass500 Method7271([GAttribute17(1)] GClass86 gclass86_0, GClass168 gclass168_0, GInterface5 ginterface5_0, [GAttribute17(1)] GClass496 gclass496_0)
	{
		GEnum48 genum = (gclass168_0 != null) ? gclass168_0.GetRecoveredType19705745_7445() : ((GEnum48)0);
		GClass499 gclass = (GClass499)gclass496_0;
		string text = gclass86_0.GetValue().ToString();
		GClass500 gclass2 = gclass.Property(text, StringComparison.Ordinal);
		if (gclass2 != null)
		{
			if (genum == (GEnum48)1)
			{
				return null;
			}
			if (genum == (GEnum48)2)
			{
				throw GException2.Method12886(gclass86_0, "Property with the name '{0}' already exists in the current JSON object.".Method6825(CultureInfo.InvariantCulture, text));
			}
		}
		GClass500 gclass3 = new GClass500(text);
		gclass3.Method14343(ginterface5_0, gclass168_0);
		if (gclass2 == null)
		{
			gclass496_0.Method7256(gclass3);
		}
		else
		{
			gclass2.Replace(gclass3);
		}
		return gclass3;
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x0004E864 File Offset: 0x0004CA64
	internal int Method7272()
	{
		int num = 0;
		foreach (GClass495 gclass in this.ChildrenTokens)
		{
			num ^= gclass.Method14364();
		}
		return num;
	}

	// Token: 0x0600079E RID: 1950 RVA: 0x0000AD59 File Offset: 0x00008F59
	private string GetEmpty_7273(PropertyDescriptor[] propertyDescriptor_0)
	{
		return string.Empty;
	}

	// Token: 0x0600079F RID: 1951 RVA: 0x0000AD60 File Offset: 0x00008F60
	string ITypedList.GetListName(PropertyDescriptor[] listAccessors)
	{
		return this.GetEmpty_7273(listAccessors);
	}

	// Token: 0x060007A0 RID: 1952 RVA: 0x0000AD69 File Offset: 0x00008F69
	private PropertyDescriptorCollection Method7274(PropertyDescriptor[] propertyDescriptor_0)
	{
		ICustomTypeDescriptor customTypeDescriptor = this.First as ICustomTypeDescriptor;
		PropertyDescriptorCollection result;
		if (customTypeDescriptor != null)
		{
			if ((result = customTypeDescriptor.GetProperties()) != null)
			{
				return result;
			}
		}
		result = new PropertyDescriptorCollection(GClass131.GetItemArray2540_3182<PropertyDescriptor>());
		return result;
	}

	// Token: 0x060007A1 RID: 1953 RVA: 0x0000AD90 File Offset: 0x00008F90
	PropertyDescriptorCollection ITypedList.GetItemProperties(PropertyDescriptor[] listAccessors)
	{
		return this.Method7274(listAccessors);
	}

	// Token: 0x060007A2 RID: 1954 RVA: 0x0000A98D File Offset: 0x00008B8D
	private int Method7275(GClass495 gclass495_0)
	{
		return this.Method14291(gclass495_0);
	}

	// Token: 0x060007A3 RID: 1955 RVA: 0x0000AD99 File Offset: 0x00008F99
	int IList<GClass495>.IndexOf(GClass495 item)
	{
		return this.Method7275(item);
	}

	// Token: 0x060007A4 RID: 1956 RVA: 0x0000A996 File Offset: 0x00008B96
	private void Method7276(int int_0, GClass495 gclass495_0)
	{
		this.Method14292(int_0, gclass495_0, false, true);
	}

	// Token: 0x060007A5 RID: 1957 RVA: 0x0000ADA2 File Offset: 0x00008FA2
	void IList<GClass495>.Insert(int index, GClass495 item)
	{
		this.Method7276(index, item);
	}

	// Token: 0x060007A6 RID: 1958 RVA: 0x0000A9A3 File Offset: 0x00008BA3
	private void Method7277(int int_0)
	{
		this.Method14290(int_0);
	}

	// Token: 0x060007A7 RID: 1959 RVA: 0x0000ADAC File Offset: 0x00008FAC
	void IList<GClass495>.RemoveAt(int index)
	{
		this.Method7277(index);
	}

	// Token: 0x060007A8 RID: 1960 RVA: 0x0000A8DF File Offset: 0x00008ADF
	private GClass495 Method7278(int int_0)
	{
		return this.Method14287(int_0);
	}

	// Token: 0x17000063 RID: 99
	GClass495 IList<GClass495>.this[int index]
	{
		get
		{
			return this.Method7278(index);
		}
		set
		{
			this.Method7279(index, value);
		}
	}

	// Token: 0x060007AB RID: 1963 RVA: 0x0000A8E8 File Offset: 0x00008AE8
	private void Method7279(int int_0, GClass495 gclass495_0)
	{
		this.Method14288(int_0, gclass495_0);
	}

	// Token: 0x060007AC RID: 1964 RVA: 0x0000A9AC File Offset: 0x00008BAC
	private void Method7280(GClass495 gclass495_0)
	{
		this.Method7256(gclass495_0);
	}

	// Token: 0x060007AD RID: 1965 RVA: 0x0000ADC8 File Offset: 0x00008FC8
	void ICollection<GClass495>.Add(GClass495 item)
	{
		this.Method7280(item);
	}

	// Token: 0x060007AE RID: 1966 RVA: 0x0000A9B5 File Offset: 0x00008BB5
	private void Method7281()
	{
		this.Method14295();
	}

	// Token: 0x060007AF RID: 1967 RVA: 0x0000ADD1 File Offset: 0x00008FD1
	void ICollection<GClass495>.Clear()
	{
		this.Method7281();
	}

	// Token: 0x060007B0 RID: 1968 RVA: 0x0000A9BD File Offset: 0x00008BBD
	private bool Method7282(GClass495 gclass495_0)
	{
		return this.Method14293(gclass495_0);
	}

	// Token: 0x060007B1 RID: 1969 RVA: 0x0000ADD9 File Offset: 0x00008FD9
	bool ICollection<GClass495>.Contains(GClass495 item)
	{
		return this.Method7282(item);
	}

	// Token: 0x060007B2 RID: 1970 RVA: 0x0000A9C6 File Offset: 0x00008BC6
	private void Method7283(GClass495[] gclass495_0, int int_0)
	{
		this.Method7253(gclass495_0, int_0);
	}

	// Token: 0x060007B3 RID: 1971 RVA: 0x0000ADE2 File Offset: 0x00008FE2
	void ICollection<GClass495>.CopyTo(GClass495[] array, int arrayIndex)
	{
		this.Method7283(array, arrayIndex);
	}

	// Token: 0x060007B4 RID: 1972 RVA: 0x000090C4 File Offset: 0x000072C4
	private bool Method7284()
	{
		return false;
	}

	// Token: 0x17000064 RID: 100
	// (get) Token: 0x060007B5 RID: 1973 RVA: 0x0000ADEC File Offset: 0x00008FEC
	bool ICollection<GClass495>.IsReadOnly
	{
		get
		{
			return this.Method7284();
		}
	}

	// Token: 0x060007B6 RID: 1974 RVA: 0x0000A9D0 File Offset: 0x00008BD0
	private bool Method7285(GClass495 gclass495_0)
	{
		return this.Method14289(gclass495_0);
	}

	// Token: 0x060007B7 RID: 1975 RVA: 0x0000ADF4 File Offset: 0x00008FF4
	bool ICollection<GClass495>.Remove(GClass495 item)
	{
		return this.Method7285(item);
	}

	// Token: 0x060007B8 RID: 1976 RVA: 0x0004E8B8 File Offset: 0x0004CAB8
	[GAttribute18(2)]
	private GClass495 Method7286(object object_0)
	{
		if (object_0 == null)
		{
			return null;
		}
		GClass495 gclass = object_0 as GClass495;
		if (gclass == null)
		{
			throw new ArgumentException("Argument is not a JToken.");
		}
		return gclass;
	}

	// Token: 0x060007B9 RID: 1977 RVA: 0x0000ADFD File Offset: 0x00008FFD
	[GAttribute18(2)]
	private int Method7287(object object_0)
	{
		this.Method7256(this.Method7286(object_0));
		return this.Count - 1;
	}

	// Token: 0x060007BA RID: 1978 RVA: 0x0000AE14 File Offset: 0x00009014
	int IList.Add(object value)
	{
		return this.Method7287(value);
	}

	// Token: 0x060007BB RID: 1979 RVA: 0x0000A9B5 File Offset: 0x00008BB5
	private void Method7288()
	{
		this.Method14295();
	}

	// Token: 0x060007BC RID: 1980 RVA: 0x0000AE1D File Offset: 0x0000901D
	void IList.Clear()
	{
		this.Method7288();
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x0000AE25 File Offset: 0x00009025
	[GAttribute18(2)]
	private bool Method7289(object object_0)
	{
		return this.Method14293(this.Method7286(object_0));
	}

	// Token: 0x060007BE RID: 1982 RVA: 0x0000AE34 File Offset: 0x00009034
	bool IList.Contains(object value)
	{
		return this.Method7289(value);
	}

	// Token: 0x060007BF RID: 1983 RVA: 0x0000AE3D File Offset: 0x0000903D
	[GAttribute18(2)]
	private int Method7290(object object_0)
	{
		return this.Method14291(this.Method7286(object_0));
	}

	// Token: 0x060007C0 RID: 1984 RVA: 0x0000AE4C File Offset: 0x0000904C
	int IList.IndexOf(object value)
	{
		return this.Method7290(value);
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x0000AE55 File Offset: 0x00009055
	[GAttribute18(2)]
	private void Method7291(int int_0, object object_0)
	{
		this.Method14292(int_0, this.Method7286(object_0), false, false);
	}

	// Token: 0x060007C2 RID: 1986 RVA: 0x0000AE68 File Offset: 0x00009068
	void IList.Insert(int index, object value)
	{
		this.Method7291(index, value);
	}

	// Token: 0x060007C3 RID: 1987 RVA: 0x000090C4 File Offset: 0x000072C4
	private bool Method7292()
	{
		return false;
	}

	// Token: 0x17000065 RID: 101
	// (get) Token: 0x060007C4 RID: 1988 RVA: 0x0000AE72 File Offset: 0x00009072
	bool IList.IsFixedSize
	{
		get
		{
			return this.Method7292();
		}
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x000090C4 File Offset: 0x000072C4
	private bool Method7293()
	{
		return false;
	}

	// Token: 0x17000066 RID: 102
	// (get) Token: 0x060007C6 RID: 1990 RVA: 0x0000AE7A File Offset: 0x0000907A
	bool IList.IsReadOnly
	{
		get
		{
			return this.Method7293();
		}
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x0000AE82 File Offset: 0x00009082
	[GAttribute18(2)]
	private void Method7294(object object_0)
	{
		this.Method14289(this.Method7286(object_0));
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x0000AE92 File Offset: 0x00009092
	void IList.Remove(object value)
	{
		this.Method7294(value);
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x0000A9A3 File Offset: 0x00008BA3
	private void Method7295(int int_0)
	{
		this.Method14290(int_0);
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x0000AE9B File Offset: 0x0000909B
	void IList.RemoveAt(int index)
	{
		this.Method7295(index);
	}

	// Token: 0x060007CB RID: 1995 RVA: 0x0000A9C6 File Offset: 0x00008BC6
	private void Method7296(Array array_0, int int_0)
	{
		this.Method7253(array_0, int_0);
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x0000AEA4 File Offset: 0x000090A4
	void ICollection.CopyTo(Array array, int index)
	{
		this.Method7296(array, index);
	}

	// Token: 0x060007CD RID: 1997 RVA: 0x000090C4 File Offset: 0x000072C4
	private bool Method7297()
	{
		return false;
	}

	// Token: 0x17000067 RID: 103
	// (get) Token: 0x060007CE RID: 1998 RVA: 0x0000AEAE File Offset: 0x000090AE
	bool ICollection.IsSynchronized
	{
		get
		{
			return this.Method7297();
		}
	}

	// Token: 0x060007CF RID: 1999 RVA: 0x0000AEB6 File Offset: 0x000090B6
	private object Method7298()
	{
		if (this.value3 == null)
		{
			Interlocked.CompareExchange(ref this.value3, new object(), null);
		}
		return this.value3;
	}

	// Token: 0x17000068 RID: 104
	// (get) Token: 0x060007D0 RID: 2000 RVA: 0x0000AED8 File Offset: 0x000090D8
	object ICollection.SyncRoot
	{
		get
		{
			return this.Method7298();
		}
	}

	// Token: 0x060007D1 RID: 2001 RVA: 0x00006E54 File Offset: 0x00005054
	private void Method7299(PropertyDescriptor propertyDescriptor_0)
	{
	}

	// Token: 0x060007D2 RID: 2002 RVA: 0x0000AEE0 File Offset: 0x000090E0
	void IBindingList.AddIndex(PropertyDescriptor property)
	{
		this.Method7299(property);
	}

	// Token: 0x060007D3 RID: 2003 RVA: 0x0004E8E0 File Offset: 0x0004CAE0
	private object Method7300()
	{
		AddingNewEventArgs addingNewEventArgs = new AddingNewEventArgs();
		this.Method7235(addingNewEventArgs);
		if (addingNewEventArgs.NewObject == null)
		{
			throw new GException0("Could not determine new value to add to '{0}'.".Method6825(CultureInfo.InvariantCulture, base.GetType()));
		}
		GClass495 gclass = addingNewEventArgs.NewObject as GClass495;
		if (gclass == null)
		{
			throw new GException0("New item to be added to collection must be compatible with {0}.".Method6825(CultureInfo.InvariantCulture, typeof(GClass495)));
		}
		this.Method7256(gclass);
		return gclass;
	}

	// Token: 0x060007D4 RID: 2004 RVA: 0x0000AEE9 File Offset: 0x000090E9
	object IBindingList.AddNew()
	{
		return this.Method7300();
	}

	// Token: 0x060007D5 RID: 2005 RVA: 0x00009E06 File Offset: 0x00008006
	private bool Method7301()
	{
		return true;
	}

	// Token: 0x17000069 RID: 105
	// (get) Token: 0x060007D6 RID: 2006 RVA: 0x0000AEF1 File Offset: 0x000090F1
	bool IBindingList.AllowEdit
	{
		get
		{
			return this.Method7301();
		}
	}

	// Token: 0x060007D7 RID: 2007 RVA: 0x00009E06 File Offset: 0x00008006
	private bool Method7302()
	{
		return true;
	}

	// Token: 0x1700006A RID: 106
	// (get) Token: 0x060007D8 RID: 2008 RVA: 0x0000AEF9 File Offset: 0x000090F9
	bool IBindingList.AllowNew
	{
		get
		{
			return this.Method7302();
		}
	}

	// Token: 0x060007D9 RID: 2009 RVA: 0x00009E06 File Offset: 0x00008006
	private bool Method7303()
	{
		return true;
	}

	// Token: 0x1700006B RID: 107
	// (get) Token: 0x060007DA RID: 2010 RVA: 0x0000AF01 File Offset: 0x00009101
	bool IBindingList.AllowRemove
	{
		get
		{
			return this.Method7303();
		}
	}

	// Token: 0x060007DB RID: 2011 RVA: 0x00006E76 File Offset: 0x00005076
	private void Method7304(PropertyDescriptor propertyDescriptor_0, ListSortDirection listSortDirection_0)
	{
		throw new NotSupportedException();
	}

	// Token: 0x060007DC RID: 2012 RVA: 0x0000AF09 File Offset: 0x00009109
	void IBindingList.ApplySort(PropertyDescriptor property, ListSortDirection direction)
	{
		this.Method7304(property, direction);
	}

	// Token: 0x060007DD RID: 2013 RVA: 0x00006E76 File Offset: 0x00005076
	private int Method7305(PropertyDescriptor propertyDescriptor_0, object object_0)
	{
		throw new NotSupportedException();
	}

	// Token: 0x060007DE RID: 2014 RVA: 0x0000AF13 File Offset: 0x00009113
	int IBindingList.Find(PropertyDescriptor property, object key)
	{
		return this.Method7305(property, key);
	}

	// Token: 0x060007DF RID: 2015 RVA: 0x000090C4 File Offset: 0x000072C4
	private bool Method7306()
	{
		return false;
	}

	// Token: 0x1700006C RID: 108
	// (get) Token: 0x060007E0 RID: 2016 RVA: 0x0000AF1D File Offset: 0x0000911D
	bool IBindingList.IsSorted
	{
		get
		{
			return this.Method7306();
		}
	}

	// Token: 0x060007E1 RID: 2017 RVA: 0x00006E54 File Offset: 0x00005054
	private void Method7307(PropertyDescriptor propertyDescriptor_0)
	{
	}

	// Token: 0x060007E2 RID: 2018 RVA: 0x0000AF25 File Offset: 0x00009125
	void IBindingList.RemoveIndex(PropertyDescriptor property)
	{
		this.Method7307(property);
	}

	// Token: 0x060007E3 RID: 2019 RVA: 0x00006E76 File Offset: 0x00005076
	private void Method7308()
	{
		throw new NotSupportedException();
	}

	// Token: 0x060007E4 RID: 2020 RVA: 0x0000AF2E File Offset: 0x0000912E
	void IBindingList.RemoveSort()
	{
		this.Method7308();
	}

	// Token: 0x060007E5 RID: 2021 RVA: 0x000090C4 File Offset: 0x000072C4
	private ListSortDirection GetAscending_7309()
	{
		return ListSortDirection.Ascending;
	}

	// Token: 0x1700006D RID: 109
	// (get) Token: 0x060007E6 RID: 2022 RVA: 0x0000AF36 File Offset: 0x00009136
	ListSortDirection IBindingList.SortDirection
	{
		get
		{
			return this.GetAscending_7309();
		}
	}

	// Token: 0x060007E7 RID: 2023 RVA: 0x00009E06 File Offset: 0x00008006
	private bool Method7310()
	{
		return true;
	}

	// Token: 0x1700006E RID: 110
	// (get) Token: 0x060007E8 RID: 2024 RVA: 0x0000AF3E File Offset: 0x0000913E
	bool IBindingList.SupportsChangeNotification
	{
		get
		{
			return this.Method7310();
		}
	}

	// Token: 0x060007E9 RID: 2025 RVA: 0x000090C4 File Offset: 0x000072C4
	private bool Method7311()
	{
		return false;
	}

	// Token: 0x1700006F RID: 111
	// (get) Token: 0x060007EA RID: 2026 RVA: 0x0000AF46 File Offset: 0x00009146
	bool IBindingList.SupportsSearching
	{
		get
		{
			return this.Method7311();
		}
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x000090C4 File Offset: 0x000072C4
	private bool Method7312()
	{
		return false;
	}

	// Token: 0x17000070 RID: 112
	// (get) Token: 0x060007EC RID: 2028 RVA: 0x0000AF4E File Offset: 0x0000914E
	bool IBindingList.SupportsSorting
	{
		get
		{
			return this.Method7312();
		}
	}

	// Token: 0x060007ED RID: 2029 RVA: 0x0004E954 File Offset: 0x0004CB54
	internal static void Method7313(GClass496 gclass496_0, IEnumerable ienumerable_0, [GAttribute17(2)] GClass237 gclass237_0)
	{
		if (gclass237_0 != null)
		{
			switch (gclass237_0.GetRecoveredType168210100_12946())
			{
			case (GEnum43)0:
				break;
			case (GEnum43)1:
				goto IL_6B;
			case (GEnum43)2:
				goto IL_C0;
			case (GEnum43)3:
				goto IL_10A;
			default:
				throw new ArgumentOutOfRangeException("settings", "Unexpected merge array handling when merging JSON.");
			}
		}
		using (IEnumerator enumerator = ienumerable_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				object object_ = enumerator.Current;
				gclass496_0.Method7256(GClass496.Method7261(object_));
			}
			return;
		}
		IL_6B:
		HashSet<GClass495> hashSet = new HashSet<GClass495>(gclass496_0, GClass495.EqualityComparer);
		using (IEnumerator enumerator = ienumerable_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				object object_2 = enumerator.Current;
				GClass495 gclass = GClass496.Method7261(object_2);
				if (hashSet.Add(gclass))
				{
					gclass496_0.Method7256(gclass);
				}
			}
			return;
		}
		IL_C0:
		if (gclass496_0 == ienumerable_0)
		{
			return;
		}
		gclass496_0.Method14295();
		using (IEnumerator enumerator = ienumerable_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				object object_3 = enumerator.Current;
				gclass496_0.Method7256(GClass496.Method7261(object_3));
			}
			return;
		}
		IL_10A:
		int num = 0;
		foreach (object obj in ienumerable_0)
		{
			if (num < gclass496_0.Count)
			{
				GClass496 gclass2 = gclass496_0[num] as GClass496;
				if (gclass2 != null)
				{
					gclass2.Method7266(obj, gclass237_0);
				}
				else if (obj != null)
				{
					GClass495 gclass3 = GClass496.Method7261(obj);
					if (gclass3.Type != GEnum49.Null)
					{
						gclass496_0[num] = gclass3;
					}
				}
			}
			else
			{
				gclass496_0.Method7256(GClass496.Method7261(obj));
			}
			num++;
		}
	}

	// Token: 0x17000071 RID: 113
	// (get) Token: 0x060007EE RID: 2030 RVA: 0x0000AF56 File Offset: 0x00009156
	PropertyDescriptor IBindingList.SortProperty
	{
		get
		{
			return this.PropertyDescriptor5700;
		}
	}

	// Token: 0x0400049C RID: 1180
	[GAttribute17(2)]
	internal ListChangedEventHandler listChangedEventHandler2;

	// Token: 0x0400049D RID: 1181
	[GAttribute17(2)]
	internal AddingNewEventHandler addingNewEventHandler2;

	// Token: 0x0400049E RID: 1182
	[GAttribute17(2)]
	internal NotifyCollectionChangedEventHandler notifyCollectionChangedEventHandler2;

	// Token: 0x0400049F RID: 1183
	[GAttribute17(2)]
	private object value3;

	// Token: 0x040004A0 RID: 1184
	private bool flag3;

	// Token: 0x020000EB RID: 235
	public sealed class GClass97 : IDisposable, IEnumerable, IEnumerator, IEnumerator<GClass495>, IEnumerable<GClass495>
	{
		// Token: 0x060007EF RID: 2031 RVA: 0x0000AF5E File Offset: 0x0000915E
		[DebuggerHidden]
		public GClass97(int int_0)
		{
			this.number2 = int_0;
			this.number3 = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x0004EB3C File Offset: 0x0004CD3C
		[DebuggerHidden]
		private void Method7221()
		{
			int num = this.number2;
			if (num - -4 > 1 && num - 2 > 1)
			{
				return;
			}
			try
			{
				if (num == -4 || num == 3)
				{
					try
					{
					}
					finally
					{
						this.Method7223();
					}
				}
			}
			finally
			{
				this.Method7222();
			}
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x0000AF7D File Offset: 0x0000917D
		void IDisposable.Dispose()
		{
			this.Method7221();
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0004EB9C File Offset: 0x0004CD9C
		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = this.number2;
				GClass496 gclass = this.jContainer3;
				switch (num)
				{
				case 0:
					this.number2 = -1;
					if (this.flag)
					{
						this.jToken = gclass;
						this.number2 = 1;
						return true;
					}
					break;
				case 1:
					this.number2 = -1;
					break;
				case 2:
				{
					this.number2 = -3;
					GClass496 gclass2 = this.jToken2 as GClass496;
					if (gclass2 != null)
					{
						this.iEnumerator2 = gclass2.Method7239().GetEnumerator();
						this.number2 = -4;
						goto IL_AB;
					}
					goto IL_E5;
				}
				case 3:
					this.number2 = -4;
					goto IL_AB;
				default:
					return false;
				}
				this.iEnumerator = gclass.ChildrenTokens.GetEnumerator();
				this.number2 = -3;
				goto IL_EC;
				IL_AB:
				if (this.iEnumerator2.MoveNext())
				{
					GClass495 gclass3 = this.iEnumerator2.Current;
					this.jToken = gclass3;
					this.number2 = 3;
					return true;
				}
				this.Method7223();
				this.iEnumerator2 = null;
				IL_E5:
				this.jToken2 = null;
				IL_EC:
				if (this.iEnumerator.MoveNext())
				{
					this.jToken2 = this.iEnumerator.Current;
					this.jToken = this.jToken2;
					this.number2 = 2;
					result = true;
				}
				else
				{
					this.Method7222();
					this.iEnumerator = null;
					result = false;
				}
			}
			catch
			{
				this.Method7221();
				throw;
			}
			return result;
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0000AF85 File Offset: 0x00009185
		bool IEnumerator.MoveNext()
		{
			return this.MoveNext();
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0000AF8D File Offset: 0x0000918D
		private void Method7222()
		{
			this.number2 = -1;
			if (this.iEnumerator != null)
			{
				this.iEnumerator.Dispose();
			}
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0000AFA9 File Offset: 0x000091A9
		private void Method7223()
		{
			this.number2 = -3;
			if (this.iEnumerator2 != null)
			{
				this.iEnumerator2.Dispose();
			}
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0000AFC6 File Offset: 0x000091C6
		[DebuggerHidden]
		private GClass495 GetJToken5687_7224()
		{
			return this.jToken;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x0000AFCE File Offset: 0x000091CE
		GClass495 IEnumerator<GClass495>.Current
		{
			get
			{
				return this.GetJToken5687_7224();
			}
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00006E76 File Offset: 0x00005076
		[DebuggerHidden]
		private void Method7225()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0000AFD6 File Offset: 0x000091D6
		void IEnumerator.Reset()
		{
			this.Method7225();
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0000AFC6 File Offset: 0x000091C6
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private object GetJToken5687_7226()
		{
			return this.jToken;
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x0000AFDE File Offset: 0x000091DE
		object IEnumerator.Current
		{
			get
			{
				return this.GetJToken5687_7226();
			}
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0004ED04 File Offset: 0x0004CF04
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator<GClass495> Method7227()
		{
			GClass496.GClass97 gclass;
			if (this.number2 == -2 && this.number3 == Thread.CurrentThread.ManagedThreadId)
			{
				this.number2 = 0;
				gclass = this;
			}
			else
			{
				gclass = new GClass496.GClass97(0);
				gclass.jContainer3 = this.jContainer3;
			}
			gclass.flag = this.flag2;
			return gclass;
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0000AFE6 File Offset: 0x000091E6
		IEnumerator<GClass495> IEnumerable<GClass495>.GetEnumerator()
		{
			return this.Method7227();
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x0000AFE6 File Offset: 0x000091E6
		[DebuggerHidden]
		[return: GAttribute17(0)]
		private IEnumerator Method7228()
		{
			return this.Method7227();
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x0000AFEE File Offset: 0x000091EE
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Method7228();
		}

		// Token: 0x040004A1 RID: 1185
		private int number2;

		// Token: 0x040004A2 RID: 1186
		private GClass495 jToken;

		// Token: 0x040004A3 RID: 1187
		private int number3;

		// Token: 0x040004A4 RID: 1188
		private bool flag;

		// Token: 0x040004A5 RID: 1189
		public bool flag2;

		// Token: 0x040004A6 RID: 1190
		[GAttribute17(0)]
		public GClass496 jContainer3;

		// Token: 0x040004A7 RID: 1191
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> iEnumerator;

		// Token: 0x040004A8 RID: 1192
		[GAttribute17(0)]
		private GClass495 jToken2;

		// Token: 0x040004A9 RID: 1193
		[GAttribute17(new byte[]
		{
			0,
			1
		})]
		private IEnumerator<GClass495> iEnumerator2;
	}
}
