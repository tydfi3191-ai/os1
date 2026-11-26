using System;

// Token: 0x0200002D RID: 45
public sealed class GClass25
{
	// Token: 0x060000FD RID: 253 RVA: 0x00006FE4 File Offset: 0x000051E4
	public GClass25(bool bool_0, GClass27 gclass27_0, GClass27 gclass27_1)
	{
		if (gclass27_0 == null)
		{
			throw new ArgumentNullException("modulus");
		}
		if (gclass27_1 == null)
		{
			throw new ArgumentNullException("exponent");
		}
		this.flag2 = bool_0;
		this._recoveredType01460030 = gclass27_0;
		this._recoveredType01460031 = gclass27_1;
	}

	// Token: 0x060000FE RID: 254 RVA: 0x0000701D File Offset: 0x0000521D
	public bool GetFlag0029_114()
	{
		return this.flag2;
	}

	// Token: 0x060000FF RID: 255 RVA: 0x00007025 File Offset: 0x00005225
	public GClass27 GetRecoveredType01460030_115()
	{
		return this._recoveredType01460030;
	}

	// Token: 0x06000100 RID: 256 RVA: 0x0000702D File Offset: 0x0000522D
	public GClass27 GetRecoveredType01460031_116()
	{
		return this._recoveredType01460031;
	}

	// Token: 0x0400006A RID: 106
	private readonly bool flag2;

	// Token: 0x0400006B RID: 107
	private readonly GClass27 _recoveredType01460030;

	// Token: 0x0400006C RID: 108
	private readonly GClass27 _recoveredType01460031;
}
