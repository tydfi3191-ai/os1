using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x0200018D RID: 397
[GAttribute18(1)]
[GAttribute17(0)]
[ComVisible(false)]
public sealed class GClass198 : GInterface13
{
	// Token: 0x06000CC0 RID: 3264 RVA: 0x0000E344 File Offset: 0x0000C544
	public GClass198(object object_0)
	{
		GClass228.Method12216(object_0, "attributeProvider");
		this.value2 = object_0;
	}

	// Token: 0x06000CC1 RID: 3265 RVA: 0x0000E35E File Offset: 0x0000C55E
	public IList<Attribute> Method98162(bool bool_0)
	{
		return GClass279.Method3913(this.value2, null, bool_0);
	}

	// Token: 0x06000CC2 RID: 3266 RVA: 0x0000E36D File Offset: 0x0000C56D
	public IList<Attribute> Method98162(Type type_0, bool bool_0)
	{
		return GClass279.Method3913(this.value2, type_0, bool_0);
	}

	// Token: 0x0400063F RID: 1599
	private readonly object value2;
}
