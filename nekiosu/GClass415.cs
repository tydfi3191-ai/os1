using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020002E6 RID: 742
[ComVisible(false)]
public sealed class GClass415
{
	// Token: 0x06001624 RID: 5668 RVA: 0x00006D4B File Offset: 0x00004F4B
	private GClass415()
	{
	}

	// Token: 0x06001625 RID: 5669 RVA: 0x00014039 File Offset: 0x00012239
	public static void Method2546(Stream stream_0, byte[] byte_0)
	{
		GClass415.Method2546(stream_0, byte_0, 0, byte_0.Length);
	}

	// Token: 0x06001626 RID: 5670 RVA: 0x000779C0 File Offset: 0x00075BC0
	public static void Method2546(Stream stream_0, byte[] byte_0, int int_0, int int_1)
	{
		if (stream_0 == null)
		{
			throw new ArgumentNullException("#=zls9YYyc=");
		}
		if (byte_0 == null)
		{
			throw new ArgumentNullException("#=zpMJwVYM=");
		}
		if (int_0 >= 0 && int_0 <= byte_0.Length)
		{
			if (int_1 >= 0)
			{
				if (int_0 + int_1 <= byte_0.Length)
				{
					while (int_1 > 0)
					{
						int num = stream_0.Read(byte_0, int_0, int_1);
						if (num <= 0)
						{
							throw new EndOfStreamException();
						}
						int_0 += num;
						int_1 -= num;
					}
					return;
				}
			}
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=");
		}
		throw new ArgumentOutOfRangeException("#=zJ_sgkP4=");
	}

	// Token: 0x06001627 RID: 5671 RVA: 0x00077A3C File Offset: 0x00075C3C
	public static void Method2548(Stream stream_0, Stream stream_1, byte[] byte_0)
	{
		if (stream_0 == null)
		{
			throw new ArgumentNullException("#=zUCAUQIw=");
		}
		if (stream_1 == null)
		{
			throw new ArgumentNullException("#=zvfPGZ8E=");
		}
		if (byte_0 == null)
		{
			throw new ArgumentNullException("#=zpMJwVYM=");
		}
		if (byte_0.Length < 128)
		{
			throw new ArgumentException("Buffer is too small", "#=zpMJwVYM=");
		}
		bool flag = true;
		while (flag)
		{
			int num = stream_0.Read(byte_0, 0, byte_0.Length);
			if (num > 0)
			{
				stream_1.Write(byte_0, 0, num);
			}
			else
			{
				stream_1.Flush();
				flag = false;
			}
		}
	}

	// Token: 0x06001628 RID: 5672 RVA: 0x00014046 File Offset: 0x00012246
	public static void Method2548(Stream stream_0, Stream stream_1, byte[] byte_0, GDelegate60 gdelegate60_0, TimeSpan timeSpan_0, object object_0, string string_0)
	{
		GClass415.Method2548(stream_0, stream_1, byte_0, gdelegate60_0, timeSpan_0, object_0, string_0, -1L);
	}

	// Token: 0x06001629 RID: 5673 RVA: 0x00077AB8 File Offset: 0x00075CB8
	public static void Method2548(Stream stream_0, Stream stream_1, byte[] byte_0, GDelegate60 gdelegate60_0, TimeSpan timeSpan_0, object object_0, string string_0, long long_0)
	{
		if (stream_0 == null)
		{
			throw new ArgumentNullException("source");
		}
		if (stream_1 == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (byte_0 == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (byte_0.Length < 128)
		{
			throw new ArgumentException("Buffer is too small", "buffer");
		}
		if (gdelegate60_0 == null)
		{
			throw new ArgumentNullException("progressHandler");
		}
		bool flag = true;
		DateTime now = DateTime.Now;
		long num = 0L;
		long long_ = 0L;
		if (long_0 >= 0L)
		{
			long_ = long_0;
		}
		else if (stream_0.CanSeek)
		{
			long_ = stream_0.Length - stream_0.Position;
		}
		GEventArgs7 geventArgs = new GEventArgs7(string_0, num, long_);
		gdelegate60_0(object_0, geventArgs);
		bool flag2 = true;
		while (flag)
		{
			int num2 = stream_0.Read(byte_0, 0, byte_0.Length);
			if (num2 > 0)
			{
				num += (long)num2;
				flag2 = false;
				stream_1.Write(byte_0, 0, num2);
			}
			else
			{
				stream_1.Flush();
				flag = false;
			}
			if (DateTime.Now - now > timeSpan_0)
			{
				flag2 = true;
				now = DateTime.Now;
				geventArgs = new GEventArgs7(string_0, num, long_);
				gdelegate60_0(object_0, geventArgs);
				flag = geventArgs.GetFlag9645_12330();
			}
		}
		if (!flag2)
		{
			geventArgs = new GEventArgs7(string_0, num, long_);
			gdelegate60_0(object_0, geventArgs);
		}
	}
}
