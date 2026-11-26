using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000314 RID: 788
[ComVisible(false)]
public sealed class GStream7 : Stream
{
	// Token: 0x17000110 RID: 272
	// (get) Token: 0x0600179E RID: 6046 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanRead
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x0600179F RID: 6047 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanSeek
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000112 RID: 274
	// (get) Token: 0x060017A0 RID: 6048 RVA: 0x00014E95 File Offset: 0x00013095
	public override bool CanWrite
	{
		get
		{
			return this.stream2.CanWrite;
		}
	}

	// Token: 0x17000113 RID: 275
	// (get) Token: 0x060017A1 RID: 6049 RVA: 0x00014EA2 File Offset: 0x000130A2
	public override long Length
	{
		get
		{
			return this.stream2.Length;
		}
	}

	// Token: 0x17000114 RID: 276
	// (get) Token: 0x060017A2 RID: 6050 RVA: 0x00014EAF File Offset: 0x000130AF
	// (set) Token: 0x060017A3 RID: 6051 RVA: 0x00014EBC File Offset: 0x000130BC
	public override long Position
	{
		get
		{
			return this.stream2.Position;
		}
		set
		{
			throw new NotSupportedException("BZip2OutputStream position cannot be set");
		}
	}

	// Token: 0x060017A4 RID: 6052 RVA: 0x00014EC8 File Offset: 0x000130C8
	public GStream7(Stream stream_0) : this(stream_0, 9)
	{
	}

	// Token: 0x060017A5 RID: 6053 RVA: 0x0007BDF4 File Offset: 0x00079FF4
	public GStream7(Stream stream_0, int int_0)
	{
		this.Method11036(stream_0);
		this.number15 = 50;
		if (int_0 > 9)
		{
			int_0 = 9;
		}
		if (int_0 < 1)
		{
			int_0 = 1;
		}
		this.number9 = int_0;
		this.Method11051();
		this.Method11032();
		this.Method11033();
	}

	// Token: 0x060017A6 RID: 6054 RVA: 0x0007BED0 File Offset: 0x0007A0D0
	~GStream7()
	{
		this.Dispose(false);
	}

	// Token: 0x060017A7 RID: 6055 RVA: 0x00014ED3 File Offset: 0x000130D3
	public bool _0002_2007_2005_2009_2005_2004_2001_2009_2007_2008_200A_2005_2009_2002_200B_2008_2004()
	{
		return this.flag2;
	}

	// Token: 0x060017A8 RID: 6056 RVA: 0x00014EDB File Offset: 0x000130DB
	public void _0006_2001_2009_200A_200B_2003_2006_2003_2006_2001_2001_2009_200B_2007_2003(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x060017A9 RID: 6057 RVA: 0x00014EE4 File Offset: 0x000130E4
	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException("BZip2OutputStream Seek not supported");
	}

	// Token: 0x060017AA RID: 6058 RVA: 0x00014EF0 File Offset: 0x000130F0
	public override void SetLength(long value)
	{
		throw new NotSupportedException("BZip2OutputStream SetLength not supported");
	}

	// Token: 0x060017AB RID: 6059 RVA: 0x00014EFC File Offset: 0x000130FC
	public override int ReadByte()
	{
		throw new NotSupportedException("BZip2OutputStream ReadByte not supported");
	}

	// Token: 0x060017AC RID: 6060 RVA: 0x00014F08 File Offset: 0x00013108
	public override int Read(byte[] array, int offset, int count)
	{
		throw new NotSupportedException("BZip2OutputStream Read not supported");
	}

	// Token: 0x060017AD RID: 6061 RVA: 0x0007BF00 File Offset: 0x0007A100
	public override void Write(byte[] array, int offset, int count)
	{
		if (array == null)
		{
			throw new ArgumentNullException("#=zpMJwVYM=");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("#=zJ_sgkP4=");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=");
		}
		if (array.Length - offset < count)
		{
			throw new ArgumentException("Offset/count out of range");
		}
		for (int i = 0; i < count; i++)
		{
			this.WriteByte(array[offset + i]);
		}
	}

	// Token: 0x060017AE RID: 6062 RVA: 0x0007BF64 File Offset: 0x0007A164
	public override void WriteByte(byte value)
	{
		int num = (256 + (int)value) % 256;
		if (this.number19 != -1)
		{
			if (this.number19 != num)
			{
				this.Method11031();
				this.number20 = 1;
				this.number19 = num;
				return;
			}
			this.number20++;
			if (this.number20 > 254)
			{
				this.Method11031();
				this.number19 = -1;
				this.number20 = 0;
				return;
			}
		}
		else
		{
			this.number19 = num;
			this.number20++;
		}
	}

	// Token: 0x060017AF RID: 6063 RVA: 0x00014F14 File Offset: 0x00013114
	public override void Close()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060017B0 RID: 6064 RVA: 0x0007BFEC File Offset: 0x0007A1EC
	private void Method11030()
	{
		this.number13 = 0;
		for (int i = 0; i < 256; i++)
		{
			if (this.flagArray[i])
			{
				this.charArray2[this.number13] = (char)i;
				this.charArray3[i] = (char)this.number13;
				this.number13++;
			}
		}
	}

