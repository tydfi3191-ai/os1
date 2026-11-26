using System;

// Token: 0x02000344 RID: 836
public sealed class GClass457
{
	// Token: 0x060019EF RID: 6639 RVA: 0x000888F4 File Offset: 0x00086AF4
	internal GClass457(GClass456 gclass456_0, object object_0, int int_0)
	{
		this._recoveredType12495799 = gclass456_0;
		this.numberArray5 = new int[4320];
		this.byteArray2 = new byte[int_0];
		this.number6 = int_0;
		this.value2 = object_0;
		this.number10 = 0;
		this.Method7510(null);
	}

	// Token: 0x060019F0 RID: 6640 RVA: 0x00088974 File Offset: 0x00086B74
	internal int Method7507(int int_0)
	{
		int num = this._recoveredType12495799.number7;
		int num2 = this.number11;
		int num3 = ((num2 <= this.number13) ? this.number13 : this.number6) - num2;
		if (num3 > this._recoveredType12495799.number5)
		{
			num3 = this._recoveredType12495799.number5;
		}
		if (num3 != 0 && int_0 == -5)
		{
			int_0 = 0;
		}
		this._recoveredType12495799.number5 -= num3;
		this._recoveredType12495799.number9 += (long)num3;
		if (this.value2 != null)
		{
			this._recoveredType12495799.number3 = (this.number5 = GClass461.Method11313(this.number5, this.byteArray2, num2, num3));
		}
		Array.Copy(this.byteArray2, num2, this._recoveredType12495799.byteArray3, num, num3);
		num += num3;
		num2 += num3;
		if (num2 == this.number6)
		{
			num2 = 0;
			if (this.number13 == this.number6)
			{
				this.number13 = 0;
			}
			num3 = this.number13 - num2;
			if (num3 > this._recoveredType12495799.number5)
			{
				num3 = this._recoveredType12495799.number5;
			}
			if (num3 != 0 && int_0 == -5)
			{
				int_0 = 0;
			}
			this._recoveredType12495799.number5 -= num3;
			this._recoveredType12495799.number9 += (long)num3;
			if (this.value2 != null)
			{
				this._recoveredType12495799.number3 = (this.number5 = GClass461.Method11313(this.number5, this.byteArray2, num2, num3));
			}
			Array.Copy(this.byteArray2, num2, this._recoveredType12495799.byteArray3, num, num3);
			num += num3;
			num2 += num3;
		}
		this._recoveredType12495799.number7 = num;
		this.number11 = num2;
		return int_0;
	}

	// Token: 0x060019F1 RID: 6641 RVA: 0x00016816 File Offset: 0x00014A16
	internal void Method7508()
	{
		this.Method7510(null);
		this.byteArray2 = null;
		this.numberArray5 = null;
	}

