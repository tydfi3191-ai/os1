using System;
using System.Collections.Generic;

// Token: 0x020004FE RID: 1278
[Attribute2]
internal sealed class Class23 : Class22
{
	// Token: 0x06002720 RID: 10016 RVA: 0x000E29A8 File Offset: 0x000E0BA8
	internal Class23(Class34 class34_1, Class49 class49_1) : base(class34_1, class49_1)
	{
		string[] string_ = new string[]
		{
			"x",
			"plus"
		};
		string[] string_2 = new string[]
		{
			"x",
			"+"
		};
		class49_1.method_2(Class50.smethod_1("marker_size", "Hit marker size", "Controls the size of the markers displayed after every hit.", 7f, 0f, 12f, 1f, "0.##"));
		class49_1.method_2(Class50.smethod_2("marker_style", "Hit marker style", "The visual style of the hit markers.", "x", string_, string_2));
		class49_1.method_2(Class50.smethod_1("average_size", "Average position marker size", "Controls the size of the marker showing average hit position.", 12f, 7f, 25f, 1f, "0.##"));
		class49_1.method_2(Class50.smethod_2("average_style", "Average position marker style", "The visual style of the average position marker.", "plus", string_, string_2));
		class49_1.method_2(Class50.smethod_2("positions", "Position display style", "Absolute: as seen on screen. Normalised: relative to the direction of movement from the previous object.", "absolute", new string[]
		{
			"absolute",
			"normalised"
		}, new string[]
		{
			"Absolute",
			"Normalised"
		}));
	}

	// Token: 0x17000254 RID: 596
	// (get) Token: 0x06002721 RID: 10017 RVA: 0x0001E864 File Offset: 0x0001CA64
	private bool Normalised
	{
		get
		{
			return this.class49_0.method_4("positions") == "normalised";
		}
	}

	// Token: 0x06002722 RID: 10018 RVA: 0x000E2AF0 File Offset: 0x000E0CF0
	internal override void Build()
	{
		GStruct84 pivot = base.Pivot;
		GClass1360 gclass = base.method_0<GClass1360>(new GClass1360(Class51.Circle(256), (GEnum196)6, GEnum275.Centre, (GEnum263)0, pivot, 0.93f, true, new GStruct88(128, 128, 128), null), true);
		gclass.float_2 = (float)0.3320312549476512;
		gclass.float_3 = 0.3f;
		base.method_0<GClass1360>(new GClass1360(Class51.smethod_0(256, (float)6.023529411764706), (GEnum196)6, GEnum275.Centre, (GEnum263)0, pivot, 0.931f, true, GStruct88.White, null), true).float_2 = (float)0.3320312549476512;
		this.method_3(pivot, (float)47.8124987334013, 1.25f, 0f, 0.5f);
		this.method_3(pivot, (float)47.8124987334013, 1.25f, 90f, 0.5f);
		this.method_3(pivot, (float)47.8124987334013, 0.625f, 45f, 0.2f);
		this.method_3(pivot, (float)47.8124987334013, 0.625f, 135f, 0.2f);
		if (this.Normalised)
		{
			float float_ = 65.62501f;
			this.method_3(pivot, float_, 0.625f, 45f, 1f);
			GStruct84 gstruct = pivot + Class23.smethod_2(new GStruct84(0f, -32.812504f), 45f);
			base.method_0<GClass1360>(Class22.smethod_1(gstruct, new GStruct84(0.625f, 3.125f), GEnum275.TopCentre, GStruct88.White, 0.935f), true).float_1 = 0f;
			base.method_0<GClass1360>(Class22.smethod_1(gstruct, new GStruct84(0.625f, 3.125f), GEnum275.TopCentre, GStruct88.White, 0.935f), true).float_1 = 1.5707964f;
		}
		this.list_1.Clear();
		for (int i = 0; i < 30; i++)
		{
			this.list_1.Add(this.method_4(pivot, 0.94f));
		}
		this.class21_0 = this.method_4(pivot, 0.95f);
		this.class21_0.gstruct88_0 = GStruct88.White;
		this.int_4 = 0;
	}

	// Token: 0x06002723 RID: 10019 RVA: 0x000E2D14 File Offset: 0x000E0F14
	private void method_3(GStruct84 gstruct84_1, float float_4, float float_5, float float_6, float float_7)
	{
		GClass1360 gclass = base.method_0<GClass1360>(Class22.smethod_1(gstruct84_1, new GStruct84(float_5, float_4), GEnum275.Centre, GStruct88.White, 0.932f), true);
		gclass.float_1 = (float)((double)float_6 * 3.141592653589793 / 180.0);
		gclass.float_3 = float_7;
	}

