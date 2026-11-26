using System;

// Token: 0x020006C0 RID: 1728
[Attribute2]
public static class GClass941
{
	// Token: 0x06003381 RID: 13185 RVA: 0x00153728 File Offset: 0x00151928
	internal static GClass934 Create(GEnum149 genum149_0, string string_0, GClass1051 gclass1051_0, bool bool_0)
	{
		GClass934 gclass;
		switch (genum149_0)
		{
		case GEnum149.Taiko:
			gclass = new GClass935(gclass1051_0, string_0);
			break;
		case GEnum149.CatchTheBeat:
			gclass = new GClass938(gclass1051_0, string_0);
			break;
		case GEnum149.OsuMania:
			gclass = new GClass937(gclass1051_0, string_0);
			break;
		default:
			gclass = ((!GClass567.smethod_2()) ? new GClass934(gclass1051_0, string_0) : new GClass936(gclass1051_0, string_0));
			break;
		}
		GClass934 gclass2 = gclass;
		if (bool_0)
		{
			GClass941.smethod_1(gclass2);
		}
		return gclass2;
	}

	// Token: 0x06003382 RID: 13186 RVA: 0x0015378C File Offset: 0x0015198C
	public static GClass934 Create(GEnum149 genum149_0, GStruct116 gstruct116_0, string string_0)
	{
		GClass934 gclass;
		switch (genum149_0)
		{
		case GEnum149.Taiko:
			gclass = new GClass935(gstruct116_0, string_0);
			break;
		case GEnum149.CatchTheBeat:
			gclass = new GClass938(gstruct116_0, string_0);
			break;
		case GEnum149.OsuMania:
			gclass = new GClass937(gstruct116_0, string_0);
			break;
		default:
			gclass = new GClass934(gstruct116_0, string_0);
			break;
		}
		GClass934 gclass2 = gclass;
		if (gstruct116_0.bool_2)
		{
			GClass941.smethod_1(gclass2);
		}
		return gclass2;
	}

	// Token: 0x06003383 RID: 13187 RVA: 0x001537E4 File Offset: 0x001519E4
	public static GClass934 smethod_0(GEnum149 genum149_0, string string_0, GClass1051 gclass1051_0)
	{
		GClass934 result;
		switch (genum149_0)
		{
		case GEnum149.Taiko:
			result = new GClass935(string_0, gclass1051_0);
			break;
		case GEnum149.CatchTheBeat:
			result = new GClass938(string_0, gclass1051_0);
			break;
		case GEnum149.OsuMania:
			result = new GClass937(string_0, gclass1051_0);
			break;
		default:
			result = new GClass934(string_0, gclass1051_0);
			break;
		}
		return result;
	}

	// Token: 0x06003384 RID: 13188 RVA: 0x0015382C File Offset: 0x00151A2C
	private static void smethod_1(GClass934 gclass934_0)
	{
		switch (gclass934_0.genum149_0)
		{
		case GEnum149.Osu:
			gclass934_0.gclass1040_0 = new GClass1042(gclass934_0);
			return;
		case GEnum149.Taiko:
			gclass934_0.gclass1040_0 = new GClass1041(gclass934_0);
			return;
		case GEnum149.CatchTheBeat:
			gclass934_0.gclass1040_0 = new GClass1044(gclass934_0);
			return;
		case GEnum149.OsuMania:
			gclass934_0.gclass1040_0 = new GClass1043(gclass934_0);
			return;
		default:
			return;
		}
	}
}
