using System;
using System.Xml.Linq;

// Token: 0x02000097 RID: 151
[GAttribute18(2)]
[GAttribute17(0)]
public sealed class GClass52 : GClass44
{
	// Token: 0x1700001D RID: 29
	// (get) Token: 0x06000337 RID: 823 RVA: 0x000078E3 File Offset: 0x00005AE3
	[GAttribute17(1)]
	private XAttribute XAttribute10394
	{
		[GAttribute18(1)]
		get
		{
			return (XAttribute)base.GetXmlNode5349_6752();
		}
	}

	// Token: 0x06000338 RID: 824 RVA: 0x0000778B File Offset: 0x0000598B
	[GAttribute18(1)]
	public GClass52(XAttribute xattribute_0) : base(xattribute_0)
	{
	}

	// Token: 0x06000339 RID: 825 RVA: 0x000078F0 File Offset: 0x00005AF0
	public override string Method13406()
	{
		return this.XAttribute10394.Value;
	}

	// Token: 0x0600033A RID: 826 RVA: 0x000078FD File Offset: 0x00005AFD
	public override void Method13407(string string_0)
	{
		this.XAttribute10394.Value = (string_0 ?? string.Empty);
	}

	// Token: 0x0600033B RID: 827 RVA: 0x00007914 File Offset: 0x00005B14
	public override string Method13408()
	{
		return this.XAttribute10394.Name.LocalName;
	}

	// Token: 0x0600033C RID: 828 RVA: 0x00007926 File Offset: 0x00005B26
	public override string Method13409()
	{
		return this.XAttribute10394.Name.NamespaceName;
	}

	// Token: 0x0600033D RID: 829 RVA: 0x00007938 File Offset: 0x00005B38
	public override GInterface17 Method13410()
	{
		if (this.XAttribute10394.Parent == null)
		{
			return null;
		}
		return GClass47.Method6996(this.XAttribute10394.Parent);
	}
}
