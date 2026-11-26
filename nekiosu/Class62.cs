using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;

// Token: 0x02000670 RID: 1648
[Attribute2]
internal static class Class62
{
	// Token: 0x17000278 RID: 632
	// (get) Token: 0x060031D5 RID: 12757 RVA: 0x000257E2 File Offset: 0x000239E2
	private static GEnum148 Excluded
	{
		get
		{
			if (!GClass1486.gclass1491_19.method_0())
			{
				return GEnum148.Relax | GEnum148.Autoplay | GEnum148.Relax2 | GEnum148.Cinema | GEnum148.Target;
			}
			return GEnum148.Autoplay | GEnum148.Relax2 | GEnum148.Cinema | GEnum148.Target;
		}
	}

	// Token: 0x060031D6 RID: 12758 RVA: 0x00145804 File Offset: 0x00143A04
	private static string smethod_0(GClass934 gclass934_0)
	{
		string text = Class62.smethod_1(gclass934_0);
		if (text.Length != 0)
		{
			return "cc885fcf14f6-" + text;
		}
		return "cc885fcf14f6";
	}

	// Token: 0x060031D7 RID: 12759 RVA: 0x000257FB File Offset: 0x000239FB
	private static string smethod_1(GClass934 gclass934_0)
	{
		if (gclass934_0 != null && gclass934_0.genum149_0 == GEnum149.Osu)
		{
			return Class95.Tag(gclass934_0.gclass615_0, Class95.Current);
		}
		return string.Empty;
	}

	// Token: 0x060031D8 RID: 12760 RVA: 0x00025823 File Offset: 0x00023A23
	private static bool smethod_2(string string_6)
	{
		return string_6 == "cc885fcf14f6" || (string_6 != null && string_6.StartsWith("cc885fcf14f6-rx", StringComparison.Ordinal));
	}

	// Token: 0x17000279 RID: 633
	// (get) Token: 0x060031D9 RID: 12761 RVA: 0x00025845 File Offset: 0x00023A45
	// (set) Token: 0x060031DA RID: 12762 RVA: 0x0002584C File Offset: 0x00023A4C
	internal static Class62.Class63 Current { get; private set; }

	// Token: 0x1700027A RID: 634
	// (get) Token: 0x060031DB RID: 12763 RVA: 0x00145834 File Offset: 0x00143A34
	internal static GEnum149 Mode
	{
		get
		{
			if (Class62.nullable_0 == null)
			{
				GClass1494<GEnum149> gclass1494_ = GClass565.gclass1494_0;
				GEnum149 genum = (gclass1494_ != null) ? gclass1494_.GetValue() : GEnum149.Osu;
				Class62.nullable_0 = new GEnum149?((genum < GEnum149.Osu || genum > GEnum149.OsuMania) ? GEnum149.Osu : genum);
			}
			return Class62.nullable_0.Value;
		}
	}

	// Token: 0x060031DC RID: 12764 RVA: 0x00145880 File Offset: 0x00143A80
	internal static Class62.Class63 smethod_3(GEnum149 genum149_1)
	{
		if (genum149_1 == Class62.Mode)
		{
			return Class62.Current;
		}
		Class62.Class63 @class;
		if (!Class62.dictionary_10.TryGetValue(genum149_1, out @class))
		{
			@class = Class62.smethod_38(null, null, GClass1486.gclass1494_23.GetValue() ?? string.Empty, genum149_1);
			Class62.dictionary_10[genum149_1] = @class;
		}
		return @class;
	}

	// Token: 0x060031DD RID: 12765 RVA: 0x001458DC File Offset: 0x00143ADC
	internal static void SetMode(GEnum149 genum149_1)
	{
		if (genum149_1 >= GEnum149.Osu && genum149_1 <= GEnum149.OsuMania)
		{
			if (genum149_1 != Class62.Mode)
			{
				Class62.nullable_0 = new GEnum149?(genum149_1);
				Class62.Current = null;
				Class62.dictionary_10.Clear();
				Class62.int_0 = 0;
				Class62.double_0 = -1.0;
				Class62.smethod_6();
				return;
			}
		}
	}

	// Token: 0x060031DE RID: 12766 RVA: 0x00145930 File Offset: 0x00143B30
	internal static string smethod_4(string string_6, GEnum149 genum149_1)
	{
		string_6 = (string_6 ?? string.Empty);
		if (genum149_1 != GEnum149.Osu)
		{
			string str = string_6;
			string str2 = "\u001f";
			int num = (int)genum149_1;
			return str + str2 + num.ToString();
		}
		return string_6;
	}

	// Token: 0x1700027B RID: 635
	// (get) Token: 0x060031DF RID: 12767 RVA: 0x00025854 File Offset: 0x00023A54
	internal static GClass1283 CurrentStats
	{
		get
		{
			if (Class62.Current != null && Class62.smethod_5(Class62.Current))
			{
				return Class62.smethod_76(Class62.Current);
			}
			return null;
		}
	}

	// Token: 0x060031E0 RID: 12768 RVA: 0x00025875 File Offset: 0x00023A75
	private static bool smethod_5(Class62.Class63 class63_0)
	{
		return class63_0.int_0 > 0 || (Class62.Mode != GEnum149.Osu && !string.IsNullOrEmpty(GClass1486.gclass1494_23.GetValue()));
	}

	// Token: 0x060031E1 RID: 12769 RVA: 0x0002589D File Offset: 0x00023A9D
	internal static void smethod_6()
	{
		if (Class62.bool_4)
		{
			return;
		}
		Class62.bool_4 = true;
		GClass621 gclass621_ = GClass1187.gclass621_0;
		GDelegate130 gdelegate130_;
		if ((gdelegate130_ = Class62.<>O.<0>__Refresh) == null)
		{
			gdelegate130_ = (Class62.<>O.<0>__Refresh = new GDelegate130(Class62.Refresh));
		}
		gclass621_.method_1(gdelegate130_, 600, false);
	}

	// Token: 0x060031E2 RID: 12770 RVA: 0x000258D9 File Offset: 0x00023AD9
	private static void smethod_7()
	{
		if (Class62.bool_4)
		{
			return;
		}
		Class62.bool_4 = true;
		GClass621 gclass621_ = GClass1187.gclass621_0;
		GDelegate130 gdelegate130_;
		if ((gdelegate130_ = Class62.<>O.<0>__Refresh) == null)
		{
			gdelegate130_ = (Class62.<>O.<0>__Refresh = new GDelegate130(Class62.Refresh));
		}
		gclass621_.method_1(gdelegate130_, 2000, false);
	}

