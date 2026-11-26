using System;
using System.Runtime.InteropServices;
using OpenTK.Graphics.ES20;

// Token: 0x0200087C RID: 2172
public sealed class GClass1189
{
	// Token: 0x06003EA5 RID: 16037 RVA: 0x00198A98 File Offset: 0x00196C98
	static GClass1189()
	{
		if (GL.GetString(7936).ToUpper().Contains("NVIDIA") && (IntPtr.Size != 4 || !(GClass1189.LoadLibrary("nvapi.dll") == IntPtr.Zero)) && (IntPtr.Size != 8 || !(GClass1189.LoadLibrary("nvapi64.dll") == IntPtr.Zero)))
		{
			try
			{
				GClass1189.GDelegate103 gdelegate;
				GClass1189.smethod_15<GClass1189.GDelegate103>(22079528U, out gdelegate);
				if (gdelegate != null && gdelegate() == GEnum241.OK)
				{
					GClass1189.smethod_15<GClass1189.GDelegate93>(3853292063U, out GClass1189.gdelegate93_0);
					GClass1189.smethod_15<GClass1189.GDelegate98>(1219750489U, out GClass1189.gdelegate98_0);
					GClass1189.smethod_15<GClass1189.GDelegate90>(3131752396U, out GClass1189.gdelegate90_0);
					GClass1189.smethod_15<GClass1189.GDelegate95>(3275468465U, out GClass1189.gdelegate95_0);
					GClass1189.smethod_15<GClass1189.GDelegate94>(110417198U, out GClass1189.gdelegate94_0);
					GClass1189.smethod_15<GClass1189.GDelegate89>(928890219U, out GClass1189.gdelegate89_0);
					GClass1189.smethod_15<GClass1189.GDelegate88>(4008011442U, out GClass1189.gdelegate88_0);
					GClass1189.smethod_15<GClass1189.GDelegate91>(1635516319U, out GClass1189.gdelegate91_0);
					GClass1189.smethod_15<GClass1189.GDelegate96>(1467863554U, out GClass1189.gdelegate96_0);
					GClass1189.smethod_15<GClass1189.GDelegate102>(1640853462U, out GClass1189.gdelegate102_0);
					GClass1189.smethod_15<GClass1189.GDelegate99>(1941930808U, out GClass1189.gdelegate99_0);
					GClass1189.smethod_15<GClass1189.GDelegate97>(3424084072U, out GClass1189.gdelegate97_0);
					GClass1189.smethod_15<GClass1189.GDelegate101>(2141329210U, out GClass1189.gdelegate101_0);
					GClass1189.smethod_15<GClass1189.GDelegate92>(1128770014U, out GClass1189.gdelegate92_0);
					GClass1189.smethod_15<GClass1189.GDelegate100>(4240211476U, out GClass1189.gdelegate100_0);
				}
				if (GClass1189.smethod_13())
				{
					GClass1189.smethod_3(true);
				}
			}
			catch
			{
			}
			return;
		}
	}

	// Token: 0x06003EA6 RID: 16038 RVA: 0x00006D4B File Offset: 0x00004F4B
	private GClass1189()
	{
	}

	// Token: 0x06003EA7 RID: 16039 RVA: 0x0002CE2A File Offset: 0x0002B02A
	public static GEnum241 smethod_0()
	{
		return GClass1189.genum241_0;
	}

	// Token: 0x06003EA8 RID: 16040 RVA: 0x0002CE31 File Offset: 0x0002B031
	private static void smethod_1(GEnum241 genum241_1)
	{
		GClass1189.genum241_0 = genum241_1;
	}

	// Token: 0x06003EA9 RID: 16041 RVA: 0x0002CE39 File Offset: 0x0002B039
	public static bool smethod_2()
	{
		return GClass1189.bool_0;
	}

	// Token: 0x06003EAA RID: 16042 RVA: 0x0002CE40 File Offset: 0x0002B040
	private static void smethod_3(bool bool_1)
	{
		GClass1189.bool_0 = bool_1;
	}

	// Token: 0x06003EAB RID: 16043 RVA: 0x00198C34 File Offset: 0x00196E34
	public static bool smethod_4()
	{
		IntPtr intptr_;
		GStruct162 gstruct;
		bool flag;
		GStruct164 gstruct2;
		return GClass1189.smethod_2() && GClass1189.smethod_5() && GClass1189.smethod_9(out intptr_, out gstruct, out flag) && GClass1189.smethod_11((GEnum96)284810369U, intptr_, out gstruct2) && (gstruct2.uint_6 & 1U) > 0U;
	}

