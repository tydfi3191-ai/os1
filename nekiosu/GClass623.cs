using System;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x0200044B RID: 1099
[ComVisible(false)]
public sealed class GClass623 : GClass621
{
	// Token: 0x060021F5 RID: 8693 RVA: 0x000B6404 File Offset: 0x000B4604
	public GClass623(int int_0 = 50)
	{
		GClass623.GClass624 threadedSchedulerClosure = new GClass623.GClass624
		{
			int_0 = int_0
		};
		threadedSchedulerClosure.gclass623_0 = this;
		this.thread = new Thread(delegate()
		{
			while (!threadedSchedulerClosure.gclass623_0.stopRequested)
			{
				try
				{
					threadedSchedulerClosure.gclass623_0.method_0();
				}
				catch
				{
				}
				Thread.Sleep(threadedSchedulerClosure.int_0);
			}
		})
		{
			IsBackground = true
		};
		this.thread.Start();
	}

	// Token: 0x060021F6 RID: 8694 RVA: 0x0001B21A File Offset: 0x0001941A
	protected override void Dispose(bool bool_0)
	{
		this.stopRequested = true;
		base.Dispose(bool_0);
	}

	// Token: 0x060021F7 RID: 8695 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool IsOnOwnerThread()
	{
		return false;
	}

	// Token: 0x04001758 RID: 5976
	private Thread thread;

	// Token: 0x04001759 RID: 5977
	private bool stopRequested;

	// Token: 0x0200044C RID: 1100
	public sealed class GClass624
	{
		// Token: 0x0400175A RID: 5978
		public GClass623 gclass623_0;

		// Token: 0x0400175B RID: 5979
		public int int_0;
	}
}
