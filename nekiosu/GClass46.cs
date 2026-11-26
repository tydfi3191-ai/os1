using System;
using System.Xml.Linq;

// Token: 0x02000093 RID: 147
[GAttribute18(2)]
[GAttribute17(0)]
public sealed class GClass46 : GClass44
{
	// Token: 0x1700001A RID: 26
	// (get) Token: 0x0600031E RID: 798 RVA: 0x0000777E File Offset: 0x0000597E
	[GAttribute17(1)]
	private XText XText4723
	{
		[GAttribute18(1)]
		get
		{
			return (XText)base.GetXmlNode5349_6752();
		}
	}

	// Token: 0x0600031F RID: 799 RVA: 0x0000778B File Offset: 0x0000598B
	[GAttribute18(1)]
	public GClass46(XText xtext_0) : base(xtext_0)
	{
	}

	// Token: 0x06000320 RID: 800 RVA: 0x00007794 File Offset: 0x00005994
	public override string Method13406()
	{
		return this.XText4723.Value;
	}

	// Token: 0x06000321 RID: 801 RVA: 0x000077A1 File Offset: 0x000059A1
	public override void Method13407(string string_0)
	{
		this.XText4723.Value = (string_0 ?? string.Empty);
	}

	// Token: 0x06000322 RID: 802 RVA: 0x000077B8 File Offset: 0x000059B8
	public override GInterface17 Method13410()
	{
		if (this.XText4723.Parent == null)
		{
			return null;
		}
		return GClass47.Method6996(this.XText4723.Parent);
	}
}
