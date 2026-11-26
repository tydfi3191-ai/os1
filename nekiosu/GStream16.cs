using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000430 RID: 1072
[ComVisible(false)]
public sealed class GStream16 : Stream
{
	// Token: 0x17000230 RID: 560
	// (get) Token: 0x0600215C RID: 8540 RVA: 0x0001AD6F File Offset: 0x00018F6F
	public override bool CanRead
	{
		get
		{
			return this.method_0().CanRead;
		}
	}

	// Token: 0x17000231 RID: 561
	// (get) Token: 0x0600215D RID: 8541 RVA: 0x0001AD7C File Offset: 0x00018F7C
	public override bool CanSeek
	{
		get
		{
			return this.method_0().CanSeek;
		}
	}

	// Token: 0x17000232 RID: 562
	// (get) Token: 0x0600215E RID: 8542 RVA: 0x0001AD89 File Offset: 0x00018F89
	public override bool CanWrite
	{
		get
		{
			return this.method_0().CanWrite;
		}
	}

	// Token: 0x17000233 RID: 563
	// (get) Token: 0x0600215F RID: 8543 RVA: 0x0001AD96 File Offset: 0x00018F96
	public override long Length
	{
		get
		{
			return this.method_0().Length;
		}
	}

	// Token: 0x17000234 RID: 564
	// (get) Token: 0x06002160 RID: 8544 RVA: 0x0001ADA3 File Offset: 0x00018FA3
	// (set) Token: 0x06002161 RID: 8545 RVA: 0x0001ADB0 File Offset: 0x00018FB0
	public override long Position
	{
		get
		{
			return this.method_0().Position;
		}
		set
		{
			this.method_0().Position = value;
		}
	}

	// Token: 0x06002162 RID: 8546 RVA: 0x0001ADBE File Offset: 0x00018FBE
	public GStream16(Stream stream_1, GEnum4 genum4_0, uint[] uint_0)
	{
		this.method_1(stream_1);
		this.gclass611_0.method_0(uint_0, genum4_0);
	}

	// Token: 0x06002163 RID: 8547 RVA: 0x000B3FC4 File Offset: 0x000B21C4
	public unsafe GStream16(Stream stream_1, GEnum4 genum4_0, byte[] byte_0)
	{
		uint[] array = new uint[4];
		fixed (byte[] array2 = byte_0)
		{
			byte* ptr;
			if (byte_0 != null && array2.Length != 0)
			{
				ptr = &array2[0];
			}
			else
			{
				ptr = null;
			}
			uint[] array3;
			uint* ptr2;
			if ((array3 = array) != null && array3.Length != 0)
			{
				ptr2 = &array3[0];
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
			array3 = null;
		}
		this.method_1(stream_1);
		this.gclass611_0.method_0(array, genum4_0);
	}

	// Token: 0x06002164 RID: 8548 RVA: 0x0001ADE5 File Offset: 0x00018FE5
	private static void smethod_0(bool bool_2)
	{
		GStream16.bool_0 = bool_2;
	}

	// Token: 0x06002165 RID: 8549 RVA: 0x0001ADED File Offset: 0x00018FED
	public Stream method_0()
	{
		return this.stream_0;
	}

	// Token: 0x06002166 RID: 8550 RVA: 0x0001ADF5 File Offset: 0x00018FF5
	private void method_1(Stream stream_1)
	{
		this.stream_0 = stream_1;
	}

	// Token: 0x06002167 RID: 8551 RVA: 0x0001ADFE File Offset: 0x00018FFE
	public bool method_2()
	{
		return this.bool_1;
	}

	// Token: 0x06002168 RID: 8552 RVA: 0x0001AE06 File Offset: 0x00019006
	private void method_3(bool bool_2)
	{
		this.bool_1 = bool_2;
	}

	// Token: 0x06002169 RID: 8553 RVA: 0x000B4064 File Offset: 0x000B2264
	~GStream16()
	{
		this.Close();
	}

	// Token: 0x0600216A RID: 8554 RVA: 0x0001AE0F File Offset: 0x0001900F
	public override void Flush()
	{
		this.method_0().Flush();
	}

	// Token: 0x0600216B RID: 8555 RVA: 0x0001AE1C File Offset: 0x0001901C
	public override long Seek(long offset, SeekOrigin origin)
	{
		return this.method_0().Seek(offset, origin);
	}

	// Token: 0x0600216C RID: 8556 RVA: 0x0001AE2B File Offset: 0x0001902B
	public override void SetLength(long value)
	{
		this.method_0().SetLength(value);
	}

	// Token: 0x0600216D RID: 8557 RVA: 0x0001AE39 File Offset: 0x00019039
	public override int Read(byte[] array, int offset, int count)
	{
		int result = this.method_0().Read(array, offset, count);
		this.gclass611_0.method_8(array, offset, count);
		return result;
	}

	// Token: 0x0600216E RID: 8558 RVA: 0x000B4090 File Offset: 0x000B2290
	public override void Write(byte[] array, int offset, int count)
	{
		byte[] array2 = new byte[array.Length];
		array.CopyTo(array2, 0);
		this.gclass611_0.method_9(array2, offset, count);
		this.method_0().Write(array2, offset, count);
	}

	// Token: 0x0600216F RID: 8559 RVA: 0x0001AE57 File Offset: 0x00019057
	public override void Close()
	{
		if (!this.method_2())
		{
			GStream16.smethod_0(false);
			this.method_3(true);
		}
	}

	// Token: 0x0400120F RID: 4623
	private static bool bool_0;

	// Token: 0x04001210 RID: 4624
	private Stream stream_0;

	// Token: 0x04001211 RID: 4625
	private bool bool_1;

	// Token: 0x04001212 RID: 4626
	private GClass611 gclass611_0 = new GClass611();
}
