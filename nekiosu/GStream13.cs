using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000349 RID: 841
[ComVisible(false)]
public sealed class GStream13 : Stream, IDisposable
{
	// Token: 0x1700012C RID: 300
	// (get) Token: 0x060019FE RID: 6654 RVA: 0x000168AE File Offset: 0x00014AAE
	public override bool CanRead
	{
		get
		{
			return this.stream2.CanRead;
		}
	}

	// Token: 0x1700012D RID: 301
	// (get) Token: 0x060019FF RID: 6655 RVA: 0x000168BB File Offset: 0x00014ABB
	public override bool CanSeek
	{
		get
		{
			return this.stream2.CanSeek;
		}
	}

	// Token: 0x1700012E RID: 302
	// (get) Token: 0x06001A00 RID: 6656 RVA: 0x000168C8 File Offset: 0x00014AC8
	public override bool CanWrite
	{
		get
		{
			return this.stream2.CanWrite;
		}
	}

	// Token: 0x1700012F RID: 303
	// (get) Token: 0x06001A01 RID: 6657 RVA: 0x000168D5 File Offset: 0x00014AD5
	public override long Length
	{
		get
		{
			if (this.number3 == GStream13.number4)
			{
				return this.stream2.Length;
			}
			return this.number3;
		}
	}

	// Token: 0x17000130 RID: 304
	// (get) Token: 0x06001A02 RID: 6658 RVA: 0x000168F6 File Offset: 0x00014AF6
	// (set) Token: 0x06001A03 RID: 6659 RVA: 0x0001502D File Offset: 0x0001322D
	public override long Position
	{
		get
		{
			return this._recoveredType03359307.GetNumber1278_1891();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	// Token: 0x06001A04 RID: 6660 RVA: 0x00016903 File Offset: 0x00014B03
	public GStream13(Stream stream_0) : this(true, GStream13.number4, stream_0)
	{
	}

	// Token: 0x06001A05 RID: 6661 RVA: 0x00016912 File Offset: 0x00014B12
	public GStream13(Stream stream_0, bool bool_0) : this(bool_0, GStream13.number4, stream_0)
	{
	}

	// Token: 0x06001A06 RID: 6662 RVA: 0x00016921 File Offset: 0x00014B21
	public GStream13(Stream stream_0, long long_0) : this(true, long_0, stream_0)
	{
		if (long_0 < 0L)
		{
			throw new ArgumentException("length");
		}
	}

	// Token: 0x06001A07 RID: 6663 RVA: 0x00016943 File Offset: 0x00014B43
	private GStream13(bool bool_0, long long_0, Stream stream_0)
	{
		this.number3 = -99L;
		this.stream2 = stream_0;
		this._recoveredType03359307 = new GClass451();
		this.number3 = long_0;
		this.flag2 = bool_0;
	}

	// Token: 0x06001A08 RID: 6664 RVA: 0x0001697A File Offset: 0x00014B7A
	public GStream13(Stream stream_0, long long_0, bool bool_0) : this(bool_0, long_0, stream_0)
	{
		if (long_0 < 0L)
		{
			throw new ArgumentException("length");
		}
	}

	// Token: 0x06001A09 RID: 6665 RVA: 0x0001699C File Offset: 0x00014B9C
	public override void Close()
	{
		base.Close();
		if (!this.flag2)
		{
			this.stream2.Close();
		}
	}

	// Token: 0x06001A0A RID: 6666 RVA: 0x000169B7 File Offset: 0x00014BB7
	public override void Flush()
	{
		this.stream2.Flush();
	}

	// Token: 0x06001A0B RID: 6667 RVA: 0x00089EA8 File Offset: 0x000880A8
	public override int Read(byte[] array, int offset, int count)
	{
		int count2 = count;
		if (this.number3 != GStream13.number4)
		{
			if (this._recoveredType03359307.GetNumber1278_1891() >= this.number3)
			{
				return 0;
			}
			long num = this.number3 - this._recoveredType03359307.GetNumber1278_1891();
			if (num < (long)count)
			{
				count2 = (int)num;
			}
		}
		int num2 = this.stream2.Read(array, offset, count2);
		if (num2 > 0)
		{
			this._recoveredType03359307.Method1889(array, offset, num2);
		}
		return num2;
	}

	// Token: 0x06001A0C RID: 6668 RVA: 0x0001502D File Offset: 0x0001322D
	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06001A0D RID: 6669 RVA: 0x0001502D File Offset: 0x0001322D
	public override void SetLength(long value)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06001A0E RID: 6670 RVA: 0x000169C4 File Offset: 0x00014BC4
	private void Method11822()
	{
		this.Close();
	}

	// Token: 0x06001A0F RID: 6671 RVA: 0x000169CC File Offset: 0x00014BCC
	void IDisposable.Dispose()
	{
		this.Method11822();
	}

	// Token: 0x06001A10 RID: 6672 RVA: 0x000169D4 File Offset: 0x00014BD4
	public override void Write(byte[] array, int offset, int count)
	{
		if (count > 0)
		{
			this._recoveredType03359307.Method1889(array, offset, count);
		}
		this.stream2.Write(array, offset, count);
	}

	// Token: 0x06001A11 RID: 6673 RVA: 0x000169F6 File Offset: 0x00014BF6
	public int _000E_2009_2004_2000_2001_200A_2007_2005_2007_2005_200A_2001_200A_2007_2002_2001_2006_2002_2002_200A_2000_2002_2003_2004_2003_2002()
	{
		return this._recoveredType03359307.Method1890();
	}

	// Token: 0x06001A12 RID: 6674 RVA: 0x00016A03 File Offset: 0x00014C03
	public bool _0003_2002_200A_2006_2003_2002_200B_2004_200B_2000_200B_2006_200A_200A_2004_200A_2009_2005_200A()
	{
		return this.flag2;
	}

	// Token: 0x06001A13 RID: 6675 RVA: 0x00016A0B File Offset: 0x00014C0B
	public void _0003_2008_2000_2004_2000_2004_2001_2002_2001_2000_2008_2003_2007_2006_2004_2007_200A_2007_2004_200A_2007_2006(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x06001A14 RID: 6676 RVA: 0x000168F6 File Offset: 0x00014AF6
	public long _000E_2005_200A_2007_2008_2002_2002_2009_2005_2006_2004_2000_2004_2004_2007_2004_2002_2008_2002_2004_2009_2000_2008_2003_2009()
	{
		return this._recoveredType03359307.GetNumber1278_1891();
	}

	// Token: 0x04000C5B RID: 3163
	private GClass451 _recoveredType03359307;

	// Token: 0x04000C5C RID: 3164
	private Stream stream2;

	// Token: 0x04000C5D RID: 3165
	private bool flag2;

	// Token: 0x04000C5E RID: 3166
	private long number3;

	// Token: 0x04000C5F RID: 3167
	private static readonly long number4 = -99L;
}
