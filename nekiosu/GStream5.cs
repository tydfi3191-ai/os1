using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

// Token: 0x02000303 RID: 771
[ComVisible(false)]
public class GStream5 : Stream
{
	// Token: 0x17000103 RID: 259
	// (get) Token: 0x06001715 RID: 5909 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanRead
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000104 RID: 260
	// (get) Token: 0x06001716 RID: 5910 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanSeek
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000105 RID: 261
	// (get) Token: 0x06001717 RID: 5911 RVA: 0x00014A27 File Offset: 0x00012C27
	public override bool CanWrite
	{
		get
		{
			return this.stream2.CanWrite;
		}
	}

	// Token: 0x17000106 RID: 262
	// (get) Token: 0x06001718 RID: 5912 RVA: 0x00014A34 File Offset: 0x00012C34
	public override long Length
	{
		get
		{
			return this.stream2.Length;
		}
	}

	// Token: 0x17000107 RID: 263
	// (get) Token: 0x06001719 RID: 5913 RVA: 0x00014A41 File Offset: 0x00012C41
	// (set) Token: 0x0600171A RID: 5914 RVA: 0x00014A4E File Offset: 0x00012C4E
	public override long Position
	{
		get
		{
			return this.stream2.Position;
		}
		set
		{
			throw new NotSupportedException("Position property not supported");
		}
	}

	// Token: 0x0600171B RID: 5915 RVA: 0x00014A5A File Offset: 0x00012C5A
	public GStream5(Stream stream_0) : this(stream_0, new GClass400(), 512)
	{
	}

	// Token: 0x0600171C RID: 5916 RVA: 0x00014A6D File Offset: 0x00012C6D
	public GStream5(Stream stream_0, GClass400 gclass400_0) : this(stream_0, gclass400_0, 512)
	{
	}

	// Token: 0x0600171D RID: 5917 RVA: 0x0007A8D4 File Offset: 0x00078AD4
	public GStream5(Stream stream_0, GClass400 gclass400_0, int int_0)
	{
		if (stream_0 == null)
		{
			throw new ArgumentNullException("baseOutputStream");
		}
		if (!stream_0.CanWrite)
		{
			throw new ArgumentException("Must support writing", "baseOutputStream");
		}
		if (gclass400_0 == null)
		{
			throw new ArgumentNullException("deflater");
		}
		if (int_0 < 512)
		{
			throw new ArgumentOutOfRangeException("bufferSize");
		}
		this.stream2 = stream_0;
		this.byteArray5 = new byte[int_0];
		this.deflater2 = gclass400_0;
	}

	// Token: 0x0600171E RID: 5918 RVA: 0x0007A950 File Offset: 0x00078B50
	public virtual void _0006_2003_2009_2001_2002_200A_2006_2008_200B_2000_2004_2009_2009_2004_200A_2005_2007_2003_2005_2003_200B_2003_2002()
	{
		this.deflater2.Finish();
		while (!this.deflater2.IsFinished())
		{
			int num = this.deflater2.Method10469(this.byteArray5, 0, this.byteArray5.Length);
			if (num <= 0)
			{
				break;
			}
			if (this.iCryptoTransform != null)
			{
				this.Method9084(this.byteArray5, 0, num);
			}
			this.stream2.Write(this.byteArray5, 0, num);
		}
		if (!this.deflater2.IsFinished())
		{
			throw new GException12("Can't deflate all input?");
		}
		this.stream2.Flush();
		if (this.iCryptoTransform != null)
		{
			if (this.iCryptoTransform is GClass416)
			{
				this.byteArray4 = ((GClass416)this.iCryptoTransform).Method3085();
			}
			this.iCryptoTransform.Dispose();
			this.iCryptoTransform = null;
		}
	}

