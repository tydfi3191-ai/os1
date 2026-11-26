using System;
using System.Threading;

// Token: 0x02000283 RID: 643
public static class GClass359
{
	// Token: 0x060013BC RID: 5052 RVA: 0x00012A4D File Offset: 0x00010C4D
	internal static bool WaitAll(WaitHandle[] waitHandle_0, int int_0, bool bool_0)
	{
		return WaitHandle.WaitAll(waitHandle_0, int_0, bool_0);
	}

	// Token: 0x060013BD RID: 5053 RVA: 0x00012A57 File Offset: 0x00010C57
	internal static int Method5095(WaitHandle[] waitHandle_0)
	{
		return WaitHandle.WaitAny(waitHandle_0);
	}

	// Token: 0x060013BE RID: 5054 RVA: 0x00012A5F File Offset: 0x00010C5F
	internal static int Method5095(WaitHandle[] waitHandle_0, int int_0, bool bool_0)
	{
		return WaitHandle.WaitAny(waitHandle_0, int_0, bool_0);
	}

	// Token: 0x060013BF RID: 5055 RVA: 0x00012A69 File Offset: 0x00010C69
	internal static bool WaitOne(WaitHandle waitHandle_0, int int_0, bool bool_0)
	{
		return waitHandle_0.WaitOne(int_0, bool_0);
	}
}
