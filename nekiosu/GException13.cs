using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

// Token: 0x020002E9 RID: 745
[ComVisible(false)]
[Serializable]
public sealed class GException13 : GException12
{
	// Token: 0x06001654 RID: 5716 RVA: 0x0001421D File Offset: 0x0001241D
	protected GException13(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
	{
	}

	// Token: 0x06001655 RID: 5717 RVA: 0x00014227 File Offset: 0x00012427
	public GException13()
	{
	}

	// Token: 0x06001656 RID: 5718 RVA: 0x0001422F File Offset: 0x0001242F
	public GException13(string string_0) : base(string_0)
	{
	}

	// Token: 0x06001657 RID: 5719 RVA: 0x00014238 File Offset: 0x00012438
	public GException13(string string_0, Exception exception_0) : base(string_0, exception_0)
	{
	}
}
