using System;

// Token: 0x020001B1 RID: 433
public sealed class GClass214 : GClass211
{
	// Token: 0x06000DE7 RID: 3559 RVA: 0x0000F2EE File Offset: 0x0000D4EE
	public GClass214(object object_0, bool bool_0) : base(object_0, GEnum39.String)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x06000DE8 RID: 3560 RVA: 0x0000F2FF File Offset: 0x0000D4FF
	public int GetNumber9323_11836()
	{
		return this.number3;
	}

	// Token: 0x06000DE9 RID: 3561 RVA: 0x0000F307 File Offset: 0x0000D507
	public void SetNumber9323_11837(int int_0)
	{
		this.number3 = int_0;
	}

	// Token: 0x06000DEA RID: 3562 RVA: 0x0000F310 File Offset: 0x0000D510
	public bool GetFlag9324_11838()
	{
		return this.flag2;
	}

	// Token: 0x040006D3 RID: 1747
	private int number3;

	// Token: 0x040006D4 RID: 1748
	private readonly bool flag2;
}
