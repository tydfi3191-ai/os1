using System;
using System.Linq;

// Token: 0x020006D9 RID: 1753
public sealed class GClass1041 : GClass1040
{
	// Token: 0x0600340F RID: 13327 RVA: 0x00026C06 File Offset: 0x00024E06
	public GClass1041(GClass934 gclass934_1) : base(gclass934_1)
	{
	}

	// Token: 0x06003410 RID: 13328 RVA: 0x00026C0F File Offset: 0x00024E0F
	internal double method_2()
	{
		return 250000.0 * this.double_0 / this.BaselineComboScore;
	}

	// Token: 0x06003411 RID: 13329 RVA: 0x00026C28 File Offset: 0x00024E28
	internal double method_3()
	{
		return 750000.0 * Math.Pow((double)this.gclass934_0.CalculateAccuracy(), 3.6) * ((double)this.gclass934_0.GetJudgementCount() / (double)this.BaselineJudgementCount);
	}

	// Token: 0x06003412 RID: 13330 RVA: 0x00026C63 File Offset: 0x00024E63
	internal override int GetScore()
	{
		if (this.BaselineJudgementCount == 0)
		{
			return 0;
		}
		return (int)Math.Round((this.method_2() + this.method_3() + this.double_1) * GClass942.smethod_8(this.gclass934_0, true));
	}

	// Token: 0x06003413 RID: 13331 RVA: 0x001575A8 File Offset: 0x001557A8
	internal override void Reset(bool bool_0 = false)
	{
		if (this.list_0.Count > 0 && bool_0)
		{
			this.BaselineCombo = this.list_0.Last<GClass1046>().int_0;
			this.BaselineJudgementCount = this.list_0.Count(new Func<GClass1046, bool>(GClass1041.GClass950.Instance.method_0));
			this.BaselineComboScore = this.double_0;
		}
		this.double_0 = 0.0;
		this.double_1 = 0.0;
		this.list_0.Clear();
	}

	// Token: 0x06003414 RID: 13332 RVA: 0x00157634 File Offset: 0x00155834
	protected override void AccumulateEvent(GClass1046 gclass1046_0)
	{
		double num = (double)gclass1046_0.GetBaseScore();
		double num2 = (double)(((gclass1046_0.genum162_0 & (GEnum162)32768) > (GEnum162)0) ? 3 : 7);
		if ((gclass1046_0.genum162_0 & (GEnum162)8388608) > (GEnum162)0)
		{
			num *= num2;
		}
		else if ((gclass1046_0.genum162_0 & (GEnum162)65536) > (GEnum162)0)
		{
			num += num * num2;
		}
		if ((gclass1046_0.genum162_0 & (GEnum162)32768) > (GEnum162)0)
		{
			this.double_1 += num;
			return;
		}
		this.double_0 += num * Math.Min(Math.Max(0.5, Math.Log((double)gclass1046_0.int_0, 4.0)), Math.Log(400.0, 4.0));
	}

	// Token: 0x020006DA RID: 1754
	[Serializable]
	public sealed class GClass950
	{
		// Token: 0x06003415 RID: 13333 RVA: 0x00026C96 File Offset: 0x00024E96
		internal bool method_0(GClass1046 gclass1046_0)
		{
			return (gclass1046_0.genum162_0 & (GEnum162)520095488) > (GEnum162)0 && (gclass1046_0.genum162_0 & (GEnum162)8388608) == (GEnum162)0;
		}

		// Token: 0x040026CA RID: 9930
		public static readonly GClass1041.GClass950 Instance = new GClass1041.GClass950();

		// Token: 0x040026CB RID: 9931
		public static Func<GClass1046, bool> func;
	}
}
