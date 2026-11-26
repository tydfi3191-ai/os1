using System;
using System.Runtime.InteropServices;

// Token: 0x020002D0 RID: 720
[ComVisible(false)]
public sealed class GClass400
{
	// Token: 0x0600156B RID: 5483 RVA: 0x0001380D File Offset: 0x00011A0D
	public GClass400() : this(-1, false)
	{
	}

	// Token: 0x0600156C RID: 5484 RVA: 0x00013817 File Offset: 0x00011A17
	public GClass400(int int_0) : this(int_0, false)
	{
	}

	// Token: 0x0600156D RID: 5485 RVA: 0x000758D0 File Offset: 0x00073AD0
	public GClass400(int int_0, bool bool_0)
	{
		if (int_0 != -1)
		{
			if (int_0 > 9)
			{
				throw new ArgumentOutOfRangeException("#=zsQQ_ZcE=");
			}
		}
		else
		{
			int_0 = 6;
		}
		this.pending = new GClass432();
		this.engine = new GClass459(this.pending);
		this.noZlibHeaderOrFooter = bool_0;
		this.SetStrategy((GEnum78)0);
		this.SetLevel(int_0);
		this.Reset();
	}

	// Token: 0x0600156E RID: 5486 RVA: 0x00013821 File Offset: 0x00011A21
	public void Reset()
	{
		this.state = (this.noZlibHeaderOrFooter ? 16 : 0);
		this.totalOut = 0L;
		this.pending.SetNumber8068_10315();
		this.engine.Method13207();
	}

	// Token: 0x0600156F RID: 5487 RVA: 0x0001385B File Offset: 0x00011A5B
	public int GetAdler()
	{
		return this.engine.Method13209();
	}

	// Token: 0x06001570 RID: 5488 RVA: 0x00013868 File Offset: 0x00011A68
	public long GetTotalIn()
	{
		return this.engine.GetNumber10273_13210();
	}

	// Token: 0x06001571 RID: 5489 RVA: 0x00013875 File Offset: 0x00011A75
	public long GetTotalOut()
	{
		return this.totalOut;
	}

	// Token: 0x06001572 RID: 5490 RVA: 0x0001387D File Offset: 0x00011A7D
	public void Flush()
	{
		this.state |= 4;
	}

	// Token: 0x06001573 RID: 5491 RVA: 0x0001388D File Offset: 0x00011A8D
	public void Finish()
	{
		this.state |= 12;
	}

	// Token: 0x06001574 RID: 5492 RVA: 0x0001389E File Offset: 0x00011A9E
	public bool IsFinished()
	{
		return this.state == 30 && this.pending.Method10324();
	}

	// Token: 0x06001575 RID: 5493 RVA: 0x000138B7 File Offset: 0x00011AB7
	public bool IsNeedingInput()
	{
		return this.engine.Method13205();
	}

	// Token: 0x06001576 RID: 5494 RVA: 0x000138C4 File Offset: 0x00011AC4
	public void Method10464(byte[] byte_0)
	{
		this.Method10464(byte_0, 0, byte_0.Length);
	}

	// Token: 0x06001577 RID: 5495 RVA: 0x000138D1 File Offset: 0x00011AD1
	public void Method10464(byte[] byte_0, int int_0, int int_1)
	{
		if ((this.state & 8) != 0)
		{
			throw new InvalidOperationException("Finish() already called");
		}
		this.engine.Method13204(byte_0, int_0, int_1);
	}

	// Token: 0x06001578 RID: 5496 RVA: 0x000138F6 File Offset: 0x00011AF6
	public void SetLevel(int int_0)
	{
		if (int_0 != -1)
		{
			if (int_0 > 9)
			{
				throw new ArgumentOutOfRangeException("#=zsQQ_ZcE=");
			}
		}
		else
		{
			int_0 = 6;
		}
		if (this.level != int_0)
		{
			this.level = int_0;
			this.engine.Method13213(int_0);
		}
	}

