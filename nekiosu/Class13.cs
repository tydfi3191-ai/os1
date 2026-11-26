using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;

// Token: 0x0200092B RID: 2347
internal sealed class Class13 : GClass539
{
	// Token: 0x170002DA RID: 730
	// (get) Token: 0x060042A7 RID: 17063 RVA: 0x0002FCD4 File Offset: 0x0002DED4
	private static int MaxRows
	{
		get
		{
			return Math.Max(100, Math.Min(1000, GClass1486.gclass1493_3.method_5()));
		}
	}

	// Token: 0x060042A8 RID: 17064 RVA: 0x001AE574 File Offset: 0x001AC774
	internal Class13(bool bool_8 = false) : base(Class13.smethod_3(), true)
	{
		this.bool_5 = bool_8;
		this.gclass560_0 = new GClass560(new GStruct83(0, 100, 640, 278), GStruct84.Zero, false, 0f, GEnum192.Dialog);
		float num = 70f + GClass1187.gclass1433_0.method_4();
		this.gclass1367_0 = new GClass1367(string.Empty, 12f, new GStruct84(num, 56f), 0.95f, true, GStruct88.White);
		this.AddSprite(this.gclass1367_0);
		this.gclass1367_1 = new GClass1367(string.Empty, 11f, new GStruct84(num + 500f, 57f), 0.95f, true, new GStruct88(79, 179, 246));
		this.gclass1367_1.genum275_0 = GEnum275.TopRight;
		this.gclass1367_1.bool_1 = true;
		this.gclass1367_1.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.7f, 1f, 0, 100, (GEnum264)0);
		this.gclass1367_1.method_2(delegate(object sender, EventArgs e)
		{
			this.bool_5 = !this.bool_5;
			this.gclass560_0.method_19(GStruct84.Zero, 0f);
			this.method_16();
		});
		this.AddSprite(this.gclass1367_1);
		GClass1367 gclass = new GClass1367("Profile settings", 11f, new GStruct84(num + 500f, 38f), 0.95f, true, new GStruct88(79, 179, 246));
		gclass.genum275_0 = GEnum275.TopRight;
		gclass.bool_1 = true;
		gclass.string_0 = "Which plays count, your approximate rank, your picture and importing McOsu scores";
		gclass.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.7f, 1f, 0, 100, (GEnum264)0);
		gclass.method_2(delegate(object sender, EventArgs e)
		{
			this.Close(false);
			GClass1187.smethod_10(new Class16());
		});
		this.AddSprite(gclass);
		this.gclass1367_2 = new GClass1367("Most played", 11f, new GStruct84(num + 500f - 110f, 38f), 0.95f, true, new GStruct88(79, 179, 246));
		this.gclass1367_2.genum275_0 = GEnum275.TopRight;
		this.gclass1367_2.bool_1 = true;
		this.gclass1367_2.string_0 = "The beatmaps this profile played most";
		this.gclass1367_2.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.7f, 1f, 0, 100, (GEnum264)0);
		this.gclass1367_2.method_2(delegate(object sender, EventArgs e)
		{
			this.bool_6 = !this.bool_6;
			this.bool_5 = false;
			GClass1414 gclass2 = this.gclass1414_0;
			if (gclass2 != null)
			{
				gclass2.SetText(this.method_12());
			}
			this.method_11();
			this.gclass560_0.method_19(GStruct84.Zero, 0f);
			this.method_16();
		});
		this.AddSprite(this.gclass1367_2);
		this.gclass1367_3 = new GClass1367(string.Empty, 11f, new GStruct84(num, 38f), 0.95f, true, new GStruct88(79, 179, 246));
		this.gclass1367_3.bool_1 = true;
		this.gclass1367_3.string_0 = "Click for the next order";
		this.gclass1367_3.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.7f, 1f, 0, 100, (GEnum264)0);
		this.gclass1367_3.method_2(delegate(object sender, EventArgs e)
		{
			if (this.bool_6)
			{
				Class13.int_5 = (Class13.int_5 + 1) % Class13.string_2.Length;
			}
			else
			{
				Class13.int_4 = (Class13.int_4 + 1) % Class13.string_1.Length;
			}
			this.gclass560_0.method_19(GStruct84.Zero, 0f);
			this.method_16();
		});
		this.AddSprite(this.gclass1367_3);
		this.gclass1367_4 = new GClass1367(string.Empty, 11f, new GStruct84(num + 110f, 38f), 0.95f, true, new GStruct88(79, 179, 246));
		this.gclass1367_4.bool_1 = true;
		this.gclass1367_4.string_0 = "All plays, only the ones set offline, or only the ones set on Bancho";
		this.gclass1367_4.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.7f, 1f, 0, 100, (GEnum264)0);
		this.gclass1367_4.method_2(delegate(object sender, EventArgs e)
		{
			Class13.int_6 = (Class13.int_6 + 1) % Class13.string_3.Length;
			this.gclass560_0.method_19(GStruct84.Zero, 0f);
			this.method_16();
		});
		this.AddSprite(this.gclass1367_4);
		bool isConfigured = GClass1297.IsConfigured;
		this.gclass1367_5 = new GClass1367("Import Bancho data", 11f, new GStruct84(num + 215f, 38f), 0.95f, true, isConfigured ? new GStruct88(136, 221, 119) : new GStruct88(byte.MaxValue, 120, 120));
		this.gclass1367_5.bool_1 = true;
		this.gclass1367_5.string_0 = (isConfigured ? "Add the best plays of the osu! account with this profile's name, and its bonus pp" : "Needs the osu! API: set it up in Options (Online rankings)");
		this.gclass1367_5.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.7f, 1f, 0, 100, (GEnum264)0);
		this.gclass1367_5.method_2(delegate(object sender, EventArgs e)
		{
			if (GClass516.FullyOffline)
			{
				GClass1233.smethod_4("Internet is turned off in the launcher.", GStruct88.Orange, 4000, null);
				return;
			}
			if (!GClass1297.IsConfigured)
			{
				GClass1233.smethod_4("Set up the osu! API first: Options, Online rankings.", GStruct88.Orange, 5000, null);
				return;
			}
			this.Close(false);
			Class55.Start();
		});
		this.AddSprite(this.gclass1367_5);
		this.float_0 = 392f;
		base.method_6("Profile Manager", new GStruct88(79, 139, 246), delegate(object sender, EventArgs e)
		{
			GClass1187.smethod_10(new Class15(null));
		}, true, true, true);
		this.float_0 -= 50f;
		base.method_6("Close", GStruct88.Gray, null, true, true, false);
		Class13.class13_0 = this;
		this.method_16();
	}

	// Token: 0x060042A9 RID: 17065 RVA: 0x001AEA74 File Offset: 0x001ACC74
	internal override void Show()
	{
		this.gclass1414_0 = new GClass1414(this.method_12(), 11f, new GStruct84(70f + GClass1187.gclass1433_0.method_4(), 78f), 500f, 0.94f, false);
		this.gclass1414_0.int_0 = 120;
		this.gclass1414_0.method_4(delegate(GClass1414 gclass1414_1, bool bool_8)
		{
			if (this.gclass1414_0.GetText() == "Filter, e.g. name  pp>300  acc>=98  mods=hddt  +hr  -ez  grade>=s  combo>500  miss=0  age<30" || this.gclass1414_0.GetText() == "Filter, e.g. name  plays>=20")
			{
				this.gclass1414_0.SetText(string.Empty);
			}
		});
		this.gclass1414_0.method_3(delegate(GClass1414 gclass1414_1, bool bool_8)
		{
			this.method_11();
			string text = this.gclass1414_0.GetText() ?? string.Empty;
			text = ((text == "Filter, e.g. name  pp>300  acc>=98  mods=hddt  +hr  -ez  grade>=s  combo>500  miss=0  age<30" || text == "Filter, e.g. name  plays>=20") ? string.Empty : text.Trim());
			if (text != (this.bool_6 ? Class13.string_7 : Class13.string_5))
			{
				if (this.bool_6)
				{
					Class13.string_7 = text;
				}
				else
				{
					Class13.string_5 = text;
				}
				this.gclass560_0.method_19(GStruct84.Zero, 0f);
				this.method_16();
			}
		});
		this.gclass1405_0.method_13<GClass1360>(this.gclass1414_0.list_0);
		this.method_11();
		base.Show();
	}

	// Token: 0x060042AA RID: 17066 RVA: 0x001AEB1C File Offset: 0x001ACD1C
	private void method_11()
	{
		if (this.gclass1414_0 == null)
		{
			return;
		}
		string text = this.gclass1414_0.GetText();
		bool flag = text == "Filter, e.g. name  pp>300  acc>=98  mods=hddt  +hr  -ez  grade>=s  combo>500  miss=0  age<30" || text == "Filter, e.g. name  plays>=20";
		this.gclass1414_0.gclass1367_0.method_61(flag ? new GStruct88(140, 140, 140) : GStruct88.White);
		this.gclass1414_0.gclass1367_0.method_53(!flag);
	}

	// Token: 0x060042AB RID: 17067 RVA: 0x0002FCF1 File Offset: 0x0002DEF1
	internal override bool OnKeyDown(GEnum104 genum104_0)
	{
		return (this.gclass1414_0 == null || !this.gclass1414_0.method_0()) && base.OnKeyDown(genum104_0);
	}

	// Token: 0x060042AC RID: 17068 RVA: 0x001AEB9C File Offset: 0x001ACD9C
	private string method_12()
	{
		string text = this.bool_6 ? Class13.string_7 : Class13.string_5;
		if (text.Length > 0)
		{
			return text;
		}
		if (!this.bool_6)
		{
			return "Filter, e.g. name  pp>300  acc>=98  mods=hddt  +hr  -ez  grade>=s  combo>500  miss=0  age<30";
		}
		return "Filter, e.g. name  plays>=20";
	}

	// Token: 0x060042AD RID: 17069 RVA: 0x001AEBDC File Offset: 0x001ACDDC
	private static void smethod_0(GClass1051 gclass1051_0, string string_8, out string string_9, out string string_10)
	{
		if (gclass1051_0 != null)
		{
			string_9 = gclass1051_0.string_19;
			string_10 = (string.IsNullOrEmpty(gclass1051_0.string_21) ? null : gclass1051_0.string_21);
			return;
		}
		string_9 = string_8;
		string_10 = null;
		if (string_8 != null && string_8.EndsWith("]", StringComparison.Ordinal))
		{
			int num = string_8.LastIndexOf(" [", StringComparison.Ordinal);
			if (num > 0)
			{
				string_9 = string_8.Substring(0, num);
				string_10 = string_8.Substring(num + 2, string_8.Length - num - 3);
			}
		}
	}

	// Token: 0x060042AE RID: 17070 RVA: 0x001AEC54 File Offset: 0x001ACE54
	private float method_13(string string_8, float float_13, float float_14, GStruct88 gstruct88_6, float float_15 = 3.4028235E+38f)
	{
		if (string_8 == null)
		{
			return float_13;
		}
		string string_9 = "[" + string_8 + "]";
		if (Class13.smethod_1(string_9) > float_15)
		{
			int val = Math.Max(4, (int)(float_15 / 3.9f) - 5);
			string_9 = "[" + string_8.Substring(0, Math.Min(val, string_8.Length)).TrimEnd(Array.Empty<char>()) + "...]";
		}
		this.method_20(new GClass1367(string_9, 9f, new GStruct84(float_13, float_14), 0.95f, true, gstruct88_6));
		return float_13 + Class13.smethod_1(string_9) + 8f;
	}

	// Token: 0x060042AF RID: 17071 RVA: 0x0002FD11 File Offset: 0x0002DF11
	private static float smethod_1(string string_8)
	{
		return (float)string_8.Length * 3.9f;
	}

	// Token: 0x060042B0 RID: 17072 RVA: 0x001AECF0 File Offset: 0x001ACEF0
	private float method_14(string string_8, float float_13, float float_14, float float_15, GStruct88 gstruct88_6)
	{
		GClass1367 gclass = new GClass1367(string_8, 9f, new GStruct84(float_13, float_14), 0.95f, true, gstruct88_6);
		this.method_20(gclass);
		this.list_2.Add(gclass);
		if (float_15 <= 0f)
		{
			return float_13;
		}
		return float_13 + Math.Max(float_15, (string_8.Length == 0) ? 0f : (Class13.smethod_1(string_8) + 8f));
	}

	// Token: 0x060042B1 RID: 17073 RVA: 0x001AED5C File Offset: 0x001ACF5C
	private void method_15(Class62.Class64 class64_0, GClass1367 gclass1367_6)
	{
		Class13.<>c__DisplayClass63_0 CS$<>8__locals1 = new Class13.<>c__DisplayClass63_0();
		CS$<>8__locals1.play = class64_0;
		CS$<>8__locals1.<>4__this = this;
		CS$<>8__locals1.targets = new List<GClass1360>(this.list_2)
		{
			gclass1367_6
		};
		this.list_2.Clear();
		CS$<>8__locals1.score = CS$<>8__locals1.play.gclass934_0;
		CS$<>8__locals1.us = GClass1187.numberFormatInfo_0;
		CS$<>8__locals1.ifFullCombo = ((CS$<>8__locals1.play.gclass1051_0 == null) ? "If FC: needs the beatmap" : (Class82.smethod_1(CS$<>8__locals1.score, CS$<>8__locals1.play.gclass1051_0) ? "If FC: working it out..." : null));
		CS$<>8__locals1.asked = false;
		CS$<>8__locals1.rowGeneration = this.int_7;
		foreach (GClass1360 gclass in CS$<>8__locals1.targets)
		{
			gclass.bool_1 = true;
			EventHandler eventHandler_;
			if ((eventHandler_ = CS$<>8__locals1.<>9__2) == null)
			{
				eventHandler_ = (CS$<>8__locals1.<>9__2 = delegate(object sender, EventArgs e)
				{
					if (!CS$<>8__locals1.asked)
					{
						base.method_1();
					}
				});
			}
			gclass.method_34(eventHandler_);
		}
		CS$<>8__locals1.method_0();
	}

	// Token: 0x060042B2 RID: 17074 RVA: 0x0002FD20 File Offset: 0x0002DF20
	private static string smethod_2(string string_8, int int_8)
	{
		if (string_8.Length <= int_8)
		{
			return string_8;
		}
		return string_8.Substring(0, int_8 - 3) + "...";
	}

	// Token: 0x060042B3 RID: 17075 RVA: 0x001AEE7C File Offset: 0x001AD07C
	private static string smethod_3()
	{
		string value = GClass1486.gclass1494_23.GetValue();
		string text = (Class62.Mode == GEnum149.Osu) ? string.Empty : (GClass944.smethod_0(Class62.Mode) + " ");
		if (!string.IsNullOrEmpty(value))
		{
			return value + "'s " + text + "top plays";
		}
		if (text.Length <= 0)
		{
			return "Top plays";
		}
		return text + "top plays";
	}

	// Token: 0x060042B4 RID: 17076 RVA: 0x001AEEEC File Offset: 0x001AD0EC
	private void method_16()
	{
		this.int_7++;
		foreach (GClass1360 gclass in this.list_3)
		{
			this.gclass560_0.gclass1405_0.Remove(gclass);
			gclass.Dispose();
		}
		this.list_3.Clear();
		this.dictionary_2.Clear();
		this.method_22();
		Class62.Class63 @class = Class62.smethod_36(null, null);
		string text = (@class.int_3 > 0) ? ("   (" + @class.int_3.ToString() + " play(s) still being worked out)") : string.Empty;
		if (@class.int_4 > 0)
		{
			text = text + "   (" + @class.int_4.ToString() + " with McOsu's outdated pp)";
		}
		int count = @class.list_0.FindAll((Class62.Class64 class64_0) => class64_0.bool_0).Count;
		if (this.bool_5 && count == 0)
		{
			this.bool_5 = false;
		}
		int? num = (@class.int_0 <= 0 || @class.int_3 != 0) ? null : Class62.smethod_75(@class.double_0, new Action(this.method_19), null);
		string str = (num != null) ? string.Format(GClass1187.numberFormatInfo_0, "#{0:#,0}   ", num.Value) : string.Empty;
		Class75 class2 = new Class75(Class13.string_5);
		this.gclass1367_2.SetText(this.bool_6 ? "Top plays" : "Most played");
		this.gclass1367_3.SetText("Sort: " + (this.bool_6 ? Class13.string_2[Class13.int_5] : Class13.string_1[Class13.int_4]));
		this.gclass1367_4.SetText(this.bool_6 ? string.Empty : ("Plays: " + Class13.string_3[Class13.int_6]));
		this.gclass1367_4.bool_1 = !this.bool_6;
		this.gclass1367_5.SetText(this.bool_6 ? string.Empty : "Import Bancho data");
		this.gclass1367_5.bool_1 = !this.bool_6;
		if (this.bool_6)
		{
			this.gclass1367_1.SetText(string.Empty);
			this.gclass1367_1.bool_1 = false;
			this.method_17();
			return;
		}
		double num2 = Class62.smethod_12(GClass1486.gclass1494_23.GetValue(), Class62.Mode);
		string text2 = (num2 >= 1.0) ? ("   " + Class13.smethod_4(num2) + " played") : string.Empty;
		this.gclass1367_0.SetText(this.bool_5 ? "Bin: plays that do not count toward your pp" : ((@class.int_0 == 0) ? "No plays count toward this profile yet. Which plays count is set in Profile settings (top right)." : (str + string.Format(GClass1187.numberFormatInfo_0, "{0:#,0}pp   {1:0.00}%   {2:#,0} plays on {3:#,0} beatmaps{4}{5}", new object[]
		{
			@class.double_0,
			@class.double_1 * 100.0,
			@class.int_0,
			@class.int_1,
			text2,
			text
		}))));
		this.gclass1367_1.SetText(this.bool_5 ? "back to top plays" : ((count > 0) ? ("bin (" + count.ToString() + ")") : string.Empty));
		this.gclass1367_1.bool_1 = (this.bool_5 || count > 0);
		List<KeyValuePair<GClass1051, GStruct84>> list = new List<KeyValuePair<GClass1051, GStruct84>>();
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		List<KeyValuePair<Class62.Class64, int>> list2 = new List<KeyValuePair<Class62.Class64, int>>();
		foreach (Class62.Class64 class3 in @class.list_0)
		{
			if (class3.bool_0 == this.bool_5)
			{
				num5++;
				list2.Add(new KeyValuePair<Class62.Class64, int>(class3, class3.bool_0 ? 0 : (++num4)));
			}
		}
		string a = Class13.string_1[Class13.int_4];
		Comparison<Class62.Class64> order2;
		if (!(a == "date"))
		{
			if (!(a == "accuracy"))
			{
				if (!(a == "combo"))
				{
					if (!(a == "score"))
					{
						if (!(a == "misses"))
						{
							order2 = null;
						}
						else
						{
							order2 = ((Class62.Class64 class64_0, Class62.Class64 class64_1) => class64_0.gclass934_0.ushort_5.CompareTo(class64_1.gclass934_0.ushort_5));
						}
					}
					else
					{
						order2 = ((Class62.Class64 class64_0, Class62.Class64 class64_1) => class64_1.gclass934_0.GetScore().CompareTo(class64_0.gclass934_0.GetScore()));
					}
				}
				else
				{
					order2 = ((Class62.Class64 class64_0, Class62.Class64 class64_1) => class64_1.gclass934_0.int_0.CompareTo(class64_0.gclass934_0.int_0));
				}
			}
			else
			{
				order2 = ((Class62.Class64 class64_0, Class62.Class64 class64_1) => class64_1.double_1.CompareTo(class64_0.double_1));
			}
		}
		else
		{
			order2 = ((Class62.Class64 class64_0, Class62.Class64 class64_1) => class64_1.gclass934_0.dateTime_0.CompareTo(class64_0.gclass934_0.dateTime_0));
		}
		Comparison<Class62.Class64> order = order2;
		if (order != null)
		{
			list2.Sort(delegate(KeyValuePair<Class62.Class64, int> keyValuePair_0, KeyValuePair<Class62.Class64, int> keyValuePair_1)
			{
				int num7 = order(keyValuePair_0.Key, keyValuePair_1.Key);
				if (num7 == 0)
				{
					return keyValuePair_1.Key.double_0.CompareTo(keyValuePair_0.Key.double_0);
				}
				return num7;
			});
		}
		this.float_12 = 42f;
		foreach (KeyValuePair<Class62.Class64, int> keyValuePair in list2)
		{
			string text3 = keyValuePair.Key.gclass934_0.method_0();
			this.float_12 = Math.Max(this.float_12, Math.Min(100f, Class13.smethod_1(string.IsNullOrEmpty(text3) ? "No mods" : text3) + 8f));
		}
		foreach (KeyValuePair<Class62.Class64, int> keyValuePair2 in list2)
		{
			Class62.Class64 key = keyValuePair2.Key;
			if (num3 < Class13.MaxRows && class2.method_0(key) && (Class13.int_6 <= 0 || Class75.smethod_0(key.gclass934_0) == (Class13.int_6 == 2)))
			{
				float num6 = (float)(num3 * 30);
				this.method_18(key, keyValuePair2.Value, num6);
				if (key.gclass1051_0 != null)
				{
					list.Add(new KeyValuePair<GClass1051, GStruct84>(key.gclass1051_0, new GStruct84(70f, num6 + 2f)));
				}
				num3++;
			}
		}
		if (!class2.IsEmpty || class2.Problem != null || Class13.int_6 > 0)
		{
			this.gclass1367_0.SetText(string.Concat(new string[]
			{
				this.gclass1367_0.GetText(),
				"   (",
				((!class2.IsEmpty || Class13.int_6 != 0) ? num3 : num5).ToString(),
				" of ",
				num5.ToString(),
				" shown",
				(class2.Problem != null) ? ("; not understood: " + class2.Problem) : string.Empty,
				")"
			}));
		}
		this.gclass560_0.method_16(new GStruct84(500f, (float)(num3 * 30)));
		this.method_21(list, this.int_7);
	}

	// Token: 0x060042B5 RID: 17077 RVA: 0x001AF6B0 File Offset: 0x001AD8B0
	private static string smethod_4(double double_0)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(double_0);
		if (timeSpan.TotalDays >= 1.0)
		{
			return ((int)timeSpan.TotalDays).ToString() + "d " + timeSpan.Hours.ToString() + "h";
		}
		if (timeSpan.TotalHours >= 1.0)
		{
			return ((int)timeSpan.TotalHours).ToString() + "h " + timeSpan.Minutes.ToString() + "m";
		}
		if (timeSpan.TotalMinutes < 1.0)
		{
			return timeSpan.Seconds.ToString() + "s";
		}
		return timeSpan.Minutes.ToString() + "m " + timeSpan.Seconds.ToString() + "s";
	}

	// Token: 0x060042B6 RID: 17078 RVA: 0x001AF7A0 File Offset: 0x001AD9A0
	private void method_17()
	{
		List<Class62.Class66> list = Class62.smethod_14(GClass1486.gclass1494_23.GetValue(), Class62.Mode);
		if (Class13.string_2[Class13.int_5] == "name")
		{
			list.Sort(delegate(Class62.Class66 class66_0, Class62.Class66 class66_1)
			{
				GClass1051 gclass1051_3 = class66_0.gclass1051_0;
				string strA;
				if (gclass1051_3 != null)
				{
					if ((strA = gclass1051_3.string_13) != null)
					{
						goto IL_25;
					}
				}
				strA = (class66_0.string_1 ?? "~");
				IL_25:
				GClass1051 gclass1051_4 = class66_1.gclass1051_0;
				string strB;
				if (gclass1051_4 != null)
				{
					if ((strB = gclass1051_4.string_13) != null)
					{
						goto IL_4A;
					}
				}
				strB = (class66_1.string_1 ?? "~");
				IL_4A:
				return string.Compare(strA, strB, StringComparison.OrdinalIgnoreCase);
			});
		}
		int num = 0;
		foreach (Class62.Class66 @class in list)
		{
			num += @class.int_0;
		}
		double num2 = Class62.smethod_12(GClass1486.gclass1494_23.GetValue(), Class62.Mode);
		this.gclass1367_0.SetText((list.Count == 0) ? "No plays yet." : string.Format(GClass1187.numberFormatInfo_0, "Most played: {0:#,0} plays on {1:#,0} beatmaps{2}", num, list.Count, (num2 >= 1.0) ? ("   " + Class13.smethod_4(num2) + " played") : string.Empty));
		List<string> list2 = new List<string>();
		List<Func<int, bool>> list3 = new List<Func<int, bool>>();
		foreach (string text in (Class13.string_7 ?? string.Empty).Split(new char[]
		{
			' '
		}, StringSplitOptions.RemoveEmptyEntries))
		{
			Match match = Class13.regex_0.Match(text);
			if (match.Success)
			{
				string op = match.Groups[1].Value;
				int number = int.Parse(match.Groups[2].Value, CultureInfo.InvariantCulture);
				list3.Add(delegate(int int_0)
				{
					if (op == "<")
					{
						return int_0 < number;
					}
					if (op == ">")
					{
						return int_0 > number;
					}
					if (op == "<=")
					{
						return int_0 <= number;
					}
					if (op == ">=")
					{
						return int_0 >= number;
					}
					if (!(op == "!="))
					{
						return int_0 == number;
					}
					return int_0 != number;
				});
			}
			else
			{
				list2.Add(text.ToLowerInvariant());
			}
		}
		List<KeyValuePair<GClass1051, GStruct84>> list4 = new List<KeyValuePair<GClass1051, GStruct84>>();
		int num3 = 0;
		int num4 = 0;
		using (List<Class62.Class66>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Class62.Class66 beatmap = enumerator.Current;
				Class13.<>c__DisplayClass68_2 CS$<>8__locals3 = new Class13.<>c__DisplayClass68_2();
				string text2;
				string text3;
				Class13.smethod_0(beatmap.gclass1051_0, beatmap.string_1, out text2, out text3);
				text2 = (text2 ?? "(a beatmap that is no longer here)");
				Class13.<>c__DisplayClass68_2 CS$<>8__locals4 = CS$<>8__locals3;
				string[] array2 = new string[5];
				array2[0] = text2;
				array2[1] = " ";
				array2[2] = text3;
				array2[3] = " ";
				int num5 = 4;
				GClass1051 gclass1051_ = beatmap.gclass1051_0;
				array2[num5] = ((gclass1051_ != null) ? gclass1051_.string_12 : null);
				CS$<>8__locals4.searchable = string.Concat(array2).ToLowerInvariant();
				if (list2.TrueForAll((string string_0) => CS$<>8__locals3.searchable.Contains(string_0)) && list3.TrueForAll((Func<int, bool> func_0) => func_0(beatmap.int_0)))
				{
					num4++;
					if (num3 < Class13.MaxRows)
					{
						float num6 = (float)(num3 * 30);
						float num7 = 120f;
						if (text2.Length > 50)
						{
							text2 = text2.Substring(0, 47) + "...";
						}
						this.method_20(new GClass1367(text2, 12f, new GStruct84(num7, num6), 0.95f, true, (beatmap.gclass1051_0 != null) ? GStruct88.White : Class13.gstruct88_1));
						GClass1051 gclass1051_2 = beatmap.gclass1051_0;
						string text4 = (gclass1051_2 != null) ? gclass1051_2.string_12 : null;
						this.method_13(text3, num7, num6 + 15f, Class13.gstruct88_5, 104f);
						this.method_20(new GClass1367(string.IsNullOrEmpty(text4) ? string.Empty : ("mapped by " + text4), 9f, new GStruct84(num7 + 110f, num6 + 15f), 0.95f, true, Class13.gstruct88_1));
						this.method_20(new GClass1367(string.Format(GClass1187.numberFormatInfo_0, "{0:#,0} plays", beatmap.int_0), 13f, new GStruct84(570f, num6 + 4f), 0.95f, true, Class13.gstruct88_3)
						{
							genum275_0 = GEnum275.TopRight
						});
						if (beatmap.gclass1051_0 != null)
						{
							list4.Add(new KeyValuePair<GClass1051, GStruct84>(beatmap.gclass1051_0, new GStruct84(70f, num6 + 2f)));
						}
						num3++;
					}
				}
			}
		}
		if (list2.Count > 0 || list3.Count > 0)
		{
			this.gclass1367_0.SetText(string.Concat(new string[]
			{
				this.gclass1367_0.GetText(),
				"   (",
				num4.ToString(),
				" of ",
				list.Count.ToString(),
				" shown)"
			}));
		}
		this.gclass560_0.method_16(new GStruct84(500f, (float)(num3 * 30)));
		this.method_21(list4, this.int_7);
	}

	// Token: 0x060042B7 RID: 17079 RVA: 0x001AFCD8 File Offset: 0x001ADED8
	private void method_18(Class62.Class64 class64_0, int int_8, float float_13)
	{
		float num = 120f;
		this.list_2.Clear();
		GStruct88 gstruct = class64_0.bool_0 ? Class13.gstruct88_2 : ((class64_0.gclass1051_0 == null) ? Class13.gstruct88_1 : GStruct88.White);
		string text;
		string string_;
		Class13.smethod_0(class64_0.gclass1051_0, class64_0.string_1, out text, out string_);
		text = (text ?? "(a beatmap that is no longer here)");
		string text2 = (class64_0.gclass1051_0 != null || class64_0.string_1 == null) ? string.Empty : "  (no longer here)";
		string text3 = class64_0.bool_0 ? string.Empty : ("#" + int_8.ToString() + "  ");
		int num2 = 45 - text3.Length - text2.Length;
		if (text.Length > num2)
		{
			text = text.Substring(0, Math.Max(8, num2 - 3)) + "...";
		}
		text += text2;
		GClass1367 gclass = new GClass1367(text3 + text, 12f, new GStruct84(num, float_13), 0.95f, true, gstruct);
		if (class64_0.gclass1051_0 != null)
		{
			gclass.bool_1 = true;
			gclass.string_0 = "Open the results of this play";
			gclass.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.75f, 1f, 0, 100, (GEnum264)0);
			gclass.method_2(delegate(object sender, EventArgs e)
			{
				this.Close(false);
				GClass1507.SetCurrentBeatmap(class64_0.gclass1051_0);
				GClass1328.gclass934_0 = class64_0.gclass934_0;
				GClass1328.smethod_1(true);
				GClass1187.SetMode(GEnum113.Rank, false);
			});
		}
		this.method_20(gclass);
		string text4;
		if (class64_0.gclass1051_0 == null && Class13.dictionary_1.TryGetValue(class64_0.string_0, out text4))
		{
			GClass1367 gclass2 = new GClass1367(text4, 10f, new GStruct84(92f, float_13 + 8f), 0.95f, true, new GStruct88(79, 179, 246));
			gclass2.genum275_0 = GEnum275.TopCentre;
			this.dictionary_2[class64_0.string_0] = gclass2;
			this.method_20(gclass2);
		}
		else if (class64_0.gclass1051_0 == null && !GClass516.FullyOffline)
		{
			GClass1369 gclass3 = new GClass1369(GEnum265.cloud_download, 16f, new GStruct84(92f, float_13 + 13f))
			{
				float_0 = 0.95f,
				gstruct88_0 = new GStruct88(79, 179, 246)
			};
			gclass3.bool_1 = true;
			gclass3.string_0 = "Download this beatmap from the beatmap mirror";
			gclass3.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.7f, 1f, 0, 100, (GEnum264)0);
			gclass3.method_2(delegate(object sender, EventArgs e)
			{
				Class13.smethod_5(class64_0.string_0, class64_0.int_0);
			});
			this.method_20(gclass3);
		}
		GStruct88 gstruct88_ = class64_0.bool_0 ? Class13.gstruct88_2 : Class13.gstruct88_1;
		this.method_13(string_, num, float_13 + 15f, class64_0.bool_0 ? Class13.gstruct88_2 : Class13.gstruct88_5, 66f);
		string text5 = class64_0.gclass934_0.method_0();
		float float_14 = num + 72f;
		float_14 = this.method_14(string.IsNullOrEmpty(text5) ? "No mods" : text5, float_14, float_13 + 15f, this.float_12, gstruct88_);
		float_14 = this.method_14(string.Format(GClass1187.numberFormatInfo_0, "{0:0.00}%", class64_0.double_1 * 100.0), float_14, float_13 + 15f, 34f, gstruct88_);
		float_14 = this.method_14(string.Format(GClass1187.numberFormatInfo_0, "{0:#,0}x", class64_0.gclass934_0.int_0), float_14, float_13 + 15f, 30f, gstruct88_);
		float_14 = this.method_14((class64_0.gclass934_0.ushort_5 > 0) ? (class64_0.gclass934_0.ushort_5.ToString("#,0", GClass1187.numberFormatInfo_0) + "x") : string.Empty, float_14, float_13 + 15f, 22f, class64_0.bool_0 ? Class13.gstruct88_2 : Class13.gstruct88_0);
		this.method_14(Class13.smethod_13(class64_0.gclass934_0.dateTime_0), float_14, float_13 + 15f, 0f, gstruct88_);
		this.method_15(class64_0, gclass);
		bool flag;
		this.method_20(new GClass1367((flag = Class75.smethod_0(class64_0.gclass934_0)) ? "Bancho" : "offline", 9f, new GStruct84(445f, float_13 + 3f), 0.95f, true, class64_0.bool_0 ? Class13.gstruct88_2 : (flag ? new GStruct88(byte.MaxValue, 102, 170) : new GStruct88(136, 221, 119)))
		{
			genum275_0 = GEnum275.TopRight,
			bool_1 = true,
			string_0 = (flag ? "Set on Bancho (osu!'s servers)" : "Set offline")
		});
		GClass1367 gclass4 = new GClass1367(string.Format(GClass1187.numberFormatInfo_0, "{0:#,0}pp", class64_0.double_0), 13f, new GStruct84(500f, float_13), 0.95f, true, class64_0.bool_0 ? Class13.gstruct88_2 : (class64_0.bool_1 ? Class13.gstruct88_4 : Class13.gstruct88_3));
		gclass4.genum275_0 = GEnum275.TopRight;
		if (class64_0.bool_1)
		{
			gclass4.bool_1 = true;
			gclass4.string_0 = "McOsu's pp, from an outdated calculation: worked out again once the beatmap is here";
		}
		this.method_20(gclass4);
		this.method_20(new GClass1367(class64_0.bool_0 ? "not counted" : string.Format(GClass1187.numberFormatInfo_0, "{2}weighted {0:0}% ({1:#,0}pp)", class64_0.double_2 * 100.0, class64_0.double_0 * class64_0.double_2, class64_0.bool_1 ? "outdated, " : string.Empty), 9f, new GStruct84(500f, float_13 + 15f), 0.95f, true, class64_0.bool_0 ? Class13.gstruct88_2 : Class13.gstruct88_1)
		{
			genum275_0 = GEnum275.TopRight
		});
		GClass1367 gclass5 = new GClass1367(class64_0.bool_0 ? "restore" : "bin", 10f, new GStruct84(570f, float_13 + 7f), 0.95f, true, class64_0.bool_0 ? new GStruct88(136, 221, 119) : new GStruct88(byte.MaxValue, 140, 140));
		gclass5.genum275_0 = GEnum275.TopRight;
		gclass5.bool_1 = true;
		gclass5.string_0 = (class64_0.bool_0 ? "Count this play toward your pp again" : "Move this play to the bin: it no longer counts toward your pp");
		gclass5.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.7f, 1f, 0, 100, (GEnum264)0);
		gclass5.method_2(delegate(object sender, EventArgs e)
		{
			Class62.smethod_35(class64_0.gclass934_0, !class64_0.bool_0);
			Class62.Refresh();
			GClass1187.gclass621_0.Schedule(new GDelegate130(this.method_16), true);
		});
		this.method_20(gclass5);
		if (class64_0.bool_0 && Class62.smethod_32(class64_0.gclass934_0))
		{
			GClass1367 gclass6 = new GClass1367("delete", 10f, new GStruct84(570f, float_13 + 19f), 0.95f, true, new GStruct88(byte.MaxValue, 140, 140));
			gclass6.genum275_0 = GEnum275.TopRight;
			gclass6.bool_1 = true;
			gclass6.string_0 = "Delete this play for good";
			gclass6.gclass1413_1 = new GClass1413(GEnum201.Fade, 0.7f, 1f, 0, 100, (GEnum264)0);
			gclass6.method_2(delegate(object sender, EventArgs e)
			{
				this.Close(false);
				string str = "Delete this play for good?\n";
				GClass1051 gclass1051_ = class64_0.gclass1051_0;
				string str2;
				if (gclass1051_ != null)
				{
					if ((str2 = gclass1051_.string_13) != null)
					{
						goto IL_40;
					}
				}
				str2 = (class64_0.string_1 ?? string.Empty);
				IL_40:
				GClass1187.smethod_10(new GClass554(str + str2, delegate(object sender, EventArgs e)
				{
					Class62.smethod_34(class64_0.gclass934_0);
					Class62.Refresh();
					GClass1187.smethod_10(new Class13(true));
				}, delegate(object sender, EventArgs e)
				{
					GClass1187.smethod_10(new Class13(true));
				}, true));
			});
			this.method_20(gclass6);
		}
	}

	// Token: 0x060042B8 RID: 17080 RVA: 0x001B04EC File Offset: 0x001AE6EC
	private static void smethod_5(string string_8, int int_8)
	{
		if (Class13.dictionary_1.ContainsKey(string_8))
		{
			return;
		}
		Class13.smethod_7(string_8, "...");
		Class13.smethod_8(string_8, "looking up by checksum (beatmap id " + int_8.ToString() + ")");
		Class13.smethod_6(GEnum184.Checksum, string_8, delegate(GClass1306 gclass1306_0)
		{
			Class13.smethod_8(string_8, (gclass1306_0 == null) ? "not found by checksum" : ("found set " + gclass1306_0.int_0.ToString() + (gclass1306_0.bool_1 ? " (a copy is here)" : string.Empty)));
			if (gclass1306_0 != null)
			{
				Class13.Download(string_8, gclass1306_0, false);
				return;
			}
			if (int_8 <= 0)
			{
				Class13.smethod_9(string_8, "The beatmap mirror does not have this beatmap (it may have been updated since, or never submitted).");
				return;
			}
			Class13.smethod_6(GEnum184.Beatmap, int_8.ToString(), delegate(GClass1306 gclass1306_0)
			{
				Class13.smethod_8(string_8, (gclass1306_0 == null) ? "not found by beatmap id" : ("found set " + gclass1306_0.int_0.ToString() + " by beatmap id" + (gclass1306_0.bool_1 ? " (a copy is here)" : string.Empty)));
				if (gclass1306_0 == null)
				{
					Class13.smethod_9(string_8, "The beatmap mirror does not have this beatmap.");
					return;
				}
				if (gclass1306_0.bool_1)
				{
					Class13.smethod_9(string_8, "This beatmap was updated since your play, and you already have the newest version. Your play keeps its pp until you set a better one on it.");
					return;
				}
				Class13.Download(string_8, gclass1306_0, true);
			});
		});
	}

	// Token: 0x060042B9 RID: 17081 RVA: 0x001B0570 File Offset: 0x001AE770
	private static void smethod_6(GEnum184 genum184_0, string string_8, Action<GClass1306> action_0)
	{
		if (!GClass1290.smethod_3(genum184_0.ToString().ToLowerInvariant()[0]))
		{
			action_0(null);
			return;
		}
		GClass1306.smethod_1(genum184_0, string_8, delegate(object sender, EventArgs e)
		{
			GClass1187.gclass621_0.Schedule(delegate()
			{
				action_0(sender as GClass1306);
			}, true);
		});
	}

	// Token: 0x060042BA RID: 17082 RVA: 0x001B05CC File Offset: 0x001AE7CC
	private static void Download(string string_8, GClass1306 gclass1306_0, bool bool_8)
	{
		gclass1306_0.action_0 = delegate(double double_0)
		{
			GClass1187.gclass621_0.Schedule(delegate()
			{
				if (Class13.dictionary_1.ContainsKey(string_8))
				{
					Class13.smethod_7(string_8, ((int)Math.Round(Math.Max(0.0, Math.Min(1.0, double_0)) * 100.0)).ToString() + "%");
				}
			}, true);
		};
		gclass1306_0.action_1 = delegate(bool bool_0)
		{
			GClass1187.gclass621_0.Schedule(delegate()
			{
				Class13.smethod_8(string_8, "download of set " + gclass1306_0.int_0.ToString() + (bool_0 ? " finished" : " failed"));
				if (!bool_0)
				{
					Class13.smethod_9(string_8, "The beatmap could not be downloaded.");
					return;
				}
				Class13.smethod_7(string_8, "...");
				GClass1187.gclass621_0.Schedule(delegate()
				{
					bool flag = GClass571.smethod_3();
					Class13.dictionary_1.Remove(string_8);
					Class13.smethod_8(string_8, (flag ? "imported" : "import put off") + "; the play's version is " + ((GClass1507.smethod_7(string_8) != null) ? "here now" : "still not here"));
					if (!flag)
					{
						GClass1233.smethod_4("The beatmap is downloaded; it is added the next time you open song select.", GStruct88.Orange, 5000, null);
					}
					else if (bool_8)
					{
						GClass1233.smethod_4("The newest version of this beatmap is here now. Your play was on an older version: it keeps its pp until you set a better one.", GStruct88.Orange, 7000, null);
					}
					Class62.Refresh();
					Class13.smethod_10();
				}, true);
			}, true);
		};
		Class13.smethod_8(string_8, "downloading set " + gclass1306_0.int_0.ToString() + (bool_8 ? " (newer version)" : string.Empty));
		if (!gclass1306_0.method_1())
		{
			Class13.smethod_9(string_8, "The beatmap could not be downloaded.");
		}
	}

	// Token: 0x060042BB RID: 17083 RVA: 0x001B067C File Offset: 0x001AE87C
	private static void smethod_7(string string_8, string string_9)
	{
		bool flag = !Class13.dictionary_1.ContainsKey(string_8);
		Class13.dictionary_1[string_8] = string_9;
		if (Class13.class13_0 == null)
		{
			return;
		}
		if (flag)
		{
			Class13.smethod_10();
			return;
		}
		GClass1367 gclass;
		if (Class13.class13_0.dictionary_2.TryGetValue(string_8, out gclass))
		{
			gclass.SetText(string_9);
		}
	}

	// Token: 0x060042BC RID: 17084 RVA: 0x0002FD41 File Offset: 0x0002DF41
	private static void smethod_8(string string_8, string string_9)
	{
		GClass1479.smethod_4("Top plays: beatmap " + string_8 + ": " + string_9, GEnum206.Runtime, (GEnum245)2);
	}

	// Token: 0x060042BD RID: 17085 RVA: 0x0002FD5B File Offset: 0x0002DF5B
	private static void smethod_9(string string_8, string string_9)
	{
		Class13.smethod_8(string_8, "stopped: " + string_9);
		Class13.dictionary_1.Remove(string_8);
		GClass1233.smethod_4(string_9, GStruct88.Orange, 7000, null);
		Class13.smethod_10();
	}

	// Token: 0x060042BE RID: 17086 RVA: 0x0002FD90 File Offset: 0x0002DF90
	private void method_19()
	{
		if (!this.bool_7)
		{
			this.method_16();
		}
	}

	// Token: 0x060042BF RID: 17087 RVA: 0x001B06D0 File Offset: 0x001AE8D0
	private static void smethod_10()
	{
		Class13 dialog = Class13.class13_0;
		if (dialog != null)
		{
			GClass1187.gclass621_0.Schedule(delegate()
			{
				if (!dialog.bool_7)
				{
					dialog.method_16();
				}
			}, true);
		}
	}

	// Token: 0x060042C0 RID: 17088 RVA: 0x0002FDA0 File Offset: 0x0002DFA0
	private void method_20(GClass1360 gclass1360_1)
	{
		this.list_3.Add(gclass1360_1);
		this.gclass560_0.gclass1405_0.method_11(gclass1360_1);
	}

	// Token: 0x060042C1 RID: 17089 RVA: 0x001B0710 File Offset: 0x001AE910
	private void method_21(List<KeyValuePair<GClass1051, GStruct84>> list_5, int int_8)
	{
		if (list_5.Count == 0)
		{
			return;
		}
		new Thread(delegate()
		{
			foreach (KeyValuePair<GClass1051, GStruct84> keyValuePair in list_5)
			{
				if (!this.bool_7)
				{
					if (int_8 == this.int_7)
					{
						byte[] image = Class13.smethod_11(keyValuePair.Key);
						if (image != null)
						{
							GStruct84 position = keyValuePair.Value;
							GClass1187.gclass621_0.Schedule(delegate()
							{
								if (!this.bool_7)
								{
									if (int_8 == this.int_7)
									{
										try
										{
											GClass1380 gclass = GClass1380.smethod_4(new MemoryStream(image), null);
											if (gclass != null)
											{
												this.list_4.Add(gclass);
												GClass1360 gclass2 = new GClass1360(gclass, position, 0.94f, true, GStruct88.White);
												gclass2.float_2 = 0.73333335f;
												gclass2.method_14(200);
												this.method_20(gclass2);
											}
										}
										catch (Exception)
										{
										}
										return;
									}
								}
							}, true);
							continue;
						}
						continue;
					}
				}
				break;
			}
		})
		{
			IsBackground = true,
			Priority = ThreadPriority.BelowNormal,
			Name = "profile thumbnails"
		}.Start();
	}

	// Token: 0x060042C2 RID: 17090 RVA: 0x001B0778 File Offset: 0x001AE978
	private static byte[] smethod_11(GClass1051 gclass1051_0)
	{
		byte[] result;
		try
		{
			string text = Class13.smethod_12(gclass1051_0);
			if (text == null)
			{
				result = null;
			}
			else
			{
				Dictionary<string, byte[]> obj = Class13.dictionary_0;
				lock (obj)
				{
					byte[] result2;
					if (Class13.dictionary_0.TryGetValue(text, out result2))
					{
						return result2;
					}
				}
				byte[] array = File.Exists(text) ? GClass1294.smethod_0(File.ReadAllBytes(text), 96, 54) : null;
				obj = Class13.dictionary_0;
				lock (obj)
				{
					Class13.dictionary_0[text] = array;
				}
				result = array;
			}
		}
		catch (Exception)
		{
			result = null;
		}
		return result;
	}

	// Token: 0x060042C3 RID: 17091 RVA: 0x001B0840 File Offset: 0x001AEA40
	private static string smethod_12(GClass1051 gclass1051_0)
	{
		if (gclass1051_0.bool_10)
		{
			return null;
		}
		string path = gclass1051_0.method_42();
		if (!string.IsNullOrEmpty(gclass1051_0.string_7))
		{
			return Path.Combine(path, gclass1051_0.string_7);
		}
		string text = gclass1051_0.method_66();
		if (!string.IsNullOrEmpty(text) && File.Exists(text))
		{
			bool flag = false;
			using (IEnumerator<string> enumerator = File.ReadLines(text).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string text2 = enumerator.Current;
					if (text2.StartsWith("[", StringComparison.Ordinal))
					{
						if (flag)
						{
							break;
						}
						flag = text2.StartsWith("[Events]", StringComparison.OrdinalIgnoreCase);
					}
					else if (flag && (text2.StartsWith("0,0,", StringComparison.Ordinal) || text2.StartsWith("Background,", StringComparison.OrdinalIgnoreCase)))
					{
						string[] array = text2.Split(new char[]
						{
							','
						});
						if (array.Length >= 3)
						{
							return Path.Combine(path, array[2].Trim().Trim(new char[]
							{
								'"'
							}));
						}
					}
				}
				goto IL_FB;
			}
			string result;
			return result;
			IL_FB:
			return null;
		}
		return null;
	}

	// Token: 0x060042C4 RID: 17092 RVA: 0x001B095C File Offset: 0x001AEB5C
	private void method_22()
	{
		foreach (GClass1380 gclass in this.list_4)
		{
			try
			{
				gclass.Dispose();
			}
			catch (Exception)
			{
			}
		}
		this.list_4.Clear();
	}

	// Token: 0x060042C5 RID: 17093 RVA: 0x001B09CC File Offset: 0x001AEBCC
	private static string smethod_13(DateTime dateTime_0)
	{
		TimeSpan timeSpan = DateTime.UtcNow - dateTime_0.ToUniversalTime();
		if (timeSpan.TotalDays >= 365.0)
		{
			return Class13.smethod_14((int)(timeSpan.TotalDays / 365.0), "year");
		}
		if (timeSpan.TotalDays >= 30.0)
		{
			return Class13.smethod_14((int)(timeSpan.TotalDays / 30.0), "month");
		}
		if (timeSpan.TotalDays >= 1.0)
		{
			return Class13.smethod_14((int)timeSpan.TotalDays, "day");
		}
		if (timeSpan.TotalHours >= 1.0)
		{
			return Class13.smethod_14((int)timeSpan.TotalHours, "hour");
		}
		if (timeSpan.TotalMinutes < 1.0)
		{
			return "just now";
		}
		return Class13.smethod_14((int)timeSpan.TotalMinutes, "minute");
	}

	// Token: 0x060042C6 RID: 17094 RVA: 0x0002FDBF File Offset: 0x0002DFBF
	private static string smethod_14(int int_8, string string_8)
	{
		return string.Concat(new string[]
		{
			int_8.ToString(),
			" ",
			string_8,
			(int_8 == 1) ? string.Empty : "s",
			" ago"
		});
	}

	// Token: 0x060042C7 RID: 17095 RVA: 0x0002FDFD File Offset: 0x0002DFFD
	public override void Update()
	{
		this.gclass560_0.Update();
		base.Update();
	}

	// Token: 0x060042C8 RID: 17096 RVA: 0x0002FE10 File Offset: 0x0002E010
	internal override void DrawDialog()
	{
		base.DrawDialog();
		this.gclass560_0.method_20();
	}

	// Token: 0x060042C9 RID: 17097 RVA: 0x0002FE23 File Offset: 0x0002E023
	protected override void Dispose(bool bool_8)
	{
		this.bool_7 = true;
		GClass1414 gclass = this.gclass1414_0;
		if (gclass != null)
		{
			gclass.Dispose();
		}
		if (Class13.class13_0 == this)
		{
			Class13.class13_0 = null;
		}
		this.gclass560_0.Dispose();
		this.method_22();
		base.Dispose(bool_8);
	}

	// Token: 0x040030BB RID: 12475
	private const int int_0 = 50;

	// Token: 0x040030BC RID: 12476
	private const int int_1 = 30;

	// Token: 0x040030BD RID: 12477
	private const float float_1 = 70f;

	// Token: 0x040030BE RID: 12478
	private const float float_2 = 500f;

	// Token: 0x040030BF RID: 12479
	private const int int_2 = 96;

	// Token: 0x040030C0 RID: 12480
	private const int int_3 = 54;

	// Token: 0x040030C1 RID: 12481
	private const float float_3 = 44f;

	// Token: 0x040030C2 RID: 12482
	private const float float_4 = 72f;

	// Token: 0x040030C3 RID: 12483
	private const float float_5 = 42f;

	// Token: 0x040030C4 RID: 12484
	private const float float_6 = 100f;

	// Token: 0x040030C5 RID: 12485
	private const float float_7 = 34f;

	// Token: 0x040030C6 RID: 12486
	private const float float_8 = 30f;

	// Token: 0x040030C7 RID: 12487
	private const float float_9 = 22f;

	// Token: 0x040030C8 RID: 12488
	private static readonly GStruct88 gstruct88_0 = new GStruct88(byte.MaxValue, 110, 110);

	// Token: 0x040030C9 RID: 12489
	private readonly List<GClass1360> list_2 = new List<GClass1360>();

	// Token: 0x040030CA RID: 12490
	private const float float_10 = 110f;

	// Token: 0x040030CB RID: 12491
	private static readonly GStruct88 gstruct88_1 = new GStruct88(170, 176, 192);

	// Token: 0x040030CC RID: 12492
	private static readonly GStruct88 gstruct88_2 = new GStruct88(120, 124, 136);

	// Token: 0x040030CD RID: 12493
	private static readonly GStruct88 gstruct88_3 = new GStruct88(byte.MaxValue, 214, 102);

	// Token: 0x040030CE RID: 12494
	private static readonly GStruct88 gstruct88_4 = new GStruct88(byte.MaxValue, 150, 70);

	// Token: 0x040030CF RID: 12495
	private static readonly GStruct88 gstruct88_5 = new GStruct88(140, 200, byte.MaxValue);

	// Token: 0x040030D0 RID: 12496
	private static readonly Dictionary<string, byte[]> dictionary_0 = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

	// Token: 0x040030D1 RID: 12497
	private readonly GClass560 gclass560_0;

	// Token: 0x040030D2 RID: 12498
	private readonly List<GClass1360> list_3 = new List<GClass1360>();

	// Token: 0x040030D3 RID: 12499
	private readonly List<GClass1380> list_4 = new List<GClass1380>();

	// Token: 0x040030D4 RID: 12500
	private GClass1367 gclass1367_0;

	// Token: 0x040030D5 RID: 12501
	private GClass1367 gclass1367_1;

	// Token: 0x040030D6 RID: 12502
	private bool bool_5;

	// Token: 0x040030D7 RID: 12503
	private bool bool_6;

	// Token: 0x040030D8 RID: 12504
	private GClass1367 gclass1367_2;

	// Token: 0x040030D9 RID: 12505
	private static readonly string[] string_1 = new string[]
	{
		"pp",
		"date",
		"accuracy",
		"combo",
		"score",
		"misses"
	};

	// Token: 0x040030DA RID: 12506
	private static readonly string[] string_2 = new string[]
	{
		"plays",
		"name"
	};

	// Token: 0x040030DB RID: 12507
	private static int int_4;

	// Token: 0x040030DC RID: 12508
	private static int int_5;

	// Token: 0x040030DD RID: 12509
	private GClass1367 gclass1367_3;

	// Token: 0x040030DE RID: 12510
	private static readonly string[] string_3 = new string[]
	{
		"all",
		"offline",
		"Bancho"
	};

	// Token: 0x040030DF RID: 12511
	private static int int_6;

	// Token: 0x040030E0 RID: 12512
	private GClass1367 gclass1367_4;

	// Token: 0x040030E1 RID: 12513
	private GClass1367 gclass1367_5;

	// Token: 0x040030E2 RID: 12514
	private int int_7;

	// Token: 0x040030E3 RID: 12515
	private bool bool_7;

	// Token: 0x040030E4 RID: 12516
	private static readonly Dictionary<string, string> dictionary_1 = new Dictionary<string, string>(StringComparer.Ordinal);

	// Token: 0x040030E5 RID: 12517
	private static Class13 class13_0;

	// Token: 0x040030E6 RID: 12518
	private readonly Dictionary<string, GClass1367> dictionary_2 = new Dictionary<string, GClass1367>(StringComparer.Ordinal);

	// Token: 0x040030E7 RID: 12519
	private const string string_4 = "Filter, e.g. name  pp>300  acc>=98  mods=hddt  +hr  -ez  grade>=s  combo>500  miss=0  age<30";

	// Token: 0x040030E8 RID: 12520
	private static string string_5 = string.Empty;

	// Token: 0x040030E9 RID: 12521
	private const string string_6 = "Filter, e.g. name  plays>=20";

	// Token: 0x040030EA RID: 12522
	private static string string_7 = string.Empty;

	// Token: 0x040030EB RID: 12523
	private static readonly Regex regex_0 = new Regex("^plays?([<>]=?|==?|!=)(\\d+)$", RegexOptions.IgnoreCase);

	// Token: 0x040030EC RID: 12524
	private GClass1414 gclass1414_0;

	// Token: 0x040030ED RID: 12525
	private const float float_11 = 3.9f;

	// Token: 0x040030EE RID: 12526
	private float float_12 = 42f;
}
