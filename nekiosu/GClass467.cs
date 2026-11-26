using System;
using System.Runtime.InteropServices;

// Token: 0x0200035C RID: 860
public sealed class GClass467
{
	// Token: 0x06001A86 RID: 6790 RVA: 0x0006276C File Offset: 0x0006096C
	internal static uint Method0301(string string_0)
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

	// Token: 0x04000CA3 RID: 3235
	internal static readonly GClass467.GStruct72 _recoveredType00740109;

	// Token: 0x04000CA4 RID: 3236
	internal static readonly GClass467.GStruct74 _recoveredType00760110;

	// Token: 0x04000CA5 RID: 3237
	internal static readonly GClass467.GStruct72 _recoveredType00740111;

	// Token: 0x04000CA6 RID: 3238
	internal static readonly GClass467.GStruct68 _recoveredType00700112;

	// Token: 0x04000CA7 RID: 3239
	internal static readonly GClass467.GStruct63 _recoveredType00650113;

	// Token: 0x04000CA8 RID: 3240
	internal static readonly GClass467.GStruct68 _recoveredType00700114;

	// Token: 0x04000CA9 RID: 3241
	internal static readonly GClass467.GStruct70 _recoveredType00720115;

	// Token: 0x04000CAA RID: 3242
	internal static readonly GClass467.GStruct59 _recoveredType00610116;

	// Token: 0x04000CAB RID: 3243
	internal static readonly GClass467.GStruct69 _recoveredType00710117;

	// Token: 0x04000CAC RID: 3244
	internal static readonly GClass467.GStruct65 _recoveredType00670118;

	// Token: 0x04000CAD RID: 3245
	internal static readonly GClass467.GStruct69 _recoveredType00710119;

	// Token: 0x04000CAE RID: 3246
	internal static readonly GClass467.GStruct57 _recoveredType00590120;

	// Token: 0x04000CAF RID: 3247
	internal static readonly GClass467.GStruct67 _recoveredType00690121;

	// Token: 0x04000CB0 RID: 3248
	internal static readonly GClass467.GStruct69 _recoveredType00710122;

	// Token: 0x04000CB1 RID: 3249
	internal static readonly GClass467.GStruct67 _recoveredType00690123;

	// Token: 0x04000CB2 RID: 3250
	internal static readonly GClass467.GStruct59 _recoveredType00610124;

	// Token: 0x04000CB3 RID: 3251
	internal static readonly GClass467.GStruct68 _recoveredType00700125;

	// Token: 0x04000CB4 RID: 3252
	internal static readonly GClass467.GStruct58 _recoveredType00600126;

	// Token: 0x04000CB5 RID: 3253
	internal static readonly GClass467.GStruct76 _recoveredType00780127;

	// Token: 0x04000CB6 RID: 3254
	internal static readonly GClass467.GStruct75 _recoveredType00770128;

	// Token: 0x04000CB7 RID: 3255
	internal static readonly GClass467.GStruct68 _recoveredType00700129;

	// Token: 0x04000CB8 RID: 3256
	internal static readonly GClass467.GStruct71 _recoveredType00730130;

	// Token: 0x04000CB9 RID: 3257
	internal static readonly GClass467.GStruct65 _recoveredType00670131;

	// Token: 0x04000CBA RID: 3258
	internal static readonly GClass467.GStruct68 _recoveredType00700132;

	// Token: 0x04000CBB RID: 3259
	internal static readonly GClass467.GStruct66 _recoveredType00680133;

	// Token: 0x04000CBC RID: 3260
	internal static readonly GClass467.GStruct58 _recoveredType00600134;

	// Token: 0x04000CBD RID: 3261
	internal static readonly GClass467.GStruct58 _recoveredType00600135;

	// Token: 0x04000CBE RID: 3262
	internal static readonly GClass467.GStruct73 _recoveredType00750136;

	// Token: 0x04000CBF RID: 3263
	internal static readonly GClass467.GStruct65 _recoveredType00670137;

	// Token: 0x04000CC0 RID: 3264
	internal static readonly GClass467.GStruct68 _recoveredType00700138;

	// Token: 0x04000CC1 RID: 3265
	internal static readonly GClass467.GStruct60 _recoveredType00620139;

	// Token: 0x04000CC2 RID: 3266
	internal static readonly GClass467.GStruct71 _recoveredType00730140;

	// Token: 0x04000CC3 RID: 3267
	internal static readonly GClass467.GStruct58 _recoveredType00600141;

	// Token: 0x04000CC4 RID: 3268
	internal static readonly GClass467.GStruct64 _recoveredType00660142;

	// Token: 0x04000CC5 RID: 3269
	internal static readonly GClass467.GStruct61 _recoveredType00630143;

	// Token: 0x04000CC6 RID: 3270
	internal static readonly GClass467.GStruct58 _recoveredType00600144;

	// Token: 0x04000CC7 RID: 3271
	internal static readonly GClass467.GStruct69 _recoveredType00710145;

	// Token: 0x04000CC8 RID: 3272
	internal static readonly GClass467.GStruct59 _recoveredType00610146;

	// Token: 0x04000CC9 RID: 3273
	internal static readonly GClass467.GStruct62 _recoveredType00640147;

	// Token: 0x04000CCA RID: 3274
	internal static readonly GClass467.GStruct65 _recoveredType00670148;

	// Token: 0x0200035D RID: 861
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 384)]
	public struct GStruct57
	{
	}

	// Token: 0x0200035E RID: 862
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 40)]
	public struct GStruct58
	{
	}

	// Token: 0x0200035F RID: 863
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 116)]
	public struct GStruct59
	{
	}

	// Token: 0x02000360 RID: 864
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 256)]
	public struct GStruct60
	{
	}

	// Token: 0x02000361 RID: 865
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 32)]
	public struct GStruct61
	{
	}

	// Token: 0x02000362 RID: 866
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 2048)]
	public struct GStruct62
	{
	}

	// Token: 0x02000363 RID: 867
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 1152)]
	public struct GStruct63
	{
	}

	// Token: 0x02000364 RID: 868
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 68)]
	public struct GStruct64
	{
	}

	// Token: 0x02000365 RID: 869
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 120)]
	public struct GStruct65
	{
	}

	// Token: 0x02000366 RID: 870
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 3)]
	public struct GStruct66
	{
	}

	// Token: 0x02000367 RID: 871
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 124)]
	public struct GStruct67
	{
	}

	// Token: 0x02000368 RID: 872
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 9)]
	public struct GStruct68
	{
	}

	// Token: 0x02000369 RID: 873
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 12)]
	public struct GStruct69
	{
	}

	// Token: 0x0200036A RID: 874
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 512)]
	public struct GStruct70
	{
	}

	// Token: 0x0200036B RID: 875
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 76)]
	public struct GStruct71
	{
	}

	// Token: 0x0200036C RID: 876
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 1024)]
	public struct GStruct72
	{
	}

	// Token: 0x0200036D RID: 877
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 16)]
	public struct GStruct73
	{
	}

	// Token: 0x0200036E RID: 878
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 19)]
	public struct GStruct74
	{
	}

	// Token: 0x0200036F RID: 879
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 56)]
	public struct GStruct75
	{
	}

	// Token: 0x02000370 RID: 880
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 6144)]
	public struct GStruct76
	{
	}
}
