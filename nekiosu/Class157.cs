using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000B80 RID: 2944
internal static class Class157
{
	// Token: 0x0600510A RID: 20746 RVA: 0x00206D20 File Offset: 0x00204F20
	public static double? Get(GClass1051 gclass1051_0)
	{
		bool flag;
		return Class157.smethod_1(gclass1051_0, out flag);
	}

	// Token: 0x0600510B RID: 20747 RVA: 0x00038454 File Offset: 0x00036654
	public static double? Get(GClass1051 gclass1051_0, out bool bool_0)
	{
		return Class157.smethod_1(gclass1051_0, out bool_0);
	}

	// Token: 0x0600510C RID: 20748 RVA: 0x00206D38 File Offset: 0x00204F38
	public static double? smethod_0(GClass1051 gclass1051_0)
	{
		bool flag;
		string key;
		double? num = Class157.smethod_2(gclass1051_0, out flag, out key);
		double? num2;
		if (num == null)
		{
			num2 = null;
			return num2;
		}
		object obj = Class157.object_0;
		lock (obj)
		{
			if (Class157.long_0 != GClass1187.long_1)
			{
				Class157.long_0 = GClass1187.long_1;
				Class157.dictionary_1.Clear();
			}
			bool flag2;
			if (!Class157.dictionary_1.TryGetValue(key, out flag2))
			{
				flag2 = true;
				foreach (GClass1051 gclass in Class157.list_1.ToArray())
				{
					if (gclass != gclass1051_0)
					{
						bool flag3;
						num2 = Class157.smethod_1(gclass, out flag3);
						if (num2 == null)
						{
							flag2 = false;
							IL_A5:
							Class157.dictionary_1[key] = flag2;
							goto IL_B2;
						}
					}
				}
				goto IL_A5;
			}
			IL_B2:
			double? num3;
			if (!flag2)
			{
				num2 = null;
				num3 = num2;
			}
			else
			{
				num3 = num;
			}
			num2 = num3;
		}
		return num2;
	}

	// Token: 0x0600510D RID: 20749 RVA: 0x00206E28 File Offset: 0x00205028
	private static double? smethod_1(GClass1051 gclass1051_0, out bool bool_0)
	{
		string text;
		return Class157.smethod_2(gclass1051_0, out bool_0, out text);
	}

	// Token: 0x0600510E RID: 20750 RVA: 0x00206E40 File Offset: 0x00205040
	private static double? smethod_2(GClass1051 gclass1051_0, out bool bool_0, out string string_1)
	{
		bool_0 = false;
		string_1 = null;
		GClass1051 gclass = GClass1507.smethod_4();
		double? result;
		if (GClass1187.genum113_1 != GEnum113.SelectPlay || gclass1051_0 == null || gclass == null || gclass1051_0.string_11 != gclass.string_11)
		{
			result = null;
			return result;
		}
		GEnum149 genum = gclass1051_0.method_37();
		GClass1118 gclass2 = GClass1117.smethod_2(genum);
		if (gclass2 != null && gclass2.IsEmpty)
		{
			gclass2 = null;
		}
		GEnum148 genum2 = GClass1132.smethod_2(GClass1119.smethod_1(genum, GClass942.genum148_0), genum, gclass1051_0);
		GClass1123 gclass3 = GClass1124.smethod_15(genum2);
		if (gclass3 != null && Math.Abs(gclass3.Rate - GClass1124.smethod_16(genum2, null)) < 0.005)
		{
			gclass3 = null;
		}
		if (gclass2 == null && gclass3 == null)
		{
			result = null;
			return result;
		}
		string[] array = new string[7];
		int num = 0;
		int num2 = (int)genum;
		array[num] = num2.ToString();
		array[1] = "|";
		int num3 = 2;
		num2 = (int)genum2;
		array[num3] = num2.ToString();
		array[3] = "|";
		array[4] = ((gclass2 != null) ? gclass2.method_0() : null);
		array[5] = "|";
		array[6] = ((gclass3 != null) ? gclass3.method_0() : null);
		string_1 = string.Concat(array);
		string text = gclass1051_0.string_8 + "|" + string_1;
		object obj = Class157.object_0;
		lock (obj)
		{
			KeyValuePair<double?, bool> keyValuePair;
			if (Class157.long_1 != GClass1187.long_1)
			{
				Class157.long_1 = GClass1187.long_1;
				Class157.dictionary_2.Clear();
			}
			else if (Class157.dictionary_2.TryGetValue(text, out keyValuePair))
			{
				bool_0 = keyValuePair.Value;
				return keyValuePair.Key;
			}
			double? num4 = Class157.smethod_3(gclass1051_0, gclass, genum, genum2, gclass2, gclass3, string_1, text, out bool_0);
			Class157.dictionary_2[text] = new KeyValuePair<double?, bool>(num4, bool_0);
			result = num4;
		}
		return result;
	}

