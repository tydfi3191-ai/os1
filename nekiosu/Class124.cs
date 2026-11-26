using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x020009BC RID: 2492
internal static class Class124
{
	// Token: 0x170002F5 RID: 757
	// (get) Token: 0x060045CE RID: 17870 RVA: 0x00031B05 File Offset: 0x0002FD05
	// (set) Token: 0x060045CF RID: 17871 RVA: 0x00031B0C File Offset: 0x0002FD0C
	internal static string ApplicationId { get; private set; }

	// Token: 0x170002F6 RID: 758
	// (get) Token: 0x060045D0 RID: 17872 RVA: 0x00031B14 File Offset: 0x0002FD14
	// (set) Token: 0x060045D1 RID: 17873 RVA: 0x00031B1B File Offset: 0x0002FD1B
	internal static string ApplicationName { get; private set; }

	// Token: 0x170002F7 RID: 759
	// (get) Token: 0x060045D2 RID: 17874 RVA: 0x00031B23 File Offset: 0x0002FD23
	// (set) Token: 0x060045D3 RID: 17875 RVA: 0x00031B2A File Offset: 0x0002FD2A
	internal static string OwnerId { get; private set; }

	// Token: 0x170002F8 RID: 760
	// (get) Token: 0x060045D4 RID: 17876 RVA: 0x00031B32 File Offset: 0x0002FD32
	internal static string Status
	{
		get
		{
			return Class124.string_2;
		}
	}

	// Token: 0x14000008 RID: 8
	// (add) Token: 0x060045D5 RID: 17877 RVA: 0x001C3728 File Offset: 0x001C1928
	// (remove) Token: 0x060045D6 RID: 17878 RVA: 0x001C375C File Offset: 0x001C195C
	internal static event Action StatusChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = Class124.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref Class124.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = Class124.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref Class124.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170002F9 RID: 761
	// (get) Token: 0x060045D7 RID: 17879 RVA: 0x00031B39 File Offset: 0x0002FD39
	internal static bool HasToken
	{
		get
		{
			return !string.IsNullOrEmpty(Class124.StoredToken);
		}
	}

	// Token: 0x170002FA RID: 762
	// (get) Token: 0x060045D8 RID: 17880 RVA: 0x001C3790 File Offset: 0x001C1990
	private static string StoredToken
	{
		get
		{
			string text = GClass1486.gclass1494_6.GetValue() ?? string.Empty;
			Tuple<string, string> tuple = Class124.tuple_0;
			if (tuple == null || !string.Equals(tuple.Item1, text, StringComparison.Ordinal))
			{
				tuple = Tuple.Create<string, string>(text, GClass1297.smethod_16(text));
				Class124.tuple_0 = tuple;
			}
			return tuple.Item2;
		}
	}

	// Token: 0x060045D9 RID: 17881 RVA: 0x001C37E4 File Offset: 0x001C19E4
	internal static string Emote(string string_3)
	{
		Dictionary<string, string> obj = Class124.dictionary_0;
		string result;
		lock (obj)
		{
			string text;
			result = (Class124.dictionary_0.TryGetValue(string_3, out text) ? text : string.Empty);
		}
		return result;
	}

	// Token: 0x060045DA RID: 17882 RVA: 0x001C3838 File Offset: 0x001C1A38
	internal static void smethod_0()
	{
		bool flag;
		if ((flag = (GClass1486.gclass1491_38.method_0() && Class124.HasToken && !GClass516.FullyOffline)) && Class124.bool_2 && !Class124.bool_1 && Class124.gclass523_0 == null && DateTime.UtcNow >= Class124.dateTime_0)
		{
			Class124.bool_2 = false;
		}
		if (flag && !Class124.bool_2 && !Class124.bool_1)
		{
			Class124.dateTime_0 = DateTime.MaxValue;
			Class124.Start();
		}
		else if (!flag && (Class124.bool_2 || Class124.bool_1))
		{
			Class124.smethod_4();
			Class124.smethod_8(Class124.HasToken ? "Off." : "Not set up.");
		}
		Class129.smethod_1();
		Class141.smethod_2();
		GClass499 gclass499_;
		while (Class124.concurrentQueue_0.TryDequeue(out gclass499_))
		{
			try
			{
				Class124.smethod_9(gclass499_);
			}
			catch (Exception exception_)
			{
				GClass1479.smethod_3(exception_, "answering a Discord command", GEnum206.Runtime);
			}
		}
	}

