using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000340 RID: 832
[ComVisible(false)]
public sealed class GStream12 : Stream
{
	// Token: 0x17000127 RID: 295
	// (get) Token: 0x060019C0 RID: 6592 RVA: 0x00016490 File Offset: 0x00014690
	public override bool CanRead
	{
		get
		{
			if (this.flag2)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			return this.zlibBaseStream.innerStream.CanRead;
		}
	}

	// Token: 0x17000128 RID: 296
	// (get) Token: 0x060019C1 RID: 6593 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanSeek
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000129 RID: 297
	// (get) Token: 0x060019C2 RID: 6594 RVA: 0x000164B5 File Offset: 0x000146B5
	public override bool CanWrite
	{
		get
		{
			if (this.flag2)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			return this.zlibBaseStream.innerStream.CanWrite;
		}
	}

	// Token: 0x1700012A RID: 298
	// (get) Token: 0x060019C3 RID: 6595 RVA: 0x0001502D File Offset: 0x0001322D
	public override long Length
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x1700012B RID: 299
	// (get) Token: 0x060019C4 RID: 6596 RVA: 0x0008854C File Offset: 0x0008674C
	// (set) Token: 0x060019C5 RID: 6597 RVA: 0x0001502D File Offset: 0x0001322D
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

	// Token: 0x060019C6 RID: 6598 RVA: 0x000164DA File Offset: 0x000146DA
	public GStream12(Stream stream_0, GEnum91 genum91_0) : this(stream_0, genum91_0, (GEnum90)6, false)
	{
	}

	// Token: 0x060019C7 RID: 6599 RVA: 0x000164E6 File Offset: 0x000146E6
	public GStream12(Stream stream_0, GEnum91 genum91_0, GEnum90 genum90_0) : this(stream_0, genum91_0, genum90_0, false)
	{
	}

	// Token: 0x060019C8 RID: 6600 RVA: 0x000164F2 File Offset: 0x000146F2
	public GStream12(Stream stream_0, GEnum91 genum91_0, bool bool_0) : this(stream_0, genum91_0, (GEnum90)6, bool_0)
	{
	}

	// Token: 0x060019C9 RID: 6601 RVA: 0x000164FE File Offset: 0x000146FE
	public GStream12(Stream stream_0, GEnum91 genum91_0, GEnum90 genum90_0, bool bool_0)
	{
		this.zlibBaseStream = new GStream15(stream_0, genum91_0, genum90_0, (GEnum87)1951, bool_0);
	}

	// Token: 0x060019CA RID: 6602 RVA: 0x000885A0 File Offset: 0x000867A0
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

	// Token: 0x060019CB RID: 6603 RVA: 0x0001651B File Offset: 0x0001471B
	public override void Flush()
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("DeflateStream");
		}
		this.zlibBaseStream.Flush();
	}

	// Token: 0x060019CC RID: 6604 RVA: 0x0001653B File Offset: 0x0001473B
	public override int Read(byte[] array, int offset, int count)
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("DeflateStream");
		}
		return this.zlibBaseStream.Read(array, offset, count);
	}

	// Token: 0x060019CD RID: 6605 RVA: 0x0001502D File Offset: 0x0001322D
	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060019CE RID: 6606 RVA: 0x0001502D File Offset: 0x0001322D
	public override void SetLength(long value)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060019CF RID: 6607 RVA: 0x0001655E File Offset: 0x0001475E
	public override void Write(byte[] array, int offset, int count)
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("DeflateStream");
		}
		this.zlibBaseStream.Write(array, offset, count);
	}

	// Token: 0x060019D0 RID: 6608 RVA: 0x00016581 File Offset: 0x00014781
	public int _000F_2004_2000_2003_2004_200A_2004_200B_2005_2008_2007_2008_2003_2009_2008_2002_2007()
	{
		return this.zlibBaseStream.bufferSize;
	}

	// Token: 0x060019D1 RID: 6609 RVA: 0x000885EC File Offset: 0x000867EC
	public void _0003_2006_2006_2000_2007_2008_2006_2007_2009_2001_2006_2002_2005_2000_2009_2002_2006_2008_2000_2000_2002_2006_2003_2008_2004_2002_2008(int int_0)
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("DeflateStream");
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

	// Token: 0x060019D2 RID: 6610 RVA: 0x0001658E File Offset: 0x0001478E
	public GEnum88 _0005_2007_2000_2005_2000_200B_2002_2007_2003_2000_2007_2002_2008_2009_200B_2002_200B_2006_2008()
	{
		return this.zlibBaseStream.flushMode;
	}

	// Token: 0x060019D3 RID: 6611 RVA: 0x0001659B File Offset: 0x0001479B
	public void _000F_2001_2004_200B_2007_2001_2006_2004_2006_2009_2002_2004_2007_2006_2004_2006_2004_2003(GEnum88 genum88_0)
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("DeflateStream");
		}
		this.zlibBaseStream.flushMode = genum88_0;
	}

	// Token: 0x060019D4 RID: 6612 RVA: 0x000165BC File Offset: 0x000147BC
	public GEnum86 _0002_200B_2009_200B_2005_2007_2002_2000_2008_2004_2003_2007_2005_2009_2009_2005()
	{
		return this.zlibBaseStream._recoveredType05489037;
	}

	// Token: 0x060019D5 RID: 6613 RVA: 0x000165C9 File Offset: 0x000147C9
	public void _000F_2002_200A_2009_2005_200B_2000_2007_2006_2005_200A_2005_2005_2006_2007_2000_2006_200B_2009_200A_2003_2006_2007_2004_200B_2004_2008_2005_2001_2006(GEnum86 genum86_0)
	{
		if (this.flag2)
		{
			throw new ObjectDisposedException("DeflateStream");
		}
		this.zlibBaseStream._recoveredType05489037 = genum86_0;
	}

	// Token: 0x060019D6 RID: 6614 RVA: 0x000165EA File Offset: 0x000147EA
	public long _0008_2008_2005_2000_2009_2009_2005_2008_2008_2006_2001_2001()
	{
		return this.zlibBaseStream.zlibCodec.number8;
	}

	// Token: 0x060019D7 RID: 6615 RVA: 0x000165FC File Offset: 0x000147FC
	public long _0005_2000_2008_2002_2002_2004_2007_2006_200A_2002_200B_2002_2005_200B_2001()
	{
		return this.zlibBaseStream.zlibCodec.number9;
	}

	// Token: 0x04000C1E RID: 3102
	internal GStream15 zlibBaseStream;

	// Token: 0x04000C1F RID: 3103
	private bool flag2;
}
