using System;
using System.Collections.Generic;

// Token: 0x0200062A RID: 1578
public sealed class GClass892 : GClass881
{
	// Token: 0x06002FD5 RID: 12245 RVA: 0x000243CD File Offset: 0x000225CD
	internal GClass892(GClass899 gclass899_0, GEnum140 genum140_1) : base(gclass899_0, genum140_1)
	{
		base.method_1((GEnum141)21);
	}

	// Token: 0x06002FD6 RID: 12246 RVA: 0x000243DF File Offset: 0x000225DF
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		if (base.method_6())
		{
			this.list_6 = new List<GEnum226>();
		}
		base.method_14(new GClass881.GDelegate82(this.method_15));
		return true;
	}

	// Token: 0x06002FD7 RID: 12247 RVA: 0x0002441A File Offset: 0x0002261A
	internal override void Release()
	{
		this.list_5.Add(this.list_6);
		base.Release();
	}

	// Token: 0x06002FD8 RID: 12248 RVA: 0x001287B0 File Offset: 0x001269B0
	internal override bool HasChanged()
	{
		int num = 0;
		using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (((GClass1539)enumerator.Current).genum226_0 != this.list_6[num])
				{
					return true;
				}
				num++;
			}
		}
		return false;
	}

	// Token: 0x06002FD9 RID: 12249 RVA: 0x00128824 File Offset: 0x00126A24
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		foreach (object obj in this.list_2)
		{
			GClass1539 gclass = (GClass1539)obj;
			GClass15.Method12592<GEnum226>(this.list_6, num, ref gclass.genum226_0);
			num++;
		}
	}

	// Token: 0x06002FDA RID: 12250 RVA: 0x00024433 File Offset: 0x00022633
	private void method_15(GClass1539 gclass1539_0)
	{
		this.list_6.Add(gclass1539_0.genum226_0);
	}

	// Token: 0x04002266 RID: 8806
	private List<GEnum226> list_6;
}
