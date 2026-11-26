using System;

// Token: 0x02000A8D RID: 2701
public sealed class GClass1427<TItem> : GClass1426<TItem> where TItem : struct, IEquatable<TItem>
{
	// Token: 0x06004AE6 RID: 19174 RVA: 0x00034368 File Offset: 0x00032568
	public GClass1427(int int_7, int int_8) : base(int_7, int_8)
	{
	}

	// Token: 0x06004AE7 RID: 19175 RVA: 0x00034372 File Offset: 0x00032572
	protected override GClass1429<TItem> CreateBuffer()
	{
		return new GClass1430<TItem>(base.method_0(), 35048);
	}
}
