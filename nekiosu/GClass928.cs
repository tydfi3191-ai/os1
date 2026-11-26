using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

// Token: 0x020006A6 RID: 1702
[Attribute2]
public sealed class GClass928
{
	// Token: 0x060032E8 RID: 13032 RVA: 0x00026168 File Offset: 0x00024368
	internal static string smethod_0()
	{
		return GClass515.smethod_0("scores.db");
	}

	// Token: 0x060032E9 RID: 13033 RVA: 0x00026174 File Offset: 0x00024374
	public static string smethod_1()
	{
		return Path.Combine(GClass527.smethod_3(), "Data", "r");
	}

	// Token: 0x060032EA RID: 13034 RVA: 0x0014F1A4 File Offset: 0x0014D3A4
	internal static List<GClass934> smethod_2(string string_0, GEnum149 genum149_0)
	{
		GClass928.GClass929 CS_0024_003C_003E8__locals2 = new GClass928.GClass929();
		CS_0024_003C_003E8__locals2.genum149_0 = genum149_0;
		if (GClass928.dictionary_1 != null && string_0 != null)
		{
			object obj = GClass928.object_0;
			List<GClass934> result;
			lock (obj)
			{
				List<GClass934> list;
				if (!GClass928.dictionary_1.TryGetValue(string_0, out list))
				{
					if (!GClass928.dictionary_0.TryGetValue(string_0, out list) || GClass1507.smethod_7(string_0) == null)
					{
						return null;
					}
					GClass928.dictionary_0.Remove(string_0);
					GClass928.dictionary_1[string_0] = list;
				}
				result = list.FindAll((GClass934 gclass934_0) => gclass934_0.genum149_0 == CS_0024_003C_003E8__locals2.genum149_0);
			}
			return result;
		}
		return null;
	}

	// Token: 0x060032EB RID: 13035 RVA: 0x0014F264 File Offset: 0x0014D464
	internal static void smethod_3()
	{
		if (GClass928.dictionary_1 == null)
		{
			if (GClass1507.list_0 == null)
			{
				GClass1507.smethod_32(false);
			}
			Stopwatch stopwatch = Stopwatch.StartNew();
			string stage = Class2.Stage;
			GClass928.dictionary_1 = new Dictionary<string, List<GClass934>>();
			GClass928.dictionary_0.Clear();
			Class2.smethod_1("score list: reading scores.nekiosu.db");
			GClass928.smethod_15();
			Class2.smethod_1("score list: taking over osu!'s new scores");
			GClass928.smethod_11();
			Class2.smethod_1("score list: replay files");
			GClass928.smethod_10();
			Class2.smethod_1("score list: matching scores to beatmaps");
			GClass928.smethod_12();
			Class2.smethod_3("score list loaded in " + stopwatch.ElapsedMilliseconds.ToString() + " ms.");
			Class2.smethod_2(stage);
			if (GClass928.int_0 < 1024 && Directory.GetFiles(GClass928.smethod_1()).Length != 0)
			{
				GClass1187.smethod_65(true);
				new Maintenance((GEnum207)1).ShowDialog(GClass1187.smethod_0());
				GClass1187.smethod_65(false);
			}
			if (!File.Exists(GClass928.smethod_0()))
			{
				GClass928.smethod_16(true);
			}
		}
	}

	// Token: 0x060032EC RID: 13036 RVA: 0x0014F354 File Offset: 0x0014D554
	internal static int smethod_4(GClass934 gclass934_0, bool bool_1, bool bool_2)
	{
		GClass928.smethod_3();
		if (gclass934_0 == null)
		{
			return -1;
		}
		object obj = GClass928.object_0;
		int result;
		lock (obj)
		{
			result = GClass928.smethod_14(gclass934_0, bool_1, bool_2);
		}
		if (!bool_1)
		{
			if (gclass934_0.bool_9 && (gclass934_0.gclass615_0 & GEnum148.Relax) != GEnum148.None)
			{
				Class62.smethod_43(gclass934_0);
			}
			Class62.smethod_6();
		}
		return result;
	}

