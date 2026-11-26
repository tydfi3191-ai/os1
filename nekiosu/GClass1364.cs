using System;

// Token: 0x02000A83 RID: 2691
public sealed class GClass1364 : GClass1360
{
	// Token: 0x06004A79 RID: 19065 RVA: 0x001E2B24 File Offset: 0x001E0D24
	public GClass1364(GClass1380 gclass1380_1, GStruct84 gstruct84_9, float float_9, bool bool_17, GStruct88 gstruct88_2, int int_9) : base(gclass1380_1, (GEnum196)6, GEnum275.Centre, (GEnum263)0, gstruct84_9, float_9, bool_17, gstruct88_2, null)
	{
		this.int_8 = int_9;
	}

	// Token: 0x06004A7A RID: 19066 RVA: 0x001E2B4C File Offset: 0x001E0D4C
	internal override bool ContainsPoint(GStruct84 gstruct84_9, int int_9 = 0)
	{
		float num = this.float_2 * (float)this.int_8 * GClass1187.gclass1433_0.method_2() / 2f;
		return GStruct84.DistanceSquared(gstruct84_9, this.gstruct84_3) < num * num;
	}

	// Token: 0x0400377D RID: 14205
	internal int int_8;
}
