using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x02000B93 RID: 2963
internal static class Class160
{
	// Token: 0x17000315 RID: 789
	// (get) Token: 0x0600512C RID: 20780 RVA: 0x0003852C File Offset: 0x0003672C
	internal static bool IsLowLatency
	{
		get
		{
			return Class160.int_0 != 0;
		}
	}

	// Token: 0x17000316 RID: 790
	// (get) Token: 0x0600512D RID: 20781 RVA: 0x00038536 File Offset: 0x00036736
	internal static int StreamFlags
	{
		get
		{
			if (!Class160.IsLowLatency)
			{
				return 0;
			}
			return 2097152;
		}
	}

	// Token: 0x0600512E RID: 20782 RVA: 0x00207630 File Offset: 0x00205830
	internal static void smethod_0(int int_10)
	{
		if (Class160.IsLowLatency && int_10 != 0)
		{
			bool flag = Class160.Class163.BASS_ChannelSetAttribute(int_10, 65559, 1f);
			if (!Class160.bool_0)
			{
				Class160.bool_0 = true;
				GClass1479.smethod_4("Low latency audio: tempo old position " + (flag ? "on" : ("not available (error " + Class160.Class163.BASS_ErrorGetCode().ToString() + ")")), GEnum206.Runtime, (GEnum245)2);
			}
			return;
		}
	}

	// Token: 0x0600512F RID: 20783 RVA: 0x002076A0 File Offset: 0x002058A0
	internal static void smethod_1(int int_10)
	{
		object obj = Class160.object_0;
		lock (obj)
		{
			if (Class160.int_0 != 0 && int_10 != 0)
			{
				if (Class160.Class163.BASS_Mixer_StreamAddChannel(Class160.int_3, int_10, 8527872))
				{
					Class160.dictionary_0[int_10] = new Class160.Class161();
				}
			}
		}
	}

	// Token: 0x06005130 RID: 20784 RVA: 0x00207708 File Offset: 0x00205908
	internal static void smethod_2(int int_10)
	{
		object obj = Class160.object_0;
		lock (obj)
		{
			Class160.dictionary_0.Remove(int_10);
		}
		Class160.Class163.BASS_StreamFree(int_10);
	}

	// Token: 0x06005131 RID: 20785 RVA: 0x00207754 File Offset: 0x00205954
	internal static int smethod_3(int int_10, bool bool_2)
	{
		object obj = Class160.object_0;
		int result;
		lock (obj)
		{
			if (Class160.int_0 == 0)
			{
				result = Class160.Class163.BASS_SampleGetChannel(int_10, bool_2);
			}
			else
			{
				Class160.Class162 @class = Class160.smethod_13(int_10);
				if (@class != null)
				{
					int num = -1;
					int i = 0;
					while (i < @class.list_0.Count)
					{
						if (Class160.smethod_11(@class.list_0[i]) != 0)
						{
							i++;
						}
						else
						{
							num = i;
							IL_6C:
							if (num < 0 && @class.list_0.Count >= @class.int_2)
							{
								if (bool_2 || (@class.int_1 & 131072) == 0)
								{
									return 0;
								}
								long num2 = -1L;
								for (int j = 0; j < @class.list_0.Count; j++)
								{
									long num3 = Class160.Class163.BASS_ChannelGetPosition(@class.list_0[j], 0);
									if (num3 > num2)
									{
										num2 = num3;
										num = j;
									}
								}
							}
							int num4 = Class160.Class163.BASS_StreamCreateFile(true, @class.intptr_0, 0L, (long)@class.int_0, 2097152 | (@class.int_1 & 260));
							if (num4 == 0)
							{
								return 0;
							}
							Class160.Class163.BASS_ChannelSetAttribute(num4, 1, (float)@class.int_3);
							Class160.Class163.BASS_ChannelSetAttribute(num4, 2, @class.float_0);
							Class160.Class163.BASS_ChannelSetAttribute(num4, 3, @class.float_1);
							if (!Class160.Class163.BASS_Mixer_StreamAddChannel(Class160.int_4, num4, 8527872))
							{
								Class160.Class163.BASS_StreamFree(num4);
								return 0;
							}
							if (num >= 0)
							{
								Class160.smethod_12(@class.list_0[num]);
								@class.list_0[num] = num4;
							}
							else
							{
								@class.list_0.Add(num4);
							}
							Class160.dictionary_0[num4] = new Class160.Class161
							{
								int_0 = int_10
							};
							return num4;
						}
					}
					goto IL_6C;
				}
				result = 0;
			}
		}
		return result;
	}

	// Token: 0x06005132 RID: 20786 RVA: 0x00207948 File Offset: 0x00205B48
	internal static void smethod_4(int int_10)
	{
		object obj = Class160.object_0;
		lock (obj)
		{
			Class160.Class162 @class;
			if (Class160.dictionary_1.TryGetValue(int_10, out @class))
			{
				foreach (int int_11 in @class.list_0)
				{
					Class160.smethod_12(int_11);
				}
				Marshal.FreeHGlobal(@class.intptr_0);
				Class160.dictionary_1.Remove(int_10);
			}
		}
		Class160.Class163.BASS_SampleFree(int_10);
	}

