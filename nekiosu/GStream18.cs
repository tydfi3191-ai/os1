using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

// Token: 0x02000A40 RID: 2624
[ComVisible(false)]
public sealed class GStream18 : Stream
{
	// Token: 0x17000306 RID: 774
	// (get) Token: 0x060048A5 RID: 18597 RVA: 0x000331F1 File Offset: 0x000313F1
	public override bool CanRead
	{
		get
		{
			return !this.method_0();
		}
	}

	// Token: 0x17000307 RID: 775
	// (get) Token: 0x060048A6 RID: 18598 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanSeek
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000308 RID: 776
	// (get) Token: 0x060048A7 RID: 18599 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanWrite
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000309 RID: 777
	// (get) Token: 0x060048A8 RID: 18600 RVA: 0x000331FC File Offset: 0x000313FC
	public override long Length
	{
		get
		{
			return (long)this.int_0;
		}
	}

	// Token: 0x1700030A RID: 778
	// (get) Token: 0x060048A9 RID: 18601 RVA: 0x00033205 File Offset: 0x00031405
	// (set) Token: 0x060048AA RID: 18602 RVA: 0x00033215 File Offset: 0x00031415
	public override long Position
	{
		get
		{
			return this.long_0 - (long)this.int_1;
		}
		set
		{
			this.stream_0.Seek(value, SeekOrigin.Begin);
		}
	}

	// Token: 0x060048AB RID: 18603 RVA: 0x00033225 File Offset: 0x00031425
	public GStream18(string string_0, int int_2, int int_3, byte[] byte_1, byte[] byte_2) : this(File.Open(string_0, FileMode.Open, FileAccess.Read, FileShare.Read), int_2, int_3, byte_1, byte_2)
	{
		this.bool_0 = true;
	}

	// Token: 0x060048AC RID: 18604 RVA: 0x001D8E74 File Offset: 0x001D7074
	public unsafe GStream18(Stream stream_1, int int_2, int int_3, byte[] byte_1, byte[] byte_2)
	{
		byte[] array = new byte[4];
		stream_1.Seek((long)int_2, SeekOrigin.Begin);
		stream_1.Read(array, 0, 4);
		this.stream_0 = stream_1;
		this.stream_0.Position = (long)(this.int_1 = int_2 + 4);
		uint[] array2 = new uint[4];
		fixed (byte[] array3 = byte_2)
		{
			byte* ptr;
			if (byte_2 != null && array3.Length != 0)
			{
				ptr = &array3[0];
			}
			else
			{
				ptr = null;
			}
			uint[] array4;
			uint* ptr2;
			if ((array4 = array2) != null && array4.Length != 0)
			{
				ptr2 = &array4[0];
			}
			else
			{
				ptr2 = null;
			}
			uint* ptr3 = (uint*)ptr;
			*ptr2 = *ptr3;
			ptr2[1] = ptr3[1];
			ptr2[2] = ptr3[2];
			ptr2[3] = ptr3[3];
			array4 = null;
		}
		this.gclass611_0.method_0(array2, (GEnum4)1);
		byte[] array5 = new byte[]
		{
			array[0],
			array[1],
			array[2],
			array[3]
		};
		this.gclass611_0.method_8(array5, 0, 4);
		this.int_0 = ((int)array5[0] | (int)array5[1] << 8 | (int)array5[2] << 16 | (int)array5[3] << 24);
		this.long_0 = (long)this.int_1;
	}

	// Token: 0x060048AD RID: 18605 RVA: 0x0007BED0 File Offset: 0x0007A0D0
	~GStream18()
	{
		this.Dispose(false);
	}

	// Token: 0x060048AE RID: 18606 RVA: 0x00033243 File Offset: 0x00031443
	public bool method_0()
	{
		return this.bool_1;
	}

	// Token: 0x060048AF RID: 18607 RVA: 0x0003324B File Offset: 0x0003144B
	protected void method_1(bool bool_2)
	{
		this.bool_1 = bool_2;
	}

	// Token: 0x060048B0 RID: 18608 RVA: 0x001D8FBC File Offset: 0x001D71BC
	public void method_2(GStream18.GDelegate111 gdelegate111_1)
	{
		GStream18.GDelegate111 gdelegate = this.gdelegate111_0;
		GStream18.GDelegate111 gdelegate2;
		do
		{
			gdelegate2 = gdelegate;
			GStream18.GDelegate111 value = (GStream18.GDelegate111)Delegate.Combine(gdelegate2, gdelegate111_1);
			gdelegate = Interlocked.CompareExchange<GStream18.GDelegate111>(ref this.gdelegate111_0, value, gdelegate2);
		}
		while (gdelegate != gdelegate2);
	}