	// Token: 0x060017B1 RID: 6065 RVA: 0x0007C048 File Offset: 0x0007A248
	private void Method11031()
	{
		if (this.number7 >= this.number23)
		{
			this.Method11034();
			this.Method11033();
			this.Method11031();
			return;
		}
		this.flagArray[this.number19] = true;
		for (int i = 0; i < this.number20; i++)
		{
			this._recoveredType17158731.Method90912(this.number19);
		}
		switch (this.number20)
		{
		case 1:
			this.number7++;
			this.byteArray2[this.number7 + 1] = (byte)this.number19;
			return;
		case 2:
			this.number7++;
			this.byteArray2[this.number7 + 1] = (byte)this.number19;
			this.number7++;
			this.byteArray2[this.number7 + 1] = (byte)this.number19;
			return;
		case 3:
			this.number7++;
			this.byteArray2[this.number7 + 1] = (byte)this.number19;
			this.number7++;
			this.byteArray2[this.number7 + 1] = (byte)this.number19;
			this.number7++;
			this.byteArray2[this.number7 + 1] = (byte)this.number19;
			return;
		default:
			this.flagArray[this.number20 - 4] = true;
			this.number7++;
			this.byteArray2[this.number7 + 1] = (byte)this.number19;
			this.number7++;
			this.byteArray2[this.number7 + 1] = (byte)this.number19;
			this.number7++;
			this.byteArray2[this.number7 + 1] = (byte)this.number19;
			this.number7++;
			this.byteArray2[this.number7 + 1] = (byte)this.number19;
			this.number7++;
			this.byteArray2[this.number7 + 1] = (byte)(this.number20 - 4);
			return;
		}
	}

	// Token: 0x060017B2 RID: 6066 RVA: 0x00014F23 File Offset: 0x00013123
	public int _0008_2005_2000_2008_2005_2002_2004_2008_2000_2007_2004_2009_2004_2007_200B_2007_2008_2003()
	{
		return this.number10;
	}

	// Token: 0x060017B3 RID: 6067 RVA: 0x0007C268 File Offset: 0x0007A468
	protected override void Dispose(bool disposing)
	{
		try
		{
			base.Dispose(disposing);
			if (!this.flag5)
			{
				this.flag5 = true;
				if (this.number20 > 0)
				{
					this.Method11031();
				}
				this.number19 = -1;
				this.Method11034();
				this.Method11035();
				this.Flush();
			}
		}
		finally
		{
			if (disposing && this._0002_2007_2005_2009_2005_2004_2001_2009_2007_2008_200A_2005_2009_2002_200B_2008_2004())
			{
				this.stream2.Close();
			}
		}
	}

	// Token: 0x060017B4 RID: 6068 RVA: 0x00014F2B File Offset: 0x0001312B
	public override void Flush()
	{
		this.stream2.Flush();
	}

	// Token: 0x060017B5 RID: 6069 RVA: 0x00014F38 File Offset: 0x00013138
	private void Method11032()
	{
		this.number10 = 0;
		this.number18 = 0;
		this.Method11039(66);
		this.Method11039(90);
		this.Method11039(104);
		this.Method11039(48 + this.number9);
		this.number22 = 0U;
	}

	// Token: 0x060017B6 RID: 6070 RVA: 0x0007C2DC File Offset: 0x0007A4DC
	private void Method11033()
	{
		this._recoveredType17158731.SetNumber7041_9090();
		this.number7 = -1;
		for (int i = 0; i < 256; i++)
		{
			this.flagArray[i] = false;
		}
		this.number23 = 100000 * this.number9 - 20;
	}

	// Token: 0x060017B7 RID: 6071 RVA: 0x0007C32C File Offset: 0x0007A52C
	private void Method11034()
	{
		if (this.number7 >= 0)
		{
			this.number21 = (uint)this._recoveredType17158731.GetNumber7041_9089();
			this.number22 = (this.number22 << 1 | this.number22 >> 31);
			this.number22 ^= this.number21;
			this.Method11049();
			this.Method11039(49);
			this.Method11039(65);
			this.Method11039(89);
			this.Method11039(38);
			this.Method11039(83);
			this.Method11039(89);
			this.Method11040((int)this.number21);
			if (this.flag3)
			{
				this.Method11038(1, 1);
				this.number18++;
			}
			else
			{
				this.Method11038(1, 0);
			}
			this.Method11043();
		}
	}

	// Token: 0x060017B8 RID: 6072 RVA: 0x0007C3F4 File Offset: 0x0007A5F4
	private void Method11035()
	{
		this.Method11039(23);
		this.Method11039(114);
		this.Method11039(69);
		this.Method11039(56);
		this.Method11039(80);
		this.Method11039(144);
		this.Method11040((int)this.number22);
		this.Method11037();
	}

	// Token: 0x060017B9 RID: 6073 RVA: 0x00014F76 File Offset: 0x00013176
	private void Method11036(Stream stream_0)
	{
		this.stream2 = stream_0;
		this.number12 = 0;
		this.number11 = 0;
		this.number10 = 0;
	}

	// Token: 0x060017BA RID: 6074 RVA: 0x0007C448 File Offset: 0x0007A648
	private void Method11037()
	{
		while (this.number12 > 0)
		{
			int num = this.number11 >> 24;
			this.stream2.WriteByte((byte)num);
			this.number11 <<= 8;
			this.number12 -= 8;
			this.number10++;
		}
	}

	// Token: 0x060017BB RID: 6075 RVA: 0x0007C4A4 File Offset: 0x0007A6A4
	private void Method11038(int int_0, int int_1)
	{
		while (this.number12 >= 8)
		{
			int num = this.number11 >> 24;
			this.stream2.WriteByte((byte)num);
			this.number11 <<= 8;
			this.number12 -= 8;
			this.number10++;
		}
		this.number11 |= int_1 << 32 - this.number12 - int_0;
		this.number12 += int_0;
	}

	// Token: 0x060017BC RID: 6076 RVA: 0x00014F94 File Offset: 0x00013194
	private void Method11039(int int_0)
	{
		this.Method11038(8, int_0);
	}

	// Token: 0x060017BD RID: 6077 RVA: 0x0007C52C File Offset: 0x0007A72C
	private void Method11040(int int_0)
	{
		this.Method11038(8, int_0 >> 24 & 255);
		this.Method11038(8, int_0 >> 16 & 255);
		this.Method11038(8, int_0 >> 8 & 255);
		this.Method11038(8, int_0 & 255);
	}

