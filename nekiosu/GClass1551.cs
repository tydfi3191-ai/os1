using System;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x02000BE1 RID: 3041
[ComVisible(false)]
public sealed class GClass1551
{
	// Token: 0x06005316 RID: 21270 RVA: 0x0003994F File Offset: 0x00037B4F
	public GClass1551()
	{
		this.autoResetEvent_0 = new AutoResetEvent(false);
		this.autoResetEvent_1 = new AutoResetEvent(false);
	}

	// Token: 0x06005317 RID: 21271 RVA: 0x0003997A File Offset: 0x00037B7A
	internal bool method_0()
	{
		return this.bool_0;
	}

	// Token: 0x06005318 RID: 21272 RVA: 0x0020E97C File Offset: 0x0020CB7C
	public void Invoke(GDelegate130 gdelegate130_1)
	{
		object obj = this.object_0;
		lock (obj)
		{
			if (this.gdelegate130_0 != null)
			{
				throw new Exception();
			}
			this.gdelegate130_0 = gdelegate130_1;
			this.autoResetEvent_0.Set();
			this.autoResetEvent_1.WaitOne();
		}
	}

	// Token: 0x04003F37 RID: 16183
	private AutoResetEvent autoResetEvent_0;

	// Token: 0x04003F38 RID: 16184
	private AutoResetEvent autoResetEvent_1;

	// Token: 0x04003F39 RID: 16185
	private object object_0 = new object();

	// Token: 0x04003F3A RID: 16186
	private GDelegate130 gdelegate130_0;

	// Token: 0x04003F3B RID: 16187
	private bool bool_0;
}