	// Token: 0x060031E3 RID: 12771 RVA: 0x00145964 File Offset: 0x00143B64
	internal static void Refresh()
	{
		if (GClass1187.genum113_1 == GEnum113.Play)
		{
			Class62.bool_4 = true;
			GClass621 gclass621_ = GClass1187.gclass621_0;
			GDelegate130 gdelegate130_;
			if ((gdelegate130_ = Class62.<>O.<0>__Refresh) == null)
			{
				gdelegate130_ = (Class62.<>O.<0>__Refresh = new GDelegate130(Class62.Refresh));
			}
			gclass621_.method_1(gdelegate130_, 2000, false);
			return;
		}
		Class62.bool_4 = false;
		try
		{
			if (!Class62.bool_5)
			{
				Class62.bool_5 = true;
				GClass1486.gclass1491_7.SubscribeChanged(delegate(object sender, EventArgs e)
				{
					Class62.smethod_6();
				});
				GClass1491[] array;
				if (!GClass1486.gclass1491_17.method_0())
				{
					bool flag = GClass1486.gclass1491_8.method_0();
					array = Class62.smethod_65();
					for (int i = 0; i < array.Length; i++)
					{
						array[i].method_1(flag);
					}
					GClass1486.gclass1491_17.method_1(true);
				}
				array = Class62.smethod_65();
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SubscribeChanged(delegate(object sender, EventArgs e)
					{
						Class62.smethod_6();
					});
				}
				GClass1486.gclass1491_16.SubscribeChanged(delegate(object sender, EventArgs e)
				{
					Class62.smethod_6();
				});
				GClass1486.gclass1491_18.SubscribeChanged(delegate(object sender, EventArgs e)
				{
					Class62.smethod_6();
				});
				GClass1486.gclass1491_19.SubscribeChanged(delegate(object sender, EventArgs e)
				{
					Class62.smethod_6();
				});
				GClass1486.gclass1493_0.SubscribeChanged(delegate(object sender, EventArgs e)
				{
					Class62.smethod_6();
				});
				array = new GClass1491[]
				{
					GClass1486.gclass1491_28,
					GClass1486.gclass1491_29,
					GClass1486.gclass1491_30,
					GClass1486.gclass1491_31,
					GClass1486.gclass1491_32
				};
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SubscribeChanged(delegate(object sender, EventArgs e)
					{
						Class62.smethod_6();
					});
				}
				GClass1486.gclass1491_34.SubscribeChanged(delegate(object sender, EventArgs e)
				{
					Class62.smethod_6();
				});
				GClass1486.gclass1491_33.SubscribeChanged(delegate(object sender, EventArgs e)
				{
					Class62.int_0 = 0;
					Class62.double_0 = -1.0;
					Class62.smethod_6();
				});
				GClass1486.gclass1494_23.SubscribeChanged(delegate(object sender, EventArgs e)
				{
					Class62.Current = null;
					Class62.int_0 = 0;
					Class62.double_0 = -1.0;
					Class62.smethod_6();
				});
			}
			Class62.Class63 @class = Class62.smethod_36(null, null);
			Class62.Current = @class;
			Class62.dictionary_10.Clear();
			if (Class62.bool_2)
			{
				Class62.bool_2 = false;
				GClass928.smethod_16(true);
			}
			Class62.smethod_31();
			Class62.smethod_78();
			Class62.smethod_72(@class);
			string text = string.Concat(new string[]
			{
				@class.double_0.ToString("0.##", CultureInfo.InvariantCulture),
				" pp, ",
				@class.int_0.ToString(),
				" play(s) on ",
				@class.int_1.ToString(),
				" beatmap(s), ",
				@class.int_3.ToString(),
				" still being worked out"
			});
			if (text != Class62.string_5)
			{
				Class62.string_5 = text;
				GClass1479.smethod_4("Local profile: " + text, GEnum206.Runtime, (GEnum245)2);
			}
			if (Class62.smethod_5(@class) && GClass1187.gclass1279_0 != null)
			{
				GClass1187.gclass1279_0.method_11(Class62.smethod_76(@class));
			}
			else
			{
				GClass1279 gclass1279_ = GClass1187.gclass1279_0;
				if (gclass1279_ != null)
				{
					gclass1279_.method_9(true);
				}
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "working out the local profile", GEnum206.Runtime);
		}
	}

	// Token: 0x060031E4 RID: 12772 RVA: 0x00145D2C File Offset: 0x00143F2C
	private static Dictionary<string, int> smethod_8(string string_6)
	{
		Dictionary<string, int> result;
		if (!Class62.dictionary_8.TryGetValue(string_6, out result))
		{
			result = (Class62.dictionary_8[string_6] = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase));
		}
		return result;
	}

	// Token: 0x060031E5 RID: 12773 RVA: 0x00145D60 File Offset: 0x00143F60
	internal static void smethod_9(double double_1, GEnum149 genum149_1)
	{
		string value = GClass1486.gclass1494_23.GetValue();
		if (!string.IsNullOrEmpty(value) && double_1 > 0.0 && double_1 <= 1000.0)
		{
			Class62.smethod_77();
			string key = Class62.smethod_4(value, genum149_1);
			double num;
			Class62.dictionary_6.TryGetValue(key, out num);
			Class62.dictionary_6[key] = num + double_1 / 1000.0;
			Class62.bool_1 = true;
			return;
		}
	}

	// Token: 0x060031E6 RID: 12774 RVA: 0x00145DD4 File Offset: 0x00143FD4
	internal static string smethod_10(string string_6)
	{
		Class62.smethod_77();
		string result;
		if (string_6 != null && Class62.dictionary_7.TryGetValue(string_6, out result))
		{
			return result;
		}
		return null;
	}

	// Token: 0x060031E7 RID: 12775 RVA: 0x00145DFC File Offset: 0x00143FFC
	internal static void smethod_11(string string_6, string string_7)
	{
		if (string.IsNullOrEmpty(string_6))
		{
			return;
		}
		Class62.smethod_77();
		if (string.IsNullOrEmpty(string_7))
		{
			Class62.dictionary_7.Remove(string_6);
		}
		else
		{
			Class62.dictionary_7[string_6] = string_7.ToUpperInvariant();
		}
		Class62.bool_1 = true;
		Class62.smethod_78();
	}

	// Token: 0x060031E8 RID: 12776 RVA: 0x00145E4C File Offset: 0x0014404C
	internal static double smethod_12(string string_6, GEnum149 genum149_1)
	{
		Class62.smethod_77();
		double result;
		if (string_6 != null && Class62.dictionary_6.TryGetValue(Class62.smethod_4(string_6, genum149_1), out result))
		{
			return result;
		}
		return 0.0;
	}

	// Token: 0x060031E9 RID: 12777 RVA: 0x00145E84 File Offset: 0x00144084
	internal static void smethod_13(string string_6)
	{
		string value = GClass1486.gclass1494_23.GetValue();
		if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(string_6))
		{
			Class62.smethod_77();
			Dictionary<string, int> dictionary = Class62.smethod_8(value);
			int num;
			dictionary.TryGetValue(string_6, out num);
			dictionary[string_6] = num + 1;
			Class62.bool_1 = true;
			return;
		}
	}

	// Token: 0x060031EA RID: 12778 RVA: 0x00145ED4 File Offset: 0x001440D4
	internal static List<Class62.Class66> smethod_14(string string_6, GEnum149 genum149_1 = GEnum149.Osu)
	{
		Class62.smethod_77();
		HashSet<string> hashSet = GClass1486.gclass1491_7.method_0() ? null : Class62.smethod_71();
		Class62.<>c__DisplayClass65_0 CS$<>8__locals1;
		CS$<>8__locals1.beatmaps = new Dictionary<string, Class62.Class66>(StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, List<GClass934>> keyValuePair in GClass928.smethod_5(true))
		{
			foreach (GClass934 gclass in keyValuePair.Value)
			{
				if (gclass != null && gclass.genum149_0 == genum149_1 && gclass.bool_1)
				{
					string text = Class62.smethod_69(gclass);
					if (Class62.smethod_25(gclass, text, string_6) && (hashSet == null || !hashSet.Contains(text)))
					{
						Class62.Class66 @class = Class62.smethod_79(keyValuePair.Key, ref CS$<>8__locals1);
						@class.int_0++;
						Class62.Class65 class2;
						if (@class.string_1 == null && Class62.dictionary_0.TryGetValue(text, out class2))
						{
							@class.string_1 = class2.string_1;
						}
					}
				}
			}
		}
		Dictionary<string, int> dictionary;
		if (genum149_1 == GEnum149.Osu && string_6 != null && Class62.dictionary_8.TryGetValue(string_6, out dictionary))
		{
			foreach (KeyValuePair<string, int> keyValuePair2 in dictionary)
			{
				Class62.smethod_79(keyValuePair2.Key, ref CS$<>8__locals1).int_0 += keyValuePair2.Value;
			}
		}
		List<Class62.Class66> list = new List<Class62.Class66>(CS$<>8__locals1.beatmaps.Values);
		foreach (Class62.Class66 class3 in list)
		{
			class3.gclass1051_0 = GClass1507.smethod_7(class3.string_0);
		}
		list.Sort(delegate(Class62.Class66 class66_0, Class62.Class66 class66_1)
		{
			if (class66_1.int_0 == class66_0.int_0)
			{
				return string.CompareOrdinal(class66_0.string_0, class66_1.string_0);
			}
			return class66_1.int_0.CompareTo(class66_0.int_0);
		});
		return list;
	}

	// Token: 0x060031EB RID: 12779 RVA: 0x00146108 File Offset: 0x00144308
	private static HashSet<string> smethod_15(Dictionary<string, HashSet<string>> dictionary_11, string string_6)
	{
		HashSet<string> result;
		if (!dictionary_11.TryGetValue(string_6, out result))
		{
			result = (dictionary_11[string_6] = new HashSet<string>(StringComparer.Ordinal));
		}
		return result;
	}

	// Token: 0x060031EC RID: 12780 RVA: 0x00146134 File Offset: 0x00144334
	internal static List<GClass934> smethod_16(string string_6)
	{
		Class62.smethod_77();
		List<GClass934> list = new List<GClass934>();
		foreach (KeyValuePair<string, List<GClass934>> keyValuePair in GClass928.smethod_5(true))
		{
			foreach (GClass934 gclass in keyValuePair.Value)
			{
				if (gclass != null && Class62.smethod_25(gclass, Class62.smethod_69(gclass), string_6))
				{
					list.Add(gclass);
				}
			}
		}
		return list;
	}

	// Token: 0x060031ED RID: 12781 RVA: 0x001461E8 File Offset: 0x001443E8
	internal static Class62.Class67 smethod_17(GClass934 gclass934_0, string string_6)
	{
		Class62.smethod_77();
		string text = Class62.smethod_69(gclass934_0);
		Class62.Class67 @class = new Class62.Class67
		{
			bool_0 = Class62.smethod_26(string_6, gclass934_0, text),
			bool_1 = Class62.hashSet_4.Contains(text)
		};
		Class62.Class65 class2;
		if (Class62.dictionary_0.TryGetValue(text, out class2))
		{
			@class.nullable_0 = class2.nullable_0;
			@class.string_0 = class2.string_0;
			@class.int_0 = class2.int_0;
			@class.int_1 = class2.int_1;
			@class.string_1 = class2.string_1;
		}
		return @class;
	}

	// Token: 0x060031EE RID: 12782 RVA: 0x00146274 File Offset: 0x00144474
	internal static void smethod_18(GClass934 gclass934_0, Class62.Class67 class67_0)
	{
		Class62.smethod_77();
		Class62.dictionary_9.Remove(gclass934_0);
		string text = Class62.smethod_69(gclass934_0);
		Class62.Class65 @class;
		if (!Class62.dictionary_0.TryGetValue(text, out @class))
		{
			@class = (Class62.dictionary_0[text] = new Class62.Class65());
		}
		if (class67_0.nullable_0 != null && !string.IsNullOrEmpty(class67_0.string_0))
		{
			@class.nullable_0 = class67_0.nullable_0;
			@class.string_0 = class67_0.string_0;
		}
		@class.int_0 = class67_0.int_0;
		@class.int_1 = class67_0.int_1;
		@class.string_1 = class67_0.string_1;
		if (class67_0.bool_0)
		{
			Class62.hashSet_0.Add(text);
		}
		if (class67_0.bool_1)
		{
			Class62.hashSet_4.Add(text);
		}
		Class62.bool_1 = true;
	}

	// Token: 0x060031EF RID: 12783 RVA: 0x00146340 File Offset: 0x00144540
	internal static double? smethod_19(string string_6, GEnum149 genum149_1)
	{
		Class62.smethod_77();
		double value;
		if (!Class62.dictionary_3.TryGetValue(Class62.smethod_4(string_6, genum149_1), out value))
		{
			return null;
		}
		return new double?(value);
	}

	// Token: 0x060031F0 RID: 12784 RVA: 0x00025915 File Offset: 0x00023B15
	internal static void smethod_20(string string_6, double double_1, GEnum149 genum149_1)
	{
		Class62.smethod_77();
		Class62.dictionary_6[Class62.smethod_4(string_6, genum149_1)] = Math.Max(0.0, double_1);
		Class62.bool_1 = true;
	}

	// Token: 0x060031F1 RID: 12785 RVA: 0x00146378 File Offset: 0x00144578
	internal static Dictionary<string, int> smethod_21(string string_6)
	{
		Class62.smethod_77();
		Dictionary<string, int> dictionary;
		if (!Class62.dictionary_8.TryGetValue(string_6 ?? string.Empty, out dictionary))
		{
			return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		}
		return new Dictionary<string, int>(dictionary, StringComparer.OrdinalIgnoreCase);
	}

	// Token: 0x060031F2 RID: 12786 RVA: 0x00025942 File Offset: 0x00023B42
	internal static void smethod_22(string string_6, Dictionary<string, int> dictionary_11)
	{
		Class62.smethod_77();
		Class62.dictionary_8[string_6] = new Dictionary<string, int>(dictionary_11, StringComparer.OrdinalIgnoreCase);
		Class62.bool_1 = true;
	}

	// Token: 0x060031F3 RID: 12787 RVA: 0x00025965 File Offset: 0x00023B65
	internal static void smethod_23(string string_6)
	{
		Class62.smethod_77();
		if (Class62.hashSet_1.Add(string_6) | Class62.hashSet_2.Remove(string_6))
		{
			Class62.bool_1 = true;
		}
	}

	// Token: 0x060031F4 RID: 12788 RVA: 0x0002598B File Offset: 0x00023B8B
	internal static bool smethod_24(GClass934 gclass934_0)
	{
		Class62.smethod_77();
		return gclass934_0 != null && Class62.smethod_25(gclass934_0, Class62.smethod_69(gclass934_0), GClass1486.gclass1494_23.GetValue());
	}

	// Token: 0x060031F5 RID: 12789 RVA: 0x001463B8 File Offset: 0x001445B8
	private static bool smethod_25(GClass934 gclass934_0, string string_6, string string_7)
	{
		HashSet<string> hashSet;
		return string.Equals(gclass934_0.string_1 ?? string.Empty, string_7 ?? string.Empty, StringComparison.OrdinalIgnoreCase) || (string_7 != null && Class62.dictionary_4.TryGetValue(string_7, out hashSet) && hashSet.Contains(string_6));
	}

	// Token: 0x060031F6 RID: 12790 RVA: 0x00146404 File Offset: 0x00144604
	private static bool smethod_26(string string_6, GClass934 gclass934_0, string string_7)
	{
		if (string.Equals(gclass934_0.string_1 ?? string.Empty, string_6 ?? string.Empty, StringComparison.OrdinalIgnoreCase))
		{
			return Class62.hashSet_0.Contains(string_7);
		}
		HashSet<string> hashSet;
		return string_6 != null && Class62.dictionary_5.TryGetValue(string_6, out hashSet) && hashSet.Contains(string_7);
	}

	// Token: 0x060031F7 RID: 12791 RVA: 0x0014645C File Offset: 0x0014465C
	internal static bool smethod_27(GClass934 gclass934_0, string string_6)
	{
		Class62.smethod_77();
		if (gclass934_0 != null && gclass934_0.bool_1 && (gclass934_0.gclass615_0 & Class62.Excluded) == GEnum148.None)
		{
			string text = Class62.smethod_69(gclass934_0);
			return Class62.smethod_25(gclass934_0, text, string_6) && Class62.smethod_66(gclass934_0) && !Class62.smethod_26(string_6, gclass934_0, text) && (GClass1486.gclass1491_7.method_0() || gclass934_0.long_0 > 0L || !Class62.smethod_71().Contains(text));
		}
		return false;
	}

	// Token: 0x060031F8 RID: 12792 RVA: 0x000259AD File Offset: 0x00023BAD
	internal static void smethod_28(GClass934 gclass934_0)
	{
		if (gclass934_0 != null)
		{
			Class62.dictionary_9.Remove(gclass934_0);
		}
	}

	// Token: 0x060031F9 RID: 12793 RVA: 0x001464E4 File Offset: 0x001446E4
	internal static double? smethod_29(GClass934 gclass934_0)
	{
		Class62.smethod_77();
		Class62.Class65 @class;
		if (gclass934_0 != null && Class62.dictionary_0.TryGetValue(Class62.smethod_69(gclass934_0), out @class) && @class.method_0(gclass934_0))
		{
			return @class.nullable_0;
		}
		return null;
	}

	// Token: 0x060031FA RID: 12794 RVA: 0x000259BE File Offset: 0x00023BBE
	internal static bool smethod_30(GClass934 gclass934_0)
	{
		Class62.smethod_77();
		return gclass934_0 != null && Class62.smethod_26(GClass1486.gclass1494_23.GetValue(), gclass934_0, Class62.smethod_69(gclass934_0));
	}

	// Token: 0x060031FB RID: 12795 RVA: 0x00146528 File Offset: 0x00144728
	private static void smethod_31()
	{
		if (GClass928.HasUnsavedChanges)
		{
			return;
		}
		HashSet<string> live = new HashSet<string>(StringComparer.Ordinal);
		HashSet<GClass934> hashSet = new HashSet<GClass934>();
		foreach (KeyValuePair<string, List<GClass934>> keyValuePair in GClass928.smethod_5(true))
		{
			foreach (GClass934 gclass in keyValuePair.Value)
			{
				if (gclass != null)
				{
					hashSet.Add(gclass);
					live.Add(Class62.smethod_69(gclass));
				}
			}
		}
		if (live.Count == 0)
		{
			return;
		}
		foreach (GClass934 gclass2 in new List<GClass934>(Class62.dictionary_9.Keys))
		{
			if (!hashSet.Contains(gclass2))
			{
				Class62.dictionary_9.Remove(gclass2);
			}
		}
		foreach (string text in new List<string>(Class62.dictionary_0.Keys))
		{
			if (!live.Contains(text))
			{
				Class62.dictionary_0.Remove(text);
				Class62.bool_1 = true;
			}
		}
		if (Class62.hashSet_0.RemoveWhere((string string_0) => !live.Contains(string_0)) > 0)
		{
			Class62.bool_1 = true;
		}
		if (Class62.hashSet_4.RemoveWhere((string string_0) => !live.Contains(string_0)) > 0)
		{
			Class62.bool_1 = true;
		}
		Predicate<string> <>9__2;
		foreach (HashSet<string> hashSet2 in Class62.dictionary_4.Values)
		{
			Predicate<string> match;
			if ((match = <>9__2) == null)
			{
				match = (<>9__2 = ((string string_0) => !live.Contains(string_0)));
			}
			if (hashSet2.RemoveWhere(match) > 0)
			{
				Class62.bool_1 = true;
			}
		}
		Predicate<string> <>9__3;
		foreach (HashSet<string> hashSet3 in Class62.dictionary_5.Values)
		{
			Predicate<string> match2;
			if ((match2 = <>9__3) == null)
			{
				match2 = (<>9__3 = ((string string_0) => !live.Contains(string_0)));
			}
			if (hashSet3.RemoveWhere(match2) > 0)
			{
				Class62.bool_1 = true;
			}
		}
	}

	// Token: 0x060031FC RID: 12796 RVA: 0x001467EC File Offset: 0x001449EC
	internal static bool smethod_32(GClass934 gclass934_0)
	{
		Class62.smethod_77();
		if (gclass934_0 != null && string.Equals(gclass934_0.string_1 ?? string.Empty, GClass1486.gclass1494_23.GetValue() ?? string.Empty, StringComparison.OrdinalIgnoreCase))
		{
			Class62.smethod_71();
			return !Class62.bool_3;
		}
		return false;
	}

	// Token: 0x060031FD RID: 12797 RVA: 0x000259E0 File Offset: 0x00023BE0
	internal static bool smethod_33(string string_6)
	{
		Class62.smethod_77();
		return Class62.hashSet_3.Contains(string_6);
	}

	// Token: 0x060031FE RID: 12798 RVA: 0x0014683C File Offset: 0x00144A3C
	internal static void smethod_34(GClass934 gclass934_0)
	{
		if (!Class62.smethod_32(gclass934_0))
		{
			return;
		}
		string text = Class62.smethod_69(gclass934_0);
		bool flag;
		if (flag = Class62.smethod_71().Contains(text))
		{
			Class62.hashSet_3.Add(text);
		}
		GClass928.smethod_21(gclass934_0.string_0, text, flag);
		Class62.dictionary_0.Remove(text);
		Class62.hashSet_0.Remove(text);
		foreach (HashSet<string> hashSet in Class62.dictionary_4.Values)
		{
			hashSet.Remove(text);
		}
		foreach (HashSet<string> hashSet2 in Class62.dictionary_5.Values)
		{
			hashSet2.Remove(text);
		}
		Class62.dictionary_9.Remove(gclass934_0);
		Class62.bool_1 = true;
		Class62.smethod_78();
		GClass928.smethod_16(true);
	}

	// Token: 0x060031FF RID: 12799 RVA: 0x00146948 File Offset: 0x00144B48
	internal static void smethod_35(GClass934 gclass934_0, bool bool_6)
	{
		Class62.smethod_77();
		string item = Class62.smethod_69(gclass934_0);
		string text = GClass1486.gclass1494_23.GetValue() ?? string.Empty;
		HashSet<string> hashSet = string.Equals(gclass934_0.string_1 ?? string.Empty, text, StringComparison.OrdinalIgnoreCase) ? Class62.hashSet_0 : Class62.smethod_15(Class62.dictionary_5, text);
		if (bool_6 ? hashSet.Add(item) : hashSet.Remove(item))
		{
			Class62.bool_1 = true;
		}
	}

	// Token: 0x06003200 RID: 12800 RVA: 0x000259F2 File Offset: 0x00023BF2
	internal static Class62.Class63 smethod_36(GClass934 gclass934_0, double? nullable_1)
	{
		return Class62.smethod_37(gclass934_0, nullable_1, GClass1486.gclass1494_23.GetValue() ?? string.Empty);
	}

	// Token: 0x06003201 RID: 12801 RVA: 0x00025A0E File Offset: 0x00023C0E
	internal static Class62.Class63 smethod_37(GClass934 gclass934_0, double? nullable_1, string string_6)
	{
		return Class62.smethod_38(gclass934_0, nullable_1, string_6, (gclass934_0 != null) ? gclass934_0.genum149_0 : Class62.Mode);
	}

	// Token: 0x06003202 RID: 12802 RVA: 0x001469BC File Offset: 0x00144BBC
	internal static Class62.Class63 smethod_38(GClass934 gclass934_0, double? nullable_1, string string_6, GEnum149 genum149_1)
	{
		Class62.smethod_77();
		Class62.Class68 @class = new Class62.Class68
		{
			genum149_0 = genum149_1,
			string_0 = string_6,
			gclass934_0 = gclass934_0,
			nullable_0 = nullable_1,
			bool_0 = GClass1486.gclass1491_8.method_0(),
			hashSet_0 = (GClass1486.gclass1491_7.method_0() ? null : Class62.smethod_71()),
			bool_1 = GClass1486.gclass1491_28.method_0(),
			bool_2 = GClass1486.gclass1491_29.method_0(),
			bool_3 = GClass1486.gclass1491_30.method_0(),
			bool_4 = GClass1486.gclass1491_31.method_0(),
			bool_5 = GClass1486.gclass1491_32.method_0(),
			hashSet_1 = Class62.smethod_71()
		};
		Class62.Class63 class2 = new Class62.Class63();
		List<Class62.Class64> list = new List<Class62.Class64>();
		Dictionary<string, Class62.Class64> dictionary = new Dictionary<string, Class62.Class64>(StringComparer.Ordinal);
		Dictionary<string, long> dictionary2 = new Dictionary<string, long>(StringComparer.Ordinal);
		bool flag = gclass934_0 == null;
		foreach (KeyValuePair<string, List<GClass934>> keyValuePair in GClass928.smethod_5(true))
		{
			List<GClass934> list2 = keyValuePair.Value;
			if (!flag && keyValuePair.Key == gclass934_0.string_0)
			{
				list2 = new List<GClass934>(list2)
				{
					gclass934_0
				};
				flag = true;
			}
			Class62.smethod_39(keyValuePair.Key, list2, @class, class2, list, dictionary, dictionary2);
		}
		if (!flag)
		{
			Class62.smethod_39(gclass934_0.string_0, new List<GClass934>
			{
				gclass934_0
			}, @class, class2, list, dictionary, dictionary2);
		}
		foreach (long num in dictionary2.Values)
		{
			class2.long_1 += num;
		}
		class2.list_0.AddRange(dictionary.Values);
		class2.list_0.Sort((Class62.Class64 class64_0, Class62.Class64 class64_1) => class64_1.double_0.CompareTo(class64_0.double_0));
		double num2 = 1.0;
		double num3 = 0.0;
		double num4 = 0.0;
		foreach (Class62.Class64 class3 in class2.list_0)
		{
			class3.double_2 = num2;
			class2.double_0 += class3.double_0 * num2;
			num4 += class3.double_1 * num2;
			num3 += num2;
			num2 *= 0.95;
		}
		class2.int_1 = class2.list_0.Count;
		class2.int_4 = class2.list_0.FindAll((Class62.Class64 class64_0) => class64_0.bool_1).Count;
		if (class2.list_0.Count > 0)
		{
			double num5;
			if (Class62.dictionary_3.TryGetValue(Class62.smethod_4(string_6, genum149_1), out num5))
			{
				int num6 = 0;
				foreach (string item in dictionary.Keys)
				{
					if (!@class.hashSet_2.Contains(item))
					{
						num6++;
					}
				}
				class2.double_0 += num5 + Class62.smethod_51(Math.Min(1000.0, Class62.smethod_52(num5) + (double)num6)) - Class62.smethod_51(Class62.smethod_52(num5));
			}
			else
			{
				class2.double_0 += Class62.smethod_51((double)Math.Min(1000, class2.list_0.Count));
			}
			class2.double_1 = num4 / num3;
		}
		list.Sort((Class62.Class64 class64_0, Class62.Class64 class64_1) => class64_1.double_0.CompareTo(class64_0.double_0));
		class2.list_0.AddRange(list);
		return class2;
	}

	// Token: 0x06003203 RID: 12803 RVA: 0x00146DDC File Offset: 0x00144FDC
	private static void smethod_39(string string_6, List<GClass934> list_0, Class62.Class68 class68_0, Class62.Class63 class63_0, List<Class62.Class64> list_1, Dictionary<string, Class62.Class64> dictionary_11, Dictionary<string, long> dictionary_12)
	{
		GClass1051 gclass = null;
		bool flag = false;
		Class62.Class64 @class = null;
		bool flag2 = false;
		long num = -1L;
		int num2 = 0;
		foreach (GClass934 gclass2 in list_0)
		{
			if (gclass2 != null && gclass2.genum149_0 == class68_0.genum149_0 && gclass2.bool_1 && (gclass2.gclass615_0 & Class62.Excluded) == GEnum148.None)
			{
				string text = Class62.smethod_69(gclass2);
				if ((gclass2 == class68_0.gclass934_0 || Class62.smethod_25(gclass2, text, class68_0.string_0)) && Class62.smethod_66(gclass2) && (gclass2 == class68_0.gclass934_0 || class68_0.hashSet_0 == null || gclass2.long_0 > 0L || !class68_0.hashSet_0.Contains(text)))
				{
					class63_0.int_0++;
					class63_0.long_0 += (long)gclass2.GetScore();
					class63_0.int_2 = Math.Max(class63_0.int_2, gclass2.int_0);
					if (!flag)
					{
						flag = true;
						gclass = GClass1507.smethod_7(string_6);
					}
					Class62.Class65 class2;
					Class62.dictionary_0.TryGetValue(text, out class2);
					if (gclass != null && gclass2 != class68_0.gclass934_0)
					{
						class2 = Class62.smethod_40(text, class2, gclass);
					}
					int num3 = (int)((gclass != null) ? gclass.genum215_0 : ((GEnum215)((class2 != null) ? class2.int_0 : -1)));
					if (gclass != null && num3 <= 1 && class2 != null && class2.int_0 > 1)
					{
						num3 = class2.int_0;
					}
					if (num2 <= 0)
					{
						num2 = ((gclass != null) ? gclass.int_2 : ((class2 != null) ? class2.int_1 : 0));
					}
					GEnum215? genum = GClass1291.smethod_0(num2);
					if (genum != null)
					{
						GEnum215 valueOrDefault = genum.GetValueOrDefault();
						if (valueOrDefault > (GEnum215)1)
						{
							num3 = (int)valueOrDefault;
							if (class2 != null && class2.int_0 != num3)
							{
								class2.int_0 = num3;
								Class62.bool_1 = true;
							}
						}
					}
					if (class68_0.method_0(num3))
					{
						if (gclass2 == class68_0.gclass934_0 || !Class62.smethod_26(class68_0.string_0, gclass2, text))
						{
							num = Math.Max(num, (long)gclass2.GetScore());
						}
						if (gclass2 != class68_0.gclass934_0 && class2 != null && class2.string_0 == "mcosu-unchecked" && gclass != null && Class62.smethod_49(gclass2, text, class2, gclass))
						{
							Class62.bool_2 = true;
						}
						double? num4;
						if (gclass2 == class68_0.gclass934_0)
						{
							num4 = class68_0.nullable_0;
						}
						else if (class2 != null && (class2.method_0(gclass2) || (class2.string_0 == "bancho-lazer" && class2.nullable_0 != null)))
						{
							num4 = class2.nullable_0;
						}
						else if (gclass != null)
						{
							bool flag3;
							double? num5;
							if (!(flag3 = Class82.smethod_1(gclass2, gclass)))
							{
								num5 = null;
							}
							else
							{
								GClass934 gclass934_ = gclass2;
								GClass1051 gclass1051_ = gclass;
								Action action_;
								if ((action_ = Class62.<>O.<1>__QueueRefreshAfterPerformance) == null)
								{
									action_ = (Class62.<>O.<1>__QueueRefreshAfterPerformance = new Action(Class62.smethod_7));
								}
								num5 = Class82.Get(gclass934_, gclass1051_, action_);
							}
							num4 = num5;
							if (num4 != null)
							{
								class2.nullable_0 = num4;
								class2.string_0 = Class62.smethod_0(gclass2);
								Class62.bool_1 = true;
							}
							else if (flag3 && !Class82.HasFailed(gclass2, gclass))
							{
								class63_0.int_3++;
								num4 = ((class2 != null) ? class2.nullable_0 : null);
							}
							else if (((class2 != null) ? class2.string_0 : null) == "bancho")
							{
								num4 = class2.nullable_0;
							}
						}
						else
						{
							num4 = ((class2 != null) ? class2.nullable_0 : null);
						}
						if (num4 != null)
						{
							Class62.Class64 class3 = new Class62.Class64();
							class3.gclass934_0 = gclass2;
							class3.string_0 = string_6;
							class3.gclass1051_0 = gclass;
							class3.double_0 = num4.Value;
							class3.double_1 = (double)gclass2.CalculateAccuracy();
							if (gclass == null)
							{
								goto IL_3D6;
							}
							string text2;
							if ((text2 = gclass.string_13) == null)
							{
								goto IL_3D6;
							}
							IL_3E5:
							class3.string_1 = text2;
							class3.int_0 = ((gclass != null) ? gclass.int_2 : ((class2 != null) ? class2.int_1 : 0));
							class3.bool_1 = (gclass2 != class68_0.gclass934_0 && Class62.smethod_48(class2));
							Class62.Class64 class4 = class3;
							if (gclass2 != class68_0.gclass934_0 && Class62.smethod_26(class68_0.string_0, gclass2, text))
							{
								class4.bool_0 = true;
								list_1.Add(class4);
								continue;
							}
							if (@class == null || class4.double_0 > @class.double_0)
							{
								@class = class4;
							}
							flag2 |= (gclass2 != class68_0.gclass934_0 && (gclass2.long_0 > 0L || class68_0.hashSet_1.Contains(text)));
							continue;
							IL_3D6:
							text2 = ((class2 != null) ? class2.string_1 : null);
							goto IL_3E5;
						}
					}
				}
			}
		}
		string text3 = (num2 > 0) ? ("#" + num2.ToString()) : string_6;
		if (flag2)
		{
			class68_0.hashSet_2.Add(text3);
		}
		long num6;
		if (num >= 0L && (!dictionary_12.TryGetValue(text3, out num6) || num > num6))
		{
			dictionary_12[text3] = num;
		}
		Class62.Class64 class5;
		if (@class != null && (!dictionary_11.TryGetValue(text3, out class5) || @class.double_0 > class5.double_0))
		{
			dictionary_11[text3] = @class;
		}
	}

	// Token: 0x06003204 RID: 12804 RVA: 0x0014733C File Offset: 0x0014553C
	private static Class62.Class65 smethod_40(string string_6, Class62.Class65 class65_0, GClass1051 gclass1051_0)
	{
		if (class65_0 == null)
		{
			class65_0 = (Class62.dictionary_0[string_6] = new Class62.Class65());
		}
		string b = (gclass1051_0.string_13 ?? string.Empty).Replace('\t', ' ');
		int num = (int)((gclass1051_0.genum215_0 > (GEnum215)1 || class65_0.int_0 <= 1) ? gclass1051_0.genum215_0 : ((GEnum215)class65_0.int_0));
		if (class65_0.int_0 != num || class65_0.int_1 != gclass1051_0.int_2 || class65_0.string_1 != b)
		{
			class65_0.int_0 = num;
			class65_0.int_1 = gclass1051_0.int_2;
			class65_0.string_1 = b;
			Class62.bool_1 = true;
		}
		return class65_0;
	}

	// Token: 0x06003205 RID: 12805 RVA: 0x001473E0 File Offset: 0x001455E0
	internal static void smethod_41(GClass934 gclass934_0, double double_1, bool bool_6)
	{
		Class62.smethod_77();
		string key = Class62.smethod_69(gclass934_0);
		Class62.Class65 @class;
		if (!Class62.dictionary_0.TryGetValue(key, out @class))
		{
			@class = (Class62.dictionary_0[key] = new Class62.Class65());
		}
		if (@class.nullable_0 == null)
		{
			@class.nullable_0 = new double?(double_1);
			@class.string_0 = (bool_6 ? "mcosu" : "mcosu-unchecked");
			Class62.bool_1 = true;
		}
	}

	// Token: 0x06003206 RID: 12806 RVA: 0x00147450 File Offset: 0x00145650
	internal static void smethod_42(GClass934 gclass934_0, double double_1)
	{
		Class62.smethod_77();
		string key = Class62.smethod_46(gclass934_0);
		double num;
		if (!Class62.dictionary_2.TryGetValue(key, out num) || Math.Abs(num - double_1) > 0.0005)
		{
			Class62.dictionary_2[key] = double_1;
			Class62.bool_1 = true;
		}
	}

	// Token: 0x06003207 RID: 12807 RVA: 0x00025A28 File Offset: 0x00023C28
	internal static void smethod_43(GClass934 gclass934_0)
	{
		Class62.smethod_77();
		if (gclass934_0 != null && Class62.hashSet_4.Add(Class62.smethod_69(gclass934_0)))
		{
			Class62.bool_1 = true;
		}
	}

	// Token: 0x06003208 RID: 12808 RVA: 0x00025A4A File Offset: 0x00023C4A
	internal static bool smethod_44(GClass934 gclass934_0)
	{
		Class62.smethod_77();
		return gclass934_0 != null && (gclass934_0.gclass615_0 & GEnum148.Relax) != GEnum148.None && Class62.hashSet_4.Contains(Class62.smethod_69(gclass934_0));
	}

	// Token: 0x06003209 RID: 12809 RVA: 0x001474A0 File Offset: 0x001456A0
	internal static double? smethod_45(GClass934 gclass934_0)
	{
		Class62.smethod_77();
		double value;
		if (gclass934_0 != null && Class62.dictionary_2.TryGetValue(Class62.smethod_46(gclass934_0), out value))
		{
			return new double?(value);
		}
		return null;
	}

	// Token: 0x0600320A RID: 12810 RVA: 0x001474DC File Offset: 0x001456DC
	private static string smethod_46(GClass934 gclass934_0)
	{
		string text = Class62.smethod_1(gclass934_0);
		if (text.Length != 0)
		{
			return Class62.smethod_69(gclass934_0) + "|" + text;
		}
		return Class62.smethod_69(gclass934_0);
	}

	// Token: 0x0600320B RID: 12811 RVA: 0x00025A79 File Offset: 0x00023C79
	internal static void smethod_47(GClass934 gclass934_0, float float_0, float float_1, float float_2, float float_3)
	{
		Class62.smethod_77();
		Class62.dictionary_1[Class62.smethod_69(gclass934_0)] = new float[]
		{
			float_0,
			float_1,
			float_2,
			float_3
		};
		Class62.bool_1 = true;
	}

	// Token: 0x0600320C RID: 12812 RVA: 0x00025AAD File Offset: 0x00023CAD
	private static bool smethod_48(Class62.Class65 class65_0)
	{
		return class65_0 != null && (class65_0.string_0 == "mcosu" || class65_0.string_0 == "mcosu-unchecked");
	}

	// Token: 0x0600320D RID: 12813 RVA: 0x00147510 File Offset: 0x00145710
	private static bool smethod_49(GClass934 gclass934_0, string string_6, Class62.Class65 class65_0, GClass1051 gclass1051_0)
	{
		bool result = false;
		float[] array;
		if (Class62.dictionary_1.TryGetValue(string_6, out array))
		{
			bool flag = gclass934_0.gclass1118_0 != null;
			Class72.smethod_4(gclass934_0, gclass1051_0, array[0], array[1], array[2], array[3]);
			result = (!flag && gclass934_0.gclass1118_0 != null);
			Class62.dictionary_1.Remove(string_6);
		}
		class65_0.string_0 = "mcosu";
		Class62.bool_1 = true;
		return result;
	}

	// Token: 0x0600320E RID: 12814 RVA: 0x00147578 File Offset: 0x00145778
	internal static void smethod_50(GClass934 gclass934_0, double double_1, int int_1, int int_2, string string_6, bool bool_6)
	{
		Class62.smethod_77();
		string key = Class62.smethod_69(gclass934_0);
		Class62.Class65 @class;
		if (!Class62.dictionary_0.TryGetValue(key, out @class))
		{
			@class = (Class62.dictionary_0[key] = new Class62.Class65());
		}
		bool flag = double_1 > 0.0 && !double.IsNaN(double_1) && !double.IsInfinity(double_1);
		if (bool_6 && flag)
		{
			@class.nullable_0 = new double?(double_1);
			@class.string_0 = "bancho-lazer";
		}
		else if (@class.nullable_0 == null && flag)
		{
			@class.nullable_0 = new double?(double_1);
			@class.string_0 = "bancho";
		}
		if (@class.int_0 < 0)
		{
			@class.int_0 = int_1;
		}
		if (@class.int_1 <= 0)
		{
			@class.int_1 = int_2;
		}
		if (@class.string_1 == null && !string.IsNullOrEmpty(string_6))
		{
			@class.string_1 = string_6.Replace('\t', ' ');
		}
		Class62.bool_1 = true;
	}

	// Token: 0x0600320F RID: 12815 RVA: 0x00025AD8 File Offset: 0x00023CD8
	private static double smethod_51(double double_1)
	{
		return 416.6666666666667 * (1.0 - Math.Pow(0.995, double_1));
	}

	// Token: 0x06003210 RID: 12816 RVA: 0x00147664 File Offset: 0x00145864
	private static double smethod_52(double double_1)
	{
		double num = double_1 / 416.6666666666667;
		if (num < 1.0 - Math.Pow(0.995, 1000.0))
		{
			return Math.Max(0.0, Math.Log(1.0 - num) / Math.Log(0.995));
		}
		return 1000.0;
	}

	// Token: 0x06003211 RID: 12817 RVA: 0x00025AFD File Offset: 0x00023CFD
	internal static void smethod_53(string string_6, double double_1, GEnum149 genum149_1)
	{
		Class62.smethod_77();
		Class62.dictionary_3[Class62.smethod_4(string_6, genum149_1)] = Math.Max(0.0, double_1);
		Class62.bool_1 = true;
	}

	// Token: 0x06003212 RID: 12818 RVA: 0x00025B2A File Offset: 0x00023D2A
	internal static void Save()
	{
		Class62.smethod_78();
	}

	// Token: 0x06003213 RID: 12819 RVA: 0x001476D8 File Offset: 0x001458D8
	internal static List<string> smethod_54()
	{
		Class62.smethod_77();
		HashSet<string> hashSet = new HashSet<string>(Class62.hashSet_1, StringComparer.OrdinalIgnoreCase);
		string current = GClass1486.gclass1494_23.GetValue();
		if (!string.IsNullOrEmpty(current))
		{
			hashSet.Add(current);
		}
		HashSet<string> hashSet2 = Class62.smethod_71();
		foreach (KeyValuePair<string, List<GClass934>> keyValuePair in GClass928.smethod_5(true))
		{
			foreach (GClass934 gclass in keyValuePair.Value)
			{
				if (gclass != null && !string.IsNullOrEmpty(gclass.string_1) && !hashSet2.Contains(Class62.smethod_69(gclass)))
				{
					hashSet.Add(gclass.string_1);
				}
			}
		}
		hashSet.RemoveWhere((string string_0) => Class62.hashSet_2.Contains(string_0) && !string.Equals(string_0, current, StringComparison.OrdinalIgnoreCase));
		List<string> list = new List<string>(hashSet);
		list.Sort(StringComparer.OrdinalIgnoreCase);
		return list;
	}

	// Token: 0x06003214 RID: 12820 RVA: 0x00147804 File Offset: 0x00145A04
	internal static void smethod_55(string string_6)
	{
		Class62.smethod_77();
		string_6 = (string_6 ?? string.Empty).Trim();
		if (string_6.Length == 0)
		{
			return;
		}
		string value = GClass1486.gclass1494_23.GetValue();
		if (!string.IsNullOrEmpty(value) && Class62.hashSet_1.Add(value))
		{
			Class62.bool_1 = true;
		}
		if (Class62.hashSet_1.Add(string_6) | Class62.hashSet_2.Remove(string_6))
		{
			Class62.bool_1 = true;
		}
		GClass1486.gclass1494_23.SetValue(string_6);
		GClass1279 gclass1279_ = GClass1187.gclass1279_0;
		if (gclass1279_ != null)
		{
			gclass1279_.method_1(string_6);
		}
		Class78.smethod_4();
		Class62.Current = null;
		Class62.Refresh();
		GClass1279 gclass1279_2 = GClass1187.gclass1279_0;
		if (gclass1279_2 == null)
		{
			return;
		}
		gclass1279_2.method_9(true);
	}

	// Token: 0x06003215 RID: 12821 RVA: 0x00025B31 File Offset: 0x00023D31
	internal static int smethod_56(string string_6)
	{
		return Class62.smethod_64(string_6).Count;
	}

	// Token: 0x06003216 RID: 12822 RVA: 0x001478B4 File Offset: 0x00145AB4
	internal static string smethod_57(string string_6, bool bool_6)
	{
		Class62.smethod_77();
		if (string.Equals(string_6, GClass1486.gclass1494_23.GetValue(), StringComparison.OrdinalIgnoreCase))
		{
			return "The profile in use cannot be deleted.";
		}
		if (!bool_6)
		{
			Class62.hashSet_1.Remove(string_6);
			Class62.hashSet_2.Add(string_6);
			Class62.bool_1 = true;
			Class62.smethod_78();
			return null;
		}
		Class62.smethod_71();
		if (Class62.bool_3)
		{
			return "osu!'s score file could not be read. Try again in a moment.";
		}
		List<KeyValuePair<string, GClass934>> list = Class62.smethod_64(string_6);
		List<string> list2 = new List<string>();
		using (Dictionary<string, HashSet<string>>.Enumerator enumerator = Class62.dictionary_4.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<string, HashSet<string>> shared = enumerator.Current;
				if (!string.Equals(shared.Key, string_6, StringComparison.OrdinalIgnoreCase) && list.Exists((KeyValuePair<string, GClass934> keyValuePair_0) => shared.Value.Contains(Class62.smethod_69(keyValuePair_0.Value))))
				{
					list2.Add(shared.Key);
				}
			}
		}
		if (list2.Count > 0)
		{
			return "Its plays are shared with " + string.Join(", ", list2) + " (cloned from it): delete that first.";
		}
		foreach (KeyValuePair<string, GClass934> keyValuePair in list)
		{
			string text = Class62.smethod_69(keyValuePair.Value);
			GClass928.smethod_21(keyValuePair.Key, text, false);
			Class62.dictionary_0.Remove(text);
			Class62.hashSet_0.Remove(text);
			Class62.dictionary_9.Remove(keyValuePair.Value);
		}
		Class62.hashSet_1.Remove(string_6);
		Class62.hashSet_2.Remove(string_6);
		foreach (GEnum149 genum149_ in Class62.genum149_0)
		{
			Class62.dictionary_3.Remove(Class62.smethod_4(string_6, genum149_));
			Class62.dictionary_6.Remove(Class62.smethod_4(string_6, genum149_));
		}
		Class62.dictionary_4.Remove(string_6);
		Class62.dictionary_5.Remove(string_6);
		Class62.dictionary_7.Remove(string_6);
		Class62.dictionary_8.Remove(string_6);
		Class78.Remove(string_6);
		Class62.bool_1 = true;
		Class62.smethod_78();
		GClass928.smethod_16(true);
		return null;
	}

	// Token: 0x06003217 RID: 12823 RVA: 0x00147AF8 File Offset: 0x00145CF8
	internal static bool smethod_58(string string_6)
	{
		string_6 = (string_6 ?? string.Empty).Trim();
		if (Class62.smethod_54().Exists((string string_0) => string.Equals(string_0, string_6, StringComparison.OrdinalIgnoreCase)))
		{
			return true;
		}
		Predicate<GClass934> <>9__1;
		foreach (KeyValuePair<string, List<GClass934>> keyValuePair in GClass928.smethod_5(true))
		{
			List<GClass934> value = keyValuePair.Value;
			Predicate<GClass934> match;
			if ((match = <>9__1) == null)
			{
				match = (<>9__1 = ((GClass934 gclass934_0) => gclass934_0 != null && string.Equals(gclass934_0.string_1 ?? string.Empty, string_6, StringComparison.OrdinalIgnoreCase)));
			}
			if (value.Exists(match))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003218 RID: 12824 RVA: 0x00147BBC File Offset: 0x00145DBC
	internal static int smethod_59(string string_6)
	{
		HashSet<string> hashSet = Class62.smethod_71();
		int num = 0;
		foreach (KeyValuePair<string, List<GClass934>> keyValuePair in GClass928.smethod_5(true))
		{
			foreach (GClass934 gclass in keyValuePair.Value)
			{
				if (gclass != null && string.Equals(gclass.string_1 ?? string.Empty, string_6, StringComparison.OrdinalIgnoreCase) && hashSet.Contains(Class62.smethod_69(gclass)))
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x06003219 RID: 12825 RVA: 0x00147C84 File Offset: 0x00145E84
	internal static int smethod_60(string string_6, string string_7)
	{
		Class62.smethod_77();
		string_7 = (string_7 ?? string.Empty).Trim();
		HashSet<string> hashSet = Class62.smethod_71();
		if (!Class62.bool_0 && !Class62.bool_3)
		{
			int num = 0;
			foreach (KeyValuePair<string, List<GClass934>> keyValuePair in GClass928.smethod_5(true))
			{
				foreach (GClass934 gclass in keyValuePair.Value)
				{
					if (gclass != null && string.Equals(gclass.string_1 ?? string.Empty, string_6, StringComparison.OrdinalIgnoreCase))
					{
						string text = Class62.smethod_69(gclass);
						if (!hashSet.Contains(text))
						{
							gclass.string_1 = string_7;
							Class62.dictionary_9.Remove(gclass);
							string text2 = Class62.smethod_69(gclass);
							Class62.smethod_63(text, text2, true);
							foreach (HashSet<string> hashSet2 in Class62.dictionary_4.Values)
							{
								if (hashSet2.Contains(text))
								{
									hashSet2.Add(text2);
								}
							}
							foreach (HashSet<string> hashSet3 in Class62.dictionary_5.Values)
							{
								if (hashSet3.Contains(text))
								{
									hashSet3.Add(text2);
								}
							}
							num++;
						}
					}
				}
			}
			Class62.hashSet_1.RemoveWhere((string string_0) => string.Equals(string_0, string_6, StringComparison.OrdinalIgnoreCase));
			Class62.hashSet_1.Add(string_7);
			foreach (GEnum149 genum149_ in Class62.genum149_0)
			{
				double value;
				if (Class62.dictionary_3.TryGetValue(Class62.smethod_4(string_6, genum149_), out value))
				{
					Class62.dictionary_3.Remove(Class62.smethod_4(string_6, genum149_));
					Class62.dictionary_3[Class62.smethod_4(string_7, genum149_)] = value;
				}
				double value2;
				if (Class62.dictionary_6.TryGetValue(Class62.smethod_4(string_6, genum149_), out value2))
				{
					Class62.dictionary_6.Remove(Class62.smethod_4(string_6, genum149_));
					Class62.dictionary_6[Class62.smethod_4(string_7, genum149_)] = value2;
				}
			}
			Class78.Move(string_6, string_7);
			string value3;
			if (Class62.dictionary_7.TryGetValue(string_6, out value3))
			{
				Class62.dictionary_7.Remove(string_6);
				Class62.dictionary_7[string_7] = value3;
			}
			Dictionary<string, int> value4;
			if (Class62.dictionary_8.TryGetValue(string_6, out value4))
			{
				Class62.dictionary_8.Remove(string_6);
				Class62.dictionary_8[string_7] = value4;
			}
			foreach (Dictionary<string, HashSet<string>> dictionary in new Dictionary<string, HashSet<string>>[]
			{
				Class62.dictionary_4,
				Class62.dictionary_5
			})
			{
				HashSet<string> value5;
				if (dictionary.TryGetValue(string_6, out value5))
				{
					dictionary.Remove(string_6);
					dictionary[string_7] = value5;
				}
			}
			Class62.bool_1 = true;
			Class62.smethod_78();
			GClass928.smethod_16(true);
			if (string.Equals(GClass1486.gclass1494_23.GetValue() ?? string.Empty, string_6, StringComparison.OrdinalIgnoreCase))
			{
				GClass1486.gclass1494_23.SetValue(string_7);
				GClass1279 gclass1279_ = GClass1187.gclass1279_0;
				if (gclass1279_ != null)
				{
					gclass1279_.method_1(string_7);
				}
				Class62.Current = null;
				Class62.Refresh();
				GClass1279 gclass1279_2 = GClass1187.gclass1279_0;
				if (gclass1279_2 != null)
				{
					gclass1279_2.method_9(true);
				}
			}
			else
			{
				Class62.smethod_6();
			}
			return num;
		}
		return -1;
	}

	// Token: 0x0600321A RID: 12826 RVA: 0x001480BC File Offset: 0x001462BC
	internal static int smethod_61(string string_6, string string_7)
	{
		Class62.smethod_77();
		string_7 = (string_7 ?? string.Empty).Trim();
		if (Class62.bool_0)
		{
			return -1;
		}
		HashSet<string> hashSet = Class62.smethod_15(Class62.dictionary_4, string_7);
		HashSet<string> hashSet2 = Class62.smethod_15(Class62.dictionary_5, string_7);
		foreach (KeyValuePair<string, List<GClass934>> keyValuePair in GClass928.smethod_5(true))
		{
			foreach (GClass934 gclass in keyValuePair.Value)
			{
				if (gclass != null)
				{
					string text = Class62.smethod_69(gclass);
					if (Class62.smethod_25(gclass, text, string_6))
					{
						hashSet.Add(text);
						if (Class62.smethod_26(string_6, gclass, text))
						{
							hashSet2.Add(text);
						}
					}
				}
			}
		}
		Class62.hashSet_1.Add(string_7);
		foreach (GEnum149 genum149_ in Class62.genum149_0)
		{
			double value;
			if (Class62.dictionary_3.TryGetValue(Class62.smethod_4(string_6, genum149_), out value))
			{
				Class62.dictionary_3[Class62.smethod_4(string_7, genum149_)] = value;
			}
			double value2;
			if (Class62.dictionary_6.TryGetValue(Class62.smethod_4(string_6, genum149_), out value2))
			{
				Class62.dictionary_6[Class62.smethod_4(string_7, genum149_)] = value2;
			}
		}
		Class78.Copy(string_6, string_7);
		string value3;
		if (Class62.dictionary_7.TryGetValue(string_6, out value3))
		{
			Class62.dictionary_7[string_7] = value3;
		}
		Dictionary<string, int> dictionary;
		if (Class62.dictionary_8.TryGetValue(string_6, out dictionary))
		{
			Class62.dictionary_8[string_7] = new Dictionary<string, int>(dictionary, StringComparer.OrdinalIgnoreCase);
		}
		Class62.bool_1 = true;
		Class62.smethod_78();
		Class62.smethod_6();
		return hashSet.Count;
	}

	// Token: 0x0600321B RID: 12827 RVA: 0x00148298 File Offset: 0x00146498
	internal static Class62.Class69 smethod_62(string string_6, string string_7)
	{
		Class62.smethod_77();
		string_6 = (string_6 ?? string.Empty).Trim();
		string_7 = (string_7 ?? string.Empty).Trim();
		HashSet<string> hashSet = Class62.smethod_71();
		if (!Class62.bool_0 && !Class62.bool_3 && string_6.Length != 0 && string_7.Length != 0 && !string.Equals(string_6, string_7, StringComparison.OrdinalIgnoreCase))
		{
			Class62.Class69 @class = new Class62.Class69();
			List<KeyValuePair<string, List<GClass934>>> list = GClass928.smethod_5(true);
			HashSet<string> hashSet2 = Class62.smethod_15(Class62.dictionary_4, string_7);
			HashSet<string> hashSet3 = Class62.smethod_15(Class62.dictionary_5, string_7);
			HashSet<string> hashSet4 = new HashSet<string>(StringComparer.Ordinal);
			HashSet<string> hashSet5 = new HashSet<string>(StringComparer.Ordinal);
			foreach (KeyValuePair<string, List<GClass934>> keyValuePair in list)
			{
				foreach (GClass934 gclass in keyValuePair.Value)
				{
					if (gclass != null && string.Equals(gclass.string_1 ?? string.Empty, string_7, StringComparison.OrdinalIgnoreCase))
					{
						hashSet4.Add(Class62.smethod_69(gclass));
						if (gclass.long_0 > 0L)
						{
							hashSet5.Add(keyValuePair.Key + "#" + gclass.long_0.ToString());
						}
					}
				}
			}
			foreach (KeyValuePair<string, List<GClass934>> keyValuePair2 in list)
			{
				foreach (GClass934 gclass2 in keyValuePair2.Value)
				{
					if (gclass2 != null && string.Equals(gclass2.string_1 ?? string.Empty, string_6, StringComparison.OrdinalIgnoreCase))
					{
						string text = Class62.smethod_69(gclass2);
						if (hashSet.Contains(text))
						{
							if (!hashSet2.Contains(text))
							{
								hashSet2.Add(text);
								if (Class62.hashSet_0.Contains(text))
								{
									hashSet3.Add(text);
								}
								@class.int_2++;
							}
						}
						else
						{
							gclass2.string_1 = string_7;
							Class62.dictionary_9.Remove(gclass2);
							string text2 = Class62.smethod_69(gclass2);
							if (hashSet4.Contains(text2) || (gclass2.long_0 > 0L && hashSet5.Contains(keyValuePair2.Key + "#" + gclass2.long_0.ToString())))
							{
								gclass2.string_1 = string_6;
								Class62.dictionary_9.Remove(gclass2);
								GClass928.smethod_21(keyValuePair2.Key, text, true);
								hashSet2.Remove(text);
								hashSet3.Remove(text);
								@class.int_1++;
							}
							else
							{
								Class62.smethod_63(text, text2, true);
								if (hashSet2.Contains(text))
								{
									if (hashSet3.Contains(text))
									{
										Class62.hashSet_0.Add(text2);
									}
									else
									{
										Class62.hashSet_0.Remove(text2);
									}
									hashSet2.Remove(text);
									hashSet3.Remove(text);
								}
								foreach (KeyValuePair<string, HashSet<string>> keyValuePair3 in Class62.dictionary_4)
								{
									if (!string.Equals(keyValuePair3.Key, string_7, StringComparison.OrdinalIgnoreCase) && keyValuePair3.Value.Contains(text))
									{
										keyValuePair3.Value.Add(text2);
									}
								}
								foreach (KeyValuePair<string, HashSet<string>> keyValuePair4 in Class62.dictionary_5)
								{
									if (!string.Equals(keyValuePair4.Key, string_7, StringComparison.OrdinalIgnoreCase) && keyValuePair4.Value.Contains(text))
									{
										keyValuePair4.Value.Add(text2);
									}
								}
								hashSet4.Add(text2);
								if (gclass2.long_0 > 0L)
								{
									hashSet5.Add(keyValuePair2.Key + "#" + gclass2.long_0.ToString());
								}
								@class.int_0++;
							}
						}
					}
				}
			}
			HashSet<string> hashSet6;
			if (Class62.dictionary_4.TryGetValue(string_6, out hashSet6))
			{
				HashSet<string> hashSet7;
				Class62.dictionary_5.TryGetValue(string_6, out hashSet7);
				foreach (string item in hashSet6)
				{
					if (!hashSet4.Contains(item) && !hashSet2.Contains(item))
					{
						hashSet2.Add(item);
						if (hashSet7 != null && hashSet7.Contains(item))
						{
							hashSet3.Add(item);
						}
						@class.int_2++;
					}
				}
			}
			Class62.dictionary_4.Remove(string_6);
			Class62.dictionary_5.Remove(string_6);
			if (hashSet2.Count == 0)
			{
				Class62.dictionary_4.Remove(string_7);
			}
			if (hashSet3.Count == 0)
			{
				Class62.dictionary_5.Remove(string_7);
			}
			foreach (GEnum149 genum149_ in Class62.genum149_0)
			{
				string key = Class62.smethod_4(string_6, genum149_);
				string key2 = Class62.smethod_4(string_7, genum149_);
				double value;
				if (Class62.dictionary_3.TryGetValue(key, out value) && !Class62.dictionary_3.ContainsKey(key2))
				{
					Class62.dictionary_3[key2] = value;
				}
				Class62.dictionary_3.Remove(key);
				double num;
				if (Class62.dictionary_6.TryGetValue(key, out num))
				{
					double num2;
					Class62.dictionary_6[key2] = (Class62.dictionary_6.TryGetValue(key2, out num2) ? num2 : 0.0) + num;
					Class62.dictionary_6.Remove(key);
				}
			}
			string value2;
			if (Class62.dictionary_7.TryGetValue(string_6, out value2))
			{
				if (!Class62.dictionary_7.ContainsKey(string_7))
				{
					Class62.dictionary_7[string_7] = value2;
				}
				Class62.dictionary_7.Remove(string_6);
			}
			Dictionary<string, int> dictionary;
			if (Class62.dictionary_8.TryGetValue(string_6, out dictionary))
			{
				Dictionary<string, int> dictionary2;
				if (!Class62.dictionary_8.TryGetValue(string_7, out dictionary2))
				{
					dictionary2 = (Class62.dictionary_8[string_7] = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase));
				}
				foreach (KeyValuePair<string, int> keyValuePair5 in dictionary)
				{
					int num3;
					dictionary2[keyValuePair5.Key] = (dictionary2.TryGetValue(keyValuePair5.Key, out num3) ? num3 : 0) + keyValuePair5.Value;
				}
				Class62.dictionary_8.Remove(string_6);
			}
			if (Class78.smethod_1(string_7))
			{
				Class78.Remove(string_6);
			}
			else
			{
				Class78.Move(string_6, string_7);
			}
			Class62.hashSet_1.RemoveWhere((string string_0) => string.Equals(string_0, string_6, StringComparison.OrdinalIgnoreCase));
			Class62.hashSet_2.RemoveWhere((string string_0) => string.Equals(string_0, string_6, StringComparison.OrdinalIgnoreCase));
			Class62.hashSet_1.Add(string_7);
			Class62.hashSet_2.RemoveWhere((string string_0) => string.Equals(string_0, string_7, StringComparison.OrdinalIgnoreCase));
			Class62.bool_1 = true;
			Class62.smethod_78();
			GClass928.smethod_16(true);
			GClass1479.smethod_4(string.Concat(new string[]
			{
				"Profiles: merged ",
				string_6,
				" into ",
				string_7,
				": ",
				@class.int_0.ToString(),
				" play(s) moved, ",
				@class.int_1.ToString(),
				" already there, ",
				@class.int_2.ToString(),
				" shared."
			}), GEnum206.Runtime, (GEnum245)2);
			if (string.Equals(GClass1486.gclass1494_23.GetValue() ?? string.Empty, string_6, StringComparison.OrdinalIgnoreCase))
			{
				GClass1486.gclass1494_23.SetValue(string_7);
				GClass1279 gclass1279_ = GClass1187.gclass1279_0;
				if (gclass1279_ != null)
				{
					gclass1279_.method_1(string_7);
				}
				Class78.smethod_4();
				Class62.Current = null;
				Class62.Refresh();
				GClass1279 gclass1279_2 = GClass1187.gclass1279_0;
				if (gclass1279_2 != null)
				{
					gclass1279_2.method_9(true);
				}
			}
			else
			{
				Class62.Current = null;
				Class62.smethod_6();
			}
			return @class;
		}
		return null;
	}

	// Token: 0x0600321C RID: 12828 RVA: 0x00148C74 File Offset: 0x00146E74
	private static void smethod_63(string string_6, string string_7, bool bool_6)
	{
		if (string_6 == string_7)
		{
			return;
		}
		Class62.Class65 @class;
		if (Class62.dictionary_0.TryGetValue(string_6, out @class))
		{
			Dictionary<string, Class62.Class65> dictionary = Class62.dictionary_0;
			Class62.Class65 value;
			if (!bool_6)
			{
				value = @class;
			}
			else
			{
				Class62.Class65 class2 = new Class62.Class65();
				class2.nullable_0 = @class.nullable_0;
				class2.string_0 = @class.string_0;
				class2.int_0 = @class.int_0;
				class2.int_1 = @class.int_1;
				value = class2;
				class2.string_1 = @class.string_1;
			}
			dictionary[string_7] = value;
			if (!bool_6)
			{
				Class62.dictionary_0.Remove(string_6);
			}
		}
		if (Class62.hashSet_0.Contains(string_6))
		{
			Class62.hashSet_0.Add(string_7);
			if (!bool_6)
			{
				Class62.hashSet_0.Remove(string_6);
			}
		}
		if (Class62.hashSet_4.Contains(string_6))
		{
			Class62.hashSet_4.Add(string_7);
			Class62.bool_1 = true;
			if (!bool_6)
			{
				Class62.hashSet_4.Remove(string_6);
			}
		}
		List<KeyValuePair<string, double>> list = new List<KeyValuePair<string, double>>();
		foreach (KeyValuePair<string, double> item in Class62.dictionary_2)
		{
			if (item.Key == string_6 || item.Key.StartsWith(string_6 + "|", StringComparison.Ordinal))
			{
				list.Add(item);
			}
		}
		foreach (KeyValuePair<string, double> keyValuePair in list)
		{
			Class62.dictionary_2[string_7 + keyValuePair.Key.Substring(string_6.Length)] = keyValuePair.Value;
			Class62.bool_1 = true;
			if (!bool_6)
			{
				Class62.dictionary_2.Remove(keyValuePair.Key);
			}
		}
	}

	// Token: 0x0600321D RID: 12829 RVA: 0x00148E44 File Offset: 0x00147044
	private static List<KeyValuePair<string, GClass934>> smethod_64(string string_6)
	{
		List<KeyValuePair<string, GClass934>> list = new List<KeyValuePair<string, GClass934>>();
		HashSet<string> hashSet = Class62.smethod_71();
		foreach (KeyValuePair<string, List<GClass934>> keyValuePair in GClass928.smethod_5(true))
		{
			foreach (GClass934 gclass in keyValuePair.Value)
			{
				if (gclass != null && string.Equals(gclass.string_1, string_6, StringComparison.OrdinalIgnoreCase) && !hashSet.Contains(Class62.smethod_69(gclass)))
				{
					list.Add(new KeyValuePair<string, GClass934>(keyValuePair.Key, gclass));
				}
			}
		}
		return list;
	}

	// Token: 0x0600321E RID: 12830 RVA: 0x00025B3E File Offset: 0x00023D3E
	private static GClass1491[] smethod_65()
	{
		return new GClass1491[]
		{
			GClass1486.gclass1491_9,
			GClass1486.gclass1491_10,
			GClass1486.gclass1491_11,
			GClass1486.gclass1491_12,
			GClass1486.gclass1491_13,
			GClass1486.gclass1491_14,
			GClass1486.gclass1491_15
		};
	}

	// Token: 0x0600321F RID: 12831 RVA: 0x00148F14 File Offset: 0x00147114
	internal static bool smethod_66(GClass934 gclass934_0)
	{
		bool flag = GClass1486.gclass1491_18.method_0();
		GClass1116 gclass1116_ = gclass934_0.gclass1116_0;
		if (!flag && (Class62.smethod_67(gclass934_0) || gclass934_0.gclass1118_0 != null || gclass934_0.bool_6 || gclass934_0.bool_8 || (gclass1116_ != null && (gclass1116_.nullable_0 != null || gclass1116_.gclass1115_0 != null || gclass1116_.genum169_1 == GEnum169.Alternate || gclass1116_.genum169_1 == GEnum169.SingleTap))))
		{
			return false;
		}
		if (Class62.smethod_67(gclass934_0) && !GClass1486.gclass1491_15.method_0())
		{
			return false;
		}
		if (gclass934_0.gclass1118_0 != null && !GClass1486.gclass1491_11.method_0())
		{
			return false;
		}
		if (gclass934_0.bool_6 && !GClass1486.gclass1491_12.method_0())
		{
			return false;
		}
		if (gclass934_0.bool_8 && !GClass1486.gclass1491_16.method_0())
		{
			return false;
		}
		GClass1116 gclass1116_2 = gclass934_0.gclass1116_0;
		return gclass1116_2 == null || ((gclass1116_2.nullable_0 == null || GClass1486.gclass1491_10.method_0()) && (gclass1116_2.gclass1115_0 == null || GClass1486.gclass1491_9.method_0()) && (gclass1116_2.genum169_1 != GEnum169.Alternate || GClass1486.gclass1491_13.method_0()) && (gclass1116_2.genum169_1 != GEnum169.SingleTap || GClass1486.gclass1491_14.method_0()));
	}

	// Token: 0x06003220 RID: 12832 RVA: 0x0014903C File Offset: 0x0014723C
	private static bool smethod_67(GClass934 gclass934_0)
	{
		return gclass934_0.gclass1123_0 != null && Math.Abs(GClass1124.smethod_16(gclass934_0.gclass615_0, gclass934_0.gclass1123_0) - GClass1124.smethod_16(gclass934_0.gclass615_0, null)) > 0.001;
	}

	// Token: 0x06003221 RID: 12833 RVA: 0x0014908C File Offset: 0x0014728C
	internal static bool smethod_68(GClass934 gclass934_0)
	{
		bool flag = gclass934_0.gclass1123_0 != null && Math.Abs(GClass1124.smethod_16(gclass934_0.gclass615_0, gclass934_0.gclass1123_0) - GClass1124.smethod_16(gclass934_0.gclass615_0, null)) > 0.001;
		return (gclass934_0.gclass1116_0 != null && !gclass934_0.gclass1116_0.IsEmpty) || gclass934_0.gclass1118_0 != null || gclass934_0.bool_6 || gclass934_0.bool_8 || flag;
	}

	// Token: 0x06003222 RID: 12834 RVA: 0x00149110 File Offset: 0x00147310
	private static string smethod_69(GClass934 gclass934_0)
	{
		string result;
		if (!Class62.dictionary_9.TryGetValue(gclass934_0, out result))
		{
			result = (Class62.dictionary_9[gclass934_0] = (gclass934_0.method_3() ?? string.Empty));
		}
		return result;
	}

	// Token: 0x06003223 RID: 12835 RVA: 0x00025B7E File Offset: 0x00023D7E
	internal static HashSet<string> smethod_70()
	{
		return Class62.smethod_71();
	}

	// Token: 0x06003224 RID: 12836 RVA: 0x0014914C File Offset: 0x0014734C
	private static HashSet<string> smethod_71()
	{
		try
		{
			string path = Path.Combine(GClass515.InstallDirectory, "scores.db");
			long num = (File.Exists(path) && !string.Equals(Path.GetFullPath(path), Path.GetFullPath(GClass928.smethod_0()), StringComparison.OrdinalIgnoreCase)) ? File.GetLastWriteTimeUtc(path).Ticks : 0L;
			if (Class62.hashSet_5 == null || num != Class62.long_0)
			{
				Class62.hashSet_5 = ((num == 0L) ? new HashSet<string>() : GClass928.smethod_6(path));
				Class62.long_0 = num;
			}
			Class62.bool_3 = false;
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "reading osu!'s scores for the local profile", GEnum206.Runtime);
			Class62.hashSet_5 = (Class62.hashSet_5 ?? new HashSet<string>());
			Class62.bool_3 = true;
		}
		return Class62.hashSet_5;
	}

	// Token: 0x06003225 RID: 12837 RVA: 0x00149218 File Offset: 0x00147418
	private static void smethod_72(Class62.Class63 class63_0)
	{
		if (class63_0.int_3 == 0 && class63_0.int_0 > 0)
		{
			Class60.Get(Class62.smethod_10(GClass1486.gclass1494_23.GetValue()), class63_0.double_0, null, Class62.Mode);
		}
		if (!Class70.Available || class63_0.int_0 == 0 || class63_0.double_0 < 0.01)
		{
			Class62.int_0 = 0;
			Class62.double_0 = -1.0;
			return;
		}
		if (class63_0.int_3 > 0)
		{
			return;
		}
		double num = class63_0.double_0;
		Action action_;
		if ((action_ = Class62.<>O.<2>__OnRankSettled) == null)
		{
			action_ = (Class62.<>O.<2>__OnRankSettled = new Action(Class62.smethod_73));
		}
		int? num2 = Class70.Get(num, action_, Class62.Mode);
		if (num2 != null)
		{
			Class62.smethod_74(class63_0, num2.Value);
		}
	}

	// Token: 0x06003226 RID: 12838 RVA: 0x001492D8 File Offset: 0x001474D8
	private static void smethod_73()
	{
		Class62.Class63 @class = Class62.Current;
		if (@class != null && @class.int_3 <= 0 && @class.int_0 != 0)
		{
			int? num = Class70.Get(@class.double_0, null, Class62.Mode);
			if (num != null)
			{
				Class62.smethod_74(@class, num.Value);
			}
			return;
		}
	}

	// Token: 0x06003227 RID: 12839 RVA: 0x00149328 File Offset: 0x00147528
	private static void smethod_74(Class62.Class63 class63_0, int int_1)
	{
		bool flag = int_1 != Class62.int_0;
		Class62.int_0 = int_1;
		Class62.double_0 = class63_0.double_0;
		if (class63_0 == Class62.Current)
		{
			Class76.Note(Class62.smethod_4(GClass1486.gclass1494_23.GetValue(), Class62.Mode), int_1, class63_0.double_1 * 100.0);
		}
		if (flag && GClass1187.gclass1279_0 != null && class63_0 == Class62.Current)
		{
			GClass1187.gclass1279_0.method_11(Class62.smethod_76(class63_0));
		}
	}

	// Token: 0x06003228 RID: 12840 RVA: 0x001493A4 File Offset: 0x001475A4
	internal static int? smethod_75(double double_1, Action action_0, GEnum149? nullable_1 = null)
	{
		if (!Class70.Available || double_1 < 0.01)
		{
			return null;
		}
		GEnum149 genum = nullable_1 ?? Class62.Mode;
		if (genum == Class62.Mode && Class62.int_0 > 0 && Math.Abs(double_1 - Class62.double_0) < 0.005)
		{
			return new int?(Class62.int_0);
		}
		return Class70.Get(double_1, action_0, genum);
	}

	// Token: 0x06003229 RID: 12841 RVA: 0x00149424 File Offset: 0x00147624
	private static GClass1283 smethod_76(Class62.Class63 class63_0)
	{
		return new GClass1283
		{
			int_3 = -1,
			gclass1284_0 = new GClass1284(GEnum181.Unknown, false, string.Empty, string.Empty, 0, GEnum148.None, Class62.Mode),
			long_0 = class63_0.long_1,
			long_1 = class63_0.long_0,
			float_0 = (float)class63_0.double_1,
			int_1 = class63_0.int_0,
			int_2 = ((!Class70.Available || class63_0.int_0 <= 0) ? 0 : Class62.int_0),
			short_0 = (short)((ushort)Math.Min(65535.0, Math.Round(class63_0.double_0)))
		};
	}

	// Token: 0x1700027C RID: 636
	// (get) Token: 0x0600322A RID: 12842 RVA: 0x00025B85 File Offset: 0x00023D85
	private static string StorePath
	{
		get
		{
			return GClass515.smethod_1("nekiosu.profile");
		}
	}

	// Token: 0x0600322B RID: 12843 RVA: 0x001494CC File Offset: 0x001476CC
	private static void smethod_77()
	{
		if (Class62.dictionary_0 != null)
		{
			return;
		}
		Class62.dictionary_0 = new Dictionary<string, Class62.Class65>(StringComparer.Ordinal);
		Class62.hashSet_0 = new HashSet<string>(StringComparer.Ordinal);
		Class62.hashSet_1 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		Class62.hashSet_2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		Class62.hashSet_3 = new HashSet<string>(StringComparer.Ordinal);
		Class62.dictionary_1 = new Dictionary<string, float[]>(StringComparer.Ordinal);
		Class62.dictionary_2 = new Dictionary<string, double>(StringComparer.Ordinal);
		Class62.hashSet_4 = new HashSet<string>(StringComparer.Ordinal);
		Class62.dictionary_3 = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		Class62.dictionary_4 = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
		Class62.dictionary_5 = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
		Class62.dictionary_6 = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		Class62.dictionary_7 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		Class62.dictionary_8 = new Dictionary<string, Dictionary<string, int>>(StringComparer.OrdinalIgnoreCase);
		try
		{
			if (File.Exists(Class62.StorePath))
			{
				int num = 0;
				foreach (string text in File.ReadAllLines(Class62.StorePath))
				{
					if (text.StartsWith("!", StringComparison.Ordinal))
					{
						Class62.hashSet_0.Add(text.Substring(1));
					}
					else if (text.StartsWith("@", StringComparison.Ordinal))
					{
						if (text.Length > 1)
						{
							Class62.hashSet_1.Add(text.Substring(1));
						}
					}
					else if (text.StartsWith("+", StringComparison.Ordinal))
					{
						if (text.Length > 1)
						{
							Class62.hashSet_4.Add(text.Substring(1));
						}
					}
					else if (text.StartsWith("*", StringComparison.Ordinal))
					{
						string[] array2 = text.Substring(1).Split(new char[]
						{
							'\t'
						});
						double value;
						if (array2.Length == 2 && array2[0].Length > 0 && double.TryParse(array2[1], NumberStyles.Float, CultureInfo.InvariantCulture, out value))
						{
							Class62.dictionary_2[array2[0]] = value;
						}
					}
					else if (text.StartsWith("&", StringComparison.Ordinal))
					{
						string[] array3 = text.Substring(1).Split(new char[]
						{
							'\t'
						});
						float[] array4 = new float[4];
						bool flag = array3.Length == 5 && array3[0].Length > 0;
						int num2 = 0;
						while (flag && num2 < 4)
						{
							flag = float.TryParse(array3[num2 + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out array4[num2]);
							num2++;
						}
						if (flag)
						{
							Class62.dictionary_1[array3[0]] = array4;
						}
					}
					else if (text.StartsWith("x", StringComparison.Ordinal))
					{
						if (text.Length > 1)
						{
							Class62.hashSet_3.Add(text.Substring(1));
						}
					}
					else if (text.StartsWith("-", StringComparison.Ordinal))
					{
						if (text.Length > 1)
						{
							Class62.hashSet_2.Add(text.Substring(1));
						}
					}
					else if (text.StartsWith("$", StringComparison.Ordinal))
					{
						string[] array5 = text.Substring(1).Split(new char[]
						{
							'\t'
						});
						double value2;
						if (array5.Length == 2 && array5[0].Length > 0 && double.TryParse(array5[1], NumberStyles.Float, CultureInfo.InvariantCulture, out value2))
						{
							Class62.dictionary_6[array5[0]] = value2;
						}
					}
					else if (text.StartsWith("^", StringComparison.Ordinal))
					{
						string[] array6 = text.Substring(1).Split(new char[]
						{
							'\t'
						});
						int value3;
						if (array6.Length == 3 && array6[0].Length > 0 && array6[1].Length > 0 && int.TryParse(array6[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out value3))
						{
							Class62.smethod_8(array6[0])[array6[1]] = value3;
						}
					}
					else if (!text.StartsWith("%", StringComparison.Ordinal) && !text.StartsWith("~", StringComparison.Ordinal))
					{
						if (text.StartsWith("=", StringComparison.Ordinal))
						{
							string[] array7 = text.Substring(1).Split(new char[]
							{
								'\t'
							});
							if (array7.Length == 2 && array7[0].Length > 0 && array7[1].Length == 2)
							{
								Class62.dictionary_7[array7[0]] = array7[1].ToUpperInvariant();
							}
						}
						else if (text.StartsWith("#", StringComparison.Ordinal))
						{
							string[] array8 = text.Substring(1).Split(new char[]
							{
								'\t'
							});
							double value4;
							if (array8.Length == 2 && array8[0].Length > 0 && double.TryParse(array8[1], NumberStyles.Float, CultureInfo.InvariantCulture, out value4))
							{
								Class62.dictionary_3[array8[0]] = value4;
							}
						}
						else
						{
							string[] array9 = text.Split(new char[]
							{
								'\t'
							});
							if (array9.Length >= 3 && array9[0].Length != 0)
							{
								Class62.Class65 @class = new Class62.Class65();
								double value5;
								if (array9[1].Length > 0 && double.TryParse(array9[1], NumberStyles.Float, CultureInfo.InvariantCulture, out value5))
								{
									@class.nullable_0 = new double?(value5);
									@class.string_0 = array9[2];
									if (!Class62.smethod_2(array9[2]) && array9[2] != "mcosu" && array9[2] != "mcosu-unchecked" && array9[2] != "bancho" && array9[2] != "bancho-lazer")
									{
										num++;
									}
								}
								if (array9.Length >= 6)
								{
									int num3;
									@class.int_0 = (int.TryParse(array9[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out num3) ? num3 : -1);
									int.TryParse(array9[4], NumberStyles.Integer, CultureInfo.InvariantCulture, out @class.int_1);
									@class.string_1 = ((array9[5].Length > 0) ? array9[5] : null);
								}
								Class62.dictionary_0[array9[0]] = @class;
							}
						}
					}
					else
					{
						string[] array10 = text.Substring(1).Split(new char[]
						{
							'\t'
						});
						if (array10.Length == 2 && array10[0].Length > 0 && array10[1].Length > 0)
						{
							Class62.smethod_15((text[0] == '%') ? Class62.dictionary_4 : Class62.dictionary_5, array10[0]).Add(array10[1]);
						}
					}
				}
				if (num > 0)
				{
					GClass1479.smethod_4("Local profile: the pp calculation changed, " + num.ToString() + " stored value(s) are worked out again (where the beatmap is here).", GEnum206.Runtime, (GEnum245)2);
				}
			}
		}
		catch (Exception exception_)
		{
			Class62.bool_0 = true;
			GClass1479.smethod_3(exception_, "reading nekiosu.profile (it is left as it is until the next start)", GEnum206.Runtime);
		}
	}

	// Token: 0x0600322C RID: 12844 RVA: 0x00149BA0 File Offset: 0x00147DA0
	private static void smethod_78()
	{
		if (Class62.bool_1 && Class62.dictionary_0 != null && !Class62.bool_0)
		{
			Class62.bool_1 = false;
			try
			{
				List<string> list = new List<string>(Class62.dictionary_0.Count + Class62.hashSet_0.Count + Class62.hashSet_1.Count);
				foreach (KeyValuePair<string, Class62.Class65> keyValuePair in Class62.dictionary_0)
				{
					Class62.Class65 value = keyValuePair.Value;
					list.Add(string.Concat(new string[]
					{
						keyValuePair.Key,
						"\t",
						(value.nullable_0 != null) ? value.nullable_0.Value.ToString("0.###", CultureInfo.InvariantCulture) : string.Empty,
						"\t",
						(value.nullable_0 != null) ? value.string_0 : string.Empty,
						"\t",
						value.int_0.ToString(CultureInfo.InvariantCulture),
						"\t",
						value.int_1.ToString(CultureInfo.InvariantCulture),
						"\t",
						value.string_1 ?? string.Empty
					}));
				}
				foreach (string str in Class62.hashSet_0)
				{
					list.Add("!" + str);
				}
				foreach (string str2 in Class62.hashSet_1)
				{
					list.Add("@" + str2);
				}
				foreach (string str3 in Class62.hashSet_2)
				{
					list.Add("-" + str3);
				}
				foreach (string str4 in Class62.hashSet_3)
				{
					list.Add("x" + str4);
				}
				foreach (string str5 in Class62.hashSet_4)
				{
					list.Add("+" + str5);
				}
				foreach (KeyValuePair<string, double> keyValuePair2 in Class62.dictionary_2)
				{
					list.Add("*" + keyValuePair2.Key + "\t" + keyValuePair2.Value.ToString("0.###", CultureInfo.InvariantCulture));
				}
				foreach (KeyValuePair<string, float[]> keyValuePair3 in Class62.dictionary_1)
				{
					list.Add("&" + keyValuePair3.Key + "\t" + string.Join("\t", Array.ConvertAll<float, string>(keyValuePair3.Value, (float float_0) => float_0.ToString("R", CultureInfo.InvariantCulture))));
				}
				foreach (KeyValuePair<string, double> keyValuePair4 in Class62.dictionary_6)
				{
					list.Add("$" + keyValuePair4.Key + "\t" + keyValuePair4.Value.ToString("0.#", CultureInfo.InvariantCulture));
				}
				foreach (KeyValuePair<string, string> keyValuePair5 in Class62.dictionary_7)
				{
					list.Add("=" + keyValuePair5.Key + "\t" + keyValuePair5.Value);
				}
				foreach (KeyValuePair<string, Dictionary<string, int>> keyValuePair6 in Class62.dictionary_8)
				{
					foreach (KeyValuePair<string, int> keyValuePair7 in keyValuePair6.Value)
					{
						list.Add(string.Concat(new string[]
						{
							"^",
							keyValuePair6.Key,
							"\t",
							keyValuePair7.Key,
							"\t",
							keyValuePair7.Value.ToString(CultureInfo.InvariantCulture)
						}));
					}
				}
				foreach (KeyValuePair<string, HashSet<string>> keyValuePair8 in Class62.dictionary_4)
				{
					foreach (string str6 in keyValuePair8.Value)
					{
						list.Add("%" + keyValuePair8.Key + "\t" + str6);
					}
				}
				foreach (KeyValuePair<string, HashSet<string>> keyValuePair9 in Class62.dictionary_5)
				{
					foreach (string str7 in keyValuePair9.Value)
					{
						list.Add("~" + keyValuePair9.Key + "\t" + str7);
					}
				}
				foreach (KeyValuePair<string, double> keyValuePair10 in Class62.dictionary_3)
				{
					list.Add("#" + keyValuePair10.Key + "\t" + keyValuePair10.Value.ToString("0.###", CultureInfo.InvariantCulture));
				}
				string text = Class62.StorePath + ".tmp";
				File.WriteAllLines(text, list);
				if (File.Exists(Class62.StorePath))
				{
					File.Replace(text, Class62.StorePath, null);
				}
				else
				{
					File.Move(text, Class62.StorePath);
				}
			}
			catch (Exception exception_)
			{
				Class62.bool_1 = true;
				GClass1479.smethod_3(exception_, "writing nekiosu.profile", GEnum206.Runtime);
			}
			return;
		}
	}

	// Token: 0x0600322E RID: 12846 RVA: 0x0014A484 File Offset: 0x00148684
	[CompilerGenerated]
	internal static Class62.Class66 smethod_79(string string_6, ref Class62.<>c__DisplayClass65_0 <>c__DisplayClass65_0_0)
	{
		Class62.Class66 result;
		if (!<>c__DisplayClass65_0_0.beatmaps.TryGetValue(string_6, out result))
		{
			Dictionary<string, Class62.Class66> beatmaps = <>c__DisplayClass65_0_0.beatmaps;
			Class62.Class66 @class = new Class62.Class66();
			@class.string_0 = string_6;
			result = @class;
			beatmaps[string_6] = @class;
		}
		return result;
	}

	// Token: 0x040024C6 RID: 9414
	private const string string_0 = "nekiosu.profile";

	// Token: 0x040024C7 RID: 9415
	private const GEnum148 genum148_0 = GEnum148.Autoplay | GEnum148.Relax2 | GEnum148.Cinema | GEnum148.Target;

	// Token: 0x040024C8 RID: 9416
	internal const string string_1 = "mcosu";

	// Token: 0x040024C9 RID: 9417
	internal const string string_2 = "mcosu-unchecked";

	// Token: 0x040024CA RID: 9418
	internal const string string_3 = "bancho-lazer";

	// Token: 0x040024CB RID: 9419
	internal const string string_4 = "bancho";

	// Token: 0x040024CC RID: 9420
	private static bool bool_0;

	// Token: 0x040024CD RID: 9421
	private static Dictionary<string, Class62.Class65> dictionary_0;

	// Token: 0x040024CE RID: 9422
	private static HashSet<string> hashSet_0;

	// Token: 0x040024CF RID: 9423
	private static HashSet<string> hashSet_1;

	// Token: 0x040024D0 RID: 9424
	private static HashSet<string> hashSet_2;

	// Token: 0x040024D1 RID: 9425
	private static HashSet<string> hashSet_3;

	// Token: 0x040024D2 RID: 9426
	private static Dictionary<string, float[]> dictionary_1;

	// Token: 0x040024D3 RID: 9427
	private static Dictionary<string, double> dictionary_2;

	// Token: 0x040024D4 RID: 9428
	private static HashSet<string> hashSet_4;

	// Token: 0x040024D5 RID: 9429
	private static Dictionary<string, double> dictionary_3;

	// Token: 0x040024D6 RID: 9430
	private static Dictionary<string, HashSet<string>> dictionary_4;

	// Token: 0x040024D7 RID: 9431
	private static Dictionary<string, HashSet<string>> dictionary_5;

	// Token: 0x040024D8 RID: 9432
	private static Dictionary<string, double> dictionary_6;

	// Token: 0x040024D9 RID: 9433
	private static Dictionary<string, string> dictionary_7;

	// Token: 0x040024DA RID: 9434
	private static Dictionary<string, Dictionary<string, int>> dictionary_8;

	// Token: 0x040024DB RID: 9435
	private static bool bool_1;

	// Token: 0x040024DC RID: 9436
	private static bool bool_2;

	// Token: 0x040024DD RID: 9437
	private static readonly Dictionary<GClass934, string> dictionary_9 = new Dictionary<GClass934, string>();

	// Token: 0x040024DE RID: 9438
	private static HashSet<string> hashSet_5;

	// Token: 0x040024DF RID: 9439
	private static long long_0 = -1L;

	// Token: 0x040024E0 RID: 9440
	private static bool bool_3;

	// Token: 0x040024E1 RID: 9441
	private static bool bool_4;

	// Token: 0x040024E2 RID: 9442
	private static bool bool_5;

	// Token: 0x040024E3 RID: 9443
	private static string string_5;

	// Token: 0x040024E4 RID: 9444
	private static int int_0;

	// Token: 0x040024E5 RID: 9445
	private static double double_0 = -1.0;

	// Token: 0x040024E7 RID: 9447
	private static GEnum149? nullable_0;

	// Token: 0x040024E8 RID: 9448
	private static readonly Dictionary<GEnum149, Class62.Class63> dictionary_10 = new Dictionary<GEnum149, Class62.Class63>();

	// Token: 0x040024E9 RID: 9449
	private static readonly GEnum149[] genum149_0 = new GEnum149[]
	{
		GEnum149.Osu,
		GEnum149.Taiko,
		GEnum149.CatchTheBeat,
		GEnum149.OsuMania
	};

	// Token: 0x02000671 RID: 1649
	[Attribute2]
	internal sealed class Class63
	{
		// Token: 0x040024EA RID: 9450
		public double double_0;

		// Token: 0x040024EB RID: 9451
		public double double_1;

		// Token: 0x040024EC RID: 9452
		public long long_0;

		// Token: 0x040024ED RID: 9453
		public long long_1;

		// Token: 0x040024EE RID: 9454
		public int int_0;

		// Token: 0x040024EF RID: 9455
		public int int_1;

		// Token: 0x040024F0 RID: 9456
		public int int_2;

		// Token: 0x040024F1 RID: 9457
		public int int_3;

		// Token: 0x040024F2 RID: 9458
		public List<Class62.Class64> list_0 = new List<Class62.Class64>();

		// Token: 0x040024F3 RID: 9459
		public int int_4;
	}

	// Token: 0x02000672 RID: 1650
	[Attribute2]
	internal sealed class Class64
	{
		// Token: 0x040024F4 RID: 9460
		public GClass934 gclass934_0;

		// Token: 0x040024F5 RID: 9461
		public string string_0;

		// Token: 0x040024F6 RID: 9462
		public GClass1051 gclass1051_0;

		// Token: 0x040024F7 RID: 9463
		public double double_0;

		// Token: 0x040024F8 RID: 9464
		public double double_1;

		// Token: 0x040024F9 RID: 9465
		public double double_2;

		// Token: 0x040024FA RID: 9466
		public bool bool_0;

		// Token: 0x040024FB RID: 9467
		public string string_1;

		// Token: 0x040024FC RID: 9468
		public int int_0;

		// Token: 0x040024FD RID: 9469
		public bool bool_1;
	}

	// Token: 0x02000673 RID: 1651
	[Attribute2]
	private sealed class Class65
	{
		// Token: 0x06003231 RID: 12849 RVA: 0x00025BA4 File Offset: 0x00023DA4
		public bool method_0(GClass934 gclass934_0)
		{
			return this.nullable_0 != null && this.string_0 == Class62.smethod_0(gclass934_0);
		}

		// Token: 0x040024FE RID: 9470
		public double? nullable_0;

		// Token: 0x040024FF RID: 9471
		public string string_0;

		// Token: 0x04002500 RID: 9472
		public int int_0 = -1;

		// Token: 0x04002501 RID: 9473
		public int int_1;

		// Token: 0x04002502 RID: 9474
		public string string_1;
	}

	// Token: 0x02000674 RID: 1652
	[Attribute2]
	internal sealed class Class66
	{
		// Token: 0x04002503 RID: 9475
		public string string_0;

		// Token: 0x04002504 RID: 9476
		public GClass1051 gclass1051_0;

		// Token: 0x04002505 RID: 9477
		public string string_1;

		// Token: 0x04002506 RID: 9478
		public int int_0;
	}

	// Token: 0x02000675 RID: 1653
	[Attribute2]
	internal sealed class Class67
	{
		// Token: 0x04002507 RID: 9479
		public double? nullable_0;

		// Token: 0x04002508 RID: 9480
		public string string_0;

		// Token: 0x04002509 RID: 9481
		public int int_0 = -1;

		// Token: 0x0400250A RID: 9482
		public int int_1;

		// Token: 0x0400250B RID: 9483
		public string string_1;

		// Token: 0x0400250C RID: 9484
		public bool bool_0;

		// Token: 0x0400250D RID: 9485
		public bool bool_1;
	}

	// Token: 0x02000676 RID: 1654
	[Attribute2]
	private sealed class Class68
	{
		// Token: 0x06003235 RID: 12853 RVA: 0x0014A4BC File Offset: 0x001486BC
		public bool method_0(int int_0)
		{
			switch (int_0)
			{
			case 2:
			case 3:
				return this.bool_4;
			case 4:
			case 5:
				return this.bool_1;
			case 6:
				return this.bool_3;
			case 7:
				return this.bool_2;
			default:
				return this.bool_5;
			}
		}

		// Token: 0x0400250E RID: 9486
		public GEnum149 genum149_0;

		// Token: 0x0400250F RID: 9487
		public string string_0;

		// Token: 0x04002510 RID: 9488
		public GClass934 gclass934_0;

		// Token: 0x04002511 RID: 9489
		public double? nullable_0;

		// Token: 0x04002512 RID: 9490
		public bool bool_0;

		// Token: 0x04002513 RID: 9491
		public HashSet<string> hashSet_0;

		// Token: 0x04002514 RID: 9492
		public bool bool_1;

		// Token: 0x04002515 RID: 9493
		public bool bool_2;

		// Token: 0x04002516 RID: 9494
		public bool bool_3;

		// Token: 0x04002517 RID: 9495
		public bool bool_4;

		// Token: 0x04002518 RID: 9496
		public bool bool_5;

		// Token: 0x04002519 RID: 9497
		public HashSet<string> hashSet_1;

		// Token: 0x0400251A RID: 9498
		public readonly HashSet<string> hashSet_2 = new HashSet<string>(StringComparer.Ordinal);
	}

	// Token: 0x02000677 RID: 1655
	[Attribute2]
	internal sealed class Class69
	{
		// Token: 0x0400251B RID: 9499
		public int int_0;

		// Token: 0x0400251C RID: 9500
		public int int_1;

		// Token: 0x0400251D RID: 9501
		public int int_2;
	}

	// Token: 0x02000678 RID: 1656
	[CompilerGenerated]
	[Attribute2]
	private static class <>O
	{
		// Token: 0x0400251E RID: 9502
		public static GDelegate130 <0>__Refresh;

		// Token: 0x0400251F RID: 9503
		public static Action <1>__QueueRefreshAfterPerformance;

		// Token: 0x04002520 RID: 9504
		public static Action <2>__OnRankSettled;
	}
}
