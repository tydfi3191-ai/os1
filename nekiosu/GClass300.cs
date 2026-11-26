using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000223 RID: 547
[ComVisible(false)]
public sealed class GClass300 : GClass299, GInterface25, GInterface27
{
	// Token: 0x0600110B RID: 4363 RVA: 0x0006AE48 File Offset: 0x00069048
	public void Method7990(int int_0)
	{
		this.flag = (int_0 > 2);
		if (this.flag)
		{
			this.number12 = 0U;
			this.number13 = 4U;
			this.number14 = 66560U;
			return;
		}
		this.number12 = 2U;
		this.number13 = 3U;
		this.number14 = 0U;
	}

	// Token: 0x0600110C RID: 4364 RVA: 0x000113A3 File Offset: 0x0000F5A3
	public void Method7991(Stream stream_0)
	{
		base.SetStream10318_13246(stream_0);
	}

	// Token: 0x0600110D RID: 4365 RVA: 0x000113AC File Offset: 0x0000F5AC
	public void Method7992()
	{
		base.SetStream10318_13247();
	}

	// Token: 0x0600110E RID: 4366 RVA: 0x0006AE98 File Offset: 0x00069098
	public void Method7993()
	{
		base.Method13248();
		for (uint num = 0U; num < this.number11; num += 1U)
		{
			this.numberArray3[(int)num] = 0U;
		}
		this.number6 = 0U;
		base.Method13253(-1);
	}

	// Token: 0x0600110F RID: 4367 RVA: 0x0006AED4 File Offset: 0x000690D4
	public void Method7994()
	{
		uint num = this.number6 + 1U;
		this.number6 = num;
		if (num >= this.number7)
		{
			this.number6 = 0U;
		}
		base.Method13249();
		if (this.number19 == 2147483647U)
		{
			this.Method8002();
		}
	}

	// Token: 0x06001110 RID: 4368 RVA: 0x000113B4 File Offset: 0x0000F5B4
	public byte Method7995(int int_0)
	{
		return base.Method13250(int_0);
	}

	// Token: 0x06001111 RID: 4369 RVA: 0x000113BD File Offset: 0x0000F5BD
	public uint Method7996(int int_0, uint uint_0, uint uint_1)
	{
		return base.Method13251(int_0, uint_0, uint_1);
	}

	// Token: 0x06001112 RID: 4370 RVA: 0x000113C8 File Offset: 0x0000F5C8
	public uint Method7997()
	{
		return base.Method13252();
	}

	// Token: 0x06001113 RID: 4371 RVA: 0x0006AF1C File Offset: 0x0006911C
	public void Method7998(uint uint_0, uint uint_1, uint uint_2, uint uint_3)
	{
		if (uint_0 > 2147483391U)
		{
			throw new Exception();
		}
		this.number9 = 16U + (uint_2 >> 1);
		uint uint_4 = (uint_0 + uint_1 + uint_2 + uint_3) / 2U + 256U;
		base.Method13245(uint_0 + uint_1, uint_2 + uint_3, uint_4);
		this.number8 = uint_2;
		uint num = uint_0 + 1U;
		if (this.number7 != num)
		{
			this.numberArray2 = new uint[(this.number7 = num) * 2U];
		}
		uint num2 = 65536U;
		if (this.flag)
		{
			num2 = uint_0 - 1U;
			num2 |= num2 >> 1;
			num2 |= num2 >> 2;
			num2 |= num2 >> 4;
			num2 |= num2 >> 8;
			num2 >>= 1;
			num2 |= 65535U;
			if (num2 > 16777216U)
			{
				num2 >>= 1;
			}
			this.number10 = num2;
			num2 += 1U;
			num2 += this.number14;
		}
		if (num2 != this.number11)
		{
			this.numberArray3 = new uint[this.number11 = num2];
		}
	}

