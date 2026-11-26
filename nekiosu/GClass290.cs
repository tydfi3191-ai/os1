using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x02000213 RID: 531
[ComVisible(false)]
public sealed class GClass290 : GInterface22, GInterface23, GInterface26
{
	// Token: 0x060010AA RID: 4266 RVA: 0x000680B0 File Offset: 0x000662B0
	static GClass290()
	{
		int num = 2;
		GClass290.byteArray[0] = 0;
		GClass290.byteArray[1] = 1;
		for (byte b = 2; b < 22; b += 1)
		{
			uint num2 = 1U << (b >> 1) - 1;
			uint num3 = 0U;
			while (num3 < num2)
			{
				GClass290.byteArray[num] = b;
				num3 += 1U;
				num++;
			}
		}
	}

	// Token: 0x060010AB RID: 4267 RVA: 0x0006812C File Offset: 0x0006632C
	public GClass290()
	{
		int num = 0;
		while ((long)num < 4096L)
		{
			this.lzmaEncoderClosureArray[num] = new GClass290.GClass292();
			num++;
		}
		int num2 = 0;
		while ((long)num2 < 4L)
		{
			this._recoveredType2321Array3561[num2] = new GStruct47(6);
			num2++;
		}
	}

	// Token: 0x060010AC RID: 4268 RVA: 0x00010FA5 File Offset: 0x0000F1A5
	private static uint Method4550(uint uint_0)
	{
		if (uint_0 < 2048U)
		{
			return (uint)GClass290.byteArray[(int)uint_0];
		}
		if (uint_0 < 2097152U)
		{
			return (uint)(GClass290.byteArray[(int)(uint_0 >> 10)] + 20);
		}
		return (uint)(GClass290.byteArray[(int)(uint_0 >> 20)] + 40);
	}

	// Token: 0x060010AD RID: 4269 RVA: 0x00010FDA File Offset: 0x0000F1DA
	private static uint Method4551(uint uint_0)
	{
		if (uint_0 < 131072U)
		{
			return (uint)(GClass290.byteArray[(int)(uint_0 >> 6)] + 12);
		}
		if (uint_0 < 134217728U)
		{
			return (uint)(GClass290.byteArray[(int)(uint_0 >> 16)] + 32);
		}
		return (uint)(GClass290.byteArray[(int)(uint_0 >> 26)] + 52);
	}

	// Token: 0x060010AE RID: 4270 RVA: 0x00068300 File Offset: 0x00066500
	private void Method4552()
	{
		this._recoveredType14753549.SetNumber6486_8315();
		this.byteValue4 = 0;
		for (uint num = 0U; num < 4U; num += 1U)
		{
			this.numberArray2[(int)num] = 0U;
		}
	}

	// Token: 0x060010AF RID: 4271 RVA: 0x00068334 File Offset: 0x00066534
	private void Method4553()
	{
		if (this._recoveredType23863553 == null)
		{
			GClass300 gclass = new GClass300();
			int int_ = 4;
			if (this._recoveredType08183590 == (GClass290.GEnum54)0)
			{
				int_ = 2;
			}
			gclass.Method7990(int_);
			this._recoveredType23863553 = gclass;
		}
		this._recoveredType08133566.Method4536(this.number20, this.number21);
		if (this.number22 != this.number23 || this.number24 != this.number10)
		{
			this._recoveredType23863553.Method7998(this.number22, 4096U, this.number10, 274U);
			this.number23 = this.number22;
			this.number24 = this.number10;
		}
	}

	// Token: 0x060010B0 RID: 4272 RVA: 0x00011014 File Offset: 0x0000F214
	private void SetFlag3591_4554(bool bool_0)
	{
		this.flag4 = bool_0;
	}

	// Token: 0x060010B1 RID: 4273 RVA: 0x000683D8 File Offset: 0x000665D8
	private void Method4555()
	{
		this.Method4552();
		this.lzmaRangeEncoder2.Init();
		for (uint num = 0U; num < 12U; num += 1U)
		{
			for (uint num2 = 0U; num2 <= this.number19; num2 += 1U)
			{
				uint num3 = (num << 4) + num2;
				this.lzmaBitModelArray[(int)num3].Init();
				this.lzmaBitModelArray6[(int)num3].Init();
			}
			this.lzmaBitModelArray2[(int)num].Init();
			this.lzmaBitModelArray3[(int)num].Init();
			this.lzmaBitModelArray4[(int)num].Init();
			this.lzmaBitModelArray5[(int)num].Init();
		}
		this._recoveredType08133566.Method4537();
		for (uint num4 = 0U; num4 < 4U; num4 += 1U)
		{
			this._recoveredType2321Array3561[(int)num4].Method12690();
		}
		for (uint num5 = 0U; num5 < 114U; num5 += 1U)
		{
			this.lzmaBitModelArray7[(int)num5].Init();
		}
		this._recoveredType08173564.Method4542(1U << this.number18);
		this._recoveredType08173565.Method4542(1U << this.number18);
		this._recoveredType23213563.Method12690();
		this.flag2 = false;
		this.number14 = 0U;
		this.number15 = 0U;
		this.number13 = 0U;
	}

	// Token: 0x060010B2 RID: 4274 RVA: 0x00068524 File Offset: 0x00066724
	private void Method4556(out uint uint_0, out uint uint_1)
	{
		uint_0 = 0U;
		uint_1 = this._recoveredType23863553.Method7999(this.numberArray3);
		if (uint_1 != 0U)
		{
			uint_0 = this.numberArray3[(int)(uint_1 - 2U)];
			if (uint_0 == this.number10)
			{
				uint_0 += this._recoveredType23863553.Method7996((int)(uint_0 - 1U), this.numberArray3[(int)(uint_1 - 1U)], 273U - uint_0);
			}
		}
		this.number13 += 1U;
	}

	// Token: 0x060010B3 RID: 4275 RVA: 0x0001101D File Offset: 0x0000F21D
	private void Method4557(uint uint_0)
	{
		if (uint_0 != 0U)
		{
			this._recoveredType23863553.Method8000(uint_0);
			this.number13 += uint_0;
		}
	}

	// Token: 0x060010B4 RID: 4276 RVA: 0x0001103C File Offset: 0x0000F23C
	private uint Method4558(GClass298.GStruct45 gstruct45_0, uint uint_0)
	{
		return this.lzmaBitModelArray3[(int)gstruct45_0.number].GetPrice0() + this.lzmaBitModelArray6[(int)((gstruct45_0.number << 4) + uint_0)].GetPrice0();
	}

	// Token: 0x060010B5 RID: 4277 RVA: 0x00068598 File Offset: 0x00066798
	private uint Method4559(uint uint_0, GClass298.GStruct45 gstruct45_0, uint uint_1)
	{
		uint num;
		if (uint_0 == 0U)
		{
			num = this.lzmaBitModelArray3[(int)gstruct45_0.number].GetPrice0();
			return num + this.lzmaBitModelArray6[(int)((gstruct45_0.number << 4) + uint_1)].GetPrice1();
		}
		num = this.lzmaBitModelArray3[(int)gstruct45_0.number].GetPrice1();
		if (uint_0 == 1U)
		{
			return num + this.lzmaBitModelArray4[(int)gstruct45_0.number].GetPrice0();
		}
		num += this.lzmaBitModelArray4[(int)gstruct45_0.number].GetPrice1();
		return num + this.lzmaBitModelArray5[(int)gstruct45_0.number].GetPrice(uint_0 - 2U);
	}

	// Token: 0x060010B6 RID: 4278 RVA: 0x0001106F File Offset: 0x0000F26F
	private uint Method4560(uint uint_0, uint uint_1, GClass298.GStruct45 gstruct45_0, uint uint_2)
	{
		return this._recoveredType08173565.Method4546(uint_1 - 2U, uint_2) + this.Method4559(uint_0, gstruct45_0, uint_2);
	}

