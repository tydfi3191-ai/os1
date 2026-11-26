using System;
using System.Collections.Generic;
using System.Xml;

// Token: 0x02000152 RID: 338
[GAttribute18(2)]
[GAttribute17(0)]
public class GClass159 : GInterface17
{
	// Token: 0x17000097 RID: 151
	// (get) Token: 0x06000BBC RID: 3004 RVA: 0x0005C504 File Offset: 0x0005A704
	[GAttribute17(1)]
	public List<GInterface17> List5352
	{
		[GAttribute18(1)]
		get
		{
			if (this.list == null)
			{
				if (!this.xmlNode2.HasChildNodes)
				{
					this.list = GClass479.list4;
				}
				else
				{
					this.list = new List<GInterface17>(this.xmlNode2.ChildNodes.Count);
					foreach (object obj in this.xmlNode2.ChildNodes)
					{
						XmlNode xmlNode_ = (XmlNode)obj;
						this.list.Add(GClass159.Method6756(xmlNode_));
					}
				}
			}
			return this.list;
		}
	}

	// Token: 0x17000098 RID: 152
	// (get) Token: 0x06000BBD RID: 3005 RVA: 0x0005C5B4 File Offset: 0x0005A7B4
	[GAttribute17(1)]
	public List<GInterface17> List5353
	{
		[GAttribute18(1)]
		get
		{
			if (this.list2 == null)
			{
				if (!this.Method6757())
				{
					this.list2 = GClass479.list4;
				}
				else
				{
					this.list2 = new List<GInterface17>(this.xmlNode2.Attributes.Count);
					foreach (object obj in this.xmlNode2.Attributes)
					{
						XmlAttribute xmlNode_ = (XmlAttribute)obj;
						this.list2.Add(GClass159.Method6756(xmlNode_));
					}
				}
			}
			return this.list2;
		}
	}

	// Token: 0x06000BBE RID: 3006 RVA: 0x0000D9E1 File Offset: 0x0000BBE1
	[GAttribute18(1)]
	public GClass159(XmlNode xmlNode_0)
	{
		this.xmlNode2 = xmlNode_0;
	}

	// Token: 0x06000BBF RID: 3007 RVA: 0x0000D9F0 File Offset: 0x0000BBF0
	public object GetXmlNode5349_6752()
	{
		return this.xmlNode2;
	}

	// Token: 0x06000BC0 RID: 3008 RVA: 0x0000D9F8 File Offset: 0x0000BBF8
	public XmlNodeType GetXmlDeclaration_11618()
	{
		return this.xmlNode2.NodeType;
	}

	// Token: 0x06000BC1 RID: 3009 RVA: 0x0000DA05 File Offset: 0x0000BC05
	public virtual string Method13408()
	{
		return this.xmlNode2.LocalName;
	}

	// Token: 0x06000BC2 RID: 3010 RVA: 0x0000DA12 File Offset: 0x0000BC12
	protected virtual bool Method6755()
	{
		return this.xmlNode2.HasChildNodes;
	}

	// Token: 0x06000BC3 RID: 3011 RVA: 0x0005C65C File Offset: 0x0005A85C
	[GAttribute18(1)]
	internal static GInterface17 Method6756(XmlNode xmlNode_0)
	{
		XmlNodeType nodeType = xmlNode_0.NodeType;
		GClass159 result;
		if (nodeType != XmlNodeType.Element)
		{
			if (nodeType != XmlNodeType.DocumentType)
			{
				if (nodeType != XmlNodeType.XmlDeclaration)
				{
					result = new GClass159(xmlNode_0);
				}
				else
				{
					result = new GClass161((XmlDeclaration)xmlNode_0);
				}
			}
			else
			{
				result = new GClass163((XmlDocumentType)xmlNode_0);
			}
		}
		else
		{
			result = new GClass162((XmlElement)xmlNode_0);
		}
		return result;
	}

	// Token: 0x06000BC4 RID: 3012 RVA: 0x0005C6B0 File Offset: 0x0005A8B0
	private bool Method6757()
	{
		XmlElement xmlElement = this.xmlNode2 as XmlElement;
		if (xmlElement != null)
		{
			return xmlElement.HasAttributes;
		}
		XmlAttributeCollection attributes = this.xmlNode2.Attributes;
		return attributes != null && attributes.Count > 0;
	}

	// Token: 0x06000BC5 RID: 3013 RVA: 0x0005C6F0 File Offset: 0x0005A8F0
	public GInterface17 Method13410()
	{
		XmlAttribute xmlAttribute = this.xmlNode2 as XmlAttribute;
		XmlNode xmlNode = (xmlAttribute != null) ? xmlAttribute.OwnerElement : this.xmlNode2.ParentNode;
		if (xmlNode == null)
		{
			return null;
		}
		return GClass159.Method6756(xmlNode);
	}

	// Token: 0x06000BC6 RID: 3014 RVA: 0x0000DA1F File Offset: 0x0000BC1F
	public string Method13406()
	{
		return this.xmlNode2.Value;
	}

	// Token: 0x06000BC7 RID: 3015 RVA: 0x0000DA2C File Offset: 0x0000BC2C
	public void Method13407(string string_0)
	{
		this.xmlNode2.Value = string_0;
	}

	// Token: 0x06000BC8 RID: 3016 RVA: 0x0005C72C File Offset: 0x0005A92C
	[GAttribute18(1)]
	public GInterface17 Method11617(GInterface17 ginterface17_0)
	{
		GClass159 gclass = (GClass159)ginterface17_0;
		this.xmlNode2.AppendChild(gclass.xmlNode2);
		this.list = null;
		this.list2 = null;
		return ginterface17_0;
	}

	// Token: 0x06000BC9 RID: 3017 RVA: 0x0000DA3A File Offset: 0x0000BC3A
	public string Method13409()
	{
		return this.xmlNode2.NamespaceURI;
	}

	// Token: 0x040005C6 RID: 1478
	[GAttribute17(1)]
	private readonly XmlNode xmlNode2;

	// Token: 0x040005C7 RID: 1479
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private List<GInterface17> list;

	// Token: 0x040005C8 RID: 1480
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private List<GInterface17> list2;
}
