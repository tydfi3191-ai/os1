using System;
using System.Runtime.Serialization;

// Token: 0x0200025A RID: 602
[Serializable]
public sealed class GException7 : Exception
{
	// Token: 0x0600125D RID: 4701 RVA: 0x000094E2 File Offset: 0x000076E2
	public GException7()
	{
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x000094EA File Offset: 0x000076EA
	public GException7(string string_0) : base(string_0)
	{
	}

	// Token: 0x0600125F RID: 4703 RVA: 0x000094F3 File Offset: 0x000076F3
	public GException7(string string_0, Exception exception_0) : base(string_0, exception_0)
	{
	}

	// Token: 0x06001260 RID: 4704 RVA: 0x000094FD File Offset: 0x000076FD
	public GException7(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
	{
	}
}
