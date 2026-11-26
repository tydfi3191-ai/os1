using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using OpenTK.Graphics;

// Token: 0x02000AFE RID: 2814
public sealed partial class GControl3 : GControl2
{
	// Token: 0x06004E3E RID: 20030 RVA: 0x001F721C File Offset: 0x001F541C
	public GControl3(GraphicsContextFlags graphicsContextFlags_1) : base(graphicsContextFlags_1)
	{
		base.SuspendLayout();
		base.CausesValidation = false;
		base.ClientSize = new Size(1, 1);
		this.BackColor = Color.Black;
		base.ResumeLayout(false);
		base.LocationChanged += this.GControl3_LocationChanged;
		base.ClientSizeChanged += delegate(object sender, EventArgs e)
		{
			this.method_20();
		};
	}

	// Token: 0x06004E3F RID: 20031 RVA: 0x001F7280 File Offset: 0x001F5480
	internal GStruct83 method_12()
	{
		Point point = base.PointToScreen(Point.Empty);
		return new GStruct83(point.X, point.Y, base.ClientSize.Width, base.ClientSize.Height);
	}

	// Token: 0x06004E40 RID: 20032 RVA: 0x001F72C8 File Offset: 0x001F54C8
	public bool method_13()
	{
		return base.ClientSize.Width == 0 || base.ClientSize.Height == 0;
	}

	// Token: 0x06004E41 RID: 20033 RVA: 0x001F72F8 File Offset: 0x001F54F8
	internal void method_14(EventHandler eventHandler_4)
	{
		EventHandler eventHandler = this.eventHandler_0;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_4);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_0, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06004E42 RID: 20034 RVA: 0x001F7330 File Offset: 0x001F5530
	internal void method_15(EventHandler eventHandler_4)
	{
		EventHandler eventHandler = this.eventHandler_1;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_4);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.eventHandler_1, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06004E43 RID: 20035 RVA: 0x001F7368 File Offset: 0x001F5568
	internal void method_16(EventHandler eventHandler_4)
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

	// Token: 0x06004E44 RID: 20036 RVA: 0x001F73A0 File Offset: 0x001F55A0
	internal void method_17(EventHandler eventHandler_4)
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

	// Token: 0x06004E45 RID: 20037 RVA: 0x000368A4 File Offset: 0x00034AA4
	public void method_18()
	{
		base.CenterToScreen();
	}

	// Token: 0x06004E46 RID: 20038 RVA: 0x000368AC File Offset: 0x00034AAC
	private void method_19(bool bool_8)
	{
		if (bool_8)
		{
			EventHandler eventHandler = this.eventHandler_0;
			if (eventHandler == null)
			{
				return;
			}
			eventHandler(this, EventArgs.Empty);
			return;
		}
		else
		{
			EventHandler eventHandler2 = this.eventHandler_1;
			if (eventHandler2 == null)
			{
				return;
			}
			eventHandler2(this, EventArgs.Empty);
			return;
		}
	}

	// Token: 0x06004E47 RID: 20039 RVA: 0x001F73D8 File Offset: 0x001F55D8
	private void method_20()
	{
		Screen obj = Screen.FromHandle(base.Handle);
		if (this.screen_0 == null || !this.screen_0.Equals(obj))
		{
			this.screen_0 = obj;
			if (this.screen_0 != null)
			{
				EventHandler eventHandler = this.eventHandler_2;
				if (eventHandler == null)
				{
					return;
				}
				eventHandler(this, EventArgs.Empty);
			}
		}
	}

	// Token: 0x06004E48 RID: 20040 RVA: 0x001F742C File Offset: 0x001F562C
	protected override void WndProc(ref Message msg)
	{
		if (msg.Msg == 28)
		{
			bool bool_ = msg.WParam != IntPtr.Zero;
			this.method_19(bool_);
		}
		GDelegate133 gdelegate = this.gdelegate133_0;
		if (gdelegate != null)
		{
			gdelegate(ref msg);
		}
		if (msg.Result.ToInt32() < 0)
		{
			msg.Result = new IntPtr(-msg.Result.ToInt32() - 1);
			return;
		}
		base.WndProc(ref msg);
	}

	// Token: 0x06004E49 RID: 20041 RVA: 0x000368DE File Offset: 0x00034ADE
	private void GControl3_LocationChanged(object sender, EventArgs e)
	{
		this.method_20();
	}

	// Token: 0x04003A5C RID: 14940
	private Screen screen_0;

	// Token: 0x04003A5D RID: 14941
	private EventHandler eventHandler_0;

	// Token: 0x04003A5E RID: 14942
	private EventHandler eventHandler_1;

	// Token: 0x04003A5F RID: 14943
	private EventHandler eventHandler_2;

	// Token: 0x04003A60 RID: 14944
	private EventHandler eventHandler_3;

	// Token: 0x04003A61 RID: 14945
	private GDelegate133 gdelegate133_0;
}
