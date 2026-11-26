using System;
using System.Collections.Generic;

// Token: 0x0200061B RID: 1563
public sealed class GClass872 : GClass861
{
	// Token: 0x06002F8B RID: 12171 RVA: 0x00023F4B File Offset: 0x0002214B
	internal GClass872(GClass898 gclass898_0, GEnum140 genum140_1) : base(gclass898_0, genum140_1)
	{
		base.method_1((GEnum141)30);
	}

	// Token: 0x06002F8C RID: 12172 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CaptureBackup()
	{
		return true;
	}

	// Token: 0x06002F8D RID: 12173 RVA: 0x00023F5D File Offset: 0x0002215D
	internal override bool HasChanged()
	{
		return this.list_7.Count > 0;
	}

	// Token: 0x06002F8E RID: 12174 RVA: 0x00127A90 File Offset: 0x00125C90
	internal override void Apply(GEnum143 genum143_0)
	{
		if (genum143_0 != (GEnum143)1)
		{
			if (genum143_0 != (GEnum143)2)
			{
				return;
			}
			using (List<GClass898.GClass832>.Enumerator enumerator = this.list_7.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass898.GClass832 gclass = enumerator.Current;
					GClass629 gclass629_ = gclass.gclass629_0;
					if (gclass629_ != null && gclass629_.gclass1360_0 != null)
					{
						if (gclass.int_0 >= gclass629_.gclass1360_0.list_0.Count)
						{
							gclass629_.gclass1360_0.list_0.Add(gclass.gclass1413_0);
						}
						else
						{
							gclass629_.gclass1360_0.list_0.Insert(gclass.int_0, gclass.gclass1413_0);
						}
					}
				}
				return;
			}
		}
		foreach (GClass898.GClass832 gclass2 in this.list_7)
		{
			GClass629 gclass629_2 = gclass2.gclass629_0;
			if (gclass629_2 != null && gclass629_2.gclass1360_0 != null)
			{
				gclass629_2.gclass1360_0.list_0.Remove(gclass2.gclass1413_0);
			}
		}
	}
}
