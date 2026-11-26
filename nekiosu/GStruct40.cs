using System;

// Token: 0x02000209 RID: 521
[GAttribute18(1)]
[GAttribute17(0)]
public struct GStruct40
{
	// Token: 0x06001072 RID: 4210 RVA: 0x00010D84 File Offset: 0x0000EF84
	public bool Method1646(char[] char_0, int int_0, int int_1)
	{
		this.charArray2 = char_0;
		this.number12 = int_0 + int_1;
		return this.Method1647(int_0) && this.Method1653(GStruct40.number17 + int_0, 'T') && this.Method1648(GStruct40.number18 + int_0);
	}

	// Token: 0x06001073 RID: 4211 RVA: 0x00066C3C File Offset: 0x00064E3C
	private bool Method1647(int int_0)
	{
		return this.Method1651(int_0, out this.number3) && 1 <= this.number3 && this.Method1653(int_0 + GStruct40.number13, '-') && this.Method1652(int_0 + GStruct40.number14, out this.number4) && 1 <= this.number4 && this.number4 <= 12 && this.Method1653(int_0 + GStruct40.number15, '-') && this.Method1652(int_0 + GStruct40.number16, out this.number5) && 1 <= this.number5 && this.number5 <= DateTime.DaysInMonth(this.number3, this.number4);
	}

	// Token: 0x06001074 RID: 4212 RVA: 0x00010DC2 File Offset: 0x0000EFC2
	private bool Method1648(int int_0)
	{
		return this.Method1649(ref int_0) && this.Method1650(int_0);
	}

