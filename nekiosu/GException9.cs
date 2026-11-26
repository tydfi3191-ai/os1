using System;
using System.Runtime.Serialization;

// Token: 0x02000262 RID: 610
[Serializable]
public sealed class GException9 : Exception
{
	// Token: 0x0600128B RID: 4747 RVA: 0x000094E2 File Offset: 0x000076E2
	public GException9()
	{
	}

	// Token: 0x0600128C RID: 4748 RVA: 0x000094EA File Offset: 0x000076EA
	public GException9(string string_0) : base(string_0)
	{
	}

	// Token: 0x0600128D RID: 4749 RVA: 0x000094F3 File Offset: 0x000076F3
	public GException9(string string_0, Exception exception_0) : base(string_0, exception_0)
	{
	}

	// Token: 0x0600128E RID: 4750 RVA: 0x000094FD File Offset: 0x000076FD
	public GException9(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
	{
	}
}
