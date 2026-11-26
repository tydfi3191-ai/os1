using System;
using System.Collections.Generic;

// Token: 0x02000628 RID: 1576
public sealed class GClass890 : GClass881
{
	// Token: 0x06002FC9 RID: 12233 RVA: 0x000242DC File Offset: 0x000224DC
	internal GClass890(GClass899 gclass899_0, GEnum140 genum140_1) : base(gclass899_0, genum140_1)
	{
		base.method_1((GEnum141)22);
	}

	// Token: 0x06002FCA RID: 12234 RVA: 0x000242EE File Offset: 0x000224EE
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		if (base.method_6())
		{
			this.list_6 = new List<GEnum224>();
		}
		base.method_14(new GClass881.GDelegate82(this.method_15));
		return true;
	}

	// Token: 0x06002FCB RID: 12235 RVA: 0x00024329 File Offset: 0x00022529
	internal override void Release()
	{
		this.list_5.Add(this.list_6);
		base.Release();
	}

	// Token: 0x06002FCC RID: 12236 RVA: 0x001285F0 File Offset: 0x001267F0
	internal override bool HasChanged()
	{
		int num = 0;
		using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (((GClass1539)enumerator.Current).genum224_0 != this.list_6[num])
				{
					return true;
				}
				num++;
			}
		}
		return false;
	}

	// Token: 0x06002FCD RID: 12237 RVA: 0x00128664 File Offset: 0x00126864
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		foreach (object obj in this.list_2)
		{
			GClass1539 gclass = (GClass1539)obj;
			GClass15.Method12592<GEnum224>(this.list_6, num, ref gclass.genum224_0);
			num++;
		}
	}

	// Token: 0x06002FCE RID: 12238 RVA: 0x00024342 File Offset: 0x00022542
	private void method_15(GClass1539 gclass1539_0)
	{
		this.list_6.Add(gclass1539_0.genum224_0);
	}

	// Token: 0x04002264 RID: 8804
	private List<GEnum224> list_6;
}
