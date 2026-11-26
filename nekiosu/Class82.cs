using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x020006B3 RID: 1715
[Attribute2]
internal static class Class82
{
	// Token: 0x0600331D RID: 13085 RVA: 0x00150C1C File Offset: 0x0014EE1C
	internal static bool smethod_0(GClass1051 gclass1051_0, GEnum149 genum149_0)
	{
		if (gclass1051_0 != null && genum149_0 >= GEnum149.Osu && genum149_0 <= GEnum149.OsuMania)
		{
			GEnum149 genum = gclass1051_0.method_2();
			return genum == genum149_0 || genum == GEnum149.Osu;
		}
		return false;
	}

	// Token: 0x0600331E RID: 13086 RVA: 0x000262D0 File Offset: 0x000244D0
	public static bool smethod_1(GClass934 gclass934_0, GClass1051 gclass1051_0)
	{
		return gclass934_0 != null && Class82.smethod_0(gclass1051_0, gclass934_0.genum149_0) && (gclass934_0.gclass615_0 & (GEnum148.Autoplay | GEnum148.Cinema | GEnum148.Target)) == GEnum148.None;
	}

	// Token: 0x0600331F RID: 13087 RVA: 0x00150C48 File Offset: 0x0014EE48
	public static double? Get(GClass934 gclass934_0, GClass1051 gclass1051_0, Action action_0)
	{
		GClass1127 gclass = Class82.smethod_3(gclass934_0, gclass1051_0, action_0);
		if (gclass != null)
		{
			return new double?(Class82.smethod_10(gclass, gclass934_0));
		}
		return null;
	}

	// Token: 0x06003320 RID: 13088 RVA: 0x000262F9 File Offset: 0x000244F9
	public static bool HasFailed(GClass934 gclass934_0, GClass1051 gclass1051_0)
	{
		return Class82.smethod_1(gclass934_0, gclass1051_0) && Class82.HasFailed(Class82.smethod_13(gclass934_0, gclass1051_0).string_0);
	}

	// Token: 0x06003321 RID: 13089 RVA: 0x00026317 File Offset: 0x00024517
	internal static bool HasFailed(GClass1051 gclass1051_0, GEnum149 genum149_0, GEnum148 genum148_1, GClass1118 gclass1118_0, GClass1123 gclass1123_0)
	{
		return Class82.smethod_0(gclass1051_0, genum149_0) && Class82.HasFailed(Class82.smethod_14(gclass1051_0, genum149_0, genum148_1, gclass1118_0, gclass1123_0, null).string_0);
	}

	// Token: 0x06003322 RID: 13090 RVA: 0x00150C78 File Offset: 0x0014EE78
	private static bool HasFailed(string string_0)
	{
		object obj = Class82.object_0;
		bool result;
		lock (obj)
		{
			GClass1127 gclass;
			result = (Class82.dictionary_0.TryGetValue(string_0, out gclass) && gclass == null);
		}
		return result;
	}

	// Token: 0x06003323 RID: 13091 RVA: 0x00150CCC File Offset: 0x0014EECC
	public static double? smethod_2(GClass934 gclass934_0, GClass1051 gclass1051_0, Action action_0)
	{
		GClass1127 gclass = Class82.smethod_3(gclass934_0, gclass1051_0, action_0);
		if (gclass != null)
		{
			return new double?(Class82.smethod_11(gclass, Class82.smethod_7(gclass, Class82.smethod_9(gclass934_0))));
		}
		return null;
	}

	// Token: 0x06003324 RID: 13092 RVA: 0x0002633A File Offset: 0x0002453A
	internal static GClass1127 smethod_3(GClass934 gclass934_0, GClass1051 gclass1051_0, Action action_0)
	{
		if (!Class82.smethod_1(gclass934_0, gclass1051_0))
		{
			return null;
		}
		return Class82.smethod_17(Class82.smethod_13(gclass934_0, gclass1051_0), gclass1051_0, action_0);
	}

