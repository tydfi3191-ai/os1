using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x020009FD RID: 2557
internal static class Class141
{
	// Token: 0x06004748 RID: 18248 RVA: 0x001CEA88 File Offset: 0x001CCC88
	internal static GClass499 smethod_0()
	{
		GClass499 gclass = Class125.smethod_1("builder", "Build your own score embed format");
		GClass499 gclass2 = gclass;
		string key = "options";
		object[] array = new object[2];
		int num = 0;
		GClass499 gclass3 = new GClass499();
		gclass3["type"] = 1;
		gclass3["name"] = "edit";
		gclass3["description"] = "Edit your score embed format";
		array[num] = gclass3;
		int num2 = 1;
		GClass499 gclass4 = new GClass499();
		gclass4["type"] = 1;
		gclass4["name"] = "default";
		gclass4["description"] = "Reset your score embed format to the default";
		array[num2] = gclass4;
		gclass2[key] = new GClass497(array);
		return gclass;
	}

	// Token: 0x06004749 RID: 18249 RVA: 0x001CEB44 File Offset: 0x001CCD44
	internal static void smethod_1(GClass499 gclass499_0)
	{
		Class141.<>c__DisplayClass9_0 CS$<>8__locals1 = new Class141.<>c__DisplayClass9_0();
		string a = (string)gclass499_0.SelectToken("data.options[0].name");
		Class80.Class81 @class = Class80.Get(Class126.ProfileName).FirstOrDefault<Class80.Class81>();
		if (@class == null)
		{
			Class124.smethod_10(gclass499_0, Class125.smethod_9("Play a map first: the preview shows your latest play."));
			return;
		}
		Class143 class2 = Class143.Current.Clone();
		if (a == "default")
		{
			class2 = Class143.Default();
			Class143.Save(class2);
		}
		GClass499 gclass = new GClass499();
		gclass["type"] = 5;
		string key = "data";
		GClass499 gclass2 = new GClass499();
		gclass2["flags"] = 64;
		gclass[key] = gclass2;
		Class124.smethod_10(gclass499_0, gclass);
		Class141.<>c__DisplayClass9_0 CS$<>8__locals2 = CS$<>8__locals1;
		Class141.Class142 class3 = new Class141.Class142();
		int num = ++Class141.int_3;
		class3.string_0 = num.ToString(CultureInfo.InvariantCulture);
		class3.gclass499_0 = gclass499_0;
		class3.class140_0 = new Class139.Class140
		{
			class81_0 = @class,
			gclass1051_0 = GClass1507.smethod_7(@class.string_1)
		};
		class3.class143_0 = class2;
		class3.dateTime_0 = DateTime.UtcNow + Class141.timeSpan_0;
		CS$<>8__locals2.session = class3;
		Class141.dictionary_0[CS$<>8__locals1.session.string_0] = CS$<>8__locals1.session;
		Class139.smethod_0(CS$<>8__locals1.session.class140_0, delegate
		{
			Class141.Show(CS$<>8__locals1.session);
		});
	}

	// Token: 0x0600474A RID: 18250 RVA: 0x001CEC98 File Offset: 0x001CCE98
	internal static void smethod_2()
	{
		if (Class141.dictionary_0.Count == 0)
		{
			return;
		}
		DateTime now = DateTime.UtcNow;
		IEnumerable<Class141.Class142> values = Class141.dictionary_0.Values;
		Func<Class141.Class142, bool> <>9__0;
		Func<Class141.Class142, bool> predicate;
		if ((predicate = <>9__0) == null)
		{
			predicate = (<>9__0 = ((Class141.Class142 class142_0) => now >= class142_0.dateTime_0));
		}
		foreach (Class141.Class142 @class in values.Where(predicate).ToList<Class141.Class142>())
		{
			Class141.dictionary_0.Remove(@class.string_0);
			GClass499 gclass499_ = @class.gclass499_0;
			GClass499 gclass = new GClass499();
			gclass["content"] = (@class.bool_1 ? "⚠️ Something went wrong while saving settings" : "Settings saved successfully ✅");
			gclass["components"] = new GClass497();
			Class124.smethod_11(gclass499_, gclass);
		}
	}

