using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

// Token: 0x0200034A RID: 842
[ComVisible(false)]
public sealed class GStream14 : Stream
{
	// Token: 0x17000131 RID: 305
	// (get) Token: 0x06001A16 RID: 6678 RVA: 0x00016A24 File Offset: 0x00014C24
	public override bool CanRead
	{
		get
		{
			if (this.flag2)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			return this.zlibBaseStream.innerStream.CanRead;
		}
	}

	// Token: 0x17000132 RID: 306
	// (get) Token: 0x06001A17 RID: 6679 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanSeek
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x06001A18 RID: 6680 RVA: 0x00016A49 File Offset: 0x00014C49
	public override bool CanWrite
	{
		get
		{
			if (this.flag2)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			return this.zlibBaseStream.innerStream.CanWrite;
		}
	}

	// Token: 0x17000134 RID: 308
	// (get) Token: 0x06001A19 RID: 6681 RVA: 0x0001502D File Offset: 0x0001322D
	public override long Length
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x17000135 RID: 309
	// (get) Token: 0x06001A1A RID: 6682 RVA: 0x00089F18 File Offset: 0x00088118
	// (set) Token: 0x06001A1B RID: 6683 RVA: 0x0001502D File Offset: 0x0001322D
	public override long Position
	{
		get
		{
			if (this.zlibBaseStream.streamMode == (GStream15.GEnum92)0)
			{
				return this.zlibBaseStream.zlibCodec.number9;
			}
			if (this.zlibBaseStream.streamMode == (GStream15.GEnum92)1)
			{
				return this.zlibBaseStream.zlibCodec.number8;
			}
			return 0L;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x06001A1C RID: 6684 RVA: 0x00016A6E File Offset: 0x00014C6E
	public GStream14(Stream stream_0, GEnum91 genum91_0) : this(stream_0, genum91_0, (GEnum90)6, false)
	{
	}

	// Token: 0x06001A1D RID: 6685 RVA: 0x00016A7A File Offset: 0x00014C7A
	public GStream14(Stream stream_0, GEnum91 genum91_0, GEnum90 genum90_0) : this(stream_0, genum91_0, genum90_0, false)
	{
	}

	// Token: 0x06001A1E RID: 6686 RVA: 0x00016A86 File Offset: 0x00014C86
	public GStream14(Stream stream_0, GEnum91 genum91_0, bool bool_0) : this(stream_0, genum91_0, (GEnum90)6, bool_0)
	{
	}

	// Token: 0x06001A1F RID: 6687 RVA: 0x00016A92 File Offset: 0x00014C92
	public GStream14(Stream stream_0, GEnum91 genum91_0, GEnum90 genum90_0, bool bool_0)
	{
		this.zlibBaseStream = new GStream15(stream_0, genum91_0, genum90_0, (GEnum87)1950, bool_0);
	}

	// Token: 0x06001A20 RID: 6688 RVA: 0x00089F6C File Offset: 0x0008816C
	public static byte[] Method12125(byte[] byte_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		byte[] result;
		try
		{
			Stream stream = new GStream14(memoryStream, (GEnum91)0, (GEnum90)9);
			try
			{
				stream.Write(byte_0, 0, byte_0.Length);
			}
			finally
			{
				((IDisposable)stream).Dispose();
			}
			result = memoryStream.ToArray();
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
		return result;
	}

	// Token: 0x06001A21 RID: 6689 RVA: 0x00089FCC File Offset: 0x000881CC
	public static byte[] Method12126(string string_0)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(string_0);
		MemoryStream memoryStream = new MemoryStream();
		byte[] result;
		try
		{
			Stream stream = new GStream14(memoryStream, (GEnum91)0, (GEnum90)9);
			try
			{
				stream.Write(bytes, 0, bytes.Length);
			}
			finally
			{
				((IDisposable)stream).Dispose();
			}
			result = memoryStream.ToArray();
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
		return result;
	}

	// Token: 0x06001A22 RID: 6690 RVA: 0x0008A038 File Offset: 0x00088238
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (!this.flag2)
			{
				if (disposing && this.zlibBaseStream != null)
				{
					this.zlibBaseStream.Close();
				}
				this.flag2 = true;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	// Token: 0x06001A23 RID: 6691 RVA: 0x00016AAF File Offset: 0x00014CAF
	public override void Flush()
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("ZlibStream");
		}
		this.zlibBaseStream.Flush();
	}

	// Token: 0x06001A24 RID: 6692 RVA: 0x00016ACF File Offset: 0x00014CCF
	public override int Read(byte[] array, int offset, int count)
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("ZlibStream");
		}
		return this.zlibBaseStream.Read(array, offset, count);
	}

