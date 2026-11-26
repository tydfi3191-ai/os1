using System;

// Token: 0x020006D8 RID: 1752
public sealed class GClass935 : GClass934
{
	// Token: 0x0600340A RID: 13322 RVA: 0x00026B8B File Offset: 0x00024D8B
	internal GClass935()
	{
		this.genum149_0 = GEnum149.Taiko;
	}

	// Token: 0x0600340B RID: 13323 RVA: 0x00026B9A File Offset: 0x00024D9A
	internal GClass935(GStruct116 gstruct116_0, string string_4) : base(gstruct116_0, string_4)
	{
		this.genum149_0 = GEnum149.Taiko;
	}

	// Token: 0x0600340C RID: 13324 RVA: 0x00026BAB File Offset: 0x00024DAB
	internal GClass935(GClass1051 gclass1051_1, string string_4) : base(gclass1051_1, string_4)
	{
		this.genum149_0 = GEnum149.Taiko;
	}

	// Token: 0x0600340D RID: 13325 RVA: 0x00026BBC File Offset: 0x00024DBC
	internal GClass935(string string_4, GClass1051 gclass1051_1) : base(string_4, gclass1051_1)
	{
		this.genum149_0 = GEnum149.Taiko;
	}

	// Token: 0x0600340E RID: 13326 RVA: 0x00026BCD File Offset: 0x00024DCD
	internal override float CalculateAccuracy()
	{
		if (this.GetJudgementCount() <= 0)
		{
			return 0f;
		}
		return (float)(this.ushort_0 * 150 + this.ushort_1 * 300) / (float)(this.GetJudgementCount() * 300);
	}
}