	// Token: 0x06003325 RID: 13093 RVA: 0x00026355 File Offset: 0x00024555
	internal static GClass1127 smethod_4(GClass1051 gclass1051_0, GEnum149 genum149_0, GEnum148 genum148_1, GClass1118 gclass1118_0, GClass1123 gclass1123_0, Action action_0)
	{
		if (!Class82.smethod_0(gclass1051_0, genum149_0))
		{
			return null;
		}
		return Class82.smethod_17(Class82.smethod_14(gclass1051_0, genum149_0, genum148_1, gclass1118_0, gclass1123_0, null), gclass1051_0, action_0);
	}

	// Token: 0x06003326 RID: 13094 RVA: 0x00150D08 File Offset: 0x0014EF08
	internal static double StarRating(GClass1127 gclass1127_0)
	{
		GClass1129 gclass = gclass1127_0 as GClass1129;
		double? num;
		if (gclass == null)
		{
			num = null;
		}
		else
		{
			GClass984 gclass984_ = gclass.gclass984_0;
			num = ((gclass984_ != null) ? new double?(gclass984_.double_5) : null);
		}
		double? num2 = num;
		if (num2 == null)
		{
			return gclass1127_0.double_0;
		}
		return num2.GetValueOrDefault();
	}

	// Token: 0x06003327 RID: 13095 RVA: 0x00026376 File Offset: 0x00024576
	internal static double smethod_5(GClass1127 gclass1127_0, GEnum148 genum148_1)
	{
		return Class82.smethod_11(gclass1127_0, Class82.smethod_6(gclass1127_0, genum148_1));
	}

	// Token: 0x06003328 RID: 13096 RVA: 0x00150D60 File Offset: 0x0014EF60
	internal static Class82.Struct3 smethod_6(GClass1127 gclass1127_0, GEnum148 genum148_1)
	{
		Class82.Struct3 result = new Class82.Struct3
		{
			genum148_0 = genum148_1,
			bool_1 = true
		};
		GClass1129 gclass = gclass1127_0 as GClass1129;
		if (gclass == null)
		{
			GClass1128 gclass2 = gclass1127_0 as GClass1128;
			if (gclass2 == null)
			{
				GClass1131 gclass3 = gclass1127_0 as GClass1131;
				if (gclass3 == null)
				{
					GClass1130 gclass4 = gclass1127_0 as GClass1130;
					if (gclass4 != null)
					{
						result.int_3 = gclass4.int_0;
					}
				}
				else
				{
					result.int_0 = gclass3.int_1;
					result.int_1 = gclass3.int_2;
					result.int_2 = gclass3.int_3;
					result.int_6 = gclass3.int_0;
				}
			}
			else
			{
				result.int_0 = gclass2.int_0;
				result.int_6 = gclass2.int_0;
			}
		}
		else
		{
			result.int_0 = gclass.int_2 + gclass.int_3 + gclass.int_4;
			result.int_6 = gclass.int_0;
		}
		return result;
	}

	// Token: 0x06003329 RID: 13097 RVA: 0x00150E48 File Offset: 0x0014F048
	internal static Class82.Struct3 smethod_7(GClass1127 gclass1127_0, Class82.Struct3 struct3_0)
	{
		Class82.Struct3 result = struct3_0;
		result.int_5 = 0;
		result.bool_1 = true;
		result.long_0 = 0L;
		GClass1129 gclass = gclass1127_0 as GClass1129;
		if (gclass == null)
		{
			GClass1128 gclass2 = gclass1127_0 as GClass1128;
			if (gclass2 == null)
			{
				GClass1131 gclass3 = gclass1127_0 as GClass1131;
				if (gclass3 == null)
				{
					GClass1130 gclass4 = gclass1127_0 as GClass1130;
					if (gclass4 != null)
					{
						result.int_3 = Math.Max(0, gclass4.int_0 - struct3_0.int_0 - struct3_0.int_4 - struct3_0.int_1 - struct3_0.int_2);
					}
				}
				else
				{
					result.int_0 = gclass3.int_1;
					result.int_1 = gclass3.int_2;
					result.int_6 = gclass3.int_0;
				}
			}
			else
			{
				result.int_0 = Math.Max(0, gclass2.int_0 - struct3_0.int_1);
				result.int_6 = gclass2.int_0;
			}
		}
		else
		{
			result.int_0 = Math.Max(0, gclass.int_2 + gclass.int_3 + gclass.int_4 - struct3_0.int_1 - struct3_0.int_2);
			result.int_6 = gclass.int_0;
		}
		return result;
	}

