using System;
using System.Runtime.InteropServices;

// Token: 0x02000327 RID: 807
[ComVisible(false)]
public sealed class GClass459 : GClass458
{
	// Token: 0x0600187A RID: 6266 RVA: 0x000801B4 File Offset: 0x0007E3B4
	public GClass459(GClass432 gclass432_0)
	{
		this._recoveredType222010276 = gclass432_0;
		this._recoveredType231610277 = new GClass441(gclass432_0);
		this._recoveredType162210278 = new GClass427();
		this.byteArray2 = new byte[65536];
		this.int16Array = new short[32768];
		this.int16Array2 = new short[32768];
		this.number8 = 1;
		this.number7 = 1;
	}

	// Token: 0x0600187B RID: 6267 RVA: 0x00080224 File Offset: 0x0007E424
	public bool Method13203(bool bool_0, bool bool_1)
	{
		for (;;)
		{
			this.Method13214();
			bool bool_2 = bool_0 && this.number16 == this.number17;
			bool flag;
			switch (this.number14)
			{
			case 0:
				flag = this.Method13219(bool_2, bool_1);
				goto IL_45;
			case 1:
				flag = this.Method13220(bool_2, bool_1);
				goto IL_45;
			case 2:
				flag = this.Method13221(bool_2, bool_1);
				goto IL_45;
			}
			break;
			IL_45:
			bool flag2 = flag;
			if (!this._recoveredType222010276.Method10324() || !flag2)
			{
				return flag2;
			}
		}
		throw new InvalidOperationException("unknown compressionFunction");
	}

