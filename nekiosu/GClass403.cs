using System;
using System.Runtime.InteropServices;

// Token: 0x020002D7 RID: 727
[ComVisible(false)]
public sealed class GClass403
{
	// Token: 0x060015BA RID: 5562 RVA: 0x00013B82 File Offset: 0x00011D82
	public GClass403() : this(false)
	{
	}

	// Token: 0x060015BB RID: 5563 RVA: 0x00013B8B File Offset: 0x00011D8B
	public GClass403(bool bool_0)
	{
		this.nowrap = bool_0;
		this.adler = new GClass427();
		this.input = new GClass439();
		this.outputWindow = new GClass434();
		this.mode = (bool_0 ? 2 : 0);
	}

	// Token: 0x060015BC RID: 5564 RVA: 0x00076728 File Offset: 0x00074928
	public void Reset()
	{
		this.mode = (this.nowrap ? 2 : 0);
		this.totalIn = 0L;
		this.totalOut = 0L;
		this.input.Method12426();
		this.outputWindow.SetNumber8410_10829();
		this.dynHeader = null;
		this.litlenTree = null;
		this.distTree = null;
		this.isLastBlock = false;
		this.adler.SetNumber7041_9090();
	}

	// Token: 0x060015BD RID: 5565 RVA: 0x000767A4 File Offset: 0x000749A4
	private bool DecodeHeader()
	{
		int num = this.input.Method12418(16);
		if (num < 0)
		{
			return false;
		}
		this.input.Method12419(16);
		num = ((num << 8 | num >> 8) & 65535);
		if (num % 31 != 0)
		{
			throw new GException12("Header checksum illegal");
		}
		if ((num & 3840) != 2048)
		{
			throw new GException12("Compression Method unknown");
		}
		if ((num & 32) == 0)
		{
			this.mode = 2;
		}
		else
		{
			this.mode = 1;
			this.neededBits = 32;
		}
		return true;
	}

	// Token: 0x060015BE RID: 5566 RVA: 0x0007682C File Offset: 0x00074A2C
	private bool DecodeDict()
	{
		while (this.neededBits > 0)
		{
			int num = this.input.Method12418(8);
			if (num < 0)
			{
				return false;
			}
			this.input.Method12419(8);
			this.readAdler = (this.readAdler << 8 | num);
			this.neededBits -= 8;
		}
		return false;
	}

	// Token: 0x060015BF RID: 5567 RVA: 0x00076884 File Offset: 0x00074A84
	private bool DecodeHuffman()
	{
		int i = this.outputWindow.Method10826();
		while (i >= 258)
		{
			switch (this.mode)
			{
			case 7:
			{
				int num;
				while (((num = this.litlenTree.Method9754(this.input)) & -256) == 0)
				{
					this.outputWindow.Method10821(num);
					if (--i < 258)
					{
						return true;
					}
				}
				if (num >= 257)
				{
					try
					{
						this.repLength = GClass403.lengthBase[num - 257];
						this.neededBits = GClass403.lengthExtraBits[num - 257];
					}
					catch (Exception)
					{
						throw new GException12("Illegal rep length code");
					}
					goto IL_AB;
				}
				if (num < 0)
				{
					return false;
				}
				this.distTree = null;
				this.litlenTree = null;
				this.mode = 2;
				return true;
			}
			case 8:
				goto IL_AB;
			case 9:
				goto IL_FB;
			case 10:
				break;
			default:
				throw new GException12("Inflater unknown mode");
			}
			IL_141:
			if (this.neededBits > 0)
			{
				this.mode = 10;
				int num2 = this.input.Method12418(this.neededBits);
				if (num2 < 0)
				{
					return false;
				}
				this.input.Method12419(this.neededBits);
				this.repDist += num2;
			}
			this.outputWindow.Method10823(this.repLength, this.repDist);
			i -= this.repLength;
			this.mode = 7;
			continue;
			IL_FB:
			int num3 = this.distTree.Method9754(this.input);
			if (num3 >= 0)
			{
				try
				{
					this.repDist = GClass403.distanceBase[num3];
					this.neededBits = GClass403.distanceExtraBits[num3];
				}
				catch (Exception)
				{
					throw new GException12("Illegal rep dist code");
				}
				goto IL_141;
			}
			return false;
			IL_AB:
			if (this.neededBits > 0)
			{
				this.mode = 8;
				int num4 = this.input.Method12418(this.neededBits);
				if (num4 < 0)
				{
					return false;
				}
				this.input.Method12419(this.neededBits);
				this.repLength += num4;
			}
			this.mode = 9;
			goto IL_FB;
		}
		return true;
	}

	// Token: 0x060015C0 RID: 5568 RVA: 0x00076AA0 File Offset: 0x00074CA0
	private bool DecodeChksum()
	{
		while (this.neededBits > 0)
		{
			int num = this.input.Method12418(8);
			if (num < 0)
			{
				return false;
			}
			this.input.Method12419(8);
			this.readAdler = (this.readAdler << 8 | num);
			this.neededBits -= 8;
		}
		if ((int)this.adler.GetNumber7041_9089() != this.readAdler)
		{
			throw new GException12("Adler chksum doesn't match: " + ((int)this.adler.GetNumber7041_9089()).ToString() + " vs. " + this.readAdler.ToString());
		}
		this.mode = 12;
		return false;
	}

