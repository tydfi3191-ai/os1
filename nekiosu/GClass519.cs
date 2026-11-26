using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

// Token: 0x020003FD RID: 1021
public static class GClass519
{
	// Token: 0x06002022 RID: 8226 RVA: 0x000AC018 File Offset: 0x000AA218
	public static GClass519.GClass521 smethod_0(string string_4)
	{
		string text = "?v=" + Uri.EscapeDataString("1.1.8");
		if (string_4 != null && Regex.IsMatch(string_4, "^[0-9a-f]{32}$"))
		{
			text = text + "&id=" + string_4;
		}
		string @string = Encoding.UTF8.GetString(GClass519.Get("https://nekiosu.nekiak.com/version.json" + text, 65536L, null, 6000));
		GClass519.GClass520 gclass = new GClass519.GClass520
		{
			string_0 = GClass519.smethod_8(@string, "version"),
			string_1 = GClass519.smethod_8(@string, "url"),
			string_2 = (GClass519.smethod_8(@string, "sha256") ?? "").ToLowerInvariant()
		};
		if (gclass.string_0 == null)
		{
			throw new InvalidOperationException("The version file is not as expected.");
		}
		string text2 = GClass519.smethod_8(@string, "minimum");
		GClass519.GClass521 gclass2 = new GClass519.GClass521
		{
			bool_0 = Regex.IsMatch(@string, "\"enabled\"\\s*:\\s*false"),
			bool_1 = (text2 != null && GClass519.smethod_7("1.1.8", text2) < 0),
			string_0 = GClass519.smethod_8(@string, "message"),
			string_1 = (GClass516.smethod_22(GClass519.smethod_8(@string, "discord")) ? GClass519.smethod_8(@string, "discord") : null)
		};
		if (GClass519.smethod_7(gclass.string_0, "1.1.8") > 0)
		{
			if (gclass.string_1 != null)
			{
				if (gclass.string_2.Length == 64)
				{
					gclass2.gclass520_0 = gclass;
					return gclass2;
				}
			}
			throw new InvalidOperationException("The version file is not as expected.");
		}
		return gclass2;
	}

	// Token: 0x06002023 RID: 8227 RVA: 0x000AC194 File Offset: 0x000AA394
	public static bool smethod_1()
	{
		bool result;
		try
		{
			result = NetworkInterface.GetIsNetworkAvailable();
		}
		catch (Exception)
		{
			result = true;
		}
		return result;
	}

	// Token: 0x06002024 RID: 8228 RVA: 0x0001A1AB File Offset: 0x000183AB
	public static string smethod_2()
	{
		return Encoding.UTF8.GetString(GClass519.Get("https://nekiosu.nekiak.com/changelog?since=" + Uri.EscapeDataString("1.1.8"), 262144L, null, 6000)).Trim();
	}

	// Token: 0x06002025 RID: 8229 RVA: 0x000AC1C0 File Offset: 0x000AA3C0
	public static byte[] Download(GClass519.GClass520 gclass520_0, Action<double> action_0)
	{
		byte[] array = GClass519.Get(gclass520_0.string_1, 268435456L, action_0, 15000);
		string a;
		using (SHA256 sha = SHA256.Create())
		{
			a = BitConverter.ToString(sha.ComputeHash(array)).Replace("-", "").ToLowerInvariant();
		}
		if (a != gclass520_0.string_2)
		{
			throw new InvalidOperationException("The download does not match the version file (SHA-256).");
		}
		return array;
	}

	// Token: 0x06002026 RID: 8230 RVA: 0x000AC248 File Offset: 0x000AA448
	public static void smethod_3(byte[] byte_0, string string_4)
	{
		string fileName = Process.GetCurrentProcess().MainModule.FileName;
		string text = fileName + ".old";
		if (File.Exists(text))
		{
			File.Delete(text);
		}
		File.Move(fileName, text);
		try
		{
			File.WriteAllBytes(fileName, byte_0);
		}
		catch
		{
			File.Move(text, fileName);
			throw;
		}
		GClass519.smethod_4(string_4);
		Class3.smethod_2();
		Class3.smethod_4();
		Process.Start(new ProcessStartInfo(fileName)
		{
			UseShellExecute = false,
			WorkingDirectory = Path.GetDirectoryName(fileName)
		});
		Environment.Exit(0);
	}

