using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x0200020F RID: 527
[ComVisible(false)]
public sealed class GClass287 : GInterface24, GInterface26
{
	// Token: 0x06001094 RID: 4244 RVA: 0x0006777C File Offset: 0x0006597C
	public GClass287()
	{
		this.number3 = uint.MaxValue;
		int num = 0;
		while ((long)num < 4L)
		{
			this.lzmaBitTreeDecoderArray[num] = new GStruct42(6);
			num++;
		}
	}

	// Token: 0x06001095 RID: 4245 RVA: 0x00067870 File Offset: 0x00065A70
	private void Method6884(uint uint_0)
	{
		if (this.number3 != uint_0)
		{
			this.number3 = uint_0;
			this.number4 = Math.Max(this.number3, 1U);
			uint uint_ = Math.Max(this.number4, 4096U);
			this._recoveredType07885456.Method4434(uint_);
		}
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x00010ED3 File Offset: 0x0000F0D3
	private void Method6885(int int_0, int int_1)
	{
		if (int_0 > 8)
		{
			throw new GException5();
		}
		if (int_1 > 8)
		{
			throw new GException5();
		}
		this._recoveredType12075469.Method6876(int_0, int_1);
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x000678BC File Offset: 0x00065ABC
	private void Method6886(int int_0)
	{
		if (int_0 > 4)
		{
			throw new GException5();
		}
		uint num = 1U << int_0;
		this._recoveredType12095467.Method6881(num);
		this._recoveredType12095468.Method6881(num);
		this.number5 = num - 1U;
	}

	// Token: 0x06001098 RID: 4248 RVA: 0x000678FC File Offset: 0x00065AFC
	private void Method6887(Stream stream_0, Stream stream_1)
	{
		this.rangeDecoder2.Init(stream_0);
		this._recoveredType07885456.Method4435(stream_1, this.flag);
		for (uint num = 0U; num < 12U; num += 1U)
		{
			for (uint num2 = 0U; num2 <= this.number5; num2 += 1U)
			{
				uint num3 = (num << 4) + num2;
				this._recoveredType2065Array5458[(int)num3].SetNumber8943_11268();
				this._recoveredType2065Array5463[(int)num3].SetNumber8943_11268();
			}
			this._recoveredType2065Array5459[(int)num].SetNumber8943_11268();
			this._recoveredType2065Array5460[(int)num].SetNumber8943_11268();
			this._recoveredType2065Array5461[(int)num].SetNumber8943_11268();
			this._recoveredType2065Array5462[(int)num].SetNumber8943_11268();
		}
		this._recoveredType12075469.Method6877();
		for (uint num4 = 0U; num4 < 4U; num4 += 1U)
		{
			this.lzmaBitTreeDecoderArray[(int)num4].Init();
		}
		for (uint num5 = 0U; num5 < 114U; num5 += 1U)
		{
			this._recoveredType2065Array5465[(int)num5].SetNumber8943_11268();
		}
		this._recoveredType12095467.Method6882();
		this._recoveredType12095468.Method6882();
		this.lzmaBitTreeDecoder.Init();
	}

	// Token: 0x06001099 RID: 4249 RVA: 0x00067A24 File Offset: 0x00065C24
	public void Method6888(Stream stream_0, Stream stream_1, long long_0, long long_1, GInterface21 ginterface21_0)
	{
		this.Method6887(stream_0, stream_1);
		GClass298.GStruct45 gstruct = default(GClass298.GStruct45);
		gstruct.SetNumber6486_8315();
		uint num = 0U;
		uint num2 = 0U;
		uint num3 = 0U;
		uint num4 = 0U;
		ulong num5 = 0UL;
		if (0L < long_1)
		{
			if (this._recoveredType2065Array5458[(int)((int)gstruct.number << 4)].Method11269(this.rangeDecoder2) != 0U)
			{
				throw new GException6();
			}
			gstruct.Method8316();
			byte byte_ = this._recoveredType12075469.Method6879(this.rangeDecoder2, 0U, 0);
			this._recoveredType07885456.Method4440(byte_);
			num5 += 1UL;
		}
		while (num5 < (ulong)long_1)
		{
			uint num6 = (uint)((int)num5 & (int)this.number5);
			if (this._recoveredType2065Array5458[(int)((gstruct.number << 4) + num6)].Method11269(this.rangeDecoder2) == 0U)
			{
				byte byte_2 = this._recoveredType07885456.Method4441(0U);
				byte byte_3 = gstruct.Method8320() ? this._recoveredType12075469.Method6879(this.rangeDecoder2, (uint)num5, byte_2) : this._recoveredType12075469.Method6880(this.rangeDecoder2, (uint)num5, byte_2, this._recoveredType07885456.Method4441(num));
				this._recoveredType07885456.Method4440(byte_3);
				gstruct.Method8316();
				num5 += 1UL;
			}
			else
			{
				uint num8;
				if (this._recoveredType2065Array5459[(int)gstruct.number].Method11269(this.rangeDecoder2) == 1U)
				{
					if (this._recoveredType2065Array5460[(int)gstruct.number].Method11269(this.rangeDecoder2) == 0U)
					{
						if (this._recoveredType2065Array5463[(int)((gstruct.number << 4) + num6)].Method11269(this.rangeDecoder2) == 0U)
						{
							gstruct.SetNumber6486_8319();
							this._recoveredType07885456.Method4440(this._recoveredType07885456.Method4441(num));
							num5 += 1UL;
							continue;
						}
					}
					else
					{
						uint num7;
						if (this._recoveredType2065Array5461[(int)gstruct.number].Method11269(this.rangeDecoder2) == 0U)
						{
							num7 = num2;
						}
						else
						{
							if (this._recoveredType2065Array5462[(int)gstruct.number].Method11269(this.rangeDecoder2) == 0U)
							{
								num7 = num3;
							}
							else
							{
								num7 = num4;
								num4 = num3;
							}
							num3 = num2;
						}
						num2 = num;
						num = num7;
					}
					num8 = this._recoveredType12095468.Method6883(this.rangeDecoder2, num6) + 2U;
					gstruct.SetNumber6486_8318();
				}
				else
				{
					num4 = num3;
					num3 = num2;
					num2 = num;
					num8 = 2U + this._recoveredType12095467.Method6883(this.rangeDecoder2, num6);
					gstruct.SetNumber6486_8317();
					uint num9 = this.lzmaBitTreeDecoderArray[(int)GClass298.Method8321(num8)].Decode(this.rangeDecoder2);
					if (num9 >= 4U)
					{
						int num10 = (int)((num9 >> 1) - 1U);
						num = (2U | (num9 & 1U)) << num10;
						if (num9 < 14U)
						{
							num += GStruct42.Method5030(this._recoveredType2065Array5465, num - num9 - 1U, this.rangeDecoder2, num10);
						}
						else
						{
							num += this.rangeDecoder2.DecodeDirectBits(num10 - 4) << 4;
							num += this.lzmaBitTreeDecoder.Method5030(this.rangeDecoder2);
						}
					}
					else
					{
						num = num9;
					}
				}
				if ((ulong)num < (ulong)this._recoveredType07885456.number6 + num5 && num < this.number4)
				{
					this._recoveredType07885456.Method4439(num, num8);
					num5 += (ulong)num8;
				}
				else
				{
					if (num != 4294967295U)
					{
						throw new GException6();
					}
					IL_34A:
					this._recoveredType07885456.Method4438();
					this._recoveredType07885456.Method4437();
					this.rangeDecoder2.ReleaseStream();
					return;
				}
			}
		}
		goto IL_34A;
	}

	// Token: 0x0600109A RID: 4250 RVA: 0x00067D9C File Offset: 0x00065F9C
	public void Method6889(byte[] byte_0)
	{
		if (byte_0.Length < 5)
		{
			throw new GException5();
		}
		int int_ = (int)(byte_0[0] % 9);
		byte b = byte_0[0] / 9;
		int int_2 = (int)(b % 5);
		int num = (int)(b / 5);
		if (num > 4)
		{
			throw new GException5();
		}
		uint num2 = 0U;
		for (int i = 0; i < 4; i++)
		{
			num2 += (uint)((uint)byte_0[1 + i] << i * 8);
		}
		this.Method6884(num2);
		this.Method6885(int_2, int_);
		this.Method6886(num);
	}

	// Token: 0x0600109B RID: 4251 RVA: 0x00010EF6 File Offset: 0x0000F0F6
	public bool Method6890(Stream stream_0)
	{
		this.flag = true;
		return this._recoveredType07885456.Method4436(stream_0);
	}

	// Token: 0x0400080E RID: 2062
	private GClass297 _recoveredType07885456 = new GClass297();

	// Token: 0x0400080F RID: 2063
	private GClass296 rangeDecoder2 = new GClass296();

	// Token: 0x04000810 RID: 2064
	private GStruct46[] _recoveredType2065Array5458 = new GStruct46[192];

	// Token: 0x04000811 RID: 2065
	private GStruct46[] _recoveredType2065Array5459 = new GStruct46[12];

	// Token: 0x04000812 RID: 2066
	private GStruct46[] _recoveredType2065Array5460 = new GStruct46[12];

	// Token: 0x04000813 RID: 2067
	private GStruct46[] _recoveredType2065Array5461 = new GStruct46[12];

	// Token: 0x04000814 RID: 2068
	private GStruct46[] _recoveredType2065Array5462 = new GStruct46[12];

	// Token: 0x04000815 RID: 2069
	private GStruct46[] _recoveredType2065Array5463 = new GStruct46[192];

	// Token: 0x04000816 RID: 2070
	private GStruct42[] lzmaBitTreeDecoderArray = new GStruct42[4];

	// Token: 0x04000817 RID: 2071
	private GStruct46[] _recoveredType2065Array5465 = new GStruct46[114];

	// Token: 0x04000818 RID: 2072
	private GStruct42 lzmaBitTreeDecoder = new GStruct42(4);

	// Token: 0x04000819 RID: 2073
	private GClass287.GClass289 _recoveredType12095467 = new GClass287.GClass289();

	// Token: 0x0400081A RID: 2074
	private GClass287.GClass289 _recoveredType12095468 = new GClass287.GClass289();

	// Token: 0x0400081B RID: 2075
	private GClass287.GClass288 _recoveredType12075469 = new GClass287.GClass288();

	// Token: 0x0400081C RID: 2076
	private uint number3;

	// Token: 0x0400081D RID: 2077
	private uint number4;

	// Token: 0x0400081E RID: 2078
	private uint number5;

	// Token: 0x0400081F RID: 2079
	private bool flag;

	// Token: 0x02000210 RID: 528
	public sealed class GClass288
	{
		// Token: 0x0600109C RID: 4252 RVA: 0x00067E0C File Offset: 0x0006600C
		public void Method6876(int int_0, int int_1)
		{
			if (this._recoveredType1208Array5446 == null || this.number3 != int_1 || this.number4 != int_0)
			{
				this.number4 = int_0;
				this.number5 = (1U << int_0) - 1U;
				this.number3 = int_1;
				uint num = 1U << this.number3 + this.number4;
				this._recoveredType1208Array5446 = new GClass287.GClass288.GStruct43[num];
				for (uint num2 = 0U; num2 < num; num2 += 1U)
				{
					this._recoveredType1208Array5446[(int)num2].SetRecoveredType2065Array5445_6872();
				}
			}
		}

		// Token: 0x0600109D RID: 4253 RVA: 0x00067E8C File Offset: 0x0006608C
		public void Method6877()
		{
			uint num = 1U << this.number3 + this.number4;
			for (uint num2 = 0U; num2 < num; num2 += 1U)
			{
				this._recoveredType1208Array5446[(int)num2].Method6873();
			}
		}

		// Token: 0x0600109E RID: 4254 RVA: 0x00010F0B File Offset: 0x0000F10B
		private uint Method6878(uint uint_0, byte byte_0)
		{
			return ((uint_0 & this.number5) << this.number3) + (uint)(byte_0 >> 8 - this.number3);
		}

		// Token: 0x0600109F RID: 4255 RVA: 0x00010F2D File Offset: 0x0000F12D
		public byte Method6879(GClass296 gclass296_0, uint uint_0, byte byte_0)
		{
			return this._recoveredType1208Array5446[(int)this.Method6878(uint_0, byte_0)].Method6874(gclass296_0);
		}

		// Token: 0x060010A0 RID: 4256 RVA: 0x00010F48 File Offset: 0x0000F148
		public byte Method6880(GClass296 gclass296_0, uint uint_0, byte byte_0, byte byte_1)
		{
			return this._recoveredType1208Array5446[(int)this.Method6878(uint_0, byte_0)].Method6875(gclass296_0, byte_1);
		}

		// Token: 0x04000820 RID: 2080
		private GClass287.GClass288.GStruct43[] _recoveredType1208Array5446;

		// Token: 0x04000821 RID: 2081
		private int number3;

		// Token: 0x04000822 RID: 2082
		private int number4;

		// Token: 0x04000823 RID: 2083
		private uint number5;

		// Token: 0x02000211 RID: 529
		public struct GStruct43
		{
			// Token: 0x060010A2 RID: 4258 RVA: 0x00010F65 File Offset: 0x0000F165
			public void SetRecoveredType2065Array5445_6872()
			{
				this._recoveredType2065Array5445 = new GStruct46[768];
			}

			// Token: 0x060010A3 RID: 4259 RVA: 0x00067ECC File Offset: 0x000660CC
			public void Method6873()
			{
				for (int i = 0; i < 768; i++)
				{
					this._recoveredType2065Array5445[i].SetNumber8943_11268();
				}
			}

			// Token: 0x060010A4 RID: 4260 RVA: 0x00067EFC File Offset: 0x000660FC
			public byte Method6874(GClass296 gclass296_0)
			{
				uint num = 1U;
				do
				{
					num = (num << 1 | this._recoveredType2065Array5445[(int)num].Method11269(gclass296_0));
				}
				while (num < 256U);
				return (byte)num;
			}

			// Token: 0x060010A5 RID: 4261 RVA: 0x00067F2C File Offset: 0x0006612C
			public byte Method6875(GClass296 gclass296_0, byte byte_0)
			{
				uint num = 1U;
				for (;;)
				{
					uint num2 = (uint)(byte_0 >> 7 & 1);
					byte_0 = (byte)(byte_0 << 1);
					uint num3 = this._recoveredType2065Array5445[(int)((1U + num2 << 8) + num)].Method11269(gclass296_0);
					num = (num << 1 | num3);
					if (num2 != num3)
					{
						break;
					}
					if (num >= 256U)
					{
						goto IL_5C;
					}
				}
				while (num < 256U)
				{
					num = (num << 1 | this._recoveredType2065Array5445[(int)num].Method11269(gclass296_0));
				}
				IL_5C:
				return (byte)num;
			}

			// Token: 0x04000824 RID: 2084
			private GStruct46[] _recoveredType2065Array5445;
		}
	}

	// Token: 0x02000212 RID: 530
	public sealed class GClass289
	{
		// Token: 0x060010A6 RID: 4262 RVA: 0x00067F98 File Offset: 0x00066198
		public void Method6881(uint uint_0)
		{
			for (uint num = this.number2; num < uint_0; num += 1U)
			{
				this.lzmaBitTreeDecoderArray[(int)num] = new GStruct42(3);
				this.lzmaBitTreeDecoderArray2[(int)num] = new GStruct42(3);
			}
			this.number2 = uint_0;
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x00067FE4 File Offset: 0x000661E4
		public void Method6882()
		{
			this._recoveredType20655450.SetNumber8943_11268();
			for (uint num = 0U; num < this.number2; num += 1U)
			{
				this.lzmaBitTreeDecoderArray[(int)num].Init();
				this.lzmaBitTreeDecoderArray2[(int)num].Init();
			}
			this._recoveredType20655451.SetNumber8943_11268();
			this.lzmaBitTreeDecoder.Init();
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x00068048 File Offset: 0x00066248
		public uint Method6883(GClass296 gclass296_0, uint uint_0)
		{
			if (this._recoveredType20655450.Method11269(gclass296_0) == 0U)
			{
				return this.lzmaBitTreeDecoderArray[(int)uint_0].Decode(gclass296_0);
			}
			uint num = 8U;
			if (this._recoveredType20655451.Method11269(gclass296_0) == 0U)
			{
				return num + this.lzmaBitTreeDecoderArray2[(int)uint_0].Decode(gclass296_0);
			}
			num += 8U;
			return num + this.lzmaBitTreeDecoder.Decode(gclass296_0);
		}

		// Token: 0x04000825 RID: 2085
		private GStruct46 _recoveredType20655450;

		// Token: 0x04000826 RID: 2086
		private GStruct46 _recoveredType20655451;

		// Token: 0x04000827 RID: 2087
		private GStruct42[] lzmaBitTreeDecoderArray = new GStruct42[16];

		// Token: 0x04000828 RID: 2088
		private GStruct42[] lzmaBitTreeDecoderArray2 = new GStruct42[16];

		// Token: 0x04000829 RID: 2089
		private GStruct42 lzmaBitTreeDecoder = new GStruct42(8);

		// Token: 0x0400082A RID: 2090
		private uint number2;
	}
}
