using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

// Token: 0x020000F1 RID: 241
[GAttribute18(1)]
[GAttribute17(0)]
[ComVisible(false)]
[Serializable]
public sealed class GException3 : GException0
{
	// Token: 0x17000075 RID: 117
	// (get) Token: 0x06000852 RID: 2130 RVA: 0x0000B4BA File Offset: 0x000096BA
	[GAttribute17(2)]
	public string Text1152
	{
		[GAttribute18(2)]
		get
		{
			return this.text3;
		}
	}

	// Token: 0x06000853 RID: 2131 RVA: 0x0000846C File Offset: 0x0000666C
	public GException3()
	{
	}

	// Token: 0x06000854 RID: 2132 RVA: 0x00008474 File Offset: 0x00006674
	public GException3(string string_0) : base(string_0)
	{
	}

	// Token: 0x06000855 RID: 2133 RVA: 0x0000847D File Offset: 0x0000667D
	public GException3(string string_0, Exception exception_0) : base(string_0, exception_0)
	{
	}

	// Token: 0x06000856 RID: 2134 RVA: 0x00008487 File Offset: 0x00006687
	public GException3(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
	{
	}

	// Token: 0x06000857 RID: 2135 RVA: 0x0000B4C2 File Offset: 0x000096C2
	public GException3(string string_0, string string_1, int int_0, int int_1, [GAttribute17(2)] Exception exception_0) : base(string_0, exception_0)
	{
		this.text3 = string_1;
		this.number3 = int_0;
		this.number4 = int_1;
	}

	// Token: 0x06000858 RID: 2136 RVA: 0x0000B4E3 File Offset: 0x000096E3
	public int GetNumber1149_1685()
	{
		return this.number3;
	}

	// Token: 0x06000859 RID: 2137 RVA: 0x0000B4EB File Offset: 0x000096EB
	public int GetNumber1150_1686()
	{
		return this.number4;
	}

	// Token: 0x0600085A RID: 2138 RVA: 0x0000B4F3 File Offset: 0x000096F3
	internal static GException3 Method1687(GClass86 gclass86_0, string string_0)
	{
		return GException3.Method1687(gclass86_0, string_0, null);
	}

	// Token: 0x0600085B RID: 2139 RVA: 0x0000B4FD File Offset: 0x000096FD
	internal static GException3 Method1687(GClass86 gclass86_0, string string_0, [GAttribute17(2)] Exception exception_0)
	{
		return GException3.Method1687(gclass86_0 as GInterface5, gclass86_0.Path, string_0, exception_0);
	}

	// Token: 0x0600085C RID: 2140 RVA: 0x00050440 File Offset: 0x0004E640
	internal static GException3 Method1687([GAttribute17(2)] GInterface5 ginterface5_0, string string_0, string string_1, [GAttribute17(2)] Exception exception_0)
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
		return new GException3(string_1, string_0, int_, int_2, exception_0);
	}

	// Token: 0x040004B8 RID: 1208
	private readonly int number3;

	// Token: 0x040004B9 RID: 1209
	private readonly int number4;

	// Token: 0x040004BA RID: 1210
	[GAttribute17(2)]
	private readonly string text3;
}
