using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020009F6 RID: 2550
internal static class Class139
{
	// Token: 0x0600472D RID: 18221 RVA: 0x001CD720 File Offset: 0x001CB920
	internal static void smethod_0(Class139.Class140 class140_0, Action action_0)
	{
		Class126.Class128 @class = new Class126.Class128(action_0);
		Class126.smethod_33(class140_0.class81_0, class140_0.gclass1051_0, class140_0.gclass934_0, @class);
		Class126.smethod_48(class140_0.class81_0.int_0, @class);
		Class126.smethod_45(@class, class140_0.class81_0.genum149_0);
		@class.Start(8000);
	}

	// Token: 0x0600472E RID: 18222 RVA: 0x0003268D File Offset: 0x0003088D
	internal static GClass499 smethod_1(Class139.Class140 class140_0)
	{
		return Class139.smethod_2(class140_0, Class143.Current, -1);
	}

	// Token: 0x0600472F RID: 18223 RVA: 0x001CD77C File Offset: 0x001CB97C
	internal static GClass499 smethod_2(Class139.Class140 class140_0, Class143 class143_0, int int_2)
	{
		Class139.<>c__DisplayClass5_0 CS$<>8__locals1;
		CS$<>8__locals1.mark = int_2;
		Class126.smethod_34(class140_0.class81_0, class140_0.gclass1051_0, class140_0.gclass934_0);
		CS$<>8__locals1.entry = class140_0.class81_0;
		CS$<>8__locals1.approved = Class126.Approved(CS$<>8__locals1.entry, class140_0.gclass1051_0);
		CS$<>8__locals1.info = Class126.smethod_47(CS$<>8__locals1.entry.int_0);
		CS$<>8__locals1.values = class143_0.list_0;
		StringBuilder stringBuilder = new StringBuilder();
		CS$<>8__locals1.value = new StringBuilder();
		CS$<>8__locals1.footer = new StringBuilder();
		CS$<>8__locals1.writer = stringBuilder;
		for (int i = 0; i < CS$<>8__locals1.values.Count; i++)
		{
			Class143.Class144 @class = CS$<>8__locals1.values[i];
			Class143.Class144 class2 = (i > 0) ? CS$<>8__locals1.values[i - 1] : null;
			Class143.Class144 class3 = (i + 1 < CS$<>8__locals1.values.Count) ? CS$<>8__locals1.values[i + 1] : null;
			bool flag = CS$<>8__locals1.mark == i;
			bool flag2 = false;
			for (int j = i - 1; j >= 0; j--)
			{
				if (CS$<>8__locals1.values[j].byte_0 != @class.byte_0)
				{
					break;
				}
				flag2 |= !Class139.smethod_11(CS$<>8__locals1.values[j], ref CS$<>8__locals1);
			}
			bool flag3 = class2 != null && class2.byte_0 == @class.byte_0;
			bool flag4 = class3 != null && class3.byte_0 == @class.byte_0;
			if (class2 != null && class2.enum18_0 == Class143.Enum18.Grade && @class.enum18_0 == Class143.Enum18.Mods && flag3)
			{
				CS$<>8__locals1.writer.Append(' ');
				CS$<>8__locals1.writer.Append(flag ? "__" : string.Empty);
				Class139.smethod_3(CS$<>8__locals1.writer, @class, class140_0, CS$<>8__locals1.approved, CS$<>8__locals1.info);
				CS$<>8__locals1.writer.Append(flag ? "__" : string.Empty);
			}
			else if (Class139.smethod_12(class2) && Class139.smethod_12(@class) && Class139.smethod_12(class3) && flag3 && flag4)
			{
				CS$<>8__locals1.writer.Append(flag ? "*" : string.Empty).Append(Class139.Attribute(CS$<>8__locals1.entry, @class.enum18_0)).Append(flag ? "*" : string.Empty).Append(' ');
			}
			else if (Class139.smethod_12(class2) && Class139.smethod_12(@class) && flag3)
			{
				CS$<>8__locals1.writer.Append(flag ? "*" : string.Empty).Append(Class139.Attribute(CS$<>8__locals1.entry, @class.enum18_0)).Append(flag ? "*" : string.Empty);
				if (@class.byte_0 < 255)
				{
					CS$<>8__locals1.writer.Append('`');
				}
			}
			else if (Class139.smethod_12(@class) && Class139.smethod_12(class3) && flag4)
			{
				Class139.smethod_13(@class, class2, flag2, true, ref CS$<>8__locals1);
				if (@class.byte_0 < 255)
				{
					CS$<>8__locals1.writer.Append('`');
				}
				CS$<>8__locals1.writer.Append(flag ? "*" : string.Empty).Append(Class139.Attribute(CS$<>8__locals1.entry, @class.enum18_0)).Append(flag ? "*" : string.Empty).Append(' ');
			}
			else if (!Class139.smethod_11(@class, ref CS$<>8__locals1))
			{
				Class143.Class144 class4 = @class;
				if (@class.enum18_0 == Class143.Enum18.Mapper && @class.bool_6 && Class139.smethod_10(ref CS$<>8__locals1))
				{
					class4 = @class.Clone();
					class4.bool_6 = false;
				}
				Class139.smethod_13(@class, class2, flag2, false, ref CS$<>8__locals1);
				string value = flag ? ((@class.byte_0 == byte.MaxValue) ? "*" : "__") : string.Empty;
				CS$<>8__locals1.writer.Append(value);
				Class139.smethod_3(CS$<>8__locals1.writer, class4, class140_0, CS$<>8__locals1.approved, CS$<>8__locals1.info);
				CS$<>8__locals1.writer.Append(value);
			}
		}
		string string_ = (class143_0.bool_0 ? Class126.smethod_36(CS$<>8__locals1.entry) : Class126.smethod_37(CS$<>8__locals1.entry)) + ((!class143_0.bool_1 || CS$<>8__locals1.entry.nullable_4 == null) ? string.Empty : (" [" + Class126.smethod_0(CS$<>8__locals1.entry.nullable_4.Value) + "★]"));
		GClass499 gclass = new GClass499();
		gclass["color"] = 2067276;
		gclass["author"] = Class126.Author(CS$<>8__locals1.entry.genum149_0);
		gclass["title"] = Class126.smethod_5(string_, 256);
		string key = "fields";
		GClass499 gclass2 = new GClass499();
		gclass2["name"] = Class126.smethod_5(stringBuilder.ToString(), 256);
		gclass2["value"] = Class126.smethod_5(CS$<>8__locals1.value.ToString(), 1024);
		gclass2["inline"] = false;
		gclass[key] = new GClass497(gclass2);
		GClass499 gclass3 = gclass;
		if (CS$<>8__locals1.footer.Length > 0)
		{
			gclass3["footer"] = Class126.smethod_13(CS$<>8__locals1.footer.ToString(), Class126.smethod_42(CS$<>8__locals1.entry.genum149_0));
		}
		if (CS$<>8__locals1.entry.int_0 > 0)
		{
			gclass3["url"] = GClass522.smethod_2(CS$<>8__locals1.entry.int_0);
		}
		if (CS$<>8__locals1.entry.int_1 > 0)
		{
			Class143.Enum19 enum19_ = class143_0.enum19_0;
			if (enum19_ != Class143.Enum19.Thumbnail)
			{
				if (enum19_ == Class143.Enum19.Image)
				{
					GClass499 gclass4 = gclass3;
					string key2 = "image";
					GClass499 gclass5 = new GClass499();
					gclass5["url"] = GClass522.smethod_4(CS$<>8__locals1.entry.int_1);
					gclass4[key2] = gclass5;
				}
			}
			else
			{
				GClass499 gclass6 = gclass3;
				string key3 = "thumbnail";
				GClass499 gclass7 = new GClass499();
				gclass7["url"] = GClass522.smethod_3(CS$<>8__locals1.entry.int_1);
				gclass6[key3] = gclass7;
			}
		}
		Func<Class139.Class140, string> func_ = class140_0.func_0;
		string text = (func_ != null) ? func_(class140_0) : null;
		if (!string.IsNullOrEmpty(text))
		{
			gclass3["description"] = "__**" + text + "**__";
		}
		return gclass3;
	}

