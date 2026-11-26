using System;
using System.Collections.Generic;

// Token: 0x020005EF RID: 1519
public sealed class GClass840 : GClass838
{
	// Token: 0x06002EBA RID: 11962 RVA: 0x00023774 File Offset: 0x00021974
	internal GClass840(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)8);
	}

	// Token: 0x06002EBB RID: 11963 RVA: 0x00009E06 File Offset: 0x00008006
	protected override bool SelectsListByFlags()
	{
		return true;
	}

	// Token: 0x06002EBC RID: 11964 RVA: 0x00023785 File Offset: 0x00021985
	internal override bool CaptureBackup()
	{
		GClass15.RemoveCommonItems<object>(this.list_3, this.list_4);
		return true;
	}

	// Token: 0x06002EBD RID: 11965 RVA: 0x000236FA File Offset: 0x000218FA
	internal override bool HasChanged()
	{
		return this.list_3.Count > 0;
	}

	// Token: 0x06002EBE RID: 11966 RVA: 0x0012372C File Offset: 0x0012192C
	internal override void Apply(GEnum143 genum143_0)
	{
		this.gclass902_0.gclass572_0.gclass808_0.method_64();
		if (genum143_0 != (GEnum143)1)
		{
			if (genum143_0 != (GEnum143)2)
			{
				goto IL_166;
			}
			if (this.list_4.Count > 0)
			{
				foreach (object obj in this.list_4)
				{
					GClass1056 gclass1056_ = (GClass1056)obj;
					this.gclass902_0.gclass1095_0.method_19(gclass1056_, false);
				}
			}
			using (List<object>.Enumerator enumerator = this.list_3.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj2 = enumerator.Current;
					GClass1056 gclass1056_2 = (GClass1056)obj2;
					this.gclass902_0.gclass1095_0.AddHitObject(gclass1056_2, false, true);
				}
				goto IL_166;
			}
		}
		foreach (object obj3 in this.list_3)
		{
			GClass1056 gclass1056_3 = (GClass1056)obj3;
			this.gclass902_0.gclass1095_0.method_19(gclass1056_3, false);
		}
		if (this.list_4.Count > 0)
		{
			foreach (object obj4 in this.list_4)
			{
				GClass1056 gclass1056_4 = (GClass1056)obj4;
				this.gclass902_0.gclass1095_0.AddHitObject(gclass1056_4, false, true);
			}
		}
		IL_166:
		this.gclass902_0.gclass572_0.gclass808_0.method_15();
		this.gclass902_0.gclass1095_0.method_0(true);
		this.gclass902_0.gclass1095_0.method_57();
	}
}
