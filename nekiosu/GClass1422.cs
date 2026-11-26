using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// Token: 0x02000ADE RID: 2782
public static class GClass1422
{
	// Token: 0x06004D8F RID: 19855 RVA: 0x001F36F0 File Offset: 0x001F18F0
	internal static GClass1380 smethod_0(string[] string_1, GEnum199 genum199_0)
	{
		GClass1380 result = null;
		int num = 0;
		while (num < string_1.Length && (result = GClass1422.smethod_1(string_1[num], genum199_0, null)) == null)
		{
			num++;
		}
		return result;
	}

	// Token: 0x06004D90 RID: 19856 RVA: 0x001F371C File Offset: 0x001F191C
	internal static GClass1380 smethod_1(string string_1, GEnum199 genum199_0, GClass1418 gclass1418_0)
	{
		if (string_1 == null)
		{
			return null;
		}
		if (GClass651.bool_0 && genum199_0 != (GEnum199)4)
		{
			genum199_0 &= (GEnum199)(-5);
		}
		if (GClass651.bool_1 && (genum199_0 & (GEnum199)1) != (GEnum199)0 && GClass651.smethod_8(string_1))
		{
			genum199_0 = (GEnum199)1;
		}
		if (genum199_0 == (GEnum199)7 && GClass1187.genum113_1 - GEnum113.Edit > 1)
		{
			genum199_0 &= (GEnum199)(-5);
		}
		GClass1380 gclass = null;
		ConcurrentDictionary<string, GClass1380> concurrentDictionary = null;
		if (!GClass1422.concurrentDictionary_1.TryGetValue(genum199_0, out concurrentDictionary))
		{
			concurrentDictionary = (GClass1422.concurrentDictionary_1[genum199_0] = new ConcurrentDictionary<string, GClass1380>());
		}
		if (concurrentDictionary.TryGetValue(string_1, out gclass))
		{
			return gclass;
		}
		GClass1380 result;
		try
		{
			if (string_1 == "taiko-bar-right" || string_1 == "taikobigcircle" || string_1 == "taikohitcircle" || string_1 == "taikohitcircleoverlay")
			{
				GClass1380.bool_4 = true;
			}
			GClass1051 gclass2 = null;
			if ((genum199_0 & (GEnum199)4) > (GEnum199)0 && (gclass2 = GClass1507.smethod_4()) != null)
			{
				if (GClass1422.concurrentDictionary_2.TryGetValue(string_1, out gclass))
				{
					if (gclass != null)
					{
						return gclass;
					}
				}
				else
				{
					foreach (string str in GClass1422.string_0)
					{
						string string_2 = (string_1.IndexOf('.') < 0) ? (string_1 + str) : string_1;
						using (Stream stream = gclass2.method_46(string_2))
						{
							if (stream != null)
							{
								gclass = GClass1380.smethod_4(stream, gclass1418_0);
								if (gclass != null)
								{
									gclass.string_0 = string_2;
									gclass.string_1 = string_1;
									gclass.genum199_0 = (GEnum199)4;
									gclass.method_9();
								}
								GClass1422.concurrentDictionary_2[string_1] = gclass;
								if (gclass1418_0 != null)
								{
									GClass1422.hashSet_0.Add(gclass1418_0);
								}
								return gclass;
							}
						}
					}
					GClass1422.concurrentDictionary_2[string_1] = null;
				}
			}
			if ((genum199_0 & (GEnum199)2) > (GEnum199)0 && !GClass651.smethod_19())
			{
				if (GClass1422.concurrentDictionary_4.TryGetValue(string_1, out gclass))
				{
					if (gclass != null)
					{
						return gclass;
					}
				}
				else
				{
					foreach (string str2 in GClass1422.string_0)
					{
						string text = Path.Combine(GClass651.gclass646_0.method_13(), (string_1.IndexOf('.') < 0) ? (string_1 + str2) : string_1);
						string text2 = text.Insert(text.LastIndexOf('.'), "@2x");
						if (GClass1187.smethod_37() && File.Exists(text2))
						{
							gclass = GClass1380.smethod_3(text2, gclass1418_0);
							GClass1422.concurrentDictionary_4[string_1] = gclass;
							if (gclass1418_0 != null)
							{
								GClass1422.hashSet_2.Add(gclass1418_0);
							}
							if (gclass != null)
							{
								gclass.resolutionScale = 2;
								gclass.genum199_0 = (GEnum199)2;
								gclass.string_1 = string_1;
								gclass.method_9();
							}
							return gclass;
						}
						if (File.Exists(text))
						{
							gclass = GClass1380.smethod_3(text, gclass1418_0);
							GClass1422.concurrentDictionary_4[string_1] = gclass;
							if (gclass1418_0 != null)
							{
								GClass1422.hashSet_2.Add(gclass1418_0);
							}
							if (gclass != null)
							{
								gclass.genum199_0 = (GEnum199)2;
								gclass.string_1 = string_1;
								gclass.method_9();
							}
							return gclass;
						}
					}
					GClass1422.concurrentDictionary_4[string_1] = null;
				}
			}
			if ((genum199_0 & (GEnum199)1) != (GEnum199)0)
			{
				try
				{
					if (GClass1422.concurrentDictionary_3.TryGetValue(string_1, out gclass))
					{
						return gclass;
					}
					string_1 = GClass605.smethod_16(string_1);
					gclass = ((string_1.IndexOf(Path.DirectorySeparatorChar) > 0) ? GClass1380.smethod_3(string_1, gclass1418_0) : GClass1380.smethod_2(GClass605.smethod_34(string_1), gclass1418_0));
					GClass1422.concurrentDictionary_3[string_1] = gclass;
					if (gclass1418_0 != null)
					{
						GClass1422.hashSet_1.Add(gclass1418_0);
					}
					if (gclass != null)
					{
						gclass.genum199_0 = (GEnum199)1;
						gclass.string_1 = string_1;
						gclass.method_9();
					}
					return gclass;
				}
				catch
				{
					return null;
				}
			}
			result = null;
		}
		finally
		{
			concurrentDictionary[string_1] = gclass;
			GClass1380.bool_4 = false;
		}
		return result;
	}

