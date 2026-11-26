using System;
using System.Collections.Generic;

// Token: 0x020005F9 RID: 1529
public class GClass846 : GClass838
{
	// Token: 0x06002EF5 RID: 12021 RVA: 0x00023A05 File Offset: 0x00021C05
	internal GClass846(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
	}

	// Token: 0x06002EF6 RID: 12022 RVA: 0x0001502D File Offset: 0x0001322D
	internal override bool CaptureBackup()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06002EF7 RID: 12023 RVA: 0x0001502D File Offset: 0x0001322D
	internal override bool HasChanged()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06002EF8 RID: 12024 RVA: 0x0001502D File Offset: 0x0001322D
	internal override void Apply(GEnum143 genum143_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06002EF9 RID: 12025 RVA: 0x00125628 File Offset: 0x00123828
	protected void method_18<T>(GClass1058 gclass1058_0, List<T> list_13)
	{
		if (list_13.Count == 0)
		{
			gclass1058_0.list_11.Clear();
			gclass1058_0.list_10.Clear();
			gclass1058_0.list_12.Clear();
			gclass1058_0.bool_14 = true;
			return;
		}
		if (list_13.Equals(gclass1058_0.list_10))
		{
			if (gclass1058_0.list_11.Count == 0)
			{
				for (int i = 0; i < gclass1058_0.list_11.Count; i++)
				{
					gclass1058_0.list_11.Add(gclass1058_0.genum225_0);
					gclass1058_0.list_12.Add(gclass1058_0.genum225_0);
				}
			}
			gclass1058_0.bool_14 = false;
			return;
		}
		List<GEnum225> list = (!list_13.Equals(gclass1058_0.list_11)) ? gclass1058_0.list_11 : gclass1058_0.list_12;
		if (list.Count == 0)
		{
			for (int j = 0; j < gclass1058_0.list_11.Count; j++)
			{
				list.Add(gclass1058_0.genum225_0);
				gclass1058_0.list_10.Add(gclass1058_0.genum223_0);
			}
			gclass1058_0.bool_14 = false;
		}
	}

	// Token: 0x0400221F RID: 8735
	protected List<GClass896.GClass830> list_7;

	// Token: 0x04002220 RID: 8736
	protected List<GClass896.GClass830> list_8;

	// Token: 0x04002221 RID: 8737
	protected List<GClass896.GClass830> list_9;

	// Token: 0x04002222 RID: 8738
	protected List<GClass896.GClass830> list_10;

	// Token: 0x04002223 RID: 8739
	protected List<GClass896.GClass831> list_11;

	// Token: 0x04002224 RID: 8740
	protected List<GClass896.GClass831> list_12;
}
