using System;

// Token: 0x0200034B RID: 843
public sealed class GClass462
{
	// Token: 0x06001A30 RID: 6704 RVA: 0x00006D4B File Offset: 0x00004F4B
	internal GClass462()
	{
	}

	// Token: 0x06001A31 RID: 6705 RVA: 0x0008A238 File Offset: 0x00088438
	internal int Method12428(int int_0, int int_1, int[] int_2, int int_3, int[] int_4, int int_5, GClass457 gclass457_0, GClass456 gclass456_0)
	{
		int num = gclass456_0.number6;
		int num2 = gclass456_0.number4;
		int num3 = gclass457_0.number3;
		int i = gclass457_0.number4;
		int num4 = gclass457_0.number13;
		int num5 = (num4 < gclass457_0.number11) ? (gclass457_0.number11 - num4 - 1) : (gclass457_0.number6 - num4);
		int num6 = GClass462.numberArray4[int_0];
		int num7 = GClass462.numberArray4[int_1];
		int num10;
		int num11;
		for (;;)
		{
			if (i < 20)
			{
				num2--;
				num3 |= (int)(gclass456_0.byteArray2[num++] & byte.MaxValue) << i;
				i += 8;
			}
			else
			{
				int num8 = num3 & num6;
				int num9 = (int_3 + num8) * 3;
				num10 = int_2[num9];
				if (num10 == 0)
				{
					num3 >>= int_2[num9 + 1];
					i -= int_2[num9 + 1];
					gclass457_0.byteArray2[num4++] = (byte)int_2[num9 + 2];
					num5--;
				}
				else
				{
					for (;;)
					{
						num3 >>= int_2[num9 + 1];
						i -= int_2[num9 + 1];
						if ((num10 & 16) != 0)
						{
							break;
						}
						if ((num10 & 64) != 0)
						{
							goto IL_52D;
						}
						num8 += int_2[num9 + 2];
						num8 += (num3 & GClass462.numberArray4[num10]);
						num9 = (int_3 + num8) * 3;
						num10 = int_2[num9];
						if (num10 == 0)
						{
							goto IL_3CB;
						}
					}
					num10 &= 15;
					num11 = int_2[num9 + 2] + (num3 & GClass462.numberArray4[num10]);
					num3 >>= num10;
					for (i -= num10; i < 15; i += 8)
					{
						num2--;
						num3 |= (int)(gclass456_0.byteArray2[num++] & byte.MaxValue) << i;
					}
					num8 = (num3 & num7);
					num9 = (int_5 + num8) * 3;
					num10 = int_4[num9];
					for (;;)
					{
						num3 >>= int_4[num9 + 1];
						i -= int_4[num9 + 1];
						if ((num10 & 16) != 0)
						{
							break;
						}
						if ((num10 & 64) != 0)
						{
							goto IL_442;
						}
						num8 += int_4[num9 + 2];
						num8 += (num3 & GClass462.numberArray4[num10]);
						num9 = (int_5 + num8) * 3;
						num10 = int_4[num9];
					}
					num10 &= 15;
					while (i < num10)
					{
						num2--;
						num3 |= (int)(gclass456_0.byteArray2[num++] & byte.MaxValue) << i;
						i += 8;
					}
					int num12 = int_4[num9 + 2] + (num3 & GClass462.numberArray4[num10]);
					num3 >>= num10;
					i -= num10;
					num5 -= num11;
					int num13;
					if (num4 >= num12)
					{
						num13 = num4 - num12;
						if (num4 - num13 > 0 && 2 > num4 - num13)
						{
							gclass457_0.byteArray2[num4++] = gclass457_0.byteArray2[num13++];
							gclass457_0.byteArray2[num4++] = gclass457_0.byteArray2[num13++];
							num11 -= 2;
						}
						else
						{
							Array.Copy(gclass457_0.byteArray2, num13, gclass457_0.byteArray2, num4, 2);
							num4 += 2;
							num13 += 2;
							num11 -= 2;
						}
					}
					else
					{
						num13 = num4 - num12;
						do
						{
							num13 += gclass457_0.number6;
						}
						while (num13 < 0);
						num10 = gclass457_0.number6 - num13;
						if (num11 > num10)
						{
							num11 -= num10;
							if (num4 - num13 > 0 && num10 > num4 - num13)
							{
								do
								{
									gclass457_0.byteArray2[num4++] = gclass457_0.byteArray2[num13++];
								}
								while (--num10 != 0);
							}
							else
							{
								Array.Copy(gclass457_0.byteArray2, num13, gclass457_0.byteArray2, num4, num10);
								num4 += num10;
								num13 += num10;
							}
							num13 = 0;
						}
					}
					if (num4 - num13 > 0 && num11 > num4 - num13)
					{
						do
						{
							gclass457_0.byteArray2[num4++] = gclass457_0.byteArray2[num13++];
						}
						while (--num11 != 0);
						goto IL_3FF;
					}
					Array.Copy(gclass457_0.byteArray2, num13, gclass457_0.byteArray2, num4, num11);
					num4 += num11;
					num13 += num11;
					goto IL_3FF;
					IL_3CB:
					num3 >>= int_2[num9 + 1];
					i -= int_2[num9 + 1];
					gclass457_0.byteArray2[num4++] = (byte)int_2[num9 + 2];
					num5--;
				}
				IL_3FF:
				if (num5 < 258)
				{
					break;
				}
				if (num2 < 10)
				{
					break;
				}
			}
		}
		goto IL_4BE;
		IL_442:
		gclass456_0.text = "invalid distance code";
		num11 = gclass456_0.number4 - num2;
		num11 = ((i >> 3 < num11) ? (i >> 3) : num11);
		num2 += num11;
		num -= num11;
		i -= num11 << 3;
		gclass457_0.number3 = num3;
		gclass457_0.number4 = i;
		gclass456_0.number4 = num2;
		gclass456_0.number8 += (long)(num - gclass456_0.number6);
		gclass456_0.number6 = num;
		gclass457_0.number13 = num4;
		return -3;
		IL_4BE:
		num11 = gclass456_0.number4 - num2;
		num11 = ((i >> 3 < num11) ? (i >> 3) : num11);
		num2 += num11;
		num -= num11;
		i -= num11 << 3;
		gclass457_0.number3 = num3;
		gclass457_0.number4 = i;
		gclass456_0.number4 = num2;
		gclass456_0.number8 += (long)(num - gclass456_0.number6);
		gclass456_0.number6 = num;
		gclass457_0.number13 = num4;
		return 0;
		IL_52D:
		if ((num10 & 32) != 0)
		{
			num11 = gclass456_0.number4 - num2;
			num11 = ((i >> 3 < num11) ? (i >> 3) : num11);
			num2 += num11;
			num -= num11;
			i -= num11 << 3;
			gclass457_0.number3 = num3;
			gclass457_0.number4 = i;
			gclass456_0.number4 = num2;
			gclass456_0.number8 += (long)(num - gclass456_0.number6);
			gclass456_0.number6 = num;
			gclass457_0.number13 = num4;
			return 1;
		}
		gclass456_0.text = "invalid literal/length code";
		num11 = gclass456_0.number4 - num2;
		num11 = ((i >> 3 < num11) ? (i >> 3) : num11);
		num2 += num11;
		num -= num11;
		i -= num11 << 3;
		gclass457_0.number3 = num3;
		gclass457_0.number4 = i;
		gclass456_0.number4 = num2;
		gclass456_0.number8 += (long)(num - gclass456_0.number6);
		gclass456_0.number6 = num;
		gclass457_0.number13 = num4;
		return -3;
	}

