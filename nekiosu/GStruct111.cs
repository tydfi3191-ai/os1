using System;
using System.Runtime.InteropServices;

// Token: 0x020003A7 RID: 935
[GAttribute9]
[ComVisible(false)]
[Serializable]
public struct GStruct111
{
	// Token: 0x06001CCC RID: 7372 RVA: 0x000185B2 File Offset: 0x000167B2
	public override string ToString()
	{
		return string.Format("{{X={0}, Y={1}}}", this.X, this.Y);
	}

	// Token: 0x04000E5D RID: 3677
	[GAttribute8]
	public float X;

	// Token: 0x04000E5E RID: 3678
	[GAttribute8]
	public float Y;
}
