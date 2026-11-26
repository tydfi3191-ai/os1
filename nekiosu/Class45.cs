using System;
using System.Collections.Generic;

// Token: 0x02000534 RID: 1332
[Attribute2]
internal static class Class45
{
	// Token: 0x06002918 RID: 10520 RVA: 0x0001F9EE File Offset: 0x0001DBEE
	internal static void smethod_0()
	{
		Class45.list_0.Clear();
		Class45.list_1.Clear();
		Class45.dictionary_0.Clear();
	}

	// Token: 0x06002919 RID: 10521 RVA: 0x000F4370 File Offset: 0x000F2570
	internal static void smethod_1(string string_1, string string_2, string string_3, Func<Class49> func_0)
	{
		Class45.list_1.RemoveAll((Class45.Class46 class46_0) => class46_0.string_0 == string_1);
		Class45.list_1.Add(new Class45.Class46
		{
			string_0 = string_1,
			string_1 = string_2,
			string_2 = string_3,
			func_0 = func_0
		});
	}

	// Token: 0x0600291A RID: 10522 RVA: 0x000F43D4 File Offset: 0x000F25D4
	internal static Class49 smethod_2(Class49 class49_0)
	{
		if (class49_ != null)
		{
			Class45.list_0.RemoveAll((Class49 class49_0) => class49_0.string_0 == class49_.string_0);
			Class45.list_0.Add(class49_);
		}
		return class49_;
	}

	// Token: 0x0600291B RID: 10523 RVA: 0x000F4424 File Offset: 0x000F2624
	internal static void smethod_3(Class49 class49_0)
	{
		Class45.list_0.Remove(class49_0);
		foreach (GClass1357 key in class49_0.list_1)
		{
			Class45.dictionary_0.Remove(key);
		}
	}

	// Token: 0x0600291C RID: 10524 RVA: 0x000F448C File Offset: 0x000F268C
	internal static Class49 smethod_4(string string_1)
	{
		return Class45.list_0.Find((Class49 class49_0) => string.Equals(class49_0.string_0, string_1, StringComparison.OrdinalIgnoreCase));
	}

	// Token: 0x0600291D RID: 10525 RVA: 0x000F44BC File Offset: 0x000F26BC
	internal static Class49 smethod_5(string string_1, string string_2, Enum4 enum4_0, Action action_0, GStruct84? nullable_0 = null)
	{
		Class49 @class = Class49.smethod_5();
		using (@class.method_13())
		{
			action_0();
		}
		List<GClass1357> list = @class.list_1.FindAll(delegate(GClass1357 gclass1357_0)
		{
			GClass1360 gclass2 = gclass1357_0 as GClass1360;
			return gclass2 != null && Class45.smethod_8(gclass2);
		});
		if (list.Count > 0)
		{
			@class.list_1.RemoveAll(new Predicate<GClass1357>(list.Contains));
			Class49 class2 = Class45.smethod_4("frame") ?? Class45.smethod_2(Class45.smethod_9());
			foreach (GClass1357 gclass1357_ in list)
			{
				class2.method_14(gclass1357_);
			}
		}
		GStruct84? gstruct = nullable_0;
		GStruct84? gstruct2 = (gstruct != null) ? gstruct : Class45.smethod_7(@class.list_1);
		if (gstruct2 == null)
		{
			foreach (GClass1357 gclass in @class.list_1)
			{
				gclass.class49_0 = null;
			}
			return null;
		}
		Class49 class3 = Class49.smethod_3(string_1, string_2, enum4_0, gstruct2.Value, true, null);
		foreach (GClass1357 gclass1357_2 in @class.list_1)
		{
			class3.method_14(gclass1357_2);
		}
		return Class45.smethod_2(class3);
	}

	// Token: 0x0600291E RID: 10526 RVA: 0x000F4670 File Offset: 0x000F2870
	internal static void smethod_6(Class49 class49_0, Enum4 enum4_0, Action action_0)
	{
		Class49 @class = Class49.smethod_5();
		using (@class.method_13())
		{
			action_0();
		}
		foreach (GClass1357 key in class49_0.list_1)
		{
			Class45.dictionary_0.Remove(key);
		}
		class49_0.list_1.Clear();
		foreach (GClass1357 gclass1357_ in @class.list_1)
		{
			class49_0.method_14(gclass1357_);
		}
		GStruct84? gstruct = Class45.smethod_7(@class.list_1);
		if (gstruct != null)
		{
			bool flag = class49_0.enum4_1 == class49_0.enum4_0 && class49_0.gstruct84_1 == class49_0.gstruct84_0;
			class49_0.enum4_0 = enum4_0;
			class49_0.gstruct84_0 = gstruct.Value - Class49.smethod_9(enum4_0, Class49.WindowWidth, 480f);
			if (flag)
			{
				class49_0.enum4_1 = class49_0.enum4_0;
				class49_0.gstruct84_1 = class49_0.gstruct84_0;
			}
		}
		class49_0.method_17();
	}

	// Token: 0x0600291F RID: 10527 RVA: 0x000F47CC File Offset: 0x000F29CC
	private static GStruct84? smethod_7(List<GClass1357> list_2)
	{
		foreach (GClass1357 gclass in list_2)
		{
			GClass1360 gclass2 = gclass as GClass1360;
			if (gclass2 != null && Class49.smethod_8(gclass2.genum196_0))
			{
				return new GStruct84?(Class49.smethod_4(gclass2));
			}
		}
		return null;
	}

