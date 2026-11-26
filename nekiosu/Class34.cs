using System;
using System.Collections.Generic;

// Token: 0x02000503 RID: 1283
[Attribute2]
internal sealed class Class34 : IDisposable
{
	// Token: 0x17000258 RID: 600
	// (get) Token: 0x06002744 RID: 10052 RVA: 0x0001E99A File Offset: 0x0001CB9A
	internal string Performance
	{
		get
		{
			Class54 @class = this.class54_0;
			string result;
			if (@class != null)
			{
				if ((result = @class.Text) != null)
				{
					return result;
				}
			}
			result = "0";
			return result;
		}
	}

	// Token: 0x06002745 RID: 10053 RVA: 0x000E3B14 File Offset: 0x000E1D14
	internal Class34(GClass567 gclass567_1, GClass1405 gclass1405_1, GClass742 gclass742_0, Class54 class54_1)
	{
		this.gclass567_0 = gclass567_1;
		this.gclass1405_0 = gclass1405_1;
		this.class54_0 = class54_1;
		GClass934 gclass934_ = GClass567.gclass934_0;
		this.double_0 = ((gclass934_ != null) ? GClass1124.smethod_16(gclass934_.gclass615_0, gclass934_.gclass1123_0) : 1.0);
		float windowWidth = Class49.WindowWidth;
		GStruct84 gstruct84_ = new GStruct84(windowWidth - 8f, 80f);
		GStruct84 gstruct;
		float num;
		if (gclass742_0 != null && gclass742_0.method_0(out gstruct, out num))
		{
			gstruct84_ = new GStruct84(windowWidth - gstruct.X, gstruct.Y);
			this.float_0 = num;
		}
		this.method_0("pp", "PP counter", "Performance points so far", Enum4.TopRight, gstruct84_, (Class34 class34_0, Class49 class49_0) => new Class24(class34_0, class49_0, Class24.Enum2.Performance));
		this.method_0("iffc", "If-FC pp", "pp of a full combo with these hits", Enum4.TopRight, new GStruct84(windowWidth - 8f, 140f), (Class34 class34_0, Class49 class49_0) => new Class24(class34_0, class49_0, Class24.Enum2.IfFullCombo));
		this.method_0("stars", "Star rating so far", "Star rating of the map up to now", Enum4.TopRight, new GStruct84(windowWidth - 8f, 110f), (Class34 class34_0, Class49 class49_0) => new Class24(class34_0, class49_0, Class24.Enum2.Stars));
		this.method_0("ur", "Unstable rate", "Unstable rate (speed adjusted)", Enum4.BottomCentre, new GStruct84(windowWidth / 2f, 430f), (Class34 class34_0, Class49 class49_0) => new Class24(class34_0, class49_0, Class24.Enum2.UnstableRate));
		this.method_0("bpm", "BPM", "Current BPM", Enum4.BottomRight, new GStruct84(windowWidth - 8f, 400f), (Class34 class34_0, Class49 class49_0) => new Class24(class34_0, class49_0, Class24.Enum2.Bpm));
		this.method_0("kps", "Clicks per second", "Clicks in the last second", Enum4.BottomRight, new GStruct84(windowWidth - 8f, 365f), (Class34 class34_0, Class49 class49_0) => new Class24(class34_0, class49_0, Class24.Enum2.Clicks));
		this.method_0("timeleft", "Song time", "Time left, time passed or progress", Enum4.TopCentre, new GStruct84(windowWidth / 2f, 6f), (Class34 class34_0, Class49 class49_0) => new Class24(class34_0, class49_0, Class24.Enum2.SongTime));
		this.method_0("longestcombo", "Longest combo", "The longest combo so far", Enum4.BottomLeft, new GStruct84(8f, 395f), (Class34 class34_0, Class49 class49_0) => new Class24(class34_0, class49_0, Class24.Enum2.LongestCombo));
		this.method_0("judgements", "Judgement counter", "300 / 100 / 50 / miss counts", Enum4.CentreLeft, new GStruct84(8f, 170f), (Class34 class34_0, Class49 class49_0) => new Class25(class34_0, class49_0));
		this.method_0("rank", "Rank", "The grade the play is on", Enum4.TopRight, new GStruct84(windowWidth - 30f, 180f), (Class34 class34_0, Class49 class49_0) => new Class26(class34_0, class49_0));
		this.method_0("aimerror", "Aim error meter", "Where the hits landed on the circles", Enum4.CentreRight, new GStruct84(windowWidth - 50f, 300f), (Class34 class34_0, Class49 class49_0) => new Class23(class34_0, class49_0));
		this.list_0[this.list_0.Count - 1].bool_0 = true;
		this.method_0("straingraph", "Strain graph", "How hard each part of the map is (danser's)", Enum4.CentreLeft, new GStruct84(3f, 150f), (Class34 class34_0, Class49 class49_0) => new Class29(class34_0, class49_0));
		this.method_0("text", "Text", "Any text, in a font of your choice", Enum4.Centre, new GStruct84(windowWidth / 2f, 200f), (Class34 class34_0, Class49 class49_0) => new Class31(class34_0, class49_0));
		this.method_0("beatmapinfo", "Beatmap info", "A value of the beatmap: title, star rating, length...", Enum4.TopLeft, new GStruct84(8f, 60f), (Class34 class34_0, Class49 class49_0) => new Class33(class34_0, class49_0));
		this.method_0("playername", "Player name", "The name of the player", Enum4.TopLeft, new GStruct84(8f, 40f), (Class34 class34_0, Class49 class49_0) => new Class32(class34_0, class49_0));
		this.method_0("box", "Box", "A box of one colour, to put behind other elements", Enum4.Centre, new GStruct84(windowWidth / 2f, 240f), (Class34 class34_0, Class49 class49_0) => new Class27(class34_0, class49_0));
		this.method_0("image", "Image", "A picture of yours (drop one on the window)", Enum4.Centre, new GStruct84(windowWidth / 2f, 240f), (Class34 class34_0, Class49 class49_0) => new Class28(class34_0, class49_0));
		foreach (Class34.Class35 @class in this.list_0)
		{
			this.Create(@class, @class.string_0);
			foreach (string string_ in Class47.smethod_3(@class.string_0))
			{
				this.Create(@class, string_);
			}
		}
	}

