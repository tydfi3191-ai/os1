using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000B59 RID: 2905
public class GClass1494<TItem> : GInterface54, GInterface55 where TItem : IComparable
{
	// Token: 0x0600500C RID: 20492 RVA: 0x00006D4B File Offset: 0x00004F4B
	public GClass1494()
	{
	}

	// Token: 0x0600500D RID: 20493 RVA: 0x00037B68 File Offset: 0x00035D68
	public GClass1494(TItem gparam_2)
	{
		this.SetValue(gparam_2);
	}

	// Token: 0x0600500E RID: 20494 RVA: 0x00037B77 File Offset: 0x00035D77
	[CompilerGenerated]
	public string GetConfigurationKey()
	{
		return this.string_0;
	}

	// Token: 0x0600500F RID: 20495 RVA: 0x00037B7F File Offset: 0x00035D7F
	[CompilerGenerated]
	public void SetConfigurationKey(string string_1)
	{
		this.string_0 = string_1;
	}

	// Token: 0x06005010 RID: 20496 RVA: 0x00037B88 File Offset: 0x00035D88
	public bool method_0()
	{
		return object.Equals(this.gparam_0, this.gparam_1);
	}

	// Token: 0x06005011 RID: 20497 RVA: 0x001FF808 File Offset: 0x001FDA08
	[CompilerGenerated]
	public void SubscribeChanged(EventHandler eventHandler_1)
	{
		EventHandler eventHandler = this.eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_1);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06005012 RID: 20498 RVA: 0x001FF840 File Offset: 0x001FDA40
	[CompilerGenerated]
	public void UnsubscribeChanged(EventHandler eventHandler_1)
	{
		EventHandler eventHandler = this.eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, eventHandler_1);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06005013 RID: 20499 RVA: 0x00037BA5 File Offset: 0x00035DA5
	public virtual TItem GetValue()
	{
		return this.gparam_0;
	}

	// Token: 0x06005014 RID: 20500 RVA: 0x001FF878 File Offset: 0x001FDA78
	public virtual void SetValue(TItem gparam_2)
	{
		if (default(TItem) != null)
		{
			if (this.gparam_0.CompareTo(gparam_2) == 0)
			{
				return;
			}
		}
		else
		{
			TItem titem = this.gparam_0;
			if (titem != null && titem.CompareTo(gparam_2) == 0)
			{
				return;
			}
		}
		this.gparam_0 = gparam_2;
		this.method_1();
	}

	// Token: 0x06005015 RID: 20501 RVA: 0x00037BAD File Offset: 0x00035DAD
	public static implicit operator TItem(GClass1494<TItem> gclass1494_0)
	{
		return gclass1494_0.GetValue();
	}

	// Token: 0x06005016 RID: 20502 RVA: 0x00037BB5 File Offset: 0x00035DB5
	public static implicit operator GClass1494<TItem>(TItem gparam_2)
	{
		return new GClass1494<TItem>(gparam_2);
	}

	// Token: 0x06005017 RID: 20503 RVA: 0x00037BBD File Offset: 0x00035DBD
	public object GetBoxedValue()
	{
		return this.GetValue();
	}

	// Token: 0x06005018 RID: 20504 RVA: 0x001FF8E4 File Offset: 0x001FDAE4
	public void SetBoxedValue(object object_0)
	{
		try
		{
			this.SetValue((TItem)((object)object_0));
		}
		catch
		{
		}
	}

	// Token: 0x06005019 RID: 20505 RVA: 0x00037BCA File Offset: 0x00035DCA
	internal void method_1()
	{
		if (this.eventHandler_0 != null)
		{
			this.eventHandler_0(this, null);
		}
	}

	// Token: 0x0600501A RID: 20506 RVA: 0x00037BE1 File Offset: 0x00035DE1
	public void ClearChangedHandlers()
	{
		this.eventHandler_0 = null;
	}

	// Token: 0x0600501B RID: 20507 RVA: 0x00037BEA File Offset: 0x00035DEA
	public override string ToString()
	{
		return this.gparam_0.ToString();
	}

	// Token: 0x0600501C RID: 20508 RVA: 0x00037BFD File Offset: 0x00035DFD
	internal void method_2()
	{
		this.SetValue(this.gparam_1);
	}

	// Token: 0x04003CA4 RID: 15524
	private TItem gparam_0;

	// Token: 0x04003CA5 RID: 15525
	public TItem gparam_1;

	// Token: 0x04003CA6 RID: 15526
	private string string_0;

	// Token: 0x04003CA7 RID: 15527
	private EventHandler eventHandler_0;
}
