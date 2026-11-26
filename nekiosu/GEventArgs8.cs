using System;
using System.Runtime.InteropServices;

// Token: 0x02000323 RID: 803
[ComVisible(false)]
public sealed class GEventArgs8 : EventArgs
{
	// Token: 0x06001836 RID: 6198 RVA: 0x0001552B File Offset: 0x0001372B
	public GEventArgs8(string string_0, Exception exception_0)
	{
		this.text2 = string_0;
		this.exception2 = exception_0;
		this.flag2 = true;
	}

	// Token: 0x06001837 RID: 6199 RVA: 0x00015548 File Offset: 0x00013748
	public string GetText9990_12765()
	{
		return this.text2;
	}

	// Token: 0x06001838 RID: 6200 RVA: 0x00015550 File Offset: 0x00013750
	public Exception GetException9991_12766()
	{
		return this.exception2;
	}

	// Token: 0x06001839 RID: 6201 RVA: 0x00015558 File Offset: 0x00013758
	public bool GetFlag9992_12767()
	{
		return this.flag2;
	}

	// Token: 0x0600183A RID: 6202 RVA: 0x00015560 File Offset: 0x00013760
	public void SetFlag9992_12768(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x04000B57 RID: 2903
	private string text2;

	// Token: 0x04000B58 RID: 2904
	private Exception exception2;

	// Token: 0x04000B59 RID: 2905
	private bool flag2;
}
