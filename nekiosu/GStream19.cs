using System;
using System.IO;
using System.Linq;
using System.Threading;

// Token: 0x02000BB9 RID: 3001
public sealed class GStream19 : Stream
{
	// Token: 0x1700031D RID: 797
	// (get) Token: 0x0600529F RID: 21151 RVA: 0x00009E06 File Offset: 0x00008006
	public override bool CanRead
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700031E RID: 798
	// (get) Token: 0x060052A0 RID: 21152 RVA: 0x00009E06 File Offset: 0x00008006
	public override bool CanSeek
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700031F RID: 799
	// (get) Token: 0x060052A1 RID: 21153 RVA: 0x000090C4 File Offset: 0x000072C4
	public override bool CanWrite
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000320 RID: 800
	// (get) Token: 0x060052A2 RID: 21154 RVA: 0x00039371 File Offset: 0x00037571
	public override long Length
	{
		get
		{
			return (long)this.byte_0.Length;
		}
	}

	// Token: 0x17000321 RID: 801
	// (get) Token: 0x060052A3 RID: 21155 RVA: 0x0003937C File Offset: 0x0003757C
	// (set) Token: 0x060052A4 RID: 21156 RVA: 0x00039387 File Offset: 0x00037587
	public override long Position
	{
		get
		{
			return (long)this.int_0;
		}
		set
		{
			this.int_0 = GClass1614.smethod_17((int)value, 0, this.byte_0.Length);
		}
	}

	// Token: 0x060052A5 RID: 21157 RVA: 0x0020D484 File Offset: 0x0020B684
	public GStream19(Stream stream_1, int int_3, GStream19 gstream19_0 = null)
	{
		this.int_2 = (GClass1486.gclass1491_148 ? -1 : int_3);
		this.stream_0 = stream_1;
		if (this.stream_0.CanSeek)
		{
			this.stream_0.Seek(0L, SeekOrigin.Begin);
		}
		long? num = (gstream19_0 != null) ? new long?(gstream19_0.Length) : null;
		long length = stream_1.Length;
		if (!(num.GetValueOrDefault() == length & num != null))
		{
			this.byte_0 = new byte[this.stream_0.Length];
			this.bool_0 = new bool[this.byte_0.Length / 32768 + 1];
		}
		else
		{
			this.byte_0 = gstream19_0.byte_0;
			this.bool_0 = gstream19_0.bool_0;
			this.bool_2 = gstream19_0.bool_2;
		}
		GClass1187.smethod_3(new GDelegate130(this.method_0));
	}

	// Token: 0x060052A6 RID: 21158 RVA: 0x0007BED0 File Offset: 0x0007A0D0
	~GStream19()
	{
		this.Dispose(false);
	}

	// Token: 0x060052A7 RID: 21159 RVA: 0x0020D57C File Offset: 0x0020B77C
	private void method_0()
	{
		if (this.bool_2)
		{
			return;
		}
		int num = -1;
		try
		{
			while (!this.bool_2 && !this.bool_1)
			{
				int num2 = this.method_1();
				if (num2 < 0)
				{
					Thread.Sleep(1);
				}
				else
				{
					int num3 = num2 * 32768;
					if (num + 1 != num2)
					{
						this.stream_0.Seek((long)num3, SeekOrigin.Begin);
					}
					int num4 = Math.Min(this.byte_0.Length - num3, 32768);
					int num5;
					for (int i = 0; i < num4; i += num5)
					{
						num5 = this.stream_0.Read(this.byte_0, num3 + i, num4 - i);
						if (num5 <= 0)
						{
							break;
						}
					}
					this.bool_0[num2] = true;
					num = num2;
					this.bool_2 |= this.bool_0.All(new Func<bool, bool>(GStream19.GClass1536.Instance.method_0));
				}
			}
		}
		catch
		{
			this.bool_3 = true;
			if (!this.bool_1)
			{
				throw;
			}
			return;
		}
		this.bool_2 = true;
		if (!this.bool_1)
		{
			Stream stream = this.stream_0;
			if (stream == null)
			{
				return;
			}
			stream.Close();
		}
	}

