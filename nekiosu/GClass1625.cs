using System;
using System.Collections;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x02000C90 RID: 3216
[ComVisible(false)]
[SuppressUnmanagedCodeSecurity]
public sealed class GClass1625
{
	// Token: 0x0600557F RID: 21887 RVA: 0x00216420 File Offset: 0x00214620
	static GClass1625()
	{
		AssemblyName name = new AssemblyName
		{
			Name = "dynamicBASSNET"
		};
		GClass1625.moduleBuilder_0 = AppDomain.CurrentDomain.DefineDynamicAssembly(name, AssemblyBuilderAccess.Run).DefineDynamicModule("BASSNETdynmod");
		GClass1625.hashtable_0 = new Hashtable();
	}

	// Token: 0x06005580 RID: 21888 RVA: 0x00006D4B File Offset: 0x00004F4B
	private GClass1625()
	{
	}

	// Token: 0x06005581 RID: 21889 RVA: 0x00216470 File Offset: 0x00214670
	public static string smethod_0(GEnum110 genum110_0)
	{
		string text = "???";
		if ((genum110_0 & GEnum110.BASS_CTYPE_STREAM_WAV) > GEnum110.BASS_CTYPE_UNKNOWN)
		{
			genum110_0 = GEnum110.BASS_CTYPE_STREAM_WAV;
		}
		GEnum110 genum = genum110_0;
		if (genum <= GEnum110.BASS_CTYPE_STREAM_FLAC)
		{
			if (genum <= GEnum110.BASS_CTYPE_STREAM_CD)
			{
				string result;
				if (genum <= GEnum110.BASS_CTYPE_MUSIC_MO3)
				{
					if (genum != GEnum110.BASS_CTYPE_SAMPLE)
					{
						if (genum != GEnum110.BASS_CTYPE_RECORD)
						{
							if (genum != GEnum110.BASS_CTYPE_MUSIC_MO3)
							{
								result = text;
							}
							else
							{
								result = "MO3";
							}
						}
						else
						{
							result = "recording";
						}
					}
					else
					{
						result = "sample";
					}
					return result;
				}
				switch (genum)
				{
				case GEnum110.BASS_CTYPE_STREAM:
					result = "custom stream";
					break;
				case GEnum110.BASS_CTYPE_SAMPLE | GEnum110.BASS_CTYPE_STREAM:
					result = text;
					break;
				case GEnum110.BASS_CTYPE_STREAM_OGG:
					result = "OGG";
					break;
				case GEnum110.BASS_CTYPE_STREAM_MP1:
					result = "MP1";
					break;
				case GEnum110.BASS_CTYPE_STREAM_MP2:
					result = "MP2";
					break;
				case GEnum110.BASS_CTYPE_STREAM_MP3:
					result = "MP3";
					break;
				case GEnum110.BASS_CTYPE_STREAM_AIFF:
					result = "AIFF";
					break;
				default:
					if (genum != GEnum110.BASS_CTYPE_STREAM_CD)
					{
						result = text;
					}
					else
					{
						result = "CDA";
					}
					break;
				}
				return result;
			}
			else
			{
				string result;
				if (genum <= GEnum110.BASS_CTYPE_STREAM_WV_LH)
				{
					if (genum != GEnum110.BASS_CTYPE_STREAM_WMA)
					{
						if (genum != GEnum110.BASS_CTYPE_STREAM_WMA_MP3)
						{
							switch (genum)
							{
							case GEnum110.BASS_CTYPE_STREAM_WV:
								result = "Wavpack";
								break;
							case GEnum110.BASS_CTYPE_STREAM_WV_H:
								result = "Wavpack";
								break;
							case GEnum110.BASS_CTYPE_STREAM_WV_L:
								result = "Wavpack";
								break;
							case GEnum110.BASS_CTYPE_STREAM_WV_LH:
								result = "Wavpack";
								break;
							default:
								result = text;
								break;
							}
						}
						else
						{
							result = "MP3";
						}
					}
					else
					{
						result = "WMA";
					}
					return result;
				}
				if (genum != GEnum110.BASS_CTYPE_STREAM_OFR)
				{
					if (genum != GEnum110.BASS_CTYPE_STREAM_APE)
					{
						if (genum != GEnum110.BASS_CTYPE_STREAM_FLAC)
						{
							result = text;
						}
						else
						{
							result = "FLAC";
						}
					}
					else
					{
						result = "APE";
					}
				}
				else
				{
					result = "Optimfrog";
				}
				return result;
			}
		}
		else if (genum <= GEnum110.BASS_CTYPE_STREAM_ALAC)
		{
			string result;
			if (genum <= GEnum110.BASS_CTYPE_STREAM_MP4)
			{
				if (genum != GEnum110.BASS_CTYPE_STREAM_MPC)
				{
					if (genum != GEnum110.BASS_CTYPE_STREAM_AAC)
					{
						if (genum != GEnum110.BASS_CTYPE_STREAM_MP4)
						{
							result = text;
						}
						else
						{
							result = "MP4";
						}
					}
					else
					{
						result = "AAC";
					}
				}
				else
				{
					result = "MPC";
				}
				return result;
			}
			if (genum != GEnum110.BASS_CTYPE_STREAM_SPX)
			{
				if (genum != GEnum110.BASS_CTYPE_STREAM_MIDI)
				{
					if (genum != GEnum110.BASS_CTYPE_STREAM_ALAC)
					{
						result = text;
					}
					else
					{
						result = "ALAC";
					}
				}
				else
				{
					result = "MIDI";
				}
			}
			else
			{
				result = "Speex";
			}
			return result;
		}
		else
		{
			if (genum <= GEnum110.BASS_CTYPE_STREAM_AC3)
			{
				string result;
				if (genum != GEnum110.BASS_CTYPE_STREAM_TTA)
				{
					if (genum != GEnum110.BASS_CTYPE_STREAM_AC3)
					{
						result = text;
					}
					else
					{
						result = "AC3";
					}
				}
				else
				{
					result = "TTA";
				}
				return result;
			}
			switch (genum)
			{
			case GEnum110.BASS_CTYPE_MUSIC_MOD:
				return "MOD";
			case GEnum110.BASS_CTYPE_MUSIC_MTM:
				return "MTM";
			case GEnum110.BASS_CTYPE_MUSIC_S3M:
				return "S3M";
			case GEnum110.BASS_CTYPE_MUSIC_XM:
				return "XM";
			case GEnum110.BASS_CTYPE_MUSIC_IT:
				return "IT";
			default:
				if (genum != GEnum110.BASS_CTYPE_STREAM_WAV)
				{
					switch (genum)
					{
					case GEnum110.BASS_CTYPE_STREAM_WAV_PCM:
					case GEnum110.BASS_CTYPE_STREAM_WAV_FLOAT:
						break;
					case GEnum110.BASS_CTYPE_RECORD | GEnum110.BASS_CTYPE_STREAM | GEnum110.BASS_CTYPE_STREAM_WAV:
						return text;
					default:
						return text;
					}
				}
				return "WAV";
			}
		}
	}