	// Token: 0x060017BE RID: 6078 RVA: 0x00014F9E File Offset: 0x0001319E
	private void Method11041(int int_0, int int_1)
	{
		this.Method11038(int_0, int_1);
	}

	// Token: 0x060017BF RID: 6079 RVA: 0x0007C57C File Offset: 0x0007A77C
	private void Method11042()
	{
		char[][] array = new char[6][];
		for (int i = 0; i < 6; i++)
		{
			array[i] = new char[258];
		}
		int num = 0;
		int num2 = this.number13 + 2;
		for (int j = 0; j < 6; j++)
		{
			for (int k = 0; k < num2; k++)
			{
				array[j][k] = '\u000f';
			}
		}
		if (this.number14 <= 0)
		{
			GStream7.Method11053();
		}
		int num3 = (this.number14 < 200) ? 2 : ((this.number14 < 600) ? 3 : ((this.number14 < 1200) ? 4 : ((this.number14 >= 2400) ? 6 : 5)));
		int l = num3;
		int num4 = this.number14;
		int m = 0;
		while (l > 0)
		{
			int num5 = num4 / l;
			int num6 = 0;
			int num7 = m - 1;
			while (num6 < num5 && num7 < num2 - 1)
			{
				num7++;
				num6 += this.numberArray6[num7];
			}
			if (num7 > m && l != num3 && l != 1 && (num3 - l) % 2 == 1)
			{
				num6 -= this.numberArray6[num7];
				num7--;
			}
			for (int n = 0; n < num2; n++)
			{
				if (n >= m && n <= num7)
				{
					array[l - 1][n] = '\0';
				}
				else
				{
					array[l - 1][n] = '\u000f';
				}
			}
			l--;
			m = num7 + 1;
			num4 -= num6;
		}
		int[][] array2 = new int[6][];
		for (int num8 = 0; num8 < 6; num8++)
		{
			array2[num8] = new int[258];
		}
		int[] array3 = new int[6];
		short[] array4 = new short[6];
		for (int num9 = 0; num9 < 4; num9++)
		{
			for (int num10 = 0; num10 < num3; num10++)
			{
				array3[num10] = 0;
			}
			for (int num11 = 0; num11 < num3; num11++)
			{
				for (int num12 = 0; num12 < num2; num12++)
				{
					array2[num11][num12] = 0;
				}
			}
			num = 0;
			int num13 = 0;
			int num14;
			for (m = 0; m < this.number14; m = num14 + 1)
			{
				num14 = m + 50 - 1;
				if (num14 >= this.number14)
				{
					num14 = this.number14 - 1;
				}
				for (int num15 = 0; num15 < num3; num15++)
				{
					array4[num15] = 0;
				}
				if (num3 == 6)
				{
					short num16 = 0;
					short num17 = 0;
					short num18 = 0;
					short num19 = 0;
					short num20 = 0;
					short num21 = 0;
					short num22 = num16;
					for (int num23 = m; num23 <= num14; num23++)
					{
						short num24 = this.int16Array[num23];
						num22 += (short)array[0][(int)num24];
						num21 += (short)array[1][(int)num24];
						num20 += (short)array[2][(int)num24];
						num19 += (short)array[3][(int)num24];
						num18 += (short)array[4][(int)num24];
						num17 += (short)array[5][(int)num24];
					}
					array4[0] = num22;
					array4[1] = num21;
					array4[2] = num20;
					array4[3] = num19;
					array4[4] = num18;
					array4[5] = num17;
				}
				else
				{
					for (int num25 = m; num25 <= num14; num25++)
					{
						short num26 = this.int16Array[num25];
						for (int num27 = 0; num27 < num3; num27++)
						{
							short[] array5 = array4;
							int num28 = num27;
							array5[num28] += (short)array[num27][(int)num26];
						}
					}
				}
				int num29 = 999999999;
				int num30 = -1;
				for (int num31 = 0; num31 < num3; num31++)
				{
					if ((int)array4[num31] < num29)
					{
						num29 = (int)array4[num31];
						num30 = num31;
					}
				}
				num13 += num29;
				array3[num30]++;
				this.charArray4[num] = (char)num30;
				num++;
				for (int num32 = m; num32 <= num14; num32++)
				{
					array2[num30][(int)this.int16Array[num32]]++;
				}
			}
			for (int num33 = 0; num33 < num3; num33++)
			{
				GStream7.Method11054(array[num33], array2[num33], num2, 20);
			}
		}
		if (num3 >= 8)
		{
			GStream7.Method11053();
		}
		if (num >= 32768 || num > 18002)
		{
			GStream7.Method11053();
		}
		char[] array6 = new char[6];
		for (int num34 = 0; num34 < num3; num34++)
		{
			array6[num34] = (char)num34;
		}
		for (int num35 = 0; num35 < num; num35++)
		{
			char c = this.charArray4[num35];
			int num36 = 0;
			char c2 = array6[0];
			while (c != c2)
			{
				num36++;
				char c3 = c2;
				c2 = array6[num36];
				array6[num36] = c3;
			}
			array6[0] = c2;
			this.charArray5[num35] = (char)num36;
		}
		int[][] array7 = new int[6][];
		for (int num37 = 0; num37 < 6; num37++)
		{
			array7[num37] = new int[258];
		}
		for (int num38 = 0; num38 < num3; num38++)
		{
			int num39 = 32;
			int num40 = 0;
			for (int num41 = 0; num41 < num2; num41++)
			{
				if ((int)array[num38][num41] > num40)
				{
					num40 = (int)array[num38][num41];
				}
				if ((int)array[num38][num41] < num39)
				{
					num39 = (int)array[num38][num41];
				}
			}
			if (num40 > 20)
			{
				GStream7.Method11053();
			}
			if (num39 < 1)
			{
				GStream7.Method11053();
			}
			GStream7.Method11055(array7[num38], array[num38], num39, num40, num2);
		}
		bool[] array8 = new bool[16];
		for (int num42 = 0; num42 < 16; num42++)
		{
			array8[num42] = false;
			for (int num43 = 0; num43 < 16; num43++)
			{
				if (this.flagArray[num42 * 16 + num43])
				{
					array8[num42] = true;
				}
			}
		}
		for (int num44 = 0; num44 < 16; num44++)
		{
			if (array8[num44])
			{
				this.Method11038(1, 1);
			}
			else
			{
				this.Method11038(1, 0);
			}
		}
		for (int num45 = 0; num45 < 16; num45++)
		{
			if (array8[num45])
			{
				for (int num46 = 0; num46 < 16; num46++)
				{
					if (this.flagArray[num45 * 16 + num46])
					{
						this.Method11038(1, 1);
					}
					else
					{
						this.Method11038(1, 0);
					}
				}
			}
		}
		this.Method11038(3, num3);
		this.Method11038(15, num);
		for (int num47 = 0; num47 < num; num47++)
		{
			for (int num48 = 0; num48 < (int)this.charArray5[num47]; num48++)
			{
				this.Method11038(1, 1);
			}
			this.Method11038(1, 0);
		}
		for (int num49 = 0; num49 < num3; num49++)
		{
			int num50 = (int)array[num49][0];
			this.Method11038(5, num50);
			for (int num51 = 0; num51 < num2; num51++)
			{
				while (num50 < (int)array[num49][num51])
				{
					this.Method11038(2, 2);
					num50++;
				}
				while (num50 > (int)array[num49][num51])
				{
					this.Method11038(2, 3);
					num50--;
				}
				this.Method11038(1, 0);
			}
		}
		int num52 = 0;
		m = 0;
		while (m < this.number14)
		{
			int num53 = m + 50 - 1;
			if (num53 >= this.number14)
			{
				num53 = this.number14 - 1;
			}
			for (int num54 = m; num54 <= num53; num54++)
			{
				this.Method11038((int)array[(int)this.charArray4[num52]][(int)this.int16Array[num54]], array7[(int)this.charArray4[num52]][(int)this.int16Array[num54]]);
			}
			m = num53 + 1;
			num52++;
		}
		if (num52 != num)
		{
			GStream7.Method11053();
		}
	}

