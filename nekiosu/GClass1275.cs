using System;

// Token: 0x02000974 RID: 2420
public static class GClass1275
{
	// Token: 0x0600441B RID: 17435 RVA: 0x001BAFB8 File Offset: 0x001B91B8
	internal static void smethod_0(GClass1274 gclass1274_0)
	{
		if (GClass1275.int_0 > 0 && GClass1187.int_2 - GClass1275.int_0 < 10000)
		{
			return;
		}
		GClass1275.int_0 = GClass1187.int_2;
		try
		{
			GClass1479.smethod_3(gclass1274_0.exception_0, gclass1274_0.string_0 ?? string.Empty, GEnum206.Runtime);
		}
		catch
		{
		}
	}

	// Token: 0x040031F3 RID: 12787
	private static int int_0;
}
