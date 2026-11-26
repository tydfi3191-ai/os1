using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x02000B5A RID: 2906
public sealed class GClass1496
{
	// Token: 0x0600501D RID: 20509 RVA: 0x00037C0B File Offset: 0x00035E0B
	internal static SortedDictionary<string, List<string>> smethod_0()
	{
		if (GClass1496.sortedDictionary_0 == null)
		{
			GClass1496.smethod_4();
		}
		return GClass1496.sortedDictionary_0;
	}

	// Token: 0x0600501E RID: 20510 RVA: 0x00037C1E File Offset: 0x00035E1E
	internal static string smethod_1()
	{
		return GClass515.smethod_0("collection.db");
	}

	// Token: 0x0600501F RID: 20511 RVA: 0x001FF914 File Offset: 0x001FDB14
	internal static List<string> smethod_2(string string_0)
	{
		if (GClass1496.smethod_0() == null || string_0 == null)
		{
			return null;
		}
		List<string> result;
		if (!GClass1496.smethod_0().TryGetValue(string_0, out result))
		{
			return null;
		}
		return result;
	}

	// Token: 0x06005020 RID: 20512 RVA: 0x001FF940 File Offset: 0x001FDB40
	internal static List<string> smethod_3(string string_0)
	{
		if (GClass1496.smethod_0() != null && string_0 != null)
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<string, List<string>> keyValuePair in GClass1496.smethod_0())
			{
				if (keyValuePair.Value.IndexOf(string_0) >= 0)
				{
					list.Add(keyValuePair.Key);
				}
			}
			return list;
		}
		return null;
	}

	// Token: 0x06005021 RID: 20513 RVA: 0x00037C2A File Offset: 0x00035E2A
	internal static void smethod_4()
	{
		if (GClass1496.sortedDictionary_0 == null)
		{
			if (GClass1507.list_0 == null)
			{
				GClass1507.smethod_32(false);
			}
			GClass1496.sortedDictionary_0 = new SortedDictionary<string, List<string>>();
			GClass1496.smethod_6();
			GClass1496.smethod_5();
			if (!File.Exists(GClass1496.smethod_1()))
			{
				GClass1496.Save(true);
			}
		}
	}

	// Token: 0x06005022 RID: 20514 RVA: 0x001FF9BC File Offset: 0x001FDBBC
	private static void smethod_5()
	{
		string text = GClass515.smethod_23("collection.db");
		if (text != null && !string.Equals(Path.GetFullPath(text), Path.GetFullPath(GClass1496.smethod_1()), StringComparison.OrdinalIgnoreCase))
		{
			try
			{
				int num = 0;
				using (Stream stream = File.Open(text, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Write | FileShare.Delete))
				{
					GClass1288 gclass = new GClass1288(stream);
					gclass.ReadInt32();
					int num2 = gclass.ReadInt32();
					for (int i = 0; i < num2; i++)
					{
						string key = gclass.ReadString();
						int num3 = gclass.ReadInt32();
						List<string> list;
						if (!GClass1496.sortedDictionary_0.TryGetValue(key, out list))
						{
							list = (GClass1496.sortedDictionary_0[key] = new List<string>());
							num++;
						}
						HashSet<string> hashSet = new HashSet<string>(list);
						for (int j = 0; j < num3; j++)
						{
							string item = gclass.ReadString();
							if (hashSet.Add(item))
							{
								list.Add(item);
								num++;
							}
						}
					}
				}
				if (num > 0)
				{
					GClass1496.bool_0 = true;
				}
				GClass515.smethod_25("collection.db");
			}
			catch (Exception exception_)
			{
				GClass1479.smethod_3(exception_, "reading osu!'s collection.db", GEnum206.Runtime);
			}
			return;
		}
	}

	// Token: 0x06005023 RID: 20515 RVA: 0x00037C66 File Offset: 0x00035E66
	private static void smethod_6()
	{
		GClass1482.smethod_0(GClass1496.smethod_1(), new GClass1482.GDelegate120(GClass1496.GClass1497.instance.method_0), null, delegate
		{
			SortedDictionary<string, List<string>> sortedDictionary = GClass1496.sortedDictionary_0;
			if (sortedDictionary == null)
			{
				return;
			}
			sortedDictionary.Clear();
		});
	}

	// Token: 0x06005024 RID: 20516 RVA: 0x00037CA3 File Offset: 0x00035EA3
	internal static bool smethod_7(string string_0)
	{
		if (!GClass1496.sortedDictionary_0.ContainsKey(string_0))
		{
			GClass1496.sortedDictionary_0.Add(string_0, new List<string>());
			GClass1496.bool_0 = true;
			return true;
		}
		return false;
	}

	// Token: 0x06005025 RID: 20517 RVA: 0x001FFAE8 File Offset: 0x001FDCE8
	internal static bool smethod_8(string string_0, string string_1)
	{
		GClass1496.smethod_4();
		List<string> list = GClass1496.sortedDictionary_0.ContainsKey(string_0) ? GClass1496.sortedDictionary_0[string_0] : (GClass1496.sortedDictionary_0[string_0] = new List<string>());
		if (list.Contains(string_1))
		{
			return false;
		}
		list.Add(string_1);
		GClass1496.bool_0 = true;
		return true;
	}

	// Token: 0x06005026 RID: 20518 RVA: 0x001FFB44 File Offset: 0x001FDD44
	internal static void Save(bool bool_1)
	{
		GClass1496.GClass1498 gclass = new GClass1496.GClass1498();
		if (GClass1496.sortedDictionary_0 != null && (bool_1 || GClass1496.bool_0))
		{
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>(GClass1496.sortedDictionary_0.Count);
			foreach (KeyValuePair<string, List<string>> keyValuePair in GClass1496.sortedDictionary_0)
			{
				dictionary.Add(keyValuePair.Key, new List<string>(keyValuePair.Value));
			}
			gclass.dictionary_0 = dictionary;
			GClass1496.bool_0 = false;
			if (!GClass1482.smethod_3(GClass1496.smethod_1(), new GClass1482.GDelegate121(gclass.method_0)))
			{
				GClass1496.bool_0 = true;
			}
		}
	}

	// Token: 0x06005027 RID: 20519 RVA: 0x00037CCB File Offset: 0x00035ECB
	internal static void smethod_9(string string_0)
	{
		GClass1496.sortedDictionary_0.Remove(string_0);
		GClass1496.bool_0 = true;
	}

	// Token: 0x06005028 RID: 20520 RVA: 0x00037CDF File Offset: 0x00035EDF
	internal static bool smethod_10(string string_0, string string_1)
	{
		GClass1496.bool_0 = true;
		return GClass1496.sortedDictionary_0.ContainsKey(string_0) && GClass1496.sortedDictionary_0[string_0].Remove(string_1);
	}

	// Token: 0x04003CA8 RID: 15528
	private static int int_0;

	// Token: 0x04003CA9 RID: 15529
	private static SortedDictionary<string, List<string>> sortedDictionary_0;

	// Token: 0x04003CAA RID: 15530
	private static bool bool_0;

	// Token: 0x02000B5B RID: 2907
	[Serializable]
	public sealed class GClass1497
	{
		// Token: 0x0600502A RID: 20522 RVA: 0x001FFC04 File Offset: 0x001FDE04
		internal void method_0(GClass1288 gclass1288_0)
		{
			GClass1496.int_0 = gclass1288_0.ReadInt32();
			int num = gclass1288_0.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				string key = gclass1288_0.ReadString();
				int num2 = gclass1288_0.ReadInt32();
				List<string> list = new List<string>(num2);
				for (int j = 0; j < num2; j++)
				{
					list.Add(gclass1288_0.ReadString());
				}
				GClass1496.sortedDictionary_0.Add(key, list);
			}
		}

		// Token: 0x04003CAB RID: 15531
		public static readonly GClass1496.GClass1497 instance = new GClass1496.GClass1497();

		// Token: 0x04003CAC RID: 15532
		public static GClass1482.GDelegate120 databaseReadHandler;
	}

	// Token: 0x02000B5C RID: 2908
	public sealed class GClass1498
	{
		// Token: 0x0600502D RID: 20525 RVA: 0x001FFC70 File Offset: 0x001FDE70
		internal void method_0(GClass1289 gclass1289_0)
		{
			gclass1289_0.Write(GClass526.int_1);
			gclass1289_0.Write(this.dictionary_0.Count);
			foreach (KeyValuePair<string, List<string>> keyValuePair in this.dictionary_0)
			{
				gclass1289_0.Write(keyValuePair.Key);
				gclass1289_0.Write(keyValuePair.Value.Count);
				foreach (string value in keyValuePair.Value)
				{
					gclass1289_0.Write(value);
				}
			}
		}

		// Token: 0x04003CAD RID: 15533
		public Dictionary<string, List<string>> dictionary_0;
	}
}