	// Token: 0x06004D91 RID: 19857 RVA: 0x001F3AEC File Offset: 0x001F1CEC
	internal static List<GClass1380> smethod_2()
	{
		List<GClass1380> list = new List<GClass1380>();
		foreach (GClass1380 gclass in GClass1422.concurrentDictionary_2.Values)
		{
			if (gclass != null && !gclass.method_4())
			{
				list.Add(gclass);
			}
		}
		return list;
	}

	// Token: 0x06004D92 RID: 19858 RVA: 0x001F3B50 File Offset: 0x001F1D50
	internal static List<KeyValuePair<string, GClass1380>> smethod_3()
	{
		List<KeyValuePair<string, GClass1380>> list = new List<KeyValuePair<string, GClass1380>>();
		ConcurrentDictionary<string, GClass1380>[] array = new ConcurrentDictionary<string, GClass1380>[]
		{
			GClass1422.concurrentDictionary_4,
			GClass1422.concurrentDictionary_3
		};
		for (int i = 0; i < array.Length; i++)
		{
			foreach (KeyValuePair<string, GClass1380> item in array[i])
			{
				if (item.Value != null && !item.Value.method_4())
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	// Token: 0x06004D93 RID: 19859 RVA: 0x001F3BE0 File Offset: 0x001F1DE0
	internal static GClass1380[] smethod_4(string string_1, GEnum199 genum199_0, bool bool_2)
	{
		GClass1380[] array;
		if (GClass1422.concurrentDictionary_0.TryGetValue(string_1, out array) && array[0].genum199_0 == genum199_0)
		{
			return array;
		}
		int num = string_1.LastIndexOf('.');
		string text = bool_2 ? "-" : string.Empty;
		GClass1380 gclass = GClass1422.smethod_1((num == -1) ? (string_1 + text + 0.ToString()) : string_1.Insert(num, text + 0.ToString()), genum199_0, null);
		GClass1380 gclass2 = GClass1422.smethod_1(string_1, genum199_0, null);
		if (gclass != null && gclass == GClass1422.smethod_5(gclass, gclass2))
		{
			List<GClass1380> list = new List<GClass1380>();
			int num2 = 1;
			while (gclass != null)
			{
				list.Add(gclass);
				gclass = GClass1422.smethod_1((num == -1) ? (string_1 + text + num2.ToString()) : string_1.Insert(num, text + num2.ToString()), gclass.genum199_0, null);
				num2++;
			}
			array = list.ToArray();
			GClass1422.concurrentDictionary_0[string_1] = array;
			return array;
		}
		if (gclass2 != null)
		{
			array = new GClass1380[]
			{
				gclass2
			};
			GClass1422.concurrentDictionary_0[string_1] = array;
			return array;
		}
		return null;
	}

	// Token: 0x06004D94 RID: 19860 RVA: 0x001F3CF8 File Offset: 0x001F1EF8
	private static GClass1380 smethod_5(GClass1380 gclass1380_0, GClass1380 gclass1380_1)
	{
		if (gclass1380_0 != null && (gclass1380_1 == null || gclass1380_0.genum199_0 == (GEnum199)4 || (gclass1380_0.genum199_0 == (GEnum199)2 && gclass1380_1.genum199_0 != (GEnum199)4) || (gclass1380_0.genum199_0 == (GEnum199)1 && gclass1380_1.genum199_0 != (GEnum199)4 && gclass1380_1.genum199_0 != (GEnum199)2)))
		{
			return gclass1380_0;
		}
		return gclass1380_1;
	}

	// Token: 0x06004D95 RID: 19861 RVA: 0x001F3D44 File Offset: 0x001F1F44
	internal static GClass1380 smethod_6(string string_1, GEnum199 genum199_0, bool bool_2)
	{
		GClass1380 gclass1380_ = GClass1422.smethod_1(string_1, genum199_0, null);
		GClass1380[] array = GClass1422.smethod_4(string_1, genum199_0, bool_2);
		GClass1380 gclass1380_2 = (array != null) ? array[0] : null;
		return GClass1422.smethod_5(gclass1380_, gclass1380_2);
	}

	// Token: 0x06004D96 RID: 19862 RVA: 0x001F3D74 File Offset: 0x001F1F74
	internal static void smethod_7(bool bool_2)
	{
		GClass1422.bool_0 = bool_2;
		if (GClass1422.concurrentDictionary_2.Count == 0)
		{
			return;
		}
		foreach (GClass1380 gclass in GClass1422.concurrentDictionary_2.Values.ToArray<GClass1380>())
		{
			if (gclass != null && !gclass.bool_2)
			{
				gclass.Dispose();
			}
		}
		GClass1422.concurrentDictionary_2.Clear();
		GClass1422.concurrentDictionary_0.Clear();
		GClass1422.concurrentDictionary_5.Clear();
		GClass1422.bool_0 = false;
		GClass1422.concurrentDictionary_1.Clear();
		if (bool_2)
		{
			GClass1422.smethod_12(GClass1422.hashSet_0);
		}
	}

	// Token: 0x06004D97 RID: 19863 RVA: 0x001F3E04 File Offset: 0x001F2004
	internal static void smethod_8(bool bool_2)
	{
		List<GClass1380> list = new List<GClass1380>();
		foreach (GClass1380 gclass in GClass1422.concurrentDictionary_3.Values)
		{
			if (gclass != null)
			{
				if (gclass.bool_2 || bool_2)
				{
					gclass.Dispose();
				}
				else
				{
					list.Add(gclass);
				}
			}
		}
		GClass1422.concurrentDictionary_3.Clear();
		if (list.Count > 0)
		{
			foreach (GClass1380 gclass2 in list)
			{
				GClass1422.concurrentDictionary_3.TryAdd(gclass2.string_0, gclass2);
			}
		}
		GClass1422.concurrentDictionary_0.Clear();
		GClass1422.concurrentDictionary_1.Clear();
		if (bool_2)
		{
			GClass1422.smethod_12(GClass1422.hashSet_1);
		}
	}

	// Token: 0x06004D98 RID: 19864 RVA: 0x00036199 File Offset: 0x00034399
	internal static List<GClass1380> smethod_9()
	{
		return new List<GClass1380>(GClass1422.list_0);
	}

	// Token: 0x06004D99 RID: 19865 RVA: 0x001F3EF4 File Offset: 0x001F20F4
	internal static void smethod_10()
	{
		GClass1422.bool_1 = false;
		foreach (GClass1380 gclass in GClass1422.list_0)
		{
			gclass.Dispose();
		}
		GClass1422.list_0.Clear();
		GClass1422.smethod_12(GClass1422.hashSet_3);
	}

	// Token: 0x06004D9A RID: 19866 RVA: 0x001F3F60 File Offset: 0x001F2160
	internal static void smethod_11(bool bool_2)
	{
		List<GClass1380> list = new List<GClass1380>();
		foreach (GClass1380 gclass in GClass1422.concurrentDictionary_4.Values)
		{
			if (gclass != null)
			{
				if ((gclass.bool_2 || bool_2) && GClass1422.bool_1)
				{
					GClass1422.list_0.Add(gclass);
				}
				else if (gclass.bool_2 || bool_2)
				{
					gclass.Dispose();
				}
				else
				{
					list.Add(gclass);
				}
			}
		}
		GClass1422.concurrentDictionary_4.Clear();
		if (list.Count > 0)
		{
			foreach (GClass1380 gclass2 in list)
			{
				GClass1422.concurrentDictionary_4.TryAdd(gclass2.string_0, gclass2);
			}
		}
		GClass1422.concurrentDictionary_0.Clear();
		GClass1422.concurrentDictionary_1.Clear();
		if (bool_2 && GClass1422.bool_1)
		{
			GClass1422.hashSet_3.UnionWith(GClass1422.hashSet_2);
			GClass1422.hashSet_2.Clear();
			return;
		}
		if (bool_2)
		{
			GClass1422.smethod_12(GClass1422.hashSet_2);
		}
	}

	// Token: 0x06004D9B RID: 19867 RVA: 0x001F4090 File Offset: 0x001F2290
	internal static void smethod_12(HashSet<GClass1418> hashSet_4)
	{
		foreach (GClass1418 gclass in hashSet_4)
		{
			gclass.Reset();
		}
		hashSet_4.Clear();
	}

	// Token: 0x06004D9C RID: 19868 RVA: 0x001F40E4 File Offset: 0x001F22E4
	internal static void smethod_13()
	{
		GClass1422.concurrentDictionary_0.Clear();
		GClass1422.concurrentDictionary_1.Clear();
		GClass1422.smethod_12(GClass1422.hashSet_1);
		GClass1422.smethod_14(GClass1422.concurrentDictionary_3, true);
		GClass1422.smethod_12(GClass1422.hashSet_0);
		GClass1422.smethod_14(GClass1422.concurrentDictionary_2, true);
		GClass1422.smethod_12(GClass1422.hashSet_2);
		GClass1422.smethod_14(GClass1422.concurrentDictionary_4, true);
		GClass1390.smethod_3();
	}

	// Token: 0x06004D9D RID: 19869 RVA: 0x001F414C File Offset: 0x001F234C
	internal static void smethod_14(ConcurrentDictionary<string, GClass1380> concurrentDictionary_6, bool bool_2)
	{
		ConcurrentDictionary<string, GClass1380> concurrentDictionary = new ConcurrentDictionary<string, GClass1380>(concurrentDictionary_6);
		concurrentDictionary_6.Clear();
		foreach (KeyValuePair<string, GClass1380> keyValuePair in concurrentDictionary)
		{
			if (keyValuePair.Value == null)
			{
				concurrentDictionary_6[keyValuePair.Key] = null;
			}
			else
			{
				if (keyValuePair.Value.gclass1419_0 != null)
				{
					keyValuePair.Value.gclass1419_0.Dispose();
				}
				GClass1380 gclass = GClass1422.smethod_1(keyValuePair.Key, keyValuePair.Value.genum199_0, keyValuePair.Value.gclass1418_0);
				if (gclass != null)
				{
					GC.SuppressFinalize(gclass);
					keyValuePair.Value.gpuTexture = gclass.gclass1419_0;
					keyValuePair.Value.resolutionScale = gclass.resolutionScale;
					keyValuePair.Value.method_5(false);
				}
				else
				{
					keyValuePair.Value.gpuTexture = null;
				}
				concurrentDictionary_6[keyValuePair.Key] = keyValuePair.Value;
				GClass1422.concurrentDictionary_1[keyValuePair.Value.genum199_0][keyValuePair.Key] = keyValuePair.Value;
			}
		}
	}

	// Token: 0x06004D9E RID: 19870 RVA: 0x001F4294 File Offset: 0x001F2494
	internal static void smethod_15(string string_1)
	{
		if (GClass1422.concurrentDictionary_5.ContainsKey(string_1))
		{
			ConcurrentDictionary<string, int> concurrentDictionary = GClass1422.concurrentDictionary_5;
			int num = concurrentDictionary[string_1];
			concurrentDictionary[string_1] = num + 1;
			return;
		}
		GClass1422.concurrentDictionary_5[string_1] = 1;
	}

	// Token: 0x06004D9F RID: 19871 RVA: 0x001F42D4 File Offset: 0x001F24D4
	internal static void smethod_16(string string_1)
	{
		if (GClass1422.bool_0)
		{
			return;
		}
		int num = 0;
		if (!GClass1422.concurrentDictionary_5.TryGetValue(string_1, out num))
		{
			return;
		}
		int num2;
		if (num > 1)
		{
			ConcurrentDictionary<string, int> concurrentDictionary = GClass1422.concurrentDictionary_5;
			num2 = concurrentDictionary[string_1];
			concurrentDictionary[string_1] = num2 - 1;
			return;
		}
		GClass1422.concurrentDictionary_5.TryRemove(string_1, out num2);
		if (GClass1422.concurrentDictionary_2.ContainsKey(string_1))
		{
			GClass1380 gclass = GClass1422.concurrentDictionary_2[string_1];
			if (gclass != null)
			{
				gclass.Dispose();
				GClass1422.concurrentDictionary_2.TryRemove(string_1, out gclass);
				GClass1422.concurrentDictionary_1.Clear();
			}
		}
	}

	// Token: 0x040039C4 RID: 14788
	private static ConcurrentDictionary<string, GClass1380[]> concurrentDictionary_0 = new ConcurrentDictionary<string, GClass1380[]>();

	// Token: 0x040039C5 RID: 14789
	private static ConcurrentDictionary<GEnum199, ConcurrentDictionary<string, GClass1380>> concurrentDictionary_1 = new ConcurrentDictionary<GEnum199, ConcurrentDictionary<string, GClass1380>>();

	// Token: 0x040039C6 RID: 14790
	private static readonly HashSet<GClass1418> hashSet_0 = new HashSet<GClass1418>();

	// Token: 0x040039C7 RID: 14791
	private static readonly HashSet<GClass1418> hashSet_1 = new HashSet<GClass1418>();

	// Token: 0x040039C8 RID: 14792
	private static readonly HashSet<GClass1418> hashSet_2 = new HashSet<GClass1418>();

	// Token: 0x040039C9 RID: 14793
	private static ConcurrentDictionary<string, GClass1380> concurrentDictionary_2 = new ConcurrentDictionary<string, GClass1380>();

	// Token: 0x040039CA RID: 14794
	private static ConcurrentDictionary<string, GClass1380> concurrentDictionary_3 = new ConcurrentDictionary<string, GClass1380>();

	// Token: 0x040039CB RID: 14795
	private static ConcurrentDictionary<string, GClass1380> concurrentDictionary_4 = new ConcurrentDictionary<string, GClass1380>();

	// Token: 0x040039CC RID: 14796
	private static readonly ConcurrentDictionary<string, int> concurrentDictionary_5 = new ConcurrentDictionary<string, int>();

	// Token: 0x040039CD RID: 14797
	private static string[] string_0 = new string[]
	{
		".png",
		".jpg"
	};

	// Token: 0x040039CE RID: 14798
	internal static bool bool_0 = false;

	// Token: 0x040039CF RID: 14799
	internal static bool bool_1;

	// Token: 0x040039D0 RID: 14800
	private static readonly List<GClass1380> list_0 = new List<GClass1380>();

	// Token: 0x040039D1 RID: 14801
	private static readonly HashSet<GClass1418> hashSet_3 = new HashSet<GClass1418>();
}