	// Token: 0x06001114 RID: 4372 RVA: 0x0006B004 File Offset: 0x00069204
	public uint Method7999(uint[] uint_0)
	{
		uint num;
		if (this.number19 + this.number8 <= this.number22)
		{
			num = this.number8;
		}
		else
		{
			num = this.number22 - this.number19;
			if (num < this.number13)
			{
				this.Method7994();
				return 0U;
			}
		}
		uint num2 = 0U;
		uint num3 = (this.number19 > this.number7) ? (this.number19 - this.number7) : 0U;
		uint num4 = this.number17 + this.number19;
		uint num5 = 1U;
		uint num6 = 0U;
		uint num7 = 0U;
		uint num10;
		if (this.flag)
		{
			uint num8 = GClass463.numberArray[(int)this.byteArray[(int)num4]] ^ (uint)this.byteArray[(int)(num4 + 1U)];
			num6 = (num8 & 1023U);
			uint num9 = num8 ^ (uint)((uint)this.byteArray[(int)(num4 + 2U)] << 8);
			num7 = (num9 & 65535U);
			num10 = ((num9 ^ GClass463.numberArray[(int)this.byteArray[(int)(num4 + 3U)]] << 5) & this.number10);
		}
		else
		{
			num10 = (uint)((int)this.byteArray[(int)num4] ^ (int)this.byteArray[(int)(num4 + 1U)] << 8);
		}
		uint num11 = this.numberArray3[(int)(this.number14 + num10)];
		if (this.flag)
		{
			uint num12 = this.numberArray3[(int)num6];
			uint num13 = this.numberArray3[(int)(1024U + num7)];
			this.numberArray3[(int)num6] = this.number19;
			this.numberArray3[(int)(1024U + num7)] = this.number19;
			if (num12 > num3 && this.byteArray[(int)(this.number17 + num12)] == this.byteArray[(int)num4])
			{
				uint_0[(int)num2++] = 2U;
				num5 = 2U;
				uint_0[(int)num2++] = this.number19 - num12 - 1U;
			}
			if (num13 > num3 && this.byteArray[(int)(this.number17 + num13)] == this.byteArray[(int)num4])
			{
				if (num13 == num12)
				{
					num2 -= 2U;
				}
				uint_0[(int)num2++] = 3U;
				num5 = 3U;
				uint_0[(int)num2++] = this.number19 - num13 - 1U;
				num12 = num13;
			}
			if (num2 != 0U && num12 == num11)
			{
				num2 -= 2U;
				num5 = 1U;
			}
		}
		this.numberArray3[(int)(this.number14 + num10)] = this.number19;
		uint num14 = (this.number6 << 1) + 1U;
		uint num15 = this.number6 << 1;
		uint val2;
		uint val = val2 = this.number12;
		if (this.number12 != 0U && num11 > num3 && this.byteArray[(int)(this.number17 + num11 + this.number12)] != this.byteArray[(int)(num4 + this.number12)])
		{
			num5 = (uint_0[(int)num2++] = this.number12);
			uint_0[(int)num2++] = this.number19 - num11 - 1U;
		}
		uint num16 = this.number9;
		while (num11 > num3 && num16-- != 0U)
		{
			uint num17 = this.number19 - num11;
			uint num18 = ((num17 <= this.number6) ? (this.number6 - num17) : (this.number6 - num17 + this.number7)) << 1;
			uint num19 = this.number17 + num11;
			uint num20 = Math.Min(val2, val);
			if (this.byteArray[(int)(num19 + num20)] == this.byteArray[(int)(num4 + num20)])
			{
				while ((num20 += 1U) != num)
				{
					if (this.byteArray[(int)(num19 + num20)] != this.byteArray[(int)(num4 + num20)])
					{
						break;
					}
				}
				if (num5 < num20)
				{
					num5 = (uint_0[(int)num2++] = num20);
					uint_0[(int)num2++] = num17 - 1U;
					if (num20 == num)
					{
						this.numberArray2[(int)num15] = this.numberArray2[(int)num18];
						this.numberArray2[(int)num14] = this.numberArray2[(int)(num18 + 1U)];
						IL_3E4:
						this.Method7994();
						return num2;
					}
				}
			}
			if (this.byteArray[(int)(num19 + num20)] < this.byteArray[(int)(num4 + num20)])
			{
				this.numberArray2[(int)num15] = num11;
				num15 = num18 + 1U;
				num11 = this.numberArray2[(int)num15];
				val = num20;
			}
			else
			{
				this.numberArray2[(int)num14] = num11;
				num14 = num18;
				num11 = this.numberArray2[(int)num14];
				val2 = num20;
			}
		}
		uint[] array = this.numberArray2;
		int num21 = (int)num14;
		this.numberArray2[(int)num15] = 0U;
		array[num21] = 0;
		goto IL_3E4;
	}

