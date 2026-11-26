using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

// Token: 0x02000B2F RID: 2863
[ComVisible(false)]
public static class GClass1474
{
	// Token: 0x06004F35 RID: 20277 RVA: 0x000372A5 File Offset: 0x000354A5
	public static void smethod_0(string string_3, object[] object_1)
	{
		if (GClass1474.gclass1479_0 == null)
		{
			GClass1474.gclass1479_0 = GClass1479.smethod_6(GEnum206.Update, false);
		}
		GClass1474.gclass1479_0.method_3(string.Format(string_3, object_1), (GEnum245)2);
	}

	// Token: 0x06004F36 RID: 20278 RVA: 0x001FBA24 File Offset: 0x001F9C24
	public static float smethod_1()
	{
		List<GClass619> obj = GClass1474.list_0;
		float result;
		lock (obj)
		{
			GClass1474.int_0 = Math.Max(GClass1474.list_0.Count, GClass1474.int_0);
			int num = GClass1474.int_0;
			if (num != 0)
			{
				if (num != 1)
				{
					float num2 = (float)((GClass1474.int_0 - GClass1474.list_0.Count) * 100);
					foreach (GClass619 gclass in GClass1474.list_0)
					{
						num2 += gclass.progress;
					}
					result = num2 / (float)(GClass1474.int_0 * 100) * 100f;
				}
				else
				{
					result = ((GClass1474.list_0.Count > 0) ? GClass1474.list_0[0].progress : 100f);
				}
			}
			else
			{
				result = 0f;
			}
		}
		return result;
	}

	// Token: 0x06004F37 RID: 20279 RVA: 0x001FBB28 File Offset: 0x001F9D28
	public static string smethod_2(bool bool_1)
	{
		switch (GClass1474.genum117_0)
		{
		case GEnum117.Checking:
			return GClass1311.smethod_0(GEnum116.CommonUpdater_CheckingForUpdates);
		case GEnum117.Updating:
		{
			List<GClass619> obj = GClass1474.list_0;
			string result;
			lock (obj)
			{
				GClass1474.int_0 = Math.Max(GClass1474.list_0.Count, GClass1474.int_0);
				string str = (!bool_1 || GClass1474.smethod_1() <= 0f) ? string.Empty : (" (" + ((int)GClass1474.smethod_1()).ToString() + "%)");
				if (GClass1474.list_0.Count != 0 && GClass1474.int_0 != 0)
				{
					if (GClass1474.list_0.FindAll(new Predicate<GClass619>(GClass1474.GClass1475.instance.method_0)).Count > 1)
					{
						if (GClass1474.int_0 == GClass1474.list_0.Count)
						{
							result = string.Format(GClass1311.smethod_0(GEnum116.CommonUpdater_DownloadingRequiredFiles), GClass1474.int_0) + str;
						}
						else
						{
							result = string.Format(GClass1311.smethod_0(GEnum116.CommonUpdater_DownloadingRequiredFiles2), GClass1474.int_0 - GClass1474.list_0.Count, GClass1474.int_0) + str;
						}
					}
					else
					{
						GClass619 gclass = GClass1474.list_0.FindLast(new Predicate<GClass619>(GClass1474.GClass1475.instance.method_1));
						if (gclass != null)
						{
							if (gclass.isPatching)
							{
								result = string.Format(GClass1311.smethod_0(GEnum116.CommonUpdater_PatchingFilePercentage), GClass1474.smethod_3(gclass.filename)) + str;
							}
							else
							{
								result = string.Format(GClass1311.smethod_0(GEnum116.CommonUpdater_DownloadingFile), GClass1474.smethod_3(gclass.filename) + ((gclass.url_patch != null) ? "_patch" : string.Empty)) + str;
							}
						}
						else if (GClass1474.list_0.Count == 1 && GClass1474.list_0[0].filename.Contains("auth"))
						{
							result = string.Empty;
						}
						else
						{
							result = GClass1311.smethod_0(GEnum116.CommonUpdater_PerformingUpdates);
						}
					}
				}
				else if (GClass1474.bool_0)
				{
					result = string.Empty;
				}
				else
				{
					result = GClass1311.smethod_0(GEnum116.CommonUpdater_PerformingUpdates);
				}
			}
			return result;
		}
		case GEnum117.Error:
			if (GClass1474.exception_0 is GException21)
			{
				return GClass1311.smethod_0(GEnum116.GameBase_UpdateFailedFrameworkVersion);
			}
			return GClass1311.smethod_0(GEnum116.CommonUpdater_ErrorOccurred);
		case GEnum117.NeedsRestart:
			return GClass1311.smethod_0(GEnum116.CommonUpdater_RestartRequired);
		default:
			return GClass1311.smethod_0(GEnum116.CommonUpdater_Updated);
		}
	}

	// Token: 0x06004F38 RID: 20280 RVA: 0x000372CC File Offset: 0x000354CC
	private static string smethod_3(string string_3)
	{
		if (!string_3.Contains("auth"))
		{
			return string_3;
		}
		return "osu!.exe";
	}

