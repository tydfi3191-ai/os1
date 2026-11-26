using System;
using System.Runtime.InteropServices;

// Token: 0x02000146 RID: 326
[ComVisible(false)]
public sealed class GClass150
{
	// Token: 0x06000B3D RID: 2877 RVA: 0x0000D5C3 File Offset: 0x0000B7C3
	public GClass150()
	{
		this.SetFlag3606_4589(true);
	}

	// Token: 0x06000B3E RID: 2878 RVA: 0x0000D5D2 File Offset: 0x0000B7D2
	static GClass150()
	{
		GClass150 gclass = new GClass150();
		gclass.SetFlag3606_4589(false);
		GClass150._recoveredType08253605 = gclass;
	}

	// Token: 0x06000B3F RID: 2879 RVA: 0x0000D5E5 File Offset: 0x0000B7E5
	public bool GetFlag3606_4588()
	{
		return this.flag2;
	}

	// Token: 0x06000B40 RID: 2880 RVA: 0x0000D5ED File Offset: 0x0000B7ED
	public void SetFlag3606_4589(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x0400058B RID: 1419
	[GAttribute17(1)]
	internal static readonly GClass150 _recoveredType08253605;

	// Token: 0x0400058C RID: 1420
	private bool flag2;
}
