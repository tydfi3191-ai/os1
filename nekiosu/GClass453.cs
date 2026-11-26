using System;

// Token: 0x02000338 RID: 824
public sealed class GClass453
{
	// Token: 0x06001964 RID: 6500 RVA: 0x000857D8 File Offset: 0x000839D8
	internal GClass453()
	{
	}

	// Token: 0x06001965 RID: 6501 RVA: 0x0008586C File Offset: 0x00083A6C
	private void Method2877()
	{
		do
		{
			int num = this.number38 - this.number21 - this.number34;
			if (num == 0 && this.number34 == 0 && this.number21 == 0)
			{
				num = this.number37;
			}
			else if (num == -1)
			{
				num--;
			}
			else if (this.number34 >= this.number37 + this.number37 - GClass453.number26)
			{
				Array.Copy(this.byteArray3, this.number37, this.byteArray3, 0, this.number37);
				this.number24 -= this.number37;
				this.number34 -= this.number37;
				this.number6 -= this.number37;
				int num2 = this.number11;
				int num3 = num2;
				do
				{
					int num4 = (int)this.int16Array7[--num3] & 65535;
					this.int16Array7[num3] = ((num4 < this.number37) ? 0 : ((short)(num4 - this.number37)));
				}
				while (--num2 != 0);
				num2 = this.number37;
				num3 = num2;
				do
				{
					int num5 = (int)this.int16Array8[--num3] & 65535;
					this.int16Array8[num3] = ((num5 < this.number37) ? 0 : ((short)(num5 - this.number37)));
				}
				while (--num2 != 0);
				num += this.number37;
			}
			if (this._recoveredType12492267.number4 == 0)
			{
				break;
			}
			int num6 = this._recoveredType12492267.Method7096(this.byteArray3, this.number34 + this.number21, num);
			this.number21 += num6;
			if (this.number21 >= 3)
			{
				this.number15 = (int)(this.byteArray3[this.number34] & byte.MaxValue);
				this.number15 = ((this.number15 << this.number10 ^ (int)(this.byteArray3[this.number34 + 1] & byte.MaxValue)) & this.number9);
			}
			if (this.number21 >= GClass453.number26)
			{
				break;
			}
		}
		while (this._recoveredType12492267.number4 != 0);
	}

	// Token: 0x06001966 RID: 6502 RVA: 0x00085A80 File Offset: 0x00083C80
	internal void Method2878()
	{
		for (int i = 0; i < 286; i++)
		{
			this.int16Array6[i * 2] = 0;
		}
		for (int j = 0; j < 30; j++)
		{
			this.int16Array5[j * 2] = 0;
		}
		for (int k = 0; k < 19; k++)
		{
			this.int16Array4[k * 2] = 0;
		}
		this.int16Array6[512] = 1;
		this.number32 = 0;
		this.number28 = 0;
		this.number25 = 0;
		this.number19 = 0;
	}

	// Token: 0x06001967 RID: 6503 RVA: 0x00085B04 File Offset: 0x00083D04
	private void Method2879()
	{
		this.number38 = 2 * this.number37;
		for (int i = 0; i < this.number11; i++)
		{
			this.int16Array7[i] = 0;
		}
		this._recoveredType04982277 = GClass453.GClass454.Method2876(this._recoveredType20632275);
		switch (this._recoveredType04982277._recoveredType11842261)
		{
		case (GEnum89)0:
			this._recoveredType04992281 = new GClass453.GDelegate68(this.Method2892);
			break;
		case (GEnum89)1:
			this._recoveredType04992281 = new GClass453.GDelegate68(this.Method2891);
			break;
		case (GEnum89)2:
			this._recoveredType04992281 = new GClass453.GDelegate68(this.Method2893);
			break;
		}
		this.number34 = 0;
		this.number6 = 0;
		this.number21 = 0;
		this.number30 = 2;
		this.number23 = 2;
		this.number22 = 0;
		this.number15 = 0;
	}

	// Token: 0x06001968 RID: 6504 RVA: 0x00085BD8 File Offset: 0x00083DD8
	private void Method2880()
	{
		this._recoveredType05222296.int16Array3 = this.int16Array6;
		this._recoveredType05222296._recoveredType20282452 = GClass460._recoveredType20288814;
		this._recoveredType05222279.int16Array3 = this.int16Array5;
		this._recoveredType05222279._recoveredType20282452 = GClass460._recoveredType20288812;
		this._recoveredType05222272.int16Array3 = this.int16Array4;
		this._recoveredType05222272._recoveredType20282452 = GClass460._recoveredType20288811;
		this.intValue = 0;
		this.number5 = 0;
		this.number17 = 8;
		this.Method2878();
	}

	// Token: 0x06001969 RID: 6505 RVA: 0x00085C64 File Offset: 0x00083E64
	internal static bool Method2881(short[] short_0, int int_0, int int_1, sbyte[] sbyte_0)
	{
		short num = short_0[int_0 * 2];
		short num2 = short_0[int_1 * 2];
		return num < num2 || (num == num2 && sbyte_0[int_0] <= sbyte_0[int_1]);
	}

	// Token: 0x0600196A RID: 6506 RVA: 0x00085C94 File Offset: 0x00083E94
	internal void Method2882()
	{
		this.Method2909(2, 3);
		this.Method2910(256, GClass460.int16Array3);
		this.Method2886();
		if (1 + this.number17 + 10 - this.number5 < 9)
		{
			this.Method2909(2, 3);
			this.Method2910(256, GClass460.int16Array3);
			this.Method2886();
		}
		this.number17 = 7;
	}

