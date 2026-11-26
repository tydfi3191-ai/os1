using System;
using System.Collections.Generic;

// Token: 0x020005F3 RID: 1523
public sealed class GClass848 : GClass846
{
	// Token: 0x06002ED2 RID: 11986 RVA: 0x000238B8 File Offset: 0x00021AB8
	internal GClass848(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)2);
	}

	// Token: 0x06002ED3 RID: 11987 RVA: 0x0012446C File Offset: 0x0012266C
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		if (base.method_6())
		{
			this.list_11 = new List<GClass896.GClass831>();
			this.list_12 = new List<GClass896.GClass831>();
		}
		base.method_15(false);
		base.method_14(new GClass838.GDelegate81(this.method_20));
		return true;
	}

	// Token: 0x06002ED4 RID: 11988 RVA: 0x000238C9 File Offset: 0x00021AC9
	internal override void Release()
	{
		this.list_6 = null;
		this.list_5.Add(this.list_11);
		this.list_5.Add(this.list_12);
		base.Release();
	}

	// Token: 0x06002ED5 RID: 11989 RVA: 0x001244C4 File Offset: 0x001226C4
	internal override bool HasChanged()
	{
		int num = 0;
		int num2 = 0;
		foreach (object obj in this.list_2)
		{
			GClass1056 gclass = (GClass1056)obj;
			GClass896.GClass831 gclass2 = this.list_11[num];
			if (gclass.genum223_0 != gclass2.Get(0))
			{
				return true;
			}
			GClass1058 gclass3 = gclass as GClass1058;
			if (gclass3 != null)
			{
				gclass2 = this.list_12[num2];
				if (gclass3.list_11.Count != gclass2.list_0.Count)
				{
					return true;
				}
				if (this.method_19(gclass3.list_10, gclass2))
				{
					return true;
				}
				num2++;
			}
			num++;
		}
		return false;
	}

	// Token: 0x06002ED6 RID: 11990 RVA: 0x001245A0 File Offset: 0x001227A0
	private bool method_19(List<GEnum223> list_13, GClass896.GClass831 gclass831_0)
	{
		if (this.list_6 != null && this.list_6.Count > 0)
		{
			foreach (int num in this.list_6)
			{
				if (list_13[num] != gclass831_0.Get(num))
				{
					return true;
				}
			}
			return false;
		}
		for (int i = 0; i < gclass831_0.list_0.Count; i++)
		{
			if (list_13[i] != gclass831_0.Get(i))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002ED7 RID: 11991 RVA: 0x00124648 File Offset: 0x00122848
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		int num2 = 0;
		foreach (object obj in this.list_2)
		{
			GClass1056 gclass = (GClass1056)obj;
			GClass15.Method12592<GEnum223>(this.list_11[num].list_0, 0, ref gclass.genum223_0);
			GClass1058 gclass2 = gclass as GClass1058;
			if (gclass2 != null)
			{
				GClass15.Method12592<GEnum223>(this.list_12[num2].list_0, gclass2.list_10);
				base.method_18<GEnum223>(gclass2, gclass2.list_10);
				num2++;
			}
			num++;
		}
		this.gclass902_0.gclass572_0.gclass808_0.method_14(this.list_2);
		if (this.list_6 != null)
		{
			this.gclass902_0.gclass572_0.gclass808_0.method_16((GClass1058)this.list_2[0], this.list_6, 0);
		}
	}

	// Token: 0x06002ED8 RID: 11992 RVA: 0x0012474C File Offset: 0x0012294C
	private void method_20(GClass1056 gclass1056_0)
	{
		this.list_11.Add(new GClass896.GClass831(gclass1056_0.genum223_0));
		GClass1058 gclass = gclass1056_0 as GClass1058;
		if (gclass != null)
		{
			this.list_12.Add(new GClass896.GClass831(gclass.list_10));
		}
	}
}
