using System;
using System.Runtime.InteropServices;

// Token: 0x020000F5 RID: 245
[ComVisible(false)]
public abstract class GClass482 : GClass470
{
	// Token: 0x06000874 RID: 2164 RVA: 0x00050968 File Offset: 0x0004EB68
	[GAttribute18(1)]
	public override bool CanConvert(Type type_0)
	{
		return type_0 == typeof(DateTime) || type_0 == typeof(DateTime?) || type_0 == typeof(DateTimeOffset) || type_0 == typeof(DateTimeOffset?);
	}
}
