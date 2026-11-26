using System;
using System.Collections.Generic;

// Token: 0x0200060E RID: 1550
public sealed class GClass867 : GClass861
{
	// Token: 0x06002F5B RID: 12123 RVA: 0x00023E53 File Offset: 0x00022053
	internal GClass867(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)9);
	}

	// Token: 0x06002F5C RID: 12124 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CaptureBackup()
	{
		return true;
	}

	// Token: 0x06002F5D RID: 12125 RVA: 0x0002372D File Offset: 0x0002192D
	internal override bool HasChanged()
	{
		return this.list_4.Count > 0;
	}

	// Token: 0x06002F5E RID: 12126 RVA: 0x00126B04 File Offset: 0x00124D04
	internal override void Apply(GEnum143 genum143_0)
	{
		if (genum143_0 != (GEnum143)1)
		{
			if (genum143_0 != (GEnum143)2)
			{
				goto IL_99;
			}
			using (List<object>.Enumerator enumerator = this.list_4.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					GClass629 gclass629_ = (GClass629)obj;
					this.gclass902_0.gclass635_0.method_7(gclass629_);
				}
				goto IL_99;
			}
		}
		foreach (object obj2 in this.list_4)
		{
			GClass629 gclass629_2 = (GClass629)obj2;
			this.gclass902_0.gclass635_0.method_4(gclass629_2);
		}
		IL_99:
		base.method_18();
	}
}
