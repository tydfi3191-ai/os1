using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000324 RID: 804
[ComVisible(false)]
public sealed class GClass443 : ICloneable
{
	// Token: 0x0600183B RID: 6203 RVA: 0x00015569 File Offset: 0x00013769
	public GClass443(string string_0) : this(string_0, 0, 51, GEnum77.Deflated)
	{
	}

	// Token: 0x0600183C RID: 6204 RVA: 0x00015576 File Offset: 0x00013776
	internal GClass443(string string_0, int int_0) : this(string_0, int_0, 51, GEnum77.Deflated)
	{
	}

	// Token: 0x0600183D RID: 6205 RVA: 0x0007F8CC File Offset: 0x0007DACC
	internal GClass443(string string_0, int int_0, int int_1, GEnum77 genum77_0)
	{
		this.number3 = -1;
		this._recoveredType118710002 = GEnum77.Deflated;
		this.number9 = -1L;
		base..ctor();
		if (string_0 == null)
		{
			throw new ArgumentNullException("name");
		}
		if (string_0.Length > 65535)
		{
			throw new ArgumentException("Name is too long", "name");
		}
		if (int_0 != 0 && int_0 < 10)
		{
			throw new ArgumentOutOfRangeException("versionRequiredToExtract");
		}
		this.Method12801(DateTime.Now);
		this.text2 = GClass443.Method12827(string_0);
		this.uInt = (ushort)int_1;
		this.uInt2 = (ushort)int_0;
		this._recoveredType118710002 = genum77_0;
	}

	// Token: 0x0600183E RID: 6206 RVA: 0x0007F96C File Offset: 0x0007DB6C
	[Obsolete("Use Clone instead")]
	public GClass443(GClass443 gclass443_0)
	{
		this.number3 = -1;
		this._recoveredType118710002 = GEnum77.Deflated;
		this.number9 = -1L;
		base..ctor();
		if (gclass443_0 == null)
		{
			throw new ArgumentNullException("entry");
		}
		this._recoveredType23409993 = gclass443_0._recoveredType23409993;
		this.text2 = gclass443_0.text2;
		this.number4 = gclass443_0.number4;
		this.number5 = gclass443_0.number5;
		this.number6 = gclass443_0.number6;
		this.number7 = gclass443_0.number7;
		this._recoveredType118710002 = gclass443_0._recoveredType118710002;
		this.text3 = gclass443_0.text3;
		this.uInt2 = gclass443_0.uInt2;
		this.uInt = gclass443_0.uInt;
		this.number3 = gclass443_0.number3;
		this.number8 = gclass443_0.number8;
		this.number9 = gclass443_0.number9;
		this.number10 = gclass443_0.number10;
		this.flag2 = gclass443_0.flag2;
		if (gclass443_0.byteArray2 != null)
		{
			this.byteArray2 = new byte[gclass443_0.byteArray2.Length];
			Array.Copy(gclass443_0.byteArray2, 0, this.byteArray2, 0, gclass443_0.byteArray2.Length);
		}
	}

	// Token: 0x0600183F RID: 6207 RVA: 0x00015583 File Offset: 0x00013783
	public bool Method12772()
	{
		return (this._recoveredType23409993 & (GClass443.GEnum82)4) > (GClass443.GEnum82)0;
	}

	// Token: 0x06001840 RID: 6208 RVA: 0x00015590 File Offset: 0x00013790
	public bool Method12773()
	{
		return (this.number8 & 1) != 0;
	}

	// Token: 0x06001841 RID: 6209 RVA: 0x0001559D File Offset: 0x0001379D
	public void Method12774(bool bool_0)
	{
		if (bool_0)
		{
			this.number8 |= 1;
			return;
		}
		this.number8 &= -2;
	}

	// Token: 0x06001842 RID: 6210 RVA: 0x000155C0 File Offset: 0x000137C0
	public bool Method12775()
	{
		return (this.number8 & 2048) != 0;
	}

	// Token: 0x06001843 RID: 6211 RVA: 0x000155D1 File Offset: 0x000137D1
	public void Method12776(bool bool_0)
	{
		if (bool_0)
		{
			this.number8 |= 2048;
			return;
		}
		this.number8 &= -2049;
	}

