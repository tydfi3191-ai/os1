using System;
using System.Runtime.InteropServices;

// Token: 0x020001D8 RID: 472
public sealed class GClass249
{
	// Token: 0x06000F05 RID: 3845 RVA: 0x0006276C File Offset: 0x0006096C
	internal static uint ComputeStringHash(string string_0)
	{
		uint num = 0U;
		if (string_0 != null)
		{
			num = 2166136261U;
			for (int i = 0; i < string_0.Length; i++)
			{
				num = ((uint)string_0[i] ^ num) * 16777619U;
			}
		}
		return num;
	}

	// Token: 0x0400074A RID: 1866
	internal static readonly GClass249.GStruct39 _recoveredType10374602;

	// Token: 0x0400074B RID: 1867
	internal static readonly GClass249.GStruct35 _recoveredType10334603;

	// Token: 0x0400074C RID: 1868
	internal static readonly GClass249.GStruct37 _recoveredType10354604;

	// Token: 0x0400074D RID: 1869
	internal static readonly GClass249.GStruct38 _recoveredType10364605;

	// Token: 0x0400074E RID: 1870
	internal static readonly GClass249.GStruct36 _recoveredType10344606;

	// Token: 0x0400074F RID: 1871
	internal static readonly GClass249.GStruct37 _recoveredType10354607;

	// Token: 0x020001D9 RID: 473
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 28)]
	public struct GStruct35
	{
	}

	// Token: 0x020001DA RID: 474
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 6)]
	public struct GStruct36
	{
	}

	// Token: 0x020001DB RID: 475
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 52)]
	public struct GStruct37
	{
	}

	// Token: 0x020001DC RID: 476
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 36)]
	public struct GStruct38
	{
	}

	// Token: 0x020001DD RID: 477
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 10)]
	public struct GStruct39
	{
	}
}
