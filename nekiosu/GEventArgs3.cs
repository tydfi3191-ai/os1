using System;
using System.Runtime.InteropServices;

// Token: 0x020002B5 RID: 693
[ComVisible(false)]
public sealed class GEventArgs3 : EventArgs
{
	// Token: 0x060014EE RID: 5358 RVA: 0x000134DA File Offset: 0x000116DA
	public GEventArgs3(GEnum105 genum105_0, bool bool_0)
	{
		this.extensionType2 = genum105_0;
		this.flag2 = bool_0;
	}

	// Token: 0x040009D8 RID: 2520
	public GEnum105 extensionType2;

	// Token: 0x040009D9 RID: 2521
	public bool flag2;
}
