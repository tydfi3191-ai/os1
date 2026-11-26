using System;

// Token: 0x020002ED RID: 749
public sealed class GClass419
{
	// Token: 0x06001671 RID: 5745 RVA: 0x000783CC File Offset: 0x000765CC
	public bool Method4016(GClass439 gclass439_0)
	{
		for (;;)
		{
			switch (this.number2)
			{
			case 0:
				this.number3 = gclass439_0.Method12418(5);
				if (this.number3 >= 0)
				{
					this.number3 += 257;
					gclass439_0.Method12419(5);
					this.number2 = 1;
					goto IL_1FD;
				}
				return false;
			case 1:
				goto IL_1FD;
			case 2:
				goto IL_1AF;
			case 3:
				goto IL_176;
			case 4:
				break;
			case 5:
				goto IL_2A;
			default:
				continue;
			}
			IL_F0:
			int num;
			while (((num = this._recoveredType17543107.Method9754(gclass439_0)) & -16) == 0)
			{
				byte[] array = this.byteArray2;
				int num2 = this.number8;
				this.number8 = num2 + 1;
				array[num2] = (this.byteValue = (byte)num);
				if (this.number8 == this.number6)
				{
					return true;
				}
			}
			if (num >= 0)
			{
				if (num >= 17)
				{
					this.byteValue = 0;
				}
				else if (this.number8 == 0)
				{
					goto IL_2A6;
				}
				this.number7 = num - 16;
				this.number2 = 5;
				goto IL_2A;
			}
			return false;
			IL_176:
			while (this.number8 < this.number5)
			{
				int num3 = gclass439_0.Method12418(3);
				if (num3 < 0)
				{
					return false;
				}
				gclass439_0.Method12419(3);
				this.byteArray[GClass419.numberArray3[this.number8]] = (byte)num3;
				this.number8++;
			}
			this._recoveredType17543107 = new GClass428(this.byteArray);
			this.byteArray = null;
			this.number8 = 0;
			this.number2 = 4;
			goto IL_F0;
			IL_2A:
			int int_ = GClass419.numberArray2[this.number7];
			int num4 = gclass439_0.Method12418(int_);
			if (num4 < 0)
			{
				return false;
			}
			gclass439_0.Method12419(int_);
			num4 += GClass419.numberArray[this.number7];
			if (this.number8 + num4 > this.number6)
			{
				break;
			}
			while (num4-- > 0)
			{
				byte[] array2 = this.byteArray2;
				int num5 = this.number8;
				this.number8 = num5 + 1;
				array2[num5] = this.byteValue;
			}
			if (this.number8 != this.number6)
			{
				this.number2 = 4;
				continue;
			}
			return true;
			IL_1AF:
			this.number5 = gclass439_0.Method12418(4);
			if (this.number5 >= 0)
			{
				this.number5 += 4;
				gclass439_0.Method12419(4);
				this.byteArray = new byte[19];
				this.number8 = 0;
				this.number2 = 3;
				goto IL_176;
			}
			return false;
			IL_1FD:
			this.number4 = gclass439_0.Method12418(5);
			if (this.number4 >= 0)
			{
				this.number4++;
				gclass439_0.Method12419(5);
				this.number6 = this.number3 + this.number4;
				this.byteArray2 = new byte[this.number6];
				this.number2 = 2;
				goto IL_1AF;
			}
			return false;
		}
		throw new GException12();
		IL_2A6:
		throw new GException12();
	}

	// Token: 0x06001672 RID: 5746 RVA: 0x00078690 File Offset: 0x00076890
	public GClass428 Method4017()
	{
		byte[] array = new byte[this.number3];
		Array.Copy(this.byteArray2, 0, array, 0, this.number3);
		return new GClass428(array);
	}

	// Token: 0x06001673 RID: 5747 RVA: 0x000786C4 File Offset: 0x000768C4
	public GClass428 Method4018()
	{
		byte[] array = new byte[this.number4];
		Array.Copy(this.byteArray2, this.number3, array, 0, this.number4);
		return new GClass428(array);
	}

	// Token: 0x04000A83 RID: 2691
	private static readonly int[] numberArray = new int[]
	{
		3,
		3,
		11
	};

	// Token: 0x04000A84 RID: 2692
	private static readonly int[] numberArray2 = new int[]
	{
		2,
		3,
		7
	};

	// Token: 0x04000A85 RID: 2693
	private static readonly int[] numberArray3 = new int[]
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

	// Token: 0x04000A86 RID: 2694
	private byte[] byteArray;

	// Token: 0x04000A87 RID: 2695
	private byte[] byteArray2;

	// Token: 0x04000A88 RID: 2696
	private GClass428 _recoveredType17543107;

	// Token: 0x04000A89 RID: 2697
	private int number2;

	// Token: 0x04000A8A RID: 2698
	private int number3;

	// Token: 0x04000A8B RID: 2699
	private int number4;

	// Token: 0x04000A8C RID: 2700
	private int number5;

	// Token: 0x04000A8D RID: 2701
	private int number6;

	// Token: 0x04000A8E RID: 2702
	private int number7;

	// Token: 0x04000A8F RID: 2703
	private byte byteValue;

	// Token: 0x04000A90 RID: 2704
	private int number8;
}
