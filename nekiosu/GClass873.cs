using System;
using System.Collections.Generic;

// Token: 0x0200061C RID: 1564
public sealed class GClass873 : GClass861
{
	// Token: 0x06002F8F RID: 12175 RVA: 0x00023F6D File Offset: 0x0002216D
	internal GClass873(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)31);
	}

	// Token: 0x06002F90 RID: 12176 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CaptureBackup()
	{
		return true;
	}

	// Token: 0x06002F91 RID: 12177 RVA: 0x00023F7F File Offset: 0x0002217F
	internal override bool HasChanged()
	{
		return this.list_8.Count > 0;
	}

	// Token: 0x06002F92 RID: 12178 RVA: 0x00127BB4 File Offset: 0x00125DB4
	internal override void Apply(GEnum143 genum143_0)
	{
		if (genum143_0 != (GEnum143)1)
		{
			if (genum143_0 != (GEnum143)2)
			{
				return;
			}
			using (List<GClass898.GClass832>.Enumerator enumerator = this.list_8.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass898.GClass832 gclass = enumerator.Current;
					GClass629 gclass629_ = gclass.gclass629_0;
					if (gclass629_ != null && gclass629_.gclass1360_0 != null)
					{
						gclass629_.gclass1360_0.list_0.Remove(gclass.gclass1413_0);
					}
				}
				return;
			}
		}
		foreach (GClass898.GClass832 gclass2 in this.list_8)
		{
			GClass629 gclass629_2 = gclass2.gclass629_0;
			if (gclass629_2 != null && gclass629_2.gclass1360_0 != null)
			{
				if (gclass2.int_0 >= gclass629_2.gclass1360_0.list_0.Count)
				{
					gclass629_2.gclass1360_0.list_0.Add(gclass2.gclass1413_0);
				}
				else
				{
					gclass629_2.gclass1360_0.list_0.Insert(gclass2.int_0, gclass2.gclass1413_0);
				}
			}
		}
	}
}
