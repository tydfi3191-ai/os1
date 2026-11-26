using System;
using System.Collections.Generic;
using System.Xml.Linq;

// Token: 0x02000094 RID: 148
[GAttribute18(1)]
[GAttribute17(0)]
public class GClass47 : GClass44
{
	// Token: 0x06000323 RID: 803 RVA: 0x000077D9 File Offset: 0x000059D9
	[GAttribute18(2)]
	[GAttribute17(2)]
	public override GInterface17 Method13410()
	{
		if (this.Method6993().Parent == null)
		{
			return null;
		}
		return GClass47.Method6996(this.Method6993().Parent);
	}

	// Token: 0x06000324 RID: 804 RVA: 0x0000778B File Offset: 0x0000598B
	public GClass47(XContainer xcontainer_0) : base(xcontainer_0)
	{
	}

	// Token: 0x06000325 RID: 805 RVA: 0x000077FA File Offset: 0x000059FA
	private XContainer Method6993()
	{
		return (XContainer)base.GetXmlNode5349_6752();
	}

	// Token: 0x06000326 RID: 806 RVA: 0x00041570 File Offset: 0x0003F770
	public virtual List<GInterface17> Method11603()
	{
		if (this.list2 == null)
		{
			if (!this.Method11604())
			{
				this.list2 = GClass479.list4;
			}
			else
			{
				this.list2 = new List<GInterface17>();
				foreach (XNode xobject_ in this.Method6993().Nodes())
				{
					this.list2.Add(GClass47.Method6996(xobject_));
				}
			}
		}
		return this.list2;
	}

	// Token: 0x06000327 RID: 807 RVA: 0x00007807 File Offset: 0x00005A07
	protected virtual bool Method11604()
	{
		return this.Method6993().LastNode != null;
	}

	// Token: 0x06000328 RID: 808 RVA: 0x000415FC File Offset: 0x0003F7FC
	internal static GInterface17 Method6996(XObject xobject_0)
	{
		XDocument xdocument = xobject_0 as XDocument;
		if (xdocument != null)
		{
			return new GClass48(xdocument);
		}
		XElement xelement = xobject_0 as XElement;
		if (xelement != null)
		{
			return new GClass49(xelement);
		}
		XContainer xcontainer = xobject_0 as XContainer;
		if (xcontainer != null)
		{
			return new GClass47(xcontainer);
		}
		XProcessingInstruction xprocessingInstruction = xobject_0 as XProcessingInstruction;
		if (xprocessingInstruction != null)
		{
			return new GClass53(xprocessingInstruction);
		}
		XText xtext = xobject_0 as XText;
		if (xtext != null)
		{
			return new GClass46(xtext);
		}
		XComment xcomment = xobject_0 as XComment;
		if (xcomment != null)
		{
			return new GClass51(xcomment);
		}
		XAttribute xattribute = xobject_0 as XAttribute;
		if (xattribute != null)
		{
			return new GClass52(xattribute);
		}
		XDocumentType xdocumentType = xobject_0 as XDocumentType;
		if (xdocumentType != null)
		{
			return new GClass45(xdocumentType);
		}
		return new GClass44(xobject_0);
	}

	// Token: 0x06000329 RID: 809 RVA: 0x00007817 File Offset: 0x00005A17
	public override GInterface17 Method11617(GInterface17 ginterface17_0)
	{
		this.Method6993().Add(ginterface17_0.GetXmlNode5349_6752());
		this.list2 = null;
		return ginterface17_0;
	}

	// Token: 0x04000362 RID: 866
	[GAttribute17(new byte[]
	{
		2,
		1
	})]
	private List<GInterface17> list2;
}
