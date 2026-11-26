using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

// Token: 0x02000992 RID: 2450
public static class GClass1291
{
	// Token: 0x170002E2 RID: 738
	// (get) Token: 0x060044BC RID: 17596 RVA: 0x00031212 File Offset: 0x0002F412
	// (set) Token: 0x060044BD RID: 17597 RVA: 0x00031219 File Offset: 0x0002F419
	public static int Version { get; private set; }

	// Token: 0x060044BE RID: 17598 RVA: 0x001BEF40 File Offset: 0x001BD140
	public static GEnum215? smethod_0(int int_4)
	{
		GEnum215 value;
		if (int_4 > 0 && GClass1291.dictionary_2.TryGetValue(int_4, out value))
		{
			return new GEnum215?(value);
		}
		return null;
	}

	// Token: 0x060044BF RID: 17599 RVA: 0x001BEF70 File Offset: 0x001BD170
	private static void smethod_1(int int_4, int int_5)
	{
		GEnum215 genum = GClass1291.smethod_20(int_5);
		if (int_4 > 0)
		{
			GEnum215 genum2;
			if (!GClass1291.dictionary_2.TryGetValue(int_4, out genum2) || genum2 != genum)
			{
				GClass1291.dictionary_2[int_4] = genum;
				if (!GClass1291.bool_0)
				{
					GClass1291.bool_0 = true;
					GClass1187.gclass621_0.method_1(delegate
					{
						GClass1291.bool_0 = false;
						Class62.smethod_6();
					}, 10000, false);
				}
				return;
			}
		}
	}

	// Token: 0x060044C0 RID: 17600 RVA: 0x00031221 File Offset: 0x0002F421
	private static GInterface52 smethod_2()
	{
		if (GClass516.FullyOffline)
		{
			return null;
		}
		IEnumerable<GInterface52> source = GClass1290.smethod_0();
		Func<GInterface52, bool> predicate;
		if ((predicate = GClass1291.<>O.<0>__CanUpdateFrom) == null)
		{
			predicate = (GClass1291.<>O.<0>__CanUpdateFrom = new Func<GInterface52, bool>(GClass1291.smethod_7));
		}
		return source.FirstOrDefault(predicate);
	}

	// Token: 0x060044C1 RID: 17601 RVA: 0x00031251 File Offset: 0x0002F451
	public static bool smethod_3(GClass1051 gclass1051_0)
	{
		return gclass1051_0 != null && gclass1051_0.int_2 > 0 && !gclass1051_0.bool_10 && !string.IsNullOrEmpty(gclass1051_0.string_8) && GClass1291.smethod_2() != null;
	}

	// Token: 0x060044C2 RID: 17602 RVA: 0x0003127E File Offset: 0x0002F47E
	public static void smethod_4(GClass1051 gclass1051_0, Action action_0)
	{
		if (!GClass1486.gclass1491_6.method_0() || gclass1051_0 == null || GClass1291.smethod_2() == null)
		{
			return;
		}
		if (gclass1051_0.int_3 > 0)
		{
			GClass1291.smethod_15(gclass1051_0.int_3, action_0);
			return;
		}
		GClass1291.smethod_6(gclass1051_0, action_0);
	}

	// Token: 0x060044C3 RID: 17603 RVA: 0x001BEFE8 File Offset: 0x001BD1E8
	public static void smethod_5(IEnumerable<GClass1051> ienumerable_0)
	{
		if (GClass1486.gclass1491_6.method_0() && GClass1291.smethod_2() != null)
		{
			foreach (GClass1051 gclass in ienumerable_0.ToList<GClass1051>())
			{
				if (gclass.int_3 > 0)
				{
					GClass1291.hashSet_1.Remove(gclass.int_3);
					GClass1291.smethod_15(gclass.int_3, null);
				}
				else
				{
					GClass1291.hashSet_2.Remove(gclass);
					GClass1291.smethod_6(gclass, null);
				}
			}
			return;
		}
	}