	// Token: 0x0600196B RID: 6507 RVA: 0x00085CFC File Offset: 0x00083EFC
	internal void Method2883(int int_0, int int_1, bool bool_0)
	{
		int num = 0;
		int num2;
		int num3;
		if (this._recoveredType20632275 > (GEnum90)0)
		{
			if (this.sByte == 2)
			{
				this.Method2913();
			}
			this._recoveredType05222296.Method3080(this);
			this._recoveredType05222279.Method3080(this);
			num = this.Method2888();
			num2 = GClass452.Method2141(this.number28 + 3 + 7, 3);
			num3 = GClass452.Method2141(this.number32 + 3 + 7, 3);
			if (num3 <= num2)
			{
				num2 = num3;
			}
		}
		else
		{
			num3 = (num2 = int_1 + 5);
		}
		if (int_1 + 4 <= num2 && int_0 != -1)
		{
			this.Method2884(int_0, int_1, bool_0);
		}
		else if (num3 == num2)
		{
			this.Method2909(2 + ((bool_0 > false) ? 1 : 0), 3);
			this.Method2911(GClass460.int16Array3, GClass460.int16Array2);
		}
		else
		{
			this.Method2909(4 + ((bool_0 > false) ? 1 : 0), 3);
			this.Method2908(this._recoveredType05222296.number4 + 1, this._recoveredType05222279.number4 + 1, num + 1);
			this.Method2911(this.int16Array6, this.int16Array5);
		}
		this.Method2878();
		if (bool_0)
		{
			this.Method2887();
		}
	}

	// Token: 0x0600196C RID: 6508 RVA: 0x00016186 File Offset: 0x00014386
	internal void Method2884(int int_0, int int_1, bool bool_0)
	{
		this.Method2909((bool_0 > false) ? 1 : 0, 3);
		this.Method2889(int_0, int_1, true);
	}

	// Token: 0x0600196D RID: 6509 RVA: 0x00085DFC File Offset: 0x00083FFC
	internal bool Method2885(int int_0, int int_1)
	{
		this.byteArray2[this.number7 + this.number19 * 2] = (byte)GClass452.Method2141(int_0, 8);
		this.byteArray2[this.number7 + this.number19 * 2 + 1] = (byte)int_0;
		this.byteArray2[this.number16 + this.number19] = (byte)int_1;
		this.number19++;
		if (int_0 == 0)
		{
			this.int16Array6[int_1 * 2] = this.int16Array6[int_1 * 2] + 1;
		}
		else
		{
			this.number25++;
			int_0--;
			this.int16Array6[((int)GClass455.sByteArray2[int_1] + 256 + 1) * 2] = this.int16Array6[((int)GClass455.sByteArray2[int_1] + 256 + 1) * 2] + 1;
			this.int16Array5[GClass455.Method3081(int_0) * 2] = this.int16Array5[GClass455.Method3081(int_0) * 2] + 1;
		}
		if ((this.number19 & 8191) == 0 && this._recoveredType20632275 > (GEnum90)2)
		{
			int num = this.number19 * 8;
			int num2 = this.number34 - this.number6;
			for (int i = 0; i < 30; i++)
			{
				num += (int)((long)this.int16Array5[i * 2] * (5L + (long)GClass455.numberArray5[i]));
			}
			num = GClass452.Method2141(num, 3);
			if (this.number25 < this.number19 / 2 && num < num2 / 2)
			{
				return true;
			}
		}
		return this.number19 == this.number20 - 1 || this.number19 == this.number20;
	}

	// Token: 0x0600196E RID: 6510 RVA: 0x00085F88 File Offset: 0x00084188
	internal void Method2886()
	{
		if (this.number5 == 16)
		{
			this.Method2904((int)this.intValue);
			this.intValue = 0;
			this.number5 = 0;
			return;
		}
		if (this.number5 >= 8)
		{
			this.Method2902((byte)this.intValue);
			this.intValue = (short)GClass452.Method2141((int)this.intValue, 8);
			this.number5 -= 8;
		}
	}

	// Token: 0x0600196F RID: 6511 RVA: 0x0001619C File Offset: 0x0001439C
	internal void Method2887()
	{
		if (this.number5 > 8)
		{
			this.Method2904((int)this.intValue);
		}
		else if (this.number5 > 0)
		{
			this.Method2902((byte)this.intValue);
		}
		this.intValue = 0;
		this.number5 = 0;
	}

	// Token: 0x06001970 RID: 6512 RVA: 0x00085FF4 File Offset: 0x000841F4
	internal int Method2888()
	{
		this.Method2907(this.int16Array6, this._recoveredType05222296.number4);
		this.Method2907(this.int16Array5, this._recoveredType05222279.number4);
		this._recoveredType05222272.Method3080(this);
		int num = 18;
		while (num >= 3 && this.int16Array4[(int)(GClass455.sByteArray3[num] * 2 + 1)] == 0)
		{
			num--;
		}
		this.number28 += 3 * (num + 1) + 5 + 5 + 4;
		return num;
	}

	// Token: 0x06001971 RID: 6513 RVA: 0x000161D9 File Offset: 0x000143D9
	internal void Method2889(int int_0, int int_1, bool bool_0)
	{
		this.Method2887();
		this.number17 = 8;
		if (bool_0)
		{
			this.Method2904((int)((short)int_1));
			this.Method2904((int)((short)(~(short)int_1)));
		}
		this.Method2902(this.byteArray3, int_0, int_1);
	}

