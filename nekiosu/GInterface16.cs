using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

// Token: 0x0200018F RID: 399
[GAttribute18(1)]
[ComVisible(false)]
public interface GInterface16
{
	// Token: 0x06000CC9 RID: 3273
	TraceLevel GetLevelFilter();

	// Token: 0x06000CCA RID: 3274
	void WriteTrace(TraceLevel traceLevel_0, string string_0, [GAttribute17(2)] Exception exception_0);
}
