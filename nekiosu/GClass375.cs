using System;
using System.Threading;

// Token: 0x0200029C RID: 668
public sealed class GClass375 : IDisposable
{
	// Token: 0x06001446 RID: 5190 RVA: 0x00012F91 File Offset: 0x00011191
	private static GClass375.GClass376 GetThreadWaiterEntry()
	{
		return GClass375.threadWaiterEntry;
	}

	// Token: 0x06001447 RID: 5191 RVA: 0x00012F98 File Offset: 0x00011198
	private static void SetThreadWaiterEntry(GClass375.GClass376 gclass376_0)
	{
		GClass375.threadWaiterEntry = gclass376_0;
	}

	// Token: 0x06001448 RID: 5192 RVA: 0x00012FA0 File Offset: 0x000111A0
	public int GetWorkItemsCount()
	{
		return this.workItems.GetNumber4843_6109();
	}

	// Token: 0x06001449 RID: 5193 RVA: 0x00012FAD File Offset: 0x000111AD
	public int GetWaitersCount()
	{
		return this.waitersCount;
	}

	// Token: 0x0600144A RID: 5194 RVA: 0x00072C8C File Offset: 0x00070E8C
	public bool EnqueueWorkItem(GClass351 gclass351_0)
	{
		if (gclass351_0 == null)
		{
			throw new ArgumentNullException("workItem", "workItem cannot be null");
		}
		bool flag = true;
		lock (this)
		{
			this.ThrowIfDisposed();
			if (!this.isActive)
			{
				return false;
			}
			while (this.waitersCount > 0)
			{
				if (this.DequeueWaiter().Signal(gclass351_0))
				{
					flag = false;
					IL_4E:
					if (flag)
					{
						this.workItems.Method6106(gclass351_0);
					}
					return true;
				}
			}
			goto IL_4E;
		}
		return true;
	}

	// Token: 0x0600144B RID: 5195 RVA: 0x00072D18 File Offset: 0x00070F18
	public GClass351 DequeueWorkItem(int int_0, WaitHandle waitHandle_0)
	{
		GClass351 gclass = null;
		GClass375 obj = this;
		GClass375.GClass376 waiterEntry;
		lock (obj)
		{
			this.ThrowIfDisposed();
			if (this.workItems.GetNumber4843_6109() > 0)
			{
				gclass = (this.workItems.Method6107() as GClass351);
				return gclass;
			}
			waiterEntry = GClass375.GetWaiterEntry();
			this.EnqueueWaiter(waiterEntry);
		}
		int num = GClass359.Method5095(new WaitHandle[]
		{
			waiterEntry.GetWaitHandle(),
			waitHandle_0
		}, int_0, true);
		obj = this;
		lock (obj)
		{
			bool flag2;
			if (!(flag2 = (num == 0)))
			{
				bool flag3 = waiterEntry.TryTimeout();
				if (flag3)
				{
					this.RemoveWaiter(waiterEntry, false);
				}
				flag2 = !flag3;
			}
			if (flag2)
			{
				gclass = waiterEntry.GetWorkItem();
				if (gclass == null)
				{
					gclass = (this.workItems.Method6107() as GClass351);
				}
			}
		}
		return gclass;
	}

	// Token: 0x0600144C RID: 5196 RVA: 0x00072E10 File Offset: 0x00071010
	private void Cleanup()
	{
		lock (this)
		{
			if (this.isActive)
			{
				this.isActive = false;
				foreach (object obj in this.workItems)
				{
					((GClass351)obj).Method13489();
				}
				this.workItems.Method6110();
				while (this.waitersCount > 0)
				{
					this.DequeueWaiter().TryTimeout();
				}
			}
		}
	}

	// Token: 0x0600144D RID: 5197 RVA: 0x00072EC0 File Offset: 0x000710C0
	public object[] Method8371()
	{
		object[] result;
		lock (this)
		{
			object[] array = new object[this.workItems.GetNumber4843_6109()];
			int num = 0;
			foreach (object obj in this.workItems)
			{
				GClass351 gclass = (GClass351)obj;
				array[num] = gclass.GetRecoveredType244710407_13468().GetValue10400_13437();
				num++;
			}
			result = array;
		}
		return result;
	}

	// Token: 0x0600144E RID: 5198 RVA: 0x00012FB5 File Offset: 0x000111B5
	private static GClass375.GClass376 GetWaiterEntry()
	{
		if (GClass375.GetThreadWaiterEntry() == null)
		{
			GClass375.SetThreadWaiterEntry(new GClass375.GClass376());
		}
		GClass375.GetThreadWaiterEntry().Reset();
		return GClass375.GetThreadWaiterEntry();
	}

	// Token: 0x0600144F RID: 5199 RVA: 0x00072F6C File Offset: 0x0007116C
	public void EnqueueWaiter(GClass375.GClass376 gclass376_0)
	{
		this.RemoveWaiter(gclass376_0, false);
		if (this.waitersHead.nextWaiter == null)
		{
			this.waitersHead.nextWaiter = gclass376_0;
			gclass376_0.previousWaiter = this.waitersHead;
		}
		else
		{
			GClass375.GClass376 nextWaiter = this.waitersHead.nextWaiter;
			this.waitersHead.nextWaiter = gclass376_0;
			gclass376_0.nextWaiter = nextWaiter;
			gclass376_0.previousWaiter = this.waitersHead;
			nextWaiter.previousWaiter = gclass376_0;
		}
		this.waitersCount++;
	}