	// Token: 0x060045DB RID: 17883 RVA: 0x001C3924 File Offset: 0x001C1B24
	internal static void smethod_1(string string_3, Action<bool, string> action_1)
	{
		string_3 = (string_3 ?? string.Empty).Trim();
		Class124.smethod_4();
		if (string_3.Length == 0)
		{
			GClass1486.gclass1494_6.SetValue(string.Empty);
			Class124.smethod_8("Not set up.");
			action_1(false, "The Discord bot is removed.");
			return;
		}
		GClass1479.smethod_1(string_3);
		GClass1187.smethod_3(delegate
		{
			string failure = null;
			try
			{
				GClass499 gclass499_ = GClass499.Parse(GClass522.smethod_0(string_3, "GET", "applications/@me", null));
				failure = Class124.smethod_2(gclass499_);
			}
			catch (Exception ex)
			{
				failure = ((ex is GClass522.GException16) ? ex.Message : "Discord could not be reached.");
			}
			GClass1187.gclass621_0.Schedule(delegate()
			{
				if (failure != null)
				{
					action_1(false, failure);
					return;
				}
				GClass1486.gclass1494_6.SetValue(GClass1297.smethod_15(string_3));
				action_1(true, "Saved. The bot starts in a moment.");
			}, false);
		});
	}

	// Token: 0x060045DC RID: 17884 RVA: 0x00031B48 File Offset: 0x0002FD48
	private static string smethod_2(GClass499 gclass499_0)
	{
		if (!string.IsNullOrEmpty((string)gclass499_0["interactions_endpoint_url"]))
		{
			return "Remove the Interactions Endpoint URL in the app's settings on Discord: commands then come to the game.";
		}
		return null;
	}

	// Token: 0x060045DD RID: 17885 RVA: 0x001C39BC File Offset: 0x001C1BBC
	private static void Start()
	{
		Class124.bool_1 = true;
		Class124.string_1 = Class124.StoredToken;
		GClass1479.smethod_1(Class124.string_1);
		Class124.smethod_8("Connecting...");
		string startToken = Class124.string_1;
		GClass1187.smethod_3(delegate
		{
			bool flag = false;
			try
			{
				string startToken;
				GClass499 gclass = GClass499.Parse(GClass522.smethod_0(startToken, "GET", "applications/@me", null));
				string text = Class124.smethod_2(gclass);
				if (text != null)
				{
					Class124.smethod_3(text, false);
				}
				else
				{
					string text2 = (string)gclass["id"];
					GClass499 gclass2 = gclass["team"] as GClass499;
					string text3 = (gclass2 != null) ? ((string)gclass2["owner_user_id"]) : null;
					if (text3 == null)
					{
						GClass499 gclass3 = gclass["owner"] as GClass499;
						text3 = ((gclass3 != null) ? ((string)gclass3["id"]) : null);
					}
					Semaphore semaphore = new Semaphore(1, 1, "Local\\nekiosu-discord-bot-" + text2);
					if (!semaphore.WaitOne(0))
					{
						semaphore.Dispose();
						Class124.smethod_3("Another nekiosu is running this bot.", false);
					}
					else
					{
						Class124.semaphore_0 = semaphore;
						Class124.ApplicationId = text2;
						Class124.ApplicationName = (string)gclass["name"];
						Class124.OwnerId = text3;
						GClass522.smethod_0(startToken, "PUT", "applications/" + text2 + "/commands", Class125.smethod_0().ToString((GEnum20)0, Array.Empty<GClass470>()));
						Class124.smethod_14(startToken, text2);
						startToken = startToken;
						Action<string, string> action_;
						if ((action_ = Class124.<>O.<0>__OnDispatch) == null)
						{
							action_ = (Class124.<>O.<0>__OnDispatch = new Action<string, string>(Class124.smethod_6));
						}
						Action<string, bool> action_2;
						if ((action_2 = Class124.<>O.<1>__OnGatewayStatus) == null)
						{
							action_2 = (Class124.<>O.<1>__OnGatewayStatus = new Action<string, bool>(Class124.smethod_7));
						}
						(Class124.gclass523_0 = new GClass522.GClass523(startToken, action_, action_2)).Start();
						flag = true;
						GClass1479.smethod_4(string.Concat(new string[]
						{
							"Discord bot ",
							Class124.ApplicationName,
							" (",
							text2,
							") connecting."
						}), GEnum206.Runtime, (GEnum245)2);
						GClass1187.gclass621_0.Schedule(delegate()
						{
							Class124.bool_2 = true;
							Class124.bool_1 = false;
						}, false);
					}
				}
			}
			catch (Exception ex)
			{
				if (!flag)
				{
					Class124.smethod_5();
				}
				GClass522.GException16 gexception = ex as GClass522.GException16;
				bool bool_;
				Class124.smethod_3((bool_ = (gexception != null && (gexception.int_0 == 0 || gexception.int_0 >= 500))) ? "Discord could not be reached; trying again in a minute." : ((gexception != null) ? ex.Message : ("The bot could not start: " + ex.Message)), bool_);
				GClass1479.smethod_4("Discord bot could not start: " + ex.Message, GEnum206.Runtime, (GEnum245)2);
			}
		});
	}