	// Token: 0x0600332A RID: 13098 RVA: 0x00150F6C File Offset: 0x0014F16C
	internal static Class82.Struct3 smethod_8(GClass1127 gclass1127_0, GEnum148 genum148_1, double double_0)
	{
		Class82.Struct3 @struct = new Class82.Struct3
		{
			genum148_0 = genum148_1,
			bool_1 = true
		};
		double num = Math.Max(0.0, 1.0 - double_0);
		GClass1129 gclass = gclass1127_0 as GClass1129;
		if (gclass == null)
		{
			GClass1128 gclass2 = gclass1127_0 as GClass1128;
			if (gclass2 == null)
			{
				GClass1131 gclass3 = gclass1127_0 as GClass1131;
				if (gclass3 == null)
				{
					GClass1130 gclass4 = gclass1127_0 as GClass1130;
					if (gclass4 != null)
					{
						@struct.int_1 = Math.Min(gclass4.int_0, (int)Math.Round(num * 1.5 * (double)gclass4.int_0));
						@struct.int_3 = gclass4.int_0 - @struct.int_1;
					}
				}
				else
				{
					int num2 = gclass3.int_1 + gclass3.int_2 + gclass3.int_3;
					@struct.int_4 = Math.Min(gclass3.int_3, (int)Math.Round(num * (double)num2));
					@struct.int_0 = gclass3.int_1;
					@struct.int_1 = gclass3.int_2;
					@struct.int_2 = gclass3.int_3 - @struct.int_4;
					@struct.int_6 = gclass3.int_0;
				}
			}
			else
			{
				@struct.int_1 = Math.Min(gclass2.int_0, (int)Math.Round(num * 2.0 * (double)gclass2.int_0));
				@struct.int_0 = gclass2.int_0 - @struct.int_1;
				@struct.int_6 = gclass2.int_0;
			}
		}
		else
		{
			int num3 = gclass.int_2 + gclass.int_3 + gclass.int_4;
			@struct.int_1 = Math.Min(num3, (int)Math.Round(num * 1.5 * (double)num3));
			@struct.int_0 = num3 - @struct.int_1;
			@struct.int_6 = gclass.int_0;
		}
		return @struct;
	}

	// Token: 0x0600332B RID: 13099 RVA: 0x00151150 File Offset: 0x0014F350
	internal static Class82.Struct3 smethod_9(GClass934 gclass934_0)
	{
		return new Class82.Struct3
		{
			genum148_0 = gclass934_0.gclass615_0,
			int_0 = (int)gclass934_0.ushort_1,
			int_1 = (int)gclass934_0.ushort_0,
			int_2 = (int)gclass934_0.ushort_2,
			int_3 = (int)gclass934_0.ushort_3,
			int_4 = (int)gclass934_0.ushort_4,
			int_5 = (int)gclass934_0.ushort_5,
			int_6 = gclass934_0.int_0,
			long_0 = (long)gclass934_0.GetScore(),
			bool_0 = (gclass934_0.bool_9 || Class62.smethod_44(gclass934_0))
		};
	}