	// Token: 0x06001844 RID: 6212 RVA: 0x000155FB File Offset: 0x000137FB
	internal byte GetByte10009_12777()
	{
		return this.byteValue2;
	}

	// Token: 0x06001845 RID: 6213 RVA: 0x00015603 File Offset: 0x00013803
	internal void SetByte10009_12778(byte byte_0)
	{
		this.byteValue2 = byte_0;
	}

	// Token: 0x06001846 RID: 6214 RVA: 0x0001560C File Offset: 0x0001380C
	public int GetNumber10005_12779()
	{
		return this.number8;
	}

	// Token: 0x06001847 RID: 6215 RVA: 0x00015614 File Offset: 0x00013814
	public void SetNumber10005_12780(int int_0)
	{
		this.number8 = int_0;
	}

	// Token: 0x06001848 RID: 6216 RVA: 0x0001561D File Offset: 0x0001381D
	public long GetNumber10006_12781()
	{
		return this.number9;
	}

	// Token: 0x06001849 RID: 6217 RVA: 0x00015625 File Offset: 0x00013825
	public void SetNumber10006_12782(long long_0)
	{
		this.number9 = long_0;
	}

	// Token: 0x0600184A RID: 6218 RVA: 0x0001562E File Offset: 0x0001382E
	public long GetNumber10007_12783()
	{
		return this.number10;
	}

	// Token: 0x0600184B RID: 6219 RVA: 0x00015636 File Offset: 0x00013836
	public void SetNumber10007_12784(long long_0)
	{
		this.number10 = long_0;
	}

	// Token: 0x0600184C RID: 6220 RVA: 0x0001563F File Offset: 0x0001383F
	public int Method12785()
	{
		if ((this._recoveredType23409993 & (GClass443.GEnum82)16) == (GClass443.GEnum82)0)
		{
			return -1;
		}
		return this.number3;
	}

	// Token: 0x0600184D RID: 6221 RVA: 0x00015654 File Offset: 0x00013854
	public void Method12786(int int_0)
	{
		this.number3 = int_0;
		this._recoveredType23409993 |= (GClass443.GEnum82)16;
	}

	// Token: 0x0600184E RID: 6222 RVA: 0x0001566C File Offset: 0x0001386C
	public int Method12787()
	{
		return (int)(this.uInt & 255);
	}

	// Token: 0x0600184F RID: 6223 RVA: 0x0001567A File Offset: 0x0001387A
	public bool Method12788()
	{
		return this.Method12790() == 0 || this.Method12790() == 10;
	}

	// Token: 0x06001850 RID: 6224 RVA: 0x0007FA94 File Offset: 0x0007DC94
	private bool Method12789(int int_0)
	{
		bool result = false;
		if ((this._recoveredType23409993 & (GClass443.GEnum82)16) != (GClass443.GEnum82)0 && (this.Method12790() == 0 || this.Method12790() == 10) && (this.Method12785() & int_0) == int_0)
		{
			result = true;
		}
		return result;
	}

	// Token: 0x06001851 RID: 6225 RVA: 0x00015690 File Offset: 0x00013890
	public int Method12790()
	{
		return this.uInt >> 8 & 255;
	}

	// Token: 0x06001852 RID: 6226 RVA: 0x000156A0 File Offset: 0x000138A0
	public void Method12791(int int_0)
	{
		this.uInt &= 255;
		this.uInt |= (ushort)((int_0 & 255) << 8);
	}

	// Token: 0x06001853 RID: 6227 RVA: 0x0007FAD0 File Offset: 0x0007DCD0
	public int Method12792()
	{
		if (this.uInt2 != 0)
		{
			return (int)(this.uInt2 & 255);
		}
		int result = 10;
		if (this.Method12814() > 0)
		{
			result = 51;
		}
		else if (this.Method12797())
		{
			result = 45;
		}
		else if (GEnum77.Deflated == this._recoveredType118710002)
		{
			result = 20;
		}
		else if (this.Method12823())
		{
			result = 20;
		}
		else if (this.Method12773())
		{
			result = 20;
		}
		else if (this.Method12789(8))
		{
			result = 11;
		}
		return result;
	}

