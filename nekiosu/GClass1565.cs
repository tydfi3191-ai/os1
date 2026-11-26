using System;
using System.Threading;

// Token: 0x02000BF5 RID: 3061
public abstract class GClass1565
{
	// Token: 0x06005389 RID: 21385 RVA: 0x00039CA0 File Offset: 0x00037EA0
	internal GClass1565()
	{
	}

	// Token: 0x0600538A RID: 21386
	public abstract GStruct83 GetClientBounds();

	// Token: 0x0600538B RID: 21387
	public abstract IntPtr GetWindowHandle();

	// Token: 0x0600538C RID: 21388
	public abstract bool HasEmptyClientArea();

	// Token: 0x0600538D RID: 21389 RVA: 0x0020F790 File Offset: 0x0020D990
	public void method_0(string string_1)
	{
		if (string_1 != null && !(this.string_0 == string_1))
		{
			this.string_0 = string_1;
			this.ApplyTitle(string_1);
		}
	}

	// Token: 0x0600538E RID: 21390 RVA: 0x0020F7C0 File Offset: 0x0020D9C0
	internal void method_1(EventHandler eventHandler_5)
	{
		EventHandler eventHandler = this.eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_5);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x0600538F RID: 21391 RVA: 0x0020F7F8 File Offset: 0x0020D9F8
	internal void method_2(EventHandler eventHandler_5)
	{
		EventHandler eventHandler = this.eventHandler_2;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_5);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_2, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06005390 RID: 21392 RVA: 0x0020F830 File Offset: 0x0020DA30
	public void method_3(EventHandler eventHandler_5)
	{
		EventHandler eventHandler = this.eventHandler_4;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_5);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_4, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06005391 RID: 21393 RVA: 0x00039CB3 File Offset: 0x00037EB3
	protected void method_4()
	{
		EventHandler eventHandler = this.eventHandler_0;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(this, EventArgs.Empty);
	}

	// Token: 0x06005392 RID: 21394 RVA: 0x00039CCB File Offset: 0x00037ECB
	protected void method_5()
	{
		EventHandler eventHandler = this.eventHandler_1;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(this, EventArgs.Empty);
	}

	// Token: 0x06005393 RID: 21395 RVA: 0x00039CE3 File Offset: 0x00037EE3
	protected void method_6()
	{
		EventHandler eventHandler = this.eventHandler_2;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(this, EventArgs.Empty);
	}

	// Token: 0x06005394 RID: 21396 RVA: 0x00039CFB File Offset: 0x00037EFB
	protected void method_7()
	{
		EventHandler eventHandler = this.eventHandler_3;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(this, EventArgs.Empty);
	}

	// Token: 0x06005395 RID: 21397 RVA: 0x00039D13 File Offset: 0x00037F13
	protected void method_8()
	{
		EventHandler eventHandler = this.eventHandler_4;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(this, EventArgs.Empty);
	}

	// Token: 0x06005396 RID: 21398
	protected abstract void ApplyTitle(string string_1);

	// Token: 0x04003F70 RID: 16240
	private string string_0 = string.Empty;

	// Token: 0x04003F71 RID: 16241
	private EventHandler eventHandler_0;

	// Token: 0x04003F72 RID: 16242
	private EventHandler eventHandler_1;

	// Token: 0x04003F73 RID: 16243
	private EventHandler eventHandler_2;

	// Token: 0x04003F74 RID: 16244
	private EventHandler eventHandler_3;

	// Token: 0x04003F75 RID: 16245
	private EventHandler eventHandler_4;
}