	// Token: 0x0600332C RID: 13100 RVA: 0x00026385 File Offset: 0x00024585
	internal static double smethod_10(GClass1127 gclass1127_0, GClass934 gclass934_0)
	{
		return Class82.smethod_11(gclass1127_0, Class82.smethod_9(gclass934_0));
	}

	// Token: 0x0600332D RID: 13101 RVA: 0x001511FC File Offset: 0x0014F3FC
	internal static double smethod_11(GClass1127 gclass1127_0, Class82.Struct3 struct3_0)
	{
		GClass1129 gclass = gclass1127_0 as GClass1129;
		if (gclass != null)
		{
			return GClass989.smethod_0(gclass, new GClass989.GStruct120
			{
				genum148_0 = struct3_0.genum148_0,
				int_0 = struct3_0.int_0,
				int_1 = struct3_0.int_1,
				int_2 = struct3_0.int_2,
				int_3 = struct3_0.int_5,
				int_4 = struct3_0.int_6,
				long_0 = struct3_0.long_0,
				bool_0 = struct3_0.bool_1,
				bool_1 = struct3_0.bool_0
			});
		}
		GClass1128 gclass2 = gclass1127_0 as GClass1128;
		if (gclass2 != null)
		{
			return GClass962.smethod_0(gclass2, new GClass962.GStruct118
			{
				genum148_0 = struct3_0.genum148_0,
				int_0 = struct3_0.int_0,
				int_1 = struct3_0.int_1,
				int_2 = struct3_0.int_5
			});
		}
		GClass1131 gclass3 = gclass1127_0 as GClass1131;
		if (gclass3 != null)
		{
			return GClass1038.smethod_0(gclass3, new GClass1038.GStruct124
			{
				genum148_0 = struct3_0.genum148_0,
				int_0 = struct3_0.int_0,
				int_1 = struct3_0.int_1,
				int_2 = struct3_0.int_2,
				int_3 = struct3_0.int_4,
				int_4 = struct3_0.int_5,
				int_5 = struct3_0.int_6
			});
		}
		GClass1130 gclass4 = gclass1127_0 as GClass1130;
		if (gclass4 == null)
		{
			return 0.0;
		}
		return GClass1024.smethod_0(gclass4, new GClass1024.GStruct123
		{
			genum148_0 = struct3_0.genum148_0,
			int_0 = struct3_0.int_3,
			int_1 = struct3_0.int_0,
			int_2 = struct3_0.int_4,
			int_3 = struct3_0.int_1,
			int_4 = struct3_0.int_2,
			int_5 = struct3_0.int_5
		});
	}

	// Token: 0x0600332E RID: 13102 RVA: 0x001513E8 File Offset: 0x0014F5E8
	internal static GClass1116 smethod_12(GClass934 gclass934_0)
	{
		GClass1116 gclass1116_ = gclass934_0.gclass1116_0;
		if (gclass1116_ == null)
		{
			return null;
		}
		switch (gclass934_0.genum149_0)
		{
		case GEnum149.Osu:
		case GEnum149.CatchTheBeat:
			if (gclass1116_.gclass1115_0 == null)
			{
				return null;
			}
			return gclass1116_;
		case GEnum149.Taiko:
			if (gclass1116_.gclass1115_0 == null && gclass1116_.nullable_0 == null)
			{
				return null;
			}
			return gclass1116_;
		default:
			return null;
		}
	}

	// Token: 0x0600332F RID: 13103 RVA: 0x00151440 File Offset: 0x0014F640
	internal static Class82.Class83 smethod_13(GClass934 gclass934_0, GClass1051 gclass1051_0)
	{
		GEnum148 genum148_ = gclass934_0.bool_7 ? (gclass934_0.gclass615_0 & ~GEnum148.Hidden) : gclass934_0.gclass615_0;
		Class82.Class83 @class = Class82.smethod_14(gclass1051_0, gclass934_0.genum149_0, genum148_, gclass934_0.gclass1118_0, gclass934_0.gclass1123_0, Class82.smethod_12(gclass934_0));
		if (gclass934_0.bool_8 && gclass934_0.nullable_0 != null)
		{
			@class.nullable_0 = gclass934_0.nullable_0;
			@class.nullable_1 = gclass934_0.nullable_1;
			Class82.Class83 class2 = @class;
			class2.string_0 = string.Concat(new string[]
			{
				class2.string_0,
				"|window ",
				gclass934_0.nullable_0.Value.ToString(),
				"-",
				(gclass934_0.nullable_1 != null) ? gclass934_0.nullable_1.Value.ToString() : "end"
			});
		}
		return @class;
	}

