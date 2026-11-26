using System;

// Token: 0x020000AF RID: 175
public static class GClass71
{
	// Token: 0x06000462 RID: 1122 RVA: 0x000084CA File Offset: 0x000066CA
	internal static bool IsEndToken(GEnum108 genum108_0)
	{
		return genum108_0 - GEnum108.EndObject <= 2;
	}

	// Token: 0x06000463 RID: 1123 RVA: 0x000084D6 File Offset: 0x000066D6
	internal static bool IsStartToken(GEnum108 genum108_0)
	{
		return genum108_0 - GEnum108.StartObject <= 2;
	}

	// Token: 0x06000464 RID: 1124 RVA: 0x000084E1 File Offset: 0x000066E1
	internal static bool IsPrimitiveToken(GEnum108 genum108_0)
	{
		return genum108_0 - GEnum108.Integer <= 5 || genum108_0 - GEnum108.Date <= 1;
	}
}
