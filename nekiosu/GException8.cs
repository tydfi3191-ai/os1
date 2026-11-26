using System;
using System.Runtime.Serialization;

// Token: 0x0200025F RID: 607
[Serializable]
public sealed class GException8 : Exception
{
	// Token: 0x06001280 RID: 4736 RVA: 0x000094E2 File Offset: 0x000076E2
	public GException8()
	{
	}

	// Token: 0x06001281 RID: 4737 RVA: 0x000094EA File Offset: 0x000076EA
	public GException8(string string_0) : base(string_0)
	{
	}

	// Token: 0x06001282 RID: 4738 RVA: 0x000094F3 File Offset: 0x000076F3
	public GException8(string string_0, Exception exception_0) : base(string_0, exception_0)
	{
	}

	// Token: 0x06001283 RID: 4739 RVA: 0x000094FD File Offset: 0x000076FD
	public GException8(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
	{
	}
}
