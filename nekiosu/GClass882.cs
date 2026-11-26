using System;

// Token: 0x02000605 RID: 1541
public sealed class GClass882 : GClass881
{
	// Token: 0x06002F32 RID: 12082 RVA: 0x00023C8B File Offset: 0x00021E8B
	internal GClass882(GClass899 gclass899_0, GEnum140 genum140_1) : base(gclass899_0, genum140_1)
	{
		base.method_1((GEnum141)16);
	}

	// Token: 0x06002F33 RID: 12083 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool UsesObjectLists()
	{
		return false;
	}

	// Token: 0x06002F34 RID: 12084 RVA: 0x00023C9D File Offset: 0x00021E9D
	internal override bool CaptureBackup()
	{
		this.double_0 = GClass1507.smethod_4().double_0;
		return true;
	}

	// Token: 0x06002F35 RID: 12085 RVA: 0x00023CB0 File Offset: 0x00021EB0
	internal override void Release()
	{
		this.double_0 = 0.0;
		base.Release();
	}

	// Token: 0x06002F36 RID: 12086 RVA: 0x00023CC7 File Offset: 0x00021EC7
	internal override bool HasChanged()
	{
		return this.double_0 != GClass1507.smethod_4().double_0;
	}

	// Token: 0x06002F37 RID: 12087 RVA: 0x0012637C File Offset: 0x0012457C
	internal override void Apply(GEnum143 genum143_0)
	{
		double num = GClass1507.smethod_4().double_0;
		GClass1507.smethod_4().double_0 = this.double_0;
		this.double_0 = num;
		this.gclass902_0.gclass1095_0.RecalculateDifficulty(false, true, true);
	}

	// Token: 0x04002234 RID: 8756
	private double double_0;
}