	// Token: 0x06001450 RID: 5200 RVA: 0x00072FE8 File Offset: 0x000711E8
	private GClass375.GClass376 DequeueWaiter()
	{
		GClass375.GClass376 nextWaiter = this.waitersHead.nextWaiter;
		GClass375.GClass376 nextWaiter2 = nextWaiter.nextWaiter;
		this.RemoveWaiter(nextWaiter, true);
		this.waitersHead.nextWaiter = nextWaiter2;
		if (nextWaiter2 != null)
		{
			nextWaiter2.previousWaiter = this.waitersHead;
		}
		return nextWaiter;
	}

	// Token: 0x06001451 RID: 5201 RVA: 0x0007302C File Offset: 0x0007122C
	private void RemoveWaiter(GClass375.GClass376 gclass376_0, bool bool_0)
	{
		GClass375.GClass376 previousWaiter = gclass376_0.previousWaiter;
		GClass375.GClass376 nextWaiter = gclass376_0.nextWaiter;
		bool flag = bool_0;
		gclass376_0.previousWaiter = null;
		gclass376_0.nextWaiter = null;
		if (previousWaiter != null)
		{
			previousWaiter.nextWaiter = nextWaiter;
			flag = true;
		}
		if (nextWaiter != null)
		{
			nextWaiter.previousWaiter = previousWaiter;
			flag = true;
		}
		if (flag)
		{
			this.waitersCount--;
		}
	}

	// Token: 0x06001452 RID: 5202 RVA: 0x00012FD7 File Offset: 0x000111D7
	public void Dispose()
	{
		if (!this.isDisposed)
		{
			this.Cleanup();
		}
		this.isDisposed = true;
	}

	// Token: 0x06001453 RID: 5203 RVA: 0x00012FEE File Offset: 0x000111EE
	private void ThrowIfDisposed()
	{
		if (this.isDisposed)
		{
			throw new ObjectDisposedException(base.GetType().ToString(), "The SmartThreadPool has been shutdown");
		}
	}

	// Token: 0x04000988 RID: 2440
	private readonly GClass375.GClass376 waitersHead = new GClass375.GClass376();

	// Token: 0x04000989 RID: 2441
	private int waitersCount;

	// Token: 0x0400098A RID: 2442
	private readonly GClass345 workItems = new GClass345();

	// Token: 0x0400098B RID: 2443
	private bool isActive = true;

	// Token: 0x0400098C RID: 2444
	[ThreadStatic]
	private static GClass375.GClass376 threadWaiterEntry;

	// Token: 0x0400098D RID: 2445
	private bool isDisposed;

	// Token: 0x0200029D RID: 669
	public sealed class GClass376 : IDisposable
	{
		// Token: 0x06001455 RID: 5205 RVA: 0x00013033 File Offset: 0x00011233
		public GClass376()
		{
			this.Reset();
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x0001304C File Offset: 0x0001124C
		public WaitHandle GetWaitHandle()
		{
			return this.autoResetEvent;
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x00013054 File Offset: 0x00011254
		public GClass351 GetWorkItem()
		{
			return this.workItem;
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x00073080 File Offset: 0x00071280
		public bool Signal(GClass351 gclass351_0)
		{
			lock (this)
			{
				if (!this.isTimedOut)
				{
					this.workItem = gclass351_0;
					this.hasWorkItem = true;
					this.autoResetEvent.Set();
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x000730E0 File Offset: 0x000712E0
		public bool TryTimeout()
		{
			lock (this)
			{
				if (!this.hasWorkItem)
				{
					this.isTimedOut = true;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x0001305C File Offset: 0x0001125C
		public void Reset()
		{
			this.workItem = null;
			this.isTimedOut = false;
			this.hasWorkItem = false;
			this.autoResetEvent.Reset();
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x0001307F File Offset: 0x0001127F
		public void Close()
		{
			if (this.autoResetEvent != null)
			{
				this.autoResetEvent.Close();
				this.autoResetEvent = null;
			}
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x0007312C File Offset: 0x0007132C
		public void Dispose()
		{
			lock (this)
			{
				if (!this.isDisposed)
				{
					this.Close();
				}
				this.isDisposed = true;
			}
		}

		// Token: 0x0400098E RID: 2446
		private AutoResetEvent autoResetEvent = GClass349.Method8116();

		// Token: 0x0400098F RID: 2447
		private bool isTimedOut;

		// Token: 0x04000990 RID: 2448
		private bool hasWorkItem;

		// Token: 0x04000991 RID: 2449
		private GClass351 workItem;

		// Token: 0x04000992 RID: 2450
		private bool isDisposed;

		// Token: 0x04000993 RID: 2451
		internal GClass375.GClass376 nextWaiter;

		// Token: 0x04000994 RID: 2452
		internal GClass375.GClass376 previousWaiter;
	}
}
