using System;

// Token: 0x0200093C RID: 2364
internal sealed class Class14 : GClass539
{
	// Token: 0x06004305 RID: 17157 RVA: 0x001B1810 File Offset: 0x001AFA10
	internal Class14() : base("Extra mods", true)
	{
		float num = (float)GClass1187.gclass1433_0.method_0() / 2f - 230f;
		float num2 = this.float_0 - 20f;
		this.method_11("Random", GClass1486.gclass1491_9, num, num2);
		this.method_11("Mirror", GClass1486.gclass1491_10, num + 240f, num2);
		num2 += 24f;
		this.method_11("Difficulty Adjust", GClass1486.gclass1491_11, num, num2);
		this.method_11("No Notelock", GClass1486.gclass1491_12, num + 240f, num2);
		num2 += 24f;
		this.method_11("Alternate", GClass1486.gclass1491_13, num, num2);
		this.method_11("Single Tap", GClass1486.gclass1491_14, num + 240f, num2);
		num2 += 24f;
		this.method_11("Custom rate", GClass1486.gclass1491_15, num, num2);
		this.method_11("Practice", GClass1486.gclass1491_16, num + 240f, num2);
		this.float_0 = num2 + 40f;
		base.method_6("Back", GStruct88.Gray, delegate(object sender, EventArgs e)
		{
			GClass1187.smethod_10(new Class16());
		}, true, false, true);
	}

	// Token: 0x06004306 RID: 17158 RVA: 0x001B1950 File Offset: 0x001AFB50
	private void method_11(string string_1, GClass1491 gclass1491_0, float float_1, float float_2)
	{
		GClass1352 gclass = new GClass1352(string_1, 0.8f, new GStruct84(float_1, float_2), 0.94f, gclass1491_0.method_0(), 0f);
		gclass.method_8(delegate(object object_0, bool bool_0)
		{
			gclass1491_0.method_1(bool_0);
		});
		this.gclass1405_0.method_13<GClass1360>(gclass.list_0);
	}
}
