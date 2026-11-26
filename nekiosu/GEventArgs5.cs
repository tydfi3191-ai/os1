using System;
using System.Runtime.InteropServices;

// Token: 0x0200031C RID: 796
[ComVisible(false)]
public class GEventArgs5 : EventArgs
{
	// Token: 0x06001800 RID: 6144 RVA: 0x0001529F File Offset: 0x0001349F
	public GEventArgs5(string string_0)
	{
		this.text2 = string_0;
	}

	// Token: 0x06001801 RID: 6145 RVA: 0x000152B5 File Offset: 0x000134B5
	public string GetText9562_12245()
	{
		return this.text2;
	}

	// Token: 0x06001802 RID: 6146 RVA: 0x000152BD File Offset: 0x000134BD
	public bool GetFlag9563_12246()
	{
		return this.flag3;
	}

	// Token: 0x06001803 RID: 6147 RVA: 0x000152C5 File Offset: 0x000134C5
	public void SetFlag9563_12247(bool bool_0)
	{
		this.flag3 = bool_0;
	}

	// Token: 0x04000B34 RID: 2868
	private string text2;

	// Token: 0x04000B35 RID: 2869
	private bool flag3 = true;
}
