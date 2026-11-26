using System;
using System.Runtime.Serialization;

// Token: 0x02000263 RID: 611
[Serializable]
public sealed class GException10 : Exception
{
	// Token: 0x0600128F RID: 4751 RVA: 0x000094E2 File Offset: 0x000076E2
	public GException10()
	{
	}

	// Token: 0x06001290 RID: 4752 RVA: 0x000094EA File Offset: 0x000076EA
	public GException10(string string_0) : base(string_0)
	{
	}

	// Token: 0x06001291 RID: 4753 RVA: 0x000094F3 File Offset: 0x000076F3
	public GException10(string string_0, Exception exception_0) : base(string_0, exception_0)
	{
	}

	// Token: 0x06001292 RID: 4754 RVA: 0x000094FD File Offset: 0x000076FD
	public GException10(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
	{
	}
}
