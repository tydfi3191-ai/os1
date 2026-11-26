using System;
using System.Collections.Generic;

// Token: 0x020005F0 RID: 1520
public sealed class GClass841 : GClass838
{
	// Token: 0x06002EBF RID: 11967 RVA: 0x00023799 File Offset: 0x00021999
	internal GClass841(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)6);
	}

	// Token: 0x06002EC0 RID: 11968 RVA: 0x000237B5 File Offset: 0x000219B5
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		if (base.method_6())
		{
			this.list_7 = new List<int>();
		}
		base.method_14(new GClass838.GDelegate81(this.method_18));
		return true;
	}

	// Token: 0x06002EC1 RID: 11969 RVA: 0x000237F0 File Offset: 0x000219F0
	internal override void Release()
	{
		this.list_5.Add(this.list_7);
		base.Release();
	}

	// Token: 0x06002EC2 RID: 11970 RVA: 0x0012390C File Offset: 0x00121B0C
	internal override bool HasChanged()
	{
		int num = 0;
		using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (((GClass1056)enumerator.Current).int_4 != this.list_7[num])
				{
					return true;
				}
				num++;
			}
		}
		return false;
	}

	// Token: 0x06002EC3 RID: 11971 RVA: 0x00123980 File Offset: 0x00121B80
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		foreach (object obj in this.list_2)
		{
			GClass1056 gclass = (GClass1056)obj;
			GClass15.Method12592<int>(this.list_7, num, ref gclass.int_4);
			num++;
		}
		this.gclass902_0.gclass1095_0.method_0(false);
	}

	// Token: 0x06002EC4 RID: 11972 RVA: 0x00023809 File Offset: 0x00021A09
	private void method_18(GClass1056 gclass1056_0)
	{
		this.list_7.Add(gclass1056_0.int_4);
	}

	// Token: 0x0400220E RID: 8718
	private List<int> list_7 = new List<int>();
}
