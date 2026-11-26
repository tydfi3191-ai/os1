using System;

// Token: 0x02000580 RID: 1408
public class GClass760 : GClass759
{
	// Token: 0x06002B9E RID: 11166 RVA: 0x000213C4 File Offset: 0x0001F5C4
	public GClass760()
	{
		this.bool_0 = true;
	}

	// Token: 0x06002B9F RID: 11167 RVA: 0x0000835D File Offset: 0x0000655D
	public override GEnum131 _0005_2005_2000_200A_2003_2005_2004_2004_2005_2003_2000()
	{
		return GEnum131.Meta;
	}

	// Token: 0x06002BA0 RID: 11168 RVA: 0x000213D3 File Offset: 0x0001F5D3
	protected GClass1051 method_0()
	{
		return GClass1507.smethod_4();
	}

	// Token: 0x06002BA1 RID: 11169 RVA: 0x0010BA74 File Offset: 0x00109C74
	protected override void _000E_2000_2004_2001_2006_2006_2000_2005_2007_2009_2007_2000_2005_200B_200A_2004_2007_2002_2003_2001_2003_2005_200A_2007_200B(GClass1094 gclass1094_0)
	{
		if (this.method_0().method_34(this.method_0().method_2()))
		{
			this.method_0().method_23(gclass1094_0 as GClass1095);
		}
		this.genum132_0 = this.method_0().method_12();
		this._000F_2001_2009_2003_2003_2003_2001_2005_2001_2008_2009_2000_2005_2004_200B();
		this._0005_2009_2003_2006_2006_200A_2002_2004_2007_2007_2000_2003_2000_2006_2004_2004_2005_2007_2007_2002_2006_2009_2000_2007_2007_2002();
	}

	// Token: 0x06002BA2 RID: 11170 RVA: 0x0010BAC8 File Offset: 0x00109CC8
	private bool method_1(string string_0)
	{
		for (int i = 0; i < string_0.Length; i++)
		{
			if (string_0[i] > 'Ā')
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002BA3 RID: 11171 RVA: 0x0010BAF8 File Offset: 0x00109CF8
	protected virtual void _000F_2001_2009_2003_2003_2003_2001_2005_2001_2008_2009_2000_2005_2004_200B()
	{
		if (!this.method_1(this.method_0().string_0))
		{
			this.list_0.Add(new GClass789((GEnum137)2, GClass1311.smethod_0(GEnum116.AIMeta_RomanizedArtistUnicode)));
		}
		if (!this.method_1(this.method_0().string_3))
		{
			this.list_0.Add(new GClass789((GEnum137)2, GClass1311.smethod_0(GEnum116.AIMeta_RomanizedTitleUnicode)));
		}
		if (!this.method_1(this.method_0().string_21))
		{
			this.list_0.Add(new GClass789((GEnum137)1, "Difficulty name contains unicode characters."));
		}
		if (this.bool_0 && (this.method_0().float_5 < 0.3f || this.method_0().float_5 > 0.9f))
		{
			this.list_0.Add(new GClass789((GEnum137)1, GClass1311.smethod_0(GEnum116.AIMeta_IncorrectStackLeniency)));
		}
		if (this.method_0().int_10 <= 30)
		{
			this.list_0.Add(new GClass789((GEnum137)2, "Drain time should be over 30 seconds."));
		}
	}

	// Token: 0x06002BA4 RID: 11172 RVA: 0x00006E54 File Offset: 0x00005054
	protected virtual void _0005_2009_2003_2006_2006_200A_2002_2004_2007_2007_2000_2003_2000_2006_2004_2004_2005_2007_2007_2002_2006_2009_2000_2007_2007_2002()
	{
	}

	// Token: 0x04001FE9 RID: 8169
	public GEnum132 genum132_0;

	// Token: 0x04001FEA RID: 8170
	protected bool bool_0;
}
