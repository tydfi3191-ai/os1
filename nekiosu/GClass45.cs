using System;
using System.Xml.Linq;

// Token: 0x02000092 RID: 146
[GAttribute18(2)]
[GAttribute17(0)]
public sealed class GClass45 : GClass44, GInterface10, GInterface17
{
	// Token: 0x17000019 RID: 25
	// (get) Token: 0x06000318 RID: 792 RVA: 0x00007733 File Offset: 0x00005933
	[GAttribute17(1)]
	public string Text3100
	{
		[GAttribute18(1)]
		get
		{
			return this.xDocumentType2.Name;
		}
	}

	// Token: 0x06000319 RID: 793 RVA: 0x00007740 File Offset: 0x00005940
	[GAttribute18(1)]
	public GClass45(XDocumentType xdocumentType_0) : base(xdocumentType_0)
	{
		this.xDocumentType2 = xdocumentType_0;
	}

	// Token: 0x0600031A RID: 794 RVA: 0x00007750 File Offset: 0x00005950
	public string Method4004()
	{
		return this.xDocumentType2.SystemId;
	}

	// Token: 0x0600031B RID: 795 RVA: 0x0000775D File Offset: 0x0000595D
	public string Method4005()
	{
		return this.xDocumentType2.PublicId;
	}

	// Token: 0x0600031C RID: 796 RVA: 0x0000776A File Offset: 0x0000596A
	public string Method4006()
	{
		return this.xDocumentType2.InternalSubset;
	}

	// Token: 0x0600031D RID: 797 RVA: 0x00007777 File Offset: 0x00005977
	public override string Method13408()
	{
		return "DOCTYPE";
	}

	// Token: 0x04000361 RID: 865
	[GAttribute17(1)]
	private readonly XDocumentType xDocumentType2;
}
