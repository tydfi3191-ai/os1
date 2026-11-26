using System;

// Token: 0x0200035B RID: 859
[AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = false)]
[GAttribute11]
public sealed class GAttribute18 : Attribute
{
	// Token: 0x06001A85 RID: 6789 RVA: 0x00016FFC File Offset: 0x000151FC
	public GAttribute18(byte byte_0)
	{
		this.flag = byte_0;
	}

	// Token: 0x04000CA2 RID: 3234
	public readonly byte flag;
}