	// Token: 0x06001972 RID: 6514 RVA: 0x00086078 File Offset: 0x00084278
	internal int Method2890(GEnum88 genum88_0)
	{
		if (this._recoveredType12492267.byteArray3 != null && (this._recoveredType12492267.byteArray2 != null || this._recoveredType12492267.number4 == 0))
		{
			if (this.number33 != 666 || genum88_0 == (GEnum88)4)
			{
				if (this._recoveredType12492267.number5 == 0)
				{
					this._recoveredType12492267.text = GClass453.textArray[7];
					throw new GException15("OutputBuffer is full (AvailableBytesOut == 0)");
				}
				int num = this.number18;
				this.number18 = (int)genum88_0;
				if (this.number33 == 42)
				{
					int num2 = 8 + (this.number35 - 8 << 4) << 8;
					int num3 = (this._recoveredType20632275 - (GEnum90)1 & 255) >> 1;
					if (num3 > 3)
					{
						num3 = 3;
					}
					num2 |= num3 << 6;
					if (this.number34 != 0)
					{
						num2 |= 32;
					}
					num2 += 31 - num2 % 31;
					this.number33 = 113;
					this.Method2905(num2);
					if (this.number34 != 0)
					{
						this.Method2905((int)GClass452.Method2141(this._recoveredType12492267.number3, 16));
						this.Method2905((int)(this._recoveredType12492267.number3 & 65535L));
					}
					this._recoveredType12492267.number3 = GClass461.Method11313(0L, null, 0, 0);
				}
				if (this.number29 != 0)
				{
					this._recoveredType12492267.Method7085();
					if (this._recoveredType12492267.number5 == 0)
					{
						this.number18 = -1;
						return 0;
					}
				}
				else if (this._recoveredType12492267.number4 == 0 && genum88_0 <= (GEnum88)num && genum88_0 != (GEnum88)4)
				{
					return 0;
				}
				if (this.number33 == 666 && this._recoveredType12492267.number4 != 0)
				{
					this._recoveredType12492267.text = GClass453.textArray[7];
					throw new GException15("status == FINISH_STATE && _codec.AvailableBytesIn != 0");
				}
				if (this._recoveredType12492267.number4 != 0 || this.number21 != 0 || (genum88_0 != (GEnum88)0 && this.number33 != 666))
				{
					GEnum85 genum = this._recoveredType04992281(genum88_0);
					if (genum - (GEnum85)2 <= 1)
					{
						this.number33 = 666;
					}
					switch (genum)
					{
					case (GEnum85)0:
					case (GEnum85)2:
						if (this._recoveredType12492267.number5 == 0)
						{
							this.number18 = -1;
						}
						return 0;
					case (GEnum85)1:
						if (genum88_0 == (GEnum88)1)
						{
							this.Method2882();
						}
						else
						{
							this.Method2884(0, 0, false);
							if (genum88_0 == (GEnum88)3)
							{
								for (int i = 0; i < this.number11; i++)
								{
									this.int16Array7[i] = 0;
								}
							}
						}
						this._recoveredType12492267.Method7085();
						if (this._recoveredType12492267.number5 == 0)
						{
							this.number18 = -1;
							return 0;
						}
						break;
					}
				}
				if (genum88_0 != (GEnum88)4)
				{
					return 0;
				}
				if (!this.GetFlag2268_2916() || this.flag3)
				{
					return 1;
				}
				this.Method2905((int)GClass452.Method2141(this._recoveredType12492267.number3, 16));
				this.Method2905((int)(this._recoveredType12492267.number3 & 65535L));
				this._recoveredType12492267.Method7085();
				this.flag3 = true;
				if (this.number29 == 0)
				{
					return 1;
				}
				return 0;
			}
		}
		this._recoveredType12492267.text = GClass453.textArray[4];
		throw new GException15(string.Format("Something is fishy. [{0}]", this._recoveredType12492267.text));
	}

	// Token: 0x06001973 RID: 6515 RVA: 0x00086394 File Offset: 0x00084594
	internal GEnum85 Method2891(GEnum88 genum88_0)
	{
		int num = 0;
		for (;;)
		{
			if (this.number21 < GClass453.number26)
			{
				this.Method2877();
				if (this.number21 < GClass453.number26 && genum88_0 == (GEnum88)0)
				{
					return (GEnum85)0;
				}
				if (this.number21 == 0)
				{
					goto Block_12;
				}
			}
			if (this.number21 >= 3)
			{
				this.number15 = ((this.number15 << this.number10 ^ (int)(this.byteArray3[this.number34 + 2] & byte.MaxValue)) & this.number9);
				num = ((int)this.int16Array7[this.number15] & 65535);
				this.int16Array8[this.number34 & this.number36] = this.int16Array7[this.number15];
				this.int16Array7[this.number15] = (short)this.number34;
			}
			if ((long)num != 0L && (this.number34 - num & 65535) <= this.number37 - GClass453.number26 && this._recoveredType05482276 != (GEnum86)2)
			{
				this.number23 = this.Method2900(num);
			}
			bool flag;
			if (this.number23 >= 3)
			{
				flag = this.Method2885(this.number34 - this.number24, this.number23 - 3);
				this.number21 -= this.number23;
				if (this.number23 <= this._recoveredType04982277.number7 && this.number21 >= 3)
				{
					this.number23--;
					int num2;
					do
					{
						this.number34++;
						this.number15 = ((this.number15 << this.number10 ^ (int)(this.byteArray3[this.number34 + 2] & byte.MaxValue)) & this.number9);
						num = ((int)this.int16Array7[this.number15] & 65535);
						this.int16Array8[this.number34 & this.number36] = this.int16Array7[this.number15];
						this.int16Array7[this.number15] = (short)this.number34;
						num2 = this.number23 - 1;
						this.number23 = num2;
					}
					while (num2 != 0);
					this.number34++;
				}
				else
				{
					this.number34 += this.number23;
					this.number23 = 0;
					this.number15 = (int)(this.byteArray3[this.number34] & byte.MaxValue);
					this.number15 = ((this.number15 << this.number10 ^ (int)(this.byteArray3[this.number34 + 1] & byte.MaxValue)) & this.number9);
				}
			}
			else
			{
				flag = this.Method2885(0, (int)(this.byteArray3[this.number34] & byte.MaxValue));
				this.number21--;
				this.number34++;
			}
			if (flag)
			{
				this.Method2895(false);
				if (this._recoveredType12492267.number5 == 0)
				{
					break;
				}
			}
		}
		return (GEnum85)0;
		Block_12:
		this.Method2895(genum88_0 == (GEnum88)4);
		if (this._recoveredType12492267.number5 == 0)
		{
			if (genum88_0 == (GEnum88)4)
			{
				return (GEnum85)2;
			}
			return (GEnum85)0;
		}
		else
		{
			if (genum88_0 != (GEnum88)4)
			{
				return (GEnum85)1;
			}
			return (GEnum85)3;
		}
		return (GEnum85)0;
	}

