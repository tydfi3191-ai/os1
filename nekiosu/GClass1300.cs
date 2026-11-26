using System;
using System.Runtime.InteropServices;

// Token: 0x020009B6 RID: 2486
[ComVisible(false)]
public class GClass1300<TItem> : GClass1298
{
	// Token: 0x060045BC RID: 17852 RVA: 0x00031A54 File Offset: 0x0002FC54
	public GClass1300(string string_0, params object[] object_0) : base(string_0, object_0)
	{
	}

	// Token: 0x060045BD RID: 17853 RVA: 0x00031A5E File Offset: 0x0002FC5E
	public TItem method_26()
	{
		return GClass67.Method5245<TItem>(base.method_11());
	}
}
