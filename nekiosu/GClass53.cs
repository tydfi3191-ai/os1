using System;
using System.Xml.Linq;

// Token: 0x0200020B RID: 523
[GAttribute17(0)]
[GAttribute18(2)]
public sealed class GClass53 : GClass44
{
	// Token: 0x170000DB RID: 219
	// (get) Token: 0x0600107D RID: 4221 RVA: 0x00010DEF File Offset: 0x0000EFEF
	[GAttribute17(1)]
	private XProcessingInstruction ProcessingInstruction
	{
		[GAttribute18(1)]
		get
		{
			return (XProcessingInstruction)base.GetXmlNode5349_6752();
		}
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x0000778B File Offset: 0x0000598B
	[GAttribute18(1)]
	public GClass53(XProcessingInstruction xprocessingInstruction_0) : base(xprocessingInstruction_0)
	{
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x00010DFC File Offset: 0x0000EFFC
	public override string Method13408()
	{
		return this.ProcessingInstruction.Target;
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x00010E09 File Offset: 0x0000F009
	public override string Method13406()
	{
		return this.ProcessingInstruction.Data;
	}

	// Token: 0x06001081 RID: 4225 RVA: 0x00010E16 File Offset: 0x0000F016
	public override void Method13407(string string_0)
	{
		this.ProcessingInstruction.Data = (string_0 ?? string.Empty);
	}
}
