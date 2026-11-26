using System;
using System.Collections.Generic;

// Token: 0x02000604 RID: 1540
public sealed class GClass855 : GClass838
{
	// Token: 0x06002F2D RID: 12077 RVA: 0x00023C25 File Offset: 0x00021E25
	internal GClass855(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)14);
	}

	// Token: 0x06002F2E RID: 12078 RVA: 0x0012623C File Offset: 0x0012443C
	internal override bool CaptureBackup()
	{
		GClass1058 gclass = this.list_2[0] as GClass1058;
		if (gclass != null)
		{
			this.int_1 = gclass.int_2;
			this.list_7.Add(new GClass896.GClass831(gclass.list_10));
			this.list_8.AddRange(gclass.list_11);
			this.list_9.AddRange(gclass.list_12);
			return true;
		}
		return false;
	}

	// Token: 0x06002F2F RID: 12079 RVA: 0x001262A8 File Offset: 0x001244A8
	internal override void Release()
	{
		this.int_1 = -1;
		this.list_5.Add(this.list_7);
		this.list_5.Add(this.list_8);
		this.list_5.Add(this.list_9);
		base.Release();
	}

	// Token: 0x06002F30 RID: 12080 RVA: 0x00023C58 File Offset: 0x00021E58
	internal override bool HasChanged()
	{
		return this.list_2.Count > 0 && ((GClass1058)this.list_2[0]).int_2 != this.int_1;
	}

	// Token: 0x06002F31 RID: 12081 RVA: 0x001262F8 File Offset: 0x001244F8
	internal override void Apply(GEnum143 genum143_0)
	{
		GClass1058 gclass = this.list_2[0] as GClass1058;
		if (gclass != null)
		{
			GClass15.Method12592<GEnum223>(this.list_7[0].list_0, gclass.list_10);
			GClass15.Method12592<GEnum225>(this.list_8, gclass.list_11);
			GClass15.Method12592<GEnum225>(this.list_9, gclass.list_12);
			int int_ = gclass.int_2;
			gclass.int_2 = this.int_1;
			this.int_1 = int_;
			gclass.RebuildPathAndTiming(true);
		}
	}

	// Token: 0x04002230 RID: 8752
	private int int_1;

	// Token: 0x04002231 RID: 8753
	private List<GClass896.GClass831> list_7 = new List<GClass896.GClass831>();

	// Token: 0x04002232 RID: 8754
	private List<GEnum225> list_8 = new List<GEnum225>();

	// Token: 0x04002233 RID: 8755
	private List<GEnum225> list_9 = new List<GEnum225>();
}
