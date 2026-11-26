using System;

// Token: 0x02000162 RID: 354
public class GClass211 : GClass207
{
	// Token: 0x06000C21 RID: 3105 RVA: 0x0000DE23 File Offset: 0x0000C023
	public GClass211(object object_0, GEnum39 genum39_0)
	{
		this.value2 = object_0;
		this._recoveredType12356028 = genum39_0;
	}

	// Token: 0x06000C22 RID: 3106 RVA: 0x0000DE39 File Offset: 0x0000C039
	public object GetValue6027_7763()
	{
		return this.value2;
	}

	// Token: 0x06000C23 RID: 3107 RVA: 0x0000DE41 File Offset: 0x0000C041
	public override GEnum39 GetRegex_12135()
	{
		return this._recoveredType12356028;
	}

	// Token: 0x040005F1 RID: 1521
	private readonly object value2;

	// Token: 0x040005F2 RID: 1522
	private readonly GEnum39 _recoveredType12356028;
}
