using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x0200044A RID: 1098
[ComVisible(false)]
public class GClass621 : IDisposable
{
	// Token: 0x060021EB RID: 8683 RVA: 0x000B60BC File Offset: 0x000B42BC
	public GClass621()
	{
		this.ownerThreadId = Thread.CurrentThread.ManagedThreadId;
		this.clock.Start();
	}

	// Token: 0x060021EC RID: 8684 RVA: 0x0001B1E4 File Offset: 0x000193E4
	protected virtual bool IsOnOwnerThread()
	{
		return Thread.CurrentThread.ManagedThreadId == this.ownerThreadId;
	}

	// Token: 0x060021ED RID: 8685 RVA: 0x000B610C File Offset: 0x000B430C
	public bool method_0()
	{
		Queue<GDelegate130> obj = this.pendingActions;
		GDelegate130[] array;
		lock (obj)
		{
			List<GClass1552> obj2 = this.timedTasks;
			lock (obj2)
			{
				long elapsedMilliseconds = this.clock.ElapsedMilliseconds;
				GClass1552 gclass;
				while (this.timedTasks.Count > 0 && (gclass = this.timedTasks[0]).dueTime <= elapsedMilliseconds)
				{
					this.timedTasks.RemoveAt(0);
					if (!gclass.method_0())
					{
						this.pendingActions.Enqueue(gclass.action);
						if (gclass.repeatInterval > 0)
						{
							if (this.timedTasks.Count < 1000)
							{
								gclass.dueTime += (long)gclass.repeatInterval;
							}
							else
							{
								gclass.dueTime = this.clock.ElapsedMilliseconds + (long)gclass.repeatInterval;
							}
							this.timedTasks.Method11157(gclass);
						}
					}
				}
			}
			int count = this.pendingActions.Count;
			if (count == 0)
			{
				return false;
			}
			array = new GDelegate130[count];
			this.pendingActions.CopyTo(array, 0);
			this.pendingActions.Clear();
		}
		foreach (GDelegate130 gdelegate in array)
		{
			try
			{
				gdelegate();
			}
			catch (Exception exception_)
			{
				GClass1479.smethod_3(exception_, "scheduled delegate", GEnum206.Runtime);
			}
		}
		return true;
	}

	// Token: 0x060021EE RID: 8686 RVA: 0x000B62D0 File Offset: 0x000B44D0
	public virtual bool Schedule(GDelegate130 gdelegate130_0, bool bool_0)
	{
		if (!bool_0 && this.IsOnOwnerThread())
		{
			gdelegate130_0();
			return true;
		}
		Queue<GDelegate130> obj = this.pendingActions;
		lock (obj)
		{
			this.pendingActions.Enqueue(gdelegate130_0);
		}
		return false;
	}

	// Token: 0x060021EF RID: 8687 RVA: 0x000B632C File Offset: 0x000B452C
	public virtual bool Schedule(GClass1552 gclass1552_0)
	{
		List<GClass1552> obj = this.timedTasks;
		lock (obj)
		{
			this.timedTasks.Method11157(gclass1552_0);
		}
		return true;
	}

	// Token: 0x060021F0 RID: 8688 RVA: 0x000B6374 File Offset: 0x000B4574
	public GClass1552 method_1(GDelegate130 gdelegate130_0, int int_0, bool bool_0)
	{
		GClass1552 gclass = new GClass1552(gdelegate130_0, this.clock.ElapsedMilliseconds + (long)int_0, bool_0 ? int_0 : 0);
		if (!this.Schedule(gclass))
		{
			return null;
		}
		return gclass;
	}

	// Token: 0x060021F1 RID: 8689 RVA: 0x000B63AC File Offset: 0x000B45AC
	public bool method_2(GDelegate130 gdelegate130_0)
	{
		if (this.pendingActions.Contains(gdelegate130_0))
		{
			return false;
		}
		Queue<GDelegate130> obj = this.pendingActions;
		lock (obj)
		{
			this.pendingActions.Enqueue(gdelegate130_0);
		}
		return true;
	}

	// Token: 0x060021F2 RID: 8690 RVA: 0x0001B1F8 File Offset: 0x000193F8
	protected virtual void Dispose(bool bool_0)
	{
		if (!this.isDisposed)
		{
			this.isDisposed = true;
		}
	}

	// Token: 0x060021F3 RID: 8691 RVA: 0x0001B209 File Offset: 0x00019409
	private void method_3()
	{
		this.Dispose(true);
	}

	// Token: 0x060021F4 RID: 8692 RVA: 0x0001B212 File Offset: 0x00019412
	void IDisposable.Dispose()
	{
		this.method_3();
	}

	// Token: 0x04001753 RID: 5971
	private readonly Queue<GDelegate130> pendingActions = new Queue<GDelegate130>();

	// Token: 0x04001754 RID: 5972
	private readonly List<GClass1552> timedTasks = new List<GClass1552>();

	// Token: 0x04001755 RID: 5973
	private int ownerThreadId;

	// Token: 0x04001756 RID: 5974
	private Stopwatch clock = new Stopwatch();

	// Token: 0x04001757 RID: 5975
	private bool isDisposed;
}