	// Token: 0x06001A25 RID: 6693 RVA: 0x0001502D File Offset: 0x0001322D
	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06001A26 RID: 6694 RVA: 0x0001502D File Offset: 0x0001322D
	public override void SetLength(long value)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06001A27 RID: 6695 RVA: 0x0008A084 File Offset: 0x00088284
	public static byte[] Method12127(byte[] byte_0)
	{
		byte[] array = new byte[1024];
		MemoryStream memoryStream = new MemoryStream();
		byte[] result;
		try
		{
			MemoryStream memoryStream2 = new MemoryStream(byte_0);
			try
			{
				Stream stream = new GStream14(memoryStream2, (GEnum91)1);
				try
				{
					int count;
					while ((count = stream.Read(array, 0, array.Length)) != 0)
					{
						memoryStream.Write(array, 0, count);
					}
				}
				finally
				{
					((IDisposable)stream).Dispose();
				}
				result = memoryStream.ToArray();
			}
			finally
			{
				((IDisposable)memoryStream2).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
		return result;
	}

	// Token: 0x06001A28 RID: 6696 RVA: 0x0008A11C File Offset: 0x0008831C
	public static string Method12128(byte[] byte_0)
	{
		byte[] array = new byte[1024];
		Encoding utf = Encoding.UTF8;
		MemoryStream memoryStream = new MemoryStream();
		string result;
		try
		{
			MemoryStream memoryStream2 = new MemoryStream(byte_0);
			try
			{
				Stream stream = new GStream14(memoryStream2, (GEnum91)1);
				try
				{
					int count;
					while ((count = stream.Read(array, 0, array.Length)) != 0)
					{
						memoryStream.Write(array, 0, count);
					}
				}
				finally
				{
					((IDisposable)stream).Dispose();
				}
				memoryStream.Seek(0L, SeekOrigin.Begin);
				result = new StreamReader(memoryStream, utf).ReadToEnd();
			}
			finally
			{
				((IDisposable)memoryStream2).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
		return result;
	}

	// Token: 0x06001A29 RID: 6697 RVA: 0x00016AF2 File Offset: 0x00014CF2
	public override void Write(byte[] array, int offset, int count)
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("ZlibStream");
		}
		this.zlibBaseStream.Write(array, offset, count);
	}

	// Token: 0x06001A2A RID: 6698 RVA: 0x00016B15 File Offset: 0x00014D15
	public int _0006_200A_2006_2004_200B_2001_2007_2002_2000_2001_2004_2009_200B_2009_2009_200A_2005_2007_2004_2005_2004_200B_2003_2002_2008_2009()
	{
		return this.zlibBaseStream.bufferSize;
	}

	// Token: 0x06001A2B RID: 6699 RVA: 0x0008A1D4 File Offset: 0x000883D4
	public void _0006_2004_2008_2007_2006_2008_2009_2001_2003_2009_2004_2004_2001_2002_2002_2007_2006_200A_2001_2003_2002_2001_200B_2009_2009_2008_2001_2008_2003_2004(int int_0)
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("ZlibStream");
		}
		if (this.zlibBaseStream.workingBuffer != null)
		{
			throw new GException15("The working buffer is already set.");
		}
		if (int_0 < 128)
		{
			throw new GException15(string.Format("Don't be silly. {0} bytes?? Use a bigger buffer.", int_0));
		}
		this.zlibBaseStream.bufferSize = int_0;
	}

	// Token: 0x06001A2C RID: 6700 RVA: 0x00016B22 File Offset: 0x00014D22
	public GEnum88 _0005_2007_2002_2000_2002_2009_2003_200A_2007_2000_200B_200B_2006_2005_200A_200B_2007()
	{
		return this.zlibBaseStream.flushMode;
	}

	// Token: 0x06001A2D RID: 6701 RVA: 0x00016B2F File Offset: 0x00014D2F
	public void _0003_2006_2008_200B_2000_2007_2003_2005_2009_200A_2006_200B_200A_2009_2007_2005_2001_2004_2007_2000_2009_2007_200A_2009_2009_200A_2006_2003_200A(GEnum88 genum88_0)
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("ZlibStream");
		}
		this.zlibBaseStream.flushMode = genum88_0;
	}

	// Token: 0x06001A2E RID: 6702 RVA: 0x00016B50 File Offset: 0x00014D50
	public long _0002_2003_2008_2008_2004_200B_2008_2006_2009_2005_2005_2004_2008_2007_2002_200A_2001_2007_2003_200B()
	{
		return this.zlibBaseStream.zlibCodec.number8;
	}

	// Token: 0x06001A2F RID: 6703 RVA: 0x00016B62 File Offset: 0x00014D62
	public long _0005_2005_2002_2005_2008_2009_2000_2004_200B_2004_2000_2008()
	{
		return this.zlibBaseStream.zlibCodec.number9;
	}

	// Token: 0x04000C60 RID: 3168
	internal GStream15 zlibBaseStream;

	// Token: 0x04000C61 RID: 3169
	private bool flag2;
}