	// Token: 0x0600474B RID: 18251 RVA: 0x001CED88 File Offset: 0x001CCF88
	private static void Show(Class141.Class142 class142_0)
	{
		Class143.Enum18? nullable_ = class142_0.nullable_0;
		int num;
		if (nullable_ != null)
		{
			Class143.Enum18 valueOrDefault = nullable_.GetValueOrDefault();
			num = Class141.smethod_3(class142_0.class143_0, valueOrDefault);
		}
		else
		{
			num = -1;
		}
		int num2 = num;
		GClass499 gclass = new GClass499();
		gclass["content"] = (class142_0.bool_1 ? "⚠️ Something went wrong while saving settings" : "Embed preview:");
		gclass["embeds"] = new GClass497(Class139.smethod_2(class142_0.class140_0, class142_0.class143_0, (num2 >= 0) ? num2 : -2));
		gclass["components"] = Class141.smethod_8(class142_0);
		GClass499 gclass499_ = gclass;
		Class124.smethod_11(class142_0.gclass499_0, gclass499_);
	}

	// Token: 0x0600474C RID: 18252 RVA: 0x001CEE30 File Offset: 0x001CD030
	private static int smethod_3(Class143 class143_0, Class143.Enum18 enum18_0)
	{
		return class143_0.list_0.FindIndex((Class143.Class144 class144_0) => class144_0.enum18_0 == enum18_0);
	}

	// Token: 0x0600474D RID: 18253 RVA: 0x00032790 File Offset: 0x00030990
	private static string smethod_4(Class141.Class142 class142_0, string string_0)
	{
		return "eb:" + class142_0.string_0 + ":" + string_0;
	}

	// Token: 0x0600474E RID: 18254 RVA: 0x001CEE64 File Offset: 0x001CD064
	private static GClass499 smethod_5(params GClass499[] gclass499_0)
	{
		GClass499 gclass = new GClass499();
		gclass["type"] = 1;
		gclass["components"] = new GClass497(gclass499_0);
		return gclass;
	}

	// Token: 0x0600474F RID: 18255 RVA: 0x001CEE9C File Offset: 0x001CD09C
	private static GClass499 smethod_6(Class141.Class142 class142_0, string string_0, string string_1, int int_4, bool bool_0, string string_2 = null)
	{
		GClass499 gclass = new GClass499();
		gclass["type"] = 2;
		gclass["style"] = int_4;
		gclass["custom_id"] = Class141.smethod_4(class142_0, string_0);
		gclass["label"] = string_1;
		gclass["disabled"] = bool_0;
		GClass499 gclass2 = gclass;
		if (string_2 != null)
		{
			GClass499 gclass3 = gclass2;
			string key = "emoji";
			GClass499 gclass4 = new GClass499();
			gclass4["name"] = string_2;
			gclass3[key] = gclass4;
		}
		return gclass2;
	}

	// Token: 0x06004750 RID: 18256 RVA: 0x001CEF34 File Offset: 0x001CD134
	private static GClass499 smethod_7(string string_0, string string_1, bool bool_0, string string_2 = null)
	{
		GClass499 gclass = new GClass499();
		gclass["label"] = string_0;
		gclass["value"] = string_1;
		gclass["default"] = bool_0;
		GClass499 gclass2 = gclass;
		if (string_2 != null)
		{
			gclass2["description"] = string_2;
		}
		return gclass2;
	}

	// Token: 0x06004751 RID: 18257 RVA: 0x001CEF90 File Offset: 0x001CD190
	private static GClass499 Menu(Class141.Class142 class142_0, string string_0, string string_1, bool bool_0, int int_4, int int_5, params GClass499[] gclass499_0)
	{
		GClass499 gclass = new GClass499();
		gclass["type"] = 3;
		gclass["custom_id"] = Class141.smethod_4(class142_0, string_0);
		gclass["options"] = new GClass497(gclass499_0);
		gclass["disabled"] = bool_0;
		gclass["min_values"] = int_4;
		gclass["max_values"] = int_5;
		GClass499 gclass2 = gclass;
		if (string_1 != null)
		{
			gclass2["placeholder"] = string_1;
		}
		return gclass2;
	}

