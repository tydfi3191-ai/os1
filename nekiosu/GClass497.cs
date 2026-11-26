using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020000E8 RID: 232
[ComVisible(false)]
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass497 : GClass496, IEnumerable, IList<GClass495>, ICollection<GClass495>, IEnumerable<GClass495>
{
	// Token: 0x17000053 RID: 83
	// (get) Token: 0x0600072D RID: 1837 RVA: 0x0000A85B File Offset: 0x00008A5B
	protected override IList<GClass495> ChildrenTokens
	{
		get
		{
			return this.list;
		}
	}

	// Token: 0x17000054 RID: 84
	// (get) Token: 0x0600072E RID: 1838 RVA: 0x0000A863 File Offset: 0x00008A63
	public override GEnum49 Type
	{
		get
		{
			return GEnum49.Array;
		}
	}

	// Token: 0x17000055 RID: 85
	[GAttribute17(2)]
	public override GClass495 this[object object_0]
	{
		[return: GAttribute17(2)]
		get
		{
			GClass228.Method12216(object_0, "key");
			if (!(object_0 is int))
			{
				throw new ArgumentException("Accessed JArray values with invalid key value: {0}. Int32 array index expected.".Method6825(CultureInfo.InvariantCulture, GClass221.Method11630(object_0)));
			}
			return this.Method14287((int)object_0);
		}
		[param: GAttribute17(2)]
		set
		{
			GClass228.Method12216(object_0, "key");
			if (!(object_0 is int))
			{
				throw new ArgumentException("Set JArray values with invalid key value: {0}. Int32 array index expected.".Method6825(CultureInfo.InvariantCulture, GClass221.Method11630(object_0)));
			}
			this.Method14288((int)object_0, value);
		}
	}

	// Token: 0x17000056 RID: 86
	public GClass495 this[int index]
	{
		get
		{
			return this.Method14287(index);
		}
		set
		{
			this.Method14288(index, value);
		}
	}

	// Token: 0x17000057 RID: 87
	// (get) Token: 0x06000733 RID: 1843 RVA: 0x000090C4 File Offset: 0x000072C4
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06000734 RID: 1844 RVA: 0x0000A8F2 File Offset: 0x00008AF2
	public GClass497()
	{
	}

	// Token: 0x06000735 RID: 1845 RVA: 0x0000A905 File Offset: 0x00008B05
	public GClass497(GClass497 gclass497_0) : base(gclass497_0, null)
	{
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x0000A91A File Offset: 0x00008B1A
	internal GClass497(GClass497 gclass497_0, [GAttribute17(2)] GClass150 gclass150_0) : base(gclass497_0, gclass150_0)
	{
	}

	// Token: 0x06000737 RID: 1847 RVA: 0x0000A92F File Offset: 0x00008B2F
	public GClass497(params object[] object_0) : this(object_0)
	{
	}

	// Token: 0x06000738 RID: 1848 RVA: 0x0000A938 File Offset: 0x00008B38
	public GClass497(object object_0)
	{
		this.Method7256(object_0);
	}

	// Token: 0x06000739 RID: 1849 RVA: 0x0004DA7C File Offset: 0x0004BC7C
	internal override bool Method14356(GClass495 gclass495_0)
	{
		GClass497 gclass = gclass495_0 as GClass497;
		return gclass != null && base.Method7238(gclass);
	}

	// Token: 0x0600073A RID: 1850 RVA: 0x0000A952 File Offset: 0x00008B52
	internal override GClass495 Method14299([GAttribute17(2)] GClass150 gclass150_0 = null)
	{
		return new GClass497(this, gclass150_0);
	}

	// Token: 0x0600073B RID: 1851 RVA: 0x0000A95B File Offset: 0x00008B5B
	public static GClass497 Method1939(GClass86 gclass86_0)
	{
		return GClass497.Method1939(gclass86_0, null);
	}

	// Token: 0x0600073C RID: 1852 RVA: 0x0004DA9C File Offset: 0x0004BC9C
	public static GClass497 Method1939(GClass86 gclass86_0, [GAttribute17(2)] GClass168 gclass168_0)
	{
		if (gclass86_0.GetTokenType() == GEnum108.None && !gclass86_0.Read())
		{
			throw GException2.Method12886(gclass86_0, "Error reading JArray from JsonReader.");
		}
		gclass86_0.Method2847();
		if (gclass86_0.GetTokenType() != GEnum108.StartArray)
		{
			throw GException2.Method12886(gclass86_0, "Error reading JArray from JsonReader. Current JsonReader item is not an array: {0}".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
		}
		GClass497 gclass = new GClass497();
		gclass.Method14343(gclass86_0 as GInterface5, gclass168_0);
		gclass.Method7269(gclass86_0, gclass168_0);
		return gclass;
	}

	// Token: 0x0600073D RID: 1853 RVA: 0x0000A964 File Offset: 0x00008B64
	public static GClass497 Method1941(string string_0)
	{
		return GClass497.Method1941(string_0, null);
	}

	// Token: 0x0600073E RID: 1854 RVA: 0x0004DB10 File Offset: 0x0004BD10
	public static GClass497 Method1941(string string_0, [GAttribute17(2)] GClass168 gclass168_0)
	{
		GClass86 gclass = new GClass88(new StringReader(string_0));
		GClass497 result;
		try
		{
			GClass497 gclass2 = GClass497.Method1939(gclass, gclass168_0);
			while (gclass.Read())
			{
			}
			result = gclass2;
		}
		finally
		{
			((IDisposable)gclass).Dispose();
		}
		return result;
	}

	// Token: 0x0600073F RID: 1855 RVA: 0x0000A96D File Offset: 0x00008B6D
	public static GClass497 Method1943(object object_0)
	{
		return GClass497.Method1943(object_0, GClass102.Method3835());
	}

	// Token: 0x06000740 RID: 1856 RVA: 0x0004DB58 File Offset: 0x0004BD58
	public static GClass497 Method1943(object object_0, GClass102 gclass102_0)
	{
		GClass495 gclass = GClass495.Method14342(object_0, gclass102_0);
		if (gclass.Type != GEnum49.Array)
		{
			throw new ArgumentException("Object serialized to {0}. JArray instance expected.".Method6825(CultureInfo.InvariantCulture, gclass.Type));
		}
		return (GClass497)gclass;
	}

	// Token: 0x06000741 RID: 1857 RVA: 0x0004DB9C File Offset: 0x0004BD9C
	public override void WriteTo(GClass92 gclass92_0, params GClass470[] gclass470_0)
	{
		gclass92_0.WriteStartArray();
		for (int i = 0; i < this.list.Count; i++)
		{
			this.list[i].WriteTo(gclass92_0, gclass470_0);
		}
		gclass92_0.WriteEndArray();
	}

	// Token: 0x06000742 RID: 1858 RVA: 0x0000A97A File Offset: 0x00008B7A
	[GAttribute18(2)]
	internal override int Method14291(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return -1;
		}
		return this.list.Method3176(gclass495_0);
	}

	// Token: 0x06000743 RID: 1859 RVA: 0x0004DBE0 File Offset: 0x0004BDE0
	internal override void Method14294(object object_0, [GAttribute17(2)] GClass237 gclass237_0)
	{
		IEnumerable enumerable = (base.Method7242(object_0) || object_0 is GClass497) ? ((IEnumerable)object_0) : null;
		if (enumerable != null)
		{
			GClass496.Method7313(this, enumerable, gclass237_0);
		}
	}

	// Token: 0x06000744 RID: 1860 RVA: 0x0000A98D File Offset: 0x00008B8D
	public int IndexOf(GClass495 item)
	{
		return this.Method14291(item);
	}

	// Token: 0x06000745 RID: 1861 RVA: 0x0000A996 File Offset: 0x00008B96
	public void Insert(int index, GClass495 item)
	{
		this.Method14292(index, item, false, true);
	}

	// Token: 0x06000746 RID: 1862 RVA: 0x0000A9A3 File Offset: 0x00008BA3
	public void RemoveAt(int index)
	{
		this.Method14290(index);
	}

	// Token: 0x06000747 RID: 1863 RVA: 0x0004DC14 File Offset: 0x0004BE14
	public IEnumerator<GClass495> GetEnumerator()
	{
		return this.Children().GetEnumerator();
	}

	// Token: 0x06000748 RID: 1864 RVA: 0x0000A9AC File Offset: 0x00008BAC
	public void Add(GClass495 item)
	{
		this.Method7256(item);
	}

	// Token: 0x06000749 RID: 1865 RVA: 0x0000A9B5 File Offset: 0x00008BB5
	public void Clear()
	{
		this.Method14295();
	}

	// Token: 0x0600074A RID: 1866 RVA: 0x0000A9BD File Offset: 0x00008BBD
	public bool Contains(GClass495 item)
	{
		return this.Method14293(item);
	}

	// Token: 0x0600074B RID: 1867 RVA: 0x0000A9C6 File Offset: 0x00008BC6
	public void CopyTo(GClass495[] array, int arrayIndex)
	{
		this.Method7253(array, arrayIndex);
	}

	// Token: 0x0600074C RID: 1868 RVA: 0x0000A9D0 File Offset: 0x00008BD0
	public bool Remove(GClass495 item)
	{
		return this.Method14289(item);
	}

	// Token: 0x0600074D RID: 1869 RVA: 0x0000A9D9 File Offset: 0x00008BD9
	internal override int Method14364()
	{
		return base.Method7272();
	}

	// Token: 0x04000499 RID: 1177
	private readonly List<GClass495> list = new List<GClass495>();
}
