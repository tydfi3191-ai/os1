using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x020002EE RID: 750
[ComVisible(false)]
public sealed class GStream3 : GStream2
{
	// Token: 0x170000F4 RID: 244
	// (get) Token: 0x06001676 RID: 5750 RVA: 0x0007874C File Offset: 0x0007694C
	public override long Length
	{
		get
		{
			if (this._recoveredType23393137 == null)
			{
				throw new InvalidOperationException("No current entry");
			}
			if (this._recoveredType23393137.Method12803() < 0L)
			{
				throw new GException13("Length not available for the current entry");
			}
			return this._recoveredType23393137.Method12803();
		}
	}

	// Token: 0x06001677 RID: 5751 RVA: 0x000143CA File Offset: 0x000125CA
	public GStream3(Stream stream_0) : base(stream_0, new GClass403(true))
	{
		this._recoveredType07113135 = new GStream3.GDelegate62(this.Method4037);
	}

	// Token: 0x06001678 RID: 5752 RVA: 0x000143F6 File Offset: 0x000125F6
	public GStream3(Stream stream_0, int int_0) : base(stream_0, new GClass403(true), int_0)
	{
		this._recoveredType07113135 = new GStream3.GDelegate62(this.Method4037);
	}

	// Token: 0x06001679 RID: 5753 RVA: 0x00014423 File Offset: 0x00012623
	public string _0005_2006_2003_200B_2001_2006_2009_200B_200A_2003_200B_2007_2006_2003_200A_2002_2000_2008_2006_2008_200B_2004()
	{
		return this.text2;
	}

	// Token: 0x0600167A RID: 5754 RVA: 0x0001442B File Offset: 0x0001262B
	public void _0006_2009_2008_200B_200A_2007_2005_2001_2009_2007_2002_2009(string string_0)
	{
		this.text2 = string_0;
	}

	// Token: 0x0600167B RID: 5755 RVA: 0x00014434 File Offset: 0x00012634
	public bool _000F_2005_200A_200A_2000_200A_2005_2008_200A_2003_200A_2005_2006_2007_2000_2008_2005_200B_2009_2001_2002_200B_2006_2006_2005_2006_2007()
	{
		return this._recoveredType23393137 != null && this._recoveredType23393137.Method12793();
	}