	// Token: 0x06003330 RID: 13104 RVA: 0x00151534 File Offset: 0x0014F734
	private static Class82.Class83 smethod_14(GClass1051 gclass1051_0, GEnum149 genum149_0, GEnum148 genum148_1, GClass1118 gclass1118_0, GClass1123 gclass1123_0, GClass1116 gclass1116_0)
	{
		Class82.Class83 @class = new Class82.Class83
		{
			genum149_0 = genum149_0,
			gclass1123_0 = gclass1123_0,
			gclass1116_0 = gclass1116_0
		};
		@class.genum152_0 = Class95.Current;
		genum148_1 &= (GEnum148.Easy | GEnum148.TouchDevice | GEnum148.Hidden | GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.Relax | GEnum148.HalfTime | GEnum148.Flashlight | GEnum148.Relax2 | GEnum148.Key4 | GEnum148.Key5 | GEnum148.Key6 | GEnum148.Key7 | GEnum148.Key8 | GEnum148.Key9 | GEnum148.KeyCoop | GEnum148.Key1 | GEnum148.Key3 | GEnum148.Key2);
		string text = string.Empty;
		if (genum149_0 == GEnum149.Osu)
		{
			text = Class95.Tag(genum148_1, @class.genum152_0);
			genum148_1 = Class95.smethod_1(genum148_1, @class.genum152_0);
		}
		@class.genum148_0 = genum148_1;
		@class.gclass1118_0 = ((gclass1118_0 == null || gclass1118_0.IsEmpty) ? null : gclass1118_0);
		string text2;
		if (gclass1116_0 != null)
		{
			string[] array = new string[8];
			array[0] = "|conversion ";
			int num = 1;
			GClass1115 gclass1115_ = gclass1116_0.gclass1115_0;
			array[num] = ((gclass1115_ != null) ? new int?(gclass1115_.int_0) : null).ToString();
			array[2] = " ";
			int num2 = 3;
			GClass1115 gclass1115_2 = gclass1116_0.gclass1115_0;
			array[num2] = ((gclass1115_2 != null) ? gclass1115_2.float_3.ToString(GClass1187.numberFormatInfo_0) : null);
			array[4] = " ";
			int num3 = 5;
			GClass1115 gclass1115_3 = gclass1116_0.gclass1115_0;
			array[num3] = ((gclass1115_3 != null) ? new int?(gclass1115_3.int_4) : null).ToString();
			array[6] = " ";
			array[7] = gclass1116_0.nullable_0.ToString();
			text2 = string.Concat(array);
		}
		else
		{
			text2 = string.Empty;
		}
		string text3 = text2;
		Class82.Class83 class2 = @class;
		string[] array2 = new string[10];
		int num4 = 0;
		int num5;
		string text4;
		if (genum149_0 != GEnum149.Osu)
		{
			string str = "mode";
			num5 = (int)genum149_0;
			text4 = str + num5.ToString() + "|";
		}
		else
		{
			text4 = string.Empty;
		}
		array2[num4] = text4;
		array2[1] = gclass1051_0.string_8;
		array2[2] = "|";
		int num6 = 3;
		num5 = (int)genum148_1;
		array2[num6] = num5.ToString();
		array2[4] = "|";
		int num7 = 5;
		GClass1118 gclass1118_ = @class.gclass1118_0;
		array2[num7] = ((gclass1118_ != null) ? gclass1118_.method_0() : null);
		array2[6] = "|";
		array2[7] = ((gclass1123_0 != null) ? gclass1123_0.method_0() : null);
		array2[8] = text3;
		array2[9] = ((text.Length > 0) ? ("|" + text) : string.Empty);
		class2.string_0 = string.Concat(array2);
		return @class;
	}

