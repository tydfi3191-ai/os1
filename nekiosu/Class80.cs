using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200069E RID: 1694
[Attribute2]
internal static class Class80
{
	// Token: 0x060032C5 RID: 12997 RVA: 0x0014DAAC File Offset: 0x0014BCAC
	internal static void smethod_0(GClass934 gclass934_1)
	{
		if (gclass934_1 != null)
		{
			if (gclass934_1 != Class80.gclass934_0)
			{
				Class80.gclass934_0 = gclass934_1;
				try
				{
					GClass1051 gclass;
					if ((gclass = gclass934_1.gclass1051_0) == null)
					{
						gclass = (GClass1507.smethod_7(gclass934_1.string_0) ?? GClass1507.smethod_4());
					}
					GClass1051 gclass1051_ = gclass;
					Class80.Class81 @class = Class80.smethod_1(gclass934_1, gclass1051_);
					@class.dateTime_0 = DateTime.UtcNow;
					@class.string_0 = Class80.smethod_8();
					object obj = Class80.object_0;
					lock (obj)
					{
						Class80.smethod_10();
						Class80.list_0.Insert(0, @class);
						Class80.smethod_9();
						Class80.Save();
					}
					Class80.smethod_2(@class, gclass934_1, gclass1051_);
					GClass1479.smethod_4(string.Concat(new string[]
					{
						"Play submitted locally: ",
						@class.string_2,
						" - ",
						@class.string_3,
						" [",
						@class.string_4,
						"], ",
						@class.bool_2 ? @class.string_6 : (@class.bool_3 ? "quit" : "failed"),
						", ",
						@class.double_0.ToString("0.00", CultureInfo.InvariantCulture),
						"%"
					}), GEnum206.Runtime, (GEnum245)2);
				}
				catch (Exception exception_)
				{
					GClass1479.smethod_3(exception_, "recording a recent play", GEnum206.Runtime);
				}
				return;
			}
		}
	}

	// Token: 0x060032C6 RID: 12998 RVA: 0x0014DC34 File Offset: 0x0014BE34
	internal static Class80.Class81 smethod_1(GClass934 gclass934_1, GClass1051 gclass1051_0)
	{
		Class80.Class81 @class = new Class80.Class81();
		@class.dateTime_0 = gclass934_1.dateTime_0.ToUniversalTime();
		@class.string_1 = gclass934_1.string_0;
		@class.int_0 = ((gclass1051_0 != null) ? gclass1051_0.int_2 : 0);
		@class.int_1 = ((gclass1051_0 != null) ? gclass1051_0.int_3 : -1);
		@class.string_2 = ((gclass1051_0 != null) ? gclass1051_0.string_0 : null);
		@class.string_3 = ((gclass1051_0 != null) ? gclass1051_0.string_3 : null);
		@class.string_4 = ((gclass1051_0 != null) ? gclass1051_0.string_21 : null);
		@class.string_5 = ((gclass1051_0 != null) ? gclass1051_0.string_12 : null);
		@class.genum149_0 = gclass934_1.genum149_0;
		@class.genum148_0 = gclass934_1.gclass615_0;
		GClass1123 gclass1123_ = gclass934_1.gclass1123_0;
		@class.nullable_0 = ((gclass1123_ != null) ? new double?(gclass1123_.Rate) : null);
		GClass1123 gclass1123_2 = gclass934_1.gclass1123_0;
		@class.bool_0 = (gclass1123_2 != null && gclass1123_2.AdjustPitch);
		@class.int_2 = (int)gclass934_1.ushort_1;
		@class.int_3 = (int)gclass934_1.ushort_0;
		@class.int_4 = (int)gclass934_1.ushort_2;
		@class.int_5 = (int)gclass934_1.ushort_3;
		@class.int_6 = (int)gclass934_1.ushort_4;
		@class.int_7 = (int)gclass934_1.ushort_5;
		@class.int_8 = gclass934_1.int_0;
		@class.int_9 = gclass934_1.int_1;
		@class.int_10 = gclass934_1.int_2;
		@class.long_0 = (long)gclass934_1.GetScore();
		@class.double_0 = (double)gclass934_1.CalculateAccuracy() * 100.0;
		@class.string_6 = (gclass934_1.bool_1 ? gclass934_1.CalculateGrade().ToString() : "F");
		@class.bool_2 = gclass934_1.bool_1;
		@class.bool_3 = gclass934_1.bool_2;
		@class.int_11 = gclass934_1.int_4;
		@class.nullable_5 = new GEnum152?(Class95.Current);
		@class.bool_4 = ((gclass934_1.gclass615_0 & GEnum148.Relax) != GEnum148.None && (gclass934_1.bool_9 || Class62.smethod_44(gclass934_1)));
		Class80.Class81 class2 = @class;
		if (gclass1051_0 != null)
		{
			class2.float_0 = gclass1051_0.float_1;
			class2.float_1 = gclass1051_0.float_0;
			class2.float_2 = gclass1051_0.float_3;
			class2.float_3 = gclass1051_0.float_2;
			class2.double_1 = (double)gclass1051_0.method_84().Z;
			class2.int_12 = gclass1051_0.int_11;
		}
		if (gclass934_1.bool_6)
		{
			class2.list_0.Add("NL");
		}
		if (gclass934_1.bool_8)
		{
			class2.list_0.Add("PR");
		}
		if (gclass934_1.gclass1116_0 != null)
		{
			class2.list_0.AddRange(gclass934_1.gclass1116_0.method_0());
		}
		if (gclass934_1.gclass1118_0 != null)
		{
			class2.dictionary_0 = new Dictionary<GEnum170, float>();
			class2.bool_1 = gclass934_1.gclass1118_0.ExtendedLimits;
			foreach (object obj in Enum.GetValues(typeof(GEnum170)))
			{
				GEnum170 genum = (GEnum170)obj;
				float? num = gclass934_1.gclass1118_0.Get(genum);
				if (num != null)
				{
					class2.dictionary_0[genum] = num.Value;
				}
			}
		}
		return class2;
	}