	// Token: 0x060017C0 RID: 6080 RVA: 0x00014FA8 File Offset: 0x000131A8
	private void Method11043()
	{
		this.Method11041(24, this.number8);
		this.Method11052();
		this.Method11042();
	}

	// Token: 0x060017C1 RID: 6081 RVA: 0x0007CC94 File Offset: 0x0007AE94
	private void Method11044(int int_0, int int_1, int int_2)
	{
		int num = int_1 - int_0 + 1;
		if (num < 2)
		{
			return;
		}
		int i = 0;
		while (this.numberArray2[i] < num)
		{
			i++;
		}
		for (i--; i >= 0; i--)
		{
			int num2 = this.numberArray2[i];
			int j = int_0 + num2;
			while (j <= int_1)
			{
				int num3 = this.numberArray4[j];
				int num4 = j;
				while (this.Method11050(this.numberArray4[num4 - num2] + int_2, num3 + int_2))
				{
					this.numberArray4[num4] = this.numberArray4[num4 - num2];
					num4 -= num2;
					if (num4 <= int_0 + num2 - 1)
					{
						break;
					}
				}
				this.numberArray4[num4] = num3;
				j++;
				if (j > int_1)
				{
					break;
				}
				num3 = this.numberArray4[j];
				num4 = j;
				while (this.Method11050(this.numberArray4[num4 - num2] + int_2, num3 + int_2))
				{
					this.numberArray4[num4] = this.numberArray4[num4 - num2];
					num4 -= num2;
					if (num4 <= int_0 + num2 - 1)
					{
						break;
					}
				}
				this.numberArray4[num4] = num3;
				j++;
				if (j > int_1)
				{
					break;
				}
				num3 = this.numberArray4[j];
				num4 = j;
				while (this.Method11050(this.numberArray4[num4 - num2] + int_2, num3 + int_2))
				{
					this.numberArray4[num4] = this.numberArray4[num4 - num2];
					num4 -= num2;
					if (num4 <= int_0 + num2 - 1)
					{
						break;
					}
				}
				this.numberArray4[num4] = num3;
				j++;
				if (this.number16 > this.number17 && this.flag4)
				{
					return;
				}
			}
		}
	}

	// Token: 0x060017C2 RID: 6082 RVA: 0x0007CE1C File Offset: 0x0007B01C
	private void Method11045(int int_0, int int_1, int int_2)
	{
		while (int_2 > 0)
		{
			int num = this.numberArray4[int_0];
			this.numberArray4[int_0] = this.numberArray4[int_1];
			this.numberArray4[int_1] = num;
			int_0++;
			int_1++;
			int_2--;
		}
	}

