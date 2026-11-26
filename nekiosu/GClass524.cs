using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;

// Token: 0x02000408 RID: 1032
public static class GClass524
{
	// Token: 0x06002067 RID: 8295 RVA: 0x000AE184 File Offset: 0x000AC384
	public static string smethod_0(double double_0, string string_1)
	{
		string text = (string_1 == "osu") ? "" : ((string_1 == "taiko") ? "/taiko" : ((string_1 == "fruits") ? "/catch" : ((string_1 == "mania") ? "/mania" : null)));
		if (text == null)
		{
			throw new ArgumentException("mode");
		}
		if (GClass516.FullyOffline)
		{
			GClass516.smethod_8("network access while the game is set to fully offline");
		}
		if (!double.IsNaN(double_0) && !double.IsInfinity(double_0) && double_0 > 0.0 && double_0 <= 100000.0)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "https://scores.nekiak.com{0}/rank?pp={1}", text, double_0.ToString("0.##", CultureInfo.InvariantCulture));
			GClass516.smethod_10(text2);
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.CreateDefault(new Uri(text2));
			httpWebRequest.Method = "GET";
			httpWebRequest.AllowAutoRedirect = false;
			httpWebRequest.UserAgent = GClass517.string_0;
			httpWebRequest.Accept = "application/json";
			httpWebRequest.Timeout = 10000;
			httpWebRequest.ReadWriteTimeout = 10000;
			httpWebRequest.AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate);
			using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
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
		}
		throw new ArgumentException("pp");
	}

	// Token: 0x040010FE RID: 4350
	private const string string_0 = "https://scores.nekiak.com{0}/rank?pp={1}";

	// Token: 0x040010FF RID: 4351
	private const int int_0 = 10000;
}
