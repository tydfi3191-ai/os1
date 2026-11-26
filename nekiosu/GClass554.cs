using System;

// Token: 0x02000913 RID: 2323
public sealed class GClass554 : GClass539
{
	// Token: 0x06004228 RID: 16936 RVA: 0x001AB134 File Offset: 0x001A9334
	internal GClass554(string string_1, EventHandler eventHandler_3, EventHandler eventHandler_4 = null, bool bool_5 = true) : base(string_1, bool_5)
	{
		this.gclass1405_0.bool_15 = true;
		base.method_6(GClass1311.smethod_0(GEnum116.General_Confirm), GStruct88.YellowGreen, eventHandler_3, true, false, true);
		base.method_6(GClass1311.smethod_0(GEnum116.General_Cancel), GStruct88.OrangeRed, eventHandler_4, true, false, true);
	}
}