	// Token: 0x06003331 RID: 13105 RVA: 0x0015173C File Offset: 0x0014F93C
	internal static GClass1132 smethod_15(GClass1051 gclass1051_0, Class82.Class83 class83_0)
	{
		GClass1132 gclass = gclass1051_0.method_16(class83_0.genum149_0);
		if (gclass == null)
		{
			return null;
		}
		gclass.gclass1118_0 = class83_0.gclass1118_0;
		gclass.gclass1123_0 = class83_0.gclass1123_0;
		gclass.gclass1116_0 = class83_0.gclass1116_0;
		gclass.nullable_0 = class83_0.nullable_0;
		gclass.nullable_1 = class83_0.nullable_1;
		GClass1135 gclass2 = gclass as GClass1135;
		if (gclass2 != null)
		{
			gclass2.bool_1 = true;
			gclass2.genum152_0 = class83_0.genum152_0;
		}
		return gclass;
	}

	// Token: 0x06003332 RID: 13106 RVA: 0x001517B8 File Offset: 0x0014F9B8
	internal static GClass1127 smethod_16(GClass1132 gclass1132_0, GEnum148 genum148_1, List<KeyValuePair<double, GClass1127>> list_0)
	{
		GClass1127 gclass = null;
		GClass1135 gclass2 = gclass1132_0 as GClass1135;
		if (gclass2 == null)
		{
			GClass1134 gclass3 = gclass1132_0 as GClass1134;
			if (gclass3 == null)
			{
				GClass1137 gclass4 = gclass1132_0 as GClass1137;
				if (gclass4 == null)
				{
					GClass1136 gclass5 = gclass1132_0 as GClass1136;
					if (gclass5 != null)
					{
						List<KeyValuePair<double, GClass1130>> list = (list_0 != null) ? new List<KeyValuePair<double, GClass1130>>() : null;
						gclass5.list_1 = list;
						gclass5.method_8(genum148_1, null, null);
						gclass = gclass5.gclass1130_0;
						Class82.Copy<GClass1130>(list, list_0);
					}
				}
				else
				{
					List<KeyValuePair<double, GClass1131>> list2 = (list_0 != null) ? new List<KeyValuePair<double, GClass1131>>() : null;
					gclass4.list_1 = list2;
					gclass4.method_8(genum148_1, null, null);
					gclass = gclass4.gclass1131_0;
					Class82.Copy<GClass1131>(list2, list_0);
				}
			}
			else
			{
				List<KeyValuePair<double, GClass1128>> list3 = (list_0 != null) ? new List<KeyValuePair<double, GClass1128>>() : null;
				gclass3.list_1 = list3;
				gclass3.method_8(genum148_1, null, null);
				gclass = gclass3.gclass1128_0;
				Class82.Copy<GClass1128>(list3, list_0);
			}
		}
		else
		{
			List<KeyValuePair<double, GClass1129>> list4 = (list_0 != null) ? new List<KeyValuePair<double, GClass1129>>() : null;
			gclass2.list_1 = list4;
			gclass2.method_8(genum148_1, null, null);
			gclass = ((gclass2.gclass1129_0 == null || !gclass2.gclass1129_0.bool_0) ? null : gclass2.gclass1129_0);
			Class82.Copy<GClass1129>(list4, list_0);
		}
		if (gclass != null)
		{
			gclass.gclass1155_0 = null;
		}
		return gclass;
	}

