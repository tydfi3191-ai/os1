using System;
using System.Runtime.CompilerServices;

// Token: 0x02000090 RID: 144
public sealed class GClass208 : GClass207
{
	// Token: 0x06000303 RID: 771 RVA: 0x00007607 File Offset: 0x00005807
	private GClass208(GEnum39 genum39_0)
	{
		this.tokenType = genum39_0;
	}

	// Token: 0x06000304 RID: 772 RVA: 0x00007616 File Offset: 0x00005816
	[CompilerGenerated]
	public override GEnum39 GetRegex_12135()
	{
		return this.tokenType;
	}

	// Token: 0x0400035E RID: 862
	public static readonly GClass207 NullValue = new GClass208(GEnum39.Null);

	// Token: 0x0400035F RID: 863
	public static readonly GClass207 UndefinedValue = new GClass208(GEnum39.Undefined);

	// Token: 0x04000360 RID: 864
	private readonly GEnum39 tokenType;
}
