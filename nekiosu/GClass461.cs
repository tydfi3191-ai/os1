using System;

// Token: 0x02000348 RID: 840
public sealed class GClass461
{
	// Token: 0x060019FB RID: 6651 RVA: 0x00089CA4 File Offset: 0x00087EA4
	internal static long Method11313(long long_0, byte[] byte_0, int int_0, int int_1)
	{
		if (byte_0 == null)
		{
			return 1L;
		}
		long num = long_0 & 65535L;
		long num2 = long_0 >> 16 & 65535L;
		while (int_1 > 0)
		{
			int i = (int_1 < GClass461.number5) ? int_1 : GClass461.number5;
			int_1 -= i;
			while (i >= 16)
			{
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				num += (long)(byte_0[int_0++] & byte.MaxValue);
				num2 += num;
				i -= 16;
			}
			if (i != 0)
			{
				do
				{
					num += (long)(byte_0[int_0++] & byte.MaxValue);
					num2 += num;
				}
				while (--i != 0);
			}
			num %= (long)GClass461.number4;
			num2 %= (long)GClass461.number4;
		}
		return num2 << 16 | num;
	}

	// Token: 0x04000C59 RID: 3161
	private static int number4 = 65521;

	// Token: 0x04000C5A RID: 3162
	private static int number5 = 5552;
}
