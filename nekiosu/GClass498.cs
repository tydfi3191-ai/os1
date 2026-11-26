using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;

// Token: 0x020000E9 RID: 233
[GAttribute17(0)]
[ComVisible(false)]
[GAttribute18(1)]
public sealed class GClass498 : GClass496
{
	// Token: 0x17000058 RID: 88
	// (get) Token: 0x0600074E RID: 1870 RVA: 0x0000A9E1 File Offset: 0x00008BE1
	protected override IList<GClass495> ChildrenTokens
	{
		get
		{
			return this.list;
		}
	}

	// Token: 0x17000059 RID: 89
	// (get) Token: 0x0600074F RID: 1871 RVA: 0x0000A9E9 File Offset: 0x00008BE9
	// (set) Token: 0x06000750 RID: 1872 RVA: 0x0000A9F1 File Offset: 0x00008BF1
	[GAttribute17(2)]
	public string Name
	{
		[GAttribute18(2)]
		get
		{
			return this.text2;
		}
		[GAttribute18(2)]
		set
		{
			this.text2 = value;
		}
	}

	// Token: 0x1700005A RID: 90
	// (get) Token: 0x06000751 RID: 1873 RVA: 0x0000A9FA File Offset: 0x00008BFA
	public override GEnum49 Type
	{
		get
		{
			return GEnum49.Constructor;
		}
	}

	// Token: 0x1700005B RID: 91
	[GAttribute17(2)]
	public override GClass495 this[object object_0]
	{
		[return: GAttribute17(2)]
		get
		{
			GClass228.Method12216(object_0, "key");
			if (!(object_0 is int))
			{
				throw new ArgumentException("Accessed JConstructor values with invalid key value: {0}. Argument position index expected.".Method6825(CultureInfo.InvariantCulture, GClass221.Method11630(object_0)));
			}
			int int_ = (int)object_0;
			return this.Method14287(int_);
		}
		[param: GAttribute17(2)]
		set
		{
			GClass228.Method12216(object_0, "key");
			if (!(object_0 is int))
			{
				throw new ArgumentException("Set JConstructor values with invalid key value: {0}. Argument position index expected.".Method6825(CultureInfo.InvariantCulture, GClass221.Method11630(object_0)));
			}
			int int_ = (int)object_0;
			this.Method14288(int_, value);
		}
	}

	// Token: 0x06000754 RID: 1876 RVA: 0x0000A9FD File Offset: 0x00008BFD
	public GClass498()
	{
	}

	// Token: 0x06000755 RID: 1877 RVA: 0x0000AA10 File Offset: 0x00008C10
	public GClass498(GClass498 gclass498_0) : base(gclass498_0, null)
	{
		this.text2 = gclass498_0.Name;
	}

	// Token: 0x06000756 RID: 1878 RVA: 0x0000AA31 File Offset: 0x00008C31
	internal GClass498(GClass498 gclass498_0, [GAttribute17(2)] GClass150 gclass150_0) : base(gclass498_0, gclass150_0)
	{
		this.text2 = gclass498_0.Name;
	}

	// Token: 0x06000757 RID: 1879 RVA: 0x0000AA52 File Offset: 0x00008C52
	public GClass498(string string_0, params object[] object_0) : this(string_0, object_0)
	{
	}

	// Token: 0x06000758 RID: 1880 RVA: 0x0000AA5C File Offset: 0x00008C5C
	public GClass498(string string_0, object object_0) : this(string_0)
	{
		this.Method7256(object_0);
	}

	// Token: 0x06000759 RID: 1881 RVA: 0x0000AA6C File Offset: 0x00008C6C
	public GClass498(string string_0)
	{
		if (string_0 == null)
		{
			throw new ArgumentNullException("#=zcC_miSk=");
		}
		if (string_0.Length == 0)
		{
			throw new ArgumentException("Constructor name cannot be empty.", "#=zcC_miSk=");
		}
		this.text2 = string_0;
	}

	// Token: 0x0600075A RID: 1882 RVA: 0x0000AAAC File Offset: 0x00008CAC
	[GAttribute18(2)]
	internal override int Method14291(GClass495 gclass495_0)
	{
		if (gclass495_0 == null)
		{
			return -1;
		}
		return this.list.Method3176(gclass495_0);
	}

	// Token: 0x0600075B RID: 1883 RVA: 0x0004DCC8 File Offset: 0x0004BEC8
	internal override void Method14294(object object_0, [GAttribute17(2)] GClass237 gclass237_0)
	{
		GClass498 gclass = object_0 as GClass498;
		if (gclass != null)
		{
			if (gclass.Name != null)
			{
				this.Name = gclass.Name;
			}
			GClass496.Method7313(this, gclass, gclass237_0);
		}
	}

	// Token: 0x0600075C RID: 1884 RVA: 0x0004DCFC File Offset: 0x0004BEFC
	internal override bool Method14356(GClass495 gclass495_0)
	{
		GClass498 gclass = gclass495_0 as GClass498;
		return gclass != null && this.text2 == gclass.Name && base.Method7238(gclass);
	}

	// Token: 0x0600075D RID: 1885 RVA: 0x0000AABF File Offset: 0x00008CBF
	internal override GClass495 Method14299([GAttribute17(2)] GClass150 gclass150_0 = null)
	{
		return new GClass498(this, gclass150_0);
	}

	// Token: 0x0600075E RID: 1886 RVA: 0x0004DD30 File Offset: 0x0004BF30
	public override void WriteTo(GClass92 gclass92_0, params GClass470[] gclass470_0)
	{
		gclass92_0.WriteStartConstructor(this.text2);
		int count = this.list.Count;
		for (int i = 0; i < count; i++)
		{
			this.list[i].WriteTo(gclass92_0, gclass470_0);
		}
		gclass92_0.WriteEndConstructor();
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x0000AAC8 File Offset: 0x00008CC8
	internal override int Method14364()
	{
		string text = this.text2;
		return ((text != null) ? text.GetHashCode() : 0) ^ base.Method7272();
	}

	// Token: 0x06000760 RID: 1888 RVA: 0x0000AAE3 File Offset: 0x00008CE3
	public static GClass498 Method1287(GClass86 gclass86_0)
	{
		return GClass498.Method1287(gclass86_0, null);
	}

	// Token: 0x06000761 RID: 1889 RVA: 0x0004DD7C File Offset: 0x0004BF7C
	public static GClass498 Method1287(GClass86 gclass86_0, [GAttribute17(2)] GClass168 gclass168_0)
	{
		if (gclass86_0.GetTokenType() == GEnum108.None && !gclass86_0.Read())
		{
			throw GException2.Method12886(gclass86_0, "Error reading JConstructor from JsonReader.");
		}
		gclass86_0.Method2847();
		if (gclass86_0.GetTokenType() != GEnum108.StartConstructor)
		{
			throw GException2.Method12886(gclass86_0, "Error reading JConstructor from JsonReader. Current JsonReader item is not a constructor: {0}".Method6825(CultureInfo.InvariantCulture, gclass86_0.GetTokenType()));
		}
		GClass498 gclass = new GClass498((string)gclass86_0.GetValue());
		gclass.Method14343(gclass86_0 as GInterface5, gclass168_0);
		gclass.Method7269(gclass86_0, gclass168_0);
		return gclass;
	}

	// Token: 0x0400049A RID: 1178
	[GAttribute17(2)]
	private string text2;

	// Token: 0x0400049B RID: 1179
	private readonly List<GClass495> list = new List<GClass495>();
}