	// Token: 0x06003333 RID: 13107 RVA: 0x001518E0 File Offset: 0x0014FAE0
	private static void Copy<T>(List<KeyValuePair<double, T>> list_0, List<KeyValuePair<double, GClass1127>> list_1) where T : GClass1127
	{
		if (list_0 != null && list_1 != null)
		{
			foreach (KeyValuePair<double, T> keyValuePair in list_0)
			{
				keyValuePair.Value.gclass1155_0 = null;
				list_1.Add(new KeyValuePair<double, GClass1127>(keyValuePair.Key, keyValuePair.Value));
			}
			return;
		}
	}

	// Token: 0x06003334 RID: 13108 RVA: 0x00151960 File Offset: 0x0014FB60
	private static GClass1127 smethod_17(Class82.Class83 class83_0, GClass1051 gclass1051_0, Action action_0)
	{
		object obj = Class82.object_0;
		lock (obj)
		{
			GClass1127 result;
			if (Class82.dictionary_0.TryGetValue(class83_0.string_0, out result))
			{
				return result;
			}
			Class82.Class84 @class;
			if (!Class82.dictionary_1.TryGetValue(class83_0.string_0, out @class))
			{
				@class = new Class82.Class84
				{
					class83_0 = class83_0,
					gclass1051_0 = gclass1051_0
				};
				Class82.dictionary_1[class83_0.string_0] = @class;
				Class82.queue_0.Enqueue(@class);
				if (!Class82.bool_0)
				{
					Class82.bool_0 = true;
					WaitCallback callBack;
					if ((callBack = Class82.<>O.<0>__Work) == null)
					{
						callBack = (Class82.<>O.<0>__Work = new WaitCallback(Class82.smethod_18));
					}
					ThreadPool.QueueUserWorkItem(callBack);
				}
			}
			if (action_0 != null && !@class.list_0.Contains(action_0))
			{
				@class.list_0.Add(action_0);
			}
		}
		return null;
	}

	// Token: 0x06003335 RID: 13109 RVA: 0x00151A48 File Offset: 0x0014FC48
	private static void smethod_18(object object_1)
	{
		for (;;)
		{
			object obj = Class82.object_0;
			Class82.Class84 @class;
			lock (obj)
			{
				if (Class82.queue_0.Count == 0)
				{
					Class82.bool_0 = false;
					break;
				}
				@class = Class82.queue_0.Dequeue();
			}
			GClass1127 gclass = null;
			try
			{
				while (GClass1187.genum113_1 == GEnum113.Play)
				{
					Thread.Sleep(500);
				}
				GClass1132 gclass2 = Class82.smethod_15(@class.gclass1051_0, @class.class83_0);
				if (gclass2 != null)
				{
					try
					{
						gclass = Class82.smethod_16(gclass2, @class.class83_0.genum148_0, null);
					}
					finally
					{
						gclass2.ReleaseHitObjectManager();
					}
				}
				goto IL_15C;
			}
			catch (Exception exception_)
			{
				GClass1479.smethod_3(exception_, "working out the difficulty for pp (" + @class.class83_0.string_0 + ")", GEnum206.Runtime);
				goto IL_15C;
			}
			goto IL_BC;
			IL_D8:
			obj = Class82.object_0;
			List<Action> callbacks;
			lock (obj)
			{
				Class82.dictionary_0[@class.class83_0.string_0] = gclass;
				Class82.dictionary_1.Remove(@class.class83_0.string_0);
				callbacks = @class.list_0;
			}
			if (callbacks.Count > 0)
			{
				GClass1187.gclass621_0.Schedule(delegate()
				{
					foreach (Action action in callbacks)
					{
						try
						{
							action();
						}
						catch (Exception exception_2)
						{
							GClass1479.smethod_3(exception_2, "a pp result's callback", GEnum206.Runtime);
						}
					}
				}, true);
				continue;
			}
			continue;
			IL_BC:
			GClass1479.smethod_4("pp: the difficulty could not be worked out for " + @class.class83_0.string_0, GEnum206.Runtime, (GEnum245)2);
			goto IL_D8;
			IL_15C:
			if (gclass == null)
			{
				goto IL_BC;
			}
			goto IL_D8;
		}
	}