	// Token: 0x06004752 RID: 18258 RVA: 0x001CF02C File Offset: 0x001CD22C
	private static GClass497 smethod_8(Class141.Class142 class142_0)
	{
		Class143 class143_ = class142_0.class143_0;
		GClass497 gclass = new GClass497
		{
			Class141.smethod_5(new GClass499[]
			{
				Class141.Menu(class142_0, "section", "Choose an embed section", false, 1, 1, new GClass499[]
				{
					Class141.smethod_7("Score data", "score_data", class142_0.enum17_0 == Class141.Enum17.ScoreData, null),
					Class141.smethod_7("Image", "image", class142_0.enum17_0 == Class141.Enum17.Image, null),
					Class141.smethod_7("Buttons", "buttons", class142_0.enum17_0 == Class141.Enum17.Buttons, null)
				})
			})
		};
		switch (class142_0.enum17_0)
		{
		case Class141.Enum17.ScoreData:
			gclass.Add(Class141.smethod_5(new GClass499[]
			{
				Class141.Menu(class142_0, "value", "Select a value to display", false, 1, 1, Class141.valueTuple_0.Select(delegate([TupleElementNames(new string[]
				{
					"Kind",
					"Label",
					"Value",
					"Description"
				})] ValueTuple<Class143.Enum18?, string, string, string> valueTuple_0)
				{
					string item = valueTuple_0.Item2;
					string item2 = valueTuple_0.Item3;
					bool bool_;
					if (valueTuple_0.Item1 != null)
					{
						Class143.Enum18? nullable_2 = class142_0.nullable_0;
						Class143.Enum18? item3 = valueTuple_0.Item1;
						bool_ = (nullable_2.GetValueOrDefault() == item3.GetValueOrDefault() & nullable_2 != null == (item3 != null));
					}
					else
					{
						bool_ = class142_0.bool_0;
					}
					return Class141.smethod_7(item, item2, bool_, valueTuple_0.Item4);
				}).ToArray<GClass499>())
			}));
			if (class142_0.bool_0)
			{
				gclass.Add(Class141.smethod_5(new GClass499[]
				{
					Class141.smethod_6(class142_0, "show_artist", "Show", 1, class143_.bool_0, null),
					Class141.smethod_6(class142_0, "hide_artist", "Hide", 1, !class143_.bool_0, null),
					Class141.smethod_6(class142_0, "reset", "Reset all", 4, false, null)
				}));
			}
			else
			{
				Class143.Enum18? nullable_ = class142_0.nullable_0;
				if (nullable_ != null)
				{
					Class143.Enum18 valueOrDefault = nullable_.GetValueOrDefault();
					int num = Class141.smethod_3(class143_, valueOrDefault);
					Class143.Class144 @class = (num >= 0) ? class143_.list_0[num] : null;
					if (valueOrDefault == Class143.Enum18.Stars)
					{
						gclass.Add(Class141.smethod_5(new GClass499[]
						{
							Class141.smethod_6(class142_0, "show_sr_title", "Show in title", 2, class143_.bool_1, null),
							Class141.smethod_6(class142_0, "hide_sr_title", "Hide in title", 2, !class143_.bool_1, null),
							Class141.smethod_6(class142_0, "show", "Show as value", 1, num >= 0, null),
							Class141.smethod_6(class142_0, "hide", "Hide value", 1, num < 0 || Class141.smethod_13(class143_, num), null),
							Class141.smethod_6(class142_0, "reset", "Reset all", 4, false, null)
						}));
					}
					else
					{
						gclass.Add(Class141.smethod_5(new GClass499[]
						{
							Class141.smethod_6(class142_0, "show", "Show", 1, num >= 0, null),
							Class141.smethod_6(class142_0, "hide", "Hide", 1, num < 0 || Class141.smethod_13(class143_, num), null),
							Class141.smethod_6(class142_0, "reset", "Reset all", 4, false, null)
						}));
					}
					switch (valueOrDefault)
					{
					case Class143.Enum18.Pp:
					{
						Class143.Class144 class2 = @class ?? new Class143.Class144();
						gclass.Add(Class141.smethod_5(new GClass499[]
						{
							Class141.Menu(class142_0, "pp", "Only show score pp", @class == null, 1, 1, new GClass499[]
							{
								Class141.smethod_7("Only show score pp", "score", !class2.bool_0 && !class2.bool_1, null),
								Class141.smethod_7("Show score pp & max pp", "max", class2.bool_0 && !class2.bool_1, null),
								Class141.smethod_7("Show score pp & if-FC pp", "if_fc", class2.bool_1 && !class2.bool_0 && !class2.bool_2, "Only shows score pp on FC"),
								Class141.smethod_7("Show score pp & max pp OR if-FC pp", "either", class2.bool_1 && class2.bool_2 && !class2.bool_0, "Shows max pp on FC, otherwise if-FC pp"),
								Class141.smethod_7("Show score pp, max pp & if-FC pp", "all", class2.bool_0 && class2.bool_1, null)
							})
						}));
						break;
					}
					case Class143.Enum18.Combo:
						gclass.Add(Class141.smethod_5(new GClass499[]
						{
							Class141.Menu(class142_0, "combo", "Only show score combo", @class == null, 0, 1, new GClass499[]
							{
								Class141.smethod_7("Show max combo", "max", (@class ?? new Class143.Class144()).bool_3, null)
							})
						}));
						break;
					case Class143.Enum18.Hitresults:
						gclass.Add(Class141.smethod_5(new GClass499[]
						{
							Class141.smethod_6(class142_0, "hitresults_full", "Full", 1, @class == null || @class.bool_4, null),
							Class141.smethod_6(class142_0, "hitresults_misses", "Only misses", 1, @class == null || !@class.bool_4, null)
						}));
						break;
					default:
						if (valueOrDefault - Class143.Enum18.Bpm > 3)
						{
							if (valueOrDefault == Class143.Enum18.Mapper)
							{
								gclass.Add(Class141.smethod_5(new GClass499[]
								{
									Class141.Menu(class142_0, "mapper", "Hide mapset status", @class == null, 0, 1, new GClass499[]
									{
										Class141.smethod_7("Include mapset status", "status", (@class ?? new Class143.Class144()).bool_6, "Note: Won't show on ranked maps if `Map ranked date` enabled")
									})
								}));
							}
						}
						else
						{
							GClass499 gclass2 = Class141.smethod_6(class142_0, "emote", "Emote", 1, @class == null || !@class.bool_5, null);
							string text = (valueOrDefault == Class143.Enum18.CountSliders) ? "count_sliders" : ((valueOrDefault == Class143.Enum18.CountObjects) ? "count_objects" : ((valueOrDefault == Class143.Enum18.CountSpinners) ? "count_spinners" : "bpm"));
							string text2 = Class126.smethod_9(text);
							if (text2 != null)
							{
								GClass499 gclass3 = gclass2;
								string key = "emoji";
								GClass499 gclass4 = new GClass499();
								gclass4["id"] = text2;
								gclass4["name"] = text;
								gclass3[key] = gclass4;
							}
							gclass.Add(Class141.smethod_5(new GClass499[]
							{
								gclass2,
								Class141.smethod_6(class142_0, "text", "Text", 1, @class == null || @class.bool_5, null)
							}));
						}
						break;
					}
					gclass.Add(Class141.smethod_9(class142_0, num));
				}
			}
			break;
		case Class141.Enum17.Image:
			gclass.Add(Class141.smethod_5(new GClass499[]
			{
				Class141.Menu(class142_0, "image", null, false, 1, 1, new GClass499[]
				{
					Class141.smethod_7("Thumbnail", "thumbnail", class143_.enum19_0 == Class143.Enum19.Thumbnail, null),
					Class141.smethod_7("Image", "image", class143_.enum19_0 == Class143.Enum19.Image, null),
					Class141.smethod_7("Hide", "hide", class143_.enum19_0 == Class143.Enum19.Hide, null)
				})
			}));
			break;
		case Class141.Enum17.Buttons:
			gclass.Add(Class141.smethod_5(new GClass499[]
			{
				Class141.Menu(class142_0, "buttons", "Hide buttons", false, 0, 1, new GClass499[]
				{
					Class141.smethod_7("Pagination", "pagination", class143_.bool_2, null)
				})
			}));
			break;
		}
		return gclass;
	}