	// Token: 0x060045DE RID: 17886 RVA: 0x001C3A10 File Offset: 0x001C1C10
	private static void smethod_3(string string_3, bool bool_3 = false)
	{
		GClass1187.gclass621_0.Schedule(delegate()
		{
			Class124.bool_1 = false;
			Class124.bool_2 = true;
			Class124.dateTime_0 = (bool_3 ? DateTime.UtcNow.AddMinutes(1.0) : DateTime.MaxValue);
			Class124.smethod_8(string_3);
		}, false);
	}

	// Token: 0x060045DF RID: 17887 RVA: 0x001C3A4C File Offset: 0x001C1C4C
	internal static void smethod_4()
	{
		try
		{
			GClass522.GClass523 gclass = Class124.gclass523_0;
			if (gclass != null)
			{
				gclass.method_0();
			}
		}
		catch (Exception)
		{
		}
		Class124.gclass523_0 = null;
		Class124.bool_2 = false;
		Class124.bool_1 = false;
		Class124.smethod_5();
	}

	// Token: 0x060045E0 RID: 17888 RVA: 0x001C3A98 File Offset: 0x001C1C98
	private static void smethod_5()
	{
		Semaphore semaphore = Interlocked.Exchange<Semaphore>(ref Class124.semaphore_0, null);
		if (semaphore == null)
		{
			return;
		}
		try
		{
			semaphore.Release();
		}
		catch (Exception)
		{
		}
		semaphore.Dispose();
	}

	// Token: 0x060045E1 RID: 17889 RVA: 0x001C3AD8 File Offset: 0x001C1CD8
	private static void smethod_6(string string_3, string string_4)
	{
		if (string_3 == "READY")
		{
			GClass1187.gclass621_0.Schedule(delegate()
			{
				Class124.smethod_8("Online as " + Class124.ApplicationName + ".");
			}, false);
			return;
		}
		if (string_3 == "INTERACTION_CREATE" && string_4 != null)
		{
			try
			{
				Class124.concurrentQueue_0.Enqueue(GClass499.Parse(string_4));
			}
			catch (Exception exception_)
			{
				GClass1479.smethod_3(exception_, "reading a Discord command", GEnum206.Runtime);
			}
		}
	}

	// Token: 0x060045E2 RID: 17890 RVA: 0x001C3B60 File Offset: 0x001C1D60
	private static void smethod_7(string string_3, bool bool_3)
	{
		GClass1479.smethod_4("Discord bot: " + string_3, GEnum206.Runtime, (GEnum245)2);
		GClass1187.gclass621_0.Schedule(delegate()
		{
			Class124.smethod_8(bool_3 ? string_3 : "Reconnecting...");
		}, false);
	}

