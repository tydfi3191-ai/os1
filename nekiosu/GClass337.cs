using System;
using System.Diagnostics;

// Token: 0x02000255 RID: 597
public class GClass337 : IDisposable
{
	// Token: 0x0600123C RID: 4668 RVA: 0x00011F2A File Offset: 0x0001012A
	protected GClass337()
	{
		this.disposed = false;
	}

	// Token: 0x0600123D RID: 4669 RVA: 0x0006F3DC File Offset: 0x0006D5DC
	public GClass337(string string_0, GEnum57 genum57_0) : this()
	{
		GClass339 recoveredType03201209_ = GClass339.GetRecoveredType03201209_1814();
		this.performanceCounter = new PerformanceCounter("SmartThreadPool", recoveredType03201209_._recoveredType0674Array1208[(int)genum57_0].GetText2953_3765(), string_0, false);
		this.performanceCounter.RawValue = this.performanceCounter.RawValue;
	}

	// Token: 0x0600123E RID: 4670 RVA: 0x00011F39 File Offset: 0x00010139
	public void Close()
	{
		if (this.performanceCounter != null)
		{
			this.performanceCounter.RemoveInstance();
			this.performanceCounter.Close();
			this.performanceCounter = null;
		}
	}

	// Token: 0x0600123F RID: 4671 RVA: 0x00011F60 File Offset: 0x00010160
	public void Dispose()
	{
		this.Method10635(true);
	}

	// Token: 0x06001240 RID: 4672 RVA: 0x00011F69 File Offset: 0x00010169
	public virtual void Method10635(bool bool_0)
	{
		if (!this.disposed && bool_0)
		{
			this.Close();
		}
		this.disposed = true;
	}

	// Token: 0x06001241 RID: 4673 RVA: 0x00011F85 File Offset: 0x00010185
	public virtual void Increment()
	{
		this.performanceCounter.Increment();
	}

	// Token: 0x06001242 RID: 4674 RVA: 0x00011F93 File Offset: 0x00010193
	public virtual void IncrementBy(long long_0)
	{
		this.performanceCounter.IncrementBy(long_0);
	}

	// Token: 0x06001243 RID: 4675 RVA: 0x00011FA2 File Offset: 0x000101A2
	public virtual void Set(long long_0)
	{
		this.performanceCounter.RawValue = long_0;
	}

	// Token: 0x040008E0 RID: 2272
	private bool disposed;

	// Token: 0x040008E1 RID: 2273
	private PerformanceCounter performanceCounter;
}