	// Token: 0x060044C4 RID: 17604 RVA: 0x001BF088 File Offset: 0x001BD288
	private static bool smethod_6(GClass1051 gclass1051_0, Action action_0)
	{
		if (!GClass1291.hashSet_2.Contains(gclass1051_0) && GClass1187.int_2 >= GClass1291.int_3 && (gclass1051_0.int_2 > 0 || !string.IsNullOrEmpty(gclass1051_0.string_8)))
		{
			GClass1291.hashSet_2.Add(gclass1051_0);
			GClass1291.int_0++;
			GClass1291.smethod_14(gclass1051_0, action_0, GClass1291.smethod_2());
			return true;
		}
		return false;
	}

	// Token: 0x060044C5 RID: 17605 RVA: 0x000312B6 File Offset: 0x0002F4B6
	private static bool smethod_7(GInterface52 ginterface52_0)
	{
		return ginterface52_0.GetBeatmapInfoUrl(1) != null && ginterface52_0.GetBeatmapInfoByHashUrl("0") != null && ginterface52_0.GetOsuFileUrl(1) != null;
	}

	// Token: 0x060044C6 RID: 17606 RVA: 0x001BF0EC File Offset: 0x001BD2EC
	private static string smethod_8(GInterface52 ginterface52_0, GClass1298 gclass1298_0, Exception exception_0, int int_4, string string_0)
	{
		string result;
		try
		{
			if (exception_0 != null)
			{
				result = (GClass1290.smethod_2(exception_0) ? "[]" : null);
			}
			else
			{
				string text = ginterface52_0.ToBeatmapRows(gclass1298_0.method_11(), int_4, string_0);
				result = ((text == null || !text.TrimStart(Array.Empty<char>()).StartsWith("[", StringComparison.Ordinal)) ? null : text);
			}
		}
		catch
		{
			result = null;
		}
		return result;
	}

	// Token: 0x060044C7 RID: 17607 RVA: 0x001BF158 File Offset: 0x001BD358
	private static void smethod_9(GClass1051 gclass1051_0, GEnum215 genum215_0, bool bool_1, string string_0, string string_1)
	{
		bool flag = genum215_0 >= (GEnum215)4 && gclass1051_0.genum215_0 < (GEnum215)4;
		bool flag2 = !bool_1 && gclass1051_0.bool_18;
		if (!flag && !flag2)
		{
			return;
		}
		string[] array = new string[16];
		array[0] = "Beatmap ";
		int num = 1;
		int num2 = gclass1051_0.int_2;
		array[num] = num2.ToString();
		array[2] = " (set ";
		int num3 = 3;
		num2 = gclass1051_0.int_3;
		array[num3] = num2.ToString();
		array[4] = "): ";
		array[5] = string_0;
		array[6] = " made it ";
		array[7] = gclass1051_0.genum215_0.ToString();
		array[8] = (gclass1051_0.bool_18 ? ", update available" : string.Empty);
		array[9] = " (was ";
		array[10] = genum215_0.ToString();
		array[11] = "; local file ";
		array[12] = gclass1051_0.string_8;
		array[13] = ", mirror's ";
		array[14] = (string_1 ?? "not listed");
		array[15] = ")";
		GClass1479.smethod_4(string.Concat(array), GEnum206.Runtime, (GEnum245)2);
	}

	// Token: 0x060044C8 RID: 17608 RVA: 0x001BF268 File Offset: 0x001BD468
	private static void smethod_10(GInterface52 ginterface52_0, string string_0, Exception exception_0)
	{
		GClass1479.smethod_4(string.Concat(new string[]
		{
			"Beatmap status lookup for ",
			string_0,
			" on ",
			ginterface52_0.Name,
			" failed: ",
			(exception_0 != null) ? exception_0.Message : "unreadable answer"
		}), GEnum206.Runtime, (GEnum245)2);
	}

