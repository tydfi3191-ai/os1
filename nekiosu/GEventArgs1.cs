using System;
using System.Runtime.InteropServices;

// Token: 0x020001A9 RID: 425
[GAttribute17(0)]
[GAttribute18(1)]
[ComVisible(false)]
public sealed class GEventArgs1 : EventArgs
{
	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x06000DCF RID: 3535 RVA: 0x0000F296 File Offset: 0x0000D496
	[GAttribute17(2)]
	public object Value8694
	{
		[GAttribute18(2)]
		get
		{
			return this.value2;
		}
	}

	// Token: 0x06000DD0 RID: 3536 RVA: 0x0000F29E File Offset: 0x0000D49E
	public GEventArgs1([GAttribute17(2)] object object_0, GClass489 gclass489_0)
	{
		this.value2 = object_0;
		this.errorContext2 = gclass489_0;
	}

	// Token: 0x06000DD1 RID: 3537 RVA: 0x0000F2B4 File Offset: 0x0000D4B4
	public GClass489 GetErrorContext8693_11023()
	{
		return this.errorContext2;
	}

	// Token: 0x040006A3 RID: 1699
	[GAttribute17(2)]
	private readonly object value2;

	// Token: 0x040006A4 RID: 1700
	private readonly GClass489 errorContext2;
}