	// Token: 0x06004730 RID: 18224 RVA: 0x001CDE24 File Offset: 0x001CC024
	private static string Attribute(Class80.Class81 class81_0, Class143.Enum18 enum18_0)
	{
		switch (enum18_0)
		{
		case Class143.Enum18.Ar:
			return Class126.smethod_25(class81_0, GEnum170.ApproachRate, "AR");
		case Class143.Enum18.Cs:
			return Class126.smethod_25(class81_0, GEnum170.CircleSize, "CS");
		case Class143.Enum18.Hp:
			return Class126.smethod_25(class81_0, GEnum170.DrainRate, "HP");
		default:
			return Class126.smethod_25(class81_0, GEnum170.OverallDifficulty, "OD");
		}
	}

	// Token: 0x06004731 RID: 18225 RVA: 0x001CDE7C File Offset: 0x001CC07C
	private static void smethod_3(StringBuilder stringBuilder_0, Class143.Class144 class144_0, Class139.Class140 class140_0, int int_2, Class126.Class127 class127_0)
	{
		Class80.Class81 class81_ = class140_0.class81_0;
		bool flag;
		string value = (flag = (class144_0.byte_0 == byte.MaxValue)) ? string.Empty : "**";
		switch (class144_0.enum18_0)
		{
		case Class143.Enum18.Grade:
		{
			string text = class81_.bool_2 ? class81_.string_6 : "F";
			stringBuilder_0.Append(flag ? text : Class126.smethod_11(text));
			if (!class81_.bool_2 && class81_.genum149_0 != GEnum149.CatchTheBeat)
			{
				int value2 = (class81_.int_10 > 0) ? (100 * class81_.TotalHits / class81_.int_10) : 100;
				stringBuilder_0.Append('@').Append(value2).Append('%');
				return;
			}
			break;
		}
		case Class143.Enum18.Mods:
			stringBuilder_0.Append('+').Append(Class126.smethod_17(class81_));
			return;
		case Class143.Enum18.Score:
			stringBuilder_0.Append(Class126.smethod_3(class81_.long_0));
			return;
		case Class143.Enum18.Accuracy:
			stringBuilder_0.Append(Class126.smethod_0(class81_.double_0)).Append('%');
			return;
		case Class143.Enum18.ScoreDate:
			if (flag)
			{
				stringBuilder_0.Append("Played ").Append((DateTime.UtcNow < class81_.dateTime_0.AddDays(1.0)) ? Class126.smethod_7(class81_.dateTime_0) : (class81_.dateTime_0.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) + " UTC"));
				return;
			}
			stringBuilder_0.Append("<t:").Append(Class126.smethod_6(class81_.dateTime_0)).Append(":R>");
			return;
		case Class143.Enum18.Pp:
		{
			string value3 = flag ? string.Empty : "~~";
			double? num = (!class144_0.bool_1 || Class126.smethod_28(class81_)) ? null : class81_.nullable_2;
			bool flag2;
			string value4 = (flag2 = (class81_.nullable_3 != null)) ? Class126.smethod_1(Math.Max(class81_.nullable_3.Value, class81_.nullable_1.GetValueOrDefault())) : string.Empty;
			stringBuilder_0.Append(value).Append((class81_.nullable_1 != null) ? Class126.smethod_1(class81_.nullable_1.Value) : "-");
			if (class144_0.bool_0 && flag2 && num != null)
			{
				stringBuilder_0.Append(value).Append('/').Append(value4).Append("PP ").Append(value3).Append('(').Append(Class126.smethod_1(num.Value)).Append("pp)").Append(value3);
				return;
			}
			if (flag2 && (class144_0.bool_0 || (class144_0.bool_2 && num == null)))
			{
				stringBuilder_0.Append(value).Append('/').Append(value4).Append("PP");
				return;
			}
			if (num != null)
			{
				stringBuilder_0.Append("pp").Append(value).Append(' ').Append(value3).Append('(').Append(Class126.smethod_1(num.Value)).Append("pp)").Append(value3);
				return;
			}
			stringBuilder_0.Append("pp").Append(value);
			return;
		}
		case Class143.Enum18.Combo:
			stringBuilder_0.Append(value).Append(class81_.int_8).Append('x').Append(value);
			if (class144_0.bool_3)
			{
				stringBuilder_0.Append('/').Append((class81_.int_9 > 0) ? (class81_.int_9.ToString(CultureInfo.InvariantCulture) + "x") : "-");
				return;
			}
			break;
		case Class143.Enum18.Hitresults:
			if (class144_0.bool_4)
			{
				stringBuilder_0.Append(Class126.smethod_43(class81_));
				return;
			}
			if (!flag)
			{
				stringBuilder_0.Append(class81_.int_7).Append(Class126.Emote("miss", " miss"));
				return;
			}
			stringBuilder_0.Append(class81_.int_7).Append(" miss");
			return;
		case Class143.Enum18.Ratio:
		{
			float num2 = (float)class81_.int_5;
			int value5 = 0;
			if (class81_.int_2 > 0)
			{
				num2 /= (float)class81_.int_2;
				value5 = 1;
			}
			stringBuilder_0.Append(num2.ToString("0.00", CultureInfo.InvariantCulture)).Append(':').Append(value5);
			return;
		}
		case Class143.Enum18.Stars:
			stringBuilder_0.Append((class81_.nullable_4 != null) ? Class126.smethod_0(class81_.nullable_4.Value) : "-").Append('★');
			return;
		case Class143.Enum18.Length:
		{
			string value6 = flag ? string.Empty : "`";
			stringBuilder_0.Append(value6).Append(Class126.smethod_8((int)Class126.smethod_27(class81_))).Append(value6);
			return;
		}
		case Class143.Enum18.Ar:
		case Class143.Enum18.Cs:
		case Class143.Enum18.Hp:
		case Class143.Enum18.Od:
		{
			string value7 = flag ? string.Empty : "`";
			stringBuilder_0.Append(value7).Append(Class139.Attribute(class81_, class144_0.enum18_0)).Append(value7);
			return;
		}
		case Class143.Enum18.Bpm:
		{
			string text2 = Class126.smethod_0(Class126.smethod_26(class81_));
			string text3 = Class124.Emote("bpm");
			stringBuilder_0.Append(value).Append((class144_0.bool_5 || flag || text3.Length <= 0) ? (text2 + " BPM") : (text3 + " " + text2)).Append(value);
			return;
		}
		case Class143.Enum18.CountObjects:
			Class139.smethod_4(stringBuilder_0, class144_0, flag, "count_objects", "object", (int)((class140_0.gclass1051_0 != null) ? (class140_0.gclass1051_0.ushort_0 + class140_0.gclass1051_0.ushort_1 + class140_0.gclass1051_0.ushort_2) : 0));
			return;
		case Class143.Enum18.CountSliders:
		{
			bool bool_ = flag;
			string string_ = "count_sliders";
			string string_2 = "slider";
			GClass1051 gclass1051_ = class140_0.gclass1051_0;
			Class139.smethod_4(stringBuilder_0, class144_0, bool_, string_, string_2, (int)((gclass1051_ != null) ? gclass1051_.ushort_1 : 0));
			return;
		}
		case Class143.Enum18.CountSpinners:
		{
			bool bool_2 = flag;
			string string_3 = "count_spinners";
			string string_4 = "spinner";
			GClass1051 gclass1051_2 = class140_0.gclass1051_0;
			Class139.smethod_4(stringBuilder_0, class144_0, bool_2, string_3, string_4, (int)((gclass1051_2 != null) ? gclass1051_2.ushort_2 : 0));
			return;
		}
		case Class143.Enum18.MapRankedDate:
		{
			DateTime? dateTime = (class127_0 != null) ? class127_0.nullable_0 : null;
			if (dateTime != null)
			{
				DateTime valueOrDefault = dateTime.GetValueOrDefault();
				string text4 = Class126.smethod_50(int_2);
				if (text4 != null)
				{
					stringBuilder_0.Append(text4).Append(' ');
				}
				if (DateTime.UtcNow < valueOrDefault.AddDays(1.0))
				{
					stringBuilder_0.Append(flag ? Class126.smethod_7(valueOrDefault) : ("<t:" + Class126.smethod_6(valueOrDefault) + ":R>"));
					return;
				}
				stringBuilder_0.Append(flag ? (valueOrDefault.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) + " UTC") : ("<t:" + Class126.smethod_6(valueOrDefault) + ":f>"));
				return;
			}
			break;
		}
		case Class143.Enum18.Mapper:
		{
			string text5 = class144_0.bool_6 ? Class126.smethod_50(int_2) : null;
			stringBuilder_0.Append((text5 != null) ? (text5 + " mapset by ") : "Mapset by ").Append(class81_.string_5 ?? string.Empty);
			break;
		}
		default:
			return;
		}
	}

	// Token: 0x06004732 RID: 18226 RVA: 0x001CE598 File Offset: 0x001CC798
	private static void smethod_4(StringBuilder stringBuilder_0, Class143.Class144 class144_0, bool bool_0, string string_0, string string_1, int int_2)
	{
		string text = Class124.Emote(string_0);
		if (!class144_0.bool_5 && !bool_0 && text.Length > 0)
		{
			stringBuilder_0.Append(text).Append(' ').Append(int_2);
			return;
		}
		stringBuilder_0.Append(int_2).Append(' ').Append(string_1).Append((int_2 == 1) ? string.Empty : "s");
	}

	// Token: 0x06004733 RID: 18227 RVA: 0x001CE604 File Offset: 0x001CC804
	internal static string smethod_5(Class80.Class81 class81_0, GClass1051 gclass1051_0)
	{
		Class62.Class63 @class = Class62.smethod_3(class81_0.genum149_0);
		List<Class62.Class64> list = (@class != null) ? @class.list_0 : null;
		if (class81_0.nullable_1 == null || list == null)
		{
			return null;
		}
		List<Class62.Class64> list2 = (from class64_0 in list
		where !class64_0.bool_0
		select class64_0).Take(100).ToList<Class62.Class64>();
		double pp = class81_0.nullable_1.Value;
		int num = list2.Count((Class62.Class64 class64_0) => class64_0.double_0 > pp);
		if (num >= 100)
		{
			return null;
		}
		int num2 = Class126.Approved(class81_0, gclass1051_0);
		if (num2 != 1 && num2 != 2)
		{
			return "Personal Best #" + (num + 1).ToString() + " (if ranked)";
		}
		int num3 = num;
		while (num3 < list2.Count && list2[num3].double_0 <= pp)
		{
			if (Class139.smethod_6(list2[num3], class81_0))
			{
				return "Personal Best #" + (num3 + 1).ToString();
			}
			num3++;
		}
		if (list2.Take(num).Any((Class62.Class64 class64_0) => class64_0.string_0 == class81_0.string_1 || (class81_0.int_0 > 0 && class64_0.int_0 == class81_0.int_0)))
		{
			return null;
		}
		return "Personal Best #" + (num + 1).ToString();
	}

	// Token: 0x06004734 RID: 18228 RVA: 0x001CE77C File Offset: 0x001CC97C
	private static bool smethod_6(Class62.Class64 class64_0, Class80.Class81 class81_0)
	{
		GClass934 gclass934_ = class64_0.gclass934_0;
		return gclass934_ != null && class64_0.string_0 == class81_0.string_1 && (long)gclass934_.GetScore() == class81_0.long_0 && gclass934_.int_0 == class81_0.int_8 && (int)gclass934_.ushort_1 == class81_0.int_2 && (int)gclass934_.ushort_0 == class81_0.int_3 && (int)gclass934_.ushort_2 == class81_0.int_4 && (int)gclass934_.ushort_5 == class81_0.int_7;
	}

	// Token: 0x06004735 RID: 18229 RVA: 0x001CE800 File Offset: 0x001CCA00
	internal static void smethod_7(GClass499 gclass499_0, List<Class139.Class140> list_0, int int_2, string string_0, int int_3, bool bool_0 = false)
	{
		Class129.Start(gclass499_, list_0.Count, 1, int_2, delegate(Class129.Class130 class130_0, GClass499 gclass499_0)
		{
			Class139.Class140 item = list_0[class130_0.int_0];
			Class139.smethod_0(item, delegate
			{
				GClass499 gclass2;
				try
				{
					GClass499 gclass = new GClass499();
					string key = "content";
					string string_;
					if (string_0 != null)
					{
						if (int_3 < 0 || int_3 == class130_0.int_0)
						{
							string_ = string_0;
							goto IL_52;
						}
					}
					string_ = string.Empty;
					IL_52:
					gclass[key] = string_;
					gclass["embeds"] = new GClass497(Class139.smethod_1(item));
					gclass["components"] = (Class143.Current.bool_2 ? Class129.Buttons(class130_0) : new GClass497());
					gclass2 = gclass;
				}
				catch (Exception exception_)
				{
					GClass1479.smethod_3(exception_, "building a score embed", GEnum206.Runtime);
					gclass2 = Class126.smethod_56("Something went wrong.");
					gclass2["components"] = new GClass497();
				}
				Class129.Edit(class130_0, gclass499_0, gclass2, null, null);
			});
		}, null, bool_0);
	}

	// Token: 0x06004736 RID: 18230 RVA: 0x0003269B File Offset: 0x0003089B
	[CompilerGenerated]
	internal static bool smethod_8(ref Class139.<>c__DisplayClass5_0 <>c__DisplayClass5_0_0)
	{
		return <>c__DisplayClass5_0_0.entry.genum149_0 != GEnum149.OsuMania && <>c__DisplayClass5_0_0.mark == -1;
	}

	// Token: 0x06004737 RID: 18231 RVA: 0x000326B6 File Offset: 0x000308B6
	[CompilerGenerated]
	internal static bool smethod_9(ref Class139.<>c__DisplayClass5_0 <>c__DisplayClass5_0_0)
	{
		Class126.Class127 info = <>c__DisplayClass5_0_0.info;
		return info == null || info.nullable_0 == null;
	}

	// Token: 0x06004738 RID: 18232 RVA: 0x001CE84C File Offset: 0x001CCA4C
	[CompilerGenerated]
	internal static bool smethod_10(ref Class139.<>c__DisplayClass5_0 <>c__DisplayClass5_0_0)
	{
		if (<>c__DisplayClass5_0_0.approved >= 1 && <>c__DisplayClass5_0_0.approved <= 4)
		{
			Class126.Class127 info = <>c__DisplayClass5_0_0.info;
			if (info != null && info.nullable_0 != null)
			{
				return <>c__DisplayClass5_0_0.values.Any((Class143.Class144 class144_0) => class144_0.enum18_0 == Class143.Enum18.MapRankedDate);
			}
		}
		return false;
	}

	// Token: 0x06004739 RID: 18233 RVA: 0x000326D1 File Offset: 0x000308D1
	[CompilerGenerated]
	internal static bool smethod_11(Class143.Class144 class144_0, ref Class139.<>c__DisplayClass5_0 <>c__DisplayClass5_0_0)
	{
		return (class144_0.enum18_0 == Class143.Enum18.Ratio && Class139.smethod_8(ref <>c__DisplayClass5_0_0)) || (class144_0.enum18_0 == Class143.Enum18.MapRankedDate && Class139.smethod_9(ref <>c__DisplayClass5_0_0));
	}

	// Token: 0x0600473A RID: 18234 RVA: 0x000326F8 File Offset: 0x000308F8
	[CompilerGenerated]
	internal static bool smethod_12(Class143.Class144 class144_0)
	{
		return class144_0 != null && (class144_0.enum18_0 == Class143.Enum18.Ar || class144_0.enum18_0 == Class143.Enum18.Cs || class144_0.enum18_0 == Class143.Enum18.Hp || class144_0.enum18_0 == Class143.Enum18.Od);
	}

	// Token: 0x0600473B RID: 18235 RVA: 0x001CE8B0 File Offset: 0x001CCAB0
	[CompilerGenerated]
	internal static void smethod_13(Class143.Class144 class144_0, Class143.Class144 class144_1, bool bool_0, bool bool_1, ref Class139.<>c__DisplayClass5_0 <>c__DisplayClass5_0_0)
	{
		if (bool_0)
		{
			<>c__DisplayClass5_0_0.writer.Append((class144_0.byte_0 == 0) ? "\t" : " • ");
			return;
		}
		if (class144_0.byte_0 == 255)
		{
			<>c__DisplayClass5_0_0.writer = <>c__DisplayClass5_0_0.footer;
			return;
		}
		if (class144_1 != null && class144_1.byte_0 == 0)
		{
			<>c__DisplayClass5_0_0.writer = <>c__DisplayClass5_0_0.value;
			return;
		}
		if (class144_1 != null || bool_1)
		{
			<>c__DisplayClass5_0_0.writer.Append('\n');
		}
	}

	// Token: 0x04003415 RID: 13333
	internal const int int_0 = -1;

	// Token: 0x04003416 RID: 13334
	internal const int int_1 = -2;

	// Token: 0x020009F7 RID: 2551
	internal sealed class Class140
	{
		// Token: 0x04003417 RID: 13335
		public Class80.Class81 class81_0;

		// Token: 0x04003418 RID: 13336
		public GClass1051 gclass1051_0;

		// Token: 0x04003419 RID: 13337
		public GClass934 gclass934_0;

		// Token: 0x0400341A RID: 13338
		public Func<Class139.Class140, string> func_0;

		// Token: 0x0400341B RID: 13339
		public int int_0;
	}
}
