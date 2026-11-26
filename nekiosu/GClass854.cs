using System;
using System.Collections.Generic;

// Token: 0x02000603 RID: 1539
public sealed class GClass854 : GClass838
{
	// Token: 0x06002F26 RID: 12070 RVA: 0x00023BE0 File Offset: 0x00021DE0
	internal GClass854(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)11);
	}

	// Token: 0x06002F27 RID: 12071 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool UsesObjectLists()
	{
		return false;
	}

	// Token: 0x06002F28 RID: 12072 RVA: 0x001260EC File Offset: 0x001242EC
	protected override void ReplaceTargetObjects(object object_0)
	{
		GClass896.GClass829 gclass = object_0 as GClass896.GClass829;
		if (gclass != null)
		{
			this.sliderControlPointRef2 = gclass;
			this.nullable_0 = new GEnum167?(gclass.method_0().genum167_0);
		}
	}

	// Token: 0x06002F29 RID: 12073 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CaptureBackup()
	{
		return true;
	}

	// Token: 0x06002F2A RID: 12074 RVA: 0x00023BF2 File Offset: 0x00021DF2
	internal override void Release()
	{
		this.sliderControlPointRef2 = null;
		this.nullable_0 = null;
		base.Release();
	}

	// Token: 0x06002F2B RID: 12075 RVA: 0x00023C0D File Offset: 0x00021E0D
	internal override bool HasChanged()
	{
		return this.sliderControlPointRef2 != null && this.sliderControlPointRef2.method_6(true);
	}

	// Token: 0x06002F2C RID: 12076 RVA: 0x00126120 File Offset: 0x00124320
	internal override void Apply(GEnum143 genum143_0)
	{
		GClass1058 gclass = this.sliderControlPointRef2.method_0();
		List<GStruct84> list_ = gclass.list_5;
		int num = this.sliderControlPointRef2.method_2();
		if (genum143_0 != (GEnum143)1)
		{
			if (genum143_0 == (GEnum143)2)
			{
				list_.RemoveAt(num);
			}
		}
		else if (list_.Count > num)
		{
			list_.Insert(num, this.sliderControlPointRef2.gstruct84_0);
		}
		else
		{
			int count;
			this.sliderControlPointRef2.method_3(count = list_.Count);
			num = count;
			list_.Add(this.sliderControlPointRef2.gstruct84_0);
		}
		if (num == 0)
		{
			GStruct84 gstruct84_ = gclass.gstruct84_0;
			gclass.gstruct84_0 = (gclass.gstruct84_1 = this.sliderControlPointRef2.gstruct84_0);
			gclass.gclass1076_0.SetPosition(gclass.gstruct84_0, false);
			this.sliderControlPointRef2.gstruct84_0 = gstruct84_;
		}
		if (this.nullable_0 != null)
		{
			GEnum167 genum167_ = gclass.genum167_0;
			gclass.genum167_0 = (gclass.genum167_1 = this.nullable_0.Value);
			this.nullable_0 = new GEnum167?(genum167_);
		}
		gclass.double_0 = 0.0;
		gclass.RebuildPathAndTiming(true);
	}

	// Token: 0x0400222E RID: 8750
	private GClass896.GClass829 sliderControlPointRef2;

	// Token: 0x0400222F RID: 8751
	private GEnum167? nullable_0;
}
