using System;

// Token: 0x0200020D RID: 525
public struct GStruct42
{
	// Token: 0x06001089 RID: 4233 RVA: 0x00010EB9 File Offset: 0x0000F0B9
	public GStruct42(int int_0)
	{
		this.numBitLevels = int_0;
		this.probs = new GStruct46[1 << int_0];
	}

	// Token: 0x0600108A RID: 4234 RVA: 0x00067220 File Offset: 0x00065420
	public void Init()
	{
		uint num = 1U;
		while ((ulong)num < (ulong)(1L << (this.numBitLevels & 31)))
		{
			this.probs[(int)num].SetNumber8943_11268();
			num += 1U;
		}
	}

	// Token: 0x0600108B RID: 4235 RVA: 0x00067258 File Offset: 0x00065458
	public uint Decode(GClass296 gclass296_0)
	{
		uint num = 1U;
		for (int i = this.numBitLevels; i > 0; i--)
		{
			num = (num << 1) + this.probs[(int)num].Method11269(gclass296_0);
		}
		return num - (1U << this.numBitLevels);
	}

	// Token: 0x0600108C RID: 4236 RVA: 0x0006729C File Offset: 0x0006549C
	public uint Method5030(GClass296 gclass296_0)
	{
		uint num = 1U;
		uint num2 = 0U;
		for (int i = 0; i < this.numBitLevels; i++)
		{
			uint num3 = this.probs[(int)num].Method11269(gclass296_0);
			num <<= 1;
			num += num3;
			num2 |= num3 << i;
		}
		return num2;
	}

	// Token: 0x0600108D RID: 4237 RVA: 0x000672E4 File Offset: 0x000654E4
	public static uint Method5030(GStruct46[] gstruct46_0, uint uint_0, GClass296 gclass296_0, int int_0)
	{
		uint num = 1U;
		uint num2 = 0U;
		for (int i = 0; i < int_0; i++)
		{
			uint num3 = gstruct46_0[(int)(uint_0 + num)].Method11269(gclass296_0);
			num <<= 1;
			num += num3;
			num2 |= num3 << i;
		}
		return num2;
	}

	// Token: 0x04000806 RID: 2054
	private GStruct46[] probs;

	// Token: 0x04000807 RID: 2055
	private int numBitLevels;
}
