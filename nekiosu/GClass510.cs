using System;
using System.Runtime.InteropServices;

// Token: 0x020003C6 RID: 966
[ComVisible(false)]
[StructLayout(LayoutKind.Sequential)]
public sealed class GClass510
{
	// Token: 0x06001ECD RID: 7885 RVA: 0x0001966F File Offset: 0x0001786F
	public GClass510()
	{
		this.name = string.Empty;
		this.exts = string.Empty;
	}

	// Token: 0x06001ECE RID: 7886 RVA: 0x0001968D File Offset: 0x0001788D
	public GClass510(string string_0, string string_1, GEnum110 genum110_0)
	{
		this.name = string.Empty;
		this.exts = string.Empty;
		this.ctype = genum110_0;
		this.name = string_0;
		this.exts = string_1;
	}

	// Token: 0x06001ECF RID: 7887 RVA: 0x000196C0 File Offset: 0x000178C0
	public override string ToString()
	{
		return string.Format("{0}|{1}", this.name, this.exts);
	}

	// Token: 0x04000F37 RID: 3895
	public GEnum110 ctype;

	// Token: 0x04000F38 RID: 3896
	[MarshalAs(UnmanagedType.LPStr)]
	public string name;

	// Token: 0x04000F39 RID: 3897
	[MarshalAs(UnmanagedType.LPStr)]
	public string exts;
}
