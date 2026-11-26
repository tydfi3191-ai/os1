using System;

// Token: 0x02000746 RID: 1862
[Attribute2]
internal static class Class95
{
	// Token: 0x17000295 RID: 661
	// (get) Token: 0x060036D3 RID: 14035 RVA: 0x0016E5EC File Offset: 0x0016C7EC
	internal static GEnum152 Current
	{
		get
		{
			GClass1493 gclass1493_ = GClass1486.gclass1493_0;
			int num = (gclass1493_ != null) ? gclass1493_.method_5() : 0;
			if (num == 1)
			{
				return GEnum152.NoNerfs;
			}
			if (num != 2)
			{
				return GEnum152.Lazer;
			}
			return GEnum152.Akatsuki;
		}
	}

	// Token: 0x060036D4 RID: 14036 RVA: 0x0002841A File Offset: 0x0002661A
	internal static bool smethod_0(GEnum148 genum148_0)
	{
		return (genum148_0 & GEnum148.Relax) > GEnum148.None;
	}

	// Token: 0x060036D5 RID: 14037 RVA: 0x00028426 File Offset: 0x00026626
	internal static GEnum148 smethod_1(GEnum148 genum148_0, GEnum152 genum152_0)
	{
		if (Class95.smethod_0(genum148_0))
		{
			if (genum152_0 == GEnum152.NoNerfs)
			{
				return genum148_0 & ~GEnum148.Relax;
			}
		}
		return genum148_0;
	}

	// Token: 0x060036D6 RID: 14038 RVA: 0x0016E618 File Offset: 0x0016C818
	internal static string Tag(GEnum148 genum148_0, GEnum152 genum152_0)
	{
		if (Class95.smethod_0(genum148_0) && genum152_0 != GEnum152.Lazer)
		{
			string str = "rx";
			int num = (int)genum152_0;
			return str + num.ToString();
		}
		return string.Empty;
	}
}
