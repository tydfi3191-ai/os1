using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

// Token: 0x02000B07 RID: 2823
public partial class GForm1 : GForm0
{
	// Token: 0x17000314 RID: 788
	// (get) Token: 0x06004E7E RID: 20094 RVA: 0x001F82E0 File Offset: 0x001F64E0
	// (set) Token: 0x06004E7F RID: 20095 RVA: 0x00036AD4 File Offset: 0x00034CD4
	public override Font Font
	{
		get
		{
			try
			{
				if (this.font_0 != null)
				{
					return this.font_0;
				}
				if (Environment.OSVersion.Version.Major < 6)
				{
					Font dialogFont = SystemFonts.DialogFont;
					this.font_0 = new Font(dialogFont.Name, 8f, dialogFont.Style, GraphicsUnit.Point);
				}
				else
				{
					Font messageBoxFont = SystemFonts.MessageBoxFont;
					this.font_0 = new Font(messageBoxFont.Name, 9f, messageBoxFont.Style, GraphicsUnit.Point);
				}
			}
			catch
			{
				Font font = base.Font;
				this.font_0 = new Font(font.Name, 8f, font.Style, GraphicsUnit.Point);
			}
			return this.font_0;
		}
		set
		{
			base.Font = value;
		}
	}

	// Token: 0x06004E80 RID: 20096 RVA: 0x00036ADD File Offset: 0x00034CDD
	protected override void OnLoad(EventArgs e)
	{
		this.method_0();
		if (GClass1574.smethod_0())
		{
			base.Opacity = 1.0;
		}
		base.OnLoad(e);
	}

	// Token: 0x06004E81 RID: 20097 RVA: 0x001F839C File Offset: 0x001F659C
	private void method_0()
	{
		Font font = this.Font;
		new Font(font.Name, 5f, font.Style, GraphicsUnit.Point);
		this.method_2(font, this);
	}

	// Token: 0x06004E82 RID: 20098 RVA: 0x00036B02 File Offset: 0x00034D02
	protected override void OnShown(EventArgs e)
	{
		base.OnShown(e);
		if (base.Parent != null || base.Owner != null)
		{
			base.CenterToParent();
		}
	}

	// Token: 0x06004E83 RID: 20099 RVA: 0x00036B21 File Offset: 0x00034D21
	protected void method_1()
	{
		if (GClass1574.smethod_0())
		{
			return;
		}
		this.method_3(delegate
		{
			if (base.WindowState == FormWindowState.Minimized)
			{
				base.WindowState = FormWindowState.Normal;
			}
			base.Activate();
		});
	}

	// Token: 0x06004E84 RID: 20100 RVA: 0x001F83D0 File Offset: 0x001F65D0
	private void method_2(Font font_1, Control control_0)
	{
		Font font = new Font(font_1.Name, 5f, font_1.Style, GraphicsUnit.Point);
		foreach (object obj in control_0.Controls)
		{
			Control control = (Control)obj;
			Font font2 = control.Font;
			string familyName = this.method_4(font2.Name) ? font_1.Name : font2.Name;
			control.Font = font;
			control.Font = new Font(familyName, font2.Size, font2.Style, font2.Unit);
			this.method_2(font_1, control);
		}
	}

	// Token: 0x06004E85 RID: 20101 RVA: 0x001F8494 File Offset: 0x001F6694
	public void method_3(MethodInvoker methodInvoker_0)
	{
		if (base.IsDisposed)
		{
			return;
		}
		if (!base.InvokeRequired)
		{
			methodInvoker_0();
			return;
		}
		int num = 50;
		while (!base.IsHandleCreated && num-- > 0)
		{
			Thread.Sleep(100);
		}
		if (base.IsDisposed)
		{
			return;
		}
		try
		{
			base.Invoke(methodInvoker_0);
		}
		catch
		{
		}
	}

	// Token: 0x06004E86 RID: 20102 RVA: 0x001F84FC File Offset: 0x001F66FC
	private bool method_4(string string_0)
	{
		string_0 = string_0.ToLowerInvariant();
		return string_0 == "system" || string_0 == "ms sans serif" || string_0 == "microsoft sans serif" || string_0 == "tahoma" || string_0 == "segoe ui";
	}