	// Token: 0x060032C7 RID: 12999 RVA: 0x0014DF8C File Offset: 0x0014C18C
	private static void smethod_2(Class80.Class81 class81_0, GClass934 gclass934_1, GClass1051 gclass1051_0)
	{
		if (!Class82.smethod_1(gclass934_1, gclass1051_0))
		{
			return;
		}
		if (!class81_0.bool_2)
		{
			class81_0.nullable_1 = Class58.smethod_4(gclass934_1, (double)gclass934_1.int_4);
		}
		Action fill = null;
		fill = delegate()
		{
			try
			{
				GClass1127 gclass = Class82.smethod_3(gclass934_1, gclass1051_0, fill);
				if (gclass != null)
				{
					object obj = Class80.object_0;
					lock (obj)
					{
						Class80.Class81 entry = class81_0;
						double value = entry.nullable_1.GetValueOrDefault();
						if (entry.nullable_1 == null)
						{
							value = Class82.smethod_10(gclass, gclass934_1);
							entry.nullable_1 = new double?(value);
						}
						Class82.Struct3 @struct;
						class81_0.nullable_2 = Class126.Unchoke(gclass, Class82.smethod_9(gclass934_1), out @struct);
						class81_0.nullable_3 = new double?(Class82.smethod_5(gclass, gclass934_1.gclass615_0));
						class81_0.nullable_4 = new double?(Class82.StarRating(gclass));
						Class80.Class81 entry2 = class81_0;
						GClass1129 gclass2 = gclass as GClass1129;
						entry2.nullable_5 = new GEnum152?((gclass2 != null) ? gclass2.genum152_0 : Class95.Current);
						Class80.Save();
					}
				}
			}
			catch (Exception exception_)
			{
				GClass1479.smethod_3(exception_, "working out a recent play's pp", GEnum206.Runtime);
			}
		};
		fill();
	}

