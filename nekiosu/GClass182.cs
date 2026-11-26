using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Token: 0x02000176 RID: 374
[ComVisible(false)]
public sealed class GClass182 : GInterface16
{
	// Token: 0x06000C74 RID: 3188 RVA: 0x0000E0D7 File Offset: 0x0000C2D7
	[CompilerGenerated]
	public TraceLevel GetLevelFilter()
	{
		return this.traceLevel2;
	}

	// Token: 0x06000C75 RID: 3189 RVA: 0x0000E0DF File Offset: 0x0000C2DF
	public void SetTraceLevel7238_9271(TraceLevel traceLevel_0)
	{
		this.traceLevel2 = traceLevel_0;
	}

	// Token: 0x06000C76 RID: 3190 RVA: 0x0005DD98 File Offset: 0x0005BF98
	private TraceEventType Method9272(TraceLevel traceLevel_0)
	{
		TraceEventType result;
		switch (traceLevel_0)
		{
		case TraceLevel.Error:
			result = TraceEventType.Error;
			break;
		case TraceLevel.Warning:
			result = TraceEventType.Warning;
			break;
		case TraceLevel.Info:
			result = TraceEventType.Information;
			break;
		case TraceLevel.Verbose:
			result = TraceEventType.Verbose;
			break;
		default:
			throw new ArgumentOutOfRangeException("#=zsQQ_ZcE=");
		}
		return result;
	}

	// Token: 0x06000C77 RID: 3191 RVA: 0x0005DDD8 File Offset: 0x0005BFD8
	[GAttribute18(1)]
	public void WriteTrace(TraceLevel traceLevel_0, string string_0, [GAttribute17(2)] Exception exception_0)
	{
		if (traceLevel_0 == TraceLevel.Off)
		{
			return;
		}
		TraceEventCache eventCache = new TraceEventCache();
		TraceEventType eventType = this.Method9272(traceLevel_0);
		foreach (object obj in Trace.Listeners)
		{
			TraceListener traceListener = (TraceListener)obj;
			if (!traceListener.IsThreadSafe)
			{
				TraceListener obj2 = traceListener;
				lock (obj2)
				{
					traceListener.TraceEvent(eventCache, "Newtonsoft.Json", eventType, 0, string_0);
					goto IL_6F;
				}
				goto IL_60;
			}
			goto IL_60;
			IL_6F:
			if (Trace.AutoFlush)
			{
				traceListener.Flush();
				continue;
			}
			continue;
			IL_60:
			traceListener.TraceEvent(eventCache, "Newtonsoft.Json", eventType, 0, string_0);
			goto IL_6F;
		}
	}

	// Token: 0x04000614 RID: 1556
	private TraceLevel traceLevel2;
}
