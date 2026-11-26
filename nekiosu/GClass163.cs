using System;
using System.Xml;

// Token: 0x0200012F RID: 303
[GAttribute18(2)]
[GAttribute17(0)]
public sealed class GClass163 : GClass159, GInterface10, GInterface17
{
	// Token: 0x17000088 RID: 136
	// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x0000D06F File Offset: 0x0000B26F
	[GAttribute17(1)]
	public string Text3100
	{
		[GAttribute18(1)]
		get
		{
			return this.xmlDocumentType2.Name;
		}
	}

	// Token: 0x06000AB9 RID: 2745 RVA: 0x0000D07C File Offset: 0x0000B27C
	[GAttribute18(1)]
	public GClass163(XmlDocumentType xmlDocumentType_0) : base(xmlDocumentType_0)
	{
		this.xmlDocumentType2 = xmlDocumentType_0;
	}

	// Token: 0x06000ABA RID: 2746 RVA: 0x0000D08C File Offset: 0x0000B28C
	public string Method4004()
	{
		return this.xmlDocumentType2.SystemId;
	}

	// Token: 0x06000ABB RID: 2747 RVA: 0x0000D099 File Offset: 0x0000B299
	public string Method4005()
	{
		return this.xmlDocumentType2.PublicId;
	}

	// Token: 0x06000ABC RID: 2748 RVA: 0x0000D0A6 File Offset: 0x0000B2A6
	public string Method4006()
	{
		return this.xmlDocumentType2.InternalSubset;
	}

	// Token: 0x06000ABD RID: 2749 RVA: 0x00007777 File Offset: 0x00005977
	public override string Method13408()
	{
		return "DOCTYPE";
	}

	// Token: 0x0400054D RID: 1357
	[GAttribute17(1)]
	private readonly XmlDocumentType xmlDocumentType2;
}
