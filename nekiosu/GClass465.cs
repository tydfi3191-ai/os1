using System;

// Token: 0x02000351 RID: 849
public sealed class GClass465
{
	// Token: 0x06001A5A RID: 6746 RVA: 0x00016D2E File Offset: 0x00014F2E
	public GClass465()
	{
		this.was = new long[1];
		this.wrap = true;
	}

	// Token: 0x06001A5B RID: 6747 RVA: 0x00016D49 File Offset: 0x00014F49
	public GClass465(bool bool_0)
	{
		this.was = new long[1];
		this.wrap = true;
		this.wrap = bool_0;
	}

	// Token: 0x06001A5C RID: 6748 RVA: 0x00016D6B File Offset: 0x00014F6B
	internal int End()
	{
		if (this.blocks != null)
		{
			this.blocks.Method7508();
		}
		this.blocks = null;
		return 0;
	}

	// Token: 0x06001A5D RID: 6749 RVA: 0x0008C45C File Offset: 0x0008A65C
	internal int Inflate(GEnum88 genum88_0)
	{
		if (this.zStream.byteArray2 == null)
		{
			throw new GException15("InputBuffer is null. ");
		}
		int num = (genum88_0 == (GEnum88)4) ? -5 : 0;
		int num2 = -5;
		int number;
		for (;;)
		{
			switch (this.mode)
			{
			case 0:
			{
				if (this.zStream.number4 == 0)
				{
					return num2;
				}
				num2 = num;
				this.zStream.number4--;
				this.zStream.number8 += 1L;
				byte[] byteArray = this.zStream.byteArray2;
				GClass456 gclass = this.zStream;
				number = gclass.number6;
				gclass.number6 = number + 1;
				if (((this.method = byteArray[number]) & 15) != 8)
				{
					this.mode = 13;
					this.zStream.text = string.Format("unknown compression method (0x{0:X2})", this.method);
					this.marker = 5;
					continue;
				}
				if ((this.method >> 4) + 8 > this.wbits)
				{
					this.mode = 13;
					this.zStream.text = string.Format("invalid window size ({0})", (this.method >> 4) + 8);
					this.marker = 5;
					continue;
				}
				this.mode = 1;
				goto IL_2F7;
			}
			case 1:
				goto IL_2F7;
			case 2:
				goto IL_500;
			case 3:
				goto IL_581;
			case 4:
				goto IL_60D;
			case 5:
				goto IL_698;
			case 6:
				goto IL_72E;
			case 7:
				num2 = this.blocks.Method7509(num2);
				if (num2 == -3)
				{
					this.mode = 13;
					this.marker = 0;
					continue;
				}
				if (num2 == 0)
				{
					num2 = num;
				}
				if (num2 != 1)
				{
					return num2;
				}
				num2 = num;
				this.blocks.Method7510(this.was);
				if (!this.GetWrap())
				{
					this.mode = 12;
					continue;
				}
				this.mode = 8;
				goto IL_207;
			case 8:
				goto IL_207;
			case 9:
				goto IL_174;
			case 10:
				goto IL_E2;
			case 11:
				goto IL_2C;
			case 12:
				return 1;
			case 13:
				goto IL_764;
			}
			goto Block_18;
			IL_2C:
			if (this.zStream.number4 == 0)
			{
				return num2;
			}
			num2 = num;
			this.zStream.number4--;
			this.zStream.number8 += 1L;
			long num3 = this.need;
			byte[] byteArray2 = this.zStream.byteArray2;
			GClass456 gclass2 = this.zStream;
			number = gclass2.number6;
			gclass2.number6 = number + 1;
			this.need = num3 + (long)(byteArray2[number] & 255UL);
			if ((int)this.was[0] != (int)this.need)
			{
				this.mode = 13;
				this.zStream.text = "incorrect data check";
				this.marker = 5;
				continue;
			}
			goto IL_75A;
			IL_E2:
			if (this.zStream.number4 != 0)
			{
				num2 = num;
				this.zStream.number4--;
				this.zStream.number8 += 1L;
				long num4 = this.need;
				byte[] byteArray3 = this.zStream.byteArray2;
				GClass456 gclass3 = this.zStream;
				number = gclass3.number6;
				gclass3.number6 = number + 1;
				this.need = num4 + ((byteArray3[number] & 255L) << 8 & 65280L);
				this.mode = 11;
				goto IL_2C;
			}
			return num2;
			IL_174:
			if (this.zStream.number4 != 0)
			{
				num2 = num;
				this.zStream.number4--;
				this.zStream.number8 += 1L;
				long num5 = this.need;
				byte[] byteArray4 = this.zStream.byteArray2;
				GClass456 gclass4 = this.zStream;
				number = gclass4.number6;
				gclass4.number6 = number + 1;
				this.need = num5 + ((byteArray4[number] & 255L) << 16 & 16711680L);
				this.mode = 10;
				goto IL_E2;
			}
			return num2;
			IL_207:
			if (this.zStream.number4 != 0)
			{
				num2 = num;
				this.zStream.number4--;
				this.zStream.number8 += 1L;
				byte[] byteArray5 = this.zStream.byteArray2;
				GClass456 gclass5 = this.zStream;
				number = gclass5.number6;
				gclass5.number6 = number + 1;
				this.need = (long)((byteArray5[number] & 255) << 24 & -16777216);
				this.mode = 9;
				goto IL_174;
			}
			return num2;
			IL_2F7:
			if (this.zStream.number4 == 0)
			{
				return num2;
			}
			num2 = num;
			this.zStream.number4--;
			this.zStream.number8 += 1L;
			byte[] byteArray6 = this.zStream.byteArray2;
			GClass456 gclass6 = this.zStream;
			number = gclass6.number6;
			gclass6.number6 = number + 1;
			int num6 = byteArray6[number] & 255;
			if (((this.method << 8) + num6) % 31 != 0)
			{
				this.mode = 13;
				this.zStream.text = "incorrect header check";
				this.marker = 5;
			}
			else
			{
				if ((num6 & 32) != 0)
				{
					goto IL_4F9;
				}
				this.mode = 7;
			}
		}
		return num2;
		Block_18:
		throw new GException15("Stream error.");
		IL_4F9:
		this.mode = 2;
		IL_500:
		if (this.zStream.number4 == 0)
		{
			return num2;
		}
		num2 = num;
		this.zStream.number4--;
		this.zStream.number8 += 1L;
		byte[] byteArray7 = this.zStream.byteArray2;
		GClass456 gclass7 = this.zStream;
		number = gclass7.number6;
		gclass7.number6 = number + 1;
		this.need = (long)((byteArray7[number] & 255) << 24 & -16777216);
		this.mode = 3;
		IL_581:
		if (this.zStream.number4 == 0)
		{
			return num2;
		}
		num2 = num;
		this.zStream.number4--;
		this.zStream.number8 += 1L;
		long num7 = this.need;
		byte[] byteArray8 = this.zStream.byteArray2;
		GClass456 gclass8 = this.zStream;
		number = gclass8.number6;
		gclass8.number6 = number + 1;
		this.need = num7 + ((byteArray8[number] & 255L) << 16 & 16711680L);
		this.mode = 4;
		IL_60D:
		if (this.zStream.number4 == 0)
		{
			return num2;
		}
		num2 = num;
		this.zStream.number4--;
		this.zStream.number8 += 1L;
		long num8 = this.need;
		byte[] byteArray9 = this.zStream.byteArray2;
		GClass456 gclass9 = this.zStream;
		number = gclass9.number6;
		gclass9.number6 = number + 1;
		this.need = num8 + ((byteArray9[number] & 255L) << 8 & 65280L);
		this.mode = 5;
		IL_698:
		if (this.zStream.number4 == 0)
		{
			return num2;
		}
		this.zStream.number4--;
		this.zStream.number8 += 1L;
		long num9 = this.need;
		byte[] byteArray10 = this.zStream.byteArray2;
		GClass456 gclass10 = this.zStream;
		number = gclass10.number6;
		gclass10.number6 = number + 1;
		this.need = num9 + (long)(byteArray10[number] & 255UL);
		this.zStream.number3 = this.need;
		this.mode = 6;
		return 2;
		IL_72E:
		this.mode = 13;
		this.zStream.text = "need dictionary";
		this.marker = 0;
		return -2;
		IL_75A:
		this.mode = 12;
		return 1;
		IL_764:
		throw new GException15(string.Format("Bad state ({0})", this.zStream.text));
	}