	// Token: 0x06002746 RID: 10054 RVA: 0x0001E9B7 File Offset: 0x0001CBB7
	private void method_0(string string_9, string string_10, string string_11, Enum4 enum4_0, GStruct84 gstruct84_0, Func<Class34, Class49, Class22> func_0)
	{
		this.list_0.Add(new Class34.Class35
		{
			string_0 = string_9,
			string_1 = string_10,
			string_2 = string_11,
			enum4_0 = enum4_0,
			gstruct84_0 = gstruct84_0,
			func_0 = func_0
		});
	}

	// Token: 0x06002747 RID: 10055 RVA: 0x000E41C8 File Offset: 0x000E23C8
	internal Class34.Class35 method_1(string string_9)
	{
		return this.list_0.Find((Class34.Class35 class35_0) => string.Equals(class35_0.string_0, string_9, StringComparison.OrdinalIgnoreCase));
	}

	// Token: 0x17000259 RID: 601
	// (get) Token: 0x06002748 RID: 10056 RVA: 0x0001E9F6 File Offset: 0x0001CBF6
	internal static Class34 Current
	{
		get
		{
			GClass722 gclass722_ = GClass722.gclass722_0;
			if (gclass722_ == null)
			{
				return null;
			}
			return gclass722_.class34_0;
		}
	}

	// Token: 0x06002749 RID: 10057 RVA: 0x000E41FC File Offset: 0x000E23FC
	private Class49 Create(Class34.Class35 class35_0, string string_9)
	{
		Class49 @class = Class49.smethod_3(string_9, Class34.smethod_0(class35_0, string_9), class35_0.enum4_0, class35_0.gstruct84_0, false, class35_0.string_0);
		Class22 class2 = class35_0.func_0(this, @class);
		this.dictionary_0[string_9] = class2;
		Class45.smethod_2(@class);
		class2.Build();
		return @class;
	}

	// Token: 0x0600274A RID: 10058 RVA: 0x000E4254 File Offset: 0x000E2454
	private static string smethod_0(Class34.Class35 class35_0, string string_9)
	{
		int num = string_9.IndexOf('#');
		if (num <= 0)
		{
			return class35_0.string_1;
		}
		return class35_0.string_1 + " (" + string_9.Substring(num + 1) + ")";
	}