	// Token: 0x0600187C RID: 6268 RVA: 0x000802A8 File Offset: 0x0007E4A8
	public void Method13204(byte[] byte_0, int int_0, int int_1)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException("#=zpMJwVYM=");
		}
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zJ_sgkP4=");
		}
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=");
		}
		if (this.number16 < this.number17)
		{
			throw new InvalidOperationException("Old input was not completely processed");
		}
		int num = int_0 + int_1;
		if (int_0 > num || num > byte_0.Length)
		{
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=");
		}
		this.byteArray3 = byte_0;
		this.number16 = int_0;
		this.number17 = num;
	}

	// Token: 0x0600187D RID: 6269 RVA: 0x0001589F File Offset: 0x00013A9F
	public bool Method13205()
	{
		return this.number17 == this.number16;
	}

	// Token: 0x0600187E RID: 6270 RVA: 0x00080328 File Offset: 0x0007E528
	public void Method13206(byte[] byte_0, int int_0, int int_1)
	{
		this._recoveredType162210278.Method90912(byte_0, int_0, int_1);
		if (int_1 >= 3)
		{
			if (int_1 > 32506)
			{
				int_0 += int_1 - 32506;
				int_1 = 32506;
			}
			Array.Copy(byte_0, int_0, this.byteArray2, this.number8, int_1);
			this.SetNumber10256_13215();
			int_1--;
			while (--int_1 > 0)
			{
				this.Method13216();
				this.number8++;
			}
			this.number8 += 2;
			this.number7 = this.number8;
		}
	}

	// Token: 0x0600187F RID: 6271 RVA: 0x000803BC File Offset: 0x0007E5BC
	public void Method13207()
	{
		this._recoveredType231610277.Method12669();
		this._recoveredType162210278.SetNumber7041_9090();
		this.number8 = 1;
		this.number7 = 1;
		this.number9 = 0;
		this.number15 = 0L;
		this.flag5 = false;
		this.number6 = 2;
		for (int i = 0; i < 32768; i++)
		{
			this.int16Array[i] = 0;
		}
		for (int j = 0; j < 32768; j++)
		{
			this.int16Array2[j] = 0;
		}
	}

	// Token: 0x06001880 RID: 6272 RVA: 0x000158AF File Offset: 0x00013AAF
	public void Method13208()
	{
		this._recoveredType162210278.SetNumber7041_9090();
	}

	// Token: 0x06001881 RID: 6273 RVA: 0x000158BC File Offset: 0x00013ABC
	public int Method13209()
	{
		return (int)this._recoveredType162210278.GetNumber7041_9089();
	}

	// Token: 0x06001882 RID: 6274 RVA: 0x000158CA File Offset: 0x00013ACA
	public long GetNumber10273_13210()
	{
		return this.number15;
	}

	// Token: 0x06001883 RID: 6275 RVA: 0x000158D2 File Offset: 0x00013AD2
	public GEnum78 GetRecoveredType139910266_13211()
	{
		return this._recoveredType139910266;
	}

	// Token: 0x06001884 RID: 6276 RVA: 0x000158DA File Offset: 0x00013ADA
	public void SetRecoveredType139910266_13212(GEnum78 genum78_0)
	{
		this._recoveredType139910266 = genum78_0;
	}

	// Token: 0x06001885 RID: 6277 RVA: 0x00080444 File Offset: 0x0007E644
	public void Method13213(int int_0)
	{
		if (int_0 < 0 || int_0 > 9)
		{
			throw new ArgumentOutOfRangeException("#=zsQQ_ZcE=");
		}
		this.number13 = GClass458.numberArray[int_0];
		this.number11 = GClass458.numberArray2[int_0];
		this.number12 = GClass458.numberArray3[int_0];
		this.number10 = GClass458.numberArray4[int_0];
		if (GClass458.numberArray5[int_0] == this.number14)
		{
			return;
		}
		switch (this.number14)
		{
		case 0:
			if (this.number8 > this.number7)
			{
				this._recoveredType231610277.Method12672(this.byteArray2, this.number7, this.number8 - this.number7, false);
				this.number7 = this.number8;
			}
			this.SetNumber10256_13215();
			break;
		case 1:
			if (this.number8 > this.number7)
			{
				this._recoveredType231610277.Method12673(this.byteArray2, this.number7, this.number8 - this.number7, false);
				this.number7 = this.number8;
			}
			break;
		case 2:
			if (this.flag5)
			{
				this._recoveredType231610277.Method12675((int)(this.byteArray2[this.number8 - 1] & byte.MaxValue));
			}
			if (this.number8 > this.number7)
			{
				this._recoveredType231610277.Method12673(this.byteArray2, this.number7, this.number8 - this.number7, false);
				this.number7 = this.number8;
			}
			this.flag5 = false;
			this.number6 = 2;
			break;
		}
		this.number14 = GClass458.numberArray5[int_0];
	}

	// Token: 0x06001886 RID: 6278 RVA: 0x000805E4 File Offset: 0x0007E7E4
	public void Method13214()
	{
		if (this.number8 >= 65274)
		{
			this.Method13217();
		}
		while (this.number9 < 262 && this.number16 < this.number17)
		{
			int num = 65536 - this.number9 - this.number8;
			if (num > this.number17 - this.number16)
			{
				num = this.number17 - this.number16;
			}
			Array.Copy(this.byteArray3, this.number16, this.byteArray2, this.number8 + this.number9, num);
			this._recoveredType162210278.Method90912(this.byteArray3, this.number16, num);
			this.number16 += num;
			this.number15 += (long)num;
			this.number9 += num;
		}
		if (this.number9 >= 3)
		{
			this.SetNumber10256_13215();
		}
	}

	// Token: 0x06001887 RID: 6279 RVA: 0x000158E3 File Offset: 0x00013AE3
	private void SetNumber10256_13215()
	{
		this.number4 = ((int)this.byteArray2[this.number8] << 5 ^ (int)this.byteArray2[this.number8 + 1]);
	}

	// Token: 0x06001888 RID: 6280 RVA: 0x000806D8 File Offset: 0x0007E8D8
	private int Method13216()
	{
		int num = (this.number4 << 5 ^ (int)this.byteArray2[this.number8 + 2]) & 32767;
		int num2 = (int)(this.int16Array2[this.number8 & 32767] = this.int16Array[num]);
		this.int16Array[num] = (short)this.number8;
		this.number4 = num;
		return num2 & 65535;
	}

	// Token: 0x06001889 RID: 6281 RVA: 0x00080740 File Offset: 0x0007E940
	private void Method13217()
	{
		Array.Copy(this.byteArray2, 32768, this.byteArray2, 0, 32768);
		this.number5 -= 32768;
		this.number8 -= 32768;
		this.number7 -= 32768;
		for (int i = 0; i < 32768; i++)
		{
			int num = (int)this.int16Array[i] & 65535;
			this.int16Array[i] = (short)((num >= 32768) ? (num - 32768) : 0);
		}
		for (int j = 0; j < 32768; j++)
		{
			int num2 = (int)this.int16Array2[j] & 65535;
			this.int16Array2[j] = (short)((num2 >= 32768) ? (num2 - 32768) : 0);
		}
	}

	// Token: 0x0600188A RID: 6282 RVA: 0x00080814 File Offset: 0x0007EA14
	private bool Method13218(int int_0)
	{
		int num = this.number10;
		int num2 = this.number12;
		short[] array = this.int16Array2;
		int num3 = this.number8;
		int num4 = this.number8 + this.number6;
		int num5 = Math.Max(this.number6, 2);
		int num6 = Math.Max(this.number8 - 32506, 0);
		int num7 = this.number8 + 258 - 1;
		byte b = this.byteArray2[num4 - 1];
		byte b2 = this.byteArray2[num4];
		if (num5 >= this.number13)
		{
			num >>= 2;
		}
		if (num2 > this.number9)
		{
			num2 = this.number9;
		}
		do
		{
			if (this.byteArray2[int_0 + num5] == b2 && this.byteArray2[int_0 + num5 - 1] == b && this.byteArray2[int_0] == this.byteArray2[num3] && this.byteArray2[int_0 + 1] == this.byteArray2[num3 + 1])
			{
				int num8 = int_0 + 2;
				num3 += 2;
				while (this.byteArray2[++num3] == this.byteArray2[++num8] && this.byteArray2[++num3] == this.byteArray2[++num8] && this.byteArray2[++num3] == this.byteArray2[++num8] && this.byteArray2[++num3] == this.byteArray2[++num8] && this.byteArray2[++num3] == this.byteArray2[++num8] && this.byteArray2[++num3] == this.byteArray2[++num8] && this.byteArray2[++num3] == this.byteArray2[++num8] && this.byteArray2[++num3] == this.byteArray2[++num8] && num3 < num7)
				{
				}
				if (num3 > num4)
				{
					this.number5 = int_0;
					num4 = num3;
					num5 = num3 - this.number8;
					if (num5 >= num2)
					{
						break;
					}
					b = this.byteArray2[num4 - 1];
					b2 = this.byteArray2[num4];
				}
				num3 = this.number8;
			}
			if ((int_0 = ((int)array[int_0 & 32767] & 65535)) <= num6)
			{
				break;
			}
		}
		while (--num != 0);
		this.number6 = Math.Min(num5, this.number9);
		return this.number6 >= 3;
	}

	// Token: 0x0600188B RID: 6283 RVA: 0x00080A98 File Offset: 0x0007EC98
	private bool Method13219(bool bool_0, bool bool_1)
	{
		if (!bool_0 && this.number9 == 0)
		{
			return false;
		}
		this.number8 += this.number9;
		this.number9 = 0;
		int num = this.number8 - this.number7;
		if (num >= GClass458.number3 || (this.number7 < 32768 && num >= 32506) || bool_0)
		{
			bool flag = bool_1;
			if (num > GClass458.number3)
			{
				num = GClass458.number3;
				flag = false;
			}
			this._recoveredType231610277.Method12672(this.byteArray2, this.number7, num, flag);
			this.number7 += num;
			return !flag;
		}
		return true;
	}

	// Token: 0x0600188C RID: 6284 RVA: 0x00080B44 File Offset: 0x0007ED44
	private bool Method13220(bool bool_0, bool bool_1)
	{
		if (this.number9 < 262 && !bool_0)
		{
			return false;
		}
		while (this.number9 >= 262 || bool_0)
		{
			if (this.number9 == 0)
			{
				this._recoveredType231610277.Method12673(this.byteArray2, this.number7, this.number8 - this.number7, bool_1);
				this.number7 = this.number8;
				return false;
			}
			if (this.number8 > 65274)
			{
				this.Method13217();
			}
			int num;
			if (this.number9 >= 3 && (num = this.Method13216()) != 0 && this._recoveredType139910266 != (GEnum78)2 && this.number8 - num <= 32506 && this.Method13218(num))
			{
				bool flag = this._recoveredType231610277.Method12676(this.number8 - this.number5, this.number6);
				this.number9 -= this.number6;
				if (this.number6 <= this.number11 && this.number9 >= 3)
				{
					for (;;)
					{
						int num2 = this.number6 - 1;
						this.number6 = num2;
						if (num2 <= 0)
						{
							break;
						}
						this.number8++;
						this.Method13216();
					}
					this.number8++;
				}
				else
				{
					this.number8 += this.number6;
					if (this.number9 >= 2)
					{
						this.SetNumber10256_13215();
					}
				}
				this.number6 = 2;
				if (!flag)
				{
					continue;
				}
			}
			else
			{
				this._recoveredType231610277.Method12675((int)(this.byteArray2[this.number8] & byte.MaxValue));
				this.number8++;
				this.number9--;
			}
			if (this._recoveredType231610277.Method12674())
			{
				bool flag2 = bool_1 && this.number9 == 0;
				this._recoveredType231610277.Method12673(this.byteArray2, this.number7, this.number8 - this.number7, flag2);
				this.number7 = this.number8;
				return !flag2;
			}
		}
		return true;
	}

	// Token: 0x0600188D RID: 6285 RVA: 0x00080D58 File Offset: 0x0007EF58
	private bool Method13221(bool bool_0, bool bool_1)
	{
		if (this.number9 < 262 && !bool_0)
		{
			return false;
		}
		while (this.number9 >= 262 || bool_0)
		{
			if (this.number9 == 0)
			{
				if (this.flag5)
				{
					this._recoveredType231610277.Method12675((int)(this.byteArray2[this.number8 - 1] & byte.MaxValue));
				}
				this.flag5 = false;
				this._recoveredType231610277.Method12673(this.byteArray2, this.number7, this.number8 - this.number7, bool_1);
				this.number7 = this.number8;
				return false;
			}
			if (this.number8 >= 65274)
			{
				this.Method13217();
			}
			int num = this.number5;
			int num2 = this.number6;
			if (this.number9 >= 3)
			{
				int num3 = this.Method13216();
				if (this._recoveredType139910266 != (GEnum78)2 && num3 != 0 && this.number8 - num3 <= 32506 && this.Method13218(num3) && this.number6 <= 5 && (this._recoveredType139910266 == (GEnum78)1 || (this.number6 == 3 && this.number8 - this.number5 > 4096)))
				{
					this.number6 = 2;
				}
			}
			if (num2 >= 3 && this.number6 <= num2)
			{
				this._recoveredType231610277.Method12676(this.number8 - 1 - num, num2);
				num2 -= 2;
				do
				{
					this.number8++;
					this.number9--;
					if (this.number9 >= 3)
					{
						this.Method13216();
					}
				}
				while (--num2 > 0);
				this.number8++;
				this.number9--;
				this.flag5 = false;
				this.number6 = 2;
			}
			else
			{
				if (this.flag5)
				{
					this._recoveredType231610277.Method12675((int)(this.byteArray2[this.number8 - 1] & byte.MaxValue));
				}
				this.flag5 = true;
				this.number8++;
				this.number9--;
			}
			if (this._recoveredType231610277.Method12674())
			{
				int num4 = this.number8 - this.number7;
				if (this.flag5)
				{
					num4--;
				}
				bool flag = bool_1 && this.number9 == 0 && !this.flag5;
				this._recoveredType231610277.Method12673(this.byteArray2, this.number7, num4, flag);
				this.number7 += num4;
				return !flag;
			}
		}
		return true;
	}

	// Token: 0x04000B6E RID: 2926
	private int number4;

	// Token: 0x04000B6F RID: 2927
	private short[] int16Array;

	// Token: 0x04000B70 RID: 2928
	private short[] int16Array2;

	// Token: 0x04000B71 RID: 2929
	private int number5;

	// Token: 0x04000B72 RID: 2930
	private int number6;

	// Token: 0x04000B73 RID: 2931
	private bool flag5;

	// Token: 0x04000B74 RID: 2932
	private int number7;

	// Token: 0x04000B75 RID: 2933
	private int number8;

	// Token: 0x04000B76 RID: 2934
	private int number9;

	// Token: 0x04000B77 RID: 2935
	private byte[] byteArray2;

	// Token: 0x04000B78 RID: 2936
	private GEnum78 _recoveredType139910266;

	// Token: 0x04000B79 RID: 2937
	private int number10;

	// Token: 0x04000B7A RID: 2938
	private int number11;

	// Token: 0x04000B7B RID: 2939
	private int number12;

	// Token: 0x04000B7C RID: 2940
	private int number13;

	// Token: 0x04000B7D RID: 2941
	private int number14;

	// Token: 0x04000B7E RID: 2942
	private byte[] byteArray3;

	// Token: 0x04000B7F RID: 2943
	private long number15;

	// Token: 0x04000B80 RID: 2944
	private int number16;

	// Token: 0x04000B81 RID: 2945
	private int number17;

	// Token: 0x04000B82 RID: 2946
	private GClass432 _recoveredType222010276;

	// Token: 0x04000B83 RID: 2947
	private GClass441 _recoveredType231610277;

	// Token: 0x04000B84 RID: 2948
	private GClass427 _recoveredType162210278;
}
