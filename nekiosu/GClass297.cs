using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x0200021D RID: 541
[ComVisible(false)]
public sealed class GClass297
{
	// Token: 0x060010F8 RID: 4344 RVA: 0x00011334 File Offset: 0x0000F534
	public void Method4434(uint uint_0)
	{
		if (this.number4 != uint_0)
		{
			this.byteArray = new byte[uint_0];
		}
		this.number4 = uint_0;
		this.number3 = 0U;
		this.number5 = 0U;
	}

	// Token: 0x060010F9 RID: 4345 RVA: 0x00011360 File Offset: 0x0000F560
	public void Method4435(Stream stream_0, bool bool_0)
	{
		this.Method4437();
		this.stream2 = stream_0;
		if (!bool_0)
		{
			this.number5 = 0U;
			this.number3 = 0U;
			this.number6 = 0U;
		}
	}

	// Token: 0x060010FA RID: 4346 RVA: 0x0006AC44 File Offset: 0x00068E44
	public bool Method4436(Stream stream_0)
	{
		long length = stream_0.Length;
		uint num = this.number6 = (uint)((length < (long)((ulong)this.number4)) ? length : ((long)((ulong)this.number4)));
		stream_0.Position = length - (long)((ulong)num);
		this.number3 = 0U;
		this.number5 = 0U;
		while (num != 0U)
		{
			uint num2 = this.number4 - this.number3;
			if (num < num2)
			{
				num2 = num;
			}
			int num3 = stream_0.Read(this.byteArray, (int)this.number3, (int)num2);
			if (num3 == 0)
			{
				return false;
			}
			num -= (uint)num3;
			this.number3 += (uint)num3;
			this.number5 += (uint)num3;
			if (this.number3 == this.number4)
			{
				this.number3 = 0U;
				this.number5 = 0U;
			}
		}
		return true;
	}

	// Token: 0x060010FB RID: 4347 RVA: 0x00011387 File Offset: 0x0000F587
	public void Method4437()
	{
		this.Method4438();
		this.stream2 = null;
	}

	// Token: 0x060010FC RID: 4348 RVA: 0x0006AD08 File Offset: 0x00068F08
	public void Method4438()
	{
		uint num = this.number3 - this.number5;
		if (num != 0U)
		{
			this.stream2.Write(this.byteArray, (int)this.number5, (int)num);
			if (this.number3 >= this.number4)
			{
				this.number3 = 0U;
			}
			this.number5 = this.number3;
		}
	}

	// Token: 0x060010FD RID: 4349 RVA: 0x0006AD60 File Offset: 0x00068F60
	public void Method4439(uint uint_0, uint uint_1)
	{
		uint num = this.number3 - uint_0 - 1U;
		if (num >= this.number4)
		{
			num += this.number4;
		}
		while (uint_1 != 0U)
		{
			if (num >= this.number4)
			{
				num = 0U;
			}
			byte[] array = this.byteArray;
			uint num2 = this.number3;
			this.number3 = num2 + 1U;
			array[(int)num2] = this.byteArray[(int)num++];
			if (this.number3 >= this.number4)
			{
				this.Method4438();
			}
			uint_1 -= 1U;
		}
	}

	// Token: 0x060010FE RID: 4350 RVA: 0x0006ADD8 File Offset: 0x00068FD8
	public void Method4440(byte byte_0)
	{
		byte[] array = this.byteArray;
		uint num = this.number3;
		this.number3 = num + 1U;
		array[(int)num] = byte_0;
		if (this.number3 >= this.number4)
		{
			this.Method4438();
		}
	}

	// Token: 0x060010FF RID: 4351 RVA: 0x0006AE14 File Offset: 0x00069014
	public byte Method4441(uint uint_0)
	{
		uint num = this.number3 - uint_0 - 1U;
		if (num >= this.number4)
		{
			num += this.number4;
		}
		return this.byteArray[(int)num];
	}

	// Token: 0x04000882 RID: 2178
	private byte[] byteArray;

	// Token: 0x04000883 RID: 2179
	private uint number3;

	// Token: 0x04000884 RID: 2180
	private uint number4;

	// Token: 0x04000885 RID: 2181
	private uint number5;

	// Token: 0x04000886 RID: 2182
	private Stream stream2;

	// Token: 0x04000887 RID: 2183
	public uint number6;
}
