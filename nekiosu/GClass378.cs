using System;

// Token: 0x0200029F RID: 671
public sealed class GClass378
{
	// Token: 0x06001463 RID: 5219 RVA: 0x000130F0 File Offset: 0x000112F0
	public GClass378()
	{
		this.Method13414();
	}

	// Token: 0x06001464 RID: 5220 RVA: 0x000130FE File Offset: 0x000112FE
	private long Method13411()
	{
		return this.Method13412();
	}

	// Token: 0x06001465 RID: 5221 RVA: 0x00073178 File Offset: 0x00071378
	private long Method13412()
	{
		long num = this.number;
		if (this.flag)
		{
			long num2 = GClass378.Method13413() - this.number2;
			num += num2;
		}
		return num;
	}

	// Token: 0x06001466 RID: 5222 RVA: 0x000731A8 File Offset: 0x000713A8
	public static long Method13413()
	{
		return DateTime.UtcNow.Ticks;
	}

	// Token: 0x06001467 RID: 5223 RVA: 0x00013106 File Offset: 0x00011306
	public void Method13414()
	{
		this.number = 0L;
		this.flag = false;
		this.number2 = 0L;
	}

	// Token: 0x06001468 RID: 5224 RVA: 0x0001312D File Offset: 0x0001132D
	public void Method13415()
	{
		if (!this.flag)
		{
			this.number2 = GClass378.Method13413();
			this.flag = true;
		}
	}

	// Token: 0x06001469 RID: 5225 RVA: 0x00013149 File Offset: 0x00011349
	public static GClass378 Method13416()
	{
		GClass378 gclass = new GClass378();
		gclass.Method13415();
		return gclass;
	}

	// Token: 0x0600146A RID: 5226 RVA: 0x000731C4 File Offset: 0x000713C4
	public void Method13417()
	{
		if (this.flag)
		{
			long num = GClass378.Method13413() - this.number2;
			this.number += num;
			this.flag = false;
		}
	}

	// Token: 0x0600146B RID: 5227 RVA: 0x00013156 File Offset: 0x00011356
	public TimeSpan Method13418()
	{
		return new TimeSpan(this.Method13411());
	}

	// Token: 0x0600146C RID: 5228 RVA: 0x00013163 File Offset: 0x00011363
	public long Method13419()
	{
		return this.Method13411() / 10000L;
	}

	// Token: 0x0600146D RID: 5229 RVA: 0x000130FE File Offset: 0x000112FE
	public long Method13420()
	{
		return this.Method13412();
	}

	// Token: 0x0600146E RID: 5230 RVA: 0x00013175 File Offset: 0x00011375
	public bool GetFlag10396_13421()
	{
		return this.flag;
	}

	// Token: 0x04000998 RID: 2456
	private long number;

	// Token: 0x04000999 RID: 2457
	private bool flag;

	// Token: 0x0400099A RID: 2458
	private long number2;
}