	// Token: 0x0600510F RID: 20751 RVA: 0x00207018 File Offset: 0x00205218
	private static double? smethod_3(GClass1051 gclass1051_0, GClass1051 gclass1051_1, GEnum149 genum149_0, GEnum148 genum148_0, GClass1118 gclass1118_0, GClass1123 gclass1123_0, string string_1, string string_2, out bool bool_0)
	{
		Class157.<>c__DisplayClass16_0 CS$<>8__locals1 = new Class157.<>c__DisplayClass16_0();
		CS$<>8__locals1.key = string_2;
		CS$<>8__locals1.settings = string_1;
		bool_0 = false;
		if (Class157.string_0 != gclass1051_1.string_11)
		{
			Class157.string_0 = gclass1051_1.string_11;
			string folder = Class157.string_0;
			Class157.list_1 = GClass1507.list_0.FindAll((GClass1051 gclass1051_0) => gclass1051_0.string_11 == folder);
		}
		double num;
		if (!Class157.dictionary_0.TryGetValue(CS$<>8__locals1.key, out num))
		{
			bool_0 = true;
			if ((Class157.class158_0 == null || Class157.class158_0.string_0 != CS$<>8__locals1.key) && !Class157.list_0.Exists((Class157.Class158 class158_0) => class158_0.string_0 == CS$<>8__locals1.key))
			{
				Class157.<>c__DisplayClass16_2 CS$<>8__locals3 = new Class157.<>c__DisplayClass16_2();
				CS$<>8__locals3.CS$<>8__locals1 = CS$<>8__locals1;
				Class157.<>c__DisplayClass16_2 CS$<>8__locals4 = CS$<>8__locals3;
				int num2 = (int)genum149_0;
				CS$<>8__locals4.prefix = num2.ToString() + "|";
				Class157.list_0.RemoveAll((Class157.Class158 class158_0) => class158_0.string_1 != CS$<>8__locals3.CS$<>8__locals1.settings && class158_0.string_1.StartsWith(CS$<>8__locals3.prefix, StringComparison.Ordinal));
				Class157.Class158 item = new Class157.Class158
				{
					string_0 = CS$<>8__locals3.CS$<>8__locals1.key,
					string_1 = CS$<>8__locals3.CS$<>8__locals1.settings,
					gclass1051_0 = gclass1051_2,
					genum149_0 = genum149_0,
					genum148_0 = genum148_0,
					gclass1118_0 = gclass1118_0,
					gclass1123_0 = gclass1123_0
				};
				if (gclass1051_2 == gclass1051_1)
				{
					Class157.list_0.Insert(0, item);
				}
				else
				{
					Class157.list_0.Add(item);
				}
				if (Class157.class158_0 == null)
				{
					Class157.smethod_4();
				}
			}
			return null;
		}
		if (num <= 0.0)
		{
			return null;
		}
		return new double?(num);
	}