	// Token: 0x060045E3 RID: 17891 RVA: 0x00031B68 File Offset: 0x0002FD68
	private static void smethod_8(string string_3)
	{
		if (Class124.string_2 == string_3)
		{
			return;
		}
		Class124.string_2 = string_3;
		Action action = Class124.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x060045E4 RID: 17892 RVA: 0x001C3BB0 File Offset: 0x001C1DB0
	private static void smethod_9(GClass499 gclass499_0)
	{
		string a = ((string)gclass499_0.SelectToken("member.user.id")) ?? ((string)gclass499_0.SelectToken("user.id"));
		if (Class124.OwnerId != null && a != Class124.OwnerId)
		{
			Class124.smethod_10(gclass499_0, Class125.smethod_9("This bot answers only its owner."));
			return;
		}
		Class125.smethod_7(gclass499_0);
	}

	// Token: 0x060045E5 RID: 17893 RVA: 0x001C3C10 File Offset: 0x001C1E10
	internal static void smethod_10(GClass499 gclass499_0, GClass499 gclass499_1)
	{
		string string_ = string.Concat(new string[]
		{
			"interactions/",
			(string)gclass499_0["id"],
			"/",
			(string)gclass499_0["token"],
			"/callback"
		});
		Class124.smethod_13("POST", string_, gclass499_1, null, null);
	}

	// Token: 0x060045E6 RID: 17894 RVA: 0x00031B8D File Offset: 0x0002FD8D
	internal static void smethod_11(GClass499 gclass499_0, GClass499 gclass499_1)
	{
		Class124.smethod_12(gclass499_0, gclass499_1, null, null);
	}

	// Token: 0x060045E7 RID: 17895 RVA: 0x001C3C78 File Offset: 0x001C1E78
	internal static void smethod_12(GClass499 gclass499_0, GClass499 gclass499_1, string string_3, byte[] byte_0)
	{
		if (byte_0 != null)
		{
			string key = "attachments";
			GClass499 gclass = new GClass499();
			gclass["id"] = 0;
			gclass["filename"] = string_3;
			gclass499_1[key] = new GClass497(gclass);
		}
		Class124.smethod_13("PATCH", string.Concat(new string[]
		{
			"webhooks/",
			Class124.ApplicationId,
			"/",
			(string)gclass499_0["token"],
			"/messages/@original"
		}), gclass499_1, string_3, byte_0);
	}

	// Token: 0x060045E8 RID: 17896 RVA: 0x001C3D0C File Offset: 0x001C1F0C
	private static void smethod_13(string string_3, string string_4, GClass499 gclass499_0, string string_5 = null, byte[] byte_0 = null)
	{
		string sendToken = Class124.string_1;
		string json = gclass499_0.ToString((GEnum20)0, Array.Empty<GClass470>());
		Queue<Action> obj = Class124.queue_0;
		lock (obj)
		{
			Class124.queue_0.Enqueue(delegate
			{
				try
				{
					GClass522.smethod_1(sendToken, string_3, string_4, json, string_5, byte_0);
				}
				catch (Exception ex)
				{
					GClass522.GException16 gexception = ex as GClass522.GException16;
					string str = (gexception != null) ? (gexception.Message + " " + gexception.string_0) : ex.Message;
					GClass1479.smethod_4("Discord answer failed: " + str, GEnum206.Runtime, (GEnum245)2);
				}
			});
			if (Class124.bool_0)
			{
				return;
			}
			Class124.bool_0 = true;
		}
		GClass1187.smethod_3(delegate
		{
			for (;;)
			{
				Queue<Action> obj2 = Class124.queue_0;
				Action action;
				lock (obj2)
				{
					if (Class124.queue_0.Count == 0)
					{
						Class124.bool_0 = false;
						break;
					}
					action = Class124.queue_0.Dequeue();
				}
				action();
			}
		});
	}

	// Token: 0x060045E9 RID: 17897 RVA: 0x001C3DD0 File Offset: 0x001C1FD0
	private static void smethod_14(string string_3, string string_4)
	{
		GClass499 gclass = GClass499.Parse(GClass522.smethod_0(string_3, "GET", "applications/" + string_4 + "/emojis", null));
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (GClass495 gclass2 in ((gclass["items"] as GClass497) ?? new GClass497()))
		{
			dictionary[(string)gclass2["name"]] = (string)gclass2["id"];
		}
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		foreach (string text in from string_0 in executingAssembly.GetManifestResourceNames()
		where string_0.StartsWith("nekiosu.discord.emote.", StringComparison.Ordinal)
		select string_0)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text.Substring("nekiosu.discord.emote.".Length));
			string text2;
			if (!dictionary.TryGetValue(fileNameWithoutExtension, out text2))
			{
				byte[] byte_;
				using (Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(text))
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						manifestResourceStream.CopyTo(memoryStream);
						byte_ = memoryStream.ToArray();
					}
				}
				GClass499 gclass3 = new GClass499();
				gclass3["name"] = fileNameWithoutExtension;
				gclass3["image"] = Class124.smethod_15(byte_);
				GClass499 gclass4 = gclass3;
				text2 = (string)GClass499.Parse(GClass522.smethod_0(string_3, "POST", "applications/" + string_4 + "/emojis", gclass4.ToString((GEnum20)0, Array.Empty<GClass470>())))["id"];
				GClass1479.smethod_4("Discord bot: emote " + fileNameWithoutExtension + " uploaded.", GEnum206.Runtime, (GEnum245)2);
			}
			Dictionary<string, string> obj = Class124.dictionary_0;
			lock (obj)
			{
				Class124.dictionary_0[fileNameWithoutExtension] = string.Concat(new string[]
				{
					"<:",
					fileNameWithoutExtension,
					":",
					text2,
					">"
				});
			}
		}
	}

	// Token: 0x060045EA RID: 17898 RVA: 0x001C408C File Offset: 0x001C228C
	private static string smethod_15(byte[] byte_0)
	{
		bool flag = byte_0.Length > 8 && byte_0[0] == 137 && byte_0[1] == 80 && byte_0[2] == 78 && byte_0[3] == 71;
		bool flag2 = byte_0.Length > 12 && byte_0[0] == 82 && byte_0[1] == 73 && byte_0[8] == 87 && byte_0[9] == 69;
		if (flag)
		{
			using (MemoryStream memoryStream = new MemoryStream(byte_0))
			{
				using (Bitmap bitmap = new Bitmap(memoryStream))
				{
					if (bitmap.Width > 128 || bitmap.Height > 128)
					{
						float num = 128f / (float)Math.Max(bitmap.Width, bitmap.Height);
						using (Bitmap bitmap2 = new Bitmap(Math.Max(1, (int)Math.Round((double)((float)bitmap.Width * num))), Math.Max(1, (int)Math.Round((double)((float)bitmap.Height * num))), PixelFormat.Format32bppArgb))
						{
							using (Graphics graphics = Graphics.FromImage(bitmap2))
							{
								graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
								graphics.DrawImage(bitmap, 0, 0, bitmap2.Width, bitmap2.Height);
							}
							using (MemoryStream memoryStream2 = new MemoryStream())
							{
								bitmap2.Save(memoryStream2, ImageFormat.Png);
								byte_0 = memoryStream2.ToArray();
							}
						}
					}
				}
			}
		}
		return "data:" + (flag2 ? "image/webp" : "image/png") + ";base64," + Convert.ToBase64String(byte_0);
	}

	// Token: 0x04003316 RID: 13078
	private const string string_0 = "nekiosu.discord.emote.";

	// Token: 0x04003317 RID: 13079
	private static readonly ConcurrentQueue<GClass499> concurrentQueue_0 = new ConcurrentQueue<GClass499>();

	// Token: 0x04003318 RID: 13080
	private static readonly Queue<Action> queue_0 = new Queue<Action>();

	// Token: 0x04003319 RID: 13081
	private static bool bool_0;

	// Token: 0x0400331A RID: 13082
	private static readonly Dictionary<string, string> dictionary_0 = new Dictionary<string, string>(StringComparer.Ordinal);

	// Token: 0x0400331B RID: 13083
	private static GClass522.GClass523 gclass523_0;

	// Token: 0x0400331C RID: 13084
	private static Semaphore semaphore_0;

	// Token: 0x0400331D RID: 13085
	private static string string_1;

	// Token: 0x0400331E RID: 13086
	private static bool bool_1;

	// Token: 0x0400331F RID: 13087
	private static bool bool_2;

	// Token: 0x04003320 RID: 13088
	private static string string_2 = "Not set up.";

	// Token: 0x04003321 RID: 13089
	private static DateTime dateTime_0 = DateTime.MaxValue;

	// Token: 0x04003325 RID: 13093
	[CompilerGenerated]
	private static Action action_0;

	// Token: 0x04003326 RID: 13094
	private static Tuple<string, string> tuple_0;

	// Token: 0x020009BD RID: 2493
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04003327 RID: 13095
		public static Action<string, string> <0>__OnDispatch;

		// Token: 0x04003328 RID: 13096
		public static Action<string, bool> <1>__OnGatewayStatus;
	}
}
