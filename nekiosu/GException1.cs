using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

// Token: 0x020000AE RID: 174
[ComVisible(false)]
[Serializable]
public sealed class GException1 : GException0
{
	// Token: 0x0600045A RID: 1114 RVA: 0x0000846C File Offset: 0x0000666C
	public GException1()
	{
	}

	// Token: 0x0600045B RID: 1115 RVA: 0x00008474 File Offset: 0x00006674
	public GException1(string string_0) : base(string_0)
	{
	}

	// Token: 0x0600045C RID: 1116 RVA: 0x0000847D File Offset: 0x0000667D
	public GException1(string string_0, Exception exception_0) : base(string_0, exception_0)
	{
	}

	// Token: 0x0600045D RID: 1117 RVA: 0x00008487 File Offset: 0x00006687
	public GException1(SerializationInfo serializationInfo_0, StreamingContext streamingContext_0) : base(serializationInfo_0, streamingContext_0)
	{
	}

	// Token: 0x0600045E RID: 1118 RVA: 0x00008491 File Offset: 0x00006691
	internal GException1(string string_0, Exception exception_0, string string_1, int int_0, int int_1) : base(string_0, exception_0)
	{
		this.path = string_1;
		this.lineNumber = int_0;
		this.linePosition = int_1;
	}

	// Token: 0x0600045F RID: 1119 RVA: 0x000084B2 File Offset: 0x000066B2
	public int GetLineNumber()
	{
		return this.lineNumber;
	}

	// Token: 0x06000460 RID: 1120 RVA: 0x000084BA File Offset: 0x000066BA
	public int GetLinePosition()
	{
		return this.linePosition;
	}

	// Token: 0x06000461 RID: 1121 RVA: 0x000084C2 File Offset: 0x000066C2
	public string GetPath()
	{
		return this.path;
	}

	// Token: 0x040003BE RID: 958
	private readonly int lineNumber;

	// Token: 0x040003BF RID: 959
	private readonly int linePosition;

	// Token: 0x040003C0 RID: 960
	private readonly string path;
}
