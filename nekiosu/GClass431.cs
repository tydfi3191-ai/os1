using System;
using System.Runtime.InteropServices;

// Token: 0x0200030E RID: 782
[ComVisible(false)]
public class GClass431
{
	// Token: 0x06001770 RID: 6000 RVA: 0x00014D9F File Offset: 0x00012F9F
	public GClass431() : this(4096)
	{
	}

	// Token: 0x06001771 RID: 6001 RVA: 0x00014DAC File Offset: 0x00012FAC
	public GClass431(int int_0)
	{
		this.byteArray2 = new byte[int_0];
	}

	// Token: 0x06001772 RID: 6002 RVA: 0x0007B52C File Offset: 0x0007972C
	public void SetNumber8068_10315()
	{
		this.number6 = 0;
		this.number4 = 0;
		this.number3 = 0;
	}

	// Token: 0x06001773 RID: 6003 RVA: 0x0007B550 File Offset: 0x00079750
	public void Method10316(int int_0)
	{
		byte[] array = this.byteArray2;
		int num = this.number4;
		this.number4 = num + 1;
		array[num] = (byte)int_0;
	}

	// Token: 0x06001774 RID: 6004 RVA: 0x0007B578 File Offset: 0x00079778
	public void Method10317(int int_0)
	{
		byte[] array = this.byteArray2;
		int num = this.number4;
		this.number4 = num + 1;
		array[num] = (byte)int_0;
		byte[] array2 = this.byteArray2;
		num = this.number4;
		this.number4 = num + 1;
		array2[num] = (byte)(int_0 >> 8);
	}

	// Token: 0x06001775 RID: 6005 RVA: 0x0007B5BC File Offset: 0x000797BC
	public void Method10318(int int_0)
	{
		byte[] array = this.byteArray2;
		int num = this.number4;
		this.number4 = num + 1;
		array[num] = (byte)int_0;
		byte[] array2 = this.byteArray2;
		num = this.number4;
		this.number4 = num + 1;
		array2[num] = (byte)(int_0 >> 8);
		byte[] array3 = this.byteArray2;
		num = this.number4;
		this.number4 = num + 1;
		array3[num] = (byte)(int_0 >> 16);
		byte[] array4 = this.byteArray2;
		num = this.number4;
		this.number4 = num + 1;
		array4[num] = (byte)(int_0 >> 24);
	}

	// Token: 0x06001776 RID: 6006 RVA: 0x00014DC0 File Offset: 0x00012FC0
	public void Method10319(byte[] byte_0, int int_0, int int_1)
	{
		Array.Copy(byte_0, int_0, this.byteArray2, this.number4, int_1);
		this.number4 += int_1;
	}

	// Token: 0x06001777 RID: 6007 RVA: 0x00014DE4 File Offset: 0x00012FE4
	public int GetNumber8071_10320()
	{
		return this.number6;
	}

	// Token: 0x06001778 RID: 6008 RVA: 0x0007B63C File Offset: 0x0007983C
	public void Method10321()
	{
		if (this.number6 > 0)
		{
			byte[] array = this.byteArray2;
			int num = this.number4;
			this.number4 = num + 1;
			array[num] = (byte)this.number5;
			if (this.number6 > 8)
			{
				byte[] array2 = this.byteArray2;
				num = this.number4;
				this.number4 = num + 1;
				array2[num] = (byte)(this.number5 >> 8);
			}
		}
		this.number5 = 0U;
		this.number6 = 0;
	}

	// Token: 0x06001779 RID: 6009 RVA: 0x0007B6AC File Offset: 0x000798AC
	public void Method10322(int int_0, int int_1)
	{
		this.number5 |= (uint)((uint)int_0 << this.number6);
		this.number6 += int_1;
		if (this.number6 >= 16)
		{
			byte[] array = this.byteArray2;
			int num = this.number4;
			this.number4 = num + 1;
			array[num] = (byte)this.number5;
			byte[] array2 = this.byteArray2;
			num = this.number4;
			this.number4 = num + 1;
			array2[num] = (byte)(this.number5 >> 8);
			this.number5 >>= 16;
			this.number6 -= 16;
		}
	}

	// Token: 0x0600177A RID: 6010 RVA: 0x0007B748 File Offset: 0x00079948
	public void Method10323(int int_0)
	{
		byte[] array = this.byteArray2;
		int num = this.number4;
		this.number4 = num + 1;
		array[num] = (byte)(int_0 >> 8);
		byte[] array2 = this.byteArray2;
		num = this.number4;
		this.number4 = num + 1;
		array2[num] = (byte)int_0;
	}

	// Token: 0x0600177B RID: 6011 RVA: 0x00014DEC File Offset: 0x00012FEC
	public bool Method10324()
	{
		return this.number4 == 0;
	}

	// Token: 0x0600177C RID: 6012 RVA: 0x0007B78C File Offset: 0x0007998C
	public int Method10325(byte[] byte_0, int int_0, int int_1)
	{
		if (this.number6 >= 8)
		{
			byte[] array = this.byteArray2;
			int num = this.number4;
			this.number4 = num + 1;
			array[num] = (byte)this.number5;
			this.number5 >>= 8;
			this.number6 -= 8;
		}
		if (int_1 > this.number4 - this.number3)
		{
			int_1 = this.number4 - this.number3;
			Array.Copy(this.byteArray2, this.number3, byte_0, int_0, int_1);
			this.number3 = 0;
			this.number4 = 0;
		}
		else
		{
			Array.Copy(this.byteArray2, this.number3, byte_0, int_0, int_1);
			this.number3 += int_1;
		}
		return int_1;
	}

	// Token: 0x0600177D RID: 6013 RVA: 0x0007B844 File Offset: 0x00079A44
	public byte[] Method10326()
	{
		byte[] array = new byte[this.number4 - this.number3];
		Array.Copy(this.byteArray2, this.number3, array, 0, array.Length);
		this.number3 = 0;
		this.number4 = 0;
		return array;
	}

	// Token: 0x04000AEF RID: 2799
	private byte[] byteArray2;

	// Token: 0x04000AF0 RID: 2800
	private int number3;

	// Token: 0x04000AF1 RID: 2801
	private int number4;

	// Token: 0x04000AF2 RID: 2802
	private uint number5;

	// Token: 0x04000AF3 RID: 2803
	private int number6;
}