	// Token: 0x060032C8 RID: 13000 RVA: 0x0014E01C File Offset: 0x0014C21C
	internal static List<Class80.Class81> Get(string string_1)
	{
		object obj = Class80.object_0;
		List<Class80.Class81> result;
		lock (obj)
		{
			Class80.smethod_10();
			Class80.smethod_9();
			List<Class80.Class81> list = (from class81_0 in Class80.list_0
			where string.Equals(class81_0.string_0, string_1, StringComparison.Ordinal)
			select class81_0).ToList<Class80.Class81>();
			Action<Class80.Class81> action;
			if ((action = Class80.<>O.<0>__MatchRelaxSystem) == null)
			{
				action = (Class80.<>O.<0>__MatchRelaxSystem = new Action<Class80.Class81>(Class80.smethod_3));
			}
			list.ForEach(action);
			result = list;
		}
		return result;
	}

	// Token: 0x060032C9 RID: 13001 RVA: 0x0014E0AC File Offset: 0x0014C2AC
	private static void smethod_3(Class80.Class81 class81_0)
	{
		GEnum152 genum = Class95.Current;
		if (class81_0.genum149_0 == GEnum149.Osu && Class95.smethod_0(class81_0.genum148_0))
		{
			GEnum152? nullable_ = class81_0.nullable_5;
			GEnum152 genum2 = genum;
			if (!(nullable_.GetValueOrDefault() == genum2 & nullable_ != null))
			{
				class81_0.nullable_1 = null;
				class81_0.nullable_2 = null;
				class81_0.nullable_3 = null;
				class81_0.nullable_4 = null;
				class81_0.nullable_5 = new GEnum152?(genum);
				return;
			}
		}
	}

	// Token: 0x060032CA RID: 13002 RVA: 0x0014E130 File Offset: 0x0014C330
	internal static int smethod_4(List<Class80.Class81> list_1, int int_1)
	{
		Class80.Class81 @class = list_1[int_1];
		int num = 1;
		int num2 = int_1 + 1;
		while (num2 < list_1.Count && list_1[num2].string_1 == @class.string_1 && Class80.smethod_5(list_1[num2], @class))
		{
			num++;
			num2++;
		}
		return num;
	}

	// Token: 0x060032CB RID: 13003 RVA: 0x0014E188 File Offset: 0x0014C388
	private static bool smethod_5(Class80.Class81 class81_0, Class80.Class81 class81_1)
	{
		if (Class80.smethod_6(class81_0.genum148_0) == Class80.smethod_6(class81_1.genum148_0) && Nullable.Equals<double>(class81_0.nullable_0, class81_1.nullable_0) && Class80.smethod_7(class81_0, class81_1))
		{
			return (from string_0 in class81_0.list_0
			orderby string_0
			select string_0).SequenceEqual(from string_0 in class81_1.list_0
			orderby string_0
			select string_0);
		}
		return false;
	}

	// Token: 0x060032CC RID: 13004 RVA: 0x000260A2 File Offset: 0x000242A2
	private static GEnum148 smethod_6(GEnum148 genum148_0)
	{
		if ((genum148_0 & GEnum148.Nightcore) != GEnum148.None)
		{
			genum148_0 = ((genum148_0 & ~GEnum148.Nightcore) | GEnum148.DoubleTime);
		}
		if ((genum148_0 & GEnum148.Perfect) != GEnum148.None)
		{
			genum148_0 = ((genum148_0 & ~GEnum148.Perfect) | GEnum148.SuddenDeath);
		}
		return genum148_0;
	}

	// Token: 0x060032CD RID: 13005 RVA: 0x0014E224 File Offset: 0x0014C424
	private static bool smethod_7(Class80.Class81 class81_0, Class80.Class81 class81_1)
	{
		if (class81_0.dictionary_0 != null && class81_1.dictionary_0 != null)
		{
			return class81_0.dictionary_0.Count == class81_1.dictionary_0.Count && class81_0.dictionary_0.All(delegate(KeyValuePair<GEnum170, float> keyValuePair_0)
			{
				float num;
				return class81_1.dictionary_0.TryGetValue(keyValuePair_0.Key, out num) && num == keyValuePair_0.Value;
			});
		}
		return class81_0.dictionary_0 == null && class81_1.dictionary_0 == null;
	}

	// Token: 0x060032CE RID: 13006 RVA: 0x000260CF File Offset: 0x000242CF
	private static string smethod_8()
	{
		return GClass1486.gclass1494_23.GetValue() ?? string.Empty;
	}

