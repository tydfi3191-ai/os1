using System;
using System.IO;
using System.Runtime.InteropServices;

// Token: 0x0200022B RID: 555
[ComVisible(false)]
public class GClass299
{
	// Token: 0x06001131 RID: 4401 RVA: 0x0006B9E8 File Offset: 0x00069BE8
	public void Method13242()
	{
		uint num = this.number17 + this.number19 - this.number20;
		if (num != 0U)
		{
			num -= 1U;
		}
		uint num2 = this.number17 + this.number22 - num;
		for (uint num3 = 0U; num3 < num2; num3 += 1U)
		{
			this.byteArray[(int)num3] = this.byteArray[(int)(num + num3)];
		}
		this.number17 -= num;
	}

	// Token: 0x06001132 RID: 4402 RVA: 0x0006BA50 File Offset: 0x00069C50
	public virtual void Method13243()
	{
		if (this.flag2)
		{
			return;
		}
		for (;;)
		{
			int num = (int)(0U - this.number17 + this.number18 - this.number22);
			if (num == 0)
			{
				break;
			}
			int num2 = this.stream2.Read(this.byteArray, (int)(this.number17 + this.number22), num);
			if (num2 == 0)
			{
				goto IL_7D;
			}
			this.number22 += (uint)num2;
			if (this.number22 >= this.number19 + this.number21)
			{
				this.number15 = this.number22 - this.number21;
			}
		}
		return;
		IL_7D:
		this.number15 = this.number22;
		if (this.number17 + this.number15 > this.number16)
		{
			this.number15 = this.number16 - this.number17;
		}
		this.flag2 = true;
	}

	// Token: 0x06001133 RID: 4403 RVA: 0x00011507 File Offset: 0x0000F707
	private void SetByteArray10317_13244()
	{
		this.byteArray = null;
	}

	// Token: 0x06001134 RID: 4404 RVA: 0x0006BB18 File Offset: 0x00069D18
	public void Method13245(uint uint_0, uint uint_1, uint uint_2)
	{
		this.number20 = uint_0;
		this.number21 = uint_1;
		uint num = uint_0 + uint_1 + uint_2;
		if (this.byteArray == null || this.number18 != num)
		{
			this.SetByteArray10317_13244();
			this.number18 = num;
			this.byteArray = new byte[this.number18];
		}
		this.number16 = this.number18 - uint_1;
	}

	// Token: 0x06001135 RID: 4405 RVA: 0x00011510 File Offset: 0x0000F710
	public void SetStream10318_13246(Stream stream_0)
	{
		this.stream2 = stream_0;
	}

	// Token: 0x06001136 RID: 4406 RVA: 0x00011519 File Offset: 0x0000F719
	public void SetStream10318_13247()
	{
		this.stream2 = null;
	}

	// Token: 0x06001137 RID: 4407 RVA: 0x00011522 File Offset: 0x0000F722
	public void Method13248()
	{
		this.number17 = 0U;
		this.number19 = 0U;
		this.number22 = 0U;
		this.flag2 = false;
		this.Method13243();
	}

	// Token: 0x06001138 RID: 4408 RVA: 0x00011546 File Offset: 0x0000F746
	public void Method13249()
	{
		this.number19 += 1U;
		if (this.number19 > this.number15)
		{
			if (this.number17 + this.number19 > this.number16)
			{
				this.Method13242();
			}
			this.Method13243();
		}
	}

	// Token: 0x06001139 RID: 4409 RVA: 0x00011585 File Offset: 0x0000F785
	public byte Method13250(int int_0)
	{
		return this.byteArray[(int)(checked((IntPtr)(unchecked((ulong)(this.number17 + this.number19) + (ulong)((long)int_0)))))];
	}

	// Token: 0x0600113A RID: 4410 RVA: 0x0006BB78 File Offset: 0x00069D78
	public uint Method13251(int int_0, uint uint_0, uint uint_1)
	{
		if (this.flag2 && (ulong)this.number19 + (ulong)((long)int_0) + (ulong)uint_1 > (ulong)this.number22)
		{
			uint_1 = this.number22 - (uint)((int)((ulong)this.number19 + (ulong)((long)int_0)));
		}
		uint_0 += 1U;
		uint num = this.number17 + this.number19 + (uint)int_0;
		uint num2;
		for (num2 = 0U; num2 < uint_1; num2 += 1U)
		{
			if (this.byteArray[(int)(num + num2)] != this.byteArray[(int)(num + num2 - uint_0)])
			{
				break;
			}
		}
		return num2;
	}

	// Token: 0x0600113B RID: 4411 RVA: 0x000115A0 File Offset: 0x0000F7A0
	public uint Method13252()
	{
		return this.number22 - this.number19;
	}

	// Token: 0x0600113C RID: 4412 RVA: 0x000115AF File Offset: 0x0000F7AF
	public void Method13253(int int_0)
	{
		this.number17 += (uint)int_0;
		this.number15 -= (uint)int_0;
		this.number19 -= (uint)int_0;
		this.number22 -= (uint)int_0;
	}

	// Token: 0x04000899 RID: 2201
	public byte[] byteArray;

	// Token: 0x0400089A RID: 2202
	private Stream stream2;

	// Token: 0x0400089B RID: 2203
	private uint number15;

	// Token: 0x0400089C RID: 2204
	private bool flag2;

	// Token: 0x0400089D RID: 2205
	private uint number16;

	// Token: 0x0400089E RID: 2206
	public uint number17;

	// Token: 0x0400089F RID: 2207
	public uint number18;

	// Token: 0x040008A0 RID: 2208
	public uint number19;

	// Token: 0x040008A1 RID: 2209
	private uint number20;

	// Token: 0x040008A2 RID: 2210
	private uint number21;

	// Token: 0x040008A3 RID: 2211
	public uint number22;
}