	// Token: 0x06005110 RID: 20752 RVA: 0x002071C0 File Offset: 0x002053C0
	private static void smethod_4()
	{
		if (Class157.list_0.Count == 0)
		{
			return;
		}
		Class157.Class158 request = Class157.list_0[0];
		Class157.list_0.RemoveAt(0);
		Class157.class158_0 = request;
		ThreadPool.QueueUserWorkItem(delegate(object object_0)
		{
			double num = -1.0;
			try
			{
				while (GClass1187.genum113_1 == GEnum113.Play)
				{
					Thread.Sleep(1000);
				}
				GClass1132 gclass = request.gclass1051_0.method_16(request.genum149_0);
				gclass.gclass1118_0 = request.gclass1118_0;
				gclass.gclass1123_0 = request.gclass1123_0;
				try
				{
					num = Math.Abs(gclass.method_8(request.genum148_0, null, null));
				}
				finally
				{
					gclass.ReleaseHitObjectManager();
				}
			}
			catch (Exception)
			{
			}
			object obj = Class157.object_0;
			bool flag2;
			lock (obj)
			{
				Class157.dictionary_0[request.string_0] = ((num > 0.0) ? num : -1.0);
				Class157.class158_0 = null;
				Class157.smethod_4();
				flag2 = (Class157.class158_0 == null);
			}
			if (num > 0.0 && (flag2 || request.gclass1051_0 == GClass1507.smethod_4()))
			{
				GClass621 gclass621_ = GClass1187.gclass621_0;
				GDelegate130 gdelegate130_;
				if ((gdelegate130_ = Class157.<>O.<0>__RaiseModsChanged) == null)
				{
					gdelegate130_ = (Class157.<>O.<0>__RaiseModsChanged = new GDelegate130(GClass942.smethod_2));
				}
				gclass621_.Schedule(gdelegate130_, true);
			}
		});
	}

	// Token: 0x04003D86 RID: 15750
	private static readonly object object_0 = new object();

	// Token: 0x04003D87 RID: 15751
	private static readonly Dictionary<string, double> dictionary_0 = new Dictionary<string, double>();

	// Token: 0x04003D88 RID: 15752
	private static Class157.Class158 class158_0;

	// Token: 0x04003D89 RID: 15753
	private static readonly List<Class157.Class158> list_0 = new List<Class157.Class158>();

	// Token: 0x04003D8A RID: 15754
	private static string string_0;

	// Token: 0x04003D8B RID: 15755
	private static List<GClass1051> list_1 = new List<GClass1051>();

	// Token: 0x04003D8C RID: 15756
	private static readonly Dictionary<string, bool> dictionary_1 = new Dictionary<string, bool>();

	// Token: 0x04003D8D RID: 15757
	private static long long_0 = -1L;

	// Token: 0x04003D8E RID: 15758
	private static readonly Dictionary<string, KeyValuePair<double?, bool>> dictionary_2 = new Dictionary<string, KeyValuePair<double?, bool>>();

	// Token: 0x04003D8F RID: 15759
	private static long long_1 = -1L;

	// Token: 0x02000B81 RID: 2945
	private sealed class Class158
	{
		// Token: 0x04003D90 RID: 15760
		public string string_0;

		// Token: 0x04003D91 RID: 15761
		public string string_1;

		// Token: 0x04003D92 RID: 15762
		public GClass1051 gclass1051_0;

		// Token: 0x04003D93 RID: 15763
		public GEnum149 genum149_0;

		// Token: 0x04003D94 RID: 15764
		public GEnum148 genum148_0;

		// Token: 0x04003D95 RID: 15765
		public GClass1118 gclass1118_0;

		// Token: 0x04003D96 RID: 15766
		public GClass1123 gclass1123_0;
	}

	// Token: 0x02000B82 RID: 2946
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04003D97 RID: 15767
		public static GDelegate130 <0>__RaiseModsChanged;
	}
}
