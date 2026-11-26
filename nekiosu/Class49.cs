using System;
using System.Collections.Generic;
using System.Globalization;

// Token: 0x02000541 RID: 1345
[Attribute2]
internal sealed class Class49
{
	// Token: 0x06002946 RID: 10566 RVA: 0x000F5788 File Offset: 0x000F3988
	internal float method_0(GClass1405 gclass1405_1)
	{
		Enum6 @enum = this.enum6_0;
		if (@enum != Enum6.Show)
		{
			if (@enum != Enum6.Hide)
			{
				return gclass1405_1.float_0;
			}
			if (!gclass1405_1.bool_9)
			{
				return gclass1405_1.float_0 * Class49.float_3;
			}
			return gclass1405_1.float_0;
		}
		else
		{
			if (!gclass1405_1.bool_9)
			{
				return gclass1405_1.float_0;
			}
			return Class49.float_4;
		}
	}

	// Token: 0x17000265 RID: 613
	// (get) Token: 0x06002947 RID: 10567 RVA: 0x000F57DC File Offset: 0x000F39DC
	internal static bool AnyShownWithoutInterface
	{
		get
		{
			using (List<Class49>.Enumerator enumerator = Class45.list_0.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.enum6_0 == Enum6.Show)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	// Token: 0x06002948 RID: 10568 RVA: 0x000F5838 File Offset: 0x000F3A38
	internal Class49(string string_3, string string_4, Enum4 enum4_2, GStruct84 gstruct84_2, bool bool_11 = true, string string_5 = null)
	{
		this.string_0 = string_3;
		this.string_1 = (string_5 ?? Class49.smethod_0(string_3));
		this.string_2 = string_4;
		this.enum4_0 = enum4_2;
		this.gstruct84_0 = gstruct84_2;
		this.bool_7 = bool_11;
		this.method_1();
		Class47.Apply(this);
	}

	// Token: 0x06002949 RID: 10569 RVA: 0x000F58EC File Offset: 0x000F3AEC
	internal static string smethod_0(string string_3)
	{
		int num = string_3.IndexOf('#');
		if (num <= 0)
		{
			return string_3;
		}
		return string_3.Substring(0, num);
	}

	// Token: 0x17000266 RID: 614
	// (get) Token: 0x0600294A RID: 10570 RVA: 0x0001FBDA File Offset: 0x0001DDDA
	internal bool IsExtraInstance
	{
		get
		{
			return !string.Equals(this.string_0, this.string_1, StringComparison.OrdinalIgnoreCase);
		}
	}

	// Token: 0x0600294B RID: 10571 RVA: 0x000F5910 File Offset: 0x000F3B10
	internal static Class49 smethod_1(string string_3, string string_4, GClass1360 gclass1360_0)
	{
		Enum4 enum4_ = (Enum4)(Class49.smethod_7(gclass1360_0.genum196_0) ? gclass1360_0.genum196_0 : ((GEnum196)6));
		return new Class49(string_3, string_4, enum4_, Class49.smethod_13(gclass1360_0.gstruct84_1, gclass1360_0.genum196_0), true, null);
	}

	// Token: 0x0600294C RID: 10572 RVA: 0x0001FBF1 File Offset: 0x0001DDF1
	internal static Class49 smethod_2(string string_3, string string_4, GClass1360 gclass1360_0, Enum4 enum4_2, bool bool_11 = true)
	{
		return Class49.smethod_3(string_3, string_4, enum4_2, Class49.smethod_4(gclass1360_0), bool_11, null);
	}

	// Token: 0x0600294D RID: 10573 RVA: 0x0001FC04 File Offset: 0x0001DE04
	internal static Class49 smethod_3(string string_3, string string_4, Enum4 enum4_2, GStruct84 gstruct84_2, bool bool_11 = true, string string_5 = null)
	{
		return new Class49(string_3, string_4, enum4_2, gstruct84_2 - Class49.smethod_9(enum4_2, Class49.WindowWidth, 480f), bool_11, string_5);
	}

	// Token: 0x0600294E RID: 10574 RVA: 0x0001FC28 File Offset: 0x0001DE28
	internal static GStruct84 smethod_4(GClass1360 gclass1360_0)
	{
		if (!Class49.smethod_8(gclass1360_0.genum196_0))
		{
			return gclass1360_0.gstruct84_1;
		}
		return Class49.smethod_11(gclass1360_0.gstruct84_1, gclass1360_0.genum196_0, Class49.WindowWidth, 480f);
	}

	// Token: 0x17000267 RID: 615
	// (get) Token: 0x0600294F RID: 10575 RVA: 0x000F5950 File Offset: 0x000F3B50
	internal bool IsTransformDefault
	{
		get
		{
			return this.enum4_1 == this.enum4_0 && this.gstruct84_1 == this.gstruct84_0 && this.float_0 == 1f && this.enum5_0 == Enum5.Default && this.float_1 == 0f && !this.bool_3 && !this.bool_4;
		}
	}

	// Token: 0x17000268 RID: 616
	// (get) Token: 0x06002950 RID: 10576 RVA: 0x000F59B4 File Offset: 0x000F3BB4
	internal bool IsDefault
	{
		get
		{
			return this.IsTransformDefault && this.bool_1 == this.bool_7 && this.enum6_0 == Enum6.Follow && !this.bool_2 && this.float_2 == 1f && this.gstruct88_0 == GStruct88.White && this.int_0 == 0 && this.dictionary_0.Count == 0;
		}
	}

	// Token: 0x06002951 RID: 10577 RVA: 0x000F5A20 File Offset: 0x000F3C20
	internal void method_1()
	{
		this.enum4_1 = this.enum4_0;
		this.gstruct84_1 = this.gstruct84_0;
		this.float_0 = 1f;
		this.bool_1 = this.bool_7;
		this.enum6_0 = Enum6.Follow;
		this.bool_2 = false;
		this.enum5_0 = Enum5.Default;
		this.float_1 = 0f;
		this.bool_3 = false;
		this.bool_4 = false;
		this.float_2 = 1f;
		this.gstruct88_0 = GStruct88.White;
		this.int_0 = 0;
		List<string> list = new List<string>(this.dictionary_0.Keys);
		this.dictionary_0.Clear();
		foreach (Class50 @class in this.list_0)
		{
			if (@class.action_0 != null && @class.func_3() != @class.string_3)
			{
				@class.action_0(@class.string_3);
				list.Add(@class.string_0);
			}
		}
		foreach (string obj in list)
		{
			Action<string> action = this.action_0;
			if (action != null)
			{
				action(obj);
			}
		}
	}

	// Token: 0x06002952 RID: 10578 RVA: 0x000F5B8C File Offset: 0x000F3D8C
	internal Class50 method_2(Class50 class50_0)
	{
		this.list_0.RemoveAll((Class50 class50_0) => string.Equals(class50_0.string_0, class50_.string_0, StringComparison.OrdinalIgnoreCase));
		this.list_0.Add(class50_);
		return class50_;
	}

	// Token: 0x06002953 RID: 10579 RVA: 0x000F5BD8 File Offset: 0x000F3DD8
	internal Class50 method_3(string string_3)
	{
		return this.list_0.Find((Class50 class50_0) => string.Equals(class50_0.string_0, string_3, StringComparison.OrdinalIgnoreCase));
	}

	// Token: 0x06002954 RID: 10580 RVA: 0x000F5C0C File Offset: 0x000F3E0C
	internal string method_4(string string_3)
	{
		Class50 @class = this.method_3(string_3);
		if (@class != null && @class.func_3 != null)
		{
			return @class.func_3();
		}
		string text;
		if (!this.dictionary_0.TryGetValue(string_3, out text))
		{
			string result;
			if (@class != null)
			{
				if ((result = @class.string_3) != null)
				{
					return result;
				}
			}
			result = string.Empty;
			return result;
		}
		if (@class == null)
		{
			return text;
		}
		return @class.method_3(text);
	}

	// Token: 0x06002955 RID: 10581 RVA: 0x0001FC59 File Offset: 0x0001DE59
	internal bool method_5(string string_3)
	{
		return this.method_4(string_3) == "1";
	}

	// Token: 0x06002956 RID: 10582 RVA: 0x000F5C6C File Offset: 0x000F3E6C
	internal float method_6(string string_3)
	{
		float result;
		if (!float.TryParse(this.method_4(string_3), NumberStyles.Float, CultureInfo.InvariantCulture, out result))
		{
			return 0f;
		}
		return result;
	}

	// Token: 0x06002957 RID: 10583 RVA: 0x0001FC6C File Offset: 0x0001DE6C
	internal int method_7(string string_3)
	{
		return (int)Math.Round((double)this.method_6(string_3));
	}

	// Token: 0x06002958 RID: 10584 RVA: 0x000F5C9C File Offset: 0x000F3E9C
	internal GStruct88 method_8(string string_3)
	{
		GStruct88 result;
		if (!Class50.smethod_5(this.method_4(string_3), out result))
		{
			return GStruct88.White;
		}
		return result;
	}

	// Token: 0x06002959 RID: 10585 RVA: 0x000F5CC0 File Offset: 0x000F3EC0
	internal void method_9(string string_3, string string_4)
	{
		Class50 @class = this.method_3(string_3);
		string text = (@class != null) ? @class.method_3(string_4) : string_4;
		if (this.method_4(string_3) == text)
		{
			return;
		}
		if (@class != null && @class.action_0 != null)
		{
			@class.action_0(text);
		}
		else if (@class != null && text == @class.string_3)
		{
			this.dictionary_0.Remove(string_3);
		}
		else
		{
			this.dictionary_0[string_3] = text;
		}
		Action<string> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(string_3);
	}

	// Token: 0x0600295A RID: 10586 RVA: 0x000F5D4C File Offset: 0x000F3F4C
	internal Dictionary<string, string> method_10()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(this.dictionary_0, StringComparer.OrdinalIgnoreCase);
		foreach (Class50 @class in this.list_0)
		{
			if (@class.func_3 != null)
			{
				dictionary[@class.string_0] = @class.func_3();
			}
		}
		return dictionary;
	}

	// Token: 0x0600295B RID: 10587 RVA: 0x000F5DCC File Offset: 0x000F3FCC
	internal void method_11(Dictionary<string, string> dictionary_1)
	{
		List<string> list = new List<string>(this.dictionary_0.Keys);
		foreach (Class50 @class in this.list_0)
		{
			if (!list.Contains(@class.string_0))
			{
				list.Add(@class.string_0);
			}
		}
		foreach (string item in dictionary_1.Keys)
		{
			if (!list.Contains(item))
			{
				list.Add(item);
			}
		}
		foreach (string text in list)
		{
			Class50 class2 = this.method_3(text);
			string text3;
			string text2 = dictionary_1.TryGetValue(text, out text3) ? text3 : ((class2 != null) ? class2.string_3 : null);
			if (text2 == null)
			{
				this.dictionary_0.Remove(text);
			}
			else
			{
				this.method_9(text, text2);
			}
		}
	}

	// Token: 0x17000269 RID: 617
	// (get) Token: 0x0600295C RID: 10588 RVA: 0x0001FC7C File Offset: 0x0001DE7C
	internal static Class49 Current
	{
		get
		{
			return Class49.class49_0;
		}
	}

	// Token: 0x0600295D RID: 10589 RVA: 0x0001FC83 File Offset: 0x0001DE83
	internal static Class49 smethod_5()
	{
		return new Class49(string.Empty, string.Empty, Enum4.TopLeft, GStruct84.Zero, true, null)
		{
			bool_8 = true
		};
	}

	// Token: 0x0600295E RID: 10590 RVA: 0x0001FCA3 File Offset: 0x0001DEA3
	internal void method_12(GClass1357 gclass1357_0)
	{
		if (!this.bool_8 && !this.bool_9)
		{
			if (gclass1357_0 != null)
			{
				gclass1357_0.class49_0 = this;
			}
			return;
		}
		this.method_14(gclass1357_0);
	}

	// Token: 0x0600295F RID: 10591 RVA: 0x0001FCC7 File Offset: 0x0001DEC7
	internal static Class49.Struct2 smethod_6(Class49 class49_1)
	{
		Class49 class49_2 = Class49.class49_0;
		if (class49_1 != null)
		{
			Class49.class49_0 = class49_1;
		}
		return new Class49.Struct2(class49_2);
	}

	// Token: 0x06002960 RID: 10592 RVA: 0x0001FCDC File Offset: 0x0001DEDC
	internal Class49.Struct2 method_13()
	{
		Class49 class49_ = Class49.class49_0;
		Class49.class49_0 = this;
		return new Class49.Struct2(class49_);
	}

	// Token: 0x06002961 RID: 10593 RVA: 0x0001FCEE File Offset: 0x0001DEEE
	internal void method_14(GClass1357 gclass1357_0)
	{
		if (gclass1357_0 == null)
		{
			return;
		}
		gclass1357_0.class49_0 = this;
		if (!this.list_1.Contains(gclass1357_0))
		{
			this.list_1.Add(gclass1357_0);
		}
	}

	// Token: 0x06002962 RID: 10594 RVA: 0x0001FD15 File Offset: 0x0001DF15
	internal void method_15(GClass1357 gclass1357_0)
	{
		if (gclass1357_0 == null)
		{
			return;
		}
		if (gclass1357_0.class49_0 == this)
		{
			gclass1357_0.class49_0 = null;
		}
		this.list_1.Remove(gclass1357_0);
	}

	// Token: 0x06002963 RID: 10595 RVA: 0x0001FD38 File Offset: 0x0001DF38
	internal static bool smethod_7(GEnum196 genum196_0)
	{
		return genum196_0 >= (GEnum196)6 && genum196_0 <= (GEnum196)14;
	}

	// Token: 0x06002964 RID: 10596 RVA: 0x0001FD48 File Offset: 0x0001DF48
	internal static bool smethod_8(GEnum196 genum196_0)
	{
		return Class49.smethod_7(genum196_0) || (genum196_0 >= (GEnum196)16 && genum196_0 <= (GEnum196)19);
	}

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x06002965 RID: 10597 RVA: 0x0001FD63 File Offset: 0x0001DF63
	private static float PixelScale
	{
		get
		{
			return GClass1187.gclass1433_0.method_2();
		}
	}

	// Token: 0x1700026B RID: 619
	// (get) Token: 0x06002966 RID: 10598 RVA: 0x0001FD6F File Offset: 0x0001DF6F
	internal static float WindowWidth
	{
		get
		{
			return (float)GClass1187.gclass1433_0.int_0 / GClass1187.gclass1433_0.method_2();
		}
	}

	// Token: 0x06002967 RID: 10599 RVA: 0x000F5F14 File Offset: 0x000F4114
	internal static GStruct84 smethod_9(Enum4 enum4_2, float float_5, float float_6)
	{
		int num = enum4_2 - Enum4.TopLeft;
		return new GStruct84((float)(num % 3) * float_5 / 2f, (float)(num / 3) * float_6 / 2f);
	}

	// Token: 0x06002968 RID: 10600 RVA: 0x000F5F44 File Offset: 0x000F4144
	internal static GStruct84 smethod_10(int int_1, GStruct182 gstruct182_1)
	{
		int num = int_1 - 6;
		return new GStruct84(gstruct182_1.X + (float)(num % 3) * gstruct182_1.Width / 2f, gstruct182_1.Y + (float)(num / 3) * gstruct182_1.Height / 2f);
	}

	// Token: 0x06002969 RID: 10601 RVA: 0x000F5F8C File Offset: 0x000F418C
	internal static GStruct84 smethod_11(GStruct84 gstruct84_2, GEnum196 genum196_0, float float_5, float float_6)
	{
		if (genum196_0 < (GEnum196)16)
		{
			int num = genum196_0 - (GEnum196)6;
			int num2 = num % 3;
			int num3 = num / 3;
			float num4 = (num2 == 0) ? gstruct84_2.X : ((num2 == 1) ? (float_5 / 2f + gstruct84_2.X) : (float_5 - gstruct84_2.X));
			float num5 = (num3 == 0) ? gstruct84_2.Y : ((num3 == 1) ? (float_6 / 2f + gstruct84_2.Y) : (float_6 - gstruct84_2.Y));
			return new GStruct84(num4, num5);
		}
		GStruct84 gstruct = gstruct84_2 / Class49.PixelScale;
		switch (genum196_0)
		{
		case (GEnum196)17:
			return new GStruct84(float_5 - gstruct.X, gstruct.Y);
		case (GEnum196)18:
			return new GStruct84(float_5 - gstruct.X, float_6 - gstruct.Y);
		case (GEnum196)19:
			return new GStruct84(float_5 / 2f + gstruct.X, float_6 - gstruct.Y);
		default:
			return gstruct;
		}
	}

	// Token: 0x0600296A RID: 10602 RVA: 0x000F606C File Offset: 0x000F426C
	internal static GStruct84 smethod_12(GStruct84 gstruct84_2, GEnum196 genum196_0, float float_5, float float_6)
	{
		if (genum196_0 >= (GEnum196)16)
		{
			GStruct84 gstruct;
			switch (genum196_0)
			{
			case (GEnum196)17:
				gstruct = new GStruct84(float_5 - gstruct84_2.X, gstruct84_2.Y);
				break;
			case (GEnum196)18:
				gstruct = new GStruct84(float_5 - gstruct84_2.X, float_6 - gstruct84_2.Y);
				break;
			case (GEnum196)19:
				gstruct = new GStruct84(gstruct84_2.X - float_5 / 2f, float_6 - gstruct84_2.Y);
				break;
			default:
				gstruct = gstruct84_2;
				break;
			}
			return gstruct * Class49.PixelScale;
		}
		int num = genum196_0 - (GEnum196)6;
		int num2 = num % 3;
		int num3 = num / 3;
		float num4 = (num2 == 0) ? gstruct84_2.X : ((num2 == 1) ? (gstruct84_2.X - float_5 / 2f) : (float_5 - gstruct84_2.X));
		float num5 = (num3 == 0) ? gstruct84_2.Y : ((num3 == 1) ? (gstruct84_2.Y - float_6 / 2f) : (float_6 - gstruct84_2.Y));
		return new GStruct84(num4, num5);
	}

	// Token: 0x0600296B RID: 10603 RVA: 0x000F6154 File Offset: 0x000F4354
	private static GStruct84 smethod_13(GStruct84 gstruct84_2, GEnum196 genum196_0)
	{
		if (!Class49.smethod_8(genum196_0))
		{
			return gstruct84_2;
		}
		float windowWidth = Class49.WindowWidth;
		Enum4 enum4_ = (Enum4)(Class49.smethod_7(genum196_0) ? genum196_0 : ((GEnum196)6));
		return Class49.smethod_11(gstruct84_2, genum196_0, windowWidth, 480f) - Class49.smethod_9(enum4_, windowWidth, 480f);
	}

	// Token: 0x1700026C RID: 620
	// (get) Token: 0x0600296C RID: 10604 RVA: 0x0001FD87 File Offset: 0x0001DF87
	internal GStruct182 NaturalBounds
	{
		get
		{
			this.method_16();
			return this.gstruct182_0;
		}
	}

	// Token: 0x0600296D RID: 10605 RVA: 0x000F619C File Offset: 0x000F439C
	private void method_16()
	{
		if (this.long_0 == GClass1187.long_1)
		{
			return;
		}
		this.long_0 = GClass1187.long_1;
		bool flag = false;
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		List<GClass1357> list = (this.gclass1405_0 != null) ? this.gclass1405_0.list_2 : this.list_1;
		for (int i = 0; i < list.Count; i++)
		{
			GClass1360 gclass = list[i] as GClass1360;
			GStruct182 gstruct;
			if (gclass != null && (this.gclass1405_0 == null || gclass.bool_0) && Class49.smethod_14(gclass, out gstruct))
			{
				num = (flag ? Math.Min(num, gstruct.X) : gstruct.X);
				num2 = (flag ? Math.Min(num2, gstruct.Y) : gstruct.Y);
				num3 = (flag ? Math.Max(num3, gstruct.X + gstruct.Width) : (gstruct.X + gstruct.Width));
				num4 = (flag ? Math.Max(num4, gstruct.Y + gstruct.Height) : (gstruct.Y + gstruct.Height));
				flag = true;
			}
		}
		if (!flag && this.func_0 != null)
		{
			GStruct182? gstruct2 = this.func_0();
			if (gstruct2 != null)
			{
				this.gstruct182_0 = gstruct2.Value;
				this.bool_10 = true;
				return;
			}
		}
		if (flag)
		{
			this.gstruct182_0 = new GStruct182(num, num2, Math.Max(num3 - num, 0.01f), Math.Max(num4 - num2, 0.01f));
			this.bool_10 = true;
			return;
		}
		if (!this.bool_10)
		{
			GStruct84 gstruct3 = this.method_18(Class49.WindowWidth, 480f);
			this.gstruct182_0 = new GStruct182(gstruct3.X - 8f, gstruct3.Y - 8f, 16f, 16f);
		}
	}

	// Token: 0x0600296E RID: 10606 RVA: 0x0001FD95 File Offset: 0x0001DF95
	internal void method_17()
	{
		this.long_0 = -1L;
	}

	// Token: 0x0600296F RID: 10607 RVA: 0x000F6390 File Offset: 0x000F4590
	internal static bool smethod_14(GClass1360 gclass1360_0, out GStruct182 gstruct182_1)
	{
		gstruct182_1 = default(GStruct182);
		if (!Class49.smethod_8(gclass1360_0.genum196_0))
		{
			return false;
		}
		GClass1367 gclass = gclass1360_0 as GClass1367;
		if (gclass != null)
		{
			if (string.IsNullOrEmpty(gclass.GetText()) && gclass.method_56().A == 0)
			{
				return false;
			}
			if (gclass.bool_21)
			{
				gclass.GetTextSize();
			}
		}
		if (gclass1360_0.int_3 <= 0 || gclass1360_0.int_2 <= 0)
		{
			return false;
		}
		float num = Math.Max(gclass1360_0.float_2, 0f);
		int genum196_ = (int)gclass1360_0.genum196_0;
		if (genum196_ != 17 && genum196_ != 19 && gclass1360_0.bool_15)
		{
			num *= GClass1187.gclass1433_0.method_8();
		}
		if (gclass1360_0.float_8 > 0f)
		{
			num /= gclass1360_0.float_8;
		}
		float num2 = Math.Abs(gclass1360_0.gstruct84_2.X) * num / Class49.PixelScale;
		float num3 = Math.Abs(gclass1360_0.gstruct84_2.Y) * num / Class49.PixelScale;
		if (num2 > 0f && num3 > 0f)
		{
			GStruct84 gstruct = Class49.smethod_11(gclass1360_0.gstruct84_1, gclass1360_0.genum196_0, Class49.WindowWidth, 480f);
			gstruct182_1 = new GStruct182(gstruct.X - gclass1360_0.gstruct84_5.X * num2, gstruct.Y - gclass1360_0.gstruct84_5.Y * num3, (float)gclass1360_0.int_3 * num2, (float)gclass1360_0.int_2 * num3);
			return true;
		}
		return false;
	}

	// Token: 0x06002970 RID: 10608 RVA: 0x0001FDA6 File Offset: 0x0001DFA6
	internal GStruct84 method_18(float float_5, float float_6)
	{
		return Class49.smethod_9(this.enum4_0, float_5, float_6) + this.gstruct84_0;
	}

	// Token: 0x06002971 RID: 10609 RVA: 0x0001FDC0 File Offset: 0x0001DFC0
	internal GStruct84 method_19(float float_5, float float_6)
	{
		if (this.enum5_0 != Enum5.Default)
		{
			return Class49.smethod_10((int)this.enum5_0, this.NaturalBounds);
		}
		return this.method_18(float_5, float_6);
	}

	// Token: 0x06002972 RID: 10610 RVA: 0x0001FDE4 File Offset: 0x0001DFE4
	internal GStruct84 method_20(float float_5, float float_6)
	{
		return Class49.smethod_9(this.enum4_1, float_5, float_6) + this.gstruct84_1;
	}

	// Token: 0x06002973 RID: 10611 RVA: 0x000F64FC File Offset: 0x000F46FC
	internal GStruct84 method_21(GStruct84 gstruct84_2)
	{
		gstruct84_2.X *= (this.bool_3 ? (-this.float_0) : this.float_0);
		gstruct84_2.Y *= (this.bool_4 ? (-this.float_0) : this.float_0);
		if (this.float_1 != 0f)
		{
			double num = (double)this.float_1 * 3.141592653589793 / 180.0;
			float num2 = (float)Math.Cos(num);
			float num3 = (float)Math.Sin(num);
			gstruct84_2 = new GStruct84(gstruct84_2.X * num2 - gstruct84_2.Y * num3, gstruct84_2.X * num3 + gstruct84_2.Y * num2);
		}
		return gstruct84_2;
	}

	// Token: 0x06002974 RID: 10612 RVA: 0x0001FDFE File Offset: 0x0001DFFE
	internal GStruct84 method_22(GStruct84 gstruct84_2, float float_5, float float_6)
	{
		return this.method_20(float_5, float_6) + this.method_21(gstruct84_2 - this.method_19(float_5, float_6));
	}

	// Token: 0x06002975 RID: 10613 RVA: 0x0001FE21 File Offset: 0x0001E021
	internal GStruct84 method_23(GStruct84 gstruct84_2, GEnum196 genum196_0, float float_5, float float_6)
	{
		if (Class49.smethod_8(genum196_0) && !this.IsTransformDefault)
		{
			return Class49.smethod_12(this.method_22(Class49.smethod_11(gstruct84_2, genum196_0, float_5, float_6), float_5, float_6), genum196_0, float_5, float_6);
		}
		return gstruct84_2;
	}

	// Token: 0x06002976 RID: 10614 RVA: 0x000F65B0 File Offset: 0x000F47B0
	internal GStruct84[] method_24()
	{
		float windowWidth = Class49.WindowWidth;
		GStruct182 naturalBounds = this.NaturalBounds;
		return new GStruct84[]
		{
			this.method_22(new GStruct84(naturalBounds.X, naturalBounds.Y), windowWidth, 480f),
			this.method_22(new GStruct84(naturalBounds.X + naturalBounds.Width, naturalBounds.Y), windowWidth, 480f),
			this.method_22(new GStruct84(naturalBounds.X + naturalBounds.Width, naturalBounds.Y + naturalBounds.Height), windowWidth, 480f),
			this.method_22(new GStruct84(naturalBounds.X, naturalBounds.Y + naturalBounds.Height), windowWidth, 480f)
		};
	}

	// Token: 0x06002977 RID: 10615 RVA: 0x000F667C File Offset: 0x000F487C
	internal GStruct182 method_25()
	{
		GStruct84[] array = this.method_24();
		float num = array[0].X;
		float num2 = array[0].Y;
		float num3 = array[0].X;
		float num4 = array[0].Y;
		for (int i = 1; i < 4; i++)
		{
			num = Math.Min(num, array[i].X);
			num2 = Math.Min(num2, array[i].Y);
			num3 = Math.Max(num3, array[i].X);
			num4 = Math.Max(num4, array[i].Y);
		}
		return new GStruct182(num, num2, num3 - num, num4 - num2);
	}

	// Token: 0x06002978 RID: 10616 RVA: 0x000F6738 File Offset: 0x000F4938
	internal void method_26(Enum5 enum5_1)
	{
		if (enum5_1 == this.enum5_0)
		{
			return;
		}
		float windowWidth = Class49.WindowWidth;
		GStruct84 gstruct84_ = (enum5_1 == Enum5.Default) ? this.method_18(windowWidth, 480f) : Class49.smethod_10((int)enum5_1, this.NaturalBounds);
		GStruct84 gstruct = this.method_22(gstruct84_, windowWidth, 480f);
		this.enum5_0 = enum5_1;
		this.gstruct84_1 = gstruct - Class49.smethod_9(this.enum4_1, windowWidth, 480f);
	}

	// Token: 0x06002979 RID: 10617 RVA: 0x000F67A8 File Offset: 0x000F49A8
	internal void method_27(Enum4 enum4_2)
	{
		float windowWidth = Class49.WindowWidth;
		GStruct84 gstruct = this.method_20(windowWidth, 480f);
		this.enum4_1 = enum4_2;
		this.gstruct84_1 = gstruct - Class49.smethod_9(enum4_2, windowWidth, 480f);
	}

	// Token: 0x0600297A RID: 10618 RVA: 0x0001FE51 File Offset: 0x0001E051
	internal static float smethod_15(float float_5)
	{
		float_5 %= 360f;
		if (float_5 <= -180f)
		{
			float_5 += 360f;
		}
		else if (float_5 > 180f)
		{
			float_5 -= 360f;
		}
		return (float)Math.Round((double)float_5, 2);
	}

	// Token: 0x04001DF6 RID: 7670
	[ThreadStatic]
	private static Class49 class49_0;

	// Token: 0x04001DF7 RID: 7671
	internal static bool bool_0;

	// Token: 0x04001DF8 RID: 7672
	internal readonly string string_0;

	// Token: 0x04001DF9 RID: 7673
	internal readonly string string_1;

	// Token: 0x04001DFA RID: 7674
	internal string string_2;

	// Token: 0x04001DFB RID: 7675
	internal Enum4 enum4_0;

	// Token: 0x04001DFC RID: 7676
	internal GStruct84 gstruct84_0;

	// Token: 0x04001DFD RID: 7677
	internal Enum4 enum4_1;

	// Token: 0x04001DFE RID: 7678
	internal GStruct84 gstruct84_1;

	// Token: 0x04001DFF RID: 7679
	internal float float_0 = 1f;

	// Token: 0x04001E00 RID: 7680
	internal bool bool_1 = true;

	// Token: 0x04001E01 RID: 7681
	internal Enum6 enum6_0;

	// Token: 0x04001E02 RID: 7682
	internal bool bool_2;

	// Token: 0x04001E03 RID: 7683
	internal Enum5 enum5_0;

	// Token: 0x04001E04 RID: 7684
	internal float float_1;

	// Token: 0x04001E05 RID: 7685
	internal bool bool_3;

	// Token: 0x04001E06 RID: 7686
	internal bool bool_4;

	// Token: 0x04001E07 RID: 7687
	internal float float_2 = 1f;

	// Token: 0x04001E08 RID: 7688
	internal GStruct88 gstruct88_0 = GStruct88.White;

	// Token: 0x04001E09 RID: 7689
	internal int int_0;

	// Token: 0x04001E0A RID: 7690
	internal bool bool_5;

	// Token: 0x04001E0B RID: 7691
	internal bool bool_6;

	// Token: 0x04001E0C RID: 7692
	internal static float float_3 = 1f;

	// Token: 0x04001E0D RID: 7693
	internal static float float_4 = 1f;

	// Token: 0x04001E0E RID: 7694
	internal readonly List<Class50> list_0 = new List<Class50>();

	// Token: 0x04001E0F RID: 7695
	internal readonly Dictionary<string, string> dictionary_0 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	// Token: 0x04001E10 RID: 7696
	internal Action<string> action_0;

	// Token: 0x04001E11 RID: 7697
	internal readonly List<GClass1357> list_1 = new List<GClass1357>();

	// Token: 0x04001E12 RID: 7698
	internal GClass1405 gclass1405_0;

	// Token: 0x04001E13 RID: 7699
	internal readonly bool bool_7;

	// Token: 0x04001E14 RID: 7700
	private bool bool_8;

	// Token: 0x04001E15 RID: 7701
	internal bool bool_9;

	// Token: 0x04001E16 RID: 7702
	private long long_0 = -1L;

	// Token: 0x04001E17 RID: 7703
	private GStruct182 gstruct182_0;

	// Token: 0x04001E18 RID: 7704
	private bool bool_10;

	// Token: 0x04001E19 RID: 7705
	internal Func<GStruct182?> func_0;

	// Token: 0x02000542 RID: 1346
	[Attribute2]
	internal readonly struct Struct2 : IDisposable
	{
		// Token: 0x0600297C RID: 10620 RVA: 0x0001FE9F File Offset: 0x0001E09F
		internal Struct2(Class49 class49_1)
		{
			this.class49_0 = class49_1;
		}

		// Token: 0x0600297D RID: 10621 RVA: 0x0001FEA8 File Offset: 0x0001E0A8
		public void Dispose()
		{
			Class49.class49_0 = this.class49_0;
		}

		// Token: 0x04001E1A RID: 7706
		private readonly Class49 class49_0;
	}
}