	// Token: 0x060015C1 RID: 5569 RVA: 0x00076B4C File Offset: 0x00074D4C
	private bool Decode()
	{
		switch (this.mode)
		{
		case 0:
			return this.DecodeHeader();
		case 1:
			return this.DecodeDict();
		case 2:
			if (this.isLastBlock)
			{
				if (this.nowrap)
				{
					this.mode = 12;
					return false;
				}
				this.input.Method12423();
				this.neededBits = 32;
				this.mode = 11;
				return true;
			}
			else
			{
				int num = this.input.Method12418(3);
				if (num < 0)
				{
					return false;
				}
				this.input.Method12419(3);
				if ((num & 1) != 0)
				{
					this.isLastBlock = true;
				}
				switch (num >> 1)
				{
				case 0:
					this.input.Method12423();
					this.mode = 3;
					break;
				case 1:
					this.litlenTree = GClass428._recoveredType17547637;
					this.distTree = GClass428._recoveredType17547638;
					this.mode = 7;
					break;
				case 2:
					this.dynHeader = new GClass419();
					this.mode = 6;
					break;
				default:
					throw new GException12("Unknown block type " + num.ToString());
				}
				return true;
			}
			break;
		case 3:
			if ((this.uncomprLen = this.input.Method12418(16)) < 0)
			{
				return false;
			}
			this.input.Method12419(16);
			this.mode = 4;
			break;
		case 4:
			break;
		case 5:
			goto IL_1A1;
		case 6:
			if (!this.dynHeader.Method4016(this.input))
			{
				return false;
			}
			this.litlenTree = this.dynHeader.Method4017();
			this.distTree = this.dynHeader.Method4018();
			this.mode = 7;
			goto IL_227;
		case 7:
		case 8:
		case 9:
		case 10:
			goto IL_227;
		case 11:
			return this.DecodeChksum();
		case 12:
			return false;
		default:
			throw new GException12("Inflater.Decode unknown mode");
		}
		int num2 = this.input.Method12418(16);
		if (num2 < 0)
		{
			return false;
		}
		this.input.Method12419(16);
		if (num2 != (this.uncomprLen ^ 65535))
		{
			throw new GException12("broken uncompressed block");
		}
		this.mode = 5;
		IL_1A1:
		int num3 = this.outputWindow.Method10824(this.input, this.uncomprLen);
		this.uncomprLen -= num3;
		if (this.uncomprLen == 0)
		{
			this.mode = 2;
			return true;
		}
		return !this.input.Method12424();
		IL_227:
		return this.DecodeHuffman();
	}

	// Token: 0x060015C2 RID: 5570 RVA: 0x00013BC8 File Offset: 0x00011DC8
	public void Method10660(byte[] byte_0)
	{
		this.Method10660(byte_0, 0, byte_0.Length);
	}