	// Token: 0x0600274B RID: 10059 RVA: 0x000E4294 File Offset: 0x000E2494
	internal Class49 method_2(string string_9)
	{
		Class34.Class35 @class = this.method_1(string_9);
		if (@class == null)
		{
			return null;
		}
		Class49 class2 = Class45.smethod_4(@class.string_0);
		if (class2 != null && !class2.bool_1)
		{
			return class2;
		}
		int num = 2;
		while (this.dictionary_0.ContainsKey(@class.string_0 + "#" + num.ToString()) || Class47.smethod_2(@class.string_0 + "#" + num.ToString()))
		{
			num++;
		}
		return this.Create(@class, @class.string_0 + "#" + num.ToString());
	}

	// Token: 0x0600274C RID: 10060 RVA: 0x000E4338 File Offset: 0x000E2538
	internal Class49 method_3(string string_9, string string_10)
	{
		Class22 @class;
		if (this.dictionary_0.TryGetValue(string_9, out @class))
		{
			return @class.class49_0;
		}
		Class34.Class35 class2 = this.method_1(string_10);
		if (class2 != null)
		{
			return this.Create(class2, string_9);
		}
		return null;
	}

	// Token: 0x0600274D RID: 10061 RVA: 0x000E4374 File Offset: 0x000E2574
	internal void method_4(Class49 class49_0)
	{
		Class22 @class;
		if (class49_0.IsExtraInstance && this.dictionary_0.TryGetValue(class49_0.string_0, out @class))
		{
			this.dictionary_0.Remove(class49_0.string_0);
			@class.Dispose();
			Class45.smethod_3(class49_0);
			return;
		}
	}

	// Token: 0x0600274E RID: 10062 RVA: 0x0001EA08 File Offset: 0x0001CC08
	internal bool method_5(Class49 class49_0)
	{
		return this.dictionary_0.ContainsKey(class49_0.string_0);
	}

	// Token: 0x0600274F RID: 10063 RVA: 0x000E43C0 File Offset: 0x000E25C0
	internal Class22 method_6(Class49 class49_0)
	{
		Class22 result;
		if (!this.dictionary_0.TryGetValue(class49_0.string_0, out result))
		{
			return null;
		}
		return result;
	}

	// Token: 0x06002750 RID: 10064 RVA: 0x000E43E8 File Offset: 0x000E25E8
	internal void method_7()
	{
		GClass934 gclass934_ = GClass567.gclass934_0;
		if (gclass934_ == null)
		{
			return;
		}
		this.method_8(gclass934_);
		this.method_9();
		this.method_10();
		this.method_11();
		this.method_12(gclass934_);
		this.method_13(gclass934_);
		foreach (Class22 @class in this.dictionary_0.Values)
		{
			@class.Update();
		}
	}

	// Token: 0x06002751 RID: 10065 RVA: 0x000E4470 File Offset: 0x000E2670
	private void method_8(GClass934 gclass934_0)
	{
		List<int> list_ = gclass934_0.list_2;
		if (list_ == null)
		{
			return;
		}
		if (list_.Count < this.int_1)
		{
			this.int_1 = 0;
			this.double_1 = 0.0;
			this.double_2 = 0.0;
		}
		while (this.int_1 < list_.Count)
		{
			List<int> list = list_;
			int num = this.int_1;
			this.int_1 = num + 1;
			double num2 = (double)list[num];
			this.double_1 += num2;
			this.double_2 += num2 * num2;
		}
		double num3 = 0.0;
		if (this.int_1 > 0)
		{
			double num4 = this.double_1 / (double)this.int_1;
			num3 = Math.Sqrt(Math.Max(0.0, this.double_2 / (double)this.int_1 - num4 * num4)) * 10.0 / this.double_0;
		}
		this.string_0 = num3.ToString("0.00", GClass1187.numberFormatInfo_0);
	}

	// Token: 0x06002752 RID: 10066 RVA: 0x000E4578 File Offset: 0x000E2778
	private void method_9()
	{
		GClass1051 gclass = GClass1507.smethod_4();
		if (((gclass != null) ? gclass.list_2 : null) == null)
		{
			return;
		}
		int int_ = GClass1519.int_4;
		GClass1539 gclass2 = null;
		foreach (GClass1539 gclass3 in gclass.list_2)
		{
			if (gclass3.method_0())
			{
				if (gclass2 == null || gclass3.double_1 <= (double)int_)
				{
					gclass2 = gclass3;
				}
				if (gclass3.double_1 > (double)int_)
				{
					break;
				}
			}
		}
		if (gclass2 != null && gclass2.double_0 > 0.0)
		{
			this.string_1 = Math.Round(60000.0 / gclass2.double_0 * this.double_0).ToString("0", GClass1187.numberFormatInfo_0);
		}
	}

