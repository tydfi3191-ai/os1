using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

// Token: 0x020003F9 RID: 1017
public static class GClass516
{
	// Token: 0x17000225 RID: 549
	// (get) Token: 0x06001FE7 RID: 8167 RVA: 0x00019FDD File Offset: 0x000181DD
	// (set) Token: 0x06001FE8 RID: 8168 RVA: 0x00019FE4 File Offset: 0x000181E4
	public static string VisibleGameRoot { get; private set; }

	// Token: 0x17000226 RID: 550
	// (get) Token: 0x06001FE9 RID: 8169 RVA: 0x00019FEC File Offset: 0x000181EC
	public static bool IsContained
	{
		get
		{
			return GClass516.bool_0;
		}
	}

	// Token: 0x17000227 RID: 551
	// (get) Token: 0x06001FEA RID: 8170 RVA: 0x00019FF3 File Offset: 0x000181F3
	// (set) Token: 0x06001FEB RID: 8171 RVA: 0x00019FFA File Offset: 0x000181FA
	public static bool FullyOffline { get; set; }

	// Token: 0x06001FEC RID: 8172 RVA: 0x000AA6EC File Offset: 0x000A88EC
	public static void smethod_0()
	{
		GClass516.bool_0 = GClass516.smethod_3();
		string[] array = new string[]
		{
			"http://",
			"https://",
			"ftp://"
		};
		for (int i = 0; i < array.Length; i++)
		{
			if (!WebRequest.RegisterPrefix(array[i], new GClass516.Class7()))
			{
				throw new SecurityException("Unable to install the offline HTTP boundary.");
			}
		}
		GClass516.string_0 = Path.Combine(Environment.CurrentDirectory, ".offline-local");
		GClass516.string_1 = Path.GetFullPath(Environment.CurrentDirectory).TrimEnd(new char[]
		{
			'\\',
			'/'
		});
		string path = Path.Combine(GClass516.string_0, "visible-game-root.txt");
		GClass516.VisibleGameRoot = (File.Exists(path) ? Path.GetFullPath(File.ReadAllText(path, Encoding.UTF8).Trim()).TrimEnd(new char[]
		{
			'\\',
			'/'
		}) : GClass516.string_1);
	}

	// Token: 0x06001FED RID: 8173 RVA: 0x000AA7D8 File Offset: 0x000A89D8
	public static string smethod_1(string string_4)
	{
		if (!string.IsNullOrEmpty(string_4) && !string.IsNullOrEmpty(GClass516.string_1) && !string.IsNullOrEmpty(GClass516.VisibleGameRoot))
		{
			string_4 = GClass516.smethod_2(string_4, GClass516.string_1, GClass516.VisibleGameRoot);
			return GClass516.smethod_2(string_4, GClass516.string_1.Replace('\\', '/'), GClass516.VisibleGameRoot.Replace('\\', '/'));
		}
		return string_4;
	}

