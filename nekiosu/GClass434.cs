using System;
using System.Runtime.InteropServices;

// Token: 0x02000311 RID: 785
[ComVisible(false)]
public sealed class GClass434
{
	// Token: 0x06001789 RID: 6025 RVA: 0x0007BA70 File Offset: 0x00079C70
	public void Method10821(int int_0)
	{
		int num = this.number5;
		this.number5 = num + 1;
		if (num == 32768)
		{
			throw new InvalidOperationException("Window full");
		}
		byte[] array = this.byteArray2;
		num = this.number4;
		this.number4 = num + 1;
		array[num] = (byte)int_0;
		this.number4 &= 32767;
	}

	// Token: 0x0600178A RID: 6026 RVA: 0x0007BACC File Offset: 0x00079CCC
	private void Method10822(int int_0, int int_1, int int_2)
	{
		while (int_1-- > 0)
		{
			byte[] array = this.byteArray2;
			int num = this.number4;
			this.number4 = num + 1;
			array[num] = this.byteArray2[int_0++];
			this.number4 &= 32767;
			int_0 &= 32767;
		}
	}

	// Token: 0x0600178B RID: 6027 RVA: 0x0007BB28 File Offset: 0x00079D28
	public void Method10823(int int_0, int int_1)
	{
		if ((this.number5 += int_0) > 32768)
		{
			throw new InvalidOperationException("Window full");
		}
		int num = this.number4 - int_1 & 32767;
		int num2 = 32768 - int_0;
		if (num > num2 || this.number4 >= num2)
		{
			this.Method10822(num, int_0, int_1);
			return;
		}
		if (int_0 <= int_1)
		{
			Array.Copy(this.byteArray2, num, this.byteArray2, this.number4, int_0);
			this.number4 += int_0;
			return;
		}
		while (int_0-- > 0)
		{
			byte[] array = this.byteArray2;
			int num3 = this.number4;
			this.number4 = num3 + 1;
			array[num3] = this.byteArray2[num++];
		}
	}

	// Token: 0x0600178C RID: 6028 RVA: 0x0007BBE0 File Offset: 0x00079DE0
	public int Method10824(GClass439 gclass439_0, int int_0)
	{
		int_0 = Math.Min(Math.Min(int_0, 32768 - this.number5), gclass439_0.Method12422());
		int num = 32768 - this.number4;
		int num2;
		if (int_0 > num)
		{
			num2 = gclass439_0.Method12425(this.byteArray2, this.number4, num);
			if (num2 == num)
			{
				num2 += gclass439_0.Method12425(this.byteArray2, 0, int_0 - num);
			}
		}
		else
		{
			num2 = gclass439_0.Method12425(this.byteArray2, this.number4, int_0);
		}
		this.number4 = (this.number4 + num2 & 32767);
		this.number5 += num2;
		return num2;
	}

	// Token: 0x0600178D RID: 6029 RVA: 0x0007BC84 File Offset: 0x00079E84
	public void Method10825(byte[] byte_0, int int_0, int int_1)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException("#=zipNqWeg=");
		}
		if (this.number5 > 0)
		{
			throw new InvalidOperationException();
		}
		if (int_1 > 32768)
		{
			int_0 += int_1 - 32768;
			int_1 = 32768;
		}
		Array.Copy(byte_0, int_0, this.byteArray2, 0, int_1);
		this.number4 = (int_1 & 32767);
	}

	// Token: 0x0600178E RID: 6030 RVA: 0x00014E67 File Offset: 0x00013067
	public int Method10826()
	{
		return 32768 - this.number5;
	}

	// Token: 0x0600178F RID: 6031 RVA: 0x00014E75 File Offset: 0x00013075
	public int GetNumber8410_10827()
	{
		return this.number5;
	}

	// Token: 0x06001790 RID: 6032 RVA: 0x0007BCE4 File Offset: 0x00079EE4
	public int Method10828(byte[] byte_0, int int_0, int int_1)
	{
		int num = this.number4;
		if (int_1 > this.number5)
		{
			int_1 = this.number5;
		}
		else
		{
			num = (this.number4 - this.number5 + int_1 & 32767);
		}
		int num2 = int_1;
		int num3 = int_1 - num;
		if (num3 > 0)
		{
			Array.Copy(this.byteArray2, 32768 - num3, byte_0, int_0, num3);
			int_0 += num3;
			int_1 = num;
		}
		Array.Copy(this.byteArray2, num - int_1, byte_0, int_0, int_1);
		this.number5 -= num2;
		if (this.number5 < 0)
		{
			throw new InvalidOperationException();
		}
		return num2;
	}

	// Token: 0x06001791 RID: 6033 RVA: 0x0007BD78 File Offset: 0x00079F78
	public void SetNumber8410_10829()
	{
		this.number4 = 0;
		this.number5 = 0;
	}

	// Token: 0x04000AF8 RID: 2808
	private byte[] byteArray2 = new byte[32768];

	// Token: 0x04000AF9 RID: 2809
	private int number4;

	// Token: 0x04000AFA RID: 2810
	private int number5;
}
