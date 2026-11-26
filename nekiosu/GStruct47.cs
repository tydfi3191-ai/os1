using System;

// Token: 0x02000229 RID: 553
public struct GStruct47
{
	// Token: 0x06001126 RID: 4390 RVA: 0x000114ED File Offset: 0x0000F6ED
	public GStruct47(int int_0)
	{
		this.number4 = int_0;
		this.lzmaBitModelArray2 = new GStruct41[1 << int_0];
	}

	// Token: 0x06001127 RID: 4391 RVA: 0x0006B81C File Offset: 0x00069A1C
	public void Method12690()
	{
		uint num = 1U;
		while ((ulong)num < (ulong)(1L << (this.number4 & 31)))
		{
			this.lzmaBitModelArray2[(int)num].Init();
			num += 1U;
		}
	}

	// Token: 0x06001128 RID: 4392 RVA: 0x0006B854 File Offset: 0x00069A54
	public void Method12691(GClass295 gclass295_0, uint uint_0)
	{
		uint num = 1U;
		int i = this.number4;
		while (i > 0)
		{
			i--;
			uint num2 = uint_0 >> i & 1U;
			this.lzmaBitModelArray2[(int)num].Encode(gclass295_0, num2);
			num = (num << 1 | num2);
		}
	}

	// Token: 0x06001129 RID: 4393 RVA: 0x0006B898 File Offset: 0x00069A98
	public void Method12692(GClass295 gclass295_0, uint uint_0)
	{
		uint num = 1U;
		uint num2 = 0U;
		while ((ulong)num2 < (ulong)((long)this.number4))
		{
			uint num3 = uint_0 & 1U;
			this.lzmaBitModelArray2[(int)num].Encode(gclass295_0, num3);
			num = (num << 1 | num3);
			uint_0 >>= 1;
			num2 += 1U;
		}
	}

	// Token: 0x0600112A RID: 4394 RVA: 0x0006B8DC File Offset: 0x00069ADC
	public uint Method12693(uint uint_0)
	{
		uint num = 0U;
		uint num2 = 1U;
		int i = this.number4;
		while (i > 0)
		{
			i--;
			uint num3 = uint_0 >> i & 1U;
			num += this.lzmaBitModelArray2[(int)num2].GetPrice(num3);
			num2 = (num2 << 1) + num3;
		}
		return num;
	}

	// Token: 0x0600112B RID: 4395 RVA: 0x0006B924 File Offset: 0x00069B24
	public uint Method12694(uint uint_0)
	{
		uint num = 0U;
		uint num2 = 1U;
		for (int i = this.number4; i > 0; i--)
		{
			uint num3 = uint_0 & 1U;
			uint_0 >>= 1;
			num += this.lzmaBitModelArray2[(int)num2].GetPrice(num3);
			num2 = (num2 << 1 | num3);
		}
		return num;
	}

	// Token: 0x0600112C RID: 4396 RVA: 0x0006B96C File Offset: 0x00069B6C
	public static uint Method12694(GStruct41[] gstruct41_0, uint uint_0, int int_0, uint uint_1)
	{
		uint num = 0U;
		uint num2 = 1U;
		for (int i = int_0; i > 0; i--)
		{
			uint num3 = uint_1 & 1U;
			uint_1 >>= 1;
			num += gstruct41_0[(int)(uint_0 + num2)].GetPrice(num3);
			num2 = (num2 << 1 | num3);
		}
		return num;
	}

	// Token: 0x0600112D RID: 4397 RVA: 0x0006B9AC File Offset: 0x00069BAC
	public static void Method12692(GStruct41[] gstruct41_0, uint uint_0, GClass295 gclass295_0, int int_0, uint uint_1)
	{
		uint num = 1U;
		for (int i = 0; i < int_0; i++)
		{
			uint num2 = uint_1 & 1U;
			gstruct41_0[(int)(uint_0 + num)].Encode(gclass295_0, num2);
			num = (num << 1 | num2);
			uint_1 >>= 1;
		}
	}

	// Token: 0x04000897 RID: 2199
	private GStruct41[] lzmaBitModelArray2;

	// Token: 0x04000898 RID: 2200
	private int number4;
}
