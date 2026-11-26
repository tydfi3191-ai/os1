using System;
using System.Collections.Generic;

// Token: 0x020005EB RID: 1515
public sealed class GClass836 : GClass834
{
	// Token: 0x06002EAD RID: 11949 RVA: 0x0002370A File Offset: 0x0002190A
	internal GClass836(GClass895 gclass895_0, GEnum140 genum140_1) : base(gclass895_0, genum140_1)
	{
		base.method_1((GEnum141)0);
	}

	// Token: 0x06002EAE RID: 11950 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CaptureBackup()
	{
		return true;
	}

	// Token: 0x06002EAF RID: 11951 RVA: 0x001234FC File Offset: 0x001216FC
	internal override bool HasChanged()
	{
		int num = 0;
		using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if ((int)enumerator.Current != this.gclass902_0.gclass1095_0.list_1[num])
				{
					return true;
				}
				num++;
			}
		}
		return false;
	}

	// Token: 0x06002EB0 RID: 11952 RVA: 0x00123574 File Offset: 0x00121774
	internal override void Apply(GEnum143 genum143_0)
	{
		List<int> list_ = this.gclass902_0.gclass1095_0.list_1;
		for (int i = 0; i < this.list_2.Count; i++)
		{
			int num = (int)this.list_2[i];
			if (list_[i] != num)
			{
				this.list_2[i] = list_[i];
				list_[i] = num;
			}
		}
	}
}
