using System;

// Token: 0x02000708 RID: 1800
[Attribute2]
public sealed class GClass725 : GClass724
{
	// Token: 0x0600350E RID: 13582 RVA: 0x000274DC File Offset: 0x000256DC
	public GClass725(GClass567 gclass567_1) : base(gclass567_1)
	{
	}

	// Token: 0x0600350F RID: 13583 RVA: 0x000274E5 File Offset: 0x000256E5
	internal override double CalculateHealthDrain()
	{
		return 0.0;
	}

	// Token: 0x06003510 RID: 13584 RVA: 0x00006E54 File Offset: 0x00005054
	internal override void CreateHealthBar()
	{
	}

	// Token: 0x06003511 RID: 13585 RVA: 0x000274F0 File Offset: 0x000256F0
	internal override void UpdateModeState()
	{
		if (GClass1519.bool_12 && GClass1519.int_4 > this.gclass567_0.int_16)
		{
			GClass1519.smethod_23("count", 100, (GEnum199)3, false);
		}
		base.UpdateModeState();
	}

	// Token: 0x06003512 RID: 13586 RVA: 0x0015E4F8 File Offset: 0x0015C6F8
	internal override void ApplyJudgement(GEnum162 genum162_0, GClass1056 gclass1056_0)
	{
		GEnum162 genum = genum162_0;
		if (genum > (GEnum162)0)
		{
			genum &= (GEnum162)520095494;
		}
		if (genum162_0 >= (GEnum162)0)
		{
			GClass934 gclass934_ = this.gclass934_0;
			int int_ = this.gclass934_0.int_0;
			GClass717 gclass717_ = this.gclass717_0;
			int num = gclass717_.GetCombo() + 1;
			gclass717_.SetCombo(num);
			gclass934_.int_0 = Math.Max(int_, num);
			this.gclass934_0.ushort_6 = (ushort)this.gclass717_0.GetCombo();
			GClass936 gclass = this.gclass934_0 as GClass936;
			float float_ = ((GClass1078)gclass1056_0).float_0;
			gclass.float_1 += float_;
			int num2 = 0;
			if (genum <= (GEnum162)514)
			{
				if (genum != (GEnum162)256)
				{
					if (genum - (GEnum162)512 <= 2)
					{
						num2 = 100;
						GClass934 gclass934_2 = this.gclass934_0;
						gclass934_2.ushort_0 += 1;
					}
				}
				else
				{
					num2 = 50;
					GClass934 gclass934_3 = this.gclass934_0;
					gclass934_3.ushort_2 += 1;
				}
			}
			else if (genum - (GEnum162)1024 <= 2 || genum == (GEnum162)1028)
			{
				num2 = 300;
				GClass934 gclass934_4 = this.gclass934_0;
				gclass934_4.ushort_1 += 1;
			}
			gclass1056_0.int_14 = num2;
			GClass934 gclass934_5 = this.gclass934_0;
			gclass934_5.SetRawScore(gclass934_5.GetScore() + (int)((double)(float_ * (float)num2) * GClass1519.smethod_77() / 120.0));
			return;
		}
		if ((GClass942.genum148_0 & GEnum148.NoFail) > GEnum148.None)
		{
			GClass934 gclass934_6 = this.gclass934_0;
			this.gclass717_0.SetCombo(0);
			gclass934_6.ushort_6 = 0;
			GClass934 gclass934_7 = this.gclass934_0;
			gclass934_7.ushort_5 += 1;
			return;
		}
		this.gclass567_0.method_11();
	}
}
