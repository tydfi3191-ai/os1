using System;
using System.Runtime.InteropServices;

// Token: 0x0200043B RID: 1083
[ComVisible(false)]
public sealed class GClass611
{
	// Token: 0x060021B4 RID: 8628 RVA: 0x0001B020 File Offset: 0x00019220
	public void method_0(uint[] uint_2, GEnum4 genum4_1)
	{
		if (genum4_1 == (GEnum4)3)
		{
			throw new ArgumentException("Encryption method can't be none");
		}
		if (uint_2.Length != 4)
		{
			throw new ArgumentException("Encryption key has to be 4 words long");
		}
		this.uint_0 = uint_2;
		this.genum4_0 = genum4_1;
	}

	// Token: 0x060021B5 RID: 8629 RVA: 0x0001B050 File Offset: 0x00019250
	private void method_1()
	{
		if (this.genum4_0 == (GEnum4)3)
		{
			new ArgumentException("Encryption method has to be set first");
		}
	}

	// Token: 0x060021B6 RID: 8630 RVA: 0x000B52DC File Offset: 0x000B34DC
	private unsafe void method_2(byte* pByte_0, int int_0, bool bool_0)
	{
		uint num = (uint)(int_0 / 64);
		uint num2 = (uint)(int_0 & 63);
		uint* ptr = (uint*)pByte_0;
		uint num3 = 16U;
		this.uint_1 = 16U;
		uint num4 = 6U + 52U / this.uint_1;
		if (bool_0)
		{
			for (uint num5 = 0U; num5 < num; num5 += 1U)
			{
				this.method_12(ptr);
				ptr += 64L / 4L;
			}
		}
		else
		{
			for (uint num6 = 0U; num6 < num; num6 += 1U)
			{
				uint num7 = num4 * 2654435769U;
				uint num8 = *ptr;
				do
				{
					uint num9 = num7 >> 2 & 3U;
					uint num10;
					uint num11;
					for (num10 = num3 - 1U; num10 != 0U; num10 -= 1U)
					{
						num11 = ptr[(ulong)(num10 - 1U) * 4UL / 4UL];
						num8 = (ptr[(ulong)num10 * 4UL / 4UL] -= ((num11 >> 5 ^ num8 << 2) + (num8 >> 3 ^ num11 << 4) ^ (num7 ^ num8) + (this.uint_0[(int)((num10 & 3U) ^ num9)] ^ num11)));
					}
					num11 = ptr[(ulong)(num3 - 1U) * 4UL / 4UL];
					num8 = (*ptr -= ((num11 >> 5 ^ num8 << 2) + (num8 >> 3 ^ num11 << 4) ^ (num7 ^ num8) + (this.uint_0[(int)((num10 & 3U) ^ num9)] ^ num11)));
				}
				while ((num7 -= 2654435769U) != 0U);
				ptr += 64L / 4L;
			}
		}
		if (num2 == 0U)
		{
			return;
		}
		this.uint_1 = num2 / 4U;
		if (this.uint_1 > 1U)
		{
			if (bool_0)
			{
				this.method_12(ptr);
			}
			else
			{
				this.method_13(ptr);
			}
			num2 -= this.uint_1 * 4U;
			if (num2 == 0U)
			{
				return;
			}
		}
		byte* pByte_ = pByte_0 + ((long)int_0 - (long)((ulong)num2));
		if (bool_0)
		{
			this.method_14(pByte_, (int)num2);
			return;
		}
		this.method_15(pByte_, (int)num2);
	}

	// Token: 0x060021B7 RID: 8631 RVA: 0x000B5498 File Offset: 0x000B3698
	private unsafe void method_3(byte* pByte_0, byte* pByte_1, int int_0, bool bool_0)
	{
		uint num = (uint)(int_0 / 8);
		uint num2 = (uint)(int_0 % 8);
		uint* ptr = (uint*)(pByte_0 - (IntPtr)2 * 4);
		uint* ptr2 = (uint*)(pByte_1 - (IntPtr)2 * 4);
		if (bool_0)
		{
			int num3 = 0;
			while ((long)num3 < (long)((ulong)num))
			{
				this.method_10(ptr += 2, ptr2 += 2);
				num3++;
			}
		}
		else
		{
			int num4 = 0;
			while ((long)num4 < (long)((ulong)num))
			{
				this.method_11(ptr += 2, ptr2 += 2);
				num4++;
			}
		}
		if (num2 != 0U)
		{
			byte* ptr3 = pByte_0 + int_0;
			byte* ptr4 = ptr3 - num2;
			byte* ptr5 = pByte_1 + int_0 - num2;
			do
			{
				ptr5 = ptr4++ + 1;
			}
			while (ptr4 != ptr3);
			if (bool_0)
			{
				this.method_14(ptr5 - num2, (int)num2);
				return;
			}
			this.method_15(ptr5 - num2, (int)num2);
		}
	}

