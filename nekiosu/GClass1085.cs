using System;
using System.Collections.Generic;

// Token: 0x02000713 RID: 1811
[Attribute2]
public sealed class GClass1085 : GClass1083
{
	// Token: 0x06003561 RID: 13665 RVA: 0x00026E8B File Offset: 0x0002508B
	public GClass1085(GClass1095 gclass1095_1) : base(gclass1095_1)
	{
	}

	// Token: 0x06003562 RID: 13666 RVA: 0x00027747 File Offset: 0x00025947
	internal override GClass1067 CreateCircle(GStruct84 gstruct84_0, int int_0, bool bool_0, GEnum223 genum223_0, int int_1, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_2, string string_0)
	{
		GClass1076 gclass = new GClass1076(this.gclass1095_0, gstruct84_0, int_0, bool_0, genum223_0, int_1);
		gclass.genum225_0 = genum225_0;
		gclass.genum225_1 = genum225_1;
		gclass.genum224_0 = genum224_0;
		gclass.int_12 = int_2;
		gclass.method_5(string_0);
		return gclass;
	}

	// Token: 0x06003563 RID: 13667 RVA: 0x0016164C File Offset: 0x0015F84C
	internal override GClass1057 CreateSlider(GStruct84 gstruct84_0, int int_0, bool bool_0, GEnum223 genum223_0, GEnum167 genum167_0, int int_1, double double_0, List<GStruct84> list_0, List<GEnum223> list_1, int int_2, GEnum225 genum225_0, GEnum225 genum225_1, List<GEnum225> list_2, List<GEnum225> list_3, GEnum224 genum224_0, int int_3, string string_0)
	{
		GClass1058 gclass = new GClass1058(this.gclass1095_0, gstruct84_0, int_0, bool_0, genum223_0, genum167_0, int_1, double_0, list_0, list_1, int_2)
		{
			genum225_0 = genum225_0,
			genum225_1 = genum225_1,
			list_11 = list_2,
			list_12 = list_3,
			genum224_0 = genum224_0,
			int_12 = int_3
		};
		gclass.method_5(string_0);
		if (gclass.gclass1076_0 != null)
		{
			GStruct146 gstruct = gclass.method_38(0);
			gclass.gclass1076_0.genum225_0 = gstruct.genum225_0;
			gclass.gclass1076_0.genum225_1 = gstruct.genum225_1;
		}
		return gclass;
	}

	// Token: 0x06003564 RID: 13668 RVA: 0x00027783 File Offset: 0x00025983
	internal override GClass1062 CreateSpinner(int int_0, int int_1, GEnum223 genum223_0, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_2, string string_0)
	{
		GClass1063 gclass = new GClass1063(this.gclass1095_0, int_0, int_1, genum223_0);
		gclass.genum225_0 = genum225_0;
		gclass.genum225_1 = genum225_1;
		gclass.genum224_0 = genum224_0;
		gclass.int_12 = int_2;
		gclass.method_5(string_0);
		return gclass;
	}

	// Token: 0x06003565 RID: 13669 RVA: 0x001616E4 File Offset: 0x0015F8E4
	internal override GClass1067 CreateHold(GStruct84 gstruct84_0, int int_0, int int_1, bool bool_0, GEnum223 genum223_0, int int_2, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_3, string string_0)
	{
		GClass1079 gclass = new GClass1079(this.gclass1095_0, gstruct84_0, int_0, bool_0, genum223_0, 0);
		gclass.genum225_0 = genum225_0;
		gclass.genum225_1 = genum225_1;
		gclass.genum224_0 = genum224_0;
		gclass.int_1 = int_1;
		gclass.int_12 = int_3;
		gclass.method_5(string_0);
		return gclass;
	}
}
