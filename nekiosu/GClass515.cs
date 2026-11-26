using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

// Token: 0x020003E3 RID: 995
public static class GClass515
{
	// Token: 0x17000219 RID: 537
	// (get) Token: 0x06001F45 RID: 8005 RVA: 0x00019B01 File Offset: 0x00017D01
	// (set) Token: 0x06001F46 RID: 8006 RVA: 0x00019B08 File Offset: 0x00017D08
	public static string ExecutableDirectory { get; private set; }

	// Token: 0x1700021A RID: 538
	// (get) Token: 0x06001F47 RID: 8007 RVA: 0x00019B10 File Offset: 0x00017D10
	// (set) Token: 0x06001F48 RID: 8008 RVA: 0x00019B17 File Offset: 0x00017D17
	public static string InstallDirectory { get; private set; }

	// Token: 0x1700021B RID: 539
	// (get) Token: 0x06001F49 RID: 8009 RVA: 0x00019B1F File Offset: 0x00017D1F
	// (set) Token: 0x06001F4A RID: 8010 RVA: 0x00019B26 File Offset: 0x00017D26
	public static string DataDirectory { get; private set; }

	// Token: 0x1700021C RID: 540
	// (get) Token: 0x06001F4B RID: 8011 RVA: 0x00019B2E File Offset: 0x00017D2E
	public static bool HasOwnDataDirectory
	{
		get
		{
			return GClass515.DataDirectory != null && !string.Equals(GClass515.DataDirectory, GClass515.InstallDirectory, StringComparison.OrdinalIgnoreCase);
		}
	}

	// Token: 0x1700021D RID: 541
	// (get) Token: 0x06001F4C RID: 8012 RVA: 0x00019B4C File Offset: 0x00017D4C
	public static string PicturesDirectory
	{
		get
		{
			if (!GClass515.HasOwnDataDirectory)
			{
				return Path.Combine(GClass515.InstallDirectory, "Data", "profiles");
			}
			return Path.Combine(GClass515.DataDirectory, "profiles");
		}
	}

	// Token: 0x1700021E RID: 542
	// (get) Token: 0x06001F4D RID: 8013 RVA: 0x00019B79 File Offset: 0x00017D79
	public static string CacheDirectory
	{
		get
		{
			if (!GClass515.HasOwnDataDirectory)
			{
				return Path.Combine(GClass515.InstallDirectory, "Data", "nekiosu");
			}
			return Path.Combine(GClass515.DataDirectory, "cache");
		}
	}

	// Token: 0x1700021F RID: 543
	// (get) Token: 0x06001F4E RID: 8014 RVA: 0x000A0C7C File Offset: 0x0009EE7C
	public static string LogDirectory
	{
		get
		{
			if (GClass515.HasOwnDataDirectory)
			{
				return Path.Combine(GClass515.DataDirectory, "Logs");
			}
			if (!GClass515.SharesStableInstall)
			{
				return Path.Combine(GClass515.InstallDirectory, "Logs");
			}
			return Path.Combine(GClass515.InstallDirectory, "Logs", "nekiosu");
		}
	}

	// Token: 0x06001F4F RID: 8015 RVA: 0x00019BA6 File Offset: 0x00017DA6
	public static string smethod_0(string string_8)
	{
		return GClass515.smethod_2(GClass515.DataDirectory ?? GClass515.InstallDirectory, GClass515.smethod_8(string_8));
	}

	// Token: 0x06001F50 RID: 8016 RVA: 0x00019BC1 File Offset: 0x00017DC1
	public static string smethod_1(string string_8)
	{
		string string_9;
		if ((string_9 = GClass515.DataDirectory) == null)
		{
			string_9 = (GClass515.InstallDirectory ?? AppDomain.CurrentDomain.BaseDirectory);
		}
		return GClass515.smethod_2(string_9, string_8);
	}

	// Token: 0x17000220 RID: 544
	// (get) Token: 0x06001F51 RID: 8017 RVA: 0x00019BE5 File Offset: 0x00017DE5
	public static string BackupDirectory
	{
		get
		{
			if (!GClass515.HasOwnDataDirectory)
			{
				return null;
			}
			return Path.Combine(GClass515.DataDirectory, "backups");
		}
	}

