using System;
using System.Threading;

// Token: 0x02000284 RID: 644
public sealed class GClass348 : GClass347
{
	// Token: 0x060013C0 RID: 5056 RVA: 0x00071F3C File Offset: 0x0007013C
	public GClass348()
	{
		this.text2 = GClass364.text;
		this.priority = ThreadPriority.Normal;
		this.maxWorkerThreads = 25;
		this.idleTimeout = 60000;
		this.minWorkerThreads = 0;
	}

	// Token: 0x060013C1 RID: 5057 RVA: 0x00071FD0 File Offset: 0x000701D0
	public GClass348(GClass348 gclass348_0) : base(gclass348_0)
	{
		this.idleTimeout = gclass348_0.GetIdleTimeout();
		this.minWorkerThreads = gclass348_0.GetMinWorkerThreads();
		this.maxWorkerThreads = gclass348_0.GetMaxWorkerThreads();
		this.priority = gclass348_0.GetThreadPriority();
		this.text2 = gclass348_0.GetText7309_9339();
		this.flag9 = gclass348_0.flag9;
		this.text3 = gclass348_0.text3;
		this.flag8 = gclass348_0.GetFlag7310_9343();
		this.nullable3 = gclass348_0.GetNullable7314_9345();
		this.apartmentState2 = gclass348_0.apartmentState2;
		this.nullable2 = gclass348_0.nullable2;
	}

	// Token: 0x060013C2 RID: 5058 RVA: 0x00012A73 File Offset: 0x00010C73
	public int GetIdleTimeout()
	{
		return this.idleTimeout;
	}

	// Token: 0x060013C3 RID: 5059 RVA: 0x00012A7B File Offset: 0x00010C7B
	public void SetIdleTimeout(int int_0)
	{
		base.Method7487();
		this.idleTimeout = int_0;
	}

	// Token: 0x060013C4 RID: 5060 RVA: 0x00012A8A File Offset: 0x00010C8A
	public int GetMinWorkerThreads()
	{
		return this.minWorkerThreads;
	}

	// Token: 0x060013C5 RID: 5061 RVA: 0x00012A92 File Offset: 0x00010C92
	public void SetMinWorkerThreads(int int_0)
	{
		base.Method7487();
		this.minWorkerThreads = int_0;
	}

	// Token: 0x060013C6 RID: 5062 RVA: 0x00012AA1 File Offset: 0x00010CA1
	public int GetMaxWorkerThreads()
	{
		return this.maxWorkerThreads;
	}

	// Token: 0x060013C7 RID: 5063 RVA: 0x00012AA9 File Offset: 0x00010CA9
	public void SetMaxWorkerThreads(int int_0)
	{
		base.Method7487();
		this.maxWorkerThreads = int_0;
	}

	// Token: 0x060013C8 RID: 5064 RVA: 0x00012AB8 File Offset: 0x00010CB8
	public ThreadPriority GetThreadPriority()
	{
		return this.priority;
	}

	// Token: 0x060013C9 RID: 5065 RVA: 0x00012AC0 File Offset: 0x00010CC0
	public void SetThreadPriority(ThreadPriority threadPriority_0)
	{
		base.Method7487();
		this.priority = threadPriority_0;
	}

	// Token: 0x060013CA RID: 5066 RVA: 0x00012ACF File Offset: 0x00010CCF
	public string GetText7312_9337()
	{
		return this.text3;
	}

	// Token: 0x060013CB RID: 5067 RVA: 0x00012AD7 File Offset: 0x00010CD7
	public void Method9338(string string_0)
	{
		base.Method7487();
		this.text3 = string_0;
	}

	// Token: 0x060013CC RID: 5068 RVA: 0x00012AE6 File Offset: 0x00010CE6
	public string GetText7309_9339()
	{
		return this.text2;
	}

	// Token: 0x060013CD RID: 5069 RVA: 0x00012AEE File Offset: 0x00010CEE
	public void Method9340(string string_0)
	{
		base.Method7487();
		this.text2 = string_0;
	}

	// Token: 0x060013CE RID: 5070 RVA: 0x00012AFD File Offset: 0x00010CFD
	public bool GetFlag7311_9341()
	{
		return this.flag9;
	}

	// Token: 0x060013CF RID: 5071 RVA: 0x00012B05 File Offset: 0x00010D05
	public void Method9342(bool bool_0)
	{
		base.Method7487();
		this.flag9 = bool_0;
	}

	// Token: 0x060013D0 RID: 5072 RVA: 0x00012B14 File Offset: 0x00010D14
	public bool GetFlag7310_9343()
	{
		return this.flag8;
	}

	// Token: 0x060013D1 RID: 5073 RVA: 0x00012B1C File Offset: 0x00010D1C
	public void Method9344(bool bool_0)
	{
		base.Method7487();
		this.flag8 = bool_0;
	}

	// Token: 0x060013D2 RID: 5074 RVA: 0x00012B2B File Offset: 0x00010D2B
	public int? GetNullable7314_9345()
	{
		return this.nullable3;
	}

	// Token: 0x060013D3 RID: 5075 RVA: 0x00012B33 File Offset: 0x00010D33
	public void Method9346(int? nullable_0)
	{
		base.Method7487();
		this.nullable3 = nullable_0;
	}

	// Token: 0x060013D4 RID: 5076 RVA: 0x00012B42 File Offset: 0x00010D42
	public GClass348 Method9347()
	{
		return new GClass348(this)
		{
			flag7 = true
		};
	}

	// Token: 0x060013D5 RID: 5077 RVA: 0x00012B51 File Offset: 0x00010D51
	public ApartmentState GetApartmentState7315_9348()
	{
		return this.apartmentState2;
	}

	// Token: 0x060013D6 RID: 5078 RVA: 0x00012B59 File Offset: 0x00010D59
	public void Method9349(ApartmentState apartmentState_0)
	{
		base.Method7487();
		this.apartmentState2 = apartmentState_0;
	}

	// Token: 0x060013D7 RID: 5079 RVA: 0x00012B68 File Offset: 0x00010D68
	public int? GetNullable7313_9350()
	{
		return this.nullable2;
	}

	// Token: 0x060013D8 RID: 5080 RVA: 0x00012B70 File Offset: 0x00010D70
	public void Method9351(int? nullable_0)
	{
		base.Method7487();
		if (nullable_0 != null && nullable_0.Value < 0)
		{
			throw new ArgumentOutOfRangeException("#=zUkSU2UA=", "Value must be greater than 0.");
		}
		this.nullable2 = nullable_0;
	}

	// Token: 0x0400094C RID: 2380
	private int idleTimeout = 60000;

	// Token: 0x0400094D RID: 2381
	private int minWorkerThreads;

	// Token: 0x0400094E RID: 2382
	private int maxWorkerThreads = 25;

	// Token: 0x0400094F RID: 2383
	private ThreadPriority priority = ThreadPriority.Normal;

	// Token: 0x04000950 RID: 2384
	private string text2 = GClass364.text;

	// Token: 0x04000951 RID: 2385
	private bool flag8 = true;

	// Token: 0x04000952 RID: 2386
	private bool flag9;

	// Token: 0x04000953 RID: 2387
	private string text3 = "SmartThreadPool";

	// Token: 0x04000954 RID: 2388
	private int? nullable2 = GClass364.nullable2;

	// Token: 0x04000955 RID: 2389
	private int? nullable3 = GClass364.nullable3;

	// Token: 0x04000956 RID: 2390
	private ApartmentState apartmentState2 = ApartmentState.Unknown;
}
