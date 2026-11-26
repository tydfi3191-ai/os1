using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x0200031B RID: 795
[ComVisible(false)]
public sealed class GClass438 : IDisposable
{
	// Token: 0x060017E1 RID: 6113 RVA: 0x0001507D File Offset: 0x0001327D
	public GClass438()
	{
		this.Method12218();
	}

	// Token: 0x060017E2 RID: 6114 RVA: 0x0001508B File Offset: 0x0001328B
	public GClass438(byte[] byte_0)
	{
		if (byte_0 == null)
		{
			this.byteArray2 = new byte[0];
			return;
		}
		this.byteArray2 = byte_0;
	}

	// Token: 0x060017E3 RID: 6115 RVA: 0x000150AA File Offset: 0x000132AA
	public byte[] Method12217()
	{
		if (this.Method12219() > 65535)
		{
			throw new GException13("Data exceeds maximum length");
		}
		return (byte[])this.byteArray2.Clone();
	}

	// Token: 0x060017E4 RID: 6116 RVA: 0x000150D4 File Offset: 0x000132D4
	public void Method12218()
	{
		if (this.byteArray2 == null || this.byteArray2.Length != 0)
		{
			this.byteArray2 = new byte[0];
		}
	}

	// Token: 0x060017E5 RID: 6117 RVA: 0x000150F3 File Offset: 0x000132F3
	public int Method12219()
	{
		return this.byteArray2.Length;
	}

	// Token: 0x060017E6 RID: 6118 RVA: 0x0007E3D4 File Offset: 0x0007C5D4
	public Stream Method12220(int int_0)
	{
		Stream result = null;
		if (this.Method12226(int_0))
		{
			result = new MemoryStream(this.byteArray2, this.number3, this.number5, false);
		}
		return result;
	}

	// Token: 0x060017E7 RID: 6119 RVA: 0x0007E408 File Offset: 0x0007C608
	private GInterface45 Method12221(short short_0)
	{
		GInterface45 result = null;
		if (this.Method12226((int)short_0))
		{
			result = GClass438.Method12222(short_0, this.byteArray2, this.number4, this.number5);
		}
		return result;
	}

	// Token: 0x060017E8 RID: 6120 RVA: 0x0007E43C File Offset: 0x0007C63C
	private static GInterface45 Method12222(short short_0, byte[] byte_0, int int_0, int int_1)
	{
		GInterface45 ginterface;
		if (short_0 != 10)
		{
			if (short_0 != 21589)
			{
				ginterface = new GClass440(short_0);
			}
			else
			{
				ginterface = new GClass429();
			}
		}
		else
		{
			ginterface = new GClass433();
		}
		GInterface45 ginterface2 = ginterface;
		ginterface2.Method12599(byte_0, int_0, int_1);
		return ginterface2;
	}

	// Token: 0x060017E9 RID: 6121 RVA: 0x000150FD File Offset: 0x000132FD
	public int GetNumber9559_12223()
	{
		return this.number5;
	}

	// Token: 0x060017EA RID: 6122 RVA: 0x00015105 File Offset: 0x00013305
	public int GetNumber9557_12224()
	{
		return this.number3;
	}

	// Token: 0x060017EB RID: 6123 RVA: 0x0001510D File Offset: 0x0001330D
	public int Method12225()
	{
		if (this.number4 > this.byteArray2.Length || this.number4 < 4)
		{
			throw new GException13("Find must be called before calling a Read method");
		}
		return this.number4 + this.number5 - this.number3;
	}

	// Token: 0x060017EC RID: 6124 RVA: 0x0007E478 File Offset: 0x0007C678
	public bool Method12226(int int_0)
	{
		this.number4 = this.byteArray2.Length;
		this.number5 = 0;
		this.number3 = 0;
		int num = this.number4;
		int num2 = int_0 - 1;
		while (num2 != int_0 && this.number3 < this.byteArray2.Length - 3)
		{
			num2 = this.Method12243();
			num = this.Method12243();
			if (num2 != int_0)
			{
				this.number3 += num;
			}
		}
		int num3;
		if (num2 == int_0)
		{
			num3 = ((this.number3 + num <= this.byteArray2.Length) ? 1 : 0);
			if (num3 != 0)
			{
				this.number4 = this.number3;
				this.number5 = num;
			}
		}
		else
		{
			num3 = 0;
		}
		return (byte)num3 > 0;
	}

