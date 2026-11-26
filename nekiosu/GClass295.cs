using System;
using System.IO;

// Token: 0x0200021A RID: 538
public sealed class GClass295
{
	// Token: 0x060010E1 RID: 4321 RVA: 0x000111F7 File Offset: 0x0000F3F7
	public void SetStream(Stream stream_0)
	{
		this.outputStream = stream_0;
	}

	// Token: 0x060010E2 RID: 4322 RVA: 0x00011200 File Offset: 0x0000F400
	public void ReleaseStream()
	{
		this.outputStream = null;
	}

	// Token: 0x060010E3 RID: 4323 RVA: 0x00011209 File Offset: 0x0000F409
	public void Init()
	{
		this.startPosition = this.outputStream.Position;
		this.low = 0UL;
		this.range = uint.MaxValue;
		this.cacheSize = 1U;
		this.cache = 0;
	}

	// Token: 0x060010E4 RID: 4324 RVA: 0x0006A924 File Offset: 0x00068B24
	public void FlushData()
	{
		for (int i = 0; i < 5; i++)
		{
			this.ShiftLow();
		}
	}

	// Token: 0x060010E5 RID: 4325 RVA: 0x00011240 File Offset: 0x0000F440
	public void FlushStream()
	{
		this.outputStream.Flush();
	}

	// Token: 0x060010E6 RID: 4326 RVA: 0x0001124D File Offset: 0x0000F44D
	public void CloseStream()
	{
		this.outputStream.Close();
	}

	// Token: 0x060010E7 RID: 4327 RVA: 0x0006A944 File Offset: 0x00068B44
	public void Encode(uint uint_0, uint uint_1, uint uint_2)
	{
		this.low += (ulong)(uint_0 * (this.range /= uint_2));
		this.range *= uint_1;
		while (this.range < 16777216U)
		{
			this.range <<= 8;
			this.ShiftLow();
		}
	}

	// Token: 0x060010E8 RID: 4328 RVA: 0x0006A9A4 File Offset: 0x00068BA4
	public void ShiftLow()
	{
		if ((uint)this.low < 4278190080U || (int)(this.low >> 32) == 1)
		{
			byte maxValue = this.cache;
			uint num;
			do
			{
				this.outputStream.WriteByte((byte)((ulong)maxValue + (this.low >> 32)));
				maxValue = byte.MaxValue;
				num = this.cacheSize - 1U;
				this.cacheSize = num;
			}
			while (num != 0U);
			this.cache = (byte)((uint)this.low >> 24);
		}
		this.cacheSize += 1U;
		this.low = (ulong)((ulong)((int)this.low) << 8);
	}

	// Token: 0x060010E9 RID: 4329 RVA: 0x0006AA34 File Offset: 0x00068C34
	public void EncodeDirectBits(uint uint_0, int int_0)
	{
		for (int i = int_0 - 1; i >= 0; i--)
		{
			this.range >>= 1;
			if ((uint_0 >> i & 1U) == 1U)
			{
				this.low += (ulong)this.range;
			}
			if (this.range < 16777216U)
			{
				this.range <<= 8;
				this.ShiftLow();
			}
		}
	}

	// Token: 0x060010EA RID: 4330 RVA: 0x0006AAA0 File Offset: 0x00068CA0
	public void EncodeBit(uint uint_0, int int_0, uint uint_1)
	{
		uint num = (this.range >> int_0) * uint_0;
		if (uint_1 == 0U)
		{
			this.range = num;
		}
		else
		{
			this.low += (ulong)num;
			this.range -= num;
		}
		while (this.range < 16777216U)
		{
			this.range <<= 8;
			this.ShiftLow();
		}
	}

	// Token: 0x060010EB RID: 4331 RVA: 0x0001125A File Offset: 0x0000F45A
	public long GetProcessedSizeAdd()
	{
		return (long)((ulong)this.cacheSize + (ulong)this.outputStream.Position - (ulong)this.startPosition + 4UL);
	}

	// Token: 0x04000879 RID: 2169
	private Stream outputStream;

	// Token: 0x0400087A RID: 2170
	public ulong low;

	// Token: 0x0400087B RID: 2171
	public uint range;

	// Token: 0x0400087C RID: 2172
	private uint cacheSize;

	// Token: 0x0400087D RID: 2173
	private byte cache;

	// Token: 0x0400087E RID: 2174
	private long startPosition;
}
