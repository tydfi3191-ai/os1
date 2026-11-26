using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x020009D1 RID: 2513
internal static class Class129
{
	// Token: 0x0600466A RID: 18026 RVA: 0x001C7098 File Offset: 0x001C5298
	internal static Class129.Class130 Start(GClass499 gclass499_0, int int_4, int int_5, int int_6, Action<Class129.Class130, GClass499> action_0, Action<Class129.Class130, string> action_1 = null, bool bool_0 = false)
	{
		Class129.Class130 @class = new Class129.Class130();
		int num = ++Class129.int_3;
		@class.string_0 = num.ToString(CultureInfo.InvariantCulture);
		@class.gclass499_0 = gclass499_0;
		@class.int_1 = int_4;
		@class.int_2 = Math.Max(1, int_5);
		@class.action_0 = action_0;
		@class.action_1 = action_1;
		@class.dateTime_0 = DateTime.UtcNow + Class129.timeSpan_0;
		Class129.Class130 class2 = @class;
		class2.int_0 = Math.Min(class2.LastIndex, Math.Max(0, int_6 / class2.int_2 * class2.int_2));
		Class129.dictionary_0[class2.string_0] = class2;
		if (!bool_0)
		{
			GClass499 gclass = new GClass499();
			gclass["type"] = 5;
			Class124.smethod_10(gclass499_0, gclass);
		}
		action_0(class2, gclass499_0);
		return class2;
	}

	// Token: 0x0600466B RID: 18027 RVA: 0x001C716C File Offset: 0x001C536C
	internal static void Edit(Class129.Class130 class130_0, GClass499 gclass499_0, GClass499 gclass499_1, string string_0 = null, byte[] byte_0 = null)
	{
		GClass497 gclass = gclass499_1["components"] as GClass497;
		class130_0.bool_0 = (gclass != null && gclass.Count > 0);
		if (!class130_0.bool_0)
		{
			Class129.dictionary_0.Remove(class130_0.string_0);
		}
		Class124.smethod_12(gclass499_0, gclass499_1, string_0, byte_0);
	}

	// Token: 0x0600466C RID: 18028 RVA: 0x001C71C4 File Offset: 0x001C53C4
	internal static GClass497 Buttons(Class129.Class130 class130_0)
	{
		GClass497 gclass = new GClass497();
		if (class130_0.int_1 <= class130_0.int_2)
		{
			return gclass;
		}
		bool bool_ = class130_0.int_0 == 0;
		bool bool_2 = class130_0.int_0 >= class130_0.LastIndex;
		GClass497 gclass2 = gclass;
		GClass499 gclass3 = new GClass499();
		gclass3["type"] = 1;
		gclass3["components"] = new GClass497(new object[]
		{
			Class129.smethod_0(class130_0, "start", "start", bool_),
			Class129.smethod_0(class130_0, "back", "single_step_back", bool_),
			Class129.smethod_0(class130_0, "custom", "my_position", false),
			Class129.smethod_0(class130_0, "step", "single_step", bool_2),
			Class129.smethod_0(class130_0, "end", "end", bool_2)
		});
		gclass2.Add(gclass3);
		return gclass;
	}

	// Token: 0x0600466D RID: 18029 RVA: 0x001C729C File Offset: 0x001C549C
	internal static GClass499 Menu(Class129.Class130 class130_0, [TupleElementNames(new string[]
	{
		"Value",
		"Label",
		"Description"
	})] IEnumerable<ValueTuple<string, string, string>> ienumerable_0, string string_0)
	{
		GClass499 gclass = new GClass499();
		gclass["type"] = 1;
		string key = "components";
		GClass499 gclass2 = new GClass499();
		gclass2["type"] = 3;
		gclass2["custom_id"] = "pg:" + class130_0.string_0 + ":menu";
		gclass2["options"] = new GClass497(ienumerable_0.Select(delegate([TupleElementNames(new string[]
		{
			"Value",
			"Label",
			"Description"
		})] ValueTuple<string, string, string> valueTuple_0)
		{
			GClass499 gclass3 = new GClass499();
			gclass3["label"] = valueTuple_0.Item2;
			gclass3["value"] = valueTuple_0.Item1;
			gclass3["description"] = valueTuple_0.Item3;
			gclass3["default"] = (valueTuple_0.Item1 == string_0);
			return gclass3;
		}));
		gclass[key] = new GClass497(gclass2);
		return gclass;
	}

