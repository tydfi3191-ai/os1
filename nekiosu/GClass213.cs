using System;

// Token: 0x020001AD RID: 429
public sealed class GClass213 : GClass211
{
	// Token: 0x06000DD4 RID: 3540 RVA: 0x0000F2BC File Offset: 0x0000D4BC
	public GClass213(byte[] byte_0, GEnum34 genum34_0) : base(byte_0, GEnum39.Binary)
	{
		this.SetRecoveredType06609017_11351(genum34_0);
	}

	// Token: 0x06000DD5 RID: 3541 RVA: 0x0000F2CD File Offset: 0x0000D4CD
	public GEnum34 GetRecoveredType06609017_11350()
	{
		return this._recoveredType06609017;
	}

	// Token: 0x06000DD6 RID: 3542 RVA: 0x0000F2D5 File Offset: 0x0000D4D5
	public void SetRecoveredType06609017_11351(GEnum34 genum34_0)
	{
		this._recoveredType06609017 = genum34_0;
	}

	// Token: 0x040006D1 RID: 1745
	private GEnum34 _recoveredType06609017;
}
