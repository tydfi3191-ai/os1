using System;

// Token: 0x02000600 RID: 1536
public sealed class GClass858 : GClass857
{
	// Token: 0x06002F12 RID: 12050 RVA: 0x00023B08 File Offset: 0x00021D08
	internal GClass858(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)25);
	}

	// Token: 0x06002F13 RID: 12051 RVA: 0x00023B1A File Offset: 0x00021D1A
	internal override bool CaptureBackup()
	{
		return !base.method_12((GEnum140)16) || base.CaptureBackup();
	}

	// Token: 0x06002F14 RID: 12052 RVA: 0x00023B2E File Offset: 0x00021D2E
	internal override bool HasChanged()
	{
		return !base.method_12((GEnum140)16) || base.HasChanged();
	}

	// Token: 0x06002F15 RID: 12053 RVA: 0x00125BF4 File Offset: 0x00123DF4
	internal override void Apply(GEnum143 genum143_0)
	{
		GClass572 gclass572_ = this.gclass902_0.gclass572_0;
		if (base.method_12((GEnum140)4))
		{
			if (genum143_0 == (GEnum143)1)
			{
				base.method_17(new GDelegate130(gclass572_.gclass808_0.method_75));
				return;
			}
			if (genum143_0 != (GEnum143)2)
			{
				return;
			}
			base.method_17(new GDelegate130(gclass572_.gclass808_0.method_76));
			return;
		}
		else
		{
			if (!base.method_12((GEnum140)8))
			{
				if (base.method_12((GEnum140)16))
				{
					base.Apply(genum143_0);
				}
				return;
			}
			if (genum143_0 == (GEnum143)1)
			{
				base.method_17(new GDelegate130(gclass572_.gclass808_0.method_76));
				return;
			}
			if (genum143_0 != (GEnum143)2)
			{
				return;
			}
			base.method_17(new GDelegate130(gclass572_.gclass808_0.method_75));
			return;
		}
	}
}
