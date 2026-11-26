using System;
using System.IO;

// Token: 0x020002AA RID: 682
public sealed class GClass385 : GClass384, IDisposable
{
	// Token: 0x060014A3 RID: 5283 RVA: 0x00013289 File Offset: 0x00011489
	public GClass385() : this(0)
	{
	}

	// Token: 0x060014A4 RID: 5284 RVA: 0x00073B50 File Offset: 0x00071D50
	public GClass385(int int_0)
	{
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		this.byteArray2 = new byte[int_0];
		this.number6 = int_0;
		this.flag2 = true;
		this.flag3 = true;
		this.number3 = 0;
		this.flag4 = true;
	}

	// Token: 0x060014A5 RID: 5285 RVA: 0x00013292 File Offset: 0x00011492
	public GClass385(byte[] byte_0) : this(byte_0, true)
	{
	}

	// Token: 0x060014A6 RID: 5286 RVA: 0x00073B9C File Offset: 0x00071D9C
	public GClass385(byte[] byte_0, bool bool_0)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException();
		}
		this.byteArray2 = byte_0;
		this.number5 = (this.number6 = byte_0.Length);
		this.flag3 = bool_0;
		this.number3 = 0;
		this.flag4 = true;
	}

	// Token: 0x060014A7 RID: 5287 RVA: 0x0001329C File Offset: 0x0001149C
	public GClass385(byte[] byte_0, int int_0, int int_1) : this(byte_0, int_0, int_1, true)
	{
	}

	// Token: 0x060014A8 RID: 5288 RVA: 0x00073BE8 File Offset: 0x00071DE8
	public GClass385(byte[] byte_0, int int_0, int int_1, bool bool_0)
	{
		if (byte_0 == null)
		{
			throw new ArgumentNullException();
		}
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (byte_0.Length - int_0 < int_1)
		{
			throw new ArgumentException();
		}
		this.byteArray2 = byte_0;
		this.number4 = int_0;
		this.number3 = int_0;
		this.number5 = (this.number6 = int_0 + int_1);
		this.flag3 = bool_0;
		this.flag2 = false;
		this.flag4 = true;
	}

	// Token: 0x060014A9 RID: 5289 RVA: 0x000132A8 File Offset: 0x000114A8
	public override bool GetFlag0541_880()
	{
		return this.flag4;
	}

	// Token: 0x060014AA RID: 5290 RVA: 0x000132A8 File Offset: 0x000114A8
	public override bool GetFlag0541_881()
	{
		return this.flag4;
	}

	// Token: 0x060014AB RID: 5291 RVA: 0x000132B0 File Offset: 0x000114B0
	public override bool GetFlag0540_882()
	{
		return this.flag3;
	}

	// Token: 0x060014AC RID: 5292 RVA: 0x000132B8 File Offset: 0x000114B8
	protected override void Method0883(bool bool_0)
	{
		if (!this.flag5)
		{
			if (bool_0)
			{
				this.flag4 = false;
				this.flag3 = false;
				this.flag2 = false;
			}
			this.flag5 = true;
		}
	}

	// Token: 0x060014AD RID: 5293 RVA: 0x00073C68 File Offset: 0x00071E68
	private bool Method0884(int int_0)
	{
		if (int_0 < 0)
		{
			throw new IOException();
		}
		if (int_0 > this.number6)
		{
			int num = int_0;
			if (num < 256)
			{
				num = 256;
			}
			if (num < this.number6 * 2)
			{
				num = this.number6 * 2;
			}
			this.Method0891(num);
			return true;
		}
		return false;
	}

	// Token: 0x060014AE RID: 5294 RVA: 0x00006E54 File Offset: 0x00005054
	public override void Method0885()
	{
	}

	// Token: 0x060014AF RID: 5295 RVA: 0x000132E1 File Offset: 0x000114E1
	internal byte[] GetByteArray0534_886()
	{
		return this.byteArray2;
	}

	// Token: 0x060014B0 RID: 5296 RVA: 0x000132E9 File Offset: 0x000114E9
	internal void Method0887(out int int_0, out int int_1)
	{
		if (!this.flag4)
		{
			throw new Exception();
		}
		int_0 = this.number3;
		int_1 = this.number5;
	}

	// Token: 0x060014B1 RID: 5297 RVA: 0x00013309 File Offset: 0x00011509
	internal int Method0888()
	{
		if (!this.flag4)
		{
			throw new Exception();
		}
		return this.number4;
	}

	// Token: 0x060014B2 RID: 5298 RVA: 0x00073CB8 File Offset: 0x00071EB8
	public int Method0889(int int_0)
	{
		if (!this.flag4)
		{
			throw new Exception();
		}
		int num = this.number5 - this.number4;
		if (num > int_0)
		{
			num = int_0;
		}
		if (num < 0)
		{
			num = 0;
		}
		this.number4 += num;
		return num;
	}

	// Token: 0x060014B3 RID: 5299 RVA: 0x0001331F File Offset: 0x0001151F
	public int Method0890()
	{
		if (!this.flag4)
		{
			throw new Exception();
		}
		return this.number6 - this.number3;
	}

	// Token: 0x060014B4 RID: 5300 RVA: 0x00073CFC File Offset: 0x00071EFC
	public void Method0891(int int_0)
	{
		if (!this.flag4)
		{
			throw new Exception();
		}
		if (int_0 == this.number6)
		{
			return;
		}
		if (!this.flag2)
		{
			throw new Exception();
		}
		if (int_0 < this.number5)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (int_0 > 0)
		{
			byte[] dst = new byte[int_0];
			if (this.number5 > 0)
			{
				Buffer.BlockCopy(this.byteArray2, 0, dst, 0, this.number5);
			}
			this.byteArray2 = dst;
		}
		else
		{
			this.byteArray2 = null;
		}
		this.number6 = int_0;
	}

	// Token: 0x060014B5 RID: 5301 RVA: 0x0001333C File Offset: 0x0001153C
	public override long Method0892()
	{
		if (!this.flag4)
		{
			throw new Exception();
		}
		return (long)(this.number5 - this.number3);
	}

	// Token: 0x060014B6 RID: 5302 RVA: 0x0001335A File Offset: 0x0001155A
	public override long Method0893()
	{
		if (!this.flag4)
		{
			throw new Exception();
		}
		return (long)(this.number4 - this.number3);
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x00073D80 File Offset: 0x00071F80
	public override void Method0894(long long_0)
	{
		if (!this.flag4)
		{
			throw new Exception();
		}
		if (long_0 < 0L)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (long_0 > 2147483647L)
		{
			throw new ArgumentOutOfRangeException();
		}
		this.number4 = this.number3 + (int)long_0;
	}

	// Token: 0x060014B8 RID: 5304 RVA: 0x00073DD0 File Offset: 0x00071FD0
	public override int Method0895(byte[] byte_0, int int_0, int int_1)
	{
		if (!this.flag4)
		{
			throw new Exception();
		}
		if (byte_0 == null)
		{
			throw new ArgumentNullException();
		}
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (byte_0.Length - int_0 < int_1)
		{
			throw new ArgumentException();
		}
		int num = this.number5 - this.number4;
		if (num > int_1)
		{
			num = int_1;
		}
		if (num <= 0)
		{
			return 0;
		}
		if (num <= 8)
		{
			int num2 = num;
			while (--num2 >= 0)
			{
				byte_0[int_0 + num2] = this.byteArray2[this.number4 + num2];
			}
		}
		else
		{
			Buffer.BlockCopy(this.byteArray2, this.number4, byte_0, int_0, num);
		}
		this.number4 += num;
		return num;
	}

	// Token: 0x060014B9 RID: 5305 RVA: 0x00073E7C File Offset: 0x0007207C
	public override int Method0896()
	{
		if (!this.flag4)
		{
			throw new Exception();
		}
		if (this.number4 >= this.number5)
		{
			return -1;
		}
		byte[] array = this.byteArray2;
		int num = this.number4;
		this.number4 = num + 1;
		return array[num];
	}

	// Token: 0x060014BA RID: 5306 RVA: 0x00073EC0 File Offset: 0x000720C0
	public override long Method0897(long long_0, int int_0)
	{
		if (!this.flag4)
		{
			throw new Exception();
		}
		if (long_0 > 2147483647L)
		{
			throw new ArgumentOutOfRangeException();
		}
		switch (int_0)
		{
		case 0:
			if (long_0 < 0L)
			{
				throw new IOException();
			}
			this.number4 = this.number3 + (int)long_0;
			break;
		case 1:
			if (long_0 + (long)this.number4 < (long)this.number3)
			{
				throw new IOException();
			}
			this.number4 += (int)long_0;
			break;
		case 2:
			if ((long)this.number5 + long_0 < (long)this.number3)
			{
				throw new IOException();
			}
			this.number4 = this.number5 + (int)long_0;
			break;
		default:
			throw new ArgumentException();
		}
		return (long)this.number4;
	}

	// Token: 0x060014BB RID: 5307 RVA: 0x00073F80 File Offset: 0x00072180
	public override void Method0898(long long_0)
	{
		if (!this.flag3)
		{
			throw new Exception();
		}
		if (long_0 > 2147483647L)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (long_0 >= 0L && long_0 <= (long)(2147483647 - this.number3))
		{
			int num = this.number3 + (int)long_0;
			if (!this.Method0884(num) && num > this.number5)
			{
				Array.Clear(this.byteArray2, this.number5, num - this.number5);
			}
			this.number5 = num;
			if (this.number4 > num)
			{
				this.number4 = num;
			}
			return;
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x060014BC RID: 5308 RVA: 0x00074020 File Offset: 0x00072220
	public byte[] Method0899()
	{
		byte[] array = new byte[this.number5 - this.number3];
		Buffer.BlockCopy(this.byteArray2, this.number3, array, 0, this.number5 - this.number3);
		return array;
	}

	// Token: 0x060014BD RID: 5309 RVA: 0x00074064 File Offset: 0x00072264
	public override void Method0900(byte[] byte_0, int int_0, int int_1)
	{
		if (!this.flag4)
		{
			throw new Exception();
		}
		if (!this.flag3)
		{
			throw new Exception();
		}
		if (byte_0 == null)
		{
			throw new ArgumentNullException();
		}
		if (int_0 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (int_1 < 0)
		{
			throw new ArgumentOutOfRangeException();
		}
		if (byte_0.Length - int_0 < int_1)
		{
			throw new ArgumentException();
		}
		int num = this.number4 + int_1;
		if (num < 0)
		{
			throw new IOException();
		}
		if (num > this.number5)
		{
			bool flag = this.number4 > this.number5;
			if (num > this.number6 && this.Method0884(num))
			{
				flag = false;
			}
			if (flag)
			{
				Array.Clear(this.byteArray2, this.number5, num - this.number5);
			}
			this.number5 = num;
		}
		if (int_1 <= 8)
		{
			int num2 = int_1;
			while (--num2 >= 0)
			{
				this.byteArray2[this.number4 + num2] = byte_0[int_0 + num2];
			}
		}
		else
		{
			Buffer.BlockCopy(byte_0, int_0, this.byteArray2, this.number4, int_1);
		}
		this.number4 = num;
	}

	// Token: 0x060014BE RID: 5310 RVA: 0x0007415C File Offset: 0x0007235C
	public override void Method0901(byte byte_0)
	{
		if (!this.flag4)
		{
			throw new Exception();
		}
		if (!this.flag3)
		{
			throw new Exception();
		}
		if (this.number4 >= this.number5)
		{
			int num = this.number4 + 1;
			bool flag = this.number4 > this.number5;
			if (num >= this.number6 && this.Method0884(num))
			{
				flag = false;
			}
			if (flag)
			{
				Array.Clear(this.byteArray2, this.number5, this.number4 - this.number5);
			}
			this.number5 = num;
		}
		byte[] array = this.byteArray2;
		int num2 = this.number4;
		this.number4 = num2 + 1;
		array[num2] = byte_0;
	}

	// Token: 0x060014BF RID: 5311 RVA: 0x00013378 File Offset: 0x00011578
	public void Method0902(Stream stream_0)
	{
		if (!this.flag4)
		{
			throw new Exception();
		}
		if (stream_0 == null)
		{
			throw new ArgumentNullException();
		}
		stream_0.Write(this.byteArray2, this.number3, this.number5 - this.number3);
	}

	// Token: 0x060014C0 RID: 5312 RVA: 0x00074200 File Offset: 0x00072400
	internal int Method0903()
	{
		if (!this.flag4)
		{
			throw new Exception();
		}
		int num = this.number4 += 4;
		if (num > this.number5)
		{
			this.number4 = this.number5;
			throw new Exception();
		}
		return (int)this.byteArray2[num - 4] | (int)this.byteArray2[num - 1] << 16 | (int)this.byteArray2[num - 3] << 24 | (int)this.byteArray2[num - 2] << 8;
	}

	// Token: 0x040009B5 RID: 2485
	private byte[] byteArray2;

	// Token: 0x040009B6 RID: 2486
	private int number3;

	// Token: 0x040009B7 RID: 2487
	private int number4;

	// Token: 0x040009B8 RID: 2488
	private int number5;

	// Token: 0x040009B9 RID: 2489
	private int number6;

	// Token: 0x040009BA RID: 2490
	private bool flag2;

	// Token: 0x040009BB RID: 2491
	private bool flag3;

	// Token: 0x040009BC RID: 2492
	private bool flag4;

	// Token: 0x040009BD RID: 2493
	private bool flag5;
}