	// Token: 0x06001F52 RID: 8018 RVA: 0x000A0CCC File Offset: 0x0009EECC
	private static string smethod_2(string string_8, string string_9)
	{
		string text = GClass515.HasOwnDataDirectory ? GClass515.smethod_3(string_9) : null;
		if (text != null)
		{
			return Path.Combine(string_8, text, string_9);
		}
		return Path.Combine(string_8, string_9);
	}

	// Token: 0x06001F53 RID: 8019 RVA: 0x000A0D00 File Offset: 0x0009EF00
	private static string smethod_3(string string_8)
	{
		string text = string_8.ToLowerInvariant();
		if (text.EndsWith(".cfg") || text.EndsWith(".ini") || text == "nekiosu.hitsounds.json" || text == "nekiosu.gamma.json" || text == "nekiosu.scoreembed.json")
		{
			return "config";
		}
		if (text.EndsWith(".db") || text == "nekiosu.sync" || text == "replays.pending" || text == "nekiosu.checkpoints")
		{
			return "databases";
		}
		if (text == "nekiosu.profile" || text == "nekiosu.peaks.json" || text == "nekiosu.recent.json" || text == "nekiosu.id")
		{
			return "stats";
		}
		if (text == "nekiosu.discord-maps.json")
		{
			return "cache";
		}
		return null;
	}