	// Token: 0x06004753 RID: 18259 RVA: 0x001CF79C File Offset: 0x001CD99C
	private static GClass499 smethod_9(Class141.Class142 class142_0, int int_4)
	{
		List<Class143.Class144> list_ = class142_0.class143_0.list_0;
		bool bool_ = true;
		bool bool_2 = true;
		bool bool_3 = true;
		bool bool_4 = true;
		if (int_4 >= 0)
		{
			byte byte_ = list_[int_4].byte_0;
			bool_ = (Class141.smethod_10(list_, int_4) == 0);
			bool_2 = (byte_ == 0 || (int_4 == 1 && Class141.smethod_12(list_, 0) >= 10));
			bool_3 = (list_.Count == 1 || byte_ == byte.MaxValue);
			bool_4 = (Class141.smethod_11(list_, int_4) == 0);
		}
		return Class141.smethod_5(new GClass499[]
		{
			Class141.smethod_6(class142_0, "left", "Left", 3, bool_, "◀️"),
			Class141.smethod_6(class142_0, "up", "Up", 3, bool_2, "\ud83d\udd3c"),
			Class141.smethod_6(class142_0, "down", "Down", 3, bool_3, "\ud83d\udd3d"),
			Class141.smethod_6(class142_0, "right", "Right", 3, bool_4, "▶️")
		});
	}

	// Token: 0x06004754 RID: 18260 RVA: 0x001CF890 File Offset: 0x001CDA90
	private static int smethod_10(List<Class143.Class144> list_0, int int_4)
	{
		int num = 0;
		for (int i = int_4 - 1; i >= 0; i--)
		{
			if (list_0[i].byte_0 != list_0[int_4].byte_0)
			{
				break;
			}
			num++;
		}
		return num;
	}

