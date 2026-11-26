using System;
using System.IO;

// Token: 0x0200021B RID: 539
public sealed class GClass296
{
	// Token: 0x060010ED RID: 4333 RVA: 0x0006AB08 File Offset: 0x00068D08
	public void Init(Stream stream_0)
	{
		this.inputStream = stream_0;
		this.code = 0U;
		this.range = uint.MaxValue;
		for (int i = 0; i < 5; i++)
		{
			this.code = (this.code << 8 | (uint)((byte)this.inputStream.ReadByte()));
		}
	}

	// Token: 0x060010EE RID: 4334 RVA: 0x00011280 File Offset: 0x0000F480
	public void ReleaseStream()
	{
		this.inputStream = null;
	}

	// Token: 0x060010EF RID: 4335 RVA: 0x00011289 File Offset: 0x0000F489
	public void CloseStream()
	{
		this.inputStream.Close();
	}

	// Token: 0x060010F0 RID: 4336 RVA: 0x00011296 File Offset: 0x0000F496
	public void Normalize()
	{
		while (this.range < 16777216U)
		{
			this.code = (this.code << 8 | (uint)((byte)this.inputStream.ReadByte()));
			this.range <<= 8;
		}
	}

	// Token: 0x060010F1 RID: 4337 RVA: 0x000112D1 File Offset: 0x0000F4D1
	public void Method3715()
	{
		if (this.range < 16777216U)
		{
			this.code = (this.code << 8 | (uint)((byte)this.inputStream.ReadByte()));
			this.range <<= 8;
		}
	}

	// Token: 0x060010F2 RID: 4338 RVA: 0x0006AB54 File Offset: 0x00068D54
	public uint GetThreshold(uint uint_0)
	{
		return this.code / (this.range /= uint_0);
	}

	// Token: 0x060010F3 RID: 4339 RVA: 0x00011309 File Offset: 0x0000F509
	public void Decode(uint uint_0, uint uint_1, uint uint_2)
	{
		this.code -= uint_0 * this.range;
		this.range *= uint_1;
		this.Normalize();
	}

	// Token: 0x060010F4 RID: 4340 RVA: 0x0006AB7C File Offset: 0x00068D7C
	public uint DecodeDirectBits(int int_0)
	{
		uint num = this.range;
		uint num2 = this.code;
		uint num3 = 0U;
		for (int i = int_0; i > 0; i--)
		{
			num >>= 1;
			uint num4 = num2 - num >> 31;
			num2 -= (num & num4 - 1U);
			num3 = (num3 << 1 | 1U - num4);
			if (num < 16777216U)
			{
				num2 = (num2 << 8 | (uint)((byte)this.inputStream.ReadByte()));
				num <<= 8;
			}
		}
		this.range = num;
		this.code = num2;
		return num3;
	}

	// Token: 0x060010F5 RID: 4341 RVA: 0x0006ABF0 File Offset: 0x00068DF0
	public uint DecodeBit(uint uint_0, int int_0)
	{
		uint num = (this.range >> int_0) * uint_0;
		uint result;
		if (this.code < num)
		{
			result = 0U;
			this.range = num;
		}
		else
		{
			result = 1U;
			this.code -= num;
			this.range -= num;
		}
		this.Normalize();
		return result;
	}

	// Token: 0x0400087F RID: 2175
	public uint range;

	// Token: 0x04000880 RID: 2176
	public uint code;

	// Token: 0x04000881 RID: 2177
	public Stream inputStream;
}
