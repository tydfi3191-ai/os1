using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000B52 RID: 2898
public sealed class GClass1491 : GInterface55
{
	// Token: 0x06004FD0 RID: 20432 RVA: 0x000378CD File Offset: 0x00035ACD
	public GClass1491(bool bool_2 = false)
	{
		this.bool_0 = bool_2;
	}

	// Token: 0x06004FD1 RID: 20433 RVA: 0x000378DC File Offset: 0x00035ADC
	[CompilerGenerated]
	public string GetConfigurationKey()
	{
		return this.string_0;
	}

	// Token: 0x06004FD2 RID: 20434 RVA: 0x000378E4 File Offset: 0x00035AE4
	[CompilerGenerated]
	public void SetConfigurationKey(string string_1)
	{
		this.string_0 = string_1;
	}

	// Token: 0x06004FD3 RID: 20435 RVA: 0x000378ED File Offset: 0x00035AED
	public bool method_0()
	{
		return this.bool_0;
	}

	// Token: 0x06004FD4 RID: 20436 RVA: 0x000378F5 File Offset: 0x00035AF5
	public void method_1(bool bool_2)
	{
		if (bool_2 != this.bool_0)
		{
			this.bool_0 = bool_2;
			this.method_2();
		}
	}

	// Token: 0x06004FD5 RID: 20437 RVA: 0x0003790D File Offset: 0x00035B0D
	internal void method_2()
	{
		if (this.eventHandler_0 != null)
		{
			this.eventHandler_0(this, null);
		}
	}

	// Token: 0x06004FD6 RID: 20438 RVA: 0x00037924 File Offset: 0x00035B24
	public static implicit operator bool(GClass1491 gclass1491_0)
	{
		return gclass1491_0 != null && gclass1491_0.method_0();
	}

	// Token: 0x06004FD7 RID: 20439 RVA: 0x00037931 File Offset: 0x00035B31
	public static implicit operator GClass1491(bool bool_2)
	{
		return new GClass1491(bool_2);
	}

	// Token: 0x06004FD8 RID: 20440 RVA: 0x00037939 File Offset: 0x00035B39
	public override string ToString()
	{
		if (!this.bool_0)
		{
			return "0";
		}
		return "1";
	}

	// Token: 0x06004FD9 RID: 20441 RVA: 0x0003794E File Offset: 0x00035B4E
	public void method_3()
	{
		this.method_1(!this.method_0());
	}

	// Token: 0x06004FDA RID: 20442 RVA: 0x0003795F File Offset: 0x00035B5F
	public void ClearChangedHandlers()
	{
		this.eventHandler_0 = null;
	}

	// Token: 0x06004FDB RID: 20443 RVA: 0x00037968 File Offset: 0x00035B68
	public bool method_4()
	{
		return this.bool_0 == this.bool_1;
	}

	// Token: 0x06004FDC RID: 20444 RVA: 0x001FF5A8 File Offset: 0x001FD7A8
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

	// Token: 0x06004FDD RID: 20445 RVA: 0x001FF5E0 File Offset: 0x001FD7E0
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

	// Token: 0x04003C93 RID: 15507
	private bool bool_0;

	// Token: 0x04003C94 RID: 15508
	public bool bool_1;

	// Token: 0x04003C95 RID: 15509
	private string string_0;

	// Token: 0x04003C96 RID: 15510
	private EventHandler eventHandler_0;
}