	// Token: 0x06001974 RID: 6516 RVA: 0x00086698 File Offset: 0x00084898
	internal GEnum85 Method2892(GEnum88 genum88_0)
	{
		int num = 65535;
		if (65535 > this.byteArray2.Length - 5)
		{
			num = this.byteArray2.Length - 5;
		}
		for (;;)
		{
			if (this.number21 <= 1)
			{
				this.Method2877();
				if (this.number21 == 0 && genum88_0 == (GEnum88)0)
				{
					return (GEnum85)0;
				}
				if (this.number21 == 0)
				{
					goto Block_6;
				}
			}
			this.number34 += this.number21;
			this.number21 = 0;
			int num2 = this.number6 + num;
			if (this.number34 == 0 || this.number34 >= num2)
			{
				this.number21 = this.number34 - num2;
				this.number34 = num2;
				this.Method2895(false);
				if (this._recoveredType12492267.number5 == 0)
				{
					return (GEnum85)0;
				}
			}
			if (this.number34 - this.number6 >= this.number37 - GClass453.number26)
			{
				this.Method2895(false);
				if (this._recoveredType12492267.number5 == 0)
				{
					break;
				}
			}
		}
		return (GEnum85)0;
		Block_6:
		this.Method2895(genum88_0 == (GEnum88)4);
		if (this._recoveredType12492267.number5 == 0)
		{
			if (genum88_0 != (GEnum88)4)
			{
				return (GEnum85)0;
			}
			return (GEnum85)2;
		}
		else
		{
			if (genum88_0 != (GEnum88)4)
			{
				return (GEnum85)1;
			}
			return (GEnum85)3;
		}
		return (GEnum85)0;
	}

	// Token: 0x06001975 RID: 6517 RVA: 0x000867B8 File Offset: 0x000849B8
	internal GEnum85 Method2893(GEnum88 genum88_0)
	{
		int num = 0;
		for (;;)
		{
			if (this.number21 < GClass453.number26)
			{
				this.Method2877();
				if (this.number21 < GClass453.number26 && genum88_0 == (GEnum88)0)
				{
					return (GEnum85)0;
				}
				if (this.number21 == 0)
				{
					goto Block_19;
				}
			}
			if (this.number21 >= 3)
			{
				this.number15 = ((this.number15 << this.number10 ^ (int)(this.byteArray3[this.number34 + 2] & byte.MaxValue)) & this.number9);
				num = ((int)this.int16Array7[this.number15] & 65535);
				this.int16Array8[this.number34 & this.number36] = this.int16Array7[this.number15];
				this.int16Array7[this.number15] = (short)this.number34;
			}
			this.number30 = this.number23;
			this.number31 = this.number24;
			this.number23 = 2;
			if (num != 0 && this.number30 < this._recoveredType04982277.number7 && (this.number34 - num & 65535) <= this.number37 - GClass453.number26)
			{
				if (this._recoveredType05482276 != (GEnum86)2)
				{
					this.number23 = this.Method2900(num);
				}
				if (this.number23 <= 5 && (this._recoveredType05482276 == (GEnum86)1 || (this.number23 == 3 && this.number34 - this.number24 > 4096)))
				{
					this.number23 = 2;
				}
			}
			if (this.number30 >= 3 && this.number23 <= this.number30)
			{
				int num2 = this.number34 + this.number21 - 3;
				bool flag = this.Method2885(this.number34 - 1 - this.number31, this.number30 - 3);
				this.number21 -= this.number30 - 1;
				this.number30 -= 2;
				int num3;
				do
				{
					num3 = this.number34 + 1;
					this.number34 = num3;
					if (num3 <= num2)
					{
						this.number15 = ((this.number15 << this.number10 ^ (int)(this.byteArray3[this.number34 + 2] & byte.MaxValue)) & this.number9);
						num = ((int)this.int16Array7[this.number15] & 65535);
						this.int16Array8[this.number34 & this.number36] = this.int16Array7[this.number15];
						this.int16Array7[this.number15] = (short)this.number34;
					}
					num3 = this.number30 - 1;
					this.number30 = num3;
				}
				while (num3 != 0);
				this.number22 = 0;
				this.number23 = 2;
				this.number34++;
				if (flag)
				{
					this.Method2895(false);
					if (this._recoveredType12492267.number5 == 0)
					{
						break;
					}
				}
			}
			else if (this.number22 != 0)
			{
				if (this.Method2885(0, (int)(this.byteArray3[this.number34 - 1] & 255)))
				{
					this.Method2895(false);
				}
				this.number34++;
				this.number21--;
				if (this._recoveredType12492267.number5 == 0)
				{
					return (GEnum85)0;
				}
			}
			else
			{
				this.number22 = 1;
				this.number34++;
				this.number21--;
			}
		}
		return (GEnum85)0;
		Block_19:
		if (this.number22 != 0)
		{
			this.Method2885(0, (int)(this.byteArray3[this.number34 - 1] & byte.MaxValue));
			this.number22 = 0;
		}
		this.Method2895(genum88_0 == (GEnum88)4);
		if (this._recoveredType12492267.number5 == 0)
		{
			if (genum88_0 == (GEnum88)4)
			{
				return (GEnum85)2;
			}
			return (GEnum85)0;
		}
		else
		{
			if (genum88_0 != (GEnum88)4)
			{
				return (GEnum85)1;
			}
			return (GEnum85)3;
		}
		return (GEnum85)0;
	}

	// Token: 0x06001976 RID: 6518 RVA: 0x00086B64 File Offset: 0x00084D64
	internal int Method2894()
	{
		if (this.number33 != 42 && this.number33 != 113 && this.number33 != 666)
		{
			return -2;
		}
		this.byteArray2 = null;
		this.int16Array7 = null;
		this.int16Array8 = null;
		this.byteArray3 = null;
		if (this.number33 != 113)
		{
			return 0;
		}
		return -3;
	}

	// Token: 0x06001977 RID: 6519 RVA: 0x0001620A File Offset: 0x0001440A
	internal void Method2895(bool bool_0)
	{
		this.Method2883((this.number6 >= 0) ? this.number6 : -1, this.number34 - this.number6, bool_0);
		this.number6 = this.number34;
		this._recoveredType12492267.Method7085();
	}

