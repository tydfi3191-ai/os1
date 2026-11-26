using System;
using System.Collections.Generic;

// Token: 0x020005F7 RID: 1527
public sealed class GClass845 : GClass838
{
	// Token: 0x06002EE8 RID: 12008 RVA: 0x000239CE File Offset: 0x00021BCE
	internal GClass845(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)9);
	}

	// Token: 0x06002EE9 RID: 12009 RVA: 0x000239E0 File Offset: 0x00021BE0
	internal override bool CaptureBackup()
	{
		GClass15.RemoveCommonItems<object>(this.list_4, this.list_3);
		return true;
	}

	// Token: 0x06002EEA RID: 12010 RVA: 0x0002372D File Offset: 0x0002192D
	internal override bool HasChanged()
	{
		return this.list_4.Count > 0;
	}

	// Token: 0x06002EEB RID: 12011 RVA: 0x00124BB0 File Offset: 0x00122DB0
	internal override void Apply(GEnum143 genum143_0)
	{
		if (genum143_0 != (GEnum143)1)
		{
			if (genum143_0 != (GEnum143)2)
			{
				goto IL_9D;
			}
			using (List<object>.Enumerator enumerator = this.list_4.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					GClass1056 gclass1056_ = (GClass1056)obj;
					this.gclass902_0.gclass1095_0.method_19(gclass1056_, false);
				}
				goto IL_9D;
			}
		}
		foreach (object obj2 in this.list_4)
		{
			GClass1056 gclass1056_2 = (GClass1056)obj2;
			this.gclass902_0.gclass1095_0.AddHitObject(gclass1056_2, false, true);
		}
		IL_9D:
		this.gclass902_0.gclass572_0.gclass808_0.method_15();
		this.gclass902_0.gclass1095_0.method_0(true);
		this.gclass902_0.gclass1095_0.method_57();
	}
}