	// Token: 0x060019F2 RID: 6642 RVA: 0x00088B28 File Offset: 0x00086D28
	internal int Method7509(int int_0)
	{
		int num = this._recoveredType12495799.number6;
		int num2 = this._recoveredType12495799.number4;
		int num3 = this.number3;
		int i = this.number4;
		int num4 = this.number13;
		int num5 = (num4 < this.number11) ? (this.number11 - num4 - 1) : (this.number6 - num4);
		int num10;
		int num15;
		for (;;)
		{
			switch (this.number10)
			{
			case 0:
			{
				while (i < 3)
				{
					if (num2 == 0)
					{
						goto IL_953;
					}
					int_0 = 0;
					num2--;
					num3 |= (int)(this._recoveredType12495799.byteArray2[num++] & byte.MaxValue) << i;
					i += 8;
				}
				int num6 = num3 & 7;
				this.number8 = (num6 & 1);
				switch (GClass452.Method2141(num6, 1))
				{
				case 0:
					num3 = GClass452.Method2141(num3, 3);
					i -= 3;
					num6 = (i & 7);
					num3 = GClass452.Method2141(num3, num6);
					i -= num6;
					this.number10 = 1;
					continue;
				case 1:
				{
					int[] array = new int[1];
					int[] array2 = new int[1];
					int[][] array3 = new int[1][];
					int[][] array4 = new int[1][];
					GClass464.Method12746(array, array2, array3, array4, this._recoveredType12495799);
					this._recoveredType22805807.Method12429(array[0], array2[0], array3[0], 0, array4[0], 0);
					num3 = GClass452.Method2141(num3, 3);
					i -= 3;
					this.number10 = 6;
					continue;
				}
				case 2:
					num3 = GClass452.Method2141(num3, 3);
					i -= 3;
					this.number10 = 3;
					continue;
				case 3:
					goto IL_8D4;
				default:
					continue;
				}
				break;
			}
			case 1:
			{
				while (i < 32)
				{
					if (num2 == 0)
					{
						goto IL_A1C;
					}
					int_0 = 0;
					num2--;
					num3 |= (int)(this._recoveredType12495799.byteArray2[num++] & byte.MaxValue) << i;
					i += 8;
				}
				if ((GClass452.Method2141(~num3, 16) & 65535) != (num3 & 65535))
				{
					goto Block_46;
				}
				this.number9 = (num3 & 65535);
				int num7 = 0;
				i = 0;
				num3 = num7;
				this.number10 = ((this.number9 != 0) ? 2 : ((this.number8 != 0) ? 7 : 0));
				continue;
			}
			case 2:
			{
				if (num2 == 0)
				{
					goto IL_AC8;
				}
				if (num5 == 0)
				{
					if (num4 == this.number6 && this.number11 != 0)
					{
						num4 = 0;
						num5 = ((0 < this.number11) ? (this.number11 - num4 - 1) : (this.number6 - num4));
					}
					if (num5 == 0)
					{
						this.number13 = num4;
						int_0 = this.Method7507(int_0);
						num4 = this.number13;
						num5 = ((num4 < this.number11) ? (this.number11 - num4 - 1) : (this.number6 - num4));
						if (num4 == this.number6 && this.number11 != 0)
						{
							num4 = 0;
							num5 = ((0 < this.number11) ? (this.number11 - num4 - 1) : (this.number6 - num4));
						}
						if (num5 == 0)
						{
							goto IL_A72;
						}
					}
				}
				int_0 = 0;
				int num8 = this.number9;
				if (num8 > num2)
				{
					num8 = num2;
				}
				if (num8 > num5)
				{
					num8 = num5;
				}
				Array.Copy(this._recoveredType12495799.byteArray2, num, this.byteArray2, num4, num8);
				num += num8;
				num2 -= num8;
				num4 += num8;
				num5 -= num8;
				this.number9 -= num8;
				if (this.number9 == 0)
				{
					this.number10 = ((this.number8 != 0) ? 7 : 0);
					continue;
				}
				continue;
			}
			case 3:
			{
				while (i < 14)
				{
					if (num2 == 0)
					{
						goto IL_B91;
					}
					int_0 = 0;
					num2--;
					num3 |= (int)(this._recoveredType12495799.byteArray2[num++] & byte.MaxValue) << i;
					i += 8;
				}
				int num9 = this.number12 = (num3 & 16383);
				if ((num9 & 31) <= 29 && (num9 >> 5 & 31) <= 29)
				{
					num9 = 258 + (num9 & 31) + (num9 >> 5 & 31);
					if (this.numberArray3 != null && this.numberArray3.Length >= num9)
					{
						for (int j = 0; j < num9; j++)
						{
							this.numberArray3[j] = 0;
						}
					}
					else
					{
						this.numberArray3 = new int[num9];
					}
					num3 = GClass452.Method2141(num3, 14);
					i -= 14;
					this.number7 = 0;
					this.number10 = 4;
					goto IL_409;
				}
				goto IL_B1E;
			}
			case 4:
				goto IL_409;
			case 5:
				goto IL_2D0;
			case 6:
				goto IL_55;
			case 7:
				goto IL_E4F;
			case 8:
				goto IL_EF5;
			case 9:
				goto IL_F4E;
			}
			goto Block_52;
			for (;;)
			{
				IL_2D0:
				num10 = this.number12;
				if (this.number7 >= 258 + (num10 & 31) + (num10 >> 5 & 31))
				{
					break;
				}
				num10 = this.numberArray2[0];
				while (i < num10)
				{
					if (num2 == 0)
					{
						goto IL_D7B;
					}
					int_0 = 0;
					num2--;
					num3 |= (int)(this._recoveredType12495799.byteArray2[num++] & byte.MaxValue) << i;
					i += 8;
				}
				num10 = this.numberArray5[(this.numberArray7[0] + (num3 & GClass457.numberArray6[num10])) * 3 + 1];
				int num11 = this.numberArray5[(this.numberArray7[0] + (num3 & GClass457.numberArray6[num10])) * 3 + 2];
				if (num11 < 16)
				{
					num3 = GClass452.Method2141(num3, num10);
					i -= num10;
					int[] array5 = this.numberArray3;
					int num12 = this.number7;
					this.number7 = num12 + 1;
					array5[num12] = num11;
				}
				else
				{
					int num13 = (num11 == 18) ? 7 : (num11 - 14);
					int num14 = (num11 == 18) ? 11 : 3;
					while (i < num10 + num13)
					{
						if (num2 == 0)
						{
							goto IL_D25;
						}
						int_0 = 0;
						num2--;
						num3 |= (int)(this._recoveredType12495799.byteArray2[num++] & byte.MaxValue) << i;
						i += 8;
					}
					num3 = GClass452.Method2141(num3, num10);
					i -= num10;
					num14 += (num3 & GClass457.numberArray6[num13]);
					num3 = GClass452.Method2141(num3, num13);
					i -= num13;
					num13 = this.number7;
					num10 = this.number12;
					if (num13 + num14 > 258 + (num10 & 31) + (num10 >> 5 & 31) || (num11 == 16 && num13 < 1))
					{
						goto IL_CAB;
					}
					num11 = ((num11 == 16) ? this.numberArray3[num13 - 1] : 0);
					do
					{
						this.numberArray3[num13++] = num11;
					}
					while (--num14 != 0);
					this.number7 = num13;
				}
			}
			this.numberArray7[0] = -1;
			int[] array6 = new int[]
			{
				9
			};
			int[] array7 = new int[]
			{
				6
			};
			int[] array8 = new int[1];
			int[] array9 = new int[1];
			num10 = this.number12;
			num10 = this._recoveredType23315812.Method12745(257 + (num10 & 31), 1 + (num10 >> 5 & 31), this.numberArray3, array6, array7, array8, array9, this.numberArray5, this._recoveredType12495799);
			if (num10 == 0)
			{
				this._recoveredType22805807.Method12429(array6[0], array7[0], this.numberArray5, array8[0], this.numberArray5, array9[0]);
				this.number10 = 6;
				goto IL_55;
			}
			goto IL_DD1;
			IL_409:
			while (this.number7 < 4 + GClass452.Method2141(this.number12, 10))
			{
				while (i < 3)
				{
					if (num2 == 0)
					{
						goto IL_C55;
					}
					int_0 = 0;
					num2--;
					num3 |= (int)(this._recoveredType12495799.byteArray2[num++] & byte.MaxValue) << i;
					i += 8;
				}
				int[] array10 = this.numberArray3;
				int[] array11 = GClass457.numberArray4;
				int num12 = this.number7;
				this.number7 = num12 + 1;
				array10[array11[num12]] = (num3 & 7);
				num3 = GClass452.Method2141(num3, 3);
				i -= 3;
			}
			while (this.number7 < 19)
			{
				int[] array12 = this.numberArray3;
				int[] array13 = GClass457.numberArray4;
				int num12 = this.number7;
				this.number7 = num12 + 1;
				array12[array13[num12]] = 0;
			}
			this.numberArray2[0] = 7;
			num15 = this._recoveredType23315812.Method12744(this.numberArray3, this.numberArray2, this.numberArray7, this.numberArray5, this._recoveredType12495799);
			if (num15 == 0)
			{
				this.number7 = 0;
				this.number10 = 5;
				goto IL_2D0;
			}
			goto IL_BE7;
			IL_55:
			this.number3 = num3;
			this.number4 = i;
			this._recoveredType12495799.number4 = num2;
			this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
			this._recoveredType12495799.number6 = num;
			this.number13 = num4;
			if ((int_0 = this._recoveredType22805807.Method12430(this, int_0)) != 1)
			{
				break;
			}
			int_0 = 0;
			num = this._recoveredType12495799.number6;
			num2 = this._recoveredType12495799.number4;
			num3 = this.number3;
			i = this.number4;
			num4 = this.number13;
			num5 = ((num4 < this.number11) ? (this.number11 - num4 - 1) : (this.number6 - num4));
			if (this.number8 != 0)
			{
				goto IL_E48;
			}
			this.number10 = 0;
		}
		return this.Method7507(int_0);
		Block_46:
		this.number10 = 9;
		this._recoveredType12495799.text = "invalid stored block lengths";
		int_0 = -3;
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(-3);
		Block_52:
		int_0 = -2;
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(-2);
		IL_8D4:
		num3 = GClass452.Method2141(num3, 3);
		i -= 3;
		this.number10 = 9;
		this._recoveredType12495799.text = "invalid block type";
		int_0 = -3;
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(-3);
		IL_953:
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(int_0);
		IL_A1C:
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(int_0);
		IL_A72:
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(int_0);
		IL_AC8:
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(int_0);
		IL_B1E:
		this.number10 = 9;
		this._recoveredType12495799.text = "too many length or distance symbols";
		int_0 = -3;
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(-3);
		IL_B91:
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(int_0);
		IL_BE7:
		int_0 = num15;
		if (int_0 == -3)
		{
			this.numberArray3 = null;
			this.number10 = 9;
		}
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(int_0);
		IL_C55:
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(int_0);
		IL_CAB:
		this.numberArray3 = null;
		this.number10 = 9;
		this._recoveredType12495799.text = "invalid bit length repeat";
		int_0 = -3;
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(-3);
		IL_D25:
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(int_0);
		IL_D7B:
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(int_0);
		IL_DD1:
		if (num10 == -3)
		{
			this.numberArray3 = null;
			this.number10 = 9;
		}
		int_0 = num10;
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(int_0);
		IL_E48:
		this.number10 = 7;
		IL_E4F:
		this.number13 = num4;
		int_0 = this.Method7507(int_0);
		num4 = this.number13;
		int num16 = (num4 < this.number11) ? (this.number11 - num4 - 1) : (this.number6 - num4);
		if (this.number11 != this.number13)
		{
			this.number3 = num3;
			this.number4 = i;
			this._recoveredType12495799.number4 = num2;
			this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
			this._recoveredType12495799.number6 = num;
			this.number13 = num4;
			return this.Method7507(int_0);
		}
		this.number10 = 8;
		IL_EF5:
		int_0 = 1;
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(1);
		IL_F4E:
		int_0 = -3;
		this.number3 = num3;
		this.number4 = i;
		this._recoveredType12495799.number4 = num2;
		this._recoveredType12495799.number8 += (long)(num - this._recoveredType12495799.number6);
		this._recoveredType12495799.number6 = num;
		this.number13 = num4;
		return this.Method7507(-3);
	}

