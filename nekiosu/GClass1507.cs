using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000B70 RID: 2928
public static class GClass1507
{
	// Token: 0x060050BD RID: 20669 RVA: 0x00038252 File Offset: 0x00036452
	internal static string smethod_0()
	{
		return Path.Combine(GClass1507.string_0, "Failed");
	}

	// Token: 0x060050BE RID: 20670 RVA: 0x0020504C File Offset: 0x0020324C
	internal static void smethod_1(GClass1507.GDelegate123 gdelegate123_1)
	{
		GClass1507.GDelegate123 gdelegate = GClass1507.gdelegate123_0;
		GClass1507.GDelegate123 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1507.GDelegate123 value = (GClass1507.GDelegate123)Delegate.Combine(gdelegate2, gdelegate123_1);
			gdelegate = Interlocked.CompareExchange<GClass1507.GDelegate123>(ref GClass1507.gdelegate123_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060050BF RID: 20671 RVA: 0x00205080 File Offset: 0x00203280
	internal static void smethod_2(GClass1507.GDelegate123 gdelegate123_1)
	{
		GClass1507.GDelegate123 gdelegate = GClass1507.gdelegate123_0;
		GClass1507.GDelegate123 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GClass1507.GDelegate123 value = (GClass1507.GDelegate123)Delegate.Remove(gdelegate2, gdelegate123_1);
			gdelegate = Interlocked.CompareExchange<GClass1507.GDelegate123>(ref GClass1507.gdelegate123_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060050C0 RID: 20672 RVA: 0x00038263 File Offset: 0x00036463
	private static string smethod_3()
	{
		return GClass515.smethod_0("osu!.db");
	}

	// Token: 0x060050C1 RID: 20673 RVA: 0x0003826F File Offset: 0x0003646F
	internal static GClass1051 smethod_4()
	{
		return GClass1507.gclass1051_1;
	}

	// Token: 0x060050C2 RID: 20674 RVA: 0x00038276 File Offset: 0x00036476
	internal static void SetCurrentBeatmap(GClass1051 gclass1051_2)
	{
		if (GClass1507.gclass1051_1 != gclass1051_2)
		{
			if (GClass1507.gclass1051_1 != null)
			{
				GClass1507.gclass1051_1.method_61();
				GClass1422.smethod_7(true);
			}
			GClass1507.gclass1051_1 = gclass1051_2;
		}
	}

	// Token: 0x060050C3 RID: 20675 RVA: 0x002050B4 File Offset: 0x002032B4
	internal static bool smethod_5(string string_2, bool bool_5)
	{
		GClass1051 gclass = GClass1507.smethod_6(string_2);
		if (bool_5 || gclass != null)
		{
			GClass1507.SetCurrentBeatmap(gclass);
		}
		return gclass != null;
	}

	// Token: 0x060050C4 RID: 20676 RVA: 0x002050D8 File Offset: 0x002032D8
	internal static GClass1051 smethod_6(string string_2)
	{
		GClass1051 item = new GClass1051
		{
			string_16 = string_2
		};
		int num = GClass1507.list_0.BinarySearch(item);
		if (num >= 0)
		{
			return GClass1507.list_0[num];
		}
		return null;
	}

	// Token: 0x060050C5 RID: 20677 RVA: 0x00205110 File Offset: 0x00203310
	internal static GClass1051 smethod_7(string string_2)
	{
		if (string_2 == null)
		{
			return null;
		}
		object obj = GClass1507.object_0;
		GClass1051 result;
		lock (obj)
		{
			GClass1051 gclass;
			result = ((GClass1507.dictionary_0 == null || !GClass1507.dictionary_0.TryGetValue(string_2, out gclass)) ? null : gclass);
		}
		return result;
	}

	// Token: 0x060050C6 RID: 20678 RVA: 0x0020516C File Offset: 0x0020336C
	private static GClass1506 smethod_8(string string_2, bool bool_5)
	{
		if (string_2.EndsWith(".osz") && File.Exists(string_2))
		{
			string_2 = Path.GetDirectoryName(string_2);
		}
		if (string_2.StartsWith(GClass1507.string_0))
		{
			string_2 = string_2.Replace(GClass1507.string_0, string.Empty).TrimStart(new char[]
			{
				'\\'
			});
		}
		string_2 = GClass605.smethod_16(string_2).TrimStart(new char[]
		{
			Path.DirectorySeparatorChar
		});
		GClass1506 gclass = GClass1507.gclass1506_0;
		if (string_2.Length == 0)
		{
			return gclass;
		}
		string[] array = string_2.Split(new char[]
		{
			Path.DirectorySeparatorChar
		});
		if (bool_5 && array.Length < 2)
		{
			GClass1506 gclass2 = new GClass1506(Path.Combine(GClass1507.string_0, string_2), gclass);
			gclass.list_1.Add(gclass2);
			return gclass2;
		}
		string a = array[array.Length - 1];
		if (!(a == "Failed") && !(a == "SubmissionCache"))
		{
			string text = GClass1507.string_0;
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				GClass1507.GClass1511 folderNameMatcher = new GClass1507.GClass1511();
				folderNameMatcher.string_0 = array2[i];
				GClass1506 gclass3 = gclass.list_1.Find((GClass1506 gclass1506_0) => gclass1506_0.string_0 == folderNameMatcher.string_0);
				text = Path.Combine(text, folderNameMatcher.string_0);
				if (gclass3 == null)
				{
					gclass.list_1.Add(gclass3 = new GClass1506(text, gclass));
				}
				gclass = gclass3;
			}
			return gclass;
		}
		return null;
	}

	// Token: 0x060050C7 RID: 20679 RVA: 0x002052E8 File Offset: 0x002034E8
	private static void smethod_9(GClass1506 gclass1506_1)
	{
		if (gclass1506_1.list_0.Count > 0)
		{
			gclass1506_1.list_0.ForEach(delegate(GClass1051 gclass1051_0)
			{
				GClass1507.smethod_11(gclass1051_0);
			});
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (GClass1051 gclass in gclass1506_1.list_0)
			{
				dictionary[gclass.method_42()] = 1;
				if (!gclass.method_40())
				{
					GClass1507.int_2--;
				}
			}
			gclass1506_1.list_0.Clear();
			GClass1507.int_3 -= dictionary.Count;
		}
		if (gclass1506_1.list_1.Count > 0 && gclass1506_1.string_1 != GClass1507.string_0)
		{
			List<GClass1506> list = gclass1506_1.list_1;
			Action<GClass1506> action;
			if ((action = GClass1507.<>O.<0>__RemoveFolderBeatmaps) == null)
			{
				action = (GClass1507.<>O.<0>__RemoveFolderBeatmaps = new Action<GClass1506>(GClass1507.smethod_9));
			}
			list.ForEach(action);
		}
	}

	// Token: 0x060050C8 RID: 20680 RVA: 0x002053FC File Offset: 0x002035FC
	internal static void smethod_10()
	{
		Dictionary<string, GClass1051> dictionary = new Dictionary<string, GClass1051>();
		Dictionary<int, GClass1051> dictionary2 = new Dictionary<int, GClass1051>();
		foreach (GClass1051 gclass in GClass1507.list_0)
		{
			if (gclass.string_8 != null)
			{
				dictionary[gclass.string_8] = gclass;
			}
			if (gclass.int_2 > 0)
			{
				dictionary2[gclass.int_2] = gclass;
			}
		}
		object obj = GClass1507.object_0;
		lock (obj)
		{
			GClass1507.dictionary_0 = dictionary;
			GClass1507.dictionary_1 = dictionary2;
		}
	}

	// Token: 0x060050C9 RID: 20681 RVA: 0x002054B8 File Offset: 0x002036B8
	internal static bool smethod_11(GClass1051 gclass1051_2)
	{
		if (!GClass1507.list_0.Remove(gclass1051_2))
		{
			return false;
		}
		object obj = GClass1507.object_0;
		lock (obj)
		{
			if (gclass1051_2.string_8 != null)
			{
				GClass1507.dictionary_0.Remove(gclass1051_2.string_8);
			}
			if (gclass1051_2.int_2 > 0)
			{
				GClass1507.dictionary_1.Remove(gclass1051_2.int_2);
			}
		}
		return true;
	}

	// Token: 0x060050CA RID: 20682 RVA: 0x00205534 File Offset: 0x00203734
	internal static void smethod_12()
	{
		GClass1507.GClass1509 gclass = new GClass1507.GClass1509();
		if ((!GClass1187.bool_6 || GClass1187.bool_7) && !GClass1187.bool_8)
		{
			for (int i = 1; i <= 6; i++)
			{
				try
				{
					gclass.list_0 = new List<GClass1051>(GClass1507.list_0);
					if (GClass1482.smethod_3(GClass1507.smethod_3(), new GClass1482.GDelegate121(gclass.method_0)))
					{
						return;
					}
				}
				catch (Exception exception_)
				{
					GClass1479.smethod_3(exception_, "beatmap database save, attempt " + i.ToString(), GEnum206.Runtime);
				}
				Thread.Sleep(150);
			}
			GClass1479.smethod_4("The beatmap database could not be saved; beatmaps added this session are found again by the folder check at the next start.", GEnum206.Runtime, (GEnum245)3);
		}
	}

	// Token: 0x060050CB RID: 20683 RVA: 0x002055D4 File Offset: 0x002037D4
	private static void smethod_13()
	{
		string path = GClass1507.smethod_3();
		bool flag = File.Exists(path) || File.Exists(GClass605.smethod_30(path));
		if (!GClass1482.smethod_0(path, new GClass1482.GDelegate120(GClass1507.GClass1508.instance.method_0), null, delegate
		{
			GClass1507.list_0 = null;
		}) && flag)
		{
			GClass1507.list_0 = null;
			string text = GClass515.smethod_24("osu!.db");
			if (text != null && GClass1482.smethod_1(text, new GClass1482.GDelegate120(GClass1507.GClass1508.instance.method_0)))
			{
				GClass1479.smethod_4("The beatmap database was damaged; it was rebuilt from osu!'s osu!.db.", GEnum206.Runtime, (GEnum245)2);
			}
			else
			{
				GClass1507.list_0 = null;
				GClass1507.GClass1508.instance.method_1();
			}
		}
		GClass1507.smethod_14();
	}

	// Token: 0x060050CC RID: 20684 RVA: 0x0020568C File Offset: 0x0020388C
	private static void smethod_14()
	{
		if (GClass1507.list_0 == null)
		{
			GClass1507.list_0 = new List<GClass1051>();
			GClass1507.int_0 = GClass526.int_1;
			return;
		}
		GClass1507.bool_1 = true;
		int num = GClass1507.list_0.RemoveAll(new Predicate<GClass1051>(GClass1507.GClass1508.instance.method_2));
		if (num > 0)
		{
			GClass1479.smethod_4(string.Format("{0} beatmaps were ignored due to having a null or invalid ContainingFolder. this should NEVER be the case.", num), GEnum206.Runtime, (GEnum245)3);
		}
		GClass1507.gclass1506_0.list_0.AddRange(GClass1507.list_0.FindAll(new Predicate<GClass1051>(GClass1507.GClass1508.instance.method_3)));
		Dictionary<string, GClass1506> dictionary = new Dictionary<string, GClass1506>();
		foreach (GClass1051 gclass in GClass1507.list_0)
		{
			GClass1506 gclass2;
			if (!dictionary.TryGetValue(gclass.method_42(), out gclass2))
			{
				gclass2 = GClass1507.smethod_8(gclass.method_42(), true);
				dictionary.Add(gclass.method_42(), gclass2);
			}
			gclass2.list_0.Add(gclass);
		}
		GClass1507.int_2 = GClass1507.list_0.FindAll(new Predicate<GClass1051>(GClass1507.GClass1508.instance.method_4)).Count;
	}

	// Token: 0x060050CD RID: 20685 RVA: 0x002057BC File Offset: 0x002039BC
	internal static int smethod_15(GClass1051 gclass1051_2)
	{
		int num = GClass1507.list_0.BinarySearch(gclass1051_2);
		if (num >= 0)
		{
			if (GClass1507.list_0[num].bool_10 == gclass1051_2.bool_10)
			{
				return num;
			}
			GClass1507.list_0.Insert(num, gclass1051_2);
		}
		else
		{
			GClass1507.list_0.Insert(~num, gclass1051_2);
		}
		object obj = GClass1507.object_0;
		lock (obj)
		{
			if (gclass1051_2.string_8 != null)
			{
				GClass1507.dictionary_0[gclass1051_2.string_8] = gclass1051_2;
			}
			if (gclass1051_2.int_2 > 0)
			{
				GClass1507.dictionary_1[gclass1051_2.int_2] = gclass1051_2;
			}
		}
		return -1;
	}

	// Token: 0x060050CE RID: 20686 RVA: 0x00205870 File Offset: 0x00203A70
	public static GClass1051 smethod_16(int int_5)
	{
		if (int_5 <= 0)
		{
			return null;
		}
		object obj = GClass1507.object_0;
		GClass1051 result;
		lock (obj)
		{
			GClass1051 gclass;
			result = ((GClass1507.dictionary_1 == null || !GClass1507.dictionary_1.TryGetValue(int_5, out gclass)) ? null : gclass);
		}
		return result;
	}

	// Token: 0x060050CF RID: 20687 RVA: 0x002058CC File Offset: 0x00203ACC
	public static GClass1051 smethod_17(int int_5)
	{
		GClass1507.GClass1513 setIdMatcher = new GClass1507.GClass1513();
		setIdMatcher.int_0 = int_5;
		if (setIdMatcher.int_0 <= 0)
		{
			return null;
		}
		return GClass1507.list_0.Find((GClass1051 gclass1051_0) => gclass1051_0.int_3 == setIdMatcher.int_0);
	}

	// Token: 0x060050D0 RID: 20688 RVA: 0x0020591C File Offset: 0x00203B1C
	public static void smethod_18(GClass1051 gclass1051_2, bool bool_5)
	{
		GClass1507.GClass1512 gclass = new GClass1507.GClass1512();
		gclass.gclass1051_0 = gclass1051_2;
		GClass1507.fileSystemWatcher_0.EnableRaisingEvents = false;
		GClass1519.smethod_102();
		if (bool_5)
		{
			if (gclass.gclass1051_0.bool_4 && !gclass.gclass1051_0.method_42().EndsWith(GClass1507.string_0) && !gclass.gclass1051_0.bool_10)
			{
				try
				{
					GClass1515.smethod_1(gclass.gclass1051_0.method_42());
					GClass1507.int_1--;
					goto IL_12A;
				}
				catch (Exception)
				{
					goto IL_12A;
				}
			}
			try
			{
				if (gclass.gclass1051_0.bool_10)
				{
					GClass1519.smethod_4();
					GClass1519.smethod_102();
					GClass1325.smethod_2(gclass.gclass1051_0.method_53());
					GClass1515.smethod_1(gclass.gclass1051_0.method_42());
					GClass1507.int_1--;
				}
				else if (!gclass.gclass1051_0.method_42().EndsWith(GClass1507.string_0))
				{
					GClass1515.smethod_1(gclass.gclass1051_0.method_42());
					GClass1507.int_1--;
				}
				else
				{
					gclass.gclass1051_0.method_49(gclass.gclass1051_0.string_6);
				}
				goto IL_12A;
			}
			catch
			{
				goto IL_12A;
			}
		}
		gclass.gclass1051_0.method_49(GClass1507.smethod_4().string_16);
		IL_12A:
		List<GClass1051> list;
		if (!bool_5)
		{
			(list = new List<GClass1051>()).Add(GClass1507.smethod_4());
		}
		else
		{
			list = GClass1507.list_0.FindAll(new Predicate<GClass1051>(gclass.method_0));
		}
		List<GClass1051> list2 = list;
		foreach (GClass1051 gclass2 in list2)
		{
			GClass1507.smethod_11(gclass2);
			GClass1507.gclass1506_0.list_0.Remove(gclass2);
		}
		GClass1507.fileSystemWatcher_0.EnableRaisingEvents = true;
		if (GClass1507.gdelegate123_0 != null && list2.Count > 0)
		{
			GClass1507.gdelegate123_0(null, list2);
		}
	}

	// Token: 0x060050D1 RID: 20689 RVA: 0x00205B14 File Offset: 0x00203D14
	public static void smethod_19(Action<string> action_1)
	{
		Action<string> action = GClass1507.action_0;
		Action<string> action2;
		do
		{
			action2 = action;
			Action<string> value = (Action<string>)Delegate.Combine(action2, action_1);
			action = Interlocked.CompareExchange<Action<string>>(ref GClass1507.action_0, value, action2);
		}
		while (action != action2);
	}

	// Token: 0x060050D2 RID: 20690 RVA: 0x0003829D File Offset: 0x0003649D
	private static void smethod_20(string string_2)
	{
		Action<string> action = GClass1507.action_0;
		if (action == null)
		{
			return;
		}
		action(string_2);
	}

	// Token: 0x060050D3 RID: 20691 RVA: 0x00205B48 File Offset: 0x00203D48
	internal static void smethod_21()
	{
		GClass1507.list_0.Clear();
		object obj = GClass1507.object_0;
		lock (obj)
		{
			GClass1507.dictionary_0.Clear();
			GClass1507.dictionary_1.Clear();
		}
	}

	// Token: 0x060050D4 RID: 20692 RVA: 0x000382AF File Offset: 0x000364AF
	internal static void smethod_22()
	{
		GClass1507.action_0 = null;
	}

	// Token: 0x060050D5 RID: 20693 RVA: 0x000382B7 File Offset: 0x000364B7
	internal static void LoadTrackFor(GClass1051 gclass1051_2)
	{
		if (gclass1051_2 != null)
		{
			GClass1507.SetCurrentBeatmap(gclass1051_2);
			GClass1519.smethod_98(GClass1507.smethod_4(), false, false, true, false);
			GClass1519.Pause();
		}
	}

	// Token: 0x060050D6 RID: 20694 RVA: 0x000382D6 File Offset: 0x000364D6
	public static void smethod_23(string string_2)
	{
		if (!GClass1507.list_1.Contains(string_2))
		{
			GClass1507.list_1.Add(string_2);
		}
	}

	// Token: 0x060050D7 RID: 20695 RVA: 0x00205BA0 File Offset: 0x00203DA0
	public static void smethod_24(GDelegate130 gdelegate130_1)
	{
		GDelegate130 gdelegate = GClass1507.gdelegate130_0;
		GDelegate130 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate130 value = (GDelegate130)Delegate.Combine(gdelegate2, gdelegate130_1);
			gdelegate = Interlocked.CompareExchange<GDelegate130>(ref GClass1507.gdelegate130_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060050D8 RID: 20696 RVA: 0x000382F0 File Offset: 0x000364F0
	private static void smethod_25()
	{
		GDelegate130 gdelegate = GClass1507.gdelegate130_0;
		if (gdelegate != null)
		{
			gdelegate();
		}
		GClass1507.gdelegate130_0 = null;
	}

	// Token: 0x060050D9 RID: 20697 RVA: 0x00205BD4 File Offset: 0x00203DD4
	public static void smethod_26()
	{
		if (!GClass1507.bool_3 && GClass1187.smethod_6())
		{
			GClass1507.bool_3 = true;
			GClass1233.smethod_1("Loading online favourites...", 1000, (GEnum197)0);
			GClass1298 gclass = new GClass1298(string.Format(GClass1285.smethod_22(), GClass1486.gclass1494_23, GClass1486.gclass1276_0.method_0(GEnum180.Hashed)), Array.Empty<object>());
			gclass.method_8(new GClass1298.GDelegate105(GClass1507.GClass1508.instance.method_5));
			gclass.Start();
		}
	}

	// Token: 0x060050DA RID: 20698 RVA: 0x00205C44 File Offset: 0x00203E44
	internal static bool smethod_27(bool bool_5)
	{
		if (GClass1507.list_0 != null && GClass1507.list_0.Count != 0 && !bool_5)
		{
			return false;
		}
		object obj = GClass1507.object_0;
		lock (obj)
		{
			GClass1507.dictionary_0 = new Dictionary<string, GClass1051>();
			GClass1507.dictionary_1 = new Dictionary<int, GClass1051>();
		}
		GClass1507.bool_1 = false;
		GClass1507.gclass1506_0 = new GClass1506(GClass1507.string_0, null);
		GClass1507.smethod_13();
		if (bool_5)
		{
			GClass1507.smethod_29();
		}
		else
		{
			GClass1507.bool_4 = true;
		}
		GClass1507.smethod_30();
		return true;
	}

	// Token: 0x060050DB RID: 20699 RVA: 0x00038308 File Offset: 0x00036508
	internal static void smethod_28()
	{
		if (!GClass1507.bool_4)
		{
			return;
		}
		GClass1507.bool_4 = false;
		GClass1507.smethod_29();
	}

	// Token: 0x060050DC RID: 20700 RVA: 0x00205CDC File Offset: 0x00203EDC
	private static void smethod_29()
	{
		try
		{
			if (GClass1507.list_0 != null && Directory.Exists(GClass1507.string_0))
			{
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				foreach (GClass1051 gclass in GClass1507.list_0.ToArray())
				{
					if (gclass != null)
					{
						if (!string.IsNullOrEmpty(gclass.string_16))
						{
							hashSet2.Add(gclass.string_16);
						}
						if (!string.IsNullOrEmpty(gclass.string_11))
						{
							int num = gclass.string_11.IndexOfAny(new char[]
							{
								'\\',
								'/'
							});
							hashSet.Add((num > 0) ? gclass.string_11.Substring(0, num) : gclass.string_11);
						}
					}
				}
				List<string> obj = GClass1507.list_1;
				HashSet<string> hashSet3;
				lock (obj)
				{
					hashSet3 = new HashSet<string>(GClass1507.list_1);
				}
				List<string> list = new List<string>();
				int num2 = 0;
				foreach (string text in Directory.GetDirectories(GClass1507.string_0))
				{
					if (!hashSet.Contains(Path.GetFileName(text)) && !hashSet3.Contains(text))
					{
						bool flag2 = false;
						bool flag3 = false;
						foreach (string path in Directory.EnumerateFiles(text, "*.osu", SearchOption.AllDirectories))
						{
							flag2 = true;
							if (!hashSet2.Contains(Path.GetFileName(path)))
							{
								flag3 = true;
								break;
							}
						}
						if (flag3)
						{
							list.Add(text);
						}
						else if (flag2)
						{
							num2++;
						}
					}
				}
				obj = GClass1507.list_1;
				lock (obj)
				{
					foreach (string item in list)
					{
						if (!GClass1507.list_1.Contains(item))
						{
							GClass1507.list_1.Add(item);
						}
					}
				}
				if (num2 > 0)
				{
					GClass1479.smethod_4(num2.ToString() + " song folder(s) only hold beatmaps that are in the database from another folder (the same map twice); they are not loaded again.", GEnum206.Runtime, (GEnum245)1);
				}
				if (list.Count > 0)
				{
					int i = list.Count;
					GClass1479.smethod_4(i.ToString() + " song folder(s) are missing from the beatmap database and will be loaded.", GEnum206.Runtime, (GEnum245)2);
					GClass571.smethod_1(true);
				}
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "check for song folders missing from the database", GEnum206.Runtime);
		}
	}

	// Token: 0x060050DD RID: 20701 RVA: 0x00205FD8 File Offset: 0x002041D8
	private static void smethod_30()
	{
		if (GClass1507.fileSystemWatcher_0 == null)
		{
			GClass1507.fileSystemWatcher_0 = new FileSystemWatcher(GClass1507.string_0)
			{
				IncludeSubdirectories = true
			};
			FileSystemWatcher fileSystemWatcher = GClass1507.fileSystemWatcher_0;
			FileSystemEventHandler value;
			if ((value = GClass1507.<>O.<1>__OnFileSystemChanged) == null)
			{
				value = (GClass1507.<>O.<1>__OnFileSystemChanged = new FileSystemEventHandler(GClass1507.smethod_33));
			}
			fileSystemWatcher.Created += value;
			FileSystemWatcher fileSystemWatcher2 = GClass1507.fileSystemWatcher_0;
			FileSystemEventHandler value2;
			if ((value2 = GClass1507.<>O.<1>__OnFileSystemChanged) == null)
			{
				value2 = (GClass1507.<>O.<1>__OnFileSystemChanged = new FileSystemEventHandler(GClass1507.smethod_33));
			}
			fileSystemWatcher2.Deleted += value2;
			FileSystemWatcher fileSystemWatcher3 = GClass1507.fileSystemWatcher_0;
			RenamedEventHandler value3;
			if ((value3 = GClass1507.<>O.<2>__OnFileSystemChanged) == null)
			{
				value3 = (GClass1507.<>O.<2>__OnFileSystemChanged = new RenamedEventHandler(GClass1507.smethod_33));
			}
			fileSystemWatcher3.Renamed += value3;
		}
		GClass1507.fileSystemWatcher_0.EnableRaisingEvents = true;
	}

	// Token: 0x060050DE RID: 20702 RVA: 0x00206080 File Offset: 0x00204280
	internal static void smethod_31(bool bool_5)
	{
		object obj = GClass1507.list_1.Count > 0 || GClass1507.list_2.Count > 0;
		GClass1479.smethod_5(string.Format("ChangedFolders: {0}\nChangedPackages: {1}", GClass1507.list_1.Count, GClass1507.list_2.Count), GEnum206.Runtime, (GEnum245)1);
		object obj2 = obj;
		if (obj2 != null)
		{
			GClass1507.smethod_20(GClass1311.smethod_0(GEnum116.BeatmapManager_LoadingNewFilesOnly));
			GClass1507.smethod_32(true);
		}
		if ((obj2 == 0 && bool_5) || GClass1507.list_0.Count == 0)
		{
			GClass1507.smethod_20(GClass1311.smethod_0(GEnum116.BeatmapManager_ReloadingDatabase));
			GClass1507.smethod_32(false);
		}
		GClass1507.list_1.Clear();
		GClass1507.list_2.Clear();
		GClass1507.list_3.Clear();
	}

	// Token: 0x060050DF RID: 20703 RVA: 0x00206138 File Offset: 0x00204338
	internal static void smethod_32(bool bool_5)
	{
		GClass1507.fileSystemWatcher_0.EnableRaisingEvents = false;
		if (!bool_5)
		{
			GClass1479.smethod_5("_______________ Full process initiated. _______________", GEnum206.Runtime, (GEnum245)1);
			GClass1507.list_0.ForEach(new Action<GClass1051>(GClass1507.GClass1508.instance.method_7));
			GClass1507.gclass1506_0.list_1.Clear();
			GClass1507.gclass1506_0.list_0.Clear();
			GClass1507.int_3 = 0;
			GClass1507.int_2 = 0;
			GClass1507.smethod_35(GClass1507.string_0);
			int num = GClass1507.list_0.RemoveAll((GClass1051 gclass1051_0) => gclass1051_0.bool_7);
			if (num > 0)
			{
				GClass1507.smethod_20(string.Format(GClass1311.smethod_0(GEnum116.BeatmapManager_RemoveMissingMaps), num));
			}
			GClass1507.smethod_10();
			GClass1507.smethod_20(string.Format(GClass1311.smethod_0(GEnum116.BeatmapManager_LoadedMaps), GClass1507.list_0.Count));
		}
		else
		{
			for (int i = 0; i < GClass1507.list_2.Count; i++)
			{
				GClass1507.GClass1510 gclass = new GClass1507.GClass1510();
				gclass.string_0 = GClass1507.list_2[i];
				if (!File.Exists(gclass.string_0))
				{
					GClass1479.smethod_4(gclass.string_0 + " could not be loaded. It no longer exists.", GEnum206.Runtime, (GEnum245)1);
					GClass1507.list_0.FindAll(new Predicate<GClass1051>(gclass.method_0)).ForEach(new Action<GClass1051>(GClass1507.GClass1508.instance.method_8));
				}
				else
				{
					GClass1506 gclass2 = GClass1507.smethod_8(Path.GetDirectoryName(gclass.string_0), false);
					if (gclass2 != null)
					{
						GClass1507.smethod_37(gclass.string_0, gclass2);
					}
				}
			}
			for (int j = 0; j < GClass1507.list_1.Count; j++)
			{
				string text = GClass1507.list_1[j];
				Class2.smethod_1(string.Concat(new string[]
				{
					"loading song folder ",
					(j + 1).ToString(),
					" of ",
					GClass1507.list_1.Count.ToString(),
					": ",
					Path.GetFileName(text)
				}));
				bool flag = Directory.Exists(text);
				if (!text.StartsWith(GClass1507.string_0))
				{
					GClass1507.smethod_32(false);
					return;
				}
				GClass1506 gclass3 = GClass1507.smethod_8(text, false);
				if (gclass3 != null)
				{
					GClass1507.smethod_9(gclass3);
					if (flag)
					{
						GClass1507.smethod_36(gclass3);
					}
					else
					{
						GClass1506 gclass4 = gclass3.gclass1506_0;
						if (gclass4 != null)
						{
							gclass4.list_1.Remove(gclass3);
						}
					}
				}
			}
		}
		if (GClass1507.smethod_4() != null && bool_5)
		{
			GClass1507.smethod_5(GClass1507.smethod_4().string_16, false);
		}
		GClass1507.bool_1 = true;
		GClass1507.fileSystemWatcher_0.EnableRaisingEvents = true;
	}

	// Token: 0x060050E0 RID: 20704 RVA: 0x002063DC File Offset: 0x002045DC
	private static void smethod_33(object sender, FileSystemEventArgs e)
	{
		string text = Directory.Exists(e.FullPath) ? Path.GetDirectoryName(e.FullPath.TrimEnd(new char[]
		{
			Path.DirectorySeparatorChar
		}) + Path.DirectorySeparatorChar.ToString()) : Path.GetDirectoryName(e.FullPath);
		if (text.Contains("_tmp"))
		{
			return;
		}
		if (text == GClass1507.string_0)
		{
			if (!GClass571.smethod_0())
			{
				GClass1507.smethod_34();
				return;
			}
		}
		else
		{
			if (e.FullPath.EndsWith(".osz2") && !GClass1507.list_2.Contains(e.FullPath))
			{
				if (!GClass571.smethod_0())
				{
					GClass1507.smethod_34();
				}
				GClass1507.list_2.Add(e.FullPath);
				return;
			}
			List<string> obj = GClass1507.list_1;
			bool flag2;
			lock (obj)
			{
				flag2 = !GClass1507.list_1.Contains(text);
			}
			if (flag2)
			{
				GClass1507.smethod_34();
				obj = GClass1507.list_1;
				lock (obj)
				{
					if (!GClass1507.list_1.Contains(text))
					{
						GClass1507.list_1.Add(text);
					}
				}
			}
		}
	}

	// Token: 0x060050E1 RID: 20705 RVA: 0x00206528 File Offset: 0x00204728
	private static void smethod_34()
	{
		GClass571.smethod_1(true);
		GEnum113 genum113_ = GClass1187.genum113_1;
		if (genum113_ - GEnum113.SelectEdit <= 1 || genum113_ - GEnum113.MatchSetup <= 1)
		{
			GClass1233.smethod_1(GClass1311.smethod_0(GEnum116.BeatmapManager_NewBeatmapDetected), 2000, (GEnum197)0);
		}
	}

	// Token: 0x060050E2 RID: 20706 RVA: 0x00038321 File Offset: 0x00036521
	internal static void smethod_35(string string_2)
	{
		GClass1507.smethod_36(GClass1507.smethod_8(string_2, false));
	}

	// Token: 0x060050E3 RID: 20707 RVA: 0x00206564 File Offset: 0x00204764
	private static void smethod_36(GClass1506 gclass1506_1)
	{
		if (gclass1506_1 != null && (!GClass1187.bool_6 || GClass1187.bool_7))
		{
			int num = 0;
			string text = gclass1506_1.string_1;
			if (gclass1506_1 != GClass1507.gclass1506_0)
			{
				GClass1507.smethod_20(text.Replace(GClass1507.string_0, string.Empty).Trim(new char[]
				{
					'\\',
					'/'
				}));
			}
			try
			{
				bool flag;
				if (!(flag = (text == GClass1507.string_0)) && GClass1507.bool_1 && (GClass1507.smethod_4() == null || GClass1507.smethod_4().string_11 == null || GClass1507.smethod_4().method_42() != text))
				{
					string b = text.Replace(GClass1507.string_0, string.Empty);
					bool flag2 = false;
					foreach (GClass1051 gclass in GClass1507.list_0)
					{
						if (!(gclass.string_11 != b))
						{
							num++;
							if (!gclass.bool_10)
							{
								gclass.bool_7 = false;
								gclass.method_43(text);
								gclass1506_1.list_0.Add(gclass);
								flag2 = true;
							}
						}
					}
					if (flag2)
					{
						GClass1507.int_3++;
						return;
					}
				}
				string[] array = Directory.GetFiles(text, "*.osz2");
				foreach (string text2 in array)
				{
					if (text2 == "LastUpload.osz2")
					{
						break;
					}
					if (GClass1507.smethod_37(text2, gclass1506_1))
					{
						GClass1507.int_3++;
					}
				}
				array = Directory.GetFiles(text, "*.osu");
				string[] array2 = array;
				int i = 0;
				while (i < array2.Length)
				{
					string path = array2[i];
					num++;
					GClass1051 gclass2 = new GClass1051
					{
						string_16 = Path.GetFileName(path)
					};
					if (!GClass1507.bool_1)
					{
						goto IL_20A;
					}
					int num2 = GClass1507.list_0.BinarySearch(gclass2);
					if (num2 < 0)
					{
						goto IL_20A;
					}
					GClass1051 gclass3 = GClass1507.list_0[num2];
					if (gclass3.bool_10)
					{
						goto IL_20A;
					}
					gclass3.bool_7 = false;
					gclass3.bool_4 = true;
					gclass3.method_43(text);
					gclass1506_1.list_0.Add(gclass3);
					IL_274:
					i++;
					continue;
					IL_20A:
					gclass2.method_43(text);
					try
					{
						gclass2.method_63();
					}
					catch (UnauthorizedAccessException)
					{
						GClass1479.smethod_4(string.Format("{0} could not be loaded. Insufficient permissions", gclass2), GEnum206.Runtime, (GEnum245)1);
						goto IL_274;
					}
					if (gclass2.method_40() || gclass2.bool_4)
					{
						GClass1507.list_3.Add(gclass2);
						gclass2.bool_13 = true;
						GClass1507.smethod_15(gclass2);
						GClass1507.gclass1051_0 = gclass2;
						gclass1506_1.list_0.Add(gclass2);
						goto IL_274;
					}
					goto IL_274;
				}
				if (num == 0 && (gclass1506_1 == GClass1507.gclass1506_0 || gclass1506_1.gclass1506_0 == GClass1507.gclass1506_0))
				{
					string text3 = null;
					string[] array3 = (from string_0 in Directory.GetFiles(text, "*", SearchOption.TopDirectoryOnly)
					where GClass605.smethod_23(string_0) == (GEnum114)7
					select string_0).ToArray<string>();
					if (array3.Length != 0)
					{
						text3 = array3[0];
					}
					if (text3 != null)
					{
						GClass1051 gclass4 = new GClass1051();
						gclass4.string_6 = Path.GetFileName(text3);
						gclass4.string_16 = Path.GetFileNameWithoutExtension(text3) + ".osu";
						gclass4.string_13 = Path.GetFileName(text3);
						gclass4.string_15 = Path.GetFileName(text3);
						gclass4.string_19 = Path.GetFileName(text3);
						gclass4.method_41(true);
						gclass4.bool_4 = false;
						gclass4.method_43(text);
						GClass1051 gclass5 = gclass4;
						int num3 = GClass1507.smethod_15(gclass5);
						if (num3 >= 0)
						{
							GClass1507.list_0[num3].bool_7 = false;
						}
						gclass1506_1.list_0.Add(gclass5);
						GClass1507.gclass1051_0 = gclass5;
						GClass1507.int_2++;
					}
				}
				if (num > 0)
				{
					GClass1507.int_3++;
				}
				if (flag || num == 0)
				{
					array = Directory.GetDirectories(text);
					for (int j = 0; j < array.Length; j++)
					{
						GClass1507.smethod_35(array[j]);
					}
				}
			}
			catch (Exception exception_)
			{
				GClass1233.smethod_3(string.Format(GClass1311.smethod_0(GEnum116.BeatmapManager_ErrorWhileProcessing), text));
				GClass1479.smethod_3(exception_, "map processing failure (" + text + ")", GEnum206.Runtime);
			}
			return;
		}
	}

	// Token: 0x060050E4 RID: 20708 RVA: 0x002069BC File Offset: 0x00204BBC
	private static bool smethod_37(string string_2, GClass1506 gclass1506_1)
	{
		GClass1322 gclass = GClass1325.smethod_0(string_2);
		if (gclass == null)
		{
			GClass1233.smethod_4("Error reading " + Path.GetFileName(string_2), GStruct88.Red, 4000, null);
			return false;
		}
		int num = 0;
		string[] array = gclass.method_16();
		int i = 0;
		while (i < array.Length)
		{
			string string_3 = array[i];
			GClass1051 gclass2 = new GClass1051
			{
				string_16 = string_3
			};
			if (!GClass1507.bool_1)
			{
				goto IL_B7;
			}
			int num2 = GClass1507.list_0.BinarySearch(gclass2);
			if (num2 < 0)
			{
				goto IL_B7;
			}
			GClass1051 gclass3 = GClass1507.list_0[num2];
			if (!gclass3.bool_10)
			{
				goto IL_B7;
			}
			gclass3.bool_7 = false;
			gclass3.bool_4 = true;
			gclass3.method_43(string_2);
			gclass3.bool_10 = true;
			gclass1506_1.list_0.Add(gclass3);
			num++;
			IL_151:
			i++;
			continue;
			IL_B7:
			gclass2.int_3 = Convert.ToInt32(gclass.method_20(GEnum188.BeatmapSetID));
			gclass2.int_2 = gclass.method_17(string_3);
			gclass2.method_43(string_2);
			gclass2.bool_10 = true;
			gclass2.method_41(true);
			gclass2.bool_4 = true;
			gclass2.method_63();
			if (!gclass2.bool_8)
			{
				goto IL_151;
			}
			gclass2.bool_13 = true;
			GClass1507.list_3.Add(gclass2);
			if (gclass2.method_40() || gclass2.bool_4)
			{
				GClass1507.smethod_15(gclass2);
				GClass1507.gclass1051_0 = gclass2;
				gclass1506_1.list_0.Add(gclass2);
				num++;
				goto IL_151;
			}
			goto IL_151;
		}
		GClass1325.smethod_2(gclass);
		return num > 0;
	}

	// Token: 0x04003D49 RID: 15689
	internal static string string_0;

	// Token: 0x04003D4A RID: 15690
	internal static bool bool_0 = false;

	// Token: 0x04003D4B RID: 15691
	internal static List<GClass1051> list_0;

	// Token: 0x04003D4C RID: 15692
	private static Dictionary<string, GClass1051> dictionary_0;

	// Token: 0x04003D4D RID: 15693
	private static Dictionary<int, GClass1051> dictionary_1;

	// Token: 0x04003D4E RID: 15694
	private static readonly object object_0 = new object();

	// Token: 0x04003D4F RID: 15695
	internal static List<string> list_1 = new List<string>();

	// Token: 0x04003D50 RID: 15696
	internal static List<string> list_2 = new List<string>();

	// Token: 0x04003D51 RID: 15697
	internal static int int_0;

	// Token: 0x04003D52 RID: 15698
	private static GClass1506 gclass1506_0;

	// Token: 0x04003D53 RID: 15699
	private static GClass1507.GDelegate123 gdelegate123_0;

	// Token: 0x04003D54 RID: 15700
	public static int int_1;

	// Token: 0x04003D55 RID: 15701
	private static bool bool_1;

	// Token: 0x04003D56 RID: 15702
	internal static GClass1051 gclass1051_0;

	// Token: 0x04003D57 RID: 15703
	internal static FileSystemWatcher fileSystemWatcher_0;

	// Token: 0x04003D58 RID: 15704
	internal static int int_2;

	// Token: 0x04003D59 RID: 15705
	internal static int int_3;

	// Token: 0x04003D5A RID: 15706
	private static GClass1051 gclass1051_1;

	// Token: 0x04003D5B RID: 15707
	internal static string string_1;

	// Token: 0x04003D5C RID: 15708
	private static Action<string> action_0;

	// Token: 0x04003D5D RID: 15709
	private static List<GClass1051> list_3 = new List<GClass1051>();

	// Token: 0x04003D5E RID: 15710
	private static bool bool_2 = true;

	// Token: 0x04003D5F RID: 15711
	private static DateTime dateTime_0;

	// Token: 0x04003D60 RID: 15712
	private static int int_4;

	// Token: 0x04003D61 RID: 15713
	internal static bool bool_3;

	// Token: 0x04003D62 RID: 15714
	private static GDelegate130 gdelegate130_0;

	// Token: 0x04003D63 RID: 15715
	private static volatile bool bool_4;

	// Token: 0x02000B71 RID: 2929
	[Serializable]
	public sealed class GClass1508
	{
		// Token: 0x060050E6 RID: 20710 RVA: 0x00206B34 File Offset: 0x00204D34
		internal void method_0(GClass1288 gclass1288_0)
		{
			GClass1507.int_0 = gclass1288_0.ReadInt32();
			GClass1507.int_1 = gclass1288_0.ReadInt32();
			GClass1507.bool_2 = gclass1288_0.ReadBoolean();
			GClass1507.dateTime_0 = gclass1288_0.method_2().ToLocalTime();
			GClass1507.string_1 = gclass1288_0.ReadString();
			GClass1507.list_0 = (List<GClass1051>)gclass1288_0.method_3<GClass1051>(true);
			if (gclass1288_0.BaseStream.Length - gclass1288_0.BaseStream.Position >= 4L)
			{
				GClass1507.int_4 = gclass1288_0.ReadInt32();
			}
			Class159.smethod_2(Class159.smethod_1(gclass1288_0), GClass1507.list_0);
			GClass1507.smethod_10();
		}

		// Token: 0x060050E7 RID: 20711 RVA: 0x00038365 File Offset: 0x00036565
		internal void method_1()
		{
			GClass1262.smethod_0("The local beatmap database seems corrupt.  Will create from scratch (this may take a while...).");
		}

		// Token: 0x060050E8 RID: 20712 RVA: 0x00206BD4 File Offset: 0x00204DD4
		internal bool method_2(GClass1051 gclass1051_0)
		{
			if (gclass1051_0.string_11 == null)
			{
				return true;
			}
			bool result;
			try
			{
				gclass1051_0.method_42();
				return false;
			}
			catch (Exception)
			{
				GClass1479.smethod_4(string.Format("{0} was not loaded due to invalid characters in file path {1}", gclass1051_0, gclass1051_0.string_11), GEnum206.Runtime, (GEnum245)3);
				result = true;
			}
			return result;
		}

		// Token: 0x060050E9 RID: 20713 RVA: 0x00038372 File Offset: 0x00036572
		internal bool method_3(GClass1051 gclass1051_0)
		{
			return gclass1051_0.method_42().LastIndexOf(Path.DirectorySeparatorChar) < GClass1507.string_0.Length;
		}

		// Token: 0x060050EA RID: 20714 RVA: 0x00038390 File Offset: 0x00036590
		internal bool method_4(GClass1051 gclass1051_0)
		{
			return !gclass1051_0.method_40();
		}

		// Token: 0x060050EB RID: 20715 RVA: 0x00206C28 File Offset: 0x00204E28
		internal void method_5(GClass1298 gclass1298_0, Exception exception_0)
		{
			string[] array = gclass1298_0.method_11().Split(new char[]
			{
				'\n'
			});
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				GClass1507.GClass1514 favouriteSetMatcher = new GClass1507.GClass1514();
				if (text.Length != 0)
				{
					favouriteSetMatcher.int_0 = int.Parse(text);
					GClass1507.list_0.FindAll((GClass1051 gclass1051_0) => gclass1051_0.int_3 == favouriteSetMatcher.int_0).ForEach(new Action<GClass1051>(GClass1507.GClass1508.instance.method_6));
				}
			}
			GClass1507.smethod_25();
		}

		// Token: 0x060050EC RID: 20716 RVA: 0x0003839B File Offset: 0x0003659B
		internal void method_6(GClass1051 gclass1051_0)
		{
			gclass1051_0.bool_19 = true;
		}

		// Token: 0x060050ED RID: 20717 RVA: 0x000383A4 File Offset: 0x000365A4
		internal void method_7(GClass1051 gclass1051_0)
		{
			gclass1051_0.bool_7 = true;
			gclass1051_0.bool_8 = false;
		}

		// Token: 0x060050EE RID: 20718 RVA: 0x00021335 File Offset: 0x0001F535
		internal void method_8(GClass1051 gclass1051_0)
		{
			GClass1507.smethod_11(gclass1051_0);
		}

		// Token: 0x04003D64 RID: 15716
		public static readonly GClass1507.GClass1508 instance = new GClass1507.GClass1508();

		// Token: 0x04003D65 RID: 15717
		public static Action<GClass1051> action;

		// Token: 0x04003D66 RID: 15718
		public static GClass1482.GDelegate120 databaseReadHandler;

		// Token: 0x04003D67 RID: 15719
		public static GDelegate130 voidDelegate;

		// Token: 0x04003D68 RID: 15720
		public static Predicate<GClass1051> predicate;

		// Token: 0x04003D69 RID: 15721
		public static Predicate<GClass1051> predicate2;

		// Token: 0x04003D6A RID: 15722
		public static Predicate<GClass1051> predicate3;

		// Token: 0x04003D6B RID: 15723
		public static Comparison<GClass1051> cachedCompareByFileName;

		// Token: 0x04003D6C RID: 15724
		public static Predicate<GClass1051> predicate4;

		// Token: 0x04003D6D RID: 15725
		public static Action<GClass1051> action2;

		// Token: 0x04003D6E RID: 15726
		public static GClass1298.GDelegate105 requestCompletedHandler;

		// Token: 0x04003D6F RID: 15727
		public static Action<GClass1051> action3;

		// Token: 0x04003D70 RID: 15728
		public static Predicate<GClass1051> predicate5;

		// Token: 0x04003D71 RID: 15729
		public static Action<GClass1051> action4;

		// Token: 0x04003D72 RID: 15730
		public static Func<string, bool> cachedIsAudioFile;
	}

	// Token: 0x02000B73 RID: 2931
	public sealed class GClass1509
	{
		// Token: 0x060050F3 RID: 20723 RVA: 0x00206CB8 File Offset: 0x00204EB8
		internal void method_0(GClass1289 gclass1289_0)
		{
			gclass1289_0.Write(GClass526.int_1);
			gclass1289_0.Write(GClass1507.int_1);
			gclass1289_0.Write(GClass1507.bool_2);
			gclass1289_0.method_0(GClass1507.dateTime_0);
			gclass1289_0.Write(GClass1486.gclass1494_23);
			gclass1289_0.method_1<GClass1051>(this.list_0);
			gclass1289_0.Write(GClass1507.int_4);
			Class159.smethod_0(gclass1289_0);
		}

		// Token: 0x04003D74 RID: 15732
		public List<GClass1051> list_0;
	}

	// Token: 0x02000B74 RID: 2932
	public sealed class GClass1510
	{
		// Token: 0x060050F5 RID: 20725 RVA: 0x000383D5 File Offset: 0x000365D5
		internal bool method_0(GClass1051 gclass1051_0)
		{
			return gclass1051_0.method_42() == this.string_0;
		}

		// Token: 0x04003D75 RID: 15733
		public string string_0;
	}

	// Token: 0x02000B75 RID: 2933
	public sealed class GClass1511
	{
		// Token: 0x04003D76 RID: 15734
		public string string_0;
	}

	// Token: 0x02000B76 RID: 2934
	public sealed class GClass1512
	{
		// Token: 0x060050F8 RID: 20728 RVA: 0x000383E8 File Offset: 0x000365E8
		internal bool method_0(GClass1051 gclass1051_1)
		{
			return gclass1051_1.string_11 == this.gclass1051_0.string_11;
		}

		// Token: 0x04003D77 RID: 15735
		public GClass1051 gclass1051_0;
	}

	// Token: 0x02000B77 RID: 2935
	public sealed class GClass1513
	{
		// Token: 0x04003D78 RID: 15736
		public int int_0;
	}

	// Token: 0x02000B78 RID: 2936
	public sealed class GClass1514
	{
		// Token: 0x04003D79 RID: 15737
		public int int_0;
	}

	// Token: 0x02000B79 RID: 2937
	// (Invoke) Token: 0x060050FD RID: 20733
	public delegate void GDelegate123(object object_0, List<GClass1051> list_0);

	// Token: 0x02000B7A RID: 2938
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04003D7A RID: 15738
		public static Action<GClass1506> <0>__RemoveFolderBeatmaps;

		// Token: 0x04003D7B RID: 15739
		public static FileSystemEventHandler <1>__OnFileSystemChanged;

		// Token: 0x04003D7C RID: 15740
		public static RenamedEventHandler <2>__OnFileSystemChanged;
	}
}
