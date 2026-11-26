using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Permissions;

// Token: 0x02000033 RID: 51
[ComVisible(false)]
[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
public sealed class GClass30 : GClass29
{
	// Token: 0x17000012 RID: 18
	// (get) Token: 0x0600013A RID: 314 RVA: 0x0000719C File Offset: 0x0000539C
	// (set) Token: 0x0600013B RID: 315 RVA: 0x000071A9 File Offset: 0x000053A9
	public override int FeedbackSize
	{
		get
		{
			return this.rijndaelManaged.FeedbackSize;
		}
		set
		{
			this.rijndaelManaged.FeedbackSize = value;
		}
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x0600013C RID: 316 RVA: 0x000071B7 File Offset: 0x000053B7
	// (set) Token: 0x0600013D RID: 317 RVA: 0x000071C4 File Offset: 0x000053C4
	public override byte[] IV
	{
		get
		{
			return this.rijndaelManaged.IV;
		}
		set
		{
			this.rijndaelManaged.IV = value;
		}
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x0600013E RID: 318 RVA: 0x000071D2 File Offset: 0x000053D2
	// (set) Token: 0x0600013F RID: 319 RVA: 0x000071DF File Offset: 0x000053DF
	public override byte[] Key
	{
		get
		{
			return this.rijndaelManaged.Key;
		}
		set
		{
			this.rijndaelManaged.Key = value;
		}
	}

	// Token: 0x17000015 RID: 21
	// (get) Token: 0x06000140 RID: 320 RVA: 0x000071ED File Offset: 0x000053ED
	// (set) Token: 0x06000141 RID: 321 RVA: 0x000071FA File Offset: 0x000053FA
	public override int KeySize
	{
		get
		{
			return this.rijndaelManaged.KeySize;
		}
		set
		{
			this.rijndaelManaged.KeySize = value;
		}
	}

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x06000142 RID: 322 RVA: 0x00007208 File Offset: 0x00005408
	// (set) Token: 0x06000143 RID: 323 RVA: 0x00007215 File Offset: 0x00005415
	public override CipherMode Mode
	{
		get
		{
			return this.rijndaelManaged.Mode;
		}
		set
		{
			if (value == CipherMode.CFB || value == CipherMode.OFB)
			{
				throw new CryptographicException("Invalid cipher mode");
			}
			this.rijndaelManaged.Mode = value;
		}
	}

	// Token: 0x17000017 RID: 23
	// (get) Token: 0x06000144 RID: 324 RVA: 0x00007236 File Offset: 0x00005436
	// (set) Token: 0x06000145 RID: 325 RVA: 0x00007243 File Offset: 0x00005443
	public override PaddingMode Padding
	{
		get
		{
			return this.rijndaelManaged.Padding;
		}
		set
		{
			this.rijndaelManaged.Padding = value;
		}
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00007251 File Offset: 0x00005451
	public GClass30()
	{
		this.rijndaelManaged = new RijndaelManaged();
		this.rijndaelManaged.BlockSize = this.BlockSize;
		this.rijndaelManaged.KeySize = this.KeySize;
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00007286 File Offset: 0x00005486
	public override ICryptoTransform CreateDecryptor()
	{
		return this.rijndaelManaged.CreateDecryptor();
	}

	// Token: 0x06000148 RID: 328 RVA: 0x0003F5B0 File Offset: 0x0003D7B0
	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV)
	{
		if (rgbKey == null)
		{
			throw new ArgumentNullException("#=zGDlk81Y=");
		}
		if (!base.ValidKeySize(rgbKey.Length * 8))
		{
			throw new ArgumentException("Invalid key size", "#=zGDlk81Y=");
		}
		if (rgbIV != null && rgbIV.Length * 8 != this.BlockSizeValue)
		{
			throw new ArgumentException("Invalid IV size", "#=zq0Xh6lQ=");
		}
		return this.rijndaelManaged.CreateDecryptor(rgbKey, rgbIV);
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00007293 File Offset: 0x00005493
	public override ICryptoTransform CreateEncryptor()
	{
		return this.rijndaelManaged.CreateEncryptor();
	}

	// Token: 0x0600014A RID: 330 RVA: 0x0003F618 File Offset: 0x0003D818
	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV)
	{
		if (rgbKey == null)
		{
			throw new ArgumentNullException("#=zGDlk81Y=");
		}
		if (!base.ValidKeySize(rgbKey.Length * 8))
		{
			throw new ArgumentException("Invalid key size", "#=zGDlk81Y=");
		}
		if (rgbIV != null && rgbIV.Length * 8 != this.BlockSizeValue)
		{
			throw new ArgumentException("Invalid IV size", "#=zq0Xh6lQ=");
		}
		return this.rijndaelManaged.CreateEncryptor(rgbKey, rgbIV);
	}

	// Token: 0x0600014B RID: 331 RVA: 0x000072A0 File Offset: 0x000054A0
	protected override void Dispose(bool disposing)
	{
		base.Dispose(disposing);
		if (disposing)
		{
			((IDisposable)this.rijndaelManaged).Dispose();
		}
	}

	// Token: 0x0600014C RID: 332 RVA: 0x000072B7 File Offset: 0x000054B7
	public override void GenerateIV()
	{
		this.rijndaelManaged.GenerateIV();
	}

	// Token: 0x0600014D RID: 333 RVA: 0x000072C4 File Offset: 0x000054C4
	public override void GenerateKey()
	{
		this.rijndaelManaged.GenerateKey();
	}

	// Token: 0x0400007F RID: 127
	private RijndaelManaged rijndaelManaged;
}
