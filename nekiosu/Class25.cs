using System;
using System.Collections.Generic;

// Token: 0x02000507 RID: 1287
[Attribute2]
internal sealed class Class25 : Class22
{
	// Token: 0x06002771 RID: 10097 RVA: 0x000E4B18 File Offset: 0x000E2D18
	internal Class25(Class34 class34_1, Class49 class49_1) : base(class34_1, class49_1)
	{
		for (int i = 0; i < Class25.string_1.Length; i++)
		{
			class49_1.method_2(Class50.smethod_0(Class25.string_1[i], Class25.string_2[i], "Whether this judgement is counted.", Class25.bool_1[i]));
		}
		class49_1.method_2(Class50.smethod_2("direction", "Counter direction", "Counts under each other or side by side.", "vertical", new string[]
		{
			"vertical",
			"horizontal"
		}, new string[]
		{
			"Vertical",
			"Horizontal"
		}));
		class49_1.method_2(Class50.smethod_1("row_spacing", "Row spacing", "The space between the counts under each other.", 1f, 0f, 40f, 0.5f, "0.#")).func_2 = (() => !this.Horizontal);
		class49_1.method_2(Class50.smethod_1("column_spacing", "Column spacing", "The space between the counts side by side.", 8f, 0f, 60f, 0.5f, "0.#")).func_2 = (() => this.Horizontal);
		class49_1.method_2(Class50.smethod_0("show_names", "Show judgement names", "The name of each judgement beside its count.", true));
	}

	// Token: 0x1700025A RID: 602
	// (get) Token: 0x06002772 RID: 10098 RVA: 0x0001EADC File Offset: 0x0001CCDC
	private bool Horizontal
	{
		get
		{
			return this.class49_0.method_4("direction") == "horizontal";
		}
	}

	// Token: 0x06002773 RID: 10099 RVA: 0x000E4C84 File Offset: 0x000E2E84
	internal override void Build()
	{
		this.list_1.Clear();
		this.list_2.Clear();
		this.list_3.Clear();
		this.list_4.Clear();
		for (int i = 0; i < Class25.string_1.Length; i++)
		{
			if (this.class49_0.method_5(Class25.string_1[i]))
			{
				this.list_1.Add(i);
			}
		}
		bool flag = this.class49_0.method_5("show_names");
		GStruct84 pivot = base.Pivot;
		foreach (int num in this.list_1)
		{
			if (flag)
			{
				this.list_2.Add(base.method_0<GClass1367>(Class22.smethod_0(Class25.string_0[num], 10f, pivot, GEnum275.TopLeft, Class25.gstruct88_0[num], true), true));
			}
			string item = this.class34_0.int_0[num].ToString(GClass1187.numberFormatInfo_0);
			GClass1368 gclass = Class54.smethod_0(item, (GEnum196)6, GEnum275.TopLeft, pivot);
			gclass.float_2 = 0.5f;
			gclass.gstruct88_0 = (flag ? GStruct88.White : Class25.gstruct88_0[num]);
			this.list_3.Add(base.method_0<GClass1368>(gclass, true));
			this.list_4.Add(item);
		}
		this.method_3();
	}

