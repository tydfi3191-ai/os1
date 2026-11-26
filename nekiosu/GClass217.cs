using System;

// Token: 0x020001A0 RID: 416
[GAttribute18(1)]
[GAttribute17(0)]
public sealed class GClass217
{
	// Token: 0x06000D8E RID: 3470 RVA: 0x0000EDFA File Offset: 0x0000CFFA
	public GClass217(Type type_0, GEnum50 genum50_0)
	{
		this.type2 = type_0;
		this._recoveredType20618318 = genum50_0;
	}

	// Token: 0x06000D8F RID: 3471 RVA: 0x0000EE10 File Offset: 0x0000D010
	public Type GetType8317_10684()
	{
		return this.type2;
	}

	// Token: 0x06000D90 RID: 3472 RVA: 0x0000EE18 File Offset: 0x0000D018
	public GEnum50 GetRecoveredType20618318_10685()
	{
		return this._recoveredType20618318;
	}

	// Token: 0x04000679 RID: 1657
	private readonly Type type2;

	// Token: 0x0400067A RID: 1658
	private readonly GEnum50 _recoveredType20618318;
}
