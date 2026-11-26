using System;
using System.Xml;

// Token: 0x0200011E RID: 286
[GAttribute17(0)]
[GAttribute18(2)]
public sealed class GClass161 : GClass159, GInterface15, GInterface17
{
	// Token: 0x06000A56 RID: 2646 RVA: 0x0000CD4B File Offset: 0x0000AF4B
	[GAttribute18(1)]
	public GClass161(XmlDeclaration xmlDeclaration_0) : base(xmlDeclaration_0)
	{
		this.xmlDeclaration2 = xmlDeclaration_0;
	}

	// Token: 0x06000A57 RID: 2647 RVA: 0x0000CD5B File Offset: 0x0000AF5B
	public string Method11619()
	{
		return this.xmlDeclaration2.Version;
	}

	// Token: 0x06000A58 RID: 2648 RVA: 0x0000CD68 File Offset: 0x0000AF68
	public string Method11620()
	{
		return this.xmlDeclaration2.Encoding;
	}

	// Token: 0x06000A59 RID: 2649 RVA: 0x0000CD75 File Offset: 0x0000AF75
	public void Method11621(string string_0)
	{
		this.xmlDeclaration2.Encoding = string_0;
	}

	// Token: 0x06000A5A RID: 2650 RVA: 0x0000CD83 File Offset: 0x0000AF83
	public string Method11622()
	{
		return this.xmlDeclaration2.Standalone;
	}

	// Token: 0x06000A5B RID: 2651 RVA: 0x0000CD90 File Offset: 0x0000AF90
	public void Method11623(string string_0)
	{
		this.xmlDeclaration2.Standalone = string_0;
	}

	// Token: 0x0400051D RID: 1309
	[GAttribute17(1)]
	private readonly XmlDeclaration xmlDeclaration2;
}