	// Token: 0x06005582 RID: 21890 RVA: 0x002166F8 File Offset: 0x002148F8
	public static string smethod_1(int int_0)
	{
		string text = int_0.ToString();
		string result;
		switch (int_0)
		{
		case 1:
			result = "mono";
			break;
		case 2:
			result = "stereo";
			break;
		case 3:
			result = "2.1";
			break;
		case 4:
			result = "2.2";
			break;
		case 5:
			result = "4.1";
			break;
		case 6:
			result = "5.1";
			break;
		case 7:
			result = "5.2";
			break;
		case 8:
			result = "7.1";
			break;
		default:
			result = text;
			break;
		}
		return result;
	}

	// Token: 0x06005583 RID: 21891 RVA: 0x0003A9ED File Offset: 0x00038BED
	public static void smethod_2(IntPtr intptr_0, IntPtr intptr_1, long long_0)
	{
		GClass1625.CopyMemory(intptr_0, intptr_1, new IntPtr(long_0));
	}

	// Token: 0x06005584 RID: 21892
	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	private static extern void CopyMemory(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2);

	// Token: 0x06005585 RID: 21893 RVA: 0x0003A9FC File Offset: 0x00038BFC
	public static void smethod_3(IntPtr intptr_0, long long_0, byte byte_0)
	{
		GClass1625.FillMemory(intptr_0, new IntPtr(long_0), byte_0);
	}

	// Token: 0x06005586 RID: 21894
	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	private static extern void FillMemory(IntPtr intptr_0, IntPtr intptr_1, byte byte_0);

	// Token: 0x06005587 RID: 21895 RVA: 0x0003AA0B File Offset: 0x00038C0B
	public static void smethod_4(IntPtr intptr_0, IntPtr intptr_1, long long_0)
	{
		GClass1625.MoveMemory(intptr_0, intptr_1, new IntPtr(long_0));
	}

	// Token: 0x06005588 RID: 21896
	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	private static extern void MoveMemory(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2);

	// Token: 0x06005589 RID: 21897 RVA: 0x0003AA1A File Offset: 0x00038C1A
	public static void smethod_5(IntPtr intptr_0, long long_0)
	{
		GClass1625.ZeroMemory(intptr_0, new IntPtr(long_0));
	}

	// Token: 0x0600558A RID: 21898
	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	private static extern void ZeroMemory(IntPtr intptr_0, IntPtr intptr_1);

	// Token: 0x0600558B RID: 21899 RVA: 0x0003AA28 File Offset: 0x00038C28
	public static int smethod_6(int int_0)
	{
		return int_0 >> 16 & 65535;
	}

	// Token: 0x0600558C RID: 21900
	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool FreeLibrary(int int_0);

	// Token: 0x0600558D RID: 21901
	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	public static extern int LoadLibrary([MarshalAs(UnmanagedType.LPTStr)] [In] string string_0);

	// Token: 0x0600558E RID: 21902 RVA: 0x0003AA34 File Offset: 0x00038C34
	public static int smethod_7(int int_0)
	{
		return int_0 & 65535;
	}

	// Token: 0x0600558F RID: 21903 RVA: 0x0003AA3D File Offset: 0x00038C3D
	public static int smethod_8(int int_0, int int_1)
	{
		return int_1 << 16 | (int_0 & 65535);
	}

	// Token: 0x06005590 RID: 21904 RVA: 0x0003AA4B File Offset: 0x00038C4B
	public static double smethod_9(double double_0, double double_1, double double_2)
	{
		return double_0 += (GClass1625.random_0.NextDouble() - GClass1625.random_0.NextDouble()) * double_1 / double_2;
	}

	// Token: 0x0400436E RID: 17262
	private static readonly ModuleBuilder moduleBuilder_0;

	// Token: 0x0400436F RID: 17263
	private static readonly Hashtable hashtable_0;

	// Token: 0x04004370 RID: 17264
	private static Random random_0 = new Random();
}
