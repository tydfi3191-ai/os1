using System;

// Token: 0x02000820 RID: 2080
[Attribute2]
public sealed class GClass1080 : GClass1076
{
	// Token: 0x06003C8E RID: 15502 RVA: 0x0002B6C3 File Offset: 0x000298C3
	internal GClass1080(GClass1095 gclass1095_1, GStruct84 gstruct84_2, int int_16, bool bool_9, GEnum223 genum223_1, int int_17) : base(gclass1095_1, gstruct84_2, int_16, bool_9, genum223_1, int_17)
	{
	}

	// Token: 0x06003C8F RID: 15503 RVA: 0x001936AC File Offset: 0x001918AC
	internal GClass1080(GClass1095 gclass1095_1, GStruct84 gstruct84_2, int int_16, bool bool_9, bool bool_10 = false, bool bool_11 = false, bool bool_12 = false, int int_17 = 0) : base(gclass1095_1, gstruct84_2, int_16, bool_9, bool_10, bool_11, bool_12, int_17)
	{
	}

	// Token: 0x06003C90 RID: 15504 RVA: 0x0002B6D4 File Offset: 0x000298D4
	internal override string GetCircleTextureName()
	{
		return "sliderstartcircle";
	}

	// Token: 0x06003C91 RID: 15505 RVA: 0x001936CC File Offset: 0x001918CC
	internal override GEnum162 GetOrCalculateJudgement()
	{
		GEnum162 orCalculateJudgement = base.GetOrCalculateJudgement();
		if (orCalculateJudgement > (GEnum162)0)
		{
			return orCalculateJudgement;
		}
		return (GEnum162)(-262144);
	}
}