	// Token: 0x06002753 RID: 10067 RVA: 0x000E4654 File Offset: 0x000E2854
	private void method_10()
	{
		int int_ = GClass1187.int_2;
		if (GClass1328.bool_8)
		{
			this.queue_0.Enqueue(int_);
		}
		if (GClass1328.bool_23)
		{
			this.queue_0.Enqueue(int_);
		}
		while (this.queue_0.Count > 0 && int_ - this.queue_0.Peek() > 1000)
		{
			this.queue_0.Dequeue();
		}
		this.string_2 = this.queue_0.Count.ToString(GClass1187.numberFormatInfo_0);
	}

	// Token: 0x06002754 RID: 10068 RVA: 0x000E46DC File Offset: 0x000E28DC
	private void method_11()
	{
		int replayEndTime = this.gclass567_0.ReplayEndTime;
		GClass1095 gclass1095_ = this.gclass567_0.gclass1095_0;
		int num = (gclass1095_ == null || gclass1095_.list_3.Count <= 0) ? 0 : gclass1095_.list_3[0].int_0;
		int int_ = GClass1519.int_4;
		double a = (replayEndTime > 0) ? Math.Max(0.0, (double)(replayEndTime - int_) / this.double_0 / 1000.0) : 0.0;
		double d = Math.Max(0.0, (double)(int_ - num) / this.double_0 / 1000.0);
		this.string_3 = Class34.smethod_1((int)Math.Ceiling(a));
		this.string_4 = Class34.smethod_1((int)Math.Floor(d));
		double num2 = (double)(replayEndTime - num);
		this.string_5 = ((num2 > 0.0) ? ((int)Math.Max(0.0, Math.Min(100.0, (double)(int_ - num) / num2 * 100.0))) : 0).ToString(GClass1187.numberFormatInfo_0) + "%";
	}

	// Token: 0x06002755 RID: 10069 RVA: 0x000E4810 File Offset: 0x000E2A10
	internal static string smethod_1(int int_2)
	{
		return (int_2 / 60).ToString(GClass1187.numberFormatInfo_0) + ":" + (int_2 % 60).ToString("00", GClass1187.numberFormatInfo_0);
	}

	// Token: 0x06002756 RID: 10070 RVA: 0x000E4850 File Offset: 0x000E2A50
	private void method_12(GClass934 gclass934_0)
	{
		this.int_0[0] = (int)gclass934_0.ushort_3;
		this.int_0[1] = (int)gclass934_0.ushort_1;
		this.int_0[2] = (int)gclass934_0.ushort_4;
		this.int_0[3] = (int)gclass934_0.ushort_0;
		this.int_0[4] = (int)gclass934_0.ushort_2;
		this.int_0[5] = (int)gclass934_0.ushort_5;
		this.string_8 = gclass934_0.int_0.ToString(GClass1187.numberFormatInfo_0) + "x";
	}

	// Token: 0x06002757 RID: 10071 RVA: 0x000E48D4 File Offset: 0x000E2AD4
	private void method_13(GClass934 gclass934_0)
	{
		this.bool_0 = Class58.IsSupported;
		this.bool_1 = (this.bool_0 && Class58.IsReady);
		if (!this.bool_1)
		{
			return;
		}
		GClass1127 gclass = Class58.smethod_5((double)GClass1519.int_4);
		if (gclass != null)
		{
			this.string_6 = Class82.StarRating(gclass).ToString("0.00", GClass1187.numberFormatInfo_0);
		}
		long num = (long)(((((ulong)gclass934_0.ushort_0 * 100003UL + (ulong)gclass934_0.ushort_2) * 31UL + (ulong)gclass934_0.ushort_1) * 31UL + (ulong)gclass934_0.ushort_3) * 31UL + (ulong)gclass934_0.ushort_4);
		if (num != this.long_0 || !this.bool_2)
		{
			this.long_0 = num;
			this.bool_2 = true;
			double? num2 = Class58.smethod_6(gclass934_0);
			if (num2 != null)
			{
				this.string_7 = ((int)Math.Round(num2.Value, MidpointRounding.AwayFromZero)).ToString(GClass1187.numberFormatInfo_0) + "";
			}
		}
	}

