using System;
using System.Collections.Generic;

// Token: 0x0200054C RID: 1356
[Attribute2]
internal sealed class Class52
{
	// Token: 0x060029A5 RID: 10661 RVA: 0x000F6FCC File Offset: 0x000F51CC
	internal Class52(Class49 class49_1, bool bool_1)
	{
		this.class49_0 = class49_1;
		this.bool_0 = bool_1;
		this.class49_0.method_2(Class50.smethod_2("expansion", "Expansion mode", "How the icons are spread out.", "auto", new string[]
		{
			"auto",
			"contracted",
			"expanded"
		}, new string[]
		{
			"As osu! (spread out in replays)",
			"Always contracted",
			"Always expanded"
		}));
		this.class49_0.method_2(Class50.smethod_2("direction", "Display direction", "The icons in a row or in a column.", "horizontal", new string[]
		{
			"horizontal",
			"vertical"
		}, new string[]
		{
			"Horizontal",
			"Vertical"
		}));
		this.class49_0.method_2(Class50.smethod_0("extended", "Show extended information", "Whether to show extended information for each mod (a custom speed).", true));
		this.class49_0.method_2(Class50.smethod_0("fade", "Fade out during play", "osu! hides the icons a few seconds into the play.", true)).func_2 = (() => !this.bool_0);
		this.class49_0.action_0 = delegate(string string_0)
		{
			this.Apply();
		};
	}

	// Token: 0x060029A6 RID: 10662 RVA: 0x000F7114 File Offset: 0x000F5314
	internal void method_0(GClass1360 gclass1360_0, GClass1367 gclass1367_0)
	{
		Class52.Class53 @class = new Class52.Class53
		{
			gclass1360_0 = gclass1360_0,
			gclass1367_0 = gclass1367_0
		};
		@class.gclass1413_0 = Class52.smethod_0(gclass1360_0);
		@class.gclass1413_1 = ((gclass1367_0 != null) ? Class52.smethod_0(gclass1367_0) : null);
		this.list_0.Add(@class);
	}

	// Token: 0x060029A7 RID: 10663 RVA: 0x000F7160 File Offset: 0x000F5360
	private static GClass1413 smethod_0(GClass1360 gclass1360_0)
	{
		foreach (GClass1413 gclass in gclass1360_0.list_0)
		{
			if (gclass.genum201_0 == GEnum201.Fade && gclass.float_0 == 1f && gclass.float_1 == 0f)
			{
				gclass.byte_0 = 77;
				return gclass;
			}
		}
		return null;
	}

	// Token: 0x060029A8 RID: 10664 RVA: 0x000F71E4 File Offset: 0x000F53E4
	internal void Apply()
	{
		string a = this.class49_0.method_4("expansion");
		float num = (a == "expanded" || (a == "auto" && this.bool_0)) ? 50f : 10f;
		bool flag = this.class49_0.method_4("direction") == "vertical";
		bool flag2 = this.class49_0.method_5("extended");
		bool bool_ = this.class49_0.method_5("fade");
		for (int i = 0; i < this.list_0.Count; i++)
		{
			Class52.Class53 @class = this.list_0[i];
			GStruct84 gstruct = flag ? new GStruct84(30f, 94f + (float)i * num) : new GStruct84(30f + (float)i * num, 94f);
			@class.gclass1360_0.gstruct84_1 = gstruct;
			@class.gclass1360_0.gstruct84_0 = gstruct;
			Class52.smethod_1(@class.gclass1360_0, @class.gclass1413_0, bool_);
			if (@class.gclass1367_0 != null)
			{
				@class.gclass1367_0.gstruct84_1 = gstruct + new GStruct84(0f, 24f);
				@class.gclass1367_0.gstruct84_0 = @class.gclass1367_0.gstruct84_1;
				Class52.smethod_1(@class.gclass1367_0, @class.gclass1413_1, bool_);
				@class.gclass1367_0.method_8(!flag2);
			}
		}
		this.class49_0.method_17();
	}

	// Token: 0x060029A9 RID: 10665 RVA: 0x000F737C File Offset: 0x000F557C
	private static void smethod_1(GClass1360 gclass1360_0, GClass1413 gclass1413_0, bool bool_1)
	{
		if (gclass1413_0 == null)
		{
			return;
		}
		bool flag = gclass1360_0.list_0.Contains(gclass1413_0);
		if (bool_1 && !flag)
		{
			gclass1360_0.list_0.Add(gclass1413_0);
			gclass1360_0.list_0.Sort();
			return;
		}
		if (!bool_1 && flag)
		{
			gclass1360_0.list_0.Remove(gclass1413_0);
			gclass1360_0.bool_0 = true;
		}
	}

	// Token: 0x04001E3F RID: 7743
	private const float float_0 = 30f;

	// Token: 0x04001E40 RID: 7744
	private const float float_1 = 94f;

	// Token: 0x04001E41 RID: 7745
	private const float float_2 = 24f;

	// Token: 0x04001E42 RID: 7746
	private const byte byte_0 = 77;

	// Token: 0x04001E43 RID: 7747
	private readonly List<Class52.Class53> list_0 = new List<Class52.Class53>();

	// Token: 0x04001E44 RID: 7748
	private readonly Class49 class49_0;

	// Token: 0x04001E45 RID: 7749
	private readonly bool bool_0;

	// Token: 0x0200054D RID: 1357
	[Attribute2]
	private sealed class Class53
	{
		// Token: 0x04001E46 RID: 7750
		public GClass1360 gclass1360_0;

		// Token: 0x04001E47 RID: 7751
		public GClass1367 gclass1367_0;

		// Token: 0x04001E48 RID: 7752
		public GClass1413 gclass1413_0;

		// Token: 0x04001E49 RID: 7753
		public GClass1413 gclass1413_1;
	}
}