	// Token: 0x060017ED RID: 6125 RVA: 0x00015147 File Offset: 0x00013347
	public void Method12227(GInterface45 ginterface45_0)
	{
		if (ginterface45_0 == null)
		{
			throw new ArgumentNullException("taggedData");
		}
		this.Method12227((int)ginterface45_0.GetInt169818_12597(), ginterface45_0.GetByteArray9819_12600());
	}

	// Token: 0x060017EE RID: 6126 RVA: 0x0007E520 File Offset: 0x0007C720
	public void Method12227(int int_0, byte[] byte_0)
	{
		if (int_0 > 65535 || int_0 < 0)
		{
			throw new ArgumentOutOfRangeException("#=z_jDP7DE=");
		}
		int num = (byte_0 != null) ? byte_0.Length : 0;
		if (num > 65535)
		{
			throw new ArgumentOutOfRangeException("#=zgN2OZ3w=", "exceeds maximum length");
		}
		int num2 = this.byteArray2.Length + num + 4;
		if (this.Method12226(int_0))
		{
			num2 -= this.GetNumber9559_12223() + 4;
		}
		if (num2 > 65535)
		{
			throw new GException13("Data exceeds maximum length");
		}
		this.Method12236(int_0);
		byte[] array = new byte[num2];
		this.byteArray2.CopyTo(array, 0);
		int index = this.byteArray2.Length;
		this.byteArray2 = array;
		this.Method12244(ref index, int_0);
		this.Method12244(ref index, num);
		if (byte_0 != null)
		{
			byte_0.CopyTo(array, index);
		}
	}

	// Token: 0x060017EF RID: 6127 RVA: 0x00015169 File Offset: 0x00013369
	public void SetMemoryStream9560_12229()
	{
		this.memoryStream = new MemoryStream();
	}

	// Token: 0x060017F0 RID: 6128 RVA: 0x0007E5EC File Offset: 0x0007C7EC
	public void Method12230(int int_0)
	{
		byte[] byte_ = this.memoryStream.ToArray();
		this.memoryStream = null;
		this.Method12227(int_0, byte_);
	}

	// Token: 0x060017F1 RID: 6129 RVA: 0x00015176 File Offset: 0x00013376
	public void Method12231(byte byte_0)
	{
		this.memoryStream.WriteByte(byte_0);
	}

