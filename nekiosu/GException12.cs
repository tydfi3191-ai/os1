using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

// Token: 0x02000307 RID: 775
[ComVisible(false)]
[Serializable]
public class GException12 : ApplicationException
{
	// Token: 0x06001746 RID: 5958 RVA: 0x000134C1 File Offset: 0x000116C1
	protected GException12(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
	{
	}

	// Token: 0x06001747 RID: 5959 RVA: 0x000134A6 File Offset: 0x000116A6
	public GException12()
	{
	}

	// Token: 0x06001748 RID: 5960 RVA: 0x000134AE File Offset: 0x000116AE
	public GException12(string string_0) : base(string_0)
	{
	}

	// Token: 0x06001749 RID: 5961 RVA: 0x000134B7 File Offset: 0x000116B7
	public GException12(string string_0, Exception exception_0) : base(string_0, exception_0)
	{
	}
}
