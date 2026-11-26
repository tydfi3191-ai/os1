using System;

// Token: 0x0200025E RID: 606
public sealed class GClass343 : IDisposable, GInterface36
{
	// Token: 0x06001277 RID: 4727 RVA: 0x0006F770 File Offset: 0x0006D970
	public GClass343(string string_0)
	{
		this.flag2 = false;
		this.performanceCounterInstanceArray = new GClass337[14];
		GClass339.GetRecoveredType03201209_1814().GetHashCode();
		for (int i = 0; i < this.performanceCounterInstanceArray.Length; i++)
		{
			if (string_0 != null)
			{
				this.performanceCounterInstanceArray[i] = new GClass337(string_0, (GEnum57)i);
			}
			else
			{
				this.performanceCounterInstanceArray[i] = GClass343.performanceCounterInstance;
			}
		}
	}

	// Token: 0x06001278 RID: 4728 RVA: 0x0006F7D8 File Offset: 0x0006D9D8
	public void Method8121()
	{
		if (this.performanceCounterInstanceArray == null)
		{
			return;
		}
		for (int i = 0; i < this.performanceCounterInstanceArray.Length; i++)
		{
			if (this.performanceCounterInstanceArray[i] != null)
			{
				this.performanceCounterInstanceArray[i].Dispose();
			}
		}
		this.performanceCounterInstanceArray = null;
	}

	// Token: 0x06001279 RID: 4729 RVA: 0x00012164 File Offset: 0x00010364
	public void Dispose()
	{
		this.Method3443(true);
	}

	// Token: 0x0600127A RID: 4730 RVA: 0x0001216D File Offset: 0x0001036D
	public void Method3443(bool bool_0)
	{
		if (!this.flag2 && bool_0)
		{
			this.Method8121();
		}
		this.flag2 = true;
	}

	// Token: 0x0600127B RID: 4731 RVA: 0x00012189 File Offset: 0x00010389
	private GClass337 Method3444(GEnum57 genum57_0)
	{
		return this.performanceCounterInstanceArray[(int)genum57_0];
	}

	// Token: 0x0600127C RID: 4732 RVA: 0x0006F820 File Offset: 0x0006DA20
	public void Method8126(long long_0, long long_1)
	{
		this.Method3444((GEnum57)0).Set(long_0);
		this.Method3444((GEnum57)1).Set(long_1);
		this.Method3444((GEnum57)2).Set(long_0 - long_1);
		this.Method3444((GEnum57)4).Set(long_0 - long_1);
		this.Method3444((GEnum57)3).Set(long_1);
	}

	// Token: 0x0600127D RID: 4733 RVA: 0x0006F874 File Offset: 0x0006DA74
	public void Method8127(long long_0, long long_1)
	{
		this.Method3444((GEnum57)5).Set(long_0 + long_1);
		this.Method3444((GEnum57)6).Set(long_0);
		this.Method3444((GEnum57)7).Set(long_1);
		this.Method3444((GEnum57)8).Set(long_0);
		this.Method3444((GEnum57)9).Set(long_1);
	}

	// Token: 0x0600127E RID: 4734 RVA: 0x00012193 File Offset: 0x00010393
	public void Method8128(TimeSpan timeSpan_0)
	{
		this.Method3444((GEnum57)10).IncrementBy((long)timeSpan_0.TotalMilliseconds);
		this.Method3444((GEnum57)11).Increment();
	}

	// Token: 0x0600127F RID: 4735 RVA: 0x000121B7 File Offset: 0x000103B7
	public void Method8129(TimeSpan timeSpan_0)
	{
		this.Method3444((GEnum57)12).IncrementBy((long)timeSpan_0.TotalMilliseconds);
		this.Method3444((GEnum57)13).Increment();
	}

	// Token: 0x040008EC RID: 2284
	private bool flag2;

	// Token: 0x040008ED RID: 2285
	private GClass337[] performanceCounterInstanceArray;

	// Token: 0x040008EE RID: 2286
	private static readonly GClass337 performanceCounterInstance = new GClass338();
}
