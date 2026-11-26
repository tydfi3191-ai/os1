using System;
using System.Security.Cryptography;

// Token: 0x020002E8 RID: 744
public sealed class GClass416 : IDisposable, ICryptoTransform
{
	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x0600164A RID: 5706 RVA: 0x000141E3 File Offset: 0x000123E3
	public int InputBlockSize
	{
		get
		{
			return this.number4;
		}
	}

	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x0600164B RID: 5707 RVA: 0x000141E3 File Offset: 0x000123E3
	public int OutputBlockSize
	{
		get
		{
			return this.number4;
		}
	}

	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x0600164C RID: 5708 RVA: 0x00009E06 File Offset: 0x00008006
	public bool CanTransformMultipleBlocks
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x0600164D RID: 5709 RVA: 0x00009E06 File Offset: 0x00008006
	public bool CanReuseTransform
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600164E RID: 5710 RVA: 0x00078138 File Offset: 0x00076338
	public GClass416(string string_0, byte[] byte_0, int int_0, bool bool_0)
	{
		if (int_0 != 16 && int_0 != 32)
		{
			throw new Exception("Invalid blocksize " + int_0.ToString() + ". Must be 16 or 32.");
		}
		if (byte_0.Length != int_0 / 2)
		{
			throw new Exception("Invalid salt len. Must be " + (int_0 / 2).ToString() + " for blocksize " + int_0.ToString());
		}
		this.number4 = int_0;
		this.byteArray4 = new byte[this.number4];
		this.number5 = 16;
		Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(string_0, byte_0, 1000);
		RijndaelManaged rijndaelManaged = new RijndaelManaged
		{
			Mode = CipherMode.ECB
		};
		this.byteArray3 = new byte[this.number4];
		byte[] bytes = rfc2898DeriveBytes.GetBytes(this.number4);
		byte[] bytes2 = rfc2898DeriveBytes.GetBytes(this.number4);
		this.iCryptoTransform = rijndaelManaged.CreateEncryptor(bytes, bytes2);
		this.byteArray5 = rfc2898DeriveBytes.GetBytes(2);
		this.hMACSHA = new HMACSHA1(bytes2);
		this.flag3 = bool_0;
	}

	// Token: 0x0600164F RID: 5711 RVA: 0x00078238 File Offset: 0x00076438
	public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
	{
		if (!this.flag3)
		{
			this.hMACSHA.TransformBlock(inputBuffer, inputOffset, inputCount, inputBuffer, inputOffset);
		}
		for (int i = 0; i < inputCount; i++)
		{
			if (this.number5 == 16)
			{
				int num = 0;
				for (;;)
				{
					byte[] array = this.byteArray3;
					int num2 = num;
					byte b = array[num2] + 1;
					array[num2] = b;
					if (b != 0)
					{
						break;
					}
					num++;
				}
				this.iCryptoTransform.TransformBlock(this.byteArray3, 0, this.number4, this.byteArray4, 0);
				this.number5 = 0;
			}
			int num3 = i + outputOffset;
			byte b2 = inputBuffer[i + inputOffset];
			byte[] array2 = this.byteArray4;
			int num4 = this.number5;
			this.number5 = num4 + 1;
			outputBuffer[num3] = (b2 ^ array2[num4]);
		}
		if (this.flag3)
		{
			this.hMACSHA.TransformBlock(outputBuffer, outputOffset, inputCount, outputBuffer, outputOffset);
		}
		return inputCount;
	}

	// Token: 0x06001650 RID: 5712 RVA: 0x000141EB File Offset: 0x000123EB
	public byte[] GetByteArray2458_3084()
	{
		return this.byteArray5;
	}

	// Token: 0x06001651 RID: 5713 RVA: 0x00078300 File Offset: 0x00076500
	public byte[] Method3085()
	{
		if (!this.flag2)
		{
			byte[] inputBuffer = new byte[0];
			this.hMACSHA.TransformFinalBlock(inputBuffer, 0, 0);
			this.flag2 = true;
		}
		return this.hMACSHA.Hash;
	}

	// Token: 0x06001652 RID: 5714 RVA: 0x000141F3 File Offset: 0x000123F3
	public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
	{
		throw new NotImplementedException("ZipAESTransform.TransformFinalBlock");
	}

	// Token: 0x06001653 RID: 5715 RVA: 0x000141FF File Offset: 0x000123FF
	public void Dispose()
	{
		HMACSHA1 hmacsha = this.hMACSHA;
		if (hmacsha != null)
		{
			hmacsha.Dispose();
		}
		this.iCryptoTransform.Dispose();
	}

	// Token: 0x04000A73 RID: 2675
	private int number4;

	// Token: 0x04000A74 RID: 2676
	private ICryptoTransform iCryptoTransform;

	// Token: 0x04000A75 RID: 2677
	private readonly byte[] byteArray3;

	// Token: 0x04000A76 RID: 2678
	private byte[] byteArray4;

	// Token: 0x04000A77 RID: 2679
	private int number5;

	// Token: 0x04000A78 RID: 2680
	private byte[] byteArray5;

	// Token: 0x04000A79 RID: 2681
	private HMACSHA1 hMACSHA;

	// Token: 0x04000A7A RID: 2682
	private bool flag2;

	// Token: 0x04000A7B RID: 2683
	private bool flag3;
}