	// Token: 0x06001579 RID: 5497 RVA: 0x0001392B File Offset: 0x00011B2B
	public int GetLevel()
	{
		return this.level;
	}

	// Token: 0x0600157A RID: 5498 RVA: 0x00013933 File Offset: 0x00011B33
	public void SetStrategy(GEnum78 genum78_0)
	{
		this.engine.SetRecoveredType139910266_13212(genum78_0);
	}

	// Token: 0x0600157B RID: 5499 RVA: 0x00013941 File Offset: 0x00011B41
	public int Method10469(byte[] byte_0)
	{
		return this.Method10469(byte_0, 0, byte_0.Length);
	}

	// Token: 0x0600157C RID: 5500 RVA: 0x00075934 File Offset: 0x00073B34
	public int Method10469(byte[] byte_0, int int_0, int int_1)
	{
		int num = int_1;
		if (this.state == 127)
		{
			throw new InvalidOperationException("Deflater closed");
		}
		if (this.state < 16)
		{
			int num2 = 30720;
			int num3 = this.level - 1 >> 1;
			if (num3 < 0 || num3 > 3)
			{
				num3 = 3;
			}
			num2 |= num3 << 6;
			if ((this.state & 1) != 0)
			{
				num2 |= 32;
			}
			num2 += 31 - num2 % 31;
			this.pending.Method10323(num2);
			if ((this.state & 1) != 0)
			{
				int num4 = this.engine.Method13209();
				this.engine.Method13208();
				this.pending.Method10323(num4 >> 16);
				this.pending.Method10323(num4 & 65535);
			}
			this.state = (16 | (this.state & 12));
		}
		for (;;)
		{
			int num5 = this.pending.Method10325(byte_0, int_0, int_1);
			int_0 += num5;
			this.totalOut += (long)num5;
			int_1 -= num5;
			if (int_1 == 0 || this.state == 30)
			{
				goto IL_1DC;
			}
			if (!this.engine.Method13203((this.state & 4) != 0, (this.state & 8) != 0))
			{
				if (this.state == 16)
				{
					break;
				}
				if (this.state == 20)
				{
					if (this.level != 0)
					{
						for (int i = 8 + (-this.pending.GetNumber8071_10320() & 7); i > 0; i -= 10)
						{
							this.pending.Method10322(2, 10);
						}
					}
					this.state = 16;
				}
				else if (this.state == 28)
				{
					this.pending.Method10321();
					if (!this.noZlibHeaderOrFooter)
					{
						int num6 = this.engine.Method13209();
						this.pending.Method10323(num6 >> 16);
						this.pending.Method10323(num6 & 65535);
					}
					this.state = 30;
				}
			}
		}
		return num - int_1;
		IL_1DC:
		return num - int_1;
	}

	// Token: 0x0600157D RID: 5501 RVA: 0x0001394E File Offset: 0x00011B4E
	public void Method10471(byte[] byte_0)
	{
		this.Method10471(byte_0, 0, byte_0.Length);
	}

	// Token: 0x0600157E RID: 5502 RVA: 0x0001395B File Offset: 0x00011B5B
	public void Method10471(byte[] byte_0, int int_0, int int_1)
	{
		if (this.state != 0)
		{
			throw new InvalidOperationException();
		}
		this.state = 1;
		this.engine.Method13206(byte_0, int_0, int_1);
	}

	// Token: 0x04000A1D RID: 2589
	private int level;

	// Token: 0x04000A1E RID: 2590
	private bool noZlibHeaderOrFooter;

	// Token: 0x04000A1F RID: 2591
	private int state;

	// Token: 0x04000A20 RID: 2592
	private long totalOut;

	// Token: 0x04000A21 RID: 2593
	private GClass432 pending;

	// Token: 0x04000A22 RID: 2594
	private GClass459 engine;
}