	// Token: 0x06001854 RID: 6228 RVA: 0x0007FB48 File Offset: 0x0007DD48
	public bool Method12793()
	{
		return this.Method12792() <= 51 && (this.Method12792() == 10 || this.Method12792() == 11 || this.Method12792() == 20 || this.Method12792() == 45 || this.Method12792() == 51) && this.Method12825();
	}

	// Token: 0x06001855 RID: 6229 RVA: 0x000156CD File Offset: 0x000138CD
	public void SetFlag10008_12794()
	{
		this.flag2 = true;
	}

	// Token: 0x06001856 RID: 6230 RVA: 0x000156D6 File Offset: 0x000138D6
	public bool GetFlag10008_12795()
	{
		return this.flag2;
	}

	// Token: 0x06001857 RID: 6231 RVA: 0x0007FB9C File Offset: 0x0007DD9C
	public bool Method12796()
	{
		bool result;
		if (!(result = this.flag2))
		{
			ulong num = this.number5;
			if (this.uInt2 == 0 && this.Method12773())
			{
				num += 12UL;
			}
			result = ((this.number4 >= 4294967295UL || num >= 4294967295UL) && (this.uInt2 == 0 || this.uInt2 >= 45));
		}
		return result;
	}

	// Token: 0x06001858 RID: 6232 RVA: 0x000156DE File Offset: 0x000138DE
	public bool Method12797()
	{
		return this.Method12796() || this.number10 >= 4294967295L;
	}

	// Token: 0x06001859 RID: 6233 RVA: 0x000156FE File Offset: 0x000138FE
	public long Method12798()
	{
		if ((this._recoveredType23409993 & (GClass443.GEnum82)8) == (GClass443.GEnum82)0)
		{
			return 0L;
		}
		return (long)((ulong)this.number7);
	}

	// Token: 0x0600185A RID: 6234 RVA: 0x0001571B File Offset: 0x0001391B
	public void Method12799(long long_0)
	{
		this.number7 = (uint)long_0;
		this._recoveredType23409993 |= (GClass443.GEnum82)8;
	}

	// Token: 0x0600185B RID: 6235 RVA: 0x0007FC10 File Offset: 0x0007DE10
	public DateTime Method12800()
	{
		uint second = Math.Min(59U, 2U * (this.number7 & 31U));
		uint minute = Math.Min(59U, this.number7 >> 5 & 63U);
		uint hour = Math.Min(23U, this.number7 >> 11 & 31U);
		uint month = Math.Max(1U, Math.Min(12U, this.number7 >> 21 & 15U));
		uint year = (this.number7 >> 25 & 127U) + 1980U;
		int day = Math.Max(1, Math.Min(DateTime.DaysInMonth((int)year, (int)month), (int)(this.number7 >> 16 & 31U)));
		return new DateTime((int)year, (int)month, day, (int)hour, (int)minute, (int)second);
	}

	// Token: 0x0600185C RID: 6236 RVA: 0x0007FCB4 File Offset: 0x0007DEB4
	public void Method12801(DateTime dateTime_0)
	{
		uint num = (uint)dateTime_0.Year;
		uint num2 = (uint)dateTime_0.Month;
		uint num3 = (uint)dateTime_0.Day;
		uint num4 = (uint)dateTime_0.Hour;
		uint num5 = (uint)dateTime_0.Minute;
		uint num6 = (uint)dateTime_0.Second;
		if (num < 1980U)
		{
			num = 1980U;
			num2 = 1U;
			num3 = 1U;
			num4 = 0U;
			num5 = 0U;
			num6 = 0U;
		}
		else if (num > 2107U)
		{
			num = 2107U;
			num2 = 12U;
			num3 = 31U;
			num4 = 23U;
			num5 = 59U;
			num6 = 59U;
		}
		this.Method12799((long)((ulong)((num - 1980U & 127U) << 25 | num2 << 21 | num3 << 16 | num4 << 11 | num5 << 5 | num6 >> 1)));
	}

	// Token: 0x0600185D RID: 6237 RVA: 0x00015733 File Offset: 0x00013933
	public string GetText9996_12802()
	{
		return this.text2;
	}