	// Token: 0x060017C3 RID: 6083 RVA: 0x0007CE64 File Offset: 0x0007B064
	private void Method11046(int int_0, int int_1, int int_2)
	{
		GStream7.GStruct56[] array = new GStream7.GStruct56[1000];
		array[0].number = int_0;
		array[0].number2 = int_1;
		array[0].number3 = int_2;
		int i = 1;
		while (i > 0)
		{
			if (i >= 1000)
			{
				GStream7.Method11053();
			}
			i--;
			int number = array[i].number;
			int number2 = array[i].number2;
			int number3 = array[i].number3;
			if (number2 - number >= 20 && number3 <= 10)
			{
				int num = (int)GStream7.Method11056(this.byteArray2[this.numberArray4[number] + number3 + 1], this.byteArray2[this.numberArray4[number2] + number3 + 1], this.byteArray2[this.numberArray4[number + number2 >> 1] + number3 + 1]);
				int j;
				int num2 = j = number;
				int num4;
				int num3 = num4 = number2;
				for (;;)
				{
					if (j <= num4)
					{
						int num5 = (int)this.byteArray2[this.numberArray4[j] + number3 + 1] - num;
						if (num5 == 0)
						{
							int num6 = this.numberArray4[j];
							this.numberArray4[j] = this.numberArray4[num2];
							this.numberArray4[num2] = num6;
							num2++;
							j++;
							continue;
						}
						if (num5 <= 0)
						{
							j++;
							continue;
						}
					}
					while (j <= num4)
					{
						int num5 = (int)this.byteArray2[this.numberArray4[num4] + number3 + 1] - num;
						if (num5 == 0)
						{
							int num7 = this.numberArray4[num4];
							this.numberArray4[num4] = this.numberArray4[num3];
							this.numberArray4[num3] = num7;
							num3--;
							num4--;
						}
						else
						{
							if (num5 < 0)
							{
								break;
							}
							num4--;
						}
					}
					if (j > num4)
					{
						break;
					}
					int num8 = this.numberArray4[j];
					this.numberArray4[j] = this.numberArray4[num4];
					this.numberArray4[num4] = num8;
					j++;
					num4--;
				}
				if (num3 < num2)
				{
					array[i].number = number;
					array[i].number2 = number2;
					array[i].number3 = number3 + 1;
					i++;
				}
				else
				{
					int num5 = (num2 - number < j - num2) ? (num2 - number) : (j - num2);
					this.Method11045(number, j - num5, num5);
					int num9 = (number2 - num3 < num3 - num4) ? (number2 - num3) : (num3 - num4);
					this.Method11045(j, number2 - num9 + 1, num9);
					num5 = number + j - num2 - 1;
					num9 = number2 - (num3 - num4) + 1;
					array[i].number = number;
					array[i].number2 = num5;
					array[i].number3 = number3;
					i++;
					array[i].number = num5 + 1;
					array[i].number2 = num9 - 1;
					array[i].number3 = number3 + 1;
					i++;
					array[i].number = num9;
					array[i].number2 = number2;
					array[i].number3 = number3;
					i++;
				}
			}
			else
			{
				this.Method11044(number, number2, number3);
				if (this.number16 > this.number17 && this.flag4)
				{
					return;
				}
			}
		}
	}

	// Token: 0x060017C4 RID: 6084 RVA: 0x0007D1B8 File Offset: 0x0007B3B8
	private void Method11047()
	{
		int[] array = new int[256];
		int[] array2 = new int[256];
		bool[] array3 = new bool[256];
		for (int i = 0; i < 20; i++)
		{
			this.byteArray2[this.number7 + i + 2] = this.byteArray2[i % (this.number7 + 1) + 1];
		}
		for (int j = 0; j <= this.number7 + 20; j++)
		{
			this.numberArray3[j] = 0;
		}
		this.byteArray2[0] = this.byteArray2[this.number7 + 1];
		if (this.number7 < 4000)
		{
			for (int k = 0; k <= this.number7; k++)
			{
				this.numberArray4[k] = k;
			}
			this.flag4 = false;
			this.number17 = 0;
			this.number16 = 0;
			this.Method11044(0, this.number7, 0);
			return;
		}
		int num = 0;
		for (int l = 0; l <= 255; l++)
		{
			array3[l] = false;
		}
		for (int m = 0; m <= 65536; m++)
		{
			this.numberArray5[m] = 0;
		}
		int num2 = (int)this.byteArray2[0];
		for (int n = 0; n <= this.number7; n++)
		{
			int num3 = (int)this.byteArray2[n + 1];
			this.numberArray5[(num2 << 8) + num3]++;
			num2 = num3;
		}
		for (int num4 = 1; num4 <= 65536; num4++)
		{
			this.numberArray5[num4] += this.numberArray5[num4 - 1];
		}
		num2 = (int)this.byteArray2[1];
		int num7;
		for (int num5 = 0; num5 < this.number7; num5++)
		{
			int num6 = (int)this.byteArray2[num5 + 2];
			num7 = (num2 << 8) + num6;
			num2 = num6;
			this.numberArray5[num7]--;
			this.numberArray4[this.numberArray5[num7]] = num5;
		}
		num7 = ((int)this.byteArray2[this.number7 + 1] << 8) + (int)this.byteArray2[1];
		this.numberArray5[num7]--;
		this.numberArray4[this.numberArray5[num7]] = this.number7;
		for (int num8 = 0; num8 <= 255; num8++)
		{
			array[num8] = num8;
		}
		int num9 = 1;
		do
		{
			num9 = 3 * num9 + 1;
		}
		while (num9 <= 256);
		do
		{
			num9 /= 3;
			for (int num10 = num9; num10 <= 255; num10++)
			{
				int num11 = array[num10];
				num7 = num10;
				while (this.numberArray5[array[num7 - num9] + 1 << 8] - this.numberArray5[array[num7 - num9] << 8] > this.numberArray5[num11 + 1 << 8] - this.numberArray5[num11 << 8])
				{
					array[num7] = array[num7 - num9];
					num7 -= num9;
					if (num7 <= num9 - 1)
					{
						break;
					}
				}
				array[num7] = num11;
			}
		}
		while (num9 != 1);
		for (int num12 = 0; num12 <= 255; num12++)
		{
			int num13 = array[num12];
			for (num7 = 0; num7 <= 255; num7++)
			{
				int num14 = (num13 << 8) + num7;
				if ((this.numberArray5[num14] & 2097152) != 2097152)
				{
					int num15 = this.numberArray5[num14] & -2097153;
					int num16 = (this.numberArray5[num14 + 1] & -2097153) - 1;
					if (num16 > num15)
					{
						this.Method11046(num15, num16, 2);
						num += num16 - num15 + 1;
						if (this.number16 > this.number17 && this.flag4)
						{
							return;
						}
					}
					this.numberArray5[num14] |= 2097152;
				}
			}
			array3[num13] = true;
			if (num12 < 255)
			{
				int num17 = this.numberArray5[num13 << 8] & -2097153;
				int num18 = (this.numberArray5[num13 + 1 << 8] & -2097153) - num17;
				int num19 = 0;
				while (num18 >> num19 > 65534)
				{
					num19++;
				}
				for (num7 = 0; num7 < num18; num7++)
				{
					int num20 = this.numberArray4[num17 + num7];
					int num21 = num7 >> num19;
					this.numberArray3[num20] = num21;
					if (num20 < 20)
					{
						this.numberArray3[num20 + this.number7 + 1] = num21;
					}
				}
				if (num18 - 1 >> num19 > 65535)
				{
					GStream7.Method11053();
				}
			}
			for (num7 = 0; num7 <= 255; num7++)
			{
				array2[num7] = (this.numberArray5[(num7 << 8) + num13] & -2097153);
			}
			for (num7 = (this.numberArray5[num13 << 8] & -2097153); num7 < (this.numberArray5[num13 + 1 << 8] & -2097153); num7++)
			{
				num2 = (int)this.byteArray2[this.numberArray4[num7]];
				if (!array3[num2])
				{
					this.numberArray4[array2[num2]] = ((this.numberArray4[num7] == 0) ? this.number7 : (this.numberArray4[num7] - 1));
					array2[num2]++;
				}
			}
			for (num7 = 0; num7 <= 255; num7++)
			{
				this.numberArray5[(num7 << 8) + num13] |= 2097152;
			}
		}
	}