	// Token: 0x06002920 RID: 10528 RVA: 0x000F4844 File Offset: 0x000F2A44
	private static bool smethod_8(GClass1360 gclass1360_0)
	{
		GClass1380 texture = gclass1360_0.GetTexture();
		return texture != null && (texture.method_3() > 300 || texture.method_2() > 1200);
	}

	// Token: 0x06002921 RID: 10529 RVA: 0x000F487C File Offset: 0x000F2A7C
	private static Class49 smethod_9()
	{
		Class49 frame = Class49.smethod_3("frame", "Playfield frame (skin)", Enum4.Centre, new GStruct84(Class49.WindowWidth / 2f, 240f), true, null);
		frame.func_0 = delegate()
		{
			if (frame.list_1.Count != 0)
			{
				return null;
			}
			return new GStruct182?(new GStruct182(2f, 2f, Class49.WindowWidth - 4f, 476f));
		};
		return frame;
	}

	// Token: 0x06002922 RID: 10530 RVA: 0x0001FA0E File Offset: 0x0001DC0E
	internal static void smethod_10()
	{
		if (Class45.smethod_4("frame") == null)
		{
			Class45.smethod_2(Class45.smethod_9());
		}
	}

	// Token: 0x06002923 RID: 10531 RVA: 0x0001FA27 File Offset: 0x0001DC27
	internal static bool smethod_11(Class49 class49_0)
	{
		return class49_0.string_0 == "frame" && class49_0.list_1.Count == 0;
	}

	// Token: 0x06002924 RID: 10532 RVA: 0x0001FA4B File Offset: 0x0001DC4B
	internal static Class49 smethod_12(string string_1, string string_2, Enum4 enum4_0, GClass1360 gclass1360_0, bool bool_0 = true)
	{
		if (gclass1360_0 == null)
		{
			return null;
		}
		Class49 @class = Class49.smethod_2(string_1, string_2, gclass1360_0, enum4_0, bool_0);
		@class.method_14(gclass1360_0);
		return Class45.smethod_2(@class);
	}

	// Token: 0x06002925 RID: 10533 RVA: 0x000F48DC File Offset: 0x000F2ADC
	internal static Class49 smethod_13(string string_1, string string_2, Enum4 enum4_0, GClass1405 gclass1405_0, GStruct84 gstruct84_0)
	{
		if (gclass1405_0 == null)
		{
			return null;
		}
		Class49 @class = Class49.smethod_3(string_1, string_2, enum4_0, gstruct84_0, true, null);
		@class.gclass1405_0 = gclass1405_0;
		gclass1405_0.class49_0 = @class;
		return Class45.smethod_2(@class);
	}

	// Token: 0x06002926 RID: 10534 RVA: 0x000F4910 File Offset: 0x000F2B10
	internal static void smethod_14()
	{
		bool flag = Class45.list_0.Exists((Class49 class49_0) => class49_0.int_0 != 0);
		List<Class49> placements = Class45.list_0.FindAll((Class49 class49_0) => class49_0.gclass1405_0 == null && class49_0.list_1.Count > 0);
		List<int> list = new List<int>();
		for (int i = 0; i < placements.Count; i++)
		{
			list.Add(i);
		}
		list.Sort(delegate(int int_0, int int_1)
		{
			int num = placements[int_0].int_0.CompareTo(placements[int_1].int_0);
			if (num == 0)
			{
				return int_0.CompareTo(int_1);
			}
			return num;
		});
		for (int j = 0; j < list.Count; j++)
		{
			foreach (GClass1357 gclass in placements[list[j]].list_1)
			{
				float float_;
				if (!Class45.dictionary_0.TryGetValue(gclass, out float_))
				{
					float_ = gclass.float_0;
					Class45.dictionary_0[gclass] = float_;
				}
				gclass.float_0 = (flag ? (0.5f + (float)j * 0.02f + float_ * 0.01f) : float_);
			}
		}
		foreach (GClass1405 gclass2 in GClass1405.list_0.ToArray())
		{
			if (gclass2 != null && !gclass2.bool_12)
			{
				if (gclass2.list_2.Exists((GClass1357 gclass1357_0) => gclass1357_0.class49_0 != null))
				{
					gclass2.method_12();
				}
			}
		}
	}

	// Token: 0x04001DB9 RID: 7609
	internal static readonly List<Class49> list_0 = new List<Class49>();

	// Token: 0x04001DBA RID: 7610
	internal static readonly List<Class45.Class46> list_1 = new List<Class45.Class46>();

	// Token: 0x04001DBB RID: 7611
	internal const string string_0 = "frame";

	// Token: 0x04001DBC RID: 7612
	private static readonly Dictionary<GClass1357, float> dictionary_0 = new Dictionary<GClass1357, float>();

	// Token: 0x02000535 RID: 1333
	[Attribute2]
	internal sealed class Class46
	{
		// Token: 0x04001DBD RID: 7613
		public string string_0;

		// Token: 0x04001DBE RID: 7614
		public string string_1;

		// Token: 0x04001DBF RID: 7615
		public string string_2;

		// Token: 0x04001DC0 RID: 7616
		public Func<Class49> func_0;
	}
}