	// Token: 0x06002027 RID: 8231 RVA: 0x000AC2E0 File Offset: 0x000AA4E0
	private static void smethod_4(string string_4)
	{
		try
		{
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\{7E2B5C1A-4F3D-4B8E-9A61-2C5D8F0E3B47}_is1", true))
			{
				if (registryKey != null && !string.IsNullOrEmpty(string_4))
				{
					registryKey.SetValue("DisplayVersion", string_4);
					registryKey.SetValue("DisplayName", "nekiosu");
				}
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06002028 RID: 8232 RVA: 0x000AC354 File Offset: 0x000AA554
	public static void smethod_5()
	{
		try
		{
			string fileName = Process.GetCurrentProcess().MainModule.FileName;
			string text = "\"" + fileName + "\" \"%1\"";
			using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Classes\\nekiosu\\shell\\open\\command"))
			{
				if (registryKey != null && string.Equals(registryKey.GetValue("") as string, text, StringComparison.OrdinalIgnoreCase))
				{
					return;
				}
			}
			using (RegistryKey registryKey2 = Registry.CurrentUser.CreateSubKey("Software\\Classes\\nekiosu"))
			{
				registryKey2.SetValue("", "URL:nekiosu");
				registryKey2.SetValue("URL Protocol", "");
				using (RegistryKey registryKey3 = registryKey2.CreateSubKey("DefaultIcon"))
				{
					registryKey3.SetValue("", "\"" + fileName + "\",0");
				}
				using (RegistryKey registryKey4 = registryKey2.CreateSubKey("shell\\open\\command"))
				{
					registryKey4.SetValue("", text);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x06002029 RID: 8233 RVA: 0x000AC4A0 File Offset: 0x000AA6A0
	public static void smethod_6()
	{
		try
		{
			string path = Process.GetCurrentProcess().MainModule.FileName + ".old";
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x0600202A RID: 8234 RVA: 0x000AC4EC File Offset: 0x000AA6EC
	public static int smethod_7(string string_4, string string_5)
	{
		string[] array = (string_4 ?? "0").Split(new char[]
		{
			'.'
		});
		string[] array2 = (string_5 ?? "0").Split(new char[]
		{
			'.'
		});
		int i = 0;
		while (i < Math.Max(array.Length, array2.Length))
		{
			int num2;
			int num = (i >= array.Length || !int.TryParse(array[i], out num2)) ? 0 : num2;
			int num4;
			int num3 = (i >= array2.Length || !int.TryParse(array2[i], out num4)) ? 0 : num4;
			if (num != num3)
			{
				if (num >= num3)
				{
					return 1;
				}
				return -1;
			}
			else
			{
				i++;
			}
		}
		return 0;
	}

	// Token: 0x0600202B RID: 8235 RVA: 0x000AC588 File Offset: 0x000AA788
	private static string smethod_8(string string_4, string string_5)
	{
		Match match = Regex.Match(string_4, "\"" + string_5 + "\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)*)\"");
		if (!match.Success)
		{
			return null;
		}
		string value = match.Groups[1].Value;
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		for (int i = 0; i < value.Length; i++)
		{
			char c = value[i];
			if (c == '\\' && i + 1 < value.Length)
			{
				char c2 = value[++i];
				if (c2 <= 'f')
				{
					if (c2 == 'b')
					{
						stringBuilder.Append('\b');
						goto IL_131;
					}
					if (c2 == 'f')
					{
						stringBuilder.Append('\f');
						goto IL_131;
					}
				}
				else
				{
					if (c2 == 'n')
					{
						stringBuilder.Append('\n');
						goto IL_131;
					}
					switch (c2)
					{
					case 'r':
						stringBuilder.Append('\r');
						goto IL_131;
					case 't':
						stringBuilder.Append('\t');
						goto IL_131;
					case 'u':
					{
						int num;
						if (i + 4 < value.Length && int.TryParse(value.Substring(i + 1, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out num))
						{
							stringBuilder.Append((char)num);
							i += 4;
							goto IL_131;
						}
						goto IL_131;
					}
					}
				}
				stringBuilder.Append(c2);
			}
			else
			{
				stringBuilder.Append(c);
			}
			IL_131:;
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600202C RID: 8236 RVA: 0x000AC6DC File Offset: 0x000AA8DC
	private static byte[] Get(string string_4, long long_1, Action<double> action_0, int int_2)
	{
		Uri uri = new Uri(string_4);
		bool isLoopback = uri.IsLoopback;
		if (uri.Scheme != Uri.UriSchemeHttps && (!isLoopback || !(uri.Scheme == Uri.UriSchemeHttp)))
		{
			throw new InvalidOperationException("Updates are only fetched over HTTPS.");
		}
		if (!isLoopback && !string.Equals(uri.Host, "nekiosu.nekiak.com", StringComparison.OrdinalIgnoreCase))
		{
			throw new InvalidOperationException("Updates only come from nekiosu.nekiak.com.");
		}
		GClass516.smethod_10(uri.Host);
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.CreateDefault(uri);
		httpWebRequest.Method = "GET";
		httpWebRequest.AllowAutoRedirect = false;
		httpWebRequest.UserAgent = GClass517.string_0;
		httpWebRequest.Timeout = int_2;
		httpWebRequest.ReadWriteTimeout = int_2;
		byte[] result;
		try
		{
			using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
			{
				if (httpWebResponse.StatusCode != HttpStatusCode.OK)
				{
					throw new InvalidOperationException("The update server answered " + ((int)httpWebResponse.StatusCode).ToString() + ".");
				}
				long contentLength = httpWebResponse.ContentLength;
				if (contentLength > long_1)
				{
					throw new InvalidOperationException("The download is too large.");
				}
				using (Stream responseStream = httpWebResponse.GetResponseStream())
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						byte[] array = new byte[65536];
						int count;
						while ((count = responseStream.Read(array, 0, array.Length)) > 0)
						{
							memoryStream.Write(array, 0, count);
							if (memoryStream.Length > long_1)
							{
								throw new InvalidOperationException("The download is too large.");
							}
							if (action_0 != null && contentLength > 0L)
							{
								action_0((double)memoryStream.Length / (double)contentLength);
							}
						}
						result = memoryStream.ToArray();
					}
				}
			}
		}
		catch (WebException ex)
		{
			HttpWebResponse httpWebResponse2 = ex.Response as HttpWebResponse;
			throw new InvalidOperationException((httpWebResponse2 != null) ? ("The update server answered " + ((int)httpWebResponse2.StatusCode).ToString() + ".") : "The update server could not be reached.");
		}
		return result;
	}

	// Token: 0x040010D1 RID: 4305
	public const string string_0 = "1.1.8";

	// Token: 0x040010D2 RID: 4306
	private const string string_1 = "https://nekiosu.nekiak.com";

	// Token: 0x040010D3 RID: 4307
	private const string string_2 = "nekiosu.nekiak.com";

	// Token: 0x040010D4 RID: 4308
	private const int int_0 = 6000;

	// Token: 0x040010D5 RID: 4309
	private const int int_1 = 15000;

	// Token: 0x040010D6 RID: 4310
	private const long long_0 = 268435456L;

	// Token: 0x040010D7 RID: 4311
	private const string string_3 = "Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\{7E2B5C1A-4F3D-4B8E-9A61-2C5D8F0E3B47}_is1";

	// Token: 0x020003FE RID: 1022
	public sealed class GClass520
	{
		// Token: 0x040010D8 RID: 4312
		public string string_0;

		// Token: 0x040010D9 RID: 4313
		public string string_1;

		// Token: 0x040010DA RID: 4314
		public string string_2;
	}

	// Token: 0x020003FF RID: 1023
	public sealed class GClass521
	{
		// Token: 0x040010DB RID: 4315
		public GClass519.GClass520 gclass520_0;

		// Token: 0x040010DC RID: 4316
		public bool bool_0;

		// Token: 0x040010DD RID: 4317
		public bool bool_1;

		// Token: 0x040010DE RID: 4318
		public string string_0;

		// Token: 0x040010DF RID: 4319
		public string string_1;
	}
}