	// Token: 0x0600185E RID: 6238 RVA: 0x0001573B File Offset: 0x0001393B
	public long Method12803()
	{
		if ((this._recoveredType23409993 & (GClass443.GEnum82)1) == (GClass443.GEnum82)0)
		{
			return -1L;
		}
		return (long)this.number4;
	}

	// Token: 0x0600185F RID: 6239 RVA: 0x00015757 File Offset: 0x00013957
	public void Method12804(long long_0)
	{
		this.number4 = (ulong)long_0;
		this._recoveredType23409993 |= (GClass443.GEnum82)1;
	}

	// Token: 0x06001860 RID: 6240 RVA: 0x0001576E File Offset: 0x0001396E
	public long Method12805()
	{
		if ((this._recoveredType23409993 & (GClass443.GEnum82)2) == (GClass443.GEnum82)0)
		{
			return -1L;
		}
		return (long)this.number5;
	}

	// Token: 0x06001861 RID: 6241 RVA: 0x0001578A File Offset: 0x0001398A
	public void Method12806(long long_0)
	{
		this.number5 = (ulong)long_0;
		this._recoveredType23409993 |= (GClass443.GEnum82)2;
	}

	// Token: 0x06001862 RID: 6242 RVA: 0x000157A1 File Offset: 0x000139A1
	public long Method12807()
	{
		if ((this._recoveredType23409993 & (GClass443.GEnum82)4) == (GClass443.GEnum82)0)
		{
			return -1L;
		}
		return (long)((ulong)this.number6 & 4294967295UL);
	}

	// Token: 0x06001863 RID: 6243 RVA: 0x000157C8 File Offset: 0x000139C8
	public void Method12808(long long_0)
	{
		this.number6 = (uint)long_0;
		this._recoveredType23409993 |= (GClass443.GEnum82)4;
	}

	// Token: 0x06001864 RID: 6244 RVA: 0x000157E0 File Offset: 0x000139E0
	public GEnum77 GetRecoveredType118710002_12809()
	{
		return this._recoveredType118710002;
	}

	// Token: 0x06001865 RID: 6245 RVA: 0x000157E8 File Offset: 0x000139E8
	public void Method12810(GEnum77 genum77_0)
	{
		if (!GClass443.Method12825(genum77_0))
		{
			throw new NotSupportedException("Compression method not supported");
		}
		this._recoveredType118710002 = genum77_0;
	}

	// Token: 0x06001866 RID: 6246 RVA: 0x00015804 File Offset: 0x00013A04
	internal GEnum77 Method12811()
	{
		if (this.Method12814() <= 0)
		{
			return this._recoveredType118710002;
		}
		return GEnum77.WinZipAES;
	}

	// Token: 0x06001867 RID: 6247 RVA: 0x00015818 File Offset: 0x00013A18
	public byte[] GetByteArray10003_12812()
	{
		return this.byteArray2;
	}

	// Token: 0x06001868 RID: 6248 RVA: 0x0007FD5C File Offset: 0x0007DF5C
	public void Method12813(byte[] byte_0)
	{
		if (byte_0 == null)
		{
			this.byteArray2 = null;
			return;
		}
		if (byte_0.Length > 65535)
		{
			throw new ArgumentOutOfRangeException("#=zUkSU2UA=");
		}
		this.byteArray2 = new byte[byte_0.Length];
		Array.Copy(byte_0, 0, this.byteArray2, 0, byte_0.Length);
	}

	// Token: 0x06001869 RID: 6249 RVA: 0x0007FDA8 File Offset: 0x0007DFA8
	public int Method12814()
	{
		int result;
		switch (this.number12)
		{
		case 0:
			result = 0;
			break;
		case 1:
			result = 128;
			break;
		case 2:
			result = 192;
			break;
		case 3:
			result = 256;
			break;
		default:
			throw new GException13("Invalid AESEncryptionStrength " + this.number12.ToString());
		}
		return result;
	}

	// Token: 0x0600186A RID: 6250 RVA: 0x0007FE08 File Offset: 0x0007E008
	public void Method12815(int int_0)
	{
		if (int_0 == 0)
		{
			this.number12 = 0;
			return;
		}
		if (int_0 == 128)
		{
			this.number12 = 1;
			return;
		}
		if (int_0 != 256)
		{
			throw new GException13("AESKeySize must be 0, 128 or 256: " + int_0.ToString());
		}
		this.number12 = 3;
	}

