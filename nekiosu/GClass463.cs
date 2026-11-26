using System;
using System.Runtime.InteropServices;

// Token: 0x0200034C RID: 844
[ComVisible(false)]
public sealed class GClass463
{
	// Token: 0x06001A35 RID: 6709 RVA: 0x0008B2C4 File Offset: 0x000894C4
	static GClass463()
	{
		for (uint num = 0U; num < 256U; num += 1U)
		{
			uint num2 = num;
			for (int i = 0; i < 8; i++)
			{
				num2 = (((num2 & 1U) == 0U) ? (num2 >> 1) : (num2 >> 1 ^ 3988292384U));
			}
			GClass463.numberArray[(int)num] = num2;
		}
	}

	// Token: 0x06001A36 RID: 6710 RVA: 0x00016BCC File Offset: 0x00014DCC
	public void SetNumber9948_12714()
	{
		this.number4 = uint.MaxValue;
	}

	// Token: 0x06001A37 RID: 6711 RVA: 0x00016BD5 File Offset: 0x00014DD5
	public void SetNumber9948_12715(byte byte_0)
	{
		this.number4 = (GClass463.numberArray[(int)((byte)this.number4 ^ byte_0)] ^ this.number4 >> 8);
	}

	// Token: 0x06001A38 RID: 6712 RVA: 0x0008B31C File Offset: 0x0008951C
	public void Method12716(byte[] byte_0, uint uint_0, uint uint_1)
	{
		for (uint num = 0U; num < uint_1; num += 1U)
		{
			this.number4 = (GClass463.numberArray[(int)((byte)this.number4 ^ byte_0[(int)(uint_0 + num)])] ^ this.number4 >> 8);
		}
	}

	// Token: 0x06001A39 RID: 6713 RVA: 0x00016BF5 File Offset: 0x00014DF5
	public uint Method12717()
	{
		return this.number4 ^ uint.MaxValue;
	}

	// Token: 0x06001A3A RID: 6714 RVA: 0x00016BFF File Offset: 0x00014DFF
	private static uint Method12718(byte[] byte_0, uint uint_0, uint uint_1)
	{
		GClass463 gclass = new GClass463();
		gclass.Method12716(byte_0, uint_0, uint_1);
		return gclass.Method12717();
	}

	// Token: 0x06001A3B RID: 6715 RVA: 0x00016C14 File Offset: 0x00014E14
	private static bool Method12719(uint uint_0, byte[] byte_0, uint uint_1, uint uint_2)
	{
		return GClass463.Method12718(byte_0, uint_1, uint_2) == uint_0;
	}

	// Token: 0x04000C71 RID: 3185
	public static readonly uint[] numberArray = new uint[256];

	// Token: 0x04000C72 RID: 3186
	private uint number4 = uint.MaxValue;
}
