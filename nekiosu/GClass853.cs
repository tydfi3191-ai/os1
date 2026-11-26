using System;
using System.Collections.Generic;

// Token: 0x02000602 RID: 1538
public sealed class GClass853 : GClass838
{
	// Token: 0x06002F1E RID: 12062 RVA: 0x00023B87 File Offset: 0x00021D87
	internal GClass853(GClass896 gclass896_0, GEnum140 genum140_1 = (GEnum140)0) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)12);
	}

	// Token: 0x06002F1F RID: 12063 RVA: 0x000090C4 File Offset: 0x000072C4
	protected override bool UsesObjectLists()
	{
		return false;
	}

	// Token: 0x06002F20 RID: 12064 RVA: 0x00125DF4 File Offset: 0x00123FF4
	protected override void AddObject(object object_0)
	{
		GClass896.GClass829 gclass = object_0 as GClass896.GClass829;
		if (gclass != null && gclass.method_6(false) && !this.list_7.Contains(gclass))
		{
			this.list_7.Add(gclass);
			this.list_8.Add(gclass.method_0().genum167_1);
		}
	}

	// Token: 0x06002F21 RID: 12065 RVA: 0x00125E44 File Offset: 0x00124044
	protected override void ReplaceTargetObjects(object object_0)
	{
		GClass896.GClass829 gclass = object_0 as GClass896.GClass829;
		if (gclass != null && gclass.method_6(false))
		{
			this.list_7.Clear();
			this.list_7.Add(gclass);
			if (this.bool_1)
			{
				this.list_8.Clear();
				this.list_8.Add(gclass.method_0().genum167_1);
				this.bool_1 = false;
			}
		}
	}

	// Token: 0x06002F22 RID: 12066 RVA: 0x00009E06 File Offset: 0x00008006
	internal override bool CaptureBackup()
	{
		return true;
	}

	// Token: 0x06002F23 RID: 12067 RVA: 0x00023BB6 File Offset: 0x00021DB6
	internal override void Release()
	{
		this.list_5.Add(this.list_7);
		this.list_5.Add(this.list_8);
		base.Release();
	}

	// Token: 0x06002F24 RID: 12068 RVA: 0x00125EAC File Offset: 0x001240AC
	internal override bool HasChanged()
	{
		int num = 0;
		foreach (GClass896.GClass829 gclass in this.list_7)
		{
			if (gclass.method_6(false))
			{
				if (!(gclass.gstruct84_0 != gclass.method_0().list_5[gclass.method_2()]))
				{
					if (gclass.method_0().genum167_0 == this.list_8[num])
					{
						goto IL_60;
					}
				}
				return true;
			}
			IL_60:
			num++;
		}
		return false;
	}

	// Token: 0x06002F25 RID: 12069 RVA: 0x00125F50 File Offset: 0x00124150
	internal override void Apply(GEnum143 genum143_0)
	{
		int num = 0;
		foreach (GClass896.GClass829 gclass in this.list_7)
		{
			GClass1058 gclass2 = gclass.method_0();
			List<GStruct84> list_ = gclass2.list_5;
			int num2 = gclass.method_2();
			GStruct84 gstruct = list_[num2];
			float float_ = gstruct.X - gclass.gstruct84_0.X;
			float float_2 = gstruct.Y - gclass.gstruct84_0.Y;
			GStruct84 gstruct84_ = new GStruct84(float_, float_2);
			GStruct84 value = list_[num2] = gstruct - gstruct84_;
			if (gclass.method_4())
			{
				if (num2 >= 1 && list_[num2 - 1] == gclass.gstruct84_0)
				{
					list_[num2 - 1] = value;
				}
				else
				{
					list_[num2 + 1] = value;
				}
			}
			gclass.gstruct84_0 = gstruct;
			if (num2 == 0)
			{
				gclass2.gstruct84_0 = (gclass2.gstruct84_1 -= gstruct84_);
				gclass2.gclass1076_0.SetPosition(gclass2.gstruct84_0, false);
			}
			GEnum167 genum167_ = gclass2.genum167_0;
			gclass2.genum167_0 = (gclass2.genum167_1 = this.list_8[num]);
			this.list_8[num] = genum167_;
			gclass2.double_0 = 0.0;
			gclass2.RebuildPathAndTiming(true);
			num++;
		}
	}

	// Token: 0x0400222B RID: 8747
	private bool bool_1 = true;

	// Token: 0x0400222C RID: 8748
	private List<GClass896.GClass829> list_7 = new List<GClass896.GClass829>();

	// Token: 0x0400222D RID: 8749
	private List<GEnum167> list_8 = new List<GEnum167>();
}
