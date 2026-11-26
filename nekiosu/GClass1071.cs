using System;

// Token: 0x02000793 RID: 1939
public sealed class GClass1071 : GClass1070
{
	// Token: 0x060038EF RID: 14575 RVA: 0x00029746 File Offset: 0x00027946
	public GClass1071(GClass1095 gclass1095_1, int int_23, int int_24, int int_25, GEnum223 genum223_3) : base(gclass1095_1, int_23, int_24, int_25, genum223_3)
	{
	}

	// Token: 0x060038F0 RID: 14576 RVA: 0x00029755 File Offset: 0x00027955
	internal override void OnHoldStarted()
	{
		base.method_10(true);
		this.bool_13 = false;
	}

	// Token: 0x060038F1 RID: 14577 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void StopHitSounds()
	{
	}
}