	// Token: 0x060015C3 RID: 5571 RVA: 0x00076D90 File Offset: 0x00074F90
	public void Method10660(byte[] byte_0, int int_0, int int_1)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException("#=zpMJwVYM=");
		}
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zEcSd6Vg=");
		}
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=");
		}
		if (!this.IsNeedingDictionary())
		{
			throw new InvalidOperationException("Dictionary is not needed");
		}
		this.adler.Method90912(byte_0, int_0, int_1);
		if ((int)this.adler.GetNumber7041_9089() != this.readAdler)
		{
			throw new GException12("Wrong adler checksum");
		}
		this.adler.SetNumber7041_9090();
		this.outputWindow.Method10825(byte_0, int_0, int_1);
		this.mode = 2;
	}

	// Token: 0x060015C4 RID: 5572 RVA: 0x00013BD5 File Offset: 0x00011DD5
	public void Method10662(byte[] byte_0)
	{
		this.Method10662(byte_0, 0, byte_0.Length);
	}

	// Token: 0x060015C5 RID: 5573 RVA: 0x00013BE2 File Offset: 0x00011DE2
	public void Method10662(byte[] byte_0, int int_0, int int_1)
	{
		this.input.Method12427(byte_0, int_0, int_1);
		this.totalIn += (long)int_1;
	}

	// Token: 0x060015C6 RID: 5574 RVA: 0x00013C01 File Offset: 0x00011E01
	public int Method10664(byte[] byte_0)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException("#=zpMJwVYM=");
		}
		return this.Method10664(byte_0, 0, byte_0.Length);
	}

	// Token: 0x060015C7 RID: 5575 RVA: 0x00076E2C File Offset: 0x0007502C
	public int Method10664(byte[] byte_0, int int_0, int int_1)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException("#=zpMJwVYM=");
		}
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=", "count cannot be negative");
		}
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zJ_sgkP4=", "offset cannot be negative");
		}
		if (int_0 + int_1 > byte_0.Length)
		{
			throw new ArgumentException("count exceeds buffer bounds");
		}
		if (int_1 == 0)
		{
			if (!this.IsFinished())
			{
				this.Decode();
			}
			return 0;
		}
		int num = 0;
		for (;;)
		{
			if (this.mode != 11)
			{
				int num2 = this.outputWindow.Method10828(byte_0, int_0, int_1);
				if (num2 > 0)
				{
					this.adler.Method90912(byte_0, int_0, num2);
					int_0 += num2;
					num += num2;
					this.totalOut += (long)num2;
					int_1 -= num2;
					if (int_1 == 0)
					{
						return num;
					}
				}
			}
			if (!this.Decode())
			{
				if (this.outputWindow.GetNumber8410_10827() <= 0)
				{
					break;
				}
				if (this.mode == 11)
				{
					break;
				}
			}
		}
		return num;
	}

	// Token: 0x060015C8 RID: 5576 RVA: 0x00013C1C File Offset: 0x00011E1C
	public bool IsNeedingInput()
	{
		return this.input.Method12424();
	}

	// Token: 0x060015C9 RID: 5577 RVA: 0x00013C29 File Offset: 0x00011E29
	public bool IsNeedingDictionary()
	{
		return this.mode == 1 && this.neededBits == 0;
	}

	// Token: 0x060015CA RID: 5578 RVA: 0x00013C3F File Offset: 0x00011E3F
	public bool IsFinished()
	{
		return this.mode == 12 && this.outputWindow.GetNumber8410_10827() == 0;
	}

	// Token: 0x060015CB RID: 5579 RVA: 0x00013C5B File Offset: 0x00011E5B
	public int GetAdler()
	{
		if (!this.IsNeedingDictionary())
		{
			return (int)this.adler.GetNumber7041_9089();
		}
		return this.readAdler;
	}

	// Token: 0x060015CC RID: 5580 RVA: 0x00013C78 File Offset: 0x00011E78
	public long GetTotalOut()
	{
		return this.totalOut;
	}

	// Token: 0x060015CD RID: 5581 RVA: 0x00013C80 File Offset: 0x00011E80
	public long GetTotalIn()
	{
		return this.totalIn - (long)this.GetRemainingInput();
	}

	// Token: 0x060015CE RID: 5582 RVA: 0x00013C90 File Offset: 0x00011E90
	public int GetRemainingInput()
	{
		return this.input.Method12422();
	}

	// Token: 0x04000A41 RID: 2625
	private static readonly int[] lengthBase = new int[]
	{
		3,
		4,
		5,
		6,
		7,
		8,
		9,
		10,
		11,
		13,
		15,
		17,
		19,
		23,
		27,
		31,
		35,
		43,
		51,
		59,
		67,
		83,
		99,
		115,
		131,
		163,
		195,
		227,
		258
	};

	// Token: 0x04000A42 RID: 2626
	private static readonly int[] lengthExtraBits = new int[]
	{
		0,
		0,
		0,
		0,
		0,
		0,
		0,
		0,
		1,
		1,
		1,
		1,
		2,
		2,
		2,
		2,
		3,
		3,
		3,
		3,
		4,
		4,
		4,
		4,
		5,
		5,
		5,
		5,
		0
	};

	// Token: 0x04000A43 RID: 2627
	private static readonly int[] distanceBase = new int[]
	{
		1,
		2,
		3,
		4,
		5,
		7,
		9,
		13,
		17,
		25,
		33,
		49,
		65,
		97,
		129,
		193,
		257,
		385,
		513,
		769,
		1025,
		1537,
		2049,
		3073,
		4097,
		6145,
		8193,
		12289,
		16385,
		24577
	};

	// Token: 0x04000A44 RID: 2628
	private static readonly int[] distanceExtraBits = new int[]
	{
		0,
		0,
		0,
		0,
		1,
		1,
		2,
		2,
		3,
		3,
		4,
		4,
		5,
		5,
		6,
		6,
		7,
		7,
		8,
		8,
		9,
		9,
		10,
		10,
		11,
		11,
		12,
		12,
		13,
		13
	};

	// Token: 0x04000A45 RID: 2629
	private int mode;

	// Token: 0x04000A46 RID: 2630
	private int readAdler;

	// Token: 0x04000A47 RID: 2631
	private int neededBits;

	// Token: 0x04000A48 RID: 2632
	private int repLength;

	// Token: 0x04000A49 RID: 2633
	private int repDist;

	// Token: 0x04000A4A RID: 2634
	private int uncomprLen;

	// Token: 0x04000A4B RID: 2635
	private bool isLastBlock;

	// Token: 0x04000A4C RID: 2636
	private long totalOut;

	// Token: 0x04000A4D RID: 2637
	private long totalIn;

	// Token: 0x04000A4E RID: 2638
	private bool nowrap;

	// Token: 0x04000A4F RID: 2639
	private GClass439 input;

	// Token: 0x04000A50 RID: 2640
	private GClass434 outputWindow;

	// Token: 0x04000A51 RID: 2641
	private GClass419 dynHeader;

	// Token: 0x04000A52 RID: 2642
	private GClass428 litlenTree;

	// Token: 0x04000A53 RID: 2643
	private GClass428 distTree;

	// Token: 0x04000A54 RID: 2644
	private GClass427 adler;
}
