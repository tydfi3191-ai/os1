using System;
using System.Collections.Generic;

// Token: 0x0200062D RID: 1581
public sealed class GClass893 : GClass881
{
	// Token: 0x06002FE1 RID: 12257 RVA: 0x00024446 File Offset: 0x00022646
	internal GClass893(GClass899 gclass899_0, GEnum140 genum140_1) : base(gclass899_0, genum140_1)
	{
		base.method_1((GEnum141)19);
	}

	// Token: 0x06002FE2 RID: 12258 RVA: 0x00024458 File Offset: 0x00022658
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		if (base.method_6())
		{
			this.list_6 = new List<int>();
		}
		base.method_14(new GClass881.GDelegate82(this.method_15));
		return true;
	}

	// Token: 0x06002FE3 RID: 12259 RVA: 0x00024493 File Offset: 0x00022693
	internal override void Release()
	{
		this.list_5.Add(this.list_6);
		base.Release();
	}

	// Token: 0x06002FE4 RID: 12260 RVA: 0x001288D4 File Offset: 0x00126AD4
	internal override bool HasChanged()
	{
		int num = 0;
		using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (((GClass1539)enumerator.Current).int_0 != this.list_6[num])
				{
					return true;
				}
				num++;
			}
		}
		return false;
	}

	// Token: 0x06002FE5 RID: 12261 RVA: 0x00128948 File Offset: 0x00126B48
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		foreach (object obj in this.list_2)
		{
			GClass1539 gclass = (GClass1539)obj;
			GClass15.Method12592<int>(this.list_6, num, ref gclass.int_0);
			num++;
		}
	}

	// Token: 0x06002FE6 RID: 12262 RVA: 0x000244AC File Offset: 0x000226AC
	private void method_15(GClass1539 gclass1539_0)
	{
		this.list_6.Add(gclass1539_0.int_0);
	}

	// Token: 0x04002267 RID: 8807
	private List<int> list_6;
}
