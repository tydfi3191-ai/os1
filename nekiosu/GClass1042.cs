using System;

// Token: 0x0200070A RID: 1802
[Attribute2]
public sealed class GClass1042 : GClass1040
{
	// Token: 0x0600351A RID: 13594 RVA: 0x00026C06 File Offset: 0x00024E06
	public GClass1042(GClass934 gclass934_1) : base(gclass934_1)
	{
	}

	// Token: 0x0600351B RID: 13595 RVA: 0x0015EEA0 File Offset: 0x0015D0A0
	internal override int GetScore()
	{
		if (this.BaselineJudgementCount == 0)
		{
			return 0;
		}
		return (int)Math.Round((700000.0 * this.double_0 / this.BaselineComboScore + 300000.0 * Math.Pow((double)this.gclass934_0.CalculateAccuracy(), 10.0) * ((double)this.gclass934_0.GetJudgementCount() / (double)this.BaselineJudgementCount) + this.double_1) * GClass942.smethod_8(this.gclass934_0, true));
	}
}