	// Token: 0x06004F39 RID: 20281 RVA: 0x000372E2 File Offset: 0x000354E2
	public static void smethod_4(GDelegate71 gdelegate71_0, GEnum118 genum118_1, ThreadPriority threadPriority_0)
	{
		GClass1474.genum117_0 = GEnum117.NoUpdate;
		if (gdelegate71_0 != null)
		{
			gdelegate71_0(GEnum117.NoUpdate);
		}
	}

	// Token: 0x06004F3A RID: 20282 RVA: 0x001FBDB8 File Offset: 0x001F9FB8
	private static string smethod_5(string string_3, bool bool_1)
	{
		if (!File.Exists(string_3))
		{
			return null;
		}
		if (bool_1)
		{
			try
			{
				if (!GClass1490.dictionary_0.ContainsKey("h_" + string_3))
				{
					GClass1490.dictionary_0["h_" + string_3] = GClass1474.smethod_5(string_3, false);
				}
				return GClass1490.dictionary_0["h_" + string_3];
			}
			catch (Exception)
			{
			}
		}
		string result;
		try
		{
			using (Stream stream = File.Open(string_3, FileMode.Open, FileAccess.Read, FileShare.Read))
			{
				byte[] array = MD5.Create().ComputeHash(stream);
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < array.Length; i++)
				{
					stringBuilder.Append(array[i].ToString("x2"));
				}
				result = stringBuilder.ToString();
			}
		}
		catch (Exception)
		{
			result = null;
		}
		return result;
	}

	// Token: 0x06004F3B RID: 20283 RVA: 0x001FBEAC File Offset: 0x001FA0AC
	private static bool smethod_6(string string_3, string string_4, int int_1, int int_2, bool bool_1)
	{
		int millisecondsTimeout = int_1 / int_2;
		try
		{
			GClass605.smethod_19(string_4 + "_old");
			goto IL_5E;
		}
		catch
		{
			goto IL_5E;
		}
		IL_1A:
		try
		{
			if (bool_1)
			{
				GClass605.smethod_19(string_4);
			}
			else
			{
				File.Delete(string_4);
			}
		}
		catch
		{
		}
		try
		{
			File.Move(string_3, string_4);
			return true;
		}
		catch
		{
			try
			{
				File.Copy(string_3, string_4, true);
				GClass605.smethod_19(string_3);
				return true;
			}
			catch
			{
			}
		}
		Thread.Sleep(millisecondsTimeout);
		IL_5E:
		if (int_2-- <= 0)
		{
			return false;
		}
		goto IL_1A;
	}

	// Token: 0x06004F3C RID: 20284 RVA: 0x001FBF58 File Offset: 0x001FA158
	public static bool smethod_7(bool bool_1)
	{
		if (!Directory.Exists("_pending"))
		{
			return true;
		}
		GClass1474.smethod_0("Attempting to MoveInPlace", new object[0]);
		GClass1490.smethod_1();
		bool flag = true;
		foreach (string text in Directory.GetFiles("_pending"))
		{
			try
			{
				if (!GClass1548.smethod_2(text) && !(Path.GetFileName(text) == "bass.dll") && Environment.OSVersion.Version.Major >= 6 && (!(Path.GetFileName(text) == "Microsoft.Ink.dll") || !(GClass1547.smethod_0(text) == "68bc76fd41fb987b0d616d5e1c4fe936")))
				{
					GClass1474.smethod_0("Authenticode signature check failed on {0}!", new object[]
					{
						text
					});
					GClass605.smethod_19(text);
				}
				else if (new FileInfo(text).Length == 0L)
				{
					GClass605.smethod_19(text);
				}
				else
				{
					string fileName = Path.GetFileName(text);
					if (GClass1474.smethod_6(text, fileName, 200, 5, bool_1))
					{
						string text2 = GClass1474.smethod_5(fileName, false);
						GClass1474.smethod_0("{0} => {1}: OK {2}", new object[]
						{
							text,
							fileName,
							text2
						});
						GClass1490.dictionary_0["h_" + fileName] = text2;
					}
					else
					{
						GClass1474.smethod_0("{0} => {1}: FAIL", new object[]
						{
							text,
							fileName
						});
						flag = false;
					}
				}
			}
			catch
			{
				flag = false;
			}
		}
		if (!flag)
		{
			return false;
		}
		GClass1474.smethod_8(5000, true);
		GClass1474.smethod_0("Saving configuration...", new object[0]);
		GClass1490.Save();
		GClass1474.smethod_0("MoveInPlace successful!", new object[0]);
		return true;
	}

	// Token: 0x06004F3D RID: 20285 RVA: 0x001FC0F8 File Offset: 0x001FA2F8
	public static bool smethod_8(int int_1, bool bool_1)
	{
		if (GClass515.SharesStableInstall)
		{
			return true;
		}
		GClass1474.smethod_0("Running cleanup..", new object[0]);
		int num = Math.Max(2, int_1 / 100);
		while (num-- > 0)
		{
			bool flag = true;
			if (bool_1)
			{
				try
				{
					if (File.Exists("_pending"))
					{
						File.Delete("_pending");
					}
				}
				catch
				{
					GClass1474.smethod_0("Failed to cleanup STAGING_COMPLETE", new object[0]);
					flag = false;
				}
				try
				{
					IL_67:
					if (Directory.Exists("_pending"))
					{
						Directory.Delete("_pending", true);
					}
				}
				catch
				{
					GClass1474.smethod_0("Failed to cleanup STAGING_COMPLETE", new object[0]);
					flag = false;
				}
				goto IL_95;
				goto IL_67;
			}
			IL_95:
			try
			{
				if (File.Exists("_staging"))
				{
					File.Delete("_staging");
				}
			}
			catch
			{
				GClass1474.smethod_0("Failed to cleanup STAGING", new object[0]);
				flag = false;
			}
			try
			{
				if (Directory.Exists("_staging"))
				{
					Directory.Delete("_staging", true);
				}
			}
			catch
			{
				GClass1474.smethod_0("Failed to cleanup STAGING", new object[0]);
				flag = false;
			}
			if (flag)
			{
				GClass1474.smethod_0("Cleanup successful!", new object[0]);
				return true;
			}
			Thread.Sleep(100);
		}
		return false;
	}

	// Token: 0x06004F3E RID: 20286 RVA: 0x001FC254 File Offset: 0x001FA454
	public static void smethod_9(bool bool_1)
	{
		if (bool_1)
		{
			Thread thread = GClass1474.thread_0;
			if (thread != null && thread.IsAlive)
			{
				thread.Abort();
				while (thread.IsAlive)
				{
					Thread.Sleep(20);
				}
			}
			GClass1474.thread_0 = null;
		}
		List<GClass619> obj = GClass1474.list_0;
		lock (obj)
		{
			foreach (GClass619 gclass in GClass1474.list_0)
			{
				GClass1299 request = gclass.request;
				if (request != null)
				{
					request.method_17();
				}
			}
			GClass1474.list_0.Clear();
		}
		GClass1474.int_0 = 0;
		GClass1474.smethod_8(5000, true);
		GClass1474.smethod_10();
		GClass1474.smethod_0("Resetting update process", new object[0]);
	}

	// Token: 0x06004F3F RID: 20287 RVA: 0x000372F4 File Offset: 0x000354F4
	public static void smethod_10()
	{
		GClass1474.exception_0 = null;
		GClass1474.string_2 = string.Empty;
	}

	// Token: 0x04003B43 RID: 15171
	private static Thread thread_0;

	// Token: 0x04003B44 RID: 15172
	public static string string_0 = "https://osu.offline.invalid/web/check-updates.php";

	// Token: 0x04003B45 RID: 15173
	public static string string_1 = "https://m1.offline.invalid/release/";

	// Token: 0x04003B46 RID: 15174
	private static List<GClass619> list_0 = new List<GClass619>();

	// Token: 0x04003B47 RID: 15175
	private static int int_0 = 0;

	// Token: 0x04003B48 RID: 15176
	private static GClass1479 gclass1479_0;

	// Token: 0x04003B49 RID: 15177
	public static Exception exception_0;

	// Token: 0x04003B4A RID: 15178
	public static string string_2 = string.Empty;

	// Token: 0x04003B4B RID: 15179
	public static GEnum118 genum118_0;

	// Token: 0x04003B4C RID: 15180
	public static GEnum117 genum117_0;

	// Token: 0x04003B4D RID: 15181
	private static bool bool_0 = false;

	// Token: 0x04003B4E RID: 15182
	private static object object_0 = new object();

	// Token: 0x02000B30 RID: 2864
	[Serializable]
	public sealed class GClass1475
	{
		// Token: 0x06004F41 RID: 20289 RVA: 0x00037346 File Offset: 0x00035546
		internal bool method_0(GClass619 gclass619_0)
		{
			return gclass619_0.isDownloading && !gclass619_0.filename.Contains("auth");
		}

		// Token: 0x06004F42 RID: 20290 RVA: 0x00037346 File Offset: 0x00035546
		internal bool method_1(GClass619 gclass619_0)
		{
			return gclass619_0.isDownloading && !gclass619_0.filename.Contains("auth");
		}

		// Token: 0x04003B4F RID: 15183
		public static readonly GClass1474.GClass1475 instance = new GClass1474.GClass1475();

		// Token: 0x04003B50 RID: 15184
		public static Predicate<GClass619> predicate;

		// Token: 0x04003B51 RID: 15185
		public static Predicate<GClass619> predicate2;

		// Token: 0x04003B52 RID: 15186
		public static ThreadStart threadStart;

		// Token: 0x04003B53 RID: 15187
		public static Action<GClass619> action;
	}
}
