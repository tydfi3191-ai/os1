using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Resources;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;
using OpenTK.Graphics;

// Token: 0x0200040E RID: 1038
public static class GClass527
{
	// Token: 0x06002080 RID: 8320 RVA: 0x0001A4ED File Offset: 0x000186ED
	internal static string smethod_0()
	{
		string result;
		if ((result = GClass527.string_0) == null)
		{
			result = (GClass527.string_0 = Application.ExecutablePath);
		}
		return result;
	}

	// Token: 0x06002081 RID: 8321 RVA: 0x0001A503 File Offset: 0x00018703
	internal static string smethod_1()
	{
		return Path.GetFileNameWithoutExtension(GClass527.smethod_0());
	}

	// Token: 0x06002082 RID: 8322 RVA: 0x0001A50F File Offset: 0x0001870F
	internal static string smethod_2()
	{
		return Path.GetFileName(GClass527.smethod_0());
	}

	// Token: 0x06002083 RID: 8323 RVA: 0x0001A51B File Offset: 0x0001871B
	internal static string smethod_3()
	{
		if (GClass527.string_1 != null)
		{
			return GClass527.string_1;
		}
		return GClass527.string_1 = Path.GetDirectoryName(GClass527.smethod_0());
	}

	// Token: 0x06002084 RID: 8324 RVA: 0x000AE4E0 File Offset: 0x000AC6E0
	[STAThread]
	internal static void smethod_4()
	{
		string location = typeof(GClass512).Assembly.Location;
		GClass527.string_0 = location;
		GClass527.string_1 = (GClass515.InstallDirectory ?? Path.GetDirectoryName(location));
		GClass527.string_2 = new string[]
		{
			location
		};
		GClass527.bool_2 = false;
		Environment.CurrentDirectory = GClass527.string_1;
		try
		{
			Application.SetCompatibleTextRenderingDefault(false);
		}
		catch (InvalidOperationException)
		{
		}
		Directory.CreateDirectory("Logs");
		Directory.CreateDirectory("Songs");
		Directory.CreateDirectory("Skins");
		string logDirectory = GClass515.LogDirectory;
		Directory.CreateDirectory(logDirectory);
		GClass1479.smethod_0(logDirectory);
		GClass1490.string_0 = (GClass515.DataDirectory ?? GClass527.string_1);
		string[] array = GClass515.smethod_10();
		string text = (array.Length > 1) ? string.Join(" ", array, 1, array.Length - 1) : null;
		if (text != null && GClass515.smethod_17())
		{
			GClass1313.smethod_5(text);
			return;
		}
		if (Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE") != "1")
		{
			Form0.smethod_5();
		}
		GClass527.smethod_8(text);
	}

	// Token: 0x06002085 RID: 8325 RVA: 0x0001A53A File Offset: 0x0001873A
	internal static void smethod_5()
	{
		GClass516.Start("osu!.exe", "-go");
		GClass527.smethod_15();
	}

	// Token: 0x06002086 RID: 8326 RVA: 0x000AE5F0 File Offset: 0x000AC7F0
	private static void smethod_6(string[] string_4)
	{
		string text = string_4[0].Trim(new char[]
		{
			'"'
		});
		if (text.IndexOf(Path.DirectorySeparatorChar) >= 0)
		{
			GClass527.string_0 = text;
		}
		if (string_4.Length > 1)
		{
			bool flag;
			if (GClass527.smethod_7(string_4, out flag))
			{
				return;
			}
			if (flag)
			{
				string_4 = new string[0];
			}
		}
		string text2 = (string_4.Length > 1) ? string.Join(" ", string_4, 1, string_4.Length - 1) : null;
		bool flag2 = text2 != null || GClass527.bool_0;
		try
		{
			try
			{
				if (!flag2)
				{
					InterProcessOsu interProcessOsu = GClass1313.smethod_4();
					if (interProcessOsu != null && interProcessOsu.WakeUp())
					{
						return;
					}
				}
			}
			catch
			{
			}
			using (GClass1561 gclass = new GClass1561(GClass527.guid_0, flag2 ? -1 : 5000))
			{
				try
				{
					if (!gclass.method_0() && text2 != null)
					{
						GClass1313.smethod_5(text2);
						return;
					}
					GClass527.smethod_8(text2);
				}
				catch (BadImageFormatException badImageFormatException_)
				{
					GClass527.smethod_11(badImageFormatException_);
				}
				catch
				{
				}
			}
		}
		catch (GException22)
		{
		}
		GClass527.smethod_12(false);
	}

	// Token: 0x06002087 RID: 8327 RVA: 0x000AE720 File Offset: 0x000AC920
	private static bool smethod_7(string[] string_4, out bool bool_5)
	{
		GClass527.GStruct113 gstruct = default(GClass527.GStruct113);
		gstruct.string_0 = string_4;
		gstruct.int_0 = 1;
		bool_5 = false;
		string a;
		while ((a = GClass527.smethod_19(ref gstruct)) != null)
		{
			uint num = GClass1546.smethod_0(a);
			if (num <= 1324264909U)
			{
				if (num != 552904152U)
				{
					if (num != 1292286484U)
					{
						if (num == 1324264909U)
						{
							if (a == "-multi")
							{
								GClass527.bool_0 = true;
								bool_5 = true;
							}
						}
					}
					else if (a == "-setpermissions")
					{
						Environment.CurrentDirectory = Path.GetDirectoryName(GClass527.smethod_0());
						GClass1187.smethod_44(false);
						return true;
					}
				}
				else if (a == "-arcade")
				{
					GClass1187.bool_26 = true;
					bool_5 = true;
				}
			}
			else if (num <= 3822232796U)
			{
				if (num != 2013816119U)
				{
					if (num == 3822232796U)
					{
						if (a == "-setassociations")
						{
							Environment.CurrentDirectory = Path.GetDirectoryName(GClass527.smethod_0());
							GClass1187.smethod_44(true);
							return true;
						}
					}
				}
				else if (a == "-benchmark")
				{
					GClass1187.bool_18 = true;
					return false;
				}
			}
			else if (num != 3858182660U)
			{
				if (num != 4096500472U)
				{
				}
			}
			else if (a == "-devserver")
			{
				string text = GClass527.smethod_19(ref gstruct);
				if (!string.IsNullOrEmpty(text) && !GClass516.smethod_9(text))
				{
					GClass526.string_2 = "https://osu." + text;
					GClass526.string_3 = "https://s." + text;
					GClass526.string_4 = "https://b." + text;
					GClass526.string_5 = "https://a." + text;
					GClass526.string_6 = "https://assets." + text;
					GClass527.string_3 = text;
				}
				bool_5 = true;
			}
		}
		return false;
	}

	// Token: 0x06002088 RID: 8328 RVA: 0x000AE8EC File Offset: 0x000ACAEC
	private static void smethod_8(string string_4)
	{
		if (string_4 != null && string_4.StartsWith("-"))
		{
			string_4 = null;
		}
		AppDomain.CurrentDomain.UnhandledException += GClass527.GClass529.instance.method_0;
		Application.ThreadException += delegate(object sender, ThreadExceptionEventArgs e)
		{
			GClass527.smethod_10(e.Exception, false);
		};
		GClass1187.smethod_77(false, false);
		try
		{
			if (GClass1601.smethod_1())
			{
				GClass527.bool_2 = false;
			}
			GClass527.smethod_9();
			GClass527.bool_1 = true;
			using (Process.GetCurrentProcess())
			{
			}
			GClass614 gclass = null;
			GClass379 gclass2 = new GClass379(1);
			GClass513.smethod_0();
			try
			{
				new GClass1187(string_4).method_10();
			}
			catch (Exception arg)
			{
				if (GClass1486.gclass1491_145 || GClass1486.gclass1491_144)
				{
					GClass1479.smethod_4(string.Format("Handling startup failure: {0}", arg), GEnum206.Runtime, (GEnum245)1);
					try
					{
						GClass1479.smethod_4("Attempting without forced optimus", GEnum206.Runtime, (GEnum245)1);
						GClass1486.gclass1491_145 = false;
						new GClass1187(string_4).method_10();
					}
					catch
					{
						GClass1479.smethod_4("failed", GEnum206.Runtime, (GEnum245)1);
						try
						{
							GClass1479.smethod_4("Attempting without compatibility context", GEnum206.Runtime, (GEnum245)1);
							GClass1486.gclass1491_144 = false;
							new GClass1187(string_4).method_10();
						}
						catch
						{
							GClass1479.smethod_4("failed", GEnum206.Runtime, (GEnum245)1);
							try
							{
								GClass1479.smethod_4("Attempting without fullscreen", GEnum206.Runtime, (GEnum245)1);
								GClass1486.gclass1491_124 = false;
								new GClass1187(string_4).method_10();
							}
							catch
							{
								GClass1479.smethod_4("failed", GEnum206.Runtime, (GEnum245)1);
							}
						}
					}
				}
			}
			finally
			{
				((IDisposable)gclass2).Dispose();
			}
			if (gclass != null)
			{
				gclass.Dispose();
			}
		}
		catch (MissingManifestResourceException exception_)
		{
			GClass527.smethod_14(true, exception_);
		}
		catch (UnauthorizedAccessException)
		{
			GClass527.bool_3 = true;
		}
		catch (TypeInitializationException exception_2)
		{
			GClass527.smethod_14(true, exception_2);
		}
		catch (Exception ex)
		{
			if (!(ex is BadImageFormatException) || !GClass527.smethod_11(ex as BadImageFormatException))
			{
				new ErrorDialog(ex, true).ShowDialog();
			}
		}
	}

	// Token: 0x06002089 RID: 8329 RVA: 0x000AEBB4 File Offset: 0x000ACDB4
	private static void smethod_9()
	{
		if (!GClass527.bool_2)
		{
			return;
		}
		try
		{
			new Thread(new ThreadStart(new GClass527.GClass530
			{
				bitmap_0 = GClass466.GetSplashImage()
			}.method_0))
			{
				IsBackground = true
			}.Start();
		}
		catch
		{
		}
	}

	// Token: 0x0600208A RID: 8330 RVA: 0x000AEC0C File Offset: 0x000ACE0C
	private static void smethod_10(Exception exception_0, bool bool_5)
	{
		GClass527.GClass528 CS_0024_003C_003E8__locals11 = new GClass527.GClass528();
		CS_0024_003C_003E8__locals11.exception_0 = exception_0;
		CS_0024_003C_003E8__locals11.bool_0 = bool_5;
		try
		{
			if (GClass1187.gclass563_0 is GClass572)
			{
				GClass572.gclass572_0.gclass1095_0.method_38(true, false, false, true);
			}
		}
		catch (Exception)
		{
		}
		if ((CS_0024_003C_003E8__locals11.exception_0 is BadImageFormatException && GClass527.smethod_11(CS_0024_003C_003E8__locals11.exception_0 as BadImageFormatException)) || CS_0024_003C_003E8__locals11.exception_0 is GraphicsContextException)
		{
			return;
		}
		if (CS_0024_003C_003E8__locals11.exception_0 is GException24)
		{
			GClass1262.smethod_0("osu! was unable to obtain a graphics context. If this is the first time you've seen this, please try restarting your PC.\n\nIf this is a fresh install, you may be missing graphics drivers.");
			new ErrorDialog(CS_0024_003C_003E8__locals11.exception_0, false).ShowDialog();
			Environment.Exit(0);
		}
		TypeInitializationException ex = CS_0024_003C_003E8__locals11.exception_0 as TypeInitializationException;
		if (ex != null)
		{
			GClass527.smethod_14(true, ex);
		}
		GClass1187.gclass621_0.Schedule(delegate()
		{
			GClass1187.smethod_65(true);
			new ErrorDialog(CS_0024_003C_003E8__locals11.exception_0, true).ShowDialog();
			if (CS_0024_003C_003E8__locals11.bool_0)
			{
				Environment.Exit(-1);
				return;
			}
			GClass1187.smethod_65(false);
		}, false);
		while (CS_0024_003C_003E8__locals11.bool_0)
		{
			Thread.Sleep(60000);
		}
	}

	// Token: 0x0600208B RID: 8331 RVA: 0x0001A551 File Offset: 0x00018751
	private static bool smethod_11(BadImageFormatException badImageFormatException_0)
	{
		if (!GClass527.list_0.Contains(badImageFormatException_0.FileName) && !GClass527.list_0.Contains(badImageFormatException_0.FileName + ".dll"))
		{
			return false;
		}
		GClass527.smethod_14(true, badImageFormatException_0);
		return true;
	}

	// Token: 0x0600208C RID: 8332 RVA: 0x000AED3C File Offset: 0x000ACF3C
	private static void smethod_12(bool bool_5)
	{
		if (GClass527.bool_4)
		{
			return;
		}
		GClass527.bool_4 = true;
		if (GClass1187.genum117_0 == GEnum117.NeedsRestart && GClass1187.genum113_1 != GEnum113.Exit)
		{
			try
			{
				GClass527.smethod_20();
				return;
			}
			catch
			{
				return;
			}
		}
		if (GClass527.bool_3 || bool_5)
		{
			GClass527.smethod_20();
		}
	}

	// Token: 0x0600208D RID: 8333 RVA: 0x0001A58B File Offset: 0x0001878B
	internal static void smethod_13(bool bool_5)
	{
		GClass527.bool_3 = true;
		if (GClass1187.genum117_0 != GEnum117.NeedsRestart)
		{
			File.WriteAllBytes(".require_update", new byte[0]);
		}
		if (bool_5)
		{
			GClass516.Start("osu!.exe");
			GClass527.smethod_15();
		}
	}

	// Token: 0x0600208E RID: 8334 RVA: 0x000AED90 File Offset: 0x000ACF90
	internal static void smethod_14(bool bool_5, Exception exception_0)
	{
		GClass1474.smethod_0("Running repair ({0})", new object[]
		{
			bool_5.ToString()
		});
		if (exception_0 != null)
		{
			GClass1474.smethod_0("This repair was triggered by an exception: {0}", new object[]
			{
				exception_0.ToString()
			});
		}
		GClass516.Start("osu!.exe", bool_5 ? "-fix-framework" : "-repair");
		GClass527.smethod_15();
	}

	// Token: 0x0600208F RID: 8335 RVA: 0x0001A5BE File Offset: 0x000187BE
	internal static void smethod_15()
	{
		Process.GetCurrentProcess().Kill();
	}

	// Token: 0x06002090 RID: 8336 RVA: 0x000AEDF4 File Offset: 0x000ACFF4
	internal static bool smethod_16(string string_4, bool bool_5)
	{
		ProcessStartInfo processStartInfo_ = new ProcessStartInfo
		{
			UseShellExecute = true,
			WorkingDirectory = Environment.CurrentDirectory,
			FileName = GClass527.smethod_0(),
			Arguments = (string_4 ?? string.Empty),
			Verb = "runas"
		};
		try
		{
			Process process = GClass516.Start(processStartInfo_);
			if (bool_5)
			{
				if (process != null && !process.WaitForExit(60000))
				{
					GClass1262.smethod_0("osu! took a bit too long while trying to perform an elevated operation (" + (string_4 ?? "unknown") + ").\\nPlease report this.");
					return false;
				}
				return true;
			}
		}
		catch
		{
			return false;
		}
		GClass527.smethod_15();
		return true;
	}

	// Token: 0x06002091 RID: 8337 RVA: 0x000AEEA0 File Offset: 0x000AD0A0
	internal static bool smethod_17()
	{
		WindowsIdentity current = WindowsIdentity.GetCurrent();
		return current != null && new WindowsPrincipal(current).IsInRole(WindowsBuiltInRole.Administrator);
	}

	// Token: 0x06002092 RID: 8338 RVA: 0x000AEEC8 File Offset: 0x000AD0C8
	internal static void smethod_18(string string_4)
	{
		if (string.IsNullOrEmpty(string_4))
		{
			string_4 = Environment.CurrentDirectory;
		}
		if (!GClass527.smethod_17())
		{
			GClass527.smethod_16("-allowuserwrites " + string_4, true);
			return;
		}
		if (!Directory.Exists(string_4))
		{
			Directory.CreateDirectory(string_4);
		}
		GClass605.smethod_28(string_4);
	}

	// Token: 0x06002093 RID: 8339 RVA: 0x000AEF14 File Offset: 0x000AD114
	internal static string smethod_19(ref GClass527.GStruct113 gstruct113_0)
	{
		if (gstruct113_0.string_0.Length <= gstruct113_0.int_0)
		{
			return null;
		}
		string[] array = gstruct113_0.string_0;
		int int_ = gstruct113_0.int_0;
		gstruct113_0.int_0 = int_ + 1;
		return array[int_];
	}

	// Token: 0x06002094 RID: 8340 RVA: 0x0001A5CA File Offset: 0x000187CA
	internal static void smethod_20()
	{
		if (!string.IsNullOrEmpty(GClass527.string_3))
		{
			GClass516.Start("osu!.exe", "-devserver " + GClass527.string_3);
			return;
		}
		GClass516.Start("osu!.exe");
	}

	// Token: 0x04001116 RID: 4374
	internal static bool bool_0;

	// Token: 0x04001117 RID: 4375
	internal static Guid guid_0 = new Guid("{20F7B388-7444-42CC-9388-C23275781FF8}");

	// Token: 0x04001118 RID: 4376
	private static string string_0;

	// Token: 0x04001119 RID: 4377
	private static string string_1;

	// Token: 0x0400111A RID: 4378
	public static bool bool_1;

	// Token: 0x0400111B RID: 4379
	private static bool bool_2 = true;

	// Token: 0x0400111C RID: 4380
	internal static bool bool_3;

	// Token: 0x0400111D RID: 4381
	internal static string[] string_2;

	// Token: 0x0400111E RID: 4382
	private static readonly List<string> list_0 = new List<string>
	{
		"avcodec-51.dll",
		"avformat-52.dll",
		"avutil-49.dll",
		"bass.dll",
		"bass_fx.dll",
		"pthreadGC2.dll",
		"d3dcompiler_47.dll",
		"libEGL.dll",
		"libGLESv2.dll",
		"Microsoft.Ink.dll",
		"OpenTK.dll",
		"osu!gameplay.dll",
		"osu!ui.dll",
		"osu!seasonal.dll"
	};

	// Token: 0x0400111F RID: 4383
	private static bool bool_4;

	// Token: 0x04001120 RID: 4384
	internal static string string_3 = string.Empty;

	// Token: 0x0200040F RID: 1039
	public sealed class GClass528
	{
		// Token: 0x04001121 RID: 4385
		public Exception exception_0;

		// Token: 0x04001122 RID: 4386
		public bool bool_0;
	}

	// Token: 0x02000410 RID: 1040
	[Serializable]
	public sealed class GClass529
	{
		// Token: 0x06002097 RID: 8343 RVA: 0x0001A5FE File Offset: 0x000187FE
		internal void method_0(object sender, UnhandledExceptionEventArgs e)
		{
			GClass527.smethod_10(e.ExceptionObject as Exception, true);
		}

		// Token: 0x04001123 RID: 4387
		public static readonly GClass527.GClass529 instance = new GClass527.GClass529();

		// Token: 0x04001124 RID: 4388
		public static ResolveEventHandler resolveEventHandler;

		// Token: 0x04001125 RID: 4389
		public static Predicate<string> predicate;

		// Token: 0x04001126 RID: 4390
		public static UnhandledExceptionEventHandler unhandledExceptionEventHandler;

		// Token: 0x04001127 RID: 4391
		public static ThreadExceptionEventHandler threadExceptionEventHandler;
	}

	// Token: 0x02000411 RID: 1041
	public sealed class GClass530
	{
		// Token: 0x0600209A RID: 8346 RVA: 0x000AF018 File Offset: 0x000AD218
		internal void method_0()
		{
			try
			{
				Application.Run(new SplashScreen(this.bitmap_0));
			}
			catch
			{
			}
		}

		// Token: 0x04001128 RID: 4392
		public Bitmap bitmap_0;
	}

	// Token: 0x02000412 RID: 1042
	[StructLayout(LayoutKind.Auto)]
	public struct GStruct113
	{
		// Token: 0x04001129 RID: 4393
		public string[] string_0;

		// Token: 0x0400112A RID: 4394
		public int int_0;
	}
}
