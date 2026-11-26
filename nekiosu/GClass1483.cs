using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000B3D RID: 2877
[ComVisible(false)]
public sealed class GClass1483 : GInterface46
{
	// Token: 0x06004F6E RID: 20334 RVA: 0x0003743C File Offset: 0x0003563C
	public GClass1483(string string_1)
	{
		this.string_0 = string_1;
	}

	// Token: 0x06004F6F RID: 20335 RVA: 0x0003744B File Offset: 0x0003564B
	public Stream OpenStream()
	{
		return File.Open(this.string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
	}

	// Token: 0x04003B6C RID: 15212
	private string string_0;
}
