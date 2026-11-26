using System;
using System.Diagnostics;
using System.Threading;
using OpenTK.Graphics;

// Token: 0x02000876 RID: 2166
public class GClass1186 : IDisposable
{
	// Token: 0x06003E78 RID: 15992 RVA: 0x0019831C File Offset: 0x0019651C
	public GClass1186(GraphicsContextFlags graphicsContextFlags_0)
	{
		this.gclass1184_0 = new GClass1185(this, graphicsContextFlags_0);
		this.gclass1184_0.method_3(new EventHandler(this.method_9));
		this.gclass1184_0.method_2(new EventHandler(this.method_11));
	}

	// Token: 0x06003E79 RID: 15993 RVA: 0x0002CCC0 File Offset: 0x0002AEC0
	public GControl1 method_0()
	{
		return this.gclass1184_0.GetGLWindow();
	}

	// Token: 0x06003E7A RID: 15994 RVA: 0x0002CCCD File Offset: 0x0002AECD
	public bool method_1()
	{
		return this.bool_1;
	}

	// Token: 0x06003E7B RID: 15995 RVA: 0x0019836C File Offset: 0x0019656C
	public void method_2(bool bool_2)
	{
		if (bool_2 == this.bool_1)
		{
			return;
		}
		this.bool_1 = bool_2;
		if (this.bool_1)
		{
			EventHandler eventHandler = this.eventHandler_0;
			if (eventHandler != null)
			{
				eventHandler(this, EventArgs.Empty);
			}
		}
		else
		{
			EventHandler eventHandler2 = this.eventHandler_1;
			if (eventHandler2 != null)
			{
				eventHandler2(this, EventArgs.Empty);
			}
		}
		using (Process currentProcess = Process.GetCurrentProcess())
		{
			currentProcess.PriorityBoostEnabled = true;
			currentProcess.PriorityClass = ProcessPriorityClass.High;
		}
	}

	// Token: 0x06003E7C RID: 15996 RVA: 0x0002CCD5 File Offset: 0x0002AED5
	public GClass1565 method_3()
	{
		GClass1184 gclass = this.gclass1184_0;
		if (gclass == null)
		{
			return null;
		}
		return gclass.method_0();
	}

	// Token: 0x06003E7D RID: 15997 RVA: 0x001983F8 File Offset: 0x001965F8
	public void method_4(EventHandler eventHandler_3)
	{
		EventHandler eventHandler = this.eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_3);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06003E7E RID: 15998 RVA: 0x00198430 File Offset: 0x00196630
	public void method_5(EventHandler eventHandler_3)
	{
		EventHandler eventHandler = this.eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, eventHandler_3);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06003E7F RID: 15999 RVA: 0x00198468 File Offset: 0x00196668
	public void method_6(EventHandler eventHandler_3)
	{
		EventHandler eventHandler = this.eventHandler_1;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_3);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_1, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06003E80 RID: 16000 RVA: 0x001984A0 File Offset: 0x001966A0
	public void method_7(EventHandler eventHandler_3)
	{
		EventHandler eventHandler = this.eventHandler_1;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, eventHandler_3);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_1, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06003E81 RID: 16001 RVA: 0x0002CCE8 File Offset: 0x0002AEE8
	public void method_8()
	{
		this.bool_0 = true;
		this.gclass1184_0.SetFlag10615_13769();
	}

	// Token: 0x06003E82 RID: 16002 RVA: 0x0002CCFC File Offset: 0x0002AEFC
	private void method_9(object sender, EventArgs e)
	{
		if (!this.bool_0)
		{
			this.Update();
			this.Draw();
			this.EndFrame();
		}
	}

	// Token: 0x06003E83 RID: 16003 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void OnLoad()
	{
	}

	// Token: 0x06003E84 RID: 16004 RVA: 0x0002CD18 File Offset: 0x0002AF18
	protected virtual void OnActivated(object sender, EventArgs e)
	{
		EventHandler eventHandler = this.eventHandler_0;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(sender, e);
	}

	// Token: 0x06003E85 RID: 16005 RVA: 0x0002CD2C File Offset: 0x0002AF2C
	protected virtual void OnDeactivated(object sender, EventArgs e)
	{
		EventHandler eventHandler = this.eventHandler_1;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(sender, e);
	}

	// Token: 0x06003E86 RID: 16006 RVA: 0x0002CD40 File Offset: 0x0002AF40
	protected virtual void OnClosed(object sender, EventArgs e)
	{
		EventHandler eventHandler = this.eventHandler_2;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(sender, e);
	}

	// Token: 0x06003E87 RID: 16007 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void EndFrame()
	{
	}

	// Token: 0x06003E88 RID: 16008 RVA: 0x0002CD54 File Offset: 0x0002AF54
	public void method_10()
	{
		this.OnLoad();
		this.EndFrame();
		this.gclass1184_0.RunMessageLoop();
	}

	// Token: 0x06003E89 RID: 16009 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void Draw()
	{
	}

	// Token: 0x06003E8A RID: 16010 RVA: 0x0002CD6D File Offset: 0x0002AF6D
	protected virtual void Update()
	{
		this.method_2(this.gclass1184_0.gclass1495_0);
	}

	// Token: 0x06003E8B RID: 16011 RVA: 0x001984D8 File Offset: 0x001966D8
	~GClass1186()
	{
		this.Dispose(false);
	}

	// Token: 0x06003E8C RID: 16012 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void Dispose(bool bool_2)
	{
	}

	// Token: 0x06003E8D RID: 16013 RVA: 0x0002CD85 File Offset: 0x0002AF85
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003E8E RID: 16014 RVA: 0x0002CD94 File Offset: 0x0002AF94
	private void method_11(object sender, EventArgs e)
	{
		this.OnClosed(this, e);
	}

	// Token: 0x04002DC1 RID: 11713
	private bool bool_0;

	// Token: 0x04002DC2 RID: 11714
	private readonly GClass1184 gclass1184_0;

	// Token: 0x04002DC3 RID: 11715
	private bool bool_1;

	// Token: 0x04002DC4 RID: 11716
	private EventHandler eventHandler_0;

	// Token: 0x04002DC5 RID: 11717
	private EventHandler eventHandler_1;

	// Token: 0x04002DC6 RID: 11718
	private EventHandler eventHandler_2;
}