	// Token: 0x060032ED RID: 13037 RVA: 0x0014F3CC File Offset: 0x0014D5CC
	internal static List<KeyValuePair<string, List<GClass934>>> smethod_5(bool bool_1 = false)
	{
		GClass928.smethod_3();
		List<KeyValuePair<string, List<GClass934>>> list = new List<KeyValuePair<string, List<GClass934>>>();
		object obj = GClass928.object_0;
		lock (obj)
		{
			if (GClass928.dictionary_1 != null)
			{
				foreach (KeyValuePair<string, List<GClass934>> keyValuePair in GClass928.dictionary_1)
				{
					list.Add(new KeyValuePair<string, List<GClass934>>(keyValuePair.Key, new List<GClass934>(keyValuePair.Value)));
				}
				if (bool_1)
				{
					foreach (KeyValuePair<string, List<GClass934>> keyValuePair2 in GClass928.dictionary_0)
					{
						if (!GClass928.dictionary_1.ContainsKey(keyValuePair2.Key))
						{
							list.Add(new KeyValuePair<string, List<GClass934>>(keyValuePair2.Key, new List<GClass934>(keyValuePair2.Value)));
						}
					}
				}
			}
		}
		return list;
	}

	// Token: 0x060032EE RID: 13038 RVA: 0x0014F4E8 File Offset: 0x0014D6E8
	internal static HashSet<string> smethod_6(string string_0)
	{
		HashSet<string> hashSet = new HashSet<string>();
		using (Stream stream = File.Open(string_0, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Write | FileShare.Delete))
		{
			GClass1288 gclass = new GClass1288(stream);
			int num = gclass.ReadInt32();
			int num2 = gclass.ReadInt32();
			for (int i = 0; i < num2; i++)
			{
				gclass.ReadString();
				int num3 = gclass.ReadInt32();
				for (int j = 0; j < num3; j++)
				{
					GClass934 gclass2 = GClass941.Create((GEnum149)gclass.ReadByte(), null, null, false);
					gclass2.method_15(gclass);
					if ((gclass2.gclass615_0 & GEnum148.Target) > GEnum148.None)
					{
						gclass2 = new GClass936(gclass2);
					}
					gclass2.method_14(gclass, num >= 20140721);
					hashSet.Add(gclass2.method_3());
				}
			}
		}
		return hashSet;
	}

	// Token: 0x060032EF RID: 13039 RVA: 0x0002618A File Offset: 0x0002438A
	private static string smethod_7()
	{
		return GClass515.smethod_1("replays.pending");
	}

