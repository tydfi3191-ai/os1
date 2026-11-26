using System;
using System.IO;
using System.Text;

// Token: 0x02000035 RID: 53
public sealed class GClass32 : IDisposable
{
	// Token: 0x06000151 RID: 337 RVA: 0x00007320 File Offset: 0x00005520
	public GClass32(GClass384 gclass384_0) : this(gclass384_0, new UTF8Encoding())
	{
	}

	// Token: 0x06000152 RID: 338 RVA: 0x0003F774 File Offset: 0x0003D974
	private GClass32(GClass384 gclass384_0, Encoding encoding_0)
	{
		if (gclass384_0 == null)
		{
			throw new ArgumentNullException();
		}
		if (encoding_0 == null)
		{
			throw new ArgumentNullException();
		}
		if (!gclass384_0.GetFlag0541_880())
		{
			throw new ArgumentException();
		}
		this._recoveredType01500075 = gclass384_0;
		this.decoder = encoding_0.GetDecoder();
		this.number5 = encoding_0.GetMaxCharCount(128);
		int num = encoding_0.GetMaxByteCount(1);
		if (num < 16)
		{
			num = 16;
		}
		this.byteArray2 = new byte[num];
		this.charArray3 = null;
		this.byteArray3 = null;
		this.flag2 = (encoding_0 is UnicodeEncoding);
		this.flag3 = (this._recoveredType01500075 is GClass385);
	}

	// Token: 0x06000153 RID: 339 RVA: 0x0000732E File Offset: 0x0000552E
	public GClass384 GetRecoveredType01500075_201()
	{
		return this._recoveredType01500075;
	}

	// Token: 0x06000154 RID: 340 RVA: 0x00007336 File Offset: 0x00005536
	public void Method0202()
	{
		this.Method0203(true);
	}

	// Token: 0x06000155 RID: 341 RVA: 0x0003F818 File Offset: 0x0003DA18
	private void Method0203(bool bool_0)
	{
		if (bool_0)
		{
			GClass384 recoveredType = this._recoveredType01500075;
			this._recoveredType01500075 = null;
			if (recoveredType != null)
			{
				recoveredType.Method0855();
			}
		}
		this._recoveredType01500075 = null;
		this.byteArray2 = null;
		this.decoder = null;
		this.byteArray3 = null;
		this.charArray2 = null;
		this.charArray3 = null;
	}

	// Token: 0x06000156 RID: 342 RVA: 0x00007336 File Offset: 0x00005536
	private void Method0204()
	{
		this.Method0203(true);
	}

	// Token: 0x06000157 RID: 343 RVA: 0x0000733F File Offset: 0x0000553F
	void IDisposable.Dispose()
	{
		this.Method0204();
	}

	// Token: 0x06000158 RID: 344 RVA: 0x0003F86C File Offset: 0x0003DA6C
	public int Method0205()
	{
		this.Method0219();
		if (!this._recoveredType01500075.GetFlag0541_881())
		{
			return -1;
		}
		long long_ = this._recoveredType01500075.Method0893();
		int result = this.Method0206();
		this._recoveredType01500075.Method0894(long_);
		return result;
	}

	// Token: 0x06000159 RID: 345 RVA: 0x00007347 File Offset: 0x00005547
	public int Method0206()
	{
		this.Method0219();
		return this.Method0216();
	}

	// Token: 0x0600015A RID: 346 RVA: 0x00007355 File Offset: 0x00005555
	public bool Method0207()
	{
		this.Method0221(1);
		return this.byteArray2[0] > 0;
	}

	// Token: 0x0600015B RID: 347 RVA: 0x00007369 File Offset: 0x00005569
	public byte Method0208()
	{
		this.Method0219();
		int num = this._recoveredType01500075.Method0896();
		if (num == -1)
		{
			throw new Exception();
		}
		return (byte)num;
	}