	// Token: 0x060048B1 RID: 18609 RVA: 0x00033254 File Offset: 0x00031454
	public override void Close()
	{
		if (this.gdelegate111_0 != null)
		{
			this.gdelegate111_0(this);
		}
		base.Close();
	}

	// Token: 0x060048B2 RID: 18610 RVA: 0x00006E76 File Offset: 0x00005076
	public override void Flush()
	{
		throw new NotSupportedException();
	}

	// Token: 0x060048B3 RID: 18611 RVA: 0x001D8FF4 File Offset: 0x001D71F4
	public override long Seek(long offset, SeekOrigin origin)
	{
		switch (origin)
		{
		case SeekOrigin.Begin:
			if (offset >= 0L)
			{
				this.long_0 = Math.Min(offset, (long)this.int_0) + (long)this.int_1;
			}
			break;
		case SeekOrigin.Current:
			if (this.Position + offset >= 0L)
			{
				this.long_0 = Math.Min(this.long_0 + offset - (long)this.int_1, (long)this.int_0) + (long)this.int_1;
			}
			break;
		case SeekOrigin.End:
			if ((long)this.int_0 + offset >= 0L)
			{
				this.long_0 = (long)this.int_0 + offset + (long)this.int_1;
			}
			break;
		}
		this.stream_0.Seek(this.long_0, SeekOrigin.Begin);
		return this.Position;
	}

	// Token: 0x060048B4 RID: 18612 RVA: 0x00006E76 File Offset: 0x00005076
	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	// Token: 0x060048B5 RID: 18613 RVA: 0x00033270 File Offset: 0x00031470
	protected override void Dispose(bool disposing)
	{
		this.method_1(true);
		if (disposing && this.bool_0)
		{
			this.stream_0.Dispose();
		}
		base.Dispose(disposing);
	}

	// Token: 0x060048B6 RID: 18614 RVA: 0x001D90C8 File Offset: 0x001D72C8
	public override int Read(byte[] array, int offset, int count)
	{
		if (this.Position + (long)count > (long)this.int_0)
		{
			count = this.int_0 - (int)this.Position;
		}
		if (count == 0)
		{
			return 0;
		}
		long num = this.long_0 - (long)this.int_1;
		long num2 = num & -64L;
		int num3 = (int)num % 64;
		int num4 = count;
		int num5 = count - (64 - num3);
		int num6 = 0;
		int num7 = 0;
		if (num5 > 0)
		{
			num7 = ((int)num + count & -64);
			num6 = ((int)num + count) % 64;
			num5 = num7 - (64 - num3 + (int)num);
			if (num5 > 0)
			{
				this.stream_0.Position = this.long_0;
				this.stream_0.Read(array, offset, count);
				this.gclass611_0.method_8(array, 64 - num3 + offset, num5);
			}
		}
		int count2 = Math.Min(64, this.int_0 - (int)num2);
		this.stream_0.Position = num2 + (long)this.int_1;
		this.stream_0.Read(this.byte_0, 0, count2);
		this.gclass611_0.method_8(this.byte_0, 0, count2);
		Array.Copy(this.byte_0, num3, array, offset, Math.Min(64 - num3, count));
		if (num6 > 0)
		{
			int count3 = Math.Min(64, this.int_0 - num7);
			this.stream_0.Position = (long)(num7 + this.int_1);
			this.stream_0.Read(this.byte_0, 0, count3);
			this.gclass611_0.method_8(this.byte_0, 0, count3);
			Array.Copy(this.byte_0, 0, array, count - num6 + offset, num6);
		}
		this.stream_0.Position = this.long_0;
		this.Seek((long)num4, SeekOrigin.Current);
		return num4;
	}

	// Token: 0x060048B7 RID: 18615 RVA: 0x00006E76 File Offset: 0x00005076
	public override void Write(byte[] array, int offset, int count)
	{
		throw new NotSupportedException();
	}

	// Token: 0x040035A8 RID: 13736
	private readonly int int_0;

	// Token: 0x040035A9 RID: 13737
	private Stream stream_0;

	// Token: 0x040035AA RID: 13738
	private byte[] byte_0 = new byte[64];

	// Token: 0x040035AB RID: 13739
	private GClass611 gclass611_0 = new GClass611();

	// Token: 0x040035AC RID: 13740
	private int int_1;

	// Token: 0x040035AD RID: 13741
	private long long_0;

	// Token: 0x040035AE RID: 13742
	private bool bool_0;

	// Token: 0x040035AF RID: 13743
	private bool bool_1;

	// Token: 0x040035B0 RID: 13744
	private GStream18.GDelegate111 gdelegate111_0;

	// Token: 0x02000A41 RID: 2625
	// (Invoke) Token: 0x060048B9 RID: 18617
	public delegate void GDelegate111(GStream18 gstream18_0);
}
