using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

// Token: 0x020000DC RID: 220
[GAttribute18(1)]
[ComVisible(false)]
[GAttribute17(0)]
[Serializable]
public class GException0 : Exception
{
	// Token: 0x060005A5 RID: 1445 RVA: 0x000094E2 File Offset: 0x000076E2
	public GException0()
	{
	}

	// Token: 0x060005A6 RID: 1446 RVA: 0x000094EA File Offset: 0x000076EA
	public GException0(string string_0) : base(string_0)
	{
	}

	// Token: 0x060005A7 RID: 1447 RVA: 0x000094F3 File Offset: 0x000076F3
	public GException0(string string_0, [GAttribute17(2)] Exception exception_0) : base(string_0, exception_0)
	{
	}

	// Token: 0x060005A8 RID: 1448 RVA: 0x000094FD File Offset: 0x000076FD
	public GException0(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
	{
	}

	// Token: 0x060005A9 RID: 1449 RVA: 0x00009507 File Offset: 0x00007707
	internal static GException0 Method8331(GInterface5 ginterface5_0, string string_0, string string_1)
	{
		string_1 = GStruct29.Method3522(ginterface5_0, string_0, string_1);
		return new GException0(string_1);
	}
}
