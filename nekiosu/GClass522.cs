using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

// Token: 0x02000400 RID: 1024
public static class GClass522
{
	// Token: 0x0600202F RID: 8239 RVA: 0x0001A1E4 File Offset: 0x000183E4
	public static string smethod_0(string string_2, string string_3, string string_4, string string_5)
	{
		return GClass522.smethod_1(string_2, string_3, string_4, string_5, null, null);
	}

	// Token: 0x06002030 RID: 8240 RVA: 0x000AC8F8 File Offset: 0x000AAAF8
	public static string smethod_1(string string_2, string string_3, string string_4, string string_5, string string_6, byte[] byte_0)
	{
		if (GClass516.FullyOffline)
		{
			GClass516.smethod_8("network access while the game is set to fully offline");
		}
		if (string.IsNullOrEmpty(string_2))
		{
			throw new ArgumentException("token");
		}
		if (string_3 != "GET" && string_3 != "POST" && string_3 != "PUT" && string_3 != "PATCH" && string_3 != "DELETE")
		{
			throw new ArgumentException("method");
		}
		if (!string.IsNullOrEmpty(string_4) && string_4.IndexOf("://", StringComparison.Ordinal) < 0 && !string_4.StartsWith("/", StringComparison.Ordinal) && string_4.IndexOf("..", StringComparison.Ordinal) < 0)
		{
			int num = 0;
			string result;
			for (;;)
			{
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.CreateDefault(new Uri("https://discord.com/api/v10/" + string_4));
				GClass516.smethod_10(httpWebRequest.RequestUri.Host);
				httpWebRequest.Method = string_3;
				httpWebRequest.AllowAutoRedirect = false;
				httpWebRequest.UserAgent = "DiscordBot (https://nekiosu.nekiak.com, 1.0)";
				httpWebRequest.Accept = "application/json";
				httpWebRequest.Timeout = 15000;
				httpWebRequest.ReadWriteTimeout = 15000;
				httpWebRequest.Headers[HttpRequestHeader.Authorization] = "Bot " + string_2;
				try
				{
					if (byte_0 != null)
					{
						string text = "nekiosu" + Guid.NewGuid().ToString("N");
						string text2 = Regex.Replace(string_6 ?? "file", "[^A-Za-z0-9._-]", "_");
						using (MemoryStream memoryStream = new MemoryStream())
						{
							byte[] bytes = Encoding.UTF8.GetBytes(string.Concat(new string[]
							{
								"--",
								text,
								"\r\nContent-Disposition: form-data; name=\"payload_json\"\r\nContent-Type: application/json\r\n\r\n",
								string_5 ?? "{}",
								"\r\n--",
								text,
								"\r\nContent-Disposition: form-data; name=\"files[0]\"; filename=\"",
								text2,
								"\"\r\nContent-Type: application/octet-stream\r\n\r\n"
							}));
							byte[] bytes2 = Encoding.UTF8.GetBytes("\r\n--" + text + "--\r\n");
							memoryStream.Write(bytes, 0, bytes.Length);
							memoryStream.Write(byte_0, 0, byte_0.Length);
							memoryStream.Write(bytes2, 0, bytes2.Length);
							byte[] array = memoryStream.ToArray();
							httpWebRequest.ContentType = "multipart/form-data; boundary=" + text;
							httpWebRequest.ContentLength = (long)array.Length;
							using (Stream requestStream = httpWebRequest.GetRequestStream())
							{
								requestStream.Write(array, 0, array.Length);
							}
							goto IL_267;
						}
					}
					if (string_5 != null)
					{
						byte[] bytes3 = Encoding.UTF8.GetBytes(string_5);
						httpWebRequest.ContentType = "application/json";
						httpWebRequest.ContentLength = (long)bytes3.Length;
						using (Stream requestStream2 = httpWebRequest.GetRequestStream())
						{
							requestStream2.Write(bytes3, 0, bytes3.Length);
							goto IL_267;
						}
					}
					if (string_3 != "GET" && string_3 != "DELETE")
					{
						httpWebRequest.ContentLength = 0L;
					}
					IL_267:
					using (HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse())
					{
						using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8))
						{
							result = streamReader.ReadToEnd();
							break;
						}
					}
				}
				catch (WebException ex)
				{
					HttpWebResponse httpWebResponse2 = ex.Response as HttpWebResponse;
					if (httpWebResponse2 == null)
					{
						throw new GClass522.GException16(0, null, "Discord could not be reached.");
					}
					int statusCode = (int)httpWebResponse2.StatusCode;
					string input;
					using (StreamReader streamReader2 = new StreamReader(httpWebResponse2.GetResponseStream(), Encoding.UTF8))
					{
						input = streamReader2.ReadToEnd();
					}
					httpWebResponse2.Close();
					if (statusCode != 429 || num >= 2)
					{
						throw new GClass522.GException16(statusCode, input, (statusCode == 401) ? "The bot token was not accepted." : ("Discord answered with an error (" + statusCode.ToString() + ")."));
					}
					Match match = Regex.Match(input, "\"retry_after\"\\s*:\\s*([0-9.]+)");
					double num2 = match.Success ? double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) : 1.0;
					Thread.Sleep((int)Math.Min(30000.0, Math.Max(100.0, num2 * 1000.0)));
				}
				num++;
			}
			return result;
		}
		throw new ArgumentException("path");
	}

	// Token: 0x06002031 RID: 8241 RVA: 0x0001A1F1 File Offset: 0x000183F1
	public static string smethod_2(int int_1)
	{
		return "https://osu.ppy.sh/b/" + int_1.ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x06002032 RID: 8242 RVA: 0x0001A209 File Offset: 0x00018409
	public static string smethod_3(int int_1)
	{
		return "https://assets.ppy.sh/beatmaps/" + int_1.ToString(CultureInfo.InvariantCulture) + "/covers/list.jpg";
	}

	// Token: 0x06002033 RID: 8243 RVA: 0x0001A226 File Offset: 0x00018426
	public static string smethod_4(int int_1)
	{
		return "https://assets.ppy.sh/beatmaps/" + int_1.ToString(CultureInfo.InvariantCulture) + "/covers/cover.jpg";
	}

	// Token: 0x06002034 RID: 8244 RVA: 0x0001A243 File Offset: 0x00018443
	public static string smethod_5(long long_0)
	{
		return "https://osu.ppy.sh/users/" + long_0.ToString(CultureInfo.InvariantCulture) + "/osu";
	}

	// Token: 0x040010E0 RID: 4320
	private const string string_0 = "https://discord.com/api/v10/";

	// Token: 0x040010E1 RID: 4321
	private const int int_0 = 15000;

	// Token: 0x040010E2 RID: 4322
	private const string string_1 = "DiscordBot (https://nekiosu.nekiak.com, 1.0)";

	// Token: 0x02000401 RID: 1025
	public sealed class GException16 : Exception
	{
		// Token: 0x06002035 RID: 8245 RVA: 0x0001A260 File Offset: 0x00018460
		public GException16(int int_1, string string_1, string string_2) : base(string_2)
		{
			this.int_0 = int_1;
			this.string_0 = string_1;
		}

		// Token: 0x040010E3 RID: 4323
		public readonly int int_0;

		// Token: 0x040010E4 RID: 4324
		public readonly string string_0;
	}

	// Token: 0x02000402 RID: 1026
	public sealed class GClass523
	{
		// Token: 0x06002036 RID: 8246 RVA: 0x0001A277 File Offset: 0x00018477
		public GClass523(string string_3, Action<string, string> action_2, Action<string, bool> action_3)
		{
			this.string_0 = string_3;
			this.action_0 = action_2;
			this.action_1 = action_3;
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x000ACDF8 File Offset: 0x000AAFF8
		public void Start()
		{
			if (GClass516.FullyOffline)
			{
				GClass516.smethod_8("network access while the game is set to fully offline");
			}
			this.thread_0 = new Thread(new ThreadStart(this.method_1))
			{
				IsBackground = true,
				Name = "Discord gateway"
			};
			this.thread_0.Start();
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x000ACE4C File Offset: 0x000AB04C
		public void method_0()
		{
			this.bool_0 = true;
			try
			{
				GClass522.GClass523.Class8 @class = this.class8_0;
				if (@class != null && @class.IsOpen)
				{
					@class.Close();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x000ACE90 File Offset: 0x000AB090
		private void method_1()
		{
			int num = 1000;
			while (!this.bool_0)
			{
				int num2 = 0;
				try
				{
					num2 = this.method_2();
					num = 1000;
					goto IL_F7;
				}
				catch (Exception ex)
				{
					if (this.bool_0)
					{
						break;
					}
					this.action_1(string.Concat(new string[]
					{
						"Discord connection lost (",
						ex.GetType().Name,
						": ",
						GClass522.GClass523.smethod_0(ex),
						"); connecting again."
					}), false);
					goto IL_F7;
				}
				IL_7F:
				if (num2 != 4004 && num2 != 4010 && num2 != 4011 && num2 != 4012 && num2 != 4013)
				{
					if (num2 != 4014)
					{
						if (num2 == 4007 || num2 == 4009)
						{
							this.string_1 = null;
							this.string_2 = null;
							this.long_0 = -1L;
						}
						Thread.Sleep(num);
						num = Math.Min(60000, num * 2);
						continue;
					}
				}
				this.action_1((num2 == 4004) ? "The bot token was not accepted." : ("Discord closed the connection (" + num2.ToString() + ")."), true);
				return;
				IL_F7:
				if (!this.bool_0)
				{
					goto IL_7F;
				}
				break;
			}
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x000ACFE8 File Offset: 0x000AB1E8
		private int method_2()
		{
			Uri uri = new Uri((this.string_2 ?? "wss://gateway.discord.gg").TrimEnd(new char[]
			{
				'/'
			}) + "/?v=10&encoding=json");
			if (!(uri.Scheme != "wss") && (uri.Host == "gateway.discord.gg" || uri.Host.EndsWith(".discord.gg", StringComparison.OrdinalIgnoreCase)))
			{
				GClass516.smethod_10(uri.Host);
				using (GClass522.GClass523.Class8 client = this.method_3(uri))
				{
					this.class8_0 = client;
					Timer timer = null;
					try
					{
						TimerCallback <>9__0;
						while (!this.bool_0 && client.IsOpen)
						{
							string text = client.Receive();
							if (text == null)
							{
								break;
							}
							int num = GClass522.GClass523.smethod_4(text, "op");
							if (num != 0)
							{
								if (num != 1)
								{
									switch (num)
									{
									case 7:
										return 0;
									case 9:
										if (!(GClass522.GClass523.smethod_3(text, "d") == "true"))
										{
											this.string_1 = null;
											this.string_2 = null;
											this.long_0 = -1L;
										}
										Thread.Sleep(1000 + new Random().Next(4000));
										return 0;
									case 10:
									{
										int num2 = GClass522.GClass523.smethod_4(GClass522.GClass523.smethod_6(text, "d"), "heartbeat_interval");
										this.bool_2 = true;
										TimerCallback callback;
										if ((callback = <>9__0) == null)
										{
											callback = (<>9__0 = delegate(object object_0)
											{
												this.method_4(client);
											});
										}
										timer = new Timer(callback, null, (int)((double)num2 * new Random().NextDouble()), num2);
										if (this.string_1 != null && this.long_0 >= 0L)
										{
											this.method_6(client, string.Concat(new string[]
											{
												"{\"op\":6,\"d\":{\"token\":",
												GClass522.GClass523.smethod_2(this.string_0),
												",\"session_id\":",
												GClass522.GClass523.smethod_2(this.string_1),
												",\"seq\":",
												this.long_0.ToString(),
												"}}"
											}));
										}
										else
										{
											this.method_6(client, "{\"op\":2,\"d\":{\"token\":" + GClass522.GClass523.smethod_2(this.string_0) + ",\"intents\":0,\"properties\":{\"os\":\"windows\",\"browser\":\"nekiosu\",\"device\":\"nekiosu\"}}}");
										}
										break;
									}
									case 11:
										this.bool_2 = true;
										break;
									}
								}
								else
								{
									this.method_5(client);
								}
							}
							else
							{
								long num3;
								if (long.TryParse(GClass522.GClass523.smethod_3(text, "s"), out num3))
								{
									this.long_0 = num3;
								}
								string text2 = GClass522.GClass523.smethod_5(text, "t");
								string text3 = GClass522.GClass523.smethod_6(text, "d");
								if (text2 == "READY")
								{
									this.string_1 = GClass522.GClass523.smethod_5(text3, "session_id");
									this.string_2 = GClass522.GClass523.smethod_5(text3, "resume_gateway_url");
								}
								this.action_0(text2, text3);
							}
						}
						return client.CloseCode;
					}
					finally
					{
						if (timer != null)
						{
							timer.Dispose();
						}
						this.class8_0 = null;
					}
				}
			}
			this.string_2 = null;
			throw new InvalidOperationException("unexpected gateway address");
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x000AD378 File Offset: 0x000AB578
		private GClass522.GClass523.Class8 method_3(Uri uri_0)
		{
			if (!GClass522.GClass523.bool_1)
			{
				GClass522.GClass523.Class8 @class = null;
				try
				{
					@class = new GClass522.GClass523.Class9();
					@class.Connect(uri_0);
					return @class;
				}
				catch (Exception ex) when (GClass522.GClass523.smethod_1(ex))
				{
					if (@class != null)
					{
						@class.Dispose();
					}
					GClass522.GClass523.bool_1 = true;
					this.action_1("Windows' WebSocket is not available (" + ex.GetType().Name + "); using nekiosu's own.", false);
				}
				catch (Exception)
				{
					if (@class != null)
					{
						@class.Dispose();
					}
					throw;
				}
			}
			GClass522.GClass523.Class8 class2 = new GClass522.GClass523.Class10();
			GClass522.GClass523.Class8 result;
			try
			{
				class2.Connect(uri_0);
				result = class2;
			}
			catch (Exception)
			{
				class2.Dispose();
				throw;
			}
			return result;
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x000AD444 File Offset: 0x000AB644
		private static string smethod_0(Exception exception_0)
		{
			Exception ex = exception_0;
			for (;;)
			{
				AggregateException ex2 = ex as AggregateException;
				Exception ex3 = (ex2 == null || ex2.InnerExceptions.Count <= 0) ? ex.InnerException : ex2.InnerExceptions[0];
				if (ex3 == null)
				{
					break;
				}
				ex = ex3;
			}
			if (ex != exception_0)
			{
				return ex.GetType().Name + ": " + ex.Message;
			}
			return exception_0.Message;
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x000AD4B4 File Offset: 0x000AB6B4
		private static bool smethod_1(Exception exception_0)
		{
			for (Exception ex = exception_0; ex != null; ex = ex.InnerException)
			{
				if (ex is PlatformNotSupportedException || ex is EntryPointNotFoundException || ex is DllNotFoundException)
				{
					return true;
				}
				if (ex is TypeInitializationException)
				{
					return true;
				}
				AggregateException ex2 = ex as AggregateException;
				if (ex2 != null)
				{
					using (IEnumerator<Exception> enumerator = ex2.InnerExceptions.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (GClass522.GClass523.smethod_1(enumerator.Current))
							{
								return true;
							}
						}
					}
					return false;
				}
			}
			return false;
		}

		// Token: 0x0600203E RID: 8254 RVA: 0x000AD548 File Offset: 0x000AB748
		private void method_4(GClass522.GClass523.Class8 class8_1)
		{
			try
			{
				if (!this.bool_2)
				{
					class8_1.Abort();
				}
				else
				{
					this.bool_2 = false;
					this.method_5(class8_1);
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x0001A2B7 File Offset: 0x000184B7
		private void method_5(GClass522.GClass523.Class8 class8_1)
		{
			this.method_6(class8_1, "{\"op\":1,\"d\":" + ((this.long_0 >= 0L) ? this.long_0.ToString(CultureInfo.InvariantCulture) : "null") + "}");
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x000AD58C File Offset: 0x000AB78C
		private void method_6(GClass522.GClass523.Class8 class8_1, string string_3)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(string_3);
			object obj = this.object_0;
			lock (obj)
			{
				class8_1.SendText(bytes);
			}
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x000AD5DC File Offset: 0x000AB7DC
		private static string smethod_2(string string_3)
		{
			StringBuilder stringBuilder = new StringBuilder("\"");
			int i = 0;
			while (i < string_3.Length)
			{
				char c = string_3[i];
				if (c == '"')
				{
					goto IL_56;
				}
				if (c == '\\')
				{
					goto IL_56;
				}
				if (c < ' ')
				{
					StringBuilder stringBuilder2 = stringBuilder.Append("\\u");
					int num = (int)c;
					stringBuilder2.Append(num.ToString("x4"));
				}
				else
				{
					stringBuilder.Append(c);
				}
				IL_65:
				i++;
				continue;
				IL_56:
				stringBuilder.Append('\\').Append(c);
				goto IL_65;
			}
			return stringBuilder.Append('"').ToString();
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x0001A2F7 File Offset: 0x000184F7
		private static string smethod_3(string string_3, string string_4)
		{
			if (string_3 != null)
			{
				return GClass522.GClass523.smethod_6(string_3, string_4);
			}
			return null;
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x000AD668 File Offset: 0x000AB868
		private static int smethod_4(string string_3, string string_4)
		{
			int result;
			if (!int.TryParse(GClass522.GClass523.smethod_3(string_3, string_4), out result))
			{
				return -1;
			}
			return result;
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x000AD688 File Offset: 0x000AB888
		private static string smethod_5(string string_3, string string_4)
		{
			string text = GClass522.GClass523.smethod_3(string_3, string_4);
			if (text != null && text.Length >= 2)
			{
				if (text[0] == '"')
				{
					return Regex.Unescape(text.Substring(1, text.Length - 2));
				}
			}
			return null;
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x000AD6CC File Offset: 0x000AB8CC
		private static string smethod_6(string string_3, string string_4)
		{
			int num = 0;
			bool flag = false;
			for (int i = 0; i < string_3.Length; i++)
			{
				char c = string_3[i];
				if (flag)
				{
					if (c == '\\')
					{
						i++;
					}
					else if (c == '"')
					{
						flag = false;
					}
				}
				else if (c == '"')
				{
					if (num == 1 && string.CompareOrdinal(string_3, i, "\"" + string_4 + "\"", 0, string_4.Length + 2) == 0)
					{
						int num2 = string_3.IndexOf(':', i + string_4.Length + 2) + 1;
						while (num2 < string_3.Length && char.IsWhiteSpace(string_3[num2]))
						{
							num2++;
						}
						return GClass522.GClass523.smethod_7(string_3, num2);
					}
					flag = true;
				}
				else
				{
					if (c != '{')
					{
						if (c != '[')
						{
							if (c == '}' || c == ']')
							{
								num--;
								goto IL_76;
							}
							goto IL_76;
						}
					}
					num++;
				}
				IL_76:;
			}
			return null;
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x000AD7A0 File Offset: 0x000AB9A0
		private static string smethod_7(string string_3, int int_1)
		{
			if (int_1 >= string_3.Length)
			{
				return null;
			}
			char c = string_3[int_1];
			if (c == '{' || c == '[')
			{
				int num = 0;
				bool flag = false;
				for (int i = int_1; i < string_3.Length; i++)
				{
					char c2 = string_3[i];
					if (flag)
					{
						if (c2 == '\\')
						{
							i++;
						}
						else if (c2 == '"')
						{
							flag = false;
						}
					}
					else if (c2 == '"')
					{
						flag = true;
					}
					else
					{
						if (c2 != '{')
						{
							if (c2 != '[')
							{
								if (c2 != '}' && c2 != ']')
								{
									goto IL_105;
								}
								num--;
								if (num == 0)
								{
									return string_3.Substring(int_1, i - int_1 + 1);
								}
								goto IL_105;
							}
						}
						num++;
					}
					IL_105:;
				}
				return null;
			}
			int j = int_1;
			if (c == '"')
			{
				for (j = int_1 + 1; j < string_3.Length; j++)
				{
					if (string_3[j] == '\\')
					{
						j++;
					}
					else if (string_3[j] == '"')
					{
						break;
					}
				}
				return string_3.Substring(int_1, j - int_1 + 1);
			}
			while (j < string_3.Length && string_3[j] != ',' && string_3[j] != '}')
			{
				if (string_3[j] == ']')
				{
					break;
				}
				j++;
			}
			return string_3.Substring(int_1, j - int_1).Trim();
		}

		// Token: 0x040010E5 RID: 4325
		private readonly string string_0;

		// Token: 0x040010E6 RID: 4326
		private readonly Action<string, string> action_0;

		// Token: 0x040010E7 RID: 4327
		private readonly Action<string, bool> action_1;

		// Token: 0x040010E8 RID: 4328
		private readonly object object_0 = new object();

		// Token: 0x040010E9 RID: 4329
		private volatile bool bool_0;

		// Token: 0x040010EA RID: 4330
		private Thread thread_0;

		// Token: 0x040010EB RID: 4331
		private GClass522.GClass523.Class8 class8_0;

		// Token: 0x040010EC RID: 4332
		private static volatile bool bool_1;

		// Token: 0x040010ED RID: 4333
		private string string_1;

		// Token: 0x040010EE RID: 4334
		private string string_2;

		// Token: 0x040010EF RID: 4335
		private long long_0 = -1L;

		// Token: 0x040010F0 RID: 4336
		private volatile bool bool_2 = true;

		// Token: 0x040010F1 RID: 4337
		private const int int_0 = 8388608;

		// Token: 0x02000403 RID: 1027
		private abstract class Class8 : IDisposable
		{
			// Token: 0x17000229 RID: 553
			// (get) Token: 0x06002047 RID: 8263
			public abstract bool IsOpen { get; }

			// Token: 0x1700022A RID: 554
			// (get) Token: 0x06002048 RID: 8264
			public abstract int CloseCode { get; }

			// Token: 0x06002049 RID: 8265
			public abstract void Connect(Uri uri_0);

			// Token: 0x0600204A RID: 8266
			public abstract void SendText(byte[] byte_0);

			// Token: 0x0600204B RID: 8267
			public abstract string Receive();

			// Token: 0x0600204C RID: 8268
			public abstract void Close();

			// Token: 0x0600204D RID: 8269
			public abstract void Abort();

			// Token: 0x0600204E RID: 8270
			public abstract void Dispose();
		}

		// Token: 0x02000404 RID: 1028
		private sealed class Class9 : GClass522.GClass523.Class8
		{
			// Token: 0x1700022B RID: 555
			// (get) Token: 0x06002050 RID: 8272 RVA: 0x0001A305 File Offset: 0x00018505
			public override bool IsOpen
			{
				get
				{
					return this.clientWebSocket_0.State == WebSocketState.Open;
				}
			}

			// Token: 0x1700022C RID: 556
			// (get) Token: 0x06002051 RID: 8273 RVA: 0x000AD8D4 File Offset: 0x000ABAD4
			public override int CloseCode
			{
				get
				{
					WebSocketCloseStatus? closeStatus = this.clientWebSocket_0.CloseStatus;
					if (closeStatus == null)
					{
						return 0;
					}
					return (int)closeStatus.Value;
				}
			}

			// Token: 0x06002052 RID: 8274 RVA: 0x0001A315 File Offset: 0x00018515
			public override void Connect(Uri uri_0)
			{
				this.clientWebSocket_0.ConnectAsync(uri_0, CancellationToken.None).Wait(15000);
				if (!this.IsOpen)
				{
					throw new IOException("the gateway did not answer");
				}
			}

			// Token: 0x06002053 RID: 8275 RVA: 0x0001A346 File Offset: 0x00018546
			public override void SendText(byte[] byte_0)
			{
				this.clientWebSocket_0.SendAsync(new ArraySegment<byte>(byte_0), WebSocketMessageType.Text, true, CancellationToken.None).Wait(15000);
			}

			// Token: 0x06002054 RID: 8276 RVA: 0x000AD900 File Offset: 0x000ABB00
			public override string Receive()
			{
				byte[] array = new byte[16384];
				using (MemoryStream memoryStream = new MemoryStream())
				{
					for (;;)
					{
						WebSocketReceiveResult result = this.clientWebSocket_0.ReceiveAsync(new ArraySegment<byte>(array), CancellationToken.None).Result;
						if (result.MessageType == WebSocketMessageType.Close)
						{
							break;
						}
						memoryStream.Write(array, 0, result.Count);
						if (memoryStream.Length > 8388608L)
						{
							goto IL_65;
						}
						if (result.EndOfMessage)
						{
							goto Block_4;
						}
					}
					return null;
					Block_4:
					return Encoding.UTF8.GetString(memoryStream.ToArray());
					IL_65:
					throw new IOException("gateway message too large");
				}
				string result2;
				return result2;
			}

			// Token: 0x06002055 RID: 8277 RVA: 0x0001A36B File Offset: 0x0001856B
			public override void Close()
			{
				this.clientWebSocket_0.CloseAsync(WebSocketCloseStatus.NormalClosure, "closing", CancellationToken.None).Wait(2000);
			}

			// Token: 0x06002056 RID: 8278 RVA: 0x0001A392 File Offset: 0x00018592
			public override void Abort()
			{
				this.clientWebSocket_0.Abort();
			}

			// Token: 0x06002057 RID: 8279 RVA: 0x0001A39F File Offset: 0x0001859F
			public override void Dispose()
			{
				this.clientWebSocket_0.Dispose();
			}

			// Token: 0x040010F2 RID: 4338
			private readonly ClientWebSocket clientWebSocket_0 = new ClientWebSocket();
		}

		// Token: 0x02000405 RID: 1029
		private sealed class Class10 : GClass522.GClass523.Class8
		{
			// Token: 0x1700022D RID: 557
			// (get) Token: 0x06002059 RID: 8281 RVA: 0x0001A3BF File Offset: 0x000185BF
			public override bool IsOpen
			{
				get
				{
					return this.bool_0;
				}
			}

			// Token: 0x1700022E RID: 558
			// (get) Token: 0x0600205A RID: 8282 RVA: 0x0001A3C9 File Offset: 0x000185C9
			public override int CloseCode
			{
				get
				{
					return this.int_0;
				}
			}

			// Token: 0x0600205B RID: 8283 RVA: 0x000AD9AC File Offset: 0x000ABBAC
			public override void Connect(Uri uri_0)
			{
				this.tcpClient_0 = new TcpClient();
				IAsyncResult asyncResult = this.tcpClient_0.BeginConnect(uri_0.Host, uri_0.Port, null, null);
				if (!asyncResult.AsyncWaitHandle.WaitOne(15000))
				{
					throw new IOException("the gateway did not answer");
				}
				this.tcpClient_0.EndConnect(asyncResult);
				this.tcpClient_0.SendTimeout = 15000;
				Stream stream = this.tcpClient_0.GetStream();
				bool leaveInnerStreamOpen = false;
				RemoteCertificateValidationCallback userCertificateValidationCallback;
				if ((userCertificateValidationCallback = GClass522.GClass523.Class10.<>O.<0>__AcceptCertificate) == null)
				{
					userCertificateValidationCallback = (GClass522.GClass523.Class10.<>O.<0>__AcceptCertificate = new RemoteCertificateValidationCallback(GClass522.GClass523.Class10.smethod_0));
				}
				this.sslStream_0 = new SslStream(stream, leaveInnerStreamOpen, userCertificateValidationCallback);
				this.sslStream_0.ReadTimeout = 15000;
				this.sslStream_0.AuthenticateAsClient(uri_0.Host, null, SslProtocols.Tls12, true);
				byte[] array = new byte[16];
				this.randomNumberGenerator_0.GetBytes(array);
				string text = Convert.ToBase64String(array);
				byte[] bytes = Encoding.ASCII.GetBytes(string.Concat(new string[]
				{
					"GET ",
					uri_0.PathAndQuery,
					" HTTP/1.1\r\nHost: ",
					uri_0.Host,
					"\r\nUpgrade: websocket\r\nConnection: Upgrade\r\nSec-WebSocket-Key: ",
					text,
					"\r\nSec-WebSocket-Version: 13\r\nUser-Agent: DiscordBot (https://nekiosu.nekiak.com, 1.0)\r\n\r\n"
				}));
				this.sslStream_0.Write(bytes, 0, bytes.Length);
				this.sslStream_0.Flush();
				StringBuilder stringBuilder = new StringBuilder();
				while (!stringBuilder.ToString().EndsWith("\r\n\r\n", StringComparison.Ordinal))
				{
					int num = this.sslStream_0.ReadByte();
					if (num < 0)
					{
						throw new IOException("the gateway closed the connection");
					}
					if (stringBuilder.Length > 16384)
					{
						throw new IOException("gateway answer too large");
					}
					stringBuilder.Append((char)num);
				}
				string[] array2 = stringBuilder.ToString().Split(new string[]
				{
					"\r\n"
				}, StringSplitOptions.RemoveEmptyEntries);
				if (array2.Length == 0 || !array2[0].StartsWith("HTTP/1.1 101", StringComparison.Ordinal))
				{
					throw new IOException("the gateway refused the connection (" + ((array2.Length != 0) ? array2[0] : "") + ")");
				}
				string b;
				using (SHA1 sha = SHA1.Create())
				{
					b = Convert.ToBase64String(sha.ComputeHash(Encoding.ASCII.GetBytes(text + "258EAFA5-E914-47DA-95CA-C5AB0DC85B11")));
				}
				bool flag = false;
				foreach (string text2 in array2)
				{
					int num2 = text2.IndexOf(':');
					if (num2 > 0 && string.Equals(text2.Substring(0, num2).Trim(), "Sec-WebSocket-Accept", StringComparison.OrdinalIgnoreCase) && text2.Substring(num2 + 1).Trim() == b)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					throw new IOException("the gateway's answer was not a WebSocket");
				}
				this.sslStream_0.ReadTimeout = -1;
				this.bool_0 = true;
			}

			// Token: 0x0600205C RID: 8284 RVA: 0x000ADC8C File Offset: 0x000ABE8C
			private static bool smethod_0(object object_1, X509Certificate x509Certificate_0, X509Chain x509Chain_0, SslPolicyErrors sslPolicyErrors_0)
			{
				if (sslPolicyErrors_0 == SslPolicyErrors.None)
				{
					return true;
				}
				if (sslPolicyErrors_0 == SslPolicyErrors.RemoteCertificateChainErrors && x509Chain_0 != null)
				{
					foreach (X509ChainStatus x509ChainStatus in x509Chain_0.ChainStatus)
					{
						if (x509ChainStatus.Status != X509ChainStatusFlags.RevocationStatusUnknown && x509ChainStatus.Status != X509ChainStatusFlags.OfflineRevocation)
						{
							return false;
						}
					}
					return true;
				}
				return false;
			}

			// Token: 0x0600205D RID: 8285 RVA: 0x0001A3D1 File Offset: 0x000185D1
			public override void SendText(byte[] byte_0)
			{
				this.method_1(1, byte_0);
			}

			// Token: 0x0600205E RID: 8286 RVA: 0x000ADCE4 File Offset: 0x000ABEE4
			public override string Receive()
			{
				using (MemoryStream memoryStream = new MemoryStream())
				{
					bool flag = false;
					byte[] array4;
					for (;;)
					{
						byte[] array = this.method_0(2);
						bool flag2 = (array[0] & 128) > 0;
						int num = (int)(array[0] & 15);
						if ((array[1] & 128) != 0)
						{
							goto IL_13E;
						}
						long num2 = (long)(array[1] & 127);
						if (num2 == 126L)
						{
							byte[] array2 = this.method_0(2);
							num2 = (long)((int)array2[0] << 8 | (int)array2[1]);
						}
						else if (num2 == 127L)
						{
							byte[] array3 = this.method_0(8);
							num2 = 0L;
							for (int i = 0; i < 8; i++)
							{
								num2 = (num2 << 8 | (long)((ulong)array3[i]));
							}
						}
						if (num2 < 0L || num2 > 8388608L)
						{
							goto IL_1E0;
						}
						array4 = this.method_0((int)num2);
						switch (num)
						{
						case 0:
							if (!flag)
							{
								goto Block_9;
							}
							goto IL_109;
						case 1:
						case 2:
							if (!flag)
							{
								flag = true;
								goto IL_109;
							}
							goto IL_154;
						case 8:
							goto IL_18C;
						case 9:
							this.method_1(10, array4);
							continue;
						case 10:
							continue;
						}
						break;
						IL_109:
						memoryStream.Write(array4, 0, array4.Length);
						if (memoryStream.Length > 8388608L)
						{
							goto IL_15F;
						}
						if (flag2)
						{
							goto Block_12;
						}
					}
					goto IL_181;
					Block_9:
					throw new IOException("unexpected gateway frame");
					Block_12:
					return Encoding.UTF8.GetString(memoryStream.ToArray());
					IL_13E:
					throw new IOException("masked frame from the gateway");
					IL_154:
					throw new IOException("unexpected gateway frame");
					IL_15F:
					throw new IOException("gateway message too large");
					IL_181:
					throw new IOException("unexpected gateway frame");
					IL_18C:
					this.int_0 = ((array4.Length >= 2) ? ((int)array4[0] << 8 | (int)array4[1]) : 0);
					if (this.bool_0)
					{
						try
						{
							int int_ = 8;
							byte[] byte_;
							if (array4.Length < 2)
							{
								byte_ = new byte[0];
							}
							else
							{
								byte[] array5 = new byte[2];
								array5[0] = array4[0];
								byte_ = array5;
								array5[1] = array4[1];
							}
							this.method_1(int_, byte_);
							goto IL_1EB;
						}
						catch (Exception)
						{
							goto IL_1EB;
						}
						goto IL_1E0;
					}
					IL_1EB:
					this.bool_0 = false;
					return null;
					IL_1E0:
					throw new IOException("gateway message too large");
				}
				string result;
				return result;
			}

			// Token: 0x0600205F RID: 8287 RVA: 0x000ADF2C File Offset: 0x000AC12C
			private byte[] method_0(int int_1)
			{
				byte[] array = new byte[int_1];
				int num;
				for (int i = 0; i < int_1; i += num)
				{
					num = this.sslStream_0.Read(array, i, int_1 - i);
					if (num <= 0)
					{
						this.bool_0 = false;
						throw new IOException("the gateway closed the connection");
					}
				}
				return array;
			}

			// Token: 0x06002060 RID: 8288 RVA: 0x000ADF78 File Offset: 0x000AC178
			private void method_1(int int_1, byte[] byte_0)
			{
				using (MemoryStream memoryStream = new MemoryStream(byte_0.Length + 14))
				{
					memoryStream.WriteByte((byte)(128 | int_1));
					if (byte_0.Length < 126)
					{
						memoryStream.WriteByte((byte)(128 | byte_0.Length));
					}
					else if (byte_0.Length <= 65535)
					{
						memoryStream.WriteByte(254);
						memoryStream.WriteByte((byte)(byte_0.Length >> 8));
						memoryStream.WriteByte((byte)byte_0.Length);
					}
					else
					{
						memoryStream.WriteByte(byte.MaxValue);
						for (int i = 56; i >= 0; i -= 8)
						{
							memoryStream.WriteByte((byte)((long)byte_0.Length >> i));
						}
					}
					byte[] array = new byte[4];
					this.randomNumberGenerator_0.GetBytes(array);
					memoryStream.Write(array, 0, 4);
					for (int j = 0; j < byte_0.Length; j++)
					{
						memoryStream.WriteByte(byte_0[j] ^ array[j & 3]);
					}
					byte[] array2 = memoryStream.ToArray();
					object obj = this.object_0;
					lock (obj)
					{
						this.sslStream_0.Write(array2, 0, array2.Length);
						this.sslStream_0.Flush();
					}
				}
			}

			// Token: 0x06002061 RID: 8289 RVA: 0x000AE0D0 File Offset: 0x000AC2D0
			public override void Close()
			{
				if (!this.bool_0)
				{
					return;
				}
				try
				{
					this.method_1(8, new byte[]
					{
						3,
						232
					});
				}
				catch (Exception)
				{
				}
				this.Abort();
			}

			// Token: 0x06002062 RID: 8290 RVA: 0x000AE120 File Offset: 0x000AC320
			public override void Abort()
			{
				this.bool_0 = false;
				try
				{
					if (this.sslStream_0 != null)
					{
						this.sslStream_0.Dispose();
					}
				}
				catch (Exception)
				{
				}
				try
				{
					if (this.tcpClient_0 != null)
					{
						this.tcpClient_0.Close();
					}
				}
				catch (Exception)
				{
				}
			}

			// Token: 0x06002063 RID: 8291 RVA: 0x0001A3DB File Offset: 0x000185DB
			public override void Dispose()
			{
				this.Abort();
				this.randomNumberGenerator_0.Dispose();
			}

			// Token: 0x040010F3 RID: 4339
			private const string string_0 = "258EAFA5-E914-47DA-95CA-C5AB0DC85B11";

			// Token: 0x040010F4 RID: 4340
			private readonly object object_0 = new object();

			// Token: 0x040010F5 RID: 4341
			private readonly RandomNumberGenerator randomNumberGenerator_0 = RandomNumberGenerator.Create();

			// Token: 0x040010F6 RID: 4342
			private TcpClient tcpClient_0;

			// Token: 0x040010F7 RID: 4343
			private SslStream sslStream_0;

			// Token: 0x040010F8 RID: 4344
			private volatile bool bool_0;

			// Token: 0x040010F9 RID: 4345
			private int int_0;

			// Token: 0x02000406 RID: 1030
			[CompilerGenerated]
			private static class <>O
			{
				// Token: 0x040010FA RID: 4346
				public static RemoteCertificateValidationCallback <0>__AcceptCertificate;
			}
		}
	}
}