	// Token: 0x06001A32 RID: 6706 RVA: 0x00016B74 File Offset: 0x00014D74
	internal void Method12429(int int_0, int int_1, int[] int_2, int int_3, int[] int_4, int int_5)
	{
		this.number12 = 0;
		this.byteValue2 = (byte)int_0;
		this.byteValue = (byte)int_1;
		this.numberArray5 = int_2;
		this.number11 = int_3;
		this.numberArray3 = int_4;
		this.number7 = int_5;
		this.numberArray6 = null;
	}

	// Token: 0x06001A33 RID: 6707 RVA: 0x0008A864 File Offset: 0x00088A64
	internal int Method12430(GClass457 gclass457_0, int int_0)
	{
		GClass456 recoveredType = gclass457_0._recoveredType12495799;
		int num = recoveredType.number6;
		int num2 = recoveredType.number4;
		int num3 = gclass457_0.number3;
		int i = gclass457_0.number4;
		int num4 = gclass457_0.number13;
		int num5 = (num4 < gclass457_0.number11) ? (gclass457_0.number11 - num4 - 1) : (gclass457_0.number6 - num4);
		for (;;)
		{
			switch (this.number12)
			{
			case 0:
				if (num5 >= 258 && num2 >= 10)
				{
					gclass457_0.number3 = num3;
					gclass457_0.number4 = i;
					recoveredType.number4 = num2;
					recoveredType.number8 += (long)(num - recoveredType.number6);
					recoveredType.number6 = num;
					gclass457_0.number13 = num4;
					int_0 = this.Method12428((int)this.byteValue2, (int)this.byteValue, this.numberArray5, this.number11, this.numberArray3, this.number7, gclass457_0, recoveredType);
					num = recoveredType.number6;
					num2 = recoveredType.number4;
					num3 = gclass457_0.number3;
					i = gclass457_0.number4;
					num4 = gclass457_0.number13;
					num5 = ((num4 < gclass457_0.number11) ? (gclass457_0.number11 - num4 - 1) : (gclass457_0.number6 - num4));
					if (int_0 != 0)
					{
						this.number12 = ((int_0 == 1) ? 7 : 9);
						continue;
					}
				}
				this.number13 = (int)this.byteValue2;
				this.numberArray6 = this.numberArray5;
				this.number14 = this.number11;
				this.number12 = 1;
				goto IL_441;
			case 1:
				goto IL_441;
			case 2:
			{
				int num6 = this.number8;
				while (i < num6)
				{
					if (num2 == 0)
					{
						goto IL_774;
					}
					int_0 = 0;
					num2--;
					num3 |= (int)(recoveredType.byteArray2[num++] & byte.MaxValue) << i;
					i += 8;
				}
				this.number9 += (num3 & GClass462.numberArray4[num6]);
				num3 >>= num6;
				i -= num6;
				this.number13 = (int)this.byteValue;
				this.numberArray6 = this.numberArray3;
				this.number14 = this.number7;
				this.number12 = 3;
				goto IL_2D8;
			}
			case 3:
				goto IL_2D8;
			case 4:
			{
				int num7 = this.number8;
				while (i < num7)
				{
					if (num2 == 0)
					{
						goto IL_855;
					}
					int_0 = 0;
					num2--;
					num3 |= (int)(recoveredType.byteArray2[num++] & byte.MaxValue) << i;
					i += 8;
				}
				this.number6 += (num3 & GClass462.numberArray4[num7]);
				num3 >>= num7;
				i -= num7;
				this.number12 = 5;
				goto IL_13C;
			}
			case 5:
				goto IL_13C;
			case 6:
				if (num5 == 0)
				{
					if (num4 == gclass457_0.number6 && gclass457_0.number11 != 0)
					{
						num4 = 0;
						num5 = ((0 < gclass457_0.number11) ? (gclass457_0.number11 - num4 - 1) : (gclass457_0.number6 - num4));
					}
					if (num5 == 0)
					{
						gclass457_0.number13 = num4;
						int_0 = gclass457_0.Method7507(int_0);
						num4 = gclass457_0.number13;
						num5 = ((num4 < gclass457_0.number11) ? (gclass457_0.number11 - num4 - 1) : (gclass457_0.number6 - num4));
						if (num4 == gclass457_0.number6 && gclass457_0.number11 != 0)
						{
							num4 = 0;
							num5 = ((0 < gclass457_0.number11) ? (gclass457_0.number11 - num4 - 1) : (gclass457_0.number6 - num4));
						}
						if (num5 == 0)
						{
							goto IL_8DB;
						}
					}
				}
				int_0 = 0;
				gclass457_0.byteArray2[num4++] = (byte)this.number10;
				num5--;
				this.number12 = 0;
				continue;
			case 7:
				goto IL_91E;
			case 8:
				goto IL_9C3;
			case 9:
				goto IL_A09;
			}
			break;
			IL_13C:
			int j;
			for (j = num4 - this.number6; j < 0; j += gclass457_0.number6)
			{
			}
			while (this.number9 != 0)
			{
				if (num5 == 0)
				{
					if (num4 == gclass457_0.number6 && gclass457_0.number11 != 0)
					{
						num4 = 0;
						num5 = ((0 < gclass457_0.number11) ? (gclass457_0.number11 - num4 - 1) : (gclass457_0.number6 - num4));
					}
					if (num5 == 0)
					{
						gclass457_0.number13 = num4;
						int_0 = gclass457_0.Method7507(int_0);
						num4 = gclass457_0.number13;
						num5 = ((num4 < gclass457_0.number11) ? (gclass457_0.number11 - num4 - 1) : (gclass457_0.number6 - num4));
						if (num4 == gclass457_0.number6 && gclass457_0.number11 != 0)
						{
							num4 = 0;
							num5 = ((0 < gclass457_0.number11) ? (gclass457_0.number11 - num4 - 1) : (gclass457_0.number6 - num4));
						}
						if (num5 == 0)
						{
							goto IL_898;
						}
					}
				}
				gclass457_0.byteArray2[num4++] = gclass457_0.byteArray2[j++];
				num5--;
				if (j == gclass457_0.number6)
				{
					j = 0;
				}
				this.number9--;
			}
			this.number12 = 0;
			continue;
			IL_2D8:
			int num8 = this.number13;
			while (i < num8)
			{
				if (num2 == 0)
				{
					goto IL_812;
				}
				int_0 = 0;
				num2--;
				num3 |= (int)(recoveredType.byteArray2[num++] & byte.MaxValue) << i;
				i += 8;
			}
			int num9 = (this.number14 + (num3 & GClass462.numberArray4[num8])) * 3;
			num3 >>= this.numberArray6[num9 + 1];
			i -= this.numberArray6[num9 + 1];
			int num10 = this.numberArray6[num9];
			if ((num10 & 16) != 0)
			{
				this.number8 = (num10 & 15);
				this.number6 = this.numberArray6[num9 + 2];
				this.number12 = 4;
				continue;
			}
			if ((num10 & 64) == 0)
			{
				this.number13 = num10;
				this.number14 = num9 / 3 + this.numberArray6[num9 + 2];
				continue;
			}
			goto IL_7B7;
			IL_441:
			int num11 = this.number13;
			while (i < num11)
			{
				if (num2 == 0)
				{
					goto IL_731;
				}
				int_0 = 0;
				num2--;
				num3 |= (int)(recoveredType.byteArray2[num++] & byte.MaxValue) << i;
				i += 8;
			}
			int num12 = (this.number14 + (num3 & GClass462.numberArray4[num11])) * 3;
			num3 = GClass452.Method2141(num3, this.numberArray6[num12 + 1]);
			i -= this.numberArray6[num12 + 1];
			int num13 = this.numberArray6[num12];
			if (num13 == 0)
			{
				this.number10 = this.numberArray6[num12 + 2];
				this.number12 = 6;
			}
			else if ((num13 & 16) != 0)
			{
				this.number8 = (num13 & 15);
				this.number9 = this.numberArray6[num12 + 2];
				this.number12 = 2;
			}
			else if ((num13 & 64) == 0)
			{
				this.number13 = num13;
				this.number14 = num12 / 3 + this.numberArray6[num12 + 2];
			}
			else
			{
				if ((num13 & 32) == 0)
				{
					goto IL_6D6;
				}
				this.number12 = 7;
			}
		}
		int_0 = -2;
		gclass457_0.number3 = num3;
		gclass457_0.number4 = i;
		recoveredType.number4 = num2;
		recoveredType.number8 += (long)(num - recoveredType.number6);
		recoveredType.number6 = num;
		gclass457_0.number13 = num4;
		return gclass457_0.Method7507(-2);
		IL_6D6:
		this.number12 = 9;
		recoveredType.text = "invalid literal/length code";
		int_0 = -3;
		gclass457_0.number3 = num3;
		gclass457_0.number4 = i;
		recoveredType.number4 = num2;
		recoveredType.number8 += (long)(num - recoveredType.number6);
		recoveredType.number6 = num;
		gclass457_0.number13 = num4;
		return gclass457_0.Method7507(-3);
		IL_731:
		gclass457_0.number3 = num3;
		gclass457_0.number4 = i;
		recoveredType.number4 = num2;
		recoveredType.number8 += (long)(num - recoveredType.number6);
		recoveredType.number6 = num;
		gclass457_0.number13 = num4;
		return gclass457_0.Method7507(int_0);
		IL_774:
		gclass457_0.number3 = num3;
		gclass457_0.number4 = i;
		recoveredType.number4 = num2;
		recoveredType.number8 += (long)(num - recoveredType.number6);
		recoveredType.number6 = num;
		gclass457_0.number13 = num4;
		return gclass457_0.Method7507(int_0);
		IL_7B7:
		this.number12 = 9;
		recoveredType.text = "invalid distance code";
		int_0 = -3;
		gclass457_0.number3 = num3;
		gclass457_0.number4 = i;
		recoveredType.number4 = num2;
		recoveredType.number8 += (long)(num - recoveredType.number6);
		recoveredType.number6 = num;
		gclass457_0.number13 = num4;
		return gclass457_0.Method7507(-3);
		IL_812:
		gclass457_0.number3 = num3;
		gclass457_0.number4 = i;
		recoveredType.number4 = num2;
		recoveredType.number8 += (long)(num - recoveredType.number6);
		recoveredType.number6 = num;
		gclass457_0.number13 = num4;
		return gclass457_0.Method7507(int_0);
		IL_855:
		gclass457_0.number3 = num3;
		gclass457_0.number4 = i;
		recoveredType.number4 = num2;
		recoveredType.number8 += (long)(num - recoveredType.number6);
		recoveredType.number6 = num;
		gclass457_0.number13 = num4;
		return gclass457_0.Method7507(int_0);
		IL_898:
		gclass457_0.number3 = num3;
		gclass457_0.number4 = i;
		recoveredType.number4 = num2;
		recoveredType.number8 += (long)(num - recoveredType.number6);
		recoveredType.number6 = num;
		gclass457_0.number13 = num4;
		return gclass457_0.Method7507(int_0);
		IL_8DB:
		gclass457_0.number3 = num3;
		gclass457_0.number4 = i;
		recoveredType.number4 = num2;
		recoveredType.number8 += (long)(num - recoveredType.number6);
		recoveredType.number6 = num;
		gclass457_0.number13 = num4;
		return gclass457_0.Method7507(int_0);
		IL_91E:
		if (i > 7)
		{
			i -= 8;
			num2++;
			num--;
		}
		gclass457_0.number13 = num4;
		int_0 = gclass457_0.Method7507(int_0);
		num4 = gclass457_0.number13;
		int num14 = (num4 < gclass457_0.number11) ? (gclass457_0.number11 - num4 - 1) : (gclass457_0.number6 - num4);
		if (gclass457_0.number11 != gclass457_0.number13)
		{
			gclass457_0.number3 = num3;
			gclass457_0.number4 = i;
			recoveredType.number4 = num2;
			recoveredType.number8 += (long)(num - recoveredType.number6);
			recoveredType.number6 = num;
			gclass457_0.number13 = num4;
			return gclass457_0.Method7507(int_0);
		}
		this.number12 = 8;
		IL_9C3:
		int_0 = 1;
		gclass457_0.number3 = num3;
		gclass457_0.number4 = i;
		recoveredType.number4 = num2;
		recoveredType.number8 += (long)(num - recoveredType.number6);
		recoveredType.number6 = num;
		gclass457_0.number13 = num4;
		return gclass457_0.Method7507(1);
		IL_A09:
		int_0 = -3;
		gclass457_0.number3 = num3;
		gclass457_0.number4 = i;
		recoveredType.number4 = num2;
		recoveredType.number8 += (long)(num - recoveredType.number6);
		recoveredType.number6 = num;
		gclass457_0.number13 = num4;
		return gclass457_0.Method7507(-3);
	}

