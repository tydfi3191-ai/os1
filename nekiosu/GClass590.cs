using System;

// Token: 0x02000BB8 RID: 3000
public sealed class GClass590 : GClass531
{
	// Token: 0x0600529C RID: 21148 RVA: 0x0020D2FC File Offset: 0x0020B4FC
	public GClass590() : base(GClass1187.gclass1187_0)
	{
	}

	// Token: 0x0600529D RID: 21149 RVA: 0x00039343 File Offset: 0x00037543
	public void Reset()
	{
		this.int_0 = -1;
		this.bool_0 = (GClass1507.smethod_4().double_1 % 2.0 == 0.0);
	}

	// Token: 0x0600529E RID: 21150 RVA: 0x0020D384 File Offset: 0x0020B584
	public override void Update()
	{
		if (!GClass1519.smethod_74() || !GClass1519.bool_4 || (double)GClass1519.int_4 < GClass1519.smethod_78())
		{
			return;
		}
		int num = (int)(GClass1519.smethod_63() * 2.0 / GClass1519.smethod_75());
		if (num == this.int_0)
		{
			return;
		}
		this.int_0 = num;
		int num2 = num % (int)GClass1519.smethod_83();
		if (num % (int)((GEnum226)8 * GClass1519.smethod_83()) == 0)
		{
			this.gclass1538_0.Play(true, true);
			bool flag = false;
			try
			{
				flag = (num > 0 || (GClass1519.smethod_80()[GClass1519.int_18].genum227_0 & (GEnum227)8) == (GEnum227)0);
			}
			catch
			{
			}
			if (flag)
			{
				this.gclass1538_1.Play(true, true);
				return;
			}
		}
		else
		{
			if (num2 % 4 == 0)
			{
				this.gclass1538_0.Play(true, true);
				return;
			}
			if (num2 % 4 == 2)
			{
				this.gclass1538_2.Play(true, true);
				return;
			}
			if (this.bool_0)
			{
				this.gclass1538_3.Play(true, true);
			}
		}
	}

	// Token: 0x04003EDD RID: 16093
	private int int_0 = -1;

	// Token: 0x04003EDE RID: 16094
	private bool bool_0 = true;

	// Token: 0x04003EDF RID: 16095
	private GClass1538 gclass1538_0 = new GClass1538(GClass1519.smethod_47("nightcore-kick", false, true, (GEnum199)3));

	// Token: 0x04003EE0 RID: 16096
	private GClass1538 gclass1538_1 = new GClass1538(GClass1519.smethod_47("nightcore-finish", false, true, (GEnum199)3));

	// Token: 0x04003EE1 RID: 16097
	private GClass1538 gclass1538_2 = new GClass1538(GClass1519.smethod_47("nightcore-clap", false, true, (GEnum199)3));

	// Token: 0x04003EE2 RID: 16098
	private GClass1538 gclass1538_3 = new GClass1538(GClass1519.smethod_47("nightcore-hat", false, true, (GEnum199)3));
}
