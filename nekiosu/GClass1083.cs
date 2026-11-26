using System;
using System.Collections.Generic;

// Token: 0x02000802 RID: 2050
[Attribute2]
public abstract class GClass1083
{
	// Token: 0x06003B72 RID: 15218 RVA: 0x0002AE62 File Offset: 0x00029062
	internal GClass1083(GClass1095 gclass1095_1)
	{
		this.gclass1095_0 = gclass1095_1;
	}

	// Token: 0x06003B73 RID: 15219 RVA: 0x00006E54 File Offset: 0x00005054
	internal virtual void ResetState()
	{
	}

	// Token: 0x06003B74 RID: 15220
	internal abstract GClass1067 CreateCircle(GStruct84 gstruct84_0, int int_0, bool bool_0, GEnum223 genum223_0, int int_1, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_2, string string_0);

	// Token: 0x06003B75 RID: 15221
	internal abstract GClass1057 CreateSlider(GStruct84 gstruct84_0, int int_0, bool bool_0, GEnum223 genum223_0, GEnum167 genum167_0, int int_1, double double_0, List<GStruct84> list_0, List<GEnum223> list_1, int int_2, GEnum225 genum225_0, GEnum225 genum225_1, List<GEnum225> list_2, List<GEnum225> list_3, GEnum224 genum224_0, int int_3, string string_0);

	// Token: 0x06003B76 RID: 15222
	internal abstract GClass1062 CreateSpinner(int int_0, int int_1, GEnum223 genum223_0, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_2, string string_0);

	// Token: 0x06003B77 RID: 15223
	internal abstract GClass1067 CreateHold(GStruct84 gstruct84_0, int int_0, int int_1, bool bool_0, GEnum223 genum223_0, int int_2, GEnum225 genum225_0, GEnum225 genum225_1, GEnum224 genum224_0, int int_3, string string_0);

	// Token: 0x04002BF9 RID: 11257
	protected readonly GClass1095 gclass1095_0;
}