	// Token: 0x060032CF RID: 13007 RVA: 0x0014E2A4 File Offset: 0x0014C4A4
	private static void smethod_9()
	{
		DateTime oldest = DateTime.UtcNow - Class80.timeSpan_0;
		Class80.list_0.RemoveAll((Class80.Class81 class81_0) => class81_0.dateTime_0 < oldest);
		Dictionary<string, int> perProfile = new Dictionary<string, int>(StringComparer.Ordinal);
		Class80.list_0.RemoveAll(delegate(Class80.Class81 class81_0)
		{
			int num;
			perProfile.TryGetValue(class81_0.string_0 ?? string.Empty, out num);
			perProfile[class81_0.string_0 ?? string.Empty] = num + 1;
			return num >= 100;
		});
	}

	// Token: 0x17000281 RID: 641
	// (get) Token: 0x060032D0 RID: 13008 RVA: 0x000260E4 File Offset: 0x000242E4
	private static string FilePath
	{
		get
		{
			return GClass515.smethod_1("nekiosu.recent.json");
		}
	}

	// Token: 0x060032D1 RID: 13009 RVA: 0x0014E30C File Offset: 0x0014C50C
	private static void smethod_10()
	{
		if (Class80.list_0 != null)
		{
			return;
		}
		Class80.list_0 = new List<Class80.Class81>();
		foreach (string text in new string[]
		{
			Class80.FilePath,
			GClass605.smethod_30(Class80.FilePath)
		})
		{
			try
			{
				if (File.Exists(text))
				{
					foreach (GClass495 gclass495_ in ((IEnumerable<GClass495>)GClass495.Parse(File.ReadAllText(text, Encoding.UTF8))))
					{
						Class80.list_0.Add(Class80.smethod_13(gclass495_));
					}
					break;
				}
			}
			catch (Exception exception_)
			{
				Class80.list_0.Clear();
				GClass1479.smethod_3(exception_, "reading " + Path.GetFileName(text), GEnum206.Runtime);
				try
				{
					File.Copy(text, text + ".unreadable", true);
				}
				catch (Exception)
				{
				}
			}
		}
	}

	// Token: 0x060032D2 RID: 13010 RVA: 0x0014E418 File Offset: 0x0014C618
	private static void Save()
	{
		try
		{
			IEnumerable<Class80.Class81> source = Class80.list_0;
			Func<Class80.Class81, GClass499> selector;
			if ((selector = Class80.<>O.<1>__Write) == null)
			{
				selector = (Class80.<>O.<1>__Write = new Func<Class80.Class81, GClass499>(Class80.smethod_11));
			}
			GClass497 gclass = new GClass497(source.Select(selector));
			byte[] bytes = Encoding.UTF8.GetBytes(gclass.ToString((GEnum20)0, Array.Empty<GClass470>()));
			using (GStream17 gstream = new GStream17(Class80.FilePath))
			{
				gstream.Write(bytes, 0, bytes.Length);
			}
		}
		catch (Exception exception_)
		{
			GClass1479.smethod_3(exception_, "saving nekiosu.recent.json", GEnum206.Runtime);
		}
	}

