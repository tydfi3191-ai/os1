using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

// Token: 0x020000FA RID: 250
[GAttribute17(0)]
[GAttribute18(1)]
[ComVisible(false)]
[Serializable]
public sealed class GException4 : GException0
{
	// Token: 0x1700007C RID: 124
	// (get) Token: 0x06000887 RID: 2183 RVA: 0x0000B5F6 File Offset: 0x000097F6
	[GAttribute17(2)]
	public string Text9651
	{
		[GAttribute18(2)]
		get
		{
			return this.text3;
		}
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x0000846C File Offset: 0x0000666C
	public GException4()
	{
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x00008474 File Offset: 0x00006674
	public GException4(string string_0) : base(string_0)
	{
	}

	// Token: 0x0600088A RID: 2186 RVA: 0x0000847D File Offset: 0x0000667D
	public GException4(string string_0, Exception exception_0) : base(string_0, exception_0)
	{
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x00008487 File Offset: 0x00006687
	public GException4(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
	{
	}

	// Token: 0x0600088C RID: 2188 RVA: 0x0000B5FE File Offset: 0x000097FE
	public GException4(string string_0, string string_1, [GAttribute17(2)] Exception exception_0) : base(string_0, exception_0)
	{
		this.text3 = string_1;
	}

	// Token: 0x0600088D RID: 2189 RVA: 0x0000B60F File Offset: 0x0000980F
	internal static GException4 Method12341(GClass92 gclass92_0, string string_0, [GAttribute17(2)] Exception exception_0)
	{
		return GException4.Method12341(gclass92_0.GetContainerPath(), string_0, exception_0);
	}

	// Token: 0x0600088E RID: 2190 RVA: 0x0000B61E File Offset: 0x0000981E
	internal static GException4 Method12341(string string_0, string string_1, [GAttribute17(2)] Exception exception_0)
	{
		string_1 = GStruct29.Method3522(null, string_0, string_1);
		return new GException4(string_1, string_0, exception_0);
	}

	// Token: 0x040004C0 RID: 1216
	[GAttribute17(2)]
	private readonly string text3;
}
