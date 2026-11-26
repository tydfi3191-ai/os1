using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

// Token: 0x020003FC RID: 1020
public static class GClass518
{
	// Token: 0x17000228 RID: 552
	// (get) Token: 0x06002013 RID: 8211 RVA: 0x000AB4E4 File Offset: 0x000A96E4
	public static bool IsConfigured
	{
		get
		{
			if (GClass516.FullyOffline)
			{
				return false;
			}
			object obj = GClass518.object_0;
			bool result;
			lock (obj)
			{
				result = (GClass518.string_6.Length > 0 && GClass518.string_7.Length > 0);
			}
			return result;
		}
	}

	// Token: 0x06002014 RID: 8212 RVA: 0x000AB548 File Offset: 0x000A9748
	public static void smethod_0(string string_9, string string_10)
	{
		string_9 = (string_9 ?? "").Trim();
		string_10 = (string_10 ?? "").Trim();
		foreach (char c in string_9)
		{
			if (c < '0' || c > '9')
			{
				IL_93:
				throw new ArgumentException("The client ID is a number.");
			}
		}
		object obj = GClass518.object_0;
		lock (obj)
		{
			if (string_9 == GClass518.string_6 && string_10 == GClass518.string_7)
			{
				return;
			}
			GClass518.string_6 = string_9;
			GClass518.string_7 = string_10;
			GClass518.string_8 = null;
			return;
		}
		goto IL_93;
	}

