using System;
using System.Collections.Generic;

// Token: 0x02000629 RID: 1577
public sealed class GClass891 : GClass881
{
	// Token: 0x06002FCF RID: 12239 RVA: 0x00024355 File Offset: 0x00022555
	internal GClass891(GClass899 gclass899_0, GEnum140 genum140_1) : base(gclass899_0, genum140_1)
	{
		base.method_1((GEnum141)3);
	}

	// Token: 0x06002FD0 RID: 12240 RVA: 0x00024366 File Offset: 0x00022566
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		if (base.method_6())
		{
			this.list_6 = new List<GEnum225>();
		}
		base.method_14(new GClass881.GDelegate82(this.method_15));
		return true;
	}

	// Token: 0x06002FD1 RID: 12241 RVA: 0x000243A1 File Offset: 0x000225A1
	internal override void Release()
	{
		this.list_5.Add(this.list_6);
		base.Release();
	}

	// Token: 0x06002FD2 RID: 12242 RVA: 0x001286D0 File Offset: 0x001268D0
	internal override bool HasChanged()
	{
		int num = 0;
		using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (((GClass1539)enumerator.Current).genum225_0 != this.list_6[num])
				{
					return true;
				}
				num++;
			}
		}
		return false;
	}

	// Token: 0x06002FD3 RID: 12243 RVA: 0x00128744 File Offset: 0x00126944
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		foreach (object obj in this.list_2)
		{
			GClass1539 gclass = (GClass1539)obj;
			GClass15.Method12592<GEnum225>(this.list_6, num, ref gclass.genum225_0);
			num++;
		}
	}

	// Token: 0x06002FD4 RID: 12244 RVA: 0x000243BA File Offset: 0x000225BA
	private void method_15(GClass1539 gclass1539_0)
	{
		this.list_6.Add(gclass1539_0.genum225_0);
	}

	// Token: 0x04002265 RID: 8805
	private List<GEnum225> list_6;
}