	// Token: 0x06004755 RID: 18261 RVA: 0x001CF8D0 File Offset: 0x001CDAD0
	private static int smethod_11(List<Class143.Class144> list_0, int int_4)
	{
		int num = 0;
		for (int i = int_4 + 1; i < list_0.Count; i++)
		{
			if (list_0[i].byte_0 != list_0[int_4].byte_0)
			{
				break;
			}
			num++;
		}
		return num;
	}

	// Token: 0x06004756 RID: 18262 RVA: 0x001CF914 File Offset: 0x001CDB14
	private static int smethod_12(List<Class143.Class144> list_0, int int_4)
	{
		return list_0.Count((Class143.Class144 class144_0) => (int)class144_0.byte_0 == int_4);
	}

	// Token: 0x06004757 RID: 18263 RVA: 0x001CF940 File Offset: 0x001CDB40
	private static bool smethod_13(Class143 class143_0, int int_4)
	{
		return int_4 < 0 || int_4 >= class143_0.list_0.Count || (class143_0.list_0[int_4].byte_0 == 0 && (class143_0.list_0.Count < 2 || class143_0.list_0[1].byte_0 > 0));
	}

	// Token: 0x06004758 RID: 18264 RVA: 0x001CF99C File Offset: 0x001CDB9C
	internal static void smethod_14(GClass499 gclass499_0, string string_0)
	{
		string[] array = string_0.Split(new char[]
		{
			':'
		});
		GClass499 gclass = new GClass499();
		gclass["type"] = 6;
		Class124.smethod_10(gclass499_0, gclass);
		Class141.Class142 @class;
		if (array.Length == 3 && Class141.dictionary_0.TryGetValue(array[1], out @class))
		{
			GClass497 gclass2 = (gclass499_0.SelectToken("data.values") as GClass497) ?? new GClass497();
			string string_ = (gclass2.Count > 0) ? ((string)gclass2[0]) : null;
			List<Class143.Class144> list_ = (from class144_0 in @class.class143_0.list_0
			select class144_0.Clone()).ToList<Class143.Class144>();
			if (!Class141.Apply(@class, array[2], string_, (from gclass495_0 in gclass2
			select (string)gclass495_0).ToList<string>()))
			{
				@class.class143_0.list_0 = list_;
			}
			else
			{
				bool flag = true;
				int num = 1;
				while (num < @class.class143_0.list_0.Count && flag)
				{
					flag = (@class.class143_0.list_0[num - 1].byte_0 <= @class.class143_0.list_0[num].byte_0);
					num++;
				}
				if (!flag)
				{
					@class.class143_0.list_0 = list_;
				}
				else
				{
					Class143.Save(@class.class143_0);
					@class.bool_1 = false;
				}
			}
			@class.dateTime_0 = DateTime.UtcNow + Class141.timeSpan_0;
			Class141.Show(@class);
			return;
		}
	}

