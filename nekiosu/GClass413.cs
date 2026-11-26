using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020002E2 RID: 738
[ComVisible(false)]
public sealed class GClass413 : GInterface42
{
	// Token: 0x06001615 RID: 5653 RVA: 0x000779A0 File Offset: 0x00075BA0
	public Stream Method2040(GClass443 gclass443_0, string string_0)
	{
		Stream result = null;
		if (string_0 != null)
		{
			result = File.Open(string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		}
		return result;
	}
}