	// Token: 0x06004E87 RID: 20103 RVA: 0x001F8560 File Offset: 0x001F6760
	protected override void WndProc(ref Message msg)
	{
		base.WndProc(ref msg);
		int msg2 = msg.Msg;
		if (msg2 != 132)
		{
			if (msg2 != 798)
			{
				return;
			}
			if (this.eventHandler_1 != null)
			{
				this.eventHandler_1(this, EventArgs.Empty);
			}
		}
		else if (this.eventHandler_0 != null)
		{
			int num = (int)msg.LParam;
			GEventArgs9 geventArgs = new GEventArgs9((GEnum138)((int)msg.Result), new Point(num & 65535, num >> 16));
			this.eventHandler_0(this, geventArgs);
			msg.Result = (IntPtr)((int)geventArgs.genum138_0);
			return;
		}
	}

	// Token: 0x06004E88 RID: 20104 RVA: 0x001F85FC File Offset: 0x001F67FC
	internal void method_5(EventHandler<GEventArgs9> eventHandler_2)
	{
		EventHandler<GEventArgs9> eventHandler = this.eventHandler_0;
		EventHandler<GEventArgs9> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<GEventArgs9> value = (EventHandler<GEventArgs9>)Delegate.Combine(eventHandler2, eventHandler_2);
			eventHandler = Interlocked.CompareExchange<EventHandler<GEventArgs9>>(ref this.eventHandler_0, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x06004E89 RID: 20105 RVA: 0x00036B3D File Offset: 0x00034D3D
	internal void method_6(GEnum275 genum275_0)
	{
		this.method_7(genum275_0);
		base.Show();
	}

	// Token: 0x06004E8A RID: 20106 RVA: 0x001F8634 File Offset: 0x001F6834
	private void method_7(GEnum275 genum275_0)
	{
		Point point = GForm1.smethod_0();
		switch (genum275_0)
		{
		case GEnum275.TopLeft:
		case GEnum275.CentreLeft:
		case GEnum275.BottomLeft:
			base.Left = point.X;
			break;
		case GEnum275.Centre:
		case GEnum275.BottomCentre:
		case GEnum275.TopCentre:
			base.Left = point.X - base.Width / 2;
			break;
		case GEnum275.TopRight:
		case GEnum275.CentreRight:
		case GEnum275.BottomRight:
			base.Left = point.X - base.Width;
			break;
		}
		switch (genum275_0)
		{
		case GEnum275.TopLeft:
		case GEnum275.TopRight:
		case GEnum275.TopCentre:
			base.Top = point.Y;
			return;
		case GEnum275.Centre:
		case GEnum275.CentreLeft:
		case GEnum275.CentreRight:
			base.Top = point.Y - base.Height / 2;
			return;
		case GEnum275.BottomCentre:
		case GEnum275.BottomLeft:
		case GEnum275.BottomRight:
			base.Top = point.Y - base.Height;
			break;
		case GEnum275.Custom:
			break;
		default:
			return;
		}
	}

	// Token: 0x06004E8B RID: 20107
	[DllImport("user32.dll")]
	private static extern bool GetCursorPos(ref Point point_0);

	// Token: 0x06004E8C RID: 20108 RVA: 0x001F871C File Offset: 0x001F691C
	private static Point smethod_0()
	{
		Point result = default(Point);
		if (!GForm1.GetCursorPos(ref result))
		{
			throw new InvalidOperationException();
		}
		return result;
	}

	// Token: 0x06004E8D RID: 20109
	[DllImport("user32.dll")]
	private static extern int SendMessage(IntPtr intptr_0, int int_0, bool bool_1, int int_1);

	// Token: 0x06004E8E RID: 20110 RVA: 0x00036B4C File Offset: 0x00034D4C
	internal static void smethod_1(Control control_0)
	{
		GForm1.SendMessage(control_0.Handle, 11, false, 0);
	}

	// Token: 0x06004E8F RID: 20111 RVA: 0x00036B5E File Offset: 0x00034D5E
	internal static void smethod_2(Control control_0)
	{
		GForm1.SendMessage(control_0.Handle, 11, true, 0);
		control_0.Refresh();
	}

	// Token: 0x04003A8A RID: 14986
	private Font font_0;

	// Token: 0x04003A8B RID: 14987
	private EventHandler<GEventArgs9> eventHandler_0;

	// Token: 0x04003A8C RID: 14988
	private EventHandler eventHandler_1;
}
