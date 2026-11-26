using System;
using System.Collections.Generic;

// Token: 0x0200062E RID: 1582
public class GClass857 : GClass838
{
	// Token: 0x06002FE7 RID: 12263 RVA: 0x000244BF File Offset: 0x000226BF
	public GClass857(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)28);
	}

	// Token: 0x06002FE8 RID: 12264 RVA: 0x001289B4 File Offset: 0x00126BB4
	internal override bool CaptureBackup()
	{
		if (!base.method_8())
		{
			throw new GClass833.GException18("Not enough objects to initiate backup data");
		}
		if (base.method_6())
		{
			this.list_7 = new List<GStruct84>();
			this.list_8 = new List<GStruct84>();
			this.list_9 = new List<double>();
		}
		base.method_14(new GClass838.GDelegate81(this.method_18));
		return true;
	}

	// Token: 0x06002FE9 RID: 12265 RVA: 0x000244F2 File Offset: 0x000226F2
	internal override void Release()
	{
		this.list_5.Add(this.list_7);
		this.list_5.Add(this.list_8);
		this.list_5.Add(this.list_9);
		base.Release();
	}

	// Token: 0x06002FEA RID: 12266 RVA: 0x00128A10 File Offset: 0x00126C10
	internal override bool HasChanged()
	{
		int num = 0;
		int num2 = 0;
		foreach (object obj in this.list_2)
		{
			GClass1056 gclass = (GClass1056)obj;
			GClass1058 gclass2 = gclass as GClass1058;
			if (gclass2 != null)
			{
				if (!gclass2.list_5.ElementsEqual(this.list_8))
				{
					return true;
				}
				if (gclass2.double_0 != this.list_9[num2])
				{
					return true;
				}
				num2++;
			}
			else if (gclass.gstruct84_1 != this.list_7[num])
			{
				return true;
			}
			num++;
		}
		return false;
	}

	// Token: 0x06002FEB RID: 12267 RVA: 0x00128AD4 File Offset: 0x00126CD4
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		foreach (object obj in this.list_2)
		{
			GClass1056 gclass = (GClass1056)obj;
			GClass1058 gclass2 = gclass as GClass1058;
			GStruct84 value;
			if (gclass2 != null)
			{
				for (int i = 0; i < gclass2.list_5.Count; i++)
				{
					value = gclass2.list_5[i];
					gclass2.list_5[i] = this.list_8[num3];
					this.list_8[num3] = value;
					num3++;
				}
				value = gclass2.gstruct84_1;
				gclass2.gclass1076_0.SetPosition(this.list_7[num], false);
				gclass2.gstruct84_0 = (gclass2.gstruct84_1 = this.list_7[num]);
				GClass15.Method12592<double>(this.list_9, num2, ref gclass2.double_0);
				gclass2.RebuildPathAndTiming(true);
				num2++;
			}
			else
			{
				value = gclass.gstruct84_1;
				gclass.SetPosition(this.list_7[num], false);
			}
			this.list_7[num] = value;
			num++;
		}
		this.gclass902_0.gclass1095_0.method_57();
	}

	// Token: 0x06002FEC RID: 12268 RVA: 0x00128C48 File Offset: 0x00126E48
	private void method_18(GClass1056 gclass1056_0)
	{
		this.list_7.Add(gclass1056_0.gstruct84_1);
		GClass1058 gclass = gclass1056_0 as GClass1058;
		if (gclass != null)
		{
			this.list_9.Add(gclass.double_0);
			this.list_8.AddRange(gclass.list_5);
		}
	}

	// Token: 0x04002268 RID: 8808
	private List<GStruct84> list_7 = new List<GStruct84>();

	// Token: 0x04002269 RID: 8809
	private List<GStruct84> list_8 = new List<GStruct84>();

	// Token: 0x0400226A RID: 8810
	private List<double> list_9 = new List<double>();
}