	// Token: 0x060010B7 RID: 4279 RVA: 0x00068644 File Offset: 0x00066844
	private uint Method4561(uint uint_0, uint uint_1, uint uint_2)
	{
		uint num = GClass298.Method8321(uint_1);
		return ((uint_0 >= 128U) ? (this.numberArray4[(int)((num << 6) + GClass290.Method4551(uint_0))] + this.numberArray6[(int)(uint_0 & 15U)]) : this.numberArray5[(int)(num * 128U + uint_0)]) + this._recoveredType08173564.Method4546(uint_1 - 2U, uint_2);
	}

	// Token: 0x060010B8 RID: 4280 RVA: 0x000686A0 File Offset: 0x000668A0
	private uint Method4562(out uint uint_0, uint uint_1)
	{
		this.number14 = uint_1;
		uint number = this.lzmaEncoderClosureArray[(int)uint_1].number4;
		uint number2 = this.lzmaEncoderClosureArray[(int)uint_1].number5;
		do
		{
			if (this.lzmaEncoderClosureArray[(int)uint_1].flag)
			{
				this.lzmaEncoderClosureArray[(int)number].Method4539();
				this.lzmaEncoderClosureArray[(int)number].number4 = number - 1U;
				if (this.lzmaEncoderClosureArray[(int)uint_1].flag2)
				{
					this.lzmaEncoderClosureArray[(int)(number - 1U)].flag = false;
					this.lzmaEncoderClosureArray[(int)(number - 1U)].number4 = this.lzmaEncoderClosureArray[(int)uint_1].number;
					this.lzmaEncoderClosureArray[(int)(number - 1U)].number5 = this.lzmaEncoderClosureArray[(int)uint_1].number2;
				}
			}
			uint num = number;
			uint number3 = number2;
			number2 = this.lzmaEncoderClosureArray[(int)num].number5;
			number = this.lzmaEncoderClosureArray[(int)num].number4;
			this.lzmaEncoderClosureArray[(int)num].number5 = number3;
			this.lzmaEncoderClosureArray[(int)num].number4 = uint_1;
			uint_1 = num;
		}
		while (uint_1 != 0U);
		uint_0 = this.lzmaEncoderClosureArray[0].number5;
		this.number15 = this.lzmaEncoderClosureArray[0].number4;
		return this.number15;
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x000687D4 File Offset: 0x000669D4
	private uint Method4563(uint uint_0, out uint uint_1)
	{
		if (this.number14 != this.number15)
		{
			uint result = this.lzmaEncoderClosureArray[(int)this.number15].number4 - this.number15;
			uint_1 = this.lzmaEncoderClosureArray[(int)this.number15].number5;
			this.number15 = this.lzmaEncoderClosureArray[(int)this.number15].number4;
			return result;
		}
		this.number14 = 0U;
		this.number15 = 0U;
		uint num;
		uint num2;
		if (!this.flag2)
		{
			this.Method4556(out num, out num2);
		}
		else
		{
			num = this.number11;
			num2 = this.number12;
			this.flag2 = false;
		}
		uint num3 = this._recoveredType23863553.Method7997() + 1U;
		if (num3 < 2U)
		{
			uint_1 = uint.MaxValue;
			return 1U;
		}
		if (num3 > 273U)
		{
		}
		uint num4 = 0U;
		for (uint num5 = 0U; num5 < 4U; num5 += 1U)
		{
			this.numberArray7[(int)num5] = this.numberArray2[(int)num5];
			this.numberArray8[(int)num5] = this._recoveredType23863553.Method7996(-1, this.numberArray7[(int)num5], 273U);
			if (this.numberArray8[(int)num5] > this.numberArray8[(int)num4])
			{
				num4 = num5;
			}
		}
		if (this.numberArray8[(int)num4] >= this.number10)
		{
			uint_1 = num4;
			uint num6 = this.numberArray8[(int)num4];
			this.Method4557(num6 - 1U);
			return num6;
		}
		if (num >= this.number10)
		{
			uint_1 = this.numberArray3[(int)(num2 - 1U)] + 4U;
			this.Method4557(num - 1U);
			return num;
		}
		byte b = this._recoveredType23863553.Method7995(-1);
		byte b2 = this._recoveredType23863553.Method7995((int)(0U - this.numberArray2[0] - 1U - 1U));
		if (num < 2U && b != b2 && this.numberArray8[(int)num4] < 2U)
		{
			uint_1 = uint.MaxValue;
			return 1U;
		}
		this.lzmaEncoderClosureArray[0]._recoveredType14753528 = this._recoveredType14753549;
		uint num7 = uint_0 & this.number19;
		this.lzmaEncoderClosureArray[1].number3 = this.lzmaBitModelArray[(int)((this._recoveredType14753549.number << 4) + num7)].GetPrice0() + this._recoveredType08133566.Method4538(uint_0, this.byteValue4).Method4535(!this._recoveredType14753549.Method8320(), b2, b);
		this.lzmaEncoderClosureArray[1].Method4539();
		uint num8 = this.lzmaBitModelArray[(int)((this._recoveredType14753549.number << 4) + num7)].GetPrice1();
		uint num9 = num8 + this.lzmaBitModelArray2[(int)this._recoveredType14753549.number].GetPrice1();
		if (b2 == b)
		{
			uint num10 = num9 + this.Method4558(this._recoveredType14753549, num7);
			if (num10 < this.lzmaEncoderClosureArray[1].number3)
			{
				this.lzmaEncoderClosureArray[1].number3 = num10;
				this.lzmaEncoderClosureArray[1].Method4540();
			}
		}
		uint num11 = (num >= this.numberArray8[(int)num4]) ? num : this.numberArray8[(int)num4];
		if (num11 < 2U)
		{
			uint_1 = this.lzmaEncoderClosureArray[1].number5;
			return 1U;
		}
		this.lzmaEncoderClosureArray[1].number4 = 0U;
		this.lzmaEncoderClosureArray[0].number6 = this.numberArray7[0];
		this.lzmaEncoderClosureArray[0].number7 = this.numberArray7[1];
		this.lzmaEncoderClosureArray[0].number8 = this.numberArray7[2];
		this.lzmaEncoderClosureArray[0].number9 = this.numberArray7[3];
		uint num12 = num11;
		do
		{
			this.lzmaEncoderClosureArray[(int)num12--].number3 = 268435455U;
		}
		while (num12 >= 2U);
		for (uint num13 = 0U; num13 < 4U; num13 += 1U)
		{
			uint num14 = this.numberArray8[(int)num13];
			if (num14 >= 2U)
			{
				uint num15 = num9 + this.Method4559(num13, this._recoveredType14753549, num7);
				do
				{
					uint num16 = num15 + this._recoveredType08173565.Method4546(num14 - 2U, num7);
					GClass290.GClass292 gclass = this.lzmaEncoderClosureArray[(int)num14];
					if (num16 < gclass.number3)
					{
						gclass.number3 = num16;
						gclass.number4 = 0U;
						gclass.number5 = num13;
						gclass.flag = false;
					}
				}
				while ((num14 -= 1U) >= 2U);
			}
		}
		uint num17 = num8 + this.lzmaBitModelArray2[(int)this._recoveredType14753549.number].GetPrice0();
		num12 = ((this.numberArray8[0] >= 2U) ? (this.numberArray8[0] + 1U) : 2U);
		if (num12 <= num)
		{
			uint num18 = 0U;
			while (num12 > this.numberArray3[(int)num18])
			{
				num18 += 2U;
			}
			for (;;)
			{
				uint num19 = this.numberArray3[(int)(num18 + 1U)];
				uint num20 = num17 + this.Method4561(num19, num12, num7);
				GClass290.GClass292 gclass2 = this.lzmaEncoderClosureArray[(int)num12];
				if (num20 < gclass2.number3)
				{
					gclass2.number3 = num20;
					gclass2.number4 = 0U;
					gclass2.number5 = num19 + 4U;
					gclass2.flag = false;
				}
				if (num12 == this.numberArray3[(int)num18])
				{
					num18 += 2U;
					if (num18 == num2)
					{
						break;
					}
				}
				num12 += 1U;
			}
		}
		uint num21 = 0U;
		uint num22;
		for (;;)
		{
			num21 += 1U;
			if (num21 == num11)
			{
				break;
			}
			this.Method4556(out num22, out num2);
			if (num22 >= this.number10)
			{
				goto IL_FED;
			}
			uint_0 += 1U;
			uint num23 = this.lzmaEncoderClosureArray[(int)num21].number4;
			GClass298.GStruct45 recoveredType;
			if (this.lzmaEncoderClosureArray[(int)num21].flag)
			{
				num23 -= 1U;
				if (this.lzmaEncoderClosureArray[(int)num21].flag2)
				{
					recoveredType = this.lzmaEncoderClosureArray[(int)this.lzmaEncoderClosureArray[(int)num21].number]._recoveredType14753528;
					if (this.lzmaEncoderClosureArray[(int)num21].number2 < 4U)
					{
						recoveredType.SetNumber6486_8318();
					}
					else
					{
						recoveredType.SetNumber6486_8317();
					}
				}
				else
				{
					recoveredType = this.lzmaEncoderClosureArray[(int)num23]._recoveredType14753528;
				}
				recoveredType.Method8316();
			}
			else
			{
				recoveredType = this.lzmaEncoderClosureArray[(int)num23]._recoveredType14753528;
			}
			if (num23 == num21 - 1U)
			{
				if (this.lzmaEncoderClosureArray[(int)num21].Method4541())
				{
					recoveredType.SetNumber6486_8319();
				}
				else
				{
					recoveredType.Method8316();
				}
			}
			else
			{
				uint num24;
				if (this.lzmaEncoderClosureArray[(int)num21].flag && this.lzmaEncoderClosureArray[(int)num21].flag2)
				{
					num23 = this.lzmaEncoderClosureArray[(int)num21].number;
					num24 = this.lzmaEncoderClosureArray[(int)num21].number2;
					recoveredType.SetNumber6486_8318();
				}
				else
				{
					num24 = this.lzmaEncoderClosureArray[(int)num21].number5;
					if (num24 < 4U)
					{
						recoveredType.SetNumber6486_8318();
					}
					else
					{
						recoveredType.SetNumber6486_8317();
					}
				}
				GClass290.GClass292 gclass3 = this.lzmaEncoderClosureArray[(int)num23];
				switch (num24)
				{
				case 0U:
					this.numberArray7[0] = gclass3.number6;
					this.numberArray7[1] = gclass3.number7;
					this.numberArray7[2] = gclass3.number8;
					this.numberArray7[3] = gclass3.number9;
					break;
				case 1U:
					this.numberArray7[0] = gclass3.number7;
					this.numberArray7[1] = gclass3.number6;
					this.numberArray7[2] = gclass3.number8;
					this.numberArray7[3] = gclass3.number9;
					break;
				case 2U:
					this.numberArray7[0] = gclass3.number8;
					this.numberArray7[1] = gclass3.number6;
					this.numberArray7[2] = gclass3.number7;
					this.numberArray7[3] = gclass3.number9;
					break;
				case 3U:
					this.numberArray7[0] = gclass3.number9;
					this.numberArray7[1] = gclass3.number6;
					this.numberArray7[2] = gclass3.number7;
					this.numberArray7[3] = gclass3.number8;
					break;
				default:
					this.numberArray7[0] = num24 - 4U;
					this.numberArray7[1] = gclass3.number6;
					this.numberArray7[2] = gclass3.number7;
					this.numberArray7[3] = gclass3.number8;
					break;
				}
			}
			this.lzmaEncoderClosureArray[(int)num21]._recoveredType14753528 = recoveredType;
			this.lzmaEncoderClosureArray[(int)num21].number6 = this.numberArray7[0];
			this.lzmaEncoderClosureArray[(int)num21].number7 = this.numberArray7[1];
			this.lzmaEncoderClosureArray[(int)num21].number8 = this.numberArray7[2];
			this.lzmaEncoderClosureArray[(int)num21].number9 = this.numberArray7[3];
			uint number = this.lzmaEncoderClosureArray[(int)num21].number3;
			b = this._recoveredType23863553.Method7995(-1);
			b2 = this._recoveredType23863553.Method7995((int)(0U - this.numberArray7[0] - 1U - 1U));
			num7 = (uint_0 & this.number19);
			uint num25 = number + this.lzmaBitModelArray[(int)((recoveredType.number << 4) + num7)].GetPrice0() + this._recoveredType08133566.Method4538(uint_0, this._recoveredType23863553.Method7995(-2)).Method4535(!recoveredType.Method8320(), b2, b);
			GClass290.GClass292 gclass4 = this.lzmaEncoderClosureArray[(int)(num21 + 1U)];
			bool flag = false;
			if (num25 < gclass4.number3)
			{
				gclass4.number3 = num25;
				gclass4.number4 = num21;
				gclass4.Method4539();
				flag = true;
			}
			num8 = number + this.lzmaBitModelArray[(int)((recoveredType.number << 4) + num7)].GetPrice1();
			num9 = num8 + this.lzmaBitModelArray2[(int)recoveredType.number].GetPrice1();
			if (b2 == b && (gclass4.number4 >= num21 || gclass4.number5 != 0U))
			{
				uint num26 = num9 + this.Method4558(recoveredType, num7);
				if (num26 <= gclass4.number3)
				{
					gclass4.number3 = num26;
					gclass4.number4 = num21;
					gclass4.Method4540();
					flag = true;
				}
			}
			uint num27 = this._recoveredType23863553.Method7997() + 1U;
			num27 = Math.Min(4095U - num21, num27);
			num3 = num27;
			if (num3 >= 2U)
			{
				if (num3 > this.number10)
				{
					num3 = this.number10;
				}
				if (!flag && b2 != b)
				{
					uint uint_2 = Math.Min(num27 - 1U, this.number10);
					uint num28 = this._recoveredType23863553.Method7996(0, this.numberArray7[0], uint_2);
					if (num28 >= 2U)
					{
						GClass298.GStruct45 gstruct = recoveredType;
						gstruct.Method8316();
						uint num29 = uint_0 + 1U & this.number19;
						uint num30 = num25 + this.lzmaBitModelArray[(int)((gstruct.number << 4) + num29)].GetPrice1() + this.lzmaBitModelArray2[(int)gstruct.number].GetPrice1();
						uint num31 = num21 + 1U + num28;
						while (num11 < num31)
						{
							this.lzmaEncoderClosureArray[(int)(num11 += 1U)].number3 = 268435455U;
						}
						uint num32 = num30 + this.Method4560(0U, num28, gstruct, num29);
						GClass290.GClass292 gclass5 = this.lzmaEncoderClosureArray[(int)num31];
						if (num32 < gclass5.number3)
						{
							gclass5.number3 = num32;
							gclass5.number4 = num21 + 1U;
							gclass5.number5 = 0U;
							gclass5.flag = true;
							gclass5.flag2 = false;
						}
					}
				}
				uint num33 = 2U;
				for (uint num34 = 0U; num34 < 4U; num34 += 1U)
				{
					uint num35 = this._recoveredType23863553.Method7996(-1, this.numberArray7[(int)num34], num3);
					if (num35 >= 2U)
					{
						uint num36 = num35;
						for (;;)
						{
							if (num11 < num21 + num35)
							{
								this.lzmaEncoderClosureArray[(int)(num11 += 1U)].number3 = 268435455U;
							}
							else
							{
								uint num37 = num9 + this.Method4560(num34, num35, recoveredType, num7);
								GClass290.GClass292 gclass6 = this.lzmaEncoderClosureArray[(int)(num21 + num35)];
								if (num37 < gclass6.number3)
								{
									gclass6.number3 = num37;
									gclass6.number4 = num21;
									gclass6.number5 = num34;
									gclass6.flag = false;
								}
								if ((num35 -= 1U) < 2U)
								{
									break;
								}
							}
						}
						num35 = num36;
						if (num34 == 0U)
						{
							num33 = num35 + 1U;
						}
						if (num35 < num27)
						{
							uint uint_3 = Math.Min(num27 - 1U - num35, this.number10);
							uint num38 = this._recoveredType23863553.Method7996((int)num35, this.numberArray7[(int)num34], uint_3);
							if (num38 >= 2U)
							{
								GClass298.GStruct45 gstruct2 = recoveredType;
								gstruct2.SetNumber6486_8318();
								uint num39 = uint_0 + num35 & this.number19;
								uint num40 = num9 + this.Method4560(num34, num35, recoveredType, num7) + this.lzmaBitModelArray[(int)((gstruct2.number << 4) + num39)].GetPrice0() + this._recoveredType08133566.Method4538(uint_0 + num35, this._recoveredType23863553.Method7995((int)(num35 - 1U - 1U))).Method4535(true, this._recoveredType23863553.Method7995((int)(num35 - 1U - (this.numberArray7[(int)num34] + 1U))), this._recoveredType23863553.Method7995((int)(num35 - 1U)));
								gstruct2.Method8316();
								num39 = (uint_0 + num35 + 1U & this.number19);
								uint num41 = num40 + this.lzmaBitModelArray[(int)((gstruct2.number << 4) + num39)].GetPrice1() + this.lzmaBitModelArray2[(int)gstruct2.number].GetPrice1();
								uint num42 = num35 + 1U + num38;
								while (num11 < num21 + num42)
								{
									this.lzmaEncoderClosureArray[(int)(num11 += 1U)].number3 = 268435455U;
								}
								uint num43 = num41 + this.Method4560(0U, num38, gstruct2, num39);
								GClass290.GClass292 gclass7 = this.lzmaEncoderClosureArray[(int)(num21 + num42)];
								if (num43 < gclass7.number3)
								{
									gclass7.number3 = num43;
									gclass7.number4 = num21 + num35 + 1U;
									gclass7.number5 = 0U;
									gclass7.flag = true;
									gclass7.flag2 = true;
									gclass7.number = num21;
									gclass7.number2 = num34;
								}
							}
						}
					}
				}
				if (num22 > num3)
				{
					num22 = num3;
					num2 = 0U;
					while (num22 > this.numberArray3[(int)num2])
					{
						num2 += 2U;
					}
					this.numberArray3[(int)num2] = num22;
					num2 += 2U;
				}
				if (num22 >= num33)
				{
					num17 = num8 + this.lzmaBitModelArray2[(int)recoveredType.number].GetPrice0();
					while (num11 < num21 + num22)
					{
						this.lzmaEncoderClosureArray[(int)(num11 += 1U)].number3 = 268435455U;
					}
					uint num44 = 0U;
					while (num33 > this.numberArray3[(int)num44])
					{
						num44 += 2U;
					}
					uint num45 = num33;
					for (;;)
					{
						uint num46 = this.numberArray3[(int)(num44 + 1U)];
						uint num47 = num17 + this.Method4561(num46, num45, num7);
						GClass290.GClass292 gclass8 = this.lzmaEncoderClosureArray[(int)(num21 + num45)];
						if (num47 < gclass8.number3)
						{
							gclass8.number3 = num47;
							gclass8.number4 = num21;
							gclass8.number5 = num46 + 4U;
							gclass8.flag = false;
						}
						if (num45 == this.numberArray3[(int)num44])
						{
							if (num45 < num27)
							{
								uint uint_4 = Math.Min(num27 - 1U - num45, this.number10);
								uint num48 = this._recoveredType23863553.Method7996((int)num45, num46, uint_4);
								if (num48 >= 2U)
								{
									GClass298.GStruct45 gstruct3 = recoveredType;
									gstruct3.SetNumber6486_8317();
									uint num49 = uint_0 + num45 & this.number19;
									uint num50 = num47 + this.lzmaBitModelArray[(int)((gstruct3.number << 4) + num49)].GetPrice0() + this._recoveredType08133566.Method4538(uint_0 + num45, this._recoveredType23863553.Method7995((int)(num45 - 1U - 1U))).Method4535(true, this._recoveredType23863553.Method7995((int)(num45 - (num46 + 1U) - 1U)), this._recoveredType23863553.Method7995((int)(num45 - 1U)));
									gstruct3.Method8316();
									num49 = (uint_0 + num45 + 1U & this.number19);
									uint num51 = num50 + this.lzmaBitModelArray[(int)((gstruct3.number << 4) + num49)].GetPrice1() + this.lzmaBitModelArray2[(int)gstruct3.number].GetPrice1();
									uint num52 = num45 + 1U + num48;
									while (num11 < num21 + num52)
									{
										this.lzmaEncoderClosureArray[(int)(num11 += 1U)].number3 = 268435455U;
									}
									num47 = num51 + this.Method4560(0U, num48, gstruct3, num49);
									gclass8 = this.lzmaEncoderClosureArray[(int)(num21 + num52)];
									if (num47 < gclass8.number3)
									{
										gclass8.number3 = num47;
										gclass8.number4 = num21 + num45 + 1U;
										gclass8.number5 = 0U;
										gclass8.flag = true;
										gclass8.flag2 = true;
										gclass8.number = num21;
										gclass8.number2 = num46 + 4U;
									}
								}
							}
							num44 += 2U;
							if (num44 == num2)
							{
								break;
							}
						}
						num45 += 1U;
					}
				}
			}
		}
		return this.Method4562(out uint_1, num21);
		IL_FED:
		this.number12 = num2;
		this.number11 = num22;
		this.flag2 = true;
		return this.Method4562(out uint_1, num21);
	}

	// Token: 0x060010BA RID: 4282 RVA: 0x0001108C File Offset: 0x0000F28C
	private bool Method4564(uint uint_0, uint uint_1)
	{
		return uint_0 < 33554432U && uint_1 >= uint_0 << 7;
	}

	// Token: 0x060010BB RID: 4283 RVA: 0x000697F0 File Offset: 0x000679F0
	private void Method4565(uint uint_0)
	{
		if (this.flag4)
		{
			this.lzmaBitModelArray[(int)((this._recoveredType14753549.number << 4) + uint_0)].Encode(this.lzmaRangeEncoder2, 1U);
			this.lzmaBitModelArray2[(int)this._recoveredType14753549.number].Encode(this.lzmaRangeEncoder2, 0U);
			this._recoveredType14753549.SetNumber6486_8317();
			this._recoveredType08173564.Method4549(this.lzmaRangeEncoder2, 0U, uint_0);
			uint num = GClass298.Method8321(2U);
			this._recoveredType2321Array3561[(int)num].Method12691(this.lzmaRangeEncoder2, 63U);
			this.lzmaRangeEncoder2.EncodeDirectBits(67108863U, 26);
			this._recoveredType23213563.Method12692(this.lzmaRangeEncoder2, 15U);
		}
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x000110A1 File Offset: 0x0000F2A1
	private void Method4566(uint uint_0)
	{
		this.Method4568();
		this.Method4565(uint_0 & this.number19);
		this.lzmaRangeEncoder2.FlushData();
		this.lzmaRangeEncoder2.FlushStream();
	}

	// Token: 0x060010BD RID: 4285 RVA: 0x000698B4 File Offset: 0x00067AB4
	public void Method4567(out long long_0, out long long_1, out bool bool_0)
	{
		long_0 = 0L;
		long_1 = 0L;
		bool_0 = true;
		if (this.stream3 != null)
		{
			this._recoveredType23863553.Method7991(this.stream3);
			this._recoveredType23863553.Method7993();
			this.flag5 = true;
			this.stream3 = null;
			if (this.number27 != 0U)
			{
				this._recoveredType23863553.Method8000(this.number27);
			}
		}
		if (this.flag3)
		{
			return;
		}
		this.flag3 = true;
		long num = this.number25;
		if (this.number25 == 0L)
		{
			if (this._recoveredType23863553.Method7997() == 0U)
			{
				this.Method4566((uint)this.number25);
				return;
			}
			uint num2;
			uint num3;
			this.Method4556(out num2, out num3);
			uint num4 = (uint)((int)this.number25 & (int)this.number19);
			this.lzmaBitModelArray[(int)((this._recoveredType14753549.number << 4) + num4)].Encode(this.lzmaRangeEncoder2, 0U);
			this._recoveredType14753549.Method8316();
			byte byte_ = this._recoveredType23863553.Method7995((int)(0U - this.number13));
			this._recoveredType08133566.Method4538((uint)this.number25, this.byteValue4).Method4533(this.lzmaRangeEncoder2, byte_);
			this.byteValue4 = byte_;
			this.number13 -= 1U;
			this.number25 += 1L;
		}
		if (this._recoveredType23863553.Method7997() == 0U)
		{
			this.Method4566((uint)this.number25);
			return;
		}
		for (;;)
		{
			uint num6;
			uint num5 = this.Method4563((uint)this.number25, out num6);
			uint num7 = (uint)((int)this.number25 & (int)this.number19);
			uint num8 = (this._recoveredType14753549.number << 4) + num7;
			if (num5 == 1U && num6 == 4294967295U)
			{
				this.lzmaBitModelArray[(int)num8].Encode(this.lzmaRangeEncoder2, 0U);
				byte b = this._recoveredType23863553.Method7995((int)(0U - this.number13));
				GClass290.GClass291.GStruct44 gstruct = this._recoveredType08133566.Method4538((uint)this.number25, this.byteValue4);
				if (!this._recoveredType14753549.Method8320())
				{
					byte byte_2 = this._recoveredType23863553.Method7995((int)(0U - this.numberArray2[0] - 1U - this.number13));
					gstruct.Method4534(this.lzmaRangeEncoder2, byte_2, b);
				}
				else
				{
					gstruct.Method4533(this.lzmaRangeEncoder2, b);
				}
				this.byteValue4 = b;
				this._recoveredType14753549.Method8316();
			}
			else
			{
				this.lzmaBitModelArray[(int)num8].Encode(this.lzmaRangeEncoder2, 1U);
				if (num6 < 4U)
				{
					this.lzmaBitModelArray2[(int)this._recoveredType14753549.number].Encode(this.lzmaRangeEncoder2, 1U);
					if (num6 == 0U)
					{
						this.lzmaBitModelArray3[(int)this._recoveredType14753549.number].Encode(this.lzmaRangeEncoder2, 0U);
						if (num5 == 1U)
						{
							this.lzmaBitModelArray6[(int)num8].Encode(this.lzmaRangeEncoder2, 0U);
						}
						else
						{
							this.lzmaBitModelArray6[(int)num8].Encode(this.lzmaRangeEncoder2, 1U);
						}
					}
					else
					{
						this.lzmaBitModelArray3[(int)this._recoveredType14753549.number].Encode(this.lzmaRangeEncoder2, 1U);
						if (num6 == 1U)
						{
							this.lzmaBitModelArray4[(int)this._recoveredType14753549.number].Encode(this.lzmaRangeEncoder2, 0U);
						}
						else
						{
							this.lzmaBitModelArray4[(int)this._recoveredType14753549.number].Encode(this.lzmaRangeEncoder2, 1U);
							this.lzmaBitModelArray5[(int)this._recoveredType14753549.number].Encode(this.lzmaRangeEncoder2, num6 - 2U);
						}
					}
					if (num5 == 1U)
					{
						this._recoveredType14753549.SetNumber6486_8319();
					}
					else
					{
						this._recoveredType08173565.Method4549(this.lzmaRangeEncoder2, num5 - 2U, num7);
						this._recoveredType14753549.SetNumber6486_8318();
					}
					uint num9 = this.numberArray2[(int)num6];
					if (num6 != 0U)
					{
						for (uint num10 = num6; num10 >= 1U; num10 -= 1U)
						{
							this.numberArray2[(int)num10] = this.numberArray2[(int)(num10 - 1U)];
						}
						this.numberArray2[0] = num9;
					}
				}
				else
				{
					this.lzmaBitModelArray2[(int)this._recoveredType14753549.number].Encode(this.lzmaRangeEncoder2, 0U);
					this._recoveredType14753549.SetNumber6486_8317();
					this._recoveredType08173564.Method4549(this.lzmaRangeEncoder2, num5 - 2U, num7);
					num6 -= 4U;
					uint num11 = GClass290.Method4550(num6);
					uint num12 = GClass298.Method8321(num5);
					this._recoveredType2321Array3561[(int)num12].Method12691(this.lzmaRangeEncoder2, num11);
					if (num11 >= 4U)
					{
						int num13 = (int)((num11 >> 1) - 1U);
						uint num14 = (2U | (num11 & 1U)) << num13;
						uint num15 = num6 - num14;
						if (num11 < 14U)
						{
							GStruct47.Method12692(this.lzmaBitModelArray7, num14 - num11 - 1U, this.lzmaRangeEncoder2, num13, num15);
						}
						else
						{
							this.lzmaRangeEncoder2.EncodeDirectBits(num15 >> 4, num13 - 4);
							this._recoveredType23213563.Method12692(this.lzmaRangeEncoder2, num15 & 15U);
							this.number16 += 1U;
						}
					}
					uint num16 = num6;
					for (uint num17 = 3U; num17 >= 1U; num17 -= 1U)
					{
						this.numberArray2[(int)num17] = this.numberArray2[(int)(num17 - 1U)];
					}
					this.numberArray2[0] = num16;
					this.number26 += 1U;
				}
				this.byteValue4 = this._recoveredType23863553.Method7995((int)(num5 - 1U - this.number13));
			}
			this.number13 -= num5;
			this.number25 += (long)((ulong)num5);
			if (this.number13 == 0U)
			{
				if (this.number26 >= 128U)
				{
					this.Method4575();
				}
				if (this.number16 >= 16U)
				{
					this.Method4576();
				}
				long_0 = this.number25;
				long_1 = this.lzmaRangeEncoder2.GetProcessedSizeAdd();
				if (this._recoveredType23863553.Method7997() == 0U)
				{
					goto IL_5F9;
				}
				if (this.number25 - num >= 4096L)
				{
					break;
				}
			}
		}
		this.flag3 = false;
		bool_0 = false;
		return;
		IL_5F9:
		this.Method4566((uint)this.number25);
	}

	// Token: 0x060010BE RID: 4286 RVA: 0x000110CD File Offset: 0x0000F2CD
	private void Method4568()
	{
		if (this._recoveredType23863553 != null && this.flag5)
		{
			this._recoveredType23863553.Method7992();
			this.flag5 = false;
		}
	}

	// Token: 0x060010BF RID: 4287 RVA: 0x000110F1 File Offset: 0x0000F2F1
	private void Method4569(Stream stream_0)
	{
		this.lzmaRangeEncoder2.SetStream(stream_0);
	}

	// Token: 0x060010C0 RID: 4288 RVA: 0x000110FF File Offset: 0x0000F2FF
	private void Method4570()
	{
		this.lzmaRangeEncoder2.ReleaseStream();
	}

	// Token: 0x060010C1 RID: 4289 RVA: 0x0001110C File Offset: 0x0000F30C
	private void Method4571()
	{
		this.Method4568();
		this.Method4570();
	}

	// Token: 0x060010C2 RID: 4290 RVA: 0x00069ED4 File Offset: 0x000680D4
	private void Method4572(Stream stream_0, Stream stream_1, long long_0, long long_1)
	{
		this.stream3 = stream_0;
		this.flag3 = false;
		this.Method4553();
		this.Method4569(stream_1);
		this.Method4555();
		this.Method4575();
		this.Method4576();
		this._recoveredType08173564.SetNumber3546_4545(this.number10 + 1U - 2U);
		this._recoveredType08173564.Method4548(1U << this.number18);
		this._recoveredType08173565.SetNumber3546_4545(this.number10 + 1U - 2U);
		this._recoveredType08173565.Method4548(1U << this.number18);
		this.number25 = 0L;
	}

	// Token: 0x060010C3 RID: 4291 RVA: 0x00069F74 File Offset: 0x00068174
	public void Method6888(Stream stream_0, Stream stream_1, long long_0, long long_1, GInterface21 ginterface21_0)
	{
		this.flag5 = false;
		try
		{
			this.Method4572(stream_0, stream_1, long_0, long_1);
			for (;;)
			{
				long long_2;
				long long_3;
				bool flag;
				this.Method4567(out long_2, out long_3, out flag);
				if (flag)
				{
					break;
				}
				if (ginterface21_0 != null)
				{
					ginterface21_0.Method2428(long_2, long_3);
				}
			}
		}
		finally
		{
			this.Method4571();
		}
	}

	// Token: 0x060010C4 RID: 4292 RVA: 0x00069FCC File Offset: 0x000681CC
	public void Method4574(Stream stream_0)
	{
		this.byteArray2[0] = (byte)((this.number18 * 5 + this.number20) * 9 + this.number21);
		for (int i = 0; i < 4; i++)
		{
			this.byteArray2[1 + i] = (byte)(this.number22 >> 8 * i);
		}
		stream_0.Write(this.byteArray2, 0, 5);
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x0006A030 File Offset: 0x00068230
	private void Method4575()
	{
		for (uint num = 4U; num < 128U; num += 1U)
		{
			uint num2 = GClass290.Method4550(num);
			int num3 = (int)((num2 >> 1) - 1U);
			uint num4 = (2U | (num2 & 1U)) << num3;
			this.numberArray9[(int)num] = GStruct47.Method12694(this.lzmaBitModelArray7, num4 - num2 - 1U, num3, num - num4);
		}
		for (uint num5 = 0U; num5 < 4U; num5 += 1U)
		{
			GStruct47 gstruct = this._recoveredType2321Array3561[(int)num5];
			uint num6 = num5 << 6;
			for (uint num7 = 0U; num7 < this.number17; num7 += 1U)
			{
				this.numberArray4[(int)(num6 + num7)] = gstruct.Method12693(num7);
			}
			for (uint num8 = 14U; num8 < this.number17; num8 += 1U)
			{
				this.numberArray4[(int)(num6 + num8)] += (num8 >> 1) - 1U - 4U << 6;
			}
			uint num9 = num5 * 128U;
			uint num10;
			for (num10 = 0U; num10 < 4U; num10 += 1U)
			{
				this.numberArray5[(int)(num9 + num10)] = this.numberArray4[(int)(num6 + num10)];
			}
			while (num10 < 128U)
			{
				this.numberArray5[(int)(num9 + num10)] = this.numberArray4[(int)(num6 + GClass290.Method4550(num10))] + this.numberArray9[(int)num10];
				num10 += 1U;
			}
		}
		this.number26 = 0U;
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x0006A17C File Offset: 0x0006837C
	private void Method4576()
	{
		for (uint num = 0U; num < 16U; num += 1U)
		{
			this.numberArray6[(int)num] = this._recoveredType23213563.Method12694(num);
		}
		this.number16 = 0U;
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x0006A1B4 File Offset: 0x000683B4
	private static int Method4577(string string_0)
	{
		for (int i = 0; i < GClass290.textArray.Length; i++)
		{
			if (string_0 == GClass290.textArray[i])
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x0006A1E8 File Offset: 0x000683E8
	public void Method4578(GEnum55[] genum55_0, object[] object_0)
	{
		uint num = 0U;
		while ((ulong)num < (ulong)((long)object_0.Length))
		{
			object obj = object_0[(int)num];
			GEnum55 genum = genum55_0[(int)num];
			if (genum <= (GEnum55)1104)
			{
				if (genum != (GEnum55)1024)
				{
					switch (genum)
					{
					case (GEnum55)1088:
					{
						if (!(obj is int))
						{
							throw new GException5();
						}
						int num2 = (int)obj;
						if (num2 < 0 || (long)num2 > 4L)
						{
							throw new GException5();
						}
						this.number18 = num2;
						this.number19 = (1U << this.number18) - 1U;
						break;
					}
					case (GEnum55)1089:
					{
						if (!(obj is int))
						{
							throw new GException5();
						}
						int num3 = (int)obj;
						if (num3 < 0 || (long)num3 > 8L)
						{
							throw new GException5();
						}
						this.number21 = num3;
						break;
					}
					case (GEnum55)1090:
					{
						if (!(obj is int))
						{
							throw new GException5();
						}
						int num4 = (int)obj;
						if (num4 < 0 || (long)num4 > 4L)
						{
							throw new GException5();
						}
						this.number20 = num4;
						break;
					}
					default:
					{
						if (genum != (GEnum55)1104)
						{
							goto IL_28B;
						}
						if (!(obj is int))
						{
							throw new GException5();
						}
						int num5 = (int)obj;
						if (num5 < 5 || (long)num5 > 273L)
						{
							throw new GException5();
						}
						this.number10 = (uint)num5;
						break;
					}
					}
				}
				else
				{
					if (!(obj is int))
					{
						throw new GException5();
					}
					int num6 = (int)obj;
					if ((long)num6 < 1L || (long)num6 > 1073741824L)
					{
						throw new GException5();
					}
					this.number22 = (uint)num6;
					int num7 = 0;
					while ((long)num7 < 30L && (long)num6 > (long)(1UL << (num7 & 31)))
					{
						num7++;
					}
					this.number17 = (uint)(num7 * 2);
				}
			}
			else if (genum != (GEnum55)1105)
			{
				if (genum != (GEnum55)1136)
				{
					if (genum != (GEnum55)1168)
					{
						goto IL_28B;
					}
					if (!(obj is bool))
					{
						throw new GException5();
					}
					this.SetFlag3591_4554((bool)obj);
				}
			}
			else
			{
				if (!(obj is string))
				{
					throw new GException5();
				}
				GClass290.GEnum54 recoveredType = this._recoveredType08183590;
				int num8 = GClass290.Method4577(((string)obj).ToUpper());
				if (num8 < 0)
				{
					throw new GException5();
				}
				this._recoveredType08183590 = (GClass290.GEnum54)num8;
				if (this._recoveredType23863553 != null && recoveredType != this._recoveredType08183590)
				{
					this.number23 = uint.MaxValue;
					this._recoveredType23863553 = null;
				}
			}
			num += 1U;
			continue;
			IL_28B:
			throw new GException5();
		}
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x0001111A File Offset: 0x0000F31A
	public void SetNumber3599_4579(uint uint_0)
	{
		this.number27 = uint_0;
	}

	// Token: 0x0400082B RID: 2091
	private static byte[] byteArray = new byte[2048];

	// Token: 0x0400082C RID: 2092
	private GClass298.GStruct45 _recoveredType14753549;

	// Token: 0x0400082D RID: 2093
	private byte byteValue4;

	// Token: 0x0400082E RID: 2094
	private uint[] numberArray2 = new uint[4];

	// Token: 0x0400082F RID: 2095
	private GClass290.GClass292[] lzmaEncoderClosureArray = new GClass290.GClass292[4096];

	// Token: 0x04000830 RID: 2096
	private GInterface27 _recoveredType23863553;

	// Token: 0x04000831 RID: 2097
	private GClass295 lzmaRangeEncoder2 = new GClass295();

	// Token: 0x04000832 RID: 2098
	private GStruct41[] lzmaBitModelArray = new GStruct41[192];

	// Token: 0x04000833 RID: 2099
	private GStruct41[] lzmaBitModelArray2 = new GStruct41[12];

	// Token: 0x04000834 RID: 2100
	private GStruct41[] lzmaBitModelArray3 = new GStruct41[12];

	// Token: 0x04000835 RID: 2101
	private GStruct41[] lzmaBitModelArray4 = new GStruct41[12];

	// Token: 0x04000836 RID: 2102
	private GStruct41[] lzmaBitModelArray5 = new GStruct41[12];

	// Token: 0x04000837 RID: 2103
	private GStruct41[] lzmaBitModelArray6 = new GStruct41[192];

	// Token: 0x04000838 RID: 2104
	private GStruct47[] _recoveredType2321Array3561 = new GStruct47[4];

	// Token: 0x04000839 RID: 2105
	private GStruct41[] lzmaBitModelArray7 = new GStruct41[114];

	// Token: 0x0400083A RID: 2106
	private GStruct47 _recoveredType23213563 = new GStruct47(4);

	// Token: 0x0400083B RID: 2107
	private GClass290.GClass294 _recoveredType08173564 = new GClass290.GClass294();

	// Token: 0x0400083C RID: 2108
	private GClass290.GClass294 _recoveredType08173565 = new GClass290.GClass294();

	// Token: 0x0400083D RID: 2109
	private GClass290.GClass291 _recoveredType08133566 = new GClass290.GClass291();

	// Token: 0x0400083E RID: 2110
	private uint[] numberArray3 = new uint[548];

	// Token: 0x0400083F RID: 2111
	private uint number10 = 32U;

	// Token: 0x04000840 RID: 2112
	private uint number11;

	// Token: 0x04000841 RID: 2113
	private uint number12;

	// Token: 0x04000842 RID: 2114
	private uint number13;

	// Token: 0x04000843 RID: 2115
	private uint number14;

	// Token: 0x04000844 RID: 2116
	private uint number15;

	// Token: 0x04000845 RID: 2117
	private bool flag2;

	// Token: 0x04000846 RID: 2118
	private uint[] numberArray4 = new uint[256];

	// Token: 0x04000847 RID: 2119
	private uint[] numberArray5 = new uint[512];

	// Token: 0x04000848 RID: 2120
	private uint[] numberArray6 = new uint[16];

	// Token: 0x04000849 RID: 2121
	private uint number16;

	// Token: 0x0400084A RID: 2122
	private uint number17 = 44U;

	// Token: 0x0400084B RID: 2123
	private int number18 = 2;

	// Token: 0x0400084C RID: 2124
	private uint number19 = 3U;

	// Token: 0x0400084D RID: 2125
	private int number20;

	// Token: 0x0400084E RID: 2126
	private int number21 = 3;

	// Token: 0x0400084F RID: 2127
	private uint number22 = 4194304U;

	// Token: 0x04000850 RID: 2128
	private uint number23 = uint.MaxValue;

	// Token: 0x04000851 RID: 2129
	private uint number24 = uint.MaxValue;

	// Token: 0x04000852 RID: 2130
	private long number25;

	// Token: 0x04000853 RID: 2131
	private bool flag3;

	// Token: 0x04000854 RID: 2132
	private Stream stream3;

	// Token: 0x04000855 RID: 2133
	private GClass290.GEnum54 _recoveredType08183590 = (GClass290.GEnum54)1;

	// Token: 0x04000856 RID: 2134
	private bool flag4;

	// Token: 0x04000857 RID: 2135
	private bool flag5;

	// Token: 0x04000858 RID: 2136
	private uint[] numberArray7 = new uint[4];

	// Token: 0x04000859 RID: 2137
	private uint[] numberArray8 = new uint[4];

	// Token: 0x0400085A RID: 2138
	private byte[] byteArray2 = new byte[5];

	// Token: 0x0400085B RID: 2139
	private uint[] numberArray9 = new uint[128];

	// Token: 0x0400085C RID: 2140
	private uint number26;

	// Token: 0x0400085D RID: 2141
	private static string[] textArray = new string[]
	{
		"BT2",
		"BT4"
	};

	// Token: 0x0400085E RID: 2142
	private uint number27;

	// Token: 0x02000214 RID: 532
	public sealed class GClass291
	{
		// Token: 0x060010CA RID: 4298 RVA: 0x0006A498 File Offset: 0x00068698
		public void Method4536(int int_0, int int_1)
		{
			if (this._recoveredType0814Array3524 == null || this.number3 != int_1 || this.number4 != int_0)
			{
				this.number4 = int_0;
				this.number5 = (1U << int_0) - 1U;
				this.number3 = int_1;
				uint num = 1U << this.number3 + this.number4;
				this._recoveredType0814Array3524 = new GClass290.GClass291.GStruct44[num];
				for (uint num2 = 0U; num2 < num; num2 += 1U)
				{
					this._recoveredType0814Array3524[(int)num2].SetRecoveredType1495Array3523_4531();
				}
			}
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x0006A518 File Offset: 0x00068718
		public void Method4537()
		{
			uint num = 1U << this.number3 + this.number4;
			for (uint num2 = 0U; num2 < num; num2 += 1U)
			{
				this._recoveredType0814Array3524[(int)num2].Method4532();
			}
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x00011123 File Offset: 0x0000F323
		public GClass290.GClass291.GStruct44 Method4538(uint uint_0, byte byte_0)
		{
			return this._recoveredType0814Array3524[(int)(((uint_0 & this.number5) << this.number3) + (uint)(byte_0 >> 8 - this.number3))];
		}

		// Token: 0x0400085F RID: 2143
		private GClass290.GClass291.GStruct44[] _recoveredType0814Array3524;

		// Token: 0x04000860 RID: 2144
		private int number3;

		// Token: 0x04000861 RID: 2145
		private int number4;

		// Token: 0x04000862 RID: 2146
		private uint number5;

		// Token: 0x02000215 RID: 533
		public struct GStruct44
		{
			// Token: 0x060010CE RID: 4302 RVA: 0x00011150 File Offset: 0x0000F350
			public void SetRecoveredType1495Array3523_4531()
			{
				this.lzmaBitModelArray = new GStruct41[768];
			}

			// Token: 0x060010CF RID: 4303 RVA: 0x0006A558 File Offset: 0x00068758
			public void Method4532()
			{
				for (int i = 0; i < 768; i++)
				{
					this.lzmaBitModelArray[i].Init();
				}
			}

			// Token: 0x060010D0 RID: 4304 RVA: 0x0006A588 File Offset: 0x00068788
			public void Method4533(GClass295 gclass295_0, byte byte_0)
			{
				uint num = 1U;
				for (int i = 7; i >= 0; i--)
				{
					uint num2 = (uint)(byte_0 >> i & 1);
					this.lzmaBitModelArray[(int)num].Encode(gclass295_0, num2);
					num = (num << 1 | num2);
				}
			}

			// Token: 0x060010D1 RID: 4305 RVA: 0x0006A5C8 File Offset: 0x000687C8
			public void Method4534(GClass295 gclass295_0, byte byte_0, byte byte_1)
			{
				uint num = 1U;
				bool flag = true;
				for (int i = 7; i >= 0; i--)
				{
					uint num2 = (uint)(byte_1 >> i & 1);
					uint num3 = num;
					if (flag)
					{
						uint num4 = (uint)(byte_0 >> i & 1);
						num3 += 1U + num4 << 8;
						flag = (num4 == num2);
					}
					this.lzmaBitModelArray[(int)num3].Encode(gclass295_0, num2);
					num = (num << 1 | num2);
				}
			}

			// Token: 0x060010D2 RID: 4306 RVA: 0x0006A62C File Offset: 0x0006882C
			public uint Method4535(bool bool_0, byte byte_0, byte byte_1)
			{
				uint num = 0U;
				uint num2 = 1U;
				int i = 7;
				if (bool_0)
				{
					while (i >= 0)
					{
						uint num3 = (uint)(byte_0 >> i & 1);
						uint num4 = (uint)(byte_1 >> i & 1);
						num += this.lzmaBitModelArray[(int)((1U + num3 << 8) + num2)].GetPrice(num4);
						num2 = (num2 << 1 | num4);
						if (num3 != num4)
						{
							i--;
							break;
						}
						i--;
					}
				}
				while (i >= 0)
				{
					uint num5 = (uint)(byte_1 >> i & 1);
					num += this.lzmaBitModelArray[(int)num2].GetPrice(num5);
					num2 = (num2 << 1 | num5);
					i--;
				}
				return num;
			}

			// Token: 0x04000863 RID: 2147
			private GStruct41[] lzmaBitModelArray;
		}
	}

	// Token: 0x02000216 RID: 534
	public sealed class GClass292
	{
		// Token: 0x060010D3 RID: 4307 RVA: 0x00011162 File Offset: 0x0000F362
		public void Method4539()
		{
			this.number5 = uint.MaxValue;
			this.flag = false;
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x00011172 File Offset: 0x0000F372
		public void Method4540()
		{
			this.number5 = 0U;
			this.flag = false;
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x00011182 File Offset: 0x0000F382
		public bool Method4541()
		{
			return this.number5 == 0U;
		}

		// Token: 0x04000864 RID: 2148
		public GClass298.GStruct45 _recoveredType14753528;

		// Token: 0x04000865 RID: 2149
		public bool flag;

		// Token: 0x04000866 RID: 2150
		public bool flag2;

		// Token: 0x04000867 RID: 2151
		public uint number;

		// Token: 0x04000868 RID: 2152
		public uint number2;

		// Token: 0x04000869 RID: 2153
		public uint number3;

		// Token: 0x0400086A RID: 2154
		public uint number4;

		// Token: 0x0400086B RID: 2155
		public uint number5;

		// Token: 0x0400086C RID: 2156
		public uint number6;

		// Token: 0x0400086D RID: 2157
		public uint number7;

		// Token: 0x0400086E RID: 2158
		public uint number8;

		// Token: 0x0400086F RID: 2159
		public uint number9;
	}

	// Token: 0x02000217 RID: 535
	public class GClass293
	{
		// Token: 0x060010D7 RID: 4311 RVA: 0x0006A6C4 File Offset: 0x000688C4
		public GClass293()
		{
			for (uint num = 0U; num < 16U; num += 1U)
			{
				this._recoveredType2321Array3542[(int)num] = new GStruct47(3);
				this._recoveredType2321Array3543[(int)num] = new GStruct47(3);
			}
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0006A730 File Offset: 0x00068930
		public void Method4542(uint uint_0)
		{
			this.lzmaBitModel.Init();
			this.lzmaBitModel2.Init();
			for (uint num = 0U; num < uint_0; num += 1U)
			{
				this._recoveredType2321Array3542[(int)num].Method12690();
				this._recoveredType2321Array3543[(int)num].Method12690();
			}
			this._recoveredType23213544.Method12690();
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x0006A78C File Offset: 0x0006898C
		public void Method4543(GClass295 gclass295_0, uint uint_0, uint uint_1)
		{
			if (uint_0 < 8U)
			{
				this.lzmaBitModel.Encode(gclass295_0, 0U);
				this._recoveredType2321Array3542[(int)uint_1].Method12691(gclass295_0, uint_0);
				return;
			}
			uint_0 -= 8U;
			this.lzmaBitModel.Encode(gclass295_0, 1U);
			if (uint_0 < 8U)
			{
				this.lzmaBitModel2.Encode(gclass295_0, 0U);
				this._recoveredType2321Array3543[(int)uint_1].Method12691(gclass295_0, uint_0);
				return;
			}
			this.lzmaBitModel2.Encode(gclass295_0, 1U);
			this._recoveredType23213544.Method12691(gclass295_0, uint_0 - 8U);
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x0006A814 File Offset: 0x00068A14
		public void Method4544(uint uint_0, uint uint_1, uint[] uint_2, uint uint_3)
		{
			uint price = this.lzmaBitModel.GetPrice0();
			uint price2 = this.lzmaBitModel.GetPrice1();
			uint num = price2 + this.lzmaBitModel2.GetPrice0();
			uint num2 = price2 + this.lzmaBitModel2.GetPrice1();
			uint num3;
			for (num3 = 0U; num3 < 8U; num3 += 1U)
			{
				if (num3 >= uint_1)
				{
					return;
				}
				uint_2[(int)(uint_3 + num3)] = price + this._recoveredType2321Array3542[(int)uint_0].Method12693(num3);
			}
			while (num3 < 16U)
			{
				if (num3 >= uint_1)
				{
					return;
				}
				uint_2[(int)(uint_3 + num3)] = num + this._recoveredType2321Array3543[(int)uint_0].Method12693(num3 - 8U);
				num3 += 1U;
			}
			while (num3 < uint_1)
			{
				uint_2[(int)(uint_3 + num3)] = num2 + this._recoveredType23213544.Method12693(num3 - 8U - 8U);
				num3 += 1U;
			}
		}

		// Token: 0x04000870 RID: 2160
		private GStruct41 lzmaBitModel;

		// Token: 0x04000871 RID: 2161
		private GStruct41 lzmaBitModel2;

		// Token: 0x04000872 RID: 2162
		private GStruct47[] _recoveredType2321Array3542 = new GStruct47[16];

		// Token: 0x04000873 RID: 2163
		private GStruct47[] _recoveredType2321Array3543 = new GStruct47[16];

		// Token: 0x04000874 RID: 2164
		private GStruct47 _recoveredType23213544 = new GStruct47(8);
	}

	// Token: 0x02000218 RID: 536
	public sealed class GClass294 : GClass290.GClass293
	{
		// Token: 0x060010DB RID: 4315 RVA: 0x0001118D File Offset: 0x0000F38D
		public void SetNumber3546_4545(uint uint_0)
		{
			this.number3 = uint_0;
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x00011196 File Offset: 0x0000F396
		public uint Method4546(uint uint_0, uint uint_1)
		{
			return this.numberArray[(int)(uint_1 * 272U + uint_0)];
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x000111A8 File Offset: 0x0000F3A8
		private void Method4547(uint uint_0)
		{
			base.Method4544(uint_0, this.number3, this.numberArray, uint_0 * 272U);
			this.numberArray2[(int)uint_0] = this.number3;
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x0006A8D0 File Offset: 0x00068AD0
		public void Method4548(uint uint_0)
		{
			for (uint num = 0U; num < uint_0; num += 1U)
			{
				this.Method4547(num);
			}
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0006A8F0 File Offset: 0x00068AF0
		public void Method4549(GClass295 gclass295_0, uint uint_0, uint uint_1)
		{
			base.Method4543(gclass295_0, uint_0, uint_1);
			uint[] array = this.numberArray2;
			uint num = array[(int)uint_1] - 1U;
			array[(int)uint_1] = num;
			if (num == 0U)
			{
				this.Method4547(uint_1);
			}
		}

		// Token: 0x04000875 RID: 2165
		private uint[] numberArray = new uint[4352];

		// Token: 0x04000876 RID: 2166
		private uint number3;

		// Token: 0x04000877 RID: 2167
		private uint[] numberArray2 = new uint[16];
	}

	// Token: 0x02000219 RID: 537
	public enum GEnum54
	{

	}
}