	// Token: 0x06003EAC RID: 16044 RVA: 0x00198C80 File Offset: 0x00196E80
	public static bool smethod_5()
	{
		if (!GClass1189.smethod_2())
		{
			return false;
		}
		IntPtr[] array = new IntPtr[64];
		int num;
		if (GClass1189.smethod_14(GClass1189.gdelegate93_0(array, out num)))
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			GEnum236 genum;
			if (GClass1189.smethod_14(GClass1189.gdelegate90_0(array[i], out genum)))
			{
				return false;
			}
			if (genum == (GEnum236)1)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003EAD RID: 16045 RVA: 0x00198CE4 File Offset: 0x00196EE4
	public static bool smethod_6()
	{
		IntPtr intptr_;
		GStruct162 gstruct;
		bool flag;
		GStruct164 gstruct2;
		return GClass1189.smethod_2() && GClass1189.smethod_9(out intptr_, out gstruct, out flag) && GClass1189.smethod_11((GEnum96)549528094U, intptr_, out gstruct2) && gstruct2.uint_6 != 2U;
	}

	// Token: 0x06003EAE RID: 16046 RVA: 0x0002CE48 File Offset: 0x0002B048
	public static void smethod_7(bool bool_1)
	{
		if (GClass1189.smethod_2())
		{
			GClass1189.smethod_12((GEnum96)549528094U, bool_1 ? 1U : 2U);
		}
	}

	// Token: 0x06003EAF RID: 16047 RVA: 0x00198D28 File Offset: 0x00196F28
	private static bool smethod_8(IntPtr intptr_1, GStruct163 gstruct163_0, out GStruct162 gstruct162_0)
	{
		gstruct162_0 = default(GStruct162);
		gstruct162_0.uint_0 = GStruct162.smethod_0();
		if (gstruct163_0.uint_3 == 0U)
		{
			return false;
		}
		GStruct162[] array = new GStruct162[gstruct163_0.uint_3];
		array[0].uint_0 = GStruct162.smethod_0();
		uint uint_ = gstruct163_0.uint_3;
		if (GClass1189.smethod_14(GClass1189.gdelegate101_0(GClass1189.intptr_0, intptr_1, 0U, ref uint_, array)))
		{
			return false;
		}
		for (uint num = 0U; num < uint_; num += 1U)
		{
			if (array[(int)num].string_0 == GClass527.smethod_2())
			{
				gstruct162_0 = array[(int)num];
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003EB0 RID: 16048 RVA: 0x00198DC8 File Offset: 0x00196FC8
	private static bool smethod_9(out IntPtr intptr_1, out GStruct162 gstruct162_0, out bool bool_1)
	{
		gstruct162_0 = default(GStruct162);
		gstruct162_0.uint_0 = GStruct162.smethod_0();
		bool_1 = true;
		if (GClass1189.smethod_14(GClass1189.gdelegate88_0(GClass1189.intptr_0, GClass527.smethod_2(), out intptr_1, ref gstruct162_0)))
		{
			bool_1 = false;
			if (GClass1189.smethod_14(GClass1189.gdelegate91_0(GClass1189.intptr_0, out intptr_1)))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06003EB1 RID: 16049 RVA: 0x00198E24 File Offset: 0x00197024
	private static bool smethod_10(out IntPtr intptr_1)
	{
		GStruct163 gstruct = new GStruct163
		{
			uint_0 = GStruct163.smethod_0(),
			uint_2 = 0U,
			string_0 = "osu!",
			uint_1 = new uint[32]
		};
		gstruct.uint_1[0] = 1U;
		return !GClass1189.smethod_14(GClass1189.gdelegate97_0(GClass1189.intptr_0, ref gstruct, out intptr_1));
	}

	// Token: 0x06003EB2 RID: 16050 RVA: 0x0002CE63 File Offset: 0x0002B063
	private static bool smethod_11(GEnum96 genum96_0, IntPtr intptr_1, out GStruct164 gstruct164_0)
	{
		gstruct164_0 = default(GStruct164);
		gstruct164_0.uint_0 = GStruct164.smethod_0();
		gstruct164_0.genum96_0 = genum96_0;
		return !GClass1189.smethod_14(GClass1189.gdelegate99_0(GClass1189.intptr_0, intptr_1, genum96_0, ref gstruct164_0));
	}

	// Token: 0x06003EB3 RID: 16051 RVA: 0x00198E90 File Offset: 0x00197090
	private static bool smethod_12(GEnum96 genum96_0, uint uint_0)
	{
		IntPtr intptr_;
		GStruct162 gstruct;
		bool flag;
		if (!GClass1189.smethod_9(out intptr_, out gstruct, out flag))
		{
			return false;
		}
		if (!flag && !GClass1189.smethod_10(out intptr_))
		{
			return false;
		}
		GStruct164 gstruct2 = new GStruct164
		{
			uint_0 = GStruct164.smethod_0(),
			genum96_0 = genum96_0,
			uint_6 = uint_0
		};
		if (GClass1189.smethod_14(GClass1189.gdelegate96_0(GClass1189.intptr_0, intptr_, ref gstruct2)))
		{
			return false;
		}
		GStruct163 gstruct163_ = new GStruct163
		{
			uint_0 = GStruct163.smethod_0()
		};
		if (GClass1189.smethod_14(GClass1189.gdelegate102_0(GClass1189.intptr_0, intptr_, ref gstruct163_)))
		{
			return false;
		}
		if (!GClass1189.smethod_8(intptr_, gstruct163_, out gstruct))
		{
			gstruct.uint_1 = 0U;
			gstruct.string_0 = GClass527.smethod_2();
			gstruct.string_1 = "osu!";
			if (GClass1189.smethod_14(GClass1189.gdelegate92_0(GClass1189.intptr_0, intptr_, ref gstruct)))
			{
				return false;
			}
		}
		return !GClass1189.smethod_14(GClass1189.gdelegate100_0(GClass1189.intptr_0));
	}

	// Token: 0x06003EB4 RID: 16052 RVA: 0x0002CE9A File Offset: 0x0002B09A
	private static bool smethod_13()
	{
		return !GClass1189.smethod_14(GClass1189.gdelegate94_0(out GClass1189.intptr_0)) && !GClass1189.smethod_14(GClass1189.gdelegate89_0(GClass1189.intptr_0));
	}

	// Token: 0x06003EB5 RID: 16053 RVA: 0x0002CECD File Offset: 0x0002B0CD
	private static bool smethod_14(GEnum241 genum241_1)
	{
		GClass1189.smethod_1(genum241_1);
		return genum241_1 > GEnum241.OK;
	}

	// Token: 0x06003EB6 RID: 16054 RVA: 0x00198F90 File Offset: 0x00197190
	private static void smethod_15<T>(uint uint_0, out T gparam_0) where T : class
	{
		IntPtr intPtr = (IntPtr.Size == 4) ? GClass1189.nvapi_QueryInterface(uint_0) : GClass1189.nvapi_QueryInterface_1(uint_0);
		gparam_0 = ((intPtr == IntPtr.Zero) ? default(T) : (Marshal.GetDelegateForFunctionPointer(intPtr, typeof(T)) as T));
	}

	// Token: 0x06003EB7 RID: 16055
	[DllImport("kernel32.dll")]
	private static extern IntPtr LoadLibrary(string string_0);

	// Token: 0x06003EB8 RID: 16056
	[DllImport("nvapi.dll", CallingConvention = CallingConvention.Cdecl)]
	private static extern IntPtr nvapi_QueryInterface(uint uint_0);

	// Token: 0x06003EB9 RID: 16057
	[DllImport("nvapi64.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "nvapi_QueryInterface")]
	private static extern IntPtr nvapi_QueryInterface_1(uint uint_0);

	// Token: 0x04002DF3 RID: 11763
	public static readonly GClass1189.GDelegate93 gdelegate93_0;

	// Token: 0x04002DF4 RID: 11764
	public static readonly GClass1189.GDelegate98 gdelegate98_0;

	// Token: 0x04002DF5 RID: 11765
	public static readonly GClass1189.GDelegate90 gdelegate90_0;

	// Token: 0x04002DF6 RID: 11766
	public static readonly GClass1189.GDelegate95 gdelegate95_0;

	// Token: 0x04002DF7 RID: 11767
	public static GClass1189.GDelegate94 gdelegate94_0;

	// Token: 0x04002DF8 RID: 11768
	public static GClass1189.GDelegate89 gdelegate89_0;

	// Token: 0x04002DF9 RID: 11769
	public static GClass1189.GDelegate88 gdelegate88_0;

	// Token: 0x04002DFA RID: 11770
	public static GClass1189.GDelegate91 gdelegate91_0;

	// Token: 0x04002DFB RID: 11771
	public static GClass1189.GDelegate102 gdelegate102_0;

	// Token: 0x04002DFC RID: 11772
	public static GClass1189.GDelegate99 gdelegate99_0;

	// Token: 0x04002DFD RID: 11773
	private static GClass1189.GDelegate97 gdelegate97_0;

	// Token: 0x04002DFE RID: 11774
	private static GClass1189.GDelegate96 gdelegate96_0;

	// Token: 0x04002DFF RID: 11775
	private static GClass1189.GDelegate101 gdelegate101_0;

	// Token: 0x04002E00 RID: 11776
	private static GClass1189.GDelegate92 gdelegate92_0;

	// Token: 0x04002E01 RID: 11777
	private static GClass1189.GDelegate100 gdelegate100_0;

	// Token: 0x04002E02 RID: 11778
	private static GEnum241 genum241_0;

	// Token: 0x04002E03 RID: 11779
	private static bool bool_0;

	// Token: 0x04002E04 RID: 11780
	private static IntPtr intptr_0;

	// Token: 0x0200087D RID: 2173
	// (Invoke) Token: 0x06003EBB RID: 16059
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate GEnum241 GDelegate88(IntPtr intptr_0, [MarshalAs(UnmanagedType.BStr)] string string_0, out IntPtr intptr_1, ref GStruct162 gstruct162_0);

	// Token: 0x0200087E RID: 2174
	// (Invoke) Token: 0x06003EBF RID: 16063
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate GEnum241 GDelegate89(IntPtr intptr_0);

	// Token: 0x0200087F RID: 2175
	// (Invoke) Token: 0x06003EC3 RID: 16067
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate GEnum241 GDelegate90(IntPtr intptr_0, out GEnum236 genum236_0);

	// Token: 0x02000880 RID: 2176
	// (Invoke) Token: 0x06003EC7 RID: 16071
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate GEnum241 GDelegate91(IntPtr intptr_0, out IntPtr intptr_1);

	// Token: 0x02000881 RID: 2177
	// (Invoke) Token: 0x06003ECB RID: 16075
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate GEnum241 GDelegate92(IntPtr intptr_0, IntPtr intptr_1, ref GStruct162 gstruct162_0);

	// Token: 0x02000882 RID: 2178
	// (Invoke) Token: 0x06003ECF RID: 16079
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate GEnum241 GDelegate93([Out] IntPtr[] intptr_0, out int int_0);

	// Token: 0x02000883 RID: 2179
	// (Invoke) Token: 0x06003ED3 RID: 16083
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate GEnum241 GDelegate94(out IntPtr intptr_0);

	// Token: 0x02000884 RID: 2180
	// (Invoke) Token: 0x06003ED7 RID: 16087
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate GEnum241 GDelegate95(IntPtr intptr_0, out GEnum238 genum238_0);

	// Token: 0x02000885 RID: 2181
	// (Invoke) Token: 0x06003EDB RID: 16091
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate GEnum241 GDelegate96(IntPtr intptr_0, IntPtr intptr_1, ref GStruct164 gstruct164_0);

	// Token: 0x02000886 RID: 2182
	// (Invoke) Token: 0x06003EDF RID: 16095
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate GEnum241 GDelegate97(IntPtr intptr_0, ref GStruct163 gstruct163_0, out IntPtr intptr_1);

	// Token: 0x02000887 RID: 2183
	// (Invoke) Token: 0x06003EE3 RID: 16099
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate GEnum241 GDelegate98([Out] IntPtr[] intptr_0, out int int_0);

	// Token: 0x02000888 RID: 2184
	// (Invoke) Token: 0x06003EE7 RID: 16103
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate GEnum241 GDelegate99(IntPtr intptr_0, IntPtr intptr_1, GEnum96 genum96_0, ref GStruct164 gstruct164_0);

	// Token: 0x02000889 RID: 2185
	// (Invoke) Token: 0x06003EEB RID: 16107
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate GEnum241 GDelegate100(IntPtr intptr_0);

	// Token: 0x0200088A RID: 2186
	// (Invoke) Token: 0x06003EEF RID: 16111
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate GEnum241 GDelegate101(IntPtr intptr_0, IntPtr intptr_1, uint uint_0, ref uint uint_1, [MarshalAs(UnmanagedType.LPArray)] [In] [Out] GStruct162[] gstruct162_0);

	// Token: 0x0200088B RID: 2187
	// (Invoke) Token: 0x06003EF3 RID: 16115
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	public delegate GEnum241 GDelegate102(IntPtr intptr_0, IntPtr intptr_1, ref GStruct163 gstruct163_0);

	// Token: 0x0200088C RID: 2188
	// (Invoke) Token: 0x06003EF7 RID: 16119
	public delegate GEnum241 GDelegate103();
}
