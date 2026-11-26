using System;

// Token: 0x02000226 RID: 550
public struct GStruct46
{
	// Token: 0x06001122 RID: 4386 RVA: 0x000114A4 File Offset: 0x0000F6A4
	public void Method11267(int int_0, uint uint_0)
	{
		if (uint_0 == 0U)
		{
			this.number3 += 2048U - this.number3 >> int_0;
			return;
		}
		this.number3 -= this.number3 >> int_0;
	}

	// Token: 0x06001123 RID: 4387 RVA: 0x000114E0 File Offset: 0x0000F6E0
	public void SetNumber8943_11268()
	{
		this.number3 = 1024U;
	}

	// Token: 0x06001124 RID: 4388 RVA: 0x0006B730 File Offset: 0x00069930
	public uint Method11269(GClass296 gclass296_0)
	{
		uint num = (gclass296_0.range >> 11) * this.number3;
		if (gclass296_0.code < num)
		{
			gclass296_0.range = num;
			this.number3 += 2048U - this.number3 >> 5;
			if (gclass296_0.range < 16777216U)
			{
				gclass296_0.code = (gclass296_0.code << 8 | (uint)((byte)gclass296_0.inputStream.ReadByte()));
				gclass296_0.range <<= 8;
			}
			return 0U;
		}
		gclass296_0.range -= num;
		gclass296_0.code -= num;
		this.number3 -= this.number3 >> 5;
		if (gclass296_0.range < 16777216U)
		{
			gclass296_0.code = (gclass296_0.code << 8 | (uint)((byte)gclass296_0.inputStream.ReadByte()));
			gclass296_0.range <<= 8;
		}
		return 1U;
	}

	// Token: 0x04000895 RID: 2197
	private uint number3;
}