	// Token: 0x060032D3 RID: 13011 RVA: 0x0014E4B4 File Offset: 0x0014C6B4
	private static GClass499 smethod_11(Class80.Class81 class81_0)
	{
		GClass499 gclass = new GClass499();
		gclass["time"] = class81_0.dateTime_0.ToString("o", CultureInfo.InvariantCulture);
		gclass["profile"] = class81_0.string_0;
		gclass["hash"] = class81_0.string_1;
		gclass["beatmap_id"] = class81_0.int_0;
		gclass["set_id"] = class81_0.int_1;
		gclass["artist"] = class81_0.string_2;
		gclass["title"] = class81_0.string_3;
		gclass["version"] = class81_0.string_4;
		gclass["creator"] = class81_0.string_5;
		gclass["mode"] = (int)class81_0.genum149_0;
		gclass["mods"] = (int)class81_0.genum148_0;
		gclass["n300"] = class81_0.int_2;
		gclass["n100"] = class81_0.int_3;
		gclass["n50"] = class81_0.int_4;
		gclass["geki"] = class81_0.int_5;
		gclass["katu"] = class81_0.int_6;
		gclass["miss"] = class81_0.int_7;
		gclass["combo"] = class81_0.int_8;
		gclass["map_combo_stable"] = class81_0.int_9;
		gclass["map_objects"] = class81_0.int_10;
		gclass["score"] = class81_0.long_0;
		gclass["accuracy"] = class81_0.double_0;
		gclass["grade"] = class81_0.string_6;
		gclass["passed"] = class81_0.bool_2;
		gclass["quit"] = class81_0.bool_3;
		gclass["end_time"] = class81_0.int_11;
		gclass["relax_normal_multiplier"] = class81_0.bool_4;
		gclass["cs"] = class81_0.float_0;
		gclass["ar"] = class81_0.float_1;
		gclass["od"] = class81_0.float_2;
		gclass["hp"] = class81_0.float_3;
		gclass["bpm"] = class81_0.double_1;
		gclass["drain"] = class81_0.int_12;
		GClass499 gclass2 = gclass;
		if (class81_0.list_0.Count > 0)
		{
			gclass2["extra"] = new GClass497(class81_0.list_0);
		}
		if (class81_0.nullable_1 != null)
		{
			gclass2["pp"] = class81_0.nullable_1.Value;
		}
		if (class81_0.nullable_4 != null)
		{
			gclass2["if_fc_pp"] = class81_0.nullable_2;
			gclass2["max_pp"] = class81_0.nullable_3;
			gclass2["stars"] = class81_0.nullable_4.Value;
		}
		if (class81_0.nullable_5 != null && Class95.smethod_0(class81_0.genum148_0))
		{
			gclass2["relax_pp_system"] = (int)class81_0.nullable_5.Value;
		}
		if (class81_0.nullable_0 != null)
		{
			gclass2["rate"] = class81_0.nullable_0.Value;
			gclass2["adjust_pitch"] = class81_0.bool_0;
		}
		if (class81_0.dictionary_0 != null)
		{
			GClass499 gclass3 = new GClass499();
			foreach (KeyValuePair<GEnum170, float> keyValuePair in class81_0.dictionary_0)
			{
				gclass3[((int)keyValuePair.Key).ToString(CultureInfo.InvariantCulture)] = keyValuePair.Value;
			}
			gclass2["difficulty_adjust"] = gclass3;
			gclass2["difficulty_adjust_extended"] = class81_0.bool_1;
		}
		return gclass2;
	}

	// Token: 0x060032D4 RID: 13012 RVA: 0x0014E958 File Offset: 0x0014CB58
	private static DateTime smethod_12(GClass495 gclass495_0)
	{
		if (gclass495_0 != null && gclass495_0.Type == GEnum49.Date)
		{
			return ((DateTime)gclass495_0).ToUniversalTime();
		}
		return DateTime.Parse((string)gclass495_0, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind).ToUniversalTime();
	}

