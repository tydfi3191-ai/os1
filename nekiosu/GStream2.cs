using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020002F3 RID: 755
[ComVisible(false)]
public class GStream2 : Stream
{
	// Token: 0x170000F5 RID: 245
	// (get) Token: 0x06001695 RID: 5781 RVA: 0x000144D6 File Offset: 0x000126D6
	public override bool CanRead
	{
		get
		{
			return this.stream2.CanRead;
		}
	}

	// Token: 0x170000F6 RID: 246
	// (get) Token: 0x06001696 RID: 5782 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanSeek
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x06001697 RID: 5783 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanWrite
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x06001698 RID: 5784 RVA: 0x000144E3 File Offset: 0x000126E3
	public override long Length
	{
		get
		{
			return (long)this.inflaterInputBuffer.GetRawLength();
		}
	}

	// Token: 0x170000F9 RID: 249
	// (get) Token: 0x06001699 RID: 5785 RVA: 0x000144F1 File Offset: 0x000126F1
	// (set) Token: 0x0600169A RID: 5786 RVA: 0x000144FE File Offset: 0x000126FE
	public override long Position
	{
		get
		{
			return this.stream2.Position;
		}
		set
		{
			throw new NotSupportedException("InflaterInputStream Position not supported");
		}
	}

	// Token: 0x0600169B RID: 5787 RVA: 0x0001450A File Offset: 0x0001270A
	public GStream2(Stream stream_0) : this(stream_0, new GClass403(), 4096)
	{
	}

	// Token: 0x0600169C RID: 5788 RVA: 0x0001451D File Offset: 0x0001271D
	public GStream2(Stream stream_0, GClass403 gclass403_0) : this(stream_0, gclass403_0, 4096)
	{
	}

	// Token: 0x0600169D RID: 5789 RVA: 0x000791F0 File Offset: 0x000773F0
	public GStream2(Stream stream_0, GClass403 gclass403_0, int int_0)
	{
		if (stream_0 == null)
		{
			throw new ArgumentNullException("baseInputStream");
		}
		if (gclass403_0 == null)
		{
			throw new ArgumentNullException("inflater");
		}
		if (int_0 <= 0)
		{
			throw new ArgumentOutOfRangeException("bufferSize");
		}
		this.stream2 = stream_0;
		this.inflater2 = gclass403_0;
		this.inflaterInputBuffer = new GClass404(stream_0, int_0);
	}

	// Token: 0x0600169E RID: 5790 RVA: 0x0001452C File Offset: 0x0001272C
	public bool _000F_200B_2001_200A_200A_2002_2006_2008_2000_2001_2000_2006_200B_2006_2004_2001_2007_2007_2007_2009()
	{
		return this.flag3;
	}

	// Token: 0x0600169F RID: 5791 RVA: 0x00014534 File Offset: 0x00012734
	public void _0003_2007_2001_2009_2004_200A_2009_2000_200B_2002_200A_2000_2008_2005_200A_2004_2007_2002_2007_2009(bool bool_0)
	{
		this.flag3 = bool_0;
	}

	// Token: 0x060016A0 RID: 5792 RVA: 0x00079250 File Offset: 0x00077450
	public long _0002_2000_2004_2003_2000_2007_2007_2007_2007_2000_2005_2007(long long_0)
	{
		if (long_0 <= 0L)
		{
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=");
		}
		if (this.stream2.CanSeek)
		{
			this.stream2.Seek(long_0, SeekOrigin.Current);
			return long_0;
		}
		int num = 2048;
		if (long_0 < 2048L)
		{
			num = (int)long_0;
		}
		byte[] buffer = new byte[num];
		int num2 = 1;
		long num3 = long_0;
		while (num3 > 0L && num2 > 0)
		{
			if (num3 < (long)num)
			{
				num = (int)num3;
			}
			num2 = this.stream2.Read(buffer, 0, num);
			num3 -= (long)num2;
		}
		return long_0 - num3;
	}

