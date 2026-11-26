using System;

// Token: 0x02000607 RID: 1543
public sealed class GClass883 : GClass881
{
	// Token: 0x06002F3D RID: 12093 RVA: 0x00023D3C File Offset: 0x00021F3C
	internal GClass883(GClass899 gclass899_0, GEnum140 genum140_1) : base(gclass899_0, genum140_1)
	{
		base.method_1((GEnum141)17);
	}

	// Token: 0x06002F3E RID: 12094 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool UsesObjectLists()
	{
		return false;
	}

	// Token: 0x06002F3F RID: 12095 RVA: 0x00023D4E File Offset: 0x00021F4E
	internal override bool CaptureBackup()
	{
		this.double_0 = GClass1507.smethod_4().double_1;
		return true;
	}

	// Token: 0x06002F40 RID: 12096 RVA: 0x00023D61 File Offset: 0x00021F61
	internal override void Release()
	{
		this.double_0 = 0.0;
		base.Release();
	}

	// Token: 0x06002F41 RID: 12097 RVA: 0x00023D78 File Offset: 0x00021F78
	internal override bool HasChanged()
	{
		return this.double_0 != GClass1507.smethod_4().double_1;
	}

	// Token: 0x06002F42 RID: 12098 RVA: 0x00126738 File Offset: 0x00124938
	internal override void Apply(GEnum143 genum143_0)
	{
		double double_ = GClass1507.smethod_4().double_1;
		GClass1507.smethod_4().double_1 = this.double_0;
		this.double_0 = double_;
		this.gclass902_0.gclass1095_0.RecalculateDifficulty(false, true, true);
	}

	// Token: 0x04002236 RID: 8758
	private double double_0;
}
