using System;

// Token: 0x02000842 RID: 2114
public static class GClass1122
{
	// Token: 0x170002CE RID: 718
	// (get) Token: 0x06003D63 RID: 15715 RVA: 0x0002BFE9 File Offset: 0x0002A1E9
	public static bool Enabled
	{
		get
		{
			return GClass1122.bool_0;
		}
	}

	// Token: 0x06003D64 RID: 15716 RVA: 0x0002BFF0 File Offset: 0x0002A1F0
	public static void smethod_0(bool bool_1)
	{
		if (GClass1122.bool_0 != bool_1)
		{
			GClass1122.bool_0 = bool_1;
			GClass942.smethod_2();
		}
	}

	// Token: 0x04002D27 RID: 11559
	private static bool bool_0;
}
