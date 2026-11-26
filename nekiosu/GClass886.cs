using System;
using System.Collections.Generic;

// Token: 0x02000624 RID: 1572
public sealed class GClass886 : GClass881
{
	// Token: 0x06002FB3 RID: 12211 RVA: 0x00024161 File Offset: 0x00022361
	internal GClass886(GClass899 gclass899_0, GEnum140 genum140_1) : base(gclass899_0, genum140_1)
	{
		base.method_1((GEnum141)1);
	}

	// Token: 0x06002FB4 RID: 12212 RVA: 0x00024172 File Offset: 0x00022372
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		if (base.method_6())
		{
			this.list_6 = new List<GEnum227>();
		}
		base.method_14(new GClass881.GDelegate82(this.method_15));
		return true;
	}

	// Token: 0x06002FB5 RID: 12213 RVA: 0x000241AD File Offset: 0x000223AD
	internal override void Release()
	{
		this.list_5.Add(this.list_6);
		base.Release();
	}

	// Token: 0x06002FB6 RID: 12214 RVA: 0x00128268 File Offset: 0x00126468
	internal override bool HasChanged()
	{
		int num = 0;
		using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (((GClass1539)enumerator.Current).genum227_0 != this.list_6[num])
				{
					return true;
				}
				num++;
			}
		}
		return false;
	}

	// Token: 0x06002FB7 RID: 12215 RVA: 0x001282DC File Offset: 0x001264DC
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		foreach (object obj in this.list_2)
		{
			GClass1539 gclass = (GClass1539)obj;
			GClass15.Method12592<GEnum227>(this.list_6, num, ref gclass.genum227_0);
			num++;
		}
	}

	// Token: 0x06002FB8 RID: 12216 RVA: 0x000241C6 File Offset: 0x000223C6
	private void method_15(GClass1539 gclass1539_0)
	{
		this.list_6.Add(gclass1539_0.genum227_0);
	}

	// Token: 0x04002261 RID: 8801
	private List<GEnum227> list_6;
}
