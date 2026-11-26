using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x02000334 RID: 820
[ComVisible(false)]
public sealed class GClass450
{
	// Token: 0x0600194E RID: 6478 RVA: 0x000850A0 File Offset: 0x000832A0
	public void Method1455(GDelegate0 gdelegate0_0)
	{
		GDelegate0 gdelegate = this._recoveredType24360895;
		GDelegate0 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate0 value = (GDelegate0)Delegate.Combine(gdelegate2, gdelegate0_0);
			gdelegate = Interlocked.CompareExchange<GDelegate0>(ref this._recoveredType24360895, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x0600194F RID: 6479 RVA: 0x000850D8 File Offset: 0x000832D8
	public void Method1456(GDelegate0 gdelegate0_0)
	{
		GDelegate0 gdelegate = this._recoveredType24360895;
		GDelegate0 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GDelegate0 value = (GDelegate0)Delegate.Remove(gdelegate2, gdelegate0_0);
			gdelegate = Interlocked.CompareExchange<GDelegate0>(ref this._recoveredType24360895, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x06001950 RID: 6480 RVA: 0x00085110 File Offset: 0x00083310
	private static int Method1457(byte[] byte_0, int int_0)
	{
		int num = (int)(byte_0[7 + int_0] & 127);
		num *= 256;
		num += (int)byte_0[6 + int_0];
		num *= 256;
		num += (int)byte_0[5 + int_0];
		num *= 256;
		num += (int)byte_0[4 + int_0];
		num *= 256;
		num += (int)byte_0[3 + int_0];
		num *= 256;
		num += (int)byte_0[2 + int_0];
		num *= 256;
		num += (int)byte_0[1 + int_0];
		num *= 256;
		num += (int)byte_0[int_0];
		if ((byte_0[7 + int_0] & 128) > 0)
		{
			num = -num;
		}
		return num;
	}

	// Token: 0x06001951 RID: 6481 RVA: 0x000851A8 File Offset: 0x000833A8
	public void Method1458(string string_0, string string_1, string string_2, GEnum3 genum3_0)
	{
		long num;
		long num2;
		long num3;
		using (FileStream fileStream = File.OpenRead(string_2))
		{
			byte[] array = new byte[32];
			if (fileStream.Read(array, 0, 32) < 32)
			{
				throw new Exception("invalid patch file (too small)");
			}
			if (!GClass450.Method1460(array, "BSDIFF40", 0, 8))
			{
				throw new Exception("invalid patch file (no magic)");
			}
			num = (long)GClass450.Method1457(array, 8);
			num2 = (long)GClass450.Method1457(array, 16);
			num3 = (long)GClass450.Method1457(array, 24);
			if (num < 0L || num2 < 0L || num3 < 0L)
			{
				throw new Exception("invalid patch file (sizes are corrupt)");
			}
		}
		long long_ = num3 * 3L;
		byte[] array2;
		byte[] array3;
		byte[] array4;
		using (FileStream fileStream2 = File.OpenRead(string_2))
		{
			fileStream2.Seek(32L, SeekOrigin.Begin);
			array2 = new byte[num];
			fileStream2.Read(array2, 0, array2.Length);
			array3 = new byte[num2];
			fileStream2.Read(array3, 0, array3.Length);
			array4 = new byte[fileStream2.Length - fileStream2.Position];
			fileStream2.Read(array4, 0, array4.Length);
		}
		Stream stream;
		Stream stream2;
		Stream stream3;
		if (genum3_0 == (GEnum3)1)
		{
			stream = new GStream4(new MemoryStream(array2));
			stream2 = new GStream4(new MemoryStream(array3));
			stream3 = new GStream4(new MemoryStream(array4));
		}
		else
		{
			stream = new GStream11(new MemoryStream(array2), (GEnum91)1, (GEnum90)9);
			stream2 = new GStream11(new MemoryStream(array3), (GEnum91)1, (GEnum90)9);
			stream3 = new GStream11(new MemoryStream(array4), (GEnum91)1, (GEnum90)9);
		}
		int num4 = 1048573;
		FileStream fileStream3 = new FileStream(string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		byte[] array5;
		try
		{
			array5 = new byte[(int)fileStream3.Length];
			for (int i = 0; i < array5.Length; i += num4)
			{
				fileStream3.Read(array5, i, Math.Min(num4, array5.Length - i));
				this.Method1459((long)i, long_);
			}
		}
		finally
		{
			((IDisposable)fileStream3).Dispose();
		}
		byte[] array6 = new byte[num3];
		long num5 = (long)array5.Length;
		int num6 = 0;
		int num7 = 0;
		int[] array7 = new int[3];
		byte[] array8 = new byte[8];
		while ((long)num6 < num3)
		{
			int num8;
			for (int j = 0; j <= 2; j++)
			{
				num8 = stream.Read(array8, 0, 8);
				if (num8 < 8)
				{
					throw new Exception("invalid patch file (corrupt)");
				}
				array7[j] = GClass450.Method1457(array8, 0);
			}
			if ((long)(num6 + array7[0]) > num3)
			{
				throw new Exception("invalid patch file (corrupt)");
			}
			num8 = 0;
			for (int k = num6; k < num6 + array7[0]; k += 65536)
			{
				num8 += stream2.Read(array6, k, Math.Min(65536, num6 + array7[0] - k));
				this.Method1459(num3 + (long)num6 + (long)num8, long_);
			}
			if (num8 < array7[0])
			{
				throw new Exception("invalid patch file (corrupt)");
			}
			for (int l = 0; l < array7[0]; l++)
			{
				if (num7 + l >= 0 && (long)(num7 + l) < num5)
				{
					byte[] array9 = array6;
					int num9 = num6 + l;
					array9[num9] += array5[num7 + l];
				}
			}
			num6 += array7[0];
			num7 += array7[0];
			if ((long)num6 > num3)
			{
				throw new Exception("invalid patch file (corrupt)");
			}
			num8 = stream3.Read(array6, num6, array7[1]);
			if (num8 < array7[1])
			{
				throw new Exception("invalid patch file (corrupt)");
			}
			num6 += array7[1];
			num7 += array7[2];
		}
		stream.Close();
		stream2.Close();
		stream3.Close();
		using (FileStream fileStream4 = File.Create(string_1))
		{
			for (int m = 0; m < array6.Length; m += num4)
			{
				fileStream4.Write(array6, m, Math.Min(num4, array6.Length - m));
				this.Method1459(num3 * 2L + (long)m, long_);
			}
		}
		if (this._recoveredType24360895 != null)
		{
			this._recoveredType24360895(this, 1L, 1L);
		}
	}

	// Token: 0x06001952 RID: 6482 RVA: 0x000160D0 File Offset: 0x000142D0
	private void Method1459(long long_0, long long_1)
	{
		int num = this.number3;
		this.number3 = (int)((float)long_0 / (float)long_1 * 100f);
		if (num != this.number3 && this._recoveredType24360895 != null)
		{
			this._recoveredType24360895(this, long_0, long_1);
		}
	}

	// Token: 0x06001953 RID: 6483 RVA: 0x00085604 File Offset: 0x00083804
	private static bool Method1460(byte[] byte_0, string string_0, int int_0, int int_1)
	{
		for (int i = int_0; i < int_0 + int_1; i++)
		{
			if ((char)byte_0[i] != string_0[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000BC0 RID: 3008
	private GDelegate0 _recoveredType24360895;

	// Token: 0x04000BC1 RID: 3009
	private int number3;
}
