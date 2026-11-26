using System;
using System.Runtime.InteropServices;

// Token: 0x020003A5 RID: 933
[GAttribute9]
[ComVisible(false)]
[Serializable]
public struct GStruct109
{
	// Token: 0x06001CCA RID: 7370 RVA: 0x00018558 File Offset: 0x00016758
	public override string ToString()
	{
		return string.Format("{{X={0}, Y={1}, Z={2}}}", this.X, this.Y, this.Z);
	}

	// Token: 0x04000E57 RID: 3671
	[GAttribute8]
	public int X;

	// Token: 0x04000E58 RID: 3672
	[GAttribute8]
	public int Y;

	// Token: 0x04000E59 RID: 3673
	[GAttribute8]
	public int Z;
}
