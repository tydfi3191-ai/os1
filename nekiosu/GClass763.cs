using System;

// Token: 0x02000794 RID: 1940
public sealed class GClass763 : GClass760
{
	// Token: 0x060038F2 RID: 14578 RVA: 0x0002539D File Offset: 0x0002359D
	public GClass763()
	{
		this.bool_0 = false;
	}

	// Token: 0x060038F3 RID: 14579 RVA: 0x0017B468 File Offset: 0x00179668
	protected override void _000F_2001_2009_2003_2003_2003_2001_2005_2001_2008_2009_2000_2005_2004_200B()
	{
		if (base.method_0().bool_11)
		{
			this.list_0.Add(new GClass789((GEnum137)1, GClass1311.smethod_0(GEnum116.AIMetaMania_NoManiaLetterbox)));
		}
		if (base.method_0().genum216_0 != (GEnum216)0)
		{
			this.list_0.Add(new GClass789((GEnum137)1, GClass1311.smethod_0(GEnum116.AIMetaMania_NoManiaCountdown)));
		}
		base._000F_2001_2009_2003_2003_2003_2001_2005_2001_2008_2009_2000_2005_2004_200B();
	}

	// Token: 0x060038F4 RID: 14580 RVA: 0x0017B4CC File Offset: 0x001796CC
	protected override void _0005_2009_2003_2006_2006_200A_2002_2004_2007_2007_2000_2003_2000_2006_2004_2004_2005_2007_2007_2002_2006_2009_2000_2007_2007_2002()
	{
		if (Math.Round((double)base.method_0().float_2) < 4.0 && this.genum132_0 < GEnum132.Hard)
		{
			this.list_0.Add(new GClass789((GEnum137)0, GClass1311.smethod_0(GEnum116.AIMetaMania_EasyHpBelow4)));
		}
		else if (Math.Round((double)base.method_0().float_2) < 7.0 && this.genum132_0 >= GEnum132.Hard)
		{
			this.list_0.Add(new GClass789((GEnum137)0, GClass1311.smethod_0(GEnum116.AIMetaMania_HardHpBelow7)));
		}
		double num = (double)base.method_0().ushort_1 / (double)base.method_0().int_12;
		if (num < 0.05 && Math.Round((double)base.method_0().float_3) < 8.0)
		{
			this.list_0.Add(new GClass789((GEnum137)0, GClass1311.smethod_0(GEnum116.AIMetaMania_VeryLowSliderOdBelow8)));
			return;
		}
		if (num < 0.25 && Math.Round((double)base.method_0().float_3) < 7.0)
		{
			this.list_0.Add(new GClass789((GEnum137)0, GClass1311.smethod_0(GEnum116.AIMetaMania_LowSliderOdBelow7)));
			return;
		}
		if (Math.Round((double)base.method_0().float_3) < 5.0)
		{
			this.list_0.Add(new GClass789((GEnum137)0, GClass1311.smethod_0(GEnum116.AIMetaMania_OdBelow5)));
		}
	}
}
