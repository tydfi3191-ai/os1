using System;

// Token: 0x0200077B RID: 1915
public sealed class GClass1043 : GClass1040
{
	// Token: 0x0600383F RID: 14399 RVA: 0x00026C06 File Offset: 0x00024E06
	public GClass1043(GClass934 gclass934_1) : base(gclass934_1)
	{
	}

	// Token: 0x06003840 RID: 14400 RVA: 0x000293D3 File Offset: 0x000275D3
	internal double method_2()
	{
		return 200000.0 * this.double_0 / this.BaselineComboScore;
	}

	// Token: 0x06003841 RID: 14401 RVA: 0x001758BC File Offset: 0x00173ABC
	internal double method_3()
	{
		return 800000.0 * Math.Pow((double)this.gclass934_0.CalculateAccuracy(), (double)(2f + 2f * this.gclass934_0.CalculateAccuracy())) * ((double)this.gclass934_0.GetJudgementCount() / (double)this.BaselineJudgementCount);
	}

	// Token: 0x06003842 RID: 14402 RVA: 0x000293EC File Offset: 0x000275EC
	internal override int GetScore()
	{
		if (this.BaselineJudgementCount == 0)
		{
			return 0;
		}
		return (int)Math.Round((this.method_2() + this.method_3()) * GClass942.smethod_8(this.gclass934_0, true));
	}

	// Token: 0x06003843 RID: 14403 RVA: 0x00175914 File Offset: 0x00173B14
	protected override void AccumulateEvent(GClass1046 gclass1046_0)
	{
		if (gclass1046_0.int_0 > 0)
		{
			this.double_0 += (double)gclass1046_0.GetBaseScore() * Math.Min(Math.Max(0.5, Math.Log((double)gclass1046_0.int_0, 4.0)), Math.Log(400.0, 4.0));
		}
	}
}
