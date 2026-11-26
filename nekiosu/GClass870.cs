using System;

// Token: 0x02000615 RID: 1557
public sealed class GClass870 : GClass861
{
	// Token: 0x06002F75 RID: 12149 RVA: 0x00023EC3 File Offset: 0x000220C3
	internal GClass870(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)35);
	}

	// Token: 0x06002F76 RID: 12150 RVA: 0x001277B4 File Offset: 0x001259B4
	internal override bool CaptureBackup()
	{
		GClass629 gclass = (GClass629)this.list_2[0];
		this.genum275_0 = gclass.gclass1360_0.genum275_0;
		return true;
	}

	// Token: 0x06002F77 RID: 12151 RVA: 0x00023ED5 File Offset: 0x000220D5
	internal override bool HasChanged()
	{
		return ((GClass629)this.list_2[0]).gclass1360_0.genum275_0 != this.genum275_0;
	}

	// Token: 0x06002F78 RID: 12152 RVA: 0x001277E8 File Offset: 0x001259E8
	internal override void Apply(GEnum143 genum143_0)
	{
		GClass629 gclass = (GClass629)this.list_2[0];
		GEnum275 genum = gclass.gclass1360_0.genum275_0;
		gclass.gclass1360_0.genum275_0 = this.genum275_0;
		this.genum275_0 = genum;
		gclass.gclass1360_0.UpdateOriginOffset();
		base.method_17(gclass);
	}

	// Token: 0x04002249 RID: 8777
	private GEnum275 genum275_0;
}
