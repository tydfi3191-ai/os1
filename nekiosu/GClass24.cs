using System;

// Token: 0x0200002C RID: 44
public static class GClass24
{
	// Token: 0x060000FA RID: 250 RVA: 0x0003E2F0 File Offset: 0x0003C4F0
	public static void Method0064(byte[] byte_0, int int_0, int int_1)
	{
		for (int i = 0; i < 4; i++)
		{
			int num = int_0++;
			byte_0[num] ^= (byte)(int_1 >> i * 8);
		}
	}

	// Token: 0x060000FB RID: 251 RVA: 0x0003E324 File Offset: 0x0003C524
	public static void Method0065(byte[] byte_0, int int_0, int int_1)
	{
		int num = 0;
		while (num < 4 && int_0 < byte_0.Length)
		{
			int num2 = int_0++;
			byte_0[num2] ^= (byte)(int_1 >> num * 8);
			num++;
		}
	}

	// Token: 0x060000FC RID: 252 RVA: 0x0003E360 File Offset: 0x0003C560
	public static void Method0066(byte[] byte_0, int int_0, long long_0)
	{
		for (int i = 0; i < 8; i++)
		{
			int num = int_0++;
			byte_0[num] ^= (byte)(long_0 >> i * 8);
		}
	}
}