	// Token: 0x06004759 RID: 18265 RVA: 0x001CFB44 File Offset: 0x001CDD44
	private static bool Apply(Class141.Class142 class142_0, string string_0, string string_1, List<string> list_0)
	{
		Class143 class143_ = class142_0.class143_0;
		List<Class143.Class144> list_ = class143_.list_0;
		Class143.Enum18? nullable_ = class142_0.nullable_0;
		int num;
		if (nullable_ != null)
		{
			Class143.Enum18 valueOrDefault = nullable_.GetValueOrDefault();
			num = Class141.smethod_3(class143_, valueOrDefault);
		}
		else
		{
			num = -1;
		}
		int num2 = num;
		Class143.Class144 @class = (num2 >= 0) ? list_[num2] : null;
		if (string_0 != null)
		{
			switch (string_0.Length)
			{
			case 2:
			{
				char c = string_0[0];
				if (c != 'p')
				{
					if (c != 'u')
					{
						return false;
					}
					if (string_0 == "up")
					{
						return num2 >= 0 && Class141.smethod_16(list_, num2);
					}
					return false;
				}
				else
				{
					if (!(string_0 == "pp"))
					{
						return false;
					}
					if (@class == null)
					{
						return false;
					}
					@class.bool_0 = (string_1 == "max" || string_1 == "all");
					@class.bool_1 = (string_1 == "if_fc" || string_1 == "either" || string_1 == "all");
					@class.bool_2 = (string_1 == "either");
					return true;
				}
				break;
			}
			case 3:
			case 8:
			case 9:
			case 10:
			case 12:
			case 14:
			case 16:
				return false;
			case 4:
			{
				char c = string_0[0];
				if (c <= 'h')
				{
					if (c != 'd')
					{
						if (c != 'h')
						{
							return false;
						}
						if (!(string_0 == "hide"))
						{
							return false;
						}
						if (num2 >= 0 && !Class141.smethod_13(class143_, num2))
						{
							byte byte_ = list_[num2].byte_0;
							if (Class141.smethod_10(list_, num2) == 0 && num2 + 1 < list_.Count && list_[num2 + 1].byte_0 != byte_)
							{
								for (int i = num2 + 1; i < list_.Count; i++)
								{
									if (list_[i].byte_0 == 255)
									{
										break;
									}
									Class143.Class144 class2 = list_[i];
									class2.byte_0 -= 1;
								}
							}
							list_.RemoveAt(num2);
							return true;
						}
						return false;
					}
					else
					{
						if (string_0 == "down")
						{
							return num2 >= 0 && Class141.smethod_17(list_, num2);
						}
						return false;
					}
				}
				else if (c != 'l')
				{
					if (c != 's')
					{
						if (c != 't')
						{
							return false;
						}
						if (!(string_0 == "text"))
						{
							return false;
						}
					}
					else
					{
						if (string_0 == "show")
						{
							if (num2 < 0)
							{
								nullable_ = class142_0.nullable_0;
								if (nullable_ != null)
								{
									Class143.Enum18 valueOrDefault2 = nullable_.GetValueOrDefault();
									int num3 = list_.FindLastIndex((Class143.Class144 class144_0) => class144_0.byte_0 < byte.MaxValue);
									if (num3 < 0)
									{
										return false;
									}
									list_.Insert(num3 + 1, new Class143.Class144
									{
										enum18_0 = valueOrDefault2,
										byte_0 = list_[num3].byte_0 + 1
									});
									return true;
								}
							}
							return false;
						}
						return false;
					}
				}
				else
				{
					if (!(string_0 == "left"))
					{
						return false;
					}
					if (num2 >= 1 && Class141.smethod_10(list_, num2) != 0)
					{
						Class141.smethod_15(list_, num2 - 1, num2);
						return true;
					}
					return false;
				}
				break;
			}
			case 5:
			{
				char c = string_0[2];
				if (c <= 'g')
				{
					if (c != 'a')
					{
						if (c != 'g')
						{
							return false;
						}
						if (!(string_0 == "right"))
						{
							return false;
						}
						if (num2 >= 0 && Class141.smethod_11(list_, num2) != 0)
						{
							Class141.smethod_15(list_, num2, num2 + 1);
							return true;
						}
						return false;
					}
					else
					{
						if (string_0 == "image")
						{
							class143_.enum19_0 = ((string_1 == "image") ? Class143.Enum19.Image : ((string_1 == "hide") ? Class143.Enum19.Hide : Class143.Enum19.Thumbnail));
							return true;
						}
						return false;
					}
				}
				else
				{
					switch (c)
					{
					case 'l':
						if (string_0 == "value")
						{
							foreach (ValueTuple<Class143.Enum18?, string, string, string> valueTuple in Class141.valueTuple_0)
							{
								if (valueTuple.Item3 == string_1)
								{
									class142_0.bool_0 = (valueTuple.Item1 == null);
									class142_0.nullable_0 = valueTuple.Item1;
								}
							}
							return true;
						}
						return false;
					case 'm':
						if (!(string_0 == "combo"))
						{
							return false;
						}
						if (@class == null)
						{
							return false;
						}
						@class.bool_3 = list_0.Contains("max");
						return true;
					case 'n':
						return false;
					case 'o':
						if (!(string_0 == "emote"))
						{
							return false;
						}
						break;
					default:
						if (c != 's')
						{
							return false;
						}
						if (string_0 == "reset")
						{
							Class143 class3 = Class143.Default();
							class143_.list_0 = class3.list_0;
							class143_.bool_0 = class3.bool_0;
							class143_.bool_1 = class3.bool_1;
							return true;
						}
						return false;
					}
				}
				break;
			}
			case 6:
				if (!(string_0 == "mapper"))
				{
					return false;
				}
				if (@class == null)
				{
					return false;
				}
				@class.bool_6 = list_0.Contains("status");
				return true;
			case 7:
			{
				char c = string_0[0];
				if (c != 'b')
				{
					if (c != 's')
					{
						return false;
					}
					if (string_0 == "section")
					{
						class142_0.enum17_0 = ((string_1 == "score_data") ? Class141.Enum17.ScoreData : ((string_1 == "image") ? Class141.Enum17.Image : ((string_1 == "buttons") ? Class141.Enum17.Buttons : class142_0.enum17_0)));
						return true;
					}
					return false;
				}
				else
				{
					if (string_0 == "buttons")
					{
						class143_.bool_2 = list_0.Contains("pagination");
						return true;
					}
					return false;
				}
				break;
			}
			case 11:
			{
				char c = string_0[0];
				if (c != 'h')
				{
					if (c != 's')
					{
						return false;
					}
					if (string_0 == "show_artist")
					{
						class143_.bool_0 = true;
						return true;
					}
					return false;
				}
				else
				{
					if (string_0 == "hide_artist")
					{
						class143_.bool_0 = false;
						return true;
					}
					return false;
				}
				break;
			}
			case 13:
			{
				char c = string_0[0];
				if (c != 'h')
				{
					if (c != 's')
					{
						return false;
					}
					if (string_0 == "show_sr_title")
					{
						class143_.bool_1 = true;
						return true;
					}
					return false;
				}
				else
				{
					if (string_0 == "hide_sr_title")
					{
						class143_.bool_1 = false;
						return true;
					}
					return false;
				}
				break;
			}
			case 15:
				if (!(string_0 == "hitresults_full"))
				{
					return false;
				}
				goto IL_626;
			case 17:
				if (string_0 == "hitresults_misses")
				{
					goto IL_626;
				}
				return false;
			default:
				return false;
			}
			if (@class == null)
			{
				return false;
			}
			@class.bool_5 = (string_0 == "text");
			return true;
			IL_626:
			if (@class == null)
			{
				return false;
			}
			@class.bool_4 = (string_0 == "hitresults_full");
			return true;
		}
		return false;
	}