	// Token: 0x06001978 RID: 6520 RVA: 0x00016249 File Offset: 0x00014449
	internal int Method2896(GClass456 gclass456_0, GEnum90 genum90_0)
	{
		return this.Method2896(gclass456_0, genum90_0, 15);
	}

	// Token: 0x06001979 RID: 6521 RVA: 0x00016255 File Offset: 0x00014455
	internal int Method2896(GClass456 gclass456_0, GEnum90 genum90_0, int int_0)
	{
		return this.Method2896(gclass456_0, genum90_0, int_0, 8, (GEnum86)0);
	}

	// Token: 0x0600197A RID: 6522 RVA: 0x00016262 File Offset: 0x00014462
	internal int Method2896(GClass456 gclass456_0, GEnum90 genum90_0, int int_0, GEnum86 genum86_0)
	{
		return this.Method2896(gclass456_0, genum90_0, int_0, 8, genum86_0);
	}

	// Token: 0x0600197B RID: 6523 RVA: 0x00086BC0 File Offset: 0x00084DC0
	internal int Method2896(GClass456 gclass456_0, GEnum90 genum90_0, int int_0, int int_1, GEnum86 genum86_0)
	{
		this._recoveredType12492267 = gclass456_0;
		this._recoveredType12492267.text = null;
		if (int_0 < 9 || int_0 > 15)
		{
			throw new GException15("windowBits must be in the range 9..15.");
		}
		if (int_1 < 1 || int_1 > 9)
		{
			throw new GException15(string.Format("memLevel must be in the range 1.. {0}", 9));
		}
		this._recoveredType12492267._recoveredType04975611 = this;
		this.number35 = int_0;
		this.number37 = 1 << this.number35;
		this.number36 = this.number37 - 1;
		this.number8 = int_1 + 7;
		this.number11 = 1 << this.number8;
		this.number9 = this.number11 - 1;
		this.number10 = (this.number8 + 3 - 1) / 3;
		this.byteArray3 = new byte[this.number37 * 2];
		this.int16Array8 = new short[this.number37];
		this.int16Array7 = new short[this.number11];
		this.number20 = 1 << int_1 + 6;
		this.byteArray2 = new byte[this.number20 * 4];
		this.number7 = this.number20 / 2;
		this.number16 = 3 * this.number20;
		this._recoveredType20632275 = genum90_0;
		this._recoveredType05482276 = genum86_0;
		this.sByte2 = 8;
		this.Method2906();
		return 0;
	}

	// Token: 0x0600197C RID: 6524 RVA: 0x00086D14 File Offset: 0x00084F14
	internal int Method2900(int int_0)
	{
		int num = this._recoveredType04982277.number6;
		int num2 = this.number34;
		int num3 = this.number30;
		int num4 = (this.number34 > this.number37 - GClass453.number26) ? (this.number34 - (this.number37 - GClass453.number26)) : 0;
		int num5 = this._recoveredType04982277.number8;
		int num6 = this.number36;
		int num7 = this.number34 + 258;
		byte b = this.byteArray3[num2 + num3 - 1];
		byte b2 = this.byteArray3[num2 + num3];
		if (this.number30 >= this._recoveredType04982277.number5)
		{
			num >>= 2;
		}
		if (num5 > this.number21)
		{
			num5 = this.number21;
		}
		do
		{
			int num8 = int_0;
			if (this.byteArray3[num8 + num3] == b2 && this.byteArray3[num8 + num3 - 1] == b && this.byteArray3[num8] == this.byteArray3[num2] && this.byteArray3[++num8] == this.byteArray3[num2 + 1])
			{
				num2 += 2;
				num8++;
				while (this.byteArray3[++num2] == this.byteArray3[++num8] && this.byteArray3[++num2] == this.byteArray3[++num8] && this.byteArray3[++num2] == this.byteArray3[++num8] && this.byteArray3[++num2] == this.byteArray3[++num8] && this.byteArray3[++num2] == this.byteArray3[++num8] && this.byteArray3[++num2] == this.byteArray3[++num8] && this.byteArray3[++num2] == this.byteArray3[++num8] && this.byteArray3[++num2] == this.byteArray3[++num8] && num2 < num7)
				{
				}
				int num9 = 258 - (num7 - num2);
				num2 = num7 - 258;
				if (num9 > num3)
				{
					this.number24 = int_0;
					num3 = num9;
					if (num9 >= num5)
					{
						break;
					}
					b = this.byteArray3[num2 + num3 - 1];
					b2 = this.byteArray3[num2 + num3];
				}
			}
			if ((int_0 = ((int)this.int16Array8[int_0 & num6] & 65535)) <= num4)
			{
				break;
			}
		}
		while (--num != 0);
		if (num3 <= this.number21)
		{
			return num3;
		}
		return this.number21;
	}

	// Token: 0x0600197D RID: 6525 RVA: 0x00086FB4 File Offset: 0x000851B4
	internal void Method2901(short[] short_0, int int_0)
	{
		int num = this.numberArray[int_0];
		for (int i = int_0 << 1; i <= this.number12; i <<= 1)
		{
			if (i < this.number12 && GClass453.Method2881(short_0, this.numberArray[i + 1], this.numberArray[i], this.sByteArray2))
			{
				i++;
			}
			if (GClass453.Method2881(short_0, num, this.numberArray[i], this.sByteArray2))
			{
				break;
			}
			this.numberArray[int_0] = this.numberArray[i];
			int_0 = i;
		}
		this.numberArray[int_0] = num;
	}

	// Token: 0x0600197E RID: 6526 RVA: 0x00087040 File Offset: 0x00085240
	private void Method2902(byte byte_0)
	{
		byte[] array = this.byteArray2;
		int num = this.number29;
		this.number29 = num + 1;
		array[num] = byte_0;
	}

	// Token: 0x0600197F RID: 6527 RVA: 0x00016270 File Offset: 0x00014470
	private void Method2902(byte[] byte_0, int int_0, int int_1)
	{
		Array.Copy(byte_0, int_0, this.byteArray2, this.number29, int_1);
		this.number29 += int_1;
	}