	// Token: 0x06001115 RID: 4373 RVA: 0x0006B3FC File Offset: 0x000695FC
	public void Method8000(uint uint_0)
	{
		for (;;)
		{
			uint num;
			if (this.number19 + this.number8 <= this.number22)
			{
				num = this.number8;
				goto IL_3A;
			}
			num = this.number22 - this.number19;
			if (num >= this.number13)
			{
				goto IL_3A;
			}
			this.Method7994();
			IL_296:
			if ((uint_0 -= 1U) == 0U)
			{
				break;
			}
			continue;
			IL_3A:
			uint num2 = (this.number19 > this.number7) ? (this.number19 - this.number7) : 0U;
			uint num3 = this.number17 + this.number19;
			uint num8;
			if (this.flag)
			{
				uint num4 = GClass463.numberArray[(int)this.byteArray[(int)num3]] ^ (uint)this.byteArray[(int)(num3 + 1U)];
				uint num5 = num4 & 1023U;
				this.numberArray3[(int)num5] = this.number19;
				uint num6 = num4 ^ (uint)((uint)this.byteArray[(int)(num3 + 2U)] << 8);
				uint num7 = num6 & 65535U;
				this.numberArray3[(int)(1024U + num7)] = this.number19;
				num8 = ((num6 ^ GClass463.numberArray[(int)this.byteArray[(int)(num3 + 3U)]] << 5) & this.number10);
			}
			else
			{
				num8 = (uint)((int)this.byteArray[(int)num3] ^ (int)this.byteArray[(int)(num3 + 1U)] << 8);
			}
			uint num9 = this.numberArray3[(int)(this.number14 + num8)];
			this.numberArray3[(int)(this.number14 + num8)] = this.number19;
			uint num10 = (this.number6 << 1) + 1U;
			uint num11 = this.number6 << 1;
			uint val2;
			uint val = val2 = this.number12;
			uint num12 = this.number9;
			while (num9 > num2 && num12-- != 0U)
			{
				uint num13 = this.number19 - num9;
				uint num14 = ((num13 <= this.number6) ? (this.number6 - num13) : (this.number6 - num13 + this.number7)) << 1;
				uint num15 = this.number17 + num9;
				uint num16 = Math.Min(val2, val);
				if (this.byteArray[(int)(num15 + num16)] == this.byteArray[(int)(num3 + num16)])
				{
					while ((num16 += 1U) != num)
					{
						if (this.byteArray[(int)(num15 + num16)] != this.byteArray[(int)(num3 + num16)])
						{
							break;
						}
					}
					if (num16 == num)
					{
						this.numberArray2[(int)num11] = this.numberArray2[(int)num14];
						this.numberArray2[(int)num10] = this.numberArray2[(int)(num14 + 1U)];
						IL_290:
						this.Method7994();
						goto IL_296;
					}
				}
				if (this.byteArray[(int)(num15 + num16)] < this.byteArray[(int)(num3 + num16)])
				{
					this.numberArray2[(int)num11] = num9;
					num11 = num14 + 1U;
					num9 = this.numberArray2[(int)num11];
					val = num16;
				}
				else
				{
					this.numberArray2[(int)num10] = num9;
					num10 = num14;
					num9 = this.numberArray2[(int)num10];
					val2 = num16;
				}
			}
			uint[] array = this.numberArray2;
			int num17 = (int)num10;
			this.numberArray2[(int)num11] = 0U;
			array[num17] = 0;
			goto IL_290;
		}
	}

	// Token: 0x06001116 RID: 4374 RVA: 0x0006B6B8 File Offset: 0x000698B8
	private void Method8001(uint[] uint_0, uint uint_1, uint uint_2)
	{
		for (uint num = 0U; num < uint_1; num += 1U)
		{
			uint num2 = uint_0[(int)num];
			num2 = ((num2 > uint_2) ? (num2 - uint_2) : 0U);
			uint_0[(int)num] = num2;
		}
	}

	// Token: 0x06001117 RID: 4375 RVA: 0x0006B6E4 File Offset: 0x000698E4
	private void Method8002()
	{
		uint num = this.number19 - this.number7;
		this.Method8001(this.numberArray2, this.number7 * 2U, num);
		this.Method8001(this.numberArray3, this.number11, num);
		base.Method13253((int)num);
	}

	// Token: 0x06001118 RID: 4376 RVA: 0x000113D0 File Offset: 0x0000F5D0
	public void SetNumber6207_8003(uint uint_0)
	{
		this.number9 = uint_0;
	}

	// Token: 0x04000888 RID: 2184
	private uint number6;

	// Token: 0x04000889 RID: 2185
	private uint number7;

	// Token: 0x0400088A RID: 2186
	private uint number8;

	// Token: 0x0400088B RID: 2187
	private uint[] numberArray2;

	// Token: 0x0400088C RID: 2188
	private uint[] numberArray3;

	// Token: 0x0400088D RID: 2189
	private uint number9 = 255U;

	// Token: 0x0400088E RID: 2190
	private uint number10;

	// Token: 0x0400088F RID: 2191
	private uint number11;

	// Token: 0x04000890 RID: 2192
	private bool flag = true;

	// Token: 0x04000891 RID: 2193
	private uint number12;

	// Token: 0x04000892 RID: 2194
	private uint number13 = 4U;

	// Token: 0x04000893 RID: 2195
	private uint number14 = 66560U;
}
