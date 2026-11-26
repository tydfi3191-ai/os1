using System;

// Token: 0x02000627 RID: 1575
public sealed class GClass889 : GClass881
{
	// Token: 0x06002FC5 RID: 12229 RVA: 0x000242CA File Offset: 0x000224CA
	internal GClass889(GClass899 gclass899_0, GEnum140 genum140_1) : base(gclass899_0, genum140_1)
	{
		base.method_1((GEnum141)9);
	}

	// Token: 0x06002FC6 RID: 12230 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CaptureBackup()
	{
		return true;
	}

	// Token: 0x06002FC7 RID: 12231 RVA: 0x0002372D File Offset: 0x0002192D
	internal override bool HasChanged()
	{
		return this.list_4.Count > 0;
	}

	// Token: 0x06002FC8 RID: 12232 RVA: 0x00128524 File Offset: 0x00126724
	internal override void Apply(GEnum143 genum143_0)
	{
		if (genum143_0 == (GEnum143)1)
		{
			foreach (object obj in this.list_4)
			{
				GClass1539 item = (GClass1539)obj;
				GClass1519.smethod_80().Add(item);
			}
			GClass1519.smethod_68();
			GClass1519.smethod_69(true);
			return;
		}
		if (genum143_0 != (GEnum143)2)
		{
			return;
		}
		foreach (object obj2 in this.list_4)
		{
			GClass1539 item2 = (GClass1539)obj2;
			GClass1519.smethod_80().Remove(item2);
		}
		GClass1519.smethod_68();
		GClass1519.smethod_69(false);
	}
}
