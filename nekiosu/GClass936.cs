using System;

// Token: 0x0200070B RID: 1803
[Attribute2]
public sealed class GClass936 : GClass934
{
	// Token: 0x0600351C RID: 13596 RVA: 0x0002754C File Offset: 0x0002574C
	public GClass936(GClass1051 gclass1051_1, string string_4) : base(gclass1051_1, string_4)
	{
	}

	// Token: 0x0600351D RID: 13597 RVA: 0x0015EF24 File Offset: 0x0015D124
	public GClass936(GClass934 gclass934_0)
	{
		this.bool_1 = gclass934_0.bool_1;
		this.int_7 = gclass934_0.int_7;
		this.string_0 = gclass934_0.string_0;
		this.string_1 = gclass934_0.string_1;
		this.ushort_1 = gclass934_0.ushort_1;
		this.ushort_0 = gclass934_0.ushort_0;
		this.ushort_2 = gclass934_0.ushort_2;
		this.ushort_3 = gclass934_0.ushort_3;
		this.ushort_4 = gclass934_0.ushort_4;
		this.ushort_5 = gclass934_0.ushort_5;
		this.SetRawScore(gclass934_0.GetScore());
		this.int_0 = gclass934_0.int_0;
		this.bool_3 = gclass934_0.bool_3;
		this.gclass615_0 = gclass934_0.gclass615_0;
		this.string_2 = gclass934_0.string_2;
		this.dateTime_0 = gclass934_0.dateTime_0;
	}

	// Token: 0x0600351E RID: 13598 RVA: 0x00027556 File Offset: 0x00025756
	internal override float CalculateAccuracy()
	{
		return this.float_1 / (float)this.GetJudgementCount();
	}

	// Token: 0x0600351F RID: 13599 RVA: 0x0015EFF8 File Offset: 0x0015D1F8
	internal override GEnum146 CalculateGrade()
	{
		float num = (float)this.ushort_2 / (float)this.GetJudgementCount();
		if (this.CalculateAccuracy().CompareTo(1f) == 0 && this.bool_3)
		{
			if ((this.gclass615_0 & GEnum148.Hidden) <= GEnum148.None && (this.gclass615_0 & GEnum148.Flashlight) <= GEnum148.None)
			{
				return GEnum146.X;
			}
			return GEnum146.XH;
		}
		else if ((double)this.CalculateAccuracy() > 0.9 && (double)num <= 0.01 && this.bool_3)
		{
			if ((this.gclass615_0 & GEnum148.Hidden) <= GEnum148.None && (this.gclass615_0 & GEnum148.Flashlight) <= GEnum148.None)
			{
				return GEnum146.S;
			}
			return GEnum146.SH;
		}
		else
		{
			if (((double)this.CalculateAccuracy() > 0.8 && this.bool_3) || (double)this.CalculateAccuracy() > 0.9)
			{
				return GEnum146.A;
			}
			if (((double)this.CalculateAccuracy() > 0.7 && this.bool_3) || (double)this.CalculateAccuracy() > 0.8)
			{
				return GEnum146.B;
			}
			if ((double)this.CalculateAccuracy() > 0.6)
			{
				return GEnum146.C;
			}
			return GEnum146.D;
		}
	}

	// Token: 0x06003520 RID: 13600 RVA: 0x00027566 File Offset: 0x00025766
	protected override void ReadExtraReplayData(GClass1288 gclass1288_0)
	{
		this.float_1 = (float)gclass1288_0.ReadDouble();
	}

	// Token: 0x06003521 RID: 13601 RVA: 0x00027575 File Offset: 0x00025775
	protected override void WriteExtraReplayData(GClass1289 gclass1289_0)
	{
		gclass1289_0.Write((double)this.float_1);
	}

	// Token: 0x0400276D RID: 10093
	internal float float_1;
}