	// Token: 0x0600186B RID: 6251 RVA: 0x00015820 File Offset: 0x00013A20
	internal byte Method12816()
	{
		return (byte)this.number12;
	}

	// Token: 0x0600186C RID: 6252 RVA: 0x00015829 File Offset: 0x00013A29
	internal int Method12817()
	{
		return this.Method12814() / 16;
	}

	// Token: 0x0600186D RID: 6253 RVA: 0x00015834 File Offset: 0x00013A34
	internal int Method12818()
	{
		return 12 + this.Method12817();
	}

	// Token: 0x0600186E RID: 6254 RVA: 0x0007FE58 File Offset: 0x0007E058
	internal void Method12819(bool bool_0)
	{
		GClass438 gclass = new GClass438(this.byteArray2);
		if (gclass.Method12226(1))
		{
			this.flag2 = true;
			if (gclass.GetNumber9559_12223() < 4)
			{
				throw new GException13("Extra data extended Zip64 information length is invalid");
			}
			if (bool_0 || this.number4 == 4294967295UL)
			{
				this.number4 = (ulong)gclass.Method12237();
			}
			if (bool_0 || this.number5 == 4294967295UL)
			{
				this.number5 = (ulong)gclass.Method12237();
			}
			if (!bool_0 && this.number10 == 4294967295L)
			{
				this.number10 = gclass.Method12237();
			}
		}
		else if ((this.uInt2 & 255) >= 45 && (this.number4 == 4294967295UL || this.number5 == 4294967295UL))
		{
			throw new GException13("Zip64 Extended information required but is missing.");
		}
		if (gclass.Method12226(10))
		{
			if (gclass.GetNumber9559_12223() < 4)
			{
				throw new GException13("NTFS Extra data invalid");
			}
			gclass.Method12238();
			while (gclass.Method12225() >= 4)
			{
				int num = gclass.Method12239();
				int num2 = gclass.Method12239();
				if (num == 1)
				{
					if (num2 >= 24)
					{
						long fileTime = gclass.Method12237();
						gclass.Method12237();
						gclass.Method12237();
						this.Method12801(DateTime.FromFileTime(fileTime));
						break;
					}
					break;
				}
				else
				{
					gclass.Method12241(num2);
				}
			}
		}
		else if (gclass.Method12226(21589))
		{
			int number9559_ = gclass.GetNumber9559_12223();
			if ((gclass.Method12240() & 1) != 0 && number9559_ >= 5)
			{
				int seconds = gclass.Method12238();
				this.Method12801((new DateTime(1970, 1, 1, 0, 0, 0).ToUniversalTime() + new TimeSpan(0, 0, 0, seconds, 0)).ToLocalTime());
			}
		}
		if (this._recoveredType118710002 == GEnum77.WinZipAES)
		{
			this.Method12820(gclass);
		}
	}

	// Token: 0x0600186F RID: 6255 RVA: 0x00080020 File Offset: 0x0007E220
	private void Method12820(GClass438 gclass438_0)
	{
		if (!gclass438_0.Method12226(39169))
		{
			throw new GException13("AES Extra Data missing");
		}
		this.uInt2 = 51;
		this.SetNumber10005_12780(this.GetNumber10005_12779() | 64);
		int number9559_ = gclass438_0.GetNumber9559_12223();
		if (number9559_ < 7)
		{
			throw new GException13("AES Extra Data Length " + number9559_.ToString() + " invalid.");
		}
		int num = gclass438_0.Method12239();
		gclass438_0.Method12239();
		int num2 = gclass438_0.Method12240();
		int recoveredType = gclass438_0.Method12239();
		this.number11 = num;
		this.number12 = num2;
		this._recoveredType118710002 = (GEnum77)recoveredType;
	}

	// Token: 0x06001870 RID: 6256 RVA: 0x0001583F File Offset: 0x00013A3F
	public string GetText10004_12821()
	{
		return this.text3;
	}

