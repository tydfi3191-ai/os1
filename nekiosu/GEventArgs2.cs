using System;
using System.Runtime.InteropServices;

// Token: 0x020002B3 RID: 691
[ComVisible(false)]
public sealed class GEventArgs2 : EventArgs
{
	// Token: 0x060014EC RID: 5356 RVA: 0x000134CB File Offset: 0x000116CB
	public GEventArgs2(GClass469 gclass469_0)
	{
		this.wiimoteState2 = gclass469_0;
	}

	// Token: 0x040009D7 RID: 2519
	public GClass469 wiimoteState2;
}
