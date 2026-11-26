using System;
using System.Runtime.InteropServices;

// Token: 0x0200031F RID: 799
[ComVisible(false)]
public sealed class GClass439
{
	// Token: 0x0600180C RID: 6156 RVA: 0x0007E808 File Offset: 0x0007CA08
	public int Method12418(int int_0)
	{
		if (this.number6 < int_0)
		{
			if (this.number3 == this.number4)
			{
				return -1;
			}
			uint num = this.number5;
			byte[] array = this.byteArray2;
			int num2 = this.number3;
			this.number3 = num2 + 1;
			uint num3 = array[num2] & 255U;
			byte[] array2 = this.byteArray2;
			num2 = this.number3;
			this.number3 = num2 + 1;
			this.number5 = (num | (num3 | (array2[num2] & 255U) << 8) << this.number6);
			this.number6 += 16;
		}
		return (int)((ulong)this.number5 & (ulong)((long)((1 << int_0) - 1)));
	}

	// Token: 0x0600180D RID: 6157 RVA: 0x00015356 File Offset: 0x00013556
	public void Method12419(int int_0)
	{
		this.number5 >>= int_0;
		this.number6 -= int_0;
	}

	// Token: 0x0600180E RID: 6158 RVA: 0x00015377 File Offset: 0x00013577
	public int Method12420(int int_0)
	{
		int num = this.Method12418(int_0);
		if (num >= 0)
		{
			this.Method12419(int_0);
		}
		return num;
	}

	// Token: 0x0600180F RID: 6159 RVA: 0x0001538B File Offset: 0x0001358B
	public int GetNumber9699_12421()
	{
		return this.number6;
	}

	// Token: 0x06001810 RID: 6160 RVA: 0x00015393 File Offset: 0x00013593
	public int Method12422()
	{
		return this.number4 - this.number3 + (this.number6 >> 3);
	}

	// Token: 0x06001811 RID: 6161 RVA: 0x000153AB File Offset: 0x000135AB
	public void Method12423()
	{
		this.number5 >>= (this.number6 & 7);
		this.number6 &= -8;
	}

	// Token: 0x06001812 RID: 6162 RVA: 0x000153D4 File Offset: 0x000135D4
	public bool Method12424()
	{
		return this.number3 == this.number4;
	}

	// Token: 0x06001813 RID: 6163 RVA: 0x0007E8A8 File Offset: 0x0007CAA8
	public int Method12425(byte[] byte_0, int int_0, int int_1)
	{
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zidzotuw=");
		}
		if ((this.number6 & 7) != 0)
		{
			throw new InvalidOperationException("Bit buffer is not byte aligned!");
		}
		int num = 0;
		while (this.number6 > 0 && int_1 > 0)
		{
			byte_0[int_0++] = (byte)this.number5;
			this.number5 >>= 8;
			this.number6 -= 8;
			int_1--;
			num++;
		}
		if (int_1 == 0)
		{
			return num;
		}
		int num2 = this.number4 - this.number3;
		if (int_1 > num2)
		{
			int_1 = num2;
		}
		Array.Copy(this.byteArray2, this.number3, byte_0, int_0, int_1);
		this.number3 += int_1;
		if ((this.number3 - this.number4 & 1) != 0)
		{
			byte[] array = this.byteArray2;
			int num3 = this.number3;
			this.number3 = num3 + 1;
			this.number5 = (array[num3] & 255U);
			this.number6 = 8;
		}
		return num + int_1;
	}

	// Token: 0x06001814 RID: 6164 RVA: 0x0007E99C File Offset: 0x0007CB9C
	public void Method12426()
	{
		this.number5 = 0U;
		this.number6 = 0;
		this.number4 = 0;
		this.number3 = 0;
	}

	// Token: 0x06001815 RID: 6165 RVA: 0x0007E9C8 File Offset: 0x0007CBC8
	public void Method12427(byte[] byte_0, int int_0, int int_1)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException("#=zpMJwVYM=");
		}
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zJ_sgkP4=", "Cannot be negative");
		}
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException("#=zW32YDQ0=", "Cannot be negative");
		}
		if (this.number3 < this.number4)
		{
			throw new InvalidOperationException("Old input was not completely processed");
		}
		int num = int_0 + int_1;
		if (int_0 <= num && num <= byte_0.Length)
		{
			if ((int_1 & 1) != 0)
			{
				this.number5 |= (uint)((uint)(byte_0[int_0++] & byte.MaxValue) << this.number6);
				this.number6 += 8;
			}
			this.byteArray2 = byte_0;
			this.number3 = int_0;
			this.number4 = num;
			return;
		}
		throw new ArgumentOutOfRangeException("#=zW32YDQ0=");
	}

	// Token: 0x04000B3A RID: 2874
	private byte[] byteArray2;

	// Token: 0x04000B3B RID: 2875
	private int number3;

	// Token: 0x04000B3C RID: 2876
	private int number4;

	// Token: 0x04000B3D RID: 2877
	private uint number5;

	// Token: 0x04000B3E RID: 2878
	private int number6;
}