	// Token: 0x04000C62 RID: 3170
	internal byte byteValue;

	// Token: 0x04000C63 RID: 3171
	internal int number6;

	// Token: 0x04000C64 RID: 3172
	internal int[] numberArray3;

	// Token: 0x04000C65 RID: 3173
	internal int number7;

	// Token: 0x04000C66 RID: 3174
	internal int number8;

	// Token: 0x04000C67 RID: 3175
	private static readonly int[] numberArray4 = new int[]
	{
		0,
		1,
		3,
		7,
		15,
		31,
		63,
		127,
		255,
		511,
		1023,
		2047,
		4095,
		8191,
		16383,
		32767,
		65535
	};

	// Token: 0x04000C68 RID: 3176
	internal byte byteValue2;

	// Token: 0x04000C69 RID: 3177
	internal int number9;

	// Token: 0x04000C6A RID: 3178
	internal int number10;

	// Token: 0x04000C6B RID: 3179
	internal int[] numberArray5;

	// Token: 0x04000C6C RID: 3180
	internal int number11;

	// Token: 0x04000C6D RID: 3181
	internal int number12;

	// Token: 0x04000C6E RID: 3182
	internal int number13;

	// Token: 0x04000C6F RID: 3183
	internal int[] numberArray6;

	// Token: 0x04000C70 RID: 3184
	internal int number14;
}
