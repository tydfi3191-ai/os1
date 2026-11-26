using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

// Token: 0x02000309 RID: 777
[ComVisible(false)]
[Serializable]
public sealed class GException14 : GException12
{
	// Token: 0x0600174E RID: 5966 RVA: 0x0001421D File Offset: 0x0001241D
	protected GException14(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
	{
	}

	// Token: 0x0600174F RID: 5967 RVA: 0x00014227 File Offset: 0x00012427
	public GException14()
	{
	}

	// Token: 0x06001750 RID: 5968 RVA: 0x0001422F File Offset: 0x0001242F
	public GException14(string string_0) : base(string_0)
	{
	}

	// Token: 0x06001751 RID: 5969 RVA: 0x00014238 File Offset: 0x00012438
	public GException14(string string_0, Exception exception_0) : base(string_0, exception_0)
	{
	}
}