	// Token: 0x060019F3 RID: 6643 RVA: 0x00089AE0 File Offset: 0x00087CE0
	internal void Method7510(long[] long_0)
	{
		if (long_0 != null)
		{
			long_0[0] = this.number5;
		}
		this.number10 = 0;
		this.number4 = 0;
		this.number3 = 0;
		this.number13 = 0;
		this.number11 = 0;
		if (this.value2 != null)
		{
			this._recoveredType12495799.number3 = (this.number5 = GClass461.Method11313(0L, null, 0, 0));
		}
	}

	// Token: 0x060019F4 RID: 6644 RVA: 0x00089B4C File Offset: 0x00087D4C
	internal void Method7511(byte[] byte_0, int int_0, int int_1)
	{
		Array.Copy(byte_0, int_0, this.byteArray2, 0, int_1);
		this.number13 = int_1;
		this.number11 = int_1;
	}

	// Token: 0x060019F5 RID: 6645 RVA: 0x0001682D File Offset: 0x00014A2D
	internal int Method7512()
	{
		if (this.number10 != 1)
		{
			return 0;
		}
		return 1;
	}

	// Token: 0x04000C31 RID: 3121
	internal GClass456 _recoveredType12495799;

	// Token: 0x04000C32 RID: 3122
	internal int[] numberArray2 = new int[1];

