using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000335 RID: 821
[ClassInterface(ClassInterfaceType.AutoDispatch)]
[Guid("ebc25cf6-9120-4283-b972-0e5520d0000C")]
[ComVisible(true)]
public sealed class GClass451
{
	// Token: 0x06001955 RID: 6485 RVA: 0x00085630 File Offset: 0x00083830
	static GClass451()
	{
		uint num = 3988292384U;
		GClass451.numberArray = new uint[256];
		for (uint num2 = 0U; num2 < 256U; num2 += 1U)
		{
			uint num3 = num2;
			for (uint num4 = 8U; num4 != 0U; num4 -= 1U)
			{
				num3 = (((num3 & 1U) != 1U) ? (num3 >> 1) : (num3 >> 1 ^ num));
			}
			GClass451.numberArray[(int)num2] = num3;
		}
	}

	// Token: 0x06001956 RID: 6486 RVA: 0x00016108 File Offset: 0x00014308
	internal int Method1885(uint uint_0, byte byte_0)
	{
		return (int)(GClass451.numberArray[(int)((IntPtr)((long)((ulong)((uint_0 ^ (uint)byte_0) & 255U))))] ^ uint_0 >> 8);
	}

	// Token: 0x06001957 RID: 6487 RVA: 0x00016128 File Offset: 0x00014328
	public int Method1886(int int_0, byte byte_0)
	{
		return this.Method1885((uint)int_0, byte_0);
	}

	// Token: 0x06001958 RID: 6488 RVA: 0x00016132 File Offset: 0x00014332
	public int Method1887(Stream stream_0)
	{
		return this.Method1888(stream_0, null);
	}

	// Token: 0x06001959 RID: 6489 RVA: 0x00085688 File Offset: 0x00083888
	public int Method1888(Stream stream_0, Stream stream_1)
	{
		if (stream_0 == null)
		{
			throw new GException15("The input stream must not be null.");
		}
		byte[] array = new byte[8192];
		int count = 8192;
		this.number4 = 0L;
		int i = stream_0.Read(array, 0, 8192);
		if (stream_1 != null)
		{
			stream_1.Write(array, 0, i);
		}
		this.number4 += (long)i;
		while (i > 0)
		{
			this.Method1889(array, 0, i);
			i = stream_0.Read(array, 0, count);
			if (stream_1 != null)
			{
				stream_1.Write(array, 0, i);
			}
			this.number4 += (long)i;
		}
		return (int)(~(int)this.number3);
	}

	// Token: 0x0600195A RID: 6490 RVA: 0x00085728 File Offset: 0x00083928
	public void Method1889(byte[] byte_0, int int_0, int int_1)
	{
		if (byte_0 == null)
		{
			throw new GException15("The data buffer must not be null.");
		}
		for (int i = 0; i < int_1; i++)
		{
			int num = int_0 + i;
			this.number3 = (this.number3 >> 8 ^ GClass451.numberArray[(int)((IntPtr)((long)((ulong)((uint)byte_0[num] ^ (this.number3 & 255U)))))]);
		}
		this.number4 += (long)int_1;
	}

	// Token: 0x0600195B RID: 6491 RVA: 0x0001613C File Offset: 0x0001433C
	public int Method1890()
	{
		return (int)(~(int)this.number3);
	}

	// Token: 0x0600195C RID: 6492 RVA: 0x00016145 File Offset: 0x00014345
	public long GetNumber1278_1891()
	{
		return this.number4;
	}

	// Token: 0x04000BC2 RID: 3010
	private uint number3 = uint.MaxValue;

	// Token: 0x04000BC3 RID: 3011
	private long number4;

	// Token: 0x04000BC4 RID: 3012
	private static uint[] numberArray;
}
