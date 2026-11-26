using System;
using System.Runtime.InteropServices;

// Token: 0x02000BC5 RID: 3013
[ComVisible(false)]
public class GClass1543
{
	// Token: 0x060052DC RID: 21212 RVA: 0x0003979E File Offset: 0x0003799E
	public GClass1543()
	{
		this.method_0(Environment.TickCount);
	}

	// Token: 0x060052DD RID: 21213 RVA: 0x000397B9 File Offset: 0x000379B9
	public GClass1543(int int_1)
	{
		this.method_0(int_1);
	}

	// Token: 0x060052DE RID: 21214 RVA: 0x000397D0 File Offset: 0x000379D0
	public void method_0(int int_1)
	{
		this.uint_1 = (uint)int_1;
		this.uint_2 = 842502087U;
		this.uint_3 = 3579807591U;
		this.uint_0 = 273326509U;
		this.int_0 = 32;
	}

	// Token: 0x060052DF RID: 21215 RVA: 0x0020DE04 File Offset: 0x0020C004
	public uint method_1()
	{
		uint num = this.uint_1 ^ this.uint_1 << 11;
		this.uint_1 = this.uint_2;
		this.uint_2 = this.uint_3;
		this.uint_3 = this.uint_0;
		return this.uint_0 = (this.uint_0 ^ this.uint_0 >> 19 ^ (num ^ num >> 8));
	}

	// Token: 0x060052E0 RID: 21216 RVA: 0x0020DE68 File Offset: 0x0020C068
	public int Next()
	{
		uint num = this.uint_1 ^ this.uint_1 << 11;
		this.uint_1 = this.uint_2;
		this.uint_2 = this.uint_3;
		this.uint_3 = this.uint_0;
		return (int)(2147483647U & (this.uint_0 = (this.uint_0 ^ this.uint_0 >> 19 ^ (num ^ num >> 8))));
	}

	// Token: 0x060052E1 RID: 21217 RVA: 0x0020DED0 File Offset: 0x0020C0D0
	public int Next(int int_1)
	{
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException("upperBound", int_1, "upperBound must be >=0");
		}
		uint num = this.uint_1 ^ this.uint_1 << 11;
		this.uint_1 = this.uint_2;
		this.uint_2 = this.uint_3;
		this.uint_3 = this.uint_0;
		return (int)(4.656612873077393E-10 * (double)(2147483647U & (this.uint_0 = (this.uint_0 ^ this.uint_0 >> 19 ^ (num ^ num >> 8)))) * (double)int_1);
	}

	// Token: 0x060052E2 RID: 21218 RVA: 0x0020DF60 File Offset: 0x0020C160
	public int Next(int int_1, int int_2)
	{
		if (int_1 > int_2)
		{
			throw new ArgumentOutOfRangeException("upperBound", int_2, "upperBound must be >=lowerBound");
		}
		uint num = this.uint_1 ^ this.uint_1 << 11;
		this.uint_1 = this.uint_2;
		this.uint_2 = this.uint_3;
		this.uint_3 = this.uint_0;
		int num2 = int_2 - int_1;
		if (num2 < 0)
		{
			return int_1 + (int)(2.3283064365386963E-10 * (this.uint_0 = (this.uint_0 ^ this.uint_0 >> 19 ^ (num ^ num >> 8))) * (double)((long)int_2 - (long)int_1));
		}
		return int_1 + (int)(4.656612873077393E-10 * (double)(2147483647U & (this.uint_0 = (this.uint_0 ^ this.uint_0 >> 19 ^ (num ^ num >> 8)))) * (double)num2);
	}

	// Token: 0x060052E3 RID: 21219 RVA: 0x0020E030 File Offset: 0x0020C230
	public double method_2()
	{
		uint num = this.uint_1 ^ this.uint_1 << 11;
		this.uint_1 = this.uint_2;
		this.uint_2 = this.uint_3;
		this.uint_3 = this.uint_0;
		return 4.656612873077393E-10 * (double)(2147483647U & (this.uint_0 = (this.uint_0 ^ this.uint_0 >> 19 ^ (num ^ num >> 8))));
	}

	// Token: 0x060052E4 RID: 21220 RVA: 0x0020E0A4 File Offset: 0x0020C2A4
	public void method_3(byte[] byte_0)
	{
		uint num = this.uint_1;
		uint num2 = this.uint_2;
		uint num3 = this.uint_3;
		uint num4 = this.uint_0;
		int i = 0;
		while (i < byte_0.Length - 3)
		{
			uint num5 = num ^ num << 11;
			num = num2;
			num2 = num3;
			num3 = num4;
			num4 = (num4 ^ num4 >> 19 ^ (num5 ^ num5 >> 8));
			byte_0[i++] = (byte)num4;
			byte_0[i++] = (byte)((num4 & 65280U) >> 8);
			byte_0[i++] = (byte)((num4 & 16711680U) >> 16);
			byte_0[i++] = (byte)((num4 & 4278190080U) >> 24);
		}
		if (i < byte_0.Length)
		{
			uint num6 = num ^ num << 11;
			num = num2;
			num2 = num3;
			num3 = num4;
			num4 = (num4 ^ num4 >> 19 ^ (num6 ^ num6 >> 8));
			byte_0[i++] = (byte)num4;
			if (i < byte_0.Length)
			{
				byte_0[i++] = (byte)((num4 & 65280U) >> 8);
				if (i < byte_0.Length)
				{
					byte_0[i++] = (byte)((num4 & 16711680U) >> 16);
					if (i < byte_0.Length)
					{
						byte_0[i] = (byte)((num4 & 4278190080U) >> 24);
					}
				}
			}
		}
		this.uint_1 = num;
		this.uint_2 = num2;
		this.uint_3 = num3;
		this.uint_0 = num4;
	}

	// Token: 0x060052E5 RID: 21221 RVA: 0x0020E1D4 File Offset: 0x0020C3D4
	public bool method_4()
	{
		if (this.int_0 == 32)
		{
			uint num = this.uint_1 ^ this.uint_1 << 11;
			this.uint_1 = this.uint_2;
			this.uint_2 = this.uint_3;
			this.uint_3 = this.uint_0;
			this.uint_4 = (this.uint_0 = (this.uint_0 ^ this.uint_0 >> 19 ^ (num ^ num >> 8)));
			this.int_0 = 1;
			return (this.uint_4 & 1U) == 1U;
		}
		this.int_0++;
		return ((this.uint_4 >>= 1) & 1U) == 1U;
	}

	// Token: 0x04003F13 RID: 16147
	public uint uint_0;

	// Token: 0x04003F14 RID: 16148
	public uint uint_1;

	// Token: 0x04003F15 RID: 16149
	public uint uint_2;

	// Token: 0x04003F16 RID: 16150
	public uint uint_3;

	// Token: 0x04003F17 RID: 16151
	private uint uint_4;

	// Token: 0x04003F18 RID: 16152
	private int int_0 = 32;
}
