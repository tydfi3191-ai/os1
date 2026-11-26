using System;

// Token: 0x020005EC RID: 1516
public sealed class GClass837 : GClass834
{
	// Token: 0x06002EB1 RID: 11953 RVA: 0x0002371B File Offset: 0x0002191B
	internal GClass837(GClass895 gclass895_0, GEnum140 genum140_1) : base(gclass895_0, genum140_1)
	{
		base.method_1((GEnum141)9);
	}

	// Token: 0x06002EB2 RID: 11954 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CaptureBackup()
	{
		return true;
	}

	// Token: 0x06002EB3 RID: 11955 RVA: 0x0002372D File Offset: 0x0002192D
	internal override bool HasChanged()
	{
		return this.list_4.Count > 0;
	}

	// Token: 0x06002EB4 RID: 11956 RVA: 0x001235E4 File Offset: 0x001217E4
	internal override void Apply(GEnum143 genum143_0)
	{
		if (genum143_0 == (GEnum143)1)
		{
			foreach (object obj in this.list_4)
			{
				int item = (int)obj;
				this.gclass902_0.gclass1095_0.list_1.Add(item);
			}
			this.gclass902_0.gclass1095_0.list_1.Sort();
			return;
		}
		if (genum143_0 != (GEnum143)2)
		{
			return;
		}
		foreach (object obj2 in this.list_4)
		{
			int item2 = (int)obj2;
			this.gclass902_0.gclass1095_0.list_1.Remove(item2);
		}
		this.gclass902_0.gclass1095_0.list_1.Sort();
	}
}