	// Token: 0x06001980 RID: 6528 RVA: 0x00016294 File Offset: 0x00014494
	internal void Method2904(int int_0)
	{
		this.Method2902((byte)int_0);
		this.Method2902((byte)GClass452.Method2141(int_0, 8));
	}

	// Token: 0x06001981 RID: 6529 RVA: 0x000162AC File Offset: 0x000144AC
	internal void Method2905(int int_0)
	{
		this.Method2902((byte)(int_0 >> 8));
		this.Method2902((byte)int_0);
	}

	// Token: 0x06001982 RID: 6530 RVA: 0x00087068 File Offset: 0x00085268
	internal void Method2906()
	{
		GClass456 recoveredType = this._recoveredType12492267;
		this._recoveredType12492267.number9 = 0L;
		recoveredType.number8 = 0L;
		this._recoveredType12492267.text = null;
		this.number29 = 0;
		this.number27 = 0;
		this.flag3 = false;
		this.number33 = (this.GetFlag2268_2916() ? 42 : 113);
		this._recoveredType12492267.number3 = GClass461.Method11313(0L, null, 0, 0);
		this.number18 = 0;
		this.Method2880();
		this.Method2879();
	}

	// Token: 0x06001983 RID: 6531 RVA: 0x00087104 File Offset: 0x00085304
	internal void Method2907(short[] short_0, int int_0)
	{
		int num = -1;
		int num2 = (int)short_0[1];
		int num3 = 0;
		int num4 = 7;
		int num5 = 4;
		if (num2 == 0)
		{
			num4 = 138;
			num5 = 3;
		}
		short_0[(int_0 + 1) * 2 + 1] = short.MaxValue;
		for (int i = 0; i <= int_0; i++)
		{
			int num6 = num2;
			num2 = (int)short_0[(i + 1) * 2 + 1];
			if (++num3 >= num4 || num6 != num2)
			{
				if (num3 < num5)
				{
					this.int16Array4[num6 * 2] = (short)((int)this.int16Array4[num6 * 2] + num3);
				}
				else if (num6 != 0)
				{
					if (num6 != num)
					{
						this.int16Array4[num6 * 2] = this.int16Array4[num6 * 2] + 1;
					}
					this.int16Array4[32] = this.int16Array4[32] + 1;
				}
				else if (num3 <= 10)
				{
					this.int16Array4[34] = this.int16Array4[34] + 1;
				}
				else
				{
					this.int16Array4[36] = this.int16Array4[36] + 1;
				}
				num3 = 0;
				num = num6;
				if (num2 == 0)
				{
					num4 = 138;
					num5 = 3;
				}
				else if (num6 == num2)
				{
					num4 = 6;
					num5 = 3;
				}
				else
				{
					num4 = 7;
					num5 = 4;
				}
			}
		}
	}

	// Token: 0x06001984 RID: 6532 RVA: 0x0008721C File Offset: 0x0008541C
	internal void Method2908(int int_0, int int_1, int int_2)
	{
		this.Method2909(int_0 - 257, 5);
		this.Method2909(int_1 - 1, 5);
		this.Method2909(int_2 - 4, 4);
		for (int i = 0; i < int_2; i++)
		{
			this.Method2909((int)this.int16Array4[(int)(GClass455.sByteArray3[i] * 2 + 1)], 3);
		}
		this.Method2912(this.int16Array6, int_0 - 1);
		this.Method2912(this.int16Array5, int_1 - 1);
	}

	// Token: 0x06001985 RID: 6533 RVA: 0x00087290 File Offset: 0x00085490
	internal void Method2909(int int_0, int int_1)
	{
		if (this.number5 > 16 - int_1)
		{
			this.intValue |= (short)(int_0 << this.number5);
			this.Method2904((int)this.intValue);
			this.intValue = (short)GClass452.Method2141(int_0, 16 - this.number5);
			this.number5 += int_1 - 16;
			return;
		}
		this.intValue |= (short)(int_0 << this.number5);
		this.number5 += int_1;
	}

	// Token: 0x06001986 RID: 6534 RVA: 0x00087320 File Offset: 0x00085520
	internal void Method2910(int int_0, short[] short_0)
	{
		int num = int_0 * 2;
		this.Method2909((int)short_0[num] & 65535, (int)short_0[num + 1] & 65535);
	}

	// Token: 0x06001987 RID: 6535 RVA: 0x0008734C File Offset: 0x0008554C
	internal void Method2911(short[] short_0, short[] short_1)
	{
		int num = 0;
		if (this.number19 != 0)
		{
			do
			{
				int num2 = ((int)this.byteArray2[this.number7 + num * 2] << 8 & 65280) | (int)(this.byteArray2[this.number7 + num * 2 + 1] & byte.MaxValue);
				int num3 = (int)(this.byteArray2[this.number16 + num] & byte.MaxValue);
				num++;
				if (num2 == 0)
				{
					this.Method2910(num3, short_0);
				}
				else
				{
					int num4 = (int)GClass455.sByteArray2[num3];
					this.Method2910(num4 + 256 + 1, short_0);
					int num5 = GClass455.numberArray6[num4];
					if (num5 != 0)
					{
						num3 -= GClass455.numberArray3[num4];
						this.Method2909(num3, num5);
					}
					num2--;
					num4 = GClass455.Method3081(num2);
					this.Method2910(num4, short_1);
					num5 = GClass455.numberArray5[num4];
					if (num5 != 0)
					{
						num2 -= GClass455.numberArray2[num4];
						this.Method2909(num2, num5);
					}
				}
			}
			while (num < this.number19);
		}
		this.Method2910(256, short_0);
		this.number17 = (int)short_0[513];
	}

