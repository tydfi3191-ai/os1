using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000987 RID: 2439
[ComVisible(false)]
public sealed class GClass1286
{
	// Token: 0x0600448A RID: 17546 RVA: 0x00031095 File Offset: 0x0002F295
	public GClass1286(byte[] byte_1, int int_2, int int_3)
	{
		this.byte_0 = byte_1;
		this.int_0 = int_2;
		this.int_1 = int_3;
		this.memoryStream_0 = new MemoryStream(byte_1, int_2, int_3, true);
	}

	// Token: 0x04003272 RID: 12914
	public byte[] byte_0;

	// Token: 0x04003273 RID: 12915
	public int int_0;

	// Token: 0x04003274 RID: 12916
	public int int_1;

	// Token: 0x04003275 RID: 12917
	public MemoryStream memoryStream_0;
}
