using System;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x02000016 RID: 22
[ComVisible(false)]
[SuppressUnmanagedCodeSecurity]
public sealed class GClass10 : IDisposable
{
	// Token: 0x06000055 RID: 85 RVA: 0x0003B7F0 File Offset: 0x000399F0
	public GClass10()
	{
		this.number5 = 352800;
		this.number4 = 2;
		this.number9 = 44100;
		this.number7 = 2;
		this.number8 = 1;
		this.numberArray = new int[1];
		this.Method8146();
	}

	// Token: 0x06000056 RID: 86 RVA: 0x0003B840 File Offset: 0x00039A40
	public GClass10(float float_0, int int_0, int int_1, int int_2)
	{
		this.number5 = 352800;
		this.number4 = 2;
		this.number9 = 44100;
		this.number7 = 2;
		this.number8 = 1;
		this.numberArray = new int[1];
		if (float_0 <= 0f)
		{
			float_0 = 2f;
		}
		this.number9 = int_0;
		if (this.number9 <= 0)
		{
			this.number9 = 44100;
		}
		this.number7 = int_1;
		if (this.number7 <= 0)
		{
			this.number7 = 2;
		}
		this.number4 = int_2;
		if (this.number4 > 4)
		{
			int num = this.number4;
			if (num != 8)
			{
				if (num != 32)
				{
					this.number4 = 2;
				}
				else
				{
					this.number4 = 4;
				}
			}
			else
			{
				this.number4 = 1;
			}
		}
		if (this.number4 <= 0 || this.number4 == 3)
		{
			this.number4 = 2;
		}
		this.number5 = (int)Math.Ceiling((double)(float_0 * (float)this.number9 * (float)this.number7 * (float)this.number4));
		if (this.number5 % this.number4 > 0)
		{
			this.number5 -= this.number5 % this.number4;
		}
		this.Method8146();
	}

	// Token: 0x06000057 RID: 87 RVA: 0x0003B974 File Offset: 0x00039B74
	public void Method8143()
	{
		byte[] obj = this.byteArray2;
		lock (obj)
		{
			Array.Clear(this.byteArray2, 0, this.number5);
			this.number6 = 0;
			for (int i = 0; i < this.number8; i++)
			{
				this.numberArray[i] = 0;
			}
		}
	}

