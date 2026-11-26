using System;
using System.Threading;

// Token: 0x02000875 RID: 2165
public abstract class GClass1184
{
	// Token: 0x06003E6C RID: 15980 RVA: 0x0002CC4F File Offset: 0x0002AE4F
	internal GClass1565 method_0()
	{
		return this.gclass1565_0;
	}

	// Token: 0x06003E6D RID: 15981 RVA: 0x0002CC57 File Offset: 0x0002AE57
	internal void method_1(GClass1565 gclass1565_1)
	{
		this.gclass1565_0 = gclass1565_1;
	}

	// Token: 0x06003E6E RID: 15982 RVA: 0x001982AC File Offset: 0x001964AC
	internal void method_2(EventHandler eventHandler_4)
	{
		EventHandler eventHandler = this.eventHandler_2;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_4);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_2, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06003E6F RID: 15983 RVA: 0x001982E4 File Offset: 0x001964E4
	internal void method_3(EventHandler eventHandler_4)
	{
		EventHandler eventHandler = this.eventHandler_3;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_4);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_3, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06003E70 RID: 15984
	internal abstract void SetFlag10615_13769();

	// Token: 0x06003E71 RID: 15985
	public abstract GControl1 GetGLWindow();

	// Token: 0x06003E72 RID: 15986 RVA: 0x0002CC60 File Offset: 0x0002AE60
	protected void method_4(object sender, EventArgs e)
	{
		EventHandler eventHandler = this.eventHandler_0;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(this, EventArgs.Empty);
	}

	// Token: 0x06003E73 RID: 15987 RVA: 0x0002CC78 File Offset: 0x0002AE78
	protected void method_5(object sender, EventArgs e)
	{
		EventHandler eventHandler = this.eventHandler_1;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(this, EventArgs.Empty);
	}

	// Token: 0x06003E74 RID: 15988 RVA: 0x0002CC90 File Offset: 0x0002AE90
	protected void method_6(object sender, EventArgs e)
	{
		EventHandler eventHandler = this.eventHandler_2;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(this, EventArgs.Empty);
	}

	// Token: 0x06003E75 RID: 15989 RVA: 0x0002CCA8 File Offset: 0x0002AEA8
	protected void method_7(object sender, EventArgs e)
	{
		EventHandler eventHandler = this.eventHandler_3;
		if (eventHandler == null)
		{
			return;
		}
		eventHandler(this, EventArgs.Empty);
	}

	// Token: 0x06003E76 RID: 15990
	internal abstract void RunMessageLoop();

	// Token: 0x04002DBB RID: 11707
	private GClass1565 gclass1565_0;

	// Token: 0x04002DBC RID: 11708
	public GClass1495<bool> gclass1495_0;

	// Token: 0x04002DBD RID: 11709
	private EventHandler eventHandler_0;

	// Token: 0x04002DBE RID: 11710
	private EventHandler eventHandler_1;

	// Token: 0x04002DBF RID: 11711
	private EventHandler eventHandler_2;

	// Token: 0x04002DC0 RID: 11712
	private EventHandler eventHandler_3;
}