	// Token: 0x060032F0 RID: 13040 RVA: 0x0014F5C4 File Offset: 0x0014D7C4
	private static void smethod_8(string string_0)
	{
		try
		{
			object obj = GClass928.object_1;
			lock (obj)
			{
				File.AppendAllText(GClass928.smethod_7(), string_0 + Environment.NewLine);
			}
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x060032F1 RID: 13041 RVA: 0x0014F624 File Offset: 0x0014D824
	private static List<string> smethod_9()
	{
		List<string> list = new List<string>();
		try
		{
			object obj = GClass928.object_1;
			lock (obj)
			{
				string path = GClass928.smethod_7();
				if (File.Exists(path))
				{
					foreach (string text in File.ReadAllLines(path))
					{
						if (text.Trim().Length > 0 && !list.Contains(text.Trim()))
						{
							list.Add(text.Trim());
						}
					}
					File.Delete(path);
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	// Token: 0x060032F2 RID: 13042 RVA: 0x0014F6D8 File Offset: 0x0014D8D8
	private static void smethod_10()
	{
		try
		{
			int num = 0;
			DateTime t = File.Exists(GClass928.smethod_0()) ? File.GetLastWriteTimeUtc(GClass928.smethod_0()) : DateTime.MinValue;
			foreach (string path in GClass928.smethod_9())
			{
				if (File.Exists(path) && !(File.GetLastWriteTimeUtc(path) <= t))
				{
					string[] array = Path.GetFileNameWithoutExtension(path).Split(new char[]
					{
						'-'
					});
					long fileTime;
					if (array.Length == 2 && array[0].Length == 32 && long.TryParse(array[1], out fileTime))
					{
						string text = array[0];
						List<GClass934> list;
						if ((!GClass928.dictionary_1.TryGetValue(text, out list) && !GClass928.dictionary_0.TryGetValue(text, out list)) || !list.Exists((GClass934 gclass934_0) => GClass928.smethod_13(gclass934_0) == fileTime))
						{
							GClass934 gclass2;
							try
							{
								using (Stream stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read))
								{
									GClass1288 gclass = new GClass1288(stream);
									gclass2 = GClass941.Create((GEnum149)gclass.ReadByte(), null, null, false);
									gclass2.method_15(gclass);
									if ((gclass2.gclass615_0 & GEnum148.Target) > GEnum148.None)
									{
										gclass2 = new GClass936(gclass2);
									}
									gclass2.ReadFrom(gclass);
									gclass2.method_25();
								}
							}
							catch (Exception)
							{
								continue;
							}
							if (!(gclass2.string_0 != text) && GClass928.smethod_13(gclass2) == fileTime)
							{
								Dictionary<string, List<GClass934>> dictionary = (GClass1507.smethod_7(text) != null) ? GClass928.dictionary_1 : GClass928.dictionary_0;
								if (!dictionary.TryGetValue(text, out list))
								{
									list = (dictionary[text] = new List<GClass934>());
								}
								int num2 = list.BinarySearch(gclass2);
								list.Insert((num2 < 0) ? (~num2) : num2, gclass2);
								num++;
							}
						}
					}
				}
			}
			if (num > 0)
			{
				GClass928.bool_0 = true;
				GClass1479.smethod_4("Score database: put back " + num.ToString() + " score(s) from their replay files.", GEnum206.Runtime, (GEnum245)2);
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "score recovery from replay files", GEnum206.Runtime);
		}
	}

	// Token: 0x060032F3 RID: 13043 RVA: 0x0014F968 File Offset: 0x0014DB68
	private static void smethod_11()
	{
		string text = GClass515.smethod_23("scores.db");
		if (text != null && !string.Equals(Path.GetFullPath(text), Path.GetFullPath(GClass928.smethod_0()), StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				Dictionary<string, List<GClass934>> dictionary = new Dictionary<string, List<GClass934>>();
				using (Stream stream = File.Open(text, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Write | FileShare.Delete))
				{
					GClass1288 gclass = new GClass1288(stream);
					int num = gclass.ReadInt32();
					int num2 = gclass.ReadInt32();
					for (int i = 0; i < num2; i++)
					{
						string key = gclass.ReadString();
						int num3 = gclass.ReadInt32();
						List<GClass934> list = new List<GClass934>(num3);
						for (int j = 0; j < num3; j++)
						{
							GClass934 gclass2 = GClass941.Create((GEnum149)gclass.ReadByte(), null, null, false);
							gclass2.method_15(gclass);
							if ((gclass2.gclass615_0 & GEnum148.Target) > GEnum148.None)
							{
								gclass2 = new GClass936(gclass2);
							}
							gclass2.method_14(gclass, num >= 20140721);
							list.Add(gclass2);
						}
						dictionary[key] = list;
					}
				}
				int num4 = 0;
				foreach (KeyValuePair<string, List<GClass934>> keyValuePair in dictionary)
				{
					Dictionary<string, List<GClass934>> dictionary2 = (GClass1507.smethod_7(keyValuePair.Key) != null) ? GClass928.dictionary_1 : GClass928.dictionary_0;
					List<GClass934> list2;
					if (!dictionary2.TryGetValue(keyValuePair.Key, out list2))
					{
						list2 = (dictionary2[keyValuePair.Key] = new List<GClass934>());
					}
					HashSet<string> hashSet = new HashSet<string>();
					foreach (GClass934 gclass3 in list2)
					{
						hashSet.Add(gclass3.method_3());
					}
					foreach (GClass934 gclass4 in keyValuePair.Value)
					{
						string text2 = gclass4.method_3();
						if (!Class62.smethod_33(text2) && hashSet.Add(text2))
						{
							gclass4.method_25();
							int num5 = list2.BinarySearch(gclass4);
							list2.Insert((num5 < 0) ? (~num5) : num5, gclass4);
							num4++;
						}
					}
				}
				if (num4 > 0)
				{
					GClass928.bool_0 = true;
				}
				GClass515.smethod_25("scores.db");
				GClass1479.smethod_4("Scores: took over " + num4.ToString() + " new score(s) from osu!'s scores.db.", GEnum206.Runtime, (GEnum245)2);
			}
			catch (Exception exception_)
			{
				GClass1479.smethod_3(exception_, "reading osu!'s scores.db", GEnum206.Runtime);
			}
			return;
		}
	}

	// Token: 0x060032F4 RID: 13044 RVA: 0x0014FC70 File Offset: 0x0014DE70
	internal static void smethod_12()
	{
		if (GClass928.dictionary_1 == null)
		{
			return;
		}
		object obj = GClass928.object_0;
		lock (obj)
		{
			foreach (string text in new List<string>(GClass928.dictionary_0.Keys))
			{
				if (GClass1507.smethod_7(text) != null && !GClass928.dictionary_1.ContainsKey(text))
				{
					GClass928.dictionary_1[text] = GClass928.dictionary_0[text];
					GClass928.dictionary_0.Remove(text);
				}
			}
			foreach (KeyValuePair<string, List<GClass934>> keyValuePair in GClass928.dictionary_1)
			{
				GClass1051 gclass = GClass1507.smethod_7(keyValuePair.Key);
				if (gclass != null)
				{
					foreach (GClass934 gclass2 in keyValuePair.Value)
					{
						DateTime dateTime = gclass2.dateTime_0.ToUniversalTime();
						if (dateTime <= DateTime.UtcNow && dateTime > gclass.dateTime_0.ToUniversalTime())
						{
							gclass.dateTime_0 = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
						}
					}
				}
			}
		}
	}

	// Token: 0x060032F5 RID: 13045 RVA: 0x0014FE2C File Offset: 0x0014E02C
	private static long smethod_13(GClass934 gclass934_0)
	{
		long result;
		try
		{
			result = gclass934_0.dateTime_0.ToFileTimeUtc();
		}
		catch (Exception)
		{
			result = -1L;
		}
		return result;
	}

	// Token: 0x060032F6 RID: 13046 RVA: 0x0014FE68 File Offset: 0x0014E068
	private static int smethod_14(GClass934 gclass934_0, bool bool_1, bool bool_2)
	{
		int num = 0;
		int num2 = 0;
		GClass934 gclass = null;
		GClass934 gclass2 = null;
		List<GClass934> list = GClass928.smethod_2(gclass934_0.string_0, gclass934_0.genum149_0);
		if (list == null)
		{
			list = new List<GClass934>();
			GClass928.dictionary_1.Add(gclass934_0.string_0, list);
			GClass928.bool_0 = true;
		}
		foreach (GClass934 gclass3 in list)
		{
			num2++;
			if (gclass3.GetScore() >= gclass934_0.GetScore())
			{
				num++;
				if (gclass == null || gclass3.GetScore() < gclass.GetScore())
				{
					gclass = gclass3;
				}
				if (num >= 250)
				{
					return -1;
				}
			}
			else if (gclass2 == null || gclass3.GetScore() < gclass2.GetScore())
			{
				gclass2 = gclass3;
			}
			if (gclass3.method_3() == gclass934_0.method_3())
			{
				return num2;
			}
		}
		if (!bool_1)
		{
			List<GClass934> list2 = GClass928.dictionary_1[gclass934_0.string_0];
			GClass928.bool_0 = true;
			if (gclass2 != null && num2 >= 250)
			{
				try
				{
					GClass928.smethod_22(gclass2);
				}
				catch (Exception)
				{
				}
				list2.Remove(gclass2);
			}
			if (bool_2)
			{
				GClass928.smethod_19(gclass934_0, false);
			}
			int num3 = list2.BinarySearch(gclass934_0);
			if (num3 < 0)
			{
				num3 = ~num3;
			}
			list2.Insert(num3, gclass934_0);
			GClass1484.smethod_1();
		}
		return num + 1;
	}

	// Token: 0x060032F7 RID: 13047 RVA: 0x00026196 File Offset: 0x00024396
	private static void smethod_15()
	{
		GClass1482.smethod_0(GClass928.smethod_0(), new GClass1482.GDelegate120(GClass928.GClass930.instance.method_0), null, delegate
		{
			Dictionary<string, List<GClass934>> dictionary = GClass928.dictionary_1;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			GClass928.dictionary_0.Clear();
		});
	}

	// Token: 0x060032F8 RID: 13048 RVA: 0x0014FFD4 File Offset: 0x0014E1D4
	internal static void smethod_16(bool bool_1)
	{
		GClass928.GClass933 gclass = new GClass928.GClass933();
		if (GClass928.dictionary_1 != null && (bool_1 || GClass928.bool_0))
		{
			object obj = GClass928.object_0;
			lock (obj)
			{
				gclass.dictionary_0 = new Dictionary<string, List<GClass934>>();
				foreach (KeyValuePair<string, List<GClass934>> keyValuePair in GClass928.dictionary_0)
				{
					gclass.dictionary_0[keyValuePair.Key] = new List<GClass934>(keyValuePair.Value);
				}
				foreach (KeyValuePair<string, List<GClass934>> keyValuePair2 in GClass928.dictionary_1)
				{
					List<GClass934> list;
					if (gclass.dictionary_0.TryGetValue(keyValuePair2.Key, out list))
					{
						list.AddRange(keyValuePair2.Value);
						list.Sort();
					}
					else
					{
						gclass.dictionary_0[keyValuePair2.Key] = new List<GClass934>(keyValuePair2.Value);
					}
				}
				GClass928.bool_0 = false;
			}
			bool flag2 = false;
			int num = 1;
			while (num <= 4 && !flag2)
			{
				if (!(flag2 = GClass1482.smethod_3(GClass928.smethod_0(), new GClass1482.GDelegate121(gclass.method_0))))
				{
					Thread.Sleep(100);
				}
				num++;
			}
			if (!flag2)
			{
				GClass928.bool_0 = true;
			}
		}
	}

	// Token: 0x060032F9 RID: 13049 RVA: 0x000261D3 File Offset: 0x000243D3
	public static GClass934 smethod_17(string string_0)
	{
		return GClass928.smethod_18(string_0, true);
	}

	// Token: 0x060032FA RID: 13050 RVA: 0x00150160 File Offset: 0x0014E360
	public static GClass934 smethod_18(string string_0, bool bool_1)
	{
		GClass928.smethod_3();
		GClass934 gclass = null;
		bool flag = false;
		try
		{
			using (Stream stream = File.Open(string_0, FileMode.Open))
			{
				GClass1288 gclass2 = new GClass1288(stream);
				gclass = GClass941.Create((GEnum149)gclass2.ReadByte(), null, null, false);
				gclass.method_15(gclass2);
				if ((gclass.gclass615_0 & GEnum148.Target) > GEnum148.None)
				{
					gclass = new GClass936(gclass);
				}
				gclass.ReadFrom(gclass2);
				if (gclass.dateTime_0 < DateTime.UtcNow + new TimeSpan(1825, 0, 0, 0))
				{
					flag = true;
				}
			}
		}
		catch
		{
		}
		if (!flag || gclass == null)
		{
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.ScoreManager_ReplayCorrupt));
			return null;
		}
		if (gclass.dateTime_0.Year > 2050 || gclass.dateTime_0 == DateTime.MinValue)
		{
			string[] array = string_0.Split(new char[]
			{
				'-'
			});
			if (array.Length > 1)
			{
				long fileTime = 0L;
				if (long.TryParse(array[1].Replace(".osr", string.Empty), out fileTime))
				{
					gclass.dateTime_0 = DateTime.FromFileTimeUtc(fileTime);
				}
			}
		}
		if (gclass.dateTime_0.Year > 2050)
		{
			File.Delete(string_0);
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.ScoreManager_ReplayCorrupt));
			return null;
		}
		if (GClass1507.smethod_7(gclass.string_0) == null)
		{
			if (bool_1)
			{
				GClass538.smethod_5(gclass.string_0, null, new EventHandler(GClass928.GClass930.instance.method_1));
			}
			return null;
		}
		GClass928.smethod_4(gclass, false, true);
		return gclass;
	}

	// Token: 0x060032FB RID: 13051 RVA: 0x00150300 File Offset: 0x0014E500
	public static bool smethod_19(GClass934 gclass934_0, bool bool_1)
	{
		GClass928.GClass931 CS_0024_003C_003E8__locals6 = new GClass928.GClass931();
		if (bool_1)
		{
			string text = Path.Combine(GClass527.smethod_3(), "Replays");
			Directory.CreateDirectory(text);
			int num = 0;
			do
			{
				string str = string.Format("{0} - {1} ({2:yyyy-MM-dd}) {3}", new object[]
				{
					gclass934_0.string_1,
					GClass1507.smethod_4().string_13,
					gclass934_0.dateTime_0.ToUniversalTime(),
					gclass934_0.genum149_0
				});
				if (num > 0)
				{
					str += string.Format("-{0}", num);
				}
				CS_0024_003C_003E8__locals6.string_0 = Path.Combine(text, GClass605.smethod_1(str + ".osr"));
				num++;
			}
			while (File.Exists(CS_0024_003C_003E8__locals6.string_0));
		}
		else
		{
			CS_0024_003C_003E8__locals6.string_0 = gclass934_0.method_6();
		}
		bool flag = true;
		if (gclass934_0.byte_0 == null)
		{
			if (gclass934_0.list_1 != null && gclass934_0.list_1.Count != 0)
			{
				try
				{
					gclass934_0.byte_0 = GClass286.Compress(new ASCIIEncoding().GetBytes(gclass934_0.method_4()));
					goto IL_12E;
				}
				catch
				{
					flag = false;
					goto IL_12E;
				}
			}
			flag = false;
		}
		IL_12E:
		if (flag)
		{
			try
			{
				using (Stream stream = File.Open(CS_0024_003C_003E8__locals6.string_0, FileMode.Create))
				{
					gclass934_0.WriteTo(new GClass1289(stream));
				}
				if (!bool_1)
				{
					GClass928.smethod_8(CS_0024_003C_003E8__locals6.string_0);
				}
				if (!bool_1 && gclass934_0.list_5.Count > 0)
				{
					using (Stream stream2 = File.Open(gclass934_0.method_5(), FileMode.Create))
					{
						GClass1289 gclass = new GClass1289(stream2);
						try
						{
							gclass.Write(GClass526.int_1);
							gclass.method_1<GStruct116>(gclass934_0.list_5);
						}
						finally
						{
							((IDisposable)gclass).Dispose();
						}
					}
				}
			}
			catch (IOException)
			{
				flag = false;
			}
		}
		if (bool_1)
		{
			if (flag)
			{
				Class119.smethod_0();
				GClass1233.smethod_4(string.Format(GClass1311.smethod_0(GEnum116.ScoreManager_SavedReplayToFile), CS_0024_003C_003E8__locals6.string_0), GStruct88.BlueViolet, 6000, delegate
				{
					GClass1187.smethod_50(CS_0024_003C_003E8__locals6.string_0);
				});
			}
			else
			{
				GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.ScoreManager_ReplayFailed));
			}
		}
		return flag;
	}

	// Token: 0x060032FC RID: 13052 RVA: 0x00150578 File Offset: 0x0014E778
	internal static void smethod_20(string string_0)
	{
		object obj = GClass928.object_0;
		lock (obj)
		{
			List<GClass934> list;
			if (GClass928.dictionary_1.TryGetValue(string_0, out list))
			{
				foreach (GClass934 gclass in list)
				{
					try
					{
						gclass.method_27();
					}
					catch (Exception)
					{
					}
				}
			}
			GClass928.dictionary_1.Remove(string_0);
			GClass928.bool_0 = true;
		}
		Class62.smethod_6();
	}

	// Token: 0x060032FD RID: 13053 RVA: 0x00150628 File Offset: 0x0014E828
	internal static void smethod_21(string string_0, string string_1, bool bool_1 = false)
	{
		GClass928.GClass932 gclass = new GClass928.GClass932();
		gclass.string_0 = string_1;
		object obj = GClass928.object_0;
		lock (obj)
		{
			List<GClass934> list;
			if (!GClass928.dictionary_1.TryGetValue(string_0, out list) && !GClass928.dictionary_0.TryGetValue(string_0, out list))
			{
				return;
			}
			int num = list.FindIndex(new Predicate<GClass934>(gclass.method_0));
			if (num >= 0)
			{
				try
				{
					if (!bool_1)
					{
						GClass928.smethod_22(list[num]);
					}
				}
				catch (Exception)
				{
				}
				list.RemoveAt(num);
			}
			GClass928.bool_0 = true;
		}
		Class62.smethod_6();
	}

	// Token: 0x17000283 RID: 643
	// (get) Token: 0x060032FE RID: 13054 RVA: 0x000261DC File Offset: 0x000243DC
	internal static bool HasUnsavedChanges
	{
		get
		{
			return GClass928.bool_0;
		}
	}

	// Token: 0x060032FF RID: 13055 RVA: 0x001506DC File Offset: 0x0014E8DC
	private static void smethod_22(GClass934 gclass934_0)
	{
		string replayPath = gclass934_.method_6();
		Predicate<GClass934> <>9__0;
		foreach (Dictionary<string, List<GClass934>> dictionary in new Dictionary<string, List<GClass934>>[]
		{
			GClass928.dictionary_1,
			GClass928.dictionary_0
		})
		{
			List<GClass934> list;
			if (dictionary != null && gclass934_.string_0 != null && dictionary.TryGetValue(gclass934_.string_0, out list))
			{
				List<GClass934> list2 = list;
				Predicate<GClass934> match;
				if ((match = <>9__0) == null)
				{
					match = (<>9__0 = ((GClass934 gclass934_0) => gclass934_0 != gclass934_ && gclass934_0.method_6() == replayPath));
				}
				if (list2.Exists(match))
				{
					return;
				}
			}
		}
		gclass934_.method_27();
	}

	// Token: 0x06003300 RID: 13056 RVA: 0x000261E3 File Offset: 0x000243E3
	internal static GClass934 smethod_23(GClass934 gclass934_0)
	{
		return GClass928.smethod_25(GClass928.smethod_24(gclass934_0));
	}

	// Token: 0x06003301 RID: 13057 RVA: 0x0015078C File Offset: 0x0014E98C
	internal static byte[] smethod_24(GClass934 gclass934_0)
	{
		byte[] result;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			gclass934_0.method_16(new GClass1289(memoryStream), false);
			result = memoryStream.ToArray();
		}
		return result;
	}

	// Token: 0x06003302 RID: 13058 RVA: 0x001507D0 File Offset: 0x0014E9D0
	internal static GClass934 smethod_25(byte[] byte_0)
	{
		GClass934 result;
		try
		{
			using (MemoryStream memoryStream = new MemoryStream(byte_0))
			{
				GClass1288 gclass = new GClass1288(memoryStream);
				GClass934 gclass2 = GClass941.Create((GEnum149)gclass.ReadByte(), null, null, false);
				gclass2.method_15(gclass);
				if ((gclass2.gclass615_0 & GEnum148.Target) > GEnum148.None)
				{
					gclass2 = new GClass936(gclass2);
				}
				gclass2.method_14(gclass, true);
				result = gclass2;
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "copying a score", GEnum206.Runtime);
			result = null;
		}
		return result;
	}

	// Token: 0x06003303 RID: 13059 RVA: 0x00150860 File Offset: 0x0014EA60
	internal static int smethod_26(List<GClass934> list_0)
	{
		GClass928.smethod_3();
		int num = 0;
		object obj = GClass928.object_0;
		lock (obj)
		{
			foreach (GClass934 gclass in list_0)
			{
				bool flag2;
				List<GClass934> list;
				if ((flag2 = (GClass1507.smethod_7(gclass.string_0) != null)) && GClass928.dictionary_0.TryGetValue(gclass.string_0, out list))
				{
					List<GClass934> list2;
					if (GClass928.dictionary_1.TryGetValue(gclass.string_0, out list2))
					{
						using (List<GClass934>.Enumerator enumerator2 = list.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								GClass934 item = enumerator2.Current;
								int num2 = list2.BinarySearch(item);
								list2.Insert((num2 < 0) ? (~num2) : num2, item);
							}
							goto IL_D9;
						}
						goto IL_C6;
					}
					goto IL_C6;
					IL_D9:
					GClass928.dictionary_0.Remove(gclass.string_0);
					goto IL_EB;
					IL_C6:
					GClass928.dictionary_1[gclass.string_0] = list;
					goto IL_D9;
				}
				IL_EB:
				Dictionary<string, List<GClass934>> dictionary = (GClass928.dictionary_1.ContainsKey(gclass.string_0) || flag2) ? GClass928.dictionary_1 : GClass928.dictionary_0;
				List<GClass934> list3;
				if (!dictionary.TryGetValue(gclass.string_0, out list3))
				{
					list3 = (dictionary[gclass.string_0] = new List<GClass934>());
				}
				string checksum = gclass.method_3();
				if (!list3.Exists((GClass934 gclass934_0) => gclass934_0.method_3() == checksum))
				{
					int num3 = list3.BinarySearch(gclass);
					list3.Insert((num3 < 0) ? (~num3) : num3, gclass);
					num++;
				}
			}
			if (num > 0)
			{
				GClass928.bool_0 = true;
			}
		}
		if (num > 0)
		{
			GClass928.smethod_16(true);
			Class62.smethod_6();
		}
		return num;
	}

	// Token: 0x040025C4 RID: 9668
	private static readonly Dictionary<string, List<GClass934>> dictionary_0 = new Dictionary<string, List<GClass934>>();

	// Token: 0x040025C5 RID: 9669
	private static readonly object object_0 = new object();

	// Token: 0x040025C6 RID: 9670
	private static int int_0;

	// Token: 0x040025C7 RID: 9671
	internal static Dictionary<string, List<GClass934>> dictionary_1;

	// Token: 0x040025C8 RID: 9672
	internal static bool bool_0;

	// Token: 0x040025C9 RID: 9673
	private static readonly object object_1 = new object();

	// Token: 0x020006A7 RID: 1703
	[Attribute2]
	public sealed class GClass929
	{
		// Token: 0x040025CA RID: 9674
		public GEnum149 genum149_0;
	}

	// Token: 0x020006A8 RID: 1704
	[Attribute2]
	[Serializable]
	public sealed class GClass930
	{
		// Token: 0x06003307 RID: 13063 RVA: 0x00150A7C File Offset: 0x0014EC7C
		internal void method_0(GClass1288 gclass1288_0)
		{
			GClass928.int_0 = gclass1288_0.ReadInt32();
			int num = gclass1288_0.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				string text = gclass1288_0.ReadString();
				int num2 = gclass1288_0.ReadInt32();
				List<GClass934> list = new List<GClass934>(num2);
				for (int j = 0; j < num2; j++)
				{
					GClass934 gclass = GClass941.Create((GEnum149)gclass1288_0.ReadByte(), null, null, false);
					gclass.method_15(gclass1288_0);
					if ((gclass.gclass615_0 & GEnum148.Target) > GEnum148.None)
					{
						gclass = new GClass936(gclass);
					}
					gclass.method_14(gclass1288_0, GClass928.int_0 >= 20140721);
					list.Add(gclass);
				}
				if (GClass1507.smethod_7(text) != null)
				{
					GClass928.dictionary_1.Add(text, list);
				}
				else
				{
					GClass928.dictionary_0[text] = list;
				}
			}
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x00026210 File Offset: 0x00024410
		internal void method_1(object sender, EventArgs e)
		{
			GClass1233.smethod_3(GClass1311.smethod_0(GEnum116.ScoreManager_DontHaveBeatmap));
		}

		// Token: 0x040025CB RID: 9675
		public static readonly GClass928.GClass930 instance = new GClass928.GClass930();

		// Token: 0x040025CC RID: 9676
		public static GClass1482.GDelegate120 databaseReadHandler;

		// Token: 0x040025CD RID: 9677
		public static EventHandler eventHandler;
	}

	// Token: 0x020006A9 RID: 1705
	[Attribute2]
	public sealed class GClass931
	{
		// Token: 0x040025CE RID: 9678
		public string string_0;
	}

	// Token: 0x020006AA RID: 1706
	[Attribute2]
	public sealed class GClass932
	{
		// Token: 0x0600330C RID: 13068 RVA: 0x0002622D File Offset: 0x0002442D
		internal bool method_0(GClass934 gclass934_0)
		{
			return gclass934_0.method_3() == this.string_0;
		}

		// Token: 0x040025CF RID: 9679
		public string string_0;
	}

	// Token: 0x020006AB RID: 1707
	[Attribute2]
	public sealed class GClass933
	{
		// Token: 0x0600330E RID: 13070 RVA: 0x00150B50 File Offset: 0x0014ED50
		internal void method_0(GClass1289 gclass1289_0)
		{
			gclass1289_0.Write(GClass526.int_1);
			gclass1289_0.Write(this.dictionary_0.Count);
			foreach (KeyValuePair<string, List<GClass934>> keyValuePair in this.dictionary_0)
			{
				gclass1289_0.Write(keyValuePair.Key);
				gclass1289_0.Write(keyValuePair.Value.Count);
				foreach (GClass934 gclass in keyValuePair.Value)
				{
					gclass.method_16(gclass1289_0, false);
				}
			}
		}

		// Token: 0x040025D0 RID: 9680
		public Dictionary<string, List<GClass934>> dictionary_0;
	}
}