	// Token: 0x060021B8 RID: 8632 RVA: 0x0001B066 File Offset: 0x00019266
	private unsafe void method_4(byte* pByte_0, int int_0, bool bool_0)
	{
		if (bool_0)
		{
			this.method_14(pByte_0, int_0);
			return;
		}
		this.method_15(pByte_0, int_0);
	}

	// Token: 0x060021B9 RID: 8633 RVA: 0x000B555C File Offset: 0x000B375C
	private unsafe void method_5(byte* pByte_0, int int_0, bool bool_0)
	{
		switch (this.genum4_0)
		{
		case (GEnum4)0:
			this.method_6(pByte_0, pByte_0, int_0, bool_0);
			return;
		case (GEnum4)1:
			this.method_2(pByte_0, int_0, bool_0);
			return;
		case (GEnum4)2:
			this.method_4(pByte_0, int_0, bool_0);
			return;
		case (GEnum4)3:
			this.method_1();
			return;
		default:
			return;
		}
	}

	// Token: 0x060021BA RID: 8634 RVA: 0x000B55AC File Offset: 0x000B37AC
	private unsafe void method_6(byte* pByte_0, byte* pByte_1, int int_0, bool bool_0)
	{
		switch (this.genum4_0)
		{
		case (GEnum4)0:
			this.method_3(pByte_0, pByte_1, int_0, bool_0);
			return;
		case (GEnum4)1:
		case (GEnum4)2:
			throw new NotSupportedException();
		case (GEnum4)3:
			this.method_1();
			return;
		default:
			return;
		}
	}

	// Token: 0x060021BB RID: 8635 RVA: 0x000B55F0 File Offset: 0x000B37F0
	public unsafe void method_7(byte[] byte_0, byte[] byte_1, int int_0, int int_1, int int_2, bool bool_0)
	{
		fixed (byte[] array = byte_0)
		{
			byte* ptr;
			if (byte_0 != null && array.Length != 0)
			{
				ptr = &array[0];
			}
			else
			{
				ptr = null;
			}
			fixed (byte[] array2 = byte_1)
			{
				byte* ptr2;
				if (byte_1 != null && array2.Length != 0)
				{
					ptr2 = &array2[0];
				}
				else
				{
					ptr2 = null;
				}
				if (ptr2 == null)
				{
					this.method_5(ptr + int_0, int_2, bool_0);
				}
				else
				{
					this.method_6(ptr + int_0, ptr2 + int_1, int_2, bool_0);
				}
			}
		}
	}

	// Token: 0x060021BC RID: 8636 RVA: 0x0001B07C File Offset: 0x0001927C
	public void method_8(byte[] byte_0, int int_0, int int_1)
	{
		this.method_7(byte_0, null, int_0, 0, int_1, false);
	}

	// Token: 0x060021BD RID: 8637 RVA: 0x0001B08A File Offset: 0x0001928A
	public void method_9(byte[] byte_0, int int_0, int int_1)
	{
		this.method_7(byte_0, null, int_0, 0, int_1, true);
	}

	// Token: 0x060021BE RID: 8638 RVA: 0x000B5658 File Offset: 0x000B3858
	private unsafe void method_10(uint* pUint_0, uint* pUint_1)
	{
		uint num = *pUint_0;
		uint num2 = pUint_0[1];
		uint num3 = 0U;
		for (uint num4 = 0U; num4 < 32U; num4 += 1U)
		{
			num += ((num2 << 4 ^ num2 >> 5) + num2 ^ num3 + this.uint_0[(int)(num3 & 3U)]);
			num3 += 2654435769U;
			num2 += ((num << 4 ^ num >> 5) + num ^ num3 + this.uint_0[(int)(num3 >> 11 & 3U)]);
		}
		*pUint_1 = num;
		pUint_1[1] = num2;
	}

	// Token: 0x060021BF RID: 8639 RVA: 0x000B56C4 File Offset: 0x000B38C4
	private unsafe void method_11(uint* pUint_0, uint* pUint_1)
	{
		uint num = *pUint_0;
		uint num2 = pUint_0[1];
		uint num3 = 3337565984U;
		for (uint num4 = 0U; num4 < 32U; num4 += 1U)
		{
			num2 -= ((num << 4 ^ num >> 5) + num ^ num3 + this.uint_0[(int)(num3 >> 11 & 3U)]);
			num3 -= 2654435769U;
			num -= ((num2 << 4 ^ num2 >> 5) + num2 ^ num3 + this.uint_0[(int)(num3 & 3U)]);
		}
		*pUint_1 = num;
		pUint_1[1] = num2;
	}

