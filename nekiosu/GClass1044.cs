using System;
using System.Linq;

// Token: 0x020007BC RID: 1980
public sealed class GClass1044 : GClass1040
{
	// Token: 0x060039C9 RID: 14793 RVA: 0x00026C06 File Offset: 0x00024E06
	public GClass1044(GClass934 gclass934_1) : base(gclass934_1)
	{
	}

	// Token: 0x060039CA RID: 14794 RVA: 0x00181BC4 File Offset: 0x0017FDC4
	internal override int GetScore()
	{
		if (this.BaselineJudgementCount == 0)
		{
			return 0;
		}
		double num = (this.int_0 == 0) ? 0.0 : ((double)this.int_1 / (double)this.int_0);
		return (int)Math.Round(((600000.0 + 400000.0 * (1.0 - this.double_2)) * this.double_0 / this.BaselineComboScore + 400000.0 * this.double_2 * num + this.double_1) * GClass942.smethod_8(this.gclass934_0, true));
	}

	// Token: 0x060039CB RID: 14795 RVA: 0x00181C60 File Offset: 0x0017FE60
	internal override void Reset(bool bool_0 = false)
	{
		int num = this.list_0.Count(new Func<GClass1046, bool>(GClass1044.GClass1028.Instance.method_0));
		bool flag = this.list_0.Count > 0;
		base.Reset(bool_0);
		if (flag && bool_0)
		{
			this.int_0 = this.int_1;
			if (num + this.BaselineJudgementCount == 0)
			{
				this.double_2 = 0.0;
			}
			else
			{
				this.double_2 = (double)num / (double)(num + this.BaselineJudgementCount);
			}
		}
		this.int_1 = 0;
	}

	// Token: 0x060039CC RID: 14796 RVA: 0x00029E96 File Offset: 0x00028096
	protected override void OnEventsTrimmed()
	{
		this.int_1 = this.list_0.Count(new Func<GClass1046, bool>(GClass1044.GClass1028.Instance.method_0));
	}

	// Token: 0x060039CD RID: 14797 RVA: 0x00181CE4 File Offset: 0x0017FEE4
	protected override void AccumulateEvent(GClass1046 gclass1046_0)
	{
		if ((gclass1046_0.genum162_0 & (GEnum162)16) > (GEnum162)0)
		{
			this.int_1++;
			return;
		}
		if ((gclass1046_0.genum162_0 & (GEnum162)24576) > (GEnum162)0)
		{
			this.double_1 += (double)gclass1046_0.GetBaseScore();
			return;
		}
		this.double_0 += (double)gclass1046_0.GetBaseScore() * Math.Min(Math.Max(0.5, Math.Log((double)gclass1046_0.int_0, 4.0)), Math.Log(200.0, 4.0));
	}

	// Token: 0x04002AC0 RID: 10944
	private double double_2;

	// Token: 0x04002AC1 RID: 10945
	private int int_0;

	// Token: 0x04002AC2 RID: 10946
	private int int_1;

	// Token: 0x020007BD RID: 1981
	[Serializable]
	public sealed class GClass1028
	{
		// Token: 0x060039CE RID: 14798 RVA: 0x00029EB9 File Offset: 0x000280B9
		internal bool method_0(GClass1046 gclass1046_0)
		{
			return (gclass1046_0.genum162_0 & (GEnum162)16) > (GEnum162)0;
		}

		// Token: 0x04002AC3 RID: 10947
		public static readonly GClass1044.GClass1028 Instance = new GClass1044.GClass1028();

		// Token: 0x04002AC4 RID: 10948
		public static Func<GClass1046, bool> func;
	}
}
