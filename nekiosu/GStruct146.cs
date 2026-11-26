using System;

// Token: 0x02000BB1 RID: 2993
public struct GStruct146
{
	// Token: 0x0600526B RID: 21099 RVA: 0x00039162 File Offset: 0x00037362
	public GStruct146(GEnum223 genum223_1, GEnum225 genum225_2, GEnum224 genum224_1, int int_1, GEnum225 genum225_3 = GEnum225.None)
	{
		this.genum223_0 = genum223_1;
		this.genum225_0 = genum225_2;
		this.genum225_1 = genum225_3;
		this.genum224_0 = genum224_1;
		this.int_0 = int_1;
	}

	// Token: 0x0600526C RID: 21100 RVA: 0x00039189 File Offset: 0x00037389
	public static GStruct146 smethod_0(GEnum223 genum223_1, GEnum225 genum225_2, GEnum224 genum224_1, int int_1, GEnum225 genum225_3)
	{
		if (genum223_1 == GEnum223.None || (GClass651.gclass646_0 != null && GClass651.gclass646_0.LayeredHitSounds && GClass1507.smethod_4() != null && GClass1507.smethod_4().method_2() != GEnum149.OsuMania))
		{
			genum223_1 |= GEnum223.Normal;
		}
		return new GStruct146(genum223_1, genum225_2, genum224_1, int_1, genum225_3);
	}

	// Token: 0x0600526D RID: 21101 RVA: 0x0020C214 File Offset: 0x0020A414
	public override string ToString()
	{
		return string.Format("{1} {2} {3} {4}% - {0}", new object[]
		{
			this.genum223_0,
			this.genum225_0,
			this.genum225_1,
			this.genum224_0,
			this.int_0
		});
	}

	// Token: 0x04003EBE RID: 16062
	public GEnum223 genum223_0;

	// Token: 0x04003EBF RID: 16063
	public GEnum225 genum225_0;

	// Token: 0x04003EC0 RID: 16064
	public GEnum225 genum225_1;

	// Token: 0x04003EC1 RID: 16065
	public GEnum224 genum224_0;

	// Token: 0x04003EC2 RID: 16066
	public int int_0;
}