	// Token: 0x0600466E RID: 18030 RVA: 0x001C733C File Offset: 0x001C553C
	private static GClass499 smethod_0(Class129.Class130 class130_0, string string_0, string string_1, bool bool_0)
	{
		GClass499 gclass = new GClass499();
		gclass["type"] = 2;
		gclass["style"] = 2;
		gclass["custom_id"] = "pg:" + class130_0.string_0 + ":" + string_0;
		gclass["disabled"] = bool_0;
		GClass499 gclass2 = gclass;
		string text = Class126.smethod_9(string_1);
		if (text != null)
		{
			GClass499 gclass3 = gclass2;
			string key = "emoji";
			GClass499 gclass4 = new GClass499();
			gclass4["id"] = text;
			gclass4["name"] = string_1;
			gclass3[key] = gclass4;
		}
		else
		{
			gclass2["label"] = string_0;
		}
		return gclass2;
	}

	// Token: 0x0600466F RID: 18031 RVA: 0x001C73F8 File Offset: 0x001C55F8
	internal static void smethod_1()
	{
		if (Class129.dictionary_0.Count == 0)
		{
			return;
		}
		DateTime now = DateTime.UtcNow;
		IEnumerable<Class129.Class130> values = Class129.dictionary_0.Values;
		Func<Class129.Class130, bool> <>9__0;
		Func<Class129.Class130, bool> predicate;
		if ((predicate = <>9__0) == null)
		{
			predicate = (<>9__0 = ((Class129.Class130 class130_0) => now >= class130_0.dateTime_0));
		}
		foreach (Class129.Class130 @class in values.Where(predicate).ToList<Class129.Class130>())
		{
			Class129.dictionary_0.Remove(@class.string_0);
			if (@class.bool_0)
			{
				GClass499 gclass499_ = @class.gclass499_0;
				GClass499 gclass = new GClass499();
				gclass["components"] = new GClass497();
				Class124.smethod_11(gclass499_, gclass);
			}
		}
	}

	// Token: 0x06004670 RID: 18032 RVA: 0x000320DA File Offset: 0x000302DA
	internal static void smethod_2(GClass499 gclass499_0)
	{
		GClass499 gclass = new GClass499();
		gclass["type"] = 5;
		Class124.smethod_10(gclass499_0, gclass);
	}

	// Token: 0x06004671 RID: 18033 RVA: 0x001C74CC File Offset: 0x001C56CC
	internal static void smethod_3(GClass499 gclass499_0, string string_0)
	{
		string[] array = string_0.Split(new char[]
		{
			':'
		});
		Class129.Class130 @class;
		if (array.Length != 3 || !Class129.dictionary_0.TryGetValue(array[1], out @class))
		{
			GClass499 gclass = new GClass499();
			gclass["type"] = 6;
			Class124.smethod_10(gclass499_0, gclass);
			return;
		}
		string text = array[2];
		if (text != null)
		{
			switch (text.Length)
			{
			case 3:
				if (!(text == "end"))
				{
					return;
				}
				@class.int_0 = @class.LastIndex;
				break;
			case 4:
			{
				char c = text[0];
				if (c <= 'm')
				{
					if (c != 'b')
					{
						if (c != 'm')
						{
							return;
						}
						if (!(text == "menu"))
						{
							return;
						}
						string text2 = (string)gclass499_0.SelectToken("data.values[0]");
						if (@class.action_1 == null || text2 == null)
						{
							GClass499 gclass2 = new GClass499();
							gclass2["type"] = 6;
							Class124.smethod_10(gclass499_0, gclass2);
							return;
						}
						@class.action_1(@class, text2);
					}
					else
					{
						if (!(text == "back"))
						{
							return;
						}
						@class.int_0 = Math.Max(0, @class.int_0 - @class.int_2);
					}
				}
				else if (c != 'p')
				{
					if (c != 's')
					{
						return;
					}
					if (!(text == "step"))
					{
						return;
					}
					@class.int_0 = Math.Min(@class.LastIndex, @class.int_0 + @class.int_2);
				}
				else
				{
					if (!(text == "page"))
					{
						return;
					}
					string text3 = (string)gclass499_0.SelectToken("data.components[0].components[0].value");
					int num;
					if (!int.TryParse((text3 != null) ? text3.Trim() : null, NumberStyles.None, CultureInfo.InvariantCulture, out num) || num < 1 || num > @class.LastPage)
					{
						GClass499 gclass3 = new GClass499();
						gclass3["type"] = 6;
						Class124.smethod_10(gclass499_0, gclass3);
						return;
					}
					@class.int_0 = (num - 1) * @class.int_2;
				}
				break;
			}
			case 5:
				if (!(text == "start"))
				{
					return;
				}
				@class.int_0 = 0;
				break;
			case 6:
				if (!(text == "custom"))
				{
					return;
				}
				Class124.smethod_10(gclass499_0, Class129.smethod_4(@class));
				return;
			default:
				return;
			}
			@class.dateTime_0 = DateTime.UtcNow + Class129.timeSpan_0;
			GClass499 gclass4 = new GClass499();
			gclass4["type"] = 6;
			Class124.smethod_10(gclass499_0, gclass4);
			@class.action_0(@class, gclass499_0);
			return;
		}
	}

