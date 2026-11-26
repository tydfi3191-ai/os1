using System;
using System.Runtime.InteropServices;

// Token: 0x020002FB RID: 763
[ComVisible(false)]
public sealed class GEventArgs6 : GEventArgs5
{
	// Token: 0x060016EA RID: 5866 RVA: 0x00014816 File Offset: 0x00012A16
	public GEventArgs6(string string_0, bool bool_0) : base(string_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x060016EB RID: 5867 RVA: 0x00014826 File Offset: 0x00012A26
	public bool GetFlag6029_7765()
	{
		return this.flag2;
	}

	// Token: 0x04000ACF RID: 2767
	private bool flag2;
}