	// Token: 0x060052A8 RID: 21160 RVA: 0x0020D6B4 File Offset: 0x0020B8B4
	private int method_1()
	{
		if (this.bool_1)
		{
			return -1;
		}
		int num = this.stream_0.CanSeek ? (this.int_0 / 32768) : 0;
		int num2 = this.bool_0.Length;
		if (this.int_2 > -1)
		{
			num2 = Math.Min(num2, (this.int_0 + this.int_1) / 32768 + this.int_2 + 1);
		}
		for (int i = num; i < num2; i++)
		{
			if (!this.bool_0[i])
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060052A9 RID: 21161 RVA: 0x000393A1 File Offset: 0x000375A1
	protected override void Dispose(bool disposing)
	{
		if (!this.bool_1)
		{
			this.Close();
		}
		base.Dispose(disposing);
	}

	// Token: 0x060052AA RID: 21162 RVA: 0x000393BA File Offset: 0x000375BA
	public override void Close()
	{
		this.bool_1 = true;
		Stream stream = this.stream_0;
		if (stream != null)
		{
			stream.Close();
		}
		base.Close();
	}

	// Token: 0x060052AB RID: 21163 RVA: 0x0001502D File Offset: 0x0001322D
	public override void Flush()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060052AC RID: 21164 RVA: 0x0020D73C File Offset: 0x0020B93C
	public override int Read(byte[] array, int offset, int count)
	{
		this.int_1 = Math.Min(count, this.byte_0.Length - this.int_0);
		int num = this.int_0 / 32768;
		int num2 = (this.int_0 + this.int_1) / 32768;
		for (int i = num; i <= num2; i++)
		{
			while (!this.bool_0[i])
			{
				if (this.bool_1 || this.bool_3)
				{
					this.int_1 = 0;
					return 0;
				}
				Thread.Sleep(1);
			}
		}
		Array.Copy(this.byte_0, this.int_0, array, offset, this.int_1);
		int num3 = this.int_1;
		this.int_1 = 0;
		this.int_0 += num3;
		return num3;
	}

	// Token: 0x060052AD RID: 21165 RVA: 0x0020D80C File Offset: 0x0020BA0C
	public override long Seek(long offset, SeekOrigin origin)
	{
		switch (origin)
		{
		case SeekOrigin.Begin:
			this.Position = offset;
			break;
		case SeekOrigin.Current:
			this.Position += offset;
			break;
		case SeekOrigin.End:
			this.Position = (long)this.byte_0.Length + offset;
			break;
		}
		return (long)this.int_0;
	}

	// Token: 0x060052AE RID: 21166 RVA: 0x0001502D File Offset: 0x0001322D
	public override void SetLength(long value)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060052AF RID: 21167 RVA: 0x0001502D File Offset: 0x0001322D
	public override void Write(byte[] array, int offset, int count)
	{
		throw new NotImplementedException();
	}

	// Token: 0x04003EE3 RID: 16099
	private readonly byte[] byte_0;

	// Token: 0x04003EE4 RID: 16100
	private readonly bool[] bool_0;

	// Token: 0x04003EE5 RID: 16101
	private volatile bool bool_1;

	// Token: 0x04003EE6 RID: 16102
	private volatile bool bool_2;

	// Token: 0x04003EE7 RID: 16103
	private volatile bool bool_3;

	// Token: 0x04003EE8 RID: 16104
	private volatile int int_0;

	// Token: 0x04003EE9 RID: 16105
	private volatile int int_1;

	// Token: 0x04003EEA RID: 16106
	private readonly int int_2;

	// Token: 0x04003EEB RID: 16107
	private readonly Stream stream_0;

	// Token: 0x02000BBA RID: 3002
	[Serializable]
	public sealed class GClass1536
	{
		// Token: 0x060052B0 RID: 21168 RVA: 0x0000BCE6 File Offset: 0x00009EE6
		internal bool method_0(bool bool_0)
		{
			return bool_0;
		}

		// Token: 0x04003EEC RID: 16108
		public static readonly GStream19.GClass1536 Instance = new GStream19.GClass1536();

		// Token: 0x04003EED RID: 16109
		public static Func<bool, bool> func;
	}
}
