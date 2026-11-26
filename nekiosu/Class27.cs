using System;

// Token: 0x02000509 RID: 1289
[Attribute2]
internal sealed class Class27 : Class22
{
	// Token: 0x0600277F RID: 10111 RVA: 0x000E53DC File Offset: 0x000E35DC
	internal Class27(Class34 class34_1, Class49 class49_1) : base(class34_1, class49_1)
	{
		class49_1.bool_5 = true;
		class49_1.bool_6 = true;
		class49_1.method_2(Class50.smethod_1("width", "Width", "In game units (the screen is 480 high).", 250f, 1f, 2000f, 1f, "0.##"));
		class49_1.method_2(Class50.smethod_1("height", "Height", "In game units (the screen is 480 high).", 50f, 1f, 2000f, 1f, "0.##"));
		class49_1.method_2(Class50.smethod_1("corner_radius", "Corner radius", "How rounded the corners should be.", 0.25f, 0f, 0.5f, 0.01f, "0.##")).bool_0 = true;
	}

	// Token: 0x06002780 RID: 10112 RVA: 0x000E54A0 File Offset: 0x000E36A0
	internal override void Build()
	{
		this.string_0 = null;
		this.gclass1360_0 = base.method_0<GClass1360>(new GClass1360(null, (GEnum196)6, GEnum275.Centre, (GEnum263)0, base.Pivot, 0.9f, true, GStruct88.White, null), true);
		this.gclass1360_0.bool_15 = false;
		this.method_3();
	}

	// Token: 0x06002781 RID: 10113 RVA: 0x000E54F0 File Offset: 0x000E36F0
	private void method_3()
	{
		float num = GClass1187.gclass1433_0.method_2();
		float num2 = Math.Max(0.05f, this.class49_0.float_0);
		int num3 = (int)Math.Round((double)(this.class49_0.method_6("width") * num * num2));
		int num4 = (int)Math.Round((double)(this.class49_0.method_6("height") * num * num2));
		float float_ = this.class49_0.method_6("corner_radius");
		string a = string.Concat(new string[]
		{
			num3.ToString(),
			"x",
			num4.ToString(),
			"/",
			float_.ToString()
		});
		if (a == this.string_0)
		{
			return;
		}
		this.string_0 = a;
		GClass1380 gclass = this.gclass1380_0;
		this.gclass1380_0 = Class51.smethod_1(num3, num4, float_);
		this.gclass1360_0.SetTexture(this.gclass1380_0);
		this.gclass1360_0.float_2 = 1f;
		this.gclass1360_0.float_8 = num2;
		this.gclass1360_0.gstruct84_2 = new GStruct84(this.class49_0.method_6("width") * num * num2 / (float)Math.Max(1, num3), this.class49_0.method_6("height") * num * num2 / (float)Math.Max(1, num4));
		if (gclass != null)
		{
			gclass.Dispose();
		}
		this.class49_0.method_17();
	}

	// Token: 0x06002782 RID: 10114 RVA: 0x0001EB42 File Offset: 0x0001CD42
	internal override void Update()
	{
		if (this.gclass1360_0 != null)
		{
			this.method_3();
		}
	}

	// Token: 0x06002783 RID: 10115 RVA: 0x0001EB52 File Offset: 0x0001CD52
	protected override void OnSettingChanged(string string_1)
	{
		if (this.gclass1360_0 != null && (string_1 == "width" || string_1 == "height" || string_1 == "corner_radius"))
		{
			this.method_3();
			return;
		}
		base.OnSettingChanged(string_1);
	}

	// Token: 0x06002784 RID: 10116 RVA: 0x0001EB91 File Offset: 0x0001CD91
	public override void Dispose()
	{
		base.Dispose();
		GClass1380 gclass = this.gclass1380_0;
		if (gclass != null)
		{
			gclass.Dispose();
		}
		this.gclass1380_0 = null;
	}

	// Token: 0x04001C81 RID: 7297
	private GClass1360 gclass1360_0;

	// Token: 0x04001C82 RID: 7298
	private GClass1380 gclass1380_0;

	// Token: 0x04001C83 RID: 7299
	private string string_0;
}