	// Token: 0x06000058 RID: 88 RVA: 0x0003B9E4 File Offset: 0x00039BE4
	public int Method8144(int int_0)
	{
		int num = -1;
		byte[] obj = this.byteArray2;
		lock (obj)
		{
			if (int_0 < 0 || int_0 >= this.number8)
			{
				for (int i = 0; i < this.number8; i++)
				{
					int num2 = this.number6 - this.numberArray[i];
					if (num2 < 0)
					{
						num2 += this.number5;
					}
					if (num2 > num)
					{
						num = num2;
					}
				}
				return num;
			}
			num = this.number6 - this.numberArray[int_0];
			if (num < 0)
			{
				num += this.number5;
			}
		}
		return num;
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00006B5E File Offset: 0x00004D5E
	public void Dispose()
	{
		this.SetFlag6366_8145(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600005A RID: 90 RVA: 0x00006B6D File Offset: 0x00004D6D
	private void SetFlag6366_8145(bool bool_0)
	{
		this.flag2 = true;
	}

	// Token: 0x0600005B RID: 91 RVA: 0x0003BA90 File Offset: 0x00039C90
	~GClass10()
	{
		this.SetFlag6366_8145(false);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x00006B76 File Offset: 0x00004D76
	private void Method8146()
	{
		this.byteArray2 = new byte[this.number5];
		this.Method8143();
	}

	// Token: 0x0600005D RID: 93 RVA: 0x0003BAC0 File Offset: 0x00039CC0
	public int Method8147(byte[] byte_0, int int_0, int int_1)
	{
		byte[] obj = this.byteArray2;
		int result;
		lock (obj)
		{
			int num = 0;
			if (int_1 < 0 || int_1 >= this.number8)
			{
				int_1 = 0;
			}
			int num2 = this.number6 - this.numberArray[int_1];
			if (num2 < 0)
			{
				num2 += this.number5;
			}
			if (int_0 > num2)
			{
				int_0 = num2;
			}
			num2 = this.number5 - this.numberArray[int_1];
			if (int_0 >= num2)
			{
				Array.Copy(this.byteArray2, num, byte_0, this.numberArray[int_1], num2);
				num += num2;
				int_0 -= num2;
				this.numberArray[int_1] = 0;
			}
			Array.Copy(this.byteArray2, num, byte_0, this.numberArray[int_1], int_0);
			this.numberArray[int_1] += int_0;
			result = num + int_0;
		}
		return result;
	}

	// Token: 0x0600005E RID: 94 RVA: 0x0003BB9C File Offset: 0x00039D9C
	public int Method8147(IntPtr intptr_0, int int_0, int int_1)
	{
		byte[] obj = this.byteArray2;
		int result;
		lock (obj)
		{
			int num = 0;
			if (int_1 < 0 || int_1 >= this.number8)
			{
				int_1 = 0;
			}
			int num2 = this.number6 - this.numberArray[int_1];
			if (num2 < 0)
			{
				num2 += this.number5;
			}
			if (int_0 > num2)
			{
				int_0 = num2;
			}
			num2 = this.number5 - this.numberArray[int_1];
			if (int_0 >= num2)
			{
				Marshal.Copy(this.byteArray2, this.numberArray[int_1], intptr_0, num2);
				num += num2;
				intptr_0 = new IntPtr(intptr_0.ToInt64() + (long)num2);
				int_0 -= num2;
				this.numberArray[int_1] = 0;
			}
			Marshal.Copy(this.byteArray2, this.numberArray[int_1], intptr_0, int_0);
			this.numberArray[int_1] += int_0;
			result = num + int_0;
		}
		return result;
	}

	// Token: 0x0600005F RID: 95 RVA: 0x0003BC88 File Offset: 0x00039E88
	public void Method8149(float float_0)
	{
		if (float_0 <= 1f)
		{
			return;
		}
		byte[] obj = this.byteArray2;
		lock (obj)
		{
			this.number5 = (int)Math.Ceiling((double)(float_0 * (float)this.number5));
			if (this.number5 % this.number4 > 0)
			{
				this.number5 -= this.number5 % this.number4;
			}
			byte[] array = new byte[this.number5];
			Array.Clear(array, 0, this.number5);
			Array.Copy(this.byteArray2, array, this.byteArray2.Length);
			this.byteArray2 = array;
		}
	}

	// Token: 0x06000060 RID: 96 RVA: 0x0003BD40 File Offset: 0x00039F40
	public int Method8150(int int_0)
	{
		int num = this.number5;
		byte[] obj = this.byteArray2;
		lock (obj)
		{
			if (int_0 < 0 || int_0 >= this.number8)
			{
				for (int i = 0; i < this.number8; i++)
				{
					int num2 = this.number5 - (this.number6 - this.numberArray[int_0]);
					if (num2 > this.number5)
					{
						num2 -= this.number5;
					}
					if (num2 < num)
					{
						num = num2;
					}
				}
				return num;
			}
			num = this.number5 - (this.number6 - this.numberArray[int_0]);
			if (num > this.number5)
			{
				num -= this.number5;
			}
		}
		return num;
	}

	// Token: 0x06000061 RID: 97 RVA: 0x0003BE08 File Offset: 0x0003A008
	public int Method8151(IntPtr intptr_0, int int_0)
	{
		byte[] obj = this.byteArray2;
		int result;
		lock (obj)
		{
			if (int_0 > this.number5)
			{
				int_0 = this.number5;
			}
			int num = 0;
			int num2 = this.number5 - this.number6;
			if (int_0 >= num2)
			{
				Marshal.Copy(intptr_0, this.byteArray2, this.number6, num2);
				num += num2;
				intptr_0 = new IntPtr(intptr_0.ToInt64() + (long)num2);
				int_0 -= num2;
				this.number6 = 0;
			}
			Marshal.Copy(intptr_0, this.byteArray2, this.number6, int_0);
			num += int_0;
			this.number6 += int_0;
			result = num;
		}
		return result;
	}

	// Token: 0x06000062 RID: 98 RVA: 0x0003BEC8 File Offset: 0x0003A0C8
	public int Method8151(byte[] byte_0, int int_0)
	{
		byte[] obj = this.byteArray2;
		int result;
		lock (obj)
		{
			if (int_0 > this.number5)
			{
				int_0 = this.number5;
			}
			int num = 0;
			int num2 = this.number5 - this.number6;
			if (int_0 >= num2)
			{
				Array.Copy(byte_0, num, this.byteArray2, this.number6, num2);
				num += num2;
				int_0 -= num2;
				this.number6 = 0;
			}
			Array.Copy(byte_0, num, this.byteArray2, this.number6, int_0);
			num += int_0;
			this.number6 += int_0;
			result = num;
		}
		return result;
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00006B8F File Offset: 0x00004D8F
	public int GetNumber6358_8153()
	{
		return this.number4;
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00006B97 File Offset: 0x00004D97
	public int GetNumber6360_8154()
	{
		return this.number5;
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00006B9F File Offset: 0x00004D9F
	public int GetNumber6363_8155()
	{
		return this.number7;
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00006BA7 File Offset: 0x00004DA7
	public int GetNumber6364_8156()
	{
		return this.number8;
	}

	// Token: 0x06000067 RID: 103 RVA: 0x0003BF78 File Offset: 0x0003A178
	public void Method8157(int int_0)
	{
		if (int_0 > 0)
		{
			if (int_0 != this.number8)
			{
				byte[] obj = this.byteArray2;
				lock (obj)
				{
					int[] array = new int[int_0];
					for (int i = 0; i < this.number8; i++)
					{
						try
						{
							array[i] = this.numberArray[i];
						}
						catch
						{
						}
					}
					this.numberArray = array;
					this.number8 = int_0;
				}
				return;
			}
		}
	}

	// Token: 0x06000068 RID: 104 RVA: 0x00006BAF File Offset: 0x00004DAF
	public int GetNumber6365_8158()
	{
		return this.number9;
	}

	// Token: 0x0400003B RID: 59
	private int number4;

	// Token: 0x0400003C RID: 60
	private byte[] byteArray2;

	// Token: 0x0400003D RID: 61
	private int number5;

	// Token: 0x0400003E RID: 62
	private int[] numberArray;

	// Token: 0x0400003F RID: 63
	private int number6;

	// Token: 0x04000040 RID: 64
	private int number7;

	// Token: 0x04000041 RID: 65
	private int number8;

	// Token: 0x04000042 RID: 66
	private int number9;

	// Token: 0x04000043 RID: 67
	private bool flag2;
}
