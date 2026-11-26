using System;
using System.Xml;

// Token: 0x020000B0 RID: 176
[GAttribute17(0)]
[GAttribute18(1)]
public sealed class GClass160 : GClass159, GInterface7, GInterface17
{
	// Token: 0x17000028 RID: 40
	// (get) Token: 0x06000465 RID: 1125 RVA: 0x000084F3 File Offset: 0x000066F3
	[GAttribute17(2)]
	public GInterface14 RecoveredType15909193
	{
		[GAttribute18(2)]
		get
		{
			if (this.document.DocumentElement == null)
			{
				return null;
			}
			return new GClass162(this.document.DocumentElement);
		}
	}

	// Token: 0x06000466 RID: 1126 RVA: 0x00008514 File Offset: 0x00006714
	public GClass160(XmlDocument xmlDocument_0) : base(xmlDocument_0)
	{
		this.document = xmlDocument_0;
	}

	// Token: 0x06000467 RID: 1127 RVA: 0x00008524 File Offset: 0x00006724
	public GInterface17 CreateComment([GAttribute17(2)] string string_0)
	{
		return new GClass159(this.document.CreateComment(string_0));
	}

	// Token: 0x06000468 RID: 1128 RVA: 0x00008537 File Offset: 0x00006737
	public GInterface17 CreateTextNode([GAttribute17(2)] string string_0)
	{
		return new GClass159(this.document.CreateTextNode(string_0));
	}

	// Token: 0x06000469 RID: 1129 RVA: 0x0000854A File Offset: 0x0000674A
	public GInterface17 CreateCDataSection([GAttribute17(2)] string string_0)
	{
		return new GClass159(this.document.CreateCDataSection(string_0));
	}

	// Token: 0x0600046A RID: 1130 RVA: 0x0000855D File Offset: 0x0000675D
	public GInterface17 CreateWhitespace([GAttribute17(2)] string string_0)
	{
		return new GClass159(this.document.CreateWhitespace(string_0));
	}

	// Token: 0x0600046B RID: 1131 RVA: 0x00008570 File Offset: 0x00006770
	public GInterface17 CreateSignificantWhitespace([GAttribute17(2)] string string_0)
	{
		return new GClass159(this.document.CreateSignificantWhitespace(string_0));
	}

	// Token: 0x0600046C RID: 1132 RVA: 0x00008583 File Offset: 0x00006783
	public GInterface17 CreateXmlDeclaration(string string_0, [GAttribute17(2)] string string_1, [GAttribute17(2)] string string_2)
	{
		return new GClass161(this.document.CreateXmlDeclaration(string_0, string_1, string_2));
	}

	// Token: 0x0600046D RID: 1133 RVA: 0x00008598 File Offset: 0x00006798
	[GAttribute18(2)]
	[return: GAttribute17(1)]
	public GInterface17 CreateXmlDocumentType([GAttribute17(1)] string string_0, string string_1, string string_2, string string_3)
	{
		return new GClass163(this.document.CreateDocumentType(string_0, string_1, string_2, null));
	}

	// Token: 0x0600046E RID: 1134 RVA: 0x000085AE File Offset: 0x000067AE
	public GInterface17 CreateProcessingInstruction(string string_0, string string_1)
	{
		return new GClass159(this.document.CreateProcessingInstruction(string_0, string_1));
	}

	// Token: 0x0600046F RID: 1135 RVA: 0x000085C2 File Offset: 0x000067C2
	public GInterface14 Method116132(string string_0)
	{
		return new GClass162(this.document.CreateElement(string_0));
	}

	// Token: 0x06000470 RID: 1136 RVA: 0x000085D5 File Offset: 0x000067D5
	public GInterface14 Method116132(string string_0, string string_1)
	{
		return new GClass162(this.document.CreateElement(string_0, string_1));
	}

	// Token: 0x06000471 RID: 1137 RVA: 0x000085E9 File Offset: 0x000067E9
	public GInterface17 Method116152(string string_0, [GAttribute17(2)] string string_1)
	{
		GClass159 gclass = new GClass159(this.document.CreateAttribute(string_0));
		gclass.Method13407(string_1);
		return gclass;
	}

	// Token: 0x06000472 RID: 1138 RVA: 0x00008603 File Offset: 0x00006803
	public GInterface17 Method116152(string string_0, [GAttribute17(2)] string string_1, [GAttribute17(2)] string string_2)
	{
		GClass159 gclass = new GClass159(this.document.CreateAttribute(string_0, string_1));
		gclass.Method13407(string_2);
		return gclass;
	}

	// Token: 0x040003C1 RID: 961
	private readonly XmlDocument document;
}
