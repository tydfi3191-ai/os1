using System;
using System.IO;
using System.Security.Cryptography;

// Token: 0x02000316 RID: 790
public sealed class GStream8 : CryptoStream
{
	// Token: 0x060017CE RID: 6094 RVA: 0x00014FEE File Offset: 0x000131EE
	public GStream8(Stream stream_0, GClass416 gclass416_0, CryptoStreamMode cryptoStreamMode_0) : base(stream_0, gclass416_0, cryptoStreamMode_0)
	{
		this.stream2 = stream_0;
		this._recoveredType05238758 = gclass416_0;
		this.byteArray2 = new byte[1024];
		this.number5 = 26;
		if (cryptoStreamMode_0 != CryptoStreamMode.Read)
		{
			throw new Exception("ZipAESStream only for read");
		}
	}

	// Token: 0x060017CF RID: 6095 RVA: 0x0007E048 File Offset: 0x0007C248
	public override int Read(byte[] array, int offset, int count)
	{
		int i = 0;
		while (i < count)
		{
			int num = this.number4 - this.number3;
			int num2 = this.number5 - num;
			if (this.byteArray2.Length - this.number4 < num2)
			{
				int num3 = 0;
				int j = this.number3;
				while (j < this.number4)
				{
					this.byteArray2[num3] = this.byteArray2[j];
					j++;
					num3++;
				}
				this.number4 -= this.number3;
				this.number3 = 0;
			}
			int num4 = this.stream2.Read(this.byteArray2, this.number4, num2);
			this.number4 += num4;
			num = this.number4 - this.number3;
			if (num < this.number5)
			{
				if (num > 10)
				{
					int num5 = num - 10;
					this._recoveredType05238758.TransformBlock(this.byteArray2, this.number3, num5, array, offset);
					i += num5;
					this.number3 += num5;
				}
				else if (num < 10)
				{
					throw new Exception("Internal error missed auth code");
				}
				byte[] array2 = this._recoveredType05238758.Method3085();
				for (int k = 0; k < 10; k++)
				{
					if (array2[k] != this.byteArray2[this.number3 + k])
					{
						throw new Exception("AES Authentication Code does not match. This is a super-CRC check on the data in the file after compression and encryption. \r\nThe file may be damaged.");
					}
				}
				return i;
			}
			this._recoveredType05238758.TransformBlock(this.byteArray2, this.number3, 16, array, offset);
			i += 16;
			offset += 16;
			this.number3 += 16;
		}
		return i;
	}

	// Token: 0x060017D0 RID: 6096 RVA: 0x0001502D File Offset: 0x0001322D
	public override void Write(byte[] array, int offset, int count)
	{
		throw new NotImplementedException();
	}

	// Token: 0x04000B21 RID: 2849
	private Stream stream2;

	// Token: 0x04000B22 RID: 2850
	private GClass416 _recoveredType05238758;

	// Token: 0x04000B23 RID: 2851
	private byte[] byteArray2;

	// Token: 0x04000B24 RID: 2852
	private int number3;

	// Token: 0x04000B25 RID: 2853
	private int number4;

	// Token: 0x04000B26 RID: 2854
	private int number5;
}
