using System;
using System.Collections.Generic;

// Token: 0x0200060C RID: 1548
public sealed class GClass865 : GClass861
{
	// Token: 0x06002F53 RID: 12115 RVA: 0x00023E31 File Offset: 0x00022031
	internal GClass865(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)8);
	}

	// Token: 0x06002F54 RID: 12116 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CaptureBackup()
	{
		return true;
	}

	// Token: 0x06002F55 RID: 12117 RVA: 0x000236FA File Offset: 0x000218FA
	internal override bool HasChanged()
	{
		return this.list_3.Count > 0;
	}

	// Token: 0x06002F56 RID: 12118 RVA: 0x00126988 File Offset: 0x00124B88
	internal override void Apply(GEnum143 genum143_0)
	{
		if (genum143_0 != (GEnum143)1)
		{
			if (genum143_0 != (GEnum143)2)
			{
				goto IL_99;
			}
			using (List<object>.Enumerator enumerator = this.list_3.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					GClass629 gclass629_ = (GClass629)obj;
					this.gclass902_0.gclass635_0.method_4(gclass629_);
				}
				goto IL_99;
			}
		}
		foreach (object obj2 in this.list_3)
		{
			GClass629 gclass629_2 = (GClass629)obj2;
			this.gclass902_0.gclass635_0.method_7(gclass629_2);
		}
		IL_99:
		base.method_18();
	}
}
