using System;
using System.Collections.Generic;

// Token: 0x020006E1 RID: 1761
public sealed class GClass1084 : GClass1083
{
	// Token: 0x0600344F RID: 13391 RVA: 0x00026E8B File Offset: 0x0002508B
	public GClass1084(GClass1095 gclass1095_1) : base(gclass1095_1)
	{
	}

	// Token: 0x06003450 RID: 13392 RVA: 0x00158D4C File Offset: 0x00156F4C
	internal override GClass1067 CreateCircle(GStruct84 gstruct84_0, int int_0, bool bool_0, GEnum223 genum223_0, int int_1, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_2, string string_0)
	{
		GClass1539 gclass = this.gclass1095_0.gclass1051_0.method_89((double)(int_0 + 5));
		bool bool_ = gclass != null && gclass.method_2();
		return new GClass1077(this.gclass1095_0, gstruct84_0, int_0, bool_0, this.gclass1095_0.method_7(genum223_0), bool_);
	}

	// Token: 0x06003451 RID: 13393 RVA: 0x00158D98 File Offset: 0x00156F98
	internal override GClass1057 CreateSlider(GStruct84 gstruct84_0, int int_0, bool bool_0, GEnum223 genum223_0, GEnum167 genum167_0, int int_1, double double_0, List<GStruct84> list_0, List<GEnum223> list_1, int int_2, GEnum225 genum225_0, GEnum225 genum225_1, List<GEnum225> list_2, List<GEnum225> list_3, GEnum224 genum224_0, int int_3, string string_0)
	{
		GClass1539 gclass = this.gclass1095_0.gclass1051_0.method_89((double)(int_0 + 5));
		bool bool_ = gclass != null && gclass.method_2();
		return new GClass1059(this.gclass1095_0, gstruct84_0, int_0, bool_0, genum223_0, genum167_0, int_1, double_0, list_0, list_1, bool_);
	}

	// Token: 0x06003452 RID: 13394 RVA: 0x00026E94 File Offset: 0x00025094
	internal override GClass1062 CreateSpinner(int int_0, int int_1, GEnum223 genum223_0, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_2, string string_0)
	{
		return new GClass1064(this.gclass1095_0, int_0, int_1, genum223_0);
	}

	// Token: 0x06003453 RID: 13395 RVA: 0x0000798A File Offset: 0x00005B8A
	internal override GClass1067 CreateHold(GStruct84 gstruct84_0, int int_0, int int_1, bool bool_0, GEnum223 genum223_0, int int_2, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_3, string string_0)
	{
		return null;
	}
}
