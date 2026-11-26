using System;
using System.Xml.Linq;

// Token: 0x02000096 RID: 150
[GAttribute17(0)]
[GAttribute18(2)]
public sealed class GClass51 : GClass44
{
	// Token: 0x1700001C RID: 28
	// (get) Token: 0x06000332 RID: 818 RVA: 0x00007891 File Offset: 0x00005A91
	[GAttribute17(1)]
	private XComment XComment9652
	{
		[GAttribute18(1)]
		get
		{
			return (XComment)base.GetXmlNode5349_6752();
		}
	}

	// Token: 0x06000333 RID: 819 RVA: 0x0000778B File Offset: 0x0000598B
	[GAttribute18(1)]
	public GClass51(XComment xcomment_0) : base(xcomment_0)
	{
	}

	// Token: 0x06000334 RID: 820 RVA: 0x0000789E File Offset: 0x00005A9E
	public override string Method13406()
	{
		return this.XComment9652.Value;
	}

	// Token: 0x06000335 RID: 821 RVA: 0x000078AB File Offset: 0x00005AAB
	public override void Method13407(string string_0)
	{
		this.XComment9652.Value = (string_0 ?? string.Empty);
	}

	// Token: 0x06000336 RID: 822 RVA: 0x000078C2 File Offset: 0x00005AC2
	public override GInterface17 Method13410()
	{
		if (this.XComment9652.Parent == null)
		{
			return null;
		}
		return GClass47.Method6996(this.XComment9652.Parent);
	}
}
