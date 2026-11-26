using System;
using System.Runtime.InteropServices;

// Token: 0x0200015D RID: 349
[ComVisible(false)]
public sealed class GClass168
{
	// Token: 0x06000BFC RID: 3068 RVA: 0x0000DC53 File Offset: 0x0000BE53
	public GClass168()
	{
		this._recoveredType20645744 = (GEnum51)1;
		this._recoveredType15785743 = (GEnum42)0;
		this._recoveredType19705745 = (GEnum48)0;
	}

	// Token: 0x06000BFD RID: 3069 RVA: 0x0000DC70 File Offset: 0x0000BE70
	public GEnum42 GetRecoveredType15785743_7441()
	{
		return this._recoveredType15785743;
	}

	// Token: 0x06000BFE RID: 3070 RVA: 0x0000DC78 File Offset: 0x0000BE78
	public void Method7442(GEnum42 genum42_0)
	{
		if (genum42_0 < (GEnum42)0 || genum42_0 > (GEnum42)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this._recoveredType15785743 = genum42_0;
	}

	// Token: 0x06000BFF RID: 3071 RVA: 0x0000DC94 File Offset: 0x0000BE94
	public GEnum51 GetRecoveredType20645744_7443()
	{
		return this._recoveredType20645744;
	}

	// Token: 0x06000C00 RID: 3072 RVA: 0x0000DC9C File Offset: 0x0000BE9C
	public void Method7444(GEnum51 genum51_0)
	{
		if (genum51_0 < (GEnum51)0 || genum51_0 > (GEnum51)1)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this._recoveredType20645744 = genum51_0;
	}

	// Token: 0x06000C01 RID: 3073 RVA: 0x0000DCB8 File Offset: 0x0000BEB8
	public GEnum48 GetRecoveredType19705745_7445()
	{
		return this._recoveredType19705745;
	}

	// Token: 0x06000C02 RID: 3074 RVA: 0x0000DCC0 File Offset: 0x0000BEC0
	public void Method7446(GEnum48 genum48_0)
	{
		if (genum48_0 < (GEnum48)0 || genum48_0 > (GEnum48)2)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this._recoveredType19705745 = genum48_0;
	}

	// Token: 0x040005E7 RID: 1511
	private GEnum42 _recoveredType15785743;

	// Token: 0x040005E8 RID: 1512
	private GEnum51 _recoveredType20645744;

	// Token: 0x040005E9 RID: 1513
	private GEnum48 _recoveredType19705745;
}