	// Token: 0x060017F2 RID: 6130 RVA: 0x00015184 File Offset: 0x00013384
	public void Method12231(byte[] byte_0)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException("#=z6rP0_lg=");
		}
		this.memoryStream.Write(byte_0, 0, byte_0.Length);
	}

	// Token: 0x060017F3 RID: 6131 RVA: 0x000151A4 File Offset: 0x000133A4
	public void Method12233(int int_0)
	{
		this.memoryStream.WriteByte((byte)int_0);
		this.memoryStream.WriteByte((byte)(int_0 >> 8));
	}

	// Token: 0x060017F4 RID: 6132 RVA: 0x000151C2 File Offset: 0x000133C2
	public void Method12234(int int_0)
	{
		this.Method12233((int)((short)int_0));
		this.Method12233((int)((short)(int_0 >> 16)));
	}

	// Token: 0x060017F5 RID: 6133 RVA: 0x000151D7 File Offset: 0x000133D7
	public void Method12235(long long_0)
	{
		this.Method12234((int)(long_0 & 4294967295L));
		this.Method12234((int)(long_0 >> 32));
	}

	// Token: 0x060017F6 RID: 6134 RVA: 0x0007E614 File Offset: 0x0007C814
	public bool Method12236(int int_0)
	{
		bool result = false;
		if (this.Method12226(int_0))
		{
			result = true;
			int num = this.number4 - 4;
			byte[] destinationArray = new byte[this.byteArray2.Length - (this.GetNumber9559_12223() + 4)];
			Array.Copy(this.byteArray2, 0, destinationArray, 0, num);
			int num2 = num + this.GetNumber9559_12223() + 4;
			Array.Copy(this.byteArray2, num2, destinationArray, num, this.byteArray2.Length - num2);
			this.byteArray2 = destinationArray;
		}
		return result;
	}

	// Token: 0x060017F7 RID: 6135 RVA: 0x000151F6 File Offset: 0x000133F6
	public long Method12237()
	{
		this.Method12242(8);
		return ((long)this.Method12238() & 4294967295L) | (long)this.Method12238() << 32;
	}

	// Token: 0x060017F8 RID: 6136 RVA: 0x0007E688 File Offset: 0x0007C888
	public int Method12238()
	{
		this.Method12242(4);
		int result = (int)this.byteArray2[this.number3] + ((int)this.byteArray2[this.number3 + 1] << 8) + ((int)this.byteArray2[this.number3 + 2] << 16) + ((int)this.byteArray2[this.number3 + 3] << 24);
		this.number3 += 4;
		return result;
	}

	// Token: 0x060017F9 RID: 6137 RVA: 0x0001521B File Offset: 0x0001341B
	public int Method12239()
	{
		this.Method12242(2);
		int result = (int)this.byteArray2[this.number3] + ((int)this.byteArray2[this.number3 + 1] << 8);
		this.number3 += 2;
		return result;
	}

	// Token: 0x060017FA RID: 6138 RVA: 0x0007E6F0 File Offset: 0x0007C8F0
	public int Method12240()
	{
		int result = -1;
		if (this.number3 < this.byteArray2.Length && this.number4 + this.number5 > this.number3)
		{
			result = (int)this.byteArray2[this.number3];
			this.number3++;
		}
		return result;
	}

	// Token: 0x060017FB RID: 6139 RVA: 0x00015251 File Offset: 0x00013451
	public void Method12241(int int_0)
	{
		this.Method12242(int_0);
		this.number3 += int_0;
	}

	// Token: 0x060017FC RID: 6140 RVA: 0x0007E744 File Offset: 0x0007C944
	private void Method12242(int int_0)
	{
		if (this.number4 > this.byteArray2.Length || this.number4 < 4)
		{
			throw new GException13("Find must be called before calling a Read method");
		}
		if (this.number3 > this.number4 + this.number5 - int_0)
		{
			throw new GException13("End of extra data");
		}
		if (this.number3 + int_0 < 4)
		{
			throw new GException13("Cannot read before start of tag");
		}
	}

	// Token: 0x060017FD RID: 6141 RVA: 0x0007E7B0 File Offset: 0x0007C9B0
	private int Method12243()
	{
		if (this.number3 > this.byteArray2.Length - 2)
		{
			throw new GException13("End of extra data");
		}
		int result = (int)this.byteArray2[this.number3] + ((int)this.byteArray2[this.number3 + 1] << 8);
		this.number3 += 2;
		return result;
	}

	// Token: 0x060017FE RID: 6142 RVA: 0x00015268 File Offset: 0x00013468
	private void Method12244(ref int int_0, int int_1)
	{
		this.byteArray2[int_0] = (byte)int_1;
		this.byteArray2[int_0 + 1] = (byte)(int_1 >> 8);
		int_0 += 2;
	}

	// Token: 0x060017FF RID: 6143 RVA: 0x0001528A File Offset: 0x0001348A
	public void Dispose()
	{
		if (this.memoryStream != null)
		{
			this.memoryStream.Close();
		}
	}

	// Token: 0x04000B2F RID: 2863
	private int number3;

	// Token: 0x04000B30 RID: 2864
	private int number4;

	// Token: 0x04000B31 RID: 2865
	private int number5;

	// Token: 0x04000B32 RID: 2866
	private MemoryStream memoryStream;

	// Token: 0x04000B33 RID: 2867
	private byte[] byteArray2;
}
