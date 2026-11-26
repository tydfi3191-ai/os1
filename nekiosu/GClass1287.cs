using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

// Token: 0x02000988 RID: 2440
[ComVisible(false)]
public sealed class GClass1287 : Stack<GClass1286>
{
	// Token: 0x0600448B RID: 17547 RVA: 0x001BE37C File Offset: 0x001BC57C
	public GClass1287(int int_2, int int_3) : base(int_3)
	{
		this.int_0 = int_2;
		this.int_1 = int_3;
		this.byte_0 = new byte[int_2 * int_3];
		this.gchandle_0 = GCHandle.Alloc(this.byte_0, GCHandleType.Pinned);
		for (int i = 0; i < int_2 * int_3 - 1; i++)
		{
			this.byte_0[i] = 0;
		}
		for (int j = 0; j < int_3; j++)
		{
			this.method_0(new GClass1286(this.byte_0, j * int_2, int_2));
		}
	}

	// Token: 0x0600448C RID: 17548 RVA: 0x001BE3F8 File Offset: 0x001BC5F8
	public void method_0(GClass1286 gclass1286_0)
	{
		lock (this)
		{
			base.Push(gclass1286_0);
		}
	}

	// Token: 0x04003276 RID: 12918
	private byte[] byte_0;

	// Token: 0x04003277 RID: 12919
	private int int_0;

	// Token: 0x04003278 RID: 12920
	private int int_1;

	// Token: 0x04003279 RID: 12921
	private GCHandle gchandle_0;
}