	// Token: 0x06002724 RID: 10020 RVA: 0x000E2D68 File Offset: 0x000E0F68
	private Class23.Class21 method_4(GStruct84 gstruct84_1, float float_4)
	{
		return new Class23.Class21
		{
			gclass1360_0 = base.method_0<GClass1360>(Class22.smethod_1(gstruct84_1, GStruct84.Zero, GEnum275.Centre, GStruct88.White, float_4), false),
			gclass1360_1 = base.method_0<GClass1360>(Class22.smethod_1(gstruct84_1, GStruct84.Zero, GEnum275.Centre, GStruct88.White, float_4), false),
			gclass1360_0 = 
			{
				float_3 = 0f
			},
			gclass1360_1 = 
			{
				float_3 = 0f
			}
		};
	}

	// Token: 0x06002725 RID: 10021 RVA: 0x000E2DD8 File Offset: 0x000E0FD8
	private static GStruct84 smethod_2(GStruct84 gstruct84_1, float float_4)
	{
		double num = (double)float_4 * 3.141592653589793 / 180.0;
		float num2 = (float)Math.Cos(num);
		float num3 = (float)Math.Sin(num);
		return new GStruct84(gstruct84_1.X * num2 - gstruct84_1.Y * num3, gstruct84_1.X * num3 + gstruct84_1.Y * num2);
	}

	// Token: 0x06002726 RID: 10022 RVA: 0x000E2E34 File Offset: 0x000E1034
	internal void method_5(GStruct84 gstruct84_1, GStruct84 gstruct84_2, float float_4)
	{
		if (float_4 <= 0f)
		{
			return;
		}
		GStruct84 gstruct;
		if (this.Normalised && this.nullable_1 != null)
		{
			gstruct = Class23.smethod_3(this.nullable_1.Value, gstruct84_2, gstruct84_1, float_4, 45f) * 0.425f;
		}
		else
		{
			gstruct = (gstruct84_1 - gstruct84_2) / float_4 / 2f * 0.85f;
		}
		gstruct = GStruct84.Clamp(gstruct, new GStruct84(-0.5f), new GStruct84(0.5f));
		Class23.Class21 @class = this.list_1[this.int_4];
		this.int_4 = (this.int_4 + 1) % this.list_1.Count;
		@class.gstruct84_0 = gstruct;
		@class.int_0 = GClass1187.int_2;
		@class.gstruct88_0 = Class23.smethod_4(gstruct);
		this.nullable_0 = new GStruct84?(0.1f * gstruct + 0.9f * this.nullable_0.GetValueOrDefault(gstruct));
		this.nullable_1 = new GStruct84?(gstruct84_2);
	}

	// Token: 0x06002727 RID: 10023 RVA: 0x000E2F48 File Offset: 0x000E1148
	private static GStruct84 smethod_3(GStruct84 gstruct84_1, GStruct84 gstruct84_2, GStruct84 gstruct84_3, float float_4, float float_5)
	{
		double num = Math.Atan2((double)(gstruct84_2.Y - gstruct84_3.Y), (double)(gstruct84_3.X - gstruct84_2.X));
		double num2 = Math.Atan2((double)(gstruct84_2.Y - gstruct84_1.Y), (double)(gstruct84_1.X - gstruct84_2.X)) - num;
		float num3 = GStruct84.Distance(gstruct84_3, gstruct84_2) / float_4;
		double num4 = num2 - (double)float_5 * 3.141592653589793 / 180.0;
		return -num3 * new GStruct84((float)Math.Cos(num4), (float)Math.Sin(num4));
	}

	// Token: 0x06002728 RID: 10024 RVA: 0x000E2FD8 File Offset: 0x000E11D8
	private static GStruct88 smethod_4(GStruct84 gstruct84_1)
	{
		float num = gstruct84_1.Length();
		if (num >= 0.425f)
		{
			return Class23.gstruct88_3;
		}
		if (num >= 0.2975f)
		{
			return Class23.gstruct88_2;
		}
		if (num < 0.17f)
		{
			return Class23.gstruct88_0;
		}
		return Class23.gstruct88_1;
	}

	// Token: 0x06002729 RID: 10025 RVA: 0x000E301C File Offset: 0x000E121C
	internal void method_6()
	{
		foreach (Class23.Class21 @class in this.list_1)
		{
			@class.int_0 = int.MinValue;
		}
		this.nullable_0 = null;
		this.nullable_1 = null;
	}

