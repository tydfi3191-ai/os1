using System;

// Token: 0x02000714 RID: 1812
[Attribute2]
public class GClass1097 : GClass1095
{
	// Token: 0x06003566 RID: 13670 RVA: 0x000277BB File Offset: 0x000259BB
	internal GClass1097(bool bool_3 = true) : base(bool_3)
	{
	}

	// Token: 0x06003567 RID: 13671 RVA: 0x000277C4 File Offset: 0x000259C4
	internal override GClass1083 CreateHitObjectFactory()
	{
		return new GClass1085(this);
	}

	// Token: 0x06003568 RID: 13672 RVA: 0x000277CC File Offset: 0x000259CC
	internal override void UpdateTimeWindowObjects()
	{
		base.UpdateTimeWindowObjects();
		if (!GClass567.bool_2 && GClass1519.smethod_18())
		{
			GClass1519.smethod_33();
		}
	}

	// Token: 0x06003569 RID: 13673 RVA: 0x000277E7 File Offset: 0x000259E7
	protected override void ProcessOverdueJudgement(GClass1056 gclass1056_2)
	{
		base.ProcessOverdueJudgement(gclass1056_2);
	}
}
