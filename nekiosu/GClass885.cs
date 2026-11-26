using System;
using System.Collections.Generic;

// Token: 0x02000623 RID: 1571
public sealed class GClass885 : GClass881
{
	// Token: 0x06002FAD RID: 12205 RVA: 0x000240E8 File Offset: 0x000222E8
	internal GClass885(GClass899 gclass899_0, GEnum140 genum140_1) : base(gclass899_0, genum140_1)
	{
		base.method_1((GEnum141)18);
	}

	// Token: 0x06002FAE RID: 12206 RVA: 0x000240FA File Offset: 0x000222FA
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		if (base.method_6())
		{
			this.list_6 = new List<double>();
		}
		base.method_14(new GClass881.GDelegate82(this.method_15));
		return true;
	}

	// Token: 0x06002FAF RID: 12207 RVA: 0x00024135 File Offset: 0x00022335
	internal override void Release()
	{
		this.list_5.Add(this.list_6);
		base.Release();
	}

	// Token: 0x06002FB0 RID: 12208 RVA: 0x00128170 File Offset: 0x00126370
	internal override bool HasChanged()
	{
		int num = 0;
		using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (((GClass1539)enumerator.Current).double_0 != this.list_6[num])
				{
					return true;
				}
				num++;
			}
		}
		return false;
	}

	// Token: 0x06002FB1 RID: 12209 RVA: 0x001281E4 File Offset: 0x001263E4
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		foreach (object obj in this.list_2)
		{
			GClass1539 gclass = (GClass1539)obj;
			GClass15.Method12592<double>(this.list_6, num, ref gclass.double_0);
			gclass.method_1(gclass.double_0 >= 0.0);
			num++;
		}
	}

	// Token: 0x06002FB2 RID: 12210 RVA: 0x0002414E File Offset: 0x0002234E
	private void method_15(GClass1539 gclass1539_0)
	{
		this.list_6.Add(gclass1539_0.double_0);
	}

	// Token: 0x04002260 RID: 8800
	private List<double> list_6;
}
