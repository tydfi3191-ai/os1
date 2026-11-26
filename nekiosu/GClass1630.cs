using System;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x02000CA1 RID: 3233
[ComVisible(false)]
[SuppressUnmanagedCodeSecurity]
public sealed class GClass1630
{
	// Token: 0x06005645 RID: 22085 RVA: 0x00006D4B File Offset: 0x00004F4B
	private GClass1630()
	{
	}

	// Token: 0x06005646 RID: 22086 RVA: 0x00216D44 File Offset: 0x00214F44
	public static bool smethod_0(int int_0, GClass1631 gclass1631_0)
	{
		if (int_0 == 0 || gclass1631_0 == null)
		{
			return false;
		}
		bool flag = false;
		GClass1621 gclass1621_ = new GClass1621();
		if (!GClass1627.smethod_1(int_0, gclass1621_))
		{
			return flag;
		}
		gclass1631_0.gclass1621_0 = gclass1621_;
		GEnum297 genum = (GEnum297)(-1);
		IntPtr intPtr = GClass1630.smethod_1(int_0, gclass1621_, out genum);
		if (intPtr != IntPtr.Zero)
		{
			if (genum <= (GEnum297)256)
			{
				switch (genum)
				{
				case (GEnum297)0:
					flag = GClass1630.smethod_2(intPtr, gclass1631_0);
					break;
				case (GEnum297)1:
					flag = GClass1630.smethod_3(intPtr, gclass1631_0);
					break;
				case (GEnum297)2:
					flag = gclass1631_0.method_2(intPtr, true);
					break;
				case (GEnum297)3:
				case (GEnum297)4:
				case (GEnum297)5:
					break;
				case (GEnum297)6:
					flag = gclass1631_0.method_2(intPtr, true);
					break;
				case (GEnum297)7:
					flag = gclass1631_0.method_2(intPtr, true);
					break;
				default:
					if (genum == (GEnum297)256)
					{
						flag = gclass1631_0.method_2(intPtr, false);
					}
					break;
				}
			}
			else if (genum != (GEnum297)65536)
			{
				if (genum == (GEnum297)69632)
				{
					int num = 0;
					for (;;)
					{
						IntPtr intPtr2 = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)69632 + num);
						if (!(intPtr2 != IntPtr.Zero))
						{
							break;
						}
						flag |= gclass1631_0.method_2(intPtr2, false);
						num++;
					}
					if (!flag && gclass1631_0.method_3().Length != 0)
					{
						flag = true;
						if (gclass1631_0.method_3().Length != 0)
						{
							gclass1631_0.string_11 = gclass1631_0.method_3()[0].Trim();
						}
						if (gclass1631_0.method_3().Length > 1)
						{
							gclass1631_0.string_2 = gclass1631_0.method_3()[1].Trim();
						}
					}
				}
			}
			else
			{
				gclass1631_0.string_11 = GClass1627.smethod_5(int_0);
				gclass1631_0.string_2 = GClass1627.smethod_4(int_0);
				flag = true;
			}
		}
		gclass1631_0.double_0 = GClass1627.BASS_ChannelBytes2Seconds(int_0, GClass1627.smethod_2(int_0));
		if (gclass1631_0.int_2 == 0)
		{
			long num2 = GClass1627.BASS_StreamGetFilePosition(int_0, (GEnum285)2);
			gclass1631_0.int_2 = (int)((double)num2 / (125.0 * gclass1631_0.double_0) + 0.5);
		}
		return flag;
	}

	// Token: 0x06005647 RID: 22087 RVA: 0x00216F20 File Offset: 0x00215120
	private static IntPtr smethod_1(int int_0, GClass1621 gclass1621_0, out GEnum297 genum297_0)
	{
		IntPtr intPtr = IntPtr.Zero;
		genum297_0 = (GEnum297)(-1);
		if (int_0 != 0 && gclass1621_0 != null)
		{
			GEnum110 genum = gclass1621_0.genum110_0;
			if ((genum & GEnum110.BASS_CTYPE_STREAM_WAV) > GEnum110.BASS_CTYPE_UNKNOWN)
			{
				genum = GEnum110.BASS_CTYPE_STREAM_WAV;
			}
			if (genum <= GEnum110.BASS_CTYPE_STREAM_MPC)
			{
				if (genum <= GEnum110.BASS_CTYPE_STREAM_WINAMP)
				{
					if (genum <= GEnum110.BASS_CTYPE_STREAM_AIFF)
					{
						if (genum != GEnum110.BASS_CTYPE_MUSIC_MO3)
						{
							switch (genum)
							{
							case GEnum110.BASS_CTYPE_STREAM_OGG:
								intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)2);
								if (!(intPtr == IntPtr.Zero))
								{
									genum297_0 = (GEnum297)2;
									return intPtr;
								}
								intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)6);
								genum297_0 = (GEnum297)6;
								return intPtr;
							case GEnum110.BASS_CTYPE_STREAM_MP1:
							case GEnum110.BASS_CTYPE_STREAM_MP2:
							case GEnum110.BASS_CTYPE_STREAM_MP3:
								intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)1);
								if (!(intPtr == IntPtr.Zero))
								{
									genum297_0 = (GEnum297)1;
									return intPtr;
								}
								intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)0);
								genum297_0 = (GEnum297)0;
								return intPtr;
							case GEnum110.BASS_CTYPE_STREAM_AIFF:
								goto IL_348;
							default:
								goto IL_342;
							}
						}
					}
					else
					{
						if (genum - GEnum110.BASS_CTYPE_STREAM_WMA <= 1)
						{
							intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)8);
							genum297_0 = (GEnum297)8;
							return intPtr;
						}
						if (genum != GEnum110.BASS_CTYPE_STREAM_WINAMP)
						{
							goto IL_342;
						}
						intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)1);
						if (!(intPtr == IntPtr.Zero))
						{
							genum297_0 = (GEnum297)1;
							return intPtr;
						}
						intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)6);
						if (!(intPtr == IntPtr.Zero))
						{
							genum297_0 = (GEnum297)6;
							return intPtr;
						}
						intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)2);
						if (intPtr == IntPtr.Zero)
						{
							intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)0);
							if (intPtr != IntPtr.Zero)
							{
								genum297_0 = (GEnum297)0;
							}
							return intPtr;
						}
						genum297_0 = (GEnum297)2;
						return intPtr;
					}
				}
				else if (genum <= GEnum110.BASS_CTYPE_STREAM_OFR)
				{
					if (genum - GEnum110.BASS_CTYPE_STREAM_WV > 3 && genum != GEnum110.BASS_CTYPE_STREAM_OFR)
					{
						goto IL_342;
					}
					goto IL_2C2;
				}
				else
				{
					if (genum != GEnum110.BASS_CTYPE_STREAM_APE && genum != GEnum110.BASS_CTYPE_STREAM_FLAC && genum != GEnum110.BASS_CTYPE_STREAM_MPC)
					{
						goto IL_342;
					}
					goto IL_2C2;
				}
			}
			else if (genum <= GEnum110.BASS_CTYPE_STREAM_ALAC)
			{
				if (genum <= GEnum110.BASS_CTYPE_STREAM_SPX)
				{
					if (genum - GEnum110.BASS_CTYPE_STREAM_AAC > 1)
					{
						if (genum != GEnum110.BASS_CTYPE_STREAM_SPX)
						{
							goto IL_342;
						}
						goto IL_2C2;
					}
				}
				else if (genum != GEnum110.BASS_CTYPE_STREAM_MIDI)
				{
					if (genum != GEnum110.BASS_CTYPE_STREAM_ALAC)
					{
						goto IL_342;
					}
				}
				else
				{
					intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)69632);
					if (intPtr == IntPtr.Zero)
					{
						intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)256);
						genum297_0 = (GEnum297)256;
						return intPtr;
					}
					genum297_0 = (GEnum297)69632;
					return intPtr;
				}
				intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)7);
				if (!(intPtr == IntPtr.Zero))
				{
					genum297_0 = (GEnum297)7;
					return intPtr;
				}
				intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)1);
				if (!(intPtr == IntPtr.Zero))
				{
					genum297_0 = (GEnum297)1;
					return intPtr;
				}
				intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)6);
				if (intPtr == IntPtr.Zero)
				{
					intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)2);
					if (intPtr != IntPtr.Zero)
					{
						genum297_0 = (GEnum297)2;
					}
					return intPtr;
				}
				genum297_0 = (GEnum297)6;
				return intPtr;
			}
			else if (genum <= GEnum110.BASS_CTYPE_MUSIC_IT)
			{
				if (genum == GEnum110.BASS_CTYPE_STREAM_TTA)
				{
					goto IL_2C2;
				}
				if (genum - GEnum110.BASS_CTYPE_MUSIC_MOD > 4)
				{
					goto IL_342;
				}
			}
			else
			{
				if (genum != GEnum110.BASS_CTYPE_STREAM_WAV && genum != GEnum110.BASS_CTYPE_STREAM_WAV_PCM && genum != GEnum110.BASS_CTYPE_STREAM_WAV_FLOAT)
				{
					goto IL_342;
				}
				goto IL_348;
			}
			intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)65536);
			if (intPtr != IntPtr.Zero)
			{
				genum297_0 = (GEnum297)65536;
			}
			return intPtr;
			IL_2C2:
			intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)6);
			if (!(intPtr == IntPtr.Zero))
			{
				genum297_0 = (GEnum297)6;
				return intPtr;
			}
			intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)2);
			if (!(intPtr == IntPtr.Zero))
			{
				genum297_0 = (GEnum297)2;
				return intPtr;
			}
			intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)1);
			if (intPtr == IntPtr.Zero)
			{
				intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)0);
				if (intPtr != IntPtr.Zero)
				{
					genum297_0 = (GEnum297)0;
				}
				return intPtr;
			}
			genum297_0 = (GEnum297)1;
			return intPtr;
			IL_342:
			return IntPtr.Zero;
			IL_348:
			intPtr = GClass1627.BASS_ChannelGetTags(int_0, (GEnum297)256);
			if (intPtr != IntPtr.Zero)
			{
				genum297_0 = (GEnum297)256;
			}
			return intPtr;
		}
		return intPtr;
	}

	// Token: 0x06005648 RID: 22088 RVA: 0x00217298 File Offset: 0x00215498
	private static bool smethod_2(IntPtr intptr_0, GClass1631 gclass1631_0)
	{
		if (intptr_0 == IntPtr.Zero || gclass1631_0 == null)
		{
			return false;
		}
		if (Marshal.PtrToStringAnsi(intptr_0, 3) != "TAG")
		{
			return false;
		}
		new IntPtr(intptr_0.ToInt64() + 3L);
		gclass1631_0.string_11 = Marshal.PtrToStringAnsi(intptr_0, 30).TrimEnd(new char[1]);
		int num = gclass1631_0.string_11.IndexOf('\0');
		if (num > 0)
		{
			gclass1631_0.string_11 = gclass1631_0.string_11.Substring(0, num).Trim();
		}
		else if (gclass1631_0.string_11.Length >= 30)
		{
			gclass1631_0.string_11 = gclass1631_0.string_11.Substring(0, 30).Trim();
		}
		intptr_0 = new IntPtr(intptr_0.ToInt64() + 30L);
		gclass1631_0.string_2 = Marshal.PtrToStringAnsi(intptr_0, 30).TrimEnd(new char[1]);
		num = gclass1631_0.string_2.IndexOf('\0');
		if (num > 0)
		{
			gclass1631_0.string_2 = gclass1631_0.string_2.Substring(0, num).Trim();
		}
		else if (gclass1631_0.string_2.Length >= 30)
		{
			gclass1631_0.string_2 = gclass1631_0.string_2.Substring(0, 30).Trim();
		}
		intptr_0 = new IntPtr(intptr_0.ToInt64() + 30L);
		gclass1631_0.string_0 = Marshal.PtrToStringAnsi(intptr_0, 30).TrimEnd(new char[1]);
		num = gclass1631_0.string_0.IndexOf('\0');
		if (num > 0)
		{
			gclass1631_0.string_0 = gclass1631_0.string_0.Substring(0, num).Trim();
		}
		else if (gclass1631_0.string_0.Length >= 30)
		{
			gclass1631_0.string_0 = gclass1631_0.string_0.Substring(0, 30).Trim();
		}
		intptr_0 = new IntPtr(intptr_0.ToInt64() + 30L);
		gclass1631_0.string_13 = Marshal.PtrToStringAnsi(intptr_0, 4).TrimEnd(new char[1]);
		num = gclass1631_0.string_13.IndexOf('\0');
		if (num > 0)
		{
			gclass1631_0.string_13 = gclass1631_0.string_13.Substring(0, num).Trim();
		}
		else if (gclass1631_0.string_13.Length >= 4)
		{
			gclass1631_0.string_13 = gclass1631_0.string_13.Substring(0, 4).Trim();
		}
		intptr_0 = new IntPtr(intptr_0.ToInt64() + 4L);
		gclass1631_0.string_4 = Marshal.PtrToStringAnsi(intptr_0, 30).TrimEnd(new char[1]);
		num = gclass1631_0.string_4.IndexOf('\0');
		if (num > 0)
		{
			gclass1631_0.string_4 = gclass1631_0.string_4.Substring(0, num).Trim();
		}
		else if (gclass1631_0.string_4.Length >= 30)
		{
			gclass1631_0.string_4 = gclass1631_0.string_4.Substring(0, 30).Trim();
		}
		intptr_0 = new IntPtr(intptr_0.ToInt64() + 30L);
		int num2 = (int)Marshal.ReadByte(intptr_0);
		try
		{
			gclass1631_0.string_9 = Enum.GetName(typeof(GEnum112), num2);
		}
		catch
		{
			gclass1631_0.string_9 = GEnum112.Unknown.ToString();
		}
		return true;
	}

	// Token: 0x06005649 RID: 22089 RVA: 0x002175CC File Offset: 0x002157CC
	private static bool smethod_3(IntPtr intptr_0, GClass1631 gclass1631_0)
	{
		if (!(intptr_0 == IntPtr.Zero) && gclass1631_0 != null)
		{
			bool result;
			try
			{
				gclass1631_0.Reset();
				GClass12 gclass = new GClass12(intptr_0);
				while (gclass.Method6856())
				{
					string text5438_ = gclass.GetText5438_6854();
					object value5439_ = gclass.GetValue5439_6855();
					if (text5438_.Length > 0 && value5439_ is string)
					{
						gclass1631_0.method_0(string.Format("{0}={1}", text5438_, value5439_));
					}
				}
				gclass.Method6852();
				return true;
			}
			catch
			{
				result = false;
			}
			return result;
		}
		return false;
	}
}
