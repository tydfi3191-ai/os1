using System;

// Token: 0x02000B15 RID: 2837
public class GClass1462 : GClass1461
{
	// Token: 0x06004ECA RID: 20170 RVA: 0x001F98D4 File Offset: 0x001F7AD4
	internal GClass1462(GClass1405 gclass1405_1, int int_5, GStruct84 gstruct84_1, float float_3, bool bool_3, GStruct88 gstruct88_2) : base(gclass1405_1, int_5, gstruct84_1, float_3, bool_3, gstruct88_2, 0, false)
	{
		GClass1328.smethod_39((GEnum249)3, new GDelegate134(this.method_9), GEnum192.Default, (GEnum193)1);
		GClass1328.smethod_39((GEnum249)6, delegate(object object_0, EventArgs eventArgs_0)
		{
			this.gclass1457_2 = null;
			this.gclass1457_3 = null;
			this.float_2 = 0f;
			return false;
		}, GEnum192.Default, (GEnum193)1);
	}

	// Token: 0x06004ECB RID: 20171 RVA: 0x00036E8B File Offset: 0x0003508B
	protected override GClass1457 CreateTab(string string_0, object object_0, GStruct84 gstruct84_1, float float_3)
	{
		return base.CreateTab(string_0, object_0, gstruct84_1, float_3);
	}

	// Token: 0x06004ECC RID: 20172 RVA: 0x00036E98 File Offset: 0x00035098
	protected override void OnTabClicked(object sender, EventArgs e)
	{
		base.OnTabClicked(sender, e);
		this.gclass1457_2 = (sender as GClass1457);
		this.float_2 = GClass1340.smethod_20().X;
	}

	// Token: 0x06004ECD RID: 20173 RVA: 0x001F991C File Offset: 0x001F7B1C
	private bool method_9(object object_0, EventArgs eventArgs_0)
	{
		GClass1457 gclass = null;
		foreach (GClass1457 gclass2 in this.list_1)
		{
			if (gclass2 != this.gclass1457_2 && gclass2.gclass1360_0.IsHovered())
			{
				gclass = gclass2;
				break;
			}
		}
		if (gclass == null || (this.float_2 != 0f && Math.Abs(GClass1340.smethod_20().X - this.float_2) <= 20f && GClass1187.int_2 - this.int_3 <= 500) || GClass1187.int_2 - this.int_3 <= 100)
		{
			return this.gclass1457_2 != null;
		}
		if (this.gclass1457_3 == gclass && this.int_4 == ((GClass1340.smethod_20().X > this.float_2) ? 1 : -1) && GClass1187.int_2 - this.int_3 < 500)
		{
			return true;
		}
		this.gclass1457_3 = gclass;
		this.int_3 = GClass1187.int_2;
		this.list_1.IndexOf(this.gclass1457_2);
		int index = this.list_1.IndexOf(gclass);
		if (this.gclass1457_2 != null)
		{
			this.list_1.Remove(this.gclass1457_2);
			this.int_4 = ((GClass1340.smethod_20().X > this.float_2) ? 1 : -1);
			this.float_2 = GClass1340.smethod_20().X;
			this.list_1.Insert(index, this.gclass1457_2);
		}
		this.Layout();
		return true;
	}

	// Token: 0x06004ECE RID: 20174 RVA: 0x00036EBE File Offset: 0x000350BE
	public override void RemoveTab(GClass1457 gclass1457_4)
	{
		base.RemoveTab(gclass1457_4);
		this.method_10(this, null);
	}

	// Token: 0x06004ECF RID: 20175 RVA: 0x00036ED0 File Offset: 0x000350D0
	private bool method_10(object object_0, EventArgs eventArgs_0)
	{
		this.gclass1457_2 = null;
		this.gclass1457_3 = null;
		this.float_2 = 0f;
		return false;
	}

	// Token: 0x04003ABF RID: 15039
	protected GClass1457 gclass1457_2;

	// Token: 0x04003AC0 RID: 15040
	private GClass1457 gclass1457_3;

	// Token: 0x04003AC1 RID: 15041
	private float float_2;

	// Token: 0x04003AC2 RID: 15042
	private int int_3;

	// Token: 0x04003AC3 RID: 15043
	private int int_4;
}