	// Token: 0x06001988 RID: 6536 RVA: 0x0008745C File Offset: 0x0008565C
	internal void Method2912(short[] short_0, int int_0)
	{
		int num = -1;
		int num2 = (int)short_0[1];
		int num3 = 0;
		int num4 = 7;
		int num5 = 4;
		if (num2 == 0)
		{
			num4 = 138;
			num5 = 3;
		}
		for (int i = 0; i <= int_0; i++)
		{
			int num6 = num2;
			num2 = (int)short_0[(i + 1) * 2 + 1];
			if (++num3 >= num4 || num6 != num2)
			{
				if (num3 < num5)
				{
					do
					{
						this.Method2910(num6, this.int16Array4);
					}
					while (--num3 != 0);
				}
				else if (num6 != 0)
				{
					if (num6 != num)
					{
						this.Method2910(num6, this.int16Array4);
						num3--;
					}
					this.Method2910(16, this.int16Array4);
					this.Method2909(num3 - 3, 2);
				}
				else if (num3 <= 10)
				{
					this.Method2910(17, this.int16Array4);
					this.Method2909(num3 - 3, 3);
				}
				else
				{
					this.Method2910(18, this.int16Array4);
					this.Method2909(num3 - 11, 7);
				}
				num3 = 0;
				num = num6;
				if (num2 == 0)
				{
					num4 = 138;
					num5 = 3;
				}
				else if (num6 == num2)
				{
					num4 = 6;
					num5 = 3;
				}
				else
				{
					num4 = 7;
					num5 = 4;
				}
			}
		}
	}

	// Token: 0x06001989 RID: 6537 RVA: 0x00087564 File Offset: 0x00085764
	internal void Method2913()
	{
		int i = 0;
		int num = 0;
		int num2 = 0;
		while (i < 7)
		{
			num2 += (int)this.int16Array6[i * 2];
			i++;
		}
		while (i < 128)
		{
			num += (int)this.int16Array6[i * 2];
			i++;
		}
		while (i < 256)
		{
			num2 += (int)this.int16Array6[i * 2];
			i++;
		}
		this.sByte = ((num2 <= GClass452.Method2141(num, 2)) ? 1 : 0);
	}

	// Token: 0x0600198A RID: 6538 RVA: 0x000875D8 File Offset: 0x000857D8
	internal int Method2914(byte[] byte_0)
	{
		int num = byte_0.Length;
		int sourceIndex = 0;
		if (byte_0 != null)
		{
			if (this.number33 == 42)
			{
				this._recoveredType12492267.number3 = GClass461.Method11313(this._recoveredType12492267.number3, byte_0, 0, byte_0.Length);
				if (num >= 3)
				{
					if (num > this.number37 - GClass453.number26)
					{
						num = this.number37 - GClass453.number26;
						sourceIndex = byte_0.Length - num;
					}
					Array.Copy(byte_0, sourceIndex, this.byteArray3, 0, num);
					this.number34 = num;
					this.number6 = num;
					this.number15 = (int)(this.byteArray3[0] & byte.MaxValue);
					this.number15 = ((this.number15 << this.number10 ^ (int)(this.byteArray3[1] & byte.MaxValue)) & this.number9);
					for (int i = 0; i <= num - 3; i++)
					{
						this.number15 = ((this.number15 << this.number10 ^ (int)(this.byteArray3[i + 2] & byte.MaxValue)) & this.number9);
						this.int16Array8[i & this.number36] = this.int16Array7[this.number15];
						this.int16Array7[this.number15] = (short)i;
					}
				}
				return 0;
			}
		}
		throw new GException15("Stream error.");
	}

	// Token: 0x0600198B RID: 6539 RVA: 0x0008771C File Offset: 0x0008591C
	internal int Method2915(GEnum90 genum90_0, GEnum86 genum86_0)
	{
		int result = 0;
		if (this._recoveredType20632275 != genum90_0)
		{
			GClass453.GClass454 gclass = GClass453.GClass454.Method2876(genum90_0);
			if (gclass._recoveredType11842261 != this._recoveredType04982277._recoveredType11842261 && this._recoveredType12492267.number8 != 0L)
			{
				result = this._recoveredType12492267.Method7082((GEnum88)1);
			}
			this._recoveredType20632275 = genum90_0;
			this._recoveredType04982277 = gclass;
			switch (this._recoveredType04982277._recoveredType11842261)
			{
			case (GEnum89)0:
				this._recoveredType04992281 = new GClass453.GDelegate68(this.Method2892);
				break;
			case (GEnum89)1:
				this._recoveredType04992281 = new GClass453.GDelegate68(this.Method2891);
				break;
			case (GEnum89)2:
				this._recoveredType04992281 = new GClass453.GDelegate68(this.Method2893);
				break;
			}
		}
		this._recoveredType05482276 = genum86_0;
		return result;
	}

	// Token: 0x0600198C RID: 6540 RVA: 0x000162C0 File Offset: 0x000144C0
	internal bool GetFlag2268_2916()
	{
		return this.flag2;
	}

	// Token: 0x0600198D RID: 6541 RVA: 0x000162C8 File Offset: 0x000144C8
	internal void SetFlag2268_2917(bool bool_0)
	{
		this.flag2 = bool_0;
	}

	// Token: 0x04000BC6 RID: 3014
	internal GClass456 _recoveredType12492267;

	// Token: 0x04000BC7 RID: 3015
	private bool flag2 = true;

	// Token: 0x04000BC8 RID: 3016
	internal short intValue;

	// Token: 0x04000BC9 RID: 3017
	internal int number5;

	// Token: 0x04000BCA RID: 3018
	internal short[] int16Array3 = new short[16];

	// Token: 0x04000BCB RID: 3019
	internal GClass455 _recoveredType05222272 = new GClass455();

	// Token: 0x04000BCC RID: 3020
	internal short[] int16Array4 = new short[78];

	// Token: 0x04000BCD RID: 3021
	internal int number6;

	// Token: 0x04000BCE RID: 3022
	internal GEnum90 _recoveredType20632275;

	// Token: 0x04000BCF RID: 3023
	internal GEnum86 _recoveredType05482276;

	// Token: 0x04000BD0 RID: 3024
	private GClass453.GClass454 _recoveredType04982277;

	// Token: 0x04000BD1 RID: 3025
	internal int number7;

	// Token: 0x04000BD2 RID: 3026
	internal GClass455 _recoveredType05222279 = new GClass455();

