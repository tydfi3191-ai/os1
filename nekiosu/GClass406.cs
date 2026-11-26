using System;
using System.Security.Cryptography;

// Token: 0x02000305 RID: 773
public sealed class GClass406 : GClass405, IDisposable, ICryptoTransform
{
	// Token: 0x17000108 RID: 264
	// (get) Token: 0x06001739 RID: 5945 RVA: 0x00009E06 File Offset: 0x00008006
	public bool CanReuseTransform
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000109 RID: 265
	// (get) Token: 0x0600173A RID: 5946 RVA: 0x00009E06 File Offset: 0x00008006
	public int InputBlockSize
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x1700010A RID: 266
	// (get) Token: 0x0600173B RID: 5947 RVA: 0x00009E06 File Offset: 0x00008006
	public int OutputBlockSize
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x1700010B RID: 267
	// (get) Token: 0x0600173C RID: 5948 RVA: 0x00009E06 File Offset: 0x00008006
	public bool CanTransformMultipleBlocks
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600173D RID: 5949 RVA: 0x00014BC1 File Offset: 0x00012DC1
	internal GClass406(byte[] byte_0)
	{
		base.SetKey(byte_0);
	}

	// Token: 0x0600173E RID: 5950 RVA: 0x0007ACCC File Offset: 0x00078ECC
	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
	{
		byte[] array = new byte[inputCount];
		this.TransformBlock(inputBuffer, inputOffset, inputCount, array, 0);
		return array;
	}

	// Token: 0x0600173F RID: 5951 RVA: 0x0007ACF0 File Offset: 0x00078EF0
	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
	{
		for (int i = inputOffset; i < inputOffset + inputCount; i++)
		{
			byte byte_ = inputBuffer[i];
			outputBuffer[outputOffset++] = (inputBuffer[i] ^ base.DecryptByte());
			base.UpdateKeys(byte_);
		}
		return inputCount;
	}

	// Token: 0x06001740 RID: 5952 RVA: 0x00014BD0 File Offset: 0x00012DD0
	public void Dispose()
	{
		base.ClearKeys();
	}
}
