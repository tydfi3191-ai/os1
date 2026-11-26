using System;
using System.Collections.Generic;

// Token: 0x02000601 RID: 1537
public sealed class GClass852 : GClass838
{
	// Token: 0x06002F16 RID: 12054 RVA: 0x00023B42 File Offset: 0x00021D42
	internal GClass852(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)10);
	}

	// Token: 0x06002F17 RID: 12055 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool UsesObjectLists()
	{
		return false;
	}

	// Token: 0x06002F18 RID: 12056 RVA: 0x00125CA4 File Offset: 0x00123EA4
	protected override void AddObject(object object_0)
	{
		GEnum167? genum = object_0 as GEnum167?;
		if (genum != null)
		{
			this.nullable_0 = new GEnum167?(genum.Value);
		}
	}

	// Token: 0x06002F19 RID: 12057 RVA: 0x00125CD8 File Offset: 0x00123ED8
	protected override void ReplaceTargetObjects(object object_0)
	{
		GClass896.GClass829 gclass = object_0 as GClass896.GClass829;
		if (gclass != null)
		{
			this.sliderControlPointRef2 = gclass;
			this.nullable_0 = new GEnum167?(gclass.method_0().genum167_0);
		}
	}

	// Token: 0x06002F1A RID: 12058 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CaptureBackup()
	{
		return true;
	}

	// Token: 0x06002F1B RID: 12059 RVA: 0x00023B54 File Offset: 0x00021D54
	internal override void Release()
	{
		this.sliderControlPointRef2 = null;
		this.nullable_0 = null;
		base.Release();
	}

	// Token: 0x06002F1C RID: 12060 RVA: 0x00023B6F File Offset: 0x00021D6F
	internal override bool HasChanged()
	{
		return this.sliderControlPointRef2 != null && this.sliderControlPointRef2.method_6(false);
	}

	// Token: 0x06002F1D RID: 12061 RVA: 0x00125D0C File Offset: 0x00123F0C
	internal override void Apply(GEnum143 genum143_0)
	{
		GClass1058 gclass = this.sliderControlPointRef2.method_0();
		List<GStruct84> list_ = gclass.list_5;
		int num = this.sliderControlPointRef2.method_2();
		this.gclass902_0.gclass572_0.gclass808_0.method_15();
		if (genum143_0 != (GEnum143)1)
		{
			if (genum143_0 == (GEnum143)2)
			{
				if (list_.Count > num)
				{
					list_.Insert(num, this.sliderControlPointRef2.gstruct84_0);
				}
				else
				{
					this.sliderControlPointRef2.method_3(list_.Count);
					list_.Add(this.sliderControlPointRef2.gstruct84_0);
				}
			}
		}
		else
		{
			list_.RemoveAt(num);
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

	// Token: 0x04002229 RID: 8745
	private GClass896.GClass829 sliderControlPointRef2;

	// Token: 0x0400222A RID: 8746
	private GEnum167? nullable_0;
}
