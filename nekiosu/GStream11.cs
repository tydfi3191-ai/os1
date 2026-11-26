using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

// Token: 0x0200033E RID: 830
[ComVisible(false)]
public sealed class GStream11 : Stream
{
	// Token: 0x17000122 RID: 290
	// (get) Token: 0x0600199D RID: 6557 RVA: 0x0001632C File Offset: 0x0001452C
	public override bool CanRead
	{
		get
		{
			if (this.flag2)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			return this.zlibBaseStream.innerStream.CanRead;
		}
	}

	// Token: 0x17000123 RID: 291
	// (get) Token: 0x0600199E RID: 6558 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanSeek
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x0600199F RID: 6559 RVA: 0x00016351 File Offset: 0x00014551
	public override bool CanWrite
	{
		get
		{
			if (this.flag2)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			return this.zlibBaseStream.innerStream.CanWrite;
		}
	}

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x060019A0 RID: 6560 RVA: 0x0001502D File Offset: 0x0001322D
	public override long Length
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x060019A1 RID: 6561 RVA: 0x00087F1C File Offset: 0x0008611C
	// (set) Token: 0x060019A2 RID: 6562 RVA: 0x0001502D File Offset: 0x0001322D
	public override long Position
	{
		get
		{
			if (this.zlibBaseStream.streamMode == (GStream15.GEnum92)0)
			{
				return this.zlibBaseStream.zlibCodec.number9 + (long)this.number4;
			}
			if (this.zlibBaseStream.streamMode == (GStream15.GEnum92)1)
			{
				return this.zlibBaseStream.zlibCodec.number8 + (long)this.zlibBaseStream.gzipHeaderByteCount;
			}
			return 0L;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x060019A3 RID: 6563 RVA: 0x00016376 File Offset: 0x00014576
	public GStream11(Stream stream_0, GEnum91 genum91_0) : this(stream_0, genum91_0, (GEnum90)6, false)
	{
	}

	// Token: 0x060019A4 RID: 6564 RVA: 0x00016382 File Offset: 0x00014582
	public GStream11(Stream stream_0, GEnum91 genum91_0, GEnum90 genum90_0) : this(stream_0, genum91_0, genum90_0, false)
	{
	}

	// Token: 0x060019A5 RID: 6565 RVA: 0x0001638E File Offset: 0x0001458E
	public GStream11(Stream stream_0, GEnum91 genum91_0, bool bool_0) : this(stream_0, genum91_0, (GEnum90)6, bool_0)
	{
	}

	// Token: 0x060019A6 RID: 6566 RVA: 0x0001639A File Offset: 0x0001459A
	public GStream11(Stream stream_0, GEnum91 genum91_0, GEnum90 genum90_0, bool bool_0)
	{
		this.zlibBaseStream = new GStream15(stream_0, genum91_0, genum90_0, (GEnum87)1952, bool_0);
	}

	// Token: 0x060019A7 RID: 6567 RVA: 0x00087F84 File Offset: 0x00086184
	public static byte[] Method4593(byte[] byte_0)
	{
		MemoryStream memoryStream = new MemoryStream();
		byte[] result;
		try
		{
			Stream stream = new GStream11(memoryStream, (GEnum91)0, (GEnum90)9);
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

	// Token: 0x060019A8 RID: 6568 RVA: 0x00087FE4 File Offset: 0x000861E4
	public static byte[] Method4594(string string_0)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(string_0);
		MemoryStream memoryStream = new MemoryStream();
		byte[] result;
		try
		{
			Stream stream = new GStream11(memoryStream, (GEnum91)0, (GEnum90)9);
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

	// Token: 0x060019A9 RID: 6569 RVA: 0x00088050 File Offset: 0x00086250
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (!this.flag2)
			{
				if (disposing && this.zlibBaseStream != null)
				{
					this.zlibBaseStream.Close();
					this.number3 = this.zlibBaseStream.GetCrc32();
				}
				this.flag2 = true;
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	// Token: 0x060019AA RID: 6570 RVA: 0x000880B0 File Offset: 0x000862B0
	private int Method4595()
	{
		byte[] array = (this._0003_200B_2007_2002_2002_2004_2005_2007_2006_2004_2006_2005_2001_2008_2005_200B_2006_2005_2002_2001_200B_200B_2002() == null) ? null : GStream11.encoding.GetBytes(this._0003_200B_2007_2002_2002_2004_2005_2007_2006_2004_2006_2005_2001_2008_2005_200B_2006_2005_2002_2001_200B_200B_2002());
		byte[] array2 = (this._0005_2002_2005_2007_2002_2005_2008_2005_200B_2009_200A_200B_2008_2001_2006_2008_200B() == null) ? null : GStream11.encoding.GetBytes(this._0005_2002_2005_2007_2002_2005_2008_2005_200B_2009_200A_200B_2008_2001_2006_2008_200B());
		int num = (this._0003_200B_2007_2002_2002_2004_2005_2007_2006_2004_2006_2005_2001_2008_2005_200B_2006_2005_2002_2001_200B_200B_2002() != null) ? (array.Length + 1) : 0;
		int num2 = (this._0005_2002_2005_2007_2002_2005_2008_2005_200B_2009_200A_200B_2008_2001_2006_2008_200B() != null) ? (array2.Length + 1) : 0;
		byte[] array3 = new byte[10 + num + num2];
		array3[0] = 31;
		array3[1] = 139;
		byte[] array4 = array3;
		int num3 = 2;
		int num4 = 3;
		array4[num3] = 8;
		byte b = 0;
		if (this._0003_200B_2007_2002_2002_2004_2005_2007_2006_2004_2006_2005_2001_2008_2005_200B_2006_2005_2002_2001_200B_200B_2002() != null)
		{
			b ^= 16;
		}
		if (this._0005_2002_2005_2007_2002_2005_2008_2005_200B_2009_200A_200B_2008_2001_2006_2008_200B() != null)
		{
			b ^= 8;
		}
		array3[num4++] = b;
		if (this.nullable == null)
		{
			this.nullable = new DateTime?(DateTime.Now);
		}
		Array.Copy(BitConverter.GetBytes((int)(this.nullable.Value - GStream11.dateTime).TotalSeconds), 0, array3, num4, 4);
		num4 += 4;
		array3[num4++] = 0;
		array3[num4++] = byte.MaxValue;
		if (num2 != 0)
		{
			Array.Copy(array2, 0, array3, num4, num2 - 1);
			num4 += num2 - 1;
			array3[num4++] = 0;
		}
		if (num != 0)
		{
			Array.Copy(array, 0, array3, num4, num - 1);
			num4 += num - 1;
			array3[num4++] = 0;
		}
		this.zlibBaseStream.innerStream.Write(array3, 0, array3.Length);
		return array3.Length;
	}

	// Token: 0x060019AB RID: 6571 RVA: 0x000163B7 File Offset: 0x000145B7
	public override void Flush()
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("GZipStream");
		}
		this.zlibBaseStream.Flush();
	}

	// Token: 0x060019AC RID: 6572 RVA: 0x00088244 File Offset: 0x00086444
	public override int Read(byte[] array, int offset, int count)
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("GZipStream");
		}
		int result = this.zlibBaseStream.Read(array, offset, count);
		if (!this.flag3)
		{
			this.flag3 = true;
			this._000E_200B_2006_2009_2005_2006_200A_2008_2007_2007_2006_2005_2008_2001_2005_2006_2001_2008_2006_2004(this.zlibBaseStream.gzipFileName);
			this._0002_2001_200B_2003_2005_2001_200B_2007_2004_2009_2005_200A_200A_2004_2007_200B_2002_2009_2004_2005(this.zlibBaseStream.text);
		}
		return result;
	}

	// Token: 0x060019AD RID: 6573 RVA: 0x0001502D File Offset: 0x0001322D
	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060019AE RID: 6574 RVA: 0x0001502D File Offset: 0x0001322D
	public override void SetLength(long value)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060019AF RID: 6575 RVA: 0x000882A4 File Offset: 0x000864A4
	public static byte[] Method4596(byte[] byte_0)
	{
		byte[] array = new byte[1024];
		MemoryStream memoryStream = new MemoryStream();
		byte[] result;
		try
		{
			MemoryStream memoryStream2 = new MemoryStream(byte_0);
			try
			{
				Stream stream = new GStream11(memoryStream2, (GEnum91)1);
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

	// Token: 0x060019B0 RID: 6576 RVA: 0x0008833C File Offset: 0x0008653C
	public static string Method4597(byte[] byte_0)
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
				Stream stream = new GStream11(memoryStream2, (GEnum91)1);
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

	// Token: 0x060019B1 RID: 6577 RVA: 0x000883F4 File Offset: 0x000865F4
	public override void Write(byte[] array, int offset, int count)
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("GZipStream");
		}
		if (this.zlibBaseStream.streamMode == (GStream15.GEnum92)2)
		{
			if (!this.zlibBaseStream.IsCompressing())
			{
				throw new InvalidOperationException();
			}
			this.number4 = this.Method4595();
		}
		this.zlibBaseStream.Write(array, offset, count);
	}

	// Token: 0x060019B2 RID: 6578 RVA: 0x000163D7 File Offset: 0x000145D7
	public int _0008_2007_2008_2004_2006_2006_200B_2002_2007_200B_200A_2009_2000_2002_2008_200A_2007_2006_2000_2008_2005_2008()
	{
		return this.zlibBaseStream.bufferSize;
	}

	// Token: 0x060019B3 RID: 6579 RVA: 0x00088450 File Offset: 0x00086650
	public void _0003_2008_2006_2004_2008_200B_2003_2002_2005_2003_200B_2002_2005_200B_200A_200B_2001_2003_2004_2006_2005_2006_2003_2006_2003_2003_2001_2003_2004_2008(int int_0)
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("GZipStream");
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

	// Token: 0x060019B4 RID: 6580 RVA: 0x000163E4 File Offset: 0x000145E4
	public string _0003_200B_2007_2002_2002_2004_2005_2007_2006_2004_2006_2005_2001_2008_2005_200B_2006_2005_2002_2001_200B_200B_2002()
	{
		return this.text2;
	}

	// Token: 0x060019B5 RID: 6581 RVA: 0x000163EC File Offset: 0x000145EC
	public void _0002_2001_200B_2003_2005_2001_200B_2007_2004_2009_2005_200A_200A_2004_2007_200B_2002_2009_2004_2005(string string_0)
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("GZipStream");
		}
		this.text2 = string_0;
	}

	// Token: 0x060019B6 RID: 6582 RVA: 0x00016408 File Offset: 0x00014608
	public int _0006_2003_2006_2008_200A_2002_2002_2002_2003_2004_2003_2001_2000_2002_2007_200A_2000_2004_2004()
	{
		return this.number3;
	}

	// Token: 0x060019B7 RID: 6583 RVA: 0x00016410 File Offset: 0x00014610
	public string _0005_2002_2005_2007_2002_2005_2008_2005_200B_2009_200A_200B_2008_2001_2006_2008_200B()
	{
		return this.text3;
	}

	// Token: 0x060019B8 RID: 6584 RVA: 0x000884B4 File Offset: 0x000866B4
	public void _000E_200B_2006_2009_2005_2006_200A_2008_2007_2007_2006_2005_2008_2001_2005_2006_2001_2008_2006_2004(string string_0)
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("GZipStream");
		}
		this.text3 = string_0;
		if (this.text3 != null)
		{
			if (this.text3.IndexOf("/") != -1)
			{
				this.text3 = this.text3.Replace('/', '\\');
			}
			if (this.text3.EndsWith("\\"))
			{
				throw new Exception("Illegal filename");
			}
			if (this.text3.IndexOf("\\") != -1)
			{
				this.text3 = Path.GetFileName(this.text3);
			}
		}
	}

	// Token: 0x060019B9 RID: 6585 RVA: 0x00016418 File Offset: 0x00014618
	public GEnum88 _0003_2008_200B_2009_2003_2000_2001_2003_2007_2006_200A_200B_2004_2002_2000_200B_2005_2006_2009_2002_2008_2000_2000_2008_2001_2008_2008_2007()
	{
		return this.zlibBaseStream.flushMode;
	}

	// Token: 0x060019BA RID: 6586 RVA: 0x00016425 File Offset: 0x00014625
	public void _0006_2004_2005_200A_200B_200A_2004_2001_200B_2007_2001(GEnum88 genum88_0)
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("GZipStream");
		}
		this.zlibBaseStream.flushMode = genum88_0;
	}

	// Token: 0x060019BB RID: 6587 RVA: 0x00016446 File Offset: 0x00014646
	public long _0006_2005_2004_2002_2004_2002_200A_2006_2004_2005_200B_2001_2004_2006_200A()
	{
		return this.zlibBaseStream.zlibCodec.number8;
	}

	// Token: 0x060019BC RID: 6588 RVA: 0x00016458 File Offset: 0x00014658
	public long _000F_2008_2004_2004_200B_200A_2003_2005_2005_2004_2006_2000_2009_2008_2003_2001_2007()
	{
		return this.zlibBaseStream.zlibCodec.number9;
	}

	// Token: 0x04000C14 RID: 3092
	internal GStream15 zlibBaseStream;

	// Token: 0x04000C15 RID: 3093
	private string text2;

	// Token: 0x04000C16 RID: 3094
	private int number3;

	// Token: 0x04000C17 RID: 3095
	private bool flag2;

	// Token: 0x04000C18 RID: 3096
	private string text3;

	// Token: 0x04000C19 RID: 3097
	private bool flag3;

	// Token: 0x04000C1A RID: 3098
	private int number4;

	// Token: 0x04000C1B RID: 3099
	internal static DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	// Token: 0x04000C1C RID: 3100
	internal static Encoding encoding = Encoding.GetEncoding("iso-8859-1");

	// Token: 0x04000C1D RID: 3101
	public DateTime? nullable;
}
