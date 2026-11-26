using System;

// Token: 0x02000163 RID: 355
[GAttribute17(0)]
[GAttribute18(2)]
public sealed class GClass170
{
	// Token: 0x06000C24 RID: 3108 RVA: 0x0000DE49 File Offset: 0x0000C049
	public GClass170(object object_0, [GAttribute17(new byte[]
	{
		1,
		2,
		1
	})] GDelegate44<object, object> gdelegate44_0)
	{
		this.value2 = object_0;
		this._recoveredType06226031 = gdelegate44_0;
	}

	// Token: 0x06000C25 RID: 3109 RVA: 0x0000DE5F File Offset: 0x0000C05F
	[GAttribute18(1)]
	public object Method7766(object[] object_0)
	{
		return this._recoveredType06226031(this.value2, object_0);
	}

	// Token: 0x040005F3 RID: 1523
	private readonly object value2;

	// Token: 0x040005F4 RID: 1524
	[GAttribute17(new byte[]
	{
		1,
		2,
		1
	})]
	private readonly GDelegate44<object, object> _recoveredType06226031;
}
