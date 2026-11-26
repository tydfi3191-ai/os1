using System;

// Token: 0x02000C05 RID: 3077
public static class GClass1575
{
	// Token: 0x060053C8 RID: 21448 RVA: 0x00039DEA File Offset: 0x00037FEA
	public static GClass1585 smethod_0()
	{
		return new GClass1586(GClass1575.smethod_4("osu_beatmap"), "osu! Beatmap");
	}

	// Token: 0x060053C9 RID: 21449 RVA: 0x00039E00 File Offset: 0x00038000
	public static GClass1585 smethod_1()
	{
		return new GClass1586(GClass1575.smethod_4("osu_replay"), "osu! Replay");
	}

	// Token: 0x060053CA RID: 21450 RVA: 0x00039E16 File Offset: 0x00038016
	public static GClass1585 smethod_2()
	{
		return new GClass1586(GClass1575.smethod_4("osu_skin"), "osu! Skin");
	}

	// Token: 0x060053CB RID: 21451 RVA: 0x00039E2C File Offset: 0x0003802C
	public static GClass1585 smethod_3()
	{
		return new GClass1586(GClass1575.smethod_4("osu_protocol"), "osu!");
	}

	// Token: 0x060053CC RID: 21452 RVA: 0x00039E42 File Offset: 0x00038042
	private static string smethod_4(string string_0)
	{
		return "osu.Game.Resources.Localisation.WindowsAssociationManager:" + string_0;
	}
}
