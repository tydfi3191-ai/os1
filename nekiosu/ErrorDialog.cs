using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

// Token: 0x02000917 RID: 2327
public sealed partial class ErrorDialog : GForm2
{
	// Token: 0x06004249 RID: 16969 RVA: 0x0002F7D3 File Offset: 0x0002D9D3
	public ErrorDialog(string string_0, bool bool_2) : this(new Exception(string_0), bool_2)
	{
	}

	// Token: 0x0600424A RID: 16970 RVA: 0x001AB894 File Offset: 0x001A9A94
	public ErrorDialog(Exception exception_0, bool bool_2)
	{
		ErrorDialog.GClass1254 exceptionDialogClosure = new ErrorDialog.GClass1254
		{
			exception_0 = exception_0
		};
		SplashScreen.smethod_3();
		ErrorDialog.bool_1 = true;
		base.method_1();
		base.ControlAdded += this.ErrorDialog_ControlAdded;
		base.ControlRemoved += this.ErrorDialog_ControlRemoved;
		this.InitializeComponent();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string text in exceptionDialogClosure.exception_0.ToString().Split(new char[]
		{
			'\n'
		}))
		{
			if (text.Contains("Microsoft.Xna.Framework.Game.Tick"))
			{
				break;
			}
			stringBuilder.AppendLine(text.Trim(new char[]
			{
				'\r'
			}));
		}
		exceptionDialogClosure.string_0 = stringBuilder.ToString();
		this.textBoxDetails.Text = exceptionDialogClosure.string_0;
		exceptionDialogClosure.stackTrace_0 = new StackTrace(exceptionDialogClosure.exception_0);
		if (!bool_2)
		{
			return;
		}
		this.backgroundWorker_0 = new BackgroundWorker();
		this.backgroundWorker_0.DoWork += delegate(object sender, DoWorkEventArgs e)
		{
			GClass1274 gclass = new GClass1274();
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (StackFrame stackFrame in GClass1476.smethod_1(exceptionDialogClosure.stackTrace_0.GetFrames()))
			{
				StringBuilder stringBuilder3 = stringBuilder2;
				string str = "METHOD ";
				MethodBase method = stackFrame.GetMethod();
				stringBuilder3.AppendLine(str + ((method != null) ? method.ToString() : null));
				StringBuilder stringBuilder4 = stringBuilder2;
				string str2 = "Module ";
				Module module = stackFrame.GetMethod().Module;
				stringBuilder4.AppendLine(str2 + ((module != null) ? module.ToString() : null));
				stringBuilder2.AppendLine("Il-Offset: " + stackFrame.GetILOffset().ToString() + " Jit-offset: " + stackFrame.GetNativeOffset().ToString());
				stringBuilder2.AppendLine("IL code ");
				stringBuilder2.AppendLine(GClass1476.smethod_0(stackFrame.GetMethod()));
				stringBuilder2.AppendLine();
				MethodBody methodBody = stackFrame.GetMethod().GetMethodBody();
				List<ExceptionHandlingClause> list = (methodBody != null) ? new List<ExceptionHandlingClause>(methodBody.ExceptionHandlingClauses) : null;
				if (list != null && list.Count != 0)
				{
					stringBuilder2.AppendLine("possible caught exceptions:");
					foreach (ExceptionHandlingClause exceptionHandlingClause in list)
					{
						try
						{
							stringBuilder2.AppendLine(string.Format("catchType:{0}, Flags:{1}, HandlerLength:{2}, HandlerOffset:{3}, TryLength:{4}, TryOffset:{5}", new object[]
							{
								exceptionHandlingClause.CatchType,
								exceptionHandlingClause.Flags,
								exceptionHandlingClause.HandlerLength,
								exceptionHandlingClause.HandlerOffset,
								exceptionHandlingClause.TryLength,
								exceptionHandlingClause.TryOffset
							}));
						}
						catch
						{
							stringBuilder2.AppendLine("Unknown ExceptionType");
						}
					}
					stringBuilder2.AppendLine("ENDMETHOD");
					stringBuilder2.AppendLine();
				}
			}
			gclass.string_1 = stringBuilder2.ToString();
			gclass.string_2 = exceptionDialogClosure.string_0;
			gclass.string_3 = ((exceptionDialogClosure.exception_0 != null) ? exceptionDialogClosure.exception_0.GetType().ToString() : string.Empty);
			GClass1275.smethod_0(gclass);
		};
		this.backgroundWorker_0.RunWorkerAsync();
	}

	// Token: 0x0600424B RID: 16971 RVA: 0x0002F7E2 File Offset: 0x0002D9E2
	private void buttonRestart_Click(object sender, EventArgs e)
	{
		GClass527.smethod_14(false, null);
		base.Close();
	}

	// Token: 0x0600424C RID: 16972 RVA: 0x0002F7F1 File Offset: 0x0002D9F1
	private void buttonReport_Click(object sender, EventArgs e)
	{
		GClass516.Start(GClass526.string_2 + "/forum/viewtopic.php?f=5&t=576");
	}

	// Token: 0x0600424D RID: 16973 RVA: 0x0002F808 File Offset: 0x0002DA08
	private void ErrorDialog_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (e.CloseReason == CloseReason.UserClosing || e.CloseReason == CloseReason.WindowsShutDown)
		{
			GClass527.smethod_15();
		}
	}

	// Token: 0x0600424E RID: 16974 RVA: 0x0002F821 File Offset: 0x0002DA21
	private void pippiBox_Click(object sender, EventArgs e)
	{
		this.textBoxDetails.Visible = !this.textBoxDetails.Visible;
	}

	// Token: 0x0600424F RID: 16975 RVA: 0x0002F83C File Offset: 0x0002DA3C
	private void textBoxDetails_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(this.textBoxDetails.SelectedText))
		{
			this.textBoxDetails.SelectAll();
		}
	}

	// Token: 0x06004250 RID: 16976 RVA: 0x001AB9D0 File Offset: 0x001A9BD0
	private void method_9(Control control_0)
	{
		control_0.MouseLeave += this.ErrorDialog_MouseLeave;
		control_0.ControlAdded += this.ErrorDialog_ControlAdded;
		control_0.ControlRemoved += this.ErrorDialog_ControlRemoved;
		foreach (object obj in control_0.Controls)
		{
			Control control_ = (Control)obj;
			this.method_9(control_);
		}
	}

	// Token: 0x06004251 RID: 16977 RVA: 0x001ABA60 File Offset: 0x001A9C60
	private void method_10(Control control_0)
	{
		control_0.MouseLeave -= this.ErrorDialog_MouseLeave;
		control_0.ControlAdded -= this.ErrorDialog_ControlAdded;
		control_0.ControlRemoved -= this.ErrorDialog_ControlRemoved;
		foreach (object obj in control_0.Controls)
		{
			Control control_ = (Control)obj;
			this.method_10(control_);
		}
	}

	// Token: 0x06004252 RID: 16978 RVA: 0x0002F85B File Offset: 0x0002DA5B
	private void ErrorDialog_ControlAdded(object sender, ControlEventArgs e)
	{
		this.method_9(e.Control);
	}

	// Token: 0x06004253 RID: 16979 RVA: 0x0002F869 File Offset: 0x0002DA69
	private void ErrorDialog_ControlRemoved(object sender, ControlEventArgs e)
	{
		this.method_10(e.Control);
	}

	// Token: 0x06004254 RID: 16980 RVA: 0x001ABAF0 File Offset: 0x001A9CF0
	private void ErrorDialog_MouseLeave(object sender, EventArgs e)
	{
		if (!base.ClientRectangle.Contains(base.PointToClient(Cursor.Position)))
		{
			this.textBoxDetails.Visible = false;
		}
	}

	// Token: 0x04003066 RID: 12390
	private BackgroundWorker backgroundWorker_0;

	// Token: 0x04003067 RID: 12391
	public static bool bool_1;

	// Token: 0x02000918 RID: 2328
	public sealed class GClass1254
	{
		// Token: 0x0400306F RID: 12399
		public Exception exception_0;

		// Token: 0x04003070 RID: 12400
		public StackTrace stackTrace_0;

		// Token: 0x04003071 RID: 12401
		public string string_0;
	}
}