	// Token: 0x06002015 RID: 8213 RVA: 0x000AB604 File Offset: 0x000A9804
	public static void smethod_1()
	{
		object obj = GClass518.object_0;
		string text;
		string text2;
		lock (obj)
		{
			text = GClass518.string_6;
			text2 = GClass518.string_7;
		}
		if (text.Length != 0 && text2.Length != 0)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(string.Concat(new string[]
			{
				"client_id=",
				text,
				"&client_secret=",
				Uri.EscapeDataString(text2),
				"&grant_type=client_credentials&scope=public"
			}));
			HttpWebRequest httpWebRequest = GClass518.Create("https://osu.ppy.sh/oauth/token", "POST");
			httpWebRequest.ContentType = "application/x-www-form-urlencoded";
			httpWebRequest.ContentLength = (long)bytes.Length;
			string input;
			try
			{
				using (Stream requestStream = httpWebRequest.GetRequestStream())
				{
					requestStream.Write(bytes, 0, bytes.Length);
				}
				input = GClass518.smethod_10(httpWebRequest);
			}
			catch (WebException ex)
			{
				HttpWebResponse httpWebResponse = ex.Response as HttpWebResponse;
				if (httpWebResponse != null)
				{
					int statusCode = (int)httpWebResponse.StatusCode;
					httpWebResponse.Close();
					if (statusCode != 400)
					{
						if (statusCode != 401)
						{
							throw new InvalidOperationException("The osu! API answered with an error (" + statusCode.ToString() + ").");
						}
					}
					throw new InvalidOperationException("The client ID or client secret was not accepted.");
				}
				throw new InvalidOperationException("The osu! API could not be reached.");
			}
			Match match = Regex.Match(input, "\"access_token\"\\s*:\\s*\"([^\"]+)\"");
			Match match2 = Regex.Match(input, "\"expires_in\"\\s*:\\s*(\\d+)");
			if (!match.Success)
			{
				throw new InvalidOperationException("The osu! API did not return a token.");
			}
			int num = match2.Success ? int.Parse(match2.Groups[1].Value, CultureInfo.InvariantCulture) : 3600;
			obj = GClass518.object_0;
			lock (obj)
			{
				if (text == GClass518.string_6 && text2 == GClass518.string_7)
				{
					GClass518.string_8 = match.Groups[1].Value;
					GClass518.dateTime_0 = DateTime.UtcNow.AddSeconds((double)Math.Max(60, num - 120));
				}
				return;
			}
		}
		throw new InvalidOperationException("Enter a client ID and a client secret first.");
	}

	// Token: 0x06002016 RID: 8214 RVA: 0x000AB858 File Offset: 0x000A9A58
	public static string smethod_2(int int_2, string string_9, string[] string_10, bool bool_0, int int_3)
	{
		if (int_2 <= 0)
		{
			throw new ArgumentException("beatmapId");
		}
		if (string_9 != "osu" && string_9 != "taiko" && string_9 != "fruits" && string_9 != "mania")
		{
			throw new ArgumentException("mode");
		}
		StringBuilder stringBuilder = new StringBuilder(string.Format(CultureInfo.InvariantCulture, "https://osu.ppy.sh/api/v2/beatmaps/{0}/scores", int_2));
		stringBuilder.Append("?mode=").Append(string_9).Append("&limit=").Append(Math.Max(1, Math.Min(100, int_3)));
		if (bool_0)
		{
			stringBuilder.Append("&legacy_only=1");
		}
		if (string_10 != null)
		{
			foreach (string text in string_10)
			{
				if (text == null || text.Length != 2 || !GClass518.smethod_7(text[0]) || !GClass518.smethod_7(text[1]))
				{
					throw new ArgumentException("mods");
				}
				stringBuilder.Append("&mods[]=").Append(text);
			}
		}
		return GClass518.Get(stringBuilder.ToString(), "{\"scores\":[]}");
	}

	// Token: 0x06002017 RID: 8215 RVA: 0x000AB97C File Offset: 0x000A9B7C
	private static string smethod_3(string string_9)
	{
		if (string_9 != "osu" && string_9 != "taiko" && string_9 != "fruits" && string_9 != "mania")
		{
			throw new ArgumentException("mode");
		}
		return string_9;
	}

	// Token: 0x06002018 RID: 8216 RVA: 0x000AB9CC File Offset: 0x000A9BCC
	public static string smethod_4(string string_9, string string_10)
	{
		string_9 = (string_9 ?? "").Trim();
		if (string_9.Length != 0 && string_9.Length <= 32)
		{
			foreach (char c in string_9)
			{
				if (!GClass518.smethod_7(char.ToUpperInvariant(c)) && c != ' ' && c != '_' && c != '-' && c != '[' && c != ']')
				{
					throw new ArgumentException("The name has characters osu! names do not have.");
				}
			}
			return GClass518.Get(string.Format(CultureInfo.InvariantCulture, "https://osu.ppy.sh/api/v2/users/@{0}/{1}", Uri.EscapeDataString(string_9), GClass518.smethod_3(string_10)), null);
		}
		throw new ArgumentException("osu! names are 1 to 32 characters long.");
	}

	// Token: 0x06002019 RID: 8217 RVA: 0x000ABA78 File Offset: 0x000A9C78
	public static string smethod_5(long long_0, int int_2, int int_3, string string_9)
	{
		if (long_0 <= 0L)
		{
			throw new ArgumentException("userId");
		}
		if (int_2 < 0 || int_2 > 199)
		{
			throw new ArgumentException("offset");
		}
		if (int_3 < 1 || int_3 > 100)
		{
			throw new ArgumentException("limit");
		}
		return GClass518.Get(string.Format(CultureInfo.InvariantCulture, "https://osu.ppy.sh/api/v2/users/{0}/scores/best?mode={3}&legacy_only=1&limit={1}&offset={2}", new object[]
		{
			long_0,
			int_3,
			int_2,
			GClass518.smethod_3(string_9)
		}), "[]");
	}

	// Token: 0x0600201A RID: 8218 RVA: 0x000ABB0C File Offset: 0x000A9D0C
	public static string smethod_6(string string_9, int int_2, string string_10)
	{
		if (string_9 == null || string_9.Length != 2 || string_9[0] < 'A' || string_9[0] > 'Z' || string_9[1] < 'A' || string_9[1] > 'Z')
		{
			throw new ArgumentException("country");
		}
		if (int_2 < 1 || int_2 > 200)
		{
			throw new ArgumentException("page");
		}
		return GClass518.Get(string.Format(CultureInfo.InvariantCulture, "https://osu.ppy.sh/api/v2/rankings/{2}/performance?country={0}&cursor%5Bpage%5D={1}", string_9, int_2, GClass518.smethod_3(string_10)), null);
	}

	// Token: 0x0600201B RID: 8219 RVA: 0x000ABB98 File Offset: 0x000A9D98
	private static string Get(string string_9, string string_10)
	{
		int num = 0;
		for (;;)
		{
			object obj = GClass518.object_0;
			string text;
			lock (obj)
			{
				text = ((GClass518.string_8 == null || !(DateTime.UtcNow < GClass518.dateTime_0)) ? null : GClass518.string_8);
			}
			if (text == null)
			{
				GClass518.smethod_1();
				obj = GClass518.object_0;
				lock (obj)
				{
					text = GClass518.string_8;
				}
			}
			if (text == null)
			{
				break;
			}
			GClass518.smethod_8();
			HttpWebRequest httpWebRequest = GClass518.Create(string_9, "GET");
			httpWebRequest.Headers[HttpRequestHeader.Authorization] = "Bearer " + text;
			try
			{
				return GClass518.smethod_10(httpWebRequest);
			}
			catch (WebException ex)
			{
				HttpWebResponse httpWebResponse = ex.Response as HttpWebResponse;
				int num2 = (int)((httpWebResponse == null) ? ((HttpStatusCode)0) : httpWebResponse.StatusCode);
				if (httpWebResponse != null)
				{
					httpWebResponse.Close();
				}
				if (num2 == 401 && num == 0)
				{
					obj = GClass518.object_0;
					lock (obj)
					{
						GClass518.string_8 = null;
					}
				}
				else
				{
					if (num2 == 404)
					{
						return string_10;
					}
					throw new InvalidOperationException((num2 == 0) ? "The osu! API could not be reached." : ("The osu! API answered with an error (" + num2.ToString() + ")."));
				}
			}
			num++;
		}
		throw new InvalidOperationException("The osu! API is not set up.");
	}

	// Token: 0x0600201C RID: 8220 RVA: 0x0001A16E File Offset: 0x0001836E
	private static bool smethod_7(char char_0)
	{
		return (char_0 >= 'A' && char_0 <= 'Z') || (char_0 >= '0' && char_0 <= '9');
	}

	// Token: 0x0600201D RID: 8221 RVA: 0x000ABD30 File Offset: 0x000A9F30
	private static void smethod_8()
	{
		object obj = GClass518.object_0;
		int num;
		lock (obj)
		{
			DateTime utcNow = DateTime.UtcNow;
			DateTime d = (GClass518.dateTime_1.AddMilliseconds(1000.0) > utcNow) ? GClass518.dateTime_1.AddMilliseconds(1000.0) : utcNow;
			num = (int)(d - utcNow).TotalMilliseconds;
			GClass518.dateTime_1 = d;
		}
		if (num > 0)
		{
			Thread.Sleep(num);
		}
	}

	// Token: 0x0600201E RID: 8222 RVA: 0x000ABDC4 File Offset: 0x000A9FC4
	public static byte[] smethod_9(long long_0)
	{
		if (long_0 <= 0L)
		{
			throw new ArgumentException("userId");
		}
		HttpWebRequest httpWebRequest = GClass518.Create(string.Format(CultureInfo.InvariantCulture, "https://a.ppy.sh/{0}", long_0), "GET");
		httpWebRequest.Accept = "image/*";
		try
		{
			using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
			{
				if (httpWebResponse.StatusCode == HttpStatusCode.OK && httpWebResponse.ContentType != null && httpWebResponse.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
				{
					using (Stream responseStream = httpWebResponse.GetResponseStream())
					{
						using (MemoryStream memoryStream = new MemoryStream())
						{
							byte[] array = new byte[8192];
							int count;
							while ((count = responseStream.Read(array, 0, array.Length)) > 0)
							{
								memoryStream.Write(array, 0, count);
								if (memoryStream.Length > 4194304L)
								{
									throw new InvalidOperationException("The avatar is too large.");
								}
							}
							return memoryStream.ToArray();
						}
					}
				}
				throw new InvalidOperationException("The avatar could not be read.");
			}
		}
		catch (WebException)
		{
			throw new InvalidOperationException("The avatar could not be downloaded.");
		}
		byte[] result;
		return result;
	}

	// Token: 0x0600201F RID: 8223 RVA: 0x000ABF1C File Offset: 0x000AA11C
	private static HttpWebRequest Create(string string_9, string string_10)
	{
		if (GClass516.FullyOffline)
		{
			GClass516.smethod_8("network access while the game is set to fully offline");
		}
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.CreateDefault(new Uri(string_9));
		httpWebRequest.Method = string_10;
		httpWebRequest.AllowAutoRedirect = false;
		httpWebRequest.UserAgent = GClass517.string_0;
		httpWebRequest.Accept = "application/json";
		httpWebRequest.Timeout = 15000;
		httpWebRequest.ReadWriteTimeout = 15000;
		httpWebRequest.AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate);
		return httpWebRequest;
	}

	// Token: 0x06002020 RID: 8224 RVA: 0x000ABF8C File Offset: 0x000AA18C
	private static string smethod_10(HttpWebRequest httpWebRequest_0)
	{
		using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest_0.GetResponse())
		{
			if (httpWebResponse.StatusCode >= HttpStatusCode.OK && httpWebResponse.StatusCode < HttpStatusCode.MultipleChoices)
			{
				using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8))
				{
					return streamReader.ReadToEnd();
				}
			}
			throw new WebException("Unexpected status.", null, WebExceptionStatus.ProtocolError, httpWebResponse);
		}
		string result;
		return result;
	}

	// Token: 0x040010C3 RID: 4291
	private const string string_0 = "https://osu.ppy.sh/oauth/token";

	// Token: 0x040010C4 RID: 4292
	private const string string_1 = "https://osu.ppy.sh/api/v2/beatmaps/{0}/scores";

	// Token: 0x040010C5 RID: 4293
	private const string string_2 = "https://osu.ppy.sh/api/v2/users/@{0}/{1}";

	// Token: 0x040010C6 RID: 4294
	private const string string_3 = "https://osu.ppy.sh/api/v2/users/{0}/scores/best?mode={3}&legacy_only=1&limit={1}&offset={2}";

	// Token: 0x040010C7 RID: 4295
	private const string string_4 = "https://a.ppy.sh/{0}";

	// Token: 0x040010C8 RID: 4296
	private const string string_5 = "https://osu.ppy.sh/api/v2/rankings/{2}/performance?country={0}&cursor%5Bpage%5D={1}";

	// Token: 0x040010C9 RID: 4297
	private const int int_0 = 4194304;

	// Token: 0x040010CA RID: 4298
	private const int int_1 = 15000;

	// Token: 0x040010CB RID: 4299
	private static readonly object object_0 = new object();

	// Token: 0x040010CC RID: 4300
	private static string string_6 = "";

	// Token: 0x040010CD RID: 4301
	private static string string_7 = "";

	// Token: 0x040010CE RID: 4302
	private static string string_8;

	// Token: 0x040010CF RID: 4303
	private static DateTime dateTime_0;

	// Token: 0x040010D0 RID: 4304
	private static DateTime dateTime_1;
}
