using System;

// Token: 0x02000837 RID: 2103
public static class GClass1119
{
	// Token: 0x170002C8 RID: 712
	// (get) Token: 0x06003D1A RID: 15642 RVA: 0x0002BC4C File Offset: 0x00029E4C
	public static bool Selected
	{
		get
		{
			GClass1491 gclass1491_ = GClass1486.gclass1491_47;
			return gclass1491_ != null && gclass1491_.method_0();
		}
	}

	// Token: 0x06003D1B RID: 15643 RVA: 0x0002BC5E File Offset: 0x00029E5E
	public static bool smethod_0(GEnum149 genum149_0, GEnum148 genum148_0)
	{
		return genum149_0 == GEnum149.Osu && (genum148_0 & GEnum148.Hidden) != GEnum148.None && GClass1119.Selected;
	}

	// Token: 0x06003D1C RID: 15644 RVA: 0x0002BC6F File Offset: 0x00029E6F
	public static GEnum148 smethod_1(GEnum149 genum149_0, GEnum148 genum148_0)
	{
		if (!GClass1119.smethod_0(genum149_0, genum148_0))
		{
			return genum148_0;
		}
		return genum148_0 & ~GEnum148.Hidden;
	}

	// Token: 0x06003D1D RID: 15645 RVA: 0x0002BC80 File Offset: 0x00029E80
	public static bool smethod_2(GEnum148 genum148_0)
	{
		return (genum148_0 & GEnum148.Hidden) != GEnum148.None && (GClass1187.genum113_1 != GEnum113.Play || GClass567.gclass934_0 == null || !GClass567.gclass934_0.bool_7);
	}
}
