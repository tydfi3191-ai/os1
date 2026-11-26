using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

// Token: 0x020003CF RID: 975
internal sealed partial class Form0 : Form
{
	// Token: 0x17000216 RID: 534
	// (get) Token: 0x06001EE5 RID: 7909 RVA: 0x00019777 File Offset: 0x00017977
	// (set) Token: 0x06001EE6 RID: 7910 RVA: 0x0001977F File Offset: 0x0001797F
	internal GClass514 Choice { get; private set; }

	// Token: 0x06001EE7 RID: 7911 RVA: 0x0009DDD8 File Offset: 0x0009BFD8
	private static Font smethod_0(float float_0, bool bool_8)
	{
		FontStyle style = bool_8 ? FontStyle.Bold : FontStyle.Regular;
		foreach (string text in new string[]
		{
			"Segoe UI Variable Display",
			"Segoe UI"
		})
		{
			Font font = new Font(text, float_0, style, GraphicsUnit.Point);
			if (string.Equals(font.Name, text, StringComparison.OrdinalIgnoreCase))
			{
				return font;
			}
			font.Dispose();
		}
		return new Font(FontFamily.GenericSansSerif, float_0, style, GraphicsUnit.Point);
	}

	// Token: 0x06001EE8 RID: 7912 RVA: 0x0009DE48 File Offset: 0x0009C048
	private static GraphicsPath smethod_1(RectangleF rectangleF_0, float float_0)
	{
		float num = float_0 * 2f;
		GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddArc(rectangleF_0.X, rectangleF_0.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(rectangleF_0.Right - num, rectangleF_0.Y, num, num, 270f, 90f);
		graphicsPath.AddArc(rectangleF_0.Right - num, rectangleF_0.Bottom - num, num, num, 0f, 90f);
		graphicsPath.AddArc(rectangleF_0.X, rectangleF_0.Bottom - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	// Token: 0x06001EE9 RID: 7913 RVA: 0x00019788 File Offset: 0x00017988
	private static void smethod_2(Graphics graphics_0)
	{
		graphics_0.SmoothingMode = SmoothingMode.AntiAlias;
		graphics_0.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
	}

	// Token: 0x06001EEA RID: 7914 RVA: 0x0009DEF0 File Offset: 0x0009C0F0
	private static GraphicsPath smethod_3()
	{
		GraphicsPath graphicsPath = new GraphicsPath(FillMode.Alternate);
		graphicsPath.StartFigure();
		graphicsPath.AddLine(20.317f, 4.3698f, 15.4319f, 2.8546f);
		graphicsPath.AddLine(15.4319f, 2.8546f, 15.3534f, 2.8917f);
		graphicsPath.AddBezier(15.3534f, 2.8917f, 15.1424f, 3.267f, 14.9087f, 3.7565f, 14.7451f, 4.1412f);
		graphicsPath.AddBezier(14.7451f, 4.1412f, 12.9004f, 3.865f, 11.0651f, 3.865f, 9.2583f, 4.1412f);
		graphicsPath.AddBezier(9.2583f, 4.1412f, 9.0947f, 3.7479f, 8.8525f, 3.267f, 8.6406f, 2.8917f);
		graphicsPath.AddLine(8.6406f, 2.8917f, 8.5621f, 2.8547f);
		graphicsPath.AddLine(8.5621f, 2.8547f, 3.6769f, 4.3697f);
		graphicsPath.AddLine(3.6769f, 4.3697f, 3.6448f, 4.3974f);
		graphicsPath.AddBezier(3.6448f, 4.3974f, 0.5334f, 9.0458f, -0.319f, 13.5799f, 0.0992f, 18.0578f);
		graphicsPath.AddLine(0.0992f, 18.0578f, 0.1304f, 18.1139f);
		graphicsPath.AddBezier(0.1304f, 18.1139f, 2.1832f, 19.6215f, 4.1717f, 20.5367f, 6.1233f, 21.1433f);
		graphicsPath.AddLine(6.1233f, 21.1433f, 6.2075f, 21.1157f);
		graphicsPath.AddBezier(6.2075f, 21.1157f, 6.6691f, 20.4853f, 7.0806f, 19.8205f, 7.4335f, 19.1215f);
		graphicsPath.AddLine(7.4335f, 19.1215f, 7.3919f, 19.0158f);
		graphicsPath.AddBezier(7.3919f, 19.0158f, 6.7391f, 18.7682f, 6.1176f, 18.4663f, 5.5197f, 18.1235f);
		graphicsPath.AddLine(5.5197f, 18.1235f, 5.5121f, 17.9958f);
		graphicsPath.AddBezier(5.5121f, 17.9958f, 5.6379f, 17.9015f, 5.7638f, 17.8035f, 5.8839f, 17.7044f);
		graphicsPath.AddLine(5.8839f, 17.7044f, 5.9615f, 17.6939f);
		graphicsPath.AddBezier(5.9615f, 17.6939f, 9.8893f, 19.4872f, 14.1415f, 19.4872f, 18.0229f, 17.6939f);
		graphicsPath.AddLine(18.0229f, 17.6939f, 18.1014f, 17.7034f);
		graphicsPath.AddBezier(18.1014f, 17.7034f, 18.2216f, 17.8024f, 18.3474f, 17.9015f, 18.4742f, 17.9958f);
		graphicsPath.AddLine(18.4742f, 17.9958f, 18.4676f, 18.1234f);
		graphicsPath.AddLine(18.4676f, 18.1234f, 16.5946f, 19.0148f);
		graphicsPath.AddLine(16.5946f, 19.0148f, 16.5539f, 19.1215f);
		graphicsPath.AddBezier(16.5539f, 19.1215f, 16.9143f, 19.8195f, 17.3258f, 20.4843f, 17.7789f, 21.1147f);
		graphicsPath.AddLine(17.7789f, 21.1147f, 17.8631f, 21.1433f);
		graphicsPath.AddBezier(17.8631f, 21.1433f, 19.8241f, 20.5366f, 21.8126f, 19.6214f, 23.8654f, 18.1139f);
		graphicsPath.AddLine(23.8654f, 18.1139f, 23.8967f, 18.0587f);
		graphicsPath.AddBezier(23.8967f, 18.0587f, 24.3971f, 12.8817f, 23.0585f, 8.3848f, 20.3482f, 4.3983f);
		graphicsPath.AddLine(20.3482f, 4.3983f, 20.317f, 4.3697f);
		graphicsPath.CloseFigure();
		graphicsPath.StartFigure();
		graphicsPath.AddBezier(8.02f, 15.3312f, 6.8375f, 15.3312f, 5.8631f, 14.2455f, 5.8631f, 12.9122f);
		graphicsPath.AddBezier(5.8631f, 12.9122f, 5.8631f, 11.579f, 6.8186f, 10.4933f, 8.0201f, 10.4933f);
		graphicsPath.AddBezier(8.0201f, 10.4933f, 9.2309f, 10.4933f, 10.1958f, 11.5885f, 10.1769f, 12.9123f);
		graphicsPath.AddBezier(10.1769f, 12.9123f, 10.1769f, 14.2455f, 9.2214f, 15.3312f, 8.02f, 15.3312f);
		graphicsPath.CloseFigure();
		graphicsPath.StartFigure();
		graphicsPath.AddBezier(15.9948f, 15.3312f, 14.8123f, 15.3312f, 13.8379f, 14.2455f, 13.8379f, 12.9122f);
		graphicsPath.AddBezier(13.8379f, 12.9122f, 13.8379f, 11.579f, 14.7933f, 10.4933f, 15.9948f, 10.4933f);
		graphicsPath.AddBezier(15.9948f, 10.4933f, 17.2056f, 10.4933f, 18.1705f, 11.5885f, 18.1516f, 12.9123f);
		graphicsPath.AddBezier(18.1516f, 12.9123f, 18.1516f, 14.2455f, 17.2056f, 15.3312f, 15.9948f, 15.3312f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	// Token: 0x06001EEB RID: 7915 RVA: 0x0009E4A8 File Offset: 0x0009C6A8
	private static void smethod_4(Graphics graphics_0, RectangleF rectangleF_0, Color color_11, float float_0)
	{
		using (Pen pen = new Pen(color_11, float_0)
		{
			StartCap = LineCap.Round,
			EndCap = LineCap.Round,
			LineJoin = LineJoin.Round
		})
		{
			graphics_0.DrawLines(pen, new PointF[]
			{
				new PointF(rectangleF_0.X + rectangleF_0.Width * 0.27f, rectangleF_0.Y + rectangleF_0.Height * 0.53f),
				new PointF(rectangleF_0.X + rectangleF_0.Width * 0.44f, rectangleF_0.Y + rectangleF_0.Height * 0.69f),
				new PointF(rectangleF_0.X + rectangleF_0.Width * 0.74f, rectangleF_0.Y + rectangleF_0.Height * 0.35f)
			});
		}
	}

	// Token: 0x06001EEC RID: 7916 RVA: 0x0009E5A0 File Offset: 0x0009C7A0
	internal Form0(string string_1, bool bool_8, bool bool_9, bool bool_10, string string_2, string string_3, Func<string, bool> func_1)
	{
		Form0 <>4__this = this;
		this.func_0 = func_1;
		this.bool_0 = bool_10;
		base.SuspendLayout();
		this.Text = "nekiosu";
		base.AutoScaleDimensions = new SizeF(96f, 96f);
		base.AutoScaleMode = AutoScaleMode.Dpi;
		base.ClientSize = new Size(640, 438);
		base.FormBorderStyle = FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.StartPosition = FormStartPosition.Manual;
		this.BackColor = Form0.color_0;
		this.ForeColor = Form0.color_7;
		this.Font = Form0.smethod_0(10.5f, false);
		try
		{
			base.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
		}
		catch (Exception)
		{
		}
		base.Controls.Add(Form0.smethod_9("nekiosu", Form0.smethod_0(30f, true), Form0.color_5, Form0.color_0, 28, 22, 400, 62));
		if (string_3 != null)
		{
			Label label = Form0.smethod_9(string_3, this.Font, Form0.color_8, Form0.color_0, 418, 41, 200, 24);
			label.TextAlign = ContentAlignment.MiddleRight;
			base.Controls.Add(label);
		}
		Form0.Class1 @class = new Form0.Class1
		{
			Location = new Point(22, 100),
			Size = new Size(596, 180)
		};
		@class.Controls.Add(Form0.smethod_9("your osu! folder", Form0.smethod_0(14f, true), Form0.color_7, Form0.color_1, 18, 14, 540, 30));
		@class.Controls.Add(Form0.smethod_9("nekiosu runs on your current osu! install.", this.Font, Form0.color_8, Form0.color_1, 19, 48, 560, 22));
		@class.Controls.Add(Form0.smethod_9("your own scores and settings aren't changed or touched.", this.Font, Form0.color_8, Form0.color_1, 19, 69, 560, 22));
		Form0.Class1 class2 = new Form0.Class1
		{
			Location = new Point(20, 102),
			Size = new Size(456, 34),
			color_0 = Form0.color_3,
			float_0 = 6f
		};
		this.textBox_0 = new TextBox
		{
			Location = new Point(12, 7),
			Size = new Size(432, 22),
			BackColor = Form0.color_3,
			ForeColor = Form0.color_7,
			BorderStyle = BorderStyle.None,
			Font = Form0.smethod_0(11f, false),
			Text = (string_1 ?? string.Empty)
		};
		this.textBox_0.TextChanged += delegate(object sender, EventArgs e)
		{
			<>4__this.method_1();
		};
		class2.Controls.Add(this.textBox_0);
		@class.Controls.Add(class2);
		Form0.Control0 control = Form0.smethod_10("browse...", 484, 102, 94, 34, false);
		control.BackColor = Form0.color_1;
		control.Click += delegate(object sender, EventArgs e)
		{
			<>4__this.method_2();
		};
		@class.Controls.Add(control);
		this.control2_0 = new Form0.Control2
		{
			Location = new Point(20, 144),
			Size = new Size(556, 26),
			Font = Form0.smethod_0(11f, false),
			ForeColor = Form0.color_9,
			BackColor = Form0.color_1
		};
		@class.Controls.Add(this.control2_0);
		base.Controls.Add(@class);
		this.control1_0 = new Form0.Control1
		{
			Text = "enable internet (osu!direct, beatmap updates and online rankings)",
			Location = new Point(24, 296),
			Size = new Size(594, 28),
			ForeColor = Color.FromArgb(214, 218, 230),
			Font = Form0.smethod_0(10.5f, false),
			bool_0 = !bool_8
		};
		base.Controls.Add(this.control1_0);
		int int_ = this.control1_0.Left + 20 + (int)((float)TextRenderer.MeasureText("enable internet (osu!direct, beatmap updates and ", this.control1_0.Font, Size.Empty, TextFormatFlags.NoPadding).Width * 96f / (float)base.DeviceDpi);
		base.Controls.Add(Form0.smethod_9("(requires api key)", Form0.smethod_0(8.5f, false), Form0.color_8, Form0.color_0, int_, 321, 200, 16));
		this.control1_1 = new Form0.Control1
		{
			Text = "don't show this window on start (hold shift to open it)",
			Location = new Point(24, 338),
			Size = new Size(594, 28),
			ForeColor = Color.FromArgb(214, 218, 230),
			Font = Form0.smethod_0(10.5f, false),
			bool_0 = bool_9
		};
		base.Controls.Add(this.control1_1);
		this.label_1 = Form0.smethod_9(string.Empty, this.Font, Form0.color_7, Form0.color_0, 24, 374, 594, 40);
		this.label_1.AutoEllipsis = false;
		this.label_1.Visible = false;
		base.Controls.Add(this.label_1);
		this.control0_1 = Form0.smethod_10("check for updates", 22, 380, 164, 38, false);
		this.control0_1.Click += delegate(object sender, EventArgs e)
		{
			<>4__this.method_3();
		};
		base.Controls.Add(this.control0_1);
		this.label_0 = Form0.smethod_9(string.Empty, Form0.smethod_0(9.5f, false), Form0.color_8, Form0.color_0, 194, 380, 154, 38);
		this.label_0.TextAlign = ContentAlignment.MiddleLeft;
		base.Controls.Add(this.label_0);
		this.control0_2 = Form0.smethod_10(string.Empty, 354, 380, 38, 38, false);
		this.control0_2.graphicsPath_0 = Form0.smethod_3();
		this.control0_2.color_0 = Color.FromArgb(88, 101, 242);
		this.control0_2.Visible = false;
		this.control0_2.Click += delegate(object sender, EventArgs e)
		{
			if (!GClass516.smethod_23(<>4__this.string_0))
			{
				<>4__this.method_7("could not open the browser.", Form0.color_10);
			}
		};
		new ToolTip().SetToolTip(this.control0_2, "nekiosu's discord");
		base.Controls.Add(this.control0_2);
		Form0.Control0 control2 = Form0.smethod_10("exit", 400, 380, 100, 38, false);
		control2.Font = Form0.smethod_0(11f, true);
		control2.Click += delegate(object sender, EventArgs e)
		{
			<>4__this.Close();
		};
		base.Controls.Add(control2);
		this.control0_0 = Form0.smethod_10("play", 510, 380, 108, 38, true);
		this.control0_0.Font = Form0.smethod_0(11.5f, true);
		this.control0_0.Click += delegate(object sender, EventArgs e)
		{
			<>4__this.Play();
		};
		base.Controls.Add(this.control0_0);
		base.AcceptButton = this.control0_0;
		base.CancelButton = control2;
		this.list_0.AddRange(new Control[]
		{
			this.control0_1,
			this.label_0,
			this.control0_2,
			control2,
			this.control0_0
		});
		base.Shown += delegate(object sender, EventArgs e)
		{
			if (<>4__this.WindowState == FormWindowState.Minimized)
			{
				<>4__this.WindowState = FormWindowState.Normal;
			}
			Form0.smethod_7(<>4__this);
			<>4__this.ActiveControl = (func_1(<>4__this.FolderText) ? <>4__this.control0_0 : <>4__this.textBox_0);
			<>4__this.method_3();
		};
		base.ResumeLayout(false);
		base.PerformLayout();
		this.method_1();
	}

	// Token: 0x06001EED RID: 7917 RVA: 0x0009ED6C File Offset: 0x0009CF6C
	internal static void smethod_5()
	{
		try
		{
			Thread thread = new Thread(delegate()
			{
				try
				{
					using (Form window = new Form())
					{
						window.Text = "nekiosu";
						window.SuspendLayout();
						window.AutoScaleDimensions = new SizeF(96f, 96f);
						window.AutoScaleMode = AutoScaleMode.Dpi;
						window.ClientSize = new Size(360, 90);
						window.FormBorderStyle = FormBorderStyle.FixedSingle;
						window.MaximizeBox = false;
						window.MinimizeBox = false;
						window.ControlBox = false;
						window.BackColor = Form0.color_0;
						window.ForeColor = Form0.color_7;
						window.Font = Form0.smethod_0(10.5f, false);
						try
						{
							window.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
						}
						catch (Exception)
						{
						}
						window.Controls.Add(Form0.smethod_9("starting...", Form0.smethod_0(11f, false), Form0.color_7, Form0.color_0, 20, 30, 320, 30));
						window.ResumeLayout(false);
						window.PerformLayout();
						window.Load += delegate(object sender, EventArgs e)
						{
							Form0.smethod_8(window);
							if (Form0.bool_7)
							{
								window.BeginInvoke(new MethodInvoker(window.Close));
							}
						};
						Form0.form_0 = window;
						Application.Run(window);
					}
				}
				catch (Exception)
				{
				}
				finally
				{
					Form0.form_0 = null;
				}
			});
			thread.IsBackground = true;
			thread.SetApartmentState(ApartmentState.STA);
			thread.Start();
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06001EEE RID: 7918 RVA: 0x0009EDC8 File Offset: 0x0009CFC8
	internal static void smethod_6()
	{
		Form0.bool_7 = true;
		Form form = Form0.form_0;
		try
		{
			if (form != null && form.IsHandleCreated)
			{
				form.BeginInvoke(new MethodInvoker(form.Close));
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06001EEF RID: 7919
	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	// Token: 0x06001EF0 RID: 7920
	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr intptr_0, IntPtr intptr_1);

	// Token: 0x06001EF1 RID: 7921
	[DllImport("user32.dll")]
	private static extern bool AttachThreadInput(uint uint_0, uint uint_1, bool bool_8);

	// Token: 0x06001EF2 RID: 7922
	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr intptr_0);

	// Token: 0x06001EF3 RID: 7923
	[DllImport("kernel32.dll")]
	private static extern uint GetCurrentThreadId();

	// Token: 0x06001EF4 RID: 7924 RVA: 0x0009EE18 File Offset: 0x0009D018
	internal static void smethod_7(Form form_1)
	{
		try
		{
			IntPtr foregroundWindow = Form0.GetForegroundWindow();
			uint num = (foregroundWindow == IntPtr.Zero) ? 0U : Form0.GetWindowThreadProcessId(foregroundWindow, IntPtr.Zero);
			uint currentThreadId = Form0.GetCurrentThreadId();
			bool flag = num != 0U && num != currentThreadId && Form0.AttachThreadInput(currentThreadId, num, true);
			try
			{
				form_1.TopMost = true;
				form_1.TopMost = false;
				Form0.SetForegroundWindow(form_1.Handle);
				form_1.BringToFront();
				form_1.Activate();
			}
			finally
			{
				if (flag)
				{
					Form0.AttachThreadInput(currentThreadId, num, false);
				}
			}
		}
		catch (Exception)
		{
			form_1.Activate();
		}
	}

	// Token: 0x06001EF5 RID: 7925 RVA: 0x00019798 File Offset: 0x00017998
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		base.WindowState = FormWindowState.Normal;
		Form0.smethod_8(this);
	}

	// Token: 0x06001EF6 RID: 7926 RVA: 0x0009EEBC File Offset: 0x0009D0BC
	internal static void smethod_8(Form form_1)
	{
		Rectangle workingArea = Screen.FromPoint(Cursor.Position).WorkingArea;
		form_1.StartPosition = FormStartPosition.Manual;
		form_1.Location = new Point(workingArea.Left + Math.Max(0, (workingArea.Width - form_1.Width) / 2), workingArea.Top + Math.Max(0, (workingArea.Height - form_1.Height) / 2));
	}

	// Token: 0x06001EF7 RID: 7927 RVA: 0x0009EF28 File Offset: 0x0009D128
	private void method_0(bool bool_8)
	{
		this.label_1.Visible = bool_8;
		if (bool_8 == this.bool_3)
		{
			return;
		}
		this.bool_3 = bool_8;
		int num = (int)Math.Round((double)((float)(40 * base.DeviceDpi) / 96f)) * (bool_8 ? 1 : -1);
		foreach (Control control in this.list_0)
		{
			control.Top += num;
		}
		base.ClientSize = new Size(base.ClientSize.Width, base.ClientSize.Height + num);
	}

	// Token: 0x06001EF8 RID: 7928 RVA: 0x0009EFE8 File Offset: 0x0009D1E8
	private static Label smethod_9(string string_1, Font font_0, Color color_11, Color color_12, int int_0, int int_1, int int_2, int int_3)
	{
		return new Label
		{
			Text = string_1,
			Font = font_0,
			ForeColor = color_11,
			BackColor = color_12,
			Location = new Point(int_0, int_1),
			Size = new Size(int_2, int_3),
			AutoEllipsis = true
		};
	}

	// Token: 0x06001EF9 RID: 7929 RVA: 0x0009F03C File Offset: 0x0009D23C
	private static Form0.Control0 smethod_10(string string_1, int int_0, int int_1, int int_2, int int_3, bool bool_8)
	{
		return new Form0.Control0
		{
			Text = string_1,
			Location = new Point(int_0, int_1),
			Size = new Size(int_2, int_3),
			bool_0 = bool_8,
			Font = Form0.smethod_0(10.5f, false)
		};
	}

	// Token: 0x17000217 RID: 535
	// (get) Token: 0x06001EFA RID: 7930 RVA: 0x000197AE File Offset: 0x000179AE
	private string FolderText
	{
		get
		{
			return this.textBox_0.Text.Trim().Trim(new char[]
			{
				'"'
			});
		}
	}

	// Token: 0x06001EFB RID: 7931 RVA: 0x0009F08C File Offset: 0x0009D28C
	private void method_1()
	{
		if (this.control0_0 == null)
		{
			return;
		}
		string folderText = this.FolderText;
		bool flag = this.func_0(folderText);
		this.control2_0.bool_1 = (folderText.Length > 0);
		this.control2_0.bool_0 = flag;
		if (folderText.Length == 0)
		{
			this.control2_0.Text = "choose the folder that has osu!.exe in it.";
			this.control2_0.ForeColor = Form0.color_8;
		}
		else if (flag)
		{
			this.control2_0.Text = "found an osu! folder.";
			this.control2_0.ForeColor = Form0.color_9;
		}
		else if (!Directory.Exists(folderText))
		{
			this.control2_0.Text = "this folder does not exist.";
			this.control2_0.ForeColor = Form0.color_10;
		}
		else
		{
			this.control2_0.Text = "not an osu! install: osu!.exe and its library files should be in it.";
			this.control2_0.ForeColor = Form0.color_10;
		}
		this.control2_0.Invalidate();
		this.control0_0.Enabled = (flag && !this.bool_5 && !this.bool_6);
	}

	// Token: 0x06001EFC RID: 7932 RVA: 0x0009F19C File Offset: 0x0009D39C
	private void method_2()
	{
		using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
		{
			folderBrowserDialog.Description = "choose your osu! folder (the one with osu!.exe in it).";
			folderBrowserDialog.ShowNewFolderButton = false;
			string text = this.FolderText;
			if (text.Length == 0 || !Directory.Exists(text))
			{
				text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "osu!");
			}
			if (Directory.Exists(text))
			{
				folderBrowserDialog.SelectedPath = text;
			}
			if (folderBrowserDialog.ShowDialog(this) == DialogResult.OK)
			{
				this.textBox_0.Text = folderBrowserDialog.SelectedPath;
			}
		}
	}

	// Token: 0x06001EFD RID: 7933 RVA: 0x0009F230 File Offset: 0x0009D430
	private void Play()
	{
		if (this.bool_5 || this.bool_6)
		{
			return;
		}
		if (this.gclass520_0 != null && !this.bool_1 && !this.bool_4)
		{
			this.bool_1 = true;
			this.bool_2 = true;
			this.method_3();
			return;
		}
		this.Choice = new GClass514
		{
			string_0 = this.FolderText,
			bool_0 = !this.control1_0.bool_0,
			bool_1 = this.control1_1.bool_0
		};
		base.Close();
	}

	// Token: 0x06001EFE RID: 7934 RVA: 0x0009F2C0 File Offset: 0x0009D4C0
	private void method_3()
	{
		if (this.bool_4)
		{
			return;
		}
		GClass519.GClass520 pending = this.gclass520_0;
		if (pending == null && !GClass519.smethod_1())
		{
			this.method_7("no internet: update check skipped.", Form0.color_8);
			return;
		}
		this.method_6(true);
		this.method_7((pending == null) ? "checking for updates..." : "getting the changelog...", Form0.color_8);
		new Thread(delegate()
		{
			try
			{
				if (pending == null)
				{
					GClass519.GClass521 found = GClass519.smethod_0(GClass515.UsageId);
					this.method_8(delegate
					{
						this.method_5(found);
					});
				}
				else
				{
					string changelog = GClass519.smethod_2();
					bool confirmed = false;
					this.Invoke(new MethodInvoker(delegate()
					{
						Form0.Enum0 @enum = this.method_4(pending.string_0, changelog);
						confirmed = (@enum == Form0.Enum0.Update);
						if (!confirmed)
						{
							this.method_6(false);
							this.method_7("version " + pending.string_0 + " is out.", this.bool_6 ? Form0.color_10 : Form0.color_5);
							bool flag = this.bool_2 && @enum == Form0.Enum0.Later;
							this.bool_2 = false;
							if (flag)
							{
								this.Play();
								return;
							}
						}
						else
						{
							this.bool_2 = false;
							this.bool_5 = true;
							this.method_1();
							this.method_7("downloading...", Form0.color_8);
						}
					}));
					if (confirmed)
					{
						byte[] exe = GClass519.Download(pending, delegate(double double_0)
						{
							this.method_8(delegate
							{
								this.method_7("downloading... " + ((int)(double_0 * 100.0)).ToString() + "%", Form0.color_8);
							});
						});
						this.method_8(delegate
						{
							this.method_7("restarting...", Form0.color_8);
							try
							{
								GClass519.smethod_3(exe, pending.string_0);
							}
							catch (Exception ex2)
							{
								this.method_6(false);
								this.method_7("could not install: " + ex2.Message, Form0.color_10);
							}
						});
					}
				}
			}
			catch (Exception ex)
			{
				string text = (ex is InvalidOperationException) ? ex.Message : "the update failed.";
				this.method_8(delegate
				{
					this.method_6(false);
					this.method_7((pending == null) ? "could not check for updates." : text, (pending == null) ? Form0.color_8 : Form0.color_10);
					if (this.bool_2)
					{
						this.bool_2 = false;
						this.Play();
					}
				});
			}
		})
		{
			IsBackground = true
		}.Start();
	}

	// Token: 0x06001EFF RID: 7935 RVA: 0x0009F354 File Offset: 0x0009D554
	internal static bool smethod_11(GClass519.GClass520 gclass520_1)
	{
		string string_ = null;
		try
		{
			string_ = GClass519.smethod_2();
		}
		catch (Exception)
		{
		}
		Form0.Enum0 @enum = Form0.smethod_12(null, gclass520_1.string_0, string_, true);
		if (@enum != Form0.Enum0.Update)
		{
			return @enum == Form0.Enum0.Later;
		}
		string failure = null;
		using (Form dialog = new Form())
		{
			dialog.Text = "nekiosu " + gclass520_1.string_0;
			dialog.SuspendLayout();
			dialog.AutoScaleDimensions = new SizeF(96f, 96f);
			dialog.AutoScaleMode = AutoScaleMode.Dpi;
			dialog.ClientSize = new Size(360, 90);
			dialog.FormBorderStyle = FormBorderStyle.FixedSingle;
			dialog.MaximizeBox = false;
			dialog.MinimizeBox = false;
			dialog.ControlBox = false;
			dialog.Load += delegate(object sender, EventArgs e)
			{
				Form0.smethod_8(dialog);
			};
			dialog.BackColor = Form0.color_0;
			dialog.ForeColor = Form0.color_7;
			dialog.Font = Form0.smethod_0(10.5f, false);
			Label progressText = Form0.smethod_9("downloading...", Form0.smethod_0(11f, false), Form0.color_7, Form0.color_0, 20, 30, 320, 30);
			dialog.Controls.Add(progressText);
			dialog.ResumeLayout(false);
			dialog.PerformLayout();
			dialog.Shown += delegate(object sender, EventArgs e)
			{
				new Thread(delegate()
				{
					try
					{
						byte[] exe = GClass519.Download(gclass520_1, delegate(double double_0)
						{
							dialog.BeginInvoke(new MethodInvoker(delegate()
							{
								progressText.Text = "downloading... " + ((int)(double_0 * 100.0)).ToString() + "%";
							}));
						});
						dialog.Invoke(new MethodInvoker(delegate()
						{
							progressText.Text = "restarting...";
							GClass519.smethod_3(exe, gclass520_1.string_0);
						}));
					}
					catch (Exception ex)
					{
						failure = ((ex is InvalidOperationException) ? ex.Message : "the update failed.");
						dialog.BeginInvoke(new MethodInvoker(dialog.Close));
					}
				})
				{
					IsBackground = true
				}.Start();
			};
			dialog.ShowDialog();
		}
		MessageBox.Show("Could not update: " + (failure ?? "the update failed.") + "\nnekiosu starts as it is.", "nekiosu", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		return true;
	}

	// Token: 0x06001F00 RID: 7936 RVA: 0x000197D0 File Offset: 0x000179D0
	private Form0.Enum0 method_4(string string_1, string string_2)
	{
		return Form0.smethod_12(this, string_1, string_2, this.bool_2);
	}

	// Token: 0x06001F01 RID: 7937 RVA: 0x0009F5F8 File Offset: 0x0009D7F8
	internal static Form0.Enum0 smethod_12(IWin32Window iwin32Window_0, string string_1, string string_2, bool bool_8)
	{
		Form0.Enum0 result;
		using (Form dialog = new Form())
		{
			dialog.Text = "nekiosu " + string_1;
			dialog.SuspendLayout();
			dialog.AutoScaleDimensions = new SizeF(96f, 96f);
			dialog.AutoScaleMode = AutoScaleMode.Dpi;
			dialog.ClientSize = new Size(520, 400);
			dialog.FormBorderStyle = FormBorderStyle.FixedSingle;
			dialog.MaximizeBox = false;
			dialog.MinimizeBox = false;
			dialog.ShowInTaskbar = false;
			dialog.StartPosition = FormStartPosition.CenterParent;
			if (iwin32Window_0 == null)
			{
				dialog.Load += delegate(object sender, EventArgs e)
				{
					Form0.smethod_8(dialog);
				};
			}
			dialog.ShowInTaskbar = (iwin32Window_0 == null);
			dialog.BackColor = Form0.color_0;
			dialog.ForeColor = Form0.color_7;
			dialog.Font = Form0.smethod_0(10.5f, false);
			try
			{
				dialog.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
			}
			catch (Exception)
			{
			}
			dialog.Controls.Add(Form0.smethod_9(bool_8 ? ("update to " + string_1 + " before playing?") : ("what's new in " + string_1), Form0.smethod_0(14f, true), Form0.color_7, Form0.color_0, 20, 14, 480, 30));
			Form0.Class1 @class = new Form0.Class1
			{
				Location = new Point(20, 52),
				Size = new Size(480, 280),
				color_0 = Form0.color_3,
				float_0 = 6f
			};
			TextBox notes = new TextBox
			{
				Location = new Point(10, 8),
				Size = new Size(460, 264),
				Multiline = true,
				ReadOnly = true,
				ScrollBars = ScrollBars.Vertical,
				BorderStyle = BorderStyle.None,
				BackColor = Form0.color_3,
				ForeColor = Form0.color_7,
				Font = Form0.smethod_0(10.5f, false),
				Text = (string.IsNullOrEmpty(string_2) ? "(no notes)" : string_2.Replace("\r\n", "\n").Replace("\n", "\r\n"))
			};
			@class.Controls.Add(notes);
			dialog.Controls.Add(@class);
			Form0.Control0 control = Form0.smethod_10(bool_8 ? "play" : "not now", 282, 346, 100, 38, false);
			control.DialogResult = DialogResult.No;
			control.Click += delegate(object sender, EventArgs e)
			{
				dialog.DialogResult = DialogResult.No;
			};
			dialog.Controls.Add(control);
			Form0.Control0 update = Form0.smethod_10("update", 392, 346, 108, 38, true);
			update.Font = Form0.smethod_0(11.5f, true);
			update.DialogResult = DialogResult.OK;
			update.Click += delegate(object sender, EventArgs e)
			{
				dialog.DialogResult = DialogResult.OK;
			};
			dialog.Controls.Add(update);
			dialog.AcceptButton = update;
			dialog.KeyPreview = true;
			dialog.KeyDown += delegate(object sender, KeyEventArgs e)
			{
				if (e.KeyCode == Keys.Escape)
				{
					dialog.DialogResult = DialogResult.Cancel;
				}
			};
			dialog.Shown += delegate(object sender, EventArgs e)
			{
				if (iwin32Window_0 == null)
				{
					Form0.smethod_7(dialog);
				}
				dialog.ActiveControl = update;
				notes.SelectionLength = 0;
			};
			dialog.ResumeLayout(false);
			dialog.PerformLayout();
			DialogResult dialogResult = (iwin32Window_0 == null) ? dialog.ShowDialog() : dialog.ShowDialog(iwin32Window_0);
			result = ((dialogResult == DialogResult.OK) ? Form0.Enum0.Update : ((dialogResult == DialogResult.No) ? Form0.Enum0.Later : Form0.Enum0.Closed));
		}
		return result;
	}

	// Token: 0x06001F02 RID: 7938 RVA: 0x0009FB00 File Offset: 0x0009DD00
	private void method_5(GClass519.GClass521 gclass521_0)
	{
		this.gclass520_0 = gclass521_0.gclass520_0;
		this.bool_6 = (gclass521_0.bool_0 || gclass521_0.bool_1);
		this.method_6(false);
		this.control0_1.Text = ((this.gclass520_0 != null) ? "update now" : "check for updates");
		if (gclass521_0.bool_0)
		{
			this.method_7("nekiosu is off for now.", Form0.color_10);
		}
		else if (gclass521_0.bool_1)
		{
			this.method_7((this.gclass520_0 != null) ? ("update to " + this.gclass520_0.string_0 + " to play.") : "this version has to update.", Form0.color_10);
		}
		else if (this.gclass520_0 != null)
		{
			this.method_7("version " + this.gclass520_0.string_0 + " is out.", Form0.color_5);
		}
		else
		{
			this.method_7("nekiosu is up to date.", Form0.color_9);
		}
		this.string_0 = gclass521_0.string_1;
		this.control0_2.Visible = (this.string_0 != null);
		this.label_1.Text = (gclass521_0.string_0 ?? string.Empty);
		this.label_1.ForeColor = (this.bool_6 ? Form0.color_10 : Form0.color_7);
		this.method_0(!string.IsNullOrEmpty(gclass521_0.string_0));
		if (this.bool_0 && this.gclass520_0 != null && !gclass521_0.bool_0)
		{
			this.bool_0 = false;
			base.BeginInvoke(new MethodInvoker(this.method_3));
		}
	}

	// Token: 0x06001F03 RID: 7939 RVA: 0x000197E0 File Offset: 0x000179E0
	private void method_6(bool bool_8)
	{
		this.bool_4 = bool_8;
		if (!bool_8)
		{
			this.bool_5 = false;
		}
		this.control0_1.Enabled = !bool_8;
		this.method_1();
	}

	// Token: 0x06001F04 RID: 7940 RVA: 0x00019808 File Offset: 0x00017A08
	private void method_7(string string_1, Color color_11)
	{
		this.label_0.Text = string_1;
		this.label_0.ForeColor = color_11;
	}

	// Token: 0x06001F05 RID: 7941 RVA: 0x0009FC8C File Offset: 0x0009DE8C
	private void method_8(MethodInvoker methodInvoker_0)
	{
		try
		{
			if (!base.IsDisposed)
			{
				base.BeginInvoke(methodInvoker_0);
			}
		}
		catch (InvalidOperationException)
		{
		}
	}

	// Token: 0x04000FE1 RID: 4065
	private static readonly Color color_0 = Color.FromArgb(21, 24, 36);

	// Token: 0x04000FE2 RID: 4066
	private static readonly Color color_1 = Color.FromArgb(28, 32, 48);

	// Token: 0x04000FE3 RID: 4067
	private static readonly Color color_2 = Color.FromArgb(48, 54, 76);

	// Token: 0x04000FE4 RID: 4068
	private static readonly Color color_3 = Color.FromArgb(16, 18, 27);

	// Token: 0x04000FE5 RID: 4069
	private static readonly Color color_4 = Color.FromArgb(38, 43, 62);

	// Token: 0x04000FE6 RID: 4070
	private static readonly Color color_5 = Color.FromArgb(79, 179, 246);

	// Token: 0x04000FE7 RID: 4071
	private static readonly Color color_6 = Color.FromArgb(79, 139, 246);

	// Token: 0x04000FE8 RID: 4072
	private static readonly Color color_7 = Color.FromArgb(242, 244, 248);

	// Token: 0x04000FE9 RID: 4073
	private static readonly Color color_8 = Color.FromArgb(170, 176, 192);

	// Token: 0x04000FEA RID: 4074
	private static readonly Color color_9 = Color.FromArgb(93, 210, 122);

	// Token: 0x04000FEB RID: 4075
	private static readonly Color color_10 = Color.FromArgb(255, 120, 120);

	// Token: 0x04000FEC RID: 4076
	private readonly Func<string, bool> func_0;

	// Token: 0x04000FED RID: 4077
	private readonly Form0.Control2 control2_0;

	// Token: 0x04000FEE RID: 4078
	private readonly TextBox textBox_0;

	// Token: 0x04000FEF RID: 4079
	private readonly Form0.Control1 control1_0;

	// Token: 0x04000FF0 RID: 4080
	private readonly Form0.Control1 control1_1;

	// Token: 0x04000FF1 RID: 4081
	private bool bool_0;

	// Token: 0x04000FF2 RID: 4082
	private bool bool_1;

	// Token: 0x04000FF3 RID: 4083
	private bool bool_2;

	// Token: 0x04000FF4 RID: 4084
	private readonly Form0.Control0 control0_0;

	// Token: 0x04000FF5 RID: 4085
	private readonly Form0.Control0 control0_1;

	// Token: 0x04000FF6 RID: 4086
	private readonly Label label_0;

	// Token: 0x04000FF7 RID: 4087
	private readonly Label label_1;

	// Token: 0x04000FF8 RID: 4088
	private readonly List<Control> list_0 = new List<Control>();

	// Token: 0x04000FF9 RID: 4089
	private bool bool_3;

	// Token: 0x04000FFA RID: 4090
	private readonly Form0.Control0 control0_2;

	// Token: 0x04000FFB RID: 4091
	private string string_0;

	// Token: 0x04000FFC RID: 4092
	private GClass519.GClass520 gclass520_0;

	// Token: 0x04000FFD RID: 4093
	private bool bool_4;

	// Token: 0x04000FFE RID: 4094
	private bool bool_5;

	// Token: 0x04000FFF RID: 4095
	private bool bool_6;

	// Token: 0x04001001 RID: 4097
	private static Form form_0;

	// Token: 0x04001002 RID: 4098
	private static volatile bool bool_7;

	// Token: 0x020003D0 RID: 976
	private sealed class Class1 : Panel
	{
		// Token: 0x06001F07 RID: 7943 RVA: 0x00019822 File Offset: 0x00017A22
		public Class1()
		{
			this.DoubleBuffered = true;
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x0009FDA4 File Offset: 0x0009DFA4
		protected override void OnPaint(PaintEventArgs e)
		{
			Form0.smethod_2(e.Graphics);
			using (GraphicsPath graphicsPath = Form0.smethod_1(new RectangleF(0.5f, 0.5f, (float)base.Width - 1.5f, (float)base.Height - 1.5f), this.float_0))
			{
				using (SolidBrush solidBrush = new SolidBrush(this.color_0))
				{
					using (Pen pen = new Pen(this.color_1))
					{
						e.Graphics.FillPath(solidBrush, graphicsPath);
						e.Graphics.DrawPath(pen, graphicsPath);
					}
				}
			}
		}

		// Token: 0x04001003 RID: 4099
		public Color color_0 = Form0.color_1;

		// Token: 0x04001004 RID: 4100
		public Color color_1 = Form0.color_2;

		// Token: 0x04001005 RID: 4101
		public float float_0 = 10f;
	}

	// Token: 0x020003D1 RID: 977
	private sealed class Control0 : Control, IButtonControl
	{
		// Token: 0x06001F09 RID: 7945 RVA: 0x00019852 File Offset: 0x00017A52
		public Control0()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
			this.Cursor = Cursors.Hand;
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06001F0A RID: 7946 RVA: 0x00019871 File Offset: 0x00017A71
		// (set) Token: 0x06001F0B RID: 7947 RVA: 0x00019879 File Offset: 0x00017A79
		public DialogResult DialogResult { get; set; }

		// Token: 0x06001F0C RID: 7948 RVA: 0x00006E54 File Offset: 0x00005054
		public void NotifyDefault(bool value)
		{
		}

		// Token: 0x06001F0D RID: 7949 RVA: 0x00019882 File Offset: 0x00017A82
		public void PerformClick()
		{
			if (base.Enabled)
			{
				this.OnClick(EventArgs.Empty);
			}
		}

		// Token: 0x06001F0E RID: 7950 RVA: 0x00019897 File Offset: 0x00017A97
		protected override void OnMouseEnter(EventArgs e)
		{
			this.bool_1 = true;
			base.Invalidate();
			base.OnMouseEnter(e);
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x000198AD File Offset: 0x00017AAD
		protected override void OnMouseLeave(EventArgs e)
		{
			this.bool_1 = false;
			this.bool_2 = false;
			base.Invalidate();
			base.OnMouseLeave(e);
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x000198CA File Offset: 0x00017ACA
		protected override void OnMouseDown(MouseEventArgs e)
		{
			this.bool_2 = true;
			base.Invalidate();
			base.OnMouseDown(e);
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x000198E0 File Offset: 0x00017AE0
		protected override void OnMouseUp(MouseEventArgs e)
		{
			this.bool_2 = false;
			base.Invalidate();
			base.OnMouseUp(e);
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x000198F6 File Offset: 0x00017AF6
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.Invalidate();
			base.OnEnabledChanged(e);
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x00019905 File Offset: 0x00017B05
		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Return)
			{
				this.PerformClick();
			}
			base.OnKeyDown(e);
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x0009FE6C File Offset: 0x0009E06C
		protected override void OnPaint(PaintEventArgs e)
		{
			Form0.smethod_2(e.Graphics);
			e.Graphics.Clear(this.BackColor);
			Color color = this.bool_0 ? Form0.color_5 : Form0.color_4;
			if (!base.Enabled)
			{
				color = (this.bool_0 ? Color.FromArgb(52, 78, 104) : Color.FromArgb(30, 34, 50));
			}
			else if (this.bool_2)
			{
				color = ControlPaint.Dark(color, 0.08f);
			}
			else if (this.bool_1)
			{
				color = ControlPaint.Light(color, this.bool_0 ? 0.25f : 0.2f);
			}
			using (GraphicsPath graphicsPath = Form0.smethod_1(new RectangleF(0.5f, 0.5f, (float)base.Width - 1.5f, (float)base.Height - 1.5f), 6f))
			{
				using (SolidBrush solidBrush = new SolidBrush(color))
				{
					e.Graphics.FillPath(solidBrush, graphicsPath);
					if (!this.bool_0)
					{
						using (Pen pen = new Pen(Form0.color_2))
						{
							e.Graphics.DrawPath(pen, graphicsPath);
						}
					}
				}
			}
			if (this.graphicsPath_0 != null)
			{
				RectangleF bounds = this.graphicsPath_0.GetBounds();
				float num = (float)Math.Min(base.Width, base.Height) * 0.5f / Math.Max(bounds.Width, bounds.Height);
				using (GraphicsPath graphicsPath2 = (GraphicsPath)this.graphicsPath_0.Clone())
				{
					using (Matrix matrix = new Matrix())
					{
						using (SolidBrush solidBrush2 = new SolidBrush(this.color_0))
						{
							matrix.Translate((float)base.Width / 2f, (float)base.Height / 2f);
							matrix.Scale(num, num);
							matrix.Translate(-(bounds.X + bounds.Width / 2f), -(bounds.Y + bounds.Height / 2f));
							graphicsPath2.Transform(matrix);
							e.Graphics.FillPath(solidBrush2, graphicsPath2);
						}
					}
				}
				return;
			}
			Color foreColor = (!base.Enabled) ? Color.FromArgb(110, 118, 138) : (this.bool_0 ? Color.White : Form0.color_7);
			TextRenderer.DrawText(e.Graphics, this.Text, this.Font, base.ClientRectangle, foreColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
		}

		// Token: 0x04001006 RID: 4102
		public bool bool_0;

		// Token: 0x04001007 RID: 4103
		public GraphicsPath graphicsPath_0;

		// Token: 0x04001008 RID: 4104
		public Color color_0;

		// Token: 0x04001009 RID: 4105
		private bool bool_1;

		// Token: 0x0400100A RID: 4106
		private bool bool_2;
	}

	// Token: 0x020003D2 RID: 978
	private sealed class Control1 : Control
	{
		// Token: 0x06001F15 RID: 7957 RVA: 0x00019928 File Offset: 0x00017B28
		public Control1()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.Selectable | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
			this.Cursor = Cursors.Hand;
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x00019947 File Offset: 0x00017B47
		protected override void OnClick(EventArgs e)
		{
			this.bool_0 = !this.bool_0;
			base.Invalidate();
			base.OnClick(e);
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x00019965 File Offset: 0x00017B65
		protected override void OnKeyDown(KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Space)
			{
				this.OnClick(EventArgs.Empty);
			}
			base.OnKeyDown(e);
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x000A0140 File Offset: 0x0009E340
		protected override void OnPaint(PaintEventArgs e)
		{
			Form0.smethod_2(e.Graphics);
			e.Graphics.Clear(this.BackColor);
			float num = Math.Min((float)(base.Height - 4), 18f * e.Graphics.DpiY / 96f);
			RectangleF rectangleF_ = new RectangleF(1f, ((float)base.Height - num) / 2f, num, num);
			using (GraphicsPath graphicsPath = Form0.smethod_1(rectangleF_, num * 0.22f))
			{
				if (this.bool_0)
				{
					using (SolidBrush solidBrush = new SolidBrush(Form0.color_6))
					{
						e.Graphics.FillPath(solidBrush, graphicsPath);
						goto IL_CA;
					}
				}
				using (Pen pen = new Pen(Form0.color_8, 1.5f))
				{
					e.Graphics.DrawPath(pen, graphicsPath);
					goto IL_EE;
				}
				IL_CA:
				Form0.smethod_4(e.Graphics, rectangleF_, Color.White, num * 0.12f);
			}
			IL_EE:
			Rectangle bounds = new Rectangle((int)(rectangleF_.Right + num * 0.55f), 0, base.Width - (int)(rectangleF_.Right + num * 0.55f), base.Height);
			TextRenderer.DrawText(e.Graphics, this.Text, this.Font, bounds, this.ForeColor, TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
		}

		// Token: 0x0400100C RID: 4108
		public bool bool_0;
	}

	// Token: 0x020003D3 RID: 979
	private sealed class Control2 : Control
	{
		// Token: 0x06001F19 RID: 7961 RVA: 0x00019983 File Offset: 0x00017B83
		public Control2()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x000A02BC File Offset: 0x0009E4BC
		protected override void OnPaint(PaintEventArgs e)
		{
			Form0.smethod_2(e.Graphics);
			e.Graphics.Clear(this.BackColor);
			int num = 0;
			if (this.bool_1)
			{
				float num2 = Math.Min((float)(base.Height - 2), 18f * e.Graphics.DpiY / 96f);
				RectangleF rectangleF = new RectangleF(0.5f, ((float)base.Height - num2) / 2f, num2, num2);
				using (SolidBrush solidBrush = new SolidBrush(this.ForeColor))
				{
					e.Graphics.FillEllipse(solidBrush, rectangleF);
				}
				if (this.bool_0)
				{
					Form0.smethod_4(e.Graphics, rectangleF, Color.FromArgb(20, 40, 26), num2 * 0.11f);
				}
				else
				{
					using (Pen pen = new Pen(Color.FromArgb(60, 20, 20), num2 * 0.11f)
					{
						StartCap = LineCap.Round,
						EndCap = LineCap.Round
					})
					{
						float num3 = num2 * 0.32f;
						e.Graphics.DrawLine(pen, rectangleF.X + num3, rectangleF.Y + num3, rectangleF.Right - num3, rectangleF.Bottom - num3);
						e.Graphics.DrawLine(pen, rectangleF.Right - num3, rectangleF.Y + num3, rectangleF.X + num3, rectangleF.Bottom - num3);
					}
				}
				num = (int)(num2 * 1.55f);
			}
			TextRenderer.DrawText(e.Graphics, this.Text, this.Font, new Rectangle(num, 0, base.Width - num, base.Height), this.ForeColor, TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
		}

		// Token: 0x0400100D RID: 4109
		public bool bool_0;

		// Token: 0x0400100E RID: 4110
		public bool bool_1;
	}

	// Token: 0x020003D4 RID: 980
	internal enum Enum0
	{
		// Token: 0x04001010 RID: 4112
		Update,
		// Token: 0x04001011 RID: 4113
		Later,
		// Token: 0x04001012 RID: 4114
		Closed
	}
}
