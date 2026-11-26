using System;

// Token: 0x02000606 RID: 1542
public sealed class GClass856 : GClass838
{
	// Token: 0x06002F38 RID: 12088 RVA: 0x00023CDE File Offset: 0x00021EDE
	internal GClass856(GClass896 gclass896_0, GEnum140 genum140_1) : base(gclass896_0, genum140_1)
	{
		base.method_1((GEnum141)13);
	}

	// Token: 0x06002F39 RID: 12089 RVA: 0x00023CF0 File Offset: 0x00021EF0
	internal override bool CaptureBackup()
	{
		if (this.int_0 == 0)
		{
			return false;
		}
		GClass1056 gclass = this.list_2[0] as GClass1056;
		this.gclass1058_0 = (((gclass != null) ? gclass.Clone() : null) as GClass1058);
		return this.gclass1058_0 != null;
	}

	// Token: 0x06002F3A RID: 12090 RVA: 0x00023D2D File Offset: 0x00021F2D
	internal override void Release()
	{
		this.gclass1058_0 = null;
		base.Release();
	}

	// Token: 0x06002F3B RID: 12091 RVA: 0x001263C0 File Offset: 0x001245C0
	internal override bool HasChanged()
	{
		if (this.gclass1058_0 == null)
		{
			return false;
		}
		GClass1058 gclass = (GClass1058)this.list_2[0];
		if (!(gclass.gstruct84_1 != this.gclass1058_0.gstruct84_1) && !(gclass.method_1() != this.gclass1058_0.method_1()))
		{
			if (gclass.int_0 == this.gclass1058_0.int_0)
			{
				if (gclass.int_1 == this.gclass1058_0.int_1)
				{
					if (gclass.IsNewCombo() == this.gclass1058_0.IsNewCombo() && gclass.genum223_0 == this.gclass1058_0.genum223_0 && gclass.genum225_0 == this.gclass1058_0.genum225_0)
					{
						if (gclass.genum225_1 == this.gclass1058_0.genum225_1)
						{
							return !gclass.list_10.ElementsEqual(this.gclass1058_0.list_10) || !gclass.list_11.ElementsEqual(this.gclass1058_0.list_11) || !gclass.list_12.ElementsEqual(this.gclass1058_0.list_12) || !gclass.list_5.ElementsEqual(this.gclass1058_0.list_5) || gclass.method_8().Count != this.gclass1058_0.method_8().Count;
						}
					}
					return true;
				}
			}
			return true;
		}
		return true;
	}

	// Token: 0x06002F3C RID: 12092 RVA: 0x00126534 File Offset: 0x00124734
	internal override void Apply(GEnum143 genum143_0)
	{
		GClass1058 gclass = (GClass1058)this.list_2[0];
		GClass15.Method12592<GStruct84>(gclass.list_5, this.gclass1058_0.list_5);
		gclass.method_4();
		this.gclass1058_0.method_4();
		GStruct84 gstruct84_ = gclass.gstruct84_1;
		gclass.gclass1076_0.SetPosition(this.gclass1058_0.gstruct84_0, false);
		gclass.gstruct84_0 = (gclass.gstruct84_1 = this.gclass1058_0.gstruct84_0);
		this.gclass1058_0.gstruct84_0 = (this.gclass1058_0.gstruct84_1 = gstruct84_);
		double double_ = gclass.double_0;
		gclass.double_0 = this.gclass1058_0.double_0;
		this.gclass1058_0.double_0 = double_;
		int int_ = gclass.int_0;
		int int_2 = gclass.int_1;
		gclass.method_12(this.gclass1058_0.int_0, false);
		this.gclass1058_0.int_0 = int_;
		this.gclass1058_0.int_1 = int_2;
		bool newCombo = gclass.IsNewCombo();
		gclass.SetNewCombo(this.gclass1058_0.IsNewCombo());
		this.gclass1058_0.SetNewCombo(newCombo);
		GEnum223 genum223_ = gclass.genum223_0;
		gclass.genum223_0 = this.gclass1058_0.genum223_0;
		this.gclass1058_0.genum223_0 = genum223_;
		GEnum225 genum225_ = gclass.genum225_0;
		GEnum225 genum225_2 = gclass.genum225_1;
		gclass.genum225_0 = this.gclass1058_0.genum225_0;
		gclass.genum225_1 = this.gclass1058_0.genum225_1;
		this.gclass1058_0.genum225_0 = genum225_;
		this.gclass1058_0.genum225_1 = genum225_2;
		GClass15.Method12592<GEnum223>(gclass.list_10, this.gclass1058_0.list_10);
		GClass15.Method12592<GEnum225>(gclass.list_11, this.gclass1058_0.list_11);
		GClass15.Method12592<GEnum225>(gclass.list_12, this.gclass1058_0.list_12);
		gclass.RebuildPathAndTiming(true);
		this.gclass902_0.gclass572_0.gclass808_0.method_52();
		this.gclass902_0.gclass572_0.gclass808_0.method_53();
	}

	// Token: 0x04002235 RID: 8757
	private GClass1058 gclass1058_0;
}
