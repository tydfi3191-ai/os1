using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

// Token: 0x020000E2 RID: 226
[GAttribute17(0)]
[ComVisible(false)]
[GAttribute18(1)]
[Serializable]
public sealed class GException2 : GException0
{
	// Token: 0x1700004E RID: 78
	// (get) Token: 0x06000619 RID: 1561 RVA: 0x00009973 File Offset: 0x00007B73
	[GAttribute17(2)]
	public string Text10046
	{
		[GAttribute18(2)]
		get
		{
			return this.text3;
		}
	}

	// Token: 0x0600061A RID: 1562 RVA: 0x0000846C File Offset: 0x0000666C
	public GException2()
	{
	}

	// Token: 0x0600061B RID: 1563 RVA: 0x00008474 File Offset: 0x00006674
	public GException2(string string_0) : base(string_0)
	{
	}

	// Token: 0x0600061C RID: 1564 RVA: 0x0000847D File Offset: 0x0000667D
	public GException2(string string_0, Exception exception_0) : base(string_0, exception_0)
	{
	}

	// Token: 0x0600061D RID: 1565 RVA: 0x00008487 File Offset: 0x00006687
	public GException2(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
	{
	}

	// Token: 0x0600061E RID: 1566 RVA: 0x0000997B File Offset: 0x00007B7B
	public GException2(string string_0, string string_1, int int_0, int int_1, [GAttribute17(2)] Exception exception_0) : base(string_0, exception_0)
	{
		this.text3 = string_1;
		this.number3 = int_0;
		this.number4 = int_1;
	}

	// Token: 0x0600061F RID: 1567 RVA: 0x0000999C File Offset: 0x00007B9C
	public int GetNumber10043_12884()
	{
		return this.number3;
	}

	// Token: 0x06000620 RID: 1568 RVA: 0x000099A4 File Offset: 0x00007BA4
	public int GetNumber10044_12885()
	{
		return this.number4;
	}

	// Token: 0x06000621 RID: 1569 RVA: 0x000099AC File Offset: 0x00007BAC
	internal static GException2 Method12886(GClass86 gclass86_0, string string_0)
	{
		return GException2.Method12886(gclass86_0, string_0, null);
	}

	// Token: 0x06000622 RID: 1570 RVA: 0x000099B6 File Offset: 0x00007BB6
	internal static GException2 Method12886(GClass86 gclass86_0, string string_0, [GAttribute17(2)] Exception exception_0)
	{
		return GException2.Method12886(gclass86_0 as GInterface5, gclass86_0.Path, string_0, exception_0);
	}

	// Token: 0x06000623 RID: 1571 RVA: 0x00049864 File Offset: 0x00047A64
	internal static GException2 Method12886([GAttribute17(2)] GInterface5 ginterface5_0, string string_0, string string_1, [GAttribute17(2)] Exception exception_0)
	{
		string_1 = GStruct29.Method3522(ginterface5_0, string_0, string_1);
		int int_;
		int int_2;
		if (ginterface5_0 != null && ginterface5_0.HasLineInfo())
		{
			int_ = ginterface5_0.GetLineNumber();
			int_2 = ginterface5_0.GetLinePosition();
		}
		else
		{
			int_ = 0;
			int_2 = 0;
		}
		return new GException2(string_1, string_0, int_, int_2, exception_0);
	}

	// Token: 0x04000468 RID: 1128
	private readonly int number3;

	// Token: 0x04000469 RID: 1129
	private readonly int number4;

	// Token: 0x0400046A RID: 1130
	[GAttribute17(2)]
	private readonly string text3;
}
