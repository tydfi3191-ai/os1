using System;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x02000C8F RID: 3215
[SuppressUnmanagedCodeSecurity]
[ComVisible(false)]
public sealed class GClass1624
{
	// Token: 0x0600556B RID: 21867 RVA: 0x00006D4B File Offset: 0x00004F4B
	private GClass1624()
	{
	}

	// Token: 0x0600556C RID: 21868
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_FX_BPM_BeatCallbackReset(int int_0);

	// Token: 0x0600556D RID: 21869
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_FX_BPM_BeatCallbackSet(int int_0, GDelegate145 gdelegate145_0, IntPtr intptr_0);

	// Token: 0x0600556E RID: 21870
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_FX_BPM_BeatDecodeGet(int int_0, double double_0, double double_1, GEnum287 genum287_0, GDelegate145 gdelegate145_0, IntPtr intptr_0);

	// Token: 0x0600556F RID: 21871
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_FX_BPM_BeatFree(int int_0);

	// Token: 0x06005570 RID: 21872
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_FX_BPM_BeatGetParameters(int int_0, ref float float_0, ref float float_1, ref float float_2);

	// Token: 0x06005571 RID: 21873
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_FX_BPM_BeatGetParameters(int int_0, [MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_0, [MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_1, [MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_2);

	// Token: 0x06005572 RID: 21874
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_FX_BPM_BeatSetParameters(int int_0, float float_0, float float_1, float float_2);

	// Token: 0x06005573 RID: 21875
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_FX_BPM_CallbackReset(int int_0);

	// Token: 0x06005574 RID: 21876
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_FX_BPM_CallbackSet(int int_0, GDelegate146 gdelegate146_0, double double_0, int int_1, GEnum287 genum287_0, IntPtr intptr_0);

	// Token: 0x06005575 RID: 21877
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	public static extern float BASS_FX_BPM_DecodeGet(int int_0, double double_0, double double_1, int int_1, GEnum287 genum287_0, GDelegate147 gdelegate147_0);

	// Token: 0x06005576 RID: 21878
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_FX_BPM_Free(int int_0);

	// Token: 0x06005577 RID: 21879
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	public static extern float BASS_FX_BPM_Translate(int int_0, float float_0, GEnum288 genum288_0);

	// Token: 0x06005578 RID: 21880
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_FX_GetVersion();

	// Token: 0x06005579 RID: 21881 RVA: 0x0021635C File Offset: 0x0021455C
	public static Version smethod_0(int int_0)
	{
		if (int_0 < 1)
		{
			int_0 = 1;
		}
		if (int_0 > 4)
		{
			int_0 = 4;
		}
		int num = GClass1624.BASS_FX_GetVersion();
		Version version = new Version(2, 3);
		Version result;
		switch (int_0)
		{
		case 1:
			result = new Version(num >> 24 & 255, 0);
			break;
		case 2:
			result = new Version(num >> 24 & 255, num >> 16 & 255);
			break;
		case 3:
			result = new Version(num >> 24 & 255, num >> 16 & 255, num >> 8 & 255);
			break;
		case 4:
			result = new Version(num >> 24 & 255, num >> 16 & 255, num >> 8 & 255, num & 255);
			break;
		default:
			result = version;
			break;
		}
		return result;
	}

	// Token: 0x0600557A RID: 21882
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_FX_ReverseCreate(int int_0, float float_0, GEnum286 genum286_0);

	// Token: 0x0600557B RID: 21883
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_FX_ReverseGetSource(int int_0);

	// Token: 0x0600557C RID: 21884
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_FX_TempoCreate(int int_0, GEnum286 genum286_0);

	// Token: 0x0600557D RID: 21885
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	public static extern float BASS_FX_TempoGetRateRatio(int int_0);

	// Token: 0x0600557E RID: 21886
	[DllImport("bass_fx.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_FX_TempoGetSource(int int_0);
}
