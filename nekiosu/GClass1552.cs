using System;
using System.Runtime.InteropServices;

// Token: 0x02000BE2 RID: 3042
[ComVisible(false)]
public sealed class GClass1552 : IComparable<GClass1552>
{
	// Token: 0x06005319 RID: 21273 RVA: 0x00039982 File Offset: 0x00037B82
	public GClass1552(GDelegate130 gdelegate130_0, long long_0, int int_0 = 0)
	{
		this.dueTime = long_0;
		this.repeatInterval = int_0;
		this.action = gdelegate130_0;
	}

	// Token: 0x0600531A RID: 21274 RVA: 0x0003999F File Offset: 0x00037B9F
	public bool method_0()
	{
		return this.isCancelled;
	}

	// Token: 0x0600531B RID: 21275 RVA: 0x000399A7 File Offset: 0x00037BA7
	private void method_1(bool bool_0)
	{
		this.isCancelled = bool_0;
	}

	// Token: 0x0600531C RID: 21276 RVA: 0x000399B0 File Offset: 0x00037BB0
	public void Cancel()
	{
		this.method_1(true);
	}

	// Token: 0x0600531D RID: 21277 RVA: 0x000399B9 File Offset: 0x00037BB9
	public int CompareTo(GClass1552 other)
	{
		if (this.dueTime != other.dueTime)
		{
			return this.dueTime.CompareTo(other.dueTime);
		}
		return -1;
	}

	// Token: 0x04003F3C RID: 16188
	public GDelegate130 action;

	// Token: 0x04003F3D RID: 16189
	private bool isCancelled;

	// Token: 0x04003F3E RID: 16190
	public long dueTime;

	// Token: 0x04003F3F RID: 16191
	public int repeatInterval;
}
