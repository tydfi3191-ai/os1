using System;

// Token: 0x02000B13 RID: 2835
public sealed class GClass1458 : GClass1457
{
	// Token: 0x06004EC1 RID: 20161 RVA: 0x001F9624 File Offset: 0x001F7824
	internal GClass1458(GStruct84 gstruct84_0, float float_0, bool bool_1, bool bool_2) : base(null, null, gstruct84_0, float_0, bool_1, bool_2, new GClass1413(GStruct88.LightGray, GStruct88.White, 0, 200), 1f)
	{
		this.gclass1360_0.SetTexture(GClass1422.smethod_1("selection-tab-add", (GEnum199)1, null));
		this.gclass1360_0.gstruct88_0 = GStruct88.LightGray;
		this.gclass1360_0.gstruct84_5 = new GStruct84(70f, 12f);
		this.gclass1360_0.bool_1 = true;
		this.gclass1360_0.method_2(new EventHandler(base.method_1));
	}

	// Token: 0x06004EC2 RID: 20162 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool IsSelectable()
	{
		return false;
	}
}
