using System;
using System.Runtime.InteropServices;

// Token: 0x0200019E RID: 414
[ComVisible(false)]
public sealed class GEventArgs0 : EventArgs
{
	// Token: 0x06000D8A RID: 3466 RVA: 0x0000EDBE File Offset: 0x0000CFBE
	internal GEventArgs0(GException1 gexception1_0)
	{
		GClass228.Method12216(gexception1_0, "ex");
		this.jsonReaderPositionException2 = gexception1_0;
	}

	// Token: 0x06000D8B RID: 3467 RVA: 0x0000EDD8 File Offset: 0x0000CFD8
	public GException1 GetRecoveredType15018098_10353()
	{
		return this.jsonReaderPositionException2;
	}

	// Token: 0x06000D8C RID: 3468 RVA: 0x0000EDE0 File Offset: 0x0000CFE0
	public string Method10354()
	{
		return this.jsonReaderPositionException2.GetPath();
	}

	// Token: 0x06000D8D RID: 3469 RVA: 0x0000EDED File Offset: 0x0000CFED
	public string Method10355()
	{
		return this.jsonReaderPositionException2.Message;
	}

	// Token: 0x04000677 RID: 1655
	private readonly GException1 jsonReaderPositionException2;
}
