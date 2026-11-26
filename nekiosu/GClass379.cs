using System;
using System.Runtime.InteropServices;
using OpenTK;

// Token: 0x020002A0 RID: 672
public sealed class GClass379 : IDisposable
{
	// Token: 0x06001470 RID: 5232 RVA: 0x000731FC File Offset: 0x000713FC
	internal GClass379(int int_0)
	{
		this.requestedPeriod = int_0;
		try
		{
			this.periodApplied = (GClass379.timerCaps.maximumPeriod > 0 || GClass379.timeGetDevCaps(ref GClass379.timerCaps, Marshal.SizeOf(typeof(GClass379.GStruct49))) == 0);
			this.periodApplied &= (GClass379.timeBeginPeriod(MathHelper.Clamp(int_0, GClass379.timerCaps.minimumPeriod, GClass379.timerCaps.maximumPeriod)) == 0);
		}
		catch
		{
		}
	}

	// Token: 0x06001471 RID: 5233
	[DllImport("winmm.dll", ExactSpelling = true)]
	private static extern int timeGetDevCaps(ref GClass379.GStruct49 gstruct49_0, int int_0);

	// Token: 0x06001472 RID: 5234
	[DllImport("winmm.dll", ExactSpelling = true)]
	private static extern int timeBeginPeriod(int int_0);

	// Token: 0x06001473 RID: 5235
	[DllImport("winmm.dll", ExactSpelling = true)]
	private static extern int timeEndPeriod(int int_0);

	// Token: 0x06001474 RID: 5236 RVA: 0x0001317D File Offset: 0x0001137D
	internal static int GetMinimumPeriod()
	{
		return GClass379.timerCaps.minimumPeriod;
	}

	// Token: 0x06001475 RID: 5237 RVA: 0x00013189 File Offset: 0x00011389
	internal static int GetMaximumPeriod()
	{
		return GClass379.timerCaps.maximumPeriod;
	}

	// Token: 0x06001476 RID: 5238 RVA: 0x0007328C File Offset: 0x0007148C
	public void Dispose()
	{
		if (!this.periodApplied)
		{
			return;
		}
		try
		{
			GClass379.timeEndPeriod(this.requestedPeriod);
		}
		catch
		{
		}
	}

	// Token: 0x0400099B RID: 2459
	private static GClass379.GStruct49 timerCaps;

	// Token: 0x0400099C RID: 2460
	private readonly int requestedPeriod;

	// Token: 0x0400099D RID: 2461
	private bool periodApplied;

	// Token: 0x020002A1 RID: 673
	public struct GStruct49
	{
		// Token: 0x0400099E RID: 2462
		internal int minimumPeriod;

		// Token: 0x0400099F RID: 2463
		internal int maximumPeriod;
	}
}