	// Token: 0x06001A5E RID: 6750 RVA: 0x0008CBEC File Offset: 0x0008ADEC
	internal int Initialize(GClass456 gclass456_0, int int_0)
	{
		this.zStream = gclass456_0;
		this.zStream.text = null;
		this.blocks = null;
		if (int_0 >= 8 && int_0 <= 15)
		{
			this.wbits = int_0;
			this.blocks = new GClass457(gclass456_0, this.GetWrap() ? this : null, 1 << int_0);
			this.Reset();
			return 0;
		}
		this.End();
		throw new GException15("Bad window size.");
	}

	// Token: 0x06001A5F RID: 6751 RVA: 0x0008CC60 File Offset: 0x0008AE60
	internal int Reset()
	{
		GClass456 gclass = this.zStream;
		this.zStream.number9 = 0L;
		gclass.number8 = 0L;
		this.zStream.text = null;
		this.mode = ((!this.GetWrap()) ? 7 : 0);
		this.blocks.Method7510(null);
		return 0;
	}

	// Token: 0x06001A60 RID: 6752 RVA: 0x0008CCC0 File Offset: 0x0008AEC0
	internal int SetDictionary(byte[] byte_0)
	{
		int int_ = 0;
		int num = byte_0.Length;
		if (this.mode != 6)
		{
			throw new GException15("Stream error.");
		}
		if (GClass461.Method11313(1L, byte_0, 0, byte_0.Length) != this.zStream.number3)
		{
			return -3;
		}
		this.zStream.number3 = GClass461.Method11313(0L, null, 0, 0);
		if (num >= 1 << this.wbits)
		{
			num = (1 << this.wbits) - 1;
			int_ = byte_0.Length - num;
		}
		this.blocks.Method7511(byte_0, int_, num);
		this.mode = 7;
		return 0;
	}