	// Token: 0x060016A1 RID: 5793 RVA: 0x0001453D File Offset: 0x0001273D
	protected void Method5398()
	{
		this.inflaterInputBuffer.SetCryptoTransform(null);
	}

	// Token: 0x060016A2 RID: 5794 RVA: 0x0001454B File Offset: 0x0001274B
	public virtual int _0008_2008_2005_2001_2001_2006_2008_2003_2005_2001_2001_200A_2004_2002_2009_2003_2008()
	{
		if (!this.inflater2.IsFinished())
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x060016A3 RID: 5795 RVA: 0x000792E4 File Offset: 0x000774E4
	protected void Method5399()
	{
		if (this.inflaterInputBuffer.GetAvailable() <= 0)
		{
			this.inflaterInputBuffer.Fill();
			if (this.inflaterInputBuffer.GetAvailable() <= 0)
			{
				throw new GException12("Unexpected EOF");
			}
		}
		this.inflaterInputBuffer.SetInflaterInput(this.inflater2);
	}

	// Token: 0x060016A4 RID: 5796 RVA: 0x0001455D File Offset: 0x0001275D
	public override void Flush()
	{
		this.stream2.Flush();
	}

	// Token: 0x060016A5 RID: 5797 RVA: 0x0001456A File Offset: 0x0001276A
	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException("Seek not supported");
	}

	// Token: 0x060016A6 RID: 5798 RVA: 0x00014576 File Offset: 0x00012776
	public override void SetLength(long value)
	{
		throw new NotSupportedException("InflaterInputStream SetLength not supported");
	}

	// Token: 0x060016A7 RID: 5799 RVA: 0x00014582 File Offset: 0x00012782
	public override void Write(byte[] array, int offset, int count)
	{
		throw new NotSupportedException("InflaterInputStream Write not supported");
	}

	// Token: 0x060016A8 RID: 5800 RVA: 0x0001458E File Offset: 0x0001278E
	public override void WriteByte(byte value)
	{
		throw new NotSupportedException("InflaterInputStream WriteByte not supported");
	}

	// Token: 0x060016A9 RID: 5801 RVA: 0x0001459A File Offset: 0x0001279A
	public override IAsyncResult BeginWrite(byte[] array, int offset, int numBytes, AsyncCallback userCallback, object stateObject)
	{
		throw new NotSupportedException("InflaterInputStream BeginWrite not supported");
	}

	// Token: 0x060016AA RID: 5802 RVA: 0x000145A6 File Offset: 0x000127A6
	public override void Close()
	{
		if (!this.flag2)
		{
			this.flag2 = true;
			if (this.flag3)
			{
				this.stream2.Close();
			}
		}
	}

	// Token: 0x060016AB RID: 5803 RVA: 0x00079334 File Offset: 0x00077534
	public override int Read(byte[] array, int offset, int count)
	{
		if (this.inflater2.IsNeedingDictionary())
		{
			throw new GException12("Need a dictionary");
		}
		int num = count;
		for (;;)
		{
			int num2 = this.inflater2.Method10664(array, offset, num);
			offset += num2;
			num -= num2;
			if (num == 0 || this.inflater2.IsFinished())
			{
				goto IL_69;
			}
			if (this.inflater2.IsNeedingInput())
			{
				this.Method5399();
			}
			else if (num2 == 0)
			{
				break;
			}
		}
		throw new GException13("Dont know what to do");
		IL_69:
		return count - num;
	}

	// Token: 0x04000A9B RID: 2715
	protected GClass403 inflater2;

	// Token: 0x04000A9C RID: 2716
	protected GClass404 inflaterInputBuffer;

	// Token: 0x04000A9D RID: 2717
	private Stream stream2;

	// Token: 0x04000A9E RID: 2718
	protected long number6;

	// Token: 0x04000A9F RID: 2719
	private bool flag2;

	// Token: 0x04000AA0 RID: 2720
	private bool flag3 = true;
}