	// Token: 0x0600167C RID: 5756 RVA: 0x00078798 File Offset: 0x00076998
	public GClass443 _0008_200A_2003_200B_2006_2003_2009_2003_2000_200B_2009_200A_200B()
	{
		if (this._recoveredType14333136 == null)
		{
			throw new InvalidOperationException("Closed.");
		}
		if (this._recoveredType23393137 != null)
		{
			this._000E_2002_2007_2000_2002_2007_200B_2002_2000_2001_2000_2003();
		}
		int num = this.inflaterInputBuffer.ReadLeInt();
		if (num <= 101010256)
		{
			if (num != 33639248 && num != 84233040 && num != 101010256)
			{
				goto IL_8F;
			}
		}
		else if (num <= 117853008)
		{
			if (num != 101075792 && num != 117853008)
			{
				goto IL_8F;
			}
		}
		else
		{
			if (num != 134695760 && num != 808471376)
			{
				goto IL_8F;
			}
			num = this.inflaterInputBuffer.ReadLeInt();
			goto IL_8F;
		}
		this.Close();
		return null;
		IL_8F:
		if (num != 67324752)
		{
			throw new GException13("Wrong Local header signature: 0x" + string.Format("{0:X}", num));
		}
		short int_ = (short)this.inflaterInputBuffer.ReadLeShort();
		this.number5 = this.inflaterInputBuffer.ReadLeShort();
		this.number4 = this.inflaterInputBuffer.ReadLeShort();
		uint num2 = (uint)this.inflaterInputBuffer.ReadLeInt();
		int num3 = this.inflaterInputBuffer.ReadLeInt();
		this.number6 = (long)this.inflaterInputBuffer.ReadLeInt();
		this.number3 = (long)this.inflaterInputBuffer.ReadLeInt();
		int num4 = this.inflaterInputBuffer.ReadLeShort();
		int num5 = this.inflaterInputBuffer.ReadLeShort();
		bool flag = (this.number5 & 1) == 1;
		byte[] byte_ = new byte[num4];
		this.inflaterInputBuffer.Method5820(byte_);
		string string_ = GClass418.Method4012(this.number5, byte_);
		this._recoveredType23393137 = new GClass443(string_, (int)int_);
		this._recoveredType23393137.SetNumber10005_12780(this.number5);
		this._recoveredType23393137.Method12810((GEnum77)this.number4);
		if ((this.number5 & 8) == 0)
		{
			this._recoveredType23393137.Method12808((long)num3 & 4294967295L);
			this._recoveredType23393137.Method12804(this.number3 & 4294967295L);
			this._recoveredType23393137.Method12806(this.number6 & 4294967295L);
			this._recoveredType23393137.SetByte10009_12778((byte)(num3 >> 24));
		}
		else
		{
			if (num3 != 0)
			{
				this._recoveredType23393137.Method12808((long)num3 & 4294967295L);
			}
			if (this.number3 != 0L)
			{
				this._recoveredType23393137.Method12804(this.number3 & 4294967295L);
			}
			if (this.number6 != 0L)
			{
				this._recoveredType23393137.Method12806(this.number6 & 4294967295L);
			}
			this._recoveredType23393137.SetByte10009_12778((byte)(num2 >> 8));
		}
		this._recoveredType23393137.Method12799((long)((ulong)num2));
		if (num5 > 0)
		{
			byte[] byte_2 = new byte[num5];
			this.inflaterInputBuffer.Method5820(byte_2);
			this._recoveredType23393137.Method12813(byte_2);
		}
		this._recoveredType23393137.Method12819(true);
		if (this._recoveredType23393137.Method12805() >= 0L)
		{
			this.number6 = this._recoveredType23393137.Method12805();
		}
		if (this._recoveredType23393137.Method12803() >= 0L)
		{
			this.number3 = this._recoveredType23393137.Method12803();
		}
		if (this.number4 == 0 && ((!flag && this.number6 != this.number3) || (flag && this.number6 - 12L != this.number3)))
		{
			throw new GException13("Stored, but compressed != uncompressed");
		}
		if (this._recoveredType23393137.Method12825())
		{
			this._recoveredType07113135 = new GStream3.GDelegate62(this.Method4039);
		}
		else
		{
			this._recoveredType07113135 = new GStream3.GDelegate62(this.Method4038);
		}
		return this._recoveredType23393137;
	}

	// Token: 0x0600167D RID: 5757 RVA: 0x00078B24 File Offset: 0x00076D24
	private void Method4035()
	{
		if (this.inflaterInputBuffer.ReadLeInt() != 134695760)
		{
			throw new GException13("Data descriptor signature not found");
		}
		this._recoveredType23393137.Method12808((long)this.inflaterInputBuffer.ReadLeInt() & 4294967295L);
		if (this._recoveredType23393137.Method12796())
		{
			this.number6 = this.inflaterInputBuffer.ReadLeLong();
			this.number3 = this.inflaterInputBuffer.ReadLeLong();
		}
		else
		{
			this.number6 = (long)this.inflaterInputBuffer.ReadLeInt();
			this.number3 = (long)this.inflaterInputBuffer.ReadLeInt();
		}
		this._recoveredType23393137.Method12806(this.number6);
		this._recoveredType23393137.Method12804(this.number3);
	}

	// Token: 0x0600167E RID: 5758 RVA: 0x00078BE8 File Offset: 0x00076DE8
	private void Method4036(bool bool_0)
	{
		base.Method5398();
		if ((this.number5 & 8) != 0)
		{
			this.Method4035();
		}
		this.number3 = 0L;
		if (bool_0 && (this._recoveredType14333136.GetNumber7041_9089() & 4294967295L) != this._recoveredType23393137.Method12807() && this._recoveredType23393137.Method12807() != -1L)
		{
			throw new GException13("CRC mismatch");
		}
		this._recoveredType14333136.SetNumber7041_9090();
		if (this.number4 == 8)
		{
			this.inflater2.Reset();
		}
		this._recoveredType23393137 = null;
	}