	// Token: 0x06001FEE RID: 8174 RVA: 0x000AA83C File Offset: 0x000A8A3C
	private static string smethod_2(string string_4, string string_5, string string_6)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		int num2;
		while ((num2 = string_4.IndexOf(string_5, num, StringComparison.OrdinalIgnoreCase)) >= 0)
		{
			int num3 = num2 + string_5.Length;
			bool flag = num3 == string_4.Length || string_4[num3] == '\\' || string_4[num3] == '/' || char.IsWhiteSpace(string_4[num3]) || string_4[num3] == '"' || string_4[num3] == '\'';
			stringBuilder.Append(string_4, num, num2 - num);
			stringBuilder.Append(flag ? string_6 : string_4.Substring(num2, string_5.Length));
			num = num3;
		}
		stringBuilder.Append(string_4, num, string_4.Length - num);
		return stringBuilder.ToString();
	}

	// Token: 0x06001FEF RID: 8175 RVA: 0x000AA8F8 File Offset: 0x000A8AF8
	private static bool smethod_3()
	{
		bool result;
		try
		{
			IntPtr intptr_;
			if (Class11.OpenProcessToken(Class11.GetCurrentProcess(), 8U, out intptr_))
			{
				try
				{
					return GClass516.smethod_6(intptr_, 29) == 1;
				}
				finally
				{
					Class11.CloseHandle(intptr_);
				}
			}
			result = false;
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	// Token: 0x06001FF0 RID: 8176 RVA: 0x000AA954 File Offset: 0x000A8B54
	public static void smethod_4(IntPtr intptr_0, bool bool_1 = true)
	{
		IntPtr intptr_;
		if (!Class11.OpenProcessToken(intptr_0, 8U, out intptr_))
		{
			throw new Win32Exception(Marshal.GetLastWin32Error());
		}
		try
		{
			if (GClass516.smethod_6(intptr_, 29) != 1)
			{
				throw new SecurityException("Run with OfflineLauncher.exe. Uncontained launches are refused.");
			}
			if (GClass516.smethod_6(intptr_, 30) != 0)
			{
				throw new SecurityException("The offline container must have zero capabilities.");
			}
			if (bool_1)
			{
				IntPtr intPtr = GClass516.smethod_5(intptr_, 31);
				try
				{
					GClass516.smethod_7(Marshal.ReadIntPtr(intPtr));
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
				}
			}
		}
		finally
		{
			Class11.CloseHandle(intptr_);
		}
	}

	// Token: 0x06001FF1 RID: 8177 RVA: 0x000AA9EC File Offset: 0x000A8BEC
	private static IntPtr smethod_5(IntPtr intptr_0, int int_0)
	{
		int num;
		Class11.GetTokenInformation(intptr_0, int_0, IntPtr.Zero, 0, out num);
		if (num < 4 || num > 1048576)
		{
			throw new SecurityException("Unable to verify the offline process token.");
		}
		IntPtr intPtr = Marshal.AllocHGlobal(num);
		if (!Class11.GetTokenInformation(intptr_0, int_0, intPtr, num, out num))
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			Marshal.FreeHGlobal(intPtr);
			throw new Win32Exception(lastWin32Error);
		}
		return intPtr;
	}

	// Token: 0x06001FF2 RID: 8178 RVA: 0x000AAA48 File Offset: 0x000A8C48
	private static int smethod_6(IntPtr intptr_0, int int_0)
	{
		IntPtr intPtr = GClass516.smethod_5(intptr_0, int_0);
		int result;
		try
		{
			result = Marshal.ReadInt32(intPtr);
		}
		finally
		{
			Marshal.FreeHGlobal(intPtr);
		}
		return result;
	}

	// Token: 0x06001FF3 RID: 8179 RVA: 0x000AAA80 File Offset: 0x000A8C80
	private static void smethod_7(IntPtr intptr_0)
	{
		uint num2;
		IntPtr intPtr;
		uint num = Class11.NetworkIsolationGetAppContainerConfig(out num2, out intPtr);
		if (num != 0U)
		{
			throw new Win32Exception((int)num);
		}
		try
		{
			int num3 = (IntPtr.Size == 8) ? 16 : 8;
			for (uint num4 = 0U; num4 < num2; num4 += 1U)
			{
				if (Class11.EqualSid(intptr_0, Marshal.ReadIntPtr(intPtr, checked((int)num4 * num3))))
				{
					throw new SecurityException("Loopback exemptions are forbidden for the offline container.");
				}
			}
		}
		finally
		{
			int num5 = (IntPtr.Size == 8) ? 16 : 8;
			for (uint num6 = 0U; num6 < num2; num6 += 1U)
			{
				Class11.HeapFree(Class11.GetProcessHeap(), 0U, Marshal.ReadIntPtr(intPtr, checked((int)num6 * num5)));
			}
			Class11.HeapFree(Class11.GetProcessHeap(), 0U, intPtr);
		}
	}

	// Token: 0x06001FF4 RID: 8180 RVA: 0x0001A002 File Offset: 0x00018202
	public static void smethod_8(string string_4)
	{
		throw new WebException("Offline build: " + string_4 + " is disabled.", WebExceptionStatus.RequestCanceled);
	}

	// Token: 0x06001FF5 RID: 8181 RVA: 0x000AAB38 File Offset: 0x000A8D38
	public static bool smethod_9(string string_4)
	{
		if (string.IsNullOrEmpty(string_4))
		{
			return false;
		}
		string_4 = string_4.Trim().ToLowerInvariant();
		int num = string_4.IndexOf("://", StringComparison.Ordinal);
		if (num >= 0)
		{
			string_4 = string_4.Substring(num + 3);
		}
		int num2 = string_4.IndexOfAny(new char[]
		{
			'/',
			'\\',
			'?',
			'#'
		});
		if (num2 >= 0)
		{
			string_4 = string_4.Substring(0, num2);
		}
		int num3 = string_4.LastIndexOf('@');
		if (num3 >= 0)
		{
			string_4 = string_4.Substring(num3 + 1);
		}
		int num4 = string_4.LastIndexOf(':');
		if (num4 >= 0 && string_4.IndexOf(']') < num4)
		{
			string_4 = string_4.Substring(0, num4);
		}
		string_4 = string_4.TrimEnd(new char[]
		{
			'.'
		});
		return string_4 == "ppy.sh" || string_4.EndsWith(".ppy.sh", StringComparison.Ordinal);
	}

	// Token: 0x06001FF6 RID: 8182 RVA: 0x0001A01A File Offset: 0x0001821A
	public static void smethod_10(string string_4)
	{
		if (GClass516.smethod_9(string_4))
		{
			throw new WebException("Offline build: ppy.sh hosts are permanently blocked.", WebExceptionStatus.RequestProhibitedByProxy);
		}
	}

	// Token: 0x06001FF7 RID: 8183 RVA: 0x0001A031 File Offset: 0x00018231
	public static void smethod_11(Uri uri_0)
	{
		if (uri_0 != null)
		{
			GClass516.smethod_10(uri_0.IsAbsoluteUri ? uri_0.Host : uri_0.OriginalString);
		}
	}

	// Token: 0x06001FF8 RID: 8184 RVA: 0x0001A057 File Offset: 0x00018257
	public static WebRequest smethod_12(string string_4)
	{
		GClass516.smethod_10(string_4);
		GClass516.smethod_8("network request");
		return null;
	}

	// Token: 0x06001FF9 RID: 8185 RVA: 0x0001A06A File Offset: 0x0001826A
	public static WebRequest smethod_13(Uri uri_0)
	{
		GClass516.smethod_11(uri_0);
		GClass516.smethod_8("network request");
		return null;
	}

	// Token: 0x06001FFA RID: 8186 RVA: 0x0001A07D File Offset: 0x0001827D
	public static IPAddress[] smethod_14(string string_4)
	{
		GClass516.smethod_10(string_4);
		GClass516.smethod_8("DNS lookup");
		return null;
	}

	// Token: 0x06001FFB RID: 8187 RVA: 0x0001A090 File Offset: 0x00018290
	public static Process Start(ProcessStartInfo processStartInfo_0)
	{
		GClass516.smethod_8("external process or browser");
		return null;
	}

	// Token: 0x06001FFC RID: 8188 RVA: 0x0001A090 File Offset: 0x00018290
	public static Process Start(string string_4)
	{
		GClass516.smethod_8("external process or browser");
		return null;
	}

	// Token: 0x06001FFD RID: 8189 RVA: 0x0001A090 File Offset: 0x00018290
	public static Process Start(string string_4, string string_5)
	{
		GClass516.smethod_8("external process or browser");
		return null;
	}

	// Token: 0x06001FFE RID: 8190 RVA: 0x0001A09D File Offset: 0x0001829D
	public static bool smethod_15(Process process_0)
	{
		GClass516.smethod_8("external process or browser");
		return false;
	}

	// Token: 0x06001FFF RID: 8191 RVA: 0x0001A0AA File Offset: 0x000182AA
	public static bool smethod_16(string string_4)
	{
		if (!GClass516.bool_0)
		{
			return GClass516.smethod_26(false, string_4);
		}
		return GClass516.smethod_28("open", string_4, true, out string_4);
	}

	// Token: 0x06002000 RID: 8192 RVA: 0x0001A0C9 File Offset: 0x000182C9
	public static bool smethod_17(string string_4)
	{
		if (!GClass516.bool_0)
		{
			return GClass516.smethod_26(false, string_4);
		}
		return GClass516.smethod_28("reveal", string_4, true, out string_4);
	}

	// Token: 0x06002001 RID: 8193 RVA: 0x0001A0E8 File Offset: 0x000182E8
	public static bool smethod_18(string string_4)
	{
		if (!GClass516.bool_0)
		{
			return GClass516.smethod_26(true, string_4);
		}
		return GClass516.smethod_28("directory", string_4, true, out string_4);
	}

	// Token: 0x06002002 RID: 8194 RVA: 0x000AAC08 File Offset: 0x000A8E08
	public static bool smethod_19(IntPtr intptr_0)
	{
		string text;
		return GClass516.bool_0 && GClass516.smethod_28("drop-window", intptr_0.ToInt64().ToString(CultureInfo.InvariantCulture), true, out text);
	}

	// Token: 0x06002003 RID: 8195 RVA: 0x000AAC40 File Offset: 0x000A8E40
	public static bool smethod_20(out bool bool_1)
	{
		if (!GClass516.bool_0)
		{
			bool_1 = false;
			return true;
		}
		string a;
		bool flag = GClass516.smethod_28("refresh", "", true, out a);
		bool_1 = (flag && a == "OK CHANGED");
		return flag;
	}

	// Token: 0x06002004 RID: 8196 RVA: 0x000AAC80 File Offset: 0x000A8E80
	public static bool smethod_21(int int_0, int int_1, bool bool_1)
	{
		if (!GClass516.bool_0 && (int_1 > 0 || int_0 > 0))
		{
			bool result;
			try
			{
				string text = (int_1 > 0) ? int_1.ToString(CultureInfo.InvariantCulture) : "";
				string text2 = (int_0 > 0) ? ("https://osu.ppy.sh/beatmapsets/" + int_0.ToString(CultureInfo.InvariantCulture)) : null;
				string fileName = (int_1 > 0) ? ("https://osu.ppy.sh/beatmaps/" + text) : text2;
				if (bool_1 && text2 != null)
				{
					fileName = text2 + "/discussion" + ((text.Length > 0) ? ("/" + text) : "");
				}
				Process.Start(new ProcessStartInfo(fileName)
				{
					UseShellExecute = true
				});
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}
		return false;
	}

	// Token: 0x06002005 RID: 8197 RVA: 0x0001A107 File Offset: 0x00018307
	public static bool smethod_22(string string_4)
	{
		return string_4 != null && Regex.IsMatch(string_4, "\\Ahttps://(discord\\.gg|discord\\.com/invite)/[A-Za-z0-9-]{2,32}\\z");
	}

	// Token: 0x06002006 RID: 8198 RVA: 0x000AAD48 File Offset: 0x000A8F48
	public static bool smethod_23(string string_4)
	{
		if (!GClass516.bool_0 && GClass516.smethod_22(string_4))
		{
			bool result;
			try
			{
				Process.Start(new ProcessStartInfo(string_4)
				{
					UseShellExecute = true
				});
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}
		return false;
	}

	// Token: 0x06002007 RID: 8199 RVA: 0x000AAD94 File Offset: 0x000A8F94
	public static bool smethod_24(string string_4)
	{
		if (!GClass516.bool_0 && Array.IndexOf<string>(GClass516.string_3, string_4) >= 0)
		{
			bool result;
			try
			{
				Process.Start(new ProcessStartInfo("https://nekiosu.nekiak.com/tutorial#" + string_4)
				{
					UseShellExecute = true
				});
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}
		return false;
	}

	// Token: 0x06002008 RID: 8200 RVA: 0x000AADF0 File Offset: 0x000A8FF0
	public static bool smethod_25(string string_4)
	{
		if (!GClass516.bool_0 && !string.IsNullOrEmpty(string_4) && string_4.Length <= 24)
		{
			foreach (char c in string_4)
			{
				if (c < '0' || c > '9')
				{
					return false;
				}
			}
			bool result;
			try
			{
				Process.Start(new ProcessStartInfo("https://discord.com/oauth2/authorize?client_id=" + string_4 + "&integration_type=1&scope=applications.commands")
				{
					UseShellExecute = true
				});
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}
		return false;
	}

	// Token: 0x06002009 RID: 8201 RVA: 0x000AAE7C File Offset: 0x000A907C
	private static bool smethod_26(bool bool_1, string string_4)
	{
		bool result;
		try
		{
			if (!string.IsNullOrEmpty(string_4) && !string_4.StartsWith("\\\\", StringComparison.Ordinal))
			{
				string text = Path.GetFullPath(string_4).TrimEnd(new char[]
				{
					'\\',
					'/'
				});
				if (new DriveInfo(Path.GetPathRoot(text)).DriveType == DriveType.Network)
				{
					result = false;
				}
				else
				{
					bool flag = Directory.Exists(text);
					if (bool_1 && !flag)
					{
						result = false;
					}
					else
					{
						if (!flag)
						{
							if (!File.Exists(text))
							{
								return false;
							}
							string value = Path.GetExtension(text).ToLowerInvariant();
							if (Array.IndexOf<string>(new string[]
							{
								".png",
								".jpg",
								".jpeg",
								".bmp",
								".gif",
								".osu",
								".osz",
								".osk",
								".osr",
								".txt",
								".log"
							}, value) < 0)
							{
								return false;
							}
						}
						Process.Start(new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"), (flag ? "" : "/select,") + "\"" + text + "\"")
						{
							UseShellExecute = false
						});
						result = true;
					}
				}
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

	// Token: 0x0600200A RID: 8202 RVA: 0x000AAFEC File Offset: 0x000A91EC
	public static bool smethod_27(out string string_4)
	{
		string_4 = null;
		if (!GClass516.bool_0 || GClass516.string_0 == null || !File.Exists(Path.Combine(GClass516.string_0, "ready")))
		{
			return false;
		}
		string path = Path.Combine(GClass516.string_0, "imports");
		if (!Directory.Exists(path))
		{
			return false;
		}
		foreach (string path2 in Directory.GetFiles(path, "*.import"))
		{
			try
			{
				string path3 = File.ReadAllText(path2, Encoding.UTF8).Trim();
				File.Delete(path2);
				string fullPath = Path.GetFullPath(path3);
				string value = Path.Combine(GClass516.string_0, "staged") + Path.DirectorySeparatorChar.ToString();
				if (fullPath.StartsWith(value, StringComparison.OrdinalIgnoreCase) && File.Exists(fullPath))
				{
					string a = Path.GetExtension(fullPath).ToLowerInvariant();
					if (!(a != ".osu") || !(a != ".osz") || !(a != ".osk") || !(a != ".osr"))
					{
						string_4 = fullPath;
						return true;
					}
				}
			}
			catch (IOException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		return false;
	}

	// Token: 0x0600200B RID: 8203 RVA: 0x000AB13C File Offset: 0x000A933C
	private static bool smethod_28(string string_4, string string_5, bool bool_1, out string string_6)
	{
		string_6 = null;
		if (GClass516.string_0 != null && File.Exists(Path.Combine(GClass516.string_0, "ready")))
		{
			if (string_5 != null && string_5.Length <= 8192)
			{
				char[] array = new char[3];
				array[0] = '\r';
				array[1] = '\n';
				if (string_5.IndexOfAny(array) < 0)
				{
					try
					{
						string str = Guid.NewGuid().ToString("N");
						string text = Path.Combine(GClass516.string_0, "requests", str + ".request");
						string text2 = text + ".tmp";
						File.WriteAllText(text2, string_4 + "\n" + string_5, Encoding.UTF8);
						File.Move(text2, text);
						if (!bool_1)
						{
							return true;
						}
						string path = Path.Combine(GClass516.string_0, "responses", str + ".response");
						Stopwatch stopwatch = Stopwatch.StartNew();
						while (stopwatch.ElapsedMilliseconds < 8000L)
						{
							if (File.Exists(path))
							{
								string_6 = File.ReadAllText(path, Encoding.UTF8).Trim();
								File.Delete(path);
								return string_6.StartsWith("OK", StringComparison.Ordinal);
							}
							Thread.Sleep(15);
						}
					}
					catch (IOException)
					{
					}
					catch (UnauthorizedAccessException)
					{
					}
					return false;
				}
			}
			return false;
		}
		return false;
	}

	// Token: 0x040010B8 RID: 4280
	private static string string_0;

	// Token: 0x040010B9 RID: 4281
	private static string string_1;

	// Token: 0x040010BA RID: 4282
	private static bool bool_0;

	// Token: 0x040010BD RID: 4285
	public const string string_2 = "https://nekiosu.nekiak.com/tutorial";

	// Token: 0x040010BE RID: 4286
	private static readonly string[] string_3 = new string[]
	{
		"osu-api",
		"discord-bot"
	};

	// Token: 0x020003FA RID: 1018
	private sealed class Class7 : IWebRequestCreate
	{
		// Token: 0x0600200D RID: 8205 RVA: 0x0001A136 File Offset: 0x00018336
		public WebRequest Create(Uri uri)
		{
			GClass516.smethod_11(uri);
			GClass516.smethod_8("network request");
			return null;
		}
	}
}