	// Token: 0x04000BD3 RID: 3027
	internal sbyte sByte;

	// Token: 0x04000BD4 RID: 3028
	private GClass453.GDelegate68 _recoveredType04992281;

	// Token: 0x04000BD5 RID: 3029
	internal sbyte[] sByteArray2 = new sbyte[573];

	// Token: 0x04000BD6 RID: 3030
	internal short[] int16Array5 = new short[122];

	// Token: 0x04000BD7 RID: 3031
	internal short[] int16Array6 = new short[GClass453.number14 * 2];

	// Token: 0x04000BD8 RID: 3032
	internal int number8;

	// Token: 0x04000BD9 RID: 3033
	internal int number9;

	// Token: 0x04000BDA RID: 3034
	internal int number10;

	// Token: 0x04000BDB RID: 3035
	internal int number11;

	// Token: 0x04000BDC RID: 3036
	internal short[] int16Array7;

	// Token: 0x04000BDD RID: 3037
	internal int[] numberArray = new int[573];

	// Token: 0x04000BDE RID: 3038
	internal int number12;

	// Token: 0x04000BDF RID: 3039
	internal int number13;

	// Token: 0x04000BE0 RID: 3040
	private static readonly int number14 = 573;

	// Token: 0x04000BE1 RID: 3041
	internal int number15;

	// Token: 0x04000BE2 RID: 3042
	internal int number16;

	// Token: 0x04000BE3 RID: 3043
	internal GClass455 _recoveredType05222296 = new GClass455();

	// Token: 0x04000BE4 RID: 3044
	internal int number17;

	// Token: 0x04000BE5 RID: 3045
	internal int number18;

	// Token: 0x04000BE6 RID: 3046
	internal int number19;

	// Token: 0x04000BE7 RID: 3047
	internal int number20;

	// Token: 0x04000BE8 RID: 3048
	internal int number21;

	// Token: 0x04000BE9 RID: 3049
	internal int number22;

	// Token: 0x04000BEA RID: 3050
	internal int number23;

	// Token: 0x04000BEB RID: 3051
	internal int number24;

	// Token: 0x04000BEC RID: 3052
	internal int number25;

	// Token: 0x04000BED RID: 3053
	internal sbyte sByte2;

	// Token: 0x04000BEE RID: 3054
	private static readonly int number26 = 262;

	// Token: 0x04000BEF RID: 3055
	internal int number27;

	// Token: 0x04000BF0 RID: 3056
	internal int number28;

	// Token: 0x04000BF1 RID: 3057
	internal byte[] byteArray2;

	// Token: 0x04000BF2 RID: 3058
	internal int number29;

	// Token: 0x04000BF3 RID: 3059
	internal short[] int16Array8;

	// Token: 0x04000BF4 RID: 3060
	internal int number30;

	// Token: 0x04000BF5 RID: 3061
	internal int number31;

	// Token: 0x04000BF6 RID: 3062
	private bool flag3;

	// Token: 0x04000BF7 RID: 3063
	internal int number32;

	// Token: 0x04000BF8 RID: 3064
	internal int number33;

	// Token: 0x04000BF9 RID: 3065
	internal int number34;

	// Token: 0x04000BFA RID: 3066
	internal int number35;

	// Token: 0x04000BFB RID: 3067
	internal int number36;

	// Token: 0x04000BFC RID: 3068
	internal int number37;

	// Token: 0x04000BFD RID: 3069
	internal byte[] byteArray3;

	// Token: 0x04000BFE RID: 3070
	internal int number38;

	// Token: 0x04000BFF RID: 3071
	private static readonly string[] textArray = new string[]
	{
		"need dictionary",
		"stream end",
		string.Empty,
		"file error",
		"stream error",
		"data error",
		"insufficient memory",
		"buffer error",
		"incompatible version",
		string.Empty
	};

	// Token: 0x02000339 RID: 825
	public sealed class GClass454
	{
		// Token: 0x0600198F RID: 6543 RVA: 0x000162D1 File Offset: 0x000144D1
		private GClass454(int int_0, int int_1, int int_2, int int_3, GEnum89 genum89_0)
		{
			this.number5 = int_0;
			this.number7 = int_1;
			this.number8 = int_2;
			this.number6 = int_3;
			this._recoveredType11842261 = genum89_0;
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x000162FE File Offset: 0x000144FE
		public static GClass453.GClass454 Method2876(GEnum90 genum90_0)
		{
			return GClass453.GClass454._recoveredType0498Array2266[(int)genum90_0];
		}

		// Token: 0x04000C00 RID: 3072
		internal GEnum89 _recoveredType11842261;

		// Token: 0x04000C01 RID: 3073
		internal int number5;

		// Token: 0x04000C02 RID: 3074
		internal int number6;

		// Token: 0x04000C03 RID: 3075
		internal int number7;

		// Token: 0x04000C04 RID: 3076
		internal int number8;

		// Token: 0x04000C05 RID: 3077
		private static GClass453.GClass454[] _recoveredType0498Array2266 = new GClass453.GClass454[]
		{
			new GClass453.GClass454(0, 0, 0, 0, (GEnum89)0),
			new GClass453.GClass454(4, 4, 8, 4, (GEnum89)1),
			new GClass453.GClass454(4, 5, 16, 8, (GEnum89)1),
			new GClass453.GClass454(4, 6, 32, 32, (GEnum89)1),
			new GClass453.GClass454(4, 4, 16, 16, (GEnum89)2),
			new GClass453.GClass454(8, 16, 32, 32, (GEnum89)2),
			new GClass453.GClass454(8, 16, 128, 128, (GEnum89)2),
			new GClass453.GClass454(8, 32, 128, 256, (GEnum89)2),
			new GClass453.GClass454(32, 128, 258, 1024, (GEnum89)2),
			new GClass453.GClass454(32, 258, 258, 4096, (GEnum89)2)
		};
	}

	// Token: 0x0200033A RID: 826
	// (Invoke) Token: 0x06001993 RID: 6547
	public delegate GEnum85 GDelegate68(GEnum88 genum88_0);
}