	// Token: 0x04000C33 RID: 3123
	internal int number3;

	// Token: 0x04000C34 RID: 3124
	internal int number4;

	// Token: 0x04000C35 RID: 3125
	internal int[] numberArray3;

	// Token: 0x04000C36 RID: 3126
	internal static readonly int[] numberArray4 = new int[]
	{
		16,
		17,
		18,
		0,
		8,
		7,
		9,
		6,
		10,
		5,
		11,
		4,
		12,
		3,
		13,
		2,
		14,
		1,
		15
	};

	// Token: 0x04000C37 RID: 3127
	internal long number5;

	// Token: 0x04000C38 RID: 3128
	internal object value2;

	// Token: 0x04000C39 RID: 3129
	internal GClass462 _recoveredType22805807 = new GClass462();

	// Token: 0x04000C3A RID: 3130
	internal int number6;

	// Token: 0x04000C3B RID: 3131
	internal int[] numberArray5;

	// Token: 0x04000C3C RID: 3132
	internal int number7;

	// Token: 0x04000C3D RID: 3133
	private static readonly int[] numberArray6 = new int[]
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

	// Token: 0x04000C3E RID: 3134
	internal GClass464 _recoveredType23315812 = new GClass464();

	// Token: 0x04000C3F RID: 3135
	internal int number8;

	// Token: 0x04000C40 RID: 3136
	internal int number9;

	// Token: 0x04000C41 RID: 3137
	internal int number10;

	// Token: 0x04000C42 RID: 3138
	internal int number11;

	// Token: 0x04000C43 RID: 3139
	internal int number12;

	// Token: 0x04000C44 RID: 3140
	internal int[] numberArray7 = new int[1];

	// Token: 0x04000C45 RID: 3141
	internal byte[] byteArray2;

	// Token: 0x04000C46 RID: 3142
	internal int number13;
}
