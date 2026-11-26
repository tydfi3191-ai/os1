using System;

// Token: 0x02000622 RID: 1570
public sealed class GClass884 : GClass881
{
	// Token: 0x06002FA9 RID: 12201 RVA: 0x000240D7 File Offset: 0x000222D7
	internal GClass884(GClass899 gclass899_0, GEnum140 genum140_1) : base(gclass899_0, genum140_1)
	{
		base.method_1((GEnum141)8);
	}

	// Token: 0x06002FAA RID: 12202 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CaptureBackup()
	{
		return true;
	}

	// Token: 0x06002FAB RID: 12203 RVA: 0x000236FA File Offset: 0x000218FA
	internal override bool HasChanged()
	{
		return this.list_3.Count > 0;
	}

	// Token: 0x06002FAC RID: 12204 RVA: 0x001280A4 File Offset: 0x001262A4
	internal override void Apply(GEnum143 genum143_0)
	{
		if (genum143_0 == (GEnum143)1)
		{
			foreach (object obj in this.list_3)
			{
				GClass1539 item = (GClass1539)obj;
				GClass1519.smethod_80().Remove(item);
			}
			GClass1519.smethod_68();
			GClass1519.smethod_69(false);
			return;
		}
		if (genum143_0 != (GEnum143)2)
		{
			return;
		}
		foreach (object obj2 in this.list_3)
		{
			GClass1539 item2 = (GClass1539)obj2;
			GClass1519.smethod_80().Add(item2);
		}
		GClass1519.smethod_68();
		GClass1519.smethod_69(true);
	}
}
