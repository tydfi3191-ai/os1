using System;
using System.Collections.Generic;

// Token: 0x02000626 RID: 1574
public sealed class GClass888 : GClass881
{
	// Token: 0x06002FBF RID: 12223 RVA: 0x00024252 File Offset: 0x00022452
	internal GClass888(GClass899 gclass899_0, GEnum140 genum140_1) : base(gclass899_0, genum140_1)
	{
		base.method_1((GEnum141)0);
	}

	// Token: 0x06002FC0 RID: 12224 RVA: 0x00024263 File Offset: 0x00022463
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		if (this.list_6 == null)
		{
			this.list_6 = new List<double>();
		}
		base.method_14(new GClass881.GDelegate82(this.method_15));
		return true;
	}

	// Token: 0x06002FC1 RID: 12225 RVA: 0x0002429E File Offset: 0x0002249E
	internal override void Release()
	{
		this.list_5.Add(this.list_6);
		base.Release();
	}

	// Token: 0x06002FC2 RID: 12226 RVA: 0x00128438 File Offset: 0x00126638
	internal override bool HasChanged()
	{
		int num = 0;
		using (List<object>.Enumerator enumerator = this.list_2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (((GClass1539)enumerator.Current).double_1 != this.list_6[num])
				{
					return true;
				}
				num++;
			}
		}
		return false;
	}

	// Token: 0x06002FC3 RID: 12227 RVA: 0x001284AC File Offset: 0x001266AC
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		foreach (object obj in this.list_2)
		{
			GClass1539 gclass = (GClass1539)obj;
			GClass15.Method12592<double>(this.list_6, num, ref gclass.double_1);
			num++;
		}
		GClass1519.smethod_68();
		GClass1519.smethod_69(true);
	}

	// Token: 0x06002FC4 RID: 12228 RVA: 0x000242B7 File Offset: 0x000224B7
	private void method_15(GClass1539 gclass1539_0)
	{
		this.list_6.Add(gclass1539_0.double_1);
	}

	// Token: 0x04002263 RID: 8803
	private List<double> list_6;
}