	// Token: 0x06005133 RID: 20787 RVA: 0x002079F0 File Offset: 0x00205BF0
	internal static bool Play(int int_10, bool bool_2)
	{
		object obj = Class160.object_0;
		bool result;
		lock (obj)
		{
			Class160.Class161 @class;
			if (!Class160.dictionary_0.TryGetValue(int_10, out @class))
			{
				result = Class160.Class163.BASS_ChannelPlay(int_10, bool_2);
			}
			else
			{
				if (bool_2 || @class.bool_1 || Class160.Class163.BASS_ChannelIsActive(int_10) == 0)
				{
					Class160.Class163.BASS_Mixer_ChannelSetPosition(int_10, 0L, 65536);
				}
				@class.bool_0 = true;
				@class.bool_1 = false;
				Class160.Class163.BASS_Mixer_ChannelFlags(int_10, 0, 131072);
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06005134 RID: 20788 RVA: 0x00207A88 File Offset: 0x00205C88
	internal static bool Pause(int int_10)
	{
		object obj = Class160.object_0;
		bool result;
		lock (obj)
		{
			Class160.Class161 @class;
			if (!Class160.dictionary_0.TryGetValue(int_10, out @class))
			{
				result = Class160.Class163.BASS_ChannelPause(int_10);
			}
			else if (Class160.smethod_11(int_10) == 0)
			{
				result = false;
			}
			else
			{
				Class160.Class163.BASS_Mixer_ChannelFlags(int_10, 131072, 131072);
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06005135 RID: 20789 RVA: 0x00207AFC File Offset: 0x00205CFC
	internal static bool smethod_5(int int_10)
	{
		object obj = Class160.object_0;
		bool result;
		lock (obj)
		{
			Class160.Class161 @class;
			if (!Class160.dictionary_0.TryGetValue(int_10, out @class))
			{
				result = Class160.Class163.BASS_ChannelStop(int_10);
			}
			else
			{
				@class.bool_1 = true;
				Class160.Class163.BASS_Mixer_ChannelFlags(int_10, 131072, 131072);
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06005136 RID: 20790 RVA: 0x00207B68 File Offset: 0x00205D68
	internal static int smethod_6(int int_10)
	{
		object obj = Class160.object_0;
		int result;
		lock (obj)
		{
			result = Class160.smethod_11(int_10);
		}
		return result;
	}

	// Token: 0x06005137 RID: 20791 RVA: 0x00207BAC File Offset: 0x00205DAC
	internal static long smethod_7(int int_10)
	{
		object obj = Class160.object_0;
		long result;
		lock (obj)
		{
			result = (Class160.dictionary_0.ContainsKey(int_10) ? Class160.Class163.BASS_Mixer_ChannelGetPosition(int_10, 0) : Class160.Class163.BASS_ChannelGetPosition(int_10, 0));
		}
		return result;
	}

	// Token: 0x06005138 RID: 20792 RVA: 0x00207C04 File Offset: 0x00205E04
	internal static bool smethod_8(int int_10, double double_1)
	{
		object obj = Class160.object_0;
		bool result;
		lock (obj)
		{
			long num = Class160.Class163.BASS_ChannelSeconds2Bytes(int_10, double_1);
			Class160.Class161 @class;
			if (!Class160.dictionary_0.TryGetValue(int_10, out @class))
			{
				result = Class160.Class163.BASS_ChannelSetPosition(int_10, num, 0);
			}
			else
			{
				if (Class160.Class163.BASS_ChannelIsActive(int_10) == 0)
				{
					Class160.Class163.BASS_Mixer_ChannelFlags(int_10, 131072, 131072);
				}
				result = Class160.Class163.BASS_Mixer_ChannelSetPosition(int_10, num, 65536);
			}
		}
		return result;
	}

	// Token: 0x06005139 RID: 20793 RVA: 0x00207C8C File Offset: 0x00205E8C
	internal static int smethod_9(int int_10)
	{
		object obj = Class160.object_0;
		int result;
		lock (obj)
		{
			result = (Class160.dictionary_0.ContainsKey(int_10) ? Class160.Class163.BASS_Mixer_ChannelGetLevel(int_10) : Class160.Class163.BASS_ChannelGetLevel(int_10));
		}
		return result;
	}

	// Token: 0x0600513A RID: 20794 RVA: 0x00207CE4 File Offset: 0x00205EE4
	internal static int smethod_10(int int_10, float[] float_0, int int_11)
	{
		object obj = Class160.object_0;
		int result;
		lock (obj)
		{
			result = (Class160.dictionary_0.ContainsKey(int_10) ? Class160.Class163.BASS_Mixer_ChannelGetData(int_10, float_0, int_11) : Class160.Class163.BASS_ChannelGetData(int_10, float_0, int_11));
		}
		return result;
	}

	// Token: 0x0600513B RID: 20795 RVA: 0x00207D40 File Offset: 0x00205F40
	private static int smethod_11(int int_10)
	{
		Class160.Class161 @class;
		if (!Class160.dictionary_0.TryGetValue(int_10, out @class))
		{
			return Class160.Class163.BASS_ChannelIsActive(int_10);
		}
		if (!@class.bool_0 || @class.bool_1)
		{
			return 0;
		}
		int num = Class160.Class163.BASS_ChannelIsActive(int_10);
		if (num == 0)
		{
			return num;
		}
		if ((Class160.Class163.BASS_Mixer_ChannelFlags(int_10, 0, 0) & 131072) == 0)
		{
			return num;
		}
		return 3;
	}

	// Token: 0x0600513C RID: 20796 RVA: 0x00038546 File Offset: 0x00036746
	private static void smethod_12(int int_10)
	{
		Class160.dictionary_0.Remove(int_10);
		Class160.Class163.BASS_StreamFree(int_10);
	}

	// Token: 0x0600513D RID: 20797 RVA: 0x00207D94 File Offset: 0x00205F94
	private static Class160.Class162 smethod_13(int int_10)
	{
		if (int_10 != 0)
		{
			if (int_10 != -1)
			{
				Class160.Class162 @class;
				if (Class160.dictionary_1.TryGetValue(int_10, out @class))
				{
					return @class;
				}
				Class160.Class163.Struct16 @struct = default(Class160.Class163.Struct16);
				if (!Class160.Class163.BASS_SampleGetInfo(int_10, ref @struct) || @struct.int_2 <= 0 || @struct.int_5 <= 0)
				{
					return null;
				}
				bool flag;
				int num = (flag = ((@struct.int_1 & 256) != 0)) ? 32 : (((@struct.int_1 & 1) != 0) ? 8 : 16);
				int num2 = @struct.int_5 * num / 8;
				IntPtr intPtr = Marshal.AllocHGlobal(44 + @struct.int_2);
				byte[] array = new byte[44];
				Class160.smethod_14(array, 0, "RIFF");
				Class160.smethod_15(array, 4, 36 + @struct.int_2);
				Class160.smethod_14(array, 8, "WAVE");
				Class160.smethod_14(array, 12, "fmt ");
				Class160.smethod_15(array, 16, 16);
				Class160.smethod_16(array, 20, flag ? 3 : 1);
				Class160.smethod_16(array, 22, @struct.int_5);
				Class160.smethod_15(array, 24, @struct.int_0);
				Class160.smethod_15(array, 28, @struct.int_0 * num2);
				Class160.smethod_16(array, 32, num2);
				Class160.smethod_16(array, 34, num);
				Class160.smethod_14(array, 36, "data");
				Class160.smethod_15(array, 40, @struct.int_2);
				Marshal.Copy(array, 0, intPtr, 44);
				if (!Class160.Class163.BASS_SampleGetData(int_10, intPtr + 44))
				{
					Marshal.FreeHGlobal(intPtr);
					return null;
				}
				@class = new Class160.Class162
				{
					intptr_0 = intPtr,
					int_0 = 44 + @struct.int_2,
					int_1 = @struct.int_1,
					int_2 = Math.Max(1, @struct.int_3),
					int_3 = @struct.int_0,
					float_0 = @struct.float_0,
					float_1 = @struct.float_1
				};
				Class160.dictionary_1[int_10] = @class;
				return @class;
			}
		}
		return null;
	}

	// Token: 0x0600513E RID: 20798 RVA: 0x00207F78 File Offset: 0x00206178
	private static void smethod_14(byte[] byte_0, int int_10, string string_2)
	{
		for (int i = 0; i < string_2.Length; i++)
		{
			byte_0[int_10 + i] = (byte)string_2[i];
		}
	}

	// Token: 0x0600513F RID: 20799 RVA: 0x0003855B File Offset: 0x0003675B
	private static void smethod_15(byte[] byte_0, int int_10, int int_11)
	{
		byte_0[int_10] = (byte)int_11;
		byte_0[int_10 + 1] = (byte)(int_11 >> 8);
		byte_0[int_10 + 2] = (byte)(int_11 >> 16);
		byte_0[int_10 + 3] = (byte)(int_11 >> 24);
	}

	// Token: 0x06005140 RID: 20800 RVA: 0x0003857F File Offset: 0x0003677F
	private static void smethod_16(byte[] byte_0, int int_10, int int_11)
	{
		byte_0[int_10] = (byte)int_11;
		byte_0[int_10 + 1] = (byte)(int_11 >> 8);
	}

	// Token: 0x17000317 RID: 791
	// (get) Token: 0x06005141 RID: 20801 RVA: 0x0003858F File Offset: 0x0003678F
	// (set) Token: 0x06005142 RID: 20802 RVA: 0x00038596 File Offset: 0x00036796
	internal static string StartError { get; private set; }

	// Token: 0x17000318 RID: 792
	// (get) Token: 0x06005143 RID: 20803 RVA: 0x0003859E File Offset: 0x0003679E
	internal static bool Wanted
	{
		get
		{
			return Class160.bool_1 && GClass1486.gclass1491_134.method_0() && !GClass1486.gclass1491_133.method_0();
		}
	}

	// Token: 0x17000319 RID: 793
	// (get) Token: 0x06005144 RID: 20804 RVA: 0x000385C2 File Offset: 0x000367C2
	internal static bool NeedsRestart
	{
		get
		{
			return GClass1486.gclass1491_134.method_0() != Class160.bool_1;
		}
	}

	// Token: 0x06005145 RID: 20805 RVA: 0x00207FA4 File Offset: 0x002061A4
	internal static void smethod_17()
	{
		if (Class160.Wanted)
		{
			if (Class160.int_6 < 0)
			{
				Class160.int_6 = Class160.Class163.BASS_GetConfig(50);
				Class160.int_7 = Class160.Class163.BASS_GetConfig(70);
			}
			bool flag = Class160.Class163.BASS_SetConfig(50, 1);
			bool flag2 = Class160.Class163.BASS_SetConfig(70, 0);
			GClass1479.smethod_4(string.Format("Low latency audio: device non-stop {0}, device timeout off {1}", flag ? "on" : "not available", flag2 ? "set" : "not available"), GEnum206.Runtime, (GEnum245)2);
			return;
		}
		if (Class160.int_6 >= 0)
		{
			Class160.Class163.BASS_SetConfig(50, Class160.int_6);
			if (Class160.int_7 >= 0)
			{
				Class160.Class163.BASS_SetConfig(70, Class160.int_7);
			}
			Class160.int_6 = -1;
			Class160.int_7 = -1;
		}
	}

	// Token: 0x06005146 RID: 20806 RVA: 0x00208050 File Offset: 0x00206250
	internal static bool Start(string string_2, bool bool_2)
	{
		Class160.StartError = null;
		if (GClass1486.gclass1491_134.method_0() && !Class160.bool_1 && Class160.string_1 != null)
		{
			return Class160.smethod_21("osu!lazer's audio engine could not be loaded: " + Class160.string_1);
		}
		if (!Class160.Wanted)
		{
			return false;
		}
		bool result;
		try
		{
			int num = bool_2 ? -1 : Class160.smethod_26(string_2);
			if (!bool_2 && num < 0)
			{
				result = Class160.smethod_21("the audio device was not found");
			}
			else
			{
				int num2 = (num >= 0) ? num : Class160.smethod_27();
				Class160.Class163.Struct17 @struct;
				if (num2 >= 0 && Class160.Class163.BASS_WASAPI_GetDeviceInfo(num2, out @struct))
				{
					IntPtr value = Class160.smethod_23();
					if (!(value == IntPtr.Zero))
					{
						int num3 = (@struct.int_2 > 0) ? @struct.int_2 : 48000;
						int num4 = (@struct.int_3 > 0) ? @struct.int_3 : 2;
						int num5 = 0;
						int i = 0;
						while (i < 2)
						{
							num5 = Class160.Class163.BASS_Mixer_StreamCreate(num3, num4, 2228480);
							if (num5 == 0)
							{
								return Class160.smethod_21("mixer error " + Class160.Class163.BASS_ErrorGetCode().ToString());
							}
							if (!Class160.Class163.BASS_WASAPI_Init(num, 0, 0, 18, 0f, 1E-45f, value, new IntPtr(num5)))
							{
								int int_ = Class160.Class163.BASS_ErrorGetCode();
								Class160.Class163.BASS_StreamFree(num5);
								return Class160.smethod_21(Class160.smethod_20(int_));
							}
							Class160.Class163.Struct18 struct2;
							Class160.Class163.BASS_WASAPI_GetInfo(out struct2);
							if (struct2.int_1 != num3 || struct2.int_2 != num4)
							{
								Class160.Class163.BASS_WASAPI_Free();
								Class160.Class163.BASS_StreamFree(num5);
								num5 = 0;
								num3 = struct2.int_1;
								num4 = struct2.int_2;
								i++;
							}
							else
							{
								IL_19F:
								if (num5 == 0)
								{
									return Class160.smethod_21("the device's format changed");
								}
								int num6 = Class160.smethod_18(num5);
								int num7 = Class160.smethod_18(num5);
								if (num6 != 0 && num7 != 0 && Class160.smethod_19(Marshal.PtrToStringAnsi(@struct.intptr_0)))
								{
									Class160.int_0 = num5;
									Class160.int_3 = num6;
									Class160.int_4 = num7;
									return true;
								}
								int num8 = Class160.Class163.BASS_ErrorGetCode();
								Class160.Class163.BASS_WASAPI_Free();
								Class160.Class163.BASS_StreamFree(num6);
								Class160.Class163.BASS_StreamFree(num7);
								Class160.Class163.BASS_StreamFree(num5);
								return Class160.smethod_21("WASAPI start error " + num8.ToString());
							}
						}
						goto IL_19F;
					}
					result = Class160.smethod_21("no WASAPI callback");
				}
				else
				{
					result = Class160.smethod_21("no output device");
				}
			}
		}
		catch (Exception ex)
		{
			result = Class160.smethod_21(ex.Message);
		}
		return result;
	}

	// Token: 0x06005147 RID: 20807 RVA: 0x002082D0 File Offset: 0x002064D0
	private static int smethod_18(int int_10)
	{
		int num = Class160.Class163.BASS_Mixer_StreamCreate(44100, 2, 2228224);
		if (num == 0)
		{
			return 0;
		}
		Class160.Class163.BASS_ChannelSetAttribute(num, 13, 0f);
		if (!Class160.Class163.BASS_Mixer_StreamAddChannel(int_10, num, 8396800))
		{
			Class160.Class163.BASS_StreamFree(num);
			return 0;
		}
		return num;
	}

	// Token: 0x06005148 RID: 20808 RVA: 0x0020831C File Offset: 0x0020651C
	private static bool smethod_19(string string_2)
	{
		Class160.int_2 = Class160.Class163.BASS_WASAPI_GetDevice();
		if (!Class160.Class163.BASS_WASAPI_Start())
		{
			return false;
		}
		Class160.Class163.Struct18 @struct;
		Class160.Class163.BASS_WASAPI_GetInfo(out @struct);
		int num = Math.Max(1, @struct.int_1 * @struct.int_2 * 4);
		Class160.int_8 = Math.Max(0, @struct.int_4);
		Class160.int_9 = num;
		GClass1479.smethod_4(string.Format("Low latency audio started: {0}, {1} Hz, {2} channels, buffer {3:0.0} ms, BASS {4:X8}, BASSmix {5:X8}, BASSWASAPI {6:X8}", new object[]
		{
			string_2,
			@struct.int_1,
			@struct.int_2,
			(double)@struct.int_4 * 1000.0 / (double)num,
			Class160.Class163.BASS_GetVersion(),
			Class160.Class163.BASS_Mixer_GetVersion(),
			Class160.Class163.BASS_WASAPI_GetVersion()
		}), GEnum206.Runtime, (GEnum245)2);
		return true;
	}

	// Token: 0x06005149 RID: 20809 RVA: 0x002083EC File Offset: 0x002065EC
	private static string smethod_20(int int_10)
	{
		if (int_10 <= 37)
		{
			if (int_10 == 6)
			{
				return "the device does not take its usual format";
			}
			if (int_10 == 37)
			{
				return "not available on this device";
			}
		}
		else
		{
			if (int_10 == 46)
			{
				return "the device is in use";
			}
			if (int_10 == 5003)
			{
				return "access denied";
			}
		}
		return "WASAPI error " + int_10.ToString();
	}

	// Token: 0x0600514A RID: 20810 RVA: 0x000385D8 File Offset: 0x000367D8
	private static bool smethod_21(string string_2)
	{
		Class160.StartError = string_2;
		GClass1479.smethod_4("Low latency audio could not start: " + string_2, GEnum206.Runtime, (GEnum245)2);
		return false;
	}

	// Token: 0x0600514B RID: 20811 RVA: 0x00208440 File Offset: 0x00206640
	internal static void smethod_22()
	{
		object obj = Class160.object_0;
		lock (obj)
		{
			if (Class160.int_0 != 0)
			{
				try
				{
					Class160.Class163.BASS_WASAPI_Stop(true);
					Class160.Class163.BASS_WASAPI_Free();
				}
				catch (Exception)
				{
				}
				foreach (int num in Class160.dictionary_0.Keys)
				{
					if (Class160.dictionary_0[num].int_0 != 0)
					{
						Class160.Class163.BASS_StreamFree(num);
					}
				}
				Class160.dictionary_0.Clear();
				foreach (Class160.Class162 @class in Class160.dictionary_1.Values)
				{
					Marshal.FreeHGlobal(@class.intptr_0);
				}
				Class160.dictionary_1.Clear();
				Class160.Class163.BASS_StreamFree(Class160.int_3);
				Class160.Class163.BASS_StreamFree(Class160.int_4);
				Class160.Class163.BASS_StreamFree(Class160.int_0);
				Class160.int_3 = 0;
				Class160.int_4 = 0;
				Class160.int_0 = 0;
				Class160.int_2 = -1;
			}
		}
	}

	// Token: 0x0600514C RID: 20812 RVA: 0x002085C4 File Offset: 0x002067C4
	private static IntPtr smethod_23()
	{
		if (Class160.intptr_0 != IntPtr.Zero)
		{
			return Class160.intptr_0;
		}
		IntPtr procAddress = Class160.Class163.GetProcAddress(Class160.Class163.GetModuleHandle("bass.dll"), "BASS_ChannelGetData");
		if (IntPtr.Size != 4 || procAddress == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		byte[] array = new byte[]
		{
			139,
			68,
			36,
			8,
			80,
			139,
			68,
			36,
			8,
			80,
			139,
			68,
			36,
			20,
			80,
			184,
			0,
			0,
			0,
			0,
			byte.MaxValue,
			208,
			194,
			12,
			0
		};
		BitConverter.GetBytes(procAddress.ToInt32()).CopyTo(array, 16);
		IntPtr intPtr = Class160.Class163.VirtualAlloc(IntPtr.Zero, new UIntPtr((uint)array.Length), 12288U, 4U);
		if (intPtr == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		Marshal.Copy(array, 0, intPtr, array.Length);
		uint num;
		if (!Class160.Class163.VirtualProtect(intPtr, new UIntPtr((uint)array.Length), 32U, out num))
		{
			return IntPtr.Zero;
		}
		Class160.Class163.FlushInstructionCache(Class160.Class163.GetCurrentProcess(), intPtr, new UIntPtr((uint)array.Length));
		return Class160.intptr_0 = intPtr;
	}

	// Token: 0x0600514D RID: 20813 RVA: 0x002086B4 File Offset: 0x002068B4
	private static int smethod_24()
	{
		if (Class160.int_2 < 0 || !Class160.Class163.BASS_WASAPI_SetDevice(Class160.int_2))
		{
			return 0;
		}
		int num = Class160.Class163.BASS_WASAPI_GetData(IntPtr.Zero, 0);
		if (num <= 0)
		{
			return 0;
		}
		return num;
	}

	// Token: 0x0600514E RID: 20814 RVA: 0x002086EC File Offset: 0x002068EC
	internal static void smethod_25(double double_1, double double_2, bool bool_2)
	{
		if (Class160.int_0 == 0 || !bool_2 || double_2 <= 0.0)
		{
			Class160.long_0 = -1L;
			return;
		}
		long elapsedMilliseconds = Class160.stopwatch_0.ElapsedMilliseconds;
		if (Class160.long_0 < 0L)
		{
			Class160.long_0 = elapsedMilliseconds;
			Class160.double_0 = double_1;
			return;
		}
		long num = elapsedMilliseconds - Class160.long_0;
		if (num < 5000L)
		{
			return;
		}
		double num2 = (double_1 - Class160.double_0) / double_2;
		double num3 = (double)Class160.smethod_24() * 1000.0 / (double)Class160.int_9;
		GClass1479.smethod_4(string.Format(GClass1187.numberFormatInfo_0, "Low latency audio timing: driver reports {0:0.0} ms waiting, buffer {1:0.0} ms; the song moved {2:0} ms in {3} ms", new object[]
		{
			num3,
			(double)Class160.int_8 * 1000.0 / (double)Class160.int_9,
			num2,
			num
		}), GEnum206.Runtime, (GEnum245)2);
		Class160.long_0 = elapsedMilliseconds;
		Class160.double_0 = double_1;
	}

	// Token: 0x0600514F RID: 20815 RVA: 0x002087E8 File Offset: 0x002069E8
	private static int smethod_26(string string_2)
	{
		if (string.IsNullOrEmpty(string_2))
		{
			return -1;
		}
		int num = 0;
		Class160.Class163.Struct17 @struct;
		while (num < 4096 && Class160.Class163.BASS_WASAPI_GetDeviceInfo(num, out @struct))
		{
			if ((@struct.int_1 & 24) == 0 && (@struct.int_1 & 1) != 0 && Marshal.PtrToStringAnsi(@struct.intptr_1) == string_2)
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	// Token: 0x06005150 RID: 20816 RVA: 0x00208848 File Offset: 0x00206A48
	private static int smethod_27()
	{
		int num = 0;
		Class160.Class163.Struct17 @struct;
		while (num < 4096 && Class160.Class163.BASS_WASAPI_GetDeviceInfo(num, out @struct))
		{
			if ((@struct.int_1 & 24) == 0 && (@struct.int_1 & 3) == 3)
			{
				return num;
			}
			num++;
		}
		return -1;
	}

	// Token: 0x1700031A RID: 794
	// (get) Token: 0x06005151 RID: 20817 RVA: 0x000385F3 File Offset: 0x000367F3
	internal static bool LazerEngineLoaded
	{
		get
		{
			return Class160.bool_1;
		}
	}

	// Token: 0x06005152 RID: 20818 RVA: 0x0020888C File Offset: 0x00206A8C
	internal static void smethod_28()
	{
		if (Class160.bool_1)
		{
			return;
		}
		try
		{
			if (Class160.Class163.GetModuleHandle("bass.dll") != IntPtr.Zero)
			{
				Class160.string_1 = "osu!'s BASS was loaded first";
			}
			else
			{
				Class160.bool_1 = Class160.smethod_29();
			}
		}
		catch (Exception ex)
		{
			Class160.string_1 = ex.Message;
		}
	}

	// Token: 0x06005153 RID: 20819 RVA: 0x002088EC File Offset: 0x00206AEC
	private static bool smethod_29()
	{
		string text = Path.Combine(GClass515.DataDirectory ?? AppDomain.CurrentDomain.BaseDirectory, "native");
		Directory.CreateDirectory(text);
		string[] array = Class160.string_0;
		int i = 0;
		while (i < array.Length)
		{
			string text2 = array[i];
			byte[] array2;
			using (Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("nekiosu.native." + text2))
			{
				if (manifestResourceStream == null)
				{
					Class160.string_1 = text2 + " is missing";
					return false;
				}
				array2 = new byte[manifestResourceStream.Length];
				int num;
				for (int j = 0; j < array2.Length; j += num)
				{
					num = manifestResourceStream.Read(array2, j, array2.Length - j);
					if (num <= 0)
					{
						break;
					}
				}
				goto IL_EE;
			}
			goto IL_B9;
			IL_D2:
			string path;
			if (!(Class160.Class163.LoadLibrary(path) == IntPtr.Zero))
			{
				i++;
				continue;
			}
			Class160.string_1 = text2 + " could not be loaded (error " + Marshal.GetLastWin32Error().ToString() + ")";
			return false;
			IL_B9:
			if (Class160.smethod_30(File.ReadAllBytes(path), array2))
			{
				goto IL_D2;
			}
			IL_C9:
			File.WriteAllBytes(path, array2);
			goto IL_D2;
			IL_EE:
			path = Path.Combine(text, text2);
			if (File.Exists(path))
			{
				goto IL_B9;
			}
			goto IL_C9;
		}
		return true;
	}

	// Token: 0x06005154 RID: 20820 RVA: 0x00208A34 File Offset: 0x00206C34
	private static bool smethod_30(byte[] byte_0, byte[] byte_1)
	{
		if (byte_0.Length != byte_1.Length)
		{
			return false;
		}
		for (int i = 0; i < byte_0.Length; i++)
		{
			if (byte_0[i] != byte_1[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04003DC8 RID: 15816
	private static readonly object object_0 = new object();

	// Token: 0x04003DC9 RID: 15817
	private static int int_0;

	// Token: 0x04003DCA RID: 15818
	private static readonly Dictionary<int, Class160.Class161> dictionary_0 = new Dictionary<int, Class160.Class161>();

	// Token: 0x04003DCB RID: 15819
	private static readonly Dictionary<int, Class160.Class162> dictionary_1 = new Dictionary<int, Class160.Class162>();

	// Token: 0x04003DCC RID: 15820
	private const int int_1 = 65559;

	// Token: 0x04003DCD RID: 15821
	private static bool bool_0;

	// Token: 0x04003DCE RID: 15822
	private static readonly string[] string_0 = new string[]
	{
		"bass.dll",
		"bass_fx.dll",
		"bassmix.dll",
		"basswasapi.dll"
	};

	// Token: 0x04003DCF RID: 15823
	private static bool bool_1;

	// Token: 0x04003DD0 RID: 15824
	private static int int_2 = -1;

	// Token: 0x04003DD1 RID: 15825
	private static int int_3;

	// Token: 0x04003DD2 RID: 15826
	private static int int_4;

	// Token: 0x04003DD3 RID: 15827
	private const int int_5 = 44100;

	// Token: 0x04003DD5 RID: 15829
	private static int int_6 = -1;

	// Token: 0x04003DD6 RID: 15830
	private static int int_7 = -1;

	// Token: 0x04003DD7 RID: 15831
	private static IntPtr intptr_0;

	// Token: 0x04003DD8 RID: 15832
	private static int int_8;

	// Token: 0x04003DD9 RID: 15833
	private static int int_9 = 1;

	// Token: 0x04003DDA RID: 15834
	private static readonly Stopwatch stopwatch_0 = Stopwatch.StartNew();

	// Token: 0x04003DDB RID: 15835
	private static long long_0 = -1L;

	// Token: 0x04003DDC RID: 15836
	private static double double_0;

	// Token: 0x04003DDD RID: 15837
	private static string string_1;

	// Token: 0x02000B94 RID: 2964
	private sealed class Class161
	{
		// Token: 0x04003DDE RID: 15838
		public int int_0;

		// Token: 0x04003DDF RID: 15839
		public bool bool_0;

		// Token: 0x04003DE0 RID: 15840
		public bool bool_1;
	}

	// Token: 0x02000B95 RID: 2965
	private sealed class Class162
	{
		// Token: 0x04003DE1 RID: 15841
		public IntPtr intptr_0;

		// Token: 0x04003DE2 RID: 15842
		public int int_0;

		// Token: 0x04003DE3 RID: 15843
		public int int_1;

		// Token: 0x04003DE4 RID: 15844
		public int int_2;

		// Token: 0x04003DE5 RID: 15845
		public int int_3;

		// Token: 0x04003DE6 RID: 15846
		public float float_0;

		// Token: 0x04003DE7 RID: 15847
		public float float_1;

		// Token: 0x04003DE8 RID: 15848
		public readonly List<int> list_0 = new List<int>();
	}

	// Token: 0x02000B96 RID: 2966
	[SuppressUnmanagedCodeSecurity]
	private static class Class163
	{
		// Token: 0x06005158 RID: 20824
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern IntPtr LoadLibrary(string string_0);

		// Token: 0x06005159 RID: 20825
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		public static extern IntPtr GetModuleHandle(string string_0);

		// Token: 0x0600515A RID: 20826
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Ansi)]
		public static extern IntPtr GetProcAddress(IntPtr intptr_0, string string_0);

		// Token: 0x0600515B RID: 20827
		[DllImport("kernel32.dll")]
		public static extern IntPtr VirtualAlloc(IntPtr intptr_0, UIntPtr uintptr_0, uint uint_3, uint uint_4);

		// Token: 0x0600515C RID: 20828
		[DllImport("kernel32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool VirtualProtect(IntPtr intptr_0, UIntPtr uintptr_0, uint uint_3, out uint uint_4);

		// Token: 0x0600515D RID: 20829
		[DllImport("kernel32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool FlushInstructionCache(IntPtr intptr_0, IntPtr intptr_1, UIntPtr uintptr_0);

		// Token: 0x0600515E RID: 20830
		[DllImport("kernel32.dll")]
		public static extern IntPtr GetCurrentProcess();

		// Token: 0x0600515F RID: 20831
		[DllImport("bass.dll")]
		public static extern int BASS_GetVersion();

		// Token: 0x06005160 RID: 20832
		[DllImport("bass.dll")]
		public static extern int BASS_ErrorGetCode();

		// Token: 0x06005161 RID: 20833
		[DllImport("bass.dll")]
		public static extern int BASS_GetConfig(int int_26);

		// Token: 0x06005162 RID: 20834
		[DllImport("bass.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_SetConfig(int int_26, int int_27);

		// Token: 0x06005163 RID: 20835
		[DllImport("bass.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_SampleGetInfo(int int_26, ref Class160.Class163.Struct16 struct16_0);

		// Token: 0x06005164 RID: 20836
		[DllImport("bass.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_SampleGetData(int int_26, IntPtr intptr_0);

		// Token: 0x06005165 RID: 20837
		[DllImport("bass.dll")]
		public static extern int BASS_SampleGetChannel(int int_26, [MarshalAs(UnmanagedType.Bool)] bool bool_0);

		// Token: 0x06005166 RID: 20838
		[DllImport("bass.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_SampleFree(int int_26);

		// Token: 0x06005167 RID: 20839
		[DllImport("bass.dll")]
		public static extern int BASS_StreamCreateFile([MarshalAs(UnmanagedType.Bool)] bool bool_0, IntPtr intptr_0, long long_0, long long_1, int int_26);

		// Token: 0x06005168 RID: 20840
		[DllImport("bass.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_StreamFree(int int_26);

		// Token: 0x06005169 RID: 20841
		[DllImport("bass.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_ChannelPlay(int int_26, [MarshalAs(UnmanagedType.Bool)] bool bool_0);

		// Token: 0x0600516A RID: 20842
		[DllImport("bass.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_ChannelPause(int int_26);

		// Token: 0x0600516B RID: 20843
		[DllImport("bass.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_ChannelStop(int int_26);

		// Token: 0x0600516C RID: 20844
		[DllImport("bass.dll")]
		public static extern int BASS_ChannelIsActive(int int_26);

		// Token: 0x0600516D RID: 20845
		[DllImport("bass.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_ChannelSetAttribute(int int_26, int int_27, float float_0);

		// Token: 0x0600516E RID: 20846
		[DllImport("bass.dll")]
		public static extern long BASS_ChannelGetPosition(int int_26, int int_27);

		// Token: 0x0600516F RID: 20847
		[DllImport("bass.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_ChannelSetPosition(int int_26, long long_0, int int_27);

		// Token: 0x06005170 RID: 20848
		[DllImport("bass.dll")]
		public static extern long BASS_ChannelSeconds2Bytes(int int_26, double double_0);

		// Token: 0x06005171 RID: 20849
		[DllImport("bass.dll")]
		public static extern int BASS_ChannelGetLevel(int int_26);

		// Token: 0x06005172 RID: 20850
		[DllImport("bass.dll")]
		public static extern int BASS_ChannelGetData(int int_26, [In] [Out] float[] float_0, int int_27);

		// Token: 0x06005173 RID: 20851
		[DllImport("bassmix.dll")]
		public static extern int BASS_Mixer_GetVersion();

		// Token: 0x06005174 RID: 20852
		[DllImport("bassmix.dll")]
		public static extern int BASS_Mixer_StreamCreate(int int_26, int int_27, int int_28);

		// Token: 0x06005175 RID: 20853
		[DllImport("bassmix.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_Mixer_StreamAddChannel(int int_26, int int_27, int int_28);

		// Token: 0x06005176 RID: 20854
		[DllImport("bassmix.dll")]
		public static extern int BASS_Mixer_ChannelFlags(int int_26, int int_27, int int_28);

		// Token: 0x06005177 RID: 20855
		[DllImport("bassmix.dll")]
		public static extern long BASS_Mixer_ChannelGetPosition(int int_26, int int_27);

		// Token: 0x06005178 RID: 20856
		[DllImport("bassmix.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_Mixer_ChannelSetPosition(int int_26, long long_0, int int_27);

		// Token: 0x06005179 RID: 20857
		[DllImport("bassmix.dll")]
		public static extern int BASS_Mixer_ChannelGetLevel(int int_26);

		// Token: 0x0600517A RID: 20858
		[DllImport("bassmix.dll")]
		public static extern int BASS_Mixer_ChannelGetData(int int_26, [In] [Out] float[] float_0, int int_27);

		// Token: 0x0600517B RID: 20859
		[DllImport("basswasapi.dll")]
		public static extern int BASS_WASAPI_GetVersion();

		// Token: 0x0600517C RID: 20860
		[DllImport("basswasapi.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_WASAPI_GetDeviceInfo(int int_26, out Class160.Class163.Struct17 struct17_0);

		// Token: 0x0600517D RID: 20861
		[DllImport("basswasapi.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_WASAPI_Init(int int_26, int int_27, int int_28, int int_29, float float_0, float float_1, IntPtr intptr_0, IntPtr intptr_1);

		// Token: 0x0600517E RID: 20862
		[DllImport("basswasapi.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_WASAPI_Free();

		// Token: 0x0600517F RID: 20863
		[DllImport("basswasapi.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_WASAPI_Start();

		// Token: 0x06005180 RID: 20864
		[DllImport("basswasapi.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_WASAPI_Stop([MarshalAs(UnmanagedType.Bool)] bool bool_0);

		// Token: 0x06005181 RID: 20865
		[DllImport("basswasapi.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_WASAPI_IsStarted();

		// Token: 0x06005182 RID: 20866
		[DllImport("basswasapi.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_WASAPI_GetInfo(out Class160.Class163.Struct18 struct18_0);

		// Token: 0x06005183 RID: 20867
		[DllImport("basswasapi.dll")]
		public static extern int BASS_WASAPI_GetDevice();

		// Token: 0x06005184 RID: 20868
		[DllImport("basswasapi.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool BASS_WASAPI_SetDevice(int int_26);

		// Token: 0x06005185 RID: 20869
		[DllImport("basswasapi.dll")]
		public static extern int BASS_WASAPI_GetData(IntPtr intptr_0, int int_26);

		// Token: 0x04003DE9 RID: 15849
		public const int int_0 = 4;

		// Token: 0x04003DEA RID: 15850
		public const int int_1 = 1;

		// Token: 0x04003DEB RID: 15851
		public const int int_2 = 256;

		// Token: 0x04003DEC RID: 15852
		public const int int_3 = 131072;

		// Token: 0x04003DED RID: 15853
		public const int int_4 = 2097152;

		// Token: 0x04003DEE RID: 15854
		public const int int_5 = 131072;

		// Token: 0x04003DEF RID: 15855
		public const int int_6 = 8192;

		// Token: 0x04003DF0 RID: 15856
		public const int int_7 = 131072;

		// Token: 0x04003DF1 RID: 15857
		public const int int_8 = 8388608;

		// Token: 0x04003DF2 RID: 15858
		public const int int_9 = 0;

		// Token: 0x04003DF3 RID: 15859
		public const int int_10 = 65536;

		// Token: 0x04003DF4 RID: 15860
		public const int int_11 = 0;

		// Token: 0x04003DF5 RID: 15861
		public const int int_12 = 3;

		// Token: 0x04003DF6 RID: 15862
		public const int int_13 = 0;

		// Token: 0x04003DF7 RID: 15863
		public const int int_14 = 2;

		// Token: 0x04003DF8 RID: 15864
		public const int int_15 = 3;

		// Token: 0x04003DF9 RID: 15865
		public const int int_16 = 1;

		// Token: 0x04003DFA RID: 15866
		public const int int_17 = 13;

		// Token: 0x04003DFB RID: 15867
		public const int int_18 = 50;

		// Token: 0x04003DFC RID: 15868
		public const int int_19 = 70;

		// Token: 0x04003DFD RID: 15869
		public const int int_20 = 2;

		// Token: 0x04003DFE RID: 15870
		public const int int_21 = 16;

		// Token: 0x04003DFF RID: 15871
		public const int int_22 = 1;

		// Token: 0x04003E00 RID: 15872
		public const int int_23 = 2;

		// Token: 0x04003E01 RID: 15873
		public const int int_24 = 8;

		// Token: 0x04003E02 RID: 15874
		public const int int_25 = 16;

		// Token: 0x04003E03 RID: 15875
		public const uint uint_0 = 12288U;

		// Token: 0x04003E04 RID: 15876
		public const uint uint_1 = 4U;

		// Token: 0x04003E05 RID: 15877
		public const uint uint_2 = 32U;

		// Token: 0x02000B97 RID: 2967
		public struct Struct16
		{
			// Token: 0x04003E06 RID: 15878
			public int int_0;

			// Token: 0x04003E07 RID: 15879
			public float float_0;

			// Token: 0x04003E08 RID: 15880
			public float float_1;

			// Token: 0x04003E09 RID: 15881
			public int int_1;

			// Token: 0x04003E0A RID: 15882
			public int int_2;

			// Token: 0x04003E0B RID: 15883
			public int int_3;

			// Token: 0x04003E0C RID: 15884
			public int int_4;

			// Token: 0x04003E0D RID: 15885
			public int int_5;

			// Token: 0x04003E0E RID: 15886
			public int int_6;

			// Token: 0x04003E0F RID: 15887
			public int int_7;

			// Token: 0x04003E10 RID: 15888
			public float float_2;

			// Token: 0x04003E11 RID: 15889
			public float float_3;

			// Token: 0x04003E12 RID: 15890
			public int int_8;

			// Token: 0x04003E13 RID: 15891
			public int int_9;

			// Token: 0x04003E14 RID: 15892
			public float float_4;

			// Token: 0x04003E15 RID: 15893
			public int int_10;

			// Token: 0x04003E16 RID: 15894
			public int int_11;
		}

		// Token: 0x02000B98 RID: 2968
		public struct Struct17
		{
			// Token: 0x04003E17 RID: 15895
			public IntPtr intptr_0;

			// Token: 0x04003E18 RID: 15896
			public IntPtr intptr_1;

			// Token: 0x04003E19 RID: 15897
			public int int_0;

			// Token: 0x04003E1A RID: 15898
			public int int_1;

			// Token: 0x04003E1B RID: 15899
			public float float_0;

			// Token: 0x04003E1C RID: 15900
			public float float_1;

			// Token: 0x04003E1D RID: 15901
			public int int_2;

			// Token: 0x04003E1E RID: 15902
			public int int_3;
		}

		// Token: 0x02000B99 RID: 2969
		public struct Struct18
		{
			// Token: 0x04003E1F RID: 15903
			public int int_0;

			// Token: 0x04003E20 RID: 15904
			public int int_1;

			// Token: 0x04003E21 RID: 15905
			public int int_2;

			// Token: 0x04003E22 RID: 15906
			public int int_3;

			// Token: 0x04003E23 RID: 15907
			public int int_4;

			// Token: 0x04003E24 RID: 15908
			public float float_0;

			// Token: 0x04003E25 RID: 15909
			public float float_1;

			// Token: 0x04003E26 RID: 15910
			public float float_2;
		}
	}
}