	// Token: 0x060044C9 RID: 17609 RVA: 0x001BF2C0 File Offset: 0x001BD4C0
	private static bool smethod_11(GClass1051 gclass1051_0, string string_0)
	{
		string text = (string_0 != null) ? string_0.Trim() : null;
		string text2 = (gclass1051_0.string_21 ?? string.Empty).Trim();
		return !string.IsNullOrEmpty(text) && text2.Length > text.Length && text2.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	// Token: 0x060044CA RID: 17610 RVA: 0x001BF318 File Offset: 0x001BD518
	private static List<GClass1291.Class122> smethod_12(string string_0)
	{
		List<GClass1291.Class122> list = new List<GClass1291.Class122>();
		GClass497 gclass = Class123.smethod_5(string_0) as GClass497;
		if (gclass == null)
		{
			return list;
		}
		foreach (GClass499 gclass2 in gclass.OfType<GClass499>())
		{
			int? num = GClass1291.smethod_13(gclass2["beatmap_id"]);
			int? num2 = GClass1291.smethod_13(gclass2["approved"]);
			if (num != null && num2 != null)
			{
				GClass501 gclass3 = gclass2["file_md5"] as GClass501;
				string text = ((gclass3 != null) ? gclass3.Value : null) as string;
				List<GClass1291.Class122> list2 = list;
				GClass1291.Class122 @class = new GClass1291.Class122();
				@class.int_0 = num.Value;
				@class.int_1 = GClass1291.smethod_13(gclass2["beatmapset_id"]).GetValueOrDefault();
				@class.int_2 = num2.Value;
				if (text == null)
				{
					goto IL_E9;
				}
				if (text.Length != 32)
				{
					goto IL_E9;
				}
				string string_ = text.ToLowerInvariant();
				IL_EE:
				@class.string_0 = string_;
				GClass501 gclass4 = gclass2["version"] as GClass501;
				@class.string_1 = (((gclass4 != null) ? gclass4.Value : null) as string);
				list2.Add(@class);
				continue;
				IL_E9:
				string_ = string.Empty;
				goto IL_EE;
			}
		}
		return list;
	}

	// Token: 0x060044CB RID: 17611 RVA: 0x001BF478 File Offset: 0x001BD678
	private static int? smethod_13(GClass495 gclass495_0)
	{
		GClass501 gclass = gclass495_0 as GClass501;
		object obj = (gclass != null) ? gclass.Value : null;
		int value;
		if (obj != null && int.TryParse(Convert.ToString(obj, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
		{
			return new int?(value);
		}
		return null;
	}

	// Token: 0x060044CC RID: 17612 RVA: 0x001BF4C8 File Offset: 0x001BD6C8
	private static void smethod_14(GClass1051 gclass1051_0, Action action_0, GInterface52 ginterface52_0)
	{
		GClass1298 gclass = new GClass1298((gclass1051_0.int_2 > 0) ? ginterface52_0.GetBeatmapInfoUrl(gclass1051_0.int_2) : ginterface52_0.GetBeatmapInfoByHashUrl(gclass1051_0.string_8), Array.Empty<object>());
		gclass.method_8(delegate(GClass1298 gclass1298_0, Exception exception_0)
		{
			string response = GClass1291.smethod_8(ginterface52_0, gclass1298_0, exception_0, gclass1051_0.int_2, (gclass1051_0.int_2 > 0) ? null : gclass1051_0.string_8);
			if (response == null)
			{
				GInterface52 mirror = ginterface52_0;
				string str = "beatmap ";
				int num = gclass1051_0.int_2;
				GClass1291.smethod_10(mirror, str + num.ToString(), exception_0);
			}
			GClass1187.gclass621_0.Schedule(delegate()
			{
				if (response == null)
				{
					GInterface52 mirror2 = ginterface52_0;
					Func<GInterface52, bool> func_;
					if ((func_ = GClass1291.<>O.<0>__CanUpdateFrom) == null)
					{
						func_ = (GClass1291.<>O.<0>__CanUpdateFrom = new Func<GInterface52, bool>(GClass1291.smethod_7));
					}
					GInterface52 ginterface = GClass1290.Next(mirror2, func_);
					if (ginterface != null)
					{
						GClass1291.smethod_14(gclass1051_0, action_0, ginterface);
						return;
					}
				}
				GClass1291.int_0--;
				if (response == null)
				{
					GClass1291.hashSet_2.Remove(gclass1051_0);
					GClass1291.int_3 = GClass1187.int_2 + 60000;
					return;
				}
				GEnum215 genum215_ = gclass1051_0.genum215_0;
				bool bool_ = gclass1051_0.bool_18;
				int num2 = gclass1051_0.int_2;
				GClass1291.Class122 @class = GClass1291.smethod_12(response).FirstOrDefault<GClass1291.Class122>();
				if (@class != null && !GClass1291.smethod_23(@class.string_0, gclass1051_0.string_8) && GClass1291.smethod_11(gclass1051_0, @class.string_1))
				{
					gclass1051_0.bool_18 = false;
					gclass1051_0.genum215_0 = (GEnum215)1;
				}
				else if (@class != null)
				{
					gclass1051_0.int_2 = @class.int_0;
					GClass1291.smethod_1(gclass1051_0.int_2, @class.int_2);
					if (@class.int_1 > 0)
					{
						gclass1051_0.int_3 = @class.int_1;
					}
					gclass1051_0.genum215_0 = GClass1291.smethod_20(@class.int_2);
					if (@class.string_0.Length > 0)
					{
						GClass1291.dictionary_0[gclass1051_0.int_2] = @class.string_0;
						gclass1051_0.bool_18 = (!gclass1051_0.bool_10 && !GClass1291.smethod_23(@class.string_0, gclass1051_0.string_8));
						if (gclass1051_0.bool_18)
						{
							gclass1051_0.genum215_0 = (GEnum215)0;
						}
					}
				}
				else
				{
					gclass1051_0.genum215_0 = (GEnum215)1;
				}
				if (genum215_ != gclass1051_0.genum215_0 || bool_ != gclass1051_0.bool_18 || num2 != gclass1051_0.int_2)
				{
					string text;
					GClass1291.smethod_9(gclass1051_0, genum215_, bool_, ginterface52_0.Name, GClass1291.dictionary_0.TryGetValue(gclass1051_0.int_2, out text) ? text : null);
					GClass1291.Version++;
					Action onChanged = action_0;
					if (onChanged == null)
					{
						return;
					}
					onChanged();
				}
			}, false);
		});
		gclass.Start();
	}

	// Token: 0x060044CD RID: 17613 RVA: 0x001BF550 File Offset: 0x001BD750
	private static bool smethod_15(int int_4, Action action_0)
	{
		if (!GClass1291.hashSet_1.Contains(int_4) && GClass1187.int_2 >= GClass1291.int_3)
		{
			GClass1291.hashSet_1.Add(int_4);
			GClass1291.int_0++;
			GClass1291.smethod_16(int_4, action_0, GClass1291.smethod_2());
			return true;
		}
		return false;
	}

	// Token: 0x060044CE RID: 17614 RVA: 0x001BF5A0 File Offset: 0x001BD7A0
	private static void smethod_16(int int_4, Action action_0, GInterface52 ginterface52_0)
	{
		GClass1298 gclass = new GClass1298(ginterface52_0.GetBeatmapSetInfoUrl(int_4), Array.Empty<object>());
		gclass.method_8(delegate(GClass1298 gclass1298_0, Exception exception_0)
		{
			string response = GClass1291.smethod_8(ginterface52_0, gclass1298_0, exception_0, 0, null);
			if (response == null)
			{
				GClass1291.smethod_10(ginterface52_0, "set " + int_4.ToString(), exception_0);
			}
			GClass1187.gclass621_0.Schedule(delegate()
			{
				if (response == null)
				{
					GInterface52 mirror = ginterface52_0;
					Func<GInterface52, bool> func_;
					if ((func_ = GClass1291.<>O.<0>__CanUpdateFrom) == null)
					{
						func_ = (GClass1291.<>O.<0>__CanUpdateFrom = new Func<GInterface52, bool>(GClass1291.smethod_7));
					}
					GInterface52 ginterface = GClass1290.Next(mirror, func_);
					if (ginterface != null)
					{
						GClass1291.smethod_16(int_4, action_0, ginterface);
						return;
					}
				}
				GClass1291.int_0--;
				if (response == null)
				{
					GClass1291.hashSet_1.Remove(int_4);
					GClass1291.int_3 = GClass1187.int_2 + 60000;
					return;
				}
				if (GClass1291.smethod_17(int_4, response, ginterface52_0.Name))
				{
					GClass1291.Version++;
					Action onChanged = action_0;
					if (onChanged == null)
					{
						return;
					}
					onChanged();
				}
			}, false);
		});
		gclass.Start();
	}

	// Token: 0x060044CF RID: 17615 RVA: 0x001BF5FC File Offset: 0x001BD7FC
	private static bool smethod_17(int int_4, string string_0, string string_1)
	{
		Dictionary<int, string[]> dictionary = new Dictionary<int, string[]>();
		Dictionary<string, string[]> dictionary2 = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
		foreach (GClass1291.Class122 @class in GClass1291.smethod_12(string_0))
		{
			string[] array = new string[]
			{
				@class.string_0,
				@class.int_2.ToString(CultureInfo.InvariantCulture),
				@class.int_0.ToString(CultureInfo.InvariantCulture),
				@class.string_1
			};
			dictionary[@class.int_0] = array;
			GClass1291.smethod_1(@class.int_0, @class.int_2);
			if (@class.string_0.Length > 0)
			{
				dictionary2[array[0]] = array;
			}
		}
		bool result = false;
		List<GClass1051> list_ = GClass1507.list_0;
		Predicate<GClass1051> <>9__0;
		Predicate<GClass1051> match;
		if ((match = <>9__0) == null)
		{
			match = (<>9__0 = ((GClass1051 gclass1051_0) => gclass1051_0.int_3 == int_4));
		}
		foreach (GClass1051 gclass in list_.FindAll(match))
		{
			GEnum215 genum215_ = gclass.genum215_0;
			bool bool_ = gclass.bool_18;
			int num = gclass.int_2;
			string[] array2;
			if (!string.IsNullOrEmpty(gclass.string_8) && dictionary2.TryGetValue(gclass.string_8.ToLowerInvariant(), out array2))
			{
				gclass.int_2 = int.Parse(array2[2]);
				GClass1291.dictionary_0[gclass.int_2] = array2[0];
				gclass.bool_18 = false;
				gclass.genum215_0 = GClass1291.smethod_20(int.Parse(array2[1]));
			}
			else if (gclass.int_2 > 0 && dictionary.TryGetValue(gclass.int_2, out array2) && !GClass1291.smethod_11(gclass, array2[3]))
			{
				GClass1291.dictionary_0[gclass.int_2] = array2[0];
				gclass.bool_18 = (array2[0].Length > 0 && !gclass.bool_10 && !GClass1291.smethod_23(array2[0], gclass.string_8));
				gclass.genum215_0 = (gclass.bool_18 ? ((GEnum215)0) : GClass1291.smethod_20(int.Parse(array2[1])));
			}
			else
			{
				gclass.genum215_0 = (GEnum215)1;
				gclass.bool_18 = false;
			}
			if (genum215_ != gclass.genum215_0 || bool_ != gclass.bool_18 || num != gclass.int_2)
			{
				result = true;
				string text;
				GClass1291.smethod_9(gclass, genum215_, bool_, string_1, GClass1291.dictionary_0.TryGetValue(gclass.int_2, out text) ? text : null);
			}
		}
		return result;
	}

	// Token: 0x060044D0 RID: 17616 RVA: 0x001BF8E8 File Offset: 0x001BDAE8
	public static void smethod_18()
	{
		if (GClass1187.int_2 < GClass1291.int_2)
		{
			return;
		}
		GClass1291.int_2 = GClass1187.int_2 + 1500;
		if (GClass1486.gclass1491_6.method_0() && GClass1291.int_0 <= 0 && GClass1187.int_2 >= GClass1291.int_3 && GClass1187.genum113_1 != GEnum113.Play && GClass1187.genum113_1 != GEnum113.Edit && GClass1507.list_0 != null && GClass1291.smethod_2() != null)
		{
			List<GClass1051> list_ = GClass1507.list_0;
			for (int i = 0; i < list_.Count; i++)
			{
				if (GClass1291.int_1 >= list_.Count)
				{
					GClass1291.int_1 = 0;
					if (i > 0)
					{
						break;
					}
				}
				GClass1051 gclass = list_[GClass1291.int_1++];
				if ((gclass.genum215_0 == (GEnum215)6 || (gclass.genum215_0 == (GEnum215)1 && gclass.int_2 > 0)) && gclass.int_3 > 0 && !GClass1291.hashSet_1.Contains(gclass.int_3))
				{
					if (GClass1291.smethod_15(gclass.int_3, null))
					{
						return;
					}
				}
				else if (gclass.genum215_0 == (GEnum215)0 && !gclass.bool_18)
				{
					if (gclass.int_3 > 0)
					{
						GClass1291.hashSet_1.Remove(gclass.int_3);
					}
					else
					{
						GClass1291.hashSet_2.Remove(gclass);
					}
					if ((gclass.int_3 > 0) ? GClass1291.smethod_15(gclass.int_3, null) : GClass1291.smethod_6(gclass, null))
					{
						return;
					}
				}
			}
			GClass1291.int_2 = GClass1187.int_2 + 30000;
			return;
		}
	}

	// Token: 0x060044D1 RID: 17617 RVA: 0x001BFA6C File Offset: 0x001BDC6C
	public static void smethod_19(GClass1051 gclass1051_0, Action<bool, string> action_0)
	{
		GClass1291.<>c__DisplayClass35_0 CS$<>8__locals1 = new GClass1291.<>c__DisplayClass35_0();
		CS$<>8__locals1.beatmap = gclass1051_0;
		CS$<>8__locals1.done = action_0;
		GInterface52 ginterface = GClass1291.smethod_2();
		if (!GClass1291.smethod_3(CS$<>8__locals1.beatmap) || ginterface == null)
		{
			CS$<>8__locals1.done(false, "This beatmap cannot be updated.");
			return;
		}
		CS$<>8__locals1.beatmapId = CS$<>8__locals1.beatmap.int_2;
		if (!GClass1291.hashSet_0.Add(CS$<>8__locals1.beatmapId))
		{
			return;
		}
		GClass1291.dictionary_0.TryGetValue(CS$<>8__locals1.beatmapId, out CS$<>8__locals1.expectedHash);
		CS$<>8__locals1.watching = (GClass1507.fileSystemWatcher_0 != null && GClass1507.fileSystemWatcher_0.EnableRaisingEvents);
		if (CS$<>8__locals1.watching)
		{
			GClass1507.fileSystemWatcher_0.EnableRaisingEvents = false;
		}
		string str = Path.Combine(CS$<>8__locals1.beatmap.method_42(), CS$<>8__locals1.beatmap.string_16);
		CS$<>8__locals1.temporaryPath = str + "_";
		CS$<>8__locals1.method_0(ginterface);
	}

	// Token: 0x060044D2 RID: 17618 RVA: 0x000312DA File Offset: 0x0002F4DA
	private static GEnum215 smethod_20(int int_4)
	{
		switch (int_4)
		{
		case 1:
			return (GEnum215)4;
		case 2:
			return (GEnum215)5;
		case 3:
			return (GEnum215)6;
		case 4:
			return (GEnum215)7;
		default:
			return (GEnum215)2;
		}
	}

	// Token: 0x060044D3 RID: 17619 RVA: 0x001BFB58 File Offset: 0x001BDD58
	private static string smethod_21(string string_0, string string_1, string string_2)
	{
		string result;
		try
		{
			byte[] array = File.ReadAllBytes(string_0);
			if (!Encoding.UTF8.GetString(array, 0, Math.Min(array.Length, 64)).TrimStart(new char[]
			{
				'﻿',
				' ',
				'\r',
				'\n',
				'\t'
			}).StartsWith("osu file format v", StringComparison.Ordinal))
			{
				result = "The mirror did not return a beatmap file.";
			}
			else
			{
				string string_3;
				using (MD5 md = MD5.Create())
				{
					string_3 = BitConverter.ToString(md.ComputeHash(array)).Replace("-", string.Empty).ToLowerInvariant();
				}
				if (!GClass1291.smethod_23(string_3, string_2) && (string.IsNullOrEmpty(string_1) || GClass1291.smethod_23(string_3, string_1)))
				{
					result = null;
				}
				else
				{
					result = "The mirror does not have the new version yet. Try again later.";
				}
			}
		}
		catch (Exception ex)
		{
			result = "Could not read the downloaded file: " + ex.Message;
		}
		return result;
	}

	// Token: 0x060044D4 RID: 17620 RVA: 0x000312FD File Offset: 0x0002F4FD
	private static void smethod_22(bool bool_1)
	{
		if (bool_1 && GClass1507.fileSystemWatcher_0 != null)
		{
			GClass1507.fileSystemWatcher_0.EnableRaisingEvents = true;
		}
	}

	// Token: 0x060044D5 RID: 17621 RVA: 0x00031314 File Offset: 0x0002F514
	private static bool smethod_23(string string_0, string string_1)
	{
		return string.Equals(string_0, string_1, StringComparison.OrdinalIgnoreCase);
	}

	// Token: 0x060044D6 RID: 17622 RVA: 0x001BFC3C File Offset: 0x001BDE3C
	private static void smethod_24(string string_0)
	{
		try
		{
			File.Delete(string_0);
		}
		catch
		{
		}
	}

	// Token: 0x04003288 RID: 12936
	private static readonly Dictionary<int, string> dictionary_0 = new Dictionary<int, string>();

	// Token: 0x04003289 RID: 12937
	private static readonly HashSet<int> hashSet_0 = new HashSet<int>();

	// Token: 0x0400328A RID: 12938
	private static readonly Dictionary<int, GEnum215> dictionary_1 = new Dictionary<int, GEnum215>();

	// Token: 0x0400328B RID: 12939
	private static readonly HashSet<int> hashSet_1 = new HashSet<int>();

	// Token: 0x0400328C RID: 12940
	private static readonly HashSet<GClass1051> hashSet_2 = new HashSet<GClass1051>();

	// Token: 0x0400328D RID: 12941
	private static int int_0;

	// Token: 0x0400328F RID: 12943
	private static readonly Dictionary<int, GEnum215> dictionary_2 = new Dictionary<int, GEnum215>();

	// Token: 0x04003290 RID: 12944
	private static bool bool_0;

	// Token: 0x04003291 RID: 12945
	private static int int_1;

	// Token: 0x04003292 RID: 12946
	private static int int_2;

	// Token: 0x04003293 RID: 12947
	private static int int_3;

	// Token: 0x02000993 RID: 2451
	private sealed class Class122
	{
		// Token: 0x04003294 RID: 12948
		public int int_0;

		// Token: 0x04003295 RID: 12949
		public int int_1;

		// Token: 0x04003296 RID: 12950
		public int int_2;

		// Token: 0x04003297 RID: 12951
		public string string_0;

		// Token: 0x04003298 RID: 12952
		public string string_1;
	}

	// Token: 0x02000994 RID: 2452
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04003299 RID: 12953
		public static Func<GInterface52, bool> <0>__CanUpdateFrom;
	}
}