	// Token: 0x0600167F RID: 5759 RVA: 0x00078C88 File Offset: 0x00076E88
	public void _000E_2002_2007_2000_2002_2007_200B_2002_2000_2001_2000_2003()
	{
		if (this._recoveredType14333136 == null)
		{
			throw new InvalidOperationException("Closed");
		}
		if (this._recoveredType23393137 == null)
		{
			return;
		}
		if (this.number4 == 8)
		{
			if ((this.number5 & 8) != 0)
			{
				byte[] array = new byte[4096];
				while (this.Read(array, 0, array.Length) > 0)
				{
				}
				return;
			}
			this.number6 -= this.inflater2.GetTotalIn();
			GClass404 inflaterInputBuffer = this.inflaterInputBuffer;
			inflaterInputBuffer.SetAvailable(inflaterInputBuffer.GetAvailable() + this.inflater2.GetRemainingInput());
		}
		if ((long)this.inflaterInputBuffer.GetAvailable() > this.number6 && this.number6 >= 0L)
		{
			this.inflaterInputBuffer.SetAvailable((int)((long)this.inflaterInputBuffer.GetAvailable() - this.number6));
		}
		else
		{
			this.number6 -= (long)this.inflaterInputBuffer.GetAvailable();
			this.inflaterInputBuffer.SetAvailable(0);
			while (this.number6 != 0L)
			{
				long num = base._0002_2000_2004_2003_2000_2007_2007_2007_2007_2000_2005_2007(this.number6);
				if (num <= 0L)
				{
					throw new GException13("Zip archive ends early.");
				}
				this.number6 -= num;
			}
		}
		this.Method4036(false);
	}

	// Token: 0x06001680 RID: 5760 RVA: 0x0001444B File Offset: 0x0001264B
	public override int _0008_2008_2005_2001_2001_2006_2008_2003_2005_2001_2001_200A_2004_2002_2009_2003_2008()
	{
		if (this._recoveredType23393137 == null)
		{
			return 0;
		}
		return 1;
	}

	// Token: 0x06001681 RID: 5761 RVA: 0x00078DC4 File Offset: 0x00076FC4
	public override int ReadByte()
	{
		byte[] array = new byte[1];
		if (this.Read(array, 0, 1) <= 0)
		{
			return -1;
		}
		return (int)(array[0] & byte.MaxValue);
	}

	// Token: 0x06001682 RID: 5762 RVA: 0x00014458 File Offset: 0x00012658
	private int Method4037(byte[] byte_0, int int_0, int int_1)
	{
		throw new InvalidOperationException("Unable to read from this stream");
	}

	// Token: 0x06001683 RID: 5763 RVA: 0x00014464 File Offset: 0x00012664
	private int Method4038(byte[] byte_0, int int_0, int int_1)
	{
		throw new GException13("The compression method for this entry is not supported");
	}

	// Token: 0x06001684 RID: 5764 RVA: 0x00078DF0 File Offset: 0x00076FF0
	private int Method4039(byte[] byte_0, int int_0, int int_1)
	{
		if (!this._000F_2005_200A_200A_2000_200A_2005_2008_200A_2003_200A_2005_2006_2007_2000_2008_2005_200B_2009_2001_2002_200B_2006_2006_2005_2006_2007())
		{
			throw new GException13("Library cannot extract this entry. Version required is (" + this._recoveredType23393137.Method12792().ToString() + ")");
		}
		if (this._recoveredType23393137.Method12773())
		{
			if (this.text2 == null)
			{
				throw new GException13("No password set.");
			}
			GClass421 gclass = new GClass421();
			byte[] rgbKey = GClass420.Method7523(GClass418.Method4014(this.text2));
			this.inflaterInputBuffer.SetCryptoTransform(gclass.CreateDecryptor(rgbKey, null));
			byte[] array = new byte[12];
			this.inflaterInputBuffer.ReadClearTextBuffer(array, 0, 12);
			if (array[11] != this._recoveredType23393137.GetByte10009_12777())
			{
				throw new GException13("Invalid password");
			}
			if (this.number6 >= 12L)
			{
				this.number6 -= 12L;
			}
			else if ((this._recoveredType23393137.GetNumber10005_12779() & 8) == 0)
			{
				throw new GException13(string.Format("Entry compressed size {0} too small for encryption", this.number6));
			}
		}
		else
		{
			this.inflaterInputBuffer.SetCryptoTransform(null);
		}
		if (this.number6 <= 0L && (this.number5 & 8) == 0)
		{
			this._recoveredType07113135 = new GStream3.GDelegate62(this.Method4037);
			return 0;
		}
		if (this.number4 == 8 && this.inflaterInputBuffer.GetAvailable() > 0)
		{
			this.inflaterInputBuffer.SetInflaterInput(this.inflater2);
		}
		this._recoveredType07113135 = new GStream3.GDelegate62(this.Method4040);
		return this.Method4040(byte_0, int_0, int_1);
	}

