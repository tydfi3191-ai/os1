using System;

// Token: 0x0200020C RID: 524
public struct GStruct41
{
	// Token: 0x06001082 RID: 4226 RVA: 0x00067124 File Offset: 0x00065324
	static GStruct41()
	{
		for (int i = 8; i >= 0; i--)
		{
			uint num = 1U << 9 - i - 1;
			uint num2 = 1U << 9 - i;
			for (uint num3 = num; num3 < num2; num3 += 1U)
			{
				GStruct41.probPrices[(int)num3] = (uint)((i << 6) + (int)(num2 - num3 << 6 >> 9 - i - 1));
			}
		}
	}

	// Token: 0x06001083 RID: 4227 RVA: 0x00010E2D File Offset: 0x0000F02D
	public void Init()
	{
		this.probability = 1024U;
	}

	// Token: 0x06001084 RID: 4228 RVA: 0x00010E3A File Offset: 0x0000F03A
	public void UpdateModel(uint uint_0)
	{
		if (uint_0 == 0U)
		{
			this.probability += 2048U - this.probability >> 5;
			return;
		}
		this.probability -= this.probability >> 5;
	}

	// Token: 0x06001085 RID: 4229 RVA: 0x00067188 File Offset: 0x00065388
	public void Encode(GClass295 gclass295_0, uint uint_0)
	{
		uint num = (gclass295_0.range >> 11) * this.probability;
		if (uint_0 == 0U)
		{
			gclass295_0.range = num;
			this.probability += 2048U - this.probability >> 5;
		}
		else
		{
			gclass295_0.low += (ulong)num;
			gclass295_0.range -= num;
			this.probability -= this.probability >> 5;
		}
		if (gclass295_0.range < 16777216U)
		{
			gclass295_0.range <<= 8;
			gclass295_0.ShiftLow();
		}
	}

	// Token: 0x06001086 RID: 4230 RVA: 0x00010E70 File Offset: 0x0000F070
	public uint GetPrice(uint uint_0)
	{
		return GStruct41.probPrices[(int)(checked((IntPtr)((unchecked((ulong)(this.probability - uint_0) ^ (ulong)((long)(0U - uint_0))) & 2047UL) >> 2)))];
	}

	// Token: 0x06001087 RID: 4231 RVA: 0x00010E93 File Offset: 0x0000F093
	public uint GetPrice0()
	{
		return GStruct41.probPrices[(int)(this.probability >> 2)];
	}

	// Token: 0x06001088 RID: 4232 RVA: 0x00010EA3 File Offset: 0x0000F0A3
	public uint GetPrice1()
	{
		return GStruct41.probPrices[(int)(2048U - this.probability >> 2)];
	}

	// Token: 0x04000804 RID: 2052
	private uint probability;

	// Token: 0x04000805 RID: 2053
	private static uint[] probPrices = new uint[512];
}