	// Token: 0x0600171F RID: 5919 RVA: 0x00014A7C File Offset: 0x00012C7C
	public bool _0006_200A_200B_2004_2009_2005_200A_2000_2007_2001_2008_2003_2007_2000_200A_200A_2009_2000_2009_200B_2003_2002_2008_2000()
	{
		return this.flag4;
	}

	// Token: 0x06001720 RID: 5920 RVA: 0x00014A84 File Offset: 0x00012C84
	public void _0005_2000_200A_200A_2009_200A_2006_2009_200A_2003_2003_2006_2006(bool bool_0)
	{
		this.flag4 = bool_0;
	}

	// Token: 0x06001721 RID: 5921 RVA: 0x00014A8D File Offset: 0x00012C8D
	public bool _0002_2005_2009_200A_200A_2007_2005_2005_2009_2006_200B_2004_2008_2009_200A_2002_2006()
	{
		return this.stream2.CanSeek;
	}

	// Token: 0x06001722 RID: 5922 RVA: 0x00014A9A File Offset: 0x00012C9A
	public string _0006_2000_2006_2003_2001_200B_2008_2001_2004_2006_2008_2006_2008_2001_2006_2004_200A_2004_2005_2007_2003_2009_2005()
	{
		return this.text2;
	}

	// Token: 0x06001723 RID: 5923 RVA: 0x00014AA2 File Offset: 0x00012CA2
	public void _000F_200B_2004_2005_2008_2005_2003_2000_2003_200A_2007_2002_2005_2006_2002_2005_2008_2002_2009_2000_200A_2006_2009_2004(string string_0)
	{
		if (string_0 != null && string_0.Length == 0)
		{
			this.text2 = null;
			return;
		}
		this.text2 = string_0;
	}

	// Token: 0x06001724 RID: 5924 RVA: 0x00014ABE File Offset: 0x00012CBE
	protected void Method9084(byte[] byte_0, int int_0, int int_1)
	{
		this.iCryptoTransform.TransformBlock(byte_0, 0, int_1, byte_0, 0);
	}

	// Token: 0x06001725 RID: 5925 RVA: 0x0007AA20 File Offset: 0x00078C20
	protected void Method9085(string string_0)
	{
		GClass421 gclass = new GClass421();
		byte[] rgbKey = GClass420.Method7523(GClass418.Method4014(string_0));
		this.iCryptoTransform = gclass.CreateEncryptor(rgbKey, null);
	}

	// Token: 0x06001726 RID: 5926 RVA: 0x0007AA50 File Offset: 0x00078C50
	protected void Method9086(GClass443 gclass443_0, string string_0, out byte[] byte_0, out byte[] byte_1)
	{
		byte_0 = new byte[gclass443_0.Method12817()];
		if (GStream5.rNGCryptoServiceProvider == null)
		{
			GStream5.rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
		}
		GStream5.rNGCryptoServiceProvider.GetBytes(byte_0);
		int int_ = gclass443_0.Method12814() / 8;
		this.iCryptoTransform = new GClass416(string_0, byte_0, int_, true);
		byte_1 = ((GClass416)this.iCryptoTransform).GetByteArray2458_3084();
	}

	// Token: 0x06001727 RID: 5927 RVA: 0x0007AAB4 File Offset: 0x00078CB4
	protected void Method9087()
	{
		while (!this.deflater2.IsNeedingInput())
		{
			int num = this.deflater2.Method10469(this.byteArray5, 0, this.byteArray5.Length);
			if (num <= 0)
			{
				break;
			}
			if (this.iCryptoTransform != null)
			{
				this.Method9084(this.byteArray5, 0, num);
			}
			this.stream2.Write(this.byteArray5, 0, num);
		}
		if (!this.deflater2.IsNeedingInput())
		{
			throw new GException12("DeflaterOutputStream can't deflate all input?");
		}
	}

