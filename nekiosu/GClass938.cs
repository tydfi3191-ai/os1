using System;

// Token: 0x020007BB RID: 1979
public sealed class GClass938 : GClass934
{
	// Token: 0x060039C0 RID: 14784 RVA: 0x00029E11 File Offset: 0x00028011
	internal GClass938()
	{
		this.genum149_0 = GEnum149.CatchTheBeat;
	}

	// Token: 0x060039C1 RID: 14785 RVA: 0x00029E20 File Offset: 0x00028020
	internal GClass938(GStruct116 gstruct116_0, string string_4) : base(gstruct116_0, string_4)
	{
		this.genum149_0 = GEnum149.CatchTheBeat;
	}

	// Token: 0x060039C2 RID: 14786 RVA: 0x00029E31 File Offset: 0x00028031
	internal GClass938(GClass1051 gclass1051_1, string string_4) : base(gclass1051_1, string_4)
	{
		this.genum149_0 = GEnum149.CatchTheBeat;
	}

	// Token: 0x060039C3 RID: 14787 RVA: 0x00029E42 File Offset: 0x00028042
	internal GClass938(string string_4, GClass1051 gclass1051_1) : base(string_4, gclass1051_1)
	{
		this.genum149_0 = GEnum149.CatchTheBeat;
	}

	// Token: 0x060039C4 RID: 14788 RVA: 0x000090C4 File Offset: 0x000072C4
	internal override bool CanSkipUnchangedReplayFrames()
	{
		return false;
	}

	// Token: 0x060039C5 RID: 14789 RVA: 0x00029E53 File Offset: 0x00028053
	internal override int GetJudgementCount()
	{
		return (int)(this.ushort_2 + this.ushort_0 + this.ushort_1 + this.ushort_5 + this.ushort_4);
	}

	// Token: 0x060039C6 RID: 14790 RVA: 0x0002642D File Offset: 0x0002462D
	internal override int GetSuccessfulJudgementCount()
	{
		return (int)(this.ushort_2 + this.ushort_0 + this.ushort_1);
	}

	// Token: 0x060039C7 RID: 14791 RVA: 0x00029E77 File Offset: 0x00028077
	internal override float CalculateAccuracy()
	{
		if (this.GetJudgementCount() == 0)
		{
			return 1f;
		}
		return (float)this.GetSuccessfulJudgementCount() / (float)this.GetJudgementCount();
	}

	// Token: 0x060039C8 RID: 14792 RVA: 0x00181B10 File Offset: 0x0017FD10
	internal override GEnum146 CalculateGrade()
	{
		float num = this.CalculateAccuracy();
		if (!this.bool_1)
		{
			return GEnum146.F;
		}
		if (num == 1f)
		{
			if ((this.gclass615_0 & GEnum148.Hidden) <= GEnum148.None && (this.gclass615_0 & GEnum148.Flashlight) <= GEnum148.None)
			{
				return GEnum146.X;
			}
			return GEnum146.XH;
		}
		else if ((double)num > 0.98)
		{
			if ((this.gclass615_0 & GEnum148.Hidden) <= GEnum148.None && (this.gclass615_0 & GEnum148.Flashlight) <= GEnum148.None)
			{
				return GEnum146.S;
			}
			return GEnum146.SH;
		}
		else
		{
			if ((double)num > 0.94)
			{
				return GEnum146.A;
			}
			if ((double)num > 0.9)
			{
				return GEnum146.B;
			}
			if ((double)num > 0.85)
			{
				return GEnum146.C;
			}
			return GEnum146.D;
		}
	}
}