	// Token: 0x060017C5 RID: 6085 RVA: 0x0007D718 File Offset: 0x0007B918
	private void Method11048()
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < 256; i++)
		{
			this.flagArray[i] = false;
		}
		for (int j = 0; j <= this.number7; j++)
		{
			if (num == 0)
			{
				num = GClass437.numberArray[num2];
				num2++;
				if (num2 == 512)
				{
					num2 = 0;
				}
			}
			num--;
			byte[] array = this.byteArray2;
			int num3 = j + 1;
			array[num3] ^= ((num == 1) ? 1 : 0);
			byte[] array2 = this.byteArray2;
			int num4 = j + 1;
			array2[num4] = array2[num4];
			this.flagArray[(int)this.byteArray2[j + 1]] = true;
		}
	}

	// Token: 0x060017C6 RID: 6086 RVA: 0x0007D7AC File Offset: 0x0007B9AC
	private void Method11049()
	{
		this.number17 = this.number15 * this.number7;
		this.number16 = 0;
		this.flag3 = false;
		this.flag4 = true;
		this.Method11047();
		if (this.number16 > this.number17 && this.flag4)
		{
			this.Method11048();
			this.number16 = 0;
			this.number17 = 0;
			this.flag3 = true;
			this.flag4 = false;
			this.Method11047();
		}
		this.number8 = -1;
		for (int i = 0; i <= this.number7; i++)
		{
			if (this.numberArray4[i] == 0)
			{
				this.number8 = i;
				IL_97:
				if (this.number8 == -1)
				{
					GStream7.Method11053();
				}
				return;
			}
		}
		goto IL_97;
	}

	// Token: 0x060017C7 RID: 6087 RVA: 0x0007D860 File Offset: 0x0007BA60
	private bool Method11050(int int_0, int int_1)
	{
		byte b = this.byteArray2[int_0 + 1];
		byte b2 = this.byteArray2[int_1 + 1];
		if (b != b2)
		{
			return b > b2;
		}
		int_0++;
		int_1++;
		b = this.byteArray2[int_0 + 1];
		b2 = this.byteArray2[int_1 + 1];
		if (b != b2)
		{
			return b > b2;
		}
		int_0++;
		int_1++;
		b = this.byteArray2[int_0 + 1];
		b2 = this.byteArray2[int_1 + 1];
		if (b != b2)
		{
			return b > b2;
		}
		int_0++;
		int_1++;
		b = this.byteArray2[int_0 + 1];
		b2 = this.byteArray2[int_1 + 1];
		if (b != b2)
		{
			return b > b2;
		}
		int_0++;
		int_1++;
		b = this.byteArray2[int_0 + 1];
		b2 = this.byteArray2[int_1 + 1];
		if (b != b2)
		{
			return b > b2;
		}
		int_0++;
		int_1++;
		b = this.byteArray2[int_0 + 1];
		b2 = this.byteArray2[int_1 + 1];
		if (b != b2)
		{
			return b > b2;
		}
		int_0++;
		int_1++;
		int num = this.number7 + 1;
		int num2;
		int num3;
		for (;;)
		{
			b = this.byteArray2[int_0 + 1];
			b2 = this.byteArray2[int_1 + 1];
			if (b != b2)
			{
				goto Block_16;
			}
			num2 = this.numberArray3[int_0];
			num3 = this.numberArray3[int_1];
			if (num2 != num3)
			{
				break;
			}
			int_0++;
			int_1++;
			b = this.byteArray2[int_0 + 1];
			b2 = this.byteArray2[int_1 + 1];
			if (b != b2)
			{
				goto Block_8;
			}
			num2 = this.numberArray3[int_0];
			num3 = this.numberArray3[int_1];
			if (num2 != num3)
			{
				goto Block_9;
			}
			int_0++;
			int_1++;
			b = this.byteArray2[int_0 + 1];
			b2 = this.byteArray2[int_1 + 1];
			if (b != b2)
			{
				goto Block_10;
			}
			num2 = this.numberArray3[int_0];
			num3 = this.numberArray3[int_1];
			if (num2 != num3)
			{
				goto Block_11;
			}
			int_0++;
			int_1++;
			b = this.byteArray2[int_0 + 1];
			b2 = this.byteArray2[int_1 + 1];
			if (b != b2)
			{
				goto Block_12;
			}
			num2 = this.numberArray3[int_0];
			num3 = this.numberArray3[int_1];
			if (num2 != num3)
			{
				goto Block_13;
			}
			int_0++;
			int_1++;
			if (int_0 > this.number7)
			{
				int_0 -= this.number7;
				int_0--;
			}
			if (int_1 > this.number7)
			{
				int_1 -= this.number7;
				int_1--;
			}
			num -= 4;
			this.number16++;
			if (num < 0)
			{
				return false;
			}
		}
		return num2 > num3;
		Block_8:
		return b > b2;
		Block_9:
		return num2 > num3;
		Block_10:
		return b > b2;
		Block_11:
		return num2 > num3;
		Block_12:
		return b > b2;
		Block_13:
		return num2 > num3;
		Block_16:
		return b > b2;
	}

	// Token: 0x060017C8 RID: 6088 RVA: 0x0007DAFC File Offset: 0x0007BCFC
	private void Method11051()
	{
		int num = 100000 * this.number9;
		this.byteArray2 = new byte[num + 1 + 20];
		this.numberArray3 = new int[num + 20];
		this.numberArray4 = new int[num];
		this.numberArray5 = new int[65537];
		this.int16Array = new short[2 * num];
	}

	// Token: 0x060017C9 RID: 6089 RVA: 0x0007DB60 File Offset: 0x0007BD60
	private void Method11052()
	{
		char[] array = new char[256];
		this.Method11030();
		int num = this.number13 + 1;
		for (int i = 0; i <= num; i++)
		{
			this.numberArray6[i] = 0;
		}
		int num2 = 0;
		int num3 = 0;
		for (int j = 0; j < this.number13; j++)
		{
			array[j] = (char)j;
		}
		for (int k = 0; k <= this.number7; k++)
		{
			char c = this.charArray3[(int)this.byteArray2[this.numberArray4[k]]];
			int num4 = 0;
			char c2 = array[0];
			while (c != c2)
			{
				num4++;
				char c3 = c2;
				c2 = array[num4];
				array[num4] = c3;
			}
			array[0] = c2;
			if (num4 == 0)
			{
				num3++;
			}
			else
			{
				if (num3 > 0)
				{
					num3--;
					for (;;)
					{
						int num5 = num3 % 2;
						if (num5 != 0)
						{
							if (num5 == 1)
							{
								this.int16Array[num2] = 1;
								num2++;
								this.numberArray6[1]++;
							}
						}
						else
						{
							this.int16Array[num2] = 0;
							num2++;
							this.numberArray6[0]++;
						}
						if (num3 < 2)
						{
							break;
						}
						num3 = (num3 - 2) / 2;
					}
					num3 = 0;
				}
				this.int16Array[num2] = (short)(num4 + 1);
				num2++;
				this.numberArray6[num4 + 1]++;
			}
		}
		if (num3 > 0)
		{
			num3--;
			for (;;)
			{
				int num5 = num3 % 2;
				if (num5 != 0)
				{
					if (num5 == 1)
					{
						this.int16Array[num2] = 1;
						num2++;
						this.numberArray6[1]++;
					}
				}
				else
				{
					this.int16Array[num2] = 0;
					num2++;
					this.numberArray6[0]++;
				}
				if (num3 < 2)
				{
					break;
				}
				num3 = (num3 - 2) / 2;
			}
		}
		this.int16Array[num2] = (short)num;
		num2++;
		this.numberArray6[num]++;
		this.number14 = num2;
	}

	// Token: 0x060017CA RID: 6090 RVA: 0x00014FC4 File Offset: 0x000131C4
	private static void Method11053()
	{
		throw new GException14("BZip2 output stream panic");
	}

	// Token: 0x060017CB RID: 6091 RVA: 0x0007DD48 File Offset: 0x0007BF48
	private static void Method11054(char[] char_0, int[] int_0, int int_1, int int_2)
	{
		int[] array = new int[260];
		int[] array2 = new int[516];
		int[] array3 = new int[516];
		for (int i = 0; i < int_1; i++)
		{
			array2[i + 1] = ((int_0[i] == 0) ? 1 : int_0[i]) << 8;
		}
		for (;;)
		{
			int num = int_1;
			int j = 0;
			array[0] = 0;
			array2[0] = 0;
			array3[0] = -2;
			for (int k = 1; k <= int_1; k++)
			{
				array3[k] = -1;
				j++;
				array[j] = k;
				int num2 = j;
				int num3 = array[num2];
				while (array2[num3] < array2[array[num2 >> 1]])
				{
					array[num2] = array[num2 >> 1];
					num2 >>= 1;
				}
				array[num2] = num3;
			}
			if (j >= 260)
			{
				GStream7.Method11053();
			}
			while (j > 1)
			{
				int num4 = array[1];
				array[1] = array[j];
				j--;
				int num5 = 1;
				int num6 = array[1];
				for (;;)
				{
					int num7 = num5 << 1;
					if (num7 > j)
					{
						break;
					}
					if (num7 < j && array2[array[num7 + 1]] < array2[array[num7]])
					{
						num7++;
					}
					if (array2[num6] < array2[array[num7]])
					{
						break;
					}
					array[num5] = array[num7];
					num5 = num7;
				}
				array[num5] = num6;
				int num8 = array[1];
				array[1] = array[j];
				j--;
				num5 = 1;
				num6 = array[1];
				for (;;)
				{
					int num7 = num5 << 1;
					if (num7 > j)
					{
						break;
					}
					if (num7 < j && array2[array[num7 + 1]] < array2[array[num7]])
					{
						num7++;
					}
					if (array2[num6] < array2[array[num7]])
					{
						break;
					}
					array[num5] = array[num7];
					num5 = num7;
				}
				array[num5] = num6;
				num++;
				array3[num4] = (array3[num8] = num);
				array2[num] = ((int)(((long)array2[num4] & 4294967040L) + ((long)array2[num8] & 4294967040L)) | 1 + (((array2[num4] & 255) > (array2[num8] & 255)) ? (array2[num4] & 255) : (array2[num8] & 255)));
				array3[num] = -1;
				j++;
				array[j] = num;
				num5 = j;
				num6 = array[num5];
				while (array2[num6] < array2[array[num5 >> 1]])
				{
					array[num5] = array[num5 >> 1];
					num5 >>= 1;
				}
				array[num5] = num6;
			}
			if (num >= 516)
			{
				GStream7.Method11053();
			}
			bool flag = false;
			for (int l = 1; l <= int_1; l++)
			{
				int num9 = 0;
				int num10 = l;
				while (array3[num10] >= 0)
				{
					num10 = array3[num10];
					num9++;
				}
				char_0[l - 1] = (char)num9;
				if (num9 > int_2)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				break;
			}
			for (int m = 1; m < int_1; m++)
			{
				int num11 = array2[m] >> 8;
				num11 = 1 + num11 / 2;
				array2[m] = num11 << 8;
			}
		}
	}

	// Token: 0x060017CC RID: 6092 RVA: 0x0007E00C File Offset: 0x0007C20C
	private static void Method11055(int[] int_0, char[] char_0, int int_1, int int_2, int int_3)
	{
		int num = 0;
		for (int i = int_1; i <= int_2; i++)
		{
			for (int j = 0; j < int_3; j++)
			{
				if ((int)char_0[j] == i)
				{
					int_0[j] = num;
					num++;
				}
			}
			num <<= 1;
		}
	}

	// Token: 0x060017CD RID: 6093 RVA: 0x00014FD0 File Offset: 0x000131D0
	private static byte Method11056(byte byte_0, byte byte_1, byte byte_2)
	{
		if (byte_0 > byte_1)
		{
			byte b = byte_0;
			byte_0 = byte_1;
			byte_1 = b;
		}
		if (byte_1 > byte_2)
		{
			byte b2 = byte_1;
			byte_1 = byte_2;
			byte_2 = b2;
		}
		if (byte_0 > byte_1)
		{
			byte_1 = byte_0;
		}
		return byte_1;
	}

	// Token: 0x04000AFB RID: 2811
	private readonly int[] numberArray2 = new int[]
	{
		1,
		4,
		13,
		40,
		121,
		364,
		1093,
		3280,
		9841,
		29524,
		88573,
		265720,
		797161,
		2391484
	};

	// Token: 0x04000AFC RID: 2812
	private bool flag2 = true;

	// Token: 0x04000AFD RID: 2813
	private int number7;

	// Token: 0x04000AFE RID: 2814
	private int number8;

	// Token: 0x04000AFF RID: 2815
	private int number9;

	// Token: 0x04000B00 RID: 2816
	private bool flag3;

	// Token: 0x04000B01 RID: 2817
	private int number10;

	// Token: 0x04000B02 RID: 2818
	private int number11;

	// Token: 0x04000B03 RID: 2819
	private int number12;

	// Token: 0x04000B04 RID: 2820
	private GInterface43 _recoveredType17158731 = new GClass449();

	// Token: 0x04000B05 RID: 2821
	private bool[] flagArray = new bool[256];

	// Token: 0x04000B06 RID: 2822
	private int number13;

	// Token: 0x04000B07 RID: 2823
	private char[] charArray2 = new char[256];

	// Token: 0x04000B08 RID: 2824
	private char[] charArray3 = new char[256];

	// Token: 0x04000B09 RID: 2825
	private char[] charArray4 = new char[18002];

	// Token: 0x04000B0A RID: 2826
	private char[] charArray5 = new char[18002];

	// Token: 0x04000B0B RID: 2827
	private byte[] byteArray2;

	// Token: 0x04000B0C RID: 2828
	private int[] numberArray3;

	// Token: 0x04000B0D RID: 2829
	private int[] numberArray4;

	// Token: 0x04000B0E RID: 2830
	private short[] int16Array;

	// Token: 0x04000B0F RID: 2831
	private int[] numberArray5;

	// Token: 0x04000B10 RID: 2832
	private int number14;

	// Token: 0x04000B11 RID: 2833
	private int[] numberArray6 = new int[258];

	// Token: 0x04000B12 RID: 2834
	private int number15;

	// Token: 0x04000B13 RID: 2835
	private int number16;

	// Token: 0x04000B14 RID: 2836
	private int number17;

	// Token: 0x04000B15 RID: 2837
	private bool flag4;

	// Token: 0x04000B16 RID: 2838
	private int number18;

	// Token: 0x04000B17 RID: 2839
	private int number19 = -1;

	// Token: 0x04000B18 RID: 2840
	private int number20;

	// Token: 0x04000B19 RID: 2841
	private uint number21;

	// Token: 0x04000B1A RID: 2842
	private uint number22;

	// Token: 0x04000B1B RID: 2843
	private int number23;

	// Token: 0x04000B1C RID: 2844
	private Stream stream2;

	// Token: 0x04000B1D RID: 2845
	private bool flag5;

	// Token: 0x02000315 RID: 789
	public struct GStruct56
	{
		// Token: 0x04000B1E RID: 2846
		public int number;

		// Token: 0x04000B1F RID: 2847
		public int number2;

		// Token: 0x04000B20 RID: 2848
		public int number3;
	}
}
