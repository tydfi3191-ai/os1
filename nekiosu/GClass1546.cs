using System;
using System.Runtime.InteropServices;

// Token: 0x02000BC9 RID: 3017
public sealed class GClass1546
{
	// Token: 0x060052F5 RID: 21237 RVA: 0x0006276C File Offset: 0x0006096C
	internal static uint smethod_0(string string_0)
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

	// Token: 0x04003F1A RID: 16154
	internal static readonly int int_0;

	// Token: 0x04003F1B RID: 16155
	internal static readonly long long_0;

	// Token: 0x04003F1C RID: 16156
	internal static readonly int int_1;

	// Token: 0x04003F1D RID: 16157
	internal static readonly long long_1;

	// Token: 0x02000BCA RID: 3018
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 20)]
	public struct GStruct147
	{
	}

	// Token: 0x02000BCB RID: 3019
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 40)]
	public struct GStruct148
	{
	}

	// Token: 0x02000BCC RID: 3020
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 88)]
	public struct GStruct149
	{
	}

	// Token: 0x02000BCD RID: 3021
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 72)]
	public struct GStruct150
	{
	}

	// Token: 0x02000BCE RID: 3022
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 60)]
	public struct GStruct151
	{
	}

	// Token: 0x02000BCF RID: 3023
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 24)]
	public struct GStruct152
	{
	}

	// Token: 0x02000BD0 RID: 3024
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 264)]
	public struct GStruct153
	{
	}

	// Token: 0x02000BD1 RID: 3025
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 984)]
	public struct GStruct154
	{
	}

	// Token: 0x02000BD2 RID: 3026
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 16)]
	public struct GStruct155
	{
	}
}
