using System;
using System.Collections.Generic;
using System.Net;

// Token: 0x020003FB RID: 1019
public static class GClass517
{
	// Token: 0x0600200F RID: 8207 RVA: 0x000AB29C File Offset: 0x000A949C
	public static void smethod_0(string string_1)
	{
		if (!string.IsNullOrEmpty(string_1) && !GClass516.smethod_9(string_1))
		{
			if (GClass516.FullyOffline)
			{
				return;
			}
			object obj = GClass517.object_0;
			lock (obj)
			{
				GClass517.hashSet_0.Add(string_1.Trim().TrimEnd(new char[]
				{
					'.'
				}));
				return;
			}
		}
		throw new ArgumentException("Host cannot be allowed: " + string_1);
	}

	// Token: 0x06002010 RID: 8208 RVA: 0x000AB320 File Offset: 0x000A9520
	public static bool smethod_1(string string_1)
	{
		if (GClass516.FullyOffline)
		{
			return false;
		}
		Uri uri;
		if (!Uri.TryCreate(string_1, UriKind.Absolute, out uri) || uri.Scheme != Uri.UriSchemeHttps)
		{
			return false;
		}
		if (GClass516.smethod_9(uri.Host))
		{
			return false;
		}
		object obj = GClass517.object_0;
		bool result;
		lock (obj)
		{
			result = GClass517.hashSet_0.Contains(uri.Host.TrimEnd(new char[]
			{
				'.'
			}));
		}
		return result;
	}

	// Token: 0x06002011 RID: 8209 RVA: 0x000AB3B4 File Offset: 0x000A95B4
	public static HttpWebResponse Get(string string_1, int int_1, Action<HttpWebRequest> action_0)
	{
		int num = 0;
		for (;;)
		{
			if (!GClass517.smethod_1(string_1))
			{
				GClass516.smethod_10(string_1);
				GClass516.smethod_8("network access to a host that is not a registered beatmap mirror");
			}
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.CreateDefault(new Uri(string_1));
			httpWebRequest.Method = "GET";
			httpWebRequest.AllowAutoRedirect = false;
			httpWebRequest.UserAgent = GClass517.string_0;
			httpWebRequest.Timeout = int_1;
			httpWebRequest.ReadWriteTimeout = int_1;
			httpWebRequest.AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate);
			if (action_0 != null)
			{
				action_0(httpWebRequest);
			}
			HttpWebResponse httpWebResponse;
			try
			{
				httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				goto IL_F4;
			}
			catch (WebException ex)
			{
				httpWebResponse = (ex.Response as HttpWebResponse);
				if (httpWebResponse == null || httpWebResponse.StatusCode < HttpStatusCode.MultipleChoices || httpWebResponse.StatusCode >= HttpStatusCode.BadRequest)
				{
					throw;
				}
				goto IL_F4;
			}
			IL_98:
			int statusCode;
			if (statusCode >= 400)
			{
				return httpWebResponse;
			}
			string text = httpWebResponse.Headers[HttpResponseHeader.Location];
			httpWebResponse.Close();
			if (!string.IsNullOrEmpty(text) && num < 3)
			{
				string_1 = new Uri(new Uri(string_1), text).AbsoluteUri;
				num++;
				continue;
			}
			break;
			IL_F4:
			statusCode = (int)httpWebResponse.StatusCode;
			if (statusCode >= 300)
			{
				goto IL_98;
			}
			return httpWebResponse;
		}
		throw new WebException("Beatmap mirror redirect could not be followed.", WebExceptionStatus.ProtocolError);
	}

	// Token: 0x040010BF RID: 4287
	private const int int_0 = 3;

	// Token: 0x040010C0 RID: 4288
	private static readonly object object_0 = new object();

	// Token: 0x040010C1 RID: 4289
	private static readonly HashSet<string> hashSet_0 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	// Token: 0x040010C2 RID: 4290
	public static string string_0 = "nekiosu/1.0 (offline osu! client; beatmap mirror browser)";
}