	// Token: 0x060032D5 RID: 13013 RVA: 0x0014E9A0 File Offset: 0x0014CBA0
	private static Class80.Class81 smethod_13(GClass495 gclass495_0)
	{
		Class80.Class81 @class = new Class80.Class81();
		@class.dateTime_0 = Class80.smethod_12(gclass495_["time"]);
		@class.string_0 = (string)gclass495_["profile"];
		@class.string_1 = (string)gclass495_["hash"];
		@class.int_0 = ((int?)gclass495_["beatmap_id"]).GetValueOrDefault();
		@class.int_1 = ((int?)gclass495_["set_id"]).GetValueOrDefault(-1);
		@class.string_2 = (string)gclass495_["artist"];
		@class.string_3 = (string)gclass495_["title"];
		@class.string_4 = (string)gclass495_["version"];
		@class.string_5 = (string)gclass495_["creator"];
		@class.genum149_0 = (GEnum149)((int?)gclass495_["mode"]).GetValueOrDefault();
		@class.genum148_0 = (GEnum148)((int?)gclass495_["mods"]).GetValueOrDefault();
		@class.int_2 = ((int?)gclass495_["n300"]).GetValueOrDefault();
		@class.int_3 = ((int?)gclass495_["n100"]).GetValueOrDefault();
		@class.int_4 = ((int?)gclass495_["n50"]).GetValueOrDefault();
		@class.int_5 = ((int?)gclass495_["geki"]).GetValueOrDefault();
		@class.int_6 = ((int?)gclass495_["katu"]).GetValueOrDefault();
		@class.int_7 = ((int?)gclass495_["miss"]).GetValueOrDefault();
		@class.int_8 = ((int?)gclass495_["combo"]).GetValueOrDefault();
		@class.int_9 = ((int?)gclass495_["map_combo_stable"]).GetValueOrDefault();
		@class.int_10 = ((int?)gclass495_["map_objects"]).GetValueOrDefault();
		@class.long_0 = ((long?)gclass495_["score"]).GetValueOrDefault();
		@class.double_0 = ((double?)gclass495_["accuracy"]).GetValueOrDefault();
		@class.string_6 = (((string)gclass495_["grade"]) ?? "F");
		@class.bool_2 = ((bool?)gclass495_["passed"]).GetValueOrDefault();
		@class.bool_3 = ((bool?)gclass495_["quit"]).GetValueOrDefault();
		@class.int_11 = ((int?)gclass495_["end_time"]).GetValueOrDefault();
		@class.bool_4 = ((bool?)gclass495_["relax_normal_multiplier"]).GetValueOrDefault();
		@class.nullable_0 = (double?)gclass495_["rate"];
		@class.bool_0 = ((bool?)gclass495_["adjust_pitch"]).GetValueOrDefault();
		@class.nullable_1 = (double?)gclass495_["pp"];
		@class.nullable_2 = (double?)gclass495_["if_fc_pp"];
		@class.nullable_3 = (double?)gclass495_["max_pp"];
		@class.nullable_4 = (double?)gclass495_["stars"];
		int? num = (int?)gclass495_["relax_pp_system"];
		@class.nullable_5 = ((num != null) ? new GEnum152?((GEnum152)num.GetValueOrDefault()) : null);
		@class.float_0 = ((float?)gclass495_["cs"]).GetValueOrDefault();
		@class.float_1 = ((float?)gclass495_["ar"]).GetValueOrDefault();
		@class.float_2 = ((float?)gclass495_["od"]).GetValueOrDefault();
		@class.float_3 = ((float?)gclass495_["hp"]).GetValueOrDefault();
		@class.double_1 = ((double?)gclass495_["bpm"]).GetValueOrDefault();
		@class.int_12 = ((int?)gclass495_["drain"]).GetValueOrDefault();
		Class80.Class81 class2 = @class;
		GClass497 gclass = gclass495_["extra"] as GClass497;
		if (gclass != null)
		{
			class2.list_0.AddRange(from gclass495_0 in gclass
			select (string)gclass495_0 into string_0
			where !string.IsNullOrEmpty(string_0)
			select string_0);
		}
		GClass499 gclass2 = gclass495_["difficulty_adjust"] as GClass499;
		if (gclass2 != null)
		{
			class2.dictionary_0 = new Dictionary<GEnum170, float>();
			foreach (GClass500 gclass3 in gclass2.Properties())
			{
				class2.dictionary_0[(GEnum170)int.Parse(gclass3.Name, CultureInfo.InvariantCulture)] = (float)gclass3.Value;
			}
			class2.bool_1 = ((bool?)gclass495_["difficulty_adjust_extended"]).GetValueOrDefault();
		}
		return class2;
	}

	// Token: 0x04002584 RID: 9604
	internal const int int_0 = 100;

	// Token: 0x04002585 RID: 9605
	internal static readonly TimeSpan timeSpan_0 = TimeSpan.FromHours(24.0);

	// Token: 0x04002586 RID: 9606
	private const string string_0 = "nekiosu.recent.json";

	// Token: 0x04002587 RID: 9607
	private static readonly object object_0 = new object();

	// Token: 0x04002588 RID: 9608
	private static List<Class80.Class81> list_0;

	// Token: 0x04002589 RID: 9609
	private static GClass934 gclass934_0;

