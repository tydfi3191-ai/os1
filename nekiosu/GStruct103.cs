using System;
using System.Runtime.InteropServices;

// Token: 0x0200039F RID: 927
[GAttribute9]
[ComVisible(false)]
[Serializable]
public struct GStruct103
{
	// Token: 0x06001CC8 RID: 7368 RVA: 0x00018509 File Offset: 0x00016709
	public override string ToString()
	{
		return string.Format("{{{0}, Size={1}, Found={2}}}", this.Position, this.Size, this.Found);
	}

	// Token: 0x04000E3C RID: 3644
	[GAttribute8]
	public GStruct108 RawPosition;

	// Token: 0x04000E3D RID: 3645
	[GAttribute8]
	public GStruct111 Position;

	// Token: 0x04000E3E RID: 3646
	[GAttribute8]
	public int Size;

	// Token: 0x04000E3F RID: 3647
	[GAttribute8]
	public bool Found;
}
