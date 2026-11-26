using System;

// Token: 0x020005FD RID: 1533
public sealed class GClass860 : GClass859
{
	// Token: 0x06002F09 RID: 12041 RVA: 0x00023A90 File Offset: 0x00021C90
	internal GClass860(GClass897 gclass897_0, GEnum140 genum140_1) : base(gclass897_0, genum140_1)
	{
		base.method_1((GEnum141)0);
	}

	// Token: 0x06002F0A RID: 12042 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CaptureBackup()
	{
		return true;
	}

	// Token: 0x06002F0B RID: 12043 RVA: 0x00023AA1 File Offset: 0x00021CA1
	internal override bool HasChanged()
	{
		return GClass1507.smethod_4().int_15 != (int)this.list_2[0];
	}

	// Token: 0x06002F0C RID: 12044 RVA: 0x00125BAC File Offset: 0x00123DAC
	internal override void Apply(GEnum143 genum143_0)
	{
		int int_ = GClass1507.smethod_4().int_15;
		GClass1507.smethod_4().int_15 = (int)this.list_2[0];
		this.list_2[0] = int_;
	}
}
