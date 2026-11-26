using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using OpenTK;
using OpenTK.Graphics.ES20;

// Token: 0x02000416 RID: 1046
public sealed class GClass1187 : GClass1186
{
	// Token: 0x060020A7 RID: 8359 RVA: 0x000AF07C File Offset: 0x000AD27C
	internal GClass1187(string string_4) : base(GClass1486.gclass1491_144 ? 16 : 0)
	{
		GClass1187.gclass1187_0 = this;
		this.string_1 = string_4;
		Application.EnableVisualStyles();
		GClass1604.smethod_0(base.method_3().GetWindowHandle());
		NativeWindow.OsuWindowHandle = base.method_3().GetWindowHandle();
		string location = typeof(GClass1187).Assembly.Location;
		try
		{
			GClass1187.smethod_0().Icon = Icon.ExtractAssociatedIcon(location);
		}
		catch
		{
		}
		GClass1187.smethod_0().AllowDrop = !GClass516.IsContained;
		GClass516.smethod_19(GClass1187.smethod_0().Handle);
		GClass1187.smethod_0().FormClosing += this.method_20;
		Control control = GClass1187.smethod_0();
		DragEventHandler value;
		if ((value = GClass1187.<>O.<0>__OnDragEnter) == null)
		{
			value = (GClass1187.<>O.<0>__OnDragEnter = new DragEventHandler(GClass1187.smethod_68));
		}
		control.DragEnter += value;
		Control control2 = GClass1187.smethod_0();
		DragEventHandler value2;
		if ((value2 = GClass1187.<>O.<1>__OnFileDrop) == null)
		{
			value2 = (GClass1187.<>O.<1>__OnFileDrop = new DragEventHandler(GClass1187.smethod_67));
		}
		control2.DragDrop += value2;
		base.method_6(new EventHandler(this.method_17));
		base.method_4(new EventHandler(this.method_18));
		GClass1187.smethod_63(new EventHandler(GClass1187.GClass591.osuGameCallbacks.method_0));
		GClass1187.thread_0 = Thread.CurrentThread;
		if (GClass1486.gclass1493_22 >= 5)
		{
			SplashScreen.smethod_3();
			GClass1486.gclass1493_22.method_6(0);
			GClass1486.smethod_5();
			GClass527.smethod_14(false, null);
		}
		GClass1311.smethod_1(GClass1486.gclass1494_1, GClass1486.gclass1494_20 != GClass526.smethod_0(), new GDelegate130(GClass1187.GClass591.osuGameCallbacks.method_1), GClass466.GetEnglishLocalisation());
		GClass1187.size_0 = GClass1188.smethod_6();
		GClass1187.point_0 = GClass1188.smethod_7();
		GClass1187.int_5 = GClass1188.smethod_5();
		GClass1187.gclass1433_0 = new GClass1433();
		GStruct172 gstruct = GClass1339.smethod_0();
		if (gstruct.method_1(GEnum104.LeftShift) || gstruct.method_1(GEnum104.RightShift) || (GClass527.string_2.Length > 1 && GClass527.string_2[1] == "-config"))
		{
			new Configuration().ShowDialog();
		}
		GClass1187.gclass1387_0 = new GClass1387(GClass1187.gclass1433_0);
		GClass1187.smethod_1();
		GClass1568.SetThreadExecutionState((GClass1568.GEnum240)2147483651U);
		GClass286.Compress(new byte[0]);
	}

	// Token: 0x060020A8 RID: 8360 RVA: 0x000AF2E4 File Offset: 0x000AD4E4
	static GClass1187()
	{
		GClass348 gclass = new GClass348();
		gclass.Method9344(true);
		gclass.SetIdleTimeout(300000);
		gclass.SetMaxWorkerThreads(32);
		gclass.SetMinWorkerThreads(8);
		GClass1187.gclass364_0 = new GClass364(gclass);
		GClass1187.string_2 = "nekiosu";
		GClass1187.int_11 = 0;
	}

	// Token: 0x060020A9 RID: 8361 RVA: 0x0001A6A9 File Offset: 0x000188A9
	internal static GControl3 smethod_0()
	{
		GClass1187 gclass = GClass1187.gclass1187_0;
		GClass1566 gclass2 = ((gclass != null) ? gclass.method_3() : null) as GClass1566;
		if (gclass2 == null)
		{
			return null;
		}
		return gclass2.method_9();
	}

	// Token: 0x060020AA RID: 8362 RVA: 0x0001A6CC File Offset: 0x000188CC
	internal static void smethod_1()
	{
		GClass1519.smethod_15(GClass1486.gclass1494_17.GetValue(), false);
		if (GClass1187.bool_6 && !GClass1187.bool_7)
		{
			GClass1519.gclass1493_3.method_6(0);
		}
	}