	// Token: 0x040025E5 RID: 9701
	private const GEnum148 genum148_0 = GEnum148.Easy | GEnum148.TouchDevice | GEnum148.Hidden | GEnum148.HardRock | GEnum148.DoubleTime | GEnum148.Relax | GEnum148.HalfTime | GEnum148.Flashlight | GEnum148.Relax2 | GEnum148.Key4 | GEnum148.Key5 | GEnum148.Key6 | GEnum148.Key7 | GEnum148.Key8 | GEnum148.Key9 | GEnum148.KeyCoop | GEnum148.Key1 | GEnum148.Key3 | GEnum148.Key2;

	// Token: 0x040025E6 RID: 9702
	private static readonly object object_0 = new object();

	// Token: 0x040025E7 RID: 9703
	private static readonly Dictionary<string, GClass1127> dictionary_0 = new Dictionary<string, GClass1127>();

	// Token: 0x040025E8 RID: 9704
	private static readonly Dictionary<string, Class82.Class84> dictionary_1 = new Dictionary<string, Class82.Class84>();

	// Token: 0x040025E9 RID: 9705
	private static readonly Queue<Class82.Class84> queue_0 = new Queue<Class82.Class84>();

	// Token: 0x040025EA RID: 9706
	private static bool bool_0;

	// Token: 0x020006B4 RID: 1716
	[Attribute2]
	internal sealed class Class83
	{
		// Token: 0x040025EB RID: 9707
		public string string_0;

		// Token: 0x040025EC RID: 9708
		public GEnum149 genum149_0;

		// Token: 0x040025ED RID: 9709
		public GEnum148 genum148_0;

		// Token: 0x040025EE RID: 9710
		public GClass1118 gclass1118_0;

		// Token: 0x040025EF RID: 9711
		public GClass1123 gclass1123_0;

		// Token: 0x040025F0 RID: 9712
		public GClass1116 gclass1116_0;

		// Token: 0x040025F1 RID: 9713
		public GEnum152 genum152_0;

		// Token: 0x040025F2 RID: 9714
		public int? nullable_0;

		// Token: 0x040025F3 RID: 9715
		public int? nullable_1;
	}

	// Token: 0x020006B5 RID: 1717
	[Attribute2]
	internal struct Struct3
	{
		// Token: 0x040025F4 RID: 9716
		public GEnum148 genum148_0;

		// Token: 0x040025F5 RID: 9717
		public int int_0;

		// Token: 0x040025F6 RID: 9718
		public int int_1;

		// Token: 0x040025F7 RID: 9719
		public int int_2;

		// Token: 0x040025F8 RID: 9720
		public int int_3;

		// Token: 0x040025F9 RID: 9721
		public int int_4;

		// Token: 0x040025FA RID: 9722
		public int int_5;

		// Token: 0x040025FB RID: 9723
		public int int_6;

		// Token: 0x040025FC RID: 9724
		public long long_0;

		// Token: 0x040025FD RID: 9725
		public bool bool_0;

		// Token: 0x040025FE RID: 9726
		public bool bool_1;
	}

	// Token: 0x020006B6 RID: 1718
	[Attribute2]
	private sealed class Class84
	{
		// Token: 0x040025FF RID: 9727
		public Class82.Class83 class83_0;

		// Token: 0x04002600 RID: 9728
		public GClass1051 gclass1051_0;

		// Token: 0x04002601 RID: 9729
		public List<Action> list_0 = new List<Action>();
	}

	// Token: 0x020006B7 RID: 1719
	[Attribute2]
	[CompilerGenerated]
	private static class <>O
	{
		// Token: 0x04002602 RID: 9730
		public static WaitCallback <0>__Work;
	}
}