	// Token: 0x06002758 RID: 10072 RVA: 0x000E49E4 File Offset: 0x000E2BE4
	internal void method_14(GStruct84 gstruct84_0, GClass1056 gclass1056_0, float float_1)
	{
		foreach (Class22 @class in this.dictionary_0.Values)
		{
			Class23 class2 = @class as Class23;
			if (class2 != null)
			{
				class2.method_5(gstruct84_0, gclass1056_0.gstruct84_0, float_1);
			}
		}
	}

	// Token: 0x06002759 RID: 10073 RVA: 0x000E4A50 File Offset: 0x000E2C50
	internal void method_15()
	{
		foreach (Class22 @class in this.dictionary_0.Values)
		{
			Class23 class2 = @class as Class23;
			if (class2 != null)
			{
				class2.method_6();
			}
		}
	}

	// Token: 0x0600275A RID: 10074 RVA: 0x000E4AB4 File Offset: 0x000E2CB4
	public void Dispose()
	{
		foreach (Class22 @class in this.dictionary_0.Values)
		{
			@class.Dispose();
		}
		this.dictionary_0.Clear();
	}

	// Token: 0x04001C40 RID: 7232
	internal readonly GClass1405 gclass1405_0;

	// Token: 0x04001C41 RID: 7233
	internal readonly GClass567 gclass567_0;

	// Token: 0x04001C42 RID: 7234
	internal readonly List<Class34.Class35> list_0 = new List<Class34.Class35>();

	// Token: 0x04001C43 RID: 7235
	private readonly Dictionary<string, Class22> dictionary_0 = new Dictionary<string, Class22>(StringComparer.OrdinalIgnoreCase);

	// Token: 0x04001C44 RID: 7236
	private readonly Queue<int> queue_0 = new Queue<int>();

	// Token: 0x04001C45 RID: 7237
	private readonly Class54 class54_0;

	// Token: 0x04001C46 RID: 7238
	internal readonly float float_0 = 0.5f;

	// Token: 0x04001C47 RID: 7239
	internal double double_0 = 1.0;

	// Token: 0x04001C48 RID: 7240
	internal string string_0 = "0.00";

	// Token: 0x04001C49 RID: 7241
	internal string string_1 = "0";

	// Token: 0x04001C4A RID: 7242
	internal string string_2 = "0";

	// Token: 0x04001C4B RID: 7243
	internal string string_3 = "0:00";

	// Token: 0x04001C4C RID: 7244
	internal string string_4 = "0:00";

	// Token: 0x04001C4D RID: 7245
	internal string string_5 = "0%";

	// Token: 0x04001C4E RID: 7246
	internal string string_6 = "0.00";

	// Token: 0x04001C4F RID: 7247
	internal string string_7 = "0";

	// Token: 0x04001C50 RID: 7248
	internal string string_8 = "0x";

	// Token: 0x04001C51 RID: 7249
	internal bool bool_0;

	// Token: 0x04001C52 RID: 7250
	internal bool bool_1;

	// Token: 0x04001C53 RID: 7251
	internal readonly int[] int_0 = new int[6];

	// Token: 0x04001C54 RID: 7252
	private int int_1;

	// Token: 0x04001C55 RID: 7253
	private double double_1;

	// Token: 0x04001C56 RID: 7254
	private double double_2;

	// Token: 0x04001C57 RID: 7255
	private long long_0 = long.MinValue;

	// Token: 0x04001C58 RID: 7256
	private bool bool_2;

	// Token: 0x02000504 RID: 1284
	[Attribute2]
	internal sealed class Class35
	{
		// Token: 0x04001C59 RID: 7257
		internal string string_0;

		// Token: 0x04001C5A RID: 7258
		internal string string_1;

		// Token: 0x04001C5B RID: 7259
		internal string string_2;

		// Token: 0x04001C5C RID: 7260
		internal Enum4 enum4_0;

		// Token: 0x04001C5D RID: 7261
		internal GStruct84 gstruct84_0;

		// Token: 0x04001C5E RID: 7262
		internal Func<Class34, Class49, Class22> func_0;

		// Token: 0x04001C5F RID: 7263
		internal bool bool_0;
	}
}