	// Token: 0x06001871 RID: 6257 RVA: 0x00015847 File Offset: 0x00013A47
	public void Method12822(string string_0)
	{
		if (string_0 != null && string_0.Length > 65535)
		{
			throw new ArgumentOutOfRangeException("#=zUkSU2UA=", "cannot exceed 65535");
		}
		this.text3 = string_0;
	}

	// Token: 0x06001872 RID: 6258 RVA: 0x000800B4 File Offset: 0x0007E2B4
	public bool Method12823()
	{
		int length = this.text2.Length;
		if (length > 0)
		{
			if (this.text2[length - 1] == '/' || this.text2[length - 1] == '\\')
			{
				return true;
			}
		}
		return this.Method12789(16);
	}

	// Token: 0x06001873 RID: 6259 RVA: 0x00015870 File Offset: 0x00013A70
	public bool Method12824()
	{
		return !this.Method12823() && !this.Method12789(8);
	}

	// Token: 0x06001874 RID: 6260 RVA: 0x00015886 File Offset: 0x00013A86
	public bool Method12825()
	{
		return GClass443.Method12825(this.GetRecoveredType118710002_12809());
	}

	// Token: 0x06001875 RID: 6261 RVA: 0x00080104 File Offset: 0x0007E304
	public object Clone()
	{
		GClass443 gclass = (GClass443)base.MemberwiseClone();
		if (this.byteArray2 != null)
		{
			gclass.byteArray2 = new byte[this.byteArray2.Length];
			Array.Copy(this.byteArray2, 0, gclass.byteArray2, 0, this.byteArray2.Length);
		}
		return gclass;
	}

	// Token: 0x06001876 RID: 6262 RVA: 0x00015733 File Offset: 0x00013933
	public override string ToString()
	{
		return this.text2;
	}

	// Token: 0x06001877 RID: 6263 RVA: 0x00015893 File Offset: 0x00013A93
	public static bool Method12825(GEnum77 genum77_0)
	{
		return genum77_0 == GEnum77.Deflated || genum77_0 == GEnum77.Stored;
	}

	// Token: 0x06001878 RID: 6264 RVA: 0x00080154 File Offset: 0x0007E354
	public static string Method12827(string string_0)
	{
		if (string_0 == null)
		{
			return string.Empty;
		}
		if (Path.IsPathRooted(string_0))
		{
			string_0 = string_0.Substring(Path.GetPathRoot(string_0).Length);
		}
		string_0 = string_0.Replace('\\', '/');
		while (string_0.Length > 0)
		{
			if (string_0[0] != '/')
			{
				break;
			}
			string_0 = string_0.Remove(0, 1);
		}
		return string_0;
	}

	// Token: 0x04000B5A RID: 2906
	private GClass443.GEnum82 _recoveredType23409993;

	// Token: 0x04000B5B RID: 2907
	private int number3;

	// Token: 0x04000B5C RID: 2908
	private ushort uInt;

	// Token: 0x04000B5D RID: 2909
	private string text2;

	// Token: 0x04000B5E RID: 2910
	private ulong number4;

	// Token: 0x04000B5F RID: 2911
	private ulong number5;

	// Token: 0x04000B60 RID: 2912
	private ushort uInt2;

	// Token: 0x04000B61 RID: 2913
	private uint number6;

	// Token: 0x04000B62 RID: 2914
	private uint number7;

	// Token: 0x04000B63 RID: 2915
	private GEnum77 _recoveredType118710002;

	// Token: 0x04000B64 RID: 2916
	private byte[] byteArray2;

	// Token: 0x04000B65 RID: 2917
	private string text3;

	// Token: 0x04000B66 RID: 2918
	private int number8;

	// Token: 0x04000B67 RID: 2919
	private long number9;

	// Token: 0x04000B68 RID: 2920
	private long number10;

	// Token: 0x04000B69 RID: 2921
	private bool flag2;

	// Token: 0x04000B6A RID: 2922
	private byte byteValue2;

	// Token: 0x04000B6B RID: 2923
	private int number11;

	// Token: 0x04000B6C RID: 2924
	private int number12;

	// Token: 0x02000325 RID: 805
	public enum GEnum82 : byte
	{

	}
}
