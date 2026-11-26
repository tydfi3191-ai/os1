using System;

// Token: 0x0200077A RID: 1914
public sealed class GClass937 : GClass934
{
	// Token: 0x06003836 RID: 14390 RVA: 0x00029342 File Offset: 0x00027542
	internal GClass937()
	{
		this.genum149_0 = GEnum149.OsuMania;
	}

	// Token: 0x06003837 RID: 14391 RVA: 0x00029351 File Offset: 0x00027551
	internal GClass937(GStruct116 gstruct116_0, string string_4) : base(gstruct116_0, string_4)
	{
		this.genum149_0 = GEnum149.OsuMania;
	}

	// Token: 0x06003838 RID: 14392 RVA: 0x00029362 File Offset: 0x00027562
	internal GClass937(GClass1051 gclass1051_1, string string_4) : base(gclass1051_1, string_4)
	{
		this.genum149_0 = GEnum149.OsuMania;
	}

	// Token: 0x06003839 RID: 14393 RVA: 0x00029373 File Offset: 0x00027573
	internal GClass937(string string_4, GClass1051 gclass1051_1) : base(string_4, gclass1051_1)
	{
		this.genum149_0 = GEnum149.OsuMania;
	}

	// Token: 0x0600383A RID: 14394 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool CanSkipUnchangedReplayFrames()
	{
		return false;
	}

	// Token: 0x0600383B RID: 14395 RVA: 0x00175764 File Offset: 0x00173964
	internal override float CalculateAccuracy()
	{
		if (this.GetJudgementCount() == 0)
		{
			return 1f;
		}
		if (this.gclass1040_0 == null && (this.gclass615_0 & GEnum148.ScoreV2) <= GEnum148.None)
		{
			return (float)(this.ushort_2 * 50 + this.ushort_0 * 100 + this.ushort_4 * 200 + (this.ushort_1 + this.ushort_3) * 300) / (float)(this.GetJudgementCount() * 300);
		}
		return (float)(this.ushort_2 * 50 + this.ushort_0 * 100 + this.ushort_4 * 200 + this.ushort_1 * 300 + this.ushort_3 * 305) / (float)(this.GetJudgementCount() * 305);
	}

	// Token: 0x0600383C RID: 14396 RVA: 0x00029384 File Offset: 0x00027584
	internal override int GetJudgementCount()
	{
		return (int)(this.ushort_2 + this.ushort_0 + this.ushort_1 + this.ushort_5 + this.ushort_3 + this.ushort_4);
	}

	// Token: 0x0600383D RID: 14397 RVA: 0x000293AF File Offset: 0x000275AF
	internal override int GetSuccessfulJudgementCount()
	{
		return (int)(this.ushort_2 + this.ushort_0 + this.ushort_1 + this.ushort_3 + this.ushort_4);
	}

	// Token: 0x0600383E RID: 14398 RVA: 0x00175828 File Offset: 0x00173A28
	internal override GEnum146 CalculateGrade()
	{
		float num = this.CalculateAccuracy();
		if (!this.bool_1)
		{
			return GEnum146.F;
		}
		if (num == 1f)
		{
			if ((this.gclass615_0 & (GEnum148.Hidden | GEnum148.Flashlight | GEnum148.FadeIn)) <= GEnum148.None)
			{
				return GEnum146.X;
			}
			return GEnum146.XH;
		}
		else if ((double)num > 0.95)
		{
			if ((this.gclass615_0 & (GEnum148.Hidden | GEnum148.Flashlight | GEnum148.FadeIn)) <= GEnum148.None)
			{
				return GEnum146.S;
			}
			return GEnum146.SH;
		}
		else
		{
			if ((double)num > 0.9)
			{
				return GEnum146.A;
			}
			if ((double)num > 0.8)
			{
				return GEnum146.B;
			}
			if ((double)num > 0.7)
			{
				return GEnum146.C;
			}
			return GEnum146.D;
		}
	}
}
