using System;
using System.Xml;
using System.Xml.Linq;

// Token: 0x02000095 RID: 149
[GAttribute18(2)]
[GAttribute17(0)]
public sealed class GClass50 : GClass44, GInterface15, GInterface17
{
	// Token: 0x1700001B RID: 27
	// (get) Token: 0x0600032A RID: 810 RVA: 0x00007832 File Offset: 0x00005A32
	[GAttribute17(1)]
	internal XDeclaration XDeclaration9195
	{
		[GAttribute18(1)]
		get
		{
			return this.xDeclaration2;
		}
	}

	// Token: 0x0600032B RID: 811 RVA: 0x0000783A File Offset: 0x00005A3A
	[GAttribute18(1)]
	public GClass50(XDeclaration xdeclaration_0) : base(null)
	{
		this.xDeclaration2 = xdeclaration_0;
	}

	// Token: 0x0600032C RID: 812 RVA: 0x0000784A File Offset: 0x00005A4A
	public override XmlNodeType GetXmlDeclaration_11618()
	{
		return XmlNodeType.XmlDeclaration;
	}

	// Token: 0x0600032D RID: 813 RVA: 0x0000784E File Offset: 0x00005A4E
	public string Method11619()
	{
		return this.XDeclaration9195.Version;
	}

	// Token: 0x0600032E RID: 814 RVA: 0x0000785B File Offset: 0x00005A5B
	public string Method11620()
	{
		return this.XDeclaration9195.Encoding;
	}

	// Token: 0x0600032F RID: 815 RVA: 0x00007868 File Offset: 0x00005A68
	public void Method11621(string string_0)
	{
		this.XDeclaration9195.Encoding = string_0;
	}

	// Token: 0x06000330 RID: 816 RVA: 0x00007876 File Offset: 0x00005A76
	public string Method11622()
	{
		return this.XDeclaration9195.Standalone;
	}

	// Token: 0x06000331 RID: 817 RVA: 0x00007883 File Offset: 0x00005A83
	public void Method11623(string string_0)
	{
		this.XDeclaration9195.Standalone = string_0;
	}

	// Token: 0x04000363 RID: 867
	[GAttribute17(1)]
	private readonly XDeclaration xDeclaration2;
}
