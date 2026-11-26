using System;
using System.Security.Cryptography;

// Token: 0x02000312 RID: 786
public sealed class GClass407 : GClass405, IDisposable, ICryptoTransform
{
	// Token: 0x1700010C RID: 268
	// (get) Token: 0x06001793 RID: 6035 RVA: 0x00009E06 File Offset: 0x00008006
	public bool CanReuseTransform
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700010D RID: 269
	// (get) Token: 0x06001794 RID: 6036 RVA: 0x00009E06 File Offset: 0x00008006
	public int InputBlockSize
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x1700010E RID: 270
	// (get) Token: 0x06001795 RID: 6037 RVA: 0x00009E06 File Offset: 0x00008006
	public int OutputBlockSize
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x06001796 RID: 6038 RVA: 0x00009E06 File Offset: 0x00008006
	public bool CanTransformMultipleBlocks
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001797 RID: 6039 RVA: 0x00014BC1 File Offset: 0x00012DC1
	internal GClass407(byte[] byte_0)
	{
		base.SetKey(byte_0);
	}

	// Token: 0x06001798 RID: 6040 RVA: 0x0007BD94 File Offset: 0x00079F94
	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
	{
		byte[] array = new byte[inputCount];
		this.TransformBlock(inputBuffer, inputOffset, inputCount, array, 0);
		return array;
	}

	// Token: 0x06001799 RID: 6041 RVA: 0x0007BDB8 File Offset: 0x00079FB8
	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
	{
		for (int i = inputOffset; i < inputOffset + inputCount; i++)
		{
			byte b = inputBuffer[i] ^ base.DecryptByte();
			outputBuffer[outputOffset++] = b;
			base.UpdateKeys(b);
		}
		return inputCount;
	}

	// Token: 0x0600179A RID: 6042 RVA: 0x00014BD0 File Offset: 0x00012DD0
	public void Dispose()
	{
		base.ClearKeys();
	}
}
