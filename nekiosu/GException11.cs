using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

// Token: 0x020002B0 RID: 688
[ComVisible(false)]
[Serializable]
public sealed class GException11 : ApplicationException
{
	// Token: 0x060014E7 RID: 5351 RVA: 0x000134A6 File Offset: 0x000116A6
	public GException11()
	{
	}

	// Token: 0x060014E8 RID: 5352 RVA: 0x000134AE File Offset: 0x000116AE
	public GException11(string string_0) : base(string_0)
	{
	}

	// Token: 0x060014E9 RID: 5353 RVA: 0x000134B7 File Offset: 0x000116B7
	public GException11(string string_0, Exception exception_0) : base(string_0, exception_0)
	{
	}

	// Token: 0x060014EA RID: 5354 RVA: 0x000134C1 File Offset: 0x000116C1
	protected GException11(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
	{
	}
}
