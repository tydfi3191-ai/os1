using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x02000C96 RID: 3222
[ComVisible(false)]
[SuppressUnmanagedCodeSecurity]
public sealed class GClass1627
{
	// Token: 0x06005594 RID: 21908
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern void BASS_Apply3D();

	// Token: 0x06005595 RID: 21909
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern double BASS_ChannelBytes2Seconds(int int_1, long long_0);

	// Token: 0x06005596 RID: 21910
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern GEnum286 BASS_ChannelFlags(int int_1, GEnum286 genum286_0, GEnum286 genum286_1);

	// Token: 0x06005597 RID: 21911
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelGet3DAttributes(int int_1, [MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_0, [MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_1, [MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_2, [MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_3, [MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_4, [MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_5);

	// Token: 0x06005598 RID: 21912
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelGet3DAttributes(int int_1, ref GEnum278 genum278_0, ref float float_0, ref float float_1, ref int int_2, ref int int_3, ref int int_4);

	// Token: 0x06005599 RID: 21913
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelGet3DPosition(int int_1, [In] [Out] GClass1616 gclass1616_0, [In] [Out] GClass1616 gclass1616_1, [In] [Out] GClass1616 gclass1616_2);

	// Token: 0x0600559A RID: 21914
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelGetAttribute(int int_1, GEnum280 genum280_0, ref float float_0);

	// Token: 0x0600559B RID: 21915
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_ChannelGetData(int int_1, [In] [Out] byte[] byte_0, int int_2);

	// Token: 0x0600559C RID: 21916
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_ChannelGetData(int int_1, IntPtr intptr_0, int int_2);

	// Token: 0x0600559D RID: 21917
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_ChannelGetData(int int_1, [In] [Out] short[] short_0, int int_2);

	// Token: 0x0600559E RID: 21918
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_ChannelGetData(int int_1, [In] [Out] int[] int_2, int int_3);

	// Token: 0x0600559F RID: 21919
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_ChannelGetData(int int_1, [In] [Out] float[] float_0, int int_2);

	// Token: 0x060055A0 RID: 21920
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_ChannelGetDevice(int int_1);

	// Token: 0x060055A1 RID: 21921 RVA: 0x002167DC File Offset: 0x002149DC
	public static GClass1621 smethod_0(int int_1)
	{
		GClass1621 gclass = new GClass1621();
		if (GClass1627.smethod_1(int_1, gclass))
		{
			return gclass;
		}
		return null;
	}

	// Token: 0x060055A2 RID: 21922 RVA: 0x002167FC File Offset: 0x002149FC
	public static bool smethod_1(int int_1, GClass1621 gclass1621_0)
	{
		bool result;
		if (result = GClass1627.BASS_ChannelGetInfo(int_1, ref gclass1621_0.gstruct183_0))
		{
			gclass1621_0.int_0 = gclass1621_0.gstruct183_0.int_1;
			gclass1621_0.genum110_0 = gclass1621_0.gstruct183_0.genum110_0;
			gclass1621_0.genum286_0 = gclass1621_0.gstruct183_0.genum286_0;
			gclass1621_0.int_1 = gclass1621_0.gstruct183_0.int_0;
			gclass1621_0.int_2 = gclass1621_0.gstruct183_0.int_2;
			gclass1621_0.int_3 = gclass1621_0.gstruct183_0.int_3;
			gclass1621_0.int_4 = gclass1621_0.gstruct183_0.int_4;
			if ((gclass1621_0.genum286_0 & (GEnum286)(-2147483648)) != (GEnum286)0)
			{
				gclass1621_0.string_0 = Marshal.PtrToStringUni(gclass1621_0.gstruct183_0.intptr_0);
				return result;
			}
			gclass1621_0.string_0 = Marshal.PtrToStringAnsi(gclass1621_0.gstruct183_0.intptr_0);
		}
		return result;
	}

	// Token: 0x060055A3 RID: 21923
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool BASS_ChannelGetInfo(int int_1, [In] [Out] ref GStruct183 gstruct183_0);

	// Token: 0x060055A4 RID: 21924 RVA: 0x0003AAAE File Offset: 0x00038CAE
	public static long smethod_2(int int_1)
	{
		return GClass1627.BASS_ChannelGetLength(int_1, (GEnum292)0);
	}

	// Token: 0x060055A5 RID: 21925
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern long BASS_ChannelGetLength(int int_1, GEnum292 genum292_0);

	// Token: 0x060055A6 RID: 21926
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_ChannelGetLevel(int int_1);

	// Token: 0x060055A7 RID: 21927 RVA: 0x002168D0 File Offset: 0x00214AD0
	public static bool smethod_3(int int_1, float[] float_0)
	{
		if (float_0.Length == 0)
		{
			return false;
		}
		Array.Clear(float_0, 0, float_0.Length);
		int num = (int)GClass1627.BASS_ChannelSeconds2Bytes(int_1, 0.02);
		if (num <= 0)
		{
			return false;
		}
		float[] array = new float[num / 4];
		num = GClass1627.BASS_ChannelGetData(int_1, array, num | 1073741824) / 4;
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			float num3 = Math.Abs(array[i]);
			if (num3 > float_0[num2])
			{
				float_0[num2] = num3;
			}
			num2++;
			if (num2 >= float_0.Length)
			{
				num2 = 0;
			}
		}
		return true;
	}

	// Token: 0x060055A8 RID: 21928 RVA: 0x00216950 File Offset: 0x00214B50
	public static string smethod_4(int int_1)
	{
		IntPtr intPtr = GClass1627.BASS_ChannelGetTags(int_1, (GEnum297)65537);
		if (intPtr != IntPtr.Zero)
		{
			return Marshal.PtrToStringAnsi(intPtr);
		}
		return null;
	}

	// Token: 0x060055A9 RID: 21929 RVA: 0x00216980 File Offset: 0x00214B80
	public static string smethod_5(int int_1)
	{
		IntPtr intPtr = GClass1627.BASS_ChannelGetTags(int_1, (GEnum297)65536);
		if (intPtr != IntPtr.Zero)
		{
			return Marshal.PtrToStringAnsi(intPtr);
		}
		return null;
	}

	// Token: 0x060055AA RID: 21930 RVA: 0x0003AAB7 File Offset: 0x00038CB7
	public static long smethod_6(int int_1)
	{
		return GClass1627.BASS_ChannelGetPosition(int_1, (GEnum292)0);
	}

	// Token: 0x060055AB RID: 21931
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern long BASS_ChannelGetPosition(int int_1, GEnum292 genum292_0);

	// Token: 0x060055AC RID: 21932
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern IntPtr BASS_ChannelGetTags(int int_1, GEnum297 genum297_0);

	// Token: 0x060055AD RID: 21933
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern GEnum279 BASS_ChannelIsActive(int int_1);

	// Token: 0x060055AE RID: 21934
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelIsSliding(int int_1, GEnum280 genum280_0);

	// Token: 0x060055AF RID: 21935
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_Channellock(int int_1, [MarshalAs(UnmanagedType.Bool)] bool bool_0);

	// Token: 0x060055B0 RID: 21936
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelPause(int int_1);

	// Token: 0x060055B1 RID: 21937
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelPlay(int int_1, [MarshalAs(UnmanagedType.Bool)] bool bool_0);

	// Token: 0x060055B2 RID: 21938
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelRemoveDSP(int int_1, int int_2);

	// Token: 0x060055B3 RID: 21939
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelRemoveFX(int int_1, int int_2);

	// Token: 0x060055B4 RID: 21940
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelRemoveLink(int int_1, int int_2);

	// Token: 0x060055B5 RID: 21941
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelRemoveSync(int int_1, int int_2);

	// Token: 0x060055B6 RID: 21942
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern long BASS_ChannelSeconds2Bytes(int int_1, double double_0);

	// Token: 0x060055B7 RID: 21943
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelSet3DAttributes(int int_1, GEnum278 genum278_0, float float_0, float float_1, int int_2, int int_3, int int_4);

	// Token: 0x060055B8 RID: 21944
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelSet3DPosition(int int_1, [In] GClass1616 gclass1616_0, [In] GClass1616 gclass1616_1, [In] GClass1616 gclass1616_2);

	// Token: 0x060055B9 RID: 21945
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelSetAttribute(int int_1, GEnum280 genum280_0, float float_0);

	// Token: 0x060055BA RID: 21946
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelSetDevice(int int_1, int int_2);

	// Token: 0x060055BB RID: 21947
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_ChannelSetDSP(int int_1, GDelegate140 gdelegate140_0, IntPtr intptr_0, int int_2);

	// Token: 0x060055BC RID: 21948
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_ChannelSetFX(int int_1, GEnum284 genum284_0, int int_2);

	// Token: 0x060055BD RID: 21949
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelSetLink(int int_1, int int_2);

	// Token: 0x060055BE RID: 21950 RVA: 0x0003AAC0 File Offset: 0x00038CC0
	public static bool smethod_7(int int_1, double double_0)
	{
		return GClass1627.BASS_ChannelSetPosition(int_1, GClass1627.BASS_ChannelSeconds2Bytes(int_1, double_0), (GEnum292)0);
	}

	// Token: 0x060055BF RID: 21951 RVA: 0x0003AAD0 File Offset: 0x00038CD0
	public static bool smethod_8(int int_1, long long_0)
	{
		return GClass1627.BASS_ChannelSetPosition(int_1, long_0, (GEnum292)0);
	}

	// Token: 0x060055C0 RID: 21952 RVA: 0x0003AADA File Offset: 0x00038CDA
	public static bool smethod_9(int int_1, int int_2, int int_3)
	{
		return GClass1627.BASS_ChannelSetPosition(int_1, (long)GClass1625.smethod_8(int_2, int_3), (GEnum292)1);
	}

	// Token: 0x060055C1 RID: 21953
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelSetPosition(int int_1, long long_0, GEnum292 genum292_0);

	// Token: 0x060055C2 RID: 21954
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_ChannelSetSync(int int_1, GEnum296 genum296_0, long long_0, GDelegate150 gdelegate150_0, IntPtr intptr_0);

	// Token: 0x060055C3 RID: 21955
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelSlideAttribute(int int_1, GEnum280 genum280_0, float float_0, int int_2);

	// Token: 0x060055C4 RID: 21956
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelStop(int int_1);

	// Token: 0x060055C5 RID: 21957
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_ChannelUpdate(int int_1, int int_2);

	// Token: 0x060055C6 RID: 21958
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern GEnum111 BASS_ErrorGetCode();

	// Token: 0x060055C7 RID: 21959
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_Free();

	// Token: 0x060055C8 RID: 21960
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool BASS_FXGetParameters(int int_1, [MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_0);

	// Token: 0x060055C9 RID: 21961
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_FXReset(int int_1);

	// Token: 0x060055CA RID: 21962
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool BASS_FXSetParameters(int int_1, [MarshalAs(UnmanagedType.AsAny)] [In] object object_0);

	// Token: 0x060055CB RID: 21963
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_Get3DFactors(ref float float_0, ref float float_1, ref float float_2);

	// Token: 0x060055CC RID: 21964
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_Get3DFactors([MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_0, [MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_1, [MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_2);

	// Token: 0x060055CD RID: 21965
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_Get3DPosition([In] [Out] GClass1616 gclass1616_0, [In] [Out] GClass1616 gclass1616_1, [In] [Out] GClass1616 gclass1616_2, [In] [Out] GClass1616 gclass1616_3);

	// Token: 0x060055CE RID: 21966
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_GetConfig(GEnum281 genum281_0);

	// Token: 0x060055CF RID: 21967
	[DllImport("bass.dll", CharSet = CharSet.Auto, EntryPoint = "BASS_GetConfig")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_GetConfig_1(GEnum281 genum281_0);

	// Token: 0x060055D0 RID: 21968
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern IntPtr BASS_GetConfigPtr(GEnum281 genum281_0);

	// Token: 0x060055D1 RID: 21969
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern float BASS_GetCPU();

	// Token: 0x060055D2 RID: 21970
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_GetDevice();

	// Token: 0x060055D3 RID: 21971 RVA: 0x002169B0 File Offset: 0x00214BB0
	public static GClass1622 smethod_10(int int_1)
	{
		GClass1622 gclass = new GClass1622();
		if (GClass1627.smethod_11(int_1, gclass))
		{
			return gclass;
		}
		return null;
	}

	// Token: 0x060055D4 RID: 21972 RVA: 0x002169D0 File Offset: 0x00214BD0
	public static bool smethod_11(int int_1, GClass1622 gclass1622_0)
	{
		bool flag = GClass1627.BASS_GetDeviceInfo(int_1, ref gclass1622_0.gstruct184_0);
		if (flag)
		{
			gclass1622_0.string_1 = Marshal.PtrToStringAnsi(gclass1622_0.gstruct184_0.intptr_0);
			gclass1622_0.string_0 = Marshal.PtrToStringAnsi(gclass1622_0.gstruct184_0.intptr_1);
			gclass1622_0.genum282_0 = gclass1622_0.gstruct184_0.genum282_0;
		}
		return flag;
	}

	// Token: 0x060055D5 RID: 21973
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool BASS_GetDeviceInfo([In] int int_1, [In] [Out] ref GStruct184 gstruct184_0);

	// Token: 0x060055D6 RID: 21974 RVA: 0x00216A2C File Offset: 0x00214C2C
	public static GClass1622[] smethod_12()
	{
		ArrayList arrayList = new ArrayList();
		int num = 0;
		GClass1622 value;
		while ((value = GClass1627.smethod_10(num)) != null)
		{
			arrayList.Add(value);
			num++;
		}
		return (GClass1622[])arrayList.ToArray(typeof(GClass1622));
	}

	// Token: 0x060055D7 RID: 21975
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern IntPtr BASS_GetDSoundObject(int int_1);

	// Token: 0x060055D8 RID: 21976
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern IntPtr BASS_GetDSoundObject(GEnum283 genum283_0);

	// Token: 0x060055D9 RID: 21977
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_GetEAXParameters([MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_0, [MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_1, [MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_2, [MarshalAs(UnmanagedType.AsAny)] [In] [Out] object object_3);

	// Token: 0x060055DA RID: 21978 RVA: 0x00216A70 File Offset: 0x00214C70
	[return: MarshalAs(UnmanagedType.Bool)]
	public static GClass1626 smethod_13()
	{
		GClass1626 gclass = new GClass1626();
		if (GClass1627.BASS_GetInfo(gclass))
		{
			return gclass;
		}
		return null;
	}

	// Token: 0x060055DB RID: 21979
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_GetInfo([In] [Out] GClass1626 gclass1626_0);

	// Token: 0x060055DC RID: 21980
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_GetVersion();

	// Token: 0x060055DD RID: 21981 RVA: 0x00216A90 File Offset: 0x00214C90
	public static Version smethod_14(int int_1)
	{
		if (int_1 < 1)
		{
			int_1 = 1;
		}
		if (int_1 > 4)
		{
			int_1 = 4;
		}
		int num = GClass1627.BASS_GetVersion();
		Version version = new Version(2, 3);
		Version result;
		switch (int_1)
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

	// Token: 0x060055DE RID: 21982
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern float BASS_GetVolume();

	// Token: 0x060055DF RID: 21983
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_Init(int int_1, int int_2, GEnum289 genum289_0, IntPtr intptr_0, Guid guid_0);

	// Token: 0x060055E0 RID: 21984
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_Init(int int_1, int int_2, GEnum289 genum289_0, IntPtr intptr_0, [MarshalAs(UnmanagedType.AsAny)] [In] object object_0);

	// Token: 0x060055E1 RID: 21985
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_MusicFree(int int_1);

	// Token: 0x060055E2 RID: 21986 RVA: 0x0003AAEB File Offset: 0x00038CEB
	public static int smethod_15(IntPtr intptr_0, long long_0, int int_1, GEnum286 genum286_0, int int_2)
	{
		return GClass1627.BASS_MusicLoad(true, intptr_0, long_0, int_1, genum286_0, int_2);
	}

	// Token: 0x060055E3 RID: 21987 RVA: 0x0003AAF9 File Offset: 0x00038CF9
	public static int smethod_16(string string_4, long long_0, int int_1, GEnum286 genum286_0, int int_2)
	{
		genum286_0 |= (GEnum286)(-2147483648);
		return GClass1627.BASS_MusicLoad_1(false, string_4, long_0, int_1, genum286_0, int_2);
	}

	// Token: 0x060055E4 RID: 21988 RVA: 0x0003AB10 File Offset: 0x00038D10
	public static int smethod_17(byte[] byte_0, long long_0, int int_1, GEnum286 genum286_0, int int_2)
	{
		return GClass1627.BASS_MusicLoad(true, byte_0, long_0, int_1, genum286_0, int_2);
	}

	// Token: 0x060055E5 RID: 21989
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	private static extern int BASS_MusicLoad([MarshalAs(UnmanagedType.Bool)] bool bool_0, IntPtr intptr_0, long long_0, int int_1, GEnum286 genum286_0, int int_2);

	// Token: 0x060055E6 RID: 21990
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	private static extern int BASS_MusicLoad([MarshalAs(UnmanagedType.Bool)] bool bool_0, byte[] byte_0, long long_0, int int_1, GEnum286 genum286_0, int int_2);

	// Token: 0x060055E7 RID: 21991
	[DllImport("bass.dll", CharSet = CharSet.Auto, EntryPoint = "BASS_MusicLoad")]
	private static extern int BASS_MusicLoad_1([MarshalAs(UnmanagedType.Bool)] bool bool_0, [MarshalAs(UnmanagedType.LPWStr)] [In] string string_4, long long_0, int int_1, GEnum286 genum286_0, int int_2);

	// Token: 0x060055E8 RID: 21992
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_Pause();

	// Token: 0x060055E9 RID: 21993
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_PluginFree(int int_1);

	// Token: 0x060055EA RID: 21994
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	private static extern IntPtr BASS_PluginGetInfo(int int_1);

	// Token: 0x060055EB RID: 21995 RVA: 0x0003AB1E File Offset: 0x00038D1E
	public static int smethod_18(string string_4)
	{
		return GClass1627.BASS_PluginLoad(string_4, (GEnum286)(-2147483648));
	}

	// Token: 0x060055EC RID: 21996
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	private static extern int BASS_PluginLoad([MarshalAs(UnmanagedType.LPWStr)] [In] string string_4, GEnum286 genum286_0);

	// Token: 0x060055ED RID: 21997
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_RecordFree();

	// Token: 0x060055EE RID: 21998
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_RecordGetDevice();

	// Token: 0x060055EF RID: 21999 RVA: 0x00216B54 File Offset: 0x00214D54
	public static GClass1622 smethod_19(int int_1)
	{
		GClass1622 gclass = new GClass1622();
		if (GClass1627.smethod_20(int_1, gclass))
		{
			return gclass;
		}
		return null;
	}

	// Token: 0x060055F0 RID: 22000 RVA: 0x00216B74 File Offset: 0x00214D74
	public static bool smethod_20(int int_1, GClass1622 gclass1622_0)
	{
		bool flag = GClass1627.BASS_RecordGetDeviceInfo(int_1, ref gclass1622_0.gstruct184_0);
		if (flag)
		{
			gclass1622_0.string_1 = Marshal.PtrToStringAnsi(gclass1622_0.gstruct184_0.intptr_0);
			gclass1622_0.string_0 = Marshal.PtrToStringAnsi(gclass1622_0.gstruct184_0.intptr_1);
			gclass1622_0.genum282_0 = gclass1622_0.gstruct184_0.genum282_0;
		}
		return flag;
	}

	// Token: 0x060055F1 RID: 22001
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool BASS_RecordGetDeviceInfo([In] int int_1, [In] [Out] ref GStruct184 gstruct184_0);

	// Token: 0x060055F2 RID: 22002 RVA: 0x00216BD0 File Offset: 0x00214DD0
	public static GClass1628 smethod_21()
	{
		GClass1628 gclass = new GClass1628();
		if (GClass1627.BASS_RecordGetInfo(gclass))
		{
			return gclass;
		}
		return null;
	}

	// Token: 0x060055F3 RID: 22003
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_RecordGetInfo([In] [Out] GClass1628 gclass1628_0);

	// Token: 0x060055F4 RID: 22004 RVA: 0x00216BF0 File Offset: 0x00214DF0
	public static GEnum290 smethod_22(int int_1)
	{
		int num = GClass1627.BASS_RecordGetInput_1(int_1, IntPtr.Zero);
		if (num != -1)
		{
			return (GEnum290)(num & 16711680);
		}
		return (GEnum290)0;
	}

	// Token: 0x060055F5 RID: 22005
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_RecordGetInput(int int_1, ref float float_0);

	// Token: 0x060055F6 RID: 22006
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	private static extern IntPtr BASS_RecordGetInputName(int int_1);

	// Token: 0x060055F7 RID: 22007
	[DllImport("bass.dll", CharSet = CharSet.Auto, EntryPoint = "BASS_RecordGetInput")]
	private static extern int BASS_RecordGetInput_1(int int_1, IntPtr intptr_0);

	// Token: 0x060055F8 RID: 22008
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_RecordInit(int int_1);

	// Token: 0x060055F9 RID: 22009
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_RecordSetDevice(int int_1);

	// Token: 0x060055FA RID: 22010
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_RecordSetInput(int int_1, GEnum290 genum290_0, float float_0);

	// Token: 0x060055FB RID: 22011
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_RecordStart(int int_1, int int_2, GEnum286 genum286_0, GDelegate148 gdelegate148_0, IntPtr intptr_0);

	// Token: 0x060055FC RID: 22012 RVA: 0x0003AB2B File Offset: 0x00038D2B
	public static int smethod_23(int int_1, int int_2, GEnum286 genum286_0, int int_3, GDelegate148 gdelegate148_0, IntPtr intptr_0)
	{
		return GClass1627.BASS_RecordStart(int_1, int_2, (GEnum286)GClass1625.smethod_8((int)genum286_0, int_3), gdelegate148_0, intptr_0);
	}

	// Token: 0x060055FD RID: 22013
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_SampleCreate(int int_1, int int_2, int int_3, int int_4, GEnum286 genum286_0);

	// Token: 0x060055FE RID: 22014
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SampleFree(int int_1);

	// Token: 0x060055FF RID: 22015
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_SampleGetChannel(int int_1, [MarshalAs(UnmanagedType.Bool)] bool bool_0);

	// Token: 0x06005600 RID: 22016 RVA: 0x00216C18 File Offset: 0x00214E18
	public static int[] smethod_24(int int_1)
	{
		int[] array = new int[GClass1627.smethod_25(int_1).int_2];
		int num = GClass1627.BASS_SampleGetChannels(int_1, array);
		if (num >= 0)
		{
			int[] array2 = new int[num];
			Array.Copy(array, array2, num);
			return array2;
		}
		return null;
	}

	// Token: 0x06005601 RID: 22017
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_SampleGetChannels(int int_1, int[] int_2);

	// Token: 0x06005602 RID: 22018
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SampleGetData(int int_1, byte[] byte_0);

	// Token: 0x06005603 RID: 22019
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SampleGetData(int int_1, short[] short_0);

	// Token: 0x06005604 RID: 22020
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SampleGetData(int int_1, int[] int_2);

	// Token: 0x06005605 RID: 22021
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SampleGetData(int int_1, float[] float_0);

	// Token: 0x06005606 RID: 22022
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SampleGetData(int int_1, IntPtr intptr_0);

	// Token: 0x06005607 RID: 22023 RVA: 0x00216C54 File Offset: 0x00214E54
	public static GClass1629 smethod_25(int int_1)
	{
		GClass1629 gclass = new GClass1629();
		if (GClass1627.BASS_SampleGetInfo(int_1, gclass))
		{
			return gclass;
		}
		return null;
	}

	// Token: 0x06005608 RID: 22024
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SampleGetInfo(int int_1, [In] [Out] GClass1629 gclass1629_0);

	// Token: 0x06005609 RID: 22025 RVA: 0x0003AB3F File Offset: 0x00038D3F
	public static int smethod_26(byte[] byte_0, long long_0, int int_1, int int_2, GEnum286 genum286_0)
	{
		return GClass1627.BASS_SampleLoad(true, byte_0, long_0, int_1, int_2, genum286_0);
	}

	// Token: 0x0600560A RID: 22026 RVA: 0x0003AB4D File Offset: 0x00038D4D
	public static int smethod_27(IntPtr intptr_0, long long_0, int int_1, int int_2, GEnum286 genum286_0)
	{
		return GClass1627.BASS_SampleLoad(true, intptr_0, long_0, int_1, int_2, genum286_0);
	}

	// Token: 0x0600560B RID: 22027 RVA: 0x0003AB5B File Offset: 0x00038D5B
	public static int smethod_28(string string_4, long long_0, int int_1, int int_2, GEnum286 genum286_0)
	{
		genum286_0 |= (GEnum286)(-2147483648);
		return GClass1627.BASS_SampleLoad_1(false, string_4, long_0, int_1, int_2, genum286_0);
	}

	// Token: 0x0600560C RID: 22028
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	private static extern int BASS_SampleLoad([MarshalAs(UnmanagedType.Bool)] bool bool_0, byte[] byte_0, long long_0, int int_1, int int_2, GEnum286 genum286_0);

	// Token: 0x0600560D RID: 22029
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	private static extern int BASS_SampleLoad([MarshalAs(UnmanagedType.Bool)] bool bool_0, IntPtr intptr_0, long long_0, int int_1, int int_2, GEnum286 genum286_0);

	// Token: 0x0600560E RID: 22030
	[DllImport("bass.dll", CharSet = CharSet.Auto, EntryPoint = "BASS_SampleLoad")]
	private static extern int BASS_SampleLoad_1([MarshalAs(UnmanagedType.Bool)] bool bool_0, [MarshalAs(UnmanagedType.LPWStr)] [In] string string_4, long long_0, int int_1, int int_2, GEnum286 genum286_0);

	// Token: 0x0600560F RID: 22031
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SampleSetData(int int_1, byte[] byte_0);

	// Token: 0x06005610 RID: 22032
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SampleSetData(int int_1, short[] short_0);

	// Token: 0x06005611 RID: 22033
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SampleSetData(int int_1, int[] int_2);

	// Token: 0x06005612 RID: 22034
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SampleSetData(int int_1, float[] float_0);

	// Token: 0x06005613 RID: 22035
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SampleSetData(int int_1, IntPtr intptr_0);

	// Token: 0x06005614 RID: 22036
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SampleSetInfo(int int_1, [In] GClass1629 gclass1629_0);

	// Token: 0x06005615 RID: 22037
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SampleStop(int int_1);

	// Token: 0x06005616 RID: 22038
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_Set3DFactors(float float_0, float float_1, float float_2);

	// Token: 0x06005617 RID: 22039
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_Set3DPosition([In] GClass1616 gclass1616_0, [In] GClass1616 gclass1616_1, [In] GClass1616 gclass1616_2, [In] GClass1616 gclass1616_3);

	// Token: 0x06005618 RID: 22040
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SetConfig(GEnum281 genum281_0, [MarshalAs(UnmanagedType.Bool)] [In] bool bool_0);

	// Token: 0x06005619 RID: 22041
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SetConfig(GEnum281 genum281_0, int int_1);

	// Token: 0x0600561A RID: 22042
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SetConfigPtr(GEnum281 genum281_0, IntPtr intptr_0);

	// Token: 0x0600561B RID: 22043
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SetDevice(int int_1);

	// Token: 0x0600561C RID: 22044
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_SetVolume(float float_0);

	// Token: 0x0600561D RID: 22045
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_Start();

	// Token: 0x0600561E RID: 22046
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_Stop();

	// Token: 0x0600561F RID: 22047
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_StreamCreate(int int_1, int int_2, GEnum286 genum286_0, GDelegate149 gdelegate149_0, IntPtr intptr_0);

	// Token: 0x06005620 RID: 22048 RVA: 0x0003AB73 File Offset: 0x00038D73
	public static int smethod_29(IntPtr intptr_0, long long_0, long long_1, GEnum286 genum286_0)
	{
		return GClass1627.BASS_StreamCreateFile(true, intptr_0, long_0, long_1, genum286_0);
	}

	// Token: 0x06005621 RID: 22049 RVA: 0x0003AB7F File Offset: 0x00038D7F
	public static int smethod_30(string string_4, long long_0, long long_1, GEnum286 genum286_0)
	{
		genum286_0 |= (GEnum286)(-2147483648);
		return GClass1627.BASS_StreamCreateFile_1(false, string_4, long_0, long_1, genum286_0);
	}

	// Token: 0x06005622 RID: 22050
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	private static extern int BASS_StreamCreateFile([MarshalAs(UnmanagedType.Bool)] bool bool_0, IntPtr intptr_0, long long_0, long long_1, GEnum286 genum286_0);

	// Token: 0x06005623 RID: 22051
	[DllImport("bass.dll", CharSet = CharSet.Auto, EntryPoint = "BASS_StreamCreateFile")]
	private static extern int BASS_StreamCreateFile_1([MarshalAs(UnmanagedType.Bool)] bool bool_0, [MarshalAs(UnmanagedType.LPWStr)] [In] string string_4, long long_0, long long_1, GEnum286 genum286_0);

	// Token: 0x06005624 RID: 22052
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_StreamCreateFileUser(GEnum295 genum295_0, GEnum286 genum286_0, GClass1623 gclass1623_0, IntPtr intptr_0);

	// Token: 0x06005625 RID: 22053
	[DllImport("bass.dll", CharSet = CharSet.Auto, EntryPoint = "BASS_StreamCreate")]
	private static extern int BASS_StreamCreate_1(int int_1, int int_2, GEnum286 genum286_0, IntPtr intptr_0, IntPtr intptr_1);

	// Token: 0x06005626 RID: 22054
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_StreamFree(int int_1);

	// Token: 0x06005627 RID: 22055
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern long BASS_StreamGetFilePosition(int int_1, GEnum285 genum285_0);

	// Token: 0x06005628 RID: 22056
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_StreamPutData(int int_1, byte[] byte_0, int int_2);

	// Token: 0x06005629 RID: 22057
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_StreamPutData(int int_1, short[] short_0, int int_2);

	// Token: 0x0600562A RID: 22058
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_StreamPutData(int int_1, float[] float_0, int int_2);

	// Token: 0x0600562B RID: 22059
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_StreamPutData(int int_1, IntPtr intptr_0, int int_2);

	// Token: 0x0600562C RID: 22060
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_StreamPutData(int int_1, int[] int_2, int int_3);

	// Token: 0x0600562D RID: 22061
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_StreamPutFileData(int int_1, byte[] byte_0, int int_2);

	// Token: 0x0600562E RID: 22062
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_StreamPutFileData(int int_1, short[] short_0, int int_2);

	// Token: 0x0600562F RID: 22063
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_StreamPutFileData(int int_1, IntPtr intptr_0, int int_2);

	// Token: 0x06005630 RID: 22064
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_StreamPutFileData(int int_1, int[] int_2, int int_3);

	// Token: 0x06005631 RID: 22065
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	public static extern int BASS_StreamPutFileData(int int_1, float[] float_0, int int_2);

	// Token: 0x06005632 RID: 22066
	[DllImport("bass.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool BASS_Update(int int_1);

	// Token: 0x04004383 RID: 17283
	private static int int_0 = 0;

	// Token: 0x04004384 RID: 17284
	private static string string_0 = "bass.dll";

	// Token: 0x04004385 RID: 17285
	public static string string_1 = "*.mod;*.mo3;*.s3m;*.xm;*.it;*.mtm;*.umx;*.mdz;*.s3z;*.itz;*.xmz";

	// Token: 0x04004386 RID: 17286
	public static string string_2 = "*.mp3;*.ogg;*.wav;*.mp2;*.mp1;*.aiff;*.m2a;*.mpa;*.m1a;*.mpg;*.mpeg;*.aif;*.mp3pro;*.bwf";

	// Token: 0x04004387 RID: 17287
	public static string string_3 = "WAV/AIFF/MP3/MP2/MP1/OGG";
}
