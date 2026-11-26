using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

// Token: 0x02000302 RID: 770
[ComVisible(false)]
public sealed class GClass421 : GClass420
{
	// Token: 0x170000FF RID: 255
	// (get) Token: 0x0600170A RID: 5898 RVA: 0x00014949 File Offset: 0x00012B49
	// (set) Token: 0x0600170B RID: 5899 RVA: 0x0001494C File Offset: 0x00012B4C
	public override int BlockSize
	{
		get
		{
			return 8;
		}
		set
		{
			if (value != 8)
			{
				throw new CryptographicException("Block size is invalid");
			}
		}
	}

	// Token: 0x17000100 RID: 256
	// (get) Token: 0x0600170C RID: 5900 RVA: 0x0001495D File Offset: 0x00012B5D
	public override KeySizes[] LegalKeySizes
	{
		get
		{
			return new KeySizes[]
			{
				new KeySizes(96, 96, 0)
			};
		}
	}

	// Token: 0x17000101 RID: 257
	// (get) Token: 0x0600170D RID: 5901 RVA: 0x00014972 File Offset: 0x00012B72
	public override KeySizes[] LegalBlockSizes
	{
		get
		{
			return new KeySizes[]
			{
				new KeySizes(8, 8, 0)
			};
		}
	}

	// Token: 0x17000102 RID: 258
	// (get) Token: 0x0600170E RID: 5902 RVA: 0x00014985 File Offset: 0x00012B85
	// (set) Token: 0x0600170F RID: 5903 RVA: 0x000149A5 File Offset: 0x00012BA5
	public override byte[] Key
	{
		get
		{
			if (this.byteArray3 == null)
			{
				this.GenerateKey();
			}
			return (byte[])this.byteArray3.Clone();
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("#=zUkSU2UA=");
			}
			if (value.Length != 12)
			{
				throw new CryptographicException("Key size is illegal");
			}
			this.byteArray3 = (byte[])value.Clone();
		}
	}

	// Token: 0x06001710 RID: 5904 RVA: 0x00006E54 File Offset: 0x00005054
	public override void GenerateIV()
	{
	}

	// Token: 0x06001711 RID: 5905 RVA: 0x000149D8 File Offset: 0x00012BD8
	public override void GenerateKey()
	{
		this.byteArray3 = new byte[12];
		new Random().NextBytes(this.byteArray3);
	}

	// Token: 0x06001712 RID: 5906 RVA: 0x000149F7 File Offset: 0x00012BF7
	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV)
	{
		this.byteArray3 = rgbKey;
		return new GClass406(this.Key);
	}

	// Token: 0x06001713 RID: 5907 RVA: 0x00014A0B File Offset: 0x00012C0B
	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV)
	{
		this.byteArray3 = rgbKey;
		return new GClass407(this.Key);
	}

	// Token: 0x04000AD9 RID: 2777
	private byte[] byteArray3;
}