	// Token: 0x06001A61 RID: 6753 RVA: 0x0008CD60 File Offset: 0x0008AF60
	internal int Sync()
	{
		if (this.mode != 13)
		{
			this.mode = 13;
			this.marker = 0;
		}
		int num = this.zStream.number4;
		if (num == 0)
		{
			return -5;
		}
		int num2 = this.zStream.number6;
		int num3 = this.marker;
		while (num != 0 && num3 < 4)
		{
			num3 = ((this.zStream.byteArray2[num2] != GClass465.mark[num3]) ? ((this.zStream.byteArray2[num2] == 0) ? (4 - num3) : 0) : (num3 + 1));
			num2++;
			num--;
		}
		this.zStream.number8 += (long)(num2 - this.zStream.number6);
		this.zStream.number6 = num2;
		this.zStream.number4 = num;
		this.marker = num3;
		if (num3 != 4)
		{
			return -3;
		}
		long number = this.zStream.number8;
		long number2 = this.zStream.number9;
		this.Reset();
		this.zStream.number8 = number;
		this.zStream.number9 = number2;
		this.mode = 7;
		return 0;
	}

	// Token: 0x06001A62 RID: 6754 RVA: 0x00016D88 File Offset: 0x00014F88
	internal int SyncPoint(GClass456 gclass456_0)
	{
		return this.blocks.Method7512();
	}

	// Token: 0x06001A63 RID: 6755 RVA: 0x00016D95 File Offset: 0x00014F95
	internal bool GetWrap()
	{
		return this.wrap;
	}

	// Token: 0x06001A64 RID: 6756 RVA: 0x00016D9D File Offset: 0x00014F9D
	internal void SetWrap(bool bool_0)
	{
		this.wrap = bool_0;
	}

	// Token: 0x04000C93 RID: 3219
	internal GClass456 zStream;

	// Token: 0x04000C94 RID: 3220
	private bool wrap;

	// Token: 0x04000C95 RID: 3221
	internal GClass457 blocks;

	// Token: 0x04000C96 RID: 3222
	private static byte[] mark = new byte[]
	{
		0,
		0,
		byte.MaxValue,
		byte.MaxValue
	};

	// Token: 0x04000C97 RID: 3223
	internal int marker;

	// Token: 0x04000C98 RID: 3224
	internal int method;

	// Token: 0x04000C99 RID: 3225
	internal int mode;

	// Token: 0x04000C9A RID: 3226
	internal long need;

	// Token: 0x04000C9B RID: 3227
	internal long[] was;

	// Token: 0x04000C9C RID: 3228
	internal int wbits;
}
