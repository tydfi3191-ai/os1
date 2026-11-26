using System;
using System.Diagnostics;

// Token: 0x02000260 RID: 608
public sealed class GClass344
{
	// Token: 0x06001284 RID: 4740 RVA: 0x000121DB File Offset: 0x000103DB
	public GClass344(string string_0, string string_1, PerformanceCounterType performanceCounterType_0)
	{
		this.text4 = string_0;
		this.text3 = string_1;
		this.performanceCounterType2 = performanceCounterType_0;
	}

	// Token: 0x06001285 RID: 4741 RVA: 0x0006F8C8 File Offset: 0x0006DAC8
	public void Method3764(CounterCreationDataCollection counterCreationDataCollection_0)
	{
		CounterCreationData value = new CounterCreationData(this.text4, this.text3, this.performanceCounterType2);
		counterCreationDataCollection_0.Add(value);
	}

	// Token: 0x06001286 RID: 4742 RVA: 0x000121F8 File Offset: 0x000103F8
	public string GetText2953_3765()
	{
		return this.text4;
	}

	// Token: 0x040008EF RID: 2287
	private readonly PerformanceCounterType performanceCounterType2;

	// Token: 0x040008F0 RID: 2288
	protected string text3;

	// Token: 0x040008F1 RID: 2289
	protected string text4;
}
