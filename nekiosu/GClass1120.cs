using System;

// Token: 0x02000838 RID: 2104
public static class GClass1120
{
	// Token: 0x170002C9 RID: 713
	// (get) Token: 0x06003D1E RID: 15646 RVA: 0x0002BCA7 File Offset: 0x00029EA7
	public static bool Enabled
	{
		get
		{
			return GClass1120.bool_0;
		}
	}

	// Token: 0x06003D1F RID: 15647 RVA: 0x0002BCAE File Offset: 0x00029EAE
	public static void smethod_0(bool bool_1)
	{
		if (GClass1120.bool_0 != bool_1)
		{
			GClass1120.bool_0 = bool_1;
			GClass942.smethod_2();
		}
	}

	// Token: 0x06003D20 RID: 15648 RVA: 0x0002B8DB File Offset: 0x00029ADB
	public static bool smethod_1(GEnum149 genum149_0)
	{
		return genum149_0 == GEnum149.Osu;
	}

	// Token: 0x06003D21 RID: 15649 RVA: 0x0002BCC3 File Offset: 0x00029EC3
	public static bool smethod_2(GEnum149 genum149_0)
	{
		return GClass1120.bool_0 && GClass1120.smethod_1(genum149_0);
	}

	// Token: 0x04002D0B RID: 11531
	private static bool bool_0;
}