	// Token: 0x06001F54 RID: 8020 RVA: 0x000A0DF4 File Offset: 0x0009EFF4
	private static void smethod_4()
	{
		try
		{
			foreach (string path in GClass515.string_3)
			{
				Directory.CreateDirectory(Path.Combine(GClass515.DataDirectory, path));
			}
			Directory.CreateDirectory(GClass515.BackupDirectory);
			foreach (string text in Directory.GetFiles(GClass515.DataDirectory))
			{
				string fileName = Path.GetFileName(text);
				bool flag;
				string text2 = (flag = (fileName.EndsWith(".backup", StringComparison.OrdinalIgnoreCase) || fileName.EndsWith(".bak", StringComparison.OrdinalIgnoreCase))) ? "backups" : GClass515.smethod_3(fileName);
				if (text2 != null)
				{
					string text3 = Path.Combine(GClass515.DataDirectory, text2, fileName);
					try
					{
						if (!File.Exists(text3))
						{
							File.Move(text, text3);
						}
						else if (flag)
						{
							File.Delete(text);
						}
					}
					catch (Exception)
					{
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x17000221 RID: 545
	// (get) Token: 0x06001F55 RID: 8021 RVA: 0x000A0EE8 File Offset: 0x0009F0E8
	public static string UsageId
	{
		get
		{
			if (GClass515.string_4 != null)
			{
				return GClass515.string_4;
			}
			string text = GClass515.HasOwnDataDirectory ? GClass515.DataDirectory : (GClass515.smethod_9(GClass515.ExecutableDirectory) ? GClass515.ExecutableDirectory : Path.Combine(GClass515.ExecutableDirectory, "data"));
			string text2 = Path.Combine(text, "nekiosu.id");
			string result;
			try
			{
				if (!string.Equals(text, GClass515.ExecutableDirectory, StringComparison.OrdinalIgnoreCase))
				{
					string text3 = text2;
					text = Path.Combine(text, "stats");
					text2 = Path.Combine(text, "nekiosu.id");
					if (File.Exists(text3) && !File.Exists(text2))
					{
						Directory.CreateDirectory(text);
						File.Move(text3, text2);
					}
				}
				if (File.Exists(text2))
				{
					foreach (string text4 in File.ReadAllLines(text2))
					{
						if (GClass515.smethod_5(text4.Trim()))
						{
							return GClass515.string_4 = text4.Trim();
						}
					}
				}
				string item = Guid.NewGuid().ToString("N");
				Directory.CreateDirectory(text);
				List<string> contents = new List<string>(GClass515.string_6)
				{
					item
				};
				File.WriteAllLines(text2, contents);
				result = (GClass515.string_4 = item);
			}
			catch (Exception)
			{
				result = (GClass515.string_4 = string.Empty);
			}
			return result;
		}
	}

	// Token: 0x06001F56 RID: 8022 RVA: 0x00019BFF File Offset: 0x00017DFF
	public static bool smethod_5(string string_8)
	{
		return string_8 != null && Regex.IsMatch(string_8, "^[0-9a-f]{32}$");
	}

	// Token: 0x17000222 RID: 546
	// (get) Token: 0x06001F57 RID: 8023 RVA: 0x00019C11 File Offset: 0x00017E11
	// (set) Token: 0x06001F58 RID: 8024 RVA: 0x00019C18 File Offset: 0x00017E18
	public static bool SharesStableInstall { get; private set; }

	// Token: 0x06001F59 RID: 8025
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool SetDllDirectory(string string_8);

	// Token: 0x06001F5A RID: 8026 RVA: 0x000A1034 File Offset: 0x0009F234
	public static void smethod_6()
	{
		GClass515.ExecutableDirectory = Path.GetDirectoryName(Path.GetFullPath(typeof(GClass515).Assembly.Location));
		AppDomain currentDomain = AppDomain.CurrentDomain;
		ResolveEventHandler value;
		if ((value = GClass515.<>O.<0>__ResolveLibrary) == null)
		{
			value = (GClass515.<>O.<0>__ResolveLibrary = new ResolveEventHandler(GClass515.smethod_29));
		}
		currentDomain.AssemblyResolve += value;
		GClass515.InstallDirectory = GClass515.ExecutableDirectory;
		GClass515.DataDirectory = GClass515.ExecutableDirectory;
		GClass519.smethod_6();
		if (GClass516.IsContained)
		{
			return;
		}
		bool flag = GClass515.smethod_10().Length > 1;
		if (Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE") != "1" && !Class3.smethod_0(GClass515.ExecutableDirectory, flag ? 0 : 1000) && !flag)
		{
			Class3.smethod_5();
			Environment.Exit(0);
		}
		GClass519.smethod_5();
		string string_ = Path.Combine(GClass515.ExecutableDirectory, "nekiosu.ini");
		string text = GClass515.smethod_15(string_, "OsuFolder");
		GClass516.FullyOffline = string.Equals(GClass515.smethod_15(string_, "FullyOffline"), "true", StringComparison.OrdinalIgnoreCase);
		string text2 = null;
		string string_2 = null;
		if (text != null)
		{
			if (GClass515.smethod_9(text))
			{
				text2 = text;
			}
			else
			{
				string_2 = "The osu! folder that was set could not be found.";
			}
		}
		else if (GClass515.smethod_9(GClass515.ExecutableDirectory))
		{
			text2 = GClass515.ExecutableDirectory;
		}
		bool flag2 = Environment.GetEnvironmentVariable("OSU_OFFLINE_SMOKE") == "1" || (GClass515.smethod_10().Length > 1 && GClass515.smethod_17());
		bool flag3 = string.Equals(GClass515.smethod_15(string_, "SkipLauncher"), "true", StringComparison.OrdinalIgnoreCase);
		bool bool_ = false;
		if (text2 != null && !flag2 && flag3 && !GClass515.smethod_11())
		{
			GClass519.GClass521 gclass = GClass515.smethod_12();
			if (gclass != null && (gclass.bool_0 || gclass.bool_1))
			{
				bool_ = true;
			}
			else if (gclass != null && gclass.gclass520_0 != null)
			{
				GClass515.smethod_13();
				if (!Form0.smethod_11(gclass.gclass520_0))
				{
					Environment.Exit(0);
				}
				flag2 = true;
			}
			else
			{
				flag2 = true;
			}
		}
		if (text2 == null || !flag2)
		{
			if (text == null)
			{
				string text3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "osu!");
				text = (GClass515.smethod_9(text3) ? text3 : null);
			}
			GClass514 gclass2 = GClass515.smethod_14(text2 ?? text, string_2, flag3, bool_);
			if (gclass2 == null)
			{
				Environment.Exit(0);
			}
			GClass515.smethod_16(string_, gclass2);
			GClass516.FullyOffline = gclass2.bool_0;
			text2 = gclass2.string_0;
		}
		GClass515.InstallDirectory = Path.GetFullPath(text2).TrimEnd(new char[]
		{
			'\\',
			'/'
		});
		GClass515.SharesStableInstall = File.Exists(Path.Combine(GClass515.InstallDirectory, "osu!.exe"));
		GClass515.DataDirectory = (string.Equals(GClass515.InstallDirectory, GClass515.ExecutableDirectory, StringComparison.OrdinalIgnoreCase) ? GClass515.InstallDirectory : Path.Combine(GClass515.ExecutableDirectory, "data"));
		if (GClass515.HasOwnDataDirectory)
		{
			Directory.CreateDirectory(GClass515.DataDirectory);
			GClass515.smethod_4();
			GClass515.smethod_18();
		}
		if (!string.Equals(GClass515.InstallDirectory, GClass515.ExecutableDirectory, StringComparison.OrdinalIgnoreCase))
		{
			GClass515.SetDllDirectory(GClass515.InstallDirectory);
		}
		GClass515.smethod_20();
		GClass515.smethod_7();
	}

	// Token: 0x06001F5B RID: 8027 RVA: 0x000A1318 File Offset: 0x0009F518
	private static void smethod_7()
	{
		string string_ = GClass515.smethod_0("osu!." + GClass515.smethod_22(Environment.UserName) + ".cfg");
		if (GClass515.smethod_15(string_, "LowLatencyAudio") == "1" && GClass515.smethod_15(string_, "AudioCompatibility") != "1")
		{
			Class160.smethod_28();
		}
	}

	// Token: 0x06001F5C RID: 8028 RVA: 0x000A1378 File Offset: 0x0009F578
	public static string smethod_8(string string_8)
	{
		string result;
		if (GClass515.dictionary_0.TryGetValue(string_8, out result))
		{
			return result;
		}
		if (string_8.StartsWith("osu!.", StringComparison.OrdinalIgnoreCase) && string_8.EndsWith(".cfg", StringComparison.OrdinalIgnoreCase))
		{
			return "nekiosu." + string_8.Substring(5);
		}
		return string_8;
	}

	// Token: 0x06001F5D RID: 8029 RVA: 0x000A13C8 File Offset: 0x0009F5C8
	private static bool smethod_9(string string_8)
	{
		bool result;
		try
		{
			if (!string.IsNullOrEmpty(string_8) && Directory.Exists(string_8))
			{
				bool flag = File.Exists(Path.Combine(string_8, "osu!.exe")) || File.Exists(Path.Combine(string_8, "osu!.db")) || File.Exists(Path.Combine(string_8, "osu!.nekiosu.db"));
				foreach (string path in GClass515.string_2)
				{
					if (!File.Exists(Path.Combine(string_8, path)) && !File.Exists(Path.Combine(GClass515.ExecutableDirectory, path)))
					{
						return false;
					}
				}
				result = flag;
			}
			else
			{
				result = false;
			}
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	// Token: 0x06001F5E RID: 8030 RVA: 0x000A1480 File Offset: 0x0009F680
	internal static string[] smethod_10()
	{
		List<string> list = new List<string>();
		foreach (string text in Environment.GetCommandLineArgs())
		{
			if (!string.Equals(text, "--launcher", StringComparison.OrdinalIgnoreCase))
			{
				list.Add(text);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06001F5F RID: 8031
	[DllImport("user32.dll")]
	private static extern short GetAsyncKeyState(int int_0);

	// Token: 0x06001F60 RID: 8032 RVA: 0x000A14C8 File Offset: 0x0009F6C8
	private static bool smethod_11()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			if (string.Equals(commandLineArgs[i], "--launcher", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		try
		{
			if (((int)GClass515.GetAsyncKeyState(16) & 32768) != 0)
			{
				return true;
			}
		}
		catch (Exception)
		{
		}
		return (Control.ModifierKeys & Keys.Shift) > Keys.None;
	}

	// Token: 0x06001F61 RID: 8033 RVA: 0x000A1534 File Offset: 0x0009F734
	private static GClass519.GClass521 smethod_12()
	{
		if (!GClass516.FullyOffline && GClass519.smethod_1())
		{
			GClass519.GClass521 result;
			try
			{
				result = GClass519.smethod_0(GClass515.UsageId);
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}
		return null;
	}

	// Token: 0x06001F62 RID: 8034 RVA: 0x000A1578 File Offset: 0x0009F778
	private static void smethod_13()
	{
		try
		{
			Application.SetCompatibleTextRenderingDefault(false);
		}
		catch (InvalidOperationException)
		{
		}
		Application.EnableVisualStyles();
	}

	// Token: 0x06001F63 RID: 8035 RVA: 0x000A15A8 File Offset: 0x0009F7A8
	private static GClass514 smethod_14(string string_8, string string_9, bool bool_0, bool bool_1)
	{
		GClass515.smethod_13();
		string text = "v1.1.8";
		bool fullyOffline = GClass516.FullyOffline;
		string text2 = text;
		Func<string, bool> func_;
		if ((func_ = GClass515.<>O.<1>__IsGameFolder) == null)
		{
			func_ = (GClass515.<>O.<1>__IsGameFolder = new Func<string, bool>(GClass515.smethod_9));
		}
		GClass514 choice;
		using (Form0 form = new Form0(string_8, fullyOffline, bool_0, bool_1, string_9, text2, func_))
		{
			Application.Run(form);
			choice = form.Choice;
		}
		return choice;
	}

	// Token: 0x06001F64 RID: 8036 RVA: 0x000A1618 File Offset: 0x0009F818
	private static string smethod_15(string string_8, string string_9)
	{
		try
		{
			if (!File.Exists(string_8))
			{
				return null;
			}
			foreach (string text in File.ReadAllLines(string_8, Encoding.UTF8))
			{
				int num = text.IndexOf('=');
				if (num > 0 && !text.TrimStart(Array.Empty<char>()).StartsWith("#", StringComparison.Ordinal) && text.Substring(0, num).Trim().Equals(string_9, StringComparison.OrdinalIgnoreCase))
				{
					string text2 = text.Substring(num + 1).Trim();
					return (text2.Length > 0) ? text2 : null;
				}
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	// Token: 0x06001F65 RID: 8037 RVA: 0x000A16CC File Offset: 0x0009F8CC
	private static void smethod_16(string string_8, GClass514 gclass514_0)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OsuFolder = ").Append(gclass514_0.string_0 ?? string.Empty).Append("\r\n");
			stringBuilder.Append("FullyOffline = ").Append(gclass514_0.bool_0 ? "true" : "false").Append("\r\n");
			stringBuilder.Append("SkipLauncher = ").Append(gclass514_0.bool_1 ? "true" : "false").Append("\r\n");
			File.WriteAllText(string_8, stringBuilder.ToString(), Encoding.UTF8);
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06001F66 RID: 8038 RVA: 0x000A1790 File Offset: 0x0009F990
	internal static bool smethod_17()
	{
		bool result;
		try
		{
			using (Process currentProcess = Process.GetCurrentProcess())
			{
				Process[] processesByName = Process.GetProcessesByName(currentProcess.ProcessName);
				Process[] array = processesByName;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Dispose();
				}
				result = (processesByName.Length > 1);
			}
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	// Token: 0x06001F67 RID: 8039 RVA: 0x000A1800 File Offset: 0x0009FA00
	private static void smethod_18()
	{
		List<string> list = new List<string>(GClass515.dictionary_0.Values)
		{
			"nekiosu.profile",
			"nekiosu.hud.ini",
			"nekiosu.sync"
		};
		try
		{
			foreach (string path in Directory.GetFiles(GClass515.InstallDirectory, "nekiosu.*.cfg"))
			{
				list.Add(Path.GetFileName(path));
			}
		}
		catch (Exception)
		{
		}
		foreach (string text in list)
		{
			GClass515.smethod_19(Path.Combine(GClass515.InstallDirectory, text), GClass515.smethod_2(GClass515.DataDirectory, text), false);
		}
		GClass515.smethod_19(Path.Combine(GClass515.InstallDirectory, "Data", "profiles"), GClass515.PicturesDirectory, true);
		GClass515.smethod_19(Path.Combine(GClass515.InstallDirectory, "Data", "nekiosu"), GClass515.CacheDirectory, true);
		GClass515.smethod_19(Path.Combine(GClass515.InstallDirectory, "Logs", "nekiosu"), GClass515.LogDirectory, true);
	}

	// Token: 0x06001F68 RID: 8040 RVA: 0x000A1938 File Offset: 0x0009FB38
	private static void smethod_19(string string_8, string string_9, bool bool_0)
	{
		try
		{
			if (bool_0 ? (Directory.Exists(string_8) && !Directory.Exists(string_9)) : (File.Exists(string_8) && !File.Exists(string_9)))
			{
				if (bool_0)
				{
					Directory.Move(string_8, string_9);
				}
				else
				{
					File.Move(string_8, string_9);
				}
			}
		}
		catch (Exception)
		{
			try
			{
				if (!bool_0 && File.Exists(string_8) && !File.Exists(string_9))
				{
					File.Copy(string_8, string_9);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	// Token: 0x06001F69 RID: 8041 RVA: 0x000A19C8 File Offset: 0x0009FBC8
	private static void smethod_20()
	{
		foreach (string text in new List<string>(GClass515.dictionary_0.Keys)
		{
			"osu!." + GClass515.smethod_22(Environment.UserName) + ".cfg"
		})
		{
			string text2 = Path.Combine(GClass515.InstallDirectory, text);
			string text3 = GClass515.smethod_0(text);
			try
			{
				if (!File.Exists(text3) && File.Exists(text2))
				{
					File.Copy(text2, text3);
					GClass515.smethod_28(text, File.GetLastWriteTimeUtc(text2).Ticks);
				}
			}
			catch (Exception)
			{
			}
		}
		if (!GClass515.HasOwnDataDirectory)
		{
			GClass515.smethod_21();
		}
	}

	// Token: 0x06001F6A RID: 8042 RVA: 0x000A1A9C File Offset: 0x0009FC9C
	private static void smethod_21()
	{
		try
		{
			string directoryName = Path.GetDirectoryName(Path.GetFullPath(GClass515.smethod_0("osu!.db")));
			string text = Path.Combine(directoryName, "backups");
			foreach (string searchPattern in new string[]
			{
				"*.backup",
				"*.bak"
			})
			{
				foreach (string text2 in Directory.GetFiles(directoryName, searchPattern))
				{
					if (Path.GetFileName(text2).IndexOf("nekiosu", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						try
						{
							Directory.CreateDirectory(text);
							string text3 = Path.Combine(text, Path.GetFileName(text2));
							if (File.Exists(text3))
							{
								File.Delete(text2);
							}
							else
							{
								File.Move(text2, text3);
							}
							goto IL_B3;
						}
						catch (Exception)
						{
							goto IL_B3;
						}
						break;
					}
					IL_B3:;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06001F6B RID: 8043 RVA: 0x000A1B88 File Offset: 0x0009FD88
	private static string smethod_22(string string_8)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in string_8 ?? string.Empty)
		{
			if (c != '.' && Array.IndexOf<char>(Path.GetInvalidFileNameChars(), c) < 0)
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x06001F6C RID: 8044 RVA: 0x000A1BE0 File Offset: 0x0009FDE0
	public static string smethod_23(string string_8)
	{
		string text = Path.Combine(GClass515.InstallDirectory, string_8);
		string result;
		try
		{
			if (!File.Exists(text))
			{
				result = null;
			}
			else
			{
				result = ((File.GetLastWriteTimeUtc(text).Ticks != GClass515.smethod_27(string_8)) ? text : null);
			}
		}
		catch (Exception)
		{
			result = null;
		}
		return result;
	}

	// Token: 0x06001F6D RID: 8045 RVA: 0x000A1C38 File Offset: 0x0009FE38
	public static string smethod_24(string string_8)
	{
		string result;
		try
		{
			string text = Path.Combine(GClass515.InstallDirectory, string_8);
			result = ((!File.Exists(text) || string.Equals(Path.GetFullPath(text), Path.GetFullPath(GClass515.smethod_0(string_8)), StringComparison.OrdinalIgnoreCase)) ? null : text);
		}
		catch (Exception)
		{
			result = null;
		}
		return result;
	}

	// Token: 0x06001F6E RID: 8046 RVA: 0x000A1C90 File Offset: 0x0009FE90
	public static void smethod_25(string string_8)
	{
		try
		{
			string path = Path.Combine(GClass515.InstallDirectory, string_8);
			if (File.Exists(path))
			{
				GClass515.smethod_28(string_8, File.GetLastWriteTimeUtc(path).Ticks);
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06001F6F RID: 8047 RVA: 0x000A1CDC File Offset: 0x0009FEDC
	private static Dictionary<string, long> smethod_26()
	{
		Dictionary<string, long> dictionary = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
		try
		{
			string path = GClass515.smethod_1("nekiosu.sync");
			if (File.Exists(path))
			{
				foreach (string text in File.ReadAllLines(path))
				{
					int num = text.LastIndexOf('=');
					long value;
					if (num > 0 && long.TryParse(text.Substring(num + 1), out value))
					{
						dictionary[text.Substring(0, num)] = value;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return dictionary;
	}

	// Token: 0x06001F70 RID: 8048 RVA: 0x000A1D70 File Offset: 0x0009FF70
	private static long smethod_27(string string_8)
	{
		long result;
		if (!GClass515.smethod_26().TryGetValue(string_8, out result))
		{
			return 0L;
		}
		return result;
	}

	// Token: 0x06001F71 RID: 8049 RVA: 0x000A1D98 File Offset: 0x0009FF98
	private static void smethod_28(string string_8, long long_0)
	{
		Dictionary<string, long> dictionary = GClass515.smethod_26();
		dictionary[string_8] = long_0;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, long> keyValuePair in dictionary)
		{
			stringBuilder.Append(keyValuePair.Key).Append('=').Append(keyValuePair.Value).Append("\r\n");
		}
		File.WriteAllText(GClass515.smethod_1("nekiosu.sync"), stringBuilder.ToString());
	}

	// Token: 0x06001F72 RID: 8050 RVA: 0x000A1E34 File Offset: 0x000A0034
	private static Assembly smethod_29(object object_0, ResolveEventArgs resolveEventArgs_0)
	{
		string name = new AssemblyName(resolveEventArgs_0.Name).Name;
		if (name.IndexOf("auth", StringComparison.OrdinalIgnoreCase) < 0 && !string.IsNullOrEmpty(GClass515.InstallDirectory))
		{
			Dictionary<string, Assembly> obj = GClass515.dictionary_1;
			Assembly result;
			lock (obj)
			{
				Assembly assembly;
				if (GClass515.dictionary_1.TryGetValue(name, out assembly))
				{
					result = assembly;
				}
				else
				{
					string text = Path.Combine(GClass515.InstallDirectory, name + ".dll");
					if (!File.Exists(text))
					{
						result = null;
					}
					else
					{
						Assembly assembly2 = Assembly.UnsafeLoadFrom(text);
						GClass515.dictionary_1[name] = assembly2;
						result = assembly2;
					}
				}
			}
			return result;
		}
		return null;
	}

	// Token: 0x04001032 RID: 4146
	private const string string_0 = "nekiosu.ini";

	// Token: 0x04001033 RID: 4147
	private const string string_1 = "nekiosu.sync";

	// Token: 0x04001034 RID: 4148
	private static readonly string[] string_2 = new string[]
	{
		"OpenTK.dll",
		"osu!ui.dll",
		"osu!gameplay.dll",
		"bass.dll"
	};

	// Token: 0x04001035 RID: 4149
	private static readonly Dictionary<string, string> dictionary_0 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"osu!.db",
			"osu!.nekiosu.db"
		},
		{
			"scores.db",
			"scores.nekiosu.db"
		},
		{
			"collection.db",
			"collection.nekiosu.db"
		},
		{
			"presence.db",
			"presence.nekiosu.db"
		},
		{
			"osu!.cfg",
			"nekiosu.cfg"
		}
	};

	// Token: 0x04001036 RID: 4150
	private static readonly Dictionary<string, Assembly> dictionary_1 = new Dictionary<string, Assembly>(StringComparer.OrdinalIgnoreCase);

	// Token: 0x0400103A RID: 4154
	private static readonly string[] string_3 = new string[]
	{
		"config",
		"databases",
		"stats",
		"cache"
	};

	// Token: 0x0400103B RID: 4155
	private static string string_4;

	// Token: 0x0400103C RID: 4156
	public const string string_5 = "nekiosu.id";

	// Token: 0x0400103D RID: 4157
	private static readonly string[] string_6 = new string[]
	{
		"# nekiosu usage statistics",
		"#",
		"# nekiosu uses a randomly generated and anonymous installation ID",
		"# to count active installations and game versions.",
		"#",
		"# No account, hardware fingerprint, or gameplay",
		"# activity is collected for analytics.",
		"#",
		"# This ID is deleted when you uninstall nekiosu.",
		string.Empty
	};

	// Token: 0x0400103F RID: 4159
	internal const string string_7 = "--launcher";

	// Token: 0x020003E4 RID: 996
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04001040 RID: 4160
		public static ResolveEventHandler <0>__ResolveLibrary;

		// Token: 0x04001041 RID: 4161
		public static Func<string, bool> <1>__IsGameFolder;
	}
}
