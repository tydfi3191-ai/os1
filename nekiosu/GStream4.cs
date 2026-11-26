using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020002F8 RID: 760
[ComVisible(false)]
public sealed class GStream4 : Stream
{
	// Token: 0x170000FA RID: 250
	// (get) Token: 0x060016B5 RID: 5813 RVA: 0x000145CA File Offset: 0x000127CA
	public override bool CanRead
	{
		get
		{
			return this.stream2.CanRead;
		}
	}

	// Token: 0x170000FB RID: 251
	// (get) Token: 0x060016B6 RID: 5814 RVA: 0x000145D7 File Offset: 0x000127D7
	public override bool CanSeek
	{
		get
		{
			return this.stream2.CanSeek;
		}
	}

	// Token: 0x170000FC RID: 252
	// (get) Token: 0x060016B7 RID: 5815 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanWrite
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170000FD RID: 253
	// (get) Token: 0x060016B8 RID: 5816 RVA: 0x000145E4 File Offset: 0x000127E4
	public override long Length
	{
		get
		{
			return this.stream2.Length;
		}
	}

	// Token: 0x170000FE RID: 254
	// (get) Token: 0x060016B9 RID: 5817 RVA: 0x000145F1 File Offset: 0x000127F1
	// (set) Token: 0x060016BA RID: 5818 RVA: 0x000145FE File Offset: 0x000127FE
	public override long Position
	{
		get
		{
			return this.stream2.Position;
		}
		set
		{
			throw new NotSupportedException("BZip2InputStream position cannot be set");
		}
	}

	// Token: 0x060016BB RID: 5819 RVA: 0x000793B0 File Offset: 0x000775B0
	public GStream4(Stream stream_0)
	{
		for (int i = 0; i < 6; i++)
		{
			this.numberArrayArray[i] = new int[258];
			this.numberArrayArray2[i] = new int[258];
			this.numberArrayArray3[i] = new int[258];
		}
		this.Method6768(stream_0);
		this.Method6764();
		this.Method6765();
		this.Method6776();
	}

	// Token: 0x060016BC RID: 5820 RVA: 0x0001460A File Offset: 0x0001280A
	public bool _0003_2006_2008_2002_2005_200B_2009_2003_2000_2004_2002()
	{
		return this.flag4;
	}

	// Token: 0x060016BD RID: 5821 RVA: 0x00014612 File Offset: 0x00012812
	public void _0002_2007_2005_2001_2003_200B_2000_2008_2000_2009_2005_2000_200A_200B(bool bool_0)
	{
		this.flag4 = bool_0;
	}

	// Token: 0x060016BE RID: 5822 RVA: 0x0001461B File Offset: 0x0001281B
	public override void Flush()
	{
		if (this.stream2 != null)
		{
			this.stream2.Flush();
		}
	}

