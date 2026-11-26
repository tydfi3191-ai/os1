using System;

// Token: 0x020005EE RID: 1518
public sealed class GClass839 : GClass838
{
	// Token: 0x06002EB6 RID: 11958 RVA: 0x00023747 File Offset: 0x00021947
	internal GClass839(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)24);
	}

	// Token: 0x06002EB7 RID: 11959 RVA: 0x00023759 File Offset: 0x00021959
	internal override bool CaptureBackup()
	{
		if (!base.method_12((GEnum140)1) && !base.method_12((GEnum140)2))
		{
			throw new NotImplementedException();
		}
		return true;
	}

	// Token: 0x06002EB8 RID: 11960 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool HasChanged()
	{
		return true;
	}

	// Token: 0x06002EB9 RID: 11961 RVA: 0x001236D8 File Offset: 0x001218D8
	internal override void Apply(GEnum143 genum143_0)
	{
		GClass572 gclass572_ = this.gclass902_0.gclass572_0;
		if (base.method_12((GEnum140)1))
		{
			base.method_17(new GDelegate130(gclass572_.gclass808_0.FlipHorizontally));
			return;
		}
		base.method_17(new GDelegate130(gclass572_.gclass808_0.FlipVertically));
	}
}