	// Token: 0x0600475A RID: 18266 RVA: 0x001D0194 File Offset: 0x001CE394
	private static void smethod_15(List<Class143.Class144> list_0, int int_4, int int_5)
	{
		Class143.Class144 value = list_0[int_4];
		list_0[int_4] = list_0[int_5];
		list_0[int_5] = value;
	}

	// Token: 0x0600475B RID: 18267 RVA: 0x001D01C0 File Offset: 0x001CE3C0
	private static bool smethod_16(List<Class143.Class144> list_0, int int_4)
	{
		if (list_0[int_4].byte_0 == 0)
		{
			return false;
		}
		byte byte_ = list_0[int_4].byte_0;
		int num = Class141.smethod_10(list_0, int_4);
		int? num2 = null;
		int num3 = 0;
		for (int i = int_4 - 1; i >= 0; i--)
		{
			Class143.Class144 @class = list_0[i];
			if (@class.byte_0 != byte_)
			{
				if (byte_ == 255)
				{
					num2 = new int?((int)@class.byte_0);
				}
				else
				{
					if (num2 == null)
					{
						num2 = new int?((int)@class.byte_0);
						num3++;
						goto IL_85;
					}
					if (num2.Value == (int)@class.byte_0)
					{
						num3++;
						goto IL_85;
					}
				}
				IL_A0:
				int num4 = Class141.smethod_11(list_0, int_4);
				if (list_0[int_4].byte_0 == 255)
				{
					list_0[int_4].byte_0 = (byte)(num2.GetValueOrDefault() + 1);
				}
				else
				{
					Class143.Class144 class2 = list_0[int_4];
					class2.byte_0 -= 1;
				}
				if (num == 0 && num4 == 0)
				{
					for (int j = int_4 + 1; j < list_0.Count; j++)
					{
						if (list_0[j].byte_0 == 255)
						{
							break;
						}
						Class143.Class144 class3 = list_0[j];
						class3.byte_0 -= 1;
					}
				}
				int num5 = (num3 <= num) ? num : num3;
				if (int_4 - num5 < 0)
				{
					return false;
				}
				Class143.Class144 item = list_0[int_4];
				list_0.RemoveAt(int_4);
				list_0.Insert(int_4 - num5, item);
				return true;
			}
			IL_85:;
		}
		goto IL_A0;
	}

