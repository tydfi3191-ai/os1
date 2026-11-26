using System;

// Token: 0x020008AD RID: 2221
public sealed class GClass1209 : GClass1208
{
	// Token: 0x06003F93 RID: 16275 RVA: 0x0002D581 File Offset: 0x0002B781
	public GClass1209(GEnum116 genum116_0, GStruct88 gstruct88_0, EventHandler eventHandler_1 = null) : this(GClass1311.smethod_0(genum116_0), gstruct88_0, eventHandler_1)
	{
		base.method_9(genum116_0.ToString());
	}

	// Token: 0x06003F94 RID: 16276 RVA: 0x0019B67C File Offset: 0x0019987C
	public GClass1209(string string_0, GStruct88 gstruct88_0, EventHandler eventHandler_1 = null)
	{
		base.method_2(new GStruct84(244f, 20f));
		this.gclass1349_0 = new GClass1349(string_0, new GStruct84(0f, 0f), base.method_1(), 1f, gstruct88_0, eventHandler_1, false, false, new float?(12f), true);
		this.gclass1405_0.method_13<GClass1360>(this.gclass1349_0.list_0);
		base.method_9(string_0);
	}

	// Token: 0x06003F95 RID: 16277 RVA: 0x0002D5A4 File Offset: 0x0002B7A4
	public void method_17(string string_0)
	{
		this.gclass1349_0.gclass1367_0.SetText(string_0);
	}

	// Token: 0x06003F96 RID: 16278 RVA: 0x0002D5B7 File Offset: 0x0002B7B7
	internal void method_18(bool bool_2)
	{
		this.gclass1349_0.method_6(bool_2);
	}

	// Token: 0x04002E84 RID: 11908
	private GClass1349 gclass1349_0;
}