	// Token: 0x0600272A RID: 10026 RVA: 0x000E308C File Offset: 0x000E128C
	internal override void Update()
	{
		if (this.class21_0 == null)
		{
			return;
		}
		GStruct84 pivot = base.Pivot;
		bool bool_ = this.class49_0.method_4("marker_style") == "plus";
		float num = this.class49_0.method_6("marker_size") * 0.625f;
		int num2 = GClass1187.int_2;
		foreach (Class23.Class21 @class in this.list_1)
		{
			int num3 = num2 - @class.int_0;
			if (@class.int_0 != -2147483648 && num3 <= 5100 && num3 >= 0)
			{
				float num4 = (num3 >= 100) ? 1f : (1f - (float)Math.Pow((double)(1f - (float)num3 / 100f), 5.0));
				float float_ = (num3 < 100) ? num4 : (1f - (float)(num3 - 100) / 5000f);
				Class23.smethod_5(@class, pivot + @class.gstruct84_0 * 62.5f, num * num4, bool_, float_);
			}
			else
			{
				@class.gclass1360_0.float_3 = 0f;
				@class.gclass1360_1.float_3 = 0f;
			}
		}
		GStruct84 gstruct84_ = this.nullable_0 ?? GStruct84.Zero;
		this.gstruct84_0 = gstruct84_ + (this.gstruct84_0 - gstruct84_) * (float)Math.Pow(0.9, GClass1187.double_0);
		bool bool_2 = this.class49_0.method_4("average_style") == "plus";
		Class23.smethod_5(this.class21_0, pivot + this.gstruct84_0 * 62.5f, this.class49_0.method_6("average_size") * 0.625f, bool_2, 1f);
	}

	// Token: 0x0600272B RID: 10027 RVA: 0x000E329C File Offset: 0x000E149C
	private static void smethod_5(Class23.Class21 class21_1, GStruct84 gstruct84_1, float float_4, bool bool_1, float float_5)
	{
		float num = (float)((bool_1 ? 0.0 : 45.0) * 3.141592653589793 / 180.0);
		GClass1360[] array = new GClass1360[]
		{
			class21_1.gclass1360_0,
			class21_1.gclass1360_1
		};
		for (int i = 0; i < 2; i++)
		{
			array[i].gstruct84_1 = gstruct84_1;
			array[i].gstruct84_2 = new GStruct84(float_4 * 0.25f, float_4);
			array[i].float_1 = num + (float)((double)i * 3.141592653589793 / 2.0);
			array[i].gstruct88_0 = class21_1.gstruct88_0;
			array[i].float_3 = Math.Max(0f, Math.Min(1f, float_5));
		}
	}

	// Token: 0x04001C13 RID: 7187
	private const float float_0 = 0.625f;

	// Token: 0x04001C14 RID: 7188
	private const float float_1 = 62.5f;

	// Token: 0x04001C15 RID: 7189
	private const float float_2 = 0.85f;

	// Token: 0x04001C16 RID: 7190
	private const float float_3 = 1.25f;

	// Token: 0x04001C17 RID: 7191
	private const int int_0 = 30;

	// Token: 0x04001C18 RID: 7192
	private const int int_1 = 100;

	// Token: 0x04001C19 RID: 7193
	private const int int_2 = 5000;

	// Token: 0x04001C1A RID: 7194
	private const int int_3 = 256;

	// Token: 0x04001C1B RID: 7195
	private static readonly GStruct88 gstruct88_0 = new GStruct88(102, 204, byte.MaxValue);

	// Token: 0x04001C1C RID: 7196
	private static readonly GStruct88 gstruct88_1 = new GStruct88(179, 217, 68);

	// Token: 0x04001C1D RID: 7197
	private static readonly GStruct88 gstruct88_2 = new GStruct88(byte.MaxValue, 204, 34);

	// Token: 0x04001C1E RID: 7198
	private static readonly GStruct88 gstruct88_3 = new GStruct88(237, 17, 33);

	// Token: 0x04001C1F RID: 7199
	private readonly List<Class23.Class21> list_1 = new List<Class23.Class21>();

	// Token: 0x04001C20 RID: 7200
	private Class23.Class21 class21_0;

	// Token: 0x04001C21 RID: 7201
	private GStruct84? nullable_0;

	// Token: 0x04001C22 RID: 7202
	private GStruct84 gstruct84_0;

	// Token: 0x04001C23 RID: 7203
	private GStruct84? nullable_1;

	// Token: 0x04001C24 RID: 7204
	private int int_4;

	// Token: 0x020004FF RID: 1279
	[Attribute2]
	private sealed class Class21
	{
		// Token: 0x04001C25 RID: 7205
		public GClass1360 gclass1360_0;

		// Token: 0x04001C26 RID: 7206
		public GClass1360 gclass1360_1;

		// Token: 0x04001C27 RID: 7207
		public GStruct84 gstruct84_0;

		// Token: 0x04001C28 RID: 7208
		public int int_0 = int.MinValue;

		// Token: 0x04001C29 RID: 7209
		public GStruct88 gstruct88_0;
	}
}