	// Token: 0x0200069F RID: 1695
	[Attribute2]
	internal sealed class Class81
	{
		// Token: 0x17000282 RID: 642
		// (get) Token: 0x060032D7 RID: 13015 RVA: 0x0014EF40 File Offset: 0x0014D140
		public int TotalHits
		{
			get
			{
				switch (this.genum149_0)
				{
				case GEnum149.Taiko:
					return this.int_2 + this.int_3 + this.int_7;
				case GEnum149.CatchTheBeat:
					return this.int_2 + this.int_3 + this.int_4 + this.int_7 + this.int_6;
				case GEnum149.OsuMania:
					return this.int_2 + this.int_3 + this.int_4 + this.int_7 + this.int_6 + this.int_5;
				default:
					return this.int_2 + this.int_3 + this.int_4 + this.int_7;
				}
			}
		}

		// Token: 0x0400258A RID: 9610
		public DateTime dateTime_0;

		// Token: 0x0400258B RID: 9611
		public string string_0;

		// Token: 0x0400258C RID: 9612
		public string string_1;

		// Token: 0x0400258D RID: 9613
		public int int_0;

		// Token: 0x0400258E RID: 9614
		public int int_1;

		// Token: 0x0400258F RID: 9615
		public string string_2;

		// Token: 0x04002590 RID: 9616
		public string string_3;

		// Token: 0x04002591 RID: 9617
		public string string_4;

		// Token: 0x04002592 RID: 9618
		public string string_5;

		// Token: 0x04002593 RID: 9619
		public GEnum149 genum149_0;

		// Token: 0x04002594 RID: 9620
		public GEnum148 genum148_0;

		// Token: 0x04002595 RID: 9621
		public double? nullable_0;

		// Token: 0x04002596 RID: 9622
		public bool bool_0;

		// Token: 0x04002597 RID: 9623
		public Dictionary<GEnum170, float> dictionary_0;

		// Token: 0x04002598 RID: 9624
		public List<string> list_0 = new List<string>();

		// Token: 0x04002599 RID: 9625
		public bool bool_1;

		// Token: 0x0400259A RID: 9626
		public int int_2;

		// Token: 0x0400259B RID: 9627
		public int int_3;

		// Token: 0x0400259C RID: 9628
		public int int_4;

		// Token: 0x0400259D RID: 9629
		public int int_5;

		// Token: 0x0400259E RID: 9630
		public int int_6;

		// Token: 0x0400259F RID: 9631
		public int int_7;

		// Token: 0x040025A0 RID: 9632
		public int int_8;

		// Token: 0x040025A1 RID: 9633
		public int int_9;

		// Token: 0x040025A2 RID: 9634
		public int int_10;

		// Token: 0x040025A3 RID: 9635
		public long long_0;

		// Token: 0x040025A4 RID: 9636
		public double double_0;

		// Token: 0x040025A5 RID: 9637
		public string string_6;

		// Token: 0x040025A6 RID: 9638
		public bool bool_2;

		// Token: 0x040025A7 RID: 9639
		public bool bool_3;

		// Token: 0x040025A8 RID: 9640
		public int int_11;

		// Token: 0x040025A9 RID: 9641
		public double? nullable_1;

		// Token: 0x040025AA RID: 9642
		public double? nullable_2;

		// Token: 0x040025AB RID: 9643
		public double? nullable_3;

		// Token: 0x040025AC RID: 9644
		public double? nullable_4;

		// Token: 0x040025AD RID: 9645
		public GEnum152? nullable_5;

		// Token: 0x040025AE RID: 9646
		public bool bool_4;

		// Token: 0x040025AF RID: 9647
		public float float_0;

		// Token: 0x040025B0 RID: 9648
		public float float_1;

		// Token: 0x040025B1 RID: 9649
		public float float_2;

		// Token: 0x040025B2 RID: 9650
		public float float_3;

		// Token: 0x040025B3 RID: 9651
		public double double_1;

		// Token: 0x040025B4 RID: 9652
		public int int_12;
	}

	// Token: 0x020006A0 RID: 1696
	[CompilerGenerated]
	[Attribute2]
	private static class <>O
	{
		// Token: 0x040025B5 RID: 9653
		public static Action<Class80.Class81> <0>__MatchRelaxSystem;

		// Token: 0x040025B6 RID: 9654
		public static Func<Class80.Class81, GClass499> <1>__Write;
	}
}