	// Token: 0x06004672 RID: 18034 RVA: 0x001C7744 File Offset: 0x001C5944
	private static GClass499 smethod_4(Class129.Class130 class130_0)
	{
		GClass499 gclass = new GClass499();
		gclass["type"] = 9;
		string key = "data";
		GClass499 gclass2 = new GClass499();
		gclass2["custom_id"] = "pg:" + class130_0.string_0 + ":page";
		gclass2["title"] = "Jump to a page";
		string key2 = "components";
		GClass499 gclass3 = new GClass499();
		gclass3["type"] = 1;
		string key3 = "components";
		GClass499 gclass4 = new GClass499();
		gclass4["type"] = 4;
		gclass4["custom_id"] = "page_input";
		gclass4["label"] = "Page number";
		gclass4["style"] = 1;
		gclass4["min_length"] = 1;
		gclass4["max_length"] = 5;
		gclass4["placeholder"] = "Number between 1 and " + class130_0.LastPage.ToString();
		gclass4["required"] = true;
		gclass3[key3] = new GClass497(gclass4);
		gclass2[key2] = new GClass497(gclass3);
		gclass[key] = gclass2;
		return gclass;
	}

	// Token: 0x04003369 RID: 13161
	private const int int_0 = 5;

	// Token: 0x0400336A RID: 13162
	private const int int_1 = 6;

	// Token: 0x0400336B RID: 13163
	private const int int_2 = 9;

	// Token: 0x0400336C RID: 13164
	private static readonly TimeSpan timeSpan_0 = TimeSpan.FromSeconds(60.0);

	// Token: 0x0400336D RID: 13165
	private static readonly Dictionary<string, Class129.Class130> dictionary_0 = new Dictionary<string, Class129.Class130>(StringComparer.Ordinal);

	// Token: 0x0400336E RID: 13166
	private static int int_3;

	// Token: 0x020009D2 RID: 2514
	internal sealed class Class130
	{
		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06004674 RID: 18036 RVA: 0x0003211C File Offset: 0x0003031C
		public int Page
		{
			get
			{
				return this.int_0 / this.int_2 + 1;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06004675 RID: 18037 RVA: 0x0003212D File Offset: 0x0003032D
		public int LastPage
		{
			get
			{
				return Math.Max(1, (this.int_1 + this.int_2 - 1) / this.int_2);
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06004676 RID: 18038 RVA: 0x0003214B File Offset: 0x0003034B
		public int LastIndex
		{
			get
			{
				return (this.LastPage - 1) * this.int_2;
			}
		}

		// Token: 0x0400336F RID: 13167
		public string string_0;

		// Token: 0x04003370 RID: 13168
		public GClass499 gclass499_0;

		// Token: 0x04003371 RID: 13169
		public int int_0;

		// Token: 0x04003372 RID: 13170
		public int int_1;

		// Token: 0x04003373 RID: 13171
		public int int_2 = 1;

		// Token: 0x04003374 RID: 13172
		public Action<Class129.Class130, GClass499> action_0;

		// Token: 0x04003375 RID: 13173
		public Action<Class129.Class130, string> action_1;

		// Token: 0x04003376 RID: 13174
		public DateTime dateTime_0;

		// Token: 0x04003377 RID: 13175
		public bool bool_0;
	}
}
