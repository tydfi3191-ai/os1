using System;
using System.Runtime.InteropServices;

// Token: 0x02000C75 RID: 3189
[ComVisible(false)]
[StructLayout(LayoutKind.Sequential)]
public sealed class GClass1616
{
	// Token: 0x06005527 RID: 21799 RVA: 0x00006D4B File Offset: 0x00004F4B
	public GClass1616()
	{
	}

	// Token: 0x06005528 RID: 21800 RVA: 0x0003A821 File Offset: 0x00038A21
	public GClass1616(float float_3, float float_4, float float_5)
	{
		this.float_0 = float_3;
		this.float_1 = float_4;
		this.float_2 = float_5;
	}

	// Token: 0x06005529 RID: 21801 RVA: 0x0003A83E File Offset: 0x00038A3E
	public override string ToString()
	{
		return string.Format("X={0}, Y={1}, Z={2}", this.float_0, this.float_1, this.float_2);
	}

	// Token: 0x0400433A RID: 17210
	public float float_0;

	// Token: 0x0400433B RID: 17211
	public float float_1;

	// Token: 0x0400433C RID: 17212
	public float float_2;
}
