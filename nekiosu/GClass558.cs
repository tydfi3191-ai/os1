using System;

// Token: 0x02000968 RID: 2408
public sealed class GClass558 : GClass539
{
	// Token: 0x060043D9 RID: 17369 RVA: 0x001B98F4 File Offset: 0x001B7AF4
	internal GClass558(GClass934 gclass934_1) : base(GClass1311.smethod_0(GEnum116.ScoreDialog_ScoreManagement), false)
	{
		this.gclass934_0 = gclass934_1;
		if (!this.gclass934_0.bool_0)
		{
			base.method_6(GClass1311.smethod_0(GEnum116.ScoreDialog_DeleteScore), GStruct88.YellowGreen, new EventHandler(this.method_11), true, false, true);
			base.method_6(GClass1311.smethod_0(GEnum116.ScoreDialog_ExportReplay), GStruct88.LightBlue, delegate(object sender, EventArgs e)
			{
				this.gclass934_0.method_26();
				GClass928.smethod_19(this.gclass934_0, true);
			}, true, false, true);
		}
		base.method_6("Use these mods", GStruct88.Orange, delegate(object sender, EventArgs e)
		{
			GEnum148 genum148_ = GClass942.genum148_0;
			GClass942.smethod_5(this.gclass934_0);
			GClass565 gclass = GClass1187.gclass563_0 as GClass565;
			if (gclass == null)
			{
				return;
			}
			gclass.method_45(genum148_);
		}, true, false, true);
		base.method_6(GClass1311.smethod_0(GEnum116.General_Close), GStruct88.Gray, null, true, false, true);
	}

	// Token: 0x060043DA RID: 17370 RVA: 0x000308EE File Offset: 0x0002EAEE
	private void method_11(object sender, EventArgs e)
	{
		GClass928.smethod_21(GClass1507.smethod_4().string_8, this.gclass934_0.method_3(), false);
		if (GClass1187.gclass563_0 is GClass565)
		{
			((GClass565)GClass1187.gclass563_0).method_47(false);
		}
	}

	// Token: 0x040031C0 RID: 12736
	private GClass934 gclass934_0;
}