	// Token: 0x060021C0 RID: 8640 RVA: 0x000B5734 File Offset: 0x000B3934
	private unsafe void method_12(uint* pUint_0)
	{
		uint num = 6U + 52U / this.uint_1;
		uint num2 = 0U;
		uint num3 = pUint_0[(ulong)(this.uint_1 - 1U) * 4UL / 4UL];
		do
		{
			num2 += 2654435769U;
			uint num4 = num2 >> 2 & 3U;
			uint num5;
			uint num6;
			for (num5 = 0U; num5 < this.uint_1 - 1U; num5 += 1U)
			{
				num6 = pUint_0[(ulong)(num5 + 1U) * 4UL / 4UL];
				num3 = (pUint_0[(ulong)num5 * 4UL / 4UL] += ((num3 >> 5 ^ num6 << 2) + (num6 >> 3 ^ num3 << 4) ^ (num2 ^ num6) + (this.uint_0[(int)((num5 & 3U) ^ num4)] ^ num3)));
			}
			num6 = *pUint_0;
			num3 = (pUint_0[(ulong)(this.uint_1 - 1U) * 4UL / 4UL] += ((num3 >> 5 ^ num6 << 2) + (num6 >> 3 ^ num3 << 4) ^ (num2 ^ num6) + (this.uint_0[(int)((num5 & 3U) ^ num4)] ^ num3)));
		}
		while ((num -= 1U) != 0U);
	}

	// Token: 0x060021C1 RID: 8641 RVA: 0x000B5838 File Offset: 0x000B3A38
	private unsafe void method_13(uint* pUint_0)
	{
		uint num = (6U + 52U / this.uint_1) * 2654435769U;
		uint num2 = *pUint_0;
		do
		{
			uint num3 = num >> 2 & 3U;
			uint num4;
			uint num5;
			for (num4 = this.uint_1 - 1U; num4 != 0U; num4 -= 1U)
			{
				num5 = pUint_0[(ulong)(num4 - 1U) * 4UL / 4UL];
				num2 = (pUint_0[(ulong)num4 * 4UL / 4UL] -= ((num5 >> 5 ^ num2 << 2) + (num2 >> 3 ^ num5 << 4) ^ (num ^ num2) + (this.uint_0[(int)((num4 & 3U) ^ num3)] ^ num5)));
			}
			num5 = pUint_0[(ulong)(this.uint_1 - 1U) * 4UL / 4UL];
			num2 = (*pUint_0 -= ((num5 >> 5 ^ num2 << 2) + (num2 >> 3 ^ num5 << 4) ^ (num ^ num2) + (this.uint_0[(int)((num4 & 3U) ^ num3)] ^ num5)));
		}
		while ((num -= 2654435769U) != 0U);
	}

	// Token: 0x060021C2 RID: 8642 RVA: 0x000B5920 File Offset: 0x000B3B20
	private unsafe void method_14(byte* pByte_0, int int_0)
	{
		uint[] array;
		uint* ptr;
		if ((array = this.uint_0) != null && array.Length != 0)
		{
			ptr = &array[0];
		}
		else
		{
			ptr = null;
		}
		byte* ptr2 = (byte*)ptr;
		byte b = 0;
		for (int i = 0; i < int_0; i++)
		{
			pByte_0[i] = (byte)(((int)pByte_0[i] + (ptr2[i % 16] >> 2)) % 256);
			byte* ptr3 = pByte_0 + i;
			*ptr3 ^= GClass611.smethod_0(ptr2[15 - i % 16], (byte)(((int)b + int_0 - i) % 7));
			pByte_0[i] = GClass611.smethod_1(pByte_0[i], ~b % 7);
			b = pByte_0[i];
		}
		array = null;
	}

	// Token: 0x060021C3 RID: 8643 RVA: 0x000B59B8 File Offset: 0x000B3BB8
	private unsafe void method_15(byte* pByte_0, int int_0)
	{
		uint[] array;
		uint* ptr;
		if ((array = this.uint_0) != null && array.Length != 0)
		{
			ptr = &array[0];
		}
		else
		{
			ptr = null;
		}
		byte* ptr2 = (byte*)ptr;
		byte b = 0;
		for (int i = 0; i < int_0; i++)
		{
			byte b2 = pByte_0[i];
			pByte_0[i] = GClass611.smethod_0(pByte_0[i], ~b % 7);
			byte* ptr3 = pByte_0 + i;
			*ptr3 ^= GClass611.smethod_0(ptr2[15 - i % 16], (byte)(((int)b + int_0 - i) % 7));
			pByte_0[i] = (byte)(((int)pByte_0[i] - (ptr2[i % 16] >> 2)) % 256);
			b = b2;
		}
		array = null;
	}

	// Token: 0x060021C4 RID: 8644 RVA: 0x0001B098 File Offset: 0x00019298
	private static byte smethod_0(byte byte_0, byte byte_1)
	{
		return (byte)((int)byte_0 << (int)byte_1 | byte_0 >> (int)(8 - byte_1));
	}

	// Token: 0x060021C5 RID: 8645 RVA: 0x0001B0AA File Offset: 0x000192AA
	private static byte smethod_1(byte byte_0, byte byte_1)
	{
		return (byte)(byte_0 >> (int)byte_1 | (int)byte_0 << (int)(8 - byte_1));
	}

	// Token: 0x04001726 RID: 5926
	private uint[] uint_0;

	// Token: 0x04001727 RID: 5927
	public GEnum4 genum4_0 = (GEnum4)3;

	// Token: 0x04001728 RID: 5928
	private uint uint_1;
}
