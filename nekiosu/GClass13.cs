using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

// Token: 0x02000019 RID: 25
[ComVisible(false)]
public sealed class GClass13
{
	// Token: 0x0600008F RID: 143 RVA: 0x0003CCB8 File Offset: 0x0003AEB8
	public void AddProgressHandler(GDelegate0 gdelegate0_0)
	{
		GDelegate0 gdelegate = this.progressHandler;
		GDelegate0 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate0 value = (GDelegate0)Delegate.Combine(gdelegate2, gdelegate0_0);
			gdelegate = Interlocked.CompareExchange<GDelegate0>(ref this.progressHandler, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06000090 RID: 144 RVA: 0x0003CCF0 File Offset: 0x0003AEF0
	public void RemoveProgressHandler(GDelegate0 gdelegate0_0)
	{
		GDelegate0 gdelegate = this.progressHandler;
		GDelegate0 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate0 value = (GDelegate0)Delegate.Remove(gdelegate2, gdelegate0_0);
			gdelegate = Interlocked.CompareExchange<GDelegate0>(ref this.progressHandler, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x0003CD28 File Offset: 0x0003AF28
	private void SplitSuffixGroups(int[] int_0, int[] int_1, int int_2, int int_3, int int_4)
	{
		int i;
		int num;
		int num2;
		int j;
		if (int_3 < 16)
		{
			for (i = int_2; i < int_2 + int_3; i += num)
			{
				num = 1;
				num2 = int_1[int_0[i] + int_4];
				j = 1;
				while (i + j < int_2 + int_3)
				{
					if (int_1[int_0[i + j] + int_4] < num2)
					{
						num2 = int_1[int_0[i + j] + int_4];
						num = 0;
					}
					if (int_1[int_0[i + j] + int_4] == num2)
					{
						int num3 = int_0[i + num];
						int_0[i + num] = int_0[i + j];
						int_0[i + j] = num3;
						num++;
					}
					j++;
				}
				for (j = 0; j < num; j++)
				{
					int_1[int_0[i + j]] = i + num - 1;
				}
				if (num == 1)
				{
					int_0[i] = -1;
				}
			}
			return;
		}
		num2 = int_1[int_0[int_2 + int_3 / 2] + int_4];
		int num4 = 0;
		int num5 = 0;
		for (j = int_2; j < int_2 + int_3; j++)
		{
			if (int_1[int_0[j] + int_4] < num2)
			{
				num4++;
			}
			if (int_1[int_0[j] + int_4] == num2)
			{
				num5++;
			}
		}
		num4 += int_2;
		num5 += num4;
		j = int_2;
		num = 0;
		i = 0;
		while (j < num4)
		{
			if (int_1[int_0[j] + int_4] < num2)
			{
				j++;
			}
			else if (int_1[int_0[j] + int_4] == num2)
			{
				int num6 = int_0[j];
				int_0[j] = int_0[num4 + num];
				int_0[num4 + num] = num6;
				num++;
			}
			else
			{
				int num7 = int_0[j];
				int_0[j] = int_0[num5 + i];
				int_0[num5 + i] = num7;
				i++;
			}
		}
		while (num4 + num < num5)
		{
			if (int_1[int_0[num4 + num] + int_4] == num2)
			{
				num++;
			}
			else
			{
				int num8 = int_0[num4 + num];
				int_0[num4 + num] = int_0[num5 + i];
				int_0[num5 + i] = num8;
				i++;
			}
		}
		if (num4 > int_2)
		{
			this.SplitSuffixGroups(int_0, int_1, int_2, num4 - int_2, int_4);
		}
		for (j = 0; j < num5 - num4; j++)
		{
			int_1[int_0[num4 + j]] = num5 - 1;
		}
		if (num4 == num5 - 1)
		{
			int_0[num4] = -1;
		}
		if (int_2 + int_3 > num5)
		{
			this.SplitSuffixGroups(int_0, int_1, num5, int_2 + int_3 - num5, int_4);
		}
	}

	// Token: 0x06000092 RID: 146 RVA: 0x0003CF1C File Offset: 0x0003B11C
	private void BuildSuffixArray(int[] int_0, int[] int_1, byte[] byte_0, int int_2)
	{
		int[] array = new int[256];
		for (int i = 0; i < int_2; i++)
		{
			array[(int)byte_0[i]]++;
		}
		for (int j = 1; j < 256; j++)
		{
			array[j] += array[j - 1];
		}
		for (int k = 255; k > 0; k--)
		{
			array[k] = array[k - 1];
		}
		array[0] = 0;
		for (int l = 0; l < int_2; l++)
		{
			int[] array2 = array;
			byte b = byte_0[l];
			int num = array2[(int)b] + 1;
			array2[(int)b] = num;
			int_0[num] = l;
		}
		int_0[0] = int_2;
		for (int m = 0; m < int_2; m++)
		{
			int_1[m] = array[(int)byte_0[m]];
		}
		int_1[int_2] = 0;
		for (int n = 1; n < 256; n++)
		{
			if (array[n] == array[n - 1] + 1)
			{
				int_0[array[n]] = -1;
			}
		}
		int_0[0] = -1;
		int num2 = 1;
		while (int_0[0] != -(int_2 + 1))
		{
			int num3 = 0;
			int num4 = 0;
			while (num4 < int_2 + 1)
			{
				this.ReportProgress((long)num4, (long)int_2);
				if (int_0[num4] < 0)
				{
					num3 -= int_0[num4];
					num4 -= int_0[num4];
				}
				else
				{
					if (num3 != 0)
					{
						int_0[num4 - num3] = -num3;
					}
					num3 = int_1[int_0[num4]] + 1 - num4;
					this.SplitSuffixGroups(int_0, int_1, num4, num3, num2);
					num4 += num3;
					num3 = 0;
				}
			}
			if (num3 != 0)
			{
				int_0[num4 - num3] = -num3;
			}
			num2 += num2;
		}
		for (int num5 = 0; num5 < int_2 + 1; num5++)
		{
			int_0[int_1[num5]] = num5;
		}
	}

	// Token: 0x06000093 RID: 147 RVA: 0x0003D0B4 File Offset: 0x0003B2B4
	private static int GetMatchLength(byte[] byte_0, int int_0, int int_1, byte[] byte_1, int int_2, int int_3)
	{
		int num = 0;
		while (num < int_1 - int_0 && num < int_3 - int_2)
		{
			if (byte_0[num + int_0] != byte_1[num + int_2])
			{
				break;
			}
			num++;
		}
		return num;
	}

	// Token: 0x06000094 RID: 148 RVA: 0x0003D0E8 File Offset: 0x0003B2E8
	private int SearchSuffixArray(int[] int_0, byte[] byte_0, int int_1, byte[] byte_1, int int_2, int int_3, int int_4, int int_5, out int int_6)
	{
		if (int_5 - int_4 < 2)
		{
			int num = GClass13.GetMatchLength(byte_0, int_0[int_4], int_1, byte_1, int_2, int_3);
			int matchLength = GClass13.GetMatchLength(byte_0, int_0[int_5], int_1, byte_1, int_2, int_3);
			if (num > matchLength)
			{
				int_6 = int_0[int_4];
				return num;
			}
			int_6 = int_0[int_5];
			return matchLength;
		}
		else
		{
			int num = int_4 + (int_5 - int_4) / 2;
			if (GClass13.Method11946(byte_0, int_0[num], byte_1, int_2, Math.Min(int_1 - int_0[num], int_3 - int_2)) < 0)
			{
				return this.SearchSuffixArray(int_0, byte_0, int_1, byte_1, int_2, int_3, num, int_5, out int_6);
			}
			return this.SearchSuffixArray(int_0, byte_0, int_1, byte_1, int_2, int_3, int_4, num, out int_6);
		}
	}

	// Token: 0x06000095 RID: 149 RVA: 0x0003D18C File Offset: 0x0003B38C
	private void EncodeOffset(int int_0, byte[] byte_0)
	{
		int num = (int_0 >= 0) ? int_0 : (-int_0);
		for (int i = 0; i < 7; i++)
		{
			byte_0[i] = (byte)(num % 256);
			num -= (int)byte_0[i];
			num /= 256;
		}
		byte_0[7] = (byte)(num % 256);
		if (int_0 < 0)
		{
			int num2 = 7;
			byte_0[num2] |= 128;
		}
	}

	// Token: 0x06000096 RID: 150 RVA: 0x0003D1E8 File Offset: 0x0003B3E8
	private unsafe static int Method11946(byte* pByte_0, byte* pByte_1, int int_0)
	{
		int num = 0;
		int num2 = 0;
		while (num2 < int_0 && num == 0)
		{
			num = (int)(pByte_0[num2] - pByte_1[num2]);
			num2++;
		}
		return num;
	}

	// Token: 0x06000097 RID: 151 RVA: 0x0003D214 File Offset: 0x0003B414
	private static int Method11946(byte[] byte_0, int int_0, byte[] byte_1, int int_1, int int_2)
	{
		int num = 0;
		int num2 = 0;
		while (num2 < int_2 && num == 0)
		{
			num = (int)(byte_0[num2 + int_0] - byte_1[num2 + int_1]);
			num2++;
		}
		return num;
	}

	// Token: 0x06000098 RID: 152 RVA: 0x0003D240 File Offset: 0x0003B440
	private Stream CreateCompressionStream(GEnum3 genum3_0, Stream stream_0)
	{
		Stream result;
		if (genum3_0 != (GEnum3)0)
		{
			if (genum3_0 == (GEnum3)1)
			{
				result = new GStream7(stream_0);
			}
			else
			{
				result = null;
			}
		}
		else
		{
			result = new GStream11(stream_0, (GEnum91)0, (GEnum90)9, true);
		}
		return result;
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00006D07 File Offset: 0x00004F07
	public void Method11949(string string_0, string string_1, Stream stream_0)
	{
		this.Method11949(string_0, string_1, stream_0, (GEnum3)1);
	}

	// Token: 0x0600009A RID: 154 RVA: 0x0003D270 File Offset: 0x0003B470
	public void Method11949(string string_0, string string_1, string string_2)
	{
		using (FileStream fileStream = File.Open(string_2, FileMode.Create))
		{
			this.Method11949(string_0, string_1, fileStream);
		}
	}

	// Token: 0x0600009B RID: 155 RVA: 0x0003D2AC File Offset: 0x0003B4AC
	public void Method11949(string string_0, string string_1, Stream stream_0, GEnum3 genum3_0)
	{
		int num = 0;
		int num2;
		byte[] array;
		int num3;
		using (FileStream fileStream = File.OpenRead(string_0))
		{
			num2 = (int)fileStream.Length;
			array = new byte[num2];
			num3 = num2 * 9;
			for (int i = 0; i < num2; i += 65536)
			{
				fileStream.Read(array, i, Math.Min(65536, num2 - i));
				this.ReportProgress((long)(num + i), (long)num3);
			}
			num = num2;
		}
		int[] int_ = new int[num2 + 1];
		int[] int_2 = new int[num2 + 1];
		this.BuildSuffixArray(int_, int_2, array, num2);
		int num4;
		byte[] array2;
		using (FileStream fileStream2 = File.OpenRead(string_1))
		{
			num4 = (int)fileStream2.Length;
			array2 = new byte[num4];
			num3 += num4 * 7 - num2 * 7;
			for (int j = 0; j < num4; j += 65536)
			{
				fileStream2.Read(array2, j, Math.Min(65536, num4 - j));
				this.ReportProgress((long)(num + j), (long)num3);
			}
			num += num4;
		}
		byte[] array3 = new byte[num4 + 1];
		byte[] array4 = new byte[num4 + 1];
		int num5 = 0;
		int num6 = 0;
		BinaryWriter binaryWriter = new BinaryWriter(stream_0);
		try
		{
			binaryWriter.Write(Encoding.ASCII.GetBytes("BSDIFF40"));
			binaryWriter.Write(0L);
			binaryWriter.Write(0L);
			binaryWriter.Write((long)num4);
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				using (Stream stream = this.CreateCompressionStream(genum3_0, memoryStream))
				{
					int num7 = 0;
					int k = 0;
					int num8 = 0;
					int num9 = 0;
					int num10 = 0;
					int num11 = 0;
					while (k < num4)
					{
						int num12 = 0;
						int l;
						for (k = (l = k + num8); k < num4; k++)
						{
							num8 = this.SearchSuffixArray(int_, array, num2, array2, k, num4, 0, num2, out num7);
							while (l < k + num8)
							{
								if (l + num11 < num2 && array[l + num11] == array2[l])
								{
									num12++;
								}
								l++;
							}
							if ((num8 == num12 && num8 != 0) || num8 > num12 + 8)
							{
								break;
							}
							if (k + num11 < num2 && array[k + num11] == array2[k])
							{
								num12--;
							}
						}
						if (num8 != num12 || k == num4)
						{
							int num13 = 0;
							int num14 = 0;
							int num15 = 0;
							int num16 = 0;
							int num17 = 0;
							int num18 = 0;
							int num19 = 0;
							int num20 = 0;
							while (num9 + num20 < k && num10 + num20 < num2)
							{
								if (array[num10 + num20] == array2[num9 + num20])
								{
									num13++;
								}
								num20++;
								if (num13 * 2 - num20 > num14 * 2 - num15)
								{
									num14 = num13;
									num15 = num20;
								}
							}
							if (k < num4)
							{
								num13 = 0;
								int num21 = 1;
								while (k >= num9 + num21 && num7 >= num21)
								{
									if (array[num7 - num21] == array2[k - num21])
									{
										num13++;
									}
									if (num13 * 2 - num21 > num16 * 2 - num17)
									{
										num16 = num13;
										num17 = num21;
									}
									num21++;
								}
							}
							if (num9 + num15 > k - num17)
							{
								int num22 = num9 + num15 - (k - num17);
								num13 = 0;
								for (int m = 0; m < num22; m++)
								{
									if (array2[num9 + num15 - num22 + m] == array[num10 + num15 - num22 + m])
									{
										num13++;
									}
									if (array2[k - num17 + m] == array[num7 - num17 + m])
									{
										num13--;
									}
									if (num13 > num18)
									{
										num18 = num13;
										num19 = m + 1;
									}
								}
								num15 += num19 - num22;
								num17 -= num19;
							}
							for (int n = 0; n < num15; n++)
							{
								array3[num5 + n] = array2[num9 + n] - array[num10 + n];
							}
							for (int num23 = 0; num23 < k - num17 - (num9 + num15); num23++)
							{
								array4[num6 + num23] = array2[num9 + num15 + num23];
							}
							num5 += num15;
							num6 += k - num17 - (num9 + num15);
							byte[] array5 = new byte[8];
							this.EncodeOffset(num15, array5);
							stream.Write(array5, 0, 8);
							this.EncodeOffset(k - num17 - (num9 + num15), array5);
							stream.Write(array5, 0, 8);
							this.EncodeOffset(num7 - num17 - (num10 + num15), array5);
							stream.Write(array5, 0, 8);
							num9 = k - num17;
							num10 = num7 - num17;
							num11 = num7 - k;
						}
						this.ReportProgress((long)(num + k), (long)num3);
					}
					num += num4;
				}
				byte[] array6 = memoryStream.ToArray();
				num3 += array6.Length - num4;
				for (int num24 = 0; num24 < array6.Length; num24 += 65536)
				{
					binaryWriter.Write(array6, num24, Math.Min(65536, array6.Length - num24));
					this.ReportProgress((long)(num + num24), (long)num3);
				}
				num += array6.Length;
			}
			finally
			{
				((IDisposable)memoryStream).Dispose();
			}
			binaryWriter.Flush();
			long num25 = binaryWriter.BaseStream.Position - 32L;
			MemoryStream memoryStream2 = new MemoryStream();
			try
			{
				using (Stream stream2 = this.CreateCompressionStream(genum3_0, memoryStream2))
				{
					num3 += num5 - num4;
					for (int num26 = 0; num26 < num5; num26 += 65536)
					{
						stream2.Write(array3, num26, Math.Min(65536, num5 - num26));
						this.ReportProgress((long)(num + num26), (long)num3);
					}
					num += num5;
				}
				byte[] array7 = memoryStream2.ToArray();
				num3 += array7.Length - num4;
				for (int num27 = 0; num27 < array7.Length; num27 += 65536)
				{
					binaryWriter.Write(array7, num27, Math.Min(65536, array7.Length - num27));
					this.ReportProgress((long)(num += num27), (long)num3);
				}
			}
			finally
			{
				((IDisposable)memoryStream2).Dispose();
			}
			binaryWriter.Flush();
			long value = binaryWriter.BaseStream.Position - num25 - 32L;
			MemoryStream memoryStream3 = new MemoryStream();
			try
			{
				using (Stream stream3 = this.CreateCompressionStream(genum3_0, memoryStream3))
				{
					num3 += num6 - num4;
					for (int num28 = 0; num28 < num6; num28 += 65536)
					{
						stream3.Write(array4, num28, Math.Min(65536, num6 - num28));
						this.ReportProgress((long)(num + num28), (long)num3);
					}
					num += num6;
				}
				byte[] array8 = memoryStream3.ToArray();
				num3 += array8.Length - num4;
				for (int num29 = 0; num29 < array8.Length; num29 += 65536)
				{
					binaryWriter.Write(array8, num29, Math.Min(65536, array8.Length - num29));
					this.ReportProgress((long)(num + num29), (long)num3);
				}
			}
			finally
			{
				((IDisposable)memoryStream3).Dispose();
			}
			binaryWriter.Flush();
			binaryWriter.Seek(8, SeekOrigin.Begin);
			binaryWriter.Write(num25);
			binaryWriter.Write(value);
			if (this.progressHandler != null)
			{
				this.progressHandler(this, 1L, 1L);
			}
		}
		finally
		{
			((IDisposable)binaryWriter).Dispose();
		}
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00006D13 File Offset: 0x00004F13
	private void ReportProgress(long long_0, long long_1)
	{
		int num = this.lastPercent;
		this.lastPercent = (int)((float)long_0 / (float)long_1 * 100f);
		if (num != this.lastPercent && this.progressHandler != null)
		{
			this.progressHandler(this, long_0, long_1);
		}
	}

	// Token: 0x04000052 RID: 82
	private GDelegate0 progressHandler;

	// Token: 0x04000053 RID: 83
	private int lastPercent;
}
