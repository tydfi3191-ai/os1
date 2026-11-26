using System;

// Token: 0x02000020 RID: 32
public static class GClass17
{
	// Token: 0x060000B3 RID: 179 RVA: 0x0003DD64 File Offset: 0x0003BF64
	public static bool Method0143(int[] int_0, int[] int_1)
	{
		if (int_0 == int_1)
		{
			return true;
		}
		if (int_0 == null || int_1 == null)
		{
			return false;
		}
		if (int_0.Length != int_1.Length)
		{
			return false;
		}
		for (int i = 0; i < int_0.Length; i++)
		{
			if (int_0[i] != int_1[i])
			{
				return false;
			}
		}
		return true;
	}
}