	// Token: 0x06002774 RID: 10100 RVA: 0x000E4E00 File Offset: 0x000E3000
	private void method_3()
	{
		bool horizontal = this.Horizontal;
		bool flag = this.list_2.Count > 0;
		float num = this.class49_0.method_6("row_spacing");
		float num2 = this.class49_0.method_6("column_spacing");
		GStruct84 pivot = base.Pivot;
		float num3 = 0f;
		if (flag && !horizontal)
		{
			foreach (GClass1367 gclass1360_ in this.list_2)
			{
				num3 = Math.Max(num3, Class25.smethod_2(gclass1360_));
			}
			num3 += 6f;
		}
		GStruct84 gstruct = pivot;
		for (int i = 0; i < this.list_3.Count; i++)
		{
			GClass1367 gclass = flag ? this.list_2[i] : null;
			GClass1368 gclass2 = this.list_3[i];
			if (gclass != null)
			{
				gclass.gstruct84_1 = gstruct + new GStruct84(0f, 1f);
			}
			gclass2.gstruct84_1 = ((gclass == null) ? gstruct : (horizontal ? (gstruct + new GStruct84(0f, 11f)) : (gstruct + new GStruct84(num3, 0f))));
			if (horizontal)
			{
				gstruct.X += Math.Max((gclass != null) ? Class25.smethod_2(gclass) : 0f, Class25.smethod_2(gclass2)) + num2;
			}
			else
			{
				gstruct.Y += 12f + num;
			}
		}
		this.class49_0.method_17();
	}

	// Token: 0x06002775 RID: 10101 RVA: 0x000E4FAC File Offset: 0x000E31AC
	private static float smethod_2(GClass1360 gclass1360_0)
	{
		GStruct182 gstruct;
		if (!Class49.smethod_14(gclass1360_0, out gstruct))
		{
			return 0f;
		}
		return gstruct.Width;
	}

	// Token: 0x06002776 RID: 10102 RVA: 0x000E4FD0 File Offset: 0x000E31D0
	internal override void Update()
	{
		foreach (GClass1367 gclass1367_ in this.list_2)
		{
			base.method_2(gclass1367_, 10f);
		}
		bool flag = false;
		for (int i = 0; i < this.list_1.Count; i++)
		{
			string text = this.class34_0.int_0[this.list_1[i]].ToString(GClass1187.numberFormatInfo_0);
			if (text != this.list_4[i])
			{
				this.list_4[i] = text;
				this.list_3[i].SetText(text);
				flag = true;
			}
		}
		if (flag && this.Horizontal)
		{
			this.method_3();
		}
	}

	// Token: 0x04001C73 RID: 7283
	private const float float_0 = 10f;

	// Token: 0x04001C74 RID: 7284
	private const float float_1 = 0.5f;

	// Token: 0x04001C75 RID: 7285
	private const float float_2 = 12f;

	// Token: 0x04001C76 RID: 7286
	private static readonly string[] string_0 = new string[]
	{
		"GEKI",
		"300",
		"KATU",
		"100",
		"50",
		"MISS"
	};

	// Token: 0x04001C77 RID: 7287
	private static readonly string[] string_1 = new string[]
	{
		"show_geki",
		"show_300",
		"show_katu",
		"show_100",
		"show_50",
		"show_miss"
	};

	// Token: 0x04001C78 RID: 7288
	private static readonly string[] string_2 = new string[]
	{
		"Show gekis",
		"Show 300s",
		"Show katus",
		"Show 100s",
		"Show 50s",
		"Show misses"
	};

	// Token: 0x04001C79 RID: 7289
	private static readonly bool[] bool_1 = new bool[]
	{
		false,
		true,
		false,
		true,
		true,
		true
	};

	// Token: 0x04001C7A RID: 7290
	private static readonly GStruct88[] gstruct88_0 = new GStruct88[]
	{
		new GStruct88(160, 230, byte.MaxValue),
		new GStruct88(102, 204, byte.MaxValue),
		new GStruct88(190, 240, 140),
		new GStruct88(136, 221, 85),
		new GStruct88(byte.MaxValue, 204, 85),
		new GStruct88(byte.MaxValue, 85, 85)
	};

	// Token: 0x04001C7B RID: 7291
	private readonly List<int> list_1 = new List<int>();

	// Token: 0x04001C7C RID: 7292
	private readonly List<GClass1367> list_2 = new List<GClass1367>();

	// Token: 0x04001C7D RID: 7293
	private readonly List<GClass1368> list_3 = new List<GClass1368>();

	// Token: 0x04001C7E RID: 7294
	private readonly List<string> list_4 = new List<string>();
}
