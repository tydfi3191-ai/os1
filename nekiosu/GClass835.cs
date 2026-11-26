using System;
using System.Collections.Generic;

// Token: 0x020005EA RID: 1514
public sealed class GClass835 : GClass834
{
	// Token: 0x06002EA9 RID: 11945 RVA: 0x000236E9 File Offset: 0x000218E9
	internal GClass835(GClass895 gclass895_0, GEnum140 genum140_1) : base(gclass895_0, genum140_1)
	{
		base.method_1((GEnum141)8);
	}

	// Token: 0x06002EAA RID: 11946 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CaptureBackup()
	{
		return true;
	}

	// Token: 0x06002EAB RID: 11947 RVA: 0x000236FA File Offset: 0x000218FA
	internal override bool HasChanged()
	{
		return this.list_3.Count > 0;
	}

	// Token: 0x06002EAC RID: 11948 RVA: 0x00123418 File Offset: 0x00121618
	internal override void Apply(GEnum143 genum143_0)
	{
		if (genum143_0 != (GEnum143)1)
		{
			if (genum143_0 != (GEnum143)2)
			{
				goto IL_A4;
			}
			using (List<object>.Enumerator enumerator = this.list_3.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					int item = (int)obj;
					this.gclass902_0.gclass1095_0.list_1.Add(item);
				}
				goto IL_A4;
			}
		}
		foreach (object obj2 in this.list_3)
		{
			int item2 = (int)obj2;
			this.gclass902_0.gclass1095_0.list_1.Remove(item2);
		}
		IL_A4:
		this.gclass902_0.gclass1095_0.list_1.Sort();
	}
}
