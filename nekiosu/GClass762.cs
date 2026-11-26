using System;

// Token: 0x020006E6 RID: 1766
public sealed class GClass762 : GClass760
{
	// Token: 0x06003479 RID: 13433 RVA: 0x0002539D File Offset: 0x0002359D
	public GClass762()
	{
		this.bool_0 = false;
	}

	// Token: 0x0600347A RID: 13434 RVA: 0x0015A298 File Offset: 0x00158498
	protected override void _000F_2001_2009_2003_2003_2003_2001_2005_2001_2008_2009_2000_2005_2004_200B()
	{
		if (base.method_0().bool_11)
		{
			this.list_0.Add(new GClass789((GEnum137)1, GClass1311.smethod_0(GEnum116.AIMetaTaiko_NoLetterboxTaiko)));
		}
		if (base.method_0().double_0 != 1.4 && base.method_0().double_0 != 1.6)
		{
			this.list_0.Add(new GClass789((GEnum137)0, GClass1311.smethod_0(GEnum116.AIMetaTaiko_BadSvTaiko)));
		}
		base._000F_2001_2009_2003_2003_2003_2001_2005_2001_2008_2009_2000_2005_2004_200B();
	}
}