	// Token: 0x060016BF RID: 5823 RVA: 0x00014630 File Offset: 0x00012830
	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException("BZip2InputStream Seek not supported");
	}

	// Token: 0x060016C0 RID: 5824 RVA: 0x0001463C File Offset: 0x0001283C
	public override void SetLength(long value)
	{
		throw new NotSupportedException("BZip2InputStream SetLength not supported");
	}

	// Token: 0x060016C1 RID: 5825 RVA: 0x00014648 File Offset: 0x00012848
	public override void Write(byte[] array, int offset, int count)
	{
		throw new NotSupportedException("BZip2InputStream Write not supported");
	}

	// Token: 0x060016C2 RID: 5826 RVA: 0x00014654 File Offset: 0x00012854
	public override void WriteByte(byte value)
	{
		throw new NotSupportedException("BZip2InputStream WriteByte not supported");
	}

	// Token: 0x060016C3 RID: 5827 RVA: 0x000794D0 File Offset: 0x000776D0
	public override int Read(byte[] array, int offset, int count)
	{
		if (array == null)
		{
			throw new ArgumentNullException("#=zpMJwVYM=");
		}
		for (int i = 0; i < count; i++)
		{
			int num = this.ReadByte();
			if (num == -1)
			{
				return i;
			}
			array[offset + i] = (byte)num;
		}
		return count;
	}

	// Token: 0x060016C4 RID: 5828 RVA: 0x00014660 File Offset: 0x00012860
	public override void Close()
	{
		if (this._0003_2006_2008_2002_2005_200B_2009_2003_2000_2004_2002() && this.stream2 != null)
		{
			this.stream2.Close();
		}
	}

	// Token: 0x060016C5 RID: 5829 RVA: 0x00079510 File Offset: 0x00077710
	public override int ReadByte()
	{
		if (this.flag3)
		{
			return -1;
		}
		int result = this.number10;
		switch (this.number11)
		{
		case 3:
			this.Method6779();
			break;
		case 4:
			this.Method6780();
			break;
		case 6:
			this.Method6781();
			break;
		case 7:
			this.Method6782();
			break;
		}
		return result;
	}

	// Token: 0x060016C6 RID: 5830 RVA: 0x00079574 File Offset: 0x00077774
	private void Method6763()
	{
		this.number9 = 0;
		for (int i = 0; i < 256; i++)
		{
			if (this.flagArray[i])
			{
				this.byteArray2[this.number9] = (byte)i;
				this.byteArray3[i] = (byte)this.number9;
				this.number9++;
			}
		}
	}

	// Token: 0x060016C7 RID: 5831 RVA: 0x000795D0 File Offset: 0x000777D0
	private void Method6764()
	{
		int num = (int)this.Method6771();
		char c = this.Method6771();
		char c2 = this.Method6771();
		char c3 = this.Method6771();
		if (num == 66 && c == 'Z' && c2 == 'h' && c3 >= '1' && c3 <= '9')
		{
			this.Method6783((int)(c3 - '0'));
			this.number15 = 0U;
			return;
		}
		this.flag3 = true;
	}

	// Token: 0x060016C8 RID: 5832 RVA: 0x0007962C File Offset: 0x0007782C
	private void Method6765()
	{
		char c = this.Method6771();
		char c2 = this.Method6771();
		char c3 = this.Method6771();
		char c4 = this.Method6771();
		char c5 = this.Method6771();
		char c6 = this.Method6771();
		if (c == '\u0017' && c2 == 'r' && c3 == 'E' && c4 == '8' && c5 == 'P' && c6 == '\u0090')
		{
			this.Method6767();
			return;
		}
		if (c == '1' && c2 == 'A' && c3 == 'Y' && c4 == '&' && c5 == 'S')
		{
			if (c6 == 'Y')
			{
				this.number12 = this.Method6773();
				this.flag2 = (this.Method6770(1) == 1);
				this.Method6775();
				this._recoveredType17155360.SetNumber7041_9090();
				this.number11 = 1;
				return;
			}
		}
		GStream4.Method6786();
		this.flag3 = true;
	}

	// Token: 0x060016C9 RID: 5833 RVA: 0x000796F4 File Offset: 0x000778F4
	private void Method6766()
	{
		this.number14 = (int)this._recoveredType17155360.GetNumber7041_9089();
		if (this.number12 != this.number14)
		{
			GStream4.Method6787();
		}
		this.number15 = ((this.number15 << 1 & uint.MaxValue) | this.number15 >> 31);
		this.number15 ^= (uint)this.number14;
	}

	// Token: 0x060016CA RID: 5834 RVA: 0x0001467D File Offset: 0x0001287D
	private void Method6767()
	{
		this.number13 = this.Method6773();
		if (this.number13 != (int)this.number15)
		{
			GStream4.Method6787();
		}
		this.flag3 = true;
	}

	// Token: 0x060016CB RID: 5835 RVA: 0x000146A5 File Offset: 0x000128A5
	private void Method6768(Stream stream_0)
	{
		this.stream2 = stream_0;
		this.number8 = 0;
		this.number7 = 0;
	}

	// Token: 0x060016CC RID: 5836 RVA: 0x00079754 File Offset: 0x00077954
	private void Method6769()
	{
		int num = 0;
		try
		{
			num = this.stream2.ReadByte();
		}
		catch (Exception)
		{
			GStream4.Method6784();
		}
		if (num == -1)
		{
			GStream4.Method6784();
		}
		this.number7 = (this.number7 << 8 | (num & 255));
		this.number8 += 8;
	}

	// Token: 0x060016CD RID: 5837 RVA: 0x000146BC File Offset: 0x000128BC
	private int Method6770(int int_0)
	{
		while (this.number8 < int_0)
		{
			this.Method6769();
		}
		int result = this.number7 >> this.number8 - int_0 & (1 << int_0) - 1;
		this.number8 -= int_0;
		return result;
	}

	// Token: 0x060016CE RID: 5838 RVA: 0x000146F9 File Offset: 0x000128F9
	private char Method6771()
	{
		return (char)this.Method6770(8);
	}

	// Token: 0x060016CF RID: 5839 RVA: 0x00014703 File Offset: 0x00012903
	private int Method6772(int int_0)
	{
		return this.Method6770(int_0);
	}

	// Token: 0x060016D0 RID: 5840 RVA: 0x0001470C File Offset: 0x0001290C
	private int Method6773()
	{
		return ((this.Method6770(8) << 8 | this.Method6770(8)) << 8 | this.Method6770(8)) << 8 | this.Method6770(8);
	}

	// Token: 0x060016D1 RID: 5841 RVA: 0x000797B8 File Offset: 0x000779B8
	private void Method6774()
	{
		char[][] array = new char[6][];
		for (int i = 0; i < 6; i++)
		{
			array[i] = new char[258];
		}
		bool[] array2 = new bool[16];
		for (int j = 0; j < 16; j++)
		{
			array2[j] = (this.Method6770(1) == 1);
		}
		for (int k = 0; k < 16; k++)
		{
			if (array2[k])
			{
				for (int l = 0; l < 16; l++)
				{
					this.flagArray[k * 16 + l] = (this.Method6770(1) == 1);
				}
			}
			else
			{
				for (int m = 0; m < 16; m++)
				{
					this.flagArray[k * 16 + m] = false;
				}
			}
		}
		this.Method6763();
		int num = this.number9 + 2;
		int num2 = this.Method6770(3);
		int num3 = this.Method6770(15);
		for (int n = 0; n < num3; n++)
		{
			int num4 = 0;
			while (this.Method6770(1) == 1)
			{
				num4++;
			}
			this.byteArray5[n] = (byte)num4;
		}
		byte[] array3 = new byte[6];
		for (int num5 = 0; num5 < num2; num5++)
		{
			array3[num5] = (byte)num5;
		}
		for (int num6 = 0; num6 < num3; num6++)
		{
			int num7 = (int)this.byteArray5[num6];
			byte b = array3[num7];
			while (num7 > 0)
			{
				array3[num7] = array3[num7 - 1];
				num7--;
			}
			array3[0] = b;
			this.byteArray4[num6] = b;
		}
		for (int num8 = 0; num8 < num2; num8++)
		{
			int num9 = this.Method6770(5);
			for (int num10 = 0; num10 < num; num10++)
			{
				while (this.Method6770(1) == 1)
				{
					num9 = ((this.Method6770(1) != 0) ? (num9 - 1) : (num9 + 1));
				}
				array[num8][num10] = (char)num9;
			}
		}
		for (int num11 = 0; num11 < num2; num11++)
		{
			int num12 = 32;
			int num13 = 0;
			for (int num14 = 0; num14 < num; num14++)
			{
				num13 = Math.Max(num13, (int)array[num11][num14]);
				num12 = Math.Min(num12, (int)array[num11][num14]);
			}
			GStream4.Method6788(this.numberArrayArray[num11], this.numberArrayArray2[num11], this.numberArrayArray3[num11], array[num11], num12, num13, num);
			this.numberArray6[num11] = num12;
		}
	}

	// Token: 0x060016D2 RID: 5842 RVA: 0x00079A04 File Offset: 0x00077C04
	private void Method6775()
	{
		byte[] array = new byte[256];
		int num = 100000 * this.number6;
		this.number5 = this.Method6772(24);
		this.Method6774();
		int num2 = this.number9 + 1;
		int num3 = -1;
		int num4 = 0;
		for (int i = 0; i <= 255; i++)
		{
			this.numberArray5[i] = 0;
		}
		for (int j = 0; j <= 255; j++)
		{
			array[j] = (byte)j;
		}
		this.number4 = -1;
		if (num4 == 0)
		{
			num3++;
			num4 = 50;
		}
		num4--;
		int num5 = (int)this.byteArray4[num3];
		int num6 = this.numberArray6[num5];
		int k;
		int num7;
		for (k = this.Method6770(num6); k > this.numberArrayArray[num5][num6]; k = (k << 1 | num7))
		{
			if (num6 > 20)
			{
				throw new GException14("Bzip data error");
			}
			num6++;
			while (this.number8 < 1)
			{
				this.Method6769();
			}
			num7 = (this.number7 >> this.number8 - 1 & 1);
			this.number8--;
		}
		if (k - this.numberArrayArray2[num5][num6] >= 0 && k - this.numberArrayArray2[num5][num6] < 258)
		{
			int num8 = this.numberArrayArray3[num5][k - this.numberArrayArray2[num5][num6]];
			while (num8 != num2)
			{
				if (num8 != 0)
				{
					if (num8 != 1)
					{
						this.number4++;
						if (this.number4 >= num)
						{
							GStream4.Method6785();
						}
						byte b = array[num8 - 1];
						this.numberArray5[(int)this.byteArray2[(int)b]]++;
						this.byteArray6[this.number4] = this.byteArray2[(int)b];
						for (int l = num8 - 1; l > 0; l--)
						{
							array[l] = array[l - 1];
						}
						array[0] = b;
						if (num4 == 0)
						{
							num3++;
							num4 = 50;
						}
						num4--;
						num5 = (int)this.byteArray4[num3];
						num6 = this.numberArray6[num5];
						int num9;
						for (k = this.Method6770(num6); k > this.numberArrayArray[num5][num6]; k = (k << 1 | num9))
						{
							num6++;
							while (this.number8 < 1)
							{
								this.Method6769();
							}
							num9 = (this.number7 >> this.number8 - 1 & 1);
							this.number8--;
						}
						num8 = this.numberArrayArray3[num5][k - this.numberArrayArray2[num5][num6]];
						continue;
					}
				}
				int m = -1;
				int num10 = 1;
				do
				{
					if (num8 != 0)
					{
						if (num8 == 1)
						{
							m += 2 * num10;
						}
					}
					else
					{
						m += num10;
					}
					num10 <<= 1;
					if (num4 == 0)
					{
						num3++;
						num4 = 50;
					}
					num4--;
					num5 = (int)this.byteArray4[num3];
					num6 = this.numberArray6[num5];
					int num11;
					for (k = this.Method6770(num6); k > this.numberArrayArray[num5][num6]; k = (k << 1 | num11))
					{
						num6++;
						while (this.number8 < 1)
						{
							this.Method6769();
						}
						num11 = (this.number7 >> this.number8 - 1 & 1);
						this.number8--;
					}
					num8 = this.numberArrayArray3[num5][k - this.numberArrayArray2[num5][num6]];
				}
				while (num8 == 0 || num8 == 1);
				m++;
				byte b2 = this.byteArray2[(int)array[0]];
				this.numberArray5[(int)b2] += m;
				while (m > 0)
				{
					this.number4++;
					this.byteArray6[this.number4] = b2;
					m--;
				}
				if (this.number4 >= num)
				{
					GStream4.Method6785();
				}
			}
			return;
		}
		throw new GException14("Bzip data error");
	}

	// Token: 0x060016D3 RID: 5843 RVA: 0x00079DFC File Offset: 0x00077FFC
	private void Method6776()
	{
		int[] array = new int[257];
		array[0] = 0;
		Array.Copy(this.numberArray5, 0, array, 1, 256);
		for (int i = 1; i <= 256; i++)
		{
			array[i] += array[i - 1];
		}
		for (int j = 0; j <= this.number4; j++)
		{
			byte b = this.byteArray6[j];
			this.numberArray4[array[(int)b]] = j;
			array[(int)b]++;
		}
		this.number19 = this.numberArray4[this.number5];
		this.number16 = 0;
		this.number22 = 0;
		this.number18 = 256;
		if (this.flag2)
		{
			this.number20 = 0;
			this.number21 = 0;
			this.Method6777();
			return;
		}
		this.Method6778();
	}

	// Token: 0x060016D4 RID: 5844 RVA: 0x00079ED0 File Offset: 0x000780D0
	private void Method6777()
	{
		if (this.number22 <= this.number4)
		{
			this.number17 = this.number18;
			this.number18 = (int)this.byteArray6[this.number19];
			this.number19 = this.numberArray4[this.number19];
			if (this.number20 == 0)
			{
				this.number20 = GClass437.numberArray[this.number21];
				this.number21++;
				if (this.number21 == 512)
				{
					this.number21 = 0;
				}
			}
			this.number20--;
			this.number18 ^= ((this.number20 == 1) ? 1 : 0);
			this.number22++;
			this.number10 = this.number18;
			this.number11 = 3;
			this._recoveredType17155360.Method90912(this.number18);
			return;
		}
		this.Method6766();
		this.Method6765();
		this.Method6776();
	}

	// Token: 0x060016D5 RID: 5845 RVA: 0x00079FC8 File Offset: 0x000781C8
	private void Method6778()
	{
		if (this.number22 <= this.number4)
		{
			this.number17 = this.number18;
			this.number18 = (int)this.byteArray6[this.number19];
			this.number19 = this.numberArray4[this.number19];
			this.number22++;
			this.number10 = this.number18;
			this.number11 = 6;
			this._recoveredType17155360.Method90912(this.number18);
			return;
		}
		this.Method6766();
		this.Method6765();
		this.Method6776();
	}

	// Token: 0x060016D6 RID: 5846 RVA: 0x0007A05C File Offset: 0x0007825C
	private void Method6779()
	{
		if (this.number18 != this.number17)
		{
			this.number11 = 2;
			this.number16 = 1;
			this.Method6777();
			return;
		}
		this.number16++;
		if (this.number16 >= 4)
		{
			this.byteValue2 = this.byteArray6[this.number19];
			this.number19 = this.numberArray4[this.number19];
			if (this.number20 == 0)
			{
				this.number20 = GClass437.numberArray[this.number21];
				this.number21++;
				if (this.number21 == 512)
				{
					this.number21 = 0;
				}
			}
			this.number20--;
			this.byteValue2 ^= ((this.number20 == 1) ? 1 : 0);
			this.number23 = 0;
			this.number11 = 4;
			this.Method6780();
			return;
		}
		this.number11 = 2;
		this.Method6777();
	}

	// Token: 0x060016D7 RID: 5847 RVA: 0x0007A150 File Offset: 0x00078350
	private void Method6780()
	{
		if (this.number23 < (int)this.byteValue2)
		{
			this.number10 = this.number18;
			this._recoveredType17155360.Method90912(this.number18);
			this.number23++;
			return;
		}
		this.number11 = 2;
		this.number22++;
		this.number16 = 0;
		this.Method6777();
	}

	// Token: 0x060016D8 RID: 5848 RVA: 0x0007A1BC File Offset: 0x000783BC
	private void Method6781()
	{
		if (this.number18 != this.number17)
		{
			this.number11 = 5;
			this.number16 = 1;
			this.Method6778();
			return;
		}
		this.number16++;
		if (this.number16 >= 4)
		{
			this.byteValue2 = this.byteArray6[this.number19];
			this.number19 = this.numberArray4[this.number19];
			this.number11 = 7;
			this.number23 = 0;
			this.Method6782();
			return;
		}
		this.number11 = 5;
		this.Method6778();
	}

	// Token: 0x060016D9 RID: 5849 RVA: 0x0007A24C File Offset: 0x0007844C
	private void Method6782()
	{
		if (this.number23 < (int)this.byteValue2)
		{
			this.number10 = this.number18;
			this._recoveredType17155360.Method90912(this.number18);
			this.number23++;
			return;
		}
		this.number11 = 5;
		this.number22++;
		this.number16 = 0;
		this.Method6778();
	}

	// Token: 0x060016DA RID: 5850 RVA: 0x0007A2B8 File Offset: 0x000784B8
	private void Method6783(int int_0)
	{
		if (0 <= int_0 && int_0 <= 9 && 0 <= this.number6 && this.number6 <= 9)
		{
			this.number6 = int_0;
			if (int_0 != 0)
			{
				int num = 100000 * int_0;
				this.byteArray6 = new byte[num];
				this.numberArray4 = new int[num];
			}
			return;
		}
		throw new GException14("Invalid block size");
	}

	// Token: 0x060016DB RID: 5851 RVA: 0x00014733 File Offset: 0x00012933
	private static void Method6784()
	{
		throw new EndOfStreamException("BZip2 input stream end of compressed stream");
	}

	// Token: 0x060016DC RID: 5852 RVA: 0x0001473F File Offset: 0x0001293F
	private static void Method6785()
	{
		throw new GException14("BZip2 input stream block overrun");
	}

	// Token: 0x060016DD RID: 5853 RVA: 0x0001474B File Offset: 0x0001294B
	private static void Method6786()
	{
		throw new GException14("BZip2 input stream bad block header");
	}

	// Token: 0x060016DE RID: 5854 RVA: 0x00014757 File Offset: 0x00012957
	private static void Method6787()
	{
		throw new GException14("BZip2 input stream crc error");
	}

	// Token: 0x060016DF RID: 5855 RVA: 0x0007A318 File Offset: 0x00078518
	private static void Method6788(int[] int_0, int[] int_1, int[] int_2, char[] char_0, int int_3, int int_4, int int_5)
	{
		int num = 0;
		for (int i = int_3; i <= int_4; i++)
		{
			for (int j = 0; j < int_5; j++)
			{
				if ((int)char_0[j] == i)
				{
					int_2[num] = j;
					num++;
				}
			}
		}
		for (int k = 0; k < 23; k++)
		{
			int_1[k] = 0;
		}
		for (int l = 0; l < int_5; l++)
		{
			int_1[(int)(char_0[l] + '\u0001')]++;
		}
		for (int m = 1; m < 23; m++)
		{
			int_1[m] += int_1[m - 1];
		}
		for (int n = 0; n < 23; n++)
		{
			int_0[n] = 0;
		}
		int num2 = 0;
		for (int num3 = int_3; num3 <= int_4; num3++)
		{
			num2 += int_1[num3 + 1] - int_1[num3];
			int_0[num3] = num2 - 1;
			num2 <<= 1;
		}
		for (int num4 = int_3 + 1; num4 <= int_4; num4++)
		{
			int_1[num4] = (int_0[num4 - 1] + 1 << 1) - int_1[num4];
		}
	}

	// Token: 0x04000AA7 RID: 2727
	private int number4;

	// Token: 0x04000AA8 RID: 2728
	private int number5;

	// Token: 0x04000AA9 RID: 2729
	private int number6;

	// Token: 0x04000AAA RID: 2730
	private bool flag2;

	// Token: 0x04000AAB RID: 2731
	private int number7;

	// Token: 0x04000AAC RID: 2732
	private int number8;

	// Token: 0x04000AAD RID: 2733
	private GInterface43 _recoveredType17155360 = new GClass449();

	// Token: 0x04000AAE RID: 2734
	private bool[] flagArray = new bool[256];

	// Token: 0x04000AAF RID: 2735
	private int number9;

	// Token: 0x04000AB0 RID: 2736
	private byte[] byteArray2 = new byte[256];

	// Token: 0x04000AB1 RID: 2737
	private byte[] byteArray3 = new byte[256];

	// Token: 0x04000AB2 RID: 2738
	private byte[] byteArray4 = new byte[18002];

	// Token: 0x04000AB3 RID: 2739
	private byte[] byteArray5 = new byte[18002];

	// Token: 0x04000AB4 RID: 2740
	private int[] numberArray4;

	// Token: 0x04000AB5 RID: 2741
	private byte[] byteArray6;

	// Token: 0x04000AB6 RID: 2742
	private int[] numberArray5 = new int[256];

	// Token: 0x04000AB7 RID: 2743
	private int[][] numberArrayArray = new int[6][];

	// Token: 0x04000AB8 RID: 2744
	private int[][] numberArrayArray2 = new int[6][];

	// Token: 0x04000AB9 RID: 2745
	private int[][] numberArrayArray3 = new int[6][];

	// Token: 0x04000ABA RID: 2746
	private int[] numberArray6 = new int[6];

	// Token: 0x04000ABB RID: 2747
	private Stream stream2;

	// Token: 0x04000ABC RID: 2748
	private bool flag3;

	// Token: 0x04000ABD RID: 2749
	private int number10 = -1;

	// Token: 0x04000ABE RID: 2750
	private int number11 = 1;

	// Token: 0x04000ABF RID: 2751
	private int number12;

	// Token: 0x04000AC0 RID: 2752
	private int number13;

	// Token: 0x04000AC1 RID: 2753
	private int number14;

	// Token: 0x04000AC2 RID: 2754
	private uint number15;

	// Token: 0x04000AC3 RID: 2755
	private int number16;

	// Token: 0x04000AC4 RID: 2756
	private int number17;

	// Token: 0x04000AC5 RID: 2757
	private int number18;

	// Token: 0x04000AC6 RID: 2758
	private int number19;

	// Token: 0x04000AC7 RID: 2759
	private int number20;

	// Token: 0x04000AC8 RID: 2760
	private int number21;

	// Token: 0x04000AC9 RID: 2761
	private int number22;

	// Token: 0x04000ACA RID: 2762
	private int number23;

	// Token: 0x04000ACB RID: 2763
	private byte byteValue2;

	// Token: 0x04000ACC RID: 2764
	private bool flag4 = true;
}
