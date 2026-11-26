using System;
using System.Xml;

// Token: 0x02000127 RID: 295
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass162 : GClass159, GInterface14, GInterface17
{
	// Token: 0x06000A94 RID: 2708 RVA: 0x0000CF53 File Offset: 0x0000B153
	public GClass162(XmlElement xmlElement_0) : base(xmlElement_0)
	{
		this.xmlElement2 = xmlElement_0;
	}

	// Token: 0x06000A95 RID: 2709 RVA: 0x0005AD24 File Offset: 0x00058F24
	public void Method7757(GInterface17 ginterface17_0)
	{
		GClass159 gclass = (GClass159)ginterface17_0;
		this.xmlElement2.SetAttributeNode((XmlAttribute)gclass.GetXmlNode5349_6752());
	}

	// Token: 0x06000A96 RID: 2710 RVA: 0x0000CF63 File Offset: 0x0000B163
	[return: GAttribute17(2)]
	public string Method7761(string string_0)
	{
		return this.xmlElement2.GetPrefixOfNamespace(string_0);
	}

	// Token: 0x06000A97 RID: 2711 RVA: 0x0000CF71 File Offset: 0x0000B171
	public bool Method7762()
	{
		return this.xmlElement2.IsEmpty;
	}

	// Token: 0x0400053D RID: 1341
	private readonly XmlElement xmlElement2;
}
