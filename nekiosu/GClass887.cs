using System;
using System.Collections.Generic;

// Token: 0x02000625 RID: 1573
public sealed class GClass887 : GClass881
{
	// Token: 0x06002FB9 RID: 12217 RVA: 0x000241D9 File Offset: 0x000223D9
	internal GClass887(GClass899 gclass899_0, GEnum140 genum140_1) : base(gclass899_0, genum140_1)
	{
		base.method_1((GEnum141)20);
	}

	// Token: 0x06002FBA RID: 12218 RVA: 0x000241EB File Offset: 0x000223EB
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		if (base.method_6())
		{
			this.list_6 = new List<bool>();
		}
		base.method_14(new GClass881.GDelegate82(this.method_15));
		return true;
	}

	// Token: 0x06002FBB RID: 12219 RVA: 0x00024226 File Offset: 0x00022426
	internal override void Release()
	{
		this.list_5.Add(this.list_6);
		base.Release();
	}

	// Token: 0x06002FBC RID: 12220 RVA: 0x00128348 File Offset: 0x00126548
	internal override bool HasChanged()
	{
		int num = 0;
		using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (((GClass1539)enumerator.Current).method_2() != this.list_6[num])
				{
					return true;
				}
				num++;
			}
		}
		return false;
	}

	// Token: 0x06002FBD RID: 12221 RVA: 0x001283BC File Offset: 0x001265BC
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		foreach (object obj in this.list_2)
		{
			GClass1539 gclass = (GClass1539)obj;
			bool value = gclass.method_2();
			gclass.method_3(this.list_6[num]);
			this.list_6[num] = value;
			num++;
		}
	}

	// Token: 0x06002FBE RID: 12222 RVA: 0x0002423F File Offset: 0x0002243F
	private void method_15(GClass1539 gclass1539_0)
	{
		this.list_6.Add(gclass1539_0.method_2());
	}

	// Token: 0x04002262 RID: 8802
	private List<bool> list_6;
}