	// Token: 0x06001728 RID: 5928 RVA: 0x00014AD1 File Offset: 0x00012CD1
	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException("DeflaterOutputStream Seek not supported");
	}

	// Token: 0x06001729 RID: 5929 RVA: 0x00014ADD File Offset: 0x00012CDD
	public override void SetLength(long value)
	{
		throw new NotSupportedException("DeflaterOutputStream SetLength not supported");
	}

	// Token: 0x0600172A RID: 5930 RVA: 0x00014AE9 File Offset: 0x00012CE9
	public override int ReadByte()
	{
		throw new NotSupportedException("DeflaterOutputStream ReadByte not supported");
	}

	// Token: 0x0600172B RID: 5931 RVA: 0x00014AF5 File Offset: 0x00012CF5
	public override int Read(byte[] array, int offset, int count)
	{
		throw new NotSupportedException("DeflaterOutputStream Read not supported");
	}

	// Token: 0x0600172C RID: 5932 RVA: 0x00014B01 File Offset: 0x00012D01
	public override IAsyncResult BeginRead(byte[] array, int offset, int numBytes, AsyncCallback userCallback, object stateObject)
	{
		throw new NotSupportedException("DeflaterOutputStream BeginRead not currently supported");
	}

	// Token: 0x0600172D RID: 5933 RVA: 0x00014B0D File Offset: 0x00012D0D
	public override IAsyncResult BeginWrite(byte[] array, int offset, int numBytes, AsyncCallback userCallback, object stateObject)
	{
		throw new NotSupportedException("BeginWrite is not supported");
	}

	// Token: 0x0600172E RID: 5934 RVA: 0x00014B19 File Offset: 0x00012D19
	public override void Flush()
	{
		this.deflater2.Flush();
		this.Method9087();
		this.stream2.Flush();
	}

	// Token: 0x0600172F RID: 5935 RVA: 0x0007AB34 File Offset: 0x00078D34
	public override void Close()
	{
		if (this.flag3)
		{
			return;
		}
		this.flag3 = true;
		try
		{
			this._0006_2003_2009_2001_2002_200A_2006_2008_200B_2000_2004_2009_2009_2004_200A_2005_2007_2003_2005_2003_200B_2003_2002();
			if (this.iCryptoTransform != null)
			{
				this.Method9088();
				this.iCryptoTransform.Dispose();
				this.iCryptoTransform = null;
			}
		}
		finally
		{
			if (this.flag4)
			{
				this.stream2.Close();
			}
		}
	}

	// Token: 0x06001730 RID: 5936 RVA: 0x00014B37 File Offset: 0x00012D37
	private void Method9088()
	{
		if (this.iCryptoTransform is GClass416)
		{
			this.byteArray4 = ((GClass416)this.iCryptoTransform).Method3085();
		}
	}

	// Token: 0x06001731 RID: 5937 RVA: 0x00014B5C File Offset: 0x00012D5C
	public override void WriteByte(byte value)
	{
		this.Write(new byte[]
		{
			value
		}, 0, 1);
	}

	// Token: 0x06001732 RID: 5938 RVA: 0x00014B70 File Offset: 0x00012D70
	public override void Write(byte[] array, int offset, int count)
	{
		this.deflater2.Method10464(array, offset, count);
		this.Method9087();
	}

	// Token: 0x04000ADA RID: 2778
	private string text2;

	// Token: 0x04000ADB RID: 2779
	private ICryptoTransform iCryptoTransform;

	// Token: 0x04000ADC RID: 2780
	protected byte[] byteArray4;

	// Token: 0x04000ADD RID: 2781
	private byte[] byteArray5;

	// Token: 0x04000ADE RID: 2782
	protected GClass400 deflater2;

	// Token: 0x04000ADF RID: 2783
	protected Stream stream2;

	// Token: 0x04000AE0 RID: 2784
	private bool flag3;

	// Token: 0x04000AE1 RID: 2785
	private bool flag4 = true;

	// Token: 0x04000AE2 RID: 2786
	private static RNGCryptoServiceProvider rNGCryptoServiceProvider;
}