	// Token: 0x06001685 RID: 5765 RVA: 0x00078F80 File Offset: 0x00077180
	public override int Read(byte[] array, int offset, int count)
	{
		if (array == null)
		{
			throw new ArgumentNullException("#=zpMJwVYM=");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("#=zJ_sgkP4=", "Cannot be negative");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=", "Cannot be negative");
		}
		if (array.Length - offset < count)
		{
			throw new ArgumentException("Invalid offset/count combination");
		}
		return this._recoveredType07113135(array, offset, count);
	}

	// Token: 0x06001686 RID: 5766 RVA: 0x00078FE4 File Offset: 0x000771E4
	private int Method4040(byte[] byte_0, int int_0, int int_1)
	{
		if (this._recoveredType14333136 == null)
		{
			throw new InvalidOperationException("Closed");
		}
		if (this._recoveredType23393137 == null || int_1 <= 0)
		{
			return 0;
		}
		if (int_0 + int_1 > byte_0.Length)
		{
			throw new ArgumentException("Offset + count exceeds buffer size");
		}
		bool flag = false;
		int num = this.number4;
		if (num != 0)
		{
			if (num == 8)
			{
				int_1 = base.Read(byte_0, int_0, int_1);
				if (int_1 <= 0)
				{
					if (!this.inflater2.IsFinished())
					{
						throw new GException13("Inflater not finished!");
					}
					this.inflaterInputBuffer.SetAvailable(this.inflater2.GetRemainingInput());
					if ((this.number5 & 8) == 0 && ((this.inflater2.GetTotalIn() != this.number6 && this.number6 != 4294967295L && this.number6 != -1L) || this.inflater2.GetTotalOut() != this.number3))
					{
						throw new GException13(string.Concat(new string[]
						{
							"Size mismatch: ",
							this.number6.ToString(),
							";",
							this.number3.ToString(),
							" <-> ",
							this.inflater2.GetTotalIn().ToString(),
							";",
							this.inflater2.GetTotalOut().ToString()
						}));
					}
					this.inflater2.Reset();
					flag = true;
				}
			}
		}
		else
		{
			if ((long)int_1 > this.number6 && this.number6 >= 0L)
			{
				int_1 = (int)this.number6;
			}
			if (int_1 > 0)
			{
				int_1 = this.inflaterInputBuffer.ReadClearTextBuffer(byte_0, int_0, int_1);
				if (int_1 > 0)
				{
					this.number6 -= (long)int_1;
					this.number3 -= (long)int_1;
				}
			}
			if (this.number6 == 0L)
			{
				flag = true;
			}
			else if (int_1 < 0)
			{
				throw new GException13("EOF in stored block");
			}
		}
		if (int_1 > 0)
		{
			this._recoveredType14333136.Method90912(byte_0, int_0, int_1);
		}
		if (flag)
		{
			this.Method4036(true);
		}
		return int_1;
	}

	// Token: 0x06001687 RID: 5767 RVA: 0x00014470 File Offset: 0x00012670
	public override void Close()
	{
		this._recoveredType07113135 = new GStream3.GDelegate62(this.Method4037);
		this._recoveredType14333136 = null;
		this._recoveredType23393137 = null;
		base.Close();
	}

	// Token: 0x04000A91 RID: 2705
	private GStream3.GDelegate62 _recoveredType07113135;

	// Token: 0x04000A92 RID: 2706
	private GClass422 _recoveredType14333136 = new GClass422();

	// Token: 0x04000A93 RID: 2707
	private GClass443 _recoveredType23393137;

	// Token: 0x04000A94 RID: 2708
	private long number3;

	// Token: 0x04000A95 RID: 2709
	private int number4;

	// Token: 0x04000A96 RID: 2710
	private int number5;

	// Token: 0x04000A97 RID: 2711
	private string text2;

	// Token: 0x020002EF RID: 751
	// (Invoke) Token: 0x06001689 RID: 5769
	public delegate int GDelegate62(byte[] byte_0, int int_0, int int_1);
}
