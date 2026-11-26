using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

// Token: 0x02000098 RID: 152
[GAttribute18(2)]
[GAttribute17(0)]
public class GClass44 : GInterface17
{
	// Token: 0x1700001E RID: 30
	// (get) Token: 0x0600033E RID: 830 RVA: 0x00007959 File Offset: 0x00005B59
	[GAttribute17(1)]
	public virtual List<GInterface17> List5352
	{
		[GAttribute18(1)]
		get
		{
			return GClass479.list4;
		}
	}

	// Token: 0x1700001F RID: 31
	// (get) Token: 0x0600033F RID: 831 RVA: 0x00007959 File Offset: 0x00005B59
	[GAttribute17(1)]
	public virtual List<GInterface17> List5353
	{
		[GAttribute18(1)]
		get
		{
			return GClass479.list4;
		}
	}

	// Token: 0x06000340 RID: 832 RVA: 0x00007960 File Offset: 0x00005B60
	public GClass44(XObject xobject_0)
	{
		this.xmlObject = xobject_0;
	}

	// Token: 0x06000341 RID: 833 RVA: 0x0000796F File Offset: 0x00005B6F
	public object GetXmlNode5349_6752()
	{
		return this.xmlObject;
	}

	// Token: 0x06000342 RID: 834 RVA: 0x00007977 File Offset: 0x00005B77
	public virtual XmlNodeType GetXmlDeclaration_11618()
	{
		XObject xobject = this.xmlObject;
		if (xobject == null)
		{
			return XmlNodeType.None;
		}
		return xobject.NodeType;
	}

	// Token: 0x06000343 RID: 835 RVA: 0x0000798A File Offset: 0x00005B8A
	public virtual string Method13408()
	{
		return null;
	}

	// Token: 0x06000344 RID: 836 RVA: 0x0000798A File Offset: 0x00005B8A
	public virtual GInterface17 Method13410()
	{
		return null;
	}

	// Token: 0x06000345 RID: 837 RVA: 0x0000798A File Offset: 0x00005B8A
	public virtual string Method13406()
	{
		return null;
	}

	// Token: 0x06000346 RID: 838 RVA: 0x0000798D File Offset: 0x00005B8D
	public virtual void Method13407(string string_0)
	{
		throw new InvalidOperationException();
	}

	// Token: 0x06000347 RID: 839 RVA: 0x0000798D File Offset: 0x00005B8D
	[GAttribute18(1)]
	public virtual GInterface17 Method11617(GInterface17 ginterface17_0)
	{
		throw new InvalidOperationException();
	}

	// Token: 0x06000348 RID: 840 RVA: 0x0000798A File Offset: 0x00005B8A
	public virtual string Method13409()
	{
		return null;
	}

	// Token: 0x04000364 RID: 868
	private readonly XObject xmlObject;
}
