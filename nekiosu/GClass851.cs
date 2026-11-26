using System;

// Token: 0x020005FF RID: 1535
public sealed class GClass851 : GClass838
{
	// Token: 0x06002F0E RID: 12046 RVA: 0x00023AC3 File Offset: 0x00021CC3
	internal GClass851(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)26);
	}

	// Token: 0x06002F0F RID: 12047 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CaptureBackup()
	{
		return true;
	}

	// Token: 0x06002F10 RID: 12048 RVA: 0x00023AD5 File Offset: 0x00021CD5
	internal override bool HasChanged()
	{
		return this.list_2.Count > 0;
	}

	// Token: 0x06002F11 RID: 12049 RVA: 0x00023AE5 File Offset: 0x00021CE5
	internal override void Apply(GEnum143 genum143_0)
	{
		base.method_17(new GDelegate130(this.gclass902_0.gclass572_0.gclass808_0.method_74));
	}
}
