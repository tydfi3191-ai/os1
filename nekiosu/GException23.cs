using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

// Token: 0x02000C55 RID: 3157
[ComVisible(false)]
[Serializable]
public sealed class GException23 : ApplicationException
{
	// Token: 0x060054B1 RID: 21681 RVA: 0x000134A6 File Offset: 0x000116A6
	public GException23()
	{
	}

	// Token: 0x060054B2 RID: 21682 RVA: 0x000134AE File Offset: 0x000116AE
	public GException23(string string_0) : base(string_0)
	{
	}

	// Token: 0x060054B3 RID: 21683 RVA: 0x000134B7 File Offset: 0x000116B7
	public GException23(string string_0, Exception exception_0) : base(string_0, exception_0)
	{
	}

	// Token: 0x060054B4 RID: 21684 RVA: 0x000134C1 File Offset: 0x000116C1
	protected GException23(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
	{
	}
}