	// Token: 0x0600475C RID: 18268 RVA: 0x001D0330 File Offset: 0x001CE530
	private static bool smethod_17(List<Class143.Class144> list_0, int int_4)
	{
		byte byte_ = list_0[int_4].byte_0;
		if (byte_ != 255)
		{
			if (list_0.Count != 1)
			{
				int num = Class141.smethod_10(list_0, int_4);
				int num2 = Class141.smethod_11(list_0, int_4);
				int num3 = Class141.smethod_12(list_0, (int)(byte_ + 1));
				if (num == 0 && num2 == 0)
				{
					if (byte_ == 0 && num3 == 0)
					{
						for (int i = int_4 + 1; i < list_0.Count; i++)
						{
							list_0[i].byte_0 = 0;
						}
					}
					else
					{
						for (int j = int_4 + 1; j < list_0.Count; j++)
						{
							if (list_0[j].byte_0 == 255)
							{
								break;
							}
							Class143.Class144 @class = list_0[j];
							@class.byte_0 -= 1;
						}
						if (num3 == 0)
						{
							list_0[int_4].byte_0 = byte.MaxValue;
						}
					}
				}
				else
				{
					Class143.Class144 class2 = list_0[int_4];
					class2.byte_0 += 1;
				}
				int num4;
				if (num3 <= 0)
				{
					if (num <= 0 && num2 <= 0)
					{
						num4 = list_0.AsEnumerable<Class143.Class144>().Reverse<Class143.Class144>().TakeWhile((Class143.Class144 class144_0) => class144_0.byte_0 == byte.MaxValue).Count<Class143.Class144>();
					}
					else
					{
						num4 = 0;
					}
				}
				else
				{
					num4 = num3;
				}
				int val = num4;
				int num5 = 1 + num2 + Math.Min(val, num);
				if (int_4 + num5 > list_0.Count)
				{
					return false;
				}
				Class143.Class144 item = list_0[int_4];
				list_0.RemoveAt(int_4);
				list_0.Insert(int_4 + num5 - 1, item);
				return true;
			}
		}
		return false;
	}

	// Token: 0x04003430 RID: 13360
	private const int int_0 = 5;

	// Token: 0x04003431 RID: 13361
	private const int int_1 = 6;

	// Token: 0x04003432 RID: 13362
	private const int int_2 = 64;

	// Token: 0x04003433 RID: 13363
	private static readonly TimeSpan timeSpan_0 = TimeSpan.FromSeconds(60.0);

	// Token: 0x04003434 RID: 13364
	private static readonly Dictionary<string, Class141.Class142> dictionary_0 = new Dictionary<string, Class141.Class142>(StringComparer.Ordinal);

	// Token: 0x04003435 RID: 13365
	private static int int_3;

	// Token: 0x04003436 RID: 13366
	[TupleElementNames(new string[]
	{
		"Kind",
		"Label",
		"Value",
		"Description"
	})]
	private static readonly ValueTuple<Class143.Enum18?, string, string, string>[] valueTuple_0 = new ValueTuple<Class143.Enum18?, string, string, string>[]
	{
		new ValueTuple<Class143.Enum18?, string, string, string>(null, "Artist", "artist", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Grade), "Grade", "grade", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Mods), "Mods", "mods", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Score), "Score", "score", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Accuracy), "Accuracy", "acc", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.ScoreDate), "Score date", "score_date", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Pp), "PP", "pp", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Combo), "Combo", "combo", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Hitresults), "Hitresults", "hitresults", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Ratio), "Ratio", "ratio", "Note: This value only shows for mania scores"),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Stars), "Stars", "sr", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Length), "Length", "len", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Ar), "AR", "ar", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Cs), "CS", "cs", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Hp), "HP", "hp", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Od), "OD", "od", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Bpm), "BPM", "bpm", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.CountObjects), "Count objects", "n_objects", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.CountSliders), "Count sliders", "n_sliders", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.CountSpinners), "Count spinners", "n_spinners", null),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.MapRankedDate), "Map ranked date", "ranked_date", "Note: This value only shows on ranked maps"),
		new ValueTuple<Class143.Enum18?, string, string, string>(new Class143.Enum18?(Class143.Enum18.Mapper), "Mapper", "mapper", null)
	};

	// Token: 0x020009FE RID: 2558
	private enum Enum17
	{
		// Token: 0x04003438 RID: 13368
		None,
		// Token: 0x04003439 RID: 13369
		ScoreData,
		// Token: 0x0400343A RID: 13370
		Image,
		// Token: 0x0400343B RID: 13371
		Buttons
	}

	// Token: 0x020009FF RID: 2559
	private sealed class Class142
	{
		// Token: 0x0400343C RID: 13372
		public string string_0;

		// Token: 0x0400343D RID: 13373
		public GClass499 gclass499_0;

		// Token: 0x0400343E RID: 13374
		public Class139.Class140 class140_0;

		// Token: 0x0400343F RID: 13375
		public Class143 class143_0;

		// Token: 0x04003440 RID: 13376
		public Class141.Enum17 enum17_0;

		// Token: 0x04003441 RID: 13377
		public Class143.Enum18? nullable_0;

		// Token: 0x04003442 RID: 13378
		public bool bool_0;

		// Token: 0x04003443 RID: 13379
		public bool bool_1;

		// Token: 0x04003444 RID: 13380
		public DateTime dateTime_0;
	}
}
