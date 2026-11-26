using System;
using System.Runtime.InteropServices;

// Token: 0x02000BF4 RID: 3060
[ComVisible(false)]
public sealed class GException21 : Exception
{
	// Token: 0x1700032A RID: 810
	// (get) Token: 0x06005387 RID: 21383 RVA: 0x00039C7A File Offset: 0x00037E7A
	public override string Message
	{
		get
		{
			return string.Format("Missing .NET Framework version required to continue ({0})", this.genum234_0);
		}
	}

	// Token: 0x06005388 RID: 21384 RVA: 0x00039C91 File Offset: 0x00037E91
	public GException21(GEnum234 genum234_1)
	{
		this.genum234_0 = genum234_1;
	}

	// Token: 0x04003F6F RID: 16239
	public GEnum234 genum234_0;
}