	// Token: 0x0600015C RID: 348 RVA: 0x00007387 File Offset: 0x00005587
	public sbyte Method0209()
	{
		this.Method0221(1);
		return (sbyte)this.byteArray2[0];
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00007399 File Offset: 0x00005599
	public char Method0210()
	{
		int num = this.Method0206();
		if (num == -1)
		{
			throw new Exception();
		}
		return (char)num;
	}

	// Token: 0x0600015E RID: 350 RVA: 0x0003F8AC File Offset: 0x0003DAAC
	private static decimal Method0211(int int_0, int int_1, int int_2, int int_3)
	{
		bool isNegative = (int_3 & int.MinValue) != 0;
		byte scale = (byte)(int_3 >> 16);
		return new decimal(int_0, int_1, int_2, isNegative, scale);
	}

	// Token: 0x0600015F RID: 351 RVA: 0x0003F8D4 File Offset: 0x0003DAD4
	internal static decimal Method0212(byte[] byte_0)
	{
		int int_ = (int)byte_0[0] | (int)byte_0[1] << 8 | (int)byte_0[2] << 16 | (int)byte_0[3] << 24;
		int int_2 = (int)byte_0[4] | (int)byte_0[5] << 8 | (int)byte_0[6] << 16 | (int)byte_0[7] << 24;
		int int_3 = (int)byte_0[8] | (int)byte_0[9] << 8 | (int)byte_0[10] << 16 | (int)byte_0[11] << 24;
		int int_4 = (int)byte_0[12] | (int)byte_0[13] << 8 | (int)byte_0[14] << 16 | (int)byte_0[15] << 24;
		return GClass32.Method0211(int_, int_2, int_3, int_4);
	}

	// Token: 0x06000160 RID: 352 RVA: 0x0003F950 File Offset: 0x0003DB50
	public string Method0213()
	{
		int num = 0;
		this.Method0219();
		int num2 = this.Method0222();
		if (num2 < 0)
		{
			throw new IOException();
		}
		if (num2 == 0)
		{
			return string.Empty;
		}
		if (this.byteArray3 == null)
		{
			this.byteArray3 = new byte[128];
		}
		if (this.charArray3 == null)
		{
			this.charArray3 = new char[this.number5];
		}
		StringBuilder stringBuilder = null;
		int chars;
		for (;;)
		{
			int int_ = (num2 - num > 128) ? 128 : (num2 - num);
			int num3 = this._recoveredType01500075.Method0895(this.byteArray3, 0, int_);
			if (num3 == 0)
			{
				goto IL_D3;
			}
			chars = this.decoder.GetChars(this.byteArray3, 0, num3, this.charArray3, 0);
			if (num == 0 && num3 == num2)
			{
				break;
			}
			if (stringBuilder == null)
			{
				stringBuilder = new StringBuilder(num2);
			}
			stringBuilder.Append(this.charArray3, 0, chars);
			num += num3;
			if (num >= num2)
			{
				goto Block_9;
			}
		}
		return new string(this.charArray3, 0, chars);
		Block_9:
		return stringBuilder.ToString();
		IL_D3:
		throw new Exception();
	}

	// Token: 0x06000161 RID: 353 RVA: 0x0003FA4C File Offset: 0x0003DC4C
	public int Method0214(char[] char_0, int int_0, int int_1)
	{
		if (char_0 == null)
		{
			throw new ArgumentNullException("#=zMcx_QXg=", "ArgumentNull_Buffer");
		}
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (char_0.Length - int_0 < int_1)
		{
			throw new ArgumentException();
		}
		this.Method0219();
		return this.Method0215(char_0, int_0, int_1);
	}

	// Token: 0x06000162 RID: 354 RVA: 0x0003FAA0 File Offset: 0x0003DCA0
	private int Method0215(char[] char_0, int int_0, int int_1)
	{
		int i = int_1;
		if (this.byteArray3 == null)
		{
			this.byteArray3 = new byte[128];
		}
		while (i > 0)
		{
			int num = i;
			if (this.flag2)
			{
				num <<= 1;
			}
			if (num > 128)
			{
				num = 128;
			}
			int chars;
			if (this.flag3)
			{
				GClass385 gclass = (GClass385)this._recoveredType01500075;
				int byteIndex = gclass.Method0888();
				num = gclass.Method0889(num);
				if (num == 0)
				{
					return int_1 - i;
				}
				chars = this.decoder.GetChars(gclass.GetByteArray0534_886(), byteIndex, num, char_0, int_0);
			}
			else
			{
				num = this._recoveredType01500075.Method0895(this.byteArray3, 0, num);
				if (num == 0)
				{
					return int_1 - i;
				}
				chars = this.decoder.GetChars(this.byteArray3, 0, num, char_0, int_0);
			}
			i -= chars;
			int_0 += chars;
		}
		return int_1;
	}

	// Token: 0x06000163 RID: 355 RVA: 0x0003FB78 File Offset: 0x0003DD78
	private int Method0216()
	{
		int num = 0;
		long num2 = 0L;
		long num3 = 0L;
		num3 = num2;
		if (this._recoveredType01500075.GetFlag0541_881())
		{
			num3 = this._recoveredType01500075.Method0893();
		}
		if (this.byteArray3 == null)
		{
			this.byteArray3 = new byte[128];
		}
		if (this.charArray2 == null)
		{
			this.charArray2 = new char[1];
		}
		while (num == 0)
		{
			int num4 = (!this.flag2) ? 1 : 2;
			int num5 = this._recoveredType01500075.Method0896();
			this.byteArray3[0] = (byte)num5;
			if (num5 == -1)
			{
				num4 = 0;
			}
			if (num4 == 2)
			{
				num5 = this._recoveredType01500075.Method0896();
				this.byteArray3[1] = (byte)num5;
				if (num5 == -1)
				{
					num4 = 1;
				}
			}
			if (num4 == 0)
			{
				return -1;
			}
			try
			{
				num = this.decoder.GetChars(this.byteArray3, 0, num4, this.charArray2, 0);
			}
			catch
			{
				if (this._recoveredType01500075.GetFlag0541_881())
				{
					this._recoveredType01500075.Method0897(num3 - this._recoveredType01500075.Method0893(), 1);
				}
				throw;
			}
		}
		if (num == 0)
		{
			return -1;
		}
		return (int)this.charArray2[0];
	}

	// Token: 0x06000164 RID: 356 RVA: 0x0003FCA4 File Offset: 0x0003DEA4
	public char[] Method0217(int int_0)
	{
		this.Method0219();
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		char[] array = new char[int_0];
		int num = this.Method0215(array, 0, int_0);
		if (num != int_0)
		{
			char[] array2 = new char[num];
			Buffer.BlockCopy(array, 0, array2, 0, 2 * num);
			array = array2;
		}
		return array;
	}

	// Token: 0x06000165 RID: 357 RVA: 0x0003FCEC File Offset: 0x0003DEEC
	public int Method0218(byte[] byte_0, int int_0, int int_1)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException();
		}
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (byte_0.Length - int_0 < int_1)
		{
			throw new ArgumentException();
		}
		this.Method0219();
		return this._recoveredType01500075.Method0895(byte_0, int_0, int_1);
	}

	// Token: 0x06000166 RID: 358 RVA: 0x000073AC File Offset: 0x000055AC
	private void Method0219()
	{
		if (this._recoveredType01500075 == null)
		{
			throw new Exception();
		}
	}

	// Token: 0x06000167 RID: 359 RVA: 0x0003FD38 File Offset: 0x0003DF38
	public byte[] Method0220(int int_0)
	{
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		this.Method0219();
		byte[] array = new byte[int_0];
		int num = 0;
		do
		{
			int num2 = this._recoveredType01500075.Method0895(array, num, int_0);
			if (num2 == 0)
			{
				break;
			}
			num += num2;
			int_0 -= num2;
		}
		while (int_0 > 0);
		if (num != array.Length)
		{
			byte[] array2 = new byte[num];
			Buffer.BlockCopy(array, 0, array2, 0, num);
			array = array2;
		}
		return array;
	}

	// Token: 0x06000168 RID: 360 RVA: 0x0003FD9C File Offset: 0x0003DF9C
	private void Method0221(int int_0)
	{
		this.Method0219();
		int num = 0;
		int num2;
		if (int_0 != 1)
		{
			for (;;)
			{
				num2 = this._recoveredType01500075.Method0895(this.byteArray2, num, int_0 - num);
				if (num2 == 0)
				{
					break;
				}
				num += num2;
				if (num >= int_0)
				{
					return;
				}
			}
			throw new Exception();
		}
		num2 = this._recoveredType01500075.Method0896();
		if (num2 == -1)
		{
			throw new Exception();
		}
		this.byteArray2[0] = (byte)num2;
	}

	// Token: 0x06000169 RID: 361 RVA: 0x0003FE00 File Offset: 0x0003E000
	internal int Method0222()
	{
		int num = 0;
		int num2 = 0;
		while (num2 != 35)
		{
			byte b = this.Method0208();
			num |= (int)(b & 127) << num2;
			num2 += 7;
			if ((b & 128) == 0)
			{
				return num;
			}
		}
		throw new FormatException();
	}

	// Token: 0x0600016A RID: 362 RVA: 0x0003FE40 File Offset: 0x0003E040
	public int Method0223()
	{
		if (this.flag3)
		{
			return ((GClass385)this._recoveredType01500075).Method0903();
		}
		this.Method0221(4);
		return (int)this.byteArray2[1] << 24 | (int)this.byteArray2[0] | (int)this.byteArray2[2] << 8 | (int)this.byteArray2[3] << 16;
	}

	// Token: 0x0600016B RID: 363 RVA: 0x000073BC File Offset: 0x000055BC
	public uint Method0224()
	{
		this.Method0221(4);
		return (uint)((int)this.byteArray2[3] << 24 | (int)this.byteArray2[1] << 8 | (int)this.byteArray2[2] << 16 | (int)this.byteArray2[0]);
	}

	// Token: 0x0600016C RID: 364 RVA: 0x0003FE98 File Offset: 0x0003E098
	public long Method0225()
	{
		this.Method0221(8);
		byte[] array = this.byteArray2;
		return (long)((ulong)((int)array[7] << 24 | (int)array[3] | (int)array[5] << 16 | (int)array[4] << 8) | (ulong)((ulong)((long)((int)array[0] << 8 | (int)array[6] << 16 | (int)array[2] | (int)array[1] << 24)) << 32));
	}

	// Token: 0x0600016D RID: 365 RVA: 0x0003FEE8 File Offset: 0x0003E0E8
	public ulong Method0226()
	{
		this.Method0221(8);
		byte[] array = this.byteArray2;
		return (ulong)((int)array[5] << 8 | (int)array[0] | (int)array[7] << 24 | (int)array[3] << 16) | (ulong)((ulong)((long)((int)array[2] << 8 | (int)array[6] << 24 | (int)array[1] | (int)array[4] << 16)) << 32);
	}

	// Token: 0x0600016E RID: 366 RVA: 0x0003FF38 File Offset: 0x0003E138
	public short Method0227()
	{
		this.Method0221(2);
		byte[] array = this.byteArray2;
		return (short)((int)array[0] << 8 | (int)array[1]);
	}

	// Token: 0x0600016F RID: 367 RVA: 0x0003FF60 File Offset: 0x0003E160
	public ushort Method0228()
	{
		this.Method0221(2);
		byte[] array = this.byteArray2;
		return (ushort)((int)array[0] << 8 | (int)array[1]);
	}

	// Token: 0x06000170 RID: 368 RVA: 0x0003FF88 File Offset: 0x0003E188
	private byte[] Method0229()
	{
		byte[] array = this.byteArray4;
		if (array == null)
		{
			array = (this.byteArray4 = new byte[16]);
		}
		return array;
	}

	// Token: 0x06000171 RID: 369 RVA: 0x0003FFB4 File Offset: 0x0003E1B4
	public float Method0230()
	{
		this.Method0221(4);
		byte[] array = this.byteArray2;
		byte[] array2 = this.Method0229();
		array2[3] = array[3];
		array2[1] = array[1];
		array2[2] = array[2];
		array2[0] = array[0];
		return this.Method0233(array2).ReadSingle();
	}

	// Token: 0x06000172 RID: 370 RVA: 0x0003FFFC File Offset: 0x0003E1FC
	public double Method0231()
	{
		this.Method0221(8);
		byte[] array = this.byteArray2;
		byte[] array2 = this.Method0229();
		array2[2] = array[0];
		array2[4] = array[2];
		array2[7] = array[4];
		array2[1] = array[7];
		array2[5] = array[1];
		array2[6] = array[6];
		array2[0] = array[5];
		array2[3] = array[3];
		return this.Method0233(array2).ReadDouble();
	}

	// Token: 0x06000173 RID: 371 RVA: 0x0004005C File Offset: 0x0003E25C
	public decimal Method0232()
	{
		this.Method0221(16);
		byte[] array = this.byteArray2;
		byte[] array2 = this.Method0229();
		array2[9] = array[6];
		array2[8] = array[9];
		array2[5] = array[4];
		array2[1] = array[15];
		array2[6] = array[7];
		array2[13] = array[12];
		array2[2] = array[13];
		array2[12] = array[10];
		array2[15] = array[2];
		array2[0] = array[3];
		array2[11] = array[5];
		array2[10] = array[0];
		array2[3] = array[8];
		array2[14] = array[14];
		array2[7] = array[1];
		array2[4] = array[11];
		return GClass32.Method0212(array2);
	}

	// Token: 0x06000174 RID: 372 RVA: 0x000400F4 File Offset: 0x0003E2F4
	private BinaryReader Method0233(byte[] byte_0)
	{
		MemoryStream memoryStream = this.memoryStream2;
		BinaryReader binaryReader = this.binaryReader2;
		if (memoryStream == null)
		{
			memoryStream = (this.memoryStream2 = new MemoryStream(8));
			binaryReader = (this.binaryReader2 = new BinaryReader(memoryStream));
		}
		else
		{
			binaryReader.BaseStream.Position = 0L;
		}
		memoryStream.Write(byte_0, 0, byte_0.Length);
		memoryStream.Position = 0L;
		return binaryReader;
	}

	// Token: 0x04000081 RID: 129
	private GClass384 _recoveredType01500075;

	// Token: 0x04000082 RID: 130
	private byte[] byteArray2;

	// Token: 0x04000083 RID: 131
	private Decoder decoder;

	// Token: 0x04000084 RID: 132
	private byte[] byteArray3;

	// Token: 0x04000085 RID: 133
	private char[] charArray2;

	// Token: 0x04000086 RID: 134
	private char[] charArray3;

	// Token: 0x04000087 RID: 135
	private int number5;

	// Token: 0x04000088 RID: 136
	private bool flag2;

	// Token: 0x04000089 RID: 137
	private bool flag3;

	// Token: 0x0400008A RID: 138
	private byte[] byteArray4;

	// Token: 0x0400008B RID: 139
	private MemoryStream memoryStream2;

	// Token: 0x0400008C RID: 140
	private BinaryReader binaryReader2;
}
