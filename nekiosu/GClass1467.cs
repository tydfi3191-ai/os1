using System;
using System.Collections.Generic;
using System.Diagnostics;

// Token: 0x02000B27 RID: 2855
public sealed class GClass1467 : TraceListener
{
	// Token: 0x06004F16 RID: 20246 RVA: 0x001FABD4 File Offset: 0x001F8DD4
	public override void Write(string message)
	{
		List<string> obj = this.list_0;
		lock (obj)
		{
			this.list_0.Add(message);
		}
	}

	// Token: 0x06004F17 RID: 20247 RVA: 0x001FABD4 File Offset: 0x001F8DD4
	public override void WriteLine(string message)
	{
		List<string> obj = this.list_0;
		lock (obj)
		{
			this.list_0.Add(message);
		}
	}

	// Token: 0x06004F18 RID: 20248 RVA: 0x001FAC1C File Offset: 0x001F8E1C
	internal IEnumerable<string> method_0()
	{
		List<string> obj = this.list_0;
		IEnumerable<string> result;
		lock (obj)
		{
			IEnumerable<string> enumerable = new List<string>(this.list_0);
			this.list_0.Clear();
			result = enumerable;
		}
		return result;
	}

	// Token: 0x06004F19 RID: 20249 RVA: 0x00037222 File Offset: 0x00035422
	public override void Fail(string message)
	{
		this.Fail(message, null);
	}

	// Token: 0x06004F1A RID: 20250 RVA: 0x001FAC70 File Offset: 0x001F8E70
	public override void Fail(string message, string detailMessage)
	{
		List<string> obj = this.list_0;
		lock (obj)
		{
			this.list_0.Add("ASSERT: " + message + " (hold shift to break)");
			if (detailMessage != null)
			{
				this.list_0.Add(detailMessage);
			}
			if (Debugger.IsAttached && GClass1595.bool_2)
			{
				Debugger.Break();
			}
		}
	}

	// Token: 0x04003B1D RID: 15133
	private List<string> list_0 = new List<string>();
}
