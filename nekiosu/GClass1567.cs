using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

// Token: 0x02000BF7 RID: 3063
public sealed class GClass1567 : IDisposable, GInterface3
{
	// Token: 0x06005397 RID: 21399 RVA: 0x0020F868 File Offset: 0x0020DA68
	public GClass1567(GClass1558 gclass1558_1)
	{
		if (gclass1558_1 == null)
		{
			throw new ArgumentNullException();
		}
		if (gclass1558_1.method_0())
		{
			throw new NotSupportedException();
		}
		this.gclass1558_0 = gclass1558_1;
		this.byte_0 = new byte[gclass1558_1.GetOutputBlockSize()];
		this.int_0 = this.method_0();
		this.int_1 = this.method_1();
	}

	// Token: 0x06005398 RID: 21400 RVA: 0x00039D2B File Offset: 0x00037F2B
	private int method_0()
	{
		return this.gclass1558_0.GetInputBlockSize();
	}

	// Token: 0x06005399 RID: 21401 RVA: 0x00039D38 File Offset: 0x00037F38
	private int method_1()
	{
		return this.gclass1558_0.GetOutputBlockSize() - 10;
	}

	// Token: 0x0600539A RID: 21402 RVA: 0x00039D48 File Offset: 0x00037F48
	public int TransformBlock(byte[] byte_1, int int_2, int int_3, byte[] byte_2, int int_4, RandomNumberGenerator randomNumberGenerator_0)
	{
		return this.method_2(byte_1, int_2, int_3, byte_2, int_4, randomNumberGenerator_0);
	}

	// Token: 0x0600539B RID: 21403 RVA: 0x0020F8C4 File Offset: 0x0020DAC4
	private int method_2(byte[] byte_1, int int_2, int int_3, byte[] byte_2, int int_4, RandomNumberGenerator randomNumberGenerator_0)
	{
		int outputBlockSize = this.gclass1558_0.GetOutputBlockSize();
		byte[] array = this.byte_0;
		this.gclass1558_0.TransformBlock(byte_1, int_2, int_3, array, 0, randomNumberGenerator_0);
		byte b = array[0];
		bool flag = b != 2;
		int num = GClass1567.smethod_0(b, array, 0, outputBlockSize);
		num++;
		if (flag || num < 10)
		{
			throw new InvalidOperationException("Invalid block.");
		}
		int num2 = outputBlockSize - num;
		Buffer.BlockCopy(array, num, byte_2, int_4, num2);
		return num2;
	}

	// Token: 0x0600539C RID: 21404 RVA: 0x0020F938 File Offset: 0x0020DB38
	private static int smethod_0(byte byte_1, byte[] byte_2, int int_2, int int_3)
	{
		for (int num = int_2 + 1; num != int_2 + int_3; num++)
		{
			if (byte_2[num] == 0)
			{
				return num;
			}
		}
		return -1;
	}

	// Token: 0x0600539D RID: 21405 RVA: 0x00039D59 File Offset: 0x00037F59
	public void Dispose()
	{
		if (this.gclass1558_0 != null)
		{
			this.gclass1558_0.Dispose();
			this.gclass1558_0 = null;
		}
	}

	// Token: 0x0600539E RID: 21406 RVA: 0x00039D75 File Offset: 0x00037F75
	[CompilerGenerated]
	public int GetInputBlockSize()
	{
		return this.int_0;
	}

	// Token: 0x0600539F RID: 21407 RVA: 0x00039D7D File Offset: 0x00037F7D
	[CompilerGenerated]
	public int GetOutputBlockSize()
	{
		return this.int_1;
	}

	// Token: 0x04003F77 RID: 16247
	private GClass1558 gclass1558_0;

	// Token: 0x04003F78 RID: 16248
	private byte[] byte_0;

	// Token: 0x04003F79 RID: 16249
	private readonly int int_0;

	// Token: 0x04003F7A RID: 16250
	private readonly int int_1;
}