	// Token: 0x06001075 RID: 4213 RVA: 0x00066CF0 File Offset: 0x00064EF0
	private bool Method1649(ref int int_0)
	{
		if (this.Method1652(int_0, out this.number6) && this.number6 <= 24 && this.Method1653(int_0 + GStruct40.number19, ':') && this.Method1652(int_0 + GStruct40.number20, out this.number7) && this.number7 < 60 && this.Method1653(int_0 + GStruct40.number21, ':') && this.Method1652(int_0 + GStruct40.number22, out this.number8) && this.number8 < 60 && (this.number6 != 24 || (this.number7 == 0 && this.number8 == 0)))
		{
			int_0 += GStruct40.number23;
			if (this.Method1653(int_0, '.'))
			{
				this.number9 = 0;
				int num = 0;
				for (;;)
				{
					int num2 = int_0 + 1;
					int_0 = num2;
					if (num2 >= this.number12 || num >= 7)
					{
						break;
					}
					int num3 = (int)(this.charArray2[int_0] - '0');
					if (num3 < 0 || num3 > 9)
					{
						break;
					}
					this.number9 = this.number9 * 10 + num3;
					num++;
				}
				if (num < 7)
				{
					if (num == 0)
					{
						return false;
					}
					this.number9 *= GStruct40.numberArray[7 - num];
				}
				if (this.number6 == 24 && this.number9 != 0)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06001076 RID: 4214 RVA: 0x00066E4C File Offset: 0x0006504C
	private bool Method1650(int int_0)
	{
		if (int_0 < this.number12)
		{
			char c = this.charArray2[int_0];
			if (c != 'Z')
			{
				if (c != 'z')
				{
					if (int_0 + 2 < this.number12 && this.Method1652(int_0 + GStruct40.number24, out this.number10) && this.number10 <= 99)
					{
						if (c != '+')
						{
							if (c == '-')
							{
								this._recoveredType18661110 = (GEnum97)2;
								int_0 += GStruct40.number25;
							}
						}
						else
						{
							this._recoveredType18661110 = (GEnum97)3;
							int_0 += GStruct40.number25;
						}
					}
					if (int_0 >= this.number12)
					{
						goto IL_F8;
					}
					if (this.Method1653(int_0, ':'))
					{
						int_0++;
						if (int_0 + 1 < this.number12 && this.Method1652(int_0, out this.number11) && this.number11 <= 99)
						{
							int_0 += 2;
							goto IL_F8;
						}
						goto IL_F8;
					}
					else
					{
						if (int_0 + 1 < this.number12 && this.Method1652(int_0, out this.number11) && this.number11 <= 99)
						{
							int_0 += 2;
							goto IL_F8;
						}
						goto IL_F8;
					}
				}
			}
			this._recoveredType18661110 = (GEnum97)1;
			int_0++;
		}
		IL_F8:
		return int_0 == this.number12;
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x00066F5C File Offset: 0x0006515C
	private bool Method1651(int int_0, out int int_1)
	{
		if (int_0 + 3 < this.number12)
		{
			int num = (int)(this.charArray2[int_0] - '0');
			int num2 = (int)(this.charArray2[int_0 + 1] - '0');
			int num3 = (int)(this.charArray2[int_0 + 2] - '0');
			int num4 = (int)(this.charArray2[int_0 + 3] - '0');
			if (0 <= num && num < 10 && 0 <= num2 && num2 < 10 && 0 <= num3 && num3 < 10 && 0 <= num4 && num4 < 10)
			{
				int_1 = ((num * 10 + num2) * 10 + num3) * 10 + num4;
				return true;
			}
		}
		int_1 = 0;
		return false;
	}

	// Token: 0x06001078 RID: 4216 RVA: 0x00066FE8 File Offset: 0x000651E8
	private bool Method1652(int int_0, out int int_1)
	{
		if (int_0 + 1 < this.number12)
		{
			int num = (int)(this.charArray2[int_0] - '0');
			int num2 = (int)(this.charArray2[int_0 + 1] - '0');
			if (0 <= num && num < 10 && 0 <= num2 && num2 < 10)
			{
				int_1 = num * 10 + num2;
				return true;
			}
		}
		int_1 = 0;
		return false;
	}

	// Token: 0x06001079 RID: 4217 RVA: 0x00010DD7 File Offset: 0x0000EFD7
	private bool Method1653(int int_0, char char_0)
	{
		return int_0 < this.number12 && this.charArray2[int_0] == char_0;
	}

	// Token: 0x040007EA RID: 2026
	public int number3;

	// Token: 0x040007EB RID: 2027
	public int number4;

	// Token: 0x040007EC RID: 2028
	public int number5;

	// Token: 0x040007ED RID: 2029
	public int number6;

	// Token: 0x040007EE RID: 2030
	public int number7;

	// Token: 0x040007EF RID: 2031
	public int number8;

	// Token: 0x040007F0 RID: 2032
	public int number9;

	// Token: 0x040007F1 RID: 2033
	public int number10;

	// Token: 0x040007F2 RID: 2034
	public int number11;

	// Token: 0x040007F3 RID: 2035
	public GEnum97 _recoveredType18661110;

	// Token: 0x040007F4 RID: 2036
	private char[] charArray2;

	// Token: 0x040007F5 RID: 2037
	private int number12;

	// Token: 0x040007F6 RID: 2038
	private static readonly int[] numberArray = new int[]
	{
		-1,
		10,
		100,
		1000,
		10000,
		100000,
		1000000
	};

	// Token: 0x040007F7 RID: 2039
	private static readonly int number13 = 4;

	// Token: 0x040007F8 RID: 2040
	private static readonly int number14 = 5;

	// Token: 0x040007F9 RID: 2041
	private static readonly int number15 = 7;

	// Token: 0x040007FA RID: 2042
	private static readonly int number16 = 8;

	// Token: 0x040007FB RID: 2043
	private static readonly int number17 = 10;

	// Token: 0x040007FC RID: 2044
	private static readonly int number18 = 11;

	// Token: 0x040007FD RID: 2045
	private static readonly int number19 = 2;

	// Token: 0x040007FE RID: 2046
	private static readonly int number20 = 3;

	// Token: 0x040007FF RID: 2047
	private static readonly int number21 = 5;

	// Token: 0x04000800 RID: 2048
	private static readonly int number22 = 6;

	// Token: 0x04000801 RID: 2049
	private static readonly int number23 = 8;

	// Token: 0x04000802 RID: 2050
	private static readonly int number24 = 1;

	// Token: 0x04000803 RID: 2051
	private static readonly int number25 = 3;
}