	// Token: 0x060020AB RID: 8363 RVA: 0x000AF3F8 File Offset: 0x000AD5F8
	protected override void OnClosed(object sender, EventArgs e)
	{
		Class3.smethod_2();
		if (GClass1187.gdelegate130_3 != null)
		{
			GClass1187.gdelegate130_3();
		}
		GClass1589.smethod_0(false, string.Empty, string.Empty, string.Empty, string.Empty);
		if (GClass1187.genum113_1 == GEnum113.Edit)
		{
			try
			{
				((GClass572)GClass1187.gclass563_0).method_30();
			}
			catch (Exception)
			{
			}
		}
		this.gclass1484_0.method_0(true);
		try
		{
			Class62.Save();
		}
		catch
		{
		}
		try
		{
			if (GClass1187.genum113_1 == GEnum113.Play && !GClass1328.smethod_0())
			{
				GClass567.gclass567_0.method_128();
			}
		}
		catch
		{
		}
		try
		{
			GClass1584.smethod_1();
		}
		catch
		{
		}
		try
		{
			GClass1187.gclass1405_0.Dispose();
		}
		catch
		{
		}
		try
		{
			GClass1187.gclass1405_2.Dispose();
		}
		catch
		{
		}
		try
		{
			GClass1187.gclass1405_3.Dispose();
		}
		catch
		{
		}
		try
		{
			if (GClass1486.gclass1491_117)
			{
				GClass1343.Disconnect();
			}
		}
		catch
		{
		}
		Cursor.Show();
		Cursor.Clip = GClass1328.rectangle_0;
		try
		{
			Directory.Delete(GClass1279.smethod_0(), true);
		}
		catch
		{
		}
		try
		{
			if (!GClass584.smethod_1())
			{
				try
				{
					Directory.Delete(GClass584.smethod_0(), true);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		try
		{
			Class124.smethod_4();
		}
		catch
		{
		}
		try
		{
			Class160.smethod_22();
			GClass1627.BASS_Free();
		}
		catch
		{
		}
		try
		{
			GClass1328.smethod_10();
		}
		catch
		{
		}
		base.OnClosed(sender, e);
	}

	// Token: 0x060020AC RID: 8364 RVA: 0x000AF5F4 File Offset: 0x000AD7F4
	protected override void OnLoad()
	{
		Class2.Start();
		Class2.Stage = "start-up";
		if (!string.IsNullOrEmpty(GClass1486.gclass1494_23.GetValue()))
		{
			GClass1479.userName = GClass1486.gclass1494_23.GetValue();
		}
		GClass1479.gameVersion = GClass526.smethod_0();
		GControl1.autoResetEvent_0.WaitOne(5000);
		this.method_12();
		GClass1187.gclass1382_0 = new GClass1382(1);
		GClass1187.gclass1380_0 = GClass1380.smethod_7(new byte[]
		{
			byte.MaxValue,
			byte.MaxValue,
			byte.MaxValue,
			byte.MaxValue
		}, 1, 1);
		GClass1187.gclass1383_0 = new GClass1383();
		GClass1187.ginterface29_0 = GClass1187.smethod_3(new GDelegate130(GClass1187.GClass591.osuGameCallbacks.method_4));
		this.gclass1410_0 = new GClass1410();
		this.gclass1410_0.bool_0 = GClass1486.gclass1491_131;
		this.gclass1410_0.method_0(new GClass1410.GDelegate117(GClass1187.GClass591.osuGameCallbacks.method_5));
		this.gclass1410_0.method_1();
		this.gclass1190_0 = new GClass1190();
		this.gclass1190_0.method_0(new Action(GClass1187.GClass591.osuGameCallbacks.method_6));
		this.gclass1190_0.method_1();
		this.gclass1484_0 = new GClass1484();
		GClass1187.bool_20 = (File.Exists("osu!gameplay.dll") && File.Exists("osu!ui.dll"));
		GClass1417.smethod_13();
		GClass567.smethod_1(GClass565.gclass1494_0);
		GClass1187.smethod_29();
		base.method_3().method_3(new EventHandler(this.method_14));
		Control control = GClass1187.smethod_0();
		EventHandler value;
		if ((value = GClass1187.<>O.<2>__OnWindowBoundsChanged) == null)
		{
			value = (GClass1187.<>O.<2>__OnWindowBoundsChanged = new EventHandler(GClass1187.smethod_31));
		}
		control.LocationChanged += value;
		Control control2 = GClass1187.smethod_0();
		EventHandler value2;
		if ((value2 = GClass1187.<>O.<2>__OnWindowBoundsChanged) == null)
		{
			value2 = (GClass1187.<>O.<2>__OnWindowBoundsChanged = new EventHandler(GClass1187.smethod_31));
		}
		control2.SizeChanged += value2;
		Form form = GClass1187.smethod_0();
		EventHandler value3;
		if ((value3 = GClass1187.<>O.<2>__OnWindowBoundsChanged) == null)
		{
			value3 = (GClass1187.<>O.<2>__OnWindowBoundsChanged = new EventHandler(GClass1187.smethod_31));
		}
		form.ResizeEnd += value3;
		Form form2 = GClass1187.smethod_0();
		EventHandler value4;
		if ((value4 = GClass1187.<>O.<2>__OnWindowBoundsChanged) == null)
		{
			value4 = (GClass1187.<>O.<2>__OnWindowBoundsChanged = new EventHandler(GClass1187.smethod_31));
		}
		form2.Activated += value4;
		Control control3 = GClass1187.smethod_0();
		EventHandler value5;
		if ((value5 = GClass1187.<>O.<2>__OnWindowBoundsChanged) == null)
		{
			value5 = (GClass1187.<>O.<2>__OnWindowBoundsChanged = new EventHandler(GClass1187.smethod_31));
		}
		control3.ClientSizeChanged += value5;
		GClass1187.int_9 = Screen.PrimaryScreen.Bounds.Width;
		GClass1187.int_8 = Screen.PrimaryScreen.Bounds.Height;
		List<string> list = new List<string>();
		list.Add("1812a3605d6a596a67b5f2250f82307d");
		list.Add("83d489cce95f15b275e480de15bafa88");
		list.Add("f3bf7a5f31a97c2e01dbfd88d49fdcb0");
		list.Add("80ea471ed63c89c4b7db3c3b70ee20a3");
		try
		{
			Directory.CreateDirectory(GClass1507.string_0);
			string text = Path.Combine(GClass527.smethod_3(), "Data");
			Directory.CreateDirectory(text);
			Directory.CreateDirectory(Path.Combine(text, "r"));
			Directory.CreateDirectory(Path.Combine(text, "a"));
			if (!GClass515.SharesStableInstall)
			{
				GClass605.smethod_19("error_update.txt");
				GClass605.smethod_19("update_log.txt");
				GClass605.smethod_19("update_log_success.txt");
				GClass605.smethod_19(".gl_compatible");
			}
			if (!GClass1574.smethod_0())
			{
				if (!File.Exists(Path.Combine(GClass527.smethod_3(), "osu!.exe")))
				{
					string path = Path.Combine(GClass527.smethod_3(), "start osu!.lnk");
					if (!File.Exists(path))
					{
						GClass1588.smethod_0(path, Path.Combine(Environment.CurrentDirectory, "osu!.exe"), "osu!", string.Empty);
					}
				}
				string path2 = Path.Combine(GClass527.smethod_3(), "repair osu!.lnk");
				if (!File.Exists(path2))
				{
					GClass1588.smethod_0(path2, Path.Combine(Environment.CurrentDirectory, "osu!.exe"), "repair osu!", "-config");
				}
			}
		}
		catch
		{
		}
		GClass1187.gclass1472_0 = new GClass1472();
		GClass1507.smethod_27(false);
		GClass1328.smethod_9();
		GClass1187.gclass1405_2 = new GClass1405(true);
		GClass1187.gclass1405_2.bool_15 = true;
		GClass1187.gclass1405_3 = new GClass1405(true);
		GClass1187.gclass1405_3.bool_15 = true;
		GClass1187.gclass1405_4 = new GClass1405(true);
		GClass1187.gclass1405_0 = new GClass1405();
		GClass1187.gclass1405_1 = new GClass1405(true)
		{
			bool_6 = false
		};
		GClass1187.gclass1355_0 = new GClass1355();
		GClass1187.gclass1405_5 = new GClass1405(true);
		GClass1187.gclass1360_0 = new GClass1360(GClass1187.gclass1380_0, (GEnum196)5, GEnum275.TopLeft, (GEnum263)0, GStruct84.Zero, 0f, true, GStruct88.Black, null);
		GClass1187.smethod_22(null, null, false, false);
		GClass651.smethod_7();
		GClass1519.smethod_11();
		GClass1187.gclass584_0 = new GClass584();
		GClass1187.gclass739_0 = new GClass739();
		GClass1187.gclass1405_4.method_11(GClass1187.gclass1360_0);
		float num = GClass804.smethod_0(GClass1187.smethod_0(), false) / 96f;
		GClass1187.gclass1370_0 = new GClass1370(string.Empty, 11f, GStruct84.Zero, GStruct84.Zero, 1f, true, GStruct88.White, false);
		GClass1187.gclass1405_5.method_11(GClass1187.gclass1370_0);
		GClass1187.gclass582_0 = new GClass582(this);
		this.gclass738_0 = new GClass738(GClass1187.gclass1472_0);
		this.gclass538_0 = new GClass538(this);
		this.gclass538_0.Initialize();
		GClass1187.gclass581_0 = new GClass581();
		GClass1187.gclass589_0 = new GClass589(this);
		GClass1187.gclass589_0.Initialize();
		GClass1187.gclass1279_0 = new GClass1279(GClass1486.gclass1494_23);
		GClass1187.gclass1279_0.method_15(new GStruct84(0f, 0f), false, 0);
		GClass1187.gclass1279_0.method_23(true);
		GClass1187.gclass1279_0.list_0[0].bool_14 = true;
		GClass1357 gclass = GClass1187.gclass1279_0.list_0[0];
		EventHandler eventHandler_;
		if ((eventHandler_ = GClass1187.<>O.<3>__OnUserPanelClicked) == null)
		{
			eventHandler_ = (GClass1187.<>O.<3>__OnUserPanelClicked = new EventHandler(GClass1187.smethod_7));
		}
		gclass.method_2(eventHandler_);
		GClass621 gclass2 = GClass1187.gclass621_0;
		GDelegate130 gdelegate;
		if ((gdelegate = GClass1187.<>O.<4>__Refresh) == null)
		{
			gdelegate = (GClass1187.<>O.<4>__Refresh = new GDelegate130(Class62.Refresh));
		}
		gclass2.method_1(gdelegate, 4000, false);
		GEnum113 genum = GClass1187.smethod_48(new string[]
		{
			this.string_1
		});
		GClass1187.genum113_0 = ((genum != GEnum113.Unknown) ? genum : GClass1187.genum113_0);
		if (GClass1187.bool_18)
		{
			GClass1507.SetCurrentBeatmap(GClass1507.list_0.Find(new Predicate<GClass1051>(GClass1187.GClass591.osuGameCallbacks.method_7)));
			GClass942.genum148_0 |= GEnum148.Autoplay;
			GClass1187.genum113_0 = GEnum113.Play;
		}
		GClass1187.genum102_0 = (GEnum102)3;
		GClass1187.smethod_73(0);
		GClass1327.smethod_0();
		Form0.smethod_6();
		GClass1187.smethod_80();
		base.OnLoad();
		if (!string.IsNullOrEmpty(GClass1486.gclass1494_20))
		{
			GClass1486.gclass1493_22.method_6(0);
			if (GClass1486.gclass1494_20 != GClass526.smethod_0())
			{
				GClass1187.smethod_78(GEnum117.Completed);
			}
			else if (GClass1486.gclass1491_111)
			{
				GClass1187.smethod_78(GEnum117.Completed);
			}
		}
		GClass1486.gclass1494_20.SetValue(GClass526.smethod_0());
		GClass1491 gclass1491_ = GClass1486.gclass1491_155;
		if (gclass1491_ != null)
		{
			gclass1491_.method_2();
		}
		GClass1491 gclass1491_2 = GClass1486.gclass1491_156;
		if (gclass1491_2 != null)
		{
			gclass1491_2.method_2();
		}
		GClass1187.stopwatch_0.Start();
		GClass571.smethod_4();
		Class2.Stage = "running";
		Class2.smethod_3("start-up done.");
	}

	// Token: 0x060020AD RID: 8365 RVA: 0x0001A6F8 File Offset: 0x000188F8
	private void method_12()
	{
		base.method_0().method_10();
		GClass1420.smethod_6();
		GClass1187.size_1 = GClass1187.smethod_0().ClientSize;
		if (GClass1486.gclass1491_49 && !GClass1398.smethod_0())
		{
			GClass1486.gclass1491_49.method_1(false);
		}
	}

	// Token: 0x060020AE RID: 8366 RVA: 0x000AFD00 File Offset: 0x000ADF00
	protected override void Update()
	{
		Class2.smethod_0();
		GClass1187.gclass1472_0.method_8(GEnum205.BetweenFrames);
		try
		{
			GClass1187.gclass1472_0.method_6(GEnum205.Update);
			GClass1187.bool_2 = (base.method_3().HasEmptyClientArea() || (base.method_3().GetClientBounds().X < -10000 && base.method_3().GetClientBounds().Y < -10000));
			if (GClass1187.gclass737_0 != null)
			{
				GClass1187.gclass737_0.Update();
			}
			GClass1187.gclass1472_0.method_6(GEnum205.Scheduler);
			GClass1187.gclass621_0.method_0();
			GClass1187.gclass1472_0.method_8(GEnum205.Scheduler);
			Class119.smethod_6();
			GClass1291.smethod_18();
			Class124.smethod_0();
			this.method_21();
			this.gclass738_0.Update();
			this.gclass538_0.Update();
			GClass1187.gclass589_0.Update();
			GClass1187.smethod_9();
			bool bool_ = GClass1346.bool_1;
			this.bool_17 = false;
			GClass1346.bool_1 = false;
			this.method_16();
			GClass1187.gclass1385_0.method_2();
			GClass1187.gclass739_0.Update();
			GClass1187.gclass584_0.Update();
			GClass1187.gclass582_0.Update();
			GClass1187.gclass581_0.Update();
			if (GClass1187.gclass736_0 != null)
			{
				GClass1187.gclass736_0.Update();
			}
			GClass1328.smethod_15(new GDelegate130(this.method_13));
			GClass1187.gclass1355_0.method_3();
			if (!this.bool_17)
			{
				GClass1346.bool_1 = bool_;
			}
			GClass1233.smethod_7();
			GClass1454.smethod_0();
			GClass651.smethod_22();
			if (GClass1187.long_1 == GClass1187.long_0 && (GControl1.smethod_23().Contains("AMD") || GControl1.smethod_23().Contains("ATI")))
			{
				GL.ReadPixels<byte>(0, 0, 1, 1, 6408, 5121, new byte[4]);
			}
			if (GClass1187.long_1 % 4L == 0L)
			{
				GClass1328.smethod_31(false);
				GClass1187.smethod_69();
			}
			if (GClass1187.bool_18 && GClass1187.int_2 > 120000)
			{
				GClass1187.smethod_12(false);
			}
		}
		catch (Exception exception_)
		{
			if (GClass1187.int_4++ > 1 || GClass1187.genum113_1 == GEnum113.Exit || GClass1187.genum113_0 == GEnum113.Exit)
			{
				throw;
			}
			GClass1187.smethod_2(exception_);
		}
		if (GClass1187.smethod_0().WindowState == FormWindowState.Maximized)
		{
			GClass1187.smethod_0().WindowState = FormWindowState.Normal;
			GClass1187.smethod_22(new int?(GClass1187.size_0.Width), new int?(GClass1187.size_0.Height), true, false);
		}
		GClass567.smethod_4();
		bool flag = GClass1187.smethod_20();
		if (GClass1187.smethod_0().TopMost != flag)
		{
			GClass1187.smethod_0().TopMost = flag;
		}
		GClass1405 gclass = null;
		if (GClass1328.bool_13)
		{
			gclass = GClass1405.smethod_6();
		}
		if (gclass != null && gclass.gclass1360_1 != null)
		{
			GClass1187.gclass1370_0.SetText(gclass.gclass1360_1.string_0);
		}
		else
		{
			GClass1187.gclass1370_0.SetText(null);
		}
		GClass1187.gclass1472_0.method_8(GEnum205.Update);
	}

	// Token: 0x060020AF RID: 8367 RVA: 0x000AFFDC File Offset: 0x000AE1DC
	protected override void Draw()
	{
		try
		{
			GClass1187.gclass1472_0.method_6(GEnum205.Draw);
			GControl1.smethod_18();
			GClass1187.gclass621_1.method_0();
			GClass1419.smethod_1();
			if (GClass1187.bool_2 && GClass1187.smethod_34() && GClass1187.long_1 % 4L != 0L)
			{
				GClass1187.gclass1472_0.method_8(GEnum205.Draw);
				GClass1187.long_1 += 1L;
				return;
			}
			GClass1405.smethod_1();
			GClass1399.smethod_0("g_Time", GClass1187.int_2);
			GControl1.gclass1399_0.method_2();
			GClass1095.smethod_10();
			GL.Clear(16384);
			object obj = GClass1328.smethod_0() && GClass1187.genum113_1 == GEnum113.Play;
			Class154.smethod_3();
			if (GClass1486.gclass1491_49)
			{
				GClass1346.smethod_2();
			}
			GClass1187.gclass584_0.Draw();
			base.Draw();
			this.list_1.ForEach(new Action<GClass531>(GClass1187.GClass591.osuGameCallbacks.method_10));
			GClass1187.gclass1405_0.method_21();
			object obj2 = obj;
			if (obj2 != null)
			{
				GClass1187.gclass1355_0.method_5();
				GClass1187.gclass1405_1.method_21();
			}
			GClass1187.gclass582_0.Draw();
			this.gclass538_0.method_3();
			GClass1187.gclass1405_2.method_21();
			GClass589.smethod_2();
			if (GClass1187.gclass736_0 != null)
			{
				GClass1187.gclass736_0.Draw();
			}
			if (GClass1187.gclass539_0 != null)
			{
				GClass1187.gclass539_0.DrawDialog();
			}
			GClass1187.gclass581_0.Draw();
			if (GClass1187.gclass740_0 != null && GClass1486.gclass1491_130.method_0())
			{
				GClass1187.gclass740_0.Draw();
			}
			GClass1187.gclass1405_3.method_21();
			this.gclass738_0.Draw();
			GClass1187.gclass739_0.Draw();
			if (GClass1187.gclass737_0 != null)
			{
				GClass1187.gclass737_0.Draw();
			}
			if (obj2 == null)
			{
				GClass1187.gclass1355_0.method_5();
				GClass1187.gclass1405_1.method_21();
			}
			GClass1187.gclass1405_5.method_21();
			if (GClass1187.genum102_0 != (GEnum102)2 || GClass1187.gclass1405_4.float_0 > 0f)
			{
				GClass1187.gclass1405_4.method_21();
			}
			GClass1187.gclass584_0.method_2();
			if (GClass1486.gclass1491_49)
			{
				GClass1346.smethod_3();
			}
			Class154.Apply();
			GControl1.gclass1399_0.method_3();
			GClass1187.gclass1472_0.method_8(GEnum205.Draw);
			GClass1187.gclass1472_0.method_6(GEnum205.SwapBuffer);
			base.method_0().PresentFrame();
			GClass1187.gclass1472_0.method_8(GEnum205.SwapBuffer);
		}
		catch (Exception exception_)
		{
			if (GClass1187.int_4++ > 1 || GClass1187.genum113_1 == GEnum113.Exit || GClass1187.genum113_0 == GEnum113.Exit)
			{
				throw;
			}
			GClass1187.smethod_2(exception_);
		}
		GClass1187.long_1 += 1L;
	}

	// Token: 0x060020B0 RID: 8368 RVA: 0x000B028C File Offset: 0x000AE48C
	private static void smethod_2(Exception exception_0)
	{
		GClass1479.smethod_3(exception_0, "soft handled", GEnum206.Runtime);
		if (GClass1187.int_4 == 1)
		{
			GClass1275.smethod_0(new GClass1274(exception_0)
			{
				bool_0 = true
			});
			GClass1233.smethod_4("An error occurred somewhere in osu! and has been reported. osu! will attempt to keep running.", GStruct88.Red, 5000, null);
		}
		if (exception_0 is MissingFieldException || exception_0 is MissingMethodException || exception_0 is MissingMemberException)
		{
			GClass1187.SetMode(GEnum113.Update, false);
		}
		GClass1187.gclass621_0.method_1(new GDelegate130(GClass1187.GClass591.osuGameCallbacks.method_11), 1000, false);
	}

	// Token: 0x060020B1 RID: 8369 RVA: 0x000B0314 File Offset: 0x000AE514
	internal static GInterface29 smethod_3(GDelegate130 gdelegate130_7)
	{
		GClass1187.GClass592 gclass = new GClass1187.GClass592();
		gclass.gdelegate130_0 = gdelegate130_7;
		return GClass1187.gclass364_0.Method36622(new Action(gclass.method_0), (GEnum59)2);
	}

	// Token: 0x060020B2 RID: 8370 RVA: 0x0001A737 File Offset: 0x00018937
	internal static void smethod_4(bool bool_28)
	{
		if (GClass1187.int_2 - GClass1187.int_10 >= 5000 || bool_28)
		{
			GClass1187.int_10 = GClass1187.int_2;
			GC.Collect();
		}
	}

	// Token: 0x060020B3 RID: 8371 RVA: 0x000B0348 File Offset: 0x000AE548
	internal static string smethod_5(string string_4, bool bool_28)
	{
		if (bool_28 && GClass1486.dictionary_0.ContainsKey("h_" + string_4))
		{
			return GClass1486.dictionary_0["h_" + string_4].ToString();
		}
		return (GClass1486.dictionary_0["h_" + string_4] = GClass1547.smethod_0(string_4)).ToString();
	}

	// Token: 0x060020B4 RID: 8372 RVA: 0x000B03B0 File Offset: 0x000AE5B0
	private void method_13()
	{
		foreach (GClass531 gclass in this.list_1.ToArray())
		{
			if (this.list_1.Contains(gclass))
			{
				gclass.Update();
			}
		}
		base.Update();
		this.bool_17 = true;
	}

	// Token: 0x060020B5 RID: 8373 RVA: 0x0001A761 File Offset: 0x00018961
	internal static bool smethod_6()
	{
		return GClass1486.gclass1276_0 != null && !string.IsNullOrEmpty(GClass1486.gclass1494_23);
	}

	// Token: 0x060020B6 RID: 8374 RVA: 0x0001A77E File Offset: 0x0001897E
	internal static void smethod_7(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(GClass1486.gclass1494_23.GetValue()))
		{
			GClass1187.smethod_14(false);
			return;
		}
		GClass1187.smethod_10(new Class13(false));
	}

	// Token: 0x060020B7 RID: 8375 RVA: 0x000B03FC File Offset: 0x000AE5FC
	internal static bool smethod_8(bool bool_28)
	{
		if (GClass1187.genum113_1 != GEnum113.Play && GClass1187.genum113_1 != GEnum113.Edit && GClass1187.genum113_1 != GEnum113.Exit && GClass1187.genum113_1 != GEnum113.BeatmapImport)
		{
			if (GClass1187.genum113_1 != GEnum113.Update)
			{
				bool flag = GClass1187.gclass539_0 is Class13;
				bool flag2 = GClass1187.gclass539_0 is Class16;
				bool flag3 = flag || flag2 || GClass1187.gclass539_0 is Class15 || GClass1187.gclass539_0 is Class14;
				if (GClass1187.gclass539_0 != null && !flag3)
				{
					return false;
				}
				if (GClass1187.list_0.Exists((GClass539 gclass539_0) => gclass539_0 != GClass1187.gclass539_0 && (gclass539_0 is Class13 || gclass539_0 is Class16 || gclass539_0 is Class15 || gclass539_0 is Class14)))
				{
					return true;
				}
				if (GClass1187.gclass539_0 != null)
				{
					GClass1187.gclass539_0.Close(false);
					if (bool_28 ? flag2 : flag)
					{
						return true;
					}
				}
				if (bool_28 && !string.IsNullOrEmpty(GClass1486.gclass1494_23.GetValue()))
				{
					GClass1187.smethod_10(new Class16());
				}
				else
				{
					GClass1187.smethod_7(null, EventArgs.Empty);
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x060020B8 RID: 8376 RVA: 0x000B0508 File Offset: 0x000AE708
	private static void smethod_9()
	{
		if (GClass1187.list_0.Count > 0 && GClass1187.gclass539_0 == null && !GClass567.bool_7)
		{
			TextInputControl textInputControl = GClass1328.smethod_32();
			if (textInputControl != null && textInputControl.method_2())
			{
				GClass1187.textInputControl_0 = textInputControl;
				GClass1187.textInputControl_0.method_3(false);
			}
			GClass1187.gclass539_0 = GClass1187.list_0[0];
			GClass1187.gclass539_0.Show();
			GClass1187.gclass539_0.OnShown();
			GClass539 gclass = GClass1187.gclass539_0;
			EventHandler eventHandler;
			if ((eventHandler = GClass1187.<>O.<5>__OnDialogClosed) == null)
			{
				eventHandler = (GClass1187.<>O.<5>__OnDialogClosed = new EventHandler(GClass1187.smethod_11));
			}
			gclass.method_2(eventHandler);
		}
		if (GClass1187.gclass539_0 != null)
		{
			GClass1187.gclass539_0.Update();
		}
	}

	// Token: 0x060020B9 RID: 8377 RVA: 0x0001A7A3 File Offset: 0x000189A3
	internal static void smethod_10(GClass539 gclass539_1)
	{
		GClass1187.list_0.Add(gclass539_1);
	}

	// Token: 0x060020BA RID: 8378 RVA: 0x000B05AC File Offset: 0x000AE7AC
	private static void smethod_11(object sender, EventArgs e)
	{
		GClass1187.GClass593 gclass = new GClass1187.GClass593();
		if (GClass1187.gclass539_0 != null)
		{
			GClass1187.gclass539_0.gclass1405_0.list_2.ForEach(new Action<GClass1357>(GClass1187.GClass591.osuGameCallbacks.method_9));
			gclass.gclass539_0 = GClass1187.gclass539_0;
			GClass1187.gclass621_0.method_1(new GDelegate130(gclass.method_0), 180, false);
			GClass1187.gclass1405_2.method_13<GClass1357>(GClass1187.gclass539_0.gclass1405_0.list_2);
			GClass1187.gclass539_0 = null;
			if (GClass1187.textInputControl_0 != null)
			{
				GClass1187.textInputControl_0.method_3(true);
				GClass1187.textInputControl_0 = null;
			}
			GClass1187.list_0.Remove((GClass539)sender);
			GClass1187.gclass1187_0.list_1.Remove((GClass531)sender);
		}
	}

	// Token: 0x060020BB RID: 8379 RVA: 0x000B0674 File Offset: 0x000AE874
	internal static void smethod_12(bool bool_28)
	{
		bool flag = GClass538.list_0.Count > 0;
		if (GClass1187.bool_6)
		{
			GClass1187.SetMode(GEnum113.Exit, false);
			return;
		}
		if (!flag && !GClass1486.gclass1491_60 && !bool_28)
		{
			GClass1187.SetMode(GEnum113.Exit, false);
			return;
		}
		if (!GClass1187.bool_13)
		{
			GClass1187.bool_13 = true;
			string str = "Are you sure you want to exit osu!?";
			if (flag)
			{
				str = "Exiting will cancel all active downloads!\n" + str;
			}
			GClass554 gclass = new GClass554(str, new EventHandler(GClass1187.GClass591.osuGameCallbacks.ConfirmExit), new EventHandler(GClass1187.GClass591.osuGameCallbacks.method_12), true);
			gclass.method_2(new EventHandler(GClass1187.GClass591.osuGameCallbacks.method_13));
			GClass1187.smethod_10(gclass);
		}
	}

	// Token: 0x060020BC RID: 8380 RVA: 0x0001A7B0 File Offset: 0x000189B0
	internal static void smethod_13()
	{
		GClass1187.smethod_74();
	}

	// Token: 0x060020BD RID: 8381 RVA: 0x000B071C File Offset: 0x000AE91C
	internal static void smethod_14(bool bool_28)
	{
		if (GClass1187.bool_6 || (GClass1187.bool_16 && !bool_28))
		{
			return;
		}
		GClass1187.bool_16 = true;
		if (GClass1187.gclass1187_0.method_1() && GClass1187.ginterface29_0.Method13423())
		{
			GClass1187.smethod_65(true);
			GClass1187.gclass582_0.method_11(true);
			GClass1187.gclass582_0.method_39(true);
			GClass1187.smethod_65(false);
			GClass1187.bool_16 = false;
			return;
		}
		GClass1187.gclass621_0.method_1(delegate
		{
			GClass1187.smethod_14(true);
		}, 100, false);
	}

	// Token: 0x060020BE RID: 8382 RVA: 0x0001A7B7 File Offset: 0x000189B7
	public static bool smethod_15()
	{
		return GClass1187.gclass539_0 != null || GClass1187.list_0.Count > 0;
	}

	// Token: 0x060020BF RID: 8383 RVA: 0x0001A7CF File Offset: 0x000189CF
	internal static int smethod_16()
	{
		if (!GClass1187.bool_3)
		{
			return 0;
		}
		return GClass1187.editorControl_0.Height;
	}

	// Token: 0x060020C0 RID: 8384 RVA: 0x0001A7E4 File Offset: 0x000189E4
	internal static double smethod_17()
	{
		return 1000.0 / GClass1187.smethod_19();
	}

	// Token: 0x060020C1 RID: 8385 RVA: 0x000B07B0 File Offset: 0x000AE9B0
	internal static double smethod_18()
	{
		double result = 60.0;
		switch (GClass1486.gclass1494_29.GetValue())
		{
		case GEnum209.Limit120:
			result = (double)Math.Min(960, GClass1187.int_1 * 8);
			break;
		case GEnum209.VSync:
			result = double.PositiveInfinity;
			break;
		case GEnum209.Unlimited:
			result = double.PositiveInfinity;
			break;
		case GEnum209.PowerSaving:
			result = (double)(GClass1187.int_1 * 2);
			break;
		case GEnum209.Custom:
			result = (double)GClass1486.gclass1493_4.method_5();
			break;
		}
		return result;
	}

	// Token: 0x060020C2 RID: 8386 RVA: 0x000B0838 File Offset: 0x000AEA38
	internal static double smethod_19()
	{
		if (GClass1486.gclass1494_29.GetValue() == GEnum209.VSync)
		{
			return double.PositiveInfinity;
		}
		double num = GClass1187.smethod_18();
		if (GClass1187.genum113_1 != GEnum113.Play || GClass567.bool_6)
		{
			int value = (int)GClass1486.gclass1494_30.GetValue();
			num = Math.Min(num, Math.Max(Math.Min(960.0, num) / 4.0, (double)(GClass1187.int_1 * ((value > 0) ? value : 2))));
		}
		if (GClass1187.smethod_34())
		{
			num = (GClass1187.bool_2 ? Math.Min(15.0, num) : (GClass1187.gclass1187_0.method_1() ? Math.Min((double)GClass1187.int_6, num) : Math.Min(30.0, num)));
		}
		return num;
	}

	// Token: 0x060020C3 RID: 8387 RVA: 0x0001A7F5 File Offset: 0x000189F5
	internal static bool smethod_20()
	{
		return (GClass1187.gclass1187_0.method_1() && !GClass1187.bool_3 && GClass1187.bool_23 && !GClass1187.bool_27) || (GClass1187.bool_6 && !GClass1187.bool_7);
	}

	// Token: 0x060020C4 RID: 8388 RVA: 0x0001A82B File Offset: 0x00018A2B
	private static void smethod_21()
	{
		if (NewGLControl.smethod_4())
		{
			NewGLControl.smethod_8();
			return;
		}
		GClass1187.smethod_0().FormBorderStyle = FormBorderStyle.FixedSingle;
	}

	// Token: 0x060020C5 RID: 8389 RVA: 0x000B08FC File Offset: 0x000AEAFC
	internal static void smethod_22(int? nullable_0, int? nullable_1, bool bool_28, bool bool_29)
	{
		GClass1187.GClass594 gclass = new GClass1187.GClass594();
		gclass.nullable_0 = nullable_0;
		gclass.nullable_1 = nullable_1;
		gclass.bool_0 = bool_28;
		try
		{
			int? num = gclass.nullable_0;
			int num2 = GClass1187.gclass1433_0.int_0;
			if (num.GetValueOrDefault() == num2 & num != null)
			{
				num = gclass.nullable_1;
				num2 = GClass1187.gclass1433_0.int_1;
				if ((num.GetValueOrDefault() == num2 & num != null) && !bool_29)
				{
					return;
				}
			}
			GClass1187.gclass1187_0.method_0().Flag1276 = (GClass1486.gclass1494_29 == GEnum209.VSync);
			GClass1187.smethod_30(false);
			if (GClass1187.gdelegate130_5 == null && !GClass1187.bool_5)
			{
				GClass1187.gdelegate130_5 = new GDelegate130(gclass.method_0);
				GClass1187.SetMode(GClass1187.genum113_1, true);
			}
			else
			{
				bool flag = GClass1187.bool_23;
				GClass1187.bool_23 = (GClass1486.gclass1491_124 && !GClass1187.smethod_40());
				if (flag && !GClass1187.bool_23)
				{
					GClass1187.smethod_21();
				}
				bool flag2 = GClass1187.smethod_37();
				num = gclass.nullable_0;
				if (num.GetValueOrDefault() > 0 & num != null)
				{
					num = gclass.nullable_1;
					if (num.GetValueOrDefault() > 0 & num != null)
					{
						GClass1187.gclass1433_0.int_0 = gclass.nullable_0.Value;
						GClass1187.gclass1433_0.int_1 = gclass.nullable_1.Value;
						if (!gclass.bool_0)
						{
							goto IL_2EE;
						}
						if (GClass1486.gclass1491_124)
						{
							GClass1486.gclass1493_17.method_6(GClass1187.gclass1433_0.int_0);
							GClass1486.gclass1493_11.method_6(GClass1187.gclass1433_0.int_1);
							goto IL_2EE;
						}
						GClass1486.gclass1493_16.method_6(GClass1187.gclass1433_0.int_0);
						GClass1486.gclass1493_10.method_6(GClass1187.gclass1433_0.int_1);
						goto IL_2EE;
					}
				}
				if (GClass1486.gclass1491_124)
				{
					GClass1187.gclass1433_0.int_0 = GClass1486.gclass1493_17;
					GClass1187.gclass1433_0.int_1 = GClass1486.gclass1493_11;
				}
				else
				{
					GClass1187.gclass1433_0.int_0 = GClass1486.gclass1493_16;
					GClass1187.gclass1433_0.int_1 = GClass1486.gclass1493_10;
				}
				if (GClass1187.gclass1433_0.int_0 == 9999 || GClass1187.gclass1433_0.int_1 == 9999)
				{
					if (GClass1486.gclass1491_124)
					{
						Size size = GClass1188.smethod_3();
						GClass1433 gclass2 = GClass1187.gclass1433_0;
						int num3;
						GClass1486.gclass1493_17.method_6(num3 = size.Width);
						gclass2.int_0 = num3;
						GClass1433 gclass3 = GClass1187.gclass1433_0;
						GClass1486.gclass1493_11.method_6(num3 = size.Height);
						gclass3.int_1 = num3;
					}
					else
					{
						GClass1433 gclass4 = GClass1187.gclass1433_0;
						int num4;
						GClass1486.gclass1493_16.method_6(num4 = GClass1187.size_0.Width);
						gclass4.int_0 = num4;
						GClass1433 gclass5 = GClass1187.gclass1433_0;
						GClass1486.gclass1493_10.method_6(num4 = GClass1187.size_0.Height);
						gclass5.int_1 = num4;
					}
				}
				IL_2EE:
				if (GClass1486.gclass1491_142 && (GClass1187.gclass1433_0.int_0 > GClass1187.size_0.Width || GClass1187.gclass1433_0.int_1 > GClass1187.size_0.Height))
				{
					GClass1486.gclass1491_142.method_1(false);
				}
				else
				{
					if (GClass1486.gclass1491_124 && !GClass1486.gclass1491_142 && !GClass1188.smethod_0(GClass1187.gclass1433_0.int_0, GClass1187.gclass1433_0.int_1, GClass1187.smethod_23(), true))
					{
						GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.GameBase_ResolutionChangeFailed));
						GClass1486.gclass1491_123.method_1(false);
						if (!GClass1188.smethod_0(GClass1187.gclass1433_0.int_0, GClass1187.gclass1433_0.int_1, null, true))
						{
							GClass1486.gclass1493_17.method_6(GClass1187.gclass1433_0.int_0 = GClass1187.size_0.Width);
							GClass1486.gclass1493_11.method_6(GClass1187.gclass1433_0.int_1 = GClass1187.size_0.Height);
						}
					}
					GClass1187.gclass1433_0.int_1 -= GClass1187.smethod_16();
					if ((float)GClass1187.gclass1433_0.int_1 > (float)GClass1187.gclass1433_0.int_0 * 0.8f)
					{
						GClass1187.gclass1433_0.int_1 = (int)((float)GClass1187.gclass1433_0.int_0 * 0.8f);
					}
					if (!GClass1187.bool_23 && GClass1576.smethod_0())
					{
						GClass1187.gclass621_0.method_1(new GDelegate130(GClass1187.GClass591.osuGameCallbacks.method_3), 250, false);
					}
					GClass1417.smethod_10();
					GClass1328.textInputControl_0.Location = new Point((int)((double)GClass1187.gclass1433_0.int_0 * 0.015), GClass1187.gclass1433_0.int_1 - (int)((double)GClass1187.gclass1433_0.int_1 * 0.052) + 2000);
					foreach (TextInputControl textInputControl in GClass1328.list_2)
					{
						textInputControl.method_1();
					}
					GClass651.smethod_11(null);
					if (GClass1187.genum113_2 != GEnum113.Unknown && GClass1187.smethod_37() != flag2)
					{
						GClass1422.smethod_13();
					}
					if (GClass1187.editorControl_0 != null)
					{
						GClass1187.editorControl_0.Width = GClass1187.size_0.Width;
					}
					if (GClass1187.gclass1360_0 != null)
					{
						GClass1187.gclass1360_0.gstruct84_2 = new GStruct84((float)GClass1187.gclass1433_0.int_0, (float)GClass1187.gclass1433_0.int_1);
					}
					GClass1187.gclass1387_0.method_11(GClass1187.gclass1387_0.float_2, true);
					GClass1187.gstruct83_0 = new GStruct83(-1 + GClass1187.gclass1433_0.method_3(), -1, GClass1187.gclass1433_0.int_0 - GClass1187.gclass1433_0.method_3() * 2 + 1, GClass1187.gclass1433_0.int_1 + 1);
					GClass1187.gstruct83_1 = new GStruct83(-1, -1, GClass1187.gclass1433_0.int_0 + 1, GClass1187.gclass1433_0.int_1 + 1);
					GClass1405.gstruct182_0.Width = (float)((int)Math.Ceiling((double)((float)GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.method_2())));
					GClass1187.smethod_27();
					GClass1187.smethod_25(GClass1187.smethod_40());
					if (GClass1187.gdelegate130_4 != null)
					{
						GClass1187.gdelegate130_4();
					}
					GClass1187.int_1 = GClass1188.smethod_5();
				}
			}
		}
		catch
		{
			GClass1187.smethod_25(GClass1187.smethod_40());
			throw;
		}
	}

	// Token: 0x060020C6 RID: 8390 RVA: 0x000B0F74 File Offset: 0x000AF174
	private static int? smethod_23()
	{
		if (GClass1486.gclass1491_123.method_0())
		{
			return new int?(GClass1486.gclass1493_15.method_5());
		}
		return null;
	}

	// Token: 0x060020C7 RID: 8391 RVA: 0x000B0FA8 File Offset: 0x000AF1A8
	internal static void smethod_24(object sender, EventArgs e)
	{
		if (GClass1486.gclass1491_142)
		{
			GControl1.smethod_15(null);
			GClass1187.smethod_32();
		}
	}

	// Token: 0x060020C8 RID: 8392 RVA: 0x000B0FD4 File Offset: 0x000AF1D4
	private static void smethod_25(bool bool_28)
	{
		int num = (!bool_28 || NewGLControl.smethod_4()) ? 0 : 1;
		GClass1187.long_0 = GClass1187.long_1 + 2L;
		if (GClass1486.gclass1491_142)
		{
			GClass1187.size_1 = new Size(GClass1187.size_0.Width, GClass1187.size_0.Height);
		}
		else
		{
			GClass1187.size_1 = new Size(GClass1187.gclass1433_0.int_0, GClass1187.gclass1433_0.int_1 + GClass1187.smethod_16());
		}
		Size size = GClass1188.smethod_6();
		if (GClass1187.size_1.Width == size.Width && GClass1187.size_1.Height == size.Height)
		{
			GClass1187.size_1.Height = GClass1187.size_1.Height + num;
			GClass1187.int_11 = num;
		}
		else
		{
			GClass1187.int_11 = 0;
		}
		GClass1187.smethod_26();
		GControl1.smethod_15(null);
		GClass1187.smethod_32();
		GClass1187.smethod_0().ClientSize = GClass1187.size_1;
		if (!GClass1187.bool_6)
		{
			if (GClass1187.smethod_39())
			{
				GClass1187.smethod_0().Location = GClass1187.point_0;
			}
			else if (GClass1187.int_2 == 0 || GClass1187.gdelegate130_5 != null)
			{
				GClass1187.smethod_0().method_18();
			}
		}
		GClass1187.smethod_0().Invalidate();
	}

	// Token: 0x060020C9 RID: 8393 RVA: 0x0001A845 File Offset: 0x00018A45
	private static void smethod_26()
	{
		if (GClass1187.smethod_39())
		{
			GClass1187.smethod_0().FormBorderStyle = FormBorderStyle.None;
			return;
		}
		if (!GClass1187.bool_6)
		{
			GClass1187.smethod_0().FormBorderStyle = FormBorderStyle.FixedSingle;
		}
	}

	// Token: 0x060020CA RID: 8394 RVA: 0x000B1108 File Offset: 0x000AF308
	private static void smethod_27()
	{
		if (GClass1486.gclass1491_124 && !GClass1486.gclass1491_142)
		{
			GClass1188.smethod_0(GClass1187.gclass1433_0.int_0, GClass1187.gclass1433_0.int_1 + GClass1187.smethod_16(), GClass1187.smethod_23(), false);
		}
		else
		{
			GClass1188.smethod_1();
		}
		GClass1187.int_6 = GClass1188.smethod_5();
	}

	// Token: 0x060020CB RID: 8395 RVA: 0x0001A86C File Offset: 0x00018A6C
	internal static int smethod_28(GEnum263 genum263_0)
	{
		if (genum263_0 == (GEnum263)0)
		{
			return GClass1187.int_2;
		}
		if (genum263_0 - (GEnum263)1 <= 1)
		{
			return GClass1519.int_4;
		}
		return 0;
	}

	// Token: 0x060020CC RID: 8396 RVA: 0x000B1168 File Offset: 0x000AF368
	private static void smethod_29()
	{
		string deviceName = Screen.FromHandle(GClass1187.gclass1187_0.method_3().GetWindowHandle()).DeviceName;
		try
		{
			GClass1486.gclass1493_18.method_6(int.Parse(deviceName[deviceName.Length - 1].ToString()));
		}
		catch
		{
		}
		GClass1187.smethod_30(false);
	}

	// Token: 0x060020CD RID: 8397 RVA: 0x000B11D0 File Offset: 0x000AF3D0
	internal static void smethod_30(bool bool_28)
	{
		GClass1187.int_6 = GClass1188.smethod_5();
		if ((!GClass1486.gclass1491_124 && !GClass1187.bool_23) || bool_28)
		{
			GClass1187.size_0 = GClass1188.smethod_6();
			GClass1187.point_0 = GClass1188.smethod_7();
			GClass1187.int_5 = GClass1187.int_6;
			if (GClass1187.gclass582_0 != null)
			{
				GClass1187.gclass582_0.method_25();
			}
		}
	}

	// Token: 0x060020CE RID: 8398 RVA: 0x0001A884 File Offset: 0x00018A84
	private static void smethod_31(object sender, EventArgs e)
	{
		GClass1187.smethod_32();
	}

	// Token: 0x060020CF RID: 8399 RVA: 0x000B1234 File Offset: 0x000AF434
	private static void smethod_32()
	{
		Rectangle r = new Rectangle(GControl1.rectangle_1.Left, GClass1187.size_1.Height - GControl1.rectangle_1.Bottom, GControl1.rectangle_1.Width, GControl1.rectangle_1.Height);
		GClass1187.rectangle_0 = GClass1187.smethod_0().RectangleToScreen(r);
	}

	// Token: 0x060020D0 RID: 8400 RVA: 0x0001A88B File Offset: 0x00018A8B
	internal static GStruct82 smethod_33()
	{
		return new GStruct82(GControl1.rectangle_1.Left, GClass1187.size_1.Height - GControl1.rectangle_1.Bottom);
	}

	// Token: 0x060020D1 RID: 8401 RVA: 0x0001A8B1 File Offset: 0x00018AB1
	private void method_14(object sender, EventArgs e)
	{
		GClass1187.smethod_29();
	}

	// Token: 0x060020D2 RID: 8402 RVA: 0x000B128C File Offset: 0x000AF48C
	internal static bool smethod_34()
	{
		return (GClass1187.bool_2 || GClass1187.smethod_64() || (!GClass1187.gclass1187_0.method_1() && !GClass1187.bool_6) || GClass1187.bool_19) && !GClass567.bool_7 && !GClass1328.bool_16 && !GClass1328.smethod_0();
	}

	// Token: 0x060020D3 RID: 8403 RVA: 0x000B12DC File Offset: 0x000AF4DC
	private void method_15()
	{
		GClass1187.gclass1472_0.method_6(GEnum205.Sleep);
		double num = GClass1187.stopwatch_0.GetElapsedMilliseconds();
		double num2 = GClass1187.smethod_17();
		if (num2 > 0.0)
		{
			if (num - GClass1187.double_4 < num2)
			{
				double num3 = num2 - (num - GClass1187.double_4);
				int num4 = (int)Math.Floor(num3);
				GClass1187.double_5 += num3 - (double)num4;
				int num5 = (int)Math.Round(GClass1187.double_5);
				num5 = Math.Max(num5, -num4);
				GClass1187.double_5 -= (double)num5;
				num4 += num5;
				if (num4 > 0)
				{
					Thread.Sleep(num4);
				}
				double elapsedMilliseconds = GClass1187.stopwatch_0.GetElapsedMilliseconds();
				GClass1187.double_5 += (double)num4 - (elapsedMilliseconds - num);
				num = elapsedMilliseconds;
			}
			else
			{
				GClass1187.double_5 = 0.0 - (num - GClass1187.double_4 - num2);
			}
		}
		GClass1187.double_2 = GClass1187.double_4;
		GClass1187.double_4 = num;
		GClass1187.int_2 = (int)Math.Round(GClass1187.double_4, 0);
		if (GClass1187.double_4 - GClass1187.double_3 < 16.666666666666668 && !GClass1187.bool_5)
		{
			GClass1187.bool_4 = false;
		}
		else
		{
			if (!GClass1187.bool_5 && (GClass567.bool_3 || GClass567.bool_2 || GClass1328.smethod_0() || (!GClass1187.bool_2 && base.method_1() && (double)GClass1187.int_2 - GClass1187.double_3 <= 500.0)))
			{
				GClass1187.double_1 = GClass1187.double_4 - GClass1187.double_3;
				GClass1187.double_3 = GClass1187.double_4 - (GClass1187.double_1 - 16.666666666666668);
			}
			else
			{
				GClass1187.double_1 = GClass1187.double_4 - GClass1187.double_3;
				GClass1187.double_3 = GClass1187.double_4 - 16.666666666666668;
			}
			GClass1187.bool_4 = true;
			GClass1187.bool_5 = false;
		}
		GClass1187.double_8 = GClass1187.double_4 - GClass1187.double_2;
		GClass1187.double_0 = GClass1187.double_8 / 16.666666666666668;
		GClass1187.double_6 += GClass1187.double_8;
		GClass1187.gclass1472_0.method_8(GEnum205.Sleep);
	}

	// Token: 0x060020D4 RID: 8404 RVA: 0x000B14D8 File Offset: 0x000AF6D8
	protected override void EndFrame()
	{
		GClass1187.gclass1472_0.method_6(GEnum205.Update);
		base.EndFrame();
		this.method_15();
		GClass1187.gclass1472_0.method_8(GEnum205.Update);
		if (GClass1486.gclass1491_130)
		{
			if (GClass1187.gclass740_0 == null)
			{
				GClass1187.gclass740_0 = new GClass740(GClass1187.gclass1472_0);
			}
			GClass1187.gclass740_0.Update();
		}
		GClass1187.gclass1472_0.method_3();
		GClass1187.gclass1472_0.method_6(GEnum205.BetweenFrames);
	}

	// Token: 0x060020D5 RID: 8405 RVA: 0x000B1548 File Offset: 0x000AF748
	internal static DialogResult smethod_35(CommonDialog commonDialog_0)
	{
		DialogResult result = DialogResult.Cancel;
		bool flag;
		if (flag = !GClass1187.bool_11)
		{
			Cursor.Show();
		}
		GClass1187.bool_27 = true;
		try
		{
			GClass1187.smethod_36(delegate
			{
				GControl3 gcontrol = GClass1187.smethod_0();
				gcontrol.TopMost = false;
				using (Form form = new Form
				{
					FormBorderStyle = FormBorderStyle.None,
					ShowInTaskbar = false,
					TopMost = true,
					StartPosition = FormStartPosition.Manual,
					Size = new Size(1, 1),
					Opacity = 0.0,
					Location = new Point(gcontrol.Left + gcontrol.Width / 2, gcontrol.Top + gcontrol.Height / 2)
				})
				{
					form.Show();
					form.Activate();
					bool enabled = gcontrol.Enabled;
					bool flag2;
					if (flag2 = (GClass1187.bool_23 && gcontrol.WindowState != FormWindowState.Minimized))
					{
						gcontrol.WindowState = FormWindowState.Minimized;
					}
					gcontrol.Enabled = false;
					try
					{
						form.Activate();
						result = commonDialog_0.ShowDialog(form);
					}
					finally
					{
						gcontrol.Enabled = enabled;
						if (flag2)
						{
							gcontrol.WindowState = FormWindowState.Normal;
						}
						gcontrol.Activate();
					}
				}
			});
		}
		finally
		{
			GClass1187.bool_27 = false;
			if (flag)
			{
				Cursor.Hide();
			}
		}
		return result;
	}

	// Token: 0x060020D6 RID: 8406 RVA: 0x000B15B8 File Offset: 0x000AF7B8
	private static void smethod_36(GDelegate130 gdelegate130_7)
	{
		int num;
		if (GClass1187.bool_23)
		{
			num = ((!GClass1187.smethod_40()) ? 1 : 0);
			if (num != 0)
			{
				GClass1187.smethod_21();
				GClass1187.smethod_25(true);
			}
		}
		else
		{
			num = 0;
		}
		gdelegate130_7();
		if (num != 0)
		{
			GClass1187.smethod_25(false);
			GClass1187.smethod_0().TopMost = true;
		}
	}

	// Token: 0x060020D7 RID: 8407 RVA: 0x0001A8B8 File Offset: 0x00018AB8
	public static bool smethod_37()
	{
		return (GClass1187.gclass1433_0.int_1 >= 800 || GClass1486.gclass1491_74) && !GClass1486.gclass1491_87 && GControl1.int_2 > 2048;
	}

	// Token: 0x060020D8 RID: 8408 RVA: 0x000B1604 File Offset: 0x000AF804
	public static bool smethod_38()
	{
		OperatingSystem osversion = Environment.OSVersion;
		return osversion.Platform == PlatformID.Win32NT && osversion.Version.Major >= 6 && osversion.Version.Minor >= 3;
	}

	// Token: 0x060020D9 RID: 8409 RVA: 0x000B1644 File Offset: 0x000AF844
	internal static bool smethod_39()
	{
		return GClass1486.gclass1491_124 || GClass1486.gclass1491_142 || (GClass1187.size_1.Width >= GClass1187.size_0.Width && GClass1187.size_1.Height >= GClass1187.size_0.Height);
	}

	// Token: 0x060020DA RID: 8410 RVA: 0x000B169C File Offset: 0x000AF89C
	internal static bool smethod_40()
	{
		switch (GClass1187.genum113_1)
		{
		case GEnum113.Edit:
		case GEnum113.SelectEdit:
			return true;
		case GEnum113.Play:
			if (GClass1187.bool_15)
			{
				return true;
			}
			break;
		}
		return GClass1187.bool_3 || !GClass1486.gclass1491_124;
	}

	// Token: 0x060020DB RID: 8411 RVA: 0x0001A8F1 File Offset: 0x00018AF1
	internal static string smethod_41()
	{
		return Path.Combine(GClass527.smethod_3(), "Exports");
	}

	// Token: 0x060020DC RID: 8412 RVA: 0x000B16EC File Offset: 0x000AF8EC
	internal static void smethod_42(bool bool_28)
	{
		if (bool_28 || !(GClass1486.gclass1494_21.GetValue() == GClass526.smethod_0()))
		{
			bool flag = true;
			if (GClass1562.smethod_2() == Guid.Empty)
			{
				flag = false;
			}
			if (GClass605.smethod_3("osu!", null))
			{
				flag = (flag & GClass605.smethod_5("osu") & GClass605.smethod_4(".osk", "osu!") & GClass605.smethod_4(".osr", "osu!") & GClass605.smethod_4(".osz", "osu!") & GClass605.smethod_4(".osz2", "osu!") & GClass605.smethod_6("osu!") & !GClass605.smethod_3("osu!", null));
			}
			if (!GClass605.smethod_3("osustable.File.osz", null))
			{
				flag &= GClass1192.smethod_1();
			}
			else if (!GClass605.smethod_3("osustable.File.osz", GClass527.smethod_0()))
			{
				flag &= GClass1192.smethod_2();
			}
			if (!GClass1562.smethod_1())
			{
				flag = false;
			}
			if (!flag && !bool_28)
			{
				GClass1187.smethod_44(true);
				GClass1486.gclass1494_21.SetValue(GClass526.smethod_0());
			}
		}
	}

	// Token: 0x060020DD RID: 8413 RVA: 0x000B1800 File Offset: 0x000AFA00
	private static void smethod_43()
	{
		OperatingSystem osversion = Environment.OSVersion;
		if (osversion.Platform == PlatformID.Win32NT)
		{
			if (osversion.Version.Major == 6)
			{
				try
				{
					Directory.CreateDirectory(".test");
					Directory.Delete(".test");
				}
				catch (Exception)
				{
					GClass1187.smethod_44(false);
					try
					{
						Directory.Delete(".test");
					}
					catch
					{
					}
				}
				return;
			}
		}
	}

	// Token: 0x060020DE RID: 8414 RVA: 0x000B187C File Offset: 0x000AFA7C
	internal static void smethod_44(bool bool_28)
	{
		GClass1187.GClass596 gclass = new GClass1187.GClass596();
		gclass.bool_0 = bool_28;
		if (!GClass527.smethod_17())
		{
			return;
		}
		GClass1187.smethod_42(true);
		if (!gclass.bool_0)
		{
			GClass527.smethod_18(null);
		}
	}

	// Token: 0x060020DF RID: 8415 RVA: 0x000B18B4 File Offset: 0x000AFAB4
	internal unsafe static GStruct88[] smethod_45(GStruct84 gstruct84_0, int int_12)
	{
		GStruct88[] result;
		try
		{
			GStruct88[] array = new GStruct88[int_12];
			Bitmap bitmap = new Bitmap(GClass1187.gclass1433_0.int_0, GClass1187.gclass1433_0.int_1, PixelFormat.Format32bppArgb);
			try
			{
				BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, bitmap.PixelFormat);
				GL.ReadPixels(0, 0, GClass1187.gclass1433_0.int_0, GClass1187.gclass1433_0.int_1, 6408, 5121, bitmapData.Scan0);
				for (int i = 0; i < int_12; i++)
				{
					byte* ptr = (byte*)((byte*)((void*)bitmapData.Scan0) + (GClass1187.gclass1433_0.int_1 - ((int)gstruct84_0.Y + i)) * bitmapData.Stride) + (int)gstruct84_0.X * 4;
					array[i] = new GStruct88(*ptr, ptr[1], ptr[2], ptr[3]);
				}
				bitmap.UnlockBits(bitmapData);
			}
			finally
			{
				((IDisposable)bitmap).Dispose();
			}
			result = array;
		}
		catch
		{
			result = null;
		}
		return result;
	}

	// Token: 0x060020E0 RID: 8416 RVA: 0x000B19CC File Offset: 0x000AFBCC
	internal static MemoryStream smethod_46()
	{
		MemoryStream result;
		try
		{
			MemoryStream memoryStream = new MemoryStream();
			Bitmap bitmap = new Bitmap(GClass1187.gclass1433_0.int_0, GClass1187.gclass1433_0.int_1, PixelFormat.Format32bppArgb);
			try
			{
				BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, bitmap.PixelFormat);
				GL.ReadPixels(0, 0, GClass1187.gclass1433_0.int_0, GClass1187.gclass1433_0.int_1, 6408, 5121, bitmapData.Scan0);
				bitmap.UnlockBits(bitmapData);
				bitmap.RotateFlip(RotateFlipType.Rotate180FlipX);
				bitmap.Save(memoryStream, ImageFormat.Jpeg);
			}
			finally
			{
				((IDisposable)bitmap).Dispose();
			}
			result = memoryStream;
		}
		catch
		{
			result = null;
		}
		return result;
	}

	// Token: 0x060020E1 RID: 8417 RVA: 0x000B1A94 File Offset: 0x000AFC94
	private static void smethod_47(string string_4)
	{
		Match match = GClass1187.regex_0.Match(string_4.Trim());
		if (!match.Success)
		{
			GClass1233.smethod_3("This nekiosu link is not one nekiosu knows.");
			return;
		}
		if (GClass516.FullyOffline)
		{
			GClass1233.smethod_3("nekiosu is set to fully offline, so beatmaps can't be downloaded.");
			return;
		}
		string a = match.Groups[1].Value.ToLowerInvariant();
		int num = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
		GClass538.smethod_4((a == "b") ? GEnum184.Beatmap : GEnum184.Set, num, null, delegate(object sender, EventArgs e)
		{
			GClass1233.smethod_3("This beatmap wasn't found on the beatmap mirror.");
		}, a == "dl");
	}

	// Token: 0x060020E2 RID: 8418 RVA: 0x000B1B4C File Offset: 0x000AFD4C
	internal static GEnum113 smethod_48(string[] string_4)
	{
		GClass1187.GClass598 openFilesState = new GClass1187.GClass598();
		openFilesState.string_0 = string_4;
		if (GClass1507.list_0 == null)
		{
			GClass1187.gclass621_0.Schedule(new GDelegate130(openFilesState.method_0), true);
			return GEnum113.Unknown;
		}
		if (openFilesState.string_0 == null || openFilesState.string_0.Length == 0 || (openFilesState.string_0.Length == 1 && string.IsNullOrEmpty(openFilesState.string_0[0])))
		{
			return GEnum113.Unknown;
		}
		openFilesState.string_1 = openFilesState.string_0[0];
		if (openFilesState.string_1.StartsWith("nekiosu://", StringComparison.OrdinalIgnoreCase))
		{
			string link = openFilesState.string_1;
			if (GClass1187.bool_2 && GClass1187.smethod_0().Visible)
			{
				GClass1187.smethod_0().WindowState = FormWindowState.Normal;
			}
			GClass1187.smethod_80();
			GClass1187.gclass621_0.method_1(delegate
			{
				GClass1187.smethod_47(link);
			}, 500, false);
			return GEnum113.Unknown;
		}
		GEnum114 genum = GClass605.smethod_23(openFilesState.string_1);
		try
		{
			switch (genum)
			{
			case (GEnum114)1:
			case (GEnum114)2:
			case (GEnum114)4:
			{
				string fullPath = Path.GetFullPath(GClass1507.string_0);
				string[] array = openFilesState.string_0;
				int i = 0;
				while (i < array.Length)
				{
					string path = array[i];
					GClass1187.GClass597 gclass = new GClass1187.GClass597();
					string text = Path.GetFileName(path);
					int num = fullPath.Length + text.Length - 248;
					if (num <= 0)
					{
						goto IL_20E;
					}
					int num2 = text.Length - num;
					if (num2 > ((genum != (GEnum114)2) ? 3 : 4) + 1)
					{
						text = text.Remove(num2) + Path.GetExtension(text);
						goto IL_20E;
					}
					GClass1233.smethod_4("Error moving " + text + ". Path is too long.", GStruct88.Red, 1000, null);
					IL_25E:
					i++;
					continue;
					IL_20E:
					gclass.string_0 = Path.Combine(GClass1507.string_0, text);
					GClass1051 gclass2 = GClass1507.list_0.Find(new Predicate<GClass1051>(gclass.method_0));
					if (gclass2 != null)
					{
						GClass1507.SetCurrentBeatmap(gclass2);
						goto IL_25E;
					}
					if (GClass605.smethod_15(path, gclass.string_0, true))
					{
						GClass571.smethod_1(true);
						goto IL_25E;
					}
					if (GClass1507.list_2.Contains(gclass.string_0))
					{
						GClass1507.list_2.Remove(gclass.string_0);
					}
					GClass1262.smethod_0("Error moving file " + text);
					return GEnum113.Unknown;
				}
				GEnum113 genum2 = GClass1187.genum113_1;
				switch (genum2)
				{
				case GEnum113.Edit:
				case GEnum113.Play:
					GClass1233.smethod_1("New beatmap available - visit song select to finish importing!", 1000, (GEnum197)0);
					return GEnum113.Unknown;
				case GEnum113.Exit:
				case GEnum113.SelectPlay:
					break;
				case GEnum113.SelectEdit:
				case GEnum113.SelectDrawings:
					goto IL_2C2;
				default:
					if (genum2 - GEnum113.MatchSetup <= 1)
					{
						goto IL_2C2;
					}
					break;
				}
				return GEnum113.SelectPlay;
				IL_2C2:
				return GClass1187.genum113_1;
			}
			case (GEnum114)7:
				GClass571.smethod_1(true);
				foreach (string text2 in openFilesState.string_0)
				{
					string destFileName = Path.Combine(GClass1507.string_0, string.Format("beatmap-{0}-{1}", DateTimeOffset.UtcNow.Ticks, Path.GetFileName(text2)));
					GClass605.smethod_19(destFileName);
					File.Copy(text2, destFileName);
				}
				return GEnum113.SelectEdit;
			case (GEnum114)10:
				foreach (string path2 in openFilesState.string_0)
				{
					GClass1187.GClass595 gclass3 = new GClass1187.GClass595();
					string fileName = Path.GetFileName(path2);
					gclass3.string_0 = Path.GetFileNameWithoutExtension(fileName);
					try
					{
						string path3 = Path.Combine(GClass651.smethod_0(), gclass3.string_0);
						string fileName2 = Path.Combine(GClass651.smethod_0(), fileName);
						GClass605.smethod_15(path2, fileName2, true);
						string path4 = GClass605.smethod_33(gclass3.string_0);
						Directory.CreateDirectory(path4);
						new GClass401().Method5857(fileName2, path4, ".*");
						FileInfo fileInfo = new FileInfo(fileName2);
						if ((fileInfo.Attributes & FileAttributes.ReadOnly) > (FileAttributes)0)
						{
							fileInfo.Attributes &= ~FileAttributes.ReadOnly;
						}
						GClass605.smethod_21(path4, path3);
						GClass605.smethod_19(fileName2);
						int num3 = 5;
						while (Directory.GetFiles(path3).Length < 1 && num3-- > 0)
						{
							GClass605.smethod_21(Directory.GetDirectories(path3)[0], path3);
						}
						GClass651.smethod_6();
						GClass1187.gclass621_0.Schedule(new GDelegate130(gclass3.method_0), false);
						GClass1328.smethod_1(false);
						GClass1187.gclass582_0.method_11(true);
						GClass1187.gclass582_0.method_29(GClass1187.gclass582_0.gclass1214_1);
						return GEnum113.Menu;
					}
					catch
					{
						GClass1233.smethod_3("Unable to import skin \"" + fileName + "\".");
					}
				}
				return GEnum113.Unknown;
			case (GEnum114)11:
			{
				GClass934 gclass4 = GClass928.smethod_17(openFilesState.string_1);
				GEnum113 genum3 = GClass1187.genum113_1;
				if (genum3 - GEnum113.Edit > 1)
				{
					if (genum3 != GEnum113.MatchSetup)
					{
						if (gclass4 != null)
						{
							GClass1051 gclass5 = GClass1507.smethod_7(gclass4.string_0);
							if (GClass1507.smethod_4() != gclass5)
							{
								GClass1507.SetCurrentBeatmap(gclass5);
								GClass1519.smethod_105(gclass5, true, false, true);
							}
							GClass1328.gclass934_0 = gclass4;
							GClass1328.smethod_1(true);
							return GEnum113.Rank;
						}
						return GEnum113.Unknown;
					}
				}
				GClass1233.smethod_1("Replay has been loaded.", 1000, (GEnum197)0);
				return GEnum113.Unknown;
			}
			case (GEnum114)12:
			case (GEnum114)13:
				if (GClass1187.genum113_1 == GEnum113.Menu && Class156.bool_0 && genum == (GEnum114)12)
				{
					GClass651.smethod_24();
					string destFileName2 = GClass605.smethod_16(Path.Combine(GClass651.gclass646_0.method_13(), "menu-background.jpg"));
					GClass605.smethod_19(destFileName2);
					File.Copy(openFilesState.string_1, destFileName2);
					GClass1187.gclass621_0.Schedule(new GDelegate130(GClass1187.GClass591.osuGameCallbacks.method_14), false);
					return GEnum113.Menu;
				}
				if (GClass1187.genum113_1 != GEnum113.Edit)
				{
					GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.General_File_EnterEditor));
					return GEnum113.Unknown;
				}
				GClass1187.smethod_10(new GClass554("Would you like to use \"" + Path.GetFileName(openFilesState.string_1) + "\" as your map's background?", delegate(object sender, EventArgs e)
				{
					GClass572.gclass572_0.gclass812_0.method_19(openFilesState.string_1);
				}, null, true));
				return GEnum113.Unknown;
			}
			if (openFilesState.string_1.StartsWith("osu://"))
			{
				return GEnum113.Unknown;
			}
			if (!openFilesState.string_1.StartsWith("-") && openFilesState.string_1.Contains("."))
			{
				GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.General_File_UnknownType) + " (" + openFilesState.string_1 + ")");
			}
			return GEnum113.Unknown;
		}
		catch (Exception exception_)
		{
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.GameBase_FileImportError));
			GClass1275.smethod_0(new GClass1274(exception_)
			{
				string_0 = "file handling"
			});
		}
		return GEnum113.Unknown;
	}

	// Token: 0x060020E3 RID: 8419 RVA: 0x000B2284 File Offset: 0x000B0484
	internal static void smethod_49(string string_4, string string_5)
	{
		string text = GClass1187.smethod_41();
		Directory.CreateDirectory(text);
		string text2 = Path.Combine(text, GClass605.smethod_1(string_4));
		GClass418.Method4009(932);
		new GClass401().Method5854(text2, string_5, true, "[^z]+$");
		GClass1233.smethod_4(string_4 + " has been exported.  Opening the Exports folder...", GStruct88.YellowGreen, 6000, null);
		GClass1187.smethod_51(text);
	}

	// Token: 0x060020E4 RID: 8420 RVA: 0x0001A902 File Offset: 0x00018B02
	internal static void smethod_50(string string_4)
	{
		Class119.smethod_2(string_4);
	}

	// Token: 0x060020E5 RID: 8421 RVA: 0x0001A90A File Offset: 0x00018B0A
	internal static void smethod_51(string string_4)
	{
		Class119.smethod_3(string_4);
	}

	// Token: 0x060020E6 RID: 8422 RVA: 0x0001A912 File Offset: 0x00018B12
	internal static void smethod_52(string string_4)
	{
		if (string_4.StartsWith("https://") || string_4.StartsWith("http://"))
		{
			GClass1187.smethod_53(string_4, null);
		}
	}

	// Token: 0x060020E7 RID: 8423 RVA: 0x0001A935 File Offset: 0x00018B35
	internal static void smethod_53(string string_4, string string_5)
	{
		Class119.smethod_4(string_4, string_5);
	}

	// Token: 0x060020E8 RID: 8424 RVA: 0x000B22E8 File Offset: 0x000B04E8
	internal static void smethod_54(GDelegate130 gdelegate130_7)
	{
		GDelegate130 gdelegate = GClass1187.gdelegate130_0;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_7);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref GClass1187.gdelegate130_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060020E9 RID: 8425 RVA: 0x000B231C File Offset: 0x000B051C
	internal static void smethod_55(GDelegate130 gdelegate130_7)
	{
		GDelegate130 gdelegate = GClass1187.gdelegate130_1;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_7);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref GClass1187.gdelegate130_1, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060020EA RID: 8426 RVA: 0x000B2350 File Offset: 0x000B0550
	internal static void smethod_56(GDelegate130 gdelegate130_7)
	{
		GDelegate130 gdelegate = GClass1187.gdelegate130_2;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_7);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref GClass1187.gdelegate130_2, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060020EB RID: 8427 RVA: 0x000B2384 File Offset: 0x000B0584
	internal static void smethod_57(GDelegate130 gdelegate130_7)
	{
		GDelegate130 gdelegate = GClass1187.gdelegate130_2;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Remove(gdelegate2, gdelegate130_7);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref GClass1187.gdelegate130_2, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060020EC RID: 8428 RVA: 0x000B23B8 File Offset: 0x000B05B8
	private static void smethod_58(GDelegate130 gdelegate130_7)
	{
		GDelegate130 gdelegate = GClass1187.gdelegate130_3;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_7);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref GClass1187.gdelegate130_3, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060020ED RID: 8429 RVA: 0x000B23EC File Offset: 0x000B05EC
	internal static void smethod_59(GDelegate130 gdelegate130_7)
	{
		GDelegate130 gdelegate = GClass1187.gdelegate130_4;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_7);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref GClass1187.gdelegate130_4, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060020EE RID: 8430 RVA: 0x000B2420 File Offset: 0x000B0620
	internal static void smethod_60(GDelegate130 gdelegate130_7)
	{
		GDelegate130 gdelegate = GClass1187.gdelegate130_4;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Remove(gdelegate2, gdelegate130_7);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref GClass1187.gdelegate130_4, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060020EF RID: 8431 RVA: 0x000B2454 File Offset: 0x000B0654
	internal static void smethod_61(EventHandler eventHandler_5)
	{
		EventHandler eventHandler = GClass1187.eventHandler_3;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_5);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref GClass1187.eventHandler_3, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x060020F0 RID: 8432 RVA: 0x000B2488 File Offset: 0x000B0688
	internal static void smethod_62(EventHandler eventHandler_5)
	{
		EventHandler eventHandler = GClass1187.eventHandler_3;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, eventHandler_5);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref GClass1187.eventHandler_3, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x060020F1 RID: 8433 RVA: 0x000B24BC File Offset: 0x000B06BC
	internal static void smethod_63(EventHandler eventHandler_5)
	{
		EventHandler eventHandler = GClass1187.eventHandler_4;
		EventHandler eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, eventHandler_5);
			eventHandler = Interlocked.CompareExchange<EventHandler>(ref GClass1187.eventHandler_4, value, eventHandler2);
		}
		while (eventHandler != eventHandler2);
	}

	// Token: 0x060020F2 RID: 8434 RVA: 0x0001A93E File Offset: 0x00018B3E
	internal static bool smethod_64()
	{
		return GClass1187.bool_14;
	}

	// Token: 0x060020F3 RID: 8435 RVA: 0x0001A945 File Offset: 0x00018B45
	internal static void smethod_65(bool bool_28)
	{
		if (GClass1187.bool_14 != bool_28)
		{
			GClass1187.bool_14 = bool_28;
			GClass1340.smethod_27();
			GClass1340.smethod_47();
		}
	}

	// Token: 0x060020F4 RID: 8436 RVA: 0x000B24F0 File Offset: 0x000B06F0
	internal static bool smethod_66(object object_0, GEnum104 genum104_0)
	{
		if (GClass556.IsCapturingKey)
		{
			return false;
		}
		GEnum189 genum = GClass1338.smethod_15(genum104_0);
		switch (genum)
		{
		case GEnum189.ToggleFrameLimiter:
			switch (GClass1486.gclass1494_29.GetValue())
			{
			case GEnum209.Limit120:
				GClass1486.gclass1494_29.SetValue(GEnum209.Unlimited);
				return true;
			case GEnum209.VSync:
				GClass1486.gclass1494_29.SetValue(GEnum209.Limit120);
				return true;
			case GEnum209.PowerSaving:
				GClass1486.gclass1494_29.SetValue(GEnum209.Limit120);
				return true;
			}
			GClass1486.gclass1494_29.SetValue(GEnum209.PowerSaving);
			return true;
		case GEnum189.ShowPlays:
			if (GClass1187.smethod_8(false))
			{
				return true;
			}
			break;
		case GEnum189.ShowProfileSettings:
			if (GClass1187.smethod_8(true))
			{
				return true;
			}
			break;
		case GEnum189.Screenshot:
			GClass612.smethod_0(GClass1595.bool_2);
			return true;
		case GEnum189.VolumeIncrease:
		case GEnum189.VolumeDecrease:
			break;
		case GEnum189.DisableMouseButtons:
			GClass1486.gclass1491_88.method_3();
			GClass1233.smethod_1("Mouse buttons are " + (GClass1486.gclass1491_88 ? "disabled" : "enabled") + ".", 1000, (GEnum197)0);
			return true;
		case GEnum189.BossKey:
			GClass1187.smethod_85(true);
			return true;
		default:
			if (genum == GEnum189.NewRandomSeed)
			{
				if (GClass1187.genum113_1 != GEnum113.Play && GClass1187.genum113_1 != GEnum113.Edit && GClass1116.smethod_6(GClass1116.SelectedPlayMode))
				{
					GClass1233.smethod_1("Random seed: " + GClass1116.smethod_2().ToString(), 1000, (GEnum197)0);
					return true;
				}
			}
			break;
		}
		if (genum104_0 != GEnum104.Enter)
		{
			switch (genum104_0)
			{
			case GEnum104.O:
				if (GClass1595.bool_0 && !GClass1595.bool_1 && GClass1187.gclass582_0.method_12())
				{
					GClass1187.gclass582_0.method_39(false);
					GClass1187.gclass582_0.method_11(true);
					return true;
				}
				if (GClass1595.bool_0 && !GClass1595.bool_1 && GClass1187.genum113_1 == GEnum113.Play && GClass567.gclass567_0 != null)
				{
					GClass567.gclass567_0.method_62();
					return true;
				}
				break;
			case GEnum104.P:
			case GEnum104.Q:
			case GEnum104.R:
				break;
			case GEnum104.S:
				if (GClass1595.bool_2 && GClass1595.bool_1 && GClass1595.bool_0)
				{
					GClass1187.smethod_54(new GDelegate130(GClass1187.GClass591.osuGameCallbacks.method_2));
					if (GClass1187.smethod_75())
					{
						GClass1187.SetMode(GClass1187.genum113_1, true);
					}
					else
					{
						GClass1233.smethod_1("Skin reload queued.", 2000, (GEnum197)0);
					}
					return true;
				}
				break;
			default:
				if (genum104_0 == GEnum104.F11)
				{
					if (GClass1595.bool_0)
					{
						GClass1486.gclass1491_130.method_1(!GClass1486.gclass1491_130.method_0());
						if (GClass1486.gclass1491_130.method_0())
						{
							GClass1233.smethod_4("Frame time graph is now visible. Press Ctrl+F11 to hide.", GStruct88.Yellow, 300000, null);
						}
						return true;
					}
					if (GClass1187.gclass737_0 != null)
					{
						GClass1187.gclass737_0.method_2();
						return true;
					}
				}
				break;
			}
		}
		else if (GClass1595.bool_1)
		{
			GEnum113 genum2 = GClass1187.genum113_1;
			if (genum2 != GEnum113.Menu && genum2 != GEnum113.SelectPlay)
			{
				if (genum2 != GEnum113.Lobby)
				{
					return false;
				}
			}
			GClass1486.gclass1491_124.method_3();
			return true;
		}
		return false;
	}

	// Token: 0x060020F5 RID: 8437 RVA: 0x000B27B0 File Offset: 0x000B09B0
	private static void smethod_67(object sender, DragEventArgs e)
	{
		try
		{
			Array array = (Array)e.Data.GetData(DataFormats.FileDrop);
			GEnum113 genum;
			if (array != null)
			{
				string[] array2 = new string[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = array.GetValue(i).ToString();
				}
				if (Class37.smethod_4(array2))
				{
					return;
				}
				genum = GClass1187.smethod_48(array2);
			}
			else
			{
				string text = e.Data.GetData(DataFormats.Text) as string;
				genum = GClass1187.smethod_48(new string[]
				{
					text
				});
			}
			if (genum != GEnum113.Unknown)
			{
				GClass1187.SetMode(genum, true);
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x060020F6 RID: 8438 RVA: 0x000B2864 File Offset: 0x000B0A64
	private static void smethod_68(object sender, DragEventArgs e)
	{
		bool dataPresent = e.Data.GetDataPresent(DataFormats.FileDrop);
		bool dataPresent2 = e.Data.GetDataPresent(DataFormats.Text);
		e.Effect = ((dataPresent || dataPresent2) ? DragDropEffects.Copy : DragDropEffects.None);
	}

	// Token: 0x060020F7 RID: 8439 RVA: 0x000B28A4 File Offset: 0x000B0AA4
	private static void smethod_69()
	{
		GClass1598 gclass = (GClass1598)GClass1328.smethod_26(typeof(GClass1598));
		bool flag = GClass567.bool_7;
		if (GClass1187.gclass1187_0.method_1() && flag && !GClass1328.smethod_0())
		{
			gclass.method_1();
		}
		else
		{
			gclass.method_2();
		}
		if (GClass1187.gclass1187_0.method_1())
		{
			GClass1584.smethod_0();
			return;
		}
		GClass1584.smethod_1();
	}

	// Token: 0x060020F8 RID: 8440 RVA: 0x0001A95F File Offset: 0x00018B5F
	public static int smethod_70()
	{
		return GClass1187.int_2 - GClass1328.int_7;
	}

	// Token: 0x060020F9 RID: 8441 RVA: 0x000B2908 File Offset: 0x000B0B08
	private void method_16()
	{
		if (GClass1187.genum102_0 != (GEnum102)2 || GClass1187.double_7 > 0.0)
		{
			if (GClass1486.gclass1491_49 && !GClass1187.gclass1360_0.method_7())
			{
				GClass1346.bool_1 = true;
				GClass1346.float_1 = 0.004f;
				GClass1346.bool_0 = false;
				GClass1346.bool_2 = false;
				GClass1346.float_0 = GClass1614.smethod_18((float)GClass1187.double_7, 0f, 100f) / 100f;
			}
			if (GClass1187.genum102_0 == (GEnum102)1)
			{
				if (GClass1187.double_7 <= 0.0)
				{
					GClass1187.genum102_0 = (GEnum102)2;
					if (GClass1187.eventHandler_3 != null)
					{
						GClass1187.eventHandler_3(this, null);
					}
				}
				else
				{
					GClass1187.double_7 = Math.Max(-1.0, GClass1187.double_7 - GClass1187.double_10 * GClass1187.double_0);
				}
			}
			else if (GClass1187.genum102_0 == (GEnum102)0)
			{
				if (GClass1187.double_7 >= 100.0)
				{
					GClass1187.genum102_0 = (GEnum102)3;
					if (GClass1187.eventHandler_4 != null)
					{
						GClass1187.eventHandler_4(this, null);
					}
				}
				else
				{
					GClass1187.double_7 = Math.Min(100.0, GClass1187.double_7 + GClass1187.double_9 * GClass1187.double_0);
					if (GClass1187.genum113_0 != GEnum113.Exit)
					{
						if (GClass1187.genum113_0 != GEnum113.Update)
						{
							if (GClass1187.genum113_1 != GEnum113.Play)
							{
								GClass1519.smethod_45(GClass1519.int_14 - 5, false);
								goto IL_1EA;
							}
							if (GClass1519.int_14 > 50)
							{
								GClass1519.smethod_45(GClass1519.int_14 - 1, false);
								goto IL_1EA;
							}
							goto IL_1EA;
						}
					}
					GClass1519.smethod_45((int)(100.0 * Math.Pow(1.0 - GClass1187.double_7 / 100.0, 3.0)), true);
					GClass1187.smethod_0().Opacity = Math.Min(1.0, 3.0 - 3.0 * GClass1187.double_7 / 100.0);
				}
			}
		}
		IL_1EA:
		GClass1187.gclass1405_4.float_0 = GClass1614.smethod_18((float)GClass1187.double_7, 0f, 100f) / 100f;
	}

	// Token: 0x060020FA RID: 8442 RVA: 0x000B2B24 File Offset: 0x000B0D24
	internal static void SetMode(GEnum113 genum113_3, bool bool_28)
	{
		if (genum113_3 == GEnum113.Update)
		{
			return;
		}
		GClass1187.GClass599 gclass = new GClass1187.GClass599();
		gclass.genum113_0 = genum113_3;
		gclass.bool_0 = bool_28;
		if (gclass.genum113_0 == GEnum113.Unknown)
		{
			gclass.genum113_0 = GClass1187.genum113_1;
			gclass.bool_0 = true;
		}
		if (gclass.genum113_0 != GEnum113.Menu && GClass1187.int_2 < GClass570.int_4)
		{
			GClass1187.gclass621_0.method_1(new GDelegate130(gclass.method_0), GClass570.int_4 - GClass1187.int_2 + 170, false);
			return;
		}
		if (GClass1187.genum113_1 == GEnum113.Edit && !((GClass572)GClass1187.gclass563_0).bool_1 && !((GClass572)GClass1187.gclass563_0).method_30())
		{
			return;
		}
		if (gclass.genum113_0 != GEnum113.Exit && gclass.genum113_0 != GEnum113.Update && (GClass527.bool_0 || !GClass1519.smethod_13()))
		{
			gclass.genum113_0 = GEnum113.Menu;
			gclass.bool_0 = true;
		}
		if (GClass1187.bool_6)
		{
			switch (gclass.genum113_0)
			{
			case GEnum113.Exit:
			case GEnum113.Rank:
			case GEnum113.Busy:
				goto IL_137;
			case GEnum113.SelectPlay:
				gclass.genum113_0 = GEnum113.Menu;
				goto IL_137;
			}
			if (GClass1187.genum113_1 == GEnum113.Play && !GClass1519.smethod_9() && (GClass1328.bool_17 || (GClass567.gclass567_0 != null && GClass567.gclass567_0.genum99_0 == (GEnum99)4)))
			{
				return;
			}
			IL_137:
			if (GClass1187.genum113_1 == GEnum113.Rank && gclass.genum113_0 == GEnum113.Play && GClass1187.double_6 < 10000.0)
			{
				return;
			}
		}
		GClass1233.smethod_2();
		if (GClass1298.hasInvalidCertificate)
		{
			GClass1233.smethod_4("You have an invalid certificate installed. Please remove it.\n\nIf you are connecting to a non-official server, please contact the admin and ask them to stop forging certificates (there is a new method which does not require this).", GStruct88.Red, 60000, null);
		}
		if ((gclass.genum113_0 == GClass1187.genum113_1 && !gclass.bool_0) || (gclass.genum113_0 == GClass1187.genum113_0 && !gclass.bool_0) || GClass1187.genum113_0 == GEnum113.Exit)
		{
			return;
		}
		List<GClass539> list = new List<GClass539>();
		foreach (GClass539 gclass2 in GClass1187.list_0)
		{
			if (gclass2.bool_1)
			{
				list.Add(gclass2);
			}
		}
		foreach (GClass539 gclass3 in list)
		{
			gclass3.Close(false);
		}
		GClass1187.genum113_0 = gclass.genum113_0;
		GClass1187.gclass1360_0.method_8(false);
		GClass1187.double_9 = 10.0;
		GClass1187.gclass1405_4.method_14(true);
		GClass1187.gclass1405_4.method_11(GClass1187.gclass1360_0);
		if (gclass.genum113_0 == GEnum113.Exit)
		{
			Class3.smethod_2();
			if (GClass1187.gdelegate130_2 != null)
			{
				GClass1187.gdelegate130_2();
			}
			if (GClass1486.gclass1491_139 && (GClass1187.genum117_0 != GEnum117.NeedsRestart || !GClass527.bool_3) && !GClass1187.bool_6)
			{
				GClass1187.double_9 = 0.6;
				GClass1519.smethod_23("seeya", 100, (!Class156.bool_0) ? ((GEnum199)1) : ((GEnum199)3), false);
			}
			else
			{
				GClass1187.double_9 = 5.0;
			}
			GClass1328.bool_13 = false;
		}
		GClass1187.genum102_0 = (GEnum102)0;
	}

	// Token: 0x060020FB RID: 8443 RVA: 0x000B2E34 File Offset: 0x000B1034
	internal static void smethod_71(GEnum113 genum113_3, bool bool_28, int int_12)
	{
		GClass1187.GClass601 setModeDeferredClosure = new GClass1187.GClass601();
		setModeDeferredClosure.genum113_0 = genum113_3;
		setModeDeferredClosure.bool_0 = bool_28;
		setModeDeferredClosure.int_0 = int_12;
		if (setModeDeferredClosure.genum113_0 != GEnum113.Menu && GClass1187.int_2 < GClass570.int_4)
		{
			GClass1187.gclass621_0.method_1(delegate
			{
				GClass1187.smethod_71(setModeDeferredClosure.genum113_0, setModeDeferredClosure.bool_0, setModeDeferredClosure.int_0);
			}, GClass570.int_4 - GClass1187.int_2 + 170, false);
			return;
		}
		GClass1187.gclass621_0.Schedule(delegate()
		{
			if (setModeDeferredClosure.genum113_0 != GClass1187.genum113_1 || setModeDeferredClosure.bool_0)
			{
				GClass1187.genum102_0 = (GEnum102)2;
				List<GClass539> list = new List<GClass539>();
				foreach (GClass539 gclass in GClass1187.list_0)
				{
					if (gclass.bool_1)
					{
						list.Add(gclass);
					}
				}
				foreach (GClass539 gclass2 in list)
				{
					gclass2.Close(false);
				}
				GClass1187.genum113_0 = setModeDeferredClosure.genum113_0;
				GClass1187.smethod_73(setModeDeferredClosure.int_0);
				if (GClass1187.eventHandler_3 != null)
				{
					GClass1187.eventHandler_3(null, null);
				}
			}
		}, false);
	}

	// Token: 0x060020FC RID: 8444 RVA: 0x0001A96C File Offset: 0x00018B6C
	internal static GEnum113 smethod_72()
	{
		if (GClass1187.genum113_2 != GClass1187.genum113_1)
		{
			if (GClass1187.genum113_2 != GEnum113.Unknown)
			{
				return GClass1187.genum113_2;
			}
		}
		return GEnum113.Menu;
	}

	// Token: 0x060020FD RID: 8445 RVA: 0x000B2ED4 File Offset: 0x000B10D4
	private static void smethod_73(int int_12)
	{
		if (GClass1187.genum113_0 == GEnum113.Unknown)
		{
			return;
		}
		if (GClass1187.genum113_0 != GEnum113.Play || GClass1187.genum113_2 != GEnum113.Play)
		{
			GClass1187.smethod_81();
		}
		if (GClass1187.genum113_1 != GClass1187.genum113_0)
		{
			GClass1187.gclass582_0.method_11(false);
		}
		GClass1327.smethod_2();
		GEnum113 genum = GClass1187.genum113_0;
		if (genum != GEnum113.Rank && genum != GEnum113.RankingVs && genum - GEnum113.RankingTagCoop > 1)
		{
			GClass1519.smethod_107();
		}
		GClass1187.bool_5 = true;
		bool flag = GClass1187.smethod_40();
		GClass1187.genum113_2 = GClass1187.genum113_1;
		GClass1187.genum113_1 = GClass1187.genum113_0;
		if (GClass1187.gclass563_0 != null)
		{
			GClass1187.GClass600 switchModeClosure = new GClass1187.GClass600();
			switchModeClosure.gclass563_0 = GClass1187.gclass563_0;
			if (int_12 > 0)
			{
				GClass1187.gclass621_0.method_1(delegate
				{
					GClass1187.gclass1187_0.list_1.Remove(switchModeClosure.gclass563_0);
					switchModeClosure.gclass563_0.Dispose();
				}, int_12, false);
			}
			else
			{
				GClass1187.gclass1187_0.list_1.Remove(switchModeClosure.gclass563_0);
				switchModeClosure.gclass563_0.Dispose();
			}
			GClass1187.gclass563_0 = null;
		}
		GDelegate130 gdelegate = GClass1187.gdelegate130_0;
		if (gdelegate != null)
		{
			gdelegate();
		}
		GDelegate130 gdelegate2 = GClass1187.gdelegate130_1;
		if (gdelegate2 != null)
		{
			gdelegate2();
		}
		GClass1187.gdelegate130_0 = null;
		if (!GClass1187.gclass582_0.method_12())
		{
			GClass1187.gclass582_0.method_18(false);
		}
		if (GClass1187.genum113_1 == GEnum113.Exit)
		{
			GClass1187.gclass1187_0.method_8();
		}
		else
		{
			if (GClass1187.genum113_2 != GEnum113.Unknown)
			{
				if (GClass1187.genum113_2 != GClass1187.genum113_1)
				{
					GClass651.smethod_9(null, false);
				}
				else
				{
					GClass651.smethod_12(false);
				}
			}
			GClass1346.float_2 = 0f;
			GClass1187.double_6 = 0.0;
			bool flag2 = false;
			if (GClass1187.genum113_1 == GEnum113.Edit)
			{
				if (GClass1187.editorControl_0 == null)
				{
					GClass1187.editorControl_0 = new EditorControl();
				}
				if (!GClass1187.bool_3)
				{
					GClass1187.bool_3 = true;
					GClass1187.editorControl_0.Parent = GClass1187.smethod_0();
					flag2 = true;
				}
			}
			else
			{
				if (GClass1187.editorControl_0 != null)
				{
					GClass1187.editorControl_0.method_1();
					GClass1187.editorControl_0 = null;
				}
				if (GClass1187.bool_3)
				{
					GClass1187.bool_3 = false;
					flag2 = true;
				}
			}
			flag2 |= (flag != GClass1187.smethod_40());
			if (!GClass1187.bool_6)
			{
				if (GClass1187.gdelegate130_5 != null)
				{
					GClass1187.gdelegate130_5();
				}
				else if (flag2)
				{
					GClass1187.smethod_22(null, null, false, false);
				}
				GClass1187.gdelegate130_5 = null;
			}
			GClass1187.gclass1387_0.method_11(GClass1187.gclass1387_0.float_2, true);
			GClass1328.smethod_4(false);
			GClass1328.string_0 = string.Empty;
			GClass1519.bool_9 = false;
			bool flag3 = false;
			GClass1187.smethod_4(true);
			bool maximizeBox = false;
			switch (GClass1187.genum113_1)
			{
			case GEnum113.Menu:
				maximizeBox = true;
				if (GClass1187.genum113_2 != GEnum113.Unknown)
				{
					GClass570.bool_0 = false;
				}
				flag3 = true;
				GClass1187.gclass563_0 = new GClass570(GClass1187.gclass1187_0);
				break;
			case GEnum113.Edit:
				GClass1519.smethod_97();
				GClass1519.smethod_4();
				GClass1187.gclass563_0 = new GClass572(GClass1187.gclass1187_0);
				break;
			case GEnum113.Play:
				if (GClass1187.bool_15)
				{
					GClass1187.gclass563_0 = new GClass568();
				}
				else if (!GClass1328.smethod_0() && !GClass1328.bool_16 && (GClass942.genum148_0 & GEnum148.Autoplay) <= GEnum148.None)
				{
					GClass1187.gclass563_0 = new GClass567();
				}
				else
				{
					GClass1187.gclass563_0 = new GClass569();
				}
				break;
			case GEnum113.SelectEdit:
			case GEnum113.SelectPlay:
			case GEnum113.SelectMulti:
				maximizeBox = true;
				Class119.smethod_1();
				if (!GClass571.smethod_0() && (GClass1187.genum113_2 == GEnum113.BeatmapImport || GClass1507.list_0.Count != 0))
				{
					GClass1187.gclass563_0 = new GClass565(GClass1187.gclass1187_0);
				}
				else
				{
					GClass1187.genum113_2 = GClass1187.genum113_1;
					GClass1187.gclass563_0 = new GClass571(GClass1187.gclass1187_0);
					GClass1187.genum113_1 = GEnum113.BeatmapImport;
				}
				break;
			case GEnum113.Rank:
				GClass1187.gclass563_0 = new GClass566(GClass1187.gclass1187_0);
				break;
			case GEnum113.Update:
			case GEnum113.Busy:
				goto IL_481;
			case GEnum113.OnlineSelection:
				maximizeBox = true;
				if (GClass516.FullyOffline)
				{
					GClass1187.genum113_1 = GEnum113.Menu;
					flag3 = true;
					GClass1187.gclass563_0 = new GClass570(GClass1187.gclass1187_0);
				}
				else
				{
					GClass1187.gclass563_0 = new GClass564(GClass1187.gclass1187_0);
				}
				break;
			case GEnum113.OptionsOffsetWizard:
				maximizeBox = true;
				flag3 = true;
				GClass1187.gclass563_0 = new GClass574(GClass1187.gclass1187_0);
				break;
			case GEnum113.BeatmapImport:
				GClass1187.gclass563_0 = new GClass571(GClass1187.gclass1187_0);
				break;
			case GEnum113.Benchmark:
				GClass1187.gclass563_0 = new GClass573(GClass1187.gclass1187_0);
				break;
			}
			if (GClass1187.smethod_0().FormBorderStyle != FormBorderStyle.None)
			{
				GClass1187.smethod_0().MaximizeBox = maximizeBox;
			}
			GClass589.smethod_1(flag3);
			GClass1187.smethod_32();
			GClass1187.gclass1187_0.list_1.Add(GClass1187.gclass563_0);
			GClass1187.gclass563_0.Initialize();
		}
		IL_481:
		if (GClass1187.genum113_0 == GClass1187.genum113_1)
		{
			GClass1187.genum113_0 = GEnum113.Unknown;
		}
	}

	// Token: 0x060020FE RID: 8446 RVA: 0x0001A98C File Offset: 0x00018B8C
	internal static void smethod_74()
	{
		if (GClass1187.genum102_0 != (GEnum102)2)
		{
			GClass1187.double_7 = 140.0;
		}
		GClass1187.genum102_0 = (GEnum102)1;
	}

	// Token: 0x060020FF RID: 8447 RVA: 0x000B3378 File Offset: 0x000B1578
	public static bool smethod_75()
	{
		GEnum113 genum = GClass1187.genum113_1;
		if (genum <= GEnum113.Rank)
		{
			if (genum == GEnum113.Play)
			{
				return GClass1328.gclass934_0 != null && (GClass1328.gclass934_0.gclass615_0 & GEnum148.Autoplay) > GEnum148.None;
			}
			if (genum == GEnum113.Rank)
			{
				return false;
			}
		}
		else if (genum == GEnum113.RankingVs || genum - GEnum113.RankingTagCoop <= 1)
		{
			return false;
		}
		return true;
	}

	// Token: 0x06002100 RID: 8448 RVA: 0x0001A9AA File Offset: 0x00018BAA
	internal static void smethod_76(GDelegate130 gdelegate130_7)
	{
		if (gdelegate130_7 != null)
		{
			GClass1187.smethod_58(gdelegate130_7);
		}
		GClass527.bool_3 = true;
		GClass1187.SetMode(GEnum113.Exit, false);
	}

	// Token: 0x06002101 RID: 8449 RVA: 0x000B33CC File Offset: 0x000B15CC
	internal static void smethod_77(bool bool_28, bool bool_29)
	{
		if (GClass1187.genum117_0 != GEnum117.NeedsRestart)
		{
			return;
		}
		if (GClass1187.genum117_0 - GEnum117.Checking <= 1)
		{
			return;
		}
		GClass1187.bool_25 = (GClass1187.bool_25 || bool_28);
		if ((!bool_28 && !bool_29 && (DateTime.Now - GClass1187.dateTime_0).TotalSeconds < 1800.0) || GClass1187.bool_6)
		{
			return;
		}
		if (!string.IsNullOrEmpty(GClass526.string_0))
		{
			DateTime now = DateTime.Now;
			if (DateTime.TryParseExact(GClass526.int_1.ToString(), "yyyyMMdd", GClass1187.numberFormatInfo_0, DateTimeStyles.None, out now) && DateTime.Now < now.AddDays(7.0))
			{
				return;
			}
		}
		GClass1187.smethod_78(GEnum117.Checking);
		GClass1187.dateTime_0 = DateTime.Now;
		GClass1187.gclass621_0.Schedule(new GDelegate130(GClass1187.GClass591.osuGameCallbacks.method_16), false);
	}

	// Token: 0x06002102 RID: 8450 RVA: 0x000B34A4 File Offset: 0x000B16A4
	internal static void smethod_78(GEnum117 genum117_1)
	{
		GClass1187.GClass602 setUpdateStatusClosure = new GClass1187.GClass602();
		setUpdateStatusClosure.genum117_0 = genum117_1;
		GClass1187.gclass621_0.Schedule(delegate()
		{
			if (setUpdateStatusClosure.genum117_0 != GClass1187.genum117_0)
			{
				GClass1187.genum117_0 = setUpdateStatusClosure.genum117_0;
				GDelegate130 gdelegate = GClass1187.gdelegate130_6;
				if (gdelegate != null)
				{
					gdelegate();
				}
				switch (GClass1187.genum117_0)
				{
				case GEnum117.NoUpdate:
					GClass1486.gclass1493_22.method_6(0);
					break;
				case GEnum117.Checking:
				case GEnum117.Updating:
					break;
				case GEnum117.Error:
				{
					GClass1486.gclass1491_111.method_1(false);
					if (GClass1474.exception_0 != null)
					{
						if (GClass1474.exception_0 is GException21)
						{
							GClass1474.smethod_10();
							GClass1233.smethod_4(GClass1311.smethod_0(GEnum116.GameBase_UpdateFailedFrameworkVersion), GStruct88.Red, 300000, new GDelegate130(GClass1187.GClass591.osuGameCallbacks.method_18));
						}
						else
						{
							GClass1187.smethod_3(new GDelegate130(GClass1187.GClass591.osuGameCallbacks.method_19));
						}
					}
					GClass1486.smethod_6();
					GClass1493 gclass1493_ = GClass1486.gclass1493_22;
					int num = gclass1493_.method_5();
					gclass1493_.method_6(num + 1);
					return;
				}
				case GEnum117.NeedsRestart:
				{
					GClass1486.smethod_20();
					GClass1486.gclass1493_22.method_6(0);
					bool flag = !GClass1486.gclass1491_111.method_0();
					GClass1486.gclass1491_111.method_1(true);
					if (GClass1187.bool_25)
					{
						GClass1187.smethod_79(false);
					}
					else if (GClass1187.genum113_1 > GEnum113.Menu && flag)
					{
						GClass1233.smethod_4(GClass1311.smethod_0(GEnum116.General_NewVersion), GStruct88.Pink, 10000, null);
					}
					GClass1187.bool_24 = true;
					return;
				}
				case GEnum117.Completed:
					GClass1486.gclass1493_22.method_6(0);
					GClass1486.gclass1491_111.method_1(false);
					GClass1486.smethod_5();
					GClass1233.smethod_4("nekiosu was updated to " + GClass526.smethod_0() + ".", GStruct88.Pink, 6000, null);
					return;
				case GEnum117.EmergencyFallback:
					GClass527.smethod_14(true, null);
					return;
				default:
					return;
				}
			}
		}, false);
	}

	// Token: 0x06002103 RID: 8451 RVA: 0x000B34E8 File Offset: 0x000B16E8
	internal static void smethod_79(bool bool_28)
	{
		if (!bool_28 && GClass1187.genum117_0 != GEnum117.NeedsRestart && GClass1187.genum117_0 != GEnum117.Error)
		{
			return;
		}
		GEnum113 genum = GClass1187.genum113_1;
		if (genum != GEnum113.Menu && genum - GEnum113.SelectEdit > 1)
		{
			GClass1187.gclass621_0.method_1(delegate
			{
				GClass1187.smethod_79(false);
			}, 1000, false);
			return;
		}
		if (!bool_28)
		{
			GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.Update_Restart), 120000, (GEnum197)0);
		}
		GClass1187.gclass621_0.method_1(new GDelegate130(GClass1187.GClass591.osuGameCallbacks.method_20), (!bool_28) ? 6000 : 0, false);
	}

	// Token: 0x06002104 RID: 8452 RVA: 0x0001A9C2 File Offset: 0x00018BC2
	private void method_17(object sender, EventArgs e)
	{
		GClass1568.SetThreadExecutionState((GClass1568.GEnum240)2147483648U);
		this.method_19();
		if (!GClass1187.bool_6 && GClass567.bool_7 && !GClass1328.smethod_0())
		{
			GClass1187.smethod_0().BringToFront();
			GClass1187.smethod_0().Focus();
		}
	}

	// Token: 0x06002105 RID: 8453 RVA: 0x0001A9FF File Offset: 0x00018BFF
	private void method_18(object sender, EventArgs e)
	{
		GClass1568.SetThreadExecutionState((GClass1568.GEnum240)2147483651U);
		GClass1328.int_7 = GClass1187.int_2;
		this.method_19();
	}

	// Token: 0x06002106 RID: 8454 RVA: 0x000B3588 File Offset: 0x000B1788
	private void method_19()
	{
		using (Process currentProcess = Process.GetCurrentProcess())
		{
			if (currentProcess.PriorityClass == ProcessPriorityClass.RealTime)
			{
				currentProcess.PriorityBoostEnabled = true;
				currentProcess.PriorityClass = ProcessPriorityClass.High;
				GClass1233.smethod_3("Realtime process priority is not supported. It will cause more issues than you think. You do not know best. Do not use it, ever.");
			}
		}
	}

	// Token: 0x06002107 RID: 8455 RVA: 0x000B35E0 File Offset: 0x000B17E0
	private void method_20(object sender, FormClosingEventArgs e)
	{
		switch (GClass1187.genum113_1)
		{
		case GEnum113.Edit:
		{
			GClass572 gclass = GClass1187.gclass563_0 as GClass572;
			if (gclass != null)
			{
				gclass.method_30();
			}
			e.Cancel = true;
			return;
		}
		case GEnum113.Play:
			if (GClass1187.bool_15)
			{
				GClass1187.SetMode(GEnum113.Edit, false);
			}
			else
			{
				GClass1187.SetMode(GEnum113.SelectPlay, false);
			}
			e.Cancel = true;
			return;
		case GEnum113.Rank:
			GClass1187.SetMode(GEnum113.SelectPlay, false);
			e.Cancel = true;
			return;
		case GEnum113.Lobby:
		case GEnum113.OnlineSelection:
		case GEnum113.OptionsOffsetWizard:
			GClass1187.SetMode(GEnum113.Menu, false);
			e.Cancel = true;
			return;
		case GEnum113.MatchSetup:
			GClass1187.SetMode(GEnum113.Lobby, false);
			e.Cancel = true;
			return;
		case GEnum113.RankingVs:
		case GEnum113.RankingTagCoop:
		case GEnum113.RankingTeam:
			GClass1187.SetMode(GEnum113.MatchSetup, false);
			e.Cancel = true;
			return;
		}
		if (GClass1187.genum113_1 != GEnum113.Exit && GClass1187.genum113_1 != GEnum113.Update)
		{
			GClass1187.smethod_12(false);
			e.Cancel = true;
		}
	}

	// Token: 0x06002108 RID: 8456 RVA: 0x0001AA1C File Offset: 0x00018C1C
	internal static void smethod_80()
	{
		GClass1187.smethod_0().BringToFront();
		GClass1187.SetForegroundWindow(GClass1187.smethod_0().Handle);
	}

	// Token: 0x06002109 RID: 8457
	[DllImport("user32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool RegisterHotKey(IntPtr intptr_0, int int_12, uint uint_0, uint uint_1);

	// Token: 0x0600210A RID: 8458 RVA: 0x000B36DC File Offset: 0x000B18DC
	private void method_21()
	{
		if (!GClass1187.bool_23)
		{
			return;
		}
		if (GClass1187.int_2 >= 1000 && !this.bool_12)
		{
			if (base.method_1() && NewGLControl.smethod_0())
			{
				NewGLControl.smethod_8();
				GClass1187.smethod_27();
				bool flag = GClass1187.smethod_40();
				GClass1187.smethod_25(flag);
				if (!flag)
				{
					GClass1187.smethod_0().TopMost = true;
				}
				if (NewGLControl.smethod_4())
				{
					this.bool_12 = true;
					return;
				}
			}
			else if (!base.method_1() && !NewGLControl.smethod_0())
			{
				if (!NewGLControl.smethod_4())
				{
					NewGLControl.smethod_8();
				}
				GClass1187.smethod_21();
				GClass1187.gclass621_0.Schedule(new GDelegate130(GClass1187.GClass591.osuGameCallbacks.method_8), true);
			}
		}
		else
		{
			if (base.method_1())
			{
				this.bool_12 = false;
				return;
			}
			if (!NewGLControl.smethod_0())
			{
				GClass1187.smethod_0().Focus();
				return;
			}
		}
	}

	// Token: 0x0600210B RID: 8459 RVA: 0x0001AA38 File Offset: 0x00018C38
	internal static void smethod_81()
	{
		GClass1187.smethod_82(string.Empty);
	}

	// Token: 0x0600210C RID: 8460 RVA: 0x000B37AC File Offset: 0x000B19AC
	internal static void smethod_82(string string_4)
	{
		GClass1187.GClass603 gclass = new GClass1187.GClass603();
		gclass.string_0 = string_4;
		GClass1187.gclass621_0.Schedule(new GDelegate130(gclass.method_0), false);
	}

	// Token: 0x0600210D RID: 8461
	[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool SetForegroundWindow(IntPtr intptr_0);

	// Token: 0x0600210E RID: 8462
	[SuppressUnmanagedCodeSecurity]
	[DllImport("user32.dll")]
	internal static extern bool FlashWindow(IntPtr intptr_0, bool bool_28);

	// Token: 0x0600210F RID: 8463
	[DllImport("user32.dll")]
	public static extern bool GetLayeredWindowAttributes(IntPtr intptr_0, out IntPtr intptr_1, out IntPtr intptr_2, out IntPtr intptr_3);

	// Token: 0x06002110 RID: 8464 RVA: 0x000B37E0 File Offset: 0x000B19E0
	internal static void smethod_83()
	{
		if (GClass1187.bool_6)
		{
			return;
		}
		try
		{
			if (GClass1486.gclass1491_52)
			{
				GClass1519.smethod_23("match-start", 100, (GEnum199)3, false);
			}
			GClass1187.smethod_0().Invoke(new GDelegate130(GClass1187.GClass591.osuGameCallbacks.method_15));
		}
		catch
		{
		}
	}

	// Token: 0x06002111 RID: 8465 RVA: 0x0001AA44 File Offset: 0x00018C44
	public static bool smethod_84()
	{
		return GClass1187.bool_21;
	}

	// Token: 0x06002112 RID: 8466 RVA: 0x000B3844 File Offset: 0x000B1A44
	public static void smethod_85(bool bool_28)
	{
		if (bool_28 == GClass1187.bool_21)
		{
			return;
		}
		GClass1187.bool_21 = bool_28;
		if (GClass1187.bool_21)
		{
			if (GClass1187.notifyIcon_0 == null)
			{
				GClass1187.notifyIcon_0 = new NotifyIcon();
				GClass1187.notifyIcon_0.Icon = GClass1187.smethod_0().Icon;
				GClass1187.notifyIcon_0.Click += delegate(object sender, EventArgs e)
				{
					GClass1187.smethod_85(false);
				};
			}
			GClass1187.notifyIcon_0.Visible = true;
			if (GClass1486.gclass1491_51)
			{
				GClass1187.notifyIcon_0.ShowBalloonTip(10000, GClass1311.smethod_0(GEnum116.BossKeyActivated), GClass1311.smethod_0(GEnum116.BossKeyActivated_Tooltip), ToolTipIcon.Info);
				GClass1486.gclass1491_51.method_1(false);
			}
			GClass1187.smethod_0().WindowState = FormWindowState.Minimized;
			GClass1187.smethod_0().Visible = false;
			GClass567 gclass567_ = GClass567.gclass567_0;
			if (gclass567_ != null && !GClass1519.smethod_9() && !GClass567.bool_6 && !GClass1328.smethod_0())
			{
				gclass567_.RequestPauseToggle();
			}
			GClass1187.int_3 = GClass1519.gclass1493_3.method_5();
			GClass1519.gclass1493_3.method_6(0);
			return;
		}
		GClass1187.smethod_0().Visible = true;
		GClass1187.smethod_0().WindowState = FormWindowState.Normal;
		GClass1187.smethod_0().ShowInTaskbar = true;
		GClass1187.notifyIcon_0.Visible = false;
		GClass1187.smethod_80();
		GClass1519.gclass1493_3.method_6(GClass1187.int_3);
	}

	// Token: 0x04001130 RID: 4400
	private static List<GClass539> list_0 = new List<GClass539>();

	// Token: 0x04001131 RID: 4401
	internal static EditorControl editorControl_0;

	// Token: 0x04001132 RID: 4402
	private static NotifyIcon notifyIcon_0;

	// Token: 0x04001133 RID: 4403
	internal static double double_0;

	// Token: 0x04001134 RID: 4404
	internal static GClass1187 gclass1187_0;

	// Token: 0x04001135 RID: 4405
	internal static bool bool_2;

	// Token: 0x04001136 RID: 4406
	internal static GClass1383 gclass1383_0;

	// Token: 0x04001137 RID: 4407
	internal static bool bool_3;

	// Token: 0x04001138 RID: 4408
	internal GClass1410 gclass1410_0;

	// Token: 0x04001139 RID: 4409
	internal GClass1190 gclass1190_0;

	// Token: 0x0400113A RID: 4410
	internal GClass1484 gclass1484_0;

	// Token: 0x0400113B RID: 4411
	internal static readonly NumberFormatInfo numberFormatInfo_0 = new CultureInfo("en-US", false).NumberFormat;

	// Token: 0x0400113C RID: 4412
	internal static int int_0;

	// Token: 0x0400113D RID: 4413
	internal static GClass1382 gclass1382_0;

	// Token: 0x0400113E RID: 4414
	internal static GClass1360 gclass1360_0;

	// Token: 0x0400113F RID: 4415
	private static int int_1;

	// Token: 0x04001140 RID: 4416
	internal static bool bool_4;

	// Token: 0x04001141 RID: 4417
	internal static double double_1;

	// Token: 0x04001142 RID: 4418
	internal static GClass1405 gclass1405_0;

	// Token: 0x04001143 RID: 4419
	internal static GClass1405 gclass1405_1;

	// Token: 0x04001144 RID: 4420
	internal static GClass1355 gclass1355_0;

	// Token: 0x04001145 RID: 4421
	internal static GClass1405 gclass1405_2;

	// Token: 0x04001146 RID: 4422
	internal static GClass1405 gclass1405_3;

	// Token: 0x04001147 RID: 4423
	internal static GClass1405 gclass1405_4;

	// Token: 0x04001148 RID: 4424
	internal static GClass1405 gclass1405_5;

	// Token: 0x04001149 RID: 4425
	internal static Stopwatch stopwatch_0 = new Stopwatch();

	// Token: 0x0400114A RID: 4426
	internal static int int_2;

	// Token: 0x0400114B RID: 4427
	internal static GClass1380 gclass1380_0;

	// Token: 0x0400114C RID: 4428
	internal static bool bool_5 = true;

	// Token: 0x0400114D RID: 4429
	internal static double double_2;

	// Token: 0x0400114E RID: 4430
	private static double double_3;

	// Token: 0x0400114F RID: 4431
	internal static double double_4;

	// Token: 0x04001150 RID: 4432
	private static double double_5;

	// Token: 0x04001151 RID: 4433
	internal GClass738 gclass738_0;

	// Token: 0x04001152 RID: 4434
	internal static GClass737 gclass737_0;

	// Token: 0x04001153 RID: 4435
	internal static GClass740 gclass740_0;

	// Token: 0x04001154 RID: 4436
	internal static GClass1472 gclass1472_0;

	// Token: 0x04001155 RID: 4437
	internal static GClass1385 gclass1385_0 = new GClass1385();

	// Token: 0x04001156 RID: 4438
	internal static GClass739 gclass739_0;

	// Token: 0x04001157 RID: 4439
	internal static GClass581 gclass581_0;

	// Token: 0x04001158 RID: 4440
	internal static bool bool_6;

	// Token: 0x04001159 RID: 4441
	internal static bool bool_7;

	// Token: 0x0400115A RID: 4442
	internal static bool bool_8;

	// Token: 0x0400115B RID: 4443
	internal static short short_0;

	// Token: 0x0400115C RID: 4444
	internal static GClass1367 gclass1367_0;

	// Token: 0x0400115D RID: 4445
	internal static bool bool_9;

	// Token: 0x0400115E RID: 4446
	internal static bool bool_10;

	// Token: 0x0400115F RID: 4447
	internal static GClass736 gclass736_0;

	// Token: 0x04001160 RID: 4448
	internal static GClass584 gclass584_0;

	// Token: 0x04001161 RID: 4449
	internal static double double_6;

	// Token: 0x04001162 RID: 4450
	private static int int_3 = 0;

	// Token: 0x04001163 RID: 4451
	private static GDelegate130 gdelegate130_0;

	// Token: 0x04001164 RID: 4452
	private static GDelegate130 gdelegate130_1;

	// Token: 0x04001165 RID: 4453
	private static GDelegate130 gdelegate130_2;

	// Token: 0x04001166 RID: 4454
	private static GDelegate130 gdelegate130_3;

	// Token: 0x04001167 RID: 4455
	private static GDelegate130 gdelegate130_4;

	// Token: 0x04001168 RID: 4456
	private static GDelegate130 gdelegate130_5;

	// Token: 0x04001169 RID: 4457
	internal static string string_0;

	// Token: 0x0400116A RID: 4458
	internal static bool bool_11 = true;

	// Token: 0x0400116B RID: 4459
	private static long long_0 = 1L;

	// Token: 0x0400116C RID: 4460
	private bool bool_12 = true;

	// Token: 0x0400116D RID: 4461
	private static int int_4;

	// Token: 0x0400116E RID: 4462
	internal static GClass1387 gclass1387_0;

	// Token: 0x0400116F RID: 4463
	internal static GClass1433 gclass1433_0;

	// Token: 0x04001170 RID: 4464
	private static int int_5 = 0;

	// Token: 0x04001171 RID: 4465
	internal static int int_6 = 0;

	// Token: 0x04001172 RID: 4466
	internal static GStruct83 gstruct83_0;

	// Token: 0x04001173 RID: 4467
	internal static GStruct83 gstruct83_1;

	// Token: 0x04001174 RID: 4468
	internal static double double_7;

	// Token: 0x04001175 RID: 4469
	internal static GEnum102 genum102_0 = (GEnum102)2;

	// Token: 0x04001176 RID: 4470
	internal static GEnum113 genum113_0 = GEnum113.Menu;

	// Token: 0x04001177 RID: 4471
	internal static GEnum113 genum113_1 = GEnum113.Unknown;

	// Token: 0x04001178 RID: 4472
	internal static GClass563 gclass563_0;

	// Token: 0x04001179 RID: 4473
	private static bool bool_13;

	// Token: 0x0400117A RID: 4474
	internal static GEnum113 genum113_2 = GEnum113.Unknown;

	// Token: 0x0400117B RID: 4475
	internal static double double_8;

	// Token: 0x0400117C RID: 4476
	private static bool bool_14;

	// Token: 0x0400117D RID: 4477
	internal static bool bool_15;

	// Token: 0x0400117E RID: 4478
	internal static int int_7;

	// Token: 0x0400117F RID: 4479
	private readonly string string_1;

	// Token: 0x04001180 RID: 4480
	private static EventHandler eventHandler_3;

	// Token: 0x04001181 RID: 4481
	private static EventHandler eventHandler_4;

	// Token: 0x04001182 RID: 4482
	internal static readonly GClass621 gclass621_0 = new GClass621();

	// Token: 0x04001183 RID: 4483
	internal static readonly GClass623 gclass623_0 = new GClass623(50);

	// Token: 0x04001184 RID: 4484
	internal static readonly GClass621 gclass621_1 = new GClass621();

	// Token: 0x04001185 RID: 4485
	internal static GClass539 gclass539_0;

	// Token: 0x04001186 RID: 4486
	private static TextInputControl textInputControl_0;

	// Token: 0x04001187 RID: 4487
	internal static Rectangle rectangle_0;

	// Token: 0x04001188 RID: 4488
	private static double double_9 = 8.0;

	// Token: 0x04001189 RID: 4489
	private static double double_10 = 4.0;

	// Token: 0x0400118A RID: 4490
	internal static int int_8;

	// Token: 0x0400118B RID: 4491
	internal static int int_9;

	// Token: 0x0400118C RID: 4492
	internal static GClass1370 gclass1370_0;

	// Token: 0x0400118D RID: 4493
	internal static GClass1279 gclass1279_0;

	// Token: 0x0400118E RID: 4494
	private GClass538 gclass538_0;

	// Token: 0x0400118F RID: 4495
	private static bool bool_16;

	// Token: 0x04001190 RID: 4496
	internal static GClass589 gclass589_0;

	// Token: 0x04001191 RID: 4497
	internal static GClass582 gclass582_0;

	// Token: 0x04001192 RID: 4498
	private static GClass364 gclass364_0;

	// Token: 0x04001193 RID: 4499
	internal static Thread thread_0;

	// Token: 0x04001194 RID: 4500
	private bool bool_17;

	// Token: 0x04001195 RID: 4501
	public static int int_10;

	// Token: 0x04001196 RID: 4502
	internal static bool bool_18;

	// Token: 0x04001197 RID: 4503
	internal static string string_2;

	// Token: 0x04001198 RID: 4504
	public static bool bool_19;

	// Token: 0x04001199 RID: 4505
	public static bool bool_20;

	// Token: 0x0400119A RID: 4506
	internal static Size size_0;

	// Token: 0x0400119B RID: 4507
	internal static Point point_0;

	// Token: 0x0400119C RID: 4508
	public static long long_1;

	// Token: 0x0400119D RID: 4509
	private static bool bool_21;

	// Token: 0x0400119E RID: 4510
	internal static bool bool_22;

	// Token: 0x0400119F RID: 4511
	internal static bool bool_23;

	// Token: 0x040011A0 RID: 4512
	private static Size size_1;

	// Token: 0x040011A1 RID: 4513
	internal static int int_11;

	// Token: 0x040011A2 RID: 4514
	private List<GClass531> list_1 = new List<GClass531>();

	// Token: 0x040011A3 RID: 4515
	private static GInterface29 ginterface29_0;

	// Token: 0x040011A4 RID: 4516
	internal static GEnum117 genum117_0;

	// Token: 0x040011A5 RID: 4517
	private static bool bool_24;

	// Token: 0x040011A6 RID: 4518
	internal static GDelegate130 gdelegate130_6;

	// Token: 0x040011A7 RID: 4519
	private static bool bool_25;

	// Token: 0x040011A8 RID: 4520
	private static DateTime dateTime_0;

	// Token: 0x040011A9 RID: 4521
	internal static bool bool_26;

	// Token: 0x040011AA RID: 4522
	private static bool bool_27;

	// Token: 0x040011AB RID: 4523
	private const string string_3 = "nekiosu://";

	// Token: 0x040011AC RID: 4524
	private static readonly Regex regex_0 = new Regex("^nekiosu://(dl|s|b)/(\\d{1,9})/?$", RegexOptions.IgnoreCase);

	// Token: 0x02000417 RID: 1047
	[Serializable]
	public sealed class GClass591
	{
		// Token: 0x06002113 RID: 8467 RVA: 0x0001AA4B File Offset: 0x00018C4B
		internal void method_0(object sender, EventArgs e)
		{
			GClass1187.smethod_73(0);
		}

		// Token: 0x06002114 RID: 8468 RVA: 0x000B3994 File Offset: 0x000B1B94
		internal void method_1()
		{
			if (GClass1187.int_2 > 0)
			{
				GClass1187.gclass621_0.method_1(delegate
				{
					GClass1486.gclass1494_1.SetValue(GClass1311.string_0);
				}, Math.Max(0, GClass570.int_4 + 500 - GClass1187.int_2), false);
				return;
			}
			GClass1486.gclass1494_1.SetValue(GClass1311.string_0);
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x0001AA53 File Offset: 0x00018C53
		internal void method_2()
		{
			GClass1233.smethod_1("Skin reloaded!", 2000, (GEnum197)0);
			GClass651.smethod_6();
			GClass651.smethod_9(null, true);
			GClass1422.smethod_13();
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x0001AA77 File Offset: 0x00018C77
		internal void method_3()
		{
			GClass1576.smethod_3(GClass1187.smethod_0());
			GClass1576.smethod_2(GClass1187.smethod_0());
		}

		// Token: 0x06002117 RID: 8471 RVA: 0x0001AA8D File Offset: 0x00018C8D
		internal void method_4()
		{
			if (!GClass1187.bool_6)
			{
				GClass1187.smethod_43();
				GClass1187.smethod_42(false);
				GClass1584.smethod_0();
			}
			GClass1313.smethod_0(GClass1187.string_2);
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x0001AAB0 File Offset: 0x00018CB0
		internal void method_5(GClass1410.GClass1412 gclass1412_0)
		{
			GClass1233.smethod_4(string.Format(GClass1311.smethod_0(GEnum116.GameBase_DetectedBackgroundApp), gclass1412_0.string_0), GStruct88.Orange, 10000, null);
		}

		// Token: 0x06002119 RID: 8473 RVA: 0x0001AAD7 File Offset: 0x00018CD7
		internal void method_6()
		{
			GClass1233.smethod_4("Your PC is not plugged in and may experience degraded performance.", GStruct88.Orange, 10000, null);
		}

		// Token: 0x0600211A RID: 8474 RVA: 0x0001AAEE File Offset: 0x00018CEE
		internal bool method_7(GClass1051 gclass1051_0)
		{
			return gclass1051_0.method_2() == GEnum149.Osu;
		}

		// Token: 0x0600211B RID: 8475 RVA: 0x000B39FC File Offset: 0x000B1BFC
		internal void method_8()
		{
			if (GClass1486.gclass1491_146 && (NewGLControl.smethod_4() || GClass1486.gclass1494_25.GetValue() > GEnum208.Never || GClass1187.size_1.Width < GClass1187.size_0.Width || GClass1187.size_1.Height < GClass1187.size_0.Height || GClass1187.int_6 != GClass1187.int_5))
			{
				GClass1187.smethod_0().WindowState = FormWindowState.Minimized;
			}
			if (GClass1187.smethod_0().WindowState == FormWindowState.Minimized)
			{
				GClass1188.smethod_1();
			}
		}

		// Token: 0x0600211C RID: 8476 RVA: 0x0001AAF9 File Offset: 0x00018CF9
		internal void method_9(GClass1357 gclass1357_0)
		{
			gclass1357_0.method_15(180, (GEnum264)0, 0);
			gclass1357_0.bool_0 = false;
		}

		// Token: 0x0600211D RID: 8477 RVA: 0x0001AB0F File Offset: 0x00018D0F
		internal void method_10(GClass531 gclass531_0)
		{
			GClass562 gclass = gclass531_0 as GClass562;
			if (gclass == null)
			{
				return;
			}
			gclass.Draw();
		}

		// Token: 0x0600211E RID: 8478 RVA: 0x0001AB21 File Offset: 0x00018D21
		internal void method_11()
		{
			GClass1187.int_4--;
		}

		// Token: 0x0600211F RID: 8479 RVA: 0x0001AB2F File Offset: 0x00018D2F
		internal void ConfirmExit(object sender, EventArgs e)
		{
			GClass1187.SetMode(GEnum113.Exit, false);
		}

		// Token: 0x06002120 RID: 8480 RVA: 0x0001AB38 File Offset: 0x00018D38
		internal void method_12(object sender, EventArgs e)
		{
			GClass1187.bool_13 = false;
		}

		// Token: 0x06002121 RID: 8481 RVA: 0x0001AB38 File Offset: 0x00018D38
		internal void method_13(object sender, EventArgs e)
		{
			GClass1187.bool_13 = false;
		}

		// Token: 0x06002122 RID: 8482 RVA: 0x0001AB40 File Offset: 0x00018D40
		internal void method_14()
		{
			GClass651.smethod_9(GClass1486.gclass1494_22, true);
		}

		// Token: 0x06002123 RID: 8483 RVA: 0x0001AB53 File Offset: 0x00018D53
		internal void method_15()
		{
			GClass1187.FlashWindow(GClass1187.smethod_0().Handle, true);
		}

		// Token: 0x06002124 RID: 8484 RVA: 0x0001AB66 File Offset: 0x00018D66
		internal void method_16()
		{
			GClass1187.smethod_3(new GDelegate130(GClass1187.GClass591.osuGameCallbacks.method_17));
		}

		// Token: 0x06002125 RID: 8485 RVA: 0x000B3A80 File Offset: 0x000B1C80
		internal void method_17()
		{
			while (GClass1187.genum113_1 == GEnum113.Play)
			{
				Thread.Sleep(1000);
			}
			GDelegate71 gdelegate71_;
			if ((gdelegate71_ = GClass1187.GClass591.<>O.<0>__SetUpdateStatus) == null)
			{
				gdelegate71_ = (GClass1187.GClass591.<>O.<0>__SetUpdateStatus = new GDelegate71(GClass1187.smethod_78));
			}
			GEnum118 value = GClass1486.gclass1494_28.GetValue();
			ThreadPriority threadPriority_;
			if (GClass1187.genum113_1 != GEnum113.Menu)
			{
				if (GClass1187.genum113_1 != GEnum113.Unknown)
				{
					threadPriority_ = ThreadPriority.BelowNormal;
					goto IL_50;
				}
			}
			threadPriority_ = ThreadPriority.Highest;
			IL_50:
			GClass1474.smethod_4(gdelegate71_, value, threadPriority_);
		}

		// Token: 0x06002126 RID: 8486 RVA: 0x0001AB7E File Offset: 0x00018D7E
		internal void method_18()
		{
			GClass527.smethod_13(true);
		}

		// Token: 0x06002127 RID: 8487 RVA: 0x000B3AE4 File Offset: 0x000B1CE4
		internal void method_19()
		{
			WebException ex = GClass1474.exception_0 as WebException;
			if (ex != null && ex.Status == WebExceptionStatus.Timeout)
			{
				GClass1474.smethod_10();
				return;
			}
			GClass1275.smethod_0(new GClass1274(GClass1474.exception_0)
			{
				string_0 = "update error",
				string_1 = (GClass1474.string_2 ?? string.Empty)
			});
			GClass1474.smethod_10();
		}

		// Token: 0x06002128 RID: 8488 RVA: 0x0001AB86 File Offset: 0x00018D86
		internal void method_20()
		{
			if (GClass1187.genum117_0 != GEnum117.NeedsRestart)
			{
				if (GClass1187.genum117_0 != GEnum117.Completed)
				{
					GClass1187.SetMode(GEnum113.Update, false);
					return;
				}
			}
			GClass1187.smethod_76(null);
		}

		// Token: 0x040011AD RID: 4525
		public static readonly GClass1187.GClass591 osuGameCallbacks = new GClass1187.GClass591();

		// Token: 0x040011AE RID: 4526
		public static EventHandler eventHandler;

		// Token: 0x040011AF RID: 4527
		public static GDelegate130 voidDelegate;

		// Token: 0x040011B0 RID: 4528
		public static GDelegate130 voidDelegate2;

		// Token: 0x040011B1 RID: 4529
		public static EventHandler eventHandler2;

		// Token: 0x040011B2 RID: 4530
		public static GDelegate130 voidDelegate3;

		// Token: 0x040011B3 RID: 4531
		public static GDelegate130 voidDelegate4;

		// Token: 0x040011B4 RID: 4532
		public static GDelegate130 voidDelegate5;

		// Token: 0x040011B5 RID: 4533
		public static GDelegate130 voidDelegate6;

		// Token: 0x040011B6 RID: 4534
		public static GClass1410.GDelegate117 _recoveredType04624307;

		// Token: 0x040011B7 RID: 4535
		public static Action action;

		// Token: 0x040011B8 RID: 4536
		public static EventHandler eventHandler3;

		// Token: 0x040011B9 RID: 4537
		public static Predicate<GClass1051> predicate;

		// Token: 0x040011BA RID: 4538
		public static Action<GClass531> action2;

		// Token: 0x040011BB RID: 4539
		public static GDelegate130 voidDelegate7;

		// Token: 0x040011BC RID: 4540
		public static Action<GClass1357> action3;

		// Token: 0x040011BD RID: 4541
		public static Action<GClass531> action4;

		// Token: 0x040011BE RID: 4542
		public static GDelegate130 voidDelegate8;

		// Token: 0x040011BF RID: 4543
		public static Predicate<GClass1457> predicate2;

		// Token: 0x040011C0 RID: 4544
		public static EventHandler eventHandler4;

		// Token: 0x040011C1 RID: 4545
		public static EventHandler eventHandler5;

		// Token: 0x040011C2 RID: 4546
		public static EventHandler eventHandler6;

		// Token: 0x040011C3 RID: 4547
		public static GDelegate130 voidDelegate9;

		// Token: 0x040011C4 RID: 4548
		public static GDelegate130 voidDelegate10;

		// Token: 0x040011C5 RID: 4549
		public static GDelegate130 voidDelegate11;

		// Token: 0x040011C6 RID: 4550
		public static EventHandler eventHandler7;

		// Token: 0x040011C7 RID: 4551
		public static GDelegate130 voidDelegate12;

		// Token: 0x040011C8 RID: 4552
		public static GDelegate130 voidDelegate13;

		// Token: 0x040011C9 RID: 4553
		public static GDelegate130 voidDelegate14;

		// Token: 0x040011CA RID: 4554
		public static GDelegate130 voidDelegate15;

		// Token: 0x040011CB RID: 4555
		public static GDelegate130 voidDelegate16;

		// Token: 0x040011CC RID: 4556
		public static GDelegate130 voidDelegate17;

		// Token: 0x040011CD RID: 4557
		public static GDelegate130 voidDelegate18;

		// Token: 0x02000418 RID: 1048
		[CompilerGenerated]
		private static class <>O
		{
			// Token: 0x040011CE RID: 4558
			public static GDelegate71 <0>__SetUpdateStatus;
		}
	}

	// Token: 0x0200041A RID: 1050
	// (Invoke) Token: 0x0600212F RID: 8495
	public delegate string GDelegate70();

	// Token: 0x0200041B RID: 1051
	public sealed class GClass592
	{
		// Token: 0x06002132 RID: 8498 RVA: 0x000B3B44 File Offset: 0x000B1D44
		internal void method_0()
		{
			try
			{
				this.gdelegate130_0();
			}
			catch (Exception exception_)
			{
				GClass1187.smethod_2(exception_);
			}
		}

		// Token: 0x040011D1 RID: 4561
		public GDelegate130 gdelegate130_0;
	}

	// Token: 0x0200041C RID: 1052
	public sealed class GClass593
	{
		// Token: 0x06002134 RID: 8500 RVA: 0x0001ABD1 File Offset: 0x00018DD1
		internal void method_0()
		{
			this.gclass539_0.gclass1405_0.Dispose();
		}

		// Token: 0x040011D2 RID: 4562
		public GClass539 gclass539_0;
	}

	// Token: 0x0200041D RID: 1053
	public sealed class GClass594
	{
		// Token: 0x06002136 RID: 8502 RVA: 0x0001ABE3 File Offset: 0x00018DE3
		internal void method_0()
		{
			GClass1187.smethod_22(this.nullable_0, this.nullable_1, this.bool_0, true);
		}

		// Token: 0x040011D3 RID: 4563
		public int? nullable_0;

		// Token: 0x040011D4 RID: 4564
		public int? nullable_1;

		// Token: 0x040011D5 RID: 4565
		public bool bool_0;
	}

	// Token: 0x0200041E RID: 1054
	public sealed class GClass595
	{
		// Token: 0x06002138 RID: 8504 RVA: 0x0001ABFD File Offset: 0x00018DFD
		internal void method_0()
		{
			GClass1486.gclass1494_22.SetValue(this.string_0);
			GClass651.smethod_9(null, true);
		}

		// Token: 0x040011D6 RID: 4566
		public string string_0;
	}

	// Token: 0x0200041F RID: 1055
	public sealed class GClass596
	{
		// Token: 0x0600213A RID: 8506 RVA: 0x0001AC17 File Offset: 0x00018E17
		internal void method_0()
		{
			bool flag = GClass1519.smethod_112();
			GClass1187.smethod_36(new GDelegate130(this.method_1));
			if (flag)
			{
				GClass1519.smethod_106();
			}
		}

		// Token: 0x0600213B RID: 8507 RVA: 0x0001AC37 File Offset: 0x00018E37
		internal void method_1()
		{
			GClass527.smethod_16(this.bool_0 ? "-setassociations" : "-setpermissions", true);
		}

		// Token: 0x040011D7 RID: 4567
		public bool bool_0;
	}

	// Token: 0x02000420 RID: 1056
	public sealed class GClass597
	{
		// Token: 0x0600213D RID: 8509 RVA: 0x0001AC54 File Offset: 0x00018E54
		internal bool method_0(GClass1051 gclass1051_0)
		{
			return gclass1051_0.bool_10 && gclass1051_0.method_42() == this.string_0;
		}

		// Token: 0x040011D8 RID: 4568
		public string string_0;
	}

	// Token: 0x02000421 RID: 1057
	public sealed class GClass598
	{
		// Token: 0x0600213F RID: 8511 RVA: 0x0001AC71 File Offset: 0x00018E71
		internal void method_0()
		{
			GClass1187.smethod_48(this.string_0);
		}

		// Token: 0x040011D9 RID: 4569
		public string[] string_0;

		// Token: 0x040011DA RID: 4570
		public string string_1;
	}

	// Token: 0x02000422 RID: 1058
	public sealed class GClass599
	{
		// Token: 0x06002141 RID: 8513 RVA: 0x0001AC7F File Offset: 0x00018E7F
		internal void method_0()
		{
			GClass1187.SetMode(this.genum113_0, this.bool_0);
		}

		// Token: 0x040011DB RID: 4571
		public GEnum113 genum113_0;

		// Token: 0x040011DC RID: 4572
		public bool bool_0;
	}

	// Token: 0x02000423 RID: 1059
	public sealed class GClass600
	{
		// Token: 0x040011DD RID: 4573
		public GClass563 gclass563_0;
	}

	// Token: 0x02000424 RID: 1060
	public sealed class GClass601
	{
		// Token: 0x040011DE RID: 4574
		public GEnum113 genum113_0;

		// Token: 0x040011DF RID: 4575
		public bool bool_0;

		// Token: 0x040011E0 RID: 4576
		public int int_0;
	}

	// Token: 0x02000425 RID: 1061
	public sealed class GClass602
	{
		// Token: 0x040011E1 RID: 4577
		public GEnum117 genum117_0;
	}

	// Token: 0x02000426 RID: 1062
	public sealed class GClass603
	{
		// Token: 0x06002146 RID: 8518 RVA: 0x000B3B78 File Offset: 0x000B1D78
		internal void method_0()
		{
			string text = string.Format("nekiosu{0} {1} {2}", GClass526.string_0, GClass526.string_1, (this.string_0.Length > 0) ? ("- " + this.string_0) : string.Empty).Trim();
			if (GClass1187.bool_6 && !GClass1187.bool_7)
			{
				text += string.Format(" Tournament Client {0}", GClass1187.short_0);
			}
			if (GClass1187.bool_7)
			{
				text += " Tournament Manager";
			}
			GClass1187.gclass1187_0.method_3().method_0(text);
		}

		// Token: 0x040011E2 RID: 4578
		public string string_0;
	}

	// Token: 0x02000427 RID: 1063
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x040011E3 RID: 4579
		public static DragEventHandler <0>__OnDragEnter;

		// Token: 0x040011E4 RID: 4580
		public static DragEventHandler <1>__OnFileDrop;

		// Token: 0x040011E5 RID: 4581
		public static EventHandler <2>__OnWindowBoundsChanged;

		// Token: 0x040011E6 RID: 4582
		public static EventHandler <3>__OnUserPanelClicked;

		// Token: 0x040011E7 RID: 4583
		public static GDelegate130 <4>__Refresh;

		// Token: 0x040011E8 RID: 4584
		public static EventHandler <5>__OnDialogClosed;
	}
}
