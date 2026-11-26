using System;
using System.Threading;

// Token: 0x0200026B RID: 619
public static class GClass349
{
	// Token: 0x060012C9 RID: 4809 RVA: 0x000122F3 File Offset: 0x000104F3
	public static AutoResetEvent Method8116()
	{
		return new AutoResetEvent(false);
	}

	// Token: 0x060012CA RID: 4810 RVA: 0x000122FB File Offset: 0x000104FB
	public static ManualResetEvent Method8117(bool bool_0)
	{
		return new ManualResetEvent(bool_0);
	}
}
