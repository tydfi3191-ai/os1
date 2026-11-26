using System;
using System.Collections.Generic;

// Token: 0x020005F4 RID: 1524
public sealed class GClass843 : GClass838
{
	// Token: 0x06002ED9 RID: 11993 RVA: 0x000238FA File Offset: 0x00021AFA
	internal GClass843(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)5);
	}

	// Token: 0x06002EDA RID: 11994 RVA: 0x00023916 File Offset: 0x00021B16
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		if (base.method_6())
		{
			this.list_7 = new List<bool>();
		}
		base.method_14(new GClass838.GDelegate81(this.method_18));
		return true;
	}

	// Token: 0x06002EDB RID: 11995 RVA: 0x00023951 File Offset: 0x00021B51
	internal override void Release()
	{
		this.list_5.Add(this.list_7);
		base.Release();
	}

	// Token: 0x06002EDC RID: 11996 RVA: 0x00124790 File Offset: 0x00122990
	internal override bool HasChanged()
	{
		int num = 0;
		using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (((GClass1056)enumerator.Current).IsNewCombo() != this.list_7[num])
				{
					return true;
				}
				num++;
			}
		}
		return false;
	}

	// Token: 0x06002EDD RID: 11997 RVA: 0x00124804 File Offset: 0x00122A04
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		foreach (object obj in this.list_2)
		{
			GClass1056 gclass = (GClass1056)obj;
			bool value = gclass.IsNewCombo();
			gclass.SetNewCombo(this.list_7[num]);
			this.list_7[num] = value;
			num++;
		}
		this.gclass902_0.gclass1095_0.method_0(false);
		this.gclass902_0.gclass572_0.gclass808_0.method_14(this.list_2);
	}

	// Token: 0x06002EDE RID: 11998 RVA: 0x0002396A File Offset: 0x00021B6A
	private void method_18(GClass1056 gclass1056_0)
	{
		this.list_7.Add(gclass1056_0.IsNewCombo());
	}

	// Token: 0x04002219 RID: 8729
	private List<bool> list_7 = new List<bool>();
}
