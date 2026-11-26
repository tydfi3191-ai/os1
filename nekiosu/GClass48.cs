using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

// Token: 0x02000091 RID: 145
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass48 : GClass47, GInterface7, GInterface17
{
	// Token: 0x17000018 RID: 24
	// (get) Token: 0x06000306 RID: 774 RVA: 0x00007637 File Offset: 0x00005837
	[GAttribute17(2)]
	public GInterface14 RecoveredType15909193
	{
		[GAttribute18(2)]
		get
		{
			if (this.GetXDocument().Root == null)
			{
				return null;
			}
			return new GClass49(this.GetXDocument().Root);
		}
	}

	// Token: 0x06000307 RID: 775 RVA: 0x00007658 File Offset: 0x00005858
	public GClass48(XDocument xdocument_0) : base(xdocument_0)
	{
	}

	// Token: 0x06000308 RID: 776 RVA: 0x00007661 File Offset: 0x00005861
	private XDocument GetXDocument()
	{
		return (XDocument)base.GetXmlNode5349_6752();
	}

	// Token: 0x06000309 RID: 777 RVA: 0x000414E8 File Offset: 0x0003F6E8
	public override List<GInterface17> Method11603()
	{
		List<GInterface17> list = base.Method11603();
		if (this.GetXDocument().Declaration != null && (list.Count == 0 || list[0].GetXmlDeclaration_11618() != XmlNodeType.XmlDeclaration))
		{
			list.Insert(0, new GClass50(this.GetXDocument().Declaration));
		}
		return list;
	}

	// Token: 0x0600030A RID: 778 RVA: 0x0000766E File Offset: 0x0000586E
	protected override bool Method11604()
	{
		return base.Method11604() || this.GetXDocument().Declaration != null;
	}

	// Token: 0x0600030B RID: 779 RVA: 0x00007688 File Offset: 0x00005888
	public GInterface17 CreateComment([GAttribute17(2)] string string_0)
	{
		return new GClass44(new XComment(string_0));
	}

	// Token: 0x0600030C RID: 780 RVA: 0x00007695 File Offset: 0x00005895
	public GInterface17 CreateTextNode([GAttribute17(2)] string string_0)
	{
		return new GClass44(new XText(string_0));
	}

	// Token: 0x0600030D RID: 781 RVA: 0x000076A2 File Offset: 0x000058A2
	public GInterface17 CreateCDataSection([GAttribute17(2)] string string_0)
	{
		return new GClass44(new XCData(string_0));
	}

	// Token: 0x0600030E RID: 782 RVA: 0x00007695 File Offset: 0x00005895
	public GInterface17 CreateWhitespace([GAttribute17(2)] string string_0)
	{
		return new GClass44(new XText(string_0));
	}

	// Token: 0x0600030F RID: 783 RVA: 0x00007695 File Offset: 0x00005895
	public GInterface17 CreateSignificantWhitespace([GAttribute17(2)] string string_0)
	{
		return new GClass44(new XText(string_0));
	}

	// Token: 0x06000310 RID: 784 RVA: 0x000076AF File Offset: 0x000058AF
	public GInterface17 CreateXmlDeclaration(string string_0, [GAttribute17(2)] string string_1, [GAttribute17(2)] string string_2)
	{
		return new GClass50(new XDeclaration(string_0, string_1, string_2));
	}

	// Token: 0x06000311 RID: 785 RVA: 0x000076BE File Offset: 0x000058BE
	[GAttribute18(2)]
	[return: GAttribute17(1)]
	public GInterface17 CreateXmlDocumentType([GAttribute17(1)] string string_0, string string_1, string string_2, string string_3)
	{
		return new GClass45(new XDocumentType(string_0, string_1, string_2, string_3));
	}

	// Token: 0x06000312 RID: 786 RVA: 0x000076CF File Offset: 0x000058CF
	public GInterface17 CreateProcessingInstruction(string string_0, string string_1)
	{
		return new GClass53(new XProcessingInstruction(string_0, string_1));
	}

	// Token: 0x06000313 RID: 787 RVA: 0x000076DD File Offset: 0x000058DD
	public GInterface14 Method116132(string string_0)
	{
		return new GClass49(new XElement(string_0));
	}

	// Token: 0x06000314 RID: 788 RVA: 0x000076EF File Offset: 0x000058EF
	public GInterface14 Method116132(string string_0, string string_1)
	{
		return new GClass49(new XElement(XName.Get(GClass221.Method11633(string_0), string_1)));
	}

	// Token: 0x06000315 RID: 789 RVA: 0x00007707 File Offset: 0x00005907
	public GInterface17 Method116152(string string_0, string string_1)
	{
		return new GClass52(new XAttribute(string_0, string_1));
	}

	// Token: 0x06000316 RID: 790 RVA: 0x0000771A File Offset: 0x0000591A
	public GInterface17 Method116152(string string_0, string string_1, string string_2)
	{
		return new GClass52(new XAttribute(XName.Get(GClass221.Method11633(string_0), string_1), string_2));
	}

	// Token: 0x06000317 RID: 791 RVA: 0x0004153C File Offset: 0x0003F73C
	public override GInterface17 Method11617(GInterface17 ginterface17_0)
	{
		GClass50 gclass = ginterface17_0 as GClass50;
		if (gclass != null)
		{
			this.GetXDocument().Declaration = gclass.XDeclaration9195;
			return gclass;
		}
		return base.Method11617(ginterface17_0);
	}
}
