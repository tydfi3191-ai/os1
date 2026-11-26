using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

// Token: 0x02000C2A RID: 3114
[GAttribute18(1)]
[ComVisible(false)]
[GAttribute17(0)]
public sealed class GClass1591 : GInterface16
{
	// Token: 0x06005444 RID: 21572 RVA: 0x0003A013 File Offset: 0x00038213
	public GClass1591()
	{
		this.method_0(TraceLevel.Verbose);
		this.queue_0 = new Queue<string>();
		this.object_0 = new object();
	}

	// Token: 0x06005445 RID: 21573 RVA: 0x0003A038 File Offset: 0x00038238
	[CompilerGenerated]
	public TraceLevel GetLevelFilter()
	{
		return this.traceLevel_0;
	}

	// Token: 0x06005446 RID: 21574 RVA: 0x0003A040 File Offset: 0x00038240
	public void method_0(TraceLevel traceLevel_1)
	{
		this.traceLevel_0 = traceLevel_1;
	}

	// Token: 0x06005447 RID: 21575 RVA: 0x0020FE60 File Offset: 0x0020E060
	public void WriteTrace(TraceLevel traceLevel_1, string string_0, [GAttribute17(2)] Exception exception_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(DateTime.Now.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff", CultureInfo.InvariantCulture));
		stringBuilder.Append(' ');
		stringBuilder.Append(traceLevel_1.ToString("g"));
		stringBuilder.Append(' ');
		stringBuilder.Append(string_0);
		string item = stringBuilder.ToString();
		object obj = this.object_0;
		lock (obj)
		{
			if (this.queue_0.Count >= 1000)
			{
				this.queue_0.Dequeue();
			}
			this.queue_0.Enqueue(item);
		}
	}

	// Token: 0x06005448 RID: 21576 RVA: 0x0020FF20 File Offset: 0x0020E120
	public override string ToString()
	{
		object obj = this.object_0;
		string result;
		lock (obj)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string value in this.queue_0)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.AppendLine();
				}
				stringBuilder.Append(value);
			}
			result = stringBuilder.ToString();
		}
		return result;
	}

	// Token: 0x0400405A RID: 16474
	private readonly Queue<string> queue_0;

	// Token: 0x0400405B RID: 16475
	private readonly object object_0;

	// Token: 0x0400405C RID: 16476
	private TraceLevel traceLevel_0;
}
